using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.CHECK_LIST_ADMIN
{
    public partial class invoicecmreport : Form
    {
        DataTable dtprint = new DataTable();
        DataTable dtsummary = new DataTable();
        public invoicecmreport()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void LogOn(CrystalDecisions.CrystalReports.Engine.ReportDocument poReport)
        {
            string lsMethod = System.Reflection.MethodBase.GetCurrentMethod().Name;
            CrystalDecisions.Shared.ConnectionInfo loConnInfo = new CrystalDecisions.Shared.ConnectionInfo();
            string lsMode = System.Convert.ToString(ConfigurationSettings.AppSettings["Conn"].ToString());
            string[] lsModes;
            string[] lsModes1;
            lsModes = lsMode.Split(';');
            lsModes1 = lsModes[0].Split('=');
            loConnInfo.ServerName = lsModes1[1];
            lsModes1 = lsModes[1].Split('=');
            loConnInfo.DatabaseName = lsModes1[1];
            lsModes1 = lsModes[2].Split('=');
            loConnInfo.UserID = lsModes1[1];

            if (loConnInfo.UserID == "true")
            {
                loConnInfo.IntegratedSecurity = true;
            }
            else
            {
                loConnInfo.IntegratedSecurity = false;
                lsModes1 = lsModes[2].Split('=');
                loConnInfo.Password = lsModes1[1];
            }
            CrystalDecisions.CrystalReports.Engine.Tables loTables;
            //CrystalDecisions.CrystalReports.Engine.Table loTable;
            CrystalDecisions.Shared.TableLogOnInfo loTableLogonInfo;

            loTables = poReport.Database.Tables;

            foreach (CrystalDecisions.CrystalReports.Engine.Table loTable1 in loTables)
            {
                loTableLogonInfo = loTable1.LogOnInfo;
                loTableLogonInfo.ConnectionInfo = loConnInfo;
                loTable1.ApplyLogOnInfo(loTableLogonInfo);
            }

        }
        private string Fetch_Catelog()
        {
            string catelog_name = "";
            string server_name = "";
            string lsMethod = System.Reflection.MethodBase.GetCurrentMethod().Name;
            string lsMode = System.Convert.ToString(ConfigurationSettings.AppSettings["Conn"].ToString());
            string[] lsModes;
            string[] lsModes1;
            lsModes = lsMode.Split(';');
            lsModes1 = lsModes[0].Split('=');
            server_name = lsModes1[1];
            lsModes1 = lsModes[1].Split('=');
            catelog_name = lsModes1[1];
            return catelog_name;
        }

        private void invoicecmreport_Load(object sender, EventArgs e)
        {
            //BIND_INVOICELISTCMCOST(); 
            //BIND_INVOICELISTCMCOST_summary();
            bind_fcyreport();
        }
        private void bind_fcyreport()
        {
            DataTable dt = new DataTable();
            BAL_ADD_TRADING tr = new BAL_ADD_TRADING();
            dt = tr.BIND_BRANDNAME("bind_FCYNAME");
            if (dt.Rows.Count > 0)
            {
                ddlfactoryname.DataSource = dt;
                ddlfactoryname.DisplayMember = "factoryname";
                ddlfactoryname.ValueMember = "fcyid";

            }
        }

        private void BIND_INVOICELISTCMCOST_summary()
        {
            //getpendinginvoicechecklist
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();


            if (chkfrom.Checked == true)
            {
                string _FROM = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
                string _To = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");
                if (rbtshiped.Checked == true)
                {
                    dt = balacc.checkpomisreportdatewise("monthlycmvaluecost_SUMMARY_SHIPED", _FROM, _To);
                }
                else if (rbtreadygoods.Checked == true)
                {
                    dt = balacc.checkpomisreportdatewise("monthlycmvaluecost_SUMMARY_RDYGOODS", _FROM, _To);
                }

            }
            else
            {
                if (rbtshiped.Checked == true)
                {
                    dt = balacc.checklist_pomislist("monthlycmvaluecost");
                }
                else if (rbtreadygoods.Checked == true) { dt = balacc.checklist_pomislist("monthlycmvaluecost1"); }
            }


            if (dt.Rows.Count > 0)
            {

                if (chkfcyname.Checked == true)
                {
                    DataView dtsmp44 = new DataView();
                    dtsmp44 = dt.DefaultView;
                    dtsmp44.RowFilter = "factoryname='" + ddlfactoryname.Text + "'";
                    dt = dtsmp44.ToTable();

                }
                dtsummary = dt;

                GVSUMMARY.DataSource = dt;
                Common.gridcolor2(GVSUMMARY);
            }
        }
        //if (checkBox1.Checked == true)
        //{
        //    GETMONTHGRAPH();
        //}

        private void BIND_INVOICELISTCMCOST()
        {
            //getpendinginvoicechecklist
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.checklist_pomislist("getpendinginvoicechecklist");
            if (dt.Rows.Count > 0)
            {
                GVINVOICELIST.DataSource = dt;
                Common.gridcolor2(GVINVOICELIST);
            }
        }

        private void btnmainmenu_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.checklistmenu E = new checklistmenu();
            this.Close(); E.Show();

            this.WindowState = FormWindowState.Maximized;
        }

        private void GVINVOICELIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVSUMMARY_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_getinvoicelist();
            }
        }

        private void bind_getinvoicelist()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getlinecodeverificationlistBYDATE("getpendinginvoicechecklistbysearchinvoiceno", txtinvoiceno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                GVINVOICELIST.DataSource = dt;
                dtprint = dt;
                Common.gridcolor2(GVINVOICELIST);
            }

        }
        //public void View_Report_MONTHLYREPORT(string rpttype, string rptpara, DataTable dt, string paperorientation)
        //{

        //    try
        //    {

        //        CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
        //        CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

        //        rpt.Load(Application.StartupPath + "/ACCOUNTREPORT/" + rpttype + ".rpt");
        //        LogOn(rpt);
        //        rpt.SetDataSource(dt);
        //        if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
        //        else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }


        //        GVSEWINGLINE.ReportSource = rpt;

        //        GVSEWINGLINE.DisplayGroupTree = false;
        //        GVSEWINGLINE.ShowGroupTreeButton = false;
        //        GVSEWINGLINE.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;

        //        GVSEWINGLINE.Show();

        //    }
        //    catch (Exception ex)
        //    { MessageBox.Show(ex.Message, "Error"); }
        //}

        private void button1_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            GVINVOICELIST.DataSource = dt;

            if (rbtshiped.Checked == true)
            {
                if (chkfrom.Checked == true)
                {
                    string _FROM = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
                    string _To = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");

                    dt = balacc.checkpomisreportdatewise("searchgetpendinginvoicechecklistbysearchinvoiceno", _FROM, _To);

                    if (dt.Rows.Count > 0)
                    {
                        if (chkfcyname.Checked == true)
                        {
                            DataView dtsmp44 = new DataView();
                            dtsmp44 = dt.DefaultView;
                            dtsmp44.RowFilter = "factoryname='" + ddlfactoryname.Text + "'";
                            dt = dtsmp44.ToTable();

                        }
                        dtprint = dt;
                        GVINVOICELIST.DataSource = dt;
                        Common.gridcolor2(GVINVOICELIST);
                    }
                }

                dtprint = dt;
                BIND_INVOICELISTCMCOST_summary();

            }
            else if (rbtreadygoods.Checked == true)
            {
                if (chkfrom.Checked == true)
                {
                    string _FROM = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
                    string _To = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");

                    dt = balacc.checkpomisreportdatewise("searchgetpendinginvoicechecklistbysearchinvoiceno1", _FROM, _To);

                    if (dt.Rows.Count > 0)
                    {
                        if (chkfcyname.Checked == true)
                        {
                            DataView dtsmp44 = new DataView();
                            dtsmp44 = dt.DefaultView;
                            dtsmp44.RowFilter = "factoryname='" + ddlfactoryname.Text + "'";
                            dt = dtsmp44.ToTable();

                        }

                        GVINVOICELIST.DataSource = dt;
                        Common.gridcolor2(GVINVOICELIST);
                    }
                }
                dtprint = dt;
                BIND_INVOICELISTCMCOST_summary();


            }


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            //if (checkBox1.Checked == true)
            //{
            //    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //    DataTable dt = new DataTable();
            //    GVINVOICELIST.DataSource = dt;

            //    if (rbtshiped.Checked == true)
            //    {
            //        if (chkfrom.Checked == true)
            //        {
            //            string _FROM = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
            //            string _To = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");

            //            dt = balacc.checkpomisreportdatewise("searchgetpendinginvoicechecklistbysearchinvoiceno", _FROM, _To);

            //            if (dt.Rows.Count > 0)
            //            {
            //                if (chkfcyname.Checked == true)
            //                {
            //                    DataView dtsmp44 = new DataView();
            //                    dtsmp44 = dt.DefaultView;
            //                    dtsmp44.RowFilter = "factoryname='" + ddlfactoryname.Text + "'";
            //                    dt = dtsmp44.ToTable();

            //                }

            //                GVINVOICELIST.DataSource = dt;
            //                Common.gridcolor2(GVINVOICELIST);
            //            }
            //        }
            //        string _FROM1 = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
            //        string _To1 = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");

            //        dt = balacc.checkpomisreportdatewise("reportsearchgetpendinginvoicechecklistbysearchinvoiceno", _FROM1, _To1);


            //    }
            //    else if (rbtreadygoods.Checked == true)
            //    {
            //        if (chkfrom.Checked == true)
            //        {
            //            string _FROM = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
            //            string _To = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");

            //            dt = balacc.checkpomisreportdatewise("searchgetpendinginvoicechecklistbysearchinvoiceno1", _FROM, _To);

            //            if (dt.Rows.Count > 0)
            //            {
            //                if (chkfcyname.Checked == true)
            //                {
            //                    DataView dtsmp44 = new DataView();
            //                    dtsmp44 = dt.DefaultView;
            //                    dtsmp44.RowFilter = "factoryname='" + ddlfactoryname.Text + "'";
            //                    dt = dtsmp44.ToTable();

            //                }

            //                GVINVOICELIST.DataSource = dt;
            //                Common.gridcolor2(GVINVOICELIST);
            //            }
            //        }
            //        string _FROM1 = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
            //        string _To1 = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");

            //        dt = balacc.checkpomisreportdatewise("reportsearchgetpendinginvoicechecklistbysearchinvoiceno1", _FROM1, _To1);


            //    }
            //    BIND_INVOICELISTCMCOST_summary();
            //}


        }

        private void GETMONTHGRAPH()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();

            string _FROM1 = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
            string _To1 = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");
            if (rbtreadygoods.Checked == true)
            {
                dt = balacc.checkpomisreportdatewise("getgraphbyshipmode1", _FROM1, _To1);
            }
            else if (rbtshiped.Checked == true)
            {
                dt = balacc.checkpomisreportdatewise("getgraphbyshipmode", _FROM1, _To1);
            }
            if (chkfcyname.Checked == true)
            {
                DataView dtsmp44 = new DataView();
                dtsmp44 = dt.DefaultView;
                dtsmp44.RowFilter = "factoryname='" + ddlfactoryname.Text + "'";
                dt = dtsmp44.ToTable();

            }


            //View_Report_MONTHLYREPORT("CMVALUEREPORT", "", dt, "L");
        }

        private void GVSUMMARY_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            this.Enabled = true;
            rptViewer r = new rptViewer();
            //r.View_Report_PONO11_POREPORT1("POCONTROLCHARTLIST", "", dtPOCONTROL, "L", INVOICEQTY, SZQTY, dtGRADE, powisereserveqty);
            //r.View_Report_PONO11_POREPORT1("Copy (2) of POCONTROLCHARTLIST", "", dtPOCONTROL, "L", INVOICEQTY, SZQTY, dtGRADE, powisereserveqty);
            DataTable dt1 = new DataTable();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            if (chkfrom.Checked == true)
            {
                string _FROM = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
                string _To = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");

                dt1 = balacc.GetFundReportbydatewise("GetFundReportbydatewise", _FROM, _To);
            }
            r.View_Report_PONO11_POREPORT1("Cm_VALUE_REPORT - Copy", "", dtprint, dt1, "L");
            r.Show();

        }

        private void btnPrint_Summary_Click(object sender, EventArgs e)
        {
            this.Enabled = true;
            rptViewer r = new rptViewer();
            r.View_Report_PONO11_POREPORT("Cm_VALUE_REPORT", "", dtsummary, "L");
            r.Show();

        }
    }
}
