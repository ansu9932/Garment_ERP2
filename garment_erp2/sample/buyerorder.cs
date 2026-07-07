using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Mail;
using garment_erp2.App_Code;

namespace garment_erp2.sample
{
    public partial class buyerorder : Form
    {
        App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
        Int32 _styleoreritemid = 0;
        public Int32 _bookno = 0;
        public string mode = "";
        public buyerorder()
        {
            InitializeComponent();
        }

        private void buyerorder_Load(object sender, EventArgs e)
        {
            if (mode == "EDIT")
            {
                GETBOOKINGDETAILSBYBOOKNO();
                bind_currencyname();
                file_color_qty_EDIT();
            }
            else
            {
                bind_brandname();
                bind_season();
                BIND_PRODUCTNAME();
                bind_testedcomposition();
                bind_handloomref();
                bind_finishingref();
                control_tabindex();
                bind_currencyname();
                file_color_qty();
                ddlbrandname1.Focus(); getsampleallocationlistbybrandname();
            }
            txtfactoryname.Text = Common.Factoryname;
        }
        public void getsampleallocationlistbybrandname()
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.getsampleallocationlistbybrandname("getsampleallocationlistbybrandname", ddlbrandname1.Text.Trim().ToUpper());
            gvAutoSmple.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvAutoSmple.DataSource = dt;
                Common.gridcolor2(gvAutoSmple);
            }

        }
        public void bind_finishingref()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getbrandname = (from x in context.styleordernumbers
                                where x.fabricfinishref != null && x.regid == Common.UserID
                                select new
                                {
                                    x.fabricfinishref
                                }).Distinct().ToList();

            if (getbrandname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getbrandname.Count(); i++)
                {

                    loc1.Insert(i, getbrandname[i].fabricfinishref.ToString());
                    _txthandloomref.AutoCompleteCustomSource = loc1;
                }


            }
            else { _txthandloomref.AutoCompleteCustomSource.Clear(); }
        }
        public void bind_handloomref()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getbrandname = (from x in context.styleordernumbers
                                where x.handloomref != null && x.regid == Common.UserID
                                select new
                                {
                                    x.handloomref
                                }).Distinct().ToList();

            if (getbrandname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getbrandname.Count(); i++)
                {

                    loc1.Insert(i, getbrandname[i].handloomref.ToString());
                    _txthandloomref.AutoCompleteCustomSource = loc1;
                }


            }
            else { _txthandloomref.AutoCompleteCustomSource.Clear(); }
        }
        public void bind_testedcomposition()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getbrandname = (from x in context.styleordernumbers
                                where x.testedcomposition != null && x.regid == Common.UserID
                                select new
                                {
                                    x.testedcomposition
                                }).Distinct().ToList();

            if (getbrandname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getbrandname.Count(); i++)
                {

                    loc1.Insert(i, getbrandname[i].testedcomposition.ToString());
                    _txtcomposition.AutoCompleteCustomSource = loc1;
                }

            }
            else { _txtcomposition.AutoCompleteCustomSource.Clear(); }
        }
        public void BIND_PRODUCTNAME()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getbrandname = (from x in context.styleordernumbers
                                where x.productname != null && x.regid == Common.UserID
                                select new
                                {
                                    x.productname
                                }).Distinct().ToList();

            if (getbrandname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getbrandname.Count(); i++)
                {

                    loc1.Insert(i, getbrandname[i].productname.ToString());
                    txtproductname.AutoCompleteCustomSource = loc1;
                }


            }
            else { txtproductname.AutoCompleteCustomSource.Clear(); }
        }
        public void bind_season()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getbrandname = (from x in context.styleordernumbers
                                where x.season != null && x.regid == Common.UserID
                                select new
                                {
                                    x.season
                                }).Distinct().ToList();

            if (getbrandname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getbrandname.Count(); i++)
                {

                    loc1.Insert(i, getbrandname[i].season.ToString());
                    txtseason1.AutoCompleteCustomSource = loc1;
                }


            }
            else { txtseason1.AutoCompleteCustomSource.Clear(); }
        }
        private void bind_brandname()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getbrandname = (from x in context.styleordernumbers
                                where x.brandname != null && x.regid == Common.UserID
                                select new
                                {
                                    x.brandname
                                }).Distinct().ToList();

            if (getbrandname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getbrandname.Count(); i++)
                {

                    loc1.Insert(i, getbrandname[i].brandname.ToString());
                    ddlbrandname1.AutoCompleteCustomSource = loc1;
                }


            }
            else { ddlbrandname1.AutoCompleteCustomSource.Clear(); }
        }


        private void bind_currencyname()
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var query1 = (from x in context.currencydetails
            //              orderby x.currencyid descending
            //              select new
            //              {
            //                  x.currencyid,
            //                  x.currencyname,
            //              }).ToList();

            //ddlcurrency1.DataSource = query1;
            //ddlcurrency1.DisplayMember = "currencyname";
            //ddlcurrency1.ValueMember = "currencyid";

        }

        private void control_tabindex()
        {
            ddlbrandname1.TabIndex = 0;
            txtseason1.TabIndex = 1;
            txtproductname.TabIndex = 2;
            txtetno1.TabIndex = 3;
            _txtbuyeremref.TabIndex = 4;
            _txtfinishingref.TabIndex = 5;
            _txtcomposition.TabIndex = 6;
            _txthandloomref.TabIndex = 7;
            GBFABRIC.TabIndex = 8;
            //_txtbuyerorderno.TabIndex = 9;
            //_txtbuyerstyleno.TabIndex = 10;
            //_txtbuyercode.TabIndex = 11;
            //_txtetfno.TabIndex = 12;
            //_txtcolor.TabIndex = 13;
            //_txtbcr.TabIndex = 14;
            //_txtorderqty.TabIndex = 15;
            //_txtgarmentvalue.TabIndex = 16;
            //ddlcurrency1.TabIndex = 17;
            //_txtgmtdeleverydate.TabIndex = 18;
            //groupBox1.TabIndex = 19;
            //btnaddqtycolorwise.TabIndex = 20;
            //btnclearcolorwiseqty.TabIndex = 21;
            gvorderchart.TabIndex = 9;
            ddlshipby.TabIndex = 10;
            ddldeleveryterms.TabIndex = 11;
            txtfactoryname.TabIndex = 12;
            txtotherref.TabIndex = 13;
            txtremark.TabIndex = 14;
            ddlbrandname1.TabIndex = 15;
            //btnedit.Enabled = true;
        }

        private void GBFABRIC_Enter(object sender, EventArgs e)
        {

        }
        private bool Validation_Colorwiseqty()
        {
            bool flag = false;

            try
            {

                //if (_txtbuyerstyleno.Text.ToString().Trim() == "" || _txtbuyerstyleno.Text.ToString().Trim() == null)
                //{
                //    MessageBox.Show("Required Styleno Number!"); _txtbuyerstyleno.Focus();
                //}
                //else if (_txtetfno.Text.ToString().Trim() == "" || _txtetfno.Text.ToString().Trim() == null)
                //{
                //    MessageBox.Show("Required ETFNO!"); _txtetfno.Focus();
                //}
                //else if (_txtcolor.Text.ToString().Trim() == "" || _txtcolor.Text.ToString().Trim() == null)
                //{
                //    MessageBox.Show("Required Color !"); _txtcolor.Focus();
                //}
                //else if (_txtbcr.Text.ToString().Trim() == "" || _txtbcr.Text.ToString().Trim() == null)
                //{
                //    MessageBox.Show("Required Buyer Color Reference!"); _txtbcr.Focus();
                //}
                //else if (_txtorderqty.Text.ToString().Trim() == "" || _txtorderqty.Text.ToString().Trim() == null)
                //{
                //    MessageBox.Show("Required OrderQty!"); _txtorderqty.Focus();
                //}
                //else if (_txtgarmentvalue.Text.ToString().Trim() == "" || _txtgarmentvalue.Text.ToString().Trim() == null)
                //{
                //    MessageBox.Show("Required GarmentValue!"); _txtgarmentvalue.Focus();
                //}
                //else if (ddlcurrency1.Text.Trim() == "" || ddlcurrency1.Text.Trim() == null)
                //{ MessageBox.Show("Required Currencyname!", "Error"); ddlcurrency1.Focus(); }

                if (txtetno1.Text.Trim() == "" || txtetno1.Text.Trim() == null || txtetno1.Text.Trim() == "0")
                { MessageBox.Show("ZERO VALUE NOT ALLOWED ,REQUIRED ET NO !", "Error"); txtetno1.Focus(); }

                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }


        private bool Validation_Enquiry_Closed()
        {
            bool flag = false;

            try
            {
                //BAL_booking bal = new BAL_booking();
                BAL_MASTERCHART bal = new BAL_MASTERCHART();
                DataTable dt = new DataTable();
                dt = null;
                if (txtbuyerenquiryno.Text.Trim() == "0")
                {
                    MessageBox.Show("ZERO VALUE NOT ALLOWED..!PLEASE MENTION VALID ENQUIRY NUMBER ", "ENQUIRY ALERT", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtbuyerenquiryno.Focus();
                    flag = false;
                }
                else
                {
                    dt = bal.checkenquiryclosedornobyid("checkenquiryclosedornobyid", Convert.ToInt32(txtbuyerenquiryno.Text), Convert.ToInt32(Common.UserID));
                    if (dt.Rows.Count > 0)
                    {
                        flag = true;
                    }
                    else
                    {
                        DataTable dt1 = new DataTable();
                        dt1 = bal.checkenquiryclosedornobyid1("checkenquiryclosedornobyid1", Convert.ToInt32(txtbuyerenquiryno.Text));
                        if (dt1.Rows.Count > 0)
                        {
                            flag = false;
                            MessageBox.Show(txtbuyerenquiryno.Text.Trim() + " ENQUIRY ALREADY GENERATED BOOKING NUMBER  " + dt1.Rows[0][0].ToString() + " by  " + dt1.Rows[0][1].ToString() + " ", "Information ENQUIRY", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtbuyerenquiryno.Focus();

                        }
                        else
                        {
                            flag = false;
                            MessageBox.Show(txtbuyerenquiryno.Text.Trim() + " ENQUIRY NOT CLOSED , CONTACT AUTHORIZED PERSON...!! ", "ENQUIRY :: ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtbuyerenquiryno.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private bool Validation_Booking()
        {
            bool flag = false;

            try
            {
                context = new erpdbDataContext();

                var all = (from x in context.styleorderitemdetails
                           where x.styleorderid == 0 && x.regid == Common.UserID
                           select x).ToList();
                if (all.Count() > 0)
                {

                    if (ddlbrandname1.Text.ToString().Trim() == "" || ddlbrandname1.Text.ToString().Trim() == null)
                    {
                        MessageBox.Show("Required Brandname!"); ddlbrandname1.Focus();
                    }
                    else if (txtseason1.Text.Trim() == "" || txtseason1.Text.Trim() == null)
                    { MessageBox.Show("Required Season!", "Error"); txtseason1.Focus(); }

                    else if (txtetno1.Text.Trim() == "" || txtetno1.Text.Trim() == null)
                    { MessageBox.Show("Required ET NO!", "Error"); txtetno1.Focus(); }

                    else if (_txtbuyeremref.Text.Trim() == "" || _txtbuyeremref.Text.Trim() == null)
                    { MessageBox.Show("Required Buyer EM Ref!", "Error"); _txtbuyeremref.Focus(); }

                    else if (_txtfinishingref.Text.Trim() == "" || _txtfinishingref.Text.Trim() == null)
                    { MessageBox.Show("Required Finishing Ref!", "Error"); _txtfinishingref.Focus(); }

                    else if (_txthandloomref.Text.Trim() == "" || _txthandloomref.Text.Trim() == null)
                    { MessageBox.Show("Required Handloomref!", "Error"); _txthandloomref.Focus(); }

                    else if (ddlshipby.Text.Trim() == "" || ddlshipby.Text.Trim() == null)
                    { MessageBox.Show("Required Shipby!", "Error"); ddlshipby.Focus(); }

                    else if (ddldeleveryterms.Text.Trim() == "" || ddldeleveryterms.Text.Trim() == null)
                    { MessageBox.Show("Required delevery terms!", "Error"); ddldeleveryterms.Focus(); }

                    else if (txtremark.Text.Trim() == "" || txtremark.Text.Trim() == null)
                    { MessageBox.Show("Required Remark!", "Error"); txtremark.Focus(); }


                    else if (txtbuyeremaildetails.Text.Trim() == "" || txtbuyeremaildetails.Text.Trim() == null)
                    { MessageBox.Show("Required BuyerEM Details!", "Error"); txtbuyeremaildetails.Focus(); }

                    else
                    {
                        flag = true;
                    }
                }
                else
                {
                    MessageBox.Show("please enter color wise qty!", "Error");
                    //_txtbuyerorderno.Focus();
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void btnbooking_Click(object sender, EventArgs e)
        {
            //add booking......
            if (Validation_Booking().Equals(true))
            {


                styleordernumber o = new styleordernumber()
                {
                    brandcode = ddlbrandname1.Text,
                    brandname = ddlbrandname1.Text,
                    deleveryterms = ddldeleveryterms.Text,
                    date = DateTime.Now.ToString("dd/MMM/yyyy").ToUpper(),
                    etno = txtetno1.Text,
                    factoryname = getfactoryname(Convert.ToInt32(Common.fcyid)),
                    otherreference = txtotherref.Text.ToUpper(),
                    productname = txtproductname.Text.ToUpper(),
                    regid = Common.UserID,
                    season = txtseason1.Text.ToUpper(),
                    shipby = ddlshipby.Text,
                    buyeremref = _txtbuyeremref.Text.Trim().ToUpper(),
                    fabricfinishref = _txtfinishingref.Text.Trim().ToUpper(),
                    handloomref = _txthandloomref.Text.Trim().ToUpper(),
                    testedcomposition = _txtcomposition.Text.Trim().ToUpper(),
                    username = Common.username1,
                    remark = txtremark.Text.Trim().ToUpper(),
                    isfreez = "NO",
                    lastupdatedate = null,
                    bomclosingdate = (Convert.ToDateTime(DateTime.Now.ToString("dd/MMM/yyyy")).AddDays(8).ToString("dd/MMM/yyyy")),
                    bomlockdate = (Convert.ToDateTime(DateTime.Now.ToString("dd/MMM/yyyy")).AddDays(16).ToString("dd/MMM/yyyy")),
                    bomstatus = "OPEN",
                    bookingconfstatus = "APPROVED",
                    buyeremrefdetails = txtbuyeremaildetails.Text.Trim().ToUpper(),


                };
                context.styleordernumbers.InsertOnSubmit(o);
                context.SubmitChanges();
                if (o.styleorderid > 0)
                {
                    var getupdateorder = (from x in context.styleorderitemdetails
                                          where (x.styleorderid == 0 && x.buyerenquiryid == Convert.ToInt32(txtbuyerenquiryno.Text))
                                          select x).ToList();
                    if (getupdateorder.Count() > 0)
                    {
                        foreach (styleorderitemdetail s in getupdateorder)
                        {
                            s.styleorderid = o.styleorderid;
                            context.SubmitChanges();

                        }
                    }

                    var updatenumber = (from x in context.styleordernumbers
                                        where x.styleorderid == o.styleorderid
                                        select x).ToList();
                    if (updatenumber.Count() > 0)
                    {
                        foreach (styleordernumber s1 in updatenumber)
                        {
                            s1.brandcodeorderid = o.brandcode + "/" + o.styleorderid;
                            context.SubmitChanges();

                        }
                    }


                    MessageBox.Show(o.styleorderid + "  BOOKING NUMBER GENERATED");

                    MessageBox.Show("Dear  " + Common.Username1.ToUpper() + " Booking no # " + o.styleorderid + " Confirmed/APPROVED ALSO ON ENQUIRY STAGE  .... ?", "Booking ConFirmation?", MessageBoxButtons.OK);
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;
                    dt = bal._bookingConfirmation("updatebookingconfirmation", Convert.ToInt32(o.styleorderid), "1. NEED - BOM -TO BE READY WITHIN 7 DAYS WITH FULL USAGE -COSTING FOR APPROVAL.", txtcmvalue.Text.Trim(), Convert.ToInt32(lblconfirmeduserid.Text.Trim()));
                    DataTable dt2 = new DataTable();
                    dt2 = bal.updatecmvalbuyerenquiryid("updatecmvalbuyerenquiryid", Convert.ToInt32(txtbuyerenquiryno.Text), Convert.ToDecimal(txtcmvalue.Text.Trim()));

                    //BAL_booking BALAPPROVAL = new BAL_booking();

                    //DataTable dtord = new DataTable();

                    //dtord = BALAPPROVAL.BIND_HISTRYaPPROVALpROCESSBYID("styleorderitemdetailsprocessApproval", Convert.ToInt32(o.styleorderid));
                    //if (dtord.Rows.Count > 0)
                    //{
                    //    for (int i = 0; i < dtord.Rows.Count; i++)
                    //    {
                    //        BALAPPROVAL.styleorderitemdetailsprocessApproval("styleorderitemdetailsprocessApproval", Convert.ToInt32(dtord.Rows[i]["styelroderitemid"].ToString()), 1, "", DateTime.Now, Common.Username1);
                    //        BALAPPROVAL.styleorderitemdetailsprocessApproval("styleorderitemdetailsprocessApproval", Convert.ToInt32(dtord.Rows[i]["styelroderitemid"].ToString()), 2, "", DateTime.Now, Common.Username1);
                    //        BALAPPROVAL.styleorderitemdetailsprocessApproval("styleorderitemdetailsprocessApproval", Convert.ToInt32(dtord.Rows[i]["styelroderitemid"].ToString()), 3, "", DateTime.Now, Common.Username1);

                    //    }
                    //}
                    //bind_styleordernumber();
                    gvorderchart.DataSource = null;
                    Clear();
                }
            }

        }
        public string getfactoryname(Int32 _fcyid)
        {
            context = new erpdbDataContext();
            var getfcname = (from x in context.factorydetails
                             where x.fcyid == _fcyid
                             select new
                             {
                                 x.factoryname
                             }).ToList();
            return getfcname[0].factoryname;

        }
        public void sendEMailThroughOUTLOOK(Int32 _bookno, string senderemailid)
        {
            erpdbDataContext context = new erpdbDataContext();
            Common c = new Common();
            var query1 = (from x in context.styleorderitemdetails
                          join x2 in context.styleordernumbers
                          on x.styleorderid equals x2.styleorderid
                          join x3 in context.createbomdetails
                          on x.styleorderitemid equals x3.styleorderitemid
                          join x4 in context.trimssubcategorydetails
                          on x3.trimssubcategoryid equals x4.trimssubcategoryid
                          where x.styleorderid == _bookno
                          select new
                          {
                              //x.subcategoryname,
                              x4.subcategoryname,
                              x.etfno,
                              x.color,
                              x.buyercolorref,
                              bookno = x2.styleorderid,
                              x2.date,
                              x2.brandname,
                              x2.season,
                              //x2.garmentdeliverdate,
                              x.garmentdeleverydate,
                              //x2.fabricrequiredinhousedate,
                              x.fabricrequirdinhousedate,
                              //x.fabricinunit,
                              fabricinunit = x3.unitinqty,
                              x3.totalqty,
                              purchasestatus = x3.status,
                              USERNAME = c.GetUserName(x2.regid.Value.ToString()),
                          }).ToList();

            if (query1.Count() > 0)
            {
                List<string> ls = new List<string>();
                string _subcategoryname = query1[0].subcategoryname;
                string _brandname = query1[0].brandname;
                string _etfno = query1[0].etfno;
                Int32 _orderqty = Convert.ToInt32(query1[0].totalqty);
                string _fabricinunit = query1[0].fabricinunit;
                string _season = query1[0].season;
                string _gmt = query1[0].garmentdeleverydate;
                string _fabricinhousedate = query1[0].fabricrequirdinhousedate;
                string _buyercolorreference = query1[0].buyercolorref;
                string _color = query1[0].color;
                string _pstat = query1[0].purchasestatus;
                string _uname = query1[0].USERNAME;
                string _var = string.Empty;
                string _var1 = string.Empty;
                for (int i = 0; i < query1.Count(); i++)
                {
                    if (i == 0)
                    {
                        _var = "ETF NO " + query1[i].etfno + "<br/> COLOR " + query1[i].color + "<br/>  BUYER COLOR REF " + query1[i].buyercolorref + "<br/>  TOTAL  QTY " + query1[i].totalqty + "<br/>  UNIT IN QTY " + query1[i].fabricinunit;
                        _var1 = _var;
                    }
                    else
                    {
                        _var = "ETF NO " + query1[i].etfno + "<br/> COLOR " + query1[i].color + "<br/>  BUYER COLOR REF " + query1[i].buyercolorref + "<br/>  TOTAL QTY " + query1[i].totalqty + "<br/>  UNIT IN QTY " + query1[i].fabricinunit;

                        _var1 = "<br/>   &&  " + _var;
                    }
                }

                SmtpClient server = new SmtpClient();
                server.Port = 587;
                server.EnableSsl = true;
                server.Host = "smtp.fashions4ever.ae";
                server.Credentials = new System.Net.NetworkCredential("erp@fashions4ever.ae", "sohel007");
                //server.UseDefaultCredentials = false;
                //senderemailid
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("erp@fashions4ever.ae");

                mail.To.Add(senderemailid + "," + "merchandising3@eurotrs.ae");
                mail.CC.Add("euro_trs@emirates.net.ae");

                mail.Subject = "ERP - FABRIC BOOKING DETAILS";
                mail.Body = "<html><body><p><font color=blue>ERP - FABRIC BOOKING</font></p><br>"
                  + "<font color=blue>"
                  + "<table border=1>"
                  + "<tr><td>Brand Name:</td><td>" + _brandname + "</td></tr>"
                  + "<tr><td>BOOK NO:</td><td> " + _bookno + " </td></tr>"
                  + "<tr><td>Fabric Type :</td><td>" + _subcategoryname + "</td></tr>"
                  + "<tr><td>Season:</td><td>" + _season + "</td></tr>"
                  + "<tr><td>Garment Deliver Date:</td><td>" + _gmt + "</td></tr>"
                  + "<tr><td>Fabric IN HOUSE DATE:</td><td>" + _fabricinhousedate + "</td></tr>"
                  + "<tr><td>DESCRIP TION:</td><td>" + _var1 + "</td></tr>"
                  + "<tr><td>USERNAME:</td><td>" + _uname + "</td></tr>"
                  + "<tr><td colospan=2>THIS MAIL SENT(AUTO) FROM ERP SYSTEM</td></tr></ul></b></font></body></html>";


                mail.IsBodyHtml = true;

                try
                {
                    server.Send(mail);
                    //lblmessage1.Text = "SENT";
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        private void Clear_Color()
        {
            //_txtbuyerorderno.Text = "";
            //_txtbuyerstyleno.Text = "";
            //_txtbuyercode.Text = "";
            //_txtetfno.Text = "";
            //_txtcolor.Text = "";
            //_txtbcr.Text = "";
            //_txtorderqty.Text = "";
            //_txtgarmentvalue.Text = "";
            //ddlcurrency1.Text = "";
            //_txtgmtdeleverydate.Text = "";

        }
        private void Clear()
        {
            ddlbrandname1.Text = "";
            txtseason1.Text = "";
            txtproductname.Text = "";
            txtetno1.Text = "";
            _txtbuyeremref.Text = "";
            _txtfinishingref.Text = "";
            _txtcomposition.Text = "";
            _txthandloomref.Text = "";
            GBFABRIC.Text = "";
            //_txtbuyerorderno.Text = "";
            //_txtbuyerstyleno.Text = "";
            //_txtbuyercode.Text = "";
            //_txtetfno.Text = "";
            //_txtcolor.Text = "";
            //_txtbcr.Text = "";
            //_txtorderqty.Text = "";
            //_txtgarmentvalue.Text = "";
            //ddlcurrency1.Text = "";
            //_txtgmtdeleverydate.Text = "";
            //groupBox1.Text = "";
            //btnaddqtycolorwise.Text = "";
            //btnclearcolorwiseqty.Text = "";
            gvorderchart.Text = "";
            ddlshipby.Text = "";
            ddldeleveryterms.Text = "";
            txtfactoryname.Text = "";
            txtotherref.Text = "";
            txtremark.Text = "";
            ddlbrandname1.Focus();
            //btnaddqtycolorwise.Text = "&Add";
            //btnclearcolorwiseqty.Text = "&Clear";
            btnbooking.Text = "&Booking";
            btnclear.Text = "Clear";
            txtbuyeremaildetails.Text = "";
            txtcmvalue.Text = "";
            txtconfirmusername.Text = "";
            lblconfirmeduserid.Text = "0";
        }

        private void btnaddqtycolorwise_Click(object sender, EventArgs e)
        {
            //decimal _conversionvalue = decimal.Zero;

            //string _stockstatus = string.Empty;
            //if (rbtonetoone.Checked == true) { _stockstatus = rbtonetoone.Text; }
            ////if (rbtnforcastbookno.Checked == true) { _stockstatus = rbtnforcastbookno.Text; }
            //if (rbtprogrammebooking.Checked == true) { _stockstatus = rbtprogrammebooking.Text; }
            //if (Validation_Colorwiseqty().Equals(true))
            //{
            //    if (ddlcurrency1.Text == "AED")
            //    {
            //        _conversionvalue = Convert.ToDecimal(_txtgarmentvalue.Text);
            //    }
            //    else
            //    {
            //        _conversionvalue = Common.Get_currencyconversion(ddlcurrency1.Text);
            //        _conversionvalue = _conversionvalue * Convert.ToDecimal(_txtgarmentvalue.Text);
            //    }
            //    if (btnaddqtycolorwise.Text == "&Add")
            //    {
            //        styleorderitemdetail item = new styleorderitemdetail()
            //        {
            //            buyercolorref = _txtbcr.Text.ToUpper(),
            //            buyerorderno = _txtbuyerorderno.Text.ToUpper(),
            //            buyerstyleno = _txtbuyerstyleno.Text.ToUpper(),
            //            color = _txtcolor.Text.ToUpper(),
            //            buyercode = _txtbuyercode.Text.Trim().ToUpper(),
            //            currencyname = ddlcurrency1.Text,
            //            currencyid = Convert.ToInt32(ddlcurrency1.SelectedValue.ToString()),
            //            etfno = _txtetfno.Text,
            //            garmentdeleverydate = (Convert.ToDateTime(_txtgmtdeleverydate.Text).ToString("dd/MMM/yyyy")).ToUpper(),
            //            garmentvalue = Convert.ToDecimal(_txtgarmentvalue.Text),
            //            orderqty = Convert.ToInt32(_txtorderqty.Text),
            //            intodate = (Convert.ToDateTime(_txtgmtdeleverydate.Text).AddMonths(1).ToString("dd/MMM/yyyy")),
            //            fabricrequirdinhousedate = (Convert.ToDateTime(_txtgmtdeleverydate.Text).AddDays(-70).ToString("dd/MMM/yyyy")),
            //            plandate = (Convert.ToDateTime(_txtgmtdeleverydate.Text).AddDays(-15).ToString("dd/MMM/yyyy")),
            //            regid = Common.UserID,
            //            username = Common.Username1,
            //            styleorderid = 0,
            //            bookingstatus = _stockstatus,
            //            hit_qty = Convert.ToInt32(_txtorderqty.Text),
            //            ispoplan = false,
            //            issizetable = false,
            //            pono = "-",
            //            sizetablecreated = "NO",
            //            totalamt = Convert.ToDecimal(_txtgarmentvalue.Text) * Convert.ToDecimal(_txtorderqty.Text),
            //            totalamtaed = Convert.ToDecimal(_conversionvalue) * Convert.ToDecimal(_txtorderqty.Text),
            //            buyerenquiryid = Convert.ToInt32(txtbuyerenquiryno.Text),
            //            ISPLANNED = "NO",
            //            wid = 0,
            //        };
            //        context.styleorderitemdetails.InsertOnSubmit(item);
            //        context.SubmitChanges();
            //        if (mode == "EDIT")
            //        {
            //            //file_color_qty_EDIT();
            //            file_color_qty();
            //        }
            //        else
            //        {
            //            file_color_qty();
            //        }
            //        txtfactoryname.Text = Common.Factoryname.ToUpper();
            //        _txtbuyercode.Text = ""; _txtcolor.Text = ""; _txtbcr.Text = ""; _txtgarmentvalue.Text = ""; _txtorderqty.Text = ""; ddlcurrency1.SelectedValue = 0;
            //        btnedit.Enabled = true;

            //    }
            //    else if (btnaddqtycolorwise.Text == "&Update")
            //    {

            //        var getalldatabyid = (from x in context.styleorderitemdetails
            //                              where x.styleorderitemid == _styleoreritemid
            //                              select x).ToList();

            //        if (getalldatabyid.Count() > 0)
            //        {

            //            foreach (styleorderitemdetail s1 in getalldatabyid)
            //            {
            //                s1.buyerorderno = _txtbuyerorderno.Text.ToUpper();
            //                s1.buyerstyleno = _txtbuyerstyleno.Text.ToUpper();
            //                s1.buyercode = _txtbuyercode.Text.ToUpper();
            //                s1.etfno = _txtetfno.Text;
            //                s1.color = _txtcolor.Text.ToUpper();
            //                s1.buyercolorref = _txtbcr.Text.ToUpper();
            //                s1.currencyname = ddlcurrency1.Text;
            //                s1.currencyid = Convert.ToInt32(ddlcurrency1.SelectedValue.ToString());
            //                s1.garmentdeleverydate = (Convert.ToDateTime(_txtgmtdeleverydate.Text).ToString("dd/MMM/yyyy")).ToUpper().ToString();
            //                s1.garmentvalue = Convert.ToDecimal(_txtgarmentvalue.Text);
            //                s1.orderqty = Convert.ToInt32(_txtorderqty.Text);
            //                s1.intodate = (Convert.ToDateTime(_txtgmtdeleverydate.Text).AddMonths(1).ToString("dd/MMM/yyyy"));
            //                s1.fabricrequirdinhousedate = (Convert.ToDateTime(_txtgmtdeleverydate.Text).AddDays(-70).ToString("dd/MMM/yyyy"));
            //                s1.plandate = (Convert.ToDateTime(_txtgmtdeleverydate.Text).AddDays(-18).ToString("dd/MMM/yyyy"));
            //                s1.regid = Common.UserID;
            //                s1.username = Common.Username1;
            //                s1.styleorderid = Convert.ToInt32(getalldatabyid[0].styleorderid);
            //                s1.issizetable = false;
            //                s1.pono = "-";
            //                s1.hit_qty = Convert.ToInt32(_txtorderqty.Text);
            //                s1.sizetablecreated = "NO";
            //                s1.totalamt = Convert.ToDecimal(_txtgarmentvalue.Text) * Convert.ToDecimal(_txtorderqty.Text);
            //                s1.totalamtaed = Convert.ToDecimal(_conversionvalue) * Convert.ToDecimal(_txtorderqty.Text);
            //                s1.buyerenquiryid = Convert.ToInt32(txtbuyerenquiryno.Text);
            //                s1.etfno = Convert.ToString(_txtetfno.Text.Trim());

            //                context.SubmitChanges();

            //                histryofbookinglist(_styleoreritemid);
            //                file_color_qty_EDIT();

            //                var updatestylenumber = (from x in context.styleordernumbers
            //                                         where x.styleorderid == getalldatabyid[0].styleorderid
            //                                         select x).ToList();
            //                if (updatestylenumber.Count() > 0)
            //                {
            //                    foreach (App_Code.styleordernumber sm in updatestylenumber)
            //                    {
            //                        sm.testedcomposition = _txtcomposition.Text.Trim().ToUpper();
            //                        sm.etno = txtetno1.Text.Trim().ToUpper();
            //                        sm.fabricfinishref = _txtfinishingref.Text.Trim().ToUpper();
            //                        sm.season = txtseason1.Text.Trim().ToUpper();
            //                        sm.productname = txtproductname.Text.Trim().ToUpper();
            //                        sm.brandname = ddlbrandname1.Text.Trim().ToUpper();
            //                        sm.shipby = ddlshipby.Text.Trim().ToUpper();
            //                        sm.deleverydate = ddldeleveryterms.Text.Trim().ToUpper();

            //                        context.SubmitChanges();
            //                    }
            //                }


            //                btnaddqtycolorwise.Text = "&Add";
            //                MessageBox.Show("DATA UPDATE SUCCESSFULLY");
            //                _txtetfno.Text = ""; _txtcolor.Text = ""; _txtbcr.Text = ""; _txtgarmentvalue.Text = ""; _txtorderqty.Text = ""; ddlcurrency1.SelectedValue = 0;
            //                btnedit.Enabled = true;

            //            }
            //        }
            //    }
            //}
        }

        private void histryofbookinglist(int _bookingitemid)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var updatestylenumber = (from x in context.styleorderitemdetails
                                     where x.styleorderitemid == _bookingitemid
                                     select x).ToList();
            if (updatestylenumber.Count() > 0)
            {
                string _commentlist = "";
                string _header = "";
                string _QTY = "";
                string _COLOR = "";
                string _placeby = "";
                _header = "DATE TIME :" + DateTime.Now + "\n";
                //_QTY = "OLD QTY: " + updatestylenumber[0].orderqty + "- > UPDATE QTY : -" + _txtorderqty.Text;
                _placeby = "USERNAME : " + Common.Username1;

                _commentlist = _QTY;
                _commentlist = _header + "\n" + _placeby + "\n" + _QTY + "\n\n";

                bookinghistryreportdetail b = new bookinghistryreportdetail()
                {
                    comment = _commentlist.ToString().ToUpper(),
                    datetime = DateTime.Now,
                    styleorderid = updatestylenumber[0].styleorderid,
                    username = Common.Username1,
                };
                context.bookinghistryreportdetails.InsertOnSubmit(b);
                context.SubmitChanges();

            }

        }
        private void GETBOOKINGDETAILSBYBOOKNO()
        {
            context = new erpdbDataContext();

            var all = (from x in context.styleordernumbers
                       where x.styleorderid == _bookno && x.regid == Common.UserID
                       select x).ToList();
            if (all.Count() > 0)
            {
                ddlbrandname1.Text = all[0].brandname;
                ddldeleveryterms.Text = all[0].deleveryterms;
                ddlshipby.Text = all[0].shipby;
                txtetno1.Text = all[0].etno;
                txtseason1.Text = all[0].season;
                txtproductname.Text = all[0].productname;
                txtremark.Text = all[0].remark;
                txtotherref.Text = all[0].otherreference;
                txtfactoryname.Text = all[0].factoryname;
                _txtfinishingref.Text = all[0].fabricfinishref;
                _txthandloomref.Text = all[0].handloomref;
                _txtbuyeremref.Text = all[0].buyeremref;
                btnbooking.Text = "&Update";

            }
        }
        private void file_color_qty_EDIT1()
        {
            context = new erpdbDataContext();

            var all = (from x in context.styleorderitemdetails
                       where (x.styleorderid == _bookno) && (x.styleorderid == 0) && x.regid == Common.UserID
                       select new
                       {
                           BOOKNO = x.styleorderid,
                           x.buyercode,
                           x.buyerorderno,
                           x.buyerstyleno,
                           x.orderqty,
                           x.styleorderitemid,
                           x.etfno,
                           x.color,
                           x.buyercolorref,
                           x.fabricrequirdinhousedate,
                           x.garmentdeleverydate,
                           x.intodate,
                           x.garmentvalue,
                           x.currencyname,
                           x.totalamt,
                           x.totalamtaed,
                           x.username,
                           x.pono,

                       }).ToList();
            if (all.Count() > 0)
            {
                gvorderchart.DataSource = all;

            }
            else
            {
                gvorderchart.DataSource = null;

            }
        }
        private void file_color_qty_EDIT()
        {
            context = new erpdbDataContext();

            var all = (from x in context.styleorderitemdetails
                       where (x.styleorderid == _bookno) && x.regid == Common.UserID
                       select new
                       {
                           BOOKNO = x.styleorderid,
                           x.buyercode,
                           x.buyerorderno,
                           x.buyerstyleno,
                           x.orderqty,
                           x.etfno,
                           x.color,
                           x.styleorderitemid,
                           x.buyercolorref,
                           x.fabricrequirdinhousedate,
                           x.garmentdeleverydate,
                           x.intodate,
                           x.garmentvalue,
                           x.currencyname,
                           x.totalamt,
                           x.totalamtaed,
                           x.username,
                           x.pono,

                       }).ToList();
            if (all.Count() > 0)
            {
                gvorderchart.DataSource = all;
                gvorderchart.Columns["styleorderitemid"].Visible = false;

            }
            else
            {
                gvorderchart.DataSource = null;

            }
        }
        private void file_color_qty()
        {
            context = new erpdbDataContext();

            var all = (from x in context.styleorderitemdetails
                       where x.styleorderid == 0 && x.regid == Common.UserID
                       select new
                       {
                           BOOKNO = x.styleorderid,
                           x.styleorderitemid,
                           Buyer_Enquiry_Id = x.buyerenquiryid,
                           x.buyercode,
                           x.buyerorderno,
                           x.buyerstyleno,
                           x.orderqty,
                           x.etfno,
                           x.color,
                           x.buyercolorref,
                           x.fabricrequirdinhousedate,
                           x.garmentdeleverydate,
                           x.intodate,
                           x.garmentvalue,
                           x.currencyname,
                           x.totalamt,
                           x.totalamtaed,
                           x.username,
                           x.pono,


                       }).ToList();
            if (all.Count() > 0)
            {
                gvorderchart.DataSource = all;
                gvorderchart.Columns["styleorderitemid"].Visible = false;
            }
            else
            {
                gvorderchart.DataSource = null;

            }
        }
        private void file_color_qty_NEW()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getbomitemlistbyid("selectallbuyerenquirylist_new", Convert.ToInt32(txtbuyerenquiryno.Text), Convert.ToInt32(Common.UserID));
            if (dt.Rows.Count > 0)
            {
                gvorderchart.DataSource = dt;
                gvorderchart.Columns["styleorderitemid"].Visible = false;
                gvorderchart.Columns["regid"].Visible = false;
                Common.gridcolor1(gvorderchart);
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (DialogResult.Yes == MessageBox.Show("You want to edit this record?", "Edit Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            //    {
            //        int i = 0;

            //        foreach (DataGridViewRow dr in gvorderchart.Rows)
            //        {
            //            if (dr.Cells[0].Value != null)
            //            {
            //                i = i + 1;
            //            }
            //        }
            //        if (i > 1)
            //        {
            //            if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
            //                foreach (DataGridViewRow dr in gvorderchart.Rows)
            //                {
            //                    if (dr.Cells[0].Value != null)
            //                    {
            //                        dr.Cells[0].Value = null;
            //                    }
            //                }
            //        }
            //        else
            //        {
            //            foreach (DataGridViewRow dr in gvorderchart.Rows)
            //            {
            //                if (dr.Cells[0].Value != null)
            //                {
            //                    btnaddqtycolorwise.Text = "&Update";
            //                    _styleoreritemid = Convert.ToInt32(dr.Cells["styleorderitemid"].Value.ToString());
            //                    btnedit.Enabled = false;
            //                    geteditdetails(_styleoreritemid);

            //                }
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Clear_Grid_Check();
            //    MessageBox.Show(ex.Message, "Error");
            //}
        }

        private void geteditdetails(int _styleoreritemid)
        {
            var getdetailsbyid = (from x in context.styleorderitemdetails
                                  where x.styleorderitemid == _styleoreritemid
                                  select x).ToList();

            string _stockstaus = "";
            if (getdetailsbyid[0].bookingstatus == "ONE TO ONE")
            {
                rbtonetoone.Checked = true;
            }
            if (getdetailsbyid[0].bookingstatus == "PROGRAMME BOOKING")
            {
                rbtprogrammebooking.Checked = true;
            }
            if (getdetailsbyid.Count() > 0)
            {
                //_txtbuyerorderno.Text = getdetailsbyid[0].buyerorderno;
                //_txtbuyerstyleno.Text = getdetailsbyid[0].buyerstyleno;
                //_txtbuyercode.Text = getdetailsbyid[0].buyercode;
                //_txtetfno.Text = getdetailsbyid[0].etfno;
                //_txtcolor.Text = getdetailsbyid[0].color;
                //_txtbcr.Text = getdetailsbyid[0].buyercolorref;
                //_txtorderqty.Text = (getdetailsbyid[0].orderqty).ToString();
                //_txtgarmentvalue.Text = (getdetailsbyid[0].garmentvalue).ToString();
                bind_currencyname();
                //ddlcurrency1.Text = getdetailsbyid[0].currencyname;
                //_txtgmtdeleverydate.Text = getdetailsbyid[0].garmentdeleverydate.ToString();
                txtbuyerenquiryno.Text = getdetailsbyid[0].buyerenquiryid.ToString();
                txtetno1.Text = getdetailsbyid[0].etno.ToString();
            }

        }


        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvorderchart.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }

        private void btnclearcolorwiseqty_Click(object sender, EventArgs e)
        {

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            context = new erpdbDataContext();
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
                        _styleoreritemid = Convert.ToInt32(dr.Cells["styleorderitemid"].Value.ToString());

                        styleorderitemdetail cust = context.styleorderitemdetails.Where(c => c.styleorderitemid == _styleoreritemid).Single();
                        context.styleorderitemdetails.DeleteOnSubmit(cust);
                        context.SubmitChanges();


                    }

                }

            }

            MessageBox.Show("Delete Data Successfully", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (mode == "EDIT")
            {
                file_color_qty_EDIT();
            }
            else
            {
                file_color_qty();
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void _txtetfno_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                MessageBox.Show("Please Enter  Numberic Value Only...", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Handled = true;
                //_txtetfno.Focus();
            }
        }
        private bool nonNumberEntered = false;

        private void _txtetfno_KeyDown(object sender, KeyEventArgs e)
        {
            // Initialize the flag to false.
            nonNumberEntered = false;
            // Determine whether the keystroke is a number from the top of the keyboard.
            if (e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9)
            {
                // Determine whether the keystroke is a number from the keypad.
                if (e.KeyCode < Keys.NumPad0 || e.KeyCode > Keys.NumPad9)
                {
                    // Determine whether the keystroke is a backspace.
                    if (e.KeyCode != Keys.Back)
                    {
                        // A non-numerical keystroke was pressed.
                        // Set the flag to true and evaluate in KeyPress event.
                        nonNumberEntered = true;
                    }
                }
            }
        }

        private void txtbuyerenquiryno_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtbuyerenquiryno.Text != "")
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (Validation_Enquiry_Closed().Equals(true))
                    {
                        gvorderchart.DataSource = null;
                        BAL_booking bal = new BAL_booking();
                        DataTable dt = new DataTable();
                        dt = null;
                        dt = bal.getbomitemlistbyid("selectallbuyerenquirylist_new", Convert.ToInt32(txtbuyerenquiryno.Text), Convert.ToInt32(Common.UserID));
                        if (dt.Rows.Count > 0)
                        {
                            gvorderchart.DataSource = dt;
                            gvorderchart.Columns["styleorderitemid"].Visible = false;
                            gvorderchart.Columns["regid"].Visible = false;
                            txtetno1.Text = dt.Rows[0]["ETNO"].ToString();
                            //txtfactoryname.Text = dt.Rows[0]["planningfacotryname"].ToString();
                            //_txtbuyerstyleno.Text = dt.Rows[0]["buyerstyleno"].ToString();
                            //_txtgarmentvalue.Text = dt.Rows[0]["garmentvalue"].ToString();
                            //ddlcurrency1.Text = dt.Rows[0]["currencyname"].ToString();
                            txtproductname.Text = dt.Rows[0]["productname"].ToString();
                            Common.gridcolor1(gvorderchart);

                            DataTable dtrevised = new DataTable();
                            dtrevised = new DataTable();
                            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                            dtrevised = balmaster.getgmtcostbyid("getgmtcostbyid", Convert.ToInt32(txtbuyerenquiryno.Text.Trim()));
                            if (dtrevised.Rows.Count > 0)
                            {
                                txtconditin_admin.Text = dtrevised.Rows[0]["condition"].ToString();
                                txtfactoryname.Text = dtrevised.Rows[0]["costingfactoryname"].ToString();
                                txtcmvalue.Text = dtrevised.Rows[0]["fcycmvalue"].ToString();
                                txtconfirmusername.Text = GetUserName(dtrevised.Rows[0]["regid"].ToString());
                                lblconfirmeduserid.Text = dtrevised.Rows[0]["regid"].ToString();

                            }
                        }
                    }
                }
                else
                {
                    //MessageBox.Show(txtbuyerenquiryno.Text + " Enquiry No Not yet Closed ! Please Check it.");
                    txtbuyerenquiryno.Focus();
                }
            }
        }
        public string GetUserName(string id)
        {
            DataTable dt = new DataTable();
            BAL_Userdetails baluser = new BAL_Userdetails();
            BO_Add_Userdetails objuser = new BO_Add_Userdetails();
            objuser.RegID = Convert.ToInt32(id);
            dt = baluser.getusername("getusername", objuser);
            string uname = string.Empty;
            if (dt.Rows.Count > 0)
            {
                uname = dt.Rows[0]["username"].ToString();

            } return uname;
        }



        private void txtbuyerenquiryno_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtremark_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvorderchart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtbuyerenquiryno_Leave(object sender, EventArgs e)
        {
            if (txtbuyerenquiryno.Text != "")
            {
                if (Validation_Enquiry_Closed().Equals(true))
                {
                    gvorderchart.DataSource = null;
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;
                    dt = bal.getbomitemlistbyid("selectallbuyerenquirylist_new", Convert.ToInt32(txtbuyerenquiryno.Text), Convert.ToInt32(Common.UserID));
                    if (dt.Rows.Count > 0)
                    {
                        gvorderchart.DataSource = dt;
                        gvorderchart.Columns["styleorderitemid"].Visible = false;
                        gvorderchart.Columns["regid"].Visible = false;
                        txtetno1.Text = dt.Rows[0]["ETNO"].ToString();
                        //txtfactoryname.Text = dt.Rows[0]["planningfacotryname"].ToString();
                        //_txtbuyerstyleno.Text = dt.Rows[0]["buyerstyleno"].ToString();
                        //_txtgarmentvalue.Text = dt.Rows[0]["garmentvalue"].ToString();
                        //ddlcurrency1.Text = dt.Rows[0]["currencyname"].ToString();
                        txtproductname.Text = dt.Rows[0]["productname"].ToString();
                        ddlbrandname1.Text = dt.Rows[0]["brandname"].ToString();
                        txtseason1.Text = dt.Rows[0]["season"].ToString();
                        txtetno1.Text = dt.Rows[0]["etno"].ToString();

                        Common.gridcolor1(gvorderchart);

                        DataTable dtrevised = new DataTable();
                        dtrevised = new DataTable();
                        BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                        dtrevised = balmaster.getgmtcostbyid("getgmtcostbyid", Convert.ToInt32(txtbuyerenquiryno.Text.Trim()));
                        if (dtrevised.Rows.Count > 0)
                        {
                            txtconditin_admin.Text = dtrevised.Rows[0]["condition"].ToString();
                            txtfactoryname.Text = dtrevised.Rows[0]["costingfactoryname"].ToString();
                            txtcmvalue.Text = dtrevised.Rows[0]["fcycmvalue"].ToString();
                            txtconfirmusername.Text = GetUserName(dtrevised.Rows[0]["regid"].ToString());
                            lblconfirmeduserid.Text = dtrevised.Rows[0]["regid"].ToString();

                        }
                    }

                }
                else
                {
                    //MessageBox.Show(txtbuyerenquiryno.Text + " Enquiry No Not yet Closed ! Please Check it.");
                    txtbuyerenquiryno.Focus();
                }
            }
        }


    }
}
