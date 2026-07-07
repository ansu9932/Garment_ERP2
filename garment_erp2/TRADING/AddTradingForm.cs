using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.TRADING
{
    public partial class AddTradingForm : Form
    {
        public AddTradingForm()
        {
            InitializeComponent();
        }
        private void bind_portofdes()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            dt = balacc.getcustomerdetails("getportofdestination");
            ddlportofdischarge.DataSource = dt;
            ddlportofdischarge.DisplayMember = "portofdestination";
            ddlportofdischarge.ValueMember = "portdesid";

        }

        private void AddTradingForm_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            CONTROL_TABINDEX();
            BIND_BRANDNAME();
            BIND_PRODUCT();
            bind_currencyname(); bind_portofdes();
            getitemlistbyzero(); bind_trsupplierlist(); bind_tr_buyingtermscondition();

        }

        private void CONTROL_TABINDEX()
        {

            ddlsuppliername.TabIndex = 0;
            ddlproductname.TabIndex = 1;
            txtsize.TabIndex = 2;
            txtcolor.TabIndex = 3;
            txtqty.TabIndex = 4;
            txtbuyingprice.TabIndex = 5;
            ddlcurrency_buying.TabIndex = 6;
            txtsellingprice.TabIndex = 7;
            ddlcurrency_selling.TabIndex = 8;
            itemdescription.TabIndex = 9;
            ddlshipmode.TabIndex = 10;
            dtpsupplierdeleverdate.TabIndex = 11;
            dtpsupplierintodate.TabIndex = 12;
            ddlbuyingtermsandcondition.TabIndex = 13;
            btnadditemlist.TabIndex = 14;
            ddlsuppliername.TabIndex = 15;

        }
        private void bind_currencyname()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var query1 = (from x in context.currencynamedetails
                          orderby x.currencyid descending
                          select new
                          {
                              x.currencyid,
                              x.currencyname,
                          }).ToList();

            ddlcurrency_buying.DataSource = query1;
            ddlcurrency_buying.DisplayMember = "currencyname";
            ddlcurrency_buying.ValueMember = "currencyid";

            ddlcurrency_selling.DataSource = query1;
            ddlcurrency_selling.DisplayMember = "currencyname";
            ddlcurrency_selling.ValueMember = "currencyid";

        }
        private bool Validation_Productname()
        {
            bool flag = false;

            try
            {

                if (txtproductname.Text.ToString().Trim() == "" || txtproductname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Productname!"); txtproductname.Focus();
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
        private bool Checkifexist_Productname()
        {
            bool flag = false;

            try
            {
                BO_MASTERCHART objmaster = new BO_MASTERCHART();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                objmaster.Productname = txtproductname.Text.Trim();
                DataTable dt = new DataTable();
                dt = balmaster.CHECKGETSTYLENAMELIST("CHECKGETPRODUCTNAMENAMELIST", objmaster);
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Productname Already Exist !"); txtproductname.Focus();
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

        private void BIND_BRANDNAME()
        {
            BAL_ADD_TRADING bal = new BAL_ADD_TRADING();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.BIND_BRANDNAME("BIND_BRANDNAME");
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "BRANDID";
            }
        }

        private void btnproductname_Click(object sender, EventArgs e)
        {
            if (Validation_Productname().Equals(true))
            {
                if (Checkifexist_Productname().Equals(true))
                {
                    BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                    BO_MASTERCHART objmaster = new BO_MASTERCHART();
                    objmaster.Productname = txtproductname.Text.Trim().ToUpper();

                    try
                    {
                        balmaster.insert_productname("insert_productname", objmaster);
                        MessageBox.Show("Productname CREATE SUCCESSFULLY");
                        txtproductname.Text = ""; txtproductname.Focus();
                        BIND_PRODUCT();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void BIND_PRODUCT()
        {
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            DataTable dt = new DataTable();
            dt = null;
            dt = balmaster.GETSTYLENAMELIST("GETPRODUCTNAMENAMELIST");
            if (dt.Rows.Count > 0)
            {
                ddlproductname.DataSource = dt;
                ddlproductname.DisplayMember = "productsubname";
                ddlproductname.ValueMember = "productid";
            }
        }

        private void btnbrandname_Click(object sender, EventArgs e)
        {
            BAL_ADD_TRADING bal = new BAL_ADD_TRADING();
            BO_ADD_TRADING obj = new BO_ADD_TRADING();
            obj.Companyname = txtbrand_master.Text.Trim().ToUpper();
            obj.Brandname = txtbrand_master.Text.Trim().ToUpper();
            obj.Regid = Common.UserID;
            obj.Datetime = DateTime.Now;
            try
            {

                bal.insert_brandname("insert_brandname", obj);
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
                BIND_BRANDNAME();
            }


        }
        private bool Validation_ITEMLIST()
        {
            bool flag = false;

            try
            {

                if (ddlbrandname.Text.ToString().Trim() == "" || ddlbrandname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required BRAND NAME!"); ddlbrandname.Focus();
                }
                else if (ddlproductname.Text.ToString().Trim() == "" || ddlproductname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ProductName!"); ddlproductname.Focus();
                }
                else if (txtcolor.Text.ToString().Trim() == "" || txtcolor.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Color!"); txtcolor.Focus();
                }
                else if (txtsize.Text.ToString().Trim() == "" || txtsize.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Size!"); txtsize.Focus();
                }
                else if (txtbuyingprice.Text.ToString().Trim() == "" || txtbuyingprice.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Buying Price!"); txtbuyingprice.Focus();
                }
                else if (txtsellingprice.Text.ToString().Trim() == "" || txtsellingprice.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Selling Price!"); txtsellingprice.Focus();
                }
                else if (itemdescription.Text.ToString().Trim() == "" || itemdescription.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Item DescripTion!"); itemdescription.Focus();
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
        private void btnadditemlist_Click(object sender, EventArgs e)
        {
            BO_ADD_TRADING objtrad = new BO_ADD_TRADING();
            BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();

            if (Validation_ITEMLIST().Equals(true))
            {
                objtrad.Datetime = DateTime.Now;
                objtrad.Color = txtcolor.Text.Trim().ToUpper();
                objtrad.Size = txtsize.Text.Trim().ToUpper();
                objtrad.Qty = Convert.ToInt32(txtqty.Text.Trim());
                objtrad.Buyingprice = Convert.ToDecimal(txtbuyingprice.Text.Trim());
                objtrad.Sellingprice = Convert.ToDecimal(txtsellingprice.Text.Trim());
                objtrad.Ttlamt = Convert.ToDecimal(txtbuyingprice.Text.Trim()) * Convert.ToDecimal(txtqty.Text.Trim());
                objtrad.Regid = Common.UserID;
                objtrad.Lastupdatedate = DateTime.Now;
                objtrad.Itemdescription = itemdescription.Text.Trim().ToUpper();
                objtrad.Tradingid = 0;
                objtrad.Buyingcurrencyid = Convert.ToInt32(ddlcurrency_buying.SelectedValue.ToString());
                objtrad.Sellingcurrencyid = Convert.ToInt32(ddlcurrency_selling.SelectedValue.ToString());
                objtrad.Buyingshipmode = ddlshipmode.Text.Trim().ToUpper();
                objtrad.Tradingbuyingtermsid = Convert.ToInt32(ddlbuyingtermsandcondition.SelectedValue.ToString());
                objtrad.Supplierintodate = Convert.ToDateTime(dtpsupplierintodate.Text.Trim());
                objtrad.Supplierdeleverydate = Convert.ToDateTime(dtpsupplierdeleverdate.Text.Trim());
                objtrad.Supplierid = Convert.ToInt32(ddlsuppliername.SelectedValue.ToString());
                objtrad.Uom = ddlunit.Text.Trim().ToUpper();
                objtrad.Shpmode = ddlshipmode.Text.Trim().ToUpper();
                objtrad.Portofdischarge = ddlportofdischarge.Text.Trim().ToUpper();
                

                try
                {
                    baltrad.insert_item("insert_item", objtrad);
                    CLEARALL();
                    getitemlistbyzero();

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

        private void getitemlistbyzero()
        {
            BO_ADD_TRADING objtrad = new BO_ADD_TRADING();
            BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();
            DataTable dt = new DataTable();

            dt = baltrad.getitemlistbyzero("getitemlistbyzero", Common.UserID);
            gvtradingform.DataSource = dt;
            Common.gridcolor2(gvtradingform);
        }

        private void CLEARALL()
        {
            //txtcolor.Text = "";
            //txtsize.Text = "";
            //txtqty.Text = "";
            //txtbuyingprice.Text = "";
            //txtsellingprice.Text = "";
            //itemdescription.Text = "";


        }

        private void btngeneratetradingnumber_Click(object sender, EventArgs e)
        {
            BO_ADD_TRADING objtrad = new BO_ADD_TRADING();
            BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();
            DataTable dt = new DataTable();
            Int32 _trid = 0;


            objtrad.Datetime = DateTime.Now;
            objtrad.Master_brandid = Convert.ToInt32(ddlbrandname.SelectedValue.ToString());
            objtrad.Productid = Convert.ToInt32(ddlproductname.SelectedValue.ToString());
            objtrad.Status = "UNAPPROVED";
            objtrad.Generateinstruction = _txtgeneralInstruction.Text.Trim().ToUpper();
            objtrad.Packinginstruction = _txtPackingInstruction.Text.Trim().ToUpper();
            objtrad.Specialinstruction = _txtSpecialInstruction.Text.Trim().ToUpper();

            try
            {
                dt = baltrad.insert("insert", objtrad);
                _trid = Convert.ToInt32(dt.Rows[0][0].ToString());
                objtrad = new BO_ADD_TRADING();
                objtrad.Regid = Common.UserID;
                objtrad.Tradingid = _trid;
                baltrad.updatetradingnumber("updatetradingnumber", objtrad);

                MessageBox.Show("Trading " + _trid + " Number Generated..!");
                getitemlistbyzero();

                if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    this.Text = this.Text + "     [Searching Please Wait...]    ";
                    this.Enabled = false;
                    System.Data.DataTable dtreport = new System.Data.DataTable();
                    baltrad = new global::BAL_ADD_TRADING();
                    dtreport = baltrad.GETTRADINGDETAILSBYUNAPPROVEDBYID("GetTradingdetailsbyTrading_Print", _trid);
                    if (dtreport.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report_TradingReport("TradingPurchaseOrder", "", dtreport, "P");
                        r.Show();
                    }
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void ddlcurrency_buying_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ddlcurrency_selling.Text = ddlcurrency_buying.Text;
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void btnbuyingtermsandcondition_Click(object sender, EventArgs e)
        {
            //Add : BuyingTermsAndCondition

            BO_ADD_TRADING objtr = new BO_ADD_TRADING();
            BAL_ADD_TRADING baltr = new BAL_ADD_TRADING();

            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            try
            {
                objtr.Buyingtermsandcondition = txtbuyingtermsandcondition.Text.Trim().ToUpper();
                objtr.Datetime = DateTime.Now;
                objtr.Regid = Common.UserID;

                baltr.Insert_buyingTermsAndCondition("Insert_buyingTermsAndCondition", objtr);
                txtbuyingtermsandcondition.Text = "";
                bind_tr_buyingtermscondition();
            }
            catch (Exception exp)
            { MessageBox.Show(exp.Message); }


        }

        private void bind_tr_buyingtermscondition()
        {
            BAL_ADD_TRADING baltr = new BAL_ADD_TRADING();
            DataTable dt = new DataTable();
            dt = baltr.gettradingbuyingterms("gettradingbuyingterms");

            ddlbuyingtermsandcondition.DataSource = dt;
            ddlbuyingtermsandcondition.DisplayMember = "paymentterms";
            ddlbuyingtermsandcondition.ValueMember = "tradingbuyingtermsid";

          
        }

        private void btnsuppliername_Click(object sender, EventArgs e)
        {
            //Add : Trading  Supplier Details : 

            BO_ADD_TRADING objtr = new BO_ADD_TRADING();
            BAL_ADD_TRADING baltr = new BAL_ADD_TRADING();

            objtr.Tradingsupplier = txtmaster_suppliername.Text.Trim().ToUpper();
            objtr.Regid = Common.UserID;
            objtr.Datetime = DateTime.Now;

            try
            {
                baltr.Insert_TradingSupplier("Insert_TradingSupplier", objtr);
                txtmaster_suppliername.Text = "";
                bind_trsupplierlist();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void bind_trsupplierlist()
        {
            BAL_ADD_TRADING baltr = new BAL_ADD_TRADING();
            DataTable dt = new DataTable();
            dt = baltr.gettradingsupplierdetails("gettradingsupplierdetails");

            ddlsuppliername.DataSource = dt;
            ddlsuppliername.DisplayMember = "suppliername";
            ddlsuppliername.ValueMember = "trsupplierid";

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ddlcurrency_selling_SelectedIndexChanged(object sender, EventArgs e)
        {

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
    }
}
