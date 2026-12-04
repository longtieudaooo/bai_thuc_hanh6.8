using System;
using System.Collections.Generic;
using System.Data;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class MenuDichVuBUS
    {
        private readonly MenuDichVuDAL _menuDAL = new MenuDichVuDAL();

        public List<MenuDichVuDTO> GetAllMenu()
        {
            return _menuDAL.GetAllMenu();
        }

        public DataTable GetAllMenuTable()
        {
            return _menuDAL.GetAllMenuTable();
        }

        public MenuDichVuDTO GetById(int maDV)
        {
            return _menuDAL.GetById(maDV);
        }

        public int ThemDichVu(MenuDichVuDTO item)
        {
            ValidateMenuItem(item);
            return _menuDAL.Insert(item);
        }

        public bool CapNhatDichVu(MenuDichVuDTO item)
        {
            if (item == null || item.MaDV <= 0)
                throw new ArgumentException("Vui lòng chọn dịch vụ cần cập nhật.");
            ValidateMenuItem(item);
            return _menuDAL.Update(item);
        }

        public bool XoaDichVu(int maDV)
        {
            if (maDV <= 0)
                throw new ArgumentException("Vui lòng chọn dịch vụ cần xóa.");
            return _menuDAL.Delete(maDV);
        }

        public bool NhapThemTonKho(int maDV, int soLuongNhap)
        {
            if (maDV <= 0)
                throw new ArgumentException("Vui lòng chọn dịch vụ cần nhập kho.");
            if (soLuongNhap <= 0)
                throw new ArgumentException("Số lượng nhập kho phải lớn hơn 0.");

            return _menuDAL.NhapThemTonKho(maDV, soLuongNhap);
        }

        private void ValidateMenuItem(MenuDichVuDTO item)
        {
            if (item == null)
                throw new ArgumentNullException("item");
            if (string.IsNullOrWhiteSpace(item.TenDV))
                throw new ArgumentException("Tên dịch vụ không được để trống.");
            if (item.LoaiDV != "Đồ uống" && item.LoaiDV != "Đồ ăn" && item.LoaiDV != "Phụ kiện")
                throw new ArgumentException("Loại dịch vụ phải là 'Đồ uống', 'Đồ ăn' hoặc 'Phụ kiện'.");
            if (item.DonGia < 0)
                throw new ArgumentException("Đơn giá không được nhỏ hơn 0.");
            if (item.TonKho < 0)
                throw new ArgumentException("Số lượng tồn kho không được âm.");
        }
    }
}
