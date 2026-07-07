using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class CreateAccountProfile : Form
    {
        public CreateAccountProfile()
        {
            InitializeComponent();
        }

        private void ddlCountryList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCountryList.SelectedValue.ToString() != "System.Data.DataRow")
            {
                Bind_Grid_StatebyCountryid();
            }
        }

        private void btnAddCompany_Click(object sender, EventArgs e)
        {
            //Insert Company Profile 

            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            obj.CompanyName = txtCompanyName.Text.ToUpper();
            obj.CompanyAddress = txtcompanyAddress.Text.ToUpper();
            obj.CityID = Convert.ToInt32(ddlCityList.SelectedValue.ToString());
            obj.Regid = Common.UserID;
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            try
            {
                bal.Insert_CompanyProfil("Insert_CompanyProfil", obj);
                GETCOMPANYLIST();
                txtCompanyName.Text = ""; txtcompanyAddress.Text = "";
                txtCompanyName.Focus();

            }
            catch (Exception exp)
            { MessageBox.Show(exp.Message); }
        }

        private void GETCOMPANYLIST()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCompanyList("GetCompanyList"); gvCompanyList.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvCompanyList.DataSource = dt;
                Common.gridcolor2(gvCompanyList);

                ddlcompanyname.DataSource = dt;
                ddlcompanyname.DisplayMember = "companyname";
                ddlcompanyname.ValueMember = "companyid";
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
        private void Bind_Grid_State()
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = balmaster.GetDataListOnly("getstatelist");
            if (dt.Rows.Count > 0)
            {

                ddlStateList.DataSource = dt;
                ddlStateList.DisplayMember = "statename";
                ddlStateList.ValueMember = "stateid";

                ddlState.DataSource = dt;
                ddlState.DisplayMember = "statename";
                ddlState.ValueMember = "stateid";
                
            }


        }
        private void Bind_Grid_City()
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = balmaster.GetDataListOnly("getcitylist");
            if (dt.Rows.Count > 0)
            {
                ddlCityList.DataSource = dt;
                ddlCityList.DisplayMember = "CITYNAME";
                ddlCityList.ValueMember = "CITYID";
                
                
            }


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

                ddlCountry.DataSource = dt;
                ddlCountry.DisplayMember = "countryname";
                ddlCountry.ValueMember = "countryid";

            }

        }

        private void CreateAccountProfile_Load(object sender, EventArgs e)
        {
            GETCOMPANYLIST(); GetBrandProfile();
            Bind_Grid_Country(); Bind_Grid_State(); Bind_Grid_City();

        }

        private void btnAddBrand_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            obj.Companyid = Convert.ToInt32(ddlcompanyname.SelectedValue.ToString());
            obj.Brandname = txtbrandname.Text.ToUpper();
            obj.CompanyName = ddlcompanyname.Text.Trim();
            obj.Regid = Common.UserID;
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            try
            {
                bal.Insert_BrandProfil("Insert_BrandProfil", obj);
                GetBrandProfile();
                txtbrandname.Text = "";
                txtbrandname.Focus();

            }
            catch (Exception exp)
            { MessageBox.Show(exp.Message); }
        }

        private void GetBrandProfile()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCompanyList("GetBrandProfile");
            gvBrandList.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvBrandList.DataSource = dt;
                Common.gridcolor2(gvBrandList);


            }
        }

        private void ddlStateList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlStateList.SelectedValue.ToString() != "System.Data.DataRow")
            {
                Bind_Grid_CitybyStateid();
            }

        }

        private void txtbrandname_TextChanged(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = balmaster.SearchGetBrandProfile("SearchGetBrandProfile",txtbrandname.Text.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {

                gvBrandList.DataSource = dt; Common.gridcolor2(gvBrandList);


            }
        }

        private void gvCompanyList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

        private void btnCountryMaster_Click(object sender, EventArgs e)
        {
            tabControl1.Visible = true; 
        }

        private void button6_Click(object sender, EventArgs e)
        {
            tabControl1.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tabControl1.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            tabControl1.Visible = false;
        }

        private void gvBrandList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVCOUNTRY_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvCompanyList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
