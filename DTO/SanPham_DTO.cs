using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SanPham_DTO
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

        private float fGia;

        public float FGia
        {
            get { return fGia; }
            set { fGia = value; }
        }

        private int iTonKho;

        public int ITonKho
        {
            get { return iTonKho; }
            set { iTonKho = value; }



        }
    }
}
