using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class BOM_REPORT : Form
    {
        DataTable dtmain = new DataTable();

        public BOM_REPORT()
        {
            InitializeComponent();
        }
        private void bind_brandname()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.GETALL("getbrandnamebymerch");
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandname";
            }
        }
        private void BOM_REPORT_Load(object sender, EventArgs e)
        {
            Control_disable();
            bind_year();
            bind_merch();
            bind_brandname();
            bind_deleverywise();
            bind_podetails();
            this.WindowState = FormWindowState.Maximized;

        }
        private void bind_year()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.getposummarylist_search("summarypochart_allYEAR");
            //dt = bal.SUMMARYREPORT("getpodetails");
            if (dt.Rows.Count > 0)
            {
                ddlyear.DataSource = dt;
                ddlyear.DisplayMember = "year";
                ddlyear.ValueMember = "year";
            }
        }
        private void Control_disable()
        {
            ddlmerch.Enabled = false;
            ddlseason.Enabled = false;
            ddlselectmonth.Enabled = false;
            ddlbookno.Enabled = false;
            ddlbrandname.Enabled = false;
            dptfrom.Enabled = false;
            dptto.Enabled = false;
            ddlyear.Enabled = false;
        }

        private void bind_deleverywise()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpodetails("getdeleverywisemonthandyear");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string date = Convert.ToString((dt.Rows[i][0].ToString()));
                    ddlselectmonth.Items.Add(date);

                    //comboBox1.Items.Insert(0, "--select---");
                }
                ddlselectmonth.SelectedIndex = 0;
            }
        }

        private void bind_merch()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpodetails("bindallmerch");
            if (dt.Rows.Count > 0)
            {
                ddlmerch.DataSource = dt;
                ddlmerch.DisplayMember = "username";
                ddlmerch.ValueMember = "regid";
                //comboBox1.Items.Insert(0, "--select---");
            }

        }

        private void bind_podetails()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.GETALL("getpodetails_bomreport");
            //dt = bal.SUMMARYREPORT("getpodetails");
            if (dt.Rows.Count > 0)
            {
                gvpomasterchart.DataSource = dt;
                dtmain = dt;
                Common.gridcolor1(gvpomasterchart);
            }

        }

        private void chkmer_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmer.Checked == true)
            {
                ddlmerch.Enabled = true; ddlmerch.Focus();
            }
            else if (chkmer.Checked == false)
            {
                ddlmerch.Enabled = false;
            }
        }

        private void chkbrnd_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbrnd.Checked == true)
            {
                ddlbrandname.Enabled = true; ddlbrandname.Focus();
            }
            else if (chkbrnd.Checked == false)
            {
                ddlbrandname.Enabled = false;
            }
        }

        private void chksn_CheckedChanged(object sender, EventArgs e)
        {
            if (chksn.Checked == true)
            {
                ddlseason.Enabled = true; ddlseason.Focus();
            }
            else if (chksn.Checked == false)
            {
                ddlseason.Enabled = false;
            }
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
            }
        }

        private void chkwk_CheckedChanged(object sender, EventArgs e)
        {
            if (chkwk.Checked == true)
            {
                ddlbookno.Enabled = true; ddlbookno.Focus();
            }
            else if (chkwk.Checked == false)
            {
                ddlbookno.Enabled = false;
            }
        }

        private void chkpln_CheckedChanged(object sender, EventArgs e)
        {
            if (chkpln.Checked == true)
            {
                dptfrom.Enabled = true; dptto.Enabled = true; dptfrom.Focus();
            }
            else if (chkpln.Checked == false)
            {
                dptto.Enabled = false; dptfrom.Enabled = false;
            }
        }

        private void btnsearch1_Click(object sender, EventArgs e)
        {
            bind_podetails();

            if (dtmain.Rows.Count > 0)
            {
                if (chkyear.Checked == true)
                {
                    DataView dvyear = new DataView();
                    dvyear = dtmain.DefaultView;
                    dvyear.RowFilter = "year= '" + (ddlyear.Text.Trim().ToString()) + "'";
                    dtmain = dvyear.ToTable();
                    gvpomasterchart.DataSource = dtmain;
                    Common.gridcolor1(gvpomasterchart);

                }


                if (chkpln.Checked == true)
                {
                    gvpomasterchart.DataSource = null;
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = bal.getpolistbyplanneddatewise("getpolistbyplanneddatewise1", Convert.ToDateTime(dptfrom.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dptto.Text.Trim()).ToString("dd/MMM/yyyy"));
                    //dt = bal.SUMMARYREPORT("getpodetails");
                    if (dt.Rows.Count > 0)
                    {
                        gvpomasterchart.DataSource = dt;
                        dtmain = dt;
                        //gvpomasterchart.DataSource = dt;
                        Common.gridcolor1(gvpomasterchart);

                        DataTable summary = new DataTable();
                        summary = bal.getpolistbyplanneddatewise("getpolistbyplanneddatewise_totalqty", Convert.ToDateTime(dptfrom.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dptto.Text.Trim()).ToString("dd/MMM/yyyy"));
                        gvsummaryreport.DataSource = summary;
                        Int32 _total = 0;
                        DataRow dr = summary.NewRow();
                        dr[1] = "TOTAL";

                        for (int j = 0; j < summary.Rows.Count; j++)
                        {
                            _total = _total + Convert.ToInt32(summary.Rows[j]["QTY"].ToString());

                        }
                        dr[2] = _total;
                        summary.Rows.Add(dr);
                        gvsummaryreport.DataSource = summary;
                        gvsummaryreport.Columns[0].Width = 230;
                        gvsummaryreport.Columns[1].Width = 230;
                        gvsummaryreport.Columns[2].Width = 80;
                        Common.gridcolor1(gvsummaryreport);
                    }

                }

                if (chkmonth.Checked == true)
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();

                    string date = Convert.ToString((ddlselectmonth.Text));
                    //cmbdeleverywise.Items.Add(date);

                    dtmain = bal.getpodetailsbydeleverywise1("getpodetailsbydatewise", date);
                    gvpomasterchart.DataSource = dtmain;

                    Common.gridcolor1(gvpomasterchart);


                }

                if (chkmer.Checked == true)
                {
                    DataView dvmer = new DataView();
                    dvmer = dtmain.DefaultView;
                    dvmer.RowFilter = "MERCHNAME= '" + Convert.ToString(ddlmerch.Text.ToString()) + "'";
                    dtmain = dvmer.ToTable();
                    gvpomasterchart.DataSource = dtmain;
                    Common.gridcolor1(gvpomasterchart);
                }
                if (chkbrnd.Checked == true)
                {
                    DataView dvbrnd = new DataView();
                    dvbrnd = dtmain.DefaultView;
                    dvbrnd.RowFilter = "brandname= '" + Convert.ToString(ddlbrandname.Text.Trim().ToString()) + "'";
                    dtmain = dvbrnd.ToTable();
                    gvpomasterchart.DataSource = dtmain;
                    Common.gridcolor1(gvpomasterchart);
                }
                if (chksn.Checked == true)
                {
                    DataView dvseason = new DataView();
                    dvseason = dtmain.DefaultView;
                    dvseason.RowFilter = "season= '" + (ddlseason.Text.Trim().ToString()) + "'";
                    dtmain = dvseason.ToTable();
                    gvpomasterchart.DataSource = dtmain;
                    Common.gridcolor1(gvpomasterchart);

                }
                if (chkwk.Checked == true)
                {
                    DataView dvb = new DataView();
                    dvb = dtmain.DefaultView;
                    dvb.RowFilter = "bookno= '" + (ddlbookno.Text.Trim().ToString()) + "'";
                    dtmain = dvb.ToTable();
                    gvpomasterchart.DataSource = dtmain;
                    Common.gridcolor1(gvpomasterchart);

                }

                gvpomasterchart.Columns[0].Width = 55;
                gvpomasterchart.Columns[1].Width = 40;
                gvpomasterchart.Columns[2].Width = 120;
                gvpomasterchart.Columns[3].Width = 80;
                gvpomasterchart.Columns[4].Width = 60;
                gvpomasterchart.Columns[5].Width = 60;
                gvpomasterchart.Columns[7].Width = 50;
                gvpomasterchart.Columns[8].Width = 50;
                gvpomasterchart.Columns[9].Width = 100;
                gvpomasterchart.Columns[10].Width = 60;
                gvpomasterchart.Columns[11].Width = 60;
                gvpomasterchart.Columns[12].Width = 100;
                gvpomasterchart.Columns[13].Width = 60;
                gvpomasterchart.Columns[14].Width = 55;
                gvpomasterchart.Columns[15].Width = 55;
                gvpomasterchart.Columns[16].Width = 55;
                gvpomasterchart.Columns["etno"].Width = 50;
                gvpomasterchart.Columns["etfno"].Width = 50;
                gvpomasterchart.Columns["season"].Width = 50;
                gvpomasterchart.Columns["FABRIC SECTION"].Width = 50;
                gvpomasterchart.Columns["SEWING SECTION"].Width = 50;
                gvpomasterchart.Columns["PACKING SECTION"].Width = 50;
                gvpomasterchart.Columns["INTERNAL SECTION"].Width = 50;
                gvpomasterchart.Columns["PRODNDATE"].Width = 55;
                gvpomasterchart.Columns["PONO"].Width = 50;
                gvpomasterchart.Columns["year"].Visible = false;


            }
        }

        private void chkpln_CheckedChanged_1(object sender, EventArgs e)
        {
            if (chkpln.Checked == true)
            {
                dptfrom.Enabled = true; dptto.Enabled = true; dptfrom.Focus();
            }
            else if (chkpln.Checked == false)
            {
                dptto.Enabled = false; dptfrom.Enabled = false;
            }


        }
        private void bind_brandname1(string _merch)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();


            dt = bal.SUMMARYREPORT_waist("getbrandnamebymerch", _merch);
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandname";
            }
            else
            {
                MessageBox.Show("DATA NOT FOUND!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ddlmerch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlmerch.Text != "" && ddlmerch.Text != null && ddlmerch.Text != "System.Data.DataRowView" && ddlmerch.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.GetPOSheet("getpodetailsbymerchandiser", Convert.ToInt32(ddlmerch.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    bind_brandname1((ddlmerch.Text.ToString()));
                }
                else
                {
                    MessageBox.Show("DATA NOT FOUND!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void chkyear_CheckedChanged(object sender, EventArgs e)
        {
            if (chkyear.Checked == true)
            {
                ddlyear.Enabled = true; ddlyear.Focus();
            }
            else if (chkyear.Checked == false)
            {
                ddlyear.Enabled = false;
            }
        }

        private void gvpomasterchart_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsummaryreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvpomasterchart_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            //DataGridViewRow tblrow = gvpomasterchart.Rows[e.RowIndex];


            //if (tblrow.Cells["bomstatus"].Value.ToString().ToUpper() == "OPEN")
            //{
            //    gvpomasterchart.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Red;

            //}
            //else if (tblrow.Cells["bomstatus"].Value.ToString().ToUpper() == "CLOSED")
            //{
            //    gvpomasterchart.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;

            //}
            //else if (tblrow.Cells["bomstatus"].Value.ToString().ToUpper() == "LOCKED")
            //{
            //    gvpomasterchart.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;

            //}


        }

        private void gvpomasterchart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //16 fabric section
            //17 sewing section
            //18 packing section
            //19 internal section

            if (e.ColumnIndex == 16)
            {
                string FABRIC_VALUE = "0";
                Int32 _bookno = 0;
                _bookno = Convert.ToInt32(gvpomasterchart[1, e.RowIndex].Value.ToString());

                BAL_booking BAL = new BAL_booking();
                DataTable dtfab = new DataTable();
                dtfab = null;
                dtfab = BAL.GETPACKINGLISTbyhitid("getfabricsectionbyid", _bookno);
                //FABRIC_VALUE = Convert.ToString(gvpomasterchart[16, e.RowIndex].Value.ToString());
                if (dtfab.Rows.Count > 0)
                {
                    GVSECTION.DataSource = dtfab;
                    Common.gridcolor1(GVSECTION);
                    LBLHEADER.Text = "F A B R I C R O W M A T E R I A L ";

                    PNLSECTION.Visible = true;
                }
                //MessageBox.Show(FABRIC_VALUE.ToString());

            }
            if (e.ColumnIndex == 17)
            {
                Int32 _bookno = 0;
                
                BAL_booking BAL = new BAL_booking();
                DataTable dtsew = new DataTable();
                _bookno = Convert.ToInt32(gvpomasterchart[1, e.RowIndex].Value.ToString());

                dtsew = null;
                dtsew = BAL.GETPACKINGLISTbyhitid("getsewingsectionbyid", _bookno);
                //FABRIC_VALUE = Convert.ToString(gvpomasterchart[16, e.RowIndex].Value.ToString());
                if (dtsew.Rows.Count > 0)
                {
                    GVSECTION.DataSource = dtsew;
                    Common.gridcolor1(GVSECTION);
                    LBLHEADER.Text = "S E W I N G R O W M A T E R I A L ";

                    PNLSECTION.Visible = true;
                }
            }
            if (e.ColumnIndex == 18)
            {
                Int32 _bookno = 0;

                _bookno = Convert.ToInt32(gvpomasterchart[1, e.RowIndex].Value.ToString());
                BAL_booking BAL = new BAL_booking();
                DataTable dtpack = new DataTable();
                dtpack = null;
                dtpack = BAL.GETPACKINGLISTbyhitid("getpackingsectionbyid", _bookno);
                //FABRIC_VALUE = Convert.ToString(gvpomasterchart[16, e.RowIndex].Value.ToString());
                if (dtpack.Rows.Count > 0)
                {
                    GVSECTION.DataSource = dtpack;
                    Common.gridcolor1(GVSECTION);
                    LBLHEADER.Text = "P A C K I N G R O W M A T E R I A L ";

                    PNLSECTION.Visible = true;
                }

            }
            if (e.ColumnIndex == 19)
            {
                

                Int32 _bookno = 0;

                _bookno = Convert.ToInt32(gvpomasterchart[1, e.RowIndex].Value.ToString());
                
                BAL_booking BAL = new BAL_booking();
                DataTable dtinte = new DataTable();
                dtinte = null;
                dtinte = BAL.GETPACKINGLISTbyhitid("getinternalsectionbyid", _bookno);
                if (dtinte.Rows.Count > 0)
                {
                    GVSECTION.DataSource = dtinte;
                    Common.gridcolor1(GVSECTION);
                    LBLHEADER.Text = "I N T E R N A L R O W M A T E R I A L ";
                
                    PNLSECTION.Visible = true;
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PNLSECTION.Visible = false;
            GVSECTION.DataSource = null;

        }

        private void GVSECTION_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            DataGridViewRow tblrow = GVSECTION.Rows[e.RowIndex];


            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            {
                GVSECTION.Rows[e.RowIndex].Cells["STATUS"].Style.BackColor = Color.Red;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "IN HOUSE")
            {
                GVSECTION.Rows[e.RowIndex].Cells["STATUS"].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString() == "UNAPPROVED")
            {

                GVSECTION.Rows[e.RowIndex].Cells["STATUS"].Style.BackColor = Color.Red;
                GVSECTION.Rows[e.RowIndex].Cells["STATUS"].Style.ForeColor = Color.Black;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "APPROVED")
            {
                GVSECTION.Rows[e.RowIndex].Cells["STATUS"].Style.BackColor = Color.Yellow;
            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "RESERVE")
            {
                GVSECTION.Rows[e.RowIndex].Cells["STATUS"].Style.BackColor = Color.Aqua;
            }
            else if (tblrow.Cells["status"].Value.ToString() == "STOCK")
            {

                GVSECTION.Rows[e.RowIndex].Cells["STATUS"].Style.BackColor = Color.Aquamarine;
                GVSECTION.Rows[e.RowIndex].Cells["STATUS"].Style.ForeColor = Color.Black;

            }
        }

        private void GVSECTION_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }


    }
}
