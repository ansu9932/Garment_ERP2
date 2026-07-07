using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace garment_erp2.ACCOUNT
{
    public partial class accountinvoice : Form
    {
        DataTable DTMAIN = new DataTable();
        public accountinvoice()
        {
            InitializeComponent();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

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
        private void accountinvoice_Load(object sender, EventArgs e)
        {
            bind_portofloading();
            //readytoshipgoods();
            if (Common.factoryid == 3) { READYTOSHIPINVOICEBYZERO_India(); }
            else { READYTOSHIPINVOICEBYZERO(); }

            BIND_BANKNAME();
            bind_portofdes();
            bind_hscode(); BIND_brandnameonlyshipgoods();
            bind_PAYMENTTERMS(); getcustomerdetails();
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

        private void ddlbank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbank.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GETACCOUNTNAME(Convert.ToInt32(ddlbank.SelectedValue.ToString()));
            }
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


        private void btncontainer_Click(object sender, EventArgs e)
        {
            //BO_MASTERCHART obj = new BO_MASTERCHART();
            //BAL_MASTERCHART bal = new BAL_MASTERCHART();
            //DataTable dt = new DataTable();
            //obj.CONTAINERNO = txtcontainerno.Text.Trim().ToUpper();
            //obj.CONTAINERSIZE = txtcontainersize.Text.Trim().ToUpper();
            //obj.Datetime = DateTime.Now;
            //obj.REGID = Common.UserID;
            //try
            //{
            //    bal.insertcontainerdetails("insertcontainerdetails", obj);

            //}
            //catch (Exception exp)
            //{
            //    MessageBox.Show(exp.Message);
            //}


        }

        private void btnpayment_Click(object sender, EventArgs e)
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            obj.PAYMENTTERMS = TXTPAYMENTTERMS.Text.Trim().ToUpper();
            obj.Datetime = DateTime.Now;
            obj.REGID = Common.UserID;
            try
            {
                bal.insert_paymentdetails("insert_paymentdetails", obj);
                bind_PAYMENTTERMS();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }


        private void getcustomerdetails()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = balacc.getcustomerdetails("getcustomerdetails");
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandid";
            }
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
                else
                {
                    flag = true;
                }

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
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
                decimal _AdditionChgAmt = decimal.Zero;
                decimal _DiscountChgAmt = decimal.Zero;
                foreach (DataGridViewRow dr11 in gvreadytoshipgoods.Rows)
                {

                    if (Convert.ToBoolean(dr11.Cells[0].Value) == true)
                    {
                        _currencyname = Convert.ToString(dr11.Cells["currencyname"].Value.ToString());
                    }
                }
                if (CHKLANDMARK.Checked == true) { _currencyname = "AED"; }

                //GENERATE INVOICE.. SP:insert_accountinvoice
                BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                //ddlbrandname

                objacc.Invoiceno = Convert.ToInt32(txtinvoiceno.Text.Trim());
             //   DateTime dt1 = Convert.ToDateTime(txtyear.Text.Trim().ToUpper());
             //   string yy= DateTime.Now.Year.ToString("yy");

               // objacc.Invoicepattern = lblet.Text.Trim().ToUpper() + "" + txtinvoiceno.Text.Trim()+ yy + "/" + txtyear.Text.Trim().ToUpper();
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
                decimal _discount = decimal.Zero;
                decimal _finalamt = decimal.Zero;
                objacc.Iggorderno = txtiggorderno.Text.Trim().ToUpper();
                if (txtdono.Text.Trim() == "") { txtdono.Text = "0"; }
                objacc.Dono = Convert.ToInt32(txtdono.Text.Trim());

                objacc.DeleveryTerms = ddlpriceoption.Text.Trim();
                objacc.Backtobackinvoiceno = _txtbacktobackinvoice.Text.Trim().ToUpper();

                objacc.Finalamt = Convert.ToDecimal(txttlamt.Text);
                _GrossAmt = Convert.ToDecimal(txttlamt.Text);
                objacc.CountryOfOriginal = ddlcountryoforiginal.Text.Trim().ToUpper();
                //txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txttlamt.Text)).ToUpper();

                //objacc.Amtinword = txtAmtinword.Text.Trim().ToUpper();
                _finalamt = objacc.Finalamt;
                if (txtdiscount.Text == "") { txtdiscount.Text = "0"; }
                if (Convert.ToDecimal(txtdiscount.Text) > 0)
                {
                    if (chkDiscnt.Checked == true)
                    {
                        if (ddlarithmatic.Text == "ADD")
                        {
                            //_discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtdiscount.Text);
                            //_discount = _discount / 100;
                            //_finalamt = _discount * Convert.ToDecimal(objacc.Totalamt);

                            objacc.Discount = Convert.ToDecimal(txtdiscount.Text);
                            objacc.Discountvalue = Convert.ToDecimal(txtdiscount.Text);
                            objacc.Discountvalue = decimal.Round(objacc.Discountvalue, 2);
                            objacc.Operand = "ADD";

                            _DiscountChgAmt = objacc.Discountvalue;
                            _DiscountChgAmt = decimal.Round(_DiscountChgAmt, 2);

                            //_DiscountChgAmt = _GrossAmt + objacc.Discountvalue;
                            //txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_DiscountChgAmt)).ToUpper();

                        }
                        else
                        {
                            objacc.Operand = "LESS";
                            _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtdiscount.Text);
                            _discount = _discount / 100;
                            _DiscountChgAmt = _discount * Convert.ToDecimal(_GrossAmt);
                            objacc.Discount = Convert.ToDecimal(txtdiscount.Text);
                            objacc.Discountvalue = Convert.ToDecimal(txtdiscount.Text) * Convert.ToDecimal(_GrossAmt);
                            objacc.Discountvalue = objacc.Discountvalue / 100;
                            objacc.Discountvalue = decimal.Round(objacc.Discountvalue, 2);

                            _DiscountChgAmt = objacc.Discountvalue;
                            _DiscountChgAmt = decimal.Round(_DiscountChgAmt, 2);


                            //objacc.Finalamt = objacc.Totalamt - objacc.Discountvalue;
                            //objacc.Finalamt = decimal.Round(objacc.Finalamt, 2);
                            //txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(objacc.Finalamt)).ToUpper();

                        }
                    }
                }

                decimal _othercharges = decimal.Zero;
                rs = new RS_N2W1();
                if (chkadditionalcharge.Checked == true)
                {
                    if (txtothercharge.Text != "")
                    {
                        objacc.Operand = "ADD";
                        _othercharges = Convert.ToDecimal(100.00) + Convert.ToDecimal(txtothercharge.Text);
                        _othercharges = _othercharges / 100;
                        _AdditionChgAmt = _othercharges * Convert.ToDecimal(_GrossAmt);
                        _AdditionChgAmt = _AdditionChgAmt - _GrossAmt;
                        _AdditionChgAmt = decimal.Round(_AdditionChgAmt, 2);
                        objacc.AdditionalChgAmt = _AdditionChgAmt;
                        //objacc.Finalamt = _finalamt;

                        //_AdditionChgAmt = objacc.AdditionalChgAmt;



                        //txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(objacc.Finalamt)).ToUpper();
                    }
                }

                if (chkDiscnt.Checked == true)
                {
                    if (ddlarithmatic.Text == "ADD")
                    {
                        objacc.Finalamt = objacc.Finalamt + _DiscountChgAmt;
                    }
                    else
                    { objacc.Finalamt = objacc.Finalamt - _DiscountChgAmt; }
                }
                objacc.Finalamt = objacc.Finalamt + _AdditionChgAmt;

                objacc.Discountchargename = txtdiscountname.Text.Trim().ToUpper();
                objacc.Totalvolun = TXTTOTALVOLUMN.Text.Trim().ToUpper();
                objacc.Asnno = txtiggorderno.Text.Trim().ToUpper();
                objacc.Additionalchargename = "";
                objacc.Additionvalue = decimal.Zero;

                if (chkadditionalcharge.Checked == true)
                {
                    objacc.Additionalchargename = cmbadditionalchg.Text.Trim().ToUpper();
                    objacc.Additionvalue = Convert.ToDecimal(txtothercharge.Text.Trim());
                }


                if (_currencyname.ToUpper() == "AED")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(objacc.Finalamt)).ToUpper();
                }
                else if (_currencyname.ToUpper() == "GBP")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(objacc.Finalamt)).ToUpper();
                }
                else if (_currencyname.ToUpper() == "USD")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(objacc.Finalamt)).ToUpper();
                }
                else if (CHKLANDMARK.Checked == true)
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(objacc.Finalamt)).ToUpper();
                }
                try
                {


                    if (rbteurotobuyer.Checked == true) { objacc.INVOICETYEP = "ACCOUNT EXPORT INVOICE"; }
                    if (rbtindiatobuyer.Checked == true) { objacc.INVOICETYEP = "INDIA TO BUYER"; }
                    objacc.Amtinword = txtAmtinword.Text.ToUpper();



                    DataTable dt = new DataTable();
                    dt = balacc.insert_accountinvoice("insert_accountinvoice", objacc);
                    if (chktranding.Checked == true)
                    {
                        UPDATETRADINGNUMBERANDINVOICENO(Convert.ToInt32(txtinvoiceno.Text.Trim()), Convert.ToInt32(_TXTTRANDINGNO.Text.Trim()));
                    }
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

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnprint_Click(object sender, EventArgs e)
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
                //ASOS AND TOPMAN INVOICE
                //MATALEN AND FARAH INVOICE
                //IGG INVOICE
                //LANDMARK INVOICE 

                string PATTERN = lblet.Text.Trim().ToUpper() + "" + txtinvoiceno.Text.Trim() + "/" + txtyear.Text.Trim().ToUpper();

                dtreport = bal.getinvoicedetailsbyinvoiceno("getinvoicedetailsbyinvoiceno", PATTERN.Trim());
                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;
                    if (cmbinvoiceoption.Text == "IGG INVOICE")
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report_PONO_ACCOUNT("IGGACCOUNTINVOICE", "", dtreport, "p");
                        r.Show();

                    }
                    else
                    {
                        if (dtreport.Rows[0]["shipmode"].ToString() == "AIR")
                        {

                            if (cmbinvoiceoption.Text == "ASOSANDTOPMANINVOICE")
                            {
                                if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNT"].ToString()) > 0)
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("TOPMANWITHDISCOUNT_AIR", "", dtreport, "p");
                                    r.Show();
                                }
                                else
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("TOPMANWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                    r.Show();
                                }
                            }

                            else if (cmbinvoiceoption.Text == "MATALENANDFARAH INVOICE")
                            {

                                if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNT"].ToString()) > 0)
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("FARAHANDMATALENDISCOUNT_AIR", "", dtreport, "p");
                                    r.Show();
                                }
                                else
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("FARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                    r.Show();
                                }
                            }
                        }




                        if (dtreport.Rows[0]["shipmode"].ToString() == "SEA")
                        {

                            if (cmbinvoiceoption.Text == "ASOSANDTOPMANINVOICE")
                            {
                                if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNT"].ToString()) > 0)
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("TOPMANWITHDISCOUNT_SEA", "", dtreport, "p");
                                    r.Show();
                                }
                                else
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("TOPMANWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                    r.Show();
                                }
                            }

                            else if (cmbinvoiceoption.Text == "MATALENANDFARAH INVOICE")
                            {

                                if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNT"].ToString()) > 0)
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("FARAHANDMATALENDISCOUNT_SEA", "", dtreport, "p");
                                    r.Show();
                                }
                                else
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("FARAHANDMATALENWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                    r.Show();
                                }
                            }
                        }
                    }

                }

                this.Text = "ACCOUNT INVOICE";
                this.Enabled = true;

            }
        }

        private void ddlbrandname_SelectedIndexChanged(object sender, EventArgs e)
        {
            //RS_N2W1 rs = new RS_N2W1();
            //BO_MASTERCHART obj = new BO_MASTERCHART();
            //bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //DataTable dt = new DataTable();
            //DataTable dtsum = new DataTable();
            //dt = balacc.getinvoicedetailsbyinvoiceno("readytoshipgoodsdetails_onlyshipgoodsbybrandname", ddlbrandname.Text.Trim());
            //if (CHKLANDMARK.Checked == true)
            //{
            //    dt = balacc.getinvoicedetailsbyinvoiceno("readytoshipgoodsdetails_onlyshipgoodsbybrandname1111", ddlbrandname.Text.Trim());
            //}
            //dtsum = balacc.getinvoicedetailsbyinvoiceno("readytoshipgoodsdetails_sum_READYTOSHIPbybrandname", ddlbrandname.Text.Trim());
            //if (dt.Rows.Count > 0)
            //{
            //    DTMAIN = dt;
            //    gvreadytoshipgoods.DataSource = dt;
            //    Common.gridcolor2(gvreadytoshipgoods);
            //    if (dtsum.Rows.Count > 0)
            //    {
            //        txtttlpack.Text = dtsum.Rows[0]["totalcrtn"].ToString();
            //        txttotalgw.Text = dtsum.Rows[0]["totalgw"].ToString();
            //        txtttlpcs.Text = dtsum.Rows[0]["totalpcs"].ToString();
            //        txttlamt.Text = dtsum.Rows[0]["ttlamt"].ToString();
            //        if (txttlamt.Text == "") { txttlamt.Text = "0"; }
            //        txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txttlamt.Text)).ToUpper();
            //    }
            //}

        }

        private void btnportofdestination_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            objacc.Portofdestination = txtportofdes.Text.Trim().ToUpper();
            objacc.Datetime = DateTime.Now;
            objacc.Regid = Common.UserID;
            try
            {
                balacc.insert_portofdestination("insert_portofdestination", objacc);
                bind_portofdes();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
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

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void txtdiscount_TextChanged(object sender, EventArgs e)
        {
            //decimal _discount = decimal.Zero;
            //decimal _finalamt = decimal.Zero;
            //RS_N2W1 rs = new RS_N2W1();
            //if (CHKLANDMARK.Checked == true)
            //{
            //    _discount = Convert.ToDecimal(100.00) + Convert.ToDecimal(txtdiscount.Text);
            //    _discount = _discount / 100;
            //    _finalamt = _discount * Convert.ToDecimal(txttlamt.Text);
            //    _finalamt = decimal.Round(_finalamt, 2);
            //    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_finalamt)).ToUpper();
            //}
            //else if (txtdiscount.Text != "")
            //{
            //    _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtdiscount.Text);
            //    _discount = _discount / 100;
            //    _finalamt = _discount * Convert.ToDecimal(txttlamt.Text);
            //    _finalamt = decimal.Round(_finalamt, 2);
            //    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_finalamt)).ToUpper();
            //}
            //txttlamt.Text = _finalamt.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //insert_hscode
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.hscodedetail hs = new garment_erp2.App_Code.hscodedetail()
            {
                hscode = textBox4.Text.Trim(),
                hscodenumber = textBox3.Text.Trim(),
                type = textBox4.Text.Trim(),
            };
            context.hscodedetails.InsertOnSubmit(hs);
            context.SubmitChanges();
            textBox4.Text = "";
            textBox3.Text = "";
            bind_hscode();

        }
        private void gvreadytoshipgoods_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvreadytoshipgoods.IsCurrentCellDirty)
            {
                gvreadytoshipgoods.CommitEdit(DataGridViewDataErrorContexts.Commit);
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

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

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
        private void button3_Click(object sender, EventArgs e)
        {

            //MessageBox.Show("Data Exported");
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

        private void button3_Click_1(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvreadytoshipgoods.Rows)
            {

                dr.Cells[0].Value = true;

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

        private void txtinvoiceno_LostFocus(object sender, EventArgs e)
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

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //App_Code.accountinvoiceadditionalcost A = new garment_erp2.App_Code.accountinvoiceadditionalcost()
            //{
            //    additionname = txtadditionalcharges.Text.Trim().ToUpper(),
            //    datetime = DateTime.Now,
            //    isactive = true,
            //    regid = Common.UserID,

            //};
            //context.accountinvoiceadditionalcosts.InsertAllOnSubmit(A);
            //context.SubmitChanges();
            //bind_AdditionalCharges();

        }

        private void chkadditionalcharge_CheckedChanged(object sender, EventArgs e)
        {
            if (chkadditionalcharge.Checked == true) { pnladditionalcharge.Enabled = true; }
            else if (chkadditionalcharge.Checked == false) { pnladditionalcharge.Enabled = false; }

        }

        private void txtothercharge_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getinvoicebasicdetails(Convert.ToInt32(txtinvoiceno.Text.Trim()));
            }
        }

        public void getinvoicebasicdetails(Int32 _invoiceno)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();

            dt = balacc.bind_customedetailsbyinvoiceno("bind_customedetailsbyinvoiceno", _invoiceno);

            if (dt.Rows.Count > 0)
            {
                bind_portofloading();
                ddlportofloading.SelectedValue = Convert.ToInt32(dt.Rows[0]["portofloading"].ToString());
                txtcontainersize.Text = dt.Rows[0]["containersize"].ToString();
                txtcontainerno.Text = dt.Rows[0]["containerno"].ToString();
                txtvessel.Text = dt.Rows[0]["vessel"].ToString();
                txtvoy.Text = dt.Rows[0]["voy"].ToString();
                bind_deleverybrandname();
                cmbbranddelevername.SelectedValue = Convert.ToInt32(dt.Rows[0]["customerid"].ToString());
                bind_hscode();
                //ddlhscode.SelectedValue = Convert.ToInt32(dt.Rows[0]["hscodeid"].ToString());
                txtdono.Text = dt.Rows[0]["challenno"].ToString();
                txtawbno.Text = dt.Rows[0]["awbno"].ToString();
                bind_portofdes();
                ddlportofdestination.Text = dt.Rows[0]["portofdestination"].ToString();
                dtpbyseaon.Value = Convert.ToDateTime(dt.Rows[0]["byseadate"].ToString());
                bind_PAYMENTTERMS();
                ddlpaymentterms.SelectedValue = Convert.ToInt32(dt.Rows[0]["paymentid"].ToString());
                BIND_BANKNAME();
                ddlbank.SelectedValue = Convert.ToInt32(dt.Rows[0]["bankid"].ToString());

                ddlshipmode.Text = dt.Rows[0]["shipmode"].ToString();
            }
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

        private void dtpbyseaon_ValueChanged(object sender, EventArgs e)
        {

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

        private void chkDiscnt_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDiscnt.Checked == true) { pnlDiscount.Enabled = true; }
            else if (chkDiscnt.Checked == false) { pnlDiscount.Enabled = false; }

        }

        private void chktranding_CheckedChanged(object sender, EventArgs e)
        {
            if (chktranding.Checked == true) { PNLTRANDING.Visible = true; }
            else if (chktranding.Checked == false) { PNLTRANDING.Visible = false; }
        }

        private void dtpinvoiceprintdate_ValueChanged(object sender, EventArgs e)
        {

        }

        public bool IsAllowedDate()
        {
            bool flage = true;
            DateTime start = DateTime.Now;
            DateTime selecteddate = dtpinvoiceprintdate.Value;

            TimeSpan diff = start - selecteddate;
            Int32 _days = 0;
            _days = diff.Days;

            if (_days > 3)
            {
                flage = false;
                MessageBox.Show("NOT ALLOWED To Proceed..More then 3 Days Compare to Invoice Date..!");
                dtpinvoiceprintdate.Focus();
            }
            return flage;
        }
        private void dtpinvoiceprintdate_CloseUp(object sender, EventArgs e)
        {
            DateTime start = DateTime.Now;
            DateTime selecteddate = dtpinvoiceprintdate.Value;

            TimeSpan diff = start - selecteddate;
            Int32 _days = 0;
            _days = diff.Days;

            if (_days > 3)
            {
                MessageBox.Show("NOT ALLOWED To Proceed..More then 3 Days Compare to Invoice Date..!");
                dtpinvoiceprintdate.Focus();
            }

        }

        private void _TXTTRANDINGNO_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
