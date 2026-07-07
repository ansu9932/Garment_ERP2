using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.TIMEKEEPER
{
    public partial class EmployeeAccomodationList : Form
    {
        public EmployeeAccomodationList()
        {
            InitializeComponent();
        }

        private void bind_SubLocation()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();

            if (ddlMainLocation.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = bal.GetLocationwithCapacitybyMainLocationID("GetLocationwithCapacitybyMainLocationID", Convert.ToInt32(ddlMainLocation.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    ddltowerandblock.DataSource = dt;
                    ddltowerandblock.DisplayMember = "subLocation";
                    ddltowerandblock.ValueMember = "sublocationid";


                }
            }
        }


        private void EmployeeAccomodationList_Load(object sender, EventArgs e)
        {
            bind_MainLocation();
        }
        private void bind_MainLocation()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetMainCtgList("GetAccomodationLocationList");
            if (dt.Rows.Count > 0)
            {


                ddlMainLocation.DataSource = dt;
                ddlMainLocation.DisplayMember = "LocationNAME";
                ddlMainLocation.ValueMember = "locationid";

                bind_SubLocation();
            }
        }

        private void btnSublocation_Click(object sender, EventArgs e)
        {
            gvEmployeeAccomodation.Columns.Clear();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            gvEmployeeAccomodation.DataSource = dt;
            dt = bal.GetLocationwithCapacitybyMainLocationID("GetsubLocationwithCapacitybyMainLocationID", Convert.ToInt32(ddltowerandblock.SelectedValue.ToString()));

            if (dt.Rows.Count > 0)
            {
                gvEmployeeAccomodation.DataSource = dt;
                Common.gridcolor2(gvEmployeeAccomodation);


                DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

                gvEmployeeAccomodation.Columns.Add(btn2);
                btn2.HeaderText = "Add/View";
                btn2.Text = "Add/View";
                btn2.Name = "btnAdd";
                btn2.Width = 90;
                btn2.UseColumnTextForButtonValue = true;

            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            PNLACCOMODATION.Visible = false;
        }

        private void gvEmployeeAccomodation_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvEmployeeAccomodation.Columns["btnAdd"].Index && e.RowIndex >= 0)
            {
                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
                DataTable dt = new DataTable();
                DataTable dt1 = new DataTable();
                GVACCOMODATIONLIST.DataSource = dt;
                Int32 _Rid = 0;
                _Rid = Convert.ToInt32(gvEmployeeAccomodation["rid", e.RowIndex].Value.ToString());
                lblsublocationid.Text = _Rid.ToString();

                dt = bal.GetLocationwithCapacitybyMainLocationID1("GetsubLocationwithCapacitybyMainLocationID1", Convert.ToInt32(_Rid));
                dt1 = bal.GetLocationwithCapacitybyMainLocationID("GetCountEmployeeAccomodationSublocationbyid", Convert.ToInt32(_Rid));
                if (dt.Rows.Count > 0)
                {
                    PNLACCOMODATION.Visible = true;
                    lblspace.Text = dt.Rows[0]["capacity"].ToString();
                    lblfreespace.Text = dt.Rows[0]["Free Space"].ToString();
                    lblallocatedspace.Text = dt.Rows[0]["Allocated Space"].ToString();


                    GVACCOMODATIONLIST.DataSource = dt1; Common.gridcolor2(GVACCOMODATIONLIST);
                }

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Add Employee Accomodation Allocation List
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER objmaster = new HR_BO_ADD_MASTER();
            if (txtempid.Text != "")
            {
                if ((Convert.ToInt32(lblfreespace.Text) > 0))
                {
                    objmaster.Sublocatinid = Convert.ToInt32(lblsublocationid.Text.Trim());
                    objmaster.EmpId = Convert.ToInt32(txtempid.Text.Trim());
                    objmaster.IsActive = true;
                    objmaster.Regid = Common.UserID;

                    try
                    {
                        bal.Insert_AccomodationEmployee("Insert_AccomodationEmployee", objmaster);
                        txtempid.Text = "";
                        MessageBox.Show("Data Entered Successfully...!");
                        PNLACCOMODATION.Visible = false;
                        btnSublocation.PerformClick();
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }

                else
                {
                    MessageBox.Show("NOT ALLOWED TO ALLOCATE EMPLOYEE , NO SPACE AVAILABLE...");
                    txtempid.Focus();
                }
            }
            else
            {
                MessageBox.Show("Please Enter Employee ID");
                txtempid.Focus();
            }
        }

        private void ddlMainLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            bind_SubLocation();
        }

        private void ddltowerandblock_SelectedIndexChanged(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            gvEmployeeAccomodation.DataSource = dt;
            if (ddltowerandblock.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = bal.GetDetailsOfAccomodation("GetDetailsOfAccomodation", Convert.ToInt32(ddltowerandblock.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    gvEmployeeAccomodation.DataSource = dt;
                    Common.gridcolor2(gvEmployeeAccomodation);

                }
            }
        }
    }
}
