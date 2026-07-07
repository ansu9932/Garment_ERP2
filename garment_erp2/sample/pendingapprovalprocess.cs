using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class pendingapprovalprocess : Form
    {
        public pendingapprovalprocess()
        {
            InitializeComponent();
        }

        private void pendingapprovalprocess_Load(object sender, EventArgs e)
        {
            bind_brandname();
            bind_merch();
            bind_searson();
            bind_approvalname();
            control_disable();
            this.WindowState = FormWindowState.Maximized;
        }

        private void control_disable()
        {
            dtpfrom.Enabled = false;
            dtpto.Enabled = false;
            cmbtype.Enabled = false;

        }

        private void bind_approvalname()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();



            dt = bal.bind_brandnameandseasonandusername("getapprovalname");

            if (dt.Rows.Count > 0)
            {
                cmbtype.DataSource = dt;
                cmbtype.DisplayMember = "name";
                cmbtype.ValueMember = "processid";
            }

        }



        private void bind_merch()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();



            dt = bal.bind_brandnameandseasonandusername("bind_username_pendingApproval");

            if (dt.Rows.Count > 0)
            {
                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chkusername.Items.Add(dt.Rows[k]["username"].ToString().ToUpper());

                }

            }
        }

        private void bind_searson()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();

            dt = bal.bind_brandnameandseasonandusername("bind_season_pendingApproval");

            if (dt.Rows.Count > 0)
            {
                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chkseason.Items.Add(dt.Rows[k]["SEASON"].ToString().ToUpper());


                }
            }
        }

        private void bind_brandname()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();


            dt = bal.bind_brandnameandseasonandusername("bind_brandname_pendingApproval");

            if (dt.Rows.Count > 0)
            {

                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chkbrandname.Items.Add(dt.Rows[k]["brandname"].ToString().ToUpper());

                }
            }

        }

        private void chktype_CheckedChanged(object sender, EventArgs e)
        {
            if (chktype.Checked == true)
            {
                cmbtype.Enabled = true; cmbtype.Focus();
            }
            else if (chktype.Checked == false)
            { cmbtype.Enabled = false; }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            gvpomasterchart.Columns.Clear();

            DataTable newdt3 = new DataTable();
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();

            if (chktype.Checked == true)
            {
                dt = bal.pendingapprovalgetbookinglistbyprocessid("pendingapprovalgetbookinglistbyprocessid", Convert.ToInt32(cmbtype.SelectedValue.ToString()));
            }
            else
            {
                dt = bal.pendingapprovalgetbookinglistbyprocessid("pendingapprovalgetbookinglistbyprocessid1", Convert.ToInt32(cmbtype.SelectedValue.ToString()));
            }

            DataTable newdt31 = new DataTable();

            newdt3 = dt;

            DataTable newdt31_ = new DataTable();
            DataTable newdt31_S = new DataTable();
            DataTable newdt31_S1 = new DataTable();
            DataTable newdt311 = new DataTable();
            newdt31_ = dt;


            List<string> lsstatus1 = new List<string>();
            List<string> lsbrandname = new List<string>();

            foreach (var item in chkbrandname.CheckedItems)
            {
                lsbrandname.Add(item.ToString());

            }
            if (lsbrandname.Count() > 0)
            {
                for (int x = 0; x < lsbrandname.Count(); x++)
                {
                    DataView dv1111 = new DataView();
                    dv1111 = newdt31_.DefaultView;
                    dv1111.RowFilter = "brandname= '" + lsbrandname[x].ToString().ToUpper() + "'";
                    dt = dv1111.ToTable();
                    newdt311.Merge(dt);


                }
                dt = newdt311;
            }

            DataTable newdt31_season = new DataTable();
            DataTable newdt31_S_season = new DataTable();
            DataTable newdt31_S1_season = new DataTable();
            DataTable newdt311_ss = new DataTable();
            newdt31_S_season = dt;

            //newdt31_S = dtsummary_master;

            List<string> lsseasonlist = new List<string>();

            foreach (var item in chkseason.CheckedItems)
            {
                lsseasonlist.Add(item.ToString());

            }
            if (lsseasonlist.Count() > 0)
            {
                for (int x = 0; x < lsseasonlist.Count(); x++)
                {
                    DataView dv11111 = new DataView();
                    dv11111 = newdt31_S_season.DefaultView;
                    dv11111.RowFilter = "season= '" + lsseasonlist[x].ToString().ToUpper() + "'";
                    dt = dv11111.ToTable();
                    newdt311_ss.Merge(dt);


                }
                dt = newdt311_ss;
            }
            gvpomasterchart.DataSource = dt;
            Common.gridcolor2(gvpomasterchart);
            gvpomasterchart.Columns["styleorderitemid"].Visible = false;
            gvpomasterchart.Columns["id"].Visible = false;
            gvpomasterchart.Columns["processid"].Visible = false;

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            gvpomasterchart.Columns.Add(btn1);
            btn1.HeaderText = "Approval Process";
            btn1.Text = "Click Me";
            btn1.Name = "btnapprovalprocess";
            btn1.Width = 90;
            btn1.UseColumnTextForButtonValue = true;

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvpomasterchart.Columns.Add(btn);
            btn.HeaderText = "BOM LIST";
            btn.Text = "Click Me";
            btn.Name = "btncolorwiseqty";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;

            gvpomasterchart.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }

        private void gvpomasterchart_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvpomasterchart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //btnapprovalprocess
            if (e.ColumnIndex == gvpomasterchart.Columns["btnapprovalprocess"].Index && e.RowIndex >= 0)
            {
                //gvitemlist["BOOKNO", e.RowIndex].Value.ToString()
                Int32 _styleorderitemid = Convert.ToInt32(gvpomasterchart["styleorderitemid", e.RowIndex].Value.ToString());
                string _color = (gvpomasterchart["color", e.RowIndex].Value.ToString());
                pnlapprovalform.Visible = true;

                lblid.Text = (gvpomasterchart["id", e.RowIndex].Value.ToString());
                txtapprovaltype.Text = (gvpomasterchart["name", e.RowIndex].Value.ToString());
                //chkapproval.Text = "Are You Sure Selected " + txtapprovaltype.Text + " Confirmed  For " + _color.ToUpper() +  "...???";
                txtstylename.Text = (gvpomasterchart["buyerstyleno", e.RowIndex].Value.ToString());
                txtstyleorderid.Text = Convert.ToString((gvpomasterchart["bookno", e.RowIndex].Value.ToString()));
                txtseason_cp.Text = Convert.ToString((gvpomasterchart["season", e.RowIndex].Value.ToString()));
                txtexfcyname.Text = Convert.ToString((gvpomasterchart["Ex-FcyDate", e.RowIndex].Value.ToString()));
                txtbrandname.Text = Convert.ToString((gvpomasterchart["brandname", e.RowIndex].Value.ToString()));
                txtprepareby_cp.Text = Convert.ToString((gvpomasterchart["username", e.RowIndex].Value.ToString()));
                TXTCOLOR.Text = Convert.ToString((gvpomasterchart["COLOR", e.RowIndex].Value.ToString()));
                LBLCONFIRMATION.Text = "";
                LBLCONFIRMATION.Visible = false;

                BIND_GRID();

            }
            if (e.ColumnIndex == gvpomasterchart.Columns["btncolorwiseqty"].Index && e.RowIndex >= 0)
            {
                //gvitemlist["BOOKNO", e.RowIndex].Value.ToString()
                sample.newbomlist B = new garment_erp2.sample.newbomlist();
                B._bookno = Convert.ToInt32(gvpomasterchart["BOOKNO", e.RowIndex].Value.ToString());
                B.Show();
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            pnlapprovalform.Visible = false;
        }

        private void rbtyes_CheckedChanged(object sender, EventArgs e)
        {
            PNLCUTTOFDATE.Visible = false;
            LBLCONFIRMATION.Visible = false;
            LBLCONFIRMATION.Text = "";
            if (rbtyes.Checked == true)
            {
                PNLCUTTOFDATE.Visible = false;
                LBLCONFIRMATION.Visible = true;
                LBLCONFIRMATION.Text = "Are You Sure Selected " + txtapprovaltype.Text + " Confirmed  For " + TXTCOLOR.Text.ToUpper() + "...???";
                btnaddcp.Text = "APPROVED.. ";
            }
        }

        private void rbtno_CheckedChanged(object sender, EventArgs e)
        {
            LBLCONFIRMATION.Visible = false; PNLCUTTOFDATE.Visible = false;
            LBLCONFIRMATION.Text = "";
            if (rbtno.Checked == true)
            {
                LBLCONFIRMATION.Visible = false;
                PNLCUTTOFDATE.Visible = true; PNLCUTTOFDATE.Focus();
                btnaddcp.Text = "&Submit.. ";
            }

        }

        private void btnaddcp_Click(object sender, EventArgs e)
        {
            //inser approval process histry
            //Insert_ApprovalProcessHistry
            //UPDATEAPPROVALPROCESS

            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();

            try
            {
                string _status = string.Empty;
                if (rbtno.Checked == true)
                {
                    _status = "PENDING";
                    bal.Insert_ApprovalProcessHistry("Insert_ApprovalProcessHistry", Convert.ToInt32(lblid.Text.Trim()), txtcomment1.Text.Trim().ToUpper(), Convert.ToDateTime(dtpcuttofdate.Text.Trim()), Common.Username1);
                    bal.UPDATEAPPROVALPROCESS("UPDATEAPPROVALPROCESS", Convert.ToInt32(lblid.Text.Trim()), txtcomment1.Text.Trim().ToUpper(), Convert.ToDateTime(dtpcuttofdate.Text.Trim()), _status);
                    BIND_GRID();
                    MessageBox.Show("DATA UPDATE SUCCESSFULLY..");
                    txtcomment1.Text = "";
                }

                if (rbtyes.Checked == true)
                {
                    _status = "APPROVED";
                    bal.Insert_ApprovalProcessHistry("Insert_ApprovalProcessHistry", Convert.ToInt32(lblid.Text.Trim()), txtcomment1.Text.Trim().ToUpper(), Convert.ToDateTime(dtpcuttofdate.Text.Trim()), Common.Username1);
                    bal.UPDATEAPPROVALPROCESS("UPDATEAPPROVALPROCESS", Convert.ToInt32(lblid.Text.Trim()), txtcomment1.Text.Trim().ToUpper(), Convert.ToDateTime(DateTime.Now), _status);
                    BIND_GRID();
                    MessageBox.Show("DATA UPDATE SUCCESSFULLY..");
                    txtcomment1.Text = "";
                }

            }
            catch (Exception exp)
            { MessageBox.Show(exp.Message); }
        }

        private void BIND_GRID()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            GVCPVIEW.DataSource = dt;
            dt = bal.BIND_HISTRYaPPROVALpROCESSBYID("BIND_HISTRYaPPROVALpROCESSBYID", Convert.ToInt32(lblid.Text.Trim()));
            GVCPVIEW.DataSource = dt;
            Common.gridcolor2(GVCPVIEW);

        }

    }
}
