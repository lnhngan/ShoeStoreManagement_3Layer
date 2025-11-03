using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;

namespace QLCHGiayDep
{
    public partial class frm_Main1 : Form
    {
        public frm_Main1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void frm_Main1_Load(object sender, EventArgs e)
        {
            HienThiDSSanPhamLenDatagrid();
        }

        private void HienThiDSSanPhamLenDatagrid()
        {

            List<SanPham_DTO> lstSanPham = SanPham_BUS.LayDSSanPham();
            if (lstSanPham == null || lstSanPham.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu sản phẩm để hiển thị!");
                dgDSSanPham.DataSource = null;
                return;
            }

            dgDSSanPham.DataSource = lstSanPham;



            dgDSSanPham.Columns["SMaSP"].HeaderText = "Mã Sản Phẩm";
            dgDSSanPham.Columns["STenSP"].HeaderText = "Tên Sản Phẩm";
            dgDSSanPham.Columns["SThuongHieu"].HeaderText = "Thương Hiệu";
            dgDSSanPham.Columns["FGia"].HeaderText = "Giá(VNĐ)";
            dgDSSanPham.Columns["ITonKho"].HeaderText = "Tồn Kho";

            dgDSSanPham.Columns["SMaSP"].Width = 60;
            dgDSSanPham.Columns["STenSP"].Width = 200;
            dgDSSanPham.Columns["SThuongHieu"].Width = 110;
            dgDSSanPham.Columns["FGia"].Width = 100;
            dgDSSanPham.Columns["ITonKho"].Width = 70;

        }

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form hiện tại (frm_HoaDon)

            using (frm_DangNhap formDangNhap = new frm_DangNhap())
            {
                formDangNhap.ShowDialog(); // Mở form sản phẩm dưới dạng modal
            }

           

        }

        private void btnTim_Click(object sender, EventArgs e)
        {

            string ten = txtTimSP.Text;

            List<SanPham_DTO> lstsp = SanPham_BUS.TimSanPhamTheoTen(ten);
            if (lstsp == null)
            {
                MessageBox.Show("Không tìm thấy!");
                return;
            }
            dgDSSanPham.DataSource = lstsp;
            
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa nội dung ô tìm kiếm
            txtTimSP.Text = "";
            // Tải lại danh sách nhân viên
            List<SanPham_DTO> lstsp = SanPham_BUS.LayDSSanPham();
            dgDSSanPham.DataSource = lstsp;
        }
    }
}
