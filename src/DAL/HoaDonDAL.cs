using System;
using System.Data;
using System.Data.SqlClient;
using BilliardsClub.DTO;

namespace BilliardsClub.DAL
{
    public class HoaDonDAL
    {
        public HoaDonDTO GetHoaDonDangMoByBan(int maBan)
        {
            string sql = @"
                SELECT TOP 1 hd.MaHD, hd.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio,
                       hd.GioBatDau, hd.GioKetThuc, hd.TienGioChoi, hd.TienDichVu,
                       hd.GiamGia, hd.TrangThai
                FROM HoaDon hd
                INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                WHERE hd.MaBan = @MaBan AND hd.TrangThai = 0
                ORDER BY hd.MaHD DESC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new HoaDonDTO
                        {
                            MaHD = Convert.ToInt32(reader["MaHD"]),
                            MaBan = Convert.ToInt32(reader["MaBan"]),
                            TenBan = reader["TenBan"].ToString(),
                            LoaiBan = reader["LoaiBan"].ToString(),
                            GiaTheoGio = Convert.ToDecimal(reader["GiaTheoGio"]),
                            GioBatDau = Convert.ToDateTime(reader["GioBatDau"]),
                            GioKetThuc = reader["GioKetThuc"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["GioKetThuc"]),
                            TienGioChoi = Convert.ToDecimal(reader["TienGioChoi"]),
                            TienDichVu = Convert.ToDecimal(reader["TienDichVu"]),
                            GiamGia = Convert.ToDecimal(reader["GiamGia"]),
                            TrangThai = Convert.ToBoolean(reader["TrangThai"])
                        };
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Disconnected Model: sử dụng SqlDataAdapter nạp ChiTietHoaDon vào DataTable
        /// </summary>
        public DataTable GetChiTietHoaDonTable(int maHD)
        {
            DataTable dt = new DataTable();
            string sql = @"
                SELECT ct.MaHD, ct.MaDV, m.TenDV, m.LoaiDV, ct.SoLuong, ct.DonGia,
                       (ct.SoLuong * ct.DonGia) AS ThanhTien, m.TonKho
                FROM ChiTietHoaDon ct
                INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                WHERE ct.MaHD = @MaHD
                ORDER BY m.TenDV ASC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public int GetSoLuongDaGoiTrongHoaDon(int maHD, int maDV)
        {
            string sql = "SELECT ISNULL(SoLuong, 0) FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.Parameters.AddWithValue("@MaDV", maDV);
                conn.Open();
                object val = cmd.ExecuteScalar();
                return val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
            }
        }

        public void ThemHoacCongDonDichVu(int maHD, int maDV, int soLuongThem, decimal donGia)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string upsertSql = @"
                            IF EXISTS (SELECT 1 FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV)
                                UPDATE ChiTietHoaDon
                                SET SoLuong = SoLuong + @SoLuong
                                WHERE MaHD = @MaHD AND MaDV = @MaDV
                            ELSE
                                INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia)
                                VALUES (@MaHD, @MaDV, @SoLuong, @DonGia)";

