using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.HR_ADMIN
{
    public partial class RecuripmentApprovalStage : Form
    {
        public string _ApplicantID = string.Empty;
        public string _RecruipmentType = string.Empty;
        public RecuripmentApprovalStage()
        {
            InitializeComponent();
        }

        private void GvApplicantExpDetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvSalaryPackage_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnApproval_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Are You Sure , Selected Applicant Procceed - For Visa Application ?", "Recrupment ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
                if (Common.factoryid == 3)
                {
                    bal.UpdateVisaApplicationStatusfoUpdateVisaApplicationStatusforApplicandOnlyNoVisaProcessrApplicand("UpdateVisaApplicationStatusforApplicandOnlyNoVisaProcess", Convert.ToInt32(txtApplicantID.Text.Trim()), Common.Username1, "TO BE ARRIVAL");
                }
                else
                {
                    bal.UpdateVisaApplicationStatusforApplicand("UpdateVisaApplicationStatusforApplicand", Convert.ToInt32(txtApplicantID.Text.Trim()), Common.Username1, "TO BE ARRIVED");

                }
                ApplicantRecuritment.RecrupmentList r = new ApplicantRecuritment.RecrupmentList();
                r.Show();
                this.Close();
            }

        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Are You Sure , Selected Applicant Procceed - For Visa Application ?", "Recrupment ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
                bal.UpdateVisaApplicationStatusforApplicand("UpdateVisaApplicationStatusforApplicand", Convert.ToInt32(txtApplicantID.Text.Trim()), Common.Username1, "REJECT");
                ApplicantRecuritment.RecrupmentList r = new ApplicantRecuritment.RecrupmentList();
                r.Show();
                this.Close();
            }

        }

        private void btnDrop_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Are You Sure , Selected Applicant Procceed - For Visa Application ?", "Recrupment ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
                bal.UpdateVisaApplicationStatusforApplicand("UpdateVisaApplicationStatusforApplicand", Convert.ToInt32(txtApplicantID.Text.Trim()), Common.Username1, "DROP");
                ApplicantRecuritment.RecrupmentList r = new ApplicantRecuritment.RecrupmentList();
                r.Show();
                this.Close();
            }
        }

        private void RecuripmentApprovalStage_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            txtApplicantID.Text = _ApplicantID.ToString();
            lblRecrupmentType.Text = _RecruipmentType.ToUpper();

            DataTable dt = new DataTable();

            dt = bal.getApplicatinDetails_InhousebyApplicantID("getApplicatinDetails_InhousebyApplicantID1", Convert.ToInt32(txtApplicantID.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                txtApplicantID.Text = _ApplicantID.ToString();
                txtApplicantCtg.Text = dt.Rows[0]["Categoryname"].ToString();
                txtApplicantName.Text = dt.Rows[0]["EmpName"].ToString();
                txtApplicantPosition.Text = dt.Rows[0]["DesignationName"].ToString();
                txtApplicantTermsAndCondition.Text = dt.Rows[0]["ApplicantTermsAndCondition"].ToString();
                txtCountryName.Text = dt.Rows[0]["countryname"].ToString();
                txtCurrentStatus.Text = dt.Rows[0]["currentstatus"].ToString();
                txtGender.Text = dt.Rows[0]["gender"].ToString();
                txtPassportNumber.Text = dt.Rows[0]["PassportNumber"].ToString();
                txtVisaApplicantPosition.Text = dt.Rows[0]["DesignationName"].ToString();
                txtVisaAppliedFactoryname.Text = dt.Rows[0]["VISA APPLIED FACTORY"].ToString();
                lblImmigrationRequired.Text = dt.Rows[0]["IsImmigrationRequired"].ToString();

            }
            GetSalaryPackageAmountbyApplicantID();
            GetApplicantExperiencebyApplicantID();
        }
        private void GetSalaryPackageAmountbyApplicantID()
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable(); gvSalaryPackage.DataSource = dt;
            if (Common.factoryid == 3)
            {
                dt = balmaster.GetSalaryPackagebyApplicantID("GetSalaryPackagebyApplicantIDOnlyNoVisaProcess", Convert.ToInt32(txtApplicantID.Text.Trim()));
            }
            else
            {
                dt = balmaster.GetSalaryPackagebyApplicantID("GetSalaryPackagebyApplicantID", Convert.ToInt32(txtApplicantID.Text.Trim()));
            }
            if (dt.Rows.Count > 0)
            {
                gvSalaryPackage.DataSource = dt;
                Common.gridcolor2(gvSalaryPackage);
            }
        }
        private void GetApplicantExperiencebyApplicantID()
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable(); GvApplicantExpDetails.DataSource = dt;
            dt = balmaster.GetSalaryPackagebyApplicantID("GetApplicantExperiencebyApplicantID", Convert.ToInt32(txtApplicantID.Text.Trim()));

            if (dt.Rows.Count > 0)
            {
                GvApplicantExpDetails.DataSource = dt;
                Common.gridcolor2(GvApplicantExpDetails);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ApplicantRecuritment.RecrupmentList R = new ApplicantRecuritment.RecrupmentList();
            this.Close();
            R.Show();
        }
    }
}
