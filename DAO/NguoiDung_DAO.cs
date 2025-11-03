using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class NguoiDung_DAO
    {
        static SqlConnection con;

        // Lấy thông tin người dùng có tên đăng nhập và mật khẩu tương ứng, trả về null nếu không thấy
        public static NguoiDung_DTO LayNguoiDung(string ten, string matkhau)
        {
            string sTruyVan = "SELECT * FROM NguoiDung WHERE ten = @ten AND matkhau = @matkhau";
            con = DataProvider.MoKetNoi();
            if (con == null)
            {
                return null;
            }

            using (SqlCommand cmd = new SqlCommand(sTruyVan, con))
            {
                cmd.Parameters.AddWithValue("@ten", ten);
                cmd.Parameters.AddWithValue("@matkhau", matkhau);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count == 0)
                    {
                        DataProvider.DongKetNoi(con);
                        return null;
                    }

                    NguoiDung_DTO nd = new NguoiDung_DTO();
                    nd.STen = dt.Rows[0]["ten"].ToString();
                    nd.SMatKhau = dt.Rows[0]["matkhau"].ToString();
                    nd.IQuyen = int.Parse(dt.Rows[0]["quyen"].ToString());
                    DataProvider.DongKetNoi(con);
                    return nd;
                }
            }
        }

        public static bool CapNhatNguoiDung(NguoiDung_DTO nd)
        {
            string sql = "UPDATE NguoiDung SET matkhau = @matkhau WHERE ten = @ten";
            con = DataProvider.MoKetNoi();
            if (con == null)
            {
                return false;
            }

            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@matkhau", nd.SMatKhau);
                    cmd.Parameters.AddWithValue("@ten", nd.STen);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi cập nhật người dùng: " + ex.Message);
                return false;
            }
            finally
            {
                DataProvider.DongKetNoi(con);
            }
        }

       
    }
}