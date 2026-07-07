using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;

namespace garment_erp2.ADMIN
{
    public partial class bookingconfirmation : Form
    {
        public bookingconfirmation()
        {
            InitializeComponent();
        }

        private void txtbookingno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ClearAll();

                getbookingdetails(Convert.ToInt32(txtbookingno.Text));
               

            }
        }
        private void getbookingdetails(int booking)
        {

            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal._bookingview("getcolorwiseqty1LIST", booking);
            gvItem.Columns.Clear();

            if (dt.Rows.Count > 0)
            {
                gvItem.DataSource = dt;
                Common.gridcolor1(gvItem);

                DataTable dt1 = new DataTable();
                dt1 = bal._bookingview("getcolorwiseqty1", booking);

                label24.Text = dt.Rows[0]["CURRENCY"].ToString();

                txtorderdate.Text = dt1.Rows[0]["date"].ToString();
                txtbrandname.Text = dt1.Rows[0]["brandname"].ToString();
                txtbuyeremref.Text = dt1.Rows[0]["buyeremref"].ToString();
                txtdeleveryterms.Text = dt1.Rows[0]["deleveryterms"].ToString();
                ddldeleveryterms.Text = dt1.Rows[0]["deleveryterms"].ToString();
                txtetno.Text = dt1.Rows[0]["etno"].ToString();
                txtfabricfinishingref.Text = dt1.Rows[0]["fabricfinishref"].ToString();
                txtfactoryname.Text = dt1.Rows[0]["factoryname"].ToString();
                txthandloomref.Text = dt1.Rows[0]["handloomref"].ToString();
                txtprepared.Text = dt1.Rows[0]["username"].ToString();
                txtproductname.Text = dt1.Rows[0]["productname"].ToString();
                txtremark.Text = dt1.Rows[0]["remark"].ToString();
                txtseason.Text = dt1.Rows[0]["season"].ToString();
                txtshipby.Text = dt1.Rows[0]["shipby"].ToString();
                //_TXTTESTEDCOMPOSITION.Text = dt1.Rows[0]["TESTEDCOMPOSITION"].ToString();
                //ttcmvalue.Text = dt1.Rows[0]["totalcmvalue"].ToString();
                //lblcmcurrencyname.Text = dt1.Rows[0]["cmcurrencyname"].ToString();
                DataTable dt11 = new DataTable();
                dt11 = bal.IU_fabricdetails3("getcolorwiseqty1_total", booking);
                txtoqty.Text = dt11.Rows[0][0].ToString();
                txtTamt.Text = dt11.Rows[0][1].ToString();
                txttotalamt.Text = dt11.Rows[0][2].ToString();
                txtcstusage.Text = dt1.Rows[0]["buyusage"].ToString();
                txtcmvalue.Text = dt1.Rows[0]["CM_value"].ToString();
                txtbuyeremaildetails.Text = dt1.Rows[0]["buyeremrefdetails"].ToString();
                if (dt1.Rows[0]["confirmremark"].ToString() != "")
                {
                    txtconremark.Text = dt1.Rows[0]["confirmremark"].ToString();
                }
                else { txtconremark.Text = "1. NEED - BOM -TO BE READY WITHIN 7 DAYS WITH FULL USAGE -COSTING FOR APPROVAL"; }
                lblbookingconfirmation.Text = dt1.Rows[0]["bookingconfstatus"].ToString();
                txtbuyerenquiryno.Text = dt1.Rows[0]["buyerenquiryid"].ToString();
                garmentcstval(Convert.ToInt32(dt1.Rows[0]["buyerenquiryid"].ToString()));
                LBLBOMSTAUS.Text = dt1.Rows[0]["bomstatus"].ToString();

                gvItem.Columns["Buyer OrderNo"].Width = 120;
                gvItem.Columns["Buyer Code"].Width = 120;
                gvItem.Columns["Buyer StyleNo"].Width = 120;
                gvItem.Columns["ETF NO"].Width = 75;
                gvItem.Columns["COLOR"].Width = 75;
                gvItem.Columns["BCR"].Width = 75;
                gvItem.Columns["OQTY"].Width = 75;
                gvItem.Columns["GMT VAL"].Width = 75;
                gvItem.Columns["CURRENCY"].Width = 75;
                gvItem.Columns["GMT DT"].Width = 100;
                gvItem.Columns["INTO DT"].Width = 100;
                gvItem.Columns["PLN DT"].Width = 100;
                gvItem.Columns["styleorderitemid"].Visible = false;
                
                DataGridViewButtonColumn btn111 = new DataGridViewButtonColumn();

                gvItem.Columns.Add(btn111);
                btn111.HeaderText = "GmtCst";
                btn111.Text = "Click Me";
                btn111.Name = "btngmtcst";
                btn111.UseColumnTextForButtonValue = true;

            }
        }

        private void garmentcstval(int p)
        {
            //erpdbDataContext context = new erpdbDataContext();
            //var alldetails = (from x in context.buyerenquirydetails
            //                  where x.buyerenquiryid == p
            //                  select x).ToList();
            //if (alldetails.Count() > 0)
            //{
            //    LBLTRIMVAL.Text = alldetails[0].trimsvalue.ToString();
            //    lblwastageval.Text = alldetails[0].wastage.ToString();
            //    LBLTESTINGVAL.Text = alldetails[0].testing.ToString();
            //    LBLSHIPPINGVAL.Text = alldetails[0].shipping.ToString();
            //    LBLFINANCEVAL.Text = alldetails[0].finance.ToString();
            //    LBLOVERHEADVAL.Text = alldetails[0].overhead.ToString();
            //    LBLCMVAL.Text = alldetails[0].cmvale.ToString();
            //    LBLMARGINVAL.Text = alldetails[0].margine.ToString();
            //    LBLFINALCSTVAL.Text = alldetails[0].ttlgmcost.ToString();

            //    if (LBLTRIMVAL.Text == "") { LBLTRIMVAL.Text = "0"; }
            //    if (lblwastageval.Text == "") { lblwastageval.Text = "0"; }
            //    if (LBLTESTINGVAL.Text == "") { LBLTESTINGVAL.Text = "0"; }
            //    if (LBLSHIPPINGVAL.Text == "") { LBLSHIPPINGVAL.Text = "0"; }
            //    if (LBLFINANCEVAL.Text == "") { LBLFINANCEVAL.Text = "0"; }
            //    if (LBLOVERHEADVAL.Text == "") { LBLOVERHEADVAL.Text = "0"; }
            //    if (LBLCMVAL.Text == "") { LBLCMVAL.Text = "0"; }
            //    if (LBLMARGINVAL.Text == "") { LBLMARGINVAL.Text = "0"; }
            //    if (LBLFINALCSTVAL.Text == "") { LBLFINALCSTVAL.Text = "0"; }

            //    LBLTTLVAL.Text = Convert.ToString(Convert.ToDecimal(LBLTRIMVAL.Text) + Convert.ToDecimal(lblwastageval.Text) + Convert.ToDecimal(LBLTESTINGVAL.Text) + Convert.ToDecimal(LBLSHIPPINGVAL.Text) + Convert.ToDecimal(LBLFINANCEVAL.Text) + Convert.ToDecimal(LBLOVERHEADVAL.Text) + Convert.ToDecimal(LBLCMVAL.Text));
            //}
        }
        public void ClearAll()
        {
            label24.Text = "";

            txtorderdate.Text = "";
            txtbrandname.Text = "";
            txtbuyeremref.Text = "";
            txtdeleveryterms.Text = "";
            txtetno.Text = "";
            txtfabricfinishingref.Text = "";
            txtfactoryname.Text = "";
            txthandloomref.Text = "";
            txtprepared.Text = "";
            txtproductname.Text = "";
            txtremark.Text = "";
            txtseason.Text = "";
            txtshipby.Text = "";
            _TXTTESTEDCOMPOSITION.Text = "";
            txtoqty.Text = "";
            txtTamt.Text = "";
            txttotalamt.Text = "";
            chkcmvalue.Checked = false;
            txtcmvalue.Text = "";
            _TXTTESTEDCOMPOSITION.Text = "";
            gvItem.DataSource = null;
            txtconremark.Text = "";
            chkbomapproval.Checked = false;
        }

        private void chkcmvalue_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcmvalue.Checked == true)
            {
                pnlcmvalue.Visible = true;
                txtcmvalue.Focus(); txtcstusage.TabIndex = 1; txtconremark.TabIndex = 2; btnupdate.TabIndex = 3;
            }
            else if (chkcmvalue.Checked == false) { pnlcmvalue.Visible = false; }
        }
        private bool Validation_Confirmation()
        {
            bool flag = false;

            try
            {
                if (txtcmvalue.Text.ToString().Trim() == "" || txtcmvalue.Text.ToString().Trim() == null || txtcmvalue.Text.ToString().Trim() == "0")
                {
                    MessageBox.Show("Required CM Value!"); txtcmvalue.Focus();
                }
                if (txtcstusage.Text.ToString().Trim() == "" || txtcstusage.Text.ToString().Trim() == null || txtcstusage.Text.ToString().Trim() == "0")
                {
                    MessageBox.Show("Required Cost Usage!"); txtcstusage.Focus();
                }
                if (txtconremark.Text.ToString().Trim() == "" || txtconremark.Text.ToString().Trim() == null || txtconremark.Text.ToString().Trim() == "0")
                {
                    MessageBox.Show("Required Confirmation Remark!"); txtconremark.Focus();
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
        private void btnupdate_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (Validation_Confirmation().Equals(true))
            {
                if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1.ToUpper() + ", Do you want Confirm Booking .... ?", "Booking ConFirmation?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;
                    dt = bal._bookingConfirmation("updatebookingconfirmation", Convert.ToInt32(txtbookingno.Text), txtconremark.Text.Trim().ToUpper(), txtcmvalue.Text.Trim(), Common.UserID);
                    DataTable dt2 = new DataTable();
                    dt2 = bal.updatecmvalbuyerenquiryid("updatecmvalbuyerenquiryid", Convert.ToInt32(txtbuyerenquiryno.Text), Convert.ToDecimal(txtcmvalue.Text.Trim()));

                    ClearAll();
                    getbookingdetails(Convert.ToInt32(txtbookingno.Text));

                    MessageBox.Show("Update Successfully");
                }
            }
        }

        private void txtbookingno_TextChanged(object sender, EventArgs e)
        {

        }
        private DataTable bind_viewbuyerenquirylist_histry()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //gvenquiryitemlist.DataSource = null;
            dt = bal.selectallbuyerenquiryhistryreportlist11("selectallbuyerenquiryhistryreportlist1", Convert.ToInt32(txtbuyerenquiryno.Text.Trim()));

            return dt;
        }
        private void VIEWCOMMENTLIST_Admin(int p)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            string _commentlistC = "";
            List<string> ls = new List<string>();
            List<string> lsC = new List<string>();
            richTextBox1.Text = "";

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
                        richTextBox1.SelectionFont = font;
                        richTextBox1.ForeColor = Color.Red;
                        richTextBox1.Text += _commentlist.ToUpper();
                        richTextBox1.SelectionAlignment = HorizontalAlignment.Right;
                        richTextBox1.AutoWordSelection = true;

                    }
                    else if (getcomment[j].colorref == "BLUE")
                    {
                        Font font = new Font("Tahoma", 8, FontStyle.Regular);
                        richTextBox1.SelectionFont = font;
                        richTextBox1.ForeColor = Color.Blue;
                        richTextBox1.Text += _commentlist.ToUpper();
                        richTextBox1.SelectionAlignment = HorizontalAlignment.Left;


                    }
                    else if (getcomment[j].colorref == "GREEN")
                    {
                        Font font = new Font("Tahoma", 8, FontStyle.Regular);
                        richTextBox1.SelectionFont = font;
                        richTextBox1.ForeColor = Color.Blue;
                        richTextBox1.Text += _commentlist.ToUpper();
                        richTextBox1.SelectionBackColor = Color.BurlyWood;
                        richTextBox1.SelectionAlignment = HorizontalAlignment.Center;

                    }
                    //ls.Add(_commentlist);
                    //lsC.Add(_commentlistC);
                }
            }
        }
        private void chkenquiryno_CheckedChanged(object sender, EventArgs e)
        {
            if (chkenquiryno.Checked == true)
            {
                pnlenquirylist.Visible = true;
                pnlenquirylist.BringToFront();
                pnlgmtcst.Visible = false;
                //gvenquiryitemlist.DataSource = null;
                DataTable dt1 = new DataTable();
                dt1 = bind_viewbuyerenquirylist_histry();
                //gvenquiryitemlist.DataSource = dt1;
                if (dt1.Rows.Count > 0)
                {
                    pnlenquirylist.Height = 1262;
                    richTextBox1.Height = 1000;

                    LBLOPENTIME.Text = dt1.Rows[0]["OPENTIME"].ToString();
                    LBLCLOSINGTIME.Text = dt1.Rows[0]["closingdatetime"].ToString();
                    LBLENQUIRYSTATUS.Text = dt1.Rows[0]["ENQSTATUS"].ToString().ToUpper();

                    VIEWCOMMENTLIST_Admin(Convert.ToInt32(txtbuyerenquiryno.Text.Trim()));
                    //    gvenquiryitemlist.Columns["styleorderitemid"].Visible = false;
                    //  Common.gridcolor2(gvenquiryitemlist);
                }
            }
            else if (chkenquiryno.Checked == false)
            {
                pnlenquirylist.Visible = false;
                //gvenquiryitemlist.DataSource = null;
            }
        }

        private void bookingconfirmation_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.Text = "ORDER CONFORMATION ";

        }

        private void txtbuyeremaildetails_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvItem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == gvItem.Columns["btngmtcst"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvItem["styleorderitemid", e.RowIndex].Value.ToString());


                DataTable dt = new DataTable();
                dt = null;
                dt = bal.getgmtcostbyid("getgmtcostbyid", _id);
                if (dt.Rows.Count > 0)
                {
                    lbladminid.Text = _id.ToString();
                    pnlgmtcst.Visible = true;
                    pnlgmtcst.BringToFront();

                    txtbuyusage_admin.Text = dt.Rows[0]["buyusage"].ToString();
                    txtcostusage_admin.Text = dt.Rows[0]["cstusage"].ToString();
                    txtcmvalue_admin.Text = dt.Rows[0]["cmvale"].ToString();
                    txtgmtval_admin.Text = dt.Rows[0]["ttlgmcost"].ToString();
                    textBox1.Text = dt.Rows[0]["convertcurrencyname"].ToString();
                    txtadminfbprice.Text = dt.Rows[0]["fbprice"].ToString();
                    txtadminfbpriceuom.Text = dt.Rows[0]["fbunit"].ToString();
                    txttmval.Text = dt.Rows[0]["trimsvalue"].ToString();
                    txtshippingval.Text = dt.Rows[0]["shipping"].ToString();
                    txtoverheadval.Text = dt.Rows[0]["overhead"].ToString();
                    txtfinanceval.Text = dt.Rows[0]["finance"].ToString();
                    txtfrieghtval.Text = dt.Rows[0]["frieghtval"].ToString();
                    txtwstageval.Text = dt.Rows[0]["wastage"].ToString();
                    txttestingval.Text = dt.Rows[0]["testing"].ToString();
                    txtduty.Text = dt.Rows[0]["dutypercentage"].ToString();
                    txtemtval.Text = dt.Rows[0]["emtvalue"].ToString();
                    txtncr.Text = dt.Rows[0]["ncrvalue"].ToString();
                    txtdiscount.Text = dt.Rows[0]["discountpercentage"].ToString();
                    if (dt.Rows[0]["oprand"].ToString().ToUpper() == "DIVISION") { rbtdivid.Checked = true; rbtmultiply.Checked = false; }
                    if (dt.Rows[0]["oprand"].ToString().ToUpper() == "") { rbtdivid.Checked = false; rbtmultiply.Checked = false; }
                    if (dt.Rows[0]["oprand"].ToString().ToUpper() == "MULTIPLICATION") { rbtdivid.Checked = false; rbtmultiply.Checked = true; }

                    txtconvertvalue.Text = dt.Rows[0]["convertvalue"].ToString();
                    txtmargine.Text = dt.Rows[0]["margine"].ToString();
                    txtgmtcstval.Text = dt.Rows[0]["finalgmtcost"].ToString();
                    lblgmtdtp.Text = dt.Rows[0]["fbsellingdt"].ToString();
                    txtconditin_admin.Text = dt.Rows[0]["condition"].ToString();
                    lblgmtcstusername.Text = "CREATE BY :- " + dt.Rows[0]["username"].ToString().ToUpper();
                    lblgmtcstusername.ForeColor = Color.Blue;

                }
                //pnladmin.Visible = true;
                //pnladmin.BringToFront();
                //CONTROL_ADMINTABINDEX();

            }
        }

        private void txtadminfbprice_TextChanged(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {
            pnlgmtcst.Visible = false;
        }

        private void chkbomapproval_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbomapproval.Checked == true)
            {
                pnlbomapproval.Visible = true;
                txtbomapprovalremark.Focus(); txtbomapprovalremark.TabIndex = 1;
            }
            else if (chkbomapproval.Checked == false) { pnlbomapproval.Visible = false; }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            bookinghistryreportdetail b = new bookinghistryreportdetail()
            {
                comment = txtbomapprovalremark.Text.Trim().ToUpper(),
                datetime = DateTime.Now,
                styleorderid = Convert.ToInt32(txtbookingno.Text),
                username = Common.Username1,
            };
            context.bookinghistryreportdetails.InsertOnSubmit(b);
            context.SubmitChanges();
            if (b.bookinghistryid > 0)
            {
                var getbomlist = (from x in context.styleordernumbers
                                  where x.styleorderid == Convert.ToInt32(txtbookingno.Text)
                                  select x).ToList();

                if (getbomlist.Count() > 0)
                {
                    foreach (App_Code.styleordernumber sm in getbomlist)
                    {
                        sm.freezdate = DateTime.Now.ToString();
                        sm.bomstatus = "APPROVED";
                        context.SubmitChanges();
                    }
                }
                MessageBox.Show("UPDATE SUCCESSFULLY");
                ClearAll();
                getbookingdetails(Convert.ToInt32(txtbookingno.Text));

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            bookinghistryreportdetail b = new bookinghistryreportdetail()
            {
                comment = txtbomapprovalremark.Text.Trim().ToUpper(),
                datetime = DateTime.Now,
                styleorderid = Convert.ToInt32(txtbookingno.Text),
                username = Common.Username1,
            };
            context.bookinghistryreportdetails.InsertOnSubmit(b);
            context.SubmitChanges();
            if (b.bookinghistryid > 0)
            {
                var getbomlist = (from x in context.styleordernumbers
                                  where x.styleorderid == Convert.ToInt32(txtbookingno.Text)
                                  select x).ToList();

                if (getbomlist.Count() > 0)
                {
                    foreach (App_Code.styleordernumber sm in getbomlist)
                    {
                        sm.freezdate = DateTime.Now.ToString();
                        sm.bomstatus = "OPEN";
                        context.SubmitChanges();
                    }
                }
                MessageBox.Show("UPDATE SUCCESSFULLY");
                ClearAll();
                getbookingdetails(Convert.ToInt32(txtbookingno.Text));

            }
        }

        private void txtbomapprovalremark_TextChanged(object sender, EventArgs e)
        {

        }

        private void pnlcmvalue_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
