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
    public class NhanVien_DAO
    {
        static SqlConnection con;

        // Lấy danh sách tất cả nhân viên
        public static List<NhanVien_DTO> LayDSNhanVien()
        {
            string sTruyVan = "select * from NhanVien";
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            List<NhanVien_DTO> lstNhanVien = new List<DTO.NhanVien_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                NhanVien_DTO nv = new NhanVien_DTO();
                nv.SMaNV = dt.Rows[i]["MaNV"].ToString();
                nv.SHoTenNV = dt.Rows[i]["HoTenNV"].ToString();
                nv.SGioiTinh = dt.Rows[i]["GioiTinh"].ToString();
                nv.DtNgaySinh = DateTime.Parse(dt.Rows[i]["NgaySinh"].ToString());
                nv.SSDT = dt.Rows[i]["SDT"].ToString();
                nv.SQueQuan = dt.Rows[i]["QueQuan"].ToString();
                lstNhanVien.Add(nv);
            }
            DataProvider.DongKetNoi(con);
            return lstNhanVien;
        }

        // Thêm nhân viên
        public static bool ThemNhanVien(NhanVien_DTO nv)
        {
            string sTruyVan = string.Format(@"insert into NhanVien values('{0}',N'{1}','{2}',N'{3}','{4}',N'{5}')", nv.SMaNV, nv.SHoTenNV, nv.DtNgaySinh, nv.SSDT, nv.SQueQuan, nv.SGioiTinh);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
           

        }

        //Tìm Nhân Viên Theo Mã Xem Có Trùng Không
        public static NhanVien_DTO TimNhanVienTheoMa(string ma)
        {
            string sTruyVan = string.Format(@"select * from nhanvien where manv=N'{0}'", ma);
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            NhanVien_DTO nv = new NhanVien_DTO();
            nv.SMaNV = dt.Rows[0]["MaNV"].ToString();
            nv.SHoTenNV = dt.Rows[0]["HoTenNV"].ToString();
            nv.SGioiTinh = dt.Rows[0]["GioiTinh"].ToString();
            nv.DtNgaySinh = DateTime.Parse(dt.Rows[0]["NgaySinh"].ToString());
            nv.SSDT = dt.Rows[0]["SDT"].ToString();
            nv.SQueQuan = dt.Rows[0]["QueQuan"].ToString();

            DataProvider.DongKetNoi(con);
            return nv;
        }

        // Tìm ds nhân viên theo tên, trả về null nếu không thấy
        public static List<NhanVien_DTO> TimNhanVienTheoTen(string ten)
        {
            string sTruyVan = string.Format(@"select * from NhanVien where HoTenNV like '%{0}%'", ten);
            con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sTruyVan, con);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            List<NhanVien_DTO> lstNhanVien = new List<DTO.NhanVien_DTO>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                NhanVien_DTO nv = new NhanVien_DTO();
                nv.SMaNV = dt.Rows[i]["MaNV"].ToString();
                nv.SHoTenNV = dt.Rows[i]["HoTenNV"].ToString();
                nv.SSDT = dt.Rows[i]["SDT"].ToString();
                nv.SGioiTinh = dt.Rows[i]["GioiTinh"].ToString();
                nv.DtNgaySinh = DateTime.Parse(dt.Rows[i]["NgaySinh"].ToString());
                nv.SQueQuan = dt.Rows[i]["QueQuan"].ToString();
                lstNhanVien.Add(nv);
            }
            DataProvider.DongKetNoi(con);
            return lstNhanVien;
        }

        // Xóa nhân viên
        public static bool XoaNhanVien(NhanVien_DTO nv)
        {
            string sTruyVan = string.Format(@"delete from NhanVien where MaNV=N'{0}'", nv.SMaNV);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
        // Sửa nhân viên
        public static bool SuaNhanVien(NhanVien_DTO nv)
        {
            string sTruyVan = string.Format(@"update NhanVien set HoTenNV=N'{0}',NgaySinh=N'{1}',SDT=N'{2}',QueQuan=N'{3}',GioiTinh=N'{4}' where MaNV=N'{5}'", nv.SHoTenNV, nv.DtNgaySinh, nv.SSDT, nv.SQueQuan, nv.SGioiTinh, nv.SMaNV);
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sTruyVan, con);
            DataProvider.DongKetNoi(con);
            return kq;

        }

    }
}
