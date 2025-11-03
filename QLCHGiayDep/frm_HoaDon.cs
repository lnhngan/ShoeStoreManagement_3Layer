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
    public partial class frm_HoaDon : Form
    {
        public frm_HoaDon()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void frm_HoaDon_Load(object sender, EventArgs e)
        {
            HienThiDSHoaDonLenDatagrid();
        }

        private void HienThiDSHoaDonLenDatagrid()
        {

            List<HoaDon_DTO> lstHoaDon = HoaDon_BUS.LayDSHoaDon();
            dgDSHD.DataSource = lstHoaDon;



            dgDSHD.Columns["SMaSP"].HeaderText = "Mã Sản Phẩm";
            dgDSHD.Columns["STenSP"].HeaderText = "Tên Sản Phẩm";
            dgDSHD.Columns["SThuongHieu"].HeaderText = "Thương Hiệu";
            dgDSHD.Columns["FTong"].HeaderText = "Tổng Tiền(VNĐ)";
            dgDSHD.Columns["ISoLuong"].HeaderText = "Số Lượng";
            dgDSHD.Columns["DtNgayXuat"].HeaderText = "Ngày Xuất";
            dgDSHD.Columns["FTong"].DefaultCellStyle.Format = "N0";

            dgDSHD.Columns["SMaSP"].Width = 60;
            dgDSHD.Columns["STenSP"].Width = 200;
            dgDSHD.Columns["SThuongHieu"].Width = 120;
            dgDSHD.Columns["FTong"].Width = 100;
            dgDSHD.Columns["ISoLuong"].Width = 70;
            dgDSHD.Columns["DtNgayXuat"].Width = 120;

        }

        private void btnTimNgay_Click(object sender, EventArgs e)
        {
            DateTime ngayXuat = dtpNgayXuat.Value.Date;
            List<HoaDon_DTO> lstHoaDon = HoaDon_BUS.LayDSHoaDonTheoNgay(ngayXuat);

            if (lstHoaDon == null || lstHoaDon.Count == 0)
            {
                MessageBox.Show("Không tìm thấy hóa đơn nào vào ngày: " + ngayXuat.ToString("dd/MM/yyyy"), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgDSHD.DataSource = null;
                return;
            }

            dgDSHD.DataSource = lstHoaDon;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tenSP = txtTimSP.Text.Trim();
            if (string.IsNullOrEmpty(tenSP))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm cần tìm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<HoaDon_DTO> lstHoaDon = HoaDon_BUS.TimHoaDonTheoTenSP(tenSP);

            if (lstHoaDon == null || lstHoaDon.Count == 0)
            {
                MessageBox.Show("Không tìm thấy hóa đơn với tên sản phẩm: " + tenSP, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgDSHD.DataSource = null;
                return;
            }

            dgDSHD.DataSource = lstHoaDon;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa nội dung ô tìm kiếm
            txtTimSP.Text = "";
            // Tải lại danh sách sản phẩm
            List<HoaDon_DTO> lsthd = HoaDon_BUS.LayDSHoaDon();
            dgDSHD.DataSource = lsthd;
        }
    }
}
