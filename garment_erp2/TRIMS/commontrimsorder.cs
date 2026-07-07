using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.TRIMS
{
    public partial class commontrimsorder : Form
    {
        public Int32 _ID = 0;
        public string _MODE = string.Empty;
        public commontrimsorder()
        {
            InitializeComponent();
        }

        private void commontrimsorder_Load(object sender, EventArgs e)
        {
            Bind_Grid();
            Control_TABINDEX();
            bind_PORTOFDISCHARGE();
            bind_suppliername();
            //bind_itemname();
            //bind_itemnameref();
            BIND_CURRENCYNAME();
            bind_color_wiseqty();
            BIND_subcategoryname();
        }
        private void BIND_subcategoryname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("bindcategoryname");
            if (dt.Rows.Count > 0)
            {
                txtitemname.DataSource = dt;
                txtitemname.DisplayMember = "ITEMNAME";
                txtitemname.ValueMember = "ITEMNAME";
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
                txtitemname.DataSource = dt;
                txtitemname.DisplayMember = "subcategoryname";
                txtitemname.ValueMember = "trimssubcategoryid";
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
                txtitemref.DataSource = dt;
                txtitemref.DisplayMember = "REF";
                txtitemref.ValueMember = "REF";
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
                TXTSHAD.DataSource = dt;
                TXTSHAD.DisplayMember = "SHAD";
                TXTSHAD.ValueMember = "SHAD";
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
                txtsize.DataSource = dt;
                txtsize.DisplayMember = "size";
                txtsize.ValueMember = "size";

            }
        }


        private void bind_PORTOFDISCHARGE()
        {
            erpdbDataContext context = new erpdbDataContext();
            var all = (from x in context.master_portofdischarges
                       select new
                       {
                           x.portofdischarge

                       }).Distinct().ToList();

            ddlportofdischarge.DataSource = all;
            ddlportofdischarge.DisplayMember = "portofdischarge";
            ddlportofdischarge.ValueMember = "portofdischarge";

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
            ddlcurrency.DataSource = query1;
            ddlcurrency.DisplayMember = "currencyname";
            ddlcurrency.ValueMember = "currencyid";

        }


        private void bind_itemnameref()
        {
            erpdbDataContext context = new erpdbDataContext();
            var getitemname = (from x in context.trimssubcategorydetails
                               join x2 in context.trimssubcategoryitemreferences
                               on x.trimssubcategoryid equals x2.trimssubcategoryid
                               select new
                               {
                                   x2.itemreferencename
                               }).ToList();

            if (getitemname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getitemname.Count(); i++)
                {

                    loc1.Insert(i, getitemname[i].itemreferencename.ToString());

                }
                txtitemref.AutoCompleteCustomSource = loc1;

            }
            else { txtitemref.AutoCompleteCustomSource.Clear(); }
        }
        private void bind_itemname()
        {
            erpdbDataContext context = new erpdbDataContext();
            var getitemname = (from x2 in context.trimssubcategorydetails
                               select new
                               {
                                   x2.subcategoryname
                               }).Distinct().ToList();

            if (getitemname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getitemname.Count(); i++)
                {

                    loc1.Insert(i, getitemname[i].subcategoryname.ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtitemname.AutoCompleteCustomSource = loc1;
            }
            else { txtitemname.AutoCompleteCustomSource.Clear(); }
        }

        private void bind_suppliername()
        {
            erpdbDataContext context = new erpdbDataContext();
            var getsupplier = (from x in context.trimssupplierdetails
                               join x2 in context.trimssupplierdetails
                               on x.suppliername equals x2.suppliername
                               where x.suppliername != null
                               select new
                               {
                                   x.supplierid,
                                   x.suppliername
                               }).ToList();

            if (getsupplier.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getsupplier.Count(); i++)
                {

                    loc1.Insert(i, getsupplier[i].suppliername.ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtSupplierName.AutoCompleteCustomSource = loc1;
            }
            else { txtSupplierName.AutoCompleteCustomSource.Clear(); }
        }

        private void Control_TABINDEX()
        {
            panel1.TabIndex = 0;
            txtSupplierName.TabIndex = 1;
            txtitemname.TabIndex = 2;
            txtitemref.TabIndex = 3;
            txtourref.TabIndex = 4;
            TXTSHAD.TabIndex = 5;
            txtsize.TabIndex = 6;
            txtcomposition.TabIndex = 7;
            txtcoloor.TabIndex = 8;
            txtqty.TabIndex = 9;
            ddlunitinqty.TabIndex = 10;
            txtunitprice.TabIndex = 11;
            ddlcurrency.TabIndex = 12;
            btnadd.TabIndex = 13;
            ddlpriceoption.TabIndex = 14;
            ddlportofdischarge.TabIndex = 15;
            ddlshipmode.TabIndex = 16;
            txtremark.TabIndex = 17;
            BTNLPONO.TabIndex = 18;
            panel1.TabIndex = 1;

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void GVTRIMSSTOCKDETAILS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            decimal _conversionvalue = decimal.Zero;

            if (ddlcurrency.Text == "AED")
            {
                _conversionvalue = Convert.ToDecimal(3.675);
            }
            else
            {
                _conversionvalue = Common.Get_currencyconversion(ddlcurrency.Text.Trim().ToString());
            }
            if (Validation_colorwiseqty().Equals(true))
            {
                erpdbDataContext context = new erpdbDataContext();

                trimsorderitemdetail t1 = new trimsorderitemdetail()
                {

                    lpono = 0,
                    regid = Common.UserID,
                    bookitemid = 0,
                    color = txtcoloor.Text.Trim().ToUpper(),
                    currencyname = ddlcurrency.Text,
                    currencyid = Convert.ToInt32(ddlcurrency.SelectedValue.ToString()),
                    date = DateTime.Now.ToString(),
                    isactive = true,
                    itemreferenceno = txtitemref.Text.Trim().ToUpper(),
                    moq = Convert.ToInt32(txtqty.Text),
                    size = txtsize.Text,
                    unitinprice = Convert.ToDecimal(txtunitprice.Text),
                    shadereferenceno = TXTSHAD.Text.Trim().ToUpper(),
                    composition = txtcomposition.Text.Trim().ToUpper(),
                    RESERVEQTY = 0,
                    unitinqty = ddlunitinqty.Text,
                    trimssubcategoryid = getsubcategoryid(txtitemname.Text.Trim()),
                    subcategoryname = txtitemname.Text.Trim().ToUpper(),
                    code = "COMMON",
                    status = "APPROVED",
                    totalamt = Convert.ToDecimal(txtqty.Text) * Convert.ToDecimal(txtunitprice.Text),
                    totalaedamt = (Convert.ToDecimal(txtqty.Text) * Convert.ToDecimal(txtunitprice.Text)) * Convert.ToDecimal(_conversionvalue),
                    itemid = Convert.ToInt32(txtitemnumber.Text),
                    buyercode = Common.InsertBuyerCode("Trims_Purchase_Order"),

                };
                context.trimsorderitemdetails.InsertOnSubmit(t1);
                context.SubmitChanges();
                bind_color_wiseqty();
            }

        }
        public Int32 getsubcategoryid(string name)
        {
            Int32 _id = 0;
            erpdbDataContext context = new erpdbDataContext();
            var getid = (from x in context.trimssubcategorydetails
                         where x.subcategoryname == name
                         select x).ToList();
            if (getid.Count() > 0)
            {
                _id = getid[0].trimssubcategoryid;

            }
            else
            {
                MessageBox.Show("ITEMNAME DETAILS NOT FOUND"); txtitemname.Focus();

            }
            return _id;
        }
        private void bind_color_wiseqty()
        {
            decimal _totalqty = decimal.Zero;
            decimal _ttamt = decimal.Zero;

            erpdbDataContext context = new erpdbDataContext();

            gvcolorwiseqty.DataSource = null;


            var getdetails = (from x in context.trimsorderitemdetails
                              where x.lpono == 0 && x.regid == Common.UserID
                              select new
                              {
                                  x.currencyname,
                                  x.date,
                                  //x2.subcategoryname,
                                  x.lpono,
                                  x.moq,
                                  x.size,
                                  x.color,
                                  x.status,
                                  x.totalaedamt,
                                  x.totalamt,
                                  x.unitinqty,
                                  x.unitinprice,
                                  x.lpoitemid,

                              }).ToList();
            gvcolorwiseqty.DataSource = getdetails;

            for (int k = 0; k < getdetails.Count(); k++)
            {
                _totalqty += Convert.ToDecimal(getdetails[k].moq);
                _ttamt += Convert.ToDecimal(getdetails[k].totalamt);

            }
            lblusername.Text = Common.Username1.ToUpper();
            lblamt.Text = _ttamt.ToString();
            lbltotalqty.Text = _totalqty.ToString();
            Common.gridcolor(gvcolorwiseqty);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to delete this record?", "Delete Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    int i = 0;
                    foreach (DataGridViewRow dr in gvcolorwiseqty.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                        }
                    }

                    Int32 _lpoitemid = 0;
                    foreach (DataGridViewRow dr in gvcolorwiseqty.Rows)
                    {
                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dr.Cells["lpoitemid"].Value.ToString());


                                var getitembookeddetails = (from x in context.trimsorderitemdetails
                                                            where x.lpoitemid == _lpoitemid
                                                            select x).ToList();
                                if (getitembookeddetails.Count() > 0)
                                {
                                    foreach (trimsorderitemdetail bitem in getitembookeddetails)
                                    {
                                        context.trimsorderitemdetails.DeleteOnSubmit(bitem);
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
                            }
                        }
                    }
                }
                MessageBox.Show("DELETE DATA SUCCESSFULLY", "DELETE RECORD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Bind_Grid(); Clear_Grid_Check(); bind_color_wiseqty();
            }
            catch (Exception ex)
            {
                Clear_Grid_Check(); bind_color_wiseqty();
                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvcolorwiseqty.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }

        private void Bind_Grid()
        {
            gvcolorwiseqty.DataSource = null;

            erpdbDataContext context = new erpdbDataContext();
            var getdetails = (from x in context.trimsorderitemdetails
                              join x2 in context.trimssubcategorydetails
                              on x.subcategoryname equals x2.subcategoryname
                              where x.lpono == 0 && x.regid == Common.UserID
                              select new
                              {
                                  x.currencyname,
                                  x.date,
                                  x2.subcategoryname,
                                  x.lpono,
                                  x.moq,
                                  x.size,
                                  x.color,
                                  x.status,
                                  x.totalaedamt,
                                  x.totalamt,
                                  x.unitinqty,
                                  x.unitinprice,
                                  x.lpoitemid,

                              }).ToList();
            gvcolorwiseqty.DataSource = getdetails;
        }
        private bool Validation_colorwiseqty()
        {
            bool flag = false;

            try
            {

                if (txtsize.Text.ToString().Trim() == "" || txtsize.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Size!"); txtsize.Focus();
                }
                else if (txtcoloor.Text.ToString().Trim() == "" || txtcoloor.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Color!"); txtcoloor.Focus();
                }
                else if (txtunitprice.Text.ToString().Trim() == "" || txtunitprice.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Unitprice !"); txtunitprice.Focus();
                }
                else if (txtqty.Text.ToString().Trim() == "" || txtqty.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Qty!"); txtqty.Focus();
                }
                else if (ddlcurrency.Text.ToString().Trim() == "" || ddlcurrency.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Currencyname !"); ddlcurrency.Focus();
                }
                else if (ddlunitinqty.Text.ToString().Trim() == "" || ddlunitinqty.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required unitinqty !"); ddlunitinqty.Focus();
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
        private bool Validation_LPO()
        {
            bool flag = false;

            try
            {

                if (txtitemname.Text.ToString().Trim() == "" || txtitemname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Itemname!"); txtitemname.Focus();
                }
                else if (txtSupplierName.Text.ToString().Trim() == "" || txtSupplierName.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Suppliername!"); txtSupplierName.Focus();
                }
                else if (txtitemref.Text.ToString().Trim() == "" || txtitemref.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Itemref !"); txtitemref.Focus();
                }
                else if (txtourref.Text.ToString().Trim() == "" || txtourref.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required REF.!"); txtourref.Focus();
                }
                else if (ddlshipmode.Text.ToString().Trim() == "" || ddlshipmode.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Shipmode. !"); txtitemref.Focus();
                }
                else if (ddlpriceoption.Text.ToString().Trim() == "" || ddlpriceoption.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Priceoption !"); ddlpriceoption.Focus();
                }
                else if (ddlportofdischarge.Text.ToString().Trim() == "" || ddlportofdischarge.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Portofdischarge !"); ddlportofdischarge.Focus();
                }
                else if (txtremark.Text.ToString().Trim() == "" || txtremark.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Remark !"); txtremark.Focus();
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
        private void BTNLPONO_Click(object sender, EventArgs e)
        {
            if (Validation_LPO().Equals(true))
            {
                erpdbDataContext context = new erpdbDataContext();
                var getlpoupdate1 = (from x in context.trimsorderitemdetails
                                     where x.lpono == 0 && x.regid == Common.UserID
                                     select x).ToList();
                string _bookno = string.Empty;
                _bookno = txtourref.Text;

                trimsorderdetail o = new trimsorderdetail()
                {
                    bookno = _bookno,
                    minimumcharges = "",
                    trimscuttofdate = dateTimePicker1.Text,
                    portofdischarge = ddlportofdischarge.Text,
                    shipmode = ddlshipmode.Text,
                    supplierid = GetSupplierid(txtSupplierName.Text.Trim().ToString()),
                    pireferenceno = null,
                    priceoption = ddlpriceoption.Text,
                    date = DateTime.Now.ToString("dd/MMM/yyyy"),
                    isactive = true,
                    stockstatus = "FORCAST BOOKING",
                    pidate = "",
                    pino = "",
                    status = "APPROVED",
                    remark = txtremark.Text.ToUpper(),
                    regid = Common.UserID,
                    isPaymentRequest = false,
                     
                     
                };
                context.trimsorderdetails.InsertOnSubmit(o);
                context.SubmitChanges();
                if (o.lpono != 0)
                {
                    var getlpoupdate = (from x in context.trimsorderitemdetails
                                        where x.lpono == 0 && x.regid == Common.UserID
                                        select x).ToList();

                    if (getlpoupdate.Count() > 0)
                    {
                        foreach (trimsorderitemdetail t in getlpoupdate)
                        {

                            t.lpono = o.lpono;
                            context.SubmitChanges();
                        }

                    }

                }
                MessageBox.Show(o.lpono + " LPO GENERATED", "PURCHASE NO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Bind_Grid(); CLEAR();
            }
        }

        private Int32 GetSupplierid(string p)
        {
            Int32 _id = 0;
            erpdbDataContext context = new erpdbDataContext();
            var getid = (from x in context.trimssupplierdetails
                         where x.suppliername == p
                         select x).ToList();
            if (getid.Count() > 0)
            {
                _id = getid[0].supplierid;

            }
            else
            {
                MessageBox.Show("SUPPLIER DETAILS NOT FOUND"); txtSupplierName.Focus();

            }
            return _id;

        }

        private void CLEAR()
        {
            lblamt.Text = "0";
            lbltotalqty.Text = "0";
            txtcoloor.Text = "";
            txtitemname.Text = "";
            txtitemref.Text = "";
            txtourref.Text = "";

            txtqty.Text = "";
            txtremark.Text = "";
            txtsize.Text = "";
            txtSupplierName.Text = "";
            txtunitprice.Text = "";
            gvcolorwiseqty.DataSource = null;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                panel4.Visible = true;
                txtupdatelpono.Focus(); txtupdatelpono.Text = "";

            }
            else if (checkBox1.Checked == false)
            {
                panel4.Visible = false;
                txtupdatelpono.Text = "";

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            var chklpono = (from x in context.trimsgoodsreceiveditemdetails
                            where x.lpono == Convert.ToInt32(txtupdatelpono.Text)
                            select x).ToList();
            if (chklpono.Count() == 0)
            {

                var getlpoupdate = (from x in context.trimsorderitemdetails
                                    where x.lpono == 0 && x.regid == Common.UserID
                                    select x).ToList();

                if (getlpoupdate.Count() > 0)
                {
                    foreach (trimsorderitemdetail t in getlpoupdate)
                    {

                        t.lpono = Convert.ToInt32(txtupdatelpono.Text);
                        context.SubmitChanges();
                    }

                }
                Bind_Grid(); CLEAR();
            }
            else
            {
                MessageBox.Show(" THIS PURCHASE ORDER NUMBER ALREADY IN HOUSE # GRV DATE :  " + chklpono[0].date);
                txtupdatelpono.Focus();
            }
        }

        private void txtitemname_SelectedValueChanged(object sender, EventArgs e)
        {
            if (txtitemname.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BIND_ref(txtitemname.Text.Trim());
            }
        }

        private void txtitemref_SelectedValueChanged(object sender, EventArgs e)
        {
            if (txtitemref.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BIND_shad(txtitemname.Text.Trim(), txtitemref.Text.Trim().ToUpper());
            }
        }

        private void TXTSHAD_SelectedValueChanged(object sender, EventArgs e)
        {
            if (TXTSHAD.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BIND_size(txtitemname.Text.Trim(), txtitemref.Text.Trim().ToUpper(), TXTSHAD.Text.Trim().ToUpper());
            }
        }
        private void getpriceandcurrencybyitemid(int p)
        {
            //getitemlistbyitemid
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            txtunitprice.Text = "0";
            ddlcurrency.SelectedIndex = 0;
            dt = bal.getbookinglistbyid_powise_dt("getpriceandcurrencybyitemid", Convert.ToInt32(p));
            if (dt.Rows.Count > 0)
            {
                txtunitprice.Text = Convert.ToString(dt.Rows[0]["unitinprice"].ToString().ToUpper());
                ddlcurrency.Text = dt.Rows[0]["currencyname"].ToString().ToUpper();
                ddlunitinqty.Text = dt.Rows[0]["unitinqty"].ToString().ToUpper();
            }
        }
        private void txtsize_SelectedValueChanged(object sender, EventArgs e)
        {
            if (txtsize.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.getitemidbyallitemlist1("getitemidbyallitemlist1", txtitemname.Text.Trim(), txtitemref.Text.Trim().ToUpper(), TXTSHAD.Text.Trim().ToUpper(), txtsize.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    txtitemnumber.Text = dt.Rows[0][0].ToString();
                    getpriceandcurrencybyitemid(Convert.ToInt32(txtitemnumber.Text));
                }
            }
        }
        private void getitemlistbyid(int p)
        {
            //getitemlistbyitemid
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getbookinglistbyid("getitemlistbyitemid", Convert.ToInt32(p));
            if (dt.Rows.Count > 0)
            {
                //BIND_subcategoryname();
                txtitemname.Text = dt.Rows[0][0].ToString().ToUpper();
                txtitemref.Text = dt.Rows[0][1].ToString().ToUpper();
                txtsize.Text = dt.Rows[0][3].ToString().ToUpper();
                TXTSHAD.Text = dt.Rows[0][2].ToString().ToUpper();

            }
        }

        private void txtitemnumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getitemlistbyid(Convert.ToInt32(txtitemnumber.Text));
                getpriceandcurrencybyitemid(Convert.ToInt32(txtitemnumber.Text));
            }
        }

        private void btncreateitemid_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btnclosed_Click(object sender, EventArgs e)
        {

        }

        private void btnupdateaudit_Click(object sender, EventArgs e)
        {

        }
    }
}
