using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;

namespace garment_erp2.fabricstore
{
    public partial class fabricissueddetails : Form
    {
        DataTable dtmain = new DataTable();
        DataTable dtmain_rollback = new DataTable();
        DataTable dtmain_rollback1 = new DataTable();
        decimal _receivedqty = decimal.Zero;
        decimal _receivedqty_bom = decimal.Zero;
        decimal _rollbackqty11 = decimal.Zero;
        Int32 _bomitemid = 0;

        decimal _physicalqty = decimal.Zero;
        decimal _balanceqty = decimal.Zero;
        decimal _rollbackqty1 = decimal.Zero;
        decimal _rollbackqty2 = decimal.Zero;

        public fabricissueddetails()
        {
            InitializeComponent();
        }

        private void gvfabricissuetoeurosection_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //tlblSelectedCellsTotal.Text = "0";
            //decimal Total = 0;

            //for (int i = 0; i < gvfabricissuetoeurosection.Rows.Count; i++)
            //{
            //    if (Convert.ToBoolean(gvfabricissuetoeurosection.Rows[i].Cells[0].Value) == true)
            //    {
            //        Total += Convert.ToDecimal(gvfabricissuetoeurosection.Rows[i].Cells["receivedqty"].Value);
            //    }
            //}
            //tlblSelectedCellsTotal.Text = Total.ToString();
        }
        private void btnsearch_Click(object sender, EventArgs e)
        {
            _receivedqty = decimal.Zero;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvpklist.DataSource = null;
            gvpklist.Rows.Clear();
            _physicalqty = decimal.Zero;
            LBLBALANCEQTY.Text = "0";
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;

            dt = bal.Getpklist("getpklist");

            if (dt.Rows.Count > 0)
            {
                //this.Text = this.Text + "     [Searching Please Wait...]";

                if (chklpono.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dt.DefaultView;
                    dv1.RowFilter = "lpono= '" + txtlpono.Text.Trim().ToUpper() + "'";
                    dt = dv1.ToTable();
                }
                if (chketfno.Checked == true)
                {
                    DataView dv111 = new DataView();
                    dv111 = dt.DefaultView;
                    dv111.RowFilter = "ETFNO= '" + txtetfno.Text.Trim().ToUpper() + "'";
                    dt = dv111.ToTable();
                }
                if (chkcolor.Checked == true)
                {
                    DataView dv1111 = new DataView();
                    dv1111 = dt.DefaultView;
                    dv1111.RowFilter = "COLOR= '" + TXTCOLOR_CUTTING.Text.Trim().ToUpper() + "'";
                    dt = dv1111.ToTable();
                }


                if (dt.Rows.Count > 0)
                {
                    for (int k = 0; k < dt.Rows.Count; k++)
                    {
                        _physicalqty += Convert.ToDecimal(dt.Rows[k]["receivedqty"].ToString());
                    }
                    LBLPHYSICALQTY.Text = _physicalqty.ToString();
                    gvpklist.DataSource = dt;

                    this.Text = "FABRIC ISSUED VOUCHER";
                    this.Enabled = true;

                }
                else
                {
                    this.Text = "FABRIC ISSUED VOUCHER";
                    this.Enabled = true;

                    MessageBox.Show("MATCHED DATA NOT FOUND!");
                }
            }

        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            _receivedqty = 0;

            txtetfno.Text = ""; txtlpono.Text = ""; gvfabricissuetoeurosection.DataSource = null;
        }

        private void gvfabricissuetoeurosection_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TXTPONO_TextChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getcolorwiseqty1("getfabricbombypono", TXTPONO.Text);

            if (dt.Rows.Count > 0 && dt != null)
            {
                gvfabbom.DataSource = dt;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;


            dt = bal.getcolorwiseqty1("getfabricbombypono", TXTPONO.Text);

            if (dt.Rows.Count > 0 && dt != null)
            {
                gvfabbom.DataSource = dt;
                Common.gridcolor1(gvfabbom);
            }
        }

