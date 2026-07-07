using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DataGridViewAutoFilter;

namespace garment_erp2.sample
{
    public partial class FABRICREPORTLIST : Form
    {
        DataTable print = new DataTable();
        public FABRICREPORTLIST()
        {
            InitializeComponent();
        }

        private void bind_onthewaysearchoption()
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt1 = bal.IU_bomlist1("ONTHEWAYSUPPLIERLIST");
            if (dt1.Rows.Count > 0)
            {
                ddlonthewaysupplierlist.DataSource = dt1;
                ddlonthewaysupplierlist.DisplayMember = "suppliername";
                ddlonthewaysupplierlist.ValueMember = "suppliername";

            }

        }

        private void bind_LPONOANDCOLOR()
        {
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt1 = new DataTable();
            dt1 = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getsubcategorynamebyid22("COLOR_undermill");
            dt1 = bal.Getsubcategorynamebyid22("lpo_undermill");

            if (dt.Rows.Count > 0)
            {
                ddlcolor.DataSource = dt;
                ddlcolor.DisplayMember = "COLOR";
                ddlcolor.ValueMember = "COLOR";

                ddllpono.DataSource = dt1;
                ddllpono.DisplayMember = "LPONO";
                ddllpono.ValueMember = "LPONO";
          
            }

        }
        private void bind_onthewayfabric()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("onthewayfabriclist");
            if (dt.Rows.Count > 0)
            {
                gvonthewayfabricreport.DataSource = dt;
                gvonthewayfabricreport.Columns["lpoitemid"].Visible = false;
                //SetBorderAndGridlineStyles();
                Common.gridcolor(gvonthewayfabricreport);
                gvonthewayfabricreport.Columns[0].Width = 250;
                foreach (DataGridViewRow row in gvonthewayfabricreport.Rows)
                {
                    row.Height = 65;

                }
            }
        }

        private void SetBorderAndGridlineStyles()
        {

            gvonthewayfabricreport.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvonthewayfabricreport.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvonthewayfabricreport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvonthewayfabricreport.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvonthewayfabricreport.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvonthewayfabricreport.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvonthewayfabricreport.RowsDefaultCellStyle.SelectionForeColor = Color.Black;



            this.gvonthewayfabricreport.GridColor = Color.Black;
            this.gvonthewayfabricreport.BorderStyle = BorderStyle.FixedSingle;
            this.gvonthewayfabricreport.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvonthewayfabricreport.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvonthewayfabricreport.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }
        private void FABRICREPORTLIST_Load(object sender, EventArgs e)
        {
            control_disable();
            bind_onthewayfabric();
            bind_onthewaysearchoption();
            bind_LPONOANDCOLOR();
        }

        private void control_disable()
        {
            dateTimePicker1.Enabled = false;
            dateTimePicker2.Enabled = false;
            ddlonthewaysupplierlist.Enabled = false;
            txtetfnoontheway.Enabled = false;
            ddllpono.Enabled = false;
            ddlcolor.Enabled = false;
            ddlpriceoption1.Enabled = false;

        }

        private void gvonthewayfabricreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void BTNLPONO_Click(object sender, EventArgs e)
        {
            //btnview report

            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("onthewayfabriclist");
            if (dt.Rows.Count > 0)
            {
                if (chkdate.Checked == true)
                {
                    string from1 = Convert.ToDateTime(dateTimePicker1.Text).ToString("MM/dd/yyyy");
                    string to = Convert.ToDateTime(dateTimePicker2.Text).ToString("MM/dd/yyyy");

                    dt = bal.IU_bomlist_onthewayfabric1("OntheWayFabricListByDateWise", from1, to);

                }
                if (chksuppliername.Checked == true)
                {
                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "suppliername= '" + ddlonthewaysupplierlist.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();
                }
                if (chketfno.Checked == true)
                {
                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "etfno= '" + txtetfnoontheway.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();

                }
                if (chkmerch.Checked == true)
                {
                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "color= '" + ddlcolor.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();

                }
                if (checkBox1.Checked == true)
                {
                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "lpono= '" + ddllpono.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();

                }
                if (checkBox2.Checked == true)
                {
                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "priceoption= '" + ddlpriceoption1.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();

                }

                gvonthewayfabricreport.DataSource = dt;
                gvonthewayfabricreport.Columns["lpoitemid"].Visible = false;
                Common.gridcolor1(gvonthewayfabricreport);
                gvonthewayfabricreport.Columns[0].Width = 250;

                foreach (DataGridViewRow row in gvonthewayfabricreport.Rows)
                {
                    row.Height = 65;

                }
                print = dt;
            }
            //SetBorderAndGridlineStyles();

        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dateTimePicker1.Enabled = true; dateTimePicker2.Enabled = true; dateTimePicker1.Focus();
            }
            else if (chkdate.Checked == false)
            {
                dateTimePicker1.Enabled = false; dateTimePicker2.Enabled = false;
            }
        }

        private void chksuppliername_CheckedChanged(object sender, EventArgs e)
        {
            if (chksuppliername.Checked == true)
            {
                ddlonthewaysupplierlist.Enabled = true; ddlonthewaysupplierlist.Enabled = true; ddlonthewaysupplierlist.Focus();
            }
            else if (chksuppliername.Checked == false)
            {
                ddlonthewaysupplierlist.Enabled = false; ddlonthewaysupplierlist.Enabled = false;
            }
        }

        private void chketfno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketfno.Checked == true)
            {
                txtetfnoontheway.Enabled = true; txtetfnoontheway.Enabled = true; txtetfnoontheway.Focus();
            }
            else if (chketfno.Checked == false)
            {
                txtetfnoontheway.Enabled = false; txtetfnoontheway.Enabled = false;
            }
        }

        private void chkmerch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmerch.Checked == true)
            {

                ddlcolor.Enabled = true; ddlcolor.Focus();
            }
            else if (chkmerch.Checked == false)
            {
                ddlcolor.Enabled = false; ddlcolor.Enabled = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            control_disable();
            bind_onthewayfabric();
            bind_onthewaysearchoption();
        }

        private void gvonthewayfabricreport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == System.Windows.Forms.Keys.F5)
            {
                forcastfabriclist();
            }
            
        }

        private void forcastfabriclist()
        {
            //forcastfabricbookinglist

            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("forcastfabricbookinglist");
            //dt = bal.SUMMARYREPORT_commonstock("1forcastfabricbookinglist", 0);
            if (dt.Rows.Count > 0)
            {
                gvonthewayfabricreport.DataSource = dt;
            }
        }

        private void txtetfnoontheway_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BTNLPONO.PerformClick();
            }
        }

        private void gvonthewayfabricreport_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

        }
        private void showAllLabel_Click(object sender, EventArgs e)
        {
            DataGridViewAutoFilterColumnHeaderCell.RemoveFilter(gvonthewayfabricreport);

        }

        private void gvonthewayfabricreport_BindingContextChanged(object sender, EventArgs e)
        {
            if (gvonthewayfabricreport.DataSource == null) return;

            foreach (DataGridViewColumn col in gvonthewayfabricreport.Columns)
            {
                col.HeaderCell = new
                    DataGridViewAutoFilterColumnHeaderCell(col.HeaderCell);
            }
            gvonthewayfabricreport.AutoResizeColumns();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            for (int j = 0; j < gvonthewayfabricreport.SelectedRows.Count; j++)
            {
                var update = (from x in context.fabricpurchaseitemorderlists
                              where x.lpoitemid == Convert.ToInt32(gvonthewayfabricreport.SelectedRows[j].Cells["lpoitemid"].Value.ToString())
                              select x).ToList();
                if (update.Count() > 0)
                {
                    foreach (App_Code.fabricpurchaseitemorderlist su in update)
                    {
                        su.fabstatus = "IN HOUSE";
                        su.etfno = update[0].etfno;
                        su.color = update[0].color;
                        context.SubmitChanges();
                    }
                }
            }
            bind_onthewayfabric();
            bind_onthewaysearchoption();
            bind_LPONOANDCOLOR();
            MessageBox.Show("DATA UPDATED SUCCESSFULLY..!");
            
        }

        private void gvonthewayfabricreport_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                ddllpono.Enabled = true; ddllpono.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                ddllpono.Enabled = false; ddllpono.Enabled = false;
            }
        }

        private void ddlcolor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BTNLPONO.PerformClick();
            }
        }

        private void ddllpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BTNLPONO.PerformClick();
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                ddlpriceoption1.Enabled = true; ddlpriceoption1.Focus();
            }
            else if (checkBox2.Checked == false)
            {
                ddlpriceoption1.Enabled = false; ddlpriceoption1.Enabled = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (print.Rows.Count > 0)
            {
               
                    rptViewer r = new rptViewer();
                    r.View_Report("fabriconthewayreport", "", print, "L");
                    r.Show();

            }
            else
            {
                MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }
    }
}
