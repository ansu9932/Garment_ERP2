using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.SALARY_INDIA
{
    public partial class EmployeeSalaryReport : Form
    {
        public EmployeeSalaryReport()
        {
            InitializeComponent();
        }

        private void EmployeeSalaryReport_Load(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetAllEmployeeList("GetMonthAndYearOnlySalary");
            if(dt.Rows.Count > 0)
            {
                ddlMonthYear.DataSource = dt;
                ddlMonthYear.DisplayMember = "monthyear";
                ddlMonthYear.ValueMember = "monthyear";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //GetEmployeeSalaryPrintbyMonthYear

            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvEmpRepo.DataSource = dt;

            dt = bal.GetEmployeeSalaryPrintbyMonthYear("GetEmployeeSalaryPrintbyMonthYear",ddlMonthYear.Text.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                gvEmpRepo.DataSource = dt;
                Common.gridcolor2(gvEmpRepo);
                gvEmpRepo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpRepo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dtprint = new DataTable();
            dtprint = bal.GetEmployeeSalaryPrintbyMonthYear("GetEmployeeSalaryPrintbyMonthYear", ddlMonthYear.Text.Trim().ToUpper());
            if (dtprint.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report_HR_SalaryReport("SALARYSHEET - Copy", "rpt", dtprint, "L");
                
                r.Show();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //GetEmployeeSalaryPrintbyDesignationwise
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dtprint = new DataTable();
            dtprint = bal.GetAllEmployeeList("GetEmployeeSalaryPrintbyDesignationwise");
            if (dtprint.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report_HR_SalaryReport("GetEmployeeSalaryPrintbyDesignationwise", "rpt", dtprint, "L");

                r.Show();
            }
        }
    }
}
