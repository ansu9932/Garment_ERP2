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
    public partial class AccountSalesTrims : Form
    {
        public AccountSalesTrims()
        {
            InitializeComponent();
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
        private void getinvoicenumber()
        {
            BO_ADD_ACCOUNTINVOICE OBJACC = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getSalesTrimsinvoicenumber1("getSalesTrimsinvoicenumber1");
            if (dt.Rows.Count > 0)
            {
                txtinvoiceno.Text = Convert.ToString(Convert.ToInt32(dt.Rows[0][0].ToString()) + 1);
            }
            else { txtinvoiceno.Text = "1"; }
            txtinvoiceno.ReadOnly = true;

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
        private void AccountSalesTrims_Load(object sender, EventArgs e)
        {
            bind_PAYMENTTERMS(); BIND_BANKNAME(); bind_deleverybrandname();
            LBLSHIPMODE.Text = "BY " + LBLSHIPMODE.Text + " ON";
            bind_portofloading();
            bind_portofdes(); bind_hscode();
            this.WindowState = FormWindowState.Maximized;
            txtyear.Text = DateTime.Now.Year.ToString();
            txtinvoiceno.Text = "0";
            ddldeleveryterms.Text = "CNF";
            getinvoicenumber();
            this.WindowState = FormWindowState.Maximized;
        }

        private void ddlshipmode_SelectedIndexChanged(object sender, EventArgs e)
        {
            LBLSHIPMODE.Text = "";
            LBLSHIPMODE.Text = "BY " + LBLSHIPMODE.Text + " ON";
            if (ddlshipmode.Text.Trim() == "ROAD")
            {
                txtcontainerno.Enabled = false;
                txtcontainersize.Enabled = false;
                txtblno.Enabled = false;
                txtvessel.Enabled = false;
                txtvoy.Enabled = false;
            }
        }

        private void txtdonumber1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                RS_N2W1 RS = new RS_N2W1();
                BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();
                DataTable dt = new DataTable();
                DataTable dtSum = new DataTable();
                GvSalesTrimsInvoice.DataSource = dt;
                dt = baltrad.getalldetailsbymasterid("getalldetailsbymasterid", Convert.ToInt32(txtdonumber1.Text.Trim()));
                dtSum = baltrad.getalldetailsbymasterid("getsumbymasterid", Convert.ToInt32(txtdonumber1.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    GvSalesTrimsInvoice.DataSource = dt;
                    Common.gridcolor2(GvSalesTrimsInvoice);
                    GvSalesTrimsInvoice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    GvSalesTrimsInvoice.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    txtttlamt_eurotoindia.Text = Convert.ToString(dtSum.Rows[0][0].ToString());
                    txtttlamtinword_eurotoindia.Text = RS.changeCurrencyToWords(Convert.ToDouble(txtttlamt_eurotoindia.Text));

                }

                //if (rbttrims.Checked == true)
                //{
                //    System.Data.DataTable dtreport1 = new System.Data.DataTable();
                //    BAL_booking bal = new BAL_booking();
                //    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                //    GvSalesTrimsInvoice.DataSource = dtreport1;
                //    dtreport1 = balacc.GettrimsdonumberSalesInvoice("GettrimsdonumberSalesInvoice", Convert.ToInt32(txtdonumber1.Text));

                //    if (dtreport1.Rows.Count > 0)
                //    {
                //        GvSalesTrimsInvoice.DataSource = dtreport1;
                //        Common.gridcolor2(GvSalesTrimsInvoice);
                //        GvSalesTrimsInvoice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                //        GvSalesTrimsInvoice.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                //    }
                //}
                //else if (rbtfabric.Checked == true)
                //{
                //    System.Data.DataTable dtreport1 = new System.Data.DataTable();
                //    BAL_booking bal = new BAL_booking();
                //    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                //    GvSalesTrimsInvoice.DataSource = dtreport1;
                //    dtreport1 = balacc.GettrimsdonumberSalesInvoice("Getfabricsalestobuyer", Convert.ToInt32(txtdonumber1.Text));

                //    if (dtreport1.Rows.Count > 0)
                //    {
                //        GvSalesTrimsInvoice.DataSource = dtreport1;
                //        Common.gridcolor2(GvSalesTrimsInvoice);
                //        GvSalesTrimsInvoice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                //        GvSalesTrimsInvoice.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                //    }
                //}
            }
        }
        public void InsertVatDataList(decimal _VatDiscount, Int32 _AccountInvoiceID, DateTime _datetime, decimal _VatAmt,decimal _ttlsalesexculamt
     , string _Currencyname)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            balacc.InsertVatDataList("InsertVatDataList_tRADING", _VatDiscount, _AccountInvoiceID, DateTime.Now, Common.UserID, _VatAmt, _ttlsalesexculamt, _Currencyname, "", "", "", "");

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            RS_N2W1 rs = new RS_N2W1();
            //lbltotalqtyinword.Text = rs.changeNumericToWords(Convert.ToDouble(lbltotalpo.Text)).ToUpper();
            //lblttamtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(lbltotalamt.Text)).ToUpper();
            string _currencyname = string.Empty;
            decimal _GetTotalAmt = decimal.Zero;
            decimal _GetTotalQty = decimal.Zero;

            if (_txtOtherAmt.Text == "") { _txtOtherAmt.Text = "0.00"; }

            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            foreach (DataGridViewRow dr11 in GvSalesTrimsInvoice.Rows)
            {
                string _Categoryname = string.Empty;

                _Categoryname = Convert.ToString(dr11.Cells["CATEGORYNAME"].Value.ToString());
                _currencyname = Convert.ToString(dr11.Cells["CURRENCY"].Value.ToString());
                lblCurr.Text = _currencyname.ToUpper();
                lblCurr1.Text = _currencyname.ToUpper();
                lblCurr2.Text = _currencyname.ToUpper();
                lblCurr3.Text = _currencyname.ToUpper();
                lblCurr4.Text = _currencyname.ToUpper();
                
                _GetTotalAmt = _GetTotalAmt + (Convert.ToDecimal(dr11.Cells["qty"].Value.ToString()) * Convert.ToDecimal(dr11.Cells["UnitPrice"].Value.ToString()));
                _GetTotalQty = (Convert.ToDecimal(dr11.Cells["qty"].Value.ToString()));

                balacc.UpdateSalesInvoiceNumberbydonumber("UpdateInvoicenobytradingitemlist1", Convert.ToInt32(txtinvoiceno.Text.Trim()), Convert.ToInt32(dr11.Cells["tradingitemlist"].Value.ToString()));
                balacc.UpdateSalesInvoiceNumberbydonumber11("UpdateInvoicenobytradingitemlist11", Convert.ToInt32(txtinvoiceno.Text.Trim()), Convert.ToInt32(txtdonumber1.Text.Trim()));

                if (_Categoryname.Trim().ToUpper() == "FABRIC SECTION")
                {
                    balacc.UpdateSalesUnitPricebyGrvitemid("UpdateSalesUnitPricebyGrvitemid_Fabric", Convert.ToDecimal(dr11.Cells["UnitPrice"].Value.ToString()), Convert.ToInt32(dr11.Cells["grvitemid"].Value.ToString()));
                    balacc.UpdateSalesInvoiceNumberbydonumber("UpdateSalesInvoiceNumberbydonumber_Fb", Convert.ToInt32(txtinvoiceno.Text.Trim()), Convert.ToInt32(txtdonumber1.Text.Trim()));

                }
                else
                {
                    balacc.UpdateSalesUnitPricebyGrvitemid("UpdateSalesUnitPricebyGrvitemid", Convert.ToDecimal(dr11.Cells["UnitPrice"].Value.ToString()), Convert.ToInt32(dr11.Cells["grvitemid"].Value.ToString()));
                    balacc.UpdateSalesInvoiceNumberbydonumber("UpdateSalesInvoiceNumberbydonumber", Convert.ToInt32(txtinvoiceno.Text.Trim()), Convert.ToInt32(txtdonumber1.Text.Trim()));

                }

            }
            
            txtttlamt_eurotoindia.Text = _GetTotalAmt.ToString();

            //GENERATE INVOICE.. SP:insert_accountinvoice
            //ddlbrandname

            objacc.Invoiceno = Convert.ToInt32(txtinvoiceno.Text.Trim());
            objacc.Invoicepattern = lblet.Text.Trim().ToUpper() + "" + txtinvoiceno.Text.Trim() + "/" + txtyear.Text.Trim().ToUpper();
            objacc.Datetime = Convert.ToDateTime(dtpinvoiceprintdate.Text.Trim());
            objacc.Byseaon = dtpbyseaon.Text.Trim();
            objacc.Containernumber = txtcontainerno.Text.Trim().ToUpper();
            objacc.Containersize = txtcontainersize.Text.Trim().ToUpper();
            objacc.Vessel = txtvessel.Text.Trim().ToUpper();
            objacc.Voy = txtvoy.Text.Trim().ToUpper();
            objacc.Blno = txtblno.Text.Trim().ToUpper();
            objacc.Portid = Convert.ToInt32(ddlportofloading.SelectedValue.ToString());
            objacc.Year = DateTime.Now.Year.ToString();
            objacc.Hscodeid = Convert.ToInt32(ddlhscode.SelectedValue.ToString());
            objacc.Totalamt = Convert.ToDecimal(txtttlamt_eurotoindia.Text);
            objacc.Shipmode = ddlshipmode.Text.Trim().ToUpper();
            objacc.Regid = Common.UserID;
            objacc.Remark = txtremark.Text.Trim().ToUpper();
            objacc.Fcyid = Convert.ToInt32(Common.fcyid);
            objacc.Awbno = txtawbno.Text.Trim().ToUpper();
            objacc.Portofdestination1 = ddlportofdestination.Text.Trim();

            objacc.Portofdestination = ddlportofdestination.Text.Trim().ToUpper();
            objacc.TTLPACKAGES = Convert.ToString(TXTTOTALROLL.Text);
            objacc.TTLGW = Convert.ToDecimal(txttotalgw.Text);
            objacc.Invoiceqty = Convert.ToDecimal(_GetTotalQty);
            objacc.Deleveryterms = ddldeleveryterms.Text.Trim().ToUpper();
            objacc.Brandid = Convert.ToInt32(cmbbranddelevername.SelectedValue.ToString());
            objacc.Bankid = Convert.ToInt32(ddlbank.SelectedValue.ToString());
            objacc.Paymentid = Convert.ToInt32(ddlpaymentterms.SelectedValue.ToString());
            objacc.OtherChg = ddlOtherChg.Text.Trim();
            objacc.OtherChgAmt = Convert.ToDecimal(_txtOtherAmt.Text);

            objacc.Totalamt = Convert.ToDecimal(txtttlamt_eurotoindia.Text);
            objacc.Finalamt = Convert.ToDecimal(_txtNetAmountIncludingVat.Text);
            txtttlamtinword_eurotoindia.Text = rs.changeCurrencyToWords(Convert.ToDouble(objacc.Finalamt)).ToUpper();
            objacc.Rowmaterialtype = "TRIMS ROW MATERIAL SALES TO BUYER";

            txtttlamtinword_eurotoindia.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(objacc.Finalamt)).ToUpper();
            if (_currencyname.ToUpper() == "AED")
            {
                txtttlamtinword_eurotoindia.Text = rs.changeCurrencyToWords(Convert.ToDouble(objacc.Finalamt)).ToUpper();
            }
            else if (_currencyname.ToUpper() == "GBP")
            {
                txtttlamtinword_eurotoindia.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(objacc.Finalamt)).ToUpper();
            }
            else if (_currencyname.ToUpper() == "USD")
            {
                txtttlamtinword_eurotoindia.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(objacc.Finalamt)).ToUpper();
            }
            objacc.AmountInWord = txtttlamtinword_eurotoindia.Text.Trim().ToUpper();

            try
            {
                DataTable dtsalesinv = new DataTable();

                dtsalesinv = balacc.InsertSalesTrimsInvoice("InsertSalesTrimsInvoice", objacc);
                Int32 _ETTInv = 0;
                _ETTInv = Convert.ToInt32(dtsalesinv.Rows[0][0].ToString());
                InsertVatDataList(Convert.ToDecimal(txtAdditionalVatPer.Text.Trim()), _ETTInv, DateTime.Now, Convert.ToDecimal(_txtVatAmt.Text.Trim()),Convert.ToDecimal(_txtTotalSaleExcludingVat.Text.Trim()), lblCurr.Text.Trim());

                MessageBox.Show("Invoice No Generated Successfully...!");
                if (DialogResult.Yes == MessageBox.Show("Do You want to Take Print TRIMS Sales INVOICE?", "India INVOICE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    //DataTable dtreport = new DataTable();
                    //bal_add_accountinvoice bal = new bal_add_accountinvoice();

                    //dtreport = bal.GettrimsdonumberSalesInvoice("GettrimsdonumberSalesInvoiceBYINVOICENO", Convert.ToInt32(txtinvoiceno.Text.Trim()));

                    ////getsummarylistbyinvoicenoFARAHONY
                    //if (dtreport.Rows.Count > 0)
                    //{
                    //    rptViewer r = new rptViewer();
                    //    r.View_Report_EMTACCOUNT("IGGACCOUNTINVOICE - Copy", "", dtreport, "P");
                    //    r.Show();
                    //}

                    DataTable dtreport = new DataTable();
                    bal_add_accountinvoice bal = new bal_add_accountinvoice();
                    dtreport = bal.GetTradingInvoice_VatbyInvoiceno("GetTradingInvoice_VatbyInvoiceno", Convert.ToInt32(txtinvoiceno.Text.Trim()));

                    if (dtreport.Rows.Count > 0)
                    {
                        rptViewer r1 = new rptViewer();
                        r1.GetInvoiceListbyLandmarkVAT("IGGSalesRowmaterial_VAT", "", dtreport, "P");

                        r1.Show();
                    }
                    this.Close();
                }


            }
            catch (Exception exp1)
            {
                MessageBox.Show(exp1.Message);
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
        private void ddlbank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbank.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GETACCOUNTNAME(Convert.ToInt32(ddlbank.SelectedValue.ToString()));
            }
        }

        private void rbtB_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtA_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtAdditionalVatPer_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbtLessVal_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtValue_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtLess_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtAdd_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cmbadditionalchg_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtothercharge_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbtA_CheckedChanged_1(object sender, EventArgs e)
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

        private void rbtB_CheckedChanged_1(object sender, EventArgs e)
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

        private void rbtAdd_CheckedChanged_1(object sender, EventArgs e)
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

        private void rbtLess_CheckedChanged_1(object sender, EventArgs e)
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

        private void rbtAddValue_CheckedChanged(object sender, EventArgs e)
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

        private void rbtLessVal_CheckedChanged_1(object sender, EventArgs e)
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

        private void txtothercharge_TextChanged_1(object sender, EventArgs e)
        {
            CalculationValuesInvoice();
        }

        private void txtAdditionalVatPer_TextChanged_1(object sender, EventArgs e)
        {
            CalculationValuesInvoice();
        }
        public void CalculationValuesInvoice()
        {
            decimal _othercharges = decimal.Zero;
            decimal _Vatcharges = decimal.Zero;
            decimal _AdditionChgAmt = decimal.Zero;
            decimal _VatChgAmt = decimal.Zero;
            _txtOtherAmt.Text = "0";
            _txtVatAmt.Text = "0";
            _txtNetAmountIncludingVat.Text = "0";
            if (_txtTotalSaleExcludingVat.Text == "") _txtTotalSaleExcludingVat.Text = "0";
            _txtTotalSaleExcludingVat.Text = txtttlamt_eurotoindia.Text;
            if (rbtB.Checked == true)
            {
                if (rbtAdd.Checked == true)
                {

                    _othercharges = Convert.ToDecimal(100.00) + Convert.ToDecimal(txtothercharge.Text);
                    _othercharges = _othercharges / 100;
                    _AdditionChgAmt = _othercharges * Convert.ToDecimal(txtttlamt_eurotoindia.Text.Trim());
                    _AdditionChgAmt = _AdditionChgAmt - Convert.ToDecimal(txtttlamt_eurotoindia.Text.Trim());
                    _AdditionChgAmt = decimal.Round(_AdditionChgAmt, 2);
                    _txtOtherAmt.Text = _AdditionChgAmt.ToString();
                    _txtTotalSaleExcludingVat.Text = Convert.ToString(Convert.ToDecimal(txtttlamt_eurotoindia.Text.Trim()) + Convert.ToDecimal(_txtOtherAmt.Text.Trim()));

                }
                else if (rbtLess.Checked == true)

                {
                    _othercharges = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtothercharge.Text);
                    _othercharges = _othercharges / 100;
                    _AdditionChgAmt = _othercharges * Convert.ToDecimal(txtttlamt_eurotoindia.Text.Trim());
                    _AdditionChgAmt = Convert.ToDecimal(txtothercharge.Text) * Convert.ToDecimal(txtttlamt_eurotoindia.Text.Trim());
                    _AdditionChgAmt = _AdditionChgAmt / 100;
                    _AdditionChgAmt = decimal.Round(_AdditionChgAmt, 2);
                    _txtOtherAmt.Text = _AdditionChgAmt.ToString();
                    _txtTotalSaleExcludingVat.Text = Convert.ToString(Convert.ToDecimal(txtttlamt_eurotoindia.Text.Trim()) - Convert.ToDecimal(_txtOtherAmt.Text.Trim()));

                }
                else if (rbtAddValue.Checked == true)

                {
                    _othercharges = Convert.ToDecimal(txtothercharge.Text);
                    _AdditionChgAmt = _othercharges;
                    _AdditionChgAmt = decimal.Round(_AdditionChgAmt, 2);
                    _txtOtherAmt.Text = _AdditionChgAmt.ToString();
                    _txtTotalSaleExcludingVat.Text = Convert.ToString(Convert.ToDecimal(txtttlamt_eurotoindia.Text.Trim()) + Convert.ToDecimal(_txtOtherAmt.Text.Trim()));


                }

                else if (rbtLessVal.Checked == true)

                {
                    _othercharges = Convert.ToDecimal(txtothercharge.Text);
                    _AdditionChgAmt = _othercharges;
                    _AdditionChgAmt = decimal.Round(_AdditionChgAmt, 2);
                    _txtOtherAmt.Text = _AdditionChgAmt.ToString();
                    _txtTotalSaleExcludingVat.Text = Convert.ToString(Convert.ToDecimal(txtttlamt_eurotoindia.Text.Trim()) - Convert.ToDecimal(_txtOtherAmt.Text.Trim()));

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
                txtttlamtinword_eurotoindia.Text = rs.changeCurrencyToWords(Convert.ToDouble(_txtNetAmountIncludingVat.Text.Trim())).ToUpper();
            }
            else if (lblCurr.Text.ToUpper() == "GBP")
            {
                txtttlamtinword_eurotoindia.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(_txtNetAmountIncludingVat.Text.Trim())).ToUpper();
            }
            else if (lblCurr.Text.ToUpper() == "USD")
            {
                txtttlamtinword_eurotoindia.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(_txtNetAmountIncludingVat.Text.Trim())).ToUpper();
            }
           
            if (rbtAdd.Checked == true)
            {
                lblAdditinalChargeAndDiscount.Text = ddlOtherChg.Text.ToUpper() + " " + txtothercharge.Text.ToUpper() + "%";
            }
            if (rbtLess.Checked == true)
            {
                lblAdditinalChargeAndDiscount.Text = ddlOtherChg.Text.ToUpper() + " " + txtothercharge.Text.ToUpper() + "%";
            }


            if (rbtAddValue.Checked == true)
            {
                lblAdditinalChargeAndDiscount.Text = ddlOtherChg.Text.ToUpper() + " " + txtothercharge.Text.ToUpper() + " Value Adding";
            }


            if (rbtLessVal.Checked == true)
            {
                lblAdditinalChargeAndDiscount.Text = ddlOtherChg.Text.ToUpper() + " " + txtothercharge.Text.ToUpper() + " Value Less";
            }
        }
        private void ddlOtherChg_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculationValuesInvoice();
        }
    }
}
