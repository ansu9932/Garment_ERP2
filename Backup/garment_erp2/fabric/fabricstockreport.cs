using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabric
{
    public partial class fabricstockreport : Form
    {
        DataTable dtmerg = new DataTable();
        public string _etfno = string.Empty;
        public fabricstockreport()
        {
            InitializeComponent();
        }

        private void txtsearchetfno_TextChanged(object sender, EventArgs e)
        {



        }

        private void txtsearchetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                DataTable dtcolr = new DataTable();
                gvavailablestockreport.Columns.Clear();
                if (_etfno != "") { txtsearchetfno.Text = _etfno.ToUpper(); }
                dtcolr = bal.getcolorbyetfno("getcolorbyetfnoonstock", txtsearchetfno.Text.Trim());
                for (int j = 0; j < dtcolr.Rows.Count; j++)
                {
                    dt = bal.SUMMARYREPORT("availabelqty11111", txtsearchetfno.Text.Trim(), dtcolr.Rows[j]["color"].ToString());
                    if (dt.Rows.Count > 0)
                    {
                        dtmerg.Merge(dt);


                    }
                }
                gvavailablestockreport.DataSource = dtmerg;
                Common.gridcolor2(gvavailablestockreport);


                foreach (DataGridViewColumn row in gvavailablestockreport.Columns)
                {
                    row.Width = 35;
                }


                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                gvavailablestockreport.Columns.Add(btn);
                btn.HeaderText = "Histry Report";
                btn.Text = "Report";
                btn.Name = "btnhisreport";
                btn.Width = 50;
                btn.UseColumnTextForButtonValue = true;

                foreach (DataGridViewRow row in gvavailablestockreport.Rows)
                {
                    row.Height = 45;
                }
            }
        }

        private void fabricstockreport_Load(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dtcolr = new DataTable();
            gvavailablestockreport.Columns.Clear();
            if (_etfno != "")
            {
                dtcolr = bal.getcolorbyetfno("getcolorbyetfnoonstock", txtsearchetfno.Text.Trim());
                for (int j = 0; j < dtcolr.Rows.Count; j++)
                {
                    dt = bal.SUMMARYREPORT("availabelqty11111", txtsearchetfno.Text.Trim(), dtcolr.Rows[j]["color"].ToString());
                    if (dt.Rows.Count > 0)
                    {
                        dtmerg.Merge(dt);


                    }
                }
                gvavailablestockreport.DataSource = dtmerg;
                Common.gridcolor2(gvavailablestockreport);

                
             

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                gvavailablestockreport.Columns.Add(btn);
                btn.HeaderText = "Histry Report";
                btn.Text = "Report";
                btn.Name = "btnhisreport";
                btn.Width = 60;
                btn.UseColumnTextForButtonValue = true;

                foreach (DataGridViewRow row in gvavailablestockreport.Rows)
                {
                    row.Height = 60;
                }

                foreach (DataGridViewColumn row in gvavailablestockreport.Columns)
                {
                    row.Width = 250;
                }

            }
        }

        private void gvavailablestockreport_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == gvavailablestockreport.Columns["btnhisreport"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                string _COLORNAME = string.Empty;
                _COLORNAME = Convert.ToString(gvavailablestockreport["COLOR", e.RowIndex].Value.ToString());
                fabric.STOCKVALUE sv = new STOCKVALUE();
                sv._ETFNO = txtsearchetfno.Text.Trim().ToUpper();
                sv._color = _COLORNAME.Trim().ToUpper();
                this.Close();
                sv.Show();

                //FABRICHISTRYREPORT(txtsearchetfno.Text.Trim(), _COLORNAME.Trim());
            }
        }

        private void gvavailablestockreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
