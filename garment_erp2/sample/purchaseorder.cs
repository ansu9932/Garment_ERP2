using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.sample
{
    public partial class purchaseorder : Form
    {
        DataTable dtm = new DataTable();
        DataTable dtmain = new DataTable();
        public int[] OrderIdList;
        Int32 _Oqty = 0;
        Int32 _BOMID = 0;
        public string mode = "";
        public string taskmode = "";
        public string _bookedqty = "";
        Int32 _styleoreritemid = 0;
        garment_erp2.App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

        public purchaseorder()
        {
            InitializeComponent();
            //txtreserveqty.Text = _bookedqty.ToString();
        }
        private void BIND_CURRENCYNAME()
        {
            erpdbDataContext context = new erpdbDataContext();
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
        private void purchaseorder_Load(object sender, EventArgs e)
        {
            //txtreserveqty.Text = _bookedqty.ToString();
            txtpreparedby.Text = Common.username1.ToUpper();
            control_tabindex();
            BIND_CURRENCYNAME();
            bind_color();
            bind_shaderef();
            bind_size();
            bind_compostion();

            bind_book();
            bind_categoryname();

            bind_itemreference(ddlsubcategoryname.SelectedValue.ToString());


            ddlunitinqty.SelectedValue = "0";
            ddlunitinqty.SelectedIndex = 0;

        }

        private void bind_compostion()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            try
            {
                var getitemname = (from x in context.createbomdetails
                                   where x.composition != null
                                   select new
                                   {
                                       x.composition,
                                   }).Distinct().ToList();

                if (getitemname.Count() > 0)
                {
                    AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                    for (int i = 0; i < getitemname.Count(); i++)
                    {

                        loc1.Insert(i, getitemname[i].composition.ToString());
                        txtcmp.AutoCompleteCustomSource = loc1;
                        txtfabcomp.AutoCompleteCustomSource = loc1;


                    }


                }
                else { txtcmp.AutoCompleteCustomSource.Clear(); txtfabcomp.AutoCompleteCustomSource.Clear(); }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }

        }

        private void bind_size()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            try
            {
                var getitemname = (from x in context.createbomdetails
                                   where x.size != null && x.regid == Common.UserID

                                   select new
                                   {
                                       x.size,
                                   }).Distinct().ToList();

                if (getitemname.Count() > 0)
                {
                    AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                    for (int i = 0; i < getitemname.Count(); i++)
                    {

                        loc1.Insert(i, getitemname[i].size.ToString());
                        txtsize.AutoCompleteCustomSource = loc1;

                    }
                }
                else { txtsize.AutoCompleteCustomSource.Clear(); }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void bind_shaderef()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getitemname = (from x in context.trimsgoodsreceiveditemdetails
                               join x2 in context.trimsorderitemdetails
                               on x.lpono equals x2.lpono
                               where x.shadereferencename != null
                               select new
                               {
                                   x.shadereferencename,
                               }).Distinct().ToList();

            if (getitemname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getitemname.Count(); i++)
                {

                    loc1.Insert(i, getitemname[i].shadereferencename.ToString());
                    txtshaderef.AutoCompleteCustomSource = loc1;

                }


            }
            else { txtshaderef.AutoCompleteCustomSource.Clear(); }

        }

        private void bind_color()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("bindallcolor");
            if (dt.Rows.Count > 0)
            {


                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i]["color"].ToString());
                    txtcolor.AutoCompleteCustomSource = loc1;

                }


            }
            else { txtcolor.AutoCompleteCustomSource.Clear(); }

        }

        private void control_tabindex()
        {
            ddlbookno.TabIndex = 0;
            ddlcategoryname.TabIndex = 1;
            ddlsubcategoryname.TabIndex = 2;
            ddlitemref.TabIndex = 3;
            txtshaderef.TabIndex = 4;
            txtcolor.TabIndex = 5;
            txtbcr.TabIndex = 6;
            txtsize.TabIndex = 7;
            txtconsuption.TabIndex = 8;
            txtexcess.TabIndex = 9;
            txtgender.TabIndex = 10;
            txtcmp.TabIndex = 11;
            txtunitprice.TabIndex = 12;
            ddlcurrencyname.TabIndex = 13;
            txtmoq.TabIndex = 14;
            txtpurqty.TabIndex = 15;
            ddlunitinqty.TabIndex = 16;
            btnadd.TabIndex = 17;
            ddlbookno.TabIndex = 18;
        }

        private void bind_book()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getsubcategoryname("getbookingnumber");
            if (dt.Rows.Count > 0)
            {
                ddlbookno.DataSource = dt;
                ddlbookno.DisplayMember = "styleorderid";
                bind_createbomlist();
            }
        }

        private void bind_createbomlist()
        {
            DataTable dt1 = new DataTable();
            DataTable dtmerge = new DataTable();
            BAL_booking bal = new BAL_booking();
            int bookitemid = 0;
            gvorderlist.DataSource = null;
            //for (int i = 0; i < OrderIdList.Length; i++)
            //{
            //    bookitemid = Convert.ToInt32(OrderIdList[i].ToString());
            //    dt1 = bal.Getsubcategorynamebyid("getorderlistbyid", bookitemid);
            //    dtmerge.Merge(dt1);

            //    if (dtmerge != null && dtmerge.Rows.Count > 0)
            //    {
            //        dtmain = dtmerge;
            //        gvorderlist.DataSource = dtmerge;
            //        gvorderlist.AutoGenerateColumns = true;
            //        gvorderlist.Columns["orderqty"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;

            //        gvorderlist.Columns["styleorderitemid"].Visible = false;
            //        //txtbuyername.Text = Common.username1.ToUpper();
            //        //txtpurchaseorderdate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            //    }
            //}
            dt1 = bal.Getsubcategorynamebyid("getorderlistbybookno", Convert.ToInt32(ddlbookno.Text.ToString()));
            dtmerge.Merge(dt1);
            if (dtmerge != null && dtmerge.Rows.Count > 0)
            {
                dtmain = dtmerge;
                gvorderlist.DataSource = dtmerge;
                gvorderlist.AutoGenerateColumns = true;
                gvorderlist.Columns["orderqty"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                _styleoreritemid = Convert.ToInt32(dtmerge.Rows[0]["styleorderitemid"].ToString());
                gvorderlist.Columns["styleorderitemid"].Visible = false;
                //txtbuyername.Text = Common.username1.ToUpper();
                //txtpurchaseorderdate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            }
        }

        private void bind_itemreference(string p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getsubcategorynamebyid("binditemrefbycategoryname", Convert.ToInt32(p));
            if (dt.Rows.Count > 0)
            {
                ddlitemref.DataSource = dt;
                ddlitemref.DisplayMember = "itemreferencename";
                ddlitemref.ValueMember = "itemreferencename";
            }
        }

        private void BIND_subcategoryname(Int32 p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getsubcategorynamebyid("bindcategoryname", p);
            if (dt.Rows.Count > 0)
            {

                ddlsubcategoryname.DataSource = dt;
                ddlsubcategoryname.DisplayMember = "subcategoryname";
                ddlsubcategoryname.ValueMember = "trimssubcategoryid";

            }

        }



        private void bind_categoryname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getsubcategoryname("bindtrimscategoryname");
            ddlcategoryname.DataSource = dt;
            ddlcategoryname.DisplayMember = "trimscategoryname";
            ddlcategoryname.ValueMember = "trimscategoryid";

            if (dt.Rows.Count > 0)
            {
                BIND_subcategoryname(Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()));
            }
        }

        private void btnsearchlpono_Click(object sender, EventArgs e)
        {
            //gvorderchart.DataSource = null;
            //dtm = new DataTable();
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //Int32 bookno = 0;
            //for (int i = 0; i < chkbookinglist.CheckedItems.Count; i++)
            //{
            //    bookno = Convert.ToInt32(chkbookinglist.CheckedItems[i].ToString());
            //    dt = bal.GetPOSheet("bindbookno1", Convert.ToInt32(bookno));
            //    dtm.Merge(dt);
            //    gvorderchart.DataSource = dtm;
            //    gvorderchart.Columns["styleorderitemid"].Visible = false;
            //}
        }

        private void chkbookinglist_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            //string s = e.NewValue.ToString();
            //DataTable dt = new DataTable();
            //List<string> ls = new List<string>();
            //if (e.NewValue == CheckState.Checked)
            //{
            //    //ls.Add(chkbookinglist.SelectedItems);
            //    //var getbook = (from x in context.styleorderitemdetails
            //    //               where x.styleorderid == Convert.ToInt32()
            //    //               select x).ToList();

            //    //gvorderchart.DataSource = getbook;
            //    //dt.Rows.Add(chkbookinglist.Text);
            //    //dtm.Merge(dt);
            //    //gvorderchart.DataSource = dtm;
            //}
            //else if (e.NewValue == CheckState.Unchecked)
            //{
            //    ls.Add(s);

            //}

        }

        private void chksizetable_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnselectall_orders_Click(object sender, EventArgs e)
        {
            ///select all orders
            ///

            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {
                rw.Cells[0].Value = true;
            }
            _Oqty = 0;
            for (int j = 0; j < dtmain.Rows.Count; j++)
            {

                _Oqty = _Oqty + Convert.ToInt32(dtmain.Rows[j]["orderqty"].ToString());

            }
            txtttqty.Text = _Oqty.ToString();
            txtfabttqty.Text = _Oqty.ToString();
            txtetfno.Text = dtmain.Rows[0]["etfno"].ToString();
            txtfabcolr.Text = dtmain.Rows[0]["color"].ToString();
            ddlunitfabr.SelectedValue = "0";
        }


        private void btnunselectall_orders_Click(object sender, EventArgs e)
        {
            //un select all orders

            foreach (DataGridViewRow dr in gvorderlist.Rows)
            {

                dr.Cells[0].Value = false;
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (nonNumberEntered == true)
            //{
            //    MessageBox.Show("Please Enter  Numberic Value Only...", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    e.Handled = true;
            //    txtsearchlpono.Focus();
            //}
        }

        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {
            //// Initialize the flag to false.
            //nonNumberEntered = false;
            //// Determine whether the keystroke is a number from the top of the keyboard.
            //if (e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9)
            //{
            //    // Determine whether the keystroke is a number from the keypad.
            //    if (e.KeyCode < Keys.NumPad0 || e.KeyCode > Keys.NumPad9)
            //    {
            //        // Determine whether the keystroke is a backspace.
            //        if (e.KeyCode != Keys.Back)
            //        {
            //            // A non-numerical keystroke was pressed.
            //            // Set the flag to true and evaluate in KeyPress event.
            //            nonNumberEntered = true;
            //        }
            //    }
            //}
        }

        private void chkbookinglist_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (chkbookinglist.SelectedItems.Count > 0 && chkbookinglist.SelectedItems.Count > 0)
            //{


            //    gvorderchart.DataSource = null;
            //    dtm = new DataTable();
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dt = new DataTable();
            //    Int32 bookno = 0;
            //    for (int i = 0; i < chkbookinglist.CheckedItems.Count; i++)
            //    {
            //        bookno = Convert.ToInt32(chkbookinglist.CheckedItems[i].ToString());
            //        dt = bal.GetPOSheet("bindbookno1", Convert.ToInt32(bookno));
            //        dtm.Merge(dt);
            //        gvorderchart.DataSource = dtm;
            //        gvorderchart.Columns["styleorderitemid"].Visible = false;


            //    }

            //}
        }
        private bool nonNumberEntered = false;

        private void txtexcess_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtexcess.Text == "")
            {
                txtexcess.Text = "0";
            }
            if (txtconsuption.Text == "")
            {
                txtconsuption.Text = "0";
            }

            if (nonNumberEntered == true)
            {
                MessageBox.Show("Please Enter  Numberic Value Only...", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Handled = true;
                txtexcess.Focus();
            }
            Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));

        }

        private void txtexcess_KeyDown(object sender, KeyEventArgs e)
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

        private void GBFABRIC_Enter(object sender, EventArgs e)
        {

        }

        private void ddlcategoryname_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlcategoryname.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    PNLFABRIC.Visible = false;
            //    pnltrimspurchasemode.Visible = false;
            //    if (ddlcategoryname.SelectedValue.ToString().ToUpper() == "FABRIC")
            //    {
            //        PNLFABRIC.Visible = true;
            //        pnltrimspurchasemode.Visible = false;
            //    }
            //    else
            //    {
            //        PNLFABRIC.Visible = false;
            //        pnltrimspurchasemode.Visible = true;
            //    }

            //    BIND_subcategoryname(Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()));

            //}
        }

        private void ddlsubcategoryname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlsubcategoryname.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                bind_itemreference((ddlsubcategoryname.SelectedValue.ToString()));
            }
        }
        private string VerifyNumeric(string text)
        {
            double value = 0;
            double.TryParse(text, out value);
            return value.ToString(); // could format here too.
        }
        private void txtexcess_Leave(object sender, EventArgs e)
        {
            txtexcess.Text = VerifyNumeric(txtexcess.Text);
            if (Convert.ToInt32(txtexcess.Text) > 10)
            {
                MessageBox.Show("Not Allowed more then 10 digit...!!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtexcess.Focus();
            }
        }
        public void Calculate_totalqty(decimal _consuption, decimal _excess)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            _ttqty = Convert.ToDecimal(txtttqty.Text) * _consuption;
            _ttqty = _ttqty * totalexces;

            txtmoq.Text = _ttqty.ToString();
            txtpurqty.Text = _ttqty.ToString();

            if (ddlunitinqty.Text.ToUpper() == "PCS")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "GRS")
            {

                _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(144.00);
                _ttqty = decimal.Round(_ttqty);
            }
            else if (ddlunitinqty.Text.ToUpper() == "CONES")
            {
                if (txtsize.Text.Trim() == "40/2")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "20/2")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "20/4")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(2000.00);
                }
                else if (txtsize.Text.Trim() == "TKT-120")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(3000.00);
                }

                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "DOZEN")
            {

                _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(12);
                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "BOX")
            {
                _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(6000);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (ddlunitinqty.Text.ToUpper() == "COIL")
            {
                _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(35);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (Text.ToUpper() == "CRTN")
            {
                decimal _totalqty = decimal.Zero;

                _totalqty = Convert.ToInt32(txtttqty.Text);

                totalexces = Convert.ToDecimal(Convert.ToDecimal(txtexcess.Text) + Convert.ToDecimal("100.00")) / 100;
                _ttqty = _totalqty / Convert.ToDecimal(txtconsuption.Text);
                _ttqty = Convert.ToDecimal(totalexces) * _totalqty;


            }

            txtmoq.Text = _ttqty.ToString();
            txtpurqty.Text = _ttqty.ToString();
        }
        public void Calculate_totalqty_fabric(decimal _consuption, decimal _excess)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            //_ttqty = Convert.ToDecimal(txtttqty.Text) * _consuption;
            //_ttqty = _ttqty * totalexces;


            txtmoqfabr.Text = _ttqty.ToString();
            txtpqtyfabr.Text = _ttqty.ToString();

            if (ddlunitfabr.Text.ToUpper() == "MTR")
            {

                totalexces = Convert.ToDecimal(Convert.ToDecimal(txtfabexcess.Text) + Convert.ToDecimal("100.00")) / 100;

                _ttqty = Convert.ToDecimal(txtfabttqty.Text) * Convert.ToDecimal(txtfabconsup.Text);


                _ttqty = Convert.ToDecimal(_ttqty) + Convert.ToDecimal(totalexces);

                _ttqty = decimal.Round(_ttqty);
            }
            if (ddlunitfabr.Text.ToUpper() == "YARD")
            {

                totalexces = Convert.ToDecimal(Convert.ToDecimal(txtfabexcess.Text) + Convert.ToDecimal("100.00")) / 100;

                _ttqty = Convert.ToDecimal(txtfabttqty.Text) * Convert.ToDecimal(txtfabconsup.Text);


                _ttqty = Convert.ToDecimal(_ttqty) + Convert.ToDecimal(totalexces);

                _ttqty = (Convert.ToDecimal(_ttqty)) / Convert.ToDecimal(0.9144); //MTR TO YARD
                _ttqty = decimal.Round(_ttqty, 2);
                _ttqty = decimal.Round(_ttqty);
            }
            if (ddlunitfabr.Text.ToUpper() == "KGS")
            {
                if (Validation_kgs().Equals(true))
                {
                    decimal _totalcal = decimal.Zero;
                    _totalcal = Convert.ToDecimal(TXTWEIGHT.Text) * Convert.ToDecimal(TXTWIDTH.Text);

                    totalexces = Convert.ToDecimal(Convert.ToDecimal(txtfabexcess.Text) + Convert.ToDecimal("100.00")) / 100;

                    _ttqty = Convert.ToDecimal(txtfabttqty.Text) * Convert.ToDecimal(txtfabconsup.Text);

                    _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);
                    _ttqty = Convert.ToDecimal(_totalcal) * Convert.ToDecimal(_ttqty);
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(1000);
                }
            }
            txtmoqfabr.Text = _ttqty.ToString();
            txtpqtyfabr.Text = _ttqty.ToString();

        }
        private void txtexcess_TextChanged(object sender, EventArgs e)
        {
            if (txtexcess.Text == "")
            {
                txtexcess.Text = "0";
            }
            if (txtconsuption.Text == "")
            {
                txtconsuption.Text = "0";
            }
            Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
        }

        private void txtconsuption_TextChanged(object sender, EventArgs e)
        {
            if (txtexcess.Text == "")
            {
                txtexcess.Text = "0";
            }
            if (txtconsuption.Text == "")
            {
                txtconsuption.Text = "0";
            }
            Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
        }

        private void txtshaderef_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.Handled = (e.KeyChar == (char)Keys.Space))
            {
                MessageBox.Show("Spaces are not allowed");
            }
        }

        private void btnpurchasetrims_Click(object sender, EventArgs e)
        {
            purchasetrimsorder p = new purchasetrimsorder();
            p.Text = "TRIMS PURCHASE ORDER";
            p.Show();

        }
        private bool Validation_kgs()
        {
            bool flag = false;

            try
            {

                if (TXTWIDTH.Text.ToString().Trim() == "" || TXTWIDTH.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Width!"); TXTWIDTH.Focus();
                }
                else if (TXTWEIGHT.Text.ToString().Trim() == "" || TXTWEIGHT.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Weigth!"); TXTWEIGHT.Focus();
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
        private bool Validation_PurchaseTrims()
        {
            bool flag = false;

            try
            {

                if (txtshaderef.Text.ToString().Trim() == "" || txtshaderef.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required SHAD REF!"); txtshaderef.Focus();
                }
                else if (txtcolor.Text.ToString().Trim() == "" || txtcolor.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Color!"); txtcolor.Focus();
                }
                else if (txtsize.Text.ToString().Trim() == "" || txtsize.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Size!"); txtsize.Focus();
                }
                else if (txtunitprice.Text.ToString().Trim() == "" || txtunitprice.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required UnitPrice!"); txtunitprice.Focus();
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
        private void btnadd_Click(object sender, EventArgs e)
        {

            if (Validation_PurchaseTrims().Equals(true))
            {
                decimal _convervalue = decimal.Zero;
                _convervalue = Common.Get_currencyconversion(ddlcurrencyname.Text);
                _convervalue = Convert.ToDecimal(txtunitprice.Text) * _convervalue;

                if (taskmode == "INSERT")
                {
                    try
                    {
                        App_Code.createbomdetail c1 = new garment_erp2.App_Code.createbomdetail()
                        {
                            composition = txtcmp.Text.Trim().ToUpper(),
                            itemreferencename = ddlitemref.Text,
                            gender = txtgender.Text.ToString(),
                            currencyid = Convert.ToInt32(ddlcurrencyname.SelectedValue.ToString()),
                            currencynam = ddlcurrencyname.Text,
                            styleorderid = Convert.ToInt32(ddlbookno.Text.ToString()),
                            trimssubcategoryid = Convert.ToInt32(ddlsubcategoryname.SelectedValue.ToString()),
                            styleorderitemid = _styleoreritemid,
                            buyercolorref = txtbcr.Text.Trim().ToUpper(),
                            color = txtcolor.Text.Trim().ToUpper(),
                            consuption = Convert.ToString(txtconsuption.Text),
                            date = DateTime.Now.ToString("dd/MMM/yyyy"),
                            //etfno = txtetfcreatebom.Text,
                            excess = Convert.ToString(txtexcess.Text),
                            lpono = null,
                            grvno = "0",
                            barcode = null,
                            username = Common.username1,
                            vesselselingdate = null,
                            reserveqty = 0,
                            reserveid = 0,
                            orderqty = Convert.ToInt32(txtttqty.Text),
                            regid = Common.UserID,
                            remark = "",
                            shadereference = txtshaderef.Text.ToUpper(),
                            size = txtsize.Text.Trim().ToString(),
                            status = "PENDING",
                            sizeqty = 0,
                            totalqty = Convert.ToDecimal(txtmoq.Text),
                            trimsunitprice = Convert.ToDecimal(txtunitprice.Text),
                            //reserveqty = Convert.ToInt32(txtreserveqtytrims.Text),
                            totaltrimsamt = Convert.ToDecimal(txtunitprice.Text) * Convert.ToDecimal(txtmoq.Text),
                            unitinqty = ddlunitinqty.Text.ToString(),
                            totalaed = (Convert.ToDecimal(_convervalue) * Convert.ToDecimal(txtmoq.Text)),

                        };
                        context.createbomdetails.InsertOnSubmit(c1);
                        context.SubmitChanges();
                        MessageBox.Show("DATA ENTERED SUCCESSFULL");
                        bind_bomlistbypending();
                        clear_trimspanel();
                    }
                    catch (Exception e1)
                    {
                        MessageBox.Show(e1.Message);
                    }
                }
                else
                {
                    try
                    {
                        var GETUPDATE = (from x in context.createbomdetails
                                         where x.bomitemid == _BOMID
                                         select x).ToList();

                        foreach (createbomdetail c in GETUPDATE)
                        {
                            c.composition = txtcmp.Text.Trim().ToUpper();
                            c.itemreferencename = ddlitemref.Text;
                            c.gender = txtgender.Text.ToString();
                            c.currencyid = Convert.ToInt32(ddlcurrencyname.SelectedValue.ToString());
                            c.currencynam = ddlcurrencyname.Text;
                            c.styleorderid = Convert.ToInt32(ddlbookno.Text.ToString());
                            c.trimssubcategoryid = Convert.ToInt32(ddlsubcategoryname.SelectedValue.ToString());
                            c.styleorderitemid = _styleoreritemid;
                            c.buyercolorref = txtbcr.Text.Trim().ToUpper();
                            c.color = txtcolor.Text.Trim().ToUpper();
                            c.consuption = Convert.ToString(txtconsuption.Text);
                            c.date = DateTime.Now.ToString("dd/MMM/yyyy");
                            //etfno = txtetfcreatebom.Text,
                            c.excess = Convert.ToString(txtexcess.Text);
                            c.lpono = null;
                            c.grvno = "0";
                            c.barcode = null;
                            c.username = Common.username1;
                            c.vesselselingdate = null;
                            c.reserveqty = 0;
                            c.reserveid = 0;
                            c.orderqty = Convert.ToInt32(txtttqty.Text);
                            c.regid = Common.UserID;
                            c.remark = "";
                            c.shadereference = txtshaderef.Text.ToUpper();
                            c.size = txtsize.Text.Trim().ToString();
                            c.status = "PENDING";
                            c.sizeqty = 0;
                            c.totalqty = Convert.ToDecimal(txtmoq.Text);
                            c.trimsunitprice = Convert.ToDecimal(txtunitprice.Text);
                            //reserveqty = Convert.ToInt32(txtreserveqtytrims.Text),
                            c.totaltrimsamt = Convert.ToDecimal(txtunitprice.Text) * Convert.ToDecimal(txtmoq.Text);
                            c.unitinqty = ddlunitinqty.Text.ToString();
                            c.totalaed = (Convert.ToDecimal(_convervalue) * Convert.ToDecimal(txtmoq.Text));

                            context.SubmitChanges();
                        }
                        MessageBox.Show("DATA UPDATE SUCCESSFULL");
                        taskmode = "INSERT";
                        btnadd.Text = "&Add";
                        bind_bomlistbypending();
                        clear_trimspanel();
                    }
                    catch (Exception e2)
                    {
                        MessageBox.Show(e2.Message);
                    }
                }
            }
        }

        private void bind_bomlistbypending_FABRIC()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            decimal _oqty = decimal.Zero;
            decimal _taedamt = decimal.Zero;
            dt = null;
            gvbom.DataSource = null;
            dt = bal.Getsubcategorynamebyid("getbomlistbypendingbyuserid_FABRIC", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                gvbom.DataSource = dt;
            }
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                _oqty = _oqty + Convert.ToDecimal(dt.Rows[j]["totalqty"].ToString());
                //_taedamt = _taedamt + Convert.ToDecimal(dt.Rows[j]["TotalAED"].ToString());

            }
            txtpurchaseorderqty.Text = _oqty.ToString();
            txtpurchaseaedamt.Text = _taedamt.ToString();
        }
        private void bind_bomlistbypending()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            decimal _oqty = decimal.Zero;
            decimal _taedamt = decimal.Zero;
            dt = null;
            gvbom.DataSource = null;
            dt = bal.Getsubcategorynamebyid("getbomlistbypendingbyuserid", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                gvbom.DataSource = dt;
            }
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                _oqty = _oqty + Convert.ToDecimal(dt.Rows[j]["totalqty"].ToString());
                _taedamt = _taedamt + Convert.ToDecimal(dt.Rows[j]["TotalAED"].ToString());

            }
            txtpurchaseorderqty.Text = _oqty.ToString();
            txtpurchaseaedamt.Text = _taedamt.ToString();
        }

        private void ddlbookno_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbookno.SelectedValue.ToString() != "System.Data.DataRowView" || ddlbookno.Text != "System.Data.DataRowView")
            {

                bind_createbomlist();

            }
        }
        public void clear_trimspanel()
        {
            txtshaderef.Text = "";
            txtcolor.Text = "";
            txtbcr.Text = "";
            txtsize.Text = "";
            txtttqty.Text = "0";
            txtunitprice.Text = "";
            txtmoq.Text = "0";
            txtgender.Text = "";
            txtcmp.Text = "";
            txtexcess.Text = "";
            ddlcurrencyname.SelectedValue = "0";
            txtpurqty.Text = "0";
            txtconsuption.Text = "";

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ddlunitinqty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtexcess.Text == "")
            {
                txtexcess.Text = "0";
            }
            if (txtconsuption.Text == "")
            {
                txtconsuption.Text = "0";
            }
            Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
        }

        private void txtconsuption_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtexcess.Text == "")
            {
                txtexcess.Text = "0";
            }
            if (txtconsuption.Text == "")
            {
                txtconsuption.Text = "0";
            }
            Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to delete this record?", "Delete Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    Int32 _lpoitemid = 0;
                    foreach (DataGridViewRow dr in gvbom.Rows)
                    {
                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());


                                var getitembookeddetails = (from x in context.createbomdetails
                                                            where x.bomitemid == _lpoitemid
                                                            select x).ToList();
                                if (getitembookeddetails.Count() > 0)
                                {
                                    foreach (createbomdetail bitem in getitembookeddetails)
                                    {
                                        context.createbomdetails.DeleteOnSubmit(bitem);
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
                //bind_bomlistbypending();
                bind_bomlistbypending_FABRIC();
                Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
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
            foreach (DataGridViewRow dr in gvbom.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            try
            {

                if (DialogResult.Yes == MessageBox.Show("You want to EDIT this record?", "EDIT Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    Int32 _lpoitemid = 0;
                    foreach (DataGridViewRow dr in gvbom.Rows)
                    {
                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                _BOMID = _lpoitemid;
                                if (pnltrimspurchasemode.Visible == true)
                                {
                                    getdetailsbybomid_trims(_BOMID);
                                }
                                else
                                {
                                    getdetailsbybomid_fabric(_BOMID);
                                }
                            }
                        }
                    }

                }
                //MessageBox.Show("UPDATE DATA SUCCESSFULLY", "DELETE RECORD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //bind_bomlistbypending();
                Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));
                Clear_Grid_Check();
            }


            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void getdetailsbybomid_fabric(int _BOMID)
        {
            //var getitembookeddetails = (from x in context.createbomdetails
            //                            where x.bomitemid == _BOMID
            //                            select x).ToList();
            ////(BIND_subcategoryname(Convert.ToInt32(getitembookeddetails[0].trimssubcategoryid)));

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dt = bal.Getbombybookno("getbomdetailsbyid", _BOMID);

            if (dt.Rows.Count > 0)
            {

                txtetfno.Text = dt.Rows[0]["etfno"].ToString();
                txtfabcolr.Text = dt.Rows[0]["color"].ToString();
                txtfabbcr.Text = dt.Rows[0]["buyercolorref"].ToString();
                txtfabttqty.Text = dt.Rows[0]["orderqty"].ToString();
                txtmoqfabr.Text = dt.Rows[0]["totalqty"].ToString();
                txtpqtyfabr.Text = dt.Rows[0]["totalqty"].ToString();
                ddlunitfabr.SelectedValue = dt.Rows[0]["unitinqty"].ToString();
                txtfabconsup.Text = dt.Rows[0]["consuption"].ToString();
                txtfabexcess.Text = dt.Rows[0]["excess"].ToString();
                button2.Text = "&UPDATE";
                btnedit.Enabled = false;
                taskmode = "UPDATE";
            }

        }


        private void getdetailsbybomid_trims(int _BOMID)
        {
            var getitembookeddetails = (from x in context.createbomdetails
                                        where x.bomitemid == _BOMID
                                        select x).ToList();
            //(BIND_subcategoryname(Convert.ToInt32(getitembookeddetails[0].trimssubcategoryid)));

            if (getitembookeddetails.Count() > 0)
            {
                txtshaderef.Text = getitembookeddetails[0].shadereference;
                txtcolor.Text = getitembookeddetails[0].color;
                txtbcr.Text = getitembookeddetails[0].buyercolorref;
                txtsize.Text = getitembookeddetails[0].size;
                txtconsuption.Text = getitembookeddetails[0].consuption;
                txtexcess.Text = getitembookeddetails[0].excess;
                txtgender.Text = getitembookeddetails[0].gender;
                txtcmp.Text = getitembookeddetails[0].composition;
                txtunitprice.Text = Convert.ToString(getitembookeddetails[0].trimsunitprice);
                txtttqty.Text = Convert.ToString(getitembookeddetails[0].orderqty);
                BIND_CURRENCYNAME();
                ddlcurrencyname.SelectedValue = Convert.ToString(getitembookeddetails[0].currencyid);
                txtmoq.Text = Convert.ToString(getitembookeddetails[0].totalqty);
                txtpurqty.Text = Convert.ToString(getitembookeddetails[0].totalqty);
                ddlitemref.Text = getitembookeddetails[0].itemreferencename;
                bind_categoryname();
                ddlunitinqty.SelectedValue = getitembookeddetails[0].unitinqty;
                btnadd.Text = "&UPDATE";
                taskmode = "UPDATE";
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtmoqfabr.Text == "")
            {
                txtmoqfabr.Text = "0";
            }
            fabric.reservefabricfrombom f = new garment_erp2.fabric.reservefabricfrombom();
            f._etfno = txtetfno.Text;
            f._COLOR = txtfabcolr.Text.Trim();
            f._requiredqty = Convert.ToDecimal(txtmoqfabr.Text);
            f.Show();

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpqtyfabr_TextChanged(object sender, EventArgs e)
        {

        }

        private void ddlcategoryname_SelectedValueChanged(object sender, EventArgs e)
        {
            s.Visible = false;
            pnltrimspurchasemode.Visible = false;

            if (ddlcategoryname.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                if (ddlcategoryname.SelectedValue.ToString() == "1")
                {
                    s.Visible = true;
                    pnltrimspurchasemode.Visible = false;
                    //btnpurchasetrims.Visible = false;


                }
                else
                {

                    s.Visible = false;
                    pnltrimspurchasemode.Visible = true;
                }
                BIND_subcategoryname(Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()));
            }
        }

        private void txtfabconsup_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtfabconsup_TextChanged(object sender, EventArgs e)
        {
            if (txtfabexcess.Text == "")
            {
                txtfabexcess.Text = "0";
            }
            if (txtfabconsup.Text == "")
            {
                txtfabconsup.Text = "0";
            }
            Calculate_totalqty_fabric(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
        }

        private void txtfabexcess_TextChanged(object sender, EventArgs e)
        {
            if (txtfabexcess.Text == "")
            {
                txtfabexcess.Text = "0";
            }
            if (txtfabconsup.Text == "")
            {
                txtfabconsup.Text = "0";
            }
            Calculate_totalqty_fabric(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
        }

        private void ddlunitfabr_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtfabexcess.Text == "")
            {
                txtfabexcess.Text = "0";
            }
            if (txtfabconsup.Text == "")
            {
                txtfabconsup.Text = "0";
            }
            Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string _status = "";
            if (txtmoqfabr.Text == "0") { _status = "RESERVE"; } else { _status = "PENDING"; }
            //if (txtreserveqty.Text == "") { txtreserveqty.Text = "0"; }
            //if (txtreserveid.Text == "") { txtreserveid.Text = "0"; }
            erpdbDataContext context = new erpdbDataContext();
            //add creating bom
            if (taskmode == "INSERT")
            {
                createbomdetail c1 = new createbomdetail()
                {
                    composition = txtfabcomp.Text.Trim().ToUpper(),
                    trimssubcategoryid = Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()),
                    styleorderitemid = _styleoreritemid,
                    buyercolorref = txtbcr.Text.Trim().ToUpper(),
                    color = txtfabcolr.Text.Trim().ToUpper(),
                    consuption = Convert.ToString(txtfabconsup.Text),
                    date = DateTime.Now.ToString("dd/MMM/yyyy"),
                    etfno = txtetfno.Text.Trim().ToUpper(),
                    excess = Convert.ToString(txtfabexcess.Text),
                    lpono = null,
                    orderqty = Convert.ToInt32(txtfabttqty.Text),
                    regid = Common.UserID,
                    remark = "",
                    reserveqty = Convert.ToInt32(0),
                    currencyid = 0,
                    //currencynam = ddlcurrncycreatbom.Text.Trim().ToUpper(),
                    //  trimsunitprice = Convert.ToDecimal(txtunitpricecreatebom.Text),
                    // reserveqty = Convert.ToInt32(txtreserveqtytrims.Text),
                    //totaltrimsamt = Convert.ToDecimal(txtunitpricecreatebom.Text) * Convert.ToDecimal(lbltotalrequiredqtycreatebom.Text),
                    styleorderid = Convert.ToInt32(ddlbookno.Text.ToString()),

                    status = _status,
                    totalqty = Convert.ToDecimal(txtmoqfabr.Text.Trim().ToUpper()),
                    unitinqty = ddlunitfabr.Text.Trim().ToUpper(),
                };
                context.createbomdetails.InsertOnSubmit(c1);
                context.SubmitChanges();
                MessageBox.Show("DATA ENTERED SUCCESSFULLY");
                button2.Text = "&Add";
                btnedit.Enabled = true;
                Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));
                bind_bomlistbypending_FABRIC();
                clear_fabricpanel();
                //bind_bomlistbypending();
            }
            else
            {
                var getitembookeddetails = (from x in context.createbomdetails
                                            where x.bomitemid == _BOMID
                                            select x).ToList();

                if (getitembookeddetails.Count() > 0)
                {
                    foreach (createbomdetail c in getitembookeddetails)
                    {
                        c.composition = txtfabcomp.Text.Trim().ToUpper();
                        c.trimssubcategoryid = Convert.ToInt32(ddlcategoryname.SelectedValue.ToString());
                        c.styleorderitemid = getitembookeddetails[0].styleorderitemid;
                        c.buyercolorref = txtbcr.Text.Trim().ToUpper();
                        c.color = txtfabcolr.Text.Trim().ToUpper();
                        c.consuption = Convert.ToString(txtfabconsup.Text);
                        c.date = DateTime.Now.ToString("dd/MMM/yyyy");
                        c.etfno = txtetfno.Text.Trim().ToUpper();
                        c.excess = Convert.ToString(txtfabexcess.Text);
                        c.lpono = null;
                        c.orderqty = Convert.ToInt32(txtfabttqty.Text);
                        c.regid = Common.UserID;
                        c.remark = "";
                        c.reserveqty = Convert.ToInt32(0);
                        c.currencyid = 0;
                        c.styleorderid = Convert.ToInt32(ddlbookno.Text.ToString());

                        c.status = _status;
                        c.totalqty = Convert.ToDecimal(txtmoqfabr.Text.Trim().ToUpper());
                        c.unitinqty = ddlunitfabr.Text.Trim().ToUpper();

                        context.SubmitChanges();
                    }
                    MessageBox.Show("DATA UPDATE SUCCESSFULLY");
                    taskmode = "INSERT";
                    button2.Text = "&Add";
                    btnedit.Enabled = true;
                    Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));
                    bind_bomlistbypending_FABRIC();
                    clear_fabricpanel();

                }
            }
        }
        public void clear_fabricpanel()
        {
            txtfabcomp.Text = "";
            txtbcr.Text = "";
            txtfabcolr.Text = "";
            txtfabconsup.Text = "";
            txtetfno.Text = "";
            txtfabexcess.Text = "";
            txtfabttqty.Text = "";
            txtmoqfabr.Text = "";



        }
        private void txtfabcolr_Leave(object sender, EventArgs e)
        {
            lblavailablestockqty.Text = "";
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getonthewaystock("GETONETHEWAYSTOCKDETAILS1");


            DataView dv111 = new DataView();
            dv111 = dt.DefaultView;
            dv111.RowFilter = "ETFNO= '" + txtetfno.Text.Trim().ToUpper() + "'";
            dt = dv111.ToTable();


            DataView dv11 = new DataView();
            dv11 = dt.DefaultView;
            dv11.RowFilter = "color='" + txtfabcolr.Text.Trim().ToUpper() + "'";
            dt = dv11.ToTable();
            if (dt.Rows.Count > 0 && dt != null)
            {
                //txtreserveqty.Enabled = true;
                lblavv.Visible = true;
                lblavailablestockqty.Text = dt.Rows[0]["AvailableQty"].ToString();
            }
        }

        private void txtreserveqty_Leave(object sender, EventArgs e)
        {
            //decimal _availebleqty = decimal.Zero;
            //if (txtmoqfabr.Text == "") { txtmoqfabr.Text = "0"; }
            //if (Convert.ToDecimal(txtreserveqty.Text) > Convert.ToDecimal(lblavailablestockqty.Text))
            //{
            //    MessageBox.Show("Stock must not be negative, Please enter proper used quantity!", "Error"); txtreserveqty.Focus();
            //}
            //else
            //{
            //    if (Convert.ToDecimal(txtreserveqty.Text) > Convert.ToDecimal(txtmoqfabr.Text))
            //    {
            //        MessageBox.Show("RequiredQty must not be negative, Please enter proper used quantity!", "Error"); txtreserveqty.Focus();
            //    }
            //    else
            //    {
            //        _availebleqty = Convert.ToDecimal(lblavailablestockqty.Text) - Convert.ToDecimal(txtreserveqty.Text);
            //        //_requiredqty1 = Convert.ToDecimal(lblrequiredqty.Text) - Convert.ToDecimal(txtreserveqty.Text);
            //        //txtavailabelqty.Text = _availebleqty.ToString();
            //        //lblrequiredqty.Text = _requiredqty1.ToString();

            //        lblavailablestockqty.Text = _availebleqty.ToString();
            //        txtmoqfabr.Text = Convert.ToString(Convert.ToDecimal(txtmoqfabr.Text) - Convert.ToDecimal(txtreserveqty.Text));
            //    }
            //}
        }

        private void btnupdatestatus_Click(object sender, EventArgs e)
        {
            //    //string _status = "";
            //    //_status = ddlfabricstatus.Text.Trim().ToUpper();
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dt = new DataTable();

            //    try
            //    {
            //        if (DialogResult.Yes == MessageBox.Show("You want to " + _status + "selected record?", "Update Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            //        {
            //            Int32 _lpoitemid = 0;
            //            foreach (DataGridViewRow dr in gvbom.Rows)
            //            {
            //                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
            //                {
            //                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
            //                    {
            //                        _lpoitemid = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
            //                        dt = bal.Updatebom_fabric("updatebom_fabricstatus", _status, _lpoitemid);
            //                        if (dt.Rows.Count > 0)
            //                        {
            //                            MessageBox.Show("DATA UPDATE SUCCESSFULLY");
            //                        }

            //                    }
            //                }
            //            }
            //            bind_bomlistbypending_FABRIC();
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.Message);
            //    }
            //}
        }
    }
}
