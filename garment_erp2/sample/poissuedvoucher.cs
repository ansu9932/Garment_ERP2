using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace garment_erp2.sample
{
    public partial class poissuedvoucher : Form
    {
        public string rpttype, rptpara, rptMenu;

        Int32 _hitid_master = 0;
        public poissuedvoucher()
        {
            InitializeComponent();
        }

        //public string rpttype, rptpara, rptMenu;

        private void button4_Click(object sender, EventArgs e)
        {
            if (chkfarahposheet.Checked == true)
            {

                System.Data.DataTable dtreport1 = new System.Data.DataTable();
                BAL_booking bal1 = new BAL_booking();
                System.Data.DataTable dtreport = new System.Data.DataTable();
                if (CHKNEWPO.Checked == true)
                {
                    if (chkbuyercode.Checked == true)
                    {
                        dtreport1 = bal1.GETPACKINGLIST1("newpoformateBYBUYERCODE", (textBox4.Text.Trim()), (txtbuyercode.Text.Trim()));

                    }
                    else
                    {
                        dtreport1 = bal1.getstocklistbyetfnoandcolor("newpoformateBYORDERNO", (textBox4.Text.Trim()), (txtfarahposheet.Text.Trim()));
                        //dtreport1 = bal1.IU_bomlistfarahposheet("FARAHPOgetpodetails", Convert.ToInt32(textBox4.Text), (txtfarahposheet.Text));
                    }
                    if (dtreport1.Rows.Count > 0)
                    {
                        this.Enabled = false;
                        View_Report("demofarahposheetMAINposheet", "", dtreport1, "P");
                        RPTPOPRINT.Show();
                        this.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                }
                else
                {
                    dtreport1 = bal1.IU_bomlistfarahposheet("FARAHPOgetpodetails", Convert.ToInt32(textBox4.Text), (txtfarahposheet.Text));
                    if (dtreport1.Rows.Count > 0)
                    {

                        this.Enabled = false;
                        View_Report("farahposheetMAINposheet", "", dtreport1, "P");
                        RPTPOPRINT.Show();
                        this.Enabled = true;

                    }
                    else
                    {
                        MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                }

            }
            else if (CHKNEWPO.Checked == true)
            {
                if (chkcolor.Checked == true)
                {
                    System.Data.DataTable dtreport1 = new System.Data.DataTable();
                    BAL_booking bal1 = new BAL_booking();
                    System.Data.DataTable dtreport = new System.Data.DataTable();

                    dtreport1 = bal1.getbookinglistbyid("newpoformate_NEW_COLOR", Convert.ToInt32(textBox4.Text));


                    if (dtreport1.Rows.Count > 0)
                    {
                        this.Enabled = false;
                        View_Report_newreport("demofarahposheetMAINposheet", "", dtreport1, "P");
                        RPTPOPRINT.Show();
                        this.Enabled = true;

                    }
                    else
                    {
                        MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                }
                else
                {
                    System.Data.DataTable dtreport1 = new System.Data.DataTable();
                    BAL_booking bal1 = new BAL_booking();
                    System.Data.DataTable dtreport = new System.Data.DataTable();

                    if (chkbuyercode.Checked == true)
                    {
                        dtreport1 = bal1.GETPACKINGLIST1("newpoformateBYBUYERCODE", (textBox4.Text.Trim()), (txtbuyercode.Text.Trim()));

                    }
                    else
                    {
                        dtreport1 = bal1.getbookinglistbyid("newpoformate", Convert.ToInt32(textBox4.Text));
                        //dtreport1 = bal1.IU_bomlistfarahposheet("FARAHPOgetpodetails", Convert.ToInt32(textBox4.Text), (txtfarahposheet.Text));
                    }

                    if (dtreport1.Rows.Count > 0)
                    {
                        this.Enabled = false;
                        View_Report("demofarahposheetMAINposheet", "", dtreport1, "P");
                        RPTPOPRINT.Show();
                        this.Enabled = true;

                    }
                    else
                    {
                        MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                }
            }
            else
            {
                try
                {
                    System.Data.DataTable dtreport = new System.Data.DataTable();
                    BAL_booking bal = new BAL_booking();
                    dtreport = bal.IU_bomlist_bomlist("getpodetails", Convert.ToInt32(textBox4.Text));
                    if (dtreport.Rows.Count > 0)
                    {
                        this.Enabled = false;
                        //View_Report("demoposheet", "", dtreport, "P");
                        View_Report("farahposheetMAINposheet", "", dtreport, "P");
                        RPTPOPRINT.Show();
                        this.Enabled = true;

                    }
                    else
                    {
                        MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }

                }
                catch (Exception ex)
                {
                    //Clear_Grid_Check();
                    MessageBox.Show(ex.Message, "Error");
                }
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
        public void View_Report(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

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

                //rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;
                //rpt.PrintOptions.ApplyPageMargins(new CrystalDecisions.Shared.PageMargins(0, 0, 0, 0));

                RPTPOPRINT.ReportSource = rpt;
                RPTPOPRINT.DisplayGroupTree = false;

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        public void View_Report_newreport(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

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

                //rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;
                //rpt.PrintOptions.ApplyPageMargins(new CrystalDecisions.Shared.PageMargins(0, 0, 0, 0));

                RPTPOPRINT.ReportSource = rpt;
                RPTPOPRINT.DisplayGroupTree = false;

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }


        public void View_Report_ICONIC(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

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


                RPTICONIC.ReportSource = rpt;
                RPTICONIC.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_SPLASH(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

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


                RPTSPLASH.ReportSource = rpt;
                RPTSPLASH.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_ASOS(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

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


                GVASOSSIZEBREAKDOWN.ReportSource = rpt;
                GVASOSSIZEBREAKDOWN.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        public void View_Report_farahmatlen1(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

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


                GVPRINTFARAH.ReportSource = rpt;
                GVPRINTFARAH.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_POLICETRS(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

                rpt.Load(Application.StartupPath + "/NEWREPORT/" + rpttype + ".rpt");
                LogOn(rpt);
                rpt.SetDataSource(dt);
                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }



                rptpolicereport.ReportSource = rpt;
                rptpolicereport.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_JDWILLIAM(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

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



                JDWILLIAMPOPRINT.ReportSource = rpt;
                JDWILLIAMPOPRINT.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_DUNNESSTORE(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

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


                DUNNESSTOREPRINT.ReportSource = rpt;
                DUNNESSTOREPRINT.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_farahmatlen(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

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


                GVFARAHMATLENSIZECHART.ReportSource = rpt;
                GVFARAHMATLENSIZECHART.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        public void View_Report_farahmatlen_NEW(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

                rpt.Load(Application.StartupPath + "/NEWReport/" + rpttype + ".rpt");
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


                GVFARAHMATLENSIZECHART.ReportSource = rpt;
                GVFARAHMATLENSIZECHART.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        public void View_Report_topman(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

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


                GVTOPMANSIZESHEET1.ReportSource = rpt;
                GVTOPMANSIZESHEET1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        public void View_Report_Newlook(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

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


                GVNEWLOOKSIZESHEET1.ReportSource = rpt;
                GVNEWLOOKSIZESHEET1.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        public void View_Report_HARWAYPARKER(string rpttype, string rptpara, DataTable dt, string paperorientation)
        {

            try
            {

                CrystalDecisions.CrystalReports.Engine.ReportDocument rpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                CrystalDecisions.Shared.TableLogOnInfo ConInfo = new CrystalDecisions.Shared.TableLogOnInfo();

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


                harwayposheetbrakdown.ReportSource = rpt;
                harwayposheetbrakdown.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button4.PerformClick();
            }
        }

        private void btnupdateinstruction_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (checkBox1.Checked == true)
            {
                var getall = (from x in context.generateponumbers
                              where x.pono == Convert.ToInt32(txtpoinstruction.Text)
                              select x).ToList();
                if (getall.Count() > 0)
                {
                    foreach (App_Code.generateponumber g in getall)
                    {
                        g.packinginstruction = txtpackinginstruction.Text.Trim().ToUpper();
                        g.cuttinginstruction = txtcuttinginstruction.Text.Trim().ToUpper();
                        g.stichinginstruction = txtsplinstruction.Text.Trim().ToUpper();
                        g.garmenttype = txtgarmenttype.Text.Trim().ToUpper();
                        g.revisedcount = "1";
                        g.reviseddatetime = DateTime.Now;
                        g.revisedreason = TXTPOREVISED.Text.Trim().ToUpper();
                        g.status = "RE-ISSUED";
                        context.SubmitChanges();
                    }
                    MessageBox.Show("Revised po sheet data update successfully");
                }
            }
            else
            {
                var getall = (from x in context.generateponumbers
                              where x.pono == Convert.ToInt32(txtpoinstruction.Text)
                              select x).ToList();
                if (getall.Count() > 0)
                {
                    foreach (App_Code.generateponumber g in getall)
                    {
                        g.packinginstruction = txtpackinginstruction.Text.Trim().ToUpper();
                        g.cuttinginstruction = txtcuttinginstruction.Text.Trim().ToUpper();
                        g.stichinginstruction = txtsplinstruction.Text.Trim().ToUpper();
                        g.garmenttype = txtgarmenttype.Text.Trim().ToUpper();
                        context.SubmitChanges();
                    }
                    MessageBox.Show("data update successfully");
                }
            }
        }
        private bool Validation_PONO()
        {
            bool flag = false;

            try
            {

                if (txtpoinstruction.Text.ToString().Trim() == "" || txtpoinstruction.Text.ToString().Trim() == null)
                {

                    MessageBox.Show("Required PO NO!"); txtpoinstruction.Focus();
                }
                else
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;
                    dt = bal.updatetestcomposition("CHECKPONOINSTRUCTION", Common.UserID, txtpoinstruction.Text.Trim());

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show(txtpoinstruction.Text + " PO NUMBER NOT UNDER YOUR LOGIN ! PLEASE CHECK PO MASTER CHART ");

                    }

                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        public void FromCrystalReportToExcelFormate()
        {
            ReportDocument cryRpt = new ReportDocument(); ;

            try
            {
                cryRpt = new ReportDocument();
                cryRpt.Load(Application.StartupPath + "/Report/" + "demofarahposheetMAINposheet" + ".rpt");
                RPTPOPRINT.ReportSource = cryRpt;

                ExportOptions CrExportOptions;
                DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                CrDiskFileDestinationOptions.DiskFileName = "C:\\excelformate\\demo.xls";
                CrExportOptions = cryRpt.ExportOptions;
                {
                    CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
                    CrExportOptions.ExportFormatType = ExportFormatType.ExcelWorkbook;
                    CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
                    CrExportOptions.FormatOptions = CrFormatTypeOptions;
                }
                cryRpt.Export();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private void btnissuedpo_Click(object sender, EventArgs e)
        {
            //FromCrystalReportToExcelFormate();

            try
            {
                if (DialogResult.Yes == MessageBox.Show("DO You Want TO ISSUE PO ?", "PO SHEET?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                    var getall = (from x in context.generateponumbers
                                  where x.pono == Convert.ToInt32(textBox4.Text)
                                  select x).ToList();
                    if (getall.Count() > 0)
                    {
                        foreach (App_Code.generateponumber g in getall)
                        {
                            g.status = "ISSUED";
                            g.datetime = DateTime.Now;
                            context.SubmitChanges();
                        }

                        MessageBox.Show("Data Update Successfully");
                    }
                }

            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void btnsearchtopmanpo_Click(object sender, EventArgs e)
        {
            //search topman size break down  updation

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            GVTOPMAN.DataSource = null;
            dt = null;
            GVTOPMANDROP.DataSource = null;
            dt = bal.IU_bomlist("powisehitqty", Convert.ToInt32(txttopmansizepono.Text.Trim().ToUpper()));

            if (dt.Rows.Count > 0)
            {
                GVTOPMANDROP.DataSource = dt;
                Common.gridcolor2(GVTOPMAN);
            }
            TOPMANPOSHEETBREAKDOWN();
        }
        public void TOPMANPOSHEETBREAKDOWN()
        {
            //txttopmansizepono

            System.Data.DataTable dtreport1 = new System.Data.DataTable();
            BAL_booking bal1 = new BAL_booking();
            dtreport1 = bal1.IU_bomlist("posheetbreakdownsheet_topman", Convert.ToInt32(txttopmansizepono.Text));
            if (dtreport1.Rows.Count > 0)
            {

                this.Enabled = false;
                View_Report_topman("topmansizebreakdownsheet", "", dtreport1, "P");
                GVTOPMANSIZESHEET1.Show();
                this.Enabled = true;
            }

        }

        public void farahmatlenPOSHEETBREAKDOWN1()
        {
            //txtsearchasosposheet

            System.Data.DataTable dtreport1 = new System.Data.DataTable();
            BAL_booking bal1 = new BAL_booking();
            dtreport1 = bal1.IU_bomlist("posheetbreakdownsheet_farahmatlen", Convert.ToInt32(txtfarahmatlensize.Text));
            if (dtreport1.Rows.Count > 0)
            {

                this.Enabled = false;
                View_Report_farahmatlen1("FARAHSHEETSIZE", "", dtreport1, "P");
                GVPRINTFARAH.Show();

                this.Enabled = true;


            }
            else
            {
                MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }

        }
        public void POLICETRSPOSHEETBREAKDOWN()
        {
            //txtsearchasosposheet

            System.Data.DataTable dtreport1 = new System.Data.DataTable();
            BAL_booking bal1 = new BAL_booking();
            dtreport1 = bal1.IU_bomlist("posheetbreakdownsheet_POLICETRS", Convert.ToInt32(txtpolicetrouserpono.Text));
            if (dtreport1.Rows.Count > 0)
            {

                this.Enabled = false;
                View_Report_POLICETRS("POLICETRSPOFORMATE", "", dtreport1, "P");
                rptpolicereport.Show();

                this.Enabled = true;


            }
            else
            {
                MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }

        }
        public void JDWILLIAMPOSHEETBREAKDOWN()
        {
            //txtsearchasosposheet

            System.Data.DataTable dtreport1 = new System.Data.DataTable();
            BAL_booking bal1 = new BAL_booking();
            dtreport1 = bal1.IU_bomlist("posheetbreakdownsheet_farahmatlen", Convert.ToInt32(txtjdpo.Text));
            if (dtreport1.Rows.Count > 0)
            {

                this.Enabled = false;
                View_Report_JDWILLIAM("JDWILLIAMPOFORMATE", "", dtreport1, "P");
                JDWILLIAMPOPRINT.Show();

                this.Enabled = true;


            }
            else
            {
                MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }

        }
        public void DUNNESSTOREPOSHEETBREAKDOWN()
        {
            //txtsearchasosposheet

            System.Data.DataTable dtreport1 = new System.Data.DataTable();
            BAL_booking bal1 = new BAL_booking();
            dtreport1 = bal1.IU_bomlist("posheetbreakdownsheet_farahmatlen", Convert.ToInt32(txtdunessstoresize.Text));
            if (dtreport1.Rows.Count > 0)
            {

                this.Enabled = false;
                View_Report_DUNNESSTORE("DUNNESSTOREBREAKDOWNSHEET", "", dtreport1, "P");
                DUNNESSTOREPRINT.Show();

                this.Enabled = true;


            }
            else
            {
                MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }

        }

        public void farahmatlenPOSHEETBREAKDOWN()
        {
            //txtsearchasosposheet

            System.Data.DataTable dtreport1 = new System.Data.DataTable();
            BAL_booking bal1 = new BAL_booking();
            dtreport1 = bal1.IU_bomlist("posheetbreakdownsheet_farahmatlen", Convert.ToInt32(txtfarahmatlensize.Text));
            if (dtreport1.Rows.Count > 0)
            {

                this.Enabled = false;

                if (CHKNEWFARAHPOSHEETFORMATE.Checked == true)
                {
                    View_Report_farahmatlen_NEW("FARAHMATLESIZEBREAKDOWNSHEET", "", dtreport1, "L");
                }
                else
                {
                    View_Report_farahmatlen("FARAHMATLESIZEBREAKDOWNSHEET", "", dtreport1, "L");
                }
                GVFARAHMATLENSIZECHART.Show();

                this.Enabled = true;


            }
            else
            {
                MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }

        }
        public void ASOSPOSHEETBREAKDOWN()
        {
            //txtsearchasosposheet

            System.Data.DataTable dtreport1 = new System.Data.DataTable();
            BAL_booking bal1 = new BAL_booking();
            dtreport1 = bal1.IU_bomlist("posheetbreakdownsheet_ASOS", Convert.ToInt32(txtsearchasosposheet.Text));
            if (dtreport1.Rows.Count > 0)
            {

                this.Enabled = false;
                View_Report_ASOS("ASOSBREAKDOWNSHEET", "", dtreport1, "P");
                GVASOSSIZEBREAKDOWN.Show();
                this.Enabled = true;

            }

        }
        private void txttopmansizepono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearchtopmanpo.PerformClick();
            }
        }

        private void BTNUPDATETOPMAN_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (checkpoexistbyhitid(Convert.ToInt32(lbltopmanhitid.Text)).Equals(true))
            {

                foreach (DataGridViewRow dr in GVTOPMAN.Rows)
                {
                    App_Code.breakdownsheet b = new garment_erp2.App_Code.breakdownsheet()
                    {
                        datetime = DateTime.Now,
                        EANBARCODE = dr.Cells["EAN BARCODE"].Value.ToString().Trim(),
                        hitid = Convert.ToInt32(dr.Cells["hitid"].Value),
                        pono = Convert.ToInt32(txttopmansizepono.Text.Trim()),
                        totalorderqty = Convert.ToInt32(dr.Cells["ORDERQTY"].Value),
                        totalcutqty = Convert.ToInt32(dr.Cells["CUTQTY"].Value),
                        size = dr.Cells["size"].Value.ToString(),
                        //ratio = Convert.ToInt32(dr.Cells["TXTPACKRATIONTOPMAN"].Value),
                        packratio = dr.Cells["TXTPACKRATIONTOPMAN"].Value.ToString(),
                        unitsinpacks = dr.Cells["TXTUNITINPACK"].Value.ToString(),
                        unitsinpackssingle = dr.Cells["TXTUNITSASSINGLETOPMAN"].Value.ToString(),
                        username = Common.Username1,
                        sizebreakdowncomment = TXTTOPMANSIZECOMMENT.Text.Trim().ToUpper(),
                        sizeid = Convert.ToInt32(dr.Cells["sizeid"].Value),
                        waist = dr.Cells["waist"].Value.ToString(),
                        inseam = dr.Cells["inseam"].Value.ToString(),
                    };
                    context.breakdownsheets.InsertOnSubmit(b);
                    context.SubmitChanges();
                }
                MessageBox.Show("SIZE BREAK DOWN SHEET UPDATE SUCCESSFULLY");
                GVTOPMAN.DataSource = null;
                TOPMANPOSHEETBREAKDOWN();
            }
            else
            {
                MessageBox.Show("DATA ALREADY EXISTS");

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnsearchasos_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            GVASOS.DataSource = null;
            dt = bal.IU_bomlist("mainsizebreakdownsheet", Convert.ToInt32(txtsearchasosposheet.Text.Trim().ToUpper()));
            if (dt.Rows.Count > 0)
            {
                GVASOS.DataSource = dt;
                Common.gridcolor(GVASOS);
                GVASOS.Columns["orderqty"].ReadOnly = true;
            }
            ASOSPOSHEETBREAKDOWN();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            //UPDATE ASOS SIZE CHART
            if (checkpoexist(Convert.ToInt32(txtsearchasosposheet.Text)).Equals(true))
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                foreach (DataGridViewRow dr in GVASOS.Rows)
                {
                    App_Code.breakdownsheet b = new garment_erp2.App_Code.breakdownsheet()
                    {
                        datetime = DateTime.Now,
                        skuno = dr.Cells["txtskuno"].Value.ToString(),
                        hitid = Convert.ToInt32(dr.Cells["hitid"].Value),
                        pono = Convert.ToInt32(txtsearchasosposheet.Text.Trim()),
                        size = dr.Cells["size"].Value.ToString(),
                        totalorderqty = Convert.ToInt32(dr.Cells["ORDERQTY"].Value.ToString()),
                        totalcutqty = Convert.ToInt32(dr.Cells["CUTQTY"].Value.ToString()),
                        username = Common.Username1,
                        sizeid = Convert.ToInt32(dr.Cells["sizeid"].Value),
                        EANBARCODE = dr.Cells["txtskuno"].Value.ToString(),
                        pressingpcs = 0,
                        waist = dr.Cells["waist"].Value.ToString(),
                        inseam = dr.Cells["inseam"].Value.ToString(),
                    };
                    context.breakdownsheets.InsertOnSubmit(b);
                    context.SubmitChanges();

                }
                MessageBox.Show("SIZE BREAK DOWN SHEET UPDATE SUCCESSFULLY");
                GVASOS.DataSource = null;
                ASOSPOSHEETBREAKDOWN();
            }
            else
            {
                MessageBox.Show("DATA ALREADY EXISTS");

            }
        }

        private void btnsearchfarahmatlen_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            GVFARAHMATLENSIZECHARTDATA.DataSource = null;

            dt = bal.IU_bomlist("mainsizebreakdownsheet1111", Convert.ToInt32(txtfarahmatlensize.Text.Trim().ToUpper()));
            if (dt.Rows.Count > 0)
            {
                GVFARAHMATLENSIZECHARTDATA.ColumnCount = 13;
                GVFARAHMATLENSIZECHARTDATA.DataSource = dt;
                GVFARAHMATLENSIZECHARTDATA.Columns["orderqty"].ReadOnly = false;
                Common.gridcolor1(GVFARAHMATLENSIZECHARTDATA);


                //GVFARAHMATLENSIZECHARTDATA.ColumnCount = 9;
                GVFARAHMATLENSIZECHARTDATA.Columns[0].HeaderText = "LINE CODE";
                GVFARAHMATLENSIZECHARTDATA.Columns[1].HeaderText = "BARCODE";
                GVFARAHMATLENSIZECHARTDATA.Columns[2].HeaderText = "UPPER BARCODE";
                GVFARAHMATLENSIZECHARTDATA.Columns[3].HeaderText = "RATIO";
                GVFARAHMATLENSIZECHARTDATA.Columns[4].HeaderText = "CORBY";
                GVFARAHMATLENSIZECHARTDATA.Columns[5].HeaderText = "SKELM";
                GVFARAHMATLENSIZECHARTDATA.Columns[6].HeaderText = "5digit";
                GVFARAHMATLENSIZECHARTDATA.Columns[7].HeaderText = "LOWER BARCODE";
                GVFARAHMATLENSIZECHARTDATA.Columns[8].HeaderText = "PKT TYPE";
                GVFARAHMATLENSIZECHARTDATA.Columns[9].HeaderText = "SIZE SHEET BARCODE";
                GVFARAHMATLENSIZECHARTDATA.Columns[10].HeaderText = "COREBY_ORDERNUMBER";
                GVFARAHMATLENSIZECHARTDATA.Columns[11].HeaderText = "SKELM_ORDERNUMBER";
                GVFARAHMATLENSIZECHARTDATA.Columns[12].HeaderText = "pack type(ration)";

                Int32 CNT = 0;
                CNT = GVFARAHMATLENSIZECHARTDATA.Rows.Count;
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    GVFARAHMATLENSIZECHARTDATA.Rows[j].Cells[0].Value = "0";
                    GVFARAHMATLENSIZECHARTDATA.Rows[j].Cells[1].Value = "0";
                    GVFARAHMATLENSIZECHARTDATA.Rows[j].Cells[2].Value = "0";
                    GVFARAHMATLENSIZECHARTDATA.Rows[j].Cells[3].Value = "0";
                    GVFARAHMATLENSIZECHARTDATA.Rows[j].Cells[4].Value = "0";
                    GVFARAHMATLENSIZECHARTDATA.Rows[j].Cells[5].Value = "0";
                    GVFARAHMATLENSIZECHARTDATA.Rows[j].Cells[6].Value = "0";
                    GVFARAHMATLENSIZECHARTDATA.Rows[j].Cells[7].Value = "0";
                    GVFARAHMATLENSIZECHARTDATA.Rows[j].Cells[8].Value = "0";
                    GVFARAHMATLENSIZECHARTDATA.Rows[j].Cells[9].Value = dt.Rows[j]["SZBARCODE"].ToString();
                    GVFARAHMATLENSIZECHARTDATA.Rows[j].Cells[10].Value = "0";
                    GVFARAHMATLENSIZECHARTDATA.Rows[j].Cells[11].Value = "0";
                    GVFARAHMATLENSIZECHARTDATA.Rows[j].Cells[12].Value = "0";

                }
            }
            farahmatlenPOSHEETBREAKDOWN();
            farahmatlenPOSHEETBREAKDOWN1();
        }
        public bool checkpoexistbyhitid(Int32 _hitid)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.breakdownsheets
                          where x.hitid == Convert.ToInt32(_hitid)
                          select x).ToList();
            if (getall.Count() > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public bool checkpoexist(Int32 _pono)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.breakdownsheets
                          where x.pono == Convert.ToInt32(_pono)
                          select x).ToList();
            if (getall.Count() > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //UPDATE farah matlen SIZE CHART

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            if (checkpoexist(Convert.ToInt32(txtfarahmatlensize.Text)).Equals(true))
            {
                foreach (DataGridViewRow dr in GVFARAHMATLENSIZECHARTDATA.Rows)
                {
                    App_Code.breakdownsheet b = new garment_erp2.App_Code.breakdownsheet()
                    {
                        datetime = DateTime.Now,
                        EANBARCODE = dr.Cells[1].Value.ToString().Trim(),
                        linecode = dr.Cells[0].Value.ToString().Trim(),
                        corbyqty = Convert.ToInt32(dr.Cells[4].Value.ToString().Trim()),
                        fivedigit = dr.Cells[6].Value.ToString().Trim(),
                        lowerbarcode = dr.Cells[7].Value.ToString().Trim(),
                        SIZEBARCODE = Convert.ToString(dr.Cells["SZBARCODE"].Value.ToString().Trim()),//dr.Cells[9].Value.ToString().Trim(),
                        pktype = dr.Cells[8].Value.ToString().Trim(),
                        skelmqty = Convert.ToInt32(dr.Cells[5].Value.ToString().Trim()),
                        upperbarcode = dr.Cells[2].Value.ToString().Trim(),
                        ratio = Convert.ToInt32(dr.Cells[3].Value),
                        hitid = Convert.ToInt32(dr.Cells["hitid"].Value),
                        pono = Convert.ToInt32(txtfarahmatlensize.Text.Trim()),
                        size = dr.Cells["size"].Value.ToString().Trim(),
                        totalorderqty = Convert.ToInt32(dr.Cells["ORDERQTY"].Value.ToString().Trim()),
                        totalcutqty = Convert.ToInt32(dr.Cells["CUTQTY"].Value.ToString().Trim()),
                        username = Common.Username1,
                        sellingprice = txtsellingprice.Text.Trim().ToUpper(),
                        corbymordernumber = txtcorbymorderno.Text.Trim().ToUpper(),
                        skelmmordernumber = txtskelmorder.Text.Trim().ToUpper(),
                        deleveryseason = txtseasonspreeshsheet.Text.Trim().ToUpper(),
                        sizeid = Convert.ToInt32(dr.Cells["sizeid"].Value),
                        //corebysizewiseorderno = dr.Cells[10].Value.ToString().Trim(),
                        //skelumsizewiseorderno = dr.Cells[11].Value.ToString().Trim(),
                        packratio = dr.Cells[12].Value.ToString().Trim(),
                        pressingpcs = 0,
                        balanceqty = Convert.ToInt32(dr.Cells["CUTQTY"].Value.ToString().Trim()),
                        waist = Convert.ToString(dr.Cells["waist"].Value.ToString().Trim()),
                        inseam = Convert.ToString(dr.Cells["inseam"].Value.ToString().Trim()),

                    };
                    context.breakdownsheets.InsertOnSubmit(b);
                    context.SubmitChanges();
                }
                MessageBox.Show("SIZE BREAK DOWN SHEET UPDATE SUCCESSFULLY");
                GVFARAHMATLENSIZECHARTDATA.DataSource = null;
                farahmatlenPOSHEETBREAKDOWN();
                farahmatlenPOSHEETBREAKDOWN1();
            }
            else
            {
                MessageBox.Show("DATA ALREADY UPDATED ");

            }

        }

        private void btndunnessizebreak_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvdunnesstore.DataSource = null;

            dt = bal.IU_bomlist("mainsizebreakdownsheet", Convert.ToInt32(txtdunessstoresize.Text.Trim().ToUpper()));


            if (dt.Rows.Count > 0)
            {
                gvdunnesstore.ColumnCount = 4;
                gvdunnesstore.DataSource = dt;
                gvdunnesstore.Columns["orderqty"].ReadOnly = false;
                Common.gridcolor1(gvdunnesstore);

            }

            //GVFARAHMATLENSIZECHARTDATA.ColumnCount = 9;
            gvdunnesstore.Columns[0].HeaderText = "PACK";
            gvdunnesstore.Columns[1].HeaderText = "BOX END E A N C O D E";
            gvdunnesstore.Columns[2].HeaderText = "PACK QTY";
            gvdunnesstore.Columns[3].HeaderText = "BARCODE AND CARE LABEL";
            DUNNESSTOREPOSHEETBREAKDOWN();

        }

        private void btndunnesstore_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            if (checkpoexist(Convert.ToInt32(txtdunessstoresize.Text)).Equals(true))
            {
                foreach (DataGridViewRow dr in gvdunnesstore.Rows)
                {
                    App_Code.breakdownsheet b = new garment_erp2.App_Code.breakdownsheet()
                    {
                        datetime = DateTime.Now,
                        packratio = dr.Cells[0].Value.ToString(),
                        //boxendbarcode = dr.Cells[1].Value.ToString(),
                        dunnespack = (dr.Cells[2].Value.ToString()),
                        //barcodecarelabel = dr.Cells[3].Value.ToString(),
                        hitid = Convert.ToInt32(dr.Cells["hitid"].Value),
                        pono = Convert.ToInt32(txtdunessstoresize.Text.Trim()),
                        size = dr.Cells["size"].Value.ToString(),
                        totalorderqty = Convert.ToInt32(dr.Cells["ORDERQTY"].Value.ToString()),
                        totalcutqty = Convert.ToInt32(dr.Cells["CUTQTY"].Value.ToString()),
                        username = Common.Username1,
                        sizeid = Convert.ToInt32(dr.Cells["sizeid"].Value),
                        waist = dr.Cells["waist"].Value.ToString(),
                        inseam = dr.Cells["inseam"].Value.ToString(),
                    };
                    context.breakdownsheets.InsertOnSubmit(b);
                    context.SubmitChanges();
                }
                MessageBox.Show("SIZE BREAK DOWN SHEET UPDATE SUCCESSFULLY");
                gvdunnesstore.DataSource = null;
                DUNNESSTOREPOSHEETBREAKDOWN();
            }
            else
            {
                MessageBox.Show("DATA ALREADY EXISTS");

            }

        }

        private void btniconicsize_Click(object sender, EventArgs e)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null; GVPOICONICDETAILS.Columns.Clear();
            gviconicsizechart.DataSource = null;
            GVPOICONICDETAILS.DataSource = null;
            dt = bal.IU_bomlist("powisehitqty", Convert.ToInt32(txticonicesizesheet.Text.Trim().ToUpper()));


            if (dt.Rows.Count > 0)
            {

                GVPOICONICDETAILS.DataSource = dt;
                //GVPOICONICDETAILS.Columns["hitid"].Visible = false;
                //gviconicsizechart.Columns["sizeid"].Visible = false;
                Common.gridcolor2(GVPOICONICDETAILS);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                GVPOICONICDETAILS.Columns.Add(btn);
                btn.HeaderText = "LOCATION WISE QTY ";
                btn.Text = "Click Me";
                btn.Name = "btnview_ICONIC";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;



            }
            ICONISIZEBREAKDOWNSHEET();
            //gviconicsizechart.ColumnCount = 7;

        }

        private void btnsplashsizesheet_Click(object sender, EventArgs e)
        {
            //ICONIC BREAK DOWN SHEET
            this.Enabled = false;
            LBLPLEASEWAIST_ICONIC.Visible = true;
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            Int32 _sizeid = 0;
            Int32 _hitid = 0;
            Int32 cnt = 0;

            //break;

            //cnt = gvsizebreakdown.Rows.Count;

            for (int m = 0; m < gviconicsizechart.Rows.Count; m++)
            {

                _sizeid = Convert.ToInt32(gviconicsizechart["sizeid", m].Value);
                //_sizeid = Convert.ToInt32(dr1.Cells["sizeid"].Value);
                _hitid = Convert.ToInt32(gviconicsizechart["hitid", m].Value);
                //Int32 _toqty = Convert.ToInt32(gviconicsizechart["orderqty", m].Value);
                //Int32 _tcqty = Convert.ToInt32(gviconicsizechart["cutqty", m].Value);

                var getlocation = (from x in context.landmarklocationlists
                                   where x.type == "ICONIC"
                                   orderby x.preference ascending
                                   select x).ToList();
                if (getlocation.Count() > 0)
                {
                    for (int j = 0; j < getlocation.Count(); j++)
                    {
                        string _location = getlocation[j].locationname.Trim().ToString();
                        Int32 _qty = Convert.ToInt32(gviconicsizechart[j, m].Value);

                        App_Code.landmarksizebreakdownqty l = new garment_erp2.App_Code.landmarksizebreakdownqty()
                        {

                            hitid = Convert.ToInt32(_hitid),
                            locationid = getlocation[j].locationid,
                            qty = Convert.ToInt32(_qty),
                            sizeid = Convert.ToInt32(_sizeid),
                            pono = Convert.ToInt32(txticonicesizesheet.Text),
                            datetime = DateTime.Now,
                            username = Common.Username1,

                        };
                        context.landmarksizebreakdownqties.InsertOnSubmit(l);
                        context.SubmitChanges();
                    }
                }
                //cnt--;
            }
            this.Enabled = true;
            this.Text = "PO ISSUED VOUCHER..!";

            MessageBox.Show("SIZE SHEET UPDATED SUCCESSFULLY");
            ICONISIZEBREAKDOWNSHEET();
            PNLICONIC.Visible = false;
            LBLPLEASEWAIST_ICONIC.Visible = false;
            gviconicsizechart.DataSource = null;
        }

        private void poissuedvoucher_Load(object sender, EventArgs e)
        {

        }


        private void CopyToClipboard_FARAH()
        {
            //Copy to clipboard
            DataObject dataObj = GVFARAHMATLENSIZECHARTDATA.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }


        private void CopyToClipboard_gvdunnesstore()
        {
            //Copy to clipboard
            DataObject dataObj = gvdunnesstore.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }
        private void CopyToClipboard_topman()
        {
            //Copy to clipboard
            DataObject dataObj = GVTOPMAN.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }
        private void CopyToClipboard_POLICETRS()
        {
            //Copy to clipboard
            DataObject dataObj = gvpolicetrssize.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }
        private void CopyToClipboard_ASOS()
        {
            //Copy to clipboard
            DataObject dataObj = GVASOS.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void CopyToClipboard_SPLASH()
        {
            //Copy to clipboard
            DataObject dataObj = GVSPLASHSIZEBREAKDOWN.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void CopyToClipboard_ICONIC()
        {
            //Copy to clipboard
            DataObject dataObj = gviconicsizechart.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue_TOPMAN()
        {
            //Show Error if no cell is selected
            if (GVTOPMAN.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(GVTOPMAN);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= GVTOPMAN.Columns.Count - 1 && iRowIndex <= GVTOPMAN.Rows.Count - 1)
                    {
                        DataGridViewCell cell = GVTOPMAN[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];


                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey];
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }
        }


        private void PasteClipboardValue_PLCTRS()
        {
            //Show Error if no cell is selected
            if (gvpolicetrssize.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvpolicetrssize);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvpolicetrssize.Columns.Count - 1 && iRowIndex <= gvpolicetrssize.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvpolicetrssize[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];


                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey];
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }
        }


        private void PasteClipboardValue_gvdunnesstore()
        {

            //Show Error if no cell is selected
            if (gvdunnesstore.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvdunnesstore);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvdunnesstore.Columns.Count - 1 && iRowIndex <= gvdunnesstore.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvdunnesstore[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];


                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey];
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }
        }

        private void PasteClipboardValue_FARAH()
        {
            //Show Error if no cell is selected
            if (GVFARAHMATLENSIZECHARTDATA.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(GVFARAHMATLENSIZECHARTDATA);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= GVFARAHMATLENSIZECHARTDATA.Columns.Count - 1 && iRowIndex <= GVFARAHMATLENSIZECHARTDATA.Rows.Count - 1)
                    {
                        DataGridViewCell cell = GVFARAHMATLENSIZECHARTDATA[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];


                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey];
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }
        }
        private void PasteClipboardValue_ICONIC()
        {
            //Show Error if no cell is selected
            if (gviconicsizechart.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gviconicsizechart);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gviconicsizechart.Columns.Count - 1 && iRowIndex <= gviconicsizechart.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gviconicsizechart[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];


                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey];
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }

            int num1;
            int num2;


        }
        private void PasteClipboardValue_SPLASH()
        {
            //Show Error if no cell is selected
            if (GVSPLASHSIZEBREAKDOWN.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(GVSPLASHSIZEBREAKDOWN);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= GVSPLASHSIZEBREAKDOWN.Columns.Count - 1 && iRowIndex <= GVSPLASHSIZEBREAKDOWN.Rows.Count - 1)
                    {
                        DataGridViewCell cell = GVSPLASHSIZEBREAKDOWN[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];


                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey];
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }
        }
        private void PasteClipboardValue_ASOS()
        {
            //Show Error if no cell is selected
            if (GVASOS.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(GVASOS);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= GVASOS.Columns.Count - 1 && iRowIndex <= GVASOS.Rows.Count - 1)
                    {
                        DataGridViewCell cell = GVASOS[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];


                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey];
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }
        }
        private DataGridViewCell GetStartCell(DataGridView dgView)
        {
            //get the smallest row,column index
            if (dgView.SelectedCells.Count == 0)
                return null;

            int rowIndex = dgView.Rows.Count - 1;
            int colIndex = dgView.Columns.Count - 1;

            foreach (DataGridViewCell dgvCell in dgView.SelectedCells)
            {
                if (dgvCell.RowIndex < rowIndex)
                    rowIndex = dgvCell.RowIndex;
                if (dgvCell.ColumnIndex < colIndex)
                    colIndex = dgvCell.ColumnIndex;

            }

            return dgView[colIndex, rowIndex];
        }
        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard_ASOS();

            //Clear selected cells
            foreach (DataGridViewCell dgvCell in GVASOS.SelectedCells)
                dgvCell.Value = string.Empty;


            CopyToClipboard_SPLASH();
            CopyToClipboard_ICONIC();

            foreach (DataGridViewCell dgvCell in GVSPLASHSIZEBREAKDOWN.SelectedCells)
                dgvCell.Value = string.Empty;


            foreach (DataGridViewCell dgvCell in gviconicsizechart.SelectedCells)
                dgvCell.Value = string.Empty;


        }
        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard_ASOS();
            CopyToClipboard_ICONIC();
            CopyToClipboard_SPLASH();

        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PasteClipboardValue_ASOS();
            PasteClipboardValue_ICONIC();
            PasteClipboardValue_SPLASH();
        }

        private Dictionary<int, Dictionary<int, string>> ClipBoardValues(string clipboardValue)
        {
            Dictionary<int, Dictionary<int, string>> copyValues = new Dictionary<int, Dictionary<int, string>>();

            String[] lines = clipboardValue.Split('\n');

            for (int i = 0; i <= lines.Length - 1; i++)
            {
                copyValues[i] = new Dictionary<int, string>();
                String[] lineContent = lines[i].Split('\t');

                //if an empty cell value copied, then set the dictionay with an empty string
                //else Set value to dictionary
                if (lineContent.Length == 0)
                    copyValues[i][0] = string.Empty;
                else
                {
                    for (int j = 0; j <= lineContent.Length - 1; j++)
                        copyValues[i][j] = lineContent[j];
                }
            }
            return copyValues;
        }

        private void GVASOS_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard_ASOS();
                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue_ASOS();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void gviconicsizechart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            int num1;
            int num2;

            object val1 = gviconicsizechart.Rows[e.RowIndex].Cells[0].Value;
            object val2 = gviconicsizechart.Rows[e.RowIndex].Cells[1].Value;
            object val3 = gviconicsizechart.Rows[e.RowIndex].Cells[2].Value;
            object val4 = gviconicsizechart.Rows[e.RowIndex].Cells[3].Value;
            object val5 = gviconicsizechart.Rows[e.RowIndex].Cells[4].Value;
            object val6 = gviconicsizechart.Rows[e.RowIndex].Cells[5].Value;

            object val11 = gviconicsizechart.Rows[e.RowIndex].Cells[6].Value;
            object val111 = gviconicsizechart.Rows[e.RowIndex].Cells[7].Value;

            object val1111 = gviconicsizechart.Rows[e.RowIndex].Cells[8].Value;
            object val11111 = gviconicsizechart.Rows[e.RowIndex].Cells[9].Value;

            if (val1 != null && val2 != null && val3 != null && val4 != null && val5 != null && val6 != null && val11 != null && val111 != null && val1111 != null && val11111 != null)
            {
                Int32 _SUMVAL = 0;
                Int32 _orderqty = 0;

                _SUMVAL = Convert.ToInt32(val1) + Convert.ToInt32(val2) + Convert.ToInt32(val3) + Convert.ToInt32(val4) + Convert.ToInt32(val5) + Convert.ToInt32(val6) + Convert.ToInt32(val11) + Convert.ToInt32(val111) + Convert.ToInt32(val1111) + Convert.ToInt32(val11111);
                _orderqty = Convert.ToInt32(gviconicsizechart.Rows[e.RowIndex].Cells["orderqty"].Value);

                if (_SUMVAL == _orderqty)
                {

                    //gvsizebreakdown.RowsDefaultCellStyle.BackColor = System.Drawing.Color.Green;
                    gviconicsizechart.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.Green;
                }
                else
                {
                    gviconicsizechart.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                    //gvsizebreakdown.RowsDefaultCellStyle.BackColor = System.Drawing.Color.Red;
                }
            }

        }

        private void tabPage18_Click(object sender, EventArgs e)
        {

        }

        private void btnsplashsearch_Click(object sender, EventArgs e)
        {
            GVPOSPLASHDETAILS.Columns.Clear();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            GVPOSPLASHDETAILS.DataSource = null;
            GVSPLASHSIZEBREAKDOWN.DataSource = null;
            dt = bal.IU_bomlist("powisehitqty", Convert.ToInt32(txtsplashsizebreakdown.Text.Trim().ToUpper()));


            if (dt.Rows.Count > 0)
            {
                GVPOSPLASHDETAILS.DataSource = dt;
                Common.gridcolor1(GVPOSPLASHDETAILS);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                GVPOSPLASHDETAILS.Columns.Add(btn);
                btn.HeaderText = "LOCATION WISE QTY ";
                btn.Text = "Click Me";
                btn.Name = "btnview";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;


            }
            SPLASHSIZEBREAKDOWNSHEET();

        }


        private void ICONISIZEBREAKDOWNSHEET()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //txtsearchasosposheet

            System.Data.DataTable dtreport1 = new System.Data.DataTable();
            BAL_booking bal1 = new BAL_booking();
            dtreport1 = bal1.IU_bomlist("SPLASHLOCATIONWISESIZECHART", Convert.ToInt32(txticonicesizesheet.Text));
            if (dtreport1.Rows.Count > 0)
            {
                this.Enabled = false;
                View_Report_ICONIC("LANDMARKPOSIZESHEET", "", dtreport1, "L");
                RPTICONIC.Show();
                this.Enabled = true;
            }
        }
        private void SPLASHSIZEBREAKDOWNSHEET_view(Int32 _hitid)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //txtsearchasosposheet
            GVSPLASHSIZEBREAKDOWN.ColumnCount = 25;

            foreach (DataGridViewRow rw in GVPOSPLASHDETAILS.Rows)
            {
                //gviconicsizechart.ColumnCount = 7;
                GVSPLASHSIZEBREAKDOWN.Columns[0].HeaderText = "SPAE";
                GVSPLASHSIZEBREAKDOWN.Columns[1].HeaderText = "SPQA";
                GVSPLASHSIZEBREAKDOWN.Columns[2].HeaderText = "SPBH";
                GVSPLASHSIZEBREAKDOWN.Columns[3].HeaderText = "SPKW";
                GVSPLASHSIZEBREAKDOWN.Columns[4].HeaderText = "SPRY";
                GVSPLASHSIZEBREAKDOWN.Columns[5].HeaderText = "SPJE";
                GVSPLASHSIZEBREAKDOWN.Columns[6].HeaderText = "SPDM";
                GVSPLASHSIZEBREAKDOWN.Columns[7].HeaderText = "SPOM";
                GVSPLASHSIZEBREAKDOWN.Columns[8].HeaderText = "SPJO";
                GVSPLASHSIZEBREAKDOWN.Columns[9].HeaderText = "SPIN";
                GVSPLASHSIZEBREAKDOWN.Columns[10].HeaderText = "SPEG";
                GVSPLASHSIZEBREAKDOWN.Columns[11].HeaderText = "SPLB";
                GVSPLASHSIZEBREAKDOWN.Columns[12].HeaderText = "SPPK";
                GVSPLASHSIZEBREAKDOWN.Columns[13].HeaderText = "SPTZ";
                GVSPLASHSIZEBREAKDOWN.Columns[14].HeaderText = "SPLY";
                GVSPLASHSIZEBREAKDOWN.Columns[15].HeaderText = "SPKE";
                GVSPLASHSIZEBREAKDOWN.Columns[16].HeaderText = "SPLK";
                GVSPLASHSIZEBREAKDOWN.Columns[17].HeaderText = "SPNG";
                GVSPLASHSIZEBREAKDOWN.Columns[18].HeaderText = "SP01";
                GVSPLASHSIZEBREAKDOWN.Columns[19].HeaderText = "SP02";
                GVSPLASHSIZEBREAKDOWN.Columns[20].HeaderText = "SPLW";
                GVSPLASHSIZEBREAKDOWN.Columns[21].HeaderText = "SPTH";
                GVSPLASHSIZEBREAKDOWN.Columns[22].HeaderText = "SPIQ";
                GVSPLASHSIZEBREAKDOWN.Columns[23].HeaderText = "SPAL";
                GVSPLASHSIZEBREAKDOWN.Columns[24].HeaderText = "SPTN";

            }

            //System.Data.DataTable dtreport1 = new System.Data.DataTable();
            //BAL_booking bal1 = new BAL_booking();
            //dtreport1 = bal1.IU_bomlist_view("SPLASHLOCATIONWISESIZECHART_view", Convert.ToInt32(_hitid_master));

            //          for (int m = 0; m < dtreport1.Rows.Count; m++)
            //          {

            //              string _location = dtreport1.Rows[m]["locationname"].ToString();
            //              string _size = dtreport1.Rows[m]["size"].ToString();
            //              //Int32 _qty = Convert.ToInt32(GVSPLASHSIZEBREAKDOWN[_location,m].Value);
            //              //GVSPLASHSIZEBREAKDOWN[j, m].Value
            //              GVSPLASHSIZEBREAKDOWN[_location, m].Value = Convert.ToInt32(dtreport1.Rows[m]["qty"].ToString());
            //              //GVSPLASHSIZEBREAKDOWN.Rows[m + 1].Cells[_location].Value = Convert.ToInt32(dtreport1.Rows[m]["qty"].ToString());
            //          }
            //      }
            //  }
        }
        private void SPLASHSIZEBREAKDOWNSHEET()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //txtsearchasosposheet

            System.Data.DataTable dtreport1 = new System.Data.DataTable();
            BAL_booking bal1 = new BAL_booking();
            dtreport1 = bal1.IU_bomlist("SPLASHLOCATIONWISESIZECHART", Convert.ToInt32(txtsplashsizebreakdown.Text));
            if (dtreport1.Rows.Count > 0)
            {
                this.Enabled = false;
                View_Report_SPLASH("Copy (2) of LANDMARKPOSIZESHEET", "", dtreport1, "L");
                RPTSPLASH.Show();
                this.Enabled = true;
            }

        }
        public bool checkpoexist_HITID()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.landmarksizebreakdownqties
                          where x.hitid == Convert.ToInt32(_hitid_master)
                          select x).ToList();
            if (getall.Count() > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        private void btnsplash_Click(object sender, EventArgs e)
        {

            //ICONIC UPDATE
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            this.Enabled = false;
            LBLPLEASEWAIT.Visible = true;


            Int32 _sizeid = 0;
            Int32 _hitid = 0;
            Int32 cnt = 0;
            //break;

            //cnt = gvsizebreakdown.Rows.Count;

            for (int m = 0; m < GVSPLASHSIZEBREAKDOWN.Rows.Count; m++)
            {

                _sizeid = Convert.ToInt32(GVSPLASHSIZEBREAKDOWN["sizeid", m].Value);
                //_sizeid = Convert.ToInt32(dr1.Cells["sizeid"].Value);
                _hitid = Convert.ToInt32(GVSPLASHSIZEBREAKDOWN["hitid", m].Value);

                /*var getlocation = (from x in context.landmarklocationlist_SPALs
                                   where x.type == "SPLASH"
                                   select x).ToList();*/

                var getlocation = (from x in context.landmarklocationlist_SPALs
                                   where x.type == "SPLASH"
                                   select x).ToList();
                if (getlocation.Count() > 0)
                {
                    for (int j = 0; j < getlocation.Count(); j++)
                    {
                        
                        string _location = getlocation[j].locationname.Trim().ToString();
                        Int32 _qty = Convert.ToInt32(GVSPLASHSIZEBREAKDOWN[j, m].Value);
                        //Int32 _qty = Convert.ToInt32(GVSPLASHSIZEBREAKDOWN.Rows[m].Cells[_location].Value.ToString());
                        App_Code.landmarksizebreakdownqty l = new garment_erp2.App_Code.landmarksizebreakdownqty()
                        {
                            hitid = Convert.ToInt32(_hitid),
                            locationid = getlocation[j].locationid,
                            qty = Convert.ToInt32(_qty),
                            sizeid = Convert.ToInt32(_sizeid),
                            pono = Convert.ToInt32(txtsplashsizebreakdown.Text),
                            datetime = DateTime.Now,
                            username = Common.Username1,

                        };
                        context.landmarksizebreakdownqties.InsertOnSubmit(l);
                        context.SubmitChanges();

                    }
                }
                //cnt--;


            }
            SPLASHSIZEBREAKDOWNSHEET();
            GVSPLASHSIZEBREAKDOWN.DataSource = null;
            PNLSPLASH.Visible = false;
            LBLPLEASEWAIT.Visible = false;
            this.Enabled = true;
            this.Text = "PO ISSUED VOUCHER";
            MessageBox.Show("SIZE SHEET UPDATED SUCCESSFULLY");

        }

        private void GVSPLASHSIZEBREAKDOWN_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            object val1 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[0].Value;
            object val2 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[1].Value;
            object val3 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[2].Value;
            object val4 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[3].Value;
            object val5 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[4].Value;
            object val6 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[5].Value;

            object val11 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[6].Value;
            object val21 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[7].Value;
            object val31 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[8].Value;
            object val41 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[9].Value;
            object val51 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[10].Value;
            object val61 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[11].Value;

            object val111 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[12].Value;
            object val211 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[13].Value;
            object val311 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[14].Value;
            object val411 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[15].Value;
            object val511 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[16].Value;
            object val611 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[17].Value;

            object val515 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[18].Value;
            object val616 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[19].Value;
            object val617 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[20].Value;
            object val6171 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[21].Value;
            object val6172 = GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells[22].Value;

            //if (val1 != null && val2 != null && val3 != null && val4 != null && val5 != null && val6 != null && val11 != null && val21 != null && val31 != null && val41 != null && val51 != null && val61 != null && val111 != null && val211 != null && val311 != null && val411 != null && val511 != null && val611 != null && val515 != null && val616 != null)
            if (val1 != null && val2 != null && val3 != null && val4 != null && val5 != null && val6 != null && val11 != null && val21 != null && val31 != null && val41 != null && val51 != null && val61 != null && val111 != null && val211 != null && val311 != null && val411 != null && val511 != null && val616 != null && val617 != null && val6171 != null && val6172 != null)
            {
                Int32 _SUMVAL = 0;
                Int32 _orderqty = 0;

                _SUMVAL = Convert.ToInt32(val1) + Convert.ToInt32(val2) + Convert.ToInt32(val3) + Convert.ToInt32(val4) + Convert.ToInt32(val5) + Convert.ToInt32(val6) + Convert.ToInt32(val11) + Convert.ToInt32(val21) + Convert.ToInt32(val31) + Convert.ToInt32(val41) + Convert.ToInt32(val51) + Convert.ToInt32(val61) + Convert.ToInt32(val111) + Convert.ToInt32(val211) + Convert.ToInt32(val311) + Convert.ToInt32(val411) + Convert.ToInt32(val511) + Convert.ToInt32(val611) + Convert.ToInt32(val515) + Convert.ToInt32(val616) + Convert.ToInt32(val617) + Convert.ToInt32(val6171) + Convert.ToInt32(val6172);
                //_SUMVAL = Convert.ToInt32(val1) + Convert.ToInt32(val2) + Convert.ToInt32(val3) + Convert.ToInt32(val4) + Convert.ToInt32(val5) + Convert.ToInt32(val6) + Convert.ToInt32(val11) + Convert.ToInt32(val21) + Convert.ToInt32(val31) + Convert.ToInt32(val41) + Convert.ToInt32(val51) + Convert.ToInt32(val61) + Convert.ToInt32(val111) + Convert.ToInt32(val211) + Convert.ToInt32(val311) + Convert.ToInt32(val411);

                _orderqty = Convert.ToInt32(GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].Cells["orderqty"].Value);

                if (_SUMVAL == _orderqty)
                {

                    //gvsizebreakdown.RowsDefaultCellStyle.BackColor = System.Drawing.Color.Green;
                    GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.Green;
                }
                else
                {
                    GVSPLASHSIZEBREAKDOWN.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                    //gvsizebreakdown.RowsDefaultCellStyle.BackColor = System.Drawing.Color.Red;
                }
            }

        }

        private void GVPOSPLASHDETAILS_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GVPOSPLASHDETAILS.IsCurrentCellDirty)
            {
                GVPOSPLASHDETAILS.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

        }

        private void GVPOSPLASHDETAILS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //dt = null;
            //DataTable merg = new DataTable();
            //GVSPLASHSIZEBREAKDOWN.DataSource = null;
            //GVSPLASHSIZEBREAKDOWN.ColumnCount = 0;

            //int i = 0;

            //Int32 _hitd = 0;

            //foreach (DataGridViewRow rw1 in GVPOSPLASHDETAILS.Rows)
            //{
            //    if (Convert.ToBoolean(rw1.Cells[0].Value) == true)
            //    {

            //        i = i + 1;
            //    }
            //}
            //if (i > 1)
            //{ MessageBox.Show("please select any one item"); }
            //else
            //{
            //    foreach (DataGridViewRow rw1 in GVPOSPLASHDETAILS.Rows)
            //    {
            //        if (Convert.ToBoolean(rw1.Cells[0].Value) == true)
            //        {


            //            _hitd = Convert.ToInt32(rw1.Cells["hitid"].Value.ToString());
            //            _hitid_master = _hitd;
            //            var CHKpoint1 = (from x in context.landmarksizebreakdownqties
            //                             where x.hitid == _hitid_master
            //                             select x).ToList();
            //            if (CHKpoint1.Count() > 1)
            //            {
            //                MessageBox.Show("Selected PO NO  # " + CHKpoint1[0].pono + " Size Break Down Already Allocated , Please Check Print Out Option !");
            //                //SPLASHSIZEBREAKDOWNSHEET_view(_hitid_master);
            //                GVSPLASHSIZEBREAKDOWN.DataSource = null; i = 0;
            //                break;
            //            }
            //        }
            //    }
            //    if (i == 1)
            //    {
            //        foreach (DataGridViewRow rw in GVPOSPLASHDETAILS.Rows)
            //        {
            //            if (Convert.ToBoolean(rw.Cells[0].Value) == true)
            //            {
            //                dt = bal.IU_bomlist("mainsizebreakdownsheet1", _hitd);
            //                merg.Merge(dt);
            //                GVSPLASHSIZEBREAKDOWN.ColumnCount = 23;
            //                GVSPLASHSIZEBREAKDOWN.DataSource = merg;
            //                GVSPLASHSIZEBREAKDOWN.Columns["hitid"].Visible = false;
            //                GVSPLASHSIZEBREAKDOWN.Columns["sizeid"].Visible = false;

            //                //gviconicsizechart.ColumnCount = 7;
            //                GVSPLASHSIZEBREAKDOWN.Columns[0].HeaderText = "SPAE";
            //                GVSPLASHSIZEBREAKDOWN.Columns[1].HeaderText = "SPQA";
            //                GVSPLASHSIZEBREAKDOWN.Columns[2].HeaderText = "SPBH";
            //                GVSPLASHSIZEBREAKDOWN.Columns[3].HeaderText = "SPKW";
            //                GVSPLASHSIZEBREAKDOWN.Columns[4].HeaderText = "SPRY";
            //                GVSPLASHSIZEBREAKDOWN.Columns[5].HeaderText = "SPJE";
            //                GVSPLASHSIZEBREAKDOWN.Columns[6].HeaderText = "SPDM";
            //                GVSPLASHSIZEBREAKDOWN.Columns[7].HeaderText = "SPOM";
            //                GVSPLASHSIZEBREAKDOWN.Columns[8].HeaderText = "SPJO";
            //                GVSPLASHSIZEBREAKDOWN.Columns[9].HeaderText = "SPIN";
            //                GVSPLASHSIZEBREAKDOWN.Columns[10].HeaderText = "SPEG";
            //                GVSPLASHSIZEBREAKDOWN.Columns[11].HeaderText = "SPLB";
            //                GVSPLASHSIZEBREAKDOWN.Columns[12].HeaderText = "SPPK";
            //                GVSPLASHSIZEBREAKDOWN.Columns[13].HeaderText = "SPTZ";
            //                GVSPLASHSIZEBREAKDOWN.Columns[14].HeaderText = "SPLY";
            //                GVSPLASHSIZEBREAKDOWN.Columns[15].HeaderText = "SPKE";
            //                GVSPLASHSIZEBREAKDOWN.Columns[16].HeaderText = "SPLK";
            //                GVSPLASHSIZEBREAKDOWN.Columns[17].HeaderText = "SPNG";
            //                GVSPLASHSIZEBREAKDOWN.Columns[18].HeaderText = "SP01";
            //                GVSPLASHSIZEBREAKDOWN.Columns[19].HeaderText = "SP02";
            //                GVSPLASHSIZEBREAKDOWN.Columns[20].HeaderText = "SPLW";
            //                GVSPLASHSIZEBREAKDOWN.Columns[21].HeaderText = "SPTH";
            //                GVSPLASHSIZEBREAKDOWN.Columns[22].HeaderText = "SPIQ";

            //            }

            //        }
            //    }
            //    //else
            //    //{
            //    //    MessageBox.Show("please select any one item");
            //    //}
            //}
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void GVPOICONICDETAILS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //dt = null;
            //DataTable merg = new DataTable();
            //gviconicsizechart.DataSource = null;
            //gviconicsizechart.ColumnCount = 0;
            //int i = 0;

            //Int32 _hitd = 0;
            //foreach (DataGridViewRow rw1 in GVPOICONICDETAILS.Rows)
            //{
            //    if (Convert.ToBoolean(rw1.Cells[0].Value) == true)
            //    {
            //        i = i + 1;
            //        _hitd = Convert.ToInt32(rw1.Cells["hitid"].Value.ToString());
            //        _hitid_master = _hitd;


            //        var CHKpoint1 = (from x in context.landmarksizebreakdownqties
            //                         where x.hitid == _hitid_master
            //                         select x).ToList();
            //        if (CHKpoint1.Count() > 1)
            //        {
            //            MessageBox.Show("Selected PO NO  # " + CHKpoint1[0].pono + " Size Break Down Already Allocated , Please Check Print Out Option !");
            //            gviconicsizechart.DataSource = null;
            //            break;
            //        }
            //    }
            //}
            //if (i == 1)
            //{
            //    foreach (DataGridViewRow rw in GVPOICONICDETAILS.Rows)
            //    {
            //        if (Convert.ToBoolean(rw.Cells[0].Value) == true)
            //        {
            //            dt = bal.IU_bomlist("mainsizebreakdownsheet1", _hitd);
            //            merg.Merge(dt);

            //            gviconicsizechart.ColumnCount = 7;
            //            gviconicsizechart.DataSource = merg;
            //            gviconicsizechart.Columns["hitid"].Visible = false;
            //            gviconicsizechart.Columns["sizeid"].Visible = false;

            //            gviconicsizechart.Columns[0].HeaderText = "IKAE(IKU)";
            //            gviconicsizechart.Columns[1].HeaderText = "IKQA(IKD)";
            //            gviconicsizechart.Columns[2].HeaderText = "IKKW(IKK)";
            //            gviconicsizechart.Columns[3].HeaderText = "IKRY(IKR)";
            //            gviconicsizechart.Columns[4].HeaderText = "IKJE(IKJ)";
            //            gviconicsizechart.Columns[5].HeaderText = "IKDM(IKD)";
            //            gviconicsizechart.Columns[6].HeaderText = "IKLB(IKL)";

            //        }

            //    }
            //}
            //else
            //{
            //    MessageBox.Show("please select any one item");


            //}
        }

        private void GVPOICONICDETAILS_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GVPOICONICDETAILS.IsCurrentCellDirty)
            {
                GVPOICONICDETAILS.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void GVSPLASHSIZEBREAKDOWN_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard_SPLASH();
                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue_SPLASH();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void gviconicsizechart_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard_ICONIC();
                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue_ICONIC();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void GVTOPMAN_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard_topman();

                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue_TOPMAN();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void GVFARAHMATLENSIZECHARTDATA_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard_FARAH();
                            break;

                        case System.Windows.Forms.Keys.A:
                            GVFARAHMATLENSIZECHARTDATA.Rows.Add();
                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue_FARAH();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void gvdunnesstore_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard_gvdunnesstore();

                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue_gvdunnesstore();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtpoinstruction_KeyDown(object sender, KeyEventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (e.KeyCode == Keys.Enter)
            {
                var getinfor = (from x in context.generateponumbers
                                where x.pono == Convert.ToInt32(txtpoinstruction.Text)
                                select x).ToList();
                if (getinfor.Count() > 0)
                {

                    string _gmttype = string.Empty;
                    string _pktype = string.Empty;
                    string _cuttype = string.Empty;
                    string _stiching = string.Empty;

                    if (getinfor[0].garmenttype == null)
                    {
                        _gmttype = "-";
                    }
                    else
                    {
                        _gmttype = getinfor[0].garmenttype.ToUpper();
                    }
                    if (getinfor[0].packinginstruction == null)
                    {
                        _pktype = "-";
                    }
                    else
                    {
                        _pktype = getinfor[0].packinginstruction.ToUpper();
                    }
                    if (getinfor[0].cuttinginstruction == null)
                    {
                        _cuttype = "-";
                    }
                    else
                    {
                        _cuttype = getinfor[0].cuttinginstruction.ToUpper();
                    }
                    if (getinfor[0].stichinginstruction == null)
                    {
                        _stiching = "-";
                    }
                    else
                    {
                        _stiching = getinfor[0].stichinginstruction.ToUpper();
                    }

                    txtpackinginstruction.Text = _pktype.ToUpper();
                    txtcuttinginstruction.Text = _cuttype.ToUpper();
                    txtsplinstruction.Text = _stiching.ToUpper();
                    txtgarmenttype.Text = _gmttype.ToUpper();
                }
            }
        }

        private void txtpoinstruction_TextChanged(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var getinfor = (from x in context.generateponumbers
            //                where x.pono == Convert.ToInt32(txtpoinstruction.Text)
            //                select x).ToList();
            //if (getinfor.Count() > 0)
            //{
            //    string _gmttype = string.Empty;
            //    string _pktype = string.Empty;
            //    string _cuttype = string.Empty;
            //    string _stiching = string.Empty;

            //    txtpackinginstruction.Text = _pktype.ToUpper();
            //    txtcuttinginstruction.Text = _cuttype.ToUpper();
            //    txtsplinstruction.Text = _stiching.ToUpper();
            //    txtgarmenttype.Text = _gmttype.ToUpper();
            //}

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                TXTPOREVISED.Visible = true; TXTPOREVISED.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                TXTPOREVISED.Visible = false;
            }
        }

        private void GVTOPMANDROP_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GVTOPMANDROP.IsCurrentCellDirty)
            {
                GVTOPMANDROP.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void GVTOPMANDROP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable merg = new DataTable();
            int i = 0;

            //dt = bal.IU_bomlist("mainsizebreakdownsheet", Convert.ToInt32(txttopmansizepono.Text.Trim().ToUpper()));

            Int32 _hitd = 0;

            foreach (DataGridViewRow rw1 in GVTOPMANDROP.Rows)
            {
                if (Convert.ToBoolean(rw1.Cells[0].Value) == true)
                {

                    i = i + 1;
                    _hitd = Convert.ToInt32(rw1.Cells["hitid"].Value.ToString());
                }
            }
            if (i == 1)
            {
                foreach (DataGridViewRow rw in GVTOPMANDROP.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {

                        dt = bal.IU_bomlist("mainsizebreakdownsheet1_TOPMAN", Convert.ToInt32(_hitd));
                        GVTOPMAN.DataSource = dt;
                        GVTOPMAN.Columns["orderqty"].ReadOnly = false;
                        Common.gridcolor2(GVTOPMAN);
                        lbltopmanhitid.Text = _hitd.ToString();

                    }

                }
            }
            else
            {
                MessageBox.Show("please select any one item");

            }
        }

        private void chkfarahposheet_CheckedChanged(object sender, EventArgs e)
        {
            if (chkfarahposheet.Checked == true)
            {
                txtfarahposheet.Visible = true;
            }
            else if (chkfarahposheet.Checked == false)
            {
                txtfarahposheet.Visible = false;
            }
        }

        private void txtsplashsizebreakdown_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsplashsearch.PerformClick();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvdunnesstore.DataSource = null;

            dt = bal.IU_bomlist("mainsizebreakdownsheet", Convert.ToInt32(txtjdpo.Text.Trim().ToUpper()));


            if (dt.Rows.Count > 0)
            {
                gvjdwilliampo.DataSource = dt;
                gvjdwilliampo.Columns["orderqty"].ReadOnly = false;

                Common.gridcolor1(gvjdwilliampo);
            }

            JDWILLIAMPOSHEETBREAKDOWN();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            if (checkpoexist(Convert.ToInt32(txtjdpo.Text)).Equals(true))
            {
                foreach (DataGridViewRow dr in gvjdwilliampo.Rows)
                {
                    this.Enabled = false;
                    App_Code.breakdownsheet b = new garment_erp2.App_Code.breakdownsheet()
                    {
                        datetime = DateTime.Now,
                        hitid = Convert.ToInt32(dr.Cells["hitid"].Value),
                        pono = Convert.ToInt32(txtjdpo.Text.Trim()),
                        size = dr.Cells["size"].Value.ToString(),
                        totalorderqty = Convert.ToInt32(dr.Cells["ORDERQTY"].Value.ToString()),
                        totalcutqty = Convert.ToInt32(dr.Cells["CUTQTY"].Value.ToString()),
                        username = Common.Username1,
                        sizeid = Convert.ToInt32(dr.Cells["sizeid"].Value),
                        waist = dr.Cells["waist"].Value.ToString().Trim(),
                        inseam = dr.Cells["inseam"].Value.ToString().Trim(),
                    };
                    context.breakdownsheets.InsertOnSubmit(b);
                    context.SubmitChanges();
                }
                MessageBox.Show("SIZE BREAK DOWN SHEET UPDATE SUCCESSFULLY");
                gvjdwilliampo.DataSource = null;
                JDWILLIAMPOSHEETBREAKDOWN();
                this.Enabled = true;
            }
            else
            {
                MessageBox.Show("DATA ALREADY EXISTS");

            }
        }

        private void txtpackinginstruction_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpoharwayparker_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                HARWAYPOSHEETBREAKDOWN();

            }
        }
        public void HARWAYPOSHEETBREAKDOWN()
        {
            //txttopmansizepono

            System.Data.DataTable dtreport1 = new System.Data.DataTable();
            BAL_booking bal1 = new BAL_booking();
            dtreport1 = bal1.GETPACKINGLIST("GETHARWAYPARKERPOSHEET", (txtpoharwayparker.Text.Trim()));
            if (dtreport1.Rows.Count > 0)
            {

                this.Enabled = false;
                View_Report_HARWAYPARKER("HARWAYPARKERPOFORMATE", "", dtreport1, "L");
                harwayposheetbrakdown.Show();
                this.Enabled = true;
            }

        }
        private void btnsearch_Click(object sender, EventArgs e)
        {
            HARWAYPOSHEETBREAKDOWN();
        }

        private void CHKNEWPO_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnpolicetrouser_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvhitwisepolicetrs.DataSource = null;

            dt = bal.IU_bomlist("mainsizebreakdownsheet11", Convert.ToInt32(txtpolicetrouserpono.Text.Trim().ToUpper()));


            if (dt.Rows.Count > 0)
            {
                gvhitwisepolicetrs.DataSource = dt;
                POLICETRSPOSHEETBREAKDOWN();
                Common.gridcolor1(gvhitwisepolicetrs);
            }
            else
            {
                MessageBox.Show("NO RECORD FOUND ! PLZ ALLOCATE SIZE BREAK DOWN SHEET IN SIZE TABLE...");

            }

            //DUNNESSTOREPOSHEETBREAKDOWN();
        }

        private void btnupdatepolice_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _HITID = 0;
            if (checkpoexistbyhitid(Convert.ToInt32(lblpolicetrshitid.Text)).Equals(true))
            {


                foreach (DataGridViewRow dr in gvpolicetrssize.Rows)
                {


                    App_Code.breakdownsheet b = new garment_erp2.App_Code.breakdownsheet()
                    {
                        datetime = DateTime.Now,
                        hitid = Convert.ToInt32(dr.Cells["hitid"].Value),
                        pono = Convert.ToInt32(txtpolicetrouserpono.Text.Trim()),
                        size = dr.Cells["size"].Value.ToString().Trim(),
                        sizeinch = dr.Cells["size_inch"].Value.ToString().Trim(),
                        totalorderqty = Convert.ToInt32(dr.Cells["ORDERQTY"].Value.ToString().Trim()),
                        totalcutqty = Convert.ToInt32(dr.Cells["CUTQTY"].Value.ToString().Trim()),
                        username = Common.Username1,
                        sizeid = Convert.ToInt32(dr.Cells["sizeid"].Value),
                        inseam = dr.Cells["inseam"].Value.ToString().Trim(),
                        waist = dr.Cells["waist"].Value.ToString().Trim(),
                    };
                    context.breakdownsheets.InsertOnSubmit(b);
                    context.SubmitChanges();
                }
                MessageBox.Show("SIZE BREAK DOWN SHEET UPDATE SUCCESSFULLY");
                POLICETRSPOSHEETBREAKDOWN();

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                gvhitwisepolicetrs.DataSource = null;

                dt = bal.IU_bomlist("mainsizebreakdownsheet11", Convert.ToInt32(txtpolicetrouserpono.Text.Trim().ToUpper()));


                if (dt.Rows.Count > 0)
                {
                    gvhitwisepolicetrs.DataSource = dt;
                    Common.gridcolor1(gvhitwisepolicetrs);
                }
            }
            else { MessageBox.Show("SELECT DROP ALREADY SIZE BREAKDOWN UPLOADED...!"); }

        }

        private void gvhitwisepolicetrs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable merg = new DataTable();
            int i = 0;

            //dt = bal.IU_bomlist("mainsizebreakdownsheet", Convert.ToInt32(txttopmansizepono.Text.Trim().ToUpper()));

            Int32 _hitd = 0;

            foreach (DataGridViewRow rw1 in gvhitwisepolicetrs.Rows)
            {
                if (Convert.ToBoolean(rw1.Cells[0].Value) == true)
                {

                    i = i + 1;
                    _hitd = Convert.ToInt32(rw1.Cells["hitid"].Value.ToString());
                }
            }
            if (i == 1)
            {
                foreach (DataGridViewRow rw in gvhitwisepolicetrs.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {

                        lblpolicetrshitid.Text = _hitd.ToString();
                        dt = bal.IU_bomlist("mainsizebreakdownsheet1_POLICETRS", Convert.ToInt32(_hitd));
                        gvpolicetrssize.DataSource = dt;
                        gvpolicetrssize.Columns["orderqty"].ReadOnly = false;
                        Common.gridcolor1(gvpolicetrssize);

                    }

                }
            }
            else
            {
                MessageBox.Show("please select any one item");

            }

        }

        private void gvhitwisepolicetrs_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvhitwisepolicetrs.IsCurrentCellDirty)
            {
                gvhitwisepolicetrs.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvpolicetrssize_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard_POLICETRS();

                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue_PLCTRS();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void chkbuyercode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbuyercode.Checked == true)
            {
                txtbuyercode.Visible = true;
            }
            else if (chkbuyercode.Checked == false)
            {
                txtbuyercode.Visible = false;
            }
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void tabPage23_Click(object sender, EventArgs e)
        {

        }

        private void GVPOSPLASHDETAILS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVPOSPLASHDETAILS.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                dt = null;
                DataTable merg = new DataTable();
                GVSPLASHSIZEBREAKDOWN.DataSource = null;
                GVSPLASHSIZEBREAKDOWN.ColumnCount = 0;

                int i = 0;

                Int32 _hitd = 0;
                _hitd = Convert.ToInt32((GVPOSPLASHDETAILS["HITID", e.RowIndex].Value.ToString()));

                var CHKpoint1 = (from x in context.landmarksizebreakdownqties
                                 where x.hitid == _hitd
                                 select x).ToList();
                if (CHKpoint1.Count() <= 0)
                {

                    if (_hitd > 0)
                    {
                        dt = bal.IU_bomlist("mainsizebreakdownsheet1", _hitd);

                        merg.Merge(dt);
                        GVSPLASHSIZEBREAKDOWN.ColumnCount = 25;
                        GVSPLASHSIZEBREAKDOWN.DataSource = merg;
                        GVSPLASHSIZEBREAKDOWN.Columns["hitid"].Visible = false;
                        GVSPLASHSIZEBREAKDOWN.Columns["sizeid"].Visible = false;

                        //gviconicsizechart.ColumnCount = 7;
                        GVSPLASHSIZEBREAKDOWN.Columns[0].HeaderText = "SPAE";
                        GVSPLASHSIZEBREAKDOWN.Columns[1].HeaderText = "SPQA";
                        GVSPLASHSIZEBREAKDOWN.Columns[2].HeaderText = "SPBH";
                        GVSPLASHSIZEBREAKDOWN.Columns[3].HeaderText = "SPKW";
                        GVSPLASHSIZEBREAKDOWN.Columns[4].HeaderText = "SPRY";
                        GVSPLASHSIZEBREAKDOWN.Columns[5].HeaderText = "SPJE";
                        GVSPLASHSIZEBREAKDOWN.Columns[6].HeaderText = "SPDM";
                        GVSPLASHSIZEBREAKDOWN.Columns[7].HeaderText = "SPOM";
                        GVSPLASHSIZEBREAKDOWN.Columns[8].HeaderText = "SPJO";
                        GVSPLASHSIZEBREAKDOWN.Columns[9].HeaderText = "SPIN";
                        GVSPLASHSIZEBREAKDOWN.Columns[10].HeaderText = "SPEG";
                        GVSPLASHSIZEBREAKDOWN.Columns[11].HeaderText = "SPLB";
                        GVSPLASHSIZEBREAKDOWN.Columns[12].HeaderText = "SPPK";
                        GVSPLASHSIZEBREAKDOWN.Columns[13].HeaderText = "SPTZ";
                        GVSPLASHSIZEBREAKDOWN.Columns[14].HeaderText = "SPLY";
                        GVSPLASHSIZEBREAKDOWN.Columns[15].HeaderText = "SPKE";
                        GVSPLASHSIZEBREAKDOWN.Columns[16].HeaderText = "SPLK";
                        GVSPLASHSIZEBREAKDOWN.Columns[17].HeaderText = "SPNG";
                        GVSPLASHSIZEBREAKDOWN.Columns[18].HeaderText = "SP01";
                        GVSPLASHSIZEBREAKDOWN.Columns[19].HeaderText = "SP02";
                        GVSPLASHSIZEBREAKDOWN.Columns[20].HeaderText = "SPLW";
                        GVSPLASHSIZEBREAKDOWN.Columns[21].HeaderText = "SPTH";
                        GVSPLASHSIZEBREAKDOWN.Columns[22].HeaderText = "SPIQ";
                        GVSPLASHSIZEBREAKDOWN.Columns[23].HeaderText = "SPAL";
                        GVSPLASHSIZEBREAKDOWN.Columns[24].HeaderText = "SPTN";
                        PNLSPLASH.Visible = true;

                    }
                }
                else
                {
                    MessageBox.Show("Selected PO NO  # " + CHKpoint1[0].pono + " Size Break Down Already Allocated BY " + CHKpoint1[0].username + ", Please Check Print Out Option !", "PO INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    PNLSPLASH.Visible = false;
                }

            }
        }

        private void GVPOICONICDETAILS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVPOICONICDETAILS.Columns["btnview_ICONIC"].Index && e.RowIndex >= 0)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                dt = null;
                DataTable merg = new DataTable();
                gviconicsizechart.DataSource = null;
                gviconicsizechart.ColumnCount = 0;

                Int32 _hitd = 0;
                _hitd = Convert.ToInt32((GVPOICONICDETAILS["HITID", e.RowIndex].Value.ToString()));

                lblbuyerstyelno.Text = (GVPOICONICDETAILS["buyerstyleno", e.RowIndex].Value.ToString());
                var CHKpoint1 = (from x in context.landmarksizebreakdownqties
                                 where x.hitid == _hitd
                                 select x).ToList();
                if (CHKpoint1.Count() <= 0)
                {
                    PNLICONIC.Visible = true;
                    if (_hitd > 0)
                    {
                        dt = bal.IU_bomlist("mainsizebreakdownsheet1", _hitd);
                        merg.Merge(dt);

                        gviconicsizechart.ColumnCount = 10;
                        gviconicsizechart.DataSource = merg;
                        gviconicsizechart.Columns["hitid"].Visible = false;
                        gviconicsizechart.Columns["sizeid"].Visible = false;

                        gviconicsizechart.Columns[0].HeaderText = "IKAE(IKU)";
                        gviconicsizechart.Columns[1].HeaderText = "IKQA(IKD)";
                        gviconicsizechart.Columns[2].HeaderText = "IKKW(IKK)";
                        gviconicsizechart.Columns[3].HeaderText = "IKRY(IKR)";
                        gviconicsizechart.Columns[4].HeaderText = "IKJE(IKJ)";
                        gviconicsizechart.Columns[5].HeaderText = "IKDM(IKD)";
                        gviconicsizechart.Columns[6].HeaderText = "IKLB(IKL)";
                        gviconicsizechart.Columns[7].HeaderText = "IKOM";
                        gviconicsizechart.Columns[8].HeaderText = "LMICDC(IKLW)";
                        gviconicsizechart.Columns[9].HeaderText = "Riyadh(IKRY)";
                        gviconicsizechart.Rows[0].Cells[0].Value = 0;

                        for (int ks = 0; ks < dt.Rows.Count; ks++)
                        {
                            gviconicsizechart.Rows[ks].Cells[0].Value = 0;
                            gviconicsizechart.Rows[ks].Cells[1].Value = 0;
                            gviconicsizechart.Rows[ks].Cells[2].Value = 0;
                            gviconicsizechart.Rows[ks].Cells[3].Value = 0;
                            gviconicsizechart.Rows[ks].Cells[4].Value = 0;
                            gviconicsizechart.Rows[ks].Cells[5].Value = 0;
                            gviconicsizechart.Rows[ks].Cells[6].Value = 0;
                            gviconicsizechart.Rows[ks].Cells[7].Value = 0;
                            gviconicsizechart.Rows[ks].Cells[8].Value = 0;
                            gviconicsizechart.Rows[ks].Cells[9].Value = 0;
                        }

                        //gviconicsizechart.Rows[e.RowIndex].DefaultCellStyle.BackColor

                        Common.gridcolor2(gviconicsizechart);

                    }
                }

                else
                {
                    MessageBox.Show("Selected PO NO  # " + CHKpoint1[0].pono + " Size Break Down Already Allocated BY " + CHKpoint1[0].username + ", Please Check Print Out Option !", "PO INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    PNLICONIC.Visible = false;
                }

            }

        }

        private void GVSPLASHSIZEBREAKDOWN_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gviconicsizechart_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void RPTSPLASH_Load(object sender, EventArgs e)
        {

        }

        private void txticonicesizesheet_TextChanged(object sender, EventArgs e)
        {

        }
        

        private void btnsearchNewLookPO_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            GVNEWLOOK.DataSource = null;
            dt = null;
            GVNEWLOOKDROP.DataSource = null;
            dt = bal.IU_bomlist("powisehitqty", Convert.ToInt32(txttopmansizepono.Text.Trim().ToUpper()));

            if (dt.Rows.Count > 0)
            {
                GVNEWLOOKDROP.DataSource = dt;
                Common.gridcolor2(GVNEWLOOK);
            }
            NewLookPOSHEETBREAKDOWN();
        }
        public void NewLookPOSHEETBREAKDOWN()
        {
            System.Data.DataTable dtreport1 = new System.Data.DataTable();
            BAL_booking bal1 = new BAL_booking();
            dtreport1 = bal1.IU_bomlist("posheetbreakdownsheet_NewLook", Convert.ToInt32(txttopmansizepono.Text));
            if (dtreport1.Rows.Count > 0)
            {

                this.Enabled = false;
                View_Report_topman("Newlooksizebreakdownsheet", "", dtreport1, "P");
                GVNEWLOOKSIZESHEET1.Show();
                this.Enabled = true;
            }
        }
        private void tabPage7_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (checkpoexistbyhitid(Convert.ToInt32(lbltopmanhitid.Text)).Equals(true))
            {

                foreach (DataGridViewRow dr in GVNEWLOOKDROP.Rows)
                {
                    App_Code.breakdownsheet b = new garment_erp2.App_Code.breakdownsheet()
                    {
                        datetime = DateTime.Now,
                        EANBARCODE = dr.Cells["EAN BARCODE"].Value.ToString().Trim(),
                        hitid = Convert.ToInt32(dr.Cells["hitid"].Value),
                        pono = Convert.ToInt32(txttopmansizepono.Text.Trim()),
                        totalorderqty = Convert.ToInt32(dr.Cells["ORDERQTY"].Value),
                        totalcutqty = Convert.ToInt32(dr.Cells["CUTQTY"].Value),
                        size = dr.Cells["size"].Value.ToString(),
                        //ratio = Convert.ToInt32(dr.Cells["TXTPACKRATIONTOPMAN"].Value),
                        packratio = dr.Cells["TXTPACKRATIONTOPMAN"].Value.ToString(),
                        unitsinpacks = dr.Cells["TXTUNITINPACK"].Value.ToString(),
                        unitsinpackssingle = dr.Cells["TXTUNITSASSINGLETOPMAN"].Value.ToString(),
                        username = Common.Username1,
                        sizebreakdowncomment = TXTTOPMANSIZECOMMENT.Text.Trim().ToUpper(),
                        sizeid = Convert.ToInt32(dr.Cells["sizeid"].Value),
                        waist = dr.Cells["waist"].Value.ToString(),
                        inseam = dr.Cells["inseam"].Value.ToString(),
                    };
                    context.breakdownsheets.InsertOnSubmit(b);
                    context.SubmitChanges();
                }
                MessageBox.Show("SIZE BREAK DOWN SHEET UPDATE SUCCESSFULLY");
                GVTOPMAN.DataSource = null;
                NewLookPOSHEETBREAKDOWN();
            }
            else
            {
                MessageBox.Show("DATA ALREADY EXISTS");

            }
        }

        private void GVNEWLOOKDROP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage8_Click(object sender, EventArgs e)
        {

        }

        //public void NewLookPOSHEETBREAKDOWN()
        //{
        //    //txttopmansizepono

        //    System.Data.DataTable dtreport1 = new System.Data.DataTable();
        //    BAL_booking bal1 = new BAL_booking();
        //    dtreport1 = bal1.IU_bomlist("posheetbreakdownsheet_topman", Convert.ToInt32(txttopmansizepono.Text));
        //    if (dtreport1.Rows.Count > 0)
        //    {

        //        this.Enabled = false;
        //        View_Report_topman("topmansizebreakdownsheet", "", dtreport1, "P");
        //        GVNEWLOOKSIZESHEET1.Show();
        //        this.Enabled = true;
        //    }

        //}
        private void button6_Click(object sender, EventArgs e)
        {
            PNLSPLASH.Visible = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            PNLICONIC.Visible = false;
        }

    }
}
