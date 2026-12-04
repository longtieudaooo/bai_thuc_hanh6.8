using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilliardsClub.GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblAppTitle;
        private Label lblAppSubTitle;
        private Button btnQuanLyMenu;
        private Button btnThongKe;
        private Button btnLamMoi;

        private Panel pnlMainBody;
        private Panel pnlLeft;
        private Panel pnlLegend;
        private Label lblMapHeading;
        private Label lblLegendTrong;
        private Label lblLegendDangChoi;
        private Label lblLegendBaoTri;
        private Label lblClock;
        private FlowLayoutPanel flpBanBida;

        private Panel pnlRight;
        private Panel pnlTableInfo;
        private Label lblSelectedBanTitle;
        private Label lblBanDetail;
        private Label lblGioVao;
        private Label lblThoiGianChoi;
        private Button btnMoBan;
        private Button btnThanhToan;
        private Label lblChuyenBan;
        private ComboBox cboBanDich;
        private Button btnChuyenBan;

        private Panel pnlOrderHeader;
        private Label lblOrderTitle;
        private Label lblChonDichVu;
        private ComboBox cboDichVu;
        private Label lblSoLuong;
        private NumericUpDown nudSoLuong;
        private Button btnThemMon;
        private Button btnGiamMon;
        private Button btnXoaMon;

        private DataGridView dgvChiTietHD;
        private DataGridViewTextBoxColumn colMaDV;
        private DataGridViewTextBoxColumn colTenDV;
        private DataGridViewTextBoxColumn colLoaiDV;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colThanhTien;

        private Panel pnlFooterSummary;
        private Label lblTienGioTitle;
        private Label lblTienGioValue;
        private Label lblTienDVTitle;
        private Label lblTienDVValue;
        private Label lblTongTamTinhTitle;
        private Label lblTongTamTinhValue;

        private Timer tmrDongHo;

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
            this.components = new System.ComponentModel.Container();
            this.tmrDongHo = new Timer(this.components);

            this.pnlHeader = new Panel();
            this.lblAppTitle = new Label();
            this.lblAppSubTitle = new Label();
            this.btnQuanLyMenu = new Button();
            this.btnThongKe = new Button();
            this.btnLamMoi = new Button();

            this.pnlMainBody = new Panel();
            this.pnlLeft = new Panel();
            this.pnlLegend = new Panel();
            this.lblMapHeading = new Label();
            this.lblLegendTrong = new Label();
            this.lblLegendDangChoi = new Label();
            this.lblLegendBaoTri = new Label();
            this.lblClock = new Label();
            this.flpBanBida = new FlowLayoutPanel();

            this.pnlRight = new Panel();
            this.pnlTableInfo = new Panel();
            this.lblSelectedBanTitle = new Label();
            this.lblBanDetail = new Label();
            this.lblGioVao = new Label();
            this.lblThoiGianChoi = new Label();
            this.btnMoBan = new Button();
            this.btnThanhToan = new Button();
            this.lblChuyenBan = new Label();
            this.cboBanDich = new ComboBox();
            this.btnChuyenBan = new Button();

            this.pnlOrderHeader = new Panel();
            this.lblOrderTitle = new Label();
            this.lblChonDichVu = new Label();
            this.cboDichVu = new ComboBox();
            this.lblSoLuong = new Label();
            this.nudSoLuong = new NumericUpDown();
            this.btnThemMon = new Button();
            this.btnGiamMon = new Button();
            this.btnXoaMon = new Button();

            this.dgvChiTietHD = new DataGridView();
            this.colMaDV = new DataGridViewTextBoxColumn();
            this.colTenDV = new DataGridViewTextBoxColumn();
            this.colLoaiDV = new DataGridViewTextBoxColumn();
            this.colSoLuong = new DataGridViewTextBoxColumn();
            this.colDonGia = new DataGridViewTextBoxColumn();
            this.colThanhTien = new DataGridViewTextBoxColumn();

            this.pnlFooterSummary = new Panel();
            this.lblTienGioTitle = new Label();
            this.lblTienGioValue = new Label();
            this.lblTienDVTitle = new Label();
            this.lblTienDVValue = new Label();
            this.lblTongTamTinhTitle = new Label();
            this.lblTongTamTinhValue = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietHD)).BeginInit();
            this.SuspendLayout();

            // Form properties
            this.Text = "Hệ thống Quản lý Bàn Bida & Dịch vụ Giải trí - Billiards Club Pro";
            this.ClientSize = new Size(1340, 780);
            this.MinimumSize = new Size(1200, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.Load += new EventHandler(this.frmMain_Load);

            // Timer
            this.tmrDongHo.Interval = 1000;
            this.tmrDongHo.Tick += new EventHandler(this.tmrDongHo_Tick);

            // =================================================================
            // HEADER BAR
            // =================================================================
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Size = new Size(1340, 68);
            this.pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            this.pnlHeader.Padding = new Padding(18, 8, 18, 8);

            this.lblAppTitle.Text = "BILLIARDS CLUB MANAGEMENT";
            this.lblAppTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblAppTitle.ForeColor = Color.White;
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Location = new Point(20, 10);

            this.lblAppSubTitle.Text = "Hệ thống Quản lý Bàn Bida, Gọi Dịch vụ && Báo cáo Doanh thu  •  D19CNPM3 - Lại Thành Long";
            this.lblAppSubTitle.Font = new Font("Segoe UI", 8.8F, FontStyle.Regular);
            this.lblAppSubTitle.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblAppSubTitle.AutoSize = true;
            this.lblAppSubTitle.Location = new Point(22, 40);

            FlowLayoutPanel flpHeaderButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 500,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 6, 0, 0)
            };

            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Text = "Báo cáo && Thống kê";
            this.btnThongKe.Size = new Size(176, 40);
            this.btnThongKe.Margin = new Padding(10, 0, 0, 0);
            this.btnThongKe.BackColor = Color.FromArgb(37, 99, 235);
            this.btnThongKe.ForeColor = Color.White;
            this.btnThongKe.FlatStyle = FlatStyle.Flat;
            this.btnThongKe.FlatAppearance.BorderSize = 0;
            this.btnThongKe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnThongKe.Cursor = Cursors.Hand;
            this.btnThongKe.Click += new EventHandler(this.btnThongKe_Click);

            this.btnQuanLyMenu.Name = "btnQuanLyMenu";
            this.btnQuanLyMenu.Text = "Quản lý Menu && Kho";
            this.btnQuanLyMenu.Size = new Size(176, 40);
            this.btnQuanLyMenu.Margin = new Padding(10, 0, 0, 0);
            this.btnQuanLyMenu.BackColor = Color.FromArgb(16, 185, 129);
            this.btnQuanLyMenu.ForeColor = Color.White;
            this.btnQuanLyMenu.FlatStyle = FlatStyle.Flat;
            this.btnQuanLyMenu.FlatAppearance.BorderSize = 0;
            this.btnQuanLyMenu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnQuanLyMenu.Cursor = Cursors.Hand;
            this.btnQuanLyMenu.Click += new EventHandler(this.btnQuanLyMenu_Click);

            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Size = new Size(102, 40);
            this.btnLamMoi.Margin = new Padding(0);
            this.btnLamMoi.BackColor = Color.FromArgb(51, 65, 85);
            this.btnLamMoi.ForeColor = Color.White;
            this.btnLamMoi.FlatStyle = FlatStyle.Flat;
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnLamMoi.Cursor = Cursors.Hand;
            this.btnLamMoi.Click += new EventHandler(this.btnLamMoi_Click);

            flpHeaderButtons.Controls.Add(this.btnThongKe);
            flpHeaderButtons.Controls.Add(this.btnQuanLyMenu);
            flpHeaderButtons.Controls.Add(this.btnLamMoi);

            this.pnlHeader.Controls.Add(this.lblAppTitle);
            this.pnlHeader.Controls.Add(this.lblAppSubTitle);
            this.pnlHeader.Controls.Add(flpHeaderButtons);

            // =================================================================
            // MAIN BODY
            // =================================================================
            this.pnlMainBody.Dock = DockStyle.Fill;
            this.pnlMainBody.Padding = new Padding(14);
            this.pnlMainBody.BackColor = Color.FromArgb(241, 245, 249);

            // =================================================================
            // RIGHT PANEL (Chi tiết bàn & Gọi dịch vụ) - Fixed width 515px
            // =================================================================
            this.pnlRight.Dock = DockStyle.Right;
            this.pnlRight.Width = 515;
            this.pnlRight.BackColor = Color.White;
            this.pnlRight.Padding = new Padding(14);

            // --- Table Info Card ---
            this.pnlTableInfo.Dock = DockStyle.Top;
            this.pnlTableInfo.Height = 205;
            this.pnlTableInfo.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlTableInfo.BorderStyle = BorderStyle.FixedSingle;

            this.lblSelectedBanTitle.Text = "CHƯA CHỌN BÀN";
            this.lblSelectedBanTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblSelectedBanTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblSelectedBanTitle.Location = new Point(14, 10);
            this.lblSelectedBanTitle.AutoSize = true;

            this.lblBanDetail.Text = "Nhấp vào một bàn trên sơ đồ để thao tác mở bàn, gọi món hoặc thanh toán.";
            this.lblBanDetail.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblBanDetail.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblBanDetail.Location = new Point(14, 38);
            this.lblBanDetail.Size = new Size(458, 22);

            this.lblGioVao.Text = "Giờ bắt đầu: --:--:--";
            this.lblGioVao.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblGioVao.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblGioVao.Location = new Point(14, 65);
            this.lblGioVao.AutoSize = true;

            this.lblThoiGianChoi.Text = "Đã chơi: 00:00:00";
            this.lblThoiGianChoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblThoiGianChoi.ForeColor = Color.FromArgb(220, 53, 69);
            this.lblThoiGianChoi.Location = new Point(250, 64);
            this.lblThoiGianChoi.AutoSize = true;

            this.btnMoBan.Name = "btnMoBan";
            this.btnMoBan.Text = "MỞ BÀN";
            this.btnMoBan.Size = new Size(218, 40);
            this.btnMoBan.Location = new Point(14, 96);
            this.btnMoBan.BackColor = Color.FromArgb(40, 167, 69);
            this.btnMoBan.ForeColor = Color.White;
            this.btnMoBan.FlatStyle = FlatStyle.Flat;
            this.btnMoBan.FlatAppearance.BorderSize = 0;
            this.btnMoBan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnMoBan.Cursor = Cursors.Hand;
            this.btnMoBan.Click += new EventHandler(this.btnMoBan_Click);

            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Text = "THANH TOÁN";
            this.btnThanhToan.Size = new Size(218, 40);
            this.btnThanhToan.Location = new Point(248, 96);
            this.btnThanhToan.BackColor = Color.FromArgb(234, 88, 12);
            this.btnThanhToan.ForeColor = Color.White;
            this.btnThanhToan.FlatStyle = FlatStyle.Flat;
            this.btnThanhToan.FlatAppearance.BorderSize = 0;
            this.btnThanhToan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnThanhToan.Cursor = Cursors.Hand;
            this.btnThanhToan.Click += new EventHandler(this.btnThanhToan_Click);

            this.lblChuyenBan.Text = "Chuyển sang bàn trống:";
            this.lblChuyenBan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblChuyenBan.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblChuyenBan.Location = new Point(14, 154);
            this.lblChuyenBan.AutoSize = true;

            this.cboBanDich.Name = "cboBanDich";
            this.cboBanDich.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboBanDich.Location = new Point(165, 150);
            this.cboBanDich.Size = new Size(192, 26);

            this.btnChuyenBan.Name = "btnChuyenBan";
            this.btnChuyenBan.Text = "Chuyển bàn";
            this.btnChuyenBan.Size = new Size(102, 30);
            this.btnChuyenBan.Location = new Point(364, 148);
            this.btnChuyenBan.BackColor = Color.FromArgb(71, 85, 105);
            this.btnChuyenBan.ForeColor = Color.White;
            this.btnChuyenBan.FlatStyle = FlatStyle.Flat;
            this.btnChuyenBan.FlatAppearance.BorderSize = 0;
            this.btnChuyenBan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnChuyenBan.Cursor = Cursors.Hand;
            this.btnChuyenBan.Click += new EventHandler(this.btnChuyenBan_Click);

            this.pnlTableInfo.Controls.Add(this.lblSelectedBanTitle);
            this.pnlTableInfo.Controls.Add(this.lblBanDetail);
            this.pnlTableInfo.Controls.Add(this.lblGioVao);
            this.pnlTableInfo.Controls.Add(this.lblThoiGianChoi);
            this.pnlTableInfo.Controls.Add(this.btnMoBan);
            this.pnlTableInfo.Controls.Add(this.btnThanhToan);
            this.pnlTableInfo.Controls.Add(this.lblChuyenBan);
            this.pnlTableInfo.Controls.Add(this.cboBanDich);
            this.pnlTableInfo.Controls.Add(this.btnChuyenBan);

            // --- Order Controls Section ---
            this.pnlOrderHeader.Dock = DockStyle.Top;
            this.pnlOrderHeader.Height = 114;
            this.pnlOrderHeader.BackColor = Color.White;

            this.lblOrderTitle.Text = "GỌI ĐỒ UỐNG / ĐỒ ĂN / THUÊ PHỤ KIỆN";
            this.lblOrderTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblOrderTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblOrderTitle.Location = new Point(2, 12);
            this.lblOrderTitle.AutoSize = true;

            this.lblChonDichVu.Text = "Dịch vụ:";
            this.lblChonDichVu.Location = new Point(2, 42);
            this.lblChonDichVu.AutoSize = true;

            this.cboDichVu.Name = "cboDichVu";
            this.cboDichVu.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboDichVu.Location = new Point(62, 38);
            this.cboDichVu.Size = new Size(305, 26);

            this.lblSoLuong.Text = "SL:";
            this.lblSoLuong.Location = new Point(375, 42);
            this.lblSoLuong.AutoSize = true;

            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Minimum = 1;
            this.nudSoLuong.Maximum = 99;
            this.nudSoLuong.Value = 1;
            this.nudSoLuong.Location = new Point(404, 39);
            this.nudSoLuong.Size = new Size(78, 26);

            this.btnThemMon.Name = "btnThemMon";
            this.btnThemMon.Text = "+ Thêm món";
            this.btnThemMon.Size = new Size(165, 34);
            this.btnThemMon.Location = new Point(2, 72);
            this.btnThemMon.BackColor = Color.FromArgb(37, 99, 235);
            this.btnThemMon.ForeColor = Color.White;
            this.btnThemMon.FlatStyle = FlatStyle.Flat;
            this.btnThemMon.FlatAppearance.BorderSize = 0;
            this.btnThemMon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnThemMon.Cursor = Cursors.Hand;
            this.btnThemMon.Click += new EventHandler(this.btnThemMon_Click);

            this.btnGiamMon.Name = "btnGiamMon";
            this.btnGiamMon.Text = "- Giảm 1";
            this.btnGiamMon.Size = new Size(148, 34);
            this.btnGiamMon.Location = new Point(176, 72);
            this.btnGiamMon.BackColor = Color.FromArgb(245, 158, 11);
            this.btnGiamMon.ForeColor = Color.White;
            this.btnGiamMon.FlatStyle = FlatStyle.Flat;
            this.btnGiamMon.FlatAppearance.BorderSize = 0;
            this.btnGiamMon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnGiamMon.Cursor = Cursors.Hand;
            this.btnGiamMon.Click += new EventHandler(this.btnGiamMon_Click);

            this.btnXoaMon.Name = "btnXoaMon";
            this.btnXoaMon.Text = "Xóa món";
            this.btnXoaMon.Size = new Size(148, 34);
            this.btnXoaMon.Location = new Point(334, 72);
            this.btnXoaMon.BackColor = Color.FromArgb(220, 53, 69);
            this.btnXoaMon.ForeColor = Color.White;
            this.btnXoaMon.FlatStyle = FlatStyle.Flat;
            this.btnXoaMon.FlatAppearance.BorderSize = 0;
            this.btnXoaMon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnXoaMon.Cursor = Cursors.Hand;
            this.btnXoaMon.Click += new EventHandler(this.btnXoaMon_Click);

            this.pnlOrderHeader.Controls.Add(this.lblOrderTitle);
            this.pnlOrderHeader.Controls.Add(this.lblChonDichVu);
            this.pnlOrderHeader.Controls.Add(this.cboDichVu);
            this.pnlOrderHeader.Controls.Add(this.lblSoLuong);
            this.pnlOrderHeader.Controls.Add(this.nudSoLuong);
            this.pnlOrderHeader.Controls.Add(this.btnThemMon);
            this.pnlOrderHeader.Controls.Add(this.btnGiamMon);
            this.pnlOrderHeader.Controls.Add(this.btnXoaMon);

            // --- Footer Summary ---
            this.pnlFooterSummary.Dock = DockStyle.Bottom;
            this.pnlFooterSummary.Height = 104;
            this.pnlFooterSummary.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlFooterSummary.BorderStyle = BorderStyle.FixedSingle;

            this.lblTienGioTitle.Text = "Tiền giờ chơi tạm tính (block 15p):";
            this.lblTienGioTitle.Location = new Point(12, 10);
            this.lblTienGioTitle.AutoSize = true;
            this.lblTienGioTitle.ForeColor = Color.FromArgb(71, 85, 105);

            this.lblTienGioValue.Text = "0 VNĐ";
            this.lblTienGioValue.Location = new Point(315, 10);
            this.lblTienGioValue.Size = new Size(155, 22);
            this.lblTienGioValue.TextAlign = ContentAlignment.MiddleRight;
            this.lblTienGioValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            this.lblTienDVTitle.Text = "Tổng tiền dịch vụ:";
            this.lblTienDVTitle.Location = new Point(12, 36);
            this.lblTienDVTitle.AutoSize = true;
            this.lblTienDVTitle.ForeColor = Color.FromArgb(71, 85, 105);

            this.lblTienDVValue.Text = "0 VNĐ";
            this.lblTienDVValue.Location = new Point(315, 36);
            this.lblTienDVValue.Size = new Size(155, 22);
            this.lblTienDVValue.TextAlign = ContentAlignment.MiddleRight;
            this.lblTienDVValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            this.lblTongTamTinhTitle.Text = "TỔNG TẠM TÍNH:";
            this.lblTongTamTinhTitle.Location = new Point(12, 66);
            this.lblTongTamTinhTitle.AutoSize = true;
            this.lblTongTamTinhTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTongTamTinhTitle.ForeColor = Color.FromArgb(15, 23, 42);

            this.lblTongTamTinhValue.Text = "0 VNĐ";
            this.lblTongTamTinhValue.Location = new Point(265, 64);
            this.lblTongTamTinhValue.Size = new Size(205, 28);
            this.lblTongTamTinhValue.TextAlign = ContentAlignment.MiddleRight;
            this.lblTongTamTinhValue.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTongTamTinhValue.ForeColor = Color.FromArgb(220, 38, 38);

            this.pnlFooterSummary.Controls.Add(this.lblTienGioTitle);
            this.pnlFooterSummary.Controls.Add(this.lblTienGioValue);
            this.pnlFooterSummary.Controls.Add(this.lblTienDVTitle);
            this.pnlFooterSummary.Controls.Add(this.lblTienDVValue);
            this.pnlFooterSummary.Controls.Add(this.lblTongTamTinhTitle);
            this.pnlFooterSummary.Controls.Add(this.lblTongTamTinhValue);

            // --- DataGridView ChiTietHoaDon (AutoGenerateColumns = false) ---
            this.dgvChiTietHD.Name = "dgvChiTietHD";
            this.dgvChiTietHD.Dock = DockStyle.Fill;
            this.dgvChiTietHD.AutoGenerateColumns = false;
            this.dgvChiTietHD.AllowUserToAddRows = false;
            this.dgvChiTietHD.AllowUserToDeleteRows = false;
            this.dgvChiTietHD.ReadOnly = true;
            this.dgvChiTietHD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTietHD.MultiSelect = false;
            this.dgvChiTietHD.RowHeadersVisible = false;
            this.dgvChiTietHD.BackgroundColor = Color.White;
            this.dgvChiTietHD.BorderStyle = BorderStyle.FixedSingle;
            this.dgvChiTietHD.EnableHeadersVisualStyles = false;
            this.dgvChiTietHD.ColumnHeadersHeight = 34;
            this.dgvChiTietHD.RowTemplate.Height = 30;
            this.dgvChiTietHD.GridColor = Color.FromArgb(226, 232, 240);
            this.dgvChiTietHD.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            this.dgvChiTietHD.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvChiTietHD.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            this.dgvChiTietHD.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            this.dgvChiTietHD.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvChiTietHD.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            this.dgvChiTietHD.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            this.dgvChiTietHD.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);

            this.colMaDV.DataPropertyName = "MaDV";
            this.colMaDV.Name = "colMaDV";
            this.colMaDV.Visible = false;

            this.colTenDV.DataPropertyName = "TenDV";
            this.colTenDV.HeaderText = "Tên dịch vụ";
            this.colTenDV.Name = "colTenDV";
            this.colTenDV.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            this.colLoaiDV.DataPropertyName = "LoaiDV";
            this.colLoaiDV.HeaderText = "Loại";
            this.colLoaiDV.Name = "colLoaiDV";
            this.colLoaiDV.Width = 76;

            this.colSoLuong.DataPropertyName = "SoLuong";
            this.colSoLuong.HeaderText = "SL";
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.Width = 42;
            this.colSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            this.colDonGia.DataPropertyName = "DonGia";
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.Width = 76;
            this.colDonGia.DefaultCellStyle.Format = "N0";
            this.colDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            this.colThanhTien.DataPropertyName = "ThanhTien";
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.Width = 88;
            this.colThanhTien.DefaultCellStyle.Format = "N0";
            this.colThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colThanhTien.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.dgvChiTietHD.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colMaDV, this.colTenDV, this.colLoaiDV, this.colSoLuong, this.colDonGia, this.colThanhTien
            });

            // Note docking order inside pnlRight: Fill first, then Bottom, then Top (reverse visual order)
            this.pnlRight.Controls.Add(this.dgvChiTietHD);
            this.pnlRight.Controls.Add(this.pnlFooterSummary);
            this.pnlRight.Controls.Add(this.pnlOrderHeader);
            this.pnlRight.Controls.Add(this.pnlTableInfo);

            // =================================================================
            // LEFT PANEL (Sơ đồ bàn trực quan)
            // =================================================================
            this.pnlLeft.Dock = DockStyle.Fill;
            this.pnlLeft.Padding = new Padding(0, 0, 14, 0);
            this.pnlLeft.BackColor = Color.FromArgb(241, 245, 249);

            this.pnlLegend.Dock = DockStyle.Top;
            this.pnlLegend.Height = 54;
            this.pnlLegend.BackColor = Color.White;
            this.pnlLegend.Padding = new Padding(14, 10, 14, 10);

            this.lblMapHeading.Text = "SƠ ĐỒ BÀN BIDA";
            this.lblMapHeading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblMapHeading.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblMapHeading.Location = new Point(14, 15);
            this.lblMapHeading.AutoSize = true;

            this.lblLegendTrong.Text = "■ Trống (0)";
            this.lblLegendTrong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblLegendTrong.ForeColor = Color.FromArgb(40, 167, 69);
            this.lblLegendTrong.Location = new Point(185, 17);
            this.lblLegendTrong.AutoSize = true;

            this.lblLegendDangChoi.Text = "■ Đang chơi (0)";
            this.lblLegendDangChoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblLegendDangChoi.ForeColor = Color.FromArgb(220, 53, 69);
            this.lblLegendDangChoi.Location = new Point(300, 17);
            this.lblLegendDangChoi.AutoSize = true;

            this.lblLegendBaoTri.Text = "■ Bảo trì (0)";
            this.lblLegendBaoTri.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblLegendBaoTri.ForeColor = Color.FromArgb(108, 117, 125);
            this.lblLegendBaoTri.Location = new Point(442, 17);
            this.lblLegendBaoTri.AutoSize = true;

            this.lblClock.Text = "00:00:00";
            this.lblClock.Font = new Font("Segoe UI", 9.8F, FontStyle.Bold);
            this.lblClock.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblClock.Dock = DockStyle.Right;
            this.lblClock.Width = 195;
            this.lblClock.TextAlign = ContentAlignment.MiddleRight;

            this.pnlLegend.Controls.Add(this.lblMapHeading);
            this.pnlLegend.Controls.Add(this.lblLegendTrong);
            this.pnlLegend.Controls.Add(this.lblLegendDangChoi);
            this.pnlLegend.Controls.Add(this.lblLegendBaoTri);
            this.pnlLegend.Controls.Add(this.lblClock);

            this.flpBanBida.Name = "flpBanBida";
            this.flpBanBida.Dock = DockStyle.Fill;
            this.flpBanBida.AutoScroll = true;
            this.flpBanBida.BackColor = Color.White;
            this.flpBanBida.Padding = new Padding(14, 14, 14, 14);

            this.pnlLeft.Controls.Add(this.flpBanBida);
            this.pnlLeft.Controls.Add(this.pnlLegend);

            this.pnlMainBody.Controls.Add(this.pnlLeft);
            this.pnlMainBody.Controls.Add(this.pnlRight);

            this.Controls.Add(this.pnlMainBody);
            this.Controls.Add(this.pnlHeader);

            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietHD)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
