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
    public partial class SALARYSHEET_EURO : Form
    {
        public SALARYSHEET_EURO()
        {
            InitializeComponent();
        }

        private void _txtBasicSalary_TextChanged(object sender, EventArgs e)
        {

        }

        private void _TTLHOURS_TextChanged(object sender, EventArgs e)
        {
            //GetSalaryCalculation();
            if (_txtBasicSalary.Text == "")
            {
                _txtBasicSalary.Text = "0";
            }
            if (_TXTSALARYALLOWANCE.Text == "")
            {
                _TXTSALARYALLOWANCE.Text = "0";
            }
            if (_TXTSALARYEARND.Text == "")
            {
                _TXTSALARYEARND.Text = "0";
            }
            if (_TXTALLOWANCEEARND.Text == "")
            {
                _TXTALLOWANCEEARND.Text = "0";
            }
            if (_TXTOTHOURS.Text == "")
            {
                _TXTOTHOURS.Text = "0";
            }
            if (_TXTNOPAYHOURS.Text == "")
            {
                _TXTNOPAYHOURS.Text = "0";
            }
            if (_TXTTOTALOTHOURS.Text == "")
            {
                _TXTTOTALOTHOURS.Text = "0";
            }
            if (_TXTTOTALOTAMOUNT.Text == "")
            {
                _TXTTOTALOTAMOUNT.Text = "0";
            }
            if (_TXT_TOTALSALARY.Text == "")
            {
                _TXT_TOTALSALARY.Text = "0";
            }
            if (_TXT_FOODALLOWANCE.Text == "")
            {
                _TXT_FOODALLOWANCE.Text = "0";
            }
            if (_TXTMULTELENDATED_ALLOWANCE.Text == "")
            {
                _TXTMULTELENDATED_ALLOWANCE.Text = "0";
            }
            if (_TXTATTENDANCEALLOWANCE.Text == "")
            {
                _TXTATTENDANCEALLOWANCE.Text = "0";
            }
            if (_TXTGROSS.Text == "")
            {
                _TXTGROSS.Text = "0";
            }
            if (_TXTINSURANCE.Text == "")
            {
                _TXTINSURANCE.Text = "0";
            }
            if (_TXTADVANCEAMT.Text == "")
            {
                _TXTADVANCEAMT.Text = "0";
            }
            if (_TXTABSTAINABOVDED.Text == "")
            {
                _TXTABSTAINABOVDED.Text = "0";
            }
            if (_TXTNETPAYABLE.Text == "")
            {
                _TXTNETPAYABLE.Text = "0";
            }
            if (_TXTROUNDOFF.Text == "")
            {
                _TXTROUNDOFF.Text = "0";
            }
            if (_TXTWORKINGDAYS.Text == "")
            {
                _TXTWORKINGDAYS.Text = "0";
            }


            decimal _salaryearnd = decimal.Zero;
            decimal _salaryearnd1 = decimal.Zero;
            _salaryearnd1 = decimal.Round(Convert.ToDecimal(Convert.ToDecimal(_txtBasicSalary.Text.Trim()) / (Convert.ToDecimal(30))), 2);
            _salaryearnd = _salaryearnd1 * Convert.ToDecimal(_TXTWORKINGDAYS.Text.Trim());
            _salaryearnd = decimal.Round(_salaryearnd, 2);

            _TXTSALARYEARND.Text = Convert.ToString(Convert.ToDouble(_salaryearnd).ToString());




            decimal _allowanceearnd = decimal.Zero;
            decimal _allowanceearnd1 = decimal.Zero;
            _allowanceearnd1 = decimal.Round(Convert.ToDecimal(Convert.ToDecimal(_TXTSALARYALLOWANCE.Text.Trim()) / (Convert.ToDecimal(30))), 2);
            _allowanceearnd = _allowanceearnd1 * Convert.ToDecimal(_TXTWORKINGDAYS.Text.Trim());

            _allowanceearnd = decimal.Round(_allowanceearnd, 2);
            _TXTALLOWANCEEARND.Text = Convert.ToString(_allowanceearnd);


        }

        private void _TXT_TOTALSALARY_TextChanged(object sender, EventArgs e)
        {
            GetSalaryCalculation();
        }

        public void GetSalaryCalculation()
        {
            if (_txtBasicSalary.Text == "")
            {
                _txtBasicSalary.Text = "0";
            }
            if (_TXTSALARYALLOWANCE.Text == "")
            {
                _TXTSALARYALLOWANCE.Text = "0";
            }
            if (_TXTSALARYEARND.Text == "")
            {
                _TXTSALARYEARND.Text = "0";
            }
            if (_TXTALLOWANCEEARND.Text == "")
            {
                _TXTALLOWANCEEARND.Text = "0";
            }
            if (_TXTOTHOURS.Text == "")
            {
                _TXTOTHOURS.Text = "0";
            }
            if (_TXTNOPAYHOURS.Text == "")
            {
                _TXTNOPAYHOURS.Text = "0";
            }
            if (_TXTTOTALOTHOURS.Text == "")
            {
                _TXTTOTALOTHOURS.Text = "0";
            }
            if (_TXTTOTALOTAMOUNT.Text == "")
            {
                _TXTTOTALOTAMOUNT.Text = "0";
            }
            if (_TXT_TOTALSALARY.Text == "")
            {
                _TXT_TOTALSALARY.Text = "0";
            }
            if (_TXT_FOODALLOWANCE.Text == "")
            {
                _TXT_FOODALLOWANCE.Text = "0";
            }
            if (_TXTMULTELENDATED_ALLOWANCE.Text == "")
            {
                _TXTMULTELENDATED_ALLOWANCE.Text = "0";
            }
            if (_TXTATTENDANCEALLOWANCE.Text == "")
            {
                _TXTATTENDANCEALLOWANCE.Text = "0";
            }
            if (_TXTGROSS.Text == "")
            {
                _TXTGROSS.Text = "0";
            }
            if (_TXTINSURANCE.Text == "")
            {
                _TXTINSURANCE.Text = "0";
            }
            if (_TXTADVANCEAMT.Text == "")
            {
                _TXTADVANCEAMT.Text = "0";
            }
            if (_TXTABSTAINABOVDED.Text == "")
            {
                _TXTABSTAINABOVDED.Text = "0";
            }
            if (_TXTNETPAYABLE.Text == "")
            {
                _TXTNETPAYABLE.Text = "0";
            }
            if (_TXTROUNDOFF.Text == "")
            {
                _TXTROUNDOFF.Text = "0";
            }
            if (_TXTWORKINGDAYS.Text == "")
            {
                _TXTWORKINGDAYS.Text = "0";
            }


            decimal _salaryearnd = decimal.Zero;
            decimal _salaryearnd1 = decimal.Zero;
            _salaryearnd1 = decimal.Round(Convert.ToDecimal(Convert.ToDecimal(_txtBasicSalary.Text.Trim()) / (Convert.ToDecimal(30))), 2);
            _salaryearnd = _salaryearnd1 * Convert.ToDecimal(_TXTWORKINGDAYS.Text.Trim());
            _salaryearnd = decimal.Round(_salaryearnd, 2);

            _TXTSALARYEARND.Text = Convert.ToString(Convert.ToDouble(_salaryearnd).ToString());




        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //ADD EMPLOYEE SALARY
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            try
            {
                bal.Insert_PayrollMaster("Insert_PayrollMaster", Common.factoryid, Common.UserID, DateTime.Now, "JUNE/2017", Convert.ToInt32(txtempid.Text.Trim())
                    , Convert.ToDecimal(_txtBasicSalary.Text.Trim()), 6, "2017", Convert.ToDecimal(_TXTSALARYALLOWANCE.Text.Trim()), 30,
                    Convert.ToDecimal(_TXTSALARYEARND.Text.Trim()), Convert.ToDecimal(_TXTALLOWANCEEARND.Text.Trim()), Convert.ToDecimal(_TXTOTHOURS.Text.Trim())
                    , Convert.ToDecimal(_TXTNOPAYHOURS.Text.Trim()), Convert.ToDecimal(_TXTTOTALOTHOURS.Text.Trim()), Convert.ToDecimal(_TXTTOTALOTAMOUNT.Text.Trim()), Convert.ToDecimal(_TXTSALARYEARND.Text.Trim())
                    , Convert.ToDecimal(_TXT_FOODALLOWANCE.Text.Trim()), Convert.ToDecimal(_TXTMULTELENDATED_ALLOWANCE.Text.Trim()),
                    Convert.ToDecimal(_TXTATTENDANCEALLOWANCE.Text.Trim()), Convert.ToDecimal(_TXTGROSS.Text.Trim())
                    , Convert.ToDecimal(_TXTINSURANCE.Text.Trim()), Convert.ToDecimal(_TXTADVANCEAMT.Text.Trim()),
                    Convert.ToDecimal(_TXTABSTAINABOVDED.Text.Trim()), Convert.ToDecimal(_TXTNETPAYABLE.Text.Trim()),
                    Convert.ToDecimal(_TXTROUNDOFF.Text.Trim()), Convert.ToString(_txtAmtinword.Text.Trim()), "AED", "OPEN");

                MessageBox.Show(txtempid.Text.Trim() + " Selected Employee JUNE/2017 Salary Sheet Create Successfully...!");
                bal = new global::HR_BAL_ADD_EMPLOYEE();
                DataTable dtprint = new DataTable();
                dtprint = bal.GetEmployeePayrollPrintbyID("GetEmployeePayrollPrintbyID", Convert.ToInt32(txtempid.Text.Trim()));

                if (dtprint.Rows.Count > 0)
                {

                    rptViewer r = new rptViewer();
                    r.View_Report_HR_SalaryReport("SALARYSHEET", "rpt", dtprint, "L");
                    //r.View_Report_HR("demoimage", "rpt", dt, "P");
                    r.Show();
                }

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void _TXTSALARYALLOWANCE_TextChanged(object sender, EventArgs e)
        {
            //GetSalaryCalculation();
        }

        private void _TXTALLOWANCEEARND_TextChanged(object sender, EventArgs e)
        {
            //GetSalaryCalculation();
        }

        private void _TXTSALARYEARND_TextChanged(object sender, EventArgs e)
        {
            //GetSalaryCalculation();
        }

        private void _TXTOTHOURS_TextChanged(object sender, EventArgs e)
        {
            //GetSalaryCalculation();
            if (_txtBasicSalary.Text == "")
            {
                _txtBasicSalary.Text = "0";
            }
            if (_TXTSALARYALLOWANCE.Text == "")
            {
                _TXTSALARYALLOWANCE.Text = "0";
            }
            if (_TXTSALARYEARND.Text == "")
            {
                _TXTSALARYEARND.Text = "0";
            }
            if (_TXTALLOWANCEEARND.Text == "")
            {
                _TXTALLOWANCEEARND.Text = "0";
            }
            if (_TXTOTHOURS.Text == "")
            {
                _TXTOTHOURS.Text = "0";
            }
            if (_TXTNOPAYHOURS.Text == "")
            {
                _TXTNOPAYHOURS.Text = "0";
            }
            if (_TXTTOTALOTHOURS.Text == "")
            {
                _TXTTOTALOTHOURS.Text = "0";
            }
            if (_TXTTOTALOTAMOUNT.Text == "")
            {
                _TXTTOTALOTAMOUNT.Text = "0";
            }
            if (_TXT_TOTALSALARY.Text == "")
            {
                _TXT_TOTALSALARY.Text = "0";
            }
            if (_TXT_FOODALLOWANCE.Text == "")
            {
                _TXT_FOODALLOWANCE.Text = "0";
            }
            if (_TXTMULTELENDATED_ALLOWANCE.Text == "")
            {
                _TXTMULTELENDATED_ALLOWANCE.Text = "0";
            }
            if (_TXTATTENDANCEALLOWANCE.Text == "")
            {
                _TXTATTENDANCEALLOWANCE.Text = "0";
            }
            if (_TXTGROSS.Text == "")
            {
                _TXTGROSS.Text = "0";
            }
            if (_TXTINSURANCE.Text == "")
            {
                _TXTINSURANCE.Text = "0";
            }
            if (_TXTADVANCEAMT.Text == "")
            {
                _TXTADVANCEAMT.Text = "0";
            }
            if (_TXTABSTAINABOVDED.Text == "")
            {
                _TXTABSTAINABOVDED.Text = "0";
            }
            if (_TXTNETPAYABLE.Text == "")
            {
                _TXTNETPAYABLE.Text = "0";
            }
            if (_TXTROUNDOFF.Text == "")
            {
                _TXTROUNDOFF.Text = "0";
            }
            if (_TXTWORKINGDAYS.Text == "")
            {
                _TXTWORKINGDAYS.Text = "0";
            }

            _TXTTOTALOTHOURS.Text = Convert.ToString(Convert.ToDecimal(_TXTOTHOURS.Text.Trim()) - Convert.ToDecimal(_TXTNOPAYHOURS.Text.Trim()));

            decimal _val = decimal.Zero;
            _val = decimal.Round(Convert.ToDecimal(Convert.ToDecimal(_txtBasicSalary.Text.Trim()) / (Convert.ToDecimal(30))), 2);

            decimal _val1 = decimal.Zero;
            _val1 = decimal.Round(_val / Convert.ToDecimal(8), 2);

            _TXTTOTALOTAMOUNT.Text = Convert.ToString(decimal.Round(_val1 * Convert.ToDecimal(1.25), 2));
            _TXTTOTALOTAMOUNT.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXTTOTALOTAMOUNT.Text) * Convert.ToDecimal(_TXTTOTALOTHOURS.Text.Trim()), 2));

            _TXT_TOTALSALARY.Text = Convert.ToString(Convert.ToDecimal(_TXTSALARYEARND.Text.Trim()) + Convert.ToDecimal(_TXTALLOWANCEEARND.Text.Trim()) + Convert.ToDecimal(_TXTTOTALOTAMOUNT.Text.Trim()));

            _TXT_TOTALSALARY.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXT_TOTALSALARY.Text), 2));



        }

        private void _TXTNOPAYHOURS_TextChanged(object sender, EventArgs e)
        {
            if (_txtBasicSalary.Text == "")
            {
                _txtBasicSalary.Text = "0";
            }
            if (_TXTSALARYALLOWANCE.Text == "")
            {
                _TXTSALARYALLOWANCE.Text = "0";
            }
            if (_TXTSALARYEARND.Text == "")
            {
                _TXTSALARYEARND.Text = "0";
            }
            if (_TXTALLOWANCEEARND.Text == "")
            {
                _TXTALLOWANCEEARND.Text = "0";
            }
            if (_TXTOTHOURS.Text == "")
            {
                _TXTOTHOURS.Text = "0";
            }
            if (_TXTNOPAYHOURS.Text == "")
            {
                _TXTNOPAYHOURS.Text = "0";
            }
            if (_TXTTOTALOTHOURS.Text == "")
            {
                _TXTTOTALOTHOURS.Text = "0";
            }
            if (_TXTTOTALOTAMOUNT.Text == "")
            {
                _TXTTOTALOTAMOUNT.Text = "0";
            }
            if (_TXT_TOTALSALARY.Text == "")
            {
                _TXT_TOTALSALARY.Text = "0";
            }
            if (_TXT_FOODALLOWANCE.Text == "")
            {
                _TXT_FOODALLOWANCE.Text = "0";
            }
            if (_TXTMULTELENDATED_ALLOWANCE.Text == "")
            {
                _TXTMULTELENDATED_ALLOWANCE.Text = "0";
            }
            if (_TXTATTENDANCEALLOWANCE.Text == "")
            {
                _TXTATTENDANCEALLOWANCE.Text = "0";
            }
            if (_TXTGROSS.Text == "")
            {
                _TXTGROSS.Text = "0";
            }
            if (_TXTINSURANCE.Text == "")
            {
                _TXTINSURANCE.Text = "0";
            }
            if (_TXTADVANCEAMT.Text == "")
            {
                _TXTADVANCEAMT.Text = "0";
            }
            if (_TXTABSTAINABOVDED.Text == "")
            {
                _TXTABSTAINABOVDED.Text = "0";
            }
            if (_TXTNETPAYABLE.Text == "")
            {
                _TXTNETPAYABLE.Text = "0";
            }
            if (_TXTROUNDOFF.Text == "")
            {
                _TXTROUNDOFF.Text = "0";
            }
            if (_TXTWORKINGDAYS.Text == "")
            {
                _TXTWORKINGDAYS.Text = "0";
            }

            _TXTTOTALOTHOURS.Text = Convert.ToString(Convert.ToDecimal(_TXTOTHOURS.Text.Trim()) - Convert.ToDecimal(_TXTNOPAYHOURS.Text.Trim()));

            decimal _val = decimal.Zero;
            _val = decimal.Round(Convert.ToDecimal(Convert.ToDecimal(_txtBasicSalary.Text.Trim()) / (Convert.ToDecimal(30))), 2);

            decimal _val1 = decimal.Zero;
            _val1 = decimal.Round(_val / Convert.ToDecimal(8), 2);

            _TXTTOTALOTAMOUNT.Text = Convert.ToString(decimal.Round(_val1 * Convert.ToDecimal(1.25), 2));
            _TXTTOTALOTAMOUNT.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXTTOTALOTAMOUNT.Text) * Convert.ToDecimal(_TXTTOTALOTHOURS.Text.Trim()), 2));

            _TXT_TOTALSALARY.Text = Convert.ToString(Convert.ToDecimal(_TXTSALARYEARND.Text.Trim()) + Convert.ToDecimal(_TXTALLOWANCEEARND.Text.Trim()) + Convert.ToDecimal(_TXTTOTALOTAMOUNT.Text.Trim()));

            _TXT_TOTALSALARY.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXT_TOTALSALARY.Text), 2));

        }

        private void _TXTTOTALOTHOURS_TextChanged(object sender, EventArgs e)
        {
            //GetSalaryCalculation();
        }

        private void _TXTTOTALOTAMOUNT_TextChanged(object sender, EventArgs e)
        {
            //GetSalaryCalculation();
        }

        private void _TXT_FOODALLOWANCE_TextChanged(object sender, EventArgs e)
        {
            if (_txtBasicSalary.Text == "")
            {
                _txtBasicSalary.Text = "0";
            }
            if (_TXTSALARYALLOWANCE.Text == "")
            {
                _TXTSALARYALLOWANCE.Text = "0";
            }
            if (_TXTSALARYEARND.Text == "")
            {
                _TXTSALARYEARND.Text = "0";
            }
            if (_TXTALLOWANCEEARND.Text == "")
            {
                _TXTALLOWANCEEARND.Text = "0";
            }
            if (_TXTOTHOURS.Text == "")
            {
                _TXTOTHOURS.Text = "0";
            }
            if (_TXTNOPAYHOURS.Text == "")
            {
                _TXTNOPAYHOURS.Text = "0";
            }
            if (_TXTTOTALOTHOURS.Text == "")
            {
                _TXTTOTALOTHOURS.Text = "0";
            }
            if (_TXTTOTALOTAMOUNT.Text == "")
            {
                _TXTTOTALOTAMOUNT.Text = "0";
            }
            if (_TXT_TOTALSALARY.Text == "")
            {
                _TXT_TOTALSALARY.Text = "0";
            }
            if (_TXT_FOODALLOWANCE.Text == "")
            {
                _TXT_FOODALLOWANCE.Text = "0";
            }
            if (_TXTMULTELENDATED_ALLOWANCE.Text == "")
            {
                _TXTMULTELENDATED_ALLOWANCE.Text = "0";
            }
            if (_TXTATTENDANCEALLOWANCE.Text == "")
            {
                _TXTATTENDANCEALLOWANCE.Text = "0";
            }
            if (_TXTGROSS.Text == "")
            {
                _TXTGROSS.Text = "0";
            }
            if (_TXTINSURANCE.Text == "")
            {
                _TXTINSURANCE.Text = "0";
            }
            if (_TXTADVANCEAMT.Text == "")
            {
                _TXTADVANCEAMT.Text = "0";
            }
            if (_TXTABSTAINABOVDED.Text == "")
            {
                _TXTABSTAINABOVDED.Text = "0";
            }
            if (_TXTNETPAYABLE.Text == "")
            {
                _TXTNETPAYABLE.Text = "0";
            }
            if (_TXTROUNDOFF.Text == "")
            {
                _TXTROUNDOFF.Text = "0";
            }
            if (_TXTWORKINGDAYS.Text == "")
            {
                _TXTWORKINGDAYS.Text = "0";
            }
            _TXT_TOTALSALARY.Text = Convert.ToString(Convert.ToDecimal(_TXTSALARYEARND.Text.Trim()) + Convert.ToDecimal(_TXTALLOWANCEEARND.Text.Trim()) + Convert.ToDecimal(_TXTTOTALOTAMOUNT.Text.Trim()));

            _TXT_TOTALSALARY.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXT_TOTALSALARY.Text), 2));

            _TXTGROSS.Text = Convert.ToString(Convert.ToDecimal(_TXT_TOTALSALARY.Text.Trim()) + Convert.ToDecimal(_TXT_FOODALLOWANCE.Text.Trim()) + Convert.ToDecimal(_TXTMULTELENDATED_ALLOWANCE.Text.Trim()) + Convert.ToDecimal(_TXTATTENDANCEALLOWANCE.Text.Trim()));

            _TXTGROSS.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXTGROSS.Text), 2));


            decimal val2 = decimal.Zero;
            decimal val3 = decimal.Zero;
            decimal val4 = decimal.Zero;
            val2 = Convert.ToDecimal(_TXTGROSS.Text.Trim()) - Convert.ToDecimal(_TXTINSURANCE.Text.Trim());
            val3 = val2 - Convert.ToDecimal(_TXTADVANCEAMT.Text.Trim());
            val4 = val3 - Convert.ToDecimal(_TXTABSTAINABOVDED.Text.Trim());

            _TXTNETPAYABLE.Text = Convert.ToString(val4.ToString());
            _TXTROUNDOFF.Text = Convert.ToString(Math.Round(Convert.ToDecimal(_TXTNETPAYABLE.Text.Trim())));
            RS_N2W1 RS = new global::RS_N2W1();
            _txtAmtinword.Text = RS.changeCurrencyToWords(Convert.ToDouble(_TXTROUNDOFF.Text)).ToUpper();



        }

        private void _TXTMULTELENDATED_ALLOWANCE_TextChanged(object sender, EventArgs e)
        {
            if (_txtBasicSalary.Text == "")
            {
                _txtBasicSalary.Text = "0";
            }
            if (_TXTSALARYALLOWANCE.Text == "")
            {
                _TXTSALARYALLOWANCE.Text = "0";
            }
            if (_TXTSALARYEARND.Text == "")
            {
                _TXTSALARYEARND.Text = "0";
            }
            if (_TXTALLOWANCEEARND.Text == "")
            {
                _TXTALLOWANCEEARND.Text = "0";
            }
            if (_TXTOTHOURS.Text == "")
            {
                _TXTOTHOURS.Text = "0";
            }
            if (_TXTNOPAYHOURS.Text == "")
            {
                _TXTNOPAYHOURS.Text = "0";
            }
            if (_TXTTOTALOTHOURS.Text == "")
            {
                _TXTTOTALOTHOURS.Text = "0";
            }
            if (_TXTTOTALOTAMOUNT.Text == "")
            {
                _TXTTOTALOTAMOUNT.Text = "0";
            }
            if (_TXT_TOTALSALARY.Text == "")
            {
                _TXT_TOTALSALARY.Text = "0";
            }
            if (_TXT_FOODALLOWANCE.Text == "")
            {
                _TXT_FOODALLOWANCE.Text = "0";
            }
            if (_TXTMULTELENDATED_ALLOWANCE.Text == "")
            {
                _TXTMULTELENDATED_ALLOWANCE.Text = "0";
            }
            if (_TXTATTENDANCEALLOWANCE.Text == "")
            {
                _TXTATTENDANCEALLOWANCE.Text = "0";
            }
            if (_TXTGROSS.Text == "")
            {
                _TXTGROSS.Text = "0";
            }
            if (_TXTINSURANCE.Text == "")
            {
                _TXTINSURANCE.Text = "0";
            }
            if (_TXTADVANCEAMT.Text == "")
            {
                _TXTADVANCEAMT.Text = "0";
            }
            if (_TXTABSTAINABOVDED.Text == "")
            {
                _TXTABSTAINABOVDED.Text = "0";
            }
            if (_TXTNETPAYABLE.Text == "")
            {
                _TXTNETPAYABLE.Text = "0";
            }
            if (_TXTROUNDOFF.Text == "")
            {
                _TXTROUNDOFF.Text = "0";
            }
            if (_TXTWORKINGDAYS.Text == "")
            {
                _TXTWORKINGDAYS.Text = "0";
            }
            _TXT_TOTALSALARY.Text = Convert.ToString(Convert.ToDecimal(_TXTSALARYEARND.Text.Trim()) + Convert.ToDecimal(_TXTALLOWANCEEARND.Text.Trim()) + Convert.ToDecimal(_TXTTOTALOTAMOUNT.Text.Trim()));

            _TXT_TOTALSALARY.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXT_TOTALSALARY.Text), 2));

            _TXTGROSS.Text = Convert.ToString(Convert.ToDecimal(_TXT_TOTALSALARY.Text.Trim()) + Convert.ToDecimal(_TXT_FOODALLOWANCE.Text.Trim()) + Convert.ToDecimal(_TXTMULTELENDATED_ALLOWANCE.Text.Trim()) + Convert.ToDecimal(_TXTATTENDANCEALLOWANCE.Text.Trim()));

            _TXTGROSS.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXTGROSS.Text), 2));


            decimal val2 = decimal.Zero;
            decimal val3 = decimal.Zero;
            decimal val4 = decimal.Zero;
            val2 = Convert.ToDecimal(_TXTGROSS.Text.Trim()) - Convert.ToDecimal(_TXTINSURANCE.Text.Trim());
            val3 = val2 - Convert.ToDecimal(_TXTADVANCEAMT.Text.Trim());
            val4 = val3 - Convert.ToDecimal(_TXTABSTAINABOVDED.Text.Trim());

            _TXTNETPAYABLE.Text = Convert.ToString(val4.ToString());
            _TXTROUNDOFF.Text = Convert.ToString(Math.Round(Convert.ToDecimal(_TXTNETPAYABLE.Text.Trim())));
            RS_N2W1 RS = new global::RS_N2W1();
            _txtAmtinword.Text = RS.changeCurrencyToWords(Convert.ToDouble(_TXTROUNDOFF.Text)).ToUpper();

        }

        private void _TXTATTENDANCEALLOWANCE_TextChanged(object sender, EventArgs e)
        {
            if (_txtBasicSalary.Text == "")
            {
                _txtBasicSalary.Text = "0";
            }
            if (_TXTSALARYALLOWANCE.Text == "")
            {
                _TXTSALARYALLOWANCE.Text = "0";
            }
            if (_TXTSALARYEARND.Text == "")
            {
                _TXTSALARYEARND.Text = "0";
            }
            if (_TXTALLOWANCEEARND.Text == "")
            {
                _TXTALLOWANCEEARND.Text = "0";
            }
            if (_TXTOTHOURS.Text == "")
            {
                _TXTOTHOURS.Text = "0";
            }
            if (_TXTNOPAYHOURS.Text == "")
            {
                _TXTNOPAYHOURS.Text = "0";
            }
            if (_TXTTOTALOTHOURS.Text == "")
            {
                _TXTTOTALOTHOURS.Text = "0";
            }
            if (_TXTTOTALOTAMOUNT.Text == "")
            {
                _TXTTOTALOTAMOUNT.Text = "0";
            }
            if (_TXT_TOTALSALARY.Text == "")
            {
                _TXT_TOTALSALARY.Text = "0";
            }
            if (_TXT_FOODALLOWANCE.Text == "")
            {
                _TXT_FOODALLOWANCE.Text = "0";
            }
            if (_TXTMULTELENDATED_ALLOWANCE.Text == "")
            {
                _TXTMULTELENDATED_ALLOWANCE.Text = "0";
            }
            if (_TXTATTENDANCEALLOWANCE.Text == "")
            {
                _TXTATTENDANCEALLOWANCE.Text = "0";
            }
            if (_TXTGROSS.Text == "")
            {
                _TXTGROSS.Text = "0";
            }
            if (_TXTINSURANCE.Text == "")
            {
                _TXTINSURANCE.Text = "0";
            }
            if (_TXTADVANCEAMT.Text == "")
            {
                _TXTADVANCEAMT.Text = "0";
            }
            if (_TXTABSTAINABOVDED.Text == "")
            {
                _TXTABSTAINABOVDED.Text = "0";
            }
            if (_TXTNETPAYABLE.Text == "")
            {
                _TXTNETPAYABLE.Text = "0";
            }
            if (_TXTROUNDOFF.Text == "")
            {
                _TXTROUNDOFF.Text = "0";
            }
            if (_TXTWORKINGDAYS.Text == "")
            {
                _TXTWORKINGDAYS.Text = "0";
            }
            _TXT_TOTALSALARY.Text = Convert.ToString(Convert.ToDecimal(_TXTSALARYEARND.Text.Trim()) + Convert.ToDecimal(_TXTALLOWANCEEARND.Text.Trim()) + Convert.ToDecimal(_TXTTOTALOTAMOUNT.Text.Trim()));

            _TXT_TOTALSALARY.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXT_TOTALSALARY.Text), 2));

            _TXTGROSS.Text = Convert.ToString(Convert.ToDecimal(_TXT_TOTALSALARY.Text.Trim()) + Convert.ToDecimal(_TXT_FOODALLOWANCE.Text.Trim()) + Convert.ToDecimal(_TXTMULTELENDATED_ALLOWANCE.Text.Trim()) + Convert.ToDecimal(_TXTATTENDANCEALLOWANCE.Text.Trim()));

            _TXTGROSS.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXTGROSS.Text), 2));


            decimal val2 = decimal.Zero;
            decimal val3 = decimal.Zero;
            decimal val4 = decimal.Zero;
            val2 = Convert.ToDecimal(_TXTGROSS.Text.Trim()) - Convert.ToDecimal(_TXTINSURANCE.Text.Trim());
            val3 = val2 - Convert.ToDecimal(_TXTADVANCEAMT.Text.Trim());
            val4 = val3 - Convert.ToDecimal(_TXTABSTAINABOVDED.Text.Trim());

            _TXTNETPAYABLE.Text = Convert.ToString(val4.ToString());
            _TXTROUNDOFF.Text = Convert.ToString(Math.Round(Convert.ToDecimal(_TXTNETPAYABLE.Text.Trim())));
            RS_N2W1 RS = new global::RS_N2W1();
            _txtAmtinword.Text = RS.changeCurrencyToWords(Convert.ToDouble(_TXTROUNDOFF.Text)).ToUpper();

        }

        private void _TXTGROSS_TextChanged(object sender, EventArgs e)
        {
            //GetSalaryCalculation();
        }

        private void _TXTINSURANCE_TextChanged(object sender, EventArgs e)
        {
            if (_txtBasicSalary.Text == "")
            {
                _txtBasicSalary.Text = "0";
            }
            if (_TXTSALARYALLOWANCE.Text == "")
            {
                _TXTSALARYALLOWANCE.Text = "0";
            }
            if (_TXTSALARYEARND.Text == "")
            {
                _TXTSALARYEARND.Text = "0";
            }
            if (_TXTALLOWANCEEARND.Text == "")
            {
                _TXTALLOWANCEEARND.Text = "0";
            }
            if (_TXTOTHOURS.Text == "")
            {
                _TXTOTHOURS.Text = "0";
            }
            if (_TXTNOPAYHOURS.Text == "")
            {
                _TXTNOPAYHOURS.Text = "0";
            }
            if (_TXTTOTALOTHOURS.Text == "")
            {
                _TXTTOTALOTHOURS.Text = "0";
            }
            if (_TXTTOTALOTAMOUNT.Text == "")
            {
                _TXTTOTALOTAMOUNT.Text = "0";
            }
            if (_TXT_TOTALSALARY.Text == "")
            {
                _TXT_TOTALSALARY.Text = "0";
            }
            if (_TXT_FOODALLOWANCE.Text == "")
            {
                _TXT_FOODALLOWANCE.Text = "0";
            }
            if (_TXTMULTELENDATED_ALLOWANCE.Text == "")
            {
                _TXTMULTELENDATED_ALLOWANCE.Text = "0";
            }
            if (_TXTATTENDANCEALLOWANCE.Text == "")
            {
                _TXTATTENDANCEALLOWANCE.Text = "0";
            }
            if (_TXTGROSS.Text == "")
            {
                _TXTGROSS.Text = "0";
            }
            if (_TXTINSURANCE.Text == "")
            {
                _TXTINSURANCE.Text = "0";
            }
            if (_TXTADVANCEAMT.Text == "")
            {
                _TXTADVANCEAMT.Text = "0";
            }
            if (_TXTABSTAINABOVDED.Text == "")
            {
                _TXTABSTAINABOVDED.Text = "0";
            }
            if (_TXTNETPAYABLE.Text == "")
            {
                _TXTNETPAYABLE.Text = "0";
            }
            if (_TXTROUNDOFF.Text == "")
            {
                _TXTROUNDOFF.Text = "0";
            }
            if (_TXTWORKINGDAYS.Text == "")
            {
                _TXTWORKINGDAYS.Text = "0";
            }
            _TXT_TOTALSALARY.Text = Convert.ToString(Convert.ToDecimal(_TXTSALARYEARND.Text.Trim()) + Convert.ToDecimal(_TXTALLOWANCEEARND.Text.Trim()) + Convert.ToDecimal(_TXTTOTALOTAMOUNT.Text.Trim()));

            _TXT_TOTALSALARY.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXT_TOTALSALARY.Text), 2));

            _TXTGROSS.Text = Convert.ToString(Convert.ToDecimal(_TXT_TOTALSALARY.Text.Trim()) + Convert.ToDecimal(_TXT_FOODALLOWANCE.Text.Trim()) + Convert.ToDecimal(_TXTMULTELENDATED_ALLOWANCE.Text.Trim()) + Convert.ToDecimal(_TXTATTENDANCEALLOWANCE.Text.Trim()));

            _TXTGROSS.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXTGROSS.Text), 2));


            decimal val2 = decimal.Zero;
            decimal val3 = decimal.Zero;
            decimal val4 = decimal.Zero;
            val2 = Convert.ToDecimal(_TXTGROSS.Text.Trim()) - Convert.ToDecimal(_TXTINSURANCE.Text.Trim());
            val3 = val2 - Convert.ToDecimal(_TXTADVANCEAMT.Text.Trim());
            val4 = val3 - Convert.ToDecimal(_TXTABSTAINABOVDED.Text.Trim());

            _TXTNETPAYABLE.Text = Convert.ToString(val4.ToString());
            _TXTROUNDOFF.Text = Convert.ToString(Math.Round(Convert.ToDecimal(_TXTNETPAYABLE.Text.Trim())));
            RS_N2W1 RS = new global::RS_N2W1();
            _txtAmtinword.Text = RS.changeCurrencyToWords(Convert.ToDouble(_TXTROUNDOFF.Text)).ToUpper();
        }

        private void _TXTADVANCEAMT_TextChanged(object sender, EventArgs e)
        {
            if (_txtBasicSalary.Text == "")
            {
                _txtBasicSalary.Text = "0";
            }
            if (_TXTSALARYALLOWANCE.Text == "")
            {
                _TXTSALARYALLOWANCE.Text = "0";
            }
            if (_TXTSALARYEARND.Text == "")
            {
                _TXTSALARYEARND.Text = "0";
            }
            if (_TXTALLOWANCEEARND.Text == "")
            {
                _TXTALLOWANCEEARND.Text = "0";
            }
            if (_TXTOTHOURS.Text == "")
            {
                _TXTOTHOURS.Text = "0";
            }
            if (_TXTNOPAYHOURS.Text == "")
            {
                _TXTNOPAYHOURS.Text = "0";
            }
            if (_TXTTOTALOTHOURS.Text == "")
            {
                _TXTTOTALOTHOURS.Text = "0";
            }
            if (_TXTTOTALOTAMOUNT.Text == "")
            {
                _TXTTOTALOTAMOUNT.Text = "0";
            }
            if (_TXT_TOTALSALARY.Text == "")
            {
                _TXT_TOTALSALARY.Text = "0";
            }
            if (_TXT_FOODALLOWANCE.Text == "")
            {
                _TXT_FOODALLOWANCE.Text = "0";
            }
            if (_TXTMULTELENDATED_ALLOWANCE.Text == "")
            {
                _TXTMULTELENDATED_ALLOWANCE.Text = "0";
            }
            if (_TXTATTENDANCEALLOWANCE.Text == "")
            {
                _TXTATTENDANCEALLOWANCE.Text = "0";
            }
            if (_TXTGROSS.Text == "")
            {
                _TXTGROSS.Text = "0";
            }
            if (_TXTINSURANCE.Text == "")
            {
                _TXTINSURANCE.Text = "0";
            }
            if (_TXTADVANCEAMT.Text == "")
            {
                _TXTADVANCEAMT.Text = "0";
            }
            if (_TXTABSTAINABOVDED.Text == "")
            {
                _TXTABSTAINABOVDED.Text = "0";
            }
            if (_TXTNETPAYABLE.Text == "")
            {
                _TXTNETPAYABLE.Text = "0";
            }
            if (_TXTROUNDOFF.Text == "")
            {
                _TXTROUNDOFF.Text = "0";
            }
            if (_TXTWORKINGDAYS.Text == "")
            {
                _TXTWORKINGDAYS.Text = "0";
            }
            _TXT_TOTALSALARY.Text = Convert.ToString(Convert.ToDecimal(_TXTSALARYEARND.Text.Trim()) + Convert.ToDecimal(_TXTALLOWANCEEARND.Text.Trim()) + Convert.ToDecimal(_TXTTOTALOTAMOUNT.Text.Trim()));

            _TXT_TOTALSALARY.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXT_TOTALSALARY.Text), 2));

            _TXTGROSS.Text = Convert.ToString(Convert.ToDecimal(_TXT_TOTALSALARY.Text.Trim()) + Convert.ToDecimal(_TXT_FOODALLOWANCE.Text.Trim()) + Convert.ToDecimal(_TXTMULTELENDATED_ALLOWANCE.Text.Trim()) + Convert.ToDecimal(_TXTATTENDANCEALLOWANCE.Text.Trim()));

            _TXTGROSS.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXTGROSS.Text), 2));


            decimal val2 = decimal.Zero;
            decimal val3 = decimal.Zero;
            decimal val4 = decimal.Zero;
            val2 = Convert.ToDecimal(_TXTGROSS.Text.Trim()) - Convert.ToDecimal(_TXTINSURANCE.Text.Trim());
            val3 = val2 - Convert.ToDecimal(_TXTADVANCEAMT.Text.Trim());
            val4 = val3 - Convert.ToDecimal(_TXTABSTAINABOVDED.Text.Trim());

            _TXTNETPAYABLE.Text = Convert.ToString(val4.ToString());
            _TXTROUNDOFF.Text = Convert.ToString(Math.Round(Convert.ToDecimal(_TXTNETPAYABLE.Text.Trim())));
            RS_N2W1 RS = new global::RS_N2W1();
            _txtAmtinword.Text = RS.changeCurrencyToWords(Convert.ToDouble(_TXTROUNDOFF.Text)).ToUpper();
        }

        private void _TXTABSTAINABOVDED_TextChanged(object sender, EventArgs e)
        {
            if (_txtBasicSalary.Text == "")
            {
                _txtBasicSalary.Text = "0";
            }
            if (_TXTSALARYALLOWANCE.Text == "")
            {
                _TXTSALARYALLOWANCE.Text = "0";
            }
            if (_TXTSALARYEARND.Text == "")
            {
                _TXTSALARYEARND.Text = "0";
            }
            if (_TXTALLOWANCEEARND.Text == "")
            {
                _TXTALLOWANCEEARND.Text = "0";
            }
            if (_TXTOTHOURS.Text == "")
            {
                _TXTOTHOURS.Text = "0";
            }
            if (_TXTNOPAYHOURS.Text == "")
            {
                _TXTNOPAYHOURS.Text = "0";
            }
            if (_TXTTOTALOTHOURS.Text == "")
            {
                _TXTTOTALOTHOURS.Text = "0";
            }
            if (_TXTTOTALOTAMOUNT.Text == "")
            {
                _TXTTOTALOTAMOUNT.Text = "0";
            }
            if (_TXT_TOTALSALARY.Text == "")
            {
                _TXT_TOTALSALARY.Text = "0";
            }
            if (_TXT_FOODALLOWANCE.Text == "")
            {
                _TXT_FOODALLOWANCE.Text = "0";
            }
            if (_TXTMULTELENDATED_ALLOWANCE.Text == "")
            {
                _TXTMULTELENDATED_ALLOWANCE.Text = "0";
            }
            if (_TXTATTENDANCEALLOWANCE.Text == "")
            {
                _TXTATTENDANCEALLOWANCE.Text = "0";
            }
            if (_TXTGROSS.Text == "")
            {
                _TXTGROSS.Text = "0";
            }
            if (_TXTINSURANCE.Text == "")
            {
                _TXTINSURANCE.Text = "0";
            }
            if (_TXTADVANCEAMT.Text == "")
            {
                _TXTADVANCEAMT.Text = "0";
            }
            if (_TXTABSTAINABOVDED.Text == "")
            {
                _TXTABSTAINABOVDED.Text = "0";
            }
            if (_TXTNETPAYABLE.Text == "")
            {
                _TXTNETPAYABLE.Text = "0";
            }
            if (_TXTROUNDOFF.Text == "")
            {
                _TXTROUNDOFF.Text = "0";
            }
            if (_TXTWORKINGDAYS.Text == "")
            {
                _TXTWORKINGDAYS.Text = "0";
            }
            _TXT_TOTALSALARY.Text = Convert.ToString(Convert.ToDecimal(_TXTSALARYEARND.Text.Trim()) + Convert.ToDecimal(_TXTALLOWANCEEARND.Text.Trim()) + Convert.ToDecimal(_TXTTOTALOTAMOUNT.Text.Trim()));

            _TXT_TOTALSALARY.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXT_TOTALSALARY.Text), 2));

            _TXTGROSS.Text = Convert.ToString(Convert.ToDecimal(_TXT_TOTALSALARY.Text.Trim()) + Convert.ToDecimal(_TXT_FOODALLOWANCE.Text.Trim()) + Convert.ToDecimal(_TXTMULTELENDATED_ALLOWANCE.Text.Trim()) + Convert.ToDecimal(_TXTATTENDANCEALLOWANCE.Text.Trim()));

            _TXTGROSS.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXTGROSS.Text), 2));


            decimal val2 = decimal.Zero;
            decimal val3 = decimal.Zero;
            decimal val4 = decimal.Zero;
            val2 = Convert.ToDecimal(_TXTGROSS.Text.Trim()) - Convert.ToDecimal(_TXTINSURANCE.Text.Trim());
            val3 = val2 - Convert.ToDecimal(_TXTADVANCEAMT.Text.Trim());
            val4 = val3 - Convert.ToDecimal(_TXTABSTAINABOVDED.Text.Trim());

            _TXTNETPAYABLE.Text = Convert.ToString(val4.ToString());
            _TXTROUNDOFF.Text = Convert.ToString(Math.Round(Convert.ToDecimal(_TXTNETPAYABLE.Text.Trim())));
            RS_N2W1 RS = new global::RS_N2W1();
            _txtAmtinword.Text = RS.changeCurrencyToWords(Convert.ToDouble(_TXTROUNDOFF.Text)).ToUpper();

        }

        private void _TXTNETPAYABLE_TextChanged(object sender, EventArgs e)
        {
            GetSalaryCalculation();
        }

        private void _TXTROUNDOFF_TextChanged(object sender, EventArgs e)
        {

        }
        public void ClearAll()
        {
            _txtBasicSalary.Text = "0";
            _TXTABSTAINABOVDED.Text = "0";
            _TXTADVANCEAMT.Text = "0";
            _TXTALLOWANCEEARND.Text = "0";
            _txtAmtinword.Text = "0";
            _TXTATTENDANCEALLOWANCE.Text = "0";
            _txtdesignation.Text = "0";
            _txtfcyname.Text = "0";
            _TXTGROSS.Text = "0";
            _TXTINSURANCE.Text = "0";
            _TXTMULTELENDATED_ALLOWANCE.Text = "0";
            _TXTNETPAYABLE.Text = "0";
            _TXTNOPAYHOURS.Text = "0";
            _txtoperationname.Text = "0";
            _TXTOTHOURS.Text = "0";
            _TXTROUNDOFF.Text = "0";
            _TXTSALARYALLOWANCE.Text = "0";
            _TXTSALARYEARND.Text = "0";
            _TXTTOTALOTAMOUNT.Text = "0";
            _TXTTOTALOTHOURS.Text = "0";
            _TXTWORKINGDAYS.Text = "0";
            _TXT_FOODALLOWANCE.Text = "0";
            _TXT_TOTALSALARY.Text = "0";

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
                _txtfcyname.Text = dt.Rows[0]["factoryname"].ToString();
            }
        }
        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ClearAll();

                MemoryStream stream = new MemoryStream();
                stream = Common.GetEmployeeImage(Convert.ToInt32(txtempid.Text.Trim()));
                if (Convert.ToInt64(stream.Length.ToString()) > 0)
                {
                    pbemp.Image = null;

                    pbemp.Image = Image.FromStream(stream);
                }
            }
        }

        private void SALARYSHEET_EURO_Load(object sender, EventArgs e)
        {

        }

        private void txtempid_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
