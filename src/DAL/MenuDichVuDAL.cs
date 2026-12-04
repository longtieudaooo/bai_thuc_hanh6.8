using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BilliardsClub.DTO;

namespace BilliardsClub.DAL
{
    public class MenuDichVuDAL
    {
        public List<MenuDichVuDTO> GetAllMenu()
        {
            List<MenuDichVuDTO> list = new List<MenuDichVuDTO>();
            string sql = "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu ORDER BY LoaiDV ASC, TenDV ASC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new MenuDichVuDTO
                        {
                            MaDV = Convert.ToInt32(reader["MaDV"]),
                            TenDV = reader["TenDV"].ToString(),
                            LoaiDV = reader["LoaiDV"].ToString(),
                            DonGia = Convert.ToDecimal(reader["DonGia"]),
                            TonKho = Convert.ToInt32(reader["TonKho"])
                        });
                    }
                }
            }
            return list;
        }

        public DataTable GetAllMenuTable()
        {
            DataTable dt = new DataTable();
            string sql = "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu ORDER BY MaDV ASC";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public MenuDichVuDTO GetById(int maDV)
        {
            string sql = "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu WHERE MaDV = @MaDV";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaDV", maDV);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new MenuDichVuDTO
                        {
                            MaDV = Convert.ToInt32(reader["MaDV"]),
                            TenDV = reader["TenDV"].ToString(),
                            LoaiDV = reader["LoaiDV"].ToString(),
                            DonGia = Convert.ToDecimal(reader["DonGia"]),
                            TonKho = Convert.ToInt32(reader["TonKho"])
                        };
                    }
                }
            }
            return null;
        }

        public int Insert(MenuDichVuDTO item)
        {
            string sql = @"
                INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho)
                VALUES (@TenDV, @LoaiDV, @DonGia, @TonKho);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenDV", item.TenDV);
                cmd.Parameters.AddWithValue("@LoaiDV", item.LoaiDV);
                cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
                cmd.Parameters.AddWithValue("@TonKho", item.TonKho);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool Update(MenuDichVuDTO item)
        {
            string sql = @"
                UPDATE MenuDichVu
                SET TenDV = @TenDV, LoaiDV = @LoaiDV, DonGia = @DonGia, TonKho = @TonKho
                WHERE MaDV = @MaDV";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaDV", item.MaDV);
                cmd.Parameters.AddWithValue("@TenDV", item.TenDV);
                cmd.Parameters.AddWithValue("@LoaiDV", item.LoaiDV);
                cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
                cmd.Parameters.AddWithValue("@TonKho", item.TonKho);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maDV)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(1) FROM ChiTietHoaDon WHERE MaDV = @MaDV", conn))
                {
                    checkCmd.Parameters.AddWithValue("@MaDV", maDV);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        throw new InvalidOperationException(
                            "Không thể xóa dịch vụ đã phát sinh trong lịch sử hóa đơn. Bạn có thể cập nhật lại tên/giá hoặc tồn kho.");
                    }
                }

                using (SqlCommand delCmd = new SqlCommand("DELETE FROM MenuDichVu WHERE MaDV = @MaDV", conn))
                {
                    delCmd.Parameters.AddWithValue("@MaDV", maDV);
                    return delCmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool NhapThemTonKho(int maDV, int soLuongNhap)
        {
            string sql = "UPDATE MenuDichVu SET TonKho = TonKho + @SoLuongNhap WHERE MaDV = @MaDV";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaDV", maDV);
                cmd.Parameters.AddWithValue("@SoLuongNhap", soLuongNhap);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
