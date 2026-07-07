using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;

namespace garment_erp2.ADMIN
{
    public partial class PRODUCTIONSEWINGLINEREPORT : Form
    {
        public string rpttype, rptpara, rptMenu;

        public PRODUCTIONSEWINGLINEREPORT()
        {
            InitializeComponent();
        }
        private void BIND_DAILYREPORT()
        {
            BAL_booking BAL = new BAL_booking();
            DataTable dt = new DataTable();
            gvproductreport.DataSource = dt;
            dt = BAL.dailyreport_productiondashboard("dailyreport_productiondashboard", Convert.ToDateTime(dtpdate.Text).ToString("MM/dd/yyyy").ToString());

            if (chkfrom.Checked == true)
            {
                dt = BAL.dailyreport_productiondashboard_datewise("dailyreport_productiondashboard", Convert.ToDateTime(dtpmasterfrom.Text).ToString("MM/dd/yyyy").ToString(), Convert.ToDateTime(dtpmasterto.Text).ToString("MM/dd/yyyy").ToString());

            }
            if (dt.Rows.Count > 0)
            {


                gvproductreport.DataSource = dt;
                Common.gridcolor1(gvproductreport);
                gvproductreport.Columns["markerid"].Visible = false;
                gvproductreport.Columns[0].Width = 150;
                gvproductreport.Columns[1].Width = 150;
                gvproductreport.Columns[2].Width = 150;
                gvproductreport.Columns[3].Width = 150;
                gvproductreport.Columns[4].Width = 150;
            }
        }
        private void dtpdate_CloseUp(object sender, EventArgs e)
        {
            BIND_DAILYREPORT();
            bind_operationlist();
        }
        private void bind_operationlist()
        {
            DataTable dtoperationlist = new DataTable();
            DataTable dtoperationlist1 = new DataTable();
            BAL_booking BAL = new BAL_booking();
            DataColumn dcop = new DataColumn();


            gvsummary_production.DataSource = dtoperationlist;
            dtoperationlist1 = BAL.GetRelationshipqty("getalloperationlist");
            if (dtoperationlist1.Rows.Count > 0)
            {
                for (int m = 0; m < dtoperationlist1.Rows.Count; m++)
                {
                    dcop = new DataColumn(dtoperationlist1.Rows[m]["operationname"].ToString().ToUpper(), typeof(string));
                    dtoperationlist.Columns.Add(dcop);
                }

                DataColumn dc = new DataColumn();
                dc = new DataColumn("CM VALUE", typeof(string));
                dtoperationlist.Columns.Add(dc);
                gvsummary_production.DataSource = dtoperationlist;

            }
            DataTable dtmarkeridandponoandcolor = new DataTable();

            Int32 i = 0;
            DataTable dtoperationlist11 = new DataTable();
            dtoperationlist11 = BAL.dailyreport_productiondashboard("dailyreport_productiondashboardoperationwise", Convert.ToDateTime(dtpdate.Text).ToString("MM/dd/yyyy").ToString());

            if (chkfrom.Checked == true)
            {
                dtoperationlist11 = BAL.dailyreport_productiondashboard_datewise("dailyreport_productiondashboardoperationwiseanddatewise", Convert.ToDateTime(dtpmasterfrom.Text).ToString("MM/dd/yyyy").ToString(), Convert.ToDateTime(dtpmasterto.Text).ToString("MM/dd/yyyy").ToString());

            }
            //dt = BAL.dailyreport_productiondashboard("dailyreport_productiondashboard", Convert.ToDateTime(dtpdate.Text).ToString("MM/dd/yyyy").ToString());
            DataTable dtachiveqty = new DataTable();
            dtachiveqty = BAL.ACHIVECMVALUE("ACHIVECMVALUE", Convert.ToDateTime(dtpmasterfrom.Text).ToString("MM/dd/yyyy").ToString(), Convert.ToDateTime(dtpmasterto.Text).ToString("MM/dd/yyyy").ToString());

            Int32 _sum = 0;
            DataRow dr_POQTY = dtoperationlist.NewRow();
            int m1 = 0;
            for (m1 = 1; m1 <= (dtoperationlist11.Rows.Count); m1++)
            {
                if (dtoperationlist11.Rows.Count > 0)
                {
                    int mx = 0;
                    mx = gvsummary_production.Columns[dtoperationlist11.Rows[m1 - 1]["operationname"].ToString().Trim()].Index;
                    dr_POQTY[mx] = dtoperationlist11.Rows[m1 - 1]["QTY"].ToString();


                }

            }
            int mx1 = 0;
            mx1 = gvsummary_production.Columns["CM VALUE"].Index;

            dr_POQTY[mx1] = dtachiveqty.Rows[0][0].ToString();

            dtoperationlist.Rows.Add(dr_POQTY);

            gvsummary_production.DataSource = dtoperationlist;
            Common.gridcolor1(gvsummary_production);


            //foreach (DataGridViewRow row in gvsummary_production.Rows)
            //{
            //    row.Height = 18;
            //}

            foreach (DataGridViewColumn COLO in gvsummary_production.Columns)
            {
                COLO.Width = 60;
            }
            //reportViewer1.CRYS
            //rptViewer r = new rptViewer();
            //r.View_Report_PONO("OPERATIONWISEREPOR", "", dtoperationlist, "L");
            //r.Show();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dtsewre = balm.SEWINGLINEREPORT("SEWINGLINEREPORT", Convert.ToDateTime(dtpmasterfrom.Text).ToString("MM/dd/yyyy").ToString(), Convert.ToDateTime(dtpmasterto.Text).ToString("MM/dd/yyyy").ToString());
            View_Report_SEWINGLINE("OPERATIONWISEREPOR", "", dtsewre, "L");


        }
        public void View_Report_SEWINGLINE(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

                rpt.Load(Application.StartupPath + "/NEWReport/" + rpttype + ".rpt");
                LogOn(rpt);
                rpt.SetDataSource(dt);
                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }


                GVSEWINGLINE.ReportSource = rpt;

                GVSEWINGLINE.DisplayGroupTree = false;
                GVSEWINGLINE.Show();

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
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

        private void gvproductreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsummary_production_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void btnmasterSearch_Click(object sender, EventArgs e)
        {
            BIND_DAILYREPORT();
            bind_operationlist();
        }

        private void PRODUCTIONSEWINGLINEREPORT_Load(object sender, EventArgs e)
        {

            this.GVSEWINGLINE.RefreshReport();
        }
    }
}
