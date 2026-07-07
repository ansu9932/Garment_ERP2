using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class EMTINOUT : Form
    {
        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
        DataTable dtmain = new DataTable();
        public EMTINOUT()
        {
            InitializeComponent();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            //bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //DataTable dt = new DataTable();
            //DataTable dt1 = new DataTable();
            //dt = balacc.BALANCEPAYMENTDETAILS("emtweekwisequery");
            //DataTable dtcnt = new DataTable();
            //dtcnt = balacc.BALANCEPAYMENTDETAILS("GETCOUNTER");

            //for (int j1 = 0; j1 < dt.Rows.Count; j1++)
            //{
            //    string _from = Convert.ToDateTime(dt.Rows[j1][0].ToString()).ToString("dd/MMM/yyyy");
            //    string _to = Convert.ToDateTime(dt.Rows[j1][1].ToString()).ToString("dd/MMM/yyyy");

            //    string _xyz = "[ " + _from + "TO" + _to + " ]";
            //    dt1 = balacc.BALSTOCKREPORTbyemtdate("INANDOUTCHARGESBYFROMANDTO", _from, _to);


            //    for (int j = 0; j < dt1.Rows.Count; j++)
            //    {
            //        Int32 _emtid = Convert.ToInt32(dt1.Rows[j]["emtid"].ToString());
            //        balacc.updatewknobyemtid("updatewknobyemtid", _emtid, _xyz, Convert.ToInt32(dtcnt.Rows[0][0].ToString()));
            //    }
            //}

            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
            this.WindowState = FormWindowState.Maximized;
        }

        private void EMTINOUT_Load(object sender, EventArgs e)
        {

            INOUTCHARGEREPORT();
            //bind_summary();
            //DTFIRSTANDLAST = bal.getstartdate_month("GETFRISTANDLASTDATEOFMONTH", Convert.ToDateTime(getdetails[0].plandate));

            //        Int32 _poid = 0;
            //        string _month = GETMONTHS(Convert.ToDateTime(getdetails[i].plandate).Month.ToString());
            //        Int32 _Day = Convert.ToInt32((Convert.ToDateTime(getdetails[i].plandate).Day.ToString()));
            //        _poid = Convert.ToInt32(getdetails[i].poid);

            //        var checkmonth = (from x in context.productionweekenddetails
            //                          where x.month1 == _month
            //                          select x).ToList();
            //        if (checkmonth.Count() == 0)
            //        {
            //            dtweekend = bal.GETMONTHOFWEEKLIST("GETMONTHOFWEEKLIST", (DTFIRSTANDLAST.Rows[0]["FIRST"].ToString()), (DTFIRSTANDLAST.Rows[0]["LAST"].ToString()));




            this.WindowState = FormWindowState.Maximized;
        }
        private void bind_summary()
        {
            balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GETVERIFIEDEMTGOODS("INANDOUTREPORT_SUMMARY");
            if (dt.Rows.Count > 0)
            {
                gvsummary.DataSource = dt;
                Common.gridcolor2(gvsummary);

            }
        }

        private void INOUTCHARGEREPORT()
        {
            GVINOUT.Columns.Clear();
            balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GETVERIFIEDEMTGOODS("INANDOUTREPORT_wkwise");
            if (dt.Rows.Count > 0)
            {
                GVINOUT.DataSource = dt;
                Common.gridcolor2(GVINOUT);
                GVINOUT.Columns[0].Visible = false;
                GVINOUT.Columns[1].Visible = false;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                GVINOUT.Columns.Add(btn1);
                btn1.HeaderText = "DETAILS/VIEW";
                btn1.Text = "VIEW";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;

            }
        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVINOUT_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            GVINOUT.DataSource = dt;
            DataTable dtsummary = new DataTable();
            balacc = new bal_add_accountinvoice();
            string _from = Convert.ToDateTime(dtpfrom.Text).ToString("dd/MMM/yyyy");
            string _to = Convert.ToDateTime(dtpto.Text).ToString("dd/MMM/yyyy");
            dt = balacc.BALSTOCKREPORTbyemtdate("INANDOUTCHARGESBYFROMANDTO", _from, _to);
            dtsummary = balacc.BALSTOCKREPORTbyemtdate("INANDOUTREPORT_SUMMARY", _from, _to);
            if (dt.Rows.Count > 0)
            {
                GVINOUT.DataSource = dt;
                dtmain = dt;
                Common.gridcolor2(GVINOUT);
                gvsummary.DataSource = dtsummary;


            }
            foreach (DataGridViewRow dr in GVINOUT.Rows)
            {
                getpaymentdetailsbyserviceid(Convert.ToInt32(dr.Cells["Transaction ID"].Value.ToString()));
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //inandoutcharges.rpt
            if (dtmain.Rows.Count > 0)
            {
                this.Enabled = false;
                rptViewer view = new rptViewer();
                view.View_Report_PONO("inandoutcharges", "", dtmain, "L");
                view.Show();
                this.Enabled = true;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void getpaymentdetailsbyserviceid(Int32 _servicechargeid)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getpaymentdetailsbyserviceid("getpaymentdetailsbyserviceid", _servicechargeid);
            gvpaymentdetails.DataSource = dt;
            Common.gridcolor2(gvpaymentdetails);

        }
        private void btnpayment_Click(object sender, EventArgs e)
        {
            Int32 _ssid = 0;
            foreach (DataGridViewRow dr in gvview.Rows)
            {
                _ssid = Convert.ToInt32(dr.Cells["Transaction ID"].Value.ToString());
            }

            bal_add_accountinvoice balacc1 = new bal_add_accountinvoice();
            DataTable dt1 = new DataTable();
            dt1 = balacc1.getpaymentdetailsbyserviceid("getpaymentdetailsbyserviceid", _ssid);
            if (dt1.Rows.Count == 0)
            {

                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();

                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                Int32 _ttlpcs = 0;
                decimal _ttlcharge = decimal.Zero;

                //foreach (DataGridViewRow dr in gvsummary.Rows)
                //{
                //    _ttlpcs = Convert.ToInt32(dr.Cells[0].Value.ToString());
                //    _ttlcharge = Convert.ToDecimal(dr.Cells[2].Value.ToString());

                //}
                App_Code.emtservicechargepaymentdetail pay = new garment_erp2.App_Code.emtservicechargepaymentdetail()
                {
                    amount = Convert.ToDecimal(lblttlcharges.Text.Trim()),
                    chargestype = "INANDOUT",
                    datetime = DateTime.Now,
                    paymentdate = Convert.ToDateTime(dtppaymentreceiveddt.Text).ToString("dd/MMM/yyyy"),
                    qty = Convert.ToInt32(lblttlpcs.Text.Trim()),
                    regid = Common.UserID,
                    tallno = txtpaymenttallyno.Text.Trim(),
                    ttlreferenceno = txtttlpaymentreferenceno.Text.Trim().ToUpper(),

                };
                context.emtservicechargepaymentdetails.InsertOnSubmit(pay);
                context.SubmitChanges();
                if (pay.servicechargeid > 0)
                {
                    foreach (DataGridViewRow dr1 in gvview.Rows)
                    {
                        Int32 _emtid = Convert.ToInt32(dr1.Cells["emtid"].Value.ToString());

                        balacc = new bal_add_accountinvoice();
                        dt = balacc.updateinandoutchargedetailsbyemtid("updateinandoutchargedetailsbyemtid", pay.servicechargeid, _emtid);

                    }
                    MessageBox.Show("Payment Details Update Successfully...!");
                    txtpaymentremark.Text = "";
                    txtpaymenttallyno.Text = "";
                    txtttlpaymentreferenceno.Text = "";
                    getpaymentdetailsbyserviceid(pay.servicechargeid);

                    balacc = new bal_add_accountinvoice();
                    dt = new DataTable();
                    GVINOUT.DataSource = dt;
                    DataTable dtsummary = new DataTable();
                    string _from = Convert.ToDateTime(dtpfrom.Text).ToString("dd/MMM/yyyy");
                    string _to = Convert.ToDateTime(dtpto.Text).ToString("dd/MMM/yyyy");
                    dt = balacc.BALSTOCKREPORTbyemtdate("INANDOUTCHARGESBYFROMANDTO", _from, _to);
                    dtsummary = balacc.BALSTOCKREPORTbyemtdate("INANDOUTREPORT_SUMMARY", _from, _to);
                    if (dt.Rows.Count > 0)
                    {
                        GVINOUT.DataSource = dt;
                        dtmain = dt;
                        Common.gridcolor2(GVINOUT);
                        gvsummary.DataSource = dtsummary;


                    }


                }
            }
            else
            {
                MessageBox.Show("PAYMENT DETAILS ALREADY EXIST..! PLEASE CHECK DETAILS..");

            }
            INOUTCHARGEREPORT();
            pnlview.Visible = false;
        }

        private void txtpaymenttallyno_TextChanged(object sender, EventArgs e)
        {

        }

        private void GVINOUT_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVINOUT.Columns["btnsizewiseqty"].Index && e.RowIndex >= 0)
            {

                Int32 _wkno = 0;
                _wkno = Convert.ToInt32(GVINOUT["ID", e.RowIndex].Value.ToString());

                Int32 _ttlpcs = 0;
                _ttlpcs = Convert.ToInt32(GVINOUT["QTY", e.RowIndex].Value.ToString());
                lblttlpcs.Text = _ttlpcs.ToString();

                decimal _ttlcharge = decimal.Zero;
                _ttlcharge = Convert.ToDecimal(GVINOUT["Total Chgs", e.RowIndex].Value.ToString());
                lblttlcharges.Text = _ttlcharge.ToString();

                string _wkname = string.Empty;
                _wkname = (GVINOUT["WKFROMTODATE", e.RowIndex].Value.ToString());
                pnlview.Visible = true;
                LBLWKNAME.Text = _wkname.ToUpper();
                LBLWKNO.Text = _wkno.ToString();

                balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.SEARCHINANDOUTREPORT_wkwise("SEARCHINANDOUTREPORT_wkwise", LBLWKNAME.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvview.DataSource = dt;
                    Common.gridcolor2(gvview);

                }

            }
        }

        private void gvview_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvpaymentdetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlview.Visible = false;
        }

        private void pnlview_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnupdatetailly_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (GVINOUT.SelectedRows.Count > 0)
            {
                for (int k = 0; k < GVINOUT.SelectedRows.Count; k++)
                {
                    int selectedIndex = GVINOUT.SelectedRows[k].Index;

                    //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                    string _WKNAME = (GVINOUT.Rows[selectedIndex].Cells["WKFROMTODATE"].Value.ToString());

                    var getall = (from x in context.emtstockdetails
                                  where x.wkfromtodate == Convert.ToString(_WKNAME)
                                  select x).ToList();
                    if (getall.Count() > 0)
                    {
                        foreach (App_Code.emtstockdetail ems in getall)
                        {
                            ems.salestallydate = Convert.ToDateTime(dtptaillydate.Text.Trim()).ToString("dd/MMM/yyyy");
                            ems.salestallyno = txttallyno.Text.Trim();
                            ems.istallyupdated = true;
                            context.SubmitChanges();

                        }
                        MessageBox.Show("Salaes Tally Position Record Update Successfully...!");
                        INOUTCHARGEREPORT();
                    }
                }
            }
        }

        private void GVINOUT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
