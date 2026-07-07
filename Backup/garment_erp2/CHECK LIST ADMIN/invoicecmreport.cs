using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.CHECK_LIST_ADMIN
{
    public partial class invoicecmreport : Form
    {
        public invoicecmreport()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void invoicecmreport_Load(object sender, EventArgs e)
        {
            BIND_INVOICELISTCMCOST(); BIND_INVOICELISTCMCOST_summary();
        }

        private void BIND_INVOICELISTCMCOST_summary()
        {
            //getpendinginvoicechecklist
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.checklist_pomislist("monthlycmvaluecost");
            if (dt.Rows.Count > 0)
            {
                GVSUMMARY.DataSource = dt;
                Common.gridcolor2(GVSUMMARY);
            }
        }
        private void BIND_INVOICELISTCMCOST()
        {
            //getpendinginvoicechecklist
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.checklist_pomislist("getpendinginvoicechecklist");
            if (dt.Rows.Count > 0)
            {
                GVINVOICELIST.DataSource = dt;
                Common.gridcolor2(GVINVOICELIST);
            }
        }

        private void btnmainmenu_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.checklistmenu E = new checklistmenu();
            this.Close(); E.Show();

            this.WindowState = FormWindowState.Maximized;
        }

        private void GVINVOICELIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVSUMMARY_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_getinvoicelist();
            }
        }

        private void bind_getinvoicelist()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getlinecodeverificationlistBYDATE("getpendinginvoicechecklistbysearchinvoiceno", txtinvoiceno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                GVINVOICELIST.DataSource = dt;
                Common.gridcolor2(GVINVOICELIST);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            GVINVOICELIST.DataSource = dt;
            if (chkfrom.Checked == true)
            {
                
                string _FROM = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
                string _To = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");
                dt = balacc.checkpomisreportdatewise("searchgetpendinginvoicechecklistbysearchinvoiceno", _FROM, _To);

                if (dt.Rows.Count > 0)
                {
                    GVINVOICELIST.DataSource = dt;
                    Common.gridcolor2(GVINVOICELIST);
                }
            }
        }
    }
}
