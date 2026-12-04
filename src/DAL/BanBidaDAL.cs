using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BilliardsClub.DTO;

namespace BilliardsClub.DAL
{
    public class BanBidaDAL
    {
        public List<BanBidaDTO> GetAllBanBida()
        {
            List<BanBidaDTO> list = new List<BanBidaDTO>();
            string sql = @"
                SELECT b.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio, b.TrangThai,
                       hd.MaHD AS MaHDHienTai, hd.GioBatDau
                FROM BanBida b
                LEFT JOIN HoaDon hd ON b.MaBan = hd.MaBan AND hd.TrangThai = 0
                ORDER BY b.MaBan ASC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BanBidaDTO dto = new BanBidaDTO
                        {
                            MaBan = Convert.ToInt32(reader["MaBan"]),
                            TenBan = reader["TenBan"].ToString(),
                            LoaiBan = reader["LoaiBan"].ToString(),
                            GiaTheoGio = Convert.ToDecimal(reader["GiaTheoGio"]),
                            TrangThai = reader["TrangThai"].ToString(),
                            MaHDHienTai = reader["MaHDHienTai"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["MaHDHienTai"]),
                            GioBatDau = reader["GioBatDau"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["GioBatDau"])
                        };
                        list.Add(dto);
                    }
                }
            }
            return list;
        }

        public List<BanBidaDTO> GetBanTrong()
        {
            List<BanBidaDTO> list = new List<BanBidaDTO>();
            string sql = @"
                SELECT MaBan, TenBan, LoaiBan, GiaTheoGio, TrangThai
                FROM BanBida
                WHERE TrangThai = N'Trống'
                ORDER BY MaBan ASC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new BanBidaDTO
                        {
                            MaBan = Convert.ToInt32(reader["MaBan"]),
                            TenBan = reader["TenBan"].ToString(),
                            LoaiBan = reader["LoaiBan"].ToString(),
                            GiaTheoGio = Convert.ToDecimal(reader["GiaTheoGio"]),
                            TrangThai = reader["TrangThai"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public BanBidaDTO GetBanById(int maBan)
        {
            string sql = @"
                SELECT b.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio, b.TrangThai,
                       hd.MaHD AS MaHDHienTai, hd.GioBatDau
                FROM BanBida b
                LEFT JOIN HoaDon hd ON b.MaBan = hd.MaBan AND hd.TrangThai = 0
                WHERE b.MaBan = @MaBan";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new BanBidaDTO
                        {
                            MaBan = Convert.ToInt32(reader["MaBan"]),
                            TenBan = reader["TenBan"].ToString(),
                            LoaiBan = reader["LoaiBan"].ToString(),
                            GiaTheoGio = Convert.ToDecimal(reader["GiaTheoGio"]),
                            TrangThai = reader["TrangThai"].ToString(),
                            MaHDHienTai = reader["MaHDHienTai"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["MaHDHienTai"]),
                            GioBatDau = reader["GioBatDau"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["GioBatDau"])
                        };
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Nghiệp vụ Mở bàn với SqlTransaction:
        /// 1. Tạo HoaDon mới (GioBatDau = GETDATE(), TrangThai = 0)
        /// 2. Cập nhật BanBida.TrangThai = N'Đang chơi'
        /// </summary>
        public int MoBan(int maBan)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Kiểm tra trạng thái hiện tại của bàn
                        using (SqlCommand checkCmd = new SqlCommand(
                            "SELECT TrangThai FROM BanBida WITH (UPDLOCK) WHERE MaBan = @MaBan", conn, tran))
                        {
                            checkCmd.Parameters.AddWithValue("@MaBan", maBan);
                            object statusObj = checkCmd.ExecuteScalar();
                            if (statusObj == null)
                                throw new InvalidOperationException("Không tìm thấy bàn bida.");

                            string status = statusObj.ToString();
                            if (status != "Trống")
                                throw new InvalidOperationException("Chỉ có thể mở bàn đang ở trạng thái 'Trống'.");
                        }

                        // Tạo hóa đơn mới
                        int maHD;
                        using (SqlCommand insertCmd = new SqlCommand(
                            @"INSERT INTO HoaDon (MaBan, GioBatDau, TienGioChoi, TienDichVu, GiamGia, TrangThai)
                              VALUES (@MaBan, GETDATE(), 0, 0, 0, 0);
                              SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tran))
                        {
                            insertCmd.Parameters.AddWithValue("@MaBan", maBan);
                            maHD = Convert.ToInt32(insertCmd.ExecuteScalar());
                        }

                        // Cập nhật trạng thái bàn -> Đang chơi
                        using (SqlCommand updateCmd = new SqlCommand(
                            "UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBan", conn, tran))
                        {
                            updateCmd.Parameters.AddWithValue("@MaBan", maBan);
                            updateCmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                        return maHD;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Nghiệp vụ Chuyển bàn với SqlTransaction:
        /// 1. Cập nhật HoaDon.MaBan = @MaBanMoi cho hóa đơn đang mở của bàn cũ
        /// 2. Đảo trạng thái: Bàn cũ -> N'Trống', Bàn mới -> N'Đang chơi'
        /// </summary>
        public void ChuyenBan(int maBanCu, int maBanMoi)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Kiểm tra hóa đơn đang mở của bàn cũ
                        int maHD;
                        using (SqlCommand findHdCmd = new SqlCommand(
                            "SELECT TOP 1 MaHD FROM HoaDon WITH (UPDLOCK) WHERE MaBan = @MaBanCu AND TrangThai = 0", conn, tran))
                        {
                            findHdCmd.Parameters.AddWithValue("@MaBanCu", maBanCu);
                            object hdObj = findHdCmd.ExecuteScalar();
                            if (hdObj == null)
                                throw new InvalidOperationException("Bàn nguồn không có hóa đơn đang mở.");
                            maHD = Convert.ToInt32(hdObj);
                        }

                        // Kiểm tra bàn đích phải đang trống
                        using (SqlCommand checkDestCmd = new SqlCommand(
                            "SELECT TrangThai FROM BanBida WITH (UPDLOCK) WHERE MaBan = @MaBanMoi", conn, tran))
                        {
                            checkDestCmd.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                            object destObj = checkDestCmd.ExecuteScalar();
                            if (destObj == null || destObj.ToString() != "Trống")
                                throw new InvalidOperationException("Bàn đích phải đang ở trạng thái 'Trống'.");
                        }

                        // Cập nhật MaBan cho HoaDon
                        using (SqlCommand updateHdCmd = new SqlCommand(
                            "UPDATE HoaDon SET MaBan = @MaBanMoi WHERE MaHD = @MaHD", conn, tran))
                        {
                            updateHdCmd.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                            updateHdCmd.Parameters.AddWithValue("@MaHD", maHD);
                            updateHdCmd.ExecuteNonQuery();
                        }

                        // Đảo trạng thái 2 bàn
                        using (SqlCommand freeOldCmd = new SqlCommand(
                            "UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBanCu", conn, tran))
                        {
                            freeOldCmd.Parameters.AddWithValue("@MaBanCu", maBanCu);
                            freeOldCmd.ExecuteNonQuery();
                        }

                        using (SqlCommand occupyNewCmd = new SqlCommand(
                            "UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBanMoi", conn, tran))
                        {
                            occupyNewCmd.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                            occupyNewCmd.ExecuteNonQuery();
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

        public List<string> GetAllLoaiBan()
        {
            List<string> list = new List<string>();
            string sql = "SELECT DISTINCT LoaiBan FROM BanBida ORDER BY LoaiBan ASC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(reader["LoaiBan"].ToString());
                    }
                }
            }
            return list;
        }
    }
}
