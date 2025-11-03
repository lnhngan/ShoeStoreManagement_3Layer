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
    public partial class frm_NhanVien : Form
    {
        public frm_NhanVien()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void frm_NhanVien_Load(object sender, EventArgs e)
        {
            HienThiDSNhanVienLenDatagrid();
        }

        private void HienThiDSNhanVienLenDatagrid()
        {




            List<NhanVien_DTO> lstNhanVien = NhanVien_BUS.LayDSNhanVien();
            dgDSNhanVien.DataSource = lstNhanVien;
            // thứ tự các cột
            dgDSNhanVien.Columns[0].DataPropertyName = "SMaNV";
            dgDSNhanVien.Columns[1].DataPropertyName = "SHoTenNV";
            dgDSNhanVien.Columns[2].DataPropertyName = "SGioiTinh";
            dgDSNhanVien.Columns[3].DataPropertyName = "DtNgaySinh";
            dgDSNhanVien.Columns[4].DataPropertyName = "SSDT";
            dgDSNhanVien.Columns[5].DataPropertyName = "SQueQuan";


            dgDSNhanVien.Columns["SMaNV"].HeaderText = "Mã số";
            dgDSNhanVien.Columns["SHoTenNV"].HeaderText = "Họ và Tên";
            dgDSNhanVien.Columns["SGioiTinh"].HeaderText = "Giới Tính";
            dgDSNhanVien.Columns["DtNgaySinh"].HeaderText = "Ngày sinh";
            dgDSNhanVien.Columns["SSDT"].HeaderText = "Số Điện Thoại";
            dgDSNhanVien.Columns["SQueQuan"].HeaderText = "Quên Quán";
            dgDSNhanVien.Columns["SMaNV"].Width = 70;
            dgDSNhanVien.Columns["SHoTenNV"].Width = 200;
            dgDSNhanVien.Columns["SGioiTinh"].Width = 60;
            dgDSNhanVien.Columns["DtNgaySinh"].Width =100;
            dgDSNhanVien.Columns["SSDT"].Width = 100;
            dgDSNhanVien.Columns["SQueQuan"].Width = 200;

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu có bị bỏ trống 
            if (txtMaNV.Text == "" || txtHoTen.Text == "" || txtSDT.Text == "" || txtQueQuan.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ dữ liệu!");
                return;
            }
            // Kiểm tra mã nhân viên có độ dài chuỗi hợp lệ hay không
            if (txtMaNV.Text.Length > 5)
            {
                MessageBox.Show("Mã nhân viên tối đa 5 ký tự!");
                return;
            }
            // Kiểm tra mã nhân viên có bị trùng không
            if (NhanVien_BUS.TimNhanVienTheoMa(txtMaNV.Text) != null)
            {
                MessageBox.Show("Mã nhân viên đã tồn tại!");
                return;
            }

            NhanVien_DTO nv = new NhanVien_DTO();
            nv.SMaNV = txtMaNV.Text;
            nv.SHoTenNV = txtHoTen.Text;
            nv.SSDT = txtSDT.Text;
            nv.SQueQuan = txtQueQuan.Text;
            if (rdNam.Checked == true)
            {
                nv.SGioiTinh = "Nam";
            }
            else
            {
                nv.SGioiTinh = "Nữ";
            }
            nv.DtNgaySinh = DateTime.Parse(dtpNgaySinh.Text);         

            if (NhanVien_BUS.ThemNhanVien(nv) == false)
            {
                MessageBox.Show("Không thêm được.");
                return;
            }

            HienThiDSNhanVienLenDatagrid();
            MessageBox.Show("Đã thêm nhân viên.");
        }

        private void dgDSNhanVien_Click(object sender, EventArgs e)
        {
            DataGridViewRow r = new DataGridViewRow();
            r = dgDSNhanVien.SelectedRows[0];
            txtMaNV.Text = r.Cells["SMaNV"].Value.ToString();
            txtHoTen.Text = r.Cells["SHoTenNV"].Value.ToString();
            txtSDT.Text = r.Cells["SSDT"].Value.ToString();
            txtQueQuan.Text = r.Cells["SQueQuan"].Value.ToString();
            if (r.Cells["SGioiTinh"].Value.ToString() == "Nam")
            {
                rdNam.Checked = true;
            }
            else
            {
                rdNu.Checked = true;
            }
            dtpNgaySinh.Text = r.Cells["DtNgaySinh"].Value.ToString();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // kiểm tra mã có tồn tại
            if (txtMaNV.Text == "" || NhanVien_BUS.TimNhanVienTheoMa(txtMaNV.Text) == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên bao gồm mã!");
                return;
            }
            NhanVien_DTO nv = new NhanVien_DTO();
            nv.SMaNV = txtMaNV.Text;
            nv.SHoTenNV = txtHoTen.Text;
            nv.SSDT = txtSDT.Text;
            nv.SQueQuan = txtQueQuan.Text;
            if (rdNam.Checked == true)
            {
                nv.SGioiTinh = "Nam";
            }
            else
            {
                nv.SGioiTinh = "Nữ";
            }
            nv.DtNgaySinh = DateTime.Parse(dtpNgaySinh.Text);
            

            if (NhanVien_BUS.XoaNhanVien(nv) == true)
            {
                HienThiDSNhanVienLenDatagrid();
                MessageBox.Show("Đã xóa nhân viên.");
            }
            else
            {
                MessageBox.Show("Không xóa được.");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // kiểm tra mã có tồn tại
            if (txtMaNV.Text == "" || NhanVien_BUS.TimNhanVienTheoMa(txtMaNV.Text) == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên bao gồm mã nhân viên!");
                return;
            }
            NhanVien_DTO nv = new NhanVien_DTO();
            nv.SMaNV = txtMaNV.Text;
            nv.SHoTenNV = txtHoTen.Text;
            nv.SSDT = txtSDT.Text;
            nv.SQueQuan = txtQueQuan.Text;
            if (rdNam.Checked == true)
            {
                nv.SGioiTinh = "Nam";
            }
            else
            {
                nv.SGioiTinh = "Nữ";
            }
            nv.DtNgaySinh = DateTime.Parse(dtpNgaySinh.Text);
            

            if (NhanVien_BUS.SuaNhanVien(nv) == true)
            {
                HienThiDSNhanVienLenDatagrid();
                MessageBox.Show("Đã cập nhật thông tin nhân viên.");
            }
            else
            {
                MessageBox.Show("Không cập nhật được.");
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string ten = txtTimHoTen.Text;
            
            List<NhanVien_DTO> lstnv = NhanVien_BUS.TimNhanVienTheoTen(ten);
            if (lstnv == null)
            {
                MessageBox.Show("Không tìm thấy!");
                return;
            }
            dgDSNhanVien.DataSource = lstnv;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa nội dung ô tìm kiếm
            txtTimHoTen.Text = "";
            // Tải lại danh sách nhân viên
            List<NhanVien_DTO> lstnv = NhanVien_BUS.LayDSNhanVien();
            dgDSNhanVien.DataSource = lstnv;
        }

        private void hóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_HoaDon formHoaDon = new frm_HoaDon();

            // Hiển thị form đăng nhập dưới dạng modal
            formHoaDon.ShowDialog();
        }
    }
}
