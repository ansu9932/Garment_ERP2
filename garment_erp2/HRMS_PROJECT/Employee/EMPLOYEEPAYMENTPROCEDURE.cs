using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Employee
{
    public partial class EMPLOYEEPAYMENTPROCEDURE : Form
    {
        public EMPLOYEEPAYMENTPROCEDURE()
        {
            InitializeComponent();
        }

        private void txtempid_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtttlamt_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpto_CloseUp(object sender, EventArgs e)
        {
            TimeSpan ts = new TimeSpan();
            Int32 _noofdays = 0;

            DateTime _to = Convert.ToDateTime(dtpto.Text);
            DateTime _from = Convert.ToDateTime(dtpfrom.Text);
            ts = _to - _from;
            _noofdays = ts.Days;
            txtworkingdays.Text = _noofdays.ToString();
            txtvalue.Text = Convert.ToString(Convert.ToDecimal(txtbasicsalary.Text) / 365);
            txtvalue.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(txtvalue.Text), 4));
            txtttlamt.Text = Convert.ToString(Convert.ToDecimal(txtworkingdays.Text) * Convert.ToDecimal(txtvalue.Text));
            txtGradutiy.Text = Convert.ToString((Convert.ToDecimal(txtbasicsalary.Text) / 30) * Convert.ToDecimal(21.00));
                
            txtttlamt.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(txtttlamt.Text), 2));
            txtttlamt.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(txtttlamt.Text)));
        }

        private void txtbasicsalary_TextChanged(object sender, EventArgs e)
        {
            if (txtbasicsalary.Text != "")
            {
                TimeSpan ts = new TimeSpan();
                Int32 _noofdays = 0;

                DateTime _to = Convert.ToDateTime(dtpto.Text);
                DateTime _from = Convert.ToDateTime(dtpfrom.Text);
                ts = _to - _from;
                _noofdays = ts.Days;
                txtworkingdays.Text = _noofdays.ToString();
                txtvalue.Text = Convert.ToString(Convert.ToDecimal(txtworkingdays.Text) / 365);
                txtvalue.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(txtvalue.Text), 2));
                txtttlamt.Text = Convert.ToString(Convert.ToDecimal(txtbasicsalary.Text) * Convert.ToDecimal(txtvalue.Text));
                txtGradutiy.Text = Convert.ToString(((Convert.ToDecimal(txtbasicsalary.Text) / 30) * Convert.ToDecimal(21.00)) * Convert.ToDecimal(txtvalue.Text));
                txtttlamt.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(txtttlamt.Text), 2));
                txtttlamt.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(txtttlamt.Text)));
                txtGradutiy.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(txtGradutiy.Text)));

            }
        }
        public void retriveimage_db1(Int32 _empid)
        {
            pbemp.Image = null;
            MemoryStream stream = new MemoryStream();
            stream = Common.GetEmployeeImage(_empid);
            if (Convert.ToInt32(stream.Length) > 0)
            {
                pbemp.Image = Image.FromStream(stream);
            }
        }

        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                retriveimage_db1(Convert.ToInt32(txtempid.Text.Trim()));

                bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
                dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
                gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);
                bind_leavesalaryhistry(Convert.ToInt32(txtempid.Text.Trim()));
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Add Leave Salary Histry List
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            try
            {
                bal.InsertLeaveSalaryHistry("InsertLeaveSalaryHistry", Convert.ToInt32(txtempid.Text.Trim()), DateTime.Now, Convert.ToDecimal(txtbasicsalary.Text.Trim()), Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToInt32(txtworkingdays.Text.Trim()), Convert.ToDecimal(txtvalue.Text.Trim()), Convert.ToDecimal(txtttlamt.Text.Trim()), txttallyvoucherno.Text.Trim(), Common.UserID);
                bind_leavesalaryhistry(Convert.ToInt32(txtempid.Text));
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void bind_leavesalaryhistry(int _Empid)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            gvGetPassItemList.DataSource = dt;
            dt = bal.GetLeaveSalaryHistryByEmPID("GetLeaveSalaryHistryByEmPID", _Empid);
            gvGetPassItemList.DataSource = dt; Common.gridcolor2(gvGetPassItemList);

        }

        private void dtpto_ValueChanged(object sender, EventArgs e)
        {
            TimeSpan ts = new TimeSpan();
            Int32 _noofdays = 0;

            DateTime _to = Convert.ToDateTime(dtpto.Text);
            DateTime _from = Convert.ToDateTime(dtpfrom.Text);
            ts = _to - _from;
            _noofdays = ts.Days;
            txtworkingdays.Text = _noofdays.ToString();
            txtvalue.Text = Convert.ToString(Convert.ToDecimal(txtbasicsalary.Text) / 365);
            txtvalue.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(txtvalue.Text), 4));
            txtttlamt.Text = Convert.ToString(Convert.ToDecimal(txtworkingdays.Text) * Convert.ToDecimal(txtvalue.Text));
            txtGradutiy.Text = Convert.ToString((Convert.ToDecimal(txtbasicsalary.Text) / 30) * Convert.ToDecimal(21.00));
            txtttlamt.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(txtttlamt.Text), 2));
            txtttlamt.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(txtttlamt.Text)));
        }
    }
}
