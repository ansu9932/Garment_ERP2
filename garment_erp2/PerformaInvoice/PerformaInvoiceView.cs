using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PerformaInvoice
{
    public partial class PerformaInvoiceView : Form
    {
        public PerformaInvoiceView()
        {
            InitializeComponent();
        }

        private void PerformaInvoiceView_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            GvPerformaInvoiceList.Columns.Clear();

            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetPerformaInvoiceList("GetPerformaInvoiceList");
            if (dt.Rows.Count > 0)
            {
                GvPerformaInvoiceList.DataSource = dt;
                Common.gridcolor2(GvPerformaInvoiceList);
                GvPerformaInvoiceList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GvPerformaInvoiceList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

                GvPerformaInvoiceList.Columns.Add(btn11);
                btn11.HeaderText = "PRINT";
                btn11.Text = "PRINT";
                btn11.Name = "btnprint";
                btn11.Width = 90;
                btn11.UseColumnTextForButtonValue = true;
            }
        }

        private void GvPerformaInvoiceList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GvPerformaInvoiceList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GvPerformaInvoiceList.Columns["btnprint"].Index && e.RowIndex >= 0)
            {
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.GetPerformaInvoicebyID("GetPerformaInvoicebyID", Convert.ToInt32(GvPerformaInvoiceList["PerformaInvoiceNo", e.RowIndex].Value.ToString()));

                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;
                    rptViewer r1 = new rptViewer();
                    r1.View_Report_PONO_ACCOUNT("PerformaInvoiceFormate", "", dtreport, "P");
                    r1.Show();
                }
            }
        }
    }
}
