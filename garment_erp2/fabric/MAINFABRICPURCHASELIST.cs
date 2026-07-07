using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Mail;
using System.Net;
using garment_erp2.App_Code;

namespace garment_erp2.fabric
{
    public partial class MAINFABRICPURCHASELIST : Form
    {
        DataTable dtmain = new DataTable();
        public string mode;
        public int[] OrderIdList;
        string _color = "";
        string _etfno = "";
        Int32 _styleorderitemid = 0;
        public Int32 _lpono = 0;
        decimal _requiredqty = decimal.Zero;

        public MAINFABRICPURCHASELIST()
        {
            InitializeComponent();
            ddlpireferencetype.SelectedIndex = 0;
        }
        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnsearchlpono_Click(object sender, EventArgs e)
        {
            bind_purchaseorder1(Convert.ToInt32(txtsearchlpono.Text));
        }
        public void bind_purchaseorder1(Int32 _lpono)
        {


            txtusername.Text = Common.Username1;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt2 = null;
            dt3 = null;
            gvfabricorder.DataSource = null;
            dt = bal.Getsubcategorynamebyid("fabricpurchaseorderbylpono", _lpono);

            if (dt.Rows.Count <= 0) { dt = bal.Getsubcategorynamebyid2("fabricpurchaseorderbylpono", _lpono); }

            dt2 = bal.Getsubcategorynamebyid("getsupplierdetailsbylpono", _lpono);

            if (dt2.Rows.Count <= 0) { dt2 = bal.Getsubcategorynamebyid2("getsupplierdetailsbylpono", _lpono); }

            dt3 = bal.Getsubcategorynamebyid("sum_bylpono", _lpono);
            if (dt3.Rows.Count <= 0) { dt3 = bal.Getsubcategorynamebyid2("sum_bylpono", _lpono); }

            if (dt != null && dt.Rows.Count > 0)
            {
                gvfabricorder.DataSource = dt;

                gvfabricorder.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvfabricorder.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


                gvfabricorder.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvfabricorder.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvfabricorder.RowHeadersDefaultCellStyle.BackColor = Color.Black;


                if (dt2 != null && dt2.Rows.Count > 0)
                {
                    txtsuppliername.Text = dt2.Rows[0]["suppliername"].ToString();
                    txtshipby.Text = dt2.Rows[0]["shipby"].ToString();
                    txtpriceoption.Text = dt2.Rows[0]["priceoption"].ToString();
                    txtportofdischarge.Text = dt2.Rows[0]["portofdischarge"].ToString();
                    TXTPARTIALSHIPMENT.Text = dt2.Rows[0]["partialshipment"].ToString();
                    txtstatus.Text = dt.Rows[0]["status"].ToString();
                    TXTBANKNAME.Text = dt2.Rows[0]["bankname"].ToString();
                    txtapprovedby.Text = dt2.Rows[0]["approvedby"].ToString();
                    txtplanceofdelevery.Text = dt2.Rows[0]["finaldestination"].ToString();
                    if (dt3 != null && dt3.Rows.Count > 0)
                    {
                        txtTOrderqty.Text = dt3.Rows[0]["moq"].ToString();
                        txtTTamt.Text = dt3.Rows[0]["totalusdprice"].ToString();
                        txtTAmount.Text = dt3.Rows[0]["totalaedprice"].ToString();
                    }
                    lblcurrencyname.Text = dt.Rows[0]["currencyname"].ToString();

                    if (txtTAmount.Text.Trim() != "")
                    {
                        RS_N2W1 r = new RS_N2W1();
                        txtamtinword.Text = Convert.ToString(r.changeCurrencyToWords(Convert.ToDouble(txtTAmount.Text))).ToUpper();
                    }
                }
            }
            else
            {
                MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
            gvfabricpurchase1.DataSource = null;
            Int32 _TOqty = 0;
            decimal _ttamt = decimal.Zero;
            decimal _ttamtaed = decimal.Zero;

            if (dt != null && dt.Rows.Count > 0)
            {

                gvfabricpurchase1.DataSource = dt;

                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    _TOqty += Convert.ToInt32(dt.Rows[j]["moq"].ToString());
                    _ttamt += Convert.ToDecimal(dt.Rows[j]["totalusdprice"].ToString());
                    _ttamtaed += Convert.ToDecimal(dt.Rows[j]["totalusdprice"].ToString()) * Convert.ToDecimal(3.675);
                }
                lblcurrencyname.Text = dt.Rows[0]["currencyname"].ToString();
                txtTOqty1.Text = _TOqty.ToString();
                txttamt1.Text = _ttamt.ToString();
                txtTamtAED1.Text = _ttamtaed.ToString();

            }

        }

        private void MAINFABRICPURCHASELIST_Load(object sender, EventArgs e)
        {
            ddlonthewaymerch.Enabled = false;
            ddlonthewaysupplierlist.Enabled = false;
            ddlmerchname.Enabled = false;
            Control_tabindex();
            //bind_orderitemlist();
            Bind_Supplier();
            bind_bank();
            bind_finishingref();
            bind_paymentterms();
            bind_handloomref();
            bind_portofdischarge();
            bind_currencyname();
            txtpurchaseorderdate1.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            txtbuyername1.Text = Common.Username1.ToString(); txtbuyername1.ReadOnly = true;
            bind_fabricorderlist();
            bind_fabricitemlist();
            bind_merch();
            bind_onthewayfabric();
            bind_onthewaysearchoption();
            bind_portofloading();
        }

        private void bind_portofloading()
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.GetPACKINGLIST("getportofloading");
            if (dt.Rows.Count > 0)
            {
                ddlportofloading.DataSource = dt;
                ddlportofloading.DisplayMember = "portofloading";
                ddlportofloading.ValueMember = "portofloading";

            }

        }

