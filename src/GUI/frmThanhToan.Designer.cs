using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilliardsClub.GUI
{
    partial class frmThanhToan
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;

        private Panel pnlInfo;
        private Label lblTenBanCap;
        private Label lblTenBanVal;
        private Label lblGiaGioCap;
        private Label lblGiaGioVal;
        private Label lblGioVaoCap;
        private Label lblGioVaoVal;
        private Label lblGioRaCap;
        private Label lblGioRaVal;
        private Label lblSoGioCap;
        private Label lblSoGioVal;

        private Label lblGridTitle;
        private DataGridView dgvDichVu;
        private DataGridViewTextBoxColumn colTenDV;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colThanhTien;

        private Panel pnlPaymentSummary;
        private Label lblTienGioCap;
        private Label lblTienGioVal;
        private Label lblTienDVCap;
        private Label lblTienDVVal;
        private Label lblGiamGiaCap;
        private NumericUpDown nudGiamGia;
        private Label lblVndGiamGia;
        private Panel pnlDivider;
        private Label lblTongPhaiTraCap;
        private Label lblTongPhaiTraVal;

        private Panel pnlButtons;
        private Button btnHuy;
        private Button btnXacNhan;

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

            this.pnlInfo = new Panel();
            this.lblTenBanCap = new Label();
            this.lblTenBanVal = new Label();
            this.lblGiaGioCap = new Label();
            this.lblGiaGioVal = new Label();
            this.lblGioVaoCap = new Label();
            this.lblGioVaoVal = new Label();
            this.lblGioRaCap = new Label();
            this.lblGioRaVal = new Label();
            this.lblSoGioCap = new Label();
            this.lblSoGioVal = new Label();

            this.lblGridTitle = new Label();
            this.dgvDichVu = new DataGridView();
            this.colTenDV = new DataGridViewTextBoxColumn();
            this.colSoLuong = new DataGridViewTextBoxColumn();
            this.colDonGia = new DataGridViewTextBoxColumn();
            this.colThanhTien = new DataGridViewTextBoxColumn();

            this.pnlPaymentSummary = new Panel();
            this.lblTienGioCap = new Label();
            this.lblTienGioVal = new Label();
            this.lblTienDVCap = new Label();
            this.lblTienDVVal = new Label();
            this.lblGiamGiaCap = new Label();
            this.nudGiamGia = new NumericUpDown();
            this.lblVndGiamGia = new Label();
            this.pnlDivider = new Panel();
            this.lblTongPhaiTraCap = new Label();
            this.lblTongPhaiTraVal = new Label();

            this.pnlButtons = new Panel();
            this.btnHuy = new Button();
            this.btnXacNhan = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvDichVu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiamGia)).BeginInit();
            this.SuspendLayout();

            // Form
            this.Text = "Xác nhận thanh toán hóa đơn";
            this.ClientSize = new Size(580, 650);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5F);
            this.Load += new EventHandler(this.frmThanhToan_Load);

            // Header
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 68;
            this.pnlHeader.BackColor = Color.FromArgb(15, 23, 42);

            this.lblTitle.Text = "XÁC NHẬN THANH TOÁN HÓA ĐƠN";
            this.lblTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(20, 11);
            this.lblTitle.AutoSize = true;

            this.lblSubtitle.Text = "Hóa đơn #00 • Quy tắc làm tròn block 15 phút (tối thiểu 0.25 giờ)";
            this.lblSubtitle.Font = new Font("Segoe UI", 8.8F);
            this.lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblSubtitle.Location = new Point(21, 39);
            this.lblSubtitle.AutoSize = true;

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // Info Box
            this.pnlInfo.Location = new Point(20, 82);
            this.pnlInfo.Size = new Size(540, 148);
            this.pnlInfo.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlInfo.BorderStyle = BorderStyle.FixedSingle;

            int y = 12;
            SetupInfoRow(this.pnlInfo, this.lblTenBanCap, "Tên bàn / Loại bàn:", this.lblTenBanVal, y, true);
            y += 26;
            SetupInfoRow(this.pnlInfo, this.lblGiaGioCap, "Đơn giá giờ chơi:", this.lblGiaGioVal, y, false);
            y += 26;
            SetupInfoRow(this.pnlInfo, this.lblGioVaoCap, "Giờ vào:", this.lblGioVaoVal, y, false);
            y += 26;
            SetupInfoRow(this.pnlInfo, this.lblGioRaCap, "Giờ ra (hiện tại):", this.lblGioRaVal, y, false);
            y += 26;
            SetupInfoRow(this.pnlInfo, this.lblSoGioCap, "Số giờ tính tiền:", this.lblSoGioVal, y, true);
            this.lblSoGioVal.ForeColor = Color.FromArgb(37, 99, 235);

            // Service grid
            this.lblGridTitle.Text = "CHI TIẾT DỊCH VỤ ĐÃ GỌI";
            this.lblGridTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblGridTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblGridTitle.Location = new Point(20, 240);
            this.lblGridTitle.AutoSize = true;

            this.dgvDichVu.Location = new Point(20, 264);
            this.dgvDichVu.Size = new Size(540, 148);
            this.dgvDichVu.AutoGenerateColumns = false;
            this.dgvDichVu.AllowUserToAddRows = false;
            this.dgvDichVu.AllowUserToDeleteRows = false;
            this.dgvDichVu.ReadOnly = true;
            this.dgvDichVu.RowHeadersVisible = false;
            this.dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDichVu.BackgroundColor = Color.White;
            this.dgvDichVu.BorderStyle = BorderStyle.FixedSingle;
            this.dgvDichVu.EnableHeadersVisualStyles = false;
            this.dgvDichVu.ColumnHeadersHeight = 32;
            this.dgvDichVu.RowTemplate.Height = 28;
            this.dgvDichVu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            this.dgvDichVu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvDichVu.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            this.dgvDichVu.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            this.dgvDichVu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvDichVu.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            this.dgvDichVu.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            this.dgvDichVu.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);

            this.colTenDV.DataPropertyName = "TenDV";
            this.colTenDV.HeaderText = "Tên dịch vụ";
            this.colTenDV.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            this.colSoLuong.DataPropertyName = "SoLuong";
            this.colSoLuong.HeaderText = "SL";
            this.colSoLuong.Width = 55;
            this.colSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            this.colDonGia.DataPropertyName = "DonGia";
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.Width = 100;
            this.colDonGia.DefaultCellStyle.Format = "N0";
            this.colDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            this.colThanhTien.DataPropertyName = "ThanhTien";
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Width = 115;
            this.colThanhTien.DefaultCellStyle.Format = "N0";
            this.colThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colThanhTien.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.dgvDichVu.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colTenDV, this.colSoLuong, this.colDonGia, this.colThanhTien
            });

            // Payment summary box
            this.pnlPaymentSummary.Location = new Point(20, 424);
            this.pnlPaymentSummary.Size = new Size(540, 148);
            this.pnlPaymentSummary.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlPaymentSummary.BorderStyle = BorderStyle.FixedSingle;

            this.lblTienGioCap.Text = "Tiền giờ chơi:";
            this.lblTienGioCap.Location = new Point(16, 12);
            this.lblTienGioCap.AutoSize = true;

            this.lblTienGioVal.Text = "0 VNĐ";
            this.lblTienGioVal.Location = new Point(310, 12);
            this.lblTienGioVal.Size = new Size(212, 22);
            this.lblTienGioVal.TextAlign = ContentAlignment.MiddleRight;
            this.lblTienGioVal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            this.lblTienDVCap.Text = "Tiền dịch vụ:";
            this.lblTienDVCap.Location = new Point(16, 40);
            this.lblTienDVCap.AutoSize = true;

            this.lblTienDVVal.Text = "0 VNĐ";
            this.lblTienDVVal.Location = new Point(310, 40);
            this.lblTienDVVal.Size = new Size(212, 22);
            this.lblTienDVVal.TextAlign = ContentAlignment.MiddleRight;
            this.lblTienDVVal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            this.lblGiamGiaCap.Text = "Giảm giá (VNĐ):";
            this.lblGiamGiaCap.Location = new Point(16, 70);
            this.lblGiamGiaCap.AutoSize = true;

            this.nudGiamGia.Name = "nudGiamGia";
            this.nudGiamGia.Location = new Point(332, 67);
            this.nudGiamGia.Size = new Size(150, 26);
            this.nudGiamGia.Minimum = 0;
            this.nudGiamGia.Maximum = 100000000;
            this.nudGiamGia.Increment = 5000;
            this.nudGiamGia.ThousandsSeparator = true;
            this.nudGiamGia.TextAlign = HorizontalAlignment.Right;
            this.nudGiamGia.ValueChanged += new EventHandler(this.nudGiamGia_ValueChanged);

            this.lblVndGiamGia.Text = "VNĐ";
            this.lblVndGiamGia.Location = new Point(488, 70);
            this.lblVndGiamGia.AutoSize = true;

            this.pnlDivider.Location = new Point(16, 102);
            this.pnlDivider.Size = new Size(506, 1);
            this.pnlDivider.BackColor = Color.FromArgb(203, 213, 225);

            this.lblTongPhaiTraCap.Text = "TỔNG TIỀN KHÁCH PHẢI TRẢ:";
            this.lblTongPhaiTraCap.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTongPhaiTraCap.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblTongPhaiTraCap.Location = new Point(16, 112);
            this.lblTongPhaiTraCap.AutoSize = true;

            this.lblTongPhaiTraVal.Text = "0 VNĐ";
            this.lblTongPhaiTraVal.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            this.lblTongPhaiTraVal.ForeColor = Color.FromArgb(220, 38, 38);
            this.lblTongPhaiTraVal.Location = new Point(282, 108);
            this.lblTongPhaiTraVal.Size = new Size(240, 30);
            this.lblTongPhaiTraVal.TextAlign = ContentAlignment.MiddleRight;

            this.pnlPaymentSummary.Controls.Add(this.lblTienGioCap);
            this.pnlPaymentSummary.Controls.Add(this.lblTienGioVal);
            this.pnlPaymentSummary.Controls.Add(this.lblTienDVCap);
            this.pnlPaymentSummary.Controls.Add(this.lblTienDVVal);
            this.pnlPaymentSummary.Controls.Add(this.lblGiamGiaCap);
            this.pnlPaymentSummary.Controls.Add(this.nudGiamGia);
            this.pnlPaymentSummary.Controls.Add(this.lblVndGiamGia);
            this.pnlPaymentSummary.Controls.Add(this.pnlDivider);
            this.pnlPaymentSummary.Controls.Add(this.lblTongPhaiTraCap);
            this.pnlPaymentSummary.Controls.Add(this.lblTongPhaiTraVal);

            // Buttons bar
            this.pnlButtons.Dock = DockStyle.Bottom;
            this.pnlButtons.Height = 64;
            this.pnlButtons.BackColor = Color.FromArgb(241, 245, 249);

            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Text = "Hủy bỏ";
            this.btnHuy.Size = new Size(130, 40);
            this.btnHuy.Location = new Point(200, 12);
            this.btnHuy.BackColor = Color.FromArgb(100, 116, 139);
            this.btnHuy.ForeColor = Color.White;
            this.btnHuy.FlatStyle = FlatStyle.Flat;
            this.btnHuy.FlatAppearance.BorderSize = 0;
            this.btnHuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnHuy.Cursor = Cursors.Hand;
            this.btnHuy.DialogResult = DialogResult.Cancel;

            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Text = "Xác nhận thanh toán";
            this.btnXacNhan.Size = new Size(218, 40);
            this.btnXacNhan.Location = new Point(342, 12);
            this.btnXacNhan.BackColor = Color.FromArgb(40, 167, 69);
            this.btnXacNhan.ForeColor = Color.White;
            this.btnXacNhan.FlatStyle = FlatStyle.Flat;
            this.btnXacNhan.FlatAppearance.BorderSize = 0;
            this.btnXacNhan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnXacNhan.Cursor = Cursors.Hand;
            this.btnXacNhan.Click += new EventHandler(this.btnXacNhan_Click);

            this.pnlButtons.Controls.Add(this.btnHuy);
            this.pnlButtons.Controls.Add(this.btnXacNhan);

            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlPaymentSummary);
            this.Controls.Add(this.dgvDichVu);
            this.Controls.Add(this.lblGridTitle);
            this.Controls.Add(this.pnlInfo);
            this.Controls.Add(this.pnlHeader);

            this.CancelButton = this.btnHuy;

            ((System.ComponentModel.ISupportInitialize)(this.dgvDichVu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiamGia)).EndInit();
            this.ResumeLayout(false);
        }

        private void SetupInfoRow(Panel parent, Label cap, string capText, Label val, int y, bool boldValue)
        {
            cap.Text = capText;
            cap.Location = new Point(16, y);
            cap.AutoSize = true;
            cap.ForeColor = Color.FromArgb(71, 85, 105);

            val.Text = "";
            val.Location = new Point(190, y);
            val.Size = new Size(332, 22);
            val.TextAlign = ContentAlignment.MiddleRight;
            val.Font = new Font("Segoe UI", 9.5F, boldValue ? FontStyle.Bold : FontStyle.Regular);
            val.ForeColor = Color.FromArgb(15, 23, 42);

            parent.Controls.Add(cap);
            parent.Controls.Add(val);
        }
    }
}
