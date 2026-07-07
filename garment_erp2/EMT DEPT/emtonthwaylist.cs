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
    public partial class emtonthwaylist : Form
    {
        public emtonthwaylist()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void emtonthwaylist_Load(object sender, EventArgs e)
        {
            bind_onthewayinvoicelist(); EMTONTHEWAYSUMMARYBYINVOICEBASE(); EMTONTHEWAYSUMMARYBYSHIPMODE();
            EMTONTHEWAYSUMMARYBYINVOICEBASE_grandtotal();
            this.WindowState = FormWindowState.Maximized;
        }

        private void EMTONTHEWAYSUMMARYBYSHIPMODE()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dtsumm = new DataTable();
            dtsumm = balacc.emtonthewaylist("EMTONTHEWAYSUMMARYBYSHIPMODE");

            if (dtsumm.Rows.Count > 0)
            {
                gvsummary.DataSource = dtsumm;
                Common.gridcolor2(gvsummary);
            }
        }
        private void EMTONTHEWAYSUMMARYBYINVOICEBASE_grandtotal()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dtsumm = new DataTable();
            dtsumm = balacc.emtonthewaylist("EMTONTHEWAYSUMMARYBYINVOICEBASE_grandtotal");

            if (dtsumm.Rows.Count > 0)
            {
                LBLGRANDPCS.Text = dtsumm.Rows[0][0].ToString();
                LBLTTLAMT.Text = dtsumm.Rows[0][1].ToString();
                lblnetamount.Text = dtsumm.Rows[0][2].ToString();
            }
        }
        private void EMTONTHEWAYSUMMARYBYINVOICEBASE()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dtsumm = new DataTable();
            dtsumm = balacc.emtonthewaylist("EMTONTHEWAYSUMMARYBYINVOICEBASE");

            if (dtsumm.Rows.Count > 0)
            {
                GVSUMMARYINVOICEBASE.DataSource = dtsumm;
                Common.gridcolor2(GVSUMMARYINVOICEBASE);
            }
        }
        private void bind_onthewayinvoicelist()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtsumm = new DataTable();
            gvaccountview.DataSource = dt;
            dt = balacc.emtonthewaylist("emtonthewaylist");
            dtsumm = balacc.emtonthewaylist("EMTONTHEWAYSUMMARYBYSHIPMODE");

            if (dt.Rows.Count > 0)
            {
                gvaccountview.DataSource = dt;
                Common.gridcolor2(gvaccountview);
                gvsummary.DataSource = dtsumm;
                Common.gridcolor1(gvsummary);
            }
        }

        private void gvaccountview_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
        }

        private void GVSUMMARYINVOICEBASE_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtsumm = new DataTable();
            gvaccountview.DataSource = dt;
            dt = balacc.emtonthewaylistBYSHIPMODE("emtonthewaylistBYSHIPMODE", comboBox1.Text.Trim());
            dtsumm = balacc.emtonthewaylist("EMTONTHEWAYSUMMARYBYSHIPMODE");

            if (dt.Rows.Count > 0)
            {
                gvaccountview.DataSource = dt;
                Common.gridcolor2(gvaccountview);
                gvsummary.DataSource = dtsumm;
                Common.gridcolor1(gvsummary);
            }
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtinvoiceno.Text != "")
                {
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    DataTable dtsumm = new DataTable();
                    DataTable dtsumm1 = new DataTable();
                    gvaccountview.DataSource = dt;
                    dt = balacc.emtonthewaylistBYSHIPMODE("emtonthewaylistBYinvoiceno", txtinvoiceno.Text.Trim());
                    dtsumm1 = balacc.emtonthewaylistBYSHIPMODE("emtonthewaylistBYinvoiceno_GRANDTOTAL", txtinvoiceno.Text.Trim());
                    dtsumm = balacc.emtonthewaylist("EMTONTHEWAYSUMMARYBYSHIPMODE");

                    if (dt.Rows.Count > 0)
                    {
                        gvaccountview.DataSource = dt;
                        Common.gridcolor2(gvaccountview);
                        gvsummary.DataSource = dtsumm;
                        Common.gridcolor1(gvsummary);
                        LBLGRANDPCS.Text = dtsumm1.Rows[0][0].ToString();
                        LBLTTLAMT.Text = dtsumm1.Rows[0][1].ToString();
                        lblnetamount.Text = dtsumm1.Rows[0][2].ToString();
                    }

                }
            }
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtpono.Text != "")
                {
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    DataTable dtsumm = new DataTable();
                    gvaccountview.DataSource = dt;
                    dt = balacc.emtonthewaylistBYSHIPMODE("emtonthewaylistBYpono", txtpono.Text.Trim());
                    dtsumm = balacc.emtonthewaylist("EMTONTHEWAYSUMMARYBYSHIPMODE");

                    if (dt.Rows.Count > 0)
                    {
                        gvaccountview.DataSource = dt;
                        Common.gridcolor2(gvaccountview);
                        gvsummary.DataSource = dtsumm;
                        Common.gridcolor1(gvsummary);
                    }

                }
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtsumm = new DataTable();
            gvaccountview.DataSource = dt;
            string _FROM = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
            string _To = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");
            dt = balacc.emtonthewaylistBYfromandto("emtonthewaylistBYfromandto", _FROM, _To);

            DataTable dtsummarychart = new DataTable();
            dtsummarychart = balacc.emtonthewaylistBYfromandto("emtonthewaylistBYfromandto_GRANDTOTAL", _FROM, _To);
            if (dtsummarychart.Rows.Count > 0)
            {
                LBLGRANDPCS.Text = dtsummarychart.Rows[0][0].ToString(); LBLTTLAMT.Text = dtsummarychart.Rows[0][1].ToString();
                lblnetamount.Text = dtsummarychart.Rows[0][2].ToString();
            }

            dtsumm = balacc.emtonthewaylist("EMTONTHEWAYSUMMARYBYSHIPMODE");

            if (dt.Rows.Count > 0)
            {
                gvaccountview.DataSource = dt;
                Common.gridcolor2(gvaccountview);
                gvsummary.DataSource = dtsumm;
                Common.gridcolor1(gvsummary);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bind_onthewayinvoicelist(); EMTONTHEWAYSUMMARYBYINVOICEBASE(); EMTONTHEWAYSUMMARYBYSHIPMODE();
            EMTONTHEWAYSUMMARYBYINVOICEBASE_grandtotal();
            txtinvoiceno.Text = "";
            txtpono.Text = "";
            comboBox1.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void chkverify_CheckedChanged(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtsumm = new DataTable();
            DataTable dtsumm1 = new DataTable();

            if (txtpono.Text != "")
            {
                gvaccountview.Columns.Clear();
                gvaccountview.DataSource = dt;
                dt = balacc.emtonthewaylistBYSHIPMODE("emtonthewaylistBYpono", txtpono.Text.Trim());
                dtsumm1 = balacc.emtonthewaylistBYSHIPMODE("emtonthewaylistBYinvoiceno_GRANDTOTALbypono", txtinvoiceno.Text.Trim());
                dtsumm = balacc.emtonthewaylist("EMTONTHEWAYSUMMARYBYSHIPMODE");

                if (dt.Rows.Count > 0)
                {
                    gvaccountview.DataSource = dt;
                    Common.gridcolor2(gvaccountview);
                    gvsummary.DataSource = dtsumm;
                    Common.gridcolor1(gvsummary);
                    LBLGRANDPCS.Text = dtsumm1.Rows[0][0].ToString();
                    LBLTTLAMT.Text = dtsumm1.Rows[0][1].ToString();
                    lblnetamount.Text = dtsumm1.Rows[0][2].ToString();
                }
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvaccountview.Columns.Add(btn1);
                btn1.HeaderText = "DETAILS/VIEW";
                btn1.Text = "VIEW";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;


            }

            else
            {
                gvaccountview.Columns.Clear();
                gvaccountview.DataSource = dt;
                dt = balacc.emtonthewaylistBYSHIPMODE("emtonthewaylistBYinvoiceno", txtinvoiceno.Text.Trim());
                dtsumm1 = balacc.emtonthewaylistBYSHIPMODE("emtonthewaylistBYinvoiceno_GRANDTOTAL", txtinvoiceno.Text.Trim());
                dtsumm = balacc.emtonthewaylist("EMTONTHEWAYSUMMARYBYSHIPMODE");

                if (dt.Rows.Count > 0)
                {
                    gvaccountview.DataSource = dt;
                    Common.gridcolor2(gvaccountview);
                    gvsummary.DataSource = dtsumm;
                    Common.gridcolor1(gvsummary);
                    LBLGRANDPCS.Text = dtsumm1.Rows[0][0].ToString();
                    LBLTTLAMT.Text = dtsumm1.Rows[0][1].ToString();
                    lblnetamount.Text = dtsumm1.Rows[0][2].ToString();
                }
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvaccountview.Columns.Add(btn1);
                btn1.HeaderText = "DETAILS/VIEW";
                btn1.Text = "VIEW";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;

            }
        }

        private void gvaccountview_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (chkverify.Checked == true)
            {
                if (e.ColumnIndex == gvaccountview.Columns["btnsizewiseqty"].Index && e.RowIndex >= 0)
                {

                    Int32 _emtid = 0;
                    _emtid = Convert.ToInt32(gvaccountview["STYLEORDERITEMID", e.RowIndex].Value.ToString());

                    string _stylename = string.Empty;
                    _stylename = (gvaccountview["stylename", e.RowIndex].Value.ToString());

                    string _pono = string.Empty;
                    _pono = (gvaccountview["pono", e.RowIndex].Value.ToString());

                    lblpoid.Text = (gvaccountview["POID", e.RowIndex].Value.ToString());
                    txtdeleverctn.Text = (gvaccountview["CTN", e.RowIndex].Value.ToString());
                    txtinvoiceno.Text = (gvaccountview["invoiceno", e.RowIndex].Value.ToString());
                    pnlsize.Visible = true;
                    LBLSTYLEORDERITEMID.Text = _emtid.ToString();
                    lbllinecode.Text = _stylename.Trim().ToString();
                    lblpono.Text = _pono.ToString();


                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dtcheck = new DataTable();
                    dtcheck = balacc.getsizewisedetailsbystyelorderitemidandinvoiceno1("checkdetailsexistorno", txtinvoiceno.Text.Trim(), Convert.ToInt32(LBLSTYLEORDERITEMID.Text), Convert.ToInt32(lblpoid.Text));
                    if (dtcheck.Rows.Count == 0)
                    {
                        DataTable dt = balacc.getsizewisedetailsbystyelorderitemidandinvoiceno("getsizewisedetailsbystyelorderitemidandinvoiceno", txtinvoiceno.Text.Trim(), Convert.ToInt32(lblpoid.Text));
                        gvsizebreakdownlist.DataSource = dt;
                        Common.gridcolor2(gvsizebreakdownlist);
                    }
                    else
                    {
                        MessageBox.Show("select GOODS ALREADY VERIFIED ON EMTSTOCK");
                        gvsizebreakdownlist.DataSource = null;
                    }

                    TXTGMTVALUE.Text = (gvaccountview["GMT VALUE", e.RowIndex].Value.ToString());
                    //TXTPCS.Text = (gvaccountview["QTY", e.RowIndex].Value.ToString());
                    TXTTTLPACKQTY.Text = "0";
                    //TXTDIFFERENCE.Text = "0";
                    TXTTOTALAMT.Text = (gvaccountview["TOTAL AMOUNT", e.RowIndex].Value.ToString());
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pnlsize.Visible = false;
        }

        private void btnviewreport_Click(object sender, EventArgs e)
        {

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();

            string _tallyno = string.Empty;
            string _tallydate = string.Empty;
            string _tallygbpamt = string.Empty;
            string _taillyupdatebywhom = string.Empty;
            bool _istally = false;
            string _packtype = string.Empty;

            bool _ISCTN = true;
            string _ISBOX = string.Empty;
            _ISBOX = "NO";
            _packtype = "HANGER";
            if (lblpacktype.Text.ToUpper() == "CARTON")
            {
                _packtype = "CARTON"; _ISCTN = true;
            }
            if (chkDeleverymethod.Checked == true)
            {
                _ISBOX = "YES";
            }
            //var getall = (from x in context.accountinvoicegenerateds
            //              where x.invoiceno == Convert.ToInt32(txtinvoiceno.Text)
            //              select x).ToList();
            //if (getall.Count > 0)
            //{
            //    _tallydate = getall[0].taillydatetime.Trim().ToString();
            //    _tallygbpamt = getall[0].tallyamtingbp.Trim().ToString();
            //    _tallyno = getall[0].taillyno.Trim().ToString();
            //    _taillyupdatebywhom = getall[0].taillyupdatebywhom.Trim().ToString();
            //    _istally = true;

            //}
            Int32 _Day = 0;
            Int32 _Month = 0;
            Int32 _year = 0;
            _Day = DateTime.Now.Day;
            _Month = DateTime.Now.Month;
            _year = DateTime.Now.Year;
            string _Date = string.Empty;
            _Date = _Day.ToString() + _Month.ToString() + _year.ToString();


            foreach (DataGridViewRow dr in gvsizebreakdownlist.Rows)
            {
                Int32 _totalpackqty = 0;
                Int32 _perpackqty = 0;
                Int32 _ratioqty = 0;

                App_Code.emtitemliststockdetail ITEM = new garment_erp2.App_Code.emtitemliststockdetail()
                {
                    datetime = DateTime.Now,
                    emtid = 0,
                    inseam = dr.Cells["inseam"].Value.ToString(),
                    isactive = true,
                    invoiceno = _Date.ToString(), //Common.Validate_Date(DateTime.Now.ToString("dd/MMM/yyyy")),  //txtinvoiceno.Text.Trim(),
                    waist = dr.Cells["waist"].Value.ToString(),
                    balsizeqty = Convert.ToInt32(dr.Cells["qty"].Value.ToString()),
                    partywisecuttingid = Convert.ToInt32(dr.Cells["partycuttingid"].Value.ToString()),
                    regid = Common.UserID,
                    size = dr.Cells["size"].Value.ToString(),
                    sizeqty = Convert.ToInt32(dr.Cells["qty"].Value.ToString()),
                    wid = 0,
                    pono = dr.Cells["pono"].Value.ToString(),
                    noofpackqty = Convert.ToInt32(TXTTTLPACKQTY.Text),
                    perpackqty = Convert.ToInt32(txtperpack.Text),
                    ratioqty = 0,
                    emtindate = Convert.ToDateTime(dtpemtdate.Text.Trim()),
                    invoiceqty = Convert.ToInt32(dr.Cells["Delever_QTY"].Value.ToString()),
                    invoicepackqty = Convert.ToInt32(TXTTTLPACKQTY.Text),
                    invoicedifferentvalue = 0,
                    accountverification = "",
                    accountverficationremark = TXTDIFFREMAR.Text.Trim(),
                    color = dr.Cells["color"].Value.ToString(),
                    stylename = lbllinecode.Text.Trim(),
                    INVOICENO1 = 0, //Convert.ToInt32(txtinvoiceno.Text.Trim()),
                    isemt = true,
                    styleorderitemid = Convert.ToInt32(LBLSTYLEORDERITEMID.Text.Trim()),
                    verficationbywhom = Common.Username1,
                    verificationdatetime = DateTime.Now,
                    poid = Convert.ToInt32(dr.Cells["poid"].Value.ToString()),
                    //istallyposted = _istally,
                    //taillydatetime = _tallydate,
                    //taillyno = _tallyno,
                    //tallyamtingbp = _tallygbpamt,
                    //taillyupdatebywhom = _taillyupdatebywhom,
                    serviceproviderid = 0,
                    totalctn = Convert.ToInt32(dr.Cells["BOX"].Value.ToString()),
                    isBox = _ISBOX,
                };
                context.emtitemliststockdetails.InsertOnSubmit(ITEM);
                context.SubmitChanges();

            }


            ////
            dt = new DataTable();
            dt1 = new DataTable();
            dt2 = new DataTable();
            balmaster = new BAL_MASTERCHART();

            context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.emtstockdetail stock = new garment_erp2.App_Code.emtstockdetail()
            {
                datetime = DateTime.Now,
                emaildetails = TXTDIFFREMAR.Text.Trim(),
                hitid = Convert.ToInt32(0),
                isactive = true,
                regid = Common.UserID,
                status = "CLOSED",
                unitpackqty = Convert.ToInt32(txtperpack.Text.Trim()),

                totalqty = 0,
                stylename = lbllinecode.Text.Trim(),
                markerid = Convert.ToInt32(0),
                issuedqty = 0,
                totalcarton = 0,
                taskid_in = 1,
                taskid_out = 2,
                taskstoregechart = 3,
                emtdate = Convert.ToDateTime(dtpemtdate.Text.Trim()).ToString("dd/MMM/yyyy"),
                invoicenumber = txtinvoiceno.Text.Trim(),
                gmtvalue = Convert.ToDecimal(TXTGMTVALUE.Text.Trim()),
                totalpackqty = Convert.ToInt32(TXTTTLPACKQTY.Text),
                deleverydanno = TXTDELEVERYDANNO.Text.Trim(),
                isinandoutchargepaid = false,
                servicechargeid = 0,
                isctn = _ISCTN,
            };
            context.emtstockdetails.InsertOnSubmit(stock);
            context.SubmitChanges();
            if (stock.emtid > 0)
            {
                dt = balmaster.updateemtitemlist("updateemtitemlist", stock.emtid, Common.UserID);
                dt1 = balmaster.updateemtitemlist("getemtitemlist", stock.emtid, Common.UserID);

                //dt1 = balmaster.UpdateCRTNBYINVOICEANDPOID("UpdateCRTNBYINVOICEANDPOID", Convert.ToInt32(txtinvoiceno.Text.Trim()), Convert.ToInt32(lblpoid.Text.Trim()));
                //UpdateCRTNBYINVOICEANDPOID1DIRECTSHIPED
                dt1 = balmaster.UpdateCRTNBYINVOICEANDPOID1DIRECTSHIPED("UpdateCRTNBYINVOICEANDPOID1DIRECTSHIPED", Convert.ToInt32(lblpoid.Text.Trim()), _Date.ToString());

                if (dt1.Rows.Count > 0)
                {
                    //updatetotalqtybyemtid
                    dt2 = balmaster.updatetotalqtybyemtid("updatetotalqtybyemtid", stock.emtid, Common.UserID, Convert.ToInt32(dt1.Rows[0][0].ToString()));
                }
            }
            MessageBox.Show("DATA ENTERED SUCCESSFULLY..!");
            pnlsize.Visible = false;
            gvsizebreakdownlist.DataSource = null;
            //dataGridView1.DataSource = null;


            //Week Create "


            dt = new DataTable();
            dt1 = new DataTable();

            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            dt = new DataTable();


            Int32 _MONTHNUMBER = Convert.ToDateTime((dtpemtdate.Text.Trim())).Month;
            Int32 _Year = Convert.ToDateTime((dtpemtdate.Text.Trim())).Year;


            dt = balacc.getfirstandlastdatebymonth("getfirstandlastdatebymonth", _MONTHNUMBER, _Year);
            DataTable dtcnt = new DataTable();
            dtcnt = balacc.BALANCEPAYMENTDETAILS("GETCOUNTER");

            for (int j1 = 0; j1 < dt.Rows.Count; j1++)
            {
                string _from = Convert.ToDateTime(dt.Rows[j1][0].ToString()).ToString("dd/MMM/yyyy");
                string _to = Convert.ToDateTime(dt.Rows[j1][1].ToString()).ToString("dd/MMM/yyyy");

                string _xyz = "[ " + _from + "TO" + _to + " ]";
                dt1 = balacc.BALSTOCKREPORTbyemtdate("INANDOUTCHARGESBYFROMANDTO", _from, _to);


                for (int j = 0; j < dt1.Rows.Count; j++)
                {
                    Int32 _emtid = Convert.ToInt32(dt1.Rows[j]["emtid"].ToString());
                    balacc.updatewknobyemtid("updatewknobyemtid", _emtid, _xyz, Convert.ToInt32(dtcnt.Rows[0][0].ToString()));
                }
            }


        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.accountinvoicegenerateds
                          where x.invoiceno == Convert.ToInt32(txtinvoiceno.Text)
                          select x).ToList();
            foreach (App_Code.accountinvoicegenerated acc in getall)
            {
                acc.isdeleverwarehouse = true;
                context.SubmitChanges();
            }
        }

        private void chktally_CheckedChanged(object sender, EventArgs e)
        {
            if (chktally.Checked == true)
            {
                panel6.Visible = true;
                panel6.Enabled = true;
                txttallyamtgbp.Text = ""; txttallyno.Text = "";
                txttallyno.TabIndex = 1;
                dtptaillydate.TabIndex = 2; btnupdatetailly.TabIndex = 3;

            }
            else if (chktally.Checked == false)
            {
                panel6.Visible = false;
                panel6.Enabled = false;
            }
        }

        private void btnupdatetailly_Click(object sender, EventArgs e)
        {

            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            if (txttallyno.Text == "") { txttallyno.Text = "0"; }
            if (txttallyno.Text != "0")
            {
                dt = balacc.taillyupdatebymontherinvoice("taillyupdatebymontherinvoice1", Convert.ToDateTime(dtptaillydate.Text.Trim()).ToString("dd/MMM/yyyy"), txttallyno.Text.Trim(), Common.Username1, txtinvoiceno.Text.Trim(), txttallyamtgbp.Text.Trim());

                DataTable dtsumm = new DataTable();
                DataTable dtsumm1 = new DataTable();
                gvaccountview.DataSource = dt;
                dt = balacc.emtonthewaylistBYSHIPMODE("emtonthewaylistBYinvoiceno", txtinvoiceno.Text.Trim());
                dtsumm1 = balacc.emtonthewaylistBYSHIPMODE("emtonthewaylistBYinvoiceno_GRANDTOTAL", txtinvoiceno.Text.Trim());
                dtsumm = balacc.emtonthewaylist("EMTONTHEWAYSUMMARYBYSHIPMODE");

                if (dt.Rows.Count > 0)
                {
                    gvaccountview.DataSource = dt;
                    Common.gridcolor2(gvaccountview);
                    gvsummary.DataSource = dtsumm;
                    Common.gridcolor1(gvsummary);
                    LBLGRANDPCS.Text = dtsumm1.Rows[0][0].ToString();
                    LBLTTLAMT.Text = dtsumm1.Rows[0][1].ToString();
                    lblnetamount.Text = dtsumm1.Rows[0][2].ToString();
                }

                chktally.Checked = false;

            }
            else
            {
                MessageBox.Show("BLANK TALLY NO NOT ALLOWED...!"); txttallyno.Focus();
            }
        }

        private void TXTDELEVERYDANNO_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvaccountview_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
