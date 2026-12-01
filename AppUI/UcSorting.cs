using System.Globalization;

namespace AppUI
{
    public partial class UcSorting : UserControl
    {
        private const int AlgoBubble = 0;
        private const int AlgoShell = 1;
        private const int BubbleWarnThreshold = 50_000;
        private const int PreviewEdge = 100;   // số phần tử hiển thị ở đầu và ở cuối mảng

        private static readonly int[] Sizes = { 10_000, 30_000, 50_000, 100_000, 500_000, 1_000_000 };

        private int[]? _originalArr;   // mảng gốc chưa sắp xếp (không bao giờ bị sửa)
        private int[]? _sortedArr;     // mảng đã sắp xếp (kết quả ASM) dùng cho Binary Search
        private bool _busy;
        private double? _chartCpp;
        private double? _chartAsm;

        private sealed record BenchResult(
            int RcCpp, double MsCpp, int RcAsm, double MsAsm, bool Match, bool IsSorted);

        public UcSorting()
        {
            InitializeComponent();
            UiTheme.Apply(this);

            foreach (int s in Sizes) cboSize.Items.Add(UiTheme.FormatInt(s));
            cboSize.SelectedIndex = 0;

            WireEvents();
            ResetBenchmarkUi();
            UpdateControlState();
        }

        private void WireEvents()
        {
            btnGenerateArray.Click += async (_, _) => await GenerateAsync();
            btnRunBenchmark.Click += async (_, _) => await BenchmarkAsync();
            btnBinarySearch.Click += async (_, _) => await SearchAsync();

            txtSearchTarget.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter && btnBinarySearch.Enabled)
                {
                    e.SuppressKeyPress = true;
                    btnBinarySearch.PerformClick();
                }
            };

