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

namespace garment_erp2.sample
{
    public partial class BUYERENQUIRYFORM : Form
    {
        DateTimePicker dtpTgtDate;
        public BUYERENQUIRYFORM()
        {
            InitializeComponent();
        }

        public void Control_Tabindex()
        {
            _txtetfno.TabIndex = 0;
            _txtcolor.TabIndex = 1;
            _txtbcr.TabIndex = 2;
            txtetno.TabIndex = 3;
            _txtorderqty.TabIndex = 4;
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

                ddlcategory_admin.DataSource = dt;
                ddlcategory_admin.DisplayMember = "trimscategoryname";
                ddlcategory_admin.ValueMember = "trimscategoryid";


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
            BIND_ENQLIST();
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
            if (Common.department == "PRODUCTION PLANNER")
            {
                tabControl1.TabPages.Remove(TBADMINSECTION);
                tabControl1.TabPages.Remove(TBENQUIRY);
                tabControl1.TabPages.Remove(TBFABRICSEC);
                tabControl1.TabPages.Remove(TBMERCHCOMMENT);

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

            }
            else if (Common.department == "MARCHANT")
            {
                tabControl1.TabPages.Remove(TBADMINSECTION);
                tabControl1.TabPages.Remove(TBPRODUCTIONPLANNER);

                tabControl1.TabPages.Remove(TBFABRICSEC);

            }

            if (gvorderchart.Rows.Count > 0)
            {
                button2.Visible = true;
            }
            ddlmerchname.Enabled = false;
            this.WindowState = FormWindowState.Maximized;
            pnlfb.Visible = false;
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

        private bool Validation_ROWMATERIAL_admin()
        {
            bool flag = false;

            try
            {
                if (txtadminbuyerenquiry.Text.ToString().Trim() == "" || txtadminbuyerenquiry.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Enquiry Number!"); txtadminbuyerenquiry.Focus();
                }


                else if (txtconsuption_admin.Text.ToString().Trim() == "" || txtconsuption_admin.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required CONSUPTION!"); txtconsuption_admin.Focus();
                }
                else if (ddlunitinqty_admin.Text.ToString().Trim() == "" || ddlunitinqty_admin.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required UOM!"); ddlunitinqty_admin.Focus();
                }
                else if (txtunitprice_admin.Text.ToString().Trim() == "" || txtunitprice_admin.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required UNIT PRICE!"); txtunitprice_admin.Focus();
                }
                else if (ddlcurrency_admin.Text.ToString().Trim() == "" || ddlcurrency_admin.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required CURRENCY!"); ddlcurrency_admin.Focus();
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
                    };
                    context.styleorderitemdetails.InsertOnSubmit(b1);
                    context.SubmitChanges();
                    if (b1.styleorderitemid > 0)
                    {
                        MessageBox.Show("Data Entered Successfully");
                        bind_buyerenquirylist();
                        _txtorderqty.Text = "0"; _txtcolor.Text = ""; _txtbcr.Text = "";
                        txtenquiryconsup.Text = "0";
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


            App_Code.buyerenquirydetail b = new garment_erp2.App_Code.buyerenquirydetail()
            {
                datetime = DateTime.Now,
                status = "OPEN",
                username = Common.Username1,
                productname = ddlproductnamelist.Text.Trim().ToUpper(),
                regid = Common.UserID,
                enquirytype = cmbenquirytype.Text.Trim(),
                brandname = TXTBRANDNAME.Text.Trim(),
                season = TXTSEASON.Text.Trim(),
                leadingtime = txtleadtime_merchant.Text.Trim(),
                moqpercolor = txtmoqpercolor_merch.Text.Trim(),
                moqperqty = txtmoqpercolor_merch.Text.Trim(),
                fbprice = txtfbprice_merch.Text.Trim(),
                description = txtdescription_merch.Text.Trim(),
                fbuom = textBox1.Text.Trim(),
                fabricsailingdate = Convert.ToString(Convert.ToDateTime(dtpfbsailingdt.Text.Trim()).ToString("dd/MMM/yyyy")),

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
            if (chkallgmtcolor.Checked == false)
            {
                dt = bal.updatebuyerenquiryPRICEBYADMIN("updatebuyerenquiryPRICEBYADMIN", _buyerusage, _costusage, _cmvalue, _GMTVALUE, _styleorderitemid, _curr, _gmtdt, _plndate, _indiaprice);
            }
            else
            {
                dt = bal.updatebuyerenquiryPRICEBYADMIN_ALLCOLOR("updatebuyerenquiryPRICEBYADMIN", _buyerusage, _costusage, _cmvalue, _GMTVALUE, Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()), _curr, _gmtdt, _plndate, _indiaprice);

            }
            dt1 = bal.updategmcost("updategmcost", Convert.ToDecimal(txttmval.Text), Convert.ToDecimal(txtshippingval.Text), Convert.ToDecimal(txtoverheadval.Text), Convert.ToDecimal(txtfinanceval.Text), Convert.ToDecimal(txtwstageval.Text), Convert.ToDecimal(txttestingval.Text), Convert.ToInt32(txtadminbuyerenquiry.Text), Convert.ToDecimal(txtmargine.Text), Convert.ToDecimal(txtgmtcstval.Text));
            string _operator = string.Empty;
            if (rbtdivid.Checked == true) { _operator = "DIVISION"; }
            if (rbtmultiply.Checked == true) { _operator = "MULTIPLICATION"; }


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
                styleorderitemid = Convert.ToInt32(lbladminid.Text),
                buyusage = Convert.ToDecimal(txtbuyusage_admin.Text),
                condition = txtconditin_admin.Text.Trim().ToUpper(),
                cstusage = Convert.ToDecimal(txtcostusage_admin.Text),
                fbprice = Convert.ToDecimal(txtadminfbprice.Text),
                fbsellingdt = dtpfbdate_admin.Text.Trim(),
                fbunit = txtadminfbpriceuom.Text.Trim(),
                age = txtage_admin.Text.Trim(),
                costingfactoryname = ddlfactory_costing.Text.Trim(),
                targetgmtpcs = txtgmtpcs.Text.Trim(),
                fcycmvalue = txtfcy_cmvalue_costing.Text.Trim(),
                fbportofdischarge = cmbportofdischarge.Text.Trim().ToUpper(),
                indiaprice = Convert.ToDecimal(txtindiaprice.Text.Trim()),
                priceoption = cmbpriceoption.Text.Trim(),

            };
            context.garmentcostinglists.InsertOnSubmit(gm);
            context.SubmitChanges();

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

                string _gmtdate = (Convert.ToDateTime(dtpgmtdate_admin.Text).ToString("dd/MMM/yyyy")).ToUpper();
                string _FBdate = (Convert.ToDateTime(dtpfbdate_admin.Text).ToString("dd/MMM/yyyy")).ToUpper();
                string _plandate = (Convert.ToDateTime(dtpgmtdate_admin.Text).AddDays(-15).ToString("dd/MMM/yyyy"));
                string _intodate = (Convert.ToDateTime(dtpgmtdate_admin.Text).AddMonths(1).ToString("dd/MMM/yyyy"));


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

                cossheetdetails_TABLEFORMATE(Convert.ToInt32(txtsearchbuyerenquiryno.Text));
            }
        }
        public void cossheetdetails(Int32 _enquriyid)
        {
            gvcostsheetview.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.PackingSummary("costsheetbyenquiryid", _enquriyid);
            DataTable dt1 = new DataTable();
            dt1 = null;
            dt1 = bal.PackingSummary("costsheetbyenquiryid_ttl", _enquriyid);

            if (dt.Rows.Count > 0)
            {
                gvcostsheetview.DataSource = dt;
                DataRow dr = dt.NewRow();
                decimal _grandtotal = decimal.Zero;
                _grandtotal = Convert.ToDecimal(dt1.Rows[0][0].ToString());
                dr[8] = _grandtotal.ToString();


                dt.Rows.Add(dr);
                Common.gridcolor2(gvcostsheetview);
            }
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
                gvcostsheetview.CurrentRow.Selected = true;


                //dt1 = balm.CheckEnquiryNumberClosed("costsheetbyenquiryid_TABLE", Convert.ToInt32(dtcategroyid.Rows[c]["trimscategoryid"].ToString()));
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

            //DataRow dr = dt.NewRow();
            //decimal _grandtotal = decimal.Zero;
            //_grandtotal = Convert.ToDecimal(dt1.Rows[0][0].ToString());
            //dr[8] = _grandtotal.ToString();


            //dt.Rows.Add(dr);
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

                if (dtrevised.Rows[0]["oprand"].ToString().ToUpper() == "DIVISION") { rbtdivid.Checked = true; rbtmultiply.Checked = false; }
                if (dtrevised.Rows[0]["oprand"].ToString().ToUpper() == "") { rbtdivid.Checked = false; rbtmultiply.Checked = false; }
                if (dtrevised.Rows[0]["oprand"].ToString().ToUpper() == "MULTIPLY") { rbtdivid.Checked = false; rbtmultiply.Checked = true; }

                txtconvertvalue.Text = dtrevised.Rows[0]["convertvalue"].ToString();
                txtmargine.Text = dtrevised.Rows[0]["margine"].ToString();
                txtgmtcstval.Text = dtrevised.Rows[0]["finalgmtcost"].ToString();
                dtpfbdate_admin.Text = dtrevised.Rows[0]["fbsellingdt"].ToString();
                txtconditin_admin.Text = dtrevised.Rows[0]["condition"].ToString();
                ddlcurren_admin.Text = dtrevised.Rows[0]["convertcurrencyname"].ToString();
                string _gmtdt = string.Empty;
                _gmtdt = (dt2.Rows[0][1].ToString());
                dtpgmtdate_admin.Value = Convert.ToDateTime(_gmtdt.ToString());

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
                getdetailsaddmin();

            }

        }

