using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Master.Kandla
{
    public partial class EmployeeProfessionalTax : Form
    {
        public EmployeeProfessionalTax()
        {
            InitializeComponent();
        }

        private void EmployeeProfessionalTax_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            _txtSalaryFrom.Focus(); GetProfessionalTaxSlabList();
        }
        public void GetProfessionalTaxSlabList()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetDisplinaryList_Report("GetProfessionalTaxSlabList");
            gvTax.DataSource = dt;
            Common.gridcolor2(gvTax);
            gvTax.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvTax.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            //Insert_EmployeeProfessonalTax
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            try
            {
                bal.Insert_EmployeeProfessonalTax("Insert_EmployeeProfessonalTax", Common.factoryid, Common.UserID, Convert.ToDecimal(_txtSalaryFrom.Text.Trim()), Convert.ToDecimal(_txtSalaryRangeTo.Text.Trim()), Convert.ToDecimal(_TxtRate.Text.Trim()));
                _txtSalaryFrom.Text = "0";
                _txtSalaryRangeTo.Text = "0";
                _TxtRate.Text = "0";
                _txtSalaryFrom.Focus();
                GetProfessionalTaxSlabList();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);

            }
        }
    }
}
