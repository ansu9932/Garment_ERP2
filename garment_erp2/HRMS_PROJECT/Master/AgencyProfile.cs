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
    public partial class AgencyProfile : Form
    {
        public AgencyProfile()
        {
            InitializeComponent();
        }

        private void AgencyProfile_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            Bind_Grid_Country(); Bind_Grid_State(); Bind_Grid_City();
            bind_grid_AgencyList();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            tbcity.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tbcity.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            tbcity.Visible = false;
        }

        private void btnCountryMaster_Click(object sender, EventArgs e)
        {
            tbcity.Visible = true; txtCountry.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            tbcity.Visible = true;
            txtCountry.Focus();
            Bind_Grid_Country();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tbcity.Visible = true; txtCountry.Focus();
        }

        private void btnAddCountry_Click(object sender, EventArgs e)
        {
            //Insert Country Name List
            HR_BO_ADD_MASTER objmaster = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            objmaster.CountryName = txtCountry.Text.Trim().ToUpper();
            objmaster.Datetime = DateTime.Now;
            objmaster.IsActive = true;
            objmaster.Regid = Common.UserID;

            try
            {
                balmaster.insert_country("insert_country", objmaster);
                txtCountry.Text = ""; txtCountry.Focus();
                Bind_Grid_Country();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void Bind_Grid_State()
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable(); GVCOUNTRY.DataSource = dt;
            dt = balmaster.GetDataListOnly("getstatelist");
            if (dt.Rows.Count > 0)
            {
                gvStateList.DataSource = dt; Common.gridcolor2(gvStateList);
                ddlState.DataSource = dt;
                ddlState.DisplayMember = "statename";
                ddlState.ValueMember = "stateid";

                ddlStateList.DataSource = dt;
                ddlStateList.DisplayMember = "statename";
                ddlStateList.ValueMember = "stateid";

            }


        }
        private void Bind_Grid_City()
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable(); GVCOUNTRY.DataSource = dt;
            dt = balmaster.GetDataListOnly("getcitylist");
            if (dt.Rows.Count > 0)
            {
                gvCityNameLIst.DataSource = dt; Common.gridcolor2(gvCityNameLIst);
                ddlCityList.DataSource = dt;
                ddlCityList.DisplayMember = "CITYNAME";
                ddlCityList.ValueMember = "CITYID";

            }


        }

        private void Bind_Grid_Country()
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable(); GVCOUNTRY.DataSource = dt;
            dt = balmaster.GetDataListOnly("getcountrylist");
            if (dt.Rows.Count > 0)
            {
                GVCOUNTRY.DataSource = dt; Common.gridcolor2(GVCOUNTRY);
                ddlCountry.DataSource = dt;
                ddlCountry.DisplayMember = "countryname";
                ddlCountry.ValueMember = "countryid";

                ddlCountryList.DataSource = dt;
                ddlCountryList.DisplayMember = "countryname";
                ddlCountryList.ValueMember = "countryid";

            }


        }

        private void btnAddState_Click(object sender, EventArgs e)
        {
            //Insert Country Name List
            HR_BO_ADD_MASTER objmaster = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();

            objmaster.CountryID = Convert.ToInt32(ddlCountry.SelectedValue.ToString());
            objmaster.StateName = txtStateName.Text.Trim().ToUpper();
            objmaster.Datetime = DateTime.Now;
            objmaster.IsActive = true;
            objmaster.Regid = Common.UserID;

            try
            {
                balmaster.insert_state("insert_state", objmaster);
                txtStateName.Text = ""; txtStateName.Focus();
                Bind_Grid_State();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void btnAddCity_Click(object sender, EventArgs e)
        {
            //Insert Country Name List
            HR_BO_ADD_MASTER objmaster = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();

            objmaster.StateID = Convert.ToInt32(ddlState.SelectedValue.ToString());
            objmaster.CityName = txtCityName.Text.Trim().ToUpper();
            objmaster.Datetime = DateTime.Now;
            objmaster.IsActive = true;
            objmaster.Regid = Common.UserID;

            try
            {
                balmaster.insert_cityname("insert_cityname", objmaster);
                txtCityName.Text = ""; txtCityName.Focus();
                Bind_Grid_City();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
        private bool Validation_AgencyProfile()
        {
            bool flag = false;

            try
            {



                if (txtAgencyName.Text.ToString().Trim() == "" || txtAgencyName.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Agency Name!"); txtAgencyName.Focus();
                    txtAgencyName.BorderStyle = BorderStyle.Fixed3D;
                    txtAgencyName.BackColor = Color.SkyBlue;

                }
                else if (txtAgencyAddress.Text.ToString().Trim() == "" || txtAgencyAddress.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Agency Address!"); txtAgencyAddress.Focus();
                    txtAgencyAddress.BorderStyle = BorderStyle.Fixed3D;
                    txtAgencyAddress.BackColor = Color.SkyBlue;

                }
                else if (txtMobileNumber.Text.ToString().Trim() == "" || txtMobileNumber.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Mobile Number!"); txtMobileNumber.Focus();
                    txtMobileNumber.BorderStyle = BorderStyle.Fixed3D;
                    txtMobileNumber.BackColor = Color.RosyBrown;

                }
                else if (txtSkypeID.Text.ToString().Trim() == "" || txtSkypeID.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Skype ID!"); txtSkypeID.Focus();
                    txtSkypeID.BorderStyle = BorderStyle.Fixed3D;
                    txtSkypeID.BackColor = Color.SkyBlue;

                }
                else if (txtWebSite.Text.ToString().Trim() == "" || txtWebSite.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required WebSite!"); txtWebSite.Focus();
                    txtWebSite.BorderStyle = BorderStyle.Fixed3D;
                    txtWebSite.BackColor = Color.SkyBlue;

                }
                else if (txtFaxNumber.Text.ToString().Trim() == "" || txtFaxNumber.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Fax Numbewr!"); txtWebSite.Focus();
                    txtFaxNumber.BorderStyle = BorderStyle.Fixed3D;
                    txtFaxNumber.BackColor = Color.SkyBlue;

                }
                else if (txtContactPersonName.Text.ToString().Trim() == "" || txtContactPersonName.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ContactPersonName!"); txtContactPersonName.Focus();
                    txtContactPersonName.BorderStyle = BorderStyle.Fixed3D;
                    txtContactPersonName.BackColor = Color.SkyBlue;

                }

                else if (txtPhoneNumber.Text.ToString().Trim() == "" || txtPhoneNumber.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Phone Number!"); txtPhoneNumber.Focus();
                    txtPhoneNumber.BorderStyle = BorderStyle.Fixed3D;
                    txtPhoneNumber.BackColor = Color.SkyBlue;

                }
                else if (txtEmailID.Text.ToString().Trim() == "" || txtEmailID.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Email ID!"); txtEmailID.Focus();
                    txtEmailID.BorderStyle = BorderStyle.Fixed3D;
                    txtEmailID.BackColor = Color.SkyBlue;

                }
                else if (txtResponsiblePerson.Text.ToString().Trim() == "" || txtResponsiblePerson.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Validity !"); txtResponsiblePerson.Focus();
                    txtResponsiblePerson.BorderStyle = BorderStyle.Fixed3D;
                    txtResponsiblePerson.BackColor = Color.SkyBlue;

                }
                else if (ddlDurationTypr.Text.ToString().Trim() == "" || ddlDurationTypr.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Validity Duration!"); ddlDurationTypr.Focus();
                    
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
        private void btnSave_Click(object sender, EventArgs e)
        {
            //INSERT AGENCY DETAILS 

            if (Validation_AgencyProfile().Equals(true))
            {


                HR_BO_ADD_MASTER objmaster = new HR_BO_ADD_MASTER();
                HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();

                objmaster.AgencyName = txtAgencyName.Text.Trim().ToUpper();
                objmaster.AgencyAddress = txtAgencyAddress.Text.Trim().ToUpper();
                objmaster.MobileNumber = txtMobileNumber.Text.Trim().ToUpper();
                objmaster.SkypeID = txtSkypeID.Text.Trim().ToUpper();
                objmaster.CountryID = Convert.ToInt32(ddlCountryList.SelectedValue.ToString());
                objmaster.StateID = Convert.ToInt32(ddlStateList.SelectedValue.ToString());
                objmaster.CityID = Convert.ToInt32(ddlCityList.SelectedValue.ToString());
                objmaster.WebSite = txtWebSite.Text.Trim().ToUpper();
                objmaster.FaxNumber = txtFaxNumber.Text.Trim().ToUpper();
                objmaster.ContactPersonName = txtContactPersonName.Text.Trim().ToUpper();
                objmaster.PhoneNumber = txtPhoneNumber.Text.Trim().ToUpper();
                objmaster.EmailID = txtEmailID.Text.Trim().ToUpper();
                objmaster.ResponsibileForApplicantDuration = Convert.ToInt32(txtResponsiblePerson.Text.Trim().ToUpper());
                objmaster.DurationType = ddlDurationTypr.Text.Trim().ToUpper();
                objmaster.Regid = Common.UserID;
                try
                {
                    balmaster.Insert_AgencyDetails("Insert_AgencyDetails", objmaster);
                    bind_grid_AgencyList();
                    Clear_Agency();
                    MessageBox.Show("Data Entered Successfully...!");


                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }

        }

        private void bind_grid_AgencyList()
        {
            DataTable dt = new DataTable();
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();


            try
            {
                dt = balmaster.GetDataListOnly_hr("getAgencyList");
                gvAgency.DataSource = dt; Common.gridcolor2(gvAgency);

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void Clear_Agency()
        {
            txtAgencyName.Text = "";
            txtAgencyAddress.Text = "";
            txtMobileNumber.Text = "";
            txtSkypeID.Text = "";
            txtWebSite.Text = "";
            txtFaxNumber.Text = "";
            txtContactPersonName.Text = "";
            txtPhoneNumber.Text = "";
            txtEmailID.Text = "";
            txtAgencyName.Focus();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Agency();
        }

        private void ddlCountryList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCountryList.SelectedValue.ToString() != "System.Data.DataRow")
            {
                Bind_Grid_StatebyCountryid();
            }

        }
        private void Bind_Grid_StatebyCountryid()
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            if (ddlCountryList.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = balmaster.getstatelistbycountryid("getstatelistbycountryid", Convert.ToInt32(ddlCountryList.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {

                    ddlStateList.DataSource = dt;
                    ddlStateList.DisplayMember = "statename";
                    ddlStateList.ValueMember = "stateid";

                    Bind_Grid_CitybyStateid();

                }
            }

        }
        private void Bind_Grid_CitybyStateid()
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            if (ddlStateList.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = balmaster.getcitylistbystateid("getcitylistbystateid", Convert.ToInt32(ddlStateList.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {

                    ddlCityList.DataSource = dt;
                    ddlCityList.DisplayMember = "cityname";
                    ddlCityList.ValueMember = "cityid";


                }
            }
        }




        private void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlStateList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlStateList.SelectedValue.ToString() != "System.Data.DataRow")
            {
                Bind_Grid_CitybyStateid();
            }

        }
    }
}
