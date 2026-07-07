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
                lsModes1 = lsModes[3].Split('=');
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
        public void View_Report_outsideshopprint(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/PURCHASE ORDER OUT SIDE SHOP/outsideshopprint/" + rpttype + ".rpt");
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
        public void View_Report_HR_SalaryReport(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/HRMS_PROJECT/SalaryReport/" + rpttype + ".rpt");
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

        public void View_Report_HR_PaymentReport(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/HRMS_PROJECT/PaymentReport/" + rpttype + ".rpt");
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

        public void View_Report_HR(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/HRMS_PROJECT/HRREPORT/" + rpttype + ".rpt");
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

        public void View_Report(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                bool isFabricPurchaseReport = rpttype == "fabricpurchaseorder1"
                    || rpttype == "fabricpurchaseorder2"
                    || rpttype == "fabricforcastprint";

                if (rpttype == "fabricpurchaseorder1")
                {
                    rpt = new garment_erp2.Report.fabricpurchaseorder1();
                }
                else if (rpttype == "fabricpurchaseorder2")
                {
                    rpt = new garment_erp2.Report.fabricpurchaseorder2();
                }
                else if (rpttype == "fabricforcastprint")
                {
                    rpt = new garment_erp2.Report.fabricforcastprint();
                }
                else
                {
                    rpt.Load(Application.StartupPath + "/Report/" + rpttype + ".rpt");
                }

                if (isFabricPurchaseReport)
                {
                    // Push-model embedded reports must NOT have a database logon applied.
                    // Applying LogOn forces Crystal to replace the saved connection
                    // ("Failed to load database information"). Instead, push the
                    // DataTable using the schema-matching helper.
                    SetFabricPurchaseReportDataSource(rpt, dt, "fabricbookingdetails2");
                }
                else
                {
                    LogOn(rpt);
                    //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                    //ConInfo.ConnectionInfo.UserID = "";
                    //ConInfo.ConnectionInfo.Password = "access001";
                    //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                    //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                    //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                    rpt.SetDataSource(dt);
                }
                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }

                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
{
    MessageBox.Show(ex.ToString(), "Crystal Reports Error");
}
        }

        private void SetFabricPurchaseReportDataSource(CrystalDecisions.CrystalReports.Engine.ReportDocument report, DataTable source, string fallbackTableName)
        {
            List<string> errors = new List<string>();
            DataTable compatibleSource = CreateFabricPurchaseCompatibleSource(source);
            DataTable table = compatibleSource.Copy();
            table.TableName = GetFirstReportTableName(report, fallbackTableName);

            try
            {
                report.SetDataSource(table);
                return;
            }
            catch (Exception ex)
            {
                errors.Add("DataTable: " + ex.Message);
            }

            try
            {
                report.SetDataSource(CreateReportDataSet(report, compatibleSource, fallbackTableName));
                return;
            }
            catch (Exception ex)
            {
                errors.Add("DataSet: " + ex.Message);
            }

            try
            {
                foreach (CrystalDecisions.CrystalReports.Engine.Table reportTable in report.Database.Tables)
                {
                    DataTable copy = compatibleSource.Copy();
                    copy.TableName = reportTable.Name;
                    reportTable.SetDataSource(copy);
                }
                return;
            }
            catch (Exception ex)
            {
                errors.Add("Report tables: " + ex.Message);
            }

            throw new Exception("Unable to set the fabric purchase report datasource." + Environment.NewLine
                + "Report tables: " + GetReportTableList(report) + Environment.NewLine
                + "Data columns: " + GetDataColumnList(compatibleSource) + Environment.NewLine
                + string.Join(Environment.NewLine, errors.ToArray()));
        }

        private DataTable CreateFabricPurchaseCompatibleSource(DataTable source)
        {
            DataTable table = source.Copy();

            AddAliasColumn(table, "width(1)", "width");
            AddAliasColumn(table, "weight(1)", "weight");
            AddAliasColumn(table, "width_1", "width");
            AddAliasColumn(table, "weight_1", "weight");
            AddAliasColumn(table, "SHIPPINGDATE", "vesselsailingdate");
            AddAliasColumn(table, "shippingdate", "vesselsailingdate");

            return table;
        }

        private void AddAliasColumn(DataTable table, string aliasColumnName, string sourceColumnName)
        {
            if (table.Columns.Contains(aliasColumnName) || !table.Columns.Contains(sourceColumnName))
            {
                return;
            }

            table.Columns.Add(aliasColumnName, table.Columns[sourceColumnName].DataType);

            foreach (DataRow row in table.Rows)
            {
                row[aliasColumnName] = row[sourceColumnName];
            }
        }

        private string GetFirstReportTableName(CrystalDecisions.CrystalReports.Engine.ReportDocument report, string fallbackTableName)
        {
            if (report.Database.Tables.Count > 0 && !string.IsNullOrEmpty(report.Database.Tables[0].Name))
            {
                return report.Database.Tables[0].Name;
            }

            return fallbackTableName;
        }

        private DataSet CreateReportDataSet(CrystalDecisions.CrystalReports.Engine.ReportDocument report, DataTable source, string fallbackTableName)
        {
            DataSet ds = new DataSet();
            List<string> tableNames = new List<string>();

            foreach (CrystalDecisions.CrystalReports.Engine.Table table in report.Database.Tables)
            {
                AddReportTableName(tableNames, table.Name);
                AddReportTableName(tableNames, table.Location);
            }

            foreach (CrystalDecisions.CrystalReports.Engine.ReportDocument subReport in report.Subreports)
            {
                foreach (CrystalDecisions.CrystalReports.Engine.Table table in subReport.Database.Tables)
                {
                    AddReportTableName(tableNames, table.Name);
                    AddReportTableName(tableNames, table.Location);
                }
            }

            AddReportTableName(tableNames, fallbackTableName);

            foreach (string tableName in tableNames)
            {
                DataTable copy = source.Copy();
                copy.TableName = tableName;
                ds.Tables.Add(copy);
            }

            return ds;
        }

        private string GetReportTableList(CrystalDecisions.CrystalReports.Engine.ReportDocument report)
        {
            List<string> tableNames = new List<string>();

            foreach (CrystalDecisions.CrystalReports.Engine.Table table in report.Database.Tables)
            {
                AddReportTableName(tableNames, table.Name);
                AddReportTableName(tableNames, table.Location);
            }

            return string.Join(", ", tableNames.ToArray());
        }

        private string GetDataColumnList(DataTable source)
        {
            List<string> columnNames = new List<string>();

            foreach (DataColumn column in source.Columns)
            {
                columnNames.Add(column.ColumnName);
            }

            return string.Join(", ", columnNames.ToArray());
        }

        private void AddReportTableName(List<string> tableNames, string tableName)
        {
            if (!string.IsNullOrEmpty(tableName) && !tableNames.Contains(tableName))
            {
                tableNames.Add(tableName);
            }
        }

        public void View_Report_TradingReport(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/TradingReport/" + rpttype + ".rpt");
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
        public void View_Report_hrmrs_vacation(string rpttype, string rptpara, DataSet dt, DataSet dt1, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/HRMS_PROJECT/HRREPORT/" + rpttype + ".rpt");
                LogOn(rpt);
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
        public void View_Report_hrmrs_FoodAllownace(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/HRMS_PROJECT/SalaryReport/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.SetDataSource(dt);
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
        public void View_Report_hrmrs_LeaveSalaryGraduity(string rpttype, string rptpara, DataTable dt, DataTable dt1, DataTable dt11, DataTable dt111, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/HRMS_PROJECT/SalaryReport/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                //rpt.SetDataSource(dt.Tables[0]);
                rpt.Subreports[0].SetDataSource(dt111);
                rpt.Subreports[1].SetDataSource(dt1);
                rpt.Subreports[2].SetDataSource(dt11);

                rpt.SetDataSource(dt);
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
        public void GetInvoiceListbyLandmarkVAT(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                crystalReportViewer1.ResetText();
                rpt.Load(Application.StartupPath + "/AccountVatTaxInvoice/" + rpttype + ".rpt");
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


        public void View_Report_PONO_ACCOUNT(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                crystalReportViewer1.ResetText();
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
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;


            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        public void View_Report_PONO_ACCOUNT_INDIA(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                crystalReportViewer1.ResetText();
                rpt.Load(Application.StartupPath + "/INDIAFCY_ACCOUNTREPORT/" + rpttype + ".rpt");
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

                //ExportToPDF(rpt, dt);


            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        private void ExportToPDF(CrystalDecisions.CrystalReports.Engine.ReportDocument rpt, DataTable dt)
        {
            string _fname = string.Empty;
            _fname = dt.Rows[0]["pono"].ToString();

            rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, @"D:\" + _fname + ".PDF");
        }
        public void View_Report_HRMS(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/HRMS_PROJECT/REPORT/" + rpttype + ".rpt");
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
        public void View_Report_CustomeInvoicePrint(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/CUSTOMEREPORT/" + rpttype + ".rpt");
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

        public void View_Report_RealEstate(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/RealStateReport/" + rpttype + ".rpt");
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
        public void View_Report_Paymentmode1(string rpttype, string rptpara, DataTable dt, string paperorientation, DataTable dtprint1)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/PaymentReport/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.Subreports[0].SetDataSource(dtprint1);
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

        public void View_Report_Receipt(string rpttype, string rptpara, DataTable dt, string paperorientation, DataTable dtprint1)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/ReceiptPrint/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.Subreports[0].SetDataSource(dtprint1); 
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
        public void View_Report_Paymentmode(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/PaymentReport/" + rpttype + ".rpt");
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
        public void View_Report_EMTPRINT_Subreport(string rpttype, string rptpara, DataTable dt, string paperorientation, DataTable dtsub)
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
                rpt.Subreports[0].SetDataSource(dtsub);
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
        public void View_Report_ExportToOtherFactory(string rpttype, string rptpara, DataTable dt, string paperorientation, DataSet dtsub)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/ACCOUNTREPORT/" + rpttype + ".rpt");
                LogOn(rpt);

                rpt.SetDataSource(dt);
                rpt.Subreports[0].SetDataSource(dtsub.Tables[0]);
                

                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }

                

                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        public void View_Report_SalaryPrint(string rpttype, string rptpara, DataTable dt, string paperorientation, DataTable dtsub, DataSet dtsub1)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/HRMS_PROJECT/SalaryReport/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);

                //rpt.Subreports[0].SetDataSource(dtsub);
                rpt.Subreports[0].SetDataSource(dtsub1.Tables[0]);
                //rpt.Subreports[1].SetDataSource(dtsub1.Tables[0]);
                rpt.SetDataSource(dt);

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
                rpt.Subreports[0].SetDataSource(dtsub.Tables[0]);
                rpt.SetDataSource(dt);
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
        public void View_Report_samplereport1(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/SAMPLE REPORT/" + rpttype + ".rpt");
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

        public void View_Report_samplereport111_1(string rpttype, string rptpara, DataTable dt, DataSet dt1, DataSet dt2, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/SAMPLE REPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);

                rpt.Subreports[0].SetDataSource(dt1.Tables[0]);
                rpt.Subreports[1].SetDataSource(dt2.Tables[0]);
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

        public void View_Report_BalanceSampleList(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/SAMPLE REPORT/" + rpttype + ".rpt");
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
        public void View_Report_samplereport11111(string rpttype, string rptpara, DataTable dt1, DataTable dt2, DataTable dt3, DataTable dt4, DataTable dt5, DataTable dt6, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/SAMPLE REPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                
                rpt.OpenSubreport("HandoverBaseSmpleReportCopy1.rpt").SetDataSource(dt6);
                rpt.OpenSubreport("SUMMARYOFMONTHSMPLEMAKERWISE.rpt").SetDataSource(dt5);
                
                rpt.OpenSubreport("SUMMARYOFMONTHSMPLEMAKERWISE - Copy.rpt").SetDataSource(dt4);
                rpt.OpenSubreport("HandoverBaseSmpleReport - Copy - Copy - Copy (2).rpt").SetDataSource(dt3);
                rpt.OpenSubreport("summarysampleclosingstock.rpt").SetDataSource(dt2);
                
                rpt.SetDataSource(dt1);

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

        public void View_Report_samplereport111(string rpttype, string rptpara, DataTable dt, DataTable dt1, DataTable dt2, DataTable dt3, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/SAMPLE REPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.Subreports[2].SetDataSource(dt3);
                rpt.Subreports[1].SetDataSource(dt2);
                rpt.Subreports[0].SetDataSource(dt1);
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


        public void View_Report_samplereport11(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/SAMPLE REPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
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


        public void View_Report_samplereport(string rpttype, string rptpara, DataTable dt, string paperorientation, DataTable samplereport)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/SAMPLE REPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                //rpt.SetDatabaseLogon("", "", Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString(), Application.StartupPath + ConfigurationSettings.AppSettings["DB_Name"].ToString());
                //ConInfo.ConnectionInfo.UserID = "";
                //ConInfo.ConnectionInfo.Password = "access001";
                //ConInfo.ConnectionInfo.DatabaseName = Application.StartupPath + "DB.mdf";
                //ConInfo.ConnectionInfo.ServerName = Application.StartupPath + "DB.mdf";
                //rpt.Database.Tables[0].ApplyLogOnInfo(ConInfo);
                rpt.Subreports[0].SetDataSource(samplereport);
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

        public void View_Report_PONO11_POREPORT1(string rpttype, string rptpara, DataTable dt, string paperorientation, DataTable invoiceqty, DataTable szqty, DataTable dtgrade, DataTable powisereserveqty)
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
                rpt.Subreports[3].SetDataSource(powisereserveqty);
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
        public void View_Report_MIS_REPORT_fab(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {
            try
            {
                rpt.Load(Application.StartupPath + "/MIS_REPORT/" + rpttype + ".rpt");
                LogOn(rpt);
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
        public void View_Report_PONO11_POREPORT1(string rpttype, string rptpara, DataTable dt, DataTable dt1, string paperorientation)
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
                rpt.Subreports[0].SetDataSource(dt1);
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

        public void View_Report_FactoryChart(string rpttype, string rptpara, DataTable dt, string paperorientation)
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


                crystalReportViewer1.ReportSource = rpt;

                crystalReportViewer1.DisplayGroupTree = false;
                crystalReportViewer1.Show();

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
