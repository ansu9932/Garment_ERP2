using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS
{
    public partial class SalaryReport : Form
    {
        DataTable dtmerge = new DataTable();

        public SalaryReport()
        {
            InitializeComponent();
        }

        private void SalaryReport_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            contro_disable();
            bind_section();
        }

        private void bind_section()
        {
            bal_add_employee balemp = new bal_add_employee();
            DataTable dt = new DataTable();

            dt = balemp.bind_sectionemployee("bind_sectionemployee");
            if (dt.Rows.Count > 0)
            {
                cmbSection.DataSource = dt;
                cmbSection.DisplayMember = "section";
                cmbSection.ValueMember = "section";

            }
        }

        private void contro_enable()
        {
            dtpdate.Enabled = true;
            dtpfrom.Enabled = true;
            dtpto.Enabled = true;
            txtempid.Enabled = true;
            cmbSection.Enabled = true;
            txtopno.Enabled = true;
        }
        private void contro_disable()
        {
            dtpdate.Enabled = false;
            dtpfrom.Enabled = false;
            dtpto.Enabled = false;
            txtempid.Enabled = false;
            cmbSection.Enabled = false;
            txtopno.Enabled = false;
        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true) { dtpdate.Enabled = true; dtpdate.Focus(); }
            else if (chkdate.Checked == false) { dtpdate.Enabled = false; }
        }

        private void chkfrom_CheckedChanged(object sender, EventArgs e)
        {
            if (chkfrom.Checked == true)
            {
                dtpfrom.Enabled = true;
                dtpto.Enabled = true;
                dtpfrom.Focus();
                chkdate.Checked = false;
            }
            else if (chkfrom.Checked == false)
            {
                dtpto.Enabled = false; dtpfrom.Enabled = false;
            }
        }

        private void chkempid_CheckedChanged(object sender, EventArgs e)
        {
            if (chkempid.Checked == true)
            {
                txtempid.Enabled = true; txtempid.Focus(); txtempid.Text = "";
            }
            else if (chkempid.Checked == false)
            {
                txtempid.Enabled = false; txtempid.Text = "";
            }
        }

        private void btnviewreport_Click(object sender, EventArgs e)
        {
            //view salary report

            gvdatewisesummary.DataSource = null;
            gvposummary.DataSource = null;
            gvsalaryreport.DataSource = null;
            DataTable dtmain = new DataTable();
            DataTable dtmainsummary = new DataTable();

            DataTable dt = new DataTable();
            bal_add_employee balemp = new bal_add_employee();

            if (chkdate.Checked == true)
            {
                balemp = new bal_add_employee();

                string _from = Convert.ToString(Convert.ToDateTime(dtpdate.Text.Trim()).ToString("MM/dd/yyyy"));
                string _to = Convert.ToString(Convert.ToDateTime(dtpdate.Text.Trim()).ToString("MM/dd/yyyy"));
                dt = balemp.SearchSalaryReportbydatewise_Fcyid("SearchSalaryReportbydatewise", _from, _to,Common.factoryid);
                dtmain = dt;
                dtmainsummary = balemp.SearchSalaryReportbydatewise_Fcyid("SearchSalaryReportbydatewise_SUMMARY", _from, _to, Common.factoryid);
                gvdatewisesummary.DataSource = dtmainsummary;

            }
            if (chkfrom.Checked == true)
            {
                balemp = new bal_add_employee();

                string _from = Convert.ToString(Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("MM/dd/yyyy"));
                string _to = Convert.ToString(Convert.ToDateTime(dtpto.Text.Trim()).ToString("MM/dd/yyyy"));

                dt = balemp.SearchSalaryReportbydatewise_Fcyid("SearchSalaryReportbydatewise", _from, _to,Common.factoryid);
                
                dtmainsummary = balemp.SearchSalaryReportbydatewise_Fcyid("SearchSalaryReportbydatewise_SUMMARY", _from, _to,Common.factoryid);
                gvdatewisesummary.DataSource = dtmainsummary;
                Common.gridcolor2(gvdatewisesummary);

                dtmain = dt;
            }
            if (chkpono.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {
                    DataView dv11 = new DataView();
                    dv11 = dtmain.DefaultView;
                    dv11.RowFilter = "pono= '" + Convert.ToInt32(txtpono.Text.Trim().ToString()) + "'";
                    dt = dv11.ToTable();
                    dtmain = dt;
                    DataTable dtposummary = new DataTable();

                    dtposummary = balemp.SearchSalaryReportbypono_FactoryID("SearchSalaryReportbypono_SUMMARY", Convert.ToInt32(txtpono.Text.Trim().ToString()),Common.factoryid);
                    gvposummary.DataSource = dtposummary;
                    Common.gridcolor2(gvposummary);
                    groupBox2.Text = "PO  WISE SUMMARY";
                }
                else
                {
                    balemp = new bal_add_employee();

                    dt = balemp.SearchSalaryReportbypono_FactoryID("SearchSalaryReportbypono", Convert.ToInt32(txtpono.Text.Trim().ToString()),Common.factoryid);
                    dtmain = dt;
                    DataTable dtposummary = new DataTable();

                    dtposummary = balemp.SearchSalaryReportbypono_FactoryID("SearchSalaryReportbypono_SUMMARY", Convert.ToInt32(txtpono.Text.Trim().ToString()),Common.factoryid);
                    gvposummary.DataSource = dtposummary;
                    Common.gridcolor2(gvposummary);
                    groupBox2.Text = "PO  WISE SUMMARY";
                }
            }
            if (chkempid.Checked == true)
            {

                if (dt.Rows.Count > 0)
                {
                    DataView dv11 = new DataView();
                    dv11 = dtmain.DefaultView;
                    dv11.RowFilter = "empid= '" + Convert.ToInt32(txtempid.Text.Trim().ToString()) + "'";
                    dt = dv11.ToTable();
                    dtmain = dt;

                    DataTable dtmainempsummary = new DataTable();

                    dtmainempsummary = balemp.SearchSalaryReportbyempid_fcyid("SearchSalaryReportbyempid_SUMMARY", Convert.ToInt32(txtempid.Text.Trim().ToString()),Common.factoryid);
                    gvposummary.DataSource = dtmainempsummary;
                    Common.gridcolor2(gvposummary);
                    groupBox2.Text = "EMPNAME WISE SUMMARY";

                }
                else
                {
                    balemp = new bal_add_employee();

                    dt = balemp.SearchSalaryReportbyempid_fcyid("SearchSalaryReportbyempid", Convert.ToInt32(txtempid.Text.Trim().ToString()),Common.factoryid);
                    dtmainsummary = balemp.SearchSalaryReportbyempid_fcyid("SearchSalaryReportbyempid_SUMMARY", Convert.ToInt32(txtempid.Text.Trim().ToString()),Common.factoryid);
                    dtmain = dt;

                    DataTable dtmainempsummary = new DataTable();

                    dtmainempsummary = balemp.SearchSalaryReportbyempid_fcyid("SearchSalaryReportbyempid_SUMMARY", Convert.ToInt32(txtempid.Text.Trim().ToString()),Common.factoryid);
                    gvposummary.DataSource = dtmainempsummary;
                    Common.gridcolor2(gvposummary);
                    groupBox2.Text = "EMP WISE SUMMARY";
                }
            }
            if (CHKMONTHLYREPORT.Checked == true)
            {
                if (CHKSECTION.Checked == true)
                {
                    balemp = new bal_add_employee();
                    string _from = Convert.ToString(Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("MM/dd/yyyy"));
                    string _to = Convert.ToString(Convert.ToDateTime(dtpto.Text.Trim()).ToString("MM/dd/yyyy"));

                    dt = balemp.SearchSalaryReportbydatewise_Fcyid("SearchSalaryReportbydatewise_SUMMARYBYEMPIDwITHsECTIONwISE", _from, _to,Common.factoryid);
                    dtmain = dt;

                    DataView dv11 = new DataView();
                    dv11 = dtmain.DefaultView;
                    dv11.RowFilter = "section= '" + Convert.ToString(cmbSection.Text.Trim().ToString()) + "'";
                    dt = dv11.ToTable();
                    dtmain = dt;

                    DataTable dtposummary = new DataTable();

                    dtposummary = balemp.SearchSalaryReportbydatewise_Fcyid("SearchSalaryReportbydatewise_SUMMARYWithSection", _from, _to,Common.factoryid);

                    DataView dv111 = new DataView();
                    dv111 = dtposummary.DefaultView;
                    dv111.RowFilter = "section= '" + Convert.ToString(cmbSection.Text.Trim().ToString()) + "'";
                    dtposummary = dv111.ToTable();

                    gvposummary.DataSource = dtposummary;
                    Common.gridcolor2(gvposummary);
                    groupBox2.Text = "PO  WISE SUMMARY";


                }
                else
                {
                    balemp = new bal_add_employee();
                    string _from = Convert.ToString(Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("MM/dd/yyyy"));
                    string _to = Convert.ToString(Convert.ToDateTime(dtpto.Text.Trim()).ToString("MM/dd/yyyy"));

                    dt = balemp.SearchSalaryReportbydatewise_Fcyid("SearchSalaryReportbydatewise_SUMMARYBYEMPID", _from, _to,Common.factoryid);
                    dtmain = dt;
                    DataTable dtposummary = new DataTable();

                    dtposummary = balemp.SearchSalaryReportbydatewise_Fcyid("SearchSalaryReportbydatewise_SUMMARYBYMONTHLY", _from, _to,Common.factoryid);
                    gvposummary.DataSource = dtposummary;
                    Common.gridcolor2(gvposummary);
                    groupBox2.Text = "PO  WISE SUMMARY";

                }
            }
            if (dtmain.Rows.Count > 0)
            {

                if (chkopno.Checked == true)
                {
                    DataTable dtmain1 = new DataTable();
                    DataView dv11 = new DataView();
                    dv11 = dtmain.DefaultView;
                    dv11.RowFilter = "opno= '" + Convert.ToInt32(txtopno.Text.Trim().ToString()) + "'";
                    dtmain1 = dv11.ToTable();
                    dtmain = dtmain1;
                }
                if (CHKSECTION.Checked == true)
                {
                    DataTable dtmain1 = new DataTable();
                    DataView dv11 = new DataView();
                    dv11 = dtmain.DefaultView;
                    dv11.RowFilter = "section= '" + (cmbSection.Text.Trim().ToString()) + "'";
                    dtmain1 = dv11.ToTable();
                    dtmain = dtmain1;

                }
                dtmerge = dtmain;
                gvsalaryreport.DataSource = dtmain;
                gvsalaryreport.Columns["EMPIMAGE"].Visible = false;
                Common.gridcolor2(gvsalaryreport);
                gvsalaryreport.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }


        }

        private void dtpdate_CloseUp(object sender, EventArgs e)
        {

        }

        private void chkpono_CheckedChanged(object sender, EventArgs e)
        {
            if (chkpono.Checked == true) { txtpono.Enabled = true; txtpono.Focus(); }
            else if (chkpono.Checked == false) { txtpono.Enabled = false; }
        }

        private void gvsalaryreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            if (CHKMONTHLYREPORT.Checked == false)
            {

                rptViewer rpt = new rptViewer();
                rpt.View_Report_HRMS("OPNOANDPOWISESALARY", "", dtmerge, "P");
                rpt.Show();
            }
            else
            {

                rptViewer rpt = new rptViewer();
                rpt.View_Report_HRMS("OPNOANDPOWISESALARYBYEMPNAME", "", dtmerge, "P");
                rpt.Show();
            }
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { btnviewreport.PerformClick(); }
        }

        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { btnviewreport.PerformClick(); }
        }

        private void chkopno_CheckedChanged(object sender, EventArgs e)
        {
            if (chkopno.Checked == true) { txtopno.Enabled = true; txtopno.Focus(); }
            else if (chkopno.Checked == false) { txtopno.Enabled = false; }
        }

        private void CHKSECTION_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKSECTION.Checked == true) { cmbSection.Enabled = true; cmbSection.Focus(); }
            else if (CHKSECTION.Checked == false) { cmbSection.Enabled = false; }
        }

        private void dtpfrom_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { btnviewreport.PerformClick(); }
        }

        private void dtpto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { btnviewreport.PerformClick(); }
        }

        private void dtpdate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { btnviewreport.PerformClick(); }
        }

        private void cmbSection_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { btnviewreport.PerformClick(); }
        }

        private void txtopno_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void CHKMONTHLYREPORT_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { btnviewreport.PerformClick(); }
        }

        private void txtopno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { btnviewreport.PerformClick(); }
        }

        private void CHKMONTHLYREPORT_CheckedChanged(object sender, EventArgs e)
        {
            btnviewreport.PerformClick();
        }
    }
}
