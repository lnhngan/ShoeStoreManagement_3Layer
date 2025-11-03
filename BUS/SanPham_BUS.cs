using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    public class SanPham_BUS
    {
        //Lấy DS Sản Phẩm
        public static List<SanPham_DTO> LayDSSanPham()
        {
            return SanPham_DAO.LayDSSanPham();
        }
        //Lấy Tên Thương Hiệu
        public static List<SanPham_DTO> LayThuongHieu()
        {
            return SanPham_DAO.LayThuongHieu();
        }
        //Thêm Sản Phẩm
        public static bool ThemSanPham(SanPham_DTO sp)
        {
            return SanPham_DAO.ThemSanPham(sp);
        }

        //Lấy một sản phẩm theo mã
        public static SanPham_DTO TimSanPhamTheoMa(string ma)
        {
            return SanPham_DAO.TimSanPhamTheoMa(ma);
        }

        //Xóa 1 sản phẩm
        public static bool XoaSanPham(SanPham_DTO sp)
        {
            return SanPham_DAO.XoaSanPham(sp);
        }

        //Sửa 1 sản phẩm
        public static bool SuaSanPham(SanPham_DTO sp)
        {
            return SanPham_DAO.SuaSanPham(sp);
        }


        //Lấy DS sản phẩm theo tên
        public static List<SanPham_DTO> TimSanPhamTheoTen(string ten)
        {
            return SanPham_DAO.TimSanPhamTheoTen(ten);
        }

    }
}
