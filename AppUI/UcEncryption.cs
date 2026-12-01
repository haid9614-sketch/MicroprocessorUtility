using System.Security.Cryptography;
using System.Text;

namespace AppUI
{
    public partial class UcEncryption : UserControl
    {
        private const int ModeEncrypt = 0;
        private const int ModeDecrypt = 1;

        private bool _busy;
        private bool _outputEditedByUser;   // true nếu người dùng tự sửa/chọn đường dẫn đích -> không tự gợi ý đè lên
        private bool _settingOutput;        // cờ nội bộ: đang gán txtOutputPath bằng code
        private double? _timeCpp;
        private double? _timeAsm;

        public UcEncryption()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            WireEvents();
            ResetResults();
            UpdateControlState();
        }

        // =====================================================================
        //  Đăng ký sự kiện
        // =====================================================================
        private void WireEvents()
        {
            btnBrowseInput.Click += (_, _) => BrowseInput();
            btnBrowseOutput.Click += (_, _) => BrowseOutput();
            btnBrowseOrig.Click += (_, _) => BrowseVerify(txtOriginalVerify, "Chọn file GỐC");
            btnBrowseDec.Click += (_, _) => BrowseVerify(txtDecodedVerify, "Chọn file SAU GIẢI MÃ");

            chkShowKey.CheckedChanged += (_, _) => txtKey.UseSystemPasswordChar = !chkShowKey.Checked;
            rdoEncrypt.CheckedChanged += (_, _) => SuggestOutput(force: false);
            rdoDecrypt.CheckedChanged += (_, _) => SuggestOutput(force: false);

            txtOutputPath.TextChanged += (_, _) =>
            {
                if (!_settingOutput) _outputEditedByUser = true;
            };

            // Đổi file cần so sánh -> xóa kết quả băm cũ để khỏi gây hiểu nhầm
            txtOriginalVerify.TextChanged += (_, _) => ResetHashResult();
            txtDecodedVerify.TextChanged += (_, _) => ResetHashResult();

            btnRunCpp.Click += async (_, _) => await RunSingleAsync(useAsm: false);
            btnRunAsm.Click += async (_, _) => await RunSingleAsync(useAsm: true);
            btnBenchmarkBoth.Click += async (_, _) => await RunBenchmarkAsync();
            btnVerifyHash.Click += async (_, _) => await VerifyAsync();
        }

        // =====================================================================
        //  Khu vực 1: Chọn tệp tin
        // =====================================================================
        private void BrowseInput()
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Chọn tệp nguồn",
                Filter = "Tất cả các tệp (*.*)|*.*",
                CheckFileExists = true
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            txtInputPath.Text = dlg.FileName;
            UpdateFileInfo(dlg.FileName);
            ResetResults();
            _outputEditedByUser = false;

            if (dlg.FileName.EndsWith(".enc", StringComparison.OrdinalIgnoreCase))
                rdoDecrypt.Checked = true;

