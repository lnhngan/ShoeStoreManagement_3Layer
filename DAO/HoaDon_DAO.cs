using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAO
{
    public class HoaDon_DAO
    {
        static SqlConnection con;

        // Lấy danh sách tất cả hóa đơn
        public static List<HoaDon_DTO> LayDSHoaDon()
        {
            string sTruyVan = "select * from HoaDon";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            List<HoaDon_DTO> lstHoaDon = new List<DTO.HoaDon_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                HoaDon_DTO hd = new HoaDon_DTO();
                hd.SMaSP = dt.Rows[i]["MaSP"].ToString();
                hd.STenSP = dt.Rows[i]["TenSP"].ToString();
                hd.SThuongHieu = dt.Rows[i]["ThuongHieu"].ToString();
                hd.FTong = float.Parse(dt.Rows[i]["TongTien"].ToString());
                hd.ISoLuong = int.Parse(dt.Rows[i]["SoLuong"].ToString());
                hd.DtNgayXuat = DateTime.Parse(dt.Rows[i]["NgayXuat"].ToString());
                lstHoaDon.Add(hd);
            }
            DataProvider.DongKetNoi(con);
            return lstHoaDon;
        }

        // Thêm hóa đơn vào bảng HoaDon
        public static bool ThemHoaDon(HoaDon_DTO hd)
        {
            try
            {
                con = DataProvider.MoKetNoi();
                if (con == null)
                {
                    return false;
                }
                string ngayXuatFormatted = hd.DtNgayXuat.ToString("yyyy-MM-dd HH:mm:ss");
                string sTruyVan = string.Format(@"insert into HoaDon values(N'{0}',N'{1}',N'{2}',N'{3}',N'{4}',N'{5}')",hd.SMaSP, hd.STenSP, hd.SThuongHieu, hd.ISoLuong, ngayXuatFormatted, hd.FTong);
                bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
                return kq;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi thêm hóa đơn: " + ex.Message);
                return false;
            }
            finally
            {
                DataProvider.DongKetNoi(con);
            }
        }
        //Tìm Hóa Đơn Theo Ngày
        public static List<HoaDon_DTO> LayDSHoaDonTheoNgay(DateTime ngayXuat)
        {
            string ngay = ngayXuat.ToString("yyyy-MM-dd");
            string sTruyVan = $"SELECT * FROM HoaDon WHERE CAST(NgayXuat AS DATE) = '{ngay}'";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return new List<HoaDon_DTO>(); // Trả về danh sách rỗng
            }

            List<HoaDon_DTO> lstHoaDon = new List<HoaDon_DTO>();
            foreach (DataRow row in dt.Rows)
            {
                HoaDon_DTO hd = new HoaDon_DTO
                {
                    SMaSP = row["MaSP"].ToString(),
                    STenSP = row["TenSP"].ToString(),
                    SThuongHieu = row["ThuongHieu"].ToString(),
                    FTong = float.Parse(row["TongTien"].ToString()),
                    ISoLuong = int.Parse(row["SoLuong"].ToString()),
                    DtNgayXuat = DateTime.Parse(row["NgayXuat"].ToString())
                };
                lstHoaDon.Add(hd);
            }

            DataProvider.DongKetNoi(con);
            return lstHoaDon;
        }

        //Tìm Hóa Đơn Theo Tên Sản Phẩm
        public static List<HoaDon_DTO> TimHoaDonTheoTenSP(string tenSP)
        {
            string sTruyVan = $"SELECT * FROM HoaDon WHERE TenSP LIKE N'%{tenSP}%'";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return new List<HoaDon_DTO>(); // Trả về danh sách rỗng nếu không có kết quả
            }

            List<HoaDon_DTO> lstHoaDon = new List<HoaDon_DTO>();
            foreach (DataRow row in dt.Rows)
            {
                HoaDon_DTO hd = new HoaDon_DTO
                {
                    SMaSP = row["MaSP"].ToString(),
                    STenSP = row["TenSP"].ToString(),
                    SThuongHieu = row["ThuongHieu"].ToString(),
                    ISoLuong = int.Parse(row["SoLuong"].ToString()),
                    DtNgayXuat = DateTime.Parse(row["NgayXuat"].ToString()),
                    FTong = float.Parse(row["TongTien"].ToString())
                };
                lstHoaDon.Add(hd);
            }

            DataProvider.DongKetNoi(con);
            return lstHoaDon;
        }
        public static List<HoaDon_DTO> LayThuongHieu()
        {
            string sTruyVan = "SELECT DISTINCT ThuongHieu FROM HoaDon";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            List<HoaDon_DTO> lstThuongHieu = new List<HoaDon_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                HoaDon_DTO th = new HoaDon_DTO();
                th.SThuongHieu = dt.Rows[i]["ThuongHieu"].ToString();

                lstThuongHieu.Add(th);
            }
            DataProvider.DongKetNoi(con);
            return lstThuongHieu;
        }
       

    }
}