        private void getdetailsaddmin()
        {
            pnladmin.Visible = false;
            CLEAR_COSTINGPANEL();

            BAL_booking bal = new BAL_booking();
            BAL_MASTERCHART BALMASTER = new BAL_MASTERCHART();
            DataTable checkdtenquiry = new DataTable();


            gvadminlbuyerenquirybyaccept.Columns.Clear();
            DataTable dt = new DataTable();
            dt = bind_viewbuyerenquirylist(Convert.ToInt32(txtadminbuyerenquiry.Text));
            DataTable dt1 = new DataTable();
            dt1 = null;
            if (dt.Rows.Count > 0)
            {

                chkallgmtcolor.Checked = false;
                txtadminfbprice.Text = dt.Rows[0]["FBPRICE"].ToString();

                dtpgmtdate_admin.Text = dt.Rows[0]["garmentdeleverydate"].ToString();
                dtpfbsailingdt.Text = dt.Rows[0]["fabricsailingdate"].ToString();
                txtgmtval_admin.Text = dt.Rows[0]["garmentvalue"].ToString();

                dt1 = bal.getbasicetfdetailsbyetfno("GETBASICETFDETAILS", dt.Rows[0]["etfno"].ToString());

            }
            gvadminlbuyerenquirybyaccept.DataSource = dt;
            Common.gridcolor1(gvadminlbuyerenquirybyaccept);
            gvadminlbuyerenquirybyaccept.Columns["regid"].Visible = false;
            gvadminlbuyerenquirybyaccept.Columns["styleorderitemid"].Visible = false;

            VIEWCOMMENTLIST_Admin(Convert.ToInt32(txtadminbuyerenquiry.Text));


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
            _gmtdate = "GMT DATE : " + dtpgmtdate_admin.Text.Trim();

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

                    if (getcomment[j].colorref == "RED")
                    {
                        Font font = new Font("Tahoma", 8, FontStyle.Regular);
                        rchmerchlist.SelectionFont = font;
                        rchmerchlist.ForeColor = Color.Red;
                        rchmerchlist.Text += _commentlist.ToUpper();

                    }
                    else if (getcomment[j].colorref == "BLUE")
                    {
                        Font font = new Font("Tahoma", 8, FontStyle.Regular);
                        rchmerchlist.SelectionFont = font;
                        rchmerchlist.ForeColor = Color.Blue;
                        rchmerchlist.Text += _commentlist.ToUpper();

                    }
                    else if (getcomment[j].colorref == "GREEN")
                    {
                        Font font = new Font("Tahoma", 8, FontStyle.Regular);
                        rchmerchlist.SelectionFont = font;
                        rchmerchlist.ForeColor = Color.Blue;
                        rchmerchlist.Text += _commentlist.ToUpper();
                        rchmerchlist.BackColor = Color.BurlyWood;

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

                Int32 _styleorderitemid = 0;
                decimal _buyusage = decimal.Zero;
                decimal _costusage = decimal.Zero;
                decimal _CMVALUE = decimal.Zero;
                decimal _GMTVALUE = decimal.Zero;
                string _currencyname = string.Empty;
                string _admincondition = string.Empty;
                decimal _fcycmvalue = decimal.Zero;

                if (txtgmtval_admin.Text == "") { txtgmtval_admin.Text = "0"; }
                _styleorderitemid = Convert.ToInt32(lbladminid.Text);
                _buyusage = Convert.ToDecimal(txtbuyusage_admin.Text.Trim());
                _costusage = Convert.ToDecimal(txtcostusage_admin.Text.Trim());
                _CMVALUE = Convert.ToDecimal(txtcmvalue_admin.Text.Trim());
                _GMTVALUE = Convert.ToDecimal(txtgmtval_admin.Text.Trim());
                _currencyname = Convert.ToString(ddlcurren_admin.Text.Trim()).ToUpper();
                _fcycmvalue = Convert.ToDecimal(txtfcy_cmvalue_costing.Text.Trim());

                string _gmtdate = (Convert.ToDateTime(dtpgmtdate_admin.Text).ToString("dd/MMM/yyyy")).ToUpper();
                string _FBdate = (Convert.ToDateTime(dtpfbdate_admin.Text).ToString("dd/MMM/yyyy")).ToUpper();
                string _intodate = (Convert.ToDateTime(dtpgmtdate_admin.Text).AddDays(-15).ToString("dd/MMM/yyyy"));

                updatebuyerenquiryPRICEBYADMIN(_buyusage, _costusage, _CMVALUE, _GMTVALUE, _styleorderitemid, _currencyname, _gmtdate, _intodate, _FBdate, Convert.ToDecimal(txtindiaprice.Text.Trim()));

                gvadminlbuyerenquirybyaccept.Columns.Clear();

                DataTable dt = new DataTable();
                dt = bind_viewbuyerenquirylist(Convert.ToInt32(txtadminbuyerenquiry.Text));
                gvadminlbuyerenquirybyaccept.DataSource = dt;
                Common.gridcolor1(gvadminlbuyerenquirybyaccept);


                App_Code.buyerenquiryhistrydetail b1 = new garment_erp2.App_Code.buyerenquiryhistrydetail()
                {
                    buyerenquiryid = Convert.ToInt32(txtadminbuyerenquiry.Text),
                    condition = txtcolfastness.Text.Trim().ToUpper(),
                    leadingtime = txtleadtime_admin.Text.Trim(),
                    moqperqty = Convert.ToString(txtmoqperqty_admin.Text.Trim()),
                    moqpercolor = Convert.ToString(txtmoqpercolor_admin.Text.Trim()),
                    username = Common.Username1,
                    datetime = DateTime.Now,
                    styleorderitemid = Convert.ToInt32(lbladminid.Text),
                    regid = Common.UserID,

                };
                context.buyerenquiryhistrydetails.InsertOnSubmit(b1);
                context.SubmitChanges();

                histryofcomments_BuyerEnquiry_admin(Convert.ToInt32(txtadminbuyerenquiry.Text), _buyusage.ToString(), _costusage.ToString(), _CMVALUE.ToString(), _GMTVALUE.ToString(), _currencyname.ToString());
                VIEWCOMMENTLIST_Admin(Convert.ToInt32(txtadminbuyerenquiry.Text));

                ////////////////////
                gvadminlbuyerenquirybyaccept.Columns.Clear();
                DataTable dta = new DataTable();
                dta = bind_viewbuyerenquirylist(Convert.ToInt32(txtadminbuyerenquiry.Text));
                gvadminlbuyerenquirybyaccept.DataSource = dta;
                Common.gridcolor1(gvadminlbuyerenquirybyaccept);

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

                }
                CLEAR_COSTINGPANEL();
                BIND_ENQLIST();
                bind_productname();
                bind_stylename();
                bind_merchname();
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

        }

