using System;
using System.Data;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _hoaDonDAL = new HoaDonDAL();
        private readonly MenuDichVuDAL _menuDAL = new MenuDichVuDAL();

        public HoaDonDTO GetHoaDonDangMoByBan(int maBan)
        {
            if (maBan <= 0)
                return null;
            return _hoaDonDAL.GetHoaDonDangMoByBan(maBan);
        }

        public DataTable GetChiTietHoaDonTable(int maHD)
        {
            if (maHD <= 0)
                return new DataTable();
            return _hoaDonDAL.GetChiTietHoaDonTable(maHD);
        }

        /// <summary>
        /// Quy tắc tính tiền giờ chơi chuẩn:
        /// TongPhut = (GioKetThuc - GioBatDau).TotalMinutes
        /// Làm tròn lên theo block 15 phút (tối thiểu 15 phút = 0.25 giờ)
        /// TienGioChoi = Math.Ceiling(TongPhut / 15.0) * 0.25 * GiaTheoGio
        /// </summary>
        public decimal TinhTienGioChoi(DateTime gioBatDau, DateTime gioKetThuc, decimal giaTheoGio, out double soGioTinhTien)
        {
            double tongPhut = (gioKetThuc - gioBatDau).TotalMinutes;
            if (tongPhut < 0)
                tongPhut = 0;

            double blocks = Math.Ceiling(tongPhut / 15.0);
            if (blocks < 1)
                blocks = 1;

            soGioTinhTien = blocks * 0.25;
            return (decimal)soGioTinhTien * giaTheoGio;
        }

        /// <summary>
        /// Thêm hoặc cộng dồn dịch vụ vào hóa đơn.
        /// Bắt buộc kiểm tra TonKho ở tầng BUS đối với 'Đồ ăn' và 'Đồ uống';
        /// bỏ qua kiểm tra tồn kho đối với 'Phụ kiện'.
        /// </summary>
        public void ThemDichVuVaoHoaDon(int maHD, int maDV, int soLuongThem)
        {
            if (maHD <= 0)
                throw new InvalidOperationException("Hóa đơn không hợp lệ.");
            if (soLuongThem <= 0)
                throw new ArgumentException("Số lượng gọi phải lớn hơn 0.");

            MenuDichVuDTO mon = _menuDAL.GetById(maDV);
            if (mon == null)
                throw new InvalidOperationException("Không tìm thấy dịch vụ trong menu.");

            int soLuongDaGoi = _hoaDonDAL.GetSoLuongDaGoiTrongHoaDon(maHD, maDV);
            int tongSoLuongMoi = soLuongDaGoi + soLuongThem;

            // Kiểm tra tồn kho cho Đồ ăn & Đồ uống; bỏ qua đối với Phụ kiện
            if (mon.LoaiDV == "Đồ ăn" || mon.LoaiDV == "Đồ uống")
            {
                if (tongSoLuongMoi > mon.TonKho)
                {
                    throw new InvalidOperationException(string.Format(
                        "Không đủ tồn kho cho món '{0}'!\nTồn kho hiện tại: {1}\nĐã gọi trên bàn: {2}\nTổng yêu cầu mới: {3}",
                        mon.TenDV, mon.TonKho, soLuongDaGoi, tongSoLuongMoi));
                }
            }

            _hoaDonDAL.ThemHoacCongDonDichVu(maHD, maDV, soLuongThem, mon.DonGia);
        }

        public void GiamSoLuongDichVu(int maHD, int maDV, int soLuongGiam)
        {
            if (maHD <= 0 || maDV <= 0 || soLuongGiam <= 0)
                throw new ArgumentException("Thông số giảm số lượng không hợp lệ.");

            _hoaDonDAL.GiamSoLuongHoacXoaDichVu(maHD, maDV, soLuongGiam);
        }

        public void XoaDichVuKhoiHoaDon(int maHD, int maDV)
        {
            if (maHD <= 0 || maDV <= 0)
                throw new ArgumentException("Thông số xóa dịch vụ không hợp lệ.");

            _hoaDonDAL.XoaDichVu(maHD, maDV);
        }

        public void ThanhToan(int maHD, int maBan, DateTime gioKetThuc, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            if (maHD <= 0 || maBan <= 0)
                throw new ArgumentException("Thông tin hóa đơn hoặc bàn không hợp lệ.");
            if (tienGioChoi < 0 || tienDichVu < 0)
                throw new ArgumentException("Số tiền không hợp lệ.");
            if (giamGia < 0)
                throw new ArgumentException("Tiền giảm giá không được âm.");
            if (giamGia > tienGioChoi + tienDichVu)
                throw new ArgumentException("Tiền giảm giá không được vượt quá tổng tiền hóa đơn.");

            _hoaDonDAL.ThanhToanHoaDon(maHD, maBan, gioKetThuc, tienGioChoi, tienDichVu, giamGia);
        }
    }
}
