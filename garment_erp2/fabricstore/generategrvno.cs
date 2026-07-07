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
    public partial class generategrvno : Form
    {
        public generategrvno()
        {
            InitializeComponent();
        }

        private void generategrvno_Load(object sender, EventArgs e)
        {
            btngenerategrvno.Enabled = false;
            BIND_INVOICENO();
        }
        private void BIND_INVOICENO()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.Getpklist("getpklistbyinvoiceonly");
            if (dt.Rows.Count > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    loc1.Insert(i, dt.Rows[i]["invoicereferenceno"].ToString());
                    txtgrvno.AutoCompleteCustomSource = loc1;
                }
            }
            else { txtgrvno.AutoCompleteCustomSource.Clear(); }

        }

        private void txtgrvno_TextChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            gvfabricprint.DataSource = null;
            if (txtgrvno.Text.Trim() != "")
            {
                dt1 = bal.getcolorwiseqty1("getfabricgrvdetails", (txtgrvno.Text.Trim().ToUpper()));
                if (dt1.Rows.Count > 0)
                {
                    gvfabricprint.DataSource = dt1;

                }
            }
            else { MessageBox.Show("Required Grv No !", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information); txtgrvno.Text = ""; txtgrvno.Focus(); }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            gvfabricprint.DataSource = null;
            if (txtgrvno.Text.Trim() != "")
            {
                dt1 = bal.getcolorwiseqty1("getfabricgrvdetails", (txtgrvno.Text.Trim().ToUpper()));
                if (dt1.Rows.Count > 0)
                {
                    gvfabricprint.DataSource = dt1;
                    Common.gridcolor1(gvfabricprint);
                }
            }
            else { MessageBox.Show("Required Grv No !", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information); txtgrvno.Text = ""; txtgrvno.Focus(); }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtgrvno.Text = ""; txtgrvno.Focus();
        }
        public void Manage_HistryReport_TEMP(Int32 _grvno)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var getdetailsbygrvno = (from x in context.fabricstoredetails
            //                         where x.grvno == _grvno
            //                         select x).ToList();
            DataTable availablestock = new DataTable();
            BAL_booking bal = new BAL_booking();
            availablestock = bal.IU_fabricdetails("getgrvfabric", txtgrvno.Text);

            if (availablestock.Rows.Count > 0)
            {
                for (int k = 0; k < availablestock.Rows.Count; k++)
                {

                    temp_fabricetfhistryreport TEMP = new temp_fabricetfhistryreport()
                    {
                        inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),
                        color = availablestock.Rows[k]["color"].ToString().Trim().ToUpper(),
                        etfno = availablestock.Rows[k]["etfno"].ToString().Trim().ToUpper(),
                        //getdetailsbygrvno[k].etfno.Trim().ToString(),
                        factoryname = Common.Factoryname,
                        inhouseqty = availablestock.Rows[k]["qty"].ToString().Trim().ToUpper(),
                        pono = "-",
                        issuedqty = "0",
                        lpono = availablestock.Rows[k]["lpono"].ToString().Trim().ToUpper(),
                        regid = Common.UserID,
                        creaditfactoryname = Common.Factoryname,
                        debitfactoryname = Common.Factoryname,
                         

                    };
                    context.temp_fabricetfhistryreports.InsertOnSubmit(TEMP);
                    context.SubmitChanges();
                }
            }
        }
        public void updategrvno(string _invoiceno, Int32 _grvno)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.SUMMARYREPORT_getcutpcslayorder("updategrvnointoinvoiceno", _invoiceno, _grvno);

        }
        private bool Validation_GRVNO()
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            bool flag = false;

            try
            {

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.getbasicetfdetailsbyetfno("CHECKGRVNOBYINVOICENO", txtgrvno.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Dear " + Common.Username1 + " Not Allow To Generate GRV Voucher Because Invoice No ALREADY GENERATED ON " + dt.Rows[0]["date"].ToString() + "BY " + dt.Rows[0]["USERNAME"].ToString() + "- GRV NO : " + dt.Rows[0]["GRVNO"].ToString() + ", Kindly Contact Authorized Person ", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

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
        private bool Validation_LOCKED()
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            bool flag = false;

            try
            {

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.getbasicetfdetailsbyetfno("getgrvgeneratedorno", txtgrvno.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    flag = true;

                    if (Validation_GRVNO().Equals(true))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                    }
                }
                else
                {
                    MessageBox.Show("Dear " + Common.Username1 + " Not Allow To Generate GRV Voucher Because Invoice No Locked ,Kindly Contact Authorized Person ", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    flag = false;

                    bal = new BAL_booking();
                    DataTable stockupdate = new DataTable();
                    stockupdate = null;
                    stockupdate = bal.getbasicetfdetailsbyetfno("updatelockedstatus", txtgrvno.Text.Trim());
                }

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void btngenerategrvno_Click(object sender, EventArgs e)
        {

            if (Validation_LOCKED().Equals(true))
            {
                //generate grvno
                string _bookingstatus = "";
                string _brandname = "";
                string _username = "";
                BAL_booking bal = new BAL_booking();
                DataTable dtfabr = new DataTable();
                DataTable dt = new DataTable();
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                dt = null;
                //dt = bal.getcolorwiseqty1("getcolorwiseqty111", txtgrvno.Text);
                dt = bal.SUMMARYREPORT_waist("getgrvfabric_NEW", txtgrvno.Text);

                if (dt.Rows.Count > 0)
                {

                    decimal _conversionvalue = decimal.Zero;

                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        DataTable dts = new DataTable();

                        dtfabr = bal.IU_fabricdetails_GRV("getfabricpurhcasedetailsbylpono", Convert.ToInt32(dt.Rows[j]["lpono"].ToString()), dt.Rows[j]["ETFNO"].ToString(), dt.Rows[j]["COLOR"].ToString());
                        dts = bal.IU_fabricdetails("getbrandnameandstatus", dt.Rows[j]["lpono"].ToString());

                        if (dts.Rows.Count > 0)
                        {
                            _bookingstatus = dts.Rows[0]["bookingstatus"].ToString();
                            _brandname = dts.Rows[0]["brandname"].ToString();
                            _username = dts.Rows[0]["username"].ToString();
                        }
                        else
                        {
                            _bookingstatus = "FORCAST BOOKING";
                            _brandname = "NONE";
                            _username = "INOKA";
                        }
                        if (dtfabr.Rows.Count > 0)
                        {
                            if (dtfabr.Rows[0]["currencyname"].ToString() == "AED")
                            {
                                _conversionvalue = Convert.ToDecimal(3.675);
                            }
                            else
                            {
                                _conversionvalue = Common.Get_currencyconversion_fabric(dtfabr.Rows[0]["currencyname"].ToString());
                                _conversionvalue = _conversionvalue * Convert.ToDecimal(dtfabr.Rows[0]["inusedunitprice"].ToString());
                            }
                        }
                        App_Code.fabricstoredetail f = new garment_erp2.App_Code.fabricstoredetail()
                        {
                            date = DateTime.Now.ToString("dd/MMM/yyyy"),
                            etfno = dt.Rows[j]["etfno"].ToString().Trim(),
                            color = dt.Rows[j]["color"].ToString().Trim(),
                            qty = Convert.ToDecimal(dt.Rows[j]["qty"].ToString()),
                            noofrolls = Convert.ToInt32(dt.Rows[j]["rollno"].ToString()),
                            lpono = Convert.ToInt32(dt.Rows[j]["lpono"].ToString()),
                            invoiceno = dt.Rows[j]["invoicereferenceno"].ToString(),
                            grvno = 0,
                            Ages = "",
                            reserveqty = "0",
                            factoryname = Common.Factoryname,
                            fyear = DateTime.Now.Year.ToString(),
                            isontheway = "NO",
                            username = Common.Username1,
                            unitqty = dt.Rows[j]["unitinqty"].ToString(),
                            unitpriceusd = Convert.ToDecimal(_conversionvalue),
                            //bookno = Convert.ToString(dt.Rows[j]["bookno"].ToString()),
                            composition = dtfabr.Rows[0]["composition"].ToString(),
                            purchaseusername = _username, //dt.Rows[j]["username"].ToString(),
                            status = _bookingstatus, //dt.Rows[j]["bookingstatus"].ToString(),
                            weight = dtfabr.Rows[0]["weight"].ToString(),
                            brandname = _brandname,  //dt.Rows[j]["brandname"].ToString(),
                            onethewayqty = "0",
                            amteffectedinusd = Convert.ToDecimal(_conversionvalue) * Convert.ToDecimal(dt.Rows[j]["qty"].ToString()),
                            amteffectedinaed = (Convert.ToDecimal(_conversionvalue) * Convert.ToDecimal(dt.Rows[j]["qty"].ToString())) * (Convert.ToDecimal(3.675)),
                            unitpriceaed = _conversionvalue,
                            //location = dt.Rows[j]["location"].ToString(),
                        };
                        context.fabricstoredetails.InsertOnSubmit(f);
                        context.SubmitChanges();
                        //updatebomstaus(Convert.ToInt32(dt.Rows[j]["bookitemid"].ToString()));

                        DataTable onthewaydt = new DataTable();
                        onthewaydt = null;
                        onthewaydt = bal.SUMMARYREPORT1("ONTHEWAYQTY_GRV", Convert.ToInt32(dt.Rows[j]["lpono"].ToString()), dt.Rows[j]["etfno"].ToString(), dt.Rows[j]["color"].ToString());

                        if (onthewaydt.Rows.Count > 0)
                        {
                            MANAGE_ONTHEWAYQTY(f.fstockid, Convert.ToInt32(onthewaydt.Rows[0]["RESERVEQTY"].ToString()));
                        }
                    }
                    App_Code.grvnogenerated g = new garment_erp2.App_Code.grvnogenerated()
                    {
                        date = DateTime.Now.ToString("dd/MMM/yyyy"),
                        fyear = DateTime.Now.Year.ToString(),
                        invoicereferenceno = txtgrvno.Text.ToUpper(),
                        regid = Common.UserID,
                    };

                    context.grvnogenerateds.InsertOnSubmit(g);
                    context.SubmitChanges();
                    if (g.grvno > 0)
                    {
                        Manage_HistryReport_TEMP(g.grvno);
                        updategrvno(txtgrvno.Text.Trim(), g.grvno);

                        var getstock = (from x in context.fabricstoredetails
                                        where x.invoiceno == txtgrvno.Text.Trim().ToUpper()
                                        select x).ToList();
                        if (getstock.Count() > 0)
                        {

                            for (Int32 k = 0; k < dt.Rows.Count; k++)
                            {
                                var updatebom = (from x in context.createbomdetails
                                                 where ((x.lpono == dt.Rows[k]["lpono"].ToString()) && (x.etfno == dt.Rows[k]["etfno"].ToString()) && (x.color == dt.Rows[k]["color"].ToString()))
                                                 select x).ToList();
                                if (updatebom.Count() > 0)
                                {
                                    foreach (App_Code.createbomdetail c in updatebom)
                                    {
                                        c.status = "IN HOUSE";
                                        c.invoiceno = txtgrvno.Text.Trim().ToUpper();
                                        c.grvno = g.grvno.ToString();
                                        c.grvdate = g.date.ToString();
                                        context.SubmitChanges();
                                    }
                                }

                                var updatebom1 = (from x in context.fabricpurchaseitemorderlists
                                                  where ((x.lpono == Convert.ToInt32(dt.Rows[k]["lpono"].ToString())) && (x.etfno == dt.Rows[k]["etfno"].ToString()) && (x.color == dt.Rows[k]["color"].ToString()))
                                                  select x).ToList();
                                if (updatebom1.Count() > 0)
                                {
                                    foreach (App_Code.fabricpurchaseitemorderlist c in updatebom1)
                                    {
                                        c.fabstatus = "IN HOUSE";
                                        context.SubmitChanges();
                                    }
                                }
                            }
                        }
                        fabricavaileblestock(g.grvno);

                        // BAL_booking bal = new BAL_booking();

                        DataTable dtetfhis = new DataTable();
                        DataTable chkdtetfhis = new DataTable();
                        dtetfhis = bal.getcolorwiseqty1("getcolorwiseqty11", txtgrvno.Text.Trim());

                        if (dtetfhis.Rows.Count > 0)
                        {
                            for (int k = 0; k < dtetfhis.Rows.Count; k++)
                            {
                                chkdtetfhis = bal.getbomdetailsbybookandpowise("CHKgetetfhistrydetails_new", dtetfhis.Rows[k]["ETFNO"].ToString(), dtetfhis.Rows[k]["COLOR"].ToString());

                                //chkdtetfhis = bal.getbomdetailsbybookandpowise("CHKgetetfhistrydetails_new", dtetfhis.Rows[k]["ETFNO"].ToString(), dtetfhis.Rows[k]["COLOR"].ToString());
                                if (chkdtetfhis.Rows.Count > 0)
                                {
                                    try
                                    {
                                        App_Code.fabricetfhistryreport fm = new fabricetfhistryreport()
                                        {

                                            inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),
                                            color = dtetfhis.Rows[k]["color"].ToString(),
                                            etfno = dtetfhis.Rows[k]["etfno"].ToString(),
                                            factoryname = Common.Factoryname,
                                            issuedqty = decimal.Zero,
                                            lpono = Convert.ToInt32(dtetfhis.Rows[k]["lpono"].ToString()),
                                            pono = "null",
                                            regid = Common.UserID,
                                            inhouseqty = Convert.ToDecimal(dtetfhis.Rows[k]["qty"].ToString()),
                                            balanceqty = Convert.ToDecimal(chkdtetfhis.Rows[0]["balanceqty"].ToString()) + Convert.ToDecimal(dtetfhis.Rows[k]["qty"].ToString()),
                                            totalrolls = Convert.ToInt32(dtetfhis.Rows[k]["rollno"].ToString()),

                                        };
                                        context.fabricetfhistryreports.InsertOnSubmit(fm);
                                        context.SubmitChanges();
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
                                        App_Code.fabricetfhistryreport fm = new fabricetfhistryreport()
                                        {

                                            inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),
                                            color = dtetfhis.Rows[k]["color"].ToString(),
                                            etfno = dtetfhis.Rows[k]["etfno"].ToString(),
                                            factoryname = Common.Factoryname,
                                            issuedqty = decimal.Zero,
                                            lpono = Convert.ToInt32(dtetfhis.Rows[k]["lpono"].ToString()),
                                            pono = "null",
                                            regid = Common.UserID,
                                            inhouseqty = Convert.ToDecimal(dtetfhis.Rows[k]["qty"].ToString()),
                                            balanceqty = Convert.ToDecimal(dtetfhis.Rows[k]["qty"].ToString()),
                                            totalrolls = Convert.ToInt32(dtetfhis.Rows[k]["rollno"].ToString()),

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
                        }

                        MessageBox.Show(g.grvno + "    GRV NUMBER GENERATED ,STOCK UPDATED, PLEASE CHECK STOCK!", "stock", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        gvfabricprint.DataSource = null;
                        //}
                    }
                }
                else
                {
                    MessageBox.Show("PACKING LIST DETAILS NOT FOUND,PLEASE CHECK PACKING LIST REPORT AND CONTACT FABRIC DEPT.", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void MANAGE_ONTHEWAYQTY(Int32 _stockid, Int32 _reserveqty)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); dt = null;

            var getdetailsbygrvno = (from x in context.fabricstoredetails
                                     where x.fstockid == _stockid
                                     select x).ToList();
            if (getdetailsbygrvno.Count() > 0)
            {
                for (int k = 0; k < getdetailsbygrvno.Count(); k++)
                {
                    foreach (fabricstoredetail fs in getdetailsbygrvno)
                    {
                        fs.qty = fs.qty - _reserveqty;
                        if (fs.qty <= decimal.Zero) { fs.qty = 0; fs.amteffectedinaed = decimal.Zero; fs.amteffectedinusd = decimal.Zero; }
                        context.SubmitChanges();
                    }
                }
            }
        }

        private void fabricavaileblestock(int p)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getdetailsbygrvno = (from x in context.fabricstoredetails
                                     where x.grvno == p
                                     select x).ToList();
            if (getdetailsbygrvno.Count() > 0)
            {
                for (int k = 0; k < getdetailsbygrvno.Count(); k++)
                {
                    var updateavaileblestock = (from x in context.fabricitemavailablestocklists
                                                where (x.etfno == getdetailsbygrvno[k].etfno.Trim()) && (x.color == getdetailsbygrvno[k].color.Trim())
                                                select x).ToList();
                    if (updateavaileblestock.Count() > 0)
                    {
                        foreach (fabricitemavailablestocklist f in updateavaileblestock)
                        {
                            f.physicalqty = f.physicalqty + Convert.ToDecimal(getdetailsbygrvno[0].qty);
                            f.onthewayqty = f.onthewayqty - Convert.ToDecimal(getdetailsbygrvno[0].qty);

                            if (f.onthewayqty <= 0)
                            {
                                f.onthewayqty = decimal.Zero;
                            }
                            context.SubmitChanges();
                        }

                    }
                    else
                    {
                        App_Code.fabricitemavailablestocklist fm = new fabricitemavailablestocklist()
                        {
                            physicalqty = Convert.ToDecimal(getdetailsbygrvno[0].qty),
                            etfno = getdetailsbygrvno[k].etfno.Trim(),
                            color = getdetailsbygrvno[k].color.Trim(),
                        };
                        context.fabricitemavailablestocklists.InsertOnSubmit(fm);
                        context.SubmitChanges();
                    }
                }
            }
        }
        private void updatebomstaus(int p)
        {
            throw new NotImplementedException();
        }

        private void updatestockgrvno(int p)
        {
            throw new NotImplementedException();
        }

        private void gvfabricprint_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvfabricprint.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvfabricprint.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            label1.Text = "Sum: " + sumNumbers.ToString();
            lbltotal.Text = "Total Selected: " + gvfabricprint.SelectedCells.Count.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvfabricprint.Rows)
            {

                dr.Cells[0].Value = true;
                btngenerategrvno.Enabled = true;

            }

        }

        private void gvfabricprint_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (Validation_LOCKED().Equals(true))
            {
                //generate grvno
                string _bookingstatus = "";
                string _brandname = "";
                string _username = "";
                BAL_booking bal = new BAL_booking();
                DataTable dtfabr = new DataTable();
                DataTable dt = new DataTable();
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                dt = null;
                //dt = bal.getcolorwiseqty1("getcolorwiseqty111", txtgrvno.Text);
                dt = bal.SUMMARYREPORT_waist("getgrvfabric_NEW111", txtgrvno.Text);

                if (dt.Rows.Count > 0)
                {

                    decimal _conversionvalue = decimal.Zero;

                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        DataTable dts = new DataTable();


                        App_Code.fabricstoredetail f = new garment_erp2.App_Code.fabricstoredetail()
                        {
                            date = DateTime.Now.ToString("dd/MMM/yyyy"),
                            etfno = dt.Rows[j]["etfno"].ToString(),
                            color = dt.Rows[j]["color"].ToString(),
                            qty = Convert.ToDecimal(dt.Rows[j]["qty"].ToString()),
                            noofrolls = Convert.ToInt32(dt.Rows[j]["rollno"].ToString()),
                            lpono = Convert.ToInt32(dt.Rows[j]["lpono"].ToString()),
                            invoiceno = dt.Rows[j]["invoicereferenceno"].ToString(),
                            grvno = 0,
                            Ages = "",
                            reserveqty = "0",
                            factoryname = Common.Factoryname,
                            fyear = DateTime.Now.Year.ToString(),
                            isontheway = "NO",
                            username = Common.Username1,
                            unitqty = dt.Rows[j]["unitinqty"].ToString(),
                            unitpriceusd = decimal.Zero,
                            //bookno = Convert.ToString(dt.Rows[j]["bookno"].ToString()),
                            composition = dt.Rows[j]["composition"].ToString(),
                            purchaseusername = "JAI SIR", //dt.Rows[j]["username"].ToString(),
                            status = "", //dt.Rows[j]["bookingstatus"].ToString(),
                            brandname = "POLICE TROUSER",  //dt.Rows[j]["brandname"].ToString(),
                            onethewayqty = "0",
                            amteffectedinusd = decimal.Zero,
                            amteffectedinaed = decimal.Zero,
                            unitpriceaed = decimal.Zero,
                            //location = dt.Rows[j]["location"].ToString(),
                        };
                        context.fabricstoredetails.InsertOnSubmit(f);
                        context.SubmitChanges();

                    }
                    App_Code.grvnogenerated g = new garment_erp2.App_Code.grvnogenerated()
                    {
                        date = DateTime.Now.ToString("dd/MMM/yyyy"),
                        fyear = DateTime.Now.Year.ToString(),
                        invoicereferenceno = txtgrvno.Text.ToUpper(),
                        regid = Common.UserID,
                    };

                    context.grvnogenerateds.InsertOnSubmit(g);
                    context.SubmitChanges();
                    if (g.grvno > 0)
                    {
                        Manage_HistryReport_TEMP(g.grvno);
                        updategrvno(txtgrvno.Text.Trim(), g.grvno);



                        MessageBox.Show(g.grvno + "    GRV NUMBER GENERATED ,STOCK UPDATED, PLEASE CHECK STOCK!", "stock", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        gvfabricprint.DataSource = null;
                        //}
                    }
                }
                else
                {
                    MessageBox.Show("PACKING LIST DETAILS NOT FOUND,PLEASE CHECK PACKING LIST REPORT AND CONTACT FABRIC DEPT.", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void lbltotal_Click(object sender, EventArgs e)
        {

        }
    }
}
