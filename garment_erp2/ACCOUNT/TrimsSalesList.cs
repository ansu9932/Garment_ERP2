using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ACCOUNT
{
    public partial class TrimsSalesList : Form
    {
        public TrimsSalesList()
        {
            InitializeComponent();
        }

        private void GvSalesTrimsInvoice_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void TrimsSalesList_Load(object sender, EventArgs e)
        {
            GetSalesTrimsInvoiceList();
            this.WindowState = FormWindowState.Maximized;
            _txtettinvoice.Text = ""; _txtettinvoice.Focus();

        }

        private void GetSalesTrimsInvoiceList()
        {
            GvSalesTrimsInvoice.Columns.Clear();
            DataTable dtreport = new DataTable();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();

            GvSalesTrimsInvoice.DataSource = dtreport;
            dtreport = bal.GetSalesTrimsInvoiceList("GetSalesTrimsInvoiceList");
            GvSalesTrimsInvoice.DataSource = dtreport;
            Common.gridcolor2(GvSalesTrimsInvoice);
            GvSalesTrimsInvoice.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            GvSalesTrimsInvoice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            GvSalesTrimsInvoice.Columns.Add(btn);
            btn.HeaderText = "View";
            btn.Text = "Click Me";
            btn.Name = "btnview";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;



        }

        private void GvSalesTrimsInvoice_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GvSalesTrimsInvoice.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                //dtreport = bal.GettrimsdonumberSalesInvoiceBYINVOICENO("GettrimsdonumberSalesInvoiceBYINVOICENO", (GvSalesTrimsInvoice["INVOICENO", e.RowIndex].Value.ToString()));
                dtreport = bal.GettrimsdonumberSalesInvoice("GettrimsdonumberSalesInvoiceBYINVOICENO", Convert.ToInt32((GvSalesTrimsInvoice["INVOICENO", e.RowIndex].Value.ToString())));
                
                if (dtreport.Rows.Count > 0)
                {
                    if (rbtIGG.Checked == true)
                    {

                        dtreport = bal.GetTradingInvoice_VatbyInvoiceno("GetTradingInvoice_VatbyInvoiceno", Convert.ToInt32((GvSalesTrimsInvoice["INVOICENO", e.RowIndex].Value.ToString())));
                        if (dtreport.Rows.Count > 0)
                        {
                            rptViewer r1 = new rptViewer();
                            r1.GetInvoiceListbyLandmarkVAT("IGGSalesRowmaterial_VAT", "", dtreport, "P");

                            r1.Show();
                        }
                    }
                    //else if (rbtOtherBuyer.Checked == true)
                    //{
                    //    rptViewer r = new rptViewer();
                    //    r.View_Report_EMTACCOUNT("TRIMSSALESINVOICE", "", dtreport, "P");
                    //    r.Show();
                    //}
                }
            }
        }
    }
}