            SuggestOutput(force: false);
        }

        private void BrowseOutput()
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Chọn nơi lưu tệp đích",
                Filter = "Tất cả các tệp (*.*)|*.*",
                OverwritePrompt = true
            };

            string current = txtOutputPath.Text.Trim();
            if (current.Length > 0)
            {
                string? dir = Path.GetDirectoryName(current);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) dlg.InitialDirectory = dir;
                dlg.FileName = Path.GetFileName(current);
            }

            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            txtOutputPath.Text = dlg.FileName;   // TextChanged sẽ tự đánh dấu "người dùng đã chọn"
        }

        private void UpdateFileInfo(string path)
        {
            try
            {
                var fi = new FileInfo(path);
                string ext = fi.Extension.Length == 0 ? "(không có)" : fi.Extension;
                lblFileInfo.ForeColor = UiTheme.TextColor;
                lblFileInfo.Text = $"Tên tệp: {fi.Name}\r\nĐuôi: {ext}   |   Dung lượng: {UiTheme.FormatSize(fi.Length)}";
            }
            catch (Exception ex)
            {
                lblFileInfo.ForeColor = UiTheme.Danger;
                lblFileInfo.Text = "Không đọc được thông tin tệp: " + ex.Message;
            }
        }

        /// <summary>
        /// Gợi ý tên tệp đích:
        ///   Mã hóa : anh.jpg      -> anh.jpg.enc
        ///   Giải mã: anh.jpg.enc  -> anh_decrypted.jpg
        /// </summary>
        private void SuggestOutput(bool force)
        {
            if (_outputEditedByUser && !force) return;

            string input = txtInputPath.Text.Trim();
            if (input.Length == 0) return;

            string dir = Path.GetDirectoryName(input) ?? string.Empty;
            string name = Path.GetFileName(input);
            string suggested;

            if (rdoEncrypt.Checked)
            {
                suggested = Path.Combine(dir, name + ".enc");
            }
            else
            {
                string original = name.EndsWith(".enc", StringComparison.OrdinalIgnoreCase) ? name[..^4] : name;
                string stem = Path.GetFileNameWithoutExtension(original);
                string ext = Path.GetExtension(original);
                suggested = Path.Combine(dir, stem + "_decrypted" + ext);
            }

            _settingOutput = true;
            txtOutputPath.Text = suggested;
            _settingOutput = false;
        }

        // =====================================================================
        //  Khu vực 3: Thực thi (C++, ASM, Benchmark)
        // =====================================================================
        private async Task RunSingleAsync(bool useAsm)
        {
            if (_busy || !TryGetJob(out string inPath, out string outPath, out byte[] key)) return;

            int mode = rdoEncrypt.Checked ? ModeEncrypt : ModeDecrypt;
            string engine = useAsm ? "Inline ASM" : "C++ thuần";

            SetBusy(true, $"Đang chạy {engine}...");
            try
            {
                var (rc, ms) = await Task.Run(() => CallNative(useAsm, inPath, outPath, key, mode));
                if (rc < 0)
                {
                    ReportCoreError(rc);
                    SetStatus($"Thất bại ({engine}) - mã lỗi {rc}.", UiTheme.Danger);
                    return;
                }

                if (useAsm) _timeAsm = ms; else _timeCpp = ms;
                UpdateResults();
                AutoFillVerifyPaths(inPath, outPath, mode);
                SetStatus($"Hoàn tất {Describe(mode)} bằng {engine} → {Path.GetFileName(outPath)}", UiTheme.Success);
            }
            catch (Exception ex)
            {
                UiTheme.ReportNativeError(this, ex);
                SetStatus("Đã xảy ra lỗi khi gọi AsmCore.dll.", UiTheme.Danger);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task RunBenchmarkAsync()
        {
            if (_busy || !TryGetJob(out string inPath, out string outPath, out byte[] key)) return;

            int mode = rdoEncrypt.Checked ? ModeEncrypt : ModeDecrypt;

            // Lượt C++ ghi ra file tạm (xóa ngay sau đó); lượt ASM ghi ra file đích thật.
            string tempOut = Path.Combine(Path.GetTempPath(), "mpu_bench_" + Guid.NewGuid().ToString("N") + ".tmp");

            _timeCpp = null;
            _timeAsm = null;
            UpdateResults();

            SetBusy(true, "Benchmark 1/2: đang chạy C++ thuần...");
            try
            {
                var cpp = await Task.Run(() => CallNative(false, inPath, tempOut, key, mode));
                if (cpp.rc < 0)
                {
                    ReportCoreError(cpp.rc);
                    SetStatus($"Thất bại ở bước C++ - mã lỗi {cpp.rc}.", UiTheme.Danger);
                    return;
                }
                _timeCpp = cpp.ms;
                UpdateResults();

                SetStatus("Benchmark 2/2: đang chạy Inline ASM...", UiTheme.Muted);
                var asm = await Task.Run(() => CallNative(true, inPath, outPath, key, mode));
                if (asm.rc < 0)
                {
                    ReportCoreError(asm.rc);
                    SetStatus($"Thất bại ở bước ASM - mã lỗi {asm.rc}.", UiTheme.Danger);
                    return;
                }
                _timeAsm = asm.ms;
                UpdateResults();
                AutoFillVerifyPaths(inPath, outPath, mode);
                SetStatus($"Benchmark hoàn tất ({Describe(mode)}) → {Path.GetFileName(outPath)}", UiTheme.Success);
            }
            catch (Exception ex)
            {
                UiTheme.ReportNativeError(this, ex);
                SetStatus("Đã xảy ra lỗi khi gọi AsmCore.dll.", UiTheme.Danger);
            }
            finally
            {
                TryDelete(tempOut);
                SetBusy(false);
            }
        }

        private static (int rc, double ms) CallNative(bool useAsm, string inPath, string outPath, byte[] key, int mode)
        {
            double ms;
            int rc = useAsm
                ? NativeMethods.ProcessFileASM(inPath, outPath, key, key.Length, mode, out ms)
                : NativeMethods.ProcessFileCPP(inPath, outPath, key, key.Length, mode, out ms);
            return (rc, ms);
        }

        /// <summary>Kiểm tra đầu vào; nếu hợp lệ trả về đường dẫn và khóa dạng byte.</summary>
        private bool TryGetJob(out string inPath, out string outPath, out byte[] key)
        {
            inPath = txtInputPath.Text.Trim();
            outPath = txtOutputPath.Text.Trim();
            key = Array.Empty<byte>();

            if (inPath.Length == 0 || !File.Exists(inPath))
            {
                UiTheme.ShowWarning(this, "Vui lòng chọn một tệp nguồn hợp lệ (tệp phải tồn tại).");
                btnBrowseInput.Focus();
                return false;
            }

            if (outPath.Length == 0)
            {
                UiTheme.ShowWarning(this, "Vui lòng nhập hoặc chọn đường dẫn tệp đích.");
                txtOutputPath.Focus();
                return false;
            }

            if (txtKey.Text.Length == 0)
            {
                UiTheme.ShowWarning(this, "Vui lòng nhập khóa bảo mật (mật khẩu).");
                txtKey.Focus();
                return false;
            }

            string fullIn, fullOut;
            try
            {
                fullIn = Path.GetFullPath(inPath);
                fullOut = Path.GetFullPath(outPath);
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                UiTheme.ShowError(this, "Đường dẫn tệp đích không hợp lệ:\n" + ex.Message);
                txtOutputPath.Focus();
                return false;
            }

            // CHỐNG GHI ĐÈ FILE NGUỒN: đọc/ghi chunk trên cùng 1 file sẽ làm hỏng dữ liệu.
            if (string.Equals(fullIn, fullOut, StringComparison.OrdinalIgnoreCase))
            {
                UiTheme.ShowError(this,
                    "Tệp nguồn và tệp đích đang TRÙNG NHAU!\n\n" +
                    "Việc đọc và ghi cùng một tệp sẽ làm hỏng dữ liệu nên thao tác đã bị chặn.\n" +
                    "Hãy chọn một tên tệp đích khác.");
                txtOutputPath.Focus();
                return false;
            }

            string? outDir = Path.GetDirectoryName(fullOut);
            if (string.IsNullOrEmpty(outDir) || !Directory.Exists(outDir))
            {
                UiTheme.ShowError(this, "Thư mục chứa tệp đích không tồn tại:\n" + outDir);
                txtOutputPath.Focus();
                return false;
            }

            if (File.Exists(fullOut))
            {
                var answer = MessageBox.Show(this,
                    $"Tệp đích đã tồn tại:\n{fullOut}\n\nBạn có muốn ghi đè không?",
                    "Xác nhận ghi đè", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer != DialogResult.Yes) return false;
            }

            key = Encoding.UTF8.GetBytes(txtKey.Text);
            return true;
        }

        private void ReportCoreError(int rc)
        {
            string msg = rc switch
            {
                -1 => "Tham số đầu vào không hợp lệ hoặc tệp nguồn trùng tệp đích (mã -1).",
                -2 => "Không mở được tệp nguồn (mã -2).\n\nTệp có thể đang bị chương trình khác khóa hoặc không đủ quyền đọc.",
                -3 => "Không tạo được tệp đích (mã -3).\n\nHãy kiểm tra quyền ghi của thư mục đích hoặc dung lượng ổ đĩa.",
                -4 => "Lỗi đọc/ghi ổ đĩa giữa chừng (mã -4).\n\nHãy kiểm tra dung lượng trống trên ổ đĩa.",
                _ => $"Lõi xử lý trả về mã lỗi không xác định ({rc})."
            };
            UiTheme.ShowError(this, msg);
        }

        private static string Describe(int mode) => mode == ModeEncrypt ? "mã hóa" : "giải mã";

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch (IOException) { /* file tạm, bỏ qua */ }
            catch (UnauthorizedAccessException) { /* file tạm, bỏ qua */ }
        }

        // =====================================================================
        //  Khu vực 4: Bảng kết quả hiệu năng
        // =====================================================================
        private void ResetResults()
        {
            _timeCpp = null;
            _timeAsm = null;
            UpdateResults();
        }

        private static string Ms(double? v) => v.HasValue ? $"{v.Value:F2} ms" : "-- ms";

        private void UpdateResults()
        {
            lblTimeCpp.Text = "Thời gian C++ thuần:  " + Ms(_timeCpp);
            lblTimeAsm.Text = "Thời gian Inline ASM:  " + Ms(_timeAsm);

            if (_timeCpp is null || _timeAsm is null)
            {
                lblSpeedup.ForeColor = UiTheme.Muted;
                lblSpeedup.Text = "Tỷ lệ tăng tốc: --";
                return;
            }

            if (_timeCpp.Value <= 0 || _timeAsm.Value <= 0)
            {
                lblSpeedup.ForeColor = UiTheme.Muted;
                lblSpeedup.Text = "Thời gian quá nhỏ, không đủ để tính tỷ lệ.";
                return;
            }

            double ratio = _timeCpp.Value / _timeAsm.Value;   // Speedup = timeCpp / timeAsm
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

        // =====================================================================
        //  Khu vực 5: Kiểm chứng toàn vẹn SHA-256
        // =====================================================================
        private void BrowseVerify(TextBox target, string title)
        {
            using var dlg = new OpenFileDialog
            {
                Title = title,
                Filter = "Tất cả các tệp (*.*)|*.*",
                CheckFileExists = true
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
                target.Text = dlg.FileName;
        }

        /// <summary>Sau khi chạy xong, tự điền sẵn file vào ô kiểm chứng cho tiện.</summary>
        private void AutoFillVerifyPaths(string inPath, string outPath, int mode)
        {
            if (mode == ModeEncrypt)
                txtOriginalVerify.Text = inPath;    // file gốc = file vừa đem đi mã hóa
            else
                txtDecodedVerify.Text = outPath;    // file sau giải mã = kết quả vừa giải mã
        }

        private void ResetHashResult()
        {
            txtHashOriginal.Clear();
            txtHashDecoded.Clear();
            lblHashResult.ForeColor = UiTheme.Muted;
            lblHashResult.Text = "Chưa kiểm tra.";
        }

        private async Task VerifyAsync()
        {
            if (_busy) return;

            string original = txtOriginalVerify.Text.Trim();
            string decoded = txtDecodedVerify.Text.Trim();

            if (original.Length == 0 || decoded.Length == 0)
            {
                UiTheme.ShowWarning(this, "Vui lòng chọn đủ 2 tệp: file gốc và file sau giải mã.");
                return;
            }
            if (!File.Exists(original) || !File.Exists(decoded))
            {
                UiTheme.ShowError(this, "Một trong hai tệp không còn tồn tại. Hãy chọn lại.");
                return;
            }

            ResetHashResult();
            SetBusy(true, "Đang tính SHA-256 cho 2 tệp...");
            try
            {
                var (h1, h2) = await Task.Run(() => (ComputeSha256(original), ComputeSha256(decoded)));

                txtHashOriginal.Text = h1;
                txtHashDecoded.Text = h2;

                if (string.Equals(h1, h2, StringComparison.OrdinalIgnoreCase))
                {
                    lblHashResult.ForeColor = UiTheme.Success;
                    lblHashResult.Text = "KHỚP 100% — TOÀN VẸN DỮ LIỆU";
                    SetStatus("Kiểm chứng SHA-256: khớp hoàn toàn.", UiTheme.Success);
                }
                else
                {
                    lblHashResult.ForeColor = UiTheme.Danger;
                    lblHashResult.Text = "SAI LỆCH — DỮ LIỆU KHÔNG TOÀN VẸN";
                    SetStatus("Kiểm chứng SHA-256: hai tệp khác nhau.", UiTheme.Danger);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                UiTheme.ShowError(this, "Không đọc được tệp để tính SHA-256:\n" + ex.Message);
                SetStatus("Lỗi khi đọc tệp để kiểm chứng.", UiTheme.Danger);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static string ComputeSha256(string path)
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
                                          bufferSize: 1 << 16, FileOptions.SequentialScan);
            return Convert.ToHexString(SHA256.HashData(fs)).ToLowerInvariant();
        }

        // =====================================================================
        //  Trạng thái chung: khóa nút, progress, status
        // =====================================================================
        private void SetBusy(bool busy, string? status = null)
        {
            _busy = busy;
            UseWaitCursor = busy;

            prgStatus.Style = busy ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
            prgStatus.MarqueeAnimationSpeed = busy ? 30 : 0;
            if (!busy) prgStatus.Value = 0;

            if (status != null) SetStatus(status, UiTheme.Muted);
            UpdateControlState();
        }

        private void UpdateControlState()
        {
            bool idle = !_busy;
            btnBrowseInput.Enabled = idle;
            btnBrowseOutput.Enabled = idle;
            txtOutputPath.Enabled = idle;
            txtKey.Enabled = idle;
            rdoEncrypt.Enabled = idle;
            rdoDecrypt.Enabled = idle;
            btnRunCpp.Enabled = idle;
            btnRunAsm.Enabled = idle;
            btnBenchmarkBoth.Enabled = idle;
            btnBrowseOrig.Enabled = idle;
            btnBrowseDec.Enabled = idle;
            btnVerifyHash.Enabled = idle;
        }

        private void SetStatus(string text, Color color)
        {
            lblStatus.ForeColor = color;
            lblStatus.Text = text;
        }
    }
}