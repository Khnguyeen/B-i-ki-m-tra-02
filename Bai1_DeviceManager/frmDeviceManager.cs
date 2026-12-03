using System.ComponentModel;
using System.Globalization;

namespace Bai1_DeviceManager;

public class frmDeviceManager : Form
{
    private readonly BindingList<Device> _devices = new();
    private readonly BindingSource _source = new();
    private readonly ErrorProvider _errors = new();
    private readonly TextBox txtDeviceId = new();
    private readonly TextBox txtDeviceName = new();
    private readonly ComboBox cboCategory = new();
    private readonly TextBox txtPrice = new();
    private readonly NumericUpDown numQuantity = new();
    private readonly DataGridView dgvDevices = new();
    private readonly Button btnAdd = new(), btnUpdate = new(), btnDelete = new(), btnClear = new();
    private Device? _selected;

    public frmDeviceManager()
    {
        Text = "QUẢN LÝ DANH MỤC THIẾT BỊ ĐIỆN TỬ";
        Width = 1100; Height = 700; MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BuildUi();
        _source.DataSource = _devices;
        dgvDevices.DataSource = _source;
        _devices.ListChanged += (_, _) => UpdateButtons();
        dgvDevices.SelectionChanged += (_, _) => LoadSelected();
        _errors.ContainerControl = this;
        ClearForm();
    }

    private void BuildUi()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14), RowCount = 2, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(layout);

        var group = new GroupBox { Text = "Thông tin thiết bị", Dock = DockStyle.Fill, Padding = new Padding(12) };
        layout.Controls.Add(group, 0, 0);
        var fields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 3 };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        for (int i = 0; i < 3; i++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        group.Controls.Add(fields);
        AddField(fields, "Mã thiết bị", txtDeviceId, 0, 0);
        AddField(fields, "Tên thiết bị", txtDeviceName, 2, 0);
        AddField(fields, "Loại thiết bị", cboCategory, 0, 1);
        AddField(fields, "Đơn giá (VNĐ)", txtPrice, 2, 1);
        AddField(fields, "Số lượng tồn", numQuantity, 0, 2);
        txtDeviceId.ReadOnly = true;
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.Items.AddRange(new object[] { "Máy tính", "Điện thoại", "Thiết bị mạng", "Phụ kiện", "Khác" });
        numQuantity.Minimum = 0; numQuantity.Maximum = 100000;

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
        fields.Controls.Add(buttons, 2, 2); fields.SetColumnSpan(buttons, 2);
        foreach (var b in new[] { btnAdd, btnUpdate, btnDelete, btnClear })
        {
            b.AutoSize = true; b.Height = 34; b.Padding = new Padding(10, 0, 10, 0); buttons.Controls.Add(b);
        }
        btnAdd.Text = "Thêm mới"; btnUpdate.Text = "Cập nhật"; btnDelete.Text = "Xóa"; btnClear.Text = "Làm mới";
        btnAdd.Click += (_, _) => AddDevice();
        btnUpdate.Click += (_, _) => UpdateDevice();
        btnDelete.Click += (_, _) => DeleteDevice();
        btnClear.Click += (_, _) => ClearForm();

        dgvDevices.Dock = DockStyle.Fill; dgvDevices.ReadOnly = true;
        dgvDevices.AllowUserToAddRows = false; dgvDevices.AllowUserToDeleteRows = false;
        dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDevices.MultiSelect = false; dgvDevices.AutoGenerateColumns = false;
        dgvDevices.RowHeadersVisible = false; dgvDevices.BackgroundColor = Color.White;
        dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DeviceId", HeaderText = "Mã thiết bị", FillWeight = 15 });
        dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DeviceName", HeaderText = "Tên thiết bị", FillWeight = 28 });
        dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Category", HeaderText = "Loại thiết bị", FillWeight = 20 });
        dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price", HeaderText = "Đơn giá", FillWeight = 17, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "Số lượng", FillWeight = 10 });
        dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalValue", HeaderText = "Thành tiền", FillWeight = 20, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        layout.Controls.Add(dgvDevices, 0, 1);
    }

    private static void AddField(TableLayoutPanel p, string label, Control control, int col, int row)
    {
        p.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, col, row);
        control.Dock = DockStyle.Fill; control.Margin = new Padding(3, 7, 12, 7);
        p.Controls.Add(control, col + 1, row);
    }

    private bool ValidateInput()
    {
        _errors.Clear();
        bool ok = true;
        if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
        { _errors.SetError(txtDeviceName, "Tên thiết bị không được để trống."); ok = false; }
        if (cboCategory.SelectedIndex < 0)
        { _errors.SetError(cboCategory, "Vui lòng chọn loại thiết bị."); ok = false; }
        if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out var price) || price < 0)
        { _errors.SetError(txtPrice, "Đơn giá phải là số hợp lệ và không nhỏ hơn 0."); ok = false; }
        return ok;
    }

    private void AddDevice()
    {
        if (!ValidateInput()) return;
        var device = ReadForm();
        device.DeviceId = "TB" + DateTime.Now.ToString("yyMMddHHmmssfff");
        _devices.Add(device);
        _source.ResetBindings(false);
        ClearForm();
    }
    private void UpdateDevice()
    {
        if (_selected == null) { MessageBox.Show("Hãy chọn thiết bị cần cập nhật."); return; }
        if (!ValidateInput()) return;
        var updated = ReadForm();
        _selected.DeviceName = updated.DeviceName; _selected.Category = updated.Category;
        _selected.Price = updated.Price; _selected.Quantity = updated.Quantity;
        _source.ResetBindings(false);
        ClearForm();
    }
    private void DeleteDevice()
    {
        if (_selected == null) { MessageBox.Show("Hãy chọn thiết bị cần xóa."); return; }
        if (MessageBox.Show($"Xóa thiết bị {_selected.DeviceName}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            _devices.Remove(_selected);
        ClearForm();
    }
    private Device ReadForm() => new()
    {
        DeviceName = txtDeviceName.Text.Trim(), Category = cboCategory.Text,
        Price = decimal.Parse(txtPrice.Text.Trim(), CultureInfo.CurrentCulture),
        Quantity = (int)numQuantity.Value
    };
    private void LoadSelected()
    {
        if (dgvDevices.CurrentRow?.DataBoundItem is not Device d) return;
        _selected = d; txtDeviceId.Text = d.DeviceId; txtDeviceName.Text = d.DeviceName;
        cboCategory.SelectedItem = d.Category; txtPrice.Text = d.Price.ToString("0.##");
        numQuantity.Value = Math.Min(numQuantity.Maximum, d.Quantity);
        UpdateButtons();
    }
    private void ClearForm()
    {
        _selected = null; txtDeviceId.Clear(); txtDeviceName.Clear(); cboCategory.SelectedIndex = -1;
        txtPrice.Text = "0"; numQuantity.Value = 0; _errors.Clear();
        dgvDevices.ClearSelection(); UpdateButtons(); txtDeviceName.Focus();
    }
    private void UpdateButtons()
    {
        btnUpdate.Enabled = _selected != null; btnDelete.Enabled = _selected != null;
        btnAdd.Enabled = _selected == null;
    }
}
