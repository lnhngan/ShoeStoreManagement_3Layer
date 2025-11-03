using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;



namespace DAO
{
    public class SanPham_DAO
    {
        static SqlConnection con;
       

        // Lấy danh sách tất cả sản phẩm
        public static List<SanPham_DTO> LayDSSanPham()
        {
            string sTruyVan = "select * from SanPham";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            List<SanPham_DTO> lstSanPham = new List<DTO.SanPham_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                SanPham_DTO sp = new SanPham_DTO();
                sp.SMaSP = dt.Rows[i]["MaSP"].ToString();
                sp.STenSP = dt.Rows[i]["TenSP"].ToString();
                sp.SThuongHieu = dt.Rows[i]["ThuongHieu"].ToString();
                sp.FGia = float.Parse(dt.Rows[i]["Gia"].ToString());
                sp.ITonKho = int.Parse(dt.Rows[i]["TonKho"].ToString());
                lstSanPham.Add(sp);
            }
            DataProvider.DongKetNoi(con);
            return lstSanPham;
        }

        // lấy tên thương hiệu
        public static List<SanPham_DTO> LayThuongHieu()
        {
            string sTruyVan = "SELECT DISTINCT ThuongHieu FROM SanPham";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            List<SanPham_DTO> lstThuongHieu = new List<SanPham_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                SanPham_DTO th = new SanPham_DTO();
                th.SThuongHieu = dt.Rows[i]["ThuongHieu"].ToString();
                
                lstThuongHieu.Add(th);
            }
            DataProvider.DongKetNoi(con);
            return lstThuongHieu;
        }

        // Lấy thông tin sản phẩm theo mã, trả về null nếu không thấy
        public static SanPham_DTO TimSanPhamTheoMa(string ma)
        {
            string sTruyVan = string.Format(@"select * from SanPham where MaSP=N'{0}'", ma);
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            SanPham_DTO sp = new SanPham_DTO();
            sp.SMaSP = dt.Rows[0]["MaSP"].ToString();
            sp.STenSP = dt.Rows[0]["TenSP"].ToString();
            sp.FGia = float.Parse(dt.Rows[0]["Gia"].ToString());
            sp.ITonKho = int.Parse(dt.Rows[0]["TonKho"].ToString());
            sp.SThuongHieu = dt.Rows[0]["ThuongHieu"].ToString();

            DataProvider.DongKetNoi(con);
            return sp;
        }

        // Thêm sản phẩm
        public static bool ThemSanPham(SanPham_DTO sp)
        {
            string sTruyVan = string.Format(@"insert into SanPham values(N'{0}',N'{1}',N'{2}',N'{3}',N'{4}')", sp.SMaSP,sp.STenSP,  sp.SThuongHieu, sp.FGia, sp.ITonKho);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
           

        }

        // Xóa sản phẩm
        public static bool XoaSanPham(SanPham_DTO sp)
        {
            string sTruyVan = string.Format(@"delete from SanPham where MaSP=N'{0}'", sp.SMaSP);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        // Sửa Nhân Viên
        public static bool SuaSanPham(SanPham_DTO sp)
        {
            string sTruyVan = string.Format(@"update SanPham set TenSP=N'{0}',ThuongHieu=N'{1}',Gia=N'{2}',TonKho=N'{3}' where MaSP=N'{4}'", sp.STenSP,sp.SThuongHieu,sp.FGia, sp.ITonKho,sp.SMaSP);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;

        }

        // Tìm ds sản phẩm theo tên, trả về null nếu không thấy
        public static List<SanPham_DTO> TimSanPhamTheoTen(string ten)
        {
            string sTruyVan = string.Format(@"select * from SanPham where TenSP like '%{0}%'", ten);
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            List<SanPham_DTO> lstSanPham = new List<DTO.SanPham_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                SanPham_DTO sp = new SanPham_DTO();
                sp.SMaSP = dt.Rows[i]["MaSP"].ToString();
                sp.STenSP = dt.Rows[i]["TenSP"].ToString();
                sp.SThuongHieu = dt.Rows[i]["ThuongHieu"].ToString();
                sp.FGia = float.Parse(dt.Rows[0]["Gia"].ToString());
                sp.ITonKho = int.Parse(dt.Rows[0]["TonKho"].ToString());
                lstSanPham.Add(sp);
            }
            DataProvider.DongKetNoi(con);
            return lstSanPham;
        }
    }
}
