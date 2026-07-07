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
    public partial class ADDBOMLIST : Form
    {
        public ADDBOMLIST()
        {
            InitializeComponent();
        }
        private void BIND_subcategoryname_joborder(Int32 p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getsubcategorynamebyid("bindcategoryname", p);
            if (dt.Rows.Count > 0)
            {

                ddlitemname_joborder.DataSource = dt;
                ddlitemname_joborder.DisplayMember = "subcategoryname";
                ddlitemname_joborder.ValueMember = "trimssubcategoryid";

            }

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
        private void ADDBOMLIST_Load(object sender, EventArgs e)
        {
            bind_categoryname(); bind_currencyname();
            this.WindowState = FormWindowState.Maximized;
        }
        private void Clear_Grid_Check1()
        {
            foreach (DataGridViewRow dr in gvorderlist.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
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

        private void ddlcategoryname_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void ddlcategoryname_SelectedValueChanged(object sender, EventArgs e)
        {
            pnlfb.Visible = false; pnltrimspurchasemode.Visible = false;
            pnljoborder.Visible = false;

            if (ddlcategoryname.SelectedValue.ToString() == "1")
            {
                pnlfb.Visible = true; pnlfb.BringToFront();
                bind_FABRICITEMLIST();
            }
            else if (ddlcategoryname.SelectedValue.ToString() == "5")
            {
                pnljoborder.Visible = true; pnljoborder.BringToFront(); BIND_subcategoryname_joborder(5);
            }
            else
            {
                pnltrimspurchasemode.Visible = true; pnltrimspurchasemode.BringToFront();
                BIND_subcategoryname1();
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
        private void GETBOOKINGORDERLIST()
        {
            DataTable dt1 = new DataTable();
            DataTable dtmerge = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvorderlist.DataSource = null;
            ddlcategoryname.Enabled = true;
            pnlfb.Enabled = true;
            pnltrimspurchasemode.Enabled = true;
            dt1 = null;
            if (ddlbookno.Text.ToString() != "")
            {
                dt1 = bal.Getsubcategorynamebyid("getorderlistbybookno", Convert.ToInt32(ddlbookno.Text.ToString()));
                //dtmerge.Merge(dt1);
                if (dt1 != null && dt1.Rows.Count > 0)
                {


                    //dtmain = dtmerge;
                    gvorderlist.DataSource = dt1;

                    lblbomstatus.Text = "BOM STATUS : " + dt1.Rows[0]["bomstatus"].ToString().ToUpper();

                    if (dt1.Rows[0]["bomstatus"].ToString().ToUpper() == "CLOSED")
                    {
                        ddlcategoryname.Enabled = false;
                        pnlfb.Enabled = false;
                        pnltrimspurchasemode.Enabled = false;
                    }
                    Common.gridcolor1(gvorderlist);
                }
            }
        }
        private void ddlbookno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (ddlbookno.Text != "")
                {
                    GETBOOKINGORDERLIST();
                    bind_bomlist();
                }
            }
        }

        private void bind_bomlist()
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            gvbom.DataSource = dt;
            dt = bal.IU_bomlist_bomlist("_bmlist", Convert.ToInt32(ddlbookno.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                gvbom.DataSource = dt;
                Common.gridcolor2(gvbom);
                //gvbom.AutoSize = true;
                //gvbom.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvbom.Columns["BOMITEMID"].Visible = false;
                gvbom.Columns[0].Width = 50;
                gvbom.Columns["DATE"].Width = 80;
                gvbom.Columns["CATEGORYNAME"].Width = 80;
                gvbom.Columns["ITEM NAME"].Width = 130;
                gvbom.Columns["ITEM DESCRIPTION"].Width = 350;
                gvbom.Columns["GMT COL"].Width = 85;
                gvbom.Columns["ORD  QTY"].Width = 50;
                gvbom.Columns["CONS."].Width = 50;
                gvbom.Columns["EXE  (%)"].Width = 50;
                gvbom.Columns["UOM"].Width = 50;
                gvbom.Columns["REQ  QTY"].Width = 50;
                gvbom.Columns["status"].Width = 90;
                gvbom.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvbom.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvbom.DefaultCellStyle.BackColor = Color.AliceBlue;
            }
        }

        private void gvbom_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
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
        public void Calculate_totalqty_fabric(decimal _consuption, decimal _excess)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            //_ttqty = Convert.ToDecimal(txtttqty.Text) * _consuption;
            //_ttqty = _ttqty * totalexces;


            txtpqtyfabr.Text = _ttqty.ToString();

            if (ddlunitfabr.Text.ToUpper() == "MTR")
            {
                totalexces = Convert.ToDecimal(Convert.ToDecimal(txtfabexcess.Text) + Convert.ToDecimal("100.00")) / 100;

                _ttqty = Convert.ToDecimal(txtfabttqty.Text) * Convert.ToDecimal(txtfabconsup.Text);

                _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);

                _ttqty = decimal.Round(_ttqty);
            }
            if (ddlunitfabr.Text.ToUpper() == "YARD")
            {

                totalexces = Convert.ToDecimal(Convert.ToDecimal(txtfabexcess.Text) + Convert.ToDecimal("100.00")) / 100;

                _ttqty = Convert.ToDecimal(txtfabttqty.Text) * Convert.ToDecimal(txtfabconsup.Text);


                _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);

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
            txtpqtyfabr.Text = _ttqty.ToString();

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
            Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));
            //txttotalrunningyard.Text = Convert.ToString(Convert.ToDecimal(txtfabconsup.Text) * Convert.ToDecimal(txtfabttqty.Text));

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
            Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));
        }
        private void clear_fabricpanel()
        {

            txtfabcomp.Text = "";
            txtfabbcr.Text = "";
            txtfabcolr.Text = "";
            txtfabconsup.Text = "";
            txtetfno.Text = "";
            txtfabexcess.Text = "";
            txtfabttqty.Text = "0";
            txtpqtyfabr.Text = "";

        }


        private bool Validation_Fabric()
        {
            bool flag = false;

            try
            {

                if (txtetfno.Text.ToString().Trim() == "" || txtetfno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ETFNO!"); txtetfno.Focus();
                }
                else if (txtfabcolr.Text.ToString().Trim() == "" || txtfabcolr.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Color!"); txtfabcolr.Focus();
                }
                else if (ddlunitfabr.Text.ToString().Trim() == "" || ddlunitfabr.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Unit!"); ddlunitfabr.Focus();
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


        private bool Validation_Delete_byreserveqty(Int32 _bomitemid)
        {
            bool flag = false;

            try
            {

                if (_bomitemid > 0)
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;
                    dt = bal.getbookinglistbyid("chkreserveqtybydeletemode", _bomitemid);
                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("YOU HAVE RESERVE SELECTED ITEM PLEASE CHECK RESERVEQTY, NOT ALLOW DELETE RECORD", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        flag = false;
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
        public decimal Calculate_totalqty_fabric1(Int32 _qty, string _unitqty, decimal _consuption, decimal _excess)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            //_ttqty = Convert.ToDecimal(txtttqty.Text) * _consuption;
            //_ttqty = _ttqty * totalexces;


            //txtpqtyfabr.Text = _ttqty.ToString();

            if (_unitqty.ToUpper() == "MTR")
            {

                totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

                _ttqty = Convert.ToDecimal(_qty) * Convert.ToDecimal(_consuption);


                _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);

                _ttqty = decimal.Round(_ttqty);
            }
            if (_unitqty.ToUpper() == "YARD")
            {

                totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

                _ttqty = Convert.ToDecimal(_qty) * Convert.ToDecimal(_consuption);


                _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);

                _ttqty = (Convert.ToDecimal(_ttqty)) / Convert.ToDecimal(0.9144); //MTR TO YARD
                _ttqty = decimal.Round(_ttqty, 2);
                _ttqty = decimal.Round(_ttqty);
            }
            if (_unitqty.ToUpper() == "KGS")
            {
                if (Validation_kgs().Equals(true))
                {
                    decimal _totalcal = decimal.Zero;
                    _totalcal = Convert.ToDecimal(TXTWEIGHT.Text) * Convert.ToDecimal(TXTWIDTH.Text);

                    totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

                    _ttqty = Convert.ToDecimal(_qty) * Convert.ToDecimal(_consuption);

                    _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);
                    _ttqty = Convert.ToDecimal(_totalcal) * Convert.ToDecimal(_ttqty);
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(1000);
                }
            }
            return _ttqty;
            //txtpqtyfabr.Text = _ttqty.ToString();

        }
        private void bind_bomlistbypending_FABRIC()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            decimal _oqty = decimal.Zero;
            dt = null;
            gvbom.DataSource = null;
            dt = bal.getbookinglistbyid("getbomlistbypendingbyuserid_FABRIC", Convert.ToInt32(ddlbookno.Text.ToString()));
            if (dt.Rows.Count > 0)
            {
                gvbom.DataSource = dt;
                Common.gridcolor1(gvbom);
                gvbom.Columns["BOMITEMID"].Visible = false;
                gvbom.Columns[0].Width = 50;
                gvbom.Columns["DATE"].Width = 80;
                gvbom.Columns["CATEGORYNAME"].Width = 80;
                gvbom.Columns["ITEM  NAME"].Width = 130;
                gvbom.Columns["ITEM DESCRIPTION"].Width = 350;
                gvbom.Columns["GMT COL"].Width = 85;
                gvbom.Columns["ORD  QTY"].Width = 50;
                gvbom.Columns["CONS."].Width = 50;
                gvbom.Columns["EXE  (%)"].Width = 50;
                gvbom.Columns["UOM"].Width = 50;
                gvbom.Columns["REQ  QTY"].Width = 50;
                gvbom.Columns["status"].Width = 90;

            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Int32 _orderqty = 0;
            txtfabttqty.Text = "0";

            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {

                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {

                    //_orderqty += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                    //txtetfno.Text = rw.Cells["etfno"].Value.ToString();
                    //txtfabcolr.Text = rw.Cells["color"].Value.ToString();

                    //_styleoreritemid = Convert.ToInt32(rw.Cells["STYLEORDERITEMID"].Value.ToString());

                    txtfabttqty.Text = Convert.ToString(Convert.ToInt32(rw.Cells["orderqty"].Value.ToString()));

                    string _status = "";
                    //if (txtpqtyfabr.Text == "0") { _status = "RESERVE"; } else { _status = "PENDING"; }
                    _status = "PENDING";

                    erpdbDataContext context = new erpdbDataContext();
                    //add creating bom
                    if (txtfabexcess.Text == "")
                    {
                        txtfabexcess.Text = "0";
                    }
                    if (txtfabconsup.Text == "")
                    {
                        txtfabconsup.Text = "0";
                    }
                    decimal _ttrequiredqty = decimal.Zero;
                    _ttrequiredqty = Calculate_totalqty_fabric1(Convert.ToInt32(txtfabttqty.Text), ddlunitfabr.Text.Trim().ToUpper(), Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));

                    if (Validation_Fabric().Equals(true))
                    {
                        createbomdetail c1 = new createbomdetail()
                        {
                            composition = txtfabcomp.Text.Trim().ToUpper(),
                            trimssubcategoryid = Convert.ToInt32(ddlsubcategoryname.SelectedValue.ToString()),
                            styleorderitemid = Convert.ToInt32(rw.Cells["STYLEORDERITEMID"].Value.ToString()),
                            buyercolorref = txtfabbcr.Text.Trim().ToUpper(),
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
                            styleorderid = Convert.ToInt32(ddlbookno.Text.ToString()),
                            status = _status,
                            totalqty = Convert.ToDecimal(txtpqtyfabr.Text.Trim().ToUpper()),
                            unitinqty = ddlunitfabr.Text.Trim().ToUpper(),
                            username = Common.userfirmname1,
                            totalrequiredqty = _ttrequiredqty,
                            lpoitemid = 0,
                            weight = TXTWEIGHT.Text,
                            width = TXTWIDTH.Text,
                            isallcolor = "NO",
                            itemid = 0,

                        };
                        context.createbomdetails.InsertOnSubmit(c1);
                        context.SubmitChanges();
                        MessageBox.Show("DATA ENTERED SUCCESSFULLY");
                        //bind_bomlistbypending_FABRIC();
                        //bind_bomlistbypending();
                        bind_bomlist();
                    }

                }
            }
            clear_fabricpanel();
            Clear_Grid_Check1();

        }

        private void gvorderlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvorderlist.IsCurrentCellDirty)
            {
                gvorderlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            clear_fabricpanel();
        }

        private void gvorderlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //button3.PerformClick();
            Int32 _orderqty = 0;
            txtfabttqty.Text = "0";
            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    _orderqty += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                    txtetfno.Text = rw.Cells["etfno"].Value.ToString();
                    txtfabcolr.Text = rw.Cells["color"].Value.ToString();
                    //_styleoreritemid = Convert.ToInt32(rw.Cells["STYLEORDERITEMID"].Value.ToString());
                    txtfabttqty.Text = Convert.ToString(_orderqty.ToString());
                }
                txtfabbcr.Focus();
            }
            lblbookqty.Text = _orderqty.ToString();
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
                BIND_subcategoryname1();
                ddlsubcategoryname.Text = dt.Rows[0][0].ToString().ToUpper();
                ddlitemref.Text = dt.Rows[0][1].ToString().ToUpper();
                txtsize.Text = dt.Rows[0][3].ToString().ToUpper();
                txtshaderef.Text = dt.Rows[0][2].ToString().ToUpper();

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
                ddlsubcategoryname1.Text = dt.Rows[0][0].ToString().ToUpper();
                ddlitemref.Text = dt.Rows[0][1].ToString().ToUpper();
                txtsize.Text = dt.Rows[0][3].ToString().ToUpper();
                txtshaderef.Text = dt.Rows[0][2].ToString().ToUpper();

            }
        }

        private void txtitemnumber_KeyPress(object sender, KeyPressEventArgs e)
        {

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

                ddlsize.Text = txtsize.Text.Trim().ToUpper();

            }
        }

        private void ddlsubcategoryname1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlsubcategoryname1_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlsubcategoryname1.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                bind_itemname1(); ddlitemname.Text = ddlsubcategoryname1.Text;
                
                BIND_ref(ddlsubcategoryname1.Text.Trim());
            }
        }

        private void ddlitemref_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlitemref_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlitemref.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                ddlitemreferencename.Text = ddlitemref.Text.Trim().ToUpper();
                BIND_shad(ddlsubcategoryname1.Text.Trim(), ddlitemref.Text.Trim().ToUpper());
            }
        }

        private void txtshaderef_SelectedValueChanged(object sender, EventArgs e)
        {
            if (txtshaderef.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                ddlshadereferencename.Text = txtshaderef.Text.Trim().ToUpper();
                BIND_size(ddlsubcategoryname1.Text.Trim(), ddlitemref.Text.Trim().ToUpper(), txtshaderef.Text.Trim().ToUpper());
            }

        }

        private void txtsize_SelectedValueChanged(object sender, EventArgs e)
        {
            if (txtsize.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.getitemidbyallitemlist1("getitemidbyallitemlist1", ddlsubcategoryname1.Text.Trim(), ddlitemref.Text.Trim().ToUpper(), txtshaderef.Text.Trim().ToUpper(), txtsize.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    txtitemnumber.Text = dt.Rows[0][0].ToString();
                    getpriceandcurrencybyitemid(Convert.ToInt32(txtitemnumber.Text));
                }
            }
        }
        public void Calculate_totalqty(decimal _consuption, decimal _excess, Int32 _OQTY)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            _ttqty = Convert.ToDecimal(_OQTY) * _consuption;
            _ttqty = _ttqty * totalexces;

            //txtmoq.Text = _ttqty.ToString();
            //txtpurqty.Text = _ttqty.ToString();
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
                else if (txtsize.Text.Trim() == "TEX-18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }

                else if (txtsize.Text.Trim() == "TEX-30")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "TEX-60")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "TEX-120")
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
            else if (ddlunitinqty.Text.ToUpper() == "KGS")
            {
                pnlpcstokgs.Visible = true;
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(txtconvertintokgs.Text);
                _ttqty = decimal.Round(_ttqty);

            }
            else if (ddlunitinqty.Text.ToUpper() == "CRTN")
            {
                decimal _totalqty = decimal.Zero;

                //_totalqty = Convert.ToInt32(txtttqty.Text);

                //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                //ttqty = _totalqty / Convert.ToDecimal(_consuption);
                //_ttqty = Convert.ToDecimal(totalexces) * _totalqty;

                _totalqty = Convert.ToDecimal(_ttqty);
                totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                _totalqty = _totalqty / Convert.ToDecimal(_consuption);
                _totalqty = Convert.ToDecimal(totalexces) * _totalqty;
                _ttqty = _totalqty;
                _ttqty = decimal.Round(_ttqty);
            }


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
            try
            {
                Int32 _OQTY = 0;
                foreach (DataGridViewRow rw in gvorderlist.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        _OQTY += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                        //txtcolor.Text = rw.Cells["color"].Value.ToString();
                        //txtttqty.Text = Convert.ToString(_orderqty.ToString());
                        //_styleoreritemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                    }

                }
                Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), _OQTY);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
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
                Int32 _OQTY = 0;
                foreach (DataGridViewRow rw in gvorderlist.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        _OQTY += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                        //txtcolor.Text = rw.Cells["color"].Value.ToString();
                        //txtttqty.Text = Convert.ToString(_orderqty.ToString());
                        //_styleoreritemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                    }

                }
                Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), _OQTY);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }

        }

        private void ddlunitinqty_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlpcstokgs.Visible = false;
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
                Int32 _OQTY = 0;
                foreach (DataGridViewRow rw in gvorderlist.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        _OQTY += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                        //txtcolor.Text = rw.Cells["color"].Value.ToString();
                        //txtttqty.Text = Convert.ToString(_orderqty.ToString());
                        //_styleoreritemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                    }

                }
                Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), _OQTY);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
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
                else if (txtsize.Text.Trim() == "TKT-120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "TEX120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }

                else if (txtsize.Text.Trim() == "TEX-120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (txtsize.Text.Trim() == "TEX18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "TEX30")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (txtsize.Text.Trim() == "TEX-18")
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
            else if (ddlunitinqty.Text.ToUpper() == "KGS")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(txtconvertintokgs.Text);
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
        private void btnadd_Click(object sender, EventArgs e)
        {
            //add trims order into bom list
            erpdbDataContext context = new erpdbDataContext();

            //if (Validation_CHECKITEMNO().Equals(true))
            //{
            string _stockstatus = string.Empty;
            if (rbtbuyercost.Checked == true) { _stockstatus = rbtbuyercost.Text.ToUpper(); }
            else if (rbtmerchcommonstock.Checked == true) { _stockstatus = rbtmerchcommonstock.Text.ToUpper(); }
            else if (rbtonetoone.Checked == true) { _stockstatus = rbtonetoone.Text.ToUpper(); }
            else if (rbtprogrammebooking.Checked == true) { _stockstatus = rbtprogrammebooking.Text.ToUpper(); }


            string _isallcolor = "NO";
            if (chkallcolor.Checked == true)
            {
                _isallcolor = "YES";
                Int32 _styleoreritemid = 0;
                Int32 _orderqty = 0;
                //txtttqty.Text = "0";
                foreach (DataGridViewRow rw in gvorderlist.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        _orderqty += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                        updateponobystyelorderitemid(Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString()));
                        //txtcolor.Text = rw.Cells["color"].Value.ToString();
                        //txtttqty.Text = Convert.ToString(_orderqty.ToString());
                        _styleoreritemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                        //
                    }
                }
                //txtttqty.Text = dm.Cells["orderqty"].Value.ToString(); //sizemain.Rows[k]["orderqty"].ToString();


                try
                {

                    //Calculate_totalqty1(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(dm.Cells["orderqty"].Value));

                    //decimal _ttqty11 = decimal.Zero;


                    //_ttqty11 =

                    App_Code.createbomdetail c1 = new garment_erp2.App_Code.createbomdetail()
                    {
                        itemreferencename = ddlitemref.Text.ToUpper(),
                        gender = txtgender.Text.ToUpper().ToString(),
                        styleorderid = Convert.ToInt32(ddlbookno.Text.ToString()),
                        trimssubcategoryid = Convert.ToInt32(getsubcategoryid(ddlsubcategoryname1.Text.ToString())),
                        styleorderitemid = Convert.ToInt32(_styleoreritemid),
                        color = "ALL COLOR",
                        consuption = Convert.ToString(txtconsuption.Text),
                        date = DateTime.Now.ToString("dd/MMM/yyyy"),
                        itemid = Convert.ToInt32(txtitemnumber.Text.Trim()),
                        //etfno = txtetfcreatebom.Text,
                        excess = Convert.ToString(txtexcess.Text),
                        lpono = null,
                        //placement = txtplacement.Text.Trim().ToUpper(),
                        grvno = "0",
                        barcode = null,
                        username = Common.username1,
                        vesselselingdate = null,
                        reserveid = 0,
                        orderqty = Convert.ToInt32(_orderqty),
                        regid = Common.UserID,
                        remark = "",
                        shadereference = txtshaderef.Text.ToUpper(),
                        size = txtsize.Text.Trim().ToUpper().ToString(),
                        count = txtsize.Text.Trim().ToUpper().ToString(),
                        status = "PENDING",
                        sizeqty = 0,
                        //totalqty = (Calculate_totalqty1_totalrequiredqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(_orderqty))),
                        trimsunitprice = Convert.ToDecimal(txtunitprice.Text.Trim()),
                        unitinqty = ddlunitinqty.Text.ToString(),
                        issizewise = "NO",
                        totalrequiredqty = Calculate_totalqty1_totalrequiredqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(_orderqty)),
                        isallcolor = _isallcolor,
                        grvqty = 0,
                        totalqty = Calculate_totalqty1_totalrequiredqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(_orderqty)),
                        stockstatus = _stockstatus,
                        totaltrimsamt = Convert.ToDecimal(txtunitprice.Text.Trim()) * (Calculate_totalqty1_totalrequiredqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(_orderqty))),
                        currencynam = ddlcurrencyname.Text.Trim(),

                    };
                    context.createbomdetails.InsertOnSubmit(c1);
                    context.SubmitChanges();
                    MessageBox.Show("DATA ENTERED SUCCESSFULL");
                    //Calculate_totalqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text));
                }
                catch (Exception e1)
                {
                    MessageBox.Show(e1.Message);
                }
            }
            else
            {
                _isallcolor = "NO";
                Int32 __styleoreritemid = 0;
                Int32 _orderqty = 0;
                //txtttqty.Text = "0";
                foreach (DataGridViewRow rw in gvorderlist.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        updateponobystyelorderitemid(Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString()));

                        try
                        {
                            App_Code.createbomdetail c1 = new garment_erp2.App_Code.createbomdetail()
                            {
                                itemreferencename = ddlitemref.Text.ToUpper(),
                                gender = txtgender.Text.ToUpper().ToString(),
                                styleorderid = Convert.ToInt32(ddlbookno.Text.ToString()),
                                trimssubcategoryid = Convert.ToInt32(getsubcategoryid(ddlsubcategoryname1.Text.ToString())),
                                styleorderitemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString()),
                                color = rw.Cells["color"].Value.ToString(),
                                consuption = Convert.ToString(txtconsuption.Text),
                                date = DateTime.Now.ToString("dd/MMM/yyyy"),
                                itemid = Convert.ToInt32(txtitemnumber.Text.Trim()),
                                //etfno = txtetfcreatebom.Text,
                                excess = Convert.ToString(txtexcess.Text),
                                lpono = null,
                                //placement = txtplacement.Text.Trim().ToUpper(),
                                grvno = "0",
                                barcode = null,
                                username = Common.username1,
                                vesselselingdate = null,
                                reserveid = 0,
                                orderqty = Convert.ToInt32(rw.Cells["ORDERQTY"].Value.ToString()),
                                regid = Common.UserID,
                                remark = "",
                                shadereference = txtshaderef.Text.ToUpper(),
                                size = txtsize.Text.Trim().ToUpper().ToString(),
                                count = txtsize.Text.Trim().ToUpper().ToString(),
                                status = "PENDING",
                                sizeqty = 0,
                                //totalqty = (Calculate_totalqty1_totalrequiredqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(_orderqty))),
                                trimsunitprice = Convert.ToDecimal(txtunitprice.Text.Trim()),
                                unitinqty = ddlunitinqty.Text.ToString(),
                                issizewise = "NO",
                                totalrequiredqty = Calculate_totalqty1_totalrequiredqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(rw.Cells["ORDERQTY"].Value.ToString())),
                                isallcolor = _isallcolor,
                                grvqty = 0,
                                totalqty = Calculate_totalqty1_totalrequiredqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(rw.Cells["ORDERQTY"].Value.ToString())),
                                stockstatus = _stockstatus,
                                totaltrimsamt = Convert.ToDecimal(txtunitprice.Text.Trim()) * Calculate_totalqty1_totalrequiredqty(Convert.ToDecimal(txtconsuption.Text), Convert.ToDecimal(txtexcess.Text), Convert.ToInt32(_orderqty)),
                                currencynam = ddlcurrencyname.Text.Trim(),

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
                MessageBox.Show("DATA ENTERED SUCCESSFULLY");


            }
            bind_bomlist();
            pnlpcstokgs.Visible = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            sample.BOMORDERLISTSHEET b = new BOMORDERLISTSHEET();
            b.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.styleordernumbers
                          where x.styleorderid == Convert.ToInt32(ddlbookno.Text.Trim())
                          select x).ToList();

            if (getall.Count() > 0)
            {
                foreach (styleordernumber sm in getall)
                {
                    sm.bomstatus = "CLOSED";
                    sm.bomclosingdate = Convert.ToString(DateTime.Now);
                    context.SubmitChanges();
                }
                MessageBox.Show(ddlbookno.Text + "  BOM CLOSED");

            }
        }

        private void btnselectall_orders_Click(object sender, EventArgs e)
        {
            ///select all orders
            ///

            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {
                rw.Cells[0].Value = true;
            }
        }

        private void btnunselectall_orders_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvorderlist.Rows)
            {
                dr.Cells[0].Value = false;

            }
        }

        private void gvbom_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }

        private void btnjoborderad_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            TXTPONO.Text = "";
            string strpono = "";
            var getpono = (from x in context.generatepos
                           where x.bookno == Convert.ToString(ddlbookno.Text)
                           select new
                           {
                               x.pono,
                           }).ToList();
            if (getpono.Count() > 0)
            {
                for (int k = 0; k < getpono.Count(); k++)
                {
                    if (k == 0)
                    {
                        strpono = getpono[k].pono.ToString();
                    }
                    else
                    {
                        if (strpono != getpono[k].pono.ToString())
                        {
                            strpono = strpono + "," + getpono[k].pono.ToString();
                        }
                    }
                }
            }
            TXTPONO.Text = strpono.ToString();

            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    //_orderqty += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                    //txtcolor.Text = rw.Cells["color"].Value.ToString();
                    //lblbookqty.Text = Convert.ToString(_orderqty.ToString());
                    //_styleoreritemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                    //txtetfno.Text = rw.Cells["etfno"].Value.ToString();

                    txttotalrunningyard.Text = Convert.ToString(Convert.ToDecimal(txtrunningyardconsuption.Text) * Convert.ToDecimal(rw.Cells["orderqty"].Value.ToString()));

                    decimal _noofrunningyardperyard = decimal.Zero;
                    decimal _needtobiascut = decimal.Zero;
                    _noofrunningyardperyard = Convert.ToDecimal((Convert.ToDecimal(txtwidthinmm.Text)) - (200));
                    _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2) / Convert.ToDecimal(txtsizeMM.Text);

                    _needtobiascut = Convert.ToDecimal(txttotalrunningyard.Text) / (_noofrunningyardperyard);
                    _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                    _needtobiascut = decimal.Round(_needtobiascut, 2);

                    _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                    txtrunningyardperyard.Text = _noofrunningyardperyard.ToString();
                    txtbiascut.Text = _needtobiascut.ToString();

                    App_Code.createbomdetail j = new createbomdetail()
                    {

                        styleorderid = Convert.ToInt32(ddlbookno.Text),
                        color = txtcolor_joborder.Text.Trim().ToUpper(),
                        date = DateTime.Now.ToString("dd/MMM/yyyy"),
                        cuttype = txtcutttype.Text.Trim().ToUpper(),
                        itemname = ddlitemname_joborder.Text.Trim().ToUpper(),
                        minwastage = Convert.ToString(200),
                        needbiascut = Convert.ToDecimal(txtbiascut.Text),
                        noofrunningyardperyard = Convert.ToDecimal(txtrunningyardperyard.Text),
                        orderqty = Convert.ToInt32(rw.Cells["orderqty"].Value.ToString()),
                        regid = Common.UserID,
                        size = txtsizeMM.Text.Trim(),
                        runningyard = Convert.ToDecimal(txtrunningyardconsuption.Text),
                        consuption = Convert.ToDecimal(txtrunningyardconsuption.Text).ToString(),
                        count = txtsizeMM.Text.Trim(),
                        ttlrunningyard = Convert.ToDecimal(txttotalrunningyard.Text.Trim()),
                        unitinqty = "YARD",
                        trimsunitprice = Convert.ToDecimal(txtunitprice_joborder.Text),
                        totaltrimsamt = Convert.ToDecimal(txtunitprice_joborder.Text) * Convert.ToDecimal(txtbiascut.Text),
                        fabricwidhinmm = txtwidthinmm.Text.Trim(),
                        etfno = txtetfno_joborder.Text.Trim().ToString(),
                        jobid = "0",
                        excess = "0",
                        pono = TXTPONO.Text,
                        lastupdatedate = null,
                        status = "PENDING",
                        isjoborder = "YES",
                        styleorderitemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString()),
                        totalqty = decimal.Zero,
                        trimssubcategoryid = Convert.ToInt32(ddlitemname_joborder.SelectedValue.ToString()),
                        itemreferencename = txtcutttype.Text.Trim().ToUpper(),
                        fabdono = 0,
                        totalrequiredqty = Convert.ToDecimal(txtbiascut.Text),
                        isallcolor = "NO",
                        ISDYING = "NO",
                        issizewise = "NO",
                    };

                    context.createbomdetails.InsertOnSubmit(j);
                    context.SubmitChanges();
                    //MessageBox.Show("JOB ID - " + j.jobitemid + "NUMBER GENERATED");
                }

            }
            bind_bomlist();
            txtcolor_joborder.Text = "";
            txtcutttype.Text = "";
            ddlsubcategoryname.Text = "";
            txtbiascut.Text = "";
            txtrunningyardperyard.Text = "";
            lblbookqty.Text = "0";
            txtconsuption.Text = "0";
            txtwidthinmm.Text = "";
            txtbiascut.Text = "";
        }
        private void bind_grid_joborder()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvbom.DataSource = null;
            dt = bal.IU_bomlist1("JOBWORKLISTBYZERO");

            if (dt.Rows.Count > 0)
            {
                gvbom.DataSource = dt;
                Common.gridcolor1(gvbom);
            }
        }

        private void txtwidthinch_TextChanged(object sender, EventArgs e)
        {
            txtwidthinmm.Text = Convert.ToString(Convert.ToDecimal(25.4) * Convert.ToDecimal(txtwidthinch.Text));
        }

        private void TXTSIZEINCH_TextChanged(object sender, EventArgs e)
        {
            txtsizeMM.Text = Convert.ToString(Convert.ToDecimal(25.4) * Convert.ToDecimal(TXTSIZEINCH.Text));
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtrunningyardconsuption_TextChanged(object sender, EventArgs e)
        {
            txttotalrunningyard.Text = Convert.ToString(Convert.ToDecimal(txtrunningyardconsuption.Text) * Convert.ToDecimal(lblbookqty.Text));
        }
        public void NeedBaisCutCalculate()
        {
            if (txtsize.Text != "")
            {


                decimal _noofrunningyardperyard = decimal.Zero;
                decimal _needtobiascut = decimal.Zero;
                _noofrunningyardperyard = Convert.ToDecimal((Convert.ToDecimal(txtwidthinmm.Text)) - (200));
                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2) / Convert.ToDecimal(txtsizeMM.Text);

                _needtobiascut = Convert.ToDecimal(txttotalrunningyard.Text) / (_noofrunningyardperyard);
                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                _needtobiascut = decimal.Round(_needtobiascut, 2);

                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                txtrunningyardperyard.Text = _noofrunningyardperyard.ToString();
                txtbiascut.Text = _needtobiascut.ToString();
            }
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

            if (TXTSIZEINCH.Text != "")
            {
                decimal _noofrunningyardperyard = decimal.Zero;
                decimal _needtobiascut = decimal.Zero;
                _noofrunningyardperyard = Convert.ToDecimal((Convert.ToDecimal(txtwidthinmm.Text)) - (200));
                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2) / Convert.ToDecimal(txtsizeMM.Text);

                _needtobiascut = Convert.ToDecimal(txttotalrunningyard.Text) / (_noofrunningyardperyard);
                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                _needtobiascut = decimal.Round(_needtobiascut, 2);

                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                txtrunningyardperyard.Text = _noofrunningyardperyard.ToString();
                txtbiascut.Text = _needtobiascut.ToString();
            }
        }

        private void txtwidthinmm_TextChanged(object sender, EventArgs e)
        {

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
                MessageBox.Show("Not Allowed more then 5 Digit...!!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtexcess.Focus();
            }
            LEAVECOLOR(sender, e);
        }
        public void LEAVECOLOR(object sender, EventArgs e)
        {
            TextBox a = (TextBox)sender;
            a.BackColor = Color.White;
        }

        private void pnltrimspurchasemode_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAddNewItem_Click(object sender, EventArgs e)
        {
            pnlCreate.Visible = true;
            //bind_categoryname1();
            bind_itemname1();
            pnlCreate.BringToFront();
        }

        private void bind_categoryname1()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getsubcategoryname("bindtrimscategoryname");
            ddlcategoryname.DataSource = dt;
            ddlcategoryname.DisplayMember = "trimscategoryname";
            ddlcategoryname.ValueMember = "trimscategoryid";
        }

        private void bind_itemname1()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GetTrimsMasterItemname("bind_itemname");
            if (dt.Rows.Count > 0)
            {
                ddlitemname.DataSource = dt;
                ddlitemname.DisplayMember = "subcategoryname";
                ddlitemname.ValueMember = "trimssubcategoryid";

            }

        }
        private bool Validation_TrimsItem()
        {
            bool flag = false;

            try
            {

                if (ddlitemname.SelectedValue.ToString().Trim() == "" || ddlitemname.SelectedValue.ToString().Trim() == null)
                {
                    MessageBox.Show("ItemName Null Value Not Allowed!"); ddlitemname.Focus();
                }
                if (ddlitemreferencename.Text.ToString().Trim() == "" || ddlitemreferencename.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("ItemReference  Null Value Not Allowed!"); ddlitemreferencename.Focus();
                }
                if (ddlsize.Text.ToString().Trim() == "" || ddlsize.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Size  Null Value Not Allowed!"); ddlsize.Focus();
                }
                if (ddlshadereferencename.Text.ToString().Trim() == "" || ddlshadereferencename.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("ShadeReference  Null Value Not Allowed!"); ddlsize.Focus();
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
        private void btnupdateaudit_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (Validation_TrimsItem().Equals(true))
            {
                App_Code.tempitemdetail TM = new garment_erp2.App_Code.tempitemdetail()
                {
                    isactive = true,
                    itemname = ddlitemname.Text.ToString().ToUpper(),
                    @ref = ddlitemreferencename.Text.Trim().ToString().ToUpper(),
                    shad = ddlshadereferencename.Text.Trim().ToString().ToUpper(),
                    size = ddlsize.Text.Trim().ToString().ToUpper(),

                };
                context.tempitemdetails.InsertOnSubmit(TM);
                context.SubmitChanges();
                MessageBox.Show(TM.tempid + " ITEM NUMBER GENERATED");
                txtitemnumber.Text = TM.tempid.ToString();
                getitemlistbyid(Convert.ToInt32(txtitemnumber.Text));
                getpriceandcurrencybyitemid(Convert.ToInt32(txtitemnumber.Text));
                pnlCreate.Visible = false;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            pnlCreate.Visible = false;
        }

        private void txtitemnumber_TextChanged(object sender, EventArgs e)
        {

        }
    }

}
