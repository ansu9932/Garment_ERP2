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
    public partial class ApplicantRecrupmentViaAgency : Form
    {
        public ApplicantRecrupmentViaAgency()
        {
            InitializeComponent();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void rbtcv_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private void GetSalaryPackageAmountbyzero()
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable(); gvSalaryPackage.DataSource = dt;
            dt = balmaster.GetSalaryPackageAmountbyzero("GetSalaryPackageAmountbyzero", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                gvSalaryPackage.DataSource = dt;
                Common.gridcolor2(gvSalaryPackage);
            }
        }
        private void Bind_Grid_State()
        {
            //HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            //DataTable dt = new DataTable();
            //dt = balmaster.GetDataListOnly("getstatelist");
            //if (dt.Rows.Count > 0)
            //{

            //    ddlStateList.DataSource = dt;
            //    ddlStateList.DisplayMember = "statename";
            //    ddlStateList.ValueMember = "stateid";

            //}


        }
        private void Bind_Grid_City()
        {
            //HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            //DataTable dt = new DataTable();
            //dt = balmaster.GetDataListOnly("getcitylist");
            //if (dt.Rows.Count > 0)
            //{
            //    ddlCityList.DataSource = dt;
            //    ddlCityList.DisplayMember = "CITYNAME";
            //    ddlCityList.ValueMember = "CITYID";

            //}


        }

        private void Bind_Grid_Country()
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = balmaster.GetDataListOnly("getcountrylist");
            if (dt.Rows.Count > 0)
            {

                ddlCountryList.DataSource = dt;
                ddlCountryList.DisplayMember = "countryname";
                ddlCountryList.ValueMember = "countryid";

            }


        }
        private void getempRecurpmentDetails()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getempRecurpmentDetails("getempRecurpmentDetails");
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt; Common.gridcolor2(dataGridView1);
            }
        }
        private void GetSalaryPackageProfile()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetSalaryPackageProfile("GetSalaryPackageProfile");
            if (dt.Rows.Count > 0)
            {
                ddlsalaryPackageType.DataSource = dt;
                ddlsalaryPackageType.DisplayMember = "PackageName";
                ddlsalaryPackageType.ValueMember = "SalaryPackgId";
            }
        }

        private void GetCurrentStatusList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCurrentStatusList("GetCurrentStatusList");
            if (dt.Rows.Count > 0)
            {
                ddlCurrencyStatus.DataSource = dt;
                ddlCurrencyStatus.DisplayMember = "CurrentStatus";
                ddlCurrencyStatus.ValueMember = "cstatusid";
            }

        }
        public void GetCategroyWiseDesignation()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCategroyWiseDesignation("GetCategroyWiseDesignation");
            if (dt.Rows.Count > 0)
            {
                ddlApplicantCategory.DataSource = dt;
                ddlApplicantCategory.DisplayMember = "Categoryname";
                ddlApplicantCategory.ValueMember = "cid";

                ddlApplicantCategoryMaster.DataSource = dt;
                ddlApplicantCategoryMaster.DisplayMember = "Categoryname";
                ddlApplicantCategoryMaster.ValueMember = "cid";
            }

        }
        private void GetDesignationList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCurrentStatusList("GetDesignationList");
            if (dt.Rows.Count > 0)
            {
                ddlApplicantPossition.DataSource = dt;
                ddlApplicantPossition.DisplayMember = "DesignationName";
                ddlApplicantPossition.ValueMember = "desid";

                ddlVisaAppliedPosition.DataSource = dt;
                ddlVisaAppliedPosition.DisplayMember = "DesignationName";
                ddlVisaAppliedPosition.ValueMember = "desid";


                //GetDesignationListbycid();
            }
        }

        private void GetDesignationListbycid()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();

            if (ddlApplicantCategory.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = bal.GetDesignationListbycid("GetDesignationListbycid", Convert.ToInt32(ddlApplicantCategory.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    //ddlApplicantPossition.DataSource = dt;
                    //ddlApplicantPossition.DisplayMember = "DesignationName";
                    //ddlApplicantPossition.ValueMember = "desid";

                    //ddlVisaAppliedPosition.DataSource = dt;
                    //ddlVisaAppliedPosition.DisplayMember = "DesignationName";
                    //ddlVisaAppliedPosition.ValueMember = "desid";


                }
            }
        }

        private void ApplicantRecrupmentViaAgency_Load(object sender, EventArgs e)
        {
            bind_AgencyList();
            GetSalaryPackageProfile();
            Bind_Grid_Country(); Bind_Grid_State(); Bind_Grid_City(); GetCurrentStatusList();
            GetCategroyWiseDesignation(); GetDesignationList(); GetSalaryPackageAmountbyzero();
            bind_currencyname(); getempRecurpmentDetails();
            bind_FactoryList();
            bind_experience();

            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); GVAgencyFeeList.DataSource = dt;

            //GetAgencyFeeListbyAgencyID
            if (ddlAgencyName.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = bal.GetAgencyFeeListbyAgencyID("GetAgencyFeeListbyAgencyID", Convert.ToInt32(ddlAgencyName.SelectedValue.ToString()));
                GVAgencyFeeList.DataSource = dt;
                Common.gridcolor2(GVAgencyFeeList);
            }
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            GVEXP.DataSource = null;
            var getall = (from x in context.HRApplicantExperienceLists
                          where x.tempid == 0
                          select new
                          {
                              x.experiencename,
                              x.expid,

                          }).ToList();
            if (getall.Count() > 0)
            {
                GVEXP.DataSource = getall;
                Common.gridcolor2(GVEXP);
            }

            this.WindowState = FormWindowState.Maximized;
        }

        private void bind_experience()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();

            dt = bal.bind_username("GetDesignationwiseExperiencename");
            if (dt.Rows.Count > 0)
            {
                cmbexpname.DataSource = dt;
                cmbexpname.DisplayMember = "name";
                cmbexpname.ValueMember = "id";
            }
        }
        public void bind_FactoryList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetMainCtgList("GetFactoryDetails");
            if (dt.Rows.Count > 0)
            {
                ddlVisaAppliedFcyID.DataSource = dt;
                ddlVisaAppliedFcyID.DisplayMember = "factoryname";
                ddlVisaAppliedFcyID.ValueMember = "fcyid";
            }

        }
        private void bind_currencyname()
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var query1 = (from x in context.currencydetails
            //              orderby x.currencyid descending
            //              select new
            //              {
            //                  x.currencyid,
            //                  x.currencyname,
            //              }).ToList();

            //ddlcurrency.DataSource = query1;
            //ddlcurrency.DisplayMember = "currencyname";
            //ddlcurrency.ValueMember = "currencyid";
            //ddlcurrency.Text = "AED";

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetSalaryPackageProfile("Bind_Currency");
            if (dt.Rows.Count > 0)
            {
                ddlcurrency.DataSource = dt;
                ddlcurrency.DisplayMember = "currencyname";
                ddlcurrency.ValueMember = "currencyid";
                ddlcurrency.Text = "AED";


            }

        }
        private void bind_AgencyList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetDataListOnly_hr("getAgencyList");
            if (dt.Rows.Count > 0)
            {
                ddlAgencyName.DataSource = dt;
                ddlAgencyName.DisplayMember = "Agencyname";
                ddlAgencyName.ValueMember = "AgencyID";
            }
        }

        private void btnApplicantCategory_Click(object sender, EventArgs e)
        {
            PnlApplicantCategory.Visible = true; PnlApplicantCategory.BringToFront();
            txtApplicantCategoryName.Focus();
        }

        private void btnApplicantPosition_Click(object sender, EventArgs e)
        {
            pnlApplicantPosition.Visible = true; pnlApplicantPosition.BringToFront();
            txtApplicantPossition.Focus();
        }

        private void btnApplicantCurrentStatus_Click(object sender, EventArgs e)
        {
            pnlCurrentStatus.Visible = true; pnlCurrentStatus.BringToFront();
            txtCurrentStatus.Focus();

        }

        private void btnAddApplicantSave_Click(object sender, EventArgs e)
        {
            //Insert Applicant Possition of CategoryList

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            obj.Categoryname = txtApplicantCategoryName.Text.Trim().ToUpper();
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            try
            {
                bal.Insert_CategorywiseDesgnation("Insert_CategorywiseDesgnation", obj);
                txtApplicantCategoryName.Text = "";
                GetCategroyWiseDesignation();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void btnClosedCategoryName_Click(object sender, EventArgs e)
        {
            PnlApplicantCategory.Visible = false;
        }

        private void btnCurrentState_Click(object sender, EventArgs e)
        {
            //Insert Current Status 
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            obj.ApplicantCurrentStatus = txtCurrentStatus.Text.Trim().ToUpper();
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            try
            {
                bal.Insert_CurrentStatus("Insert_CurrentStatus", obj);
                txtCurrentStatus.Text = "";
                GetCurrentStatusList();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void btnclosedCurrentStatus_Click(object sender, EventArgs e)
        {
            pnlCurrentStatus.Visible = false;
        }

        private void btnSaveApplicantPossition_Click(object sender, EventArgs e)
        {
            //Insert Applicant Possition 

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();

            obj.Cid = Convert.ToInt32(ddlApplicantCategoryMaster.SelectedValue.ToString());
            obj.Designationname = txtApplicantPossition.Text.Trim().ToUpper();
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            try
            {
                bal.Insert_Designation("Insert_Designation", obj);
                txtApplicantPossition.Text = "";
                GetDesignationList();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlApplicantPosition.Visible = false;
        }
        private bool Validation_SalaryRecrupmentViaAgency()
        {
            bool flag = false;

            try
            {



                if (txtApplicantName.Text.ToString().Trim() == "" || txtApplicantName.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Applicant Name!"); txtApplicantName.Focus();
                    txtApplicantName.BorderStyle = BorderStyle.Fixed3D;
                    txtApplicantName.BackColor = Color.RosyBrown;

                }
                else if (txtPassportNumber.Text.ToString().Trim() == "" || txtPassportNumber.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Passport Number!"); txtPassportNumber.Focus();
                    txtPassportNumber.BorderStyle = BorderStyle.Fixed3D;
                    txtPassportNumber.BackColor = Color.RosyBrown;
                }

                else if (txtAgreementTermsAndCondition.Text.ToString().Trim() == "" || txtAgreementTermsAndCondition.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Agreement Terms & Condition..!"); txtAgreementTermsAndCondition.Focus();
                    txtAgreementTermsAndCondition.BorderStyle = BorderStyle.Fixed3D;
                    txtAgreementTermsAndCondition.BackColor = Color.RosyBrown;
                }

                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private bool Validation_SalaryProfile()
        {
            bool flag = false;

            try
            {



                if (ddlsalaryPackageType.Text.ToString().Trim() == "" || ddlsalaryPackageType.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required SalaryPackage Type!"); ddlsalaryPackageType.Focus();
                }
                else if (txtAmount.Text.ToString().Trim() == "" || txtAmount.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Salary  Amount!"); txtAmount.Focus();
                }

                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void btnAddSalaryPackages_Click(object sender, EventArgs e)
        {
            //Insert_SalaryPackage  :: Insert Employee Salary Packages ..,

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            if (Validation_SalaryProfile().Equals(true))
            {
                obj.TempEmpid = 0;
                obj.SalaryPackgId = Convert.ToInt32(ddlsalaryPackageType.SelectedValue.ToString());
                obj.Value = Convert.ToDecimal(txtAmount.Text.Trim());
                obj.Datetime = DateTime.Now;
                obj.IsActive = true;
                obj.Regid = Common.UserID;
                try
                {
                    bal.Insert_SalaryPackage("Insert_SalaryPackage", obj);
                    GetSalaryPackageAmountbyzero();
                    txtAmount.Text = "";
                    ddlsalaryPackageType.Focus();
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

        private void btnAddSalaryPackge_Click(object sender, EventArgs e)
        {

            //Insert Salary Package 

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();

            obj.Packagename = Convert.ToString(txtSalaryPackageType.Text.Trim().ToUpper());
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            obj.Regid = Common.UserID;

            try
            {
                bal.Insert_SalaryPackageProfile("Insert_SalaryPackageProfile", obj);
                txtSalaryPackageType.Text = "";
                GetSalaryPackageAmountbyzero();
                GetSalaryPackageProfile();
                pnlSalaryPackage.Visible = false;

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void btnclosed_Click(object sender, EventArgs e)
        {
            pnlSalaryPackage.Visible = true;
            txtSalaryPackageType.Text = "";

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Insert Application Data :: Direct Recruipment Method .,
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            if (Validation_SalaryRecrupmentViaAgency().Equals(true))
            {
                obj.EmpName = txtApplicantName.Text.Trim().ToUpper();
                obj.Desid = Convert.ToInt32(ddlApplicantPossition.SelectedValue.ToString());
                obj.VisaAppliedDesi = Convert.ToInt32(ddlVisaAppliedPosition.SelectedValue.ToString());
                obj.VisaAppliedFcyid = Convert.ToInt32(ddlVisaAppliedFcyID.SelectedValue.ToString());


                obj.PassportNumber = txtPassportNumber.Text.Trim().ToUpper();
                obj.CountryID = Convert.ToInt32(ddlCountryList.SelectedValue.ToString());
                obj.CityID = Convert.ToInt32(0);
                obj.AgencyID = Convert.ToInt32(ddlAgencyName.SelectedValue.ToString());
                obj.CurrencyId = Convert.ToInt32(ddlcurrency.SelectedValue.ToString());
                obj.RecupmentType = "VIA AGENCY";

                obj.ApplicantTermsAndCondition = txtAgreementTermsAndCondition.Text.Trim().ToUpper();
                obj.Desid = Convert.ToInt32(ddlApplicantPossition.SelectedValue.ToString());
                obj.Cstatusid = Convert.ToInt32(ddlCurrencyStatus.SelectedValue.ToString());

                if (rbtMale.Checked == true) { obj.Gender = rbtMale.Text; }
                if (rbtFemale.Checked == true) { obj.Gender = rbtFemale.Text; }

                string _isimmigration = string.Empty;
                if (rbtyes.Checked == true)
                {
                    obj.IsImmigratioin = rbtyes.Text.Trim().ToUpper(); obj.ApplicantStatus = "Need To Apply Visa";
                }
                if (rbtno.Checked == true)
                {
                    obj.IsImmigratioin = rbtno.Text.Trim().ToUpper(); obj.ApplicantStatus = "Need To Apply Visa";
                }

                obj.IsCompanyProviedAccomodatio = "NO";
                obj.IsCompanyProvidedFoodAllowance = "NO";


                if (chkisCompanyProvided.Checked == true) { obj.IsCompanyProviedAccomodatio = "YES"; }
                if (chkfoodallowance.Checked == true) { obj.IsCompanyProvidedFoodAllowance = "YES"; }

                obj.Experiencename = cmbexpname.Text.Trim().ToUpper();
                obj.ExperienceType = txtexperienceyear.Text.Trim().ToUpper() + "-" + DDLYEAR.Text.Trim();
                obj.VisaAppliedDesi = Convert.ToInt32(ddlVisaAppliedPosition.SelectedValue.ToString());

                try
                {
                    DataTable dt = new DataTable();

                    bal.Insert_EmpRecurmentProcess("Insert_EmpRecurmentProcess", obj);

                    //Insert_AgencyExpence

                    foreach (DataGridViewRow dr in GVAgencyFeeList.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            bal.Insert_AgencyExpence("Insert_AgencyExpence", Convert.ToInt32(ddlAgencyName.SelectedValue.ToString()), Convert.ToInt32(dr.Cells["ID"].Value.ToString()), 0, 0, 0, Common.UserID);
                        }
                    }


                    Int32 _tempempid = 0;

                    dt = bal.GetCurrentStatusList("GetEmpIdRecurmentProcess");
                    if (dt.Rows.Count > 0)
                    {
                        _tempempid = Convert.ToInt32(dt.Rows[0][0].ToString());
                    }
                    if (_tempempid > 0)
                    {
                        bal.UpdateSalaryPackageTempEmpID("UpdateSalaryPackageTempEmpID", _tempempid, Common.UserID);
                        bal.UPdateAgencyExpenceTempEmpID("UPdateAgencyExpenceTempEmpID", _tempempid, Common.UserID, Convert.ToInt32(ddlAgencyName.SelectedValue.ToString()));
                    }



                    MessageBox.Show("Data Entered Successfully...!");

                    txtApplicantName.Text = "";
                    txtPassportNumber.Text = "";
                    txtAgreementTermsAndCondition.Text = "";

                    bind_AgencyList();
                    GetSalaryPackageProfile();
                    Bind_Grid_Country(); Bind_Grid_State(); Bind_Grid_City(); GetCurrentStatusList();
                    GetCategroyWiseDesignation(); GetDesignationList(); GetSalaryPackageAmountbyzero();
                    bind_currencyname(); getempRecurpmentDetails(); bind_FactoryList();
                    bind_experience();
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

        private void ddlApplicantCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlVisaAppliedPosition_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void ddlCountryList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCountryList.SelectedValue.ToString() != "System.Data.DataRow")
            {
                Bind_Grid_StatebyCountryid();
            }

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void ddlStateList_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlStateList.SelectedValue.ToString() != "System.Data.DataRow")
            //{
            //    Bind_Grid_CitybyStateid();
            //}

        }

        private void Bind_Grid_StatebyCountryid()
        {
            //HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            //DataTable dt = new DataTable();
            //if (ddlCountryList.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    dt = balmaster.getstatelistbycountryid("getstatelistbycountryid", Convert.ToInt32(ddlCountryList.SelectedValue.ToString()));
            //    if (dt.Rows.Count > 0)
            //    {

            //        ddlStateList.DataSource = dt;
            //        ddlStateList.DisplayMember = "statename";
            //        ddlStateList.ValueMember = "stateid";
            //        ddlStateList.Text = "NA";
            //        Bind_Grid_CitybyStateid();

            //    }
            //}

        }




        private void Bind_Grid_CitybyStateid()
        {
            //HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            //DataTable dt = new DataTable();
            //if (ddlStateList.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    dt = balmaster.getcitylistbystateid("getcitylistbystateid", Convert.ToInt32(ddlStateList.SelectedValue.ToString()));
            //    if (dt.Rows.Count > 0)
            //    {

            //        ddlCityList.DataSource = dt;
            //        ddlCityList.DisplayMember = "cityname";
            //        ddlCityList.ValueMember = "cityid";
            //        ddlCityList.Text = "NA";

            //    }
            //}
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtApplicantName.Text = "";
            txtPassportNumber.Text = "";
            txtAgreementTermsAndCondition.Text = "";

            bind_AgencyList();
            GetSalaryPackageProfile();
            Bind_Grid_Country(); Bind_Grid_State(); Bind_Grid_City(); GetCurrentStatusList();
            GetCategroyWiseDesignation(); GetDesignationList(); GetSalaryPackageAmountbyzero();
            bind_currencyname(); getempRecurpmentDetails(); bind_FactoryList();

        }

        private void ddlVisaAppliedPosition_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void ddlApplicantPossition_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlCurrencyStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlApplicantPossition_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCurrentStatusList("GetDesignationList");
            if (dt.Rows.Count > 0)
            {

                ddlVisaAppliedPosition.DataSource = dt;
                ddlVisaAppliedPosition.DisplayMember = "DesignationName";
                ddlVisaAppliedPosition.ValueMember = "desid";


                //GetDesignationListbycid();
            }
        }

        private void btnSaveExperience_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            App_Code.HRApplicantExperienceList exp = new App_Code.HRApplicantExperienceList()
            {
                experiencename = cmbexpname.Text.Trim().ToUpper(),
                isactive = true,
                regid = Common.UserID,
                tempid = 0,
                 
            };
            context.HRApplicantExperienceLists.InsertOnSubmit(exp);
            context.SubmitChanges();
            DataTable dt = new DataTable();
            GVEXP.DataSource = dt;
            var getall = (from x in context.HRApplicantExperienceLists
                          where x.tempid == 0
                          select new
                          {
                              x.experiencename,
                              x.expid,

                          }).ToList();
            if (getall.Count() > 0)
            {
                GVEXP.DataSource = getall;
                Common.gridcolor2(GVEXP);
            }
        }

        private void GVAgencyFeeList_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GVAgencyFeeList.IsCurrentCellDirty)
            {
                GVAgencyFeeList.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void ddlAgencyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); GVAgencyFeeList.DataSource = dt;

            //GetAgencyFeeListbyAgencyID
            if (ddlAgencyName.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = bal.GetAgencyFeeListbyAgencyID("GetAgencyFeeListbyAgencyID", Convert.ToInt32(ddlAgencyName.SelectedValue.ToString()));
                GVAgencyFeeList.DataSource = dt;
                Common.gridcolor2(GVAgencyFeeList);
            }
        }

        private void GVAgencyFeeList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVEXP_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
