using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.SALARY_INDIA
{
    public partial class SALARYSHEET_ACCOUNT : Form
    {

        public SALARYSHEET_ACCOUNT()
        {
            InitializeComponent();
        }

        private void V_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ClearAll();
                GetSalaryProfileRateListbyempid();
                GetAdvanceAmountbyEmpID();
                GetEmployeeTTLWorkingHr();
                GetPeachRateAmtbyEmpID();

                MemoryStream stream = new MemoryStream();
                stream = Common.GetEmployeeImage(Convert.ToInt32(txtempid.Text.Trim()));
                if (Convert.ToInt64(stream.Length.ToString()) > 0)
                {
                    pbemp.Image = null;
                    pbemp.Image = Image.FromStream(stream);
                }
            }
        }
        public void GetEmployeeTTLWorkingHr()
        {

            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            Int32 _Month = DateTime.Now.Month - 1;
            Int32 _Year = DateTime.Now.Year;
            dt = bal.GetTTLHoursByEmployeeID("GetTTLHoursByEmployeeID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid, _Month, _Year);
            if (dt.Rows.Count > 0)
            {

                _TTLHOURS.Text = dt.Rows[0]["Basic Hours"].ToString();
                _TXTOTHOURS.Text = dt.Rows[0]["Over Time Hours"].ToString();

            }
        }
        public void GetPeachRateAmtbyEmpID()
        {

            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            Int32 _Month = DateTime.Now.Month - 1;
            Int32 _Year = DateTime.Now.Year;
            decimal _peachamt = decimal.Zero;
            dt = bal.GetTTLHoursByEmployeeID("GetPeachRateAmtbyEmpID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid, _Month, _Year);
            if (dt.Rows.Count > 0)
            {

                _peachamt = Convert.ToDecimal(dt.Rows[0][0].ToString());
            }
            _TXTPEACERATEAMT.Text = _peachamt.ToString();
        }
        public void ClearAll()
        {
            _txtBasicSalary.Text = "0";
            _txtProfessionalTax.Text = "0";
            _TXTTDSAMT.Text = "0";
            _TTLHOURS.Text = "0";
            _TXTADVANCEAMT.Text = "0";
            _TXTADVANCEAMT.Text = "0";
            _TXTRATE.Text = "0";
            _TXTPEACERATEAMT.Text = "0";
            _TXTINCENTIVEAMT.Text = "0";
            _TXTOTRATE.Text = "0";
            _TXTADVANCEAMT.Text = "0";
            _TXTPFAMT.Text = "0";
            _TXTGROSSAMT.Text = "0";
            _TXTOTAMT.Text = "0";
            _txtnetamt.Text = "0";
            _txtroundoff.Text = "0";


        }
        public void GetAdvanceAmountbyEmpID()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetAdvanceAmountbyEmpID("GetAdvanceAmountbyEmpID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
            if (dt.Rows.Count > 0)
            {
                _TXTADVANCEAMT.Text = dt.Rows[0][0].ToString();
                lblBalAdvance.Text = dt.Rows[0][0].ToString();
            }
        }
        public void GetSalaryProfileRateListbyempid()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.CheckSalaryProfileRateListbyempid("GetSalaryProfileRateListbyempid", Convert.ToInt32(txtempid.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                txtempname.Text = dt.Rows[0]["empname"].ToString();
                _txtoperationname.Text = dt.Rows[0]["operationname"].ToString();
                _txtdesignation.Text = dt.Rows[0]["designationname"].ToString();
                _txtBasicSalary.Text = dt.Rows[0]["BasicSalary"].ToString();
                _TXTRATE.Text = dt.Rows[0]["rate"].ToString();
                _txtfcyname.Text = dt.Rows[0]["factoryname"].ToString();
                _TXTSALARYFIX.Text = dt.Rows[0]["SALARY STATUS"].ToString();
                _TXTOTRATE.Text = (Convert.ToDecimal((dt.Rows[0]["rate"].ToString())) * 2).ToString();

                EmployeeSalary();
            }
        }

        private void SALARYSHEET_ACCOUNT_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            txtempid.Focus();
            string monthyear= Common.GETMONTHS1(Convert.ToString(DateTime.Now.Month-1)).ToString() + "/" + DateTime.Now.Year.ToString();
            _TXTMONTHANDYEAR.Text = monthyear.ToString();
        }
        public void ClearAllEmployee()
        {

            _txtBasicSalary.Text = "0";
            _txtProfessionalTax.Text = "0";
            _TXTTDSAMT.Text = "0";
            _TTLHOURS.Text = "0";
            _TXTADVANCEAMT.Text = "0";
            _TXTADVANCEAMT.Text = "0";
            _TXTRATE.Text = "0";
            _TXTPEACERATEAMT.Text = "0";
            _TXTINCENTIVEAMT.Text = "0";
            _TXTOTHOURS.Text = "0";
            _TXTOTRATE.Text = "0";
            _TXTADVANCEAMT.Text = "0";
            _TXTPFAMT.Text = "0";
            _TXTGROSSAMT.Text = "0";
            _TXTOTAMT.Text = "0";
            _txtnetamt.Text = "0";
            _txtroundoff.Text = "0";
            txtempname.Text = "";
            _txtoperationname.Text = "";
            _txtProfessionalTax.Text = "0";
            _txtdesignation.Text = "";
            _txtfcyname.Text = "";
            _TXTSALARYFIX.Text = "";
            txtempid.Text = ""; txtempid.Focus();
        }
        public void EmployeeSalary()
        {

            if (_txtBasicSalary.Text == "")
            {
                _txtBasicSalary.Text = "0";
            }

            if (_txtProfessionalTax.Text == "")
            {
                _txtProfessionalTax.Text = "0";
            }
            if (_TXTTDSAMT.Text == "")
            {
                _TXTTDSAMT.Text = "0";
            }
            if (_TTLHOURS.Text == "")
            {
                _TTLHOURS.Text = "0";
            }

            if (_TXTADVANCEAMT.Text == "")
            {
                _TXTADVANCEAMT.Text = "0";
            }
            if (_TTLHOURS.Text == "")
            {
                _TXTADVANCEAMT.Text = "0";
            }
            if (_TXTRATE.Text == "")
            {
                _TXTRATE.Text = "0";
            }
            if (_TXTPEACERATEAMT.Text == "")
            {
                _TXTPEACERATEAMT.Text = "0";
            }
            if (_TXTINCENTIVEAMT.Text == "")
            {
                _TXTINCENTIVEAMT.Text = "0";
            }
            if (_TXTOTHOURS.Text == "")
            {
                _TXTOTHOURS.Text = "0";
            }
            if (_TXTOTRATE.Text == "")
            {
                _TXTOTRATE.Text = "0";
            }
            if (_TXTADVANCEAMT.Text == "")
            {
                _TXTADVANCEAMT.Text = "0";
            }
            if (_TXTPFAMT.Text == "")
            {
                _TXTPFAMT.Text = "0";
            }
            if (_TXTGROSSAMT.Text == "")
            {
                _TXTGROSSAMT.Text = "0";
            }

            if (_TXTOTAMT.Text == "")
            {
                _TXTOTAMT.Text = "0";
            }

            if (_txtnetamt.Text == "")
            {
                _txtnetamt.Text = "0";
            }

            if (_txtroundoff.Text == "")
            {
                _txtroundoff.Text = "0";
            }



            decimal _GrossAmt = decimal.Zero;
            decimal _NetAmt = decimal.Zero;
            decimal _TTLAMT = decimal.Zero;
            decimal _TTLAMT_oT = decimal.Zero;

            _GrossAmt = Convert.ToDecimal(Convert.ToDecimal(_txtBasicSalary.Text.Trim()));

            _GrossAmt = _GrossAmt + Convert.ToDecimal(_TXTRATE.Text.Trim()) * Convert.ToDecimal(_TTLHOURS.Text.Trim());
            _GrossAmt = Convert.ToDecimal(_GrossAmt + Convert.ToDecimal(_TXTPEACERATEAMT.Text.Trim()));
            _GrossAmt = Convert.ToDecimal(_GrossAmt + Convert.ToDecimal(_TXTINCENTIVEAMT.Text.Trim()));
            _TTLAMT_oT = Convert.ToDecimal(_TXTOTRATE.Text.Trim()) * Convert.ToDecimal(_TXTOTHOURS.Text.Trim());
            _TXTOTAMT.Text = _TTLAMT_oT.ToString();

            _GrossAmt = Convert.ToDecimal(_GrossAmt + Convert.ToDecimal(_TXTOTAMT.Text.Trim()));
            _TXTGROSSAMT.Text = _GrossAmt.ToString();

            if (_TXTSALARYFIX.Text.Trim().ToUpper() == "FIX")
            {
                _NetAmt = Convert.ToDecimal(_GrossAmt - Convert.ToDecimal(GetProfessionalTaxSlabListbyamt(_GrossAmt)));
                _NetAmt = Convert.ToDecimal(Convert.ToDecimal(_NetAmt) - Convert.ToDecimal(_TXTADVANCEAMT.Text.Trim()));
                _NetAmt = Convert.ToDecimal(_NetAmt - Convert.ToDecimal(_TXTPFAMT.Text.Trim()));
                _NetAmt = Convert.ToDecimal(_NetAmt - Convert.ToDecimal(_TXTTDSAMT.Text.Trim()));
            }
            else if (_TXTSALARYFIX.Text.Trim().ToUpper() == "RATE")
            {
                _NetAmt = Convert.ToDecimal(_GrossAmt - Convert.ToDecimal(GetProfessionalTaxSlabListbyamt(_GrossAmt)));
                _NetAmt = Convert.ToDecimal(Convert.ToDecimal(_NetAmt) - Convert.ToDecimal(_TXTADVANCEAMT.Text.Trim()));
                _NetAmt = Convert.ToDecimal(_NetAmt - Convert.ToDecimal(_TXTPFAMT.Text.Trim()));
                _NetAmt = Convert.ToDecimal(_NetAmt - Convert.ToDecimal(_TXTTDSAMT.Text.Trim()));


            }


            //_NetAmt = GetProfessionalTaxSlabListbyamt(_NetAmt);

            _txtnetamt.Text = _NetAmt.ToString();
            _txtroundoff.Text = Math.Round(_NetAmt).ToString();
            RS_N2W1 RS = new global::RS_N2W1();
            _txtAmtinword.Text = RS.changeCurrencyToWords_INR(Convert.ToDouble(_NetAmt)).ToUpper();


        }
        public decimal GetProfessionalTaxSlabListbyamt(decimal _SalaryAmt)
        {
            decimal _taxrate = decimal.Zero;
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetProfessionalTaxSlabListbyamt("GetProfessionalTaxSlabListbyamt", Convert.ToDecimal(_SalaryAmt));
            if (dt.Rows.Count > 0)
            {
                _taxrate = Convert.ToDecimal(dt.Rows[0]["TaxRate"].ToString());
                _txtProfessionalTax.Text = Convert.ToString(dt.Rows[0]["TaxRate"].ToString());

            }
            return _taxrate;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            //ADD EMPLOYEE SALARY
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();

            DataTable CheckSalary = new DataTable();
            CheckSalary = bal.checksalarymonthwiseexistornot("checksalarymonthwiseexistornot", Convert.ToInt32(txtempid.Text.Trim()),_TXTMONTHANDYEAR.Text.Trim());
            if (CheckSalary.Rows.Count <= 0)
            {


                try
                {
                    bal.InsertEmployeeSalarySheet("InsertEmployeeSalarySheet", Common.factoryid, Common.UserID, DateTime.Now, "", Convert.ToInt32(txtempid.Text.Trim()),
                        Convert.ToDecimal(_txtBasicSalary.Text.Trim()), Convert.ToDecimal(_TTLHOURS.Text.Trim()), Convert.ToDecimal(_TXTRATE.Text.Trim()),
                        Convert.ToDecimal(_TXTPEACERATEAMT.Text.Trim()), Convert.ToDecimal(_TXTINCENTIVEAMT.Text.Trim()), Convert.ToDecimal(_txtProfessionalTax.Text.Trim())
                        , Convert.ToDecimal(_TXTOTHOURS.Text.Trim()), Convert.ToDecimal(_TXTOTRATE.Text.Trim()), Convert.ToDecimal(_TXTADVANCEAMT.Text.Trim()),
                        Convert.ToDecimal(_TXTPFAMT.Text.Trim()), Convert.ToDecimal(_TXTTDSAMT.Text.Trim()), Convert.ToDecimal(_TXTGROSSAMT.Text.Trim())
                        , Convert.ToDecimal(_TXTOTAMT.Text.Trim()), Convert.ToDecimal(_txtnetamt.Text.Trim()), Convert.ToDecimal(_txtroundoff.Text.Trim()),
                        Convert.ToString(_txtAmtinword.Text.Trim().ToUpper()));


                    //Insert_EmployeeLoanAmount
                    bal = new HR_BAL_ADD_EMPLOYEE();
                    DataTable dt = new DataTable();
                    string _month = string.Empty;
                    string _year = string.Empty;
                    _year = Common.GETYEAR(DateTime.Now);
                    _month = Common.GETMONTHS1((DateTime.Now.Month.ToString())).ToString();
                    string _MonthYear = string.Empty;
                    _MonthYear = _month + "/" + _year;

                    //getfirstadvanceloanbyempid
                    DataTable GetAdvance = new DataTable();
                    GetAdvance = bal.GetAdvanceLoanListBYEMPID("getfirstadvanceloanbyempid", Convert.ToInt32(txtempid.Text.Trim()));
                    if (GetAdvance.Rows.Count > 0)
                    {

                        string _AdvanceTakenDate = string.Empty;
                        _AdvanceTakenDate = DateTime.Now.ToString(); //dtpAdvanceTakenDate.Text.Trim();

                        string _loantype = string.Empty;
                        _loantype = "Salary Deduction " + _MonthYear.ToString();
                        decimal _baladvance = decimal.Zero;
                        _baladvance = Convert.ToDecimal(GetAdvance.Rows[0]["DebitAdvanceAmount"].ToString());
                        _baladvance = _baladvance - Convert.ToDecimal(_TXTADVANCEAMT.Text.Trim());
                        try
                        {
                            bal.Insert_EmployeeLoanAmount("Insert_EmployeeLoanAmount", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid, Common.UserID, Convert.ToDecimal(_TXTADVANCEAMT.Text.Trim()), Convert.ToDecimal(_baladvance), _loantype, _MonthYear, _AdvanceTakenDate);
                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                        }
                    }

                    bind_Salary(Convert.ToInt32(txtempid.Text.Trim()));
                    MessageBox.Show(txtempid.Text.Trim() + " Selected Employee Salary Sheet Create Successfully...!");
                    bal = new global::HR_BAL_ADD_EMPLOYEE();
                    DataTable dtprint = new DataTable();
                    dtprint = bal.GetEmployeeSalaryPrintbyID("GetEmployeeSalaryPrintbyID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);

                    if (dtprint.Rows.Count > 0)
                    {

                        rptViewer r = new rptViewer();
                        r.View_Report_HR_SalaryReport("SALARYSHEET", "rpt", dtprint, "L");
                        //r.View_Report_HR("demoimage", "rpt", dt, "P");
                        r.Show();
                    }
                    ClearAllEmployee();

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
            else
            {
                MessageBox.Show("SELECTED EMPLOYEE ID THIS MONTH SALARY ALRDY CREATED...!, PLEASE CHECK DETAILS...");
                txtempid.Focus();
            }
        }

        private void bind_Salary(Int32 _Empid)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            GvSalarySheet.DataSource = dt; dt = bal.GetSalarySheetbyMonthAndYear("GetSalarySheetbyMonthAndYear", _Empid, Common.factoryid);
            GvSalarySheet.DataSource = dt;
            Common.gridcolor2(GvSalarySheet);
        }

        private void _TTLHOURS_TextChanged(object sender, EventArgs e)
        {
            EmployeeSalary();
        }

        private void _TXTPEACERATEAMT_TextChanged(object sender, EventArgs e)
        {
            EmployeeSalary();
        }

        private void _TXTINCENTIVEAMT_TextChanged(object sender, EventArgs e)
        {
            EmployeeSalary();
        }

        private void _TXTADVANCEAMT_TextChanged(object sender, EventArgs e)
        {
            EmployeeSalary();
        }

        private void _TXTPFAMT_TextChanged(object sender, EventArgs e)
        {
            EmployeeSalary();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            EmployeeSalary();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            EmployeeSalary();
        }

        private void _TXTOTHOURS_TextChanged(object sender, EventArgs e)
        {
            EmployeeSalary();
        }

        private void _TXTADVANCEAMT_Leave(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(_TXTADVANCEAMT.Text.Trim()) > Convert.ToDecimal(lblBalAdvance.Text.Trim()))
            {
                MessageBox.Show("NOT ALLOWED  TO MENTION MORE THEN ADVANCE AMT");
                _TXTADVANCEAMT.Focus();
            }
        }

        private void _TXTOTRATE_TextChanged(object sender, EventArgs e)
        {

        }

        private void _TXTTDSAMT_TextChanged(object sender, EventArgs e)
        {
            EmployeeSalary();
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void _txtProfessionalTax_TextChanged(object sender, EventArgs e)
        {
            EmployeeSalary();
        }

        private void _TXTOTAMT_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
