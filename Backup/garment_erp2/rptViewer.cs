using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;

namespace garment_erp2
{
    public partial class rptViewer : Form
    {
        public string rpttype, rptpara, rptMenu;

        CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
        CrystalDecisions.CrystalReports.Engine.ReportDocument rpt1 = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
        CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

        public rptViewer()
        {
            InitializeComponent();
        }

        private void rptViewer_Load(object sender, EventArgs e)
        {

        }
        private void rptViewer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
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

        private void LogOn1(CrystalDecisions.CrystalReports.Engine.ReportDocument poReport)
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
                loConnInfo.IntegratedSecurity = true;
                //lsModes1 = lsModes[3].Split('=');
                //loConnInfo.Password = lsModes1[1];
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
        public void View_Report_dataset(string rpttype, string rptpara, DataSet dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/Report/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(dt);

                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }

                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Dock = DockStyle.Fill;
                crystalReportViewer1.Refresh();
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/Report/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(dt);
                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }

                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_PONO_MACHINERY(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/MACHINERY REPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(dt);
                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }
                //myreport.SubReports[0].SetDataSource(subds);
                //rpt.Subreports[0].SetDataSource(
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_PONO_ACCOUNT1_LANDMARK(string rpttype, string rptpara, DataSet dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/ACCOUNTREPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(dt.Tables[0]);

                //crystalReportViewer1.ReportSource = "C:/MainReport.rpt";
                //crystalReportViewer1.Refresh();
                rpt.Refresh();

                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }
                //myreport.SubReports[0].SetDataSource(subds);
                //rpt.Subreports[0].SetDataSource(
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_PONO_ACCOUNT1(string rpttype, string rptpara, DataTable dt, string paperorientation, DataSet ds)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/ACCOUNTREPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(ds.Tables[0]);
                rpt.Subreports[0].SetDataSource(ds.Tables[0]);
                //rpt.SetDataSource(dt);
                //rpt.SetDataSource(ds.Tables[0]);
                //ReportDocument cryRpt = new ReportDocument();
                //cryRpt.Load("C:/Subreport.rpt");
                //cryRpt.SetDataSource(ds.Tables[1]);

