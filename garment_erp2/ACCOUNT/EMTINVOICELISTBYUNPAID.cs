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
    public partial class EMTINVOICELISTBYUNPAID : Form
    {
        public EMTINVOICELISTBYUNPAID()
        {
            InitializeComponent();
        }

        private void EMTINVOICELISTBYUNPAID_Load(object sender, EventArgs e)
        {
            bind_emtinvoice_unpaid();
        }
        private void bind_emtinvoice_unpaid()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.GETPRODUCTNAMENAMELIST("getemtinvoicebyunpaid");
            if (dt.Rows.Count > 0)
            {
                ddlpendingpaymentlist.DataSource = dt;
                ddlpendingpaymentlist.DisplayMember = "emtinvoiceno";
                ddlpendingpaymentlist.ValueMember = "emtinvoiceno";

                BIND_EMTINVOICEDETAILS();
            }
            else
            {
                MessageBox.Show("NO PENDING INVOICE DETAILS FOUND!");
                this.Close();
            }
        }

        private void ddlpendingpaymentlist_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlpendingpaymentlist.Text != "")
            {
                BIND_EMTINVOICEDETAILS();
            }
        }

        private void BIND_EMTINVOICEDETAILS()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.getemtDETAILinvoicebyunpaid("getemtDETAILinvoicebyunpaid", ddlpendingpaymentlist.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvemtstoregeqty.DataSource = dt;
                Common.gridcolor2(gvemtstoregeqty);
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            ACCOUNT.emtpaymentdetails PAY = new emtpaymentdetails();
            PAY._emtinvoiceno = ddlpendingpaymentlist.Text.Trim();
            PAY.Show();
            this.Close();
        }
    }
}
