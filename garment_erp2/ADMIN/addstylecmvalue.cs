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
    public partial class addstylecmvalue : Form
    {
        public string _mode = string.Empty;

        public addstylecmvalue()
        {
            InitializeComponent();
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
                if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want Confirm Booking .... ?", "booking confirmation?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;
                    dt = bal._bookingConfirmation("updatebookingconfirmation", Convert.ToInt32(txtbookingno.Text), txtconremark.Text.Trim().ToUpper(), txtcmvalue.Text.Trim(), Common.UserID);
                    MessageBox.Show("UPDATE SUUCESSFULLY");
                    ClearAll();
                    getbookingdetails(Convert.ToInt32(txtbookingno.Text));


                }
            }
        }

        private void txtbookingno_TextChanged(object sender, EventArgs e)
        {
            ClearAll();
            getbookingdetails(Convert.ToInt32(txtbookingno.Text));

        }
        private void getbookingdetails(int booking)
        {

            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_fabricdetails3("getcolorwiseqty1", booking);
            if (dt.Rows.Count > 0)
            {
                gvItem.Columns.Clear();

                gvItem.DataSource = dt;
                Common.gridcolor1(gvItem);

                DataTable dt1 = new DataTable();
                dt1 = bal.IU_fabricdetails3("getcolorwiseqty", booking);

                label24.Text = dt.Rows[0]["currencyname"].ToString();

                txtorderdate.Text = dt1.Rows[0]["date"].ToString();
                txtbrandname.Text = dt1.Rows[0]["brandname"].ToString();
                txtbuyeremref.Text = dt1.Rows[0]["buyeremref"].ToString();
                txtdeleveryterms.Text = dt1.Rows[0]["deleveryterms"].ToString();
                txtetno.Text = dt1.Rows[0]["etno"].ToString();
                txtfabricfinishingref.Text = dt1.Rows[0]["fabricfinishref"].ToString();
                txtfactoryname.Text = dt1.Rows[0]["factoryname"].ToString();
                txthandloomref.Text = dt1.Rows[0]["handloomref"].ToString();
                txtprepared.Text = dt1.Rows[0]["username"].ToString();
                txtproductname.Text = dt1.Rows[0]["productname"].ToString();
                txtremark.Text = dt1.Rows[0]["remark"].ToString();
                txtseason.Text = dt1.Rows[0]["season"].ToString();
                txtshipby.Text = dt1.Rows[0]["shipby"].ToString();
                _TXTTESTEDCOMPOSITION.Text = dt1.Rows[0]["TESTEDCOMPOSITION"].ToString();
                ttcmvalue.Text = dt1.Rows[0]["CM_value"].ToString();
                lblcmcurrencyname.Text = dt1.Rows[0]["cmcurrencyname"].ToString();
                DataTable dt11 = new DataTable();
                dt11 = bal.IU_fabricdetails3("getcolorwiseqty1_total", booking);
                txtoqty.Text = dt11.Rows[0][0].ToString();
                txtTamt.Text = dt11.Rows[0][1].ToString();
                txttotalamt.Text = dt11.Rows[0][2].ToString();

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvItem.Columns.Add(btn1);
                btn1.HeaderText = "NewGmtValue";
                btn1.Text = "Add";
                btn1.Name = "btnshowdetails1";
                btn1.UseColumnTextForButtonValue = true;

            }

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
            ttcmvalue.Text = "";
            lblcmcurrencyname.Text = "";
            txtoqty.Text = "";
            txtTamt.Text = "";
            txttotalamt.Text = "";
            chkcmvalue.Checked = false;
            ttcmvalue.Text = "";
            txtcmvalue.Text = "";
            _TXTTESTEDCOMPOSITION.Text = "";
            lblcmcurrencyname.Text = "|";
            gvItem.DataSource = null;
        }

        private void txtbookingno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ClearAll();
                getbookingdetails(Convert.ToInt32(txtbookingno.Text));
            }
        }

        private void addstylecmvalue_Load(object sender, EventArgs e)
        {
            txtbookingno.Focus();
            this.WindowState = FormWindowState.Maximized;
            if (_mode.ToUpper() == "UPDATE")
            {
                chkcmvalue.Visible = false;
                pnlcmvalue.Visible = false;

            }
        }

        private void txtcmvalue_TextChanged(object sender, EventArgs e)
        {
            decimal _totalcmvalue = decimal.Zero;
            if (txtcmvalue.Text == "") { txtcmvalue.Text = "0"; }
            if (txtoqty.Text == "") { txtoqty.Text = "0"; }
            _totalcmvalue = Convert.ToDecimal(txtcmvalue.Text) * Convert.ToDecimal(txtoqty.Text);
            ttcmvalue.Text = Convert.ToString(decimal.Round(_totalcmvalue, 2));
        }
        private void txtcmvalue_KeyDown(object sender, KeyEventArgs e)
        {


        }

        private void txtcmvalue_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtcmvalue_Leave(object sender, EventArgs e)
        {
            decimal _totalcmvalue = decimal.Zero;
            if (txtcmvalue.Text == "") { txtcmvalue.Text = "0"; }
            if (txtoqty.Text == "") { txtoqty.Text = "0"; }
            _totalcmvalue = Convert.ToDecimal(txtcmvalue.Text) * Convert.ToDecimal(txtoqty.Text);
            ttcmvalue.Text = Convert.ToString(decimal.Round(_totalcmvalue, 2));
        }

        private void gvItem_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void chkcmvalue_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcmvalue.Checked == true)
            {
                pnlcmvalue.Visible = true; txtcmvalue.Focus();
            }
            else if (chkcmvalue.Checked == false)
            {
                pnlcmvalue.Visible = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //UPDATE BOOKNO
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var updatestylenumber = (from x in context.styleordernumbers
                                     where x.styleorderid == Convert.ToInt32(txtbookingno.Text.Trim())
                                     select x).ToList();
            if (updatestylenumber.Count() > 0)
            {
                foreach (App_Code.styleordernumber sm in updatestylenumber)
                {
                    sm.testedcomposition = _TXTTESTEDCOMPOSITION.Text.Trim().ToUpper();
                    sm.etno = txtetno.Text.Trim().ToUpper();
                    sm.fabricfinishref = txtfabricfinishingref.Text.Trim().ToUpper();
                    sm.season = txtseason.Text.Trim().ToUpper();
                    sm.productname = txtproductname.Text.Trim().ToUpper();
                    sm.brandname = txtbrandname.Text.Trim().ToUpper();
                    sm.shipby = txtshipby.Text.Trim().ToUpper();
                    sm.deleverydate = txtdeleveryterms.Text.Trim().ToUpper();
                    sm.remark = txtremark.Text.Trim().ToUpper();
                    context.SubmitChanges();
                }
            }
            MessageBox.Show("Data Update Successfully...!");
            ClearAll();
            getbookingdetails(Convert.ToInt32(txtbookingno.Text));
        }

        private void button3_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //UPDATE 
            foreach (DataGridViewRow rw in gvItem.Rows)
            {
                this.Text = "PLEASE WAIT... WHILE UPDATING.";
                this.Enabled = false;
                gvItem.Enabled = false;

                Int32 _STYLEORDERITEMID = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                var getalldatabyid = (from x in context.styleorderitemdetails
                                      where x.styleorderitemid == _STYLEORDERITEMID
                                      select x).ToList();

                if (getalldatabyid.Count() > 0)
                {


                    foreach (styleorderitemdetail s1 in getalldatabyid)
                    {
                        s1.buyerorderno = rw.Cells["buyerorderno"].Value.ToString();
                        s1.buyerstyleno = rw.Cells["buyerstyleno"].Value.ToString();
                        s1.buyercode = rw.Cells["buyercode"].Value.ToString();
                        //s1.etfno = rw.Cells["etfno"].Value.ToString();
                        s1.color = rw.Cells["color"].Value.ToString();
                        s1.buyercolorref = rw.Cells["buyercolorref"].Value.ToString();
                        //s1.currencyname = rw.Cells["currencyname"].Value.ToString();
                        //s1.garmentvalue = Convert.ToDecimal(rw.Cells["garmentvalue"].Value.ToString());
                        s1.orderqty = Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                        s1.hit_qty = Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                        //s1.regid = Common.UserID;
                        //s1.username = Common.Username1;
                        //s1.styleorderid = Convert.ToInt32(txtbookingno.Text);
                        //s1.totalamt = Convert.ToDecimal(rw.Cells["garmentvalue"].Value.ToString()) * Convert.ToDecimal(rw.Cells["orderqty"].Value.ToString());
                        //s1.totalamtaed = Convert.ToDecimal(3.675) * Convert.ToDecimal(rw.Cells["garmentvalue"].Value.ToString()) * Convert.ToDecimal(rw.Cells["orderqty"].Value.ToString());
                        //s1.etfno = Convert.ToString(rw.Cells["etfno"].Value.ToString());
                        //s1.garmentdeleverydate = (Convert.ToDateTime(rw.Cells["garmentdeleverydate"].Value.ToString()).ToString("dd/MMM/yyyy")).ToUpper();
                        //s1.intodate = (Convert.ToDateTime(rw.Cells["garmentdeleverydate"].Value.ToString()).AddMonths(1).ToString("dd/MMM/yyyy"));
                        //s1.plandate = (Convert.ToDateTime(rw.Cells["garmentdeleverydate"].Value.ToString()).AddDays(-15).ToString("dd/MMM/yyyy"));
                         
                        context.SubmitChanges();
                    }

                    var updatestylenumber = (from x in context.styleordernumbers
                                             where x.styleorderid == Convert.ToInt32(txtbookingno.Text.Trim())
                                             select x).ToList();
                    if (updatestylenumber.Count() > 0)
                    {
                        foreach (App_Code.styleordernumber sm in updatestylenumber)
                        {
                            sm.testedcomposition = _TXTTESTEDCOMPOSITION.Text.Trim().ToUpper();
                            sm.etno = txtetno.Text.Trim().ToUpper();
                            sm.fabricfinishref = txtfabricfinishingref.Text.Trim().ToUpper();
                            sm.season = txtseason.Text.Trim().ToUpper();
                            sm.productname = txtproductname.Text.Trim().ToUpper();
                            sm.brandname = txtbrandname.Text.Trim().ToUpper();
                            sm.shipby = txtshipby.Text.Trim().ToUpper();
                            sm.deleverydate = txtdeleveryterms.Text.Trim().ToUpper();
                            sm.remark = txtremark.Text.Trim().ToUpper();
                            context.SubmitChanges();
                        }
                    }

                    var GETUPDATEQTY = (from x1 in context.poplandetails
                    where x1.bookitemid == _STYLEORDERITEMID
                    select x1).ToList();
                    if (GETUPDATEQTY.Count() > 0)
                    {
                        foreach (poplandetail p1 in GETUPDATEQTY)
                        {
                            p1.qty = Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                            context.SubmitChanges();
                        }
                    }
                    this.Enabled = true;
                    this.Text = "STYLE UPDATE FORM";

                }
                this.Enabled = true;
                gvItem.Enabled = true;

                
            }
            ClearAll();
            getbookingdetails(Convert.ToInt32(txtbookingno.Text));
            MessageBox.Show("DATA UPDATE SUCCESSFULLY");
        }

        private void gvItem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //BAL_booking bal = new BAL_booking();

            //if (e.ColumnIndex == gvItem.Columns["btnshowdetails1"].Index && e.RowIndex >= 0)
            //{
            //    //gvmerchbuyerenquirylist.DataSource = null;
            //    Int32 _id = 0;
            //    _id = Convert.ToInt32(gvItem["styleorderitemid", e.RowIndex].Value.ToString());

            //    lblstyleorderitemid_othercharges.Text = _id.ToString();

            //    pnlothercharges.Visible = true;
            //    pnlothercharges.BringToFront();
            //}
        }

        private void btnupdateothercharges_Click(object sender, EventArgs e)
        {
            //bal_add_accountinvoice balacc1 = new bal_add_accountinvoice();
            //DataTable dt = new DataTable();
            //dt = null;
            //try
            //{
            //    balacc1.updatenewgarmentvalue("updatenewgarmentvalue", TXTREASON.Text.Trim().ToUpper(), txtnewgarmentvalue.Text.Trim(), Convert.ToInt32(lblstyleorderitemid_othercharges.Text.Trim()), Common.Username1);
            //    MessageBox.Show("Data Update Successfully...");
            //    TXTREASON.Text = ""; txtnewgarmentvalue.Text = "";
            //    lblstyleorderitemid_othercharges.Text = "0";
            //    pnlothercharges.Visible = false;

            //}
            //catch (Exception exp)
            //{
            //    MessageBox.Show(exp.Message);
            //}

        }
    }
}
