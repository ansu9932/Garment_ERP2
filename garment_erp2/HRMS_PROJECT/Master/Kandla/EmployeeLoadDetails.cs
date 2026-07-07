using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Master.Kandla
{
    public partial class EmployeeLoadDetails : Form
    {
        public EmployeeLoadDetails()
        {
            InitializeComponent();
        }

        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _txtLoanAmount.Text = "0";
                _txtLoanAmount.Text = "0";
                lblttladvance.Text = "0";
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                dt = bal.CheckSalaryProfileRateListbyempid("getfirstadvanceloanbyempid", Convert.ToInt32(txtempid.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    GetAdvanceLoanList();
                    txtempname.Text = dt.Rows[0]["empname"].ToString();
                    lblttladvance.Text = dt.Rows[0]["DebitAdvanceAmount"].ToString();
                    lblttladvance.Text = dt.Rows[0]["DebitAdvanceAmount"].ToString();

                    MemoryStream stream = new MemoryStream();
                    stream = Common.GetEmployeeImage(Convert.ToInt32(txtempid.Text.Trim()));
                    if (Convert.ToInt64(stream.Length.ToString()) > 0)
                    {
                        pbemp.Image = null;

                        pbemp.Image = Image.FromStream(stream);
                    }
                }
            }
        }
        public void GetAdvanceLoanList()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            gvLoanAmount.DataSource = dt;
            dt = bal.GetAdvanceLoanListBYEMPID("GetAdvanceLoanList", Convert.ToInt32(txtempid.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                gvLoanAmount.DataSource = dt;
                Common.gridcolor2(gvLoanAmount);
            }

        }
        private void btnAddLoanAmount_Click(object sender, EventArgs e)
        {
            //Insert_EmployeeLoanAmount
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _month = string.Empty;
            string _year = string.Empty;
            _year = Common.GETYEAR(DateTime.Now);
            _month = Common.GETMONTHS1((DateTime.Now.Month.ToString())).ToString();
            string _MonthYear = string.Empty;
            _MonthYear = _month + "/" + _year;

            string _AdvanceTakenDate = string.Empty;
            _AdvanceTakenDate = dtpAdvanceTakenDate.Text.Trim();
            try
            {
                bal.Insert_EmployeeLoanAmount("Insert_EmployeeLoanAmount", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid, Common.UserID, Convert.ToDecimal(_txtLoanAmount.Text.Trim()), Convert.ToDecimal(_TxtTotalLoanAmount.Text.Trim()), "ADVANCE", _MonthYear, _AdvanceTakenDate);
                GetAdvanceLoanList();

                _txtLoanAmount.Text = "0";
                _txtLoanAmount.Text = "0";
                lblttladvance.Text = "0";
                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable();
                dt = bal.CheckSalaryProfileRateListbyempid("getfirstadvanceloanbyempid", Convert.ToInt32(txtempid.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    txtempname.Text = dt.Rows[0]["empname"].ToString();
                    lblttladvance.Text = dt.Rows[0]["DebitAdvanceAmount"].ToString();
                    lblttladvance.Text = dt.Rows[0]["DebitAdvanceAmount"].ToString();

                    MemoryStream stream = new MemoryStream();
                    stream = Common.GetEmployeeImage(Convert.ToInt32(txtempid.Text.Trim()));
                    if (Convert.ToInt64(stream.Length.ToString()) > 0)
                    {
                        pbemp.Image = null;

                        pbemp.Image = Image.FromStream(stream);
                    }
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void EmployeeLoadDetails_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            txtempid.Focus();
        }

        private void _txtLoanAmount_TextChanged(object sender, EventArgs e)
        {
            _TxtTotalLoanAmount.Text = Convert.ToString(Convert.ToDecimal(lblttladvance.Text) + Convert.ToDecimal(_txtLoanAmount.Text));

        }

        private void _txtLoanAmount_Leave(object sender, EventArgs e)
        {


        }

        private void txtempid_Leave(object sender, EventArgs e)
        {
            _txtLoanAmount.Text = "0";
            _txtLoanAmount.Text = "0";
            lblttladvance.Text = "0";
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            if (txtempid.Text != "") { txtempid.Text = "0"; }

            dt = bal.CheckSalaryProfileRateListbyempid("getfirstadvanceloanbyempid", Convert.ToInt32(txtempid.Text.Trim()));

            if (dt.Rows.Count > 0)
            {
                txtempname.Text = dt.Rows[0]["empname"].ToString();
                lblttladvance.Text = dt.Rows[0]["DebitAdvanceAmount"].ToString();
                lblttladvance.Text = dt.Rows[0]["DebitAdvanceAmount"].ToString();
                GetAdvanceLoanList();
                MemoryStream stream = new MemoryStream();
                stream = Common.GetEmployeeImage(Convert.ToInt32(txtempid.Text.Trim()));
                if (Convert.ToInt64(stream.Length.ToString()) > 0)
                {
                    pbemp.Image = null;

                    pbemp.Image = Image.FromStream(stream);
                }
            }
        }

        private void gvLoanAmount_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
