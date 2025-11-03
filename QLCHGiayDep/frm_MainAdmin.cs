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
    public partial class frm_MainAdmin : Form
    {
        public frm_MainAdmin()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void frm_MainAdmin_Load(object sender, EventArgs e)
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
            dgDSSanPham.Columns["SThuongHieu"].Width = 150;
            dgDSSanPham.Columns["FGia"].Width = 100;
            dgDSSanPham.Columns["ITonKho"].Width = 70;

        }

        private void quảnLýHàngHóaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form hiện tại (frm_HoaDon)

            using (frm_SanPham formSanPham = new frm_SanPham())
            {
                formSanPham.ShowDialog(); // Mở form sản phẩm dưới dạng modal
            }

            this.Show(); // Hiện lại form cũ sau khi form mới đóng

            
        }

        private void quảnLýNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form hiện tại (frm_HoaDon)

            using (frm_NhanVien formNhanVien = new frm_NhanVien())
            {
                // Hiển thị form đăng nhập dưới dạng modal
                formNhanVien.ShowDialog();
            }

            this.Show(); // Hiện lại form cũ sau khi form mới đóng
            

           
        }

        private void hóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form hiện tại (frm_HoaDon)

            using (frm_HoaDon formHoaDon = new frm_HoaDon())
            {
                // Hiển thị form đăng nhập dưới dạng modal
                formHoaDon.ShowDialog();
            }

            this.Show(); // Hiện lại form cũ sau khi form mới đóng
           

            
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

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form hiện tại (frm_HoaDon)

            using (frm_DoiMatKhau formDoiMatKhau = new frm_DoiMatKhau())
            {
                // Hiển thị form đăng nhập dưới dạng modal
                formDoiMatKhau.ShowDialog();
            }

            this.Show(); // Hiện lại form cũ sau khi form mới đóng
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form hiện tại
            using (frm_Main1 formMain = new frm_Main1())
            {
                formMain.ShowDialog(); // Mở form đăng nhập
            }
            this.Close(); // Đóng form chính sau khi đăng xuất


        }

        private void frm_MainAdmin_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit(); // Thoát ứng dụng khi đóng form
        }

        private void hóaĐơnToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form hiện tại
            using (frm_BaoCaoHoaDon formBC = new frm_BaoCaoHoaDon())
            {
                formBC.ShowDialog(); // Mở form đăng nhập
            }
            this.Close(); // Đóng form chính sau khi đăng xuất
        }
    }
}
