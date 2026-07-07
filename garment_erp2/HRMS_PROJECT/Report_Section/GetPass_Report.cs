using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Report_Section
{
    public partial class GetPass_Report : Form
    {
        DataTable dtmain = new DataTable();
        public GetPass_Report()
        {
            InitializeComponent();
        }

        private void gvEmpList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GetPass_Report_Load(object sender, EventArgs e)
        {
            GetPass_reportList();
            GetPass_reportList_Summary();
            dtpFrom.Enabled = false;
            dtpTo.Enabled = false;
            txtsearchempid.Enabled = false;
            this.WindowState = FormWindowState.Maximized;
        }

        private void GetPass_reportList()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetDisplinaryList_Report("GetPass_Report");
            gvEmpList.DataSource = dt;
            Common.gridcolor2(gvEmpList);

        }
        private void GetPass_reportList_Summary()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetDisplinaryList_Report("GetPass_Report_Summary");
            gvsummary.DataSource = dt;
            Common.gridcolor2(gvsummary);

        }

        private void chkFrom_CheckedChanged(object sender, EventArgs e)
        {
            if (chkFrom.Checked == true)
            {
                dtpFrom.Enabled = true; dtpTo.Enabled = true;
                dtpFrom.Focus();
            }
            else if (chkFrom.Checked == false)
            {
                dtpFrom.Enabled = false; dtpTo.Enabled = false;
            }
        }

        private void chksearchempid_CheckedChanged(object sender, EventArgs e)
        {
            if (chksearchempid.Checked == true)
            {
                txtsearchempid.Enabled = true; txtsearchempid.Focus();
            }
            else if (chksearchempid.Checked == false)
            {
                txtsearchempid.Enabled = false; txtsearchempid.Text = "";
            }
        }

        private void btnSearchDisiplinaryReport_Click(object sender, EventArgs e)
        {
            if (chkFrom.Checked == true)
            {
                //GetDisplinaryList_Report_FromTo

                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                gvEmpList.DataSource = dt;
                string _from = Convert.ToDateTime(dtpFrom.Text).ToString("dd/MMM/yyyy");
                string _to = Convert.ToDateTime(dtpTo.Text).ToString("dd/MMM/yyyy");
                dt = bal.GetDisplinaryList_Report_FromTo("GetPassList_Report_FromTo", _from, _to);
                gvEmpList.DataSource = dt;
                dtmain = dt;
                Common.gridcolor2(gvEmpList);
            }
            else if (chksearchempid.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                gvEmpList.DataSource = dt;
                dt = bal.GetDisplinaryList_Report_EmpID("GetPassList_Report_EmpID", Convert.ToInt32(txtsearchempid.Text.Trim()));
                gvEmpList.DataSource = dt;
                dtmain = dt;
                Common.gridcolor2(gvEmpList);
            }
            else
            {
                GetPass_reportList();
                GetPass_reportList_Summary();
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }
    }
}
