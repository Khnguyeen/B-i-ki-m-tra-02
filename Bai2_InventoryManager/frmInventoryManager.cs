using System.ComponentModel;
using System.Globalization;
using System.Text;

namespace Bai2_InventoryManager;

public class frmInventoryManager : Form
{
    private readonly BindingList<Product> _products = new();
    private readonly BindingSource _source = new();
    private readonly ErrorProvider _errors = new();
    private readonly TextBox txtId = new(), txtName = new(), txtPrice = new(), txtImage = new();
    private readonly ComboBox cboCategory = new();
    private readonly NumericUpDown numQuantity = new();
    private readonly PictureBox picProductImage = new();
    private readonly DataGridView grid = new();
    private readonly Label lblCount = new(), lblValue = new();
    private readonly System.Windows.Forms.Timer clock = new() { Interval = 1000 };
    private Product? _selected;

    public frmInventoryManager()
    {
        Text = "QUẢN LÝ KHO VÀ XUẤT BÁO CÁO"; Width = 1200; Height = 760;
        MinimumSize = new Size(950, 650); StartPosition = FormStartPosition.CenterScreen;
        BuildUi(); _source.DataSource = _products; grid.DataSource = _source;
        _products.ListChanged += (_, _) => UpdateStatus();
        grid.SelectionChanged += (_, _) => LoadSelected();
        _errors.ContainerControl = this;
        clock.Tick += (_, _) => UpdateStatus(); clock.Start();
        FormClosing += ConfirmClose;
        UpdateStatus();
    }

    private void BuildUi()
    {
        var menu = new MenuStrip();
        var system = new ToolStripMenuItem("System");
        system.DropDownItems.Add("Open File", null, (_, _) => ImportCsv());
        system.DropDownItems.Add("Save Report", null, (_, _) => ExportCsv());
        system.DropDownItems.Add(new ToolStripSeparator());
        system.DropDownItems.Add("Exit", null, (_, _) => Close());
        var tools = new ToolStripMenuItem("Tools");
        tools.DropDownItems.Add("Import CSV", null, (_, _) => ImportCsv());
        tools.DropDownItems.Add("Export CSV", null, (_, _) => ExportCsv());
        menu.Items.AddRange(new ToolStripItem[] { system, tools }); MainMenuStrip = menu; Controls.Add(menu);

        var tool = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };
        tool.Items.Add("＋ Thêm", null, (_, _) => AddProduct());
        tool.Items.Add("↻ Làm mới", null, (_, _) => ClearForm());
        tool.Items.Add("Import CSV", null, (_, _) => ImportCsv());
        tool.Items.Add("Export CSV", null, (_, _) => ExportCsv());
        tool.Items.Add("Thoát", null, (_, _) => Close());
        tool.Dock = DockStyle.Top; Controls.Add(tool);

