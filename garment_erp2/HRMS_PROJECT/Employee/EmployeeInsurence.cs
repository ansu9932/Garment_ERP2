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
    public partial class EmployeeInsurence : Form
    {
        public EmployeeInsurence()
        {
            InitializeComponent();
        }
        private void GetDisiplinaryListbyEmpID()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvDisiplinaryAction.DataSource = dt;
            dt = balemp.GetEmployeeListbyEmpID("GetDisplinaryListbyempidOnlyPending", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
            gvDisiplinaryAction.DataSource = dt;
            Common.gridcolor2(gvDisiplinaryAction);
        }
        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
                DataTable dt = new DataTable();
                dt = bal.getApplicatinDetails_InhousebyApplicantID("getApplicatinDetails_InsurancebyApplicantID", Convert.ToInt32(txtempid.Text.Trim()));
                gvEmpList.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);
                }
                GetDisiplinaryListbyEmpID();

            }
        }
        private void CLEAR()
        {
            txtempid.Text = "";
            txtfineamt.Text = "0";
            txtStatement.Text = "";
            ddlInsuranceCompany.Text = "";
            txtempid.Focus();
        }
        private void BIND_DISIPLINARYSUBJECT()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();

            dt = bal.GetMainCtgList("GetDisiplinarySUBJList");
            if (dt.Rows.Count > 0)
            {
                ddlInsuranceCompany.DataSource = dt;
                ddlInsuranceCompany.DisplayMember = "subjectname";
                ddlInsuranceCompany.ValueMember = "disipsubjectid";

            }
        }
        private void bind_insurancecompany()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetInsuranceProfile("GetInsuranceProfile");

            if (dt.Rows.Count > 0)
            {
                ddlInsuranceCompany.DataSource = dt;
                ddlInsuranceCompany.DisplayMember = "insurancecompanyname";
                ddlInsuranceCompany.ValueMember = "insurancecompanyid";
            }
        }
        private void GetInsuranceListbeforearrival()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvDisiplinaryAction.DataSource = dt;
            dt = balemp.GetInsuranceListbeforearrival("GetInsuranceListbeforearrival", Convert.ToInt32(txtempid.Text.Trim()));
            gvDisiplinaryAction.DataSource = dt;
            Common.gridcolor2(gvDisiplinaryAction);
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            //Insert Insurance List
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();

            objemp.InsuranceCompanyID = Convert.ToInt32(ddlInsuranceCompany.SelectedValue.ToString());
            objemp.Empid = Convert.ToInt32(txtempid.Text.Trim());
            objemp.Datetime = DateTime.Now;
            objemp.IsActive = true;
            objemp.Regid = Common.UserID;
            objemp.InsuranceAmount = Convert.ToDecimal(txtfineamt.Text.Trim());
            objemp.PremiumAmount = Convert.ToDecimal(txtpremiumamt.Text.Trim());
            objemp.Currencyid = Convert.ToInt32(ddlcurrency.SelectedValue.ToString());
            objemp.Statement = txtStatement.Text.Trim().ToUpper();
            objemp.Effectivedate = Convert.ToDateTime(dateTimePicker1.Text.Trim());
            try
            {
                balemp.Insert_InsurenceDetails("Insert_InsurenceDetails", objemp);
                GetInsuranceListbeforearrival();
                CLEAR();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
        private void bind_currencyname()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var query1 = (from x in context.currencydetails
                          orderby x.currencyid descending
                          select new
                          {
                              x.currencyid,
                              x.currencyname,
                          }).ToList();

            ddlcurrency.DataSource = query1;
            ddlcurrency.DisplayMember = "currencyname";
            ddlcurrency.ValueMember = "currencyid";
            ddlcurrency.Text = "AED";

            ddlcurrency_premium.DataSource = query1;
            ddlcurrency_premium.DisplayMember = "currencyname";
            ddlcurrency_premium.ValueMember = "currencyid";
            ddlcurrency_premium.Text = "AED";

        }
        private void EmployeeInsurence_Load(object sender, EventArgs e)
        {
            bind_insurancecompany();
            bind_currencyname();

        }

        private void pnlvsaAttHistry_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TXTPASSPORTNUMBER_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
            dt = bal.SearchGetEmployeeListbyPassportNumber("SearchGetEmployeeListbyPassportNumber", TXTPASSPORTNUMBER.Text.Trim().ToUpper());
            dataGridView1.DataSource = dt; Common.gridcolor2(gvEmpList);
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

            dataGridView1.Columns.Add(btn2);
            btn2.HeaderText = "View";
            btn2.Text = "View";
            btn2.Name = "btnView";
            btn2.Width = 90;
            btn2.UseColumnTextForButtonValue = true;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == dataGridView1.Columns["btnView"].Index && e.RowIndex >= 0)
            {
                txtempid.Text = Convert.ToString(dataGridView1["Applicant ID", e.RowIndex].Value.ToString());

                GetInsuranceListbeforearrival();

                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
                DataTable dt = new DataTable();
                dt = bal.getApplicatinDetails_InhousebyApplicantID("getApplicatinDetails_InsurancebyApplicantID", Convert.ToInt32(txtempid.Text.Trim()));
                gvEmpList.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);

                }

            }

        }

        private void dateTimePicker1_CloseUp(object sender, EventArgs e)
        {
            txtexpiredate.Text = Convert.ToString(Convert.ToDateTime(dateTimePicker1.Text).AddMonths(24).ToString("dd/MMM/yyyy"));
            txtexpiredate.ReadOnly = true;
        }
    }
}
