using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLCHGiayDep
{
    public partial class frm_BaoCaoHoaDon : Form
    {
        public frm_BaoCaoHoaDon()
        {
            InitializeComponent();
        }

        private void frm_BaoCaoHoaDon_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'qLBHDataSet1.HoaDon' table. You can move, or remove it, as needed.
            this.hoaDonTableAdapter1.Fill(this.qLBHDataSet1.HoaDon);
            // TODO: This line of code loads data into the 'qLBHDataSet.HoaDon' table. You can move, or remove it, as needed.
 

            this.reportViewer1.RefreshReport();
        }
    }
}
