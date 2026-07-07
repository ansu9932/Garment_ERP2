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
    public partial class purchasetrimsorder : Form
    {
        garment_erp2.App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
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

        Int32 _styleoreritemid = 0;

        public purchasetrimsorder()
        {
            InitializeComponent();
            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();

            col1.HeaderText = "PurchaseQty";
            col2.HeaderText = "BARCODE";
            gvsizebreakdownsheet.Columns.Clear();
            gvsizebreakdownsheet.Columns.AddRange(new DataGridViewColumn[] { col1, col2 });

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            //bind_shaderef();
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

        private void purchasetrimsorder_Load(object sender, EventArgs e)
        {
            txtpreparedby.Text = Common.username1.ToUpper();
            //control_tabindex();

            bind_book();
            bind_size();
            bind_categoryname();
            BIND_subcategoryname(Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()));
            bind_currencyname();
            bind_shaderef();
            bind_bomlistbypending();
            bind_color();
            btngeneratelpo.Visible = true;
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
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("bindallcolor");
            txtcolor.DataSource = dt;
            txtcolor.DisplayMember = "color";
            txtcolor.ValueMember = "color";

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
                ddlcategoryname.Text = getcategorynamebyid1(Convert.ToInt32(dt.Rows[0]["trimssubcategoryid"].ToString()));
                ddlsubcategoryname.Text = Common.getsubcategorynamebyid1(Convert.ToInt32(dt.Rows[0]["trimssubcategoryid"].ToString()));
                ddlitemref.Text = dt.Rows[0]["itemreferencename"].ToString();
                txtcolor.Text = dt.Rows[0]["color"].ToString();
                txtbcr.Text = dt.Rows[0]["buyercolorref"].ToString();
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

                                MessageBox.Show("DELETE DATA SUCCESSFULLY", "DELETE RECORD", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            }
                        }
                    }

                }
                //bind_bomlistbypending();
                bind_bomlistbypending();
                Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
                Clear_Grid_Check();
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
            txtconsuption.Text = "0";

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            //add trims order into bom list

            if (Validation_PurchaseTrims().Equals(true))
            {
                decimal _convervalue = decimal.Zero;
                _convervalue = Common.Get_currencyconversion(ddlcurrencyname.Text);
                _convervalue = Convert.ToDecimal(txtunitprice.Text) * _convervalue;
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

                            //object val2 = gvpowiseqty.Rows[e.RowIndex].Cells[3].Value;

                            object val1 = dm.Cells[1].Value;

                            if (val1 != null)
                            {
                                barcode1 = dm.Cells[1].Value.ToString();
                            }
                            else
                            {
                                barcode1 = "0";
                            }
                            Int32 _sizeqty = 0;
                            //_sizeqty = dm.Cells[""].Value.ToString();
                            decimal _convervalue1 = decimal.Zero;
                            _convervalue1 = Common.Get_currencyconversion(ddlcurrencyname.Text);
                            _convervalue1 = Convert.ToDecimal(txtunitprice.Text) * _convervalue1;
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
                                    barcode = barcode1.ToString(),
                                    username = Common.username1,
                                    vesselselingdate = null,
                                    reserveqty = 0,
                                    reserveid = 0,
                                    orderqty = Convert.ToInt32(dm.Cells["hitqty"].Value),
                                    regid = Common.UserID,
                                    remark = "",
                                    shadereference = txtshaderef.Text.ToUpper(),
                                    size = txtsize.Text.Trim().ToString(),
                                    status = "PENDING",
                                    sizeqty = Convert.ToInt32(txtttqty.Text),
                                    totalqty = Convert.ToDecimal(txtmoq.Text),
                                    trimsunitprice = Convert.ToDecimal(txtunitprice.Text),
                                    //reserveqty = Convert.ToInt32(txtreserveqtytrims.Text),
                                    totaltrimsamt = Convert.ToDecimal(txtunitprice.Text) * Convert.ToDecimal(txtmoq.Text),
                                    unitinqty = ddlunitinqty.Text.ToString(),
                                    totalaed = (Convert.ToDecimal(_convervalue1) * Convert.ToDecimal(txtmoq.Text)),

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
                        clear_trimspanel();
                        chksizetable.Checked = false;
                    }
                    else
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
                            //Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
                            bind_bomlistbypending();
                            clear_trimspanel();

                        }
                        catch (Exception e1)
                        {
                            MessageBox.Show(e1.Message);
                        }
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
            dt = bal.Getsubcategorynamebyid("getbomlistbypendingbyuserid", Common.UserID);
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

            gvbom.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvbom.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


            gvbom.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvbom.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvbom.RowHeadersDefaultCellStyle.BackColor = Color.Black;

            this.gvbom.GridColor = Color.Black;
            this.gvbom.BorderStyle = BorderStyle.FixedSingle;
            this.gvbom.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvbom.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvbom.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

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
            dt = bal.Getsubcategorynamebyid("getbomlistbypendingbyuserid", Common.UserID);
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

            gvbom.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvbom.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


            gvbom.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvbom.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvbom.RowHeadersDefaultCellStyle.BackColor = Color.Black;

            this.gvbom.GridColor = Color.Black;
            this.gvbom.BorderStyle = BorderStyle.FixedSingle;
            this.gvbom.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvbom.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvbom.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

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
                gvorderlist.Columns["styleorderitemid"].Visible = false;
                //txtbuyername.Text = Common.username1.ToUpper();
                //txtpurchaseorderdate.Text = DateTime.Now.ToString("dd/MMM/yyyy");



                gvorderlist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvorderlist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


                gvorderlist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvorderlist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvorderlist.RowHeadersDefaultCellStyle.BackColor = Color.Black;


                this.gvorderlist.GridColor = Color.Black;
                this.gvorderlist.BorderStyle = BorderStyle.FixedSingle;
                this.gvorderlist.CellBorderStyle =
                    DataGridViewCellBorderStyle.Single;
                this.gvorderlist.RowHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;
                this.gvorderlist.ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;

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
            if (ddlcategoryname.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BIND_subcategoryname(Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()));
            }
        }

        private void ddlsubcategoryname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlsubcategoryname.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                ddlitemref.ResetText();
                ddlitemref.DataSource = null;
                BIND_itemreference(Convert.ToInt32(ddlsubcategoryname.SelectedValue.ToString()));
            }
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

            txtmoq.Text = _ttqty.ToString();
            txtpurqty.Text = _ttqty.ToString();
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

            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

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
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getitemname = (from x in context.addshadereferencedetails
                               select new
                               {
                                   x.shadename,
                               }).Distinct().ToList();

            txtshaderef.DataSource = getitemname;
            txtshaderef.DisplayMember = "SHADENAME";
            txtshaderef.ValueMember = "SHADENAME";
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
            //foreach (DataGridViewRow rw in gvorderlist.Rows)
            //{
            //    rw.Cells[0].Value = true;
            //}
            //_Oqty = 0;
            //for (int j = 0; j < dtmain.Rows.Count; j++)
            //{

            //    _Oqty = _Oqty + Convert.ToInt32(dtmain.Rows[j]["orderqty"].ToString());

            //}
            //txtttqty.Text = _Oqty.ToString();
            ////txtmoq.Text = _Oqty.ToString();

        }

        private void btnunselectall_orders_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvorderlist.Rows)
            {

                dr.Cells[0].Value = false;
            }
        }

        private void txtconsuption_TextChanged(object sender, EventArgs e)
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
                        gvsizebreakdownsheet.Rows[i].Cells[0].Value = Convert.ToDecimal(val1) * Convert.ToDecimal(txtconsuption.Text);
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

        private void gvorderlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvbom_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex).ToString();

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
                    txtcolor.Text = rw.Cells["color"].Value.ToString();
                    txtttqty.Text = Convert.ToString(_orderqty.ToString());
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
                //sample.TRIMSORDERSIZEWISE s = new TRIMSORDERSIZEWISE();
                //s.bookno = Convert.ToInt32(ddlbookno.Text);
                //s.Show();
            }
            else if (chksizetable.Checked == false)
            {
                pnlsizebreakdown.Visible = false;
                pnlmain.Visible = true;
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
                if (ddlbookno.Text != "")
                {
                    bind_createbomlist();
                    //bind_bomlistbypending_FABRIC();
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            TRIMS.addshadereference A = new garment_erp2.TRIMS.addshadereference();
            A.mode = "ADD";
            A.Show();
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
            var rowIdx = (e.RowIndex).ToString();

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
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ADDCOLUMNS()
        {
            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();

            col1.HeaderText = "PurchaseQty";
            col2.HeaderText = "BARCODE";
            col3.HeaderText = "EXTRASIZE";
            gvsizebreakdownsheet.Columns.Clear();
            gvsizebreakdownsheet.Columns.AddRange(new DataGridViewColumn[] { col1, col2, col3 });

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
    }
}