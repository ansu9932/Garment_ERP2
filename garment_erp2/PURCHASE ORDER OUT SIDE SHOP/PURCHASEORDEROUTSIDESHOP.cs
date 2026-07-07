using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PURCHASE_ORDER_OUT_SIDE_SHOP
{
    public partial class PURCHASEORDEROUTSIDESHOP : Form
    {
        public PURCHASEORDEROUTSIDESHOP()
        {
            InitializeComponent();
        }

        private void txtunitprice_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            //purchase details out side shop

        }
        private bool Validation_outsidepurchasesmpl()
        {
            bool flag = false;

            try
            {

                if (ddlbrandname.Text.ToString().Trim() == "" || ddlbrandname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required BrandName!"); ddlbrandname.Focus();
                }
                else if (ddlproductname.Text.ToString().Trim() == "" || ddlproductname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ProductName!"); ddlproductname.Focus();
                }
                else if (ddlseason.Text.ToString().Trim() == "" || ddlseason.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Season!"); ddlseason.Focus();
                }
                else if (txtfit.Text.ToString().Trim() == "" || txtfit.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Fit!"); txtfit.Focus();
                }
                else if (ddlcolor.Text.ToString().Trim() == "" || ddlcolor.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Color!"); ddlcolor.Focus();
                }
                else if (ddlsex.Text.ToString().Trim() == "" || ddlsex.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Sex box!"); ddlsex.Focus();
                }
                else if (txtuniteprice.Text.ToString().Trim() == "" || txtuniteprice.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required UnitPrice!"); txtuniteprice.Focus();
                }
                else if (txtstyledetails.Text.ToString().Trim() == "" || txtstyledetails.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required StyelDetails!"); txtstyledetails.Focus();
                }
                else if (txtfbdetails.Text.ToString().Trim() == "" || txtfbdetails.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required FB DETAILS!"); txtfbdetails.Focus();
                }
                else if (txtpurchasebywhome.Text.ToString().Trim() == "" || txtpurchasebywhome.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Purchase By Whome!"); txtpurchasebywhome.Focus();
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
        private void btnadd_Click_1(object sender, EventArgs e)
        {
            if (Validation_outsidepurchasesmpl().Equals(true))
            {
                BO_ADD_PURCHASEOUTSIDE obj = new BO_ADD_PURCHASEOUTSIDE();
                BAL_ADD_PURCHASEOUTSIDESMPL bal = new BAL_ADD_PURCHASEOUTSIDESMPL();
                obj.Purchasedate = Convert.ToDateTime(dtppurchasedate.Text);
                obj.DATETIME = DateTime.Now;
                obj.PRODUCTID = Convert.ToInt32(ddlproductname.SelectedValue.ToString());
                obj.SEASON = ddlseason.Text.Trim().ToString() + txtseasonyear.Text.Trim();
                obj.FITNAME = txtfit.Text.Trim().ToUpper();
                obj.Color = ddlcolor.Text.Trim().ToUpper();
                obj.Sex = ddlsex.Text.Trim().ToUpper();
                obj.UNITPRICE = Convert.ToDecimal(txtuniteprice.Text.Trim());
                obj.MASTER_BRANDID = Convert.ToInt32(ddlbrandname.SelectedValue.ToString());
                obj.PASSQTY = 0;
                obj.ISACTIVE = true;
                obj.PURCHASEBYWHOME = txtpurchasebywhome.Text.Trim().ToUpper();
                obj.QTY = 1;
                obj.REGID = Common.UserID;
                obj.STATUS = "OPEN";
                obj.TOTALVALUE = Convert.ToDecimal(txtuniteprice.Text.Trim()) * 1;
                obj.Styledetails = txtstyledetails.Text.Trim().ToUpper();
                obj.FBDETAILS = txtfbdetails.Text.Trim().ToUpper();
                try
                {
                    bal.insert_purchaseitem("insert_purchaseitem", obj);
                    MessageBox.Show("Data Entered Successfully...!");
                    bind_purchaseitemoutsidelist();
                    txtstyledetails.Text = "";
                    txtfbdetails.Text = "";
                    txtuniteprice.Text = "0";
                    txtfit.Text = "";
                    ddlcolor.Text = "";
                }
                catch (Exception EXP)
                {
                    MessageBox.Show(EXP.Message);
                }
            }
        }

        private void PURCHASEORDEROUTSIDESHOP_Load(object sender, EventArgs e)
        {
            bind_season(); bind_productname();
            bind_purchaseitemoutsidelist();
            bind_deleverybrandname();
            txtpurchasebywhome.Text = Common.username1;
        }
        private void bind_deleverybrandname()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.getbranddeleverylist("getbranddeleverylist");
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandid";
            }
        }
        private void bind_purchaseitemoutsidelist()
        {
            BO_ADD_PURCHASEOUTSIDE obj = new BO_ADD_PURCHASEOUTSIDE();
            BAL_ADD_PURCHASEOUTSIDESMPL bal = new BAL_ADD_PURCHASEOUTSIDESMPL();
            DataTable dt = new DataTable();
            dt = bal.purchaseoutsideitemlist("purchaseoutsideitemlist");
            gvpurchaseoutside.DataSource = dt;
            Common.gridcolor2(gvpurchaseoutside);

        }

        private void bind_productname()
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

        private void bind_season()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = null;
            dt = balacc.checklist_pomislist1111("getseasonlist");
            if (dt.Rows.Count > 0)
            {
                ddlseason.DataSource = dt;
                ddlseason.DisplayMember = "season";
                ddlseason.ValueMember = "season";

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BO_ADD_PURCHASEOUTSIDE obj = new BO_ADD_PURCHASEOUTSIDE();
            BAL_ADD_PURCHASEOUTSIDESMPL bal = new BAL_ADD_PURCHASEOUTSIDESMPL();
            DataTable dt = new DataTable();
            obj.DATETIME = DateTime.Now;
            obj.MASTER_BRANDID = Convert.ToInt32(ddlbrandname.SelectedValue.ToString());
            obj.REGID = Common.UserID;
            try
            {
                dt = bal.insert("insert", obj);
                bind_purchaseitemoutsidelist();
                Int32 _pid = 0;
                _pid = Convert.ToInt32(dt.Rows[0][0].ToString());

                bal.updatepurchasenobyzero("updatepurchasenobyzero", _pid);
                MessageBox.Show("Data Entered Successfully...!");
                bind_purchaseitemoutsidelist();

                if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO TAKE PRINT ..?", "OUT/SIDE PURCHASE SMPLE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {


                    bal = new BAL_ADD_PURCHASEOUTSIDESMPL();
                    DataTable dtprint = new DataTable();
                    dtprint = bal.purchaseoutsideitemlist_viewbyid("purchaseoutsideitemlist_viewbyid", Convert.ToInt32(_pid));

                    if (dtprint.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report_outsideshopprint("purchaseitemoutside", "", dtprint, "L");
                        r.Show();
                    }

                }
            }
            catch (Exception EXP)
            {
                MessageBox.Show(EXP.Message);
            }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            BAL_ADD_PURCHASEOUTSIDESMPL bal = new BAL_ADD_PURCHASEOUTSIDESMPL();
            DataTable dt = new DataTable();
            dt = bal.purchaseoutsideitemlist_viewbyid("purchaseoutsideitemlist_viewbyid", Convert.ToInt32(txtpurchasesmpno.Text.Trim()));

            if (dt.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report_outsideshopprint("purchaseitemoutside", "", dt, "L");
                r.Show();
            }
            
                
        }

        private void txtpurchasesmpno_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
                //dtmain = bal.IU_fabricdetails("ITEMREFEWISETOTALQTY_print", _lpono.ToString());
                //dtreport = dtmain;
                //if (dtreport.Rows.Count > 0)
                //{
                //    rptViewer r = new rptViewer();
                //    r.View_Report("itemrefereneandsizelandmarktotalqty", "", dtreport, "P");
                //    r.Show();
                //}

                BAL_ADD_PURCHASEOUTSIDESMPL bal = new BAL_ADD_PURCHASEOUTSIDESMPL();
                DataTable dt = new DataTable();
                dt = bal.purchaseoutsideitemlist_viewbyid("purchaseoutsideitemlist_viewbyid", Convert.ToInt32(txtpurchasesmpno.Text.Trim()));
                gvpurchaselit.DataSource = dt;
                Common.gridcolor2(gvpurchaselit);

                
            }
        }
    }
}
