using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
// using Microsoft.SqlServer.Replication;


namespace garment_erp2.HRMS_PROJECT.Employee
{

    public partial class EmployeeReport : Form
    {
    
        public EmployeeReport()
        {
            InitializeComponent();
        }
        
        
        private void btnSearchEmployee_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            DataTable dtSUMMARY = new DataTable();
            gvsummary.DataSource = dtSUMMARY;
            string _From = string.Empty;
            string _To = string.Empty;
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd/MMM/yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).ToString("dd/MMM/yyyy");
            gvEmpList.DataSource = dt;
            lblcnt.Text = "0";
            if (rbtAll.Checked == true)
            {


                if (rbtdateofjoinning.Checked == true)
                {
                    dt = bal.SearchEmployeeReport("SearchEmployeeReportbydateofjoinning", _From, _To);
                }
                else if (rbtpassportexpiredate.Checked == true)
                {
                    dt = bal.SearchEmployeeReport("SearchEmployeeReportbypassportexpiredate", _From, _To);
                }

                else if (rbtvisaexpiredate.Checked == true)
                {
                    dt = bal.SearchEmployeeReport("SearchEmployeeReportbyexpirevisadate", _From, _To);
                }
                lblcnt.Text = "TOTAL :" + dt.Rows.Count.ToString();
                gvEmpList.DataSource = dt;
                Common.gridcolor2(gvEmpList);
                gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }

            if (rbtEuro.Checked == true)
            {


                if (rbtdateofjoinning.Checked == true)
                {
                    dt = bal.SearchEmployeeReport1("SearchEmployeeReportbydateofjoinning", _From, _To, rbtEuro.Text.Trim());
                    dtSUMMARY = bal.SearchEmployeeReport1("SearchEmployeeReportbydateofjoinning", _From, _To, rbtEuro.Text.Trim());
                    gvsummary.DataSource = dtSUMMARY;
                    Common.gridcolor2(gvsummary);

                }
                else if (rbtpassportexpiredate.Checked == true)
                {
                    dt = bal.SearchEmployeeReport1("SearchEmployeeReportbypassportexpiredate", _From, _To,rbtEuro.Text.Trim());
                    dtSUMMARY = bal.SearchEmployeeReport1("SearchEmployeeReportbypassportexpiredate_SUMMARY", _From, _To, rbtEuro.Text.Trim());
                    gvsummary.DataSource = dtSUMMARY;
                    Common.gridcolor2(gvsummary);
                }

                else if (rbtvisaexpiredate.Checked == true)
                {
                    dt = bal.SearchEmployeeReport1("SearchEmployeeReportbyexpirevisadate", _From, _To,rbtEuro.Text.Trim());
                    dtSUMMARY = bal.SearchEmployeeReport1("SearchEmployeeReportbyexpirevisadate_SUMMARY", _From, _To, rbtEuro.Text.Trim());
                    gvsummary.DataSource = dtSUMMARY;
                    Common.gridcolor2(gvsummary);
                }

                lblcnt.Text = "TOTAL :" + dt.Rows.Count.ToString();
                gvEmpList.DataSource = dt;
                Common.gridcolor2(gvEmpList);
                gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }

            if (rbtUGF.Checked == true)
            {



                if (rbtdateofjoinning.Checked == true)
                {
                    dt = bal.SearchEmployeeReport1("SearchEmployeeReportbydateofjoinning", _From, _To, rbtUGF.Text.Trim());
                    dtSUMMARY = bal.SearchEmployeeReport1("SearchEmployeeReportbydateofjoinning", _From, _To, rbtUGF.Text.Trim());
                    gvsummary.DataSource = dtSUMMARY;
                    Common.gridcolor2(gvsummary);

                }
                else if (rbtpassportexpiredate.Checked == true)
                {
                    dt = bal.SearchEmployeeReport1("SearchEmployeeReportbypassportexpiredate", _From, _To, rbtUGF.Text.Trim());
                    dtSUMMARY = bal.SearchEmployeeReport1("SearchEmployeeReportbypassportexpiredate_SUMMARY", _From, _To, rbtUGF.Text.Trim());
                    gvsummary.DataSource = dtSUMMARY;
                    Common.gridcolor2(gvsummary);
                }

                else if (rbtvisaexpiredate.Checked == true)
                {
                    dt = bal.SearchEmployeeReport1("SearchEmployeeReportbyexpirevisadate", _From, _To, rbtUGF.Text.Trim());
                    dtSUMMARY = bal.SearchEmployeeReport1("SearchEmployeeReportbyexpirevisadate_SUMMARY", _From, _To, rbtUGF.Text.Trim());
                    gvsummary.DataSource = dtSUMMARY;
                    Common.gridcolor2(gvsummary);
                }

                lblcnt.Text = "TOTAL :" + dt.Rows.Count.ToString();
                gvEmpList.DataSource = dt;
                Common.gridcolor2(gvEmpList);
                gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
        }

        private void gvEmpList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void EmployeeReport_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
