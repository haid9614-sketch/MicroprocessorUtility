namespace AppUI
{
    public partial class Form1 : Form
    {
        // Kích thước vùng nội dung chuẩn của mỗi tab (Mục 5 tài liệu phân công)
        private const int TabContentWidth = 920;
        private const int TabContentHeight = 580;

        public Form1()
        {
            InitializeComponent();
            SetupTabs();
        }

        private void SetupTabs()
        {
            this.Text = "Microprocessor Utility (C# + x86 Assembly)";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UiTheme.PageBack;

            // Chừa thêm chỗ cho dải tiêu đề tab + viền; quy đổi theo DPI và không vượt quá màn hình.
            Rectangle area = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1280, 720);
            int wantW = LogicalToDeviceUnits(TabContentWidth + 20);
            int wantH = LogicalToDeviceUnits(TabContentHeight + 52);
            this.ClientSize = new Size(Math.Min(wantW, area.Width - 40), Math.Min(wantH, area.Height - 80));
            this.MinimumSize = new Size(LogicalToDeviceUnits(640), LogicalToDeviceUnits(480));

            var tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                Padding = new Point(18, 6)
            };

            var tabEncrypt = new TabPage("1. Mã hóa & Giải mã File") { BackColor = UiTheme.PageBack };
            tabEncrypt.Controls.Add(new UcEncryption { Dock = DockStyle.Fill });

            var tabSort = new TabPage("2. Sắp xếp & Tìm kiếm Mảng") { BackColor = UiTheme.PageBack };
            tabSort.Controls.Add(new UcSorting { Dock = DockStyle.Fill });

            tabControl.TabPages.Add(tabEncrypt);
            tabControl.TabPages.Add(tabSort);
            this.Controls.Add(tabControl);
        }
    }
}
