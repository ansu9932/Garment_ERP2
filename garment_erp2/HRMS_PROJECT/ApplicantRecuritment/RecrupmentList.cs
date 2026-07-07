using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.ApplicantRecuritment
{
    public partial class RecrupmentList : Form
    {
        public RecrupmentList()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void RecrupmentList_Load(object sender, EventArgs e)
        {
            getempRecurpmentDetails();
            this.WindowState = FormWindowState.Maximized;
        }
        private void getempRecurpmentDetails()
        {
            gvRecupmentView.Columns.Clear();

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            if (Common.factoryid == 3)
            {
                dt = bal.getApplicatinDetails_InhouseoNLYnOVISAPROCESS("getempRecurpmentDetails_ListONLYNOVISAPROCESS");
                if (dt.Rows.Count > 0)
                {
                    gvRecupmentView.DataSource = dt; Common.gridcolor2(gvRecupmentView);
                }

            }
            else
            {
                dt = bal.getempRecurpmentDetails("getempRecurpmentDetails_List");
                if (dt.Rows.Count > 0)
                {
                    gvRecupmentView.DataSource = dt; Common.gridcolor2(gvRecupmentView);
                }
            }

            DataGridViewButtonColumn btn21 = new DataGridViewButtonColumn();

            gvRecupmentView.Columns.Add(btn21);
            btn21.HeaderText = "Click Me";
            btn21.Text = "Click Me";
            btn21.Name = "btnDetails";
            btn21.Width = 90;
            btn21.UseColumnTextForButtonValue = true;

            //DataGridViewButtonColumn btn = new DataGridViewButtonColumn(); 
            //gvRecupmentView.Columns.Add(btn);
            //btn.HeaderText = "Approved";
            //btn.Text = "Appvd";
            //btn.Name = "btnApproved";
            //btn.Width = 90;
            //btn.UseColumnTextForButtonValue = true;


            //DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            //gvRecupmentView.Columns.Add(btn1);
            //btn1.HeaderText = "Reject";
            //btn1.Text = "Rejct";
            //btn1.Name = "btnReject";
            //btn1.Width = 90;
            //btn1.UseColumnTextForButtonValue = true;

            //DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

            //gvRecupmentView.Columns.Add(btn2);
            //btn2.HeaderText = "Drop";
            //btn2.Text = "Drop";
            //btn2.Name = "btnDrop";
            //btn2.Width = 90;
            //btn2.UseColumnTextForButtonValue = true;



        }



        private void gvRecupmentView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvRecupmentView.Columns["btnDetails"].Index && e.RowIndex >= 0)
            {
                HR_ADMIN.RecuripmentApprovalStage a = new HR_ADMIN.RecuripmentApprovalStage();
                a._ApplicantID = Convert.ToString(gvRecupmentView["id", e.RowIndex].Value.ToString());
                a._RecruipmentType = Convert.ToString(gvRecupmentView["RecupmentType", e.RowIndex].Value.ToString());  
                this.Close();
                a.Show();

            }
            //if (e.ColumnIndex == gvRecupmentView.Columns["btnApproved"].Index && e.RowIndex >= 0)
            //{
            //    if (DialogResult.Yes == MessageBox.Show("Are You Sure , Selected Applicant Procceed - For Visa Application ?", "Recrupment ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            //    {

            //        HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            //        bal.UpdateVisaApplicationStatusforApplicand("UpdateVisaApplicationStatusforApplicand", Convert.ToInt32(gvRecupmentView["id", e.RowIndex].Value.ToString()), Common.Username1, "APPROVED");

            //    }

            //}
            //else if (e.ColumnIndex == gvRecupmentView.Columns["btnReject"].Index && e.RowIndex >= 0)
            //{
            //    if (DialogResult.Yes == MessageBox.Show("Are You Sure , Selected Applicant Procceed - For Visa Application ?", "Recrupment ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            //    {
            //        HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            //        bal.UpdateVisaApplicationStatusforApplicand("UpdateVisaApplicationStatusforApplicand", Convert.ToInt32(gvRecupmentView["id", e.RowIndex].Value.ToString()), Common.Username1, "REJECT");
            //    }

            //}

            //else if (e.ColumnIndex == gvRecupmentView.Columns["btnDrop"].Index && e.RowIndex >= 0)
            //{
            //    if (DialogResult.Yes == MessageBox.Show("Are You Sure , Selected Applicant Procceed - For Visa Application ?", "Recrupment ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            //    {
            //        HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            //        bal.UpdateVisaApplicationStatusforApplicand("UpdateVisaApplicationStatusforApplicand", Convert.ToInt32(gvRecupmentView["id", e.RowIndex].Value.ToString()), Common.Username1, "DROP");
            //    }
            //}
            getempRecurpmentDetails();
        }

        private void gvRecrupmentList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getempRecurpmentDetails("getempRecurpmentDetails_List");
            if (dt.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report_HR("RECRUPMENTLIST", "rpt", dt, "L");
                r.Show();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
