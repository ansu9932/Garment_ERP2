using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;


namespace garment_erp2.fabric
{
    public partial class addsupplierfabric : Form
    {
        BO_Add_Supplierdetail objsupplier = new BO_Add_Supplierdetail();
        BAL_Add_Supplierdetail balsupp = new BAL_Add_Supplierdetail();
        DataTable dt = new DataTable();
        Common c = new Common();
        bool Isinsert = false;
        public addsupplierfabric()
        {
            InitializeComponent();
        }

        private void addsupplierfabric_Load(object sender, EventArgs e)
        {
            Control_Tabindex();
            Clear();
            Isinsert = true;
            BindCountry1();
            Bind_CompanyType();
            bind_suppliername();
            //bBind_Speciality();


        }

        private void bind_suppliername()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = null;
            var getsupplier = (from x in context.supplierdetails
                               where x.suppliername != null
                               select new
                               {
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

                txtsuppliername.AutoCompleteCustomSource = loc1;
            }
            else { txtsuppliername.AutoCompleteCustomSource.Clear(); }
        }
        private void Bind_CompanyType()
        {
            BO_Add_Supplierdetail objsup = new BO_Add_Supplierdetail();
            BAL_Add_Supplierdetail balsup = new BAL_Add_Supplierdetail();
            DataTable dt = new DataTable();
            dt = balsup.selectall("selectallmenufature", objsup);
            if (dt.Rows.Count > 0)
            {
                ddlcompanytype.Items.Clear();
                ddlcompanytype.DataSource = dt;
                ddlcompanytype.DisplayMember = "companytype";
                ddlcompanytype.ValueMember = "companytype";
                ddlcompanytype.SelectedIndex = 0;

            }

        }

        //List<country> GetCountryDetails()
        //{
        //    XDocument xmlDocument = XDocument.Load("CountriesDetail.xml");

        //    var countrydt = from r in xmlDocument.Descendants("Country")
        //                    select new Country
        //                    {
        //                        Capital = r.Element("Capital").Value,
        //                        Currency = r.Element("Currency").Value,
        //                        Language = r.Element("Language").Value,
        //                        Name = r.Element("Name").Value,

        //                    };
        //    return countrydt.ToList();

        //}
        private void BindCountry1()
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(Application.StartupPath + @"//countries.xml");
            
            foreach (XmlNode node in doc.SelectNodes("//country"))
            {
                string _cn = string.Empty;
                _cn = node.InnerText;
                //_cn = node.Attributes["code"].InnerText;
                ddlcountry.Items.Add(_cn);

                //ddlcountry.Items.Add(node.Attributes["code"].InnerText);

                //ddlcountry.Items.Add(new ListItem(node.InnerText, node.Attributes["code"].InnerText));
                
                string dialcode = node.Attributes["iso"].InnerText;
            }
        }
        private void BindCountry()
        {

            XmlDocument CountryDoc = new XmlDocument();
            //CountryDoc.Load(Server.MapPath("countries.xml"));
            CountryDoc.Load(Application.StartupPath + @"//countries.xml");
            foreach (XmlNode CountryNode in CountryDoc.SelectNodes("//country"))
            {
                //ddlcountry.DataSource = CountryNode;
                ddlcountry.Items.Add(new ListItem(CountryNode.InnerText, CountryNode.Attributes["code"].InnerText));
                //ddlcountry.DataSource = node.Attributes["code"].InnerText;
                //ddlcountry.Items.Add(new ListItem(node.InnerText, node.Attributes["code"].InnerText));
                //string dialcode = node.Attributes["iso"].InnerText;

                //ddlcountry.Items.Add(new ListItem(CountryNode.InnerText, CountryNode.Attributes["code"].InnerText));
            }

            //string dsFileName = "countries.xml";
            //DataSet dsFeeds = new DataSet();
            //dsFeeds.ReadXml(dsFileName);
            //ddlcountry.DataSource = dsFeeds;
            //ddlcountry.DisplayMember = "country";
            //ddlcountry.ValueMember = "country.iso";


            //XmlDocument doc = new XmlDocument("countries.xml");
            ////doc.Load(Application.StartupPath + @"//countries.xml");

            //ddlcountry.DisplayMember = "countrycode";
            //ddlcountry.ValueMember = "iso";
            //ddlcountry.DataSource = obj.Descendants("country").Select(x => new
            //{
            //    ManagerDesig = x.Attribute("countrycode").Value,
            //    ManagerID = x.Attribute("iso").Value
            //});

            //foreach (XmlNode node in doc.SelectNodes("//country"))
            //{
            //    //ddlcountry.DataSource = node;
            //    //ddlcountry.Items.Add(new ListItem(node.InnerText, node.Attributes["code"].InnerText));
            //    //ddlcountry.DataSource = node.Attributes["code"].InnerText;
            //    //ddlcountry.Items.Add(new ListItem(node.InnerText, node.Attributes["code"].InnerText));
            //    //string dialcode = node.Attributes["iso"].InnerText;


            //}

            //var result = (from e1 in XDocument.Load("countries.xml").Descendants("country")
            //              select new
            //              {
            //                  e1.Value


            //              }).ToList();


            //for (int i = 0; i < result.Count(); i++)
            //{
            //    ddlcountry.DataSource = result;

            //}

        }

