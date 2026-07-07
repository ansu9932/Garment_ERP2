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
        public void readytoshipgoods()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            dt = bal.readytoshipgoodsdetails("readytoshipgoodsdetails_onlyshipgoods");
            dtsum = bal.readytoshipgoodsdetails("readytoshipgoodsdetails_sum_READYTOSHIP");
            if (dt.Rows.Count > 0)
            {
                gvreadytoshipgoods.DataSource = dt;
                Common.gridcolor2(gvreadytoshipgoods);
                txtttlpack.Text = dtsum.Rows[0]["totalcrtn"].ToString();
                txttotalgw.Text = dtsum.Rows[0]["totalgw"].ToString();
                txtttlpcs.Text = dtsum.Rows[0]["totalpcs"].ToString();
                txttlamt.Text = dtsum.Rows[0]["ttlamt"].ToString();
            }

        }
        private void accountinvoice_Load(object sender, EventArgs e)
        {
            bind_portofloading();
            readytoshipgoods();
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
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.getcontainerdetails("gethscodedetails");
            if (dt.Rows.Count > 0)
            {
                ddlhscode.DataSource = dt;
                ddlhscode.DisplayMember = "hscodenumber";
                ddlhscode.ValueMember = "hscodeid";
            }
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
            if (Validation_Invoice().Equals(true))
            {
                RS_N2W1 rs = new RS_N2W1();
                //lbltotalqtyinword.Text = rs.changeNumericToWords(Convert.ToDouble(lbltotalpo.Text)).ToUpper();
                //lblttamtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(lbltotalamt.Text)).ToUpper();
                string _currencyname = string.Empty;
                foreach (DataGridViewRow dr11 in gvreadytoshipgoods.Rows)
                {

                    if (Convert.ToBoolean(dr11.Cells[0].Value) == true)
                    {

                        _currencyname = Convert.ToString(dr11.Cells["currencyname"].Value.ToString());
                    }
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
                objacc.Hscodeid = Convert.ToInt32(ddlhscode.SelectedValue.ToString());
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

                if (_currencyname.ToUpper() == "AED")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txttlamt.Text)).ToUpper();
                }
                else if (_currencyname.ToUpper() == "GBP")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(txttlamt.Text)).ToUpper();
                }
                else if (_currencyname.ToUpper() == "USD")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(txttlamt.Text)).ToUpper();
                }
                else if (CHKLANDMARK.Checked == true)
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txttlamt.Text)).ToUpper();
                }

                objacc.Totalgrossweight = txttotalgw.Text.Trim();
                objacc.Totalnw = txtttlnw.Text.Trim().ToUpper();
                objacc.Portofdestination = ddlportofdestination.Text.Trim().ToUpper();
                objacc.Totalpallat = txtpallats.Text.Trim().ToUpper();
                decimal _discount = decimal.Zero;
                decimal _finalamt = decimal.Zero;
                objacc.Iggorderno = txtiggorderno.Text.Trim().ToUpper();
                if (txtdono.Text.Trim() == "") { txtdono.Text = "0"; }
                objacc.Dono = Convert.ToInt32(txtdono.Text.Trim());



                objacc.Finalamt = Convert.ToDecimal(txttlamt.Text);
                objacc.Amtinword = txtAmtinword.Text.Trim().ToUpper();

                if (txtdiscount.Text != "")
                {
                    if (CHKLANDMARK.Checked == true)
                    {
                        _discount = Convert.ToDecimal(100.00) + Convert.ToDecimal(txtdiscount.Text);
                        _discount = _discount / 100;
                        _finalamt = _discount * Convert.ToDecimal(txttlamt.Text);
                    }
                    else
                    {
                        _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtdiscount.Text);
                        _discount = _discount / 100;
                        _finalamt = _discount * Convert.ToDecimal(txttlamt.Text);
                    }
                    objacc.Discount = Convert.ToDecimal(txtdiscount.Text);
                    objacc.Discountvalue = Convert.ToDecimal(txtdiscount.Text) * Convert.ToDecimal(txttlamt.Text);
                    objacc.Discountvalue = objacc.Discountvalue / 100;

                    if (_currencyname.ToUpper() == "AED")
                    {
                        txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_finalamt)).ToUpper();
                    }
                    else if (_currencyname.ToUpper() == "GBP")
                    {
                        txtAmtinword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(_finalamt)).ToUpper();
                    }
                    else if (_currencyname.ToUpper() == "USD")
                    {
                        txtAmtinword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(_finalamt)).ToUpper();
                    }
                    if (CHKLANDMARK.Checked == true)
                    {
                        txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_finalamt)).ToUpper();

                    }
                    objacc.Finalamt = _finalamt;
                    objacc.Amtinword = txtAmtinword.Text.Trim().ToUpper();
                }
                try
                {
                    objacc.Discountchargename = txtdiscountname.Text.Trim().ToUpper();
                    objacc.Totalvolun = TXTTOTALVOLUMN.Text.Trim().ToUpper();
                    objacc.Asnno = txtiggorderno.Text.Trim().ToUpper();

                    DataTable dt = new DataTable();
                    dt = balacc.insert_accountinvoice("insert_accountinvoice", objacc);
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
                                    }
                                    else
                                    {
                                        balacc.updateinvoiceno1_shipmode_withoushipmode("updateinvoiceno_withoushipmode", Convert.ToInt32(dr1.Cells["poid"].Value.ToString()), objacc.Invoicepattern, objacc.Invoiceno);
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
            RS_N2W1 rs = new RS_N2W1();
            BO_MASTERCHART obj = new BO_MASTERCHART();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            dt = balacc.getinvoicedetailsbyinvoiceno("readytoshipgoodsdetails_onlyshipgoodsbybrandname", ddlbrandname.Text.Trim());
            if (CHKLANDMARK.Checked == true)
            {
                dt = balacc.getinvoicedetailsbyinvoiceno("readytoshipgoodsdetails_onlyshipgoodsbybrandname1111", ddlbrandname.Text.Trim());
            }
            dtsum = balacc.getinvoicedetailsbyinvoiceno("readytoshipgoodsdetails_sum_READYTOSHIPbybrandname", ddlbrandname.Text.Trim());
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
            decimal _discount = decimal.Zero;
            decimal _finalamt = decimal.Zero;
            RS_N2W1 rs = new RS_N2W1();
            if (CHKLANDMARK.Checked == true)
            {
                _discount = Convert.ToDecimal(100.00) + Convert.ToDecimal(txtdiscount.Text);
                _discount = _discount / 100;
                _finalamt = _discount * Convert.ToDecimal(txttlamt.Text);
                _finalamt = decimal.Round(_finalamt, 2);
                txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_finalamt)).ToUpper();
            }
            else if (txtdiscount.Text != "")
            {
                _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtdiscount.Text);
                _discount = _discount / 100;
                _finalamt = _discount * Convert.ToDecimal(txttlamt.Text);
                _finalamt = decimal.Round(_finalamt, 2);
                txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_finalamt)).ToUpper();
            }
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
                            _TTLAMT = _TTLAMT + Convert.ToDecimal(dr1.Cells["TOTALAMT"].Value.ToString());

                            //}
                            _TTLAMT = decimal.Round(_TTLAMT, 2);
                        }
                    }
                }


            }
            if (CHKLANDMARK.Checked == true)
            {
                _TTLAMT = _TTLAMT * Convert.ToDecimal(3.678);
                _TTLAMT = decimal.Round(_TTLAMT, 2);
                _TTLCRTN = _TTLCRTN + 1;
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
            dt = balacc.getinvoicedetailsbyinvoiceno("readytoshipgoodsdetails_onlyshipgoodsbybrandname", ddlbrandname.Text.Trim());
            if (CHKLANDMARK.Checked == true)
            {
                dt = balacc.getinvoicedetailsbyinvoiceno("readytoshipgoodsdetails_onlyshipgoodsbybrandname1111", ddlbrandname.Text.Trim());
            }
            dtsum = balacc.getinvoicedetailsbyinvoiceno("readytoshipgoodsdetails_sum_READYTOSHIPbybrandname", ddlbrandname.Text.Trim());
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


                                _TTLCRTN = _TTLCRTN + Convert.ToInt32(dr1.Cells["TO"].Value.ToString()) + 1;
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

                        _TTLCRTN = _TTLCRTN + Convert.ToInt32(dr1.Cells["TO"].Value.ToString());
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
                dt = balacc.checkinvoiceexistorno("checkinvoiceexistorno", Convert.ToInt32(txtinvoiceno.Text.Trim()));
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
            if (chkadditionalcharge.Checked == true) { pnladditionalcharge.Enabled = true;  }
            else if (chkadditionalcharge.Checked == false) { pnladditionalcharge.Enabled = false; }

        }
    }
}
