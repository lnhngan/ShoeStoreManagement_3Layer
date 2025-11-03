using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DAO;
using DTO;

namespace QLCHGiayDep
{
    public partial class frm_DoiMatKhau : Form
    {
        public frm_DoiMatKhau()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            string ten = txtTenDangNhap.Text.Trim();
            string matKhauCu = txtMatKhau.Text;
            string matKhauMoi = txtMatKhauMoi.Text;
            string xacNhanMK = txtXacNhanMK.Text;

            if (matKhauMoi != xacNhanMK)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận không khớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            NguoiDung_DTO nguoiDung = NguoiDung_BUS.LayNguoiDung(ten, matKhauCu);

            if (nguoiDung == null)
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu cũ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Cập nhật mật khẩu mới
            using (MD5 md5 = MD5.Create())
            {
                nguoiDung.SMatKhau = GetMd5Hash(md5, matKhauMoi);
            }

            bool ketQua = NguoiDung_DAO.CapNhatNguoiDung(nguoiDung);

            if (ketQua)
            {
                MessageBox.Show("Đổi mật khẩu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Đổi mật khẩu thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string GetMd5Hash(MD5 md5Hash, string input)
        {
            byte[] data = md5Hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(input));
            StringBuilder sBuilder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            // Nếu checkbox được chọn, hiển thị mật khẩu; nếu không, ẩn mật khẩu
            bool hienMatKhau = chkHienMatKhau.Checked;

            txtMatKhau.UseSystemPasswordChar = !hienMatKhau;
            txtMatKhauMoi.UseSystemPasswordChar = !hienMatKhau;
            txtXacNhanMK.UseSystemPasswordChar = !hienMatKhau;
        }
    }
}
