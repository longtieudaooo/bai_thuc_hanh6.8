using System;
using System.Data;
using System.Windows.Forms;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmThanhToan : Form
    {
        private readonly HoaDonBUS _hoaDonBUS = new HoaDonBUS();
        private readonly HoaDonDTO _hoaDon;
        private readonly DataTable _chiTietTable;

        private DateTime _gioKetThuc;
        private double _soGioTinhTien;
        private decimal _tienGioChoi;
        private decimal _tienDichVu;

        public frmThanhToan(HoaDonDTO hoaDon, DataTable chiTietTable)
        {
            InitializeComponent();
            _hoaDon = hoaDon;
            _chiTietTable = chiTietTable ?? new DataTable();
        }

        private void frmThanhToan_Load(object sender, EventArgs e)
        {
            _gioKetThuc = DateTime.Now;
            double tongPhut = (_gioKetThuc - _hoaDon.GioBatDau).TotalMinutes;
            if (tongPhut < 0) tongPhut = 0;

            _tienGioChoi = _hoaDonBUS.TinhTienGioChoi(
                _hoaDon.GioBatDau,
                _gioKetThuc,
                _hoaDon.GiaTheoGio,
                out _soGioTinhTien);

            _tienDichVu = 0;
            foreach (DataRow row in _chiTietTable.Rows)
            {
                _tienDichVu += Convert.ToDecimal(row["ThanhTien"]);
            }

            lblSubtitle.Text = string.Format("Hóa đơn #{0}  •  Quy tắc làm tròn lên block 15 phút (tối thiểu 0.25 giờ)", _hoaDon.MaHD);
            lblTenBanVal.Text = string.Format("{0} ({1})", _hoaDon.TenBan, _hoaDon.LoaiBan);
            lblGiaGioVal.Text = string.Format("{0:N0} VNĐ / giờ", _hoaDon.GiaTheoGio);
            lblGioVaoVal.Text = _hoaDon.GioBatDau.ToString("dd/MM/yyyy HH:mm:ss");
            lblGioRaVal.Text = _gioKetThuc.ToString("dd/MM/yyyy HH:mm:ss");
            lblSoGioVal.Text = string.Format("{0:0.##} giờ (thực tế: {1:0} phút)", _soGioTinhTien, Math.Round(tongPhut));

            dgvDichVu.DataSource = _chiTietTable;

            lblTienGioVal.Text = string.Format("{0:N0} VNĐ", _tienGioChoi);
            lblTienDVVal.Text = string.Format("{0:N0} VNĐ", _tienDichVu);

            decimal maxDiscount = _tienGioChoi + _tienDichVu;
            nudGiamGia.Maximum = maxDiscount;
            nudGiamGia.Value = 0;

            UpdateFinalTotal();
        }

        private void nudGiamGia_ValueChanged(object sender, EventArgs e)
        {
            UpdateFinalTotal();
        }

        private void UpdateFinalTotal()
        {
            decimal giamGia = nudGiamGia.Value;
            decimal tongPhaiTra = _tienGioChoi + _tienDichVu - giamGia;
            if (tongPhaiTra < 0) tongPhaiTra = 0;
            lblTongPhaiTraVal.Text = string.Format("{0:N0} VNĐ", tongPhaiTra);
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                decimal giamGia = nudGiamGia.Value;
                _hoaDonBUS.ThanhToan(
                    _hoaDon.MaHD,
                    _hoaDon.MaBan,
                    _gioKetThuc,
                    _tienGioChoi,
                    _tienDichVu,
                    giamGia);

                decimal tong = Math.Max(0, _tienGioChoi + _tienDichVu - giamGia);
                MessageBox.Show(
                    string.Format("Thanh toán thành công hóa đơn #{0} ({1})!\nTổng tiền đã thu: {2:N0} VNĐ\nBàn đã chuyển sang trạng thái 'Trống' và tồn kho đã được cập nhật.",
                        _hoaDon.MaHD, _hoaDon.TenBan, tong),
                    "Thanh toán hoàn tất",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Giao dịch thanh toán đã được hoàn tác (Rollback) do lỗi:\n" + ex.Message,
                    "Lỗi thanh toán",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
