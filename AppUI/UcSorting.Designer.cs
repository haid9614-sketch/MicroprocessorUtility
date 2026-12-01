#nullable disable
namespace AppUI
{
    partial class UcSorting
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpGenerate = new GroupBox();
            lblSizeCaption = new Label();
            cboSize = new ComboBox();
            btnGenerateArray = new Button();
            rdoBubbleSort = new RadioButton();
            rdoShellSort = new RadioButton();
            lblArrayStatus = new Label();
            grpPreview = new GroupBox();
            lblBefore = new Label();
            lblAfter = new Label();
            lstBefore = new ListBox();
            lstAfter = new ListBox();
            grpBenchmark = new GroupBox();
            btnRunBenchmark = new Button();
            lblTimeCpp = new Label();
            lblTimeAsm = new Label();
            lblSpeedup = new Label();
            lblVerifySort = new Label();
            grpSearch = new GroupBox();
            lblSearchCaption = new Label();
            txtSearchTarget = new TextBox();
            btnBinarySearch = new Button();
            lblSearchResult = new Label();
            grpChart = new GroupBox();
            chartBenchmark = new Panel();
            lblChartTitle = new Label();
            pnlBaseline = new Panel();
            pnlBarCpp = new Panel();
            pnlBarAsm = new Panel();
            lblBarCppValue = new Label();
            lblBarAsmValue = new Label();
            lblBarCppName = new Label();
            lblBarAsmName = new Label();
            grpGenerate.SuspendLayout();
            grpPreview.SuspendLayout();
            grpBenchmark.SuspendLayout();
            grpSearch.SuspendLayout();
            grpChart.SuspendLayout();
            chartBenchmark.SuspendLayout();
            SuspendLayout();
            // 
            // grpGenerate  (1. Sinh dữ liệu & Chọn thuật toán)
            // 
            grpGenerate.BackColor = Color.White;
            grpGenerate.Controls.Add(lblSizeCaption);
            grpGenerate.Controls.Add(cboSize);
            grpGenerate.Controls.Add(btnGenerateArray);
            grpGenerate.Controls.Add(rdoBubbleSort);
            grpGenerate.Controls.Add(rdoShellSort);
            grpGenerate.Controls.Add(lblArrayStatus);
            grpGenerate.Location = new Point(12, 12);
            grpGenerate.Name = "grpGenerate";
            grpGenerate.Size = new Size(480, 130);
            grpGenerate.TabIndex = 0;
            grpGenerate.TabStop = false;
            grpGenerate.Text = "1. Sinh dữ liệu && Chọn thuật toán";
            // 
            // lblSizeCaption
            // 
            lblSizeCaption.AutoSize = true;
            lblSizeCaption.Location = new Point(16, 32);
            lblSizeCaption.Name = "lblSizeCaption";
            lblSizeCaption.Size = new Size(80, 15);
            lblSizeCaption.TabIndex = 0;
            lblSizeCaption.Text = "Số phần tử:";
            // 
            // cboSize
            // 
            cboSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSize.FormattingEnabled = true;
            cboSize.Location = new Point(110, 28);
            cboSize.Name = "cboSize";
            cboSize.Size = new Size(150, 23);
            cboSize.TabIndex = 1;
            // 
            // btnGenerateArray
            // 
            btnGenerateArray.Location = new Point(300, 24);
            btnGenerateArray.Name = "btnGenerateArray";
            btnGenerateArray.Size = new Size(164, 32);
            btnGenerateArray.TabIndex = 2;
            btnGenerateArray.Tag = "secondary";
            btnGenerateArray.Text = "Sinh mảng ngẫu nhiên";
            // 
            // rdoBubbleSort
            // 
            rdoBubbleSort.AutoSize = true;
            rdoBubbleSort.Location = new Point(16, 70);
            rdoBubbleSort.Name = "rdoBubbleSort";
            rdoBubbleSort.Size = new Size(150, 19);
            rdoBubbleSort.TabIndex = 3;
            rdoBubbleSort.Text = "Bubble Sort  O(n²)";
            rdoBubbleSort.UseVisualStyleBackColor = true;
            // 
            // rdoShellSort
            // 
            rdoShellSort.AutoSize = true;
            rdoShellSort.Checked = true;
            rdoShellSort.Location = new Point(250, 70);
            rdoShellSort.Name = "rdoShellSort";
            rdoShellSort.Size = new Size(100, 19);
            rdoShellSort.TabIndex = 4;
            rdoShellSort.TabStop = true;
            rdoShellSort.Text = "ShellSort";
            rdoShellSort.UseVisualStyleBackColor = true;
            // 
            // lblArrayStatus
            // 
            lblArrayStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblArrayStatus.Location = new Point(16, 98);
            lblArrayStatus.Name = "lblArrayStatus";
            lblArrayStatus.Size = new Size(448, 24);
            lblArrayStatus.TabIndex = 5;
            lblArrayStatus.Text = "Chưa có dữ liệu - hãy bấm \"Sinh mảng ngẫu nhiên\".";
            // 
            // grpPreview  (2. Xem trước dữ liệu)
            // 
            grpPreview.BackColor = Color.White;
            grpPreview.Controls.Add(lblBefore);
            grpPreview.Controls.Add(lblAfter);
            grpPreview.Controls.Add(lstBefore);
            grpPreview.Controls.Add(lstAfter);
            grpPreview.Location = new Point(12, 154);
            grpPreview.Name = "grpPreview";
            grpPreview.Size = new Size(480, 414);
            grpPreview.TabIndex = 1;
            grpPreview.TabStop = false;
            grpPreview.Text = "2. Xem trước dữ liệu (100 đầu + 100 cuối)";
            // 
            // lblBefore
            // 
            lblBefore.AutoSize = true;
            lblBefore.Location = new Point(16, 26);
            lblBefore.Name = "lblBefore";
            lblBefore.Size = new Size(120, 15);
            lblBefore.TabIndex = 0;
            lblBefore.Text = "Trước khi sắp xếp:";
            // 
            // lblAfter
            // 
            lblAfter.AutoSize = true;
            lblAfter.Location = new Point(244, 26);
            lblAfter.Name = "lblAfter";
            lblAfter.Size = new Size(140, 15);
            lblAfter.TabIndex = 1;
            lblAfter.Text = "Sau khi sắp xếp (ASM):";
            // 
            // lstBefore
            // 
            lstBefore.BackColor = Color.FromArgb(248, 250, 252);
            lstBefore.BorderStyle = BorderStyle.FixedSingle;
            lstBefore.FormattingEnabled = true;
            lstBefore.HorizontalScrollbar = true;
            lstBefore.IntegralHeight = false;
            lstBefore.Location = new Point(16, 48);
            lstBefore.Name = "lstBefore";
            lstBefore.Size = new Size(220, 350);
            lstBefore.Tag = "mono";
            lstBefore.TabIndex = 2;
            // 
            // lstAfter
            // 
            lstAfter.BackColor = Color.FromArgb(248, 250, 252);
            lstAfter.BorderStyle = BorderStyle.FixedSingle;
            lstAfter.FormattingEnabled = true;
            lstAfter.HorizontalScrollbar = true;
            lstAfter.IntegralHeight = false;
            lstAfter.Location = new Point(244, 48);
            lstAfter.Name = "lstAfter";
            lstAfter.Size = new Size(220, 350);
            lstAfter.Tag = "mono";
            lstAfter.TabIndex = 3;
            // 
            // grpBenchmark  (3. Benchmark & Kiểm tra chéo)
            // 
            grpBenchmark.BackColor = Color.White;
            grpBenchmark.Controls.Add(btnRunBenchmark);
            grpBenchmark.Controls.Add(lblTimeCpp);
            grpBenchmark.Controls.Add(lblTimeAsm);
            grpBenchmark.Controls.Add(lblSpeedup);
            grpBenchmark.Controls.Add(lblVerifySort);
            grpBenchmark.Location = new Point(504, 12);
            grpBenchmark.Name = "grpBenchmark";
            grpBenchmark.Size = new Size(404, 190);
            grpBenchmark.TabIndex = 2;
            grpBenchmark.TabStop = false;
            grpBenchmark.Text = "3. Benchmark && Kiểm tra chéo";
            // 
            // btnRunBenchmark
            // 
            btnRunBenchmark.Location = new Point(16, 28);
            btnRunBenchmark.Name = "btnRunBenchmark";
            btnRunBenchmark.Size = new Size(372, 40);
            btnRunBenchmark.TabIndex = 0;
            btnRunBenchmark.Tag = "primary";
            btnRunBenchmark.Text = "CHẠY BENCHMARK (C++ vs ASM)";
            // 
            // lblTimeCpp
            // 
            lblTimeCpp.Location = new Point(16, 78);
            lblTimeCpp.Name = "lblTimeCpp";
            lblTimeCpp.Size = new Size(372, 22);
            lblTimeCpp.TabIndex = 1;
            lblTimeCpp.Text = "Thời gian C++ thuần:  -- ms";
            // 
            // lblTimeAsm
            // 
            lblTimeAsm.Location = new Point(16, 102);
            lblTimeAsm.Name = "lblTimeAsm";
            lblTimeAsm.Size = new Size(372, 22);
            lblTimeAsm.TabIndex = 2;
            lblTimeAsm.Text = "Thời gian Inline ASM:  -- ms";
            // 
            // lblSpeedup
            // 
            lblSpeedup.Location = new Point(16, 128);
            lblSpeedup.Name = "lblSpeedup";
            lblSpeedup.Size = new Size(372, 24);
            lblSpeedup.Tag = "bold";
            lblSpeedup.TabIndex = 3;
            lblSpeedup.Text = "Tỷ lệ tăng tốc: --";
            // 
            // lblVerifySort
            // 
            lblVerifySort.ForeColor = Color.FromArgb(100, 116, 139);
            lblVerifySort.Location = new Point(16, 154);
            lblVerifySort.Name = "lblVerifySort";
            lblVerifySort.Size = new Size(372, 28);
            lblVerifySort.Tag = "bold";
            lblVerifySort.TabIndex = 4;
            lblVerifySort.Text = "Kiểm tra chéo C++ / ASM: --";
            // 
            // grpSearch  (4. Tìm kiếm nhị phân - ASM)
            // 
            grpSearch.BackColor = Color.White;
            grpSearch.Controls.Add(lblSearchCaption);
            grpSearch.Controls.Add(txtSearchTarget);
            grpSearch.Controls.Add(btnBinarySearch);
            grpSearch.Controls.Add(lblSearchResult);
            grpSearch.Location = new Point(504, 214);
            grpSearch.Name = "grpSearch";
            grpSearch.Size = new Size(404, 100);
            grpSearch.TabIndex = 3;
            grpSearch.TabStop = false;
            grpSearch.Text = "4. Tìm kiếm nhị phân (ASM)";
            // 
            // lblSearchCaption
            // 
            lblSearchCaption.AutoSize = true;
            lblSearchCaption.Location = new Point(16, 34);
            lblSearchCaption.Name = "lblSearchCaption";
            lblSearchCaption.Size = new Size(100, 15);
            lblSearchCaption.TabIndex = 0;
            lblSearchCaption.Text = "Giá trị cần tìm:";
            // 
            // txtSearchTarget
            // 
            txtSearchTarget.Location = new Point(130, 30);
            txtSearchTarget.Name = "txtSearchTarget";
            txtSearchTarget.Size = new Size(130, 23);
            txtSearchTarget.TabIndex = 1;
            // 
            // btnBinarySearch
            // 
            btnBinarySearch.Enabled = false;
            btnBinarySearch.Location = new Point(272, 28);
            btnBinarySearch.Name = "btnBinarySearch";
            btnBinarySearch.Size = new Size(116, 30);
            btnBinarySearch.TabIndex = 2;
            btnBinarySearch.Tag = "success";
            btnBinarySearch.Text = "Tìm kiếm";
            // 
            // lblSearchResult
            // 
            lblSearchResult.ForeColor = Color.FromArgb(100, 116, 139);
            lblSearchResult.Location = new Point(16, 66);
            lblSearchResult.Name = "lblSearchResult";
            lblSearchResult.Size = new Size(372, 24);
            lblSearchResult.TabIndex = 3;
            lblSearchResult.Text = "Cần chạy Benchmark để có mảng đã sắp xếp.";
            // 
            // grpChart  (5. Biểu đồ so sánh hiệu năng)
            // 
            grpChart.BackColor = Color.White;
            grpChart.Controls.Add(chartBenchmark);
            grpChart.Location = new Point(504, 326);
            grpChart.Name = "grpChart";
            grpChart.Size = new Size(404, 242);
            grpChart.TabIndex = 4;
            grpChart.TabStop = false;
            grpChart.Text = "5. Biểu đồ so sánh hiệu năng";
            // 
            // chartBenchmark
            // 
            chartBenchmark.BackColor = Color.FromArgb(248, 250, 252);
            chartBenchmark.Controls.Add(lblChartTitle);
            chartBenchmark.Controls.Add(pnlBaseline);
            chartBenchmark.Controls.Add(pnlBarCpp);
            chartBenchmark.Controls.Add(pnlBarAsm);
            chartBenchmark.Controls.Add(lblBarCppValue);
            chartBenchmark.Controls.Add(lblBarAsmValue);
            chartBenchmark.Controls.Add(lblBarCppName);
            chartBenchmark.Controls.Add(lblBarAsmName);
            chartBenchmark.Location = new Point(16, 28);
            chartBenchmark.Name = "chartBenchmark";
            chartBenchmark.Size = new Size(372, 202);
            chartBenchmark.TabIndex = 0;
            // 
            // lblChartTitle
            // 
            lblChartTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblChartTitle.Location = new Point(8, 6);
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Size = new Size(356, 20);
            lblChartTitle.TabIndex = 0;
            lblChartTitle.Text = "Thời gian sắp xếp (ms) - cột càng thấp càng nhanh";
            lblChartTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlBaseline
            // 
            pnlBaseline.BackColor = Color.FromArgb(203, 213, 225);
            pnlBaseline.Location = new Point(16, 160);
            pnlBaseline.Name = "pnlBaseline";
            pnlBaseline.Size = new Size(340, 1);
            pnlBaseline.TabIndex = 1;
            // 
            // pnlBarCpp
            // 
            pnlBarCpp.BackColor = Color.FromArgb(100, 116, 139);
            pnlBarCpp.Location = new Point(70, 158);
            pnlBarCpp.Name = "pnlBarCpp";
            pnlBarCpp.Size = new Size(80, 2);
            pnlBarCpp.TabIndex = 2;
            // 
            // pnlBarAsm
            // 
            pnlBarAsm.BackColor = Color.FromArgb(37, 99, 235);
            pnlBarAsm.Location = new Point(222, 158);
            pnlBarAsm.Name = "pnlBarAsm";
            pnlBarAsm.Size = new Size(80, 2);
            pnlBarAsm.TabIndex = 3;
            // 
            // lblBarCppValue
            // 
            lblBarCppValue.Location = new Point(50, 136);
            lblBarCppValue.Name = "lblBarCppValue";
            lblBarCppValue.Size = new Size(120, 20);
            lblBarCppValue.Tag = "bold";
            lblBarCppValue.TabIndex = 4;
            lblBarCppValue.Text = "--";
            lblBarCppValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBarAsmValue
            // 
            lblBarAsmValue.Location = new Point(202, 136);
            lblBarAsmValue.Name = "lblBarAsmValue";
            lblBarAsmValue.Size = new Size(120, 20);
            lblBarAsmValue.Tag = "bold";
            lblBarAsmValue.TabIndex = 5;
            lblBarAsmValue.Text = "--";
            lblBarAsmValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBarCppName
            // 
            lblBarCppName.Location = new Point(50, 168);
            lblBarCppName.Name = "lblBarCppName";
            lblBarCppName.Size = new Size(120, 20);
            lblBarCppName.TabIndex = 6;
            lblBarCppName.Text = "C++ thuần";
            lblBarCppName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBarAsmName
            // 
            lblBarAsmName.Location = new Point(202, 168);
            lblBarAsmName.Name = "lblBarAsmName";
            lblBarAsmName.Size = new Size(120, 20);
            lblBarAsmName.TabIndex = 7;
            lblBarAsmName.Text = "Inline ASM";
            lblBarAsmName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // UcSorting
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(grpGenerate);
            Controls.Add(grpPreview);
            Controls.Add(grpBenchmark);
            Controls.Add(grpSearch);
            Controls.Add(grpChart);
            Margin = new Padding(3, 2, 3, 2);
            Name = "UcSorting";
            Size = new Size(920, 580);
            grpGenerate.ResumeLayout(false);
            grpGenerate.PerformLayout();
            grpPreview.ResumeLayout(false);
            grpPreview.PerformLayout();
            grpBenchmark.ResumeLayout(false);
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            grpChart.ResumeLayout(false);
            chartBenchmark.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpGenerate;
        private Label lblSizeCaption;
        private ComboBox cboSize;
        private Button btnGenerateArray;
        private RadioButton rdoBubbleSort;
        private RadioButton rdoShellSort;
        private Label lblArrayStatus;
        private GroupBox grpPreview;
        private Label lblBefore;
        private Label lblAfter;
        private ListBox lstBefore;
        private ListBox lstAfter;
        private GroupBox grpBenchmark;
        private Button btnRunBenchmark;
        private Label lblTimeCpp;
        private Label lblTimeAsm;
        private Label lblSpeedup;
        private Label lblVerifySort;
        private GroupBox grpSearch;
        private Label lblSearchCaption;
        private TextBox txtSearchTarget;
        private Button btnBinarySearch;
        private Label lblSearchResult;
        private GroupBox grpChart;
        private Panel chartBenchmark;
        private Label lblChartTitle;
        private Panel pnlBaseline;
        private Panel pnlBarCpp;
        private Panel pnlBarAsm;
        private Label lblBarCppValue;
        private Label lblBarAsmValue;
        private Label lblBarCppName;
        private Label lblBarAsmName;
    }
}
