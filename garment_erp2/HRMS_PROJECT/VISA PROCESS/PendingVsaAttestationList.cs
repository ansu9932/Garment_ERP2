using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.VISA_PROCESS
{
    public partial class PendingVsaAttestationList : Form
    {
        public PendingVsaAttestationList()
        {
            InitializeComponent();
        }

        private void PendingVsaAttestationList_Load(object sender, EventArgs e)
        {
            getempRecurpmentDetails();
            bind_MainCategory(); bind_Designationbycid();
            this.WindowState = FormWindowState.Maximized;
        }
        private void bind_MainCategory()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCategroyWiseDesignation("GetCategroyWiseDesignation");
            if (dt.Rows.Count > 0)
            {
                ddldept.DataSource = dt;
                ddldept.DisplayMember = "Categoryname";
                ddldept.ValueMember = "cid";

            }
        }
        private void GetDesignationwiseOperationlistbyid()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCategroyWiseDesignation("GetDesignationwiseOperationlist");
            if (dt.Rows.Count > 0)
            {
                ddloperation.DataSource = dt;
                ddloperation.DisplayMember = "Operation Name";
                ddloperation.ValueMember = "opid";
            }
        }
        private void bind_Designationbycid()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetDesignationListbycid("GetDesignationListbycid", Convert.ToInt32(ddldept.SelectedValue.ToString()));
            if (dt.Rows.Count > 0)
            {
                ddldesignation.DataSource = dt;
                ddldesignation.DisplayMember = "DesignationName";
                ddldesignation.ValueMember = "desid";

            }
        }
        private void getempRecurpmentDetails()
        {
            gvRecupmentView.Columns.Clear();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getempRecurpmentDetails("PENDINGVSAATTESTATIONAPPROVAL");
            if (dt.Rows.Count > 0)
            {
                gvRecupmentView.DataSource = dt; Common.gridcolor2(gvRecupmentView);
            }

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvRecupmentView.Columns.Add(btn);
            btn.HeaderText = "Click Me";
            btn.Text = "Click Me";
            btn.Name = "btnClickMe";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;


            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            gvRecupmentView.Columns.Add(btn1);
            btn1.HeaderText = "Change";
            btn1.Text = "Click Me";
            btn1.Name = "btnClickMe1";
            btn1.Width = 90;
            btn1.UseColumnTextForButtonValue = true;

        }

        private void gvRecupmentView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _txtConfirmedSalary.Text = "0";
            if (e.ColumnIndex == gvRecupmentView.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {
                txtempid.Text = gvRecupmentView["id", e.RowIndex].Value.ToString();
                pnlvsaAttHistry.Visible = true;
                tabControl1.Visible = false;

            }
            else if (e.ColumnIndex == gvRecupmentView.Columns["btnClickMe1"].Index && e.RowIndex >= 0)
            {
                txtempid.Text = gvRecupmentView["id", e.RowIndex].Value.ToString();
                lblid1.Text = gvRecupmentView["id", e.RowIndex].Value.ToString();
                pnlvsaAttHistry.Visible = false;
                tabControl1.Visible = true;
                bind_MainCategory(); bind_Designationbycid();
                GetSalaryPackageAmountbyApplicantID(Convert.ToInt32(lblid1.Text.Trim()));
                GetDesignationbyApplicantID(Convert.ToInt32(lblid1.Text.Trim()));
            }


        }
        private void GetDesignationbyApplicantID(Int32 _id)
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            gvCatg.Columns.Clear();
            DataTable dt = new DataTable(); gvCatg.DataSource = dt;
            dt = balmaster.GetApplicantCtglistbyID("GetApplicantCtglistbyID", Convert.ToInt32(_id));
            if (dt.Rows.Count > 0)
            {
                gvCatg.DataSource = dt;
                Common.gridcolor2(gvCatg);
                gvCatg.Columns["cid"].Visible = false;
                gvCatg.Columns["opid"].Visible = false;
                gvCatg.Columns["desid"].Visible = false;
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvCatg.Columns.Add(btn);
                btn.HeaderText = "Edit";
                btn.Text = "Edit";
                btn.Name = "btnClickMeEdit";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;
            }
        }

        private void GetSalaryPackageAmountbyApplicantID(Int32 _id)
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            gvSalaryProfile.Columns.Clear();
            DataTable dt = new DataTable(); gvSalaryProfile.DataSource = dt;

            dt = balmaster.GetSalaryPackagebyApplicantID("GetSalaryPackagebyApplicantID", Convert.ToInt32(_id));
            if (dt.Rows.Count > 0)
            {
                gvSalaryProfile.DataSource = dt;
                Common.gridcolor2(gvSalaryProfile);


                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvSalaryProfile.Columns.Add(btn);
                btn.HeaderText = "Edit";
                btn.Text = "Edit";
                btn.Name = "btnClickMeEdit";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;
            }
        }

        private void insert_histryVsaAttestation()
        {
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            obj.EmpId = Convert.ToInt32(txtempid.Text.Trim());
            obj.TempEmpid = Convert.ToInt32(txtempid.Text.Trim());

            obj.Datetime = DateTime.Now;
            obj.Regid = Common.UserID;
            obj.IsActive = true;
            if (txtRequiredMoreDays.Text.Trim() == "") { txtRequiredMoreDays.Text = "0"; }
            obj.RequiredDays = Convert.ToInt32(txtRequiredMoreDays.Text.Trim());
            obj.Comment = txtComment.Text.Trim();
            if (rbtExtension.Checked == true)
            {
                obj.ApplicantStatus = "AWAITING RESPONSE";

                bal.Insert_VsaAttestationHistry("Insert_VsaAttestationHistry", obj);
                bal.UpdateVisaApplicationStatusforApplicand("UpdateVisaApplicationAttestationStatus", Convert.ToInt32(txtempid.Text.Trim()), Common.Username1, obj.ApplicantStatus);

            }

            if (rbtApproved.Checked == true)
            {
                obj.ApplicantStatus = "OK To Stamping";
                bal.Insert_VsaAttestationHistry("Insert_VsaAttestationHistry", obj);
                bal.UpdateVisaApplicationStatusforApplicand("UpdateVisaApplicationAttestationStatus", Convert.ToInt32(txtempid.Text.Trim()), Common.Username1, obj.ApplicantStatus);

            }


            if (rbtReject.Checked == true)
            {
                obj.ApplicantStatus = "REJECT";
                bal.Insert_VsaAttestationHistry("Insert_VsaAttestationHistry", obj);
                bal.UpdateVisaApplicationStatusforApplicand("UpdateVisaApplicationAttestationStatus", Convert.ToInt32(txtempid.Text.Trim()), Common.Username1, obj.ApplicantStatus);
            }
            getempRecurpmentDetails();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            insert_histryVsaAttestation();
            pnlvsaAttHistry.Visible = false;
        }

        private void rbtExtension_CheckedChanged(object sender, EventArgs e)
        {

            if (rbtExtension.Checked == true)
            {
                lblrequiredDays.Enabled = true; txtRequiredMoreDays.Enabled = true;
                txtRequiredMoreDays.Focus(); txtRequiredMoreDays.Text = "0";
                txtRequiredMoreDays.SelectAll();
            }
            else if (rbtExtension.Checked == false)
            {
                lblrequiredDays.Enabled = false; txtRequiredMoreDays.Enabled = false;
            }
        }

        private void rbtApproved_CheckedChanged(object sender, EventArgs e)
        {
            lblrequiredDays.Enabled = false; txtRequiredMoreDays.Enabled = false;
        }

        private void rbtReject_CheckedChanged(object sender, EventArgs e)
        {
            lblrequiredDays.Enabled = false; txtRequiredMoreDays.Enabled = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtComment.Text = "";
            txtRequiredMoreDays.Text = "0";
            rbtApproved.Checked = false;
            rbtExtension.Checked = false;
            rbtReject.Checked = false;
            pnlvsaAttHistry.Visible.Equals(false);
        }

        private void pnlvsaAttHistry_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvCatg_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvSalaryProfile_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvCatg_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvCatg.Columns["btnClickMeEdit"].Index && e.RowIndex >= 0)
            {
                lblid.Text = gvCatg["id", e.RowIndex].Value.ToString();
                bind_MainCategory();
                ddldept.SelectedValue = gvCatg["cid", e.RowIndex].Value.ToString();
                bind_Designationbycid();
                ddldesignation.SelectedValue = gvCatg["desid", e.RowIndex].Value.ToString();
                GetDesignationwiseOperationlistbyid();
                ddloperation.SelectedValue = gvCatg["opid", e.RowIndex].Value.ToString();

            }

        }

        private void ddldept_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddldept.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                bind_Designationbycid();
            }
        }

        private void ddldesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetDesignationwiseOperationlistbyid();
        }

        private void gvSalaryProfile_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvSalaryProfile.Columns["btnClickMeEdit"].Index && e.RowIndex >= 0)
            {
                lblid1.Text = gvSalaryProfile["id", e.RowIndex].Value.ToString();
                lblSalaryType.Text = gvSalaryProfile["SALARY TYPE", e.RowIndex].Value.ToString();
                lblSalaryPackID.Text = gvSalaryProfile["SalaryPackgID", e.RowIndex].Value.ToString();
                _txtConfirmedSalary.Text = gvSalaryProfile["Value", e.RowIndex].Value.ToString();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Designation Profile Updation.,
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            balmaster.UPDATEDESIGNATION("UPDATEDESIGNATION", Convert.ToInt32(lblid.Text),Convert.ToInt32(ddldesignation.SelectedValue.ToString()), Convert.ToInt32(ddloperation.SelectedValue.ToString()));
            GetDesignationbyApplicantID(Convert.ToInt32(lblid1.Text.Trim()));
            MessageBox.Show("Categories Updated Successfully..!");

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //salary Profile Updation.,

            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            balmaster.UpdateSalaryProfile("UpdateSalaryProfile", Convert.ToInt32(lblid1.Text), Convert.ToInt32(lblSalaryPackID.Text.Trim()),Convert.ToDecimal(_txtConfirmedSalary.Text.Trim()));
            GetSalaryPackageAmountbyApplicantID(Convert.ToInt32(lblid1.Text.Trim()));
            MessageBox.Show("SalaryConfirmed Updated Successfully..!");
            _txtConfirmedSalary.Text = "0";



        }

        private void button4_Click(object sender, EventArgs e)
        {
            tabControl1.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            tabControl1.Visible = false;
        }
    }
}