        private void gvfabbom_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            try
            {
                if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO ISSUED FABRIC ?", "BOM Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    int i = 0;
                    foreach (DataGridViewRow dr in gvfabbom.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                        }
                    }
                    if (i > 1)
                    {
                        if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                            foreach (DataGridViewRow dr in gvfabbom.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    dr.Cells[0].Value = null;
                                }
                            }
                    }
                    else
                    {

                        foreach (DataGridViewRow dr1 in gvfabbom.Rows)
                        {
                            if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                            {
                                _bomitemid = 0;

                                var getdetailsbyid = (from x in context.createbomdetails
                                                      where x.bomitemid == Convert.ToInt32(dr1.Cells["BOMITEMID"].Value.ToString())
                                                      select new
                                                      {
                                                          x.lpono,
                                                          x.etfno,
                                                          x.totalqty,
                                                          x.reserveqty,
                                                          x.color,
                                                      }).ToList();
                                if (getdetailsbyid.Count() > 0)
                                {
                                    _bomitemid = Convert.ToInt32(dr1.Cells["BOMITEMID"].Value.ToString());
                                    lblbomitemid.Text = dr1.Cells["BOMITEMID"].Value.ToString().Trim();

                                    decimal _GETFINALQTY = decimal.Zero;

                                    _GETFINALQTY = Convert.ToDecimal(getdetailsbyid[0].reserveqty) + Convert.ToDecimal(getdetailsbyid[0].totalqty);

                                    _GETFINALQTY = _GETFINALQTY * Convert.ToDecimal(1.05);
                                    LBLACTUALQTY.Text = _GETFINALQTY.ToString();


                                    txtlpono_bom.Text = getdetailsbyid[0].lpono;
                                    txtetfno_bom.Text = getdetailsbyid[0].etfno;
                                    txtcolor_bom.Text = getdetailsbyid[0].color;

                                    DataTable dt = new DataTable();
                                    BAL_booking bal = new BAL_booking();
                                    dt = null;
                                    dt = bal.getfabricbombylponoandcolorandetfno("getpklistbylponoandcolorandetfno", txtetfno_bom.Text, txtcolor_bom.Text, txtlpono_bom.Text);

                                    if (dt.Rows.Count > 0)
                                    {
                                        for (int k = 0; k < dt.Rows.Count; k++)
                                        {
                                            _physicalqty += Convert.ToDecimal(dt.Rows[k]["receivedqty"].ToString());
                                        }
                                        LBLPHYSICALQTY_bom.Text = _physicalqty.ToString();

                                        gvbomissued.DataSource = dt;
                                    }
                                }
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
            //lbltotalqty.Text = Total.ToString();
        }

        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvfabbom.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            //issued item selected into po issued table
            Int32 _pkld = 0;
            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            string _invoicenam = string.Empty;
            decimal _TOTALISSUEDQTY = decimal.Zero;
            decimal _conversionvalue = decimal.Zero;
            decimal _unitprice = decimal.Zero;
            try
            {
                if (Validation_POISSUED().Equals(true))
                {
                    if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO ISSUED FABRIC ?", "STOCK RECORD?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {
                        int i = 0;
                        foreach (DataGridViewRow dr in gvpklist.Rows)
                        {
                            if (dr.Cells[0].Value != null)
                            {
                                i = i + 1;
                            }
                        }
                        foreach (DataGridViewRow dr1 in gvpklist.Rows)
                        {
                            if ((Convert.ToBoolean(dr1.Cells[0].Value)) == true)
                            {
                                _pkld = Convert.ToInt32(dr1.Cells["pklistuploadid"].Value);
                                dt = bal.Getsubcategorynamebyid("selectepklistbyid", _pkld);

                                _invoicenam = dt.Rows[0]["invoiceno"].ToString();

                                if (dt.Rows.Count > 0)
                                {
                                    _conversionvalue = Common.Get_currencyconversion("USD");
                                    if (dt.Rows[0]["unitprice"].ToString() != "")
                                    {
                                        _conversionvalue = _conversionvalue * Convert.ToDecimal(dt.Rows[0]["unitprice"].ToString());
                                        _unitprice = Convert.ToDecimal(dt.Rows[0]["unitprice"].ToString());
                                    }
                                    else
                                    {
                                        _conversionvalue = _conversionvalue * Convert.ToDecimal(0);
                                        _unitprice = 0;
                                    }

                                    App_Code.poissueddetail p = new garment_erp2.App_Code.poissueddetail()
                                    {
                                        brandname = "",
                                        factoryname = Common.Factoryname,
                                        isactive = true,
                                        pono = 0,
                                        issueddate = DateTime.Now.ToString("MM/dd/yyyy"),
                                        issuedqty = Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString()),
                                        issuedroll = Convert.ToInt32(dt.Rows[0]["rollno"].ToString()),
                                        regid = Common.UserID,
                                        username = Common.Username1,
                                        unitqty = dt.Rows[0]["uniteqty"].ToString(), //getdetails[0].uniteqty,
                                        unitpriceused = _unitprice,

                                        totalusd = (Convert.ToDecimal(_unitprice) * Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString()))),
                                        //unitpriceaed = _conversionvalue,
                                        //totalaed = (Convert.ToDecimal(_conversionvalue) * Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString())),
                                        codex = dt.Rows[0]["codex"].ToString(), //getdetails[0].codex,
                                        color = dt.Rows[0]["color"].ToString(), //getdetails[0].color.ToUpper(),
                                        etfno = Convert.ToInt32(dt.Rows[0]["etfno"].ToString()),
                                    };
                                    context.poissueddetails.InsertOnSubmit(p);
                                    context.SubmitChanges();

                                    bal.update_true("updaterollno_true", _pkld);

                                    _TOTALISSUEDQTY = _TOTALISSUEDQTY + Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString());

                                    var getstock = (from x in context.fabricstoredetails
                                                    where ((x.etfno == dt.Rows[0]["ETFNO"].ToString()) && (x.color == dt.Rows[0]["color"].ToString()) && (x.lpono == Convert.ToInt32(dt.Rows[0]["lpono"].ToString())) && x.invoiceno == _invoicenam.Trim())
                                                    select x).ToList();

                                    if (getstock.Count() > 0)
                                    {
                                        p.totalusd = getstock[0].unitpriceusd;
                                        p.totalaed = Convert.ToDecimal(3.675) * getstock[0].unitpriceusd;

                                        foreach (fabricstoredetail f in getstock)
                                        {


                                            f.noofrolls = f.noofrolls - 1;
                                            f.amteffectedinusd = f.amteffectedinusd - p.totalusd;
                                            f.qty = f.qty - Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString());
                                            f.amteffectedinaed = f.amteffectedinaed - p.totalaed;

                                            if (f.qty <= 0) { f.qty = 0; f.amteffectedinaed = 0; f.amteffectedinusd = 0; f.noofrolls = 0; }

                                            context.SubmitChanges();
                                        }


                                        var getdetailsbygrvno = (from x in context.packinglistuploadeddetails
                                                                 where x.pklistuploadid == _pkld
                                                                 select x).ToList();
                                        if (getdetailsbygrvno.Count() > 0)
                                        {
                                            for (int k = 0; k < getdetailsbygrvno.Count(); k++)
                                            {
                                                var updateavaileblestock = (from x in context.fabricitemavailablestocklists
                                                                            where (x.etfno == getdetailsbygrvno[k].etfno) && (x.color == getdetailsbygrvno[k].color)
                                                                            select x).ToList();
                                                if (updateavaileblestock.Count() > 0)
                                                {

                                                    foreach (fabricitemavailablestocklist f in updateavaileblestock)
                                                    {


                                                        f.reserveqty = f.reserveqty - Convert.ToDecimal(getdetailsbygrvno[0].receivedqty);
                                                        f.physicalqty = f.physicalqty - Convert.ToDecimal(getdetailsbygrvno[0].receivedqty);

                                                        if (f.reserveqty <= 0) { f.reserveqty = decimal.Zero; }

                                                        context.SubmitChanges();
                                                    }
                                                }
                                            }
                                        }

                                    }
                                }
                            }


                        }

                        Manage_HistryReport(txtetfno.Text, TXTCOLOR_CUTTING.Text, Convert.ToDecimal(_TOTALISSUEDQTY), txtpoissued.Text.Trim(), "EURO");
                        Manage_HistryReport_TEMP(txtlpono.Text, txtetfno.Text, TXTCOLOR_CUTTING.Text, Convert.ToDecimal(_TOTALISSUEDQTY), txtpoissued.Text.Trim(), "EURO");

                        MessageBox.Show("DATA ENTERED SUCCESSFULLY");
                        this.btnsearch.PerformClick();
                        bind_poissueddetails();

                    }

                }


            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }




        }


        public void Manage_HistryReport_BACK(string etfno, string color, decimal _issuedqty, string _pono, string _FCYNAME)
        {
            BAL_booking bal = new BAL_booking();
            App_Code.erpdbDataContext context = new erpdbDataContext();
            DataTable chkdtetfhis = new DataTable();
            chkdtetfhis = bal.getbomdetailsbybookandpowise("CHKgetetfhistrydetails_new", etfno.Trim(), color.Trim());
            if (chkdtetfhis.Rows.Count > 0)
            {
                try
                {
                    App_Code.fabricetfhistryreport fm = new fabricetfhistryreport()
                    {

                        inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),
                        color = color,
                        etfno = etfno,
                        factoryname = _FCYNAME,
                        inhouseqty = Convert.ToDecimal(_issuedqty),
                        pono = "ROLL BACK FROM " + _FCYNAME,
                        regid = Common.UserID,
                        balanceqty = Convert.ToDecimal(chkdtetfhis.Rows[0]["balanceqty"].ToString()) + Convert.ToDecimal(_issuedqty),
                        totalrolls = Convert.ToInt32(chkdtetfhis.Rows[0]["totalrolls"].ToString()) + Convert.ToInt32(1),

                    };
                    context.fabricetfhistryreports.InsertOnSubmit(fm);
                    context.SubmitChanges();
                }
                catch (Exception e1)
                {
                    MessageBox.Show(e1.Message);
                }
            }
        }
        public void Manage_HistryReport_TEMP_ROLLBACK1(string lpono, string etfno, string color, decimal _issuedqty, string _pono, string _FCYNAME)
        {
            if (checkBox4.Checked == true) { _FCYNAME = txtbomtowhomfacy.Text.Trim().ToUpper(); }
            //txtbomtowhomfacy
            App_Code.erpdbDataContext context = new erpdbDataContext();
            temp_fabricetfhistryreport TEMP = new temp_fabricetfhistryreport()
            {
                inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),
                color = color.Trim().ToString(),
                etfno = etfno.Trim().ToString(),
                factoryname = Common.Factoryname,
                inhouseqty = _issuedqty.ToString(),
                pono = _pono + "ROLL BACK",
                lpono = txtlpono_bom.Text.Trim(),
                regid = Common.UserID,
                creaditfactoryname = Common.Factoryname,

            };
            context.temp_fabricetfhistryreports.InsertOnSubmit(TEMP);
            context.SubmitChanges();
        }
        public void Manage_HistryReport_TEMP_ROLLBACK(string lpono, string etfno, string color, decimal _issuedqty, string _pono, string _FCYNAME)
        {
            if (checkBox4.Checked == true) { _FCYNAME = txtbomtowhomfacy.Text.Trim().ToUpper(); }
            //txtbomtowhomfacy
            App_Code.erpdbDataContext context = new erpdbDataContext();
            temp_fabricetfhistryreport TEMP = new temp_fabricetfhistryreport()
            {
                inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),
                color = color.Trim().ToString(),
                etfno = etfno.Trim().ToString(),
                factoryname = _FCYNAME,
                inhouseqty = _issuedqty.ToString(),
                pono = _pono + "ROLL BACK",
                lpono = txtlpono_bom.Text.Trim(),
                regid = Common.UserID,
                creaditfactoryname = Common.Factoryname,

            };
            context.temp_fabricetfhistryreports.InsertOnSubmit(TEMP);
            context.SubmitChanges();
        }
        public void Manage_HistryReport_TEMP_NEW(string lpono, string etfno, string color, decimal _issuedqty, string _pono, string _FCYNAME)
        {
            if (checkBox4.Checked == true) { _FCYNAME = txtbomtowhomfacy.Text.Trim().ToUpper(); }
            //txtbomtowhomfacy
            App_Code.erpdbDataContext context = new erpdbDataContext();
            temp_fabricetfhistryreport TEMP = new temp_fabricetfhistryreport()
            {
                inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),
                color = color.Trim().ToString(),
                etfno = etfno.Trim().ToString(),
                factoryname = _FCYNAME,
                issuedqty = _issuedqty.ToString(),
                pono = "SUSPEND ISSUED GOODS",
                lpono = txtlpono_bom.Text.Trim(),
                regid = Common.UserID,

            };
            context.temp_fabricetfhistryreports.InsertOnSubmit(TEMP);
            context.SubmitChanges();
        }
        public void Manage_HistryReport_TEMP(string lpono, string etfno, string color, decimal _issuedqty, string _pono, string _FCYNAME)
        {
            if (checkBox4.Checked == true) { _FCYNAME = txtbomtowhomfacy.Text.Trim().ToUpper(); }
            //txtbomtowhomfacy
            App_Code.erpdbDataContext context = new erpdbDataContext();
            temp_fabricetfhistryreport TEMP = new temp_fabricetfhistryreport()
            {
                inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),
                color = color.Trim().ToString(),
                etfno = etfno.Trim().ToString(),
                factoryname = _FCYNAME,
                issuedqty = _issuedqty.ToString(),
                pono = _pono.Trim(),
                lpono = txtlpono_bom.Text.Trim(),
                regid = Common.UserID,
                creaditfactoryname = Common.Factoryname,

            };
            context.temp_fabricetfhistryreports.InsertOnSubmit(TEMP);
            context.SubmitChanges();
        }
        public void Manage_HistryReport(string etfno, string color, decimal _issuedqty, string _pono, string _FCYNAME)
        {
            BAL_booking bal = new BAL_booking();
            App_Code.erpdbDataContext context = new erpdbDataContext();
            DataTable chkdtetfhis = new DataTable();
            chkdtetfhis = bal.getbomdetailsbybookandpowise("CHKgetetfhistrydetails_new", etfno.Trim(), color.Trim());
            if (chkdtetfhis.Rows.Count > 0)
            {
                try
                {
                    App_Code.fabricetfhistryreport fm = new fabricetfhistryreport()
                    {

                        issueddate = DateTime.Now.ToString("dd/MMM/yyyy"),
                        color = color,
                        etfno = etfno,
                        factoryname = _FCYNAME,
                        issuedqty = Convert.ToDecimal(_issuedqty),
                        pono = _pono.Trim(),
                        regid = Common.UserID,
                        balanceqty = Convert.ToDecimal(chkdtetfhis.Rows[0]["balanceqty"].ToString()) - Convert.ToDecimal(_issuedqty),
                        totalrolls = Convert.ToInt32(chkdtetfhis.Rows[0]["totalrolls"].ToString()) - Convert.ToInt32(1),

                    };
                    context.fabricetfhistryreports.InsertOnSubmit(fm);
                    context.SubmitChanges();
                }
                catch (Exception e1)
                {
                    MessageBox.Show(e1.Message);
                }
            }
        }
        private bool Validation_POISSUED_factorytofactory()
        {
            bool flag = false;

            try
            {

                if (txtpono_factoryname.Text.ToString().Trim() == "" || txtpono_factoryname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PO NUMBER!"); txtpono_factoryname.Focus();
                }
                else if (txtremark_factory.Text.ToString().Trim() == "" || txtremark_factory.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required REMARK!"); txtremark_factory.Focus();
                }
                else if (txtreceiver_factory.Text.ToString().Trim() == "" || txtreceiver_factory.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required REMARK!"); txtreceiver_factory.Focus();
                }
                else if (txtdrivername_factory.Text.ToString().Trim() == "" || txtdrivername_factory.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required DRIVER NAME!"); txtdrivername_factory.Focus();
                }
                else if (TXTTOWHOM.Text.ToString().Trim() == "" || TXTTOWHOM.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required FACTORYNAME (TO WHOME)!"); TXTTOWHOM.Focus();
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

        private bool Validation_ISSUEDQTY()
        {
            bool flag = false;

            try
            {

                if (LBLACTUALQTY.Text.ToString().Trim() == "" || txtpoissued.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PO NUMBER !"); txtpoissued.Focus();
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

        private bool Validation_BARCODEEXIST()
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            BO_Add_Fabric objfb = new BO_Add_Fabric();

            bool flag = false;

            try
            {

                if (txtbarcode.Text.ToString().Trim() != "")
                {
                    DataTable dt = new DataTable();

                    objfb.Barcodenumber = txtbarcode.Text.Trim().ToUpper();
                    objfb.PONO1 = TXTPONO.Text.Trim();

                    try
                    {

                        dt = balfb.checkingbarcode("checkingbarcode", objfb);
                        if (dt.Rows.Count > 0)
                        {
                            flag = true;
                            MessageBox.Show("BARCODE NUMBER ALREADY EXIST...!");
                            txtbarcode.Focus();
                            txtbarcode.SelectAll();
                        }
                        else
                        {
                            dt = balfb.insertbarcodenumber("insertbarcodenumber", objfb);

                            flag = false;
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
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
        private bool Validation_POISSUED()
        {
            bool flag = false;

            try
            {

                if (txtpoissued.Text.ToString().Trim() == "" || txtpoissued.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PO NUMBER !"); txtpoissued.Focus();
                }
                else if (txtremarkpo.Text.ToString().Trim() == "" || txtremarkpo.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required REMARK !"); txtremarkpo.Focus();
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

        private void button1_Click(object sender, EventArgs e)
        {
            //po issued details

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            string _brandname = "";
            try
            {
                if (Validation_POISSUED().Equals(true))
                {
                    _brandname = Common.getbrandnamebypono(Convert.ToInt32(txtpoissued.Text));
                    dt = bal.GETISSUEDPONOANDUPDATEREMARK("updategetpoissueddetailsbyzero", _brandname, txtremarkpo.Text.Trim().ToUpper(), Convert.ToInt32(txtpoissued.Text));
                    if (dt.Rows.Count > 0)
                    {
                        var issuefromreserve = (from x in context.fabricreservefromstockbymerches
                                                where x.pono == txtpoissued.Text.Trim()
                                                select x).ToList();
                        if (issuefromreserve.Count() > 0)
                        {
                            for (int k = 0; k < issuefromreserve.Count(); k++)
                            {
                                Int32 _ID = Convert.ToInt32(issuefromreserve[k].reservestockid);
                                dt = bal.IU_fabricdetails3("getfabricreservedfromstockdetailsbyreservedid", Convert.ToInt32(_ID));
                                if (dt.Rows.Count > 0)
                                {

                                    App_Code.fabricreservedfromstocklist issued = new garment_erp2.App_Code.fabricreservedfromstocklist()
                                    {
                                        issueddate = DateTime.Now,
                                        issuedqty = Convert.ToInt32(issuefromreserve[k].reserveqty),
                                        regid = Convert.ToInt32(Common.UserID),
                                        remark = txtremarkpo.Text.Trim().ToString(),
                                        reservedid = _ID,
                                    };
                                    context.fabricreservedfromstocklists.InsertOnSubmit(issued);
                                    context.SubmitChanges();
                                    if (issued.fabricissuedid > 0)
                                    {
                                        updatestatus(_ID);
                                    }
                                }
                            }
                        }

                        MessageBox.Show("PO NO  " + txtpoissued.Text + " ISSUED SUCCESSFULLY");
                        txtpoissued.Text = ""; txtremarkpo.Text = "";
                        bind_poissueddetails();
                        this.btnsearch.PerformClick();
                    }
                }
            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }

        }

        public void updatestatus(Int32 _reserveqty)
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.IU_fabricdetails3("updatestatusfroreserveqty_fabric", Convert.ToInt32(_reserveqty));
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("RESERVE QTY FOR THIS PO Update Successfully", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
        private void fabricissueddetails_Load(object sender, EventArgs e)
        {
            Control_disable();
            bind_poissueddetails();
            bind_poissueddetails_factorytofactory();

            tabControl1.TabPages.Remove(tabPage1);
            tabControl1.TabPages.Remove(tabPage2);
            tabControl1.TabPages.Remove(tabPage5);

        }

        private void Control_disable()
        {
            txtlpono.Enabled = false;
            txtetfno.Enabled = false;
            TXTCOLOR_CUTTING.Enabled = false;

        }

        private void bind_poissueddetails_factorytofactory()
        {
            //gvfabricissuetoeurosection
            //sp-getpoissueddetailsbyzero

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getpklist("getpoissueddetailsbyzero");
            GVISSUED_FACTORY.DataSource = null;
            if (dt.Rows.Count > 0 && dt != null)
            {

                GVISSUED_FACTORY.DataSource = dt;
                Common.gridcolor1(GVISSUED_FACTORY);
            }
        }
        private void bind_poissueddetails()
        {
            //gvfabricissuetoeurosection
            //sp-getpoissueddetailsbyzero

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getpklist("getpoissueddetailsbyzero");
            gvfabricissuetoeurosection.DataSource = null;
            if (dt.Rows.Count > 0 && dt != null)
            {
                gvfabricissuetoeurosection.DataSource = dt;
                Common.gridcolor1(gvfabricissuetoeurosection);
            }
        }

        private void txtpoissued_TextChanged(object sender, EventArgs e)
        {
            txtremarkpo.Text = "BEING " + txtpoissued.Text + " FABRIC ISSUED TO EURO CUTTING SECTION";
        }

        private void gvpklist_SelectionChanged(object sender, EventArgs e)
        {
            //decimal nextNumber = 0;
            //decimal sumNumbers = 0;

            //for (int i = 0; i < gvpklist.SelectedCells.Count; i++)
            //{
            //    try
            //    {
            //        nextNumber = Convert.ToDecimal(gvpklist.SelectedCells[i].Value.ToString());
            //        sumNumbers += nextNumber;
            //    }
            //    catch (Exception)
            //    {
            //        //throw;
            //    }
            //}
            //tlblPriceTotal.Text = "Sum: " + sumNumbers.ToString();
            //tlblSelectedCellsTotal.Text = "Total Selected: " + gvpklist.SelectedCells.Count.ToString();
        }

        private void gvfabricissuetoeurosection_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvfabricissuetoeurosection.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvfabricissuetoeurosection.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            tlblPriceTotal.Text = "Sum: " + sumNumbers.ToString();
            tlblSelectedCellsTotal.Text = "Total Selected: " + gvfabricissuetoeurosection.SelectedCells.Count.ToString();

        }

        private void GVISSUED_FACTORY_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < GVISSUED_FACTORY.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(GVISSUED_FACTORY.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception e1)
                {
                    MessageBox.Show(e1.Message);
                }
            }
            lbltotalqtyfcy.Text = "Sum: " + sumNumbers.ToString();
            lbltotalfcyrolls.Text = "Total Selected: " + GVISSUED_FACTORY.SelectedCells.Count.ToString();

        }

        private void btnsearch_factory_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvpklist_factory.DataSource = null;
            gvpklist_factory.Rows.Clear();
            lblphysicalqty1.Text = "0";
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;
            _physicalqty = decimal.Zero;
            lblissuedqtydup.Text = "0";
            _receivedqty = decimal.Zero;
            lblbalanceqty1.Text = "0";

            dt = bal.Getpklist("getpklist");
            if (dt.Rows.Count > 0)
            {
                if (chklpono1.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dt.DefaultView;
                    dv1.RowFilter = "lpono= '" + txtlpo_factory.Text.Trim().ToUpper() + "'";
                    dt = dv1.ToTable();
                }
                if (chketfno1.Checked == true)
                {

                    DataView dv111 = new DataView();
                    dv111 = dt.DefaultView;
                    dv111.RowFilter = "ETFNO= '" + txtetfno_factoryname.Text.Trim().ToUpper() + "'";
                    dt = dv111.ToTable();
                }
                if (chkcolor1.Checked == true)
                {
                    DataView dv1111 = new DataView();
                    dv1111 = dt.DefaultView;
                    dv1111.RowFilter = "COLOR= '" + txtcolor_factorytofactory.Text.Trim().ToUpper() + "'";
                    dt = dv1111.ToTable();
                }

                if (dt.Rows.Count > 0)
                {
                    for (int k = 0; k < dt.Rows.Count; k++)
                    {
                        _physicalqty += Convert.ToDecimal(dt.Rows[k]["receivedqty"].ToString());
                    }
                    lblphysicalqty1.Text = _physicalqty.ToString();

                    this.Text = "FABRIC ISSUED VOUCHER";
                    this.Enabled = true;


                    gvpklist_factory.DataSource = dt;
                    Common.gridcolor1(gvpklist);
                }
                else
                {
                    this.Text = "FABRIC ISSUED VOUCHER";
                    this.Enabled = true;

                    MessageBox.Show("MATCHED DATA NOT FOUND!");
                }
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            decimal _TOTALISSUEDQTY = decimal.Zero;
            Int32 _pkld = 0;
            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            decimal _conversionvalue = decimal.Zero;
            decimal _unitprice = decimal.Zero;
            try
            {
                if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO ISSUED FABRIC ?", "STOCK RECORD?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    int i = 0;
                    foreach (DataGridViewRow dr in gvpklist_factory.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                        }
                    }

                    foreach (DataGridViewRow dr1 in gvpklist_factory.Rows)
                    {
                        if ((Convert.ToBoolean(dr1.Cells[0].Value)) == true)
                        {
                            _pkld = Convert.ToInt32(dr1.Cells["pklistuploadid"].Value);
                            dt = bal.Getsubcategorynamebyid("selectepklistbyid", _pkld);

                            if (dt.Rows.Count > 0)
                            {
                                _conversionvalue = Common.Get_currencyconversion("USD");
                                if (dt.Rows[0]["unitprice"].ToString() != "")
                                {
                                    _conversionvalue = _conversionvalue * Convert.ToDecimal(dt.Rows[0]["unitprice"].ToString());
                                    _unitprice = Convert.ToDecimal(dt.Rows[0]["unitprice"].ToString());
                                }
                                else
                                {
                                    _conversionvalue = _conversionvalue * Convert.ToDecimal(0);
                                    _unitprice = 0;
                                }
                                App_Code.poissueddetail p = new garment_erp2.App_Code.poissueddetail()
                                {
                                    brandname = "",
                                    factoryname = Common.Factoryname,
                                    isactive = true,

                                    issueddate = DateTime.Now.ToString("dd/MMM/yyyy"),
                                    issuedqty = Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString()),
                                    issuedroll = Convert.ToInt32(dt.Rows[0]["rollno"].ToString()),
                                    pono = Convert.ToInt32(0),
                                    regid = Common.UserID,
                                    username = Common.Username1,
                                    unitqty = dt.Rows[0]["uniteqty"].ToString(), //getdetails[0].uniteqty,
                                    unitpriceused = _unitprice,

                                    totalusd = (Convert.ToDecimal(_unitprice) * Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString()))),
                                    unitpriceaed = _conversionvalue,
                                    totalaed = (Convert.ToDecimal(_conversionvalue) * Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString())),
                                    codex = dt.Rows[0]["codex"].ToString(), //getdetails[0].codex,
                                    color = dt.Rows[0]["color"].ToString(), //getdetails[0].color.ToUpper(),
                                    etfno = Convert.ToInt32(dt.Rows[0]["etfno"].ToString()),
                                    datetime = DateTime.Now,
                                    remark = txtremark_factory.Text.Trim().ToUpper(),

                                };
                                context.poissueddetails.InsertOnSubmit(p);
                                context.SubmitChanges();

                                bal.update_true("updaterollno_true", _pkld);

                                _TOTALISSUEDQTY = _TOTALISSUEDQTY + Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString());

                                var getstock = (from x in context.fabricstoredetails
                                                where (x.etfno == dt.Rows[0]["ETFNO"].ToString().Trim()) && (x.color == dt.Rows[0]["color"].ToString().Trim()) && (x.lpono == Convert.ToInt32(dt.Rows[0]["lpono"].ToString().Trim()))
                                                select x).ToList();

                                if (getstock.Count() > 0)
                                {
                                    p.totalusd = getstock[0].unitpriceusd;
                                    p.totalaed = Convert.ToDecimal(3.675) * getstock[0].unitpriceusd;

                                    foreach (fabricstoredetail f in getstock)
                                    {
                                        f.noofrolls = f.noofrolls - 1;
                                        f.amteffectedinusd = f.amteffectedinusd - p.totalusd;
                                        f.qty = f.qty - Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString());
                                        f.amteffectedinaed = f.amteffectedinaed - p.totalaed;
                                        context.SubmitChanges();
                                    }


                                    var getdetailsbygrvno = (from x in context.packinglistuploadeddetails
                                                             where x.pklistuploadid == _pkld
                                                             select x).ToList();
                                    if (getdetailsbygrvno.Count() > 0)
                                    {
                                        for (int k = 0; k < getdetailsbygrvno.Count(); k++)
                                        {
                                            var updateavaileblestock = (from x in context.fabricitemavailablestocklists
                                                                        where (x.etfno == getdetailsbygrvno[k].etfno) && (x.color == getdetailsbygrvno[k].color)
                                                                        select x).ToList();
                                            if (updateavaileblestock.Count() > 0)
                                            {
                                                foreach (fabricitemavailablestocklist f in updateavaileblestock)
                                                {
                                                    f.reserveqty = f.reserveqty - Convert.ToDecimal(getdetailsbygrvno[0].receivedqty);
                                                    f.physicalqty = f.physicalqty - Convert.ToDecimal(getdetailsbygrvno[0].receivedqty);

                                                    if (f.reserveqty <= 0) { f.reserveqty = decimal.Zero; }
                                                    context.SubmitChanges();
                                                }
                                            }
                                        }
                                    }

                                    App_Code.fabricdoitemdetail d = new fabricdoitemdetail()
                                    {
                                        datetime = DateTime.Now,
                                        drivername = txtdrivername_factory.Text.Trim().ToUpper(),
                                        fromfactoryname = Common.Factoryname,
                                        grvitemid = _pkld,
                                        isactive = true,
                                        pono = txtpono_factoryname.Text.Trim(),
                                        qty = Convert.ToInt32(decimal.Round(Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString()))),
                                        regid = Common.UserID,
                                        tofactoryname = txtreceiver_factory.Text.Trim().ToUpper(),
                                        waytype = radioButton1.Text,
                                        trimsdono = 0,

                                    };
                                    context.fabricdoitemdetails.InsertOnSubmit(d);
                                    context.SubmitChanges();
                                }
                                else
                                {
                                    MessageBox.Show("STOCK DETAILS NOT FOUND!");

                                }

                            }
                        }
                    }
                    Manage_HistryReport(txtetfno_factoryname.Text, txtcolor_factorytofactory.Text, Convert.ToDecimal(_TOTALISSUEDQTY), txtpono_factoryname.Text.Trim(), txtreceiver_factory.Text.Trim());
                    Manage_HistryReport_TEMP(txtlpo_factory.Text, txtetfno_factoryname.Text, txtcolor_factorytofactory.Text, Convert.ToDecimal(_TOTALISSUEDQTY), txtpono_factoryname.Text.Trim(), txtreceiver_factory.Text.Trim());

                    MessageBox.Show("DATA ENTERED SUCCESSFULLY");
                    this.btnsearch_factory.PerformClick();
                    bind_poissueddetails_factorytofactory();

                }
            }
            catch (Exception ex)
            {

                this.btnsearch_factory.PerformClick();
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }


        }

        private void button4_Click(object sender, EventArgs e)
        {
            //po issued details

            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //DataTable dt1 = new DataTable();
            //string _brandname = "";
            //try
            //{
            //    if (Validation_POISSUED_factorytofactory().Equals(true))
            //    {
            //        _brandname = Common.getbrandnamebypono(Convert.ToInt32(TXTPONO.Text));
            //        dt = bal.updategetpoissueddetailsbyzero_factorytofactory("updategetpoissueddetailsbyzero", Convert.ToInt32(TXTPONO.Text));
            //        dt1 = bal.GETISSUEDPONOANDUPDATEREMARK("updategetpoissueddetailsbyzero", _brandname, txtremarkpo.Text.Trim().ToUpper(), Convert.ToInt32(txtpoissued.Text));

            //        if (dt.Rows.Count > 0)
            //        {
            //            MessageBox.Show("PO NO  " + TXTPONO.Text + " ISSUED SUCCESSFULLY");
            //            txtpoissued.Text = ""; txtremarkpo.Text = "";
            //            bind_poissueddetails();
            //            //this.button3.PerformClick();
            //            this.btnsearch_factory.PerformClick();
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    //Clear_Grid_Check();
            //    MessageBox.Show(ex.Message, "Error");
            //}


        }

        private void btndonumber_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            string _brandname = "";
            try
            {
                if (Validation_POISSUED_factorytofactory().Equals(true))
                {
                    fabricdodetail f = new fabricdodetail()
                    {
                        date = DateTime.Now.ToString("dd/MMM/yyyy"),
                        regid = Common.UserID,
                        remark = txtremark_factory.Text.Trim().ToUpper(),
                        senderfactoryname = Common.Factoryname,
                        towhome = txtreceiver_factory.Text.Trim().ToUpper(),
                    };
                    context.fabricdodetails.InsertOnSubmit(f);
                    context.SubmitChanges();

                    if (f.fabdonumber > 0)
                    {
                        _brandname = Common.getbrandnamebypono(Convert.ToInt32(txtpono_factoryname.Text));
                        dt1 = bal.GETISSUEDPONOANDUPDATEREMARK("updategetpoissueddetailsbyzero", _brandname, txtremark_factory.Text.Trim().ToUpper(), Convert.ToInt32(txtpono_factoryname.Text));
                        dt = bal.updategetpoissueddetailsbyzero_factorytofactory("updategetpoissueddetailsbyzero_factorytofactory", Convert.ToInt32(f.fabdonumber));


                        if (dt.Rows.Count > 0)
                        {
                            var issuefromreserve = (from x in context.fabricreservefromstockbymerches
                                                    where x.pono == txtpono_factoryname.Text.Trim()
                                                    select x).ToList();
                            if (issuefromreserve.Count() > 0)
                            {
                                for (int k = 0; k < issuefromreserve.Count(); k++)
                                {
                                    Int32 _ID = Convert.ToInt32(issuefromreserve[k].reserveid);
                                    dt = bal.IU_fabricdetails3("getfabricreservedfromstockdetailsbyreservedid", Convert.ToInt32(_ID));
                                    if (dt.Rows.Count > 0)
                                    {

                                        App_Code.fabricreservedfromstocklist issued = new garment_erp2.App_Code.fabricreservedfromstocklist()
                                        {
                                            issueddate = DateTime.Now,
                                            issuedqty = Convert.ToInt32(issuefromreserve[k].reserveqty),
                                            regid = Convert.ToInt32(Common.UserID),
                                            remark = txtremark_factory.Text.Trim().ToString(),
                                            reservedid = _ID,
                                        };
                                        context.fabricreservedfromstocklists.InsertOnSubmit(issued);
                                        context.SubmitChanges();
                                        if (issued.fabricissuedid > 0)
                                        {
                                            updatestatus(_ID);
                                        }
                                    }
                                }

                            }
                            MessageBox.Show("DO NO  " + f.fabdonumber + " NUMBER GENERATED");
                            txtpono_factoryname.Text = ""; txtremark_factory.Text = "";
                            bind_poissueddetails_factorytofactory();
                            this.btnsearch_factory.PerformClick();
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


        private void gvpklist_factory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            lblissuedqty1.Text = "0";
            _receivedqty = 0;
            lblbalanceqty1.Text = "0";

            foreach (DataGridViewRow rw in gvpklist_factory.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {

                    _receivedqty = Convert.ToDecimal(rw.Cells["receivedqty"].Value);
                    lblissuedqty1.Text = Convert.ToString(Convert.ToDecimal(lblissuedqty1.Text) + Convert.ToDecimal(_receivedqty));
                    lblbalanceqty1.Text = Convert.ToString(Convert.ToDecimal(lblphysicalqty1.Text) - Convert.ToDecimal(lblissuedqty1.Text));
                }
            }

            //decimal _receivedqty = decimal.Zero;

            //if (Convert.ToDecimal(gvpklist_factory.Rows[e.RowIndex].Cells["receivedqty"].Value.ToString()) > 0)
            //{
            //    _receivedqty = Convert.ToDecimal(gvpklist_factory.Rows[e.RowIndex].Cells["receivedqty"].Value.ToString());
            //    lbltotalqty.Text = Convert.ToString(Convert.ToDecimal(lbltotalqty.Text) + Convert.ToDecimal(_receivedqty));
            //}
        }

        private void gvpklist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            _receivedqty = 0;
            LBLBALANCEQTY.Text = "0";
            lblissuedqtydup.Text = "0";
            //LBLPHYSICALQTY.Text = "Physical Qty: " + LBLPHYSICALQTY.Text;
            foreach (DataGridViewRow rw in gvpklist.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {

                    _receivedqty = Convert.ToDecimal(rw.Cells["receivedqty"].Value);
                    lblissuedqtydup.Text = Convert.ToString(Convert.ToDecimal(lblissuedqtydup.Text) + Convert.ToDecimal(_receivedqty));
                    LBLBALANCEQTY.Text = Convert.ToString(Convert.ToDecimal(LBLPHYSICALQTY.Text) - Convert.ToDecimal(lblissuedqtydup.Text));

                }
            }

        }
        decimal _issuedqty = decimal.Zero;
        decimal _rollbackqty = decimal.Zero;

        private void txtbarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();

                dt = null;
                dt = bal.IU_fabricdetails("getbarcodeqtyfrompackinglist", txtbarcode.Text.Trim());
                if (dt != null && dt.Rows.Count > 0)
                {
                    _issuedqty += Convert.ToDecimal(dt.Rows[0]["qty"].ToString());
                    dtmain.Merge(dt);
                    gvbomissued.DataSource = dtmain;
                    Common.gridcolor1(gvbomissued);
                    txtbarcode.Text = ""; txtbarcode.Focus();
                    lblissuedqty.Text = _issuedqty.ToString();
                }
                // now do enter it into the database...
            }
        }

        private void txtbarcode_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            //sp - getbarcodeqtyfrompackinglist
            //gvfabbom

        }

        private void txtbarcode_KeyUp(object sender, KeyEventArgs e)
        {

            //DataTable dt = new DataTable();
            //BAL_booking bal = new BAL_booking();

            //dt = null;
            //dt = bal.IU_fabricdetails("getbarcodeqtyfrompackinglist", txtbarcode.Text.Trim());
            //if (dt != null && dt.Rows.Count > 0)
            //{
            //    _issuedqty += Convert.ToDecimal(dt.Rows[0]["qty"].ToString());
            //    dtmain.Merge(dt);
            //    gvbomissued.DataSource = dtmain;
            //    Common.gridcolor1(gvbomissued);
            //    txtbarcode.Text = ""; txtbarcode.Focus();


            //}
        }

        private void txtbarcode_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dtcheck = new DataTable();

            dt = null;
            if (Validation_BARCODEEXIST().Equals(false))
            {
                dt = bal.IU_fabricdetails("getbarcodeqtyfrompackinglist", txtbarcode.Text.Trim());
                if (dt != null && dt.Rows.Count > 0)
                {
                    dtcheck = bal.checkinggetbarcodeqtyfrompackinglist("checkinggetbarcodeqtyfrompackinglist", txtbarcode.Text.Trim());
                    if (dtcheck.Rows.Count > 0)
                    {
                        _issuedqty += Convert.ToDecimal(dt.Rows[0]["qty"].ToString());
                        dtmain.Merge(dt);
                        gvbomissued.DataSource = dtmain;
                        Common.gridcolor1(gvbomissued);
                        gvbomissued.CellContentClick += new DataGridViewCellEventHandler(gvbomissued_CellContentClick);
                        txtbarcode.Text = ""; txtbarcode.Focus();
                    }
                    else
                    {
                        MessageBox.Show("BARCODE ALREADY ISSUED , PLEASE CHECK DETAILS..."); txtbarcode.Focus();
                        txtbarcode.SelectAll();
                    }
                }

                _receivedqty_bom = 0;
                LBLBALANCEQTY_bom.Text = "0";
                lblissuedqtydup_bom.Text = "0";
                //LBLPHYSICALQTY.Text = "Physical Qty: " + LBLPHYSICALQTY.Text;
                foreach (DataGridViewRow rw in gvbomissued.Rows)
                {
                    rw.Cells[0].Value = true;
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {

                        _receivedqty_bom = Convert.ToDecimal(rw.Cells["receivedqty"].Value);
                        lblissuedqtydup_bom.Text = Convert.ToString(Convert.ToDecimal(lblissuedqtydup_bom.Text) + Convert.ToDecimal(_receivedqty_bom));
                        LBLBALANCEQTY_bom.Text = Convert.ToString(Convert.ToDecimal(LBLPHYSICALQTY_bom.Text) - Convert.ToDecimal(lblissuedqtydup_bom.Text));

                        //if (checkBox5.Checked == false)
                        //{
                        //    //if (Convert.ToDecimal(LBLACTUALQTY.Text) < Convert.ToDecimal(lblissuedqtydup_bom.Text))
                        //    //{
                        //    //    MessageBox.Show("REQUIRED QTY MORE THAN ISSUED QTY,PLZ CHECK IT ");
                        //    //    break;

                        //    //}

                        //}
                    }

                }

            }
        }

        private void txtbarcode1_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    DataTable dt = new DataTable();
            //    BAL_booking bal = new BAL_booking();

            //    dt = null;
            //    dt = bal.IU_fabricdetails("getbarcodeqtyfrompackinglist", txtbarcode1.Text.Trim());
            //    if (dt != null && dt.Rows.Count > 0)
            //    {
            //        _issuedqty += Convert.ToDecimal(dt.Rows[0]["qty"].ToString());
            //        dtmain.Merge(dt);
            //        gvpklist.DataSource = dtmain;
            //        txtbarcode1.Text = ""; txtbarcode1.Focus();


            //    }
            //    else
            //    {
            //        MessageBox.Show("DETAILS NOT FOUND,PLEASE CHECK PACKING LIST DETAILS");
            //        txtbarcode1.Focus();
            //    }
            //    // now do enter it into the database...
            //}

        }

        private void btnselectall_Click(object sender, EventArgs e)
        {

            foreach (DataGridViewRow dr in gvpklist.Rows)
            {
                dr.Cells[0].Value = true;
            }


            _receivedqty = 0;
            LBLBALANCEQTY.Text = "0";
            lblissuedqtydup.Text = "0";
            //LBLPHYSICALQTY.Text = "Physical Qty: " + LBLPHYSICALQTY.Text;
            foreach (DataGridViewRow rw in gvpklist.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {

                    _receivedqty = Convert.ToDecimal(rw.Cells["receivedqty"].Value);
                    lblissuedqtydup.Text = Convert.ToString(Convert.ToDecimal(lblissuedqtydup.Text) + Convert.ToDecimal(_receivedqty));
                    LBLBALANCEQTY.Text = Convert.ToString(Convert.ToDecimal(LBLPHYSICALQTY.Text) - Convert.ToDecimal(lblissuedqtydup.Text));

                }
            }
        }

        private void btnselectallfac_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvpklist_factory.Rows)
            {
                dr.Cells[0].Value = true;
            }
            lblissuedqty1.Text = "0";
            _receivedqty = 0;
            lblbalanceqty1.Text = "0";

            foreach (DataGridViewRow rw in gvpklist_factory.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {

                    _receivedqty = Convert.ToDecimal(rw.Cells["receivedqty"].Value);
                    lblissuedqty1.Text = Convert.ToString(Convert.ToDecimal(lblissuedqty1.Text) + Convert.ToDecimal(_receivedqty));
                    lblbalanceqty1.Text = Convert.ToString(Convert.ToDecimal(lblphysicalqty1.Text) - Convert.ToDecimal(lblissuedqty1.Text));
                }
            }
        }

        private void txtlpo_factory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch_factory.PerformClick();
            }
        }

        private void txtetfno_factoryname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch_factory.PerformClick();
            }
        }

        private void txtcolor_factorytofactory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch_factory.PerformClick();
            }
        }

        private void txtlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void txtetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void TXTCOLOR_CUTTING_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void chklpono_CheckedChanged(object sender, EventArgs e)
        {
            if (chklpono.Checked == true)
            {
                txtlpono.Enabled = true; txtlpono.Focus(); txtlpono.Text = "";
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
                txtetfno.Enabled = true; txtetfno.Focus(); txtetfno.Text = "";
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
                TXTCOLOR_CUTTING.Enabled = true; TXTCOLOR_CUTTING.Focus(); TXTCOLOR_CUTTING.Text = "";
            }
            else if (chkcolor.Checked == false)
            {
                TXTCOLOR_CUTTING.Enabled = false; TXTCOLOR_CUTTING.Text = "";
            }

        }

        private void gvpklist_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

            //try
            //{
            //    if ((bool)this.gvpklist[e.ColumnIndex, e.RowIndex].Value == true)
            //    {
            //        _receivedqty = decimal.Parse(gvpklist.Rows[gvpklist.CurrentCell.RowIndex].Cells["receivedqty"].Value.ToString());
            //        lbltotalqty1.Text = Convert.ToString( Convert.ToDecimal(lbltotalqty1.Text) + _receivedqty);
            //    }
            //    else if ((bool)this.gvpklist[e.ColumnIndex, e.RowIndex].Value == false)
            //    {
            //        _receivedqty = decimal.Parse(gvpklist.Rows[gvpklist.CurrentCell.RowIndex].Cells["receivedqty"].Value.ToString());
            //        lbltotalqty1.Text = Convert.ToString((Convert.ToDecimal(lbltotalqty1.Text)) - _receivedqty);
            //    }
            //}
            //catch { };

        }

        private void gvpklist_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvpklist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvpklist.IsCurrentCellDirty)
            {
                gvpklist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvpklist_factory_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvpklist_factory.IsCurrentCellDirty)
            {
                gvpklist_factory.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvrollbackstock.Rows)
            {
                dr.Cells[0].Value = true;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //roll back from cutting section 
            erpdbDataContext context = new erpdbDataContext();
            string _codexprint = string.Empty;
            Int32 _grvitemid = 0;
            string _codex = string.Empty;
            decimal _issuedqty = decimal.Zero;

            if (DialogResult.Yes == MessageBox.Show("You want to ROLL BACK FROM CUTTING SECTION TO  " + Common.Factoryname + " STOCK ?", "ROLL BACK FROM CUTTING SECTION ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                decimal _BACKQTY = decimal.Zero;
                string _ETFBACK = string.Empty;
                string _COLBACK = string.Empty;
                string _LPONO = string.Empty;
                string _LPONO_ROLLBACK = string.Empty;

                foreach (DataGridViewRow dr in gvrollbackstock.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        if (Convert.ToString(dr.Cells[1].Value).ToString() != "")
                        {
                            _codexprint = (dr.Cells["codexprint"].Value.ToString());
                            _codex = (dr.Cells["codex"].Value.ToString());
                            _grvitemid = Convert.ToInt32(dr.Cells["companyrollno"].Value.ToString());
                            _rollbackqty1 = Convert.ToDecimal(dr.Cells[1].Value.ToString());
                            _LPONO_ROLLBACK = (dr.Cells["LPONO"].Value.ToString());
                            Int32 _POISSUEDID = Convert.ToInt32(dr.Cells["POISSUEDID"].Value.ToString());

                            var updatepackinglist = (from x in context.packinglistuploadeddetails
                                                     where x.pklistuploadid == _grvitemid
                                                     select x).ToList();
                            if (updatepackinglist.Count() > 0)
                            {
                                //var updatepackinglistCODEX = (from x in context.packinglistuploadeddetails
                                //                              where x.codexprint == _codexprint
                                //                              select x).ToList();
                                //if (updatepackinglistCODEX.Count() > 0)
                                //{
                                //    _LPONO_ROLLBACK = updatepackinglist[0].lpono.ToString();
                                //}
                                foreach (packinglistuploadeddetail p in updatepackinglist)
                                {
                                    p.isactive = true;
                                    p.isrollissued = false;
                                    p.receivedqty = _rollbackqty1;
                                    p.factoryname = Common.factoryname;
                                    context.SubmitChanges();
                                }


                                _BACKQTY = _BACKQTY + _rollbackqty1;
                                _ETFBACK = dr.Cells["etfno"].Value.ToString();
                                _COLBACK = dr.Cells["color"].Value.ToString();
                                _LPONO = dr.Cells["lpono"].Value.ToString();

                                var getupdatepoissued = (from x in context.poissueddetails
                                                             //where x.codex == _codex && x.pono == Convert.ToInt32(textBox8.Text.Trim()) && x.factoryname == Common.factoryname
                                                         where x.poissuedid == _POISSUEDID
                                                         select x).ToList();
                                if (getupdatepoissued.Count() > 0)
                                {
                                    foreach (App_Code.poissueddetail piss in getupdatepoissued)
                                    {
                                        piss.isactive = true;
                                        piss.issuedqty = piss.issuedqty - _rollbackqty1;
                                        context.SubmitChanges();
                                    }
                                }
                            }

                            Manage_HistryReport_TEMP_ROLLBACK1(_LPONO_ROLLBACK, _ETFBACK, _COLBACK, Convert.ToDecimal(_rollbackqty1), textBox8.Text.Trim(), Common.factoryname);
                            //Manage_HistryReport_BACK(_ETFBACK, _COLBACK, Convert.ToDecimal(_BACKQTY), textBox8.Text.Trim(), "EURO");
                            //balancestockmanage(Convert.ToInt32(_LPONO_ROLLBACK), _ETFBACK, _COLBACK);
                            DataTable stockmanage = new DataTable();
                            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

                            stockmanage = balacc.getlpobasebalancefabricbyetfno1("getlpobasebalancefabricbyetfno1", Convert.ToString(_ETFBACK.Trim()));

                            if (stockmanage.Rows.Count > 0)
                            {
                                for (int j = 0; j < stockmanage.Rows.Count; j++)
                                {
                                    string _etfno = string.Empty;
                                    string _color = string.Empty;

                                    _etfno = stockmanage.Rows[j]["etfno"].ToString();
                                    _color = stockmanage.Rows[j]["color"].ToString();
                                    string _fcyname = string.Empty;
                                    _fcyname = stockmanage.Rows[j]["factoryname"].ToString();
                                    decimal _qty = decimal.Zero;
                                    Int32 _lpono = 0;
                                    _qty = Convert.ToDecimal(stockmanage.Rows[j]["FREE STOCK"].ToString());

                                    _lpono = Convert.ToInt32(stockmanage.Rows[j]["lpono"].ToString());

                                    balacc.AfterinitializeitemUpdateLPobaseqty("getinitializeitem", _etfno, _color, _qty, _lpono, _fcyname);
                                    balacc.AfterinitializeitemUpdateLPobaseqty("AfterinitializeitemUpdateLPobaseqty", _etfno, _color, _qty, _lpono, _fcyname);


                                }
                            }

                        }
                    }

                }

                MessageBox.Show("STOCK UPDATE SUCCESSFULLY", "BACK TO EURO STOCK ", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

            gvrollbackstock.DataSource = null;
        }

        private void txtrollbackfromcuttingsection_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                //codexprint
                dt = null;
                dt = bal.IU_fabricdetails("getbarcodeqtyfrompackinglist", txtrollbackfromcuttingsection.Text.Trim());
                if (dt != null && dt.Rows.Count > 0)
                {
                    _rollbackqty1 += Convert.ToDecimal(dt.Rows[0]["qty"].ToString());
                    dtmain_rollback.Merge(dt);
                    gvrollbackstock.DataSource = dtmain_rollback;
                    Common.gridcolor1(gvrollbackstock);
                    txtrollbackfromcuttingsection.Text = ""; txtrollbackfromcuttingsection.Focus();


                }
                else
                {
                    MessageBox.Show("DETAILS NOT FOUND,PLEASE CHECK PACKING LIST DETAILS");
                    txtrollbackfromcuttingsection.Focus();
                }
                // now do enter it into the database...
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {

            foreach (DataGridViewRow dr in gvrollbackstock11.Rows)
            {
                dr.Cells[0].Value = true;
            }
        }

        private void txtbarocderollbackfromotherfactory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();

                dt = null;
                dt = bal.IU_fabricdetails("getbarcodeqtyfrompackinglist", txtbarocderollbackfromotherfactory.Text.Trim());
                if (dt != null && dt.Rows.Count > 0)
                {
                    _rollbackqty2 += Convert.ToDecimal(dt.Rows[0]["qty"].ToString());
                    dtmain_rollback1.Merge(dt);
                    gvrollbackstock11.DataSource = dtmain_rollback1;
                    txtbarocderollbackfromotherfactory.Text = ""; txtbarocderollbackfromotherfactory.Focus();


                }
                else
                {
                    MessageBox.Show("DETAILS NOT FOUND,PLEASE CHECK PACKING LIST DETAILS");
                    txtbarocderollbackfromotherfactory.Focus();
                }
                // now do enter it into the database...
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            //roll back from cutting section 
            erpdbDataContext context = new erpdbDataContext();

            Int32 _grvitemid = 0;
            decimal _issuedqty = decimal.Zero;
            string _codexprint = string.Empty;

            decimal _BACKQTY1 = decimal.Zero;
            string _ETFBACK1 = string.Empty;
            string _COLBACK1 = string.Empty;
            string _LPONO = string.Empty;
            string _codex1 = string.Empty;

            if (DialogResult.Yes == MessageBox.Show("You want to ROLL BACK FROM from TO EURO STOCK ?", "ROLL BACK FROM CUTTING SECTION ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                foreach (DataGridViewRow dr in gvrollbackstock11.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        if (Convert.ToString(dr.Cells[1].Value).ToString() != "")
                        {
                            _grvitemid = Convert.ToInt32(dr.Cells["companyrollno"].Value.ToString());
                            _rollbackqty11 = Convert.ToDecimal(dr.Cells[1].Value.ToString());
                            _codexprint = (dr.Cells["codexprint"].Value.ToString());
                            _codex1 = (dr.Cells["codex"].Value.ToString());
                            _BACKQTY1 = _rollbackqty11;
                            _ETFBACK1 = dr.Cells["ETFNO"].Value.ToString();
                            _COLBACK1 = dr.Cells["COLOR"].Value.ToString();
                            _LPONO = dr.Cells["lpono"].Value.ToString();

                            var updatepackinglist = (from x in context.packinglistuploadeddetails
                                                     where x.pklistuploadid == _grvitemid
                                                     select x).ToList();
                            if (updatepackinglist.Count() > 0)
                            {
                                foreach (packinglistuploadeddetail p in updatepackinglist)
                                {
                                    p.isactive = true;
                                    p.isrollissued = false;
                                    p.receivedqty = _rollbackqty11;
                                    context.SubmitChanges();
                                }

                                var updatestock = (from x in context.fabricstoredetails
                                                   where x.etfno == updatepackinglist[0].etfno && x.color == updatepackinglist[0].color && x.lpono == Convert.ToInt32(updatepackinglist[0].lpono)
                                                   select x).ToList();

                                if (updatestock.Count() > 0)
                                {
                                    foreach (fabricstoredetail f1 in updatestock)
                                    {
                                        f1.qty = updatestock[0].qty + _rollbackqty11;
                                        f1.amteffectedinusd = updatestock[0].amteffectedinusd + (_rollbackqty11 * updatestock[0].unitpriceusd);
                                        f1.amteffectedinaed = updatestock[0].amteffectedinaed + ((_rollbackqty11 * updatestock[0].unitpriceusd) * Convert.ToDecimal(3.675));
                                        context.SubmitChanges();

                                    }
                                }


                                App_Code.fabricdoitemdetail d = new fabricdoitemdetail()
                                {
                                    datetime = DateTime.Now,
                                    drivername = txtdrivername_factory.Text.Trim().ToUpper(),
                                    fromfactoryname = Common.Factoryname,
                                    grvitemid = _grvitemid,
                                    isactive = true,
                                    pono = txtpono_factoryname.Text.Trim(),
                                    qty = Convert.ToInt32(decimal.Round(_rollbackqty11)),
                                    regid = Common.UserID,
                                    tofactoryname = TXTTOWHOM.Text.Trim().ToUpper(),
                                    waytype = radioButton1.Text,
                                    trimsdono = 0,

                                };
                                context.fabricdoitemdetails.InsertOnSubmit(d);
                                context.SubmitChanges();

                                var getupdatepoissued = (from x in context.poissueddetails
                                                         where x.codex == _codex1
                                                         select x).ToList();
                                if (getupdatepoissued.Count() > 0)
                                {
                                    foreach (App_Code.poissueddetail piss in getupdatepoissued)
                                    {
                                        piss.isactive = false;
                                        context.SubmitChanges();
                                    }
                                }
                            }

                        }
                    }

                    Manage_HistryReport_TEMP_ROLLBACK(_LPONO, _ETFBACK1, _COLBACK1, Convert.ToDecimal(_BACKQTY1), "", "UGF");
                    //Manage_HistryReport_TEMP(_LPONO, _ETFBACK1, _COLBACK1, Convert.ToDecimal(_BACKQTY1), txtpono_factoryname.Text, "UGF");

                }
                MessageBox.Show("STOCK UPDATE SUCCESSFULLY", "BACK TO EURO STOCK ", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }


        }

        private void gvrollbackstock11_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
            {
                textBox6.Enabled = true; textBox6.Focus();
            }
            else if (checkBox3.Checked == false)
            {
                textBox6.Enabled = false; textBox6.Text = "";
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                textBox4.Enabled = true; textBox4.Focus();
            }
            else if (checkBox2.Checked == false)
            {
                textBox4.Enabled = false; textBox4.Text = "";
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                textBox3.Enabled = true; textBox3.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                textBox3.Enabled = false; textBox3.Text = "";
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            gvrollbackstock11.DataSource = null;
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;

            dt = bal.Getpklist("getpklist");
            if (dt.Rows.Count > 0)
            {
                if (checkBox3.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dt.DefaultView;
                    dv1.RowFilter = "lpono= '" + textBox6.Text.Trim().ToUpper() + "'";
                    dt = dv1.ToTable();
                }
                if (checkBox2.Checked == true)
                {

                    DataView dv111 = new DataView();
                    dv111 = dt.DefaultView;
                    dv111.RowFilter = "ETFNO= '" + textBox4.Text.Trim().ToUpper() + "'";
                    dt = dv111.ToTable();
                }
                if (checkBox1.Checked == true)
                {
                    DataView dv1111 = new DataView();
                    dv1111 = dt.DefaultView;
                    dv1111.RowFilter = "COLOR= '" + textBox3.Text.Trim().ToUpper() + "'";
                    dt = dv1111.ToTable();
                }
                this.Enabled = true;
                if (dt.Rows.Count > 0)
                {


                    gvrollbackstock11.DataSource = dt;
                    Common.gridcolor1(gvrollbackstock11);

                }
            }
        }

        private void btnsearchstock_Click(object sender, EventArgs e)
        {
            //FROM BOM LIST ISSUEING FABRIC PO WISE
            _receivedqty_bom = decimal.Zero;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvbomissued.DataSource = null;
            gvbomissued.Rows.Clear();
            _physicalqty = decimal.Zero;
            LBLBALANCEQTY_bom.Text = "0";
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;
            if (txtlpono_bom.Text == "") { txtlpono_bom.Text = "0"; }
            //dt = bal.Getpklist("getpklist");

            dt = null;
            dt = bal.getpklistbylponoandcolorandetfnoandfactoryname("getpklistbylponoandcolorandetfnoandfactoryname", txtetfno_bom.Text, txtcolor_bom.Text, txtlpono_bom.Text, Common.Factoryname);


            if (dt.Rows.Count > 0)
            {
                //this.Text = this.Text + "     [Searching Please Wait...]";

                //DataView dv1 = new DataView();
                //dv1 = dt.DefaultView;
                //dv1.RowFilter = "lpono= '" + txtlpono_bom.Text.Trim().ToUpper() + "'";
                //dt = dv1.ToTable();

                //DataView dv111 = new DataView();
                //dv111 = dt.DefaultView;
                //dv111.RowFilter = "ETFNO= '" + txtetfno_bom.Text.Trim().ToUpper() + "'";
                //dt = dv111.ToTable();

                //DataView dv1111 = new DataView();
                //dv1111 = dt.DefaultView;
                //dv1111.RowFilter = "COLOR= '" + txtcolor_bom.Text.Trim().ToUpper() + "'";
                //dt = dv1111.ToTable();

                App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();



                if (dt.Rows.Count > 0)
                {
                    for (int k = 0; k < dt.Rows.Count; k++)
                    {
                        _physicalqty += Convert.ToDecimal(dt.Rows[k]["receivedqty"].ToString());
                    }
                    LBLPHYSICALQTY_bom.Text = _physicalqty.ToString();
                    gvbomissued.DataSource = dt;
                    Common.gridcolor1(gvbomissued);
                    this.Text = "FABRIC ISSUED VOUCHER";
                    this.Enabled = true;

                }
                else
                {
                    this.Text = "FABRIC ISSUED VOUCHER";
                    this.Enabled = true;

                    MessageBox.Show("MATCHED DATA NOT FOUND!");
                }

            }

            this.Text = this.Text + "     [FABRIC ISSUE VOUCHER ]";
            this.Enabled = true;
        }

        private void gvbomissued_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            _receivedqty_bom = 0;
            LBLBALANCEQTY_bom.Text = "0";
            lblissuedqtydup_bom.Text = "0";
            //LBLPHYSICALQTY.Text = "Physical Qty: " + LBLPHYSICALQTY.Text;
            foreach (DataGridViewRow rw in gvbomissued.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {

                    _receivedqty_bom = Convert.ToDecimal(rw.Cells["receivedqty"].Value);
                    lblissuedqtydup_bom.Text = Convert.ToString(Convert.ToDecimal(lblissuedqtydup_bom.Text) + Convert.ToDecimal(_receivedqty_bom));
                    LBLBALANCEQTY_bom.Text = Convert.ToString(Convert.ToDecimal(LBLPHYSICALQTY_bom.Text) - Convert.ToDecimal(lblissuedqtydup_bom.Text));
                    if (checkBox5.Checked == false)
                    {
                        if (Convert.ToDecimal(LBLACTUALQTY.Text) < Convert.ToDecimal(lblissuedqtydup_bom.Text))
                        {
                            MessageBox.Show("REQUIRED QTY MORE THAN ISSUED QTY,PLZ CHECK IT ");
                            break;

                        }

                    }
                }

            }
        }

        private void gvbomissued_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvbomissued.IsCurrentCellDirty)
            {
                gvbomissued.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnbomfabricissued_Click(object sender, EventArgs e)
        {
            //issued from bomlist

            Int32 _pkld = 0;
            Int32 _cnt = 0;
            string _invoicenam = string.Empty;
            decimal _TOTALISSUEDQTY = decimal.Zero;
            decimal _conversionvalue = decimal.Zero;
            decimal _unitprice = decimal.Zero;
            string _FACTORYNAME = string.Empty;
            BO_Add_Fabric objfb = new BO_Add_Fabric();
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            try
            {
                if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO ISSUED FABRIC ?", "STOCK RECORD?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    DataTable dt = new DataTable();
                    erpdbDataContext context = new erpdbDataContext();
                    BAL_booking bal = new BAL_booking();

                    foreach (DataGridViewRow dr1 in gvbomissued.Rows)
                    {
                        objfb = new BO_Add_Fabric();
                        if ((Convert.ToBoolean(dr1.Cells[0].Value)) == true)
                        {
                            _pkld = Convert.ToInt32(dr1.Cells["pklistuploadid"].Value);
                            txtlpono_bom.Text = dr1.Cells["lpono"].Value.ToString();
                            txtetfno_bom.Text = dr1.Cells["etfno"].Value.ToString();
                            txtcolor_bom.Text = dr1.Cells["color"].Value.ToString();


                            if (checkBox4.Checked == true)
                            {
                                //_FACTORYNAME = "UGF";
                                _FACTORYNAME = txtbomtowhomfacy.Text.Trim();
                                objfb.Receiverfcy = _FACTORYNAME + "FACTORY";
                            }
                            else if (checkBox4.Checked == false)
                            {
                                _FACTORYNAME = Common.factoryname;
                                objfb.Receiverfcy = _FACTORYNAME + "LINE";
                            }

                            objfb.Fcyname = Common.Factoryname;
                            objfb.Issueddate = DateTime.Now.ToString("MM/dd/yyyy");
                            objfb.Issuedqty = Convert.ToDecimal(dr1.Cells["receivedqty"].Value.ToString());
                            objfb.Issuedroll = Convert.ToInt32(dr1.Cells["rollno"].Value.ToString());
                            objfb.Regid = Common.UserID;
                            objfb.Unitqty = dr1.Cells["uniteqty"].Value.ToString().ToUpper();
                            objfb.Remark = txtremark_bomlist.Text.Trim().ToUpper();
                          objfb.Date = DateTime.Now;
                            objfb.Codex = dr1.Cells["codex"].Value.ToString();
                            objfb.Color = dr1.Cells["color"].Value.ToString();
                            objfb.Pono = Convert.ToInt32(TXTPONO.Text);
                            objfb.ETFNo1 = Convert.ToInt32(dr1.Cells["etfno"].Value.ToString());
                            objfb.Istransfer = "SENT";
                            objfb.Trimsdono = 0;
                            objfb.Senderfcy = Common.factoryname;
                           // objfb.Receiverfcy = _FACTORYNAME + "LINE";


                            dt = balfb.insertpoissueddetails("insertpoissueddetails", objfb);
                            if (dt.Rows.Count > 0)
                            {
                                bal.update_true("updaterollno_true", _pkld);

                                _TOTALISSUEDQTY = _TOTALISSUEDQTY + Convert.ToDecimal(dr1.Cells["receivedqty"].Value.ToString());
                                _cnt++;
                            }
                            if (checkBox4.Checked == true)
                            {
                                string _waytype = "";
                                if (rbtbomcontainer.Checked == true) { _waytype = rbtbomcontainer.Text.Trim().ToUpper(); }
                                else if (rbtroadbom.Checked == true) { _waytype = rbtroadbom.Text.Trim().ToUpper(); }

                                objfb = new BO_Add_Fabric();

                                objfb.Date = DateTime.Now;
                                objfb.Drivername = txtdrivername_factory.Text.Trim().ToUpper();
                                objfb.Fromfactoryname = Common.factoryname;
                                objfb.Pkitemid = _pkld;
                                objfb.QTY = Convert.ToInt32(decimal.Round(Convert.ToDecimal(dr1.Cells["receivedqty"].Value.ToString())));
                                objfb.Regid = Common.UserID;
                                objfb.Tofactoryname = txtbomtowhomfacy.Text.Trim().ToUpper();
                                objfb.Waytype = _waytype.ToUpper();
                                objfb.Trimsdono = 0;
                                objfb.PONO1 = TXTPONO.Text.Trim();

                                balfb.INSERT_FBDOITEM("INSERT_FBDOITEM", objfb);

                            }
                        }
                    }


                    //Manage_HistryReport(txtetfno_bom.Text, txtcolor_bom.Text, Convert.ToDecimal(_TOTALISSUEDQTY), TXTPONO.Text.Trim(), Common.Factoryname);
                    Manage_HistryReport_TEMP(txtlpono_bom.Text, txtetfno_bom.Text, txtcolor_bom.Text, Convert.ToDecimal(_TOTALISSUEDQTY), TXTPONO.Text.Trim(), Common.Factoryname);
                    context = new erpdbDataContext();
                    var issuefromreserve = (from x in context.fabricreservefromstockbymerches
                                            where x.bomitemid == Convert.ToInt32(lblbomitemid.Text)
                                            select x).ToList();
                    if (issuefromreserve.Count() > 0)
                    {
                        for (int k = 0; k < issuefromreserve.Count(); k++)
                        {
                            Int32 _ID = Convert.ToInt32(issuefromreserve[k].reservestockid);
                            objfb = new BO_Add_Fabric();

                            objfb.Reserveid = _ID;
                            objfb.Date = DateTime.Now;
                            objfb.QTY = Convert.ToInt32(issuefromreserve[k].reserveqty);
                            objfb.Regid = Common.UserID;
                            objfb.Remark = txtremarkpo.Text.Trim().ToString().ToUpper();

                            balfb.insertfabricreservedfromissued("insertfabricreservedfromissued", objfb);
                            updatestatus(_ID);
                        }
                    }
                    balancestockmanage(Convert.ToInt32(txtlpono_bom.Text), txtetfno_bom.Text, txtcolor_bom.Text.Trim());
                    DataTable stockmanage = new DataTable();
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();

                    stockmanage = balacc.getlpobasebalancefabricbyetfno1("getlpobasebalancefabricbyetfno1", Convert.ToString(txtetfno_bom.Text.Trim()));

                    if (stockmanage.Rows.Count > 0)
                    {
                        for (int j = 0; j < stockmanage.Rows.Count; j++)
                        {
                            string _etfno = string.Empty;
                            string _color = string.Empty;

                            _etfno = stockmanage.Rows[j]["etfno"].ToString();
                            _color = stockmanage.Rows[j]["color"].ToString();
                            string _fcyname = string.Empty;
                            _fcyname = stockmanage.Rows[j]["factoryname"].ToString();
                            decimal _qty = decimal.Zero;
                            Int32 _lpono = 0;
                            _qty = Convert.ToDecimal(stockmanage.Rows[j]["FREE STOCK"].ToString());

                            _lpono = Convert.ToInt32(stockmanage.Rows[j]["lpono"].ToString());

                            balacc.AfterinitializeitemUpdateLPobaseqty("getinitializeitem", _etfno, _color, _qty, _lpono, _fcyname);
                            balacc.AfterinitializeitemUpdateLPobaseqty("AfterinitializeitemUpdateLPobaseqty", _etfno, _color, _qty, _lpono, _fcyname);


                        }
                    }
                    balfb = new BAL_Add_Febric();
                    balfb.truncatetable("truncatetable");
                    bal = new BAL_booking();
                    context = new erpdbDataContext();
                    dt = new DataTable();
                    Int32 _FBDONO = 0;
                    if (checkBox4.Checked == false)
                    {
                        fabricdodetail f = new fabricdodetail()
                        {
                            date = DateTime.Now.ToString("dd/MMM/yyyy"),
                            regid = Common.UserID,
                            remark = txtremark_factory.Text.Trim().ToUpper(),
                            senderfactoryname = Common.Factoryname,
                            towhome = Common.Factoryname + " LINE",
                        };
                        context.fabricdodetails.InsertOnSubmit(f);
                        context.SubmitChanges();
                        _FBDONO = f.fabdonumber;
                        if (f.fabdonumber > 0)
                        {
                            dt = balfb.updategetpoissueddetailsbyzero_factorytofactory("updategetpoissueddetailsbyzero_factorytofactory", Convert.ToInt32(f.fabdonumber), Common.UserID);
                        }
                    }
                    dtmain = new DataTable();
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY");

                    if (checkBox1.Checked == false)
                    {
                        if (DialogResult.Yes == MessageBox.Show("DO YOU WANT PRINT FABRIC VOUCHER ?", "FABRIC VOUCHER ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                        {
                            FABRICPRINTOPTION(_FBDONO);
                        }
                    }
                    //btnsearchstock.PerformClick();

                }
                TXTPONO.Text = ""; chkwithoutpono.Checked = false;
                gvbomissued.DataSource = null;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void FABRICPRINTOPTION(int _FBDONO)
        {
            //System.Data.DataTable dtreport = new System.Data.DataTable();
            //BAL_Add_Febric balfb = new BAL_Add_Febric();
            //dtreport = balfb.poissuedfabricvoucherbyfbdono("poissuedfabricvoucherbyfbdono", _FBDONO);

            //if (dtreport.Rows.Count > 0)
            //{
            //    rptViewer r = new rptViewer();
            //    r.View_Report("NEWFBVOUCHERPRINT", "", dtreport, "L");
            //    r.Show();
            //}
            //else
            //{
            //    MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //}

            System.Data.DataTable dtreport = new System.Data.DataTable();
            BAL_booking bal = new BAL_booking();

            //dtreport = balfb.poissuedfabricvoucherbyfbdono("poissuedfabricvoucherbyfbdono", _FBDONO);
            dtreport = bal.GETFABRICDETAILSBYDONUMBER("poissuedfabricvoucherbyfbdono", Convert.ToInt32(_FBDONO), Common.factoryname);
            if (dtreport.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report("NEWFBVOUCHERPRINT", "", dtreport, "L");
                r.Show();
            }
            else
            {
                MessageBox.Show("Matched Data Not Found......!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private void balancestockmanage(Int32 _lpono, string _etfno, string _color)
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            DataTable dt2 = new DataTable();
            DataTable dt1 = new DataTable();

            dt2 = balfb.updatephysicalqtyupload11("updatephysicalqtyupload11", _etfno, _color, Convert.ToInt32(_lpono));
            if (dt2.Rows.Count > 0)
            {
                //get reserve qty per lpono,etfno,color
                dt1 = balfb.finalqtyupdatestock("finalqtyupdatestock", _etfno, _color, Convert.ToInt32(_lpono));
                if (dt1.Rows[0][0].ToString() != "")
                {
                    balfb.updatephysicalqtyupload1("updatephysicalqtyupload1", Convert.ToInt32(dt2.Rows[0][0].ToString()), Convert.ToDecimal(dt1.Rows[0][0].ToString()));
                }
            }

        }

        private void gvfabbom_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvfabbom.IsCurrentCellDirty)
            {
                gvfabbom.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

        }

        private void gvfabbom_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            DataGridViewRow tblrow = gvfabbom.Rows[e.RowIndex];
            if (tblrow.Cells["reserveqty"].Value.ToString().ToUpper() != "0")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
            }
        }
        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            panel1.Visible = false;
            if (checkBox4.Checked == true)
            {
                panel1.Visible = true;
            }
            else if (checkBox4.Checked == false)
            {
                panel1.Visible = false;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            //roll back from cutting section 
            erpdbDataContext context = new erpdbDataContext();
            string _codexprint = string.Empty;
            Int32 _grvitemid = 0;
            decimal _issuedqty = decimal.Zero;

            if (DialogResult.Yes == MessageBox.Show("You want to ISSUE SAMPLE LENGTH TO MERCHANDISER EURO STOCK ?", "SAMPLE LENGTH ISSUED?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                decimal _BACKQTY = decimal.Zero;
                string _ETFBACK = string.Empty;
                string _COLBACK = string.Empty;
                string _LPONO = string.Empty;

                foreach (DataGridViewRow dr in gvsamplelenght.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                    {

                        _codexprint = (dr.Cells["codexprint"].Value.ToString());
                        _grvitemid = Convert.ToInt32(dr.Cells["pklistuploadid"].Value.ToString());
                        _issuedqty = Convert.ToDecimal(txtsamplelenghtqty.Text);

                        _ETFBACK = dr.Cells["etfno"].Value.ToString().Trim();
                        _COLBACK = dr.Cells["color"].Value.ToString().Trim();
                        _LPONO = dr.Cells["lpono"].Value.ToString().Trim();

                        var updatepackinglist = (from x in context.packinglistuploadeddetails
                                                 where x.pklistuploadid == _grvitemid
                                                 select x).ToList();
                        if (updatepackinglist.Count() > 0)
                        {
                            foreach (packinglistuploadeddetail p in updatepackinglist)
                            {
                                p.isactive = true;
                                p.receivedqty = p.receivedqty - _issuedqty;
                                context.SubmitChanges();
                            }

                            var updatestock = (from x in context.fabricstoredetails
                                               where x.etfno == updatepackinglist[0].etfno && x.color == updatepackinglist[0].color && x.lpono == Convert.ToInt32(updatepackinglist[0].lpono)
                                               select x).ToList();

                            if (updatestock.Count() > 0)
                            {
                                foreach (fabricstoredetail f1 in updatestock)
                                {
                                    f1.qty = updatestock[0].qty - _issuedqty;
                                    f1.amteffectedinusd = updatestock[0].amteffectedinusd + (_issuedqty * updatestock[0].unitpriceusd);
                                    f1.amteffectedinaed = updatestock[0].amteffectedinaed + ((_issuedqty * updatestock[0].unitpriceusd) * Convert.ToDecimal(3.675));

                                    context.SubmitChanges();

                                }

                            }

                        }
                    }

                }
                Manage_HistryReport_TEMP(_LPONO, _ETFBACK, _COLBACK, Convert.ToDecimal(_issuedqty), txtsampleid.Text.Trim(), "EURO");
                //Manage_HistryReport_BACK(_ETFBACK, _COLBACK, Convert.ToDecimal(_BACKQTY), textBox8.Text.Trim(), "EURO");

                MessageBox.Show("STOCK UPDATE SUCCESSFULLY", "EURO STOCK ", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void gvsamplelenght_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvsamplelenght.IsCurrentCellDirty)
            {
                gvsamplelenght.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void txtcompanyrollno_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtcompanyrollno_KeyDown(object sender, KeyEventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            if (e.KeyCode == Keys.Enter)
            {
                var updatepackinglist = (from x in context.packinglistuploadeddetails
                                         where x.codex == txtcompanyrollno.Text.Trim()
                                         select x).ToList();

                if (updatepackinglist.Count() > 0)
                {
                    gvsamplelenght.DataSource = updatepackinglist;

                }

            }
        }

        private void txtrollbackfromcuttingsection_TextChanged(object sender, EventArgs e)
        {

        }

        private void BTNCOMMONSTOCKISSUED_Click(object sender, EventArgs e)
        {
            //issued from bomlist

            Int32 _pkld = 0;
            Int32 _cnt = 0;
            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            string _invoicenam = string.Empty;
            decimal _TOTALISSUEDQTY = decimal.Zero;
            decimal _conversionvalue = decimal.Zero;
            decimal _unitprice = decimal.Zero;
            string _FACTORYNAME = string.Empty;


            try
            {
                if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO ISSUED COMMON FABRIC ?", "STOCK RECORD?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {


                    var chkitem = (from x in context.fabricstoredetails
                                   where x.etfno == txtetfno_bom.Text.Trim() && x.color == txtcolor_bom.Text.Trim() && x.lpono == Convert.ToInt32(txtlpono_bom.Text.Trim())
                                   select x).ToList();
                    if (chkitem.Count() > 0)
                    {


                        int i = 0;
                        foreach (DataGridViewRow dr in gvbomissued.Rows)
                        {
                            if (dr.Cells[0].Value != null)
                            {
                                i = i + 1;
                            }
                        }

                        foreach (DataGridViewRow dr1 in gvbomissued.Rows)
                        {
                            if ((Convert.ToBoolean(dr1.Cells[0].Value)) == true)
                            {
                                _pkld = Convert.ToInt32(dr1.Cells["pklistuploadid"].Value);
                                dt = bal.Getsubcategorynamebyid("selectepklistbyid", _pkld);

                                _invoicenam = dt.Rows[0]["invoiceno"].ToString();

                                if (dt.Rows.Count > 0)
                                {
                                    _conversionvalue = Common.Get_currencyconversion("USD");
                                    if (dt.Rows[0]["unitprice"].ToString() != "")
                                    {
                                        _conversionvalue = _conversionvalue * Convert.ToDecimal(dt.Rows[0]["unitprice"].ToString());
                                        _unitprice = Convert.ToDecimal(dt.Rows[0]["unitprice"].ToString());
                                    }
                                    else
                                    {
                                        _conversionvalue = _conversionvalue * Convert.ToDecimal(0);
                                        _unitprice = 0;
                                    }

                                    if (checkBox4.Checked == true)
                                    {
                                        _FACTORYNAME = "UGF";
                                    }
                                    else if (checkBox4.Checked == false)
                                    {
                                        _FACTORYNAME = "EURO";
                                    }
                                    App_Code.poissueddetail p = new garment_erp2.App_Code.poissueddetail()
                                    {
                                        brandname = "",
                                        factoryname = _FACTORYNAME,
                                        isactive = true,
                                        pono = Convert.ToInt32(TXTPONO.Text),
                                        issueddate = DateTime.Now.ToString("MM/dd/yyyy"),
                                        issuedqty = Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString()),
                                        issuedroll = Convert.ToInt32(dt.Rows[0]["rollno"].ToString()),
                                        regid = Common.UserID,
                                        username = Common.Username1,
                                        unitqty = dt.Rows[0]["uniteqty"].ToString(), //getdetails[0].uniteqty,
                                        unitpriceused = _unitprice,
                                        remark = txtremark_bomlist.Text.Trim().ToUpper(),
                                        datetime = DateTime.Now,
                                        totalusd = (Convert.ToDecimal(_unitprice) * Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString()))),

                                        //unitpriceaed = _conversionvalue,
                                        //totalaed = (Convert.ToDecimal(_conversionvalue) * Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString())),
                                        codex = dt.Rows[0]["codex"].ToString(), //getdetails[0].codex,
                                        color = dt.Rows[0]["color"].ToString(), //getdetails[0].color.ToUpper(),
                                        etfno = Convert.ToInt32(dt.Rows[0]["etfno"].ToString()),
                                    };
                                    context.poissueddetails.InsertOnSubmit(p);
                                    context.SubmitChanges();

                                    bal.update_true("updaterollno_true", _pkld);

                                    _TOTALISSUEDQTY = _TOTALISSUEDQTY + Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString());
                                    _cnt++;

                                    if (checkBox4.Checked == true)
                                    {
                                        string _waytype = "";
                                        if (rbtbomcontainer.Checked == true) { _waytype = rbtbomcontainer.Text.Trim().ToUpper(); }
                                        else if (rbtroadbom.Checked == true) { _waytype = rbtroadbom.Text.Trim().ToUpper(); }

                                        App_Code.fabricdoitemdetail d = new fabricdoitemdetail()
                                        {
                                            datetime = DateTime.Now,
                                            drivername = txtdrivername_factory.Text.Trim().ToUpper(),
                                            fromfactoryname = Common.Factoryname,
                                            grvitemid = _pkld,

                                            isactive = true,
                                            pono = TXTPONO.Text.Trim(),
                                            qty = Convert.ToInt32(decimal.Round(Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString()))),
                                            regid = Common.UserID,
                                            tofactoryname = txtbomtowhomfacy.Text.Trim().ToUpper(),
                                            waytype = _waytype,
                                            trimsdono = 0,

                                        };
                                        context.fabricdoitemdetails.InsertOnSubmit(d);
                                        context.SubmitChanges();
                                    }
                                }
                            }
                        }


                        Manage_HistryReport(txtetfno_bom.Text, txtcolor_bom.Text, Convert.ToDecimal(_TOTALISSUEDQTY), TXTPONO.Text.Trim(), "EURO");
                        Manage_HistryReport_TEMP_NEW(txtlpono_bom.Text, txtetfno_bom.Text, txtcolor_bom.Text, Convert.ToDecimal(_TOTALISSUEDQTY), TXTPONO.Text.Trim(), _FACTORYNAME);

                        //var updatefstocklist = (from x in context.fabricstoredetails
                        //                        where x.etfno == txtetfno_bom.Text.Trim() && x.color == txtcolor_bom.Text.Trim() && x.lpono == Convert.ToInt32(txtlpono_bom.Text.Trim())
                        //                        select x).ToList();
                        //if (updatefstocklist.Count() > 0)
                        //{
                        //    foreach (App_Code.fabricstoredetail fs in updatefstocklist)
                        //    {
                        //        fs.qty = fs.qty - _TOTALISSUEDQTY;
                        //        context.SubmitChanges();

                        //    }
                        //}

                        decimal _actualissuedfromstock = decimal.Zero;
                        decimal _reservebomqty = decimal.Zero;

                        if (checkBox4.Checked == true)
                        {

                            fabricdodetail f = new fabricdodetail()
                            {
                                date = DateTime.Now.ToString("dd/MMM/yyyy"),
                                regid = Common.UserID,
                                remark = txtremark_factory.Text.Trim().ToUpper(),
                                senderfactoryname = Common.Factoryname,
                                towhome = txtreceiver_factory.Text.Trim().ToUpper(),
                            };
                            context.fabricdodetails.InsertOnSubmit(f);
                            context.SubmitChanges();

                            if (f.fabdonumber > 0)
                            {
                                dt = bal.updategetpoissueddetailsbyzero_factorytofactory("updategetpoissueddetailsbyzero_factorytofactory", Convert.ToInt32(f.fabdonumber));
                            }
                        }

                        MessageBox.Show("DATA ENTERED SUCCESSFULLY");
                        btnsearchstock.PerformClick();
                    }
                    else
                    {
                        MessageBox.Show("MAIN STOCK AND PACKING LIST ITEM MISS MATCH");

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void chkwithoutpono_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {



        }

        private void button10_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            erpdbDataContext context = new erpdbDataContext();
            DataTable dt = new DataTable();
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            if (checkBox4.Checked == true)
            {

                fabricdodetail f = new fabricdodetail()
                {
                    date = DateTime.Now.ToString("dd/MMM/yyyy"),
                    regid = Common.UserID,
                    remark = txtremark_factory.Text.Trim().ToUpper(),
                    senderfactoryname = Common.Factoryname,
                    towhome = txtreceiver_factory.Text.Trim().ToUpper(),
                };
                context.fabricdodetails.InsertOnSubmit(f);
                context.SubmitChanges();

                if (f.fabdonumber > 0)
                {
                    dt = bal.updategetpoissueddetailsbyzero_factorytofactory("updategetpoissueddetailsbyzero_factorytofactory", Convert.ToInt32(f.fabdonumber));
                    //balfb.updategetpoissueddetailsbyzero_factorytofactory("updategetpoissueddetailsbyzero_factorytofactory", Convert.ToInt32(f.fabdonumber));
                    balfb.updategetpoissueddetailsbyzero_factorytofactory("updategetpoissueddetailsbyzero_factorytofactory", Convert.ToInt32(f.fabdonumber), Common.UserID);
                }


                if (DialogResult.Yes == MessageBox.Show("DO YOU WANT PRINT FABRIC VOUCHER ?", "FABRIC VOUCHER ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    FABRICPRINTOPTION(f.fabdonumber);
                }
            }
        }

        private void tabPage5_Click(object sender, EventArgs e)
        {

        }

        private void gvrollbackstock_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvrollbackstock.IsCurrentCellDirty)
            {
                gvrollbackstock.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void textBox8_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                BAL_Add_Febric balfb = new BAL_Add_Febric();
                dt = balfb.GetPobaseIssuedFabricList("GetPobaseIssuedFabricList", textBox8.Text.Trim(), Common.factoryname);
                if (dt.Rows.Count > 0)
                {
                    gvrollbackstock.DataSource = dt;
                    Common.gridcolor2(gvrollbackstock);

                }
                else
                {
                    MessageBox.Show("DETAILS NOT FOUND,PLEASE CHECK PACKING LIST DETAILS");
                    textBox8.Focus();
                }
            }
        }
    }
}
