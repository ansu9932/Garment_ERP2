using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class balancepaymentlist : Form
    {
        public balancepaymentlist()
        {
            InitializeComponent();
        }

        private void balancepaymentlist_Load(object sender, EventArgs e)
        {
            BALANCEPAYMENTDETAILS(); childinvoicedueamtlist();
            this.WindowState = FormWindowState.Maximized;
        }

        private void BALANCEPAYMENTDETAILSbyfromandto()
        {
            GVDEL.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            string _FROM = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
            string _To = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");

            dt = balacc.BALANCEPAYMENTDETAILSbyfromandto("BALANCEPAYMENTDETAILSbyfromandto", _FROM, _To);
            if (dt.Rows.Count > 0)
            {
                GVDEL.DataSource = dt;
                Common.gridcolor2(GVDEL);


            }
        }
        private void BALANCEPAYMENTDETAILSbytminvoiceno()
        {
            GVDEL.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.BALANCEPAYMENTDETAILSbytminvoiceno("BALANCEPAYMENTDETAILSbytminvoiceno", Convert.ToInt32(txtinvoiceno.Text));
            if (dt.Rows.Count > 0)
            {
                GVDEL.DataSource = dt;
                Common.gridcolor2(GVDEL);


            }
        }
        private void childinvoicedueamtlist()
        {
           bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.BALANCEPAYMENTDETAILS("childinvoicedueamtlist");
            if (dt.Rows.Count > 0)
            {

                dataGridView1.DataSource = dt;
                Common.gridcolor2(dataGridView1);


            }
        }
        private void BALANCEPAYMENTDETAILS()
        {
            GVDEL.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.BALANCEPAYMENTDETAILS("BALANCEPAYMENTDETAILS");
            if (dt.Rows.Count > 0)
            {

                GVDEL.DataSource = dt;
                Common.gridcolor2(GVDEL);


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BALANCEPAYMENTDETAILS();
            txtinvoiceno.Text = "";
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BALANCEPAYMENTDETAILSbytminvoiceno();
                payemntreceiveddetailslist();
            }
        }

        private void payemntreceiveddetailslist()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            
            DataTable dtpaymentdt = new DataTable();
            dtpaymentdt = balacc.GOODSDELEVERTOTM_montherinvoice_SEARCH("getpaymentdetailsbyCHILDINVOICE", txtinvoiceno.Text.Trim());
            gvpaymentrxddetails.DataSource = dtpaymentdt;
            if (dtpaymentdt.Rows.Count > 0)
            {
                
                gvpaymentrxddetails.DataSource = dtpaymentdt;
                Common.gridcolor2(gvpaymentrxddetails);

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void GVDEL_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void GVDEL_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvpaymentrxddetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
        }
    }
}
