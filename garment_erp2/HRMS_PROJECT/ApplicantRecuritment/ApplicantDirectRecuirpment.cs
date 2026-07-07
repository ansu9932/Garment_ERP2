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
    public partial class ApplicantDirectRecuirpment : Form
    {
        public ApplicantDirectRecuirpment()
        {
            InitializeComponent();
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

                if (rbtMale.Checked == true) { obj.Gender = rbtMale.Text; }
                if (rbtFemale.Checked == true) { obj.Gender = rbtFemale.Text; }

                obj.PassportNumber = txtPassportNumber.Text.Trim().ToUpper();
                obj.CountryID = Convert.ToInt32(ddlCountryList.SelectedValue.ToString());
                obj.CityID = Convert.ToInt32(0);
                obj.AgencyID = 0;
                obj.CurrencyId = Convert.ToInt32(ddlcurrency.SelectedValue.ToString());

                if (rbtcv.Checked == true) { obj.RecupmentType = "DIRECT" + rbtcv.Text.ToUpper(); }
                else if (rbtwalkinterview.Checked == true) { obj.RecupmentType = "DIRECT" + rbtwalkinterview.Text.ToUpper(); }

                obj.ApplicantTermsAndCondition = txtAgreementTermsAndCondition.Text.Trim().ToUpper();
                obj.VisaAppliedDesi = Convert.ToInt32(ddlVisaAppliedPosition.SelectedValue.ToString());
                obj.Cstatusid = Convert.ToInt32(ddlCurrencyStatus.SelectedValue.ToString());

                string _isimmigration = string.Empty;
                if (rbtyes.Checked == true)
                {
                    obj.IsImmigratioin = rbtyes.Text.Trim().ToUpper(); obj.ApplicantStatus = "Need To Apply Visa";
                }
                if (rbtno.Checked == true)
                {
                    obj.IsImmigratioin = rbtno.Text.Trim().ToUpper(); obj.ApplicantStatus = "Need To Apply Visa";
                }
                if (rbtNOVisa.Checked == true)
                {
                    obj.IsImmigratioin = rbtNOVisa.Text.Trim().ToUpper(); obj.ApplicantStatus = "NoVisaProcess";
                }
                

                obj.IsCompanyProviedAccomodatio = "NO";
                obj.IsCompanyProvidedFoodAllowance = "NO";


                if (chkisCompanyProvided.Checked == true) { obj.IsCompanyProviedAccomodatio = "YES"; }
                if (chkfoodallowance.Checked == true) { obj.IsCompanyProvidedFoodAllowance = "YES"; }
                try
                {
                    DataTable dt = new DataTable();

                    bal.Insert_EmpRecurmentProcess("Insert_EmpRecurmentProcess", obj);
                    Int32 _tempempid = 0;

                    dt = bal.GetCurrentStatusList("GetEmpIdRecurmentProcess");
                    if (dt.Rows.Count > 0)
                    {
                        _tempempid = Convert.ToInt32(dt.Rows[0][0].ToString());
                    }
                    if (_tempempid > 0)
                    {
                        bal.UpdateSalaryPackageTempEmpID("UpdateSalaryPackageTempEmpID", _tempempid, Common.UserID);
                    }

                    MessageBox.Show("Data Entered Successfully...!");

                    txtApplicantName.Text = "";
                    txtPassportNumber.Text = "";
                    txtAgreementTermsAndCondition.Text = "";

                    GetSalaryPackageProfile();
                    Bind_Grid_Country(); Bind_Grid_State(); Bind_Grid_City(); GetCurrentStatusList();
                    GetCategroyWiseDesignation(); GetDesignationList(); GetSalaryPackageAmountbyzero();
                    getempRecurpmentDetails(); bind_FactoryList();
                    bind_experience();

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }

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
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtApplicantName.Text = "";
            txtPassportNumber.Text = "";
            txtAgreementTermsAndCondition.Text = "";

            GetSalaryPackageProfile();
            Bind_Grid_Country(); Bind_Grid_State(); Bind_Grid_City(); GetCurrentStatusList();
            GetCategroyWiseDesignation(); GetDesignationList(); GetSalaryPackageAmountbyzero();
        }

        private bool Validation_SalaryRecrupmentViaAgency()
        {
            bool flag = false;

            try
            {



                if (txtPassportNumber.Text.ToString().Trim() == "" || txtPassportNumber.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Passport Number!"); txtPassportNumber.Focus();
                }

                else if (txtAgreementTermsAndCondition.Text.ToString().Trim() == "" || txtAgreementTermsAndCondition.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Agreement Terms & Condition..!"); txtAgreementTermsAndCondition.Focus();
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
        private void ApplicantDirectRecuirpment_Load(object sender, EventArgs e)
        {
            GetSalaryPackageProfile();
            Bind_Grid_Country(); Bind_Grid_State(); Bind_Grid_City(); GetCurrentStatusList();
            GetCategroyWiseDesignation(); GetDesignationList(); GetSalaryPackageAmountbyzero();
            bind_currencyname(); getempRecurpmentDetails();
            bind_FactoryList();
            bind_experience();

            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            DataTable dt = new DataTable();
            GVEXP.DataSource = dt;
            var getall = (from x in context.HRApplicantExperienceLists
                          where x.tempid == 0
                          select x).ToList();
            if (getall.Count() > 0)
            {
                GVEXP.DataSource = dt;
                Common.gridcolor2(GVEXP);
            }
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
        private void txtAgreementTermsAndCondition_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSalaryPckgTyp_Click(object sender, EventArgs e)
        {
            pnlSalaryPackage.Visible = true;
            txtSalaryPackageType.Focus();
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
                GetSalaryPackageProfile(); GetSalaryPackageAmountbyzero();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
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

        private void btnclosed_Click(object sender, EventArgs e)
        {
            pnlSalaryPackage.Visible = true;
            txtSalaryPackageType.Text = "";
            GetSalaryPackageProfile();
        }

        private void btnApplicantCurrentStatus_Click(object sender, EventArgs e)
        {
            pnlCurrentStatus.Visible = true; pnlCurrentStatus.BringToFront();
            txtCurrentStatus.Focus();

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

        private void btnApplicantCategory_Click(object sender, EventArgs e)
        {
            PnlApplicantCategory.Visible = true; PnlApplicantCategory.BringToFront();
            txtApplicantCategoryName.Focus();
        }

        private void btnClosedCategoryName_Click(object sender, EventArgs e)
        {
            PnlApplicantCategory.Visible = false;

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


                }
            }
        }

        private void btnApplicantPosition_Click(object sender, EventArgs e)
        {
            pnlApplicantPosition.Visible = true; pnlApplicantPosition.BringToFront();
            txtApplicantPossition.Focus();
        }

        private void ddlApplicantCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlApplicantCategory.Text != "" || ddlApplicantCategory.SelectedValue != "System.Data.DataRow")
            {
                GetDesignationList();
            }

        }

        private void btnclosedCurrentStatus_Click(object sender, EventArgs e)
        {
            pnlCurrentStatus.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlApplicantPosition.Visible = false;
        }

        private void ddlApplicantPossition_SelectedIndexChanged(object sender, EventArgs e)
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

        private void ddlVisaAppliedPosition_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtPassportNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void ddlCountryList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCountryList.SelectedValue.ToString() != "System.Data.DataRow")
            {
                Bind_Grid_StatebyCountryid();
            }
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


            //    }
            //}
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void rbtyes_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlexp.Visible = false;
        }

        private void btnSaveExperience_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            App_Code.HRApplicantExperienceList exp = new App_Code.HRApplicantExperienceList()
            {
                experiencename = cmbexpname.Text.Trim().ToUpper(),
                isactive = true,
                totalexperience = txtexperienceyear.Text.Trim(),
                ttlexpmonthandyear = DDLYEAR.Text.Trim(),
                regid = Common.UserID,
                tempid = 0,
            };
            context.HRApplicantExperienceLists.InsertOnSubmit(exp);
            context.SubmitChanges();
            DataTable dt = new DataTable();
            GVEXP.DataSource = dt;
            var getall = (from x in context.HRApplicantExperienceLists
                          where x.tempid == 0
                          select x).ToList();
            if (getall.Count() > 0)
            {
                GVEXP.DataSource = getall;
                Common.gridcolor2(GVEXP);
            }
        }

        private void GVEXP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {

        }

        private void GVAgencyFeeList_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click_1(object sender, EventArgs e)
        {

        }

        public void GetSalaryProfileRateList()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetSalaryProfileRateList("GetSalaryProfileRateList1");
            gvoperationwisesalary.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                gvoperationwisesalary.DataSource = dt;
                Common.gridcolor2(gvoperationwisesalary);
                gvoperationwisesalary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvoperationwisesalary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            //Insert_SalaryProfile_India
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            bool _IsSalaryFixed = false;
            if (chkIsSalaryFixed.Checked == true) { _IsSalaryFixed = true; }
            try
            {
                bal.Insert_SalaryProfile_India1("Insert_SalaryProfile_India_ApplicantEntry", Convert.ToInt32(0), Common.factoryid, Common.UserID, Convert.ToDecimal(_txtBasicSalary.Text.Trim()), Convert.ToDecimal(_Rate.Text.Trim()), _IsSalaryFixed);
                GetSalaryProfileRateList();
                _txtBasicSalary.Text = "0";
                _Rate.Text = "0";
                chkIsSalaryFixed.Checked = false;

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
    }
}
