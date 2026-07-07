using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ACCOUNT
{
    public partial class TaxInvoice : Form
    {
        DataTable DTMAIN = new DataTable();
        public TaxInvoice()
        {
            InitializeComponent();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }


        private void bind_PAYMENTTERMS()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.getcontainerdetails("getpaymentdetails");
            if (dt.Rows.Count > 0)
            {
                ddlpaymentterms.DataSource = dt;
                ddlpaymentterms.DisplayMember = "paymentandterms";
                ddlpaymentterms.ValueMember = "paymentid";
            }
        }
        private void bind_portofdes()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            dt = balacc.getcustomerdetails("getportofdestination");
            ddlportofdestination.DataSource = dt;
            ddlportofdestination.DisplayMember = "portofdestination";
            ddlportofdestination.ValueMember = "portdesid";

        }

        private void TaxInvoice_Load(object sender, EventArgs e)
        {
            bind_portofloading();
            //readytoshipgoods();
            if (Common.factoryid == 3) { READYTOSHIPINVOICEBYZERO_India(); }
            else { READYTOSHIPINVOICEBYZERO(); }

            BIND_BANKNAME();
            bind_portofdes();
            bind_hscode(); BIND_brandnameonlyshipgoods();
            bind_PAYMENTTERMS();
            //getcustomerdetails();
            GETACCOUNTNAME(Convert.ToInt32(ddlbank.SelectedValue.ToString()));
            this.WindowState = FormWindowState.Maximized;
            txtyear.Text = DateTime.Now.Year.ToString();
            txtinvoiceno.Text = "0";
            txtdono.Text = "0";
            bind_deleverybrandname();
            bind_AdditionalCharges();
        }

        private void bind_AdditionalCharges()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = null;
            dt = balacc.checklist_pomislist1111("getadditionalchargeslist");
            if (dt.Rows.Count > 0)
            {
                cmbadditionalchg.DataSource = dt;
                cmbadditionalchg.DisplayMember = "additionalcharges";
                cmbadditionalchg.ValueMember = "otherchargeid";
            }

        }

        private void bind_deleverybrandname()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.getbranddeleverylist("getbranddeleverylist");
            if (dt.Rows.Count > 0)
            {
                cmbbranddelevername.DataSource = dt;
                cmbbranddelevername.DisplayMember = "brandname";
                cmbbranddelevername.ValueMember = "brandid";
            }
        }

        private void bind_hscode()
        {
            //    BO_MASTERCHART obj = new BO_MASTERCHART();
            //    BAL_MASTERCHART bal = new BAL_MASTERCHART();
            //    DataTable dt = new DataTable();
            //    dt = bal.getcontainerdetails("gethscodedetails");
            //    if (dt.Rows.Count > 0)
            //    {
            //        ddlhscode.DataSource = dt;
            //        ddlhscode.DisplayMember = "hscodenumber";
            //        ddlhscode.ValueMember = "hscodeid";
            //    }
        }

        private void rbteurotobuyer_CheckedChanged(object sender, EventArgs e)
        {
            if (rbteurotobuyer.Checked == true) { lblet.Text = "ET/"; }
            else if (rbtindiatobuyer.Checked == true) { lblet.Text = "ETI-P/"; }
        }

        private void rbtindiatobuyer_CheckedChanged(object sender, EventArgs e)
        {
            if (rbteurotobuyer.Checked == true) { lblet.Text = "ET/"; }
            else if (rbtindiatobuyer.Checked == true)
            {
                //GetIndiaInvoiceNumber
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.GetIndiaInvoiceNumber("GetIndiaInvoiceNumber");

                lblet.Text = "ETI-P/";
                txtinvoiceno.Text = dt.Rows[0][0].ToString();
                txtinvoiceno.ReadOnly = false;
            }
        }

        private void ddlbank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbank.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GETACCOUNTNAME(Convert.ToInt32(ddlbank.SelectedValue.ToString()));
            }
        }
        private void bind_portofloading()
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = null;
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            dt = balacc.getcustomerdetails("getportofloading");
            if (dt.Rows.Count > 0)
            {
                ddlportofloading.DataSource = dt;
                ddlportofloading.DisplayMember = "portofloading";
                ddlportofloading.ValueMember = "PORTID";

            }

        }

        private void GETACCOUNTNAME(int p)
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.GETACCOUNTNOBYBANKID("GETACCOUNTNOBYBANKID", p);
            if (dt.Rows.Count > 0)
            {
                txtaccountno.Text = dt.Rows[0]["ACCOUNTNO"].ToString();
                txtaddress.Text = dt.Rows[0]["bankaddress"].ToString();
                txtbankpoboxno.Text = dt.Rows[0]["bankpoboxno"].ToString();

            }
        }

        private void BIND_BANKNAME()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.ITEMWISEAVAILABELSTOCKLIST("GETBANKDETAILS");
            if (dt.Rows.Count > 0)
            {
                ddlbank.DataSource = dt;
                ddlbank.DisplayMember = "BANKNAME";
                ddlbank.ValueMember = "BANKID";

            }
        }

        
        private void BIND_brandnameonlyshipgoods()
        {
            //DataTable dt = new DataTable();
            //bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //dt = balacc.getcustomerdetails("getbrandnamelistonlyshppinggooods");
            //if (dt.Rows.Count > 0)
            //{
            //    ddlbrandname.DataSource = dt;
            //    ddlbrandname.DisplayMember = "BRANDNAME";
            //    ddlbrandname.ValueMember = "BRANDNAME";

            //}
        }
        private void READYTOSHIPINVOICEBYZERO()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.READYTOSHIPINVOICEBYZERO("READYTOSHIPINVOICEBYZERO");
            gvreadytoshipgoods.DataSource = dt; Common.gridcolor2(gvreadytoshipgoods);
            txttlamt.Text = "0";
        }
        private void READYTOSHIPINVOICEBYZERO_India()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.READYTOSHIPINVOICEBYZERO_India("READYTOSHIPINVOICEBYZERO_India");
            gvreadytoshipgoods.DataSource = dt; Common.gridcolor2(gvreadytoshipgoods);

        }
        public void readytoshipgoods()
        {
            //BO_MASTERCHART obj = new BO_MASTERCHART();
            //BAL_MASTERCHART bal = new BAL_MASTERCHART();
            //DataTable dt = new DataTable();
            //DataTable dtsum = new DataTable();
            //dt = bal.readytoshipgoodsdetails("readytoshipgoodsdetails_onlyshipgoods");
            //dtsum = bal.readytoshipgoodsdetails("readytoshipgoodsdetails_sum_READYTOSHIP");
            //if (dt.Rows.Count > 0)
            //{
            //    gvreadytoshipgoods.DataSource = dt;
            //    Common.gridcolor2(gvreadytoshipgoods);
            //    txtttlpack.Text = dtsum.Rows[0]["totalcrtn"].ToString();
            //    txttotalgw.Text = dtsum.Rows[0]["totalgw"].ToString();
            //    txtttlpcs.Text = dtsum.Rows[0]["totalpcs"].ToString();
            //    txttlamt.Text = dtsum.Rows[0]["ttlamt"].ToString();
            //}
        }

        private void ddlshipmode_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtawbno.Enabled = false;
            txtcontainerno.Enabled = false; txtcontainersize.Enabled = false;

            if (ddlshipmode.Text == "AIR")
            {
                txtawbno.Enabled = true;
            }
            else if (ddlshipmode.Text == "SEA")
            {
                txtcontainerno.Enabled = true; txtcontainersize.Enabled = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvreadytoshipgoods.Rows)
            {

                dr.Cells[0].Value = true;

            }


            string _currencyname = string.Empty;
            foreach (DataGridViewRow dr11 in gvreadytoshipgoods.Rows)
            {

                if (Convert.ToBoolean(dr11.Cells[0].Value) == true)
                {
                    _currencyname = Convert.ToString(dr11.Cells["currencyname"].Value.ToString());
                }
            }
            lblCurr.Text = _currencyname.ToString();
            lblCurr1.Text = _currencyname.ToString();
            lblCurr2.Text = _currencyname.ToString();
            lblCurr3.Text = _currencyname.ToString();
            lblCurr4.Text = _currencyname.ToString();
            if (CHKLANDMARK.Checked == true)
            {
                _currencyname = "AED"; lblCurr.Text = _currencyname.ToString();
                lblCurr1.Text = _currencyname.ToString();
                lblCurr2.Text = _currencyname.ToString();
                lblCurr3.Text = _currencyname.ToString();
                lblCurr4.Text = _currencyname.ToString();
            }

            Int32 _TTLPCS = 0;
            decimal _TTLAMT = decimal.Zero;
            Int32 _TTLCRTN = 0;
            decimal _TTLGW = decimal.Zero;
            RS_N2W1 rs = new RS_N2W1();
            BO_MASTERCHART obj = new BO_MASTERCHART();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dtsum = new DataTable();

            foreach (DataGridViewRow dr1 in gvreadytoshipgoods.Rows)
            {

                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {
                    //_bomitemid = Convert.ToInt32(dr1.Cells["POID"].Value.ToString());
                    //lblbomitemid.Text = dr1.Cells["BOMITEMID"].Value.ToString().Trim();

                    if (CHKLANDMARK.Checked == false)
                    {
                        dtsum = balacc.readytoshipgoodsdetails_sum_READYTOSHIPbyPOID("readytoshipgoodsdetails_sum_READYTOSHIPbyPOID", Convert.ToInt32(dr1.Cells["POID"].Value.ToString()));
                        if (dtsum.Rows.Count > 0)
                        {
                            try
                            {
                                //_TTLCRTN = _TTLCRTN + Convert.ToInt32(dtsum.Rows[0]["totalcrtn"].ToString());
                                //_TTLGW = _TTLGW + Convert.ToDecimal(dtsum.Rows[0]["totalgw"].ToString());
                                //_TTLPCS = _TTLPCS + Convert.ToInt32(dtsum.Rows[0]["totalpcs"].ToString());
                                //_TTLAMT = _TTLAMT + Convert.ToDecimal(dtsum.Rows[0]["ttlamt"].ToString());


                                _TTLCRTN = _TTLCRTN + Convert.ToInt32(dr1.Cells["TO"].Value.ToString());
                                _TTLGW = _TTLGW + Convert.ToDecimal(dr1.Cells["TTLGW"].Value.ToString());
                                _TTLPCS = _TTLPCS + Convert.ToInt32(dr1.Cells["SHIPQTY"].Value.ToString());
                                _TTLAMT = _TTLAMT + Convert.ToDecimal(dr1.Cells["TOTALAMT"].Value.ToString());



                            }
                            catch (Exception EXP)
                            {
                                MessageBox.Show(EXP.Message);
                                break;
                            }
                        }
                    }
                    else if (CHKLANDMARK.Checked == true)
                    {
                        //dtsum = balacc.readytoshipgoodsdetails_sum_READYTOSHIPbyPOID("readytoshipgooddetails_sum_landmark", Convert.ToInt32(dr1.Cells["POID"].Value.ToString()));
                        //if (dtsum.Rows.Count > 0)
                        //{
                        Int32 _MAX = 0;
                        Int32 _MIN = 0;
                        _MAX = Convert.ToInt32(dr1.Cells["TO"].Value.ToString());
                        _MIN = Convert.ToInt32(dr1.Cells["FROM"].Value.ToString());

                        _TTLCRTN = _TTLCRTN + ((_MAX + 1) - _MIN) + 1;
                        _TTLGW = _TTLGW + Convert.ToDecimal(dr1.Cells["TTLGW"].Value.ToString());
                        _TTLPCS = _TTLPCS + Convert.ToInt32(dr1.Cells["SHIPQTY"].Value.ToString());
                        _TTLAMT = _TTLAMT + Convert.ToDecimal(dr1.Cells["TOTALAMT"].Value.ToString());

                        //}
                        _TTLAMT = decimal.Round(_TTLAMT, 2);
                    }
                }

            }
            if (CHKLANDMARK.Checked == true)
            {
                _TTLAMT = _TTLAMT * Convert.ToDecimal(3.678);
            }
            _TTLAMT = decimal.Round(_TTLAMT, 2);
            _TTLCRTN = _TTLCRTN + 1;
            txtttlpack.Text = _TTLCRTN.ToString();
            txttotalgw.Text = _TTLGW.ToString();
            txtttlpcs.Text = _TTLPCS.ToString();
            txttlamt.Text = _TTLAMT.ToString();

            txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txttlamt.Text)).ToUpper();
        }

        private void CHKLANDMARK_CheckedChanged(object sender, EventArgs e)
        {
            RS_N2W1 rs = new RS_N2W1();
            BO_MASTERCHART obj = new BO_MASTERCHART();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            //dt = balacc.getinvoicedetailsbyinvoiceno("readytoshipgoodsdetails_onlyshipgoodsbybrandname", ddlbrandname.Text.Trim());
            READYTOSHIPINVOICEBYZERO();
            if (CHKLANDMARK.Checked == true)
            {
                dt = balacc.READYTOSHIPINVOICEBYZERO("readytoshipgoodsdetails_onlyshipgoodsbybrandname1111");
            }
            dtsum = balacc.READYTOSHIPINVOICEBYZERO("readytoshipgoodsdetails_sum_READYTOSHIPbybrandname");
            if (dt.Rows.Count > 0)
            {
                DTMAIN = dt;
                gvreadytoshipgoods.DataSource = dt;
                Common.gridcolor2(gvreadytoshipgoods);
                if (dtsum.Rows.Count > 0)
                {
                    txtttlpack.Text = dtsum.Rows[0]["totalcrtn"].ToString();
                    txttotalgw.Text = dtsum.Rows[0]["totalgw"].ToString();
                    txtttlpcs.Text = dtsum.Rows[0]["totalpcs"].ToString();
                    txttlamt.Text = dtsum.Rows[0]["ttlamt"].ToString();
                    if (txttlamt.Text == "") { txttlamt.Text = "0"; }
                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txttlamt.Text)).ToUpper();
                }
            }

        }

        private void CHKSET_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKSET.Checked == true)
            {
                BO_MASTERCHART obj = new BO_MASTERCHART();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.GetdubaiPoliceDetails("GetdubaiPoliceDetails");
                gvreadytoshipgoods.DataSource = dt;
                Common.gridcolor2(gvreadytoshipgoods);

            }
            else
            {
                READYTOSHIPINVOICEBYZERO();
            }
        }

        private void gvreadytoshipgoods_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (CHKSET.Checked == false)
            {
                RS_N2W1 rs = new RS_N2W1();
                BO_MASTERCHART obj = new BO_MASTERCHART();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dtsum = new DataTable();
                decimal _TTLAMT = decimal.Zero;
                Int32 _TTLPCS = 0;
                Int32 _TTLCRTN = 0;
                decimal _TTLGW = decimal.Zero;



                foreach (DataGridViewRow dr1 in gvreadytoshipgoods.Rows)
                {


                    if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                    {
                        //_bomitemid = Convert.ToInt32(dr1.Cells["POID"].Value.ToString());
                        //lblbomitemid.Text = dr1.Cells["BOMITEMID"].Value.ToString().Trim();

                        if (CHKLANDMARK.Checked == false)
                        {
                            dtsum = balacc.readytoshipgoodsdetails_sum_READYTOSHIPbyPOID("readytoshipgoodsdetails_sum_READYTOSHIPbyPOID", Convert.ToInt32(dr1.Cells["POID"].Value.ToString()));
                            if (dtsum.Rows.Count > 0)
                            {

                                //_TTLCRTN = _TTLCRTN + Convert.ToInt32(dtsum.Rows[0]["totalcrtn"].ToString());
                                //_TTLGW = _TTLGW + Convert.ToDecimal(dtsum.Rows[0]["totalgw"].ToString());
                                //_TTLPCS = _TTLPCS + Convert.ToInt32(dtsum.Rows[0]["totalpcs"].ToString());
                                //_TTLAMT = _TTLAMT + Convert.ToDecimal(dtsum.Rows[0]["ttlamt"].ToString());


                                _TTLCRTN = _TTLCRTN + ((Convert.ToInt32(dr1.Cells["TO"].Value.ToString()) - Convert.ToInt32(dr1.Cells["FROM"].Value.ToString())) + 1);
                                _TTLGW = _TTLGW + Convert.ToDecimal(dr1.Cells["TTLGW"].Value.ToString());
                                _TTLPCS = _TTLPCS + Convert.ToInt32(dr1.Cells["SHIPQTY"].Value.ToString());
                                _TTLAMT = _TTLAMT + Convert.ToDecimal(dr1.Cells["TOTALAMT"].Value.ToString());


                            }
                        }
                        else if (CHKLANDMARK.Checked == true)
                        {

                            //dtsum = balacc.readytoshipgoodsdetails_sum_READYTOSHIPbyPOID("readytoshipgooddetails_sum_landmark", Convert.ToInt32(dr1.Cells["POID"].Value.ToString()));
                            //if (dtsum.Rows.Count > 0)
                            {
                                //if (dtsum.Rows.Count > 0)
                                //{

                                _TTLCRTN = _TTLCRTN + Convert.ToInt32(dr1.Cells["TO"].Value.ToString());
                                _TTLGW = _TTLGW + Convert.ToDecimal(dr1.Cells["TTLGW"].Value.ToString());
                                _TTLPCS = _TTLPCS + Convert.ToInt32(dr1.Cells["SHIPQTY"].Value.ToString());
                                _TTLAMT = _TTLAMT + Convert.ToDecimal(dr1.Cells["TOTALaedAMT"].Value.ToString());

                                //}
                                _TTLAMT = decimal.Round(_TTLAMT, 2);
                            }
                        }
                    }


                }
                if (CHKLANDMARK.Checked == true)
                {
                    //_TTLAMT = _TTLAMT * Convert.ToDecimal(3.675);
                    //_TTLAMT = decimal.Round(_TTLAMT, 2);
                    txtttlpack.Text = _TTLCRTN.ToString();
                    txttotalgw.Text = _TTLGW.ToString();
                    txtttlpcs.Text = _TTLPCS.ToString();
                    txttlamt.Text = _TTLAMT.ToString();

                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txttlamt.Text)).ToUpper();
                }
                else
                {
                    _TTLAMT = decimal.Round(_TTLAMT, 2);
                    txtttlpack.Text = _TTLCRTN.ToString();
                    txttotalgw.Text = _TTLGW.ToString();
                    txtttlpcs.Text = _TTLPCS.ToString();
                    txttlamt.Text = _TTLAMT.ToString();

                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txttlamt.Text)).ToUpper();

                }
            }
            else
            {
                RS_N2W1 rs = new RS_N2W1();
                BO_MASTERCHART obj = new BO_MASTERCHART();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dtsum = new DataTable();
                decimal _TTLAMT = decimal.Zero;
                Int32 _TTLPCS = 0;
                Int32 _TTLCRTN = 0;
                decimal _TTLGW = decimal.Zero;

                foreach (DataGridViewRow dr1 in gvreadytoshipgoods.Rows)
                {


                    if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                    {
                        //_bomitemid = Convert.ToInt32(dr1.Cells["POID"].Value.ToString());
                        //lblbomitemid.Text = dr1.Cells["BOMITEMID"].Value.ToString().Trim();

                        if (CHKLANDMARK.Checked == false)
                        {
                            dtsum = balacc.getdubaipolicedetailsbyselection("getdubaipolicedetailsbyselection", Convert.ToInt32(dr1.Cells["pkitemid"].Value.ToString()));
                            if (dtsum.Rows.Count > 0)
                            {

                                _TTLCRTN = _TTLCRTN + ((Convert.ToInt32(dr1.Cells["ctn"].Value.ToString())));
                                _TTLGW = _TTLGW + Convert.ToDecimal(dr1.Cells["TTLGW"].Value.ToString());
                                _TTLPCS = _TTLPCS + Convert.ToInt32(dr1.Cells["SHIPQTY"].Value.ToString());
                                _TTLAMT = _TTLAMT + Convert.ToDecimal(dr1.Cells["TOTALAMT"].Value.ToString());


                            }
                        }
                    }


                }
                if (CHKLANDMARK.Checked == true)
                {
                    //_TTLAMT = _TTLAMT * Convert.ToDecimal(3.675);
                    //_TTLAMT = decimal.Round(_TTLAMT, 2);
                    txtttlpack.Text = _TTLCRTN.ToString();
                    txttotalgw.Text = _TTLGW.ToString();
                    txtttlpcs.Text = _TTLPCS.ToString();
                    txttlamt.Text = _TTLAMT.ToString();

                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txttlamt.Text)).ToUpper();
                }
                else
                {
                    _TTLAMT = decimal.Round(_TTLAMT, 2);
                    txtttlpack.Text = (_TTLCRTN / 2).ToString();
                    txttotalgw.Text = _TTLGW.ToString();
                    txtttlpcs.Text = (_TTLPCS).ToString();
                    txttlamt.Text = _TTLAMT.ToString();

                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txttlamt.Text)).ToUpper();

                }
            }


            string _currencyname = string.Empty;
            foreach (DataGridViewRow dr11 in gvreadytoshipgoods.Rows)
            {

                if (Convert.ToBoolean(dr11.Cells[0].Value) == true)
                {
                    _currencyname = Convert.ToString(dr11.Cells["currencyname"].Value.ToString());
                }
            }
            lblCurr.Text = _currencyname.ToString();
            lblCurr1.Text = _currencyname.ToString();
            lblCurr2.Text = _currencyname.ToString();
            lblCurr3.Text = _currencyname.ToString();
            lblCurr4.Text = _currencyname.ToString();
            if (CHKLANDMARK.Checked == true)
            {
                _currencyname = "AED"; lblCurr.Text = _currencyname.ToString();
                lblCurr1.Text = _currencyname.ToString();
                lblCurr2.Text = _currencyname.ToString();
                lblCurr3.Text = _currencyname.ToString();
                lblCurr4.Text = _currencyname.ToString();
            }
        }


        private void UPDATEREADYTOSHIPINVOICENO(Int32 _inVOICENO, Int32 _POID)
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            bal.UPDATEREADYTOSHIPINVOICENO("UPDATEREADYTOSHIPINVOICENO", _inVOICENO, _POID);

        }

        private void UPDATETRADINGNUMBERANDINVOICENO(Int32 _inVOICENO, Int32 _POID)
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            bal.UpdateTrandingNumberAndInvoiceno("UpdateTrandingNumberAndInvoiceno", _inVOICENO, _POID);

        }
        private bool Validation_Invoice()
        {
            bool flag = false;

            try
            {

                if (txtinvoiceno.Text.ToString().Trim() == "" || txtinvoiceno.Text.ToString().Trim() == null || txtinvoiceno.Text.ToString().Trim() == "0")
                {
                    MessageBox.Show("Required INVOICE NO !"); txtinvoiceno.Focus();
                }
                else if (txtttlpcs.Text.ToString().Trim() == "" || txtttlpcs.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PCS!"); txtttlpcs.Focus();
                }
                else if (txtttlpack.Text.ToString().Trim() == "" || txtttlpack.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required CARTON/HANGER DETAILS!"); txtttlpack.Focus();
                }
                else if (txtdono.Text.ToString().Trim() == "" || txtdono.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required DONO!"); txtdono.Focus();
                }

                else if (ddlcountryoforiginal.Text.ToString().Trim() == "" || ddlcountryoforiginal.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Country Of Original!"); ddlcountryoforiginal.Focus();
                }
                else
                {
                    flag = true;
                }

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void INVOICEPRINT()
        {
            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("You want to Print INVOICE?", "ACCOUNT INVOICE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();

                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                Int32 i = 0;
                //dtreport = dtmain;

                Int32 _lpoitemid = 0;

                string PATTERN = lblet.Text.Trim().ToUpper() + "" + txtinvoiceno.Text.Trim() + "/" + txtyear.Text.Trim().ToUpper();
                dtreport = bal.getinvoicedetailsbyinvoiceno("getinvoicedetailsbyinvoiceno", PATTERN.Trim());
                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;

                    rptViewer r = new rptViewer();
                    r.View_Report_PONO_ACCOUNT("accountinvoice", "", dtreport, "p");
                    r.Show();
                }

                this.Text = "ACCOUNT INVOICE";
                this.Enabled = true;

            }
        }
        public void InsertVatDataList(decimal _VatDiscount, Int32 _AccountInvoiceID, DateTime _datetime, decimal _VatAmt, decimal _ttlsalesexculidngamt
        , string _Currencyname)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            balacc.InsertVatDataList("InsertVatDataList", _VatDiscount, _AccountInvoiceID, DateTime.Now, Common.UserID, _VatAmt,_ttlsalesexculidngamt, _Currencyname, "", "", "", "");

        }

        public void INSERT_ADDITIONALCHARGES(string _additionname, Int32 _regid)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            balacc.INSERT_ADDITIONALCHARGES("INSERT_ADDITIONALCHARGES", Common.UserID, _additionname.ToUpper());
            MessageBox.Show("Data Updated Successfully..!");

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            //if (IsAllowedDate().Equals(true))
            //{


            if (Validation_Invoice().Equals(true))
            {
                RS_N2W1 rs = new RS_N2W1();
                //lbltotalqtyinword.Text = rs.changeNumericToWords(Convert.ToDouble(lbltotalpo.Text)).ToUpper();
                //lblttamtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(lbltotalamt.Text)).ToUpper();
                string _currencyname = string.Empty;
                decimal _GrossAmt = decimal.Zero;
                foreach (DataGridViewRow dr11 in gvreadytoshipgoods.Rows)
                {

                    if (Convert.ToBoolean(dr11.Cells[0].Value) == true)
                    {
                        _currencyname = Convert.ToString(dr11.Cells["currencyname"].Value.ToString());
                    }
                }
                lblCurr.Text = _currencyname.ToString();
                lblCurr1.Text = _currencyname.ToString();
                lblCurr2.Text = _currencyname.ToString();
                lblCurr3.Text = _currencyname.ToString();
                lblCurr4.Text = _currencyname.ToString();
                if (CHKLANDMARK.Checked == true)
                {
                    _currencyname = "AED"; lblCurr.Text = _currencyname.ToString();
                    lblCurr1.Text = _currencyname.ToString();
                    lblCurr2.Text = _currencyname.ToString();
                    lblCurr3.Text = _currencyname.ToString();
                    lblCurr4.Text = _currencyname.ToString();
                }

                //GENERATE INVOICE.. SP:insert_accountinvoice
                BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                //ddlbrandname

                objacc.Invoiceno = Convert.ToInt32(txtinvoiceno.Text.Trim());
                objacc.Invoicepattern = lblet.Text.Trim().ToUpper() + "" + txtinvoiceno.Text.Trim() + "/" + txtyear.Text.Trim().ToUpper();
                objacc.Datetime = Convert.ToDateTime(dtpinvoiceprintdate.Text.Trim());
                objacc.Bankid = Convert.ToInt32(ddlbank.SelectedValue.ToString());
                objacc.Customerid = Convert.ToInt32(cmbbranddelevername.SelectedValue.ToString());
                objacc.Byseaon = dtpbyseaon.Text.Trim();
                objacc.Paymentid = Convert.ToInt32(ddlpaymentterms.SelectedValue.ToString());
                objacc.Containernumber = txtcontainerno.Text.Trim().ToUpper();
                objacc.Containersize = txtcontainersize.Text.Trim().ToUpper();
                objacc.Vessel = txtvessel.Text.Trim().ToUpper();
                objacc.Voy = txtvoy.Text.Trim().ToUpper();
                objacc.Portid = Convert.ToInt32(ddlportofloading.SelectedValue.ToString());
                objacc.Year = DateTime.Now.Year.ToString();
                //objacc.Hscodeid = Convert.ToInt32(ddlhscode.SelectedValue.ToString());
                objacc.Totalpcs = Convert.ToInt32(txtttlpcs.Text);
                objacc.Totalamt = Convert.ToDecimal(txttlamt.Text);
                objacc.Shipmode = ddlshipmode.Text.Trim().ToUpper();
                objacc.Totalgrossweight = (txttotalgw.Text.Trim());
                objacc.Oprvalue = decimal.Zero;
                objacc.Regid = Common.UserID;
                objacc.Remark = txtremark.Text.Trim().ToUpper();
                objacc.Fcyid = Convert.ToInt32(Common.fcyid);
                objacc.Awbno = txtawbno.Text.Trim().ToUpper();
                objacc.Totalpacking = Convert.ToInt32(txtttlpack.Text);
                objacc.Portofdestination = ddlportofdestination.Text.Trim();
                objacc.Hdoverdate = Convert.ToDateTime(dtphandoverdate.Text.Trim());

                objacc.Totalgrossweight = txttotalgw.Text.Trim();
                objacc.Totalnw = txtttlnw.Text.Trim().ToUpper();
                objacc.Portofdestination = ddlportofdestination.Text.Trim().ToUpper();
                objacc.Totalpallat = txtpallats.Text.Trim().ToUpper();
                objacc.Iggorderno = txtiggorderno.Text.Trim().ToUpper();
                if (txtdono.Text.Trim() == "") { txtdono.Text = "0"; }
                objacc.Dono = Convert.ToInt32(txtdono.Text.Trim());

                objacc.DeleveryTerms = ddlpriceoption.Text.Trim();
                objacc.Backtobackinvoiceno = _txtbacktobackinvoice.Text.Trim().ToUpper();

                _GrossAmt = Convert.ToDecimal(txttlamt.Text);
                objacc.CountryOfOriginal = ddlcountryoforiginal.Text.Trim().ToUpper();
                objacc.Discount = Convert.ToDecimal(txtothercharge.Text);
                objacc.Discountvalue = Convert.ToDecimal(_txtAddtionalChargesAndDiscount.Text);
                if (rbtAdd.Checked == true)
                {
                    objacc.Operand = "ADD";
                }
                if (rbtLess.Checked == true)
                {
                    objacc.Operand = "LESS";
                }
                if (rbtAddValue.Checked == true)
                {
                    objacc.Operand = "ADDING VALUE ONLY";
                }

                if (rbtLessVal.Checked == true)
                {
                    objacc.Operand = "LESS VALUE ONLY";
                }

                objacc.Ctg = "-";
                if (rbtA.Checked == true) { objacc.Ctg = "A"; }
                if (rbtB.Checked == true) { objacc.Ctg = "B"; }

                objacc.Discountchargename = cmbadditionalchg.Text.Trim().ToUpper();
                objacc.Totalvolun = TXTTOTALVOLUMN.Text.Trim().ToUpper();
                objacc.Asnno = txtiggorderno.Text.Trim().ToUpper();
                objacc.Additionalchargename = "";
                objacc.Additionvalue = decimal.Zero;

                if (rbtB.Checked == true)
                {
                    objacc.Additionalchargename = cmbadditionalchg.Text.Trim().ToUpper();
                    objacc.Additionvalue = Convert.ToDecimal(_txtAddtionalChargesAndDiscount.Text.Trim());
                }

                objacc.Finalamt = Convert.ToDecimal(_txtNetAmountIncludingVat.Text.Trim());
                if (_currencyname.ToUpper() == "AED")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_txtNetAmountIncludingVat.Text.Trim())).ToUpper();
                }
                else if (_currencyname.ToUpper() == "GBP")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(_txtNetAmountIncludingVat.Text.Trim())).ToUpper();
                }
                else if (_currencyname.ToUpper() == "USD")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(_txtNetAmountIncludingVat.Text.Trim())).ToUpper();
                }
                else if (CHKLANDMARK.Checked == true)
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_txtNetAmountIncludingVat.Text.Trim())).ToUpper();
                }
                try
                {


                    if (rbteurotobuyer.Checked == true) { objacc.INVOICETYEP = "ACCOUNT EXPORT INVOICE"; }
                    if (rbtindiatobuyer.Checked == true) { objacc.INVOICETYEP = "INDIA TO BUYER"; }
                    objacc.Amtinword = txtAmtinword.Text.ToUpper();



                    DataTable dt = new DataTable();
                    dt = balacc.insert_accountinvoice("insert_accountinvoice", objacc);
                    Int32 _accountid = 0;
                    _accountid = Convert.ToInt32(dt.Rows[0][0].ToString());

                    InsertVatDataList(Convert.ToDecimal(txtAdditionalVatPer.Text.Trim()), _accountid, DateTime.Now, Convert.ToDecimal(_txtVatAmt.Text.Trim()), Convert.ToDecimal(_txtTotalSaleExcludingVat.Text.Trim()), lblCurr.Text.Trim());


                    if (dt.Rows.Count > 0)
                    {
                        if (CHKLANDMARK.Checked == false)
                        {
                            foreach (DataGridViewRow dr1 in gvreadytoshipgoods.Rows)
                            {
                                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                                {
                                    string _shipmode = string.Empty;
                                    _shipmode = dr1.Cells["shipmode"].Value.ToString();
                                    if (_shipmode.Trim() != "")
                                    {

                                        balacc.updateinvoiceno1_shipmode("updateinvoiceno", Convert.ToInt32(dr1.Cells["poid"].Value.ToString()), objacc.Invoicepattern, objacc.Invoiceno, _shipmode.Trim());
                                        UPDATEREADYTOSHIPINVOICENO(Convert.ToInt32(txtinvoiceno.Text.Trim()), Convert.ToInt32(dr1.Cells["poid"].Value.ToString()));
                                    }
                                    else
                                    {
                                        balacc.updateinvoiceno1_shipmode_withoushipmode("updateinvoiceno_withoushipmode", Convert.ToInt32(dr1.Cells["poid"].Value.ToString()), objacc.Invoicepattern, objacc.Invoiceno);
                                        UPDATEREADYTOSHIPINVOICENO(Convert.ToInt32(txtinvoiceno.Text.Trim()), Convert.ToInt32(dr1.Cells["poid"].Value.ToString()));
                                    }
                                }
                            }
                        }
                        else
                        {
                            foreach (DataGridViewRow dr1 in gvreadytoshipgoods.Rows)
                            {

                                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                                {

                                    balacc.updateinvoiceno11("updateinvoiceno1", Convert.ToInt32(dr1.Cells["poid"].Value.ToString()), objacc.Invoicepattern, objacc.Invoiceno, Convert.ToInt32(dr1.Cells["locationid"].Value.ToString()));
                                    UPDATEREADYTOSHIPINVOICENO(Convert.ToInt32(txtinvoiceno.Text.Trim()), Convert.ToInt32(dr1.Cells["poid"].Value.ToString()));
                                }
                            }
                        }


                        MessageBox.Show("Data Entered Successfully..!");
                        BIND_brandnameonlyshipgoods();
                        //INVOICEPRINT();
                        txtvoy.Text = "";
                        txtremark.Text = "";
                        txtvessel.Text = "";
                        txtawbno.Text = "";
                        ACCOUNT.ACCOUNT_VIEW V = new ACCOUNT_VIEW();
                        V._INVOICENO = Convert.ToInt32(txtinvoiceno.Text.Trim());
                        V.Show(); this.Close();

                    }
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
            //}
        }

        private void chkadditionalcharge_CheckedChanged(object sender, EventArgs e)
        {
            //lblAdditinalChargeAndDiscount.Text = "AddtionalCharges/Discount ";
            //if (chkadditionalcharge.Checked == true) { pnladditionalcharge.Enabled = true; CalculationValuesInvoice(); }
            //else if (chkadditionalcharge.Checked == false) { pnladditionalcharge.Enabled = false; txtothercharge.Text = "0"; CalculationValuesInvoice(); }

        }
        public void CalculationValuesInvoice()
        {
            decimal _othercharges = decimal.Zero;
            decimal _Vatcharges = decimal.Zero;
            decimal _AdditionChgAmt = decimal.Zero;
            decimal _VatChgAmt = decimal.Zero;
            _txtAddtionalChargesAndDiscount.Text = "0";
            _txtVatAmt.Text = "0";
            _txtNetAmountIncludingVat.Text = "0";
            if (_txtTotalSaleExcludingVat.Text == "") _txtTotalSaleExcludingVat.Text = "0";
            _txtTotalSaleExcludingVat.Text = txttlamt.Text;
            if (rbtB.Checked == true)
            {
                if (rbtAdd.Checked == true)
                {

                    _othercharges = Convert.ToDecimal(100.00) + Convert.ToDecimal(txtothercharge.Text);
                    _othercharges = _othercharges / 100;
                    _AdditionChgAmt = _othercharges * Convert.ToDecimal(txttlamt.Text.Trim());
                    _AdditionChgAmt = _AdditionChgAmt - Convert.ToDecimal(txttlamt.Text.Trim());
                    _AdditionChgAmt = decimal.Round(_AdditionChgAmt, 2);
                    _txtAddtionalChargesAndDiscount.Text = _AdditionChgAmt.ToString();
                    _txtTotalSaleExcludingVat.Text = Convert.ToString(Convert.ToDecimal(txttlamt.Text.Trim()) + Convert.ToDecimal(_txtAddtionalChargesAndDiscount.Text.Trim()));

                }
                else if (rbtLess.Checked == true)

                {
                    _othercharges = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtothercharge.Text);
                    _othercharges = _othercharges / 100;
                    _AdditionChgAmt = _othercharges * Convert.ToDecimal(txttlamt.Text.Trim());
                    _AdditionChgAmt = Convert.ToDecimal(txtothercharge.Text) * Convert.ToDecimal(txttlamt.Text.Trim());
                    _AdditionChgAmt = _AdditionChgAmt / 100;
                    _AdditionChgAmt = decimal.Round(_AdditionChgAmt, 2);
                    _txtAddtionalChargesAndDiscount.Text = _AdditionChgAmt.ToString();
                    _txtTotalSaleExcludingVat.Text = Convert.ToString(Convert.ToDecimal(txttlamt.Text.Trim()) - Convert.ToDecimal(_txtAddtionalChargesAndDiscount.Text.Trim()));

                }
                else if (rbtAddValue.Checked == true)

                {
                    _othercharges = Convert.ToDecimal(txtothercharge.Text);
                    _AdditionChgAmt = _othercharges;
                    _AdditionChgAmt = decimal.Round(_AdditionChgAmt, 2);
                    _txtAddtionalChargesAndDiscount.Text = _AdditionChgAmt.ToString();
                    _txtTotalSaleExcludingVat.Text = Convert.ToString(Convert.ToDecimal(txttlamt.Text.Trim()) + Convert.ToDecimal(_txtAddtionalChargesAndDiscount.Text.Trim()));
                    

                }

                else if (rbtLessVal.Checked == true)

                {
                    _othercharges = Convert.ToDecimal(txtothercharge.Text);
                    _AdditionChgAmt = _othercharges;
                    _AdditionChgAmt = decimal.Round(_AdditionChgAmt, 2);
                    _txtAddtionalChargesAndDiscount.Text = _AdditionChgAmt.ToString();
                    _txtTotalSaleExcludingVat.Text = Convert.ToString(Convert.ToDecimal(txttlamt.Text.Trim()) - Convert.ToDecimal(_txtAddtionalChargesAndDiscount.Text.Trim()));

                }

            }
            _txtTotalSaleExcludingVat.BackColor = Color.Lavender;
            if (Convert.ToDecimal(_txtTotalSaleExcludingVat.Text) < 0)
            {
                _txtTotalSaleExcludingVat.BackColor = Color.OrangeRed;
            }

            _Vatcharges = Convert.ToDecimal(100.00) + Convert.ToDecimal(txtAdditionalVatPer.Text);
            _Vatcharges = _Vatcharges / 100;
            _VatChgAmt = _Vatcharges * Convert.ToDecimal(_txtTotalSaleExcludingVat.Text.Trim());
            _VatChgAmt = _VatChgAmt - Convert.ToDecimal(_txtTotalSaleExcludingVat.Text.Trim());
            _VatChgAmt = decimal.Round(_VatChgAmt, 2);
            _txtVatAmt.Text = _VatChgAmt.ToString();

            RS_N2W1 rs = new RS_N2W1();

            _txtNetAmountIncludingVat.Text = Convert.ToString(Convert.ToDecimal(_txtTotalSaleExcludingVat.Text) + Convert.ToDecimal(_txtVatAmt.Text));

            if (lblCurr.Text.ToUpper() == "AED")
            {
                txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_txtNetAmountIncludingVat.Text.Trim())).ToUpper();
            }
            else if (lblCurr.Text.ToUpper() == "GBP")
            {
                txtAmtinword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(_txtNetAmountIncludingVat.Text.Trim())).ToUpper();
            }
            else if (lblCurr.Text.ToUpper() == "USD")
            {
                txtAmtinword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(_txtNetAmountIncludingVat.Text.Trim())).ToUpper();
            }
            else if (CHKLANDMARK.Checked == true)
            {
                txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_txtNetAmountIncludingVat.Text.Trim())).ToUpper();
            }
            if (rbtAdd.Checked == true)
            {
                lblAdditinalChargeAndDiscount.Text = cmbadditionalchg.Text.ToUpper() + " " + txtothercharge.Text.ToUpper() + "%";
            }
            if (rbtLess.Checked == true)
            {
                lblAdditinalChargeAndDiscount.Text = cmbadditionalchg.Text.ToUpper() + " " + txtothercharge.Text.ToUpper() + "%";
            }


            if (rbtAddValue.Checked == true)
            {
                lblAdditinalChargeAndDiscount.Text = cmbadditionalchg.Text.ToUpper() + " " + txtothercharge.Text.ToUpper() + " Value Adding";
            }


            if (rbtLessVal.Checked == true)
            {
                lblAdditinalChargeAndDiscount.Text = cmbadditionalchg.Text.ToUpper() + " " + txtothercharge.Text.ToUpper() + " Value Less";
            }
        }
        private void txtothercharge_TextChanged(object sender, EventArgs e)
        {
            CalculationValuesInvoice();
        }

        private void tabPage6_Click(object sender, EventArgs e)
        {

        }

        private void txtAdditionalVatPer_TextChanged(object sender, EventArgs e)
        {
            CalculationValuesInvoice();
        }

        private void ddlarithmatic_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculationValuesInvoice();
        }

        private void cmbadditionalchg_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculationValuesInvoice();
        }

        private void gvreadytoshipgoods_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvreadytoshipgoods_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvreadytoshipgoods.IsCurrentCellDirty)
            {
                gvreadytoshipgoods.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            INSERT_ADDITIONALCHARGES(txtadditionalcharges.Text.Trim().ToUpper(), Common.UserID);
            bind_AdditionalCharges();
        }

        private void rbtAdd_CheckedChanged(object sender, EventArgs e)
        {
            LBLCTG.Text = "";
            if (rbtAdd.Checked == true)
            {
                LBLCTG.Text = "ADD (%)";
            }
            else if (rbtLess.Checked == true)
            {
                LBLCTG.Text = "Less (%)";
            }
            else if (rbtAddValue.Checked == true)
            {
                LBLCTG.Text = "Adding Value Only";
            }


            else if (rbtLessVal.Checked == true)
            {
                LBLCTG.Text = "Less Value Only";
            }
            CalculationValuesInvoice();
        }

        private void rbtLess_CheckedChanged(object sender, EventArgs e)
        {
            LBLCTG.Text = "";
            if (rbtAdd.Checked == true)
            {
                LBLCTG.Text = "ADD (%)";
            }
            else if (rbtLess.Checked == true)
            {
                LBLCTG.Text = "Less (%)";
            }
            else if (rbtAddValue.Checked == true)
            {
                LBLCTG.Text = "Adding Value Only";
            }


            else if (rbtLessVal.Checked == true)
            {
                LBLCTG.Text = "Less Value Only";
            }
            CalculationValuesInvoice();
        }

        private void rbtValue_CheckedChanged(object sender, EventArgs e)
        {
            LBLCTG.Text = "";
            if (rbtAdd.Checked == true)
            {
                LBLCTG.Text = "ADD (%)";
            }
            else if (rbtLess.Checked == true)
            {
                LBLCTG.Text = "Less (%)";
            }
            else if (rbtAddValue.Checked == true)
            {
                LBLCTG.Text = "Adding Value Only";
            }
            else if (rbtLessVal.Checked == true)
            {
                LBLCTG.Text = "Less Value Only";
            }
            CalculationValuesInvoice();
        }

        private void rbtA_CheckedChanged(object sender, EventArgs e)
        {
            pnladditionalcharge.Enabled = false;
            if (rbtA.Checked == true)
            {
                pnladditionalcharge.Enabled = false;
                CalculationValuesInvoice();
            }
            if (rbtB.Checked == true)
            {
                pnladditionalcharge.Enabled = true;
                CalculationValuesInvoice();
            }

        }

        private void rbtB_CheckedChanged(object sender, EventArgs e)
        {
            pnladditionalcharge.Enabled = false;
            if (rbtA.Checked == true)
            {
                pnladditionalcharge.Enabled = false; CalculationValuesInvoice();
            }
            if (rbtB.Checked == true)
            {
                pnladditionalcharge.Enabled = true; CalculationValuesInvoice();
            }
        }

        private void rbtLessVal_CheckedChanged(object sender, EventArgs e)
        {
            LBLCTG.Text = "";
            if (rbtAdd.Checked == true)
            {
                LBLCTG.Text = "ADD (%)";
            }
            else if (rbtLess.Checked == true)
            {
                LBLCTG.Text = "Less (%)";
            }
            else if (rbtAddValue.Checked == true)
            {
                LBLCTG.Text = "Adding Value Only";
            }

            else if (rbtLessVal.Checked == true)
            {
                LBLCTG.Text = "Less Value Only";
            }
            CalculationValuesInvoice();

        }

        private void txtinvoiceno_Leave(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            try
            {
                dt = balacc.checkinvoiceexistorno("checkinvoiceexistorno", Convert.ToInt32(txtinvoiceno.Text.Trim()), DateTime.Now.Year.ToString());
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show(txtinvoiceno.Text.ToUpper() + "  INVOICE ALREADY EXIST...!", "DUPLICATION NOT ALLOWED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtinvoiceno.Text = ""; txtinvoiceno.Focus();
                }
            }
            catch (Exception EXP)
            {
                MessageBox.Show(EXP.Message);
                txtinvoiceno.Focus();
            }


        }
    }
}
