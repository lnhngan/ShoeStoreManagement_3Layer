using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    public class HoaDon_BUS
    {
        //Lấy ds hóa đơn
        public static List<HoaDon_DTO> LayDSHoaDon()
        {
            return HoaDon_DAO.LayDSHoaDon();
        }
        //Thêm Hóa Đơn
        public static bool ThemHoaDon(HoaDon_DTO hd)
        {
            return HoaDon_DAO.ThemHoaDon(hd);
        }
        //Tìm Hóa đơn theo ngày
        public static List<HoaDon_DTO> LayDSHoaDonTheoNgay(DateTime ngayXuat)
        {
            return HoaDon_DAO.LayDSHoaDonTheoNgay(ngayXuat);
        }
        //Tìm hóa đơn theo tên
        public static List<HoaDon_DTO> TimHoaDonTheoTenSP(string tenSP)
        {
            return HoaDon_DAO.TimHoaDonTheoTenSP(tenSP);
        }

        public static List<HoaDon_DTO> LayThuongHieu()
        {
            return HoaDon_DAO.LayThuongHieu();
        }

    }
}
