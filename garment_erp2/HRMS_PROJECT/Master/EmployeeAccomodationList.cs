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
    public partial class EmployeeAccomodationList : Form
    {
        public EmployeeAccomodationList()
        {
            InitializeComponent();
        }

        private void btnAddMainLocation_Click(object sender, EventArgs e)
        {
            //Insert Main Location 

            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            obj.MainLocation = txtMainLocation.Text.Trim().ToUpper();
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            obj.Regid = Common.UserID;
            try
            {
                bal.Insert_MainLocation("Insert_MainLocation", obj);
                bind_MainLocation();
                MessageBox.Show("Data Entered Successfully...!");

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void bind_MainLocation()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetMainCtgList("GetAccomodationLocationList");
            if (dt.Rows.Count > 0)
            {

                gvMainLocation.DataSource = dt;
                Common.gridcolor2(gvMainLocation);

                ddlMainLocation.DataSource = dt;
                ddlMainLocation.DisplayMember = "LocationNAME";
                ddlMainLocation.ValueMember = "locationid";

                ddlMainLocation1.DataSource = dt;
                ddlMainLocation1.DisplayMember = "LocationNAME";
                ddlMainLocation1.ValueMember = "locationid";
                

                bind_SubLocation();
            }
        }

        private void btnSublocation_Click(object sender, EventArgs e)
        {
            //Insert Main Sub Location 

            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();

            if (Convert.ToInt32(txtCapacity.Text) > 0)
            {
                obj.Datetime = DateTime.Now;
                obj.IsActive = true;
                obj.Regid = Common.UserID;
                obj.Sublocatinid = Convert.ToInt32(ddlRoom.SelectedValue.ToString());
                obj.Capacity = Convert.ToInt32(txtCapacity.Text.Trim());
                obj.RoomNumber = txtSubLocation.Text.Trim().ToUpper();

                try
                {
                    bal.InsertAccomodationRoom("InsertAccomodationRoom", obj);
                    GetDetailsOfAccomodation();
                    MessageBox.Show("Data Entered Successfully...!");
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
            else
            {
                MessageBox.Show("Please Mention Total Space..!");
                txtCapacity.Focus();
            }
        }

        private void GetDetailsOfAccomodation()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            gvSubLocation.DataSource = dt;
            if (ddlRoom.SelectedValue.ToString() != "System.Data.DataRowView" || ddlRoom.SelectedValue != null || ddlRoom.SelectedValue.ToString() != "null")
            {
                dt = bal.GetDetailsOfAccomodation("GetDetailsOfAccomodation",Convert.ToInt32(ddlRoom.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    gvSubLocation.DataSource = dt;
                    Common.gridcolor2(gvSubLocation);

                }
            }
        }
        private void bind_SubLocation()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dataGridView1.DataSource = dt;
            if (ddlMainLocation.SelectedValue.ToString() != "System.Data.DataRowView" || ddlMainLocation.SelectedValue != null || ddlMainLocation.SelectedValue.ToString() != "null")
            {
                dt = bal.GetLocationwithCapacitybyMainLocationID("GetLocationwithCapacitybyMainLocationID", Convert.ToInt32(ddlMainLocation.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    ddlRoom.DataSource = dt;
                    ddlRoom.DisplayMember = "subLocation";
                    ddlRoom.ValueMember = "sublocationid";

                    GetDetailsOfAccomodation();
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);

                }
            }
        }

        private void EmployeeAccomodationList_Load(object sender, EventArgs e)
        {
            bind_MainLocation();

        }

        private void ddlMainLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMainLocation.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                bind_SubLocation();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Insert Main Sub Location 

            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();


            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            obj.Regid = Common.UserID;
            obj.Locationid = Convert.ToInt32(ddlMainLocation.SelectedValue.ToString());
            obj.Sublocation = _TXTTOWERANDBLOCK.Text.Trim().ToUpper();

            try
            {
                bal.Insert_SubLocation("Insert_SubLocation", obj);
                bind_SubLocation();
                MessageBox.Show("Data Entered Successfully...!");
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void ddlMainLocation1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlRoom_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