        private void Control_Tabindex()
        {
            txtsuppliername.TabIndex = 0;
            txtemailid.TabIndex = 1;
            txtaddress.TabIndex = 2;
            txtcpname1.TabIndex = 3;
            txtmobileno.TabIndex = 4;
            txtemailid1.TabIndex = 5;
            txtwebsite.TabIndex = 6;
            txtskypeid.TabIndex = 7;
            txtcpname2.TabIndex = 8;
            txtmobileno2.TabIndex = 9;
            txtemailid2.TabIndex = 10;
            txtwebsite2.TabIndex = 11;
            txtskypeid2.TabIndex = 12;
            txtcpname3.TabIndex = 13;
            txtmobileno3.TabIndex = 14;
            txtemailid3.TabIndex = 15;
            txtwebsite3.TabIndex = 16;
            txtskypeid3.TabIndex = 17;
            txtespciallity1.TabIndex = 18;
            txtespciallity2.TabIndex = 19;
            txtespciallity3.TabIndex = 20;
            txtphonenumber.TabIndex = 21;
            ddlcountry.TabIndex = 22;
            ddldialcode.TabIndex = 23;
            txtsuppcode.TabIndex = 24;
            txtfax.TabIndex = 25;
            txtsuppliercode.TabIndex = 26;
            ddlcompanytype.TabIndex = 27;
            txtsupplierstatus.TabIndex = 28;
            btncompany.TabIndex = 29;
            btnclear.TabIndex = 30;
            txtsuppliername.TabIndex = 31;
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            Clear();
            Control_Tabindex();

        }
        //public bool Isinsert
        //{
        //    get { return ((bool)ViewState["isinsert"]); }
        //    set { ViewState["isinsert"] = value; }

