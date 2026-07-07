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

namespace garment_erp2.fabric
{
    public partial class fabricpurchaseorder : Form
    {
        public string mode;
        public int[] OrderIdList;
        string _color = "";
        string _etfno = "";
        Int32 _styleorderitemid = 0;
        public Int32 _lpono = 0;
        decimal _requiredqty = decimal.Zero;

        public fabricpurchaseorder()
        {
            InitializeComponent();
        }

        private void fabricpurchaseorder_Load(object sender, EventArgs e)
        {
                bind_fabricitemlist();
                //bind_orderitemlist();
                Bind_Supplier();
                bind_bank();
                bind_finishingref();
                bind_handloomref();
                bind_portofdischarge();
                bind_currencyname();
                txtpurchaseorderdate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
                txtbuyername.Text = Common.UserID.ToString();
        }

        private void bind_currencyname()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var query1 = (from x in context.currencydetails
                          select new
                          {
                              x.currencyid,
                              x.currencyname,
                          }).ToList();

            ddlcurrencyname.DataSource = query1;
            ddlcurrencyname.DisplayMember = "currencyname";
            ddlcurrencyname.ValueMember = "currencyid";
        }
        //finishingref
        private void bind_finishingref()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpklist("finishingref");

            if (dt.Rows.Count > 0)
            {

                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i]["finishingref"].ToString());
                    txtfinishingref.AutoCompleteCustomSource = loc1;
                }



            }
            else { txtfinishingref.AutoCompleteCustomSource.Clear(); }
        }
        private void bind_handloomref()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpklist("gethandloomlist");

            if (dt.Rows.Count > 0)
            {

                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i]["handloomref"].ToString());
                    txthandloomref.AutoCompleteCustomSource = loc1;
                }



            }
            else { txthandloomref.AutoCompleteCustomSource.Clear(); }
        }
        private void bind_portofdischarge()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpklist("portofdischarge");

            ddlportofdischarge.DataSource = dt;
            ddlportofdischarge.DisplayMember = "portofdischarge";
            ddlportofdischarge.ValueMember = "portofdischarge";

            ddldelever.DataSource = dt;
            ddldelever.DisplayMember = "portofdischarge";
            ddldelever.ValueMember = "portofdischarge";

            //if (dt.Rows.Count > 0)
            //{

            //    AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {

            //        loc1.Insert(i, dt.Rows[i]["portofdischarge"].ToString());
            //        txtportofdischarge.AutoCompleteCustomSource = loc1;
            //    }



            //}
            //else { txtportofdischarge.AutoCompleteCustomSource.Clear(); }
        }
        private void bind_bank()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dt = bal.Getpklist("bankname");

            if (dt.Rows.Count > 0)
            {
                txtbankname.DataSource = dt;
                txtbankname.DisplayMember = "bankname";
                txtbankname.ValueMember = "bankname";
            }

        }
        private void Bind_Supplier()
        {

            BO_Add_Supplierdetail objsup = new BO_Add_Supplierdetail();
            BAL_Add_Supplierdetail balsup = new BAL_Add_Supplierdetail();
            DataTable dt = new DataTable();
            dt = balsup.selectall("selectall", objsup);

            if (dt.Rows.Count > 0)
            {
                txtsuppliername.DataSource = dt;
                txtsuppliername.DisplayMember = "suppliername";
                txtsuppliername.ValueMember = "suppliername";

            }

        }

        private void bind_orderitemlist()
        {
            DataTable dt1 = new DataTable();
            DataTable dtmerge = new DataTable();
            BAL_booking bal = new BAL_booking();
            int bookitemid = 0;
            gvfborder.DataSource = null;

            dt1 = bal.IU_fabricdetails3("getfabricorderlistbyid11_new", Convert.ToInt32(comboBox1.Text));
            dtmerge.Merge(dt1);
            if (dtmerge != null && dtmerge.Rows.Count > 0)
            {
                gvfborder.DataSource = dtmerge;
                gvfborder.Columns["styleorderitemid"].Visible = false;
                gvfborder.Columns["bomitemid"].Visible = false;
                txtbuyername.Text = Common.username1.ToUpper();
                txtpurchaseorderdate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            }

        }

        private void gvfborder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            //Int32 _etfno = 0;
            decimal _requiredqty = decimal.Zero;
            BAL_booking bal = new BAL_booking();
            try
            {
                txtartno.Text = "";
                txtcmp.Text = "";
                txtcons.Text = "";
                txtweight.Text = "";
                txtwidth.Text = "";

                if (Convert.ToInt32(gvfborder.Rows[e.RowIndex].Cells["styleorderitemid"].Value.ToString()) > 0)
                {
                    _styleorderitemid = Convert.ToInt32(gvfborder.Rows[e.RowIndex].Cells["bomitemid"].Value.ToString());
                    _requiredqty = Convert.ToDecimal(gvfborder.Rows[e.RowIndex].Cells["fabricrequiredqty"].Value.ToString());

                    _color = gvfborder.Rows[e.RowIndex].Cells["color"].Value.ToString();
                    _etfno = (gvfborder.Rows[e.RowIndex].Cells["etfno"].Value.ToString());

                    dt2 = bal.GetPOSheet("getfabricorderlistbyid", _styleorderitemid);

                    if (dt2 != null && dt2.Rows.Count > 0)
                    {
                        //_etfno = Convert.ToInt32(dt2.Rows[0]["ETFNO"].ToString());
                        _requiredqty = Convert.ToDecimal(dt2.Rows[0]["FABRICREQUIREDQTY"].ToString());

                        txtpqty.Text = Convert.ToString(decimal.Round(_requiredqty, 2));

                        //get getetfbasicdetailsbyid basic details
                        dt3 = bal.GetPOSheet("getetfbasicdetailsbyid", Convert.ToInt32(_etfno));
                        if (dt3 != null && dt3.Rows.Count > 0)
                        {
                            txtartno.Text = dt3.Rows[0]["artno"].ToString().ToUpper();
                            txtcmp.Text = dt3.Rows[0]["composition"].ToString().ToUpper();
                            txtcons.Text = dt3.Rows[0]["contruction"].ToString().ToUpper();
                            txtweight.Text = dt3.Rows[0]["weight"].ToString().ToUpper();
                            txtwidth.Text = dt3.Rows[0]["width"].ToString().ToUpper();

                        }
                    }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to delete this record?", "Delete Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    Int32 _lpoitemid = 0;
                    foreach (DataGridViewRow dr in gvfabricpurchase.Rows)
                    {
                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dr.Cells["lpoitemid"].Value.ToString());


                                var getitembookeddetails = (from x in context.fabricpurchaseitemorderlists
                                                            where x.lpoitemid == _lpoitemid
                                                            select x).ToList();
                                if (getitembookeddetails.Count() > 0)
                                {
                                    foreach (fabricpurchaseitemorderlist bitem in getitembookeddetails)
                                    {
                                        context.fabricpurchaseitemorderlists.DeleteOnSubmit(bitem);
                                    }
                                    try
                                    {
                                        context.SubmitChanges();

                                    }
                                    catch (Exception e1)
                                    {
                                        Console.WriteLine(e1);
                                    }

                                }
                                MessageBox.Show("DELETE DATA SUCCESSFULLY", "DELETE RECORD", MessageBoxButtons.OK, MessageBoxIcon.Information);



                            }
                        }
                    }

                }
                bind_fabricitemlist();
                Clear_Grid_Check();
            }


            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvfabricpurchase.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }
        private bool Validation_Fabricqty()
        {
            bool flag = false;

            try
            {

                if (txtpqty.Text.ToString().Trim() == "" || txtpqty.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Purchase Qty!"); txtpqty.Focus();
                }
                else if (txtunitprice.Text.ToString().Trim() == "" || txtunitprice.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required UnitPrice!"); txtunitprice.Focus();
                }
                else if (txtartno.Text.ToString().Trim() == "" || txtartno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ArtNo !"); txtartno.Focus();
                }
                else if (txtcons.Text.ToString().Trim() == "" || txtcons.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Construction !"); txtcons.Focus();
                }
                else if (txtwidth.Text.ToString().Trim() == "" || txtwidth.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Width !"); txtwidth.Focus();
                }
                else if (txtweight.Text.ToString().Trim() == "" || txtweight.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Weight !"); txtweight.Focus();
                }
                else if (txtcmp.Text.ToString().Trim() == "" || txtcmp.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Composition !"); txtcmp.Focus();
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
        private bool Validation_PurchaseOrder()
        {
            bool flag = false;

            try
            {

                if (txthandfeelref.Text.ToString().Trim() == "" || txthandfeelref.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required HandFeelRef!"); txthandfeelref.Focus();
                }
                else if (txthandloomref.Text.ToString().Trim() == "" || txthandloomref.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Handloom Ref!"); txthandloomref.Focus();
                }
                else if (ddlportofdischarge.Text.ToString().Trim() == "" || ddlportofdischarge.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PortOfdischarge!"); ddlportofdischarge.Focus();
                }
                else if (txtpaymentandterms.Text.ToString().Trim() == "" || txtpaymentandterms.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PaymentandTermsCondition!"); txtpaymentandterms.Focus();
                }
                else if (ddlpartialship.Text.ToString().Trim() == "" || ddlpartialship.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PartialShipment!"); ddlpartialship.Focus();
                }
                else if (ddlpriceoption.Text.ToString().Trim() == "" || ddlpriceoption.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PriceOption!"); ddlpriceoption.Focus();
                }
                else if (txtshipby.Text.ToString().Trim() == "" || txtshipby.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Shipby!"); txtshipby.Focus();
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

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            decimal _conversionvalue = decimal.Zero;
            decimal _unitprice = decimal.Zero;
            if (Validation_Fabricqty().Equals(true))
            {
                _conversionvalue = Common.Get_currencyconversion(ddlcurrencyname.Text);
                if (ddlcurrencyname.Text != "AED")
                {
                    _conversionvalue = _conversionvalue * Convert.ToDecimal(txtunitprice.Text);
                    _unitprice = Convert.ToDecimal(txtunitprice.Text);
                }
                else
                {
                    _conversionvalue = Convert.ToDecimal(txtunitprice.Text);
                    _conversionvalue = decimal.Round(_conversionvalue, 2);
                    _unitprice = Convert.ToDecimal(txtunitprice.Text);
                }


                fabricpurchaseitemorderlist f = new fabricpurchaseitemorderlist()
                {

                    composition = txtcmp.Text.Trim().ToUpper(),
                    weight = txtweight.Text.Trim().ToUpper(),
                    width = txtwidth.Text.Trim().ToUpper(),
                    artno = txtartno.Text.Trim().ToUpper(),
                    bookitemid = _styleorderitemid,
                    lpono = 0,
                    color = _color,
                    currencyid = Convert.ToInt32(ddlcurrencyname.SelectedValue.ToString()),
                    currencyname = ddlcurrencyname.Text.ToUpper(),
                    inusedunitprice = Convert.ToDecimal(txtunitprice.Text),
                    moq = Convert.ToInt32(txtpqty.Text),
                    etfno = (_etfno),
                    vesselsailingdate = Convert.ToString(Convert.ToDateTime(dtpvessaldate.Text).ToString("dd/MMM/yyyy")),
                    totalusdprice = Convert.ToDecimal(txtpqty.Text) * Convert.ToDecimal(txtunitprice.Text),
                    inaedunitprice = _conversionvalue,
                    totalaedprice = Convert.ToDecimal(txtpqty.Text) * Convert.ToDecimal(_conversionvalue),
                    construction = txtcons.Text.Trim().ToUpper(),

                };
                context.fabricpurchaseitemorderlists.InsertOnSubmit(f);
                context.SubmitChanges();
                //Calculate_Qty(Convert.ToInt32(txtpqty.Text), Convert.ToDecimal(txtpqty.Text) * Convert.ToDecimal(txtunitprice.Text));
                bind_fabricitemlist();


            }
        }

        private void bind_fabricitemlist()
        {
            txttamt.Text = "0";
            txtTOqty.Text = "0";
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("getfabricpurchasebyzero");
            gvfabricpurchase.DataSource = null;
            Int32 _TOqty = 0;
            decimal _ttamt = decimal.Zero;

            if (dt != null && dt.Rows.Count > 0)
            {

                gvfabricpurchase.DataSource = dt;

                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    _TOqty += Convert.ToInt32(dt.Rows[j]["moq"].ToString());
                    _ttamt += Convert.ToDecimal(dt.Rows[j]["totalusdprice"].ToString());
                }
                lblcurrencyname.Text = dt.Rows[0]["currencyname"].ToString();
                txtTOqty.Text = _TOqty.ToString();
                txttamt.Text = _ttamt.ToString();
            }

        }
        private void bind_fabricitemlistbylpono()
        {
            txttamt.Text = "0";
            txtTOqty.Text = "0";
            decimal ttaed = decimal.Zero;
            DataTable dt = new DataTable();
            DataTable main = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_fabricdetails3("getfabricpurchasebyLPONO", _lpono);
            main = bal.IU_fabricdetails3("getfabricpurchasebyLPONO1", _lpono);
            gvfabricpurchase.DataSource = null;
            Int32 _TOqty = 0;
            decimal _ttamt = decimal.Zero;

            if (dt != null && dt.Rows.Count > 0)
            {
                txtapprovedbywhom.Text = main.Rows[0]["approvedby"].ToString();
                txtbankname.Text = main.Rows[0]["bankname"].ToString();
                //txtbulkship.Text = main.Rows[0]["bulk"].ToString();
                txtbuyername.Text = Common.Username1;
                txtfinishingref.Text = main.Rows[0]["finishingref"].ToString();
                txthandfeelref.Text = main.Rows[0]["handfeelref"].ToString();
                txthandloomref.Text = main.Rows[0]["handloomref"].ToString();
                txtpaymentandterms.Text = main.Rows[0]["paymentcode"].ToString();
                txtpurchaseorderdate.Text = main.Rows[0]["date"].ToString();
                txtshipby.Text = main.Rows[0]["shipby"].ToString();
                string suppliername = Common.GetSupplierName(Convert.ToInt32(main.Rows[0]["supplierid"].ToString()));
                txtsuppliername.Text = suppliername.ToString().ToUpper();
                ddlfcyname.Text = main.Rows[0]["factoryname"].ToString();
                ddlpriceoption.Text = main.Rows[0]["priceoption"].ToString();

                //DataTable dt3 = bal.GetPOSheet("getetfbasicdetailsbyid", Convert.ToInt32(_etfno));
                // if (dt3 != null && dt3.Rows.Count > 0)
                // {
                //     txtartno.Text = dt3.Rows[0]["artno"].ToString().ToUpper();
                //     txtcmp.Text = dt3.Rows[0]["composition"].ToString().ToUpper();
                //     txtcons.Text = dt3.Rows[0]["contruction"].ToString().ToUpper();
                //     txtweight.Text = dt3.Rows[0]["weight"].ToString().ToUpper();
                //     txtwidth.Text = dt3.Rows[0]["width"].ToString().ToUpper();

                // }

                gvfabricpurchase.DataSource = dt;

                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    _TOqty += Convert.ToInt32(dt.Rows[j]["moq"].ToString());
                    _ttamt += Convert.ToDecimal(dt.Rows[j]["totalusdprice"].ToString());
                    ttaed += Convert.ToDecimal(dt.Rows[j]["totalaedprice"].ToString());
                }
                lblcurrencyname.Text = dt.Rows[0]["currencyname"].ToString();
                txtTOqty.Text = _TOqty.ToString();
                txttamt.Text = _ttamt.ToString();
                txtTamtAED.Text = ttaed.ToString();
            }

        }
        public void Calculate_Qty(Int32 moq, decimal _amt)
        {
            txtTOqty.Text = "0";
            txttamt.Text = "0";
            txtTOqty.Text += moq;
            txttamt.Text += _amt;
        }
        private void txtsuppliername_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnlpono_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            Common c = new Common();
            erpdbDataContext context = new erpdbDataContext();
            string _testreport = "";
            if (rbtnno.Checked == true)
            {
                _testreport = "NO";
            }
            else if (rbtyes.Checked == false)
            {
                _testreport = "YES";
            }

            if (Validation_PurchaseOrder().Equals(true))
            {
                App_Code.fabricpurchaseorderlist f1 = new garment_erp2.App_Code.fabricpurchaseorderlist()
                {
                    supplierid = Convert.ToInt32(Common.GetSupplierid(txtsuppliername.Text)),
                    fyear = DateTime.Now.Year.ToString(),
                    importregid = 0,
                    importusername = "NULL",
                    piintodate = "NULL",
                    pisailingdate = "NULL",
                    invrefno = "null",
                    shipby = txtshipby.Text.Trim().ToUpper(),
                    importsectionexpecteddate = "null",
                    //composition = txtcomposition.Text.ToUpper(),
                    regid = Common.UserID,
                    date = DateTime.Now.ToString("dd/MMM/yyyyy"),
                    //bookno = Convert.ToInt32(ddlbookno.Text),
                    factoryname = Common.Factoryname,
                    finaldestination = ddldelever.Text.Trim().ToUpper(),
                    finishingref = txtfinishingref.Text.Trim().ToUpper(),
                    handloomref = txthandloomref.Text.Trim().ToUpper(),
                    istestedreport = _testreport.ToUpper(),
                    partialshipment = ddlpartialship.Text.Trim().ToUpper(),
                    paymentcode = txtpaymentandterms.Text.ToUpper(),
                    priceoption = ddlpriceoption.Text.Trim().ToUpper(),
                    //ttpayment = txtttpayment.Text,
                    handfeelref = txthandfeelref.Text.Trim().ToUpper(),
                    bankname = txtbankname.Text.Trim().ToUpper(),
                    portofdischarge = ddlportofdischarge.Text.Trim().ToUpper(),
                    username = Common.Username1,
                    approvedby = txtapprovedbywhom.Text.Trim().ToUpper(),

                };
                context.fabricpurchaseorderlists.InsertOnSubmit(f1);
                context.SubmitChanges();
                if (f1.lpono > 0)
                {

                    DataTable dt2 = new DataTable();
                    dt2 = null;
                    dt2 = bal.Getpklist("getfabricpurchasebyzero");
                    for (int k = 0; k < dt2.Rows.Count; k++)
                    {
                        update_bomlist(f1.lpono, Convert.ToString(Convert.ToDateTime(dtpvessaldate.Text).ToString("dd/MMM/yyyy")), f1.date, "TO BE CONFORMED", Convert.ToInt32(dt2.Rows[k]["bookitemid"].ToString()), Convert.ToInt32(dt2.Rows[k]["lpoitemid"].ToString()));
                    }
                    update_lponum(f1.lpono);
                }
                MessageBox.Show(f1.lpono + "LPO NUMBER GENERATED", "PURCHASE NUMBER", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //var all = (from x in context.styleorderitemdetails
                //           join x2 in context.styleordernumbers
                //           on x.styleorderid equals x2.styleorderid
                //           where x.styleorderitemid == _styleorderitemid
                //           select x).ToList();
                //string towhom = string.Empty;
                //if (all.Count() > 0)
                //{
                //    var getidusertowhom = (from x in context.registrations
                //                           where x.regid == Convert.ToInt32(all[0].regid)
                //                           select new
                //                           {
                //                               x.username,
                //                               x.companyid,

                //                           }).ToList();
                //    towhom = getidusertowhom.Single().companyid;


                //    sendEMailThroughOUTLOOK(f1.lpono, Common.companyid, towhom);
                //}

                notifyIcon1.ShowBalloonTip(2000, "FABRIC PURCHSE ORDER", " " + f1.lpono + " LPO NUMBER GENERATED !", ToolTipIcon.Info);

                notifyIcon1.Visible = true;

                CLEAR();
            }
        }

        private string ConvertDataTableToHTMLTable(Int32 _bookno, string towhome)
        {
            StringBuilder sbuilder = new StringBuilder();
            sbuilder.Append("<html><head></head><title>Converting the datatable to a html table</title></head><body>");
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_fabricdetails3("GETORDERPLACE_Mailtofabricsection", _bookno);


            sbuilder.Append("<table border=1><tr>");

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sbuilder.Append("<td><strong>" + dt.Columns[i].ColumnName + "</strong></td>");
            }

            sbuilder.Append("</tr>");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                sbuilder.Append("<tr>");
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    sbuilder.Append("<td>" + dt.Rows[i][j].ToString() + "</td>");
                }
                sbuilder.Append("</tr>");
            }

            sbuilder.Append("</table>");

            sbuilder.Append("</body></html>");
            return sbuilder.ToString();
        }


        public void sendEMailThroughOUTLOOK(Int32 _bookno, string senderemailid, string towhome)
        {
            erpdbDataContext context = new erpdbDataContext();


            Common c = new Common();

            try
            {
                // Create the Outlook application.
                Microsoft.Office.Interop.Outlook.Application oApp = new Microsoft.Office.Interop.Outlook.Application();
                // Create a new mail item.
                Microsoft.Office.Interop.Outlook.MailItem oMsg = (Microsoft.Office.Interop.Outlook.MailItem)oApp.CreateItem(Microsoft.Office.Interop.Outlook.OlItemType.olMailItem);
                // Set HTMLBody. 
                //add the body of the email
                //oMsg.HTMLBody = ConvertDataTableToHTMLTable(_bookno, senderemailid, towhome);
                //Add an attachment.
                //String sDisplayName = "MyAttachment";
                //int iPosition = (int)oMsg.Body.Length + 1;
                //int iAttachType = (int)Microsoft.Office.Interop.Outlook.OlAttachmentType.olByValue;
                //now attached the file
                //Microsoft.Office.Interop.Outlook.Attachment oAttach = oMsg.Attachments.Add(@"D:\\aaa.jpg", iAttachType, iPosition, sDisplayName);
                //Subject line
                oMsg.Subject = "FABRIC PURCHASE DETAILS";
                // Add a recipient.
                Microsoft.Office.Interop.Outlook.Recipients oRecips = (Microsoft.Office.Interop.Outlook.Recipients)oMsg.Recipients;
                // Change the recipient in the next line if necessary.
                Microsoft.Office.Interop.Outlook.Recipient oRecip = (Microsoft.Office.Interop.Outlook.Recipient)oRecips.Add("erp@fashions4ever.ae");
                oRecip.Resolve();
                // Send.
                oMsg.Send();
                // Clean up.
                oRecip = null;
                oRecips = null;
                oMsg = null;
                oApp = null;
                MessageBox.Show("Successful!");
            }//end of try block
            catch (System.Exception ex)
            {
            }//end of catch

            //var query1 = (from x in context.styleorderitemdetails
            //              join x2 in context.styleordernumbers
            //              on x.styleorderid equals x2.styleorderid
            //              join x3 in context.createbomdetails
            //              on x.styleorderitemid equals x3.styleorderitemid
            //              join x4 in context.trimssubcategorydetails
            //              on x3.trimssubcategoryid equals x4.trimssubcategoryid
            //              where x.styleorderid == _bookno && x3.status == "ORDER PLACE"
            //              select new
            //              {
            //                  //x.subcategoryname,
            //                  x4.subcategoryname,
            //                  x.etfno,
            //                  x.color,
            //                  x.buyercolorref,
            //                  bookno = x2.styleorderid,
            //                  x2.date,
            //                  x2.brandname,
            //                  x2.season,
            //                  //x2.garmentdeliverdate,
            //                  x.garmentdeleverydate,
            //                  //x2.fabricrequiredinhousedate,
            //                  x.fabricrequirdinhousedate,
            //                  //x.fabricinunit,
            //                  fabricinunit = x3.unitinqty,
            //                  x3.totalqty,
            //                  purchasestatus = x3.status,
            //                  USERNAME = c.GetUserName(x2.regid.Value.ToString()),
            //              }).ToList();

            //if (query1.Count() > 0)
            //{
            //    List<string> ls = new List<string>();
            //    string _subcategoryname = query1[0].subcategoryname;
            //    string _brandname = query1[0].brandname;
            //    string _etfno = query1[0].etfno;
            //    Int32 _orderqty = Convert.ToInt32(query1[0].totalqty);
            //    string _fabricinunit = query1[0].fabricinunit;
            //    string _season = query1[0].season;
            //    string _gmt = query1[0].garmentdeleverydate;
            //    string _fabricinhousedate = query1[0].fabricrequirdinhousedate;
            //    string _buyercolorreference = query1[0].buyercolorref;
            //    string _color = query1[0].color;
            //    string _pstat = query1[0].purchasestatus;
            //    string _uname = query1[0].USERNAME;
            //    string _var = string.Empty;
            //    string _var1 = string.Empty;
            //    for (int i = 0; i < query1.Count(); i++)
            //    {
            //        if (i == 0)
            //        {
            //            _var = "ETF NO " + query1[i].etfno + "<br/> COLOR " + query1[i].color + "<br/>  BUYER COLOR REF " + query1[i].buyercolorref + "<br/>  TOTAL  QTY " + query1[i].totalqty + "<br/>  UNIT IN QTY " + query1[i].fabricinunit;
            //            _var1 = _var;
            //        }
            //        else
            //        {
            //            _var = "ETF NO " + query1[i].etfno + "<br/> COLOR " + query1[i].color + "<br/>  BUYER COLOR REF " + query1[i].buyercolorref + "<br/>  TOTAL QTY " + query1[i].totalqty + "<br/>  UNIT IN QTY " + query1[i].fabricinunit;

            //            _var1 = "<br/>   &&  " + _var;
            //        }
            //    }

            //    System.Net.Mail.SmtpClient server = new System.Net.Mail.SmtpClient();
            //    server.Port = 587;
            //    server.EnableSsl = true;
            //    server.Host = "smtp.fashions4ever.ae";
            //    server.Credentials = new System.Net.NetworkCredential("erp@fashions4ever.ae", "sohel007");
            //    server.UseDefaultCredentials = false;
            //    //senderemailid
            //    MailMessage mail = new MailMessage();
            //    mail.From = new MailAddress("erp@fashions4ever.ae");

            //    mail.To.Add("erp@fashions4ever.ae");
            //    //mail.To.Add(senderemailid + "," + "merchandising3@eurotrs.ae");
            //    //mail.CC.Add("euro_trs@emirates.net.ae");

            //    mail.Subject = "ERP - FABRIC BOOKING DETAILS";
            //    mail.Body = "<html><body><p><font color=blue>ERP - FABRIC BOOKING</font></p><br>"
            //      + "<font color=blue>"
            //      + "<table border=1>"
            //      + "<tr><td>Brand Name:</td><td>" + _brandname + "</td></tr>"
            //      + "<tr><td>BOOK NO:</td><td> " + _bookno + " </td></tr>"
            //      + "<tr><td>Fabric Type :</td><td>" + _subcategoryname + "</td></tr>"
            //      + "<tr><td>Season:</td><td>" + _season + "</td></tr>"
            //      + "<tr><td>Garment Deliver Date:</td><td>" + _gmt + "</td></tr>"
            //      + "<tr><td>Fabric IN HOUSE DATE:</td><td>" + _fabricinhousedate + "</td></tr>"
            //      + "<tr><td>DESCRIP TION:</td><td>" + _var1 + "</td></tr>"
            //      + "<tr><td>USERNAME:</td><td>" + _uname + "</td></tr>"
            //      + "<tr><td colospan=2>THIS MAIL SENT(AUTO) FROM ERP SYSTEM</td></tr></ul></b></font></body></html>";


            //    mail.IsBodyHtml = true;

            //    try
            //    {
            //        //this.Cursor = Cursor.
            //        //this.Cursor = Cursors.WaitCursor;
            //        server.Send(mail);
            //        //this.Cursor = Cursors.Arrow;
            //        MessageBox.Show("MAIL SENT SUCCESSFULLY", "MAIL", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //        //lblmessage1.Text = "SENT";
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show("MAIL NOT SENT ,Due to some reason" + ex.Message, "MAIL", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //}
        }

        private void CLEAR()
        {
            txtapprovedbywhom.Text = "";
            txtartno.Text = "";
            txtbankname.Text = "";
            txtbulkship.Text = "";
            txtbuyername.Text = "";
            txtcmp.Text = "";
            txtcons.Text = "";
            txtfinishingref.Text = "";
            txthandfeelref.Text = "";
            txthandloomref.Text = "";
            ddlpartialship.Text = "";
            txtpaymentandterms.Text = "";
            txtpqty.Text = "";
            txtpurchaseorderdate.Text = "";
            txtshipby.Text = "";
            txtsuppliername.Text = "";
            txtunitprice.Text = "";
            txtweight.Text = "";
            txtwidth.Text = "";

        }

        private void update_bomlist1(int p, string p_2, string p_3, string p_4, Int32 _bookitemid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.updatebomlist1("updatebomlistbylpono", p, p_2, p_3, p_4, _bookitemid);

        }
        private void update_bomlist(int p, string p_2, string p_3, string p_4, Int32 _bookitemid, Int32 _lpoitemid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.updatebomlist("updatebomlistbylpono", p, p_2, p_3, p_4, _bookitemid, _lpoitemid);

        }

        private void update_lponum(int lpono)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getsubcategorynamebyid("updatelponumber", lpono);

        }

        private void txtpqty_LostFocus(object sender, EventArgs e)
        {
            //decimal _moq = decimal.Zero;
            //_moq = Convert.ToDecimal(Convert.ToDecimal(5) + Convert.ToDecimal("100.00")) / 100;
            //_moq = Convert.ToDecimal(Convert.ToDecimal(txtpqty.Text) * _moq);
            ////totalexces = Convert.ToDecimal(Convert.ToDecimal(txtfabexcess.Text) + Convert.ToDecimal("100.00")) / 100;
            ////_ttqty = Convert.ToDecimal(txtfabttqty.Text) * Convert.ToDecimal(txtfabconsup.Text);
            ////_ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);

            //if (_moq >= _requiredqty)
            //{
            //    MessageBox.Show("Dear " + Common.username1 + ", PURCHASE QTY IS 5 % EXCESS ALONG WITH MERCHANDER REQUIRED QTY ", "Alert?", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //else if (Convert.ToDecimal(txtpqty.Text) <= _requiredqty)
            //{
            //    MessageBox.Show("Dear " + Common.username1 + ", PURCHASE QTY IS LESS THEN MERCHANDER REQUIRED QTY ", "Alert?", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnClear1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlcurrencyname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            //
            if (e.KeyCode == Keys.Enter)
            {
                bind_orderitemlist();
            }

        }


    }
}
