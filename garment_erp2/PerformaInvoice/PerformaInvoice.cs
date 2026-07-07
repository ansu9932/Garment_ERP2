using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PerformaInvoice
{
    public partial class PerformaInvoice : Form
    {
        public PerformaInvoice()
        {
            InitializeComponent();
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
            dt = balacc.GetPOBaseDetailsPINo_Confirmed("GetPOBaseDetailsPINo_Confirmed_All");
            gvreadytoshipgoods.DataSource = dt; Common.gridcolor2(gvreadytoshipgoods);

        }
        private void READYTOSHIPINVOICEBYZERO_India()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.READYTOSHIPINVOICEBYZERO_India("READYTOSHIPINVOICEBYZERO_India");
            gvreadytoshipgoods.DataSource = dt; Common.gridcolor2(gvreadytoshipgoods);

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
        private void PerformaInvoice_Load(object sender, EventArgs e)
        {
            bind_portofloading();
            //readytoshipgoods();
            READYTOSHIPINVOICEBYZERO();

            BIND_BANKNAME();
            bind_portofdes();
            BIND_brandnameonlyshipgoods();
            bind_PAYMENTTERMS(); getcustomerdetails();
            GETACCOUNTNAME(Convert.ToInt32(ddlbank.SelectedValue.ToString()));
            this.WindowState = FormWindowState.Maximized;
            txtyear.Text = DateTime.Now.Year.ToString();
            txtinvoiceno.Text = "0";
            bind_deleverybrandname();

            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GetPerformaInvoicenoCnt("GetPerformaInvoicenoCnt");
            if (dt.Rows.Count > 0)
            {
                txtinvoiceno.Text = dt.Rows[0][0].ToString();
                txtinvoiceno.ReadOnly = false;
            }
            else
            {
                txtinvoiceno.Text = "1";
                txtinvoiceno.ReadOnly = false;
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
        private void getcustomerdetails()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = balacc.getcustomerdetails("getcustomerdetails");
            if (dt.Rows.Count > 0)
            {
                cmbbranddelevername.DataSource = dt;
                cmbbranddelevername.DisplayMember = "brandname";
                cmbbranddelevername.ValueMember = "brandid";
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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
            decimal _TTLAMT = decimal.Zero;
            decimal _TTLAMTaed = decimal.Zero;
            Int32 _TTLPCS = 0;
            string _Currencyname = string.Empty;

            foreach (DataGridViewRow dr1 in gvreadytoshipgoods.Rows)
            {
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {

                    _TTLAMT = _TTLAMT + ((Convert.ToDecimal(dr1.Cells["TotalAmt"].Value.ToString())));
                    _TTLAMTaed = _TTLAMTaed + ((Convert.ToDecimal(dr1.Cells["TotalAmtAed"].Value.ToString())));
                    _TTLPCS = _TTLPCS + ((Convert.ToInt32(dr1.Cells["qty"].Value.ToString())));
                    _Currencyname = Convert.ToString(dr1.Cells["CURRENCYNAME"].Value.ToString());
                }
                txtttlpcs.Text = _TTLPCS.ToString();
                txttlamt.Text = _TTLAMT.ToString();
                _txtaedamt.Text = _TTLAMTaed.ToString();
                if (_Currencyname.ToUpper() == "AED")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_TTLAMT)).ToUpper();
                    _txtAmtWordAED.Text = rs.changeCurrencyToWords(Convert.ToDouble(_TTLAMTaed)).ToUpper();
                }
                else if (_Currencyname.ToUpper() == "GBP")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(_TTLAMT)).ToUpper();
                    _txtAmtWordAED.Text = rs.changeCurrencyToWords(Convert.ToDouble(_TTLAMTaed)).ToUpper();
                }
                else if (_Currencyname.ToUpper() == "USD")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(_TTLAMT)).ToUpper();
                    _txtAmtWordAED.Text = rs.changeCurrencyToWords(Convert.ToDouble(_TTLAMTaed)).ToUpper();
                }

            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {

            //GENERATE INVOICE.. SP:insert_accountinvoice
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //ddlbrandname

            objacc.Invoiceno = Convert.ToInt32(txtinvoiceno.Text.Trim());
            objacc.Datetime = Convert.ToDateTime(dtpinvoiceprintdate.Text.Trim());
            objacc.Bankid = Convert.ToInt32(ddlbank.SelectedValue.ToString());
            objacc.Customerid = Convert.ToInt32(cmbbranddelevername.SelectedValue.ToString());
            objacc.Byseaon = dtpbyseaon.Text.Trim();
            objacc.Paymentid = Convert.ToInt32(ddlpaymentterms.SelectedValue.ToString());
            objacc.Portid = Convert.ToInt32(ddlportofloading.SelectedValue.ToString());
            objacc.Year = DateTime.Now.Year.ToString();
            objacc.Totalpcs = Convert.ToInt32(txtttlpcs.Text);
            objacc.Totalamt = Convert.ToDecimal(txttlamt.Text);
            objacc.Totalamtaed = Convert.ToDecimal(_txtaedamt.Text);
            objacc.Shipmode = ddlshipmode.Text.Trim().ToUpper();
            objacc.Oprvalue = decimal.Zero;
            objacc.Regid = Common.UserID;
            objacc.Remark = txtremark.Text.Trim().ToUpper();
            objacc.Fcyid = Convert.ToInt32(Common.fcyid);
            objacc.Portofdestination = ddlportofdestination.Text.Trim();
            objacc.DeleveryTerms = ddlpriceoption.Text.Trim();
            objacc.Finalamt = Convert.ToDecimal(txttlamt.Text);
            objacc.CountryOfOriginal = ddlcountryoforiginal.Text.Trim().ToUpper();
            objacc.AmountInWord = txtAmtinword.Text.ToUpper();
            objacc.Amtinwordaed = _txtAmtWordAED.Text.ToUpper();

            try
            {
                DataTable dt = new DataTable();
                dt = balacc.Insert_PerformaInvoiceGenerated("Insert_PerformaInvoiceGenerated", objacc);


                foreach (DataGridViewRow dr1 in gvreadytoshipgoods.Rows)
                {
                    if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                    {

                        balacc.UpdatePINObystyleorderitemid("UpdatePINObystyleorderitemid", Convert.ToInt32(dr1.Cells["styleorderitemid"].Value.ToString()),Convert.ToInt32(txtinvoiceno.Text.Trim()));
                        
                    }
                }

                MessageBox.Show("Data Entered Successfully..WAIT FOR PRINT NOW..!");

                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.GetPerformaInvoicebyID("GetPerformaInvoicebyID", Convert.ToInt32(txtinvoiceno.Text.Trim()));

                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;
                    rptViewer r1 = new rptViewer();
                    r1.View_Report_PONO_ACCOUNT("PerformaInvoiceFormate", "", dtreport, "P");
                    r1.Show();
                }
                READYTOSHIPINVOICEBYZERO();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

       
        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvreadytoshipgoods.Rows)
            {

                dr.Cells[0].Value = true;

            }

            RS_N2W1 rs = new RS_N2W1();
            decimal _TTLAMT = decimal.Zero;
            decimal _TTLAMTaed = decimal.Zero;
            Int32 _TTLPCS = 0;
            string _Currencyname = string.Empty;

            foreach (DataGridViewRow dr1 in gvreadytoshipgoods.Rows)
            {
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {

                    _TTLAMT = _TTLAMT + ((Convert.ToDecimal(dr1.Cells["TotalAmt"].Value.ToString())));
                    _TTLAMTaed = _TTLAMTaed + ((Convert.ToDecimal(dr1.Cells["TotalAmtAed"].Value.ToString())));
                    _TTLPCS = _TTLPCS + ((Convert.ToInt32(dr1.Cells["qty"].Value.ToString())));
                    _Currencyname = Convert.ToString(dr1.Cells["CURRENCYNAME"].Value.ToString());
                }
                txtttlpcs.Text = _TTLPCS.ToString();
                txttlamt.Text = _TTLAMT.ToString();
                _txtaedamt.Text = _TTLAMTaed.ToString();
                if (_Currencyname.ToUpper() == "AED")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_TTLAMT)).ToUpper();
                    _txtAmtWordAED.Text = rs.changeCurrencyToWords(Convert.ToDouble(_TTLAMTaed)).ToUpper();
                }
                else if (_Currencyname.ToUpper() == "GBP")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(_TTLAMT)).ToUpper();
                    _txtAmtWordAED.Text = rs.changeCurrencyToWords(Convert.ToDouble(_TTLAMTaed)).ToUpper();
                }
                else if (_Currencyname.ToUpper() == "USD")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(_TTLAMT)).ToUpper();
                    _txtAmtWordAED.Text = rs.changeCurrencyToWords(Convert.ToDouble(_TTLAMTaed)).ToUpper();
                }

            }
        }

        private void ddlbank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbank.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GETACCOUNTNAME(Convert.ToInt32(ddlbank.SelectedValue.ToString()));
            }
        }

        private void txtinvoiceno_Leave(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            try
            {
                dt = balacc.checkinvoiceexistorno("checkinvoiceperformaexistorno", Convert.ToInt32(txtinvoiceno.Text.Trim()), DateTime.Now.Year.ToString());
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