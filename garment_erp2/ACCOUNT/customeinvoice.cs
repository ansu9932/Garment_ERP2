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
    public partial class customeinvoice : Form
    {
        
        public customeinvoice()
        {
            InitializeComponent();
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


        private void customeinvoice_Load(object sender, EventArgs e)
        {
            bind_portofloading();
            BIND_BANKNAME();
            bind_portofdes();
            bind_hscode();
            bind_PAYMENTTERMS();
            GETACCOUNTNAME(Convert.ToInt32(ddlbank.SelectedValue.ToString()));
            this.WindowState = FormWindowState.Maximized;
            txtyear.Text = DateTime.Now.Year.ToString();
            txtinvoiceno.Text = "0";
            bind_deleverybrandname(); GETCUSTOMEDETAILSBYZERO();

        }
        private void GETCUSTOMEDETAILSBYZERO()
        {
            bal_add_customer bal = new bal_add_customer();
            BO_ADD_CUSTOMEINVOICE obj = new BO_ADD_CUSTOMEINVOICE();
            DataTable dt = new DataTable();
            dt = bal.GETCUSTOMEDETAILSBYZERO("GETCUSTOMEDETAILSBYZERO");
            gvreadytoshipgoods.DataSource = dt;
            Common.gridcolor2(gvreadytoshipgoods);

            RS_N2W1 rs = new RS_N2W1();

            DataTable dt1 = new DataTable();
            dt1 = bal.GETCUSTOMEDETAILSBYZERO("getgrandtotalamtbyzero");
            string _currencyname = string.Empty;

            if (dt1.Rows.Count > 0)
            {
                txtttlnw.Text = dt1.Rows[0]["ttlnw"].ToString();
                txttotalgw.Text = dt1.Rows[0]["ttlgw"].ToString();
                txttlamt.Text = dt1.Rows[0]["totalvalue"].ToString();
                _currencyname = dt1.Rows[0]["CurrencyName"].ToString();
                txtttlpcs.Text = dt1.Rows[0]["qty"].ToString();
                txtttlpack.Text = dt1.Rows[0]["ttlpack"].ToString();
            }
            lblcurrencyname.Text = _currencyname.ToUpper();
            if (_currencyname.ToUpper() == "AED")
            {
                txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txttlamt.Text.Trim())).ToUpper();
            }
            else if (_currencyname.ToUpper() == "GBP")
            {
                txtAmtinword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(txttlamt.Text.Trim())).ToUpper();
            }
            else if (_currencyname.ToUpper() == "USD")
            {
                txtAmtinword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(txttlamt.Text.Trim())).ToUpper();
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

        private void btnportofdestination_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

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
                else if (ddlshipmode.Text.ToString().Trim() == "" || ddlshipmode.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required SHIPMODE!"); ddlshipmode.Focus();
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


                //GENERATE INVOICE.. SP:insert_accountinvoice
                BO_ADD_CUSTOMEINVOICE objcus = new BO_ADD_CUSTOMEINVOICE();
                bal_add_customer balcus = new bal_add_customer();

                //ddlbrandname

                objcus.Customeinvoiceno = Convert.ToInt32(txtinvoiceno.Text.Trim());
                objcus.Customeinvoicepattern = lblet.Text.Trim().ToUpper() + "" + txtinvoiceno.Text.Trim() + "/" + txtyear.Text.Trim().ToUpper();
                objcus.Datetime = Convert.ToDateTime(DateTime.Now);
                objcus.Customedate = Convert.ToDateTime(dtpinvoiceprintdate.Text.Trim());
                objcus.Bankid = Convert.ToInt32(ddlbank.SelectedValue.ToString());
                objcus.Customerid = Convert.ToInt32(cmbbranddelevername.SelectedValue.ToString());
                objcus.Byseadate = Convert.ToDateTime(dtpbyseaon.Text.Trim());
                objcus.Paymentid = Convert.ToInt32(ddlpaymentterms.SelectedValue.ToString());
                objcus.Containerno = txtcontainerno.Text.Trim().ToUpper();
                objcus.Containersize = txtcontainersize.Text.Trim().ToUpper();
                objcus.Vessel = txtvessel.Text.Trim().ToUpper();
                objcus.Voy = txtvoy.Text.Trim().ToUpper();
                objcus.Portofloading = Convert.ToInt32(ddlportofloading.SelectedValue.ToString());
                objcus.Year = DateTime.Now.Year.ToString();
                objcus.Hscodeid = Convert.ToInt32(ddlhscode.SelectedValue.ToString());
                objcus.Totalpcs = Convert.ToInt32(txtttlpcs.Text);
                objcus.Totalamt = Convert.ToDecimal(txttlamt.Text);
                objcus.Shipmode = ddlshipmode.Text.Trim().ToUpper();
                objcus.Totalgrosswgt = (txttotalgw.Text.Trim());
                objcus.Oprvalue = decimal.Zero;
                objcus.Regid = Common.UserID;
                objcus.Remark = txtremark.Text.Trim().ToUpper();
                objcus.Fcyid = Convert.ToInt32(Common.fcyid);
                objcus.Awbno = txtawbno.Text.Trim().ToUpper();
                objcus.Totalpacking = Convert.ToInt32(txtttlpack.Text);
                objcus.Portofdestination = ddlportofdestination.Text.Trim();

                if (lblcurrencyname.Text.ToString().ToUpper() == "AED")
                {
                    txtAmtinword.Text = "(AED) " + rs.changeCurrencyToWords(Convert.ToDouble(txttlamt.Text)).ToUpper();

                }
                else if (lblcurrencyname.Text.ToString().ToUpper() == "GBP")
                {
                    txtAmtinword.Text = "(GBP) " + rs.changeCurrencyToWords_pound(Convert.ToDouble(txttlamt.Text)).ToUpper();
                }
                else if (lblcurrencyname.Text.ToString().ToUpper() == "USD")
                {
                    txtAmtinword.Text = "(USD) " + rs.changeCurrencyToWords_USD(Convert.ToDouble(txttlamt.Text)).ToUpper();
                }

                objcus.Totalgrosswgt = txttotalgw.Text.Trim();
                objcus.Totalnetwgt = txtttlnw.Text.Trim().ToUpper();
                objcus.Portofdestination = ddlportofdestination.Text.Trim().ToUpper();
                objcus.Totalpallat = Convert.ToInt32(txtpallats.Text.Trim().ToUpper());
                objcus.IGGBUYERORDERNO = txtiggorderno.Text.Trim().ToUpper();

                objcus.Finaltotalamt = Convert.ToDecimal(txttlamt.Text);
                objcus.Totalaminword = txtAmtinword.Text.Trim().ToUpper();
                objcus.Totalvolumn = TXTTOTALVOLUMN.Text.Trim().ToUpper();
                objcus.Isfinal = false;
                objcus.Isdeleverwarehouse = true;
                objcus.Isactive = true;
                objcus.Datetime = DateTime.Now;

                try
                {

                    DataTable dt = new DataTable();
                    dt = balcus.cutstomeinvoice("cutstomeinvoice", objcus);
                    balcus.updatecustomeinvoicenobyid("updatecustomeinvoicenobyid", Convert.ToInt32(txtinvoiceno.Text.Trim()), Common.UserID);


                    MessageBox.Show("Data Entered Successfully..!");
                    GETCUSTOMEDETAILSBYZERO();
                    //INVOICEPRINT();
                    txtvoy.Text = "";
                    txtremark.Text = "";
                    txtvessel.Text = "";
                    txtawbno.Text = "";
                    ACCOUNT.VIEW_CUSTOMEINVOICE V = new garment_erp2.ACCOUNT.VIEW_CUSTOMEINVOICE();
                    V._INVOICENO = Convert.ToInt32(txtinvoiceno.Text.Trim());
                    V.Show(); this.Close();

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

    }
}
