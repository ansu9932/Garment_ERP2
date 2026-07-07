using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
namespace garment_erp2
{
    public partial class RDLCVIEW : Form
    {
        public RDLCVIEW()
        {
            InitializeComponent();
        }

        private void RDLCVIEW_Load(object sender, EventArgs e)
        {
            ShowData();

        }
        public void ShowData()
        {
            //DataTable dt = new DataTable();
            //bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //dt = balacc.accountinvoice_viewbyinvoiceno1("accountinvoice_viewbyinvoiceno", Convert.ToInt32(86));

            //reportViewer1.Reset();
            //ReportDataSource rds = new ReportDataSource("DataSet1", dt);
            //reportViewer1.LocalReport.DataSources.Add(rds);
            //reportViewer1.LocalReport.ReportPath = "Report1.rdlc";
            //reportViewer1.LocalReport.Refresh();


            

        }
    }
}
