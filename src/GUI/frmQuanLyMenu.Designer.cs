using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilliardsClub.GUI
{
    partial class frmQuanLyMenu
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;

        private Panel pnlBody;
        private DataGridView dgvMenu;
        private DataGridViewTextBoxColumn colMaDV;
        private DataGridViewTextBoxColumn colTenDV;
        private DataGridViewTextBoxColumn colLoaiDV;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colTonKho;

        private Panel pnlForm;
        private Label lblFormTitle;
        private Label lblTenDV;
        private TextBox txtTenDV;
        private Label lblLoaiDV;
        private ComboBox cboLoaiDV;
        private Label lblDonGia;
        private NumericUpDown nudDonGia;
        private Label lblTonKho;
        private NumericUpDown nudTonKho;

        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;

        private GroupBox grpNhapKho;
        private Label lblSoLuongNhap;
        private NumericUpDown nudSoLuongNhap;
        private Button btnNhapKho;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();

            this.pnlBody = new Panel();
            this.dgvMenu = new DataGridView();
            this.colMaDV = new DataGridViewTextBoxColumn();
            this.colTenDV = new DataGridViewTextBoxColumn();
            this.colLoaiDV = new DataGridViewTextBoxColumn();
            this.colDonGia = new DataGridViewTextBoxColumn();
            this.colTonKho = new DataGridViewTextBoxColumn();

            this.pnlForm = new Panel();
            this.lblFormTitle = new Label();
            this.lblTenDV = new Label();
            this.txtTenDV = new TextBox();
            this.lblLoaiDV = new Label();
            this.cboLoaiDV = new ComboBox();
            this.lblDonGia = new Label();
            this.nudDonGia = new NumericUpDown();
            this.lblTonKho = new Label();
            this.nudTonKho = new NumericUpDown();

            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();

            this.grpNhapKho = new GroupBox();
            this.lblSoLuongNhap = new Label();
            this.nudSoLuongNhap = new NumericUpDown();
            this.btnNhapKho = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDonGia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTonKho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongNhap)).BeginInit();
            this.SuspendLayout();

            this.Text = "Quản lý Menu Dịch vụ & Tồn kho";
            this.ClientSize = new Size(980, 610);
            this.MinimumSize = new Size(920, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 9.5F);
            this.Load += new EventHandler(this.frmQuanLyMenu_Load);

            // Header
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 64;
            this.pnlHeader.BackColor = Color.FromArgb(15, 23, 42);

            this.lblTitle.Text = "QUẢN LÝ MENU DỊCH VỤ && TỒN KHO";
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(20, 10);
            this.lblTitle.AutoSize = true;

            this.lblSubtitle.Text = "Thêm, sửa, xóa đồ uống / đồ ăn / phụ kiện và nhập thêm hàng tồn kho (dòng đỏ: tồn kho ≤ 10)";
            this.lblSubtitle.Font = new Font("Segoe UI", 8.8F);
            this.lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblSubtitle.Location = new Point(21, 38);
            this.lblSubtitle.AutoSize = true;

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // Body
            this.pnlBody.Dock = DockStyle.Fill;
            this.pnlBody.Padding = new Padding(14);

            // Right Form Panel
            this.pnlForm.Dock = DockStyle.Right;
            this.pnlForm.Width = 340;
            this.pnlForm.BackColor = Color.White;
            this.pnlForm.BorderStyle = BorderStyle.FixedSingle;

            this.lblFormTitle.Text = "THÔNG TIN DỊCH VỤ";
            this.lblFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblFormTitle.Location = new Point(16, 14);
            this.lblFormTitle.AutoSize = true;

            this.lblTenDV.Text = "Tên dịch vụ:";
            this.lblTenDV.Location = new Point(16, 50);
            this.lblTenDV.AutoSize = true;

            this.txtTenDV.Location = new Point(16, 72);
            this.txtTenDV.Size = new Size(304, 26);

            this.lblLoaiDV.Text = "Loại dịch vụ:";
            this.lblLoaiDV.Location = new Point(16, 108);
            this.lblLoaiDV.AutoSize = true;

            this.cboLoaiDV.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLoaiDV.Location = new Point(16, 130);
            this.cboLoaiDV.Size = new Size(304, 26);
            this.cboLoaiDV.Items.AddRange(new object[] { "Đồ uống", "Đồ ăn", "Phụ kiện" });

            this.lblDonGia.Text = "Đơn giá (VNĐ):";
            this.lblDonGia.Location = new Point(16, 166);
            this.lblDonGia.AutoSize = true;

            this.nudDonGia.Location = new Point(16, 188);
            this.nudDonGia.Size = new Size(304, 26);
            this.nudDonGia.Minimum = 0;
            this.nudDonGia.Maximum = 10000000;
            this.nudDonGia.Increment = 1000;
            this.nudDonGia.ThousandsSeparator = true;

            this.lblTonKho.Text = "Số lượng tồn kho:";
            this.lblTonKho.Location = new Point(16, 224);
            this.lblTonKho.AutoSize = true;

            this.nudTonKho.Location = new Point(16, 246);
            this.nudTonKho.Size = new Size(304, 26);
            this.nudTonKho.Minimum = 0;
            this.nudTonKho.Maximum = 100000;

            this.btnThem.Text = "Thêm mới";
            this.btnThem.Location = new Point(16, 290);
            this.btnThem.Size = new Size(146, 36);
            this.btnThem.BackColor = Color.FromArgb(40, 167, 69);
            this.btnThem.ForeColor = Color.White;
            this.btnThem.FlatStyle = FlatStyle.Flat;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnThem.Cursor = Cursors.Hand;
            this.btnThem.Click += new EventHandler(this.btnThem_Click);

            this.btnSua.Text = "Cập nhật";
            this.btnSua.Location = new Point(174, 290);
            this.btnSua.Size = new Size(146, 36);
            this.btnSua.BackColor = Color.FromArgb(37, 99, 235);
            this.btnSua.ForeColor = Color.White;
            this.btnSua.FlatStyle = FlatStyle.Flat;
            this.btnSua.FlatAppearance.BorderSize = 0;
            this.btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnSua.Cursor = Cursors.Hand;
            this.btnSua.Click += new EventHandler(this.btnSua_Click);

            this.btnXoa.Text = "Xóa";
            this.btnXoa.Location = new Point(16, 336);
            this.btnXoa.Size = new Size(146, 36);
            this.btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            this.btnXoa.ForeColor = Color.White;
            this.btnXoa.FlatStyle = FlatStyle.Flat;
            this.btnXoa.FlatAppearance.BorderSize = 0;
            this.btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnXoa.Cursor = Cursors.Hand;
            this.btnXoa.Click += new EventHandler(this.btnXoa_Click);

            this.btnLamMoi.Text = "Làm mới form";
            this.btnLamMoi.Location = new Point(174, 336);
            this.btnLamMoi.Size = new Size(146, 36);
            this.btnLamMoi.BackColor = Color.FromArgb(100, 116, 139);
            this.btnLamMoi.ForeColor = Color.White;
            this.btnLamMoi.FlatStyle = FlatStyle.Flat;
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnLamMoi.Cursor = Cursors.Hand;
            this.btnLamMoi.Click += new EventHandler(this.btnLamMoi_Click);

            // Quick Stock Import Group
            this.grpNhapKho.Text = "Nhập nhanh tồn kho cho món đang chọn";
            this.grpNhapKho.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpNhapKho.Location = new Point(16, 392);
            this.grpNhapKho.Size = new Size(304, 108);

            this.lblSoLuongNhap.Text = "Số lượng nhập thêm:";
            this.lblSoLuongNhap.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblSoLuongNhap.Location = new Point(12, 30);
            this.lblSoLuongNhap.AutoSize = true;

            this.nudSoLuongNhap.Location = new Point(150, 27);
            this.nudSoLuongNhap.Size = new Size(138, 25);
            this.nudSoLuongNhap.Minimum = 1;
            this.nudSoLuongNhap.Maximum = 10000;
            this.nudSoLuongNhap.Value = 20;

            this.btnNhapKho.Text = "+ Nhập thêm tồn kho";
            this.btnNhapKho.Location = new Point(12, 62);
            this.btnNhapKho.Size = new Size(276, 34);
            this.btnNhapKho.BackColor = Color.FromArgb(16, 185, 129);
            this.btnNhapKho.ForeColor = Color.White;
            this.btnNhapKho.FlatStyle = FlatStyle.Flat;
            this.btnNhapKho.FlatAppearance.BorderSize = 0;
            this.btnNhapKho.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnNhapKho.Cursor = Cursors.Hand;
            this.btnNhapKho.Click += new EventHandler(this.btnNhapKho_Click);

            this.grpNhapKho.Controls.Add(this.lblSoLuongNhap);
            this.grpNhapKho.Controls.Add(this.nudSoLuongNhap);
            this.grpNhapKho.Controls.Add(this.btnNhapKho);

            this.pnlForm.Controls.Add(this.lblFormTitle);
            this.pnlForm.Controls.Add(this.lblTenDV);
            this.pnlForm.Controls.Add(this.txtTenDV);
            this.pnlForm.Controls.Add(this.lblLoaiDV);
            this.pnlForm.Controls.Add(this.cboLoaiDV);
            this.pnlForm.Controls.Add(this.lblDonGia);
            this.pnlForm.Controls.Add(this.nudDonGia);
            this.pnlForm.Controls.Add(this.lblTonKho);
            this.pnlForm.Controls.Add(this.nudTonKho);
            this.pnlForm.Controls.Add(this.btnThem);
            this.pnlForm.Controls.Add(this.btnSua);
            this.pnlForm.Controls.Add(this.btnXoa);
            this.pnlForm.Controls.Add(this.btnLamMoi);
            this.pnlForm.Controls.Add(this.grpNhapKho);

            // Left DataGridView
            Panel pnlGridWrap = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 0, 14, 0)
            };

            this.dgvMenu.Dock = DockStyle.Fill;
            this.dgvMenu.AutoGenerateColumns = false;
            this.dgvMenu.AllowUserToAddRows = false;
            this.dgvMenu.AllowUserToDeleteRows = false;
            this.dgvMenu.ReadOnly = true;
            this.dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenu.MultiSelect = false;
            this.dgvMenu.RowHeadersVisible = false;
            this.dgvMenu.BackgroundColor = Color.White;
            this.dgvMenu.BorderStyle = BorderStyle.FixedSingle;
            this.dgvMenu.EnableHeadersVisualStyles = false;
            this.dgvMenu.ColumnHeadersHeight = 34;
            this.dgvMenu.RowTemplate.Height = 30;
            this.dgvMenu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            this.dgvMenu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvMenu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvMenu.SelectionChanged += new EventHandler(this.dgvMenu_SelectionChanged);
            this.dgvMenu.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgvMenu_CellFormatting);

            this.colMaDV.DataPropertyName = "MaDV";
            this.colMaDV.HeaderText = "Mã";
            this.colMaDV.Name = "colMaDV";
            this.colMaDV.Width = 55;
            this.colMaDV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            this.colTenDV.DataPropertyName = "TenDV";
            this.colTenDV.HeaderText = "Tên dịch vụ";
            this.colTenDV.Name = "colTenDV";
            this.colTenDV.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            this.colLoaiDV.DataPropertyName = "LoaiDV";
            this.colLoaiDV.HeaderText = "Loại dịch vụ";
            this.colLoaiDV.Name = "colLoaiDV";
            this.colLoaiDV.Width = 100;

            this.colDonGia.DataPropertyName = "DonGia";
            this.colDonGia.HeaderText = "Đơn giá (VNĐ)";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.Width = 115;
            this.colDonGia.DefaultCellStyle.Format = "N0";
            this.colDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            this.colTonKho.DataPropertyName = "TonKho";
            this.colTonKho.HeaderText = "Tồn kho";
            this.colTonKho.Name = "colTonKho";
            this.colTonKho.Width = 85;
            this.colTonKho.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            this.dgvMenu.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colMaDV, this.colTenDV, this.colLoaiDV, this.colDonGia, this.colTonKho
            });

            pnlGridWrap.Controls.Add(this.dgvMenu);
            this.pnlBody.Controls.Add(pnlGridWrap);
            this.pnlBody.Controls.Add(this.pnlForm);

            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);

            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDonGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTonKho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongNhap)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
