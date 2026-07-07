using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using System.IO;
using garment_erp2.App_Code;


namespace garment_erp2.sample
{
    public partial class samplereport : Form
    {
        public string rpttype, rptpara, rptMenu;

        DataTable dtmain = new DataTable();
        DataTable dtprint = new DataTable();
        DataTable dtprintsmplecnt = new DataTable();
        Int32 _ID = 0;
        DataTable process = new DataTable();
        DataTable process1 = new DataTable();
        public samplereport()
        {
            InitializeComponent();
        }

        private void bind_daily_pattern()
        {
            BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            BAL_plane balplan = new BAL_plane();
            DataTable dt = new DataTable();
            dt = balplan.Daily_report_Sample("daily_patternmaker");
            if (dt.Rows.Count > 0)
            {
                GVPATTERN.DataSource = dt;
                Common.gridcolor2(GVPATTERN);
            }
        }

        private void bind_daily_AUDIT()
        {
            BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            BAL_plane balplan = new BAL_plane();
            DataTable dt = new DataTable();
            dt = balplan.Daily_report_Sample("daily_audit");
            if (dt.Rows.Count > 0)
            {

                GVAUDIT.DataSource = dt;
                Common.gridcolor2(GVAUDIT);

            }
        }
        private void bind_daily_WASHING()
        {
            BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            BAL_plane balplan = new BAL_plane();
            DataTable dt = new DataTable();
            dt = balplan.Daily_report_Sample("daily_washing");
            if (dt.Rows.Count > 0)
            {
                GVWASHING.DataSource = dt;
                Common.gridcolor2(GVWASHING);

            }
        }
        private void bind_daily_cutting()
        {
            BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            BAL_plane balplan = new BAL_plane();
            DataTable dt = new DataTable();
            dt = balplan.Daily_report_Sample("daily_cutting");
            if (dt.Rows.Count > 0)
            {
                GVCUTTING.DataSource = dt;

                Common.gridcolor1(GVCUTTING);

            }
        }
        private void bind_daily_samplemaker()
        {
            BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            BAL_plane balplan = new BAL_plane();
            DataTable dt = new DataTable();
            dt = balplan.Daily_report_Sample("daily_samplemaker");
            if (dt.Rows.Count > 0)
            {
                GVSMP.DataSource = dt;
                Common.gridcolor1(GVSMP);
            }
        }
        private void bind_daily_FINISHING()
        {
            BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            BAL_plane balplan = new BAL_plane();
            DataTable dt = new DataTable();
            dt = balplan.Daily_report_Sample("daily_finishing");
            if (dt.Rows.Count > 0)
            {
                GVFINISH.DataSource = dt;

                Common.gridcolor2(GVFINISH);
            }
        }
        private void samplereport_Load(object sender, EventArgs e)
        {
            Control_disable();
            BIND_MERCH();
            bind_brandname();
            //bind_etfno();
            //bind_color();
            bind_samplestatus();
            bind_daily_cutting();
            bind_daily_FINISHING();
            bind_daily_pattern();
            bind_daily_samplemaker();
            bind_daily_AUDIT();
            bind_daily_WASHING();
            bind_samplemakername();
            //bind_samplemakername();
            bind_sampledetails();
            bind_eurolist();
            bind_season();
            allstatus();
            //ALLSAMPLETYPE();
            GETLASTPLANDATE();
            bind_sampleplannedchart();
            //briefsamplemakerreport();
            remadesamplelist();
            bind_merchreport();
            bind_fcyreport();
            bind_sampletype();

            this.WindowState = FormWindowState.Maximized;

        }

        private void bind_fcyreport()
        {
            chkfactory.Items.Clear();
            DataTable dt = new DataTable();
            BAL_ADD_TRADING tr = new BAL_ADD_TRADING();
            dt = tr.BIND_BRANDNAME("bind_FCYNAME");
            for (int k = 0; k < dt.Rows.Count; k++)
            {
                chkfactory.Items.Add(dt.Rows[k][1].ToString().ToUpper());

            }
        }
        private void bind_merchreport()
        {
            chkstatuslist.Items.Clear();
            DataTable dt = new DataTable();
            BAL_ADD_TRADING tr = new BAL_ADD_TRADING();
            dt = tr.BIND_BRANDNAME("bind_merch");
            for (int k = 0; k < dt.Rows.Count; k++)
            {
                chkmerchreport.Items.Add(dt.Rows[k][1].ToString().ToUpper());

            }
        }

        private void remadesamplelist()
        {
            gvremadesamplelist.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dt = bal.IU_bomlist1("remadesamplelist");

            if (dt.Rows.Count > 0)
            {

                gvremadesamplelist.DataSource = dt;

                Common.gridcolor1(gvremadesamplelist);
            }
        }

        private void briefsamplemakerreport()
        {
            string _from = ""; //(Convert.ToDateTime(dateTimePicker2.Text).ToString("MM/dd/yyyy"));
            string _to = ""; //Convert.ToDateTime(dateTimePicker1.Text).ToString("MM/dd/yyyy");

            gvsamplemaker.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dt = bal.IU_bomlist1("samplemaker_report_m31");

            if (dt.Rows.Count > 0)
            {
                gvsamplemaker.DataSource = dt;
                Common.gridcolor1(gvsamplemaker);
            }
            grid_color_smplemaker();
        }

        private void GETLASTPLANDATE()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("getlastplandate");
            if (dt != null && dt.Rows.Count > 0)
            {
                dtpstartplann.Text = dt.Rows[0][0].ToString();
                lbllastplandate.Text = "LAST PLAN DATE: " + dt.Rows[0][0].ToString();
            }
        }

        private void ALLSAMPLETYPE()
        {
            chkstatuslist.Items.Clear();
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("BINDALLSAMPLETYPE");
            for (int k = 0; k < dt.Rows.Count; k++)
            {
                chkstatuslist.Items.Add(dt.Rows[k][0].ToString().ToUpper());
                chkstatus.Items.Add(dt.Rows[k][0].ToString().ToUpper());

            }

        }

        private void allstatus()
        {

            chkmerchlist.Items.Add("PENDING");
            chkmerchlist.Items.Add("PATTERN");
            //chkmerchlist.Items.Add("AWTC ( AWAITING TO CUT). ");
            // chkmerchlist.Items.Add("AWTC ( AWAITING TO CUT)");
            //chkmerchlist.Items.Add("CDAA ( CUTTING DONE AWAITING ALLOCATION");
            chkmerchlist.Items.Add("AWTC ( AWAITING TO CUT)");
            chkmerchlist.Items.Add("CDAA ( CUTTING DONE AWAITING ALLOCATION)");
            chkmerchlist.Items.Add("SAMPLE MAKER");
            chkmerchlist.Items.Add("LINE");
            chkmerchlist.Items.Add("FINISHING");
            chkmerchlist.Items.Add("WASHING");
            chkmerchlist.Items.Add("AUDIT");
            chkmerchlist.Items.Add("APPROVED");
            chkmerchlist.Items.Add("REJECT");
            chkmerchlist.Items.Add("DISPATCH SAMPLE");
            chkmerchlist.Items.Add("DROP");


            //checkedListBox11.Items.Add("PENDING");
            //checkedListBox11.Items.Add("PATTERN");
            //checkedListBox11.Items.Add("CUTTING/A");
            //checkedListBox11.Items.Add("CUTTING/B");
            //checkedListBox11.Items.Add("SAMPLE MAKER");
            //checkedListBox11.Items.Add("LINE");
            //checkedListBox11.Items.Add("FINISHING");
            //checkedListBox11.Items.Add("WASHING");
            //checkedListBox11.Items.Add("AUDIT");
            //checkedListBox11.Items.Add("APPROVED");
            //checkedListBox11.Items.Add("REJECT");
            //checkedListBox11.Items.Add("DISPATCH SAMPLE");
            //checkedListBox11.Items.Add("DROP");


        }

        private void BIND_MERCH()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("bindmerch");

            DDLMERCH.DataSource = dt;
            DDLMERCH.DisplayMember = "USERNAME";
            DDLMERCH.ValueMember = "regid";

