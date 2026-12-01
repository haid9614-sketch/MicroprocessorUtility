#nullable disable
namespace AppUI
{
    partial class UcEncryption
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
            grpFile = new GroupBox();
            lblInputCaption = new Label();
            txtInputPath = new TextBox();
            btnBrowseInput = new Button();
            lblFileInfo = new Label();
            lblOutputCaption = new Label();
            txtOutputPath = new TextBox();
            btnBrowseOutput = new Button();
            grpSecurity = new GroupBox();
            lblKeyCaption = new Label();
            txtKey = new TextBox();
            chkShowKey = new CheckBox();
            rdoEncrypt = new RadioButton();
            rdoDecrypt = new RadioButton();
            grpRun = new GroupBox();
            btnRunCpp = new Button();
            btnRunAsm = new Button();
            btnBenchmarkBoth = new Button();
            prgStatus = new ProgressBar();
            lblStatus = new Label();
            grpResult = new GroupBox();
            lblTimeCpp = new Label();
            lblTimeAsm = new Label();
            lblSpeedup = new Label();
            grpVerify = new GroupBox();
            lblOrigCaption = new Label();
            txtOriginalVerify = new TextBox();
            btnBrowseOrig = new Button();
            lblDecCaption = new Label();
            txtDecodedVerify = new TextBox();
            btnBrowseDec = new Button();
            btnVerifyHash = new Button();
            lblHashResult = new Label();
            lblHashOrigCaption = new Label();
            txtHashOriginal = new TextBox();
            lblHashDecCaption = new Label();
            txtHashDecoded = new TextBox();
            grpFile.SuspendLayout();
            grpSecurity.SuspendLayout();
            grpRun.SuspendLayout();
            grpResult.SuspendLayout();
            grpVerify.SuspendLayout();
            SuspendLayout();
            // 
            // grpFile  (1. Chọn tệp tin)
            // 
            grpFile.BackColor = Color.White;
            grpFile.Controls.Add(lblInputCaption);
            grpFile.Controls.Add(txtInputPath);
            grpFile.Controls.Add(btnBrowseInput);
            grpFile.Controls.Add(lblFileInfo);
            grpFile.Controls.Add(lblOutputCaption);
            grpFile.Controls.Add(txtOutputPath);
            grpFile.Controls.Add(btnBrowseOutput);
            grpFile.Location = new Point(12, 12);
            grpFile.Name = "grpFile";
            grpFile.Size = new Size(440, 200);
            grpFile.TabIndex = 0;
            grpFile.TabStop = false;
            grpFile.Text = "1. Chọn tệp tin";
            // 
            // lblInputCaption
            // 
            lblInputCaption.AutoSize = true;
            lblInputCaption.Location = new Point(16, 28);
            lblInputCaption.Name = "lblInputCaption";
            lblInputCaption.Size = new Size(120, 15);
            lblInputCaption.TabIndex = 0;
            lblInputCaption.Text = "Tệp nguồn (cần xử lý):";
            // 
            // txtInputPath
            // 
            txtInputPath.BackColor = Color.FromArgb(248, 250, 252);
            txtInputPath.Location = new Point(16, 50);
            txtInputPath.Name = "txtInputPath";
            txtInputPath.ReadOnly = true;
            txtInputPath.Size = new Size(300, 23);
            txtInputPath.TabIndex = 1;
            // 
            // btnBrowseInput
            // 
            btnBrowseInput.Location = new Point(326, 48);
            btnBrowseInput.Name = "btnBrowseInput";
            btnBrowseInput.Size = new Size(98, 29);
            btnBrowseInput.TabIndex = 2;
            btnBrowseInput.Tag = "secondary";
            btnBrowseInput.Text = "Chọn tệp...";
            // 
            // lblFileInfo
            // 
            lblFileInfo.ForeColor = Color.FromArgb(100, 116, 139);
            lblFileInfo.Location = new Point(16, 84);
            lblFileInfo.Name = "lblFileInfo";
            lblFileInfo.Size = new Size(408, 40);
            lblFileInfo.TabIndex = 3;
            lblFileInfo.Text = "Chưa chọn tệp nguồn.";
            // 
            // lblOutputCaption
            // 
            lblOutputCaption.AutoSize = true;
            lblOutputCaption.Location = new Point(16, 128);
            lblOutputCaption.Name = "lblOutputCaption";
            lblOutputCaption.Size = new Size(120, 15);
            lblOutputCaption.TabIndex = 4;
            lblOutputCaption.Text = "Tệp đích (kết quả):";
            // 
            // txtOutputPath
            // 
            txtOutputPath.Location = new Point(16, 150);
            txtOutputPath.Name = "txtOutputPath";
            txtOutputPath.Size = new Size(300, 23);
            txtOutputPath.TabIndex = 5;
            // 
            // btnBrowseOutput
            // 
            btnBrowseOutput.Location = new Point(326, 148);
            btnBrowseOutput.Name = "btnBrowseOutput";
            btnBrowseOutput.Size = new Size(98, 29);
            btnBrowseOutput.TabIndex = 6;
            btnBrowseOutput.Tag = "secondary";
            btnBrowseOutput.Text = "Lưu thành...";
            // 
            // grpSecurity  (2. Cấu hình bảo mật)
            // 
            grpSecurity.BackColor = Color.White;
            grpSecurity.Controls.Add(lblKeyCaption);
            grpSecurity.Controls.Add(txtKey);
            grpSecurity.Controls.Add(chkShowKey);
            grpSecurity.Controls.Add(rdoEncrypt);
            grpSecurity.Controls.Add(rdoDecrypt);
            grpSecurity.Location = new Point(12, 224);
            grpSecurity.Name = "grpSecurity";
            grpSecurity.Size = new Size(440, 130);
            grpSecurity.TabIndex = 1;
            grpSecurity.TabStop = false;
            grpSecurity.Text = "2. Cấu hình bảo mật";
            // 
            // lblKeyCaption
            // 
            lblKeyCaption.AutoSize = true;
            lblKeyCaption.Location = new Point(16, 28);
            lblKeyCaption.Name = "lblKeyCaption";
            lblKeyCaption.Size = new Size(120, 15);
            lblKeyCaption.TabIndex = 0;
            lblKeyCaption.Text = "Khóa bảo mật (mật khẩu nhiều ký tự):";
            // 
            // txtKey
            // 
            txtKey.Location = new Point(16, 50);
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(300, 23);
            txtKey.TabIndex = 1;
            txtKey.UseSystemPasswordChar = true;
            // 
            // chkShowKey
            // 
            chkShowKey.AutoSize = true;
            chkShowKey.Location = new Point(326, 52);
            chkShowKey.Name = "chkShowKey";
            chkShowKey.Size = new Size(90, 19);
            chkShowKey.TabIndex = 2;
            chkShowKey.Text = "Hiện khóa";
            chkShowKey.UseVisualStyleBackColor = true;
            // 
            // rdoEncrypt
            // 
            rdoEncrypt.AutoSize = true;
            rdoEncrypt.Checked = true;
            rdoEncrypt.Location = new Point(16, 90);
            rdoEncrypt.Name = "rdoEncrypt";
            rdoEncrypt.Size = new Size(120, 19);
            rdoEncrypt.TabIndex = 3;
            rdoEncrypt.TabStop = true;
            rdoEncrypt.Text = "Mã hóa (Encrypt)";
            rdoEncrypt.UseVisualStyleBackColor = true;
            // 
            // rdoDecrypt
            // 
            rdoDecrypt.AutoSize = true;
            rdoDecrypt.Location = new Point(220, 90);
            rdoDecrypt.Name = "rdoDecrypt";
            rdoDecrypt.Size = new Size(120, 19);
            rdoDecrypt.TabIndex = 4;
            rdoDecrypt.Text = "Giải mã (Decrypt)";
            rdoDecrypt.UseVisualStyleBackColor = true;
            // 
            // grpRun  (3. Thực thi & Tiến trình)
            // 
            grpRun.BackColor = Color.White;
            grpRun.Controls.Add(btnRunCpp);
            grpRun.Controls.Add(btnRunAsm);
            grpRun.Controls.Add(btnBenchmarkBoth);
            grpRun.Controls.Add(prgStatus);
            grpRun.Controls.Add(lblStatus);
            grpRun.Location = new Point(468, 12);
            grpRun.Name = "grpRun";
            grpRun.Size = new Size(440, 178);
            grpRun.TabIndex = 2;
            grpRun.TabStop = false;
            grpRun.Text = "3. Thực thi && Tiến trình";
            // 
            // btnRunCpp
            // 
            btnRunCpp.Location = new Point(16, 30);
            btnRunCpp.Name = "btnRunCpp";
            btnRunCpp.Size = new Size(200, 36);
            btnRunCpp.TabIndex = 0;
            btnRunCpp.Tag = "primary";
            btnRunCpp.Text = "Chạy C++ thuần";
            // 
            // btnRunAsm
            // 
            btnRunAsm.Location = new Point(224, 30);
            btnRunAsm.Name = "btnRunAsm";
            btnRunAsm.Size = new Size(200, 36);
            btnRunAsm.TabIndex = 1;
            btnRunAsm.Tag = "primary";
            btnRunAsm.Text = "Chạy Inline ASM";
            // 
            // btnBenchmarkBoth
            // 
            btnBenchmarkBoth.Location = new Point(16, 76);
            btnBenchmarkBoth.Name = "btnBenchmarkBoth";
            btnBenchmarkBoth.Size = new Size(408, 40);
            btnBenchmarkBoth.TabIndex = 2;
            btnBenchmarkBoth.Tag = "primary";
            btnBenchmarkBoth.Text = "BENCHMARK CẢ HAI (C++ rồi ASM)";
            // 
            // prgStatus
            // 
            prgStatus.Location = new Point(16, 126);
            prgStatus.MarqueeAnimationSpeed = 0;
            prgStatus.Name = "prgStatus";
            prgStatus.Size = new Size(408, 16);
            prgStatus.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatus.Location = new Point(16, 148);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(408, 22);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Sẵn sàng.";
            // 
            // grpResult  (4. Bảng kết quả hiệu năng)
            // 
            grpResult.BackColor = Color.White;
            grpResult.Controls.Add(lblTimeCpp);
            grpResult.Controls.Add(lblTimeAsm);
            grpResult.Controls.Add(lblSpeedup);
            grpResult.Location = new Point(468, 202);
            grpResult.Name = "grpResult";
            grpResult.Size = new Size(440, 152);
            grpResult.TabIndex = 3;
            grpResult.TabStop = false;
            grpResult.Text = "4. Bảng kết quả hiệu năng";
            // 
            // lblTimeCpp
            // 
            lblTimeCpp.Location = new Point(16, 30);
            lblTimeCpp.Name = "lblTimeCpp";
            lblTimeCpp.Size = new Size(408, 24);
            lblTimeCpp.TabIndex = 0;
            lblTimeCpp.Text = "Thời gian C++ thuần:  -- ms";
            // 
            // lblTimeAsm
            // 
            lblTimeAsm.Location = new Point(16, 60);
            lblTimeAsm.Name = "lblTimeAsm";
            lblTimeAsm.Size = new Size(408, 24);
            lblTimeAsm.TabIndex = 1;
            lblTimeAsm.Text = "Thời gian Inline ASM:  -- ms";
            // 
            // lblSpeedup
            // 
            lblSpeedup.Location = new Point(16, 96);
            lblSpeedup.Name = "lblSpeedup";
            lblSpeedup.Size = new Size(408, 44);
            lblSpeedup.Tag = "big";
            lblSpeedup.TabIndex = 2;
            lblSpeedup.Text = "Tỷ lệ tăng tốc: --";
            // 
            // grpVerify  (5. Kiểm chứng toàn vẹn - SHA-256)
            // 
            grpVerify.BackColor = Color.White;
            grpVerify.Controls.Add(lblOrigCaption);
            grpVerify.Controls.Add(txtOriginalVerify);
            grpVerify.Controls.Add(btnBrowseOrig);
            grpVerify.Controls.Add(lblDecCaption);
            grpVerify.Controls.Add(txtDecodedVerify);
            grpVerify.Controls.Add(btnBrowseDec);
            grpVerify.Controls.Add(btnVerifyHash);
            grpVerify.Controls.Add(lblHashResult);
            grpVerify.Controls.Add(lblHashOrigCaption);
            grpVerify.Controls.Add(txtHashOriginal);
            grpVerify.Controls.Add(lblHashDecCaption);
            grpVerify.Controls.Add(txtHashDecoded);
            grpVerify.Location = new Point(12, 366);
            grpVerify.Name = "grpVerify";
            grpVerify.Size = new Size(896, 200);
            grpVerify.TabIndex = 4;
            grpVerify.TabStop = false;
            grpVerify.Text = "5. Kiểm chứng toàn vẹn (Verify SHA-256)";
            // 
            // lblOrigCaption
            // 
            lblOrigCaption.AutoSize = true;
            lblOrigCaption.Location = new Point(16, 31);
            lblOrigCaption.Name = "lblOrigCaption";
            lblOrigCaption.Size = new Size(60, 15);
            lblOrigCaption.TabIndex = 0;
            lblOrigCaption.Text = "File gốc:";
            // 
            // txtOriginalVerify
            // 
            txtOriginalVerify.BackColor = Color.FromArgb(248, 250, 252);
            txtOriginalVerify.Location = new Point(130, 28);
            txtOriginalVerify.Name = "txtOriginalVerify";
            txtOriginalVerify.ReadOnly = true;
            txtOriginalVerify.Size = new Size(640, 23);
            txtOriginalVerify.TabIndex = 1;
            // 
            // btnBrowseOrig
            // 
            btnBrowseOrig.Location = new Point(782, 26);
            btnBrowseOrig.Name = "btnBrowseOrig";
            btnBrowseOrig.Size = new Size(98, 29);
            btnBrowseOrig.TabIndex = 2;
            btnBrowseOrig.Tag = "secondary";
            btnBrowseOrig.Text = "Chọn...";
            // 
            // lblDecCaption
            // 
            lblDecCaption.AutoSize = true;
            lblDecCaption.Location = new Point(16, 61);
            lblDecCaption.Name = "lblDecCaption";
            lblDecCaption.Size = new Size(100, 15);
            lblDecCaption.TabIndex = 3;
            lblDecCaption.Text = "File sau giải mã:";
            // 
            // txtDecodedVerify
            // 
            txtDecodedVerify.BackColor = Color.FromArgb(248, 250, 252);
            txtDecodedVerify.Location = new Point(130, 58);
            txtDecodedVerify.Name = "txtDecodedVerify";
            txtDecodedVerify.ReadOnly = true;
            txtDecodedVerify.Size = new Size(640, 23);
            txtDecodedVerify.TabIndex = 4;
            // 
            // btnBrowseDec
            // 
            btnBrowseDec.Location = new Point(782, 56);
            btnBrowseDec.Name = "btnBrowseDec";
            btnBrowseDec.Size = new Size(98, 29);
            btnBrowseDec.TabIndex = 5;
            btnBrowseDec.Tag = "secondary";
            btnBrowseDec.Text = "Chọn...";
            // 
            // btnVerifyHash
            // 
            btnVerifyHash.Location = new Point(16, 92);
            btnVerifyHash.Name = "btnVerifyHash";
            btnVerifyHash.Size = new Size(200, 36);
            btnVerifyHash.TabIndex = 6;
            btnVerifyHash.Tag = "success";
            btnVerifyHash.Text = "Kiểm tra SHA-256";
            // 
            // lblHashResult
            // 
            lblHashResult.ForeColor = Color.FromArgb(100, 116, 139);
            lblHashResult.Location = new Point(230, 97);
            lblHashResult.Name = "lblHashResult";
            lblHashResult.Size = new Size(650, 26);
            lblHashResult.Tag = "bold";
            lblHashResult.TabIndex = 7;
            lblHashResult.Text = "Chưa kiểm tra.";
            lblHashResult.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHashOrigCaption
            // 
            lblHashOrigCaption.AutoSize = true;
            lblHashOrigCaption.Location = new Point(16, 140);
            lblHashOrigCaption.Name = "lblHashOrigCaption";
            lblHashOrigCaption.Size = new Size(90, 15);
            lblHashOrigCaption.TabIndex = 8;
            lblHashOrigCaption.Text = "SHA-256 gốc:";
            // 
            // txtHashOriginal
            // 
            txtHashOriginal.BackColor = Color.FromArgb(248, 250, 252);
            txtHashOriginal.Location = new Point(130, 137);
            txtHashOriginal.Name = "txtHashOriginal";
            txtHashOriginal.ReadOnly = true;
            txtHashOriginal.Size = new Size(750, 22);
            txtHashOriginal.Tag = "mono";
            txtHashOriginal.TabIndex = 9;
            // 
            // lblHashDecCaption
            // 
            lblHashDecCaption.AutoSize = true;
            lblHashDecCaption.Location = new Point(16, 169);
            lblHashDecCaption.Name = "lblHashDecCaption";
            lblHashDecCaption.Size = new Size(100, 15);
            lblHashDecCaption.TabIndex = 10;
            lblHashDecCaption.Text = "SHA-256 giải mã:";
            // 
            // txtHashDecoded
            // 
            txtHashDecoded.BackColor = Color.FromArgb(248, 250, 252);
            txtHashDecoded.Location = new Point(130, 166);
            txtHashDecoded.Name = "txtHashDecoded";
            txtHashDecoded.ReadOnly = true;
            txtHashDecoded.Size = new Size(750, 22);
            txtHashDecoded.Tag = "mono";
            txtHashDecoded.TabIndex = 11;
            // 
            // UcEncryption
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(grpFile);
            Controls.Add(grpSecurity);
            Controls.Add(grpRun);
            Controls.Add(grpResult);
            Controls.Add(grpVerify);
            Name = "UcEncryption";
            Size = new Size(920, 580);
            grpFile.ResumeLayout(false);
            grpFile.PerformLayout();
            grpSecurity.ResumeLayout(false);
            grpSecurity.PerformLayout();
            grpRun.ResumeLayout(false);
            grpResult.ResumeLayout(false);
            grpVerify.ResumeLayout(false);
            grpVerify.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpFile;
        private Label lblInputCaption;
        private TextBox txtInputPath;
        private Button btnBrowseInput;
        private Label lblFileInfo;
        private Label lblOutputCaption;
        private TextBox txtOutputPath;
        private Button btnBrowseOutput;
        private GroupBox grpSecurity;
        private Label lblKeyCaption;
        private TextBox txtKey;
        private CheckBox chkShowKey;
        private RadioButton rdoEncrypt;
        private RadioButton rdoDecrypt;
        private GroupBox grpRun;
        private Button btnRunCpp;
        private Button btnRunAsm;
        private Button btnBenchmarkBoth;
        private ProgressBar prgStatus;
        private Label lblStatus;
        private GroupBox grpResult;
        private Label lblTimeCpp;
        private Label lblTimeAsm;
        private Label lblSpeedup;
        private GroupBox grpVerify;
        private Label lblOrigCaption;
        private TextBox txtOriginalVerify;
        private Button btnBrowseOrig;
        private Label lblDecCaption;
        private TextBox txtDecodedVerify;
        private Button btnBrowseDec;
        private Button btnVerifyHash;
        private Label lblHashResult;
        private Label lblHashOrigCaption;
        private TextBox txtHashOriginal;
        private Label lblHashDecCaption;
        private TextBox txtHashDecoded;
    }
}
