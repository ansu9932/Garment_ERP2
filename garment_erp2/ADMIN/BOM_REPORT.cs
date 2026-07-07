using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class BOM_REPORT : Form
    {
        DataTable dtmain = new DataTable();

        public BOM_REPORT()
        {
            InitializeComponent();
        }

        private void BOM_REPORT_Load(object sender, EventArgs e)
        {
            bind_brandname();
            bind_searson();
            bind_merch();
            bind_postatus();
            bind_grid();
            this.WindowState = FormWindowState.Maximized;

        }

        private void bind_grid()
        {
            gvpomasterchart.Columns.Clear();
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();

            gvpomasterchart.DataSource = dt;

            dt = bal.getbookinglist("getbookinglist");

            if (dt.Rows.Count > 0)
            {
                gvpomasterchart.DataSource = dt;
                Common.gridcolor2(gvpomasterchart);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvpomasterchart.Columns.Add(btn);
                btn.HeaderText = "BOM LIST";
                btn.Text = "Click Me";
                btn.Name = "btncolorwiseqty";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

            }
        }

        private void bind_postatus()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.BIND_POSTATUS("BIND_POSTATUS");
            if (dt.Rows.Count > 0)
            {
                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chkpostatuslist.Items.Add(dt.Rows[k]["STATUS"].ToString().ToUpper());
                }
            }
        }

        private void bind_merch()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();



            dt = bal.GETBRANDNAME_PRODUCTION("getallMERCH");

            if (dt.Rows.Count > 0)
            {
                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chkmerchlist.Items.Add(dt.Rows[k]["MERCHANTNAME"].ToString().ToUpper());

                }

            }
        }

        private void bind_searson()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();

            dt = bal.GETBRANDNAME_PRODUCTION("getallSEASON");

            if (dt.Rows.Count > 0)
            {
                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chkmasterseason.Items.Add(dt.Rows[k]["SEASON"].ToString().ToUpper());

                    
                }
            }
        }

        private void bind_brandname()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();


            dt = bal.GETBRANDNAME_PRODUCTION("getallbrandname");

            if (dt.Rows.Count > 0)
            {
               
                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chkbrandlist.Items.Add(dt.Rows[k]["brandname"].ToString().ToUpper());

                }
            }
            
        }

        private void gvpomasterchart_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvpomasterchart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvpomasterchart.Columns["btncolorwiseqty"].Index && e.RowIndex >= 0)
            {
                //gvitemlist["BOOKNO", e.RowIndex].Value.ToString()
                sample.newbomlist B = new garment_erp2.sample.newbomlist();
                B._bookno = Convert.ToInt32(gvpomasterchart["BOOKNO",e.RowIndex].Value.ToString());
                B.Show();
            }
        }

        private void btnmasterSearch_Click(object sender, EventArgs e)
        {

        }        
    }
        
}
