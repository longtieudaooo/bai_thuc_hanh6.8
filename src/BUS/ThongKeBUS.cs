using System;
using System.Data;
using System.IO;
using System.Text;
using BilliardsClub.DAL;

namespace BilliardsClub.BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL _thongKeDAL = new ThongKeDAL();

        private void ValidateDateRange(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
        }

        public DataTable GetTongQuanKPI(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _thongKeDAL.GetTongQuanKPI(tuNgay, denNgay, loaiBan);
        }

        public DataTable GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _thongKeDAL.GetDoanhThuTheoNgay(tuNgay, denNgay, loaiBan);
        }

        public DataTable GetDoanhThuTheoLoaiBan(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _thongKeDAL.GetDoanhThuTheoLoaiBan(tuNgay, denNgay, loaiBan);
        }

        public DataTable GetTop5DichVuBanChay(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _thongKeDAL.GetTop5DichVuBanChay(tuNgay, denNgay, loaiBan);
        }

        public DataTable GetLuotKhachTheoKhungGio(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _thongKeDAL.GetLuotKhachTheoKhungGio(tuNgay, denNgay, loaiBan);
        }

        public DataTable GetHieuSuatBan(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _thongKeDAL.GetHieuSuatBan(tuNgay, denNgay, loaiBan);
        }

        public DataTable GetCanhBaoTonKho(int nguongCanhBao = 10)
        {
            return _thongKeDAL.GetCanhBaoTonKho(nguongCanhBao);
        }

        /// <summary>
        /// Xuất danh sách mặt hàng sắp hết ra file CSV chuẩn UTF-8 (có BOM để Excel đọc tiếng Việt không lỗi font)
        /// </summary>
        public void XuatPhieuNhapKhoCSV(DataTable dtCanhBao, string filePath)
        {
            if (dtCanhBao == null || dtCanhBao.Rows.Count == 0)
                throw new InvalidOperationException("Hiện không có mặt hàng nào dưới định mức tồn kho để xuất phiếu.");
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Đường dẫn lưu file không hợp lệ.");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("MaDV,TenDichVu,LoaiDichVu,DonGia,TonKhoHienTai,MucDoCanhBao,SoLuongDeXuatNhap");

            foreach (DataRow row in dtCanhBao.Rows)
            {
                string line = string.Format("{0},{1},{2},{3},{4},{5},{6}",
                    EscapeCsv(row["MaDV"].ToString()),
                    EscapeCsv(row["TenDV"].ToString()),
                    EscapeCsv(row["LoaiDV"].ToString()),
                    Convert.ToDecimal(row["DonGia"]).ToString("0"),
                    row["TonKho"],
                    EscapeCsv(row["MucDoCanhBao"].ToString()),
                    row["DeXuatNhap"]);
                sb.AppendLine(line);
            }

            // UTF-8 with BOM
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        private string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "\"\"";
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }
}
