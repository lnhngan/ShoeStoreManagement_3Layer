using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class HoaDon_DTO
    {
        private string sMaSP;

        public string SMaSP
        {
            get { return sMaSP; }
            set { sMaSP = value; }
        }

        private string sTenSP;

        public string STenSP
        {
            get { return sTenSP; }
            set { sTenSP = value; }
        }


        private string sThuongHieu;

        public string SThuongHieu
        {
            get { return sThuongHieu; }
            set { sThuongHieu = value; }
        }

        private int iSoLuong;

        public int ISoLuong
        {
            get { return iSoLuong; }
            set { iSoLuong = value; }
        }

        private DateTime dtNgayXuat;

        public DateTime DtNgayXuat
        {
            get { return dtNgayXuat; }
            set { dtNgayXuat = value; }
        }

        private float fTong;

        public float FTong
        {
            get { return fTong; }
            set { fTong = value; }

        }
    }
}