                //crystalReportViewer1.ReportSource = "C:/MainReport.rpt";
                //crystalReportViewer1.Refresh();
                rpt.Refresh();

                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }
                //myreport.SubReports[0].SetDataSource(subds);
                //rpt.Subreports[0].SetDataSource(
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_PONO_ACCOUNT_ds(string rpttype, string rptpara, DataSet dt, DataSet dt1, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/ACCOUNTREPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                rpt1.Load(Application.StartupPath + "/ACCOUNTREPORT/" + rpttype + ".rpt");
                LogOn(rpt1);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                //rpt.SetDataSource(dt.Tables[0]);
                rpt.Subreports[0].SetDataSource(dt1.Tables[0]);
                rpt.SetDataSource(dt.Tables[0]);
                //rpt.SetDataSource(dt1.Tables[0]);
                //packinglistsummary.rpt
                //rpt.Subreports[Application.StartupPath + "\\ACCOUNTREPORT\\packinglistsummary.rpt"].SetDataSource(dt1.Tables[0]);
                //rpt.IsSubreport.Equals(true);
                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }

                if (paperorientation == "P") { rpt1.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt1.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }
                //myreport.SubReports[0].SetDataSource(subds);

                crystalReportViewer1.ReportSource = rpt;
                //crystalReportViewer1.ReportSource = rpt1;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_PONO_ACCOUNT(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/ACCOUNTREPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(dt);
                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }
                //myreport.SubReports[0].SetDataSource(subds);
                //rpt.Subreports[0].SetDataSource(
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_PETTYCASH(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/PETTYCASHREPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(dt);
                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }
                //myreport.SubReports[0].SetDataSource(subds);
                //rpt.Subreports[0].SetDataSource(
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_EMTPRINT(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/EMT REPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(dt);
                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }
                //myreport.SubReports[0].SetDataSource(subds);
                //rpt.Subreports[0].SetDataSource(
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_PONO(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/newreport/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(dt);
                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }
                //myreport.SubReports[0].SetDataSource(subds);
                //rpt.Subreports[0].SetDataSource(
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        public void View_Report_EMTACCOUNT(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/ACCOUNTREPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                rpt.SetDataSource(dt);
                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }



                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_PONO11(string rpttype, string rptpara, DataTable dt, string paperorientation, DataSet dtsub)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/newreport/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(dt);
                rpt.Subreports[0].SetDataSource(dtsub.Tables[0]);
                //rpt.Subreports[0].SetDataSource(dtsub.Tables[0]);
                //rpt.OpenSubreport("COLORWISELAYERQTYSUMMARY.rpt").SetDataSource(dtsub.Tables[0]);


                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }

                //CrystalDecisions.CrystalReports.Engine.ReportDocument subreport = myreport.SubReports[0];
                //DataSet subds = GenerateReportData(subreport.Name);
                //myreport.SubReports[0].SetDataSource(subds);



                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_PONO11_POREPORT1(string rpttype, string rptpara, DataTable dt, string paperorientation, DataTable invoiceqty, DataTable szqty, DataTable dtgrade)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/newreport/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.Subreports[0].SetDataSource(dtgrade);
                rpt.Subreports[1].SetDataSource(invoiceqty);
                rpt.Subreports[2].SetDataSource(szqty);
                rpt.SetDataSource(dt);

                //rpt.SetParameterValue("pono", dt.Rows[0]["pono"].ToString());
                //rpt.SetParameterValue("color", dt.Rows[0]["color"].ToString());
                //rpt.Subreports[0].SetDataSource(dtsub.Tables[0]);


                //rpt.SetParameterValue("pono", dt.Rows[0]["pono"].ToString());
                //rpt.Subreports["Copy of POSUMMARYCHART.rpt"].SetDataSource(invoiceqty);

                //rpt.OpenSubreport("Copy of POCONTROLCHARTLIST.rpt");

                //rpt.Subreports[0].SetDataSource(dtsub.Tables[0]);

                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }

                //CrystalDecisions.CrystalReports.Engine.ReportDocument subreport = myreport.SubReports[0];
                //DataSet subds = GenerateReportData(subreport.Name);
                //myreport.SubReports[0].SetDataSource(subds);

                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_PONO11_POREPORT(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/newreport/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);

                rpt.SetDataSource(dt);
                //rpt.SetDataSource(szqty);
                //rpt.SetDataSource(dtgrade);


                //rpt.Subreports[0].SetDataSource(dtsub.Tables[0]);

                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }

                //CrystalDecisions.CrystalReports.Engine.ReportDocument subreport = myreport.SubReports[0];
                //DataSet subds = GenerateReportData(subreport.Name);
                //myreport.SubReports[0].SetDataSource(subds);

                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_PONO1(string rpttype, string rptpara, DataTable dt, string paperorientation, DataTable dtsub)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/newreport/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(dt);
                rpt.Subreports[0].SetDataSource(dtsub);

                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }

                //CrystalDecisions.CrystalReports.Engine.ReportDocument subreport = myreport.SubReports[0];
                //DataSet subds = GenerateReportData(subreport.Name);
                //myreport.SubReports[0].SetDataSource(subds);



                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_PONO1_landmark1(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/newreport/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(dt);

                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }

                //CrystalDecisions.CrystalReports.Engine.ReportDocument subreport = myreport.SubReports[0];
                //DataSet subds = GenerateReportData(subreport.Name);
                //myreport.SubReports[0].SetDataSource(subds);



                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_PONO1_landmark(string rpttype, string rptpara, DataSet dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/newreport/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(dt.Tables[0].ToString());

                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }

                //CrystalDecisions.CrystalReports.Engine.ReportDocument subreport = myreport.SubReports[0];
                //DataSet subds = GenerateReportData(subreport.Name);
                //myreport.SubReports[0].SetDataSource(subds);



                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

    }

}