                        using (SqlCommand cmd = new SqlCommand(upsertSql, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaHD", maHD);
                            cmd.Parameters.AddWithValue("@MaDV", maDV);
                            cmd.Parameters.AddWithValue("@SoLuong", soLuongThem);
                            cmd.Parameters.AddWithValue("@DonGia", donGia);
                            cmd.ExecuteNonQuery();
                        }

                        CapNhatTienDichVuHoaDon(conn, tran, maHD);
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public void GiamSoLuongHoacXoaDichVu(int maHD, int maDV, int soLuongGiam)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        int currentQty = 0;
                        using (SqlCommand checkCmd = new SqlCommand(
                            "SELECT SoLuong FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV", conn, tran))
                        {
                            checkCmd.Parameters.AddWithValue("@MaHD", maHD);
                            checkCmd.Parameters.AddWithValue("@MaDV", maDV);
                            object val = checkCmd.ExecuteScalar();
                            if (val == null || val == DBNull.Value)
                            {
                                tran.Rollback();
                                return;
                            }
                            currentQty = Convert.ToInt32(val);
                        }

                        if (currentQty - soLuongGiam <= 0)
                        {
                            using (SqlCommand delCmd = new SqlCommand(
                                "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV", conn, tran))
                            {
                                delCmd.Parameters.AddWithValue("@MaHD", maHD);
                                delCmd.Parameters.AddWithValue("@MaDV", maDV);
                                delCmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (SqlCommand updCmd = new SqlCommand(
                                "UPDATE ChiTietHoaDon SET SoLuong = SoLuong - @SoLuongGiam WHERE MaHD = @MaHD AND MaDV = @MaDV", conn, tran))
                            {
                                updCmd.Parameters.AddWithValue("@MaHD", maHD);
                                updCmd.Parameters.AddWithValue("@MaDV", maDV);
                                updCmd.Parameters.AddWithValue("@SoLuongGiam", soLuongGiam);
                                updCmd.ExecuteNonQuery();
                            }
                        }

                        CapNhatTienDichVuHoaDon(conn, tran, maHD);
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public void XoaDichVu(int maHD, int maDV)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand delCmd = new SqlCommand(
                            "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV", conn, tran))
                        {
                            delCmd.Parameters.AddWithValue("@MaHD", maHD);
                            delCmd.Parameters.AddWithValue("@MaDV", maDV);
                            delCmd.ExecuteNonQuery();
                        }

                        CapNhatTienDichVuHoaDon(conn, tran, maHD);
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        private void CapNhatTienDichVuHoaDon(SqlConnection conn, SqlTransaction tran, int maHD)
        {
            string sql = @"
                UPDATE HoaDon
                SET TienDichVu = ISNULL((SELECT SUM(SoLuong * DonGia) FROM ChiTietHoaDon WHERE MaHD = @MaHD), 0)
                WHERE MaHD = @MaHD";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Nghiệp vụ Thanh toán với SqlTransaction nguyên tử:
        /// 1. Cập nhật HoaDon (GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai = 1)
        /// 2. Trừ TonKho trong MenuDichVu cho các món trong ChiTietHoaDon (bỏ qua LoaiDV = N'Phụ kiện')
        /// 3. Cập nhật BanBida.TrangThai = N'Trống'
        /// </summary>
        public void ThanhToanHoaDon(int maHD, int maBan, DateTime gioKetThuc, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Kiểm tra tồn kho trước khi trừ cho các nhóm Đồ ăn / Đồ uống
                        string checkStockSql = @"
                            SELECT m.TenDV, m.TonKho, ct.SoLuong
                            FROM ChiTietHoaDon ct
                            INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                            WHERE ct.MaHD = @MaHD AND m.LoaiDV <> N'Phụ kiện' AND m.TonKho < ct.SoLuong";

                        using (SqlCommand checkCmd = new SqlCommand(checkStockSql, conn, tran))
                        {
                            checkCmd.Parameters.AddWithValue("@MaHD", maHD);
                            using (SqlDataReader reader = checkCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string tenDV = reader["TenDV"].ToString();
                                    int tonKho = Convert.ToInt32(reader["TonKho"]);
                                    int soLuong = Convert.ToInt32(reader["SoLuong"]);
                                    throw new InvalidOperationException(string.Format(
                                        "Không đủ tồn kho để thanh toán cho món '{0}' (Tồn kho: {1}, Cần trừ: {2}).",
                                        tenDV, tonKho, soLuong));
                                }
                            }
                        }

                        // 1. Cập nhật HoaDon
                        string updateHdSql = @"
                            UPDATE HoaDon
                            SET GioKetThuc = @GioKetThuc,
                                TienGioChoi = @TienGioChoi,
                                TienDichVu = @TienDichVu,
                                GiamGia = @GiamGia,
                                TrangThai = 1
                            WHERE MaHD = @MaHD AND TrangThai = 0";

                        using (SqlCommand updateHdCmd = new SqlCommand(updateHdSql, conn, tran))
                        {
                            updateHdCmd.Parameters.AddWithValue("@GioKetThuc", gioKetThuc);
                            updateHdCmd.Parameters.AddWithValue("@TienGioChoi", tienGioChoi);
                            updateHdCmd.Parameters.AddWithValue("@TienDichVu", tienDichVu);
                            updateHdCmd.Parameters.AddWithValue("@GiamGia", giamGia);
                            updateHdCmd.Parameters.AddWithValue("@MaHD", maHD);
                            int affected = updateHdCmd.ExecuteNonQuery();
                            if (affected == 0)
                                throw new InvalidOperationException("Hóa đơn đã được thanh toán hoặc không tồn tại.");
                        }

                        // 2. Trừ tồn kho các món (bỏ qua Phụ kiện)
                        string deductStockSql = @"
                            UPDATE m
                            SET m.TonKho = m.TonKho - ct.SoLuong
                            FROM MenuDichVu m
                            INNER JOIN ChiTietHoaDon ct ON m.MaDV = ct.MaDV
                            WHERE ct.MaHD = @MaHD AND m.LoaiDV <> N'Phụ kiện'";

                        using (SqlCommand deductCmd = new SqlCommand(deductStockSql, conn, tran))
                        {
                            deductCmd.Parameters.AddWithValue("@MaHD", maHD);
                            deductCmd.ExecuteNonQuery();
                        }

                        // 3. Giải phóng bàn về trạng thái Trống
                        string freeTableSql = "UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBan";
                        using (SqlCommand freeCmd = new SqlCommand(freeTableSql, conn, tran))
                        {
                            freeCmd.Parameters.AddWithValue("@MaBan", maBan);
                            freeCmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
