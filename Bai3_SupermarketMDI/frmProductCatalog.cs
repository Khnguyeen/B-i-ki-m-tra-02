using System.ComponentModel;
using System.Globalization;

namespace Bai3_SupermarketMDI;

public class frmProductCatalog : Form
{
    private sealed class Item
    {
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
    private readonly BindingList<Item> _items = new();
    private readonly BindingSource _binding = new();
    private readonly TextBox txtName = new(), txtPrice = new();
    private readonly ComboBox cboCategory = new();
    private readonly NumericUpDown numQuantity = new();
    private readonly DataGridView grid = new();
    private Item? _selected;

    public frmProductCatalog()
    {
        Text = "Danh mục sản phẩm"; Width = 900; Height = 600;
        BuildUi(); _binding.DataSource = _items; grid.DataSource = _binding;
        grid.SelectionChanged += (_, _) => LoadSelected();
    }
    private void BuildUi()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), RowCount = 2 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 165)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);
        var top = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(5), WrapContents = true };
        root.Controls.Add(top, 0, 0);
        txtName.Width = 170; txtPrice.Width = 100; cboCategory.Width = 140; cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.Items.AddRange(new object[] { "Điện tử", "Gia dụng", "Thực phẩm", "Khác" });
        numQuantity.Width = 90; numQuantity.Maximum = 100000;
        top.Controls.AddRange(new Control[] { new Label { Text = "Tên", AutoSize = true }, txtName,
            new Label { Text = "Loại", AutoSize = true }, cboCategory, new Label { Text = "Giá", AutoSize = true },
            txtPrice, new Label { Text = "SL", AutoSize = true }, numQuantity });
        var add = new Button { Text = "Thêm", AutoSize = true }; var update = new Button { Text = "Sửa", AutoSize = true };
        var delete = new Button { Text = "Xóa", AutoSize = true }; var clear = new Button { Text = "Làm mới", AutoSize = true };
        add.Click += (_, _) => AddItem(); update.Click += (_, _) => UpdateItem(); delete.Click += (_, _) => DeleteItem(); clear.Click += (_, _) => Clear();
        top.Controls.AddRange(new Control[] { add, update, delete, clear });
        grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grid.RowHeadersVisible = false;
        AddColumn("Code", "Mã"); AddColumn("Name", "Tên sản phẩm"); AddColumn("Category", "Loại");
        AddColumn("Price", "Đơn giá", "N0"); AddColumn("Quantity", "Số lượng");
        root.Controls.Add(grid, 0, 1);
    }
    private void AddColumn(string property, string title, string? format = null) =>
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = title,
            DefaultCellStyle = new DataGridViewCellStyle { Format = format ?? "" } });
    private bool Valid() => !string.IsNullOrWhiteSpace(txtName.Text) && cboCategory.SelectedIndex >= 0 &&
        decimal.TryParse(txtPrice.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var p) && p >= 0;
    private Item Read() => new() { Name = txtName.Text.Trim(), Category = cboCategory.Text,
        Price = decimal.Parse(txtPrice.Text, CultureInfo.CurrentCulture), Quantity = (int)numQuantity.Value };
    private void AddItem()
    {
        if (!Valid()) { MessageBox.Show("Kiểm tra tên, loại và đơn giá."); return; }
        var item = Read(); item.Code = "SP" + DateTime.Now.ToString("yyMMddHHmmssfff"); _items.Add(item); _binding.ResetBindings(false); Clear();
    }
    private void UpdateItem()
    {
        if (_selected == null || !Valid()) { MessageBox.Show("Chọn sản phẩm và nhập dữ liệu hợp lệ."); return; }
        var x = Read(); _selected.Name = x.Name; _selected.Category = x.Category; _selected.Price = x.Price; _selected.Quantity = x.Quantity;
        _binding.ResetBindings(false); Clear();
    }
    private void DeleteItem()
    {
        if (_selected != null && MessageBox.Show("Xóa sản phẩm?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes) _items.Remove(_selected);
        Clear();
    }
    private void LoadSelected()
    {
        if (grid.CurrentRow?.DataBoundItem is not Item x) return;
        _selected = x; txtName.Text = x.Name; cboCategory.SelectedItem = x.Category; txtPrice.Text = x.Price.ToString(CultureInfo.CurrentCulture); numQuantity.Value = x.Quantity;
    }
    private void Clear() { _selected = null; txtName.Clear(); cboCategory.SelectedIndex = -1; txtPrice.Text = "0"; numQuantity.Value = 0; grid.ClearSelection(); }
}
