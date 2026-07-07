using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PETTYCASH
{
    public partial class PETTYCASHLIST : Form
    {
        public PETTYCASHLIST()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            //BAL_booking bal1 = new BAL_booking();
            //DataTable dtmerge = new DataTable();
            //BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            //bal_pettycash balp = new bal_pettycash();
            //DataTable dt = new DataTable();
            //if (CHKPENDING.Checked == false)
            //{
            //    foreach (DataGridViewRow dr in gvpettycashrequisition.Rows)
            //    {

            //        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
            //        {
            //            dt = balp.generatepettrycashcategorylistbycashiornumber("generatepettrycashcategorylistbycashior_APPROVED_print1", Convert.ToInt32(dr.Cells["requestid"].Value.ToString()));
            //            dtmerge.Merge(dt);
            //        }
            //    }
            //    this.Enabled = false;
            //    rptViewer rpt = new rptViewer();
            //    rpt.View_Report_PETTYCASH("PETTYCASHREPORT", "", dtmerge, "L");
            //    rpt.Show();
            //    this.Enabled = true;
            //}
            //else
            //{
            //    foreach (DataGridViewRow dr in gvpettycashrequisition.Rows)
            //    {

            //        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
            //        {
            //            dt = balp.generatepettrycashcategorylistbycashiornumber("generatepettrycashcategorylistbycashiorBYPENDING_PRINT", Convert.ToInt32(dr.Cells["requestid"].Value.ToString()));
            //            dtmerge.Merge(dt);
            //        }
            //    }
            //    rptViewer rpt = new rptViewer();
            //    rpt.View_Report_PETTYCASH("PETTYCASHREPORT", "", dtmerge, "L");
            //    rpt.Show();
                
            //}

            BAL_booking bal1 = new BAL_booking();
            DataTable dtmerge = new DataTable();
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();

            foreach (DataGridViewRow dr in gvpettycashrequisition.Rows)
            {

                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    //dt = balp.generatepettrycashcategorylistbycashiornumber("generatepettrycashcategorylistbycashiorBYPENDING_PRINT", Convert.ToInt32(dr.Cells["requestid"].Value.ToString()));
                    dt = balp.generatepettrycashcategorylistbycashiornumber("getprintnewformate", Convert.ToInt32(dr.Cells["requestid"].Value.ToString()));
                    dtmerge.Merge(dt);
                }
            }
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["SUPPLIERNAME"].ToString() != "")
                {
                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_PETTYCASH("PETTYCASHREPORT", "", dtmerge, "L");
                    rpt.Show();
                }
                else
                {
                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_PETTYCASH("PETTYCASHREPORT - Copy", "", dtmerge, "L");
                    rpt.Show();
                }

            }
            else
            {
                foreach (DataGridViewRow dr in gvpettycashrequisition.Rows)
                {

                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {
                        dt = balp.generatepettrycashcategorylistbycashiornumber("generatepettrycashcategorylistbycashiorBYPENDING_PRINT", Convert.ToInt32(dr.Cells["requestid"].Value.ToString()));
                        dtmerge.Merge(dt);
                    }
                }
                rptViewer rpt = new rptViewer();
                rpt.View_Report_PETTYCASH("PETTYCASHREPORT - Copy (2)", "", dtmerge, "L");
                rpt.Show();
            }

        }

        private void PETTYCASHLIST_Load(object sender, EventArgs e)
        {
            //BAL_booking bal1 = new BAL_booking();
            //DataTable dtmerge = new DataTable();
            //BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            //bal_pettycash balp = new bal_pettycash();
            //DataTable dt = new DataTable();

            //gvpettycashrequisition.DataSource = dt;
            //dt = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashior_APPROVED_print");

            //gvpettycashrequisition.DataSource = dt;
            //gvpettycashrequisition.Columns["requestid"].Visible = false;
            //Common.gridcolor2(gvpettycashrequisition);
            if (rbtpaid.Checked == true)
            {
                BAL_booking bal1 = new BAL_booking();
                DataTable dtmerge = new DataTable();
                BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
                bal_pettycash balp = new bal_pettycash();
                DataTable dt = new DataTable();

                gvpettycashrequisition.DataSource = dt;
                dt = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashior_APPROVED_print_paid");

                gvpettycashrequisition.DataSource = dt;
                
                Common.gridcolor2(gvpettycashrequisition);

            }
            else if (RBTUNPAID.Checked == true)
            {
                BAL_booking bal1 = new BAL_booking();
                DataTable dtmerge = new DataTable();
                BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
                bal_pettycash balp = new bal_pettycash();
                DataTable dt = new DataTable();

                gvpettycashrequisition.DataSource = dt;
                dt = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashior_APPROVED_print_unpaid");

                gvpettycashrequisition.DataSource = dt;
                
                Common.gridcolor2(gvpettycashrequisition);

            }

            

            
        }

        private void gvpettycashrequisition_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvpettycashrequisition.IsCurrentCellDirty)
            {
                gvpettycashrequisition.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnselectall_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvpettycashrequisition.Rows)
            {
                dr.Cells[0].Value = true;
            }
        }

        private void RBTUNPAID_CheckedChanged(object sender, EventArgs e)
        {
            CHKPENDING.Checked = false; 
            if (rbtpaid.Checked == true)
            {
                BAL_booking bal1 = new BAL_booking();
                DataTable dtmerge = new DataTable();
                BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
                bal_pettycash balp = new bal_pettycash();
                DataTable dt = new DataTable();

                gvpettycashrequisition.DataSource = dt;
                dt = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashior_APPROVED_print_paid");

                gvpettycashrequisition.DataSource = dt;
                gvpettycashrequisition.Columns["requestid"].Visible = false;
                Common.gridcolor2(gvpettycashrequisition);

            }
            else if (RBTUNPAID.Checked == true)
            {
                BAL_booking bal1 = new BAL_booking();
                DataTable dtmerge = new DataTable();
                BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
                bal_pettycash balp = new bal_pettycash();
                DataTable dt = new DataTable();

                gvpettycashrequisition.DataSource = dt;
                dt = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashior_APPROVED_print_unpaid");

                gvpettycashrequisition.DataSource = dt;
                gvpettycashrequisition.Columns["requestid"].Visible = false;
                Common.gridcolor2(gvpettycashrequisition);

            }
            
        }

        private void rbtpaid_CheckedChanged(object sender, EventArgs e)
        {
            CHKPENDING.Checked = false;
            if (rbtpaid.Checked == true)
            {
                BAL_booking bal1 = new BAL_booking();
                DataTable dtmerge = new DataTable();
                BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
                bal_pettycash balp = new bal_pettycash();
                DataTable dt = new DataTable();

                gvpettycashrequisition.DataSource = dt;
                dt = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashior_APPROVED_print_paid");

                gvpettycashrequisition.DataSource = dt;
                gvpettycashrequisition.Columns["requestid"].Visible = false;
                Common.gridcolor2(gvpettycashrequisition);

            }
            else if (RBTUNPAID.Checked == true)
            {
                BAL_booking bal1 = new BAL_booking();
                DataTable dtmerge = new DataTable();
                BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
                bal_pettycash balp = new bal_pettycash();
                DataTable dt = new DataTable();

                gvpettycashrequisition.DataSource = dt;
                dt = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashior_APPROVED_print_unpaid");

                gvpettycashrequisition.DataSource = dt;
                gvpettycashrequisition.Columns["requestid"].Visible = false;
                Common.gridcolor2(gvpettycashrequisition);

            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvpettycashrequisition.Rows)
            {
                dr.Cells[0].Value = false;
            }
        }

        private void rbtpending_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void CHKPENDING_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKPENDING.Checked == true)
            {
                BAL_booking bal1 = new BAL_booking();
                DataTable dtmerge = new DataTable();
                BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
                bal_pettycash balp = new bal_pettycash();
                DataTable dt = new DataTable();

                gvpettycashrequisition.DataSource = dt;
                dt = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashiorBYPENDING");

                gvpettycashrequisition.DataSource = dt;
                Common.gridcolor2(gvpettycashrequisition);
            }
        }

        private void txtsearchrequestid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal1 = new BAL_booking();
                DataTable dtmerge = new DataTable();
                BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
                bal_pettycash balp = new bal_pettycash();
                DataTable dt = new DataTable();

                gvpettycashrequisition.DataSource = dt;
                dt = balp.generatepettrycashcategorylistbycashiornumber("GetPettycashlistbyRequestID",Convert.ToInt32(txtsearchrequestid.Text.Trim()));

                gvpettycashrequisition.DataSource = dt;
                Common.gridcolor2(gvpettycashrequisition);
            }
        }

        
    }
}
