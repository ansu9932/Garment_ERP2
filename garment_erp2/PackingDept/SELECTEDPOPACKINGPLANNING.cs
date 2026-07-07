using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PackingDept
{

    public partial class SELECTEDPOPACKINGPLANNING : Form
    {
        List<string> ls = new List<string>();
        List<string> ls1 = new List<string>();
        List<string> lsratio = new List<string>();
        Int32 _startincartno1 = 0;
        Int32 _endingcartno1 = 0;
        Int32 _tsize = 0;
        Int32 _tsizeqty = 0;
        Int32 _tcrtn = 0;
        Int32 _eachsizeqty = 0;
        Int32 _unibox = 0;
        Int32 _csizeqty = 0;
        DataTable dtplpklist = new DataTable();
        DataTable dtfnlpklist = new DataTable();
        DataTable readytoshipqtyexporttoexcel = new DataTable();


        public Int32 _POID = 0;
        public Int32 _Mid = 0;
        public string _BuyerStyelno = string.Empty;
        public string _BuyerOrdno = string.Empty;
        public string _PONO = string.Empty;
        public string _Color = string.Empty;
        public SELECTEDPOPACKINGPLANNING()
        {
            InitializeComponent();
        }
        private void GETSUMMARYPOPACKED()
        {
            BAL_booking bal = new BAL_booking();
            DataTable summarypackinglist = new DataTable();
            gvfinalpksummary.DataSource = summarypackinglist;
            summarypackinglist = bal.packinglistplannedsummary("packinglistplannedsummary", txtpo_marker.Text.Trim());

            gvfinalpksummary.DataSource = summarypackinglist;
            Common.gridcolor2(gvfinalpksummary);
            gvfinalpksummary.Columns[0].Width = 50;
            gvfinalpksummary.Columns[1].Width = 50;
            gvfinalpksummary.Columns[2].Width = 50;
            gvfinalpksummary.Columns[3].Width = 50;
            gvfinalpksummary.Columns[4].Width = 50;
            gvfinalpksummary.Columns[5].Width = 50;


        }
        private void SELECTEDPOPACKINGPLANNING_Load(object sender, EventArgs e)
        {
            txtpo_marker.Text = _PONO.Trim();
            lblpoid.Text = _POID.ToString();
            TXTBUYERORDERNO.Text = _BuyerOrdno.ToString();
            TXTBUYERSTYLENO.Text = _BuyerStyelno.ToString();
            TXTCOLOR.Text = _Color.ToString();
            lblmarkerid.Text = _Mid.ToString();
            GETSUMMARYPOPACKED();
            gettableformatesize_SENDINGMAIL();
            livepacking();
            this.WindowState = FormWindowState.Maximized;

        }
        public void livepacking()
        {
            gvlivepklist.DataSource = null;
            gvlivepklist.Columns.Clear();
            gvlivepklist.Rows.Clear();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.livepackinggoodslist("livepackinggoodslist", Convert.ToInt32(lblmarkerid.Text), txtpo_marker.Text.Trim(), TXTCOLOR.Text.Trim().ToUpper(), Convert.ToInt32(lblpoid.Text));
            gvlivepklist.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                //LBLPLANNEDQTY.Text = dtsum.Rows[0][0].ToString();
                gvlivepklist.DataSource = dt;
                //gvlivepklist.Columns["pkid"].Visible = false;
                gvlivepklist.Columns["pkitemid"].Visible = false;
                gvlivepklist.Columns[0].Width = 30;
                gvlivepklist.Columns[1].Width = 30;
                gvlivepklist.Columns[2].Width = 50;
                gvlivepklist.Columns[3].Width = 50;
                gvlivepklist.Columns[4].Width = 50;
                gvlivepklist.Columns[5].Width = 50;
                gvlivepklist.Columns[6].Width = 50;
                gvlivepklist.Columns[7].Width = 50;

                Common.gridcolor1(gvlivepklist);


            }

            //livepackinggoodslist_LIVEPKD
        }
        public void gettableformatesize_SENDINGMAIL()
        {
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dtwaist = new DataTable();
            Int32 _hid = 0;
            dtwaist = null;
            //GETPODETAILSDELEVERWISE
            int i = 0;
            _hid = Convert.ToInt32(lblmarkerid.Text);
            //lblmarkerid.Text = dr1.Cells["markerid"].Value.ToString();
            //lblasoshitid.Text = _hid.ToString();
            //lblcolorname.Text = dr1.Cells["COLOR"].Value.ToString();
            //LBLHITID.Text = lblasoshitid.Text;
            //LBL_HITID.Text = (dr1.Cells["HITID"].Value).ToString();

            dtwaist = bal.GETPACKINGLISTbyhitid("getwaisthitwiseanddeleverywise", _hid);
            if (dtwaist.Rows.Count > 0)
            {

                dc1 = new DataColumn("SIZE", typeof(string));

                dt.Columns.Add(dc1);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);

                gvsizewiseqtydeleverwise.DataSource = dt;

                Common.gridcolor2(gvsizewiseqtydeleverwise);

                //END OF WAIST DISPLAYED



                DataTable inseamwise = new DataTable();
                inseamwise = bal.GETPACKINGLISTbyhitid("getinseamhitwiseanddeleverywise", _hid);

                if (inseamwise.Rows.Count > 0)
                {
                    string _waist = string.Empty;
                    string _inseam = string.Empty;
                    string _size1 = string.Empty;
                    for (int k = 0; k < inseamwise.Rows.Count; k++)
                    {

                        DataTable inseamwiseqty1 = new DataTable();
                        inseamwiseqty1 = bal.GETPACKINGLISTbyhitidandinseam1("getinseamwisetotalqty1", _hid, inseamwise.Rows[k]["inseam"].ToString(), txtpo_marker.Text.Trim(), TXTCOLOR.Text.Trim());
                        Int32 _sum = 0;

                        if (inseamwiseqty1.Rows.Count > 0)
                        {
                            DataRow dr = dt.NewRow();
                            dr[0] = inseamwise.Rows[k]["inseam"].ToString();

                            int m1 = 1;
                            for (m1 = 1; m1 <= inseamwiseqty1.Rows.Count; m1++)
                            {

                                int mx = 0;
                                mx = gvsizewiseqtydeleverwise.Columns[inseamwiseqty1.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                dr[mx] = inseamwiseqty1.Rows[m1 - 1]["totalbalfinalqty"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(inseamwiseqty1.Rows[m1 - 1]["totalbalfinalqty"].ToString());
                            }
                            dr["TOTAL"] = _sum;
                            dt.Rows.Add(dr);


                        }

                    }
                }
            }
            gvsizewiseqtydeleverwise.DataSource = dt;
            for (int ks = 0; ks < gvsizewiseqtydeleverwise.Columns.Count - 1; ks++)
            {
                gvsizewiseqtydeleverwise.Columns[ks].Width = 50;
            }

            Common.gridcolor2(gvsizewiseqtydeleverwise);
            //gettableformatesize_SENDINGMAIL_finalcuttingreport();
        }

        private void CHKREQUIREDCREATEPLANNING_CheckedChanged(object sender, EventArgs e)
        {
            if (TXTUNITBOX.Text != "")
            {
                if (CHKREQUIREDCREATEPLANNING.Checked == true)
                {
                    GetEventbase();
                }
            }
            else { MessageBox.Show("Please Mention Pcs Per Pack Type"); }

        }

        private void GetEventbase()
        {
            if (CHKREQUIREDCREATEPLANNING.Checked == true)
            {


                pnlCreatePln.Visible = true;


                if (rbtAscendingOrder.Checked == true)
                {
                    GetsizewiselistbyponoandmarkeridandcolorASCBaseOnOrderqty();
                }
                if (rbtinseamasc.Checked == true)
                {
                    GetsizewiselistbyponoandmarkeridandcolorDesc();
                }



                if (rbtRoundSizePKL.Checked == true)
                {
                    btnratio.Enabled = true;

                    if (rbtordqty.Checked == true)
                    {

                        foreach (DataGridViewRow dr in GVCreatePLanning.Rows)
                        {
                            dr.Cells["TTLCTN"].Value = Convert.ToString(Convert.ToInt32(dr.Cells["ORDQTY"].Value.ToString()) / (Convert.ToInt32(TXTUNITBOX.Text.Trim())));

                            Int32 _TTLQTY = ((Convert.ToInt32(TXTUNITBOX.Text.Trim())) * (Convert.ToInt32(dr.Cells["TTLCTN"].Value.ToString())));

                            dr.Cells["BALQTY"].Value = Convert.ToString(Convert.ToInt32(dr.Cells["ORDQTY"].Value.ToString()) - _TTLQTY);

                            dr.Cells["TTLQTY"].Value = Convert.ToString(_TTLQTY);
                        }

                    }
                    if (rbtcuttingqty.Checked == true)
                    {

                        foreach (DataGridViewRow dr in GVCreatePLanning.Rows)
                        {
                            dr.Cells["TTLCTN"].Value = Convert.ToString(Convert.ToInt32(dr.Cells["CUTQTY"].Value.ToString()) / (Convert.ToInt32(TXTUNITBOX.Text.Trim())));

                            Int32 _TTLQTY = ((Convert.ToInt32(TXTUNITBOX.Text.Trim())) * (Convert.ToInt32(dr.Cells["TTLCTN"].Value.ToString())));

                            dr.Cells["BALQTY"].Value = Convert.ToString(Convert.ToInt32(dr.Cells["CUTQTY"].Value.ToString()) - _TTLQTY);

                            dr.Cells["TTLQTY"].Value = Convert.ToString(_TTLQTY);
                        }


                    }
                }
            }
            else if (CHKREQUIREDCREATEPLANNING.Checked == false) { pnlCreatePln.Visible = false; }
        }

        private void GetsizewiselistbyponoandmarkeridandcolorASCBaseOnOrderqty()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null; GVCreatePLanning.DataSource = dt;
            //GETPODETAILSDELEVERWISE
            if (chkLandmarkFormate.Checked == true)
            {
                dt = bal.LandmarkPlanningbypono("LandmarkPlanningbypono",Convert.ToInt32(lblpoid.Text));
                if (dt.Rows.Count > 0)
                {
                    GVCreatePLanning.DataSource = dt;
                    Common.gridcolor2(GVCreatePLanning);
                    GVCreatePLanning.Columns["PARTYCUTTINGID"].Visible = false;

                }
            }
            else
            {
                dt = bal.GetsizewiselistbyponoandmarkeridandcolorASCBaseOnOrderqty("GetsizewiselistbyponoandmarkeridandcolorASC", txtpo_marker.Text.Trim(), TXTCOLOR.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    GVCreatePLanning.DataSource = dt;
                    Common.gridcolor2(GVCreatePLanning);
                    GVCreatePLanning.Columns["PARTYCUTTINGID"].Visible = false;

                }
            }
        }
        private void GetsizewiselistbyponoandmarkeridandcolorDesc()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null; GVCreatePLanning.DataSource = dt;
            //GETPODETAILSDELEVERWISE

            dt = bal.GetsizewiselistbyponoandmarkeridandcolorASCBaseOnOrderqty("GetsizewiselistbyponoandmarkeridandcolorDesc", txtpo_marker.Text.Trim(), TXTCOLOR.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                GVCreatePLanning.DataSource = dt;
                Common.gridcolor2(GVCreatePLanning);
                GVCreatePLanning.Columns["PARTYCUTTINGID"].Visible = false;
                GVCreatePLanning.Columns["SIZEID"].Visible = false;

            }
        }

        private void GVCreatePLanning_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void rbtRoundSizePKL_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtRoundSizePKL.Checked == true)
            {
                btnratio.Enabled = true;

                if (rbtordqty.Checked == true)
                {

                    foreach (DataGridViewRow dr in GVCreatePLanning.Rows)
                    {
                        dr.Cells["TTLCTN"].Value = Convert.ToString(Convert.ToInt32(dr.Cells["ORDQTY"].Value.ToString()) / (Convert.ToInt32(TXTUNITBOX.Text.Trim())));

                        Int32 _TTLQTY = ((Convert.ToInt32(TXTUNITBOX.Text.Trim())) * (Convert.ToInt32(dr.Cells["TTLCTN"].Value.ToString())));

                        dr.Cells["BALQTY"].Value = Convert.ToString(Convert.ToInt32(dr.Cells["ORDQTY"].Value.ToString()) - _TTLQTY);

                        dr.Cells["TTLQTY"].Value = Convert.ToString(_TTLQTY);
                    }

                }
                if (rbtcuttingqty.Checked == true)
                {

                    foreach (DataGridViewRow dr in GVCreatePLanning.Rows)
                    {
                        dr.Cells["TTLCTN"].Value = Convert.ToString(Convert.ToInt32(dr.Cells["CUTQTY"].Value.ToString()) / (Convert.ToInt32(TXTUNITBOX.Text.Trim())));

                        Int32 _TTLQTY = ((Convert.ToInt32(TXTUNITBOX.Text.Trim())) * (Convert.ToInt32(dr.Cells["TTLCTN"].Value.ToString())));

                        dr.Cells["BALQTY"].Value = Convert.ToString(Convert.ToInt32(dr.Cells["CUTQTY"].Value.ToString()) - _TTLQTY);

                        dr.Cells["TTLQTY"].Value = Convert.ToString(_TTLQTY);
                    }


                }
            }
        }

        private void rbtsingle_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtordqty_CheckedChanged(object sender, EventArgs e)
        {
            GetEventbase();
        }

        private void rbtcuttingqty_CheckedChanged(object sender, EventArgs e)
        {
            GetEventbase();
        }

        private void rbtAscendingOrder_CheckedChanged(object sender, EventArgs e)
        {
            GetEventbase();
        }

        private void rbtinseamasc_CheckedChanged(object sender, EventArgs e)
        {
            GetEventbase();
        }

        private void TXTUNITBOX_TextChanged(object sender, EventArgs e)
        {
            GetEventbase();
        }
        private void getcartnolatest()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            //if (chkcontinue.Checked == true)
            //{
            //    dt = bal.getcartno_containue("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text));
            //}
            //else
            //{
            //    dt = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));
            //}

            dt = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));

            if (dt.Rows.Count > 0)
            {
                //lbllastcartno.Text = dt.Rows[0]["cartonto"].ToString();
                _endingcartno1 = Convert.ToInt32(dt.Rows[0]["cartonto"].ToString());
                _startincartno1 = Convert.ToInt32(dt.Rows[0]["cartonto"].ToString());

            }
            else
            {
                _endingcartno1 = 0; _startincartno1 = 0;
            }

        }
        private void btnratio_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            string _pktype = string.Empty;
            if (rbtmixpacking.Checked == true)
            {
                Int32 _CRTN = 0;
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;

                getcartnolatest();
                //if (chkcontinue.Checked == true)
                //{
                //    dt = bal.getcartno_containue("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text));
                //}
                //else
                //{
                //    dt = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));
                //}

                dt = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    _CRTN = Convert.ToInt32(dt.Rows[0]["cartonto"].ToString()); ;
                }

                foreach (DataGridViewRow dr in GVCreatePLanning.SelectedRows)
                {
                    string _size = dr.Cells["size"].Value.ToString();

                    Int32 _balqty = 0;
                    string _cartondigit = string.Empty;

                    Int32 _partycuttingid = Convert.ToInt32(Convert.ToInt32(dr.Cells["PARTYCUTTINGID"].Value.ToString()));

                    _balqty = (Convert.ToInt32(dr.Cells["ORDQTY"].Value.ToString()));
                    if (rbtcuttingqty.Checked == true)
                    {
                        _balqty = (Convert.ToInt32(dr.Cells["cutqty"].Value.ToString()));
                    }

                    App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                    {
                        cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                        size = _size.Trim(),
                        tempshiftqty = Convert.ToInt32(_balqty),
                        unitperbox = _balqty,
                        cartonfrom = _CRTN + 1,
                        cartonto = _CRTN + 1,
                        packtype = _pktype,
                        partycuttingid = _partycuttingid,
                        invoiceno = null,
                        waist = dr.Cells["waist"].Value.ToString(),
                        inseam = dr.Cells["inseam"].Value.ToString(),
                        //balancepackqty = _balqty,
                        hitid = Convert.ToInt32(lblmarkerid.Text),
                        pono = Convert.ToInt32(txtpo_marker.Text),
                        poid = Convert.ToInt32(lblpoid.Text),
                        markerid = Convert.ToInt32(lblmarkerid.Text),
                        actualshiftqty = 0,
                        cartondigit = _CRTN.ToString(),
                        //PACKID = txtpackidauto.Text.Trim().ToUpper(),
                        //PACKBARCODE = txtbarcodenumber.Text.Trim(),
                        //packingwaytype = txtwarehousename.Text.ToUpper(),

                    };

                    context.packingitemlists.InsertOnSubmit(pk);
                    context.SubmitChanges();

                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                    {
                        isactive = true,
                        number = _CRTN + 1,
                        pkitemid = pk.pkitemid,
                        status = "PACKING PROCESS",
                        qty = Convert.ToInt32(_balqty),
                        PACKTYPE = _pktype.ToUpper(),
                        mergekey = 0,
                        poid = Convert.ToInt32(lblpoid.Text),
                        datetime = DateTime.Now,
                        grossweight = decimal.Zero,
                        partycuttingid = Convert.ToInt32(Convert.ToInt32(dr.Cells["PARTYCUTTINGID"].Value.ToString())),
                        invoiceno = 0,
                        isinvoicegenerated = false,
                        ISSCANNING = "NO",
                        locationid = 0,
                        mdanumber = "-",
                        shipmode = "-",
                        SHADNUMBER = "-",
                        PKKID = 0,
                        isloading = false,
                        loadingbarcode = "",
                    };
                    context.packingitemlistnumbers.InsertOnSubmit(n);
                    context.SubmitChanges();


                    if (rbtcuttingqty.Checked == true)
                    {
                        var update = (from x in context.partywisecuttingdetails
                                      where x.partycuttingid == Convert.ToInt32(Convert.ToInt32(dr.Cells["PARTYCUTTINGID"].Value.ToString()))
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pk1 in update)
                            {
                                pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(dr.Cells["cutqty"].Value.ToString());
                                context.SubmitChanges();
                            }
                        }

                    }

                    if (rbtordqty.Checked == true)
                    {
                        var update = (from x in context.partywisecuttingdetails
                                      where x.partycuttingid == Convert.ToInt32(Convert.ToInt32(dr.Cells["PARTYCUTTINGID"].Value.ToString()))
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pk1 in update)
                            {
                                pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(dr.Cells["ORDQTY"].Value.ToString());
                                context.SubmitChanges();
                            }
                        }
                        var update1 = (from x in context.hitwisesizechartdetails
                                       where x.sizeid == Convert.ToInt32(Convert.ToInt32(dr.Cells["SIZEID"].Value.ToString()))
                                       select x).ToList();
                        if (update1.Count() > 0)
                        {
                            foreach (App_Code.hitwisesizechartdetail pk11 in update1)
                            {
                                pk11.balanceqty = pk11.balanceqty - Convert.ToInt32(dr.Cells["ORDQTY"].Value.ToString());
                                context.SubmitChanges();
                            }
                        }
                    }
                }
                MessageBox.Show("SELECTED PO PACKING PLANNING SUCCESSFULLY...!");



            }
            if (rbtRoundSizePKL.Checked == true)
            {
                this.Enabled = false;
                int _CRTN = 0;

                int i = 0;

                if (rbtcarton.Checked == true) { _pktype = rbtcarton.Text.Trim(); }
                if (rbthanging.Checked == true) { _pktype = rbtcarton.Text.Trim(); }

                foreach (DataGridViewRow dr in GVCreatePLanning.Rows)
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;

                    dt = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));
                    getcartnolatest();
                    //if (chkcontinue.Checked == true)
                    //{
                    //  dt = bal.getcartno_containue("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text));
                    //}
                    //else
                    //{

                    dt = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));
                    //}

                    if (dt.Rows.Count > 0)
                    {
                        _CRTN = Convert.ToInt32(dt.Rows[0]["cartonto"].ToString());
                    }
                    else { _CRTN = 0; }

                    for (i = 1; i <= Convert.ToInt32(dr.Cells["TTLCTN"].Value.ToString()); i++)
                    {
                        string _size = dr.Cells["size"].Value.ToString();

                        Int32 _balqty = 0;

                        string _cartondigit = string.Empty;

                        Int32 _partycuttingid = Convert.ToInt32(Convert.ToInt32(dr.Cells["PARTYCUTTINGID"].Value.ToString()));


                        _balqty = Convert.ToInt32(TXTUNITBOX.Text.Trim());
                        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                        {
                            cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                            size = _size.Trim(),
                            tempshiftqty = Convert.ToInt32(_balqty),
                            unitperbox = _balqty,
                            cartonfrom = _CRTN + i,
                            cartonto = _CRTN + i,
                            packtype = _pktype,
                            partycuttingid = _partycuttingid,
                            invoiceno = null,
                            waist = dr.Cells["waist"].Value.ToString(),
                            inseam = dr.Cells["inseam"].Value.ToString(),
                            //balancepackqty = _balqty,
                            hitid = Convert.ToInt32(lblmarkerid.Text),
                            pono = Convert.ToInt32(txtpo_marker.Text),
                            poid = Convert.ToInt32(lblpoid.Text),
                            markerid = Convert.ToInt32(lblmarkerid.Text),
                            actualshiftqty = 0,
                            cartondigit = _CRTN.ToString(),
                            //PACKID = txtpackidauto.Text.Trim().ToUpper(),
                            //PACKBARCODE = txtbarcodenumber.Text.Trim(),
                            //packingwaytype = txtwarehousename.Text.ToUpper(),

                        };

                        context.packingitemlists.InsertOnSubmit(pk);
                        context.SubmitChanges();

                        App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                        {
                            isactive = true,
                            number = _CRTN + i,
                            pkitemid = pk.pkitemid,
                            status = "PACKING PROCESS",
                            qty = Convert.ToInt32(_balqty),
                            PACKTYPE = _pktype.ToUpper(),
                            mergekey = 0,
                            poid = Convert.ToInt32(lblpoid.Text),
                            datetime = DateTime.Now,
                            grossweight = decimal.Zero,
                            partycuttingid = Convert.ToInt32(Convert.ToInt32(dr.Cells["PARTYCUTTINGID"].Value.ToString())),
                            invoiceno = 0,
                            isinvoicegenerated = false,
                            ISSCANNING = "NO",
                            locationid = 0,
                            mdanumber = "-",
                            shipmode = "-",
                            SHADNUMBER = "-",
                            PKKID = 0,

                        };
                        context.packingitemlistnumbers.InsertOnSubmit(n);
                        context.SubmitChanges();
                    }

                    var update = (from x in context.partywisecuttingdetails
                                  where x.partycuttingid == Convert.ToInt32(Convert.ToInt32(dr.Cells["PARTYCUTTINGID"].Value.ToString()))
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.partywisecuttingdetail pk1 in update)
                        {
                            pk1.totalbalfinalqty = Convert.ToInt32(dr.Cells["BALQTY"].Value.ToString());
                            context.SubmitChanges();
                        }
                    }
                    if (rbtordqty.Checked == true)
                    {
                        var update1 = (from x in context.hitwisesizechartdetails
                                       where x.sizeid == Convert.ToInt32(Convert.ToInt32(dr.Cells["SIZEID"].Value.ToString()))
                                       select x).ToList();
                        if (update1.Count() > 0)
                        {
                            foreach (App_Code.hitwisesizechartdetail pk11 in update1)
                            {
                                pk11.balanceqty = Convert.ToInt32(dr.Cells["BALQTY"].Value.ToString());
                                context.SubmitChanges();
                            }
                        }
                    }
                }
                MessageBox.Show("SELECTED PO PACKING PLANNING SUCCESSFULLY...!");

            }

            bal_add_accountinvoice balACC = new bal_add_accountinvoice();
            balACC.finalpackinglist1("updatepostatus_PACKINGPROCESS", Convert.ToInt32(lblpoid.Text.Trim()));

            gettableformatesize_SENDINGMAIL();
            GetEventbase();
            GETSUMMARYPOPACKED(); livepacking();
            this.Enabled = true;

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rbtmixpacking_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void gvlivepklist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnPlanning_Click(object sender, EventArgs e)
        {
            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "CARD BOARD PRINT?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();


                dtreport = bal.cardboard1("cardboard", Convert.ToInt32(lblpoid.Text));
                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PACKING LIST";
                    this.Enabled = true;

                    rptViewer r = new rptViewer();
                    r.View_Report_PONO("CARDBOARDPACKINGLIST", "", dtreport, "L");
                    r.Show();


                }

                this.Text = "PACKING LIST";
                this.Enabled = true;

            }
        }

        private void chkLandmarkFormate_CheckedChanged(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.BindLocationbyPoid("BindLocationbyPoid", Convert.ToInt32(lblpoid.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                ddllocation.Visible = true;
                ddllocation.DataSource = dt;
                ddllocation.DisplayMember = "locationname";
                ddllocation.ValueMember = "locationid";
            }
        }

        private void btnSearchLocationwisesizeqty_Click(object sender, EventArgs e)
        {

        }

        private void ddllocation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
