using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Employee
{
    public partial class EmployeeWorkForceReport : Form
    {
        public EmployeeWorkForceReport()
        {
            InitializeComponent();
        }

        private void EmployeeWorkForceReport_Load(object sender, EventArgs e)
        {
            bind_MainCategory(); bind_Designationbycid();
            GetCountCategoryWiseDetails();
            GetCountDesignationWiseDetails();

            this.WindowState = FormWindowState.Maximized;
        }

        private void GetCountDesignationWiseDetails()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetEmployeeList("GetCountDesignationWiseDetails");
            if (dt.Rows.Count > 0)
            {
                gvDesignationList.DataSource = dt; Common.gridcolor2(gvDesignationList);

            }
        }

        private void GetCountCategoryWiseDetails()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetEmployeeList("GetCountCategoryWiseDetails");
            if (dt.Rows.Count > 0)
            {
                gvDeptList.DataSource = dt; Common.gridcolor2(gvDeptList);

            }
        }

        private void bind_MainCategory()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCategroyWiseDesignation("GetCategroyWiseDesignation");
            if (dt.Rows.Count > 0)
            {
                ddlMainLocation.DataSource = dt;
                ddlMainLocation.DisplayMember = "Categoryname";
                ddlMainLocation.ValueMember = "cid";

            }
        }
        private void bind_Designationbycid()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetDesignationListbycid("GetDesignationListbycid", Convert.ToInt32(ddlMainLocation.SelectedValue.ToString()));
            if (dt.Rows.Count > 0)
            {
                ddlsublocation.DataSource = dt;
                ddlsublocation.DisplayMember = "DesignationName";
                ddlsublocation.ValueMember = "desid";

            }
        }

        private void ddlMainLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMainLocation.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                bind_Designationbycid();
            }
        }

        private void btnSublocation_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); GvEmpList.DataSource = dt;
                
            dt = balemp.GetViewDesignationWiseDetails("GetViewDesignationWiseDetails", Convert.ToInt32(ddlsublocation.SelectedValue.ToString()));
            if (dt.Rows.Count > 0)
            {
                GvEmpList.DataSource = dt;
                Common.gridcolor2(GvEmpList);

            }
        }

        private void gvDesignationList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GvEmpList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvDeptList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
