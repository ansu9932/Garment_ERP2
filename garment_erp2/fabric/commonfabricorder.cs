using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;

namespace garment_erp2.fabric
{
    public partial class commonfabricorder : Form
    {
        public commonfabricorder()
        {
            InitializeComponent();
        }

        private void commonfabricorder_Load(object sender, EventArgs e)
        {
            bind_bank();
            BIND_CURRENCYNAME();
            bind_fcyname();
            Bind_Supplier();
            textBox3.Text = Common.Factoryname;
            ddlcommonreferencetype.SelectedIndex = 0;
        }

        private void Bind_Supplier()
        {

            BO_Add_Supplierdetail objsup = new BO_Add_Supplierdetail();
            BAL_Add_Supplierdetail balsup = new BAL_Add_Supplierdetail();
            DataTable dt = new DataTable();
            dt = balsup.selectall("selectall", objsup);

            if (dt.Rows.Count > 0)
            {

                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i]["suppliername"].ToString());

                }

                txtsuppliername.AutoCompleteCustomSource = loc1;

            }
            else { txtsuppliername.AutoCompleteCustomSource.Clear(); }
        }
        private void bind_bank()
        {

        }

        private void BIND_CURRENCYNAME()
        {
            erpdbDataContext context = new erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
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
        private void bind_fcyname()
        {
            //erpdbDataContext context = new erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
            //var all = (from x in context.factorydetails
            //           select new
            //           {
            //               x.factoryname,
            //               x.fcyid
            //           }).ToList();
            //ddlfactoryname.DataSource = all;
            //ddlfactoryname.DisplayMember = "factoryname";
            //ddlfactoryname.ValueMember = "fcyid";

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void dptfrom_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //GENERATE LPO NO

            Common c = new Common();
            erpdbDataContext context = new erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO GENERATE FORCAST PURCHASE ORDER.., ?", "Alert?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                Int32 _lpoitemid = 0;
                string _piReferenceNo = "";
                string _invoiceNo = "";
                if (ddlcommonreferencetype.Text == "Invoice No")
                {
                    _invoiceNo = txtcommonreferenceno.Text.Trim().ToUpper();
                }
                else
                {
                    _piReferenceNo = txtcommonreferenceno.Text.Trim().ToUpper();
                }
                foreach (DataGridViewRow dr in gvgeneratelpo.Rows)
                {

                    App_Code.fabricpurchaseorderlist f = new garment_erp2.App_Code.fabricpurchaseorderlist()
                    {

                        supplierid = Common.GetSupplierid(txtsuppliername.Text.ToString()),
                        fyear = DateTime.Now.Year.ToString(),
                        importregid = 0,
                        importusername = "NULL",
                        piintodate = "NULL",
                        pisailingdate = "NULL",
                        pireferenceno = _piReferenceNo,
                        invrefno = _invoiceNo,
                        shipby = textBox8.Text,
                        importsectionexpecteddate = "null",
                        //composition = txtcomposition.Text.ToUpper(),
                        regid = Common.UserID, //Convert.ToInt32(Session["UserID"].ToString()),
                        date = DateTime.Now.ToString("dd/MMM/yyyy"),
                        bookno = 0,
                        //factoryid = Convert.ToInt32(ddlfactoryname.SelectedValue.ToString()),
                        factoryname = Common.Factoryname,
                        finaldestination = textBox6.Text.Trim().ToUpper(),
                        finishingref = txtfinishingreference.Text.Trim(),
                        handloomref = txthandloomref.Text.Trim(),
                        istestedreport = rbtyes.Text,
                        partialshipment = ddlpartialshipment.Text,
                        //paymentcode = .Text.ToUpper(),
                        priceoption = ddlpriceoption.Text,
                        ttpayment = txtttpayment.Text,
                        handfeelref = txthandloomref.Text,
                        bankname = ddlbankname.Text,
                        //bankid = Convert.ToInt32(ddlbankname1.SelectedValue.ToString()),
                        portofdischarge = ddlportofdischarge.Text,
                        username = Common.username,
                        approvedby = txtapprovedbywhome.Text.Trim().ToUpper(),
                        IsApproved = false,
                        isimportdept = false,

                    };
                    context.fabricpurchaseorderlists.InsertOnSubmit(f);
                    context.SubmitChanges();
                    _lpono = f.lpono;
                }
            }

            var updatelpono = (from x in context.fabricpurchaseitemorderlists
                               where x.lpono == 0 && x.fabstatus == "UNDER MILL"
                               select x).ToList();
            if (updatelpono.Count() > 0)
            {
                foreach (App_Code.fabricpurchaseitemorderlist fm in updatelpono)
                {
                    fm.lpono = _lpono;
                    context.SubmitChanges();
                }
            }

            fabricpudateavailableqty(Convert.ToInt32(_lpono));

            MessageBox.Show(_lpono + " LPO NO GENERATED", "purchase no", MessageBoxButtons.OK, MessageBoxIcon.Information);
            gvgeneratelpo.DataSource = null;


        }
        private void fabricpudateavailableqty(int p)
        {
            erpdbDataContext context = new erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
            var getall = (from x in context.fabricpurchaseitemorderlists
                          where x.lpono == p
                          select new
                          {
                              x.etfno,
                              x.color,
                              x.moq,
                          }).ToList();

            if (getall.Count() > 0)
            {
                for (int j = 0; j < getall.Count(); j++)
                {
                    var availableqtyupdate = (from x in context.fabricitemavailablestocklists
                                              where x.etfno == getall[j].etfno.Trim() && x.color == getall[j].color.Trim()
                                              select x).ToList();
                    if (availableqtyupdate.Count() > 0)
                    {
                        foreach (fabricitemavailablestocklist a in availableqtyupdate)
                        {
                            a.onthewayqty = a.onthewayqty + getall[0].moq;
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

                        };
                        context.fabricitemavailablestocklists.InsertOnSubmit(fm);
                        context.SubmitChanges();
                    }
                }
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
            //ADD QTY COLOR WISE
            decimal convertaed = decimal.Zero;
            decimal unitaed = decimal.Zero;
            decimal totalusd = decimal.Zero;

            if (ddlcurrency.Text.ToUpper() != "AED")
            {


                var x1 = (from x in context.conversioncurrencyprofiles
                          where (x.currencyname.ToUpper() == ddlcurrency.Text) && (x.convertcurrencyname == "AED")
                          select new
                          {
                              x.currencyvalue,
                          }).ToList();

                //CurrencyConvertor c = new CurrencyConvertor();

                convertaed = Convert.ToDecimal(x1[0].currencyvalue); //c.ConversionRate(Currency.USD, Currency.AED);
                unitaed = convertaed * Convert.ToDecimal(txtprice.Text);
                totalusd = Convert.ToDecimal(txtorderqty.Text) * Convert.ToDecimal(txtprice.Text);
            }
            else
            {
                convertaed = Convert.ToDecimal(txtprice.Text);  //c.ConversionRate(Currency.USD, Currency.AED);
                unitaed = convertaed;
                totalusd = Convert.ToDecimal(txtorderqty.Text) * Convert.ToDecimal(txtprice.Text);
            }

            string _artno = string.Empty;
            string _cmp = string.Empty;
            string _width = string.Empty;
            string _weight = string.Empty;
            string _contruction = string.Empty;

            //string[] s = txtcomposition1.Text.ToString().Split('@');

            _artno = txtartno.Text.ToString();
            _cmp = txtcmp.Text.ToString();
            _width = txtwidth.Text.ToString();
            _weight = txtweight.Text.ToString();
            _contruction = txtconstruction.Text.ToString();

            fabricpurchaseitemorderlist f = new fabricpurchaseitemorderlist()
            {

                composition = _cmp,
                weight = _weight,
                width = _width,
                artno = _artno,
                bookitemid = 0,
                lpono = 0,
                color = txtcolor.Text.ToUpper(),
                currencyid = Convert.ToInt32(ddlcurrency.SelectedValue.ToString()),
                currencyname = ddlcurrency.Text.ToUpper(),
                inusedunitprice = Convert.ToDecimal(txtprice.Text),
                moq = Convert.ToInt32(txtorderqty.Text),
                etfno = txtetfno.Text.Trim(),
                vesselsailingdate = Convert.ToString(Convert.ToDateTime(dptfrom.Text).ToString("dd/MMM/yyyy")),
                reserveqty = Convert.ToInt32(txtorderqty.Text),
                totalusdprice = Convert.ToDecimal(txtorderqty.Text) * Convert.ToDecimal(txtprice.Text),
                inaedunitprice = convertaed,
                totalaedprice = Convert.ToDecimal(txtorderqty.Text) * Convert.ToDecimal(convertaed),
                type = comboBox1.Text.Trim(),
                fabstatus = "UNDER MILL",
                buyercode = Common.InsertBuyerCode("Fabric_Purchase_Order"),
                invoiceqty = 0,
                datetime = DateTime.Now,

            };
            context.fabricpurchaseitemorderlists.InsertOnSubmit(f);
            context.SubmitChanges();
            var getbind = (from x in context.fabricpurchaseitemorderlists
                           where x.lpono == 0 && x.fabstatus == "UNDER MILL"
                           select new
                           {

                               x.bookitemid,
                               x.color,
                               x.construction,
                               x.moq,
                               x.type,
                               x.composition,
                               x.width,
                               x.weight,
                               x.artno,
                               x.vesselsailingdate,
                               x.inusedunitprice,
                               x.currencyname,
                               x.totalusdprice,
                           }).ToList();
            if (getbind.Count() > 0)
            {
                gvgeneratelpo.DataSource = getbind;
                Common.gridcolor1(gvgeneratelpo);
                gvgeneratelpo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }
            MessageBox.Show("DATA ENTER SUCCESSFULLY");
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtttpayment_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbtyes_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //delete by lpoitemid

            erpdbDataContext context = new erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
            gvgeneratelpo.DataSource = null;
            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to delete this record?", "Delete Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    int i = 0;
                    foreach (DataGridViewRow dr in gvgeneratelpo.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                        }
                    }

                    Int32 _lpoitemid = 0;
                    foreach (DataGridViewRow dr in gvgeneratelpo.Rows)
                    {
                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            _lpoitemid = Convert.ToInt32(dr.Cells["bookitemid"].Value.ToString());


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
                                    var getbind = (from x in context.fabricpurchaseitemorderlists
                                                   where x.lpono == 0 && x.fabstatus == "UNDER MILL"
                                                   select new
                                                   {

                                                       x.bookitemid,
                                                       x.color,
                                                       x.construction,
                                                       x.moq,
                                                       x.composition,
                                                       x.width,
                                                       x.weight,
                                                       x.artno,
                                                       x.vesselsailingdate,
                                                       x.inusedunitprice,
                                                       x.currencyname,
                                                       x.totalusdprice,
                                                   }).ToList();
                                    if (getbind.Count() > 0)
                                    {
                                        gvgeneratelpo.DataSource = getbind;

                                    }

                                    //Bind_Grid();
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
                gvgeneratelpo.DataSource = null;

                var getbind1 = (from x in context.fabricpurchaseitemorderlists
                                where x.lpono == 0 && x.fabstatus == "UNDER MILL"
                                select new
                                {

                                    x.bookitemid,
                                    x.color,
                                    x.construction,
                                    x.moq,
                                    x.composition,
                                    x.width,
                                    x.weight,
                                    x.artno,
                                    x.vesselsailingdate,
                                    x.inusedunitprice,
                                    x.currencyname,
                                    x.totalusdprice,
                                }).ToList();
                if (getbind1.Count() > 0)
                {
                    gvgeneratelpo.DataSource = getbind1;

                }

            }


            catch (Exception ex)
            {
                var getbind = (from x in context.fabricpurchaseitemorderlists
                               where x.lpono == 0 && x.fabstatus == "UNDER MILL"
                               select new
                               {

                                   x.bookitemid,
                                   x.color,
                                   x.construction,
                                   x.moq,
                                   x.composition,
                                   x.width,
                                   x.weight,
                                   x.artno,
                                   x.vesselsailingdate,
                                   x.inusedunitprice,
                                   x.currencyname,
                                   x.totalusdprice,
                               }).ToList();
                if (getbind.Count() > 0)
                {
                    gvgeneratelpo.DataSource = getbind;

                }
                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void txtetfno_LostFocus(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
            var getetfdetails = (from x in context.supplieretfdetails
                                 where x.newetfno1 == txtetfno.Text
                                 select new
                                 {
                                     x.width,
                                     x.weight,
                                     x.contruction,
                                     x.composition,
                                     x.artno
                                 }).ToList();
            if (getetfdetails.Count() > 0)
            {
                if (getetfdetails[0].artno != null)
                {
                    txtartno.Text = getetfdetails[0].artno.ToUpper();
                }
                else { txtartno.Text = ""; }

                if (getetfdetails[0].contruction != null)
                {
                    txtconstruction.Text = getetfdetails[0].contruction.ToUpper();
                }
                else { txtconstruction.Text = ""; }

                if (getetfdetails[0].composition != null)
                {
                    txtcmp.Text = getetfdetails[0].composition.ToUpper();
                }
                else { txtcmp.Text = ""; }

                if (getetfdetails[0].weight != null)
                {
                    txtweight.Text = getetfdetails[0].weight.ToUpper();
                }
                else { txtweight.Text = ""; }


                if (getetfdetails[0].width != null)
                {
                    txtwidth.Text = getetfdetails[0].width.ToUpper();
                }
                else { txtwidth.Text = ""; }



            }

        }

        private void txtetfno_TextChanged(object sender, EventArgs e)
        {
        }

        private void rbtno_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void update_lponum(int lpono)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getsubcategorynamebyid("updatelponumber", lpono);

        }

        private void update_bomlist(int p, string p_2, string p_3, string p_4, Int32 _bookitemid, Int32 _lpoitemid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.updatebomlist("updatebomlistbylpono", p, p_2, p_3, p_4, _bookitemid, _lpoitemid);

        }


        private void button1_Click_1(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            update_lponum(Convert.ToInt32(textBox2.Text));
            //fabricpudateavailableqty(Convert.ToInt32(Convert.ToInt32(textBox2.Text)));
            MessageBox.Show(Convert.ToInt32(textBox2.Text) + "UPDATED LPO NO ", "PURCHASE NUMBER", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void CHKUPDATEPUR_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKUPDATEPUR.Checked == true)
            {
                button1.Visible = true;
                textBox2.Visible = true;
            }



        }


    }
}
