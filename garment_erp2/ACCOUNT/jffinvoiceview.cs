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
    public partial class jffinvoiceview : Form
    {
        public jffinvoiceview()
        {
            InitializeComponent();
        }

        private void jffinvoiceview_Load(object sender, EventArgs e)
        {
            bind_jffinvoicelist();
        }

        private void bind_jffinvoicelist()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getjffinvoiceview("getjffinvoiceview");

            if (dt.Rows.Count > 0)
            {
                gvjffinvoiceview.DataSource = dt;
                Common.gridcolor2(gvjffinvoiceview);
            }

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            gvjffinvoiceview.Columns.Add(btn1);
            btn1.HeaderText = "Print";
            btn1.Text = "Print";
            btn1.Name = "btnPrint";
            btn1.Width = 90;
            btn1.UseColumnTextForButtonValue = true;

        }

        private void gvjffinvoiceview_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvjffinvoiceview.Columns["btnPrint"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.gETSHOPDETAILSBYINVOICENO("gETSHOPDETAILSBYINVOICENO", Convert.ToInt32((gvjffinvoiceview["INVOICENO", e.RowIndex].Value.ToString())));
                if (dtreport.Rows.Count == 0)
                {
                    dtreport = bal.gETSHOPDETAILSBYINVOICENO("GetShopinvoicedetailsbyinvoiceidbaseonbalancepcs", Convert.ToInt32((gvjffinvoiceview["INVOICENO", e.RowIndex].Value.ToString())));
                
                }
                if (DialogResult.Yes == MessageBox.Show("Do You want to Take Print  - SHOP INVOICE?", "SHOP INVOICE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    //getsummarylistbyinvoicenoFARAHONY
                    if (dtreport.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();

                        r.View_Report_EMTACCOUNT("SupplierIndiaInvoice - Copy", "", dtreport, "P");
                        //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                        r.Show();
                    }
                }

            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            ACCOUNT.JffInvoiceAmendOption a = new JffInvoiceAmendOption();
            this.Close();
            a.Show();
        }
    }
}
