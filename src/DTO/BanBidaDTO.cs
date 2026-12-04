using System;

namespace BilliardsClub.DTO
{
    public class BanBidaDTO
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public string LoaiBan { get; set; }
        public decimal GiaTheoGio { get; set; }
        public string TrangThai { get; set; }

        // Thông tin mở rộng khi bàn đang chơi (từ HoaDon đang mở)
        public int? MaHDHienTai { get; set; }
        public DateTime? GioBatDau { get; set; }

        public string DisplayCombo
        {
            get { return string.Format("{0} - {1} ({2:N0} đ/h)", TenBan, LoaiBan, GiaTheoGio); }
        }
    }
}
