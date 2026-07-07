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
    public partial class LINECODEWISEPCSLIST : Form
    {
        public LINECODEWISEPCSLIST()
        {
            InitializeComponent();
        }

        private void btnShowAllLineCode_Click(object sender, EventArgs e)
        {

            TXTLINENUMBER.Text = "";
            TXTPHYQTY.Text = "0";
            TXTONTHEWAYQTY.Text = "0";
            TXTAVAILABELQTY.Text = "0";
            TXTBOOKQTY.Text = "0";

            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable(); DataTable dtSum = new DataTable(); gvemtstocklist.DataSource = dt;
            dt = balacc.GETMOTHERTOCHILDINVOICELIST("LineCodeWiseAvailableQtyList");
            dtSum = balacc.GETMOTHERTOCHILDINVOICELIST("LineCodeWiseAvailableQtyList_SUM");
            if (dt.Rows.Count > 0)
            {
                gvemtstocklist.DataSource = dt;
                Common.gridcolor2(gvemtstocklist);
                gvemtstocklist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvemtstocklist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                if (dtSum.Rows.Count > 0)
                {
                    TXTPHYQTY.Text = dtSum.Rows[0]["PhysicalQty"].ToString();
                    TXTONTHEWAYQTY.Text = dtSum.Rows[0]["OnTheWayQty"].ToString();
                    TXTAVAILABELQTY.Text = dtSum.Rows[0]["Available Qty"].ToString();
                    TXTBOOKQTY.Text = dtSum.Rows[0]["BOOKEDQty"].ToString();

                }

            }
        }

        private void LINECODEWISEPCSLIST_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
        }

        private void gvemtstocklist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void TXTLINENUMBER_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXTPHYQTY.Text = "0";
                TXTONTHEWAYQTY.Text = "0";
                TXTAVAILABELQTY.Text = "0";
                TXTBOOKQTY.Text = "0";

                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable(); DataTable dtSum = new DataTable(); gvemtstocklist.DataSource = dt;
                dt = balacc.Getstyledetailslistbystylename("SearchLineCodeWiseAvailableQtyListByStylename", TXTLINENUMBER.Text.Trim());
                dtSum = balacc.Getstyledetailslistbystylename("SearchLineCodeWiseAvailableQtyList_SUMbyStylename", TXTLINENUMBER.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvemtstocklist.DataSource = dt;
                    Common.gridcolor2(gvemtstocklist);
                    gvemtstocklist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvemtstocklist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    if (dtSum.Rows.Count > 0)
                    {
                        TXTPHYQTY.Text = dtSum.Rows[0]["PhysicalQty"].ToString();
                        TXTONTHEWAYQTY.Text = dtSum.Rows[0]["OnTheWayQty"].ToString();
                        TXTAVAILABELQTY.Text = dtSum.Rows[0]["Available Qty"].ToString();
                        TXTBOOKQTY.Text = dtSum.Rows[0]["BOOKEDQty"].ToString();

                    }

                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("comming soon...!");
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