        //}
        private void btncompany_Click(object sender, EventArgs e)
        {
            //add fabric supplier details

            objsupplier = new BO_Add_Supplierdetail();
            balsupp = new BAL_Add_Supplierdetail();

            objsupplier.RegID = Common.UserID; //Convert.ToInt32(Session["UserID"].ToString());
            objsupplier.Date = DateTime.Now;
            objsupplier.Suppliername = txtsuppliername.Text.ToUpper().Trim().ToString();
            objsupplier.Address = txtaddress.Text.ToString();
            objsupplier.EmailID = txtemailid.Text.ToString();
            //objsupplier.Range = txtsupplierrange.Text.ToString();
            objsupplier.PhoneNumber = txtphonenumber.Text.ToString();
            objsupplier.SupplierCode = txtsuppliercode.Text.ToString().ToUpper();
            objsupplier.SupplierStatus = txtsupplierstatus.Text.ToString();
            objsupplier.CountryID = ddlcountry.Text.Trim().ToString();  // (ddlcountry.SelectedValue.ToString());
            objsupplier.CPN1 = txtcpname1.Text.Trim().ToString();
            objsupplier.CPN2 = txtcpname2.Text.Trim().ToString();
            objsupplier.CPN3 = txtcpname3.Text.Trim().ToString();
            objsupplier.ESPECIALITY1 = txtespciallity1.Text.Trim().ToString();
            objsupplier.ESPECIALITY2 = txtespciallity2.Text.Trim().ToString();
            objsupplier.ESPECIALITY3 = txtespciallity3.Text.Trim().ToString();
            objsupplier.EmailID1 = txtemailid1.Text.Trim().ToString();
            objsupplier.EmailID2 = txtemailid2.Text.Trim().ToString();
            objsupplier.EmailID3 = txtemailid3.Text.Trim().ToString();
            objsupplier.MobileNo1 = txtmobileno.Text.Trim().ToString();
            objsupplier.MobileNo2 = txtmobileno2.Text.Trim().ToString();
            objsupplier.MobileNo3 = txtmobileno3.Text.Trim().ToString();
            objsupplier.CompanyType = ddlcompanytype.Text.ToUpper().Trim().ToString();
            objsupplier.DialCode = ddldialcode.Text.Trim().ToString();
            objsupplier.Website1 = txtwebsite.Text.Trim().ToString();
            objsupplier.Website2 = txtwebsite2.Text.Trim().ToString();
            objsupplier.Website3 = txtwebsite3.Text.Trim().ToString();
            objsupplier.Skype1 = txtskypeid.Text.Trim().ToString();
            objsupplier.Skype2 = txtskypeid2.Text.Trim().ToString();
            objsupplier.Skype3 = txtskypeid3.Text.Trim().ToString();

            string suppname = string.Empty;
            suppname = objsupplier.Suppliername.ToUpper().ToString();
            if (Isinsert == true)
            {
                if (balsupp.checkifexistsuppliername("checkifexistsuppliername", suppname).Equals(false))
                {
                    try
                    {
                        dt = balsupp.insert("insert", objsupplier);
                        {
                            //tabsupplierdetails.TabIndex = 0;
                            MessageBox.Show("SUPPLIER DETAILS ENTERED SUCCESSFULLY", "SUPPLIER INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //lblsuppliermsg.Text = "Data Entered Successfully!";
                            Clear();
                        }
                    }
                    catch (Exception ex)
                    { throw ex; }

                }
                else
                {
                    MessageBox.Show("Supplier name " + objsupplier.Suppliername.ToUpper() + "Already Exist..");

                }
            }
            else
            {

                objsupplier.Supplierid = Common.GetSupplierid(objsupplier.Suppliername);

                dt = balsupp.updatedata("update", objsupplier);
                if (dt.Rows.Count > 0)
                {

                    MessageBox.Show("DATA UPDATE SUCCESSFULLY", "update", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Clear();
                }
                //getsupplierdetails();
            }
        }

        public void Clear()
        {
            //lblsuppliermsg.Text = "";
            txtsuppliername.Text = "";
            //txtsupplierrange.Text = "";
            txtsupplierstatus.Text = "";
            txtphonenumber.Text = "";
            txtemailid.Text = "";
            txtaddress.Text = "";
            txtsuppliername.Focus();
            txtsuppliercode.Text = "";
            txtwebsite.Text = "";
            txtwebsite2.Text = "";
            txtwebsite3.Text = "";
            txtskypeid.Text = "";
            txtskypeid2.Text = "";
            txtskypeid3.Text = "";
            txtmobileno.Text = "";
            txtmobileno2.Text = "";
            txtmobileno3.Text = "";
            txtespciallity1.Text = "";
            txtespciallity2.Text = "";
            txtespciallity3.Text = "";
            txtcpname1.Text = "";
            txtcpname2.Text = "";
            txtcpname3.Text = "";
            txtemailid1.Text = "";
            txtemailid2.Text = "";
            txtemailid3.Text = "";
            txtsuppliername.Focus();
            txtsuppcode.Text = "";
            txtfax.Text = "";
            ddldialcode.Text = "";

        }

    }
}
