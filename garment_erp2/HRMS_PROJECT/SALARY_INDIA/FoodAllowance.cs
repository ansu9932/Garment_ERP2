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
    public partial class FoodAllowance : Form
    {
        public FoodAllowance()
        {
            InitializeComponent();
        }
        private void Bind_AllEmployeeList()
        {
            HR_BAL_ADD_EMPLOYEE bal = new global::HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); GvEmpList.DataSource = dt;
            dt = bal.GetAllEmployeeList("GetAllEmployeeList");
            if (dt.Rows.Count > 0)
            {
                GvEmpList.DataSource = dt;
                Common.gridcolor2(GvEmpList);
            }
            for (int j = DateTime.Now.Year - 1; j <= DateTime.Now.Year; j++)
            {
                ddlYear.Items.Add(j.ToString());
            }
        }
        private void FoodAllowance_Load(object sender, EventArgs e)
        {
            Bind_AllEmployeeList();
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnSublocation_Click(object sender, EventArgs e)
        {
            //Insert_FoodAllowanceslip
            HR_BAL_ADD_EMPLOYEE bal = new global::HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            Int32 _Lessmonth = 0;
            _Lessmonth = Convert.ToInt32(_txtAddMonth.Text);
            _txtMonth.Text = Common.GETMONTHS1(Convert.ToString(DateTime.Now.Month - Convert.ToInt32(_Lessmonth)));

            foreach (DataGridViewRow dr in GvEmpList.Rows)
            {
                Int32 _empid = Convert.ToInt32(dr.Cells["empid"].Value.ToString());
                decimal _amt = Convert.ToDecimal(dr.Cells["amount"].Value.ToString());
                string _empname = Convert.ToString(dr.Cells["empname"].Value.ToString());

                if (_amt <= 0)
                {
                    MessageBox.Show("DEAR " + Common.Username1 + " PLEASE CHECK EMPID #" + _empid.ToString() + " EMP NAME #" + _empname.ToString() + " SALARY PROFILE NOT CREATED..!");
                    return;
                }
            }

            dt = bal.CheckFoodAllowanceCreateOrNot("CheckFoodAllowanceCreateOrNot", (DateTime.Now.Month - Convert.ToInt32(_Lessmonth)), ddlYear.Text.Trim().ToString());
            if (dt.Rows.Count <= 0)
            {
                foreach (DataGridViewRow dr in GvEmpList.Rows)
                {
                    try
                    {
                        bal.Insert_FoodAllowanceslip("Insert_FoodAllowanceslip",
                            Common.factoryid, Convert.ToInt32(dr.Cells["empid"].Value.ToString()),
                            Common.UserID, 0, "NEED TO CONFIRME", (DateTime.Now.Month - Convert.ToInt32(_Lessmonth)), ddlYear.Text.Trim().ToString(), "");


                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
                string a = string.Empty;
                a = Common.GETMONTHS1((DateTime.Now.Month - Convert.ToInt32(_Lessmonth)).ToString()) + "/" + ddlYear.Text.Trim().ToString() + "";
                MessageBox.Show(a + " FOOD ALLOWANCE CREATED..!");
                payroll.CreateFoodsAllowance A = new payroll.CreateFoodsAllowance();
                A.Show(); this.Close();

            }
            else
            {
                string a = string.Empty;
                a = Common.GETMONTHS1((DateTime.Now.Month - Convert.ToInt32(_Lessmonth)).ToString()) + "/" + ddlYear.Text.Trim().ToString() + " ALREADY REGISTER...PLEASE CHECK REPORT..";
                MessageBox.Show("NOT ALLOWED TO CREATE AGAIN... ");
                payroll.CreateFoodsAllowance A = new payroll.CreateFoodsAllowance();
                A.Show(); this.Close();

            }
        }

        private void GvEmpList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void ddlfactoryname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void _txtAddMonth_TextChanged(object sender, EventArgs e)
        {
            Int32 _Lessmonth = 0;
            _Lessmonth = Convert.ToInt32(_txtAddMonth.Text);
            _txtMonth.Text = Common.GETMONTHS1(Convert.ToString(DateTime.Now.Month - Convert.ToInt32(_Lessmonth)));

        }
    }
}
