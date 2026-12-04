using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmMain : Form
    {
        private readonly BanBidaBUS _banBUS = new BanBidaBUS();
        private readonly HoaDonBUS _hoaDonBUS = new HoaDonBUS();
        private readonly MenuDichVuBUS _menuBUS = new MenuDichVuBUS();

        private List<BanBidaDTO> _danhSachBan = new List<BanBidaDTO>();
        private readonly Dictionary<int, Button> _tableButtons = new Dictionary<int, Button>();
        private BanBidaDTO _selectedBan = null;
        private HoaDonDTO _currentHoaDon = null;
        private DataTable _currentChiTietTable = null;

        private static readonly Color ColorTrong = Color.FromArgb(40, 167, 69);      // #28A745
        private static readonly Color ColorDangChoi = Color.FromArgb(220, 53, 69);   // #DC3545
        private static readonly Color ColorBaoTri = Color.FromArgb(108, 117, 125);   // #6C757D

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            try
            {
                LoadMenuDichVu();
                LoadSoDoBan();

                // Tự động chọn bàn đang chơi đầu tiên (nếu có) để người dùng thấy ngay chi tiết hóa đơn
                BanBidaDTO firstActive = _danhSachBan.FirstOrDefault(b => b.TrangThai == "Đang chơi")
                    ?? _danhSachBan.FirstOrDefault(b => b.TrangThai == "Trống");
                if (firstActive != null)
                {
                    SelectBan(firstActive.MaBan);
                }

                UpdateClock();
                tmrDongHo.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối CSDL BilliardsDB.\nVui lòng kiểm tra SQL Server (ADMIN-PC\\KTEAM) và chạy Database\\ScriptDB.sql.\n\nChi tiết: " + ex.Message,
                    "Lỗi khởi động",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadMenuDichVu()
        {
            List<MenuDichVuDTO> menuList = _menuBUS.GetAllMenu();
            cboDichVu.DataSource = null;
            cboDichVu.DisplayMember = "DisplayCombo";
            cboDichVu.ValueMember = "MaDV";
            cboDichVu.DataSource = menuList;
        }

        private void LoadBanDichCombo()
        {
            List<BanBidaDTO> banTrong = _banBUS.GetBanTrong();
            cboBanDich.DataSource = null;
            cboBanDich.DisplayMember = "DisplayCombo";
            cboBanDich.ValueMember = "MaBan";
            cboBanDich.DataSource = banTrong;
        }

        private void LoadSoDoBan(int? keepSelectedMaBan = null)
        {
            _danhSachBan = _banBUS.GetAllBanBida();

            flpBanBida.SuspendLayout();
            flpBanBida.Controls.Clear();
            _tableButtons.Clear();

            int countTrong = 0;
            int countDangChoi = 0;
            int countBaoTri = 0;

            foreach (BanBidaDTO ban in _danhSachBan)
            {
                if (ban.TrangThai == "Trống") countTrong++;
                else if (ban.TrangThai == "Đang chơi") countDangChoi++;
                else countBaoTri++;

                Button btn = CreateBanButton(ban);
                _tableButtons[ban.MaBan] = btn;
                flpBanBida.Controls.Add(btn);
            }

            flpBanBida.ResumeLayout();

            lblLegendTrong.Text = string.Format("■ Trống ({0})", countTrong);
            lblLegendDangChoi.Text = string.Format("■ Đang chơi ({0})", countDangChoi);
            lblLegendBaoTri.Text = string.Format("■ Bảo trì ({0})", countBaoTri);

            LoadBanDichCombo();

            if (keepSelectedMaBan.HasValue && _danhSachBan.Any(b => b.MaBan == keepSelectedMaBan.Value))
            {
                SelectBan(keepSelectedMaBan.Value);
            }
            else if (_selectedBan != null && _danhSachBan.Any(b => b.MaBan == _selectedBan.MaBan))
            {
                SelectBan(_selectedBan.MaBan);
            }
            else
            {
                _selectedBan = null;
                _currentHoaDon = null;
                RefreshRightPanel();
            }
        }

        private Button CreateBanButton(BanBidaDTO ban)
        {
            Button btn = new Button
            {
                Name = "btnBan_" + ban.MaBan,
                Width = 178,
                Height = 136,
                Margin = new Padding(9),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Tag = ban,
                Cursor = ban.TrangThai == "Bảo trì" ? Cursors.No : Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };

            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = Color.White;

            if (ban.TrangThai == "Trống")
            {
                btn.BackColor = ColorTrong;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 136, 56);
                btn.Enabled = true;
            }
            else if (ban.TrangThai == "Đang chơi")
            {
                btn.BackColor = ColorDangChoi;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 35, 51);
                btn.Enabled = true;
            }
            else
            {
                btn.BackColor = ColorBaoTri;
                btn.Enabled = false;
                btn.Paint += BanBaoTriButton_Paint;
            }

            UpdateBanButtonText(btn, ban);
            ApplyRoundedCorners(btn, 12);
            btn.Click += BanButton_Click;
            return btn;
        }

        private void BanBaoTriButton_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null || btn.Enabled) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush bgBrush = new SolidBrush(ColorBaoTri))
            {
                e.Graphics.FillRectangle(bgBrush, btn.ClientRectangle);
            }

            TextRenderer.DrawText(
                e.Graphics,
                btn.Text,
                btn.Font,
                btn.ClientRectangle,
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        private void ApplyRoundedCorners(Control control, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            Rectangle rect = new Rectangle(0, 0, control.Width, control.Height);
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            control.Region = new Region(path);
        }

        private void UpdateBanButtonText(Button btn, BanBidaDTO ban)
        {
            string line1 = ban.TenBan.ToUpperInvariant();
            string line2 = string.Format("{0}\n{1:N0} đ/giờ", ban.LoaiBan, ban.GiaTheoGio);
            string line3;

            if (ban.TrangThai == "Đang chơi" && ban.GioBatDau.HasValue)
            {
                TimeSpan elapsed = DateTime.Now - ban.GioBatDau.Value;
                if (elapsed < TimeSpan.Zero) elapsed = TimeSpan.Zero;
                line3 = string.Format("ĐANG CHƠI\n⏱ {0:D2}:{1:D2}:{2:D2}",
                    (int)elapsed.TotalHours, elapsed.Minutes, elapsed.Seconds);
            }
            else if (ban.TrangThai == "Trống")
            {
                line3 = "● TRỐNG";
            }
            else
            {
                line3 = "⚠ BẢO TRÌ";
            }

            btn.Text = string.Format("{0}\n{1}\n\n{2}", line1, line2, line3);
        }

        private void BanButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            BanBidaDTO ban = btn.Tag as BanBidaDTO;
            if (ban == null) return;

            SelectBan(ban.MaBan);
        }

        private void SelectBan(int maBan)
        {
            _selectedBan = _danhSachBan.FirstOrDefault(b => b.MaBan == maBan);

            foreach (KeyValuePair<int, Button> kvp in _tableButtons)
            {
                bool isSelected = kvp.Key == maBan;
                kvp.Value.FlatAppearance.BorderSize = isSelected ? 4 : 2;
                kvp.Value.FlatAppearance.BorderColor = isSelected ? Color.FromArgb(250, 204, 21) : Color.White;
            }

            if (_selectedBan != null && _selectedBan.TrangThai == "Đang chơi")
            {
                _currentHoaDon = _hoaDonBUS.GetHoaDonDangMoByBan(_selectedBan.MaBan);
                if (_currentHoaDon != null)
                {
                    _currentChiTietTable = _hoaDonBUS.GetChiTietHoaDonTable(_currentHoaDon.MaHD);
                }
                else
                {
                    _currentChiTietTable = null;
                }
            }
            else
            {
                _currentHoaDon = null;
                _currentChiTietTable = null;
            }

            RefreshRightPanel();
        }

        private void RefreshRightPanel()
        {
            if (_selectedBan == null)
            {
                lblSelectedBanTitle.Text = "CHƯA CHỌN BÀN";
                lblBanDetail.Text = "Nhấp vào một bàn trên sơ đồ để thao tác.";
                lblGioVao.Text = "Giờ bắt đầu: --:--:--";
                lblThoiGianChoi.Text = "Đã chơi: 00:00:00";

                btnMoBan.Enabled = false;
                btnThanhToan.Enabled = false;
                cboBanDich.Enabled = false;
                btnChuyenBan.Enabled = false;

                SetOrderControlsEnabled(false);
                dgvChiTietHD.DataSource = null;
                UpdateProvisionalAmounts();
                return;
            }

            lblSelectedBanTitle.Text = string.Format("{0}  [{1}]", _selectedBan.TenBan.ToUpperInvariant(), _selectedBan.TrangThai);
            lblBanDetail.Text = string.Format("Loại bàn: {0}  •  Đơn giá: {1:N0} VNĐ/giờ", _selectedBan.LoaiBan, _selectedBan.GiaTheoGio);

            bool isTrong = _selectedBan.TrangThai == "Trống";
            bool isDangChoi = _selectedBan.TrangThai == "Đang chơi" && _currentHoaDon != null;

            btnMoBan.Enabled = isTrong;
            btnMoBan.BackColor = isTrong ? ColorTrong : Color.FromArgb(148, 163, 184);

            btnThanhToan.Enabled = isDangChoi;
            btnThanhToan.BackColor = isDangChoi ? Color.FromArgb(234, 88, 12) : Color.FromArgb(148, 163, 184);

            bool canTransfer = isDangChoi && cboBanDich.Items.Count > 0;
            cboBanDich.Enabled = canTransfer;
            btnChuyenBan.Enabled = canTransfer;
            btnChuyenBan.BackColor = canTransfer ? Color.FromArgb(51, 65, 85) : Color.FromArgb(148, 163, 184);

            SetOrderControlsEnabled(isDangChoi);

            if (isDangChoi)
            {
                lblGioVao.Text = string.Format("Giờ bắt đầu: {0:HH:mm:ss dd/MM/yyyy}", _currentHoaDon.GioBatDau);
                dgvChiTietHD.DataSource = _currentChiTietTable;
            }
            else
            {
                lblGioVao.Text = "Giờ bắt đầu: --:--:--";
                lblThoiGianChoi.Text = "Đã chơi: 00:00:00";
                dgvChiTietHD.DataSource = null;
            }

            UpdateProvisionalAmounts();
        }

        private void SetOrderControlsEnabled(bool enabled)
        {
            cboDichVu.Enabled = enabled;
            nudSoLuong.Enabled = enabled;
            btnThemMon.Enabled = enabled;
            btnGiamMon.Enabled = enabled;
            btnXoaMon.Enabled = enabled;
        }

        private void UpdateProvisionalAmounts()
        {
            if (_selectedBan == null || _currentHoaDon == null)
            {
                lblTienGioValue.Text = "0 VNĐ";
                lblTienDVValue.Text = "0 VNĐ";
                lblTongTamTinhValue.Text = "0 VNĐ";
                return;
            }

            DateTime now = DateTime.Now;
            TimeSpan elapsed = now - _currentHoaDon.GioBatDau;
            if (elapsed < TimeSpan.Zero) elapsed = TimeSpan.Zero;

            lblThoiGianChoi.Text = string.Format("Đã chơi: {0:D2}:{1:D2}:{2:D2}",
                (int)elapsed.TotalHours, elapsed.Minutes, elapsed.Seconds);

            double soGioTinhTien;
            decimal tienGio = _hoaDonBUS.TinhTienGioChoi(_currentHoaDon.GioBatDau, now, _currentHoaDon.GiaTheoGio, out soGioTinhTien);

            decimal tienDV = 0;
            if (_currentChiTietTable != null)
            {
                foreach (DataRow row in _currentChiTietTable.Rows)
                {
                    tienDV += Convert.ToDecimal(row["ThanhTien"]);
                }
            }

            lblTienGioTitle.Text = string.Format("Tiền giờ tạm tính ({0:0.##}h):", soGioTinhTien);
            lblTienGioValue.Text = string.Format("{0:N0} VNĐ", tienGio);
            lblTienDVValue.Text = string.Format("{0:N0} VNĐ", tienDV);
            lblTongTamTinhValue.Text = string.Format("{0:N0} VNĐ", tienGio + tienDV);
        }

        private void UpdateClock()
        {
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss  |  dd/MM/yyyy");
        }

        private void tmrDongHo_Tick(object sender, EventArgs e)
        {
            UpdateClock();

            foreach (BanBidaDTO ban in _danhSachBan)
            {
                if (ban.TrangThai == "Đang chơi" && _tableButtons.ContainsKey(ban.MaBan))
                {
                    UpdateBanButtonText(_tableButtons[ban.MaBan], ban);
                }
            }

            if (_selectedBan != null && _currentHoaDon != null)
            {
                UpdateProvisionalAmounts();
            }
        }

        private void btnMoBan_Click(object sender, EventArgs e)
        {
            if (_selectedBan == null) return;
            try
            {
                _banBUS.MoBan(_selectedBan.MaBan);
                LoadSoDoBan(_selectedBan.MaBan);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể mở bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnChuyenBan_Click(object sender, EventArgs e)
        {
            if (_selectedBan == null || cboBanDich.SelectedValue == null) return;

            int maBanCu = _selectedBan.MaBan;
            int maBanMoi = Convert.ToInt32(cboBanDich.SelectedValue);
            BanBidaDTO banMoi = cboBanDich.SelectedItem as BanBidaDTO;

            DialogResult confirm = MessageBox.Show(
                string.Format("Xác nhận chuyển khách từ [{0}] sang [{1}]?", _selectedBan.TenBan, banMoi != null ? banMoi.TenBan : maBanMoi.ToString()),
                "Xác nhận chuyển bàn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _banBUS.ChuyenBan(maBanCu, maBanMoi);
                LoadSoDoBan(maBanMoi);
                MessageBox.Show("Chuyển bàn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi chuyển bàn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            if (_currentHoaDon == null || cboDichVu.SelectedValue == null) return;

            int maDV = Convert.ToInt32(cboDichVu.SelectedValue);
            int soLuong = (int)nudSoLuong.Value;

            try
            {
                _hoaDonBUS.ThemDichVuVaoHoaDon(_currentHoaDon.MaHD, maDV, soLuong);
                _currentChiTietTable = _hoaDonBUS.GetChiTietHoaDonTable(_currentHoaDon.MaHD);
                dgvChiTietHD.DataSource = _currentChiTietTable;
                UpdateProvisionalAmounts();
                nudSoLuong.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo tồn kho / Gọi dịch vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGiamMon_Click(object sender, EventArgs e)
        {
            if (_currentHoaDon == null || dgvChiTietHD.CurrentRow == null) return;

            int maDV = Convert.ToInt32(dgvChiTietHD.CurrentRow.Cells["colMaDV"].Value);
            try
            {
                _hoaDonBUS.GiamSoLuongDichVu(_currentHoaDon.MaHD, maDV, 1);
                _currentChiTietTable = _hoaDonBUS.GetChiTietHoaDonTable(_currentHoaDon.MaHD);
                dgvChiTietHD.DataSource = _currentChiTietTable;
                UpdateProvisionalAmounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi giảm số lượng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (_currentHoaDon == null || dgvChiTietHD.CurrentRow == null) return;

            int maDV = Convert.ToInt32(dgvChiTietHD.CurrentRow.Cells["colMaDV"].Value);
            string tenDV = dgvChiTietHD.CurrentRow.Cells["colTenDV"].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                string.Format("Xóa món '{0}' khỏi hóa đơn hiện tại?", tenDV),
                "Xác nhận xóa món",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _hoaDonBUS.XoaDichVuKhoiHoaDon(_currentHoaDon.MaHD, maDV);
                _currentChiTietTable = _hoaDonBUS.GetChiTietHoaDonTable(_currentHoaDon.MaHD);
                dgvChiTietHD.DataSource = _currentChiTietTable;
                UpdateProvisionalAmounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi xóa món", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (_selectedBan == null || _currentHoaDon == null) return;

            _currentChiTietTable = _hoaDonBUS.GetChiTietHoaDonTable(_currentHoaDon.MaHD);
            using (frmThanhToan frm = new frmThanhToan(_currentHoaDon, _currentChiTietTable))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadMenuDichVu();
                    LoadSoDoBan(_selectedBan.MaBan);
                }
            }
        }

        private void btnQuanLyMenu_Click(object sender, EventArgs e)
        {
            using (frmQuanLyMenu frm = new frmQuanLyMenu())
            {
                frm.ShowDialog(this);
            }
            LoadMenuDichVu();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            using (frmStatistics frm = new frmStatistics())
            {
                frm.ShowDialog(this);
            }
            LoadMenuDichVu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadMenuDichVu();
            LoadSoDoBan(_selectedBan != null ? (int?)_selectedBan.MaBan : null);
        }
    }
}
