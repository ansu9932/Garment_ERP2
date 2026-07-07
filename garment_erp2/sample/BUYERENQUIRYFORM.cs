using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;
using System.Net.Mail;
using System.Net;
using System.IO;

namespace garment_erp2.sample
{
    public partial class BUYERENQUIRYFORM : Form
    {
        DateTimePicker dtpTgtDate;
        string RateCode = "";
        Common c = new Common();

        public BUYERENQUIRYFORM()
        {
            InitializeComponent();
        }

        public void Control_Tabindex()
        {
            //_txtetfno.TabIndex = 0;
            //_txtcolor.TabIndex = 1;
            //_txtbcr.TabIndex = 2;
            //txtetno.TabIndex = 3;
            //_txtorderqty.TabIndex = 4;

        }
        private void bind_garmentproductname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); dt = null;
            dt = bal.GetRelationshipqty("GarmentProudctlist");

            if (dt.Rows.Count > 0)
            {
                ddlproductname.DataSource = dt;
                ddlproductname.DisplayMember = "productname";
                ddlproductname.ValueMember = "productid";

            }
        }
        private void bind_categoryname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getsubcategoryname("bindtrimscategoryname");
            if (dt.Rows.Count > 0)
            {
                ddlcategoryname.DataSource = dt;
                ddlcategoryname.DisplayMember = "trimscategoryname";
                ddlcategoryname.ValueMember = "trimscategoryid";


            }
        }
        private void BIND_BRANDNAME()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.IU_bomlist1("newcollectionmerch");
            //if (dt.Rows.Count > 0)
            //{
            //    TXTBRANDNAME.DataSource = dt;
            //    TXTBRANDNAME.DisplayMember = "brandname";
            //    TXTBRANDNAME.ValueMember = "brandname";
            //}
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetUserWiseBrandListbyregid("GetUserWiseBrandListbyregid", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                TXTBRANDNAME.DataSource = dt;
                TXTBRANDNAME.DisplayMember = "brandname";
                TXTBRANDNAME.ValueMember = "brandname";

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
                TXTSEASON.DataSource = dt;
                TXTSEASON.DisplayMember = "season";
                TXTSEASON.ValueMember = "season";

            }
        }

        private void BUYERENQUIRYFORM_Load(object sender, EventArgs e)
        {
            Control_Tabindex();
            bind_buyerenquirylist();
            dtpTgtDate = new DateTimePicker();
            dtpTgtDate.Format = DateTimePickerFormat.Short;
            dtpTgtDate.Visible = false;
            dtpTgtDate.Width = 100;
            gvmerchbuyerenquirylist.Controls.Add(dtpTgtDate);
            dtpTgtDate.ValueChanged += this.dtpTgtDate_ValueChanged;
            gvmerchbuyerenquirylist.CellBeginEdit += this.gvmerchbuyerenquirylist_CellBeginEdit;
            gvmerchbuyerenquirylist.CellEndEdit += this.gvmerchbuyerenquirylist_CellEndEdit;
            //BIND_ENQLIST();
            bind_productname();
            bind_stylename();
            bind_merchname();
            bind_categoryname();
            bind_currencyname();
            bind_stylenamelist();
            bind_Productname();
            txtproductname.Enabled = true;
            btnproductname.Enabled = true;
            bind_portofdischarge();
            bind_fcylist();

            BIND_BRANDNAME(); bind_season();
            tabControl1.TabPages.Remove(TBADMINSECTION);

            if (Common.department == "ADMIN DEPARTMENT")
            {
                tabControl1.TabPages.Add(TBADMINSECTION);

            }
            if (Common.department == "ADMIN DEPT")
            {
                tabControl1.TabPages.Add(TBADMINSECTION);

            }
            if (Common.department == "PRODUCTION PLANNER")
            {
                tabControl1.TabPages.Remove(TBADMINSECTION);
                tabControl1.TabPages.Remove(TBENQUIRY);
                tabControl1.TabPages.Remove(TBFABRICSEC);
                tabControl1.TabPages.Remove(TBMERCHCOMMENT);
                tabControl1.TabPages.Remove(tabPage3);

            }

            if (Common.department == "ADMIN DEPT")
            {
                //tabControl1.TabPages.Remove(TBENQUIRY);
                tabControl1.TabPages.Remove(TBFABRICSEC);
                tabControl1.TabPages.Remove(TBMERCHCOMMENT);
                tabControl1.TabPages.Remove(TBPRODUCTIONPLANNER);

            }

            else if (Common.department == "FABRIC DEPT")
            {
                tabControl1.TabPages.Remove(TBENQUIRY);
                tabControl1.TabPages.Remove(TBADMINSECTION);
                tabControl1.TabPages.Remove(TBMERCHCOMMENT);
                tabControl1.TabPages.Remove(TBPRODUCTIONPLANNER);
                tabControl1.TabPages.Remove(tabPage3);

            }
            else if (Common.department == "ERP")
            {
                tabControl1.TabPages.Remove(TBENQUIRY);
                tabControl1.TabPages.Remove(TBADMINSECTION);
                tabControl1.TabPages.Remove(TBMERCHCOMMENT);
                tabControl1.TabPages.Remove(TBPRODUCTIONPLANNER);
                tabControl1.TabPages.Remove(tabPage3);

            }
            else if (Common.department == "MARCHANT")
            {
                tabControl1.TabPages.Remove(TBADMINSECTION);
                tabControl1.TabPages.Remove(TBPRODUCTIONPLANNER);

                tabControl1.TabPages.Remove(TBFABRICSEC);
                tabControl1.TabPages.Remove(tabPage3);


            }

            if (gvorderchart.Rows.Count > 0)
            {
                button2.Visible = true;
            }
            ddlmerchname.Enabled = false;

            if (RBTSINGLE.Checked == true)
            {
                txtbuyusage_admin.Enabled = true;
                txtcostusage_admin.Enabled = true;
                txtadminfbprice.Enabled = true;
                TXTWIDTH.Enabled = true;
                TXTWEIGHT.Enabled = true;
                txtkgrate.Enabled = true;
                txtbuyusage_admin.Text = "0";
                txtcostusage_admin.Text = "0";
                txtadminfbprice.Text = "0";
                TXTWIDTH.Text = "0";
                TXTWEIGHT.Text = "0";
                txtkgrate.Text = "0";


            }
            else if (rbtmultiply.Checked == true)
            {
                txtbuyusage_admin.Enabled = false;
                txtcostusage_admin.Enabled = false;
                txtadminfbprice.Enabled = false;
                TXTWIDTH.Enabled = false;
                TXTWEIGHT.Enabled = false;
                txtkgrate.Enabled = false;

                txtbuyusage_admin.Text = "0";
                txtcostusage_admin.Text = "0";
                txtadminfbprice.Text = "0";
                TXTWIDTH.Text = "0";
                TXTWEIGHT.Text = "0";
                txtkgrate.Text = "0";


            }



            BIND_subcategoryname(Convert.ToInt32(1));




            this.WindowState = FormWindowState.Maximized;
        }
        private void BIND_subcategoryname(Int32 p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GETALL("bindcategoryname");
            if (dt.Rows.Count > 0)
            {

                ddlsubcategoryname.DataSource = dt;
                ddlsubcategoryname.DisplayMember = "subcategoryname";
                ddlsubcategoryname.ValueMember = "trimssubcategoryid";

            }

        }

        private void bind_fcylist()
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCompanyList("GetFactoryDetails");
            if (dt.Rows.Count > 0)
            {
                ddlfactory_costing.DataSource = dt;
                ddlfactory_costing.DisplayMember = "factoryname";
                ddlfactory_costing.ValueMember = "factoryname";
            }


            var getpricceoption = (from x in context.priceoptions
                                   select x).ToList();
            if (getpricceoption.Count() > 0)
            {
                gvPrice.DataSource = getpricceoption;
                Common.gridcolor2(gvPrice);

                cmbpriceoption.DataSource = getpricceoption;
                cmbpriceoption.DisplayMember = "priceoption1";
                cmbpriceoption.ValueMember = "priceoption1";

                ddlPriceOption.DataSource = getpricceoption;
                ddlPriceOption.DisplayMember = "priceoption1";
                ddlPriceOption.ValueMember = "priceoption1";

            }
        }

        private void bind_portofdischarge()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.portofdischarge_garmentcstg("portofdischarge");

            cmbportofdischarge.DataSource = dt;
            cmbportofdischarge.DisplayMember = "portofdischarge";
            cmbportofdischarge.ValueMember = "portofdischarge";

        }

        private void bind_merchname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.BINDDDL2_username("getmerchlistbyenquiryid");
            if (dt.Rows.Count > 0)
            {
                ddlmerchname.DataSource = dt;
                ddlmerchname.DisplayMember = "USERNAME";
                ddlmerchname.ValueMember = "USERNAME";


            }

        }

        private void bind_stylename()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.BINDDDL2_username("getbuyerstylenamelistbyenquiryid");
            if (dt.Rows.Count > 0)
            {
                ddlbuyerstyleno.DataSource = dt;
                ddlbuyerstyleno.DisplayMember = "BuyerStyleName";
                ddlbuyerstyleno.ValueMember = "BuyerStyleName";

            }

        }

        private void bind_productname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.BINDDDL2_username("getproductnamelistbyenquiryid");
            if (dt.Rows.Count > 0)
            {
                ddlproductname.DataSource = dt;
                ddlproductname.DisplayMember = "productname";
                ddlproductname.ValueMember = "productname";

            }
        }

        private void BIND_ENQLIST()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.BINDDDL2_username("open_buyen");
            if (dt.Rows.Count > 0)
            {
                GVBUYENQUIRYLIST.DataSource = dt;
                Common.gridcolor2(GVBUYENQUIRYLIST);

            }
        }
        private bool Validation_Etfno()
        {
            bool flag = false;

            try
            {

                BAL_Add_Febric balfab = new BAL_Add_Febric();
                DataTable dt = new DataTable();
                dt = null;
                dt = balfab.checketfnobyenquiryno("checketfnobyenquiryno", _txtetfno.Text.Trim(), Common.UserID);
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Not Allowed , Each Enquiry Each Etfno, Multiple Color Allowed Only...!"); _txtetfno.Focus();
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

        private bool Validation_costing()
        {
            bool flag = false;

            try
            {

                if (txtfcy_cmvalue_costing.Text.ToString().Trim() == "" || txtfcy_cmvalue_costing.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required FACTORY CM VALUE!"); txtfcy_cmvalue_costing.Focus();
                }
                //else if (cmbpriceoption.Text.ToString().Trim() == "" || cmbpriceoption.Text.ToString().Trim() == null)
                //{
                //    MessageBox.Show("Required PRICE OPTION!"); cmbpriceoption.Focus();
                //}
                //else if (cmbportofdischarge.Text.ToString().Trim() == "" || cmbportofdischarge.Text.ToString().Trim() == null)
                //{
                //    MessageBox.Show("Required PORT OF DISCHARGE!"); cmbportofdischarge.Focus();
                //}
                else if (txtindiaprice.Text.ToString().Trim() == "" || cmbportofdischarge.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required INDIA PRICE!"); cmbportofdischarge.Focus();
                }
                else if (ddlfactory_costing.Text.ToString().Trim() == "" || ddlfactory_costing.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required FactoryName!"); ddlfactory_costing.Focus();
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

        private bool Validation_CostingSelectOrNot()
        {
            bool flag = false;

            try
            {

                foreach (DataGridViewRow dradmin in gvadminlbuyerenquirybyaccept.Rows)
                {
                    if (Convert.ToBoolean(dradmin.Cells[0].Value) == false)
                    {

                    }
                    else
                    {
                        flag = true;
                    }
                }
                if (flag == false)
                {
                    if (chkallgmtcolor.Checked == false)
                    {

                        MessageBox.Show("PLEASE SELECT GARMENT ITEM ROW LIST ..!");

                    }

                    else
                    {
                        flag = true;


                    }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
            return flag;
        }



        private bool Validation_buyerenquiry()
        {
            bool flag = false;

            try
            {

                if (_txtetfno.Text.ToString().Trim() == "" || _txtetfno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ETF NO!"); _txtetfno.Focus();
                }
                else if (_txtcolor.Text.ToString().Trim() == "" || _txtcolor.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required COLOR!"); _txtcolor.Focus();
                }
                else if (_txtbcr.Text.ToString().Trim() == "" || _txtbcr.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required BUYER COLOR REF!"); _txtbcr.Focus();
                }
                else if (txtetno.Text.ToString().Trim() == "" || txtetno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ET NO!"); txtetno.Focus();
                }
                else if (_txtorderqty.Text.ToString().Trim() == "" || _txtorderqty.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ORDER QTY !"); _txtorderqty.Focus();
                }
                else if (txtbuyerstylename.Text.ToString().Trim() == "" || txtbuyerstylename.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required BUYER STYLE NAME!"); txtbuyerstylename.Focus();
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
        private bool Validation_updatebyadmin()
        {
            bool flag = false;

            try
            {

                if (txtupdateetfnoadmin.Text.ToString().Trim() == "" || txtupdateetfnoadmin.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ETF NO!"); txtupdateetfnoadmin.Focus();
                }
                else if (txtupdatecoloradmin.Text.ToString().Trim() == "" || txtupdatecoloradmin.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required COLOR!"); txtupdatecoloradmin.Focus();
                }
                else if (txtbcrupdateadmin.Text.ToString().Trim() == "" || txtbcrupdateadmin.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required BUYER COLOR REF!"); txtbcrupdateadmin.Focus();
                }
                else if (txtordqtyupdateadmin.Text.ToString().Trim() == "" || txtordqtyupdateadmin.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ORDER QTY !"); txtordqtyupdateadmin.Focus();
                }
                else if (txtupdateetnoadmin.Text.ToString().Trim() == "" || txtupdateetnoadmin.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ET NO!"); txtupdateetnoadmin.Focus();
                }

                else if (txtupdateremarkadmin.Text.ToString().Trim() == "" || txtupdateremarkadmin.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("BLANK REMARK/REASON NOT ALLOWED...!...."); txtupdateremarkadmin.Focus();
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
        private bool Validation_ROWMATERIAL_admin()
        {
            bool flag = false;

            try
            {
                if (txtadminbuyerenquiry.Text.ToString().Trim() == "" || txtadminbuyerenquiry.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Enquiry Number!"); txtadminbuyerenquiry.Focus();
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
        // private bool Validation_ROWMATERIAL()
        //{
        //bool flag = false;

        //try
        //{
        //    if (txtsearchbuyerenquiryno.Text.ToString().Trim() == "" || txtsearchbuyerenquiryno.Text.ToString().Trim() == null)
        //    {
        //        MessageBox.Show("Required Enquiry Number!"); txtsearchbuyerenquiryno.Focus();
        //    }


        //    else if (txtconsuption_rowmaterial.Text.ToString().Trim() == "" || txtconsuption_rowmaterial.Text.ToString().Trim() == null)
        //    {
        //        MessageBox.Show("Required CONSUPTION!"); txtconsuption_rowmaterial.Focus();
        //    }
        //    else if (ddluombyrowmaterial.Text.ToString().Trim() == "" || ddluombyrowmaterial.Text.ToString().Trim() == null)
        //    {
        //        MessageBox.Show("Required UOM!"); ddluombyrowmaterial.Focus();
        //    }
        //    else if (txtunitpricebyrowmaterial.Text.ToString().Trim() == "" || txtunitpricebyrowmaterial.Text.ToString().Trim() == null)
        //    {
        //        MessageBox.Show("Required UNIT PRICE!"); txtunitpricebyrowmaterial.Focus();
        //    }
        //    else if (ddlcurrencybyrowmaterial.Text.ToString().Trim() == "" || ddlcurrencybyrowmaterial.Text.ToString().Trim() == null)
        //    {
        //        MessageBox.Show("Required CURRENCY!"); ddlcurrencybyrowmaterial.Focus();
        //    }
        //    else
        //    {
        //        flag = true;
        //    }
        //}
        //catch (Exception ex)
        //{ MessageBox.Show(ex.Message, "Error"); }
        //return flag;
        //}

        private void btnaddqtycolorwise_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (Validation_buyerenquiry().Equals(true))
            {
                if (Validation_Etfno().Equals(true))
                {
                    string _fbstatus = string.Empty;
                    if (rbttobepurchase.Checked == true) { _fbstatus = rbttobepurchase.Text.ToUpper(); }
                    if (rbtstock.Checked == true) { _fbstatus = rbtstock.Text.ToUpper(); }
                    if (rbtnone.Checked == true) { _fbstatus = rbtnone.Text.ToUpper(); }

                    App_Code.styleorderitemdetail b1 = new garment_erp2.App_Code.styleorderitemdetail()
                    {
                        etfno = _txtetfno.Text.Trim(),
                        color = _txtcolor.Text.Trim(),
                        orderqty = Convert.ToInt32(_txtorderqty.Text),
                        buyercolorref = _txtbcr.Text.Trim(),
                        buyerenquiryid = 0,
                        hit_qty = Convert.ToInt32(_txtorderqty.Text),
                        regid = Common.UserID,
                        username = Common.Username1,
                        styleorderid = 0,
                        etno = Convert.ToInt32(txtetno.Text),
                        enquiryconsuption = Convert.ToDecimal(txtenquiryconsup.Text),
                        actualfabricinhousedate = null,
                        totalpcs = Convert.ToDecimal(lbltotalpcs.Text),
                        ispoplan = false,
                        issizetable = false,
                        pono = "-",
                        sizetablecreated = "NO",
                        cmvalue = decimal.Zero,
                        buyerstyleno = txtbuyerstylename.Text.Trim().ToUpper(),
                        garmentdeleverydate = (Convert.ToDateTime(_txtgmtdeleverydate.Text).ToString("dd/MMM/yyyy")).ToUpper(),
                        garmentvalue = Convert.ToDecimal(_txtgarmentvalue.Text),
                        intodate = (Convert.ToDateTime(_txtgmtdeleverydate.Text).AddMonths(1).ToString("dd/MMM/yyyy")),
                        fabricrequirdinhousedate = (Convert.ToDateTime(_txtgmtdeleverydate.Text).AddDays(-70).ToString("dd/MMM/yyyy")),
                        plandate = (Convert.ToDateTime(_txtgmtdeleverydate.Text).AddDays(-15).ToString("dd/MMM/yyyy")),
                        ISPLANNED = "NO",
                        wid = 0,
                        lpono = txtlpono.Text.Trim(),
                        fabricstockstatus = _fbstatus,
                        fabricetfno = _txtetfno.Text.Trim(),
                        fabriccolor = _txtcolor.Text.Trim(),
                        priceoption = ddlPriceOption.Text.Trim(),

                    };
                    context.styleorderitemdetails.InsertOnSubmit(b1);
                    context.SubmitChanges();
                    if (b1.styleorderitemid > 0)
                    {
                        MessageBox.Show("Data Entered Successfully");
                        bind_buyerenquirylist();
                        _txtorderqty.Text = "0"; _txtcolor.Text = ""; _txtbcr.Text = "";
                        txtenquiryconsup.Text = "0"; txtlpono.Text = "0";
                        lbltotalpcs.Text = "0";
                    }
                }
            }

            if (gvorderchart.Rows.Count > 0)
            {
                button2.Visible = true;
            }

        }

        private DataTable bind_viewbuyerenquirylist_histry(Int32 _buyerenquiryid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvorderchart.DataSource = null;
            dt = bal.getbomitemlistbyid("selectallbuyerenquiryhistryreportlist", _buyerenquiryid, Common.UserID);

            return dt;
        }
        private DataTable bind_viewbuyerenquirylist(Int32 _buyerenquiryid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null; lblproductname.Text = "";
            gvorderchart.DataSource = null;
            dt = bal.getbomitemlistbyid("selectallbuyerenquirylist", _buyerenquiryid, Common.UserID);
            if (dt.Rows.Count > 0) { lblproductname.Text = dt.Rows[0]["productname"].ToString().ToUpper(); }
            return dt;
        }
        private void bind_buyerenquirylist()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvorderchart.DataSource = null;
            dt = bal.getbookinglistbyid("getdetailsbybuyerenquirynumberbyzero", Common.UserID);

            if (dt.Rows.Count > 0)
            {
                gvorderchart.DataSource = dt;
                Common.gridcolor1(gvorderchart);
            }
            button2.Enabled = false;
            if (gvorderchart.Rows.Count > 0)
            {
                button2.Enabled = true;
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (_txtinitialcstid.Text == "") { _txtinitialcstid.Text = "0"; }

            if (CHKPRICECODE.Checked == false)
            {

                //TXTSEASON.Text.Trim().ToUpper() + txtseasonyear.Text.Trim().ToUpper(),
                App_Code.buyerenquirydetail b = new garment_erp2.App_Code.buyerenquirydetail()
                {
                    datetime = DateTime.Now,
                    status = "OPEN",
                    username = Common.Username1,
                    productname = ddlproductnamelist.Text.Trim().ToUpper(),
                    regid = Common.UserID,
                    enquirytype = cmbenquirytype.Text.Trim(),
                    brandname = TXTBRANDNAME.Text.Trim(),
                    season = TXTSEASON.Text.Trim().ToUpper() + txtseasonyear.Text.Trim().ToUpper(),
                    leadingtime = txtleadtime_merchant.Text.Trim(),
                    moqpercolor = txtmoqpercolor_merch.Text.Trim(),
                    moqperqty = txtmoqpercolor_merch.Text.Trim(),
                    fbprice = txtfbprice_merch.Text.Trim(),
                    description = txtdescription_merch.Text.Trim(),
                    fbuom = textBox1.Text.Trim(),
                    fabricsailingdate = Convert.ToString(Convert.ToDateTime(dtpfbsailingdt.Text.Trim()).ToString("dd/MMM/yyyy")),
                    cstid = Convert.ToInt32(_txtinitialcstid.Text),
                };
                context.buyerenquirydetails.InsertOnSubmit(b);
                context.SubmitChanges();
                if (b.buyerenquiryid > 0)
                {
                    updatebuyerenquiryno(b.buyerenquiryid);
                    bind_buyerenquirylist();
                    MessageBox.Show(b.buyerenquiryid + "   BUYER ENQUIRY NUMBER GENERATED");
                    _txtorderqty.Text = "0";
                    txtenquiryconsup.Text = "0";
                    lbltotalpcs.Text = "0";
                    BIND_ENQLIST();
                    //SENDINGMAIL(b.buyerenquiryid);
                }
            }
            else if (CHKPRICECODE.Checked == true)
            {
                updatebuyerenquiryno(Convert.ToInt32(txtupdateenquiry.Text.Trim()));
                bind_buyerenquirylist();
                MessageBox.Show(txtupdateenquiry.Text + "   BUYER ENQUIRY NUMBER Updated..");
                _txtorderqty.Text = "0";
                txtenquiryconsup.Text = "0";
                lbltotalpcs.Text = "0";
                BIND_ENQLIST();
            }
            bind_merchname();

        }


        private void SENDINGMAIL(int p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bind_viewbuyerenquirylist_histry(Convert.ToInt32(p));

            if (dt.Rows.Count > 0)
            {
                string _fromemailid = (dt.Rows[0]["USERNAME"].ToString());
                StringBuilder stringBuilder = new StringBuilder();

                string tab = "\t";

                StringBuilder sb = new StringBuilder();

                sb.AppendLine("<html>");
                sb.AppendLine(tab + "<body>");
                sb.AppendLine(tab + tab + "<table border=2>");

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
                        string cellValue = dr[dc] != null ? dr[dc].ToString() : "";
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
                    SmtpClient client = new SmtpClient("smtp.fashionsforever.ae");
                    client.Port = 587;
                    client.EnableSsl = false;
                    client.Timeout = 100000;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = true;
                    client.Credentials = new NetworkCredential(
                      "erp@fashionsforever.ae", "sohel007");
                    MailMessage msg = new MailMessage();
                    //_fromemailid
                    msg.To.Add("merchandising3@eurotrs.ae" + "," + Common.companyid);
                    msg.From = new MailAddress("erp@fashionsforever.ae");
                    msg.Subject = " FABRIC BUY ENQ # " + p.ToString();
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

        private void updatebuyerenquiryno_CLOSED(int p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvorderchart.DataSource = null;
            dt = bal.getbookinglistbyid("updatebuyerenquiryclosed", p);


        }
        private void updatebybuyerenquirybyplanner(string _handoverdt, string _planningfcyname, string _fabricinhousedate, Int32 _styleorderitemid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.updatebybuyerenquirybyplanner("updatebybuyerenquirybyplanner", _planningfcyname, _handoverdt, _fabricinhousedate, _styleorderitemid);


        }
        private void updatebuyerenquiryPRICEBYADMIN(decimal _buyerusage, decimal _costusage, decimal _cmvalue, decimal _GMTVALUE, Int32 _styleorderitemid, string _curr, string _gmtdt, string _plndate, string _fbdt, decimal _indiaprice)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = null;
            if (chkallgmtcolor.Checked == true)
            {
                ////dt = bal.updatebuyerenquiryPRICEBYADMIN("updatebuyerenquiryPRICEBYADMIN", _buyerusage, _costusage, _cmvalue, _GMTVALUE, _styleorderitemid, _curr, _gmtdt, _plndate, _indiaprice);
                //dt = bal.updatebuyerenquiryPRICEBYADMIN_ALLCOLOR("updatebuyerenquiryPRICEBYADMIN", _buyerusage, _costusage, _cmvalue, _GMTVALUE, Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()), _curr, _gmtdt, _plndate, _indiaprice);
                //histryofcomments_BuyerEnquiry_admin1(Convert.ToInt32(txtadminbuyerenquiry.Text), _buyerusage.ToString(), _costusage.ToString(), _cmvalue.ToString(), _GMTVALUE.ToString(), _curr.ToString());

                //dt1 = bal.updategmcost("updategmcost", Convert.ToDecimal(txttmval.Text), Convert.ToDecimal(txtshippingval.Text), Convert.ToDecimal(txtoverheadval.Text), Convert.ToDecimal(txtfinanceval.Text), Convert.ToDecimal(txtwstageval.Text), Convert.ToDecimal(txttestingval.Text), Convert.ToInt32(txtadminbuyerenquiry.Text), Convert.ToDecimal(txtmargine.Text), Convert.ToDecimal(txtgmtcstval.Text));
                //string _operator = string.Empty;
                //if (rbtdivid.Checked == true) { _operator = "DIVISION"; }
                //if (rbtmultiply.Checked == true) { _operator = "MULTIPLICATION"; }


                //App_Code.erpdbDataContext context = new erpdbDataContext();

                //App_Code.garmentcostinglist gm = new garmentcostinglist()
                //{
                //    buyerenquiryid = Convert.ToInt32(txtadminbuyerenquiry.Text),
                //    categoryname = "FB_ENQUIRY",
                //    cmvale = Convert.ToDecimal(txtcmvalue_admin.Text),
                //    convertvalue = Convert.ToDecimal(txtconvertvalue.Text),
                //    discountpercentage = Convert.ToDecimal(txtdiscount.Text),
                //    dutypercentage = Convert.ToDecimal(txtduty.Text),
                //    emtvalue = Convert.ToDecimal(txtemtval.Text),
                //    finalgmtcost = Convert.ToDecimal(txtgmtcstval.Text),
                //    finance = Convert.ToDecimal(txtfinanceval.Text),
                //    frieghtval = Convert.ToDecimal(txtfrieghtval.Text),
                //    margine = Convert.ToDecimal(txtmargine.Text),
                //    ncrvalue = Convert.ToDecimal(txtncr.Text),
                //    oprand = _operator.ToUpper(),
                //    overhead = Convert.ToDecimal(txtoverheadval.Text),
                //    shipping = Convert.ToDecimal(txtshippingval.Text),
                //    testing = Convert.ToDecimal(txttestingval.Text),
                //    trimsvalue = Convert.ToDecimal(txttmval.Text),
                //    ttlgmcost = Convert.ToDecimal(txtgmtval_admin.Text),
                //    wastage = Convert.ToDecimal(txtwstageval.Text),
                //    datetime = DateTime.Now,
                //    convertcurrencyname = ddlcurren_admin.Text.Trim(),
                //    regid = Common.UserID,
                //    sampleid = 0,
                //    styleorderitemid = Convert.ToInt32(lbladminid.Text),
                //    buyusage = Convert.ToDecimal(txtbuyusage_admin.Text),
                //    condition = txtconditin_admin.Text.Trim().ToUpper(),
                //    cstusage = Convert.ToDecimal(txtcostusage_admin.Text),
                //    fbprice = Convert.ToDecimal(txtadminfbprice.Text),
                //    fbsellingdt = lblfbsaildate.Text.Trim(),
                //    fbunit = txtadminfbpriceuom.Text.Trim(),
                //    age = txtage_admin.Text.Trim(),
                //    costingfactoryname = ddlfactory_costing.Text.Trim(),
                //    targetgmtpcs = txtgmtpcs.Text.Trim(),
                //    fcycmvalue = txtfcy_cmvalue_costing.Text.Trim(),
                //    fbportofdischarge = cmbportofdischarge.Text.Trim().ToUpper(),
                //    indiaprice = Convert.ToDecimal(txtindiaprice.Text.Trim()),
                //    priceoption = cmbpriceoption.Text.Trim(),

                //};
                //context.garmentcostinglists.InsertOnSubmit(gm);
                //context.SubmitChanges();


                foreach (DataGridViewRow dradmin in gvadminlbuyerenquirybyaccept.Rows)
                {
                    _styleorderitemid = Convert.ToInt32(dradmin.Cells["styleorderitemid"].Value);

                    if (RBTMUL.Checked == true)
                    {
                        DataTable dt_mulfabric = new DataTable();
                        BAL_booking bal1 = new BAL_booking();
                        dt_mulfabric = bal1.GetMultipleFabricbyEnquiryID("GetMultipleFabricbyEnquiryID", Convert.ToInt32(txtadminbuyerenquiry.Text));

                        for (int k = 0; k < dt_mulfabric.Rows.Count; k++)
                        {
                            _buyerusage = Convert.ToDecimal(dt_mulfabric.Rows[k]["buyusage"].ToString());
                            _costusage = Convert.ToDecimal(dt_mulfabric.Rows[k]["cstusage"].ToString());
                            string _etfno = string.Empty;
                            string _color = string.Empty;
                            _etfno = Convert.ToString(dt_mulfabric.Rows[k]["etfno"].ToString());
                            _color = Convert.ToString(dt_mulfabric.Rows[k]["color"].ToString());

                            decimal _fbprice = decimal.Zero;
                            _fbprice = Convert.ToDecimal(dt_mulfabric.Rows[k]["fbprice"].ToString());

                            dt = bal.updatebuyerenquiryPRICEBYADMIN("updatebuyerenquiryPRICEBYADMIN", _buyerusage, _costusage, _cmvalue, _GMTVALUE, _styleorderitemid, _curr, _gmtdt, _plndate, _indiaprice);
                            histryofcomments_BuyerEnquiry_admin11_Multiplefabr(Convert.ToInt32(txtadminbuyerenquiry.Text), _buyerusage.ToString(), _costusage.ToString(), _cmvalue.ToString(), _GMTVALUE.ToString(), _curr.ToString(), _styleorderitemid, _fbprice, _etfno, _color);
                            dt1 = bal.updategmcost("updategmcost", Convert.ToDecimal(txttmval.Text), Convert.ToDecimal(txtshippingval.Text), Convert.ToDecimal(txtoverheadval.Text), Convert.ToDecimal(txtfinanceval.Text), Convert.ToDecimal(txtwstageval.Text), Convert.ToDecimal(txttestingval.Text), Convert.ToInt32(txtadminbuyerenquiry.Text), Convert.ToDecimal(txtmargine.Text), Convert.ToDecimal(txtgmtcstval.Text));
                            string _operator = string.Empty;
                            string _fbcsttype = string.Empty;
                            if (rbtdivid.Checked == true) { _operator = "DIVISION"; }
                            if (rbtmultiply.Checked == true) { _operator = "MULTIPLICATION"; }
                            if (RBTSINGLE.Checked == true) { _fbcsttype = "SINGLE FABRIC"; }
                            if (RBTMUL.Checked == true) { _fbcsttype = "MULTIPLE FABRIC"; }

                            App_Code.erpdbDataContext context = new erpdbDataContext();

                            App_Code.garmentcostinglist gm = new garmentcostinglist()
                            {
                                buyerenquiryid = Convert.ToInt32(txtadminbuyerenquiry.Text),
                                categoryname = "FB_ENQUIRY",
                                cmvale = Convert.ToDecimal(txtcmvalue_admin.Text),
                                convertvalue = Convert.ToDecimal(txtconvertvalue.Text),
                                discountpercentage = Convert.ToDecimal(txtdiscount.Text),
                                dutypercentage = Convert.ToDecimal(txtduty.Text),
                                emtvalue = Convert.ToDecimal(txtemtval.Text),
                                finalgmtcost = Convert.ToDecimal(txtgmtcstval.Text),
                                finance = Convert.ToDecimal(txtfinanceval.Text),
                                frieghtval = Convert.ToDecimal(txtfrieghtval.Text),
                                margine = Convert.ToDecimal(txtmargine.Text),
                                ncrvalue = Convert.ToDecimal(txtncr.Text),
                                oprand = _operator.ToUpper(),
                                overhead = Convert.ToDecimal(txtoverheadval.Text),
                                shipping = Convert.ToDecimal(txtshippingval.Text),
                                testing = Convert.ToDecimal(txttestingval.Text),
                                trimsvalue = Convert.ToDecimal(txttmval.Text),
                                ttlgmcost = Convert.ToDecimal(txtgmtval_admin.Text),
                                wastage = Convert.ToDecimal(txtwstageval.Text),
                                datetime = DateTime.Now,
                                convertcurrencyname = ddlcurren_admin.Text.Trim(),
                                regid = Common.UserID,
                                sampleid = 0,
                                styleorderitemid = Convert.ToInt32(dradmin.Cells["styleorderitemid"].Value),
                                buyusage = Convert.ToDecimal(txtbuyusage_admin.Text),
                                condition = txtconditin_admin.Text.Trim().ToUpper(),
                                cstusage = Convert.ToDecimal(txtcostusage_admin.Text),
                                fbprice = Convert.ToDecimal(txtadminfbprice.Text),
                                fbsellingdt = lblfbsaildate.Text.Trim(),
                                fbunit = txtadminfbpriceuom.Text.Trim(),
                                age = txtage_admin.Text.Trim(),
                                costingfactoryname = ddlfactory_costing.Text.Trim(),
                                targetgmtpcs = txtgmtpcs.Text.Trim(),
                                fcycmvalue = txtfcy_cmvalue_costing.Text.Trim(),
                                fbportofdischarge = cmbportofdischarge.Text.Trim().ToUpper(),
                                indiaprice = Convert.ToDecimal(txtindiaprice.Text.Trim()),
                                priceoption = cmbpriceoption.Text.Trim(),
                                shipmode = ddlshipmode.Text.Trim(),
                                fabriccsttype = _fbcsttype.ToUpper(),
                                fcycurrency = ddlfcy_cmvalue_costing_currenty.Text.ToUpper(),


                            };
                            context.garmentcostinglists.InsertOnSubmit(gm);
                            context.SubmitChanges();
                        }
                    }
                    else
                    {

                        dt = bal.updatebuyerenquiryPRICEBYADMIN("updatebuyerenquiryPRICEBYADMIN", _buyerusage, _costusage, _cmvalue, _GMTVALUE, _styleorderitemid, _curr, _gmtdt, _plndate, _indiaprice);
                        histryofcomments_BuyerEnquiry_admin11(Convert.ToInt32(txtadminbuyerenquiry.Text), _buyerusage.ToString(), _costusage.ToString(), _cmvalue.ToString(), _GMTVALUE.ToString(), _curr.ToString(), _styleorderitemid, Convert.ToDecimal(txtadminfbprice.Text.Trim()));
                        dt1 = bal.updategmcost("updategmcost", Convert.ToDecimal(txttmval.Text), Convert.ToDecimal(txtshippingval.Text), Convert.ToDecimal(txtoverheadval.Text), Convert.ToDecimal(txtfinanceval.Text), Convert.ToDecimal(txtwstageval.Text), Convert.ToDecimal(txttestingval.Text), Convert.ToInt32(txtadminbuyerenquiry.Text), Convert.ToDecimal(txtmargine.Text), Convert.ToDecimal(txtgmtcstval.Text));
                        string _operator = string.Empty;
                        string _fbcsttype = string.Empty;
                        if (rbtdivid.Checked == true) { _operator = "DIVISION"; }
                        if (rbtmultiply.Checked == true) { _operator = "MULTIPLICATION"; }
                        if (RBTSINGLE.Checked == true) { _fbcsttype = "SINGLE FABRIC"; }
                        if (RBTMUL.Checked == true) { _fbcsttype = "MULTIPLE FABRIC"; }

                        App_Code.erpdbDataContext context = new erpdbDataContext();

                        App_Code.garmentcostinglist gm = new garmentcostinglist()
                        {
                            buyerenquiryid = Convert.ToInt32(txtadminbuyerenquiry.Text),
                            categoryname = "FB_ENQUIRY",
                            cmvale = Convert.ToDecimal(txtcmvalue_admin.Text),
                            convertvalue = Convert.ToDecimal(txtconvertvalue.Text),
                            discountpercentage = Convert.ToDecimal(txtdiscount.Text),
                            dutypercentage = Convert.ToDecimal(txtduty.Text),
                            emtvalue = Convert.ToDecimal(txtemtval.Text),
                            finalgmtcost = Convert.ToDecimal(txtgmtcstval.Text),
                            finance = Convert.ToDecimal(txtfinanceval.Text),
                            frieghtval = Convert.ToDecimal(txtfrieghtval.Text),
                            margine = Convert.ToDecimal(txtmargine.Text),
                            ncrvalue = Convert.ToDecimal(txtncr.Text),
                            oprand = _operator.ToUpper(),
                            overhead = Convert.ToDecimal(txtoverheadval.Text),
                            shipping = Convert.ToDecimal(txtshippingval.Text),
                            testing = Convert.ToDecimal(txttestingval.Text),
                            trimsvalue = Convert.ToDecimal(txttmval.Text),
                            ttlgmcost = Convert.ToDecimal(txtgmtval_admin.Text),
                            wastage = Convert.ToDecimal(txtwstageval.Text),
                            datetime = DateTime.Now,
                            convertcurrencyname = ddlcurren_admin.Text.Trim(),
                            regid = Common.UserID,
                            sampleid = 0,
                            styleorderitemid = Convert.ToInt32(dradmin.Cells["styleorderitemid"].Value),
                            buyusage = Convert.ToDecimal(txtbuyusage_admin.Text),
                            condition = txtconditin_admin.Text.Trim().ToUpper(),
                            cstusage = Convert.ToDecimal(txtcostusage_admin.Text),
                            fbprice = Convert.ToDecimal(txtadminfbprice.Text),
                            fbsellingdt = lblfbsaildate.Text.Trim(),
                            fbunit = txtadminfbpriceuom.Text.Trim(),
                            age = txtage_admin.Text.Trim(),
                            costingfactoryname = ddlfactory_costing.Text.Trim(),
                            targetgmtpcs = txtgmtpcs.Text.Trim(),
                            fcycmvalue = txtfcy_cmvalue_costing.Text.Trim(),
                            fbportofdischarge = cmbportofdischarge.Text.Trim().ToUpper(),
                            indiaprice = Convert.ToDecimal(txtindiaprice.Text.Trim()),
                            priceoption = cmbpriceoption.Text.Trim(),
                            shipmode = ddlshipmode.Text.Trim(),
                            fabriccsttype = _fbcsttype.ToUpper(),
                            fcycurrency = ddlfcy_cmvalue_costing_currenty.Text.ToUpper(),


                        };
                        context.garmentcostinglists.InsertOnSubmit(gm);
                        context.SubmitChanges();


                    }
                }

            }
            else
            {
                foreach (DataGridViewRow dradmin in gvadminlbuyerenquirybyaccept.Rows)
                {
                    if (Convert.ToBoolean(dradmin.Cells[0].Value) == true)
                    {
                        _styleorderitemid = Convert.ToInt32(dradmin.Cells["styleorderitemid"].Value);

                        if (RBTMUL.Checked == true)
                        {
                            DataTable dt_mulfabric = new DataTable();
                            BAL_booking bal1 = new BAL_booking();
                            dt_mulfabric = bal1.GetMultipleFabricbyEnquiryID("GetMultipleFabricbyEnquiryID", Convert.ToInt32(txtadminbuyerenquiry.Text));

                            for (int k = 0; k < dt_mulfabric.Rows.Count; k++)
                            {
                                _buyerusage = Convert.ToDecimal(dt_mulfabric.Rows[k]["buyusage"].ToString());
                                _costusage = Convert.ToDecimal(dt_mulfabric.Rows[k]["cstusage"].ToString());

                                dt = bal.updatebuyerenquiryPRICEBYADMIN("updatebuyerenquiryPRICEBYADMIN", _buyerusage, _costusage, _cmvalue, _GMTVALUE, _styleorderitemid, _curr, _gmtdt, _plndate, _indiaprice);
                                histryofcomments_BuyerEnquiry_admin11(Convert.ToInt32(txtadminbuyerenquiry.Text), _buyerusage.ToString(), _costusage.ToString(), _cmvalue.ToString(), _GMTVALUE.ToString(), _curr.ToString(), _styleorderitemid, Convert.ToDecimal(dt_mulfabric.Rows[k]["fbprice"].ToString()));
                                dt1 = bal.updategmcost("updategmcost", Convert.ToDecimal(txttmval.Text), Convert.ToDecimal(txtshippingval.Text), Convert.ToDecimal(txtoverheadval.Text), Convert.ToDecimal(txtfinanceval.Text), Convert.ToDecimal(txtwstageval.Text), Convert.ToDecimal(txttestingval.Text), Convert.ToInt32(txtadminbuyerenquiry.Text), Convert.ToDecimal(txtmargine.Text), Convert.ToDecimal(txtgmtcstval.Text));
                                string _operator = string.Empty;
                                string _fbcsttype = string.Empty;
                                if (rbtdivid.Checked == true) { _operator = "DIVISION"; }
                                if (rbtmultiply.Checked == true) { _operator = "MULTIPLICATION"; }
                                if (RBTSINGLE.Checked == true) { _fbcsttype = "SINGLE FABRIC"; }
                                if (RBTMUL.Checked == true) { _fbcsttype = "MULTIPLE FABRIC"; }

                                App_Code.erpdbDataContext context = new erpdbDataContext();

                                App_Code.garmentcostinglist gm = new garmentcostinglist()
                                {
                                    buyerenquiryid = Convert.ToInt32(txtadminbuyerenquiry.Text),
                                    categoryname = "FB_ENQUIRY",
                                    cmvale = Convert.ToDecimal(txtcmvalue_admin.Text),
                                    convertvalue = Convert.ToDecimal(txtconvertvalue.Text),
                                    discountpercentage = Convert.ToDecimal(txtdiscount.Text),
                                    dutypercentage = Convert.ToDecimal(txtduty.Text),
                                    emtvalue = Convert.ToDecimal(txtemtval.Text),
                                    finalgmtcost = Convert.ToDecimal(txtgmtcstval.Text),
                                    finance = Convert.ToDecimal(txtfinanceval.Text),
                                    frieghtval = Convert.ToDecimal(txtfrieghtval.Text),
                                    margine = Convert.ToDecimal(txtmargine.Text),
                                    ncrvalue = Convert.ToDecimal(txtncr.Text),
                                    oprand = _operator.ToUpper(),
                                    overhead = Convert.ToDecimal(txtoverheadval.Text),
                                    shipping = Convert.ToDecimal(txtshippingval.Text),
                                    testing = Convert.ToDecimal(txttestingval.Text),
                                    trimsvalue = Convert.ToDecimal(txttmval.Text),
                                    ttlgmcost = Convert.ToDecimal(txtgmtval_admin.Text),
                                    wastage = Convert.ToDecimal(txtwstageval.Text),
                                    datetime = DateTime.Now,
                                    convertcurrencyname = ddlcurren_admin.Text.Trim(),
                                    regid = Common.UserID,
                                    sampleid = 0,
                                    styleorderitemid = Convert.ToInt32(dradmin.Cells["styleorderitemid"].Value),
                                    buyusage = Convert.ToDecimal(txtbuyusage_admin.Text),
                                    condition = txtconditin_admin.Text.Trim().ToUpper(),
                                    cstusage = Convert.ToDecimal(txtcostusage_admin.Text),
                                    fbprice = Convert.ToDecimal(txtadminfbprice.Text),
                                    fbsellingdt = lblfbsaildate.Text.Trim(),
                                    fbunit = txtadminfbpriceuom.Text.Trim(),
                                    age = txtage_admin.Text.Trim(),
                                    costingfactoryname = ddlfactory_costing.Text.Trim(),
                                    targetgmtpcs = txtgmtpcs.Text.Trim(),
                                    fcycmvalue = txtfcy_cmvalue_costing.Text.Trim(),
                                    fbportofdischarge = cmbportofdischarge.Text.Trim().ToUpper(),
                                    indiaprice = Convert.ToDecimal(txtindiaprice.Text.Trim()),
                                    priceoption = cmbpriceoption.Text.Trim(),
                                    shipmode = ddlshipmode.Text.Trim(),
                                    fabriccsttype = _fbcsttype.ToUpper()

                                };
                                context.garmentcostinglists.InsertOnSubmit(gm);
                                context.SubmitChanges();
                            }
                        }
                        else
                        {

                            dt = bal.updatebuyerenquiryPRICEBYADMIN("updatebuyerenquiryPRICEBYADMIN", _buyerusage, _costusage, _cmvalue, _GMTVALUE, _styleorderitemid, _curr, _gmtdt, _plndate, _indiaprice);
                            histryofcomments_BuyerEnquiry_admin11(Convert.ToInt32(txtadminbuyerenquiry.Text), _buyerusage.ToString(), _costusage.ToString(), _cmvalue.ToString(), _GMTVALUE.ToString(), _curr.ToString(), _styleorderitemid, Convert.ToDecimal(txtadminfbprice.Text.Trim()));
                            dt1 = bal.updategmcost("updategmcost", Convert.ToDecimal(txttmval.Text), Convert.ToDecimal(txtshippingval.Text), Convert.ToDecimal(txtoverheadval.Text), Convert.ToDecimal(txtfinanceval.Text), Convert.ToDecimal(txtwstageval.Text), Convert.ToDecimal(txttestingval.Text), Convert.ToInt32(txtadminbuyerenquiry.Text), Convert.ToDecimal(txtmargine.Text), Convert.ToDecimal(txtgmtcstval.Text));
                            string _operator = string.Empty;
                            string _fbcsttype = string.Empty;
                            if (rbtdivid.Checked == true) { _operator = "DIVISION"; }
                            if (rbtmultiply.Checked == true) { _operator = "MULTIPLICATION"; }
                            if (RBTSINGLE.Checked == true) { _fbcsttype = "SINGLE FABRIC"; }
                            if (RBTMUL.Checked == true) { _fbcsttype = "MULTIPLE FABRIC"; }

                            App_Code.erpdbDataContext context = new erpdbDataContext();

                            App_Code.garmentcostinglist gm = new garmentcostinglist()
                            {
                                buyerenquiryid = Convert.ToInt32(txtadminbuyerenquiry.Text),
                                categoryname = "FB_ENQUIRY",
                                cmvale = Convert.ToDecimal(txtcmvalue_admin.Text),
                                convertvalue = Convert.ToDecimal(txtconvertvalue.Text),
                                discountpercentage = Convert.ToDecimal(txtdiscount.Text),
                                dutypercentage = Convert.ToDecimal(txtduty.Text),
                                emtvalue = Convert.ToDecimal(txtemtval.Text),
                                finalgmtcost = Convert.ToDecimal(txtgmtcstval.Text),
                                finance = Convert.ToDecimal(txtfinanceval.Text),
                                frieghtval = Convert.ToDecimal(txtfrieghtval.Text),
                                margine = Convert.ToDecimal(txtmargine.Text),
                                ncrvalue = Convert.ToDecimal(txtncr.Text),
                                oprand = _operator.ToUpper(),
                                overhead = Convert.ToDecimal(txtoverheadval.Text),
                                shipping = Convert.ToDecimal(txtshippingval.Text),
                                testing = Convert.ToDecimal(txttestingval.Text),
                                trimsvalue = Convert.ToDecimal(txttmval.Text),
                                ttlgmcost = Convert.ToDecimal(txtgmtval_admin.Text),
                                wastage = Convert.ToDecimal(txtwstageval.Text),
                                datetime = DateTime.Now,
                                convertcurrencyname = ddlcurren_admin.Text.Trim(),
                                regid = Common.UserID,
                                sampleid = 0,
                                styleorderitemid = Convert.ToInt32(dradmin.Cells["styleorderitemid"].Value),
                                buyusage = Convert.ToDecimal(txtbuyusage_admin.Text),
                                condition = txtconditin_admin.Text.Trim().ToUpper(),
                                cstusage = Convert.ToDecimal(txtcostusage_admin.Text),
                                fbprice = Convert.ToDecimal(txtadminfbprice.Text),
                                fbsellingdt = lblfbsaildate.Text.Trim(),
                                fbunit = txtadminfbpriceuom.Text.Trim(),
                                age = txtage_admin.Text.Trim(),
                                costingfactoryname = ddlfactory_costing.Text.Trim(),
                                targetgmtpcs = txtgmtpcs.Text.Trim(),
                                fcycmvalue = txtfcy_cmvalue_costing.Text.Trim(),
                                fbportofdischarge = cmbportofdischarge.Text.Trim().ToUpper(),
                                indiaprice = Convert.ToDecimal(txtindiaprice.Text.Trim()),
                                priceoption = cmbpriceoption.Text.Trim(),
                                shipmode = ddlshipmode.Text.Trim(),
                                fabriccsttype = _fbcsttype.ToUpper()

                            };
                            context.garmentcostinglists.InsertOnSubmit(gm);
                            context.SubmitChanges();


                        }
                    }

                }

                //dt = bal.updatebuyerenquiryPRICEBYADMIN_ALLCOLOR("updatebuyerenquiryPRICEBYADMIN", _buyerusage, _costusage, _cmvalue, _GMTVALUE, Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()), _curr, _gmtdt, _plndate, _indiaprice);

            }

        }

        private void updatebuyerenquiryno(int p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvorderchart.DataSource = null;
            dt = bal.getbomitemlistbyid("updatebuyerenquirybyzeroandregid", p, Common.UserID);
            BAL_MASTERCHART BALM = new BAL_MASTERCHART();
            foreach (DataGridViewRow rw in gvadminlbuyerenquirybyaccept.Rows)
            {
                //SP UPDATEGMTDATEANDVALUE

                decimal _GMTVALUE = Convert.ToDecimal(txtgmtval_admin.Text.Trim());
                string _currencyname = Convert.ToString(ddlcurren_admin.Text.Trim()).ToUpper();

                string _gmtdate = (Convert.ToDateTime(lblgmtdate.Text).ToString("dd/MMM/yyyy")).ToUpper();
                string _FBdate = (Convert.ToDateTime(lblfbsaildate.Text).ToString("dd/MMM/yyyy")).ToUpper();
                string _plandate = (Convert.ToDateTime(lblgmtdate.Text).AddDays(-15).ToString("dd/MMM/yyyy"));
                string _intodate = (Convert.ToDateTime(lblgmtdate.Text).AddMonths(1).ToString("dd/MMM/yyyy"));


                BALM.UPDATEGMTDATEANDVALUE("UPDATEGMTDATEANDVALUE", _GMTVALUE, _currencyname, _gmtdate, _intodate, _plandate, _FBdate, Convert.ToInt32(gvadminlbuyerenquirybyaccept.Rows[0].Cells["STYLEORDERITEMID"].Value.ToString()));

            }
        }

        private void txtfabbuyerenquiry_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvfabbuyerenquirylist.Columns.Clear();

                DataTable dt = new DataTable();
                dt = bind_viewbuyerenquirylist_histry(Convert.ToInt32(txtfabbuyerenquiry.Text));
                gvfabbuyerenquirylist.DataSource = dt;
                Common.gridcolor1(gvfabbuyerenquirylist);
                VIEWCOMMENTLIST(Convert.ToInt32(txtfabbuyerenquiry.Text));

                //gvfabbuyerenquirylist.Columns["styleorderitemid"].Visible = false;
                gvfabbuyerenquirylist.Columns["regid"].Visible = false;

                //gvviewfabricbuyerenquirylist.Columns["styleorderitemid"].Visible = false;


                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvfabbuyerenquirylist.Columns.Add(btn);
                btn.HeaderText = "Details";
                btn.Text = "Click Me";
                btn.Name = "btnshowdetails";
                btn.UseColumnTextForButtonValue = true;


                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvfabbuyerenquirylist.Columns.Add(btn1);
                btn1.HeaderText = "Add";
                btn1.Text = "Add";
                btn1.Name = "btnshowdetails1";
                btn1.UseColumnTextForButtonValue = true;


            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            foreach (DataGridViewRow rw in gvfabbuyerenquirylist.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    Int32 _styleorderitemid = 0;
                    string _moqpercolor = string.Empty;
                    string _moqperqty = string.Empty;
                    string _leadingtime = string.Empty;
                    string _condition = string.Empty;
                    string _price = string.Empty;
                    string _curr = string.Empty;

                    _styleorderitemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                    _moqpercolor = Convert.ToString(rw.Cells[4].Value.ToString());
                    _moqperqty = Convert.ToString(rw.Cells[5].Value.ToString());
                    _leadingtime = Convert.ToString(rw.Cells[3].Value.ToString());
                    _condition = Convert.ToString(rw.Cells[6].Value.ToString());
                    _price = Convert.ToString(rw.Cells[1].Value.ToString());
                    _curr = Convert.ToString(rw.Cells[2].Value.ToString());

                    App_Code.buyerenquiryhistrydetail b = new garment_erp2.App_Code.buyerenquiryhistrydetail()
                    {
                        buyerenquiryid = Convert.ToInt32(txtfabbuyerenquiry.Text),
                        condition = _condition.ToUpper(),
                        fabricprice = _price,
                        leadingtime = _leadingtime,
                        moqperqty = _moqperqty,
                        moqpercolor = _moqpercolor,
                        username = Common.Username1,
                        datetime = DateTime.Now,
                        styleorderitemid = _styleorderitemid,
                        currencyname = _curr,

                    };
                    context.buyerenquiryhistrydetails.InsertOnSubmit(b);
                    context.SubmitChanges();
                }

            }
            MessageBox.Show("Data Update Successfully ");

            DataTable dt = new DataTable();
            dt = bind_viewbuyerenquirylist(Convert.ToInt32(txtfabbuyerenquiry.Text));
            gvfabbuyerenquirylist.DataSource = dt;
            Common.gridcolor1(gvfabbuyerenquirylist);


        }

        private void gvfabbuyerenquirylist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvfabbuyerenquirylist.IsCurrentCellDirty)
            {
                gvfabbuyerenquirylist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void txtsearchbuyerenquiryno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                gvmerchbuyerenquirylist.Columns.Clear();


                DataGridViewCheckBoxColumn btn111 = new DataGridViewCheckBoxColumn();


                gvmerchbuyerenquirylist.Columns.Add(btn111);
                btn111.HeaderText = "SELECT";
                btn111.Name = "CHKSELECT";


                DataTable dt = new DataTable();
                dt = bind_viewbuyerenquirylist(Convert.ToInt32(txtsearchbuyerenquiryno.Text));
                gvmerchbuyerenquirylist.DataSource = dt;
                Common.gridcolor1(gvmerchbuyerenquirylist);


                VIEWCOMMENTLIST_merch(Convert.ToInt32(txtsearchbuyerenquiryno.Text));

                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

                gvmerchbuyerenquirylist.Columns.Add(btn11);
                btn11.HeaderText = "Add";
                btn11.Text = "Add";
                btn11.Name = "btnshowdetails11";
                btn11.UseColumnTextForButtonValue = true;

                DataGridViewButtonColumn btnconvert = new DataGridViewButtonColumn();

                gvmerchbuyerenquirylist.Columns.Add(btnconvert);
                btnconvert.HeaderText = "Convert";
                btnconvert.Text = "Convert";
                btnconvert.Name = "btnshowdetails111";
                btnconvert.UseColumnTextForButtonValue = true;


                //cossheetdetails(Convert.ToInt32(txtsearchbuyerenquiryno.Text.Trim()));
                cossheetdetails_TABLEFORMATE(Convert.ToInt32(txtsearchbuyerenquiryno.Text.Trim()));
            }
        }
        public void cossheetdetails(Int32 _enquriyid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvcostsheetview.DataSource = dt;
            DataTable dtSUMMARY = new DataTable();
            GVSUMMARYSECTIONWISE.DataSource = dtSUMMARY;
            dt = bal.GetTrimsCstListByEnquiryID("GetTrimsCstListByEnquiryID", _enquriyid);
            dtSUMMARY = bal.GetTrimsCstListByEnquiryID("SUMMARYGetTrimsCstListByEnquiryID", _enquriyid);
            gvcostsheetview.DataSource = dt;
            Common.gridcolor2(gvcostsheetview);

            gvcostingview.DataSource = dt;
            Common.gridcolor2(gvcostingview);


            GVSUMMARYSECTIONWISE.DataSource = dtSUMMARY;
            Common.gridcolor2(GVSUMMARYSECTIONWISE);
        }
        public void cossheetdetails_TABLEFORMATE(Int32 _enquriyid)
        {
            gvcostsheetview.DataSource = null;
            BAL_booking bal = new BAL_booking();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable merge = new DataTable();
            DataTable dt = new DataTable();
            DataTable dtcategroyid = new DataTable();
            //dc1 = new DataColumn("YEAR/MONTH", typeof(string));
            DataColumn dcid = new DataColumn("id", typeof(string));
            DataColumn dcitemname = new DataColumn("itemname", typeof(string));
            DataColumn dcconsuption = new DataColumn("consuption", typeof(string));
            DataColumn dcunitprice = new DataColumn("unitprice", typeof(string));
            DataColumn dcuom = new DataColumn("uom", typeof(string));
            DataColumn dccurrency = new DataColumn("currencyname", typeof(string));
            DataColumn dcCstPerCons = new DataColumn("$CstPerCons", typeof(string));



            dt.Columns.Add(dcid);
            dt.Columns.Add(dcitemname);
            dt.Columns.Add(dcconsuption);
            dt.Columns.Add(dcunitprice);
            dt.Columns.Add(dcuom);
            dt.Columns.Add(dccurrency);
            dt.Columns.Add(dcCstPerCons);

            gvcostsheetview.DataSource = dt;

            dtcategroyid = balm.BIND_BRANDNAME("costsheetbyenquiryid_TABLE_CATEGORYNAME");
            DataTable dt1 = new DataTable();
            dt1 = null;
            decimal _GRANDTOTAL1 = decimal.Zero;
            for (int c = 0; c < dtcategroyid.Rows.Count; c++)
            {
                DataRow dr = dt.NewRow();
                dr[4] = dtcategroyid.Rows[c][1].ToString();

                dt.Rows.Add(dr);
                gvcostsheetview.CurrentRow.Selected = true;
                //dt1 = balm.CheckEnquiryNumberClosed("costsheetbyenquiryid_TABLE", Convert.ToInt32(dtcategroyid.Rows[c]["trimscategoryid"].ToString()));
                dt1 = balm.GetTrimsCstListByEnquiryID_TABLE("GetTrimsCstListByEnquiryID_TABLE", _enquriyid, Convert.ToInt32(dtcategroyid.Rows[c]["trimscategoryid"].ToString()));

                for (int k = 0; k < dt1.Rows.Count; k++)
                {
                    DataRow dr1 = dt.NewRow();
                    dr1["id"] = dt1.Rows[k]["id"].ToString();
                    dr1["itemname"] = dt1.Rows[k]["itemname"].ToString();
                    dr1["consuption"] = dt1.Rows[k]["consuption"].ToString();
                    dr1["unitprice"] = dt1.Rows[k]["unitprice"].ToString();
                    dr1["uom"] = dt1.Rows[k]["uom"].ToString();
                    dr1["currencyname"] = dt1.Rows[k]["currencyname"].ToString();
                    dr1["$CstPerCons"] = dt1.Rows[k]["CstPerCons"].ToString();

                    dt.Rows.Add(dr1);
                }
            }
            gvcostsheetview.DataSource = dt;
            Common.gridcolor2(gvcostsheetview);
        }

        public void cossheetdetails_TABLEFORMATE_admin(Int32 _enquriyid)
        {

            gvcostingview.DataSource = null;
            BAL_booking bal = new BAL_booking();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable merge = new DataTable();
            DataTable dt = new DataTable();
            DataTable dtcategroyid = new DataTable();
            //dc1 = new DataColumn("YEAR/MONTH", typeof(string));
            DataColumn dcid = new DataColumn("id", typeof(string));
            DataColumn dcdtime = new DataColumn("datetime", typeof(string));
            DataColumn dcitemid = new DataColumn("itemid", typeof(string));
            DataColumn dcitemname = new DataColumn("itemname", typeof(string));
            DataColumn dcconsuption = new DataColumn("consuption", typeof(string));
            DataColumn dcunitprice = new DataColumn("unitprice", typeof(string));
            DataColumn dcuom = new DataColumn("uom", typeof(string));
            DataColumn dccurrency = new DataColumn("currencyname", typeof(string));
            DataColumn dcdollunitprice = new DataColumn("$unitprice", typeof(string));



            dt.Columns.Add(dcid);
            dt.Columns.Add(dcdtime);
            dt.Columns.Add(dcitemid);
            dt.Columns.Add(dcitemname);
            dt.Columns.Add(dcconsuption);
            dt.Columns.Add(dcunitprice);
            dt.Columns.Add(dcuom);
            dt.Columns.Add(dccurrency);
            dt.Columns.Add(dcdollunitprice);
            gvcostsheetview.DataSource = dt;

            dtcategroyid = balm.BIND_BRANDNAME("costsheetbyenquiryid_TABLE_CATEGORYNAME");
            DataTable dt1 = new DataTable();
            dt1 = null;
            decimal _GRANDTOTAL1 = decimal.Zero;
            for (int c = 0; c < dtcategroyid.Rows.Count; c++)
            {
                DataRow dr = dt.NewRow();
                dr[4] = dtcategroyid.Rows[c][1].ToString();

                dt.Rows.Add(dr);
                decimal _GRANDTOTAL = decimal.Zero;


                dt1 = balm.costsheetbyenquiryid_TABLE("costsheetbyenquiryid_TABLE", _enquriyid, Convert.ToInt32(dtcategroyid.Rows[c]["trimscategoryid"].ToString()));
                for (int k = 0; k < dt1.Rows.Count; k++)
                {
                    DataRow dr1 = dt.NewRow();
                    dr1["id"] = dt1.Rows[k]["id"].ToString();
                    dr1["datetime"] = dt1.Rows[k]["datetime"].ToString();
                    dr1["itemid"] = dt1.Rows[k]["itemid"].ToString();
                    dr1["itemname"] = dt1.Rows[k]["itemname"].ToString();
                    dr1["consuption"] = dt1.Rows[k]["consuption"].ToString();
                    dr1["unitprice"] = dt1.Rows[k]["unitprice"].ToString();
                    dr1["uom"] = dt1.Rows[k]["uom"].ToString();
                    dr1["currencyname"] = dt1.Rows[k]["currencyname"].ToString();
                    dr1["$unitprice"] = dt1.Rows[k]["$unitprice"].ToString();
                    _GRANDTOTAL = _GRANDTOTAL + Convert.ToDecimal(dt1.Rows[k]["$unitprice"].ToString());


                    dt.Rows.Add(dr1);
                }

                _GRANDTOTAL1 = _GRANDTOTAL1 + _GRANDTOTAL;
                DataRow dr11 = dt.NewRow();
                dr11[7] = "TOTAL";
                dr11[8] = _GRANDTOTAL.ToString();
                dt.Rows.Add(dr11);

            }
            DataRow dr111 = dt.NewRow();
            dr111[7] = "GRAND TOTAL";
            dr111[8] = _GRANDTOTAL1.ToString();
            dt.Rows.Add(dr111);

            gvcostingview.DataSource = dt;

            gvcostingview.Columns["id"].Width = 75;
            gvcostingview.Columns["itemid"].Width = 75;
            gvcostingview.Columns["consuption"].Width = 75;
            gvcostingview.Columns["itemid"].Visible = false;
            gvcostingview.Columns["datetime"].Visible = false;

            Common.gridcolor2(gvcostingview);
        }
        private void gvmerchbuyerenquirylist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvmerchbuyerenquirylist.IsCurrentCellDirty)
            {
                gvmerchbuyerenquirylist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            foreach (DataGridViewRow rw in gvmerchbuyerenquirylist.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    Int32 _styleorderitemid = 0;
                    string _Tgtprice = string.Empty;
                    string _Tgtdate = string.Empty;
                    string _currencyname = string.Empty;

                    _styleorderitemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                    _Tgtdate = Convert.ToString(rw.Cells[3].Value.ToString());
                    _Tgtprice = Convert.ToString(rw.Cells[1].Value.ToString());
                    _currencyname = rw.Cells[2].Value.ToString();
                    App_Code.buyerenquiryhistrydetail b = new garment_erp2.App_Code.buyerenquiryhistrydetail()
                    {
                        buyerenquiryid = Convert.ToInt32(txtsearchbuyerenquiryno.Text),
                        username = Common.Username1,
                        datetime = DateTime.Now,
                        targetdate = _Tgtdate,
                        targetprice = _Tgtprice,
                        status = "OPEN",
                        styleorderitemid = _styleorderitemid,
                        currencyname = _currencyname,

                    };
                    context.buyerenquiryhistrydetails.InsertOnSubmit(b);
                    context.SubmitChanges();
                }

            }

            MessageBox.Show("Data Update Successfully ");

            DataTable dt = new DataTable();
            dt = bind_viewbuyerenquirylist(Convert.ToInt32(txtsearchbuyerenquiryno.Text));
            gvmerchbuyerenquirylist.DataSource = dt;
            Common.gridcolor1(gvmerchbuyerenquirylist);

            gvmerchbuyerenquirylist.Columns["styleorderitemid"].Visible = false;
            gvmerchbuyerenquirylist.Columns["regid"].Visible = false;



        }

        private void button6_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            updatebuyerenquiryno_CLOSED(Convert.ToInt32(txtadminbuyerenquiry.Text));
            updateactualfabricinhousedatebyenquiryno(Convert.ToInt32(txtadminbuyerenquiry.Text));
            MessageBox.Show("Enquiry Closed Update Successfully");

            DataTable dt = new DataTable();
            dt = bind_viewbuyerenquirylist(Convert.ToInt32(txtadminbuyerenquiry.Text));
            gvadminlbuyerenquirybyaccept.DataSource = dt;
            Common.gridcolor1(gvadminlbuyerenquirybyaccept);

            DataTable dt1 = new DataTable();
            dt1 = bind_viewbuyerenquirylist_histry(Convert.ToInt32(txtadminbuyerenquiry.Text));
            gvadminlbuyerenquirybyaccept.Columns["styleorderitemid"].Visible = false;
            gvadminlbuyerenquirybyaccept.Columns["regid"].Visible = false;


            VIEWCOMMENTLIST_Admin(Convert.ToInt32(txtadminbuyerenquiry.Text));
            BIND_ENQLIST();
            bind_productname();
            bind_stylename();
            bind_merchname();


        }

        private void updateactualfabricinhousedatebyenquiryno(int p)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.updateactualfabricinhousedatebyenquiryno("updateactualfabricinhousedatebyenquiryno", Convert.ToDateTime(dptfabricinhousedateexpected.Text).ToString("dd/MMM/yyyy"), p);

        }

        private void button5_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            foreach (DataGridViewRow rw in gvadminlbuyerenquirybyaccept.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    Int32 _styleorderitemid = 0;
                    decimal _buyusage = decimal.Zero;
                    decimal _costusage = decimal.Zero;
                    decimal _CMVALUE = decimal.Zero;
                    decimal _GMTVALUE = decimal.Zero;
                    string _currencyname = string.Empty;

                    _styleorderitemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                    _buyusage = Convert.ToDecimal(rw.Cells[1].Value.ToString());
                    _costusage = Convert.ToDecimal(rw.Cells[2].Value.ToString());
                    _CMVALUE = Convert.ToDecimal(rw.Cells[3].Value.ToString());
                    _GMTVALUE = Convert.ToDecimal(rw.Cells[4].Value.ToString());
                    _currencyname = Convert.ToString(rw.Cells[5].Value.ToString()).ToUpper();

                    updatebuyerenquiryPRICEBYADMIN(_buyusage, _costusage, _CMVALUE, _GMTVALUE, _styleorderitemid, _currencyname, "", "", "", Convert.ToDecimal(txtindiaprice.Text.Trim()));
                }

            }
            MessageBox.Show("Data Update Successfully ");
            DataTable dt = new DataTable();
            dt = bind_viewbuyerenquirylist(Convert.ToInt32(txtadminbuyerenquiry.Text));
            gvadminlbuyerenquirybyaccept.DataSource = dt;
            Common.gridcolor1(gvadminlbuyerenquirybyaccept);



        }
        public void revisedgarmentcosting(Int32 _enquiryid)
        {
            DataTable dtrevised = new DataTable();
            dtrevised = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            //dateTimePicker1_ValueChanged

            DataTable dt2 = new DataTable();
            dt2 = balmaster.getgmtcostbyid("getgmtdatebyenquiryid", _enquiryid);
            dtrevised = balmaster.getgmtcostbyid("getgmtcostbyid", _enquiryid);
            if (dtrevised.Rows.Count > 0)
            {
                lbladminid.Text = dtrevised.Rows[0]["styleorderitemid"].ToString();

                txtbuyusage_admin.Text = dtrevised.Rows[0]["buyusage"].ToString();
                txtcostusage_admin.Text = dtrevised.Rows[0]["cstusage"].ToString();
                txtcmvalue_admin.Text = dtrevised.Rows[0]["cmvale"].ToString();
                txtgmtval_admin.Text = dtrevised.Rows[0]["ttlgmcost"].ToString();
                txtadminfbprice.Text = dtrevised.Rows[0]["fbprice"].ToString();
                txtadminfbpriceuom.Text = dtrevised.Rows[0]["fbunit"].ToString();
                txttmval.Text = dtrevised.Rows[0]["trimsvalue"].ToString();
                txtshippingval.Text = dtrevised.Rows[0]["shipping"].ToString();
                txtoverheadval.Text = dtrevised.Rows[0]["overhead"].ToString();
                txtfinanceval.Text = dtrevised.Rows[0]["finance"].ToString();
                txtfrieghtval.Text = dtrevised.Rows[0]["frieghtval"].ToString();
                txtwstageval.Text = dtrevised.Rows[0]["wastage"].ToString();
                txttestingval.Text = dtrevised.Rows[0]["testing"].ToString();
                txtduty.Text = dtrevised.Rows[0]["dutypercentage"].ToString();
                txtemtval.Text = dtrevised.Rows[0]["emtvalue"].ToString();
                txtncr.Text = dtrevised.Rows[0]["ncrvalue"].ToString();
                txtdiscount.Text = dtrevised.Rows[0]["discountpercentage"].ToString();
                _txtwashing.Text = dtrevised.Rows[0]["washingval"].ToString();
                _txtembro.Text = dtrevised.Rows[0]["embroidary"].ToString();
                _txtAdditionalFeature.Text = dtrevised.Rows[0]["additionalfeature"].ToString();

                if (dtrevised.Rows[0]["oprand"].ToString().ToUpper() == "DIVISION") { rbtdivid.Checked = true; rbtmultiply.Checked = false; }
                if (dtrevised.Rows[0]["oprand"].ToString().ToUpper() == "") { rbtdivid.Checked = false; rbtmultiply.Checked = false; }
                if (dtrevised.Rows[0]["oprand"].ToString().ToUpper() == "MULTIPLY") { rbtdivid.Checked = false; rbtmultiply.Checked = true; }

                txtconvertvalue.Text = dtrevised.Rows[0]["convertvalue"].ToString();
                txtmargine.Text = dtrevised.Rows[0]["margine"].ToString();
                txtgmtcstval.Text = dtrevised.Rows[0]["finalgmtcost"].ToString();
                dtpfbdate_admin.Value = Convert.ToDateTime(dtrevised.Rows[0]["fbsellingdt"].ToString());
                txtconditin_admin.Text = dtrevised.Rows[0]["condition"].ToString();
                ddlcurren_admin.Text = dtrevised.Rows[0]["convertcurrencyname"].ToString();
                dtpfbdate_admin.Format = DateTimePickerFormat.Long;

                ddlfcy_cmvalue_costing_currenty.Text = dtrevised.Rows[0]["fcycurrency"].ToString();

                string _gmtdate = string.Empty;
                _gmtdate = (dt2.Rows[0][1].ToString());

                //dtpgmtdate_admin.Value = Convert.ToDateTime(String.Format("{0:dddd, MMMM d, yyyy}", Convert.ToDateTime(_gmtdate)));
                //dtpgmtdate_admin.Format = DateTimePickerFormat.Long;

                lblfbsaildate.Text = Convert.ToString(dtrevised.Rows[0]["fbsellingdt"].ToString());
                lblgmtdate.Text = (_gmtdate);


                txtfcy_cmvalue_costing.Text = dtrevised.Rows[0]["fcycmvalue"].ToString();
                txtindiaprice.Text = dtrevised.Rows[0]["indiaprice"].ToString();
                cmbportofdischarge.Text = dtrevised.Rows[0]["fbportofdischarge"].ToString();
                cmbpriceoption.Text = dtrevised.Rows[0]["priceoption"].ToString();
                ddlfactory_costing.Text = dtrevised.Rows[0]["costingfactoryname"].ToString();
                pnladmin.Visible = true;
            }
        }
        private void txtadminbuyerenquiry_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                pnladmin.Enabled = true;
                DataTable dtfb = new DataTable();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();

                getdetailsaddmin();

                txtsuppliername.Text = "";
                txtartno.Text = "";
                txtcomposition.Text = "";
                txtwidth_fb.Text = "";
                txtweight_fb.Text = "";
                txtcategoryname.Text = "";
                txtsubcategoryname.Text = "";
                txtmoqpercolor_fb.Text = "";
                txtmoqperqty_fb.Text = "";
                txtconstruction.Text = "";
                txtleadingtime_fb.Text = "";

                dtfb = balacc.getfbdetailsbyenquiryid("getfbdetailsbyenquiryid", Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()));
                if (dtfb.Rows.Count > 0)
                {
                    txtsuppliername.Text = dtfb.Rows[0]["suppliername"].ToString().ToUpper();
                    txtartno.Text = dtfb.Rows[0]["artno"].ToString().ToUpper();
                    txtcomposition.Text = dtfb.Rows[0]["composition"].ToString().ToUpper();
                    txtwidth_fb.Text = dtfb.Rows[0]["width"].ToString().ToUpper();
                    txtweight_fb.Text = dtfb.Rows[0]["weight"].ToString().ToUpper();
                    txtcategoryname.Text = dtfb.Rows[0]["categoryname"].ToString().ToUpper();
                    txtsubcategoryname.Text = dtfb.Rows[0]["subcategoryname"].ToString().ToUpper();
                    txtmoqpercolor_fb.Text = dtfb.Rows[0]["moqcol"].ToString().ToUpper();
                    txtmoqperqty_fb.Text = dtfb.Rows[0]["moqord"].ToString().ToUpper();
                    txtconstruction.Text = dtfb.Rows[0]["contruction"].ToString().ToUpper();
                    txtleadingtime_fb.Text = dtfb.Rows[0]["leadingtime"].ToString().ToUpper();

                }

                if (txtadminbuyerenquiry.Text.Trim() != "")
                {
                    cossheetdetails(Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()));
                }
                if (txtadminbuyerenquiry.Text.Trim() != "")
                {
                    GetMultipleFabricbyEnquiryID();
                }

                if (GetCheckInvoiceRegisterORNotbyBuyerEnquiryID().Equals(true))
                {
                    pnladmin.Enabled = true;
                }
            }

        }


        private bool GetCheckInvoiceRegisterORNotbyBuyerEnquiryID()
        {
            bool _allow = false;
            pnladmin.Enabled = true;

            BAL_booking bal = new BAL_booking();
            BAL_MASTERCHART BALMASTER = new BAL_MASTERCHART();
            DataTable checkdtenquiry = new DataTable();


            DataTable dt = new DataTable();
            dt = BALMASTER.GetCheckInvoiceRegisterORNotbyBuyerEnquiryID("GetCheckInvoiceRegisterORNotbyBuyerEnquiryID", Convert.ToInt32(txtadminbuyerenquiry.Text));
            DataTable dt1 = new DataTable();
            dt1 = null;
            if (dt.Rows.Count > 0)
            {
                txtdescription.Text = "PONO # " + dt.Rows[0]["pono"].ToString() + " INVOICE GENERATED  ON " + dt.Rows[0]["DATETIME"].ToString() + " AND INVOICE NO # "
                    + dt.Rows[0]["INVOICENO"].ToString() + " NOT ALLOWED";
                txtdescription.ReadOnly = true;
                pnladmin.Enabled = false;

                txtdescription.BackColor = Color.Black;
                txtdescription.ForeColor = Color.White;

                _allow = false;
            }
            else { _allow = true; }
            return _allow;
        }

        private void getdetailsaddmin()
        {
            pnladmin.Visible = false;
            CLEAR_COSTINGPANEL();

            BAL_booking bal = new BAL_booking();
            BAL_MASTERCHART BALMASTER = new BAL_MASTERCHART();
            DataTable checkdtenquiry = new DataTable();


            gvadminlbuyerenquirybyaccept.Columns.Clear();
            GVENQURYDETAILSTOEXCESS.Columns.Clear();
            DataTable dt = new DataTable();
            dt = bind_viewbuyerenquirylist(Convert.ToInt32(txtadminbuyerenquiry.Text));
            DataTable dt1 = new DataTable();
            dt1 = null;
            if (dt.Rows.Count > 0)
            {
                txtdescription.Text = dt.Rows[0]["description"].ToString().ToUpper();
                chkallgmtcolor.Checked = false;
                txtadminfbprice.Text = dt.Rows[0]["FBPRICE"].ToString();

                cmbpriceoption.Text = dt.Rows[0]["priceoption"].ToString();


                string gmtdate1 = dt.Rows[0]["garmentdeleverydate"].ToString();
                string fbsailingdate = dt.Rows[0]["fabricsailingdate"].ToString();

                LBLGENERATEDATE.Text = dt.Rows[0]["Date"].ToString();
                LBLBRANDNAME.Text = dt.Rows[0]["BRANDNAME"].ToString();
                LBLSEASON.Text = dt.Rows[0]["SEASON"].ToString();
                LBLUSERNAME.Text = dt.Rows[0]["USERNAME"].ToString();
                //dtpgmtdate_admin.Value = Convert.ToDateTime(dt.Rows[0]["garmentdeleverydate"]);
                //dtpfbsailingdt.Value = Convert.ToDateTime(dt.Rows[0]["fabricsailingdate"]);
                //dt.Rows[0][Convert.ToDateTime(JoinDate)].ToString();
                lblfbsaildate.Text = (dt.Rows[0]["fabricsailingdate"]).ToString();
                lblgmtdate.Text = (dt.Rows[0]["garmentdeleverydate"]).ToString();

                lblfbstatus.Text = "";
                LBLTYPE.Text = (dt.Rows[0]["ENQUIRYTYPE"]).ToString();

                if (dt.Rows[0]["fabricstockstatus"].ToString() != "")
                {
                    lblfbstatus.Text = "FABRIC STATUS ::" + (dt.Rows[0]["fabricstockstatus"]).ToString();
                }

                txtgmtval_admin.Text = dt.Rows[0]["garmentvalue"].ToString();

                dt1 = bal.getbasicetfdetailsbyetfno("GETBASICETFDETAILS", dt.Rows[0]["etfno"].ToString());

            }

            DataGridViewCheckBoxColumn chkadmin = new DataGridViewCheckBoxColumn();
            gvadminlbuyerenquirybyaccept.Columns.Add(chkadmin);
            chkadmin.HeaderText = "Select";
            chkadmin.Name = "chkadmin";
            chkadmin.Frozen = true;



            gvadminlbuyerenquirybyaccept.DataSource = dt;
            GVENQURYDETAILSTOEXCESS.DataSource = dt;
            Common.gridcolor1(gvadminlbuyerenquirybyaccept);
            gvadminlbuyerenquirybyaccept.Columns["regid"].Visible = false;
            //gvadminlbuyerenquirybyaccept.Columns["styleorderitemid"].Visible = false;

            gvadminlbuyerenquirybyaccept.Columns["Date"].Visible = false;
            gvadminlbuyerenquirybyaccept.Columns["BRANDNAME"].Visible = false;
            gvadminlbuyerenquirybyaccept.Columns["SEASON"].Visible = false;
            gvadminlbuyerenquirybyaccept.Columns["description"].Visible = false;
            gvadminlbuyerenquirybyaccept.Columns["PRODUCTNAME"].Visible = false;
            gvadminlbuyerenquirybyaccept.Columns["USERNAME"].Visible = false;
            gvadminlbuyerenquirybyaccept.Columns["fabricstockstatus"].Visible = false;


            VIEWCOMMENTLIST_Admin(Convert.ToInt32(txtadminbuyerenquiry.Text));


            DataGridViewButtonColumn btnconvert = new DataGridViewButtonColumn();

            gvadminlbuyerenquirybyaccept.Columns.Add(btnconvert);
            btnconvert.HeaderText = "Update";
            btnconvert.Text = "Updt";
            btnconvert.Name = "btnshowdetails111";
            btnconvert.UseColumnTextForButtonValue = true;


            DataGridViewButtonColumn btnconvert1 = new DataGridViewButtonColumn();

            GVENQURYDETAILSTOEXCESS.Columns.Add(btnconvert1);
            btnconvert1.HeaderText = "View";
            btnconvert1.Text = "View";
            btnconvert1.Name = "btnshowdetails1111";
            btnconvert1.UseColumnTextForButtonValue = true;


            DataGridViewButtonColumn btn111 = new DataGridViewButtonColumn();

            gvadminlbuyerenquirybyaccept.Columns.Add(btn111);
            btn111.HeaderText = "Add";
            btn111.Text = "Add";
            btn111.Name = "btnshowdetails11";
            btn111.UseColumnTextForButtonValue = true;

            checkdtenquiry = BALMASTER.CheckEnquiryNumberClosed("CheckEnquiryNumberClosed", Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()));
            if (checkdtenquiry.Rows.Count > 0)
            {

                if (DialogResult.Yes == MessageBox.Show("Selected Enquiry Already Closed  ON  " + checkdtenquiry.Rows[0]["datetime"].ToString() + ".. DO YOU WANT TO Revised Garment Costing..?", "Revised Garment Costing?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    revisedgarmentcosting(Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()));
                    //revisedgarmentcosting(Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()));


                    //gvadminlbuyerenquirybyaccept.CellClick += new DataGridViewCellEventHandler(gvadminlbuyerenquirybyaccept_CellClick);
                }
            }
            cossheetdetails_TABLEFORMATE_admin(Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()));


        }

        private void TXTPLANNERBUYERENQUIRY_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                dt = bind_viewbuyerenquirylist(Convert.ToInt32(TXTPLANNERBUYERENQUIRY.Text));
                GVPLANNERLIST.DataSource = dt;
                Common.gridcolor1(GVPLANNERLIST);

                DataTable dt1 = new DataTable();
                dt1 = bind_viewbuyerenquirylist_histry(Convert.ToInt32(TXTPLANNERBUYERENQUIRY.Text));
                GVPLANNERVIEWLIST.DataSource = dt1;
                Common.gridcolor1(GVPLANNERVIEWLIST);
                GVPLANNERVIEWLIST.Columns["styleorderitemid"].Visible = false;
                GVPLANNERVIEWLIST.Columns["regid"].Visible = false;

                GVPLANNERVIEWLIST.Columns["styleorderitemid"].Visible = false;

            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            foreach (DataGridViewRow rw in GVPLANNERLIST.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    Int32 _styleorderitemid = 0;
                    string _plannerhandoverdate = string.Empty;
                    string _planningfacotryname = string.Empty;
                    string _fabricinhousedate = string.Empty;

                    _styleorderitemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                    _plannerhandoverdate = Convert.ToString(rw.Cells[2].Value.ToString());
                    _planningfacotryname = Convert.ToString(rw.Cells[3].Value.ToString());
                    _fabricinhousedate = Convert.ToString(rw.Cells[1].Value.ToString());

                    updatebybuyerenquirybyplanner(_plannerhandoverdate, _planningfacotryname, _fabricinhousedate, _styleorderitemid);
                }

            }
            MessageBox.Show("Data Update Successfully ");
            DataTable dt = new DataTable();
            dt = bind_viewbuyerenquirylist(Convert.ToInt32(TXTPLANNERBUYERENQUIRY.Text));
            GVPLANNERLIST.DataSource = dt;
            Common.gridcolor1(GVPLANNERLIST);
            GVPLANNERLIST.Columns["styleorderitemid"].Visible = false;
            GVPLANNERLIST.Columns["regid"].Visible = false;

            DataTable dt1 = new DataTable();
            dt1 = bind_viewbuyerenquirylist_histry(Convert.ToInt32(TXTPLANNERBUYERENQUIRY.Text));
            GVPLANNERVIEWLIST.DataSource = dt1;
            Common.gridcolor1(GVPLANNERVIEWLIST);
            GVPLANNERVIEWLIST.Columns["styleorderitemid"].Visible = false;
            GVPLANNERVIEWLIST.Columns["regid"].Visible = false;

            GVPLANNERVIEWLIST.Columns["styleorderitemid"].Visible = false;

        }

        private void gvmerchbuyerenquirylist_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            try
            {
                if ((gvmerchbuyerenquirylist.Focused) && (gvmerchbuyerenquirylist.CurrentCell.ColumnIndex == 3))
                {
                    dtpTgtDate.Location = gvmerchbuyerenquirylist.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false).Location;
                    dtpTgtDate.Visible = true;
                    if (gvmerchbuyerenquirylist.CurrentCell.Value != null)
                    {
                        dtpTgtDate.Value = (DateTime)gvmerchbuyerenquirylist.CurrentCell.Value;
                    }
                    else
                    {
                        dtpTgtDate.Value = DateTime.Today;
                    }
                }
                else
                {
                    dtpTgtDate.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void gvmerchbuyerenquirylist_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if ((gvmerchbuyerenquirylist.Focused) && (gvmerchbuyerenquirylist.CurrentCell.ColumnIndex == 3))
                {
                    gvmerchbuyerenquirylist.CurrentCell.Value = dtpTgtDate.Value.Date;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void dtpTgtDate_ValueChanged(object sender, EventArgs e)
        {
            gvmerchbuyerenquirylist.CurrentCell.Value = dtpTgtDate.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void txtenquiryconsup_TextChanged(object sender, EventArgs e)
        {
            lbltotalpcs.Text = Convert.ToString(Convert.ToDecimal(_txtorderqty.Text) * Convert.ToDecimal(txtenquiryconsup.Text));

        }

        private void gvfabbuyerenquirylist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void histryofcomments_BuyerEnquiry_mer(Int32 _buyerenquiryid, string _trgdate1, string _currencyname1, string _targetprice1)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = string.Empty;
            string _itemdescription = string.Empty;

            var getitemdescription = (from x in context.styleorderitemdetails
                                      where x.styleorderitemid == Convert.ToInt32(lblmerchid.Text)
                                      select new
                                      {
                                          x.etfno,
                                          x.color
                                      }).ToList();
            if (getitemdescription.Count() > 0)
            {
                _itemdescription = "ETF NO : " + getitemdescription[0].etfno.ToUpper() + " COLOR: " + getitemdescription[0].color.ToUpper();
            }

            string _header = string.Empty;
            string _Username = string.Empty;
            string _trgate = string.Empty;
            string _currencyname = string.Empty;
            string _targetprice = string.Empty;
            string _ITEMDESCRIPTION = string.Empty;

            _header = " DATE TIME :                         " + DateTime.Now;
            _Username = " Username:                         " + Common.Username1;
            _ITEMDESCRIPTION = "ITEM DES:                   " + _ITEMDESCRIPTION;
            _trgate = " TgtDate:                            " + _trgdate1;
            _targetprice = " TgtPrice:                      " + _targetprice1;

            _commentlist = _header + "\n" + _ITEMDESCRIPTION + "\n" + _trgate + "\n" + _targetprice + " (" + _currencyname1 + ")" + "\n" + _Username + "\n\n";

            buyerenquiryviewdetail c = new buyerenquiryviewdetail()
            {
                buyerenquiryid = _buyerenquiryid,
                viewlist = _commentlist.ToUpper(),
                colorref = "RED",
            };
            context.buyerenquiryviewdetails.InsertOnSubmit(c);
            context.SubmitChanges();

        }
        private void histryofcomments_BuyerEnquiry_admin1(Int32 _buyerenquiryid, string _buyusage, string _costusage, string _cmvalue, string _gmvalue, string _currency)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = string.Empty;

            string _header = string.Empty;
            string _Username = string.Empty;
            string _costusage1 = string.Empty;
            string _currencyname = string.Empty;
            string _buyusage1 = string.Empty;
            string _cmvalue1 = string.Empty;
            string _gmvalue1 = string.Empty;
            string _adminfbprice = string.Empty;
            string _itemdescription1 = string.Empty;

            var getitemdescription = (from x in context.styleorderitemdetails
                                      where x.styleorderitemid == Convert.ToInt32(lbladminid.Text)
                                      select new
                                      {
                                          x.etfno,
                                          x.color
                                      }).ToList();
            if (getitemdescription.Count() > 0)
            {
                _itemdescription1 = "ETF NO : " + getitemdescription[0].etfno.ToUpper() + " COLOR: " + "GMT ALL COLOR ";
            }


            //txtadminfbprice

            _header = "DATE TIME :                              " + DateTime.Now;
            _Username = "Username:                              " + Common.Username1;
            _buyusage1 = "BUY_USAGE:                            " + _buyusage;
            //_costusage1 = "COST_USAGE:                          " + _costusage;
            _cmvalue1 = "CM VAL:                                " + _cmvalue;
            _gmvalue1 = "GMT VAL:                               " + _gmvalue;
            _adminfbprice = "FB PRICE:                          " + txtadminfbprice.Text.Trim().ToUpper() + "  " + txtadminfbpriceuom.Text.Trim().ToUpper();

            txtconditin_admin.Text = "Condition :- " + txtconditin_admin.Text.Trim().ToUpper();
            string _gmtdate = string.Empty;
            _gmtdate = "GMT DATE : " + lblgmtdate.Text.Trim();
            string _FBSAILINGDATE = string.Empty;
            _FBSAILINGDATE = "FB SAILING DATE : " + lblfbsaildate.Text.Trim();

            _commentlist = _header + "\n" + _itemdescription1 + "\n" + _buyusage1 + "\n" + _adminfbprice + "\n" + _gmvalue1 + " (" + _currency + ")" + "\n" + _gmtdate + "\n" + "\n" + _FBSAILINGDATE + "\n" + txtconditin_admin.Text.Trim().ToUpper() + "\n" + _Username + "\n\n";

            buyerenquiryviewdetail c = new buyerenquiryviewdetail()
            {
                buyerenquiryid = _buyerenquiryid,
                viewlist = _commentlist.ToUpper(),
                colorref = "GREEN",
            };
            context.buyerenquiryviewdetails.InsertOnSubmit(c);
            context.SubmitChanges();

        }
        private void histryofcomments_BuyerEnquiry_admin11(Int32 _buyerenquiryid, string _buyusage, string _costusage, string _cmvalue, string _gmvalue, string _currency, Int32 _STYLEORDERITEMID, decimal _fbprice)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = string.Empty;

            string _header = string.Empty;
            string _Username = string.Empty;
            string _costusage1 = string.Empty;
            string _currencyname = string.Empty;
            string _buyusage1 = string.Empty;
            string _cmvalue1 = string.Empty;
            string _gmvalue1 = string.Empty;
            string _adminfbprice = string.Empty;
            string _itemdescription1 = string.Empty;

            var getitemdescription = (from x in context.styleorderitemdetails
                                      where x.styleorderitemid == Convert.ToInt32(_STYLEORDERITEMID)
                                      select new
                                      {
                                          x.etfno,
                                          x.color
                                      }).ToList();
            if (getitemdescription.Count() > 0)
            {
                _itemdescription1 = "ETF NO : " + getitemdescription[0].etfno.ToUpper() + " COLOR: " + getitemdescription[0].color.ToUpper();
            }


            //txtadminfbprice

            _header = "DATE TIME :                              " + DateTime.Now;
            _Username = "Username:                              " + Common.Username1;
            _buyusage1 = "BUY_USAGE:                            " + _buyusage;
            //_costusage1 = "COST_USAGE:                          " + _costusage;
            _cmvalue1 = "CM VAL:                                " + _cmvalue;
            _gmvalue1 = "GMT VAL:                               " + _gmvalue;
            _adminfbprice = "FB PRICE:                          " + _fbprice + "  ";

            txtconditin_admin.Text = "" + txtconditin_admin.Text.Trim().ToUpper();
            string _gmtdate = string.Empty;
            _gmtdate = "GMT DATE : " + lblgmtdate.Text.Trim();
            string _FBSAILINGDATE = string.Empty;
            _FBSAILINGDATE = "FB SAILING DATE : " + lblfbsaildate.Text.Trim();

            _commentlist = _header + "\n" + _itemdescription1 + "\n" + _buyusage1 + "\n" + _adminfbprice + "\n" + _gmvalue1 + " (" + _currency + ")" + "\n" + _gmtdate + "\n" + "\n" + _FBSAILINGDATE + "\n" + txtconditin_admin.Text.Trim().ToUpper() + "\n" + _Username + "\n\n";

            buyerenquiryviewdetail c = new buyerenquiryviewdetail()
            {
                buyerenquiryid = _buyerenquiryid,
                viewlist = _commentlist.ToUpper(),
                colorref = "GREEN",
            };
            context.buyerenquiryviewdetails.InsertOnSubmit(c);
            context.SubmitChanges();

            //if (RBTMUL.Checked == false)
            //{
            //    erpdbDataContext context = new erpdbDataContext();
            //    string _commentlist = string.Empty;

            //    string _header = string.Empty;
            //    string _Username = string.Empty;
            //    string _costusage1 = string.Empty;
            //    string _currencyname = string.Empty;
            //    string _buyusage1 = string.Empty;
            //    string _cmvalue1 = string.Empty;
            //    string _gmvalue1 = string.Empty;
            //    string _adminfbprice = string.Empty;
            //    string _itemdescription1 = string.Empty;

            //    var getitemdescription = (from x in context.styleorderitemdetails
            //                              where x.styleorderitemid == Convert.ToInt32(_STYLEORDERITEMID)
            //                              select new
            //                              {
            //                                  x.etfno,
            //                                  x.color
            //                              }).ToList();
            //    if (getitemdescription.Count() > 0)
            //    {
            //        _itemdescription1 = "ETF NO : " + getitemdescription[0].etfno.ToUpper() + " COLOR: " + getitemdescription[0].color.ToUpper();
            //    }



            //    //txtadminfbprice

            //    _header = "DATE TIME :                              " + DateTime.Now;
            //    _Username = "Username:                              " + Common.Username1;
            //    _buyusage1 = "BUY_USAGE:                            " + _buyusage;
            //    //_costusage1 = "COST_USAGE:                          " + _costusage;
            //    _cmvalue1 = "CM VAL:                                " + _cmvalue;
            //    _gmvalue1 = "GMT VAL:                               " + _gmvalue;
            //    _adminfbprice = "FB PRICE:                          " + txtadminfbprice.Text.Trim().ToUpper() + "  " + txtadminfbpriceuom.Text.Trim().ToUpper();
            //    txtconditin_admin.Text = "" + txtconditin_admin.Text.Trim().ToUpper();
            //    string _gmtdate = string.Empty;
            //    _gmtdate = "GMT DATE : " + lblgmtdate.Text.Trim();

            //    string _FBSAILINGDATE = string.Empty;
            //    _FBSAILINGDATE = "FB SAILING DATE : " + lblfbsaildate.Text.Trim();


            //    _commentlist = _header + "\n" + _itemdescription1 + "\n" + _buyusage1 + "\n" + _adminfbprice + "\n" + _gmvalue1 + " (" + _currency + ")" + "\n" + _gmtdate + "\n" + _FBSAILINGDATE + "\n" + "\n" + txtconditin_admin.Text.Trim().ToUpper() + "\n" + _Username + "\n\n";

            //    buyerenquiryviewdetail c = new buyerenquiryviewdetail()
            //    {
            //        buyerenquiryid = _buyerenquiryid,
            //        viewlist = _commentlist.ToUpper(),
            //        colorref = "GREEN",
            //    };
            //    context.buyerenquiryviewdetails.InsertOnSubmit(c);
            //    context.SubmitChanges();
            //}
            //if (RBTMUL.Checked == true)
            //{


            //    erpdbDataContext context = new erpdbDataContext();
            //    string _commentlist = string.Empty;

            //    string _header = string.Empty;
            //    string _Username = string.Empty;
            //    string _costusage1 = string.Empty;
            //    string _currencyname = string.Empty;
            //    string _buyusage1 = string.Empty;
            //    string _cmvalue1 = string.Empty;
            //    string _gmvalue1 = string.Empty;
            //    string _adminfbprice = string.Empty;
            //    string _itemdescription1 = string.Empty;

            //    var getitemdescription = (from x in context.BuyerEnquiryMultipleFabrics
            //                              where x.styleorderitemid == Convert.ToInt32(_STYLEORDERITEMID)
            //                              select x).ToList();
            //    if (getitemdescription.Count() > 0)
            //    {
            //        for (int k = 0; k < getitemdescription.Count(); k++)
            //        {
            //            _itemdescription1 = "ETF NO : " + getitemdescription[k].etfno.Value.ToString() + " COLOR: " + getitemdescription[k].color.ToUpper();



            //            //txtadminfbprice

            //            _header = "DATE TIME :                              " + DateTime.Now;
            //            _Username = "Username:                              " + Common.Username1;
            //            _buyusage1 = "BUY_USAGE:                            " + _buyusage;
            //            //_costusage1 = "COST_USAGE:                          " + _costusage;
            //            _cmvalue1 = "CM VAL:                                " + _cmvalue;
            //            _gmvalue1 = "GMT VAL:                               " + _gmvalue;
            //            _adminfbprice = "FB PRICE:                          " + getitemdescription[k].fbprice.Value.ToString() + "   MTR" ;
            //            txtconditin_admin.Text = " " + txtconditin_admin.Text.Trim().ToUpper();
            //            string _gmtdate = string.Empty;
            //            _gmtdate = "GMT DATE : " + lblgmtdate.Text.Trim();

            //            string _FBSAILINGDATE = string.Empty;
            //            _FBSAILINGDATE = "FB SAILING DATE : " + lblfbsaildate.Text.Trim();


            //            _commentlist = _header + "\n" + _itemdescription1 + "\n" + _buyusage1 + "\n" + _adminfbprice + "\n" + _gmvalue1 + " (" + _currency + ")" + "\n" + _gmtdate + "\n" + _FBSAILINGDATE + "\n" + "\n" + txtconditin_admin.Text.Trim().ToUpper() + "\n" + _Username + "\n\n";

            //            buyerenquiryviewdetail c = new buyerenquiryviewdetail()
            //            {
            //                buyerenquiryid = _buyerenquiryid,
            //                viewlist = _commentlist.ToUpper(),
            //                colorref = "GREEN",
            //            };
            //            context.buyerenquiryviewdetails.InsertOnSubmit(c);
            //            context.SubmitChanges();
            //        }

            //    }
            //}
        }

        private void histryofcomments_BuyerEnquiry_admin11_Multiplefabr(Int32 _buyerenquiryid, string _buyusage, string _costusage, string _cmvalue, string _gmvalue, string _currency, Int32 _STYLEORDERITEMID, decimal _fbprice, string _etfno, string _color)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = string.Empty;

            string _header = string.Empty;
            string _Username = string.Empty;
            string _costusage1 = string.Empty;
            string _currencyname = string.Empty;
            string _buyusage1 = string.Empty;
            string _cmvalue1 = string.Empty;
            string _gmvalue1 = string.Empty;
            string _adminfbprice = string.Empty;
            string _itemdescription1 = string.Empty;

            var getitemdescription = (from x in context.styleorderitemdetails
                                      where x.styleorderitemid == Convert.ToInt32(_STYLEORDERITEMID)
                                      select new
                                      {
                                          x.etfno,
                                          x.color
                                      }).ToList();
            if (getitemdescription.Count() > 0)
            {
                _itemdescription1 = "ETF NO : " + _etfno + " COLOR: " + _color;
            }


            //txtadminfbprice

            _header = "DATE TIME :                              " + DateTime.Now;
            _Username = "Username:                              " + Common.Username1;
            _buyusage1 = "BUY_USAGE:                            " + _buyusage;
            //_costusage1 = "COST_USAGE:                          " + _costusage;
            _cmvalue1 = "CM VAL:                                " + _cmvalue;
            _gmvalue1 = "GMT VAL:                               " + _gmvalue;
            _adminfbprice = "FB PRICE:                          " + _fbprice + "  ";

            txtconditin_admin.Text = "" + txtconditin_admin.Text.Trim().ToUpper();
            string _gmtdate = string.Empty;
            _gmtdate = "GMT DATE : " + lblgmtdate.Text.Trim();
            string _FBSAILINGDATE = string.Empty;
            _FBSAILINGDATE = "FB SAILING DATE : " + lblfbsaildate.Text.Trim();

            _commentlist = _header + "\n" + _itemdescription1 + "\n" + _buyusage1 + "\n" + _adminfbprice + "\n" + _gmvalue1 + " (" + _currency + ")" + "\n" + _gmtdate + "\n" + "\n" + _FBSAILINGDATE + "\n" + txtconditin_admin.Text.Trim().ToUpper() + "\n" + _Username + "\n\n";

            buyerenquiryviewdetail c = new buyerenquiryviewdetail()
            {
                buyerenquiryid = _buyerenquiryid,
                viewlist = _commentlist.ToUpper(),
                colorref = "GREEN",
            };
            context.buyerenquiryviewdetails.InsertOnSubmit(c);
            context.SubmitChanges();
        }

        private void histryofcomments_BuyerEnquiry_admin(Int32 _buyerenquiryid, string _buyusage, string _costusage, string _cmvalue, string _gmvalue, string _currency)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = string.Empty;

            string _header = string.Empty;
            string _Username = string.Empty;
            string _costusage1 = string.Empty;
            string _currencyname = string.Empty;
            string _buyusage1 = string.Empty;
            string _cmvalue1 = string.Empty;
            string _gmvalue1 = string.Empty;
            string _adminfbprice = string.Empty;
            string _itemdescription1 = string.Empty;

            var getitemdescription = (from x in context.styleorderitemdetails
                                      where x.styleorderitemid == Convert.ToInt32(lbladminid.Text)
                                      select new
                                      {
                                          x.etfno,
                                          x.color
                                      }).ToList();
            if (getitemdescription.Count() > 0)
            {
                _itemdescription1 = "ETF NO : " + getitemdescription[0].etfno.ToUpper() + " COLOR: " + getitemdescription[0].color.ToUpper();
            }


            //txtadminfbprice

            _header = "DATE TIME :                              " + DateTime.Now;
            _Username = "Username:                              " + Common.Username1;
            _buyusage1 = "BUY_USAGE:                            " + _buyusage;
            //_costusage1 = "COST_USAGE:                          " + _costusage;
            _cmvalue1 = "CM VAL:                                " + _cmvalue;
            _gmvalue1 = "GMT VAL:                               " + _gmvalue;
            _adminfbprice = "FB PRICE:                          " + txtadminfbprice.Text.Trim().ToUpper() + "  " + txtadminfbpriceuom.Text.Trim().ToUpper();

            txtconditin_admin.Text = "Condition :- " + txtconditin_admin.Text.Trim().ToUpper();
            string _gmtdate = string.Empty;
            _gmtdate = "GMT DATE : " + lblgmtdate.Text.Trim();

            _commentlist = _header + "\n" + _itemdescription1 + "\n" + _buyusage1 + "\n" + _adminfbprice + "\n" + _gmvalue1 + " (" + _currency + ")" + "\n" + _gmtdate + "\n" + txtconditin_admin.Text.Trim().ToUpper() + "\n" + _Username + "\n\n";

            buyerenquiryviewdetail c = new buyerenquiryviewdetail()
            {
                buyerenquiryid = _buyerenquiryid,
                viewlist = _commentlist.ToUpper(),
                colorref = "GREEN",
            };
            context.buyerenquiryviewdetails.InsertOnSubmit(c);
            context.SubmitChanges();

        }


        private void histryofcomments_BuyerEnquiry_fb(int _buyerenquiryid)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = string.Empty;

            string _header = string.Empty;
            string _Username = string.Empty;
            string _leadtime = string.Empty;
            string _moqpercolor = string.Empty;
            string _moqperqty = string.Empty;
            string _fbprice = string.Empty;
            string _condition = string.Empty;
            string _itemdescriptionfb = string.Empty;
            string _vsldate = string.Empty;


            var getitemdescriptionfb = (from x in context.styleorderitemdetails
                                        where x.styleorderitemid == Convert.ToInt32(lblfbid.Text)
                                        select new
                                        {
                                            x.etfno,
                                            x.color
                                        }).ToList();
            if (getitemdescriptionfb.Count() > 0)
            {
                _itemdescriptionfb = "ETF NO : " + getitemdescriptionfb[0].etfno.ToUpper() + " COLOR: " + getitemdescriptionfb[0].color.ToUpper();
            }


            _header = " DATE TIME :                         " + DateTime.Now;
            _Username = " Username:                         " + Common.Username1;
            _fbprice = " FB Price                           " + txtprice_fb.Text.Trim().ToUpper();
            _leadtime = " LeadTime(Days):                   " + txtleadtime_fb.Text.Trim().ToUpper();
            _moqpercolor = " MOQ/COLOR:                     " + txtmoqpercolor_fb.Text.Trim().ToUpper();
            _moqperqty = " MOQ/QTY:                         " + txtmoqperqty_fb.Text.Trim().ToUpper();
            _vsldate = " Selling Date::                     " + Convert.ToDateTime(ddlvsldate.Text.Trim().ToUpper()).ToString("dd/MMM/yyyy");
            _condition = " Condition:                       " + txtcondition_fb.Text.Trim().ToUpper();

            _commentlist = _header + "\n" + _itemdescriptionfb + "\n" + _leadtime + "\n" + _fbprice + "(" + ddlcurren_fb.Text.Trim().ToUpper() + ")" + "\n" + _moqpercolor + "\n" + _moqperqty + "\n" + _vsldate + "\n" + _condition + "\n" + _Username + "\n\n";

            buyerenquiryviewdetail c = new buyerenquiryviewdetail()
            {
                buyerenquiryid = _buyerenquiryid,
                viewlist = _commentlist.ToUpper(),
                colorref = "BLUE",
            };
            context.buyerenquiryviewdetails.InsertOnSubmit(c);
            context.SubmitChanges();

        }

        private void VIEWCOMMENTLIST_Admin(int p)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            string _commentlistC = "";
            List<string> ls = new List<string>();
            List<string> lsC = new List<string>();
            rchadmin.Text = "";
            var getcomment = (from x in context.buyerenquiryviewdetails
                              where x.buyerenquiryid == p
                              orderby x.id descending
                              select x).ToList();
            if (getcomment.Count() > 0)
            {
                for (int j = 0; j < getcomment.Count(); j++)
                {
                    _commentlist = "*********************************************************************************************************************************************************************************\n";


                    _commentlist += getcomment[j].viewlist.ToUpper();
                    _commentlistC += getcomment[j].colorref.ToUpper();
                    _commentlist += "\n*********************************************************************************************************************************************************************************";
                    if (getcomment[j].colorref == "RED")
                    {
                        Font font = new Font("Tahoma", 8, FontStyle.Regular);
                        rchadmin.SelectionFont = font;
                        rchadmin.ForeColor = Color.Red;
                        rchadmin.Text += _commentlist.ToUpper();
                        rchadmin.SelectionAlignment = HorizontalAlignment.Right;
                        rchadmin.AutoWordSelection = true;

                    }
                    else if (getcomment[j].colorref == "BLUE")
                    {
                        Font font = new Font("Tahoma", 8, FontStyle.Regular);
                        rchadmin.SelectionFont = font;
                        rchadmin.ForeColor = Color.Blue;
                        rchadmin.Text += _commentlist.ToUpper();
                        rchadmin.SelectionAlignment = HorizontalAlignment.Left;


                    }
                    else if (getcomment[j].colorref == "GREEN")
                    {
                        Font font = new Font("Tahoma", 8, FontStyle.Regular);
                        rchadmin.SelectionFont = font;
                        rchadmin.ForeColor = Color.Blue;
                        rchadmin.Text += _commentlist.ToUpper();
                        rchadmin.SelectionBackColor = Color.BurlyWood;
                        rchadmin.SelectionAlignment = HorizontalAlignment.Center;

                    }
                    //ls.Add(_commentlist);
                    //lsC.Add(_commentlistC);
                }
            }

            //for (int j1 = 0; j1 < ls.Count(); j1++)
            //{
            //    Font font = new Font("Tahoma", 8, FontStyle.Regular);
            //    rchmerchlist.SelectionFont = font;
            //    //if (getcomment[j].colorref == "GREEN")
            //    //{
            //    //    rchmerchlist.ForeColor = Color.Green;
            //    //}
            //    //else if (getcomment[j].colorref == "RED") { rchmerchlist.ForeColor = Color.Red; }
            //    //else if (getcomment[j].colorref == "BLUE") { rchmerchlist.ForeColor = Color.Blue; }
            //    if (lsC[j1].ToString() == "RED")
            //    {
            //        rchmerchlist.Text += ls[j1].ToString();

            //    }
            //    else if (lsC[j1].ToString() == "BLUE")
            //    {
            //        rchmerchlist.Text += ls[j1].ToString();

            //    }
            //    else if (lsC[j1].ToString() == "GREEN")
            //    {
            //        rchmerchlist.Text += ls[j1].ToString();

            //    }



            //    //richTextBox1.SelectedText = Environment.NewLine + textBox1.Text;

            //    //rchmerchlist.SelectedText = Environment.NewLine + textBox1.Text;

            //}

        }
        private void VIEWCOMMENTLIST_merch(int p)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            string _commentlistC = "";
            List<string> ls = new List<string>();
            List<string> lsC = new List<string>();
            rchmerchlist.Text = "";
            var getcomment = (from x in context.buyerenquiryviewdetails
                              where x.buyerenquiryid == p
                              orderby x.id descending
                              select x).ToList();
            if (getcomment.Count() > 0)
            {
                for (int j = 0; j < getcomment.Count(); j++)
                {
                    _commentlist = "*********************************************************************************************************************************************************************************\n";


                    _commentlist += getcomment[j].viewlist.ToUpper();
                    _commentlistC += getcomment[j].colorref.ToUpper();
                    _commentlist += "\n*********************************************************************************************************************************************************************************";


                    Font font = new Font("Tahoma", 8, FontStyle.Regular);
                    rchmerchlist.SelectionFont = font;
                    rchmerchlist.ForeColor = Color.Blue;
                    rchmerchlist.Text += _commentlist.ToUpper();
                    rchmerchlist.BackColor = Color.BurlyWood;



                    //if (getcomment[j].colorref == "RED")
                    //{
                    //    Font font = new Font("Tahoma", 8, FontStyle.Regular);
                    //    rchmerchlist.SelectionFont = font;
                    //    rchmerchlist.ForeColor = Color.Red;
                    //    rchmerchlist.Text += _commentlist.ToUpper();

                    //}
                    //else if (getcomment[j].colorref == "BLUE")
                    //{
                    //    Font font = new Font("Tahoma", 8, FontStyle.Regular);
                    //    rchmerchlist.SelectionFont = font;
                    //    rchmerchlist.ForeColor = Color.Blue;
                    //    rchmerchlist.Text += _commentlist.ToUpper();

                    //}
                    //else if (getcomment[j].colorref == "GREEN")
                    //{
                    //    Font font = new Font("Tahoma", 8, FontStyle.Regular);
                    //    rchmerchlist.SelectionFont = font;
                    //    rchmerchlist.ForeColor = Color.Blue;
                    //    rchmerchlist.Text += _commentlist.ToUpper();
                    //    rchmerchlist.BackColor = Color.BurlyWood;

                    //}

                    //ls.Add(_commentlist);
                    //lsC.Add(_commentlistC);
                }
            }

            //for (int j1 = 0; j1 < ls.Count(); j1++)
            //{
            //    Font font = new Font("Tahoma", 8, FontStyle.Regular);
            //    rchmerchlist.SelectionFont = font;
            //    //if (getcomment[j].colorref == "GREEN")
            //    //{
            //    //    rchmerchlist.ForeColor = Color.Green;
            //    //}
            //    //else if (getcomment[j].colorref == "RED") { rchmerchlist.ForeColor = Color.Red; }
            //    //else if (getcomment[j].colorref == "BLUE") { rchmerchlist.ForeColor = Color.Blue; }
            //    if (lsC[j1].ToString() == "RED")
            //    {
            //        rchmerchlist.Text += ls[j1].ToString();

            //    }
            //    else if (lsC[j1].ToString() == "BLUE")
            //    {
            //        rchmerchlist.Text += ls[j1].ToString();

            //    }
            //    else if (lsC[j1].ToString() == "GREEN")
            //    {
            //        rchmerchlist.Text += ls[j1].ToString();

            //    }



            //    //richTextBox1.SelectedText = Environment.NewLine + textBox1.Text;

            //    //rchmerchlist.SelectedText = Environment.NewLine + textBox1.Text;

            //}

        }
        private void VIEWCOMMENTLIST(int p)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            List<string> ls = new List<string>();
            txtcomment1.Text = "";
            var getcomment = (from x in context.buyerenquiryviewdetails
                              where x.buyerenquiryid == p
                              orderby x.id descending
                              select x).ToList();
            if (getcomment.Count() > 0)
            {
                for (int j = 0; j < getcomment.Count(); j++)
                {
                    _commentlist = "************************************************************************************************************************************************************************************\n";
                    _commentlist += getcomment[j].viewlist.ToUpper();
                    _commentlist += "\n************************************************************************************************************************************************************************************";
                    ls.Add(_commentlist);
                }
            }
            for (int j1 = 0; j1 < ls.Count(); j1++)
            {
                txtcomment1.Text += ls[j1].ToString();
            }
        }
        private void gvfabbuyerenquirylist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == gvfabbuyerenquirylist.Columns["btnshowdetails"].Index && e.RowIndex >= 0)
            {
                gvfbviewlist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvfabbuyerenquirylist["styleorderitemid", e.RowIndex].Value.ToString());

                lblfbid.Text = _id.ToString();

                DataTable dt = new DataTable();
                dt = bal.fabricviewlistbybuyerenquiry("fabricviewlistbybuyerenquiry", _id, Common.UserID);
                if (dt.Rows.Count > 0)
                {
                    gvfbviewlist.DataSource = dt; Common.gridcolor2(gvfbviewlist);

                    gvfbviewlist.Columns[0].Width = 65;
                    gvfbviewlist.Columns[1].Width = 85;
                    gvfbviewlist.Columns[2].Width = 85;
                    gvfbviewlist.Columns[3].Width = 85;
                    gvfbviewlist.Columns[4].Width = 85;
                    gvfbviewlist.Columns[5].Width = 100;
                    gvfbviewlist.Columns[6].Width = 85;

                    pnlfbviewlist.Visible = true;
                    pnlfbviewlist.BringToFront();
                }
            }
            else if (e.ColumnIndex == gvfabbuyerenquirylist.Columns["btnshowdetails1"].Index && e.RowIndex >= 0)
            {
                Int32 _id = 0;
                _id = Convert.ToInt32(gvfabbuyerenquirylist["styleorderitemid", e.RowIndex].Value.ToString());
                lblfbid.Text = _id.ToString();

                pnlfbviewlist.Visible = false;
                pnladdfbdetails.Visible = true;
                Clear_fb();
                pnladdfbdetails.BringToFront();
            }
        }

        public void Clear_fb()
        {
            txtcondition_fb.Text = ""; txtprice_fb.Text = ""; txtleadtime_fb.Text = ""; txtmoqpercolor_fb.Text = "";
            txtmoqperqty_fb.Text = "";
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            pnlfbviewlist.Visible = false;
            gvfbviewlist.DataSource = null;
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void button9_Click(object sender, EventArgs e)
        {
            pnlfbviewlist.Visible = false;
            pnladdfbdetails.Visible = false;
        }

        private void btnupdate_fb_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.buyerenquiryhistrydetail b = new garment_erp2.App_Code.buyerenquiryhistrydetail()
            {
                buyerenquiryid = Convert.ToInt32(txtfabbuyerenquiry.Text),
                condition = txtcondition_fb.Text.Trim().ToUpper(),
                fabricprice = Convert.ToString(txtprice_fb.Text),
                leadingtime = txtleadtime_fb.Text.Trim(),
                moqperqty = Convert.ToString(txtmoqperqty_fb.Text.Trim()),
                moqpercolor = Convert.ToString(txtmoqpercolor_fb.Text.Trim()),
                username = Common.Username1,
                datetime = DateTime.Now,
                styleorderitemid = Convert.ToInt32(lblfbid.Text),
                currencyname = ddlcurren_fb.Text.Trim(),
                regid = Common.UserID,
                status = "OPEN",
                vslsellingdate = Convert.ToDateTime(ddlvsldate.Text.Trim()).ToString("dd/MMM/yyyy"),

            };
            context.buyerenquiryhistrydetails.InsertOnSubmit(b);
            context.SubmitChanges();
            histryofcomments_BuyerEnquiry_fb(Convert.ToInt32(txtfabbuyerenquiry.Text));

            gvfabbuyerenquirylist.Columns.Clear();

            DataTable dt = new DataTable();
            dt = bind_viewbuyerenquirylist_histry(Convert.ToInt32(txtfabbuyerenquiry.Text));
            gvfabbuyerenquirylist.DataSource = dt;
            Common.gridcolor1(gvfabbuyerenquirylist);
            VIEWCOMMENTLIST(Convert.ToInt32(txtfabbuyerenquiry.Text));

            MessageBox.Show("Data Update Successfully ");
            Clear_fb();

            //gvfabbuyerenquirylist.Columns["styleorderitemid"].Visible = false;
            gvfabbuyerenquirylist.Columns["regid"].Visible = false;

            //gvviewfabricbuyerenquirylist.Columns["styleorderitemid"].Visible = false;


            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvfabbuyerenquirylist.Columns.Add(btn);
            btn.HeaderText = "Details";
            btn.Text = "Click Me";
            btn.Name = "btnshowdetails";
            btn.UseColumnTextForButtonValue = true;


            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            gvfabbuyerenquirylist.Columns.Add(btn1);
            btn1.HeaderText = "Add";
            btn1.Text = "Add";
            btn1.Name = "btnshowdetails1";
            btn1.UseColumnTextForButtonValue = true;


            pnladdfbdetails.Visible = false;
            pnlfbviewlist.Visible = false;


        }

        private void gvmerchbuyerenquirylist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == gvmerchbuyerenquirylist.Columns["btnshowdetails11"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvmerchbuyerenquirylist["styleorderitemid", e.RowIndex].Value.ToString());

                lblmerchid.Text = _id.ToString();

                pnlmerch.Visible = true;
                pnlmerch.BringToFront();
            }
            else if (e.ColumnIndex == gvmerchbuyerenquirylist.Columns["btnshowdetails111"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvmerchbuyerenquirylist["styleorderitemid", e.RowIndex].Value.ToString());

                txtetfno_convert.Text = gvmerchbuyerenquirylist["etfno", e.RowIndex].Value.ToString();
                txtcolor_convert.Text = gvmerchbuyerenquirylist["color", e.RowIndex].Value.ToString();
                txtbcr_convert.Text = gvmerchbuyerenquirylist["BUYERCOLORREF", e.RowIndex].Value.ToString();
                txtordqty_convert.Text = gvmerchbuyerenquirylist["orderqty", e.RowIndex].Value.ToString();

                TXTUPDATEETNOBYMERCH.Text = gvmerchbuyerenquirylist["etno", e.RowIndex].Value.ToString();

                lblconvertid.Text = _id.ToString();

                pnlconversion.Visible = true;
                pnlconversion.BringToFront();

            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            pnlmerch.Visible = false;
            pnlmerch.BringToFront();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _styleorderitemid = 0;
            string _Tgtprice = string.Empty;
            string _Tgtdate = string.Empty;
            string _currencyname = string.Empty;

            _styleorderitemid = Convert.ToInt32(lblmerchid.Text);
            _Tgtprice = Convert.ToString(txttargetprice_merch.Text.Trim());
            _Tgtdate = Convert.ToString(Convert.ToDateTime(ddlmerchtgtdate.Text.Trim()).ToString("dd/MMM/yyyy"));
            _currencyname = Convert.ToString((ddlcurren_merch.Text.Trim()));


            App_Code.buyerenquiryhistrydetail b = new garment_erp2.App_Code.buyerenquiryhistrydetail()
            {
                buyerenquiryid = Convert.ToInt32(txtsearchbuyerenquiryno.Text),
                username = Common.Username1,
                datetime = DateTime.Now,
                targetdate = _Tgtdate,
                targetprice = _Tgtprice,
                status = "OPEN",
                styleorderitemid = _styleorderitemid,
                currencyname = _currencyname,

            };
            context.buyerenquiryhistrydetails.InsertOnSubmit(b);
            context.SubmitChanges();


            DataTable dt = new DataTable();
            dt = bind_viewbuyerenquirylist(Convert.ToInt32(txtsearchbuyerenquiryno.Text));
            gvmerchbuyerenquirylist.DataSource = dt;
            Common.gridcolor1(gvmerchbuyerenquirylist);

            gvmerchbuyerenquirylist.Columns["styleorderitemid"].Visible = false;
            gvmerchbuyerenquirylist.Columns["regid"].Visible = false;


            histryofcomments_BuyerEnquiry_mer(Convert.ToInt32(txtsearchbuyerenquiryno.Text), _Tgtdate, _currencyname, _Tgtprice.ToString());

            VIEWCOMMENTLIST_merch(Convert.ToInt32(txtsearchbuyerenquiryno.Text));


            gvmerchbuyerenquirylist.Columns.Clear();

            DataTable dt1 = new DataTable();
            dt1 = bind_viewbuyerenquirylist(Convert.ToInt32(txtsearchbuyerenquiryno.Text));
            gvmerchbuyerenquirylist.DataSource = dt1;
            Common.gridcolor1(gvmerchbuyerenquirylist);


            pnlmerch.Visible = false;

            txttargetprice_merch.Text = "";
            MessageBox.Show("Data Update Successfully ");

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();



            if (Validation_costing().Equals(true))
            {
                if (Validation_CostingSelectOrNot().Equals(true))
                {
                    Int32 _styleorderitemid = 0;
                    decimal _buyusage = decimal.Zero;
                    decimal _costusage = decimal.Zero;
                    decimal _CMVALUE = decimal.Zero;
                    decimal _GMTVALUE = decimal.Zero;
                    string _currencyname = string.Empty;
                    string _admincondition = string.Empty;
                    decimal _fcycmvalue = decimal.Zero;
                    string _fcycurrency = string.Empty;


                    if (txtgmtval_admin.Text == "") { txtgmtval_admin.Text = "0"; }
                    _styleorderitemid = Convert.ToInt32(lbladminid.Text);
                    _buyusage = Convert.ToDecimal(txtbuyusage_admin.Text.Trim());
                    _costusage = Convert.ToDecimal(txtcostusage_admin.Text.Trim());
                    _CMVALUE = Convert.ToDecimal(txtcmvalue_admin.Text.Trim());
                    _GMTVALUE = Convert.ToDecimal(txtgmtval_admin.Text.Trim());
                    _currencyname = Convert.ToString(ddlcurren_admin.Text.Trim()).ToUpper();
                    _fcycmvalue = Convert.ToDecimal(txtfcy_cmvalue_costing.Text.Trim());
                    _fcycurrency = Convert.ToString(ddlfcy_cmvalue_costing_currenty.Text.Trim()).ToUpper();


                    string _gmtdate = (Convert.ToDateTime(lblgmtdate.Text).ToString("dd/MMM/yyyy")).ToUpper();
                    string _FBdate = (Convert.ToDateTime(lblfbsaildate.Text).ToString("dd/MMM/yyyy")).ToUpper();
                    string _intodate = (Convert.ToDateTime(lblgmtdate.Text).AddDays(-15).ToString("dd/MMM/yyyy"));



                    updatebuyerenquiryPRICEBYADMIN(_buyusage, _costusage, _CMVALUE, _GMTVALUE, _styleorderitemid, _currencyname, _gmtdate, _intodate, _FBdate, Convert.ToDecimal(txtindiaprice.Text.Trim()));

                    gvadminlbuyerenquirybyaccept.Columns.Clear();

                    DataTable dt = new DataTable();
                    dt = bind_viewbuyerenquirylist(Convert.ToInt32(txtadminbuyerenquiry.Text));
                    gvadminlbuyerenquirybyaccept.DataSource = dt;
                    Common.gridcolor1(gvadminlbuyerenquirybyaccept);

                    App_Code.buyerenquiryhistrydetail b1 = new garment_erp2.App_Code.buyerenquiryhistrydetail()
                    {
                        buyerenquiryid = Convert.ToInt32(txtadminbuyerenquiry.Text),
                        //condition = txtcolfastness.Text.Trim().ToUpper(),
                        //leadingtime = txtleadtime_admin.Text.Trim(),
                        //moqperqty = Convert.ToString(txtmoqperqty_admin.Text.Trim()),
                        //moqpercolor = Convert.ToString(txtmoqpercolor_admin.Text.Trim()),
                        username = Common.Username1,
                        datetime = DateTime.Now,
                        styleorderitemid = Convert.ToInt32(lbladminid.Text),
                        regid = Common.UserID,
                        fabricprice = txtadminfbprice.Text.Trim(),

                    };
                    context.buyerenquiryhistrydetails.InsertOnSubmit(b1);
                    context.SubmitChanges();

                    VIEWCOMMENTLIST_Admin(Convert.ToInt32(txtadminbuyerenquiry.Text));

                    ////////////////////
                    gvadminlbuyerenquirybyaccept.Columns.Clear();

                    DataTable dta = new DataTable();

                    dta = bind_viewbuyerenquirylist(Convert.ToInt32(txtadminbuyerenquiry.Text));

                    DataGridViewCheckBoxColumn chkadmin = new DataGridViewCheckBoxColumn();
                    gvadminlbuyerenquirybyaccept.Columns.Add(chkadmin);
                    chkadmin.HeaderText = "Select";
                    chkadmin.Name = "chkadmin";
                    chkadmin.Frozen = true;


                    gvadminlbuyerenquirybyaccept.DataSource = dta;
                    Common.gridcolor1(gvadminlbuyerenquirybyaccept);

                    DataGridViewButtonColumn btnconvert = new DataGridViewButtonColumn();

                    gvadminlbuyerenquirybyaccept.Columns.Add(btnconvert);
                    btnconvert.HeaderText = "Update";
                    btnconvert.Text = "Updt";
                    btnconvert.Name = "btnshowdetails111";
                    btnconvert.UseColumnTextForButtonValue = true;


                    DataGridViewButtonColumn btn111 = new DataGridViewButtonColumn();

                    gvadminlbuyerenquirybyaccept.Columns.Add(btn111);
                    btn111.HeaderText = "Add";
                    btn111.Text = "Add";
                    btn111.Name = "btnshowdetails11";
                    btn111.UseColumnTextForButtonValue = true;
                    MessageBox.Show("Data Update Successfully ");

                    if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO CLOSE ENQUIRY ?", "ENQUIRY CLOSE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {

                        updatebuyerenquiryno_CLOSED(Convert.ToInt32(txtadminbuyerenquiry.Text));
                        updateactualfabricinhousedatebyenquiryno(Convert.ToInt32(txtadminbuyerenquiry.Text));
                        MessageBox.Show("Enquiry Closed Update Successfully");

                        //UPDATE FACTORY CM VALUE 
                        if (LBLTYPE.Text.ToUpper() == "BOOKING ENQUIRY")
                        {
                            BAL_booking bal1 = new BAL_booking();
                            bal1.updatebookingAUTO("updatebookingAUTO", Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()));

                        }
                        //Convert.ToDecimal(txtfcy_cmvalue_costing.Text.Trim())

                    }
                    CLEAR_COSTINGPANEL();
                    //BIND_ENQLIST();
                    bind_productname();
                    bind_stylename();
                    bind_merchname();
                }
            }
        }
        public void CLEAR_COSTINGPANEL()
        {
            pnladmin.Visible = false;
            txtcmvalue_admin.Text = "0";
            txtconvertvalue.Text = "0";
            txtdiscount.Text = "0";
            txtduty.Text = "0";
            txtemtval.Text = "0";
            txtgmtcstval.Text = "0";
            txtfinanceval.Text = "0";
            txtfrieghtval.Text = "0";
            txtmargine.Text = "0";
            txtncr.Text = "0";
            txtoverheadval.Text = "0";
            txtshippingval.Text = "0";
            txttestingval.Text = "0";
            txttmval.Text = "0";
            txtgmtval_admin.Text = "0";
            txtwstageval.Text = "0";
            ddlcurren_admin.Text = "";
            lbladminid.Text = "0";
            txtbuyusage_admin.Text = "0";
            txtconditin_admin.Text = "0";
            txtcostusage_admin.Text = "0";
            txtadminfbprice.Text = "0";
            dtpgmtdate_admin.Text = "";
            txtadminfbpriceuom.Text = "";
            txtfcy_cmvalue_costing.Text = "0";
            lblfbsaildate.Text = "-";
            lblgmtdate.Text = "-";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            pnladmin.Visible = false;
        }
        public DataTable Getfabricpriceandvesseldatebyfabricdeptbybuyerenquiryid(Int32 _BuyerEnquiryID)
        {
            DataTable dt = new DataTable();
            BAL_samplereq balreq = new BAL_samplereq();
            dt = balreq.Getfabricpriceandvesseldatebyfabricdeptbybuyerenquiryid("Getfabricpriceandvesseldatebyfabricdeptbybuyerenquiryid", _BuyerEnquiryID);
            return dt;
        }

        private void gvadminlbuyerenquirybyaccept_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            txtadminfbprice.Text = "0";

            if (e.ColumnIndex == gvadminlbuyerenquirybyaccept.Columns["btnshowdetails11"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvadminlbuyerenquirybyaccept["styleorderitemid", e.RowIndex].Value.ToString());

                lbladminid.Text = _id.ToString();

                DataTable dtprice = new DataTable();

                dtprice = Getfabricpriceandvesseldatebyfabricdeptbybuyerenquiryid(Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()));

                if (dtprice.Rows.Count > 0)
                {
                    txtadminfbprice.Text = dtprice.Rows[0][0].ToString();
                    lblgmtdate.Text = dtprice.Rows[0][1].ToString();
                    txtbuyusage_admin.Focus();
                    ddlcurren_admin.Text = "USD";

                }
                else
                {
                    MessageBox.Show("Selected Enquiry FABRIC PRICE IS NOT CONFIRMED BY FABRIC DEPARTMENT,PLEASE CONTACT FABRIC DEPARTMENT.!", "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtadminbuyerenquiry.Focus();
                }

                pnladmin.Visible = true;
                pnladmin.BringToFront();
                CONTROL_ADMINTABINDEX();
            }

            else if (e.ColumnIndex == gvadminlbuyerenquirybyaccept.Columns["btnshowdetails111"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvadminlbuyerenquirybyaccept["styleorderitemid", e.RowIndex].Value.ToString());


                txtupdateetfnoadmin.Text = gvadminlbuyerenquirybyaccept["etfno", e.RowIndex].Value.ToString();
                txtupdatecoloradmin.Text = gvadminlbuyerenquirybyaccept["color", e.RowIndex].Value.ToString();
                txtbcrupdateadmin.Text = gvadminlbuyerenquirybyaccept["BUYERCOLORREF", e.RowIndex].Value.ToString();
                txtordqtyupdateadmin.Text = gvadminlbuyerenquirybyaccept["orderqty", e.RowIndex].Value.ToString();

                txtupdateetnoadmin.Text = gvadminlbuyerenquirybyaccept["etno", e.RowIndex].Value.ToString();



                lblupdatestyleorderitemid.Text = _id.ToString();

                pnlupdateenquiry.Visible = true;
                pnlupdateenquiry.BringToFront();
                //CONTROL_ADMINTABINDEX();
            }
        }

        private void CONTROL_ADMINTABINDEX()
        {
            //txtbuyusage_admin.TabIndex = 0;
            //txtcostusage_admin.TabIndex = 1;
            //txtcmvalue_admin.TabIndex = 2;
            //txtgmtval_admin.TabIndex = 3;
            //ddlcurren_admin.TabIndex = 4;
            //txtadminfbprice.TabIndex = 5;
            //txtadminfbpriceuom.TabIndex = 6;
            //dtpgmtdate_admin.TabIndex = 7;
            //txttmval.TabIndex = 8;
            //txtshippingval.TabIndex = 9;
            //txtoverheadval.TabIndex = 10;
            //txtfinanceval.TabIndex = 11;
            //txtwstageval.TabIndex = 12;
            //txttestingval.TabIndex = 13;
            //txtfrieghtval.TabIndex = 14;
            //txtduty.TabIndex = 15;
            //txtemtval.TabIndex = 16;
            //txtncr.TabIndex = 17;
            //txtdiscount.TabIndex = 18;
            //txtmargine.TabIndex = 19;
            //txtconvertvalue.TabIndex = 20;
            //rbtdivid.TabIndex = 21;
            //rbtmultiply.TabIndex = 22;
            //txtbuyusage_admin.TabIndex = 23;

        }
        public void Calculate_gmCost(decimal _trimval, decimal _shippingval, decimal _overheaderval, decimal _finishingval, decimal _wastageval, decimal _testingval, decimal _margin)
        {
            decimal _ttl = decimal.Zero;
            decimal _mrg = decimal.Zero;
            decimal _TTLVAL = decimal.Zero;
            decimal _TTLOVERHEAD = decimal.Zero;
            decimal _TTLFINANNCE = decimal.Zero;
            decimal _TTLWASTAGE = decimal.Zero;

            decimal _ttlfrieghtval = decimal.Zero;
            decimal _dutypercentage = decimal.Zero;
            decimal _emtvalue = decimal.Zero;
            decimal _ncrvalue = decimal.Zero;
            decimal _discount = decimal.Zero;
            if (txtadminfbprice.Text == "") { txtadminfbprice.Text = "0"; }
            if (txtcostusage_admin.Text == "") { txtcostusage_admin.Text = "0"; }
            if (txtcmvalue_admin.Text == "") { txtcmvalue_admin.Text = "0"; }

            decimal _ttlbuyerusageandfbprice = decimal.Zero;
            _ttlbuyerusageandfbprice = Convert.ToDecimal(txtadminfbprice.Text) * Convert.ToDecimal(txtcostusage_admin.Text);

            if (RBTSINGLE.Checked == true)
            {
                _TTLVAL = Convert.ToDecimal(txtcmvalue_admin.Text) + _trimval + _shippingval + _testingval + Convert.ToDecimal(_ttlbuyerusageandfbprice);
            }
            if (RBTMUL.Checked == true)
            {
                _TTLVAL = Convert.ToDecimal(txtttlvalue.Text) + Convert.ToDecimal(txtcmvalue_admin.Text) + _trimval + _shippingval + _testingval + Convert.ToDecimal(_ttlbuyerusageandfbprice);
            }
            //_ttl = (_trimval + _shippingval + _testingval);

            _overheaderval = Convert.ToDecimal(Convert.ToDecimal(_overheaderval) + Convert.ToDecimal("100.00")) / 100;
            _finishingval = Convert.ToDecimal(Convert.ToDecimal(_finishingval) + Convert.ToDecimal("100.00")) / 100;
            _wastageval = Convert.ToDecimal(Convert.ToDecimal(_wastageval) + Convert.ToDecimal("100.00")) / 100;

            _TTLOVERHEAD = _overheaderval * _TTLVAL;
            //_TTLOVERHEAD = _TTLOVERHEAD + _TTLVAL;


            _TTLFINANNCE = _finishingval * _TTLOVERHEAD;
            //_TTLFINANNCE = _TTLFINANNCE + _TTLOVERHEAD;


            _TTLWASTAGE = _wastageval * _TTLFINANNCE;
            //_TTLWASTAGE = _TTLWASTAGE * _TTLFINANNCE;



            //_ttl = _ttl + (_overheaderval + _finishingval + _wastageval);

            _mrg = Convert.ToDecimal(Convert.ToDecimal(_margin) + Convert.ToDecimal("100.00")) / 100;
            _dutypercentage = Convert.ToDecimal(Convert.ToDecimal(txtduty.Text) + Convert.ToDecimal("100.00")) / 100;
            _discount = Convert.ToDecimal(Convert.ToDecimal(txtdiscount.Text) + Convert.ToDecimal("100.00")) / 100;
            //if (_margin > 0)
            //{
            //_ttl = _ttl + (Convert.ToDecimal(txtcmvalue_admin.Text) + Convert.ToDecimal(_ttlbuyerusageandfbprice));

            _ttl = _mrg * _TTLWASTAGE;
            _ttlfrieghtval = Convert.ToDecimal(txtfrieghtval.Text);
            _ttl = _ttl + _ttlfrieghtval;
            _ttl = _ttl * _dutypercentage;

            _ttl = _ttl + Convert.ToDecimal(txtemtval.Text);
            _ttl = _ttl + Convert.ToDecimal(txtncr.Text);

            _ttl = _ttl + Convert.ToDecimal(_txtwashing.Text);
            _ttl = _ttl + Convert.ToDecimal(_txtembro.Text);
            _ttl = _ttl + Convert.ToDecimal(_txtAdditionalFeature.Text);


            _ttl = _ttl * _discount;
            if (ddlcurren_admin.Text.Trim().ToUpper() != "USD")
            {
                if (txtconvertvalue.Text.Trim().ToUpper() != "0")
                {
                    if (rbtmultiply.Checked == true)
                    {
                        _ttl = _ttl * Convert.ToDecimal(txtconvertvalue.Text);
                    }
                    if (rbtdivid.Checked == true)
                    {
                        _ttl = _ttl / Convert.ToDecimal(txtconvertvalue.Text);
                    }
                }
                else { txtconvertvalue.Text = "0"; rbtdivid.Checked = false; rbtmultiply.Checked = false; }
            }
            else { txtconvertvalue.Text = "0"; rbtdivid.Checked = false; rbtmultiply.Checked = false; }
            _ttl = decimal.Round(_ttl, 2);
            //_ttl = _TTLWASTAGE + _ttl;

            //._tt_ttl = _ttl * _mrg;
            //}

            txtgmtcstval.Text = _ttl.ToString();

            decimal _indiaprice = decimal.Zero;
            if (txtfcy_cmvalue_costing.Text.Trim() == "")
            {
                if (txtfcy_cmvalue_costing.Text.Trim() == "") { txtfcy_cmvalue_costing.Text = "0"; }
                decimal _GTVALUE = decimal.Zero;
                _GTVALUE = Convert.ToDecimal(txtcostusage_admin.Text) * Convert.ToDecimal(txtadminfbprice.Text);
                _indiaprice = Convert.ToDecimal(txtfcy_cmvalue_costing.Text.Trim()) + _trimval + _GTVALUE
                    + Convert.ToDecimal(txtncr.Text) + Convert.ToDecimal(txtemtval.Text) + Convert.ToDecimal(txtfrieghtval.Text.Trim())
                    + Convert.ToDecimal(_txtwashing.Text) + Convert.ToDecimal(_txtembro.Text) + Convert.ToDecimal(_txtAdditionalFeature.Text);




            }
            else
            {
                decimal _GTVALUE = decimal.Zero;
                _GTVALUE = Convert.ToDecimal(txtcostusage_admin.Text) * Convert.ToDecimal(txtadminfbprice.Text);
                _indiaprice = Convert.ToDecimal(txtfcy_cmvalue_costing.Text.Trim()) + _trimval + _GTVALUE
                    + Convert.ToDecimal(txtncr.Text) + Convert.ToDecimal(txtemtval.Text) + Convert.ToDecimal(txtfrieghtval.Text.Trim())
                        + Convert.ToDecimal(_txtwashing.Text) + Convert.ToDecimal(_txtembro.Text) + Convert.ToDecimal(_txtAdditionalFeature.Text);

            }
            txtindiaprice.Text = _indiaprice.ToString();

        }
        private void txttmval_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }
        public void GMCOSTLIST()
        {

            if (txttmval.Text == "")
            {
                txttmval.Text = "0";
            }
            if (txtshippingval.Text == "")
            {
                txtshippingval.Text = "0";
            }
            if (txtoverheadval.Text == "")
            {
                txtoverheadval.Text = "0";
            }
            if (txtfinanceval.Text == "")
            {
                txtfinanceval.Text = "0";
            }
            if (txttestingval.Text == "")
            {
                txttestingval.Text = "0";
            }

            if (txtwstageval.Text == "")
            {
                txtwstageval.Text = "0";
            }
            if (txtmargine.Text == "")
            {
                txtmargine.Text = "0";
            }
            if (txtfrieghtval.Text == "")
            {
                txtfrieghtval.Text = "0";
            }
            if (txtduty.Text == "")
            {
                txtduty.Text = "0";
            }
            if (txtemtval.Text == "")
            {
                txtemtval.Text = "0";
            }
            if (txtncr.Text == "")
            {
                txtncr.Text = "0";
            }
            if (txtdiscount.Text == "")
            {
                txtdiscount.Text = "0";
            }
            if (txtmargine.Text == "")
            {
                txtmargine.Text = "0";
            }
            if (txtconvertvalue.Text == "")
            {
                txtconvertvalue.Text = "0";
            }

            if (_txtembro.Text == "")
            {
                _txtembro.Text = "0";
            }
            if (_txtwashing.Text == "")
            {
                _txtwashing.Text = "0";
            }
            if (_txtAdditionalFeature.Text == "")
            {
                _txtAdditionalFeature.Text = "0";
            }


            Calculate_gmCost(Convert.ToDecimal(txttmval.Text), Convert.ToDecimal(txtshippingval.Text), Convert.ToDecimal(txtoverheadval.Text), Convert.ToDecimal(txtfinanceval.Text), Convert.ToDecimal(txtwstageval.Text), Convert.ToDecimal(txttestingval.Text), Convert.ToDecimal(txtmargine.Text));


        }
        private void txtshippingval_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void txtoverheadval_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void txtfinanceval_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void txtwstageval_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void txttestingval_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void txtmargine_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void txtfrieghtval_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void txtduty_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void txtemtval_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void txtncr_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void txtdiscount_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void ddloperator_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void txtconvertvalue_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void rbtdivid_CheckedChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void rbtmultiply_CheckedChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void ddlcurren_admin_SelectedIndexChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void txtcmvalue_admin_TextChanged(object sender, EventArgs e)
        {

            GMCOSTLIST();

        }

        private void txtadminfbprice_TextChanged(object sender, EventArgs e)
        {

            GMCOSTLIST();
        }

        private void txtcostusage_admin_TextChanged(object sender, EventArgs e)
        {

            GMCOSTLIST();
        }

        private void txtshippingval_KeyPress(object sender, KeyPressEventArgs e)
        {
        }


        private void txtshippingval_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtoverheadval.Focus();
                txtoverheadval.SelectAll();
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            Int32 _styleorderitemid1 = 0;

            if (DialogResult.Yes == MessageBox.Show("You want to delete this record?", "Delete Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                int i = 0;

                foreach (DataGridViewRow dr in gvorderchart.Rows)
                {
                    if (dr.Cells[0].Value != null)
                    {
                        i = i + 1;
                    }
                }
                if (i == 0)
                {
                    MessageBox.Show("NO RECORD SELECTED");
                    return;
                }
                foreach (DataGridViewRow dr in gvorderchart.Rows)
                {
                    if (dr.Cells[0].Value != null)
                    {
                        _styleorderitemid1 = Convert.ToInt32(dr.Cells["styleorderitemid"].Value.ToString());

                        styleorderitemdetail cust = context.styleorderitemdetails.Where(c => c.styleorderitemid == _styleorderitemid1).Single();
                        context.styleorderitemdetails.DeleteOnSubmit(cust);
                        context.SubmitChanges();
                    }
                }
                MessageBox.Show("Delete Data Successfully", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                bind_buyerenquirylist();

            }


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
        private bool Validation_buyerstylename()
        {
            bool flag = false;

            try
            {

                if (txtstylename_master.Text.ToString().Trim() == "" || txtstylename_master.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required BuyerStylename!"); txtstylename_master.Focus();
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
        private bool Checkifexist_Stylename()
        {
            bool flag = false;

            try
            {
                BO_MASTERCHART objmaster = new BO_MASTERCHART();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                objmaster.Buyerstylename = txtstylename_master.Text.Trim();
                DataTable dt = new DataTable();
                dt = balmaster.CHECKGETSTYLENAMELIST("CHECKGETSTYLENAMELIST", objmaster);
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Stylename Already Exist !"); txtstylename_master.Focus();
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
        private void btnoperation_Click(object sender, EventArgs e)
        {
            if (Validation_buyerstylename().Equals(true))
            {
                if (Checkifexist_Stylename().Equals(true))
                {
                    BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                    BO_MASTERCHART objmaster = new BO_MASTERCHART();
                    objmaster.Buyerstylename = txtstylename_master.Text.Trim().ToUpper();

                    try
                    {
                        balmaster.insert_stylename("insert_stylename", objmaster);
                        MessageBox.Show("STYLENAME CREATE SUCCESSFULLY");
                        txtbuyerstylename.Text = ""; txtbuyerstylename.Focus();
                        bind_stylenamelist();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void bind_Productname()
        {
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            DataTable dt = new DataTable();
            dt = null;
            dt = balmaster.GETSTYLENAMELIST("GETPRODUCTNAMENAMELIST");
            if (dt.Rows.Count > 0)
            {
                ddlproductnamelist.DataSource = dt;
                ddlproductnamelist.DisplayMember = "productsubname";
                ddlproductnamelist.ValueMember = "productid";
            }
        }
        private void bind_stylenamelist()
        {
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            DataTable dt = new DataTable();
            dt = null;
            dt = balmaster.GETSTYLENAMELIST("GETSTYLENAMELIST");
            if (dt.Rows.Count > 0)
            {
                txtbuyerstylename.DataSource = dt;
                txtbuyerstylename.DisplayMember = "buyerstylename";
                txtbuyerstylename.ValueMember = "stylenameid";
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
                        bind_Productname();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }


        private void ddlitemref_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtitemnumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtitemname_TextChanged(object sender, EventArgs e)
        {
            //DataTable dt = new DataTable();
            //dt = null;
            //BAL_booking bal = new BAL_booking();
            //dt = bal.trimsitemnamesearch("trimsitemnamesearch", txtitemname.Text.Trim());
            //gvrowmaterial.Columns.Clear();

            //gvrowmaterial.DataSource = dt;
            //DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            //gvrowmaterial.Columns.Add(btn);
            //btn.HeaderText = "Add";
            //btn.Text = "ADD TO CART";
            //btn.Name = "ADDTOCART";
            //btn.UseColumnTextForButtonValue = true;
            //Common.gridcolor2(gvrowmaterial);
        }

        private void txtitemref_TextChanged(object sender, EventArgs e)
        {
            //DataTable dt = new DataTable();
            //dt = null;
            //gvrowmaterial.Columns.Clear(); BAL_booking bal = new BAL_booking();
            //dt = bal.trimsitemnamesearch("trimsrefearch", txtitemref.Text.Trim());

            //gvrowmaterial.DataSource = dt;
            //DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            //gvrowmaterial.Columns.Add(btn);
            //btn.HeaderText = "Add";
            //btn.Text = "ADD TO CART";
            //btn.Name = "ADDTOCART";
            //btn.UseColumnTextForButtonValue = true;
            //Common.gridcolor2(gvrowmaterial);
        }

        private void txtshadname_TextChanged(object sender, EventArgs e)
        {
            //DataTable dt = new DataTable();
            //dt = null;
            //gvrowmaterial.Columns.Clear(); BAL_booking bal = new BAL_booking();
            //dt = bal.trimsitemnamesearch("trimsshadearch", txtshadname.Text.Trim());

            //gvrowmaterial.DataSource = dt;
            //DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            //gvrowmaterial.Columns.Add(btn);
            //btn.HeaderText = "Add";
            //btn.Text = "ADD TO CART";
            //btn.Name = "ADDTOCART";
            //btn.UseColumnTextForButtonValue = true;
            //Common.gridcolor2(gvrowmaterial);
        }

        private void txtsizename_TextChanged(object sender, EventArgs e)
        {
            //DataTable dt = new DataTable();
            //dt = null;
            //gvrowmaterial.Columns.Clear(); BAL_booking bal = new BAL_booking();
            //dt = bal.trimsitemnamesearch("trimssizeearch", txtsizename.Text.Trim());



            //gvrowmaterial.DataSource = dt;

            //DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            //gvrowmaterial.Columns.Add(btn);
            //btn.HeaderText = "Add";
            //btn.Text = "ADD TO CART";
            //btn.Name = "ADDTOCART";
            //btn.UseColumnTextForButtonValue = true;
            //Common.gridcolor2(gvrowmaterial);
        }

        private void pnltrimspurchasemode_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlpcstokgs_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvrowmaterial_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //BAL_booking bal = new BAL_booking();
            ////ADD TO CART
            //App_Code.erpdbDataContext context = new erpdbDataContext();


            //if (e.ColumnIndex == gvrowmaterial.Columns["ADDTOCART"].Index && e.RowIndex >= 0)
            //{
            //    if (Validation_ROWMATERIAL().Equals(true))
            //    {

            //        Int32 _STYLEORDERITEMID = 0;
            //        foreach (DataGridViewRow rw in gvmerchbuyerenquirylist.Rows)
            //        {

            //            _STYLEORDERITEMID = Convert.ToInt32(gvmerchbuyerenquirylist.Rows[0].Cells["STYLEORDERITEMID"].Value.ToString());
            //        }
            //        Int32 _id = 0;
            //        Int32 _itemid = 0;
            //        string _itemname = string.Empty;
            //        string _UOM = string.Empty;
            //        decimal _BASEUOMPRICE = decimal.Zero;
            //        string _size = string.Empty;
            //        lblconversiontype.Text = "0";
            //        if (ddlcategoryname.SelectedValue.ToString().Trim() == "1")
            //        {
            //            _itemid = Convert.ToInt32(gvrowmaterial["ID", e.RowIndex].Value.ToString().Trim().ToString());
            //            _itemname = gvrowmaterial["itemname", e.RowIndex].Value.ToString().Trim().ToString();
            //            _size = gvrowmaterial["size", e.RowIndex].Value.ToString().Trim().ToString();
            //            if (ddluombyrowmaterial.Text.Trim() == "MTR")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim());
            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "YARD")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim());
            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "KGS")
            //            {
            //                //KGS TO MTR AND CALCULATE..:
            //                decimal _MTRRATE = decimal.Zero;

            //                txtadminfbpriceuom.Text = "MTR";
            //                if (TXTWIDTH_COSTING.Text.Trim().ToString() == "")
            //                { TXTWIDTH_COSTING.Text = "0"; }

            //                if (TXTWEIGTH_COSTING.Text.Trim().ToString() == "")
            //                { TXTWEIGTH_COSTING.Text = "0"; }


            //                decimal _kgsrat = decimal.Zero;
            //                decimal _width = decimal.Zero;
            //                decimal _gsm = decimal.Zero;

            //                _width = Convert.ToDecimal(TXTWIDTH_COSTING) / Convert.ToDecimal(100);

            //                _gsm = Convert.ToDecimal(TXTWEIGTH_COSTING) / 1000;

            //                _kgsrat = _width * _gsm;
            //                _kgsrat = Convert.ToDecimal(txtunitpricebyrowmaterial.Text) * _kgsrat;

            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_kgsrat);

            //            }

            //        }
            //        if (ddlcategoryname.SelectedValue.ToString().Trim() == "5")
            //        {
            //            _itemid = Convert.ToInt32(gvrowmaterial["ID", e.RowIndex].Value.ToString());
            //            _itemname = gvrowmaterial["itemname", e.RowIndex].Value.ToString();

            //            if (ddluombyrowmaterial.Text.Trim() == "MTR")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim());
            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "YARD")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim());
            //                //_BASEUOMPRICE = _BASEUOMPRICE / Convert.ToDecimal(0.9144);
            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "KGS")
            //            {
            //                decimal _MTRRATE = decimal.Zero;

            //                txtadminfbpriceuom.Text = "MTR";
            //                if (TXTWIDTH_COSTING.Text.Trim().ToString() == "")
            //                { TXTWIDTH_COSTING.Text = "0"; }

            //                if (TXTWEIGTH_COSTING.Text.Trim().ToString() == "")
            //                { TXTWEIGTH_COSTING.Text = "0"; }


            //                decimal _kgsrat = decimal.Zero;
            //                decimal _width = decimal.Zero;
            //                decimal _gsm = decimal.Zero;

            //                _width = Convert.ToDecimal(TXTWIDTH_COSTING.Text) / Convert.ToDecimal(100);

            //                _gsm = Convert.ToDecimal(TXTWEIGTH_COSTING.Text) / 1000;

            //                _kgsrat = _width * _gsm;
            //                _kgsrat = Convert.ToDecimal(txtunitpricebyrowmaterial.Text) * _kgsrat;

            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_kgsrat);

            //            }
            //        }
            //        if (ddlcategoryname.SelectedValue.ToString().Trim() == "2")
            //        {
            //            _id = Convert.ToInt32(gvrowmaterial[0, e.RowIndex].Value.ToString());
            //            _itemname = gvrowmaterial[1, e.RowIndex].Value.ToString();
            //            //_itemid = Convert.ToInt32(gvrowmaterial["ITEM ID", e.RowIndex].Value.ToString());
            //            _itemid = Convert.ToInt32(gvrowmaterial["ID", e.RowIndex].Value.ToString());
            //            _size = gvrowmaterial["size", e.RowIndex].Value.ToString().Trim().ToString();

            //            if (ddluombyrowmaterial.Text.Trim() == "PCS")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim());
            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "CONES")
            //            {
            //                //40/2 (5000 /consuption) * unitprice
            //                //20/2 (3000/ consuption) * unitprice
            //                decimal _ttqty = decimal.Zero;

            //                if (_size.Trim().ToString() == "40/2")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) / Convert.ToDecimal(5000.00);
            //                }
            //                else if (_size.Trim().ToString() == "20/2")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) / Convert.ToDecimal(3000.00);
            //                }
            //                else if (_size.Trim().ToString() == "20/4")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) / Convert.ToDecimal(2000.00);
            //                }
            //                else if (_size.Trim().ToString() == "TKT-120")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) / Convert.ToDecimal(3000.00);
            //                }
            //                else if (_size.Trim().ToString() == "TEX18")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) / Convert.ToDecimal(5000.00);
            //                }
            //                else if (_size.Trim().ToString() == "TEX-18")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) / Convert.ToDecimal(5000.00);
            //                }

            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) * Convert.ToDecimal(_ttqty);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "DOZEN")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(12);
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "SET")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) * Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim());
            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "COIL")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(35);
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "GRS")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(144);
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "CRTN")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(txtconsuption_rowmaterial.Text);
            //                //_BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "KGS")
            //            {
            //                //kgs to mtr conversion
            //                lblconversiontype.Text = "1 KGS = HOW MANY PCS ?";
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(txtconvertintokgs.Text);
            //                //_BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }

            //            else if (ddluombyrowmaterial.Text.Trim() == "ROLLS")
            //            {
            //                //nof yard need to mentio (txtconvertintokgs.Text)
            //                lblconversiontype.Text = "ENTER NO OF YARD:";
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(txtconvertintokgs.Text);
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "PACK")
            //            {
            //                //noof pcs need to mentio (txtconvertintokgs.Text)
            //                lblconversiontype.Text = "ENTER NO OF PCS:";
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(txtconvertintokgs.Text);
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }

            //            else if (ddluombyrowmaterial.Text.Trim() == "BOX")
            //            {
            //                //noof pcs need to mentio (txtconvertintokgs.Text)
            //                lblconversiontype.Text = "ENTER NO OF PCS:";
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(txtconvertintokgs.Text);
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "MTR")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim());
            //            }

            //        }
            //        if (ddlcategoryname.SelectedValue.ToString().Trim() == "3")
            //        {
            //            _id = Convert.ToInt32(gvrowmaterial[0, e.RowIndex].Value.ToString());
            //            _itemname = gvrowmaterial[1, e.RowIndex].Value.ToString();
            //            //_itemid = Convert.ToInt32(gvrowmaterial["ITEM ID", e.RowIndex].Value.ToString());
            //            _itemid = Convert.ToInt32(gvrowmaterial["ID", e.RowIndex].Value.ToString());

            //            if (ddluombyrowmaterial.Text.Trim() == "PCS")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim());
            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "CONES")
            //            {
            //                decimal _ttqty = decimal.Zero;

            //                if (_size.Trim().ToString() == "40/2")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) / Convert.ToDecimal(5000.00);
            //                }
            //                else if (_size.Trim().ToString() == "20/2")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) / Convert.ToDecimal(3000.00);
            //                }
            //                else if (_size.Trim().ToString() == "20/4")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) / Convert.ToDecimal(2000.00);
            //                }
            //                else if (_size.Trim().ToString() == "TKT-120")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) / Convert.ToDecimal(3000.00);
            //                }
            //                else if (_size.Trim().ToString() == "TEX18")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) / Convert.ToDecimal(5000.00);
            //                }
            //                else if (_size.Trim().ToString() == "TEX-18")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) / Convert.ToDecimal(5000.00);
            //                }

            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) * Convert.ToDecimal(_ttqty);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "DOZEN")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(12);
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "SET")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) * Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim());
            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "COIL")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(35);
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "GRS")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(144);
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "CRTN")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(txtconsuption_rowmaterial.Text);
            //                //_BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "KGS")
            //            {
            //                //kgs to mtr conversion
            //                lblconversiontype.Text = "1 KGS = HOW MANY PCS ?";
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(txtconvertintokgs.Text);
            //                //_BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }

            //            else if (ddluombyrowmaterial.Text.Trim() == "ROLLS")
            //            {
            //                //nof yard need to mentio (txtconvertintokgs.Text)
            //                lblconversiontype.Text = "ENTER NO OF YARD:";
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(txtconvertintokgs.Text);
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "PACK")
            //            {
            //                //noof pcs need to mentio (txtconvertintokgs.Text)
            //                lblconversiontype.Text = "ENTER NO OF PCS:";
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(txtconvertintokgs.Text);
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }

            //            else if (ddluombyrowmaterial.Text.Trim() == "BOX")
            //            {
            //                //noof pcs need to mentio (txtconvertintokgs.Text)
            //                lblconversiontype.Text = "ENTER NO OF PCS:";
            //                _BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) / Convert.ToDecimal(txtconvertintokgs.Text);
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddluombyrowmaterial.Text.Trim() == "MTR")
            //            {
            //                _BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim());
            //            }
            //        }
            //        decimal _ttlamt = decimal.Round(18, 2);
            //        decimal _ttlamt1 = decimal.Round(18, 2);

            //        decimal _conversionvalue = decimal.Round(18, 6);


            //        //_ttlamt = Convert.ToDecimal(rw.Cells["orderqty"].Value.ToString()) * Convert.ToDecimal(_BASEUOMPRICE);
            //        _conversionvalue = _BASEUOMPRICE;
            //        //_ttlamt1 = _ttlamt;


            //        if (ddlcurrencybyrowmaterial.Text.Trim().ToUpper() != "USD")
            //        {
            //            _conversionvalue = decimal.Round(18, 6);
            //            _ttlamt1 = decimal.Round(18, 6);

            //            _conversionvalue = Common.Get_currencyconversion_fabric(ddlcurrencybyrowmaterial.Text.Trim().ToUpper());
            //            _conversionvalue = _conversionvalue * Convert.ToDecimal(_BASEUOMPRICE);

            //            //_ttlamt1 = _conversionvalue * Convert.ToDecimal(rw.Cells["orderqty"].Value.ToString());

            //        }
            //        App_Code.trimcostingdetail tc = new trimcostingdetail()
            //        {
            //            buyerenquiryid = Convert.ToInt32(txtsearchbuyerenquiryno.Text),
            //            datetime = DateTime.Now,
            //            isactive = true,
            //            itemid = _itemid,
            //            itemname = _itemname.Trim().ToUpper(),
            //            regid = Common.UserID,
            //            status = "OPEN",
            //            trimscategoryid = Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()),
            //            trimssubcategoryid = _id,
            //            consuption = txtconsuption_rowmaterial.Text.Trim(),
            //            currencyid = Convert.ToInt32(ddlcurrencybyrowmaterial.SelectedValue.ToString()),
            //            unitprice = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()),
            //            styleorderitemid = _STYLEORDERITEMID,
            //            totalamt = _ttlamt,
            //            usdunitprice = _conversionvalue,
            //            totalusdamt = _ttlamt1,
            //            baseuom = ddluombyrowmaterial.Text.Trim(),
            //            totalrequiredqty = decimal.Zero,
            //            uom = ddluombyrowmaterial.Text.Trim(),

            //        };

            //        context.trimcostingdetails.InsertOnSubmit(tc);
            //        context.SubmitChanges();
            //        MessageBox.Show("Data Enter Successfully");
            //    }
            //    //}
            //    //}

            //}
            //cossheetdetails_TABLEFORMATE(Convert.ToInt32(txtsearchbuyerenquiryno.Text));
        }
        private void bind_currencyname()
        {
            //currencydetails
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var query1 = (from x in context.currencydetails
                          select new
                          {
                              x.currencyid,
                              x.currencyname,
                          }).ToList();


            //ddlcurrency_admin.DataSource = query1;
            //ddlcurrency_admin.DisplayMember = "currencyname";
            //ddlcurrency_admin.ValueMember = "currencyid";


            ddlcurren_merch.DataSource = query1;
            ddlcurren_merch.DisplayMember = "currencyname";
            ddlcurren_merch.ValueMember = "currencyid";

            ddlfcy_cmvalue_costing_currenty.DataSource = query1;
            ddlfcy_cmvalue_costing_currenty.DisplayMember = "currencyname";
            ddlfcy_cmvalue_costing_currenty.ValueMember = "currencyid";


        }

        private void gvrowmaterial_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            //if (gvrowmaterial.IsCurrentCellDirty)
            //{
            //    gvrowmaterial.CommitEdit(DataGridViewDataErrorContexts.Commit);
            //}
        }

        private void gvrowmaterial_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        private void bind_FABRICITEMLIST(Int32 p)
        {

            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.PackingSummary("bindcategoryname_new", p);

            //if (dt.Rows.Count > 0)
            //{
            //    gvrowmaterial.Columns.Clear();

            //    gvrowmaterial.DataSource = dt;
            //    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            //    gvrowmaterial.Columns.Add(btn);
            //    btn.HeaderText = "Add";
            //    btn.Text = "ADD TO CART";
            //    btn.Name = "ADDTOCART";
            //    btn.UseColumnTextForButtonValue = true;
            //    Common.gridcolor2(gvrowmaterial);


            //}

        }
        private void BIND_subcategoryname_joborder(Int32 p)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.PackingSummary("bindcategoryname_new", p);
            //if (dt.Rows.Count > 0)
            //{
            //    gvrowmaterial.Columns.Clear();

            //    gvrowmaterial.DataSource = dt;
            //    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            //    gvrowmaterial.Columns.Add(btn);
            //    btn.HeaderText = "Add";
            //    btn.Text = "ADD TO CART";
            //    btn.Name = "ADDTOCART";
            //    btn.UseColumnTextForButtonValue = true;
            //    Common.gridcolor2(gvrowmaterial);


            //}

        }
        private void ddlcategoryname_SelectedValueChanged(object sender, EventArgs e)
        {

            //txtitemnumber.Enabled = true;
            //txtshadname.Enabled = true; txtsizename.Enabled = true; txtitemref.Enabled = true;

            //gvrowmaterial.DataSource = null;
            //gvrowmaterial.Columns.Clear();

            //if (ddlcategoryname.SelectedValue.ToString() == "1")
            //{
            //    bind_FABRICITEMLIST(1);
            //    txtitemnumber.Enabled = false;
            //    txtshadname.Enabled = false; txtsizename.Enabled = false; txtitemref.Enabled = false;
            //}
            //else if (ddlcategoryname.SelectedValue.ToString() == "5")
            //{
            //    BIND_subcategoryname_joborder(5);

            //    txtitemnumber.Enabled = false;
            //    txtshadname.Enabled = false; txtsizename.Enabled = false; txtitemref.Enabled = false;
            //}
            //else if (ddlcategoryname.SelectedValue.ToString() == "2")
            //{
            //    BIND_subcategoryname_joborder(2);


            //}
            //else if (ddlcategoryname.SelectedValue.ToString() == "3")
            //{
            //    BIND_subcategoryname_joborder(3);


            //}
        }

        private void gvorderchart_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvorderchart.IsCurrentCellDirty)
            {
                gvorderchart.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void GBFABRIC_Enter(object sender, EventArgs e)
        {

        }

        private void btndeletebycossheet_Click(object sender, EventArgs e)
        {

        }
        public void DELETECSTSHEETBYID()
        {
            erpdbDataContext context = new erpdbDataContext();
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want DELETE SELECTED ROW'S RECORD FROM COST SHEET. ?", "DELETE RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (gvcostsheetview.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvcostsheetview.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvcostsheetview.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(gvcostsheetview.Rows[selectedIndex].Cells["ID"].Value.ToString());
                        BAL_MASTERCHART BAL = new BAL_MASTERCHART();
                        DataTable dt = new DataTable();
                        dt = BAL.deletefrombomlistbybomitemid("deletefrombomlistbybomitemid", rowID);

                    }
                    MessageBox.Show("selected row deleted from bom list");
                    cossheetdetails(Convert.ToInt32(txtsearchbuyerenquiryno.Text));
                }
            }
        }
        private void pnladmin_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TXTWIDTH_TextChanged(object sender, EventArgs e)
        {
            convertkgrateprice(TXTWIDTH.Text.Trim(), TXTWEIGHT.Text.Trim());
        }
        public decimal convertkgrateprice(string width, string weight)
        {
            txtadminfbpriceuom.Text = "MTR";
            if (width.Trim().ToString() == "")
            { width = "0"; }

            if (weight.Trim().ToString() == "")
            { weight = "0"; }

            if (txtkgrate.Text.Trim().ToString() == "")
            { txtkgrate.Text = "0"; }

            decimal _kgsrat = decimal.Zero;
            decimal _width = decimal.Zero;
            decimal _gsm = decimal.Zero;

            _width = Convert.ToDecimal(width) / Convert.ToDecimal(100);

            _gsm = Convert.ToDecimal(weight) / 1000;

            _kgsrat = _width * _gsm;
            _kgsrat = Convert.ToDecimal(txtkgrate.Text) * _kgsrat;
            txtadminfbprice.Text = _kgsrat.ToString();
            return _kgsrat;

        }

        public decimal convertkgrateprice1(string width, string weight)
        {
            textBox8.Text = "MTR";
            if (width.Trim().ToString() == "")
            { width = "0"; }

            if (weight.Trim().ToString() == "")
            { weight = "0"; }

            if (TXTKGRATE_MULTIPLE.Text.Trim().ToString() == "")
            { TXTKGRATE_MULTIPLE.Text = "0"; }

            decimal _kgsrat = decimal.Zero;
            decimal _width = decimal.Zero;
            decimal _gsm = decimal.Zero;

            _width = Convert.ToDecimal(width) / Convert.ToDecimal(100);

            _gsm = Convert.ToDecimal(weight) / 1000;

            _kgsrat = _width * _gsm;
            _kgsrat = Convert.ToDecimal(TXTKGRATE_MULTIPLE.Text) * _kgsrat;
            TXTFBPRICE_MULTIPLE.Text = _kgsrat.ToString();
            return _kgsrat;

        }
        private void TXTWEIGHT_TextChanged(object sender, EventArgs e)
        {
            convertkgrateprice(TXTWIDTH.Text.Trim(), TXTWEIGHT.Text.Trim());
        }

        private void txtkgrate_TextChanged(object sender, EventArgs e)
        {
            convertkgrateprice(TXTWIDTH.Text.Trim(), TXTWEIGHT.Text.Trim());
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label71_Click(object sender, EventArgs e)
        {

        }

        private void chkmerch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmerch.Checked == true)
            {
                ddlmerchname.Enabled = true;

            }
            else if (chkmerch.Checked == false)
            {
                ddlmerchname.Enabled = false;
                BIND_ENQLIST();
            }
        }

        private void ddlmerchname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chkmerch.Checked == true)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.open_buyen_SEARCHbyusername("open_buyen_SEARCHbyusername", ddlmerchname.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    GVBUYENQUIRYLIST.DataSource = dt;
                    Common.gridcolor2(GVBUYENQUIRYLIST);

                }
            }

        }

        private void ddlcategoryname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void gvcostsheetview_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvcostingview_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button14_Click_1(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                cmbenquirymaster.Enabled = true;

            }
            else if (checkBox1.Checked == false)
            {
                cmbenquirymaster.Enabled = false;
                BIND_ENQLIST();
            }
        }

        private void cmbenquirymaster_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.open_buyen_SEARCHbyusername("open_buyen_SEARCHbyenquirytype", cmbenquirymaster.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    GVBUYENQUIRYLIST.DataSource = dt;
                    Common.gridcolor2(GVBUYENQUIRYLIST);

                }
            }
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label78_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label46_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtadminbuyerenquiry_TextChanged(object sender, EventArgs e)
        {

        }

        private void TBADMINSECTION_Click(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            //BAL_booking bal = new BAL_booking();
            ////ADD TO CART
            //App_Code.erpdbDataContext context = new erpdbDataContext();


            ////if (e.ColumnIndex == gvrowmaterial.Columns["ADDTOCART"].Index && e.RowIndex >= 0)
            //{
            //    if (Validation_ROWMATERIAL_admin().Equals(true))
            //    {

            //        Int32 _STYLEORDERITEMID = 0;
            //        foreach (DataGridViewRow rw in gvadminlbuyerenquirybyaccept.Rows)
            //        {

            //            _STYLEORDERITEMID = Convert.ToInt32(gvadminlbuyerenquirybyaccept.Rows[0].Cells["STYLEORDERITEMID"].Value.ToString());
            //        }
            //        Int32 _id_admin = 0;
            //        Int32 _itemid_admin = 0;
            //        string _itemname_admin = string.Empty;
            //        string _UOM = string.Empty;
            //        decimal _BASEUOMPRICE_admin = decimal.Zero;
            //        string _size_admin = string.Empty;
            //        //lblconversiontype.Text = "0";
            //        if (ddlcategory_admin.SelectedValue.ToString().Trim() == "1")
            //        {
            //            DataTable dt = new DataTable();
            //            bal = new BAL_booking();
            //            dt = new DataTable();
            //            dt = null;
            //            dt = bal.getitemidbyallitemlist1("getitemidbyallitemlist1", ddlitemname_admin.Text.Trim(), ddlitemref_admin.Text.Trim().ToUpper(), txtshaderef_admin.Text.Trim().ToUpper(), txtsize_admin.Text.Trim());
            //            if (dt.Rows.Count > 0)
            //            {
            //                //txtitemnumber.Text = dt.Rows[0][0].ToString();
            //                _itemid_admin = Convert.ToInt32(dt.Rows[0][0].ToString());
            //            }
            //            else { _itemname_admin = "0"; }


            //            _itemname_admin = ddlitemname_admin.Text.Trim().ToUpper();
            //            _size_admin = txtsize_admin.Text.Trim().ToUpper();
            //            if (ddlunitinqty_admin.Text.Trim() == "MTR")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(txtunitprice_admin.Text.Trim());
            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "YARD")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(txtunitprice_admin.Text.Trim());
            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "KGS")
            //            {
            //                //KGS TO MTR AND CALCULATE..:
            //                decimal _MTRRATE = decimal.Zero;

            //                //txtadminfbpriceuom.Text = "MTR";
            //                if (txtwidth_admin.Text.Trim().ToString() == "")
            //                { txtwidth_admin.Text = "0"; }

            //                if (txtweight_admin.Text.Trim().ToString() == "")
            //                { txtweight_admin.Text = "0"; }


            //                decimal _kgsrat = decimal.Zero;
            //                decimal _width = decimal.Zero;
            //                decimal _gsm = decimal.Zero;

            //                _width = Convert.ToDecimal(txtwidth_admin) / Convert.ToDecimal(100);

            //                _gsm = Convert.ToDecimal(txtweight_admin) / 1000;

            //                _kgsrat = _width * _gsm;
            //                _kgsrat = Convert.ToDecimal(txtunitprice_admin.Text) * _kgsrat;

            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_kgsrat);

            //            }

            //        }
            //        if (ddlcategory_admin.SelectedValue.ToString().Trim() == "5")
            //        {
            //            bal = new BAL_booking();
            //            DataTable dt = new DataTable();
            //            dt = null;
            //            dt = bal.getitemidbyallitemlist1("getitemidbyallitemlist1", ddlitemname_admin.Text.Trim(), ddlitemref_admin.Text.Trim().ToUpper(), txtshaderef_admin.Text.Trim().ToUpper(), txtsize_admin.Text.Trim());
            //            if (dt.Rows.Count > 0)
            //            {
            //                //txtitemnumber.Text = dt.Rows[0][0].ToString();
            //                _itemid_admin = Convert.ToInt32(dt.Rows[0][0].ToString());
            //            }
            //            else { _itemname_admin = "0"; }

            //            //_itemname_admin = ddlitemname_admin.Text.Trim().ToUpper();

            //            if (ddlunitinqty_admin.Text.Trim() == "MTR")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(txtunitprice_admin.Text.Trim());
            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "YARD")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(txtunitprice_admin.Text.Trim());
            //                //_BASEUOMPRICE = _BASEUOMPRICE / Convert.ToDecimal(0.9144);
            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "KGS")
            //            {
            //                decimal _MTRRATE = decimal.Zero;

            //                txtadminfbpriceuom.Text = "MTR";
            //                if (txtwidth_admin.Text.Trim().ToString() == "")
            //                { txtwidth_admin.Text = "0"; }

            //                if (txtweight_admin.Text.Trim().ToString() == "")
            //                { txtweight_admin.Text = "0"; }


            //                decimal _kgsrat = decimal.Zero;
            //                decimal _width = decimal.Zero;
            //                decimal _gsm = decimal.Zero;

            //                _width = Convert.ToDecimal(txtwidth_admin.Text) / Convert.ToDecimal(100);

            //                _gsm = Convert.ToDecimal(txtweight_admin.Text) / 1000;

            //                _kgsrat = _width * _gsm;
            //                _kgsrat = Convert.ToDecimal(txtunitprice_admin.Text) * _kgsrat;

            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_kgsrat);

            //            }
            //        }
            //        if (ddlcategory_admin.SelectedValue.ToString().Trim() == "2")
            //        {
            //            bal = new BAL_booking();
            //            DataTable dt = new DataTable();
            //            dt = null;
            //            dt = bal.getitemidbyallitemlist1("getitemidbyallitemlist1", ddlitemname_admin.Text.Trim(), ddlitemref_admin.Text.Trim().ToUpper(), txtshaderef_admin.Text.Trim().ToUpper(), txtsize_admin.Text.Trim());
            //            if (dt.Rows.Count > 0)
            //            {
            //                //txtitemnumber.Text = dt.Rows[0][0].ToString();
            //                _itemid_admin = Convert.ToInt32(dt.Rows[0][0].ToString());
            //            }
            //            else { _itemname_admin = "0"; }
            //            //_itemid = Convert.ToInt32(gvrowmaterial["ITEM ID", e.RowIndex].Value.ToString());
            //            //_itemid = Convert.ToInt32(gvrowmaterial["ID", e.RowIndex].Value.ToString());
            //            _size_admin = txtsize_admin.Text.Trim().ToUpper();

            //            if (ddlunitinqty_admin.Text.Trim() == "PCS")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(txtunitprice_admin.Text.Trim());
            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "CONES")
            //            {
            //                //40/2 (5000 /consuption) * unitprice
            //                //20/2 (3000/ consuption) * unitprice
            //                decimal _ttqty = decimal.Zero;

            //                if (_size_admin.Trim().ToString() == "40/2")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(5000.00);
            //                }
            //                else if (_size_admin.Trim().ToString() == "20/2")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(3000.00);
            //                }
            //                else if (_size_admin.Trim().ToString() == "20/4")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(2000.00);
            //                }
            //                else if (_size_admin.Trim().ToString() == "TKT-120")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(3000.00);
            //                }
            //                else if (_size_admin.Trim().ToString() == "TEX18")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(5000.00);
            //                }
            //                else if (_size_admin.Trim().ToString() == "TEX-18")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(5000.00);
            //                }

            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_ttqty);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "DOZEN")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(12);
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE_admin);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "SET")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) * Convert.ToDecimal(txtconsuption_admin.Text.Trim());
            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "COIL")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(35);
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE_admin);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "GRS")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(144);
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE_admin);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "CRTN")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(txtconsuption_admin.Text);
            //                //_BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "KGS")
            //            {
            //                //kgs to mtr conversion
            //                lblconversiontype.Text = "1 KGS = HOW MANY PCS ?";
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(convervalue_admin.Text);
            //                //_BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }

            //            else if (ddlunitinqty_admin.Text.Trim() == "ROLLS")
            //            {
            //                //nof yard need to mentio (txtconvertintokgs.Text)
            //                lblconversiontype.Text = "ENTER NO OF YARD:";
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(convervalue_admin.Text);
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE_admin);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "PACK")
            //            {
            //                //noof pcs need to mentio (txtconvertintokgs.Text)
            //                lblconversiontype.Text = "ENTER NO OF PCS:";
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(convervalue_admin.Text);
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE_admin);

            //            }

            //            else if (ddlunitinqty_admin.Text.Trim() == "BOX")
            //            {
            //                //noof pcs need to mentio (txtconvertintokgs.Text)
            //                lblconversiontype.Text = "ENTER NO OF PCS:";
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(convervalue_admin.Text);
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE_admin);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "MTR")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(txtunitprice_admin.Text.Trim());
            //            }

            //        }
            //        if (ddlcategoryname.SelectedValue.ToString().Trim() == "3")
            //        {
            //            bal = new BAL_booking();
            //            DataTable dt = new DataTable();
            //            dt = null;
            //            dt = bal.getitemidbyallitemlist1("getitemidbyallitemlist1", ddlitemname_admin.Text.Trim(), ddlitemref_admin.Text.Trim().ToUpper(), txtshaderef_admin.Text.Trim().ToUpper(), txtsize_admin.Text.Trim());
            //            if (dt.Rows.Count > 0)
            //            {
            //                //txtitemnumber.Text = dt.Rows[0][0].ToString();
            //                _itemid_admin = Convert.ToInt32(dt.Rows[0][0].ToString());
            //            }
            //            else { _itemname_admin = "0"; }

            //            //_itemname_admin = ddlitemname_admin.Text.Trim().ToUpper();
            //            //_itemid = Convert.ToInt32(gvrowmaterial["ITEM ID", e.RowIndex].Value.ToString());
            //            //_itemid = Convert.ToInt32(gvrowmaterial["ID", e.RowIndex].Value.ToString());
            //            _size_admin = txtsize_admin.Text.Trim().ToUpper();

            //            if (ddlunitinqty_admin.Text.Trim() == "PCS")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(txtunitprice_admin.Text.Trim());
            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "CONES")
            //            {
            //                //40/2 (5000 /consuption) * unitprice
            //                //20/2 (3000/ consuption) * unitprice
            //                decimal _ttqty = decimal.Zero;

            //                if (_size_admin.Trim().ToString() == "40/2")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) / Convert.ToDecimal(5000.00);
            //                }
            //                else if (_size_admin.Trim().ToString() == "20/2")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) / Convert.ToDecimal(3000.00);
            //                }
            //                else if (_size_admin.Trim().ToString() == "20/4")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) / Convert.ToDecimal(2000.00);
            //                }
            //                else if (_size_admin.Trim().ToString() == "TKT-120")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) / Convert.ToDecimal(3000.00);
            //                }
            //                else if (_size_admin.Trim().ToString() == "TEX18")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) / Convert.ToDecimal(5000.00);
            //                }
            //                else if (_size_admin.Trim().ToString() == "TEX-18")
            //                {
            //                    _ttqty = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) / Convert.ToDecimal(5000.00);
            //                }

            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) * Convert.ToDecimal(_ttqty);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "DOZEN")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(12);
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE_admin);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "SET")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) * Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim());
            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "COIL")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(35);
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE_admin);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "GRS")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(144);
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE_admin);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "CRTN")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(txtconsuption_admin.Text);
            //                //_BASEUOMPRICE = Convert.ToDecimal(txtunitpricebyrowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "KGS")
            //            {
            //                //kgs to mtr conversion
            //                lblconversiontype.Text = "1 KGS = HOW MANY PCS ?";
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(convervalue_admin.Text);
            //                //_BASEUOMPRICE = Convert.ToDecimal(txtconsuption_rowmaterial.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE);

            //            }

            //            else if (ddlunitinqty_admin.Text.Trim() == "ROLLS")
            //            {
            //                //nof yard need to mentio (txtconvertintokgs.Text)
            //                lblconversiontype.Text = "ENTER NO OF YARD:";
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(convervalue_admin.Text);
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE_admin);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "PACK")
            //            {
            //                //noof pcs need to mentio (txtconvertintokgs.Text)
            //                lblconversiontype.Text = "ENTER NO OF PCS:";
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(convervalue_admin.Text);
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE_admin);

            //            }

            //            else if (ddlunitinqty_admin.Text.Trim() == "BOX")
            //            {
            //                //noof pcs need to mentio (txtconvertintokgs.Text)
            //                lblconversiontype.Text = "ENTER NO OF PCS:";
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtunitprice_admin.Text.Trim()) / Convert.ToDecimal(convervalue_admin.Text);
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(_BASEUOMPRICE_admin);

            //            }
            //            else if (ddlunitinqty_admin.Text.Trim() == "MTR")
            //            {
            //                _BASEUOMPRICE_admin = Convert.ToDecimal(txtconsuption_admin.Text.Trim()) * Convert.ToDecimal(txtunitprice_admin.Text.Trim());
            //            }


            //        }
            //        decimal _ttlamt = decimal.Round(18, 2);
            //        decimal _ttlamt1 = decimal.Round(18, 2);

            //        decimal _conversionvalue = decimal.Round(18, 6);


            //        //_ttlamt = Convert.ToDecimal(rw.Cells["orderqty"].Value.ToString()) * Convert.ToDecimal(_BASEUOMPRICE);
            //        _conversionvalue = _BASEUOMPRICE_admin;
            //        //_ttlamt1 = _ttlamt;


            //        if (ddlcurrency_admin.Text.Trim().ToUpper() != "USD")
            //        {
            //            _conversionvalue = decimal.Round(18, 6);
            //            _ttlamt1 = decimal.Round(18, 6);

            //            _conversionvalue = Common.Get_currencyconversion_fabric(ddlcurrency_admin.Text.Trim().ToUpper());
            //            _conversionvalue = _conversionvalue * Convert.ToDecimal(_BASEUOMPRICE_admin);

            //            //_ttlamt1 = _conversionvalue * Convert.ToDecimal(rw.Cells["orderqty"].Value.ToString());

            //        }
            //        App_Code.trimcostingdetail tc = new trimcostingdetail()
            //        {
            //            buyerenquiryid = Convert.ToInt32(txtadminbuyerenquiry.Text),
            //            datetime = DateTime.Now,
            //            isactive = true,
            //            itemid = _itemid_admin,
            //            itemname = ddlitemname_admin.Text.Trim().ToUpper(),
            //            regid = Common.UserID,
            //            status = "OPEN",
            //            trimscategoryid = Convert.ToInt32(ddlcategory_admin.SelectedValue.ToString()),
            //            trimssubcategoryid = _id_admin,
            //            consuption = txtconsuption_admin.Text.Trim(),
            //            currencyid = Convert.ToInt32(ddlcurrency_admin.SelectedValue.ToString()),
            //            unitprice = Convert.ToDecimal(txtunitprice_admin.Text.Trim()),
            //            styleorderitemid = _STYLEORDERITEMID,
            //            totalamt = _ttlamt,
            //            usdunitprice = _conversionvalue,
            //            totalusdamt = _ttlamt1,
            //            baseuom = ddlunitinqty_admin.Text.Trim(),
            //            totalrequiredqty = decimal.Zero,
            //            uom = ddlunitinqty_admin.Text.Trim(),
            //            DESCRIPTION = ddlitemref_admin.Text + "/" + txtshaderef_admin.Text.Trim() + "/" + txtsize_admin.Text.Trim(),
            //            convertitemvalue = txtconvertvalue.Text.Trim(),

            //        };

            //        context.trimcostingdetails.InsertOnSubmit(tc);
            //        context.SubmitChanges();
            //        MessageBox.Show("Data Enter Successfully");
            //    }
            //}
            //cossheetdetails_TABLEFORMATE_admin(Convert.ToInt32(txtadminbuyerenquiry.Text));
        }

        private void ddlcurrencybyrowmaterial_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void TXTWIDTH_COSTING_TextChanged(object sender, EventArgs e)
        {

        }

        private void ddluombyrowmaterial_SelectedIndexChanged(object sender, EventArgs e)
        {
            //lblconversiontype.Text = "0";


            //if (ddlcategoryname.SelectedValue.ToString().Trim() == "2")
            //{
            //    if (ddluombyrowmaterial.Text.Trim() == "KGS")
            //    {
            //        //kgs to mtr conversion
            //        lblconversiontype.Text = "1 KGS = HOW MANY PCS ?";
            //    }

            //    else if (ddluombyrowmaterial.Text.Trim() == "ROLLS")
            //    {
            //        //nof yard need to mentio (txtconvertintokgs.Text)
            //        lblconversiontype.Text = "ENTER NO OF YARD:";
            //    }
            //    else if (ddluombyrowmaterial.Text.Trim() == "PACK")
            //    {
            //        //noof pcs need to mentio (txtconvertintokgs.Text)
            //        lblconversiontype.Text = "ENTER NO OF PCS:";
            //    }
            //    else if (ddluombyrowmaterial.Text.Trim() == "BOX")
            //    {
            //        //noof pcs need to mentio (txtconvertintokgs.Text)
            //        lblconversiontype.Text = "ENTER NO OF PCS:";
            //    }

            //}
            //if (ddlcategoryname.SelectedValue.ToString().Trim() == "3")
            //{
            //    if (ddluombyrowmaterial.Text.Trim() == "KGS")
            //    {
            //        //kgs to mtr conversion
            //        lblconversiontype.Text = "1 KGS = HOW MANY PCS ?";
            //    }

            //    else if (ddluombyrowmaterial.Text.Trim() == "ROLLS")
            //    {
            //        //nof yard need to mentio (txtconvertintokgs.Text)
            //        lblconversiontype.Text = "ENTER NO OF YARD:";
            //    }
            //    else if (ddluombyrowmaterial.Text.Trim() == "PACK")
            //    {
            //        //noof pcs need to mentio (txtconvertintokgs.Text)
            //        lblconversiontype.Text = "ENTER NO OF PCS:";
            //    }

            //    else if (ddluombyrowmaterial.Text.Trim() == "BOX")
            //    {
            //        //noof pcs need to mentio (txtconvertintokgs.Text)
            //        lblconversiontype.Text = "ENTER NO OF PCS:";
            //    }

            //}
        }

        private void ddlcategory_admin_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (ddlcategory_admin.SelectedValue.ToString() == "1")
            //{
            //    bind_FABRICITEMLIST_admin();
            //    ddlitemref_admin.Text = "-";
            //    txtshaderef_admin.Text = "-";
            //    txtsize_admin.Text = "-";
            //}
            //else if (ddlcategory_admin.SelectedValue.ToString() == "5")
            //{
            //    BIND_subcategoryname_joborder_admin(5);
            //}
            //else
            //{
            //    BIND_subcategoryname1_admin();
            //}
        }

        private void BIND_subcategoryname1_admin()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.SUMMARYREPORT("bindcategoryname");
            //if (dt.Rows.Count > 0)
            //{
            //    ddlitemname_admin.DataSource = dt;
            //    ddlitemname_admin.DisplayMember = "ITEMNAME";
            //    ddlitemname_admin.ValueMember = "ITEMNAME";
            //}
        }

        private void BIND_subcategoryname_joborder_admin(int p)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.Getsubcategorynamebyid("bindcategoryname", p);
            //if (dt.Rows.Count > 0)
            //{

            //    ddlitemname_admin.DataSource = dt;
            //    ddlitemname_admin.DisplayMember = "subcategoryname";
            //    ddlitemname_admin.ValueMember = "trimssubcategoryid";

            //}
        }

        private void bind_FABRICITEMLIST_admin()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.GETALL("bindcategoryname");
            //if (dt.Rows.Count > 0)
            //{

            //    ddlitemname_admin.DataSource = dt;
            //    ddlitemname_admin.DisplayMember = "subcategoryname";
            //    ddlitemname_admin.ValueMember = "trimssubcategoryid";

            //}
        }

        private void ddlitemname_admin_SelectedValueChanged(object sender, EventArgs e)
        {
            ////if (ddlitemname_admin.SelectedValue.ToString() != "System.Data.DataRowView" || ddlitemname_admin.SelectedValue != null)
            //{
            //    BIND_ref(ddlitemname_admin.Text.Trim());
            //}
        }
        private void BIND_ref(string _itemname)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.SUMMARYREPORT_waist("binditemrefbycategoryname", _itemname.ToUpper());
            //if (dt.Rows.Count > 0)
            //{
            //    ddlitemref.DataSource = dt;
            //    ddlitemref.DisplayMember = "REF";
            //    ddlitemref.ValueMember = "REF";
            //}

        }
        private void BIND_shad(string _itemname, string _ref)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.SUMMARYREPORT("bindSHADrefbycategoryname", _itemname.Trim().ToUpper(), _ref.Trim().ToUpper());
            //if (dt.Rows.Count > 0)
            //{
            //    txtshaderef.DataSource = dt;
            //    txtshaderef.DisplayMember = "SHAD";
            //    txtshaderef.ValueMember = "SHAD";
            //}
        }
        private void BIND_size(string _itemname, string _ref, string _shad)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.getitemidbyallitemlist("bindSIZErefbycategoryname", _itemname.ToUpper(), _ref.Trim().ToUpper(), _shad.Trim());
            //if (dt.Rows.Count > 0)
            //{
            //    txtsize.DataSource = dt;
            //    txtsize.DisplayMember = "size";
            //    txtsize.ValueMember = "size";

            //}
        }

        private void ddlitemref_admin_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (ddlitemref_admin.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    BIND_shad(ddlitemname_admin.Text.Trim(), ddlitemref_admin.Text.Trim().ToUpper());
            //}
        }

        private void txtshaderef_admin_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (txtshaderef_admin.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    BIND_size(ddlitemname_admin.Text.Trim(), ddlitemref_admin.Text.Trim().ToUpper(), txtshaderef_admin.Text.Trim().ToUpper());
            //}
        }

        private void ddlcategory_admin_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button14_Click_2(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want DELETE SELECTED ROW'S RECORD FROM COST SHEET. ?", "DELETE RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (gvcostingview.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvcostingview.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvcostingview.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(gvcostingview.Rows[selectedIndex].Cells["ID"].Value.ToString());
                        BAL_MASTERCHART BAL = new BAL_MASTERCHART();
                        DataTable dt = new DataTable();
                        dt = BAL.deletefrombomlistbybomitemid("deletefrombomlistbybomitemid", rowID);

                    }
                    MessageBox.Show("selected row deleted from bom list");
                    cossheetdetails_TABLEFORMATE_admin(Convert.ToInt32(txtadminbuyerenquiry.Text));
                }
            }
        }

        private void tabPage11_Click(object sender, EventArgs e)
        {

        }

        private void TXTCOPYENQUIRYNO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_copycostsheet(Convert.ToInt32(TXTCOPYENQUIRYNO.Text));
            }
        }

        private void bind_copycostsheet(Int32 _enquiryid)
        {
            //BAL_MASTERCHART balm = new BAL_MASTERCHART();
            //DataTable dt1 = new DataTable();

            //dt1 = balm.costsheetbyenquiryid_copy("costsheetbyenquiryid_copy", _enquiryid);
            //if (dt1.Rows.Count > 0)
            //{
            //    gvcopycostsheet.DataSource = dt1;
            //    Common.gridcolor2(gvcopycostsheet);
            //}

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvcopycostsheet.DataSource = dt;
            dt = bal.GetTrimsCstListByEnquiryID("GetTrimsCstListByEnquiryID", _enquiryid);
            gvcopycostsheet.DataSource = dt;
            Common.gridcolor2(gvcopycostsheet);
        }

        private void btncopy_Click(object sender, EventArgs e)
        {
            Int32 _STYLEORDERITEMID = 0;
            App_Code.erpdbDataContext context = new erpdbDataContext();

            foreach (DataGridViewRow rw in gvcopycostsheet.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    Int32 _id = 0;
                    _id = Convert.ToInt32(rw.Cells["id"].Value.ToString());

                    App_Code.trimcostingdetail tc = new trimcostingdetail()
                    {
                        buyerenquiryid = Convert.ToInt32(txtsearchbuyerenquiryno.Text),
                        datetime = DateTime.Now,
                        isactive = true,
                        itemname = rw.Cells["ITEMNAME"].Value.ToString().ToUpper(),
                        regid = Common.UserID,
                        status = "OPEN",
                        trimssubcategoryid = 0,
                        consuption = rw.Cells["Cons."].Value.ToString().ToUpper(),
                        unitprice = Convert.ToDecimal(rw.Cells["UNITPRICE"].Value.ToString().ToUpper()),
                        uom = rw.Cells["UOM"].Value.ToString().ToUpper(),


                    };

                    context.trimcostingdetails.InsertOnSubmit(tc);
                    context.SubmitChanges();
                }
            }
            MessageBox.Show("DATA COPY SUCCESSFULLY");
            TXTCOPYENQUIRYNO.Text = "";
            gvcopycostsheet.DataSource = null;

        }

        private void gvadminlbuyerenquirybyaccept_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtdescription_merch_TextChanged(object sender, EventArgs e)
        {

        }

        private void label82_Click(object sender, EventArgs e)
        {

        }

        private void txtbuyerstylename_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }
        //private bool Validation_Confirmation()
        //{
        //    bool flag = false;

        //    try
        //    {
        //        if (txtcmvalue_ENQUIRYSTAGE.Text.ToString().Trim() == "" || txtcmvalue_ENQUIRYSTAGE.Text.ToString().Trim() == null || txtcmvalue_ENQUIRYSTAGE.Text.ToString().Trim() == "0")
        //        {
        //            MessageBox.Show("Required CM Value!"); txtcmvalue_ENQUIRYSTAGE.Focus();
        //        }
        //        if (txtcstusage_ENQUIRYSTAGE.Text.ToString().Trim() == "" || txtcstusage_ENQUIRYSTAGE.Text.ToString().Trim() == null || txtcstusage_ENQUIRYSTAGE.Text.ToString().Trim() == "0")
        //        {
        //            MessageBox.Show("Required Cost Usage!"); txtcstusage_ENQUIRYSTAGE.Focus();
        //        }
        //        if (txtconremark.Text.ToString().Trim() == "" || txtconremark.Text.ToString().Trim() == null || txtconremark.Text.ToString().Trim() == "0")
        //        {
        //            MessageBox.Show("Required Confirmation Remark!"); txtconremark.Focus();
        //        }
        //        else
        //        {
        //            flag = true;
        //        }
        //    }
        //    catch (Exception ex)
        //    { MessageBox.Show(ex.Message, "Error"); }

        //    return flag;
        //}
        private void btnupdate_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            //if (Validation_Confirmation().Equals(true))
            //{
            //    if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1.ToUpper() + ", Do you want Confirm Booking .... ?", "Booking ConFirmation?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            //    {
            //        BAL_booking bal = new BAL_booking();
            //        DataTable dt = new DataTable();
            //        dt = null;
            //        dt = bal._bookingConfirmation("updatebookingconfirmation_ENQUIRYSTAGE", Convert.ToInt32(txtadminbuyerenquiry.Text), txtconremark.Text.Trim().ToUpper(), txtcmvalue_ENQUIRYSTAGE.Text.Trim(), Common.UserID);
            //        DataTable dt2 = new DataTable();
            //        dt2 = bal.updatecmvalbuyerenquiryid("updatecmvalbuyerenquiryid", Convert.ToInt32(txtadminbuyerenquiry.Text), Convert.ToDecimal(txtcmvalue_ENQUIRYSTAGE.Text.Trim()));


            //        MessageBox.Show("Update Successfully");
            //    }
            //}
        }

        private void txtgmtcstval_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvadminlbuyerenquirybyaccept_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvadminlbuyerenquirybyaccept.IsCurrentCellDirty)
            {
                gvadminlbuyerenquirybyaccept.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

        }
        private void bind_FABRICITEMLIST()
        {

            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.GETALL("bindcategoryname");
            //if (dt.Rows.Count > 0)
            //{

            //    ddlsubcategoryname.DataSource = dt;
            //    ddlsubcategoryname.DisplayMember = "subcategoryname";
            //    ddlsubcategoryname.ValueMember = "trimssubcategoryid";

            //}


        }
        private void gvadminlbuyerenquirybyaccept_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        private void BIND_subcategoryname1()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.SUMMARYREPORT("bindcategoryname");
            //if (dt.Rows.Count > 0)
            //{
            //    ddlsubcategoryname1.DataSource = dt;
            //    ddlsubcategoryname1.DisplayMember = "ITEMNAME";
            //    ddlsubcategoryname1.ValueMember = "ITEMNAME";
            //}

        }
        private void ddlcategoryname_SelectedValueChanged_1(object sender, EventArgs e)
        {
            //pnlfb.Visible = false; 

            //if (ddlcategoryname.SelectedValue.ToString() == "1")
            //{
            //    pnlfb.Visible = true; pnlfb.BringToFront();
            //    bind_FABRICITEMLIST();
            //}
            //else 
            if (ddlcategoryname.SelectedValue.ToString() == "5")
            {
                BIND_subcategoryname_joborder(5);
            }
            else
            {
                BIND_subcategoryname1();
            }
        }

        private void ddlcategoryname_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            //pnlfb.Visible = false; 

            //if (ddlcategoryname.SelectedValue.ToString() == "1")
            //{
            //    //pnlfb.Visible = true; pnlfb.BringToFront();
            //    bind_FABRICITEMLIST();
            //}
            //else 
            if (ddlcategoryname.SelectedValue.ToString() == "5")
            {
                BIND_subcategoryname_joborder(5);
            }
            else
            {
                BIND_subcategoryname1();
            }
        }

        private void ddlsubcategoryname1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public void Calculate_totalqty_fabric(decimal _consuption, decimal _excess)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            //_ttqty = Convert.ToDecimal(txtttqty.Text) * _consuption;
            //_ttqty = _ttqty * totalexces;



            //if (ddlunitfabr.Text.ToUpper() == "MTR")
            //{
            //    totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            //    _ttqty = Convert.ToDecimal(txtfabttqty.Text) * Convert.ToDecimal(txtfabconsup.Text);

            //    _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);

            //    _ttqty = decimal.Round(_ttqty);
            //}
            //if (ddlunitfabr.Text.ToUpper() == "YARD")
            //{

            //    totalexces = Convert.ToDecimal(Convert.ToDecimal(txtfabexcess.Text) + Convert.ToDecimal("100.00")) / 100;

            //    _ttqty = Convert.ToDecimal(txtfabttqty.Text) * Convert.ToDecimal(txtfabconsup.Text);


            //    _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);

            //    _ttqty = (Convert.ToDecimal(_ttqty)) / Convert.ToDecimal(0.9144); //MTR TO YARD
            //    _ttqty = decimal.Round(_ttqty, 2);
            //    _ttqty = decimal.Round(_ttqty);
            //}
            //if (ddlunitfabr.Text.ToUpper() == "KGS")
            //{
            //    if (Validation_kgs().Equals(true))
            //    {
            //        decimal _totalcal = decimal.Zero;
            //        _totalcal = Convert.ToDecimal(TXTWEIGHT.Text) * Convert.ToDecimal(TXTWIDTH.Text);

            //        totalexces = Convert.ToDecimal(Convert.ToDecimal(txtfabexcess.Text) + Convert.ToDecimal("100.00")) / 100;

            //        _ttqty = Convert.ToDecimal(txtfabttqty.Text) * Convert.ToDecimal(txtfabconsup.Text);

            //        _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);
            //        _ttqty = Convert.ToDecimal(_totalcal) * Convert.ToDecimal(_ttqty);
            //        _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(1000);
            //    }
            //}
            //txtpqtyfabr.Text = _ttqty.ToString();

        }
        private void btnadd_Click_1(object sender, EventArgs e)
        {



        }

        private void txtetfno_TextChanged(object sender, EventArgs e)
        {
            //TXTWEIGHT.Text = ""; TXTWIDTH.Text = "";

            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.getbasicetfdetailsbyetfno("GETBASICETFDETAILS", txtetfno.Text.Trim());
            //if (dt.Rows.Count > 0)
            //{
            //    txtfabcomp.Text = dt.Rows[0]["composition"].ToString();
            //    TXTWEIGHT.Text = dt.Rows[0]["WEIGHT"].ToString();
            //    TXTWIDTH.Text = dt.Rows[0]["WIDTH"].ToString();
            //}
        }

        private void ddlunitfabr_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text.Trim()), Convert.ToDecimal(0));
        }

        private void button19_Click(object sender, EventArgs e)
        {

        }

        private void ddlfactory_costing_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlindiaprice.Visible = false;
            if (ddlfactory_costing.Text.ToUpper() == "INDIA")
            {
                pnlindiaprice.Visible = true;
            }

        }

        private void ddlfactory_costing_SelectedValueChanged(object sender, EventArgs e)
        {
            pnlindiaprice.Visible = false;
            if (ddlfactory_costing.Text.ToUpper() == "INDIA")
            {
                pnlindiaprice.Visible = true;
            }
        }

        private void _txtbcr_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtfcy_cmvalue_costing_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void rbttobepurchase_CheckedChanged(object sender, EventArgs e)
        {
            if (rbttobepurchase.Checked == true)
            {
                txtlpono.Text = "0";
            }
        }

        private void dtpfbdate_admin_CloseUp(object sender, EventArgs e)
        {
            lblfbsaildate.Text = dtpfbdate_admin.Text.Trim();
        }

        private void dtpgmtdate_admin_CloseUp(object sender, EventArgs e)
        {
            lblgmtdate.Text = dtpgmtdate_admin.Text.Trim();
        }
        public bool checkenquiryexistingusername()
        {
            bool flag = false;

            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.checkenquiryexistingusername("checkenquiryexistingusername1", Convert.ToInt32(txtsearchbuyerenquiryno.Text.Trim()), Common.UserID);
            if (dt.Rows.Count > 0) { flag = true; }

            return flag;
        }
        private void btnconvertintobookingenquiry_Click(object sender, EventArgs e)
        {
            if (txtconversionremark.Text != "")
            {
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                if (checkenquiryexistingusername().Equals(true))
                {

                    bal.insert_convertenquirylist("insert_convertenquirylist", txtconversionremark.Text.Trim(), Convert.ToInt32(txtsearchbuyerenquiryno.Text.Trim()), Common.Username1, Convert.ToInt32(lblconvertid.Text), Convert.ToInt32(txtordqty_convert.Text.Trim()), (txtcolor_convert.Text.Trim()), (txtetfno_convert.Text.Trim()), Convert.ToInt32(TXTUPDATEETNOBYMERCH.Text.Trim()));
                    bal.updateenquirybyid_new("updateenquirybyid_new", Convert.ToInt32(lblconvertid.Text), Convert.ToInt32(txtordqty_convert.Text.Trim()), (txtcolor_convert.Text.Trim()), (txtbcr_convert.Text.Trim()), (txtetfno_convert.Text.Trim()), Convert.ToInt32(TXTUPDATEETNOBYMERCH.Text.Trim()));
                    Int32 _styleorderid = 0;
                    _styleorderid = bal.getbookingnumberbystyleorderitemid("getbookingnumberbystyleorderitemid", Convert.ToInt32(lblconvertid.Text));
                    if (_styleorderid > 0)
                    {
                        bal.updateetnobybookingnumber("updateetnobybookingnumber", Convert.ToInt32(TXTUPDATEETNOBYMERCH.Text), Convert.ToInt32(lblconvertid.Text));


                    }

                    //bal.updateenquirybyid("updateenquirybyid", Convert.ToInt32(lblupdatestyleorderitemid.Text), Convert.ToInt32(txtordqtyupdateadmin.Text.Trim()), (txtupdatecoloradmin.Text.Trim()), (txtupdateetfnoadmin.Text.Trim()), Convert.ToInt32(txtupdateetnoadmin.Text));

                    if (chkconverbookingenquriy.Checked == true)
                    {
                        bal.enquiryconverintobookingenquiry("enquiryconverintobookingenquiry", Convert.ToInt32(txtsearchbuyerenquiryno.Text.Trim()), Common.UserID);
                    }
                    pnlconversion.Visible = false;
                    txtcolor_convert.Text = "";
                    txtetfno_convert.Text = "";
                    txtordqty_convert.Text = "";
                    txtbcr_convert.Text = "";
                    chkconverbookingenquriy.Checked = false;
                }
                else
                {
                    DataTable dt1 = new DataTable();
                    dt1 = bal.checkenquiryexistingusername("checkenquiryexistingusername", Convert.ToInt32(txtsearchbuyerenquiryno.Text.Trim()), Common.UserID);

                    MessageBox.Show("BUYER ENQUIRY CONVERSION NOT ALLOWED BY YOUR LOGIN BECAUSE THIS ENQUIRY CREATED BY " + dt1.Rows[0]["USERNAME"].ToString() + " ", "ERROR : CONVERSION ENQUIRY ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtsearchbuyerenquiryno.Focus();
                }
            }
            else
            {
                MessageBox.Show("BLANK REMARK NOT ALLOWED..!,PLEASE MENTION SPECIFIC REASON TO CONVERT INTO BOOKING ENQURIY...!!", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtconversionremark.Focus();
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            pnlconversion.Visible = false;
            txtcolor_convert.Text = "";
            txtetfno_convert.Text = "";
            txtordqty_convert.Text = "";
            txtbcr_convert.Text = "";
        }

        private void txtbuyusage_admin_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();

        }

        private void txtgmtpcs_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnclosedupdateenquriy_Click(object sender, EventArgs e)
        {
            pnlupdateenquiry.Visible = false;

        }

        private void btnupdateenquiry_Click(object sender, EventArgs e)
        {
            if (chkaddnewcolor.Checked == true)
            {
                bal_add_accountinvoice bal = new bal_add_accountinvoice();

                try
                {
                    bal.CopyAllbystyleorderitemid("CopyAllbystyleorderitemid", Convert.ToInt32(lblupdatestyleorderitemid.Text), Convert.ToInt32(txtordqtyupdateadmin.Text.Trim()), (txtupdatecoloradmin.Text.Trim()), (txtbcrupdateadmin.Text.Trim()));
                    pnlupdateenquiry.Visible = false;
                    txtupdateetfnoadmin.Text = "";
                    txtupdateetnoadmin.Text = "";
                    txtordqtyupdateadmin.Text = "";
                    txtupdateremarkadmin.Text = "";
                    txtupdatecoloradmin.Text = "";
                    txtbcrupdateadmin.Text = "";
                    chkadminconversionbooking.Checked = false;
                    lblupdatestyleorderitemid.Text = "-";

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }

            }
            else
            {

                if (Validation_updatebyadmin().Equals(true))
                {


                    bal_add_accountinvoice bal = new bal_add_accountinvoice();

                    bal.insert_convertenquirylist("insert_convertenquirylist", txtupdateremarkadmin.Text.Trim(), Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()), Common.Username1, Convert.ToInt32(lblupdatestyleorderitemid.Text), Convert.ToInt32(txtordqtyupdateadmin.Text.Trim()), (txtupdatecoloradmin.Text.Trim()), (txtupdateetfnoadmin.Text.Trim()), Convert.ToInt32(txtupdateetnoadmin.Text));
                    bal.updateenquirybyid("updateenquirybyid", Convert.ToInt32(lblupdatestyleorderitemid.Text), Convert.ToInt32(txtordqtyupdateadmin.Text.Trim()), (txtupdatecoloradmin.Text.Trim()), (txtupdateetfnoadmin.Text.Trim()), Convert.ToInt32(txtupdateetnoadmin.Text));
                    if (chkadminconversionbooking.Checked == true)
                    {
                        bal.enquiryconverintobookingenquiry("enquiryconverintobookingenquiry", Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()), Common.UserID);
                    }

                    pnlupdateenquiry.Visible = false;
                    txtupdateetfnoadmin.Text = "";
                    txtupdateetnoadmin.Text = "";
                    txtordqtyupdateadmin.Text = "";
                    txtupdateremarkadmin.Text = "";
                    txtupdatecoloradmin.Text = "";
                    txtbcrupdateadmin.Text = "";
                    chkadminconversionbooking.Checked = false;
                    lblupdatestyleorderitemid.Text = "-";
                }

            }
        }

        private void TXTSEARCHETFNO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = null;
                GVBUYENQUIRYLIST.DataSource = dt;
                dt = balacc.BUYERENQUIRYSEARCHBYETFNO("BUYERENQUIRYSEARCHBYETFNO", (TXTSEARCHETFNO.Text));
                if (dt.Rows.Count > 0)
                {
                    GVBUYENQUIRYLIST.DataSource = dt;
                    Common.gridcolor2(GVBUYENQUIRYLIST);
                    GVBUYENQUIRYLIST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    GVBUYENQUIRYLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                }
            }

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            GVBUYENQUIRYLIST.DataSource = dt;
            if (checkBox1.Checked == true)
            {
                dt = bal.open_buyen_SEARCHbyusername("open_buyen_SEARCHbyenquirytype", cmbenquirymaster.Text.Trim());

            }
            if (chkmerch.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "USERNAME= '" + ddlmerchname.Text.Trim() + "'";
                    dt = dv11.ToTable();
                }
                else
                {
                    dt = bal.open_buyen_SEARCHbyusername("open_buyen_SEARCHbyusername", ddlmerchname.Text.Trim());
                }
            }

            if (dt.Rows.Count > 0)
            {
                GVBUYENQUIRYLIST.DataSource = dt;
                Common.gridcolor2(GVBUYENQUIRYLIST);
            }
        }

        private void GVBUYENQUIRYLIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void label145_Click(object sender, EventArgs e)
        {

        }
        public string GetPriceCode(decimal price)
        {

            //if (price != "") { price = "0.00"; }
            string collstr = string.Empty;

            string[] st = price.ToString().Trim().Split('.');

            if (st[0].ToString().Trim() != "")
            {
                collstr = st[0].ToString();
            }
            if (st[1].ToString().Trim() != "")
            {
                collstr = collstr + st[1].ToString();
            }
            //string collstr = st[0].ToString() + st[1].ToString() + st[2].ToString();
            int tlength = collstr.Length;
            int divlenght = 1;

            int getchar = (tlength / 1);

            string getcodeprice = string.Empty;
            for (int i = 0; i < collstr.Length; i++)
            {
                if (i <= collstr.Length)
                { tlength = collstr.Length - i; }
                //Console.WriteLine(str.Substring(i, chunkSize));
                RateCode = collstr.Substring(i, divlenght);
                getcodeprice = getcodeprice + c.PriceCode(RateCode);


            }

            return getcodeprice;
        }

        private void CHKPRICECODE_CheckedChanged(object sender, EventArgs e)
        {
            //if (CHKPRICECODE.Checked == true)
            //{
            //    string PRICECODE = GetPriceCode(Convert.ToDecimal(txtfbprice_merch.Text.Trim()));
            //}
            pnlenquiryupdate.Visible = false;
            if (CHKPRICECODE.Checked == true) { pnlenquiryupdate.Visible = true; txtupdateenquiry.Focus(); txtupdateenquiry.Text = "0"; }
            else if (CHKPRICECODE.Checked == false) { pnlenquiryupdate.Visible = false; }
        }

        private void button19_Click_1(object sender, EventArgs e)
        {

        }
        private void getitemlistbyid(int p)
        {
            //getitemlistbyitemid
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.getbookinglistbyid("getitemlistbyitemid", Convert.ToInt32(p));
            //if (dt.Rows.Count > 0)
            //{
            //    //BIND_subcategoryname();
            //    ddlsubcategoryname1.Text = dt.Rows[0][0].ToString().ToUpper();
            //    ddlitemref.Text = dt.Rows[0][1].ToString().ToUpper();
            //    txtsize.Text = dt.Rows[0][3].ToString().ToUpper();
            //    txtshaderef.Text = dt.Rows[0][2].ToString().ToUpper();

            //}
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void getitemid(int p)
        {
            //getitemlistbyitemid
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.getbookinglistbyid("getitemlistbyitemid", Convert.ToInt32(p));
            //if (dt.Rows.Count > 0)
            //{
            //    BIND_subcategoryname1();
            //    ddlsubcategoryname1.Text = dt.Rows[0][0].ToString().ToUpper();
            //    ddlitemref.Text = dt.Rows[0][1].ToString().ToUpper();
            //    txtsize.Text = dt.Rows[0][3].ToString().ToUpper();
            //    txtshaderef.Text = dt.Rows[0][2].ToString().ToUpper();

            //}
        }

        private void getpriceandcurrencybyitemid(int p)
        {
            //getitemlistbyitemid
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //TXTUNITPRICE_TRM.Text = "0";
            //ddlcurrencyname.SelectedIndex = 0;
            //dt = bal.getbookinglistbyid("getpriceandcurrencybyitemid", Convert.ToInt32(p));
            //if (dt.Rows.Count > 0)
            //{
            //    TXTUNITPRICE_TRM.Text = Convert.ToString(dt.Rows[0]["trimsunitprice"].ToString().ToUpper());
            //    ddlcurrencyname.Text = dt.Rows[0]["currencynam"].ToString().ToUpper();

            //}
        }
        private void txtitemnumber_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    getitemlistbyid(Convert.ToInt32(txtitemnumber.Text));
            //    getpriceandcurrencybyitemid(Convert.ToInt32(txtitemnumber.Text));
            //}
        }

        private void gvcostsheetview_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {

                        case System.Windows.Forms.Keys.D:
                            DELETECSTSHEETBYID();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ddlsubcategoryname1_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (ddlsubcategoryname1.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    BIND_ref(ddlsubcategoryname1.Text.Trim());
            //}
        }

        private void ddlitemref_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (ddlitemref.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    BIND_shad(ddlsubcategoryname1.Text.Trim(), ddlitemref.Text.Trim().ToUpper());
            //}
        }

        private void txtshaderef_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (txtshaderef.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    BIND_size(ddlsubcategoryname1.Text.Trim(), ddlitemref.Text.Trim().ToUpper(), txtshaderef.Text.Trim().ToUpper());
            //}
        }

        private void txtsize_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (txtsize.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dt = new DataTable();
            //    dt = null;
            //    dt = bal.getitemidbyallitemlist1("getitemidbyallitemlist1", ddlsubcategoryname1.Text.Trim(), ddlitemref.Text.Trim().ToUpper(), txtshaderef.Text.Trim().ToUpper(), txtsize.Text.Trim());
            //    if (dt.Rows.Count > 0)
            //    {
            //        txtitemnumber.Text = dt.Rows[0][0].ToString();
            //        getpriceandcurrencybyitemid(Convert.ToInt32(txtitemnumber.Text));
            //    }
            //}
        }

        private void gvcostingview_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvcostingview.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvcostingview.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            lbltrimscst.Text = "Sum: " + sumNumbers.ToString();
        }

        private void btnAddMultipleFabric_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            try
            {
                if (TXTBUYUSAGE_MULTIPLE.Text == "") { TXTBUYUSAGE_MULTIPLE.Text = "0"; }
                if (TXTCSTUSAGE_MULTIPLE.Text == "") { TXTCSTUSAGE_MULTIPLE.Text = "0"; }
                if (TXTFBPRICE_MULTIPLE.Text == "") { TXTFBPRICE_MULTIPLE.Text = "0"; }
                if (TXTWIDTH_MULTIPLE.Text == "") { TXTWIDTH_MULTIPLE.Text = "0"; }
                if (TXTWEIGHT_MULTIPLE.Text == "") { TXTWEIGHT_MULTIPLE.Text = "0"; }
                if (TXTKGRATE_MULTIPLE.Text == "") { TXTKGRATE_MULTIPLE.Text = "0"; }


                bal.Insert_MultipleFabricCst("Insert_MultipleFabricCst", Convert.ToInt32(txtadminbuyerenquiry.Text), Convert.ToInt32(TXTETFNO_MULTIPLE.Text.Trim()), TXTCOLOR_MULTIPLE.Text.Trim(), Convert.ToDecimal(TXTBUYUSAGE_MULTIPLE.Text.Trim()), Convert.ToDecimal(TXTCSTUSAGE_MULTIPLE.Text.Trim()), Convert.ToDecimal(TXTFBPRICE_MULTIPLE.Text.Trim()), Convert.ToInt32(TXTWIDTH_MULTIPLE.Text.Trim()), Convert.ToInt32(TXTWEIGHT_MULTIPLE.Text.Trim()), Convert.ToDecimal(TXTKGRATE_MULTIPLE.Text.Trim()), Common.Username1, txtpossition.Text.Trim().ToUpper(), Convert.ToInt32(ddlsubcategoryname.SelectedValue.ToString()));
                GetMultipleFabricbyEnquiryID();
                BIND_subcategoryname(Convert.ToInt32(1));
                TXTBUYUSAGE_MULTIPLE.Text = "";
                TXTCSTUSAGE_MULTIPLE.Text = "";
                TXTFBPRICE_MULTIPLE.Text = "";
                TXTWIDTH_MULTIPLE.Text = "";
                TXTWEIGHT_MULTIPLE.Text = "";
                TXTKGRATE_MULTIPLE.Text = "";
                BIND_subcategoryname(1);

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void GetMultipleFabricbyEnquiryID()
        {
            RBTMUL.Checked = false;
            RBTSINGLE.Checked = true;
            txtttlvalue.Text = "0.00";
            gvMultipleFabric.Columns.Clear();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dtSUM = new DataTable();
            gvMultipleFabric.DataSource = dt;
            dt = bal.GetMultipleFabricbyEnquiryID("GetMultipleFabricbyEnquiryID1", Convert.ToInt32(txtadminbuyerenquiry.Text));
            if (dt.Rows.Count > 0)
            {
                gvMultipleFabric.DataSource = dt;
                Common.gridcolor2(gvMultipleFabric);
                RBTMUL.Checked = true;
                //TotalGetMultipleFabricbyEnquiryID
                dtSUM = bal.GetMultipleFabricbyEnquiryID("TotalGetMultipleFabricbyEnquiryID", Convert.ToInt32(txtadminbuyerenquiry.Text));

                //txtbuyusage_admin.Text = dtSUM.Rows[0]["buyusage"].ToString();
                //txtcostusage_admin.Text = dtSUM.Rows[0]["cstusage"].ToString();
                //txtadminfbprice.Text = dtSUM.Rows[0]["fbprice"].ToString();
                txtttlvalue.Text = dtSUM.Rows[0][0].ToString();

                DataGridViewButtonColumn btnconvert = new DataGridViewButtonColumn();

                gvMultipleFabric.Columns.Add(btnconvert);
                btnconvert.HeaderText = "Delete";
                btnconvert.Text = "Delete";
                btnconvert.Name = "btnDeleteMultipleFabric";
                btnconvert.UseColumnTextForButtonValue = true;

                gvMultipleFabric.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvMultipleFabric.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }

        }

        private void TXTBUYUSAGE_MULTIPLE_TextChanged(object sender, EventArgs e)
        {
            if (TXTBUYUSAGE_MULTIPLE.Text == "") { TXTBUYUSAGE_MULTIPLE.Text = "0"; }
            if (TXTCSTUSAGE_MULTIPLE.Text == "") { TXTCSTUSAGE_MULTIPLE.Text = "0"; }
            if (TXTFBPRICE_MULTIPLE.Text == "") { TXTFBPRICE_MULTIPLE.Text = "0"; }
            if (TXTWIDTH_MULTIPLE.Text == "") { TXTWIDTH_MULTIPLE.Text = "0"; }
            if (TXTWEIGHT_MULTIPLE.Text == "") { TXTWEIGHT_MULTIPLE.Text = "0"; }
            if (TXTKGRATE_MULTIPLE.Text == "") { TXTKGRATE_MULTIPLE.Text = "0"; }

        }

        private void TXTWIDTH_MULTIPLE_TextChanged(object sender, EventArgs e)
        {
            if (TXTBUYUSAGE_MULTIPLE.Text == "") { TXTBUYUSAGE_MULTIPLE.Text = "0"; }
            if (TXTCSTUSAGE_MULTIPLE.Text == "") { TXTCSTUSAGE_MULTIPLE.Text = "0"; }
            if (TXTFBPRICE_MULTIPLE.Text == "") { TXTFBPRICE_MULTIPLE.Text = "0"; }
            if (TXTWIDTH_MULTIPLE.Text == "") { TXTWIDTH_MULTIPLE.Text = "0"; }
            if (TXTWEIGHT_MULTIPLE.Text == "") { TXTWEIGHT_MULTIPLE.Text = "0"; }
            if (TXTKGRATE_MULTIPLE.Text == "") { TXTKGRATE_MULTIPLE.Text = "0"; }
            convertkgrateprice1(TXTWIDTH_MULTIPLE.Text.Trim(), TXTWEIGHT_MULTIPLE.Text.Trim());

        }

        private void TXTCSTUSAGE_MULTIPLE_TextChanged(object sender, EventArgs e)
        {
            if (TXTBUYUSAGE_MULTIPLE.Text == "") { TXTBUYUSAGE_MULTIPLE.Text = "0"; }
            if (TXTCSTUSAGE_MULTIPLE.Text == "") { TXTCSTUSAGE_MULTIPLE.Text = "0"; }
            if (TXTFBPRICE_MULTIPLE.Text == "") { TXTFBPRICE_MULTIPLE.Text = "0"; }
            if (TXTWIDTH_MULTIPLE.Text == "") { TXTWIDTH_MULTIPLE.Text = "0"; }
            if (TXTWEIGHT_MULTIPLE.Text == "") { TXTWEIGHT_MULTIPLE.Text = "0"; }
            if (TXTKGRATE_MULTIPLE.Text == "") { TXTKGRATE_MULTIPLE.Text = "0"; }

        }

        private void TXTWEIGHT_MULTIPLE_TextChanged(object sender, EventArgs e)
        {
            if (TXTBUYUSAGE_MULTIPLE.Text == "") { TXTBUYUSAGE_MULTIPLE.Text = "0"; }
            if (TXTCSTUSAGE_MULTIPLE.Text == "") { TXTCSTUSAGE_MULTIPLE.Text = "0"; }
            if (TXTFBPRICE_MULTIPLE.Text == "") { TXTFBPRICE_MULTIPLE.Text = "0"; }
            if (TXTWIDTH_MULTIPLE.Text == "") { TXTWIDTH_MULTIPLE.Text = "0"; }
            if (TXTWEIGHT_MULTIPLE.Text == "") { TXTWEIGHT_MULTIPLE.Text = "0"; }
            if (TXTKGRATE_MULTIPLE.Text == "") { TXTKGRATE_MULTIPLE.Text = "0"; }
            convertkgrateprice1(TXTWIDTH_MULTIPLE.Text.Trim(), TXTWEIGHT_MULTIPLE.Text.Trim());
        }

        private void TXTKGRATE_MULTIPLE_TextChanged(object sender, EventArgs e)
        {
            if (TXTBUYUSAGE_MULTIPLE.Text == "") { TXTBUYUSAGE_MULTIPLE.Text = "0"; }
            if (TXTCSTUSAGE_MULTIPLE.Text == "") { TXTCSTUSAGE_MULTIPLE.Text = "0"; }
            if (TXTFBPRICE_MULTIPLE.Text == "") { TXTFBPRICE_MULTIPLE.Text = "0"; }
            if (TXTWIDTH_MULTIPLE.Text == "") { TXTWIDTH_MULTIPLE.Text = "0"; }
            if (TXTWEIGHT_MULTIPLE.Text == "") { TXTWEIGHT_MULTIPLE.Text = "0"; }
            if (TXTKGRATE_MULTIPLE.Text == "") { TXTKGRATE_MULTIPLE.Text = "0"; }

            convertkgrateprice1(TXTWIDTH_MULTIPLE.Text.Trim(), TXTWEIGHT_MULTIPLE.Text.Trim());
        }

        private void TXTFBPRICE_MULTIPLE_TextChanged(object sender, EventArgs e)
        {
            if (TXTBUYUSAGE_MULTIPLE.Text == "") { TXTBUYUSAGE_MULTIPLE.Text = "0"; }
            if (TXTCSTUSAGE_MULTIPLE.Text == "") { TXTCSTUSAGE_MULTIPLE.Text = "0"; }
            if (TXTFBPRICE_MULTIPLE.Text == "") { TXTFBPRICE_MULTIPLE.Text = "0"; }
            if (TXTWIDTH_MULTIPLE.Text == "") { TXTWIDTH_MULTIPLE.Text = "0"; }
            if (TXTWEIGHT_MULTIPLE.Text == "") { TXTWEIGHT_MULTIPLE.Text = "0"; }
            if (TXTKGRATE_MULTIPLE.Text == "") { TXTKGRATE_MULTIPLE.Text = "0"; }

        }

        private void gvMultipleFabric_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            if (e.ColumnIndex == gvMultipleFabric.Columns["btnDeleteMultipleFabric"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvMultipleFabric["ID", e.RowIndex].Value.ToString());

                bal.DeleteMultipleFabricbyID("DeleteMultipleFabricbyID", Convert.ToInt32(_id));
                GetMultipleFabricbyEnquiryID();
            }

        }

        private void rbtitemname_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtitemname.Checked == true)
            {
                LBLTEXT.Text = "SEARCH ITEM NAME WISE ";
            }
            else if (rbtitemref.Checked == true)
            {
                LBLTEXT.Text = "SEARCH ITEM REFENRE WISE ";
            }
            else if (rbtshadnumber.Checked == true)
            {
                LBLTEXT.Text = "SEARCH SHAD NUMBER WISE ";
            }
            else if (rbtsize.Checked == true)
            {
                LBLTEXT.Text = "SEARCH Size WISE ";
            }
        }

        private void btnSearchTrims_Click(object sender, EventArgs e)
        {
            PNLTRIMSROWMATERIAL.Visible = true;
            TXTSEARCHTRIMS.Text = "";
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            PNLTRIMSROWMATERIAL.Visible = false;
        }

        private void TXTSEARCHTRIMS_TextChanged(object sender, EventArgs e)
        {
            if (rbtitemname.Checked == true)
            {
                BAL_ADD_BOMLIST balbom = new BAL_ADD_BOMLIST();

                DataTable dt = new DataTable();
                GvsearchTrims.DataSource = dt;
                dt = balbom.Searchtrimsitembyitemname("Searchtrimsitembyitemname", TXTSEARCHTRIMS.Text.Trim());
                GvsearchTrims.DataSource = dt;
                Common.gridcolor2(GvsearchTrims);
            }
            else if (rbtitemref.Checked == true)
            {
                BAL_ADD_BOMLIST balbom = new BAL_ADD_BOMLIST();

                DataTable dt = new DataTable();
                GvsearchTrims.DataSource = dt;
                dt = balbom.Searchtrimsitembyitemname("Searchtrimsitemreferencebyref", TXTSEARCHTRIMS.Text.Trim());
                GvsearchTrims.DataSource = dt;
                Common.gridcolor2(GvsearchTrims);
            }
            else if (rbtshadnumber.Checked == true)
            {
                BAL_ADD_BOMLIST balbom = new BAL_ADD_BOMLIST();

                DataTable dt = new DataTable();
                GvsearchTrims.DataSource = dt;
                dt = balbom.Searchtrimsitembyitemname("SearchtrimsShadnumberbyshadno", TXTSEARCHTRIMS.Text.Trim());
                GvsearchTrims.DataSource = dt;
                Common.gridcolor2(GvsearchTrims);
            }
            else if (rbtsize.Checked == true)
            {
                BAL_ADD_BOMLIST balbom = new BAL_ADD_BOMLIST();

                DataTable dt = new DataTable();
                GvsearchTrims.DataSource = dt;
                dt = balbom.Searchtrimsitembyitemname("SearchtrimsSizebySz", TXTSEARCHTRIMS.Text.Trim());
                GvsearchTrims.DataSource = dt;
                Common.gridcolor2(GvsearchTrims);
            }

        }

        private void GvsearchTrims_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void rbtitemref_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtitemname.Checked == true)
            {
                LBLTEXT.Text = "SEARCH ITEM NAME WISE ";
            }
            else if (rbtitemref.Checked == true)
            {
                LBLTEXT.Text = "SEARCH ITEM REFENRE WISE ";
            }
            else if (rbtshadnumber.Checked == true)
            {
                LBLTEXT.Text = "SEARCH SHAD NUMBER WISE ";
            }
            else if (rbtsize.Checked == true)
            {
                LBLTEXT.Text = "SEARCH Size WISE ";
            }
        }

        private void panel13_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rbtshadnumber_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtitemname.Checked == true)
            {
                LBLTEXT.Text = "SEARCH ITEM NAME WISE ";
            }
            else if (rbtitemref.Checked == true)
            {
                LBLTEXT.Text = "SEARCH ITEM REFENRE WISE ";
            }
            else if (rbtshadnumber.Checked == true)
            {
                LBLTEXT.Text = "SEARCH SHAD NUMBER WISE ";
            }
            else if (rbtsize.Checked == true)
            {
                LBLTEXT.Text = "SEARCH Size WISE ";
            }
        }

        private void rbtsize_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtitemname.Checked == true)
            {
                LBLTEXT.Text = "SEARCH ITEM NAME WISE ";
            }
            else if (rbtitemref.Checked == true)
            {
                LBLTEXT.Text = "SEARCH ITEM REFENRE WISE ";
            }
            else if (rbtshadnumber.Checked == true)
            {
                LBLTEXT.Text = "SEARCH SHAD NUMBER WISE ";
            }
            else if (rbtsize.Checked == true)
            {
                LBLTEXT.Text = "SEARCH Size WISE ";
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (GvsearchTrims.SelectedRows.Count > 0)
            {
                for (int k = 0; k < GvsearchTrims.SelectedRows.Count; k++)
                {
                    int selectedIndex = GvsearchTrims.SelectedRows[k].Index;

                    //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                    int rowID = Convert.ToInt32(GvsearchTrims.Rows[selectedIndex].Cells["ItemID"].Value.ToString());

                    App_Code.erpdbDataContext context = new erpdbDataContext();

                    App_Code.trimcostingdetail c = new trimcostingdetail()
                    {
                        buyerenquiryid = Convert.ToInt32(txtsearchbuyerenquiryno.Text.Trim()),
                        datetime = DateTime.Now,
                        trimscategoryid = Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()),
                        isactive = true,
                        regid = Common.UserID,
                        status = "OPEN",
                        itemid = rowID.ToString(),
                        consuption = txtconsuption.Text.Trim(),
                        placement = txtplacement.Text.Trim().ToUpper(),


                    };
                    context.trimcostingdetails.InsertOnSubmit(c);
                    context.SubmitChanges();
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY...!");
                    cossheetdetails(Convert.ToInt32(txtsearchbuyerenquiryno.Text.Trim()));


                }
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (RBTSINGLE.Checked == true)
            {
                txtbuyusage_admin.Enabled = true;
                txtcostusage_admin.Enabled = true;
                txtadminfbprice.Enabled = true;
                TXTWIDTH.Enabled = true;
                TXTWEIGHT.Enabled = true;
                txtkgrate.Enabled = true;
                txtbuyusage_admin.Text = "0";
                txtcostusage_admin.Text = "0";
                txtadminfbprice.Text = "0";
                TXTWIDTH.Text = "0";
                TXTWEIGHT.Text = "0";
                txtkgrate.Text = "0";
            }
            else if (RBTMUL.Checked == true)
            {
                txtbuyusage_admin.Enabled = false;
                txtcostusage_admin.Enabled = false;
                txtadminfbprice.Enabled = false;
                TXTWIDTH.Enabled = false;
                TXTWEIGHT.Enabled = false;
                txtkgrate.Enabled = false;

                txtbuyusage_admin.Text = "0";
                txtcostusage_admin.Text = "0";
                txtadminfbprice.Text = "0";
                TXTWIDTH.Text = "0";
                TXTWEIGHT.Text = "0";
                txtkgrate.Text = "0";


            }
        }

        private void RBTMUL_CheckedChanged(object sender, EventArgs e)
        {
            if (RBTSINGLE.Checked == true)
            {
                txtbuyusage_admin.Enabled = true;
                txtcostusage_admin.Enabled = true;
                txtadminfbprice.Enabled = true;
                TXTWIDTH.Enabled = true;
                TXTWEIGHT.Enabled = true;
                txtkgrate.Enabled = true;
                txtbuyusage_admin.Text = "0";
                txtcostusage_admin.Text = "0";
                txtadminfbprice.Text = "0";
                TXTWIDTH.Text = "0";
                TXTWEIGHT.Text = "0";
                txtkgrate.Text = "0";

            }
            else if (RBTMUL.Checked == true)
            {
                txtbuyusage_admin.Enabled = false;
                txtcostusage_admin.Enabled = false;
                txtadminfbprice.Enabled = false;
                TXTWIDTH.Enabled = false;
                TXTWEIGHT.Enabled = false;
                txtkgrate.Enabled = false;

                txtbuyusage_admin.Text = "0";
                txtcostusage_admin.Text = "0";
                txtadminfbprice.Text = "0";
                TXTWIDTH.Text = "0";
                TXTWEIGHT.Text = "0";
                txtkgrate.Text = "0";

            }
        }

        private void gvMultipleFabric_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void RBTSINGLE_CheckedChanged(object sender, EventArgs e)
        {
            if (RBTSINGLE.Checked == true)
            {
                txtbuyusage_admin.Enabled = true;
                txtcostusage_admin.Enabled = true;
                txtadminfbprice.Enabled = true;
                TXTWIDTH.Enabled = true;
                TXTWEIGHT.Enabled = true;
                txtkgrate.Enabled = true;
                txtbuyusage_admin.Text = "0";
                txtcostusage_admin.Text = "0";
                txtadminfbprice.Text = "0";
                TXTWIDTH.Text = "0";
                TXTWEIGHT.Text = "0";
                txtkgrate.Text = "0";

            }
            else if (RBTMUL.Checked == true)
            {
                txtbuyusage_admin.Enabled = false;
                txtcostusage_admin.Enabled = false;
                txtadminfbprice.Enabled = false;
                TXTWIDTH.Enabled = false;
                TXTWEIGHT.Enabled = false;
                txtkgrate.Enabled = false;

                txtbuyusage_admin.Text = "0";
                txtcostusage_admin.Text = "0";
                txtadminfbprice.Text = "0";
                TXTWIDTH.Text = "0";
                TXTWEIGHT.Text = "0";
                txtkgrate.Text = "0";

            }

        }

        private void pnlupdateenquiry_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txttmval_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txttmval_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtbuyusage_admin_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtbuyusage_admin_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtcostusage_admin_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtcostusage_admin_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtcmvalue_admin_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtgmtval_admin_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtadminfbprice_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void TXTWIDTH_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void TXTWEIGHT_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtkgrate_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtshippingval_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtoverheadval_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtfinanceval_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtwstageval_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txttestingval_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtfrieghtval_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtduty_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtemtval_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtncr_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtdiscount_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtconvertvalue_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtmargine_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtgmtcstval_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtconditin_admin_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtcmvalue_admin_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtgmtval_admin_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtshippingval_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtoverheadval_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtfinanceval_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtwstageval_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txttestingval_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtfrieghtval_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtduty_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtemtval_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtncr_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtdiscount_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtconvertvalue_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtmargine_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtgmtcstval_Layout(object sender, LayoutEventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtconditin_admin_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void label41_Click(object sender, EventArgs e)
        {

        }

        private void pnlMultiple_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSearchAddColor_Click(object sender, EventArgs e)
        {

        }

        private void txtSearchBookingNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                pnladmin.Enabled = true;
                erpdbDataContext context = new erpdbDataContext();
                var getbookno = (from x in context.styleorderitemdetails
                                 where x.styleorderid == Convert.ToInt32(txtSearchBookingNumber.Text.Trim())
                                 select new
                                 {
                                     x.buyerenquiryid
                                 }).ToList();
                if (getbookno.Count() > 0)
                {
                    txtadminbuyerenquiry.Text = getbookno[0].buyerenquiryid.Value.ToString();




                    getdetailsaddmin();

                    txtsuppliername.Text = "";
                    txtartno.Text = "";
                    txtcomposition.Text = "";
                    txtwidth_fb.Text = "";
                    txtweight_fb.Text = "";
                    txtcategoryname.Text = "";
                    txtsubcategoryname.Text = "";
                    txtmoqpercolor_fb.Text = "";
                    txtmoqperqty_fb.Text = "";
                    txtconstruction.Text = "";
                    txtleadingtime_fb.Text = "";
                    DataTable dtfb = new DataTable();
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    dtfb = balacc.getfbdetailsbyenquiryid("getfbdetailsbyenquiryid", Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()));
                    if (dtfb.Rows.Count > 0)
                    {
                        txtsuppliername.Text = dtfb.Rows[0]["suppliername"].ToString().ToUpper();
                        txtartno.Text = dtfb.Rows[0]["artno"].ToString().ToUpper();
                        txtcomposition.Text = dtfb.Rows[0]["composition"].ToString().ToUpper();
                        txtwidth_fb.Text = dtfb.Rows[0]["width"].ToString().ToUpper();
                        txtweight_fb.Text = dtfb.Rows[0]["weight"].ToString().ToUpper();
                        txtcategoryname.Text = dtfb.Rows[0]["categoryname"].ToString().ToUpper();
                        txtsubcategoryname.Text = dtfb.Rows[0]["subcategoryname"].ToString().ToUpper();
                        txtmoqpercolor_fb.Text = dtfb.Rows[0]["moqcol"].ToString().ToUpper();
                        txtmoqperqty_fb.Text = dtfb.Rows[0]["moqord"].ToString().ToUpper();
                        txtconstruction.Text = dtfb.Rows[0]["contruction"].ToString().ToUpper();
                        txtleadingtime_fb.Text = dtfb.Rows[0]["leadingtime"].ToString().ToUpper();

                    }

                    if (txtadminbuyerenquiry.Text.Trim() != "")
                    {
                        cossheetdetails(Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()));
                    }
                    if (txtadminbuyerenquiry.Text.Trim() != "")
                    {
                        GetMultipleFabricbyEnquiryID();
                    }

                    if (GetCheckInvoiceRegisterORNotbyBuyerEnquiryID().Equals(true))
                    {
                        pnladmin.Enabled = true;
                    }
                }
                else
                {
                    MessageBox.Show("DETAILS NOT FOUND..! PLEASE CHECK BOOKING NUMBER ");
                    txtSearchBookingNumber.Focus();
                    txtSearchBookingNumber.SelectAll();
                }

            }

        }


        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void GVENQURYDETAILSTOEXCESS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == GVENQURYDETAILSTOEXCESS.Columns["btnshowdetails1111"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(GVENQURYDETAILSTOEXCESS["styleorderitemid", e.RowIndex].Value.ToString());

                string _ETFNO = string.Empty;
                string _COLOR = string.Empty;
                _ETFNO = Convert.ToString(GVENQURYDETAILSTOEXCESS["ETFNO", e.RowIndex].Value.ToString());
                _COLOR = Convert.ToString(GVENQURYDETAILSTOEXCESS["COLOR", e.RowIndex].Value.ToString());
                txtetfno_fbexcessqty.Text = _ETFNO.ToString();
                txtcolor_fbexcessqty.Text = _COLOR.ToString();
                lblstyleorderitemd_fbexcess.Text = _id.ToString();
                pnlfbexcessqty.Visible = true;
                txtetfno_fbexcessqty.ReadOnly = true;
                txtcolor_fbexcessqty.ReadOnly = true;

                BAL_Add_Febric BALFAB = new BAL_Add_Febric();

                DataTable dt = new DataTable(); dataGridView3.DataSource = dt;
                dt = BALFAB.GetBarcodeStickerPrintbyETFandColorOnly("GetBarcodeStickerPrintbyETFandColorOnly", _ETFNO.ToString());
                if (dt.Rows.Count > 0)
                {
                    dataGridView3.DataSource = dt; Common.gridcolor2(dataGridView3);



                }

            }
        }

        private void btnbuying_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            App_Code.FabricCommitmentListbaseEnquriywise a = new FabricCommitmentListbaseEnquriywise()
            {
                buyerenquiryid = Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()),
                commitmentstatus = comboBox1.Text.Trim().ToUpper(),
                datetime = DateTime.Now,
                excessqty = Convert.ToDecimal(txtexcessqty_fbqty.Text.Trim()),
                isactive = true,
                styleorderitemid = Convert.ToInt32(lblstyleorderitemd_fbexcess.Text.Trim()),
                uom = ddluom_fbexcessqty.Text.Trim(),

            };
            context.FabricCommitmentListbaseEnquriywises.InsertOnSubmit(a);
            context.SubmitChanges();
            MessageBox.Show("DATA ENTERED SUCESSFULLY....!");
            pnlfbexcessqty.Visible = false;

            var GETDETAILS = (from x in context.FabricCommitmentListbaseEnquriywises
                              join x2 in context.styleorderitemdetails
                                 on x.styleorderitemid equals x2.styleorderitemid
                              where x.buyerenquiryid == Convert.ToInt32(txtadminbuyerenquiry.Text.Trim())
                              select new
                              {
                                  x.datetime,
                                  x2.buyerenquiryid,
                                  x2.etfno,
                                  x2.color,
                                  x.excessqty,
                                  x.commitmentstatus,

                              }).ToList();
            dataGridView2.DataSource = GETDETAILS;
            Common.gridcolor2(dataGridView2);
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


        }

        private void chkaddnewcolor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkaddnewcolor.Checked == true)
            {
                btnupdateenquiry.Text = "Add New Color";
                chkadminconversionbooking.Checked = false;

            }
            else if (chkadminconversionbooking.Checked == true)
            {
                btnupdateenquiry.Text = "Update"; chkaddnewcolor.Checked = false;
            }
        }

        private void chkadminconversionbooking_CheckedChanged(object sender, EventArgs e)
        {
            if (chkaddnewcolor.Checked == true)
            {
                btnupdateenquiry.Text = "Add New Color";
                chkadminconversionbooking.Checked = false;

            }
            else if (chkadminconversionbooking.Checked == true)
            {
                btnupdateenquiry.Text = "Update"; chkaddnewcolor.Checked = false;
            }
        }
        private void _txtetfno_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);

        }

        private void _txtetfno_Leave(object sender, EventArgs e)
        {
            //Common.LostColor(sender, e);
            //if (Common.GetFabricReferenceRegisterInDatabase("GetFabricReferenceRegisterInDatabase", _txtetfno.Text.Trim()).Equals(false))
            //{
            //    MessageBox.Show("SELECTED   " + _txtetfno.Text + " NOT REGISTER IN FABRIC DIRECTORY...");
            //    _txtetfno.Focus();
            //}

        }

        private void _txtcolor_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);


        }

        private void _txtcolor_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void _txtbcr_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void _txtbcr_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtetno_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
            if (Common.GetETNOReferenceRegisterInDatabase("GetETNOReferenceRegisterInDatabase", Convert.ToInt32(txtetno.Text.Trim())).Equals(false))
            {
                MessageBox.Show("SELECTED   " + txtetno.Text + " NOT REGISTER IN FABRIC DIRECTORY...");
                txtetno.Focus();
            }
        }

        private void txtetno_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void _txtorderqty_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void _txtorderqty_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtenquiryconsup_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtenquiryconsup_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtbuyerstylename_Leave(object sender, EventArgs e)
        {

        }

        private void txtbuyerstylename_Enter(object sender, EventArgs e)
        {

        }

        private void ddlproductnamelist_Enter(object sender, EventArgs e)
        {
        }

        private void ddlproductnamelist_Leave(object sender, EventArgs e)
        {
        }

        private void txtfbprice_merch_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtfbprice_merch_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void _txtgarmentvalue_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);

        }

        private void _txtgarmentvalue_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtdescription_merch_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtdescription_merch_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void TXTWEIGHT_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);

        }

        private void TXTWIDTH_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtkgrate_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void button14_Click_3(object sender, EventArgs e)
        {
            ////getdateonoutlookexpress();
            ////getexcell();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                DataTable dtmerge_exportexcell = new DataTable();
                dtmerge_exportexcell = (DataTable)GVBUYENQUIRYLIST.DataSource;
                string HtmlBody = ExportDatatableToHtml(dtmerge_exportexcell);
                Encoding utf16 = Encoding.GetEncoding(1254);
                byte[] output = utf16.GetBytes(HtmlBody);

                FileStream fs = new FileStream(sfd.FileName, FileMode.Create);
                BinaryWriter bw = new BinaryWriter(fs);
                bw.Write(output, 0, output.Length);
                bw.Flush();
                bw.Close();
                fs.Close();
                MessageBox.Show("Convert Export To Excell Sheet Successfully");
            }
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(GVBUYENQUIRYLIST.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < GVBUYENQUIRYLIST.Rows.Count; i++)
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

        private void _txtorderqty_TextChanged(object sender, EventArgs e)
        {
            lbltotalpcs.Text = Convert.ToString(Convert.ToDecimal(_txtorderqty.Text) * Convert.ToDecimal(txtenquiryconsup.Text));
        }

        private void _txtinitialcstid_KeyDown(object sender, KeyEventArgs e)
        {
            txtseasonyear.Text = DateTime.Now.Year.ToString();
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable(); BAL_booking bal = new BAL_booking();
                dt = bal.GetTrimsCstListbyid("getbuerInitialCstbyid11", Convert.ToInt32(_txtinitialcstid.Text.Trim()));
                if (dt.Rows.Count > 0)
                {

                    txtdescription_merch.Text = dt.Rows[0]["DESCRIPTION"].ToString();
                    ddlproductnamelist.Text = dt.Rows[0]["PRODUCTNAME"].ToString();
                    BIND_BRANDNAME();
                    TXTBRANDNAME.Text = dt.Rows[0]["Brandname"].ToString();
                    txtetno.Text = dt.Rows[0]["etno"].ToString();
                    _txtetfno.Text = dt.Rows[0]["etfno"].ToString();

                    txtenquiryconsup.Text = dt.Rows[0]["usage"].ToString();
                    txtfbprice_merch.Text = dt.Rows[0]["gmtfab"].ToString();
                    _txtorderqty.Text = dt.Rows[0]["moqperorder"].ToString();
                    TXTSEASON.Text = dt.Rows[0]["season"].ToString();
                    _txtgarmentvalue.Text = dt.Rows[0]["finalquote"].ToString();

                    textBox1.Text = "MTR";
                    if (Convert.ToBoolean(dt.Rows[0]["ismtr"].ToString()) == false)
                    {
                        textBox1.Text = "KGS";
                    }

                    cmbenquirytype.Text = "BOOKING ENQUIRY";

                }


            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                pnladmin.Enabled = true;
                erpdbDataContext context = new erpdbDataContext();
                var getbookno = (from x in context.generatepos
                                 join x2 in context.styleorderitemdetails
                                 on x.bookno equals x2.styleorderid.Value.ToString()
                                 where x.pono == Convert.ToString(textBox2.Text.Trim())
                                 select new
                                 {
                                     x2.buyerenquiryid
                                 }).ToList();
                if (getbookno.Count() > 0)
                {
                    txtadminbuyerenquiry.Text = getbookno[0].buyerenquiryid.Value.ToString();

                    getdetailsaddmin();

                    txtsuppliername.Text = "";
                    txtartno.Text = "";
                    txtcomposition.Text = "";
                    txtwidth_fb.Text = "";
                    txtweight_fb.Text = "";
                    txtcategoryname.Text = "";
                    txtsubcategoryname.Text = "";
                    txtmoqpercolor_fb.Text = "";
                    txtmoqperqty_fb.Text = "";
                    txtconstruction.Text = "";
                    txtleadingtime_fb.Text = "";
                    DataTable dtfb = new DataTable();
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    dtfb = balacc.getfbdetailsbyenquiryid("getfbdetailsbyenquiryid", Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()));
                    if (dtfb.Rows.Count > 0)
                    {
                        txtsuppliername.Text = dtfb.Rows[0]["suppliername"].ToString().ToUpper();
                        txtartno.Text = dtfb.Rows[0]["artno"].ToString().ToUpper();
                        txtcomposition.Text = dtfb.Rows[0]["composition"].ToString().ToUpper();
                        txtwidth_fb.Text = dtfb.Rows[0]["width"].ToString().ToUpper();
                        txtweight_fb.Text = dtfb.Rows[0]["weight"].ToString().ToUpper();
                        txtcategoryname.Text = dtfb.Rows[0]["categoryname"].ToString().ToUpper();
                        txtsubcategoryname.Text = dtfb.Rows[0]["subcategoryname"].ToString().ToUpper();
                        txtmoqpercolor_fb.Text = dtfb.Rows[0]["moqcol"].ToString().ToUpper();
                        txtmoqperqty_fb.Text = dtfb.Rows[0]["moqord"].ToString().ToUpper();
                        txtconstruction.Text = dtfb.Rows[0]["contruction"].ToString().ToUpper();
                        txtleadingtime_fb.Text = dtfb.Rows[0]["leadingtime"].ToString().ToUpper();

                    }

                    if (txtadminbuyerenquiry.Text.Trim() != "")
                    {
                        cossheetdetails(Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()));
                    }
                    if (txtadminbuyerenquiry.Text.Trim() != "")
                    {
                        GetMultipleFabricbyEnquiryID();
                    }

                    if (GetCheckInvoiceRegisterORNotbyBuyerEnquiryID().Equals(true))
                    {
                        pnladmin.Enabled = true;
                    }


                }
                else
                {
                    MessageBox.Show("DETAILS NOT FOUND..! PLEASE CHECK BOOKING NUMBER ");
                    txtSearchBookingNumber.Focus();
                    txtSearchBookingNumber.SelectAll();
                }
            }


        }

        private void btnAddNewPrice_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            priceoption a = new priceoption()
            {
                priceoption1 = _txtaddnewprice.Text.Trim().ToUpper(),
                datetime = DateTime.Now,
                regid = Common.UserID,

            };
            context.priceoptions.InsertOnSubmit(a);
            context.SubmitChanges();

            var getpricceoption = (from x in context.priceoptions
                                   select x).ToList();
            if (getpricceoption.Count() > 0)
            {
                gvPrice.DataSource = getpricceoption;
                Common.gridcolor2(gvPrice);

                cmbpriceoption.DataSource = getpricceoption;
                cmbpriceoption.DisplayMember = "priceoption1";
                cmbpriceoption.ValueMember = "priceoption1";
            }
        }

        private void gvPrice_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAddFcy_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            obj.Factoryname = txtfactoryname.Text.Trim().ToUpper();
            obj.CompanyAddress = txtAddress.Text.Trim().ToUpper();
            obj.IsActive = true;
            obj.Datetime = DateTime.Now;
            obj.Regid = Common.UserID;
            try
            {
                bal.Insert_FactoryProfile("Insert_FactoryProfile", obj);
                bind_fcylist();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void txtbuyusage_admin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtcostusage_admin.Focus();
                txtcostusage_admin.SelectAll();
            }
        }

        private void txtcostusage_admin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtcmvalue_admin.Focus();
                txtcmvalue_admin.SelectAll();
            }
        }
        
        private void txttmval_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtshippingval.Focus();
                txtshippingval.SelectAll();
            }
        }

        private void txtoverheadval_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtfinanceval.Focus();
                txtfinanceval.SelectAll();
            }
        }

        private void txtfinanceval_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtwstageval.Focus();
                txtwstageval.SelectAll();
            }
        }

        private void txtwstageval_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txttestingval.Focus();
                txttestingval.SelectAll();
            }
        }

        private void txttestingval_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtfrieghtval.Focus();
                txtfrieghtval.SelectAll();
            }
        }

        private void txtfrieghtval_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtduty.Focus();
                txtduty.SelectAll();
            }
        }

        private void txtduty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtemtval.Focus();
                txtemtval.SelectAll();
            }
        }

        private void txtemtval_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _txtwashing.Focus();
                _txtwashing.SelectAll();
            }
        }

        private void txtncr_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtdiscount.Focus();
                txtdiscount.SelectAll();
            }
        }

        private void txtdiscount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtconvertvalue.Focus();
                txtconvertvalue.SelectAll();
            }
        }

        private void cmbpriceoption_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label35_Click(object sender, EventArgs e)
        {

        }

        private void label36_Click(object sender, EventArgs e)
        {

        }

        private void label37_Click(object sender, EventArgs e)
        {

        }

        private void label38_Click(object sender, EventArgs e)
        {

        }

        private void _txtwashing_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void label127_Click(object sender, EventArgs e)
        {

        }

        private void _txtembro_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void label130_Click(object sender, EventArgs e)
        {

        }

        private void _txtAdditionalFeature_TextChanged(object sender, EventArgs e)
        {
            GMCOSTLIST();
        }

        private void label131_Click(object sender, EventArgs e)
        {

        }

        private void label42_Click(object sender, EventArgs e)
        {

        }

        private void _txtwashing_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _txtembro.Focus();
                _txtembro.SelectAll();
            }
        }

        private void _txtembro_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _txtAdditionalFeature.Focus();
                _txtAdditionalFeature.SelectAll();
            }
        }

        private void _txtAdditionalFeature_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtncr.Focus();
                txtncr.SelectAll();
            }
        }

        private void button15_Click_1(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            bal.UpdateCmValueOnly("UpdateCmValueOnly", Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()), ddlfcy_cmvalue_costing_currenty.Text.Trim(), txtfcy_cmvalue_costing.Text.Trim());
            MessageBox.Show("FACTORY CM VALUE ONLY UPDATE ONLY");
        }

        private void txtcmvalue_admin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtgmtval_admin.Focus();
                txtgmtval_admin.SelectAll();
            }

        }

        private void GVBUYENQUIRYLIST_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = GVBUYENQUIRYLIST.Rows[e.RowIndex];


            if (Convert.ToInt32(tblrow.Cells["Days"].Value) >= 30)
            {
                //tblrow.DefaultCellStyle.BackColor = Color.Green;
                //tblrow.DefaultCellStyle.ForeColor = Color.Black;
                GVBUYENQUIRYLIST.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.OrangeRed;

            }

        }

        private void txtgmtval_admin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                ddlcurren_admin.Focus();
                ddlcurren_admin.SelectAll();
            }
        }

        private void ddlcurren_admin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtadminfbprice.Focus();
                txtadminfbprice.SelectAll();
            }
        }

        private void txtadminfbprice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtadminfbpriceuom.Focus();
                txtadminfbpriceuom.SelectAll();
            }
        }

        private void txtadminfbpriceuom_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                TXTWIDTH.Focus();
                TXTWIDTH.SelectAll();
            }
        }

        private void TXTWIDTH_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                TXTWEIGHT.Focus();
                TXTWEIGHT.SelectAll();
            }
        }

        private void TXTWEIGHT_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtkgrate.Focus();
                txtkgrate.SelectAll();
            }
        }

        private void txtkgrate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                dtpfbdate_admin.Focus();
                //dtpfbdate_admin.SelectAll();
            }
        }

        private void dtpgmtdate_admin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txttmval.Focus();
                txttmval.SelectAll();
            }
        }

        private void dtpfbdate_admin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                dtpgmtdate_admin.Focus();
               // dtpgmtdate_admin.SelectAll();
            }
        }

        private void txtconvertvalue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtmargine.Focus();
                txtmargine.SelectAll();
            }
        }

        private void txtmargine_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtgmtcstval.Focus();
                txtgmtcstval.SelectAll();
            }
        }

        private void txtgmtcstval_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                rbtdivid.Focus();
                //rbtdivid.SelectAll();
            }
        }

        private void rbtdivid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                cmbpriceoption.Focus();
                cmbpriceoption.SelectAll();
            }
        }

        private void rbtmultiply_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                cmbpriceoption.Focus();
                cmbpriceoption.SelectAll();
            }
        }

        private void txtindiaprice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                cmbportofdischarge.Focus();
                cmbportofdischarge.SelectAll();
            }
        }

        private void txtconditin_admin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                button12.Focus();
                //button12.SelectAll();
            }
        }

        private void cmbportofdischarge_KeyDown(object sender, KeyEventArgs e)
        {
            
            if (e.KeyCode == Keys.Enter)
            {

                txtconditin_admin.Focus();
                txtconditin_admin.SelectAll();
            }
        }

        private void cmbpriceoption_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (ddlfactory_costing.Text.ToUpper() == "INDIA")
                {
                    txtindiaprice.Focus();
                    txtindiaprice.SelectAll();
                }
                else
                {
                    txtconditin_admin.Focus();
                    txtconditin_admin.SelectAll();
                }
            }
        }
  
    }

}
