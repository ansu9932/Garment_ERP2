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
    public partial class EmployeeLeaveSalaryAndGradutityCalculation : Form
    {
        string _Details = string.Empty;
        public EmployeeLeaveSalaryAndGradutityCalculation()
        {
            InitializeComponent();
        }

        private void EmployeeLeaveSalaryAndGradutityCalculation_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            txtempid.Focus();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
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
                LBLPLEASEWAIT.Visible = true;
                pbemp.Image = null;
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
                if (dt.Rows.Count > 0)
                {
                    txtempname.Text = dt.Rows[0]["EmpName"].ToString().ToUpper();
                    TXTDEPT.Text = dt.Rows[0]["Categoryname"].ToString().ToUpper();
                    _txtDateOfJoinning.Text = dt.Rows[0]["doj"].ToString().ToUpper();
                    _txtDateOfArrival.Text = dt.Rows[0]["doa"].ToString().ToUpper();
                    retriveimage_db1(Convert.ToInt32(txtempid.Text));
                    AutoCalculateLeaveSalaryAndGradutity(); AutoCalculateLeaveSalaryAndGradutityGrandTotalOnly();
                    GetLeaveSalaryPaidListOnly(); GetGraduituySalaryPaidListOnly();
                    Calculation();
                }
                LBLPLEASEWAIT.Visible = false;
            }
        }

        private void AutoCalculateLeaveSalaryAndGradutity()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvCalculationLeaveAndGradutity.DataSource = dt;
            Int32 _Days = 0; if (_txtDays.Text == "") { _txtDays.Text = "0"; }

            dt = bal.AutoCalculateLeaveSalaryAndGradutity1("AutoCalculateLeaveSalaryAndGradutity", Convert.ToInt32(txtempid.Text.Trim()), _Days);
            if (dt.Rows.Count > 0)
            {
                gvCalculationLeaveAndGradutity.DataSource = dt;
                Common.gridcolor2(gvCalculationLeaveAndGradutity);
                gvCalculationLeaveAndGradutity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }
        }
        private void AutoCalculateLeaveSalaryAndGradutityGrandTotalOnly()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            Int32 _Days = 0; if (_txtDays.Text == "") { _txtDays.Text = "0"; }
            dt = bal.AutoCalculateLeaveSalaryAndGradutity1("AutoCalculateLeaveSalaryAndGradutityGrandTotalOnly", Convert.ToInt32(txtempid.Text.Trim()), _Days);
            if (dt.Rows.Count > 0)
            {
                _txtTotalLeaveSalary.Text = "0";
                _txtTotalGradutiy.Text = "0";

                _txtTotalLeaveSalary.Text = dt.Rows[0]["Leave_Salary"].ToString();
                _txtTotalGradutiy.Text = dt.Rows[0]["Gradutity"].ToString();
            }
        }
        private void GetLeaveSalaryPaidListOnly()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.AutoCalculateLeaveSalaryAndGradutity1("GetLeaveSalaryPaidListOnly", Convert.ToInt32(txtempid.Text.Trim()), 0);
            if (dt.Rows.Count > 0)
            {
                _txtLeaveSalaryPaid.Text = "0";
                _txtLeaveSalaryPaid.Text = dt.Rows[0][0].ToString();
                _txtLeaveSalaryPaid.BackColor = Color.LightSeaGreen;

            }

            bal = new HR_BAL_ADD_EMPLOYEE();
            dt = new DataTable(); gvLeaveSalaryAndGraduityPaidAmt.DataSource = dt;
            dt = bal.AutoCalculateLeaveSalaryAndGradutity1("GetPaidLeaveSalaryAndGraduitybyempid", Convert.ToInt32(txtempid.Text.Trim()), 0);
            if (dt.Rows.Count > 0)
            {
                gvLeaveSalaryAndGraduityPaidAmt.DataSource = dt;
                Common.gridcolor2(gvLeaveSalaryAndGraduityPaidAmt);

                gvLeaveSalaryAndGraduityPaidAmt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }

            bal = new HR_BAL_ADD_EMPLOYEE(); gvPaymentRequest.Columns.Clear();
            dt = new DataTable(); gvPaymentRequest.DataSource = dt;
            dt = bal.AutoCalculateLeaveSalaryAndGradutity1("GetPAYMENTREQUIRESTLeaveSalaryAndGraduitybyempid", Convert.ToInt32(txtempid.Text.Trim()), 0);
            if (dt.Rows.Count > 0)
            {
                gvPaymentRequest.DataSource = dt;
                Common.gridcolor2(gvPaymentRequest);

                DataGridViewButtonColumn btn21 = new DataGridViewButtonColumn();

                gvPaymentRequest.Columns.Add(btn21);
                btn21.HeaderText = "PAID";
                btn21.Text = "PAID";
                btn21.Name = "btnpaid";
                btn21.Width = 90;
                btn21.UseColumnTextForButtonValue = true;


                gvPaymentRequest.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }


            bal = new HR_BAL_ADD_EMPLOYEE();
            dt = new DataTable();
            _txtTotalReqLeaveSalary.Text = "0";
            _txtTotalRequestedGraduity.Text = "0";
            dt = bal.AutoCalculateLeaveSalaryAndGradutity1("GetPAYMENTREQUIRESTLeaveSalaryAndGraduitybyempid1", Convert.ToInt32(txtempid.Text.Trim()), 0);
            if (dt.Rows.Count > 0)
            {
                _txtTotalReqLeaveSalary.Text = dt.Rows[0][0].ToString();
            }

            bal = new HR_BAL_ADD_EMPLOYEE();
            dt = new DataTable();
            dt = bal.AutoCalculateLeaveSalaryAndGradutity1("GetPAYMENTREQUIRESTLeaveSalaryAndGraduitybyempid11", Convert.ToInt32(txtempid.Text.Trim()), 0);
            if (dt.Rows.Count > 0)
            {
                _txtTotalRequestedGraduity.Text = dt.Rows[0][0].ToString();

            }


            // VACATION LIST HISTRY

            DataTable dtvacationlist = new DataTable();
            dtvacationlist = bal.GetVacationFullDetailsbyEmpID1("GETVACATIONDETAILSBYID", Convert.ToInt32(txtempid.Text.Trim()));
            gvVacationList.Columns.Clear();
            gvVacationList.DataSource = dtvacationlist;
            Common.gridcolor2(gvVacationList);

            DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

            gvVacationList.Columns.Add(btn2);
            btn2.HeaderText = "View";
            btn2.Text = "View";
            btn2.Name = "btnView";
            btn2.Width = 90;
            btn2.UseColumnTextForButtonValue = true;


        }

        private void GetGraduituySalaryPaidListOnly()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.AutoCalculateLeaveSalaryAndGradutity1("GetGraduituySalaryPaidListOnly", Convert.ToInt32(txtempid.Text.Trim()), 0);
            if (dt.Rows.Count > 0)
            {
                _txtGradutityPaid.Text = "0";
                _txtGradutityPaid.Text = dt.Rows[0][0].ToString();
                _txtGradutityPaid.BackColor = Color.LightSeaGreen;
            }

        }

        public void ClearAll()
        {
            _TXTNEEDTOPAYGRADUITY.Text = "";
            _TXTNEEDTOPAYLEAVESALARY.Text = "";
            txttallyvoucherno.Text = "";
            chkHistry.Checked = false;

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            //Insert_PaymentLeaveSalaryAndGraduity
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            bool _flage = true;
            if (Convert.ToDecimal(_txtBalGraduity.Text) < 0)
            {
                MessageBox.Show("DEAR " + Common.username + " PAYMENT NOT ALLOW TO CREATE ,PLEASE CHECK BALANCE GRADUITY AMOUNT");
                _flage = false;
            }

            if (Convert.ToDecimal(_txtBalLeaveSalary.Text) < 0)
            {
                MessageBox.Show("DEAR " + Common.username + " PAYMENT NOT ALLOW TO CREATE ,PLEASE CHECK BALANCE LEAVE SALARY AMOUNT");
                _flage = false;
            }
            if (_flage == true)
            {
                string _paymenttype = string.Empty;
                if (rbtCash.Checked == true) { _paymenttype = rbtCash.Text.ToUpper(); }
                if (rbtCheque.Checked == true) { _paymenttype = rbtCheque.Text.ToUpper(); }
                Int32 _Days = 0; if (_txtDays.Text == "") { _txtDays.Text = "0"; }

                if (chkHistry.Checked == true)
                {
                    if (CHKLeaveSalary.Checked == true)
                    {
                        bal.Insert_PaymentLeaveSalaryAndGraduity("Insert_PaymentLeaveSalaryAndGraduity", Common.factoryid,
                        Convert.ToInt32(txtempid.Text.Trim()), Common.UserID, txttallyvoucherno.Text.Trim().ToUpper(),
                        Convert.ToDateTime(dtpFrom.Text.Trim()), Convert.ToDateTime(dtpTo.Text.Trim()),
                        Convert.ToDecimal(_TXTNEEDTOPAYLEAVESALARY.Text.Trim()), "LEAVE_SALARY", 0, "PAID", _paymenttype, _Days);

                    }

                    if (chkGraduity.Checked == true)
                    {
                        bal.Insert_PaymentLeaveSalaryAndGraduity("Insert_PaymentLeaveSalaryAndGraduity", Common.factoryid,
                        Convert.ToInt32(txtempid.Text.Trim()), Common.UserID, txttallyvoucherno.Text.Trim().ToUpper(),
                        Convert.ToDateTime(dtpFrom.Text.Trim()), Convert.ToDateTime(dtpTo.Text.Trim()),
                        Convert.ToDecimal(_TXTNEEDTOPAYGRADUITY.Text.Trim()), "GRADUITY_SALARY", 0, "PAID", _paymenttype, _Days);

                    }

                }
                else
                {
                    if (CHKLeaveSalary.Checked == true)
                    {
                        bal.Insert_PaymentLeaveSalaryAndGraduity("Insert_PaymentLeaveSalaryAndGraduity", Common.factoryid,
                        Convert.ToInt32(txtempid.Text.Trim()), Common.UserID, txttallyvoucherno.Text.Trim().ToUpper(),
                        Convert.ToDateTime(dtpFrom.Text.Trim()), Convert.ToDateTime(dtpTo.Text.Trim()),
                        Convert.ToDecimal(_TXTNEEDTOPAYLEAVESALARY.Text.Trim()), "LEAVE_SALARY", 0, "UNPAID", _paymenttype, _Days);

                    }

                    if (chkGraduity.Checked == true)
                    {
                        bal.Insert_PaymentLeaveSalaryAndGraduity("Insert_PaymentLeaveSalaryAndGraduity", Common.factoryid,
                        Convert.ToInt32(txtempid.Text.Trim()), Common.UserID, txttallyvoucherno.Text.Trim().ToUpper(),
                        Convert.ToDateTime(dtpFrom.Text.Trim()), Convert.ToDateTime(dtpTo.Text.Trim()),
                        Convert.ToDecimal(_TXTNEEDTOPAYGRADUITY.Text.Trim()), "GRADUITY_SALARY", 0, "UNPAID", _paymenttype, _Days);

                    }

                }

                AutoCalculateLeaveSalaryAndGradutity(); AutoCalculateLeaveSalaryAndGradutityGrandTotalOnly();
                GetLeaveSalaryPaidListOnly(); GetGraduituySalaryPaidListOnly();
                Calculation();
                ClearAll();
            }
        }

        private void chkGraduity_CheckedChanged(object sender, EventArgs e)
        {
            if (chkGraduity.Checked == true) { _TXTNEEDTOPAYGRADUITY.ReadOnly = false; _TXTNEEDTOPAYGRADUITY.Focus(); _TXTNEEDTOPAYGRADUITY.BackColor = Color.Cyan; }
            else if (chkGraduity.Checked == false) { _TXTNEEDTOPAYGRADUITY.ReadOnly = true; _TXTNEEDTOPAYGRADUITY.BackColor = Color.White; }

        }

        private void CHKLeaveSalary_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKLeaveSalary.Checked == true) { _TXTNEEDTOPAYLEAVESALARY.ReadOnly = false; _TXTNEEDTOPAYLEAVESALARY.Focus(); _TXTNEEDTOPAYLEAVESALARY.BackColor = Color.Cyan; }
            else if (CHKLeaveSalary.Checked == false) { _TXTNEEDTOPAYLEAVESALARY.ReadOnly = true; _TXTNEEDTOPAYLEAVESALARY.BackColor = Color.White; }

        }
        public void Calculation()
        {
            _txtBalGraduity.Text = "0";
            _txtBalLeaveSalary.Text = "0";

            _txtBalLeaveSalary.BackColor = Color.White;
            _txtBalLeaveSalary.ForeColor = Color.Black;

            _txtBalGraduity.BackColor = Color.White;
            _txtBalGraduity.ForeColor = Color.Black;

            if (_TXTNEEDTOPAYLEAVESALARY.Text == "") { _TXTNEEDTOPAYLEAVESALARY.Text = "0"; }
            if (_TXTNEEDTOPAYGRADUITY.Text == "") { _TXTNEEDTOPAYGRADUITY.Text = "0"; }

            if (_txtLeaveSalaryPaid.Text == "") { _txtLeaveSalaryPaid.Text = "0"; }
            if (_txtGradutityPaid.Text == "") { _txtGradutityPaid.Text = "0"; }

            if (_txtTotalLeaveSalary.Text == "") { _txtTotalLeaveSalary.Text = "0"; }
            if (_txtTotalGradutiy.Text == "") { _txtTotalGradutiy.Text = "0"; }


            _txtBalLeaveSalary.Text = Convert.ToString(Convert.ToDecimal(_txtTotalLeaveSalary.Text) - Convert.ToDecimal(_txtLeaveSalaryPaid.Text));
            _txtBalGraduity.Text = Convert.ToString(Convert.ToDecimal(_txtTotalGradutiy.Text) - Convert.ToDecimal(_txtGradutityPaid.Text));
            if (CHKLeaveSalary.Checked == true)
            {
                _txtBalLeaveSalary.Text = Convert.ToString(Convert.ToDecimal(_txtBalLeaveSalary.Text) - Convert.ToDecimal(_TXTNEEDTOPAYLEAVESALARY.Text));

            }

            if (chkGraduity.Checked == true)
            {
                _txtBalGraduity.Text = Convert.ToString(Convert.ToDecimal(_txtBalGraduity.Text) - Convert.ToDecimal(_TXTNEEDTOPAYGRADUITY.Text));
            }
            if (Convert.ToDecimal(_txtBalLeaveSalary.Text) < 0)
            {
                _txtBalLeaveSalary.BackColor = Color.OrangeRed;
                _txtBalLeaveSalary.ForeColor = Color.White;

            }

            if (Convert.ToDecimal(_txtBalGraduity.Text) < 0)
            {
                _txtBalGraduity.BackColor = Color.OrangeRed;
                _txtBalGraduity.ForeColor = Color.White;

            }

        }

        public void Calculation_Request()
        {


            _txtrequest_leavesalary.BackColor = Color.White;
            _txtrequest_leavesalary.ForeColor = Color.Black;

            _txtRequested_Gradutity.BackColor = Color.White;
            _txtRequested_Gradutity.ForeColor = Color.Black;

            _txtBalGraduity.BackColor = Color.White;
            _txtBalGraduity.ForeColor = Color.Black;


            if (_txtrequest_leavesalary.Text == "") { _txtrequest_leavesalary.Text = "0"; }
            if (_txtRequested_Gradutity.Text == "") { _txtRequested_Gradutity.Text = "0"; }

            if (_txtLeaveSalaryPaid.Text == "") { _txtLeaveSalaryPaid.Text = "0"; }
            if (_txtGradutityPaid.Text == "") { _txtGradutityPaid.Text = "0"; }

            if (_txtTotalLeaveSalary.Text == "") { _txtTotalLeaveSalary.Text = "0"; }
            if (_txtTotalGradutiy.Text == "") { _txtTotalGradutiy.Text = "0"; }

            if (_txtTotalReqLeaveSalary.Text == "") { _txtTotalReqLeaveSalary.Text = "0"; }
            if (_txtTotalRequestedGraduity.Text == "") { _txtTotalRequestedGraduity.Text = "0"; }

            //if (chkRequestedLeavesalary.Checked == true)
            //{
            //    _txtBalLeaveSalary.Text = Convert.ToString(Convert.ToDecimal(_txtBalLeaveSalary.Text) - (Convert.ToDecimal(_txtrequest_leavesalary1.Text) + Convert.ToDecimal(_txtTotalReqLeaveSalary.Text)));

            //}

            //if (chkRequestedGraduity.Checked == true)
            //{
            //    _txtBalGraduity.Text = Convert.ToString(Convert.ToDecimal(_txtBalGraduity.Text) - (Convert.ToDecimal(_txtRequested_Gradutity1.Text) + Convert.ToDecimal(_txtTotalRequestedGraduity.Text)));
            //}

            if (Convert.ToDecimal(_txtBalLeaveSalary.Text) < (Convert.ToDecimal(_txtrequest_leavesalary.Text) + Convert.ToDecimal(_txtTotalReqLeaveSalary.Text)))
            {
                _txtBalLeaveSalary.BackColor = Color.OrangeRed;
                _txtBalLeaveSalary.ForeColor = Color.White;

            }

            if (Convert.ToDecimal(_txtBalGraduity.Text) < (Convert.ToDecimal(_txtRequested_Gradutity.Text) + Convert.ToDecimal(_txtTotalRequestedGraduity.Text)))
            {
                _txtBalGraduity.BackColor = Color.OrangeRed;
                _txtBalGraduity.ForeColor = Color.White;

            }

        }

        private void _TXTNEEDTOPAYLEAVESALARY_TextChanged(object sender, EventArgs e)
        {
            Calculation();
        }

        private void _TXTNEEDTOPAYGRADUITY_TextChanged(object sender, EventArgs e)
        {
            Calculation();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void gvVacationList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvVacationList.Columns["btnView"].Index && e.RowIndex >= 0)
            {
                lblVacationID.Text = Convert.ToString(gvVacationList["VACATION ID", e.RowIndex].Value.ToString());
                pnlLastWorkingDate.Visible = true;
                _txtLastWorkingDays.Text = Convert.ToString(gvVacationList["lastworkingdays", e.RowIndex].Value.ToString());
            }
        }

        private void btnEmpBasic_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            bal.UpdateBasicDetails("UpdateBasicDetails", Convert.ToInt32(txtempid.Text.Trim())
                , Convert.ToDateTime(dtpDOJ.Text.Trim()), Convert.ToDateTime(dtpDOA.Text.Trim()));
            MessageBox.Show("DATA UPDATE SUCCESSFULLY...!");

            LBLPLEASEWAIT.Visible = true;

            bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
            if (dt.Rows.Count > 0)
            {
                txtempname.Text = dt.Rows[0]["EmpName"].ToString().ToUpper();
                TXTDEPT.Text = dt.Rows[0]["Categoryname"].ToString().ToUpper();
                _txtDateOfJoinning.Text = dt.Rows[0]["doj"].ToString().ToUpper();
                _txtDateOfArrival.Text = dt.Rows[0]["doa"].ToString().ToUpper();
                retriveimage_db1(Convert.ToInt32(txtempid.Text));
                AutoCalculateLeaveSalaryAndGradutity(); AutoCalculateLeaveSalaryAndGradutityGrandTotalOnly();
                GetLeaveSalaryPaidListOnly(); GetGraduituySalaryPaidListOnly();
                Calculation();
            }
            LBLPLEASEWAIT.Visible = false;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            bal.UpdateLastWorkingDays("UpdateLastWorkingDays", Convert.ToInt32(lblVacationID.Text.Trim())
                , Convert.ToDateTime(dtpLastWorkingDate.Text.Trim()));
            _txtLastWorkingDays.Text = Convert.ToDateTime(dtpLastWorkingDate.Text).ToString("dd/MMM/yyyy");
            MessageBox.Show("DATA UPDATE SUCCESSFULLY...!");
            LBLPLEASEWAIT.Visible = true;

            bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
            if (dt.Rows.Count > 0)
            {
                txtempname.Text = dt.Rows[0]["EmpName"].ToString().ToUpper();
                TXTDEPT.Text = dt.Rows[0]["Categoryname"].ToString().ToUpper();
                _txtDateOfJoinning.Text = dt.Rows[0]["doj"].ToString().ToUpper();
                _txtDateOfArrival.Text = dt.Rows[0]["doa"].ToString().ToUpper();
                retriveimage_db1(Convert.ToInt32(txtempid.Text));
                AutoCalculateLeaveSalaryAndGradutity(); AutoCalculateLeaveSalaryAndGradutityGrandTotalOnly();
                GetLeaveSalaryPaidListOnly(); GetGraduituySalaryPaidListOnly();
                Calculation();
            }
            LBLPLEASEWAIT.Visible = false;

        }

        private void gvVacationList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true) { pnlChange.Visible = true; }
            else if (checkBox1.Checked == false) { pnlChange.Visible = false; }
        }

        private void chkDays_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void _txtDays_Leave(object sender, EventArgs e)
        {
            AutoCalculateLeaveSalaryAndGradutity(); AutoCalculateLeaveSalaryAndGradutityGrandTotalOnly();
            GetLeaveSalaryPaidListOnly(); GetGraduituySalaryPaidListOnly();
            Calculation();

        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void _txtLeaveSalaryPaid_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkRequestedLeavesalary_CheckedChanged(object sender, EventArgs e)
        {
            _Details = "";
            if (chkRequestedLeavesalary.Checked == true) { _txtrequest_leavesalary.ReadOnly = false; _txtrequest_leavesalary.Focus(); _txtrequest_leavesalary.BackColor = Color.Cyan; }
            else if (chkRequestedLeavesalary.Checked == false) { _txtrequest_leavesalary.ReadOnly = true; _txtrequest_leavesalary.BackColor = Color.White; }

            string _txt = string.Empty;
            if (chkRequestedLeavesalary.Checked == true)
            {
                _txt = "LEAVE";
                _Details = "LEAVE SALARY FROM " + Convert.ToDateTime(dtpFrom_Requested.Text).ToString("dd MMM yyyy") + "  TO " + Convert.ToDateTime(dtpTo_Requested.Text).ToString("dd MMM yyyy") + " FROM EMPID # " + txtempid.Text.Trim() + " EmpName " + txtempname.Text.Trim();
                if (chkRequestedGraduity.Checked == true)
                {
                    _txt = "BOTH";
                    _Details = "LEAVE SALARY AND GRADUITY FROM " + Convert.ToDateTime(dtpFrom_Requested.Text).ToString("dd MMM yyyy") + "  TO " + Convert.ToDateTime(dtpTo_Requested.Text).ToString("dd MMM yyyy") + " FROM EMPID # " + txtempid.Text.Trim() + " EmpName " + txtempname.Text.Trim();
                }
            }

            TXTREMARK.Text = _Details.ToUpper();

        }

        private void chkRequestedGraduity_CheckedChanged(object sender, EventArgs e)
        {
            _Details = "";
            if (chkRequestedGraduity.Checked == true) { _txtRequested_Gradutity.ReadOnly = false; _txtRequested_Gradutity.Focus(); _txtRequested_Gradutity.BackColor = Color.Cyan; }
            else if (chkRequestedGraduity.Checked == false) { _txtRequested_Gradutity.ReadOnly = true; _txtRequested_Gradutity.BackColor = Color.White; }

            string _txt = string.Empty;
            if (chkRequestedLeavesalary.Checked == true)
            {
                _txt = "LEAVE";
                _Details = "LEAVE SALARY FROM " + Convert.ToDateTime(dtpFrom_Requested.Text).ToString("dd MMM yyyy") + "  TO " + Convert.ToDateTime(dtpTo_Requested.Text).ToString("dd MMM yyyy") + " FROM EMPID # " + txtempid.Text.Trim() + " EmpName " + txtempname.Text.Trim();
                if (chkRequestedGraduity.Checked == true)
                {
                    _txt = "BOTH";
                    _Details = "LEAVE SALARY AND GRADUITY FROM " + Convert.ToDateTime(dtpFrom_Requested.Text).ToString("dd MMM yyyy") + "  TO " + Convert.ToDateTime(dtpTo_Requested.Text).ToString("dd MMM yyyy") + " FROM EMPID # " + txtempid.Text.Trim() + " EmpName " + txtempname.Text.Trim();
                }
            }

            TXTREMARK.Text = _Details.ToUpper();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            bool _flage = true;
            if (Convert.ToDecimal(_txtBalGraduity.Text) < 0)
            {
                MessageBox.Show("DEAR " + Common.username + " PAYMENT NOT ALLOW TO CREATE ,PLEASE CHECK BALANCE GRADUITY AMOUNT");
                _flage = false;
            }

            if (Convert.ToDecimal(_txtBalLeaveSalary.Text) < 0)
            {
                MessageBox.Show("DEAR " + Common.username + " PAYMENT NOT ALLOW TO CREATE ,PLEASE CHECK BALANCE LEAVE SALARY AMOUNT");
                _flage = false;
            }
            if (_flage == true)
            {
                string _paymenttype = string.Empty;
                if (rbtCase_Requested.Checked == true) { _paymenttype = rbtCase_Requested.Text.ToUpper(); }
                if (rbtRequestedCheque.Checked == true) { _paymenttype = rbtRequestedCheque.Text.ToUpper(); }
                Int32 _Days = 0; if (_txtDays.Text == "") { _txtDays.Text = "0"; }

                if (chkRequestedLeavesalary.Checked == true)
                {
                    bal.Insert_PaymentLeaveSalaryAndGraduity("Insert_PaymentLeaveSalaryAndGraduity", Common.factoryid,
                    Convert.ToInt32(txtempid.Text.Trim()), Common.UserID, "0",
                    Convert.ToDateTime(dtpFrom_Requested.Text.Trim()), Convert.ToDateTime(dtpTo_Requested.Text.Trim()),
                    Convert.ToDecimal(_txtrequest_leavesalary.Text.Trim()), "LEAVE_SALARY", 0, "UNPAID", _paymenttype, _Days);

                    BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
                    bal_pettycash balp = new bal_pettycash();
                    string _cashtype = string.Empty;
                    if (rbtCase_Requested.Checked == true)
                    {
                        _cashtype = rbtCase_Requested.Text.Trim().ToUpper();

                    }
                    else if (rbtRequestedCheque.Checked == true)
                    {
                        _cashtype = rbtRequestedCheque.Text.Trim().ToUpper();
                    }

                    objp.Datetime = DateTime.Now;
                    objp.Regid = Common.UserID;
                    objp.Pettycastid = 0;
                    objp.Requestedfor = Common.username;
                    objp.Requestby = Common.UserID;
                    objp.Petteycashcategroyid = Convert.ToInt32(29);
                    objp.Idno = txtempid.Text.Trim();
                    objp.Periodfrom = dtpFrom_Requested.Text.Trim();
                    objp.Periodto = dtpTo_Requested.Text.Trim();
                    objp.Details = TXTREMARK.Text.Trim().ToUpper();
                    objp.Invoiceno = "";
                    objp.Supplierid = Convert.ToInt32(1);
                    objp.Requestamt = Convert.ToDecimal(_txtrequest_leavesalary.Text.Trim());
                    objp.Isactive = true;
                    objp.Subcategoryid = Convert.ToInt32(553);
                    objp.Fcyid = Convert.ToInt32(1);
                    objp.Cashtype = _cashtype;
                    objp.Buyercode = Common.InsertBuyerCode("Petty_Cash");
                    objp.Paymentmode = _cashtype.ToUpper();
                    try
                    {
                        balp.insert_request("insert_request", objp);
                        //generatepettrycashcategorylistbycashior();
                        MessageBox.Show("Petty Cash Request Enter Successfully...!");
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }


                }

                if (chkRequestedGraduity.Checked == true)
                {
                    bal.Insert_PaymentLeaveSalaryAndGraduity("Insert_PaymentLeaveSalaryAndGraduity", Common.factoryid,
                    Convert.ToInt32(txtempid.Text.Trim()), Common.UserID, "0",
                    Convert.ToDateTime(dtpFrom_Requested.Text.Trim()), Convert.ToDateTime(dtpTo_Requested.Text.Trim()),
                    Convert.ToDecimal(_txtRequested_Gradutity.Text.Trim()), "GRADUITY_SALARY", 0, "UNPAID", _paymenttype, _Days);

                    BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
                    bal_pettycash balp = new bal_pettycash();
                    string _cashtype = string.Empty;
                    if (rbtCase_Requested.Checked == true)
                    {
                        _cashtype = rbtCase_Requested.Text.Trim().ToUpper();

                    }
                    else if (rbtRequestedCheque.Checked == true)
                    {
                        _cashtype = rbtRequestedCheque.Text.Trim().ToUpper();
                    }

                    objp.Datetime = DateTime.Now;
                    objp.Regid = Common.UserID;
                    objp.Pettycastid = 0;
                    objp.Requestedfor = Common.username;
                    objp.Requestby = Common.UserID;
                    objp.Petteycashcategroyid = Convert.ToInt32(29);
                    objp.Idno = txtempid.Text.Trim();
                    objp.Periodfrom = dtpFrom_Requested.Text.Trim();
                    objp.Periodto = dtpTo_Requested.Text.Trim();
                    objp.Details = TXTREMARK.Text.Trim().ToUpper();
                    objp.Invoiceno = "";
                    objp.Supplierid = Convert.ToInt32(1);
                    objp.Requestamt = Convert.ToDecimal(_txtRequested_Gradutity.Text.Trim());
                    objp.Isactive = true;
                    objp.Subcategoryid = Convert.ToInt32(553);
                    objp.Fcyid = Convert.ToInt32(1);
                    objp.Cashtype = _cashtype;
                    objp.Buyercode = Common.InsertBuyerCode("Petty_Cash");
                    objp.Paymentmode = _cashtype.ToUpper();
                    try
                    {
                        balp.insert_request("insert_request", objp);
                        //generatepettrycashcategorylistbycashior();
                        MessageBox.Show("Petty Cash Request Enter Successfully...!");
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }

                }


                AutoCalculateLeaveSalaryAndGradutity(); AutoCalculateLeaveSalaryAndGradutityGrandTotalOnly();
                GetLeaveSalaryPaidListOnly(); GetGraduituySalaryPaidListOnly();
                Calculation();
                ClearAll(); _txtrequest_leavesalary.Text = "0";

                _txtRequested_Gradutity.Text = "0";
            }
        }

        private void _txtrequest_leavesalary_TextChanged(object sender, EventArgs e)
        {
            if (chkRequestedLeavesalary.Checked == true) { Calculation_Request(); }

        }

        private void _txtRequested_Gradutity_TextChanged(object sender, EventArgs e)
        {
            if (chkRequestedGraduity.Checked == true) { Calculation_Request(); }
        }

        public void getleavesalaryandgraduitybaseonduraton()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.getLeaveSalaryAndGraduitybyFromAndTo("getLeaveSalaryAndGraduitybyFromAndTo", Convert.ToInt32(txtempid.Text.Trim()), Convert.ToDateTime(dtpFrom_Requested.Text).ToString("dd MMM yyyy"), Convert.ToDateTime(dtpTo_Requested.Text).ToString("dd MMM yyyy"), Convert.ToInt32(txtdays1.Text));
            if (dt.Rows.Count > 0)
            {
                _txtrequest_leavesalary.Text = dt.Rows[0]["Leave_Salary"].ToString();
                _txtRequested_Gradutity.Text = dt.Rows[0]["Gradutity"].ToString();

                _txtBalLeaveSalary.Text = Convert.ToString((Convert.ToDecimal(_txtTotalLeaveSalary.Text) - Convert.ToDecimal(_txtLeaveSalaryPaid.Text)));
                _txtBalGraduity.Text = Convert.ToString((Convert.ToDecimal(_txtTotalGradutiy.Text) - Convert.ToDecimal(_txtGradutityPaid.Text)));

                string _txt = string.Empty;
                if (CHKLeaveSalary.Checked == true)
                {
                    _txt = "LEAVE";
                    _Details = "LEAVE SALARY FROM " + Convert.ToDateTime(dtpFrom_Requested.Text).ToString("dd MMM yyyy") + "  TO " + Convert.ToDateTime(dtpTo_Requested.Text).ToString("dd MMM yyyy") + " FROM EMPID # " + txtempid.Text.Trim() + "";
                    if (chkGraduity.Checked == true)
                    {
                        _txt = "BOTH";
                        _Details = "LEAVE SALARY AND GRADUITY FROM " + Convert.ToDateTime(dtpFrom_Requested.Text).ToString("dd MMM yyyy") + "  TO " + Convert.ToDateTime(dtpTo_Requested.Text).ToString("dd MMM yyyy") + " FROM EMPID # " + txtempid.Text.Trim() + "";
                    }
                }

                TXTREMARK.Text = _Details.ToUpper();




            }
        }
        private void dtpTo_Requested_CloseUp(object sender, EventArgs e)
        {
            getleavesalaryandgraduitybaseonduraton();
        }

        private void dtpTo_Requested_ValueChanged(object sender, EventArgs e)
        {
            getleavesalaryandgraduitybaseonduraton();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtdays1_TextChanged(object sender, EventArgs e)
        {
            dtpTo_Requested.Text = Convert.ToString(DateTime.Now.AddDays(Convert.ToDouble(txtdays1.Text)));
            getleavesalaryandgraduitybaseonduraton();

        }

        private void _txtrequest_leavesalary1_TextChanged(object sender, EventArgs e)
        {
            if (chkRequestedLeavesalary.Checked == true) { Calculation_Request(); }
        }

        private void _txtRequested_Gradutity1_TextChanged(object sender, EventArgs e)
        {
            if (chkRequestedGraduity.Checked == true) { Calculation_Request(); }
        }

        private void dtpFrom_Requested_ValueChanged(object sender, EventArgs e)
        {

            getleavesalaryandgraduitybaseonduraton();
        }

        private void btnLeaveSalary_Click(object sender, EventArgs e)
        {
            rptViewer r = new rptViewer();

            DataTable dtreport = new DataTable();
            DataTable dtreport1 = new DataTable();
            DataTable dtreport2 = new DataTable();
            DataTable dtreport3 = new DataTable();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();

            dtreport = bal.GetLeaveSalaryPrintOnlybyEmpID_DataTable("GetLeaveSalaryPrintOnlybyEmpID", Convert.ToInt32(txtempid.Text.Trim()));
            dtreport1 = bal.GetLeaveSalaryPrintOnlybyEmpID_DataTable("GetPaidLeaveSalaryAndGraduityByEmpID", Convert.ToInt32(txtempid.Text.Trim()));
            dtreport2 = bal.GetLeaveSalaryPrintOnlybyEmpID_DataTable("GetEmployeeLeaveSalaryGraduityRequestedbyempid", Convert.ToInt32(txtempid.Text.Trim()));
            dtreport3 = bal.GetLeaveSalaryPrintOnlybyEmpID_DataTable("GetGrandTotalbyemp", Convert.ToInt32(txtempid.Text.Trim()));
            if (dtreport.Rows.Count > 0)
            {
                r.View_Report_hrmrs_LeaveSalaryGraduity("LeaveSalaryAndGraduityForm - Copy", "", dtreport, dtreport1, dtreport2, dtreport3, "P");
                //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                r.Show();
            }
        }

        private void btnLeaveSalaryGraduity_Click(object sender, EventArgs e)
        {
            rptViewer r = new rptViewer();

            DataTable dtreport = new DataTable();
            DataTable dtreport1 = new DataTable();
            DataTable dtreport2 = new DataTable();
            DataTable dtreport3 = new DataTable();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();

            dtreport = bal.GetLeaveSalaryPrintOnlybyEmpID_DataTable("GetLeaveSalaryPrintOnlybyEmpID", Convert.ToInt32(txtempid.Text.Trim()));
            dtreport1 = bal.GetLeaveSalaryPrintOnlybyEmpID_DataTable("GetPaidLeaveSalaryAndGraduityByEmpID", Convert.ToInt32(txtempid.Text.Trim()));
            dtreport2 = bal.GetLeaveSalaryPrintOnlybyEmpID_DataTable("GetEmployeeLeaveSalaryGraduityRequestedbyempid", Convert.ToInt32(txtempid.Text.Trim()));
            dtreport3 = bal.GetLeaveSalaryPrintOnlybyEmpID_DataTable("GetGrandTotalbyemp", Convert.ToInt32(txtempid.Text.Trim()));

            if (dtreport.Rows.Count > 0)
            {
                r.View_Report_hrmrs_LeaveSalaryGraduity("LeaveSalaryAndGraduityForm", "", dtreport, dtreport1, dtreport2, dtreport3, "P");
                //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                r.Show();
            }
        }

        private void gvPaymentRequest_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvPaymentRequest.Columns["btnpaid"].Index && e.RowIndex >= 0)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();

                //bal.UPDATEFINALPAID("UPDATEFINALPAID", Convert.ToInt32(gvVacationList["ID", e.RowIndex].Value.ToString()));
                _txtrequest_leavesalary.Text = "0";
                _txtRequested_Gradutity.Text = "0";

                Int32 _ID = 0;
                _ID = Convert.ToInt32(gvPaymentRequest["ID", e.RowIndex].Value.ToString());

                lblfinalpaidid.Text = _ID.ToString();
                pnlfinalupdate.Visible = true;
                _txtrequestedamt.Text = Convert.ToString(gvPaymentRequest["paidamt", e.RowIndex].Value.ToString());
                _txtonhandpaidamt.Text = Convert.ToString(gvPaymentRequest["paidamt", e.RowIndex].Value.ToString());
                _txtonhanddatetime.Text = DateTime.Now.ToString();


            }
        }

        private void gvPaymentRequest_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnpaidamtonhand_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            bal.UPDATEFINALPAID("UPDATEFINALPAID", Convert.ToInt32(lblfinalpaidid.Text.Trim()), Convert.ToDecimal(_txtonhandpaidamt.Text.Trim()),_txttallyVoucherNoFinalPayment.Text.Trim(), Convert.ToDateTime(dtpTallyFromFinalPayment.Text.Trim()).ToString("dd MMM yyyy"), Convert.ToDateTime(dtpToFinalPayment.Text.Trim()).ToString("dd MMM yyyy"));

            pnlfinalupdate.Visible = false;
            LBLPLEASEWAIT.Visible = true;
            pbemp.Image = null;
            DataTable dt = new DataTable();
            dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
            if (dt.Rows.Count > 0)
            {
                txtempname.Text = dt.Rows[0]["EmpName"].ToString().ToUpper();
                TXTDEPT.Text = dt.Rows[0]["Categoryname"].ToString().ToUpper();
                _txtDateOfJoinning.Text = dt.Rows[0]["doj"].ToString().ToUpper();
                _txtDateOfArrival.Text = dt.Rows[0]["doa"].ToString().ToUpper();
                retriveimage_db1(Convert.ToInt32(txtempid.Text));
                AutoCalculateLeaveSalaryAndGradutity(); AutoCalculateLeaveSalaryAndGradutityGrandTotalOnly();
                GetLeaveSalaryPaidListOnly(); GetGraduituySalaryPaidListOnly();
                Calculation();
            }
            LBLPLEASEWAIT.Visible = false;
        }

        private void _txtonhandpaidamt_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(_txtonhandpaidamt.Text.Trim()) > Convert.ToDecimal(_txtrequestedamt.Text.Trim()))
            {
                MessageBox.Show("NOT ALLOWED TO PAID AMT MORE THEN REQUESTED AMT, PLEASE CHECK AMOUNT...!");
                _txtonhandpaidamt.Focus();
            }
        }

        private void btnClosedFinal_Click(object sender, EventArgs e)
        {
            pnlfinalupdate.Visible = false;
            _txttallyVoucherNoFinalPayment.Text = "";
        }
    }
}
