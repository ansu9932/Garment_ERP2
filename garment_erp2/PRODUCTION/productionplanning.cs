using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Mail;
using System.IO;
using garment_erp2.App_Code;

namespace garment_erp2.PRODUCTION
{
    public partial class productionplanning : Form
    {
        DataTable dtview = new DataTable();
        DataTable dtmain = new DataTable();
        DataTable dtmerge_exportexcell = new DataTable();
        DateTimePicker dtpTgtDate;
        DateTimePicker dtpTgtDate1;

        DateTimePicker dtpTgtDate_ex;
        DateTimePicker dtpTgtDate1_ex;
        List<string> lscopy = new List<string>();
        List<string> lspast = new List<string>();
        List<string> lswid = new List<string>();
        DataTable ALL = new DataTable();
        DataTable _execution = new DataTable();
        public string _Mode = string.Empty;
        public productionplanning()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void histryofcomments_POST(string _PONO, Int32 _bookno, string _shipmode)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.getpolistbypoid1("updateshipmode", _bookno, _shipmode);
            //histryofcomments_POST("9431");


            string _commentlist = _shipmode;

            string _header = "";
            string _status = "";
            string _placeby = "";
            string _pono = "";

            _header = "DATE TIME :" + DateTime.Now + "\n";
            _status = "SHIP MODE: " + _shipmode.ToUpper();
            _placeby = "USERNAME : " + Common.Username1;
            _pono = "PONO : " + _PONO.ToUpper();

            _commentlist = _header + "\n" + _pono + "\n" + _status + "\n" + _placeby + "\n\n";

            App_Code.productioncommentdetail c = new garment_erp2.App_Code.productioncommentdetail()
            {
                comment = _commentlist.Trim().ToUpper(),
                pono = _PONO.ToUpper(),

            };
            context.productioncommentdetails.InsertOnSubmit(c);
            context.SubmitChanges();
            if (c.pohisid > 0)
            {
                MessageBox.Show("DATA UPDATE SUCCESSFULLY");
            }
        }
        private void productionplanning_Load(object sender, EventArgs e)
        {
            
            Control_disable();
            bind_merch();
            bind_brandname();
            bind_deleverywise();
            //bind_podetails();
            bind_viewlist();
            bind_brandname_master();
            bind_MERCHANT_master();
            bind_SEASON_master();
            bind_planningfactorylist();
            bind_master_month();
            BIND_WEEKLYPLANLIST();

            //groupBox2.Text = "SELECT";
            this.WindowState = FormWindowState.Maximized;
            dtpTgtDate = new DateTimePicker();
            dtpTgtDate.Format = DateTimePickerFormat.Short;
            dtpTgtDate.Visible = false;
            dtpTgtDate.Width = 100;
            dtpTgtDate1 = new DateTimePicker();
            dtpTgtDate1.Format = DateTimePickerFormat.Short;
            dtpTgtDate1.Visible = false;
            dtpTgtDate1.Width = 100;
            dtpTgtDate.ValueChanged += this.dtpTgtDate_ValueChanged;
            dtpTgtDate1.ValueChanged += this.dtpTgtDate1_ValueChanged;


            dtpTgtDate_ex = new DateTimePicker();
            dtpTgtDate_ex.Format = DateTimePickerFormat.Short;
            dtpTgtDate_ex.Visible = false;
            dtpTgtDate_ex.Width = 100;
            dtpTgtDate1_ex = new DateTimePicker();
            dtpTgtDate1_ex.Format = DateTimePickerFormat.Short;
            dtpTgtDate1_ex.Visible = false;
            dtpTgtDate1_ex.Width = 100;

            //gvviewlist.Controls.Add(dtpTgtDate_ex);
            //gvviewlist.Controls.Add(dtpTgtDate1_ex);
            //dtpTgtDate_ex.ValueChanged += this.dtpTgtDate_ex_ValueChanged;
            //dtpTgtDate1_ex.ValueChanged += this.dtpTgtDate1_ex_ValueChanged;
            //gvviewlist.CellBeginEdit += this.gvviewlist_CellBeginEdit;
            //gvviewlist.CellEndEdit += this.gvviewlist_CellEndEdit;


            GETUNFREEZPOLIST();
            bind_factoryline();
            BIND_POSTATUS();

            if (_Mode == "ORDERVIEW")
            {
                tabControl1.TabPages.Remove(tabPage1);
                tabControl1.TabPages.Remove(tabPage3);
                this.Text = "ORDER VIEW";
                //    tabControl1.TabPages.Remove(TBPRODUCTIONPLANNER);
            }
            if (_Mode == "CREATE PLANNING")
            {
                tabControl1.TabPages.Remove(tabPage2);
                tabControl1.TabPages.Remove(tabPage3);
                this.Text = "ORDER VIEW";
                //    tabControl1.TabPages.Remove(TBPRODUCTIONPLANNER);
            }

        }

        private void bind_factoryline()
        {

            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = bal.GETBRANDNAME_PRODUCTION("getfactorline_planned");
            //if (dt.Rows.Count > 0)
            //{
            //    ddlfcyname_executionline.DataSource = dt;
            //    ddlfcyname_executionline.DisplayMember = "FACTORY LINE";
            //    ddlfcyname_executionline.ValueMember = "FCYLINEID";



            //}
        }

        private void bind_planningfactorylist()
        {
            //cmbplnfactoryname
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            dt = null;
            //getfactorylist
            dt = bal.GETBRANDNAME_PRODUCTION("getfactorline");
            dt1 = balacc.checklist_pomislist("getfactorline");
            dt2 = bal.GETBRANDNAME_PRODUCTION("getfactorline");
            dt3 = bal.GETBRANDNAME_PRODUCTION("getfactorline");
            if (dt.Rows.Count > 0)
            {
                cmbplnfactoryname.DataSource = dt;
                cmbplnfactoryname.DisplayMember = "factoryname";
                cmbplnfactoryname.ValueMember = "fcyid";


            }
            if (dt3.Rows.Count > 0)
            {
                cmbchangefactory_planning.DataSource = dt;
                cmbchangefactory_planning.DisplayMember = "factoryname";
                cmbchangefactory_planning.ValueMember = "fcyid";

            }
            if (dt1.Rows.Count > 0)
            {
                cmbfcyname.DataSource = dt1;
                cmbfcyname.DisplayMember = "factoryname";
                cmbfcyname.ValueMember = "fcyid";
            }
            if (dt2.Rows.Count > 0)
            {

                cmbfcyname_plnning.DataSource = dt2;
                cmbfcyname_plnning.DisplayMember = "factoryname";
                cmbfcyname_plnning.ValueMember = "fcyid";

            }
        }

        private void BIND_POSTATUS()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.BIND_POSTATUS("BIND_POSTATUS");
            if (dt.Rows.Count > 0)
            {
                //cmbweeklyplandate.DataSource = dt;
                //cmbweeklyplandate.DisplayMember = "STATUS";
                //cmbweeklyplandate.ValueMember = "STATUS";
                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chkpostatuslist.Items.Add(dt.Rows[k]["STATUS"].ToString().ToUpper());
                    chkplanningpostatus.Items.Add(dt.Rows[k]["STATUS"].ToString().ToUpper());
                }
            }
        }

        private void BIND_WEEKLYPLANLIST()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GETBRANDNAME_PRODUCTION("GETWEEKLYPLANLIST");
            if (dt.Rows.Count > 0)
            {
                cmbweeklyplandate.DataSource = dt;
                cmbweeklyplandate.DisplayMember = "WK PL";
                cmbweeklyplandate.ValueMember = "wid";


            }
        }


        private void bind_MERCHANT_master()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();



            dt = bal.GETBRANDNAME_PRODUCTION("getallMERCH");

            if (dt.Rows.Count > 0)
            {

                //ddlmastermerchant.DataSource = dt;
                //ddlmastermerchant.DisplayMember = "MERCHANTNAME";
                //ddlmastermerchant.ValueMember = "MERCHANTNAME";

                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chkmerchlist.Items.Add(dt.Rows[k]["MERCHANTNAME"].ToString().ToUpper());

                    chkmerchlist_planning.Items.Add(dt.Rows[k]["MERCHANTNAME"].ToString().ToUpper());
                }

            }
        }
        private void bind_SEASON_master()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();

            dt = bal.GETBRANDNAME_PRODUCTION("getallSEASON");

            if (dt.Rows.Count > 0)
            {
                //ddlmastersearson.DataSource = dt;
                //ddlmastersearson.DisplayMember = "SEASON";
                //ddlmastersearson.ValueMember = "SEASON";

                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chkmasterseason.Items.Add(dt.Rows[k]["SEASON"].ToString().ToUpper());

                    chkmasterseason_planning.Items.Add(dt.Rows[k]["SEASON"].ToString().ToUpper());
                }
            }
        }
        private void bind_brandname_master()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();


            dt = bal.GETBRANDNAME_PRODUCTION("getallbrandname");

            if (dt.Rows.Count > 0)
            {
                //ddlmasterbrandname.DataSource = dt;
                //ddlmasterbrandname.DisplayMember = "brandname";
                //ddlmasterbrandname.ValueMember = "brandname";

                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    chkbrandlist.Items.Add(dt.Rows[k]["brandname"].ToString().ToUpper());

                    chkbrandlist_planning.Items.Add(dt.Rows[k]["brandname"].ToString().ToUpper());
                }
            }
        }
        private void bind_brandname()
        {
            //DataTable dt = new DataTable();
            //dt = null;
            //BAL_booking bal = new BAL_booking();
            //dt = bal.GETALL("getbrandnamebymerch");
            //if (dt.Rows.Count > 0)
            //{
            //    ddlbrandname.DataSource = dt;
            //    ddlbrandname.DisplayMember = "brandname";
            //    ddlbrandname.ValueMember = "brandname";



            //}
        }

        private void Control_disable()
        {
            //ddlmerch.Enabled = false;
            //ddlseason.Enabled = false;
            ddlselectmonth.Enabled = false;
            ddlweekly.Enabled = false;
            //ddlbrandname.Enabled = false;
            dptfrom.Enabled = false;
            dptto.Enabled = false;

            dtpmasterfrom.Enabled = false;
            dtpmasterto.Enabled = false;
            ddlmasterselectmonth.Enabled = false;
            ddlmasterweek.Enabled = false;
            ddlmasteryear.Enabled = true;
        }

        private void bind_deleverywise()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.GETPRODUCTION_MONTH("GETMONTHANDYEAR_ISPLLANING_NO");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string date = Convert.ToString((dt.Rows[i][0].ToString()));
                    ddlselectmonth.Items.Add(date);
                }
                ddlselectmonth.SelectedIndex = 0;
            }
        }
        private void bind_master_month()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.GETPRODUCTION_MONTH("GETMONTHANDYEAR_ISPLLANING");

            if (dt.Rows.Count > 0)
            {
                ddlmasterselectmonth.DataSource = dt;
                ddlmasterselectmonth.DisplayMember = "MONTH/YEAR";
                ddlmasterselectmonth.ValueMember = "monthnumber";
            }
        }

        private void bind_merch()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = bal.Getpodetails("bindallmerch");
            //if (dt.Rows.Count > 0)
            //{
            //    ddlmerch.DataSource = dt;
            //    ddlmerch.DisplayMember = "username";
            //    ddlmerch.ValueMember = "username";

            //    //ddlmastermerchant.DataSource = dt;
            //    //ddlmastermerchant.DisplayMember = "username";
            //    //ddlmastermerchant.ValueMember = "username";


            //}

        }

        private void bind_podetails()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvpomasterchart.DataSource = dt;
            dt = bal.GETALL("getpodetails");

            if (dt.Rows.Count > 0)
            {
                gvpomasterchart.DataSource = dt;
                dtmain = dt;
                Common.gridcolor1(gvpomasterchart);
            }

        }
        private void bind_viewlist()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //gvviewlist.Columns.Clear();
            //gvviewlist.DataSource = dt;
            //dt = bal.GetCategorylistbypocontrolchartlist("GETWKLISTCHART");

            //gvviewlist.DataSource = dt;
            //Common.gridcolor2(gvviewlist);

            //DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            //gvviewlist.Columns.Add(btn);
            //btn.HeaderText = "WK LIST Details";
            //btn.Text = "Click Me";
            //btn.Name = "btnshowdetails";
            //btn.UseColumnTextForButtonValue = true;


            //DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            //gvviewlist.Columns.Add(btn1);
            //btn1.HeaderText = "CLOSING WEEK";
            //btn1.Text = "CLOSED";
            //btn1.Name = "btnclosedweek";
            //btn1.UseColumnTextForButtonValue = true;

            //DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

            //gvviewlist.Columns.Add(btn11);
            //btn11.HeaderText = "REPORT";
            //btn11.Text = "REPORT";
            //btn11.Name = "btnweekreport";
            //btn11.UseColumnTextForButtonValue = true;

            //dt = bal.SUMMARYREPORT("getviewproductlist");
            //if (dt.Rows.Count > 0)
            //{
            //    //lblproductionlist.Text = dt.Rows[0]["planningdatefromandto"].ToString();
            //    gvviewlist.DataSource = dt;
            //    //gvviewlist.Columns[0].Visible = false;
            //    gvviewlist.Columns["poid"].Visible = false;
            //    //gvviewlist.Columns["planningdatefromandto"].Visible = false;

            //    //gvviewlist.Columns["fb"].Visible = false;
            //    //gvviewlist.Columns["pk"].Visible = false;
            //    //gvviewlist.Columns["sw"].Visible = false;
            //    gvviewlist.Columns["PO NO"].Width = 30;
            //    gvviewlist.Columns["STATUS"].Width = 50;
            //    gvviewlist.Columns["TTL FB"].Width = 30;
            //    gvviewlist.Columns["TTL SW"].Width = 30;
            //    gvviewlist.Columns["TTL PK"].Width = 30;
            //    gvviewlist.Columns["SAMPLE STATUS"].Width = 300;
            //    gvviewlist.Columns["CUT PKT"].Width = 35;
            //    gvviewlist.Columns["ET NO"].Width = 35;
            //    gvviewlist.Columns["ETF NO"].Width = 50;
            //    gvviewlist.Columns["CM VAL"].Width = 30;
            //    gvviewlist.Columns["HITID"].Width = 35;
            //    gvviewlist.Columns["POQTY"].Width = 40;
            //    gvviewlist.Columns["TOTAL CUT PKT"].Width = 40;
            //    gvviewlist.Columns["SEAM"].Width = 40;
            //    gvviewlist.Columns["Front Pocket"].Width = 40;
            //    gvviewlist.Columns["BOOK NO"].Width = 40;
            //    gvviewlist.Columns["FCY NAME"].Width = 40;
            //    gvviewlist.Columns["MERCHNAME"].Width = 70;

            //    Common.gridcolor2(gvviewlist);

            //}

        }

        private void chkmer_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkmer.Checked == true)
            //{
            //    ddlmerch.Enabled = true; ddlmerch.Focus();
            //}
            //else if (chkmer.Checked == false)
            //{
            //    ddlmerch.Enabled = false;
            //}
        }

        private void chkbrnd_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkbrnd.Checked == true)
            //{
            //    ddlbrandname.Enabled = true; ddlbrandname.Focus();
            //}
            //else if (chkbrnd.Checked == false)
            //{
            //    ddlbrandname.Enabled = false;
            //}
        }

        private void chksn_CheckedChanged(object sender, EventArgs e)
        {
            //if (chksn.Checked == true)
            //{
            //    ddlseason.Enabled = true; ddlseason.Focus();
            //}
            //else if (chksn.Checked == false)
            //{
            //    ddlseason.Enabled = false;
            //}
        }

        private void chkmonth_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmonth.Checked == true)
            {
                ddlselectmonth.Enabled = true; ddlselectmonth.Focus();
            }
            else if (chkmonth.Checked == false)
            {
                ddlselectmonth.Enabled = false;
                ddlweekly.Text = ""; ddlweekly.Enabled = false;

            }
        }

        private void chkwk_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkpln_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void gvpomasterchart_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvpomasterchart_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvpomasterchart.Rows[e.RowIndex];


            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            {
                gvpomasterchart.Rows[e.RowIndex].Cells["status"].Style.BackColor = Color.Red;

            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "ISSUED")
            {
                gvpomasterchart.Rows[e.RowIndex].Cells["status"].Style.BackColor = Color.Green;
            }
            //if (tblrow.Cells["fb"].Value.ToString().ToUpper() == "YES")
            //{
            //    gvpomasterchart.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Pink;
            //}
            //if (tblrow.Cells["SW"].Value.ToString().ToUpper() == "YES")
            //{
            //    gvpomasterchart.Rows[e.RowIndex].Cells["TTL SW"].Style.BackColor = Color.Pink;
            //}
            //if (tblrow.Cells["PK"].Value.ToString().ToUpper() == "YES")
            //{
            //    gvpomasterchart.Rows[e.RowIndex].Cells["TTL PK"].Style.BackColor = Color.Pink;
            //}

            gvpomasterchart.Rows[e.RowIndex].Cells["MERCHNAME"].Style.BackColor = Color.BurlyWood;

        }
        private void ddlselectmonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlweekly.Enabled = false;
            if (chkmonth.Checked == true)
            {
                if (ddlselectmonth.Text != "")
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();

                    string date = Convert.ToString((ddlselectmonth.Text));
                    //cmbdeleverywise.Items.Add(date);

                    dt = bal.GETWKPLLISTBYMONTHANDYEAR("GETWKPLLISTBYMONTHANDYEAR", date);
                    if (dt.Rows.Count > 0)
                    {
                        ddlweekly.Enabled = true;
                        ddlweekly.DataSource = dt;
                        ddlweekly.DisplayMember = "WK PL";
                        ddlweekly.ValueMember = "wid";

                        //for (int i = 0; i < dt.Rows.Count; i++)
                        //{
                        //    string date1 = Convert.ToString((dt.Rows[i][0].ToString()));

                        //    ddlweekly.Items.Add((date1));
                        //}
                    }
                }
            }
            btnsearch1.PerformClick();
        }

        private void ddlmerch_SelectedIndexChanged(object sender, EventArgs e)
        {

            //if (ddlmerch.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    bind_brandname((ddlmerch.Text.ToString()));
            //    btnsearch1.PerformClick();
            //}
        }

        private void bind_brandname(string _merch)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();


            //dt = bal.SUMMARYREPORT_waist("getbrandnamebymerch", _merch);
            //if (dt.Rows.Count > 0)
            //{
            //    ddlbrandname.DataSource = dt;
            //    ddlbrandname.DisplayMember = "brandname";
            //    ddlbrandname.ValueMember = "brandname";
            //}
            //else
            //{
            //    MessageBox.Show("DATA NOT FOUND!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void btnsearch1_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dtsummary = new DataTable();
            gvpomasterchart.DataSource = null;
            dt = bal.GETBRANDNAME_PRODUCTION("getpolist_unplanned");
            dtsummary = bal.GETBRANDNAME_PRODUCTION("searchsummary_createplanning");

            if (rbtplandate.Checked == true)
            {
                dt = bal.getpolistby_unplannedbysearch("getpolistby_unplannedbysearch_plandatewise", Convert.ToDateTime(dptfrom.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dptto.Text.Trim()).ToString("dd/MMM/yyyy"));
                dtsummary = bal.polistbrifdetails_COLORWISE("searchsummary_createplanningplanningdatewise", Convert.ToDateTime(dptfrom.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dptto.Text.Trim()).ToString("dd/MMM/yyyy"));

            }

            //if (chkmer.Checked == true)
            //{
            //    DataView dvmer = new DataView();
            //    dvmer = dt.DefaultView;
            //    dvmer.RowFilter = "MERCHNAME= '" + Convert.ToString(ddlmerch.Text.ToString()) + "'";
            //    dt = dvmer.ToTable();

            //    DataView dvmer1 = new DataView();
            //    dvmer1 = dtsummary.DefaultView;
            //    dvmer1.RowFilter = "MERCHNAME= '" + Convert.ToString(ddlmerch.Text.ToString()) + "'";
            //    dtsummary = dvmer1.ToTable();

            //}
            //if (chkbrnd.Checked == true)
            //{
            //    DataView dvbrnd = new DataView();
            //    dvbrnd = dt.DefaultView;
            //    dvbrnd.RowFilter = "brandname= '" + Convert.ToString(ddlbrandname.Text.Trim().ToString()) + "'";
            //    dt = dvbrnd.ToTable();

            //    DataView dvbrnd1 = new DataView();
            //    dvbrnd1 = dtsummary.DefaultView;
            //    dvbrnd1.RowFilter = "brandname= '" + Convert.ToString(ddlbrandname.Text.Trim().ToString()) + "'";
            //    dtsummary = dvbrnd1.ToTable();


            //}
            //if (chksn.Checked == true)
            //{
            //    DataView dvseason = new DataView();
            //    dvseason = dt.DefaultView;
            //    dvseason.RowFilter = "season= '" + (ddlseason.Text.Trim().ToString()) + "'";
            //    dt = dvseason.ToTable();

            //    DataView dvseason1 = new DataView();
            //    dvseason = dtsummary.DefaultView;
            //    dvseason.RowFilter = "season= '" + (ddlseason.Text.Trim().ToString()) + "'";
            //    dtsummary = dvseason.ToTable();
            //}
            if (chkmonth.Checked == true)
            {
                DataView dvmonth = new DataView();
                dvmonth = dt.DefaultView;
                dvmonth.RowFilter = "MONTH_YEAR= '" + (ddlselectmonth.Text.Trim().ToString()) + "'";
                dt = dvmonth.ToTable();

                DataView dvmonth1 = new DataView();
                dvmonth1 = dtsummary.DefaultView;
                dvmonth1.RowFilter = "MONTH_YEAR= '" + (ddlselectmonth.Text.Trim().ToString()) + "'";
                dtsummary = dvmonth1.ToTable();

            }
            if (CHKCREATEPLANNING_WEEK.Checked == true)
            {
                DataView dvmonth = new DataView();
                dvmonth = dt.DefaultView;
                dvmonth.RowFilter = "WK_PL= '" + (ddlweekly.Text.Trim().ToString()) + "'";
                dt = dvmonth.ToTable();

                DataView dvmonth11 = new DataView();
                dvmonth11 = dtsummary.DefaultView;
                dvmonth11.RowFilter = "WK_PL= '" + (ddlweekly.Text.Trim().ToString()) + "'";
                dtsummary = dvmonth11.ToTable();

            }

            if (chkplanningfcy.Checked == true)
            {
                DataView dvmonth1 = new DataView();
                dvmonth1 = dt.DefaultView;
                dvmonth1.RowFilter = "FCY_NAME= '" + (cmbfcyname_plnning.Text.Trim().ToString()) + "'";
                dt = dvmonth1.ToTable();

                DataView dvmonth111 = new DataView();
                dvmonth111 = dtsummary.DefaultView;
                dvmonth111.RowFilter = "FCY_NAME= '" + (cmbfcyname_plnning.Text.Trim().ToString()) + "'";
                dtsummary = dvmonth111.ToTable();

            }

            DataTable newdt3_pl = new DataTable();
            DataTable newdt31_pl = new DataTable();
            newdt3_pl = dt;
            List<string> lsstatus_pl = new List<string>();

            foreach (var item in chkplanningpostatus.CheckedItems)
            {
                lsstatus_pl.Add(item.ToString());

            }
            if (lsstatus_pl.Count() > 0)
            {
                for (int x = 0; x < lsstatus_pl.Count(); x++)
                {
                    DataView dv111 = new DataView();
                    dv111 = newdt3_pl.DefaultView;
                    dv111.RowFilter = "STATUS= '" + lsstatus_pl[x].ToString().ToUpper() + "'";
                    dt = dv111.ToTable();
                    newdt31_pl.Merge(dt);
                }
                dt = newdt31_pl;
            }

            DataTable newdt3_pl_brd = new DataTable();
            DataTable newdt31_pl_brd = new DataTable();
            newdt3_pl_brd = dt;

            List<string> lsstatus_pl_brd = new List<string>();

            foreach (var item in chkbrandlist_planning.CheckedItems)
            {
                lsstatus_pl_brd.Add(item.ToString());

            }
            if (lsstatus_pl_brd.Count() > 0)
            {
                for (int x = 0; x < lsstatus_pl_brd.Count(); x++)
                {
                    DataView dv111 = new DataView();
                    dv111 = newdt3_pl_brd.DefaultView;
                    dv111.RowFilter = "brandname= '" + lsstatus_pl_brd[x].ToString().ToUpper() + "'";
                    dt = dv111.ToTable();
                    newdt31_pl_brd.Merge(dt);
                }
                dt = newdt31_pl_brd;
            }

            gvpomasterchart.DataSource = dt;


            //chkmerchlist_planning

            DataTable newdt3_pl_merch = new DataTable();
            DataTable newdt31_pl_merch = new DataTable();
            newdt3_pl_merch = dt;
            List<string> lsstatus_pl_merch = new List<string>();

            foreach (var item in chkmerchlist_planning.CheckedItems)
            {
                lsstatus_pl_merch.Add(item.ToString());

            }
            if (lsstatus_pl_merch.Count() > 0)
            {
                for (int x = 0; x < lsstatus_pl_merch.Count(); x++)
                {
                    DataView dv111 = new DataView();
                    dv111 = newdt3_pl_merch.DefaultView;
                    dv111.RowFilter = "MERCHNAME= '" + lsstatus_pl_merch[x].ToString().ToUpper() + "'";
                    dt = dv111.ToTable();
                    newdt31_pl_merch.Merge(dt);
                }
                dt = newdt31_pl_merch;
            }



            DataTable newdt3_pl_season = new DataTable();
            DataTable newdt31_pl_season = new DataTable();
            newdt3_pl_season = dt;
            List<string> lsstatus_pl_season = new List<string>();

            foreach (var item in chkmasterseason_planning.CheckedItems)
            {
                lsstatus_pl_season.Add(item.ToString());

            }
            if (lsstatus_pl_season.Count() > 0)
            {
                for (int x = 0; x < lsstatus_pl_season.Count(); x++)
                {
                    DataView dv111 = new DataView();
                    dv111 = newdt31_pl_season.DefaultView;
                    dv111.RowFilter = "season= '" + lsstatus_pl_season[x].ToString().ToUpper() + "'";
                    dt = dv111.ToTable();
                    newdt31_pl_season.Merge(dt);
                }
                dt = newdt31_pl_season;
            }

            gvpomasterchart.DataSource = dt;


            int SUMM1 = 0;
            DataRow dr1 = dt.NewRow();

            dr1[gvpomasterchart.Columns["POQTY"].Index - 1] = "TOTAL";

            for (int m111 = 0; m111 < dt.Rows.Count; m111++)
            {
                Int32 _poqty = 0;
                if (dt.Rows[m111]["POQTY"].ToString() != "")
                {
                    _poqty = Convert.ToInt32(dt.Rows[m111]["POQTY"].ToString());
                }
                SUMM1 = SUMM1 + Convert.ToInt32(_poqty);

            }
            dt.Rows.Add(dr1);
            dr1[gvpomasterchart.Columns["POQTY"].Index] = SUMM1;


            //int SUMM = 0;
            //DataRow dr = dtsummary.NewRow();
            //dr[1] = "TOTAL";

            //for (int m11 = 0; m11 < dtsummary.Rows.Count; m11++)
            //{
            //    if (dtsummary.Rows[m11]["TOTAL QTY"].ToString() != "")
            //    {
            //        SUMM = SUMM + Convert.ToInt32(dtsummary.Rows[m11]["TOTAL QTY"].ToString());
            //    }
            //}
            //dtsummary.Rows.Add(dr);
            //dr[2] = SUMM;

            if (dtsummary.Rows.Count > 0)
            {
                gvsummaryreport.DataSource = dtsummary;
                Common.gridcolor2(gvsummaryreport);

                gvsummaryreport.Columns["WK_PL"].Visible = false;
                pnlsummarymaster_planning.Visible = true;
                pnlsummarymaster_planning.BringToFront();
            }
            gvpomasterchart.DataSource = dt;
            Common.gridcolor1(gvpomasterchart);
            gvpomasterchart.Columns["PONO"].Width = 30;
            gvpomasterchart.Columns["CUT PKT"].Width = 35;
            gvpomasterchart.Columns["ET NO"].Width = 35;
            gvpomasterchart.Columns["ETF NO"].Width = 50;
            gvpomasterchart.Columns["CM VAL"].Width = 30;
            gvpomasterchart.Columns["POQTY"].Width = 40;
            gvpomasterchart.Columns["TOTAL CUT PKT"].Width = 40;
            gvpomasterchart.Columns["SEAM"].Width = 40;
            gvpomasterchart.Columns["Front Pocket"].Width = 40;
            gvpomasterchart.Columns["BOOK NO"].Width = 40;
            gvpomasterchart.Columns["FCY_NAME"].Width = 40;
            gvpomasterchart.Columns["MERCHNAME"].Width = 70;
            gvpomasterchart.Columns["hitid"].Visible = false;
            gvpomasterchart.Columns["poid"].Visible = false;
            gvpomasterchart.Columns["HITID"].Width = 35;

        }

        private void ddlbrandname_SelectedIndexChanged(object sender, EventArgs e)
        {

            //if (ddlbrandname.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    bind_season((ddlbrandname.SelectedValue.ToString()));
            //    btnsearch1.PerformClick();
            //}

        }

        private void bind_season(string p)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();


            //dt = bal.SUMMARYREPORT_waist("getsearbybrandwise", p.Trim());
            //if (dt.Rows.Count > 0)
            //{
            //    ddlseason.DataSource = dt;
            //    ddlseason.DisplayMember = "season";
            //    ddlseason.ValueMember = "season";
            //}
            //else
            //{
            //    MessageBox.Show("DATA NOT FOUND!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void gvpomasterchart_KeyDown(object sender, KeyEventArgs e)
        {
            //try
            //{
            //    if (e.Modifiers == System.Windows.Forms.Keys.Control)
            //    {
            //        switch (e.KeyCode)
            //        {
            //            case System.Windows.Forms.Keys.F1:
            //                selectegridrow("EURO");
            //                break;

            //            case System.Windows.Forms.Keys.F2:
            //                selectegridrow("UGF");
            //                break;

            //            case System.Windows.Forms.Keys.F3:
            //                selectegridrow("INDIA");
            //                break;



            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
        }


        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void gvviewlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }



        private void gvpomasterchart_MouseClick(object sender, MouseEventArgs e)
        {

            if (e.Button == MouseButtons.Right)
            {

                //_lpono = gvpomasterchart[e.ColumnIndex, e.RowIndex].Value.ToString();

                gvpomasterchart.ContextMenuStrip = contextMenuStrip1;

            }
        }
        public void updateplanning_NEWPLANDATE(string _fcyname, string _NEWPLNDATE)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //if (gvpomasterchart.SelectedRows.Count > 0)
            //{
            //    for (int k = 0; k < gvpomasterchart.SelectedRows.Count; k++)
            //    {
            //        int selectedIndex = gvpomasterchart.SelectedRows[k].Index;
            //        int rowID = int.Parse(gvpomasterchart.Rows[selectedIndex].Cells["poid"].Value.ToString());
            //        int _hid = int.Parse(gvpomasterchart.Rows[selectedIndex].Cells["hitid"].Value.ToString());
            //        int _poqty = Convert.ToInt32(gvpomasterchart.Rows[selectedIndex].Cells["POQTY"].Value.ToString().Trim());
            //        Int32 _chkplnqty = 0;

            //        var chkpoqty = (from x1 in context.poplandetails
            //                        where x1.hitid == _hid
            //                        select x1).ToList();
            //        if (chkpoqty.Count() > 0)
            //        {
            //            _chkplnqty = Convert.ToInt32(chkpoqty[0].qty) - Convert.ToInt32(chkpoqty[0].plnqty);

            //            if (_poqty <= _chkplnqty)
            //            {

            //                BAL_booking bal = new BAL_booking();
            //                DataTable dt = new DataTable();


            //                App_Code.productionplanningdetail p = new garment_erp2.App_Code.productionplanningdetail()
            //                {
            //                    datetime = DateTime.Now,
            //                    isactive = true,
            //                    poid = rowID,
            //                    planningid = 0,
            //                    username = Common.Username1,
            //                    planningdatefromandto = _NEWPLNDATE.Trim(),
            //                    plannedfactoryname = _fcyname,
            //                    plnqty = _poqty,
            //                    achiveqty = 0,
            //                    wid = Convert.ToInt32(cmbweeklyplandate.SelectedValue.ToString()),
            //                    isproductionactive = "yes",

            //                };
            //                context.productionplanningdetails.InsertOnSubmit(p);
            //                context.SubmitChanges();

            //                var updateplnqty = (from x in context.poplandetails
            //                                    where x.hitid == _hid
            //                                    select x).ToList();
            //                if (updateplnqty.Count() > 0)
            //                {
            //                    foreach (poplandetail p1 in updateplnqty)
            //                    {
            //                        p1.plnqty = p1.plnqty + _poqty;
            //                        context.SubmitChanges();

            //                    }
            //                }
            //                dt = bal.UPDATE_PLANNING_NEWPLNDATE("UPDATE_PLANNING_NEWPLNDATE", cmbplnfactoryname.Text.Trim(), Convert.ToInt32(gvpomasterchart.Rows[selectedIndex].Cells["poid"].Value.ToString()), Common.Username1, Convert.ToInt32(cmbweeklyplandate.SelectedValue.ToString()), Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));

            //                var update = (from x in context.productionplanningdetails
            //                              where x.poplannedid == p.poplannedid
            //                              select x).ToList();
            //                if (update.Count() > 0)
            //                {
            //                    foreach (App_Code.productionplanningdetail p1 in update)
            //                    {
            //                        p1.preference = p.poplannedid;
            //                        context.SubmitChanges();
            //                    }
            //                }
            //            }
            //            else
            //            {
            //                MessageBox.Show("Not Allowed Planning Qty more than POQTY,Please Check POQTY");
            //                gvpomasterchart.Rows[selectedIndex].Selected = true;
            //                break;
            //            }

            //        }
            //    }
            //}
            if (gvpomasterchart.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvpomasterchart.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvpomasterchart.SelectedRows[k].Index;
                    int rowID = int.Parse(gvpomasterchart.Rows[selectedIndex].Cells["poid"].Value.ToString());
                    int _poqty = Convert.ToInt32(gvpomasterchart.Rows[selectedIndex].Cells["POQTY"].Value.ToString().Trim());
                    int _styelorderitemid = Convert.ToInt32(gvpomasterchart.Rows[selectedIndex].Cells["styleorderitemid"].Value.ToString().Trim());

                    Int32 _chkplnqty = 0;


                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();


                    App_Code.productionplanningdetail p = new garment_erp2.App_Code.productionplanningdetail()
                    {
                        datetime = DateTime.Now,
                        isactive = true,
                        poid = rowID,
                        planningid = 0,
                        username = Common.Username1,
                        planningdatefromandto = _NEWPLNDATE.Trim(),
                        plannedfactoryname = _fcyname,
                        plnqty = _poqty,
                        achiveqty = 0,
                        wid = Convert.ToInt32(cmbweeklyplandate.SelectedValue.ToString()),
                        isproductionactive = "yes",
                        plannedfcyid = Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()),
                        regid = Common.UserID,
                        styleorderitemid = _styelorderitemid,

                    };
                    context.productionplanningdetails.InsertOnSubmit(p);
                    context.SubmitChanges();

                    dt = bal.UPDATE_PLANNING_NEWPLNDATE("UPDATE_PLANNING_NEWPLNDATE", cmbplnfactoryname.Text.Trim(), Convert.ToInt32(_styelorderitemid), Common.Username1, Convert.ToInt32(cmbweeklyplandate.SelectedValue.ToString()), Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));

                    var update = (from x in context.productionplanningdetails
                                  where x.poplannedid == p.poplannedid
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.productionplanningdetail p1 in update)
                        {
                            p1.preference = p.poplannedid;
                            context.SubmitChanges();
                        }
                    }
                }

            }
            GETUNFREEZPOLIST();
        }
        private void UpdatePreference(int locationId, int preference)
        {
            for (int k = 0; k < gvexe.SelectedRows.Count; k++)
            {
                int selectedIndex = gvexe.SelectedRows[k].Index;
                int rowID = int.Parse(gvexe.Rows[selectedIndex].Cells["poid"].Value.ToString());

            }
        }
        public void updateplanning(string _fcyname)
        {
            if (gvpomasterchart.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvpomasterchart.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvpomasterchart.SelectedRows[k].Index;
                    int rowID = int.Parse(gvpomasterchart.Rows[selectedIndex].Cells["poid"].Value.ToString());


                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();

                    dt = bal.UPDATE_PLANNING("UPDATE_PLANNING", _fcyname, Convert.ToInt32(gvpomasterchart.Rows[selectedIndex].Cells["poid"].Value.ToString()), Common.Username1);


                }
            }
        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

            updateplanning("EURO");

            btnsearch1.PerformClick();
            MessageBox.Show("EURO PLANNING SUCCESSFULY");


        }

        private void uGFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateplanning("UGF");
            btnsearch1.PerformClick();
            MessageBox.Show("UGF PLANNING SUCCESSFULY");

        }

        private void iNDIAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateplanning("INDIA");
            btnsearch1.PerformClick();
            MessageBox.Show("INDIA PLANNING SUCCESSFULY");
        }
        private void cmbplannedfcyname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void gvsummaryreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (gvmasterpolist.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvmasterpolist.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvmasterpolist.SelectedRows[k].Index;
                    int _etno = int.Parse(gvmasterpolist.Rows[selectedIndex].Cells["ET NO"].Value.ToString());
                    int _totalcutpkt = Convert.ToInt32(gvmasterpolist.Rows[selectedIndex].Cells["CUT PKT"].Value.ToString());
                    string _additional = (gvmasterpolist.Rows[selectedIndex].Cells["ADDITINAL"].Value.ToString()).ToUpper();
                    string _wbantype = (gvmasterpolist.Rows[selectedIndex].Cells["W/B TYPE"].Value.ToString()).ToUpper();
                    string _seam = (gvmasterpolist.Rows[selectedIndex].Cells["seam"].Value.ToString()).ToUpper();
                    string _FrontPocket = (gvmasterpolist.Rows[selectedIndex].Cells["Front Pocket"].Value.ToString()).ToUpper();

                    var get = (from x in context.samplestyledetails
                               where x.etno == _etno
                               select x).ToList();
                    if (get.Count() > 0)
                    {
                        foreach (App_Code.samplestyledetail sm in get)
                        {
                            sm.additional = _additional;
                            sm.wbantype = _wbantype;
                            sm.totalcutpkt = _totalcutpkt;
                            sm.seam = _seam.ToUpper();
                            sm.frntpocket = _FrontPocket.ToUpper();
                            context.SubmitChanges();
                        }
                    }

                }
                MessageBox.Show("Style Detail Updated");
            }
        }

        private void GVWB_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvviewlist_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnfreez_Click(object sender, EventArgs e)
        {

        }

        private void GVWB_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void dtpTgtDate_ValueChanged(object sender, EventArgs e)
        {

        }
        public void dtpTgtDate1_ValueChanged(object sender, EventArgs e)
        {

        }
        public void dtpTgtDate_ex_ValueChanged(object sender, EventArgs e)
        {

        }
        public void dtpTgtDate1_ex_ValueChanged(object sender, EventArgs e)
        {

        }
        private void GVWB_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
        }

        private void btnup_Click(object sender, EventArgs e)
        {


        }
        private void CopyRows(DataGridView DGVGrid, int SourceRowID, int DestinationRowID)
        {
            for (int j = 0; j < DGVGrid.Rows[SourceRowID].Cells.Count; j++)
                DGVGrid.Rows[DestinationRowID].Cells[j].Value = DGVGrid.Rows[SourceRowID].Cells[j].Value;
        }
        Int32 _CNT = 0;
        private void BTNDOWN_Click(object sender, EventArgs e)
        {

        }


        private void UPDATEID(int _FROMPOPLANNEDID, Int32 _FROMHITID, Int32 _TOHITID, int _TOPOPLANNEDID)
        {
            App_Code.erpdbDataContext CONTEXT = new garment_erp2.App_Code.erpdbDataContext();
            var UPDATEID = (from x in CONTEXT.productionplanningdetails
                            where x.poplannedid == _FROMPOPLANNEDID
                            select x).ToList();
            if (UPDATEID.Count() > 0)
            {
                foreach (App_Code.productionplanningdetail pm in UPDATEID)
                {
                    pm.poid = _TOHITID;
                    CONTEXT.SubmitChanges();
                }
            }
            var UPDATEID1 = (from x in CONTEXT.productionplanningdetails
                             where x.poplannedid == _TOPOPLANNEDID
                             select x).ToList();
            if (UPDATEID1.Count() > 0)
            {
                foreach (App_Code.productionplanningdetail pm in UPDATEID1)
                {
                    pm.poid = _FROMHITID;
                    CONTEXT.SubmitChanges();
                }
            }
        }

        private void GVWB_KeyUp(object sender, KeyEventArgs e)
        {
            //OnDataGridViewPaste(sender, e);
        }

        private void productiontreeview_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }
        private void gvviewlist_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //try
            //{
            //    if ((gvviewlist.Focused) && (gvviewlist.CurrentCell.ColumnIndex == 16))
            //    {
            //        dtpTgtDate_ex.Location = gvviewlist.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false).Location;
            //        dtpTgtDate_ex.Visible = true;
            //        if (gvviewlist.CurrentCell.Value != null)
            //        {
            //            dtpTgtDate_ex.Value = (DateTime)gvviewlist.CurrentCell.Value;
            //        }
            //        else
            //        {
            //            dtpTgtDate_ex.Value = DateTime.Today;
            //        }
            //    }
            //    else
            //    {
            //        dtpTgtDate_ex.Visible = false;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    //MessageBox.Show(ex.Message);
            //}
            //try
            //{
            //    if ((gvviewlist.Focused) && (gvviewlist.CurrentCell.ColumnIndex == 17))
            //    {
            //        dtpTgtDate1_ex.Location = gvviewlist.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false).Location;
            //        dtpTgtDate1_ex.Visible = true;
            //        if (gvviewlist.CurrentCell.Value != null)
            //        {
            //            dtpTgtDate1_ex.Value = (DateTime)gvviewlist.CurrentCell.Value;
            //        }
            //        else
            //        {
            //            dtpTgtDate1_ex.Value = DateTime.Today;
            //        }
            //    }
            //    else
            //    {
            //        dtpTgtDate1_ex.Visible = false;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    //MessageBox.Show(ex.Message);
            //}
        }

        private void gvviewlist_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            //try
            //{
            //    if ((gvviewlist.Focused) && (gvviewlist.CurrentCell.ColumnIndex == 17))
            //    {
            //        dtpTgtDate_ex.Location = gvviewlist.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false).Location;
            //        dtpTgtDate_ex.Visible = true;
            //        if (gvviewlist.CurrentCell.Value != null)
            //        {
            //            dtpTgtDate_ex.Value = (DateTime)gvviewlist.CurrentCell.Value;
            //        }
            //        else
            //        {
            //            dtpTgtDate_ex.Value = DateTime.Today;
            //        }
            //    }
            //    else
            //    {
            //        dtpTgtDate_ex.Visible = false;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    //MessageBox.Show(ex.Message);
            //}

            //try
            //{
            //    if ((gvviewlist.Focused) && (gvviewlist.CurrentCell.ColumnIndex == 18))
            //    {
            //        dtpTgtDate1_ex.Location = gvviewlist.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false).Location;
            //        dtpTgtDate1_ex.Visible = true;
            //        if (gvviewlist.CurrentCell.Value != null)
            //        {
            //            dtpTgtDate1_ex.Value = (DateTime)gvviewlist.CurrentCell.Value;
            //        }
            //        else
            //        {
            //            dtpTgtDate1_ex.Value = DateTime.Today;
            //        }
            //    }
            //    else
            //    {
            //        dtpTgtDate1_ex.Visible = false;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    //MessageBox.Show(ex.Message);
            //}
        }

        private void btnupdateex_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //if (gvviewlist.SelectedRows.Count > 0)
            //{
            //    for (int k = 0; k < gvviewlist.SelectedRows.Count; k++)
            //    {
            //        int selectedIndex = gvviewlist.SelectedRows[k].Index;
            //        Int32 _HITID = Convert.ToInt32(gvviewlist.Rows[selectedIndex].Cells["HITID"].Value.ToString());
            //        string _PKHOVER = (gvviewlist.Rows[selectedIndex].Cells["PK/HOVER"].Value.ToString()).ToUpper();
            //        string _SHOVER = (gvviewlist.Rows[selectedIndex].Cells["S/HOVER"].Value.ToString()).ToUpper();

            //        var get = (from x in context.poplandetails
            //                   where x.hitid == _HITID
            //                   select x).ToList();
            //        if (get.Count() > 0)
            //        {
            //            foreach (App_Code.poplandetail sm in get)
            //            {
            //                sm.stichinghandoverdate = Convert.ToDateTime(_SHOVER).ToString("dd/MMM/yyyy").ToString();
            //                sm.pkinghandoverdate = Convert.ToDateTime(_PKHOVER).ToString("dd/MMM/yyyy").ToString();
            //                context.SubmitChanges();
            //            }
            //        }

            //    }
            //    MessageBox.Show("SELECTED ROW'S UPDATED SUCCESSFULLY");
            //}
            bind_viewlist();

        }


        private void rbtbrandwiseqty_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtbrandnadsearsonwiseqty_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chknewplndate_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnsendingmailandcomment_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < gvpomasterchart.SelectedRows.Count; i++)
            {
                Int32 _HITID = Convert.ToInt32(gvpomasterchart.SelectedRows[i].Cells["HITID"].Value);
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.Getsubcategorynamebyid2("getdetailsbyPOID_mail", _HITID);
                if (dt.Rows.Count > 0)
                {
                    sendingmailtomerchandiser(_HITID, dt);
                }
            }
        }
        public string getcompanyname(string id)
        {
            DataTable dt = new DataTable();
            string _emailid = "";
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var all = (from x in context.registrations
                       where x.username == id.Trim()
                       select new
                       {
                           x.companyid
                       }).ToList();
            if (all.Count() > 0)
            {
                _emailid = all[0].companyid.Trim();
            }
            return _emailid;
        }
        private void sendingmailtomerchandiser(int p, DataTable dt)
        {

            string _fromemailid = getcompanyname(dt.Rows[0]["USERNAME"].ToString());
            //string _fromemailid = getcompanyname(dt.Rows[0]["USERNAME"].ToString());
            StringBuilder stringBuilder = new StringBuilder();

            string tab = "\t";

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("<html>");
            sb.AppendLine(tab + "<body>");
            sb.AppendLine(tab + tab + "<table border=1>");

            // headers.
            sb.Append(tab + tab + tab + "<tr>");

            foreach (DataColumn dc in dt.Columns)
            {
                sb.AppendFormat("<td>{0}</td>", dc.ColumnName);
            }

            sb.AppendLine("</tr>");

            // data rows
            foreach (DataRow dr in dt.Rows)
            {
                sb.Append(tab + tab + tab + "<tr>");

                foreach (DataColumn dc in dt.Columns)
                {
                    string cellValue = dr[dc] != null ? dr[dc].ToString() : "";
                    sb.AppendFormat("<td>{0}</td>", cellValue);
                }

                sb.AppendLine("</tr>");
            }

            sb.AppendLine(tab + tab + "</table>");
            sb.AppendLine(tab + "</body>");
            sb.AppendLine("</html>");
            string _companyid = Common.companyid;
            try
            {
                SmtpClient client = new SmtpClient("smtp.fashionsforever.ae");
                client.Port = 587;
                client.EnableSsl = false;
                client.Timeout = 100000;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = true;
                client.Credentials = new System.Net.NetworkCredential(
                  "erp@fashionsforever.ae", "sohel007");
                MailMessage msg = new MailMessage();
                //_fromemailid
                msg.To.Add("erp@fashionsforever.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = txtsubject.Text.Trim().ToUpper();
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                msg.Body = txtsamplecomment.Text.Trim().ToUpper() + tab + tab + sb.ToString();

                //msg.Body = stringBuilder.ToString();
                //mail.Body = "<html><body><p><font color=blue>ERP - DEMO</font></p><br>"
                //+ "<tr><td>USER NAME </td><TD>" + Common.username1 + "</TD></tr></ul></b></font></body></html>";
                //+"<tr><td colospan=2>THIS MAIL SENT(AUTO) FROM ERP SYSTEM</td></tr></ul></b></font></body></html>";

                client.Send(msg);
                MessageBox.Show("Successfully Sent Message.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        //private void sendingmailtomerchandiser_exe(int p, DataTable dt)
        //{

        //    string _fromemailid = getcompanyname(dt.Rows[0]["USERNAME"].ToString());
        //    //string _fromemailid = getcompanyname(dt.Rows[0]["USERNAME"].ToString());
        //    StringBuilder stringBuilder = new StringBuilder();

        //    string tab = "\t";

        //    StringBuilder sb = new StringBuilder();

        //    sb.AppendLine("<html>");
        //    sb.AppendLine(tab + "<body>");
        //    sb.AppendLine(tab + tab + "<table border=1>");

        //    // headers.
        //    sb.Append(tab + tab + tab + "<tr>");

        //    foreach (DataColumn dc in dt.Columns)
        //    {
        //        sb.AppendFormat("<td>{0}</td>", dc.ColumnName);
        //    }

        //    sb.AppendLine("</tr>");

        //    // data rows
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        sb.Append(tab + tab + tab + "<tr>");

        //        foreach (DataColumn dc in dt.Columns)
        //        {
        //            string cellValue = dr[dc] != null ? dr[dc].ToString() : "";
        //            sb.AppendFormat("<td>{0}</td>", cellValue);
        //        }

        //        sb.AppendLine("</tr>");
        //    }

        //    sb.AppendLine(tab + tab + "</table>");
        //    sb.AppendLine(tab + "</body>");
        //    sb.AppendLine("</html>");
        //    string _companyid = Common.companyid;
        //    try
        //    {
        //        SmtpClient client = new SmtpClient("smtp.fashions4ever.ae");
        //        client.Port = 587;
        //        client.EnableSsl = false;
        //        client.Timeout = 100000;
        //        client.DeliveryMethod = SmtpDeliveryMethod.Network;
        //        client.UseDefaultCredentials = true;
        //        client.Credentials = new System.Net.NetworkCredential(
        //          "erp@fashions4ever.ae", "sohel007");
        //        MailMessage msg = new MailMessage();
        //        //_fromemailid
        //        msg.To.Add("erp@fashions4ever.ae");
        //        msg.From = new MailAddress("erp@fashions4ever.ae");
        //        msg.Subject = txtexe_subject.Text.Trim().ToUpper();
        //        //msg.Body = "demo";
        //        msg.IsBodyHtml = true;
        //        msg.Body = txtexe_comment.Text.Trim().ToUpper() + tab + tab + sb.ToString();

        //        //msg.Body = stringBuilder.ToString();
        //        //mail.Body = "<html><body><p><font color=blue>ERP - DEMO</font></p><br>"
        //        //+ "<tr><td>USER NAME </td><TD>" + Common.username1 + "</TD></tr></ul></b></font></body></html>";
        //        //+"<tr><td colospan=2>THIS MAIL SENT(AUTO) FROM ERP SYSTEM</td></tr></ul></b></font></body></html>";

        //        client.Send(msg);
        //        MessageBox.Show("Successfully Sent Message.");
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }

        //}

        private void chkmail_CheckedChanged(object sender, EventArgs e)
        {

        }
        private bool Validation_isApproval_exe()
        {
            bool flag = false;
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            try
            {
                for (int i = 0; i < gvexe.SelectedRows.Count; i++)
                {
                    Int32 _HITID = Convert.ToInt32(gvexe.SelectedRows[i].Cells["HITID"].Value);
                    var check = (from x in context.generatepos
                                 where x.isextention == "YES" && x.hitid == _HITID
                                 select x).ToList();
                    if (check.Count() > 0)
                    {
                        flag = true;
                    }
                    else { flag = false; }

                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private bool Validation_isApproval()
        {
            bool flag = false;
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            try
            {
                for (int i = 0; i < gvpomasterchart.SelectedRows.Count; i++)
                {
                    Int32 _HITID = Convert.ToInt32(gvpomasterchart.SelectedRows[i].Cells["HITID"].Value);
                    var check = (from x in context.generatepos
                                 where x.isextention == "YES" && x.hitid == _HITID
                                 select x).ToList();
                    if (check.Count() > 0)
                    {
                        flag = true;
                    }
                    else { flag = false; }

                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void btnchangeplandate_Click(object sender, EventArgs e)
        {
            if (Validation_isApproval().Equals(true))
            {
                for (int i = 0; i < gvpomasterchart.SelectedRows.Count; i++)
                {
                    Int32 _HITID = Convert.ToInt32(gvpomasterchart.SelectedRows[i].Cells["HITID"].Value);
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = bal.Getsubcategorynamebyid2("getdetailsbyPOID_mail", _HITID);
                    if (dt.Rows.Count > 0)
                    {
                        UPDATENEWPLANDATE("UPDATENEWPLANDATE", _HITID);

                    }
                }
            }
        }

        private void UPDATENEWPLANDATE_exe(string p, int _HITID)
        {
            //DataTable dt = new DataTable();
            //BAL_booking bal = new BAL_booking();
            //dt = null;
            //dt = bal.GETPACKINGLISTbyhitidandinseam("UPDATENEWPLANDATE", _HITID, dtpexe_newplndate.Text.Trim());
            //if (dt.Rows.Count > 0)
            //{
            //    MessageBox.Show("NEW PLAN DATE UPDATE SUCCESSFULLY");

            //}
        }
        private void UPDATENEWPLANDATE(string p, int _HITID)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.GETPACKINGLISTbyhitidandinseam("UPDATENEWPLANDATE", _HITID, dtpnewplandate.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                //UPDATE_NEWPLANDATE(dtpnewplandate.Text.Trim());
                MessageBox.Show("NEW PLAN DATE UPDATE SUCCESSFULLY");

            }
        }


        private void chkhandoverdate_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void btnupdatedate_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (gvmasterpolist.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvmasterpolist.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvmasterpolist.SelectedRows[k].Index;
                    Int32 _HITID = Convert.ToInt32(gvmasterpolist.Rows[selectedIndex].Cells["HITID"].Value.ToString());

                    var get = (from x in context.poplandetails
                               where x.hitid == _HITID
                               select x).ToList();
                    if (get.Count() > 0)
                    {
                        foreach (App_Code.poplandetail sm in get)
                        {
                            sm.stichinghandoverdate = Convert.ToDateTime(dtpswhandoverdate.Text.Trim()).ToString("dd/MMM/yyyy").ToString();
                            sm.pkinghandoverdate = Convert.ToDateTime(dtppkhandoverdate.Text.Trim()).ToString("dd/MMM/yyyy").ToString();
                            sm.RDHOVERDATE = Convert.ToDateTime(dtpRDhandoverdate.Text.Trim()).ToString("dd/MMM/yyyy").ToString();
                            sm.finishinghandoverdate = Convert.ToDateTime(dtpFNShandoverdate.Text.Trim()).ToString("dd/MMM/yyyy").ToString();
                            context.SubmitChanges();
                        }
                    }

                }
                MessageBox.Show("SELECTED ROW'S UPDATED SUCCESSFULLY");
                checkBox3.Checked = false;
                btnmasterSearch.PerformClick();
            }

        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void ddlweekly_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlweekly.Text != "")
            //{
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dt = new DataTable();

            //    string date = Convert.ToString((ddlweekly.Text.Trim()));
            //    //cmbdeleverywise.Items.Add(date);
            //    gvpomasterchart.DataSource = null;
            //    dt = bal.GETWKPLLISTBYMONTHANDYEAR("GETPOLISTBYWEEKLYPLANNING_ISPLLANING_NO", date);
            //    if (dt.Rows.Count > 0)
            //    {
            //        gvpomasterchart.DataSource = dt;
            //        Common.gridcolor1(gvpomasterchart);
            //    }
            //}
            btnsearch1.PerformClick();
        }

        private void gvpomasterchart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void rbtall_CheckedChanged(object sender, EventArgs e)
        {
            bind_brandname_master();
            bind_MERCHANT_master();
            bind_SEASON_master();
            bind_master_month();

        }

        private void ddlmasterselectmonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chkmastermonth.Checked == true)
            {
                if (ddlmasterselectmonth.Text != "")
                {


                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();

                    string date = Convert.ToString((ddlmasterselectmonth.Text));
                    //cmbdeleverywise.Items.Add(date);

                    dt = bal.GETWKPLLISTBYMONTHANDYEAR("GETWKPLLISTBYMONTHANDYEAR", (ddlmasterselectmonth.Text.ToString()));
                    if (dt.Rows.Count > 0)
                    {
                        if (chkmastermonth.Checked == true)
                        {
                            DataTable summary = new DataTable();
                            pnlsummarymaster.Visible = true;
                            summary = bal.GETWKPLLISTBYMONTHANDYEAR("getmonthwisettlqtybaseongarmentdeleverdate", ddlmasterselectmonth.Text.Trim());
                            gvsummary_master.DataSource = summary;


                        }
                        //ddlmasterweek.Items.Clear();
                        ddlmasterweek.Enabled = true;

                        ddlmasterweek.DataSource = dt;
                        ddlmasterweek.DisplayMember = "WK PL";
                        ddlmasterweek.ValueMember = "wid";

                        //for (int i = 0; i < dt.Rows.Count; i++)
                        //{
                        //    string date1 = Convert.ToString((dt.Rows[i][0].ToString()));

                        //    //ddlmasterweek.Items.Add((date1));
                        //}
                    }
                }
                btnmasterSearch.PerformClick();
            }
        }

        private void ddlmasterweek_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (ddlmasterweek.SelectedValue.ToString() != "System.Data.DataRowView" && ddlmasterweek.SelectedValue != null)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();

                string date = Convert.ToString((ddlmasterweek.Text.Trim()));
                //cmbdeleverywise.Items.Add(date);
                gvmasterpolist.DataSource = null;
                dt = bal.GETWKPLLISTBYMONTHANDYEAR1("GETPOLISTBYWEEKLYPLANNING_ISPLLANING_NO", Convert.ToInt32(ddlmasterweek.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    gvmasterpolist.DataSource = dt;
                    Common.gridcolor(gvmasterpolist);
                }
                else
                {
                    gvmasterpolist.DataSource = null;
                }

            }
        }

        private void txtmasterpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                gvmasterpolist.DataSource = null;
                dt = bal.GETPOLISTBYPONO("GETPOLISTBYPONO", txtmasterpono.Text.Trim());

                if (dt.Rows.Count > 0)
                {

                    gvmasterpolist.DataSource = dt;
                    Common.gridcolor1(gvmasterpolist);
                }

            }
        }

        private void btnmasterSearch_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvmasterpolist.DataSource = null;
            gvmasterpolist.Visible = true;
            DataTable dtsummary_master = new DataTable();
            BAL_MASTERCHART balmasterchart = new BAL_MASTERCHART();

            if (rbtmasterexfcydate.Checked == true)
            {
                dt = balmasterchart.getproductionmasterchartduration("GETPOLIST_ISPLLANINGYESANDNO", Convert.ToDateTime(dtpmasterfrom.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dtpmasterto.Text.Trim()).ToString("dd/MMM/yyyy"));
                dtsummary_master = balmasterchart.getproductionmasterchartduration("summarymasterchartbyperiod", Convert.ToDateTime(dtpmasterfrom.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dtpmasterto.Text.Trim()).ToString("dd/MMM/yyyy"));

            }
            else
            {
                dt = bal.GETBRANDNAME_PRODUCTION("GETPOLIST_ISPLLANINGYESANDNO");
                dtsummary_master = bal.GETBRANDNAME_PRODUCTION("summary_all_master");
            }
            if (dt.Rows.Count > 0)
            {
                //if (CHKMASTERBRANDNAME.Checked == true)
                //{

                //    DataView dvbrnd = new DataView();
                //    dvbrnd = dt.DefaultView;
                //    dvbrnd.RowFilter = "BRANDNAME= '" + Convert.ToString(ddlmasterbrandname.Text.Trim().ToString()) + "'";
                //    dt = dvbrnd.ToTable();

                //    DataView dvbrnd1 = new DataView();
                //    dvbrnd1 = dtsummary_master.DefaultView;
                //    dvbrnd1.RowFilter = "BRANDNAME= '" + Convert.ToString(ddlmasterbrandname.Text.Trim().ToString()) + "'";
                //    dtsummary_master = dvbrnd1.ToTable();


                //}
                //if (CHKMASTERMERCH.Checked == true)
                //{

                //    DataView dvbrnd = new DataView();
                //    dvbrnd = dt.DefaultView;
                //    dvbrnd.RowFilter = "MERCHNAME= '" + Convert.ToString(ddlmastermerchant.Text.Trim().ToString()) + "'";
                //    dt = dvbrnd.ToTable();

                //    DataView dvbrnd11 = new DataView();
                //    dvbrnd11 = dtsummary_master.DefaultView;
                //    dvbrnd11.RowFilter = "MERCHNAME= '" + Convert.ToString(ddlmastermerchant.Text.Trim().ToString()) + "'";
                //    dtsummary_master = dvbrnd11.ToTable();


                //}
                //if (CHKMASTERSEASON.Checked == true)
                //{

                //    DataView dvbrnd = new DataView();
                //    dvbrnd = dt.DefaultView;
                //    dvbrnd.RowFilter = "SEASON= '" + Convert.ToString(ddlmastersearson.Text.Trim().ToString()) + "'";
                //    dt = dvbrnd.ToTable();

                //    DataView dvbrnd111 = new DataView();
                //    dvbrnd111 = dtsummary_master.DefaultView;
                //    dvbrnd111.RowFilter = "SEASON= '" + Convert.ToString(ddlmastersearson.Text.Trim().ToString()) + "'";
                //    dtsummary_master = dvbrnd111.ToTable();

                //}

                if (checkBox10.Checked == true)
                {

                    DataView dvbrndfcy = new DataView();
                    dvbrndfcy = dt.DefaultView;
                    dvbrndfcy.RowFilter = "FCY_NAME= '" + Convert.ToString(cmbfcyname.Text.Trim().ToString()) + "'";
                    dt = dvbrndfcy.ToTable();

                    //DataView dvbrnd111 = new DataView();
                    //dvbrnd111 = dtsummary_master.DefaultView;
                    //dvbrnd111.RowFilter = "FCY_NAME= '" + Convert.ToString(cmbfcyname.Text.Trim().ToString()) + "'";
                    //dtsummary_master = dvbrnd111.ToTable();


                }
                if (chkmastermonth.Checked == true)
                {

                    DataView dvbrnd = new DataView();
                    dvbrnd = dt.DefaultView;
                    dvbrnd.RowFilter = "MONTH1= '" + Convert.ToString(ddlmasterselectmonth.Text.Trim().ToString()) + "'";
                    dt = dvbrnd.ToTable();

                    DataView dvbrnd1111 = new DataView();
                    dvbrnd1111 = dtsummary_master.DefaultView;
                    dvbrnd1111.RowFilter = "MONTH1= '" + Convert.ToString(ddlmasterselectmonth.Text.Trim().ToString()) + "'";
                    dtsummary_master = dvbrnd1111.ToTable();

                }

                DataTable newdt3 = new DataTable();
                DataTable newdt31 = new DataTable();
                newdt3 = dt;
                List<string> lsstatus = new List<string>();

                foreach (var item in chkpostatuslist.CheckedItems)
                {
                    lsstatus.Add(item.ToString());

                }
                if (lsstatus.Count() > 0)
                {
                    for (int x = 0; x < lsstatus.Count(); x++)
                    {
                        DataView dv111 = new DataView();
                        dv111 = newdt3.DefaultView;
                        dv111.RowFilter = "STATUS= '" + lsstatus[x].ToString().ToUpper() + "'";
                        dt = dv111.ToTable();
                        newdt31.Merge(dt);
                    }
                    dt = newdt31;
                }

                DataTable newdt31_ = new DataTable();
                DataTable newdt31_S = new DataTable();
                DataTable newdt31_S1 = new DataTable();
                DataTable newdt311 = new DataTable();
                newdt31_ = dt;

                newdt31_S = dtsummary_master;

                List<string> lsstatus1 = new List<string>();

                foreach (var item in chkbrandlist.CheckedItems)
                {
                    lsstatus1.Add(item.ToString());

                }
                if (lsstatus1.Count() > 0)
                {
                    for (int x = 0; x < lsstatus1.Count(); x++)
                    {
                        DataView dv1111 = new DataView();
                        dv1111 = newdt31_.DefaultView;
                        dv1111.RowFilter = "brandname= '" + lsstatus1[x].ToString().ToUpper() + "'";
                        dt = dv1111.ToTable();
                        newdt311.Merge(dt);


                        DataView dv11111 = new DataView();
                        dv11111 = newdt31_S.DefaultView;
                        dv11111.RowFilter = "brandname= '" + lsstatus1[x].ToString().ToUpper() + "'";
                        dt = dv11111.ToTable();
                        newdt31_S1.Merge(dt);


                    }
                    dt = newdt311;
                }

                DataTable newdt31_season = new DataTable();
                DataTable newdt31_S_season = new DataTable();
                DataTable newdt31_S1_season = new DataTable();
                DataTable newdt311_ss = new DataTable();
                newdt31_S_season = dt;

                //newdt31_S = dtsummary_master;

                List<string> lsseasonlist = new List<string>();

                foreach (var item in chkmasterseason.CheckedItems)
                {
                    lsseasonlist.Add(item.ToString());

                }
                if (lsseasonlist.Count() > 0)
                {
                    for (int x = 0; x < lsseasonlist.Count(); x++)
                    {
                        DataView dv11111 = new DataView();
                        dv11111 = newdt31_S_season.DefaultView;
                        dv11111.RowFilter = "season= '" + lsseasonlist[x].ToString().ToUpper() + "'";
                        dt = dv11111.ToTable();
                        newdt311_ss.Merge(dt);


                    }
                    dt = newdt311_ss;
                }

                DataTable newdt31_M = new DataTable();
                DataTable newdt31_S_M = new DataTable();
                DataTable newdt31_S1_M = new DataTable();
                DataTable newdt311_MM = new DataTable();
                newdt31_S_M = dt;

                //newdt31_S = dtsummary_master;

                List<string> lsmerchlist = new List<string>();

                foreach (var item in chkmerchlist.CheckedItems)
                {
                    lsmerchlist.Add(item.ToString());

                }
                if (lsmerchlist.Count() > 0)
                {
                    for (int x = 0; x < lsmerchlist.Count(); x++)
                    {
                        DataView dv11111_M = new DataView();
                        dv11111_M = newdt31_S_M.DefaultView;
                        dv11111_M.RowFilter = "MERCHNAME= '" + lsmerchlist[x].ToString().ToUpper() + "'";
                        dt = dv11111_M.ToTable();
                        newdt311_MM.Merge(dt);


                    }
                    dt = newdt311_MM;
                }

                if (chkmasteryear.Checked == true)
                {
                    DataView dvyear = new DataView();
                    dvyear = dt.DefaultView;
                    dvyear.RowFilter = "year1= '" + ddlmasteryear.Text.Trim() + "'";
                    dt = dvyear.ToTable();
                }

                dtmerge_exportexcell = dt;
                gvmasterpolist.DataSource = dt;
                pnlsummarymaster.Visible = true; pnlsummarymaster.BringToFront();
                gvsummary_master.DataSource = newdt31_S;

                lblqty.Text = "0";
                Int32 _sumqty = 0;
                foreach (DataGridViewRow drq in gvmasterpolist.Rows)
                {
                    _sumqty = _sumqty + Convert.ToInt32(drq.Cells["POQTY"].Value.ToString());
                }
                lblqty.Text = _sumqty.ToString();




                //gvmasterpolist.Columns["fb"].Visible = false;
                //gvmasterpolist.Columns["SW ITEM"].Visible = false;
                //gvmasterpolist.Columns["PK ITEM"].Visible = false;
                gvmasterpolist.Columns["PONO"].Width = 50;
                //gvmasterpolist.Columns["STATUS"].Width = 50;
                //gvmasterpolist.Columns["TTL FB"].Width = 30;
                //gvmasterpolist.Columns["TTL SW"].Width = 30;
                //gvmasterpolist.Columns["TTL PK"].Width = 30;
                //gvmasterpolist.Columns["SAMPLE STATUS"].Width = 300;
                gvmasterpolist.Columns["CUT PKT"].Width = 35;
                gvmasterpolist.Columns["ET NO"].Width = 35;
                gvmasterpolist.Columns["ETF NO"].Width = 50;
                gvmasterpolist.Columns["CM VAL"].Width = 30;
                //gvmasterpolist.Columns["HITID"].Width = 35;
                gvmasterpolist.Columns["POQTY"].Width = 40;
                gvmasterpolist.Columns["TOTAL CUT PKT"].Width = 40;
                gvmasterpolist.Columns["SEAM"].Width = 40;
                gvmasterpolist.Columns["Front Pocket"].Width = 40;
                gvmasterpolist.Columns["BOOK NO"].Width = 40;
                //gvmasterpolist.Columns["FCY NAME"].Width = 40;
                gvmasterpolist.Columns["MERCHNAME"].Width = 70;
                Common.gridcolor(gvmasterpolist);
            }

        }

        private void GETTOTALQTYSMMRY()
        {
            throw new NotImplementedException();
        }

        private void rbtplanned_CheckedChanged(object sender, EventArgs e)
        {
            bind_brandname_master();
            bind_MERCHANT_master();
            bind_SEASON_master();

        }

        private void rbtunplann_CheckedChanged(object sender, EventArgs e)
        {
            bind_brandname_master();
            bind_MERCHANT_master();
            bind_SEASON_master();

        }

        private void gvmasterpolist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvmasterpolist_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvmasterpolist.Rows[e.RowIndex];
            if (chkbooking.Checked == false)
            {

                if (tblrow.Cells["STATUS"].Value.ToString().ToUpper() == "CANCEL")
                {
                    //gvmasterpolist.Rows[e.RowIndex].Cells["TTL FB"].Style.BackColor = Color.Pink;
                    //gvmasterpolist.DefaultCellStyle.BackColor = Color.Yellow;
                    tblrow.DefaultCellStyle.BackColor = Color.Red;
                }
                if (tblrow.Cells["STATUS"].Value.ToString().ToUpper() == "FINAL CLOSING")
                {
                    //gvmasterpolist.Rows[e.RowIndex].Cells["TTL FB"].Style.BackColor = Color.Pink;
                    //gvmasterpolist.DefaultCellStyle.BackColor = Color.Yellow;
                    tblrow.DefaultCellStyle.BackColor = Color.Yellow;
                }
                if (tblrow.Cells["STATUS"].Value.ToString().ToUpper() == "PART CLOSING")
                {
                    //gvmasterpolist.Rows[e.RowIndex].Cells["TTL FB"].Style.BackColor = Color.Pink;
                    //gvmasterpolist.DefaultCellStyle.BackColor = Color.Yellow;
                    tblrow.DefaultCellStyle.BackColor = Color.Yellow;
                }
                if (tblrow.Cells["STATUS"].Value.ToString().ToUpper() == "SHIPED")
                {
                    //gvmasterpolist.Rows[e.RowIndex].Cells["TTL FB"].Style.BackColor = Color.Pink;
                    //gvmasterpolist.DefaultCellStyle.BackColor = Color.Yellow;
                    tblrow.DefaultCellStyle.BackColor = Color.Yellow;
                }
                if (tblrow.Cells["STATUS"].Value.ToString().ToUpper() == "SHIPPED")
                {
                    //gvmasterpolist.Rows[e.RowIndex].Cells["TTL FB"].Style.BackColor = Color.Pink;
                    //gvmasterpolist.DefaultCellStyle.BackColor = Color.Yellow;
                    tblrow.DefaultCellStyle.BackColor = Color.Yellow;
                }
                if (tblrow.Cells["STATUS"].Value.ToString().ToUpper() == "PACKED")
                {
                    tblrow.DefaultCellStyle.BackColor = Color.Green;
                    //gvmasterpolist.DefaultCellStyle.BackColor = Color.Green; 
                    tblrow.Cells[0].Style.BackColor = Color.Yellow;
                    tblrow.Cells[1].Style.BackColor = Color.Yellow;
                    tblrow.Cells[2].Style.BackColor = Color.Yellow;
                    tblrow.Cells[3].Style.BackColor = Color.Yellow;
                    tblrow.Cells[4].Style.BackColor = Color.Yellow;

                }
                if (tblrow.Cells["STATUS"].Value.ToString().ToUpper() == "PENDING")
                {
                    //gvmasterpolist.DefaultCellStyle.BackColor = Color.Green; 
                    tblrow.Cells[0].Style.BackColor = Color.Red;

                }
                if (tblrow.Cells["STATUS"].Value.ToString().ToUpper() == "CUT FINISH")
                {
                    //gvmasterpolist.DefaultCellStyle.BackColor = Color.Green; 
                    tblrow.Cells[0].Style.BackColor = Color.Green;
                    tblrow.Cells[1].Style.BackColor = Color.Green;
                    tblrow.Cells[2].Style.BackColor = Color.Green;
                    tblrow.Cells[3].Style.BackColor = Color.Green;

                }
                if (tblrow.Cells["STATUS"].Value.ToString().ToUpper() == "ISSUED")
                {
                    //gvmasterpolist.DefaultCellStyle.BackColor = Color.Green; 
                    tblrow.Cells[0].Style.BackColor = Color.Green;

                }
                if (tblrow.Cells["STATUS"].Value.ToString().ToUpper() == "PRODUCTION STARTED")
                {
                    tblrow.DefaultCellStyle.BackColor = Color.Green;
                    //gvmasterpolist.DefaultCellStyle.BackColor = Color.Green;

                }

                //if (tblrow.Cells["SW ITEM"].Value.ToString().ToUpper() == "YES")
                //{
                //    gvmasterpolist.Rows[e.RowIndex].Cells["TTL SW"].Style.BackColor = Color.Pink;
                //}
                //if (tblrow.Cells["PK ITEM"].Value.ToString().ToUpper() == "YES")
                //{
                //    gvmasterpolist.Rows[e.RowIndex].Cells["TTL PK"].Style.BackColor = Color.Pink;
                //}

                gvmasterpolist.Rows[e.RowIndex].Cells["MERCHNAME"].Style.BackColor = Color.BurlyWood;
            }
        }

        private void gvmasterpolist_MouseClick(object sender, MouseEventArgs e)
        {
            //for (int k = 0; k < GVWB.SelectedRows.Count; k++)
            //   {

        }
        private void gvmasterpolist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //gvmasterprocess.DataSource = null;

            //int rowIndex = e.RowIndex;
            //DataGridViewRow row = gvmasterpolist.Rows[rowIndex];
            //Int32 _poid = Convert.ToInt32(row.Cells["poid"].Value);
            //if (_poid > 0)
            //{
            //    dt = bal.getpolistbypoid("getpolistbypoid", Convert.ToInt32(_poid));
            //    if (dt.Rows.Count > 0)
            //    {
            //        gvmasterprocess.DataSource = dt;

            //        gvmasterprocess.Columns["fb"].Visible = false;
            //        gvmasterprocess.Columns["SW ITEM"].Visible = false;
            //        gvmasterprocess.Columns["PK ITEM"].Visible = false;
            //        gvmasterprocess.Columns["PONO"].Width = 30;
            //        gvmasterprocess.Columns["STATUS"].Width = 50;
            //        gvmasterprocess.Columns["TTL FB"].Width = 30;
            //        gvmasterprocess.Columns["TTL SW"].Width = 30;
            //        gvmasterprocess.Columns["TTL PK"].Width = 30;
            //        gvmasterprocess.Columns["SAMPLE STATUS"].Width = 300;
            //        gvmasterprocess.Columns["POID"].Width = 35;
            //        gvmasterprocess.Columns["PLANNED ON"].Width = 300;

            //        Common.gridcolor2(gvmasterprocess);

            //    }
            //}


            //MessageBox.Show(_poid.ToString());

        }

        private void gvmasterprocess_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            //DataGridViewRow tblrow = gvmasterprocess.Rows[e.RowIndex];


            //if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            //{
            //    gvmasterprocess.Rows[e.RowIndex].Cells["status"].Style.BackColor = Color.Red;

            //}
            //if (tblrow.Cells["status"].Value.ToString().ToUpper() == "ISSUED")
            //{
            //    gvmasterprocess.Rows[e.RowIndex].Cells["status"].Style.BackColor = Color.Green;
            //}
            //if (tblrow.Cells["FB"].Value.ToString().ToUpper() == "YES")
            //{
            //    gvmasterprocess.Rows[e.RowIndex].Cells["TTL FB"].Style.BackColor = Color.Pink;
            //}
            //if (tblrow.Cells["SW ITEM"].Value.ToString().ToUpper() == "YES")
            //{
            //    gvmasterprocess.Rows[e.RowIndex].Cells["TTL SW"].Style.BackColor = Color.Pink;
            //}
            //if (tblrow.Cells["PK ITEM"].Value.ToString().ToUpper() == "YES")
            //{
            //    gvmasterprocess.Rows[e.RowIndex].Cells["TTL PK"].Style.BackColor = Color.Pink;
            //}


        }

        private void _CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            pnlpoint.Visible = true;
            pnlsendingmail.Visible = false;
            if (checkBox4.Checked == true)
            {
                pnlsendingmail.Visible = true;
                pnlchnageplandate.TabIndex = 0;
                txtsubject.TabIndex = 1;
                txtsamplecomment.TabIndex = 2;
                btnsendingmailandcomment.TabIndex = 3;
                pnlsendingmail.BringToFront();
            }
            else if (checkBox4.Checked == false) { pnlpoint.Visible = false; }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
            {
                pnlpoint.Visible = true;
                pnlupdatedate.Visible = true;
            }
            else if (checkBox3.Checked == false)
            {
                pnlpoint.Visible = false;
                pnlupdatedate.Visible = false;
            }
        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void dtpRDhandoverdate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked == true)
            {
                pnlpoint.Visible = true;
                pnlchnageplandate.Visible = true;
            }
            else if (checkBox5.Checked == false)
            {
                pnlpoint.Visible = false;
                pnlchnageplandate.Visible = false;
            }
        }

        private void chkmastermonth_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmastermonth.Checked == true)
            {
                ddlmasterselectmonth.Enabled = true; ddlmasterselectmonth.Focus();
            }
            else if (chkmastermonth.Checked == false)
            {
                ddlmasterselectmonth.Enabled = false;
            }
        }

        private void chkmasterweek_CheckedChanged(object sender, EventArgs e)
        {
        }


        private void CHKMASTERMERCH_CheckedChanged(object sender, EventArgs e)
        {
            //if (CHKMASTERMERCH.Checked == true)
            //{
            //    ddlmastermerchant.Enabled = true; ddlmastermerchant.Focus();
            //}
            //else if (CHKMASTERMERCH.Checked == false)
            //{
            //    ddlmastermerchant.Enabled = false;
            //}

        }

        private void CHKMASTERBRANDNAME_CheckedChanged(object sender, EventArgs e)
        {
            //    if (CHKMASTERBRANDNAME.Checked == true)
            //    {
            //        ddlmasterbrandname.Enabled = true; ddlmasterbrandname.Focus();
            //    }
            //    else if (CHKMASTERBRANDNAME.Checked == false)
            //    {
            //        ddlmasterbrandname.Enabled = false;
            //    }
        }

        private void CHKMASTERSEASON_CheckedChanged(object sender, EventArgs e)
        {
            //if (CHKMASTERSEASON.Checked == true)
            //{
            //    ddlmastersearson.Enabled = true; ddlmastersearson.Focus();
            //}
            //else if (CHKMASTERSEASON.Checked == false)
            //{
            //    ddlmastersearson.Enabled = false;
            //}
        }

        private void chkchangeweeklyplandate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkchangeweeklyplandate.Checked == true)
            {
                cmbweeklyplandate.Visible = true; cmbweeklyplandate.Focus(); label7.Visible = true; cmbplnfactoryname.Visible = true;


                lblselectedfactorywisettlqty.Text = "0";
                LBLPLANNEDQTY.Text = "0";
                if (cmbplnfactoryname.Text != "System.Data.DataRowView")
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dtcheckqty = new DataTable();
                    dtcheckqty = null;
                    dtcheckqty = bal.getpoprocesschart("checkpointplannedqty", Convert.ToInt32(cmbweeklyplandate.SelectedValue.ToString()), Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));
                    if (dtcheckqty.Rows.Count > 0)
                    {
                        DataTable dtcheckqty1 = new DataTable();
                        dtcheckqty1 = null;
                        dtcheckqty1 = bal.getpolistbypoid("checkpointplannedqty1", Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));

                        if (dtcheckqty1.Rows.Count > 0)
                        {
                            lblselectedfactorycapacity.Text = "TOTAL CAPACITY : " + dtcheckqty1.Rows[0]["linecapacity"].ToString();

                            Int32 _POQTY = 0;
                            if (dtcheckqty.Rows.Count > 0 && dtcheckqty.Rows[0][0].ToString() != "") { _POQTY = Convert.ToInt32(dtcheckqty.Rows[0]["POQTY"].ToString()); }

                            Int32 _BALQTYTOPLAN = 0;
                            _BALQTYTOPLAN = Convert.ToInt32(dtcheckqty1.Rows[0]["linecapacity"].ToString()) - _POQTY;
                            if (dtcheckqty.Rows.Count > 0 && dtcheckqty.Rows[0][0].ToString() != "")
                            {
                                lblselectedfactorywisettlqty.Text = "AVAILABLE SPACE : " + _BALQTYTOPLAN.ToString();

                            }
                        }
                    }
                }
            }
            else if (chkchangeweeklyplandate.Checked == false)
            {
                cmbweeklyplandate.Visible = false; cmbplnfactoryname.Visible = false; label7.Visible = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (gvpomasterchart.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvpomasterchart.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvpomasterchart.SelectedRows[k].Index;
                    int _etno = int.Parse(gvpomasterchart.Rows[selectedIndex].Cells["ET NO"].Value.ToString());
                    int _totalcutpkt = Convert.ToInt32(gvpomasterchart.Rows[selectedIndex].Cells["CUT PKT"].Value.ToString());
                    string _additional = (gvpomasterchart.Rows[selectedIndex].Cells["ADDITINAL"].Value.ToString()).ToUpper();
                    string _wbantype = (gvpomasterchart.Rows[selectedIndex].Cells["W/B TYPE"].Value.ToString()).ToUpper();

                    var get = (from x in context.samplestyledetails
                               where x.etno == _etno
                               select x).ToList();
                    if (get.Count() > 0)
                    {
                        foreach (App_Code.samplestyledetail sm in get)
                        {
                            sm.additional = _additional;
                            sm.wbantype = _wbantype;
                            sm.totalcutpkt = _totalcutpkt;
                            context.SubmitChanges();
                        }
                    }

                }
                MessageBox.Show("Style Detail Updated");
                btnsearch1.PerformClick();
            }
        }

        private void rbtplandate_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtplandate.Checked == true)
            {
                dptfrom.Enabled = true; dptto.Enabled = true; dptfrom.Focus();
            }
            else if (rbtplandate.Checked == false)
            {
                dptto.Enabled = false; dptfrom.Enabled = false;
            }
        }

        private void rbtexfactorydate_CheckedChanged(object sender, EventArgs e)
        {
            //if (rbtexfactorydate.Checked == true)
            //{
            //    dptfrom.Enabled = true; dptto.Enabled = true; dptfrom.Focus();
            //}
            //else if (rbtexfactorydate.Checked == false)
            //{
            //    dptto.Enabled = false; dptfrom.Enabled = false;
            //}
        }
        private void BIND_MONTHWISETOTALQTY()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvsummaryreport.DataSource = null;

            dt = bal.GETBRANDNAME_PRODUCTION("getmonthwisetotalqty");
            if (dt.Rows.Count > 0)
            {
                DataColumn dc1 = new DataColumn();
                DataColumn dcJAN = new DataColumn();
                DataColumn dcFEB = new DataColumn();
                DataColumn dcMAR = new DataColumn();
                DataColumn dcAPR = new DataColumn();
                DataColumn dcMAY = new DataColumn();
                DataColumn dcJUN = new DataColumn();
                DataColumn dcJULY = new DataColumn();
                DataColumn dcAUG = new DataColumn();
                DataColumn dcSEP = new DataColumn();
                DataColumn dcOCT = new DataColumn();
                DataColumn dcNOV = new DataColumn();
                DataColumn dcDEC = new DataColumn();
                DataColumn dtttl = new DataColumn();

                dc1 = new DataColumn("YEAR/MONTH", typeof(string));
                dcJAN = new DataColumn("JANUARY", typeof(string));
                dcFEB = new DataColumn("FEBRUARY", typeof(string));
                dcMAR = new DataColumn("MARCH", typeof(string));
                dcAPR = new DataColumn("APRIL", typeof(string));
                dcMAY = new DataColumn("MAY", typeof(string));
                dcJUN = new DataColumn("JUNE", typeof(string));
                dcJULY = new DataColumn("JULY", typeof(string));
                dcAUG = new DataColumn("AUGUST", typeof(string));
                dcSEP = new DataColumn("SEPTEMBER", typeof(string));
                dcOCT = new DataColumn("OCTOBER", typeof(string));
                dcNOV = new DataColumn("NOVEMBER", typeof(string));
                dcDEC = new DataColumn("DECEMBER", typeof(string));
                dt = new DataTable();
                dtttl = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dcJAN);
                dt.Columns.Add(dcFEB);
                dt.Columns.Add(dcMAR);
                dt.Columns.Add(dcAPR);
                dt.Columns.Add(dcMAY);
                dt.Columns.Add(dcJUN);
                dt.Columns.Add(dcJULY);
                dt.Columns.Add(dcAUG);
                dt.Columns.Add(dcSEP);
                dt.Columns.Add(dcOCT);
                dt.Columns.Add(dcNOV);
                dt.Columns.Add(dcDEC);

                dt.Columns.Add(dtttl);


                gvsummaryreport.DataSource = dt;


                List<string> ls = new List<string>();
                ls.Add("2014");
                ls.Add("2015");


                DataTable dtr = new DataTable();
                for (int y1 = 0; y1 < ls.Count(); y1++)
                {
                    Int32 _sum = 0;
                    dtr = bal.GETWKPLLISTBYMONTHANDYEAR("getmonthwisetotalqtybyyear", ls[y1].ToString());
                    if (dtr.Rows.Count > 0)
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = ls[y1].ToString();

                        for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                        {

                            int mx = 0;
                            mx = gvsummaryreport.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                            dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                            //int mx = 0;
                            //mx = dataGridView2.Columns[getwaist_INSEAM[g].waist.ToString().Trim()].Index;
                            ////dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                            ////dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                            ////dr[mx + 1] = _totalinseamwiseqty;
                            _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                        }
                        dt.Rows.Add(dr);
                        dr["TOTAL"] = _sum;

                    }
                }

                gvsummaryreport.DataSource = dt;
                Common.gridcolor2(gvsummaryreport);
            }

        }

        private void BIND_MONTHWISETOTALQTY_summaryreport()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvsummary_master.DataSource = null;

            dt = bal.GETBRANDNAME_PRODUCTION("getmonthwisetotalqty");
            if (dt.Rows.Count > 0)
            {
                DataColumn dc1 = new DataColumn();
                DataColumn dcJAN = new DataColumn();
                DataColumn dcFEB = new DataColumn();
                DataColumn dcMAR = new DataColumn();
                DataColumn dcAPR = new DataColumn();
                DataColumn dcMAY = new DataColumn();
                DataColumn dcJUN = new DataColumn();
                DataColumn dcJULY = new DataColumn();
                DataColumn dcAUG = new DataColumn();
                DataColumn dcSEP = new DataColumn();
                DataColumn dcOCT = new DataColumn();
                DataColumn dcNOV = new DataColumn();
                DataColumn dcDEC = new DataColumn();
                DataColumn dtttl = new DataColumn();

                dc1 = new DataColumn("YEAR/MONTH", typeof(string));
                dcJAN = new DataColumn("JANUARY", typeof(string));
                dcFEB = new DataColumn("FEBRUARY", typeof(string));
                dcMAR = new DataColumn("MARCH", typeof(string));
                dcAPR = new DataColumn("APRIL", typeof(string));
                dcMAY = new DataColumn("MAY", typeof(string));
                dcJUN = new DataColumn("JUNE", typeof(string));
                dcJULY = new DataColumn("JULY", typeof(string));
                dcAUG = new DataColumn("AUGUST", typeof(string));
                dcSEP = new DataColumn("SEPTEMBER", typeof(string));
                dcOCT = new DataColumn("OCTOBER", typeof(string));
                dcNOV = new DataColumn("NOVEMBER", typeof(string));
                dcDEC = new DataColumn("DECEMBER", typeof(string));
                dt = new DataTable();
                dtttl = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dcJAN);
                dt.Columns.Add(dcFEB);
                dt.Columns.Add(dcMAR);
                dt.Columns.Add(dcAPR);
                dt.Columns.Add(dcMAY);
                dt.Columns.Add(dcJUN);
                dt.Columns.Add(dcJULY);
                dt.Columns.Add(dcAUG);
                dt.Columns.Add(dcSEP);
                dt.Columns.Add(dcOCT);
                dt.Columns.Add(dcNOV);
                dt.Columns.Add(dcDEC);

                dt.Columns.Add(dtttl);


                gvsummary_master.DataSource = dt;


                List<string> ls = new List<string>();
                ls.Add("2014");
                ls.Add("2015");


                DataTable dtr = new DataTable();
                for (int y1 = 0; y1 < ls.Count(); y1++)
                {
                    Int32 _sum = 0;
                    dtr = bal.GETWKPLLISTBYMONTHANDYEAR("getmonthwisetotalqtybyyear", ls[y1].ToString());
                    if (dtr.Rows.Count > 0)
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = ls[y1].ToString();

                        for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                        {

                            int mx = 0;
                            mx = gvsummary_master.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                            dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                            //int mx = 0;
                            //mx = dataGridView2.Columns[getwaist_INSEAM[g].waist.ToString().Trim()].Index;
                            ////dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                            ////dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                            ////dr[mx + 1] = _totalinseamwiseqty;
                            _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                        }
                        dt.Rows.Add(dr);
                        dr["TOTAL"] = _sum;

                    }
                }

                gvsummary_master.DataSource = dt;
                Common.gridcolor2(gvsummary_master);
            }

        }
        private void BIND_MONTHWISETOTALQTY1()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvsummaryreport.DataSource = null;

            dt = bal.GETBRANDNAME_PRODUCTION("getmonthwisetotalqty");
            if (dt.Rows.Count > 0)
            {
                DataColumn dc1 = new DataColumn();
                DataColumn dcJAN = new DataColumn();
                DataColumn dcFEB = new DataColumn();
                DataColumn dcMAR = new DataColumn();
                DataColumn dcAPR = new DataColumn();
                DataColumn dcMAY = new DataColumn();
                DataColumn dcJUN = new DataColumn();
                DataColumn dcJULY = new DataColumn();
                DataColumn dcAUG = new DataColumn();
                DataColumn dcSEP = new DataColumn();
                DataColumn dcOCT = new DataColumn();
                DataColumn dcNOV = new DataColumn();
                DataColumn dcDEC = new DataColumn();
                DataColumn dtttl = new DataColumn();

                dc1 = new DataColumn("YEAR/MONTH", typeof(string));
                dcJAN = new DataColumn("JANUARY", typeof(string));
                dcFEB = new DataColumn("FEBRUARY", typeof(string));
                dcMAR = new DataColumn("MARCH", typeof(string));
                dcAPR = new DataColumn("APRIL", typeof(string));
                dcMAY = new DataColumn("MAY", typeof(string));
                dcJUN = new DataColumn("JUNE", typeof(string));
                dcJULY = new DataColumn("JULY", typeof(string));
                dcAUG = new DataColumn("AUGUST", typeof(string));
                dcSEP = new DataColumn("SEPTEMBER", typeof(string));
                dcOCT = new DataColumn("OCTOBER", typeof(string));
                dcNOV = new DataColumn("NOVEMBER", typeof(string));
                dcDEC = new DataColumn("DECEMBER", typeof(string));
                dt = new DataTable();
                dtttl = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dcJAN);
                dt.Columns.Add(dcFEB);
                dt.Columns.Add(dcMAR);
                dt.Columns.Add(dcAPR);
                dt.Columns.Add(dcMAY);
                dt.Columns.Add(dcJUN);
                dt.Columns.Add(dcJULY);
                dt.Columns.Add(dcAUG);
                dt.Columns.Add(dcSEP);
                dt.Columns.Add(dcOCT);
                dt.Columns.Add(dcNOV);
                dt.Columns.Add(dcDEC);

                dt.Columns.Add(dtttl);


                gvsummaryreport.DataSource = dt;


                List<string> ls = new List<string>();
                ls.Add("2014");
                ls.Add("2015");
                ls.Add("2016");


                DataTable dtr = new DataTable();
                for (int y1 = 0; y1 < ls.Count(); y1++)
                {
                    Int32 _sum = 0;
                    dtr = bal.GETWKPLLISTBYMONTHANDYEAR("getmonthwisetotalqtybyyear", ls[y1].ToString());
                    if (dtr.Rows.Count > 0)
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = ls[y1].ToString();

                        for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                        {

                            int mx = 0;
                            mx = gvsummaryreport.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                            dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                            //int mx = 0;
                            //mx = dataGridView2.Columns[getwaist_INSEAM[g].waist.ToString().Trim()].Index;
                            ////dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                            ////dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                            ////dr[mx + 1] = _totalinseamwiseqty;
                            _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                        }
                        dt.Rows.Add(dr);
                        dr["TOTAL"] = _sum;

                    }
                }

                gvsummaryreport.DataSource = dt;
                Common.gridcolor2(gvsummaryreport);
            }

        }

        private void BIND_MONTHWISETOTALQTY_summaryreport_master()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvsummary_master.DataSource = dt;

            dt = bal.GETBRANDNAME_PRODUCTION("getmonthwisetotalqty");
            if (dt.Rows.Count > 0)
            {
                DataColumn dc1 = new DataColumn();
                DataColumn dcJAN = new DataColumn();
                DataColumn dcFEB = new DataColumn();
                DataColumn dcMAR = new DataColumn();
                DataColumn dcAPR = new DataColumn();
                DataColumn dcMAY = new DataColumn();
                DataColumn dcJUN = new DataColumn();
                DataColumn dcJULY = new DataColumn();
                DataColumn dcAUG = new DataColumn();
                DataColumn dcSEP = new DataColumn();
                DataColumn dcOCT = new DataColumn();
                DataColumn dcNOV = new DataColumn();
                DataColumn dcDEC = new DataColumn();
                DataColumn dtttl = new DataColumn();

                dc1 = new DataColumn("YEAR/MONTH", typeof(string));
                dcJAN = new DataColumn("JAN", typeof(string));
                dcFEB = new DataColumn("FEB", typeof(string));
                dcMAR = new DataColumn("MAR", typeof(string));
                dcAPR = new DataColumn("APR", typeof(string));
                dcMAY = new DataColumn("MAY", typeof(string));
                dcJUN = new DataColumn("JUN", typeof(string));
                dcJULY = new DataColumn("JUL", typeof(string));
                dcAUG = new DataColumn("AUG", typeof(string));
                dcSEP = new DataColumn("SEP", typeof(string));
                dcOCT = new DataColumn("OCT", typeof(string));
                dcNOV = new DataColumn("NOV", typeof(string));
                dcDEC = new DataColumn("DEC", typeof(string));
                dt = new DataTable();
                dtttl = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dcJAN);
                dt.Columns.Add(dcFEB);
                dt.Columns.Add(dcMAR);
                dt.Columns.Add(dcAPR);
                dt.Columns.Add(dcMAY);
                dt.Columns.Add(dcJUN);
                dt.Columns.Add(dcJULY);
                dt.Columns.Add(dcAUG);
                dt.Columns.Add(dcSEP);
                dt.Columns.Add(dcOCT);
                dt.Columns.Add(dcNOV);
                dt.Columns.Add(dcDEC);

                dt.Columns.Add(dtttl);


                gvsummary_master.DataSource = dt;


                List<string> ls = new List<string>();
                ls.Add("2014");
                ls.Add("2015");
                ls.Add("2016");
                ls.Add("2017");
                ls.Add("2018");


                DataTable dtr = new DataTable();
                for (int y1 = 0; y1 < ls.Count(); y1++)
                {
                    Int32 _sum = 0;
                    dtr = bal.GETWKPLLISTBYMONTHANDYEAR("getmonthwisetotalqtybyyear", ls[y1].ToString());
                    if (dtr.Rows.Count > 0)
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = ls[y1].ToString();

                        for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                        {

                            int mx = 0;
                            mx = gvsummary_master.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                            dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                            _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                        }
                        dt.Rows.Add(dr);
                        dr["TOTAL"] = _sum;

                    }
                }

                gvsummary_master.DataSource = dt;
                Common.gridcolor2(gvsummary_master);
                pnlsummarymaster.Visible = true;
                pnlsummarymaster.BringToFront();
            }

        }
        private void BIND_MONTHWISETOTALQTY_summaryreport_master_UNPLANNED()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvsummaryreport.DataSource = dt;

            dt = bal.GETBRANDNAME_PRODUCTION("getmonthwisetotalqty_UNPLANNED");
            if (dt.Rows.Count > 0)
            {
                DataColumn dc1 = new DataColumn();
                DataColumn dcJAN = new DataColumn();
                DataColumn dcFEB = new DataColumn();
                DataColumn dcMAR = new DataColumn();
                DataColumn dcAPR = new DataColumn();
                DataColumn dcMAY = new DataColumn();
                DataColumn dcJUN = new DataColumn();
                DataColumn dcJULY = new DataColumn();
                DataColumn dcAUG = new DataColumn();
                DataColumn dcSEP = new DataColumn();
                DataColumn dcOCT = new DataColumn();
                DataColumn dcNOV = new DataColumn();
                DataColumn dcDEC = new DataColumn();
                DataColumn dtttl = new DataColumn();

                dc1 = new DataColumn("YEAR/MONTH", typeof(string));
                dcJAN = new DataColumn("JAN", typeof(string));
                dcFEB = new DataColumn("FAB", typeof(string));
                dcMAR = new DataColumn("MARCH", typeof(string));
                dcAPR = new DataColumn("APR", typeof(string));
                dcMAY = new DataColumn("MAY", typeof(string));
                dcJUN = new DataColumn("JUN", typeof(string));
                dcJULY = new DataColumn("JULY", typeof(string));
                dcAUG = new DataColumn("AUG", typeof(string));
                dcSEP = new DataColumn("SEP", typeof(string));
                dcOCT = new DataColumn("OCT", typeof(string));
                dcNOV = new DataColumn("NOV", typeof(string));
                dcDEC = new DataColumn("DEC", typeof(string));
                dt = new DataTable();
                dtttl = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dcJAN);
                dt.Columns.Add(dcFEB);
                dt.Columns.Add(dcMAR);
                dt.Columns.Add(dcAPR);
                dt.Columns.Add(dcMAY);
                dt.Columns.Add(dcJUN);
                dt.Columns.Add(dcJULY);
                dt.Columns.Add(dcAUG);
                dt.Columns.Add(dcSEP);
                dt.Columns.Add(dcOCT);
                dt.Columns.Add(dcNOV);
                dt.Columns.Add(dcDEC);

                dt.Columns.Add(dtttl);


                gvsummaryreport.DataSource = dt;


                List<string> ls = new List<string>();
                ls.Add("2014");
                ls.Add("2015");
                ls.Add("2016");


                DataTable dtr = new DataTable();
                for (int y1 = 0; y1 < ls.Count(); y1++)
                {
                    Int32 _sum = 0;
                    dtr = bal.GETWKPLLISTBYMONTHANDYEAR("getmonthwisetotalqtybyyear_UNPLANNED", ls[y1].ToString());
                    if (dtr.Rows.Count > 0)
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = ls[y1].ToString();

                        for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                        {

                            int mx = 0;
                            mx = gvsummaryreport.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                            dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                            _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                        }
                        dt.Rows.Add(dr);
                        dr["TOTAL"] = _sum;

                    }
                }

                gvsummaryreport.DataSource = dt;
                Common.gridcolor2(gvsummaryreport);

                if (dt.Rows.Count > 0)
                {
                    pnlsummarymaster_planning.Visible = true;
                }

            }

        }
        private void gvpomasterchart_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        private bool Validation_FactorywiseWeeklyPL()
        {
            bool flag = false;

            try
            {
                Int32 _cp = 0;
                //_cp = Common.getfactorywisecapacity(Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));

                BAL_booking bal = new BAL_booking();
                DataTable dtcheckqty = new DataTable();
                dtcheckqty = null;
                Int32 _BALQTYTOPLAN = 0;
                Int32 _POQTY = 0;
                dtcheckqty = bal.getpoprocesschart("checkpointplannedqty", Convert.ToInt32(cmbweeklyplandate.SelectedValue.ToString()), Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));

                DataTable dtcheckqty1 = new DataTable();
                dtcheckqty1 = null;
                dtcheckqty1 = bal.getpolistbypoid("checkpointplannedqty1", Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));
                if (dtcheckqty.Rows.Count > 0 && dtcheckqty.Rows[0][0].ToString() != "")
                {
                    _POQTY = Convert.ToInt32(dtcheckqty.Rows[0]["POQTY"].ToString());

                    if (dtcheckqty1.Rows.Count > 0 && dtcheckqty1.Rows[0][0].ToString() != "")
                    {
                        _cp = Convert.ToInt32(dtcheckqty1.Rows[0]["linecapacity"].ToString());
                        _BALQTYTOPLAN = Convert.ToInt32(dtcheckqty1.Rows[0]["linecapacity"].ToString()) - _POQTY;
                    }


                    if (Convert.ToInt32(lblselectedfactorylinecpvalue.Text) <= _BALQTYTOPLAN)
                    {
                        flag = true;

                        //if (gvpomasterchart.SelectedRows.Count > 0)
                        //{
                        //Int32 _POQTY = 0;
                        //for (int k = 0; k < gvpomasterchart.SelectedRows.Count; k++)
                        //{
                        //    int selectedIndex = gvpomasterchart.SelectedRows[k].Index;
                        //    int rowID = int.Parse(gvpomasterchart.Rows[selectedIndex].Cells["poid"].Value.ToString());
                        //    _POQTY = _POQTY + Convert.ToInt32(gvpomasterchart.Rows[selectedIndex].Cells["POQTY"].Value.ToString());

                        //}

                        //Int32 _AVAILABLEQTYSPACE = 0;
                        //_AVAILABLEQTYSPACE = _cp - (Convert.ToInt32(lblselectedfactorylinecpvalue.Text));

                        //if (_AVAILABLEQTYSPACE >= _POQTY)
                        //{
                        //    flag = true;
                        //}
                        //else
                        //{
                        //    flag = false;
                        //    MessageBox.Show("SELECTED WEEK PLAN NOT ALLOWED IN " + cmbplnfactoryname.Text.Trim() + "FACTORY  '' SELECTED POQTY '' CAPACITY OVERFLOW, PLZ CHECK WK LIST", "PRODUCTION CAPACITY", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        //}
                        //}
                    }
                    else
                    {
                        flag = false;
                        MessageBox.Show("SELECTED WEEK PLAN NOT ALLOWED IN " + cmbplnfactoryname.Text.Trim() + "    LINE CAPACITY , PLZ LINE CAPACITY ", "PRODUCTION LINE CAPACITY", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else { flag = true; }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private void btncreateplanning_Click(object sender, EventArgs e)
        {
            if (Validation_FactorywiseWeeklyPL().Equals(true))
            {
                if (gvpomasterchart.SelectedRows.Count > 0)
                {
                    if (cmbplnfactoryname.Text.Trim().ToUpper() != "")
                    {
                        updateplanning_NEWPLANDATE(cmbplnfactoryname.Text.Trim(), cmbweeklyplandate.Text.Trim());

                        planning_status();

                        UPDATEWKNO(Convert.ToInt32(cmbweeklyplandate.SelectedValue.ToString()));
                        btnsearch1.PerformClick();
                        MessageBox.Show(cmbplnfactoryname.Text + "  SELECTED PO LIST PLANNED SUCCESSFULLY");
                    }
                }
                else
                {
                    MessageBox.Show("PLEASE SELECT PO LIST ROW", "SELECT POLIST", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }

            }
        }

        private void UPDATEWKNO(Int32 _wid)
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.UPDATEPO_SHIPPED("updatewkno", _wid);

        }
        public void GETSUMMARY_EXECUTIONDETAILS()
        {
            //DataTable summary = new DataTable();
            //BAL_booking bal = new BAL_booking();
            //gvviewlist.Columns.Clear();
            //gvviewlist.DataSource = null;

            //if (rbtexe_monthwisettqty.Checked == true)
            //{
            //    summary = bal.GETBRANDNAME_PRODUCTION("GETMONTHWISETTLQTY");
            //    gvviewlist.DataSource = summary;

            //}

            //if (rbtexe_monthandfactorywiseqty.Checked == true)
            //{
            //    summary = bal.GETBRANDNAME_PRODUCTION("GETMONTHWISETTLQTY_FACTORYWISE");
            //    gvviewlist.DataSource = summary;

            //}

            //if (rbtexe_wkandfcwisettlqty.Checked == true)
            //{
            //    summary = bal.GETBRANDNAME_PRODUCTION("GETWKWISETTLQTY_FACTORYWISE");
            //    gvviewlist.DataSource = summary;
            //    gvviewlist.Columns["WK PL"].Width = 350;
            //}
            //if (rbtexe_wkplqty.Checked == true)
            //{
            //    summary = bal.GETBRANDNAME_PRODUCTION("GETWKWISETTLQTY");
            //    gvviewlist.DataSource = summary;
            //    gvviewlist.Columns["WK PL"].Width = 350;
            //}


            //Common.gridcolor2(gvviewlist);
            //gvviewlist.Columns["wid"].Visible = false;
            //gvviewlist.EnableHeadersVisualStyles = false;

            //gvviewlist.AllowUserToResizeRows = true;
            //gvviewlist.AllowUserToOrderColumns = true;

            ////gvviewlist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            //gvviewlist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            //gvviewlist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            //gvviewlist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            //gvviewlist.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;

            //gvviewlist.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;
            //gvviewlist.RowsDefaultCellStyle.SelectionBackColor = Color.Black;
            //gvviewlist.RowsDefaultCellStyle.SelectionForeColor = Color.White;

            //gvviewlist.GridColor = Color.Black;
            //gvviewlist.BorderStyle = BorderStyle.FixedSingle;
            //gvviewlist.CellBorderStyle =
            //    DataGridViewCellBorderStyle.Single;
            //gvviewlist.RowHeadersBorderStyle =
            //    DataGridViewHeaderBorderStyle.Single;
            //gvviewlist.ColumnHeadersBorderStyle =
            //    DataGridViewHeaderBorderStyle.Single;

            //DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            //gvviewlist.Columns.Add(btn);
            //btn.HeaderText = "Details";
            //btn.Text = "Click Me";
            //btn.Name = "btnshowdetails";
            //btn.UseColumnTextForButtonValue = true;


            //foreach (DataGridViewRow row in gvviewlist.Rows)
            //{
            //    row.Height = 50;
            //}
        }
        public void GETSUMMARY_EXECUTIONDETAILS_summaryReport()
        {
            DataTable summary = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvsummary_master.DataSource = null;
            pnlsummarymaster.Visible = false;

            if (rbtmaster_monthlyqty_summary.Checked == true)
            {
                //if (chkmastermonth.Checked == true)
                //{
                pnlsummarymaster.Visible = true;
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("getmonthwisettlqtybaseongarmentdeleverdate", ddlmasterselectmonth.Text.Trim());
                gvsummary_master.DataSource = summary;


                //}
            }

            if (rbtmonthlyfactorywiseqty_summary.Checked == true)
            {
                pnlsummarymaster.Visible = true;
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("GETMONTHWISETTLQTY_FACTORYWISE1", ddlmasterselectmonth.Text.Trim());
                gvsummary_master.DataSource = summary;
                //gvsummary_master.Columns["WID"].Visible = false;
            }

            if (rbtwk_factorywiseqty.Checked == true)
            {
                pnlsummarymaster.Visible = true;
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("WK_WISETTLQTYANDFACTORYPERGMTDATE", ddlmasterselectmonth.Text.Trim());
                gvsummary_master.DataSource = summary;
                gvsummary_master.Columns["WID"].Visible = false;
            }
            if (rbtwkpl_summaryqty.Checked == true)
            {
                pnlsummarymaster.Visible = true;
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("GETWKWISETTLQTY_MASTERPERMONTHLY", ddlmasterselectmonth.Text.Trim());
                gvsummary_master.DataSource = summary;
                gvsummary_master.Columns["WID"].Visible = false;
            }
            if (rbtbrandttlqty.Checked == true)
            {
                pnlsummarymaster.Visible = true;
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("brandwisettlqty_master", ddlmasterselectmonth.Text.Trim());
                gvsummary_master.DataSource = summary;
            }
            if (rbtsearsonttlqty.Checked == true)
            {
                pnlsummarymaster.Visible = true;
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("seasonwisettlqty_master", ddlmasterselectmonth.Text.Trim());
                gvsummary_master.DataSource = summary;
            }
            if (rbtproductttlqty.Checked == true)
            {
                pnlsummarymaster.Visible = true;
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("productwisettlqty_master", ddlmasterselectmonth.Text.Trim());
                gvsummary_master.DataSource = summary;

            }
            if (rbtmonthandyearwisettqty.Checked == true)
            {
                pnlsummarymaster.Visible = true;

                BIND_MONTHWISETOTALQTY_summaryreport_master();
            }


            gvsummary_master.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;
            gvsummary_master.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvsummary_master.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvsummary_master.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;

            gvsummary_master.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;
            gvsummary_master.RowsDefaultCellStyle.SelectionBackColor = Color.Black;
            gvsummary_master.RowsDefaultCellStyle.SelectionForeColor = Color.White;

            gvsummary_master.GridColor = Color.Black;
            gvsummary_master.BorderStyle = BorderStyle.FixedSingle;
            gvsummary_master.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            gvsummary_master.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            gvsummary_master.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
        }

        public void GETSUMMARY_EXECUTIONDETAILS_summaryReport_UNPLANNED()
        {
            DataTable summary = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvsummaryreport.DataSource = null;

            if (rbtmonthly_unplanned.Checked == true)
            {
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("getmonthwisettlqtybaseongarmentdeleverdate_unplanned", ddlselectmonth.Text.Trim());
                gvsummaryreport.DataSource = summary;
                Common.gridcolor2(gvsummaryreport);

                if (summary.Rows.Count > 0)
                {
                    pnlsummarymaster_planning.Visible = true;
                }


            }

            if (rbtmonthlyfcywise_unplann.Checked == true)
            {
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("GETMONTHWISETTLQTY_FACTORYWISE1_UNPLANNED", ddlselectmonth.Text.Trim());
                gvsummaryreport.DataSource = summary;
                Common.gridcolor2(gvsummaryreport);

                if (summary.Rows.Count > 0)
                {
                    pnlsummarymaster_planning.Visible = true;
                }
            }

            if (rbtwkfcy_unplanned.Checked == true)
            {
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("WK_WISETTLQTYANDFACTORYPERGMTDATE_UNPLANNED", ddlselectmonth.Text.Trim());
                gvsummaryreport.DataSource = summary;
                Common.gridcolor2(gvsummaryreport);

                if (summary.Rows.Count > 0)
                {
                    pnlsummarymaster_planning.Visible = true;
                }
            }
            if (rbtwk_unplann.Checked == true)
            {
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("GETWKWISETTLQTY_MASTERPERMONTHLY_UNPLANNED", ddlselectmonth.Text.Trim());
                gvsummaryreport.DataSource = summary;
                Common.gridcolor2(gvsummaryreport);

                if (summary.Rows.Count > 0)
                {
                    pnlsummarymaster_planning.Visible = true;
                }
            }
            if (rbtbrandwisettlqty_unplanned.Checked == true)
            {
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("brandwisettlqty_master_UNPLANNED", ddlselectmonth.Text.Trim());
                gvsummaryreport.DataSource = summary;
                Common.gridcolor2(gvsummaryreport);

                if (summary.Rows.Count > 0)
                {
                    pnlsummarymaster_planning.Visible = true;
                }
            }
            if (rbtsearson_unplanned.Checked == true)
            {
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("seasonwisettlqty_master_UNPLANNED", ddlselectmonth.Text.Trim());
                gvsummaryreport.DataSource = summary;
                Common.gridcolor2(gvsummaryreport);

                if (summary.Rows.Count > 0)
                {
                    pnlsummarymaster_planning.Visible = true;
                }
            }
            if (rbtproductwise_unplanned.Checked == true)
            {
                summary = bal.GETWKPLLISTBYMONTHANDYEAR("productwisettlqty_master_UNPLANEED", ddlselectmonth.Text.Trim());
                gvsummaryreport.DataSource = summary;
                Common.gridcolor2(gvsummaryreport);

                if (summary.Rows.Count > 0)
                {
                    pnlsummarymaster_planning.Visible = true;
                }
            }
            if (rbtmonthlyandyear_unplanned.Checked == true)
            {
                BIND_MONTHWISETOTALQTY_summaryreport_master_UNPLANNED();

            }



        }
        private void rbtexe_monthwisettqty_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS();
        }

        private void rbtexe_monthandfactorywiseqty_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS();
        }

        private void rbtexe_wkplqty_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS();
        }

        private void rbtexe_wkandfcwisettlqty_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS();
        }

        private void gvviewlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //BAL_booking bal = new BAL_booking();
            //pnlclosingweek.Visible = false;
            //if (e.ColumnIndex == gvviewlist.Columns["btnshowdetails"].Index && e.RowIndex >= 0)
            //{
            //    Int32 _id = 0;
            //    _id = Convert.ToInt32(gvviewlist["wid", e.RowIndex].Value.ToString());

            //    lblproductionid.Text = _id.ToString();

            //    DataTable dtwkid = new DataTable();
            //    dtwkid = bal.Balanceqtybypocontrolchart("GETPOLISTBYWKNO", _id);


            //    gvexe.DataSource = dtwkid;
            //    Common.gridcolor1(gvexe);
            //    pnlfinalexe.Visible = true;
            //    panel16.Visible = true;
            //    pnlfinalexe.BringToFront();

            //}
            //if (e.ColumnIndex == gvviewlist.Columns["btnweekreport"].Index && e.RowIndex >= 0)
            //{
            //    Int32 _id = 0;
            //    _id = Convert.ToInt32(gvviewlist["wid", e.RowIndex].Value.ToString());
            //    MessageBox.Show("UNDER PROGRESS");
            //}

            //if (e.ColumnIndex == gvviewlist.Columns["btnclosedweek"].Index && e.RowIndex >= 0)
            //{
            //    Int32 _id = 0;
            //    _id = Convert.ToInt32(gvviewlist["wid", e.RowIndex].Value.ToString());

            //    pnlclosingweek.Visible = true;
            //    LBLCLOSINGWKNAME.Text = gvviewlist["WEEK", e.RowIndex].Value.ToString();

            //}

        }

        private void btnexe_closed_Click(object sender, EventArgs e)
        {


        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btnback_Click(object sender, EventArgs e)
        {
            //pnlfinalexe.Visible = false;
            panel16.Visible = true;

        }

        private void gvexe_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            //if (checkBox7.Checked == true)
            //{
            //    pnlfinalexe_sendingmail.Visible = true;
            //    pnlfinalexe_sendingmail.BringToFront();
            //}

            //else if (checkBox7.Checked == false)
            //{
            //    pnlfinalexe_sendingmail.Visible = false;

            //}
        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {

            //if (checkBox8.Checked == true)
            //{
            //    pnlfinalexe_changedate.Visible = true;
            //    pnlfinalexe_changedate.BringToFront();

            //}
            //else if (checkBox8.Checked == false)
            //{
            //    pnlfinalexe_changedate.Visible = false;

            //}
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            //if (checkBox6.Checked == true)
            //{
            //    pnlfinalexe_handoverdate.Visible = true;
            //    pnlfinalexe_handoverdate.BringToFront();

            //}

            //else if (checkBox6.Checked == false)
            //{
            //    pnlfinalexe_handoverdate.Visible = false;

            //}
        }

        private void checkBox10_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnexe_changedate_Click(object sender, EventArgs e)
        {
            if (Validation_isApproval_exe().Equals(true))
            {
                for (int i = 0; i < gvexe.SelectedRows.Count; i++)
                {
                    Int32 _HITID = Convert.ToInt32(gvexe.SelectedRows[i].Cells["HITID"].Value);
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = bal.Getsubcategorynamebyid2("getdetailsbyPOID_mail", _HITID);
                    if (dt.Rows.Count > 0)
                    {
                        UPDATENEWPLANDATE_exe("UPDATENEWPLANDATE", _HITID);
                    }
                }
            }
        }

        private void btnexe_sendingmail_Click(object sender, EventArgs e)
        {
            //    for (int i = 0; i < gvexe.SelectedRows.Count; i++)
            //    {
            //        Int32 _HITID = Convert.ToInt32(gvexe.SelectedRows[i].Cells["HITID"].Value);
            //        BAL_booking bal = new BAL_booking();
            //        DataTable dt = new DataTable();
            //        dt = bal.Getsubcategorynamebyid2("getdetailsbyPOID_mail", _HITID);
            //        if (dt.Rows.Count > 0)
            //        {
            //            sendingmailtomerchandiser_exe(_HITID, dt);
            //        }
            //    }
            //}

            //private void btnexe_handoverdateupdate_Click(object sender, EventArgs e)
            //{
            //    App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //    if (gvexe.SelectedRows.Count > 0)
            //    {
            //        for (int k = 0; k < gvexe.SelectedRows.Count; k++)
            //        {
            //            int selectedIndex = gvexe.SelectedRows[k].Index;
            //            Int32 _HITID = Convert.ToInt32(gvexe.Rows[selectedIndex].Cells["HITID"].Value.ToString());

            //            var get = (from x in context.poplandetails
            //                       where x.hitid == _HITID
            //                       select x).ToList();
            //            if (get.Count() > 0)
            //            {
            //                foreach (App_Code.poplandetail sm in get)
            //                {
            //                    sm.stichinghandoverdate = Convert.ToDateTime(dtpexe_swdate.Text.Trim()).ToString("dd/MMM/yyyy").ToString();
            //                    sm.pkinghandoverdate = Convert.ToDateTime(dtpexe_pkhandoverdate.Text.Trim()).ToString("dd/MMM/yyyy").ToString();
            //                    sm.RDHOVERDATE = Convert.ToDateTime(dtpexe_rdhandoverdate.Text.Trim()).ToString("dd/MMM/yyyy").ToString();
            //                    sm.finishinghandoverdate = Convert.ToDateTime(dtpexe_fininghoverdate.Text.Trim()).ToString("dd/MMM/yyyy").ToString();
            //                    context.SubmitChanges();
            //                }
            //            }

            //        }
            //        MessageBox.Show("SELECTED ROW'S UPDATED SUCCESSFULLY");
            //        checkBox6.Checked = false;
            //        gvexe.DataSource = null;
            //        if (radioButton1.Checked == true)
            //        {
            //            BIND_FACTORYANDLINEWISETOTALPOLIST1(Convert.ToInt32(lblproductionid.Text));
            //        }
            //        else if (radioButton1.Checked == false)
            //        {
            //            gvexe.DataSource = null;
            //        }
            //    }

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (gvexe.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvexe.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvexe.SelectedRows[k].Index;
                    int _etno = int.Parse(gvexe.Rows[selectedIndex].Cells["ETNO"].Value.ToString());
                    int _totalcutpkt = Convert.ToInt32(gvexe.Rows[selectedIndex].Cells["CUT PKT"].Value.ToString());
                    string _additional = (gvexe.Rows[selectedIndex].Cells["ADDITINAL"].Value.ToString()).ToUpper();
                    string _wbantype = (gvexe.Rows[selectedIndex].Cells["W/B TYPE"].Value.ToString()).ToUpper();
                    string _seam = (gvexe.Rows[selectedIndex].Cells["seam"].Value.ToString()).ToUpper();
                    string _FrontPocket = (gvexe.Rows[selectedIndex].Cells["Front Pocket"].Value.ToString()).ToUpper();
                    //Front Pocket
                    var get = (from x in context.samplestyledetails
                               where x.etno == _etno
                               select x).ToList();
                    if (get.Count() > 0)
                    {
                        foreach (App_Code.samplestyledetail sm in get)
                        {
                            sm.additional = _additional;
                            sm.wbantype = _wbantype;
                            sm.totalcutpkt = _totalcutpkt;
                            sm.seam = _seam.ToUpper();
                            sm.frntpocket = _FrontPocket.ToUpper();
                            context.SubmitChanges();
                        }
                    }

                }
                MessageBox.Show("Style Detail Updated");
            }
        }



        private void rbtmasterexfcydate_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtmasterexfcydate.Checked == true)
            {
                dtpmasterfrom.Enabled = true; dtpmasterto.Enabled = true; dtpmasterto.Focus();
            }
            else if (rbtmasterexfcydate.Checked == false)
            {
                dtpmasterfrom.Enabled = false; dtpmasterto.Enabled = false;
            }
        }


        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtmaster_monthlyqty_summary_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport();
        }

        private void rbtwk_factorywiseqty_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport();
        }

        private void rbtwkpl_summaryqty_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport();
        }

        private void rbtmonthlyfactorywiseqty_summary_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pnlsummarymaster.Visible = false;
        }

        private void rbtmonthandyearwisettqty_CheckedChanged(object sender, EventArgs e)
        {
            BIND_MONTHWISETOTALQTY_summaryreport_master();

        }

        private void rbtmonthandyearwisettqty_CheckedChanged_1(object sender, EventArgs e)
        {
            BIND_MONTHWISETOTALQTY_summaryreport_master();
        }

        private void gvsummary_master_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (rbtmonthandyearwisettqty.Checked == true)
            {
                string _Month = string.Empty;
                string _Year = string.Empty;

                if (e.RowIndex > 0)
                {
                    _Month = Convert.ToString(gvsummary_master.Columns[e.ColumnIndex].HeaderText.Trim());
                    _Year = Convert.ToString(gvsummary_master.Rows[e.RowIndex].Cells[0].Value.ToString());
                    PNLMONTHLYQTYLIST.Visible = true;
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            PNLMONTHLYQTYLIST.Visible = true;
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void gvsummary_master_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void rbtbrandttlqty_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport();
        }

        private void rbtsearsonttlqty_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport();
        }

        private void rbtproductttlqty_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport();
        }
        public void planning_status()
        {
            lblselectedfactorywisettlqty.Text = "0";
            LBLPLANNEDQTY.Text = "0";
            if (cmbplnfactoryname.Text != "System.Data.DataRowView")
            {
                BAL_booking bal = new BAL_booking();
                DataTable dtcheckqty = new DataTable();
                dtcheckqty = null;
                dtcheckqty = bal.getpoprocesschart("checkpointplannedqty", Convert.ToInt32(cmbweeklyplandate.SelectedValue.ToString()), Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));

                DataTable dtcheckqty1 = new DataTable();
                dtcheckqty1 = null;
                dtcheckqty1 = bal.getpolistbypoid("checkpointplannedqty1", Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));
                lblselectedfactorycapacity.Text = "TOTAL CAPACITY : " + dtcheckqty1.Rows[0]["linecapacity"].ToString();

                Int32 _POQTY = 0;
                if (dtcheckqty.Rows.Count > 0) { _POQTY = Convert.ToInt32(dtcheckqty.Rows[0]["POQTY"].ToString()); }

                Int32 _PLANNEDQTY = 0;
                if (dtcheckqty.Rows.Count > 0) { _PLANNEDQTY = Convert.ToInt32(dtcheckqty.Rows[0]["POQTY"].ToString()); }

                Int32 _BALQTYTOPLAN = 0;
                _BALQTYTOPLAN = Convert.ToInt32(dtcheckqty1.Rows[0]["linecapacity"].ToString()) - _POQTY;
                if (dtcheckqty.Rows.Count > 0)
                {
                    lblselectedfactorywisettlqty.Text = "AVAILABLE SPACE : " + _BALQTYTOPLAN.ToString();
                    LBLPLANNEDQTY.Text = "PLANNED QTY : " + _PLANNEDQTY.ToString();
                }
            }
        }
        private void cmbplnfactoryname_SelectedIndexChanged(object sender, EventArgs e)
        {

            lblselectedfactorywisettlqty.Text = "0";
            LBLPLANNEDQTY.Text = "0";
            if (cmbplnfactoryname.Text != "System.Data.DataRowView")
            {
                BAL_booking bal = new BAL_booking();
                DataTable dtcheckqty = new DataTable();
                dtcheckqty = null;
                dtcheckqty = bal.getpoprocesschart("checkpointplannedqty", Convert.ToInt32(cmbweeklyplandate.SelectedValue.ToString()), Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));

                DataTable dtcheckqty1 = new DataTable();
                dtcheckqty1 = null;
                dtcheckqty1 = bal.getpolistbypoid("checkpointplannedqty1", Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));
                if (dtcheckqty1.Rows.Count > 0)
                {
                    lblselectedfactorycapacity.Text = "TOTAL CAPACITY : " + dtcheckqty1.Rows[0]["linecapacity"].ToString();

                    Int32 _POQTY = 0;
                    if (dtcheckqty.Rows.Count > 0 && dtcheckqty.Rows[0][0].ToString() != "") { _POQTY = Convert.ToInt32(dtcheckqty.Rows[0]["POQTY"].ToString()); }

                    Int32 _PLANNEDQTY = 0;
                    if (dtcheckqty.Rows.Count > 0 && dtcheckqty.Rows[0][0].ToString() != "") { _PLANNEDQTY = Convert.ToInt32(dtcheckqty.Rows[0]["POQTY"].ToString()); }

                    Int32 _BALQTYTOPLAN = 0;
                    _BALQTYTOPLAN = Convert.ToInt32(dtcheckqty1.Rows[0]["linecapacity"].ToString()) - _POQTY;
                    if (dtcheckqty.Rows.Count > 0)
                    {
                        lblselectedfactorywisettlqty.Text = "AVAILABLE SPACE : " + _BALQTYTOPLAN.ToString();
                        LBLPLANNEDQTY.Text = "PLANNED QTY : " + _PLANNEDQTY.ToString();
                    }
                }
            }
        }

        private void gvpomasterchart_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber1 = 0;
            decimal sumNumbers1 = 0;

            for (int i = 0; i < gvpomasterchart.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber1 = Convert.ToDecimal(gvpomasterchart.SelectedCells[i].Value.ToString());
                    sumNumbers1 += nextNumber1;


                }
                catch (Exception)
                {
                    //throw;
                }
            }
            LBLPLANNINGQTY.Text = sumNumbers1.ToString();



            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvpomasterchart.SelectedRows.Count; i++)
            {
                try
                {
                    Int32 _index = gvpomasterchart.SelectedRows[i].Index;
                    //Int32 _index = gvpomasterchart.SelectedCells[i].RowIndex;
                    //nextNumber = Convert.ToDecimal(gvpomasterchart.SelectedCells[i].Value.ToString());

                    nextNumber = Convert.ToDecimal(gvpomasterchart.Rows[_index].Cells["POQTY"].Value.ToString());
                    sumNumbers += nextNumber;


                }
                catch (Exception)
                {
                    //throw;
                }
            }

            lblselectedfactorylinecpvalue.Text = sumNumbers.ToString();


            lblselectedfactorywisettlqty.Text = "0";
            LBLPLANNEDQTY.Text = "0";
            if (cmbplnfactoryname.Text != "System.Data.DataRowView")
            {
                BAL_booking bal = new BAL_booking();
                DataTable dtcheckqty = new DataTable();
                dtcheckqty = null;
                dtcheckqty = bal.getpoprocesschart("checkpointplannedqty", Convert.ToInt32(cmbweeklyplandate.SelectedValue.ToString()), Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));
                if (dtcheckqty.Rows.Count > 0)
                {
                    DataTable dtcheckqty1 = new DataTable();
                    dtcheckqty1 = null;
                    dtcheckqty1 = bal.getpolistbypoid("checkpointplannedqty1", Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));
                    if (dtcheckqty1.Rows.Count > 0)
                    {
                        lblselectedfactorycapacity.Text = "TOTAL CAPACITY : " + dtcheckqty1.Rows[0]["linecapacity"].ToString();

                        Int32 _POQTY = 0;
                        if (dtcheckqty.Rows.Count > 0 && dtcheckqty.Rows[0][0].ToString() != "") { _POQTY = Convert.ToInt32(dtcheckqty.Rows[0]["POQTY"].ToString()); }

                        Int32 _PLANNEDQTY = 0;
                        if (dtcheckqty.Rows.Count > 0 && dtcheckqty.Rows[0][0].ToString() != "") { _PLANNEDQTY = Convert.ToInt32(dtcheckqty.Rows[0]["POQTY"].ToString()); }

                        Int32 _BALQTYTOPLAN = 0;
                        _BALQTYTOPLAN = Convert.ToInt32(dtcheckqty1.Rows[0]["linecapacity"].ToString()) - _POQTY;
                        if (dtcheckqty.Rows.Count > 0 && dtcheckqty.Rows[0][0].ToString() != "")
                        {
                            lblselectedfactorywisettlqty.Text = "AVAILABLE SPACE : " + _BALQTYTOPLAN.ToString();
                            LBLPLANNEDQTY.Text = "PLANNED QTY : " + _PLANNEDQTY.ToString();
                        }
                    }
                }
            }
            //lbltotalpoqty.Text = sumNumbers.ToString();
        }
        private void btncmvalue_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            foreach (DataGridViewRow rw in gvpomasterchart.Rows)
            {
                this.Enabled = false;
                gvpomasterchart.Enabled = false;
                decimal _CMVAL = decimal.Zero;
                _CMVAL = Convert.ToDecimal(rw.Cells["CM VAL"].Value.ToString());
                var update = (from x in context.styleordernumbers
                              where x.styleorderid == Convert.ToInt32(rw.Cells["BOOK NO"].Value.ToString())
                              select x).ToList();
                if (update.Count() > 0)
                {
                    foreach (App_Code.styleordernumber sm in update)
                    {
                        sm.CM_value = _CMVAL.ToString();
                        sm.cmdate = DateTime.Now;
                        context.SubmitChanges();
                    }

                }
            }
            this.Enabled = true; gvpomasterchart.Enabled = true;
            MessageBox.Show("CM VALUE UPDATE SUCCESSFULLY");
        }

        public void POLISTUPDATEFREEZ()
        {
            if (gvunfreepolist.Rows.Count > 0)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                App_Code.productionplanningdetailsList plist = new garment_erp2.App_Code.productionplanningdetailsList()
                {
                    datetime = DateTime.Now,
                    isactive = true,
                    regid = Common.UserID,
                    status = "FREEZ",
                    plannedstatus = "OPEN",

                };
                context.productionplanningdetailsLists.InsertOnSubmit(plist);
                context.SubmitChanges();

                for (int k = 0; k < gvunfreepolist.Rows.Count; k++)
                {

                    int rowID = int.Parse(gvunfreepolist.Rows[k].Cells["POID"].Value.ToString());

                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    DataTable dt1 = new DataTable();
                    dt1 = bal.UPDATEPLANNINGID1("UPDATEPLANNINGID1", plist.planningid, rowID);

                    dt = bal.UPDATEPLANNINGID("UPDATEPLANNINGID", plist.planningid);


                }
            }

            GETUNFREEZPOLIST();

        }
        public void GETUNFREEZPOLIST()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvunfreepolist.DataSource = dt;
            dt = bal.getallpolist("GETUNFREEZPOLIST");
            if (dt.Rows.Count > 0)
            {
                gvunfreepolist.DataSource = dt;
                gvunfreepolist.Columns["preference"].Visible = false;
                Common.gridcolor2(gvunfreepolist);


            }
            UPDATEWEKTOTALQTY();
        }

        private void UPDATEWEKTOTALQTY()
        {
            BAL_booking BAL = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = BAL.GetCategorylistbypocontrolchartlist("TOTALPLANNEDQTYBYWID");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //updateTOTALPLANNEDQTYBYWID
                    dt1 = BAL.createbundleno("updateTOTALPLANNEDQTYBYWID", Convert.ToInt32(dt.Rows[i]["wid"].ToString()), Convert.ToInt32(dt.Rows[i]["PLNQTY"].ToString()));

                }
            }
        }
        private void btnfreez_Click_1(object sender, EventArgs e)
        {
            POLISTUPDATEFREEZ(); bind_viewlist();

        }

        private void gvunfreepolist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void tabControl1_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_ChangeUICues(object sender, UICuesEventArgs e)
        {

        }

        private void rbtmonthly_unplanned_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport_UNPLANNED();
        }

        private void rbtmonthlyfcywise_unplann_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport_UNPLANNED();
        }

        private void rbtwk_unplann_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport_UNPLANNED();
        }

        private void rbtwkfcy_unplanned_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport_UNPLANNED();
        }

        private void rbtmonthlyandyear_unplanned_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport_UNPLANNED();
        }

        private void rbtbrandwisettlqty_unplanned_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport_UNPLANNED();
        }

        private void rbtsearson_unplanned_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport_UNPLANNED();
        }

        private void rbtproductwise_unplanned_CheckedChanged(object sender, EventArgs e)
        {
            GETSUMMARY_EXECUTIONDETAILS_summaryReport_UNPLANNED();
        }

        private void rbtfcywithlinettlpolist_CheckedChanged(object sender, EventArgs e)
        {
            gvexe.DataSource = null;
            if (rbtfcywithlinettlpolist.Checked == true)
            {
                BIND_FACTORYANDLINEWISETOTALPOLIST(Convert.ToInt32(lblproductionid.Text));
            }
            else if (rbtfcywithlinettlpolist.Checked == false)
            {
                gvexe.DataSource = null;
            }
        }

        private void BIND_FACTORYANDLINEWISETOTALPOLIST(Int32 _ID)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            DataColumn dc1 = new DataColumn("PO NO", typeof(string));
            DataColumn dc2 = new DataColumn("BOOK NO", typeof(string));
            DataColumn dc3 = new DataColumn("FCY NAME", typeof(string));
            DataColumn dc4 = new DataColumn("BUYER STYLENO", typeof(string));
            DataColumn dc5 = new DataColumn("MERCHNAME", typeof(string));
            DataColumn dc6 = new DataColumn("BRANDNAME", typeof(string));
            DataColumn dc7 = new DataColumn("BUYER ORDER NO", typeof(string));
            DataColumn dc = new DataColumn("TITAL", typeof(string));
            DataColumn dc8 = new DataColumn("ETF NO", typeof(string));
            DataColumn dc9 = new DataColumn("ET NO", typeof(string));
            DataColumn dc10 = new DataColumn("POQTY", typeof(string));
            DataColumn dc11 = new DataColumn("COLOR", typeof(string));
            DataColumn dc12 = new DataColumn("EX-FACTORY DATE", typeof(string));
            DataColumn dc13 = new DataColumn("PLAN DATE", typeof(string));
            DataColumn dc14 = new DataColumn("W/B TYPE", typeof(string));
            DataColumn dc15 = new DataColumn("FRONT POCKET", typeof(string));
            DataColumn dc16 = new DataColumn("SEAM", typeof(string));
            DataColumn dc17 = new DataColumn("CM VAL", typeof(string));
            DataColumn dc18 = new DataColumn("ADDITINAL", typeof(string));
            DataColumn dc19 = new DataColumn("TOTAL CUT PKT", typeof(string));
            DataColumn dc20 = new DataColumn("SEASON", typeof(string));
            DataColumn dc21 = new DataColumn("MONTH_YEAR", typeof(string));
            DataColumn dc22 = new DataColumn("POID", typeof(string));
            DataColumn dc23 = new DataColumn("WK_PL", typeof(string));
            DataColumn dc24 = new DataColumn("FACTORY LINE", typeof(string));
            DataColumn dc25 = new DataColumn("CUT PKT", typeof(string));

            DataColumn dc26 = new DataColumn("front_overloack", typeof(string));
            DataColumn dc27 = new DataColumn("front_pocket", typeof(string));
            DataColumn dc28 = new DataColumn("backpocket", typeof(string));

            DataColumn dc29 = new DataColumn("zip", typeof(string));
            DataColumn dc30 = new DataColumn("sideseam", typeof(string));
            DataColumn dc31 = new DataColumn("waistbandattach", typeof(string));

            DataColumn dc32 = new DataColumn("hem", typeof(string));
            DataColumn dc33 = new DataColumn("bartack", typeof(string));
            DataColumn dc34 = new DataColumn("checking", typeof(string));

            DataColumn dc35 = new DataColumn("pressing", typeof(string));
            DataColumn dc36 = new DataColumn("taging", typeof(string));

            DataColumn dc38 = new DataColumn("stichinghandoverdate", typeof(string));
            DataColumn dc39 = new DataColumn("finishinghandoverdate", typeof(string));
            DataColumn dc40 = new DataColumn("packinghandoverdate", typeof(string));
            DataColumn dc41 = new DataColumn("RDHOVERDATE", typeof(string));
            DataColumn dc42 = new DataColumn("HITID", typeof(string));

            DataColumn dc43 = new DataColumn("FABRIC ISSUED", typeof(string));
            DataColumn dc44 = new DataColumn("TRIMS ISSUED", typeof(string));
            DataColumn dc45 = new DataColumn("FB INHOUSE", typeof(string));
            DataColumn dc46 = new DataColumn("SW INHOUSE", typeof(string));
            DataColumn dc47 = new DataColumn("PK INHOUSE", typeof(string));
            DataColumn dc48 = new DataColumn("CUT_QTY", typeof(string));
            DataColumn dc49 = new DataColumn("PREFERENCE", typeof(string));



            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataTable dtN = new System.Data.DataTable();

            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);
            dt.Columns.Add(dc3);
            dt.Columns.Add(dc4);
            dt.Columns.Add(dc5);
            dt.Columns.Add(dc);
            dt.Columns.Add(dc6);
            dt.Columns.Add(dc7);
            dt.Columns.Add(dc8);
            dt.Columns.Add(dc9);
            dt.Columns.Add(dc10);
            dt.Columns.Add(dc48);
            dt.Columns.Add(dc11);
            dt.Columns.Add(dc12);
            dt.Columns.Add(dc13);
            dt.Columns.Add(dc14);
            dt.Columns.Add(dc15);
            dt.Columns.Add(dc16);
            dt.Columns.Add(dc17);
            dt.Columns.Add(dc18);
            dt.Columns.Add(dc19);
            dt.Columns.Add(dc20);
            dt.Columns.Add(dc21);
            dt.Columns.Add(dc22);
            dt.Columns.Add(dc23);
            dt.Columns.Add(dc24);
            dt.Columns.Add(dc25);


            dt.Columns.Add(dc26);
            dt.Columns.Add(dc27);
            dt.Columns.Add(dc28);

            dt.Columns.Add(dc29);
            dt.Columns.Add(dc30);
            dt.Columns.Add(dc31);

            dt.Columns.Add(dc32);
            dt.Columns.Add(dc33);
            dt.Columns.Add(dc34);
            dt.Columns.Add(dc35);
            dt.Columns.Add(dc36);

            dt.Columns.Add(dc38);
            dt.Columns.Add(dc39);
            dt.Columns.Add(dc40);
            dt.Columns.Add(dc41);
            dt.Columns.Add(dc42);

            dt.Columns.Add(dc43);
            dt.Columns.Add(dc44);
            dt.Columns.Add(dc45);
            dt.Columns.Add(dc46);
            dt.Columns.Add(dc47); dt.Columns.Add(dc49);


            gvexe.DataSource = dt;
            System.Data.DataTable dtcategory = new System.Data.DataTable();
            dtcategory = null;


            System.Data.DataTable dtPOLIST = new System.Data.DataTable();
            dtPOLIST = null;

            dtcategory = bal.getpolistbypoid("GETWKLISTBYID", Convert.ToInt32(_ID));

            if (dtcategory.Rows.Count > 0)
            {
                Int32 __ROWINDX = 0;
                Int32 _X = 0;
                for (int i = 0; i < dtcategory.Rows.Count; i++)
                {
                    DataRow dr = dt.NewRow();
                    dr["TITAL"] = dtcategory.Rows[i][1].ToString();

                    dt.Rows.Add(dr);


                    dtPOLIST = bal.getpolistbypoid1("GETPOLISTBYWID1", Convert.ToInt32(_ID), dtcategory.Rows[i][1].ToString());
                    //PREFERENCE
                    for (int i1 = 0; i1 < dtPOLIST.Rows.Count; i1++)
                    {
                        DataRow dr11 = dt.NewRow();
                        dr11["PO NO"] = dtPOLIST.Rows[i1]["PONO"].ToString();
                        dr11["FCY NAME"] = dtPOLIST.Rows[i1]["FCY NAME"].ToString();
                        dr11["BRANDNAME"] = dtPOLIST.Rows[i1]["BRANDNAME"].ToString();
                        dr11["MERCHNAME"] = dtPOLIST.Rows[i1]["MERCHNAME"].ToString();
                        dr11["BUYER STYLENO"] = dtPOLIST.Rows[i1]["BUYER STYLENO"].ToString();
                        dr11["BUYER ORDER NO"] = dtPOLIST.Rows[i1]["BUYER ORDER NO"].ToString();
                        dr11["ETF NO"] = dtPOLIST.Rows[i1]["ETF NO"].ToString();
                        dr11["ET NO"] = dtPOLIST.Rows[i1]["ET NO"].ToString();
                        dr11["POQTY"] = dtPOLIST.Rows[i1]["POQTY"].ToString();
                        dr11["COLOR"] = dtPOLIST.Rows[i1]["COLOR"].ToString();
                        dr11["EX-FACTORY DATE"] = dtPOLIST.Rows[i1]["EX-FACTORY DATE"].ToString();
                        dr11["PLAN DATE"] = dtPOLIST.Rows[i1]["PLAN DATE"].ToString();
                        dr11["W/B TYPE"] = dtPOLIST.Rows[i1]["W/B TYPE"].ToString();
                        dr11["Front Pocket"] = dtPOLIST.Rows[i1]["Front Pocket"].ToString();
                        dr11["SEAM"] = dtPOLIST.Rows[i1]["SEAM"].ToString();
                        dr11["ADDITINAL"] = dtPOLIST.Rows[i1]["ADDITINAL"].ToString();
                        dr11["CM VAL"] = dtPOLIST.Rows[i1]["CM VAL"].ToString();
                        dr11["CUT PKT"] = dtPOLIST.Rows[i1]["CUT PKT"].ToString();
                        dr11["TOTAL CUT PKT"] = dtPOLIST.Rows[i1]["TOTAL CUT PKT"].ToString();
                        dr11["SEASON"] = dtPOLIST.Rows[i1]["SEASON"].ToString();
                        dr11["MONTH_YEAR"] = dtPOLIST.Rows[i1]["MONTH_YEAR"].ToString();
                        dr11["POID"] = dtPOLIST.Rows[i1]["POID"].ToString();
                        dr11["WK_PL"] = dtPOLIST.Rows[i1]["WK_PL"].ToString();
                        dr11["FACTORY LINE"] = dtPOLIST.Rows[i1]["FACTORY LINE"].ToString();
                        dr11["BOOK NO"] = dtPOLIST.Rows[i1]["BOOK NO"].ToString();

                        dr11["front_overloack"] = dtPOLIST.Rows[i1]["front_overloack"].ToString();
                        dr11["front_pocket"] = dtPOLIST.Rows[i1]["front_pocket"].ToString();
                        dr11["backpocket"] = dtPOLIST.Rows[i1]["backpocket"].ToString();
                        dr11["hem"] = dtPOLIST.Rows[i1]["hem"].ToString();

                        dr11["zip"] = dtPOLIST.Rows[i1]["zip"].ToString();
                        dr11["sideseam"] = dtPOLIST.Rows[i1]["sideseam"].ToString();
                        dr11["waistbandattach"] = dtPOLIST.Rows[i1]["waistbandattach"].ToString();
                        dr11["bartack"] = dtPOLIST.Rows[i1]["bartack"].ToString();
                        dr11["checking"] = dtPOLIST.Rows[i1]["checking"].ToString();
                        dr11["pressing"] = dtPOLIST.Rows[i1]["pressing"].ToString();
                        dr11["taging"] = dtPOLIST.Rows[i1]["taging"].ToString();

                        dr11["stichinghandoverdate"] = dtPOLIST.Rows[i1]["stichinghandoverdate"].ToString();
                        dr11["finishinghandoverdate"] = dtPOLIST.Rows[i1]["finishinghandoverdate"].ToString();
                        dr11["packinghandoverdate"] = dtPOLIST.Rows[i1]["pkinghandoverdate"].ToString();
                        dr11["RDHOVERDATE"] = dtPOLIST.Rows[i1]["RDHOVERDATE"].ToString();
                        dr11["HITID"] = dtPOLIST.Rows[i1]["HITID"].ToString();

                        dr11["FABRIC ISSUED"] = dtPOLIST.Rows[i1]["FABRIC ISSUED"].ToString();
                        dr11["TRIMS ISSUED"] = dtPOLIST.Rows[i1]["TRIMS ISSUED"].ToString();
                        dr11["FB INHOUSE"] = dtPOLIST.Rows[i1]["FB INHOUSE"].ToString();
                        dr11["SW INHOUSE"] = dtPOLIST.Rows[i1]["SW INHOUSE"].ToString();
                        dr11["PK INHOUSE"] = dtPOLIST.Rows[i1]["PK INHOUSE"].ToString();

                        dr11["CUT_QTY"] = dtPOLIST.Rows[i1]["TOTAL CUT QTY"].ToString();
                        dr11["CUT_QTY"] = dtPOLIST.Rows[i1]["TOTAL CUT QTY"].ToString();
                        dr11["PREFERENCE"] = dtPOLIST.Rows[i1]["PREFERENCE"].ToString();


                        //DataColumn dc = new DataColumn("TITAL", typeof(string));

                        dt.Rows.Add(dr11);

                    }
                    DataRow dr111 = dt.NewRow();

                    dr111["POQTY"] = dtcategory.Rows[i][0].ToString();
                    dr111["ET NO"] = "TTLQTY";

                    dt.Rows.Add(dr111);



                }
            }
            foreach (DataGridViewRow tblrow in gvexe.Rows)
            {
                DataTable dt1 = new DataTable();
                dt1 = null;
                dt1 = bal.getpolistbypoid("GETWKLISTBYID", Convert.ToInt32(lblproductionid.Text));
                string _wkname = string.Empty;
                Int32 _ttlqty = 0;
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    _wkname = dt1.Rows[i][1].ToString();
                    _ttlqty = Convert.ToInt32(dt1.Rows[i][0].ToString());

                    if (tblrow.Cells[5].Value.ToString().Trim() == _wkname.Trim())
                    {
                        tblrow.DefaultCellStyle.BackColor = Color.Black;
                        tblrow.DefaultCellStyle.ForeColor = Color.White;
                        tblrow.Cells[1].ReadOnly = true;
                        tblrow.ReadOnly = true;
                    }


                    if (tblrow.Cells[10].Value.ToString().Trim() == _ttlqty.ToString().Trim())
                    {
                        tblrow.Cells[10].Style.BackColor = Color.BlueViolet;
                        tblrow.Cells[10].Style.ForeColor = Color.White;
                        tblrow.Cells[1].ReadOnly = true;
                        //tblrow.Cells[e.RowIndex].ReadOnly = true;
                        tblrow.ReadOnly = true;
                        gvexe.ReadOnly = true;

                    }
                }

            }


            gvexe.DataSource = dt;
            gvexe.Columns.IsReadOnly.Equals(true);
            gvexe.Columns["PO NO"].ReadOnly = true;
            gvexe.Columns["PO NO"].Width = 50;
            gvexe.Columns["FCY NAME"].Width = 50;
            gvexe.Columns["BRANDNAME"].Width = 85;
            gvexe.Columns["MERCHNAME"].Width = 85;
            gvexe.Columns["BUYER STYLENO"].Width = 85;
            gvexe.Columns["BUYER ORDER NO"].Width = 85;
            gvexe.Columns["ETF NO"].Width = 50;
            gvexe.Columns["ET NO"].Width = 50;
            gvexe.Columns["POQTY"].Width = 50;
            gvexe.Columns["COLOR"].Width = 50;
            gvexe.Columns["EX-FACTORY DATE"].Width = 80;
            gvexe.Columns["PLAN DATE"].Width = 80;
            gvexe.Columns["W/B TYPE"].Width = 50;
            gvexe.Columns["Front Pocket"].Width = 50;
            gvexe.Columns["SEAM"].Width = 50;
            gvexe.Columns["ADDITINAL"].Width = 50;
            gvexe.Columns["CM VAL"].Width = 50;
            gvexe.Columns["CUT PKT"].Width = 50;
            gvexe.Columns["TOTAL CUT PKT"].Width = 50;
            gvexe.Columns["SEASON"].Width = 50;
            gvexe.Columns["MONTH_YEAR"].Width = 50;
            gvexe.Columns["POID"].Width = 50;
            gvexe.Columns["WK_PL"].Width = 50;
            gvexe.Columns["FACTORY LINE"].Width = 50;
            gvexe.Columns["BOOK NO"].Width = 50;
            gvexe.Columns["TITAL"].Width = 300;

            gvexe.Columns["front_overloack"].Visible = false;
            gvexe.Columns["front_pocket"].Visible = false;
            gvexe.Columns["backpocket"].Visible = false;

            gvexe.Columns["zip"].Visible = false;
            gvexe.Columns["sideseam"].Visible = false;
            gvexe.Columns["waistbandattach"].Visible = false;
            gvexe.Columns["hem"].Visible = false;

            gvexe.Columns["bartack"].Visible = false;
            gvexe.Columns["checking"].Visible = false;
            gvexe.Columns["pressing"].Visible = false;
            gvexe.Columns["taging"].Visible = false;

            //gvexe.Columns["FABRIC ISSUED"].Visible = false;
            //gvexe.Columns["TRIMS ISSUED"].Visible = false;
            //gvexe.Columns["FB INHOUSE"].Visible = false;
            //gvexe.Columns["SW INHOUSE"].Visible = false;
            //gvexe.Columns["PK INHOUSE"].Visible = false;

            Common.gridcolor2(gvexe);



        }


        private void BIND_FACTORYANDLINEWISETOTALPOLIST1(Int32 _ID)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            DataColumn dc1 = new DataColumn("PO NO", typeof(string));
            DataColumn dc2 = new DataColumn("BOOK NO", typeof(string));
            DataColumn dc3 = new DataColumn("FCY NAME", typeof(string));
            DataColumn dc4 = new DataColumn("BUYER STYLENO", typeof(string));
            DataColumn dc5 = new DataColumn("MERCHNAME", typeof(string));
            DataColumn dc6 = new DataColumn("BRANDNAME", typeof(string));
            DataColumn dc7 = new DataColumn("BUYER ORDER NO", typeof(string));
            DataColumn dc = new DataColumn("TITAL", typeof(string));
            DataColumn dc8 = new DataColumn("ETF NO", typeof(string));
            DataColumn dc9 = new DataColumn("ET NO", typeof(string));
            DataColumn dc10 = new DataColumn("POQTY", typeof(string));
            DataColumn dc11 = new DataColumn("COLOR", typeof(string));
            DataColumn dc12 = new DataColumn("EX-FACTORY DATE", typeof(string));
            DataColumn dc13 = new DataColumn("PLAN DATE", typeof(string));
            DataColumn dc14 = new DataColumn("W/B TYPE", typeof(string));
            DataColumn dc15 = new DataColumn("FRONT POCKET", typeof(string));
            DataColumn dc16 = new DataColumn("SEAM", typeof(string));
            DataColumn dc17 = new DataColumn("CM VAL", typeof(string));
            DataColumn dc18 = new DataColumn("ADDITINAL", typeof(string));
            DataColumn dc19 = new DataColumn("TOTAL CUT PKT", typeof(string));
            DataColumn dc20 = new DataColumn("SEASON", typeof(string));
            DataColumn dc21 = new DataColumn("MONTH_YEAR", typeof(string));
            DataColumn dc22 = new DataColumn("POID", typeof(string));
            DataColumn dc23 = new DataColumn("WK_PL", typeof(string));
            DataColumn dc24 = new DataColumn("FACTORY LINE", typeof(string));
            DataColumn dc25 = new DataColumn("CUT PKT", typeof(string));

            DataColumn dc26 = new DataColumn("front_overloack", typeof(string));
            DataColumn dc27 = new DataColumn("front_pocket", typeof(string));
            DataColumn dc28 = new DataColumn("backpocket", typeof(string));

            DataColumn dc29 = new DataColumn("zip", typeof(string));
            DataColumn dc30 = new DataColumn("sideseam", typeof(string));
            DataColumn dc31 = new DataColumn("waistbandattach", typeof(string));

            DataColumn dc32 = new DataColumn("hem", typeof(string));
            DataColumn dc33 = new DataColumn("bartack", typeof(string));
            DataColumn dc34 = new DataColumn("checking", typeof(string));

            DataColumn dc35 = new DataColumn("pressing", typeof(string));
            DataColumn dc36 = new DataColumn("taging", typeof(string));
            DataColumn dc37 = new DataColumn("poplannedid", typeof(string));


            DataColumn dc38 = new DataColumn("stichinghandoverdate", typeof(string));
            DataColumn dc39 = new DataColumn("finishinghandoverdate", typeof(string));
            DataColumn dc40 = new DataColumn("packinghandoverdate", typeof(string));
            DataColumn dc41 = new DataColumn("RDHOVERDATE", typeof(string));
            DataColumn dc42 = new DataColumn("HITID", typeof(string));

            DataColumn dc43 = new DataColumn("FABRIC ISSUED", typeof(string));
            DataColumn dc44 = new DataColumn("TRIMS ISSUED", typeof(string));
            DataColumn dc45 = new DataColumn("FB INHOUSE", typeof(string));
            DataColumn dc46 = new DataColumn("SW INHOUSE", typeof(string));
            DataColumn dc47 = new DataColumn("PK INHOUSE", typeof(string));
            DataColumn dc48 = new DataColumn("CUT_QTY", typeof(string));
            DataColumn dc49 = new DataColumn("PREFERENCE", typeof(string));



            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataTable dtN = new System.Data.DataTable();

            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);
            dt.Columns.Add(dc3);
            dt.Columns.Add(dc4);
            dt.Columns.Add(dc5);
            dt.Columns.Add(dc);
            dt.Columns.Add(dc6);
            dt.Columns.Add(dc7);
            dt.Columns.Add(dc8);
            dt.Columns.Add(dc9);
            dt.Columns.Add(dc10);
            dt.Columns.Add(dc48);
            dt.Columns.Add(dc11);
            dt.Columns.Add(dc12);
            dt.Columns.Add(dc13);
            dt.Columns.Add(dc14);
            dt.Columns.Add(dc15);
            dt.Columns.Add(dc16);
            dt.Columns.Add(dc17);
            dt.Columns.Add(dc18);
            dt.Columns.Add(dc19);
            dt.Columns.Add(dc20);
            dt.Columns.Add(dc21);
            dt.Columns.Add(dc22);
            dt.Columns.Add(dc23);
            dt.Columns.Add(dc24);
            dt.Columns.Add(dc25);


            dt.Columns.Add(dc26);
            dt.Columns.Add(dc27);
            dt.Columns.Add(dc28);

            dt.Columns.Add(dc29);
            dt.Columns.Add(dc30);
            dt.Columns.Add(dc31);

            dt.Columns.Add(dc32);
            dt.Columns.Add(dc33);
            dt.Columns.Add(dc34);
            dt.Columns.Add(dc35);
            dt.Columns.Add(dc36);
            dt.Columns.Add(dc37);
            dt.Columns.Add(dc38);
            dt.Columns.Add(dc39);
            dt.Columns.Add(dc40);
            dt.Columns.Add(dc41);
            dt.Columns.Add(dc42);

            dt.Columns.Add(dc43);
            dt.Columns.Add(dc44);
            dt.Columns.Add(dc45);
            dt.Columns.Add(dc46); dt.Columns.Add(dc47); dt.Columns.Add(dc49);




            gvexe.DataSource = dt;
            System.Data.DataTable dtcategory = new System.Data.DataTable();
            dtcategory = null;


            System.Data.DataTable dtPOLIST = new System.Data.DataTable();
            dtPOLIST = null;

            dtcategory = bal.getpolistbypoid("factorywiselistbyid", Convert.ToInt32(_ID));

            if (dtcategory.Rows.Count > 0)
            {
                Int32 __ROWINDX = 0;
                Int32 _X = 0;
                for (int i = 0; i < dtcategory.Rows.Count; i++)
                {
                    DataRow dr = dt.NewRow();
                    dr["TITAL"] = dtcategory.Rows[i]["FACTORY LINE"].ToString();

                    dt.Rows.Add(dr);


                    dtPOLIST = bal.getpolistbypoid1byfcylineid("GETPOLISTBYWID1byfcylineid", Convert.ToInt32(_ID), Convert.ToInt32(dtcategory.Rows[i]["fcylineid"].ToString()));
                    //PREFERENCE
                    for (int i1 = 0; i1 < dtPOLIST.Rows.Count; i1++)
                    {
                        DataRow dr11 = dt.NewRow();
                        dr11["PO NO"] = dtPOLIST.Rows[i1]["PONO"].ToString();
                        dr11["FCY NAME"] = dtPOLIST.Rows[i1]["FCY NAME"].ToString();
                        dr11["BRANDNAME"] = dtPOLIST.Rows[i1]["BRANDNAME"].ToString();
                        dr11["MERCHNAME"] = dtPOLIST.Rows[i1]["MERCHNAME"].ToString();
                        dr11["BUYER STYLENO"] = dtPOLIST.Rows[i1]["BUYER STYLENO"].ToString();
                        dr11["BUYER ORDER NO"] = dtPOLIST.Rows[i1]["BUYER ORDER NO"].ToString();
                        dr11["ETF NO"] = dtPOLIST.Rows[i1]["ETF NO"].ToString();
                        dr11["ET NO"] = dtPOLIST.Rows[i1]["ET NO"].ToString();
                        dr11["POQTY"] = dtPOLIST.Rows[i1]["POQTY"].ToString();
                        dr11["COLOR"] = dtPOLIST.Rows[i1]["COLOR"].ToString();
                        dr11["EX-FACTORY DATE"] = dtPOLIST.Rows[i1]["EX-FACTORY DATE"].ToString();
                        dr11["PLAN DATE"] = dtPOLIST.Rows[i1]["PLAN DATE"].ToString();
                        dr11["W/B TYPE"] = dtPOLIST.Rows[i1]["W/B TYPE"].ToString();
                        dr11["Front Pocket"] = dtPOLIST.Rows[i1]["Front Pocket"].ToString();
                        dr11["SEAM"] = dtPOLIST.Rows[i1]["SEAM"].ToString();
                        dr11["ADDITINAL"] = dtPOLIST.Rows[i1]["ADDITINAL"].ToString();
                        dr11["CM VAL"] = dtPOLIST.Rows[i1]["CM VAL"].ToString();
                        dr11["CUT PKT"] = dtPOLIST.Rows[i1]["CUT PKT"].ToString();
                        dr11["TOTAL CUT PKT"] = dtPOLIST.Rows[i1]["TOTAL CUT PKT"].ToString();
                        dr11["SEASON"] = dtPOLIST.Rows[i1]["SEASON"].ToString();
                        dr11["MONTH_YEAR"] = dtPOLIST.Rows[i1]["MONTH_YEAR"].ToString();
                        dr11["POID"] = dtPOLIST.Rows[i1]["POID"].ToString();
                        dr11["WK_PL"] = dtPOLIST.Rows[i1]["WK_PL"].ToString();
                        dr11["FACTORY LINE"] = dtPOLIST.Rows[i1]["FACTORY LINE"].ToString();
                        dr11["BOOK NO"] = dtPOLIST.Rows[i1]["BOOK NO"].ToString();

                        dr11["front_overloack"] = dtPOLIST.Rows[i1]["front_overloack"].ToString();
                        dr11["front_pocket"] = dtPOLIST.Rows[i1]["front_pocket"].ToString();
                        dr11["backpocket"] = dtPOLIST.Rows[i1]["backpocket"].ToString();
                        dr11["hem"] = dtPOLIST.Rows[i1]["hem"].ToString();

                        dr11["zip"] = dtPOLIST.Rows[i1]["zip"].ToString();
                        dr11["sideseam"] = dtPOLIST.Rows[i1]["sideseam"].ToString();
                        dr11["waistbandattach"] = dtPOLIST.Rows[i1]["waistbandattach"].ToString();
                        dr11["bartack"] = dtPOLIST.Rows[i1]["bartack"].ToString();
                        dr11["checking"] = dtPOLIST.Rows[i1]["checking"].ToString();
                        dr11["pressing"] = dtPOLIST.Rows[i1]["pressing"].ToString();
                        dr11["taging"] = dtPOLIST.Rows[i1]["taging"].ToString();
                        dr11["poplannedid"] = dtPOLIST.Rows[i1]["poplannedid"].ToString();

                        dr11["stichinghandoverdate"] = dtPOLIST.Rows[i1]["stichinghandoverdate"].ToString();
                        dr11["finishinghandoverdate"] = dtPOLIST.Rows[i1]["finishinghandoverdate"].ToString();
                        dr11["packinghandoverdate"] = dtPOLIST.Rows[i1]["pkinghandoverdate"].ToString();
                        dr11["RDHOVERDATE"] = dtPOLIST.Rows[i1]["RDHOVERDATE"].ToString();
                        dr11["HITID"] = dtPOLIST.Rows[i1]["HITID"].ToString();

                        dr11["FABRIC ISSUED"] = dtPOLIST.Rows[i1]["FABRIC ISSUED"].ToString();
                        dr11["TRIMS ISSUED"] = dtPOLIST.Rows[i1]["TRIMS ISSUED"].ToString();
                        dr11["FB INHOUSE"] = dtPOLIST.Rows[i1]["FB INHOUSE"].ToString();
                        dr11["SW INHOUSE"] = dtPOLIST.Rows[i1]["SW INHOUSE"].ToString();
                        dr11["PK INHOUSE"] = dtPOLIST.Rows[i1]["PK INHOUSE"].ToString();
                        dr11["CUT_QTY"] = dtPOLIST.Rows[i1]["TOTAL CUT QTY"].ToString();
                        dr11["PREFERENCE"] = dtPOLIST.Rows[i1]["PREFERENCE"].ToString();


                        //DataColumn dc = new DataColumn("TITAL", typeof(string));

                        dt.Rows.Add(dr11);

                    }
                    DataRow dr111 = dt.NewRow();

                    dr111["POQTY"] = dtcategory.Rows[i][0].ToString();
                    dr111["ET NO"] = "TTLQTY";

                    dt.Rows.Add(dr111);



                }
            }
            foreach (DataGridViewRow tblrow in gvexe.Rows)
            {
                DataTable dt1 = new DataTable();
                dt1 = null;
                dt1 = bal.getpolistbypoid("factorywiselistbyid", Convert.ToInt32(lblproductionid.Text));
                string _wkname = string.Empty;
                Int32 _ttlqty = 0;
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    _wkname = dt1.Rows[i]["FACTORY LINE"].ToString();
                    _ttlqty = Convert.ToInt32(dt1.Rows[i][0].ToString());

                    if (tblrow.Cells[5].Value.ToString().Trim() == _wkname.Trim())
                    {
                        tblrow.DefaultCellStyle.BackColor = Color.Black;
                        tblrow.DefaultCellStyle.ForeColor = Color.White;
                        tblrow.Cells[1].ReadOnly = true;
                        tblrow.ReadOnly = true;
                    }


                    if (tblrow.Cells[10].Value.ToString().Trim() == _ttlqty.ToString().Trim())
                    {
                        tblrow.Cells[10].Style.BackColor = Color.BlueViolet;
                        tblrow.Cells[10].Style.ForeColor = Color.White;
                        tblrow.Cells[1].ReadOnly = true;
                        //tblrow.Cells[e.RowIndex].ReadOnly = true;
                        tblrow.ReadOnly = true;
                        gvexe.ReadOnly = true;

                    }
                }

            }


            gvexe.DataSource = dt;
            gvexe.Columns.IsReadOnly.Equals(true);
            gvexe.Columns["PO NO"].ReadOnly = true;
            gvexe.Columns["PO NO"].Width = 50;
            gvexe.Columns["FCY NAME"].Width = 50;
            gvexe.Columns["BRANDNAME"].Width = 85;
            gvexe.Columns["MERCHNAME"].Width = 85;
            gvexe.Columns["BUYER STYLENO"].Width = 85;
            gvexe.Columns["BUYER ORDER NO"].Width = 85;
            gvexe.Columns["ETF NO"].Width = 50;
            gvexe.Columns["ET NO"].Width = 50;
            gvexe.Columns["POQTY"].Width = 50;
            gvexe.Columns["COLOR"].Width = 50;
            gvexe.Columns["EX-FACTORY DATE"].Width = 80;
            gvexe.Columns["PLAN DATE"].Width = 80;
            gvexe.Columns["W/B TYPE"].Width = 50;
            gvexe.Columns["Front Pocket"].Width = 50;
            gvexe.Columns["SEAM"].Width = 50;
            gvexe.Columns["ADDITINAL"].Width = 50;
            gvexe.Columns["CM VAL"].Width = 50;
            gvexe.Columns["CUT PKT"].Width = 50;
            gvexe.Columns["TOTAL CUT PKT"].Width = 50;
            gvexe.Columns["SEASON"].Width = 50;
            gvexe.Columns["MONTH_YEAR"].Width = 50;
            gvexe.Columns["POID"].Width = 50;
            gvexe.Columns["WK_PL"].Width = 50;
            gvexe.Columns["FACTORY LINE"].Width = 50;
            gvexe.Columns["BOOK NO"].Width = 50;
            gvexe.Columns["TITAL"].Width = 300;

            gvexe.Columns["front_overloack"].Visible = false;
            gvexe.Columns["front_pocket"].Visible = false;
            gvexe.Columns["backpocket"].Visible = false;

            gvexe.Columns["zip"].Visible = false;
            gvexe.Columns["sideseam"].Visible = false;
            gvexe.Columns["waistbandattach"].Visible = false;
            gvexe.Columns["hem"].Visible = false;

            gvexe.Columns["bartack"].Visible = false;
            gvexe.Columns["checking"].Visible = false;
            gvexe.Columns["pressing"].Visible = false;
            gvexe.Columns["taging"].Visible = false;


            //gvexe.Columns["FABRIC ISSUED"].Visible = false;
            //gvexe.Columns["TRIMS ISSUED"].Visible = false;
            //gvexe.Columns["FB INHOUSE"].Visible = false;
            //gvexe.Columns["SW INHOUSE"].Visible = false;
            //gvexe.Columns["PK INHOUSE"].Visible = false;

            gvexe.Columns["CUT PKT"].Visible = true;
            Common.gridcolor2(gvexe);



        }

        private void BIND_MONTHWISEALLPOLIST(Int32 _ID)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            DataColumn dc1 = new DataColumn("PO NO", typeof(string));
            DataColumn dc2 = new DataColumn("BOOK NO", typeof(string));
            DataColumn dc3 = new DataColumn("FCY NAME", typeof(string));
            DataColumn dc4 = new DataColumn("BUYER STYLENO", typeof(string));
            DataColumn dc5 = new DataColumn("MERCHNAME", typeof(string));
            DataColumn dc6 = new DataColumn("BRANDNAME", typeof(string));
            DataColumn dc7 = new DataColumn("BUYER ORDER NO", typeof(string));
            DataColumn dc = new DataColumn("TITAL", typeof(string));
            DataColumn dc8 = new DataColumn("ETF NO", typeof(string));
            DataColumn dc9 = new DataColumn("ET NO", typeof(string));
            DataColumn dc10 = new DataColumn("POQTY", typeof(string));
            DataColumn dc11 = new DataColumn("COLOR", typeof(string));
            DataColumn dc12 = new DataColumn("EX-FACTORY DATE", typeof(string));
            DataColumn dc13 = new DataColumn("PLAN DATE", typeof(string));
            DataColumn dc14 = new DataColumn("W/B TYPE", typeof(string));
            DataColumn dc15 = new DataColumn("FRONT POCKET", typeof(string));
            DataColumn dc16 = new DataColumn("SEAM", typeof(string));
            DataColumn dc17 = new DataColumn("CM VAL", typeof(string));
            DataColumn dc18 = new DataColumn("ADDITINAL", typeof(string));
            DataColumn dc19 = new DataColumn("TOTAL CUT PKT", typeof(string));
            DataColumn dc20 = new DataColumn("SEASON", typeof(string));
            DataColumn dc21 = new DataColumn("MONTH_YEAR", typeof(string));
            DataColumn dc22 = new DataColumn("POID", typeof(string));
            DataColumn dc23 = new DataColumn("WK_PL", typeof(string));
            DataColumn dc24 = new DataColumn("FACTORY LINE", typeof(string));
            DataColumn dc25 = new DataColumn("CUT PKT", typeof(string));

            DataColumn dc26 = new DataColumn("front_overloack", typeof(string));
            DataColumn dc27 = new DataColumn("front_pocket", typeof(string));
            DataColumn dc28 = new DataColumn("backpocket", typeof(string));

            DataColumn dc29 = new DataColumn("zip", typeof(string));
            DataColumn dc30 = new DataColumn("sideseam", typeof(string));
            DataColumn dc31 = new DataColumn("waistbandattach", typeof(string));

            DataColumn dc32 = new DataColumn("hem", typeof(string));
            DataColumn dc33 = new DataColumn("bartack", typeof(string));
            DataColumn dc34 = new DataColumn("checking", typeof(string));

            DataColumn dc35 = new DataColumn("pressing", typeof(string));
            DataColumn dc36 = new DataColumn("taging", typeof(string));

            DataColumn dc38 = new DataColumn("stichinghandoverdate", typeof(string));
            DataColumn dc39 = new DataColumn("finishinghandoverdate", typeof(string));
            DataColumn dc40 = new DataColumn("packinghandoverdate", typeof(string));
            DataColumn dc41 = new DataColumn("RDHOVERDATE", typeof(string));
            DataColumn dc42 = new DataColumn("HITID", typeof(string));

            DataColumn dc43 = new DataColumn("FABRIC ISSUED", typeof(string));
            DataColumn dc44 = new DataColumn("TRIMS ISSUED", typeof(string));
            DataColumn dc45 = new DataColumn("FB INHOUSE", typeof(string));
            DataColumn dc46 = new DataColumn("SW INHOUSE", typeof(string));
            DataColumn dc47 = new DataColumn("PK INHOUSE", typeof(string));
            DataColumn dc48 = new DataColumn("CUT_QTY", typeof(string));
            DataColumn dc49 = new DataColumn("preference", typeof(string));

            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataTable dtN = new System.Data.DataTable();

            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);
            dt.Columns.Add(dc3);
            dt.Columns.Add(dc4);
            dt.Columns.Add(dc5);
            dt.Columns.Add(dc);
            dt.Columns.Add(dc6);
            dt.Columns.Add(dc7);
            dt.Columns.Add(dc8);
            dt.Columns.Add(dc9);
            dt.Columns.Add(dc10);
            dt.Columns.Add(dc48);
            dt.Columns.Add(dc11);
            dt.Columns.Add(dc12);
            dt.Columns.Add(dc13);
            dt.Columns.Add(dc14);
            dt.Columns.Add(dc15);
            dt.Columns.Add(dc16);
            dt.Columns.Add(dc17);
            dt.Columns.Add(dc18);
            dt.Columns.Add(dc19);
            dt.Columns.Add(dc20);
            dt.Columns.Add(dc21);
            dt.Columns.Add(dc22);
            dt.Columns.Add(dc23);
            dt.Columns.Add(dc24);
            dt.Columns.Add(dc25);

            dt.Columns.Add(dc26);
            dt.Columns.Add(dc27);
            dt.Columns.Add(dc28);

            dt.Columns.Add(dc29);
            dt.Columns.Add(dc30);
            dt.Columns.Add(dc31);

            dt.Columns.Add(dc32);
            dt.Columns.Add(dc33);
            dt.Columns.Add(dc34);
            dt.Columns.Add(dc35);
            dt.Columns.Add(dc36);

            dt.Columns.Add(dc38);
            dt.Columns.Add(dc39);
            dt.Columns.Add(dc40);
            dt.Columns.Add(dc41);
            dt.Columns.Add(dc42);

            dt.Columns.Add(dc43);
            dt.Columns.Add(dc44);
            dt.Columns.Add(dc45);
            dt.Columns.Add(dc46);
            dt.Columns.Add(dc47); dt.Columns.Add(dc49);

            gvexe.DataSource = dt;
            System.Data.DataTable dtcategory = new System.Data.DataTable();
            dtcategory = null;


            System.Data.DataTable dtPOLIST = new System.Data.DataTable();
            dtPOLIST = null;

            dtcategory = bal.getpolistbypoid("GETMONTHLISTBYID", Convert.ToInt32(_ID));

            if (dtcategory.Rows.Count > 0)
            {
                Int32 __ROWINDX = 0;
                Int32 _X = 0;
                for (int i = 0; i < dtcategory.Rows.Count; i++)
                {
                    DataRow dr = dt.NewRow();
                    dr["TITAL"] = dtcategory.Rows[i][1].ToString();

                    dt.Rows.Add(dr);


                    dtPOLIST = bal.getpolistbypoid1("GETPOLISTBYWID11", Convert.ToInt32(_ID), dtcategory.Rows[i][1].ToString());

                    for (int i1 = 0; i1 < dtPOLIST.Rows.Count; i1++)
                    {
                        DataRow dr11 = dt.NewRow();
                        dr11["PO NO"] = dtPOLIST.Rows[i1]["PONO"].ToString();
                        dr11["FCY NAME"] = dtPOLIST.Rows[i1]["FCY NAME"].ToString();
                        dr11["BRANDNAME"] = dtPOLIST.Rows[i1]["BRANDNAME"].ToString();
                        dr11["MERCHNAME"] = dtPOLIST.Rows[i1]["MERCHNAME"].ToString();
                        dr11["BUYER STYLENO"] = dtPOLIST.Rows[i1]["BUYER STYLENO"].ToString();
                        dr11["BUYER ORDER NO"] = dtPOLIST.Rows[i1]["BUYER ORDER NO"].ToString();
                        dr11["ETF NO"] = dtPOLIST.Rows[i1]["ETF NO"].ToString();
                        dr11["ET NO"] = dtPOLIST.Rows[i1]["ET NO"].ToString();
                        dr11["POQTY"] = dtPOLIST.Rows[i1]["POQTY"].ToString();
                        dr11["COLOR"] = dtPOLIST.Rows[i1]["COLOR"].ToString();
                        dr11["EX-FACTORY DATE"] = dtPOLIST.Rows[i1]["EX-FACTORY DATE"].ToString();
                        dr11["PLAN DATE"] = dtPOLIST.Rows[i1]["PLAN DATE"].ToString();
                        dr11["W/B TYPE"] = dtPOLIST.Rows[i1]["W/B TYPE"].ToString();
                        dr11["Front Pocket"] = dtPOLIST.Rows[i1]["Front Pocket"].ToString();
                        dr11["SEAM"] = dtPOLIST.Rows[i1]["SEAM"].ToString();
                        dr11["ADDITINAL"] = dtPOLIST.Rows[i1]["ADDITINAL"].ToString();
                        dr11["CM VAL"] = dtPOLIST.Rows[i1]["CM VAL"].ToString();
                        dr11["CUT PKT"] = dtPOLIST.Rows[i1]["CUT PKT"].ToString();
                        dr11["TOTAL CUT PKT"] = dtPOLIST.Rows[i1]["TOTAL CUT PKT"].ToString();
                        dr11["SEASON"] = dtPOLIST.Rows[i1]["SEASON"].ToString();
                        dr11["MONTH_YEAR"] = dtPOLIST.Rows[i1]["MONTH_YEAR"].ToString();
                        dr11["POID"] = dtPOLIST.Rows[i1]["POID"].ToString();
                        dr11["WK_PL"] = dtPOLIST.Rows[i1]["WK_PL"].ToString();
                        dr11["FACTORY LINE"] = dtPOLIST.Rows[i1]["FACTORY LINE"].ToString();
                        dr11["BOOK NO"] = dtPOLIST.Rows[i1]["BOOK NO"].ToString();

                        dr11["front_overloack"] = dtPOLIST.Rows[i1]["front_overloack"].ToString();
                        dr11["front_pocket"] = dtPOLIST.Rows[i1]["front_pocket"].ToString();
                        dr11["backpocket"] = dtPOLIST.Rows[i1]["backpocket"].ToString();

                        dr11["sideseam"] = dtPOLIST.Rows[i1]["sideseam"].ToString();
                        dr11["waistbandattach"] = dtPOLIST.Rows[i1]["waistbandattach"].ToString();
                        dr11["hem"] = dtPOLIST.Rows[i1]["hem"].ToString();

                        dr11["zip"] = dtPOLIST.Rows[i1]["zip"].ToString();
                        dr11["bartack"] = dtPOLIST.Rows[i1]["bartack"].ToString();
                        dr11["checking"] = dtPOLIST.Rows[i1]["checking"].ToString();
                        dr11["pressing"] = dtPOLIST.Rows[i1]["pressing"].ToString();
                        dr11["taging"] = dtPOLIST.Rows[i1]["taging"].ToString();


                        dr11["stichinghandoverdate"] = dtPOLIST.Rows[i1]["stichinghandoverdate"].ToString();
                        dr11["finishinghandoverdate"] = dtPOLIST.Rows[i1]["finishinghandoverdate"].ToString();
                        dr11["packinghandoverdate"] = dtPOLIST.Rows[i1]["pkinghandoverdate"].ToString();
                        dr11["RDHOVERDATE"] = dtPOLIST.Rows[i1]["RDHOVERDATE"].ToString();
                        dr11["HITID"] = dtPOLIST.Rows[i1]["HITID"].ToString();

                        dr11["FABRIC ISSUED"] = dtPOLIST.Rows[i1]["FABRIC ISSUED"].ToString();
                        dr11["TRIMS ISSUED"] = dtPOLIST.Rows[i1]["TRIMS ISSUED"].ToString();
                        dr11["FB INHOUSE"] = dtPOLIST.Rows[i1]["FB INHOUSE"].ToString();
                        dr11["SW INHOUSE"] = dtPOLIST.Rows[i1]["SW INHOUSE"].ToString();
                        dr11["PK INHOUSE"] = dtPOLIST.Rows[i1]["PK INHOUSE"].ToString();
                        dr11["PK INHOUSE"] = dtPOLIST.Rows[i1]["PK INHOUSE"].ToString();
                        dr11["CUT_QTY"] = dtPOLIST.Rows[i1]["TOTAL CUT QTY"].ToString();
                        dr11["preference"] = dtPOLIST.Rows[i1]["preference"].ToString();

                        //DataColumn dc = new DataColumn("TITAL", typeof(string));

                        dt.Rows.Add(dr11);

                    }
                    DataRow dr111 = dt.NewRow();

                    dr111["POQTY"] = dtcategory.Rows[i][0].ToString();
                    dr111["ET NO"] = "TTLQTY";

                    dt.Rows.Add(dr111);



                }
            }
            foreach (DataGridViewRow tblrow in gvexe.Rows)
            {
                //Int32 _index = 0;
                //if (dr.Cells["TITAL"].Value.ToString().Trim() != "")
                //{
                //    _index = dr.Cells["TITAL"].RowIndex;
                //    //MessageBox.Show(_index.ToString());
                //    dr.DefaultCellStyle.BackColor = Color.Black;
                //    dr.DefaultCellStyle.ForeColor = Color.White;

                //}
                //if (dr.Cells["POQTY"].Value.ToString().Trim() != "")
                //{
                //    //_index = dr.Cells["TTLQTY"].RowIndex;
                //    //MessageBox.Show(_index.ToString());
                //    dr.Cells[0].Style.BackColor = Color.BlueViolet;
                //    dr.Cells[0].Style.BackColor = Color.White;

                //}


                //DataGridViewRow tblrow = gvexe.Rows[e.RowIndex];
                DataTable dt1 = new DataTable();
                //BAL_booking bal = new BAL_booking();
                dt1 = null;
                dt1 = bal.getpolistbypoid("GETMONTHLISTBYID", Convert.ToInt32(lblproductionid.Text));
                string _wkname = string.Empty;
                Int32 _ttlqty = 0;
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    _wkname = dt1.Rows[i][1].ToString();
                    _ttlqty = Convert.ToInt32(dt1.Rows[i][0].ToString());

                    if (tblrow.Cells[5].Value.ToString().Trim() == _wkname.Trim())
                    {
                        tblrow.DefaultCellStyle.BackColor = Color.Black;
                        tblrow.DefaultCellStyle.ForeColor = Color.White;
                        tblrow.Cells[1].ReadOnly = true;
                        //tblrow.Cells[e.RowIndex].ReadOnly = true;
                        tblrow.ReadOnly = true;
                    }


                    if (tblrow.Cells[10].Value.ToString().Trim() == _ttlqty.ToString().Trim())
                    {
                        tblrow.Cells[10].Style.BackColor = Color.BlueViolet;
                        tblrow.Cells[10].Style.ForeColor = Color.White;
                        tblrow.Cells[1].ReadOnly = true;
                        //tblrow.Cells[e.RowIndex].ReadOnly = true;
                        tblrow.ReadOnly = true;
                        gvexe.ReadOnly = true;

                    }
                }

            }


            gvexe.DataSource = dt;
            gvexe.Columns.IsReadOnly.Equals(true);
            gvexe.Columns["PO NO"].ReadOnly = true;
            gvexe.Columns["PO NO"].Width = 50;
            gvexe.Columns["FCY NAME"].Width = 50;
            gvexe.Columns["BRANDNAME"].Width = 85;
            gvexe.Columns["MERCHNAME"].Width = 85;
            gvexe.Columns["BUYER STYLENO"].Width = 85;
            gvexe.Columns["BUYER ORDER NO"].Width = 85;
            gvexe.Columns["ETF NO"].Width = 50;
            gvexe.Columns["ET NO"].Width = 50;
            gvexe.Columns["POQTY"].Width = 50;
            gvexe.Columns["COLOR"].Width = 50;
            gvexe.Columns["EX-FACTORY DATE"].Width = 80;
            gvexe.Columns["PLAN DATE"].Width = 80;
            gvexe.Columns["W/B TYPE"].Width = 50;
            gvexe.Columns["Front Pocket"].Width = 50;
            gvexe.Columns["SEAM"].Width = 50;
            gvexe.Columns["ADDITINAL"].Width = 50;
            gvexe.Columns["CM VAL"].Width = 50;
            gvexe.Columns["CUT PKT"].Width = 50;
            gvexe.Columns["TOTAL CUT PKT"].Width = 50;
            gvexe.Columns["SEASON"].Width = 50;
            gvexe.Columns["MONTH_YEAR"].Width = 50;
            gvexe.Columns["POID"].Width = 50;
            gvexe.Columns["WK_PL"].Visible = false;
            gvexe.Columns["FACTORY LINE"].Width = 50;
            gvexe.Columns["BOOK NO"].Width = 50;
            gvexe.Columns["TITAL"].Width = 300;


            gvexe.Columns["front_overloack"].Visible = false;
            gvexe.Columns["front_pocket"].Visible = false;
            gvexe.Columns["backpocket"].Visible = false;

            gvexe.Columns["zip"].Visible = false;
            gvexe.Columns["sideseam"].Visible = false;
            gvexe.Columns["waistbandattach"].Visible = false;
            gvexe.Columns["hem"].Visible = false;

            gvexe.Columns["bartack"].Visible = false;
            gvexe.Columns["checking"].Visible = false;
            gvexe.Columns["pressing"].Visible = false;
            gvexe.Columns["taging"].Visible = false;

            //gvexe.Columns["FABRIC ISSUED"].Visible = false;
            //gvexe.Columns["TRIMS ISSUED"].Visible = false;
            //gvexe.Columns["FB INHOUSE"].Visible = false;
            //gvexe.Columns["SW INHOUSE"].Visible = false;
            //gvexe.Columns["PK INHOUSE"].Visible = false;

            Common.gridcolor1(gvexe);


        }


        private void BIND_WKWISEALLPOLIST(Int32 _ID)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            DataColumn dc1 = new DataColumn("PO NO", typeof(string));
            DataColumn dc2 = new DataColumn("BOOK NO", typeof(string));
            DataColumn dc3 = new DataColumn("FCY NAME", typeof(string));
            DataColumn dc4 = new DataColumn("[BACK/POCKT]  BUYER STYLENO", typeof(string));
            DataColumn dc5 = new DataColumn("[FRT/POCK]  MERCHNAME", typeof(string));
            DataColumn dc6 = new DataColumn("[F/OL]   BRANDNAME", typeof(string));
            DataColumn dc7 = new DataColumn("[ZIPPER]  BUYER ORDER NO", typeof(string));
            DataColumn dc = new DataColumn("TITAL", typeof(string));
            DataColumn dc8 = new DataColumn("[SD/SEAM]  ETF NO", typeof(string));
            DataColumn dc9 = new DataColumn("[W/B ATTACH]   ET NO", typeof(string));
            DataColumn dc10 = new DataColumn("[HEM]  POQTY", typeof(string));
            DataColumn dc11 = new DataColumn("[BARTAK]  COLOR", typeof(string));
            DataColumn dc12 = new DataColumn("[CHECKING]  EX-FACTORY DATE", typeof(string));
            DataColumn dc13 = new DataColumn("[PRESSING]  PLAN DATE", typeof(string));
            DataColumn dc14 = new DataColumn("[TAGGING]   W/B TYPE", typeof(string));
            DataColumn dc15 = new DataColumn("FRONT POCKET", typeof(string));
            DataColumn dc16 = new DataColumn("SEAM", typeof(string));
            DataColumn dc17 = new DataColumn("CM VAL", typeof(string));
            DataColumn dc18 = new DataColumn("ADDITINAL", typeof(string));
            DataColumn dc19 = new DataColumn("TOTAL CUT PKT", typeof(string));
            DataColumn dc20 = new DataColumn("SEASON", typeof(string));
            DataColumn dc21 = new DataColumn("MONTH_YEAR", typeof(string));
            DataColumn dc22 = new DataColumn("POID", typeof(string));
            DataColumn dc23 = new DataColumn("WK_PL", typeof(string));
            DataColumn dc24 = new DataColumn("FACTORY LINE", typeof(string));
            DataColumn dc25 = new DataColumn("CUT PKT", typeof(string));

            DataColumn dc26 = new DataColumn("front_overloack", typeof(string));
            DataColumn dc27 = new DataColumn("front_pocket", typeof(string));
            DataColumn dc28 = new DataColumn("backpocket", typeof(string));

            DataColumn dc29 = new DataColumn("zip", typeof(string));
            DataColumn dc30 = new DataColumn("sideseam", typeof(string));
            DataColumn dc31 = new DataColumn("waistbandattach", typeof(string));

            DataColumn dc32 = new DataColumn("hem", typeof(string));
            DataColumn dc33 = new DataColumn("bartack", typeof(string));
            DataColumn dc34 = new DataColumn("checking", typeof(string));

            DataColumn dc35 = new DataColumn("pressing", typeof(string));
            DataColumn dc36 = new DataColumn("taging", typeof(string));

            DataColumn dc38 = new DataColumn("stichinghandoverdate", typeof(string));
            DataColumn dc39 = new DataColumn("finishinghandoverdate", typeof(string));
            DataColumn dc40 = new DataColumn("packinghandoverdate", typeof(string));
            DataColumn dc41 = new DataColumn("RDHOVERDATE", typeof(string));
            DataColumn dc42 = new DataColumn("HITID", typeof(string));

            DataColumn dc43 = new DataColumn("FABRIC ISSUED", typeof(string));
            DataColumn dc44 = new DataColumn("TRIMS ISSUED", typeof(string));
            DataColumn dc45 = new DataColumn("FB INHOUSE", typeof(string));
            DataColumn dc46 = new DataColumn("SW INHOUSE", typeof(string));
            DataColumn dc47 = new DataColumn("PK INHOUSE", typeof(string));
            DataColumn dc48 = new DataColumn("CUT_QTY", typeof(string));
            DataColumn dc49 = new DataColumn("preference", typeof(string));



            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataTable dt_header = new System.Data.DataTable();
            System.Data.DataTable dtN = new System.Data.DataTable();

            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);
            dt.Columns.Add(dc3);
            dt.Columns.Add(dc4);
            dt.Columns.Add(dc5);
            dt.Columns.Add(dc);
            dt.Columns.Add(dc6);
            dt.Columns.Add(dc7);
            dt.Columns.Add(dc8);
            dt.Columns.Add(dc9);
            dt.Columns.Add(dc10);
            dt.Columns.Add(dc48);
            dt.Columns.Add(dc11);
            dt.Columns.Add(dc12);
            dt.Columns.Add(dc13);
            dt.Columns.Add(dc14);
            dt.Columns.Add(dc15);
            dt.Columns.Add(dc16);
            dt.Columns.Add(dc17);
            dt.Columns.Add(dc18);
            dt.Columns.Add(dc19);
            dt.Columns.Add(dc20);
            dt.Columns.Add(dc21);
            dt.Columns.Add(dc22);
            dt.Columns.Add(dc23);
            dt.Columns.Add(dc24);
            dt.Columns.Add(dc25);

            dt.Columns.Add(dc26);
            dt.Columns.Add(dc27);
            dt.Columns.Add(dc28);


            dt.Columns.Add(dc29);
            dt.Columns.Add(dc30);
            dt.Columns.Add(dc31);

            dt.Columns.Add(dc32);
            dt.Columns.Add(dc33);
            dt.Columns.Add(dc34);
            dt.Columns.Add(dc35);
            dt.Columns.Add(dc36);


            dt.Columns.Add(dc38);
            dt.Columns.Add(dc39);
            dt.Columns.Add(dc40);
            dt.Columns.Add(dc41);
            dt.Columns.Add(dc42);

            dt.Columns.Add(dc43);
            dt.Columns.Add(dc44);
            dt.Columns.Add(dc45);
            dt.Columns.Add(dc46);
            dt.Columns.Add(dc47);
            dt.Columns.Add(dc49);


            gvexe.DataSource = dt;
            System.Data.DataTable dtcategory = new System.Data.DataTable();
            dtcategory = null;


            System.Data.DataTable dtPOLIST = new System.Data.DataTable();
            dtPOLIST = null;

            dtcategory = bal.getpolistbypoid("GETWKLISTBYID_WK", Convert.ToInt32(_ID));

            if (dtcategory.Rows.Count > 0)
            {
                Int32 __ROWINDX = 0;
                Int32 _X = 0;
                for (int i = 0; i < dtcategory.Rows.Count; i++)
                {
                    DataRow dr = dt.NewRow();
                    dr["TITAL"] = dtcategory.Rows[i]["WK"].ToString();

                    dt.Rows.Add(dr);


                    dtPOLIST = bal.getpolistbypoid("GETPOLISTBYWID111", Convert.ToInt32(_ID));
                    //PREFERENCE
                    for (int i1 = 0; i1 < dtPOLIST.Rows.Count; i1++)
                    {
                        DataRow dr11 = dt.NewRow();
                        dr11["PO NO"] = dtPOLIST.Rows[i1]["PONO"].ToString();
                        dr11["FCY NAME"] = dtPOLIST.Rows[i1]["FCY NAME"].ToString();
                        dr11["[F/OL]   BRANDNAME"] = dtPOLIST.Rows[i1]["BRANDNAME"].ToString();
                        dr11["[FRT/POCK]  MERCHNAME"] = dtPOLIST.Rows[i1]["MERCHNAME"].ToString();
                        dr11["[BACK/POCKT]  BUYER STYLENO"] = dtPOLIST.Rows[i1]["BUYER STYLENO"].ToString();
                        dr11["[ZIPPER]  BUYER ORDER NO"] = dtPOLIST.Rows[i1]["BUYER ORDER NO"].ToString();
                        dr11["[SD/SEAM]  ETF NO"] = dtPOLIST.Rows[i1]["ETF NO"].ToString();
                        dr11["[W/B ATTACH]   ET NO"] = dtPOLIST.Rows[i1]["ET NO"].ToString();
                        dr11["[HEM]  POQTY"] = dtPOLIST.Rows[i1]["POQTY"].ToString();
                        dr11["[BARTAK]  COLOR"] = dtPOLIST.Rows[i1]["COLOR"].ToString();
                        dr11["[CHECKING]  EX-FACTORY DATE"] = dtPOLIST.Rows[i1]["EX-FACTORY DATE"].ToString();
                        dr11["[PRESSING]  PLAN DATE"] = dtPOLIST.Rows[i1]["PLAN DATE"].ToString();
                        dr11["[TAGGING]   W/B TYPE"] = dtPOLIST.Rows[i1]["W/B TYPE"].ToString();
                        dr11["Front Pocket"] = dtPOLIST.Rows[i1]["Front Pocket"].ToString();
                        dr11["SEAM"] = dtPOLIST.Rows[i1]["SEAM"].ToString();
                        dr11["ADDITINAL"] = dtPOLIST.Rows[i1]["ADDITINAL"].ToString();
                        dr11["CM VAL"] = dtPOLIST.Rows[i1]["CM VAL"].ToString();
                        dr11["CUT PKT"] = dtPOLIST.Rows[i1]["CUT PKT"].ToString();
                        dr11["TOTAL CUT PKT"] = dtPOLIST.Rows[i1]["TOTAL CUT PKT"].ToString();
                        dr11["SEASON"] = dtPOLIST.Rows[i1]["SEASON"].ToString();
                        dr11["MONTH_YEAR"] = dtPOLIST.Rows[i1]["MONTH_YEAR"].ToString();
                        dr11["POID"] = dtPOLIST.Rows[i1]["POID"].ToString();
                        dr11["WK_PL"] = dtPOLIST.Rows[i1]["WK_PL"].ToString();
                        dr11["FACTORY LINE"] = dtPOLIST.Rows[i1]["FACTORY LINE"].ToString();
                        dr11["BOOK NO"] = dtPOLIST.Rows[i1]["BOOK NO"].ToString();

                        dr11["front_overloack"] = dtPOLIST.Rows[i1]["front_overloack"].ToString();
                        dr11["front_pocket"] = dtPOLIST.Rows[i1]["front_pocket"].ToString();
                        dr11["backpocket"] = dtPOLIST.Rows[i1]["backpocket"].ToString();

                        dr11["zip"] = dtPOLIST.Rows[i1]["zip"].ToString();
                        dr11["sideseam"] = dtPOLIST.Rows[i1]["sideseam"].ToString();
                        dr11["waistbandattach"] = dtPOLIST.Rows[i1]["waistbandattach"].ToString();

                        dr11["hem"] = dtPOLIST.Rows[i1]["hem"].ToString();
                        dr11["bartack"] = dtPOLIST.Rows[i1]["bartack"].ToString();
                        dr11["checking"] = dtPOLIST.Rows[i1]["checking"].ToString();
                        dr11["pressing"] = dtPOLIST.Rows[i1]["pressing"].ToString();
                        dr11["taging"] = dtPOLIST.Rows[i1]["taging"].ToString();


                        dr11["stichinghandoverdate"] = dtPOLIST.Rows[i1]["stichinghandoverdate"].ToString();
                        dr11["finishinghandoverdate"] = dtPOLIST.Rows[i1]["finishinghandoverdate"].ToString();
                        dr11["packinghandoverdate"] = dtPOLIST.Rows[i1]["pkinghandoverdate"].ToString();
                        dr11["RDHOVERDATE"] = dtPOLIST.Rows[i1]["RDHOVERDATE"].ToString();
                        dr11["HITID"] = dtPOLIST.Rows[i1]["HITID"].ToString();

                        dr11["FABRIC ISSUED"] = dtPOLIST.Rows[i1]["FABRIC ISSUED"].ToString();
                        dr11["TRIMS ISSUED"] = dtPOLIST.Rows[i1]["TRIMS ISSUED"].ToString();
                        dr11["FB INHOUSE"] = dtPOLIST.Rows[i1]["FB INHOUSE"].ToString();
                        dr11["SW INHOUSE"] = dtPOLIST.Rows[i1]["SW INHOUSE"].ToString();
                        dr11["PK INHOUSE"] = dtPOLIST.Rows[i1]["PK INHOUSE"].ToString();
                        dr11["CUT_QTY"] = dtPOLIST.Rows[i1]["TOTAL CUT QTY"].ToString();
                        dr11["PREFERENCE"] = dtPOLIST.Rows[i1]["PREFERENCE"].ToString();

                        //PREFERENCE
                        //DataColumn dc = new DataColumn("TITAL", typeof(string));

                        dt.Rows.Add(dr11);

                    }
                    DataRow dr111 = dt.NewRow();

                    dr111["[HEM]  POQTY"] = dtcategory.Rows[i]["ttlqty"].ToString();
                    dr111["[W/B ATTACH]   ET NO"] = "TTLQTY";
                    dt.Rows.Add(dr111);



                }
            }
            _execution = dt;

            gvexe.DataSource = dt;
            gvexe.Columns.IsReadOnly.Equals(true);
            gvexe.Columns["PO NO"].ReadOnly = true;
            gvexe.Columns["PO NO"].Width = 50;
            gvexe.Columns["FCY NAME"].Width = 50;
            gvexe.Columns["[F/OL]   BRANDNAME"].Width = 85;
            gvexe.Columns["[FRT/POCK]  MERCHNAME"].Width = 85;
            gvexe.Columns["[BACK/POCKT]  BUYER STYLENO"].Width = 85;
            gvexe.Columns["[ZIPPER]  BUYER ORDER NO"].Width = 85;
            gvexe.Columns["[SD/SEAM]  ETF NO"].Width = 50;
            gvexe.Columns["[W/B ATTACH]   ET NO"].Width = 50;
            gvexe.Columns["[HEM]  POQTY"].Width = 50;
            gvexe.Columns["[BARTAK]  COLOR"].Width = 50;
            gvexe.Columns["[CHECKING]  EX-FACTORY DATE"].Width = 80;
            gvexe.Columns["[PRESSING]  PLAN DATE"].Width = 80;
            gvexe.Columns["[TAGGING]   W/B TYPE"].Width = 50;
            gvexe.Columns["Front Pocket"].Width = 50;
            gvexe.Columns["SEAM"].Width = 50;
            gvexe.Columns["ADDITINAL"].Width = 50;
            gvexe.Columns["CM VAL"].Width = 50;
            gvexe.Columns["CUT PKT"].Width = 50;
            gvexe.Columns["TOTAL CUT PKT"].Width = 50;
            gvexe.Columns["SEASON"].Width = 50;
            gvexe.Columns["MONTH_YEAR"].Width = 50;
            gvexe.Columns["POID"].Width = 50;
            gvexe.Columns["WK_PL"].Width = 50;
            gvexe.Columns["FACTORY LINE"].Width = 50;
            gvexe.Columns["BOOK NO"].Width = 50;
            gvexe.Columns["TITAL"].Width = 300;

            gvexe.Columns["front_overloack"].Visible = false;
            gvexe.Columns["front_pocket"].Visible = false;
            gvexe.Columns["backpocket"].Visible = false;

            gvexe.Columns["MONTH_YEAR"].Visible = false;
            gvexe.Columns["WK_PL"].Visible = false;


            gvexe.Columns["zip"].Visible = false;
            gvexe.Columns["sideseam"].Visible = false;
            gvexe.Columns["waistbandattach"].Visible = false;
            gvexe.Columns["hem"].Visible = false;

            gvexe.Columns["bartack"].Visible = false;
            gvexe.Columns["checking"].Visible = false;
            gvexe.Columns["pressing"].Visible = false;
            gvexe.Columns["taging"].Visible = false;

            gvexe.Columns["FABRIC ISSUED"].Visible = false;
            gvexe.Columns["TRIMS ISSUED"].Visible = false;
            gvexe.Columns["FB INHOUSE"].Visible = false;
            gvexe.Columns["SW INHOUSE"].Visible = false;
            gvexe.Columns["PK INHOUSE"].Visible = false;

            Common.gridcolor1(gvexe);

        }

        private void BIND_WKWISEALLPOLIST_NEW(string _wk, string _weekname, Int32 _plnqty)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            DataColumn dc1_pono = new DataColumn("PONO", typeof(string));
            DataColumn dc2_bookno = new DataColumn("BOOKNO", typeof(string));
            DataColumn dc3_fcyname = new DataColumn("FCYNAME", typeof(string));
            DataColumn dc4_buyerstyleno = new DataColumn("BUYER STYLENO", typeof(string));
            DataColumn dc5_merchname = new DataColumn("MERCHNAME", typeof(string));
            DataColumn dc6_brandname = new DataColumn("BRANDNAME", typeof(string));
            DataColumn dc7_buyerorderno = new DataColumn("BUYER ORDER NO", typeof(string));
            //DataColumn dc_tital = new DataColumn("TITAL", typeof(string));
            DataColumn dc8_etfno = new DataColumn("ETFNO", typeof(string));
            DataColumn dc9_etno = new DataColumn("ETNO", typeof(string));
            DataColumn dc10_poqty = new DataColumn("POQTY", typeof(string));
            DataColumn dc11_color = new DataColumn("COLOR", typeof(string));
            DataColumn dc12_exfactorydt = new DataColumn("EX-FACTORY DATE", typeof(string));
            DataColumn dc13_plandate = new DataColumn("PLAN DATE", typeof(string));
            DataColumn dc14_cmvalue = new DataColumn("CM VAL", typeof(string));
            DataColumn dc15_TOTALCMVALUE = new DataColumn("TOTAL CM VALUE", typeof(string));
            DataColumn dc15_totalcutpkt = new DataColumn("TOTAL CUT PKT", typeof(string));
            DataColumn dc16_season = new DataColumn("SEASON", typeof(string));
            DataColumn dc17_cutpkt = new DataColumn("CUT PKT", typeof(string));

            DataColumn dc18_front_overlock = new DataColumn("FRONT O/LOCK", typeof(string));
            DataColumn dc19_front_pocket = new DataColumn("FRONT PKT", typeof(string));
            DataColumn dc21_zip = new DataColumn("ZIPPER", typeof(string));
            DataColumn dc20_backpocket = new DataColumn("BACK O/LOCK", typeof(string));

            DataColumn dc27_BACKPKT = new DataColumn("BACK PKT", typeof(string));
            DataColumn dc22_sideseam = new DataColumn("SIDESEAM", typeof(string));
            DataColumn dc23_waistbandattach = new DataColumn("W/BAND ATTACHING", typeof(string));

            DataColumn dc24_topstitch = new DataColumn("TOPSTITCH", typeof(string));
            DataColumn dc25_cutqty = new DataColumn("CUT_QTY", typeof(string));
            DataColumn dctaggin = new DataColumn("TAGGIN", typeof(string));
            DataColumn dc26_preference = new DataColumn("preference", typeof(string));



            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataTable dt_header = new System.Data.DataTable();
            System.Data.DataTable dtN = new System.Data.DataTable();

            dt.Columns.Add(dc1_pono);
            //dt.Columns.Add(dc2_bookno);
            dt.Columns.Add(dc3_fcyname);
            dt.Columns.Add(dc4_buyerstyleno);
            dt.Columns.Add(dc5_merchname);
            //dt.Columns.Add(dc_tital);
            dt.Columns.Add(dc6_brandname);
            //dt.Columns.Add(dc7_buyerorderno);
            dt.Columns.Add(dc8_etfno);
            dt.Columns.Add(dc9_etno);
            dt.Columns.Add(dc11_color);
            dt.Columns.Add(dc10_poqty);
            dt.Columns.Add(dc25_cutqty);
            dt.Columns.Add(dctaggin);
            //dt.Columns.Add(dc18_front_overlock);
            //dt.Columns.Add(dc19_front_pocket);
            //dt.Columns.Add(dc21_zip);
            //dt.Columns.Add(dc20_backpocket);
            //dt.Columns.Add(dc27_BACKPKT);
            //dt.Columns.Add(dc22_sideseam);
            //dt.Columns.Add(dc23_waistbandattach);
            //dt.Columns.Add(dc24_topstitch);
            //dt.Columns.Add(dc14_cmvalue);
            //dt.Columns.Add(dc15_TOTALCMVALUE);
            //dt.Columns.Add(dc17_cutpkt);
            //dt.Columns.Add(dc15_totalcutpkt);
            //dt.Columns.Add(dc16_season);
            //dt.Columns.Add(dc12_exfactorydt);
            //dt.Columns.Add(dc13_plandate);

            //dt.Columns.Add(dc26_preference);

            gvexe.DataSource = dt;
            System.Data.DataTable dtcategory = new System.Data.DataTable();
            dtcategory = null;


            System.Data.DataTable dtPOLIST = new System.Data.DataTable();
            dtPOLIST = null;

            //dtcategory = bal.getpolistbypoid("GETWKLISTBYID_WK", Convert.ToInt32(_wk));

            //if (dtcategory.Rows.Count > 0)
            {
                Int32 __ROWINDX = 0;
                Int32 _X = 0;
                //for (int i = 0; i < dtcategory.Rows.Count; i++)
                {
                    //dc6_brandname["BRANDNAME"] = _wk.ToUpper();

                    //dt.Rows.Add(dtcategory.Rows[0]["WK"].ToString());
                    dt.Rows.Add(_weekname);

                    dtPOLIST = bal.getpolistbypoid("GETPOLISTBYWID111", Convert.ToInt32(_wk));
                    //PREFERENCE
                    for (int i1 = 0; i1 < dtPOLIST.Rows.Count; i1++)
                    {
                        DataRow dr11 = dt.NewRow();
                        dr11["PONO"] = dtPOLIST.Rows[i1]["PONO"].ToString();
                        dr11["FCYNAME"] = dtPOLIST.Rows[i1]["FCY_NAME"].ToString();
                        dr11["BRANDNAME"] = dtPOLIST.Rows[i1]["BRANDNAME"].ToString();
                        dr11["MERCHNAME"] = dtPOLIST.Rows[i1]["MERCHNAME"].ToString();
                        dr11["BUYER STYLENO"] = dtPOLIST.Rows[i1]["BUYERSTYLENO"].ToString();
                        dr11["ETFNO"] = dtPOLIST.Rows[i1]["ETF NO"].ToString();
                        dr11["ETNO"] = dtPOLIST.Rows[i1]["ET NO"].ToString();
                        dr11["POQTY"] = dtPOLIST.Rows[i1]["POQTY"].ToString();
                        dr11["COLOR"] = dtPOLIST.Rows[i1]["COLOR"].ToString();
                        dr11["CUT_QTY"] = dtPOLIST.Rows[i1]["CUT_QTY"].ToString();
                        dr11["TAGGIN"] = dtPOLIST.Rows[i1]["TAGG_PCS"].ToString();

                        //dr11["EX-FACTORY DATE"] = dtPOLIST.Rows[i1]["EX-FACTORY DATE"].ToString();
                        //dr11["PLAN DATE"] = dtPOLIST.Rows[i1]["PLAN DATE"].ToString();
                        //dr11["CM VAL"] = dtPOLIST.Rows[i1]["CM VAL"].ToString();
                        //dr11["CUT PKT"] = dtPOLIST.Rows[i1]["CUT PKT"].ToString();
                        //dr11["TOTAL CM VALUE"] = dtPOLIST.Rows[i1]["TOTAL CM VALUE"].ToString();
                        //dr11["TOTAL CUT PKT"] = dtPOLIST.Rows[i1]["TOTAL CUT PKT"].ToString();
                        //dr11["SEASON"] = dtPOLIST.Rows[i1]["SEASON"].ToString();
                        //dr11["BOOKNO"] = dtPOLIST.Rows[i1]["BOOK NO"].ToString();

                        //dr11["CUT_QTY"] = dtPOLIST.Rows[i1]["TOTAL CUT QTY"].ToString();
                        //dr11["PREFERENCE"] = dtPOLIST.Rows[i1]["PREFERENCE"].ToString();
                        dt.Rows.Add(dr11);
                        gvexe.DataSource = dt;
                    }
                }
                DataRow dr111 = dt.NewRow();

                dr111["POQTY"] = _plnqty.ToString();
                dr111["ETNO"] = "TTLQTY";
                dt.Rows.Add(dr111);

                _execution = dt;

                gvexe.DataSource = dt;



                gvexe.Columns.IsReadOnly.Equals(true);
                gvexe.Columns["PONO"].ReadOnly = true;
                gvexe.Columns["PONO"].Width = 200;
                gvexe.Columns["FCYNAME"].Width = 50;
                gvexe.Columns["BRANDNAME"].Width = 85;
                gvexe.Columns["MERCHNAME"].Width = 85;
                gvexe.Columns["BUYER STYLENO"].Width = 100;
                //gvexe.Columns["BUYER ORDER NO"].Width = 85;
                gvexe.Columns["ETFNO"].Width = 50;
                gvexe.Columns["ETNO"].Width = 50;
                gvexe.Columns["POQTY"].Width = 60;
                gvexe.Columns["COLOR"].Width = 50;
                //gvexe.Columns["EX-FACTORY DATE"].Width = 80;
                //gvexe.Columns["PLAN DATE"].Width = 80;
                //gvexe.Columns["CM VAL"].Width = 50;
                //gvexe.Columns["CUT PKT"].Width = 50;
                //gvexe.Columns["TOTAL CUT PKT"].Width = 50;
                //gvexe.Columns["SEASON"].Width = 50;
                //gvexe.Columns["BOOKNO"].Width = 50;
                ////gvexe.Columns["TITAL"].Width = 300;
                //gvexe.Columns["PREFERENCE"].Visible = false;
                //gvexe.Columns["FRONT O/LOCK"].Width = 50;
                //gvexe.Columns["ZIPPER"].Width = 50;
                //gvexe.Columns["BACK O/LOCK"].Width = 50;
                //gvexe.Columns["BACK PKT"].Width = 50;
                //gvexe.Columns["SIDESEAM"].Width = 50;
                //gvexe.Columns["W/BAND ATTACHING"].Width = 50;
                //gvexe.Columns["TOPSTITCH"].Width = 50;
                Common.gridcolor2(gvexe);
                gvexe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
        }
        private void checkBox11_CheckedChanged(object sender, EventArgs e)
        {
            //gvexe.DataSource = null;
            //if (checkBox11.Checked == true)
            //{
            //    BIND_FACTORYANDLINEWISETOTALPOLIST(Convert.ToInt32(lblproductionid.Text));
            //}
            //else if (checkBox11.Checked == false)
            //{
            //    gvexe.DataSource = null;
            //}
        }

        private void gvexe_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            //DataGridViewRow tblrow = gvexe.Rows[e.RowIndex];

            //if (tblrow.Cells["backpocket"].Value.ToString().ToUpper() == "1")
            //{
            //    tblrow.Cells[9].Style.BackColor = Color.Green;
            //    tblrow.Cells[8].Style.BackColor = Color.Green;
            //    tblrow.Cells[7].Style.BackColor = Color.Green;
            //    tblrow.Cells[6].Style.BackColor = Color.Green;
            //    tblrow.Cells[9].ToolTipText = "BACK POCKET";

            //}
            //if (tblrow.Cells["front_pocket"].Value.ToString().ToUpper() == "1")
            //{
            //    tblrow.Cells[7].ToolTipText = "FRONT POCKET";
            //    tblrow.Cells[7].Style.BackColor = Color.Green;
            //    tblrow.Cells[6].Style.BackColor = Color.Green;

            //}
            //if (tblrow.Cells["front_overloack"].Value.ToString().ToUpper() == "1")
            //{
            //    tblrow.Cells[6].Style.BackColor = Color.Green;
            //    tblrow.Cells[6].ToolTipText = "FRONT OVER LOCK";
            //}

            //if (tblrow.Cells["zip"].Value.ToString().ToUpper() == "1")
            //{
            //    tblrow.Cells[9].Style.BackColor = Color.Green;
            //    tblrow.Cells[8].Style.BackColor = Color.Green;
            //    tblrow.Cells[7].Style.BackColor = Color.Green;
            //    tblrow.Cells[6].Style.BackColor = Color.Green;
            //    tblrow.Cells[9].ToolTipText = "ZIP";
            //}
            //if (tblrow.Cells["sideseam"].Value.ToString().ToUpper() == "1")
            //{
            //    tblrow.Cells[10].Style.BackColor = Color.Green;
            //    tblrow.Cells[9].Style.BackColor = Color.Green;
            //    tblrow.Cells[8].Style.BackColor = Color.Green;
            //    tblrow.Cells[7].Style.BackColor = Color.Green;
            //    tblrow.Cells[6].Style.BackColor = Color.Green;
            //    tblrow.Cells[10].ToolTipText = "SIDE SEAM";
            //}

            //if (tblrow.Cells["waistbandattach"].Value.ToString().ToUpper() == "1")
            //{
            //    tblrow.Cells[11].Style.BackColor = Color.Green;
            //    tblrow.Cells[10].Style.BackColor = Color.Green;
            //    tblrow.Cells[9].Style.BackColor = Color.Green;
            //    tblrow.Cells[8].Style.BackColor = Color.Green;
            //    tblrow.Cells[7].Style.BackColor = Color.Green;
            //    tblrow.Cells[6].Style.BackColor = Color.Green;
            //    tblrow.Cells[11].ToolTipText = "WAIST BAND ATTACH";
            //}
            //if (tblrow.Cells["hem"].Value.ToString().ToUpper() == "1")
            //{
            //    tblrow.Cells[12].Style.BackColor = Color.Green;
            //    tblrow.Cells[11].Style.BackColor = Color.Green;
            //    tblrow.Cells[10].Style.BackColor = Color.Green;
            //    tblrow.Cells[9].Style.BackColor = Color.Green;
            //    tblrow.Cells[8].Style.BackColor = Color.Green;
            //    tblrow.Cells[7].Style.BackColor = Color.Green;
            //    tblrow.Cells[6].Style.BackColor = Color.Green;
            //    tblrow.Cells[12].ToolTipText = "HEM";
            //}

            //if (tblrow.Cells["bartack"].Value.ToString().ToUpper() == "1")
            //{
            //    tblrow.Cells[13].Style.BackColor = Color.Green;
            //    tblrow.Cells[12].Style.BackColor = Color.Green;
            //    tblrow.Cells[11].Style.BackColor = Color.Green;
            //    tblrow.Cells[10].Style.BackColor = Color.Green;
            //    tblrow.Cells[9].Style.BackColor = Color.Green;
            //    tblrow.Cells[8].Style.BackColor = Color.Green;
            //    tblrow.Cells[7].Style.BackColor = Color.Green;
            //    tblrow.Cells[6].Style.BackColor = Color.Green;
            //    tblrow.Cells[13].ToolTipText = "BARTACK";
            //}

            //if (tblrow.Cells["checking"].Value.ToString().ToUpper() == "1")
            //{
            //    tblrow.Cells[14].Style.BackColor = Color.Green;
            //    tblrow.Cells[13].Style.BackColor = Color.Green;
            //    tblrow.Cells[12].Style.BackColor = Color.Green;
            //    tblrow.Cells[11].Style.BackColor = Color.Green;
            //    tblrow.Cells[10].Style.BackColor = Color.Green;
            //    tblrow.Cells[9].Style.BackColor = Color.Green;
            //    tblrow.Cells[8].Style.BackColor = Color.Green;
            //    tblrow.Cells[7].Style.BackColor = Color.Green;
            //    tblrow.Cells[6].Style.BackColor = Color.Green;
            //    tblrow.Cells[14].ToolTipText = "CHECKING";
            //}

            //if (tblrow.Cells["pressing"].Value.ToString().ToUpper() == "1")
            //{
            //    tblrow.Cells[15].Style.BackColor = Color.Green;
            //    tblrow.Cells[14].Style.BackColor = Color.Green;
            //    tblrow.Cells[13].Style.BackColor = Color.Green;
            //    tblrow.Cells[12].Style.BackColor = Color.Green;
            //    tblrow.Cells[11].Style.BackColor = Color.Green;
            //    tblrow.Cells[10].Style.BackColor = Color.Green;
            //    tblrow.Cells[9].Style.BackColor = Color.Green;
            //    tblrow.Cells[8].Style.BackColor = Color.Green;
            //    tblrow.Cells[7].Style.BackColor = Color.Green;
            //    tblrow.Cells[6].Style.BackColor = Color.Green;
            //    tblrow.Cells[15].ToolTipText = "PRESSING";
            //}

            //if (tblrow.Cells["taging"].Value.ToString().ToUpper() == "1")
            //{
            //    tblrow.Cells[16].Style.BackColor = Color.Green;
            //    tblrow.Cells[15].Style.BackColor = Color.Green;
            //    tblrow.Cells[14].Style.BackColor = Color.Green;
            //    tblrow.Cells[13].Style.BackColor = Color.Green;
            //    tblrow.Cells[12].Style.BackColor = Color.Green;
            //    tblrow.Cells[11].Style.BackColor = Color.Green;
            //    tblrow.Cells[10].Style.BackColor = Color.Green;
            //    tblrow.Cells[9].Style.BackColor = Color.Green;
            ////tblrow.Cells[8].Style.BackColor = Color.Green;
            //    tblrow.Cells[7].Style.BackColor = Color.Green;
            //    tblrow.Cells[6].Style.BackColor = Color.Green;
            //    tblrow.Cells[16].ToolTipText = "TAGING";
            //}

            //if (tblrow.Cells["FABRIC ISSUED"].Value.ToString().ToUpper() == "YES")
            //{
            //    tblrow.Cells[5].Style.BackColor = Color.Green;
            //    tblrow.Cells[5].ToolTipText = "FB ISSUED";
            //}
            //if (tblrow.Cells["TRIMS ISSUED"].Value.ToString().ToUpper() == "YES")
            //{
            //    tblrow.Cells[4].Style.BackColor = Color.Green;
            //    tblrow.Cells[4].ToolTipText = "TM ISSUED";
            //}
            //if (tblrow.Cells["FB INHOUSE"].Value.ToString().ToUpper() == "YES")
            //{
            //    tblrow.Cells[3].Style.BackColor = Color.Green;
            //    tblrow.Cells[3].ToolTipText = "FB INHOUSE";
            //}
            //if (tblrow.Cells["SW INHOUSE"].Value.ToString().ToUpper() == "YES")
            //{
            //    tblrow.Cells[2].Style.BackColor = Color.Green;
            //    tblrow.Cells[2].ToolTipText = "SW INHOUSE";
            //}
            //if (tblrow.Cells["STATUS"].Value.ToString().ToUpper() == "PENDING")
            //{
            //    tblrow.Cells[1].Style.BackColor = Color.Red;

            //}
            //else { tblrow.Cells[1].Style.BackColor = Color.Green; }


            //if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            //{
            //    gvexe.Rows[e.RowIndex].Cells["status"].Style.BackColor = Color.Red;

            //}
            //if (tblrow.Cells["status"].Value.ToString().ToUpper() == "ISSUED")
            //{
            //    gvexe.Rows[e.RowIndex].Cells["status"].Style.BackColor = Color.Green;
            //}

            //if (tblrow.Cells["backpocket"].Value.ToString().ToUpper() == "1")
            //{
            //    gvexe.Rows[e.RowIndex].Cells[8].Style.BackColor = Color.Green;
            //    gvexe.Rows[e.RowIndex].Cells[8].ToolTipText = "BACK POCKET";
            //}
            //if (tblrow.Cells["front_pocket"].Value.ToString().ToUpper() == "1")
            //{
            //    gvexe.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Green;
            //    gvexe.Rows[e.RowIndex].Cells[7].ToolTipText = "FRONT POCKET";
            //}
            //if (tblrow.Cells["front_overloack"].Value.ToString().ToUpper() == "1")
            //{
            //    gvexe.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Green;
            //    gvexe.Rows[e.RowIndex].Cells[6].ToolTipText = "FRONT OVER LOCK";
            //}

            //if (tblrow.Cells["zip"].Value.ToString().ToUpper() == "1")
            //{
            //    gvexe.Rows[e.RowIndex].Cells[9].Style.BackColor = Color.Green;
            //    gvexe.Rows[e.RowIndex].Cells[9].ToolTipText = "ZIP";
            //}
            //if (tblrow.Cells["sideseam"].Value.ToString().ToUpper() == "1")
            //{
            //    gvexe.Rows[e.RowIndex].Cells[10].Style.BackColor = Color.Green;
            //    gvexe.Rows[e.RowIndex].Cells[10].ToolTipText = "SIDE SEAM";
            //}

            //if (tblrow.Cells["waistbandattach"].Value.ToString().ToUpper() == "1")
            //{
            //    gvexe.Rows[e.RowIndex].Cells[11].Style.BackColor = Color.Green;
            //    gvexe.Rows[e.RowIndex].Cells[11].ToolTipText = "WAIST BAND ATTACH";
            //}
            //if (tblrow.Cells["hem"].Value.ToString().ToUpper() == "1")
            //{
            //    gvexe.Rows[e.RowIndex].Cells[12].Style.BackColor = Color.Green;
            //    gvexe.Rows[e.RowIndex].Cells[12].ToolTipText = "HEM";
            //}

            //if (tblrow.Cells["bartack"].Value.ToString().ToUpper() == "1")
            //{
            //    gvexe.Rows[e.RowIndex].Cells[13].Style.BackColor = Color.Green;
            //    gvexe.Rows[e.RowIndex].Cells[13].ToolTipText = "BARTACK";
            //}

            //if (tblrow.Cells["checking"].Value.ToString().ToUpper() == "1")
            //{
            //    gvexe.Rows[e.RowIndex].Cells[14].Style.BackColor = Color.Green;
            //    gvexe.Rows[e.RowIndex].Cells[14].ToolTipText = "CHECKING";
            //}

            //if (tblrow.Cells["pressing"].Value.ToString().ToUpper() == "1")
            //{
            //    gvexe.Rows[e.RowIndex].Cells[15].Style.BackColor = Color.Green;
            //    gvexe.Rows[e.RowIndex].Cells[15].ToolTipText = "PRESSING";
            //}

            //if (tblrow.Cells["taging"].Value.ToString().ToUpper() == "1")
            //{
            //    gvexe.Rows[e.RowIndex].Cells[16].Style.BackColor = Color.Green;
            //    gvexe.Rows[e.RowIndex].Cells[16].ToolTipText = "TAGING";
            //}

            //DataGridViewRow tblrow = gvexe.Rows[e.RowIndex];
            //DataTable dt = new DataTable();
            //BAL_booking bal = new BAL_booking();
            //dt = null;
            //dt = bal.getpolistbypoid("GETWKLISTBYID", Convert.ToInt32(lblproductionid.Text));
            //string _wkname = string.Empty;
            //Int32 _ttlqty = 0;
            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    _wkname = dt.Rows[i][1].ToString();
            //    _ttlqty= Convert.ToInt32(dt.Rows[i][0].ToString());

            //    if (tblrow.Cells[5].Value.ToString().Trim() == _wkname.Trim())
            //    {
            //        tblrow.DefaultCellStyle.BackColor = Color.Black;
            //        tblrow.DefaultCellStyle.ForeColor = Color.White;
            //        tblrow.Cells[1].ReadOnly = true;
            //        //tblrow.Cells[e.RowIndex].ReadOnly = true;
            //        tblrow.ReadOnly = true;
            //    }


            //    if (tblrow.Cells[10].Value.ToString().Trim() == _ttlqty.ToString().Trim())
            //    {
            //        tblrow.Cells[10].Style.BackColor = Color.BlueViolet;
            //        tblrow.Cells[10].Style.ForeColor = Color.White;
            //        tblrow.Cells[1].ReadOnly = true;
            //        //tblrow.Cells[e.RowIndex].ReadOnly = true;
            //        tblrow.ReadOnly = true;
            //    }
            //}
        }

        private void rbtmonthwisepolist_execution_CheckedChanged(object sender, EventArgs e)
        {
            gvexe.DataSource = null;
            if (rbtmonthwisepolist_execution.Checked == true)
            {
                BIND_MONTHWISEALLPOLIST(Convert.ToInt32(lblproductionid.Text));
            }
        }

        private void rbtwkpolist_execution_CheckedChanged(object sender, EventArgs e)
        {
            gvexe.DataSource = null;
            if (rbtwkpolist_execution.Checked == true)
            {
                foreach (DataGridViewRow dr in gvweekplnqty.Rows)
                {

                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {

                        BIND_WKWISEALLPOLIST(Convert.ToInt32(dr.Cells["wid"].Value.ToString()));
                        //dtPOLIST = bal.Balanceqtybypocontrolchart("GETPOLISTBYWID", Convert.ToInt32(dr.Cells["wid"].Value.ToString()));


                    }
                }
            }
        }

        private void chkshipmode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkshipmode.Checked == true)
            {
                pnlpoint.Visible = true;
                pnlchangeshipmode.Visible = true;
                pnlchangeshipmode.BringToFront();
            }
            else if (chkshipmode.Checked == false)
            {
                pnlpoint.Visible = false;
                pnlchangeshipmode.Visible = false;

            }
        }

        private void btnchangeshipmode_Click(object sender, EventArgs e)
        {

        }

        private void btnchangeshipmode_Click_1(object sender, EventArgs e)
        {
            for (int i = 0; i < gvmasterpolist.SelectedRows.Count; i++)
            {
                Int32 _BOOKNO = Convert.ToInt32(gvmasterpolist.SelectedRows[i].Cells["BOOK NO"].Value);
                string _PONO = (gvmasterpolist.SelectedRows[i].Cells["PONO"].Value).ToString();
                histryofcomments_POST(_PONO, _BOOKNO, cmdmaster_shipmode.Text.Trim().ToUpper());


            }
        }

        private void gvmasterpolist_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //object val515 = gvmasterpolist.Rows[e.RowIndex].Cells[18].Value;
            //object val616 = gvmasterpolist.Rows[e.RowIndex].Cells[19].Value;

            ////if (val1 != null && val2 != null && val3 != null && val4 != null && val5 != null && val6 != null && val11 != null && val21 != null && val31 != null && val41 != null && val51 != null && val61 != null && val111 != null && val211 != null && val311 != null && val411 != null && val511 != null && val611 != null && val515 != null && val616 != null)
            //if (val1 != null && val2 != null && val3 != null && val4 != null && val5 != null && val6 != null && val11 != null && val21 != null && val31 != null && val41 != null && val51 != null && val61 != null && val111 != null && val211 != null && val311 != null && val411 != null && val511 != null)
            //{

            //    if (_SUMVAL == _orderqty)
            //    {
            //        gvmasterpolist.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.Green;
            //    }
            //}

        }
        public void UPDATEPOPROCESS(string _PROCESS)
        {
            for (int i = 0; i < gvexe.SelectedRows.Count; i++)
            {
                Int32 _POID = Convert.ToInt32(gvexe.SelectedRows[i].Cells["POID"].Value);
                BAL_booking BAL = new BAL_booking();
                DataTable dt = new DataTable();
                if (_PROCESS == "front_overloack")
                {
                    dt = BAL.getpoprocesschart("UPDATEPROCEESS_FRONT_OVERLOACK", _POID, 1);

                }
                else if (_PROCESS == "front_pocket")
                {
                    dt = BAL.getpoprocesschart("UPDATEPROCEESS_FRONT_pocket", _POID, 1);
                }
                else if (_PROCESS == "backpocket")
                {
                    dt = BAL.getpoprocesschart("UPDATEPROCEESS_backpocket", _POID, 1);
                }
                else if (_PROCESS == "zip")
                {
                    dt = BAL.getpoprocesschart("UPDATEPROCEESS_ZIP", _POID, 1);
                }
                else if (_PROCESS == "sideseam")
                {
                    dt = BAL.getpoprocesschart("UPDATEPROCEESS_SIDESEAM", _POID, 1);
                }
                else if (_PROCESS == "waistbandattach")
                {
                    dt = BAL.getpoprocesschart("UPDATEPROCEESS_WAISTBANDATTACH", _POID, 1);
                }
                else if (_PROCESS == "hem")
                {
                    dt = BAL.getpoprocesschart("UPDATEPROCEESS_HEM", _POID, 1);
                }
                else if (_PROCESS == "bartack")
                {
                    dt = BAL.getpoprocesschart("UPDATEPROCEESS_BARTACK", _POID, 1);
                }
                else if (_PROCESS == "checking")
                {
                    dt = BAL.getpoprocesschart("UPDATEPROCEESS_CHECKING", _POID, 1);
                }
                else if (_PROCESS == "pressing")
                {
                    dt = BAL.getpoprocesschart("UPDATEPROCEESS_PRESSING", _POID, 1);
                }
                else if (_PROCESS == "taging")
                {
                    dt = BAL.getpoprocesschart("UPDATEPROCEESS_TAGING", _POID, 1);
                }

            }
            MessageBox.Show(_PROCESS + " Update Successfully");
            update_exe();
        }
        private void gvmasterpolist_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.F1)
            //{
            //    UPDATEPOSTATUS("SHIPPED");

            //}

            //if (e.KeyCode == Keys.F6)
            //{
            //    UPDATEPO_fcynameinmasterchart();

            //}
            //else if (e.KeyCode == Keys.F2)
            //{
            //    UPDATEPOSTATUS("PACKED");

            //}

            //else if (e.KeyCode == Keys.F3)
            //{
            //    UPDATEPOSTATUS("PRODUCTION STARTED");

            //}
            //else if (e.KeyCode == Keys.F4)
            //{
            //    UPDATEPOSTATUS("ISSUED");
            //}

            //else if (e.KeyCode == Keys.F5)
            //{
            //    UPDATEPOSTATUS("CANCEL");
            //}

        }

        private void UPDATEPOSTATUS(string _process)
        {
            for (int i = 0; i < gvmasterpolist.SelectedRows.Count; i++)
            {
                Int32 _HITID = Convert.ToInt32(gvmasterpolist.SelectedRows[i].Cells["HITID"].Value);
                BAL_booking BAL = new BAL_booking();
                DataTable dt = new DataTable();
                dt = BAL.UPDATEPO_SHIPPED("UPDATEPO_SHIPPED", _HITID);


            }
            MessageBox.Show(_process + " UPDATED SUCCESSFULLY");
        }

        private void UPDATEPO_fcynameinmasterchart()
        {
            for (int i = 0; i < gvmasterpolist.SelectedRows.Count; i++)
            {
                Int32 _HITID = Convert.ToInt32(gvmasterpolist.SelectedRows[i].Cells["HITID"].Value);
                BAL_booking BAL = new BAL_booking();
                DataTable dt = new DataTable();
                dt = BAL.UPDATEPO_fcynameinmasterchart("UPDATEPO_fcynameinmasterchart", cmbfcyname.Text.Trim(), _HITID);


            }
            MessageBox.Show("FACTORY MOVE UPDATED SUCCESSFULLY");
        }
        public void update_exe()
        {
            gvexe.DataSource = null;
            if (rbtmonthwisepolist_execution.Checked == true)
            {
                BIND_MONTHWISEALLPOLIST(Convert.ToInt32(lblproductionid.Text));
            }
            if (rbtwkpolist_execution.Checked == true)
            {
                BIND_WKWISEALLPOLIST(Convert.ToInt32(lblproductionid.Text));
            }
            if (rbtfcywithlinettlpolist.Checked == true)
            {
                BIND_FACTORYANDLINEWISETOTALPOLIST(Convert.ToInt32(lblproductionid.Text));
            }
            if (radioButton1.Checked == true)
            {
                BIND_FACTORYANDLINEWISETOTALPOLIST1(Convert.ToInt32(lblproductionid.Text));
            }
        }
        private void gvexe_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.F1)
            {
                UPDATEPOPROCESS("front_overloack");

            }
            if (e.KeyCode == System.Windows.Forms.Keys.F2)
            {
                UPDATEPOPROCESS("front_pocket");

            }
            if (e.KeyCode == System.Windows.Forms.Keys.F3)
            {
                UPDATEPOPROCESS("backpocket");

            }
            if (e.KeyCode == System.Windows.Forms.Keys.F4)
            {
                UPDATEPOPROCESS("zip");

            }
            if (e.KeyCode == System.Windows.Forms.Keys.F5)
            {
                UPDATEPOPROCESS("sideseam");

            }
            if (e.KeyCode == System.Windows.Forms.Keys.F6)
            {
                UPDATEPOPROCESS("waistbandattach");

            }
            if (e.KeyCode == System.Windows.Forms.Keys.F7)
            {
                UPDATEPOPROCESS("hem");

            }
            if (e.KeyCode == System.Windows.Forms.Keys.F8)
            {
                UPDATEPOPROCESS("bartack");

            }
            if (e.KeyCode == System.Windows.Forms.Keys.F9)
            {
                UPDATEPOPROCESS("checking");

            }
            if (e.KeyCode == System.Windows.Forms.Keys.F10)
            {
                UPDATEPOPROCESS("pressing");

            }
            if (e.KeyCode == System.Windows.Forms.Keys.F11)
            {
                UPDATEPOPROCESS("taging");

            }

            if (e.KeyCode == System.Windows.Forms.Keys.C)
            {

                for (int i = 0; i < gvexe.SelectedRows.Count; i++)
                {
                    Int32 _POID = Convert.ToInt32(gvexe.SelectedRows[i].Cells["POID"].Value);
                    Int32 _poplannedid = Convert.ToInt32(gvexe.SelectedRows[i].Cells["poplannedid"].Value);
                    lscopy.Add(_POID.ToString()); lscopy.Add(_poplannedid.ToString());
                }
            }
            if (e.KeyCode == System.Windows.Forms.Keys.V)
            {
                for (int i = 0; i < gvexe.SelectedRows.Count; i++)
                {
                    Int32 _POID = Convert.ToInt32(gvexe.SelectedRows[i].Cells["POID"].Value);
                    Int32 _poplannedid = Convert.ToInt32(gvexe.SelectedRows[i].Cells["poplannedid"].Value);
                    lspast.Add(_POID.ToString()); lspast.Add(_poplannedid.ToString());
                }

                Int32 _copy_poid = Convert.ToInt32(lscopy[0].ToString());
                Int32 _copy_poplannedid = Convert.ToInt32(lscopy[1].ToString());

                Int32 _past_poid = Convert.ToInt32(lspast[0].ToString());
                Int32 _past_poplannedid = Convert.ToInt32(lspast[1].ToString());

                App_Code.erpdbDataContext CONTEXT = new garment_erp2.App_Code.erpdbDataContext();

                var UPDATEID = (from x in CONTEXT.productionplanningdetails
                                where x.poplannedid == _copy_poplannedid
                                select x).ToList();
                if (UPDATEID.Count() > 0)
                {
                    foreach (App_Code.productionplanningdetail pm in UPDATEID)
                    {
                        pm.poid = _past_poid;
                        CONTEXT.SubmitChanges();
                    }
                }
                var UPDATEID1 = (from x in CONTEXT.productionplanningdetails
                                 where x.poplannedid == _past_poplannedid
                                 select x).ToList();
                if (UPDATEID1.Count() > 0)
                {
                    foreach (App_Code.productionplanningdetail pm in UPDATEID1)
                    {
                        pm.poid = _copy_poid;
                        CONTEXT.SubmitChanges();
                    }
                }

            }


        }

        private void cmbweeklyplandate_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblselectedfactorywisettlqty.Text = "0";
            LBLPLANNEDQTY.Text = "0";
            if (cmbplnfactoryname.Text != "System.Data.DataRowView")
            {
                BAL_booking bal = new BAL_booking();
                DataTable dtcheckqty = new DataTable();
                dtcheckqty = null;
                dtcheckqty = bal.getpoprocesschart("checkpointplannedqty", Convert.ToInt32(cmbweeklyplandate.SelectedValue.ToString()), Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));
                if (dtcheckqty.Rows.Count > 0)
                {
                    DataTable dtcheckqty1 = new DataTable();
                    dtcheckqty1 = null;
                    dtcheckqty1 = bal.getpolistbypoid("checkpointplannedqty1", Convert.ToInt32(cmbplnfactoryname.SelectedValue.ToString()));
                    if (dtcheckqty1.Rows.Count > 0)
                    {
                        lblselectedfactorycapacity.Text = "TOTAL CAPACITY : " + dtcheckqty1.Rows[0]["linecapacity"].ToString();

                        Int32 _POQTY = 0;
                        if (dtcheckqty.Rows.Count > 0 && dtcheckqty.Rows[0][0].ToString() != "") { _POQTY = Convert.ToInt32(dtcheckqty.Rows[0]["POQTY"].ToString()); }

                        Int32 _PLANNEDQTY = 0;
                        if (dtcheckqty.Rows.Count > 0 && dtcheckqty.Rows[0][0].ToString() != "") { _PLANNEDQTY = Convert.ToInt32(dtcheckqty.Rows[0]["POQTY"].ToString()); }

                        Int32 _BALQTYTOPLAN = 0;
                        _BALQTYTOPLAN = Convert.ToInt32(dtcheckqty1.Rows[0]["linecapacity"].ToString()) - _POQTY;
                        if (dtcheckqty.Rows.Count > 0)
                        {
                            lblselectedfactorywisettlqty.Text = "AVAILABLE SPACE : " + _BALQTYTOPLAN.ToString();
                            LBLPLANNEDQTY.Text = "PLANNED QTY : " + _PLANNEDQTY.ToString();
                        }
                    }
                }
            }
        }

        private void rbtplandate_CheckedChanged_1(object sender, EventArgs e)
        {
            if (rbtplandate.Checked == true)
            {
                dptfrom.Enabled = true; dptto.Enabled = true; dptfrom.Focus();
            }
            else if (rbtplandate.Checked == false)
            {
                dptto.Enabled = false; dptfrom.Enabled = false;
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pnlsendingmail_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvmasterpolist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chkmaster_display_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            gvexe.DataSource = null;
            if (radioButton1.Checked == true)
            {
                BIND_FACTORYANDLINEWISETOTALPOLIST1(Convert.ToInt32(lblproductionid.Text));
            }
            else if (radioButton1.Checked == false)
            {
                gvexe.DataSource = null;
            }
        }
        private void button5_Click_1(object sender, EventArgs e)
        {
            for (int j = 0; j < this.gvexe.SelectedRows.Count; j++)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dtup = new DataTable();
                dtup = null;
                Int32 _currentpoid = Convert.ToInt32(this.gvexe["poid", gvexe.SelectedRows[0].Index].Value);
                Int32 _poid_UP = Convert.ToInt32(this.gvexe["poid", gvexe.SelectedRows[0].Index - 1].Value);

                Int32 _preferenceid = Convert.ToInt32(this.gvexe["preference", gvexe.SelectedRows[0].Index].Value);
                Int32 __preferenceid_UP = Convert.ToInt32(this.gvexe["preference", gvexe.SelectedRows[0].Index - 1].Value);


                dtup = bal.UPDATESEQPOID("UPDATESEQPOID", _currentpoid, _poid_UP, __preferenceid_UP, _preferenceid);
                this.gvexe["poid", gvexe.SelectedRows[0].Index - 1].Selected = true;

                gvexe.DataSource = null;
                if (radioButton1.Checked == true)
                {
                    BIND_FACTORYANDLINEWISETOTALPOLIST1(Convert.ToInt32(lblproductionid.Text));
                }
                else if (rbtwkpolist_execution.Checked == true)
                {
                    BIND_WKWISEALLPOLIST(Convert.ToInt32(lblproductionid.Text));
                }
                else if (rbtmonthwisepolist_execution.Checked == true)
                {
                    BIND_MONTHWISEALLPOLIST(Convert.ToInt32(lblproductionid.Text));
                }
                else if (rbtfcywithlinettlpolist.Checked == true)
                {
                    BIND_FACTORYANDLINEWISETOTALPOLIST(Convert.ToInt32(lblproductionid.Text));
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            for (int j = 0; j < this.gvexe.SelectedRows.Count; j++)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dtup = new DataTable();
                dtup = null;
                Int32 _currentpoid = Convert.ToInt32(this.gvexe["poid", gvexe.SelectedRows[0].Index].Value);
                Int32 _poid_UP = Convert.ToInt32(this.gvexe["poid", gvexe.SelectedRows[0].Index + 1].Value);

                Int32 _preferenceid = Convert.ToInt32(this.gvexe["preference", gvexe.SelectedRows[0].Index].Value);
                Int32 __preferenceid_UP = Convert.ToInt32(this.gvexe["preference", gvexe.SelectedRows[0].Index + 1].Value);


                dtup = bal.UPDATESEQPOID("UPDATESEQPOID", _currentpoid, _poid_UP, __preferenceid_UP, _preferenceid);

                gvexe.DataSource = null;
                if (radioButton1.Checked == true)
                {
                    BIND_FACTORYANDLINEWISETOTALPOLIST1(Convert.ToInt32(lblproductionid.Text));
                }
                else if (rbtwkpolist_execution.Checked == true)
                {
                    BIND_WKWISEALLPOLIST(Convert.ToInt32(lblproductionid.Text));
                }
                else if (rbtmonthwisepolist_execution.Checked == true)
                {
                    BIND_MONTHWISEALLPOLIST(Convert.ToInt32(lblproductionid.Text));
                }
                else if (rbtfcywithlinettlpolist.Checked == true)
                {
                    BIND_FACTORYANDLINEWISETOTALPOLIST(Convert.ToInt32(lblproductionid.Text));
                }
            }
        }

        private void gvexe_DragDrop(object sender, DragEventArgs e)
        {
            int rowIndexOfItemUnderMouseToDrop;
            Point clientPoint = gvexe.PointToClient(new Point(e.X, e.Y));
            rowIndexOfItemUnderMouseToDrop = gvexe.HitTest(clientPoint.X, clientPoint.Y).RowIndex;

            if (e.Effect == DragDropEffects.Move)
            {
                gvexe.Rows.RemoveAt(rowIndexFromMouseDown);
                gvexe.Rows.Insert(rowIndexOfItemUnderMouseToDrop, rw);
            }
        }

        private void gvexe_DragEnter(object sender, DragEventArgs e)
        {
            if (gvexe.SelectedRows.Count > 0)
            {
                e.Effect = DragDropEffects.Move;
            }
        }
        int rowIndexFromMouseDown;
        DataGridViewRow rw;

        private void gvexe_MouseClick(object sender, MouseEventArgs e)
        {
            if (gvexe.SelectedRows.Count == 1)
            {
                if (e.Button == MouseButtons.Left)
                {
                    rw = gvexe.SelectedRows[0];
                    rowIndexFromMouseDown = gvexe.SelectedRows[0].Index;
                    gvexe.DoDragDrop(rw, DragDropEffects.Move);
                }
            }
        }

        private void txtpoplanpo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                gvpomasterchart.DataSource = null;
                dt = bal.GETWKPLLISTBYMONTHANDYEAR("GETPOLISTBYPONO_unplanned", txtpoplanpo.Text.Trim());

                if (dt.Rows.Count > 0)
                {

                    gvpomasterchart.DataSource = dt;
                    Common.gridcolor1(gvpomasterchart);
                }

            }
        }

        private void groupBox3_Enter_1(object sender, EventArgs e)
        {

        }

        private void checkBox10_CheckedChanged_1(object sender, EventArgs e)
        {

        }
        public void UPDATEBOMORDER()
        {
            App_Code.erpdbDataContext CONEXT = new erpdbDataContext();

            //for (int jm = 1000; jm < 1415; jm++)
            //{

            var GETALL = (from x in CONEXT.styleorderitemdetails
                          where x.styleorderid == Convert.ToInt32(1647)
                          select x).ToList();
            if (GETALL.Count() > 0)
            {
                for (int i = 0; i < GETALL.Count(); i++)
                {
                    var getitemdetails = (from x in CONEXT.createbomdetails
                                          where x.styleorderitemid == Convert.ToInt32(GETALL[i].styleorderitemid.ToString())
                                          select x).ToList();

                    if (getitemdetails.Count() > 0)
                    {
                        for (int j = 0; j < getitemdetails.Count(); j++)
                        {
                            decimal _EXCESS = decimal.Zero;
                            decimal _CONS = decimal.Zero;
                            string _unitinqy = string.Empty;
                            string _size = string.Empty;
                            Int32 _ctgnid = 0;
                            var getctgname = (from x in CONEXT.trimssubcategorydetails
                                              where x.trimssubcategoryid == Convert.ToInt32(getitemdetails[j].trimssubcategoryid.ToString())
                                              select x).ToList();
                            _ctgnid = Convert.ToInt32(getctgname[0].trimscategoryid);

                            Int32 _OQTY = 0;
                            if (getitemdetails[j].excess != "")
                            {
                                _EXCESS = Convert.ToDecimal(getitemdetails[j].excess);
                            }
                            if (getitemdetails[j].consuption != "")
                            {
                                _CONS = Convert.ToDecimal(getitemdetails[j].consuption);
                            }
                            if (getitemdetails[j].unitinqty == null)
                            {
                                _unitinqy = "0";
                            }
                            else
                            {
                                _unitinqy = getitemdetails[j].unitinqty;
                            }
                            decimal _actualqty = decimal.Zero;

                            if (getitemdetails[j].issizewise == "YES")
                            {
                                if (getitemdetails[j].size != null)
                                {
                                    _size = getitemdetails[j].size;
                                }
                                BAL_booking BAL = new BAL_booking();
                                DataTable DTS = new DataTable();
                                DTS = BAL.getwaisthitwiseanddeleverywise_waist_mixcrtn("UPDATESIZEBREAKDOWNSHEET", Convert.ToInt32(GETALL[i].styleorderitemid), _size);
                                if (DTS.Rows.Count > 0)
                                {
                                    _OQTY = Convert.ToInt32(DTS.Rows[0][0].ToString());
                                    _actualqty = Calculate_totalqty1(Convert.ToDecimal(_CONS), Convert.ToDecimal(_EXCESS), Convert.ToInt32(_OQTY), (_size), (_unitinqy), Convert.ToInt32(getitemdetails[j].bomitemid), _ctgnid);
                                    _actualqty = decimal.Round(_actualqty);
                                }
                            }
                            else if (getitemdetails[j].issizewise == "NO")
                            {
                                if (getitemdetails[j].count != null)
                                {
                                    _size = getitemdetails[j].count;
                                }

                                _OQTY = Convert.ToInt32(GETALL[i].orderqty);
                                _actualqty = Calculate_totalqty1(Convert.ToDecimal(_CONS), Convert.ToDecimal(_EXCESS), Convert.ToInt32(_OQTY), (_size), (_unitinqy), Convert.ToInt32(getitemdetails[j].bomitemid), _ctgnid);
                                _actualqty = decimal.Round(_actualqty);


                            }
                            else if (getitemdetails[j].issizewise == null)
                            {
                                if (getitemdetails[j].count != null)
                                {
                                    _size = getitemdetails[j].count;
                                }

                                _OQTY = Convert.ToInt32(GETALL[i].orderqty);
                                _actualqty = Calculate_totalqty1(Convert.ToDecimal(_CONS), Convert.ToDecimal(_EXCESS), Convert.ToInt32(_OQTY), (_size), (_unitinqy), Convert.ToInt32(getitemdetails[j].bomitemid), _ctgnid);
                                _actualqty = decimal.Round(_actualqty);


                            }
                            if (_unitinqy != "KGS")
                            {
                                BAL_booking bl = new BAL_booking();
                                DataTable dt = new DataTable();
                                dt = bl.UPDATEREQUIREDQTYBYBOMITEMID("UPDATEREQUIREDQTYBYBOMITEMID", _actualqty, Convert.ToInt32(getitemdetails[j].bomitemid));
                            }
                            //var updatebomitemid = (from x in CONEXT.createbomdetails
                            //                       where x.bomitemid == Convert.ToInt32(getitemdetails[j].bomitemid)
                            //                       select x).ToList();

                            //foreach (App_Code.createbomdetail c in updatebomitemid)
                            //{
                            //    c.totalrequiredqty = _actualqty;

                            //    CONEXT.SubmitChanges();
                            //}
                        }
                    }
                }
            }
            //}


            MessageBox.Show("updated");
        }
        public Decimal Calculate_totalqty1(decimal _consuption, decimal _excess, Int32 _ORDERQTY1, string _size, string _unitpcs, Int32 _bomitemid, Int32 _ctgid)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            _ttqty = Convert.ToDecimal(_ORDERQTY1) * _consuption;
            _ttqty = _ttqty * totalexces;

            if (_size == null) { _size = "0"; }

            if (_unitpcs.Trim().ToUpper() == "PCS")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitpcs.Trim().ToUpper() == "YARD")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitpcs.Trim().ToUpper() == "GRS")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(144.00);
                _ttqty = decimal.Round(_ttqty);
            }
            else if (_unitpcs.Trim().ToUpper() == "CONES")
            {

                if (_size.Trim() == "40/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (_size.Trim() == "20/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (_size.Trim() == "20/4")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(2000.00);
                }
                else if (_size.Trim() == "TKT-120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (_size.Trim() == "TEX120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (_size.Trim() == "TEX18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (_size.Trim() == "TEX30")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (_size.Trim() == "TEX-18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }

                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitpcs.ToUpper() == "DOZEN")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(12);
                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitpcs.ToUpper() == "BOX")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(6000);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (_unitpcs.ToUpper() == "COIL")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(35);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (_unitpcs.ToUpper() == "CRTN")
            {
                decimal _totalqty = decimal.Zero;

                //_totalqty = Convert.ToInt32(txtttqty.Text);

                //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                //ttqty = _totalqty / Convert.ToDecimal(_consuption);
                //_ttqty = Convert.ToDecimal(totalexces) * _totalqty;

                //_ttqty = Convert.ToDecimal(_ORDERQTY1) * _consuption;
                //_ttqty = _ttqty * totalexces;
                if (_consuption > 0)
                {
                    _totalqty = Convert.ToDecimal(_ORDERQTY1);
                    totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                    _totalqty = _totalqty / Convert.ToDecimal(_consuption);
                    _totalqty = Convert.ToDecimal(totalexces) * _totalqty;
                    _ttqty = _totalqty;
                    _ttqty = decimal.Round(_ttqty);
                }


            }

            if (_unitpcs.ToUpper() == "MTR")
            {
                _ttqty = decimal.Round(_ttqty);
            }
            if (_unitpcs.ToUpper() == "YARD")
            {

                if (_ctgid == 1)
                {
                    _ttqty = (Convert.ToDecimal(_ttqty)) / Convert.ToDecimal(0.9144); //MTR TO YARD
                }
                _ttqty = decimal.Round(_ttqty, 2);
                _ttqty = decimal.Round(_ttqty);
            }

            return _ttqty;
        }
        protected string ExportDatatableToHtml(DataTable dt)
        {
            StringBuilder strHTMLBuilder = new StringBuilder();

            strHTMLBuilder.Append("<html >");
            strHTMLBuilder.Append("<head>");
            strHTMLBuilder.Append("</head>");
            strHTMLBuilder.Append("<body>");

            strHTMLBuilder.Append("<table border='1px' cellpadding='1' cellspacing='1' bgcolor='lightyellow' style='font-   family:Garamond; font-size:Larger'>");
            strHTMLBuilder.Append("<tr >");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<td >");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</td>");
            }
            strHTMLBuilder.Append("</tr>");
            foreach (DataRow myRow in dt.Rows)
            {
                strHTMLBuilder.Append("<tr >");
                foreach (DataColumn myColumn in dt.Columns)
                {
                    strHTMLBuilder.Append("<td >");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }
                strHTMLBuilder.Append("</tr>");
            }
            //Close tags.  
            strHTMLBuilder.Append("</table>");
            strHTMLBuilder.Append("</body>");
            strHTMLBuilder.Append("</html>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }
        private void button7_Click(object sender, EventArgs e)
        {

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "masterchart.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                string HtmlBody = ExportDatatableToHtml(dtmerge_exportexcell);
                Encoding utf16 = Encoding.GetEncoding(1254);
                byte[] output = utf16.GetBytes(HtmlBody);

                FileStream fs = new FileStream(sfd.FileName, FileMode.Create);
                BinaryWriter bw = new BinaryWriter(fs);
                bw.Write(output, 0, output.Length);
                bw.Flush();
                bw.Close();
                fs.Close();
                MessageBox.Show("Convert Export To Excell Sheet Successfully");
            }
            //MessageBox.Show("Data Exported");
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvmasterpolist.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvmasterpolist.Rows.Count - 1; i++)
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

        private void pnlsummarymaster_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            ////view report
            //string _code = string.Empty;

            //DataTable mergbrandqty = new DataTable();
            //List<string> lsmerchlist = new List<string>();

            //foreach (var item in chkmerchlist.CheckedItems)
            //{
            //    lsmerchlist.Add(item.ToString());

            //}
            //List<string> lsbrandlist = new List<string>();

            //foreach (var item in chkbrandlist.CheckedItems)
            //{
            //    lsbrandlist.Add(item.ToString());

            //}

            //List<string> lsseason = new List<string>();

            //foreach (var item in chkmasterseason.CheckedItems)
            //{
            //    lsseason.Add(item.ToString());

            //}

            //if (lsbrandlist.Count() > 0)
            //{
            //    //brandwisemonthlyreport();
            //    _code = "B";
            //    if (lsseason.Count() > 0)
            //    {
            //        _code = _code + "S";
            //    }
            //    if (lsmerchlist.Count() > 0)
            //    {
            //        _code = _code + "M";
            //    }
            //    if (checkBox10.Checked == true)
            //    {
            //        _code = _code + "F";
            //    }
            //}
            //else if (lsseason.Count() > 0)
            //{
            //    _code = "S";

            //    if (lsmerchlist.Count() > 0)
            //    {
            //        _code = _code + "M";
            //    }
            //    if (checkBox10.Checked == true)
            //    {
            //        _code = _code + "F";
            //    }
            //    if (lsbrandlist.Count() > 0)
            //    {
            //        _code = _code + "B";
            //    }
            //}

            //else if (lsmerchlist.Count() > 0)
            //{
            //    _code = "M";

            //    if (checkBox10.Checked == true)
            //    {
            //        _code = _code + "F";
            //    }
            //    if (lsbrandlist.Count() > 0)
            //    {
            //        _code = _code + "B";
            //    }

            //}

            //else if (checkBox10.Checked == true)
            //{
            //    _code = "F";
            //    if (lsbrandlist.Count() > 0)
            //    {
            //        _code = _code + "B";
            //    }

            //    if (lsseason.Count() > 0)
            //    {
            //        _code = _code + "S";
            //    }
            //    if (lsmerchlist.Count() > 0)
            //    {
            //        _code = _code + "M";
            //    }
            //}


            //Multiplemonthlyreport(_code);
            dtview = new DataTable();

            PNLMUTISUMMARY.Visible = false;


            List<string> lsbrandlist = new List<string>();

            foreach (var item in chkbrandlist.CheckedItems)
            {
                lsbrandlist.Add(item.ToString());

            }

            if (lsbrandlist.Count() == 0)
            {
                MonthwiseYearwise_QtyList();

            }
            else
            {
                for (int j = 0; j < lsbrandlist.Count(); j++)
                {
                    MonthwiseYearwise_QtyListbybrandname(lsbrandlist[j].Trim());
                }
                if (dtview.Rows.Count > 0)
                {
                    
                    PNLMUTISUMMARY.Visible = true;
                    gvmultisummary.DataSource = dtview;
                    Common.gridcolor2(gvmultisummary);
                    gvmultisummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvmultisummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                }

            }

        }

        private void MonthwiseYearwise_QtyList()
        {
            PNLMUTISUMMARY.Visible = false;
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt= bal.MonthwiseYearwise_QtyList("MonthwiseYearwise_QtyList");
            if (dt.Rows.Count > 0)
            {
                PNLMUTISUMMARY.Visible = true;
                gvmultisummary.DataSource = dt;
                Common.gridcolor2(gvmultisummary);
                gvmultisummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvmultisummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
        }

        private void MonthwiseYearwise_QtyListbybrandname(string _brandname)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.MonthwiseYearwise_QtyListbybrandname("MonthwiseYearwise_QtyListbybrandname", _brandname.Trim());
            if (dt.Rows.Count > 0)
            {
                dtview.Merge(dt);
            }

            
        }

        private void seasonwisemonthlyreport()
        {
            throw new NotImplementedException();
        }

        private void brandwisemonthlyreport()
        {
            DataTable dtsummary_master1 = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dtsummary_master1 = bal.GETBRANDNAME_PRODUCTION("summary_all_master");
            if (dtsummary_master1.Rows.Count > 0)
            {
                dt = bal.GETBRANDNAME_PRODUCTION("getmonthwisetotalqty");
                if (dt.Rows.Count > 0)
                {
                    DataColumn dc1 = new DataColumn();
                    DataColumn dcJAN = new DataColumn();
                    DataColumn dcFEB = new DataColumn();
                    DataColumn dcMAR = new DataColumn();
                    DataColumn dcAPR = new DataColumn();
                    DataColumn dcMAY = new DataColumn();
                    DataColumn dcJUN = new DataColumn();
                    DataColumn dcJULY = new DataColumn();
                    DataColumn dcAUG = new DataColumn();
                    DataColumn dcSEP = new DataColumn();
                    DataColumn dcOCT = new DataColumn();
                    DataColumn dcNOV = new DataColumn();
                    DataColumn dcDEC = new DataColumn();
                    DataColumn dtttl = new DataColumn();

                    dc1 = new DataColumn("YEAR/MONTH", typeof(string));
                    dcJAN = new DataColumn("JANUARY", typeof(string));
                    dcFEB = new DataColumn("FEBRUARY", typeof(string));
                    dcMAR = new DataColumn("MARCH", typeof(string));
                    dcAPR = new DataColumn("APRIL", typeof(string));
                    dcMAY = new DataColumn("MAY", typeof(string));
                    dcJUN = new DataColumn("JUNE", typeof(string));
                    dcJULY = new DataColumn("JULY", typeof(string));
                    dcAUG = new DataColumn("AUGUST", typeof(string));
                    dcSEP = new DataColumn("SEPTEMBER", typeof(string));
                    dcOCT = new DataColumn("OCTOBER", typeof(string));
                    dcNOV = new DataColumn("NOVEMBER", typeof(string));
                    dcDEC = new DataColumn("DECEMBER", typeof(string));
                    dt = new DataTable();
                    dtttl = new DataColumn("TOTAL", typeof(string));

                    dt.Columns.Add(dc1);
                    dt.Columns.Add(dcJAN);
                    dt.Columns.Add(dcFEB);
                    dt.Columns.Add(dcMAR);
                    dt.Columns.Add(dcAPR);
                    dt.Columns.Add(dcMAY);
                    dt.Columns.Add(dcJUN);
                    dt.Columns.Add(dcJULY);
                    dt.Columns.Add(dcAUG);
                    dt.Columns.Add(dcSEP);
                    dt.Columns.Add(dcOCT);
                    dt.Columns.Add(dcNOV);
                    dt.Columns.Add(dcDEC);

                    dt.Columns.Add(dtttl);


                    gvmultisummary.DataSource = dt;


                    List<string> ls = new List<string>();
                    ls.Add("2014");
                    ls.Add("2015");


                    DataTable dtr = new DataTable();
                    for (int y1 = 0; y1 < ls.Count(); y1++)
                    {
                        Int32 _sum = 0;
                        DataTable dtbr = new DataTable();
                        dtbr = bal.GETWKPLLISTBYMONTHANDYEAR("getbrandlistbyyearandmonth", ls[y1].ToString());

                        //if (CHKMASTERBRANDNAME.Checked == true)
                        //{
                        //    DataView dvbrnd1 = new DataView();
                        //    dvbrnd1 = dtbr.DefaultView;
                        //    dvbrnd1.RowFilter = "BRANDNAME= '" + Convert.ToString(ddlmasterbrandname.Text.Trim().ToString()) + "'";
                        //    dtr = dvbrnd1.ToTable();

                        //}

                        if (dtr.Rows.Count > 0)
                        {
                            for (int j = 0; j < dtr.Rows.Count; j++)
                            {
                                dtr = bal.getmonthwisebrandwisetotalqtybyyear("getmonthwisebrandwisetotalqtybyyear", ls[y1].ToString(), dtr.Rows[j][0].ToString());


                                if (dtr.Rows.Count > 0)
                                {
                                    PNLMUTISUMMARY.Visible = true;

                                    DataRow dr = dt.NewRow();
                                    dr[0] = (dtr.Rows[j]["BRANDNAME"].ToString().ToUpper() + " / " + ls[y1].ToString().ToUpper());
                                    //dr[1] = dtbr.Rows[j][0].ToString();

                                    for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                                    {

                                        int mx = 0;
                                        mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                                        dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                        _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                                    }
                                    dt.Rows.Add(dr);
                                    dr["TOTAL"] = _sum;



                                }
                            }
                        }
                        gvmultisummary.DataSource = dt;
                        Common.gridcolor2(gvmultisummary);
                    }

                }


            }
        }
        private void Multiplemonthlyreport(string _code)
        {
            DataTable dtsummary_master1 = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            lblqty.Text = "0";
            Int32 _sumqty = 0;

            dtsummary_master1 = bal.GETBRANDNAME_PRODUCTION("summary_all_master");
            if (dtsummary_master1.Rows.Count > 0)
            {
                dt = bal.GETBRANDNAME_PRODUCTION("getmonthwisetotalqty");
                if (dt.Rows.Count > 0)
                {
                    DataColumn dc1 = new DataColumn();
                    DataColumn dcJAN = new DataColumn();
                    DataColumn dcFEB = new DataColumn();
                    DataColumn dcMAR = new DataColumn();
                    DataColumn dcAPR = new DataColumn();
                    DataColumn dcMAY = new DataColumn();
                    DataColumn dcJUN = new DataColumn();
                    DataColumn dcJULY = new DataColumn();
                    DataColumn dcAUG = new DataColumn();
                    DataColumn dcSEP = new DataColumn();
                    DataColumn dcOCT = new DataColumn();
                    DataColumn dcNOV = new DataColumn();
                    DataColumn dcDEC = new DataColumn();
                    DataColumn dtttl = new DataColumn();

                    dc1 = new DataColumn("YEAR/MONTH", typeof(string));
                    dcJAN = new DataColumn("JAN", typeof(string));
                    dcFEB = new DataColumn("FAB", typeof(string));
                    dcMAR = new DataColumn("MARCH", typeof(string));
                    dcAPR = new DataColumn("APR", typeof(string));
                    dcMAY = new DataColumn("MAY", typeof(string));
                    dcJUN = new DataColumn("JUN", typeof(string));
                    dcJULY = new DataColumn("JULY", typeof(string));
                    dcAUG = new DataColumn("AUG", typeof(string));
                    dcSEP = new DataColumn("SEP", typeof(string));
                    dcOCT = new DataColumn("OCT", typeof(string));
                    dcNOV = new DataColumn("NOV", typeof(string));
                    dcDEC = new DataColumn("DEC", typeof(string));
                    dt = new DataTable();
                    dtttl = new DataColumn("TOTAL", typeof(string));

                    dt.Columns.Add(dc1);
                    dt.Columns.Add(dcJAN);
                    dt.Columns.Add(dcFEB);
                    dt.Columns.Add(dcMAR);
                    dt.Columns.Add(dcAPR);
                    dt.Columns.Add(dcMAY);
                    dt.Columns.Add(dcJUN);
                    dt.Columns.Add(dcJULY);
                    dt.Columns.Add(dcAUG);
                    dt.Columns.Add(dcSEP);
                    dt.Columns.Add(dcOCT);
                    dt.Columns.Add(dcNOV);
                    dt.Columns.Add(dcDEC);

                    dt.Columns.Add(dtttl);


                    gvmultisummary.DataSource = dt;

                    List<string> lsstatus1 = new List<string>();

                    foreach (var item in chkbrandlist.CheckedItems)
                    {
                        lsstatus1.Add(item.ToString());

                    }

                    if (_code == "B")
                    {
                        List<string> ls = new List<string>();
                        ls.Clear();
                        DataTable getyear = new DataTable();
                        getyear = null;
                        getyear = bal.getyearlist("getyearlist");
                        //getyearlist
                        for (int y11 = 0; y11 < getyear.Rows.Count; y11++)
                        {
                            ls.Add(getyear.Rows[y11]["year"].ToString());
                        }
                        DataTable dtr = new DataTable();
                        for (int y1 = 0; y1 < ls.Count(); y1++)
                        {
                            Int32 _sum = 0;
                            DataTable dtbr = new DataTable();
                            dtbr = bal.GETWKPLLISTBYMONTHANDYEAR("getbrandlistbyyearandmonth", ls[y1].ToString());

                            DataTable mergbrandqty = new DataTable();


                            //if (CHKMASTERBRANDNAME.Checked == true)
                            if (lsstatus1.Count() > 0)
                            {
                                //DataView dvbrnd1 = new DataView();
                                //dvbrnd1 = dtbr.DefaultView;
                                //dvbrnd1.RowFilter = "BRANDNAME= '" + Convert.ToString(ddlmasterbrandname.Text.Trim().ToString()) + "'";
                                //dtr = dvbrnd1.ToTable();

                                //if (dtr.Rows.Count > 0)
                                {
                                    for (int j = 0; j < lsstatus1.Count(); j++)
                                    {
                                        _sum = 0;
                                        dtr = bal.getmonthwisebrandwisetotalqtybyyear("getmonthwisebrandwisetotalqtybyyear", ls[y1].ToString(), lsstatus1[j].ToString());

                                        if (dtr.Rows.Count > 0)
                                        {
                                            PNLMUTISUMMARY.Visible = true;

                                            DataRow dr = dt.NewRow();
                                            dr[0] = (lsstatus1[j].ToString().ToUpper() + " / " + ls[y1].ToString().ToUpper());
                                            //dr[1] = dtbr.Rows[j][0].ToString();

                                            for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                                            {

                                                int mx = 0;
                                                mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                                                dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                                _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                                            }
                                            dt.Rows.Add(dr);
                                            dr["TOTAL"] = _sum;

                                            _sumqty = _sumqty + _sum;



                                        }
                                    }
                                }
                            }
                        }
                    }
                    else if (_code == "S")
                    {
                        List<string> ls = new List<string>();
                        List<string> lsseason = new List<string>();

                        foreach (var item in chkmasterseason.CheckedItems)
                        {
                            lsseason.Add(item.ToString());

                        }

                        DataTable getyear = new DataTable();
                        getyear = null;
                        getyear = bal.getyearlist("getyearlist");
                        //getyearlist
                        for (int y11 = 0; y11 < getyear.Rows.Count; y11++)
                        {
                            ls.Add(getyear.Rows[y11]["year"].ToString());
                        }

                        //DataTable dtr = new DataTable();
                        //for (int y1 = 0; y1 < ls.Count(); y1++)
                        //{
                        //    Int32 _sum = 0;
                        //    DataTable dtbr = new DataTable();
                        //    dtbr = bal.GETWKPLLISTBYMONTHANDYEAR("getseasonlistbyyearandmonth", ls[y1].ToString());
                        //    if (CHKMASTERSEASON.Checked == true)
                        //    {
                        //        DataView dvbrnd1 = new DataView();
                        //        dvbrnd1 = dtbr.DefaultView;
                        //        dvbrnd1.RowFilter = "season= '" + Convert.ToString(ddlmastersearson.Text.Trim().ToString()) + "'";
                        //        dtr = dvbrnd1.ToTable();

                        //        if (dtr.Rows.Count > 0)
                        //        {
                        //            for (int j = 0; j < dtr.Rows.Count; j++)
                        //            {
                        //                dtr = bal.getmonthwisebrandwisetotalqtybyyear("getmonthwiseseasonwisetotalqtybyyear", ls[y1].ToString(), dtr.Rows[j][0].ToString());

                        //                if (dtr.Rows.Count > 0)
                        //                {
                        //                    PNLMUTISUMMARY.Visible = true;

                        //                    DataRow dr = dt.NewRow();
                        //                    dr[0] = (dtr.Rows[j]["season"].ToString().ToUpper() + " / " + ls[y1].ToString().ToUpper());
                        //                    //dr[1] = dtbr.Rows[j][0].ToString();

                        //                    for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                        //                    {

                        //                        int mx = 0;
                        //                        mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                        //                        dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                        //                        _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                        //                    }
                        //                    dt.Rows.Add(dr);
                        //                    dr["TOTAL"] = _sum;

                        //                    _sumqty = _sumqty + _sum;

                        //                    lblqty.Text = _sumqty.ToString();
                        //                }
                        //            }
                        //        }
                        //    }
                        //}
                        DataTable dtr = new DataTable();
                        for (int y1 = 0; y1 < getyear.Rows.Count; y1++)
                        {
                            Int32 _sum = 0;
                            DataTable dtbr = new DataTable();
                            dtbr = bal.GETWKPLLISTBYMONTHANDYEAR("getbrandlistbyyearandmonth", ls[y1].ToString());

                            DataTable mergbrandqty = new DataTable();


                            //if (CHKMASTERBRANDNAME.Checked == true)
                            if (ls.Count() > 0)
                            {
                                //DataView dvbrnd1 = new DataView();
                                //dvbrnd1 = dtbr.DefaultView;
                                //dvbrnd1.RowFilter = "BRANDNAME= '" + Convert.ToString(ddlmasterbrandname.Text.Trim().ToString()) + "'";
                                //dtr = dvbrnd1.ToTable();

                                //if (dtr.Rows.Count > 0)
                                {
                                    for (int j = 0; j < lsseason.Count(); j++)
                                    {
                                        _sum = 0;
                                        dtr = bal.getmonthwisebrandwisetotalqtybyyear("getmonthwiseseasonwisetotalqtybyyear", ls[y1].ToString(), lsseason[j].ToString());

                                        if (dtr.Rows.Count > 0)
                                        {
                                            PNLMUTISUMMARY.Visible = true;

                                            DataRow dr = dt.NewRow();
                                            dr[0] = (lsseason[j].ToString().ToUpper() + " / " + ls[y1].ToString().ToUpper());
                                            //dr[1] = dtbr.Rows[j][0].ToString();

                                            for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                                            {

                                                int mx = 0;
                                                mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                                                dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                                _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                                            }
                                            dt.Rows.Add(dr);
                                            dr["TOTAL"] = _sum;

                                            _sumqty = _sumqty + _sum;



                                        }
                                    }
                                }
                            }
                        }
                    }
                    else if (_code == "M")
                    {
                        List<string> ls = new List<string>();

                        List<string> lsmerchlist = new List<string>();

                        foreach (var item in chkmerchlist.CheckedItems)
                        {
                            lsmerchlist.Add(item.ToString());

                        }
                        DataTable getyear = new DataTable();
                        getyear = null;
                        getyear = bal.getyearlist("getyearlist");
                        //getyearlist
                        for (int y11 = 0; y11 < getyear.Rows.Count; y11++)
                        {
                            ls.Add(getyear.Rows[y11]["year"].ToString());
                        }

                        DataTable dtr = new DataTable();
                        for (int y1 = 0; y1 < ls.Count(); y1++)
                        {

                            if (lsmerchlist.Count() > 0)
                            {
                                Int32 _sum = 0;
                                DataTable dtbr = new DataTable();
                                dtbr = bal.GETWKPLLISTBYMONTHANDYEAR("getmerchlistbyyearandmonth", ls[y1].ToString());


                                if (dtbr.Rows.Count > 0)
                                {
                                    for (int j = 0; j < lsmerchlist.Count(); j++)
                                    {
                                        dtr = bal.getmonthwisebrandwisetotalqtybyyear_chklist("getmonthwisemerchtonwisetotalqtybyyear", ls[y1].ToString(), lsmerchlist[j].ToString());

                                        if (dtr.Rows.Count > 0)
                                        {
                                            PNLMUTISUMMARY.Visible = true;

                                            DataRow dr = dt.NewRow();
                                            dr[0] = (lsmerchlist[j].ToString() + " / " + ls[y1].ToString().ToUpper());
                                            //dr[1] = dtbr.Rows[j][0].ToString();

                                            for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                                            {

                                                int mx = 0;
                                                mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                                                dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                                _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                                            }
                                            dt.Rows.Add(dr);
                                            dr["TOTAL"] = _sum;

                                            _sumqty = _sumqty + _sum;

                                            lblqty.Text = _sumqty.ToString();
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else if (_code == "F")
                    {
                        List<string> ls = new List<string>();
                        DataTable getyear = new DataTable();
                        getyear = null;
                        getyear = bal.getyearlist("getyearlist");
                        //getyearlist
                        for (int y11 = 0; y11 < getyear.Rows.Count; y11++)
                        {
                            ls.Add(getyear.Rows[y11]["year"].ToString());
                        }
                        DataTable dtr = new DataTable();
                        for (int y1 = 0; y1 < ls.Count(); y1++)
                        {
                            Int32 _sum = 0;
                            DataTable dtbr = new DataTable();
                            dtbr = bal.GETWKPLLISTBYMONTHANDYEAR("getfcynamelistbyyearandmonth", ls[y1].ToString());
                            if (checkBox10.Checked == true)
                            {
                                DataView dvbrnd1 = new DataView();
                                dvbrnd1 = dtbr.DefaultView;
                                dvbrnd1.RowFilter = "factoryname= '" + Convert.ToString(cmbfcyname.Text.Trim().ToString()) + "'";
                                dtr = dvbrnd1.ToTable();

                                if (dtr.Rows.Count > 0)
                                {
                                    for (int j = 0; j < dtr.Rows.Count; j++)
                                    {
                                        dtr = bal.getmonthwisebrandwisetotalqtybyyear_CHECKLIST("getmonthwisefcynametonwisetotalqtybyyear", ls[y1].ToString(), dtr.Rows[j][0].ToString());

                                        if (dtr.Rows.Count > 0)
                                        {
                                            PNLMUTISUMMARY.Visible = true;

                                            DataRow dr = dt.NewRow();
                                            dr[0] = (dtr.Rows[j]["factoryname"].ToString().ToUpper() + " / " + ls[y1].ToString().ToUpper());
                                            //dr[1] = dtbr.Rows[j][0].ToString();

                                            for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                                            {

                                                int mx = 0;
                                                mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                                                dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                                _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                                            }
                                            dt.Rows.Add(dr);
                                            dr["TOTAL"] = _sum;

                                            _sumqty = _sumqty + _sum;

                                            lblqty.Text = _sumqty.ToString();
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else if (_code == "BS")
                    {
                        List<string> ls = new List<string>();

                        DataTable getyear = new DataTable();
                        getyear = null;
                        getyear = bal.getyearlist("getyearlist");
                        //getyearlist
                        for (int y11 = 0; y11 < getyear.Rows.Count; y11++)
                        {
                            ls.Add(getyear.Rows[y11]["year"].ToString());
                        }

                        List<string> lsbrandlist = new List<string>();

                        foreach (var item in chkbrandlist.CheckedItems)
                        {
                            lsbrandlist.Add(item.ToString());

                        }
                        List<string> lsseason = new List<string>();

                        foreach (var item in chkmasterseason.CheckedItems)
                        {
                            lsseason.Add(item.ToString());

                        }

                        DataTable dtr = new DataTable();
                        DataTable dtr1 = new DataTable();


                        for (int y1 = 0; y1 < ls.Count(); y1++)
                        {
                            Int32 _sum = 0;
                            DataTable dtbr = new DataTable();

                            for (int j1 = 0; j1 < lsbrandlist.Count(); j1++)
                            {
                                for (int j11 = 0; j11 < lsseason.Count(); j11++)
                                {
                                    //dtbr = bal.getmonthwisebrandwisetotalqtybyyear11("getbrandlistbyyearandmonth", ls[y1].ToString(), lsbrandlist[j1].ToString());
                                    //if (dtbr.Rows.Count > 0)
                                    {
                                        dtr = bal.getbrandandseasonlistbyyearandmonth1("getbrandandseasonlistbyyearandmonth", ls[y1].ToString(), lsbrandlist[j1].ToString(), lsseason[j11].ToString());

                                        //= bal.getbrandandseasonlistbyyearandmonth("getmonthwisebrandandseasonpertonwisetotalqtybyyear", ls[y1].ToString(), ddlmasterbrandname.Text.Trim(), ddlmastersearson.Text.Trim());
                                        for (int j = 0; j < dtbr.Rows.Count; j++)
                                        {

                                            if (dtr.Rows.Count > 0)
                                            {
                                                PNLMUTISUMMARY.Visible = true;

                                                DataRow dr = dt.NewRow();
                                                dr[0] = ((dtr.Rows[j]["BRANDNAME"].ToString().ToUpper() + " / " + (dtr.Rows[j]["season"].ToString().ToUpper())) + " / " + ls[y1].ToString().ToUpper());
                                                //dr[1] = dtbr.Rows[j][0].ToString();

                                                for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                                                {

                                                    int mx = 0;
                                                    mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                                                    dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                                    _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                                                }
                                                dt.Rows.Add(dr);
                                                dr["TOTAL"] = _sum;

                                                _sumqty = _sumqty + _sum;

                                                lblqty.Text = _sumqty.ToString();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    else if (_code == "BSM" || _code == "SBM" || _code == "MSB" || _code == "SMB")
                    {
                        List<string> ls = new List<string>();
                        DataTable getyear = new DataTable();
                        getyear = null;
                        getyear = bal.getyearlist("getyearlist");
                        //getyearlist
                        for (int y11 = 0; y11 < getyear.Rows.Count; y11++)
                        {
                            ls.Add(getyear.Rows[y11]["year"].ToString());
                        }

                        List<string> lsbrandlist = new List<string>();

                        foreach (var item in chkbrandlist.CheckedItems)
                        {
                            lsbrandlist.Add(item.ToString());

                        }
                        List<string> lsseason = new List<string>();

                        foreach (var item in chkmasterseason.CheckedItems)
                        {
                            lsseason.Add(item.ToString());

                        }
                        List<string> lsmerch = new List<string>();

                        foreach (var item in chkmerchlist.CheckedItems)
                        {
                            lsmerch.Add(item.ToString());

                        }


                        DataTable dtr = new DataTable();
                        DataTable dtr1 = new DataTable();
                        for (int y1 = 0; y1 < ls.Count(); y1++)
                        {
                            Int32 _sum = 0;
                            DataTable dtbr = new DataTable();
                            for (int j1 = 0; j1 < lsbrandlist.Count(); j1++)
                            {
                                for (int j11 = 0; j11 < lsseason.Count(); j11++)
                                {

                                    for (int j111 = 0; j111 < lsmerch.Count(); j111++)
                                    {

                                        dtbr = bal.getbrandandseasonlistbyyearandmonth_BSM("getbrandandseasonlistbyyearandmonth_BSM", ls[y1].ToString(), lsseason[j11].ToString(), lsbrandlist[j1].ToString(), lsmerch[j111].ToString());

                                        if (dtbr.Rows.Count > 0)
                                        {
                                            dtr = dtbr;

                                            PNLMUTISUMMARY.Visible = true;

                                            DataRow dr = dt.NewRow();
                                            //dr[0] = ((dtr.Rows[0]["BRANDNAME"].ToString().ToUpper() + " / " + (dtr.Rows[0]["season"].ToString().ToUpper())) + " / " + ls[y1].ToString().ToUpper());
                                            dr[0] = ((dtr.Rows[0]["BRANDNAME"].ToString().ToUpper() + " / " + (dtr.Rows[0]["season"].ToString().ToUpper())) + " / " + (dtr.Rows[0]["USERNAME"].ToString().ToUpper())) + " / " + ls[y1].ToString().ToUpper();
                                            //dr[1] = dtbr.Rows[j][0].ToString();

                                            for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                                            {

                                                int mx = 0;
                                                mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                                                dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                                _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                                            }
                                            dt.Rows.Add(dr);
                                            dr["TOTAL"] = _sum;

                                            _sumqty = _sumqty + _sum;

                                            lblqty.Text = _sumqty.ToString();
                                            //  }
                                            //}
                                        }
                                    }
                                }
                            }
                        }
                    }

                    else if (_code == "BSMF")
                    {
                        List<string> ls = new List<string>();

                        DataTable getyear = new DataTable();
                        getyear = null;
                        getyear = bal.getyearlist("getyearlist");
                        //getyearlist
                        for (int y11 = 0; y11 < getyear.Rows.Count; y11++)
                        {
                            ls.Add(getyear.Rows[y11]["year"].ToString());
                        }

                        List<string> lsbrandlist = new List<string>();

                        foreach (var item in chkbrandlist.CheckedItems)
                        {
                            lsbrandlist.Add(item.ToString());

                        }
                        List<string> lsseason = new List<string>();

                        foreach (var item in chkmasterseason.CheckedItems)
                        {
                            lsseason.Add(item.ToString());

                        }
                        List<string> lsmerch = new List<string>();

                        foreach (var item in chkmerchlist.CheckedItems)
                        {
                            lsmerch.Add(item.ToString());

                        }

                        DataTable dtr = new DataTable();
                        DataTable dtr1 = new DataTable();
                        for (int y1 = 0; y1 < ls.Count(); y1++)
                        {
                            Int32 _sum = 0;
                            DataTable dtbr = new DataTable();
                            for (int j1 = 0; j1 < lsbrandlist.Count(); j1++)
                            {
                                for (int j11 = 0; j11 < lsseason.Count(); j11++)
                                {

                                    for (int j111 = 0; j111 < lsmerch.Count(); j111++)
                                    {

                                        dtbr = bal.getbrandandseasonlistbyyearandmonth_BSMF("getbrandandseasonlistbyyearandmonth_BSM", ls[y1].ToString(), lsseason[j11].ToString(), lsbrandlist[j1].ToString(), lsmerch[j111].ToString(), cmbfcyname.Text.Trim());

                                        if (dtbr.Rows.Count > 0)
                                        {
                                            dtr = dtbr;
                                            PNLMUTISUMMARY.Visible = true;

                                            DataRow dr = dt.NewRow();
                                            dr[0] = ((dtr.Rows[0]["BRANDNAME"].ToString().ToUpper() + " / " + (dtr.Rows[0]["season"].ToString().ToUpper())) + " / " + (dtr.Rows[0]["USERNAME"].ToString().ToUpper())) + " / " + (dtr.Rows[0]["factoryname"].ToString().ToUpper()) + " / " + ls[y1].ToString().ToUpper();

                                            for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                                            {

                                                int mx = 0;
                                                mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                                                dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                                _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                                            }
                                            dt.Rows.Add(dr);
                                            dr["TOTAL"] = _sum;

                                            _sumqty = _sumqty + _sum;

                                            lblqty.Text = _sumqty.ToString();

                                            //  }
                                            //}
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else if (_code == "SMF" || _code == "MSF" || _code == "MFS" || _code == "SFM")
                    {
                        List<string> ls = new List<string>();

                        List<string> lsseason = new List<string>();

                        foreach (var item in chkmasterseason.CheckedItems)
                        {
                            lsseason.Add(item.ToString());

                        }
                        List<string> lsmerch = new List<string>();

                        foreach (var item in chkmerchlist.CheckedItems)
                        {
                            lsmerch.Add(item.ToString());

                        }

                        DataTable getyear = new DataTable();
                        getyear = null;
                        getyear = bal.getyearlist("getyearlist");
                        //getyearlist
                        for (int y11 = 0; y11 < getyear.Rows.Count; y11++)
                        {
                            ls.Add(getyear.Rows[y11]["year"].ToString());
                        }

                        DataTable dtr = new DataTable();
                        DataTable dtr1 = new DataTable();
                        for (int y1 = 0; y1 < ls.Count(); y1++)
                        {
                            Int32 _sum = 0;
                            DataTable dtbr = new DataTable();

                            for (int j11 = 0; j11 < lsseason.Count(); j11++)
                            {

                                for (int j111 = 0; j111 < lsmerch.Count(); j111++)
                                {
                                    dtbr = bal.getbrandandseasonlistbyyearandmonth_SMF("getbrandandseasonlistbyyearandmonth_SMF", ls[y1].ToString(), lsseason[j11].ToString(), lsmerch[j111].ToString(), cmbfcyname.Text.Trim());

                                    if (dtbr.Rows.Count > 0)
                                    {
                                        dtr = dtbr;
                                        PNLMUTISUMMARY.Visible = true;

                                        DataRow dr = dt.NewRow();
                                        dr[0] = ((dtr.Rows[0]["factoryname"].ToString().ToUpper() + " / " + (dtr.Rows[0]["season"].ToString().ToUpper())) + " / " + (dtr.Rows[0]["USERNAME"].ToString().ToUpper())) + " / " + (dtr.Rows[0]["factoryname"].ToString().ToUpper()) + " / " + ls[y1].ToString().ToUpper();

                                        for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                                        {

                                            int mx = 0;
                                            mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                                            dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                            _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                                        }
                                        dt.Rows.Add(dr);
                                        dr["TOTAL"] = _sum;

                                        _sumqty = _sumqty + _sum;

                                        lblqty.Text = _sumqty.ToString();
                                    }
                                }
                            }
                        }
                    }
                    else if (_code == "MF" || _code == "FM")
                    {
                        List<string> ls = new List<string>();

                        List<string> lsmerch = new List<string>();

                        foreach (var item in chkmerchlist.CheckedItems)
                        {
                            lsmerch.Add(item.ToString());

                        }
                        DataTable getyear = new DataTable();
                        getyear = null;
                        getyear = bal.getyearlist("getyearlist");
                        //getyearlist
                        for (int y11 = 0; y11 < getyear.Rows.Count; y11++)
                        {
                            ls.Add(getyear.Rows[y11]["year"].ToString());
                        }

                        DataTable dtr = new DataTable();
                        DataTable dtr1 = new DataTable();
                        for (int y1 = 0; y1 < ls.Count(); y1++)
                        {
                            for (int j111 = 0; j111 < lsmerch.Count(); j111++)
                            {
                                DataTable dtbr = new DataTable();
                                dtbr = bal.getbrandandseasonlistbyyearandmonth_MF("getbrandandseasonlistbyyearandmonth_MF", ls[y1].ToString(), cmbfcyname.Text.Trim(), lsmerch[j111].ToString());

                                if (dtbr.Rows.Count > 0)
                                {
                                    dtr = dtbr;
                                    PNLMUTISUMMARY.Visible = true;

                                    DataRow dr = dt.NewRow();
                                    dr[0] = ((dtr.Rows[0]["factoryname"].ToString().ToUpper() + " / " + (dtr.Rows[0]["USERNAME"].ToString().ToUpper())) + " / " + ls[y1].ToString().ToUpper());
                                    Int32 _sum = 0;

                                    for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                                    {

                                        int mx = 0;
                                        mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                                        dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                        _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                                    }
                                    dt.Rows.Add(dr);
                                    dr["TOTAL"] = _sum;

                                    _sumqty = _sumqty + _sum;

                                    lblqty.Text = _sumqty.ToString();
                                }
                            }
                        }
                    }
                    else if (_code == "SM" || _code == "MS")
                    {
                        List<string> ls = new List<string>();

                        List<string> lsseason = new List<string>();

                        foreach (var item in chkmasterseason.CheckedItems)
                        {
                            lsseason.Add(item.ToString());

                        }
                        List<string> lsmerch = new List<string>();

                        foreach (var item in chkmerchlist.CheckedItems)
                        {
                            lsmerch.Add(item.ToString());

                        }
                        DataTable getyear = new DataTable();
                        getyear = null;
                        getyear = bal.getyearlist("getyearlist");
                        //getyearlist
                        for (int y11 = 0; y11 < getyear.Rows.Count; y11++)
                        {
                            ls.Add(getyear.Rows[y11]["year"].ToString());
                        }

                        DataTable dtr = new DataTable();
                        DataTable dtr1 = new DataTable();
                        for (int y1 = 0; y1 < ls.Count(); y1++)
                        {
                            Int32 _sum = 0;
                            DataTable dtbr = new DataTable();
                            for (int j11 = 0; j11 < lsseason.Count(); j11++)
                            {

                                for (int j111 = 0; j111 < lsmerch.Count(); j111++)
                                {

                                    dtbr = bal.getbrandandseasonlistbyyearandmonth_SM("getbrandandseasonlistbyyearandmonth_SM", ls[y1].ToString(), lsseason[j11].ToString(), lsmerch[j111].ToString());

                                    if (dtbr.Rows.Count > 0)
                                    {
                                        dtr = dtbr;
                                        PNLMUTISUMMARY.Visible = true;

                                        DataRow dr = dt.NewRow();
                                        dr[0] = ((dtr.Rows[0]["season"].ToString().ToUpper())) + " / " + (dtr.Rows[0]["USERNAME"].ToString().ToUpper()) + " / " + ls[y1].ToString().ToUpper();

                                        for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                                        {

                                            int mx = 0;
                                            mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                                            dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                            _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                                        }
                                        dt.Rows.Add(dr);
                                        dr["TOTAL"] = _sum;

                                        _sumqty = _sumqty + _sum;

                                        lblqty.Text = _sumqty.ToString();
                                    }
                                }
                            }
                        }
                    }
                    else if (_code == "FMB" || _code == "MBF" || _code == "BMF" || _code == "MFB" || _code == "BFM")
                    {
                        List<string> ls = new List<string>();

                        List<string> lsbrandlist = new List<string>();

                        foreach (var item in chkbrandlist.CheckedItems)
                        {
                            lsbrandlist.Add(item.ToString());

                        }

                        List<string> lsmerch = new List<string>();

                        foreach (var item in chkmerchlist.CheckedItems)
                        {
                            lsmerch.Add(item.ToString());

                        }

                        DataTable getyear = new DataTable();
                        getyear = null;
                        getyear = bal.getyearlist("getyearlist");
                        //getyearlist
                        for (int y11 = 0; y11 < getyear.Rows.Count; y11++)
                        {
                            ls.Add(getyear.Rows[y11]["year"].ToString());
                        }

                        DataTable dtr = new DataTable();
                        DataTable dtr1 = new DataTable();
                        for (int y1 = 0; y1 < ls.Count(); y1++)
                        {
                            Int32 _sum = 0;
                            DataTable dtbr = new DataTable();
                            for (int j1 = 0; j1 < lsbrandlist.Count(); j1++)
                            {
                                for (int j111 = 0; j111 < lsmerch.Count(); j111++)
                                {

                                    dtbr = bal.getbrandandseasonlistbyyearandmonth_BMF("getbrandandseasonlistbyyearandmonth_BMF", ls[y1].ToString(), lsbrandlist[j1].ToString(), lsmerch[j111].ToString(), cmbfcyname.Text.Trim());

                                    if (dtbr.Rows.Count > 0)
                                    {
                                        dtr = dtbr;
                                        PNLMUTISUMMARY.Visible = true;

                                        DataRow dr = dt.NewRow();
                                        dr[0] = ((dtr.Rows[0]["brandname"].ToString().ToUpper())) + " / " + (dtr.Rows[0]["USERNAME"].ToString().ToUpper()) + " / " + (dtr.Rows[0]["factoryname"].ToString().ToUpper()) + " / " + ls[y1].ToString().ToUpper();

                                        for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                                        {

                                            int mx = 0;
                                            mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                                            dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                            _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                                        }
                                        dt.Rows.Add(dr);
                                        dr["TOTAL"] = _sum;

                                        _sumqty = _sumqty + _sum;

                                        lblqty.Text = _sumqty.ToString();
                                    }
                                }
                            }
                        }

                    }

                    else if (_code == "FB" || _code == "BF")
                    {
                        List<string> ls = new List<string>();

                        List<string> lsbrandname = new List<string>();

                        foreach (var item in chkbrandlist.CheckedItems)
                        {
                            lsbrandname.Add(item.ToString());

                        }

                        DataTable getyear = new DataTable();
                        getyear = null;
                        getyear = bal.getyearlist("getyearlist");
                        //getyearlist
                        for (int y11 = 0; y11 < getyear.Rows.Count; y11++)
                        {
                            ls.Add(getyear.Rows[y11]["year"].ToString());
                        }
                        DataTable dtr = new DataTable();
                        DataTable dtr1 = new DataTable();
                        for (int y1 = 0; y1 < ls.Count(); y1++)
                        {
                            Int32 _sum = 0;
                            DataTable dtbr = new DataTable();
                            for (int j1 = 0; j1 < lsbrandname.Count(); j1++)
                            {

                                dtbr = bal.getbrandandseasonlistbyyearandmonth_FB("getbrandandseasonlistbyyearandmonth_FB", ls[y1].ToString(), lsbrandname[j1].ToString(), cmbfcyname.Text.Trim());

                                if (dtbr.Rows.Count > 0)
                                {
                                    dtr = dtbr;
                                    PNLMUTISUMMARY.Visible = true;

                                    DataRow dr = dt.NewRow();
                                    dr[0] = ((dtr.Rows[0]["brandname"].ToString().ToUpper())) + " / " + (dtr.Rows[0]["factoryname"].ToString().ToUpper()) + " / " + ls[y1].ToString().ToUpper();

                                    for (int m1 = 1; m1 <= dtr.Rows.Count; m1++)
                                    {

                                        int mx = 0;
                                        mx = gvmultisummary.Columns[dtr.Rows[m1 - 1]["month"].ToString()].Index;

                                        dr[mx] = dtr.Rows[m1 - 1]["TOTAL QTY"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                        _sum = _sum + Convert.ToInt32(dtr.Rows[m1 - 1]["TOTAL QTY"].ToString());

                                    }
                                    dt.Rows.Add(dr);
                                    dr["TOTAL"] = _sum;

                                    _sumqty = _sumqty + _sum;

                                    lblqty.Text = _sumqty.ToString();
                                }
                            }
                        }
                    }
                    //gvmultisummary.DataSource = dt;
                    //Common.gridcolor2(gvmultisummary);
                }
                lblqty.Text = _sumqty.ToString();
                gvmultisummary.DataSource = dt;
                gvmultisummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                Common.gridcolor2(gvmultisummary);

            }
        }
        private void button9_Click(object sender, EventArgs e)
        {
            PNLMUTISUMMARY.Visible = false;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            ////UPDATE BOM ORDER SHEET
            foreach (DataGridViewRow dr in gvmasterpolist.SelectedRows)
            {
                //Int32 _bkno = Convert.ToInt32(dr.Cells["bookno"].Value.ToString());
                App_Code.erpdbDataContext CONEXT = new garment_erp2.App_Code.erpdbDataContext();
                Int32 _sumqty = 0;
                var GETALL_sum = (from x in CONEXT.styleorderitemdetails
                                  where x.styleorderid == Convert.ToInt32(dr.Cells["book no"].Value.ToString())
                                  select new
                                  {
                                      x.orderqty
                                  }).ToList();

                for (int plush = 0; plush < GETALL_sum.Count(); plush++)
                {
                    _sumqty = _sumqty + Convert.ToInt32(GETALL_sum[plush].orderqty.ToString());
                }
                //for (int jm = 1000; jm < 1415; jm++)
                //{

                var GETALL = (from x in CONEXT.styleorderitemdetails
                              where x.styleorderid == Convert.ToInt32(dr.Cells["book no"].Value.ToString())
                              select x).ToList();
                if (GETALL.Count() > 0)
                {
                    for (int i = 0; i < GETALL.Count(); i++)
                    {
                        var getitemdetails = (from x in CONEXT.createbomdetails
                                              where x.styleorderitemid == Convert.ToInt32(GETALL[i].styleorderitemid.ToString())
                                              select x).ToList();

                        if (getitemdetails.Count() > 0)
                        {
                            for (int j = 0; j < getitemdetails.Count(); j++)
                            {
                                decimal _EXCESS = decimal.Zero;
                                decimal _CONS = decimal.Zero;
                                string _unitinqy = string.Empty;
                                string _size = string.Empty;
                                Int32 _ctgnid = 0;

                                var getctgname = (from x in CONEXT.trimssubcategorydetails
                                                  where x.trimssubcategoryid == Convert.ToInt32(getitemdetails[j].trimssubcategoryid.ToString())
                                                  select x).ToList();
                                _ctgnid = Convert.ToInt32(getctgname[0].trimscategoryid);

                                Int32 _OQTY = 0;
                                if (getitemdetails[j].excess != "")
                                {
                                    _EXCESS = Convert.ToDecimal(getitemdetails[j].excess);
                                }
                                if (getitemdetails[j].consuption != "")
                                {
                                    _CONS = Convert.ToDecimal(getitemdetails[j].consuption);
                                }
                                if (getitemdetails[j].unitinqty == null)
                                {
                                    _unitinqy = "0";
                                }
                                else
                                {
                                    _unitinqy = getitemdetails[j].unitinqty;
                                }
                                decimal _actualqty = decimal.Zero;

                                if (getitemdetails[j].issizewise == "YES")
                                {
                                    if (getitemdetails[j].size != null)
                                    {
                                        _size = getitemdetails[j].size.Trim();
                                    }
                                    BAL_booking BAL = new BAL_booking();
                                    DataTable DTS = new DataTable();
                                    DTS = BAL.getwaisthitwiseanddeleverywise_waist_mixcrtn("UPDATESIZEBREAKDOWNSHEET", Convert.ToInt32(GETALL[i].styleorderitemid), _size);
                                    if (DTS.Rows.Count > 0)
                                    {
                                        _OQTY = Convert.ToInt32(DTS.Rows[0][0].ToString());
                                        _actualqty = Calculate_totalqty1(Convert.ToDecimal(_CONS), Convert.ToDecimal(_EXCESS), Convert.ToInt32(_OQTY), (_size), (_unitinqy), Convert.ToInt32(getitemdetails[j].bomitemid), _ctgnid);
                                        _actualqty = decimal.Round(_actualqty);
                                        BAL_booking bl1 = new BAL_booking();
                                        DataTable dtS = new DataTable();
                                        dtS = bl1.sizewiseupdatesizenewqty("sizewiseupdatesizenewqty", Convert.ToInt32(_OQTY), Convert.ToInt32(getitemdetails[j].bomitemid));

                                    }
                                }
                                else
                                {
                                    if ((getitemdetails[j].isallcolor) == null)
                                    {
                                        if (getitemdetails[j].count != null)
                                        {
                                            _size = getitemdetails[j].count;
                                        }

                                        _OQTY = Convert.ToInt32(GETALL[i].orderqty);
                                        _actualqty = Calculate_totalqty1(Convert.ToDecimal(_CONS), Convert.ToDecimal(_EXCESS), Convert.ToInt32(_OQTY), (_size), (_unitinqy), Convert.ToInt32(getitemdetails[j].bomitemid), _ctgnid);
                                        _actualqty = decimal.Round(_actualqty);


                                    }
                                    else if (getitemdetails[j].isallcolor.Trim().ToUpper() == "YES")
                                    {
                                        if (getitemdetails[j].count != null)
                                        {
                                            _size = getitemdetails[j].count;
                                        }

                                        _OQTY = Convert.ToInt32(_sumqty);
                                        _actualqty = Calculate_totalqty1(Convert.ToDecimal(_CONS), Convert.ToDecimal(_EXCESS), Convert.ToInt32(_OQTY), (_size), (_unitinqy), Convert.ToInt32(getitemdetails[j].bomitemid), _ctgnid);
                                        _actualqty = decimal.Round(_actualqty);

                                    }

                                    if (getitemdetails[j].issizewise == "NO")
                                    {
                                        if (getitemdetails[j].count != null)
                                        {
                                            _size = getitemdetails[j].count;
                                        }

                                        _OQTY = Convert.ToInt32(GETALL[i].orderqty);
                                        _actualqty = Calculate_totalqty1(Convert.ToDecimal(_CONS), Convert.ToDecimal(_EXCESS), Convert.ToInt32(_OQTY), (_size), (_unitinqy), Convert.ToInt32(getitemdetails[j].bomitemid), _ctgnid);
                                        _actualqty = decimal.Round(_actualqty);


                                    }

                                    if (getitemdetails[j].issizewise == null)
                                    {
                                        if (getitemdetails[j].count != null)
                                        {
                                            _size = getitemdetails[j].count;
                                        }

                                        _OQTY = Convert.ToInt32(GETALL[i].orderqty);
                                        _actualqty = Calculate_totalqty1(Convert.ToDecimal(_CONS), Convert.ToDecimal(_EXCESS), Convert.ToInt32(_OQTY), (_size), (_unitinqy), Convert.ToInt32(getitemdetails[j].bomitemid), _ctgnid);
                                        _actualqty = decimal.Round(_actualqty);

                                    }
                                }
                                if (_unitinqy != "KGS")
                                {
                                    BAL_booking bl = new BAL_booking();
                                    DataTable dt = new DataTable();
                                    dt = bl.UPDATEREQUIREDQTYBYBOMITEMID("UPDATEREQUIREDQTYBYBOMITEMID", _actualqty, Convert.ToInt32(getitemdetails[j].bomitemid));

                                }
                                //var updatebomitemid = (from x in CONEXT.createbomdetails
                                //                       where x.bomitemid == Convert.ToInt32(getitemdetails[j].bomitemid)
                                //                       select x).ToList();

                                //foreach (App_Code.createbomdetail c in updatebomitemid)
                                //{
                                //    c.totalrequiredqty = _actualqty;

                                //    CONEXT.SubmitChanges();
                                //}
                            }
                        }
                    }
                }
                //}



            }
            MessageBox.Show("updated");


            //rptViewer rp = new rptViewer();
            //rp.View_Report_FactoryChart("factoryorderchar", "", dtmerge_exportexcell, "L");
            //rp.Show();

            //View_Report_SEWINGLINE("OPERATIONWISEREPOR", "", dtsewre, "L");

        }

        private void btnup_unfreezpanel_Click(object sender, EventArgs e)
        {
            UN_FREEZUPSHEET();
        }

        private void UN_FREEZUPSHEET()
        {
            for (int j = 0; j < this.gvunfreepolist.SelectedRows.Count; j++)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dtup = new DataTable();
                dtup = null;
                Int32 _currentpoid = Convert.ToInt32(this.gvunfreepolist["poid", gvunfreepolist.SelectedRows[0].Index].Value);
                Int32 _poid_UP = Convert.ToInt32(this.gvunfreepolist["poid", gvunfreepolist.SelectedRows[0].Index - 1].Value);

                Int32 _preferenceid = Convert.ToInt32(this.gvunfreepolist["preference", gvunfreepolist.SelectedRows[0].Index].Value);
                Int32 __preferenceid_UP = Convert.ToInt32(this.gvunfreepolist["preference", gvunfreepolist.SelectedRows[0].Index - 1].Value);


                dtup = bal.UPDATESEQPOID("UPDATESEQPOID", _currentpoid, _poid_UP, __preferenceid_UP, _preferenceid);
                GETUNFREEZPOLIST();
                //MessageBox.Show("Currency Id: " + _currentpoid.ToString() + "  Poid: " + _poid.ToString());


            }
        }

        private void UN_FREEZdownSHEET()
        {
            for (int j = 0; j < this.gvunfreepolist.SelectedRows.Count; j++)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dtup = new DataTable();
                dtup = null;
                Int32 _currentpoid = Convert.ToInt32(this.gvunfreepolist["poid", gvunfreepolist.SelectedRows[0].Index].Value);
                Int32 _poid_UP = Convert.ToInt32(this.gvunfreepolist["poid", gvunfreepolist.SelectedRows[0].Index + 1].Value);

                Int32 _preferenceid = Convert.ToInt32(this.gvunfreepolist["preference", gvunfreepolist.SelectedRows[0].Index].Value);
                Int32 __preferenceid_UP = Convert.ToInt32(this.gvunfreepolist["preference", gvunfreepolist.SelectedRows[0].Index + 1].Value);


                dtup = bal.UPDATESEQPOID("UPDATESEQPOID", _currentpoid, _poid_UP, __preferenceid_UP, _preferenceid);
                GETUNFREEZPOLIST();
                //MessageBox.Show("Currency Id: " + _currentpoid.ToString() + "  Poid: " + _poid.ToString());


            }
        }

        private void btnDown_unfreezpanel_Click(object sender, EventArgs e)
        {
            UN_FREEZdownSHEET();
        }

        private void gvmasterpolist_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvmasterpolist.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvmasterpolist.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }

            lblqty.Text = sumNumbers.ToString();
        }

        private void gvmultisummary_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chkmasteryear_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmasteryear.Checked == true)
            {
                ddlmasteryear.Enabled = true; ddlmasteryear.Focus();
            }
            else if (chkmasteryear.Checked == false)
            {
                ddlmasteryear.Enabled = false;
            }
        }

        private void dtpexe_swdate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtpexe_pkhandoverdate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtexe_remark_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbfcyname_plnning_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnsearch1.PerformClick();
        }

        private void btnclosedpnl_Click(object sender, EventArgs e)
        {
            pnlweekplnqty.Visible = false;

            foreach (DataGridViewRow dr in gvweekplnqty.Rows)
            {

                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    gvexe.DataSource = null;


                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {

                        //BIND_WKWISEALLPOLIST(Convert.ToInt32(dr.Cells["wid"].Value.ToString()));
                        BIND_WKWISEALLPOLIST_NEW((dr.Cells["PLANNINGID"].Value.ToString()), dr.Cells["PLANNINGDATEFROMANDTO"].Value.ToString(), Convert.ToInt32((dr.Cells["PLAN QTY"].Value.ToString())));
                        //bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                        //DataTable dtget = new DataTable();
                        //dtget = balacc.checkinvoiceexistorno("getplanningdetailsbywkno", Convert.ToInt32(dr.Cells["wid"].Value.ToString()));
                        //if (dtget.Rows.Count > 0)
                        //{
                        //    gvexe.DataSource = dtget;
                        //    Common.gridcolor2(gvexe);
                        //}
                    }

                    //lswid.Add(dr.Cells["wid"].Value.ToString());

                    //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                    //BAL_booking bal = new BAL_booking();
                    //System.Data.DataTable dt = new System.Data.DataTable();
                    //System.Data.DataTable dt_header = new System.Data.DataTable();

                    //gvexe.DataSource = dt;
                    //System.Data.DataTable dtcategory = new System.Data.DataTable();
                    //dtcategory = null;


                    //System.Data.DataTable dtPOLIST = new System.Data.DataTable();

                    //dtcategory = bal.getpolistbypoid("GETWKLISTBYID_WK", Convert.ToInt32(dr.Cells["wid"].Value.ToString()));

                    //if (dtcategory.Rows.Count > 0)
                    //{
                    //    for (int i = 0; i < dtcategory.Rows.Count; i++)
                    //    {
                    //        dtPOLIST = bal.Balanceqtybypocontrolchart("GETPOLISTBYWID", Convert.ToInt32(dr.Cells["wid"].Value.ToString()));

                    //        ALL.Merge(dtPOLIST);
                    //        gvexe.DataSource = ALL;

                    //        //PREFERENCE

                    //    }
                    //}

                    //gvexe.Columns.IsReadOnly.Equals(true);

                    //Common.gridcolor1(gvexe);

                }
            }

        }
        private void button11_Click(object sender, EventArgs e)
        {
            pnlweekplnqty.Visible = true;
            pnlweekplnqty.Location.X.Equals(269);
            pnlweekplnqty.Location.Y.Equals(137);

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //weekwisettlqtylist
            dt = bal.GetCategorylistbypocontrolchartlist("GETWKLISTCHART");
            gvweekplnqty.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                gvweekplnqty.DataSource = dt;
                gvweekplnqty.Columns["WID"].Visible = false;
                gvweekplnqty.Columns[0].Width = 60;
                gvweekplnqty.Columns[1].Width = 175;
                gvweekplnqty.Columns["PLAN QTY"].Width = 175;
                gvweekplnqty.Columns["ACHIVE QTY"].Width = 175;
                gvweekplnqty.Columns["PLANNINGID"].Visible = false;
                Common.gridcolor2(gvweekplnqty);
                gvweekplnqty.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
        }

        private void gvweekplnqty_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvweekplnqty.IsCurrentCellDirty)
            {
                gvweekplnqty.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnchangeship_plann_Click(object sender, EventArgs e)
        {
            if (gvpomasterchart.SelectedRows.Count > 0)
            {

                PNLCHANGE_PLANN.Visible = true;
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ROW PONO");
                PNLCHANGE_PLANN.Visible = false;
            }
            for (int k = 0; k < gvpomasterchart.SelectedRows.Count; k++)
            {
                int selectedIndex = gvpomasterchart.SelectedRows[k].Index;
                VIEWCOMMENTLIST((gvpomasterchart.Rows[selectedIndex].Cells["pono"].Value.ToString()));

            }

        }

        private void changeshipmode_planning_CheckedChanged(object sender, EventArgs e)
        {
            if (changeshipmode_planning.Checked == true)
            {
                pnlchange_shipmode_planning.Visible = true;
                btncommentupdate.Visible = false;

            }
            else if (changeshipmode_planning.Checked == false)
            {
                pnlchange_shipmode_planning.Visible = false;
                btncommentupdate.Visible = true;
            }
        }

        private void chkchangefcy_plann_CheckedChanged(object sender, EventArgs e)
        {
            if (chkchangefcy_plann.Checked == true)
            {
                pnlfcyname_plann.Visible = true;
                btncommentupdate.Visible = false;

            }
            else if (chkchangefcy_plann.Checked == false)
            {
                pnlfcyname_plann.Visible = false;
                btncommentupdate.Visible = true;
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            PNLCHANGE_PLANN.Visible = false;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (txtcomment1.Text.Trim() != "")
            {
                histryofcomments_mystery();
                MessageBox.Show("Select PO ROW'S UPDATED SUCCESSFULLY");
                PNLCHANGE_PLANN.Visible = false;
                txtcomment1.Text = "";
                changeshipmode_planning.Checked = false;
                chkchangefcy_plann.Checked = false;
                btnsearch1.PerformClick();
            }
            else
            {
                MessageBox.Show("BLANK COMMENT NOT ALLOWED !", "PO MyStrey", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void histryofcomments_mystery()
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = string.Empty;

            string _header = "";
            string _placeby = "";
            _header = "DATE TIME :" + DateTime.Now + "\n";
            _placeby = "USERNAME : " + Common.Username1;



            for (int k = 0; k < gvpomasterchart.SelectedRows.Count; k++)
            {
                int selectedIndex = gvpomasterchart.SelectedRows[k].Index;
                string _status = "";
                _commentlist = string.Empty;

                _commentlist = _header + "\n" + _placeby + "\n" + txtcomment1.Text.Trim().ToUpper() + "\n\n";

                if (changeshipmode_planning.Checked == true)
                {
                    _commentlist = string.Empty;
                    _status = (gvpomasterchart.Rows[selectedIndex].Cells["shipby"].Value.ToString()) + " ->  " + ddlshipby.Text.Trim();
                    _commentlist = _header + "\n" + _status + "\n" + _placeby + "\n" + txtcomment1.Text.Trim().ToUpper() + "\n\n";
                }
                if (chkchangefcy_plann.Checked == true)
                {
                    _commentlist = string.Empty;
                    _status = (gvpomasterchart.Rows[selectedIndex].Cells["FCY_NAME"].Value.ToString()) + " ->  " + cmbchangefactory_planning.Text.Trim();
                    _commentlist = _header + "\n" + _status + "\n" + _placeby + "\n" + txtcomment1.Text.Trim().ToUpper() + "\n\n";
                }

                pohistryreport c = new pohistryreport()
                {
                    commentlist = _commentlist.ToUpper(),
                    datetime = DateTime.Now,
                    username = Common.Username1,
                    pono = (gvpomasterchart.Rows[selectedIndex].Cells["pono"].Value.ToString()),

                };
                context.pohistryreports.InsertOnSubmit(c);
                context.SubmitChanges();


            }
            if (changeshipmode_planning.Checked == true)
            {

                //btnchangeship_plann.PerformClick();
                for (int k = 0; k < gvpomasterchart.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvpomasterchart.SelectedRows[k].Index;

                    updateshipmode_planning(Convert.ToInt32(gvpomasterchart.Rows[selectedIndex].Cells["BOOK NO"].Value.ToString()));
                }
            }
            if (chkchangefcy_plann.Checked == true)
            {
                //BTNUPDATE_FC_PLAN.PerformClick();
                for (int k = 0; k < gvpomasterchart.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvpomasterchart.SelectedRows[k].Index;
                    updatefactoryname_planning(Convert.ToInt32(gvpomasterchart.Rows[selectedIndex].Cells["HITID"].Value.ToString()));
                }
            }
        }

        private void histryofcomments_mystery_execution()
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = string.Empty;

            string _header = "";
            string _placeby = "";
            _header = "DATE TIME :" + DateTime.Now + "\n";
            _placeby = "USERNAME : " + Common.Username1;



            for (int k = 0; k < gvexe.SelectedRows.Count; k++)
            {
                int selectedIndex = gvexe.SelectedRows[k].Index;
                string _status = "";
                _commentlist = string.Empty;

                _commentlist = _header + "\n" + _placeby + "\n" + txtcomment_execution.Text.Trim().ToUpper() + "\n\n";

                if (chkshipmode_execution.Checked == true)
                {
                    _commentlist = string.Empty;
                    _status = (gvexe.Rows[selectedIndex].Cells["shipby"].Value.ToString()) + " ->  " + ddlshipmode_execution.Text.Trim();
                    _commentlist = _header + "\n" + _status + "\n" + _placeby + "\n" + txtcomment_execution.Text.Trim().ToUpper() + "\n\n";
                }
                if (checkfactory_execution.Checked == true)
                {
                    _commentlist = string.Empty;
                    _status = (gvexe.Rows[selectedIndex].Cells["FCY_NAME"].Value.ToString()) + " ->  " + ddlfactory_execution.Text.Trim();
                    _commentlist = _header + "\n" + _status + "\n" + _placeby + "\n" + txtcomment_execution.Text.Trim().ToUpper() + "\n\n";
                }

                pohistryreport c = new pohistryreport()
                {
                    commentlist = _commentlist.ToUpper(),
                    datetime = DateTime.Now,
                    username = Common.Username1,
                    pono = (gvexe.Rows[selectedIndex].Cells["pono"].Value.ToString()),

                };
                context.pohistryreports.InsertOnSubmit(c);
                context.SubmitChanges();


            }
            if (chkshipmode_execution.Checked == true)
            {

                //btnchangeship_plann.PerformClick();
                for (int k = 0; k < gvexe.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvexe.SelectedRows[k].Index;

                    updateshipmode_planning_exe(Convert.ToInt32(gvexe.Rows[selectedIndex].Cells["BOOK NO"].Value.ToString()));
                }
            }
            if (checkfactory_execution.Checked == true)
            {
                //BTNUPDATE_FC_PLAN.PerformClick();
                for (int k = 0; k < gvexe.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvexe.SelectedRows[k].Index;
                    updatefactoryname_planning_exe(Convert.ToInt32(gvexe.Rows[selectedIndex].Cells["HITID"].Value.ToString()));
                }
            }
        }

        private void updatefactoryname_planning_exe(Int32 _HITID)
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.updatefactorynamebyplanningsection("updatefactorynamemodebyplanningsection", ddlfactory_execution.Text.Trim(), ddlfactory_execution.Text.Trim(), _HITID);

        }

        private void updatefactoryname_planning(Int32 _HITID)
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.updatefactorynamebyplanningsection("updatefactorynamemodebyplanningsection", cmbchangefactory_planning.Text.Trim(), cmbchangefactory_planning.Text.Trim(), _HITID);

        }

        private void updateshipmode_planning_exe(Int32 _bookno)
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.updateshipmodebyplanningsection("updateshipmodebyplanningsection", ddlshipmode_execution.Text.Trim(), _bookno);

        }
        private void updateshipmode_planning(Int32 _bookno)
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.updateshipmodebyplanningsection("updateshipmodebyplanningsection", ddlshipby.Text.Trim(), _bookno);

        }
        private void VIEWCOMMENTLIST(string p)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            List<string> ls = new List<string>();
            txtcomment.Text = "";
            var getcomment = (from x in context.pohistryreports
                              where x.pono == p
                              orderby x.id descending
                              select x).ToList();
            if (getcomment.Count() > 0)
            {
                for (int j = 0; j < getcomment.Count(); j++)
                {

                    _commentlist = "**************************************\n";
                    _commentlist += getcomment[j].commentlist;
                    _commentlist += "\n*************************************";
                    ls.Add(_commentlist);
                }
            }
            for (int j1 = 0; j1 < ls.Count(); j1++)
            {
                txtcomment.Text += ls[j1].ToString();
            }
        }
        private void VIEWCOMMENTLIST_exe(string p)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            List<string> ls = new List<string>();
            txtcomment.Text = "";
            var getcomment = (from x in context.pohistryreports
                              where x.pono == p
                              orderby x.id descending
                              select x).ToList();
            if (getcomment.Count() > 0)
            {
                for (int j = 0; j < getcomment.Count(); j++)
                {

                    _commentlist = "**************************************\n";
                    _commentlist += getcomment[j].commentlist;
                    _commentlist += "\n*************************************";
                    ls.Add(_commentlist);
                }
            }
            for (int j1 = 0; j1 < ls.Count(); j1++)
            {
                txtcomment_execution.Text += ls[j1].ToString();
            }
        }
        private void BTNUPDATE_FC_PLAN_Click(object sender, EventArgs e)
        {
            if (txtcomment1.Text.Trim() != "")
            {
                histryofcomments_mystery();
                MessageBox.Show("Select PO ROW'S UPDATED SUCCESSFULLY");
                PNLCHANGE_PLANN.Visible = false;
                txtcomment1.Text = "";
                changeshipmode_planning.Checked = false;
                chkchangefcy_plann.Checked = false;
                btnsearch1.PerformClick();
            }
            else
            {
                MessageBox.Show("BLANK COMMENT NOT ALLOWED !", "PO MyStrey", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cmbchangefactory_planning_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btncommentupdate_Click(object sender, EventArgs e)
        {
            if (txtcomment1.Text.Trim() != "")
            {
                histryofcomments_mystery();
                MessageBox.Show("Select PO ROW'S UPDATED SUCCESSFULLY");
                PNLCHANGE_PLANN.Visible = false;
                txtcomment1.Text = "";
                changeshipmode_planning.Checked = false;
                chkchangefcy_plann.Checked = false;
                btnsearch1.PerformClick();
            }
            else
            {
                MessageBox.Show("BLANK COMMENT NOT ALLOWED !", "PO MyStrey", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void chkshipmode_execution_CheckedChanged(object sender, EventArgs e)
        {
            if (chkshipmode_execution.Checked == true)
            {
                pnlshipmode_execution.Visible = true;
                btnupdatecomment_execution.Visible = false;

            }
            else if (chkshipmode_execution.Checked == false)
            {
                pnlshipmode_execution.Visible = false;
                btnupdatecomment_execution.Visible = true;
            }
        }

        private void checkfactory_execution_CheckedChanged(object sender, EventArgs e)
        {

            if (checkfactory_execution.Checked == true)
            {
                pnlfactroy_execution.Visible = true;
                btnupdatecomment_execution.Visible = false;

            }
            else if (checkfactory_execution.Checked == false)
            {
                pnlfactroy_execution.Visible = false;
                btnupdatecomment_execution.Visible = true;
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            pnlpomystrey_execution.Visible = false;
        }

        private void btnupdatecomment_execution_Click(object sender, EventArgs e)
        {
            if (txtcomment_execution.Text.Trim() != "")
            {
                histryofcomments_mystery_execution();
                MessageBox.Show("Select PO ROW'S UPDATED SUCCESSFULLY");
                pnlpomystrey_execution.Visible = false;
                txtcomment_execution.Text = "";
                chkshipmode_execution.Checked = false;
                checkfactory_execution.Checked = false;
            }
            else
            {
                MessageBox.Show("BLANK COMMENT NOT ALLOWED !", "PO MyStrey", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnshipmode_execution_Click(object sender, EventArgs e)
        {
            if (txtcomment_execution.Text.Trim() != "")
            {
                histryofcomments_mystery_execution();
                MessageBox.Show("Select PO ROW'S UPDATED SUCCESSFULLY");
                pnlpomystrey_execution.Visible = false;
                txtcomment_execution.Text = "";
                chkshipmode_execution.Checked = false;
                checkfactory_execution.Checked = false;
            }
            else
            {
                MessageBox.Show("BLANK COMMENT NOT ALLOWED !", "PO MyStrey", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnfactory_execution_Click(object sender, EventArgs e)
        {
            if (txtcomment_execution.Text.Trim() != "")
            {
                histryofcomments_mystery_execution();
                MessageBox.Show("Select PO ROW'S UPDATED SUCCESSFULLY");
                pnlpomystrey_execution.Visible = false;
                txtcomment_execution.Text = "";
                chkshipmode_execution.Checked = false;
                checkfactory_execution.Checked = false;
            }
            else
            {
                MessageBox.Show("BLANK COMMENT NOT ALLOWED !", "PO MyStrey", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (gvexe.SelectedRows.Count > 0)
            {

                pnlpomystrey_execution.Visible = true;
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ROW PONO");
                pnlpomystrey_execution.Visible = false;
            }
            for (int k = 0; k < gvexe.SelectedRows.Count; k++)
            {
                int selectedIndex = gvexe.SelectedRows[k].Index;
                VIEWCOMMENTLIST_exe((gvexe.Rows[selectedIndex].Cells["pono"].Value.ToString()));

            }

        }

        private void button14_Click(object sender, EventArgs e)
        {

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "execution.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {


                string HtmlBody = ExportDatatableToHtml(_execution);
                Encoding utf16 = Encoding.GetEncoding(1254);
                byte[] output = utf16.GetBytes(HtmlBody);

                FileStream fs = new FileStream(sfd.FileName, FileMode.Create);
                BinaryWriter bw = new BinaryWriter(fs);
                bw.Write(output, 0, output.Length);
                bw.Flush();
                bw.Close();
                fs.Close();
                MessageBox.Show("Export To Excell Sheet Successfully");
            }
            //MessageBox.Show("Data Exported");
        }

        private void button15_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (gvexe.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvexe.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvexe.SelectedRows[k].Index;

                    this.Enabled = false;
                    gvexe.Enabled = false;
                    decimal _CMVAL = decimal.Zero;
                    _CMVAL = Convert.ToDecimal(gvexe.Rows[selectedIndex].Cells["CM VAL"].Value.ToString().Trim());
                    var update = (from x in context.styleordernumbers
                                  where x.styleorderid == Convert.ToInt32(gvexe.Rows[selectedIndex].Cells["BOOKNO"].Value.ToString().Trim())
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.styleordernumber sm in update)
                        {
                            sm.CM_value = _CMVAL.ToString();
                            sm.cmdate = DateTime.Now;
                            context.SubmitChanges();
                        }

                    }
                }
                this.Enabled = true; gvexe.Enabled = true;
                MessageBox.Show("CM VALUE UPDATE SUCCESSFULLY");
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ROW'S");

            }
        }

        private void panel12_Paint(object sender, PaintEventArgs e)
        {

        }
        bool IsTheSameCellValue(int column, int row)
        {
            DataGridViewCell cell1 = gvmasterpolist[column, row];
            DataGridViewCell cell2 = gvmasterpolist[column, row - 1];
            if (cell1.Value == null || cell2.Value == null)
            {
                return false;
            }
            if (cell1.Value.ToString() == cell2.Value.ToString())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsRepeatedCellValue(int p1, int p2)
        {
            throw new NotImplementedException();
        }
        private void gvmasterpolist_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            //e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;

            //foreach (DataGridViewRow dr in gvmasterpolist.Rows)
            //{
            //    if (e.RowIndex > 0)
            //    {

            //        if (IsTheSameCellValue(11, e.RowIndex))
            //        {
            //            e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
            //        }
            //        else
            //        {
            //            e.AdvancedBorderStyle.Top = gvmasterpolist.AdvancedCellBorderStyle.Top;
            //        }
            //    }
            //}
        }

        private void gvmasterpolist_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //if (e.RowIndex == 0)
            //    return;
            //if (IsTheSameCellValue(e.ColumnIndex, e.RowIndex))
            //{
            //    e.Value = "";
            //    e.FormattingApplied = true;
            //}
        }

        private void chkbooking_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbooking.Checked == true)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable(); dt = null;
                dt = balacc.checklist_pomislist("getbookingwiselistwithoutpono");
                if (dt.Rows.Count > 0)
                {
                    gvmasterpolist.DataSource = dt;
                    Common.gridcolor2(gvmasterpolist);
                }
            }
            else
            {
                btnmasterSearch.PerformClick();
            }
        }

        private void gvsummary_master_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button18_Click(object sender, EventArgs e)
        {
            pnlsummarymaster_planning.Visible = false;
        }
    }
}
