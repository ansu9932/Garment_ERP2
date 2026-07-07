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
    public partial class EMTINVOICEVIEWLIST : Form
    {
        public EMTINVOICEVIEWLIST()
        {
            InitializeComponent();
        }

        private void EMTINVOICEVIEWLIST_Load(object sender, EventArgs e)
        {
            BAL_MASTERCHART BALM = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = BALM.tmsinvoicelist("tmsinvoicelist");
            if (dt.Rows.Count > 0)
            {
                gvemtinvoicelist.DataSource = dt;
                Common.gridcolor2(gvemtinvoicelist);
            }
        }

        private void TXTSEARCHINVOICENO_TextChanged(object sender, EventArgs e)
        {

            BAL_MASTERCHART BALM = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            if (TXTSEARCHINVOICENO.Text != "")
            {
                dt = BALM.tmsinvoicelistbyinvoiceno("tmsinvoicelistbyinvoiceno", Convert.ToInt32(TXTSEARCHINVOICENO.Text));
                if (dt.Rows.Count > 0)
                {
                    gvemtinvoicelist.DataSource = dt;
                    Common.gridcolor2(gvemtinvoicelist);
                }
            }
        }

        private void BTNPRINT_Click(object sender, EventArgs e)
        {
            tmsinvoiceprint(Convert.ToInt32(TXTSEARCHINVOICENO.Text.Trim()));
        }
        private void tmsinvoiceprint(Int32 _TMSINVOICENO)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print TM INVOICE?", "TOPMAN INVOICE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();
                BAL_MASTERCHART BALM = new BAL_MASTERCHART();
                DataTable dt = new DataTable();
                dtreport = BALM.tmsinvoicelistbyinvoiceno("tmsinvoicelistbyinvoiceno", _TMSINVOICENO);
                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;
                    rptViewer r = new rptViewer();
                    r.View_Report_PONO("emtinvoice", "", dtreport, "p");
                    r.Show();
                }
            }
        }
    }
}
