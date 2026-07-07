using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace garment_erp2.Trims
{
    public partial class trimsstockdetails : Form
    {
        DataTable dtmain = new DataTable();
        public trimsstockdetails()
        {
            InitializeComponent();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            ////forcast booking 
            //bind_trimsstock(radioButton4.Text);
            //Bind_Supplier(radioButton4.Text);
            //Bind_Itemname(radioButton4.Text);
            //Bind_ItemReferecen(radioButton4.Text);
            //Bind_SHADEREF(radioButton4.Text);
            //Bind_COLOR(radioButton4.Text);
            //Bind_SIZE(radioButton4.Text);

        }

        private void GVTRIMSSTOCKDETAILS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //search button work here 
            //MessageBox.Show("WELCOME TO SEARCH STOCK");

        }
        private void Bind_Supplier(string _status)
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("trimssuppliernametocklist_all");

            if (dt.Rows.Count > 0)
            {
                txtSupplierName.DataSource = dt;
                txtSupplierName.DisplayMember = "suppliername";
                txtSupplierName.ValueMember = "suppliername";
            }

        }
        private void Bind_Brandname(string _status)
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            dt = bal.trimsstock_new("GetBrandList_OnlyStock");

            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandname";
            }

        }

        private void Bind_Itemname(string _status)
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            dt = bal.SUMMARYREPORT("bindcategoryname1");

            if (dt.Rows.Count > 0)
            {
                txtitemname.DataSource = dt;
                txtitemname.DisplayMember = "itemname";
                txtitemname.ValueMember = "itemname";
            }

        }

        private void Bind_SIZE(string _status)
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("trimssizetocklist_all");

            if (dt.Rows.Count > 0)
            {

                txtsize.DataSource = dt;
                txtsize.DisplayMember = "size";
                txtsize.ValueMember = "size";
            }
        }
        private void Bind_buyerstylename(string _status)
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("trimsstlyenamenametocklist_all");

            if (dt.Rows.Count > 0)
            {
                ddlbuyerstylename.DataSource = dt;
                ddlbuyerstylename.DisplayMember = "stylename";
                ddlbuyerstylename.ValueMember = "stylename";
            }
        }
        private void Bind_otheref(string _status)
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.IU_cuttingdept11("trimsothereref_all");

            if (dt.Rows.Count > 0)
            {
                ddlotherref.DataSource = dt;
                ddlotherref.DisplayMember = "otherreference";
                ddlotherref.ValueMember = "otherreference";
            }


        }
        private void Bind_COLOR(string _status)
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("trimscolornametocklist_all");

            if (dt.Rows.Count > 0)
            {
                txtcolor.DataSource = dt;
                txtcolor.DisplayMember = "color";
                txtcolor.ValueMember = "color";
            }


        }
        private void Bind_SHADEREF(string _status)
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("trimsshadereferencenamenametocklist_all");

            if (dt.Rows.Count > 0)
            {

                txtshaderefefence.DataSource = dt;
                txtshaderefefence.DisplayMember = "shadereferencename";
                txtshaderefefence.ValueMember = "shadereferencename";
            }



        }
        private void Bind_ItemReferecen(string _status)
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("trimsitemreferencenamenametocklist_all");

            if (dt.Rows.Count > 0)
            {

                txtitemreferencename.DataSource = dt;
                txtitemreferencename.DisplayMember = "itemreferencename";
                txtitemreferencename.ValueMember = "itemreferencename";
            }
        }
        private void trimsstockdetails_Load(object sender, EventArgs e)
        {
            clear();
            control_disable();
            Bind_Supplier("ALL");
            Bind_Itemname("ALL");
            Bind_Brandname("ALL");
            //Bind_ItemReferecen("ALL");
            //Bind_SHADEREF("ALL");
            //Bind_SIZE("ALL");
            //Bind_COLOR("ALL");

            Bind_buyerstylename("ALL");
            Bind_otheref("ALL");

            bind_username();
            bind_trimsstock("ALL");
            this.WindowState = FormWindowState.Maximized;

        }

        private void bind_username()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.BINDDDL2_username("bind_usernametrsinhouse");
            if (dt.Rows.Count > 0) { ddlusername.DataSource = dt; ddlusername.DisplayMember = "usename"; ddlusername.ValueMember = "usename"; }


        }
        public void control_disable()
        {
            BTNUPDATE.Visible = true;


            txtcolor.Enabled = false;
            txtgrvno.Enabled = false;
            txtitemname.Enabled = false;
            txtitemreferencename.Enabled = false;
            txtlpono.Enabled = false;
            txtshaderefefence.Enabled = false;
            txtsize.Enabled = false;
            txtSupplierName.Enabled = false;
            pnlstockstatus.Enabled = false;
            ddlbrandname.Enabled = false;

        }
        public void control_enable()
        {
            txtcolor.Enabled = true;
            txtgrvno.Enabled = true;
            txtitemname.Enabled = true;
            txtitemreferencename.Enabled = true;
            txtlpono.Enabled = true;
            txtshaderefefence.Enabled = true;
            txtsize.Enabled = true;
            txtSupplierName.Enabled = true;
            pnlstockstatus.Enabled = true;
            ddlbrandname.Enabled = true;

        }
        private void clear()
        {
            txtcolor.Text = "";
            txtgrvno.Text = "";
            txtitemname.Text = "";
            txtitemreferencename.Text = "";
            txtlpono.Text = "";
            txtshaderefefence.Text = "";
            txtsize.Text = "";
            txtSupplierName.Text = "";
            chkcolor.Checked = false;
            chkdate.Checked = false;
            chkgrvno.Checked = false;
            chkitemname.Checked = false;
            chkitemreferencename.Checked = false;
            chklpono.Checked = false;
            chkshadereference.Checked = false;
            chksize.Checked = false;
            chksuppliername.Checked = false;
            lbltotalpo.Text = "0";
            lbltotalqtyinword.Text = "0";
            chkbrandname.Checked = false;
        }

        public void bind_trimsstock(string _stockstatus)
        {

            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            //string _stockstatus = string.Empty;
            BAL_booking bal = new BAL_booking();

            if (chkStockStatus.Checked == false)
            {
                dtmain = bal.trimsstock_new("trimsstock");
                GVTRIMSSTOCKDETAILS.DataSource = null;
                if (dtmain.Rows.Count > 0)
                {
                    GVTRIMSSTOCKDETAILS.DataSource = dtmain;
                    Common.gridcolor1(GVTRIMSSTOCKDETAILS);
                }
            }
            else
            {

                if (radioButton1.Checked == true)
                {
                    _stockstatus = radioButton1.Text;
                }
                else if (radioButton2.Checked == true)
                {
                    _stockstatus = radioButton2.Text;
                }
                else if (radioButton3.Checked == true)
                {
                    _stockstatus = radioButton3.Text;
                }
                else if (radioButton4.Checked == true)
                {
                    _stockstatus = radioButton4.Text;
                }
                else if (radioButton6.Checked == true)
                {
                    _stockstatus = radioButton6.Text;
                }

                dtmain = bal.IU_fabricdetails("gettrimsstockbystatus", _stockstatus);
                GVTRIMSSTOCKDETAILS.DataSource = null;
                if (dtmain.Rows.Count > 0)
                {
                    GVTRIMSSTOCKDETAILS.DataSource = dtmain;

                }
            }

            DataTable dtsum = new DataTable();
            if (radioButton1.Checked == true)
            {
                dtsum = bal.IU_bomlist2("trimsstocktotalqtyandamtBYSTATUS", radioButton1.Text.Trim().ToUpper());
            }
            else if (radioButton2.Checked == true)
            {
                dtsum = bal.IU_bomlist2("trimsstocktotalqtyandamtBYSTATUS", radioButton2.Text.Trim().ToUpper());
            }
            else if (radioButton3.Checked == true)
            {
                dtsum = bal.IU_bomlist2("trimsstocktotalqtyandamtBYSTATUS", radioButton3.Text.Trim().ToUpper());
            }
            else if (radioButton4.Checked == true)
            {
                dtsum = bal.IU_bomlist2("trimsstocktotalqtyandamtBYSTATUS", radioButton4.Text.Trim().ToUpper());
            }
            else if (radioButton6.Checked == true)
            {
                dtsum = bal.IU_bomlist2("trimsstocktotalqtyandamtBYSTATUS", radioButton6.Text.Trim().ToUpper());
            }
            else if (radioButton5.Checked == true)
            {
                dtsum = bal.IU_fabricdetails1("trimsstocktotalqtyandamt");
            }
            lbltotalpo.Text = Convert.ToString(dtsum.Rows[0][0].ToString());
            lbltotalamt.Text = Convert.ToString(dtsum.Rows[0][1].ToString());

            RS_N2W1 rs = new RS_N2W1();

            lbltotalqtyinword.Text = rs.changeNumericToWords(Convert.ToDouble(dtsum.Rows[0][0].ToString())).ToUpper();
            lblttamtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(dtsum.Rows[0][1].ToString())).ToUpper();
            Common.gridcolor(GVTRIMSSTOCKDETAILS);

        }
        public void getqty(DataTable dt1)
        {
            dtmain = null;
            dtmain = dt1;
            string _ages = string.Empty;
            string _date = string.Empty;
            decimal sum = 0;
            lbltotalqtyinword.Text = "0";
            lbltotalpo.Text = "0";
            lbltotalamt.Text = "0";
            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                lbltotalpo.Text = Convert.ToString(Convert.ToDecimal(lbltotalpo.Text) + Convert.ToDecimal(dt1.Rows[i]["receivedqty"].ToString()));
                lbltotalamt.Text = Convert.ToString(Convert.ToDecimal(lbltotalamt.Text) + Convert.ToDecimal(dt1.Rows[i]["totalaedamt"].ToString()));
            }
            RS_N2W1 rs = new RS_N2W1();
            lbltotalqtyinword.Text = rs.changeNumericToWords(Convert.ToDouble(lbltotalpo.Text)).ToUpper();
            lblttamtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(lbltotalamt.Text)).ToUpper();

        }
        private void BIND_TRIMSSTOCK()
        {
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getstock = (from x in context.trimsgoodsreceiveditemdetails
                            orderby x.grvitemid descending
                            select new
                            {
                                x.date,
                                x.supliername,
                                x.invoiceno,
                                x.grvno,
                                x.lpono,
                                x.pono,
                                x.bookno,
                                x.itemreferencename,
                                x.itemname,
                                x.color,
                                x.sizeqty,
                                x.size,
                                x.shadereferencename,
                                x.gender,
                                x.receivedqty,
                                x.unitinqty,
                                x.shorageqty,
                                x.excessqty,
                                x.purchasename,
                                x.currencyname,
                                x.totalamt,
                                x.unitinprice,
                                x.stockstatus,
                                x.otherreference,


                            }).ToList();

            GVTRIMSSTOCKDETAILS.DataSource = getstock;
            Common.gridcolor(GVTRIMSSTOCKDETAILS);
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            ////programme booking
            //bind_trimsstock(radioButton3.Text);
            //Bind_Supplier(radioButton3.Text);
            //Bind_Itemname(radioButton3.Text);
            //Bind_ItemReferecen(radioButton3.Text);
            //Bind_SHADEREF(radioButton3.Text);
            //Bind_COLOR(radioButton3.Text);
            //Bind_SIZE(radioButton3.Text);
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            ////buyer cost booking bind_trimsstock(radioButton5.Text);
            //bind_trimsstock(radioButton2.Text);
            //Bind_Supplier(radioButton2.Text);
            //Bind_Itemname(radioButton2.Text);
            //Bind_ItemReferecen(radioButton2.Text);
            //Bind_SHADEREF(radioButton2.Text);
            //Bind_COLOR(radioButton2.Text);
            //Bind_SIZE(radioButton2.Text);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            ////one to one booking
            //bind_trimsstock(radioButton1.Text);
            //Bind_Supplier(radioButton1.Text);
            //Bind_Itemname(radioButton1.Text);
            //Bind_ItemReferecen(radioButton1.Text);
            //Bind_SHADEREF(radioButton1.Text);
            //Bind_COLOR(radioButton1.Text);
            //Bind_SIZE(radioButton1.Text);
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            //all stock status

            bind_trimsstock(radioButton5.Text);
            Bind_Supplier(radioButton5.Text);
            Bind_Itemname(radioButton5.Text);
            Bind_ItemReferecen(radioButton5.Text);
            Bind_SHADEREF(radioButton5.Text);
            Bind_COLOR(radioButton5.Text);
            Bind_SIZE(radioButton5.Text);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public void gettotalqty(DataTable dt)
        {
            //lbltotalpo.Text = "0";
            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    lbltotalpo.Text = Convert.ToString(Convert.ToInt32(lbltoalqty.Text) + Convert.ToDouble(dt.Rows[i]["receivedqty"].ToString()));
            //}
            //RS_N2W1 rs = new RS_N2W1();
            //lbltotalqtyinword.Text = rs.changeNumericToWords((lbltoalqty.Text)).ToUpper();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            //search button work here 
            //MessageBox.Show("WELCOME TO SEARCH STOCK");
            lbltotalpo.Text = "0";
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            string _stockstatus = string.Empty;
            if (radioButton1.Checked == true) { _stockstatus = radioButton1.Text; }
            if (radioButton2.Checked == true) { _stockstatus = radioButton2.Text; }
            if (radioButton3.Checked == true) { _stockstatus = radioButton3.Text; }
            if (radioButton4.Checked == true) { _stockstatus = radioButton4.Text; }
            if (radioButton5.Checked == true) { _stockstatus = radioButton5.Text; }

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            

            if (chkdate.Checked == true)
            {
                dt = bal.SerchTrimsDatewise("searhcdatewisestock", Convert.ToDateTime(dateTimePicker1.Text).ToString("dd/MM/yyyy"), Convert.ToDateTime(dateTimePicker2.Text).ToString("dd/MM/yyyy"));
            }
            if (chkbuyerstyleno.Checked == true)
            {
                BAL_booking B = new BAL_booking();
                dt = B.dailyreport_productiondashboard("GETALLTRIMSLISTBYSTYLENO", ddlbuyerstylename.Text.Trim());


            }
            if (chklpono.Checked == true)
            {
                BAL_booking B = new BAL_booking();
                dt = B.GETALLTRIMSLISTBYLpono("GETALLTRIMSLISTBYLpono", Convert.ToInt32(txtlpono.Text.Trim().ToUpper()));

            }
            if (chkgrvno.Checked == true)
            {
                BAL_booking B = new BAL_booking();
                dt = B.GETALLTRIMSLISTBYLpono("GETALLTRIMSLISTBYGrvno", Convert.ToInt32(txtgrvno.Text.Trim().ToUpper()));

            }
            if (chkStockStatus.Checked == true)
            {


                DataView dv11 = new DataView();
                dv11 = dt.DefaultView;
                dv11.RowFilter = "stockstatus= '" + _stockstatus.Trim().ToUpper() + "'";
                dt = dv11.ToTable();
            }

            if (CHKOTHEREF.Checked == true)
            {
                BAL_booking B = new BAL_booking();
                dt = B.GETALLTRIMSLISTBYSUPPLIERWISE("GETALLTRIMSLISTBYOtherRef", ddlotherref.Text.Trim().ToUpper());


            }
            if (chksuppliername.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "supliername= '" + txtSupplierName.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                else
                {
                    BAL_booking B = new BAL_booking();
                    dt = B.GETALLTRIMSLISTBYSUPPLIERWISE("GETALLTRIMSLISTBYSUPPLIERWISE", txtSupplierName.Text.Trim().ToUpper());

                }

            }

            if (chkbrandname.Checked == true)
            {
                BAL_booking B = new BAL_booking();
                dt = B.GETALLTRIMSLISTBYSUPPLIERWISE("GetTrimsItembyBrandwise", ddlbrandname.Text.Trim().ToUpper());

                if (chksuppliername.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "supliername= '" + txtSupplierName.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
            }
            if (chkitemname.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {
                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "itemname= '" + txtitemname.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();

                    if (chksuppliername.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "supliername= '" + txtSupplierName.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();
                    }

                }
                else
                {
                    BAL_booking B = new BAL_booking();
                    dt = B.GETALLTRIMSLISTBYSUPPLIERWISE("GETALLTRIMSLISTBYitemname", txtitemname.Text.Trim().ToUpper());

                }
            }

            if (chkitemreferencename.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {


                    DataView dv12 = new DataView();
                    dv12 = dt.DefaultView;
                    dv12.RowFilter = "itemreferencename= '" + txtitemreferencename.Text.Trim().ToUpper() + "'";
                    dt = dv12.ToTable();
                }
                else
                {
                    BAL_booking B = new BAL_booking();
                    dt = B.GETALLTRIMSLISTBYSUPPLIERWISE("GETALLTRIMSLISTBYitemref", txtitemreferencename.Text.Trim().ToUpper());

                }
            }
            if (chkshadereference.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {
                    DataView dv13 = new DataView();
                    dv13 = dt.DefaultView;
                    dv13.RowFilter = "shadereferencename= '" + txtshaderefefence.Text.Trim().ToUpper() + "'";
                    dt = dv13.ToTable();
                }
                else
                {
                    BAL_booking B = new BAL_booking();
                    dt = B.GETALLTRIMSLISTBYSUPPLIERWISE("GETALLTRIMSLISTBYShad", txtshaderefefence.Text.Trim().ToUpper());

                }

            }
            if (chksize.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {
                    DataView dv14 = new DataView();
                    dv14 = dt.DefaultView;
                    dv14.RowFilter = "size= '" + txtsize.Text.Trim().ToUpper() + "'";
                    dt = dv14.ToTable();
                }
                else
                {
                    BAL_booking B = new BAL_booking();
                    dt = B.GETALLTRIMSLISTBYSUPPLIERWISE("GETALLTRIMSLISTBYSize", txtsize.Text.Trim().ToUpper());

                }
            }
            if (chkcolor.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {


                    DataView dv15 = new DataView();
                    dv15 = dt.DefaultView;
                    dv15.RowFilter = "color= '" + txtcolor.Text.Trim().ToUpper() + "'";
                    dt = dv15.ToTable();
                }
                else
                {
                    BAL_booking B = new BAL_booking();
                    dt = B.GETALLTRIMSLISTBYSUPPLIERWISE("GETALLTRIMSLISTBYColor", txtcolor.Text.Trim().ToUpper());

                }
            }
         
            if (chkusername.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {
                    DataView dv1171 = new DataView();
                    dv1171 = dt.DefaultView;
                    dv1171.RowFilter = "purchasename= '" + ddlusername.Text.Trim().ToUpper() + "'";
                    dt = dv1171.ToTable();
                }
                else
                {
                    BAL_booking B = new BAL_booking();
                    dt = B.GETALLTRIMSLISTBYSUPPLIERWISE("GETALLTRIMSLISTBYUsername", Convert.ToString(ddlusername.Text.Trim().ToUpper()));
                }

            }
            if (chkstockid.Checked == true)
            {
                BAL_booking B = new BAL_booking();
                dt = B.GETALLTRIMSLISTBYLpono("GETALLTRIMSLISTBYGrvitemid", Convert.ToInt32(ddlstockid.Text.Trim().ToUpper()));
            }
            GVTRIMSSTOCKDETAILS.DataSource = dt;
            //gettotalqty(dt);
            dtmain = null;
            dtmain = dt;
            getqty(dt);
            Common.gridcolor2(GVTRIMSSTOCKDETAILS);
            GVTRIMSSTOCKDETAILS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            GVTRIMSSTOCKDETAILS.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            
            //foreach (DataGridViewRow row in GVTRIMSSTOCKDETAILS.Rows)
            //{
            //    row.Height = 30;

            //}
        }

        private void txtSupplierName_LostFocus(object sender, EventArgs e)
        {
            //garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            //string _stockstatus = string.Empty;
            //if (radioButton1.Checked == true) { _stockstatus = radioButton1.Text; }
            //if (radioButton2.Checked == true) { _stockstatus = radioButton2.Text; }
            //if (radioButton3.Checked == true) { _stockstatus = radioButton3.Text; }
            //if (radioButton4.Checked == true) { _stockstatus = radioButton4.Text; }
            //if (radioButton5.Checked == true) { _stockstatus = radioButton5.Text; }

            //if (_stockstatus.ToUpper() == "ALL")
            //{
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dt = new DataTable();
            //    dt = bal.Gettrimsstock("trimsstock", _stockstatus);
            //    if (dt.Rows.Count == 0)
            //    {
            //        dt = bal.Gettrimsstock("trimsstock_all", _stockstatus);
            //    }
            //    if (dt.Rows.Count > 0)
            //    {
            //        // "ItemId= '" + Get_ItemName(txtitemname.Text) + "'";
            //        if (txtSupplierName.Text != "")
            //        {
            //            DataView dv11 = new DataView();
            //            dv11 = dt.DefaultView;
            //            dv11.RowFilter = "supliername= '" + txtSupplierName.Text.Trim().ToUpper() + "'";
            //            dt = dv11.ToTable();
            //        }
            //    }

            //    GVTRIMSSTOCKDETAILS.DataSource = dt;

            //}
            //Common.gridcolor1(GVTRIMSSTOCKDETAILS);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            control_disable();
            clear();

            bind_trimsstock("ALL");

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //////get print priview
            //////print TRIMS PURCHASE ORDER List


            //try
            //{
            //    if (DialogResult.Yes == MessageBox.Show("DO You Want to Print this stock record?", "Edit Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            //    {

            //        //decimal ostk = 0;

            //        System.Data.DataTable dtreport = new System.Data.DataTable();
            //        BAL_booking bal = new BAL_booking();
            //        dtreport = dtmain;
            //        if (dtreport.Rows.Count > 0)
            //        {
            //            rptViewer r = new rptViewer();
            //            r.View_Report("trimsstock", "", dtreport, "P");
            //            r.Show();
            //        }
            //        else
            //        {
            //            MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //        }


            //    }

            //}
            //catch (Exception ex)
            //{
            //    //Clear_Grid_Check();
            //    MessageBox.Show(ex.Message, "Error");
            //}

            //////DataTable dt = Get_StockList1();
            //////rptViewer r = new rptViewer();
            //////r.View_Report("StockList", "", dt, "P");
            //////r.Show();
            //////this.Close();

            //getdateonoutlookexpress();
            //getexcell();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(GVTRIMSSTOCKDETAILS, sfd.FileName);
                MessageBox.Show("Data Exported");
            }

        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(GVTRIMSSTOCKDETAILS.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < GVTRIMSSTOCKDETAILS.Rows.Count - 1; i++)
            {
                string stLine = "";
                for (int j = 0; j < data.Rows[i].Cells.Count; j++)
                    stLine = stLine.ToString() + Convert.ToString(data.Rows[i].Cells[j].Value) + "\t";
                stOutput += stLine + "\r\n";
            }
            Encoding utf16 = Encoding.GetEncoding(1254);
            byte[] output = utf16.GetBytes(stOutput);
            FileStream fs = new FileStream(file, FileMode.Create);
            BinaryWriter bw = new BinaryWriter(fs);
            bw.Write(output, 0, output.Length);
            bw.Flush();
            bw.Close();
            fs.Close();
        }

        private void trimsstockdetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                //search button work here 
                //MessageBox.Show("WELCOME TO SEARCH STOCK");

                garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
                string _stockstatus = string.Empty;
                if (radioButton1.Checked == true) { _stockstatus = radioButton1.Text; }
                if (radioButton2.Checked == true) { _stockstatus = radioButton2.Text; }
                if (radioButton3.Checked == true) { _stockstatus = radioButton3.Text; }
                if (radioButton4.Checked == true) { _stockstatus = radioButton4.Text; }
                if (radioButton5.Checked == true) { _stockstatus = radioButton5.Text; }

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.Gettrimsstock("trimsstock", _stockstatus);
                if (dt.Rows.Count == 0)
                {
                    dt = bal.Gettrimsstock("trimsstock_all", _stockstatus);
                }
                if (dt.Rows.Count > 0)
                {
                    // "ItemId= '" + Get_ItemName(txtitemname.Text) + "'";
                    if (txtSupplierName.Text != "")
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "supliername= '" + txtSupplierName.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();
                    } if (txtitemname.Text != "")
                    {
                        DataView dv = new DataView();
                        dv = dt.DefaultView;
                        dv.RowFilter = "itemname= '" + txtitemname.Text.Trim().ToUpper() + "'";
                        dt = dv.ToTable();
                    }
                    if (txtitemreferencename.Text != "")
                    {
                        DataView dv12 = new DataView();
                        dv12 = dt.DefaultView;
                        dv12.RowFilter = "itemreferencename= '" + txtitemreferencename.Text.Trim().ToUpper() + "'";
                        dt = dv12.ToTable();
                    }
                    if (txtshaderefefence.Text != "")
                    {
                        DataView dv13 = new DataView();
                        dv13 = dt.DefaultView;
                        dv13.RowFilter = "shadereferencename= '" + txtshaderefefence.Text.Trim().ToUpper() + "'";
                        dt = dv13.ToTable();
                    }
                    if (txtsize.Text != "")
                    {
                        DataView dv14 = new DataView();
                        dv14 = dt.DefaultView;
                        dv14.RowFilter = "size= '" + txtsize.Text.Trim().ToUpper() + "'";
                        dt = dv14.ToTable();
                    }
                    if (txtcolor.Text != "")
                    {
                        DataView dv15 = new DataView();
                        dv15 = dt.DefaultView;
                        dv15.RowFilter = "color= '" + txtcolor.Text.Trim().ToUpper() + "'";
                        dt = dv15.ToTable();
                    }
                    if (txtlpono.Text != "")
                    {
                        DataView dv16 = new DataView();
                        dv16 = dt.DefaultView;
                        dv16.RowFilter = "lpono= '" + txtlpono.Text.Trim().ToUpper() + "'";
                        dt = dv16.ToTable();
                    }
                    if (txtgrvno.Text != "")
                    {
                        DataView dv17 = new DataView();
                        dv17 = dt.DefaultView;
                        dv17.RowFilter = "grvno= '" + txtgrvno.Text.Trim().ToUpper() + "'";
                        dt = dv17.ToTable();
                    }

                }

                GVTRIMSSTOCKDETAILS.DataSource = dt;
                Common.gridcolor1(GVTRIMSSTOCKDETAILS);
                //SearchForm searchForm = new SearchForm();
                //searchForm.Show();
            }
        }

        private void trimsstockdetails_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F1)
            {
                //search button work here 
                //MessageBox.Show("WELCOME TO SEARCH STOCK");

                garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
                string _stockstatus = string.Empty;
                if (radioButton1.Checked == true) { _stockstatus = radioButton1.Text; }
                if (radioButton2.Checked == true) { _stockstatus = radioButton2.Text; }
                if (radioButton3.Checked == true) { _stockstatus = radioButton3.Text; }
                if (radioButton4.Checked == true) { _stockstatus = radioButton4.Text; }
                if (radioButton5.Checked == true) { _stockstatus = radioButton5.Text; }

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.Gettrimsstock("trimsstock", _stockstatus);
                if (dt.Rows.Count == 0)
                {
                    dt = bal.Gettrimsstock("trimsstock_all", _stockstatus);
                }
                if (dt.Rows.Count > 0)
                {
                    // "ItemId= '" + Get_ItemName(txtitemname.Text) + "'";
                    if (txtSupplierName.Text != "")
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "supliername= '" + txtSupplierName.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();
                    } if (txtitemname.Text != "")
                    {
                        DataView dv = new DataView();
                        dv = dt.DefaultView;
                        dv.RowFilter = "itemname= '" + txtitemname.Text.Trim().ToUpper() + "'";
                        dt = dv.ToTable();
                    }
                    if (txtitemreferencename.Text != "")
                    {
                        DataView dv12 = new DataView();
                        dv12 = dt.DefaultView;
                        dv12.RowFilter = "itemreferencename= '" + txtitemreferencename.Text.Trim().ToUpper() + "'";
                        dt = dv12.ToTable();
                    }
                    if (txtshaderefefence.Text != "")
                    {
                        DataView dv13 = new DataView();
                        dv13 = dt.DefaultView;
                        dv13.RowFilter = "shadereferencename= '" + txtshaderefefence.Text.Trim().ToUpper() + "'";
                        dt = dv13.ToTable();
                    }
                    if (txtsize.Text != "")
                    {
                        DataView dv14 = new DataView();
                        dv14 = dt.DefaultView;
                        dv14.RowFilter = "size= '" + txtsize.Text.Trim().ToUpper() + "'";
                        dt = dv14.ToTable();
                    }
                    if (txtcolor.Text != "")
                    {
                        DataView dv15 = new DataView();
                        dv15 = dt.DefaultView;
                        dv15.RowFilter = "color= '" + txtcolor.Text.Trim().ToUpper() + "'";
                        dt = dv15.ToTable();
                    }
                    if (txtlpono.Text != "")
                    {
                        DataView dv16 = new DataView();
                        dv16 = dt.DefaultView;
                        dv16.RowFilter = "lpono= '" + txtlpono.Text.Trim().ToUpper() + "'";
                        dt = dv16.ToTable();
                    }
                    if (txtgrvno.Text != "")
                    {
                        DataView dv17 = new DataView();
                        dv17 = dt.DefaultView;
                        dv17.RowFilter = "grvno= '" + txtgrvno.Text.Trim().ToUpper() + "'";
                        dt = dv17.ToTable();
                    }

                }

                GVTRIMSSTOCKDETAILS.DataSource = dt;
                Common.gridcolor1(GVTRIMSSTOCKDETAILS);
                //SearchForm searchForm = new SearchForm();
                //searchForm.Show();
            }
        }

        private void trimsstockdetails_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void GVTRIMSSTOCKDETAILS_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {

            //if ((e.ColumnIndex == 2 || e.ColumnIndex == 4 || e.ColumnIndex == 21 || e.ColumnIndex == 27) && e.RowIndex >= 0)
            //{
            //    if (!String.IsNullOrEmpty(e.Value.ToString()))
            //    {
            //        Color bc = Color.White;
            //        Color fc = Color.Black;
            //        //if (e.Value.ToString().ToUpper() == "DROPPED")
            //        //{
            //        //    bc = Color.Crimson;
            //        //    fc = Color.White;
            //        //}
            //        //else if (e.Value.ToString().ToUpper() == "CLOSED")
            //        //{
            //        //    bc = Color.Green;
            //        //    fc = Color.White;
            //        //}
            //        //else if (e.Value.ToString().ToUpper() == "PAY AT CONVENIENCE")
            //        //{
            //        //    bc = Color.LightBlue;
            //        //    fc = Color.Black;
            //        //}
            //        //else if (e.Value.ToString().ToUpper() == "REFUSE TO PAY")
            //        //{
            //        //    bc = Color.LightCoral;
            //        //    fc = Color.Crimson;
            //        //}
            //        bc = Color.LightCoral;
            //        fc = Color.Crimson;

            //        if (bc != Color.White && fc != Color.Black)
            //        {
            //            for (int i = 0; i < GVTRIMSSTOCKDETAILS.ColumnCount; i++)
            //            {
            //                GVTRIMSSTOCKDETAILS.Rows[e.RowIndex].Cells[i].Style.BackColor = bc;
            //                GVTRIMSSTOCKDETAILS.Rows[e.RowIndex].Cells[i].Style.ForeColor = fc;
            //            }
            //            e.CellStyle.SelectionBackColor = bc;
            //            e.CellStyle.SelectionForeColor = fc;
            //        }
            //    }

            //}

        }

        private void GVTRIMSSTOCKDETAILS_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.Control && e.KeyCode == Keys.S)
            //{
            //    bind_trimsstock("ALL");
            //}
            //else if (e.KeyCode == Keys.F5)
            //{
            //    string txt = "";
            //    //GVTRIMSSTOCKDETAILS.SelectedRows[0].Cells[2].Value = string.Empty;

            //    //txt = GVTRIMSSTOCKDETAILS.Rows[1].Cells["stockstatus"].Value.ToString();
            //    //bind_trimsstock(txt);
            //    getstock(GVTRIMSSTOCKDETAILS.SelectedRows[0].Cells);
            //}

        }

        private void getstock(DataGridViewCellCollection row1)
        {
            MessageBox.Show(row1[1].Value.ToString());

        }

        private void chksuppliername_CheckedChanged(object sender, EventArgs e)
        {
            if (chksuppliername.Checked == true)
            {

                txtSupplierName.Enabled = true;
                txtSupplierName.Focus();
            }
            else if (chksuppliername.Checked == false)
            {
                txtSupplierName.Enabled = false;
                txtSupplierName.Text = "";

            }
        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dateTimePicker1.Enabled = true; dateTimePicker2.Enabled = true;
                dateTimePicker1.Focus();
            }
            else if (chkdate.Checked == false)
            {
                dateTimePicker2.Enabled = false;
                dateTimePicker1.Enabled = false;


            }
        }

        private void chkitemname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemname.Checked == true)
            {

                txtitemname.Enabled = true;
                txtitemname.Focus();
            }
            else if (chkitemname.Checked == false)
            {
                txtitemname.Enabled = false;
                txtitemname.Text = "";

            }
        }

        private void chkitemreferencename_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemreferencename.Checked == true)
            {

                txtitemreferencename.Enabled = true;
                txtitemreferencename.Focus();
            }
            else if (chkitemreferencename.Checked == false)
            {
                txtitemreferencename.Enabled = false;
                txtitemreferencename.Text = "";

            }
        }

        private void chkshadereference_CheckedChanged(object sender, EventArgs e)
        {
            if (chkshadereference.Checked == true)
            {

                txtshaderefefence.Enabled = true;
                txtshaderefefence.Focus();
            }
            else if (chkshadereference.Checked == false)
            {
                txtshaderefefence.Enabled = false;
                txtshaderefefence.Text = "";

            }

        }

        private void chksize_CheckedChanged(object sender, EventArgs e)
        {

            if (chksize.Checked == true)
            {

                txtsize.Enabled = true;
                txtsize.Focus();
            }
            else if (chksize.Checked == false)
            {
                txtsize.Enabled = false;
                txtsize.Text = "";

            }

        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcolor.Checked == true)
            {

                txtcolor.Enabled = true;
                txtcolor.Focus();
            }
            else if (chkcolor.Checked == false)
            {
                txtcolor.Enabled = false;
                txtcolor.Text = "";

            }
        }

        private void chklpono_CheckedChanged(object sender, EventArgs e)
        {
            if (chklpono.Checked == true)
            {

                txtlpono.Enabled = true;
                txtlpono.Focus();
            }
            else if (chklpono.Checked == false)
            {
                txtlpono.Enabled = false;
                txtlpono.Text = "";

            }
        }

        private void chkgrvno_CheckedChanged(object sender, EventArgs e)
        {
            if (chkgrvno.Checked == true)
            {

                txtgrvno.Enabled = true;
                txtgrvno.Focus();
            }
            else if (chkgrvno.Checked == false)
            {
                txtgrvno.Enabled = false;
                txtgrvno.Text = "";

            }
        }

        private void txtshaderefefence_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtitemname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void radioButton5_CheckedChanged_1(object sender, EventArgs e)
        {
            ////all stock status

            //bind_trimsstock(radioButton5.Text);
            //Bind_Supplier(radioButton5.Text);
            //Bind_Itemname(radioButton5.Text);
            //Bind_ItemReferecen(radioButton5.Text);
            //Bind_SHADEREF(radioButton5.Text);
            //Bind_COLOR(radioButton5.Text);
            //Bind_SIZE(radioButton5.Text);
        }
        private void BIND_ref(string _itemname)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT_waist("binditemrefbycategoryname1", _itemname.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                txtitemreferencename.DataSource = dt;
                txtitemreferencename.DisplayMember = "ITEMREFERENCENAME";
                txtitemreferencename.ValueMember = "ITEMREFERENCENAME";
            }

        }
        private void BIND_shad(string _itemname, string _ref)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("bindSHADrefbycategoryname1", _itemname.Trim().ToUpper(), _ref.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                txtshaderefefence.DataSource = dt;
                txtshaderefefence.DisplayMember = "SHADEREFERENCENAME";
                txtshaderefefence.ValueMember = "SHADEREFERENCENAME";
            }
        }
        private void BIND_size(string _itemname, string _ref, string _shad)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT_1("bindSIZErefbycategoryname1", _itemname.Trim().ToUpper(), _ref.Trim().ToUpper(), _shad.Trim());
            if (dt.Rows.Count > 0)
            {
                txtsize.DataSource = dt;
                txtsize.DisplayMember = "size";
                txtsize.ValueMember = "size";

            }
        }
        private void txtshaderefefence_SelectedIndexChanged(object sender, EventArgs e)
        {
            BIND_size(txtitemname.Text.Trim(), txtitemreferencename.Text.Trim().ToUpper(), txtshaderefefence.Text.Trim().ToUpper());
        }

        private void txtshaderefefence_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void txtitemreferencename_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void txtitemname_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void txtSupplierName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void txtgrvno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void txtlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void txtcolor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void txtsize_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void BTNUPDATE_Click(object sender, EventArgs e)
        {

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(GVTRIMSSTOCKDETAILS, sfd.FileName);
            }
            MessageBox.Show("Data Exported");
            ////update purchase order

            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            ////UPDATE 
            //foreach (DataGridViewRow rw in GVTRIMSSTOCKDETAILS.Rows)
            //{
            //    this.Text = "PLEASE WAIT... WHILE UPDATING.";
            //    this.Enabled = false;
            //    GVTRIMSSTOCKDETAILS.Enabled = false;


            //    Int32 _bomitemid = Convert.ToInt32(rw.Cells["grvitemid"].Value.ToString());
            //    var updatefabricitem = (from x in context.trimsgoodsreceiveditemdetails
            //                            where x.grvitemid == _bomitemid
            //                            select x).ToList();
            //    if (updatefabricitem.Count() > 0)
            //    {
            //        decimal _unitaed = decimal.Zero;
            //        _unitaed = Convert.ToDecimal(3.675);

            //        foreach (App_Code.trimsgoodsreceiveditemdetail c1 in updatefabricitem)
            //        {
            //            c1.color = rw.Cells["color"].Value.ToString().ToUpper().Trim();
            //            c1.receivedqty = Convert.ToDecimal(rw.Cells["receivedqty"].Value.ToString());
            //            c1.shadereferencename = rw.Cells["shadereferencename"].Value.ToString().ToUpper().Trim();
            //            c1.itemreferencename = rw.Cells["itemreferencename"].Value.ToString().ToUpper().Trim();
            //            c1.stockstatus = rw.Cells["stockstatus"].Value.ToString().ToUpper().Trim();
            //            c1.stylename = rw.Cells["stylename"].Value.ToString().ToUpper().Trim();
            //            c1.purchasename = rw.Cells["purchasename"].Value.ToString().ToUpper().Trim();
            //            c1.otherreference = rw.Cells["otherreference"].Value.ToString().ToUpper().Trim();
            //            c1.composition = rw.Cells["composition"].Value.ToString().ToUpper().Trim();
            //            c1.lastupdatebywhome = Common.Username1;
            //            c1.lastupdatedate = DateTime.Now.ToString().Trim();
            //            c1.size = rw.Cells["size"].Value.ToString().Trim();
            //            c1.otherreference = rw.Cells["otherreference"].Value.ToString().Trim();
            //            c1.totalamt = Convert.ToDecimal(rw.Cells["unitinprice"].Value.ToString()) * Convert.ToDecimal(rw.Cells["receivedqty"].Value.ToString());
            //            c1.totalaedamt = (Convert.ToDecimal(rw.Cells["unitinprice"].Value.ToString()) * Convert.ToDecimal(rw.Cells["receivedqty"].Value.ToString())) * Convert.ToDecimal(3.675);

            //            context.SubmitChanges();

            //        }


            //    }

            //}
            //MessageBox.Show("STOCK UPDATED SUCESSFULLY");
            //this.Text = "TRIMS STOCK LIST";
            //this.Enabled = true;
            //GVTRIMSSTOCKDETAILS.Enabled = true;
            //Common.gridcolor(GVTRIMSSTOCKDETAILS);

        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            ////buyer cost booking bind_trimsstock(radioButton5.Text);
            //bind_trimsstock(radioButton6.Text);
            //Bind_Supplier(radioButton6.Text);
            //Bind_Itemname(radioButton6.Text);
            //Bind_ItemReferecen(radioButton6.Text);
            //Bind_SHADEREF(radioButton6.Text);
            //Bind_COLOR(radioButton6.Text);
            //Bind_SIZE(radioButton6.Text);
        }

        private void ddlotherref_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void ddlstockid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void GVTRIMSSTOCKDETAILS_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void chkstockid_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void CHKOTHEREF_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {

                ddlyear.Enabled = true;
                ddlyear.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                ddlyear.Enabled = false;
                ddlyear.Text = "";

            }
        }

        private void txtitemname_SelectedIndexChanged(object sender, EventArgs e)
        {
            BIND_ref(txtitemname.Text.Trim());
        }

        private void txtitemreferencename_SelectedIndexChanged(object sender, EventArgs e)
        {
            BIND_shad(txtitemname.Text.Trim(), txtitemreferencename.Text.Trim().ToUpper());
        }

        private void chkusername_CheckedChanged(object sender, EventArgs e)
        {
            if (chkusername.Checked == true)
            {

                ddlusername.Enabled = true;
                ddlusername.Focus();
            }
            else if (chkusername.Checked == false)
            {
                ddlusername.Enabled = false;
                ddlusername.Text = "";

            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (GVTRIMSSTOCKDETAILS.SelectedRows.Count > 0)
            {
                for (int k = 0; k < GVTRIMSSTOCKDETAILS.SelectedRows.Count; k++)
                {
                    int selectedIndex = GVTRIMSSTOCKDETAILS.SelectedRows[k].Index;

                    Int32 _grvitemid = 0;
                    _grvitemid = Convert.ToInt32(GVTRIMSSTOCKDETAILS["grvitemid", selectedIndex].Value.ToString());

                    Int32 _itemid = 0;
                    _itemid = Convert.ToInt32(GVTRIMSSTOCKDETAILS["itemid", selectedIndex].Value.ToString());

                    BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                    balmaster.updateitemidbystock("updateitemidbystock", _itemid, _grvitemid);

                }
                MessageBox.Show("ITEM ID UPDATE SUCCESSFULLY");
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void CHKITEMWISELIST_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkStockStatus_CheckedChanged(object sender, EventArgs e)
        {

            if (chkStockStatus.Checked == true)
            {

                pnlstockstatus.Enabled = true;
                pnlstockstatus.Focus();
            }
            else if (chkStockStatus.Checked == false)
            {
                pnlstockstatus.Enabled = false;
                pnlstockstatus.Text = "";

            }
        }

        private void chkbrandname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbrandname.Checked == true)
            {

                ddlbrandname.Enabled = true;
                ddlbrandname.Focus();
            }
            else if (chkbrandname.Checked == false)
            {
                ddlbrandname.Enabled = false;
                ddlbrandname.Text = "";

            }
        }
    }
}