        var status = new StatusStrip();
        status.Items.Add(new ToolStripStatusLabel("Tổng số lượng:"));
        var count = new ToolStripStatusLabel(); status.Items.Add(count);
        status.Items.Add(new ToolStripStatusLabel(" | Tổng giá trị kho:"));
        var value = new ToolStripStatusLabel(); status.Items.Add(value);
        status.Items.Add(new ToolStripStatusLabel { Spring = true });
        var time = new ToolStripStatusLabel(); status.Items.Add(time);
        status.Dock = DockStyle.Bottom; Controls.Add(status);
        _statusCount = count; _statusValue = value; _statusTime = time;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), RowCount = 2 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 285)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root); root.BringToFront(); menu.BringToFront(); tool.BringToFront(); status.BringToFront();
        var input = new GroupBox { Text = "Thông tin sản phẩm", Dock = DockStyle.Fill, Padding = new Padding(10) };
        root.Controls.Add(input, 0, 0);
        var fields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(3) };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        input.Controls.Add(fields);
        var details = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6, RowCount = 3 };
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76)); details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82)); details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90)); details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        for (int i = 0; i < 3; i++) details.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        fields.Controls.Add(details, 1, 0);
        AddField(details, "Mã SP", txtId, 0, 0); AddField(details, "Tên sản phẩm", txtName, 2, 0);
        AddField(details, "Loại", cboCategory, 4, 0); AddField(details, "Đơn giá", txtPrice, 0, 1);
        AddField(details, "Số lượng", numQuantity, 2, 1); AddField(details, "Đường dẫn ảnh", txtImage, 4, 1);
        txtId.ReadOnly = true; txtImage.ReadOnly = true;
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.Items.AddRange(new object[] { "Điện tử", "Gia dụng", "Phụ kiện", "Văn phòng phẩm", "Khác" });
        numQuantity.Maximum = 1000000;
        var imagePanel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Margin = new Padding(2) };
        imagePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); imagePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        picProductImage.Size = new Size(120, 160); picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
        picProductImage.Anchor = AnchorStyles.None; picProductImage.BorderStyle = BorderStyle.FixedSingle;
        var choose = new Button { Text = "Chọn ảnh", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 0) };
        choose.Click += (_, _) => ChooseImage();
        imagePanel.Controls.Add(picProductImage, 0, 0); imagePanel.Controls.Add(choose, 0, 1);
        fields.Controls.Add(imagePanel, 0, 0);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, FlowDirection = FlowDirection.LeftToRight,
            Anchor = AnchorStyles.Left, AutoSize = false, Padding = new Padding(0, 10, 0, 0) };
        var add = new Button { Text = "Thêm mới", Size = new Size(105, 34), Margin = new Padding(0, 0, 8, 0) };
        var update = new Button { Text = "Cập nhật", Size = new Size(105, 34), Margin = new Padding(0, 0, 8, 0) };
        var delete = new Button { Text = "Xóa", Size = new Size(85, 34), Margin = new Padding(0, 0, 8, 0) };
        var clear = new Button { Text = "Làm mới", Size = new Size(105, 34), Margin = new Padding(0) };
        add.Click += (_, _) => AddProduct(); update.Click += (_, _) => UpdateProduct();
        delete.Click += (_, _) => DeleteProduct(); clear.Click += (_, _) => ClearForm();
        actions.Controls.AddRange(new Control[] { add, update, delete, clear });
        details.Controls.Add(actions, 0, 2); details.SetColumnSpan(actions, 6);

        grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect = false;
        grid.AutoGenerateColumns = false; grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grid.BackgroundColor = Color.White;
        AddColumn("ProductId", "Mã SP", 12); AddColumn("ProductName", "Tên sản phẩm", 22);
        AddColumn("Category", "Loại", 14); AddColumn("Price", "Đơn giá", 14, "N0");
        AddColumn("Quantity", "Số lượng", 10); AddColumn("TotalValue", "Giá trị", 15, "N0");
        AddColumn("ImagePath", "Tên/đường dẫn ảnh", 25);
        root.Controls.Add(grid, 0, 1);
    }

    private ToolStripStatusLabel _statusCount = new(), _statusValue = new(), _statusTime = new();
    private static void AddField(TableLayoutPanel p, string label, Control c, int col, int row)
    {
        p.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3, 0, 5, 0) }, col, row);
        c.Dock = DockStyle.Fill; c.Margin = new Padding(2, 5, 8, 5); p.Controls.Add(c, col + 1, row);
    }
    private void AddColumn(string property, string title, float weight, string? format = null)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = title, FillWeight = weight,
            DefaultCellStyle = new DataGridViewCellStyle { Format = format ?? "" } });
    }
    private void ChooseImage()
    {
        using var dialog = new OpenFileDialog { Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp", Title = "Chọn ảnh sản phẩm" };
        if (dialog.ShowDialog() != DialogResult.OK) return;
        txtImage.Text = dialog.FileName;
        LoadImage(dialog.FileName);
    }
    private void LoadImage(string path)
    {
        picProductImage.Image?.Dispose(); picProductImage.Image = null;
        if (File.Exists(path))
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var img = Image.FromStream(fs);
            picProductImage.Image = new Bitmap(img);
        }
    }
    private bool ValidateForm()
    {
        _errors.Clear(); bool ok = true;
        if (string.IsNullOrWhiteSpace(txtName.Text)) { _errors.SetError(txtName, "Nhập tên sản phẩm."); ok = false; }
        if (cboCategory.SelectedIndex < 0) { _errors.SetError(cboCategory, "Chọn loại sản phẩm."); ok = false; }
        if (!decimal.TryParse(txtPrice.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var price) || price < 0)
        { _errors.SetError(txtPrice, "Đơn giá không hợp lệ."); ok = false; }
        return ok;
    }
    private Product ReadForm() => new() { ProductName = txtName.Text.Trim(), Category = cboCategory.Text,
        Price = decimal.Parse(txtPrice.Text, CultureInfo.CurrentCulture), Quantity = (int)numQuantity.Value, ImagePath = txtImage.Text };
    private void AddProduct()
    {
        if (!ValidateForm()) return;
        var p = ReadForm(); p.ProductId = "SP" + DateTime.Now.ToString("yyMMddHHmmssfff");
        _products.Add(p); _source.ResetBindings(false); ClearForm();
    }
    private void UpdateProduct()
    {
        if (_selected == null || !ValidateForm()) { if (_selected == null) MessageBox.Show("Chọn sản phẩm cần sửa."); return; }
        var p = ReadForm(); _selected.ProductName = p.ProductName; _selected.Category = p.Category;
        _selected.Price = p.Price; _selected.Quantity = p.Quantity; _selected.ImagePath = p.ImagePath;
        _source.ResetBindings(false); ClearForm();
    }
    private void DeleteProduct()
    {
        if (_selected == null) return;
        if (MessageBox.Show("Xóa sản phẩm đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            _products.Remove(_selected);
        ClearForm();
    }
    private void LoadSelected()
    {
        if (grid.CurrentRow?.DataBoundItem is not Product p) return;
        _selected = p; txtId.Text = p.ProductId; txtName.Text = p.ProductName; cboCategory.SelectedItem = p.Category;
        txtPrice.Text = p.Price.ToString(CultureInfo.CurrentCulture); numQuantity.Value = Math.Min(numQuantity.Maximum, p.Quantity);
        txtImage.Text = p.ImagePath; LoadImage(p.ImagePath);
    }
    private void ClearForm()
    {
        _selected = null; txtId.Clear(); txtName.Clear(); cboCategory.SelectedIndex = -1; txtPrice.Text = "0";
        numQuantity.Value = 0; txtImage.Clear(); picProductImage.Image?.Dispose(); picProductImage.Image = null;
        _errors.Clear(); grid.ClearSelection();
    }
    private void ImportCsv()
    {
        using var d = new OpenFileDialog { Filter = "CSV files|*.csv", Title = "Nhập dữ liệu kho" };
        if (d.ShowDialog() != DialogResult.OK) return;
        try
        {
            var lines = File.ReadAllLines(d.FileName, Encoding.UTF8);
            _products.Clear();
            foreach (var line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var a = ParseCsv(line);
                if (a.Count < 6) continue;
                if (!decimal.TryParse(a[3], NumberStyles.Number, CultureInfo.InvariantCulture, out var price)) continue;
                if (!int.TryParse(a[4], out var qty)) continue;
                _products.Add(new Product { ProductId = a[0], ProductName = a[1], Category = a[2],
                    Price = price, Quantity = qty, ImagePath = a[5] });
            }
            _source.ResetBindings(false); ClearForm();
            MessageBox.Show($"Đã nhập {_products.Count} sản phẩm.");
        }
        catch (Exception ex) { MessageBox.Show("Không thể nhập CSV: " + ex.Message); }
    }
    private void ExportCsv()
    {
        using var d = new SaveFileDialog { Filter = "CSV files|*.csv", DefaultExt = "csv", FileName = "BaoCaoKho.csv" };
        if (d.ShowDialog() != DialogResult.OK) return;
        try
        {
            var lines = new List<string> { "ProductId,ProductName,Category,Price,Quantity,ImagePath" };
            lines.AddRange(_products.Select(p => string.Join(",", new[] { p.ProductId, p.ProductName, p.Category,
                p.Price.ToString(CultureInfo.InvariantCulture), p.Quantity.ToString(), p.ImagePath }.Select(EscapeCsv))));
            File.WriteAllLines(d.FileName, lines, new UTF8Encoding(true));
            MessageBox.Show("Xuất báo cáo thành công.");
        }
        catch (Exception ex) { MessageBox.Show("Không thể xuất CSV: " + ex.Message); }
    }
    private static string EscapeCsv(string s) => "\"" + s.Replace("\"", "\"\"") + "\"";
    private static List<string> ParseCsv(string line)
    {
        var result = new List<string>(); var sb = new StringBuilder(); bool quoted = false;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"') { if (quoted && i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; } else quoted = !quoted; }
            else if (c == ',' && !quoted) { result.Add(sb.ToString()); sb.Clear(); }
            else sb.Append(c);
        }
        result.Add(sb.ToString()); return result;
    }
    private void UpdateStatus()
    {
        _statusCount.Text = _products.Sum(p => p.Quantity).ToString("N0");
        _statusValue.Text = _products.Sum(p => p.TotalValue).ToString("N0") + " VNĐ";
        _statusTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
    }
    private void ConfirmClose(object? sender, FormClosingEventArgs e)
    {
        if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận thoát", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) != DialogResult.Yes) e.Cancel = true;
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing) { clock.Dispose(); picProductImage.Image?.Dispose(); _errors.Dispose(); }
        base.Dispose(disposing);
    }
}
