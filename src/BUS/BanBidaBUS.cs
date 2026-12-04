using System;
using System.Collections.Generic;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class BanBidaBUS
    {
        private readonly BanBidaDAL _banDAL = new BanBidaDAL();

        public List<BanBidaDTO> GetAllBanBida()
        {
            return _banDAL.GetAllBanBida();
        }

        public List<BanBidaDTO> GetBanTrong()
        {
            return _banDAL.GetBanTrong();
        }

        public BanBidaDTO GetBanById(int maBan)
        {
            if (maBan <= 0)
                throw new ArgumentException("Mã bàn không hợp lệ.");
            return _banDAL.GetBanById(maBan);
        }

        public List<string> GetAllLoaiBan()
        {
            return _banDAL.GetAllLoaiBan();
        }

        public int MoBan(int maBan)
        {
            BanBidaDTO ban = _banDAL.GetBanById(maBan);
            if (ban == null)
                throw new InvalidOperationException("Không tìm thấy bàn đã chọn.");
            if (ban.TrangThai != "Trống")
                throw new InvalidOperationException("Bàn này không ở trạng thái 'Trống', không thể mở bàn.");

            return _banDAL.MoBan(maBan);
        }

        public void ChuyenBan(int maBanCu, int maBanMoi)
        {
            if (maBanCu <= 0 || maBanMoi <= 0)
                throw new ArgumentException("Vui lòng chọn bàn nguồn và bàn đích hợp lệ.");
            if (maBanCu == maBanMoi)
                throw new InvalidOperationException("Bàn đích phải khác bàn hiện tại.");

            BanBidaDTO banCu = _banDAL.GetBanById(maBanCu);
            BanBidaDTO banMoi = _banDAL.GetBanById(maBanMoi);

            if (banCu == null || banCu.TrangThai != "Đang chơi")
                throw new InvalidOperationException("Chỉ có thể chuyển từ bàn đang chơi.");
            if (banMoi == null || banMoi.TrangThai != "Trống")
                throw new InvalidOperationException("Bàn đích phải ở trạng thái 'Trống'.");

            _banDAL.ChuyenBan(maBanCu, maBanMoi);
        }
    }
}