            ddlplanningmerch.DataSource = dt;
            ddlplanningmerch.DisplayMember = "USERNAME";
            ddlplanningmerch.ValueMember = "regid";

        }
        private void bind_samplemakername()
        {
            erpdbDataContext context = new erpdbDataContext();
            var query2 = (from x in context.samplemakerdepartments
                          join x2 in context.developmentusernamedetails
                          on x.samplemakerdeptid equals x2.samplemakerdeptid
                          where x.samplemakerdept == "SAMPLE MAKER"
                          select new
                          {
                              x.samplemakerdeptid,
                              x2.username
                          }).ToList();

            ddlsamplemakername.DataSource = query2;
            ddlsamplemakername.DisplayMember = "username";
            ddlsamplemakername.ValueMember = "username";

            ddlsmplemakername.DataSource = query2;
            ddlsmplemakername.DisplayMember = "username";
            ddlsmplemakername.ValueMember = "username";

        }

        private void COUNT(DataTable cnt)
        {
            //int _BALQTY = 0;
            //BAL_samplereq balreq = new BAL_samplereq();
            //DataTable dt2 = new DataTable();
            //dt2 = cnt;
            ////dt = balreq.searchsamplebyplandate("searchsamplebyplandate", dptfrom.Text.Trim(), dptto.Text.Trim().ToString());
            //lbltotalsmple.Text = dt2.Rows.Count.ToString();

            //DataTable dtpending = new DataTable();
            //DataTable dtpattern = new DataTable();
            //DataTable dtcuttinga = new DataTable();
            //DataTable dtcuttingb = new DataTable();
            //DataTable dtsmplemaker = new DataTable();
            //DataTable dtfinishing = new DataTable();
            //DataTable dtwashing = new DataTable();
            //DataTable dtaudit = new DataTable();
            //DataTable dthandover = new DataTable();
            //DataTable dtline = new DataTable();
            //DataTable dtcutting111 = new DataTable();


            //DataView dtpE111 = new DataView();
            //dtpE111 = dt2.DefaultView;
            //dtpE111.RowFilter = "status='" + "CUTTING" + "'";
            //dtcutting111 = dtpE111.ToTable();
            //lblcutting.Text = "CUTTING : " + dtcutting111.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtcutting111.Rows.Count;

            //DataView dtpE = new DataView();
            //dtpE = dt2.DefaultView;
            //dtpE.RowFilter = "status='" + "PENDING" + "'";
            //dtpending = dtpE.ToTable();
            //lblpending.Text = "PENDING : " + dtpending.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtpending.Rows.Count;

            //DataView dtpa = new DataView();
            //dtpa = dt2.DefaultView;
            //dtpa.RowFilter = "status='" + "PATTERN" + "'";
            //dtpattern = dtpa.ToTable();
            //LBLPATTERN.Text = "PATTERN : " + dtpattern.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtpattern.Rows.Count;

            //DataView dtsmp = new DataView();
            //dtsmp = dt2.DefaultView;
            //dtsmp.RowFilter = "status='" + "SAMPLE MAKER" + "'";
            //dtsmplemaker = dtsmp.ToTable();
            //LBLSAMPLEMAKER.Text = "SAMPLE MAKER : " + dtsmplemaker.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtsmplemaker.Rows.Count;

            //DataView dtsmp1 = new DataView();
            //dtsmp1 = dt2.DefaultView;
            //dtsmp1.RowFilter = "status='" + "LINE" + "'";
            //dtline = dtsmp1.ToTable();
            //lblline.Text = "LINE: " + dtline.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtline.Rows.Count;

            //DataView dtsmp2 = new DataView();
            //dtsmp2 = dt2.DefaultView;
            //dtsmp2.RowFilter = "status='" + "AUDIT" + "'";
            //dtaudit = dtsmp2.ToTable();
            //lblaudit.Text = "AUDIT: " + dtaudit.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtaudit.Rows.Count;

            //DataView dtsmp3 = new DataView();
            //dtsmp3 = dt2.DefaultView;
            //dtsmp3.RowFilter = "status='" + "FINISHING" + "'";
            //dtfinishing = dtsmp3.ToTable();
            //lblfinishing.Text = "FINISHING : " + dtfinishing.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtfinishing.Rows.Count;

            //DataView dtsmp4 = new DataView();
            //dtsmp4 = dt2.DefaultView;
            //dtsmp4.RowFilter = "status='" + "WASHING" + "'";
            //dtwashing = dtsmp4.ToTable();
            //lblwashing.Text = "WASHING : " + dtwashing.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtwashing.Rows.Count;


            //DataView dtsmp44 = new DataView();
            //dtsmp44 = dt2.DefaultView;
            //dtsmp44.RowFilter = "status='" + "CUTTING/A" + "'";
            //dtcuttinga = dtsmp44.ToTable();
            //lblcuttinga.Text = "CUTTING/A: " + dtcuttinga.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtcuttinga.Rows.Count;

            //DataView dtsmp441 = new DataView();
            //dtsmp441 = dt2.DefaultView;
            //dtsmp441.RowFilter = "status='" + "CUTTING/B" + "'";
            //dtcuttingb = dtsmp44.ToTable();
            //lblcuttingb.Text = "CUTTING/B:" + dtcuttingb.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtcuttingb.Rows.Count;

            //DataView dtsmp4411 = new DataView();
            //dtsmp4411 = dt2.DefaultView;
            //dtsmp441.RowFilter = "status='" + "LINE" + "'";
            //dtline = dtsmp441.ToTable();
            //lblline.Text = "LINE:" + dtline.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtline.Rows.Count;

            //DataView dtsmp44111 = new DataView();
            //dtsmp44111 = dt2.DefaultView;
            //dtsmp4411.RowFilter = "status='" + "FINISHING" + "'";
            //dtfinishing = dtsmp4411.ToTable();
            //lblfinishing.Text = "FINISHING :" + dtfinishing.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtfinishing.Rows.Count;


            //DataView dtsmp441111 = new DataView();
            //dtsmp441111 = dt2.DefaultView;
            //dtsmp44111.RowFilter = "status='" + "WASHING" + "'";
            //dtwashing = dtsmp44111.ToTable();
            //lblwashing.Text = "WASHING:" + dtwashing.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtwashing.Rows.Count;


            //DataView dtsmp4411111 = new DataView();
            //dtsmp4411111 = dt2.DefaultView;
            //dtsmp441111.RowFilter = "status='" + "AUDIT" + "'";
            //dtaudit = dtsmp441111.ToTable();
            //lblaudit.Text = "AUDIT:" + dtaudit.Rows.Count.ToString();
            //_BALQTY = _BALQTY + dtaudit.Rows.Count;

            //lbltotalsmple.Text = dt2.Rows.Count.ToString();
            //lblbalqty.Text = Convert.ToString(_BALQTY.ToString());


        }

        private void Control_disable()
        {
            DDLMERCH.Enabled = false;
            dptto.Enabled = false;
            dptfrom.Enabled = false;
            //txtetno.Enabled = false;
            //txtsampleid.Enabled = false;
            txtetfno.Enabled = false;
            TXTETNO.Enabled = false;
            //ddlsamplestuats.Enabled = false;
            //ddlsampletype.Enabled = false;
            //ddlbrandname.Enabled = false;
            txtsearchpono.Enabled = false;
            ddlsamplemakername.Enabled = false;
            dateTimePicker2.Enabled = false;
            dateTimePicker1.Enabled = false;

            dateTimePicker31.Enabled = false;
            dateTimePicker41.Enabled = false;
            ddlmasterfcyname.Enabled = false;
            ddlplanningmerch.Enabled = false;
            //ddmasterseason.Enabled = false;
            //comboBox61.Enabled = false;
            comboBox21.Enabled = false;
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
                rpt.SetDataSource(dt);
                if (paperorientation == "P") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait; }
                else if (paperorientation == "L") { rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape; }

                //RPTPOPRINT.ReportSource = rpt;
                //RPTPOPRINT.DisplayGroupTree = false;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        private void bind_color()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("bind_color_samplechart");
            if (dt.Rows.Count > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i][0].ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                TXTETNO.AutoCompleteCustomSource = loc1;
            }
            else { TXTETNO.AutoCompleteCustomSource.Clear(); }
        }

        private void bind_etfno()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("bind_etfno_samplechart");
            if (dt.Rows.Count > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i][0].ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtetfno.AutoCompleteCustomSource = loc1;
            }
            else { txtetfno.AutoCompleteCustomSource.Clear(); }
        }

        private void bind_samplestatus()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("getsamplestatus");
            if (dt.Rows.Count > 0)
            {
                for (int k1 = 0; k1 < dt.Rows.Count; k1++)
                {
                    chkstatus.Items.Add(dt.Rows[k1]["STATUS"].ToString());
                }


            }


        }
        private void bind_sampletype()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("bind_smpletype_samplechart");
            if (dt.Rows.Count > 0)
            {
                //ddlsampletype.DataSource = dt;
                //ddlsampletype.DisplayMember = "sampletype";
                //ddlsampletype.ValueMember = "sampletype";
                for (int k1 = 0; k1 < dt.Rows.Count; k1++)
                {
                    chkstatuslist.Items.Add(dt.Rows[k1]["sampletype"].ToString());
                }
                for (int k1 = 0; k1 < dt.Rows.Count; k1++)
                {
                    checkedListBox11.Items.Add(dt.Rows[k1]["sampletype"].ToString());
                }


            }

        }

        private void bind_season()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("bind_season_samplechart");
            if (dt.Rows.Count > 0)
            {

                comboBox21.DataSource = dt;
                comboBox21.DisplayMember = "searson";
                comboBox21.ValueMember = "searson";


                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chkcreateseason.Items.Add(dt.Rows[k][0].ToString().ToUpper());

                }



                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chksearsonmaster.Items.Add(dt.Rows[k][0].ToString().ToUpper());

                }



            }
        }
        private void bind_brandname()
        {
            DataTable dt = new DataTable();
            DataTable dt3 = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("bind_buyername_samplechart");
            if (dt.Rows.Count > 0)
            {
                dt3 = bal.IU_bomlist("distinctbindbuyername", 0);
                if (dt3.Rows.Count > 0)
                {

                    for (int k11 = 0; k11 < dt3.Rows.Count; k11++)
                    {
                        chkcreateplanningbuyername.Items.Add(dt3.Rows[k11][0].ToString());
                    }

                    for (int k11 = 0; k11 < dt3.Rows.Count; k11++)
                    {
                        chkbuyernamelistmaster.Items.Add(dt3.Rows[k11][0].ToString());
                    }


                }

            }
        }
        public void grid_color()
        {

            gvsmlereport.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvsmlereport.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvsmlereport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvsmlereport.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvsmlereport.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvsmlereport.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvsmlereport.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvsmlereport.GridColor = Color.Black;
            this.gvsmlereport.BorderStyle = BorderStyle.FixedSingle;
            this.gvsmlereport.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvsmlereport.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvsmlereport.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

            gvsmplereportsummar.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvsmplereportsummar.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvsmplereportsummar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvsmplereportsummar.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvsmplereportsummar.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvsmplereportsummar.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvsmplereportsummar.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvsmplereportsummar.GridColor = Color.Black;
            this.gvsmplereportsummar.BorderStyle = BorderStyle.FixedSingle;
            this.gvsmplereportsummar.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvsmplereportsummar.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvsmplereportsummar.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            //gvsmplereportsummar
        }
        public void grid_color1()
        {

            gvcreatebomsampleplanning.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvcreatebomsampleplanning.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvcreatebomsampleplanning.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvcreatebomsampleplanning.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvcreatebomsampleplanning.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvcreatebomsampleplanning.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvcreatebomsampleplanning.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvcreatebomsampleplanning.GridColor = Color.Black;
            this.gvcreatebomsampleplanning.BorderStyle = BorderStyle.FixedSingle;
            this.gvcreatebomsampleplanning.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvcreatebomsampleplanning.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvcreatebomsampleplanning.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }
        public void grid_color1_eurolist()
        {

            //gvplannedsample.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            //gvplannedsample.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            //gvplannedsample.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            //gvplannedsample.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            //gvplannedsample.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            //gvplannedsample.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            //gvplannedsample.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            //this.gvplannedsample.GridColor = Color.Black;
            //this.gvplannedsample.BorderStyle = BorderStyle.FixedSingle;
            //this.gvplannedsample.CellBorderStyle =
            //    DataGridViewCellBorderStyle.Single;
            //this.gvplannedsample.RowHeadersBorderStyle =
            //    DataGridViewHeaderBorderStyle.Single;
            //this.gvplannedsample.ColumnHeadersBorderStyle =
            //    DataGridViewHeaderBorderStyle.Single;

        }
        public void grid_color_smplemaker()
        {

            gvsamplemaker.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvsamplemaker.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvsamplemaker.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvsamplemaker.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvsamplemaker.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvsamplemaker.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvsamplemaker.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvsamplemaker.GridColor = Color.Black;
            this.gvsamplemaker.BorderStyle = BorderStyle.FixedSingle;
            this.gvsamplemaker.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvsamplemaker.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvsamplemaker.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }
        private void bind_sampledetails()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking BAL = new BAL_booking();
            dt = BAL.IU_bomlist1("SAMPLEREPORTselectall");
            process = dt;
            if (dt != null && dt.Rows.Count > 0)
            {
                gvsmlereport.DataSource = dt;
                gvsmlereport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                gvsmlereport.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                gvsmlereport.AllowUserToOrderColumns = true;
                //gvplannedsample.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dtmain = dt;
                grid_color();

            }
        }

        private void gvsamplechart_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }
        private void txtcolor_TextChanged(object sender, EventArgs e)
        {

        }
        public void bind_summarylist()
        {
            //sp : summarysamplechart
            //gvsmplereportsummar
            BAL_booking bal = new BAL_booking();
            DataTable dtM = new DataTable();
            dtM = null;
            dtM = bal.IU_bomlist1("summarysamplechart");

            if (chkdate.Checked == true)
            {
                dtM = bal.IU_bomlist3("summarysamplechart_generateddate", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"));

                if (dtM.Rows.Count > 0)
                {
                    if (checkBox3.Checked == true)
                    {
                        //summarysamplechart_generateddate_FACTORYNAME
                        dtM = bal.IU_bomlist10("summarysamplechart_generateddate_FACTORYNAME", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"), ddlfactoryname.Text.Trim().ToUpper());

                    }
                    if (CHKMER.Checked == true)
                    {
                        dtM = bal.IU_bomlist10("merchwisesummary_generateddate", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"), DDLMERCH.Text.Trim().ToUpper());

                        if (ddlfactoryname.Text != "")
                        {
                            dtM = bal.IU_bomlist11("merchwisesummary_generateddate1", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"), DDLMERCH.Text.Trim().ToUpper(), ddlfactoryname.Text.Trim());
                        }

                    }


                    gvsmplereportsummar.DataSource = dtM;
                }
            }
            if (chktargetdate.Checked == true)
            {
                dtM = bal.IU_bomlist3("summarysamplechart_targetdate", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"));
                if (dtM.Rows.Count > 0)
                {

                    if (CHKMER.Checked == true)
                    {
                        dtM = bal.IU_bomlist10("merchwisesummary_targetdate", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"), DDLMERCH.Text.Trim().ToUpper());
                    }
                    if (checkBox3.Checked == true)
                    {
                        //summarysamplechart_targetdate_FACTORYNAME
                        dtM = bal.IU_bomlist10("summarysamplechart_targetdate_FACTORYNAME", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"), ddlfactoryname.Text.Trim().ToUpper());

                    }
                    gvsmplereportsummar.DataSource = dtM;
                }
            }
            if (chkgmtdate.Checked == true)
            {
                dtM = bal.IU_bomlist3("merchwisesummary_targetdate", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"));
                if (dtM.Rows.Count > 0)
                {
                    if (checkBox3.Checked == true)
                    {
                        //summarysamplechart_gmt_FACTORYNAME
                        dtM = bal.IU_bomlist10("summarysamplechart_gmt_FACTORYNAME", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"), ddlfactoryname.Text.Trim().ToUpper());

                    }
                    if (CHKMER.Checked == true)
                    {
                        dtM = bal.IU_bomlist10("merchwisesummary_exfactorydate", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"), DDLMERCH.Text.Trim().ToUpper());

                    }

                    gvsmplereportsummar.DataSource = dtM;
                }
            }

            if (dtM.Rows.Count > 0)
            {
                gvsmplereportsummar.DataSource = dtM;
                gvsmplereportsummar.Columns[0].Width = 70;
                gvsmplereportsummar.Columns[1].Width = 70;
                gvsmplereportsummar.Columns[2].Width = 70;
                gvsmplereportsummar.Columns[3].Width = 70;
                gvsmplereportsummar.Columns[4].Width = 70;

                gvsmplereportsummar.Columns[5].Width = 70;
                gvsmplereportsummar.Columns[6].Width = 70;
                gvsmplereportsummar.Columns[7].Width = 70;
                gvsmplereportsummar.Columns[8].Width = 70;
                gvsmplereportsummar.Columns[9].Width = 70;

                gvsmplereportsummar.Columns[10].Width = 70;

                gvsmplereportsummar.Columns[11].Width = 70;
                gvsmplereportsummar.Columns[12].Width = 70;
                gvsmplereportsummar.Columns[13].Width = 70;
                //gvsmplereportsummar.Columns[14].Width = 70;
                //gvsmplereportsummar.Columns[15].Width = 70;

            }
        }
        public void datagridcolor(DataGridView gv)
        {
            gv.EnableHeadersVisualStyles = false;

            gv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            gv.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gv.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gv.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;
            gv.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;

            gv.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gv.RowsDefaultCellStyle.SelectionForeColor = Color.Black;


            gv.GridColor = Color.Black;
            gv.BorderStyle = BorderStyle.FixedSingle;
            gv.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            gv.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            gv.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            BAL_booking BAL = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable CNT = new DataTable();


            gvsmlereport.DataSource = null;
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;

            dt = null;
            dt = BAL.IU_bomlist1("MASTERfinalplanlist");
            if (dt != null && dt.Rows.Count > 0)
            {
                if (chkdate.Checked == true)
                {
                    dt = bal.IU_bomlist3("MASTERfinalplanlistbygenerateddate", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"));

                    if (chkhandoverwithout.Checked == true)
                    {
                        dt = bal.SUMMARYREPORT("sample_handover_report", Convert.ToDateTime(dptfrom.Text).ToString("MM/dd/yyyy"), Convert.ToDateTime(dptto.Text).ToString("MM/dd/yyyy"));

                    }
                }
                if (chkgmtdate.Checked == true)
                {
                    dt = bal.IU_bomlist3("MASTERfinalplanlistbygmtdate", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"));


                    if (chkhandoverwithout.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "STATUS= '" + "HANDOVER" + "'";
                        dt = dv11.ToTable();
                    }

                }
                if (chkplandate1.Checked == true)
                {
                    dt = bal.IU_bomlist3("MASTERfinalplanlist1", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"));


                    if (chkhandoverwithout.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "STATUS= '" + "HANDOVER" + "'";
                        dt = dv11.ToTable();
                    }

                }
                if (chktargetdate.Checked == true)
                {
                    dt = bal.IU_bomlist3("MASTERfinalplanlistbytargetdate", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"));


                    if (chkhandoverwithout.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "STATUS= '" + "HANDOVER" + "'";
                        dt = dv11.ToTable();
                    }

                }

                if (chketfno.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "etfno= '" + txtetfno.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (chkcolor.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "ETNO= '" + TXTETNO.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                //if (chkbrandname.Checked == true)
                //{
                //    DataView dv11 = new DataView();
                //    dv11 = dt.DefaultView;
                //    dv11.RowFilter = "buyername= '" + ddlbrandname.Text + "'";
                //    dt = dv11.ToTable();
                //}
                if (checkBox2.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "PONO= '" + txtsearchpono.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (checkBox3.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "factoryname= '" + ddlfactoryname.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (CHKMER.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "USERNAME= '" + DDLMERCH.Text.ToString() + "'";
                    dt = dv11.ToTable();
                }
                //if (chkseason.Checked == true)
                //{
                //    DataView dv11 = new DataView();
                //    dv11 = dt.DefaultView;
                //    dv11.RowFilter = "Season= '" + ddmasterseason.Text.Trim() + "'";
                //    dt = dv11.ToTable();
                //}

                process = dt;

                DataTable newdt = new DataTable();
                DataTable newdt3 = new DataTable();
                DataTable newdt31 = new DataTable();
                DataTable newdt311 = new DataTable();
                List<string> lstype = new List<string>();
                List<string> lsstatus = new List<string>();
                List<string> listbuyername = new List<string>();
                List<string> lssearson = new List<string>();

                foreach (var item in chkstatuslist.CheckedItems)
                {
                    lstype.Add(item.ToString());
                    //str = str + "," + item.ToString();
                }
                foreach (var item1 in chkmerchlist.CheckedItems)
                {
                    if (item1.ToString()== "AWTC ( AWAITING TO CUT)")
                    {

                        lsstatus.Add("Cutting/A");
                    }
                    else if(item1.ToString() == "CDAA ( CUTTING DONE AWAITING ALLOCATION)")
                    {
                      
                        lsstatus.Add("Cutting/B");

                    }
                    else
                    {
                        lsstatus.Add(item1.ToString());
                    }
                    
                    //str = str + "," + item.ToString();
                }

                if (lstype.Count() > 0)
                {
                    for (int x = 0; x < lstype.Count(); x++)
                    {
                        DataView dv11 = new DataView();
                        dv11 = process.DefaultView;
                        dv11.RowFilter = "sampletype= '" + lstype[x].ToString().ToUpper() + "'";
                        dt = dv11.ToTable();
                        newdt.Merge(dt);
                    }
                    dt = newdt;

                }
                if (lsstatus.Count() > 0)
                {
                    if (newdt.Rows.Count == 0)
                    { newdt = process; }
                    for (int x = 0; x < lsstatus.Count(); x++)
                    {
                        DataView dv111 = new DataView();
                        dv111 = newdt.DefaultView;
                        dv111.RowFilter = "status= '" + lsstatus[x].ToString().ToUpper() + "'";
                        dt = dv111.ToTable();
                        newdt3.Merge(dt);
                    }
                    dt = newdt3;
                }


                foreach (var item in chkbuyernamelistmaster.CheckedItems)
                {
                    listbuyername.Add(item.ToString());
                    //str = str + "," + item.ToString();
                }
                if (listbuyername.Count() > 0)
                {
                    for (int x = 0; x < listbuyername.Count(); x++)
                    {
                        DataView dv11 = new DataView();
                        dv11 = process.DefaultView;
                        dv11.RowFilter = "buyername= '" + listbuyername[x].ToString() + "'";
                        dt = dv11.ToTable();
                        newdt31.Merge(dt);
                    }
                    dt = newdt31;

                }


                foreach (var item1 in chksearsonmaster.CheckedItems)
                {

                    lssearson.Add(item1.ToString());
                    //str = str + "," + item.ToString();
                }

                if (lssearson.Count() > 0)
                {
                    for (int x = 0; x < lssearson.Count(); x++)
                    {
                        DataView dv11 = new DataView();
                        dv11 = process.DefaultView;
                        dv11.RowFilter = "season= '" + lssearson[x].ToString() + "'";
                        dt = dv11.ToTable();
                        newdt311.Merge(dt);
                    }
                    dt = newdt311;

                }



                dtmain = dt;
                DataTable dt2 = new DataTable();
                dt2 = process;

                System.Data.DataTable dtreport = new System.Data.DataTable();
                dtreport = dtmain;

                //gvcreatebomsampleplanning.DataSource = dtreport;
                gvsmlereport.DataSource = dtreport;


                foreach (DataGridViewRow row in gvsmlereport.Rows)
                {

                    if(row.Cells["status"].Value.ToString().ToUpper()=="CUTTING/A" || row.Cells["status"].Value.ToString().ToLower() == "cutting/a")
                        {
                        row.Cells["status"].Value = "AWTC ( AWAITING TO CUT).";
                        }
                    else if(row.Cells["status"].Value.ToString().ToUpper() == "CUTTING/B" || row.Cells["status"].Value.ToString().ToLower() == "cutting/b")
                        {
                        row.Cells["status"].Value = "CDAA ( CUTTING DONE AWAITING ALLOCATION).";
                    }
                    else
                    {
                        row.Cells["status"].Value = row.Cells["status"].Value;
                    }
                }
                //gvsmlereport.Columns["istrimsclear"].Visible = false;

                bind_summarylist();
                datagridcolor(gvsmlereport);

            }
            gvsmlereport.Columns["isfabricclear"].Visible = false;
            gvsmlereport.Columns["istrimsclear"].Visible = false;
            this.Text = "SAMPLE CHART DETAILS";
            this.Enabled = true;

        }
        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dptfrom.Enabled = true; dptto.Enabled = true; dptfrom.Focus();
            }

            else if (chkdate.Checked == false)
            {
                dptfrom.Enabled = false; dptto.Enabled = false;
            }
        }

        private void chksampleid_CheckedChanged(object sender, EventArgs e)
        {
            //if (chksampleid.Checked == true)
            //{
            //    txtsampleid.Enabled = true; txtsampleid.Focus();
            //}

            //else if (chksampleid.Checked == false)
            //{
            //    txtsampleid.Enabled = false; txtsampleid.Text = "";
            //}
        }

        private void chketfno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketfno.Checked == true)
            {
                txtetfno.Enabled = true; txtetfno.Focus();
            }

            else if (chketfno.Checked == false)
            {
                txtetfno.Enabled = false; txtetfno.Text = "";
            }
        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcolor.Checked == true)
            {
                TXTETNO.Enabled = true; TXTETNO.Focus();
            }

            else if (chkcolor.Checked == false)
            {
                TXTETNO.Enabled = false; TXTETNO.Text = "";
            }
        }

        private void chkbrandname_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkbrandname.Checked == true)
            //{

            //    ddlbrandname.Enabled = true; ddlbrandname.Focus();
            //}

            //else if (chkbrandname.Checked == false)
            //{
            //    ddlbrandname.Enabled = false;
            //}
        }

        private void chksampletype_CheckedChanged(object sender, EventArgs e)
        {
            //if (chksampletype.Checked == true)
            //{

            //    ddlsampletype.Enabled = true; ddlsampletype.Focus();
            //}

            //else if (chksampletype.Checked == false)
            //{
            //    ddlsampletype.Enabled = false;
            //}
        }

        private void chketno_CheckedChanged(object sender, EventArgs e)
        {
            //if (chketno.Checked == true)
            //{

            //    txtetno.Enabled = true; txtetno.Focus();
            //}

            //else if (chketno.Checked == false)
            //{
            //    txtetno.Enabled = false; txtetno.Text = "";
            //}
        }

        private void txtsampleid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void txtetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void txtcolor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void txtetno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void ddlsampletype_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void ddlbrandname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            //chkbrandname.Checked = false;
            chkcolor.Checked = false;
            chkdate.Checked = false;
            chketfno.Checked = false;
            //chketno.Checked = false;
            //chksampleid.Checked = false;
            //chksampletype.Checked = false;
            btnsearch.PerformClick();
        }

        private void ddlsamplestuats_SelectedIndexChanged(object sender, EventArgs e)
        {
            ////sampledetailsbystatus
            //DataTable dt = new DataTable();
            //dt = null;
            //BAL_booking bal = new BAL_booking();
            //if (checkBox1.Checked == true)
            //{
            //    dt = bal.IU_fabricdetails("sampledetailsbystatus", ddlsamplestuats.Text.Trim());
            //    if (dt != null && dt.Rows.Count > 0)
            //    {
            //        gvsmlereport.DataSource = dt;
            //        gvsmlereport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            //        gvsmlereport.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            //        gvsmlereport.AllowUserToOrderColumns = true;
            //        //dataGridView1.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            //        dtmain = dt;
            //        grid_color();

            //    }
            //    else
            //    {
            //        btnsearch.PerformClick();
            //    }
            //}
        }

        private void ddlsampletype_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            //if (checkBox1.Checked == true)
            //{
            //    ddlsamplestuats.Enabled = true;
            //}
            //else if (checkBox1.Checked == false)
            //{
            //    ddlsamplestuats.Enabled = false;
            //    btnsearch.PerformClick();
            //}

        }

        private void ddlsamplestuats_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {

                txtsearchpono.Enabled = true; txtsearchpono.Focus();
            }

            else if (checkBox2.Checked == false)
            {
                txtsearchpono.Enabled = false; txtsearchpono.Text = "";
            }
        }

        private void txtsearchpono_KeyDown(object sender, KeyEventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            //dt = bal.IU_bomlist1("SAMPLEREPORTselectall");

            if (e.KeyCode == Keys.Enter)
            {
                if (process.Rows.Count != null && process.Rows.Count == 0)
                { dt = bal.IU_bomlist1("SAMPLEREPORTselectallwithouthandover"); process = dt; }
                if (txtsearchpono.Text != "")
                {
                    DataView dv11 = new DataView();
                    dv11 = process.DefaultView;
                    dv11.RowFilter = "pono= '" + txtsearchpono.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                    gvsmlereport.DataSource = dt;
                    gvcreatebomsampleplanning.DataSource = dt;
                }
            }
        }

        private void ddlbrandname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            updatepono();
        }

        private void gvsamplechart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            ////orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
            //int pono = int.Parse(gvsmlereport.Rows[e.RowIndex].Cells["pono"].Value.ToString());
            ////string sql = "DELETE FROM Table1 WHERE RowID = @RowID";

            //string fcyname = "";
            //var getexfcyname = (from x in context.generatepos
            //                    where x.pono == pono.ToString()
            //                    select x).ToList();
            //if (getexfcyname.Count() > 0)
            //{
            //    fcyname = getexfcyname[0].garmentdeleverdate;

            //    object val1 = gvsmlereport.Rows[e.RowIndex].Cells["pono"].Value;

            //    //_receivedqty = Convert.ToDecimal(dr.Cells[1].Value.ToString());
            //    gvsmlereport.Rows[e.RowIndex].Cells["EXFACTORYDATE"].Value = fcyname.ToString();


            //}


            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            //foreach (DataGridViewRow dr in gvsamplechart.Rows)
            //{

            //    object val1 = gvsamplechart.Rows[e.RowIndex].Cells["pono"].Value;

            //    var getpo = (from x in context.generatepos
            //                 where x.pono == val1.ToString()
            //                 select x).ToList();
            //    if (getpo.Count() > 0)
            //    {
            //        //_receivedqty = Convert.ToDecimal(dr.Cells[1].Value.ToString());
            //        string exfactory = getpo[0].garmentdeleverdate;
            //        gvsamplechart.Rows[e.RowIndex].Cells["EXFACTORYDATE"].Value = exfactory.ToString();

            //    }
            //}

        }

        private void gvsamplechart_KeyDown(object sender, KeyEventArgs e)
        {
            //try
            //{
            //    if (e.Modifiers == System.Windows.Forms.Keys.Control)
            //    {
            //        switch (e.KeyCode)
            //        {
            //            case System.Windows.Forms.Keys.S:
            //                updatepono();
            //                break;
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
        }
        public void updatepono()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (gvsmlereport.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvsmlereport.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvsmlereport.SelectedRows[k].Index;

                    //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                    int rowID = int.Parse(gvsmlereport.Rows[selectedIndex].Cells["sampleid"].Value.ToString());
                    int pono = int.Parse(gvsmlereport.Rows[selectedIndex].Cells["pono"].Value.ToString());
                    //string sql = "DELETE FROM Table1 WHERE RowID = @RowID";
                    string fcyname = "";
                    var getexfcyname = (from x in context.generatepos
                                        where x.pono == pono.ToString()
                                        select x).ToList();
                    if (getexfcyname.Count() > 0)
                    {
                        fcyname = getexfcyname[0].garmentdeleverdate;
                    }
                    var update = (from x in context.sampleplanrequests
                                  where x.sampleid == rowID
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.sampleplanrequest sm in update)
                        {
                            sm.exfactorydate = fcyname.Trim().ToString();
                            sm.pono = Convert.ToInt32(pono);
                            context.SubmitChanges();
                        }
                    }
                }
                MessageBox.Show("selected row deleted from bom list");

            }
        }

        private void gvsamplechart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            //print 

            this.Text = this.Text + "     [Searching Please Wait...]    ";
            this.Enabled = false;
            System.Data.DataTable dtreport = new System.Data.DataTable();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            this.Text = "SAMPLE REPORT";
            this.Enabled = true;

            //dtmain = bal.IU_fabricdetails("ITEMREFEWISETOTALQTY_print", _lpono.ToString());
            //dtreport = dtmain;
            //if (dtreport.Rows.Count > 0)
            //{
            //    rptViewer r = new rptViewer();
            //    r.View_Report("itemrefereneandsizelandmarktotalqty", "", dtreport, "P");
            //    r.Show();
            //}

        }

        private void RPTSAMPLEVIEWER_Load(object sender, EventArgs e)
        {

        }
        private void ToCsV1(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(GVSAMPLEMAKERDATEWISEREPORT.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < GVSAMPLEMAKERDATEWISEREPORT.Rows.Count - 1; i++)
            {
                string stLine = "";
                for (int j = 0; j < data.Rows[i].Cells.Count; j++)
                    stLine = stLine.ToString() + Convert.ToString(data.Rows[i].Cells[j].Value) + "\t";
                stOutput += stLine + "\r\n";
            }
            Encoding utf16 = Encoding.GetEncoding(1254);
            byte[] output = utf16.GetBytes(stOutput);
            FileStream fs = new FileStream(file, FileMode.Create);
            BinaryWriter bw = new BinaryWriter(fs);
            bw.Write(output, 0, output.Length);
            bw.Flush();
            bw.Close();
            fs.Close();
        }
        private void ToCsV11(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(GVSAMPLEMAKERDATEWISEREPORT.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < GVSAMPLEMAKERDATEWISEREPORT.Rows.Count; i++)
            {
                string stLine = "";
                for (int j = 0; j < data.Rows[i].Cells.Count; j++)
                    stLine = stLine.ToString() + Convert.ToString(data.Rows[i].Cells[j].Value) + "\t";
                stOutput += stLine + "\r\n";
            }
            Encoding utf16 = Encoding.GetEncoding(1254);
            byte[] output = utf16.GetBytes(stOutput);
            FileStream fs = new FileStream(file, FileMode.Create);
            BinaryWriter bw = new BinaryWriter(fs);
            bw.Write(output, 0, output.Length);
            bw.Flush();
            bw.Close();
            fs.Close();
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvsmlereport.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvsmlereport.Rows.Count; i++)
            {
                string stLine = "";
                for (int j = 0; j < data.Rows[i].Cells.Count; j++)
                    stLine = stLine.ToString() + Convert.ToString(data.Rows[i].Cells[j].Value) + "\t";
                stOutput += stLine + "\r\n";
            }
            Encoding utf16 = Encoding.GetEncoding(1254);
            byte[] output = utf16.GetBytes(stOutput);
            FileStream fs = new FileStream(file, FileMode.Create);
            BinaryWriter bw = new BinaryWriter(fs);
            bw.Write(output, 0, output.Length);
            bw.Flush();
            bw.Close();
            fs.Close();
        }

        private void ToCsVplanning(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvcreatebomsampleplanning.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvcreatebomsampleplanning.Rows.Count; i++)
            {
                string stLine = "";
                for (int j = 0; j < data.Rows[i].Cells.Count; j++)
                    stLine = stLine.ToString() + Convert.ToString(data.Rows[i].Cells[j].Value) + "\t";
                stOutput += stLine + "\r\n";
            }
            Encoding utf16 = Encoding.GetEncoding(1254);
            byte[] output = utf16.GetBytes(stOutput);
            FileStream fs = new FileStream(file, FileMode.Create);
            BinaryWriter bw = new BinaryWriter(fs);
            bw.Write(output, 0, output.Length);
            bw.Flush();
            bw.Close();
            fs.Close();
        }


        private void btnexporttoexcell_Click(object sender, EventArgs e)
        {
            //getdateonoutlookexpress();
            //getexcell();
            BAL_booking bal = new BAL_booking();
            BAL_booking BAL = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable CNT = new DataTable();

            dt = bal.IU_bomlist3("MASTERfinalplanlistbygenerateddate", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"));

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                
                ToCsV(gvsmlereport, sfd.FileName);

                MessageBox.Show("Data Exported");
            }

        }


        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnsearchsmplemaker_Click(object sender, EventArgs e)
        {
            string _from = (Convert.ToDateTime(dateTimePicker2.Text).ToString("MM/dd/yyyy"));
            string _to = Convert.ToDateTime(dateTimePicker1.Text).ToString("MM/dd/yyyy");

            if (chksmplemakername.Checked == false)
            {
                gvsamplemaker.DataSource = null;
                BAL_Add_SampleLegthlibrary bla = new BAL_Add_SampleLegthlibrary();
                DataTable dt = new DataTable();

                dt = bla.searchinchargedata2("samplemaker_report_m2", _from, _to);

                DataTable dt2 = new DataTable();

                dt2 = bla.searchinchargedata2("samplemaker_report_m2", _from, _to);

                if (dt.Rows.Count > 0)
                {
                    gvsamplemaker.DataSource = dt;
                    gvsamplemaker1.DataSource = dt2;
                }
            }
            else
            {
                briefsamplemakerreport();
                gvsamplemaker.DataSource = null;
                BAL_Add_SampleLegthlibrary bla = new BAL_Add_SampleLegthlibrary();
                DataTable dt = new DataTable();
                dt = bla.searchinchargedata("samplemaker_report_m", _from, _to, ddlsamplemakername.Text);
                if (dt.Rows.Count > 0)
                {
                    gvsamplemaker.DataSource = dt;

                }
            }
            grid_color_smplemaker();
        }

        private void chksmplemakername_CheckedChanged(object sender, EventArgs e)
        {
            if (chksmplemakername.Checked == true)
            {
                ddlsamplemakername.Enabled = true; ddlsamplemakername.Focus();
            }
            else if (chksmplemakername.Checked == false)
            {
                ddlsamplemakername.Enabled = false;
            }
        }

        private void checkBox10_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox10.Checked == true)
            {
                dateTimePicker1.Enabled = true; dateTimePicker2.Enabled = true;
            }
            else if (checkBox10.Checked == false)
            {
                dateTimePicker2.Enabled = false; dateTimePicker1.Enabled = false;
            }
        }

        private void gvsamplemaker_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);


        }

        private void gvsamplechart_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void GVPATTERN_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void GVCUTTING_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void GVSMP_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void GVFINISH_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            bind_daily_samplemaker();
            bind_daily_pattern(); bind_daily_FINISHING(); bind_daily_cutting();
            bind_daily_WASHING(); bind_daily_AUDIT();
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void gvsmlereport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
        }

        private void txtsmpleid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                if (e.KeyCode == Keys.Enter)
                {
                    dt = bal.SAMPLEREPORTselectallwithouthandoverBYID("SAMPLEREPORTselectallwithouthandoverBYID", Convert.ToInt32(txtsmpleid.Text.Trim()));
                    process = dt;
                    if (txtsmpleid.Text != "")
                    {
                        gvsmlereport.DataSource = dt;
                        gvcreatebomsampleplanning.DataSource = dt;
                    }
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {

            //search planning

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            //if (radioButton1.Checked == true)
            //{
            //    dt = bal.IU_bomlist1("SAMPLEREPORTselectallbaseongmtdate");
            //}
            //else if (radioButton2.Checked == true)
            //{
            //    dt = bal.IU_bomlist1("SAMPLEREPORTselectallbaseontargetdate");
            //}

            //if (checkBox5.Checked == true)
            //{
            //    if (radioButton1.Checked == true)
            //    {
            //        dt = bal.IU_bomlist3("SAMPLEREPORTselectallbaseongmtdate", Convert.ToDateTime(dateTimePicker4.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dateTimePicker3.Text).ToString("dd/MMMM/yyyy"));
            //        process1 = dt;
            //        dt1 = bal.IU_bomlist3("SAMPLEREPORTselectallbaseongmtdate1", Convert.ToDateTime(dateTimePicker4.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dateTimePicker3.Text).ToString("dd/MMMM/yyyy"));
            //    }
            //    else if (radioButton2.Checked == true)
            //    {
            //        dt = bal.IU_bomlist3("SAMPLEREPORTselectallbaseontargetdate", Convert.ToDateTime(dateTimePicker4.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dateTimePicker3.Text).ToString("dd/MMMM/yyyy"));
            //        process1 = dt;
            //        dt1 = bal.IU_bomlist3("SAMPLEREPORTselectallbaseontargetdate1", Convert.ToDateTime(dateTimePicker4.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dateTimePicker3.Text).ToString("dd/MMMM/yyyy"));

            //    }

            //}
            //if (dt1.Rows.Count > 0)
            //{
            //    cmbsmpletype.DataSource = dt1;
            //    cmbsmpletype.DisplayMember = "sampletype";
            //    cmbsmpletype.ValueMember = "sampletype";

            //}
            //gvcreatebomsampleplanning.DataSource = dt;
            //grid_color1();

        }

        private void btncreateplanning_Click(object sender, EventArgs e)
        {
            string _productionfcyname = "";
            string _planningdate = "";
            lblcreateplanning.Visible = true;
            if (comboBox1.Text != "")
            {
                string plandate = string.Empty;
                App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
                //Int32 pc = Convert.ToInt32(TXTPPCCP.Text);
                //Int32 lpc = Convert.ToInt32(txtlinecp.Text);

                string _startplandate = string.Empty;
                string _endplandate = string.Empty;

                _startplandate = Convert.ToDateTime(dtpstartplann.Text).ToString("dd/MMM/yyyy");
                //_endplandate = Convert.ToDateTime(dtpendplanning.Text).ToString("dd/MMM/yyyy");

                string _baseone = string.Empty;
                if (radioButton1.Checked == true)
                {
                    _baseone = "AS PER GARMENT DELEVERY";
                }
                else if (radioButton2.Checked == true)
                {
                    _baseone = "AS PER TARGET DATE";
                }

                if (radioButton3.Checked == true)
                {
                    //line

                    Int32 cnt = 0;
                    App_Code.sampleplanningchart s = new sampleplanningchart()
                    {

                        datetime = DateTime.Now,
                        //sampletype = cmbsmpletype.Text.Trim(),
                        productionplanningvalue = Convert.ToInt32(txtlinecp.Text),
                        linevalue = Convert.ToInt32(txtlinecp.Text),
                        planningfrom = _startplandate.ToString(),
                        basedontype = _baseone,
                        planningto = _endplandate.ToString(),
                        productionplanfcyname = comboBox1.Text.Trim(),
                        username = Common.Username1,

                    };
                    CONTEXT.sampleplanningcharts.InsertOnSubmit(s);
                    CONTEXT.SubmitChanges();


                    if (s.ID > 0)
                    {
                        int m = 0;
                        int k = 0;
                        plandate = _startplandate;

                        //    for (int k = 0; k < gvplannedsample.SelectedRows.Count; k++)
                        //{
                        //gvcreatebomsampleplanning
                        for (int j = 0; j < gvcreatebomsampleplanning.SelectedRows.Count; j++)
                        {
                            //string getdate = DateTime.Now.ToString("dd/MMM/yyyy");

                            if (Convert.ToInt32(txtlinecp.Text) > m)
                            {

                                //plandate = DateTime.Now.AddDays(k).ToString("dd/MMM/yyyy");
                                plandate = (plandate);
                                m++;
                                App_Code.sampleplanningitemchart s1 = new sampleplanningitemchart()
                                {
                                    id = s.ID,
                                    handoverdate = null,
                                    plandate = plandate,
                                    status = "UNFREEZ",
                                    productionplanfcyname = comboBox1.Text.Trim(),
                                    sampleid = Convert.ToInt32(gvcreatebomsampleplanning.SelectedRows[j].Cells["sampleid"].Value.ToString()),
                                };
                                CONTEXT.sampleplanningitemcharts.InsertOnSubmit(s1);
                                CONTEXT.SubmitChanges();

                                var update = (from x in CONTEXT.sampleplanrequests
                                              where x.sampleid == Convert.ToInt32(gvcreatebomsampleplanning.SelectedRows[j].Cells["sampleid"].Value.ToString())
                                              select x).ToList();
                                if (update.Count() > 0)
                                {
                                    foreach (App_Code.sampleplanrequest su in update)
                                    {
                                        su.isplanning = "YES";
                                        su.planningdate = s1.plandate;
                                        su.handoverdate = null;
                                        //su.locationtype = "LINE";
                                        su.factoryname = s1.productionplanfcyname;

                                        CONTEXT.SubmitChanges();
                                    }

                                }
                            }
                            else
                            {
                                k += 1;
                                m = 1;

                                plandate = Convert.ToDateTime(plandate).AddDays(1).ToString("dd/MMM/yyyy");
                                App_Code.sampleplanningitemchart s1 = new sampleplanningitemchart()
                                {
                                    id = s.ID,
                                    handoverdate = null,
                                    plandate = plandate,
                                    status = "UNFREEZ",
                                    productionplanfcyname = comboBox1.Text.Trim(),
                                    sampleid = Convert.ToInt32(gvcreatebomsampleplanning.SelectedRows[j].Cells["sampleid"].Value.ToString()),
                                };
                                CONTEXT.sampleplanningitemcharts.InsertOnSubmit(s1);
                                CONTEXT.SubmitChanges();

                                _planningdate = s1.plandate;
                                _productionfcyname = s1.productionplanfcyname;

                            }
                            var update1 = (from x in CONTEXT.sampleplanrequests
                                           where x.sampleid == Convert.ToInt32(gvcreatebomsampleplanning.SelectedRows[j].Cells["sampleid"].Value.ToString())
                                           select x).ToList();
                            if (update1.Count() > 0)
                            {
                                foreach (App_Code.sampleplanrequest su in update1)
                                {
                                    su.isplanning = "YES";
                                    su.planningdate = _planningdate;
                                    su.handoverdate = null;
                                    su.factoryname = _productionfcyname;
                                    CONTEXT.SubmitChanges();
                                }

                            }

                            var updatelast = (from x in CONTEXT.sampleplanningcharts
                                              where x.ID == s.ID
                                              select x).ToList();
                            if (updatelast.Count() > 0)
                            {
                                foreach (App_Code.sampleplanningchart sm in updatelast)
                                {
                                    sm.planningto = plandate;
                                    CONTEXT.SubmitChanges();
                                }
                                //plandate
                            }
                        }
                    }

                    MessageBox.Show("SUCCESSFULLY UPDATED");
                }
                else if (radioButton4.Checked == true)
                {
                    //sample room

                    if (CHKSELECTEDROWPLAN.Checked == false)
                    {
                        Int32 cnt = 0;
                        App_Code.sampleplanningchart s = new sampleplanningchart()
                        {
                            datetime = DateTime.Now,
                            //sampletype = cmbsmpletype.Text.Trim(),
                            planningfrom = _startplandate.ToString(),
                            basedontype = _baseone,
                            planningto = _endplandate.ToString(),
                            productionplanningvalue = Convert.ToInt32(TXTPPCCP.Text),
                            productionplanfcyname = comboBox1.Text.Trim(),
                            username = Common.Username1,
                        };
                        CONTEXT.sampleplanningcharts.InsertOnSubmit(s);
                        CONTEXT.SubmitChanges();

                        plandate = _startplandate;
                        if (s.ID > 0)
                        {
                            int m = 0;
                            int k = 0;

                            foreach (DataGridViewRow drplan in gvcreatebomsampleplanning.Rows)
                            {
                                //for (int j = 0; j < gvcreatebomsampleplanning.SelectedRows.Count; j++)
                                {
                                    //string getdate = DateTime.Now.ToString("dd/MMM/yyyy");
                                    //string plandate = string.Empty;
                                    if (Convert.ToInt32(TXTPPCCP.Text) > m)
                                    {
                                        //plandate = DateTime.Now.AddDays(k).ToString("dd/MMM/yyyy");
                                        m++;
                                        App_Code.sampleplanningitemchart s1 = new sampleplanningitemchart()
                                        {
                                            id = s.ID,
                                            handoverdate = null,
                                            plandate = plandate,
                                            status = "UNFREEZ",
                                            productionplanfcyname = comboBox1.Text.Trim(),
                                            sampleid = Convert.ToInt32(drplan.Cells["sampleid"].Value.ToString()),
                                        };
                                        CONTEXT.sampleplanningitemcharts.InsertOnSubmit(s1);
                                        CONTEXT.SubmitChanges();

                                        var update = (from x in CONTEXT.sampleplanrequests
                                                      where x.sampleid == Convert.ToInt32(drplan.Cells["sampleid"].Value.ToString())
                                                      select x).ToList();
                                        if (update.Count() > 0)
                                        {
                                            foreach (App_Code.sampleplanrequest su in update)
                                            {
                                                su.isplanning = "YES";
                                                //su.locationtype = "SAMPLE ROOM";
                                                su.planningdate = s1.plandate;
                                                su.handoverdate = null;
                                                su.factoryname = s1.productionplanfcyname;
                                                CONTEXT.SubmitChanges();

                                            }

                                        }
                                    }
                                    else
                                    {
                                        k += 1;
                                        m = 1;

                                        plandate = Convert.ToDateTime(plandate).AddDays(1).ToString("dd/MMM/yyyy");
                                        //plandate = DateTime.Now.AddDays(k).ToString("dd/MMM/yyyy");
                                        App_Code.sampleplanningitemchart s1 = new sampleplanningitemchart()
                                        {
                                            id = s.ID,
                                            handoverdate = null,
                                            status = "UNFREEZ",
                                            productionplanfcyname = comboBox1.Text.Trim(),
                                            plandate = plandate,
                                            sampleid = Convert.ToInt32(drplan.Cells["sampleid"].Value.ToString()),
                                        };
                                        CONTEXT.sampleplanningitemcharts.InsertOnSubmit(s1);
                                        CONTEXT.SubmitChanges();

                                        var update = (from x in CONTEXT.sampleplanrequests
                                                      where x.sampleid == Convert.ToInt32(drplan.Cells["sampleid"].Value.ToString())
                                                      select x).ToList();
                                        if (update.Count() > 0)
                                        {
                                            foreach (App_Code.sampleplanrequest su in update)
                                            {
                                                su.isplanning = "YES";
                                                su.planningdate = s1.plandate;
                                                su.handoverdate = null;
                                                su.factoryname = s1.productionplanfcyname;
                                                CONTEXT.SubmitChanges();
                                            }

                                        }
                                    }
                                }

                                var updatelast = (from x in CONTEXT.sampleplanningcharts
                                                  where x.ID == s.ID
                                                  select x).ToList();
                                if (updatelast.Count() > 0)
                                {
                                    foreach (App_Code.sampleplanningchart sm in updatelast)
                                    {
                                        sm.planningto = plandate;
                                        CONTEXT.SubmitChanges();
                                    }
                                    //plandate
                                }
                            }
                            MessageBox.Show("SUCCESSFULLY UPDATED");

                        }

                    }
                    else
                    {


                        if (CHKSELECTEDROWPLAN.Checked == true)
                        {
                            Int32 cnt = 0;
                            App_Code.sampleplanningchart s = new sampleplanningchart()
                            {
                                datetime = DateTime.Now,
                                //sampletype = cmbsmpletype.Text.Trim(),
                                planningfrom = _startplandate.ToString(),
                                basedontype = _baseone,
                                planningto = _endplandate.ToString(),
                                productionplanningvalue = Convert.ToInt32(TXTPPCCP.Text),
                                productionplanfcyname = comboBox1.Text.Trim(),
                                username = Common.Username1,
                            };
                            CONTEXT.sampleplanningcharts.InsertOnSubmit(s);
                            CONTEXT.SubmitChanges();

                            plandate = _startplandate;
                            if (s.ID > 0)
                            {
                                int m = 0;
                                int k = 0;



                                for (int j = 0; j < gvcreatebomsampleplanning.SelectedRows.Count; j++)
                                {
                                    //string getdate = DateTime.Now.ToString("dd/MMM/yyyy");
                                    //string plandate = string.Empty;
                                    if (Convert.ToInt32(TXTPPCCP.Text) > m)
                                    {
                                        //plandate = DateTime.Now.AddDays(k).ToString("dd/MMM/yyyy");
                                        m++;
                                        App_Code.sampleplanningitemchart s1 = new sampleplanningitemchart()
                                        {
                                            id = s.ID,
                                            handoverdate = null,
                                            plandate = plandate,
                                            status = "UNFREEZ",
                                            productionplanfcyname = comboBox1.Text.Trim(),
                                            sampleid = Convert.ToInt32(gvcreatebomsampleplanning.SelectedRows[j].Cells["sampleid"].Value.ToString()),
                                        };
                                        CONTEXT.sampleplanningitemcharts.InsertOnSubmit(s1);
                                        CONTEXT.SubmitChanges();

                                        var update = (from x in CONTEXT.sampleplanrequests
                                                      where x.sampleid == Convert.ToInt32(gvcreatebomsampleplanning.SelectedRows[j].Cells["sampleid"].Value.ToString())
                                                      select x).ToList();
                                        if (update.Count() > 0)
                                        {
                                            foreach (App_Code.sampleplanrequest su in update)
                                            {
                                                su.isplanning = "YES";
                                                //su.locationtype = "SAMPLE ROOM";
                                                su.planningdate = s1.plandate;
                                                su.handoverdate = null;
                                                su.factoryname = s1.productionplanfcyname;
                                                CONTEXT.SubmitChanges();

                                            }

                                        }
                                    }
                                    else
                                    {
                                        k += 1;
                                        m = 1;

                                        plandate = Convert.ToDateTime(plandate).AddDays(1).ToString("dd/MMM/yyyy");
                                        //plandate = DateTime.Now.AddDays(k).ToString("dd/MMM/yyyy");
                                        App_Code.sampleplanningitemchart s1 = new sampleplanningitemchart()
                                        {
                                            id = s.ID,
                                            handoverdate = null,
                                            status = "UNFREEZ",
                                            productionplanfcyname = comboBox1.Text.Trim(),
                                            plandate = plandate,
                                            sampleid = Convert.ToInt32(gvcreatebomsampleplanning.SelectedRows[j].Cells["sampleid"].Value.ToString()),
                                        };
                                        CONTEXT.sampleplanningitemcharts.InsertOnSubmit(s1);
                                        CONTEXT.SubmitChanges();

                                        var update = (from x in CONTEXT.sampleplanrequests
                                                      where x.sampleid == Convert.ToInt32(gvcreatebomsampleplanning.SelectedRows[j].Cells["sampleid"].Value.ToString())
                                                      select x).ToList();
                                        if (update.Count() > 0)
                                        {
                                            foreach (App_Code.sampleplanrequest su in update)
                                            {
                                                su.isplanning = "YES";
                                                su.planningdate = s1.plandate;
                                                su.handoverdate = null;
                                                su.factoryname = s1.productionplanfcyname;
                                                CONTEXT.SubmitChanges();
                                            }

                                        }
                                    }
                                }

                                var updatelast = (from x in CONTEXT.sampleplanningcharts
                                                  where x.ID == s.ID
                                                  select x).ToList();
                                if (updatelast.Count() > 0)
                                {
                                    foreach (App_Code.sampleplanningchart sm in updatelast)
                                    {
                                        sm.planningto = plandate;
                                        CONTEXT.SubmitChanges();
                                    }
                                    //plandate
                                }
                            }
                            MessageBox.Show("SUCCESSFULLY UPDATED");
                        }
                    }
                }

                button9.PerformClick();
                bind_eurolist();

            }
            else
            {
                MessageBox.Show("SELECT FACTORYNAME ");
                comboBox1.Focus();
            }

            lblcreateplanning.Visible = false;

        }

        private void bind_eurolist()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvplannedsample.DataSource = null;
            dt = bal.IU_bomlist1("bindeuroitemlist1");
            if (dt.Rows.Count > 0)
            {
                //gvplannedsample.DataSource = dt;
                gvplannedsample.DataSource = dt;
                //gveurosmpleplan.DataSource = dt;

                //ddlunfreeplanningdate.DataSource=dt.
            }
            GETLASTPLANDATE();
            datagridcolor(gvplannedsample);

        }
        private void bind_sampleplannedchart()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("bindsampleplanchart");
            if (dt.Rows.Count > 0)
            {
                //gvplannedsample.DataSource = dt;
                gvplanninglist.DataSource = dt;

                datagridcolor(gvplanninglist);
                //gveurosmpleplan.DataSource = dt;

                //ddlunfreeplanningdate.DataSource=dt.
            }

        }
        private void CHKMER_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKMER.Checked == true)
            {

                DDLMERCH.Enabled = true; DDLMERCH.Focus();
            }

            else if (CHKMER.Checked == false)
            {
                DDLMERCH.Enabled = false;
            }
        }

        private void tabPage11_Click(object sender, EventArgs e)
        {

        }

        private void cmbsmpletype_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (chksampletypeplanning.Checked == true)
            //{
            //    //process1 = dt;
            //    DataTable s = new DataTable();
            //    DataView dv11 = new DataView();
            //    dv11 = process1.DefaultView;
            //    dv11.RowFilter = "sampletype= '" + cmbsmpletype.Text + "'";
            //    s = dv11.ToTable();
            //    gvcreatebomsampleplanning.DataSource = s;
            //}
        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void chksampletypeplanning_CheckedChanged(object sender, EventArgs e)
        {
            //if (chksampletypeplanning.Checked == true)
            //{
            //    cmbsmpletype.Enabled = true; cmbsmpletype.Focus();
            //}
            //else if (chksampletypeplanning.Checked == false)
            //{
            //    cmbsmpletype.Enabled = false;
            //}
        }

        private void gveurosmpleplan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            //int i = 0;
            //foreach (DataGridViewRow rw2 in gveurosmpleplan.Rows)
            //{
            //    if ((rw2.Cells[0].Value) != null)
            //    {
            //        i++;
            //    }
            //}
            //if (i > 1)
            //{
            //    MessageBox.Show("PLEASE SELECT ANY ONE");
            //    foreach (DataGridViewRow rw1 in gveurosmpleplan.Rows)
            //    {
            //        rw1.Cells[0].Value = null;
            //    }
            //}
            //foreach (DataGridViewRow rw in gveurosmpleplan.Rows)
            //{
            //    if ((rw.Cells[0].Value) != null)
            //    {
            //        _ID = Convert.ToInt32(rw.Cells["ID"].Value.ToString());
            //        BIND_EUROLISTITEM(_ID);
            //    }

            //}

        }

        private void BIND_EUROLISTITEM(int _ID)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist("bindeuroitemlist", _ID);
            if (dt.Rows.Count > 0)
            {
                gvplannedsample.DataSource = dt;
                gvplannedsample.Columns["ITEMID"].Visible = false;
            }
            grid_color1_eurolist();
        }

        private void gveurosmpleplan_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            //if (gveurosmpleplan.IsCurrentCellDirty)
            //{
            //    gveurosmpleplan.CommitEdit(DataGridViewDataErrorContexts.Commit);
            //}
        }

        private void gvcreatebomsampleplanning_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
        }

        private void gvplannedsample_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
        }

        private void gveurosmpleplan_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
        }

        private void gvplannedsample_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            //GIVEN TO FINAL HANDOVER TO BUYER - YELLOW

            DataGridViewRow tblrow = gvplannedsample.Rows[e.RowIndex];


            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "HANDOVER")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvplannedsample.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvplannedsample.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvplannedsample.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Yellow;
                gvplannedsample.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Yellow;
                gvplannedsample.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Yellow;

                gvplannedsample.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Yellow;
                gvplannedsample.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Yellow;
                gvplannedsample.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Yellow;
            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING")
            {
                gvplannedsample.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;

            }

            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING/A")
            {
                gvplannedsample.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING/B")
            {
                gvplannedsample.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "SAMPLE MAKER")
            {

                //gvplannedsample[1, 2].Style.BackColor = Color.Navy;
                //gvplannedsample[2, 2].Style.BackColor = Color.NavajoWhite;
                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvplannedsample.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString() == "LINE")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvplannedsample.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "FINISHING")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvplannedsample.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

                gvplannedsample.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Green;


            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "WASHING")
            {


                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvplannedsample.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

                gvplannedsample.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Green;
                gvplannedsample.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "AUDIT")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvplannedsample.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvplannedsample.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvplannedsample.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Yellow;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            {

                gvplannedsample.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Red;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PATTERN")
            {

                gvplannedsample.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;

            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV1(gvplannedsample, sfd.FileName);
                MessageBox.Show("Data Exported");
            }
        }

        private void gvsmlereport_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvsmlereport.Rows[e.RowIndex];


            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "HANDOVER")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvsmlereport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvsmlereport.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvsmlereport.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Yellow;
                gvsmlereport.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Yellow;
                gvsmlereport.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Yellow;

                gvsmlereport.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Yellow;
                gvsmlereport.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Yellow;
                gvsmlereport.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Yellow;
            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING")
            {
                gvsmlereport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;

            }

            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING/A")
            {
                gvsmlereport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING/B")
            {

                gvsmlereport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "SAMPLE MAKER")
            {

                //gvplannedsample[1, 2].Style.BackColor = Color.Navy;
                //gvplannedsample[2, 2].Style.BackColor = Color.NavajoWhite;
                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

                gvsmlereport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString() == "LINE")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvsmlereport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "FINISHING")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvsmlereport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

                gvsmlereport.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Green;


            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "WASHING")
            {


                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvsmlereport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

                gvsmlereport.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Green;
                gvsmlereport.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "AUDIT")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvsmlereport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvsmlereport.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvsmlereport.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Yellow;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            {

                gvsmlereport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Red;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PATTERN")
            {

                gvsmlereport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;

            }

            //if (tblrow.Cells["isfabricclear"].Value.ToString().ToUpper() == "NO")
            //{

            //    tblrow.DefaultCellStyle.BackColor = Color.Red;

            //}
            //if (tblrow.Cells["istrimsclear"].Value.ToString().ToUpper() == "NO")
            //{

            //    tblrow.DefaultCellStyle.BackColor = Color.Red;

            //}
        }

        private void gvplannedsample_KeyUp(object sender, KeyEventArgs e)
        {
        }
        private void moveUp()
        {
            int currentSeq = Convert.ToInt32(gvplannedsample.CurrentRow.Cells["sampleid"].Value);
            int currRow = gvplannedsample.CurrentRow.Index;
            if (currRow > 0)
            {
                gvplannedsample.CurrentRow.Cells["sampleid"].Value = (int)gvplannedsample.CurrentRow.Cells["sampleid"].Value <= 0
                  ? gvplannedsample.CurrentRow.Cells["sampleid"].Value = 0
                  : gvplannedsample.CurrentRow.Cells["sampleid"].Value = --currentSeq;

                //gvplannedsample.Rows[currRow - 1].Cells["sampleid"].Value = (int)gvplannedsample.Rows[currRow - 1].Cells["sampleid"].Value <= 0
                //  ? gvplannedsample.Rows[currRow - 1].Cells["sampleid"].Value = 0
                //  : gvplannedsample.Rows[currRow - 1].Cells["sampleid"].Value = ++currentSeq;

                //gvplannedsample.Sort(gvplannedsample.Columns["sampleid"], ListSortDirection.Ascending);
                //gvplannedsample.Rows[currRow - 1].Selected = true;
                //gvplannedsample.Rows[currRow].Selected = false;
                //gvplannedsample.CurrentCell = gvplannedsample.Rows[currRow - 1].Cells[3];
            }
            else
            {
                //SharedFunctions.soundStatus("Fail");
            }

        }
        private static int DataGridViewRowIndexCompare(DataGridViewRow x, DataGridViewRow y)
        {
            if (x == null)
            {
                if (y == null)
                {
                    // If x is null and y is null, they're
                    // equal. 
                    return 0;
                }
                else
                {
                    // If x is null and y is not null, y
                    // is greater. 
                    return -1;
                }
            }
            else
            {
                // If x is not null...
                //
                if (y == null)
                // ...and y is null, x is greater.
                {
                    return 1;
                }
                else
                {
                    // ...and y is not null, compare the 
                    // lengths of the two strings.
                    //
                    int retval = x.Index.CompareTo(y.Index);

                    if (retval != 0)
                    {
                        // If the strings are not of equal length,
                        // the longer string is greater.
                        //
                        return retval;
                    }
                    else
                    {
                        // If the strings are of equal length,
                        // sort them with ordinary string comparison.
                        //
                        return x.Index.CompareTo(y.Index);
                    }
                }
            }
        }
        private void moveDown()
        {
            int currentSeq = Convert.ToInt32(gvplannedsample.CurrentRow.Cells["sampleid"].Value);
            int currRow = gvplannedsample.CurrentRow.Index;
            int lastRow = gvplannedsample.Rows.Count;
            if (currRow < lastRow)
            {

                gvplannedsample.CurrentRow.Cells["sampleid"].Value = (int)gvplannedsample.CurrentRow.Cells["sampleid"].Value >= lastRow
                  ? gvplannedsample.CurrentRow.Cells["sampleid"].Value = lastRow
                  : gvplannedsample.CurrentRow.Cells["sampleid"].Value = ++currentSeq;

                gvplannedsample.Rows[currRow + 1].Cells["sampleid"].Value = (int)gvplannedsample.Rows[currRow + 1].Cells["sampleid"].Value >= lastRow
                  ? gvplannedsample.Rows[currRow + 1].Cells["sampleid"].Value = lastRow - 1
                  : gvplannedsample.Rows[currRow + 1].Cells["sampleid"].Value = --currentSeq;

                gvplannedsample.Sort(gvplannedsample.Columns["sampleid"], ListSortDirection.Ascending);

                gvplannedsample.Rows[currRow + 1].Selected = true;
                gvplannedsample.Rows[currRow].Selected = false;
                gvplannedsample.CurrentCell = gvplannedsample.Rows[currRow + 1].Cells[3];
            }
            else
            {
                //SharedFunctions.soundStatus("Fail");
            }
        }

        private void gvplannedsample_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard();
                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue();
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvplannedsample.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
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

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvplannedsample.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvplannedsample);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvplannedsample.Columns.Count - 1 && iRowIndex <= gvplannedsample.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvplannedsample[iColIndex, iRowIndex];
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

        private void button4_Click(object sender, EventArgs e)
        {
            moveUp();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            moveDown();
        }

        private void gvplannedsample_DragDrop(object sender, DragEventArgs e)
        {
            DataGridViewRow row = e.Data.GetData(typeof(DataGridViewRow)) as DataGridViewRow;
            if (row != null)
            {
                DataGridViewRow newrow = row.Clone() as DataGridViewRow;
                for (int i = 0; i < newrow.Cells.Count; i++)
                {
                    newrow.Cells[i].Value = row.Cells[i].Value;
                }

                this.gvplannedsample.Rows.Add(newrow);

            }
        }

        private void gvplannedsample_DragEnter(object sender, DragEventArgs e)
        {
            //if (e.Data.GetDataPresent(typeof(DataGridViewRow)))
            //{
            //    e.Effect = DragDropEffects.Copy;
            //}
        }

        private void btnfreez_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            if (gvplannedsample.SelectedRows.Count > 0)
            {
                lblmessage.Visible = true;
                for (int k = 0; k < gvplannedsample.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvplannedsample.SelectedRows[k].Index;

                    //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                    int rowID = int.Parse(gvplannedsample.Rows[selectedIndex].Cells["itemid"].Value.ToString());
                    //string sql = "DELETE FROM Table1 WHERE RowID = @RowID";
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = bal.IU_bomlist("updatefreezselectedrow", rowID);

                }
                MessageBox.Show("SELECTED ROWS FREEZ, UPDATED");
                lblmessage.Visible = false;
                button9.PerformClick();
                //btnsearch.PerformClick();
                bind_eurolist();
                bind_sampleplannedchart();
            }

        }

        private void gvcreatebomsampleplanning_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.Modifiers == System.Windows.Forms.Keys.Control)
            //{
            //    switch (e.KeyCode)
            //    {
            //        case System.Windows.Forms.Keys.F1:
            //            sendtosemiplan();
            //            break;

            //    }
            //}
            int i = 0;
            for (i = 0; i < gvcreatebomsampleplanning.SelectedRows.Count;)
            {
                i++;
            }
            int[] OrderIdList = new int[i];
            int j = 0;

            for (j = 0; j < gvcreatebomsampleplanning.SelectedRows.Count;)
            {
                OrderIdList[j] = Convert.ToInt32(gvcreatebomsampleplanning.SelectedRows[j].Cells["sampleid"].Value.ToString());
                j++;
            }

            if (e.Modifiers == System.Windows.Forms.Keys.Control)
            {
                switch (e.KeyCode)
                {

                    case System.Windows.Forms.Keys.H:
                        samplehistryupdated s = new samplehistryupdated();
                        s.OrderIdList = OrderIdList;
                        s.Show();
                        break;

                }
            }

        }

        private void sendtosemiplan()
        {
            //Int32 cnt = 0;
            //App_Code.sampleplanningchart s = new sampleplanningchart()
            //{

            //    datetime = DateTime.Now,
            //    productionplanningvalue = Convert.ToInt32(txtlinecp.Text),
            //    linevalue = Convert.ToInt32(txtlinecp.Text),
            //    planningfrom = _startplandate.ToString(),
            //    basedontype = _baseone,
            //    planningto = _endplandate.ToString(),
            //    productionplanfcyname = comboBox1.Text.Trim(),
            //    username = Common.Username1,
            //};
            //CONTEXT.sampleplanningcharts.InsertOnSubmit(s);
            //CONTEXT.SubmitChanges();

        }

        private void chkgmtdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkgmtdate.Checked == true)
            {
                dptfrom.Enabled = true; dptto.Enabled = true; dptfrom.Focus();
            }

            else if (chkgmtdate.Checked == false)
            {
                dptfrom.Enabled = false; dptto.Enabled = false;
            }
        }

        private void chktargetdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chktargetdate.Checked == true)
            {
                dptfrom.Enabled = true; dptto.Enabled = true; dptfrom.Focus();
            }

            else if (chktargetdate.Checked == false)
            {
                dptfrom.Enabled = false; dptto.Enabled = false;
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            moveUp();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {

            List<string> lssmpleid = new List<string>();
            App_Code.erpdbDataContext context = new erpdbDataContext();
            Int32 _itemid = 0;
            Int32 _fromsmpleid = 0;
            Int32 _tosmpleid = 0;
            Int32 _cnt = 0;
            BAL_booking bal = new BAL_booking();
            bal.IU_bomlist1("truncatetempdb");

            foreach (DataGridViewRow dr in gvplannedsample.Rows)
            {
                lblmessage.Visible = true;
                _itemid = Convert.ToInt32(gvplannedsample.Rows[0].Cells["itemid"].Value);
                //_itemid = Convert.ToInt32(dr.Cells["itemid"].Value);

                if (dr.Cells[0].Value != null)
                {
                    lssmpleid.Add(dr.Cells["txtmoveaftersampleid"].Value.ToString());
                    lssmpleid.Add(dr.Cells["sampleid"].Value.ToString());
                }
                else
                {
                    lssmpleid.Add(dr.Cells["sampleid"].Value.ToString());
                }


                //if (dr.Cells[0].Value != null)
                //{
                //    //_itemid = Convert.ToInt32(dr.Cells[0].Value);
                //    _tosmpleid = Convert.ToInt32(dr.Cells[1].Value);
                //    _fromsmpleid = Convert.ToInt32(dr.Cells["sampleid"].Value);
                //    if (_cnt == 0)
                //    {
                //        _itemid = _itemid + 1;
                //    }
                //    else
                //    {
                //        _itemid++;
                //    }
                //    App_Code.tempplanningmovedatabase temp = new tempplanningmovedatabase()
                //    {
                //        itemid = _itemid,
                //        moveondate = DateTime.Now,
                //        sampleid = _tosmpleid,
                //        username = Common.Username1,
                //    };
                //    context.SubmitChanges();
                //    App_Code.tempplanningmovedatabase temp = new tempplanningmovedatabase()
                //    {
                //        itemid = _itemid + 1,
                //        moveondate = DateTime.Now,
                //        sampleid = _tosmpleid,
                //        username = Common.Username1,
                //    };
                //    context.SubmitChanges();
                //    _cnt++;
                //}
                //else
                //{
                //    itemid = Convert.ToInt32(dr.Cells[0].Value);
                //    _tosmpleid = Convert.ToInt32(dr.Cells[1].Value);
                //    _fromsmpleid = Convert.ToInt32(dr.Cells["sampleid"].Value);
                //    App_Code.tempplanningmovedatabase temp = new tempplanningmovedatabase()
                //    {
                //        itemid = _itemid,
                //        moveondate = DateTime.Now,
                //        sampleid = _fromsmpleid,
                //        username = Common.Username1,
                //    };
                //    context.SubmitChanges();
                //}
            }
            //_itemid = 1;
            for (int k = 0; k < lssmpleid.Count(); k++)
            {
                if (k > 0)
                {
                    _itemid++;
                }

                var chksmpleid = (from x in context.tempplanningmovedatabases
                                  where x.sampleid == Convert.ToInt32(lssmpleid[k].ToString())
                                  select x).ToList();

                if (chksmpleid.Count() > 0)
                {
                    _itemid--;
                }
                else
                {
                    App_Code.tempplanningmovedatabase temp = new tempplanningmovedatabase()
                    {
                        itemid = _itemid,
                        moveondate = DateTime.Now,
                        sampleid = Convert.ToInt32(lssmpleid[k].ToString()),
                        username = Common.Username1,
                    };
                    context.tempplanningmovedatabases.InsertOnSubmit(temp);
                    context.SubmitChanges();
                }
            }
            //updaterowposition
            UPDATESEQUENCE();
            bind_eurolist();
            bind_sampleplannedchart();
            MessageBox.Show("UPDATED MOVING  SEQUENCEC");
            lblmessage.Visible = false;

        }

        private void UPDATESEQUENCE()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.tempplanningmovedatabases
                          select x).ToList();
            for (int m = 0; m < getall.Count(); m++)
            {
                dt = bal.IU_bomlist4("updaterowposition", Convert.ToInt32(getall[m].sampleid), Convert.ToInt32(getall[m].itemid));
            }
        }
        private void UPDATESEQUENCE1()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.tempplanningmovedatabases
                          select x).ToList();
            for (int m = 0; m < getall.Count(); m++)
            {
                dt = bal.IU_bomlist4("updaterowposition1", Convert.ToInt32(getall[m].sampleid), Convert.ToInt32(getall[m].itemid));


                var update = (from x in context.sampleplanrequests
                              where x.sampleid == Convert.ToInt32(gvcreatebomsampleplanning.Rows[m].Cells["sampleid"].Value.ToString())
                              select x).ToList();
                if (update.Count() > 0)
                {
                    foreach (App_Code.sampleplanrequest su in update)
                    {
                        su.isplanning = "YES";
                        context.SubmitChanges();
                    }

                }
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            //ddlunfreeplanningdate.Items.Clear();
            //if (checkBox4.Checked == true)
            //{

            //    //finalplanlist
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dt = new DataTable();
            //    dt = null;
            //    dt = bal.IU_bomlist1("bindplandateunfreezonly");
            //    for (int k = 0; k < dt.Rows.Count; k++)
            //    {
            //        ddlunfreeplanningdate.Items.Add(dt.Rows[k][0].ToString());
            //    }
            //}
            //else if (checkBox4.Checked == false)
            //{
            //    ddlunfreeplanningdate.Items.Clear();
            //}
            ////bindplandateunfreezonly
            ////finalplanlist11_free

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Int32 _itemid = 0;
            App_Code.erpdbDataContext context = new erpdbDataContext();
            for (int k = 0; k < gvsmlereport.SelectedRows.Count; k++)
            {
                int selectedIndex = gvsmlereport.SelectedRows[k].Index;

                //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                int rowID1 = int.Parse(gvsmlereport.Rows[selectedIndex].Cells["itemid"].Value.ToString());

                BAL_booking bal = new BAL_booking();
                DataTable dtlastrow = new DataTable();
                dtlastrow = null;
                dtlastrow = bal.IU_bomlist1("getlastplandate");
                string _lastrow = "";
                _lastrow = dtlastrow.Rows[0][0].ToString();

                var getdetails = (from x in context.sampleplanningitemcharts
                                  where x.itemid == rowID1
                                  select x).ToList();
                if (getdetails.Count() > 0)
                {
                    foreach (App_Code.sampleplanningitemchart sm in getdetails)
                    {

                        sm.status = "UNFREEZ";
                        sm.plandate = _lastrow;
                        context.SubmitChanges();
                    }

                }

            }
            btnsearch.PerformClick();
            bind_eurolist();
            MessageBox.Show("selected row unfreez");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            //List<string> lssmpleid = new List<string>();
            //App_Code.erpdbDataContext context = new erpdbDataContext();
            //Int32 _itemid = 0;
            //Int32 _fromsmpleid = 0;
            //Int32 _tosmpleid = 0;
            //Int32 _cnt = 0;
            //BAL_booking bal = new BAL_booking();
            //bal.IU_bomlist1("truncatetempdb");

            //DataTable row = new DataTable();
            //row = bal.IU_bomlist2("finalplanlist11_freebyplandate", Convert.ToDateTime(dtprequireddate.Text).ToString("dd/MMM/yyyy"));
            //_itemid = Convert.ToInt32(row.Rows[0][0].ToString());
            //foreach (DataGridViewRow dr in gvcreatebomsampleplanning.Rows)
            //{
            //    lblmessage.Visible = true;

            //    if (dr.Cells[0].Value != null)
            //    {
            //        lssmpleid.Add(dr.Cells["sampleid"].Value.ToString());
            //    }
            //    else
            //    {
            //        lssmpleid.Add(dr.Cells["sampleid"].Value.ToString());
            //    }

            //}
            //for (int k = 0; k < lssmpleid.Count(); k++)
            //{
            //    if (k > 0)
            //    {
            //        _itemid++;
            //    }

            //    var chksmpleid = (from x in context.tempplanningmovedatabases
            //                      where x.sampleid == Convert.ToInt32(lssmpleid[k].ToString())
            //                      select x).ToList();

            //    if (chksmpleid.Count() > 0)
            //    {
            //        _itemid--;
            //    }
            //    else
            //    {
            //        App_Code.tempplanningmovedatabase temp = new tempplanningmovedatabase()
            //        {
            //            itemid = _itemid,
            //            moveondate = DateTime.Now,
            //            sampleid = Convert.ToInt32(lssmpleid[k].ToString()),
            //            username = Common.Username1,
            //        };
            //        context.tempplanningmovedatabases.InsertOnSubmit(temp);
            //        context.SubmitChanges();
            //    }
            //}
            //UPDATESEQUENCE();
        }

        private void dateTimePicker5_CloseUp(object sender, EventArgs e)
        {
            //bindplandateunfreezonly
            //finalplanlist11_free
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.IU_bomlist2("finalplanlist11_free", Convert.ToDateTime(dateTimePicker5.Text).ToString("dd/MMM/yyyy"));
            //gvplannedsample.DataSource = dt;

        }

        private void gvcreatebomsampleplanning_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvcreatebomsampleplanning.Rows[e.RowIndex];


            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "HANDOVER")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Yellow;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Yellow;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Yellow;

                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Yellow;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Yellow;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Yellow;
            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING")
            {
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;

            }

            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING/A")
            {
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;


            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING/B")
            {
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "SAMPLE MAKER")
            {

                //gvplannedsample[1, 2].Style.BackColor = Color.Navy;
                //gvplannedsample[2, 2].Style.BackColor = Color.NavajoWhite;
                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString() == "LINE")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "FINISHING")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Green;


            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "WASHING")
            {


                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Green;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "AUDIT")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Yellow;
                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Yellow;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            {

                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Red;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PATTERN")
            {

                gvcreatebomsampleplanning.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;

            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlplanningmerch_SelectedValueChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt1 = new DataTable();
            dt1 = null;

            DataTable dt2 = new DataTable();
            dt2 = null;
            DataTable dt3 = new DataTable();
            dt3 = null;
            checkedListBox11.Items.Clear();
            chkstatus.Items.Clear();

            BAL_booking bal = new BAL_booking();
            if (CHKMER1.Checked == true)
            {
                if (ddlplanningmerch.Text != "System.Data.DataRowView")
                {
                    dt = bal.IU_bomlist("distinctbindsampletype", Convert.ToInt32(ddlplanningmerch.SelectedValue.ToString()));
                    dt1 = bal.IU_bomlist("distinctbindstatus", Convert.ToInt32(ddlplanningmerch.SelectedValue.ToString()));
                    dt2 = bal.IU_bomlist("distinctbindseason", Convert.ToInt32(ddlplanningmerch.SelectedValue.ToString()));
                    dt3 = bal.IU_bomlist("distinctbindbuyername", Convert.ToInt32(ddlplanningmerch.SelectedValue.ToString()));
                    if (dt.Rows.Count > 0)
                    {
                        for (int k = 0; k < dt.Rows.Count; k++)
                        {
                            checkedListBox11.Items.Add(dt.Rows[k][0].ToString());
                        }
                        for (int k1 = 0; k1 < dt1.Rows.Count; k1++)
                        {
                            chkstatus.Items.Add(dt1.Rows[k1][0].ToString());
                        }

                        for (int k11 = 0; k11 < dt3.Rows.Count; k11++)
                        {
                            chkcreateplanningbuyername.Items.Add(dt3.Rows[k11][0].ToString());
                        }
                    }
                }
                if (dt3.Rows.Count > 0)
                {
                    //comboBox61.DataSource = dt3;
                    //comboBox61.DisplayMember = "buyername";
                    //comboBox61.ValueMember = "buyername";
                }
                if (dt2.Rows.Count > 0)
                {
                    comboBox21.DataSource = dt2;
                    comboBox21.DisplayMember = "searson";
                    comboBox21.ValueMember = "searson";
                }
            }
        }

        private void DDLMERCH_SelectedValueChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt1 = new DataTable();
            dt1 = null;

            DataTable dt2 = new DataTable();
            dt2 = null;

            DataTable dt3 = new DataTable();
            dt3 = null;

            chkmerchlist.Items.Clear();
            chkstatuslist.Items.Clear();

            BAL_booking bal = new BAL_booking();
            if (CHKMER.Checked == true)
            {
                if (DDLMERCH.Text != "System.Data.DataRowView")
                {
                    dt = bal.IU_bomlist("distinctbindsampletype", Convert.ToInt32(DDLMERCH.SelectedValue.ToString()));
                    dt1 = bal.IU_bomlist("distinctbindstatus", Convert.ToInt32(DDLMERCH.SelectedValue.ToString()));
                    dt2 = bal.IU_bomlist("distinctbindseason", Convert.ToInt32(DDLMERCH.SelectedValue.ToString()));
                    dt3 = bal.IU_bomlist("distinctbindbuyername", Convert.ToInt32(DDLMERCH.SelectedValue.ToString()));
                    if (dt.Rows.Count > 0)
                    {
                        for (int k = 0; k < dt.Rows.Count; k++)
                        {

                            chkstatuslist.Items.Add(dt.Rows[k][0].ToString());
                        }
                        for (int k1 = 0; k1 < dt1.Rows.Count; k1++)
                        {
                            chkmerchlist.Items.Add(dt1.Rows[k1][0].ToString());
                        }
                    }
                }

                if (dt3.Rows.Count > 0)
                {
                    //ddlbrandname.DataSource = dt3;
                    //ddlbrandname.DisplayMember = "buyername";
                    //ddlbrandname.ValueMember = "buyername";
                }
                if (dt2.Rows.Count > 0)
                {
                    //ddmasterseason.DataSource = dt2;
                    //ddmasterseason.DisplayMember = "searson";
                    //ddmasterseason.ValueMember = "searson";
                }
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {

            LBLCNT.Text = "TOTAL SAMPLE";
            chkplanningstatus.Checked = false;
            BAL_booking bal = new BAL_booking();
            BAL_booking BAL = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable CNT = new DataTable();


            gvcreatebomsampleplanning.DataSource = null;
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;

            dt = null;
            dt = BAL.IU_bomlist1("SAMPLEREPORTselectallwithouthandover");
            if (dt != null && dt.Rows.Count > 0)
            {

                if (chkdate1.Checked == true)
                {
                    dt = bal.IU_bomlist3("samplesearhcdatewisestock", Convert.ToDateTime(dateTimePicker41.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dateTimePicker31.Text).ToString("dd/MMMM/yyyy"));
                }
                if (chkgmtdate1.Checked == true)
                {
                    dt = bal.IU_bomlist3("samplesearhcdatewisestockbygmtdate", Convert.ToDateTime(dateTimePicker41.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dateTimePicker31.Text).ToString("dd/MMMM/yyyy"));

                }
                if (chktargetdate1.Checked == true)
                {
                    dt = bal.IU_bomlist3("samplesearhcdatewisestockbytargetdate", Convert.ToDateTime(dateTimePicker41.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dateTimePicker31.Text).ToString("dd/MMMM/yyyy"));
                }
                //if (chkbrandname1.Checked == true)
                //{
                //    DataView dv11 = new DataView();
                //    dv11 = dt.DefaultView;
                //    dv11.RowFilter = "buyername= '" + comboBox61.Text + "'";
                //    dt = dv11.ToTable();
                //}
                if (checkBox21.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "PONO= '" + txtplanningpono.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (checkBox1.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "sampleid= '" + txtmastersampleid.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (checkBox31.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "factoryname= '" + ddlmasterfcyname.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (CHKMER1.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "USERNAME= '" + ddlplanningmerch.Text.ToString() + "'";
                    dt = dv11.ToTable();
                }

                //if (chkseason1.Checked == true)
                //{
                //    DataView dv11 = new DataView();
                //    dv11 = dt.DefaultView;
                //    dv11.RowFilter = "Season= '" + comboBox21.Text.Trim() + "'";
                //    dt = dv11.ToTable();
                //}

                process = dt;

                DataTable newdt1 = new DataTable();
                DataTable newdt2 = new DataTable();
                DataTable newdtbuyername = new DataTable();
                List<string> lstype = new List<string>();
                List<string> lsstatus = new List<string>();
                List<string> lsbuyername = new List<string>();
                List<string> lssearson = new List<string>();


                foreach (var item in chkstatus.CheckedItems)
                {
                    lsstatus.Add(item.ToString());
                    //str = str + "," + item.ToString();
                }
                foreach (var item1 in checkedListBox11.CheckedItems)
                {

                    lstype.Add(item1.ToString());
                    //str = str + "," + item.ToString();
                }

                if (lstype.Count() > 0)
                {
                    for (int x = 0; x < lstype.Count(); x++)
                    {
                        DataView dv11 = new DataView();
                        dv11 = process.DefaultView;
                        dv11.RowFilter = "sampletype= '" + lstype[x].ToString() + "'";
                        dt = dv11.ToTable();
                        newdt1.Merge(dt);
                    }
                    dt = newdt1;

                }
                if (lsstatus.Count() > 0)
                {
                    if (newdt1.Rows.Count == 0)
                    { newdt1 = process; }
                    for (int x = 0; x < lsstatus.Count(); x++)
                    {
                        DataView dv111 = new DataView();
                        dv111 = newdt1.DefaultView;
                        dv111.RowFilter = "status= '" + lsstatus[x].ToString() + "'";
                        dt = dv111.ToTable();
                        newdt2.Merge(dt);
                    }
                    dt = newdt2;
                }

                foreach (var item in chkcreateplanningbuyername.CheckedItems)
                {
                    lsbuyername.Add(item.ToString());
                    //str = str + "," + item.ToString();
                }
                if (lsbuyername.Count() > 0)
                {
                    for (int x = 0; x < lsbuyername.Count(); x++)
                    {
                        DataView dv11 = new DataView();
                        dv11 = process.DefaultView;
                        dv11.RowFilter = "buyername= '" + lsbuyername[x].ToString() + "'";
                        dt = dv11.ToTable();
                        newdtbuyername.Merge(dt);
                    }
                    dt = newdtbuyername;

                }

                foreach (var item1 in chkcreateseason.CheckedItems)
                {

                    lssearson.Add(item1.ToString());
                    //str = str + "," + item.ToString();
                }

                if (lssearson.Count() > 0)
                {
                    for (int x = 0; x < lssearson.Count(); x++)
                    {
                        DataView dv11 = new DataView();
                        dv11 = process.DefaultView;
                        dv11.RowFilter = "season= '" + lssearson[x].ToString() + "'";
                        dt = dv11.ToTable();
                        newdt1.Merge(dt);
                    }
                    dt = newdt1;

                }

                //string _s = "NO";
                //DataView dv1111 = new DataView();
                //dv1111 = dt.DefaultView;
                //dv1111.RowFilter = "ISPLANNING= '" + _s + "'";
                //dt = dv1111.ToTable();


                //gvsmlereport.DataSource = dt;
                //gvsmlereport.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                //gvsmlereport.AllowUserToOrderColumns = true;
                dtmain = dt;
                DataTable dt2 = new DataTable();
                dt2 = process;
                //lbltotalsmple.Text = dt2.Rows.Count.ToString();



                //DataView dtpE = new DataView();

                //grid_color();
                this.Text = "SAMPLE CHART DETAILS";
                this.Enabled = true;
                System.Data.DataTable dtreport = new System.Data.DataTable();
                dtreport = dtmain;

                gvcreatebomsampleplanning.DataSource = dtreport;
                gvcreatebomsampleplanning.Columns["isfabricclear"].Visible = false;
                gvcreatebomsampleplanning.Columns["istrimsclear"].Visible = false;


                DataTable cmbs = bal.IU_bomlist1("distinctbindstatus1");
                cmbunplannedstatus.DataSource = cmbs;
                cmbunplannedstatus.DisplayMember = "status";
                cmbunplannedstatus.ValueMember = "status";

                //gvcreatebomsampleplanning.Columns["itemid"].Visible = false;
                //bind_summarylist();
                //bind_eurolist();
                datagridcolor(gvcreatebomsampleplanning);
                LBLCNT.Text = LBLCNT.Text + "  " + dtreport.Rows.Count.ToString();
            }
            this.Text = "SAMPLE CHART DETAILS";
            this.Enabled = true;

            bind_eurolist();

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {

        }

        private void chkdate1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate1.Checked == true)
            {

                dateTimePicker41.Enabled = true; dateTimePicker31.Enabled = true; dateTimePicker41.Focus();
            }

            else if (chkdate1.Checked == false)
            {
                dateTimePicker41.Enabled = false; dateTimePicker31.Enabled = false;
            }
        }

        private void chkbrandname1_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkbrandname1.Checked == true)
            //{
            //    comboBox61.Enabled = true; comboBox61.Focus();
            //}

            //else if (chkbrandname1.Checked == false)
            //{
            //    comboBox61.Enabled = false;
            //}
        }

        private void chkseason1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkseason1.Checked == true)
            {
                comboBox21.Enabled = true; comboBox21.Focus();
            }

            else if (chkseason1.Checked == false)
            {
                comboBox21.Enabled = false;
            }
        }

        private void CHKMER1_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKMER1.Checked == true)
            {
                ddlplanningmerch.Enabled = true; ddlplanningmerch.Focus();
            }

            else if (CHKMER1.Checked == false)
            {
                ddlplanningmerch.Enabled = false;
            }
        }

        private void checkBox21_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox21.Checked == true)
            {
                txtsearchpono.Enabled = true; txtsearchpono.Focus();
            }

            else if (checkBox21.Checked == false)
            {
                txtsearchpono.Enabled = false;
            }

        }

        private void checkBox31_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox31.Checked == true)
            {
                ddlmasterfcyname.Enabled = true; ddlmasterfcyname.Focus();
            }

            else if (checkBox31.Checked == false)
            {
                ddlmasterfcyname.Enabled = false;
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chktargetdate1_CheckedChanged(object sender, EventArgs e)
        {
            if (chktargetdate1.Checked == true)
            {

                dateTimePicker41.Enabled = true; dateTimePicker31.Enabled = true; dateTimePicker41.Focus();
            }

            else if (chktargetdate1.Checked == false)
            {
                dateTimePicker41.Enabled = false; dateTimePicker31.Enabled = false;
            }
        }

        private void chkgmtdate1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkgmtdate1.Checked == true)
            {

                dateTimePicker41.Enabled = true; dateTimePicker31.Enabled = true; dateTimePicker41.Focus();
            }

            else if (chkgmtdate1.Checked == false)
            {
                dateTimePicker41.Enabled = false; dateTimePicker31.Enabled = false;
            }
        }

        private void ddlunfreeplanningdate_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (ddlunfreeplanningdate.Text != "")
            //{
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dt = new DataTable();
            //    dt = null;
            //    dt = bal.IU_bomlist2("finalplanlist11_free1", Convert.ToDateTime(ddlunfreeplanningdate.Text).ToString("dd/MMM/yyyy"));
            //    gvplannedsample.DataSource = dt;
            //}
        }

        private void ddlunfreeplanningdate_ItemCheck(object sender, ItemCheckEventArgs e)
        {

        }

        private void ddlunfreeplanningdate_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlunfreeplanningdate_SelectedValueChanged_1(object sender, EventArgs e)
        {
            //gvplannedsample.DataSource = null;
            //List<string> lsstatus1 = new List<string>();

            //foreach (var item1 in ddlunfreeplanningdate.CheckedItems)
            //{

            //    lsstatus1.Add(item1.ToString());
            //    //str = str + "," + item.ToString();
            //}
            //if (lsstatus1.Count() > 0)
            //{
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dt = new DataTable();
            //    DataTable dt1 = new DataTable();
            //    dt = null;
            //    for (int k = 0; k < lsstatus1.Count(); k++)
            //    {
            //        dt = bal.IU_bomlist2("finalplanlist11_free1", (lsstatus1[k]));
            //        dt1.Merge(dt);
            //        gvplannedsample.DataSource = dt1;
            //    }
            //}

        }

        private void chkplandate1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkplandate1.Checked == true)
            {
                dptfrom.Enabled = true; dptto.Enabled = true; dptfrom.Focus();
            }

            else if (chkplandate1.Checked == false)
            {
                dptfrom.Enabled = false; dptto.Enabled = false;
            }

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();

            foreach (DataGridViewRow dr in gvplannedsample.SelectedRows)
            {
                lblmessage.Visible = true;

                //_itemid = Convert.ToInt32(gvplannedsample.Rows[0].Cells["itemid"].Value);
                //_itemid = Convert.ToInt32(dr.Cells["itemid"].Value);

                //_itemid = Convert.ToInt32(dr.Cells["itemid"].Value);

                var getupdat = (from x in context.sampleplanningitemcharts
                                where x.itemid == Convert.ToInt32(dr.Cells["itemid"].Value)
                                select x).ToList();
                if (getupdat.Count() > 0)
                {
                    foreach (App_Code.sampleplanningitemchart smm in getupdat)
                    {
                        smm.productionplanfcyname = "EURO";
                        context.SubmitChanges();
                    }
                }

            }
            MessageBox.Show("UPDATED EURO FACTORYNAME");
            bind_eurolist();
            bind_sampleplannedchart();
        }

        private void button4_Click_2(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();

            foreach (DataGridViewRow dr in gvplannedsample.SelectedRows)
            {
                lblmessage.Visible = true;

                //_itemid = Convert.ToInt32(dr.Cells["itemid"].Value);


                var getupdat = (from x in context.sampleplanningitemcharts
                                where x.itemid == Convert.ToInt32(dr.Cells["itemid"].Value)
                                select x).ToList();
                if (getupdat.Count() > 0)
                {
                    foreach (App_Code.sampleplanningitemchart smm in getupdat)
                    {
                        smm.productionplanfcyname = "UGF";
                        context.SubmitChanges();
                    }
                }


            }
            MessageBox.Show("UPDATED UGF FACTORYNAME");
            bind_eurolist();
            bind_sampleplannedchart();
        }

        private void chkseason_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkseason.Checked == true)
            //{
            //    ddmasterseason.Enabled = true; ddmasterseason.Focus();
            //}

            //else if (chkseason.Checked == false)
            //{
            //    ddmasterseason.Enabled = false;
            //}
        }

        private void button8_Click_1(object sender, EventArgs e)
        {

        }

        //private void gvplannedsample_KeyDown(object sender, KeyEventArgs e)
        //{
        //    try
        //    {
        //        if (e.Modifiers == System.Windows.Forms.Keys.Control)
        //        {
        //            switch (e.KeyCode)
        //            {
        //                case System.Windows.Forms.Keys.C:
        //                    CopyToClipboard();
        //                    break;

        //                case System.Windows.Forms.Keys.V:
        //                    PasteClipboardValue();
        //                    break;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //    }
        //}

        private void cmbunplannedstatus_SelectedValueChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (chkplanningstatus.Checked == true)
            {
                if (cmbunplannedstatus.Text != "System.Data.DataRowView")
                {
                    DataView dv111 = new DataView();
                    dv111 = process.DefaultView;
                    dv111.RowFilter = "status= '" + cmbunplannedstatus.Text.Trim() + "'";
                    dt = dv111.ToTable();
                    gvcreatebomsampleplanning.DataSource = dt;

                }
            }
        }

        private void button8_Click_2(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
            App_Code.sampleplanningchart s = new sampleplanningchart()
            {

                datetime = Convert.ToDateTime(DateTime.Now.ToString("dd/MMM/yyyy hh:mm")),
                //sampletype = cmbsmpletype.Text.Trim(),
                //productionplanningvalue = Convert.ToInt32(txtlinecp.Text),
                //linevalue = Convert.ToInt32(txtlinecp.Text),
                planningfrom = DateTime.Now.ToString("dd/MMM/yyyy"),
                planningto = DateTime.Now.ToString("dd/MMM/yyyy"),
                productionplanfcyname = comboBox1.Text.Trim(),
                basedontype = "SAME AS ON DAY",
                username = Common.Username1,
            };
            CONTEXT.sampleplanningcharts.InsertOnSubmit(s);
            CONTEXT.SubmitChanges();


            if (s.ID > 0)
            {

                for (int j = 0; j < gvcreatebomsampleplanning.SelectedRows.Count; j++)
                {
                    App_Code.sampleplanningitemchart s1 = new sampleplanningitemchart()
                    {
                        id = s.ID,
                        handoverdate = null,
                        plandate = DateTime.Now.ToString("dd/MMM/yyyy"),
                        status = "FREEZ",
                        sampleid = Convert.ToInt32(gvcreatebomsampleplanning.SelectedRows[j].Cells["sampleid"].Value.ToString()),
                    };
                    CONTEXT.sampleplanningitemcharts.InsertOnSubmit(s1);
                    CONTEXT.SubmitChanges();

                    var update = (from x in CONTEXT.sampleplanrequests
                                  where x.sampleid == Convert.ToInt32(gvcreatebomsampleplanning.SelectedRows[j].Cells["sampleid"].Value.ToString())
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.sampleplanrequest su in update)
                        {
                            su.isplanning = "YES";
                            //su.locationtype = "SAME AS ON DAY";
                            su.planningdate = s1.plandate;
                            su.handoverdate = null;
                            su.factoryname = s1.productionplanfcyname;
                            CONTEXT.SubmitChanges();
                        }

                    }
                }
                MessageBox.Show("data updated successfully");
                button9.PerformClick();
                bind_eurolist();
            }
        }

        private void gvplanninglist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Int32 _ID = 0;
            if (Convert.ToInt32(gvplanninglist.Rows[e.RowIndex].Cells["ID"].Value.ToString()) > 0)
            {
                _ID = Convert.ToInt32(gvplanninglist.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                sample.samplelinglist s = new samplelinglist();
                s._ID = _ID;
                s.Show();
                //MessageBox.Show("" + _ID + "");
            }
        }

        private void gvplanninglist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvplanninglist.IsCurrentCellDirty)
            {
                gvplanninglist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnmerchwisesummary_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            App_Code.erpdbDataContext context = new erpdbDataContext();
            if (CHKMER.Checked == true)
            {
                dt = null;
                dt = bal.IU_bomlist2("merchwisesummar", DDLMERCH.Text.Trim().ToUpper());
                userwisesamplesummary s = new userwisesamplesummary();
                s.dt = dt;
                s.Show();
            }
            else if (CHKMER.Checked == false)
            {
                dt = null;

                var getallmerch = (from x in context.registrations
                                   where x.isactive == true
                                   select new
                                   {
                                       x.username,
                                   }).Distinct().ToList();
                if (getallmerch.Count() > 0)
                {
                    for (int k = 0; k < getallmerch.Count(); k++)
                    {
                        dt = bal.IU_bomlist2("merchwisesummar", getallmerch[k].username);
                        dt1.Merge(dt);
                    }

                }
                userwisesamplesummary s = new userwisesamplesummary();
                s.dt = dt1;
                s.Show();
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
            App_Code.sampleplanningchart s = new sampleplanningchart()
            {

                datetime = Convert.ToDateTime(DateTime.Now.ToString("dd/MMM/yyyy hh:mm")),
                //sampletype = cmbsmpletype.Text.Trim(),
                //productionplanningvalue = Convert.ToInt32(txtlinecp.Text),
                //linevalue = Convert.ToInt32(txtlinecp.Text),
                planningfrom = DateTime.Now.ToString("dd/MMM/yyyy"),
                planningto = DateTime.Now.ToString("dd/MMM/yyyy"),
                productionplanfcyname = comboBox1.Text.Trim(),
                basedontype = "SAME AS ON DAY",
                username = Common.Username1,
            };
            CONTEXT.sampleplanningcharts.InsertOnSubmit(s);
            CONTEXT.SubmitChanges();


            if (s.ID > 0)
            {

                for (int j = 0; j < gvplannedsample.SelectedRows.Count; j++)
                {
                    App_Code.sampleplanningitemchart s1 = new sampleplanningitemchart()
                    {
                        id = s.ID,
                        handoverdate = null,
                        plandate = DateTime.Now.ToString("dd/MMM/yyyy"),
                        status = "FREEZ",
                        sampleid = Convert.ToInt32(gvplannedsample.Rows[j].Cells["sampleid"].Value.ToString()),
                    };
                    CONTEXT.sampleplanningitemcharts.InsertOnSubmit(s1);
                    CONTEXT.SubmitChanges();

                    var update = (from x in CONTEXT.sampleplanrequests
                                  where x.sampleid == Convert.ToInt32(gvplannedsample.Rows[j].Cells["sampleid"].Value.ToString())
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.sampleplanrequest su in update)
                        {
                            su.isplanning = "YES";
                            su.planningdate = s1.plandate;
                            su.handoverdate = null;
                            su.factoryname = s1.productionplanfcyname;
                            CONTEXT.SubmitChanges();
                        }

                    }

                }
                MessageBox.Show("data updated successfully");
                button9.PerformClick();
                bind_eurolist();
            }
        }

        private void gvplannedsample_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvplannedsample.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvplannedsample.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            tlblPriceTotal.Text = "Sum: " + sumNumbers.ToString();
            tlblSelectedCellsTotal.Text = "Total Selected: " + gvplannedsample.SelectedCells.Count.ToString();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            sample.plannedsamplesummary p = new plannedsamplesummary();
            p.Show();
        }

        private void gvsmlereport_KeyDown(object sender, KeyEventArgs e)
        {
            int i = 0;
            for (i = 0; i < gvsmlereport.SelectedRows.Count;)
            {
                i++;
            }
            int[] OrderIdList = new int[i];
            int j = 0;

            for (j = 0; j < gvsmlereport.SelectedRows.Count;)
            {
                OrderIdList[j] = Convert.ToInt32(gvsmlereport.SelectedRows[j].Cells["sampleid"].Value.ToString());
                j++;
            }

            if (e.Modifiers == System.Windows.Forms.Keys.Control)
            {
                switch (e.KeyCode)
                {

                    //case System.Windows.Forms.Keys.H:
                    //    samplehistryupdated s = new samplehistryupdated();
                    //    s.OrderIdList = OrderIdList;
                    //    s.Show();
                    //    break;


                    case System.Windows.Forms.Keys.R:
                        getsamplereason();
                        break;

                }
            }

        }

        private void getsamplereason()
        {
            txtcomment1.Text = "";
            txtcomment.Text = "";
            pnlsamplereson.Visible = true;
            if (gvsmlereport.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvsmlereport.SelectedRows.Count; k++)
                {
                    txtcomment1.Focus();
                    int selectedIndex = gvsmlereport.SelectedRows[k].Index;

                    //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                    int rowID = int.Parse(gvsmlereport.Rows[selectedIndex].Cells["sampleid"].Value.ToString());
                    lblsampleid_reason.Text = rowID.ToString();
                    VIEWCOMMENTLIST(rowID);
                    //histryofcomments(rowID);
                }
            }

            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.checklist_pomislist11("GETFABRICTRUEORFALSE", Convert.ToInt32(lblsampleid_reason.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                CHKFABRIC.Checked = false;
                CHKTRIMS.Checked = false;
                if (Convert.ToBoolean(dt.Rows[0]["isfabricclear"].ToString()) == true)
                { CHKFABRIC.Checked = true; }

                if (Convert.ToBoolean(dt.Rows[0]["ISTRIMSCLEAR"].ToString()) == true)
                { CHKTRIMS.Checked = true; }

            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            //sample maker report

            string _from = string.Empty;
            string _to = string.Empty;

            _from = (Convert.ToDateTime(ddsamplefrom1.Text).ToString("dd/MMMM/yyyy"));
            _to = (Convert.ToDateTime(ddlsmpto1.Text).ToString("dd/MMMM/yyyy"));

            DataTable process = new DataTable();
            DataTable process1 = new DataTable();

            BAL_ADD_TRADING baltr = new BAL_ADD_TRADING();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_samplemakerreport("getsamplemakerwisereport", _from, _to);


            process = dt;

            DataTable newdt1 = new DataTable();
            DataTable newdt2 = new DataTable();
            List<string> lstype = new List<string>();
            List<string> lsmerch = new List<string>();

            foreach (var item in chkfactory.CheckedItems)
            {
                lstype.Add(item.ToString());
                //str = str + "," + item.ToString();
            }
            foreach (var item1 in chkmerchreport.CheckedItems)
            {

                lsmerch.Add(item1.ToString());
                //str = str + "," + item.ToString();
            }
            if (lstype.Count() > 0)
            {
                for (int x = 0; x < lstype.Count(); x++)
                {
                    DataView dv11 = new DataView();
                    dv11 = process.DefaultView;
                    dv11.RowFilter = "factoryname= '" + lstype[x].ToString() + "'";
                    dt = dv11.ToTable();
                    newdt1.Merge(dt);
                }
                dt = newdt1;
                process = dt;
            }
            if (lsmerch.Count() > 0)
            {
                for (int x = 0; x < lsmerch.Count(); x++)
                {
                    DataView dv11 = new DataView();
                    dv11 = process.DefaultView;
                    dv11.RowFilter = "username= '" + lsmerch[x].ToString() + "'";
                    dt = dv11.ToTable();
                    newdt2.Merge(dt);
                }
                dt = newdt2;

            }

            LBLTTLSMPLE.Text = "TOTAL : " + dt.Rows.Count.ToString();
            dtprint = dt;
            GVSAMPLEMAKERDATEWISEREPORT.DataSource = dt;
            Common.gridcolor2(GVSAMPLEMAKERDATEWISEREPORT);

            if (rbtmerch.Checked == true)
            {
                process1 = baltr.getsamplesummary("getsamplemakerwisereportbyuserwise", _from, _to);

            }
            if (rbtfcyname.Checked == true)
            {
                process1 = baltr.getsamplesummary("getsamplemakerwisereportbyfactorywise", _from, _to);

            }
            if (rbtsamplemakername.Checked == true)
            {
                process1 = baltr.getsamplesummary("getsamplemakerwisereportbysmplmakerewise", _from, _to);

            }
            dtprintsmplecnt = process1;
            gvsummary.DataSource = process1;
            Common.gridcolor2(gvsummary);
        }

        private void DDLMERCH_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlplanningmerch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox61_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlfactoryname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }
        private void histryofcomments(int _sampleid)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = txtcomment1.Text.Trim().ToUpper();

            string _header = "";
            string _status = "";
            string _placeby = "";
            _header = "DATE TIME :" + DateTime.Now + "\n";
            _placeby = "USERNAME : " + Common.Username1;

            _commentlist = _header + "\n" + _placeby + "\n" + txtcomment1.Text.Trim().ToUpper() + "\n\n";


            samplereason c = new samplereason()
            {
                sampleid = Convert.ToInt32(_sampleid),
                comment = _commentlist.ToUpper(),
                username = Common.Username1,
            };
            context.samplereasons.InsertOnSubmit(c);
            context.SubmitChanges();
            VIEWCOMMENTLIST(_sampleid);


        }
        private void VIEWCOMMENTLIST(int p)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            List<string> ls = new List<string>();
            txtcomment.Text = "";
            var getcomment = (from x in context.samplereasons
                              where x.sampleid == p
                              orderby x.id descending
                              select x).ToList();
            if (getcomment.Count() > 0)
            {
                for (int j = 0; j < getcomment.Count(); j++)
                {

                    _commentlist = "**************************************\n";
                    _commentlist += getcomment[j].comment;
                    _commentlist += "\n*************************************";
                    ls.Add(_commentlist);
                }
            }
            for (int j1 = 0; j1 < ls.Count(); j1++)
            {
                txtcomment.Text += ls[j1].ToString();
            }
        }
        private void button7_Click_1(object sender, EventArgs e)
        {
            if (txtcomment1.Text != "")
            {
                histryofcomments(Convert.ToInt32(lblsampleid_reason.Text));
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                bool _isfabric = false;
                if (CHKFABRIC.Checked == true) { _isfabric = true; }

                bool _istrims = false;
                if (CHKTRIMS.Checked == true) { _istrims = true; }

                balacc.UPDATEFABRICANDTRIMSAVAILABILITY("UPDATEFABRICANDTRIMSAVAILABILITY", _isfabric, _istrims, Convert.ToInt32(lblsampleid_reason.Text.Trim()), txtcomment1.Text.Trim());
                MessageBox.Show("Data Update Successfully..!");
                txtcomment.Text = "";
                pnlsamplereson.Visible = false;
                btnsearch.PerformClick();
            }
            else
            {
                MessageBox.Show("BLANK COMMENT NOT ALLOWED..!");
                txtcomment.Focus();
            }

        }

        private void button13_Click(object sender, EventArgs e)
        {
            pnlsamplereson.Visible = false;
        }

        private void GVSAMPLEMAKERDATEWISEREPORT_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.checklist_pomislist11("checkdevelopmentchartmessgereadornotbyuser", Convert.ToInt32(txtupdatesample.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                App_Code.erpdbDataContext context = new erpdbDataContext();

                samplehistryreporthandoverdirectly s = new samplehistryreporthandoverdirectly()
                {
                    comment = ddlsmplemakername.Text.Trim().ToUpper(),
                    datetime = DateTime.Now,
                    username = Common.Username1
                };
                context.samplehistryreporthandoverdirectlies.InsertOnSubmit(s);
                context.SubmitChanges();

                if (s.shid > 0)
                {
                    var get1 = (from x in context.sampleplanrequests
                                where x.sampleid == Convert.ToInt32(txtupdatesample.Text.Trim())
                                select x).ToList();

                    if (get1.Count() > 0)
                    {
                        foreach (sampleplanrequest sm in get1)
                        {
                            sm.status = "HANDOVER";
                            sm.samplemakername = ddlsmplemakername.Text.Trim().ToUpper();
                            sm.samplemakerintodate = DateTime.Now;
                            sm.samplemakersendtodate = DateTime.Now;
                            sm.handoverdate = DateTime.Now.ToString("dd/MMMM/yyyy");
                            context.SubmitChanges();
                        }

                    }

                }
                MessageBox.Show("update successfully");

            }
            else
            {
                MessageBox.Show("Already Handover...!");
            }

            BAL_samplereq balreq = new BAL_samplereq();
            DataTable dtreq = new DataTable();
            dtreq = balreq.getallsampleidbyregid1("HANDOVERBYSAMPLEID", Convert.ToInt32(txtupdatesample.Text.Trim()));
            GVHANDOVERCHAR.DataSource = dtreq;
            Common.gridcolor2(GVHANDOVERCHAR);

        }

        private void button15_Click(object sender, EventArgs e)
        {
            ////getdateonoutlookexpress();
            ////getexcell();
            //SaveFileDialog sfd = new SaveFileDialog();

            //sfd.Filter = "Excel Documents (*.xls)|*.xls";

            //sfd.FileName = "Handover.xls"; // Default File Name

            //if (sfd.ShowDialog() == DialogResult.OK)
            //{

            //    ToCsV11(GVSAMPLEMAKERDATEWISEREPORT, sfd.FileName);
            //    MessageBox.Show("Data Exported");
            //}
            if (DialogResult.Yes == MessageBox.Show("You want to Print SampleMakerWise ?", "Sample CHART?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();
                dtreport = null;
                BAL_booking bal = new BAL_booking();

                string _from = string.Empty;
                string _to = string.Empty;

                _from = (Convert.ToDateTime(ddsamplefrom1.Text).ToString("dd/MMMM/yyyy"));
                _to = (Convert.ToDateTime(ddlsmpto1.Text).ToString("dd/MMMM/yyyy"));

                dtreport = bal.GetSampleMakerBaseReportbyDuration("GetSampleMakerBaseReportbyDuration", _from, _to);

                if (dtreport.Rows.Count > 0)
                {
                    this.Enabled = true;
                    rptViewer r = new rptViewer();
                    r.View_Report_samplereport11("HandoverBaseSmpleReport - Copy", "", dtreport, "L");
                    r.Show();


                }

            }


        }

        private void txtupdatesample_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_samplereq balreq = new BAL_samplereq();
                DataTable dtreq = new DataTable();
                dtreq = balreq.getallsampleidbyregid1("HANDOVERBYSAMPLEID", Convert.ToInt32(txtupdatesample.Text.Trim()));
                GVHANDOVERCHAR.DataSource = dtreq;
                Common.gridcolor2(GVHANDOVERCHAR);

            }
        }

        private void rbtmerch_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtmerch.Checked == true)
            {
                button12.PerformClick();
            }
        }

        private void rbtfcyname_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtfcyname.Checked == true)
            {
                button12.PerformClick();
            }
        }

        private void rbtsamplemakername_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtsamplemakername.Checked == true)
            { button12.PerformClick(); }
        }

        private void tabPage18_Click(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            if (txtrepairreason.Text.Trim() != "")
            {
                var get1 = (from x in context.sampleplanrequests
                            where x.sampleid == Convert.ToInt32(txtupdatesample.Text.Trim())
                            select x).ToList();

                if (get1.Count() > 0)
                {
                    foreach (sampleplanrequest sm in get1)
                    {
                        sm.status = "REPAIR";
                        sm.remakseason = txtrepairreason.Text.Trim().ToUpper();
                        context.SubmitChanges();
                    }
                }
            }
            else { MessageBox.Show("BLANK REASON NOT ALLOWED...!", "REPAIR REASON", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvsmlereport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click1(object sender, EventArgs e)
        {
            //getdateonoutlookexpress();
            //getexcell();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsVplanning(gvcreatebomsampleplanning, sfd.FileName);
                MessageBox.Show("Data Exported");
            }

        }

        private void btnupdatebrandname_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            foreach (DataGridViewRow drplan in gvcreatebomsampleplanning.Rows)
            {
                var update = (from x in context.sampleplanrequests
                              where x.sampleid == Convert.ToInt32(drplan.Cells["sampleid"].Value.ToString())
                              select x).ToList();
                if (update.Count() > 0)
                {
                    foreach (App_Code.sampleplanrequest su in update)
                    {
                        su.buyername = drplan.Cells["brandname"].Value.ToString();
                        context.SubmitChanges();

                    }

                }
            }
        }

        private void gvplanninglist_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print SampleMakerWise AND Productwise ?", "Sample CHART?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();
                dtreport = null;
                BAL_booking bal = new BAL_booking();

                string _from = string.Empty;
                string _to = string.Empty;

                _from = (Convert.ToDateTime(ddsamplefrom1.Text).ToString("dd/MMMM/yyyy"));
                _to = (Convert.ToDateTime(ddlsmpto1.Text).ToString("dd/MMMM/yyyy"));

                dtreport = bal.GetSampleMakerBaseReportbyDuration("GetSampleMakerwise_Description", _from, _to);

                if (dtreport.Rows.Count > 0)
                {
                    this.Enabled = true;
                    rptViewer r = new rptViewer();
                    r.View_Report_samplereport11("HandoverBaseSmpleReport - Copy - Copy", "", dtreport, "L");
                    r.Show();


                }

            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            //if (DialogResult.Yes == MessageBox.Show("You want to Print Sample MIS Report?", "Sample MIS REPORT?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            //{
            //    this.Text = "     [Searching Please Wait...]    ";
            //    this.Enabled = false;
            //    System.Data.DataTable dtreport = new System.Data.DataTable();
            //    System.Data.DataSet dtreport1 = new System.Data.DataSet();
            //    System.Data.DataSet dtreport2 = new System.Data.DataSet();
            //    dtreport = null;
            //    BAL_booking bal = new BAL_booking();

            //    string _from = string.Empty;
            //    string _to = string.Empty;

            //    _from = (Convert.ToDateTime(ddsamplefrom1.Text).ToString("dd/MMMM/yyyy"));
            //    _to = (Convert.ToDateTime(ddlsmpto1.Text).ToString("dd/MMMM/yyyy"));

            //    dtreport = bal.GetSampleMakerBaseReportbyDuration("GetSampleChartSummary", _from, _to);
            //    dtreport1 = bal.GetSampleMakerBaseReportbyDuration1("getsamplemakerwisediscriptionreport", _from, _to);
            //    dtreport2 = bal.GetSampleMakerBaseReportbyDuration1("GetPatternmasterreport", _from, _to);

            //    if (dtreport.Rows.Count > 0)
            //    {
            //        this.Enabled = true;
            //        rptViewer r = new rptViewer();
            //        r.View_Report_samplereport111_1("HandoverBaseSmpleReport - Copy - Copy - Copy", "", dtreport, dtreport1, dtreport2, "L");
            //        r.Show();


            //    }

            //}


            this.Text = "     [Searching Please Wait...]    ";
            this.Enabled = false;
            System.Data.DataTable dtreport = new System.Data.DataTable();
            dtreport = null;
            BAL_booking bal = new BAL_booking();

            
            dtreport = bal.BalanceSampleList("BalanceSampleList");
            
            if (dtreport.Rows.Count > 0)
            {
                this.Enabled = true;
                rptViewer r = new rptViewer();
                r.View_Report_BalanceSampleList("BalanceSampleList", "", dtreport, "L");
                r.Show();


            }

        }

        private void button19_Click(object sender, EventArgs e)
        {
            this.Text = "     [Searching Please Wait...]    ";
            this.Enabled = false;
            System.Data.DataTable dtreport1 = new System.Data.DataTable();

            System.Data.DataTable dtreport2 = new System.Data.DataTable();
            System.Data.DataTable dtreport3 = new System.Data.DataTable();
            System.Data.DataTable dtreport4 = new System.Data.DataTable();
            System.Data.DataTable dtreport5 = new System.Data.DataTable();
            System.Data.DataTable dtreport6 = new System.Data.DataTable();
            dtreport1 = null; dtreport2 = null; dtreport3 = null; dtreport5 = null; dtreport6 = null;
             BAL_booking bal = new BAL_booking();

            string _from = string.Empty;
            
            _from = (Convert.ToDateTime(ddsamplefrom1.Text).ToString("dd MMMM yyyy"));

            dtreport1 = bal.GetSampleMakerBaseReportbyDuration("GetSampleMISREport1", _from, _from);
            dtreport2 = bal.GetSampleMakerBaseReportbyDuration("GetSampleMISReport4", _from, _from);
            dtreport3 = bal.GetSampleMakerBaseReportbyDuration("GetSampleMISReport3", _from, _from);
            dtreport4 = bal.GetSampleMakerBaseReportbyDuration("GetSampleMISReport6", _from, _from);
            dtreport5 = bal.GetSampleMakerBaseReportbyDuration("GetSampleMISReport5", _from, _from);
            dtreport6 = bal.GetSampleMakerBaseReportbyDuration("GetSampleMISReport2", _from, _from);

            if (dtreport1.Rows.Count > 0)
            {
                this.Enabled = true;
                rptViewer r = new rptViewer();
                r.View_Report_samplereport11111("HandoverBaseSmpleReport - Copy - Copy - Copy", "", dtreport1, dtreport2, dtreport3, dtreport4, dtreport5, dtreport6,"L");
                r.Show();
                
            }


        }

        private void gvplanninglist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void txtmastersampleid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                if (e.KeyCode == Keys.Enter)
                {
                    dt = bal.SAMPLEREPORTselectallwithouthandoverBYID("SAMPLEREPORTselectallwithouthandoverBYID", Convert.ToInt32(txtmastersampleid.Text.Trim()));
                    gvcreatebomsampleplanning.DataSource = dt;
                }
            }

        }
    }
}

