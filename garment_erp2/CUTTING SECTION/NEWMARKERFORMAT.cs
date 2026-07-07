using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Net.Mail;
using System.Net;
using System.Configuration;
using garment_erp2.App_Code;



namespace garment_erp2.CUTTING_SECTION
{
    public partial class NEWMARKERFORMAT : Form
    {
        List<string> ls = new List<string>();
        List<string> ls1 = new List<string>();
        List<string> lsratio = new List<string>();
        DataTable sendingmaildt = new DataTable();
        DataTable dsmainprint = new DataTable();
        string _pono = string.Empty;
        Int32 _LAYNO = 0;
        DataTable final = new DataTable();
        public Int32 _mid = 0;
        public NEWMARKERFORMAT()
        {
            InitializeComponent();
        }

        private void TXTRATIONO9_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtnoofsize_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Int32 _noofsize = 0;
                _noofsize = Convert.ToInt32(txtnoofsize.Text);
                TXTSIZENO1.Visible = false;
                TXTSIZENO2.Visible = false;
                TXTSIZENO3.Visible = false;
                TXTSIZENO4.Visible = false;
                TXTSIZENO5.Visible = false;
                TXTSIZENO6.Visible = false;
                TXTSIZENO7.Visible = false;
                TXTSIZENO8.Visible = false;
                TXTSIZENO9.Visible = false;
                TXTSIZENO10.Visible = false;
                TXTSIZENO11.Visible = false;

                TXTRATIONO1.Visible = false;
                TXTRATIONO2.Visible = false;
                TXTRATIONO3.Visible = false;
                TXTRATIONO4.Visible = false;
                TXTRATIONO5.Visible = false;
                TXTRATIONO6.Visible = false;
                TXTRATIONO7.Visible = false;
                TXTRATIONO8.Visible = false;
                TXTRATIONO9.Visible = false;
                TXTRATIONO10.Visible = false;
                TXTRATIONO11.Visible = false;

