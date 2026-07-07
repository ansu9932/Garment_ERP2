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
    public partial class EMTSTOREGECHARG : Form
    {
        DataTable dtmain = new DataTable();
        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
        public EMTSTOREGECHARG()
        {
            InitializeComponent();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();

            this.WindowState = FormWindowState.Maximized;
        }
        private void bind_summary()
        {
            balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.checklist_pomislist("STGCHRGLIST_SUMMARY1");

            if (dt.Rows.Count > 0)
            {
                gvsummary.DataSource = dt;
                Common.gridcolor2(gvsummary);

                gvsummary.Columns[0].Width = 45;
                gvsummary.Columns[2].Width = 35;
                
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvsummary.Columns.Add(btn1);
                btn1.HeaderText = "DETAILS/VIEW";
                btn1.Text = "VIEW";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;

            }
        }

         
        private void EMTSTOREGECHARG_Load(object sender, EventArgs e)
        {
            //STOREGECHARGEREPORT();
            bind_summary();
        }

        private void gvsummary_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVSTOREGEVALUE_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsummary_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvsummary.Columns["btnsizewiseqty"].Index && e.RowIndex >= 0)
            {

                string _CLOSINGDATE = string.Empty;
                _CLOSINGDATE = (gvsummary["CLOSG DT", e.RowIndex].Value.ToString());
                LBLCLOSINGDT.Text = _CLOSINGDATE.ToUpper();
                BIND_STOREGECHARGEBYDATE();

            }
        }

        private void BIND_STOREGECHARGEBYDATE()
        {
            GVSTOREGEVALUE.Columns.Clear();
            bal_add_accountinvoice acc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            GVSTOREGEVALUE.DataSource = dt;
            dt = acc.getlinecodeverificationlistBYDATE("getlinecodeCLOSINGSTOCKlistBYDATE", LBLCLOSINGDT.Text.Trim());

            if (dt.Rows.Count > 0)
            {
                GVSTOREGEVALUE.DataSource = dt; dtmain = dt;
                Common.gridcolor2(GVSTOREGEVALUE);

            }

        }

        private void txtlinecode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GVSTOREGEVALUE.Columns.Clear();
                bal_add_accountinvoice acc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                GVSTOREGEVALUE.DataSource = dt;
                dt = acc.getlinecodeverificationlistBYLINECODE("GETDETAILSCLOSINGSTOCKBYLINECODEWISE", LBLCLOSINGDT.Text.Trim(), txtlinecode.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    GVSTOREGEVALUE.DataSource = dt; dtmain = dt;
                    Common.gridcolor2(GVSTOREGEVALUE);

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dtmain.Rows.Count > 0)
            {
                this.Enabled = false;
                rptViewer view = new rptViewer();
                view.View_Report_EMTPRINT("EMTSTOREGECHARGELIST", "", dtmain, "L");
                view.Show();
                this.Enabled = true;
            }
        }
    }
}
