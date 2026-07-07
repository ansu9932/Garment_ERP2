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
    public partial class maintrimsorder : Form
    {
        erpdbDataContext context = new erpdbDataContext();
        DataTable dtm = new DataTable();
        DataTable dtmain = new DataTable();
        public int[] OrderIdList;
        Int32 _Oqty = 0;
        Int32 _orderqty = 0;
        Int32 _BOMID = 0;
        public string mode = "";
        public string taskmode = "";
        public string _bookedqty = "";
        DataTable sizemain = new DataTable();
        DataTable mergeas1 = new DataTable();
        DataTable itemmerg = new DataTable();
        Int32 _styleoreritemid = 0;
        public static string _modesubcategoryname = string.Empty;
        public maintrimsorder()
        {
            InitializeComponent();
            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();

            col1.HeaderText = "PurchaseQty";
            col2.HeaderText = "BARCODE";
            col3.HeaderText = "SHADEREF";
            gvsizebreakdownsheet.Columns.Clear();
            gvsizebreakdownsheet.Columns.AddRange(new DataGridViewColumn[] { col1, col2, col3 });



        }
        public void PassValue(string strValue)
        {
            ddlsubcategoryname.Text = strValue.Trim().ToUpper();
            _modesubcategoryname = strValue.Trim().ToUpper();
        }
        private void bind_trims_LIST()
        {
            erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.trimsorderdetails
                          join x2 in context.trimssupplierdetails
                          on x.supplierid equals x2.supplierid
                          orderby x.lpono descending
                          where x.regid == Common.UserID
                          select new
                          {
                              x.date,
                              x.lpono,
                              x.portofdischarge,
                              x.priceoption,
                              x.shipmode,
                              x.stockstatus,
                              x.trimscuttofdate,
                              x2.suppliername,
                              x.itemimagepath,
                              x.status,

                          }).ToList();
            if (getall.Count() > 0)
            {

                gvtrimslist.DataSource = getall;

                Common.gridcolor1(gvtrimslist);

            }
        }
        public void GETCOLOR(object sender, EventArgs e)
        {
            TextBox a = (TextBox)sender;
            a.BackColor = Color.Bisque;
        }
        public void LEAVECOLOR(object sender, EventArgs e)
        {
            TextBox a = (TextBox)sender;
            a.BackColor = Color.White;
        }
        private void maintrimsorder_Load(object sender, EventArgs e)
        {
            txtpreparedby.Text = Common.username1.ToUpper();
            //control_tabindex();
            //bind_book();
            //bind_size();
            BIND_subcategoryname();
            //bind_categoryname();
            //BIND_subcategoryname(Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()));
            bind_currencyname();
            //bind_shaderef();
            //bind_color();
            //btngeneratelpo.Visible = true;
            bind_supplier();
            bind_priceoption();
            BIND_PORTOFDISCHARGE();
            bind_trimspending();
            bind_bomlistbypending();
            bind_trims_LIST();
            if (_modesubcategoryname != "")
            {
                ddlsubcategoryname.Text = _modesubcategoryname;
            }
            tabControl1.Font = new Font("Times New Roman", 9);
            tabControl1.BackColor = Color.White;
            tabControl1.ForeColor = Color.Black;
            tabControl1.Alignment = TabAlignment.Top;
            tabControl1.Appearance = TabAppearance.FlatButtons;

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void txtpreparedby_TextChanged(object sender, EventArgs e)
        {

        }
        private void label9_Click(object sender, EventArgs e)
        {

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
        private void BIND_subcategoryname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("bindcategoryname");
            if (dt.Rows.Count > 0)
            {
                ddlsubcategoryname.DataSource = dt;
                ddlsubcategoryname.DisplayMember = "ITEMNAME";
                ddlsubcategoryname.ValueMember = "ITEMNAME";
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
                ddlitemref.DataSource = dt;
                ddlitemref.DisplayMember = "REF";
                ddlitemref.ValueMember = "REF";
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
                txtshaderef.DataSource = dt;
                txtshaderef.DisplayMember = "SHAD";
                txtshaderef.ValueMember = "SHAD";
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

        private void bind_categoryname()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.Getsubcategoryname("bindtrimscategoryname");
            //ddlcategoryname.DataSource = dt;
            //ddlcategoryname.DisplayMember = "trimscategoryname";
            //ddlcategoryname.ValueMember = "trimscategoryid";

            //if (dt.Rows.Count > 0)
            //{
            //    BIND_subcategoryname(Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()));
            //}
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

            ddlcurrencyname.DataSource = query1;
            ddlcurrencyname.DisplayMember = "currencyname";
            ddlcurrencyname.ValueMember = "currencyid";
        }

        private void bind_size()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getitemname = (from x in context.trimsgoodsreceiveditemdetails
                               where x.size != null
                               select new
                               {
                                   x.size,
                               }).ToList();

            if (getitemname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getitemname.Count(); i++)
                {

                    loc1.Insert(i, getitemname[i].size.ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtsize.AutoCompleteCustomSource = loc1;
            }
            else { txtsize.AutoCompleteCustomSource.Clear(); }

        }
        private void bind_color()
        {
            //DataTable dt = new DataTable();
            //garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            //BAL_booking bal = new BAL_booking();
            //dt = bal.Gettrimsstock1("bindallcolor");
            //txtcolor.DataSource = dt;
            //txtcolor.DisplayMember = "color";
            //txtcolor.ValueMember = "color";

        }

        private void bind_book()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_fabricdetails3("getbookingnumber", Common.UserID);

            if (dt.Rows.Count > 0)
            {
                ddlbookno.DataSource = dt;
                ddlbookno.DisplayMember = "styleorderid";
                ddlbookno.ValueMember = "styleorderid";
                //bind_createbomlist();
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            //EDIT FROM BOMLIST
            erpdbDataContext context = new erpdbDataContext();

            try
            {

                if (DialogResult.Yes == MessageBox.Show("You want TO EDIT this record?", "EDIT Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    Int32 _lpoitemid = 0;
                    int i = 0;

                    foreach (DataGridViewRow dr in gvbom.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                        }
                    }
                    if (i > 1)
                    {
                        if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                            foreach (DataGridViewRow dr in gvbom.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    dr.Cells[0].Value = null;
                                }
                            }
                    }
                    else
                    {

                        foreach (DataGridViewRow dr in gvbom.Rows)
                        {
                            if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                            {
                                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                                {
                                    _lpoitemid = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                    _BOMID = _lpoitemid;

                                    getdetailsbybomid_fabric(_BOMID);
                                }
                            }
                        }
                    }

                }
                //MessageBox.Show("UPDATE DATA SUCCESSFULLY", "DELETE RECORD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //bind_bomlistbypending();
                Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
                Clear_Grid_Check();
            }


            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }

        }
        public string getcategorynamebyid1(int id)
        {
            //DataTable dt = new DataTable();
            //BAL_booking bal = new BAL_booking();

            //dt = bal.Getbombybookno("getsubcategorynamebyid1", id);
            //string subcategoryname = (dt.Rows[0]["subcategoryname"].ToString());
            //return subcategoryname;

            erpdbDataContext context = new erpdbDataContext();
            var getcategoryname = (from x in context.trimscategorydetails
                                   join x2 in context.trimssubcategorydetails
                                   on x.trimscategoryid equals x2.trimscategoryid
                                   where x2.trimssubcategoryid == Convert.ToInt32(id)
                                   select new
                                   {
                                       x.trimscategoryname

                                   }).ToList();
            string categoryname = getcategoryname[0].trimscategoryname;
            return categoryname;
        }

        private void getdetailsbybomid_fabric(int _BOMID)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dt = bal.Getbombybookno("getbomdetailsbyid", _BOMID);

            if (dt.Rows.Count > 0)
            {
                ddlbookno.Text = dt.Rows[0]["styleorderid"].ToString();
                //ddlcategoryname.Text = getcategorynamebyid1(Convert.ToInt32(dt.Rows[0]["trimssubcategoryid"].ToString()));
                ddlsubcategoryname.Text = Common.getsubcategorynamebyid1(Convert.ToInt32(dt.Rows[0]["trimssubcategoryid"].ToString()));
                ddlitemref.Text = dt.Rows[0]["itemreferencename"].ToString();
                //txtcolor.Text = dt.Rows[0]["color"].ToString();
                //txtbcr.Text = dt.Rows[0]["buyercolorref"].ToString();
                txtshaderef.Text = dt.Rows[0]["shadereference"].ToString();
                txtsize.Text = dt.Rows[0]["size"].ToString();
                txtttqty.Text = dt.Rows[0]["orderqty"].ToString();
                txtconsuption.Text = dt.Rows[0]["consuption"].ToString();
                txtexcess.Text = dt.Rows[0]["excess"].ToString();
                txtgender.Text = dt.Rows[0]["gender"].ToString();
                txtcmp.Text = dt.Rows[0]["composition"].ToString();
                txtunitprice.Text = dt.Rows[0]["trimsunitprice"].ToString();
                ddlcurrencyname.Text = dt.Rows[0]["currencynam"].ToString();
                ddlunitinqty.Text = dt.Rows[0]["unitinqty"].ToString();
                txtmoq.Text = dt.Rows[0]["totalqty"].ToString();
                txtpurqty.Text = dt.Rows[0]["totalqty"].ToString();
                //ddlitemref.Text = dt.Rows[0]["itemreferencename"].ToString();
                //STOCK

                btnadd.Text = "&UPDATE";
                btnedit.Enabled = false;
                btndelete.Enabled = false;
                taskmode = "UPDATE";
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
        private bool Validation_CHECKITEMNO()
        {
            bool flag = false;

            try
            {

                if (txtitemnumber.Text.ToString().Trim() == "" || txtitemnumber.Text.ToString().Trim() == null)
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = bal.CHECKITEMEXIST("CHECKITEMEXIST", Convert.ToInt32(txtitemnumber.Text), Convert.ToInt32(ddlbookno.Text));
                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("SELECTED ITEM ALREADY EXIST! PLEASE CHECK BOM LIST!");
                        flag = false;
                    }
                    else
                    {
                        flag = true;
                    }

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

                if (ddlcurrencyname.Text.ToString().Trim() == "" || ddlcurrencyname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required CURRENCYNAME!"); ddlcurrencyname.Focus();
                }
                else if (txtunitprice.Text.ToString().Trim() == "" || txtunitprice.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required UnitPrice!"); txtunitprice.Focus();
                }
                else if (ddlunitinqty.Text.ToString().Trim() == "" || ddlunitinqty.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required UnitinQty!"); ddlunitinqty.Focus();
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
        private void btndelete_Click(object sender, EventArgs e)
        {
            //DELETE FROM BOMLIST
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



                            }
                        }
                    }

                    MessageBox.Show("DELETE DATA SUCCESSFULLY", "DELETE RECORD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //bind_bomlistbypending();
                bind_bomlistbypending();
                Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
                Clear_Grid_Check();
                bind_createbomlist();
                bind_bomlistbypending_TRIMS();
                CHKALLCOLOR.Checked = false;
                chksizetable.Checked = false;
                txtttqty.Text = "0";
            }
            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }

        }
        public void clear_trimspanel()
        {
            txtshaderef.Text = "";
            //txtcolor.Text = "";
            //txtbcr.Text = "";
            txtsize.Text = "";
            txtunitprice.Text = "0";
            txtmoq.Text = "0";
            txtgender.Text = "";
            txtcmp.Text = "";
            txtexcess.Text = "0";
            ddlcurrencyname.Text = "AED";
            txtpurqty.Text = "0";
            txtconsuption.Text = "0";
            txtbomitemid.Text = "";
            txtttqty.Text = "0";
        }
        public Int32 getsubcategoryid(string _name)
        {
            Int32 _id = 0;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getbasicetfdetailsbyetfno("GETSUBCATEGORYIDBYNAME", _name);
            _id = Convert.ToInt32(dt.Rows[0][0].ToString());
            return _id;
        }
        public void updateponobystyelorderitemid(Int32 _styleorderitemid1)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getbookinglistbyid("updateponobyitemid", _styleorderitemid1);

        }
        public void updatetestcomposition(Int32 _bookno)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.updatetestcomposition("updatetestcomposition", _bookno, txtcmp.Text.Trim().ToUpper());

        }
        private void btnadd_Click(object sender, EventArgs e)
        {
            //add trims order into bom list
            if (Validation_PurchaseTrims().Equals(true))
            {
                string _buyercode = string.Empty;
                _buyercode = Common.InsertBuyerCode("Trims_Purchase_Order");
                    
                if (chkupdatetestcompositon.Checked == true)
                {
                    updatetestcomposition(Convert.ToInt32(ddlbookno.Text.Trim()));
                }

                decimal _convervalue = decimal.Zero;

                if (ddlcurrencyname.Text.Trim().ToUpper() == "AED")
                {
                    _convervalue = Convert.ToDecimal(txtunitprice.Text);
                }
                else
                {
                    _convervalue = Common.Get_currencyconversion(ddlcurrencyname.Text);

                    _convervalue = Convert.ToDecimal(txtunitprice.Text) * _convervalue;

                }

                string barcode1 = "";
                if (taskmode == "INSERT")
                {
                    if (chksizetable.Checked == true)
                    {
                        foreach (DataGridViewRow dm in gvsizebreakdownsheet.Rows)
                        {
                            txtttqty.Text = dm.Cells["orderqty"].Value.ToString(); //sizemain.Rows[k]["orderqty"].ToString();
                            txtmoq.Text = dm.Cells[0].Value.ToString();  //sizemain.Rows[k][0].ToString();
                            txtsize.Text = dm.Cells["size"].Value.ToString();  //sizemain.Rows[k]["size"].ToString();
                            _styleoreritemid = Convert.ToInt32(dm.Cells["bookitemid"].Value.ToString());
                            //txtbcr.Text = dm.Cells["bcr"].Value.ToString();
                            //txtcolor.Text = dm.Cells["COLOR"].Value.ToString();
                            string _SZBARCODE = string.Empty;
                            _SZBARCODE = dm.Cells["SZBARCODE"].Value.ToString();

                            //object val2 = gvpowiseqty.Rows[e.RowIndex].Cells[3].Value;
                            updateponobystyelorderitemid(_styleoreritemid);
                            object val1 = dm.Cells[1].Value;
                            object val2 = dm.Cells[2].Value;
                            object _color = dm.Cells["color"].Value;

                            decimal _ttqty1 = decimal.Zero;


                            _ttqty1 = Calculate_totalqty1_totalrequiredqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(dm.Cells["sizeqty"].Value));



                            //txtshaderef.Text = dm.Cells[2].Value.ToString();

                            if (val2 != null)
                            {
                                txtshaderef.Text = dm.Cells[2].Value.ToString();
                            }
                            else
                            {
                                txtshaderef.Text = "";
                            }

                            if (val1 != null)
                            {
                                barcode1 = dm.Cells[1].Value.ToString();

                            }
                            else
                            {
                                barcode1 = "0";
                            }

                            Int32 _sizeqty = 0;
                            _sizeqty = Convert.ToInt32(dm.Cells["orderqty"].Value.ToString());


                            decimal _convervalue1 = decimal.Zero;
                            _convervalue1 = Common.Get_currencyconversion(ddlcurrencyname.Text);
                            _convervalue1 = Convert.ToDecimal(txtunitprice.Text) * _convervalue1;
                            try
                            {
                                App_Code.createbomdetail c1 = new garment_erp2.App_Code.createbomdetail()
                                {
                                    composition = txtcmp.Text.Trim().ToUpper(),
                                    itemreferencename = ddlitemref.Text.ToUpper(),
                                    gender = txtgender.Text.ToUpper().ToString(),
                                    currencyid = Convert.ToInt32(ddlcurrencyname.SelectedValue.ToString()),
                                    currencynam = ddlcurrencyname.Text.ToUpper(),
                                    styleorderid = Convert.ToInt32(ddlbookno.Text.ToString()),
                                    trimssubcategoryid = Convert.ToInt32(getsubcategoryid(ddlsubcategoryname.Text.ToString())),
                                    styleorderitemid = _styleoreritemid,
                                    itemid = Convert.ToInt32(txtitemnumber.Text.Trim()),
                                    //buyercolorref = txtbcr.Text.Trim().ToUpper(),
                                    color = _color.ToString(),
                                    consuption = Convert.ToString(txtconsuption.Text),
                                    date = DateTime.Now.ToString("dd/MMM/yyyy"),
                                    //etfno = txtetfcreatebom.Text,
                                    excess = Convert.ToString(txtexcess.Text),
                                    lpono = null,
                                    placement = txtplacement.Text.Trim().ToUpper(),
                                    grvno = "0",
                                    barcode = _SZBARCODE.Trim().ToString(), //barcode1.ToString(),
                                    username = Common.username1,
                                    vesselselingdate = null,
                                    reserveqty = 0,
                                    reserveid = 0,
                                    orderqty = Convert.ToInt32(dm.Cells["hitqty"].Value),
                                    regid = Common.UserID,
                                    remark = "",
                                    shadereference = txtshaderef.Text.ToUpper(),
                                    size = dm.Cells["size"].Value.ToString(),
                                    count = "",
                                    status = "PENDING",
                                    sizeqty = Convert.ToInt32(_sizeqty),
                                    totalqty = Convert.ToDecimal(txtmoq.Text),
                                    trimsunitprice = Convert.ToDecimal(txtunitprice.Text),

                                    //reserveqty = Convert.ToInt32(txtreserveqtytrims.Text),
                                    totaltrimsamt = Convert.ToDecimal(txtunitprice.Text) * Convert.ToDecimal(txtmoq.Text),
                                    unitinqty = ddlunitinqty.Text.ToString(),
                                    totalaed = (Convert.ToDecimal(_convervalue1) * Convert.ToDecimal(txtmoq.Text)),
                                    issizewise = "YES",
                                    totalrequiredqty = _ttqty1,
                                    isallcolor = "NO",
                                    grvqty = 0,
                                    buyercode = _buyercode,
                                     

                                };
                                context.createbomdetails.InsertOnSubmit(c1);
                                context.SubmitChanges();

                            }
                            catch (Exception e1)
                            {
                                MessageBox.Show(e1.Message);
                            }
                        }
                        MessageBox.Show("DATA ENTERED SUCCESSFULL");
                        pnlmain.Visible = true;
                        pnlsizebreakdown.Visible = false;
                        bind_bomlistbypending1();
                        bind_bomlistbypending();
                        clear_trimspanel();
                        chksizetable.Checked = false; gvsizebreakdownsheet.DataSource = null;
                    }
                    else
                    {
                        if (Validation_CHECKITEMNO().Equals(true))
                        {

                            if (CHKALLCOLOR.Checked == true)
                            {
                                string _STATUS = "PENDING";
                                string moq = txtmoq.Text;
                                txtmoq.Text = moq.ToString();
                                Int32 _STYLEORITEMID = 0;
                                foreach (DataGridViewRow dm in gvorderlist.Rows)
                                {
                                    //txtttqty.Text = dm.Cells["orderqty"].Value.ToString(); //sizemain.Rows[k]["orderqty"].ToString();
                                    if (Convert.ToBoolean(dm.Cells[0].Value) == true)
                                    { _STYLEORITEMID = Convert.ToInt32(dm.Cells["styleorderitemid"].Value); }
                                }
                                try
                                {
                                    updateponobystyelorderitemid(Convert.ToInt32(_STYLEORITEMID));
                                    Calculate_totalqty1(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(txtttqty.Text));

                                    decimal _ttqty11 = decimal.Zero;



                                    _ttqty11 = Calculate_totalqty1_totalrequiredqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(txtttqty.Text));

                                    App_Code.createbomdetail c1 = new garment_erp2.App_Code.createbomdetail()
                                    {
                                        composition = txtcmp.Text.Trim().ToUpper(),
                                        itemreferencename = ddlitemref.Text.ToUpper(),
                                        gender = txtgender.Text.ToUpper().ToString(),
                                        currencyid = Convert.ToInt32(ddlcurrencyname.SelectedValue.ToString()),
                                        currencynam = ddlcurrencyname.Text,
                                        styleorderid = Convert.ToInt32(ddlbookno.Text.ToString()),
                                        trimssubcategoryid = Convert.ToInt32(getsubcategoryid(ddlsubcategoryname.Text.ToString())),
                                        styleorderitemid = Convert.ToInt32(_STYLEORITEMID),
                                        buyercolorref = "ALL COLOR",
                                        color = "ALL COLOR",
                                        consuption = Convert.ToString(txtconsuption.Text),
                                        date = DateTime.Now.ToString("dd/MMM/yyyy"),
                                        itemid = Convert.ToInt32(txtitemnumber.Text.Trim()),
                                        //etfno = txtetfcreatebom.Text,
                                        excess = Convert.ToString(txtexcess.Text),
                                        lpono = null,
                                        placement = txtplacement.Text.Trim().ToUpper(),
                                        grvno = "0",
                                        barcode = null,
                                        username = Common.username1,
                                        vesselselingdate = null,
                                        reserveid = 0,
                                        orderqty = Convert.ToInt32(txtttqty.Text),
                                        regid = Common.UserID,
                                        remark = "",
                                        shadereference = txtshaderef.Text.ToUpper(),
                                        size = txtsize.Text.Trim().ToUpper().ToString(),
                                        count = txtsize.Text.Trim().ToUpper().ToString(),
                                        status = _STATUS,
                                        sizeqty = 0,
                                        totalqty = Convert.ToDecimal(txtmoq.Text),
                                        trimsunitprice = Convert.ToDecimal(txtunitprice.Text),
                                        //reserveqty = Convert.ToInt32(txtreserveqtytrims.Text),
                                        totaltrimsamt = Convert.ToDecimal(txtunitprice.Text) * Convert.ToDecimal(txtmoq.Text),
                                        unitinqty = ddlunitinqty.Text.ToString(),
                                        totalaed = (Convert.ToDecimal(_convervalue) * Convert.ToDecimal(txtmoq.Text)),
                                        issizewise = "NO",
                                        totalrequiredqty = _ttqty11,
                                        isallcolor = "YES",
                                        grvqty = 0,
                                        buyercode = _buyercode,

                                    };
                                    context.createbomdetails.InsertOnSubmit(c1);
                                    context.SubmitChanges();

                                    MessageBox.Show("DATA ENTERED SUCCESSFULL");
                                    bind_bomlistbypending();
                                    clear_trimspanel();

                                    //Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
                                }
                                catch (Exception e1)
                                {
                                    MessageBox.Show(e1.Message);
                                }

                            }
                            else
                            {
                                foreach (DataGridViewRow dm in gvorderlist.Rows)
                                {
                                    //txtttqty.Text = dm.Cells["orderqty"].Value.ToString(); //sizemain.Rows[k]["orderqty"].ToString();
                                    if (Convert.ToBoolean(dm.Cells[0].Value) == true)
                                    {


                                        try
                                        {
                                            updateponobystyelorderitemid(Convert.ToInt32(dm.Cells["styleorderitemid"].Value));
                                            Calculate_totalqty1(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(dm.Cells["orderqty"].Value));

                                            decimal _ttqty11 = decimal.Zero;



                                            _ttqty11 = Calculate_totalqty1_totalrequiredqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(dm.Cells["orderqty"].Value));
                                            string _STATUS = "PENDING";
                                            string moq = _ttqty11.ToString();
                                            txtmoq.Text = moq.ToString();

                                            App_Code.createbomdetail c1 = new garment_erp2.App_Code.createbomdetail()
                                            {
                                                composition = txtcmp.Text.Trim().ToUpper(),
                                                itemreferencename = ddlitemref.Text.ToUpper(),
                                                gender = txtgender.Text.ToUpper().ToString(),
                                                currencyid = Convert.ToInt32(ddlcurrencyname.SelectedValue.ToString()),
                                                currencynam = ddlcurrencyname.Text,
                                                styleorderid = Convert.ToInt32(ddlbookno.Text.ToString()),
                                                trimssubcategoryid = Convert.ToInt32(getsubcategoryid(ddlsubcategoryname.Text.ToString())),
                                                styleorderitemid = Convert.ToInt32(dm.Cells["styleorderitemid"].Value),
                                                buyercolorref = dm.Cells["bcr"].Value.ToString().Trim(),
                                                color = dm.Cells["color"].Value.ToString().Trim(),
                                                consuption = Convert.ToString(txtconsuption.Text),
                                                date = DateTime.Now.ToString("dd/MMM/yyyy"),
                                                itemid = Convert.ToInt32(txtitemnumber.Text.Trim()),
                                                //etfno = txtetfcreatebom.Text,
                                                excess = Convert.ToString(txtexcess.Text),
                                                lpono = null,
                                                placement = txtplacement.Text.Trim().ToUpper(),
                                                grvno = "0",
                                                barcode = null,
                                                username = Common.username1,
                                                vesselselingdate = null,
                                                reserveid = 0,
                                                orderqty = Convert.ToInt32(dm.Cells["orderqty"].Value),
                                                regid = Common.UserID,
                                                remark = "",
                                                shadereference = txtshaderef.Text.ToUpper(),
                                                size = txtsize.Text.Trim().ToUpper().ToString(),
                                                count = txtsize.Text.Trim().ToUpper().ToString(),
                                                status = _STATUS,
                                                sizeqty = 0,
                                                totalqty = Convert.ToDecimal(moq),
                                                trimsunitprice = Convert.ToDecimal(txtunitprice.Text),
                                                //reserveqty = Convert.ToInt32(txtreserveqtytrims.Text),
                                                totaltrimsamt = Convert.ToDecimal(txtunitprice.Text) * Convert.ToDecimal(txtmoq.Text),
                                                unitinqty = ddlunitinqty.Text.ToString(),
                                                totalaed = (Convert.ToDecimal(_convervalue) * Convert.ToDecimal(txtmoq.Text)),
                                                issizewise = "NO",
                                                totalrequiredqty = _ttqty11,
                                                isallcolor = "NO",
                                                grvqty = 0,
                                                buyercode = _buyercode,

                                            };
                                            context.createbomdetails.InsertOnSubmit(c1);
                                            context.SubmitChanges();

                                            //Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
                                        }
                                        catch (Exception e1)
                                        {
                                            MessageBox.Show(e1.Message);
                                        }
                                    }
                                }
                                MessageBox.Show("DATA ENTERED SUCCESSFULL");
                                bind_bomlistbypending();
                                clear_trimspanel();

                            }
                        }
                    }
                }
                else
                {
                    string _STATUS = "PENDING";
                    try
                    {

                        var GETUPDATE = (from x in context.createbomdetails
                                         where x.bomitemid == _BOMID
                                         select x).ToList();

                        updateponobystyelorderitemid(Convert.ToInt32(GETUPDATE[0].styleorderitemid));

                        decimal _ttqty1111 = decimal.Zero;

                        _ttqty1111 = Calculate_totalqty1_totalrequiredqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(GETUPDATE[0].orderqty));

                        foreach (createbomdetail c in GETUPDATE)
                        {
                            c.composition = txtcmp.Text.Trim().ToUpper();
                            c.itemreferencename = ddlitemref.Text;
                            c.gender = txtgender.Text.ToString();
                            c.currencyid = Convert.ToInt32(ddlcurrencyname.SelectedValue.ToString());
                            c.currencynam = ddlcurrencyname.Text;
                            c.styleorderid = Convert.ToInt32(ddlbookno.Text.ToString());
                            c.trimssubcategoryid = Convert.ToInt32(getsubcategoryid(ddlsubcategoryname.Text.ToString()));
                            c.styleorderitemid = Convert.ToInt32(GETUPDATE[0].styleorderitemid);
                            c.itemid = Convert.ToInt32(txtitemnumber.Text.Trim());
                            //c.buyercolorref = txtbcr.Text.Trim().ToUpper();
                            //c.color = txtcolor.Text.Trim().ToUpper();
                            c.consuption = Convert.ToString(txtconsuption.Text);
                            c.date = DateTime.Now.ToString("dd/MMM/yyyy");
                            //etfno = txtetfcreatebom.Text,
                            c.excess = Convert.ToString(txtexcess.Text);
                            c.lpono = null;
                            c.placement = txtplacement.Text.Trim().ToUpper();
                            c.grvno = "0";
                            c.barcode = null;
                            c.username = Common.username1;
                            c.vesselselingdate = null;
                            c.reserveqty = 0;
                            c.reserveid = 0;
                            c.orderqty = Convert.ToInt32(GETUPDATE[0].orderqty);
                            c.regid = Common.UserID;
                            c.remark = "";
                            c.shadereference = txtshaderef.Text.ToUpper();
                            //c.count = txtsize.Text.Trim().ToString();
                            c.status = _STATUS;
                            c.sizeqty = 0;
                            c.totalqty = Convert.ToDecimal(txtmoq.Text);
                            c.trimsunitprice = Convert.ToDecimal(txtunitprice.Text);
                            //reserveqty = Convert.ToInt32(txtreserveqtytrims.Text),
                            c.totaltrimsamt = Convert.ToDecimal(txtunitprice.Text) * Convert.ToDecimal(txtmoq.Text);
                            c.unitinqty = ddlunitinqty.Text.ToString();
                            c.totalaed = (Convert.ToDecimal(_convervalue) * Convert.ToDecimal(txtmoq.Text));
                            c.count = txtsize.Text.Trim().ToUpper().ToString();
                            c.size = txtsize.Text.Trim().ToUpper().ToString();
                            //c.issizewise = "NO";
                            //c.isallcolor = "NO";

                            context.SubmitChanges();
                        }
                        MessageBox.Show("DATA UPDATE SUCCESSFULL");
                        taskmode = "INSERT";
                        btnadd.Text = "&Add";
                        btnedit.Enabled = true; btndelete.Enabled = true;
                        Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
                        bind_bomlistbypending();
                        clear_trimspanel();
                    }
                    catch (Exception e2)
                    {
                        MessageBox.Show(e2.Message);
                    }
                }

            }
            bind_createbomlist();
            bind_bomlistbypending_TRIMS();
            CHKALLCOLOR.Checked = false;
            chksizetable.Checked = false;
            txtttqty.Text = "0";
            //foreach (DataGridViewRow rw in gvorderlist.Rows)
            //{

            //    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
            //    {
            //        Int32 _orderqty = 0;
            //        txtfabttqty.Text = "0";

            //        _orderqty += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
            //        txtetfno.Text = rw.Cells["etfno"].Value.ToString();
            //        txtfabcolr.Text = rw.Cells["color"].Value.ToString();
            //        txtfabttqty.Text = Convert.ToString(_orderqty.ToString());

            //        _styleoreritemid = Convert.ToInt32(rw.Cells["STYLEORDERITEMID"].Value.ToString());
            //    }
            //}

        }
        private void bind_bomlistbypending1()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            decimal _oqty = decimal.Zero;
            decimal _taedamt = decimal.Zero;
            decimal _totalamt = decimal.Zero;
            dt = null;
            gvbom.DataSource = null;
            dt = bal.Getsubcategorynamebyid("getbomlistbypendingbyuserid", Convert.ToInt32(ddlbookno.Text));
            if (dt.Rows.Count > 0)
            {
                gvbom.DataSource = dt;
            }
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                _taedamt = _taedamt + Convert.ToDecimal(dt.Rows[j]["TotalAED"].ToString());
                _oqty = _oqty + Convert.ToDecimal(dt.Rows[j]["totalqty"].ToString());
                _totalamt = _totalamt + Convert.ToDecimal(dt.Rows[j]["totalamt"].ToString());
            }

            txtpurchaseorderqty.Text = _oqty.ToString();
            txtpurchaseaedamt.Text = _taedamt.ToString();
            txttotalamt.Text = _totalamt.ToString();
            txtpurchaseaedamt.Text = _taedamt.ToString();
            Common.gridcolor1(gvbom);


        }
        private void bind_bomlistbypending()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            decimal _oqty = decimal.Zero;
            decimal _taedamt = decimal.Zero;
            decimal _totalamt = decimal.Zero;
            dt = null;
            gvbom.DataSource = null;
            if (ddlbookno.Text != "")
            {
                dt = bal.Getsubcategorynamebyid("getbomlistbypendingbyuserid", Convert.ToInt32(ddlbookno.Text));
                //dt = bal.Getsubcategorynamebyid("getbomlistbypendingbyuserid", Common.UserID);
                if (dt.Rows.Count > 0)
                {
                    gvbom.DataSource = dt;

                }
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    _oqty = _oqty + Convert.ToDecimal(dt.Rows[j]["totalqty"].ToString());
                    _taedamt = _taedamt + Convert.ToDecimal(dt.Rows[j]["TotalAED"].ToString());
                    _totalamt = _totalamt + Convert.ToDecimal(dt.Rows[j]["totalamt"].ToString());
                }

                txtpurchaseorderqty.Text = _oqty.ToString();
                txtpurchaseaedamt.Text = _taedamt.ToString();
                txttotalamt.Text = _totalamt.ToString();
                txtpurchaseaedamt.Text = _taedamt.ToString();


            }

            Common.gridcolor1(gvbom);


        }
        private void bind_createbomlist()
        {
            DataTable dt1 = new DataTable();
            DataTable dtmerge = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvorderlist.DataSource = null;

            dt1 = bal.Getsubcategorynamebyid1("getorderlistbybookno", Convert.ToInt32(ddlbookno.Text.ToString()), Convert.ToInt32(Common.UserID));
            dtmerge.Merge(dt1);
            if (dtmerge != null && dtmerge.Rows.Count > 0)
            {
                //dtmain = dtmerge;
                gvorderlist.DataSource = dtmerge;
                //gvorderlist.Columns["orderqty"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                _styleoreritemid = Convert.ToInt32(dtmerge.Rows[0]["styleorderitemid"].ToString());

                gvorderlist.EnableHeadersVisualStyles = false;
                Common.gridcolor1(gvorderlist);

            }
        }
        private void ddlbookno_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbookno.SelectedValue.ToString() != "System.Data.DataRowView" || ddlbookno.Text != "System.Data.DataRowView")
            {
                bind_createbomlist();
                //bind_bomlistbypending_FABRIC();
            }
        }

        private void ddlcategoryname_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlcategoryname.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    BIND_subcategoryname(Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()));
            //}
        }

        private void ddlsubcategoryname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void BIND_itemreference(int p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            ddlitemref.Items.Add("NONE");
            dt = bal.Getsubcategorynamebyid("binditemrefbycategoryname", p);
            if (dt.Rows.Count > 0)
            {

                ddlitemref.DataSource = dt;
                ddlitemref.DisplayMember = "itemreferencename";
                ddlitemref.ValueMember = "itemreferencename";

            }
        }

        private void txtconsuption_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
        private bool nonNumberEntered = false;

        private void txtexcess_KeyPress(object sender, KeyPressEventArgs e)
        {
            sizemain = mergeas1;
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;
            if (txtexcess.Text == "") { txtexcess.Text = "0"; }
            if (txtconsuption.Text == "") { txtconsuption.Text = "0"; }
            totalexces = Convert.ToDecimal(Convert.ToDecimal(txtexcess.Text) + Convert.ToDecimal("100.00")) / 100;



            if (chksizetable.Checked == true)
            {
                for (int i = 0; i < sizemain.Rows.Count; i++)
                {
                    Int32 val1 = Convert.ToInt32(sizemain.Rows[i]["orderqty"].ToString());

                    _ttqty = Convert.ToDecimal(val1) * Convert.ToDecimal(txtconsuption.Text);
                    _ttqty = _ttqty * totalexces;

                    if (val1 != null)
                    {
                        _ttqty = decimal.Round(_ttqty);
                        gvsizebreakdownsheet.Rows[i].Cells[0].Value = Convert.ToDecimal(_ttqty);
                    }
                }
            }
            else
            {
                if (txtexcess.Text == "")
                {
                    txtexcess.Text = "0";
                }
                if (txtconsuption.Text == "")
                {
                    txtconsuption.Text = "0";
                }
                try
                {
                    Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
            }

            if (nonNumberEntered == true)
            {
                MessageBox.Show("Please Enter  Numberic Value Only...", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Handled = true;
                txtexcess.Focus();
            }
            //Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));

        }

        public void Calculate_totalqty_sizebreakdown(Int32 val, decimal _consuption, decimal _excess)
        {
            decimal _ttqty = decimal.Zero;
            //decimal totalexces = decimal.Zero;

            //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            _ttqty = Convert.ToDecimal(txtmoq.Text);


            if (ddlunitinqty.Text.ToUpper() == "PCS")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "YARD")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "GRS")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(144.00);
                _ttqty = decimal.Round(_ttqty);
            }
            else if (ddlunitinqty.Text.ToUpper() == "CONES")
            {
                if (txtsize.Text.Trim() == "40/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "20/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "20/4")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(2000.00);
                }
                else if (txtsize.Text.Trim() == "TKT-120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "TEX18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }

                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "DOZEN")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(12);
                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "BOX")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(6000);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (ddlunitinqty.Text.ToUpper() == "COIL")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(35);
                _ttqty = decimal.Round(_ttqty);


            }

            //txtmoq.Text = _ttqty.ToString();
            //txtpurqty.Text = _ttqty.ToString();
        }

        public decimal Calculate_totalqty_copy(Int32 _orderqty, string unit, string size, decimal _consuption, decimal _excess)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            _ttqty = Convert.ToDecimal(_orderqty) * _consuption;
            _ttqty = _ttqty * totalexces;

            //txtmoq.Text = _ttqty.ToString();
            //txtpurqty.Text = _ttqty.ToString();

            if (unit.ToUpper() == "PCS")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (unit.ToUpper() == "YARD")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (unit.ToUpper() == "GRS")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(144.00);
                _ttqty = decimal.Round(_ttqty);
            }
            else if (unit.ToUpper() == "CONES")
            {
                if (size.Trim() == "40/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (size.Trim() == "20/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (size.Trim() == "20/4")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(2000.00);
                }
                else if (size.Trim() == "TKT-120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (size.Trim() == "TEX18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }

                _ttqty = decimal.Round(_ttqty);

            }
            else if (unit.ToUpper() == "DOZEN")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(12);
                _ttqty = decimal.Round(_ttqty);

            }
            else if (unit.ToUpper() == "BOX")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(6000);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (unit.ToUpper() == "COIL")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(35);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (unit.ToUpper() == "CRTN")
            {
                decimal _totalqty = decimal.Zero;

                //_totalqty = Convert.ToInt32(txtttqty.Text);

                //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                //ttqty = _totalqty / Convert.ToDecimal(_consuption);
                //_ttqty = Convert.ToDecimal(totalexces) * _totalqty;

                _totalqty = Convert.ToDecimal(_orderqty);
                totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                _totalqty = _totalqty / Convert.ToDecimal(_consuption);
                _totalqty = Convert.ToDecimal(totalexces) * _totalqty;
                _ttqty = _totalqty;
                _ttqty = decimal.Round(_ttqty);
            }

            return _ttqty;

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
            else if (ddlunitinqty.Text.ToUpper() == "YARD")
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
                else if (txtsize.Text.Trim() == "TEX18")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "TEX-18")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(5000.00);
                }

                else if (txtsize.Text.Trim() == "TEX-30")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(5000.00);
                }

                else if (txtsize.Text.Trim() == "TEX30")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "TEX 30")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "TEX60")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "TEX-60")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "TEX120")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "TEX-120")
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
            else if (ddlunitinqty.Text.ToUpper() == "KGS")
            {
                if (txtsize.Text.Trim() == "42*75")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) * Convert.ToDecimal(45);
                }
                else if (txtsize.Text.Trim() == "44*75")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) * Convert.ToDecimal(45);
                }


                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "CRTN")
            {
                decimal _totalqty = decimal.Zero;

                //_totalqty = Convert.ToInt32(txtttqty.Text);

                //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                //ttqty = _totalqty / Convert.ToDecimal(_consuption);
                //_ttqty = Convert.ToDecimal(totalexces) * _totalqty;

                _totalqty = Convert.ToDecimal(txtttqty.Text);
                totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                _totalqty = _totalqty / Convert.ToDecimal(_consuption);
                _totalqty = Convert.ToDecimal(totalexces) * _totalqty;
                _ttqty = _totalqty;
                _ttqty = decimal.Round(_ttqty);
            }

            txtmoq.Text = _ttqty.ToString();
            txtpurqty.Text = _ttqty.ToString();
        }
        public void Calculate_totalqty1(decimal _consuption, decimal _excess, Int32 _ORDERQTY1)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            _ttqty = Convert.ToDecimal(_ORDERQTY1) * _consuption;
            _ttqty = _ttqty * totalexces;

            txtpurqty.Text = _ttqty.ToString();

            if (ddlunitinqty.Text.ToUpper() == "PCS")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "YARD")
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
                else if (txtsize.Text.Trim() == "TKT120")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "TKT-120")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "TEX-18")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "TEX18")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(5000.00);
                }

                else if (txtsize.Text.Trim() == "TEX-30")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "TEX30")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "TEX-60")
                {
                    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(3000.00);
                }

                else if (txtsize.Text.Trim() == "TEX60")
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
            else if (ddlunitinqty.Text.ToUpper() == "CRTN")
            {
                decimal _totalqty = decimal.Zero;

                //_totalqty = Convert.ToInt32(txtttqty.Text);

                //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                //ttqty = _totalqty / Convert.ToDecimal(_consuption);
                //_ttqty = Convert.ToDecimal(totalexces) * _totalqty;

                _totalqty = Convert.ToDecimal(txtttqty.Text);
                totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                _totalqty = _totalqty / Convert.ToDecimal(_consuption);
                _totalqty = Convert.ToDecimal(totalexces) * _totalqty;
                _ttqty = _totalqty;
                _ttqty = decimal.Round(_ttqty);
            }


            txtpurqty.Text = _ttqty.ToString();
        }

        public decimal Calculate_totalqty1_totalrequiredqty(decimal _consuption, decimal _excess, Int32 _ORDERQTY1)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            _ttqty = Convert.ToDecimal(_ORDERQTY1) * _consuption;
            _ttqty = _ttqty * totalexces;



            if (ddlunitinqty.Text.ToUpper() == "PCS")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "YARD")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "GRS")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(144.00);
                _ttqty = decimal.Round(_ttqty);
            }
            else if (ddlunitinqty.Text.ToUpper() == "CONES")
            {
                if (txtsize.Text.Trim() == "40/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "20/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "20/4")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(2000.00);
                }
                else if (txtsize.Text.Trim() == "TKT120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "TKT-120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "TEX18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "TEX-18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "TEX-30")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "TEX30")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "TEX60")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "TEX-60")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }


                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "DOZEN")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(12);
                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "BOX")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(6000);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (ddlunitinqty.Text.ToUpper() == "COIL")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(35);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (ddlunitinqty.Text.ToUpper() == "CRTN")
            {
                decimal _totalqty = decimal.Zero;

                //_totalqty = Convert.ToInt32(txtttqty.Text);

                //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                //ttqty = _totalqty / Convert.ToDecimal(_consuption);
                //_ttqty = Convert.ToDecimal(totalexces) * _totalqty;

                _totalqty = Convert.ToDecimal(_ORDERQTY1);
                totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                _totalqty = _totalqty / Convert.ToDecimal(_consuption);
                _totalqty = Convert.ToDecimal(totalexces) * _totalqty;
                _ttqty = _totalqty;
                _ttqty = decimal.Round(_ttqty);
            }

            return _ttqty;
        }
        private void ddlunitinqty_SelectedIndexChanged(object sender, EventArgs e)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;
            if (txtexcess.Text == "") { txtexcess.Text = "0"; }
            totalexces = Convert.ToDecimal(Convert.ToDecimal(txtexcess.Text) + Convert.ToDecimal("100.00")) / 100;

            if (chksizetable.Checked == true)
            {
                for (int i = 0; i < sizemain.Rows.Count; i++)
                {
                    Int32 val1 = Convert.ToInt32(sizemain.Rows[i]["orderqty"].ToString());

                    _ttqty = Convert.ToDecimal(val1) * Convert.ToDecimal(txtconsuption.Text);
                    _ttqty = _ttqty * totalexces;

                    if (val1 != null)
                    {
                        //_ttqty = decimal.Round(_ttqty);
                        //gvsizebreakdownsheet.Rows[i].Cells[0].Value = Convert.ToDecimal(_ttqty);


                        _ttqty = decimal.Round(_ttqty);
                        if (ddlunitinqty.Text.ToUpper() == "PCS")
                        {
                            gvsizebreakdownsheet.Rows[i].Cells[0].Value = Convert.ToDecimal(val1) * Convert.ToDecimal(txtconsuption.Text);
                        }
                        else if (ddlunitinqty.Text.ToUpper() == "DOZEN")
                        {
                            //decimal _ttqty = decimal.Zero;
                            _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(12);
                            _ttqty = decimal.Round(_ttqty);
                            gvsizebreakdownsheet.Rows[i].Cells[0].Value = _ttqty;
                        }

                    }
                }
            }
            else
            {
                if (txtexcess.Text == "")
                {
                    txtexcess.Text = "0";
                }
                if (txtconsuption.Text == "")
                {
                    txtconsuption.Text = "0";
                }
                try
                {
                    Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
            }

        }

        private void txtexcess_TextChanged(object sender, EventArgs e)
        {
            if (Validation_PurchaseTrims().Equals(true))
            {

                if (txtexcess.Text == "")
                {
                    txtexcess.Text = "0";
                }
                if (txtconsuption.Text == "")
                {
                    txtconsuption.Text = "0";
                }

                decimal _ttqty = decimal.Zero;
                decimal totalexces = decimal.Zero;

                totalexces = Convert.ToDecimal(Convert.ToDecimal(txtexcess.Text) + Convert.ToDecimal("100.00")) / 100;



                if (chksizetable.Checked == true)
                {
                    if (sizemain == null) { sizemain.Rows.Count.Equals(0); }
                    for (int i = 0; i < sizemain.Rows.Count; i++)
                    {
                        Int32 val1 = Convert.ToInt32(sizemain.Rows[i]["orderqty"].ToString());

                        _ttqty = Convert.ToDecimal(val1) * Convert.ToDecimal(txtconsuption.Text);
                        _ttqty = _ttqty * totalexces;

                        if (val1 != null)
                        {
                            _ttqty = decimal.Round(_ttqty);
                            if (ddlunitinqty.Text.ToUpper() == "PCS")
                            {
                                gvsizebreakdownsheet.Rows[i].Cells[0].Value = _ttqty;
                            }
                            else if (ddlunitinqty.Text.ToUpper() == "DOZEN")
                            {
                                //decimal _ttqty = decimal.Zero;
                                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(12);
                                _ttqty = decimal.Round(_ttqty);
                                gvsizebreakdownsheet.Rows[i].Cells[0].Value = _ttqty;
                            }
                            //gvsizebreakdownsheet.Rows[i].Cells[0].Value = Convert.ToDecimal(_ttqty);
                        }
                    }
                }
                else
                {
                    if (txtexcess.Text == "")
                    {
                        txtexcess.Text = "0";
                    }
                    if (txtconsuption.Text == "")
                    {
                        txtconsuption.Text = "0";
                    }
                    try
                    {
                        Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
                    }
                    catch (Exception EX)
                    {
                        MessageBox.Show(EX.Message);
                    }
                }
            }
            //if (txtexcess.Text == "")
            //{
            //    txtexcess.Text = "0";
            //}
            //if (txtconsuption.Text == "")
            //{
            //    txtconsuption.Text = "0";
            //}
            //Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
        }
        private void bind_shaderef()
        {
            //DataTable dt = new DataTable();
            //garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            //var getitemname = (from x in context.addshadereferencedetails
            //                   select new
            //                   {
            //                       x.shadename,
            //                   }).Distinct().ToList();

            //txtshaderef.DataSource = getitemname;
            //txtshaderef.DisplayMember = "SHADENAME";
            //txtshaderef.ValueMember = "SHADENAME";
        }

        private void btnselectall_orders_Click(object sender, EventArgs e)
        {
            ///select all orders
            ///
            Int32 _Oqty = 0;

            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {
                //_Oqty = _Oqty + Convert.ToInt32(rw.Cells.Rows[j]["orderqty"].ToString());

                if ((Convert.ToBoolean(rw.Cells[0].Value)) == true)
                {
                    _Oqty = _Oqty + Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                }
            }
            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {
                rw.Cells[0].Value = true;
            }
            txtttqty.Text = _Oqty.ToString();
            //txtmoq.Text = _Oqty.ToString();

        }

        private void btnunselectall_orders_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvorderlist.Rows)
            {

                dr.Cells[0].Value = false;
                txtttqty.Text = "0";
            }
        }

        private void txtconsuption_TextChanged(object sender, EventArgs e)
        {
            if (Validation_PurchaseTrims().Equals(true))
            {

                sizemain = mergeas1;
                if (chksizetable.Checked == true)
                {
                    for (int i = 0; i < sizemain.Rows.Count; i++)
                    {
                        Int32 val1 = Convert.ToInt32(sizemain.Rows[i]["orderqty"].ToString());
                        //Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
                        if (val1 != null)
                        {
                            //Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));

                            //_ttqty = Convert.ToDecimal(txtttqty.Text) * _consuption;
                            //_ttqty = _ttqty * totalexces;

                            if (ddlunitinqty.Text.ToUpper() == "PCS")
                            {
                                gvsizebreakdownsheet.Rows[i].Cells[0].Value = Convert.ToDecimal(val1) * Convert.ToDecimal(txtconsuption.Text);
                            }
                            else if (ddlunitinqty.Text.ToUpper() == "DOZEN")
                            {
                                decimal _ttqty = decimal.Zero;
                                _ttqty = Convert.ToDecimal(Convert.ToDecimal(val1) * Convert.ToDecimal(txtconsuption.Text)) / Convert.ToDecimal(12);
                                _ttqty = decimal.Round(_ttqty);
                                gvsizebreakdownsheet.Rows[i].Cells[0].Value = _ttqty;
                            }


                        }
                    }
                }
                else
                {
                    if (txtexcess.Text == "")
                    {
                        txtexcess.Text = "0";
                    }
                    if (txtconsuption.Text == "")
                    {
                        txtconsuption.Text = "0";
                    }
                    try
                    {
                        Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
                    }
                    catch (Exception EX)
                    {
                        MessageBox.Show(EX.Message);
                    }
                }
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
            if (Convert.ToInt32(txtexcess.Text) > 5)
            {
                MessageBox.Show("Not Allowed more then 5 digit...!!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtexcess.Focus();
            }
            LEAVECOLOR(sender, e);
        }

        private void txtexcess_KeyDown(object sender, KeyEventArgs e)
        {
            sizemain = mergeas1;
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
        //try
        //   {
        //       //Connect to the database
        //       OleDbConnection conn = new OleDbConnection();

        //       conn.ConnectionString = "Provider=SQLNCLI;Server=.\\;"+
        //       "User ID=ozekiuser;password=ozekipass;Database=ozeki;Persist
        //       Security Info=True";
        //       conn.Open();
        //       if (conn.State == ConnectionState.Open)
        //       {
        //           //Send the message
        //           OleDbCommand cmd = new OleDbCommand();
        //           cmd.Connection = conn;
        //           string SQLInsert =
        //               "INSERT INTO "+
        //               "ozekimessageout (receiver,msg,status) "+
        //               "VALUES "+
        //               "('"+tbSender.Text+"','"+tbMsg.Text+"','send')";
        //           cmd.CommandText = SQLInsert;
        //           cmd.ExecuteNonQuery();
        //           MessageBox.Show("Message sent");
        //       }

        //       //Disconnect from the database
        //       conn.Close();
        //   }
        //   catch (Exception ex)
        //   {
        //       MessageBox.Show(ex.Message);
        //   }

        private void gvorderlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 2).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void gvbom_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 2).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void gvorderlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //button3.PerformClick();
            Int32 _orderqty = 0;
            txtttqty.Text = "0";
            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    _orderqty += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                    //txtcolor.Text = rw.Cells["color"].Value.ToString();
                    txtttqty.Text = Convert.ToString(_orderqty.ToString());
                    _styleoreritemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                    CHKALLCOLOR.Checked = false;
                }

            }

            //_orderqty = 0;
            //try
            //{
            //    foreach (DataGridViewRow dr in gvorderlist.Rows)
            //    {
            //        if (Convert.ToBoolean(gvorderlist.Rows[e.RowIndex].Cells[0].Value.ToString()) == true)
            //        {
            //            if (Convert.ToInt32(gvorderlist.Rows[e.RowIndex].Cells["orderqty"].Value.ToString()) > 0)
            //            {
            //                //POItmID = Convert.ToInt32(gvOrderItemlist.Rows[e.RowIndex].Cells[1].Value.ToString());
            //                _orderqty += Convert.ToInt32(gvorderlist.Rows[e.RowIndex].Cells["orderqty"].Value.ToString());
            //            }
            //        }

            //    }
            //    txtttqty.Text = _orderqty.ToString();
            //}
            //catch (Exception ex)
            //{ MessageBox.Show(ex.Message, "Error"); }
        }

        private void gvorderlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvorderlist_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chksizetable_CheckedChanged(object sender, EventArgs e)
        {
            sizemain = null;
            gvhit.DataSource = null;
            if (chksizetable.Checked == true)
            {
                pnlmain.Visible = false;
                pnlsizebreakdown.Visible = true;

                DataTable dm = new DataTable();
                BAL_booking bal = new BAL_booking();
                dm = bal.IU_fabricdetails_hit("GETPODETAILSBYBOOKNO", (ddlbookno.Text), Common.UserID);
                gvhit.DataSource = dm;
                Common.gridcolor1(gvhit);
                txtshaderef.Enabled = false;
                txtsize.Enabled = false;
                gvsizebreakdownsheet.DataSource = null;


                //sample.TRIMSORDERSIZEWISE s = new TRIMSORDERSIZEWISE();
                //s.bookno = Convert.ToInt32(ddlbookno.Text);
                //s.Show();
            }
            else if (chksizetable.Checked == false)
            {
                pnlsizebreakdown.Visible = false;
                pnlmain.Visible = true;
                txtshaderef.Enabled = true;
                txtsize.Enabled = true;

            }
        }

        private void chkupdatelpo_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkupdatelpo.Checked == true)
            //{
            //    pnlupdatelpo.Visible = true; txtupdatelpono.Focus();
            //}
            //else if (chkupdatelpo.Checked == false)
            //{
            //    pnlupdatelpo.Visible = false; txtupdatelpono.Text = "";
            //}
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvbom.Rows)
            {
                dr.Cells[0].Value = true;
            }
        }

        private void ddlbookno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtttqty.Text = "0";
                if (ddlbookno.Text != "")
                {
                    if (Validation_BOMLOCK().Equals(true))
                    {
                        bind_createbomlist();
                        bind_bomlistbypending_TRIMS();
                        CHKALLCOLOR.Checked = false;
                        chksizetable.Checked = false;
                    }
                    //bind_bomlistbypending_FABRIC();
                }
            }
        }
        private void bind_bomlistbypending_TRIMS()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            decimal _oqty = decimal.Zero;
            dt = null;
            gvbom.DataSource = null;
            dt = bal.IU_bomlist("getbomlistbypendingbyuserid_TRIMS", Convert.ToInt32(ddlbookno.Text.ToString()));
            if (dt.Rows.Count > 0)
            {
                gvbom.DataSource = dt;
                Common.gridcolor1(gvbom);
            }
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                if (dt.Rows[j]["totalqty"].ToString() != "")
                {
                    _oqty = _oqty + Convert.ToDecimal(dt.Rows[j]["totalqty"].ToString());
                    //_taedamt = _taedamt + Convert.ToDecimal(dt.Rows[j]["TotalAED"].ToString());
                }
            }
            txtpurchaseorderqty.Text = _oqty.ToString();

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

            DataTable dm = new DataTable();
            DataTable sizemain = new DataTable();
            sizemain = null;
            BAL_booking bal = new BAL_booking();
            gvsizebreakdownsheet.DataSource = null;
            DataTable mergeas = new DataTable();

            foreach (DataGridViewRow dr in gvhit.Rows)
            {

                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    //Int32 hitid = Convert.ToInt32(dm.Rows[j]["hitid"].ToString());
                    Int32 hitid = Convert.ToInt32(dr.Cells["hitid"].Value.ToString());

                    sizemain = bal.IU_fabricdetails3("GETPODETAILSBYBOOKNO11", hitid);
                    mergeas.Merge(sizemain);
                }
            }
            gvsizebreakdownsheet.DataSource = mergeas;
            mergeas1 = mergeas;
            Common.gridcolor1(gvsizebreakdownsheet);

        }

        private void button7_Click(object sender, EventArgs e)
        {
            bind_shaderef();
            bind_color();
        }

        private void btngeneratelpo_Click(object sender, EventArgs e)
        {
            sample.trimspurchasenogenerated p = new trimspurchasenogenerated();

            p.Show();

        }

        private void txtpurqty_TextChanged(object sender, EventArgs e)
        {
            txtmoq.Text = txtpurqty.Text;
        }

        private void txtmoq_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvsizebreakdownsheet_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 2).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvsizebreakdownsheet.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }
        private void CopyToClipboard1()
        {
            //Copy to clipboard
            DataObject dataObj = gvupdatetrims.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue1()
        {
            //Show Error if no cell is selected
            if (gvupdatetrims.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvupdatetrims);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvupdatetrims.Columns.Count - 1 && iRowIndex <= gvupdatetrims.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvupdatetrims[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];

                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey];
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }
        }
        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvsizebreakdownsheet.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvsizebreakdownsheet);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvsizebreakdownsheet.Columns.Count - 1 && iRowIndex <= gvsizebreakdownsheet.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvsizebreakdownsheet[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];

                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey];
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }
        }

        private DataGridViewCell GetStartCell1(DataGridView dgView)
        {
            //get the smallest row,column index
            if (dgView.SelectedCells.Count == 0)
                return null;

            int rowIndex = dgView.Rows.Count - 1;
            int colIndex = dgView.Columns.Count - 1;

            foreach (DataGridViewCell dgvCell in dgView.SelectedCells)
            {
                if (dgvCell.RowIndex < rowIndex)
                    rowIndex = dgvCell.RowIndex;
                if (dgvCell.ColumnIndex < colIndex)
                    colIndex = dgvCell.ColumnIndex;

            }

            return dgView[colIndex, rowIndex];
        }
        private DataGridViewCell GetStartCell(DataGridView dgView)
        {
            //get the smallest row,column index
            if (dgView.SelectedCells.Count == 0)
                return null;

            int rowIndex = dgView.Rows.Count - 1;
            int colIndex = dgView.Columns.Count - 1;

            foreach (DataGridViewCell dgvCell in dgView.SelectedCells)
            {
                if (dgvCell.RowIndex < rowIndex)
                    rowIndex = dgvCell.RowIndex;
                if (dgvCell.ColumnIndex < colIndex)
                    colIndex = dgvCell.ColumnIndex;

            }

            return dgView[colIndex, rowIndex];
        }
        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard();

            //Clear selected cells
            foreach (DataGridViewCell dgvCell in gvsizebreakdownsheet.SelectedCells)
                dgvCell.Value = string.Empty;
        }
        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard();

        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PasteClipboardValue();
        }

        private Dictionary<int, Dictionary<int, string>> ClipBoardValues(string clipboardValue)
        {
            Dictionary<int, Dictionary<int, string>> copyValues = new Dictionary<int, Dictionary<int, string>>();

            String[] lines = clipboardValue.Split('\n');

            for (int i = 0; i <= lines.Length - 1; i++)
            {
                copyValues[i] = new Dictionary<int, string>();
                String[] lineContent = lines[i].Split('\t');

                //if an empty cell value copied, then set the dictionay with an empty string
                //else Set value to dictionary
                if (lineContent.Length == 0)
                    copyValues[i][0] = string.Empty;
                else
                {
                    for (int j = 0; j <= lineContent.Length - 1; j++)
                        copyValues[i][j] = lineContent[j];
                }
            }
            return copyValues;
        }


        private void gvsizebreakdownsheet_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard();
                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue();
                            break;

                        case System.Windows.Forms.Keys.E:
                            ADDCOLUMNS();
                            button6.PerformClick();
                            break;

                        case System.Windows.Forms.Keys.D:
                            deletedrowsselected();
                            button6.PerformClick();
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void copybomitemid()
        {
            erpdbDataContext context = new erpdbDataContext();
            foreach (DataGridViewRow dm in gvorderlist.Rows)
            {
                //txtttqty.Text = dm.Cells["orderqty"].Value.ToString(); //sizemain.Rows[k]["orderqty"].ToString();
                if (Convert.ToBoolean(dm.Cells[0].Value) == true)
                {

                    var getstyleitemdetailsbyid = (from x in context.styleorderitemdetails
                                                   where x.styleorderitemid == Convert.ToInt32(dm.Cells["styleorderitemid"].Value)
                                                   select x).ToList();
                    if (getstyleitemdetailsbyid.Count() > 0)
                    {


                        DataTable getbomitemid = new DataTable();
                        BAL_booking bal = new BAL_booking();

                        getbomitemid = bal.getbomitemdetailsbybomitemid("getbomitemdetailsbybomitemid", Convert.ToInt32(txtbomitemid.Text));

                        if (getbomitemid.Rows.Count > 0)
                        {
                            decimal _convervalue = decimal.Zero;

                            if (getbomitemid.Rows[0]["currencynam"].ToString().ToUpper() == "AED")
                            {
                                _convervalue = Convert.ToDecimal(getbomitemid.Rows[0]["trimsunitprice"].ToString()) * Convert.ToDecimal(3.675);
                            }
                            else
                            {
                                _convervalue = Common.Get_currencyconversion(getbomitemid.Rows[0]["currencynam"].ToString().ToUpper());
                                _convervalue = Convert.ToDecimal(getbomitemid.Rows[0]["trimsunitprice"].ToString()) * _convervalue;
                            }

                            decimal _finalpurchqty = Calculate_totalqty_copy(Convert.ToInt32(getstyleitemdetailsbyid[0].orderqty), getbomitemid.Rows[0]["unitinqty"].ToString(), getbomitemid.Rows[0]["count"].ToString(), Convert.ToDecimal(getbomitemid.Rows[0]["consuption"].ToString()), Convert.ToDecimal(getbomitemid.Rows[0]["excess"].ToString()));
                            string _size = string.Empty;

                            string _STATUS = "";

                            _STATUS = "PENDING";
                            App_Code.createbomdetail c1 = new garment_erp2.App_Code.createbomdetail()
                            {
                                composition = getbomitemid.Rows[0]["composition"].ToString().ToUpper(),
                                itemreferencename = getbomitemid.Rows[0]["itemreferencename"].ToString().ToUpper(),
                                gender = getbomitemid.Rows[0]["gender"].ToString().ToUpper(),
                                currencynam = getbomitemid.Rows[0]["currencynam"].ToString().ToUpper(),
                                styleorderid = Convert.ToInt32(ddlbookno.Text.ToString()),
                                trimssubcategoryid = Convert.ToInt32(getbomitemid.Rows[0]["trimssubcategoryid"].ToString().ToUpper()),
                                styleorderitemid = Convert.ToInt32(getstyleitemdetailsbyid[0].styleorderitemid),
                                buyercolorref = getstyleitemdetailsbyid[0].buyercolorref,
                                color = getstyleitemdetailsbyid[0].color,
                                count = getbomitemid.Rows[0]["count"].ToString().ToUpper(),
                                consuption = Convert.ToString(getbomitemid.Rows[0]["consuption"].ToString().ToUpper()),
                                date = DateTime.Now.ToString("dd/MMM/yyyy"),
                                //etfno = txtetfcreatebom.Text,
                                excess = Convert.ToString(getbomitemid.Rows[0]["excess"].ToString().ToUpper()),
                                lpono = null,
                                grvno = "0",
                                barcode = null,
                                username = Common.username1,
                                vesselselingdate = null,
                                reserveqty = 0,
                                reserveid = 0,
                                orderqty = Convert.ToInt32(getstyleitemdetailsbyid[0].orderqty),
                                regid = Common.UserID,
                                remark = "",
                                shadereference = getbomitemid.Rows[0]["shadereference"].ToString().ToUpper(),
                                size = getbomitemid.Rows[0]["size"].ToString().ToUpper(),
                                status = _STATUS,
                                sizeqty = 0,
                                totalqty = Convert.ToDecimal(_finalpurchqty),
                                trimsunitprice = Convert.ToDecimal(getbomitemid.Rows[0]["trimsunitprice"].ToString().ToUpper()),
                                //reserveqty = Convert.ToInt32(txtreserveqtytrims.Text),
                                totaltrimsamt = Convert.ToDecimal(getbomitemid.Rows[0]["trimsunitprice"].ToString().ToUpper()) * Convert.ToDecimal(_finalpurchqty),
                                unitinqty = getbomitemid.Rows[0]["unitinqty"].ToString().ToUpper(),
                                totalaed = (Convert.ToDecimal(_convervalue) * Convert.ToDecimal(_finalpurchqty)),

                            };
                            context.createbomdetails.InsertOnSubmit(c1);
                            context.SubmitChanges();

                        }
                    }
                }

            }
            MessageBox.Show("DATA ENTERED SUCCESSFULL");
            //Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
            bind_bomlistbypending();
            clear_trimspanel();

        }
        private void deletedrowsselected()
        {
            if (this.gvsizebreakdownsheet.SelectedRows.Count > 0)
            {
                gvsizebreakdownsheet.Rows.RemoveAt(this.gvsizebreakdownsheet.SelectedRows[0].Index);
            }
        }

        private void ADDCOLUMNS()
        {
            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn col4 = new DataGridViewTextBoxColumn();

            col1.HeaderText = "PurchaseQty";
            col2.HeaderText = "BARCODE";
            col3.HeaderText = "SHADEREF";
            col4.HeaderText = "EXTRASIZE";

            gvsizebreakdownsheet.Columns.Clear();
            gvsizebreakdownsheet.Columns.AddRange(new DataGridViewColumn[] { col1, col2, col3, col4 });

        }

        private void lstpolist_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstpolist_ItemCheck(object sender, ItemCheckEventArgs e)
        {

        }

        private void lstpolist_ItemChecked(object sender, ItemCheckedEventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            DataTable dm = new DataTable();
            DataTable sizemain = new DataTable();
            sizemain = null;
            BAL_booking bal = new BAL_booking();
            gvsizebreakdownsheet.DataSource = null;
            DataTable mergeas = new DataTable();

            foreach (DataGridViewRow dr in gvhit.Rows)
            {

                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    //Int32 hitid = Convert.ToInt32(dm.Rows[j]["hitid"].ToString());
                    Int32 hitid = Convert.ToInt32(dr.Cells["hitid"].Value.ToString());

                    sizemain = bal.IU_fabricdetails3("GETPODETAILSBYBOOKNO11", hitid);
                    mergeas.Merge(sizemain);
                }
            }
            gvsizebreakdownsheet.DataSource = mergeas;
            mergeas1 = mergeas;
            //gvsizebreakdownsheet.Columns["EXTRASIZE"].Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void gvorderlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvorderlist.IsCurrentCellDirty)
            {
                gvorderlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

        }

        private void ddlbookno_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (ddlbookno.Text != "")
                {
                    bind_createbomlist();
                    sizemain = null;
                    if (chksizetable.Checked == true)
                    {
                        pnlmain.Visible = false;
                        pnlsizebreakdown.Visible = true;
                        //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                        //var getpodetails = (from x in context.hitwisesizechartdetails
                        //                    join x2 in context.generatepos
                        //                    on x.pono equals x2.pono
                        //                    where x2.bookno == ddlbookno.Text.ToString()
                        //                    select new
                        //                    {
                        //                        x.size,
                        //                        x.orderqty,
                        //                        x.cutqty,
                        //                        x.pono,
                        //                        x2.bookno,
                        //                        x2.garmentdeleverdate,
                        //                    }).ToList();


                        DataTable dm = new DataTable();
                        BAL_booking bal = new BAL_booking();
                        dm = bal.IU_fabricdetails_hit("GETPODETAILSBYBOOKNO", (ddlbookno.Text), Common.UserID);
                        gvhit.DataSource = dm;

                        gvhit.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                        gvhit.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                        gvhit.AllowUserToOrderColumns = true;


                        gvhit.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                        gvhit.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


                        gvhit.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                        gvhit.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                        gvhit.RowHeadersDefaultCellStyle.BackColor = Color.Black;

                        this.gvhit.GridColor = Color.Black;
                        this.gvhit.BorderStyle = BorderStyle.FixedSingle;
                        this.gvhit.CellBorderStyle =
                            DataGridViewCellBorderStyle.Single;
                        this.gvhit.RowHeadersBorderStyle =
                            DataGridViewHeaderBorderStyle.Single;
                        this.gvhit.ColumnHeadersBorderStyle =
                            DataGridViewHeaderBorderStyle.Single;


                        //sample.TRIMSORDERSIZEWISE s = new TRIMSORDERSIZEWISE();
                        //s.bookno = Convert.ToInt32(ddlbookno.Text);
                        //s.Show();
                    }
                    else if (chksizetable.Checked == false)
                    {
                        pnlsizebreakdown.Visible = false;
                        pnlmain.Visible = true;
                    }
                    //bind_bomlistbypending_FABRIC();
                }
            }
        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {

        }

        private void gvorderlist_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void txtpurqty_TextChanged_1(object sender, EventArgs e)
        {
            txtmoq.Text = txtpurqty.Text;
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }
        private void VIEWCOMMENTLIST(int p)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            List<string> ls = new List<string>();
            txtcomment.Text = "";
            var getcomment = (from x in context.trimscommentdetails
                              where x.lpono == p
                              orderby x.trimsid descending
                              select x).ToList();
            if (getcomment.Count() > 0)
            {
                for (int j = 0; j < getcomment.Count(); j++)
                {

                    _commentlist = "**************************************\n";
                    _commentlist += getcomment[j].comment;
                    _commentlist += "\n*************************************";
                    ls.Add(_commentlist);
                }
            }
            for (int j1 = 0; j1 < ls.Count(); j1++)
            {

                txtcomment.Text += ls[j1].ToString();
            }
        }
        private void button20_Click(object sender, EventArgs e)
        {
            bind_trims_LIST1();

        }

        private void button8_Click(object sender, EventArgs e)
        {
            Int32 _Oqty = 0;

            foreach (DataGridViewRow rw in gvtrims.Rows)
            {
                //_Oqty = _Oqty + Convert.ToInt32(rw.Cells.Rows[j]["orderqty"].ToString());
                rw.Cells[0].Value = true;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddldate_CloseUp(object sender, EventArgs e)
        {
            if (chklpolist.Checked == true)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                gvtrims.DataSource = null;
                dt = bal.IU_fabricdetails_hit("bindtrims_pending_all1_bom_closed1", Convert.ToDateTime(ddldate.Text).ToString("dd/MMM/yyyy"), Convert.ToInt32(Common.UserID));
                if (dt.Rows.Count > 0)
                {
                    gvtrims.DataSource = dt;
                    Common.gridcolor1(gvtrims);
                }

            }
            else
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                gvtrims.DataSource = null;
                dt = bal.IU_fabricdetails_hit("bindtrims_pending_all1_bom_closed", Convert.ToDateTime(ddldate.Text).ToString("dd/MMM/yyyy"), Convert.ToInt32(Common.UserID));
                if (dt.Rows.Count > 0)
                {
                    gvtrims.DataSource = dt;
                    Common.gridcolor1(gvtrims);
                }

            }
        }

        private void ddldate_ValueChanged(object sender, EventArgs e)
        {
            if (chklpolist.Checked == true)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                gvtrims.DataSource = null;
                dt = bal.IU_fabricdetails_hit("bindtrims_pending_all1_bom_closed1", Convert.ToDateTime(ddldate.Text).ToString("dd/MMM/yyyy"), Convert.ToInt32(Common.UserID));
                if (dt.Rows.Count > 0)
                {
                    gvtrims.DataSource = dt;
                    Common.gridcolor1(gvtrims);
                }

            }
            else
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                gvtrims.DataSource = null;
                dt = bal.IU_fabricdetails_hit("bindtrims_pending_all1_bom_closed", Convert.ToDateTime(ddldate.Text).ToString("dd/MMM/yyyy"), Convert.ToInt32(Common.UserID));
                if (dt.Rows.Count > 0)
                {
                    gvtrims.DataSource = dt;
                    Common.gridcolor1(gvtrims);
                }

            }
        }

        private void gvtrims_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void bind_supplier()
        {
            erpdbDataContext context = new erpdbDataContext();
            var trimssupplier = (from x in context.trimssupplierdetails
                                 orderby x.suppliername ascending
                                 select new
                                 {
                                     x.suppliername,
                                     x.supplierid,
                                 }).ToList();
            if (trimssupplier.Count() > 0)
            {

                ddlsuppliername.DataSource = trimssupplier;
                ddlsuppliername.DisplayMember = "suppliername";
                ddlsuppliername.ValueMember = "supplierid";

                ddlsuppliername2.DataSource = trimssupplier;
                ddlsuppliername2.DisplayMember = "suppliername";
                ddlsuppliername2.ValueMember = "supplierid";

            }

        }
        private void bind_priceoption()
        {
            erpdbDataContext context = new erpdbDataContext();
            var all = (from x in context.priceoptions
                       select new
                       {
                           x.priceoption1,

                       }).Distinct().ToList();
            ddlpriceoption.DataSource = all;
            ddlpriceoption.DisplayMember = "priceoption1";
            ddlpriceoption.ValueMember = "priceoption1";

            ddlpriceoption2.DataSource = all;
            ddlpriceoption2.DisplayMember = "priceoption1";
            ddlpriceoption2.ValueMember = "priceoption1";

        }
        private void BIND_PORTOFDISCHARGE()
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

            ddlportofdischarge2.DataSource = all;
            ddlportofdischarge2.DisplayMember = "portofdischarge";
            ddlportofdischarge2.ValueMember = "portofdischarge";

        }
        private void trimsorderlist_Load(object sender, EventArgs e)
        {

            //bind_itemname();
            bind_supplier();
            bind_priceoption();
            BIND_PORTOFDISCHARGE();
            bind_trimspending();
        }

        private void bind_trimspending()
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = bal.IU_fabricdetails3("bindtrims_pending_all1", Common.UserID);
            gvtrims.DataSource = null;
            if (dt.Rows.Count > 0)
            {
                gvtrims.DataSource = dt;
                gvtrims.Columns["bomitemid"].Visible = false;
                Common.gridcolor1(gvtrims);

            }
        }
        private void btnsearch_Click(object sender, EventArgs e)
        {
            //GENERATE TRIMS LPO NUMBER
        }
        private void btnlpono_Click(object sender, EventArgs e)
        {
            sample.trimspurchasenogenerated t = new trimspurchasenogenerated();
            t.StartPosition = FormStartPosition.CenterScreen;
            t.Show();
        }
        private void txtSupplierName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSupplierName_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                gvtrims.DataSource = null;
                dt = bal.IU_fabricdetails3("purchaseorderbyid", Convert.ToInt32(txtSupplierName.Text));
                if (dt.Rows.Count > 0)
                {
                    gvtrims.DataSource = dt;
                    Common.gridcolor1(gvtrims);

                }
            }
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private bool Validation_BOMLOCK()
        {
            bool flag = false;

            try
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.SUMMARYREPORT_commonstock("BOMCHECKPOINT", Convert.ToInt32(ddlbookno.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("SELECTED " + ddlbookno.Text + " Booking Number Is Locked - Plz Contact TO - AUTHORIZED PERSON ! "); ddlbookno.Focus();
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

        private bool Validation_PurchaseOrder_Trims()
        {
            bool flag = false;

            try
            {

                if (ddlsuppliername.Text.ToString().Trim() == "" || ddlsuppliername.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Suppliername!"); ddlsuppliername.Focus();
                }
                else if (ddlportofdischarge.Text.ToString().Trim() == "" || ddlportofdischarge.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Portofdischarge!"); ddlportofdischarge.Focus();
                }
                else if (ddlpriceoption.Text.ToString().Trim() == "" || ddlpriceoption.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PriceOption!"); ddlpriceoption.Focus();
                }
                else if (ddlshipby.Text.ToString().Trim() == "" || ddlshipby.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ShipBy!"); ddlshipby.Focus();
                }
                else if (txtremark.Text.ToString().Trim() == "" || txtremark.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Blank Remark can not be entered.", "Blank Remark Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtremark.Focus();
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

        private void btnsearch_Click_1(object sender, EventArgs e)
        {
            //generate lpono 
            erpdbDataContext context = new erpdbDataContext();

            string _stockstatus = "";
            string _etadate = string.Empty;

            if (radioButton1.Checked == true) { _stockstatus = radioButton1.Text; }
            else if (radioButton2.Checked == true) { _stockstatus = radioButton2.Text; }
            else if (radioButton3.Checked == true) { _stockstatus = radioButton3.Text; }
            string _DELEVERDATE = "";
            if (Validation_PurchaseOrder_Trims().Equals(true))
            {
                int i = 1;
                foreach (DataGridViewRow rw in gvtrims.Rows)
                {
                    if (rw.Cells[0].Value != null)
                    {
                        i++;
                    }
                }
                if (i > 1)
                {

                    var getsupplierdetails = (from x in context.trimssupplierdetails
                                              where x.suppliername == ddlsuppliername.Text.Trim()
                                              select new
                                              {
                                                  x.type,
                                                  x.suppliername
                                              }).ToList();
                    if (getsupplierdetails.Count() > 0)
                    {
                        if (getsupplierdetails[0].type == "LOCAL")
                        {
                            _DELEVERDATE = Convert.ToString(DateTime.Now.AddDays(10).ToString("dd/MMM/yyyy"));
                            _etadate = Convert.ToString(DateTime.Now.AddDays(10).ToString("dd/MMM/yyyy"));

                        }
                        else
                        {
                            _DELEVERDATE = Convert.ToString(DateTime.Now.AddDays(30).ToString("dd/MMM/yyyy"));
                            _etadate = Convert.ToString(DateTime.Now.AddDays(60).ToString("dd/MMM/yyyy"));
                        }

                    }
                    trimsorderdetail o = new trimsorderdetail()
                    {
                        bookno = (txtSupplierName.Text),
                        trimscuttofdate = _DELEVERDATE, //Convert.ToDateTime(ddldeleverdate.Text).ToString("dd/MMM/yyyy"), // Convert.ToString(Convert.ToDateTime(getdate[0].garmentdeleverydate).AddDays(-30).ToString("dd/MMM/yyyy")),
                        pireferenceno = "NULL",

                        portofdischarge = ddlportofdischarge.Text,
                        shipmode = ddlshipby.Text,
                        supplierid = Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()),
                        priceoption = ddlpriceoption.Text,
                        date = DateTime.Now.ToString("dd/MMM/yyyy"),
                        isactive = true,
                        stockstatus = _stockstatus.ToUpper(),
                        pidate = "",
                        pino = "",
                        status = "UNAPPROVED",
                        remark = txtremark.Text.ToUpper(),
                        regid = Common.UserID,
                        ETAdate = _etadate.ToUpper(),
                         
                    };
                    context.trimsorderdetails.InsertOnSubmit(o);
                    context.SubmitChanges();
                    if (o.lpono > 0)
                    {
                        foreach (DataGridViewRow rw in gvtrims.Rows)
                        {
                            if (rw.Cells[0].Value != null)
                            {
                                Int32 _bomitemid = Convert.ToInt32(rw.Cells["bomitemid"].Value.ToString());
                                var updatelpo = (from x in context.createbomdetails
                                                 where x.bomitemid == _bomitemid
                                                 select x).ToList();
                                if (updatelpo.Count() > 0)
                                {

                                    foreach (createbomdetail c in updatelpo)
                                    {
                                        c.lpodate = null;
                                        c.lpono = o.lpono.ToString();
                                        c.trimsdeleverdate = _DELEVERDATE.ToString();
                                        c.ETAdate = Convert.ToDateTime(_etadate);
                                        c.status = "UNAPPROVED";
                                        c.stockstatus = _stockstatus.ToUpper();
                                        context.SubmitChanges();
                                    }

                                }
                            }
                        }
                    }
                    MessageBox.Show(o.lpono + "  LPO GENERATED");
                    clear();
                    bind_trimspending();
                }
                else
                {
                    MessageBox.Show("PLEASE SELECT BOM LIST ITEM ");

                }
            }
        }

        private void clear()
        {
            txtremark.Text = "";
            ddlportofdischarge.SelectedIndex = 0;
            ddlpriceoption.SelectedIndex = 0;
            ddlshipby.SelectedIndex = 0;
            ddlsuppliername.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void gvtrims_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvtrims.DataSource = null;
            dt = bal.IU_fabricdetails_hit("bindtrims_pending_all1_bom", comboBox1.Text, Convert.ToInt32(Common.UserID));
            if (dt.Rows.Count > 0)
            {
                gvtrims.DataSource = dt;
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }


        private void CHKUPDATE_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKUPDATE.Checked == true)
            {
                txtupdatelpono.Text = ""; txtupdatelpono.Focus();
                btnupdatelpono.Visible = true; txtupdatelpono.Visible = true;
            }
            else if (CHKUPDATE.Checked == false)
            {

                txtupdatelpono.Text = ""; txtupdatelpono.Focus();
                btnupdatelpono.Visible = false; txtupdatelpono.Visible = false;
            }

        }

        private void btnupdatelpono_Click(object sender, EventArgs e)
        {
            //update lpono
            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_bomlist("GETLPOSTATUSTRIMS", Convert.ToInt32(txtupdatelpono.Text));
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("DEAR " + Common.Username1 + ", PURCHASE NO # " + txtupdatelpono.Text + " ALREADY APPROVED , You Can't Update Details, KINDLY CONTACT WITH MR. IRFAN ", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtupdatelpono.Focus();

            }
            else
            {
                int i = 1;
                foreach (DataGridViewRow rw in gvtrims.Rows)
                {
                    if (rw.Cells[0].Value != null)
                    {
                        i++;
                    }
                }
                if (i > 1)
                {

                    foreach (DataGridViewRow rw in gvtrims.Rows)
                    {
                        if (rw.Cells[0].Value != null)
                        {
                            Int32 _bomitemid = Convert.ToInt32(rw.Cells["bomitemid"].Value.ToString());
                            var updatelpo = (from x in context.createbomdetails
                                             where x.bomitemid == _bomitemid
                                             select x).ToList();
                            if (updatelpo.Count() > 0)
                            {

                                foreach (createbomdetail c in updatelpo)
                                {
                                    c.lpodate = null;
                                    c.lpono = txtupdatelpono.Text;
                                    c.status = "UNAPPROVED";
                                    context.SubmitChanges();
                                }
                            }
                        }
                    }
                    clear();
                    bind_trimspending();
                }
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            //erpdbDataContext context = new erpdbDataContext();
            //foreach (DataGridViewRow dr1 in gvtrims.Rows)
            //{
            //    if (dr1.Cells[0].Value != null)
            //    {
            //        Int32 _bomitemid = Convert.ToInt32(dr1.Cells["bomitemid"].Value.ToString());
            //        var chkstatus = (from x in context.createbomdetails
            //                         where x.bomitemid == _bomitemid
            //                         select new
            //                         {
            //                             x.status
            //                         }).ToList();

            //        if (chkstatus.Count() > 0)
            //        {


            //            try
            //            {
            //                if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO RESERVE QTY FROM STOCK ?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            //                {
            //                    int i = 0;
            //                    foreach (DataGridViewRow dr in gvtrims.Rows)
            //                    {
            //                        if (dr.Cells[0].Value != null)
            //                        {
            //                            i++;
            //                        }
            //                    }
            //                    if (i > 0)
            //                    {
            //                        int[] OrderIdList = new int[i];
            //                        int j = 0;
            //                        foreach (DataGridViewRow dr in gvtrims.Rows)
            //                        {
            //                            if (dr.Cells[0].Value != null)
            //                            {
            //                                OrderIdList[j] = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
            //                                j++;
            //                            }
            //                        }
            //                        if (j > 0)
            //                        {
            //                            sample.trimsreservefromstock p = new trimsreservefromstock();

            //                            //p.mode = "Insert";
            //                            p.OrderIdList = OrderIdList;
            //                            p.Show();
            //                        }
            //                        else
            //                        {
            //                            MessageBox.Show("No record selected!", "Error");

            //                        }
            //                    }
            //                    //Clear_Grid_Check();
            //                }
            //            }
            //            catch (Exception ex)
            //            {
            //                //Clear_Grid_Check();
            //                MessageBox.Show(ex.Message, "Error");
            //            }
            //        }
            //        else
            //        {
            //            MessageBox.Show("PLEASE CHECK STATUS!", "Error");
            //            //Clear_Grid_Check();
            //        }
            //    }
            //}

            erpdbDataContext context = new erpdbDataContext();
            foreach (DataGridViewRow dr1 in gvtrims.Rows)
            {
                if (dr1.Cells[0].Value != null)
                {
                    Int32 _bomitemid = Convert.ToInt32(dr1.Cells["bomitemid"].Value.ToString());
                    Int32 _ITEMID = Convert.ToInt32(dr1.Cells["ITEMID"].Value.ToString());


                    try
                    {
                        if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO RESERVE QTY FROM STOCK ?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                        {
                            int i = 0;
                            foreach (DataGridViewRow dr in gvtrims.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    i++;
                                }
                            }
                            if (i > 1)
                            {
                                MessageBox.Show("PLEASE SELECT ANY ONE RECORD"); break;
                            }
                            if (i > 0)
                            {
                                int[] OrderIdList = new int[i];
                                int j = 0;
                                foreach (DataGridViewRow dr in gvtrims.Rows)
                                {
                                    if (dr.Cells[0].Value != null)
                                    {
                                        OrderIdList[j] = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                        j++;
                                    }
                                }
                                if (j > 0)
                                {
                                    BAL_booking bal = new BAL_booking();
                                    DataTable dtC = new DataTable(); dtC = null;
                                    dtC = bal.getbookinglistbyid("GETSTOCKLIBYITEMID", Convert.ToInt32(_ITEMID));
                                    if (dtC.Rows.Count > 0)
                                    {
                                        sample.trimsreservefromstock p = new trimsreservefromstock();

                                        //p.mode = "Insert";
                                        p.OrderIdList = OrderIdList;
                                        p.Show();
                                    }
                                    else
                                    {
                                        MessageBox.Show("ITEM DETAILS NOT FOUND "); break;
                                    }

                                }
                                else
                                {
                                    MessageBox.Show("No record selected!", "Error");

                                }
                            }
                            //Clear_Grid_Check();
                        }
                    }
                    catch (Exception ex)
                    {
                        //Clear_Grid_Check();
                        MessageBox.Show(ex.Message, "Error");
                    }

                }
            }
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvtrims.DataSource = null;
            dt = bal.IU_fabricdetails_hit("bindtrims_pending_all1_bom", comboBox1.Text, Convert.ToInt32(Common.UserID));
            if (dt.Rows.Count > 0)
            {
                gvtrims.DataSource = dt;
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //UPDATE 
            foreach (DataGridViewRow rw in gvupdatetrims.Rows)
            {
                this.Text = "PLEASE WAIT....... WHILE UPDATING.";
                this.Enabled = false;
                gvupdatetrims.Enabled = false;


                Int32 _bomitemid = Convert.ToInt32(rw.Cells["bomitemid"].Value.ToString());

                //decimal _ttqty1 = decimal.Zero;
                //_ttqty1 = Calculate_totalqty1_totalrequiredqty(Convert.ToDecimal(rw.Cells["consuption"].Value.ToString().Trim()), Convert.ToDecimal(rw.Cells["excess"].Value.ToString().Trim()), Convert.ToInt32(rw.Cells["orderqty"].Value));


                var updatelpo = (from x in context.createbomdetails
                                 where x.bomitemid == _bomitemid
                                 select x).ToList();
                if (updatelpo.Count() > 0)
                {
                    //Calculate_totalqty(Convert.ToInt32(rw.Cells["orderqty"].Value), Convert.ToDecimal(rw.Cells["consuption"].Value), Convert.ToDecimal(rw.Cells["consuption"].Value));

                    decimal _convervalue1 = decimal.Zero;
                    decimal totalaed = decimal.Zero;


                    foreach (App_Code.createbomdetail c in updatelpo)
                    {

                        _convervalue1 = Common.Get_currencyconversion(rw.Cells["currencynam"].Value.ToString());
                        _convervalue1 = Convert.ToDecimal(rw.Cells["trimsunitprice"].Value.ToString()) * _convervalue1;

                        c.barcode = rw.Cells["barcode"].Value.ToString().Trim();
                        c.color = rw.Cells["ITEM COLOR"].Value.ToString().Trim();
                        c.composition = rw.Cells["composition"].Value.ToString().Trim();
                        c.currencynam = rw.Cells["currencynam"].Value.ToString().Trim();
                        //c.extrasize = rw.Cells["extrasize"].Value.ToString();
                        c.gender = rw.Cells["gender"].Value.ToString().Trim();
                        c.excess = rw.Cells["excess"].Value.ToString().Trim();
                        //c.sizeqty = Convert.ToInt32(rw.Cells["sizeqty"].Value.ToString().Trim());

                        c.itemreferencename = rw.Cells["itemreferencename"].Value.ToString().Trim();
                        c.shadereference = rw.Cells["shadereference"].Value.ToString().Trim().ToUpper();
                        c.consuption = rw.Cells["consuption"].Value.ToString().Trim();
                        c.size = rw.Cells["size"].Value.ToString().Trim();
                        c.count = rw.Cells["count"].Value.ToString().Trim();
                        c.totalqty = Convert.ToDecimal(rw.Cells["totalqty"].Value.ToString().Trim());
                        c.trimsunitprice = Convert.ToDecimal(rw.Cells["trimsunitprice"].Value.ToString().Trim());
                        c.unitinqty = rw.Cells["unitinqty"].Value.ToString().Trim();
                        c.totaltrimsamt = Convert.ToDecimal(rw.Cells["trimsunitprice"].Value.ToString().Trim()) * Convert.ToDecimal(rw.Cells["totalqty"].Value.ToString());
                        c.totalaed = (Convert.ToDecimal(_convervalue1) * Convert.ToDecimal(c.totaltrimsamt));
                        //c.totalrequiredqty = _ttqty1;
                        c.lastupdatedate = DateTime.Now.ToString();

                        context.SubmitChanges();

                    }


                }
                updatesupplierdetails(Convert.ToInt32(txttrimspurchaseno.Text));
            }
            gvupdatetrims.Enabled = true;
            this.Enabled = true;
            this.Text = "PURCHASE TRIMS UPDATE";
            MessageBox.Show("UPDATE DATA SUCCESSFULLY");
            button11.PerformClick();
        }

        private void updatesupplierdetails(int p)
        {
            string _stockstatus = "";
            if (radioButton1.Checked == true) { _stockstatus = radioButton1.Text; }
            else if (radioButton2.Checked == true) { _stockstatus = radioButton2.Text; }
            else if (radioButton3.Checked == true) { _stockstatus = radioButton3.Text; }


            var getsupplierdetails = (from x in context.trimsorderdetails
                                      where x.lpono == p
                                      select x).ToList();

            if (getsupplierdetails.Count() > 0)
            {
                foreach (trimsorderdetail tr in getsupplierdetails)
                {
                    tr.supplierid = Convert.ToInt32(ddlsuppliername2.SelectedValue.ToString());
                    tr.portofdischarge = ddlportofdischarge2.Text.Trim().ToUpper();
                    tr.priceoption = ddlpriceoption2.Text.Trim().ToUpper();
                    tr.remark = txtremark2.Text.ToUpper();
                    tr.shipmode = ddlshipby2.Text.Trim().ToUpper();
                    tr.trimscuttofdate = deleverydate1.Text.Trim().ToUpper();
                    tr.stockstatus = _stockstatus.ToUpper();

                    context.SubmitChanges();
                }
            }
        }
        private void button11_Click(object sender, EventArgs e)
        {
            bind_trimspending_update();
        }


        private void bind_trimspending_update()
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = bal.GETPACKINGLISTbyhitid("purchaseorderbyid11", Convert.ToInt32(txttrimspurchaseno.Text));

            gvupdatetrims.DataSource = null;
            if (dt.Rows.Count > 0)
            {
                string _stockstatus = "";
                if (dt.Rows[0]["stockstatus"].ToString() == "ONE TO ONE") { radioButton1.Checked = true; }
                else if (dt.Rows[0]["stockstatus"].ToString() == "PROGRAMME BOOKING") { radioButton2.Checked = true; }
                else if (dt.Rows[0]["stockstatus"].ToString() == "BUYER COST") { radioButton3.Checked = true; }


                gvupdatetrims.DataSource = dt;
                gvupdatetrims.Columns["bomitemid"].Visible = false;
                dtmain = dt;

                bind_supplier();
                ddlsuppliername2.Text = dt.Rows[0]["suppliername"].ToString();
                ddlshipby2.Text = dt.Rows[0]["shipmode"].ToString();
                bind_priceoption();
                ddlpriceoption2.Text = dt.Rows[0]["priceoption"].ToString();
                BIND_PORTOFDISCHARGE();
                ddlportofdischarge2.Text = dt.Rows[0]["portofdischarge"].ToString();
                txtremark2.Text = dt.Rows[0]["remark"].ToString();
                deleverydate1.Text = dt.Rows[0]["trimscuttofdate"].ToString();

                Common.gridcolor1(gvupdatetrims);



            }
            else
            {
                MessageBox.Show("DEAR " + Common.Username1 + ", PURCHASE NO # " + txttrimspurchaseno.Text + " ALREADY APPROVED , You Can't Update Details, KINDLY CONTACT WITH AUTHORIZED PERSON", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                gvupdatetrims.DataSource = null;
                txttrimspurchaseno.Focus();
            }

        }

        private void txttrimspurchaseno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_trimspending_update();
            }
        }

        private void cutToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            CopyToClipboard();

            //Clear selected cells
            foreach (DataGridViewCell dgvCell in gvupdatetrims.SelectedCells)
                dgvCell.Value = string.Empty;

        }

        private void gvupdatetrims_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard1();
                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue1();
                            break;
                        case System.Windows.Forms.Keys.D:
                            deleteselectedrow();
                            break;
                        case System.Windows.Forms.Keys.S:
                            button10.PerformClick();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void deleteselectedrow()
        {
            erpdbDataContext context = new erpdbDataContext();
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want DELETE SELECTED ROW'S RECORD FROM BOM LIST. ?", "DELETE RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (gvupdatetrims.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvupdatetrims.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvupdatetrims.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(gvupdatetrims.Rows[selectedIndex].Cells["bomitemid"].Value.ToString());
                        //string sql = "DELETE FROM Table1 WHERE RowID = @RowID";
                        BAL_booking bal = new BAL_booking();
                        DataTable dt = new DataTable();
                        dt = bal.IU_fabricdetails3("deletefrombomlistbybomitemid", rowID);

                    }
                    MessageBox.Show("selected row deleted from bom list");
                    button11.PerformClick();
                }
            }
        }

        private void gvupdatetrims_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void gvupdatetrims_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //color

            DataGridViewRow tblrow = gvupdatetrims.Rows[e.RowIndex];
            tblrow.DefaultCellStyle.BackColor = Color.Red;
            tblrow.DefaultCellStyle.ForeColor = Color.Black;

        }

        private void button12_Click(object sender, EventArgs e)
        {
            bind_trimspending_list();
        }

        private void bind_trimspending_list()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            if (TXTLPOSEARCH.Text != "")
            {
                dt = bal.IU_fabricdetails3("purchaseorderbyid", Convert.ToInt32(TXTLPOSEARCH.Text));
                gvtrimslist.DataSource = null;
                if (dt.Rows.Count > 0)
                {
                    gvtrimslist.DataSource = dt;
                    gvtrimslist.Columns["bomitemid"].Visible = false;
                    dtmain = dt;

                    Common.gridcolor1(gvtrimslist);



                }
            }
            else
            {
                bind_trims_LIST();
            }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            //print 
            //          ITEM WISE TOTALQTY 
            //ITEM REF WISE TOTALQTY 
            //SIZE WISE TOTALQTY
            //COLOR WISE TOTALQTY
            //SHADE REFERENCE WISE TOTAL QTY 
            //SHADE REFERENCE AND COLOR WISE TOTAL QTY 
            //WASH CARE LABEL
            //SPLBARCODEWITHSTYLENAME
            //BARCODE WITH SIZE AND COLOR
            //FARAHONLYWASHCARELABEL
            //farahwashcarelabelwithoutbarcodewithshad.rpt (FARAHWASH CARE LABEL WITH SHAD WITH BARCODE)
            BAL_booking balcheck = new BAL_booking();
            DataTable dtcheck = new DataTable();
            dtcheck = balcheck.checklpoapprovedornot("checklpoapprovedornot", Convert.ToInt32(TXTLPOSEARCH.Text.Trim()));
            if (dtcheck.Rows.Count > 0)
            {
                MessageBox.Show("Dear " + Common.Username1 + " Without Purchase Order Approval  , Not Allowed To Take Print Out...?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
            else
            {
                if (CHKPOPRINT.Checked == false)
                {
                    Int32 _lpono = 0;
                    try
                    {
                        if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                        {
                            this.Text = this.Text + "     [Searching Please Wait...]    ";
                            this.Enabled = false;
                            System.Data.DataTable dtreport = new System.Data.DataTable();

                            BAL_booking bal = new BAL_booking();
                            DataTable dt = new DataTable();
                            Int32 i = 0;
                            //dtreport = dtmain;

                            Int32 _lpoitemid = 0;

                            foreach (DataGridViewRow dr in gvtrims.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    i = i + 1;
                                    _lpono = Convert.ToInt32(dr.Cells["lpono"].Value.ToString());
                                }

                            }
                            if (i > 1)
                            {
                                if (DialogResult.OK == MessageBox.Show("Select only one Purchase No ,to Print", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                                    foreach (DataGridViewRow dr in gvtrims.Rows)
                                    {
                                        if (dr.Cells[0].Value != null)
                                        {
                                            dr.Cells[0].Value = null;
                                        }
                                    }
                                this.Text = "FABRIC ORDER LIST";
                                this.Enabled = true;

                            }
                            else
                            {
                                this.Text = "TRIMS PURCHASE ORDER LIST";
                                this.Enabled = true;
                                _lpono = Convert.ToInt32(TXTLPOSEARCH.Text);
                                if (ddlprintoption.Text.Trim() == "ITEM REF WISE TOTALQTY")
                                {

                                    dtmain = bal.IU_fabricdetails("ITEMREFEWISETOTALQTY_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("itemrefereneandsizelandmarktotalqty", "", dtreport, "P");
                                        r.Show();
                                    }
                                }
                                else if (ddlprintoption.Text.Trim() == "FARAHWASH CARE LABEL WITH SHAD WITH BARCODE")
                                {

                                    dtmain = bal.IU_fabricdetails("FARAHWASHCARELABELWITHSHADANDWITHOUTBAROCDE", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("farahwashcarelabelwithoutbarcodewithshad", "", dtreport, "P");
                                        r.Show();
                                    }
                                }
                                else if (ddlprintoption.Text == "SIZE WISE TOTALQTY")
                                {

                                    dtmain = bal.IU_fabricdetails("sizewisewisetotalqty_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("sizewisetotalsummary", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "FARAHWASH CARE LABEL WITH SHAD")
                                {

                                    dtmain = bal.IU_fabricdetails("farahwashcarelabel_print1", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("SHADWTIHFARAHONLYWASHCARELABEL", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "FARAHWASH CARE LABEL WITH BARCODE")
                                {

                                    dtmain = bal.IU_fabricdetails("farahwashcarelabel_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("FARAHONLYWASHCARELABEL", "", dtreport, "P");
                                        r.Show();
                                    }
                                }
                                else if (ddlprintoption.Text == "COLOR WISE TOTALQTY")
                                {

                                    dtmain = bal.IU_fabricdetails("colorwisewisetotalqty_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("colorwisetotalsummary", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "SPLWASHCARELABLE")
                                {

                                    dtmain = bal.IU_fabricdetails("splashwashcarelabel_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("ICONICtrimswashcarelabe - Copy", "", dtreport, "L");
                                        //landmarkwashcarelabel.rpt ICONICtrimswashcarelabe
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "SPLWASHCARELABLE_NEW")
                                {

                                    dtmain = bal.IU_fabricdetails("splashwashcarelabel_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("landmarkwashcarelabel", "", dtreport, "P");
                                        //landmarkwashcarelabel.rpt ICONICtrimswashcarelabe
                                        r.Show();

                                    }
                                }

                                else if (ddlprintoption.Text == "SPLBARCODEWITHSTYLENAME")
                                {

                                    dtmain = bal.IU_fabricdetails("SPLBARCODEWITHSTYLENAME1", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("buyercodestylewiselandmarktotalqty1", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "SPLBARCODEWITHSTYLENAMEWITHOUTSIZE")
                                {

                                    dtmain = bal.IU_fabricdetails("SPLBARCODEWITHSTYLENAME11", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("buyercodestylewiselandmarktotalqty11", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                //SPLBARCODEWITHSTYLENAME
                                //SHADE REFERENCE AND COLOR WISE TOTAL QTY

                                else if (ddlprintoption.Text == "SHADE REFERENCE AND COLOR WISE TOTAL QTY ")
                                {

                                    dtmain = bal.IU_fabricdetails("shaderefwisetotalqty_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("Copy of shaderefitemrefereneandsizelandmarktotalqty", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "SHADEREFERENCEANDSTYLEWISEQTY")
                                {

                                    dtmain = bal.IU_fabricdetails("shaderefwisetotalqty_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("Copy (2) of shaderefitemrefereneandsizelandmarktotalqty", "", dtreport, "P");
                                        //r.View_Report_PONO("Copy of shaderefitemrefereneandsizelandmarktotalqty", "", dtreport, "P");
                                        //
                                        r.Show();

                                    }
                                }
                                //Copy (2) of shaderefitemrefereneandsizelandmarktotalqty.rpt
                                //barocdetotalqty1

                                else if (ddlprintoption.Text == "BARCODE WITH SIZE AND COLOR")
                                {

                                    dtmain = bal.IU_fabricdetails("barcodewithsizeandcolor_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("barocdetotalqty1", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "BARCODE WITH SIZE WITHOUT COLOR")
                                {

                                    dtmain = bal.IU_fabricdetails("barcodewithsizeandcolor_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("Copy of barocdetotalqty1", "", dtreport, "P");
                                        r.Show();

                                    }
                                }

                                else if (ddlprintoption.Text == "SPLASHBELT FORMAT")
                                {

                                    dtmain = bal.IU_bomlist2("SPLASHBELT", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("SPLASHBELTFORMAT", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                //
                                else if (ddlprintoption.Text == "ZIPPER FORMAT")
                                {

                                    dtmain = bal.IU_bomlist("ykkprint", Convert.ToInt32(_lpono.ToString()));
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("ykk", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "ZIPPER FORMAT_NEW")
                                {

                                    dtmain = bal.IU_bomlist("ykkprint", Convert.ToInt32(_lpono.ToString()));
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("Copy of ykk", "", dtreport, "P");
                                        r.Show();

                                    }
                                }

                                //WASH CARE LABEL 

                                else if (ddlprintoption.Text == "WASH CARE LABEL")
                                {
                                    //BARCODE WITH SIZE AND COLOR
                                    dtmain = bal.IU_fabricdetails("washcarelabel_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("FARAHONLYWASHCARELABEL", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "SHADE REFERENCE SIZE WISE TOTAL QTY ")
                                {

                                    dtmain = bal.IU_fabricdetails("shaderefsizewisetotalqty_print1", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("shaderefitemrefereneandsizelandmarktotalqty", "", dtreport, "P");
                                        r.Show();
                                    }
                                }
                                else if (ddlprintoption.Text == "THREAD FORMAT")
                                {
                                    dtmain = bal.IU_cuttingdept("THREADFORMAT", _lpono);
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("THREADFORMAT", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "AMERICAL ROW MATERIAL FORMATE")
                                {
                                    bal_add_accountinvoice BALAC = new bal_add_accountinvoice();

                                    dtmain = BALAC.AMERICALFORMATE("AMERICANFORMAT", _lpono);
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("AMERICANFORMAT", "", dtreport, "L");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "WITHOTHERCHARGES")
                                {
                                    bal_add_accountinvoice BALAC = new bal_add_accountinvoice();

                                    dtmain = BALAC.AMERICALFORMATE("AMERICANFORMAT", _lpono);
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("AMERICANFORMAT", "", dtreport, "L");
                                        r.Show();

                                    }
                                }

                                else if (ddlprintoption.Text == "ShadReferenceAndSizewiseTotalQty")
                                {
                                    bal_add_accountinvoice BALAC = new bal_add_accountinvoice();

                                    dtmain = BALAC.AMERICALFORMATE("shaderefsizewisetotalqty_print1", _lpono);
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        //r.View_Report_PONO("ShadReferenceAndSizewiseTotalQty", "", dtreport, "L");
                                        r.View_Report_PONO("Copy of shaderefitemrefereneandsizelandmarktotalqty", "", dtreport, "P"); 
                                        r.Show();

                                    }
                                }

                                else
                                {
                                    this.Text = "FABRIC ORDER LIST";
                                    this.Enabled = true;

                                    MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                }

                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        //Clear_Grid_Check();
                        MessageBox.Show(ex.Message, "Error");
                    }
                }
                else
                {
                    Int32 _lpono = 0;
                    try
                    {
                        if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                        {
                            this.Text = this.Text + "     [Searching Please Wait...]    ";
                            this.Enabled = false;
                            System.Data.DataTable dtreport = new System.Data.DataTable();

                            BAL_booking bal = new BAL_booking();
                            DataTable dt = new DataTable();
                            Int32 i = 0;
                            //dtreport = dtmain;

                            Int32 _lpoitemid = 0;

                            foreach (DataGridViewRow dr in gvtrims.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    i = i + 1;
                                    _lpono = Convert.ToInt32(dr.Cells["lpono"].Value.ToString());
                                }

                            }
                            if (i > 1)
                            {
                                if (DialogResult.OK == MessageBox.Show("Select only one Purchase No ,to Print", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                                    foreach (DataGridViewRow dr in gvtrims.Rows)
                                    {
                                        if (dr.Cells[0].Value != null)
                                        {
                                            dr.Cells[0].Value = null;
                                        }
                                    }
                                this.Text = "FABRIC ORDER LIST";
                                this.Enabled = true;

                            }
                            else
                            {
                                this.Text = "TRIMS PURCHASE ORDER LIST";
                                this.Enabled = true;
                                _lpono = Convert.ToInt32(TXTLPOSEARCH.Text);
                                if (ddlprintoption.Text.Trim() == "ITEM REF WISE TOTALQTY")
                                {

                                    dtmain = bal.trimsprint_pono("ITEMREFEWISETOTALQTY_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("itemrefereneandsizelandmarktotalqty", "", dtreport, "P");
                                        r.Show();
                                    }
                                }
                                else if (ddlprintoption.Text.Trim() == "FARAHWASH CARE LABEL WITH SHAD WITH BARCODE")
                                {

                                    dtmain = bal.trimsprint_pono("FARAHWASHCARELABELWITHSHADANDWITHOUTBAROCDE", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("farahwashcarelabelwithoutbarcodewithshad", "", dtreport, "P");
                                        r.Show();
                                    }
                                }
                                else if (ddlprintoption.Text == "SIZE WISE TOTALQTY")
                                {

                                    dtmain = bal.trimsprint_pono("sizewisewisetotalqty_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("sizewisetotalsummary", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "FARAHWASH CARE LABEL WITH SHAD")
                                {

                                    dtmain = bal.trimsprint_pono("farahwashcarelabel_print1", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("SHADWTIHFARAHONLYWASHCARELABEL", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "FARAHWASH CARE LABEL WITH BARCODE")
                                {

                                    dtmain = bal.trimsprint_pono("farahwashcarelabel_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("FARAHONLYWASHCARELABEL", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "COLOR WISE TOTALQTY")
                                {

                                    dtmain = bal.trimsprint_pono("colorwisewisetotalqty_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("colorwisetotalsummary", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "SPLWASHCARELABLE")
                                {

                                    dtmain = bal.trimsprint_pono("splashwashcarelabel_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("ICONICtrimswashcarelabe - Copy", "", dtreport, "L");
                                        //r.View_Report_PONO("ICONICtrimswashcarelabe", "", dtreport, "L");
                                        //landmarkwashcarelabel.rpt ICONICtrimswashcarelabe
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "SPLWASHCARELABLE_NEW")
                                {

                                    dtmain = bal.trimsprint_pono("splashwashcarelabel_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("landmarkwashcarelabel", "", dtreport, "P");
                                        //landmarkwashcarelabel.rpt ICONICtrimswashcarelabe
                                        r.Show();

                                    }
                                }

                                else if (ddlprintoption.Text == "SPLBARCODEWITHSTYLENAME")
                                {

                                    dtmain = bal.trimsprint_pono("SPLBARCODEWITHSTYLENAME1", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("buyercodestylewiselandmarktotalqty1", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "SPLBARCODEWITHSTYLENAMEWITHOUTSIZE")
                                {

                                    dtmain = bal.trimsprint_pono("SPLBARCODEWITHSTYLENAME11", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("buyercodestylewiselandmarktotalqty11", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                //SPLBARCODEWITHSTYLENAME
                                //SHADE REFERENCE AND COLOR WISE TOTAL QTY

                                else if (ddlprintoption.Text == "SHADE REFERENCE AND COLOR WISE TOTAL QTY ")
                                {

                                    dtmain = bal.trimsprint_pono("shaderefwisetotalqty_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("Copy of shaderefitemrefereneandsizelandmarktotalqty", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                //barocdetotalqty1

                                else if (ddlprintoption.Text == "BARCODE WITH SIZE AND COLOR")
                                {

                                    dtmain = bal.trimsprint_pono("barcodewithsizeandcolor_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("barocdetotalqty1", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "SPLASHBELT FORMAT")
                                {

                                    dtmain = bal.trimsprint_pono("SPLASHBELT", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("SPLASHBELTFORMAT", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                //
                                else if (ddlprintoption.Text == "ZIPPER FORMAT")
                                {

                                    dtmain = bal.trimsprint_pono("ykkprint", (_lpono.ToString()));
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("ykk", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "ZIPPER FORMAT_NEW")
                                {

                                    dtmain = bal.trimsprint_pono("ykkprint", (_lpono.ToString()));
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("Copy of ykk", "", dtreport, "P");
                                        r.Show();

                                    }
                                }

                                //WASH CARE LABEL 

                                else if (ddlprintoption.Text == "WASH CARE LABEL")
                                {
                                    //BARCODE WITH SIZE AND COLOR
                                    dtmain = bal.trimsprint_pono("washcarelabel_print", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("FARAHONLYWASHCARELABEL", "", dtreport, "P");
                                        r.Show();

                                    }
                                }
                                else if (ddlprintoption.Text == "SHADE REFERENCE SIZE WISE TOTAL QTY ")
                                {

                                    dtmain = bal.trimsprint_pono("shaderefsizewisetotalqty_print1", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("shaderefitemrefereneandsizelandmarktotalqty", "", dtreport, "P");
                                        r.Show();
                                    }
                                }
                                else if (ddlprintoption.Text == "THREAD FORMAT")
                                {
                                    dtmain = bal.trimsprint_pono("THREADFORMAT", _lpono.ToString());
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO("THREADFORMAT", "", dtreport, "P");
                                        r.Show();

                                    }
                                }

                                else if (ddlprintoption.Text == "WITHOTHERCHARGES")
                                {
                                    bal_add_accountinvoice BALAC = new bal_add_accountinvoice();

                                    dtmain = BALAC.AMERICALFORMATE("AMERICANFORMAT", _lpono);
                                    dtreport = dtmain;
                                    if (dtreport.Rows.Count > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report("AMERICANFORMAT", "", dtreport, "L");
                                        r.Show();

                                    }
                                }


                                else
                                {
                                    this.Text = "FABRIC ORDER LIST";
                                    this.Enabled = true;

                                    MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                }

                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        //Clear_Grid_Check();
                        MessageBox.Show(ex.Message, "Error");
                    }

                }
            }
        }

        private void TXTLPOSEARCH_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_trimspending_list();
            }
        }

        private void txtsearchlpogrv_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_trims_LIST1();
            }
        }

        private void bind_trims_LIST1()
        {
            BAL_booking bal = new BAL_booking();
            RS_N2W1 r = new RS_N2W1();

            gvtrimsgrvlist.DataSource = null;
            gvotherreference.DataSource = null;
            if (txtsearchlpogrv.Text != "" && txtsearchlpogrv.Text != null)
            {
                System.Data.DataTable dt = new System.Data.DataTable();
                System.Data.DataTable dtsum = new System.Data.DataTable();
                System.Data.DataTable dtother = new System.Data.DataTable();
                System.Data.DataTable dtothersum = new System.Data.DataTable();

                dtsum = null;
                dtothersum = null;
                gvotherreference1.DataSource = null;
                dt = bal.IU_fabricdetails3("purchaseorderbyid", Convert.ToInt32(txtsearchlpogrv.Text));
                dtsum = bal.GetPOSheet1("GETSUM", (txtsearchlpogrv.Text));
                dtother = bal.GetPOSheet1("getotherreferencepurchase", (txtsearchlpogrv.Text));
                dtothersum = bal.GetPOSheet1("getotherreferencepurchase_sum", (txtsearchlpogrv.Text));
                VIEWCOMMENTLIST(Convert.ToInt32(txtsearchlpogrv.Text));
                if (dt.Rows.Count > 0)
                {
                    gvtrimsgrvlist.DataSource = dt;
                    if (dt.Rows.Count > 0)
                    {
                        getsupplierdetails(dt.Rows[0]["suppliername"].ToString(), dt.Rows[0]["priceoption"].ToString(), dt.Rows[0]["portofdischarge"].ToString(), dt.Rows[0]["shipmode"].ToString(), dt.Rows[0]["stockstatus"].ToString(), dt.Rows[0]["status"].ToString(), dt.Rows[0]["username"].ToString(), dt.Rows[0]["COMMENT"].ToString());
                    }

                    if (dtsum.Rows.Count > 0)
                    {
                        txtTOrderqty1.Text = dtsum.Rows[0]["TOTALQTY"].ToString();
                        txtTAmount1.Text = dtsum.Rows[0]["TOTALAMT"].ToString();

                        if (dtother.Rows.Count > 0)
                        {
                            gvotherreference1.DataSource = dtother;
                            txtotherexpenses1.Text = dtothersum.Rows[0]["totalsum"].ToString();
                        }
                    }
                    if (txtTAmount1.Text == "") { txtTAmount1.Text = "0"; }
                    if (txtotherexpenses1.Text == "") { txtotherexpenses1.Text = "0"; }
                    Calculation_TotalOrder(Convert.ToDecimal(txtTAmount1.Text), Convert.ToDecimal(txtotherexpenses1.Text));
                    txtamtinword1.Text = r.changeNumericToWords(Convert.ToDouble(txtgrandtotalamt1.Text)).ToUpper();

                    gvtrimsgrvlist.EnableHeadersVisualStyles = false;

                    Common.gridcolor1(gvtrimsgrvlist);



                }
                //bind_trims(Convert.ToInt32(txtsearchlpono.Text));

            }
            else
            {
                MessageBox.Show("Please Enter Lpo No", "PURCHASE NO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtsearchlpogrv.Text = ""; txtsearchlpogrv.Focus();
                gvtrimsgrvlist.DataSource = null;
                gvotherreference.DataSource = null;
                clear_basic();

            }

        }
        public void clear_basic()
        {
            txtsuppliername1.Text = "";
            txtpriceoption1.Text = "";
            txtportofdischarge.Text = "";
            txtshipby.Text = "";
            txtstockstatus.Text = "";
            txtstatus.Text = "";
            txtamtinword.Text = "";
            txtcomment.Text = "";
            txtgrandtotalamt.Text = "";
            txtotherexpenses.Text = "";
            txtpireference.Text = "";
            txtTAmount.Text = "";
            txtTOrderqty1.Text = "";
            txtusername.Text = "";
            gvotherreference1.DataSource = null;
            gvtrimsgrvlist.DataSource = null;
        }
        public void Calculation_TotalOrder(decimal _value, decimal _value2)
        {
            //_value2  = other expendses

            if (_value.ToString() == "") { _value = decimal.Zero; }
            if (_value2.ToString() == "") { _value2 = decimal.Zero; }
            if (txtotherexpenses1.Text == "") { txtotherexpenses1.Text = "0"; }
            if (txtgrandtotalamt1.Text == "") { txtgrandtotalamt1.Text = "0"; }

            txtTAmount1.Text = Convert.ToString(_value);
            txtotherexpenses1.Text = Convert.ToString(Convert.ToDecimal(_value2));

            //txtotherexpenses.Text = Convert.ToString(_value2);
            txtgrandtotalamt1.Text = Convert.ToString(Convert.ToDecimal(txtTAmount1.Text));


        }
        public void getsupplierdetails(string _suppliername, string _printoption, string _portofdischarge, string _shipmode, string _stockstatus, string _status, string _username, string comment)
        {
            txtsuppliername1.Text = _suppliername.ToUpper();
            txtpriceoption1.Text = _printoption.ToUpper();
            txtportofdischarge.Text = _portofdischarge.ToUpper();
            txtshipby.Text = _shipmode.ToUpper();
            txtstockstatus.Text = _stockstatus.ToUpper();
            txtstatus.Text = _status.ToUpper();
            txtusername.Text = _username.ToUpper();
            //txtcomment.Text = comment.ToUpper();
        }

        private void gvtrimsgrvlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void txtSupplierName_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                gvtrims.DataSource = null;
                //dt = bal.IU_fabricdetails_hit("bindtrims_pending_all1_bom_closed", Convert.ToDateTime(ddldate.Text).ToString("dd/MMM/yyyy"), Convert.ToInt32(Common.UserID));
                dt = bal.IU_fabricdetails3("bindtrims_pending_all1", Common.UserID);
                if (dt.Rows.Count > 0)
                {
                    DataView dv111 = new DataView();
                    dv111 = dt.DefaultView;
                    dv111.RowFilter = "BOOKNO='" + txtSupplierName.Text.Trim().ToUpper() + "'";
                    dt = dv111.ToTable();
                    itemmerg = dt;
                    gvtrims.DataSource = dt;
                    DataTable dt2 = new DataTable();
                    dt2 = null;
                    dt2 = bal.IU_bomlist("bindallitemwithpending", Convert.ToInt32(txtSupplierName.Text));
                    if (dt2.Rows.Count > 0)
                    {
                        comboBox6.DataSource = dt2;
                        comboBox6.DisplayMember = "itemname";
                        comboBox6.ValueMember = "itemname";
                    }
                }
            }
        }

        private void gvbom_KeyDown(object sender, KeyEventArgs e)
        {

            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.V:
                            copybomitemid();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("PLEASE MENTION BOMITEMID,WITH OUT BOMITEMID CAN'T COPY/PAST ITEM IN BOM LIST");
            }


        }

        private void chkcommon_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkcommon.Checked == true)
            //{
            //    txtshaderef.Enabled = false;
            //    txtshaderef.Text = "none";
            //    txtunitprice.Enabled = false; txtunitprice.Text = "0";
            //    txtexcess.Enabled = false; txtexcess.Text = "0";
            //    txtcmp.Enabled = false;
            //    txtgender.Enabled = false;
            //    ddlcurrencyname.Text = "aed";

            //}
            //else if (chkcommon.Checked == false)
            //{
            //    txtshaderef.Enabled = true;
            //    txtunitprice.Enabled = true;
            //    txtexcess.Enabled = true;
            //    txtcmp.Enabled = true;
            //    txtgender.Enabled = true;

            //}
        }

        private void chklpolist_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void comboBox6_SelectedValueChanged(object sender, EventArgs e)
        {
            //bindallitemwithpending
            if (checkBox1.Checked == true)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.IU_bomlist("bindallitemwithpending", Convert.ToInt32(txtSupplierName.Text));
                if (dt.Rows.Count > 0)
                {
                    DataView dv111 = new DataView();
                    dv111 = itemmerg.DefaultView;
                    dv111.RowFilter = "subcategoryname='" + comboBox6.Text.Trim().ToUpper() + "'";
                    dt = dv111.ToTable();
                    gvtrims.DataSource = dt;
                    Common.gridcolor2(gvtrims);


                }
            }
            if (checkBox2.Checked == true)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.GETPENDINGDETAILSBYITEM("GETPENDINGDETAILSBYITEM", comboBox6.Text.Trim(), Common.UserID);
                if (dt.Rows.Count > 0)
                {
                    gvtrims.DataSource = dt;
                    Common.gridcolor1(gvtrims);


                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                comboBox6.Enabled = true; comboBox6.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                comboBox6.Enabled = false;
            }
        }

        private void panel3_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {
            DataTable dm = new DataTable();
            DataTable sizemain = new DataTable();
            sizemain = null;
            BAL_booking bal = new BAL_booking();
            gvsizebreakdownsheet.DataSource = null;
            DataTable mergeas = new DataTable();

            foreach (DataGridViewRow dr in gvhit.Rows)
            {

                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    //Int32 hitid = Convert.ToInt32(dm.Rows[j]["hitid"].ToString());
                    //Int32 hitid = Convert.ToInt32(dr.Cells["pono"].Value.ToString());
                    string _pono = Convert.ToString(dr.Cells["pono"].Value.ToString());

                    sizemain = bal.IU_bomlist1("merghitwiseqtypoqty", _pono);
                    //sizemain = bal.IU_bomlist1("gETORDERSIZEWISETOTALQTYBYPONO", _pono);
                    //mergeas.Merge(sizemain);
                    mergeas = sizemain;
                }
            }
            gvsizebreakdownsheet.DataSource = mergeas;
            mergeas1 = mergeas;


            Common.gridcolor1(gvsizebreakdownsheet);


        }

        private void button17_Click(object sender, EventArgs e)
        {
            //reject

            if (txtsearchlpogrv.Text != "" && txtsearchlpogrv.Text != null)
            {
                this.Cursor = Cursors.WaitCursor;
                this.Enabled = false;
                updatestatus_grv((txtsearchlpogrv.Text), txtgrvcomment.Text.ToUpper(), "REJECT");
                histryofcomments_APPROVED(Convert.ToInt32(txtsearchlpogrv.Text));
                //SearchTrimsPurchaesno();
                //btnsearchlpono.PerformClick();
                notifyIcon1.ShowBalloonTip(100, "EURO", txtsearchlpogrv.Text + "  REJECT ", ToolTipIcon.Info);
                //sendEMailThroughOUTLOOK(txtsearchlpono.Text, Session["companyid"].ToString());
                //sendEMailThroughOUTLOOK(Convert.ToInt32(txtsearchlpono.Text), "erp@fashions4ever.ae");
                this.Enabled = true;
                this.Cursor = Cursors.Arrow;
                txtsearchlpogrv.Text = "";
                //txtcomment.Text = "";


            }
            else
            {
                //MessageBox.Show("Required Comment", "COMMENT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MessageBox.Show("Required Purchase No.", "Blank PURCHASE NO Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtgrvcomment.Text = ""; txtgrvcomment.Focus();
            }
            button20.PerformClick();
        }
        public void updatestatus_grv(string _lpono, string _comment, string _status)
        {
            string _lpostatus = string.Empty;
            if (rbtopen.Checked == true) { _lpostatus = "OPEN"; }
            else if (rbtclosed.Checked == true) { _lpostatus = "CLOSED"; }

            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.updatestatusfortrims("updatestatusfortrims", "APPROVED", _lpostatus, Convert.ToInt32(txtsearchlpogrv.Text));
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Data Updated Successfully", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //txtsearchlpono.Text = ""; txtsearchlpono.Focus();
            }

        }
        private void histryofcomments_APPROVED(int _lpono)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = txtgrvcomment.Text.Trim().ToUpper();

            string _header = "";
            string _status = "";
            string _placeby = "";
            _header = "DATE TIME :" + DateTime.Now + "\n";
            _status = "STATUS : APPROVED";
            _placeby = "USERNAME : " + Common.Username1;

            _commentlist = _header + "\n" + _status + "\n" + _placeby + "\n" + txtgrvcomment.Text.Trim().ToUpper() + "\n\n";

            trimscommentdetail c = new trimscommentdetail()
            {
                comment = _commentlist.ToUpper(),
                lpono = Convert.ToInt32(txtsearchlpogrv.Text),
            };
            context.trimscommentdetails.InsertOnSubmit(c);
            context.SubmitChanges();

        }
        private void button14_Click(object sender, EventArgs e)
        {
            //approved

            if (txtsearchlpogrv.Text != "" && txtsearchlpogrv.Text != null)
            {
                this.Cursor = Cursors.WaitCursor;
                this.Enabled = false;
                updatestatus_grv((txtsearchlpogrv.Text), txtgrvcomment.Text.ToUpper(), "APPROVED");
                histryofcomments_APPROVED(Convert.ToInt32(txtsearchlpogrv.Text));
                //SearchTrimsPurchaesno();
                //btnsearchlpono.PerformClick();
                notifyIcon1.ShowBalloonTip(100, "EURO", txtsearchlpogrv.Text + "  APPROVED ", ToolTipIcon.Info);
                //sendEMailThroughOUTLOOK(txtsearchlpono.Text, Session["companyid"].ToString());
                //sendEMailThroughOUTLOOK(Convert.ToInt32(txtsearchlpono.Text), "erp@fashions4ever.ae");
                this.Enabled = true;
                this.Cursor = Cursors.Arrow;
                txtsearchlpogrv.Text = "";
                //txtcomment.Text = "";


            }
            else
            {
                //MessageBox.Show("Required Comment", "COMMENT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MessageBox.Show("Required Purchase No.", "Blank PURCHASE NO Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtgrvcomment.Text = ""; txtgrvcomment.Focus();
            }
            button20.PerformClick();

        }

        private void button16_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvtrims.DataSource = null;

            if (checkBox1.Checked == true)
            {
                comboBox1.Text = "PENDING";
                dt = bal.IU_fabricdetails_hit("bindtrims_pending_all1_bom", comboBox1.Text, Convert.ToInt32(Common.UserID));
                if (dt.Rows.Count > 0)
                {

                    //comboBox6

                    DataView dv111 = new DataView();
                    dv111 = dt.DefaultView;
                    dv111.RowFilter = "subcategoryname='" + comboBox6.Text.Trim().ToUpper() + "'";
                    dt = dv111.ToTable();

                }
                gvtrims.DataSource = dt;
                Common.gridcolor1(gvtrims);

            }

        }

        private void button16_Click_1(object sender, EventArgs e)
        {
            Trims.ADD_TRIMS_ITEMNAME t = new garment_erp2.Trims.ADD_TRIMS_ITEMNAME();
            t._mode = "NEW";
            t.Show();
        }
        private void reservebylpono(int lpono, int moq, int _bomitemid, Int32 _lpoitemid, Int32 _BOOKNO, string _PONO)
        {
            //App_Code.erpdbDataContext context = new erpdbDataContext();

            //var get = (from x in context.createbomdetails
            //           where x.bomitemid == _bomitemid
            //           select x).ToList();

            //if (get.Count() > 0)
            //{
            //    App_Code.trimsreservefromstockbymerch f = new trimsreservefromstockbymerch()
            //    {
            //        bomitemid = _bomitemid,
            //        bookno = _BOOKNO,
            //        date = DateTime.Now,
            //        pono = _PONO,
            //        regid = Common.UserID,
            //        remark = "AUTO RESERVE QTY WHILE GENERATE LPONO",
            //        reserveqty = moq,
            //        status = "RESERVE",

            //        //bookno = Convert.ToInt32(get[0].styleorderid),
            //        //date = DateTime.Now,
            //        //pono = "",
            //        //regid = Common.UserID,
            //        //remark = "AUTO RESERVE QTY WHILE GENERATE LPONO",
            //        //reserveqty = Convert.ToInt32(moq),
            //        //status = "RESERVE",
            //        //bomitemid = Convert.ToInt32(_bomitemid),
            //        //reservetype = "ONTHEWAY",
            //        //lpono = lpono.ToString(),

            //    };
            //    context.fabricreservefromstockbymerches.InsertOnSubmit(f);
            //    context.SubmitChanges();
            //    if (f.reservestockid > 0)
            //    {
            //        foreach (App_Code.createbomdetail c in get)
            //        {
            //            c.reserveid = f.reservestockid;
            //            c.itemreferencename = c.itemreferencename + "ONTHE WAY LPO :" + _lpono;
            //            c.status = "RESERVE";
            //            c.totalqty = decimal.Zero;
            //            c.reserveqty = c.reserveqty + Convert.ToInt32(moq);
            //            context.SubmitChanges();
            //        }
            //        var managereserveqty = (from x in context.fabricpurchaseitemorderlists
            //                                where x.lpoitemid == _lpoitemid
            //                                select x).ToList();

            //        if (managereserveqty.Count() > 0)
            //        {
            //            foreach (App_Code.fabricpurchaseitemorderlist c in managereserveqty)
            //            {
            //                c.reserveqty = Convert.ToInt32(managereserveqty[0].moq) - Convert.ToInt32(moq);
            //                context.SubmitChanges();
            //            }

            //        }

            //    }

            //}

        }
        decimal _finalqty = decimal.Zero;
        //public decimal Calculate_totalqty_copy(Int32 _orderqty, string unit, string size, decimal _consuption, decimal _excess)
        //{
        //    decimal _ttqty = decimal.Zero;
        //    decimal totalexces = decimal.Zero;

        //    //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

        //    _ttqty = Convert.ToDecimal(_orderqty) * _consuption;
        //    _ttqty = _ttqty * totalexces;

        //    //txtmoq.Text = _ttqty.ToString();
        //    //txtpurqty.Text = _ttqty.ToString();

        //    if (unit.ToUpper() == "PCS")
        //    {
        //        _ttqty = decimal.Round(_ttqty);

        //    }
        //    else if (unit.ToUpper() == "YARD")
        //    {
        //        _ttqty = decimal.Round(_ttqty);

        //    }
        //    else if (unit.ToUpper() == "GRS")
        //    {

        //        _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(144.00);
        //        _ttqty = decimal.Round(_ttqty);
        //    }
        //    else if (unit.ToUpper() == "CONES")
        //    {
        //        if (size.Trim() == "40/2")
        //        {
        //            _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
        //        }
        //        else if (size.Trim() == "20/2")
        //        {
        //            _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
        //        }
        //        else if (size.Trim() == "20/4")
        //        {
        //            _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(2000.00);
        //        }
        //        else if (size.Trim() == "TKT-120")
        //        {
        //            _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
        //        }
        //        else if (size.Trim() == "TEX18")
        //        {
        //            _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
        //        }

        //        _ttqty = decimal.Round(_ttqty);

        //    }
        //    else if (unit.ToUpper() == "DOZEN")
        //    {

        //        _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(12);
        //        _ttqty = decimal.Round(_ttqty);

        //    }
        //    else if (unit.ToUpper() == "BOX")
        //    {
        //        _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(6000);
        //        _ttqty = decimal.Round(_ttqty);


        //    }
        //    else if (unit.ToUpper() == "COIL")
        //    {
        //        _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(35);
        //        _ttqty = decimal.Round(_ttqty);


        //    }
        //    else if (unit.ToUpper() == "CRTN")
        //    {
        //        decimal _totalqty = decimal.Zero;

        //        //_totalqty = Convert.ToInt32(txtttqty.Text);

        //        //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
        //        //ttqty = _totalqty / Convert.ToDecimal(_consuption);
        //        //_ttqty = Convert.ToDecimal(totalexces) * _totalqty;

        //        _totalqty = Convert.ToDecimal(_orderqty);
        //        totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
        //        _totalqty = _totalqty / Convert.ToDecimal(_consuption);
        //        _totalqty = Convert.ToDecimal(totalexces) * _totalqty;
        //        _ttqty = _totalqty;
        //        _ttqty = decimal.Round(_ttqty);
        //    }

        //    return _ttqty;

        //}

        public Int32 Calculate_RESERVEQTY(decimal _consuption, decimal _excess, Int32 _ORDERQTY1, string _unitqty, string _size)
        {
            decimal _ttqty = decimal.Zero;
            Int32 _rqty = 0;
            decimal totalexces = decimal.Zero;
            _excess = 3;
            totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            _ttqty = Convert.ToDecimal(_ORDERQTY1) * _consuption;
            _ttqty = _ttqty * totalexces;

            if (_unitqty.ToUpper() == "PCS")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitqty.ToUpper() == "YARD")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitqty.ToUpper() == "GRS")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(144.00);
                _ttqty = decimal.Round(_ttqty);
            }
            else if (_unitqty.ToUpper() == "CONES")
            {
                if (_size.Trim().ToUpper() == "40/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (_size.Trim().ToUpper() == "20/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (_size.Trim().ToUpper() == "20/4")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(2000.00);
                }
                else if (_size.Trim().ToUpper() == "TKT-120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (_size.Trim().ToUpper() == "TEX18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }

                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitqty.ToUpper() == "DOZEN")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(12);
                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitqty.ToUpper() == "BOX")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(6000);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (_unitqty.ToUpper() == "COIL")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(35);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (_unitqty.ToUpper() == "CRTN")
            {
                decimal _totalqty = decimal.Zero;

                _ttqty = _ORDERQTY1 / Convert.ToDecimal(_consuption);
                _ttqty = Convert.ToDecimal(3) * _ttqty;
                _ttqty = decimal.Round(_ttqty);
            }

            //txtmoq.Text = _ttqty.ToString();
            //txtpurqty.Text = _ttqty.ToString();
            _rqty = Convert.ToInt32(_ttqty);
            return _rqty;
        }
        private void button21_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow rw in gvtrimsgrvlist.Rows)
            {
                if (Convert.ToInt32(rw.Cells["reserveqty"].Value) <= 0)
                {
                    var updatestock = (from x in context.trimsgoodsreceiveditemdetails
                                       where x.lpoitemid == Convert.ToInt32(rw.Cells["bomitemid"].Value)
                                       select x).ToList();

                    if (updatestock.Count() > 0)
                    {
                        if (updatestock[0].sizeqty > 0)
                        {
                            string _PONO = string.Empty;

                            Int32 _RESERVEQTY = 0;

                            _PONO = Common.GETPONOBYITEMID(Convert.ToInt32(rw.Cells["STYLEORDERITEMID"].Value));

                            _RESERVEQTY = (Calculate_RESERVEQTY(Convert.ToDecimal(rw.Cells["consuption"].Value), Convert.ToDecimal(3), Convert.ToInt32(rw.Cells["sizeqty"].Value), rw.Cells["unitinqty"].Value.ToString(), rw.Cells["size"].Value.ToString()));

                            trimsreservefromstockbymerch m = new trimsreservefromstockbymerch()
                            {
                                //bomitemid = c1.bomitemid,
                                date = DateTime.Now,
                                pono = _PONO,
                                bookno = Convert.ToInt32(rw.Cells["bookno"].Value),
                                regid = Common.UserID,
                                reserveqty = Convert.ToInt32(_RESERVEQTY),
                                status = "RESERVE",
                                //reserveid = Convert.ToInt32(Convert.ToInt32(rw.Cells["bomitemid"].Value),
                                bomitemid = Convert.ToInt32(Convert.ToInt32(rw.Cells["bomitemid"].Value)),
                                remark = "AUTO RESERVE WHILE RAISE LPO NUMBER",
                                reservetype = "STOCK",
                                reserveid = updatestock[0].grvitemid,
                            };
                            context.trimsreservefromstockbymerches.InsertOnSubmit(m);
                            context.SubmitChanges();

                            if (m.reservestockid > 0)
                            {

                                decimal _VALU = Convert.ToDecimal(updatestock[0].receivedqty) - Convert.ToDecimal(rw.Cells["sizeqty"].Value);
                                foreach (trimsgoodsreceiveditemdetail stock in updatestock)
                                {
                                    stock.receivedqty = updatestock[0].receivedqty - Convert.ToDecimal(_RESERVEQTY);
                                    stock.totalamt = Convert.ToDecimal(_VALU) * stock.unitinprice;
                                    stock.totalaedamt = (Convert.ToDecimal(_VALU) * stock.unitinprice) * Convert.ToDecimal(3.675);
                                    context.SubmitChanges();
                                }
                                var getbomupdate = (from x in context.createbomdetails
                                                    where x.bomitemid == Convert.ToInt32(rw.Cells["bomitemid"].Value)
                                                    select x).ToList();

                                if (getbomupdate.Count() > 0)
                                {

                                    foreach (createbomdetail c in getbomupdate)
                                    {
                                        c.reserveid = m.reservestockid;
                                        c.status = "RESERVE";
                                        c.totalqty = Convert.ToInt32(rw.Cells["totalqty"].Value) - Convert.ToInt32(_RESERVEQTY);
                                        c.reserveqty = c.reserveqty + Convert.ToInt32(_RESERVEQTY);
                                        context.SubmitChanges();
                                    }

                                }
                            }

                        }
                        else
                        {
                            string _PONO = string.Empty;

                            _PONO = Common.GETPONOBYITEMID(Convert.ToInt32(rw.Cells["STYLEORDERITEMID"].Value));
                            Int32 _RESERVEQTY = 0;

                            _PONO = Common.GETPONOBYITEMID(Convert.ToInt32(rw.Cells["STYLEORDERITEMID"].Value));

                            _RESERVEQTY = Calculate_RESERVEQTY(Convert.ToDecimal(rw.Cells["consuption"].Value), Convert.ToDecimal(3), Convert.ToInt32(rw.Cells["ORDERQTY"].Value), rw.Cells["unitinqty"].Value.ToString(), rw.Cells["size"].Value.ToString());

                            trimsreservefromstockbymerch m = new trimsreservefromstockbymerch()
                            {
                                //bomitemid = c1.bomitemid,
                                date = DateTime.Now,
                                pono = _PONO,
                                bookno = Convert.ToInt32(rw.Cells["bookno"].Value),
                                regid = Common.UserID,
                                reserveqty = Convert.ToInt32(Convert.ToDecimal(_RESERVEQTY)),
                                status = "RESERVE",
                                //reserveid = Convert.ToInt32(Convert.ToInt32(rw.Cells["bomitemid"].Value),
                                bomitemid = Convert.ToInt32(Convert.ToInt32(rw.Cells["bomitemid"].Value)),
                                remark = "AUTO RESERVE WHILE RAISE LPO NUMBER",
                                reservetype = "STOCK",

                            };
                            context.trimsreservefromstockbymerches.InsertOnSubmit(m);
                            context.SubmitChanges();

                            if (m.reservestockid > 0)
                            {

                                decimal _VALU = Convert.ToDecimal(updatestock[0].receivedqty) - Convert.ToDecimal(_RESERVEQTY);
                                foreach (trimsgoodsreceiveditemdetail stock in updatestock)
                                {
                                    stock.receivedqty = updatestock[0].receivedqty - Convert.ToDecimal(_RESERVEQTY);
                                    stock.totalamt = Convert.ToDecimal(_VALU) * stock.unitinprice;
                                    stock.totalaedamt = (Convert.ToDecimal(_VALU) * stock.unitinprice) * Convert.ToDecimal(3.675);
                                    context.SubmitChanges();
                                }
                                var getbomupdate = (from x in context.createbomdetails
                                                    where x.bomitemid == Convert.ToInt32(rw.Cells["bomitemid"].Value)
                                                    select x).ToList();

                                if (getbomupdate.Count() > 0)
                                {

                                    foreach (createbomdetail c in getbomupdate)
                                    {
                                        c.reserveid = m.reservestockid;
                                        c.status = "RESERVE";
                                        c.totalqty = decimal.Zero;
                                        c.reserveqty = c.reserveqty + Convert.ToInt32(_RESERVEQTY);
                                        context.SubmitChanges();
                                    }

                                }
                            }
                        }
                    }
                    else
                    {
                        var getbomitemdetails = (from x in context.createbomdetails
                                                 where x.bomitemid == Convert.ToInt32(rw.Cells["bomitemid"].Value)
                                                 select x).ToList();

                        if (getbomitemdetails[0].sizeqty > 0)
                        {
                            string _PONO = string.Empty;

                            _PONO = Common.GETPONOBYITEMID(Convert.ToInt32(rw.Cells["STYLEORDERITEMID"].Value));

                            Int32 _RESERVEQTY = 0;

                            _PONO = Common.GETPONOBYITEMID(Convert.ToInt32(rw.Cells["STYLEORDERITEMID"].Value));

                            _RESERVEQTY = Calculate_RESERVEQTY(Convert.ToDecimal(rw.Cells["consuption"].Value), Convert.ToDecimal(3), Convert.ToInt32(rw.Cells["sizeqty"].Value), rw.Cells["unitinqty"].Value.ToString(), rw.Cells["size"].Value.ToString());

                            trimsreservefromstockbymerch m = new trimsreservefromstockbymerch()
                            {
                                //bomitemid = c1.bomitemid,
                                date = DateTime.Now,
                                pono = _PONO,
                                bookno = Convert.ToInt32(rw.Cells["bookno"].Value),
                                regid = Common.UserID,
                                reserveqty = Convert.ToInt32(_RESERVEQTY),
                                status = "RESERVE",
                                //reserveid = Convert.ToInt32(Convert.ToInt32(rw.Cells["bomitemid"].Value),
                                bomitemid = Convert.ToInt32(Convert.ToInt32(rw.Cells["bomitemid"].Value)),
                                remark = "AUTO RESERVE WHILE RAISE LPO NUMBER",
                                reservetype = "STOCK",

                            };
                            context.trimsreservefromstockbymerches.InsertOnSubmit(m);
                            context.SubmitChanges();

                            if (m.reservestockid > 0)
                            {
                                var getbomupdate1 = (from x in context.createbomdetails
                                                     where x.bomitemid == Convert.ToInt32(rw.Cells["bomitemid"].Value)
                                                     select x).ToList();

                                if (getbomupdate1.Count() > 0)
                                {

                                    foreach (createbomdetail c in getbomupdate1)
                                    {
                                        c.reserveid = m.reservestockid;
                                        c.reserveqty = Convert.ToInt32(_RESERVEQTY);
                                        context.SubmitChanges();
                                    }

                                }
                            }

                        }
                        else
                        {
                            string _PONO = string.Empty;
                            Int32 _RESERVEQTY = 0;

                            _PONO = Common.GETPONOBYITEMID(Convert.ToInt32(rw.Cells["STYLEORDERITEMID"].Value));

                            _RESERVEQTY = Calculate_RESERVEQTY(Convert.ToDecimal(rw.Cells["consuption"].Value), Convert.ToDecimal(3), Convert.ToInt32(rw.Cells["ORDERQTY"].Value), rw.Cells["unitinqty"].Value.ToString(), rw.Cells["size"].Value.ToString());

                            trimsreservefromstockbymerch m = new trimsreservefromstockbymerch()
                            {
                                //bomitemid = c1.bomitemid,
                                date = DateTime.Now,
                                pono = _PONO,
                                bookno = Convert.ToInt32(rw.Cells["bookno"].Value),
                                regid = Common.UserID,
                                reserveqty = Convert.ToInt32(_RESERVEQTY),
                                status = "RESERVE",
                                //reserveid = Convert.ToInt32(Convert.ToInt32(rw.Cells["bomitemid"].Value),
                                bomitemid = Convert.ToInt32(Convert.ToInt32(rw.Cells["bomitemid"].Value)),
                                remark = "AUTO RESERVE WHILE RAISE LPO NUMBER",
                                reservetype = "ONTHEWAY",

                            };
                            context.trimsreservefromstockbymerches.InsertOnSubmit(m);
                            context.SubmitChanges();

                            if (m.reservestockid > 0)
                            {
                                var getbomupdate11 = (from x in context.createbomdetails
                                                      where x.bomitemid == Convert.ToInt32(rw.Cells["bomitemid"].Value)
                                                      select x).ToList();

                                if (getbomupdate11.Count() > 0)
                                {

                                    foreach (createbomdetail c in getbomupdate11)
                                    {
                                        c.reserveid = m.reservestockid;
                                        c.reserveqty = Convert.ToInt32(_RESERVEQTY);
                                        context.SubmitChanges();
                                    }

                                }
                            }
                        }
                    }
                }
            }
            MessageBox.Show("RESERVE GOODS SUCCESSFULLY");
            bind_trims_LIST1();
        }

        private void txtitemnumber_TextChanged(object sender, EventArgs e)
        {
            //if (txtitemnumber.Text != "")
            //{
            //    getitemlistbyid(Convert.ToInt32(txtitemnumber.Text));
            //}
        }

        private void button22_Click(object sender, EventArgs e)
        {
            //pnlitemcode.Visible = false;
            //gvitemcodedetails.DataSource = null;
        }
        private void gvitemcodedetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //Index was out of range. Must be non-negative and less than the size of the collection.Parameter name: index

            //Int32 _ITEMID = Convert.ToInt32(gvitemcodedetails.Rows[e.RowIndex].Cells["itemid"].Value.ToString());
            //if (_ITEMID > 0)
            //{
            //    pnlitemcode.Visible = false;
            //    gvitemcodedetails.DataSource = null;
            //    DataTable dt = new DataTable();
            //    BAL_booking bal = new BAL_booking();
            //    dt = bal.Getsubcategorynamebyid2("getallitemdetailsbyid", _ITEMID);
            //    txtsize.Text = dt.Rows[0]["count"].ToString();
            //    txtshaderef.Text = dt.Rows[0]["shadename"].ToString();
            //    ddlitemref.Text = dt.Rows[0]["itemreferencename"].ToString();
            //    ddlsubcategoryname.Text = dt.Rows[0]["subcategoryname"].ToString();

            //}
        }

        private void label59_Click(object sender, EventArgs e)
        {

        }

        private void txtSupplierName_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                comboBox6.Enabled = true; comboBox6.Focus();
                DataTable dt2 = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt2 = null;
                dt2 = bal.SUMMARYREPORT_commonstock("allitempending", Convert.ToInt32(Common.UserID));
                if (dt2.Rows.Count > 0)
                {
                    comboBox6.DataSource = dt2;
                    comboBox6.DisplayMember = "itemname";
                    comboBox6.ValueMember = "itemname";
                }

            }
            else if (checkBox2.Checked == false)
            {
                comboBox6.Enabled = false; comboBox6.DataSource = null;
            }
        }

        private void button23_Click(object sender, EventArgs e)
        {

            //string searchValue = textBox1.Text;
            //int rowIndex = 2;  //this one is depending on the position of cell or column
            ////string first_row_data=dataGridView1.Rows[0].Cells[0].Value.ToString() ;

            //gvitemcodedetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            //try
            //{
            //    bool valueResulet = true;
            //    foreach (DataGridViewRow row in gvitemcodedetails.Rows)
            //    {
            //        if (row.Cells[rowIndex].Value.ToString().ToUpper().StartsWith(searchValue.ToUpper()))
            //        {
            //            rowIndex = row.Index;
            //            gvitemcodedetails.Rows[rowIndex].Selected = true;
            //            rowIndex++;
            //            valueResulet = false;

            //        }
            //    }
            //    if (valueResulet != false)
            //    {
            //        MessageBox.Show("Record is not avalable for this Name  " + textBox1.Text, " Not Found");
            //        return;
            //    }
            //}
            //catch (Exception exc)
            //{
            //    MessageBox.Show(exc.Message);
            //}
        }

        private void gvitemcodedetails_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void label63_Click(object sender, EventArgs e)
        {

        }

        private void txtplacement_TextChanged(object sender, EventArgs e)
        {

        }

        private void ddlitemref_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtshaderef_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtitemnumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getitemlistbyid(Convert.ToInt32(txtitemnumber.Text));
                getpriceandcurrencybyitemid(Convert.ToInt32(txtitemnumber.Text));
            }
        }

        private void getitemid(int p)
        {
            //getitemlistbyitemid
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getbookinglistbyid("getitemlistbyitemid", Convert.ToInt32(p));
            if (dt.Rows.Count > 0)
            {
                BIND_subcategoryname();
                ddlsubcategoryname.Text = dt.Rows[0][0].ToString().ToUpper();
                ddlitemref.Text = dt.Rows[0][1].ToString().ToUpper();
                txtsize.Text = dt.Rows[0][3].ToString().ToUpper();
                txtshaderef.Text = dt.Rows[0][2].ToString().ToUpper();

            }
        }

        private void getpriceandcurrencybyitemid(int p)
        {
            //getitemlistbyitemid
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            txtunitprice.Text = "0";
            ddlcurrencyname.SelectedIndex = 0;
            dt = bal.getbookinglistbyid("getpriceandcurrencybyitemid", Convert.ToInt32(p));
            if (dt.Rows.Count > 0)
            {
                txtunitprice.Text = Convert.ToString(dt.Rows[0]["trimsunitprice"].ToString().ToUpper());
                ddlcurrencyname.Text = dt.Rows[0]["currencynam"].ToString().ToUpper();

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
                ddlsubcategoryname.Text = dt.Rows[0][0].ToString().ToUpper();
                ddlitemref.Text = dt.Rows[0][1].ToString().ToUpper();
                txtsize.Text = dt.Rows[0][3].ToString().ToUpper();
                txtshaderef.Text = dt.Rows[0][2].ToString().ToUpper();

            }
        }

        private void txtsize_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnreservefromstocklist_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            try
            {
                if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO RESERVE QTY FROM STOCK ?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    sample.trimsreservefromstock p = new trimsreservefromstock();
                    foreach (DataGridViewRow dr1 in gvbom.Rows)
                    {
                        if (dr1.Cells[0].Value != null)
                        {
                            Int32 _bomitemid = Convert.ToInt32(dr1.Cells["bomitemid"].Value.ToString());
                            var getitem = (from x in context.createbomdetails
                                           where x.bomitemid == _bomitemid
                                           select new
                                           {
                                               x.itemid,
                                           }).ToList();
                            Int32 _ITEMID = Convert.ToInt32(getitem[0].itemid);



                            int i = 0;
                            foreach (DataGridViewRow dr in gvbom.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    i++;
                                }
                            }
                            if (i > 0)
                            {
                                int[] OrderIdList = new int[i];
                                int j = 0;
                                foreach (DataGridViewRow dr in gvbom.Rows)
                                {
                                    if (dr.Cells[0].Value != null)
                                    {
                                        OrderIdList[j] = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                        j++;
                                    }
                                }
                                if (j > 0)
                                {
                                    BAL_booking bal = new BAL_booking();
                                    DataTable dtC = new DataTable(); dtC = null;
                                    dtC = bal.getbookinglistbyid("GETSTOCKLIBYITEMID", Convert.ToInt32(_ITEMID));
                                    if (dtC.Rows.Count > 0)
                                    {


                                        //p.mode = "Insert";
                                        p.OrderIdList = OrderIdList;
                                        p.Show();
                                    }
                                    else
                                    {
                                        DataTable getbomitemid1 = new DataTable();

                                        getbomitemid1 = bal.getbomitemdetailsbybomitemid("getbomitemdetailsbybomitemid1", Convert.ToInt32(_bomitemid));

                                        if (getbomitemid1.Rows.Count > 0)
                                        {
                                            DataTable dtC1 = new DataTable(); dtC = null;
                                            dtC1 = bal.gettrimsstocklistbyitemnameandrefandshadandsize("gettrimsstocklistbyitemnameandrefandshadandsize", getbomitemid1.Rows[0]["itemname"].ToString(), getbomitemid1.Rows[0]["itemreferencename"].ToString(), getbomitemid1.Rows[0]["shadereference"].ToString(), getbomitemid1.Rows[0]["count"].ToString());
                                            if (dtC1.Rows.Count > 0)
                                            {

                                                //sample.trimsreservefromstock p = new trimsreservefromstock();

                                                //p.mode = "Insert";
                                                p.OrderIdList = OrderIdList;
                                                p.dtstock = dtC1;

                                            }
                                            else
                                            {
                                                MessageBox.Show("ITEM DETAILS NOT FOUND "); Clear_Grid_Check(); break;
                                            }
                                        }


                                    }

                                }
                                else
                                {
                                    MessageBox.Show("No record selected!", "Error");

                                }
                            }
                            //Clear_Grid_Check();
                        }


                    }
                    p.Show();
                }

            }
            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void ddlsubcategoryname_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlsubcategoryname.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BIND_ref(ddlsubcategoryname.Text.Trim());
            }
        }

        private void ddlitemref_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlitemref.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BIND_shad(ddlsubcategoryname.Text.Trim(), ddlitemref.Text.Trim().ToUpper());
            }
        }

        private void txtshaderef_SelectedValueChanged(object sender, EventArgs e)
        {
            if (txtshaderef.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BIND_size(ddlsubcategoryname.Text.Trim(), ddlitemref.Text.Trim().ToUpper(), txtshaderef.Text.Trim().ToUpper());
            }
        }

        private void txtsize_SelectedValueChanged(object sender, EventArgs e)
        {
            if (txtsize.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.getitemidbyallitemlist1("getitemidbyallitemlist1", ddlsubcategoryname.Text.Trim(), ddlitemref.Text.Trim().ToUpper(), txtshaderef.Text.Trim().ToUpper(), txtsize.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    txtitemnumber.Text = dt.Rows[0][0].ToString();
                    getpriceandcurrencybyitemid(Convert.ToInt32(txtitemnumber.Text));
                }
            }
        }

        private void CHKSTOCKAVAILABLE_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKSTOCKAVAILABLE.Checked == true)
            {
                txtunitprice.Enabled = false; txtunitprice.Text = "0";
                ddlcurrencyname.Enabled = false;
                ddlcurrencyname.Text = "none";
            }
            else if (CHKSTOCKAVAILABLE.Checked == false)
            {
                txtunitprice.Enabled = true;
                ddlcurrencyname.Enabled = true;
                //Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
            }
        }

        private void gvhit_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 2).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void txtunitprice_Enter(object sender, EventArgs e)
        {
            GETCOLOR(sender, e);
        }

        private void txtconsuption_Leave(object sender, EventArgs e)
        {
            LEAVECOLOR(sender, e);

        }

        private void txtexcess_Enter(object sender, EventArgs e)
        {
            GETCOLOR(sender, e);
        }

        private void pnltrimspurchasemode_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvbom_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvbom.IsCurrentCellDirty)
            {
                gvbom.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void pnlmain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvbom_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvbom_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //BTNRESERVEQTY

            //if (e.ColumnIndex == gvbom.Columns["BTNRESERVEQTY"].Index && e.RowIndex >= 0)
            //{
            //    Int32 _BMID = 0;
            //    _BMID = Convert.ToInt32(gvbom["BOMITEMID", e.RowIndex].Value.ToString());
            //    LBLONTHEWAYRESERVEBOMITEMID.Text = _BMID.ToString();

            //    Int32 _STYLEID = 0;
            //    _STYLEID = Convert.ToInt32(gvbom["STYLEORDERITEMID", e.RowIndex].Value.ToString());
            //    lblid.Text = _STYLEID.ToString();

            //    Int32 _BOOKNO = 0;
            //    _BOOKNO = Convert.ToInt32(gvbom["BOOKNO", e.RowIndex].Value.ToString());

            //    Int32 _itemid = 0;
            //    _itemid = Convert.ToInt32(gvbom["itemid", e.RowIndex].Value.ToString());

            //    decimal _TQTY = 0;
            //    _TQTY = Convert.ToDecimal(gvbom["TOTALQTY", e.RowIndex].Value.ToString());

            //    string PONO = string.Empty;
            //    PONO = Common.GETPONOBYITEMID(Convert.ToInt32(_STYLEID));

            //    pnlonthewayqty.Visible = true;
            //    App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
            //    var all = (from x in context.trimsorderitemdetails
            //               where x.itemid == _itemid
            //               select new
            //               {
            //                   x.lpoitemid,
            //                   x.lpono,
            //                   purqty = x.moq,
            //                   x.RESERVEQTY,
            //                   ITEMNAME = x.subcategoryname,
            //                   REF = x.itemreferenceno,
            //                   SHAD = x.shadereferenceno,
            //                   SIZE = x.size,


            //               }).ToList();

            //    if (all.Count() > 0)
            //    {
            //        dataGridView1.DataSource = all;
            //        Common.gridcolor1(dataGridView1);
            //    }


            //}
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Int32 _orderqty = 0;
            txtpurqty.Text = "0";
            foreach (DataGridViewRow rw in dataGridView1.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    _orderqty = Convert.ToInt32(rw.Cells["RESERVEQTY"].Value.ToString());
                    //txtcolor.Text = rw.Cells["color"].Value.ToString();
                    txtpurqty.Text = Convert.ToString(_orderqty.ToString());
                    //_styleoreritemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                }

            }
        }

        private void button7_Click_1(object sender, EventArgs e)
        {


            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            string PONO = string.Empty;
            PONO = Common.GETPONOBYITEMID(Convert.ToInt32(lblid.Text));
            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {
                trimsreservefromstockbymerch m = new trimsreservefromstockbymerch()
                {
                    //bomitemid = c1.bomitemid,
                    date = DateTime.Now,
                    pono = PONO.Trim(),
                    bookno = Convert.ToInt32(ddlbookno.Text),
                    regid = Common.UserID,
                    reserveqty = Convert.ToInt32(TXTONTHEWAYREMARKQTY.Text.Trim()),
                    status = "RESERVE",
                    bomitemid = Convert.ToInt32(LBLONTHEWAYRESERVEBOMITEMID.Text),
                    remark = "RESERVE FROM ONTHE WAY QTY",
                    reservetype = "ONTHEWAY QTY",

                };
                context.trimsreservefromstockbymerches.InsertOnSubmit(m);
                context.SubmitChanges();

                if (m.reservestockid > 0)
                {
                    var updatestock = (from x in context.trimsorderitemdetails
                                       where x.lpoitemid == Convert.ToInt32(dr.Cells["lpoitemid"].Value)
                                       select x).ToList();
                    if (updatestock.Count() > 0)
                    {
                        Int32 _VALU = Convert.ToInt32(updatestock[0].RESERVEQTY) - Convert.ToInt32(TXTONTHEWAYRESERVEQTY.Text);
                        foreach (trimsorderitemdetail stock in updatestock)
                        {
                            stock.RESERVEQTY = _VALU;
                            context.SubmitChanges();
                        }

                        var getbomupdate = (from x in context.createbomdetails
                                            where x.bomitemid == Convert.ToInt32(LBLONTHEWAYRESERVEBOMITEMID.Text)
                                            select x).ToList();

                        if (getbomupdate.Count() > 0)
                        {
                            foreach (createbomdetail c in getbomupdate)
                            {
                                c.reserveid = m.reservestockid;
                                c.status = "RESERVE";
                                c.totalqty = decimal.Zero;
                                c.reserveqty = c.reserveqty + Convert.ToInt32(LBLONTHEWAYRESERVEBOMITEMID.Text);
                                context.SubmitChanges();
                            }


                            //if ((Convert.ToDecimal(txttotalqty.Text) - Convert.ToDecimal(TXTONTHEWAYRESERVEQTY.Text)) <= 0)
                            //{
                            //    foreach (createbomdetail c in getbomupdate)
                            //    {
                            //        c.reserveid = m.reservestockid;
                            //        c.status = "RESERVE";
                            //        c.totalqty = decimal.Zero;
                            //        c.count = dr.Cells["size"].Value.ToString();
                            //        c.reserveqty = c.reserveqty + Convert.ToInt32(dr.Cells[1].Value);
                            //        context.SubmitChanges();
                            //    }
                            //}
                            //else
                            //{
                            //    foreach (createbomdetail c in getbomupdate)
                            //    {
                            //        c.reserveid = m.reservestockid;
                            //        c.status = "PENDING";
                            //        c.count = dr.Cells["size"].Value.ToString();
                            //        c.totalqty = Convert.ToDecimal(Convert.ToDecimal(txttotalqty.Text) - Convert.ToDecimal(dr.Cells[1].Value));
                            //        c.reserveqty = c.reserveqty + Convert.ToInt32(dr.Cells[1].Value);
                            //        context.SubmitChanges();
                            //    }
                            //}
                        }
                    }
                }
                MessageBox.Show("STOCK QTY RESERVED FROM STOCK");
                this.Close();

                //sendingmailtrims(m.reservestockid);

            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            pnlonthewayqty.Visible = false;
        }

        private void gvhit_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button16_Click_2(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            foreach (DataGridViewRow dr1 in gvbom.Rows)
            {
                if (dr1.Cells[0].Value != null)
                {
                    Int32 _bomitemid = Convert.ToInt32(dr1.Cells["bomitemid"].Value.ToString());
                    var getitem = (from x in context.createbomdetails
                                   where x.bomitemid == _bomitemid
                                   select new
                                   {
                                       x.itemid,
                                   }).ToList();
                    Int32 _ITEMID = Convert.ToInt32(getitem[0].itemid);


                    try
                    {
                        if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO RESERVE QTY FROM ONTHE WAY PURCHASE ORDER?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                        {
                            int i = 0;
                            foreach (DataGridViewRow dr in gvbom.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    i++;
                                }
                            }
                            if (i > 1)
                            {
                                MessageBox.Show("PLEASE SELECT ANY ONE RECORD"); break;
                            }
                            if (i > 0)
                            {
                                int[] OrderIdList = new int[i];
                                int j = 0;
                                foreach (DataGridViewRow dr in gvbom.Rows)
                                {
                                    if (dr.Cells[0].Value != null)
                                    {
                                        OrderIdList[j] = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                        j++;
                                    }
                                }
                                if (j > 0)
                                {


                                    sample.trimsreservefromstock p = new trimsreservefromstock();

                                    p._mode = "ONTHEWAYRESERVE";
                                    p.OrderIdList = OrderIdList;
                                    p.Show();

                                }
                                else
                                {
                                    MessageBox.Show("No record selected!", "Error");

                                }
                            }
                            //Clear_Grid_Check();
                        }
                    }
                    catch (Exception ex)
                    {
                        Clear_Grid_Check();
                        MessageBox.Show(ex.Message, "Error");
                    }

                }
            }
        }

        private void gvupdatetrims_SelectionChanged(object sender, EventArgs e)
        {
            //lblsectqty
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvupdatetrims.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvupdatetrims.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            lblsectqty.Text = "Sum: " + sumNumbers.ToString();
            //lbltotal.Text = "Total Selected: " + gvfabricprint.SelectedCells.Count.ToString();

        }

        private void txtsize_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void txttrimspurchaseno_TextChanged(object sender, EventArgs e)
        {

        }

        private void CHKALLCOLOR_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKALLCOLOR.Checked == true)
            {
                ///select all orders
                ///
                Int32 _Oqty = 0;

                foreach (DataGridViewRow rw in gvorderlist.Rows)
                {
                    rw.Cells[0].Value = true;
                }

                foreach (DataGridViewRow rw in gvorderlist.Rows)
                {
                    //_Oqty = _Oqty + Convert.ToInt32(rw.Cells.Rows[j]["orderqty"].ToString());

                    if ((Convert.ToBoolean(rw.Cells[0].Value)) == true)
                    {
                        _Oqty = _Oqty + Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                    }
                }

                //_Oqty = 0;
                //for (int j = 0; j < dtmain.Rows.Count; j++)
                //{

                //    _Oqty = _Oqty + Convert.ToInt32(dtmain.Rows[j]["orderqty"].ToString());

                //}

                txtttqty.Text = _Oqty.ToString();
                //txtmoq.Text = _Oqty.ToString();
            }
            else if (CHKALLCOLOR.Checked == false)
            {
                foreach (DataGridViewRow dr in gvorderlist.Rows)
                {

                    dr.Cells[0].Value = false;
                    txtttqty.Text = "0";
                }
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dm = new DataTable();
            DataTable sizemain = new DataTable();
            sizemain = null;
            balacc = new bal_add_accountinvoice();
            gvsizebreakdownsheet.DataSource = null;
            DataTable mergeas = new DataTable();

            foreach (DataGridViewRow dr in gvhit.Rows)
            {

                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    //Int32 hitid = Convert.ToInt32(dm.Rows[j]["hitid"].ToString());
                    //Int32 hitid = Convert.ToInt32(dr.Cells["pono"].Value.ToString());
                    string _pono = Convert.ToString(dr.Cells["pono"].Value.ToString());

                    sizemain = balacc.merghitwiseqtypoqtyBYSTYLEWISE("merghitwiseqtypoqtyBYSTYLEWISE", Convert.ToInt32(ddlbookno.Text.Trim()));
                    //mergeas.Merge(sizemain);
                    mergeas = sizemain;
                }
            }
            gvsizebreakdownsheet.DataSource = mergeas;
            mergeas1 = mergeas;

            Common.gridcolor1(gvsizebreakdownsheet);

        }

        private void gvhit_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvhit.IsCurrentCellDirty)
            {
                gvhit.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

        }

        private void gvtrims_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvtrims.IsCurrentCellDirty)
            {
                gvtrims.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void button22_Click_1(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            balacc.deletetempsizesheetbyuserid("deletetempsizesheetbyuserid", Common.UserID, Convert.ToInt32(ddlbookno.Text.Trim()));


            foreach (DataGridViewRow dr in gvhit.Rows)
            {

                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    Int32 hitid1 = Convert.ToInt32(dr.Cells["hitid"].Value.ToString());


                    App_Code.tempsizemerdropwise d = new tempsizemerdropwise()
                    {
                        datetime = DateTime.Now,
                        hitid = hitid1,
                        regid = Common.UserID,
                        styleorderid = Convert.ToInt32(ddlbookno.Text.Trim()),
                    };
                    context.tempsizemerdropwises.InsertOnSubmit(d);
                    context.SubmitChanges();
                }
            }

            if (chksizecolor.Checked == false)
            {
                DataTable dm = new DataTable();
                DataTable sizemain = new DataTable();
                sizemain = null;
                balacc = new bal_add_accountinvoice();
                gvsizebreakdownsheet.DataSource = null;
                DataTable mergeas = new DataTable();

                foreach (DataGridViewRow dr in gvhit.Rows)
                {

                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {
                        //Int32 hitid = Convert.ToInt32(dm.Rows[j]["hitid"].ToString());
                        //Int32 hitid = Convert.ToInt32(dr.Cells["pono"].Value.ToString());
                        string _pono = Convert.ToString(dr.Cells["pono"].Value.ToString());

                        sizemain = balacc.merghitwiseqtypoqtyBYSTYLEWISE("merghitwiseqtypoqtyBYSTYLEWISEbytablemerge", Convert.ToInt32(ddlbookno.Text.Trim()));
                        //mergeas.Merge(sizemain);
                        mergeas = sizemain;
                    }
                }
                gvsizebreakdownsheet.DataSource = mergeas;
                mergeas1 = mergeas;

                Common.gridcolor1(gvsizebreakdownsheet);


            }


            else if (chksizecolor.Checked == true)
            {
                DataTable dm = new DataTable();
                DataTable sizemain = new DataTable();
                sizemain = null;
                balacc = new bal_add_accountinvoice();
                gvsizebreakdownsheet.DataSource = null;
                DataTable mergeas = new DataTable();

                foreach (DataGridViewRow dr in gvhit.Rows)
                {

                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {

                        sizemain = balacc.merghitwiseqtypoqtyBYSTYLEWISE("merghitwiseqtypoqtyBYSTYLEWISEbytablemergewithoutcolor", Convert.ToInt32(ddlbookno.Text.Trim()));
                        //mergeas.Merge(sizemain);
                        mergeas = sizemain;
                    }
                }
                gvsizebreakdownsheet.DataSource = mergeas;
                mergeas1 = mergeas;

                Common.gridcolor1(gvsizebreakdownsheet);


            }


        }

        private void txtremark_TextChanged(object sender, EventArgs e)
        {

        }

        private void CHKSIZEWISEMOQ_CheckedChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            if (CHKSIZEWISEMOQ.Checked == true)
            {
                PNLSIZECHART.Visible = true;
                gvupdatesizemoq.DataSource = dt;
                dt = bal.GetSizewiselistbylpono("GetSizewiselistbylpono", txttrimspurchaseno.Text.Trim());
                if (dt.Rows.Count > 0) { gvupdatesizemoq.DataSource = dt; Common.gridcolor2(gvupdatesizemoq); }
                PNLSIZECHART.BringToFront();
            }
            else if (CHKSIZEWISEMOQ.Checked == false)
            {
                PNLSIZECHART.Visible = false;
                gvupdatesizemoq.DataSource = dt;
                PNLSIZECHART.SendToBack();
            }

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvupdatesizemoq.Rows)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();


                string _size = dr.Cells["size"].Value.ToString();
                decimal _moq = Convert.ToDecimal(dr.Cells["MOQ"].Value.ToString());
                decimal _Purqty = Convert.ToDecimal(dr.Cells["PURQTY"].Value.ToString());
                decimal _balqty = 0;
                if (_moq >= _Purqty)
                {
                    _balqty = _moq - _Purqty;

                    if (_balqty > 0)
                    {

                        dt = bal.Getsizeandlpowiserow("Getsizeandlpowiserow", txttrimspurchaseno.Text.Trim(), _size);
                        if (dt.Rows.Count > 0)
                        {
                            Int32 _bomitemid = Convert.ToInt32(dt.Rows[0]["bomitemid"].ToString());

                            bal.UpdateMOqbybomitemid("UpdateMOqbybomitemid", _bomitemid, _balqty);

                        }
                    }
                }
                else
                {
                    _balqty = _Purqty - _moq;

                    dt = bal.Getsizeandlpowiserow("Getsizeandlpowiserow", txttrimspurchaseno.Text.Trim(), _size);
                    if (dt.Rows.Count > 0)
                    {
                        Int32 _bomitemid = Convert.ToInt32(dt.Rows[0]["bomitemid"].ToString());

                        bal.UpdateMOqbybomitemid("UpdateMOqbybomitemid_Short", _bomitemid, _balqty);

                    }

                }
            }
            PNLSIZECHART.Visible = false;
        }

        private void btncstprint_Click(object sender, EventArgs e)
        {
            //DataTable dtreport = new DataTable();
            //bal_add_accountinvoice bal = new bal_add_accountinvoice();
            //dtreport = bal.cstsheetpurchaseorderlistbylpono("cstsheetpurchaseorderlistbylpono", Convert.ToInt32(TXTLPOSEARCH.Text.Trim()));
            //if (dtreport.Rows.Count > 0)
            //{
            //    rptViewer r = new rptViewer();
            //    r.View_Report_PONO("trimspurchaseordercostlist", "", dtreport, "L");
            //    r.Show();

            //}

            DataTable dtreport = new DataTable();
            DataTable dtreport1 = new DataTable();
            DataTable dtmerge = new DataTable();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            //dtreport = bal.cstsheetpurchaseorderlistbylpono("cstsheetpurchaseorderlistbylpono", Convert.ToInt32(TXTLPOSEARCH.Text.Trim()));
            dtreport = bal.gETBOOKINGLISTBYLPONO1("gETBOOKINGLISTBYLPONO1", Convert.ToInt32(TXTLPOSEARCH.Text.Trim()));
            for (int i = 0; i < dtreport.Rows.Count; i++)
            {
                dtreport1 = bal.GetAllRowMaterialCostingbyBookno("GetAllRowMaterialCostingbyBookno", Convert.ToInt32(dtreport.Rows[i]["bookno"].ToString()));
                dtmerge.Merge(dtreport1);
            }
            if (dtmerge.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report_PONO("BookingwiseRowMaterial", "", dtmerge, "L");
                r.Show();

            }
        }

        private void chkLessOtherChg_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLessOtherChg.Checked == true)
            {
                BAL_booking bal = new BAL_booking();
                pnlOtherChges.Visible = true;
                pnlOtherChges.BringToFront();
                lbllpono.Text = txttrimspurchaseno.Text.Trim();
                DataTable dtothersum = new DataTable();
                dtothersum = bal.GetPOSheet1("GETSUM", (lbllpono.Text));
                txtnetamt.Text = dtothersum.Rows[0]["TOTALAMT"].ToString();
                txtfinalamt.Text = dtothersum.Rows[0]["TOTALAMT"].ToString();
            }
            else
            {
                pnlOtherChges.Visible = false;

                lbllpono.Text = "0";
                txtnetamt.Text = "0";
                txtfinalamt.Text = "0";
                txtlessamt.Text = "0";
                txtothercharges.Text = "0";

            }
        }

        private void txtlessamt_TextChanged(object sender, EventArgs e)
        {
            txtfinalamt.Text = Convert.ToString(Convert.ToDecimal(txtnetamt.Text) - Convert.ToDecimal(txtlessamt.Text.Trim()));

        }

        private void btnOtherChg_Click(object sender, EventArgs e)
        {
            App_Code.trimspurchaseorderOtherCharge a = new trimspurchaseorderOtherCharge()
            {
                datetime = DateTime.Now,
                lpono = Convert.ToInt32(lbllpono.Text.Trim()),
                NetAmount = Convert.ToDecimal(txtnetamt.Text.Trim()),
                FinalAmount = Convert.ToDecimal(txtfinalamt.Text.Trim()),
                username = Common.Username1,
                Amount = Convert.ToDecimal(txtlessamt.Text.Trim()),
                OtherCharges = txtothercharges.Text.Trim(),

            };
            context.trimspurchaseorderOtherCharges.InsertOnSubmit(a);
            context.SubmitChanges();
            MessageBox.Show("Less Other Charges Updated....!");

            pnlOtherChges.Visible = false;

            lbllpono.Text = "0";
            txtnetamt.Text = "0";
            txtfinalamt.Text = "0";
            txtlessamt.Text = "0";
            txtothercharges.Text = "0";

        }

        private void txtcmp_TextChanged(object sender, EventArgs e)
        {

        }

        private void chksizecolor_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtbomitemid_TextChanged(object sender, EventArgs e)
        {

        }
    }
}