namespace QLCHGiayDep
{
    partial class frm_BaoCaoHoaDon
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.hoaDonBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.qLBHDataSet = new QLCHGiayDep.QLBHDataSet();
            this.hoaDonBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.hoaDonTableAdapter = new QLCHGiayDep.QLBHDataSetTableAdapters.HoaDonTableAdapter();
            this.qLBHDataSet1 = new QLCHGiayDep.QLBHDataSet1();
            this.hoaDonBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.hoaDonTableAdapter1 = new QLCHGiayDep.QLBHDataSet1TableAdapters.HoaDonTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.hoaDonBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLBHDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hoaDonBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLBHDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hoaDonBindingSource2)).BeginInit();
            this.SuspendLayout();
            // 
            // hoaDonBindingSource1
            // 
            this.hoaDonBindingSource1.DataMember = "HoaDon";
            this.hoaDonBindingSource1.DataSource = this.qLBHDataSet;
            // 
            // qLBHDataSet
            // 
            this.qLBHDataSet.DataSetName = "QLBHDataSet";
            this.qLBHDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // hoaDonBindingSource
            // 
            this.hoaDonBindingSource.DataMember = "HoaDon";
            this.hoaDonBindingSource.DataSource = this.qLBHDataSet;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "HoaDon";
            reportDataSource1.Value = this.hoaDonBindingSource2;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "QLCHGiayDep.BaoCaoHoaDon.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(692, 450);
            this.reportViewer1.TabIndex = 0;
            // 
            // hoaDonTableAdapter
            // 
            this.hoaDonTableAdapter.ClearBeforeFill = true;
            // 
            // qLBHDataSet1
            // 
            this.qLBHDataSet1.DataSetName = "QLBHDataSet1";
            this.qLBHDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // hoaDonBindingSource2
            // 
            this.hoaDonBindingSource2.DataMember = "HoaDon";
            this.hoaDonBindingSource2.DataSource = this.qLBHDataSet1;
            // 
            // hoaDonTableAdapter1
            // 
            this.hoaDonTableAdapter1.ClearBeforeFill = true;
            // 
            // frm_BaoCaoHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(692, 450);
            this.Controls.Add(this.reportViewer1);
            this.Name = "frm_BaoCaoHoaDon";
            this.Text = "Báo Cáo Hóa Đơn";
            this.Load += new System.EventHandler(this.frm_BaoCaoHoaDon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.hoaDonBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLBHDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hoaDonBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qLBHDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hoaDonBindingSource2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private QLBHDataSet qLBHDataSet;
        private System.Windows.Forms.BindingSource hoaDonBindingSource;
        private QLBHDataSetTableAdapters.HoaDonTableAdapter hoaDonTableAdapter;
        private System.Windows.Forms.BindingSource hoaDonBindingSource1;
        private QLBHDataSet1 qLBHDataSet1;
        private System.Windows.Forms.BindingSource hoaDonBindingSource2;
        private QLBHDataSet1TableAdapters.HoaDonTableAdapter hoaDonTableAdapter1;
    }
}