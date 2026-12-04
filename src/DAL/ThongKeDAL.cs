using System;
using System.Data;
using System.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public class ThongKeDAL
    {
        private bool IsAllTableType(string loaiBan)
        {
            return string.IsNullOrWhiteSpace(loaiBan) || loaiBan == "Tất cả";
        }

        public DataTable GetTongQuanKPI(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            DataTable dt = new DataTable();
            string sql = @"
                SELECT
                    ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS TongDoanhThu,
                    ISNULL(SUM(hd.TienGioChoi), 0) AS DoanhThuGio,
                    ISNULL(SUM(hd.TienDichVu), 0) AS DoanhThuDichVu,
                    ISNULL(SUM(hd.GiamGia), 0) AS TongGiamGia,
                    COUNT(hd.MaHD) AS TongLuotKhach
                FROM HoaDon hd
                INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                WHERE hd.TrangThai = 1
                  AND CAST(hd.GioBatDau AS DATE) BETWEEN @TuNgay AND @DenNgay
                  AND (@AllTypes = 1 OR b.LoaiBan = @LoaiBan)";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                cmd.Parameters.AddWithValue("@AllTypes", IsAllTableType(loaiBan) ? 1 : 0);
                cmd.Parameters.AddWithValue("@LoaiBan", loaiBan ?? string.Empty);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            DataTable dt = new DataTable();
            string sql = @"
                SELECT
                    CAST(hd.GioBatDau AS DATE) AS Ngay,
                    ISNULL(SUM(hd.TienGioChoi), 0) AS TienGioChoi,
                    ISNULL(SUM(hd.TienDichVu), 0) AS TienDichVu,
                    ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS TongDoanhThu
                FROM HoaDon hd
                INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                WHERE hd.TrangThai = 1
                  AND CAST(hd.GioBatDau AS DATE) BETWEEN @TuNgay AND @DenNgay
                  AND (@AllTypes = 1 OR b.LoaiBan = @LoaiBan)
                GROUP BY CAST(hd.GioBatDau AS DATE)
                ORDER BY CAST(hd.GioBatDau AS DATE) ASC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                cmd.Parameters.AddWithValue("@AllTypes", IsAllTableType(loaiBan) ? 1 : 0);
                cmd.Parameters.AddWithValue("@LoaiBan", loaiBan ?? string.Empty);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetDoanhThuTheoLoaiBan(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            DataTable dt = new DataTable();
            string sql = @"
                SELECT
                    b.LoaiBan,
                    ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS TongDoanhThu,
                    COUNT(hd.MaHD) AS SoHoaDon
                FROM HoaDon hd
                INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                WHERE hd.TrangThai = 1
                  AND CAST(hd.GioBatDau AS DATE) BETWEEN @TuNgay AND @DenNgay
                  AND (@AllTypes = 1 OR b.LoaiBan = @LoaiBan)
                GROUP BY b.LoaiBan
                ORDER BY TongDoanhThu DESC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                cmd.Parameters.AddWithValue("@AllTypes", IsAllTableType(loaiBan) ? 1 : 0);
                cmd.Parameters.AddWithValue("@LoaiBan", loaiBan ?? string.Empty);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetTop5DichVuBanChay(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            DataTable dt = new DataTable();
            string sql = @"
                SELECT TOP 5
                    m.TenDV,
                    m.LoaiDV,
                    SUM(ct.SoLuong) AS TongSoLuong,
                    SUM(ct.SoLuong * ct.DonGia) AS DoanhThu
                FROM ChiTietHoaDon ct
                INNER JOIN HoaDon hd ON ct.MaHD = hd.MaHD
                INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                WHERE hd.TrangThai = 1
                  AND CAST(hd.GioBatDau AS DATE) BETWEEN @TuNgay AND @DenNgay
                  AND (@AllTypes = 1 OR b.LoaiBan = @LoaiBan)
                GROUP BY m.TenDV, m.LoaiDV
                ORDER BY TongSoLuong DESC, DoanhThu DESC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                cmd.Parameters.AddWithValue("@AllTypes", IsAllTableType(loaiBan) ? 1 : 0);
                cmd.Parameters.AddWithValue("@LoaiBan", loaiBan ?? string.Empty);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetLuotKhachTheoKhungGio(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            DataTable dt = new DataTable();
            string sql = @"
                WITH KhungGio AS (
                    SELECT 1 AS ThuTu, N'08h-12h' AS TenKhungGio
                    UNION ALL SELECT 2, N'12h-16h'
                    UNION ALL SELECT 3, N'16h-19h'
                    UNION ALL SELECT 4, N'19h-23h'
                    UNION ALL SELECT 5, N'Sau 23h'
                ),
                ThongKe AS (
                    SELECT
                        CASE
                            WHEN DATEPART(HOUR, hd.GioBatDau) >= 8  AND DATEPART(HOUR, hd.GioBatDau) < 12 THEN N'08h-12h'
                            WHEN DATEPART(HOUR, hd.GioBatDau) >= 12 AND DATEPART(HOUR, hd.GioBatDau) < 16 THEN N'12h-16h'
                            WHEN DATEPART(HOUR, hd.GioBatDau) >= 16 AND DATEPART(HOUR, hd.GioBatDau) < 19 THEN N'16h-19h'
                            WHEN DATEPART(HOUR, hd.GioBatDau) >= 19 AND DATEPART(HOUR, hd.GioBatDau) < 23 THEN N'19h-23h'
                            ELSE N'Sau 23h'
                        END AS TenKhungGio,
                        COUNT(hd.MaHD) AS SoLuot
                    FROM HoaDon hd
                    INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                    WHERE hd.TrangThai = 1
                      AND CAST(hd.GioBatDau AS DATE) BETWEEN @TuNgay AND @DenNgay
                      AND (@AllTypes = 1 OR b.LoaiBan = @LoaiBan)
                    GROUP BY
                        CASE
                            WHEN DATEPART(HOUR, hd.GioBatDau) >= 8  AND DATEPART(HOUR, hd.GioBatDau) < 12 THEN N'08h-12h'
                            WHEN DATEPART(HOUR, hd.GioBatDau) >= 12 AND DATEPART(HOUR, hd.GioBatDau) < 16 THEN N'12h-16h'
                            WHEN DATEPART(HOUR, hd.GioBatDau) >= 16 AND DATEPART(HOUR, hd.GioBatDau) < 19 THEN N'16h-19h'
                            WHEN DATEPART(HOUR, hd.GioBatDau) >= 19 AND DATEPART(HOUR, hd.GioBatDau) < 23 THEN N'19h-23h'
                            ELSE N'Sau 23h'
                        END
                )
                SELECT k.TenKhungGio, ISNULL(t.SoLuot, 0) AS SoLuot
                FROM KhungGio k
                LEFT JOIN ThongKe t ON k.TenKhungGio = t.TenKhungGio
                ORDER BY k.ThuTu ASC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                cmd.Parameters.AddWithValue("@AllTypes", IsAllTableType(loaiBan) ? 1 : 0);
                cmd.Parameters.AddWithValue("@LoaiBan", loaiBan ?? string.Empty);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetHieuSuatBan(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            DataTable dt = new DataTable();
            string sql = @"
                SELECT
                    b.MaBan,
                    b.TenBan,
                    b.LoaiBan,
                    COUNT(hd.MaHD) AS SoLuotMo,
                    CAST(ISNULL(SUM(DATEDIFF(MINUTE, hd.GioBatDau, hd.GioKetThuc)) / 60.0, 0) AS DECIMAL(10, 2)) AS TongGioChoi,
                    ISNULL(SUM(hd.TienGioChoi), 0) AS DoanhThuGio,
                    ISNULL(SUM(hd.TienDichVu), 0) AS DoanhThuDV,
                    ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS TongCong
                FROM BanBida b
                LEFT JOIN HoaDon hd
                    ON b.MaBan = hd.MaBan
                   AND hd.TrangThai = 1
                   AND CAST(hd.GioBatDau AS DATE) BETWEEN @TuNgay AND @DenNgay
                WHERE (@AllTypes = 1 OR b.LoaiBan = @LoaiBan)
                GROUP BY b.MaBan, b.TenBan, b.LoaiBan
                ORDER BY TongCong DESC, b.MaBan ASC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                cmd.Parameters.AddWithValue("@AllTypes", IsAllTableType(loaiBan) ? 1 : 0);
                cmd.Parameters.AddWithValue("@LoaiBan", loaiBan ?? string.Empty);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetCanhBaoTonKho(int nguongCanhBao = 10)
        {
            DataTable dt = new DataTable();
            string sql = @"
                SELECT
                    MaDV,
                    TenDV,
                    LoaiDV,
                    DonGia,
                    TonKho,
                    CASE
                        WHEN TonKho <= 5 THEN N'Cần nhập gấp'
                        ELSE N'Sắp hết hàng'
                    END AS MucDoCanhBao,
                    (30 - TonKho) AS DeXuatNhap
                FROM MenuDichVu
                WHERE LoaiDV IN (N'Đồ ăn', N'Đồ uống')
                  AND TonKho <= @Nguong
                ORDER BY TonKho ASC, TenDV ASC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Nguong", nguongCanhBao);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}
