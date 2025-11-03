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
    public partial class frm_DangNhap : Form
    {
        public frm_DangNhap()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            // Kiểm tra dữ liệu nhập
            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Kiểm tra đăng nhập bằng NguoiDung_BUS
            NguoiDung_DTO nguoiDung = NguoiDung_BUS.LayNguoiDung(tenDangNhap, matKhau);
            if (nguoiDung != null)
            {
                //frm_Main1 frmMain = new frm_Main1();
                // Đăng nhập thành công
                MessageBox.Show("Đăng nhập thành công!", "Đăng nhập thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (nguoiDung.IQuyen == 1) // Admin
                {
                    frm_MainAdmin frmAdmin = new frm_MainAdmin();
                    frmAdmin.Show();


                    
                   // frmMain.Hide();
                }
                else if (nguoiDung.IQuyen == 2) // Client
                {
                    frm_MainNhanVien frmClient = new frm_MainNhanVien();
                    frmClient.Show();


                   
                   // frmMain.Hide();
                }

                this.Hide();
               
                
            }
            else
            {
                // Đăng nhập thất bại
                MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                this.Close();
                frm_Main1 frmMain = new frm_Main1();
                frmMain.Show();
            }
        }

        private void chkHienThiMatKhau_CheckedChanged(object sender, EventArgs e)
        {
           
           
        }

        private void chkHienThiMatKhau_Click(object sender, EventArgs e)
        {
            // Nếu checkbox được chọn, hiển thị mật khẩu; nếu không, ẩn mật khẩu
            bool hienMatKhau = chkHienThiMatKhau.Checked;

            txtMatKhau.UseSystemPasswordChar = !hienMatKhau;
        }

        private void frm_DangNhap_FormClosing(object sender, FormClosingEventArgs e)
        {
            frm_Main1 frmMain = new frm_Main1();
            frmMain.Show();
        }
    }
}
