using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class OutStandingReport : Form
    {
        public OutStandingReport()
        {
            InitializeComponent();
        }

        private void OutStandingReport_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            ListOfOutstandingInvoice();
        }
        public void ListOfOutstandingInvoice()
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.ListOfOutstandingInvoice("ListOfInvoiceBaseOnPartywiseReport1");
            if (dt.Rows.Count > 0)
            {
                gvInvoiceList.DataSource = dt;
                Common.gridcolor2(gvInvoiceList);
                gvInvoiceList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvInvoiceList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvInvoiceList.Columns.Add(btn);
                btn.HeaderText = "ClickMe";
                btn.Text = "Click Me";
                btn.Name = "btnReport";
                btn.Width = 220;
                btn.UseColumnTextForButtonValue = true;

            }

        }

        private void gvInvoiceList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvInvoiceList.Columns["btnReport"].Index && e.RowIndex >= 0)
            {


                string _Brandname = string.Empty;
                _Brandname = Convert.ToString(gvInvoiceList["BRANDNAME", e.RowIndex].Value.ToString());
                string _year = string.Empty;
                _year = Convert.ToString(gvInvoiceList["year", e.RowIndex].Value.ToString());

                Int32 _cid = 0;
                _cid = Convert.ToInt32(gvInvoiceList["CUSTOMERID", e.RowIndex].Value.ToString());

                ADMIN.OutStandingReportInvoiceList r = new ADMIN.OutStandingReportInvoiceList();
                r._Brandname = _Brandname.ToUpper();
                r._Year = _year.ToUpper();
                r._CustomerId = _cid;
                this.Close();
                r.Show();
                
            }
        }
    }
}
