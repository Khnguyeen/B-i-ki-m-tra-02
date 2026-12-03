namespace Bai3_SupermarketMDI;

public class frmAsyncReport : Form
{
    private readonly frmMain _main;
    private readonly Button btnLoad = new() { Text = "Tải Báo Cáo Doanh Thu", AutoSize = true };
    private readonly Label lblResult = new() { AutoSize = true, Text = "Chưa có dữ liệu báo cáo." };
    private readonly Label lblSync = new() { AutoSize = true, Text = "Đồng bộ: đang khởi tạo..." };
    private readonly DataGridView grid = new();
    private readonly CancellationTokenSource _cts = new();
    private int _counter;

    public frmAsyncReport(frmMain main)
    {
        _main = main; Text = "Báo cáo thống kê & đồng bộ"; Width = 850; Height = 560;
        BuildUi();
        _ = BackgroundSyncAsync(_cts.Token);
        FormClosed += (_, _) => _cts.Cancel();
    }
    private void BuildUi()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), RowCount = 3 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); Controls.Add(root);
        var top = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown };
        top.Controls.Add(btnLoad); top.Controls.Add(lblResult); root.Controls.Add(top, 0, 0);
        btnLoad.Click += async (_, _) => await LoadReportAsync();
        root.Controls.Add(lblSync, 0, 1);
        grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grid.Columns.Add("Time", "Thời gian");
        grid.Columns.Add("Message", "Nội dung đồng bộ"); root.Controls.Add(grid, 0, 2);
    }
    private async Task LoadReportAsync()
    {
        btnLoad.Enabled = false; _main.SetBusy(true); lblResult.Text = "Đang tải dữ liệu...";
        try
        {
            var result = await Task.Run(async () =>
            {
                await Task.Delay(4000);
                decimal revenue = 0;
                for (int i = 0; i < 5_000_000; i++) revenue += (i % 97) * 0.01m;
                return revenue;
            });
            lblResult.Text = $"Tải báo cáo hoàn tất. Doanh thu mô phỏng: {result:N0} VNĐ";
        }
        catch (Exception ex) { lblResult.Text = "Lỗi: " + ex.Message; }
        finally { _main.SetBusy(false); btnLoad.Enabled = true; }
    }
    private async Task BackgroundSyncAsync(CancellationToken token)
    {
        // Toàn bộ vòng lặp chạy trên ThreadPool, không chiếm UI Thread.
        try
        {
            await Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    await Task.Delay(2000, token);
                    int value = Interlocked.Increment(ref _counter);
                    string message = $"Đã phát hiện {value} đơn hàng mới (dữ liệu mô phỏng).";

                    // Không truy cập Control trực tiếp từ Background Thread.
                    if (IsHandleCreated && !IsDisposed)
                    {
                        if (InvokeRequired)
                            BeginInvoke(new Action(() => AddUpdate(message)));
                        else
                            AddUpdate(message);
                    }
                }
            }, token);
        }
        catch (OperationCanceledException) { }
        catch (InvalidOperationException) { /* Form đang đóng nên handle không còn hợp lệ. */ }
    }

    private void AddUpdate(string message)
    {
        if (IsDisposed || !IsHandleCreated) return;
        lblSync.Text = "Đồng bộ: đang hoạt động";
        grid.Rows.Insert(0, DateTime.Now.ToString("HH:mm:ss"), message);
        if (grid.Rows.Count > 100) grid.Rows.RemoveAt(grid.Rows.Count - 1);
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing) { _cts.Cancel(); _cts.Dispose(); }
        base.Dispose(disposing);
    }
}
