using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace BilliardsClub.GUI
{
    partial class frmStatistics
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;

        private Panel pnlFilter;
        private Label lblTuNgay;
        private DateTimePicker dtpTuNgay;
        private Label lblDenNgay;
        private DateTimePicker dtpDenNgay;
        private Label lblLoaiBan;
        private ComboBox cboLoaiBan;
        private Button btnThongKe;
        private Button btnXuatCSV;

        private TableLayoutPanel tlpKpi;
        private Panel cardTongDoanhThu;
        private Label lblKpiTongDoanhThuTitle;
        private Label lblKpiTongDoanhThuValue;
        private Panel cardDoanhThuGio;
        private Label lblKpiDoanhThuGioTitle;
        private Label lblKpiDoanhThuGioValue;
        private Panel cardDoanhThuDV;
        private Label lblKpiDoanhThuDVTitle;
        private Label lblKpiDoanhThuDVValue;
        private Panel cardTongLuotKhach;
        private Label lblKpiLuotKhachTitle;
        private Label lblKpiLuotKhachValue;

        private TabControl tabStatistics;
        private TabPage tabDoanhThu;
        private TabPage tabDichVuTonKho;

        // Tab 1 controls
        private TableLayoutPanel tlpTab1;
        private TableLayoutPanel tlpTab1Charts;
        private Chart chartDoanhThuNgay;
        private Chart chartLoaiBan;
        private Panel pnlHieuSuatBan;
        private Label lblHieuSuatTitle;
        private DataGridView dgvHieuSuatBan;
        private DataGridViewTextBoxColumn colHsMaBan;
        private DataGridViewTextBoxColumn colHsTenBan;
        private DataGridViewTextBoxColumn colHsLoaiBan;
        private DataGridViewTextBoxColumn colHsSoLuot;
        private DataGridViewTextBoxColumn colHsTongGio;
        private DataGridViewTextBoxColumn colHsDoanhThuGio;
        private DataGridViewTextBoxColumn colHsDoanhThuDV;
        private DataGridViewTextBoxColumn colHsTongCong;

        // Tab 2 controls
        private TableLayoutPanel tlpTab2;
        private TableLayoutPanel tlpTab2Charts;
        private Chart chartTopDichVu;
        private Chart chartKhungGio;
        private Panel pnlCanhBao;
        private Panel pnlCanhBaoHeader;
        private Label lblCanhBaoTitle;
        private Button btnXuatCSVTab2;
        private DataGridView dgvCanhBaoTonKho;
        private DataGridViewTextBoxColumn colCbMaDV;
        private DataGridViewTextBoxColumn colCbTenDV;
        private DataGridViewTextBoxColumn colCbLoaiDV;
        private DataGridViewTextBoxColumn colCbDonGia;
        private DataGridViewTextBoxColumn colCbTonKho;
        private DataGridViewTextBoxColumn colCbMucDo;
        private DataGridViewTextBoxColumn colCbDeXuat;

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

            this.pnlFilter = new Panel();
            this.lblTuNgay = new Label();
            this.dtpTuNgay = new DateTimePicker();
            this.lblDenNgay = new Label();
            this.dtpDenNgay = new DateTimePicker();
            this.lblLoaiBan = new Label();
            this.cboLoaiBan = new ComboBox();
            this.btnThongKe = new Button();
            this.btnXuatCSV = new Button();

            this.tlpKpi = new TableLayoutPanel();
            this.cardTongDoanhThu = new Panel();
            this.lblKpiTongDoanhThuTitle = new Label();
            this.lblKpiTongDoanhThuValue = new Label();
            this.cardDoanhThuGio = new Panel();
            this.lblKpiDoanhThuGioTitle = new Label();
            this.lblKpiDoanhThuGioValue = new Label();
            this.cardDoanhThuDV = new Panel();
            this.lblKpiDoanhThuDVTitle = new Label();
            this.lblKpiDoanhThuDVValue = new Label();
            this.cardTongLuotKhach = new Panel();
            this.lblKpiLuotKhachTitle = new Label();
            this.lblKpiLuotKhachValue = new Label();

            this.tabStatistics = new TabControl();
            this.tabDoanhThu = new TabPage();
            this.tabDichVuTonKho = new TabPage();

            this.tlpTab1 = new TableLayoutPanel();
            this.tlpTab1Charts = new TableLayoutPanel();
            this.chartDoanhThuNgay = new Chart();
            this.chartLoaiBan = new Chart();
            this.pnlHieuSuatBan = new Panel();
            this.lblHieuSuatTitle = new Label();
            this.dgvHieuSuatBan = new DataGridView();
            this.colHsMaBan = new DataGridViewTextBoxColumn();
            this.colHsTenBan = new DataGridViewTextBoxColumn();
            this.colHsLoaiBan = new DataGridViewTextBoxColumn();
            this.colHsSoLuot = new DataGridViewTextBoxColumn();
            this.colHsTongGio = new DataGridViewTextBoxColumn();
            this.colHsDoanhThuGio = new DataGridViewTextBoxColumn();
            this.colHsDoanhThuDV = new DataGridViewTextBoxColumn();
            this.colHsTongCong = new DataGridViewTextBoxColumn();

            this.tlpTab2 = new TableLayoutPanel();
            this.tlpTab2Charts = new TableLayoutPanel();
            this.chartTopDichVu = new Chart();
            this.chartKhungGio = new Chart();
            this.pnlCanhBao = new Panel();
            this.pnlCanhBaoHeader = new Panel();
            this.lblCanhBaoTitle = new Label();
            this.btnXuatCSVTab2 = new Button();
            this.dgvCanhBaoTonKho = new DataGridView();
            this.colCbMaDV = new DataGridViewTextBoxColumn();
            this.colCbTenDV = new DataGridViewTextBoxColumn();
            this.colCbLoaiDV = new DataGridViewTextBoxColumn();
            this.colCbDonGia = new DataGridViewTextBoxColumn();
            this.colCbTonKho = new DataGridViewTextBoxColumn();
            this.colCbMucDo = new DataGridViewTextBoxColumn();
            this.colCbDeXuat = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThuNgay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLoaiBan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopDichVu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKhungGio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuatBan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBaoTonKho)).BeginInit();
            this.SuspendLayout();

            // Form
            this.Text = "Báo cáo & Thống kê Kinh doanh - Billiards Club Pro";
            this.ClientSize = new Size(1340, 810);
            this.MinimumSize = new Size(1200, 740);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 9.5F);
            this.Load += new EventHandler(this.frmStatistics_Load);

            // =================================================================
            // HEADER
            // =================================================================
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 60;
            this.pnlHeader.BackColor = Color.FromArgb(15, 23, 42);

            this.lblTitle.Text = "BÁO CÁO && THỐNG KÊ KINH DOANH";
            this.lblTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(20, 8);
            this.lblTitle.AutoSize = true;

            this.lblSubtitle.Text = "Phân tích doanh thu theo ngày, cơ cấu loại bàn, hiệu suất khai thác, khung giờ cao điểm && cảnh báo tồn kho";
            this.lblSubtitle.Font = new Font("Segoe UI", 8.8F);
            this.lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblSubtitle.Location = new Point(21, 35);
            this.lblSubtitle.AutoSize = true;

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // =================================================================
            // FILTER BAR
            // =================================================================
            this.pnlFilter.Dock = DockStyle.Top;
            this.pnlFilter.Height = 56;
            this.pnlFilter.BackColor = Color.White;
            this.pnlFilter.Padding = new Padding(16, 10, 16, 10);

            this.lblTuNgay.Text = "Từ ngày:";
            this.lblTuNgay.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblTuNgay.Location = new Point(18, 18);
            this.lblTuNgay.AutoSize = true;

            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Format = DateTimePickerFormat.Custom;
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Location = new Point(84, 15);
            this.dtpTuNgay.Size = new Size(125, 26);

            this.lblDenNgay.Text = "Đến ngày:";
            this.lblDenNgay.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblDenNgay.Location = new Point(226, 18);
            this.lblDenNgay.AutoSize = true;

            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Format = DateTimePickerFormat.Custom;
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Location = new Point(302, 15);
            this.dtpDenNgay.Size = new Size(125, 26);

            this.lblLoaiBan.Text = "Loại bàn:";
            this.lblLoaiBan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblLoaiBan.Location = new Point(448, 18);
            this.lblLoaiBan.AutoSize = true;

            this.cboLoaiBan.Name = "cboLoaiBan";
            this.cboLoaiBan.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLoaiBan.Location = new Point(520, 15);
            this.cboLoaiBan.Size = new Size(165, 26);

            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.Location = new Point(704, 11);
            this.btnThongKe.Size = new Size(125, 34);
            this.btnThongKe.BackColor = Color.FromArgb(37, 99, 235);
            this.btnThongKe.ForeColor = Color.White;
            this.btnThongKe.FlatStyle = FlatStyle.Flat;
            this.btnThongKe.FlatAppearance.BorderSize = 0;
            this.btnThongKe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnThongKe.Cursor = Cursors.Hand;
            this.btnThongKe.Click += new EventHandler(this.btnThongKe_Click);

            this.btnXuatCSV.Name = "btnXuatCSV";
            this.btnXuatCSV.Text = "Xuất phiếu nhập kho (CSV)";
            this.btnXuatCSV.Dock = DockStyle.Right;
            this.btnXuatCSV.Width = 232;
            this.btnXuatCSV.BackColor = Color.FromArgb(220, 53, 69);
            this.btnXuatCSV.ForeColor = Color.White;
            this.btnXuatCSV.FlatStyle = FlatStyle.Flat;
            this.btnXuatCSV.FlatAppearance.BorderSize = 0;
            this.btnXuatCSV.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnXuatCSV.Cursor = Cursors.Hand;
            this.btnXuatCSV.Click += new EventHandler(this.btnXuatCSV_Click);

            this.pnlFilter.Controls.Add(this.lblTuNgay);
            this.pnlFilter.Controls.Add(this.dtpTuNgay);
            this.pnlFilter.Controls.Add(this.lblDenNgay);
            this.pnlFilter.Controls.Add(this.dtpDenNgay);
            this.pnlFilter.Controls.Add(this.lblLoaiBan);
            this.pnlFilter.Controls.Add(this.cboLoaiBan);
            this.pnlFilter.Controls.Add(this.btnThongKe);
            this.pnlFilter.Controls.Add(this.btnXuatCSV);

            // =================================================================
            // 4 KPI CARDS
            // =================================================================
            this.tlpKpi.Dock = DockStyle.Top;
            this.tlpKpi.Height = 96;
            this.tlpKpi.ColumnCount = 4;
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.Padding = new Padding(12, 10, 12, 8);
            this.tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            SetupKpiCard(this.cardTongDoanhThu, this.lblKpiTongDoanhThuTitle, this.lblKpiTongDoanhThuValue,
                "TỔNG DOANH THU", "0 VNĐ", Color.FromArgb(37, 99, 235));
            SetupKpiCard(this.cardDoanhThuGio, this.lblKpiDoanhThuGioTitle, this.lblKpiDoanhThuGioValue,
                "DOANH THU TIỀN GIỜ", "0 VNĐ", Color.FromArgb(16, 185, 129));
            SetupKpiCard(this.cardDoanhThuDV, this.lblKpiDoanhThuDVTitle, this.lblKpiDoanhThuDVValue,
                "DOANH THU DỊCH VỤ", "0 VNĐ", Color.FromArgb(124, 58, 237));
            SetupKpiCard(this.cardTongLuotKhach, this.lblKpiLuotKhachTitle, this.lblKpiLuotKhachValue,
                "TỔNG LƯỢT KHÁCH (HÓA ĐƠN)", "0 lượt", Color.FromArgb(234, 88, 12));

            this.tlpKpi.Controls.Add(this.cardTongDoanhThu, 0, 0);
            this.tlpKpi.Controls.Add(this.cardDoanhThuGio, 1, 0);
            this.tlpKpi.Controls.Add(this.cardDoanhThuDV, 2, 0);
            this.tlpKpi.Controls.Add(this.cardTongLuotKhach, 3, 0);

            // =================================================================
            // TAB CONTROL
            // =================================================================
            Panel pnlTabWrap = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 2, 12, 12)
            };

            this.tabStatistics.Name = "tabStatistics";
            this.tabStatistics.Dock = DockStyle.Fill;
            this.tabStatistics.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.tabStatistics.Padding = new Point(14, 6);

            // --- TAB 1: Doanh thu & Hiệu suất bàn ---
            this.tabDoanhThu.Name = "tabDoanhThu";
            this.tabDoanhThu.Text = "Doanh thu & Hiệu suất bàn";
            this.tabDoanhThu.BackColor = Color.FromArgb(241, 245, 249);
            this.tabDoanhThu.Padding = new Padding(8);

            this.tlpTab1.Dock = DockStyle.Fill;
            this.tlpTab1.ColumnCount = 1;
            this.tlpTab1.RowCount = 2;
            this.tlpTab1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpTab1.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            this.tlpTab1.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            this.tlpTab1Charts.Dock = DockStyle.Fill;
            this.tlpTab1Charts.ColumnCount = 2;
            this.tlpTab1Charts.RowCount = 1;
            this.tlpTab1Charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            this.tlpTab1Charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            this.tlpTab1Charts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            ConfigureChartContainer(this.chartDoanhThuNgay, new Padding(0, 0, 6, 6));
            ConfigureChartContainer(this.chartLoaiBan, new Padding(6, 0, 0, 6));

            this.tlpTab1Charts.Controls.Add(this.chartDoanhThuNgay, 0, 0);
            this.tlpTab1Charts.Controls.Add(this.chartLoaiBan, 1, 0);

            this.pnlHieuSuatBan.Dock = DockStyle.Fill;
            this.pnlHieuSuatBan.BackColor = Color.White;
            this.pnlHieuSuatBan.Padding = new Padding(10, 6, 10, 8);
            this.pnlHieuSuatBan.Margin = new Padding(0, 4, 0, 0);

            this.lblHieuSuatTitle.Dock = DockStyle.Top;
            this.lblHieuSuatTitle.Height = 28;
            this.lblHieuSuatTitle.Text = "HIỆU SUẤT KHAI THÁC TỪNG BÀN";
            this.lblHieuSuatTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblHieuSuatTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblHieuSuatTitle.TextAlign = ContentAlignment.MiddleLeft;

            ConfigureModernGrid(this.dgvHieuSuatBan);
            this.dgvHieuSuatBan.Name = "dgvHieuSuatBan";

            this.colHsMaBan.DataPropertyName = "MaBan";
            this.colHsMaBan.HeaderText = "Mã bàn";
            this.colHsMaBan.Width = 75;
            this.colHsMaBan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            this.colHsTenBan.DataPropertyName = "TenBan";
            this.colHsTenBan.HeaderText = "Tên bàn";
            this.colHsTenBan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            this.colHsLoaiBan.DataPropertyName = "LoaiBan";
            this.colHsLoaiBan.HeaderText = "Loại bàn";
            this.colHsLoaiBan.Width = 140;

            this.colHsSoLuot.DataPropertyName = "SoLuotMo";
            this.colHsSoLuot.HeaderText = "Số lượt mở";
            this.colHsSoLuot.Width = 105;
            this.colHsSoLuot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            this.colHsTongGio.DataPropertyName = "TongGioChoi";
            this.colHsTongGio.HeaderText = "Tổng giờ chơi";
            this.colHsTongGio.Width = 120;
            this.colHsTongGio.DefaultCellStyle.Format = "N2";
            this.colHsTongGio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            this.colHsDoanhThuGio.DataPropertyName = "DoanhThuGio";
            this.colHsDoanhThuGio.HeaderText = "Doanh thu giờ (đ)";
            this.colHsDoanhThuGio.Width = 155;
            this.colHsDoanhThuGio.DefaultCellStyle.Format = "N0";
            this.colHsDoanhThuGio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            this.colHsDoanhThuDV.DataPropertyName = "DoanhThuDV";
            this.colHsDoanhThuDV.HeaderText = "Doanh thu DV (đ)";
            this.colHsDoanhThuDV.Width = 155;
            this.colHsDoanhThuDV.DefaultCellStyle.Format = "N0";
            this.colHsDoanhThuDV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            this.colHsTongCong.DataPropertyName = "TongCong";
            this.colHsTongCong.HeaderText = "Tổng cộng (đ)";
            this.colHsTongCong.Width = 165;
            this.colHsTongCong.DefaultCellStyle.Format = "N0";
            this.colHsTongCong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colHsTongCong.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            this.dgvHieuSuatBan.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colHsMaBan, this.colHsTenBan, this.colHsLoaiBan, this.colHsSoLuot,
                this.colHsTongGio, this.colHsDoanhThuGio, this.colHsDoanhThuDV, this.colHsTongCong
            });

            this.pnlHieuSuatBan.Controls.Add(this.dgvHieuSuatBan);
            this.pnlHieuSuatBan.Controls.Add(this.lblHieuSuatTitle);

            this.tlpTab1.Controls.Add(this.tlpTab1Charts, 0, 0);
            this.tlpTab1.Controls.Add(this.pnlHieuSuatBan, 0, 1);
            this.tabDoanhThu.Controls.Add(this.tlpTab1);

            // --- TAB 2: Dịch vụ, Khung giờ & Cảnh báo tồn kho ---
            this.tabDichVuTonKho.Name = "tabDichVuTonKho";
            this.tabDichVuTonKho.Text = "Top Dịch vụ, Khung giờ & Cảnh báo tồn kho";
            this.tabDichVuTonKho.BackColor = Color.FromArgb(241, 245, 249);
            this.tabDichVuTonKho.Padding = new Padding(8);

            this.tlpTab2.Dock = DockStyle.Fill;
            this.tlpTab2.ColumnCount = 1;
            this.tlpTab2.RowCount = 2;
            this.tlpTab2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpTab2.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
            this.tlpTab2.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));

            this.tlpTab2Charts.Dock = DockStyle.Fill;
            this.tlpTab2Charts.ColumnCount = 2;
            this.tlpTab2Charts.RowCount = 1;
            this.tlpTab2Charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            this.tlpTab2Charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            this.tlpTab2Charts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            ConfigureChartContainer(this.chartTopDichVu, new Padding(0, 0, 6, 6));
            ConfigureChartContainer(this.chartKhungGio, new Padding(6, 0, 0, 6));

            this.tlpTab2Charts.Controls.Add(this.chartTopDichVu, 0, 0);
            this.tlpTab2Charts.Controls.Add(this.chartKhungGio, 1, 0);

            this.pnlCanhBao.Dock = DockStyle.Fill;
            this.pnlCanhBao.BackColor = Color.White;
            this.pnlCanhBao.Padding = new Padding(10, 6, 10, 8);
            this.pnlCanhBao.Margin = new Padding(0, 4, 0, 0);

            this.pnlCanhBaoHeader.Dock = DockStyle.Top;
            this.pnlCanhBaoHeader.Height = 36;

            this.lblCanhBaoTitle.Text = "⚠ CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC (ĐỒ ĂN && ĐỒ UỐNG CÓ TỒN KHO ≤ 10)";
            this.lblCanhBaoTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblCanhBaoTitle.ForeColor = Color.FromArgb(185, 28, 28);
            this.lblCanhBaoTitle.Location = new Point(0, 6);
            this.lblCanhBaoTitle.AutoSize = true;

            this.btnXuatCSVTab2.Name = "btnXuatCSVTab2";
            this.btnXuatCSVTab2.Text = "Xuất báo cáo nhập hàng (CSV)";
            this.btnXuatCSVTab2.Dock = DockStyle.Right;
            this.btnXuatCSVTab2.Width = 230;
            this.btnXuatCSVTab2.BackColor = Color.FromArgb(16, 185, 129);
            this.btnXuatCSVTab2.ForeColor = Color.White;
            this.btnXuatCSVTab2.FlatStyle = FlatStyle.Flat;
            this.btnXuatCSVTab2.FlatAppearance.BorderSize = 0;
            this.btnXuatCSVTab2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnXuatCSVTab2.Cursor = Cursors.Hand;
            this.btnXuatCSVTab2.Click += new EventHandler(this.btnXuatCSV_Click);

            this.pnlCanhBaoHeader.Controls.Add(this.lblCanhBaoTitle);
            this.pnlCanhBaoHeader.Controls.Add(this.btnXuatCSVTab2);

            ConfigureModernGrid(this.dgvCanhBaoTonKho);
            this.dgvCanhBaoTonKho.Name = "dgvCanhBaoTonKho";
            this.dgvCanhBaoTonKho.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgvCanhBaoTonKho_CellFormatting);

            this.colCbMaDV.DataPropertyName = "MaDV";
            this.colCbMaDV.HeaderText = "Mã DV";
            this.colCbMaDV.Width = 75;
            this.colCbMaDV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            this.colCbTenDV.DataPropertyName = "TenDV";
            this.colCbTenDV.HeaderText = "Tên mặt hàng";
            this.colCbTenDV.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            this.colCbLoaiDV.DataPropertyName = "LoaiDV";
            this.colCbLoaiDV.HeaderText = "Nhóm hàng";
            this.colCbLoaiDV.Width = 120;

            this.colCbDonGia.DataPropertyName = "DonGia";
            this.colCbDonGia.HeaderText = "Đơn giá bán (đ)";
            this.colCbDonGia.Width = 140;
            this.colCbDonGia.DefaultCellStyle.Format = "N0";
            this.colCbDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            this.colCbTonKho.DataPropertyName = "TonKho";
            this.colCbTonKho.HeaderText = "Tồn kho hiện tại";
            this.colCbTonKho.Name = "colCbTonKho";
            this.colCbTonKho.Width = 140;
            this.colCbTonKho.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            this.colCbMucDo.DataPropertyName = "MucDoCanhBao";
            this.colCbMucDo.HeaderText = "Mức độ cảnh báo";
            this.colCbMucDo.Width = 155;
            this.colCbMucDo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            this.colCbDeXuat.DataPropertyName = "DeXuatNhap";
            this.colCbDeXuat.HeaderText = "Đề xuất nhập thêm";
            this.colCbDeXuat.Width = 155;
            this.colCbDeXuat.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            this.dgvCanhBaoTonKho.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colCbMaDV, this.colCbTenDV, this.colCbLoaiDV, this.colCbDonGia,
                this.colCbTonKho, this.colCbMucDo, this.colCbDeXuat
            });

            this.pnlCanhBao.Controls.Add(this.dgvCanhBaoTonKho);
            this.pnlCanhBao.Controls.Add(this.pnlCanhBaoHeader);

            this.tlpTab2.Controls.Add(this.tlpTab2Charts, 0, 0);
            this.tlpTab2.Controls.Add(this.pnlCanhBao, 0, 1);
            this.tabDichVuTonKho.Controls.Add(this.tlpTab2);

            this.tabStatistics.TabPages.Add(this.tabDoanhThu);
            this.tabStatistics.TabPages.Add(this.tabDichVuTonKho);
            pnlTabWrap.Controls.Add(this.tabStatistics);

            // Docking order: Fill first, then Top controls in reverse visual order
            this.Controls.Add(pnlTabWrap);
            this.Controls.Add(this.tlpKpi);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlHeader);

            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThuNgay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLoaiBan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopDichVu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKhungGio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuatBan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBaoTonKho)).EndInit();
            this.ResumeLayout(false);
        }

        private void SetupKpiCard(Panel card, Label lblTitle, Label lblVal, string title, string defaultValue, Color accentColor)
        {
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(6, 0, 6, 0);
            card.BackColor = accentColor;
            card.Padding = new Padding(14, 10, 14, 10);

            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(226, 232, 240);
            lblTitle.Location = new Point(14, 11);
            lblTitle.AutoSize = true;

            lblVal.Text = defaultValue;
            lblVal.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblVal.ForeColor = Color.White;
            lblVal.Location = new Point(14, 34);
            lblVal.AutoSize = true;

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblVal);
        }

        private void ConfigureChartContainer(Chart chart, Padding margin)
        {
            chart.Dock = DockStyle.Fill;
            chart.Margin = margin;
            chart.BackColor = Color.White;
            chart.BorderlineColor = Color.FromArgb(226, 232, 240);
            chart.BorderlineDashStyle = ChartDashStyle.Solid;
            chart.BorderlineWidth = 1;
        }

        private void ConfigureModernGrid(DataGridView dgv)
        {
            dgv.Dock = DockStyle.Fill;
            dgv.AutoGenerateColumns = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersHeight = 32;
            dgv.RowTemplate.Height = 29;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.Font = new Font("Segoe UI", 9.2F, FontStyle.Regular);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        }
    }
}
