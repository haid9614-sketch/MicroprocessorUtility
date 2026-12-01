using System.Globalization;

namespace AppUI
{
    /// <summary>
    /// Quy chuẩn giao diện chung cho cả 2 tab (Mục 5 của tài liệu phân công).
    /// Cách dùng: gọi UiTheme.Apply(this) ngay sau InitializeComponent() trong mỗi UserControl.
    ///
    /// Quy ước dùng thuộc tính Tag trong Designer:
    ///   Button : "primary" (xanh dương) | "success" (xanh lá) | "danger" (đỏ) | "secondary" (xám, mặc định)
    ///   Label  : "bold" (đậm) | "big" (đậm, cỡ lớn)
    ///   TextBox/ListBox : "mono" (Consolas 9pt)
    /// </summary>
    internal static class UiTheme
    {
        // ----- Bảng màu -----
        public static readonly Color PageBack = ColorTranslator.FromHtml("#F5F7FA");
        public static readonly Color CardBack = Color.White;
        public static readonly Color TextColor = ColorTranslator.FromHtml("#1E293B");
        public static readonly Color Muted = ColorTranslator.FromHtml("#64748B");

        public static readonly Color Primary = ColorTranslator.FromHtml("#2563EB");
        public static readonly Color Success = ColorTranslator.FromHtml("#16A34A");
        public static readonly Color Secondary = ColorTranslator.FromHtml("#E2E8F0");
        public static readonly Color Danger = ColorTranslator.FromHtml("#DC2626");
        public static readonly Color Warning = ColorTranslator.FromHtml("#D97706");

        private static readonly Color DisabledBack = ColorTranslator.FromHtml("#E2E8F0");
        private static readonly Color DisabledFore = ColorTranslator.FromHtml("#94A3B8");

        // ----- Font -----
        private static readonly Font BaseFont = new("Segoe UI", 9.5F, FontStyle.Regular);
        private static readonly Font BoldFont = new("Segoe UI", 9.5F, FontStyle.Bold);
        private static readonly Font BigFont = new("Segoe UI", 12F, FontStyle.Bold);
        private static readonly Font GroupFont = new("Segoe UI", 10F, FontStyle.Bold);
        private static readonly Font MonoFont = new("Consolas", 9F, FontStyle.Regular);

        // Số nguyên hiển thị kiểu Việt Nam: 1.000.000
        private static readonly NumberFormatInfo DotGroup = new()
        {
            NumberGroupSeparator = ".",
            NumberDecimalDigits = 0
        };

        public static string FormatInt(long value) => value.ToString("N0", DotGroup);

        public static string FormatSize(long bytes)
        {
            const double KB = 1024.0, MB = KB * 1024, GB = MB * 1024;
            if (bytes < KB) return $"{bytes} B";
            if (bytes < MB) return $"{bytes / KB:F2} KB";
            if (bytes < GB) return $"{bytes / MB:F2} MB";
            return $"{bytes / GB:F2} GB";
        }

        // ----- Áp dụng theme -----
        public static void Apply(Control root)
        {
            root.BackColor = PageBack;
            root.ForeColor = TextColor;
            foreach (Control child in root.Controls)
                ApplyRecursive(child);
        }

        private static void ApplyRecursive(Control c)
        {
            string tag = c.Tag as string ?? string.Empty;

            switch (c)
            {
                case GroupBox g:
                    g.Font = GroupFont;
                    g.ForeColor = TextColor;
                    g.BackColor = CardBack;
                    break;

                case Button b:
                    StyleButton(b, tag);
                    break;

                case Label:
                    c.Font = tag == "big" ? BigFont : tag == "bold" ? BoldFont : BaseFont;
                    break;

                default: // TextBox, ListBox, ComboBox, CheckBox, RadioButton...
                    c.Font = tag == "mono" ? MonoFont : BaseFont;
                    break;
            }

            foreach (Control child in c.Controls)
                ApplyRecursive(child);
        }

        private static void StyleButton(Button b, string kind)
        {
            Color back, fore;
            bool bold = true;

            switch (kind)
            {
                case "primary": back = Primary; fore = Color.White; break;
                case "success": back = Success; fore = Color.White; break;
                case "danger": back = Danger; fore = Color.White; break;
                default: back = Secondary; fore = TextColor; bold = false; break;
            }

            b.Font = bold ? BoldFont : BaseFont;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(back, 0.05F);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(back, 0.12F);
            b.UseVisualStyleBackColor = false;

            // Nút Flat bị vô hiệu hóa vẫn giữ nền màu -> chữ xám trên nền xanh rất khó đọc.
            // Vì vậy đổi sang tông xám nhạt khi Enabled = false.
            void Refresh()
            {
                b.BackColor = b.Enabled ? back : DisabledBack;
                b.ForeColor = b.Enabled ? fore : DisabledFore;
                b.Cursor = b.Enabled ? Cursors.Hand : Cursors.Default;
            }

            b.EnabledChanged += (_, _) => Refresh();
            Refresh();
        }

        // ----- Hộp thoại dùng chung -----
        public static void ShowWarning(IWin32Window owner, string message) =>
            MessageBox.Show(owner, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void ShowError(IWin32Window owner, string message) =>
            MessageBox.Show(owner, message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

        /// <summary>Báo lỗi khi gọi AsmCore.dll thất bại (thiếu DLL, sai x86, thiếu hàm...).</summary>
        public static void ReportNativeError(IWin32Window owner, Exception ex)
        {
            string msg = ex switch
            {
                DllNotFoundException =>
                    "Không tìm thấy hoặc không nạp được AsmCore.dll.\n\n" +
                    "• Hãy build project AsmCore (Platform x86) trước.\n" +
                    "• Hoặc copy AsmCore.dll vào cùng thư mục với AppUI.exe (bin\\x86\\Debug\\).",
                BadImageFormatException =>
                    "Sai kiến trúc nền tảng (BadImageFormatException).\n\n" +
                    "Hãy chuyển Platform của Solution sang x86 (không dùng Any CPU / x64) rồi build lại.",
                EntryPointNotFoundException =>
                    "AsmCore.dll không có hàm được gọi. Hãy build lại AsmCore.dll bản mới nhất.\n\n" + ex.Message,
                _ => "Đã xảy ra lỗi khi xử lý:\n\n" + ex.Message
            };
            ShowError(owner, msg);
        }
    }
}
