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
    public partial class GOODSVERIFICATIONBYEMT : Form
    {
        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
        DataTable dtmain = new DataTable();

        public GOODSVERIFICATIONBYEMT()
        {
            InitializeComponent();
        }

        private void GOODSVERIFICATIONBYEMT_Load(object sender, EventArgs e)
        {
            bind_goodsverficationbyemt();
            bind_summary();
            this.WindowState = FormWindowState.Maximized;
        }

        private void bind_summary()
        {
            balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GETVERIFIEDEMTGOODS("GETVERIFIEDEMTGOODS_SUMMARY");
            if (dt.Rows.Count > 0)
            {
                gvsummary.DataSource = dt;
                Common.gridcolor2(gvsummary);

            }
        }

        private void bind_goodsverficationbyemt()
        {
            balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GETVERIFIEDEMTGOODS("GETVERIFIEDEMTGOODS");
            if (dt.Rows.Count > 0)
            {
                gvverfiedbyemt.DataSource = dt;
                dtmain = dt;
                Common.gridcolor2(gvverfiedbyemt);
                gvverfiedbyemt.Columns["EMTID"].Visible = false;
            }
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
        }

        private void gvverfiedbyemt_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.GETVERIFIEDEMTGOODSBYINVOICENO("GETVERIFIEDEMTGOODSBYINVOICENO", txtinvoiceno.Text.Trim());
                DataTable dtSUMM = new DataTable();
                dtSUMM = balacc.GETVERIFIEDEMTGOODSBYINVOICENO("GETVERIFIEDEMTGOODSBYINVOICENO_SUMMARY", txtinvoiceno.Text.Trim());
                
                if (dt.Rows.Count > 0)
                {
                    gvverfiedbyemt.DataSource = dt;
                    dtmain = dt; 
                    Common.gridcolor2(gvverfiedbyemt);
                    gvverfiedbyemt.Columns["EMTID"].Visible = false;

                    //GVEMTVERIFIEDSUMMARY
                    GVEMTVERIFIEDSUMMARY.DataSource = dtSUMM;
                    Common.gridcolor2(GVEMTVERIFIEDSUMMARY);
                }
            }
        }

        private void txtlinecode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.GETVERIFIEDEMTGOODSBYINVOICENO("GETVERIFIEDEMTGOODSBYSTYENAME", txtlinecode.Text.Trim());

                DataTable dtSUMM = new DataTable();
                dtSUMM = balacc.GETVERIFIEDEMTGOODSBYINVOICENO("GETVERIFIEDEMTGOODSBYLINECODE_SUMMARY", txtlinecode.Text.Trim());
                
                
                if (dt.Rows.Count > 0)
                {
                    gvverfiedbyemt.DataSource = dt;
                    dtmain = dt; Common.gridcolor2(gvverfiedbyemt);
                    gvverfiedbyemt.Columns["EMTID"].Visible = false;

                    GVEMTVERIFIEDSUMMARY.DataSource = dtSUMM;
                    Common.gridcolor2(GVEMTVERIFIEDSUMMARY);
                }
            }
        }

        private void gvverfiedbyemt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtsumm = new DataTable();
            gvverfiedbyemt.DataSource = dt;
            string _FROM = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
            string _To = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");
            dt = balacc.emtonthewaylistBYfromandto("GETVERIFIEDEMTGOODSBYFROMANDTO", _FROM, _To);
            gvverfiedbyemt.DataSource = dt;
            dtmain = dt;
            DataTable dtsummarychart = new DataTable();
            dtsummarychart = balacc.emtonthewaylistBYfromandto("GETVERIFIEDEMTGOODSBYFROMANDTO_SUMMARY", _FROM, _To);
            GVEMTVERIFIEDSUMMARY.DataSource = dtsummarychart;

            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print ?", "BAL STOCK REPORT ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();
                BAL_MASTERCHART BALM = new BAL_MASTERCHART();
                DataTable dt = new DataTable();
                //dtreport = BALM.tmsinvoicelistbyinvoiceno("tmsinvoicelistbyinvoiceno", _TMSINVOICENO);
                dtreport = dtmain;

                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;
                    rptViewer r = new rptViewer();
                    r.View_Report_EMTPRINT("emtstockverification", "", dtreport, "L");
                    r.Show();
                }
            }
        }
    }
}
