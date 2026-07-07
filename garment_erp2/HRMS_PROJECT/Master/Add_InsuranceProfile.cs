using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Master
{
    public partial class Add_InsuranceProfile : Form
    {
        public Add_InsuranceProfile()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();

            obj.AgencyName = txtCompanyName.Text.Trim().ToUpper();
            obj.AgencyAddress = txtAddress.Text.Trim().ToUpper();
            obj.Datetime = DateTime.Now;
            obj.EmailID = txtEmailID.Text.Trim().ToUpper();
            obj.MobileNumber = txtMobileNumber.Text.Trim().ToUpper();
            obj.ContactPersonName = txtContactPersonName.Text.Trim().ToUpper();
            obj.IsActive = true;
            obj.Regid = Common.UserID;
            obj.CountryID = Convert.ToInt32(ddlCountryList.SelectedValue.ToString());
            obj.WebSite = txtWebSite.Text.Trim().ToUpper();
            obj.FaxNumber = txtFaxNumber.Text.Trim().ToUpper();

            try
            {
                bal.InsertInsuranceCompanyProfile("InsertInsuranceCompanyProfile", obj);
                bind_insurancecompany();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);

            }
        }

        private void bind_insurancecompany()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetInsuranceProfile("GetInsuranceProfile");

            if (dt.Rows.Count > 0) { gvAgency.DataSource = dt; Common.gridcolor2(gvAgency); }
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
        private void Add_InsuranceProfile_Load(object sender, EventArgs e)
        {
            Bind_Grid_Country(); bind_insurancecompany();
        }
    }
}
