using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.JOB_WORK
{
    public partial class JOBWORKSTOCKLIST : Form
    {
        public JOBWORKSTOCKLIST()
        {
            InitializeComponent();
        }

        private void JOBWORKSTOCKLIST_Load(object sender, EventArgs e)
        {
            bind_jobworklist();
            bind_itemname();
            bind_size();
            bind_merchname();
        }

        private void bind_itemname()
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            dt = balfb.GETITEMNAME_JOBORDER("GETITEMNAME_JOBORDER");
            if (dt.Rows.Count > 0)
            {
                txtitemname.DataSource = dt;
                txtitemname.DisplayMember = "itemname";
                txtitemname.ValueMember = "itemname";

            }
        }
        private void bind_size()
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            dt = balfb.GETITEMNAME_JOBORDER("GETSIZE_JOBORDER");
            if (dt.Rows.Count > 0)
            {
                txtsize.DataSource = dt;
                txtsize.DisplayMember = "size";
                txtsize.ValueMember = "size";

            }

        }
        private void bind_merchname()
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            dt = balfb.GETITEMNAME_JOBORDER("GETMERCH_JOBORDER");
            if (dt.Rows.Count > 0)
            {
                ddlusername.DataSource = dt;
                ddlusername.DisplayMember = "username";
                ddlusername.ValueMember = "username";

            }

        }

        private void bind_jobworklist()
        {
            gvjobworkstocklist.Columns.Clear();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getposummarylist_search("jobworkstocklist");
            if (dt.Rows.Count > 0)
            {
                gvjobworkstocklist.DataSource = dt;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvjobworkstocklist.Columns.Add(btn1);
                btn1.HeaderText = "DETAILS/VIEW";
                btn1.Text = "VIEW";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;

                Common.gridcolor1(gvjobworkstocklist);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //get print priview
            //print TRIMS PURCHASE ORDER List


            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to Print this record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    System.Data.DataTable dtreport = new System.Data.DataTable();
                    BAL_booking bal = new BAL_booking();
                    dtreport = bal.UPDATESEQPOID("getjobworkprintbygrvno", Convert.ToInt32(txtgrvno.Text));
                    if (dtreport.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report("GRVjobworkprint", "", dtreport, "L");
                        r.Show();
                    }
                    else
                    {
                        MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }

                }

            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            gvjobworkstocklist.Columns.Clear();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getposummarylist_search("jobworkstocklist");
            if (dt.Rows.Count > 0)
            {

                if (chkitemname.Checked == true)
                {
                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "itemname= '" + txtitemname.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();
                }
                if (chksize.Checked == true)
                {
                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "size= '" + txtsize.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();
                }
                if (chklpono.Checked == true)
                {
                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "jobid= '" + txtjobid.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();
                }
                if (chkusername.Checked == true)
                {
                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "purchasename= '" + ddlusername.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();
                }

                if (cmdetfno.Text != "")
                {
                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "etfno= '" + cmdetfno.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();
                }
                gvjobworkstocklist.DataSource = dt;
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvjobworkstocklist.Columns.Add(btn1);
                btn1.HeaderText = "DETAILS/VIEW";
                btn1.Text = "VIEW";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;

                Common.gridcolor2(gvjobworkstocklist);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {

        }

        private void cmdetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void txtgrvno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void ddlusername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtjobid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void txtsize_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void txtitemname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void gvjobworkstocklist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvjobworkstocklist.Columns["btnsizewiseqty"].Index && e.RowIndex >= 0)
            {

                Int32 _grvitemid = 0;
                _grvitemid = Convert.ToInt32(gvjobworkstocklist["jobstockid", e.RowIndex].Value.ToString());
                LBLGRVITEMID.Text = (_grvitemid.ToString());
                LBLITEMDESCRIPTION.Text = "ITEMNAME : " + (gvjobworkstocklist["ITEMNAME", e.RowIndex].Value.ToString()) + " || CUT TYPE : " + (gvjobworkstocklist["CUTTYPE", e.RowIndex].Value.ToString()) + "||  SIZE : " + (gvjobworkstocklist["SIZE", e.RowIndex].Value.ToString());
                //lblydspercoil.Text = (gvjobworkd["ydspercoils", e.RowIndex].Value.ToString());
                PNLVIEW.Visible = true;
                GETDETAILSBYSTOCKID(_grvitemid);
            }
        }
        public void GETDETAILSBYSTOCKID(Int32 _GRVITEMID)
        {
            bal_add_accountinvoice BALACC = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = null;
            dt = BALACC.checklist_pomislist11("GETJOBWORKISSUEDBYJOBSTOCKID", _GRVITEMID);
            GVINWORDLIST.DataSource = dt;
            Common.gridcolor2(GVINWORDLIST);


            DataTable dt1 = new DataTable();
            dt1 = null;
            dt1 = BALACC.checklist_pomislist11("GETJOBWORKISSUEDBYJOBSTOCKID1", _GRVITEMID);
            GVOUTWORDLIST.DataSource = dt1;
            Common.gridcolor2(GVOUTWORDLIST);

        }

        private void PNLVIEW_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            PNLVIEW.Visible = false;
            GVINWORDLIST.DataSource = null;
            GVOUTWORDLIST.DataSource = null;
        }
    }
}
