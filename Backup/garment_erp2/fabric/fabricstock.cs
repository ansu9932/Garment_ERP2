using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using Excel = Microsoft.Office.Interop.Excel;
using System.IO;
using DataGridViewAutoFilter;
using System.Data.SqlClient;

namespace garment_erp2.fabric
{
    public partial class fabricstock : Form
    {
        private int mintTotalRecords = 0;
        private int mintPageSize = 0;
        private int mintPageCount = 0;
        private int mintCurrentPage = 1;

        RS_N2W1 rs = new RS_N2W1();
        DataTable dtmain = new DataTable();
        public fabricstock()
        {
            InitializeComponent();
        }

        private void fabricstock_Load(object sender, EventArgs e)
        {
            Control_disable();
            Control_tabindex();
            bind_brandname();
            bind_cmpo();
            bind_merch();
            bind_weave();

            Bin_Color();
            BIND_ETF();
            BIND_lpono();
            bind_categoryname();
            bind_stock();

        }

        private void bind_categoryname()
        {
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            DataTable dt4 = new DataTable();
            DataTable dt5 = new DataTable();
            DataTable dt6 = new DataTable();
            DataTable dt7 = new DataTable();


            BAL_booking bal = new BAL_booking();
            dt1 = bal.IU_bomlist1("bindweight_stock");
            dt2 = bal.IU_bomlist1("bindproductname_stock");
            dt3 = bal.IU_bomlist1("bindsubcategoryname_stock");
            dt4 = bal.IU_bomlist1("bindcategoryname_stock");
            dt5 = bal.IU_bomlist1("bindyear_stock");
            dt6 = bal.IU_bomlist1("bindinvoiceno_stock");
            dt7 = bal.IU_bomlist1("bindsuppliername_stock");

            if (dt4.Rows.Count > 0)
            {
                ddlcategoryname.DataSource = dt4;
                ddlcategoryname.DisplayMember = "categoryname";
                ddlcategoryname.ValueMember = "categoryname";
            }
            if (dt3.Rows.Count > 0)
            {
                ddlsubcategoryname.DataSource = dt3;
                ddlsubcategoryname.DisplayMember = "subcategoryname";
                ddlsubcategoryname.ValueMember = "subcategoryname";
            }
            if (dt2.Rows.Count > 0)
            {
                ddlproductname.DataSource = dt2;
                ddlproductname.DisplayMember = "productname";
                ddlproductname.ValueMember = "productname";
            }
            if (dt1.Rows.Count > 0)
            {
                ddlweight.DataSource = dt1;
                ddlweight.DisplayMember = "weight";
                ddlweight.ValueMember = "weight";
            }
            if (dt5.Rows.Count > 0)
            {
                ddlyear.DataSource = dt5;
                ddlyear.DisplayMember = "fyear";
                ddlyear.ValueMember = "fyear";
            }
            if (dt6.Rows.Count > 0)
            {

                ddlinvoice.DataSource = dt6;
                ddlinvoice.DisplayMember = "invoiceno";
                ddlinvoice.ValueMember = "invoiceno";
            }
            if (dt7.Rows.Count > 0)
            {
                ddlsuppliername.DataSource = dt7;
                ddlsuppliername.DisplayMember = "suppliername";
                ddlsuppliername.ValueMember = "suppliername";
            }
        }
        private void BIND_lpono()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("bindlpono");
            if (dt.Rows.Count > 0)
            {

                txtlpono.DataSource = dt;
                txtlpono.DisplayMember = "lpono";
                txtlpono.ValueMember = "lpono";

            }
            //else { txtlpono.AutoCompleteCustomSource.Clear(); }


        }
        private void BIND_ETF()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("bindetfno");
            if (dt.Rows.Count > 0)
            {
                txtetfno.DataSource = dt;
                txtetfno.DisplayMember = "etfno";
                txtetfno.ValueMember = "etfno";

            }

        }
        private void Bin_Color()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("bindallcolor");
            if (dt.Rows.Count > 0)
            {

                txtcolor.DataSource = dt;
                txtcolor.DisplayMember = "color";
                txtcolor.ValueMember = "color";

            }


        }
        private void bind_weave()
        {
            //sp = bindstatusforstock

            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = bal.IU_fabricdetails1("bindstatusforstock");
            //if (dt.Rows.Count > 0)
            //{


            //    ddlstatus.DataSource = dt;
            //    ddlstatus.DisplayMember = "status";
            //    ddlstatus.ValueMember = "status";
            //    ddlstatus.SelectedIndex = 0;
            //}

        }

        private void bind_merch()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Gettrimsstock1("getmerchnamefromstock");
            if (dt.Rows.Count > 0)
            {


                ddlmerch.DataSource = dt;
                ddlmerch.DisplayMember = "merchandisername";
                ddlmerch.ValueMember = "merchandisername";
                ddlmerch.SelectedIndex = 0;
            }
        }

        private void bind_cmpo()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Gettrimsstock1("getcompositionfromstock");
            if (dt.Rows.Count > 0)
            {

                ddlcomposition.Items.Add("--SELECT--");
                ddlcomposition.DataSource = dt;
                ddlcomposition.DisplayMember = "COMPOSITION";
                ddlcomposition.ValueMember = "COMPOSITION";
                ddlcomposition.SelectedIndex = 0;
            }
        }

        private void bind_brandname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Gettrimsstock1("getbrandcodefromstock");
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.Items.Add("--SELECT--");
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "Brandname";
                ddlbrandname.ValueMember = "Brandname";
                ddlbrandname.SelectedIndex = 0;
            }
        }

        private void Control_Enable()
        {
            ddlyear.Enabled = true;
            dptfrom.Enabled = true;
            dptto.Enabled = true;
            txtlpono.Enabled = true;
            txtetfno.Enabled = true;
            txtcolor.Enabled = true;
            ddlbrandname.Enabled = true;
            ddlmerch.Enabled = true;
            ddlcomposition.Enabled = true;
            btnDelete.Enabled = true;
            button1.Enabled = true;
            gvstock.Enabled = true;
            button2.Enabled = true;
            dptfrom.Enabled = true;
            ddlinvoice.Enabled = true;
            ddlsuppliername.Enabled = true;
        }
        private void Control_disable()
        {
            dptfrom.Enabled = false;
            dptto.Enabled = false;
            txtlpono.Enabled = false;
            txtetfno.Enabled = false;
            txtcolor.Enabled = false;
            ddlbrandname.Enabled = false;
            ddlmerch.Enabled = false;
            ddlcomposition.Enabled = false;
            dptfrom.Enabled = false;
            ddlcategoryname.Enabled = false;
            ddlsubcategoryname.Enabled = false;
            ddlweight.Enabled = false;
            ddlproductname.Enabled = false;
            ddlyear.Enabled = false;
            ddlinvoice.Enabled = false;
            ddlsuppliername.Enabled = false;
        }

        private void Control_tabindex()
        {
            dptfrom.TabIndex = 0;
            dptto.TabIndex = 1;
            txtlpono.TabIndex = 2;
            txtetfno.TabIndex = 3;
            txtcolor.TabIndex = 4;
            ddlbrandname.TabIndex = 5;
            ddlmerch.TabIndex = 6;
            ddlcomposition.TabIndex = 7;
            btnDelete.TabIndex = 8;
            button1.TabIndex = 9;
            gvstock.TabIndex = 10;
            button2.TabIndex = 11;
            dptfrom.TabIndex = 12;

        }
        public void clear()
        {
            txtlpono.Text = "";
            txtetfno.Text = "";
            txtcolor.Text = "";
            chkcolor.Checked = false;
            chkcomposition.Checked = false;
            chketfno.Checked = false;
            chklpono.Checked = false;
            chkmerch.Checked = false;
            chkbrandname.Checked = false;


        }
        private void CreateUnboundButtonColumn(string _ages)
        {
            // Initialize the button column.
            DataGridViewButtonColumn buttonColumn =
                new DataGridViewButtonColumn();
            buttonColumn.Name = "Details";
            buttonColumn.HeaderText = "Ages";
            buttonColumn.Text = _ages;
            //buttonColumn.Frozen = true;
            // Use the Text property for the bbnutton text for all cells rather 
            // than using each cell's value as the text for its own button.
            buttonColumn.UseColumnTextForButtonValue = true;

            // Add the button column to the control.
            gvstock.Columns.Insert(0, buttonColumn);
        }

        public void getonthewaystock()
        {

        }

        private void bind_stock()
        {
            gvstock.Visible = true;
            Int32 _fstockid = 0;
            decimal _totalaed = decimal.Zero;
            decimal _unitaedprice = decimal.Zero;
            decimal _unitusdprice = decimal.Zero;
            string _ages = string.Empty;
            string _date = string.Empty;
            DataTable dt = new DataTable();
            DataTable updt = new DataTable();
            DataTable dtsum = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("getfabricstock");
            gvstock.DataSource = null;
            if (dt.Rows.Count > 0)
            {
                //and DATENAME(mm, garmentdeleverdate) + '/'+ DATENAME(yyyy, garmentdeleverdate)
                lbltotalpo.Text = "0";
                gvstock.DataSource = dt;
                gvstock.Columns[0].Visible = false;

                //loadPage();

                //gvstock.CellFormatting += new DataGridViewCellFormattingEventHandler(gvstock_CellFormatting);


            }
            gvstock.DataSource = dt;
            gvstock.Columns[0].Visible = false;

            //for (int i = 0; i < 14; i++)
            //{
            //    DateTime dst;

            //    string _date1 = string.Empty;

            //    //_date1 = ;
            //    //_date1 = Common.Validate_Date(_date1);

            //    //_date1 = Common.Get_Date(Convert.ToDateTime(dt.Rows[i]["Date"].ToString()));
            //    //_date1 = Common.Validate_Date(_date1);



            //    //_fstockid = Convert.ToInt32(dt.Rows[i]["StockID"].ToString());
            //    //chkages
            //    //_ages = Common.CalculateAge((Convert.ToDateTime(_date1)));
            //    //UPDATE ages

            //    //updt = bal.GETPACKINGLIST("updateages");
            //    if (dt.Rows.Count > 0)
            //    {

            //        _unitaedprice = (Convert.ToDecimal(3.675) * Convert.ToDecimal(dt.Rows[i]["priceinusd"].ToString()));
            //        _totalaed = (_unitaedprice * Convert.ToDecimal(dt.Rows[i]["QTY"].ToString()));
            //        updateprice(_unitaedprice, _totalaed, _fstockid);
            //        updateages(_ages, Convert.ToInt32(_fstockid));
            //    }


            //}
            getqty(dt);

            
            //this.btnDelete.PerformClick();
            Common.gridcolor1(gvstock);

            //this.mintPageSize = int.Parse(this.tbPageSize.Text);
            //this.mintTotalRecords = getCount();
            //this.mintPageCount = this.mintTotalRecords / this.mintPageSize;

            //// Adjust page count if the last page contains partial page.
            //if (this.mintTotalRecords % this.mintPageSize > 0)
            //    this.mintPageCount++;

            //this.mintCurrentPage = 0;

        }
        private void goFirst()
        {
            this.mintCurrentPage = 0;

            loadPage();
        }

        private void goPrevious()
        {
            if (this.mintCurrentPage == this.mintPageCount)
                this.mintCurrentPage = this.mintPageCount - 1;

            this.mintCurrentPage--;

            if (this.mintCurrentPage < 1)
                this.mintCurrentPage = 0;

            loadPage();
        }
        protected SqlConnection mcnSample;
        private void loadPage()
        {
            

            string strSql = "";
            int intSkip = 0;
            this.mcnSample = new SqlConnection("Server=SOHEL-PC\\SQLEXPRESS;Initial Catalog=thisnew;Integrated Security=True");
            intSkip = (this.mintCurrentPage * this.mintPageSize);

            // Select only the n records.
            //strSql = "SELECT TOP " + this.mintPageSize + 
            //    " * FROM tblEmp WHERE E_Id NOT IN " + 
            //    "(SELECT TOP " + intSkip + " E_Id FROM tblEmp)";

            // strSql = "select top 10 * from fabricstoredetails";

            strSql = "SELECT TOP " + this.mintPageSize +
                " * FROM fabricstoredetails WHERE fstockid NOT IN " +
                "(SELECT TOP " + intSkip + " fstockid FROM fabricstoredetails)";

            SqlCommand cmd = this.mcnSample.CreateCommand();
            cmd.CommandText = strSql;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            da.Fill(ds, "fabricstoredetails");

            // Populate Data Grid
            this.gvstock.DataSource = ds.Tables["fabricstoredetails"].DefaultView;

            // Show Status
            this.lblStatus.Text = (this.mintCurrentPage + 1).ToString() + " / " + this.mintPageCount.ToString();

            cmd.Dispose();
            da.Dispose();
            ds.Dispose();
            Common.gridcolor1(gvstock);
        }
        private void goNext()
        {
            this.mintCurrentPage++;

            if (this.mintCurrentPage > (this.mintPageCount - 1))
                this.mintCurrentPage = this.mintPageCount - 1;

            loadPage();
        }

        private void goLast()
        {
            this.mintCurrentPage = this.mintPageCount - 1;

            loadPage();
        }

        private int getCount()
        {
            int intCount = 0;
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getcount = (from x in context.fabricstoredetails
                            select x).ToList();
            if (getcount.Count() > 0)
            {
                
                intCount = getcount.Count(); ;
            }
            
            
            return intCount;
        }

        private void updateages(string ages, Int32 _fstockid)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            dt = bal.UpdateAges("updateages", _fstockid, ages);

        }

        private void updateprice(decimal _unitprice, decimal _amteffectedinaed, Int32 _fstockid)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            dt = bal.UpdatePriceAED("updateaedpricebyusd", _unitprice, _amteffectedinaed, _fstockid);

        }

        private void button2_Click(object sender, EventArgs e)
        {

            gvstock.Visible = true;
            bind_stock();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //FABRIC STOCK SEARCH 
            string _stockstatus = string.Empty;

            if (chketfwise.Checked == false)
            {
                gvstock.Visible = true;


                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                DataTable dtsum = new DataTable();
                //dt = bal.GETPACKINGLIST("getfabricstock");
                this.Text = this.Text + "     [Searching Please Wait...]";
                this.Enabled = false;
                dt = bal.Gettrimsstock1("getfabricstock");
                gvstock.DataSource = null;

                dtmain = dt;
                if (dt.Rows.Count > 0)
                {
                    if (chkdate.Checked == true)
                    {
                        dt = bal.Getpklistbydatewise("getfabricstokcdatewise", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMM/yyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMM/yyy"));
                    }
                    if (chketfno.Checked == true)
                    {
                        //DataView dv111 = new DataView();
                        //dv111 = dt.DefaultView;
                        //dv111.RowFilter = "ETFNO='" + txtetfno.Text.Trim().ToUpper() + "'";
                        //dt = dv111.ToTable();

                        try
                        {
                            dt = bal.IU_fabricdetails("mainfabricstoresearchETFNO", (txtetfno.Text.Trim()));
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    if (chklpono.Checked == true)
                    {
                        DataView dv1 = new DataView();
                        dv1 = dt.DefaultView;
                        dv1.RowFilter = "lpono= '" + txtlpono.Text.Trim().ToUpper() + "'";
                        dt = dv1.ToTable();


                    }
                    if (chkcolor.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "color='" + txtcolor.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();

                    }
                    if (chkbrandname.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "Brandname= '" + ddlbrandname.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();

                    }
                    if (chkmerch.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "merchandisername= '" + ddlmerch.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();

                    }
                    if (chkcomposition.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "COMPOSITION= '" + ddlcomposition.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();

                    }
                    if (chkcategoryname.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "categoryname= '" + ddlcategoryname.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();

                    }
                    if (chksubcateogoryname.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "subcategoryname= '" + ddlsubcategoryname.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();

                    }
                    if (chkproductname.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "productname= '" + ddlproductname.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();
                    }
                    if (chkweight.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "weight= '" + ddlweight.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();
                    }
                    if (chkyear.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "fyear= '" + ddlyear.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();
                    }
                    if (chksupplier.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "suppliername= '" + ddlsuppliername.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();
                    }
                    if (chkinvoiceno.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "invoiceno= '" + ddlinvoice.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();
                    }

                    if (dt.Rows.Count > 0)
                    {
                        this.Text = "FABRIC STOCK DETAILS";
                        this.Enabled = true;

                        if (rbtonetoone.Checked == true)
                        {
                            DataView dv11 = new DataView();
                            dv11 = dt.DefaultView;
                            dv11.RowFilter = "stockstaus= '" + rbtonetoone.Text + "'";
                            dt = dv11.ToTable();

                        }
                        else if (rbtprogrammebooking.Checked == true)
                        {
                            DataView dv11 = new DataView();
                            dv11 = dt.DefaultView;
                            dv11.RowFilter = "stockstaus= '" + rbtprogrammebooking.Text + "'";
                            dt = dv11.ToTable();

                        }
                        else if (rbtforcast.Checked == true)
                        {
                            DataView dv11 = new DataView();
                            dv11 = dt.DefaultView;
                            dv11.RowFilter = "stockstaus= '" + rbtforcast.Text + "'";
                            dt = dv11.ToTable();

                        }
                        else if (rbtfree.Checked == true)
                        {
                            DataView dv11 = new DataView();
                            dv11 = dt.DefaultView;
                            dv11.RowFilter = "stockstaus= '" + "FREE STOCK" + "'";
                            dt = dv11.ToTable();

                        }
                        lbltotalpo.Text = "0";
                        gvstock.DataSource = dt;
                        gvstock.Columns[0].Visible = false;
                        //dtsum = bal.GETPACKINGLIST("gettotalstock");
                        if (dtsum.Rows.Count > 0)
                        {
                            lbltotalpo.Text = dtsum.Rows[0][0].ToString(); //gettotalstock
                        }
                        //CreateUnboundButtonColumn();
                        //gvstock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                        //gvstock.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                        //gvstock.AllowUserToOrderColumns = true;

                        getqty(dt);
                        Common.gridcolor1(gvstock);
                    }
                    else
                    {
                        this.Text = "FABRIC STOCK DETAILS";
                        this.Enabled = true;

                        MessageBox.Show("Match Data Not Found !", "information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                }

                else
                {
                    this.Text = "FABRIC STOCK DETAILS";
                    this.Enabled = true;

                    MessageBox.Show("Match Data Not Found !", "information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
            else if (chketfwise.Checked == true)
            {
                gvstock.Visible = true;

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                DataTable dtsum = new DataTable();
                //dt = bal.GETPACKINGLIST("getfabricstock");
                //dt = bal.Gettrimsstock1("getfabricstock");
                dt = bal.Getonthewaystock("GETONETHEWAYSTOCKDETAILS1");
                gvstock.Visible = false;
                this.Text = this.Text + "     [Searching Please Wait...]";
                this.Enabled = false;

                if (dt.Rows.Count > 0)
                {

                    if (chketfno.Checked == true)
                    {
                        //"tblSpotID='" + rdrSpots["tblSpotID"].ToString() + "'";  
                        //DataView dv111 = new DataView();
                        //dv111 = dt.DefaultView;
                        //dv111.RowFilter = "ETFNO='" + txtetfno.Text.Trim().ToUpper() + "'";
                        //dt = dv111.ToTable();

                        dt = bal.IU_fabricdetails("mainfabricstoresearchETFNO", (txtetfno.Text.Trim()));

                    }
                    if (chklpono.Checked == true)
                    {
                        DataView dv1 = new DataView();
                        dv1 = dt.DefaultView;
                        dv1.RowFilter = "lpono= '" + txtlpono.Text.Trim().ToUpper() + "'";
                        dt = dv1.ToTable();


                    }
                    if (chkcolor.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "color='" + txtcolor.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();
                    }
                    if (chkbrandname.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "Brandname= '" + ddlbrandname.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();

                    }
                    if (chkmerch.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "merchandisername= '" + ddlmerch.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();

                    }
                    if (chkcomposition.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "COMPOSITION= '" + ddlcomposition.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();

                    }
                    if (dt.Rows.Count > 0)
                    {
                        this.Text = "FABRIC STOCK DETAILS";
                        this.Enabled = true;

                        lbltotalpo.Text = "0";
                        //gvonthewaystock.DataSource = dt;
                        //gvonthewaystock.Columns[0].Visible = false;
                        //dtsum = bal.GETPACKINGLIST("gettotalstock");
                        //if (dtsum.Rows.Count > 0)
                        //{
                        //    lbltotalpo.Text = dtsum.Rows[0][0].ToString(); //gettotalstock
                        //}
                        //CreateUnboundButtonColumn();
                        //getqty(dt);
                    }
                    else
                    {
                        this.Text = "FABRIC STOCK DETAILS";
                        this.Enabled = true;

                        MessageBox.Show("Match Data Not Found !", "information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bind_stock();
            clear();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dptfrom.Enabled = true;
                dptto.Enabled = true;
                dptfrom.Focus();
            }
            else if (chkdate.Checked == false)
            {
                dptfrom.Enabled = false;
                dptto.Enabled = false;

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
                txtlpono.Enabled = false; txtlpono.Text = "";
            }
        }

        private void chketfno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketfno.Checked == true)
            {

                txtetfno.Enabled = true;
                txtetfno.Focus();
            }
            else if (chketfno.Checked == false)
            {
                txtetfno.Enabled = false; txtetfno.Text = "";
            }
        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcolor.Checked == true)
            {

                txtcolor.Enabled = true; txtcolor.Focus();
            }
            else if (chkcolor.Checked == false)
            {
                txtcolor.Enabled = false; txtcolor.Text = "";
            }
        }

        private void chkbrandname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbrandname.Checked == true)
            {

                ddlbrandname.Enabled = true; ddlbrandname.Focus();
            }
            else if (chkbrandname.Checked == false)
            {
                ddlbrandname.Enabled = false; ddlbrandname.SelectedIndex = 0;
            }
        }

        private void chkmerch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmerch.Checked == true)
            {

                ddlmerch.Enabled = true; ddlmerch.Focus();
            }
            else if (chkmerch.Checked == false)
            {
                ddlmerch.Enabled = false; ddlmerch.SelectedIndex = 0;
            }

        }

        private void chkcomposition_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcomposition.Checked == true)
            {

                ddlcomposition.Enabled = true; ddlcomposition.Focus();
            }
            else if (chkcomposition.Checked == false)
            {
                ddlcomposition.Enabled = false; ddlcomposition.SelectedIndex = 0;
            }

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
            //CreateUnboundButtonColumn(_ages);
            decimal _totalaedamt = decimal.Zero;
            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                if (dt1.Rows[i]["amteffectedinaed"].ToString() == "")
                {
                    _totalaedamt = decimal.Zero;
                    lbltotalpo.Text = Convert.ToString(Convert.ToDecimal(lbltotalpo.Text) + Convert.ToDecimal(dt1.Rows[i]["QTY"].ToString()));
                    //lbltotalqtyinword.Text = Convert.ToString(Convert.ToDecimal(lbltotalqtyinword.Text) + Convert.ToDecimal(dt1.Rows[i]["QTY"].ToString()));
                    lbltotalamt.Text = Convert.ToString(Convert.ToDecimal(lbltotalamt.Text) + Convert.ToDecimal(_totalaedamt));

                }
                else
                {
                    lbltotalpo.Text = Convert.ToString(Convert.ToDecimal(lbltotalpo.Text) + Convert.ToDecimal(dt1.Rows[i]["QTY"].ToString()));
                    //lbltotalqtyinword.Text = Convert.ToString(Convert.ToDecimal(lbltotalqtyinword.Text) + Convert.ToDecimal(dt1.Rows[i]["QTY"].ToString()));
                    lbltotalamt.Text = Convert.ToString(Convert.ToDecimal(lbltotalamt.Text) + Convert.ToDecimal(dt1.Rows[i]["amteffectedinaed"].ToString()));
                }
            }

            lbltotalqtyinword.Text = rs.changeNumericToWords(Convert.ToDouble(lbltotalpo.Text)).ToUpper();
            lblttamtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(lbltotalamt.Text)).ToUpper();

        }
        private void gvstock_DataSourceChanged(object sender, EventArgs e)
        {
            //int sum = 0;

            //for (int i = 0; i < gvstock.Rows.Count - 1; i++)
            //{

            //    if (gvstock[1, i].Value != DBNull.Value)
            //        sum += (int)gvstock[1, i].Value;
            //}
            //gvstock[1, gvstock.Rows.Count - 1].Value = sum;
        }

        private void txtetfno_LostFocus(object sender, EventArgs e)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            dt = bal.GETPACKINGLIST("getfabricstock");
            if (dt.Rows.Count > 0)
            {
                if (chketfno.Checked == true)
                {
                    DataView dv111 = new DataView();
                    dv111 = dt.DefaultView;
                    dv111.RowFilter = "ETFNO= '" + txtetfno.Text.Trim().ToUpper() + "'";
                    dt = dv111.ToTable();

                }
                if (dt.Rows.Count > 0)
                {
                    lbltotalpo.Text = "0";
                    gvstock.DataSource = dt;
                    gvstock.Columns[0].Visible = false;
                    //dtsum = bal.GETPACKINGLIST("gettotalstock");
                    if (dtsum.Rows.Count > 0)
                    {
                        lbltotalpo.Text = dtsum.Rows[0][0].ToString(); //gettotalstock
                    }
                    //CreateUnboundButtonColumn();
                }
                getqty(dt);
            }
        }

        private void ddlbrandname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlmerch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlcomposition_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlmerch_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void ddlcomposition_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void ddlbrandname_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        public void getexcell()
        {
            //// creating Excel Application
            Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();


            //// creating new WorkBook within Excel application
            Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);


            //// creating new Excelsheet in workbook
            Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

            //// see the excel sheet behind the program
            app.Visible = true;

            //// get the reference of first sheet. By default its name is Sheet1.
            //// store its reference to worksheet

            //worksheet = workbook.Sheets["Sheet1"];
            //worksheet = workbook.ActiveSheet;


            //// changing the name of active sheet
            worksheet.Name = "Exported from gridview";



            //// storing header part in Excel
            for (int i = 1; i < gvstock.Columns.Count + 1; i++)
            {
                worksheet.Cells[1, i] = gvstock.Columns[i - 1].HeaderText;

            }



            //// storing Each row and column value to excel sheet
            for (int i = 0; i < gvstock.Rows.Count - 1; i++)
            {
                for (int j = 0; j < gvstock.Columns.Count; j++)
                {
                    worksheet.Cells[i + 2, j + 1] = gvstock.Rows[i].Cells[j].Value.ToString();
                }
            }


            //// save the application
            ////workbook.SaveAs("c:\\output.xls", Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

            //// Exit from the application
            app.Quit();
            MessageBox.Show("excel file generated, plz find path [c:\\output.xls] ", "EXPORT TO EXCELL", MessageBoxButtons.OK, MessageBoxIcon.Information);



            //Excel.Application xlApp;
            //Excel.Workbook xlWorkBook;
            //Excel.Worksheet xlWorkSheet;
            //object misValue = System.Reflection.Missing.Value;

            //xlApp = new Excel.ApplicationClass();
            //xlWorkBook = xlApp.Workbooks.Add(misValue);
            //xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
            //int i = 0;
            //int j = 0;

            //for (i = 0; i <= gvstock.RowCount - 1; i++)
            //{
            //    for (j = 0; j <= gvstock.ColumnCount - 1; j++)
            //    {
            //        DataGridViewCell cell = gvstock[j, i];
            //        xlWorkSheet.Cells[i + 1, j + 1] = cell.Value;
            //    }
            //}

            //xlWorkBook.SaveAs("csharp.net-informations.xls", Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
            //xlWorkBook.Close(true, misValue, misValue);
            //xlApp.Quit();

            //releaseObject(xlWorkSheet);
            //releaseObject(xlWorkBook);
            //releaseObject(xlApp);

            //MessageBox.Show("Excel file created , you can find the file c:\\csharp.net-informations.xls");

        }
        private void releaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                MessageBox.Show("Exception Occured while releasing object " + ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }
        public void getdateonoutlookexpress()
        {
            Microsoft.Office.Interop.Outlook.Application outlookApp = new Microsoft.Office.Interop.Outlook.Application();
            Microsoft.Office.Interop.Outlook.MailItem mailItem = (Microsoft.Office.Interop.Outlook.MailItem)
            outlookApp.CreateItem(Microsoft.Office.Interop.Outlook.OlItemType.olMailItem);

            try
            {

                for (int i = 0; i < gvstock.Rows.Count; i++)
                {
                    if (gvstock.Rows[i].Cells[25].Value.ToString().Contains("1"))
                    {
                        //DataGridViewCell cell = gvstock[j, i];
                        mailItem.To = "test@test.com";
                    }
                }

                //mailItem.To = string.Join(";", c1.Union(c2).Union(c3).Union(c4).ToArray());  

            }
            catch (Exception eX)
            {
                throw new Exception("cDocument: Error occurred trying to Create an Outlook Email"
                                    + Environment.NewLine + eX.Message);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            //getdateonoutlookexpress();
            //getexcell();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(gvstock, sfd.FileName);
            }
            MessageBox.Show("Data Exported");


        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvstock.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvstock.Rows.Count - 1; i++)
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

        private void btnontheway_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            ////get print priview
            ////print TRIMS PURCHASE ORDER List


            try
            {
                if (DialogResult.Yes == MessageBox.Show("DO You Want to Print this stock record?", "Edit Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    System.Data.DataTable dtreport = new System.Data.DataTable();
                    BAL_booking bal = new BAL_booking();
                    dtreport = dtmain;
                    if (dtreport.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report("fabricstockdetails", "", dtreport, "P");
                        r.Show();
                    }
                    else
                    {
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



        private void gvstock_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void gvstock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvstock_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {


            //if ((e.ColumnIndex == 25) && e.RowIndex >= 0)
            //{


            //    if (!String.IsNullOrEmpty(e.Value.ToString()))
            //    {
            //        Color bc = Color.White;
            //        Color fc = Color.Black;
            //        if (e.Value.ToString().ToUpper() == "YES")
            //        {
            //            bc = Color.Red;
            //            fc = Color.White;
            //        }
            //        if (bc != Color.White && fc != Color.Black)
            //        {
            //            for (int i = 0; i < gvstock.ColumnCount; i++)
            //            {
            //                gvstock.Rows[e.RowIndex].Cells[i].Style.BackColor = bc;
            //                gvstock.Rows[e.RowIndex].Cells[i].Style.ForeColor = fc;
            //            }
            //            e.CellStyle.SelectionBackColor = bc;
            //            e.CellStyle.SelectionForeColor = fc;
            //        }
            //    }
            //    else if (String.IsNullOrEmpty(e.Value.ToString()))
            //    {
            //        //getCustomerStatus(datagridSearchData.Rows[e.RowIndex].Cells);
            //        bind_stock();
            //    }
            //}
        }

        private void gvstock_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //if (gvstock.Rows[e.RowIndex].Cells[25].Value != null && !string.IsNullOrEmpty(gvstock.Rows[e.RowIndex].Cells[25].Value.ToString()))
            //{
            //    if (gvstock.Rows[e.RowIndex].Cells[25].Value.ToString().Trim() == "YES")
            //        gvstock.Rows[e.RowIndex].DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.Cyan, ForeColor = Color.DarkBlue };
            //}
            //else
            //{
            //    gvstock.Rows[e.RowIndex].Cells[3].Style = gvstock.DefaultCellStyle;
            //}
        }

        private void gvstock_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            //string value = gvstock.Rows[e.RowIndex].Cells["ETFNO"].Value.ToString();
            //if (value != "")
            //{
            //    fabricstore.fabriconthewaydetails f = new garment_erp2.fabricstore.fabriconthewaydetails();
            //    f._etfno = value.ToUpper();
            //    f.Show();
            //    //bomdetails b = new bomdetails();
            //    //b._bookitemid = value.ToString();
            //    //b.Show();
            //    //MessageBox.Show(value);
            //}
        }

        private void btnontheway_Click_1(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.Getonthewaystock("GETONETHEWAYSTOCKDETAILS1");
            gvstock.Visible = false;
            if (dt.Rows.Count > 0)
            {
                chketfwise.Checked = false;
                //gvonthewaystock.Visible = true;
                //gvonthewaystock.DataSource = dt;
                //getqty(dt);

            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chketfwise_CheckedChanged(object sender, EventArgs e)
        {
            if (chketfwise.Checked == true)
            {
                lbltotalamt.Visible = false;
                lbltotalpo.Visible = false;
                lbltotalqtyinword.Visible = false;
                lblttamtinword.Visible = false;
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = bal.Getonthewaystock("GETONETHEWAYSTOCKDETAILS1");
                //dt = bal.Getonthewaystock("fabricwisetotalqty");
                gvstock.Visible = false;
                if (dt.Rows.Count > 0)
                {
                    //gvonthewaystock.Visible = true;

                    //gvonthewaystock.DataSource = dt;

                    //getqty(dt);


                    //gvonthewaystock.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                    //gvonthewaystock.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


                    //gvonthewaystock.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    //gvonthewaystock.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                    //gvonthewaystock.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                    this.btnDelete.PerformClick();
                    SetBorderAndGridlineStyles();
                }

            }
            else if (chketfwise.Checked == false)
            {
                lbltotalamt.Visible = true;
                lbltotalpo.Visible = true;
                lbltotalqtyinword.Visible = true;
                lblttamtinword.Visible = true;
                this.btnDelete.PerformClick();
            }
        }

        private void gvonthewaystock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //string PinInGrid = gvonthewaystock.Rows[e.RowIndex].Cells["COLOR"].Value.ToString();
            ////string PinInGrid = gvonthewaystock.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
            //if (PinInGrid != "" || PinInGrid != "")
            //{
            //    fabric.etfwisehistry f = new etfwisehistry();
            //    f._etfno = PinInGrid.ToString();
            //    f._COLOR = PinInGrid.ToString();
            //    f.Show();
            //}

        }

        private void gvonthewaystock_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //string PinInGrid = gvonthewaystock.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
            //string value = gvonthewaystock.Rows[e.RowIndex].Cells["COLOR"].Value.ToString();
            ////string PinInGrid = gvonthewaystock.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
            //if (PinInGrid != "" || value != "")
            //{
            //    fabric.etfwisehistry f = new etfwisehistry();
            //    f._etfno = PinInGrid.ToString();
            //    f._COLOR = value.ToString();
            //    f.Show();
            //}
            ////MessageBox.Show(PinInGrid + "BOOKING NUMBER SELECTED");

        }

        private void gvonthewaystock_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //if (gvonthewaystock.Rows[e.RowIndex].Cells["isontheway"].Value != null && !string.IsNullOrEmpty(gvstock.Rows[e.RowIndex].Cells["isontheway"].Value.ToString()))
            //{
            //    if (gvonthewaystock.Rows[e.RowIndex].Cells["isontheway"].Value.ToString().Trim() == "YES")
            //        gvonthewaystock.Rows[e.RowIndex].DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.Cyan, ForeColor = Color.DarkBlue };
            //}
            //else
            //{
            //    gvonthewaystock.Rows[e.RowIndex].Cells[3].Style = gvstock.DefaultCellStyle;
            //}
        }

        private void txtlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                this.btnDelete.PerformClick();
            }
        }
        private void SetBorderAndGridlineStyles()
        {
            this.gvstock.GridColor = Color.Black;
            this.gvstock.BorderStyle = BorderStyle.FixedSingle;
            this.gvstock.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvstock.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvstock.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }
        private void txtetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                this.btnDelete.PerformClick();
            }
        }

        private void txtcolor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                this.btnDelete.PerformClick();
            }
        }

        private void ddlbrandname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                this.btnDelete.PerformClick();
            }
        }

        private void fabricstock_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        private void txtlpono_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDelete.PerformClick();
            }
        }

        private void txtetfno_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDelete.PerformClick();
            }
        }

        private void txtcolor_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDelete.PerformClick();
            }
        }

        private void chkweave_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkweave.Checked == true)
            //{
            //    ddlstatus.Enabled = true; ddlstatus.Focus();
            //}
            //else if (chkweave.Checked == false)
            //{
            //    ddlstatus.Enabled = false;
            //}
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            btnDelete.PerformClick();
        }

        private void rbtonetoone_CheckedChanged(object sender, EventArgs e)
        {
            btnDelete.PerformClick();
        }

        private void rbtforcast_CheckedChanged(object sender, EventArgs e)
        {
            btnDelete.PerformClick();
        }

        private void rbtfree_CheckedChanged(object sender, EventArgs e)
        {
            btnDelete.PerformClick();
        }

        private void rbtall_CheckedChanged(object sender, EventArgs e)
        {
            btnDelete.PerformClick();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chkcategoryname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcategoryname.Checked == true)
            {

                ddlcategoryname.Enabled = true; ddlcategoryname.Focus();
            }
            else if (chkcategoryname.Checked == false)
            {
                ddlcategoryname.Enabled = false; ddlcategoryname.SelectedIndex = 0;
            }
        }

        private void chksubcateogoryname_CheckedChanged(object sender, EventArgs e)
        {
            if (chksubcateogoryname.Checked == true)
            {

                ddlsubcategoryname.Enabled = true; ddlsubcategoryname.Focus();
            }
            else if (chksubcateogoryname.Checked == false)
            {
                ddlsubcategoryname.Enabled = false; ddlsubcategoryname.SelectedIndex = 0;
            }
        }

        private void chkproductname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkproductname.Checked == true)
            {
                ddlproductname.Enabled = true; ddlproductname.Focus();
            }
            else if (chkproductname.Checked == false)
            {
                ddlproductname.Enabled = false; ddlproductname.SelectedIndex = 0;
            }
        }

        private void chkweight_CheckedChanged(object sender, EventArgs e)
        {
            if (chkweight.Checked == true)
            {
                ddlweight.Enabled = true; ddlweight.Focus();
            }
            else if (chkweight.Checked == false)
            {
                ddlweight.Enabled = false; ddlweight.SelectedIndex = 0;
            }
        }

        private void ddlcategoryname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnDelete.PerformClick();
            }
        }

        private void ddlsubcategoryname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnDelete.PerformClick();
            }
        }

        private void ddlproductname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnDelete.PerformClick();
            }
        }

        private void ddlweight_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnDelete.PerformClick();
            }
        }

        private void chkyear_CheckedChanged(object sender, EventArgs e)
        {
            if (chkyear.Checked == true)
            {
                ddlyear.Enabled = true; ddlyear.Focus();
            }
            else if (chkyear.Checked == false)
            {
                ddlyear.Enabled = false; ddlyear.SelectedIndex = 0;
            }
        }

        private void chksupplier_CheckedChanged(object sender, EventArgs e)
        {
            if (chksupplier.Checked == true)
            {

                ddlsuppliername.Enabled = true;
                ddlsuppliername.Focus();
            }
            else if (chksupplier.Checked == false)
            {
                ddlsuppliername.Enabled = false; ddlsuppliername.Text = "";
            }
        }

        private void chkinvoiceno_CheckedChanged(object sender, EventArgs e)
        {
            if (chkinvoiceno.Checked == true)
            {
                ddlinvoice.Enabled = true;
                ddlinvoice.Focus();
            }
            else if (chkinvoiceno.Checked == false)
            {
                ddlinvoice.Enabled = false; ddlinvoice.Text = "";
            }
        }

        private void txtetfno_Enter(object sender, EventArgs e)
        {
            //txtetfno.BackColor = Color.Cyan;
            //txtetfno.ForeColor = Color.Red;



        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            this.goNext();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            this.goPrevious(); 
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            this.goLast();
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            this.goLast();
        }
       

    }
}
