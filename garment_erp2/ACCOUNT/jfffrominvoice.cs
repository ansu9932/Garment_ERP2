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
    public partial class jfffrominvoice : Form
    {
        public jfffrominvoice()
        {
            InitializeComponent();
        }

        private void label20_Click(object sender, EventArgs e)
        {

        }
        private void GetInvoiceJFFDetailsbyInvoiceZero()
        {
            bal_add_customer bal1 = new bal_add_customer();
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            dt = bal1.GetInvoiceJFFDetailsbyInvoiceZero("GetInvoiceJFFDetailsbyInvoiceZero");
            if (dt.Rows.Count == 0)
            {
                dt = bal1.GetInvoiceJFFDetailsbyInvoiceZero("GetInvoiceJFFDetailsbyInvoiceZero_Balancepcs");
            }

            dtsum = bal1.GetInvoiceJFFDetailsbyInvoiceZero("GetSumShopItemList");

            if (dtsum.Rows[0][0].ToString() == "")
            {
                dtsum = bal1.GetInvoiceJFFDetailsbyInvoiceZero("GetSumShopItemList_BalanceGoodsPcs");

            }
            gvjffgoods.DataSource = dt;
            Common.gridcolor2(gvjffgoods);
            if (dtsum.Rows.Count > 0)
            {
                txtttlpack.Text = dtsum.Rows[0][0].ToString();
                txtttamt.Text = dtsum.Rows[0][1].ToString();
                RS_N2W1 rs = new RS_N2W1();
                if (txtttamt.Text != "")
                {
                    txtamountinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txtttamt.Text.Trim()));
                }
            }

        }
        private void jfffrominvoice_Load(object sender, EventArgs e)
        {
            bind_portofloading();
            bind_portofdes();
            bind_hscode();
            this.WindowState = FormWindowState.Maximized;
            txtyear.Text = DateTime.Now.Year.ToString();
            txtinvoiceno.Text = "0";
            BIND_BANKNAME();
            bind_deleverybrandname();
            bind_PAYMENTTERMS();
            GetInvoiceJFFDetailsbyInvoiceZero(); getjffinvoicenumber();

        }
        private void getjffinvoicenumber()
        {
            BO_ADD_ACCOUNTINVOICE OBJACC = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getjffinvoicenumber("getjffinvoicenumber");
            if (dt.Rows.Count > 0)
            {
                txtinvoiceno.Text = Convert.ToString(Convert.ToInt32(dt.Rows[0][0].ToString()) + 1);
            }
            else { txtinvoiceno.Text = "1"; }
            //txtinvoiceno.ReadOnly = true;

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
        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
        private void UPDATEINDIAINVOICENUMBER()
        {
            BO_ADD_ACCOUNTINVOICE OBJACC = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            balacc.UpdateShopInvoiceNumber("UpdateShopInvoiceNumber", Convert.ToInt32(txtinvoiceno.Text));

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            RS_N2W1 rs = new RS_N2W1();
            Int32 _inv = 0;
            //GENERATE INVOICE.. SP:insert_accountinvoice
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //ddlbrandname
            if (CHKUPDATEINVOICE.Checked == false)
            {
                objacc.Invoiceno = Convert.ToInt32(txtinvoiceno.Text.Trim());
                objacc.Invoicepattern = lblet.Text.Trim().ToUpper() + "" + txtinvoiceno.Text.Trim() + "/" + txtyear.Text.Trim().ToUpper();
                objacc.Invoicedate1 = Convert.ToDateTime(dtpinvoiceprintdate.Text.Trim());
                objacc.Byseaon = ddlshipmode.Text.Trim();
                objacc.Containernumber = txtcontainerno.Text.Trim().ToUpper();
                objacc.Containersize = txtcontainersize.Text.Trim().ToUpper();
                objacc.Vessel = txtvessel.Text.Trim().ToUpper();
                objacc.Voy = txtvoy.Text.Trim().ToUpper();
                objacc.Portid = Convert.ToInt32(ddlportofloading.SelectedValue.ToString());
                objacc.Year = DateTime.Now.Year.ToString();
                objacc.Hscodeid = Convert.ToInt32(ddlhscode.SelectedValue.ToString());
                objacc.Totalamt = Convert.ToDecimal(txtttamt.Text);
                objacc.Shipby = ddlshipmode.Text.Trim().ToUpper();
                objacc.Regid = Common.UserID;
                objacc.Remark = txtremark.Text.Trim().ToUpper();
                objacc.Fcyid = Convert.ToInt32(Common.fcyid);
                objacc.Awbno = txtawbno.Text.Trim().ToUpper();
                objacc.Portofdestination = ddlportofdestination.Text.Trim();

                objacc.Portofdestination = ddlportofdestination.Text.Trim().ToUpper();
                decimal _finalamt = decimal.Zero;
                objacc.TTLNW = Convert.ToDecimal(txtttlnw.Text);
                objacc.TTLGW = Convert.ToDecimal(txttotalgw.Text);
                objacc.Invoiceqty = Convert.ToDecimal(txtttlpack.Text.Trim());

                objacc.Totalamt = Convert.ToDecimal(txtttamt.Text);
                objacc.AmountInWord = rs.changeNumericToWords(Convert.ToDouble(objacc.Totalamt)); //txtAmtinword.Text.Trim().ToUpper();
                objacc.Paymentid = Convert.ToInt32(ddlpaymentterms.SelectedValue.ToString());
                try
                {
                    bal_add_customer bal1 = new bal_add_customer();
                    _inv = objacc.Invoiceno;
                    bal1.Insert_ShopInvoice("Insert_ShopInvoice", objacc);
                    UPDATEINDIAINVOICENUMBER();
                    getjffinvoicenumber();
                    bind_portofloading();
                    bind_portofdes();
                    bind_hscode();
                    txtyear.Text = DateTime.Now.Year.ToString();
                    BIND_BANKNAME();
                    bind_deleverybrandname();
                    bind_PAYMENTTERMS();
                    //GetInvoiceJFFDetailsbyInvoiceZero(); 
                    MessageBox.Show("Invoice No Generated Successfully...!");

                    if (DialogResult.Yes == MessageBox.Show("Do You want to Take Print  - SHOP INVOICE?", "SHOP INVOICE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {

                        DataTable dtreport = new DataTable();
                        bal_add_accountinvoice bal = new bal_add_accountinvoice();

                        dtreport = bal.gETSHOPDETAILSBYINVOICENO("gETSHOPDETAILSBYINVOICENO", Convert.ToInt32(_inv));
                        //getsummarylistbyinvoicenoFARAHONY
                        if (dtreport.Rows.Count > 0)
                        {
                            rptViewer r = new rptViewer();

                            r.View_Report_EMTACCOUNT("SupplierIndiaInvoice - Copy", "", dtreport, "P");
                            //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                            r.Show();
                        }
                    }


                }
                catch (Exception exp1)
                {
                    MessageBox.Show(exp1.Message);
                }

            }
            else
            {
                objacc = new BO_ADD_ACCOUNTINVOICE();
                bal_add_customer bal1 = new bal_add_customer();
                bal1.UpdateJffInvoiceNumberbyINvoiceno("UpdateJffInvoicebyINvoiceno", Convert.ToInt32(TXTUPDATENVOICENO.Text.Trim()));
                BO_ADD_ACCOUNTINVOICE OBJACC = new BO_ADD_ACCOUNTINVOICE();
                bal_add_accountinvoice balacc1 = new bal_add_accountinvoice();
                balacc1.UpdateShopInvoiceNumber("UpdateShopInvoiceNumber", Convert.ToInt32(TXTUPDATENVOICENO.Text));
                this.Close();
            }
        }
    }
}
