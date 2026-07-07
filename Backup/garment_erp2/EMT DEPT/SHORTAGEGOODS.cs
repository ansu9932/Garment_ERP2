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
    public partial class SHORTAGEGOODS : Form
    {
        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
        public SHORTAGEGOODS()
        {
            InitializeComponent();
        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVSHORTAGE_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void SHORTAGEGOODS_Load(object sender, EventArgs e)
        {
            STOREGECHARGEREPORT();
            bind_summary();
        }
        private void bind_summary()
        {
            balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GETVERIFIEDEMTGOODS("SHORTAGEANDEXCESSREPORT_SUMMARY");
            if (dt.Rows.Count > 0)
            {
                gvsummary.DataSource = dt;
                Common.gridcolor2(gvsummary);

            }
        }

        private void STOREGECHARGEREPORT()
        {
            balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GETVERIFIEDEMTGOODS("SHORTAGEANDEXCESSREPORT");
            if (dt.Rows.Count > 0)
            {
                GVSHORTAGE.DataSource = dt;
                Common.gridcolor2(GVSHORTAGE);

            }
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
        }
    }
}
