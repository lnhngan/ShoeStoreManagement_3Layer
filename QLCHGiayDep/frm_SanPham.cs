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
    public partial class frm_SanPham : Form
    {
        public frm_SanPham()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        private void frm_SanPham_Load(object sender, EventArgs e)
        {
            HienThiDSSanPhamLenDatagrid();
            HienThiThuongHieuLenCombobox();

        }

       
        private void HienThiDSSanPhamLenDatagrid()
        {

            List<SanPham_DTO> lstSanPham = SanPham_BUS.LayDSSanPham();
            dgDSSP.DataSource = lstSanPham;



            dgDSSP.Columns["SMaSP"].HeaderText = "Mã Sản Phẩm";
            dgDSSP.Columns["STenSP"].HeaderText = "Tên Sản Phẩm";
            dgDSSP.Columns["SThuongHieu"].HeaderText = "Thương Hiệu";
            dgDSSP.Columns["FGia"].HeaderText = "Giá(VNĐ)";
            dgDSSP.Columns["ITonKho"].HeaderText = "Tồn Kho";

            dgDSSP.Columns["SMaSP"].Width = 60;
            dgDSSP.Columns["STenSP"].Width = 200;
            dgDSSP.Columns["SThuongHieu"].Width = 150;
            dgDSSP.Columns["FGia"].Width = 130;
            dgDSSP.Columns["ITonKho"].Width = 120;

        }

        private void HienThiThuongHieuLenCombobox()
        {
            List<SanPham_DTO> lstThuongHieu = SanPham_BUS.LayThuongHieu();
            cbbThuongHieu.DataSource = lstThuongHieu;
            cbbThuongHieu.DisplayMember = "SThuongHieu";
            cbbThuongHieu.ValueMember = "SThuongHieu";
        }

      

        private void dgDSSP_Click(object sender, EventArgs e)
        {
            if (dgDSSP.SelectedRows.Count == 0)
            {
                return; // Không làm gì nếu không có hàng nào được chọn
            }
            DataGridViewRow r = new DataGridViewRow();
            r = dgDSSP.SelectedRows[0];
            txtMaSP.Text = r.Cells["SMaSP"].Value.ToString();
            txtTenSP.Text = r.Cells["STenSP"].Value.ToString();
            cbbThuongHieu.SelectedValue = r.Cells["SThuongHieu"].Value;
            numTonKho.Value = Convert.ToInt32(r.Cells["ITonKho"].Value);
            txtGia.Text = Convert.ToSingle(r.Cells["FGia"].Value).ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu có bị bỏ trống 
            if (txtMaSP.Text == "" || txtTenSP.Text == "" || txtGia.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ dữ liệu!");
                return;
            }
            // Kiểm tra mã sản phẩm có độ dài chuỗi hợp lệ hay không
            if (txtMaSP.Text.Length > 5)
            {
                MessageBox.Show("Mã sản phẩm tối đa 5 ký tự!");
                return;
            }
            // Kiểm tra mã sản phẩm có bị trùng không
            if (SanPham_BUS.TimSanPhamTheoMa(txtMaSP.Text) != null)
            {
                MessageBox.Show("Mã sản phẩm đã tồn tại!");
                return;
            }

            // Kiểm tra thương hiệu được chọn
            if (cbbThuongHieu.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn thương hiệu!");
                return;
            }
            SanPham_DTO sp = new SanPham_DTO();
            sp.SMaSP = txtMaSP.Text;
            sp.STenSP = txtTenSP.Text;
            sp.FGia = float.Parse( txtGia.Text.ToString());



            sp.SThuongHieu = cbbThuongHieu.SelectedValue.ToString();
            sp.ITonKho = (int)numTonKho.Value;

            if (SanPham_BUS.ThemSanPham(sp) == false)
            {
                MessageBox.Show("Không thêm được.");
                return;
            }

            HienThiDSSanPhamLenDatagrid();
            MessageBox.Show("Đã thêm sản phẩm.");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // kiểm tra mã có tồn tại
            if (txtMaSP.Text == "" || SanPham_BUS.TimSanPhamTheoMa(txtMaSP.Text) == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩmn!");
                return;
            }
            SanPham_DTO sp = new SanPham_DTO();
            sp.SMaSP = txtMaSP.Text;
            sp.STenSP = txtTenSP.Text;
            sp.FGia = float.Parse(txtGia.Text.ToString());                
            sp.SThuongHieu = cbbThuongHieu.SelectedValue.ToString();
            sp.ITonKho = (int)numTonKho.Value;

            if (SanPham_BUS.XoaSanPham(sp) == true)
            {
                HienThiDSSanPhamLenDatagrid();
                MessageBox.Show("Đã xóa sản phẩm.");
            }
            else
            {
                MessageBox.Show("Không xóa được.");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // kiểm tra mã có tồn tại
            if (txtMaSP.Text == "" || SanPham_BUS.TimSanPhamTheoMa(txtMaSP.Text) == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm");
                return;
            }
            SanPham_DTO sp = new SanPham_DTO();
            sp.SMaSP = txtMaSP.Text;
            sp.STenSP = txtTenSP.Text;
            sp.FGia = float.Parse(txtGia.Text.ToString());
            sp.SThuongHieu = cbbThuongHieu.SelectedValue.ToString();
            sp.ITonKho = (int)numTonKho.Value;


            

            if (SanPham_BUS.SuaSanPham(sp) == true)
            {
                HienThiDSSanPhamLenDatagrid();
                MessageBox.Show("Đã cập nhật thông tin sản phẩm.");
            }
            else
            {
                MessageBox.Show("Không cập nhật được.");
            }
        }

        private void btnXuatHoaDon_Click(object sender, EventArgs e)
        {
            if (dgDSSP.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để xuất hóa đơn!");
                return;
            }

            // Lấy dữ liệu từ dòng được chọn trong DataGridView
            DataGridViewRow r = dgDSSP.SelectedRows[0];
            SanPham_DTO sp = new SanPham_DTO
            {
                SMaSP = r.Cells["SMaSP"].Value?.ToString() ?? "",
                STenSP = r.Cells["STenSP"].Value?.ToString() ?? "",
                SThuongHieu = r.Cells["SThuongHieu"].Value?.ToString() ?? "",
                FGia = r.Cells["FGia"].Value != null ? Convert.ToSingle(r.Cells["FGia"].Value) : 0,
                ITonKho = r.Cells["ITonKho"].Value != null ? Convert.ToInt32(r.Cells["ITonKho"].Value) : 0
            };

            // Lấy số lượng từ control numTonKho
            int soLuongXuat = (int)numTonKho.Value;

            // Kiểm tra số lượng xuất hợp lệ
            if (soLuongXuat <= 0)
            {
                MessageBox.Show("Số lượng xuất phải lớn hơn 0!");
                return;
            }

            if (soLuongXuat > sp.ITonKho)
            {
                MessageBox.Show("Số lượng xuất vượt quá tồn kho hiện tại!");
                return;
            }

            // Tính tổng tiền
            float tongTien = soLuongXuat * sp.FGia;

            // Tạo đối tượng HoaDon_DTO
            HoaDon_DTO hd = new HoaDon_DTO
            {
                SMaSP = sp.SMaSP,
                STenSP = sp.STenSP,
                SThuongHieu = sp.SThuongHieu,
                ISoLuong = soLuongXuat, // Sử dụng số lượng từ numTonKho
                DtNgayXuat = DateTime.Now,
                FTong = tongTien
            };

            // Thêm hóa đơn
            if (!HoaDon_BUS.ThemHoaDon(hd))
            {
                MessageBox.Show("Không xuất được hóa đơn!");
                return;
            }

            // Cập nhật tồn kho: ITonKho = ITonKho - soLuongXuat
            sp.ITonKho -= soLuongXuat;

            // Gọi phương thức sửa để cập nhật tồn kho trong cơ sở dữ liệu
            if (!SanPham_BUS.SuaSanPham(sp))
            {
                MessageBox.Show("Không cập nhật được tồn kho!");
                return;
                
            }

            // Cập nhật lại DataGridView
            HienThiDSSanPhamLenDatagrid();

            MessageBox.Show("Xuất hóa đơn thành công!");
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
            dgDSSP.DataSource = lstsp;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa nội dung ô tìm kiếm
            txtTimSP.Text = "";
            // Tải lại danh sách sản phẩm
            List<SanPham_DTO> lstsp = SanPham_BUS.LayDSSanPham();
            dgDSSP.DataSource = lstsp;
        }

        private void hóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_HoaDon formHoaDon = new frm_HoaDon();

            // Hiển thị form đăng nhập dưới dạng modal
            formHoaDon.ShowDialog();
        }
    }
    
}
