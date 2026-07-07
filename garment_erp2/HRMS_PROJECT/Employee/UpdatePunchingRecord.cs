using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace garment_erp2.HRMS_PROJECT.Employee
{
    public partial class UpdatePunchingRecord : Form
    {
        public UpdatePunchingRecord()
        {
            InitializeComponent();
        }

        private void txtsearchempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                string _From = string.Empty;

                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                dt = bal.getattandancedetailsbyempidandsalarydate("getattandancedetailsbyempidandsalarydate", _From, Common.factoryid, Convert.ToInt32(txtsearchempid.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    _txtmachineno.Text = dt.Rows[0]["machineid"].ToString();
                    _txtserialno.Text = dt.Rows[0]["serialno"].ToString();
                    _txtpunchingrecord.Text = dt.Rows[0]["checkinouttime"].ToString();

                }
                gvEmpList.DataSource = dt;
                Common.gridcolor2(gvEmpList);

                gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable();
                dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtsearchempid.Text.Trim()), Common.factoryid);
                if (dt.Rows.Count > 0)
                {

                    txtempname.Text = dt.Rows[0]["EmpName"].ToString().ToUpper();
                    TXTDEPT.Text = dt.Rows[0]["Categoryname"].ToString().ToUpper();

                    retriveimage_db1(Convert.ToInt32(txtsearchempid.Text));


                }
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

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Are You Sure , DO YOU WANT TO UPDATE Selected Employee RECORD...?", "EMPLOYEE ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                string _ConnStr1 = string.Empty;

                //_ConnStr1 = @"Data Source=192.168.1.201\sqlexpress;Initial Catalog=indiadb;Persist Security Info=True;User ID=euro;Password=euro";

                _ConnStr1 = @"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro";

                SqlConnection conn1 = new SqlConnection(_ConnStr1);
                if (conn1.State == ConnectionState.Open)
                {
                    conn1.Close();
                }
                conn1.Open();

                SqlCommand cmd1 = new SqlCommand("IU_ATTENDANCECALCULATION1", conn1);

                // 2. set the command object so it knows
                //    to execute a stored procedure
                cmd1.CommandType = CommandType.StoredProcedure;

                // 3. add parameter to command, which
                //    will be passed to the stored procedure
                cmd1.Parameters.Add(new SqlParameter("@mode", "Insert_AttendanceManagement1"));
                cmd1.Parameters.Add(new SqlParameter("@entrydatetime", DateTime.Now));
                cmd1.Parameters.Add(new SqlParameter("@fcyid", Common.factoryid));
                cmd1.Parameters.Add(new SqlParameter("@machineid", _txtmachineno.Text.Trim()));
                cmd1.Parameters.Add(new SqlParameter("@empid", Convert.ToInt32(txtsearchempid.Text.Trim())));
                cmd1.Parameters.Add(new SqlParameter("@checkinouttime", Convert.ToDateTime(_txtpunchingrecord.Text.Trim())));
                cmd1.Parameters.Add(new SqlParameter("@serialno", _txtserialno.Text.Trim()));
                cmd1.Parameters.Add(new SqlParameter("@updatebywhome", Common.Username1));

                // execute the command
                cmd1.ExecuteNonQuery();
                conn1.Close(); conn1.Dispose();


                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); // won't compile

                DateTime _SalaryDate = Convert.ToDateTime(_txtpunchingrecord.Text.Trim());
                string _From = string.Empty;
                _From = _SalaryDate.ToString("dd MMM yyyy");



                DataTable payrolltable = new DataTable();
                payrolltable = balemp.CheckemployeeexistornotInPayrollbyempid("CheckemployeeexistornotInPayrollbyempid", Convert.ToInt32(txtsearchempid.Text.Trim()), _From, Common.factoryid);
                if (payrolltable.Rows.Count <= 0)
                {
                    balemp.InsertPayroll("InsertPayroll", Convert.ToInt32(txtsearchempid.Text.Trim()), Convert.ToDateTime(_From), Common.factoryid);

                }

                Int32 _TTlMinut = 0;
                //_From = Convert.ToDateTime(_SalaryDate).ToString("dd/MMM/yyyy");
                _From = _SalaryDate.ToString("dd MMM yyyy");

                dt = balemp.GetEachEmployeeListByPunchingMachine1("GetEachEmployeeListByPunchingMachine", Convert.ToInt32(txtsearchempid.Text.Trim()), _From, Common.factoryid);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 1; i < dt.Rows.Count; i++)
                    {
                        DateTime _CheckInFirst = DateTime.Now;
                        DateTime _CheckInLast = DateTime.Now;
                        DataTable dtFirst = new DataTable();
                        DataTable CheckListFirst = new DataTable();
                        DataTable dtLast = new DataTable();

                        dtFirst = balemp.GetEachEmployeeListByPunchingMachine1("GetEmployeePunchingTimeFirst", Convert.ToInt32(txtsearchempid.Text.Trim()), _From, Common.factoryid);
                        dtLast = balemp.GetEachEmployeeListByPunchingMachine1("GetEmployeePunchingTimeLast", Convert.ToInt32(txtsearchempid.Text.Trim()), _From, Common.factoryid);

                        CheckListFirst = balemp.CHEKCPUNCHINGTIMEANDSTARTINGTIME("CHEKCPUNCHINGTIMEANDSTARTINGTIME", Convert.ToInt32(txtsearchempid.Text.Trim()), _From, Common.factoryid);
                        decimal _PunchingTime = decimal.Zero;
                        decimal _StartingTime = decimal.Zero;
                        decimal _StartingTime1 = decimal.Zero;
                        string Shours = string.Empty;
                        string SMinutes = string.Empty;
                        string PHours = string.Empty;
                        string PMinutes = string.Empty;
                        string PMinutes1 = string.Empty;

                        _PunchingTime = Convert.ToDecimal(CheckListFirst.Rows[0]["PunchingTime_Starting"].ToString());
                        _StartingTime = Convert.ToDecimal(CheckListFirst.Rows[0]["Startingtime"].ToString());
                        _StartingTime1 = Convert.ToDecimal(CheckListFirst.Rows[0]["Startingtime1"].ToString());
                        Shours = Convert.ToString(CheckListFirst.Rows[0]["Shours"].ToString());
                        SMinutes = Convert.ToString(CheckListFirst.Rows[0]["SMinuts"].ToString());
                        PHours = Convert.ToString(CheckListFirst.Rows[0]["PHours"].ToString());
                        PMinutes = Convert.ToString(CheckListFirst.Rows[0]["PMinutes"].ToString());



                        TimeSpan timeSpanH = TimeSpan.FromHours(Convert.ToDouble(_PunchingTime));
                        TimeSpan timeSpanM = TimeSpan.FromMinutes(Convert.ToDouble(_PunchingTime));

                        DateTime _dtfirstime = DateTime.Now;
                        DateTime _dtlasttime = DateTime.Now;

                        if (_PunchingTime >= _StartingTime1)
                        {
                            //_dtfirstime = Convert.ToDateTime(dtFirst.Rows[0][0]);
                            ///_dtfirstime = Convert.ToDateTime(_SalaryDate).AddDays(Convert.ToDouble(_StartingTime)).AddMinutes(Convert.ToDouble(_StartingTime));

                            string _DateSalary = string.Empty;
                            _DateSalary = _SalaryDate.ToString("dd/MMM/yyyy");
                            _dtfirstime = Convert.ToDateTime(_DateSalary).AddHours(Convert.ToDouble(PHours)).AddMinutes(Convert.ToDouble(PMinutes));

                        }
                        else
                        {
                            string _DateSalary = string.Empty;
                            _DateSalary = _SalaryDate.ToString("dd/MMM/yyyy");
                            _dtfirstime = Convert.ToDateTime(_DateSalary).AddHours(Convert.ToDouble(Shours)).AddMinutes(Convert.ToDouble(SMinutes));


                            //_dtfirstime = Convert.ToDateTime(_SalaryDate).AddDays(Convert.ToDouble(_PunchingTime)).AddMinutes(Convert.ToDouble(_PunchingTime));

                        }
                        decimal _WorkingHours = decimal.Zero;
                        decimal _LateNight = decimal.Zero;
                        _LateNight = balemp.GetLateNightOvertimeCalculation("GetLateNightOvertimeCalculation", Convert.ToInt32(txtsearchempid.Text.Trim()), Common.factoryid, _dtfirstime.ToString("dd MMM yyyy"));

                        balemp.GetOverTimeLateNightUpdatetion("GetOverTimeLateNightUpdatetion", Convert.ToInt32(txtsearchempid.Text.Trim()), _dtfirstime.ToString("dd MMM yyyy"), Common.factoryid, _LateNight);

                        //_WorkingHours = balemp.GetHoursMinutsSecondbyDatetime("GetHoursMinutsSecondbyDatetime", Convert.ToDateTime(_dtfirstime), Convert.ToDateTime(dtLast.Rows[0][0].ToString()));


                        //decimal _TotalBreakMnt = decimal.Zero;
                        //_TotalBreakMnt = balemp.GetTOTALMINFactorywiseTimeSchedulebyFACTORYNAME("GetTOTALMINFactorywiseTimeSchedulebyFACTORYNAME", Convert.ToString(Convert.ToDateTime(dtLast.Rows[0][0]).ToString("HH:MM")));

                        //balemp.UpdateCheckTotalbreakTime("UpdateCheckTotalbreakTime", Convert.ToInt32(dtemployee.Rows[i1][0].ToString()), _From, Convert.ToDateTime(dtLast.Rows[0][0].ToString()), _TotalBreakMnt);

                        balemp.UpdateCheckInTimeOutTime("UpdateCheckInTimeOutTime", Convert.ToInt32(txtsearchempid.Text.Trim()), _From, Convert.ToDateTime(_dtfirstime), Convert.ToDateTime(dtLast.Rows[0][0].ToString()), Convert.ToDecimal(_WorkingHours), Common.factoryid);
                        //sp:UpdateCheckInTimeFirst

                        if (dt.Rows.Count > (i + 1))
                        {
                            string _Para1 = Convert.ToString(dt.Rows[i]["checkinouttime"].ToString());
                            string _Para2 = Convert.ToString(dt.Rows[i + 1]["checkinouttime"].ToString());

                            i = i + 1;

                            DataTable dtminut = new DataTable();
                            dtminut = balemp.GetMinutbetweenTwoParaMeter1("GetMinutbetweenTwoParaMeter", Convert.ToDateTime(_Para1), Convert.ToDateTime(_Para2));

                            if (dtminut.Rows.Count > 0)
                            {
                                if (dtminut.Rows[0][0].ToString() != "")
                                {
                                    _TTlMinut = _TTlMinut + Convert.ToInt32(dtminut.Rows[0][0].ToString());
                                }
                            }
                        }
                    }
                    balemp.UpdateTotalMinutbyEmpID1("UpdateTotalMinutbyEmpID", Convert.ToInt32(txtsearchempid.Text.Trim()), _TTlMinut, _SalaryDate.Month.ToString(), _SalaryDate.Year.ToString(), Common.UserID, _From, _SalaryDate.Day.ToString(), Common.factoryid);
                }
                MessageBox.Show("DATA UPDATED SUCESSFULLY...!");
                pnlview.Visible = false;
                txtsearchempid.Text = "0";
                _txtmachineno.Text = "";
                _txtpunchingrecord.Text = "";
                _txtserialno.Text = "";
                pbemp.Image = null;
                TXTDEPT.Text = "";
                txtempname.Text = "";
                gvEmpList.DataSource = null;
            }
        }

        private void UpdatePunchingRecord_Load(object sender, EventArgs e)
        {

        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            if (txtsearchempid.Text == "") { txtsearchempid.Text = "0"; }
            if (Convert.ToInt32(txtsearchempid.Text) > 0)
            {


                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                dt = bal.getattandancedetailsbyempidandsalarydate("getattandancedetailsbyempidandsalarydate", _From, Common.factoryid, Convert.ToInt32(txtsearchempid.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    _txtmachineno.Text = dt.Rows[0]["machineid"].ToString();
                    _txtserialno.Text = dt.Rows[0]["serialno"].ToString();
                    _txtpunchingrecord.Text = dt.Rows[0]["checkinouttime"].ToString();

                }
                gvEmpList.DataSource = dt;
                Common.gridcolor2(gvEmpList);

                gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable();
                dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtsearchempid.Text.Trim()), Common.factoryid);
                if (dt.Rows.Count > 0)
                {

                    txtempname.Text = dt.Rows[0]["EmpName"].ToString().ToUpper();
                    TXTDEPT.Text = dt.Rows[0]["Categoryname"].ToString().ToUpper();

                    retriveimage_db1(Convert.ToInt32(txtsearchempid.Text));


                }
            }
            else
            {
                MessageBox.Show("PLEASE MENTION EMP ID ");
                txtsearchempid.Focus();

            }
        }

        private void dtpFrom_CloseUp(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;

            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            dt = bal.getattandancedetailsbyempidandsalarydate("getattandancedetailsbyempidandsalarydate", _From, Common.factoryid, Convert.ToInt32(txtsearchempid.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                _txtmachineno.Text = dt.Rows[0]["machineid"].ToString();
                _txtserialno.Text = dt.Rows[0]["serialno"].ToString();
                _txtpunchingrecord.Text = dt.Rows[0]["checkinouttime"].ToString();

            }
            gvEmpList.DataSource = dt;
            Common.gridcolor2(gvEmpList);

            gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            bal = new HR_BAL_ADD_EMPLOYEE();
            dt = new DataTable();
            dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtsearchempid.Text.Trim()), Common.factoryid);
            if (dt.Rows.Count > 0)
            {

                txtempname.Text = dt.Rows[0]["EmpName"].ToString().ToUpper();
                TXTDEPT.Text = dt.Rows[0]["Categoryname"].ToString().ToUpper();

                retriveimage_db1(Convert.ToInt32(txtsearchempid.Text));


            }
        }

        private void gvEmpList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
