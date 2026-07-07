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
    public partial class EMTRECON : Form
    {
        DataTable dtmain = new DataTable();
        public EMTRECON()
        {
            InitializeComponent();
        }

        private void EMTRECON_Load(object sender, EventArgs e)
        {
            //bind_verificationreport();
            bind_verificationreport_summary();
            this.WindowState = FormWindowState.Maximized;

        }

        private void bind_verificationreportBYDATE()
        {
            gvverification.Columns.Clear();
            bal_add_accountinvoice acc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvverification.DataSource = dt;
            dt = acc.getlinecodeverificationlistBYDATE("getlinecodeverificationlistBYDATE", LBLCLOSINGDT.Text.Trim());

            if (dt.Rows.Count > 0)
            {
                gvverification.DataSource = dt; dtmain = dt;
                Common.gridcolor2(gvverification);

            }
        }
        private void bind_verificationreport_summary()
        {
            GVSUMMARYINVOICEBASE.Columns.Clear();
            bal_add_accountinvoice acc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = acc.checklist_pomislist("getlinecodesummaryverificationlist");
            if (dt.Rows.Count > 0)
            {
                GVSUMMARYINVOICEBASE.DataSource = dt; dtmain = dt;
                Common.gridcolor2(GVSUMMARYINVOICEBASE);
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                GVSUMMARYINVOICEBASE.Columns[1].Width = 40;
                GVSUMMARYINVOICEBASE.Columns[2].Width = 40;

                GVSUMMARYINVOICEBASE.Columns.Add(btn1);
                btn1.HeaderText = "DETAILS/VIEW";
                btn1.Text = "VIEW";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;

            }
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.checklistmenu E = new checklistmenu();
            this.Close(); E.Show();

            this.WindowState = FormWindowState.Maximized;
        }

        private void GVSUMMARYINVOICEBASE_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVSUMMARYINVOICEBASE.Columns["btnsizewiseqty"].Index && e.RowIndex >= 0)
            {

                string _CLOSINGDATE = string.Empty;
                _CLOSINGDATE = (GVSUMMARYINVOICEBASE["DATE", e.RowIndex].Value.ToString());
                LBLCLOSINGDT.Text = _CLOSINGDATE.ToUpper();
                bind_verificationreportBYDATE();

            }
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            LBLCLOSINGDT.Text = "";
            txtlinecode.Text = "";
            gvverification.DataSource = null;
        }

        private void txtlinecode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvverification.Columns.Clear();
                bal_add_accountinvoice acc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvverification.DataSource = dt;
                dt = acc.getlinecodeverificationlistBYLINECODE("getlinecodeverificationlistBYLINECODE", LBLCLOSINGDT.Text.Trim(), txtlinecode.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    gvverification.DataSource = dt;dtmain = dt;
                    Common.gridcolor2(gvverification);

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dtmain.Rows.Count > 0)
            {
                this.Enabled = false;
                rptViewer view = new rptViewer();
                view.View_Report_EMTPRINT("emtstockandeurostockreport", "", dtmain, "L");
                view.Show();
                this.Enabled = true;
            }
        }
    }
}
