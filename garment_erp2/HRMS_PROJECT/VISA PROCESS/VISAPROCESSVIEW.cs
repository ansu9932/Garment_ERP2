using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.VISA_PROCESS
{
    public partial class VISAPROCESSVIEW : Form
    {
        public VISAPROCESSVIEW()
        {
            InitializeComponent();
        }

        private void VISAPROCESSVIEW_Load(object sender, EventArgs e)
        {
            Bind_ApplicantStatus();
        }

        private void Bind_ApplicantStatus()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            gvEmpList.DataSource = dt;
            dt = bal.Bind_ApplicantStatus("Bind_ApplicantStatus");
            if (dt.Rows.Count > 0)
            {
                cmbVisaStatus.DataSource = dt;
                cmbVisaStatus.DisplayMember = "APPLICANTSTATUS";
                cmbVisaStatus.ValueMember = "APPLICANTSTATUS";
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            gvEmpList.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            gvEmpList.DataSource = dt;
            dt = bal.GetVisaApplicationDetailsbyApplicationStatus("GetVisaApplicationDetailsbyApplicationStatus", cmbVisaStatus.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvEmpList.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnClickMe";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

               
                gvEmpList.Columns.Add(btn1);
                btn1.HeaderText = "Details";
                btn1.Text = "Details";
                btn1.Name = "btnDetails";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PNLCHARGES.Visible = false;
            lblid.Visible = false;
        }

        private void gvEmpList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            pnlbasicdetails.Visible = false;
            txtfamilyname.Text = "";
            txtfullname.Text = "";
            txtfathername.Text = "";
            txtmothername.Text = "";
            txtreligion.Text = "";
            txtplaceofbirth.Text = "";
            txtfname.Text = "";
            txtlastname.Text = "";

            txtmiddlename.Text = "";
            ddlmartialstatus.Text = "";
            txtcountryofbirth.Text = "";
            txtpassportplaceofissue.Text = "";

            txtpassportdateofissue.Text = "";
            txtmobileno.Text = "";
            txtemailid.Text = "";
            txthomecountrytel.Text = "";
            txtvisasalary.Text = "";
            pbemp.Image = null;
            if (e.ColumnIndex == gvEmpList.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {
                lblid.Text = gvEmpList["id", e.RowIndex].Value.ToString();
                lblid.Visible = true;
                PNLCHARGES.Visible = true;

                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                GVCharges.DataSource = dt;
                dt = bal.GetVisaApplicationDetailsbyApplicationStatusAndEmpid("GetVisaApplicationDetailsbyApplicationStatusAndEmpidOnlyCharges", cmbVisaStatus.Text.Trim(), Convert.ToInt32(lblid.Text.Trim()));
                
                if (dt.Rows.Count > 0)
                {
                    GVCharges.DataSource = dt; Common.gridcolor2(GVCharges);
                }


            }
            if (e.ColumnIndex == gvEmpList.Columns["btndetails"].Index && e.RowIndex >= 0)
            {
                lblid.Text = "0";
                PNLCHARGES.Visible = false;
                
                Int32 _ApplicantID = Convert.ToInt32(gvEmpList["id", e.RowIndex].Value.ToString());
                getemployeebasicdetails(_ApplicantID);
                pnlbasicdetails.Visible = true;

                MemoryStream stream = new MemoryStream();
                stream = Common.GetEmployeeImage1(Convert.ToInt32(_ApplicantID));
                if (Convert.ToInt64(stream.Length.ToString()) > 0)
                {
                    pbemp.Image = Image.FromStream(stream);
                }
                


            }
        }
        private void getemployeebasicdetails(Int32 _ApplicantID)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getApplicatinDetails_InhousebyApplicantID("GetEmployeeBasicDetailsbyEmpId", Convert.ToInt32(_ApplicantID));
            if (dt.Rows.Count > 0)
            {
                txtfamilyname.Text = dt.Rows[0]["familyname"].ToString();
                txtfullname.Text = dt.Rows[0]["fullname"].ToString();
                txtfathername.Text = dt.Rows[0]["fathersname"].ToString();
                txtmothername.Text = dt.Rows[0]["monthername"].ToString();
                txtreligion.Text = dt.Rows[0]["religion"].ToString();
                txtplaceofbirth.Text = dt.Rows[0]["placeofbirth"].ToString();
                txtfname.Text = dt.Rows[0]["firstname"].ToString();
                txtlastname.Text = dt.Rows[0]["lastname"].ToString();

                txtmiddlename.Text = dt.Rows[0]["middlename"].ToString();
                ddlmartialstatus.Text = dt.Rows[0]["martialstatus"].ToString();
                txtcountryofbirth.Text = dt.Rows[0]["countryofbirth"].ToString();
                txtpassportplaceofissue.Text = dt.Rows[0]["passportplaceofissue"].ToString();

                txtpassportdateofissue.Text = dt.Rows[0]["passportdateofissue"].ToString();
                txtmobileno.Text = dt.Rows[0]["mobile"].ToString();
                txtemailid.Text = dt.Rows[0]["emailid"].ToString();
                txthomecountrytel.Text = dt.Rows[0]["homecountrytel"].ToString();
                txtvisasalary.Text = dt.Rows[0]["visasalary"].ToString();

            }

        }
        private void button3_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetVisaApplicationDetailsbyApplicationStatusAndEmpid("GetVisaApplicationDetailsbyApplicationStatusAndEmpid", cmbVisaStatus.Text.Trim(), Convert.ToInt32(lblid.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report_HR("VISA PROCESS", "rpt", dt, "L");
                r.Show();
            }
        }

        private void btnSearchEmployee_Click(object sender, EventArgs e)
        {
            //APPLICANT STATUS WISE PRINT OPTION TOBE CREATED..!

            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetVisaApplicationDetailsbyApplicationStatus("GetVisaApplicationDetailsbyApplicationStatus1", cmbVisaStatus.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report_HR("VISA PROCESS", "rpt", dt, "L");
                r.Show();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pnlbasicdetails.Visible = false;    
        }
    }
}