            // Vẽ lại cột sau khi control đã được scale theo DPI/font
            Load += (_, _) => UpdateChart(_chartCpp, _chartAsm);
        }

        // =====================================================================
        //  Khu vực 1: Sinh dữ liệu
        // =====================================================================
        private async Task GenerateAsync()
        {
            if (_busy || cboSize.SelectedIndex < 0) return;

            int n = Sizes[cboSize.SelectedIndex];

            // Mảng cũ không còn hiệu lực -> khóa Binary Search và xóa kết quả cũ
            _sortedArr = null;
            ResetBenchmarkUi();
            lstAfter.Items.Clear();

            SetBusy(true);
            SetArrayStatus($"Đang sinh {UiTheme.FormatInt(n)} phần tử ngẫu nhiên...", UiTheme.Muted);
            try
            {
                int[] arr = await Task.Run(() =>
                {
                    var a = new int[n];
                    var rnd = Random.Shared;
                    for (int i = 0; i < a.Length; i++)
                        a[i] = rnd.Next(-1_000_000, 1_000_000);
                    return a;
                });

                _originalArr = arr;
                FillPreview(lstBefore, arr);
                SetArrayStatus($"Đã sinh {UiTheme.FormatInt(n)} số nguyên ngẫu nhiên. Sẵn sàng chạy Benchmark.", UiTheme.Success);
                lblSearchResult.ForeColor = UiTheme.Muted;
                lblSearchResult.Text = "Cần chạy Benchmark để có mảng đã sắp xếp.";
            }
            finally
            {
                SetBusy(false);
            }
        }

        // =====================================================================
        //  Khu vực 3: Benchmark & kiểm tra chéo
        // =====================================================================
        private async Task BenchmarkAsync()
        {
            if (_busy) return;

            if (_originalArr is null)
            {
                UiTheme.ShowWarning(this, "Chưa có dữ liệu. Hãy bấm \"Sinh mảng ngẫu nhiên\" trước.");
                return;
            }

            int algo = rdoBubbleSort.Checked ? AlgoBubble : AlgoShell;
            int n = _originalArr.Length;

            // Chặn bẫy Bubble Sort O(n²) trên mảng quá lớn
            if (algo == AlgoBubble && n > BubbleWarnThreshold)
            {
                var answer = MessageBox.Show(this,
                    $"Bubble Sort có độ phức tạp O(n²). Với {UiTheme.FormatInt(n)} phần tử, " +
                    "chương trình có thể chạy rất lâu (nhiều phút) và dễ treo máy khi demo.\n\n" +
                    "• Yes: chuyển sang ShellSort (khuyên dùng)\n" +
                    "• No: vẫn chạy Bubble Sort\n" +
                    "• Cancel: hủy",
                    "Cảnh báo hiệu năng", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                if (answer == DialogResult.Cancel) return;
                if (answer == DialogResult.Yes)
                {
                    rdoShellSort.Checked = true;
                    algo = AlgoShell;
                }
            }

            // BẮT BUỘC: mỗi hàm sắp xếp một bản sao độc lập, nếu không hàm chạy sau
            // sẽ nhận mảng đã có thứ tự và số liệu đo bị sai.
            int[] arrCpp = (int[])_originalArr.Clone();
            int[] arrAsm = (int[])_originalArr.Clone();

            _sortedArr = null;
            ResetBenchmarkUi();
            lstAfter.Items.Clear();

            string algoName = algo == AlgoBubble ? "Bubble Sort" : "ShellSort";
            SetBusy(true);
            SetArrayStatus($"Đang sắp xếp {UiTheme.FormatInt(n)} phần tử bằng {algoName} (C++ rồi ASM)...", UiTheme.Muted);

            try
            {
                BenchResult res = await Task.Run(() =>
                {
                    int rcCpp = NativeMethods.SortArrayCPP(arrCpp, arrCpp.Length, algo, out double msCpp);
                    int rcAsm = NativeMethods.SortArrayASM(arrAsm, arrAsm.Length, algo, out double msAsm);

                    bool match = arrCpp.AsSpan().SequenceEqual(arrAsm);   // đối chiếu từng phần tử
                    bool sorted = IsAscending(arrAsm);
                    return new BenchResult(rcCpp, msCpp, rcAsm, msAsm, match, sorted);
                });

                if (res.RcCpp != 0 || res.RcAsm != 0)
                {
                    UiTheme.ShowError(this,
                        $"Hàm sắp xếp trả về mã lỗi (C++: {res.RcCpp}, ASM: {res.RcAsm}).");
                    SetArrayStatus("Sắp xếp thất bại.", UiTheme.Danger);
                    return;
                }

                // Hiển thị kết quả
                _sortedArr = arrAsm;
                FillPreview(lstAfter, arrAsm);

                lblTimeCpp.Text = $"Thời gian C++ thuần:  {res.MsCpp:F2} ms";
                lblTimeAsm.Text = $"Thời gian Inline ASM:  {res.MsAsm:F2} ms";
                ShowSpeedup(res.MsCpp, res.MsAsm);
                ShowCrossCheck(res);
                UpdateChart(res.MsCpp, res.MsAsm);

                SetArrayStatus($"Hoàn tất {algoName} trên {UiTheme.FormatInt(n)} phần tử.", UiTheme.Success);
                lblSearchResult.ForeColor = UiTheme.Muted;
                lblSearchResult.Text = "Nhập một số nguyên rồi bấm \"Tìm kiếm\".";
            }
            catch (Exception ex)
            {
                UiTheme.ReportNativeError(this, ex);
                SetArrayStatus("Đã xảy ra lỗi khi gọi AsmCore.dll.", UiTheme.Danger);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static bool IsAscending(int[] a)
        {
            for (int i = 1; i < a.Length; i++)
                if (a[i - 1] > a[i]) return false;
            return true;
        }

        private void ShowSpeedup(double msCpp, double msAsm)
        {
            if (msCpp <= 0 || msAsm <= 0)
            {
                lblSpeedup.ForeColor = UiTheme.Muted;
                lblSpeedup.Text = "Thời gian quá nhỏ, không đủ để tính tỷ lệ.";
                return;
            }

            double ratio = msCpp / msAsm;
            if (ratio >= 1.0)
            {
                lblSpeedup.ForeColor = UiTheme.Success;
                lblSpeedup.Text = $"ASM nhanh hơn {ratio:F2}x";
            }
            else
            {
                lblSpeedup.ForeColor = UiTheme.Warning;
                lblSpeedup.Text = $"ASM chậm hơn C++ ({1.0 / ratio:F2}x)";
            }
        }

        private void ShowCrossCheck(BenchResult r)
        {
            if (!r.Match)
            {
                lblVerifySort.ForeColor = UiTheme.Danger;
                lblVerifySort.Text = "SAI LỆCH — kết quả C++ và ASM khác nhau";
            }
            else if (!r.IsSorted)
            {
                lblVerifySort.ForeColor = UiTheme.Warning;
                lblVerifySort.Text = "C++ và ASM giống nhau nhưng mảng CHƯA tăng dần";
            }
            else
            {
                lblVerifySort.ForeColor = UiTheme.Success;
                lblVerifySort.Text = "KHỚP 100% — C++ và ASM cho cùng kết quả";
            }
        }

        private void ResetBenchmarkUi()
        {
            lblTimeCpp.Text = "Thời gian C++ thuần:  -- ms";
            lblTimeAsm.Text = "Thời gian Inline ASM:  -- ms";
            lblSpeedup.ForeColor = UiTheme.Muted;
            lblSpeedup.Text = "Tỷ lệ tăng tốc: --";
            lblVerifySort.ForeColor = UiTheme.Muted;
            lblVerifySort.Text = "Kiểm tra chéo C++ / ASM: --";
            UpdateChart(null, null);
        }

        // =====================================================================
        //  Khu vực 2: Preview (chỉ 100 đầu + 100 cuối để không treo ListBox)
        // =====================================================================
        private static void FillPreview(ListBox box, int[] arr)
        {
            var items = new List<object>(PreviewEdge * 2 + 1);

            if (arr.Length <= PreviewEdge * 2)
            {
                for (int i = 0; i < arr.Length; i++)
                    items.Add($"[{i}] {arr[i]}");
            }
            else
            {
                for (int i = 0; i < PreviewEdge; i++)
                    items.Add($"[{i}] {arr[i]}");

                int hidden = arr.Length - PreviewEdge * 2;
                items.Add($"--- ... (ẩn {UiTheme.FormatInt(hidden)} phần tử) ... ---");

                for (int i = arr.Length - PreviewEdge; i < arr.Length; i++)
                    items.Add($"[{i}] {arr[i]}");
            }

            box.BeginUpdate();
            box.Items.Clear();
            box.Items.AddRange(items.ToArray());
            box.EndUpdate();
        }

        // =====================================================================
        //  Khu vực 4: Tìm kiếm nhị phân (ASM)
        // =====================================================================
        private async Task SearchAsync()
        {
            if (_busy) return;

            if (_sortedArr is null)
            {
                UiTheme.ShowWarning(this, "Cần chạy Benchmark sắp xếp trước để có mảng đã sắp xếp.");
                return;
            }

            if (!int.TryParse(txtSearchTarget.Text.Trim(), NumberStyles.Integer,
                              CultureInfo.InvariantCulture, out int target))
            {
                lblSearchResult.ForeColor = UiTheme.Danger;
                lblSearchResult.Text = "Giá trị không hợp lệ - chỉ nhập số nguyên 32-bit.";
                UiTheme.ShowError(this,
                    "Vui lòng nhập một SỐ NGUYÊN hợp lệ (từ -2.147.483.648 đến 2.147.483.647).");
                txtSearchTarget.Focus();
                txtSearchTarget.SelectAll();
                return;
            }

            int[] arr = _sortedArr;
            SetBusy(true);
            try
            {
                var (index, ms) = await Task.Run(() =>
                {
                    int i = NativeMethods.BinarySearchASM(arr, arr.Length, target, out double t);
                    return (i, t);
                });

                if (index >= 0)
                {
                    lblSearchResult.ForeColor = UiTheme.Success;
                    lblSearchResult.Text = $"Tìm thấy {target} tại index {UiTheme.FormatInt(index)}  ({ms:F4} ms)";
                }
                else
                {
                    lblSearchResult.ForeColor = UiTheme.Warning;
                    lblSearchResult.Text = $"Không tìm thấy {target}  ({ms:F4} ms)";
                }
            }
            catch (Exception ex)
            {
                UiTheme.ReportNativeError(this, ex);
                lblSearchResult.ForeColor = UiTheme.Danger;
                lblSearchResult.Text = "Lỗi khi gọi AsmCore.dll.";
            }
            finally
            {
                SetBusy(false);
            }
        }

        // =====================================================================
        //  Khu vực 5: Biểu đồ cột (2 Panel co giãn theo tỷ lệ)
        // =====================================================================
        private void UpdateChart(double? cpp, double? asm)
        {
            _chartCpp = cpp;
            _chartAsm = asm;

            double max = Math.Max(cpp ?? 0, asm ?? 0);
            SetBar(pnlBarCpp, lblBarCppValue, cpp, max);
            SetBar(pnlBarAsm, lblBarAsmValue, asm, max);
        }

        private void SetBar(Panel bar, Label valueLabel, double? ms, double max)
        {
            // Tính theo vị trí thực tế của các control -> đúng ở mọi mức DPI
            int baseline = pnlBaseline.Top;
            int topLimit = lblChartTitle.Bottom + valueLabel.Height + 6;
            int maxHeight = Math.Max(10, baseline - topLimit);

            int h = (ms is null || max <= 0)
                ? 2
                : Math.Max(4, (int)Math.Round(maxHeight * ms.Value / max));

            bar.SetBounds(bar.Left, baseline - h, bar.Width, h);
            valueLabel.Top = bar.Top - valueLabel.Height - 2;
            valueLabel.Text = ms is null ? "--" : $"{ms.Value:F2} ms";
        }

        // =====================================================================
        //  Trạng thái chung
        // =====================================================================
        private void SetBusy(bool busy)
        {
            _busy = busy;
            UseWaitCursor = busy;
            UpdateControlState();
        }

        private void UpdateControlState()
        {
            bool idle = !_busy;
            cboSize.Enabled = idle;
            rdoBubbleSort.Enabled = idle;
            rdoShellSort.Enabled = idle;
            btnGenerateArray.Enabled = idle;
            btnRunBenchmark.Enabled = idle && _originalArr != null;
            // Binary Search chỉ hợp lệ trên mảng đã sắp xếp
            btnBinarySearch.Enabled = idle && _sortedArr != null;
        }

        private void SetArrayStatus(string text, Color color)
        {
            lblArrayStatus.ForeColor = color;
            lblArrayStatus.Text = text;
        }
    }
}
