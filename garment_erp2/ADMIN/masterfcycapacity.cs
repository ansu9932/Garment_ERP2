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
    public partial class masterfcycapacity : Form
    {
        public masterfcycapacity()
        {
            InitializeComponent();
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
            if (ddlStateList.SelectedValue.ToString() != "System.Data.DataRow")
            {
                Bind_Grid_CitybyStateid();
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void ddlCityList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void masterfcycapacity_Load(object sender, EventArgs e)
        {
            Bind_Grid_FactoryList();
            Bind_Grid_Country(); Bind_Grid_State(); Bind_Grid_City();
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddFcy_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            obj.Factoryname = txtfactoryname.Text.Trim().ToUpper();
            obj.CompanyAddress = txtAddress.Text.Trim().ToUpper();
            obj.IsActive = true;
            obj.Datetime = DateTime.Now;
            obj.Regid = Common.UserID;
            try
            {
                bal.Insert_FactoryProfile("Insert_FactoryProfile", obj);
                Bind_Grid_FactoryList();
                Bind_Grid_Country(); Bind_Grid_State(); Bind_Grid_City();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void Bind_Grid_FactoryList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCompanyList("GetFactoryDetails");
            if (dt.Rows.Count > 0) { dataGridView1.DataSource = dt; Common.gridcolor2(dataGridView1); }

        }

        private void btnCountryMaster_Click(object sender, EventArgs e)
        {
            tbcity.Visible = true;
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

        private void button3_Click(object sender, EventArgs e)
        {
            tbcity.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tbcity.Visible = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            tbcity.Visible = false;
        }

    }
}
