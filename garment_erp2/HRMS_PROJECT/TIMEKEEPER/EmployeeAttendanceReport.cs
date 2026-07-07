using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.TIMEKEEPER
{
    public partial class EmployeeAttendanceReport : Form
    {
        DataTable dtmain = new DataTable();
        public EmployeeAttendanceReport()
        {
            InitializeComponent();
        }

        private void btnSearchEmployee_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            DataTable dtsummary = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty;
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;
            lblcnt.Text = "0";

            if (rbtpresent.Checked == true)
            {
                dt = bal.SearchEmployeeReport("GetAttendanceReport_P", _From, _To);

                if (RBTEURO.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "factoryname= '" + RBTEURO.Text.ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (RBTUGF.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "factoryname= '" + RBTUGF.Text.ToUpper() + "'";
                    dt = dv11.ToTable();

                }

                if (RBTALLFCY.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "factoryname= '" + RBTALLFCY.Text.ToUpper() + "'";
                    dt = dv11.ToTable();

                }

            }
            if (rbtabsent.Checked == true)
            {
                dt = bal.SearchEmployeeReport("GetAttendanceReport_A", _From, _To);
                if (RBTEURO.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "factoryname= '" + RBTEURO.Text.ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (RBTUGF.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "factoryname= '" + RBTUGF.Text.ToUpper() + "'";
                    dt = dv11.ToTable();

                }

                if (RBTALLFCY.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "factoryname= '" + RBTALLFCY.Text.ToUpper() + "'";
                    dt = dv11.ToTable();

                }
            }
            if (rbtall.Checked == true)
            {
                dt = bal.SearchEmployeeReport("GetAttendanceReport_ALL", _From, _To);
            }
            if (chksearchempid.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dt.DefaultView;
                dv11.RowFilter = "empid= '" + txtsearchempid.Text.Trim() + "'";
                dt = dv11.ToTable();
            }
            lblcnt.Text = "TOTAL : " + dt.Rows.Count.ToString();
            if (dt.Rows.Count > 0)
            {
                gvEmpList.DataSource = dt;
                dtmain = dt;
                gvEmpList.Columns["image"].Visible = false;
                Common.gridcolor2(gvEmpList);
            }
            //gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;



            //dtsummary = bal.SearchEmployeeReport("GetAttendanceReport_Summary", _From, _To);
            //GvSummary.DataSource = dtsummary;
            //Common.gridcolor2(GvSummary);
            //GvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //GvSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void GvSummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvEmpList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            DataTable dtsummary = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty;
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd/MMM/yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).ToString("dd/MMM/yyyy");
            dt = bal.SearchEmployeeReport("GETATTENDANCEREPORT_PRINT", _From, _To);
            //dt = bal.SearchEmployeeReport("GetImagebyempid", _From, _To);

            if (RBTEURO.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dt.DefaultView;
                dv11.RowFilter = "factoryname= '" + RBTEURO.Text.ToUpper() + "'";
                dt = dv11.ToTable();
            }
            if (RBTUGF.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dt.DefaultView;
                dv11.RowFilter = "factoryname= '" + RBTUGF.Text.ToUpper() + "'";
                dt = dv11.ToTable();

            }

            if (rbtpresent.Checked == true)
            {
                dt = bal.SearchEmployeeReport("GetAttendanceReport_P", _From, _To);

                if (RBTEURO.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "factoryname= '" + RBTEURO.Text.ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (RBTUGF.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "factoryname= '" + RBTUGF.Text.ToUpper() + "'";
                    dt = dv11.ToTable();

                }

            }
            if (rbtabsent.Checked == true)
            {
                dt = bal.SearchEmployeeReport("GetAttendanceReport_A", _From, _To);
                if (RBTEURO.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "factoryname= '" + RBTEURO.Text.ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (RBTUGF.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "factoryname= '" + RBTUGF.Text.ToUpper() + "'";
                    dt = dv11.ToTable();

                }

            }
            if (rbtall.Checked == true)
            {
                dt = bal.SearchEmployeeReport("GetAttendanceReport_ALL", _From, _To);
            }
            if (chksearchempid.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dt.DefaultView;
                dv11.RowFilter = "empid= '" + txtsearchempid.Text.Trim() + "'";
                dt = dv11.ToTable();
            }

            if (dt.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report_HR("LeaveForm", "rpt", dt, "P");
                //r.View_Report_HR("demoimage", "rpt", dt, "P");
                r.Show();
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty;
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;
            lblcnt.Text = "0";

            //GetPunchingReportbyDatewise

            if (chksearchempid.Checked == true)
            {
                dt = bal.GetPunchingReportbyDatewisebyempid("GetPunchingReportbyDatewisebyempid", _From, _To, Common.factoryid, Convert.ToInt32(txtsearchempid.Text.Trim()));

            }
            else { dt = bal.GetPunchingReportbyDatewise("GetPunchingReportbyDatewise", _From, _To, Common.factoryid); }
            gvEmpList.DataSource = dt;
            Common.gridcolor2(gvEmpList);

            if (chkPrint.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {

                    rptViewer r = new rptViewer();
                    r.View_Report_HR_SalaryReport("PunchingReport", "rpt", dt, "P");
                    //r.View_Report_HR("demoimage", "rpt", dt, "P");
                    r.Show();
                }
            }

            //lblcnt.Text = "0";
            //HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            //DataTable dt = new DataTable();
            //DataTable dtsummary = new DataTable();
            //string _From = string.Empty;
            //string _To = string.Empty;


            //_From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd/MMM/yyyy");
            //_To = Convert.ToDateTime(dtpTo.Text.Trim()).ToString("dd/MMM/yyyy");

            //gvEmpList.DataSource = dt;
            //lblcnt.Text = "0";
            //string _HourFrom = string.Empty;
            //string _Hourto = string.Empty;
            //string _Minutfrom = string.Empty;
            //string _Minutto = string.Empty;

            //_HourFrom = Convert.ToString(txthours.Text.Trim());
            //_Hourto = Convert.ToString(txthoursto.Text.Trim());

            //_Minutfrom = Convert.ToString(txtminuts.Text.Trim());
            //_Minutto = Convert.ToString(txtminutto.Text.Trim());

            //if (txthours.TextLength == 1)
            //{
            //    _HourFrom = "0" + Convert.ToString(txthours.Text.Trim());
            //}
            //if (txthoursto.TextLength == 1)
            //{
            //    _Hourto = "0" + Convert.ToString(txthoursto.Text.Trim());

            //}
            //if (txtminuts.TextLength == 1)
            //{
            //    _Minutfrom = "0" + Convert.ToString(txtminuts.Text.Trim());

            //}
            //if (txtminutto.TextLength == 1)
            //{
            //    _Minutto = "0" + Convert.ToString(txtminutto.Text.Trim());

            //}


            //string _fromhourminut = string.Empty;
            //_fromhourminut = _From + " " + _HourFrom + ":" + _Minutfrom;

            //string _tohourminut = string.Empty;
            //_tohourminut = _To + " " + _Hourto + ":" + _Minutto;

            //string _Date = Convert.ToString(Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd/MMM/yyyy"));
            //string _Date1 = Convert.ToString(Convert.ToDateTime(dtpTo.Text.Trim()).ToString("dd/MMM/yyyy"));

            //string _fcyname = string.Empty;
            //if (RBTEURO.Checked == true) { _fcyname = RBTEURO.Text.ToUpper(); }
            //if (RBTUGF.Checked == true) { _fcyname = RBTUGF.Text.ToUpper(); }
            //dt = bal.SearchemployeeBascOnHHMM1("SearchemployeeBascOnHHMM", Convert.ToDateTime(_fromhourminut), Convert.ToDateTime(_tohourminut), _Date, _Date1, _fcyname);
            //if (dt.Rows.Count > 0)
            //{
            //    if (rbtpresent.Checked == true)
            //    {
            //        DataView dv11 = new DataView();
            //        dv11 = dt.DefaultView;
            //        dv11.RowFilter = "Attendance= '" + 'P' + "'";
            //        dt = dv11.ToTable();

            //    }
            //    if (rbtabsent.Checked == true)
            //    {
            //        DataView dv11 = new DataView();
            //        dv11 = dt.DefaultView;
            //        dv11.RowFilter = "Attendance= '" + 'A' + "'";
            //        dt = dv11.ToTable();

            //    }
            //    if (chksearchempid.Checked == true)
            //    {
            //        if (txtsearchempid.Text != "")
            //        {
            //            DataView dv11 = new DataView();
            //            dv11 = dt.DefaultView;
            //            dv11.RowFilter = "EMPID= '" + txtsearchempid.Text.Trim() + "'";
            //            dt = dv11.ToTable();
            //        }
            //        else { MessageBox.Show("Please Mention Employee Id Number"); txtsearchempid.Focus(); }
            //    }
            //    lblcnt.Text = "TOTAL :" + dt.Rows.Count.ToString();
            //    gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);
            //}

        }

        private void chksearchempid_CheckedChanged(object sender, EventArgs e)
        {
            if (chksearchempid.Checked == true)
            {
                pnlsearchempid.Enabled = true; pnlsearchempid.Visible = true;
                txtsearchempid.Text = ""; txtsearchempid.Focus();
            }
            else if (chksearchempid.Checked == false)
            {
                pnlsearchempid.Enabled = false; pnlsearchempid.Visible = true;
                txtsearchempid.Text = ""; txtsearchempid.Focus();
            }
        }

        private void EmployeeAttendanceReport_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty;
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;
            lblcnt.Text = "0";

            //GetPunchingReportbyDatewise
            if (Common.factoryid == 3)
            {
                if (chksearchempid.Checked == true)
                {

                    dt = bal.GetPunchingReportbyDatewisebyempid("GetCheckInoutReportbyDatewisebyempid", _From, _To, Common.factoryid, Convert.ToInt32(txtsearchempid.Text.Trim()));

                }
                else { dt = bal.GetPunchingReportbyDatewise("GetCheckInoutReportbyDatewise", _From, _To, Common.factoryid); }

            }
            else
            {
                if (chksearchempid.Checked == true)
                {

                    dt = bal.EMPLOYEEBASICSALARY_print("EMPLOYEEBASICSALARY_print", _From, _To, Common.factoryid, Convert.ToInt32(txtsearchempid.Text.Trim()));

                }
                else { dt = bal.EMPLOYEEBASICSALARY_print_all("EMPLOYEEBASICSALARY_print_all", _From, _To, Common.factoryid); }

            }
            gvEmpList.DataSource = dt;
            Common.gridcolor2(gvEmpList);
            if (chkPrint.Checked == true)
            {

                if (dt.Rows.Count > 0)
                {
                    if (Common.factoryid == 3)
                    {

                        rptViewer r = new rptViewer();
                        r.View_Report_HR_SalaryReport("DatewiseEachEmployeeYATTENDANCEREPORT", "rpt", dt, "L");
                        //r.View_Report_HR("demoimage", "rpt", dt, "P");
                        r.Show();
                    }
                    else
                    {

                        rptViewer r = new rptViewer();
                        r.View_Report_HR_SalaryReport("EMPLOYEEBASICSALARY", "rpt", dt, "L");
                        //r.View_Report_HR("demoimage", "rpt", dt, "P");
                        r.Show();
                    }

                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty;
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;
            lblcnt.Text = "0";

            //GetPunchingReportbyDatewise


            if (chksearchempid.Checked == true)
            {
                dt = bal.GetPunchingReportbyDatewisebyempid("GetMonthLyReportbyfactoryidbyempid", _From, _To, Common.factoryid, Convert.ToInt32(txtsearchempid.Text.Trim()));

            }
            else { dt = bal.GetPunchingReportbyDatewise("GetMonthLyReportbyfactoryid", _From, _To, Common.factoryid); }

            if (rbtpresent.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dt.DefaultView;
                dv11.RowFilter = "ATTENDANCESTATUS= 'P'";
                dt = dv11.ToTable();

            }

            if (rbtabsent.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dt.DefaultView;
                dv11.RowFilter = "ATTENDANCESTATUS= 'A'";
                dt = dv11.ToTable();

            }
            gvEmpList.DataSource = dt;
            Common.gridcolor2(gvEmpList);
            if (chkPrint.Checked == true)
            {

                if (dt.Rows.Count > 0)
                {

                    rptViewer r = new rptViewer();
                    r.View_Report_HR_SalaryReport("AttendanceReport", "rpt", dt, "L");
                    //r.View_Report_HR("demoimage", "rpt", dt, "P");
                    r.Show();
                }
            }
        }

        private void btnSummary_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty;
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;
            lblcnt.Text = "0";

            //GetPunchingReportbyDatewise

            dt = bal.GetPunchingReportbyDatewise("GetSummaryEachEmployee", _From, _To, Common.factoryid);
            gvEmpList.DataSource = dt;
            Common.gridcolor2(gvEmpList);
            if (chkPrint.Checked == true)
            {

                if (dt.Rows.Count > 0)
                {

                    rptViewer r = new rptViewer();
                    r.View_Report_HR_SalaryReport("EachEmployeeSummary", "rpt", dt, "L");
                    //r.View_Report_HR("demoimage", "rpt", dt, "P");
                    r.Show();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty;
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;
            lblcnt.Text = "0";


            if (chksearchempid.Checked == true)
            {

                dt = bal.getlatereportdatewisebyempid("getlatereportdatewisebyempid", _From, _To, Common.factoryid, Convert.ToInt32(txtsearchempid.Text.Trim()), Convert.ToInt32(_txtSearchMinute.Text.Trim()));

            }
            else { dt = bal.getlatereportdatewise("getlatereportdatewise", _From, _To, Common.factoryid, Convert.ToInt32(_txtSearchMinute.Text.Trim())); }



            gvEmpList.DataSource = dt;
            Common.gridcolor2(gvEmpList);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty;
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;
            lblcnt.Text = "0";

            //GetPunchingReportbyDatewise

            if (chksearchempid.Checked == true)
            {

                dt = bal.EMPLOYEEBASICSALARY_print("GetOvertimeListbyempid", _From, _To, Common.factoryid, Convert.ToInt32(txtsearchempid.Text.Trim()));

            }
            else { dt = bal.EMPLOYEEBASICSALARY_print_all("GetOvertimeListbyallemployee", _From, _To, Common.factoryid); }


            gvEmpList.DataSource = dt;
            Common.gridcolor2(gvEmpList);
            if (chkPrint.Checked == true)
            {

                if (dt.Rows.Count > 0)
                {


                    rptViewer r = new rptViewer();
                    r.View_Report_HR_SalaryReport("EmployeeOvertime", "rpt", dt, "L");
                    //r.View_Report_HR("demoimage", "rpt", dt, "P");
                    r.Show();
                }
            }
        }
    }
}