        private void bind_onthewaysearchoption()
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("onthewayusernamelist");
            if (dt.Rows.Count > 0)
            {
                ddlonthewaymerch.DataSource = dt;
                ddlonthewaymerch.DisplayMember = "USERNAME";
                ddlonthewaymerch.ValueMember = "USERNAME";

            }
            dt1 = bal.IU_bomlist1("ONTHEWAYSUPPLIERLIST");
            if (dt1.Rows.Count > 0)
            {
                ddlonthewaysupplierlist.DataSource = dt1;
                ddlonthewaysupplierlist.DisplayMember = "suppliername";
                ddlonthewaysupplierlist.ValueMember = "suppliername";

            }

        }

        private void bind_onthewayfabric()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("onthewayfabriclist");
            if (dt.Rows.Count > 0)
            {
                gvonthewayfabricreport.DataSource = dt;
                SetBorderAndGridlineStyles();
            }
        }

        private void bind_paymentterms()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var query1 = (from x in context.paymenttermsandconditions
                          select new
                          {
                              x.paymenttermsandcondition1
                          }).ToList();

            if (query1.Count() > 0)
            {
                txtpaymentandterms1.DataSource = query1;
                txtpaymentandterms1.DisplayMember = "paymenttermsandcondition1";
                txtpaymentandterms1.ValueMember = "paymenttermsandcondition1";
            }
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

            ddlcurrencyname1.DataSource = query1;
            ddlcurrencyname1.DisplayMember = "currencyname";
            ddlcurrencyname1.ValueMember = "currencyid";
        }
        //finishingref
        private void bind_finishingref()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpklist("finishingref");

            if (dt.Rows.Count > 0)
            {
                txtfinishingref1.DataSource = dt;
                txtfinishingref1.DisplayMember = "finishingref";
                txtfinishingref1.ValueMember = "finishingref";

                txtfinishingref.DataSource = dt;
                txtfinishingref.DisplayMember = "finishingref";
                txtfinishingref.ValueMember = "finishingref";

            }
        }
        private void bind_handloomref()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpklist("gethandloomlist");

            if (dt.Rows.Count > 0)
            {
                txthandloomref1.DataSource = dt;
                txthandloomref1.DisplayMember = "handloomref";
                txthandloomref1.ValueMember = "handloomref";

                txthandloomref.DataSource = dt;
                txthandloomref.DisplayMember = "handloomref";
                txthandloomref.ValueMember = "handloomref";

            }

        }
        private void bind_portofdischarge()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpklist("portofdischarge");

            ddlportofdischarge1.DataSource = dt;
            ddlportofdischarge1.DisplayMember = "portofdischarge";
            ddlportofdischarge1.ValueMember = "portofdischarge";

            ddldelever1.DataSource = dt;
            ddldelever1.DisplayMember = "portofdischarge";
            ddldelever1.ValueMember = "portofdischarge";

            ddlportofdischarge.DataSource = dt;
            ddlportofdischarge.DisplayMember = "portofdischarge";
            ddlportofdischarge.ValueMember = "portofdischarge";

            ddldelever.DataSource = dt;
            ddldelever.DisplayMember = "portofdischarge";
            ddldelever.ValueMember = "portofdischarge";

        }
        private void bind_bank()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dt = bal.Getpklist("bankname");

            if (dt.Rows.Count > 0)
            {
                txtbankname1.DataSource = dt;
                txtbankname1.DisplayMember = "bankname";
                txtbankname1.ValueMember = "bankname";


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
                txtsuppliername1.DataSource = dt;
                txtsuppliername1.DisplayMember = "suppliername";
                txtsuppliername1.ValueMember = "suppliername";

                txtupdatesuppliername.DataSource = dt;
                txtupdatesuppliername.DisplayMember = "suppliername";
                txtupdatesuppliername.ValueMember = "suppliername";


                //txtsuppliername.DataSource = dt;
                //txtsuppliername.DisplayMember = "suppliername";
                //txtsuppliername.ValueMember = "suppliername";

            }

        }

        private void bind_merch()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getsubcategoryname("bindallmerch_fabricorder");
            if (dt.Rows.Count > 0)
            {

                ddlmerchname.DataSource = dt;
                ddlmerchname.DisplayMember = "username";
                ddlmerchname.ValueMember = "username";
                //comboBox1.Items.Insert(0, "--select---");


            }
        }

        private void bind_fabricorderlist()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //sp -getfabricorderlist

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getontheways("getfabricorderlist");
            gvorderlist.DataSource = null;
            dtmain = dt;
            if (dt.Rows.Count > 0)
            {
                gvorderlist.DataSource = dt;
                gvorderlist.Columns["styleorderitemid"].Visible = false;
                gvorderlist.Columns["bomitemid"].Visible = false;

                gvorderlist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvorderlist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvorderlist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvorderlist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvorderlist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                gvorderlist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                gvorderlist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                SetBorderAndGridlineStyles();

            }

        }

        public string CurrentFinancialYear(DateTime dat)
        {
            string fyear = "";
            if (dat.ToString() == "" || dat == null) { dat = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")); }
            int y = dat.Year;
            int m = dat.Month;
            if (m <= 3)
            { fyear = y - 1 + "-" + y.ToString().Substring(2); }
            else if (m > 3)
            { fyear = y + "-" + (y + 1).ToString().Substring(2); }
            return fyear;
        }
        private String GETMONTHS(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 1:
                    name = "JAN";
                    break;
                case 2:
                    name = "FAB";
                    break;
                case 3:
                    name = "MARCH";
                    break;
                case 4:
                    name = "APR";
                    break;
                case 5:
                    name = "MAY";
                    break;
                case 6:
                    name = "JUN";
                    break;
                case 7:
                    name = "JULY";
                    break;
                case 8:
                    name = "AUG";
                    break;
                case 9:
                    name = "SEP";
                    break;
                case 10:
                    name = "OCT";
                    break;
                case 11:
                    name = "NOV";
                    break;
                case 12:
                    name = "DEC";
                    break;
                default:

                    break;
            }
            return name;
        }

        private void clear()
        {
            chkmerchandiser.Checked = false;
        }
        private void Control_tabindex()
        {
            panel1.TabIndex = 0;
            chkmerchandiser.TabIndex = 3;
            ddlmerchname.TabIndex = 4;
            btnsearch.TabIndex = 5;
            btncancel.TabIndex = 6;
            gvorderlist.TabIndex = 7;

        }

        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvorderlist.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }
        private void Clear_Grid_Check1()
        {
            foreach (DataGridViewRow dr in gvfborder1.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }

        private void btnClear1_Click(object sender, EventArgs e)
        {
            Clear_Grid_Check(); clear();
        }
        private void chkmerchandiser_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmerchandiser.Checked == true)
            {
                ddlmerchname.Enabled = true; ddlmerchname.Focus();
            }
            else if (chkmerchandiser.Checked == false)
            {
                ddlmerchname.Enabled = false;
                bind_fabricorderlist();

            }
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            ddlmerchname.Enabled = false;
            Control_tabindex();
            bind_fabricorderlist();
            chkmerchandiser.Checked = false;
            //bind_merch();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            gvorderlist.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getontheways("getfabricorderlist");

            if (dt.Rows.Count > 0)
            {
                dtmain = dt;
                if (chkmerchandiser.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dtmain.DefaultView;
                    dv1.RowFilter = "merchandisername= '" + ddlmerchname.Text.Trim().ToUpper() + "'";
                    dt = dv1.ToTable();
                }
                dtmain = dt;
                gvorderlist.DataSource = dt;

                gvorderlist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvorderlist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvorderlist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvorderlist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvorderlist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                gvorderlist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                gvorderlist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
                SetBorderAndGridlineStyles();

            }
            else
            {
                MessageBox.Show("Matched Data Not Found!", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void SetBorderAndGridlineStyles()
        {
            this.gvorderlist.GridColor = Color.Black;
            this.gvorderlist.BorderStyle = BorderStyle.FixedSingle;
            this.gvorderlist.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvorderlist.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvorderlist.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;


            this.gvorderlist.GridColor = Color.Black;
            this.gvorderlist.BorderStyle = BorderStyle.FixedSingle;
            this.gvorderlist.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvorderlist.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvorderlist.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;


            this.gvonthewayfabricreport.GridColor = Color.Black;
            this.gvonthewayfabricreport.BorderStyle = BorderStyle.FixedSingle;
            this.gvonthewayfabricreport.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvonthewayfabricreport.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvonthewayfabricreport.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;


            this.gvonthewayfabricreport.GridColor = Color.Black;
            this.gvonthewayfabricreport.BorderStyle = BorderStyle.FixedSingle;
            this.gvonthewayfabricreport.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvonthewayfabricreport.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvonthewayfabricreport.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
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
        private void ddlmerchname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }
        private void btnprint_Click(object sender, EventArgs e)
        {
            //print optin for purchase order list 
            //fabricorderlistfrommerch.rpt

            //get print priview
            //print TRIMS PURCHASE ORDER List


            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    this.Text = this.Text + "     [Searching Please Wait...]";
                    this.Enabled = false;
                    System.Data.DataTable dtreport = new System.Data.DataTable();

                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    Int32 i = 0;
                    foreach (DataGridViewRow dr in gvorderlist.Rows)
                    {

                        if (dr.Cells[0].Value != null)
                        {
                            i += 1;
                            Int32 _bomitemid = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                            dt = bal.GetPOSheet("getfabricorderlistbyid", _bomitemid);
                            dtreport.Merge(dt);

                        }
                    }
                    if (i == 0)
                    {
                        dtreport = dtmain;
                    }
                    if (dtreport.Rows.Count > 0)
                    {

                        this.Text = "FABRIC ORDER LIST";
                        this.Enabled = true;

                        rptViewer r = new rptViewer();
                        r.View_Report("fabricorderlistfrommerch", "", dtreport, "L");
                        r.Show();
                    }
                    else
                    {
                        this.Text = "FABRIC ORDER LIST";
                        this.Enabled = true;

                        MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                }

            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }


        private void btncancel_Click_1(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click_1(object sender, EventArgs e)
        {

        }

        private void chkmerchandiser_CheckedChanged_1(object sender, EventArgs e)
        {
            if (chkmerchandiser.Checked == true)
            {
                ddlmerchname.Enabled = true; ddlmerchname.Focus();
            }
            else if (chkmerchandiser.Checked == false)
            {
                ddlmerchname.Enabled = false;
                bind_fabricorderlist();

            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            bind_purchaseorder(Convert.ToInt32(txtupdatelpono.Text));
        }
        public void bind_purchaseorder(Int32 _lpono)
        {
            //sp =fabricpurchaseorderbylpono

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt2 = null;
            dt3 = null;
            gvupdatefabric.DataSource = null;

            dt = bal.Getsubcategorynamebyid("fabricpurchaseorderbylpono", _lpono);

            //dt2 = bal.Getsubcategorynamebyid("getsupplierdetailsbylpono", _lpono);
            //dt3 = bal.Getsubcategorynamebyid("sum_bylpono", _lpono);

            //


            if (dt.Rows.Count <= 0) { dt = bal.Getsubcategorynamebyid2("fabricpurchaseorderbylpono", _lpono); }

            dt2 = bal.Getsubcategorynamebyid("getsupplierdetailsbylpono", _lpono);

            if (dt2.Rows.Count <= 0) { dt2 = bal.Getsubcategorynamebyid2("getsupplierdetailsbylpono", _lpono); }

            dt3 = bal.Getsubcategorynamebyid("sum_bylpono", _lpono);
            if (dt3.Rows.Count <= 0) { dt3 = bal.Getsubcategorynamebyid2("sum_bylpono", _lpono); }

            if (dt != null && dt.Rows.Count > 0)
            {

                gvupdatefabric.DataSource = dt;

                Common.gridcolor1(gvupdatefabric);

                Bind_Supplier();
                txtupdatesuppliername.Text = dt2.Rows[0]["suppliername"].ToString();
                txtupdatepaymentterms.Text = dt2.Rows[0]["paymentcode"].ToString();
                bind_handloomref();
                txtupdatehandloomref.Text = dt2.Rows[0]["handloomref"].ToString();

                txtupdatehandfeelref.Text = dt2.Rows[0]["handfeelref"].ToString();
                bind_bank();

                txtupdatebankname.Text = dt2.Rows[0]["bankname"].ToString();
                bind_portofdischarge();

                ddlupdateportofdischarge.Text = dt2.Rows[0]["portofdischarge"].ToString();

                ddlupdatepriceoption.Text = dt2.Rows[0]["priceoption"].ToString();
                ddlupdateshipmode.Text = dt2.Rows[0]["shipby"].ToString();

            }
        }

        private void label149_Click(object sender, EventArgs e)
        {

        }

        private void comboBox27_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label140_Click(object sender, EventArgs e)
        {

        }

        private void txtupdatelpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button6.PerformClick();
            }
        }
        private bool Validation_uploadingpackinglist()
        {
            bool flag = false;

            try
            {

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.getbookinglistbyid("checkgrvnogeneratedorno", Convert.ToInt32(txtupdatelpono.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("NOT ALLOWE TO UPDATE RECORD BECAUSE STOCK MANAGE ,KINDLY CONTACT AUTHORIZED PERSON ?", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    flag = false;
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
        private void button9_Click(object sender, EventArgs e)
        {
            //update purchase order
            if (Validation_uploadingpackinglist().Equals(true))
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                //UPDATE 
                foreach (DataGridViewRow rw in gvupdatefabric.Rows)
                {
                    this.Text = "PLEASE WAIT... WHILE UPDATING.";
                    this.Enabled = false;
                    gvupdatefabric.Enabled = false;

                    Int32 _BOMID = 0;
                    Int32 _bomitemid = Convert.ToInt32(rw.Cells["lpoitemid"].Value.ToString());
                    var updatefabricitem = (from x in context.fabricpurchaseitemorderlists
                                            where x.lpoitemid == _bomitemid
                                            select x).ToList();
                    if (updatefabricitem.Count() > 0)
                    {

                        _BOMID = Convert.ToInt32(updatefabricitem[0].bookitemid);

                        foreach (App_Code.fabricpurchaseitemorderlist c1 in updatefabricitem)
                        {

                            decimal _conversionvalue = decimal.Zero;
                            decimal _unitprice = decimal.Zero;
                            string _currencyname = "";

                            _conversionvalue = Common.Get_currencyconversion(ddlcurrencyname1.Text);
                            _currencyname = rw.Cells["currencyname"].Value.ToString();

                            if (_currencyname != "AED")
                            {
                                _conversionvalue = _conversionvalue * Convert.ToDecimal(Convert.ToDecimal(rw.Cells["unitprice"].Value.ToString()));
                                _unitprice = Convert.ToDecimal(Convert.ToDecimal(rw.Cells["unitprice"].Value.ToString()));
                            }
                            else
                            {
                                _conversionvalue = Convert.ToDecimal(rw.Cells["unitprice"].Value.ToString());
                                _conversionvalue = decimal.Round(_conversionvalue, 2);
                                _unitprice = Convert.ToDecimal(Convert.ToDecimal(rw.Cells["unitprice"].Value.ToString()));
                            }

                            //c1.bookitemid = _bomitemid;
                            c1.color = rw.Cells["color"].Value.ToString();
                            c1.composition = rw.Cells["composition"].Value.ToString();
                            c1.etfno = rw.Cells["etfno"].Value.ToString();
                            c1.currencyname = rw.Cells["currencyname"].Value.ToString();
                            c1.lpono = Convert.ToInt32(txtupdatelpono.Text);
                            c1.vesselsailingdate = rw.Cells["vesselsailingdate"].Value.ToString();
                            c1.moq = Convert.ToInt32(rw.Cells["moq"].Value.ToString());
                            //c1.invoiceqty = Convert.ToDecimal(rw.Cells["invoiceqty"].Value.ToString());
                            //c1.piqty = Convert.ToDecimal(rw.Cells["piqty"].Value.ToString());
                            c1.inusedunitprice = Convert.ToDecimal(rw.Cells["unitprice"].Value.ToString());
                            c1.inaedunitprice = Convert.ToDecimal(rw.Cells["inaedunitprice"].Value.ToString()) * Convert.ToDecimal(3.678);
                            c1.totalusdprice = Convert.ToDecimal(rw.Cells["moq"].Value.ToString()) * Convert.ToDecimal(rw.Cells["unitprice"].Value.ToString());
                            c1.totalaedprice = (Convert.ToDecimal(rw.Cells["moq"].Value.ToString()) * Convert.ToDecimal(_conversionvalue) * (Convert.ToDecimal(3.675)));

                            context.SubmitChanges();

                        }
                        //fabricpudateavailableqty(Convert.ToInt32(f1.lpono));

                    }

                    var updatelpo = (from x in context.createbomdetails
                                     where x.bomitemid == _BOMID
                                     select x).ToList();
                    if (updatelpo.Count() > 0)
                    {

                        foreach (App_Code.createbomdetail c in updatelpo)
                        {
                            c.color = rw.Cells["color"].Value.ToString();
                            c.composition = rw.Cells["composition"].Value.ToString();
                            c.etfno = rw.Cells["etfno"].Value.ToString();
                            c.lpodate = rw.Cells["date"].Value.ToString();
                            c.lpono = txtupdatelpono.Text;
                            c.unitinqty = rw.Cells["unitinqty"].Value.ToString();
                            c.vesselselingdate = rw.Cells["vesselsailingdate"].Value.ToString();
                            context.SubmitChanges();

                        }
                    }
                    var updatepi = (from x in context.fabricpurchaseorderlists
                                    where x.lpono == Convert.ToInt32(txtupdatelpono.Text)
                                    select x).ToList();
                    if (updatepi.Count() > 0)
                    {
                        foreach (App_Code.fabricpurchaseorderlist f in updatepi)
                        {
                            f.pireferenceno = rw.Cells["PINO"].Value.ToString();
                            f.priceoption = ddlupdatepriceoption.Text.Trim();
                            f.portofdischarge = ddlupdateportofdischarge.Text.Trim();
                            f.supplierid = Convert.ToInt32((Common.GetSupplierid(txtupdatesuppliername.SelectedValue.ToString())));

                            context.SubmitChanges();
                        }
                    }

                    updatesupplierdetails(Convert.ToInt32(txtupdatelpono.Text));
                }

                gvupdatefabric.Enabled = true;
                this.Enabled = true;
                this.Text = "PURCHASE FABRIC UPDATE";
                MessageBox.Show("UPDATE DATA SUCCESSFULLY");
                button6.PerformClick();
            }

        }
        private void updatesupplierdetails(int p)
        {
            erpdbDataContext context = new erpdbDataContext();

            var getsupplierdetails = (from x in context.fabricpurchaseorderlists
                                      where x.lpono == p
                                      select x).ToList();

            if (getsupplierdetails.Count() > 0)
            {
                foreach (App_Code.fabricpurchaseorderlist tr in getsupplierdetails)
                {
                    tr.supplierid = (Common.GetSupplierid(txtupdatesuppliername.SelectedValue.ToString()));

                    context.SubmitChanges();
                }
            }
        }
        private void txtupdatehandloomref_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtpqty1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txthandfeelref1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox11_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_orderitemlist();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                DataTable dtrevised = new DataTable();
                dtrevised = balmaster.getgmtcostbyid_Fbaric("getgmtcostbyid_Fbaric", Convert.ToInt32(comboBox11.Text.Trim()));
                if (dtrevised.Rows.Count > 0)
                {
                    txtconditin_admin.Text = dtrevised.Rows[0]["condition"].ToString();
                }
            }

        }

        private void bind_orderitemlist()
        {
            DataTable dt1 = new DataTable();
            DataTable dtmerge = new DataTable();
            BAL_booking bal = new BAL_booking();
            int bookitemid = 0;
            gvfborder1.DataSource = null;

            dt1 = bal.IU_fabricdetails3("getfabricorderlistbyid11_new", Convert.ToInt32(comboBox11.Text));
            dtmerge.Merge(dt1);
            if (dtmerge != null && dtmerge.Rows.Count > 0)
            {
                gvfborder1.DataSource = dtmerge;
                gvfborder1.Columns["styleorderitemid"].Visible = true;
                gvfborder1.Columns["bomitemid"].Visible = false;
                txtbuyername1.Text = Common.username1.ToUpper();
                txtpurchaseorderdate1.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            }

        }
        private bool Validation_Fabricqty()
        {
            bool flag = false;

            try
            {

                if (txtpqty1.Text.ToString().Trim() == "" || txtpqty1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Purchase Qty!"); txtpqty1.Focus();
                }
                else if (txtunitprice1.Text.ToString().Trim() == "" || txtunitprice1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required UnitPrice!"); txtunitprice1.Focus();
                }
                else if (txtartno1.Text.ToString().Trim() == "" || txtartno1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ArtNo !"); txtartno1.Focus();
                }
                else if (txtcons1.Text.ToString().Trim() == "" || txtcons1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Construction !"); txtcons1.Focus();
                }
                else if (txtwidth1.Text.ToString().Trim() == "" || txtwidth1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Width !"); txtwidth1.Focus();
                }
                else if (txtweight1.Text.ToString().Trim() == "" || txtweight1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Weight !"); txtweight1.Focus();
                }
                else if (txtcmp1.Text.ToString().Trim() == "" || txtcmp1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Composition !"); txtcmp1.Focus();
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
        private void btnAddItem1_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            decimal _conversionvalue = decimal.Zero;
            decimal _unitprice = decimal.Zero;
            if (Validation_Fabricqty().Equals(true))
            {
                string _buyercode = string.Empty;
                _buyercode = Common.InsertBuyerCode("Fabric_Purchase_Order");

                _conversionvalue = Common.Get_currencyconversion(ddlcurrencyname1.Text);
                if (ddlcurrencyname.Text != "AED")
                {
                    _conversionvalue = _conversionvalue * Convert.ToDecimal(txtunitprice1.Text);
                    _unitprice = Convert.ToDecimal(txtunitprice1.Text);
                }
                else
                {
                    _conversionvalue = Convert.ToDecimal(txtunitprice1.Text);
                    _conversionvalue = decimal.Round(_conversionvalue, 2);
                    _unitprice = Convert.ToDecimal(txtunitprice1.Text);
                }
                if (TXTEXCESSQTY.Text.Trim() == "")
                { TXTEXCESSQTY.Text = "0"; }

                if (_styleorderitemid > 0)
                {
                    fabricpurchaseitemorderlist f = new fabricpurchaseitemorderlist()
                    {

                        composition = txtcmp1.Text.Trim().ToUpper(),
                        weight = txtweight1.Text.Trim().ToUpper(),
                        width = txtwidth1.Text.Trim().ToUpper(),
                        artno = txtartno1.Text.Trim().ToUpper(), 
                        bookitemid = _styleorderitemid,
                        lpono = 0,
                        color = _color,
                        currencyid = Convert.ToInt32(ddlcurrencyname1.SelectedValue.ToString()),
                        currencyname = ddlcurrencyname1.Text.ToUpper(),
                        inusedunitprice = Convert.ToDecimal(txtunitprice1.Text),
                        moq = Convert.ToInt32(txtpqty1.Text),
                        etfno = (_etfno),
                        vesselsailingdate = Convert.ToString(Convert.ToDateTime(dtpvessaldate1.Text).ToString("dd/MMM/yyyy")),
                        totalusdprice = Convert.ToDecimal(txtpqty1.Text) * Convert.ToDecimal(txtunitprice1.Text),
                        inaedunitprice = _conversionvalue,
                        totalaedprice = Convert.ToDecimal(txtpqty1.Text) * Convert.ToDecimal(_conversionvalue),
                        construction = txtcons1.Text.Trim().ToUpper(),
                        reserveqty = Convert.ToInt32(txtpqty1.Text),
                        type = comboBox18.Text.Trim(),
                        noofrolls = 0,
                        fabstatus = "UNDER MILL",
                        purchaseexcessqtyreason = txtfabricexcesspurchaseqtyreason.Text.Trim(),
                        excessqty = Convert.ToInt32(TXTEXCESSQTY.Text.Trim()),
                        datetime = DateTime.Now,
                        isplanning = "NO",
                        invoiceqty = 0,
                        buyercode = Common.InsertBuyerCode("Fabric_Purchase_Order"),


                    };
                    context.fabricpurchaseitemorderlists.InsertOnSubmit(f);
                    context.SubmitChanges();
                    if (f.lpoitemid > 0)
                    {
                        var updateetfdetails = (from x in context.supplieretfdetails
                                                where x.newetfno1 == _etfno.Trim()
                                                select x).ToList();

                        if (updateetfdetails.Count() > 0)
                        {
                            foreach (App_Code.supplieretfdetail sm in updateetfdetails)
                            {
                                sm.weight = txtweight1.Text.Trim();
                                sm.width = txtwidth1.Text.Trim();
                                sm.composition = txtcmp1.Text.Trim().ToUpper();
                                sm.contruction = txtcons1.Text.Trim().ToUpper();
                                context.SubmitChanges();
                            }

                        }

                    }
                    //Calculate_Qty(Convert.ToInt32(txtpqty.Text), Convert.ToDecimal(txtpqty.Text) * Convert.ToDecimal(txtunitprice.Text));
                    bind_fabricitemlist();
                    Clear_Grid_Check1();
                }
            }
            txtpqty1.Text = "0";
        }

        private void gvfborder1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            //Int32 _etfno = 0;
            decimal _requiredqty = decimal.Zero;
            BAL_booking bal = new BAL_booking();
            decimal _fbprice = decimal.Zero;

            txtartno1.Text = "";
            txtcmp1.Text = "";
            txtcons1.Text = "";
            txtweight1.Text = "";
            txtwidth1.Text = "";
            _styleorderitemid = 0;

            if (Convert.ToInt32(gvfborder1.Rows[e.RowIndex].Cells["styleorderitemid"].Value.ToString()) > 0)
            {
                _styleorderitemid = Convert.ToInt32(gvfborder1.Rows[e.RowIndex].Cells["bomitemid"].Value.ToString());
                if (_styleorderitemid > 0)
                {
                    _requiredqty = Convert.ToDecimal(gvfborder1.Rows[e.RowIndex].Cells["FABRICREQUIREDQTY"].Value.ToString());
                    _fbprice = Convert.ToDecimal(gvfborder1.Rows[e.RowIndex].Cells["fbprice"].Value.ToString());
                    _color = gvfborder1.Rows[e.RowIndex].Cells["color"].Value.ToString();
                    _etfno = (gvfborder1.Rows[e.RowIndex].Cells["etfno"].Value.ToString());

                    dt2 = bal.GetPOSheet("getfabricorderlistbyid", _styleorderitemid);

                    if (dt2 != null && dt2.Rows.Count > 0)
                    {
                        //_etfno = Convert.ToInt32(dt2.Rows[0]["ETFNO"].ToString());
                        _requiredqty = Convert.ToDecimal(dt2.Rows[0]["FABRICREQUIREDQTY"].ToString());

                        txtpqty1.Text = Convert.ToString(decimal.Round(_requiredqty, 2));

                        //get getetfbasicdetailsbyid basic details
                        dt3 = bal.GetPOSheet("getetfbasicdetailsbyid", Convert.ToInt32(_etfno));
                        if (dt3 != null && dt3.Rows.Count > 0)
                        {
                            txtartno1.Text = dt3.Rows[0]["artno"].ToString().ToUpper();
                            txtcmp1.Text = dt3.Rows[0]["composition"].ToString().ToUpper();
                            txtcons1.Text = dt3.Rows[0]["contruction"].ToString().ToUpper();
                            txtweight1.Text = dt3.Rows[0]["weight"].ToString().ToUpper();
                            txtwidth1.Text = dt3.Rows[0]["width"].ToString().ToUpper();
                            lblrequiredfabricqty1.Text = _requiredqty.ToString();
                            lbluom1.Text = gvfborder1.Rows[e.RowIndex].Cells["unitinqty"].Value.ToString();
                            txtunitprice1.Text = _fbprice.ToString();
                            txtunitprice1.Enabled = false;
                        }
                    }
                }
            }

        }

        private void btnDeleteItem1_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to delete this record?", "Delete Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    Int32 _lpoitemid = 0;
                    foreach (DataGridViewRow dr in gvfabricpurchase1.Rows)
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
                                bind_fabricitemlist();
                                Clear_Grid_Check1();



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
        private bool Validation_PurchaseOrder()
        {
            bool flag = false;

            try
            {

                if (txthandfeelref1.Text.ToString().Trim() == "" || txthandfeelref1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required HandFeelRef!"); txthandfeelref1.Focus();
                }
                else if (txthandloomref1.Text.ToString().Trim() == "" || txthandloomref1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Handloom Ref!"); txthandloomref1.Focus();
                }
                else if (ddlportofdischarge1.Text.ToString().Trim() == "" || ddlportofdischarge1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PortOfdischarge!"); ddlportofdischarge1.Focus();
                }
                else if (txtpaymentandterms1.Text.ToString().Trim() == "" || txtpaymentandterms1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PaymentandTermsCondition!"); txtpaymentandterms1.Focus();
                }
                else if (ddlpartialship1.Text.ToString().Trim() == "" || ddlpartialship1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PartialShipment!"); ddlpartialship1.Focus();
                }
                else if (ddlpriceoption1.Text.ToString().Trim() == "" || ddlpriceoption1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PriceOption!"); ddlpriceoption1.Focus();
                }
                else if (txtshipby1.Text.ToString().Trim() == "" || txtshipby1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Shipby!"); txtshipby1.Focus();
                }
                else
                {
                    App_Code.erpdbDataContext context = new erpdbDataContext();
                    var chklpozero = (from x in context.fabricpurchaseitemorderlists
                                      where x.lpono == 0
                                      select x).ToList();
                    if (chklpozero.Count() > 0)
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        MessageBox.Show("REQUIRED ITEM LIST");
                    }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void update_bomlist1(int p, string p_2, string p_3, string p_4, Int32 _bookitemid, Int32 _LPOITEMID)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.updatebomlist("updatebomlistbylpono", p, p_2, p_3, p_4, _bookitemid, _LPOITEMID);

        }
        private void update_bomlist(int p, string p_2, string p_3, string p_4, Int32 _bookitemid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.updatebomlist1("updatebomlistbylpono", p, p_2, p_3, p_4, _bookitemid);

        }

        private void update_lponum(int lpono)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getsubcategorynamebyid("updatelponumber", lpono);

        }

        private void btnlpono1_Click(object sender, EventArgs e)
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
                    supplierid = Convert.ToInt32(Common.GetSupplierid(txtsuppliername1.Text)),
                    fyear = DateTime.Now.Year.ToString(),
                    importregid = 0,
                    importusername = "NULL",
                    piintodate = "NULL",
                    pisailingdate = "NULL",
                    invrefno = "null",
                    shipby = txtshipby1.Text.Trim().ToUpper(),
                    importsectionexpecteddate = "null",
                    //composition = txtcomposition.Text.ToUpper(),
                    regid = Common.UserID,
                    date = DateTime.Now.ToString("dd/MMM/yyyy"),
                    //bookno = Convert.ToInt32(ddlbookno.Text),
                    factoryname = Common.Factoryname,
                    finaldestination = ddldelever1.Text.Trim().ToUpper(),
                    finishingref = txtfinishingref1.Text.Trim().ToUpper(),
                    handloomref = txthandloomref1.Text.Trim().ToUpper(),
                    istestedreport = _testreport.ToUpper(),
                    partialshipment = ddlpartialship1.Text.Trim().ToUpper(),
                    paymentcode = txtpaymentandterms1.Text.ToUpper(),
                    priceoption = ddlpriceoption1.Text.Trim().ToUpper(),
                    //ttpayment = txtttpayment.Text,
                    handfeelref = txthandfeelref1.Text.Trim().ToUpper(),
                    bankname = txtbankname1.Text.Trim().ToUpper(),
                    portofdischarge = ddlportofdischarge1.Text.Trim().ToUpper(),
                    username = Common.Username1,
                    approvedby = txtapprovedbywhom1.Text.Trim().ToUpper(),
                    status = "OPEN",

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
                        update_bomlist1(f1.lpono, Convert.ToString(Convert.ToDateTime(dtpvessaldate1.Text).ToString("dd/MMM/yyyy")), f1.date, "TO BE CONFORMED", Convert.ToInt32(dt2.Rows[k]["bookitemid"].ToString()), Convert.ToInt32(dt2.Rows[k]["lpoitemid"].ToString()));
                        reservebylpono(f1.lpono, Convert.ToInt32(dt2.Rows[k]["moq"].ToString()), Convert.ToInt32(dt2.Rows[k]["bookitemid"].ToString()), Convert.ToInt32(dt2.Rows[k]["lpoitemid"].ToString()));

                    }
                    update_lponum(f1.lpono);

                    fabricpudateavailableqty(Convert.ToInt32(f1.lpono));

                    AllcationApprovalProcess(Convert.ToInt32(f1.lpono));

                    sendingmailtomerchandiser(f1.lpono);
                    MessageBox.Show(f1.lpono + "LPO NUMBER GENERATED", "PURCHASE NUMBER", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    //notifyIcon1.ShowBalloonTip(2000, "FABRIC PURCHSE ORDER", " " + f1.lpono + " LPO NUMBER GENERATED !", ToolTipIcon.Info);

                    //notifyIcon1.Visible = true;
                    gvfabricpurchase1.DataSource = null;
                    gvfborder1.DataSource = null;
                    CLEAR();
                }
            }
        }

        public void AllcationApprovalProcess(int _lpono)
        {
            BAL_booking bal = new BAL_booking();
            if (chkhandloomref.Checked == true)
            {
                BAL_booking BALAPPROVAL = new BAL_booking();

                DataTable dtord = new DataTable();

                dtord = BALAPPROVAL.getfabriccolorwiseqty("getfabriccolorwiseqty", Convert.ToInt32(_lpono));
                if (dtord.Rows.Count > 0)
                {
                    for (int i = 0; i < dtord.Rows.Count; i++)
                    {

                        BALAPPROVAL.styleorderitemdetailsprocessApproval("INSERT_APPROVALPROCESS", Convert.ToInt32(dtord.Rows[i]["lpoitemid"].ToString()), 4, "", DateTime.Now, Common.Username1);

                    }
                }
            }
            if (chkfinish.Checked == true)
            {
                BAL_booking BALAPPROVAL = new BAL_booking();

                DataTable dtord = new DataTable();

                dtord = BALAPPROVAL.getfabriccolorwiseqty("getfabriccolorwiseqty", Convert.ToInt32(_lpono));
                if (dtord.Rows.Count > 0)
                {
                    for (int i = 0; i < dtord.Rows.Count; i++)
                    {

                        BALAPPROVAL.styleorderitemdetailsprocessApproval("INSERT_APPROVALPROCESS", Convert.ToInt32(dtord.Rows[i]["lpoitemid"].ToString()), 5, "", DateTime.Now, Common.Username1);

                    }
                }
            }

            if (chkbulk.Checked == true)
            {
                BAL_booking BALAPPROVAL = new BAL_booking();

                DataTable dtord = new DataTable();

                dtord = BALAPPROVAL.getfabriccolorwiseqty("getfabriccolorwiseqty", Convert.ToInt32(_lpono));
                if (dtord.Rows.Count > 0)
                {
                    for (int i = 0; i < dtord.Rows.Count; i++)
                    {

                        BALAPPROVAL.styleorderitemdetailsprocessApproval("INSERT_APPROVALPROCESS", Convert.ToInt32(dtord.Rows[i]["lpoitemid"].ToString()), 2, "", DateTime.Now, Common.Username1);

                    }
                }
            }
        }

        private void reservebylpono(int lpono, int moq, int _bomitemid, Int32 _lpoitemid)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            string _getpono = string.Empty;

            var get = (from x in context.createbomdetails
                       where x.bomitemid == _bomitemid
                       select x).ToList();

            if (get.Count() > 0)
            {
                var chkunit = (from x in context.fabricpurchaseitemorderlists
                               where x.type == get[0].unitinqty
                               select x).ToList();
                if (chkunit.Count() > 0)
                {

                    decimal _totalbomqty = decimal.Zero;
                    decimal _ttreq = decimal.Zero;

                    _getpono = Common.GETPONOBYITEMID(Convert.ToInt32(get[0].styleorderitemid));
                    _ttreq = Convert.ToDecimal(get[0].totalqty);
                    _totalbomqty = Convert.ToDecimal(get[0].totalqty);
                    _totalbomqty = Convert.ToDecimal(moq) - _totalbomqty;

                    App_Code.fabricreservefromstockbymerch f = new garment_erp2.App_Code.fabricreservefromstockbymerch()
                    {
                        bookno = Convert.ToInt32(get[0].styleorderid),
                        date = DateTime.Now,
                        pono = _getpono.ToString(),
                        regid = Common.UserID,
                        remark = "AUTO RESERVE QTY WHILE GENERATE LPONO",
                        reserveqty = Convert.ToInt32(_ttreq),
                        status = "RESERVE",
                        bomitemid = Convert.ToInt32(_bomitemid),
                        reservetype = "ONTHEWAY",
                        lpono = lpono.ToString(),
                        lpoitemid = _lpoitemid,
                    };
                    context.fabricreservefromstockbymerches.InsertOnSubmit(f);
                    context.SubmitChanges();
                    if (f.reservestockid > 0)
                    {
                        foreach (App_Code.createbomdetail c in get)
                        {
                            c.reserveid = f.reservestockid;
                            c.itemreferencename = c.itemreferencename + " ONTHE WAY LPO :" + lpono;
                            c.status = "RESERVE";
                            c.totalqty = decimal.Zero;
                            c.reserveqty = c.reserveqty + Convert.ToInt32(_ttreq);

                            context.SubmitChanges();
                        }
                        var managereserveqty = (from x in context.fabricpurchaseitemorderlists
                                                where x.lpoitemid == _lpoitemid
                                                select x).ToList();

                        if (managereserveqty.Count() > 0)
                        {
                            foreach (App_Code.fabricpurchaseitemorderlist c in managereserveqty)
                            {
                                c.reserveqty = Convert.ToInt32(decimal.Round(_totalbomqty));
                                context.SubmitChanges();
                            }

                        }

                    }

                }
            }
            else
            {
                MessageBox.Show("UOM IS NOT MATCH");
            }

        }

        //private void reservebylpono(int p, string p_2, string p_3, string p_4, int p_5)
        //{
        //    throw new NotImplementedException();
        //}

        public string getcompanyname(string id)
        {
            DataTable dt = new DataTable();
            string _emailid = "";
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var all = (from x in context.registrations
                       where x.username == id.Trim()
                       select new
                       {
                           x.companyid
                       }).ToList();
            if (all.Count() > 0)
            {
                _emailid = all[0].companyid.Trim();
            }
            return _emailid;
        }
        private void sendingmailtomerchandiser(int p)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_bomlist("SENDINGMAILBYLPONO", p);
            if (dt.Rows.Count > 0)
            {
                string _fromemailid = getcompanyname(dt.Rows[0]["USERNAME"].ToString());
                StringBuilder stringBuilder = new StringBuilder();

                string tab = "\t";

                StringBuilder sb = new StringBuilder();

                sb.AppendLine("<html>");
                sb.AppendLine(tab + "<body>");
                sb.AppendLine(tab + tab + "<table border=1>");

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
                    msg.To.Add("merchandising3@eurotrs.ae" + "," + _fromemailid);
                    msg.From = new MailAddress("erp@fashionsforever.ae");
                    msg.Subject = "FABRIC PURCHASE ORDER";
                    //msg.Body = "demo";
                    msg.IsBodyHtml = true;
                    msg.Body = sb.ToString();

                    //msg.Body = stringBuilder.ToString();
                    //mail.Body = "<html><body><p><font color=blue>ERP - DEMO</font></p><br>"
                    //+ "<tr><td>USER NAME </td><TD>" + Common.username1 + "</TD></tr></ul></b></font></body></html>";
                    //+"<tr><td colospan=2>THIS MAIL SENT(AUTO) FROM ERP SYSTEM</td></tr></ul></b></font></body></html>";

                    client.Send(msg);
                    MessageBox.Show("Successfully Sent Message.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void fabricpudateavailableqty(int p)
        {
            erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.fabricpurchaseitemorderlists
                          join x2 in context.createbomdetails
                          on x.bookitemid equals x2.bomitemid
                          where x.lpono == p
                          select new
                          {
                              x.etfno,
                              x.color,
                              x.moq,
                              x2.totalqty,
                          }).ToList();

            if (getall.Count() > 0)
            {
                for (int j = 0; j < getall.Count(); j++)
                {
                    var availableqtyupdate = (from x in context.fabricitemavailablestocklists
                                              where x.etfno == getall[j].etfno && x.color == getall[j].color
                                              select x).ToList();
                    if (availableqtyupdate.Count() > 0)
                    {
                        foreach (fabricitemavailablestocklist a in availableqtyupdate)
                        {
                            a.onthewayqty = a.onthewayqty + getall[0].moq;
                            a.reserveqty = a.reserveqty + getall[0].totalqty;
                            context.SubmitChanges();
                        }
                    }
                    else
                    {
                        fabricitemavailablestocklist fm = new fabricitemavailablestocklist()
                        {
                            etfno = getall[j].etfno,
                            color = getall[j].color,
                            physicalqty = decimal.Zero,
                            onthewayqty = getall[j].moq,
                            reserveqty = getall[0].totalqty,
                        };
                        context.fabricitemavailablestocklists.InsertOnSubmit(fm);
                        context.SubmitChanges();
                    }
                }
            }
        }
        private void CLEAR()
        {
            txtTOqty1.Text = "0";
            txttamt1.Text = "0";
            txtTamtAED1.Text = "0";

            txtapprovedbywhom1.Text = "";
            txtartno1.Text = "";
            txtbankname1.Text = "";
            txtbulkship1.Text = "";
            txtbuyername1.Text = "";
            txtcmp1.Text = "";
            txtcons1.Text = "";
            txtfinishingref1.Text = "";
            txthandfeelref1.Text = "";
            txthandloomref1.Text = "";
            ddlpartialship1.Text = "";
            txtpaymentandterms1.Text = "";
            txtpqty1.Text = "";
            txtpurchaseorderdate1.Text = "";
            txtshipby1.Text = "";
            txtsuppliername1.Text = "";
            txtunitprice1.Text = "";
            txtweight1.Text = "";
            txtwidth1.Text = "";

        }

        private void btnprintgoods_Click(object sender, EventArgs e)
        {
            BAL_booking b = new BAL_booking();
            DataTable dt = new DataTable();

            //get print priview
            //print FABRIC PURCHASE ORDER List

            if (CHKFORCAST.Checked == true)
            {
                try
                {
                    if (DialogResult.Yes == MessageBox.Show("You want to Print this record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {

                        //decimal ostk = 0;
                        if (txtsearchlpono.Text != "")
                        {

                            System.Data.DataTable dtreport = new System.Data.DataTable();
                            BAL_booking bal = new BAL_booking();
                            //dt = b.GetPOSheet("fabricbookingdetails2", Convert.ToInt32(txtsearchlpono.Text));
                            dtreport = bal.IU_cuttingdept("fabricbookingdetails2", Convert.ToInt32(txtsearchlpono.Text));
                            if (dtreport.Rows.Count > 0)
                            {
                                PrepareReferenceForPrint(dtreport);
                                ApplyAedVatAndRoundOff(dtreport);
                                rptViewer r = new rptViewer();
                                r.View_Report("fabricpurchaseorder2", "", dtreport, "P");
                                r.Show();
                            }
                            else
                            {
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

                try
                {
                    if (DialogResult.Yes == MessageBox.Show("You want to Print this record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {

                        //decimal ostk = 0;
                        if (txtsearchlpono.Text != "")
                        {

                            System.Data.DataTable dtreport = new System.Data.DataTable();
                            BAL_booking bal = new BAL_booking();
                            //dt = b.GetPOSheet("fabricbookingdetails2", Convert.ToInt32(txtsearchlpono.Text));
                            dtreport = bal.IU_fabricdetails3("fabricbookingdetails2", Convert.ToInt32(txtsearchlpono.Text));
                            if (dtreport.Rows.Count > 0)
                            {
                                PrepareReferenceForPrint(dtreport);
                                ApplyAedVatAndRoundOff(dtreport);
                                rptViewer r = new rptViewer();
                                r.View_Report("fabricpurchaseorder2", "", dtreport, "P");
                                r.Show();
                            }
                            else
                            {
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

        private void txtsearchlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_purchaseorder1(Convert.ToInt32(txtsearchlpono.Text));
            }
        }

        private void gvupdatefabric_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            DataGridViewRow tblrow = gvupdatefabric.Rows[e.RowIndex];
            tblrow.DefaultCellStyle.BackColor = Color.Red;
            tblrow.DefaultCellStyle.ForeColor = Color.Black;
        }

        private void txtupdatelpono_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvupdatefabric_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvfabricorder_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvfborder1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvfabricpurchase1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                ddlonthewaysupplierlist.Enabled = true; ddlonthewaysupplierlist.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                ddlonthewaysupplierlist.Enabled = false;
                bind_onthewayfabric();
            }
        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                ddlonthewaymerch.Enabled = true; ddlonthewaymerch.Focus();
            }
            else if (checkBox2.Checked == false)
            {
                ddlonthewaymerch.Enabled = false;
                bind_onthewayfabric();
            }
        }
        private void ddlonthewaysupplierlist_SelectedValueChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = bal.IU_bomlist2("onthewayfabriclistBYSUPPLIERNAME", ddlonthewaysupplierlist.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvonthewayfabricreport.DataSource = dt;
                }
            }
        }
        private void ddlonthewaysupplierlist_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void ddlonthewaymerch_SelectedValueChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = bal.IU_bomlist2("onthewayfabriclistBYUSERNAME", ddlonthewaymerch.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvonthewayfabricreport.DataSource = dt;
                }
            }
        }

        private void gvfabricpurchase1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void CHKUPDATEPUR_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKUPDATEPUR.Checked == true)
            {
                textBox2.Visible = true; button1.Visible = true;
            }
            else if (CHKUPDATEPUR.Checked == false)
            {
                textBox2.Visible = false; button1.Visible = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt2 = new DataTable();
            dt2 = null;
            dt2 = bal.Getpklist("getfabricpurchasebyzero");
            for (int k = 0; k < dt2.Rows.Count; k++)
            {
                update_bomlist1(Convert.ToInt32(textBox2.Text), Convert.ToString(Convert.ToDateTime(dt2.Rows[k]["vesselsailingdate"].ToString()).ToString("dd/MMM/yyyy")), DateTime.Now.ToString("dd/MMM/yyyy"), "TO BE CONFORMED", Convert.ToInt32(dt2.Rows[k]["bookitemid"].ToString()), Convert.ToInt32(dt2.Rows[k]["lpoitemid"].ToString()));
                reservebylpono(Convert.ToInt32(textBox2.Text), Convert.ToInt32(dt2.Rows[k]["moq"].ToString()), Convert.ToInt32(dt2.Rows[k]["bookitemid"].ToString()), Convert.ToInt32(dt2.Rows[k]["lpoitemid"].ToString()));
            }
            update_lponum(Convert.ToInt32(textBox2.Text));
            MessageBox.Show(Convert.ToInt32(textBox2.Text) + "UPDATED LPO NO ", "PURCHASE NUMBER", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("onthewayfabriclist");
            if (dt.Rows.Count > 0)
            {

            }
        }

        public void deleteselectedrow()
        {
            erpdbDataContext context = new erpdbDataContext();
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want DELETE SELECTED ROW'S RECORD FROM PURCHASE ORDER. ?", "DELETE RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (gvupdatefabric.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvupdatefabric.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvupdatefabric.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(gvupdatefabric.Rows[selectedIndex].Cells["lpoitemid"].Value.ToString());
                        //string  sql = "DELETE FROM Table1 WHERE RowID = @RowID";
                        BAL_booking bal = new BAL_booking();
                        DataTable dt = new DataTable();
                        dt = bal.getbookinglistbyid("deletefrombomlistbylpoitemidbyfabric", rowID);

                    }
                    MessageBox.Show("selected row deleted from purchase order list");
                    //button11.PerformClick();
                }
            }
        }
        private void gvupdatefabric_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.Modifiers == System.Windows.Forms.Keys.Control)
            {
                switch (e.KeyCode)
                {
                    case System.Windows.Forms.Keys.D:
                        deleteselectedrow();
                        bind_purchaseorder(Convert.ToInt32(txtupdatelpono.Text));
                        break;

                }
            }

        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (txtinvoicelpono.Text != "")
            {
                bind_purchaseorder11(Convert.ToInt32(txtinvoicelpono.Text));
            }
        }
        public void bind_purchaseorder11(Int32 _lpono)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt2 = null;
            dt3 = null;
            gvfabricorder.DataSource = null;
            //dt = bal.Getsubcategorynamebyid("fabricpurchaseorderbylpono", _lpono);
            dt = bal.getbookinglistbyid("fabricpurchaseorderbylpono_NEW", _lpono);

            if (dt.Rows.Count <= 0) { dt = bal.Getsubcategorynamebyid2("fabricpurchaseorderbylpono", _lpono); }


            if (dt != null && dt.Rows.Count > 0)
            {
                gvinvoiceqty.DataSource = dt;
                Common.gridcolor1(gvinvoiceqty);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            string _status = "";
            if (rbtopen.Checked == true) { _status = "OPEN"; }
            else if (rbtclosed.Checked == true) { _status = "CLOSED"; }
            if (gvinvoiceqty.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow rw in gvinvoiceqty.SelectedRows)
                {
                    string _invoiceqty = string.Empty;
                    _invoiceqty = rw.Cells[0].Value.ToString();
                    Int32 _lpoitemid = 0;
                    _lpoitemid = Convert.ToInt32(rw.Cells["lpoitemid"].Value.ToString());

                    App_Code.fabricpurchaseinvoicedetail b = new garment_erp2.App_Code.fabricpurchaseinvoicedetail()
                    {
                        datetime = DateTime.Now,
                        grvno = 0,
                        importdate = "",
                        invoiceqty = Convert.ToDecimal(_invoiceqty),
                        shippingdate = Convert.ToDateTime(dptshippingdate.Text.Trim()).ToString("dd/MMM/yyyy"),
                        status = _status,
                        lpoitemid = Convert.ToInt32(rw.Cells["lpoitemid"].Value),
                        username = Common.Username1,
                        invoiceno = txtinvoiceno.Text.Trim(),
                    };
                    context.fabricpurchaseinvoicedetails.InsertOnSubmit(b);
                    context.SubmitChanges();
                    if (b.fabinvid > 0)
                    {
                        updateinvoiceqtyintolpo(Convert.ToInt32(_lpoitemid), Convert.ToDecimal(_invoiceqty), b.shippingdate.Trim());
                        var updae = (from x in context.createbomdetails
                                     where x.lpoitemid == _lpoitemid
                                     select x).ToList();
                        if (updae.Count() > 0)
                        {
                            foreach (App_Code.createbomdetail c in updae)
                            {
                                c.ETAdate = Convert.ToDateTime(Convert.ToDateTime(dptshippingdate.Text.Trim()).ToString("dd/MMM/yyyy"));
                                context.SubmitChanges();
                            }
                        }

                    }
                }
                MessageBox.Show("INVOICE QTY UPDATE SUCCESSFULLY");
                gvinvoiceqty.DataSource = null; txtinvoicelpono.Text = "";
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ROW IN GRID  PANAL");
            }
        }

        private void updateinvoiceqtyintolpo(int _lpoitemid, decimal _invoiceqty, string _date)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.updateinvoiceqty("UPDATEINVOICEQTYINTOLPO", _invoiceqty, _lpoitemid, _date);

        }
        private void button7_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();

            var updatepi = (from x in context.fabricpurchaseorderlists
                            where x.lpono == Convert.ToInt32(txtsearchlpono.Text)
                            select x).ToList();
            if (updatepi.Count() > 0)
            {
                foreach (App_Code.fabricpurchaseorderlist f in updatepi)
                {
                    if (ddlpireferencetype.Text == "Invoice No")
                    {
                        f.invrefno = TXTPINO.Text.Trim().ToUpper();
                    }
                    else
                    {
                        f.pireferenceno = TXTPINO.Text.Trim().ToUpper();
                    }
                    f.piintodate = dptpisailingdate.Text.Trim();
                    f.pisailingdate = dptshippingdate.Text.Trim();

                    context.SubmitChanges();
                }
                MessageBox.Show("Data Update Successfully");
                TXTPINO.Text = "";
            }
        }

        private void txtinvoicelpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button8.PerformClick();
            }
        }

        private void PrepareReferenceForPrint(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0) { return; }

            if (!dt.Columns.Contains("referencelabel")) { dt.Columns.Add("referencelabel", typeof(string)); }
            if (!dt.Columns.Contains("referenceno")) { dt.Columns.Add("referenceno", typeof(string)); }

            foreach (DataRow row in dt.Rows)
            {
                string invoiceNo = dt.Columns.Contains("invrefno") ? Convert.ToString(row["invrefno"]).Trim() : "";
                string piNo = dt.Columns.Contains("pireferenceno") ? Convert.ToString(row["pireferenceno"]).Trim() : "";

                if (invoiceNo != "" && invoiceNo.ToUpper() != "NULL")
                {
                    row["referencelabel"] = "INVOICE NO";
                    row["referenceno"] = invoiceNo;
                    if (dt.Columns.Contains("pireferenceno")) { row["pireferenceno"] = invoiceNo; }
                }
                else
                {
                    row["referencelabel"] = "PI REFERENCE NO";
                    row["referenceno"] = piNo;
                }
            }
        }

        private void ApplyAedVatAndRoundOff(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0) { return; }
            if (!dt.Columns.Contains("currencyname")) { return; }

            const decimal vatRate = 0.05M;
            DateTime vatStartDate = new DateTime(2026, 7, 1);
            if (DateTime.Today < vatStartDate) { return; }

            string totalColumn = GetReportTotalColumn(dt);
            if (totalColumn == "") { return; }

            if (!dt.Columns.Contains("baseamount")) { dt.Columns.Add("baseamount", typeof(decimal)); }
            if (!dt.Columns.Contains("vatamount")) { dt.Columns.Add("vatamount", typeof(decimal)); }
            if (!dt.Columns.Contains("roundoff")) { dt.Columns.Add("roundoff", typeof(decimal)); }
            if (!dt.Columns.Contains("grandtotal")) { dt.Columns.Add("grandtotal", typeof(decimal)); }
            if (!dt.Columns.Contains("sumtotalamount")) { dt.Columns.Add("sumtotalamount", typeof(decimal)); }

            decimal baseTotal = decimal.Zero;
            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToString(row["currencyname"]).Trim().ToUpper() != "AED") { continue; }
                decimal baseAmount = GetDecimalValue(row, totalColumn);
                row["baseamount"] = baseAmount;
                baseTotal += baseAmount;
            }

            if (baseTotal > decimal.Zero)
            {
                decimal vatAmount = decimal.Round(baseTotal * vatRate, 2);
                decimal sumTotalAmount = baseTotal + vatAmount;
                decimal roundedTotal = decimal.Round(sumTotalAmount, 0, MidpointRounding.AwayFromZero);
                decimal roundOff = roundedTotal - sumTotalAmount;
                foreach (DataRow row in dt.Rows)
                {
                    row["baseamount"] = baseTotal;
                    row["vatamount"] = vatAmount;
                    row["sumtotalamount"] = sumTotalAmount;
                    row["roundoff"] = roundOff;
                    row["grandtotal"] = roundedTotal;
                }
            }
        }

        private string GetReportTotalColumn(DataTable dt)
        {
            if (dt.Columns.Contains("totalusdprice")) { return "totalusdprice"; }
            if (dt.Columns.Contains("totalaedprice")) { return "totalaedprice"; }
            if (dt.Columns.Contains("TOTALAMT")) { return "TOTALAMT"; }
            if (dt.Columns.Contains("totalamt")) { return "totalamt"; }
            return "";
        }

        private decimal GetDecimalValue(DataRow row, string columnName)
        {
            if (row[columnName] == null || row[columnName] == DBNull.Value) { return decimal.Zero; }
            decimal value = decimal.Zero;
            decimal.TryParse(row[columnName].ToString(), out value);
            return value;
        }

        private void gvupdatefabric_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvfborder1_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvfborder1.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvfborder1.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            label153.Text = "Sum: " + sumNumbers.ToString();
            //lbltotal.Text = "Total Selected: " + gvfabricprint.SelectedCells.Count.ToString();

        }
        private bool Validation_kgs()
        {
            bool flag = false;

            try
            {

                if (txtwidthconversion.Text.ToString().Trim() == "" || txtwidthconversion.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Width!"); txtwidthconversion.Focus();
                }
                else if (txtweigthconversion.Text.ToString().Trim() == "" || txtweigthconversion.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Weigth!"); txtweigthconversion.Focus();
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


        private void comboBox18_SelectedIndexChanged(object sender, EventArgs e)
        {
            decimal _ttqty = decimal.Zero;

            if (comboBox18.Text == "MTR")
            {

                _ttqty = Convert.ToDecimal(lblrequiredfabricqty1.Text.Trim());
            }
            if (comboBox18.Text == "KGS")
            {
                if (Validation_kgs().Equals(true))
                {
                    decimal _totalcal = decimal.Zero;
                    _totalcal = Convert.ToDecimal(txtweigthconversion.Text) * Convert.ToDecimal(txtwidthconversion.Text);

                    _ttqty = Convert.ToDecimal(_totalcal) * Convert.ToDecimal(lblrequiredfabricqty1.Text.Trim());
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(1000);
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(100);

                }
            }
            else if (comboBox18.Text == "YARD")
            {
                _ttqty = (Convert.ToDecimal(lblrequiredfabricqty1.Text.Trim())) / Convert.ToDecimal(0.9144); //MTR TO YARD
                _ttqty = decimal.Round(_ttqty, 2);
                _ttqty = decimal.Round(_ttqty);

            }
            txtpqty1.Text = decimal.Round(_ttqty).ToString();

        }

        private void gvfborder1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvfborder1.IsCurrentCellDirty)
            {
                gvfborder1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void label128_Click(object sender, EventArgs e)
        {

        }

        private void label131_Click(object sender, EventArgs e)
        {

        }

        private void label127_Click(object sender, EventArgs e)
        {

        }

        private void label126_Click(object sender, EventArgs e)
        {

        }

        private void label112_Click(object sender, EventArgs e)
        {

        }

        private void label110_Click(object sender, EventArgs e)
        {

        }

        private void label109_Click(object sender, EventArgs e)
        {

        }

        private void label111_Click(object sender, EventArgs e)
        {

        }

        private void label108_Click(object sender, EventArgs e)
        {

        }

        private void label123_Click(object sender, EventArgs e)
        {

        }

        private void label122_Click(object sender, EventArgs e)
        {

        }

        private void label120_Click(object sender, EventArgs e)
        {

        }

        private void label121_Click(object sender, EventArgs e)
        {

        }

        private void label119_Click(object sender, EventArgs e)
        {

        }

        private void label118_Click(object sender, EventArgs e)
        {

        }

        private void label117_Click(object sender, EventArgs e)
        {

        }

        private void label116_Click(object sender, EventArgs e)
        {

        }

        private void label113_Click(object sender, EventArgs e)
        {

        }

        private void label114_Click(object sender, EventArgs e)
        {

        }

        private void label152_Click(object sender, EventArgs e)
        {

        }

        private void txtbankname1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvorderlist.DataSource = null;
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.Getontheways("getfabricorderlist");

                if (dt.Rows.Count > 0)
                {
                    dtmain = dt;
                    DataView dv1 = new DataView();
                    dv1 = dtmain.DefaultView;
                    dv1.RowFilter = "etfno= '" + textBox4.Text.Trim().ToUpper() + "'";
                    dt = dv1.ToTable();
                    dtmain = dt;
                    gvorderlist.DataSource = dt;

                    gvorderlist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                    gvorderlist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                    gvorderlist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    gvorderlist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvorderlist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvorderlist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                    gvorderlist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
                    SetBorderAndGridlineStyles();

                }
                else
                {
                    MessageBox.Show("Matched Data Not Found!", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }

            }
        }

        private void panel14_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CHKEXCESSQTYBUYER_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKEXCESSQTYBUYER.Checked == true) { pnlexcessbuying.Visible = true; }
            else if (CHKEXCESSQTYBUYER.Checked == false) { pnlexcessbuying.Visible = false; }
        }

        private void txtinvoicelpono_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvFabric_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvFabric.IsCurrentCellDirty)
            {
                gvFabric.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void _txtpaymentLpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = bal.GetFabricPurchaseOrderPaidAmtbyLpono("GetFabricPurchaseOrderbyLpono1", Convert.ToInt32(_txtpaymentLpono.Text.Trim()));
                gvFabric.DataSource = dt;
                Common.gridcolor2(gvFabric);
                gvFabric.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvFabric.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
        }

        private void btnClosedOrder_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            
            foreach (DataGridViewRow dradmin in gvFabric.Rows)
            {
                if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                {
                   Int32  _lpoitemid = Convert.ToInt32(dradmin.Cells["lpoitemid"].Value);
                    bal.UpdateFabricItembyLpoitemid2("UpdateFabricItembyLpoitemid", _lpoitemid);
                }
            }
            MessageBox.Show("ORDER CLOSED..");

        }

        private void btnNewBuyerCode_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();

            foreach (DataGridViewRow dradmin in gvFabric.Rows)
            {
                if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                {
                    Int32 _lpoitemid = Convert.ToInt32(dradmin.Cells["lpoitemid"].Value);
                    string _BUYERCODE = Common.InsertBuyerCode("InsertBuyerCode");
                    bal.UpdateFabricItembyLpoitemid1("UpdateFabricItembyLpoitemid1", _lpoitemid,_BUYERCODE);

                }
            }
            MessageBox.Show("ORDER BAL TO COME ..");

        }
    }
}
