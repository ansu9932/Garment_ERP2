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
    public partial class EmployeeDesignation : Form
    {
        public EmployeeDesignation()
        {
            InitializeComponent();
        }

        private void btnAddCountry_Click(object sender, EventArgs e)
        {
            //Insert_CategorywiseDesgnation
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();

            obj.Categoryname = txtDeptName.Text.Trim().ToUpper();
            obj.IsActive = true;
            obj.Datetime = DateTime.Now;
            try
            {
                bal.Insert_CategorywiseDesgnation("Insert_CategorywiseDesgnation", obj);
                bind_MainCategory();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void bind_MainCategory()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCategroyWiseDesignation("GetCategroyWiseDesignation");
            if (dt.Rows.Count > 0)
            {
                gvMainLocation.DataSource = dt;
                Common.gridcolor2(gvMainLocation);

                gvMainLocation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                ddlMainLocation.DataSource = dt;
                ddlMainLocation.DisplayMember = "Categoryname";
                ddlMainLocation.ValueMember = "cid";

                ddldept.DataSource = dt;
                ddldept.DisplayMember = "Categoryname";
                ddldept.ValueMember = "cid";


            }
        }

        private void EmployeeDesignation_Load(object sender, EventArgs e)
        {
            bind_MainCategory(); bind_Designationbycid();
            GetDesignationwiseOperationlist();
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var all = (from x in context.HREmployeeSectionLists
                       where x.isactive == true
                       orderby x.sectionname ascending
                       select x).ToList();
            if (all.Count() > 0)
            {
                gvSection.DataSource = all;
                Common.gridcolor2(gvSection);
            }
            this.WindowState = FormWindowState.Maximized;
        }

        private void ddlMainLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMainLocation.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                bind_Designationbycid();
            }
        }

        private void bind_Designationbycid1()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetDesignationListbycid("GetDesignationListbycid", Convert.ToInt32(ddldept.SelectedValue.ToString()));
            if (dt.Rows.Count > 0)
            {
                gvDesignationList.DataSource = dt;
                Common.gridcolor2(gvDesignationList);
                ddldes.DataSource = dt;
                ddldes.DisplayMember = "designationname";
                ddldes.ValueMember = "desid";
            }
        }
        private void bind_Designationbycid()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetDesignationListbycid("GetDesignationListbycid", Convert.ToInt32(ddlMainLocation.SelectedValue.ToString()));
            if (dt.Rows.Count > 0)
            {
                gvDesignationList.DataSource = dt;
                Common.gridcolor2(gvDesignationList);
                ddldes.DataSource = dt;
                ddldes.DisplayMember = "designationname";
                ddldes.ValueMember = "desid";
            }
        }

        private void btnAddSave_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            obj.Designationname = txtDesignation.Text.Trim().ToUpper();
            obj.Cid = Convert.ToInt32(ddlMainLocation.SelectedValue.ToString());
            try
            {
                bal.Insert_Designation("Insert_Designation", obj);
                bind_Designationbycid();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void btnsaveexp_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();

            obj.Operationname = txtoperationname.Text.Trim().ToUpper();
            obj.Desid = Convert.ToInt32(ddldes.SelectedValue.ToString());
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            obj.Regid = Common.UserID;


            try
            {
                bal.Insert_DesignationwiseOperation("Insert_DesignationwiseOperation", obj);
                GetDesignationwiseOperationlist();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void GetDesignationwiseOperationlist()
        {
            //GetDesignationwiseExperiencename
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.bind_username("GetDesignationwiseOperationlist");
            dataGridView1.DataSource = dt;
            Common.gridcolor2(dataGridView1);
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void ddldept_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddldept.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                bind_Designationbycid1(); GetDesignationwiseOperationlist();
            }
        }

        private void btnSection_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            App_Code.HREmployeeSectionList section = new App_Code.HREmployeeSectionList()
            {
                entrydatetime = DateTime.Now,
                isactive = true,
                regid = Common.UserID,
                sectionname = _TXTsECTION.Text.Trim().ToUpper(),
            };
            context.HREmployeeSectionLists.InsertOnSubmit(section);
            context.SubmitChanges();
            _TXTsECTION.Text = ""; _TXTsECTION.Focus();
             var all = (from x in context.HREmployeeSectionLists
                       where x.isactive == true
                       select x).ToList();
            if (all.Count() > 0)
            {
                gvSection.DataSource = all;
                Common.gridcolor2(gvSection);
                gvSection.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
        }

        private void gvMainLocation_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvDesignationList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvSection_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void _TXTsECTION_TextChanged(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.SearchEmployeeSection("SearchEmployeeSection",_TXTsECTION.Text.Trim());
            gvSection.DataSource = dt;
            Common.gridcolor2(gvSection);
            gvSection.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void txtoperationname_TextChanged(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.SearchEmployeeSection("SearchEmployeeOperationname", txtoperationname.Text.Trim());
            dataGridView1.DataSource = dt;
            Common.gridcolor2(dataGridView1);
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

        }

        private void txtDesignation_TextChanged(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.SearchEmployeeSection("SearchEmployeeDesig", txtDesignation.Text.Trim());
            gvDesignationList.DataSource = dt;
            Common.gridcolor2(gvDesignationList);
            gvDesignationList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void txtDeptName_TextChanged(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.SearchEmployeeSection("SearchEmployeeCtg", txtDeptName.Text.Trim());
            gvMainLocation.DataSource = dt;
            Common.gridcolor2(gvMainLocation);
            gvMainLocation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }
    }
}