                switch (_noofsize)
                {
                    case 1:
                        TXTSIZENO1.Visible = true;
                        TXTRATIONO1.Visible = true;
                        break;
                    case 2:
                        TXTSIZENO1.Visible = true;
                        TXTSIZENO2.Visible = true;
                        TXTRATIONO1.Visible = true;
                        TXTRATIONO2.Visible = true;

                        break;
                    case 3:
                        TXTSIZENO1.Visible = true;
                        TXTSIZENO2.Visible = true;
                        TXTSIZENO3.Visible = true;
                        TXTRATIONO1.Visible = true;
                        TXTRATIONO2.Visible = true;
                        TXTRATIONO3.Visible = true;

                        break;
                    case 4:
                        TXTSIZENO1.Visible = true;
                        TXTSIZENO2.Visible = true;
                        TXTSIZENO3.Visible = true;
                        TXTSIZENO4.Visible = true;

                        TXTRATIONO1.Visible = true;
                        TXTRATIONO2.Visible = true;
                        TXTRATIONO3.Visible = true;
                        TXTRATIONO4.Visible = true;


                        break;
                    case 5:
                        TXTSIZENO1.Visible = true;
                        TXTSIZENO2.Visible = true;
                        TXTSIZENO3.Visible = true;
                        TXTSIZENO4.Visible = true;
                        TXTSIZENO5.Visible = true;

                        TXTRATIONO1.Visible = true;
                        TXTRATIONO2.Visible = true;
                        TXTRATIONO3.Visible = true;
                        TXTRATIONO4.Visible = true;
                        TXTRATIONO5.Visible = true;

                        break;
                    case 6:
                        TXTSIZENO1.Visible = true;
                        TXTSIZENO2.Visible = true;
                        TXTSIZENO3.Visible = true;
                        TXTSIZENO4.Visible = true;
                        TXTSIZENO5.Visible = true;
                        TXTSIZENO6.Visible = true;


                        TXTRATIONO1.Visible = true;
                        TXTRATIONO2.Visible = true;
                        TXTRATIONO3.Visible = true;
                        TXTRATIONO4.Visible = true;
                        TXTRATIONO5.Visible = true;
                        TXTRATIONO6.Visible = true;

                        break;
                    case 7:
                        TXTSIZENO1.Visible = true;
                        TXTSIZENO2.Visible = true;
                        TXTSIZENO3.Visible = true;
                        TXTSIZENO4.Visible = true;
                        TXTSIZENO5.Visible = true;
                        TXTSIZENO6.Visible = true;
                        TXTSIZENO7.Visible = true;

                        TXTRATIONO1.Visible = true;
                        TXTRATIONO2.Visible = true;
                        TXTRATIONO3.Visible = true;
                        TXTRATIONO4.Visible = true;
                        TXTRATIONO5.Visible = true;
                        TXTRATIONO6.Visible = true;
                        TXTRATIONO7.Visible = true;

                        break;
                    case 8:
                        TXTSIZENO1.Visible = true;
                        TXTSIZENO2.Visible = true;
                        TXTSIZENO3.Visible = true;
                        TXTSIZENO4.Visible = true;
                        TXTSIZENO5.Visible = true;
                        TXTSIZENO6.Visible = true;
                        TXTSIZENO7.Visible = true;
                        TXTSIZENO8.Visible = true;


                        TXTRATIONO1.Visible = true;
                        TXTRATIONO2.Visible = true;
                        TXTRATIONO3.Visible = true;
                        TXTRATIONO4.Visible = true;
                        TXTRATIONO5.Visible = true;
                        TXTRATIONO6.Visible = true;
                        TXTRATIONO7.Visible = true;
                        TXTRATIONO8.Visible = true;

                        break;
                    case 9:
                        TXTSIZENO1.Visible = true;
                        TXTSIZENO2.Visible = true;
                        TXTSIZENO3.Visible = true;
                        TXTSIZENO4.Visible = true;
                        TXTSIZENO5.Visible = true;
                        TXTSIZENO6.Visible = true;
                        TXTSIZENO7.Visible = true;
                        TXTSIZENO8.Visible = true;
                        TXTSIZENO9.Visible = true;

                        TXTRATIONO1.Visible = true;
                        TXTRATIONO2.Visible = true;
                        TXTRATIONO3.Visible = true;
                        TXTRATIONO4.Visible = true;
                        TXTRATIONO5.Visible = true;
                        TXTRATIONO6.Visible = true;
                        TXTRATIONO7.Visible = true;
                        TXTRATIONO8.Visible = true;
                        TXTRATIONO9.Visible = true;

                        break;
                    case 10:
                        TXTSIZENO1.Visible = true;
                        TXTSIZENO2.Visible = true;
                        TXTSIZENO3.Visible = true;
                        TXTSIZENO4.Visible = true;
                        TXTSIZENO5.Visible = true;
                        TXTSIZENO6.Visible = true;
                        TXTSIZENO7.Visible = true;
                        TXTSIZENO8.Visible = true;
                        TXTSIZENO9.Visible = true;
                        TXTSIZENO10.Visible = true;

                        TXTRATIONO1.Visible = true;
                        TXTRATIONO2.Visible = true;
                        TXTRATIONO3.Visible = true;
                        TXTRATIONO4.Visible = true;
                        TXTRATIONO5.Visible = true;
                        TXTRATIONO6.Visible = true;
                        TXTRATIONO7.Visible = true;
                        TXTRATIONO8.Visible = true;
                        TXTRATIONO9.Visible = true;
                        TXTRATIONO10.Visible = true;

                        break;
                    case 11:
                        TXTSIZENO1.Visible = true;
                        TXTSIZENO2.Visible = true;
                        TXTSIZENO3.Visible = true;
                        TXTSIZENO4.Visible = true;
                        TXTSIZENO5.Visible = true;
                        TXTSIZENO6.Visible = true;
                        TXTSIZENO7.Visible = true;
                        TXTSIZENO8.Visible = true;
                        TXTSIZENO9.Visible = true;
                        TXTSIZENO10.Visible = true;
                        TXTSIZENO11.Visible = true;

                        TXTRATIONO1.Visible = true;
                        TXTRATIONO2.Visible = true;
                        TXTRATIONO3.Visible = true;
                        TXTRATIONO4.Visible = true;
                        TXTRATIONO5.Visible = true;
                        TXTRATIONO6.Visible = true;
                        TXTRATIONO7.Visible = true;
                        TXTRATIONO8.Visible = true;
                        TXTRATIONO9.Visible = true;
                        TXTRATIONO10.Visible = true;
                        TXTRATIONO11.Visible = true;

                        break;
                    default:

                        break;
                }

            }
        }

        public Int32 getbalanceqty_INTERNALSECTION(string pono, string hitid, string size)
        {
            Int32 _getbalanceqty = 0;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //getposizebalanceqty

            dt = bal.INTERNALSECTION_newgetidbysizeandhitid("newgetidbysizeandhitid1", Convert.ToInt32(txtpo_marker.Text), size, _pono);
            if (dt.Rows.Count > 0)
            {
                _getbalanceqty = Convert.ToInt32(dt.Rows[0]["balanceqty"].ToString());
            }

            return _getbalanceqty;
        }
        public Int32 getbalanceqty(string pono, string hitid, string size)
        {
            Int32 _getbalanceqty = 0;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //getposizebalanceqty

            dt = bal.IU_cuttingdept_getid("newgetidbysizeandhitid", Convert.ToInt32(txtpo_marker.Text), _pono, lblcolorname.Text.Trim(), size);
            if (dt.Rows.Count > 0)
            {
                _getbalanceqty = Convert.ToInt32(dt.Rows[0]["balanceqty"].ToString());
            }

            return _getbalanceqty;
        }
        private void TXTSIZENO1_TextChanged(object sender, EventArgs e)
        {

        }
        private void bind_layersizewiseqtyBYMARKERID()
        {
            //gvlayerqtysizewise
            GVMARKERWISELAYQTY.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            dt = bal.IU_cuttingdept_getlaywisedetails1("getlayersizewiseqtyMARKERID", Convert.ToInt32(txtpo_marker.Text), Convert.ToInt32(_LAYNO));

            GVMARKERWISELAYQTY.DataSource = dt;

            Common.gridcolor(GVMARKERWISELAYQTY);

        }

        private void bind_layersizewiseqty()
        {
            //gvlayerqtysizewise
            gvlayerqtysizewise.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_cuttingdept_getlaywisedetails("getlayersizewiseqty", Convert.ToInt32(_pono), Convert.ToInt32(lblhitid.Text), lblcolorname.Text.Trim());
            gvlayerqtysizewise.DataSource = dt;

            Common.gridcolor1(gvlayerqtysizewise);


        }
        public void CUTTINGREPORT()
        {
            GVCUTTINGREPORT.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_cuttingdept_getlaywisedetails("getcuttingreport", Convert.ToInt32(_pono), Convert.ToInt32(lblhitid.Text), lblcolorname.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                GVCUTTINGREPORT.DataSource = dt;
                Common.gridcolor1(GVCUTTINGREPORT);
            }


        }
        public void layersummary()
        {
            gvlayersummary.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_cuttingdept_getlaywisedetails("totallayqtypo", Convert.ToInt32(_pono.Trim()), Convert.ToInt32(lblhitid.Text), lblcolorname.Text.Trim());
            gvlayersummary.DataSource = dt;
            //gvlayersummary.Columns["id"].Visible = false;
            Common.gridcolor1(gvlayersummary);

        }

        private void TXTRATIONO1_LostFocus(object sender, EventArgs e)
        {
            Int32 _balqty = 0;

            if (CHKINTERNALSECTION.Checked == true)
            {

                _balqty = getbalanceqty_INTERNALSECTION(_pono, txtpo_marker.Text, TXTSIZENO1.Text);

            }
            else if (CHKINTERNALSECTION.Checked == false)
            {
                _balqty = getbalanceqty(_pono, txtpo_marker.Text, TXTSIZENO1.Text);
            }

            if (_balqty > 0)
            {
                Int32 _qty = 0;
                _qty = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text) * Convert.ToDecimal(TXTRATIONO1.Text));
                txtbalqty1.Text = Convert.ToString(_balqty - _qty);
                txtbalqty1.Visible = true;
            }
            else
            {
                MessageBox.Show("NOT ALLOWED,BALANCE(PCS)  ZERO");
            }
        }

        private void TXTRATIONO2_LostFocus(object sender, EventArgs e)
        {
            Int32 _balqty = 0;
            if (CHKINTERNALSECTION.Checked == true)
            {

                _balqty = getbalanceqty_INTERNALSECTION(_pono, txtpo_marker.Text, TXTSIZENO2.Text);

            }
            else if (CHKINTERNALSECTION.Checked == false)
            {
                _balqty = getbalanceqty(_pono, txtpo_marker.Text, TXTSIZENO2.Text);
            }

            //_balqty = getbalanceqty(_pono, lblhitid.Text.Trim(), TXTSIZENO2.Text);
            if (_balqty > 0)
            {

                Int32 _qty = 0;
                _qty = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text) * Convert.ToDecimal(TXTRATIONO2.Text));
                txtbalqty2.Text = Convert.ToString(_balqty - _qty);
                txtbalqty2.Visible = true;

            }
            else
            {
                MessageBox.Show("NOT ALLOWED,BALANCE(PCS)  ZERO");
            }
        }
        public string calculatebalqty(string pono, string _hitid, string size, decimal _rationnumber)
        {
            Int32 _balqty = 0;
            string _actualbalqty = "0";

            if (CHKINTERNALSECTION.Checked == true)
            {
                _balqty = getbalanceqty_INTERNALSECTION(pono, _hitid, size);
            }
            else if (CHKINTERNALSECTION.Checked == false)
            {

                _balqty = getbalanceqty(pono, _hitid, size);

            }
            Int32 _qty = 0;
            _qty = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text) * Convert.ToDecimal(_rationnumber));
            _actualbalqty = Convert.ToString(_balqty - _qty);
            return _actualbalqty;
        }
        private void TXTSIZENO2_TextChanged(object sender, EventArgs e)
        {

        }

        private void TXTSIZENO3_TextChanged(object sender, EventArgs e)
        {

        }

        private void TXTRATIONO3_LostFocus(object sender, EventArgs e)
        {
            txtbalqty3.Text = calculatebalqty(_pono.Trim(), lblhitid.Text, TXTSIZENO3.Text.Trim(), Convert.ToDecimal(TXTRATIONO3.Text.Trim()));
            txtbalqty3.Visible = true;

        }

        private void TXTRATIONO4_LostFocus(object sender, EventArgs e)
        {
            txtbalqty4.Text = calculatebalqty(_pono.Trim(), lblhitid.Text, TXTSIZENO4.Text.Trim(), Convert.ToDecimal(TXTRATIONO4.Text.Trim()));
            txtbalqty4.Visible = true;


        }
        public void createlayer_1()
        {
            BAL_Add_Febric balfb = new global::BAL_Add_Febric();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;

            if (Convert.ToInt32(txtbalqty1.Text) > 0)
            {
                _balqty = Convert.ToInt32(txtbalqty1.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(txtbalqty1.Text);
            }

            _balqty = Convert.ToInt32(txtbalqty1.Text);

            App_Code.cuttinglayerqtydetail c = new garment_erp2.App_Code.cuttinglayerqtydetail()
            {

                username = Common.Username1,
                ratioqty = Convert.ToInt32(TXTLAYQTY.Text),
                ration = Convert.ToDecimal(TXTRATIONO1.Text),
                markerlength = decimal.Zero,
                datetime = DateTime.Now,
                size1 = TXTSIZENO1.Text.Trim().ToString(),
                color = lblcolorname.Text.Trim(),
                pono = _pono.Trim().Trim(),
                layno = Convert.ToInt32(lbllayerno.Text),
                //totallayqty = Convert.ToInt32(Convert.ToInt32(_rationcnt) * Convert.ToInt32(txtrationqty.Text)),
                //layerid = Convert.ToInt32(lbllayerno.Text),
                //Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text) * Convert.ToDecimal(_rationnumber));
                totalcutpcs = Convert.ToInt32((Convert.ToDecimal(TXTLAYQTY.Text.Trim()) * Convert.ToDecimal(TXTRATIONO1.Text))),
                hitid = Convert.ToInt32(lblhitid.Text),
                markerid = Convert.ToInt32(txtpo_marker.Text),

                sizeid = Convert.ToInt32(getidnumber(TXTSIZENO1.Text, Convert.ToInt32(lblhitid.Text))),
                balanceqty = _balqty,
                perpcs = decimal.Zero,
                percentage = decimal.Zero,
                islayerupdated = false,
                isstitchupdated = false,
                isbundleno = false,
                sizefromreduceqty = 0,
                isreduce = false,
                reducesize = "",
                reducesizeto = "",
                reducesizefrom = "",

            };
            context.cuttinglayerqtydetails.InsertOnSubmit(c);
            context.SubmitChanges();
            if (c.layerid > 0)
            {

                updatebalanceqty(c.layerid);
            }
        }
        private void updatebalanceqty(int layerid)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (CHKINTERNALSECTION.Checked == false)
            {
                var getall = (from x in context.cuttinglayerqtydetails
                              where x.layerid == layerid
                              select x).ToList();
                for (int j = 0; j < getall.Count(); j++)
                {
                    var update = (from x in context.markerhitwiseplanninglists
                                  where x.markeritemid == getall[j].sizeid && x.markerid == Convert.ToInt32(txtpo_marker.Text)
                                  //where x.ID == Convert.ToInt32(getidnumber(getall[j].size1.Trim(), Convert.ToInt32(lblhitid.Text)))
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.markerhitwiseplanninglist bm in update)
                        {
                            bm.balanceqty = update[0].balanceqty - Convert.ToInt32(getall[j].totalcutpcs);
                            if (bm.balanceqty <= 0) { bm.balanceqty = 0; }
                            context.SubmitChanges();
                        }
                    }

                    var chkcutting = (from x in context.partywisecuttingdetails
                                      where x.sizeid == getall[j].sizeid && x.markerid == Convert.ToInt32(txtpo_marker.Text)
                                      select x).ToList();
                    if (chkcutting.Count() > 0)
                    {
                        var updatehitwisecutqty = (from x in context.poplandetails
                                                   where x.markerid == Convert.ToInt32(txtpo_marker.Text)
                                                   select x).ToList();
                        if (updatehitwisecutqty.Count() > 0)
                        {
                            foreach (App_Code.poplandetail pms in updatehitwisecutqty)
                            {
                                pms.totalcutpcs = pms.totalcutpcs + Convert.ToInt32(updatehitwisecutqty[0].totalcutpcs);
                                context.SubmitChanges();
                            }

                        }

                        foreach (App_Code.partywisecuttingdetail pm in chkcutting)
                        {
                            pm.totalbalanceqty = pm.totalbalanceqty + getall[j].totalcutpcs;
                            pm.totalcutqty = pm.totalcutqty + getall[j].totalcutpcs;
                            pm.hitid = Convert.ToInt32(txtpo_marker.Text);
                            pm.markerid = Convert.ToInt32(txtpo_marker.Text);
                            pm.totalfinalqty = pm.totalfinalqty + 0;
                            pm.poid = Convert.ToInt32(chkcutting[0].poid);
                            pm.totalbalfinalqty = pm.totalbalfinalqty + 0;
                            pm.totalpackqty = pm.totalpackqty + 0;
                            pm.totalfinalqty = pm.totalfinalqty + 0;
                            pm.totalpackqty = pm.totalpackqty + 0;
                            pm.totaldeleverqty = pm.totaldeleverqty + 0;
                            pm.totalpressqty = pm.totalpressqty + 0;
                            pm.totalstitchqty = pm.totalstitchqty + 0;
                            pm.wid = Common.GetwaistID(chkcutting[0].waist.Trim());
                            pm.inseamid = Common.GetInseamID(chkcutting[0].inseam.Trim());
                            context.SubmitChanges();

                        }

                    }
                    else
                    {
                        var updatehitwisecutqty = (from x in context.poplandetails
                                                   where x.markerid == Convert.ToInt32(lblhitid.Text)
                                                   select x).ToList();
                        if (updatehitwisecutqty.Count() > 0)
                        {
                            foreach (App_Code.poplandetail pms in updatehitwisecutqty)
                            {
                                pms.totalcutpcs = getall[j].totalcutpcs;
                                context.SubmitChanges();
                            }

                        }
                        string _w = string.Empty;
                        string _i = string.Empty;
                        var getwaistandinseamnumber = (from x in context.markerhitwiseplanninglists
                                                       where x.markeritemid == getall[j].sizeid
                                                       select x).ToList();
                        if (getwaistandinseamnumber.Count() > 0)
                        {
                            _w = (getwaistandinseamnumber[0].waist);
                            _i = (getwaistandinseamnumber[0].inseam);
                        }
                        App_Code.partywisecuttingdetail p = new garment_erp2.App_Code.partywisecuttingdetail()
                        {
                            color = getall[j].color,
                            hitid = Convert.ToInt32(txtpo_marker.Text),
                            pono = getall[j].pono,
                            totalbalanceqty = getall[j].totalcutpcs,
                            totalcutqty = getall[j].totalcutpcs,
                            sizeid = getall[j].sizeid,
                            size = getall[j].size1.Trim(),
                            waist = _w.ToString().Trim(),
                            markerid = Convert.ToInt32(txtpo_marker.Text),
                            inseam = _i.ToString().Trim(),
                            totalfinalqty = 0,
                            totalbalfinalqty = 0,
                            totalpackqty = 0,
                            totaldeleverqty = 0,
                            totalpressqty = 0,
                            totalstitchqty = 0,
                            poid = Convert.ToInt32(getpoid((Convert.ToInt32(txtpo_marker.Text)), getall[j].pono.Trim(), getall[j].color.Trim())),
                            wid = Common.GetwaistID(_w.ToString().Trim()),
                            inseamid = Common.GetInseamID(_i.ToString().Trim()),

                        };
                        context.partywisecuttingdetails.InsertOnSubmit(p);
                        context.SubmitChanges();
                    }
                }
            }
            else
            {
                updatebalanceqty_INTERNALSECTION(layerid);
            }
        }


        private void updatebalanceqty_INTERNALSECTION(int layerid)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.cuttinglayerqtydetails
                          where x.layerid == layerid
                          select x).ToList();
            for (int j = 0; j < getall.Count(); j++)
            {
                var update = (from x in context.markerhitwiseplanninglists
                              where x.markeritemid == getall[j].sizeid && x.markerid == Convert.ToInt32(txtpo_marker.Text)
                              //where x.ID == Convert.ToInt32(getidnumber(getall[j].size1.Trim(), Convert.ToInt32(lblhitid.Text)))
                              select x).ToList();
                if (update.Count() > 0)
                {
                    foreach (App_Code.markerhitwiseplanninglist bm in update)
                    {
                        bm.balanceqty = update[0].balanceqty - Convert.ToInt32(getall[j].totalcutpcs);
                        if (bm.balanceqty <= 0) { bm.balanceqty = 0; }
                        context.SubmitChanges();
                    }
                }

                var chkcutting = (from x in context.partywisecuttingdetails
                                  where x.sizeid == getall[j].sizeid && x.markerid == Convert.ToInt32(txtpo_marker.Text)
                                  select x).ToList();
                if (chkcutting.Count() > 0)
                {

                    foreach (App_Code.partywisecuttingdetail pm in chkcutting)
                    {
                        pm.totalbalanceqty = pm.totalbalanceqty + getall[j].totalcutpcs;
                        pm.totalcutqty = pm.totalcutqty + getall[j].totalcutpcs;
                        pm.hitid = Convert.ToInt32(txtpo_marker.Text);
                        pm.markerid = Convert.ToInt32(txtpo_marker.Text);
                        pm.totalfinalqty = pm.totalfinalqty + 0;
                        pm.poid = Convert.ToInt32(chkcutting[0].poid);
                        pm.totalbalfinalqty = pm.totalbalfinalqty + 0;
                        pm.totalpackqty = pm.totalpackqty + 0;
                        pm.totaldeleverqty = pm.totaldeleverqty + 0;
                        pm.wid = Common.GetwaistID(chkcutting[0].waist.Trim());
                        pm.inseamid = Common.GetInseamID(chkcutting[0].inseam.Trim());
                        context.SubmitChanges();

                    }

                }
                else
                {

                    string _w = string.Empty;
                    string _i = string.Empty;
                    var getwaistandinseamnumber = (from x in context.markerhitwiseplanninglists
                                                   where x.markeritemid == getall[j].sizeid
                                                   select x).ToList();
                    if (getwaistandinseamnumber.Count() > 0)
                    {
                        _w = (getwaistandinseamnumber[0].waist);
                        _i = (getwaistandinseamnumber[0].inseam);
                    }
                    App_Code.partywisecuttingdetail p = new garment_erp2.App_Code.partywisecuttingdetail()
                    {
                        color = getall[j].color,
                        hitid = Convert.ToInt32(txtpo_marker.Text),
                        pono = getall[j].pono,
                        totalbalanceqty = getall[j].totalcutpcs,
                        totalcutqty = getall[j].totalcutpcs,
                        sizeid = getall[j].sizeid,
                        size = getall[j].size1.Trim(),
                        waist = _w.ToString().Trim(),
                        markerid = Convert.ToInt32(txtpo_marker.Text),
                        inseam = _i.ToString().Trim(),
                        totalfinalqty = 0,
                        totalbalfinalqty = 0,
                        totalpackqty = 0,
                        poid = Convert.ToInt32(getpoid(Convert.ToInt32(txtpo_marker.Text), getall[j].pono.Trim(), getall[j].color.Trim())),
                        wid = Common.GetwaistID(_w.ToString().Trim()),
                        inseamid = Common.GetInseamID(_i.ToString().Trim()),


                    };
                    context.partywisecuttingdetails.InsertOnSubmit(p);
                    context.SubmitChanges();
                }
            }
        }

        public Int32 getidnumber_INTERNALSECTION(string _size, int _hitid)
        {
            Int32 _getbalanceqty = 0;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.newgetidbysizeandhitid_INTERNALSECTION("newgetidbysizeandhitid", Convert.ToInt32(_hitid), _pono, _size);
            Int32 _id = 0;
            if (dt.Rows.Count > 0)
            {
                _id = Convert.ToInt32(dt.Rows[0]["id"].ToString());

            }
            return _id;
        }
        public Int32 getidnumber(string _size, int _hitid)
        {
            Int32 _getbalanceqty = 0;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            if (CHKINTERNALSECTION.Checked == true)
            {
                dt = bal.newgetidbysizeandhitid_INTERNALSECTION("newgetidbysizeandhitid", Convert.ToInt32(_hitid), _pono, _size);

            }
            else if (CHKINTERNALSECTION.Checked == false)
            {
                dt = bal.IU_cuttingdept_getid("newgetidbysizeandhitid", Convert.ToInt32(_hitid), _pono, lblcolorname.Text.Trim(), _size);
            }
            Int32 _id = 0;
            if (dt.Rows.Count > 0)
            {

                _id = Convert.ToInt32(dt.Rows[0]["id"].ToString());

            }
            return _id;
        }
        public void createlayer_2()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;

            if (Convert.ToInt32(txtbalqty2.Text) > 0)
            {
                _balqty = Convert.ToInt32(txtbalqty2.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(txtbalqty2.Text);
            }
            _balqty = Convert.ToInt32(txtbalqty2.Text);

            App_Code.cuttinglayerqtydetail c = new garment_erp2.App_Code.cuttinglayerqtydetail()
            {

                username = Common.Username1,
                ratioqty = Convert.ToInt32(TXTLAYQTY.Text),
                ration = Convert.ToDecimal(TXTRATIONO2.Text),
                markerlength = decimal.Zero,
                datetime = DateTime.Now,
                size1 = TXTSIZENO2.Text.Trim().ToString(),
                color = lblcolorname.Text.Trim(),
                pono = _pono.Trim(),
                layno = Convert.ToInt32(lbllayerno.Text),
                //totallayqty = Convert.ToInt32(Convert.ToInt32(_rationcnt) * Convert.ToInt32(txtrationqty.Text)),
                //layerid = Convert.ToInt32(lbllayerno.Text),
                totalcutpcs = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text.Trim()) * Convert.ToDecimal(TXTRATIONO2.Text)),
                hitid = Convert.ToInt32(txtpo_marker.Text),
                markerid = Convert.ToInt32(txtpo_marker.Text),
                //totalcutpcs = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXT
                //balanceqty = Convert.ToInt32(Convert.ToInt32(rw.Cells[1].Value.ToString()) * Convert.ToInt32(txtrationqty.Text)),
                sizeid = Convert.ToInt32(getidnumber(TXTSIZENO2.Text, Convert.ToInt32(lblhitid.Text))),
                balanceqty = Convert.ToInt32(_balqty),
                perpcs = decimal.Zero,
                percentage = decimal.Zero,
                islayerupdated = false,
                isbundleno = false,
                sizefromreduceqty = 0,
                isreduce = false,
                reducesize = "",
                reducesizeto = "",
                reducesizefrom = "",

            };
            context.cuttinglayerqtydetails.InsertOnSubmit(c);
            context.SubmitChanges();
            if (c.layerid > 0)
            {
                updatebalanceqty(c.layerid);
            }

        }
        public void createlayer_3()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;

            if (Convert.ToInt32(txtbalqty3.Text) > 0)
            {
                _balqty = Convert.ToInt32(txtbalqty3.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(txtbalqty3.Text);
            }
            _balqty = Convert.ToInt32(txtbalqty3.Text);


            App_Code.cuttinglayerqtydetail c = new garment_erp2.App_Code.cuttinglayerqtydetail()
            {
                username = Common.Username1,
                ratioqty = Convert.ToInt32(TXTLAYQTY.Text),
                ration = Convert.ToDecimal(TXTRATIONO3.Text),
                markerlength = decimal.Zero,
                datetime = DateTime.Now,
                size1 = TXTSIZENO3.Text.Trim().ToString(),
                color = lblcolorname.Text.Trim().ToString(),
                pono = _pono.Trim(),
                layno = Convert.ToInt32(lbllayerno.Text),
                //totallayqty = Convert.ToInt32(Convert.ToInt32(_rationcnt) * Convert.ToInt32(txtrationqty.Text)),
                //layerid = Convert.ToInt32(lbllayerno.Text),
                totalcutpcs = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text.Trim()) * Convert.ToDecimal(TXTRATIONO3.Text)),
                //totalcutpcs = Convert.ToInt32(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXTRATIONO3.Text),
                hitid = Convert.ToInt32(lblhitid.Text.Trim()),
                markerid = Convert.ToInt32(txtpo_marker.Text),

                sizeid = Convert.ToInt32(getidnumber(TXTSIZENO3.Text, Convert.ToInt32(lblhitid.Text.Trim()))),
                balanceqty = Convert.ToInt32(_balqty),
                perpcs = decimal.Zero,
                percentage = decimal.Zero,
                islayerupdated = false,
                isbundleno = false,
                sizefromreduceqty = 0,
                isreduce = false,
                reducesize = "",
                reducesizeto = "",
                reducesizefrom = "",

            };
            context.cuttinglayerqtydetails.InsertOnSubmit(c);
            context.SubmitChanges();
            if (c.layerid > 0)
            {
                updatebalanceqty(c.layerid);
            }
        }
        public void createlayer_4()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;

            if (Convert.ToInt32(txtbalqty4.Text) > 0)
            {
                _balqty = Convert.ToInt32(txtbalqty4.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(txtbalqty4.Text);
            }
            _balqty = Convert.ToInt32(txtbalqty4.Text);


            App_Code.cuttinglayerqtydetail c = new garment_erp2.App_Code.cuttinglayerqtydetail()
            {
                username = Common.Username1,
                ratioqty = Convert.ToInt32(TXTLAYQTY.Text),
                ration = Convert.ToDecimal(TXTRATIONO4.Text),
                markerlength = decimal.Zero,
                datetime = DateTime.Now,
                size1 = TXTSIZENO4.Text.Trim().ToString(),
                color = lblcolorname.Text.Trim().ToString(),
                pono = _pono.Trim(),
                layno = Convert.ToInt32(lbllayerno.Text),
                //totallayqty = Convert.ToInt32(Convert.ToInt32(_rationcnt) * Convert.ToInt32(txtrationqty.Text)),
                //layerid = Convert.ToInt32(lbllayerno.Text),
                totalcutpcs = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text.Trim()) * Convert.ToDecimal(TXTRATIONO4.Text)),
                //totalcutpcs = Convert.ToInt32(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXTRATIONO4.Text),
                hitid = Convert.ToInt32(lblhitid.Text.Trim()),
                sizeid = Convert.ToInt32(getidnumber(TXTSIZENO4.Text, Convert.ToInt32(lblhitid.Text.Trim()))),
                balanceqty = Convert.ToInt32(_balqty),
                markerid = Convert.ToInt32(txtpo_marker.Text),

                perpcs = decimal.Zero,
                percentage = decimal.Zero,
                islayerupdated = false,
                isbundleno = false,
                sizefromreduceqty = 0,
                isreduce = false,
                reducesize = "",
                reducesizeto = "",
                reducesizefrom = "",


            };
            context.cuttinglayerqtydetails.InsertOnSubmit(c);
            context.SubmitChanges();
            if (c.layerid > 0)
            {
                updatebalanceqty(c.layerid);
            }
        }

        public void createlayer_5()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;

            if (Convert.ToInt32(txtbalqty5.Text) > 0)
            {
                _balqty = Convert.ToInt32(txtbalqty5.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(txtbalqty5.Text);
            }
            _balqty = Convert.ToInt32(txtbalqty5.Text);


            App_Code.cuttinglayerqtydetail c = new garment_erp2.App_Code.cuttinglayerqtydetail()
            {
                username = Common.Username1,
                ratioqty = Convert.ToInt32(TXTLAYQTY.Text),
                ration = Convert.ToDecimal(TXTRATIONO5.Text),
                markerlength = decimal.Zero,
                datetime = DateTime.Now,
                size1 = TXTSIZENO5.Text.Trim().ToString(),
                color = lblcolorname.Text.Trim().ToString(),
                pono = _pono.Trim(),
                layno = Convert.ToInt32(lbllayerno.Text),
                //totallayqty = Convert.ToInt32(Convert.ToInt32(_rationcnt) * Convert.ToInt32(txtrationqty.Text)),
                //layerid = Convert.ToInt32(lbllayerno.Text),
                totalcutpcs = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text.Trim()) * Convert.ToDecimal(TXTRATIONO5.Text)),
                //totalcutpcs = Convert.ToInt32(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXTRATIONO5.Text),
                hitid = Convert.ToInt32(lblhitid.Text.Trim()),
                sizeid = Convert.ToInt32(getidnumber(TXTSIZENO5.Text, Convert.ToInt32(lblhitid.Text.Trim()))),
                balanceqty = Convert.ToInt32(_balqty),
                markerid = Convert.ToInt32(txtpo_marker.Text),

                perpcs = decimal.Zero,
                percentage = decimal.Zero,
                islayerupdated = false,
                isbundleno = false,
                sizefromreduceqty = 0,
                isreduce = false,
                reducesize = "",
                reducesizeto = "",
                reducesizefrom = "",


            };
            context.cuttinglayerqtydetails.InsertOnSubmit(c);
            context.SubmitChanges();
            if (c.layerid > 0)
            {
                updatebalanceqty(c.layerid);
            }
        }
        public void createlayer_6()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;

            if (Convert.ToInt32(txtbalqty6.Text) > 0)
            {
                _balqty = Convert.ToInt32(txtbalqty6.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(txtbalqty6.Text);
            }
            _balqty = Convert.ToInt32(txtbalqty6.Text);


            App_Code.cuttinglayerqtydetail c = new garment_erp2.App_Code.cuttinglayerqtydetail()
            {
                username = Common.Username1,
                ratioqty = Convert.ToInt32(TXTLAYQTY.Text),
                ration = Convert.ToDecimal(TXTRATIONO6.Text),
                markerlength = decimal.Zero,
                datetime = DateTime.Now,
                size1 = TXTSIZENO6.Text.Trim().ToString(),
                color = lblcolorname.Text.Trim().ToString(),
                pono = _pono.Trim(),
                layno = Convert.ToInt32(lbllayerno.Text),
                //totallayqty = Convert.ToInt32(Convert.ToInt32(_rationcnt) * Convert.ToInt32(txtrationqty.Text)),
                //layerid = Convert.ToInt32(lbllayerno.Text),
                totalcutpcs = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text.Trim()) * Convert.ToDecimal(TXTRATIONO6.Text)),
                //totalcutpcs = Convert.ToInt32(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXTRATIONO6.Text),
                hitid = Convert.ToInt32(lblhitid.Text.Trim()),
                sizeid = Convert.ToInt32(getidnumber(TXTSIZENO6.Text, Convert.ToInt32(lblhitid.Text.Trim()))),
                balanceqty = Convert.ToInt32(_balqty),
                markerid = Convert.ToInt32(txtpo_marker.Text),

                perpcs = decimal.Zero,
                percentage = decimal.Zero,
                islayerupdated = false,
                isbundleno = false,
                sizefromreduceqty = 0,
                isreduce = false,
                reducesize = "",
                reducesizeto = "",
                reducesizefrom = "",


            };
            context.cuttinglayerqtydetails.InsertOnSubmit(c);
            context.SubmitChanges();
            if (c.layerid > 0)
            {
                updatebalanceqty(c.layerid);
            }
        }
        public void createlayer_7()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;

            if (Convert.ToInt32(txtbalqty7.Text) > 0)
            {
                _balqty = Convert.ToInt32(txtbalqty7.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(txtbalqty7.Text);
            }
            _balqty = Convert.ToInt32(txtbalqty7.Text);


            App_Code.cuttinglayerqtydetail c = new garment_erp2.App_Code.cuttinglayerqtydetail()
            {
                username = Common.Username1,
                ratioqty = Convert.ToInt32(TXTLAYQTY.Text),
                ration = Convert.ToDecimal(TXTRATIONO7.Text),
                markerlength = decimal.Zero,
                datetime = DateTime.Now,
                size1 = TXTSIZENO7.Text.Trim().ToString(),
                color = lblcolorname.Text.Trim().ToString(),
                pono = _pono.Trim(),
                layno = Convert.ToInt32(lbllayerno.Text),
                //totallayqty = Convert.ToInt32(Convert.ToInt32(_rationcnt) * Convert.ToInt32(txtrationqty.Text)),
                //layerid = Convert.ToInt32(lbllayerno.Text),
                totalcutpcs = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text.Trim()) * Convert.ToDecimal(TXTRATIONO7.Text)),

                //totalcutpcs = Convert.ToInt32(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXTRATIONO7.Text),
                hitid = Convert.ToInt32(lblhitid.Text.Trim()),
                sizeid = Convert.ToInt32(getidnumber(TXTSIZENO7.Text, Convert.ToInt32(lblhitid.Text.Trim()))),
                balanceqty = Convert.ToInt32(_balqty),
                markerid = Convert.ToInt32(txtpo_marker.Text),

                perpcs = decimal.Zero,
                percentage = decimal.Zero,
                islayerupdated = false,
                isbundleno = false,
                sizefromreduceqty = 0,
                isreduce = false,
                reducesize = "",
                reducesizeto = "",
                reducesizefrom = "",


            };
            context.cuttinglayerqtydetails.InsertOnSubmit(c);
            context.SubmitChanges();
            if (c.layerid > 0)
            {
                updatebalanceqty(c.layerid);
            }
        }
        public void createlayer_8()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;

            if (Convert.ToInt32(txtbalqty8.Text) > 0)
            {
                _balqty = Convert.ToInt32(txtbalqty8.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(txtbalqty8.Text);
            }
            _balqty = Convert.ToInt32(txtbalqty8.Text);


            App_Code.cuttinglayerqtydetail c = new garment_erp2.App_Code.cuttinglayerqtydetail()
            {
                username = Common.Username1,
                ratioqty = Convert.ToInt32(TXTLAYQTY.Text),
                ration = Convert.ToDecimal(TXTRATIONO8.Text),
                markerlength = decimal.Zero,
                datetime = DateTime.Now,
                size1 = TXTSIZENO8.Text.Trim().ToString(),
                color = lblcolorname.Text.Trim().ToString(),
                pono = _pono.Trim(),
                layno = Convert.ToInt32(lbllayerno.Text),
                //totallayqty = Convert.ToInt32(Convert.ToInt32(_rationcnt) * Convert.ToInt32(txtrationqty.Text)),
                //layerid = Convert.ToInt32(lbllayerno.Text),
                totalcutpcs = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text.Trim()) * Convert.ToDecimal(TXTRATIONO8.Text)),
                //totalcutpcs = Convert.ToInt32(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXTRATIONO8.Text),
                hitid = Convert.ToInt32(lblhitid.Text.Trim()),
                sizeid = Convert.ToInt32(getidnumber(TXTSIZENO8.Text, Convert.ToInt32(lblhitid.Text.Trim()))),
                balanceqty = Convert.ToInt32(_balqty),
                markerid = Convert.ToInt32(txtpo_marker.Text),

                perpcs = decimal.Zero,
                percentage = decimal.Zero,
                islayerupdated = false,
                isbundleno = false,
                sizefromreduceqty = 0,
                isreduce = false,
                reducesize = "",
                reducesizeto = "",
                reducesizefrom = "",


            };
            context.cuttinglayerqtydetails.InsertOnSubmit(c);
            context.SubmitChanges();
            if (c.layerid > 0)
            {
                updatebalanceqty(c.layerid);
            }
        }
        public void createlayer_9()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;

            if (Convert.ToInt32(txtbalqty9.Text) > 0)
            {
                _balqty = Convert.ToInt32(txtbalqty9.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(txtbalqty9.Text);
            }
            _balqty = Convert.ToInt32(txtbalqty9.Text);


            App_Code.cuttinglayerqtydetail c = new garment_erp2.App_Code.cuttinglayerqtydetail()
            {
                username = Common.Username1,
                ratioqty = Convert.ToInt32(TXTLAYQTY.Text),
                ration = Convert.ToDecimal(TXTRATIONO9.Text),
                markerlength = decimal.Zero,
                datetime = DateTime.Now,
                size1 = TXTSIZENO9.Text.Trim().ToString(),
                color = lblcolorname.Text.Trim().ToString(),
                pono = _pono.Trim(),
                layno = Convert.ToInt32(lbllayerno.Text),
                //totallayqty = Convert.ToInt32(Convert.ToInt32(_rationcnt) * Convert.ToInt32(txtrationqty.Text)),
                //layerid = Convert.ToInt32(lbllayerno.Text),
                totalcutpcs = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text.Trim()) * Convert.ToDecimal(TXTRATIONO9.Text)),
                //totalcutpcs = Convert.ToInt32(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXTRATIONO9.Text),
                hitid = Convert.ToInt32(lblhitid.Text.Trim()),
                sizeid = Convert.ToInt32(getidnumber(TXTSIZENO9.Text, Convert.ToInt32(lblhitid.Text.Trim()))),
                balanceqty = Convert.ToInt32(_balqty),
                markerid = Convert.ToInt32(txtpo_marker.Text),

                perpcs = decimal.Zero,
                percentage = decimal.Zero,
                islayerupdated = false,
                isbundleno = false,
                sizefromreduceqty = 0,
                isreduce = false,
                reducesize = "",
                reducesizeto = "",
                reducesizefrom = "",


            };
            context.cuttinglayerqtydetails.InsertOnSubmit(c);
            context.SubmitChanges();
            if (c.layerid > 0)
            {
                updatebalanceqty(c.layerid);
            }
        }
        public void createlayer_10()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;

            if (Convert.ToInt32(txtbalqty10.Text) > 0)
            {
                _balqty = Convert.ToInt32(txtbalqty10.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(txtbalqty10.Text);
            }
            _balqty = Convert.ToInt32(txtbalqty10.Text);


            App_Code.cuttinglayerqtydetail c = new garment_erp2.App_Code.cuttinglayerqtydetail()
            {
                username = Common.Username1,
                ratioqty = Convert.ToInt32(TXTLAYQTY.Text),
                ration = Convert.ToDecimal(TXTRATIONO10.Text),
                markerlength = decimal.Zero,
                datetime = DateTime.Now,
                size1 = TXTSIZENO10.Text.Trim().ToString(),
                color = lblcolorname.Text.Trim().ToString(),
                pono = _pono.Trim(),
                layno = Convert.ToInt32(lbllayerno.Text),
                //totallayqty = Convert.ToInt32(Convert.ToInt32(_rationcnt) * Convert.ToInt32(txtrationqty.Text)),
                //layerid = Convert.ToInt32(lbllayerno.Text),
                totalcutpcs = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text.Trim()) * Convert.ToDecimal(TXTRATIONO10.Text)),
                //totalcutpcs = Convert.ToInt32(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXTRATIONO10.Text),
                hitid = Convert.ToInt32(lblhitid.Text.Trim()),
                sizeid = Convert.ToInt32(getidnumber(TXTSIZENO10.Text, Convert.ToInt32(lblhitid.Text.Trim()))),
                balanceqty = Convert.ToInt32(_balqty),
                markerid = Convert.ToInt32(txtpo_marker.Text),

                perpcs = decimal.Zero,
                percentage = decimal.Zero,
                islayerupdated = false,
                isbundleno = false,
                sizefromreduceqty = 0,
                isreduce = false,
                reducesize = "",
                reducesizeto = "",
                reducesizefrom = "",

            };
            context.cuttinglayerqtydetails.InsertOnSubmit(c);
            context.SubmitChanges();
            if (c.layerid > 0)
            {
                updatebalanceqty(c.layerid);
            }
        }
        public void createlayer_11()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;

            if (Convert.ToInt32(txtbalqty11.Text) > 0)
            {
                _balqty = Convert.ToInt32(txtbalqty11.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(txtbalqty11.Text);
            }
            _balqty = Convert.ToInt32(txtbalqty11.Text);


            App_Code.cuttinglayerqtydetail c = new garment_erp2.App_Code.cuttinglayerqtydetail()
            {
                username = Common.Username1,
                ratioqty = Convert.ToInt32(TXTLAYQTY.Text),
                ration = Convert.ToDecimal(TXTRATIONO11.Text),
                markerlength = decimal.Zero,
                datetime = DateTime.Now,
                size1 = TXTSIZENO11.Text.Trim().ToString(),
                color = lblcolorname.Text.Trim().ToString(),
                pono = _pono.Trim(),
                layno = Convert.ToInt32(lbllayerno.Text),
                //totallayqty = Convert.ToInt32(Convert.ToInt32(_rationcnt) * Convert.ToInt32(txtrationqty.Text)),
                //layerid = Convert.ToInt32(lbllayerno.Text),
                totalcutpcs = Convert.ToInt32(Convert.ToDecimal(TXTLAYQTY.Text.Trim()) * Convert.ToDecimal(TXTRATIONO11.Text)),
                //totalcutpcs = Convert.ToInt32(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXTRATIONO11.Text),
                hitid = Convert.ToInt32(lblhitid.Text.Trim()),
                sizeid = Convert.ToInt32(getidnumber(TXTSIZENO11.Text, Convert.ToInt32(lblhitid.Text.Trim()))),
                balanceqty = Convert.ToInt32(_balqty),
                markerid = Convert.ToInt32(txtpo_marker.Text),
                perpcs = decimal.Zero,
                percentage = decimal.Zero,
                islayerupdated = false,
                isbundleno = false,
                sizefromreduceqty = 0,
                isreduce = false,
                reducesize = "",
                reducesizeto = "",
                reducesizefrom = "",


            };
            context.cuttinglayerqtydetails.InsertOnSubmit(c);
            context.SubmitChanges();
            if (c.layerid > 0)
            {
                updatebalanceqty(c.layerid);
            }
        }
        public void UPDATECUTQTY()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            dt1 = bal.SUMMARYREPORT_getcutpcslayorder("gettotalcutqtybypowiseandhitid", _pono, Convert.ToInt32(lblhitid.Text));
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    dt2 = bal.updatepoplandetailscutqty("updatepartycuttingorder", Convert.ToInt32(dt1.Rows[i]["TOTAL CUTQTY"].ToString()), Convert.ToInt32(dt1.Rows[i]["sizeid"].ToString()));

                    dt2 = bal.updatepoplandetailscutqty("updatepoplandetailscutqty", Convert.ToInt32(dt1.Rows[i]["TOTAL CUTQTY"].ToString()), Convert.ToInt32(dt1.Rows[i]["HITID"].ToString()));

                }
            }


        }
        public Int32 getpoid(Int32 _mid, string _pono, string _color)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            Int32 _poid = 0;
            dt = bal.getpoidandhitidbyponoandcolor("getpoidandhitidbyponoandcolor", Convert.ToInt32(txtpo_marker.Text.Trim()), _pono.Trim().ToUpper(), _color.Trim().ToUpper());
            _poid = Convert.ToInt32(dt.Rows[0]["poid"].ToString());
            return _poid;
        }
        private void btnadd_Click(object sender, EventArgs e)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            Int32 _HITID1 = 0;
            string layno = string.Empty;
            string _color_reduce = string.Empty;
            dt1 = null;

            if (TXTLAYQTY.Text != "")
            {
                if (DialogResult.Yes == MessageBox.Show("DO YOU WANT CREATE MARKER ?", "MARKER PLANNING", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {


                    this.Enabled = false;
                    this.Text = "[PLEASE WAIT WHILTE UPDATE MARKER..............]";

                    switch (Convert.ToInt32(txtnoofsize.Text))
                    {
                        case 1:
                            createlayer_1();
                            //createlaywisetotalsize1();
                            break;
                        case 2:
                            createlayer_1(); createlayer_2();
                            break;
                        case 3:
                            createlayer_1(); createlayer_2(); createlayer_3();
                            break;
                        case 4:
                            createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4();
                            break;
                        case 5:
                            createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5();
                            break;
                        case 6:
                            createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6();

                            break;
                        case 7:
                            createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7();
                            break;
                        case 8:
                            createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7(); createlayer_8();
                            break;
                        case 9:
                            createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7(); createlayer_8(); createlayer_9();
                            break;
                        case 10:
                            createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7(); createlayer_8(); createlayer_9(); createlayer_10();
                            break;
                        case 11:
                            createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7(); createlayer_8(); createlayer_9(); createlayer_10(); createlayer_11();
                            break;
                        default:

                            break;
                    }

                }

                MessageBox.Show("DATA ENTERED SUCCESSFULLY");

                if (DialogResult.Yes == MessageBox.Show("DO YOU WANT REDUCE SIZE?,?", "MARKER REDUCE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    //

                    CUTTING_SECTION.MARKERREDUCEFORM F = new MARKERREDUCEFORM();
                    F._PONO_REDUCE = Convert.ToInt32(_pono);
                    F._REDUCELAYERNO = lbllayerno.Text.Trim();
                    F._REDUCECOLOR = lblcolorname.Text.Trim();
                    F._color = lblcolorname.Text.Trim();
                    F._hitid = Convert.ToInt32(lblhitid.Text);
                    F._poid = Convert.ToInt32(getpoid(Convert.ToInt32(lblhitid.Text), _pono.Trim(), lblcolorname.Text.Trim()));

                    F.ShowDialog();

                }

                UPDATECUTQTY();
                if (CHKINTERNALSECTION.Checked == false)
                {
                    HITWISESIZECHARTREFRESH();
                }

                //bind_layersizewiseqty();
                //layersummary();
                //CUTTINGREPORT();

                //gettableformatesize();


                this.Enabled = true;
                this.Text = "CREATE MARKER PLANNING";
                ls.Clear();
                ls1.Clear();
                getlayno(_pono, Convert.ToInt32(lblhitid.Text));
                GETNOOFBOX(Convert.ToInt32(0));
                Control_TABINDEX();

                TXTRATIONO1.Text = "0";
                TXTRATIONO2.Text = "0";
                TXTRATIONO3.Text = "0";
                TXTRATIONO4.Text = "0";
                TXTRATIONO5.Text = "0";
                TXTRATIONO6.Text = "0";
                TXTRATIONO7.Text = "0";
                TXTRATIONO8.Text = "0";
                TXTRATIONO9.Text = "0";
                TXTRATIONO10.Text = "0";
                TXTRATIONO11.Text = "0";

                TXTLAYQTY.Text = "";
                txtnoofsize.Text = "0";
            }
            else
            {
                MessageBox.Show("REQUIRED LAY QTY "); TXTLAYQTY.Focus();
            }
        }

        private void createlaywisetotalsize1()
        {
            //Convert.ToInt32(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXTRATIONO1.Text);

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _totallayqty = 0;
            string _size = string.Empty;
            _size = "[" + TXTSIZENO1.Text.Trim() + "]" + "/" + "(" + TXTRATIONO1.Text + ")";
            _totallayqty = Convert.ToInt32(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXTRATIONO1.Text);

            App_Code.cuttinglayqtyprint p = new garment_erp2.App_Code.cuttinglayqtyprint()
            {
                layqty = Convert.ToInt32(TXTLAYQTY.Text),
                size = _size,
                totallayqty = _totallayqty,

            };
            context.cuttinglayqtyprints.InsertOnSubmit(p);
            context.SubmitChanges();
        }


        private void createlaywisetotalsize2()
        {
            //Convert.ToInt32(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXTRATIONO1.Text);

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _totallayqty = 0;
            string _size = string.Empty;
            string _size1 = string.Empty;
            string _size2 = string.Empty;
            _size1 = "[" + TXTSIZENO1.Text.Trim() + "]" + "/" + "(" + TXTRATIONO1.Text + ")";
            _size2 = "[" + TXTSIZENO2.Text.Trim() + "]" + "/" + "(" + TXTRATIONO2.Text + ")";

            _size = _size1 + "," + _size2;
            _totallayqty = Convert.ToInt32(TXTLAYQTY.Text.Trim()) * Convert.ToInt32(TXTRATIONO1.Text);

            App_Code.cuttinglayqtyprint p = new garment_erp2.App_Code.cuttinglayqtyprint()
            {
                layqty = Convert.ToInt32(TXTLAYQTY.Text),
                size = _size,
                totallayqty = _totallayqty,

            };
            context.cuttinglayqtyprints.InsertOnSubmit(p);
            context.SubmitChanges();
        }

        private void TXTRATIONO1_TextChanged(object sender, EventArgs e)
        {

        }

        public void getlayno1(string pono, Int32 _hitid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            dt1 = null;

            dt1 = bal.IU_cuttingdept_getlaywisedetails1("getlayno1", Convert.ToInt32(_pono), Convert.ToInt32(_hitid));
            if (dt1.Rows.Count > 0 && dt1 != null)
            {
                lbllayerno.Text = Convert.ToString(Convert.ToInt32(dt1.Rows[0][0].ToString()) + 1);
                _LAYNO = Convert.ToInt32(Convert.ToInt32(dt1.Rows[0][0].ToString()) + 1);

            }
            else
            {
                lbllayerno.Text = Convert.ToString(1);
                _LAYNO = Convert.ToInt32(1);
            }

        }
        public void getlayno(string pono, Int32 _hitid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            dt1 = null;

            dt1 = bal.IU_cuttingdept_getlaywisedetails("getlayno", Convert.ToInt32(_pono), Convert.ToInt32(_hitid), lblcolorname.Text.Trim());
            if (dt1.Rows.Count > 0 && dt1 != null)
            {
                lbllayerno.Text = Convert.ToString(Convert.ToInt32(dt1.Rows[0][0].ToString()) + 1);
                _LAYNO = Convert.ToInt32(Convert.ToInt32(dt1.Rows[0][0].ToString()) + 1);
            }
            else
            {
                lbllayerno.Text = Convert.ToString(1);
                _LAYNO = Convert.ToInt32(1);
            }

        }
        private void button4_Click(object sender, EventArgs e)
        {
            //search button 


            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt1 = new DataTable();
            dt1 = null;
            if (txtpo_marker.Text != "")
            {
                gvhitwiseqty.DataSource = null;
                dt = bal.IU_cuttingdept("NEWmaindetails", Convert.ToInt32(txtpo_marker.Text));

                //if (CHKINTERNALSECTION.Checked == true)
                //{
                //    dt = bal.IU_cuttingdept("NEWmaindetails", Convert.ToInt32(txtpo_marker.Text));
                //    //dt = bal.IU_cuttingdept("newmaindetails1_INTERNALSECTION", Convert.ToInt32(txtpo_marker.Text));
                //}

                if (dt.Rows.Count > 0)
                {
                    // getlayno(_pono, Convert.ToInt32(lblhitid.Text));
                    gvhitwiseqty.DataSource = dt;

                }
            }
            Common.gridcolor(gvhitwiseqty);

            bind_layersizewiseqtyBYMARKERID();

            AddARow();

        }

        public void selectedgrivcellvalue()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            DataTable dtinseamqty = new DataTable();
            ls.Clear(); ls1.Clear();
            DataTable dtwaist = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dtinseam = new DataTable();

            foreach (DataGridViewCell cell in dataGridView1.SelectedCells)
            {
                string size = dataGridView1["SIZE", cell.RowIndex].Value.ToString();

                TXTSIZENO1.Text = (dataGridView1.Columns[cell.ColumnIndex].HeaderText.Trim() + "" + size);

                txtbalqty1.Text = dataGridView1.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();
                if (checkBox1.Checked == true)
                {
                    ls.Add((dataGridView1.Columns[cell.ColumnIndex].HeaderText.Trim() + "/" + size));
                    ls1.Add(dataGridView1.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString());

                }
                else
                {
                    ls.Add((dataGridView1.Columns[cell.ColumnIndex].HeaderText.Trim() + "" + size));
                    ls1.Add(dataGridView1.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString());

                }
            }


            if (txtnoofsize.Text == "") { txtnoofsize.Text = "0"; }
            txtnoofsize.Text = Convert.ToString(Convert.ToInt32(dataGridView1.SelectedCells.Count));
            GETNOOFBOX(Convert.ToInt32(txtnoofsize.Text));

        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //if (dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
            //{


            //    var inseamwiseqty = (from x in context.

            //                         where x.pono == Convert.ToInt32(_pono.Trim()) && x.hitid == Convert.ToInt32(lblhitid.Text)
            //                         select new
            //                         {
            //                             x.inseam,

            //                         }).Distinct().ToList();



            //    var getwaist = (from x in context.breakdownsheets
            //                    where x.pono == Convert.ToInt32(_pono.Trim()) && x.hitid == Convert.ToInt32(lblhitid.Text)
            //                    select new
            //                    {
            //                        x.waist,
            //                    }).Distinct().ToList();
            //    if (getwaist.Count() > 0)
            //    {

            //        string size = inseamwiseqty[e.RowIndex].inseam;

            //        TXTSIZENO1.Text = (dataGridView1.Columns[e.ColumnIndex].HeaderText.Trim() + "" + size);
            //        txtbalqty1.Text = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
            //        ls.Add((dataGridView1.Columns[e.ColumnIndex].HeaderText.Trim() + "" + size));
            //        ls1.Add(dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString());

            //    }
            //    //MessageBox.Show(dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString());


            //}
            //if (txtnoofsize.Text == "") { txtnoofsize.Text = "0"; }
            //txtnoofsize.Text = Convert.ToString(Convert.ToInt32(dataGridView1.SelectedCells.Count));
            //GETNOOFBOX(Convert.ToInt32(txtnoofsize.Text));

        }

        private void GETNOOFBOX(int p)
        {
            Int32 _noofsize = 0;
            _noofsize = Convert.ToInt32(p);
            TXTSIZENO1.Visible = false;
            TXTSIZENO2.Visible = false;
            TXTSIZENO3.Visible = false;
            TXTSIZENO4.Visible = false;
            TXTSIZENO5.Visible = false;
            TXTSIZENO6.Visible = false;
            TXTSIZENO7.Visible = false;
            TXTSIZENO8.Visible = false;
            TXTSIZENO9.Visible = false;
            TXTSIZENO10.Visible = false;
            TXTSIZENO11.Visible = false;

            TXTRATIONO1.Visible = false;
            TXTRATIONO2.Visible = false;
            TXTRATIONO3.Visible = false;
            TXTRATIONO4.Visible = false;
            TXTRATIONO5.Visible = false;
            TXTRATIONO6.Visible = false;
            TXTRATIONO7.Visible = false;
            TXTRATIONO8.Visible = false;
            TXTRATIONO9.Visible = false;
            TXTRATIONO10.Visible = false;
            TXTRATIONO11.Visible = false;


            switch (_noofsize)
            {
                case 1:
                    TXTSIZENO1.Visible = true;
                    TXTRATIONO1.Visible = true;
                    TXTSIZENO1.Text = ls[0].Trim().ToString();

                    break;
                case 2:
                    TXTSIZENO1.Visible = true;
                    TXTSIZENO2.Visible = true;
                    TXTRATIONO1.Visible = true;
                    TXTRATIONO2.Visible = true;
                    TXTSIZENO1.Text = ls[0].Trim().ToString();
                    TXTSIZENO2.Text = ls[1].Trim().ToString();

                    break;
                case 3:
                    TXTSIZENO1.Visible = true;
                    TXTSIZENO2.Visible = true;
                    TXTSIZENO3.Visible = true;
                    TXTRATIONO1.Visible = true;
                    TXTRATIONO2.Visible = true;
                    TXTRATIONO3.Visible = true;

                    TXTSIZENO1.Text = ls[0].Trim().ToString();
                    TXTSIZENO2.Text = ls[1].Trim().ToString();
                    TXTSIZENO3.Text = ls[2].Trim().ToString();

                    break;
                case 4:
                    TXTSIZENO1.Visible = true;
                    TXTSIZENO2.Visible = true;
                    TXTSIZENO3.Visible = true;
                    TXTSIZENO4.Visible = true;

                    TXTRATIONO1.Visible = true;
                    TXTRATIONO2.Visible = true;
                    TXTRATIONO3.Visible = true;
                    TXTRATIONO4.Visible = true;


                    TXTSIZENO1.Text = ls[0].Trim().ToString();
                    TXTSIZENO2.Text = ls[1].Trim().ToString();
                    TXTSIZENO3.Text = ls[2].Trim().ToString();
                    TXTSIZENO4.Text = ls[3].Trim().ToString();

                    break;
                case 5:
                    TXTSIZENO1.Visible = true;
                    TXTSIZENO2.Visible = true;
                    TXTSIZENO3.Visible = true;
                    TXTSIZENO4.Visible = true;
                    TXTSIZENO5.Visible = true;

                    TXTRATIONO1.Visible = true;
                    TXTRATIONO2.Visible = true;
                    TXTRATIONO3.Visible = true;
                    TXTRATIONO4.Visible = true;
                    TXTRATIONO5.Visible = true;

                    TXTSIZENO1.Text = ls[0].Trim().ToString();
                    TXTSIZENO2.Text = ls[1].Trim().ToString();
                    TXTSIZENO3.Text = ls[2].Trim().ToString();
                    TXTSIZENO4.Text = ls[3].Trim().ToString();
                    TXTSIZENO5.Text = ls[4].Trim().ToString();

                    break;
                case 6:
                    TXTSIZENO1.Visible = true;
                    TXTSIZENO2.Visible = true;
                    TXTSIZENO3.Visible = true;
                    TXTSIZENO4.Visible = true;
                    TXTSIZENO5.Visible = true;
                    TXTSIZENO6.Visible = true;


                    TXTRATIONO1.Visible = true;
                    TXTRATIONO2.Visible = true;
                    TXTRATIONO3.Visible = true;
                    TXTRATIONO4.Visible = true;
                    TXTRATIONO5.Visible = true;
                    TXTRATIONO6.Visible = true;

                    TXTSIZENO1.Text = ls[0].Trim().ToString();
                    TXTSIZENO2.Text = ls[1].Trim().ToString();
                    TXTSIZENO3.Text = ls[2].Trim().ToString();
                    TXTSIZENO4.Text = ls[3].Trim().ToString();
                    TXTSIZENO5.Text = ls[4].Trim().ToString();
                    TXTSIZENO6.Text = ls[5].Trim().ToString();

                    break;
                case 7:
                    TXTSIZENO1.Visible = true;
                    TXTSIZENO2.Visible = true;
                    TXTSIZENO3.Visible = true;
                    TXTSIZENO4.Visible = true;
                    TXTSIZENO5.Visible = true;
                    TXTSIZENO6.Visible = true;
                    TXTSIZENO7.Visible = true;

                    TXTRATIONO1.Visible = true;
                    TXTRATIONO2.Visible = true;
                    TXTRATIONO3.Visible = true;
                    TXTRATIONO4.Visible = true;
                    TXTRATIONO5.Visible = true;
                    TXTRATIONO6.Visible = true;
                    TXTRATIONO7.Visible = true;

                    TXTSIZENO1.Text = ls[0].Trim().ToString();
                    TXTSIZENO2.Text = ls[1].Trim().ToString();
                    TXTSIZENO3.Text = ls[2].Trim().ToString();
                    TXTSIZENO4.Text = ls[3].Trim().ToString();
                    TXTSIZENO5.Text = ls[4].Trim().ToString();
                    TXTSIZENO6.Text = ls[5].Trim().ToString();
                    TXTSIZENO7.Text = ls[6].Trim().ToString();

                    break;
                case 8:
                    TXTSIZENO1.Visible = true;
                    TXTSIZENO2.Visible = true;
                    TXTSIZENO3.Visible = true;
                    TXTSIZENO4.Visible = true;
                    TXTSIZENO5.Visible = true;
                    TXTSIZENO6.Visible = true;
                    TXTSIZENO7.Visible = true;
                    TXTSIZENO8.Visible = true;


                    TXTRATIONO1.Visible = true;
                    TXTRATIONO2.Visible = true;
                    TXTRATIONO3.Visible = true;
                    TXTRATIONO4.Visible = true;
                    TXTRATIONO5.Visible = true;
                    TXTRATIONO6.Visible = true;
                    TXTRATIONO7.Visible = true;
                    TXTRATIONO8.Visible = true;


                    TXTSIZENO1.Text = ls[0].Trim().ToString();
                    TXTSIZENO2.Text = ls[1].Trim().ToString();
                    TXTSIZENO3.Text = ls[2].Trim().ToString();
                    TXTSIZENO4.Text = ls[3].Trim().ToString();
                    TXTSIZENO5.Text = ls[4].Trim().ToString();
                    TXTSIZENO6.Text = ls[5].Trim().ToString();
                    TXTSIZENO7.Text = ls[6].Trim().ToString();
                    TXTSIZENO8.Text = ls[7].Trim().ToString();

                    break;
                case 9:
                    TXTSIZENO1.Visible = true;
                    TXTSIZENO2.Visible = true;
                    TXTSIZENO3.Visible = true;
                    TXTSIZENO4.Visible = true;
                    TXTSIZENO5.Visible = true;
                    TXTSIZENO6.Visible = true;
                    TXTSIZENO7.Visible = true;
                    TXTSIZENO8.Visible = true;
                    TXTSIZENO9.Visible = true;

                    TXTRATIONO1.Visible = true;
                    TXTRATIONO2.Visible = true;
                    TXTRATIONO3.Visible = true;
                    TXTRATIONO4.Visible = true;
                    TXTRATIONO5.Visible = true;
                    TXTRATIONO6.Visible = true;
                    TXTRATIONO7.Visible = true;
                    TXTRATIONO8.Visible = true;
                    TXTRATIONO9.Visible = true;

                    TXTSIZENO1.Text = ls[0].Trim().ToString();
                    TXTSIZENO2.Text = ls[1].Trim().ToString();
                    TXTSIZENO3.Text = ls[2].Trim().ToString();
                    TXTSIZENO4.Text = ls[3].Trim().ToString();
                    TXTSIZENO5.Text = ls[4].Trim().ToString();
                    TXTSIZENO6.Text = ls[5].Trim().ToString();
                    TXTSIZENO7.Text = ls[6].Trim().ToString();
                    TXTSIZENO8.Text = ls[7].Trim().ToString();
                    TXTSIZENO9.Text = ls[8].Trim().ToString();

                    break;
                case 10:
                    TXTSIZENO1.Visible = true;
                    TXTSIZENO2.Visible = true;
                    TXTSIZENO3.Visible = true;
                    TXTSIZENO4.Visible = true;
                    TXTSIZENO5.Visible = true;
                    TXTSIZENO6.Visible = true;
                    TXTSIZENO7.Visible = true;
                    TXTSIZENO8.Visible = true;
                    TXTSIZENO9.Visible = true;
                    TXTSIZENO10.Visible = true;

                    TXTRATIONO1.Visible = true;
                    TXTRATIONO2.Visible = true;
                    TXTRATIONO3.Visible = true;
                    TXTRATIONO4.Visible = true;
                    TXTRATIONO5.Visible = true;
                    TXTRATIONO6.Visible = true;
                    TXTRATIONO7.Visible = true;
                    TXTRATIONO8.Visible = true;
                    TXTRATIONO9.Visible = true;
                    TXTRATIONO10.Visible = true;

                    TXTSIZENO1.Text = ls[0].Trim().ToString();
                    TXTSIZENO2.Text = ls[1].Trim().ToString();
                    TXTSIZENO3.Text = ls[2].Trim().ToString();
                    TXTSIZENO4.Text = ls[3].Trim().ToString();
                    TXTSIZENO5.Text = ls[4].Trim().ToString();
                    TXTSIZENO6.Text = ls[5].Trim().ToString();
                    TXTSIZENO7.Text = ls[6].Trim().ToString();
                    TXTSIZENO8.Text = ls[7].Trim().ToString();
                    TXTSIZENO9.Text = ls[8].Trim().ToString();
                    TXTSIZENO10.Text = ls[9].Trim().ToString();

                    break;
                case 11:
                    TXTSIZENO1.Visible = true;
                    TXTSIZENO2.Visible = true;
                    TXTSIZENO3.Visible = true;
                    TXTSIZENO4.Visible = true;
                    TXTSIZENO5.Visible = true;
                    TXTSIZENO6.Visible = true;
                    TXTSIZENO7.Visible = true;
                    TXTSIZENO8.Visible = true;
                    TXTSIZENO9.Visible = true;
                    TXTSIZENO10.Visible = true;
                    TXTSIZENO11.Visible = true;

                    TXTRATIONO1.Visible = true;
                    TXTRATIONO2.Visible = true;
                    TXTRATIONO3.Visible = true;
                    TXTRATIONO4.Visible = true;
                    TXTRATIONO5.Visible = true;
                    TXTRATIONO6.Visible = true;
                    TXTRATIONO7.Visible = true;
                    TXTRATIONO8.Visible = true;
                    TXTRATIONO9.Visible = true;
                    TXTRATIONO10.Visible = true;
                    TXTRATIONO11.Visible = true;

                    TXTSIZENO1.Text = ls[0].Trim().ToString();
                    TXTSIZENO2.Text = ls[1].Trim().ToString();
                    TXTSIZENO3.Text = ls[2].Trim().ToString();
                    TXTSIZENO4.Text = ls[3].Trim().ToString();
                    TXTSIZENO5.Text = ls[4].Trim().ToString();
                    TXTSIZENO6.Text = ls[5].Trim().ToString();
                    TXTSIZENO7.Text = ls[6].Trim().ToString();
                    TXTSIZENO8.Text = ls[7].Trim().ToString();
                    TXTSIZENO9.Text = ls[8].Trim().ToString();
                    TXTSIZENO10.Text = ls[9].Trim().ToString();
                    TXTSIZENO11.Text = ls[10].Trim().ToString();

                    break;
                default:

                    break;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public void HITWISESIZECHARTREFRESH()
        {
            ls.Clear();
            ls1.Clear();

            dataGridView1.DataSource = null;
            int i = 0;
            foreach (DataGridViewRow dr in gvhitwiseqty.Rows)
            {
                if (dr.Cells[0].Value != null)
                {
                    i = i + 1;
                }
            }
            if (i > 1)
            {
                if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                    foreach (DataGridViewRow dr in gvhitwiseqty.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            dr.Cells[0].Value = null;
                        }
                    }
            }
            else
            {
                foreach (DataGridViewRow dr1 in gvhitwiseqty.Rows)
                {
                    if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                    {
                        lblhitid.Text = dr1.Cells["markerid"].Value.ToString();
                        lblcolorname.Text = dr1.Cells["color"].Value.ToString();


                        ls.Clear();
                        ls1.Clear();
                        DataColumn dc1 = new DataColumn();
                        DataColumn dc2 = new DataColumn();
                        DataTable dt = new DataTable();
                        dt = new DataTable();

                        App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                        var getwaist = (from x in context.breakdownsheets
                                        where x.pono == Convert.ToInt32(_pono) && x.hitid == Convert.ToInt32(lblhitid.Text)
                                        select new
                                        {
                                            x.waist,
                                        }).Distinct().ToList();
                        if (getwaist.Count() > 0)
                        {
                            dc1 = new DataColumn("SIZE", typeof(string));
                            dt.Columns.Add(dc1);

                            for (int m = 0; m < getwaist.Count(); m++)
                            {
                                dc2 = new DataColumn(getwaist[m].waist.ToString().Trim(), typeof(string));

                                dt.Columns.Add(dc2);
                            }
                            dataGridView1.DataSource = dt;
                        }

                        //END OF WAIST DISPLAYED


                        var inseamwiseqty = (from x in context.breakdownsheets
                                             where x.pono == Convert.ToInt32(_pono.Trim()) && x.hitid == Convert.ToInt32(lblhitid.Text)
                                             select new
                                             {
                                                 x.inseam,

                                             }).Distinct().ToList();

                        if (inseamwiseqty.Count() > 0)
                        {
                            for (int k = 0; k < inseamwiseqty.Count(); k++)
                            {

                                var getwaist_INSEAM = (from x in context.breakdownsheets
                                                       where x.pono == Convert.ToInt32(_pono.Trim()) && x.inseam == inseamwiseqty[k].inseam && x.hitid == Convert.ToInt32(lblhitid.Text)
                                                       select new
                                                       {
                                                           x.waist,
                                                       }).Distinct().ToList();
                                if (getwaist_INSEAM.Count() > 0)
                                {
                                    DataRow dr = dt.NewRow();
                                    for (int g = 0; g < getwaist_INSEAM.Count(); g++)
                                    {
                                        var inseamwiseqty1 = (from x in context.breakdownsheets
                                                              where x.pono == Convert.ToInt32(_pono.Trim()) && x.inseam == inseamwiseqty[k].inseam && x.hitid == Convert.ToInt32(lblhitid.Text) && x.waist == getwaist_INSEAM[g].waist
                                                              select new
                                                              {
                                                                  x.inseam,
                                                                  x.balanceqty,

                                                              }).Distinct().ToList();



                                        dr[0] = inseamwiseqty[k].inseam;
                                        if (inseamwiseqty1.Count() > 0)
                                        {
                                            for (int m1 = 1; m1 <= inseamwiseqty1.Count(); m1++)
                                            {
                                                int mx = 0;
                                                mx = dataGridView1.Columns[getwaist_INSEAM[g].waist.ToString().Trim()].Index;
                                                //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                                dr[mx] = inseamwiseqty1[m1 - 1].balanceqty;

                                            }

                                        }
                                    }
                                    dt.Rows.Add(dr);

                                }



                            }
                        }

                        dataGridView1.DataSource = dt;

                        for (int ks = 0; ks < dataGridView1.Columns.Count - 1; ks++)
                        {
                            dataGridView1.Columns[ks].Width = 50;
                        }

                        Common.gridcolor(dataGridView1);


                        bind_layersizewiseqty();
                        layersummary();
                    }
                }
            }
        }
        public void gettableformatesize()
        {
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getwaist = (from x in context.partywisecuttingdetails
                            where x.pono == (_pono) && x.hitid == Convert.ToInt32(lblhitid.Text)
                            && x.size != "0"
                            select new
                            {
                                x.waist,
                            }).Distinct().ToList();
            if (getwaist.Count() > 0)
            {
                dc1 = new DataColumn("SIZE", typeof(string));

                dt.Columns.Add(dc1);

                for (int m = 0; m < getwaist.Count(); m++)
                {
                    dc2 = new DataColumn(getwaist[m].waist.ToString().Trim(), typeof(string));

                    dt.Columns.Add(dc2);
                }

                dataGridView2.DataSource = dt;
            }

            //END OF WAIST DISPLAYED

            if (CHKINTERNALSECTION.Checked == false)
            {
                var inseamwiseqty = (from x in context.partywisecuttingdetails
                                     where x.pono == (_pono.Trim()) && x.hitid == Convert.ToInt32(lblhitid.Text)
                                     orderby x.inseam descending
                                     select new
                                     {
                                         x.inseam,

                                     }).Distinct().ToList();

                if (inseamwiseqty.Count() > 0)
                {
                    for (int k = 0; k < inseamwiseqty.Count(); k++)
                    {

                        var getwaist_INSEAM = (from x in context.partywisecuttingdetails
                                               where x.pono == (_pono.Trim()) && x.inseam == inseamwiseqty[k].inseam && x.hitid == Convert.ToInt32(lblhitid.Text)
                                               select new
                                               {
                                                   x.waist,
                                               }).Distinct().ToList();
                        if (getwaist_INSEAM.Count() > 0)
                        {
                            DataRow dr = dt.NewRow();
                            for (int g = 0; g < getwaist_INSEAM.Count(); g++)
                            {

                                var inseamwiseqty1 = (from x in context.partywisecuttingdetails
                                                      where x.pono == (_pono.Trim()) && x.inseam == inseamwiseqty[k].inseam && x.hitid == Convert.ToInt32(lblhitid.Text) && x.waist == getwaist_INSEAM[g].waist
                                                      orderby x.inseam descending

                                                      select new
                                                      {
                                                          x.inseam,
                                                          x.totalbalanceqty,

                                                      }).Distinct().ToList();



                                dr[0] = inseamwiseqty[k].inseam;

                                if (inseamwiseqty1.Count() > 0)
                                {
                                    for (int m1 = 1; m1 <= inseamwiseqty1.Count(); m1++)
                                    {
                                        int mx = 0;
                                        mx = dataGridView2.Columns[getwaist_INSEAM[g].waist.ToString().Trim()].Index;
                                        dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;

                                    }
                                }

                            }
                            dt.Rows.Add(dr);

                        }
                    }
                }
            }
            else if (CHKINTERNALSECTION.Checked == true)
            {


                var getwaist_INSEAM = (from x in context.partywisecuttingdetails
                                       where x.pono == (_pono.Trim()) && x.hitid == Convert.ToInt32(lblhitid.Text)
                                       select new
                                       {
                                           x.waist,
                                       }).Distinct().ToList();
                if (getwaist_INSEAM.Count() > 0)
                {
                    DataRow dr = dt.NewRow();
                    for (int g = 0; g < getwaist_INSEAM.Count(); g++)
                    {

                        var inseamwiseqty1 = (from x in context.partywisecuttingdetails
                                              where x.pono == (_pono.Trim()) && x.hitid == Convert.ToInt32(lblhitid.Text) && x.waist == getwaist_INSEAM[g].waist
                                              orderby x.inseam descending

                                              select new
                                              {
                                                  x.totalbalanceqty,

                                              }).Distinct().ToList();
                        if (inseamwiseqty1.Count() > 0)
                        {
                            for (int m1 = 1; m1 <= inseamwiseqty1.Count(); m1++)
                            {
                                int mx = 0;
                                mx = dataGridView2.Columns[getwaist_INSEAM[g].waist.ToString().Trim()].Index;
                                dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;

                            }
                        }

                    }
                    dt.Rows.Add(dr);

                }


            }

            dataGridView2.DataSource = dt;
            sendingmaildt = dt;
            for (int ks = 0; ks < dataGridView2.Columns.Count - 1; ks++)
            {
                dataGridView2.Columns[ks].Width = 50;
            }
            Common.gridcolor(dataGridView2);

        }
        public void gettableformatesize_SENDINGMAIL_finalcuttingreport()
        {
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getwaist = (from x in context.partywisecuttingdetails
                            where x.pono == (_pono) && x.markerid == Convert.ToInt32(txtpo_marker.Text) && x.color == lblcolorname.Text.Trim()
                            && x.size != "0"
                            select new
                            {
                                x.waist,
                            }).Distinct().ToList();
            if (getwaist.Count() > 0)
            {
                dc1 = new DataColumn("SIZE", typeof(string));

                dt.Columns.Add(dc1);

                for (int m = 0; m < getwaist.Count(); m++)
                {
                    dc2 = new DataColumn(getwaist[m].waist.ToString().Trim(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);

                gvfinalcuttingreport.DataSource = dt;
            }

            //END OF WAIST DISPLAYED


            var inseamwiseqty = (from x in context.partywisecuttingdetails
                                 where x.pono == (_pono) && x.markerid == Convert.ToInt32(txtpo_marker.Text) && x.color == lblcolorname.Text.Trim()
                                 orderby x.inseam descending
                                 select new
                                 {
                                     x.inseam,

                                 }).Distinct().ToList();

            if (inseamwiseqty.Count() > 0)
            {

                for (int k = 0; k < inseamwiseqty.Count(); k++)
                {
                    Int32 _sum = 0;

                    var getwaist_INSEAM = (from x in context.partywisecuttingdetails
                                           where x.pono == (_pono.Trim()) && x.inseam == inseamwiseqty[k].inseam && x.hitid == Convert.ToInt32(lblhitid.Text) && x.color == lblcolorname.Text.Trim()
                                           select new
                                           {
                                               x.waist,
                                           }).Distinct().ToList();
                    if (getwaist_INSEAM.Count() > 0)
                    {
                        DataRow dr = dt.NewRow();
                        for (int g = 0; g < getwaist_INSEAM.Count(); g++)
                        {

                            var inseamwiseqty1 = (from x in context.partywisecuttingdetails
                                                  where x.pono == (_pono.Trim()) && x.inseam == inseamwiseqty[k].inseam && x.hitid == Convert.ToInt32(lblhitid.Text) && x.waist == getwaist_INSEAM[g].waist && x.color == lblcolorname.Text.Trim()
                                                  orderby x.inseam descending

                                                  select new
                                                  {
                                                      x.inseam,
                                                      x.totalfinalqty,

                                                  }).Distinct().ToList();



                            dr[0] = inseamwiseqty[k].inseam;

                            if (inseamwiseqty1.Count() > 0)
                            {
                                int m1 = 1;
                                for (m1 = 1; m1 <= inseamwiseqty1.Count(); m1++)
                                {
                                    int mx = 0;
                                    mx = gvfinalcuttingreport.Columns[getwaist_INSEAM[g].waist.ToString().Trim()].Index;
                                    //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                    dr[mx] = inseamwiseqty1[m1 - 1].totalfinalqty;
                                    //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                    //dr[mx + 1] = _totalinseamwiseqty;
                                    _sum = _sum + Convert.ToInt32(inseamwiseqty1[m1 - 1].totalfinalqty);
                                }
                                //dr[m1 + 1] = _sum;

                            }

                        }
                        //dr[k + 1] = "TOTAL";
                        dr["TOTAL"] = _sum;
                        dt.Rows.Add(dr);


                    }

                }
            }

            gvfinalcuttingreport.DataSource = dt;
            final = dt;
            for (int ks = 0; ks < gvfinalcuttingreport.Columns.Count - 1; ks++)
            {
                gvfinalcuttingreport.Columns[ks].Width = 50;
            }

            Common.gridcolor1(gvfinalcuttingreport);

        }
        public void gettableformatesize_SENDINGMAIL_finalcuttingreport_newformate()
        {
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_waist", Convert.ToInt32(txtpo_marker.Text), _pono, lblcolorname.Text.Trim());
            if (dtwaist.Rows.Count > 0)
            {

                dc1 = new DataColumn("SIZE", typeof(string));
                dc32 = new DataColumn("TYPE", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dc32);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString().ToUpper(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);

                gvfinalcuttingreport.DataSource = dt;

                dtinseam = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_inseam", Convert.ToInt32(txtpo_marker.Text), _pono, lblcolorname.Text.Trim());

                //END OF WAIST DISPLAYED
                if (dtinseam.Rows.Count > 0)
                {
                    for (int k1 = 0; k1 < dtinseam.Rows.Count; k1++)
                    {
                        dtinseamwiseqty = bal.GETPACKINGLISTbyhitidandponoinseamANDCOLOR("getfinalqty_cuttingdept", Convert.ToInt32(txtpo_marker.Text), _pono, dtinseam.Rows[k1]["inseam"].ToString(), lblcolorname.Text.Trim());


                        Int32 _sum = 0;

                        DataRow dr = dt.NewRow();
                        dr[0] = dtinseam.Rows[k1]["inseam"].ToString();
                        if (dtinseamwiseqty.Rows.Count > 0)
                        {
                            int m1 = 1;
                            dr[1] = "ORDERQTY";

                            for (m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                dr[mx] = dtinseamwiseqty.Rows[m1 - 1]["totalorderqty"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["totalorderqty"].ToString());
                            }
                            //dr[m1 + 1] = _sum;

                        }


                        //dr[k + 1] = "TOTAL";
                        dr["TOTAL"] = _sum;
                        dt.Rows.Add(dr);

                        gvfinalcuttingreport.DataSource = dt;
                        DataRow dr1 = dt.NewRow();

                        _sum = 0;

                        //dr[0] = inseamwiseqty[k].inseam;
                        dr1[0] = dtinseam.Rows[k1]["inseam"].ToString();
                        if (dtinseamwiseqty.Rows.Count > 0)
                        {

                            dr1[1] = "CUT QTY";

                            for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                dr1[mx] = dtinseamwiseqty.Rows[m1 - 1]["totalcutqty"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["totalcutqty"].ToString());

                            }
                            //dr[m1 + 1] = _sum;

                        }


                        //dr[k + 1] = "TOTAL";
                        dr1["TOTAL"] = _sum;
                        dt.Rows.Add(dr1);

                        DataRow dr11 = dt.NewRow();


                        _sum = 0;

                        //dr[0] = inseamwiseqty[k].inseam;
                        dr11[0] = dtinseam.Rows[k1]["inseam"].ToString();
                        if (dtinseamwiseqty.Rows.Count > 0)
                        {

                            dr11[1] = "[+/-]";

                            for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                dr11[mx] = dtinseamwiseqty.Rows[m1 - 1]["+/-"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["+/-"].ToString());
                            }
                        }


                        //dr[k + 1] = "TOTAL";
                        dr11["TOTAL"] = _sum;
                        dt.Rows.Add(dr11);
                    }

                    gvfinalcuttingreport.DataSource = dt;
                    final = dt;
                    for (int ks = 0; ks < gvfinalcuttingreport.Columns.Count - 1; ks++)
                    {
                        gvfinalcuttingreport.Columns[ks].Width = 50;
                    }
                    gvfinalcuttingreport.Columns["TYPE"].Width = 90;
                    Common.gridcolor1(gvfinalcuttingreport);
                }
            }
        }
        private int m_nLeftColumn = 0;
        private int m_nRightColumn = 0;

        /// <summary>
        /// Column Index of the left-most cell to be merged.
        /// This cell controls the merged text.
        /// </summary>
        public int LeftColumn
        {
            get
            {
                return m_nLeftColumn;
            }
            set
            {
                m_nLeftColumn = value;
            }
        }

        /// <summary>
        /// Column Index of the right-most cell to be merged
        /// </summary>
        public int RightColumn
        {
            get
            {
                return m_nRightColumn;
            }
            set
            {
                m_nRightColumn = value;
            }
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
            var getwaist = (from x in context.partywisecuttingdetails
                            where x.pono == (_pono) && x.markerid == Convert.ToInt32(txtpo_marker.Text) && x.color == lblcolorname.Text.Trim()
                            && x.size != "0"
                            select new
                            {
                                x.waist,
                            }).Distinct().ToList();
            if (getwaist.Count() > 0)
            {
                dc1 = new DataColumn("SIZE", typeof(string));

                dt.Columns.Add(dc1);

                for (int m = 0; m < getwaist.Count(); m++)
                {
                    dc2 = new DataColumn(getwaist[m].waist.ToString().Trim(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);

                dataGridView2.DataSource = dt;
            }

            //END OF WAIST DISPLAYED


            var inseamwiseqty = (from x in context.partywisecuttingdetails
                                 where x.pono == (_pono) && x.markerid == Convert.ToInt32(txtpo_marker.Text) && x.color == lblcolorname.Text.Trim()
                                 orderby x.inseam descending
                                 select new
                                 {
                                     x.inseam,

                                 }).Distinct().ToList();

            if (inseamwiseqty.Count() > 0)
            {

                for (int k = 0; k < inseamwiseqty.Count(); k++)
                {
                    Int32 _sum = 0;

                    var getwaist_INSEAM = (from x in context.partywisecuttingdetails
                                           where x.pono == (_pono.Trim()) && x.inseam == inseamwiseqty[k].inseam && x.hitid == Convert.ToInt32(lblhitid.Text) && x.color == lblcolorname.Text.Trim()
                                           select new
                                           {
                                               x.waist,
                                           }).Distinct().ToList();
                    if (getwaist_INSEAM.Count() > 0)
                    {
                        DataRow dr = dt.NewRow();
                        for (int g = 0; g < getwaist_INSEAM.Count(); g++)
                        {

                            var inseamwiseqty1 = (from x in context.partywisecuttingdetails
                                                  where x.pono == (_pono.Trim()) && x.inseam == inseamwiseqty[k].inseam && x.hitid == Convert.ToInt32(lblhitid.Text) && x.waist == getwaist_INSEAM[g].waist && x.color == lblcolorname.Text.Trim()
                                                  orderby x.inseam descending

                                                  select new
                                                  {
                                                      x.inseam,
                                                      x.totalbalanceqty,

                                                  }).Distinct().ToList();



                            dr[0] = inseamwiseqty[k].inseam;

                            if (inseamwiseqty1.Count() > 0)
                            {
                                int m1 = 1;
                                for (m1 = 1; m1 <= inseamwiseqty1.Count(); m1++)
                                {
                                    int mx = 0;
                                    mx = dataGridView2.Columns[getwaist_INSEAM[g].waist.ToString().Trim()].Index;
                                    //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                    dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                    //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                    //dr[mx + 1] = _totalinseamwiseqty;
                                    _sum = _sum + Convert.ToInt32(inseamwiseqty1[m1 - 1].totalbalanceqty);
                                }
                                //dr[m1 + 1] = _sum;

                            }

                        }
                        //dr[k + 1] = "TOTAL";
                        dr["TOTAL"] = _sum;
                        dt.Rows.Add(dr);


                    }

                }
            }

            dataGridView2.DataSource = dt;
            sendingmaildt = dt;
            for (int ks = 0; ks < dataGridView2.Columns.Count - 1; ks++)
            {
                dataGridView2.Columns[ks].Width = 50;
            }

            Common.gridcolor(dataGridView2);

        }
        private void gvhitwiseqty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            txtnoofsize.Text = "0";
            ls.Clear();
            ls1.Clear();
            dataGridView1.DataSource = null;
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamqty = new DataTable();
            BAL_booking bal = new BAL_booking();


            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            int i = 0;
            if (CHKINTERNALSECTION.Checked == false)
            {
                foreach (DataGridViewRow dr in gvhitwiseqty.Rows)
                {
                    if (dr.Cells[0].Value != null)
                    {
                        i = i + 1;
                        gvfinalcuttingreport.DataSource = null;
                        chkcutfinish.Checked = false;
                        checkBox4.Checked = false;

                    }
                }
                if (i > 1)
                {

                    if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))

                        foreach (DataGridViewRow dr in gvhitwiseqty.Rows)
                        {
                            if (dr.Cells[0].Value != null)
                            {
                                dr.Cells[0].Value = null;
                            }
                        }

                }
                else
                {
                    ls.Clear();
                    ls1.Clear();
                    DataColumn dc1 = new DataColumn();
                    DataColumn dc2 = new DataColumn();
                    DataTable dt = new DataTable();
                    dt = new DataTable();

                    foreach (DataGridViewRow dr1 in gvhitwiseqty.Rows)
                    {
                        if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                        {

                            lblhitid.Text = dr1.Cells["markerid"].Value.ToString();

                            lblcolorname.Text = dr1.Cells["color"].Value.ToString();

                            _pono = dr1.Cells["pono"].Value.ToString();

                            getlayno(_pono, Convert.ToInt32(lblhitid.Text));

                            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                            dtwaist = null;
                            dtwaist = bal.SUMMARYREPORT_getcutpcslayorder("getallwaist", _pono, Convert.ToInt32(txtpo_marker.Text));
                            if (dtwaist.Rows.Count > 0)
                            {
                                dc1 = new DataColumn("SIZE", typeof(string));
                                dt.Columns.Add(dc1);

                                for (int m = 0; m < dtwaist.Rows.Count; m++)
                                {
                                    dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString().Trim(), typeof(string));
                                    dt.Columns.Add(dc2);
                                }
                                dataGridView1.DataSource = dt;

                            }


                            //END OF WAIST DISPLAYED

                            dtinseam = null;
                            dtinseam = bal.SUMMARYREPORT_getcutpcslayorder("getallinseam", _pono, Convert.ToInt32(txtpo_marker.Text));
                            if (dtinseam.Rows.Count > 0)
                            {
                                for (int g = 0; g < dtinseam.Rows.Count; g++)
                                {
                                    DataRow dr = dt.NewRow();

                                    dtinseamqty = bal.SUMMARYREPORT1_new("getallwaistbalaceqtybyinseam", Convert.ToInt32(txtpo_marker.Text), _pono, dtinseam.Rows[g]["inseam"].ToString(), lblcolorname.Text);
                                    dr[0] = dtinseam.Rows[g][0].ToString();

                                    if (dtinseamqty.Rows.Count > 0)
                                    {
                                        for (int m1 = 1; m1 <= dtinseamqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = dataGridView1.Columns[dtinseamqty.Rows[m1 - 1]["WAIST"].ToString()].Index;
                                            //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                            dr[mx] = dtinseamqty.Rows[m1 - 1]["balanceqty"].ToString(); //dtinseamqty[m1 - 1].balanceqty;
                                        }

                                    }
                                    dt.Rows.Add(dr);

                                }


                                dataGridView1.DataSource = dt;
                                //for (int ks = 0; ks < dataGridView1.Columns.Count - 1; ks++)
                                //{
                                //    dataGridView1.Columns[ks].Width = 50;
                                //}

                                Common.gridcolor(dataGridView1);
                                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                                bind_layersizewiseqty();
                                layersummary();
                                CUTTINGREPORT();
                                //gettableformatesize();
                                //gettableformatesize_SENDINGMAIL();
                            }
                        }

                    }
                }
            }
            else
            {
                foreach (DataGridViewRow dr in gvhitwiseqty.Rows)
                {
                    if (dr.Cells[0].Value != null)
                    {
                        i = i + 1;
                        gvfinalcuttingreport.DataSource = null;
                        chkcutfinish.Checked = false;
                        checkBox4.Checked = false;

                    }
                }
                if (i > 1)
                {

                    if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))

                        foreach (DataGridViewRow dr in gvhitwiseqty.Rows)
                        {
                            if (dr.Cells[0].Value != null)
                            {
                                dr.Cells[0].Value = null;
                            }
                        }

                }
                else
                {
                    ls.Clear();
                    ls1.Clear();
                    DataColumn dc1 = new DataColumn();
                    DataColumn dc2 = new DataColumn();
                    DataTable dt = new DataTable();
                    dt = new DataTable();

                    foreach (DataGridViewRow dr1 in gvhitwiseqty.Rows)
                    {
                        if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                        {

                            lblhitid.Text = dr1.Cells["markerid"].Value.ToString();

                            lblcolorname.Text = "";

                            _pono = dr1.Cells["pono"].Value.ToString();

                            getlayno(_pono, Convert.ToInt32(lblhitid.Text));


                            dtwaist = null;
                            dtwaist = bal.SUMMARYREPORT_getcutpcslayorder("getallwaist", _pono, Convert.ToInt32(txtpo_marker.Text));
                            if (dtwaist.Rows.Count > 0)
                            {
                                dc1 = new DataColumn("SIZE", typeof(string));
                                dt.Columns.Add(dc1);

                                for (int m = 0; m < dtwaist.Rows.Count; m++)
                                {
                                    dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString().Trim(), typeof(string));
                                    dt.Columns.Add(dc2);
                                }
                                dataGridView1.DataSource = dt;

                            }


                            //END OF WAIST DISPLAYED


                            //dtinseamqty = bal("getallwaistbalaceqtybywaist_internalsection", Convert.ToInt32(txtpo_marker.Text), _pono, dtinseam.Rows[g]["inseam"].ToString(), lblcolorname.Text);
                            dtinseamqty = bal.getwaisthitwiseanddeleverywise_waist_mixcrtn("getallwaistbalaceqtybywaist_internalsection", Convert.ToInt32(txtpo_marker.Text), _pono);
                            DataRow dr = dt.NewRow();

                            if (dtinseamqty.Rows.Count > 0)
                            {

                                for (int m1 = 1; m1 <= dtinseamqty.Rows.Count; m1++)
                                {
                                    int mx = 0;
                                    mx = dataGridView1.Columns[dtinseamqty.Rows[m1 - 1]["SIZE"].ToString()].Index;
                                    //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                    dr[mx] = dtinseamqty.Rows[m1 - 1]["balanceqty"].ToString(); //dtinseamqty[m1 - 1].balanceqty;

                                    //int mx = 0;
                                    //mx = dataGridView2.Columns[getwaist_INSEAM[g].waist.ToString().Trim()].Index;
                                    ////dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                    //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                    ////dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                    ////dr[mx + 1] = _totalinseamwiseqty;
                                    //_sum = _sum + Convert.ToInt32(inseamwiseqty1[m1 - 1].totalbalanceqty);

                                }

                            }
                            dt.Rows.Add(dr);

                        }


                        dataGridView1.DataSource = dt;
                        for (int ks = 0; ks < dataGridView1.Columns.Count - 1; ks++)
                        {
                            dataGridView1.Columns[ks].Width = 50;
                        }

                        Common.gridcolor(dataGridView1);

                        bind_layersizewiseqty();
                        layersummary();
                        CUTTINGREPORT();
                        //gettableformatesize();
                        //gettableformatesize_SENDINGMAIL();
                    }

                }
            }
            Control_TABINDEX();
            UPDATECUTQTY();
            bind_layersizewiseqtyBYMARKERID();

        }

        private void Control_TABINDEX()
        {
            txtpo_marker.Focus();
            TXTSIZENO1.TabIndex = 0;
            TXTSIZENO2.TabIndex = 1;
            TXTSIZENO3.TabIndex = 2;
            TXTSIZENO4.TabIndex = 3;
            TXTSIZENO5.TabIndex = 4;
            TXTSIZENO6.TabIndex = 5;
            TXTSIZENO7.TabIndex = 6;
            TXTSIZENO8.TabIndex = 7;
            TXTSIZENO9.TabIndex = 8;
            TXTSIZENO10.TabIndex = 9;
            TXTSIZENO11.TabIndex = 10;

            TXTRATIONO1.TabIndex = 11;
            TXTRATIONO2.TabIndex = 12;
            TXTRATIONO3.TabIndex = 13;
            TXTRATIONO4.TabIndex = 14;
            TXTRATIONO5.TabIndex = 15;
            TXTRATIONO6.TabIndex = 16;
            TXTRATIONO7.TabIndex = 17;
            TXTRATIONO8.TabIndex = 18;
            TXTRATIONO9.TabIndex = 19;
            TXTRATIONO10.TabIndex = 20;
            TXTRATIONO11.TabIndex = 21;

            txtbalqty1.Enabled = false;
            txtbalqty2.Enabled = false;
            txtbalqty3.Enabled = false;
            txtbalqty4.Enabled = false;
            txtbalqty5.Enabled = false;
            txtbalqty6.Enabled = false;
            txtbalqty7.Enabled = false;
            txtbalqty8.Enabled = false;
            txtbalqty9.Enabled = false;
            txtbalqty10.Enabled = false;
            txtbalqty11.Enabled = false;

        }

        private void gvhitwiseqty_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvhitwiseqty.IsCurrentCellDirty)
            {
                gvhitwiseqty.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }


        private void TXTRATIONO3_TextChanged(object sender, EventArgs e)
        {
            txtbalqty3.Text = calculatebalqty(_pono.Trim(), lblhitid.Text, TXTSIZENO3.Text.Trim(), Convert.ToDecimal(TXTRATIONO3.Text.Trim()));
            txtbalqty3.Visible = true;

        }
        private void TXTRATIONO5_LostFocus(object sender, EventArgs e)
        {
            txtbalqty5.Text = calculatebalqty(_pono.Trim(), lblhitid.Text, TXTSIZENO5.Text.Trim(), Convert.ToDecimal(TXTRATIONO5.Text.Trim()));
            txtbalqty5.Visible = true;

        }

        private void TXTRATIONO6_LostFocus(object sender, EventArgs e)
        {
            txtbalqty6.Text = calculatebalqty(_pono.Trim(), lblhitid.Text, TXTSIZENO6.Text.Trim(), Convert.ToDecimal(TXTRATIONO6.Text.Trim()));
            txtbalqty6.Visible = true;
            txtbalqty6.Enabled = false;
            txtbalqty6.ForeColor = System.Drawing.Color.Blue;
        }

        private void TXTRATIONO7_LostFocus(object sender, EventArgs e)
        {
            txtbalqty7.Text = calculatebalqty(_pono.Trim(), lblhitid.Text, TXTSIZENO7.Text.Trim(), Convert.ToDecimal(TXTRATIONO7.Text.Trim()));
            txtbalqty7.Visible = true;

        }

        private void TXTRATIONO8_LostFocus(object sender, EventArgs e)
        {
            txtbalqty8.Text = calculatebalqty(_pono.Trim(), lblhitid.Text, TXTSIZENO8.Text.Trim(), Convert.ToDecimal(TXTRATIONO8.Text.Trim()));
            txtbalqty8.Visible = true;

        }

        private void TXTRATIONO9_LostFocus(object sender, EventArgs e)
        {
            txtbalqty9.Text = calculatebalqty(_pono.Trim(), lblhitid.Text, TXTSIZENO9.Text.Trim(), Convert.ToDecimal(TXTRATIONO9.Text.Trim()));
            txtbalqty9.Visible = true;

        }

        private void TXTRATIONO10_LostFocus(object sender, EventArgs e)
        {
            txtbalqty10.Text = calculatebalqty(_pono.Trim(), lblhitid.Text, TXTSIZENO10.Text.Trim(), Convert.ToDecimal(TXTRATIONO10.Text.Trim()));
            txtbalqty10.Visible = true;

        }

        private void TXTRATIONO11_LostFocus(object sender, EventArgs e)
        {
            txtbalqty11.Text = calculatebalqty(_pono.Trim(), lblhitid.Text, TXTSIZENO11.Text.Trim(), Convert.ToDecimal(TXTRATIONO11.Text.Trim()));
            txtbalqty11.Visible = true;

        }


        private void txtpo_marker_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button4.PerformClick();
            }
        }


        private void NEWMARKERFORMAT_Load(object sender, EventArgs e)
        {
            Control_TABINDEX();
            if (_mid > 0) { txtpo_marker.Text = _mid.ToString(); }
            tabControl1.Font = new Font("Georgia", 10);
            tabControl1.BackColor = Color.White;
            tabControl1.ForeColor = Color.Black;
            tabControl1.Alignment = TabAlignment.Top;
            tabControl1.Appearance = TabAppearance.FlatButtons;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HITWISESIZECHARTREFRESH();
        }

        private bool CheckFabricIssuedOrNot()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            bool _flag = false;
            //GETPODETAILSDELEVERWISE
            dt = bal.GETPACKINGLIST("CheckFabricIssuedOrNot", _pono);
            if (dt.Rows.Count > 0)
            {
                _flag = true;


            }
            return _flag;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //update gvlayersummary
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); dt = null;

            if (CheckFabricIssuedOrNot().Equals(true))
            {
                foreach (DataGridViewRow rw in gvlayersummary.Rows)
                {
                    Int32 _layno = Convert.ToInt32(rw.Cells["layno"].Value.ToString());

                    //var get1 = (from x in context.cuttinglayerqtydetails
                    //            where x.pono == txtpo_marker.Text.Trim() && x.color == lblcolorname.Text.Trim() && x.layno == _layno && x.islayerupdated == true
                    //            select x).ToList();
                    //if (get1.Count() <= 0)
                    //{

                    //var CHECKPOINT = (from x in context.cuttingfabricqtylists
                    //                  where x.layno == _layno && x.markerid == Convert.ToInt32(txtpo_marker.Text) && x.color == lblcolorname.Text.Trim()
                    //                  select x).ToList();
                    //if (CHECKPOINT.Count() == 0)
                    //{
                    dt = bal.SUMMARYREPORT_getrationtotal11("getrationtotal", _pono, Convert.ToInt32(_layno), Convert.ToInt32(lblhitid.Text), lblcolorname.Text.Trim());

                    var update = (from x in context.cuttinglayerqtydetails
                                  where x.layno == _layno && x.hitid == Convert.ToInt32(lblhitid.Text) && x.color == lblcolorname.Text.Trim()
                                  && x.pono == _pono
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        decimal _cnt = decimal.Zero;
                        _cnt = Convert.ToDecimal(dt.Rows[0]["ration"].ToString());
                        foreach (App_Code.cuttinglayerqtydetail cm in update)
                        {
                            cm.markerlength = Convert.ToDecimal(rw.Cells["MARKERLENGTH"].Value.ToString());
                            cm.percentage = Convert.ToDecimal(rw.Cells["Percentage(%)"].Value.ToString());
                            cm.perpcs = Convert.ToDecimal(rw.Cells["MARKERLENGTH"].Value.ToString()) / Convert.ToDecimal(_cnt);

                            context.SubmitChanges();
                        }
                    }
                    // }
                    //}

                }
                MessageBox.Show("MARKER LENGTH UPDATED");
                layersummary();
            }
            else
            {
                MessageBox.Show(_pono + " FABRIC NOT ISSUED..!, PLEASE CONTACT FABRIC DEPARTMENT." );

            }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void gvhitwiseqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void gvlayersummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void gvlayerqtysizewise_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {

            Common.RowPostPaint(sender, e);

        }

        private void btnaddselectedcellvalue_Click(object sender, EventArgs e)
        {
            selectedgrivcellvalue();
        }

        private void TXTSIZENO1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Marker Planning Report?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();

                dtreport = bal.IU_cuttingdept_getid("print_cuttingmarker", Convert.ToInt32(txtpo_marker.Text), _pono.Trim());
                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "FABRIC MARKER PLANNING SECTION";
                    this.Enabled = true;

                    rptViewer r = new rptViewer();
                    r.View_Report("CUTTINGREPORT_LAYWISE", "", dtreport, "L");
                    r.Show();
                }

                this.Text = "FABRIC MARKER PLANNING SECTION";
                this.Enabled = true;

            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtpo_marker_TextChanged(object sender, EventArgs e)
        {

        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(dataGridView2.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 1; i < dataGridView2.Rows.Count + 1; i++)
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
        private void sendingmailtomerchandiser1(int _hitid, string _pono, DataTable dt)
        {

            BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            string _fromemailid = string.Empty;
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();



            if (dt.Rows.Count > 0)
            {
                StringBuilder stringBuilder = new StringBuilder();

                string tab = "\t\t\t";

                StringBuilder sb = new StringBuilder();

                sb.AppendLine("<html>");
                sb.AppendLine(tab + "<body>");
                sb.AppendLine(tab + tab + "<table border=1 collspan=5>");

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
                        string cellValue = dr[dc] != null ? dr[dc].ToString() : " ";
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
                    SmtpClient client = new SmtpClient("smtp.fashions4ever.ae");
                    client.Port = 587;
                    client.EnableSsl = false;
                    client.Timeout = 100000;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = true;
                    client.Credentials = new NetworkCredential(
                      "erp@fashions4ever.ae", "sohel007");
                    MailMessage msg = new MailMessage();
                    //_fromemailid
                    msg.To.Add(Common.companyid.Trim().ToString());
                    msg.From = new MailAddress("erp@fashions4ever.ae");
                    msg.Subject = "CUTTING REPORT  PO NO # " + _pono + " MARKER ID : -  " + txtpo_marker.Text.Trim();
                    //msg.Body = "demo";
                    msg.IsBodyHtml = true;
                    msg.Body = sb.ToString();

                    client.Send(msg);
                    MessageBox.Show("Successfully Sent Message.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void sendingmailtomerchandiser(int _hitid, string _pono)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            string _fromemailid = string.Empty;
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            //var getemailid = (from x in context.generateponumbers
            //                  join x2 in context.registrations
            //                  on x.regid equals x2.regid
            //                  where x.pono == Convert.ToInt32(_pono)
            //                  select new
            //                  {
            //                      x2.companyid    
            //                  }).ToList();
            //if (getemailid.Count() > 0)
            //{
            //    _fromemailid = getemailid[0].companyid;

            //}
            //dt = bal.SUMMARYREPORT_gettotalcutpcs("finalcuttingreport",_pono,_hitid);
            dt = sendingmaildt;
            if (dt.Rows.Count > 0)
            {
                StringBuilder stringBuilder = new StringBuilder();

                string tab = "\t\t\t";

                StringBuilder sb = new StringBuilder();

                sb.AppendLine("<html>");
                sb.AppendLine(tab + "<body>");
                sb.AppendLine(tab + tab + "<table border=1 collspan=3>");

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
                        string cellValue = dr[dc] != null ? dr[dc].ToString() : " ";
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
                    SmtpClient client = new SmtpClient("smtp.fashions4ever.ae");
                    client.Port = 587;
                    client.EnableSsl = false;
                    client.Timeout = 100000;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = true;
                    client.Credentials = new NetworkCredential(
                      "erp@fashions4ever.ae", "sohel007");
                    MailMessage msg = new MailMessage();
                    //_fromemailid
                    msg.To.Add("cutg@eurotrs.ae,erp@fashions4ever.ae");
                    msg.From = new MailAddress("erp@fashions4ever.ae");
                    msg.Subject = "CUTTING REPORT" + _pono;
                    //msg.Body = "demo";
                    msg.IsBodyHtml = true;
                    msg.Body = sb.ToString();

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
        }
        private void button5_Click(object sender, EventArgs e)
        {
            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Final Cutting Report?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                Int32 i = 0;
                //dtreport = dtmain;

                Int32 _lpoitemid = 0;


                dtreport = bal.SUMMARYREPORT_gettotalcutpcs("finalcuttingreport", _pono, Convert.ToInt32(lblhitid.Text));

                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "FABRIC FINAL  CUTTING REPORT ";
                    this.Enabled = true;

                    rptViewer r = new rptViewer();
                    r.View_Report("finalcuttingreport", "", dtreport, "L");
                    r.Show();
                }

                this.Text = "FABRIC MARKER PLANNING SECTION";
                this.Enabled = true;


            }


            ////getdateonoutlookexpress();
            ////getexcell();
            //SaveFileDialog sfd = new SaveFileDialog();

            //sfd.Filter = "Excel Documents (*.xls)|*.xls";

            //sfd.FileName = "export.xls"; // Default File Name

            //if (sfd.ShowDialog() == DialogResult.OK)
            //{

            //    ToCsV(dataGridView2, sfd.FileName);
            //    MessageBox.Show("Data Exported");
            //}



        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to SENT MAIL record?", "Final Cutting Report?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                sendingmailtomerchandiser(Convert.ToInt32(lblhitid.Text), _pono);
            }
        }

        private void gvhitwiseqty_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.D:
                            UPDATEselectedrow();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UPDATEselectedrow()
        {
            erpdbDataContext context = new erpdbDataContext();
            if (DialogResult.Yes == MessageBox.Show("Dear  SHAIKHAR " + ", Are Your Ready To cut Fabric Selected Rows?", "Rdy To Cut?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (gvhitwiseqty.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvhitwiseqty.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvhitwiseqty.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(gvhitwiseqty.Rows[selectedIndex].Cells["hitid"].Value.ToString());

                        var updaterowid = (from x in context.poplandetails
                                           where x.hitid == rowID
                                           select x).ToList();

                        if (updaterowid.Count() > 0)
                        {
                            foreach (App_Code.poplandetail p in updaterowid)
                            {
                                p.postatus = "RTC";

                                context.SubmitChanges();

                            }
                        }

                    }
                    MessageBox.Show("selected row READY TO CUT FABRIC ");

                }
            }

        }

        private void checkBox3_CheckedChanged_1(object sender, EventArgs e)
        {
            getlayno1(_pono, Convert.ToInt32(lblhitid.Text));
        }

        private void tabPage7_Click(object sender, EventArgs e)
        {

        }

        private void btncalculate_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            string _color = string.Empty;
            string _pono1 = string.Empty;
            Int32 _markerid = 0;
            decimal _cutqty = decimal.Zero;
            Int32 _actualqty = 0;
            decimal _percentagecalculate = decimal.Zero;
            decimal _percentagecalculate1 = decimal.Zero;

            foreach (DataGridViewRow dr1 in gvhitwiseqty.Rows)
            {
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {
                    _color = dr1.Cells["color"].Value.ToString();
                    _markerid = Convert.ToInt32(dr1.Cells["markerid"].Value.ToString());
                    _cutqty = Convert.ToDecimal(dr1.Cells["totalcutqty"].Value.ToString());
                    _pono1 = dr1.Cells["pono"].Value.ToString();


                    _percentagecalculate = Convert.ToDecimal(txttotalissuedfabric.Text) / Convert.ToDecimal(txtconsuptoin.Text);
                    _percentagecalculate = _percentagecalculate / _cutqty;
                    _percentagecalculate1 = decimal.Round(_percentagecalculate, 2);

                    var getsizewiseqty = (from x in context.markerhitwiseplanninglists
                                          where x.markerid == Convert.ToInt32(txtpo_marker.Text) && x.pono == _pono1 && x.color == _color
                                          select x).ToList();
                    if (getsizewiseqty.Count() > 0)
                    {
                        for (int j = 0; j < getsizewiseqty.Count(); j++)
                        {
                            _actualqty = Convert.ToInt32(Convert.ToDecimal(_percentagecalculate1) * Convert.ToDecimal(getsizewiseqty[j].balanceqty));

                            var GETUPDATE = (from x in context.markerhitwiseplanninglists
                                             where x.markeritemid == Convert.ToInt32(getsizewiseqty[j].markeritemid)
                                             select x).ToList();
                            if (GETUPDATE.Count() > 0)
                            {
                                foreach (App_Code.markerhitwiseplanninglist m in GETUPDATE)
                                {
                                    m.isshortage = true;
                                    m.fabricshortage = txttotalissuedfabric.Text;
                                    m.percentage = _percentagecalculate1;
                                    m.balanceqty = (_actualqty);
                                    context.SubmitChanges();
                                }
                            }
                        }

                    }


                }
                MessageBox.Show("SHORATE QTY UPDATED, BALANCE QTY AWAITING TO BE CUT ");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to SENT MAIL record?", "Final Cutting Report?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                if (chkcutfinish.Checked == true) { update_cuttingfinishing(); }
                sendingmailtomerchandiser1(Convert.ToInt32(lblhitid.Text), _pono, final);
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            gvfinalcuttingreport.DataSource = null;
            if (checkBox4.Checked == true)
            {
                //gettableformatesize_SENDINGMAIL_finalcuttingreport(); 
                gettableformatesize_SENDINGMAIL_finalcuttingreport_newformate();
            }

        }

        private void checkBox4_CheckedChanged_1(object sender, EventArgs e)
        {

        }
        private void AddARow()
        {
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dataSet = new DataTable();
            //    DataTable table = new DataTable();




            //    DataColumn column1 = new DataColumn();
            //    column.DataType = Type.GetType("System.String");
            //    column.ColumnName = "PO NO";
            //    table.Columns.Add(column1);

            //    DataColumn column11 = new DataColumn();
            //    column.DataType = Type.GetType("System.String");
            //    column.ColumnName = "COLOR";
            //    table.Columns.Add(column11);


            //    DataColumn column111 = new DataColumn();
            //    column.DataType = Type.GetType("System.String");
            //    column.ColumnName = "Lay No";
            //    table.Columns.Add(column111);

            //    DataColumn column = new DataColumn();
            //    column.DataType = Type.GetType("System.String");
            //    column.ColumnName = "QTY";
            //    table.Columns.Add(column);

            //    App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //    var getlayer = (from x in context.cuttinglayerqtydetails
            //                    where x.markerid == Convert.ToInt32(txtpo_marker.Text)
            //                    select x.layno).Distinct().ToList();

            //    if (getlayer.Count() > 0)
            //    {
            //        for (int m = 0; m < getlayer.Count(); m++)
            //        {

            //            var getsize = (from x in context.cuttinglayerqtydetails
            //                           where x.markerid == Convert.ToInt32(txtpo_marker.Text) && x.layno == Convert.ToInt32(getlayer[m])
            //                           select new
            //                           {
            //                               x.size1,
            //                           }).Distinct().ToList();
            //            for (int j = 0; j < getsize.Count(); j++)
            //            {
            //                DataColumn column1111 = new DataColumn();
            //                column1.DataType = Type.GetType("System.String");
            //                column1.ColumnName = getsize[j].size1.Trim().ToUpper();
            //                table.Columns.Add(column1111);


            //                var getrowqty = (from x in context.cuttingfabricqtylists
            //                                 where x.pono == getsize[j].pono && x.color == getsize[j].color && x.layno == Convert.ToInt32(getlayer[m])
            //                                 select new
            //                                 {
            //                                     x.pono,
            //                                     x.color,
            //                                     x.qty,
            //                                 }).ToList();
            //                for (int jm = 0; jm < getrowqty.Count(); j++)
            //                {
            //                    DataRow newRow = table.NewRow();
            //                    newRow[0] = getrowqty[jm].qty;

            //                    table.Rows.Add(newRow);
            //                }

            //                gvcuttinglayerpaperreport.DataSource = table;

            //                Int32 _counter = 3;
            //                Int32 _cnt = 0;
            //                _cnt = getrowqty.Count();
            //                //16 rows
            //                int j1 = 1;
            //                Int32 _total = 0;
            //                _total = (_cnt * Convert.ToInt32(getsize.Count()));
            //                Int32 _break = 0;
            //                int c = 0;


            //                for (j1 = 1; j1 < (_total); j1++)
            //                {
            //                    c++;
            //                    if (_cnt == _break)
            //                    {
            //                        _counter++; _break = 0; j1 = 1;
            //                        if (_counter >= gvcuttinglayerpaperreport.Columns.Count) { break; }
            //                    }

            //                    //gvlaypaperqty.Rows[_counter + j1].Cells[_counter].Value = j1;
            //                    gvcuttinglayerpaperreport[_counter, (j1 - 1)].Value = c;

            //                    _break++;
            //                }
            //            }
            //            Common.gridcolor1(gvcuttinglayerpaperreport);

            //        }
            //        //DataTable data = GetDataTableFromDGV(gvcuttinglayerpaperreport);
            //        //merge = data;
            //        //merge = data;
            //        // Add the row to the rows collection.
            //    }
            //}
            //private DataTable GetDataTableFromDGV(DataGridView dgv)
            //{
            //    var dt = ((DataTable)dgv.DataSource).Copy();
            //    foreach (DataGridViewColumn column in dgv.Columns)
            //    {
            //        if (!column.Visible)
            //        {
            //            dt.Columns.Remove(column.Name);

            //        }
            //    }
            //    return dt;
        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void gvfinalcuttingreport_CellFormatting(object sender, DataGridViewCellFormattingEventArgs args)
        {


        }
        private void gvfinalcuttingreport_CellPainting(object sender, DataGridViewCellPaintingEventArgs args)
        {
            ////base.OnCellPainting(e);


            //// Ignore column and row headers and first row
            ////if (args.RowIndex < 1 || args.ColumnIndex < 0)
            ////    return;

            //if (IsRepeatedCellValue(args.RowIndex, args.ColumnIndex))
            //{
            //    args.AdvancedBorderStyle.Top =
            //       DataGridViewAdvancedCellBorderStyle.None;
            //}
            //else
            //{
            //    //args.AdvancedBorderStyle.Top = AdvancedCellBorderStyle.Top;
            //    args.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.Single;
            //}
        }

        private void gvfinalcuttingreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvfinalcuttingreport_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            //GIVEN TO FINAL HANDOVER TO BUYER - YELLOW

            //DataGridViewRow tblrow = gvfinalcuttingreport.Rows[e.RowIndex];

            //if (tblrow.Cells["type"].Value.ToString().ToUpper() == "[+/-]")
            //{
            //    if (Convert.ToInt32(gvfinalcuttingreport.Rows[e.RowIndex].Cells[0].Value) > 0) 
            //    {
            //        gvfinalcuttingreport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
            //    }
            //    else
            //    {
            //        gvfinalcuttingreport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Red;
            //    }
            //}
            ////else
            ////{

            ////    gvfinalcuttingreport.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;

            ////}
        }

        public void update_cuttingfinishing()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.SUMMARYREPORT_commonstock("cuttingfinish", Convert.ToInt32(txtpo_marker.Text));

        }
        private void button8_Click_1(object sender, EventArgs e)
        {


            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Final Cutting Report?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();
                dsmainprint = null;
                BAL_booking bal = new BAL_booking();
                dsmainprint = bal.GETPACKINGLISTbyhitidandponoinseam("finalcutqtyprint_markerqty", Convert.ToInt32(txtpo_marker.Text), _pono.Trim(), lblcolorname.Text.Trim());

                if (dsmainprint.Rows.Count > 0)
                {
                    if (chkcutfinish.Checked == true) { update_cuttingfinishing(); }
                    this.Text = "FABRIC FINAL  CUTTING REPORT ";
                    this.Enabled = true;

                    rptViewer r = new rptViewer();
                    r.View_Report("Copy of finalcuttingreport", "", dsmainprint, "L");
                    r.Show();
                }

                this.Text = "FABRIC FIANL CUTTING SECTION";
                this.Enabled = true;


            }
        }

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap bm = new Bitmap(this.gvfinalcuttingreport.Width, this.gvfinalcuttingreport.Height);
            gvfinalcuttingreport.DrawToBitmap(bm, new Rectangle(0, 0, this.gvfinalcuttingreport.Width, this.gvfinalcuttingreport.Height));
            e.Graphics.DrawImage(bm, 0, 0);
        }

        private void chkcutfinish_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void CHKINTERNALSECTION_CheckedChanged(object sender, EventArgs e)
        {
            //if (CHKINTERNALSECTION.Checked == true)
            //{
            //    //search button 


            //    BAL_booking bal = new BAL_booking();
            //    DataTable dt = new DataTable();
            //    dt = null;
            //    DataTable dt1 = new DataTable();
            //    dt1 = null;
            //    if (txtpo_marker.Text != "")
            //    {
            //        gvhitwiseqty.DataSource = null;
            //        dt = bal.IU_cuttingdept("NEWmaindetails", Convert.ToInt32(txtpo_marker.Text));

            //        if (CHKINTERNALSECTION.Checked == true)
            //        {
            //            dt = bal.IU_cuttingdept("newmaindetails1_INTERNALSECTION", Convert.ToInt32(txtpo_marker.Text));
            //        }

            //        if (dt.Rows.Count > 0)
            //        {
            //            // getlayno(_pono, Convert.ToInt32(lblhitid.Text));
            //            gvhitwiseqty.DataSource = dt;

            //        }
            //    }
            //    Common.gridcolor(gvhitwiseqty);

            //    bind_layersizewiseqtyBYMARKERID();

            //    AddARow();
            //}

        }

        private void button9_Click(object sender, EventArgs e)
        {
            bind_layersizewiseqty();
            layersummary();
            CUTTINGREPORT();

            gettableformatesize();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
