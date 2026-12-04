using System;

namespace BilliardsClub.DTO
{
    public class HoaDonDTO
    {
        public int MaHD { get; set; }
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public string LoaiBan { get; set; }
        public decimal GiaTheoGio { get; set; }
        public DateTime GioBatDau { get; set; }
        public DateTime? GioKetThuc { get; set; }
        public decimal TienGioChoi { get; set; }
        public decimal TienDichVu { get; set; }
        public decimal GiamGia { get; set; }
        public bool TrangThai { get; set; }

        public decimal TongThanhToan
        {
            get
            {
                decimal total = TienGioChoi + TienDichVu - GiamGia;
                return total < 0 ? 0 : total;
            }
        }
    }
}
