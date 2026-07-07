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
    public partial class INANDOUTVIEW : Form
    {
        DataTable dtmain = new DataTable();
        public INANDOUTVIEW()
        {
            InitializeComponent();
        }

        private void INANDOUTVIEW_Load(object sender, EventArgs e)
        {
            INOUTCHARGEREPORT_VIEW();
        }
        private void INOUTCHARGEREPORT_VIEW()
        {
            GVINOUT.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GETVERIFIEDEMTGOODS("inandoutview");
            if (dt.Rows.Count > 0)
            {
                GVINOUT.DataSource = dt;
                Common.gridcolor2(GVINOUT);
                GVINOUT.Columns[0].Visible = false;
                GVINOUT.Columns[1].Visible = false;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                GVINOUT.Columns.Add(btn1);
                btn1.HeaderText = "DETAILS/VIEW";
                btn1.Text = "VIEW";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;

            }
        }

        private void GVINOUT_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVINOUT.Columns["btnsizewiseqty"].Index && e.RowIndex >= 0)
            {


                string _wkname = string.Empty;
                _wkname = (GVINOUT["WKFROMTODATE", e.RowIndex].Value.ToString());
                pnlview.Visible = true;
                lblwname.Text = _wkname.Trim().ToUpper();

                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.SEARCHINANDOUTREPORT_wkwise("SEARCHINANDOUTREPORT_wkwise", _wkname.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvview.DataSource = dt; dtmain = dt;
                    Common.gridcolor2(gvview);

                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlview.Visible = false;
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
            this.WindowState = FormWindowState.Maximized;
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.SEARCHINANDOUTREPORT_wkwise("SEARCHINANDOUTREPORT_wkwise", lblwname.Text.Trim());
            //inandoutcharges.rpt
            if (dt.Rows.Count > 0)
            {
                this.Enabled = false;
                rptViewer view = new rptViewer();
                view.View_Report_PONO("inandoutcharges", "", dt, "L");
                view.Show();
                this.Enabled = true;
            }
        }
    }
}
