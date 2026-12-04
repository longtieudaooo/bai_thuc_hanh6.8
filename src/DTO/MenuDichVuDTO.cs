using System;

namespace BilliardsClub.DTO
{
    public class MenuDichVuDTO
    {
        public int MaDV { get; set; }
        public string TenDV { get; set; }
        public string LoaiDV { get; set; }
        public decimal DonGia { get; set; }
        public int TonKho { get; set; }

        public string DisplayCombo
        {
            get
            {
                if (LoaiDV == "Phụ kiện")
                {
                    return string.Format("{0} - {1:N0} đ (Phụ kiện)", TenDV, DonGia);
                }
                return string.Format("{0} - {1:N0} đ (Kho: {2})", TenDV, DonGia, TonKho);
            }
        }
    }
}
