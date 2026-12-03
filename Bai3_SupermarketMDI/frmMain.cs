namespace Bai3_SupermarketMDI;

public class frmMain : Form
{
    private frmProductCatalog? _catalog;
    private frmAsyncReport? _report;
    private readonly ToolStripStatusLabel _userStatus = new("Người dùng: admin");
    private readonly ToolStripProgressBar _progress = new() { Visible = false, Style = ProgressBarStyle.Marquee, MarqueeAnimationSpeed = 30 };

    public frmMain()
    {
        Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ"; IsMdiContainer = true;
        Width = 1250; Height = 800; MinimumSize = new Size(1000, 650);
        StartPosition = FormStartPosition.CenterScreen;
        BuildMenu();
    }
    private void BuildMenu()
    {
        var menu = new MenuStrip();
        var system = new ToolStripMenuItem("Hệ thống");
        system.DropDownItems.Add("Đăng xuất", null, (_, _) => { if (MessageBox.Show("Đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes) Close(); });
        system.DropDownItems.Add("Thoát", null, (_, _) => Close());
        var catalog = new ToolStripMenuItem("Danh mục");
        catalog.DropDownItems.Add("Quản lý sản phẩm", null, (_, _) => OpenCatalog());
        catalog.DropDownItems.Add("Quản lý nhập xuất", null, (_, _) => OpenCatalog());
        var reports = new ToolStripMenuItem("Báo cáo");
        reports.DropDownItems.Add("Thống kê doanh thu", null, (_, _) => OpenReport());
        var windows = new ToolStripMenuItem("Cửa sổ");
        windows.DropDownItems.Add("Cascade", null, (_, _) => LayoutMdi(MdiLayout.Cascade));
        windows.DropDownItems.Add("Tile Horizontal", null, (_, _) => LayoutMdi(MdiLayout.TileHorizontal));
        windows.DropDownItems.Add("Tile Vertical", null, (_, _) => LayoutMdi(MdiLayout.TileVertical));
        menu.Items.AddRange(new ToolStripItem[] { system, catalog, reports, windows });
        MainMenuStrip = menu; Controls.Add(menu);
        var status = new StatusStrip();
        status.Items.Add(_userStatus); status.Items.Add(new ToolStripStatusLabel { Spring = true });
        status.Items.Add(new ToolStripStatusLabel("Đang chờ"));
        status.Items.Add(_progress); Controls.Add(status);
    }
    private void OpenCatalog()
    {
        if (_catalog == null || _catalog.IsDisposed)
        {
            _catalog = new frmProductCatalog { MdiParent = this };
            _catalog.FormClosed += (_, _) => _catalog = null;
            _catalog.Show();
        }
        else { _catalog.WindowState = FormWindowState.Normal; _catalog.Activate(); }
    }
    private void OpenReport()
    {
        if (_report == null || _report.IsDisposed)
        {
            _report = new frmAsyncReport(this) { MdiParent = this };
            _report.FormClosed += (_, _) => _report = null;
            _report.Show();
        }
        else { _report.WindowState = FormWindowState.Normal; _report.Activate(); }
    }
    public void SetBusy(bool busy)
    {
        if (InvokeRequired) { BeginInvoke(new Action(() => SetBusy(busy))); return; }
        _progress.Visible = busy;
    }
}