        private void button13_Click(object sender, EventArgs e)
        {
            pnladmin.Visible = false;
        }

        private void gvadminlbuyerenquirybyaccept_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == gvadminlbuyerenquirybyaccept.Columns["btnshowdetails11"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvadminlbuyerenquirybyaccept["styleorderitemid", e.RowIndex].Value.ToString());

                lbladminid.Text = _id.ToString();

                pnladmin.Visible = true;
                pnladmin.BringToFront();
                CONTROL_ADMINTABINDEX();
            }
        }

        private void CONTROL_ADMINTABINDEX()
        {
            txtbuyusage_admin.TabIndex = 0;
            txtcostusage_admin.TabIndex = 1;
            txtcmvalue_admin.TabIndex = 2;
            txtgmtval_admin.TabIndex = 3;
            ddlcurren_admin.TabIndex = 4;
            txtadminfbprice.TabIndex = 5;
            txtadminfbpriceuom.TabIndex = 6;
            dtpgmtdate_admin.TabIndex = 7;
            txttmval.TabIndex = 8;
            txtshippingval.TabIndex = 9;
            txtoverheadval.TabIndex = 10;
            txtfinanceval.TabIndex = 11;
            txtwstageval.TabIndex = 12;
            txttestingval.TabIndex = 13;
            txtfrieghtval.TabIndex = 14;
            txtduty.TabIndex = 15;
            txtemtval.TabIndex = 16;
            txtncr.TabIndex = 17;
            txtdiscount.TabIndex = 18;
            txtmargine.TabIndex = 19;
            txtconvertvalue.TabIndex = 20;
            rbtdivid.TabIndex = 21;
            rbtmultiply.TabIndex = 22;
            txtbuyusage_admin.TabIndex = 23;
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

            _TTLVAL = Convert.ToDecimal(txtcmvalue_admin.Text) + _trimval + _shippingval + _testingval + Convert.ToDecimal(_ttlbuyerusageandfbprice);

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

            _ttl = _ttl + Convert.ToDecimal(txtemtval.Text); ;
            _ttl = _ttl + Convert.ToDecimal(txtncr.Text); ;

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
                decimal _GTVALUE = decimal.Zero;
                _GTVALUE = Convert.ToDecimal(txtcostusage_admin.Text) * Convert.ToDecimal(txtadminfbprice.Text);
                _indiaprice = Convert.ToDecimal(0) + _trimval + _GTVALUE + Convert.ToDecimal(txtncr.Text) + Convert.ToDecimal(txtemtval.Text) + Convert.ToDecimal(txtfrieghtval.Text.Trim());

            }
            else
            {
                decimal _GTVALUE = decimal.Zero;
                _GTVALUE = Convert.ToDecimal(txtcostusage_admin.Text) * Convert.ToDecimal(txtadminfbprice.Text);
                _indiaprice = Convert.ToDecimal(txtfcy_cmvalue_costing.Text.Trim()) + _trimval + _GTVALUE + Convert.ToDecimal(txtncr.Text) + Convert.ToDecimal(txtemtval.Text) + Convert.ToDecimal(txtfrieghtval.Text.Trim());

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
            ////currencydetails
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var query1 = (from x in context.currencydetails
            //              select new
            //              {
            //                  x.currencyid,
            //                  x.currencyname,
            //              }).ToList();

            //ddlcurrencybyrowmaterial_SelectedIndexChanged.DataSource = query1;
            //ddlcurrencybyrowmaterial.DisplayMember = "currencyname";
            //ddlcurrencybyrowmaterial.ValueMember = "currencyid";

            //ddlcurrency_admin.DataSource = query1;
            //ddlcurrency_admin.DisplayMember = "currencyname";
            //ddlcurrency_admin.ValueMember = "currencyid";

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
            if (ddlcategory_admin.SelectedValue.ToString() == "1")
            {
                bind_FABRICITEMLIST_admin();
                ddlitemref_admin.Text = "-";
                txtshaderef_admin.Text = "-";
                txtsize_admin.Text = "-";
            }
            else if (ddlcategory_admin.SelectedValue.ToString() == "5")
            {
                BIND_subcategoryname_joborder_admin(5);
            }
            else
            {
                BIND_subcategoryname1_admin();
            }
        }

        private void BIND_subcategoryname1_admin()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("bindcategoryname");
            if (dt.Rows.Count > 0)
            {
                ddlitemname_admin.DataSource = dt;
                ddlitemname_admin.DisplayMember = "ITEMNAME";
                ddlitemname_admin.ValueMember = "ITEMNAME";
            }
        }

        private void BIND_subcategoryname_joborder_admin(int p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getsubcategorynamebyid("bindcategoryname", p);
            if (dt.Rows.Count > 0)
            {

                ddlitemname_admin.DataSource = dt;
                ddlitemname_admin.DisplayMember = "subcategoryname";
                ddlitemname_admin.ValueMember = "trimssubcategoryid";

            }
        }

        private void bind_FABRICITEMLIST_admin()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GETALL("bindcategoryname");
            if (dt.Rows.Count > 0)
            {

                ddlitemname_admin.DataSource = dt;
                ddlitemname_admin.DisplayMember = "subcategoryname";
                ddlitemname_admin.ValueMember = "trimssubcategoryid";

            }
        }

        private void ddlitemname_admin_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlitemname_admin.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BIND_ref(ddlitemname_admin.Text.Trim());
            }
        }
        private void BIND_ref(string _itemname)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT_waist("binditemrefbycategoryname", _itemname.ToUpper());
            if (dt.Rows.Count > 0)
            {
                ddlitemref_admin.DataSource = dt;
                ddlitemref_admin.DisplayMember = "REF";
                ddlitemref_admin.ValueMember = "REF";
            }

        }
        private void BIND_shad(string _itemname, string _ref)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("bindSHADrefbycategoryname", _itemname.Trim().ToUpper(), _ref.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                txtshaderef_admin.DataSource = dt;
                txtshaderef_admin.DisplayMember = "SHAD";
                txtshaderef_admin.ValueMember = "SHAD";
            }
        }
        private void BIND_size(string _itemname, string _ref, string _shad)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getitemidbyallitemlist("bindSIZErefbycategoryname", _itemname.ToUpper(), _ref.Trim().ToUpper(), _shad.Trim());
            if (dt.Rows.Count > 0)
            {
                txtsize_admin.DataSource = dt;
                txtsize_admin.DisplayMember = "size";
                txtsize_admin.ValueMember = "size";

            }
        }

        private void ddlitemref_admin_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlitemref_admin.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BIND_shad(ddlitemname_admin.Text.Trim(), ddlitemref_admin.Text.Trim().ToUpper());
            }
        }

        private void txtshaderef_admin_SelectedValueChanged(object sender, EventArgs e)
        {
            if (txtshaderef_admin.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BIND_size(ddlitemname_admin.Text.Trim(), ddlitemref_admin.Text.Trim().ToUpper(), txtshaderef_admin.Text.Trim().ToUpper());
            }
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
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dt1 = new DataTable();

            dt1 = balm.costsheetbyenquiryid_copy("costsheetbyenquiryid_copy", _enquiryid);
            if (dt1.Rows.Count > 0)
            {
                gvcopycostsheet.DataSource = dt1;
                Common.gridcolor2(gvcopycostsheet);
            }
        }

        private void btncopy_Click(object sender, EventArgs e)
        {
            Int32 _STYLEORDERITEMID = 0;
            App_Code.erpdbDataContext context = new erpdbDataContext();
            foreach (DataGridViewRow rw in gvmerchbuyerenquirylist.Rows)
            {

                _STYLEORDERITEMID = Convert.ToInt32(gvmerchbuyerenquirylist.Rows[0].Cells["STYLEORDERITEMID"].Value.ToString());
            }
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
                        //itemid = Convert.ToInt32(rw.Cells["itemid"].Value.ToString()),
                        itemname = rw.Cells["itemname"].Value.ToString().ToUpper(),
                        regid = Common.UserID,
                        status = "OPEN",
                        trimscategoryid = Convert.ToInt32(rw.Cells["trimscategoryid"].Value.ToString().ToUpper()),
                        trimssubcategoryid = 0,
                        consuption = rw.Cells["consuption"].Value.ToString().ToUpper(),
                        unitprice = Convert.ToDecimal(rw.Cells["unitprice"].Value.ToString().ToUpper()),
                        styleorderitemid = _STYLEORDERITEMID,
                        totalamt = decimal.Zero,
                        usdunitprice = Convert.ToDecimal(rw.Cells["$unitprice"].Value.ToString().ToUpper()),
                        totalusdamt = decimal.Zero,
                        baseuom = rw.Cells["uom"].Value.ToString().ToUpper(),
                        //totalrequiredqty = decimal.Zero,
                        uom = rw.Cells["uom"].Value.ToString().ToUpper(),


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
        private void gvadminlbuyerenquirybyaccept_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        private void BIND_subcategoryname1()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("bindcategoryname");
            if (dt.Rows.Count > 0)
            {
                ddlsubcategoryname1.DataSource = dt;
                ddlsubcategoryname1.DisplayMember = "ITEMNAME";
                ddlsubcategoryname1.ValueMember = "ITEMNAME";
            }

        }
        private void ddlcategoryname_SelectedValueChanged_1(object sender, EventArgs e)
        {
            pnlfb.Visible = false; pnltrimspurchasemode.Visible = false;

            if (ddlcategoryname.SelectedValue.ToString() == "1")
            {
                pnlfb.Visible = true; pnlfb.BringToFront();
                bind_FABRICITEMLIST();
            }
            else if (ddlcategoryname.SelectedValue.ToString() == "5")
            {
                BIND_subcategoryname_joborder(5);
            }
            else
            {
                pnltrimspurchasemode.Visible = true; pnltrimspurchasemode.BringToFront();
                BIND_subcategoryname1();
            }
        }

        private void ddlcategoryname_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            pnlfb.Visible = false; pnltrimspurchasemode.Visible = false;

            if (ddlcategoryname.SelectedValue.ToString() == "1")
            {
                pnlfb.Visible = true; pnlfb.BringToFront();
                bind_FABRICITEMLIST();
            }
            else if (ddlcategoryname.SelectedValue.ToString() == "5")
            {
                BIND_subcategoryname_joborder(5);
            }
            else
            {
                pnltrimspurchasemode.Visible = true; pnltrimspurchasemode.BringToFront();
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
            App_Code.erpdbDataContext context = new erpdbDataContext();
            string _description = string.Empty;
            decimal _UNITPRICE = decimal.Zero;
            string _uom = string.Empty;

            if (ddlcategoryname.SelectedValue.ToString() == "1")
            {
                _description = "ETF NO : " + txtetfno.Text + " COLOR : " + txtfabcolr.Text.Trim();
                _UNITPRICE = Convert.ToDecimal(txtfabunitprice.Text);
                _uom = ddlunitfabr.Text.Trim();

            }
            else
            {
                _description = "ITEM NAME : " + ddlsubcategoryname1.Text.Trim().ToUpper() + " REF : " + txtshaderef.Text.Trim().ToUpper() + " SIZE : " + txtsize.Text.Trim().ToUpper();
                _UNITPRICE = Convert.ToDecimal(TXTUNITPRICE_TRM.Text);
            }

            App_Code.trimcostingdetail c = new trimcostingdetail()
            {
                buyerenquiryid = Convert.ToInt32(txtadminbuyerenquiry.Text.Trim()),
                consuption = txtconsuption_admin.Text.Trim(),
                datetime = DateTime.Now,
                DESCRIPTION = _description.ToUpper(),
                trimscategoryid = Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()),
                regid = Common.UserID,
                status = "OPEN",
                unitprice = _UNITPRICE,
                uom = ddlunitinqty_admin.Text.Trim(),

            };
        }

        private void txtetfno_TextChanged(object sender, EventArgs e)
        {
            txtfabcomp.Text = "";
            TXTWEIGHT.Text = ""; TXTWIDTH.Text = "";

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getbasicetfdetailsbyetfno("GETBASICETFDETAILS", txtetfno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                txtfabcomp.Text = dt.Rows[0]["composition"].ToString();
                TXTWEIGHT.Text = dt.Rows[0]["WEIGHT"].ToString();
                TXTWIDTH.Text = dt.Rows[0]["WIDTH"].ToString();
            }
        }

        private void ddlunitfabr_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text.Trim()), Convert.ToDecimal(0));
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



    }


}
