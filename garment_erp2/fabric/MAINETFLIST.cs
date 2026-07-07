using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Drawing.Imaging;
using System.Data.SqlClient;
using System.IO;


namespace garment_erp2.fabric
{
    public partial class MAINETFLIST : Form
    {
        string supplierpattern = "";
        Int32 _cntetfno = 0;
        string NUMBER = "";
        bool IsInsert = false;
        string RateCode = "";
        Common c = new Common();

        private string GetBarcodeFilePath(string barcodeNumber)
        {
            string barcodeDirectory = Path.Combine(Application.StartupPath, "BARCODE");
            Directory.CreateDirectory(barcodeDirectory);
            return Path.Combine(barcodeDirectory, barcodeNumber + ".jpeg");
        }
        BO_Add_samplelengthlibrary objlib = new BO_Add_samplelengthlibrary();
        BAL_Add_SampleLegthlibrary ballib = new BAL_Add_SampleLegthlibrary();
        string path = string.Empty;
        string fname = string.Empty;

        DataTable dtmerge1 = new DataTable();

        public MAINETFLIST()
        {

            InitializeComponent();
        }

        private bool Validation_ETFNO()
        {
            bool flag = false;

            try
            {

                if (ddlswatchtype.Text.ToString().Trim() == "" || ddlswatchtype.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Please Select Swatch Type!"); ddlswatchtype.Focus();
                }
                else if (txt_art.Text.ToString().Trim() == "" || txt_art.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Art No!"); txt_art.Focus();
                }

                else if (ddlcategory.Text.Trim() == "" || ddlcategory.Text.Trim() == null)
                { MessageBox.Show("Required Categoryname!", "Error"); ddlcategory.Focus(); }


                else if (ddlsubcategory.Text.Trim() == "" || ddlsubcategory.Text.Trim() == null)
                { MessageBox.Show("Required SubCategoryname!", "Error"); ddlsubcategory.Focus(); }

                //else if (ddlproductfebtype.Text.ToString().Trim() == "" || ddlproductfebtype.Text.ToString().Trim() == null)
                //{
                //    MessageBox.Show("Required Fabric Productname!"); ddlproductfebtype.Focus();
                //}


                //else if (txtlocation.Text.Trim() == "" || txtlocation.Text.Trim() == null)
                //{ MessageBox.Show("Required Location!", "Error"); txtlocation.Focus(); }

                //else if (txtcolor.Text.Trim() == "" || txtcolor.Text.Trim() == null)
                //{ MessageBox.Show("Required Color!", "Error"); txtcolor.Focus(); }

                //else if (txtremark.Text.Trim() == "" || txtremark.Text.Trim() == null)
                //{ MessageBox.Show("Required Remark!", "Error"); txtremark.Focus(); }


                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        public void InsertLabdipsHandloom()
        {
            objlib = new BO_Add_samplelengthlibrary();
            ballib = new BAL_Add_SampleLegthlibrary();
            DataTable dt = new DataTable();

            objlib._Newetfno1 = _cntetfno;
            objlib.SwatchDate = Convert.ToDateTime(txtswatchdate.Text.Trim().ToUpper());
            objlib.Etfno = txtoldetfno.Text.Trim().ToString();
            objlib.Labdipsartref = txtlabdipsartref.Text.Trim().ToString();
            objlib.Labdipsref = txtlabdipsref.Text.Trim().ToString();
            objlib.Legthtype = ddlswatchtype.Text.ToUpper();
            objlib.Location = txtlocation.Text.Trim().ToString();
            objlib.OptionA = txtoption.Text.Trim();
            objlib.Regid = Common.UserID;
            objlib.Date = DateTime.Now;
            objlib.Color = txtcolor.Text.Trim().ToUpper().ToString();
            objlib.LPONO = Convert.ToInt32(txtlpono.Text.Trim().ToString());
            objlib.NEWETFNO = supplierpattern.ToString();  //lblnewetfno.Text.Trim();
            objlib.Pricecode = GetPriceCode(Convert.ToDecimal(txt_rate.Text.ToString())).Trim() + "/" + GetUnitCode(ddlpriceunit.Text.ToString());
            objlib.Pricedatecode = GetPriceDATE(txtpricedate.Text.Trim().ToString());


            try
            {
                dt = ballib.insert_handloom("insert", objlib);
                Int32 sid = Convert.ToInt32(dt.Rows[0][0].ToString());
                string artno = txt_art.Text.Trim();
                string composition = ddlcomposition.Text.Trim();
                string widht = txt_width.Text.Trim().ToUpper();
                string weight = ddlweight.Text.ToUpper();
                string pricecode = GetPriceCode(Convert.ToDecimal(txt_rate.Text.ToString())).Trim() + "/" + GetUnitCode(ddlpriceunit.Text.ToString());
                string location = txtlocation.Text.Trim().ToUpper();
                string pricedate = GetPriceDATE(txtpricedate.Text.Trim());
                GENERATEBARCODE(sid, objlib.Legthtype, lblnewetfno.Text.Trim(), artno, composition, widht, weight, pricecode, location, pricedate);

                //GENERATEBARCODE(sid, objlib.Legthtype, lblnewetfno.Text.Trim(), artno, composition, widht, weight, pricecode, location);


            }
            catch (Exception ex)
            { throw ex; }

        }

        private void bind_color()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();

            dt1 = bal.IU_fabricdetails1("allcolor");
            if (dt1.Rows.Count > 0)
            {

                txtcolor.DataSource = dt1;
                txtcolor.DisplayMember = "color";
                txtcolor.ValueMember = "color";

            }
        }
        private string GetUnitCode(string priceunit)
        {
            string collunit = string.Empty;
            if (priceunit.ToUpper() == "MTR")
            { collunit = "2"; }
            if (priceunit.ToUpper() == "YDS")
            { collunit = "1"; }
            if (priceunit.ToUpper() == "KGS")
            { collunit = "3"; }
            return collunit;

        }
        public string Get_Date(DateTime dt)
        {
            if (dt.ToString() == "" || dt == null) { dt = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")); }
            string d, m, y, dt1;
            d = dt.Day.ToString();
            m = dt.Month.ToString();
            y = dt.Year.ToString();
            if (m.Length < 2) { m = "0" + m; }
            if (d.Length < 2) { d = "0" + d; }

            dt1 = d + m + y;
            return dt1;
        }
        public string GetPriceDATE(string pricedate)
        {
            string pricedate1 = string.Empty;

            string collstr = string.Empty;

            collstr = Get_Date(Convert.ToDateTime(pricedate));


            //string collstr = st[0].ToString() + st[1].ToString() + st[2].ToString();
            int tlength = collstr.Length;
            int divlenght = 1;

            int getchar = (tlength / 1);

            string getcodeprice = string.Empty;
            for (int i = 0; i < collstr.Length; i++)
            {
                if (i <= collstr.Length)
                { tlength = collstr.Length - i; }
                //Console.WriteLine(str.Substring(i, chunkSize));
                RateCode = collstr.Substring(i, divlenght);
                getcodeprice = getcodeprice + c.PriceCode(RateCode);

            }
            return getcodeprice;


        }

        public string GetPriceCode(decimal price)
        {

            //if (price != "") { price = "0.00"; }
            string collstr = string.Empty;

            string[] st = price.ToString().Trim().Split('.');

            if (st[0].ToString().Trim() != "")
            {
                collstr = st[0].ToString();
            }
            if (st[1].ToString().Trim() != "")
            {
                collstr = collstr + st[1].ToString();
            }
            //string collstr = st[0].ToString() + st[1].ToString() + st[2].ToString();
            int tlength = collstr.Length;
            int divlenght = 1;

            int getchar = (tlength / 1);

            string getcodeprice = string.Empty;
            for (int i = 0; i < collstr.Length; i++)
            {
                if (i <= collstr.Length)
                { tlength = collstr.Length - i; }
                //Console.WriteLine(str.Substring(i, chunkSize));
                RateCode = collstr.Substring(i, divlenght);
                getcodeprice = getcodeprice + c.PriceCode(RateCode);

            }

            return getcodeprice;



        }
        private void bind_currency()
        {
            BAL_samplereq balr = new BAL_samplereq();
            DataTable dt1 = new DataTable();

            dt1 = balr.Alldata("getallcurrency");
            if (dt1.Rows.Count > 0)
            {

                ddlcurrency.DataSource = dt1;
                ddlcurrency.DisplayMember = "currencyname";
                ddlcurrency.ValueMember = "currencyid";

            }

        }

        private void bind_febproducttype()
        {
            BO_Add_Fabric objfeb = new BO_Add_Fabric();
            BAL_Add_Febric balfeb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            dt = balfeb.selectall_febproduct("selectall_febproduct", objfeb);
            if (dt.Rows.Count > 0)
            {
                //ddlproductfebtype.Items.Clear();
                ddlproductfebtype.DataSource = dt;
                ddlproductfebtype.DisplayMember = "febproudctname";
                ddlproductfebtype.ValueMember = "febproductid";

            }
            else
            {
                ddlproductfebtype.Items.Insert(0, "--Select--");
                ddlproductfebtype.DataSource = null;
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
                ddlsuppliername.DataSource = dt;
                ddlsuppliername.DisplayMember = "suppliername";
                ddlsuppliername.ValueMember = "supplierid";

                cmbsupplieramend.DataSource = dt;
                cmbsupplieramend.DisplayMember = "suppliername";
                cmbsupplieramend.ValueMember = "supplierid";

            }
        }
        public void Bind_Category()
        {

            BO_Add_Categorys objc = new BO_Add_Categorys();
            BAL_categorys bal = new BAL_categorys();
            DataTable dt = new DataTable();
            dt = bal.bindcategory("bindcategory", objc);
            if (dt.Rows.Count > 0)
            {
                ddlcategory.DataSource = dt;
                ddlcategory.DisplayMember = "categoryname";
                ddlcategory.ValueMember = "categoryid";

            }

        }

        public void Bind_CategoryUPdate()
        {

            BO_Add_Categorys objc = new BO_Add_Categorys();
            BAL_categorys bal = new BAL_categorys();
            DataTable dt = new DataTable();
            dt = bal.bindcategory("bindcategory", objc);
            if (dt.Rows.Count > 0)
            {
                ddlUpdateCtg.DataSource = dt;
                ddlUpdateCtg.DisplayMember = "categoryname";
                ddlUpdateCtg.ValueMember = "categoryid";

            }

        }
        public void bind_composition()
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_fabricdetails1("bindcomposition");
            if (dt.Rows.Count > 0)
            {
                ddlcomposition.DataSource = dt;
                ddlcomposition.DisplayMember = "composition";
                ddlcomposition.ValueMember = "compositionid";
            }

        }

        public void Insertsamplelength_New()
        {
            BO_Add_samplelengthlibrary objsamplelength = new BO_Add_samplelengthlibrary();
            BAL_Add_SampleLegthlibrary balsamplelength = new BAL_Add_SampleLegthlibrary();
            DataTable dt = new DataTable();

            if (ddlengthtype.Text == "") { ddlengthtype.Text = "NONE"; }
            if (txtoldetfno.Text == "") { txtoldetfno.Text = "0"; }

            objsamplelength._Newetfno1 = _cntetfno;
            objsamplelength.SwatchDate = Convert.ToDateTime(txtswatchdate.Text.Trim().ToUpper());
            objsamplelength.Date = DateTime.Now;
            objsamplelength.Etfno = txtoldetfno.Text.Trim();
            objsamplelength.Color = txtcolor.Text.ToUpper().ToString();
            objsamplelength.Legthtype = ddlengthtype.Text.ToUpper().Trim().ToString();
            objsamplelength.Totallength = txtlengthmtr.Text.Trim().ToString();
            objsamplelength.Regid = Common.UserID;
            objsamplelength.Location = txtlocation.Text.Trim().ToUpper().ToString();
            objsamplelength.Remark = txtremark.Text.Trim().ToUpper().ToString();
            objsamplelength.NEWETFNO = supplierpattern.ToString();  //lblnewetfno.Text.Trim();
            objsamplelength.Pantoneref = txtpantoneref.Text.Trim().ToUpper();
            objsamplelength.Pricecode = GetPriceCode(Convert.ToDecimal(txt_rate.Text.ToString())).Trim() + "/" + GetUnitCode(ddlpriceunit.Text.ToString());
            objsamplelength.Pricedatecode = GetPriceDATE(txtpricedate.Text.Trim().ToString());

            if (objsamplelength.Legthtype.ToUpper() == "BULK")
            {
                objsamplelength.LPONO = Convert.ToInt32(txtlpono.Text.Trim().ToString());
            }
            else
            {
                objsamplelength.LPONO = 0;
            }
            try
            {
                DataTable dtsmpl = new DataTable();
                dtsmpl = ballib.insert("insert", objsamplelength);
                Int32 sid = Convert.ToInt32(dtsmpl.Rows[0][0].ToString());
                string artno = txt_art.Text.Trim();
                string composition = ddlcomposition.Text.Trim();
                string widht = txt_width.Text.Trim().ToUpper();
                string weight = ddlweight.Text.ToUpper();
                string pricecode = GetPriceCode(Convert.ToDecimal(txt_rate.Text.ToString())).Trim() + "/" + GetUnitCode(ddlpriceunit.Text.ToString());
                string location = txtlocation.Text.Trim().ToUpper();
                string pricedate = GetPriceDATE(txtpricedate.Text.Trim());
                //string pricedate = GetPriceCodetxtpricedate.Text.Trim();
                GENERATEBARCODE(sid, objlib.Legthtype, lblnewetfno.Text.Trim(), artno, composition, widht, weight, pricecode, location, pricedate);


            }
            catch (Exception ex) { throw ex; }
            finally
            { }

        }
        public void InsertHANGERCARD_NEW()
        {

            BO_Add_samplelengthlibrary objsamplelength = new BO_Add_samplelengthlibrary();
            BAL_Add_SampleLegthlibrary balsamplelength = new BAL_Add_SampleLegthlibrary();
            DataTable dt = new DataTable();
            if (txtoldetfno.Text == "") { txtoldetfno.Text = "0"; }
            objsamplelength.SwatchDate = Convert.ToDateTime(txtswatchdate.Text.Trim().ToUpper());
            objsamplelength.Date = DateTime.Now;
            objsamplelength._Newetfno1 = _cntetfno;
            objsamplelength.Etfno = txtoldetfno.Text.Trim();
            objsamplelength.Legthtype = ddlswatchtype.Text.ToUpper().Trim();
            objsamplelength.Color = txtcolor.Text.ToUpper().ToString();
            objsamplelength.Pantoneref = txtpantoneref.Text.ToUpper().Trim().ToString();
            objsamplelength.Regid = Common.UserID;
            objsamplelength.Location = txtlocation.Text.Trim().ToUpper().ToString();
            objsamplelength.Remark = txtremark.Text.Trim().ToUpper().ToString();
            objsamplelength.NEWETFNO = supplierpattern.ToString();  //lblnewetfno.Text.Trim().ToString();
            objsamplelength.Pricecode = GetPriceCode(Convert.ToDecimal(txt_rate.Text.ToString())).Trim() + "/" + GetUnitCode(ddlpriceunit.Text.ToString());
            objsamplelength.Pricedatecode = GetPriceDATE(txtpricedate.Text.Trim().ToString());

            try
            {
                dt = ballib.insert_hanger("insert", objsamplelength);
                //Clear_SampleLength();
                Int32 sid = Convert.ToInt32(dt.Rows[0][0].ToString());
                string artno = txt_art.Text.Trim();
                string composition = ddlcomposition.Text.Trim();
                string widht = txt_width.Text.Trim().ToUpper();
                string weight = ddlweight.Text.ToUpper();

                string pricecode = GetPriceCode(Convert.ToDecimal(txt_rate.Text.ToString())).Trim() + "/" + GetUnitCode(ddlpriceunit.Text.ToString());
                string location = txtlocation.Text.Trim().ToUpper();
                string pricedate = GetPriceDATE(txtpricedate.Text.Trim());
                GENERATEBARCODE(sid, objlib.Legthtype, lblnewetfno.Text.Trim(), artno, composition, widht, weight, pricecode, location, pricedate);

                //GENERATEBARCODE(sid, objlib.Legthtype, lblnewetfno.Text.Trim(), artno, composition, widht, weight, pricecode, location);

            }
            catch (Exception ex) { throw ex; }
            finally
            { }

        }

        public void Bind_Subcategory(int id)
        {
            DataTable dt = new DataTable();
            BO_Add_Categorys objc = new BO_Add_Categorys();
            BAL_categorys balcate = new BAL_categorys();
            objc.CategoryID = Convert.ToInt32(id);
            //dt = balcate.getcategorys("getcategorys", objc);
            dt = balcate.subcategorynamebyid("subcategorynamebyid", objc);

            ddlsubcategory.DataSource = dt;
            ddlsubcategory.DisplayMember = "subcategoryname";
            ddlsubcategory.ValueMember = "subcategoryid";

        }

        public void Bind_SubcategoryUPdate(int id)
        {
            DataTable dt = new DataTable();
            BO_Add_Categorys objc = new BO_Add_Categorys();
            BAL_categorys balcate = new BAL_categorys();
            objc.CategoryID = Convert.ToInt32(id);
            //dt = balcate.getcategorys("getcategorys", objc);
            dt = balcate.subcategorynamebyid("subcategorynamebyid", objc);

            ddlSubCtg.DataSource = dt;
            ddlSubCtg.DisplayMember = "subcategoryname";
            ddlSubCtg.ValueMember = "subcategoryid";

        }

        public void GENERATEBARCODE(Int32 libid, string libtype, string newetfno, string artno, string composition, string widht, string weight, string pricecode, string location, string pricedate)
        {
            //GENERATEBARCODE(sid, objlib.Legthtype, lblnewetfno.Text.Trim(), artno, composition, widht, weight, pricecode, location);

            //libid -> means smpleid,hangerid,labdipid
            libtype = ddlswatchtype.Text.ToUpper();
            string ch = string.Empty;

            if (libtype.ToUpper() == "SAMPLE LENGTH") { ch = "A"; }
            if (libtype.ToUpper() == "HANGER") { ch = "B"; }
            if (libtype.ToUpper() == "CARD") { ch = "C"; }
            if (libtype.ToUpper() == "HANDLOOM") { ch = "D"; }
            if (libtype.ToUpper() == "LABDIPS") { ch = "E"; }

            //Candy = Replace(Candy, "\", "")

            string str = string.Empty;
            // Set the CodeText and Symbology of the BarCode web control
            str = _cntetfno + ch + libid;
            string sub = string.Empty;
            sub = str;
            if (str.Length > 8)
            {
                sub = str.Substring(str.Length - 5);
            }
            StoreInDB(libid, libtype.ToUpper(), supplierpattern.ToString(), sub);

            //CreateBitmape(sub, lblnewetfno.Text.Trim().ToUpper(), widht, weight, composition, pricecode, location, artno, pricedate);

        }
        void StoreInDB(Int32 libid, string libtype, string newetfno, string codetext)
        {
            ballib = new BAL_Add_SampleLegthlibrary();
            objlib = new BO_Add_samplelengthlibrary();

            objlib.Codetext = codetext;
            objlib.NEWETFNO = newetfno.ToString();
            objlib.Legthtype = libtype.ToString();
            objlib.Sampleid = libid;
            try
            {
                ballib.insert_barcode("insert_barcode", objlib);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            { }


        }
        void pqr(object o, PrintPageEventArgs e)
        {
            string url = string.Empty;
            url = GetBarcodeFilePath(NUMBER);

            System.Drawing.Image i = System.Drawing.Image.FromFile(url);
            Point p = new Point(100, 100);
            e.Graphics.DrawImage(i, p);
        }

        [StructLayout(LayoutKind.Sequential)]

        public
        struct DOCINFO
        {

            [
            MarshalAs(UnmanagedType.LPWStr)]

            public string pDocName;

            [
            MarshalAs(UnmanagedType.LPWStr)]

            public string pOutputFile;

            [
            MarshalAs(UnmanagedType.LPWStr)]

            public string pDataType;

        }


        public
        class PrintDirect
        {

            [
            DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = false,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long OpenPrinter(string pPrinterName, ref IntPtr phPrinter, int pDefault);

            [
            DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = false,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long StartDocPrinter(IntPtr hPrinter, int Level, ref DOCINFO pDocInfo);



            [
            DllImport(

            "winspool.drv"
            , CharSet = CharSet.Unicode, ExactSpelling = true,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long StartPagePrinter(IntPtr hPrinter);

            [
            DllImport("winspool.drv", CharSet = CharSet.Ansi, ExactSpelling = true,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long WritePrinter(IntPtr hPrinter, string data, int buf, ref int pcWritten);

            [
            DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = true,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long EndPagePrinter(IntPtr hPrinter);

            [
            DllImport("winspool.drv"

            , CharSet =
            CharSet.Unicode, ExactSpelling = true,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long EndDocPrinter(IntPtr hPrinter);

            [
            DllImport(

            "winspool.drv"
            , CharSet = CharSet.Unicode, ExactSpelling = true,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long ClosePrinter(IntPtr hPrinter);

        }



        public void Print(string printerName, string docName, string newetfno, string artno, string width, string weight, string composition, string pricecode, string location, string pricedate)
        {

            System.
           IntPtr lhPrinter = new System.IntPtr();

            DOCINFO di = new DOCINFO();

            int pcWritten = 0;

            string st1;

            di.pDocName = docName;

            di.pDataType =
            "RAW";

            //If lhPrinter is 0 then an error has occured

            try
            {

                PrintDirect.OpenPrinter(printerName, ref lhPrinter, 0);

                PrintDirect.StartDocPrinter(lhPrinter, 1, ref di);

                PrintDirect.StartPagePrinter(lhPrinter);

                //"^XA^CFD^FS\n^PON^FS\n^FWN^FS\n^LH020,30^FS\n^FO0,5^A0,N,50,50^FDSTART TEST^FS\n^FO0,50^A0,N,30,30^FD\nTOFUS MAXIMUS^FS\n^PQ1\n^XZ";

                /*

                * //ZPL2

                st1 = "^XA";

                st1 += "^LH50,50";

                st1 += "^FO0,0^AF^FD"+texteHaut+"^FS";

                st1 += "^FO50,50,^BC,50";

                st1 += "^FD"+code+"^FS";

                //st1 += "";

                st1 += "^XZ";

                */

                //EPL2

                st1 =
                "Q406,024\n";

                st1 +=
                "q831\n";

                st1 +=
                "\rN\n";



                st1 +=
                "A85,7,0,4,1,1,N,\"" + "NEW ETF NO :" + _cntetfno + "" + "\"\n";

                st1 +=
                "A85,37,0,4,1,1,N,\"" + "ART NO:" + "00" + artno + "00" + "" + "\"\n";

                st1 +=
                "A85,67,0,4,1,1,N,\"" + "COMPOSITION :" + composition + "\"\n";

                st1 +=
                "A85,97,0,4,1,1,N,\"" + "WEIGHT :" + weight + "\"\n";

                st1 +=
                 "A85,127,0,4,1,1,N,\"" + "WIDTH :" + width + "\"\n";

                st1 +=
                "A85,157,0,4,1,1,N,\"" + "REF CODE :" + pricecode + "  " + pricedate + "  " + supplierpattern + "\"\n";

                st1 +=
                "A85,187,0,4,1,1,N,\"" + "LOCATION :" + location + "\"\n";

                st1 +=
                "B85,217,0,1,4,12,160,B,\"" + docName + "\"\n";

                st1 +=
                "P1\n";

                PrintDirect.WritePrinter(lhPrinter, st1, st1.Length, ref pcWritten);

            }

            catch (Exception ex)
            {

                throw new ApplicationException(ex.Message);

            }

            PrintDirect.EndPagePrinter(lhPrinter);

            PrintDirect.EndDocPrinter(lhPrinter);

            PrintDirect.ClosePrinter(lhPrinter);

        }

        public void Print_ITACCESSORIES(string printerName, string _idno, string _companyname, string _dept, string _brandandmodelno, string _currentuser, string _type)
        {

            System.
           IntPtr lhPrinter = new System.IntPtr();

            DOCINFO di = new DOCINFO();

            int pcWritten = 0;

            string st1;

            di.pDocName = _idno;

            di.pDataType =
            "RAW";

            //If lhPrinter is 0 then an error has occured

            try
            {

                PrintDirect.OpenPrinter(printerName, ref lhPrinter, 0);

                PrintDirect.StartDocPrinter(lhPrinter, 1, ref di);

                PrintDirect.StartPagePrinter(lhPrinter);

                //"^XA^CFD^FS\n^PON^FS\n^FWN^FS\n^LH020,30^FS\n^FO0,5^A0,N,50,50^FDSTART TEST^FS\n^FO0,50^A0,N,30,30^FD\nTOFUS MAXIMUS^FS\n^PQ1\n^XZ";

                /*

                * //ZPL2

                st1 = "^XA";

                st1 += "^LH50,50";

                st1 += "^FO0,0^AF^FD"+texteHaut+"^FS";

                st1 += "^FO50,50,^BC,50";

                st1 += "^FD"+code+"^FS";

                //st1 += "";

                st1 += "^XZ";

                */

                //EPL2

                st1 =
                "Q406,024\n";

                st1 +=
                "q831\n";

                st1 +=
                "\rN\n";



                st1 +=
                "A85,7,0,4,1,1,N,\"" + "ID NO:" + _idno + "" + "\"\n";

                st1 +=
                "A85,37,0,4,1,1,N,\"" + "USER NAME:" +  _currentuser + "" + "\"\n";

                st1 +=
                "A85,67,0,4,1,1,N,\"" + "COMPANY NAME :" + _companyname + "\"\n";

                st1 +=
                "A85,97,0,4,1,1,N,\"" + "BRAND AND MODEL NO :" + _brandandmodelno + "\"\n";

                st1 +=
                 "A85,127,0,4,1,1,N,\"" + "TYPE :" + _type + "\"\n";

                st1 +=
                "A85,157,0,4,1,1,N,\"" + "DEPT :" + _dept + "\"\n";

                //st1 +=
                //"A85,187,0,4,1,1,N,\"" + "LOCATION :" + location + "\"\n";

                st1 +=
                "B85,217,0,1,4,12,160,B,\"" + _idno + "\"\n";

                st1 +=
                "P1\n";

                PrintDirect.WritePrinter(lhPrinter, st1, st1.Length, ref pcWritten);

            }

            catch (Exception ex)
            {

                throw new ApplicationException(ex.Message);

            }

            PrintDirect.EndPagePrinter(lhPrinter);

            PrintDirect.EndDocPrinter(lhPrinter);

            PrintDirect.ClosePrinter(lhPrinter);

        }

        public void CreateBitmape(string barcodeno, string newetfno, string width, string weight, string composition, string pricecode, string location, string artno, string pricedate)
        {

            string Code = barcodeno;

            // Multiply the lenght of the code by 40 (just to have enough width)
            int w = Code.Length * 1000;

            // Create a bitmap object of the width that we calculated and height of 100
            Bitmap oBitmap = new Bitmap(w, 1000);

            // then create a Graphic object for the bitmap we just created.
            Graphics oGraphics = Graphics.FromImage(oBitmap);

            // Now create a Font object for the Barcode Font
            // (in this case the IDAutomationHC39M) of 18 point size
            Font oFont = new Font("IDAutomationHC39M", 12);

            Font oFont2 = new Font("Arial", 6);


            // Let's create the Point and Brushes for the barcode
            PointF oPoint = new PointF(1f, 90f);
            PointF oPoint1 = new PointF(1f, 1f);
            SolidBrush oBrushWrite = new SolidBrush(Color.Black);
            SolidBrush oBrush = new SolidBrush(Color.White);
            PrintDocument pd = new PrintDocument();


            // Now lets create the actual barcode image
            // with a rectangle filled with white color
            oGraphics.FillRectangle(oBrush, 0, 0, w, 1000);

            //string str = string.Empty;

            //str = Code.Substring(Code.Length - 5);

            // We have to put prefix and sufix of an asterisk (*),
            // in order to be a valid barcode

            oGraphics.DrawString("*" + Code + "*", oFont, oBrushWrite, oPoint);
            //if (pricecode != "")
            //{
            oGraphics.DrawString("\nNEW ETFNO:        " + newetfno + "\nART NO:        " + artno + " \nWIDTH                   " + width + "     \nWEIGHT:               " + weight + "       \nCOMPOSITION:    " + composition + "              \nCODE:                     " + pricecode + " " + pricedate + " \nLOCATION :           " + location + " ", oFont2, oBrushWrite, oPoint1);
            //}
            //else { oGraphics.DrawString("\nNEW ETFNO:        " + newetfno + " \nWIDTH                   " + width + "     \nWEIGHT:               " + weight + "       \nCOMPOSITION:    " + composition + "              \nCODE:                     " + "NULL" + " \nLOCATION :           " + location + " ", oFont2, oBrushWrite, oPoint1); }
            //Response.ContentType = "image/jpeg";
            //oBitmap.Save(Response.OutputStream, ImageFormat.Jpeg);
            NUMBER = Code;
            oBitmap.Save(GetBarcodeFilePath(NUMBER));
            //lblbarcodemsg.Text = "BARCODE NO : " + str;

            //System.Drawing.Image i = System.Drawing.Image.FromFile("D:\\BARCODE\\" + str + ".jpeg");

            pd.PrinterSettings.PrinterName = "ZDesigner TLP 2844";

            pd.PrintPage += new PrintPageEventHandler(pqr);

            //@"\\printserver\printer1"

            pd.PrinterSettings.PrinterName = "ZDesigner TLP 2844";

            Print(pd.PrinterSettings.PrinterName, NUMBER, lblnewetfno.Text.Trim(), artno, width, weight, composition, pricecode, location, pricedate);

            ////pd.PrinterSettings.PrinterName = "ZDesigner TLP 2844 on HOME (from SOHEL-PC) in session 1";
            //if (pd.PrinterSettings.IsValid == true)
            //{
            //    try
            //    {
            //        pd.Print();
            //    }
            //    catch (Exception ex) { throw ex; }
            //}  


        }



        public void CreateBitmape_itaccessories(string _idno, string _companyname, string _dept, string _brandandmodelno, string _currentuser, string _type)
        {

            string Code = _idno.ToString();

            // Multiply the lenght of the code by 40 (just to have enough width)
            int w = Code.Length * 1000;

            // Create a bitmap object of the width that we calculated and height of 100
            Bitmap oBitmap = new Bitmap(w, 1000);

            // then create a Graphic object for the bitmap we just created.
            Graphics oGraphics = Graphics.FromImage(oBitmap);

            // Now create a Font object for the Barcode Font
            // (in this case the IDAutomationHC39M) of 18 point size
            Font oFont = new Font("IDAutomationHC39M", 12);

            Font oFont2 = new Font("Arial", 6);


            // Let's create the Point and Brushes for the barcode
            PointF oPoint = new PointF(1f, 90f);
            PointF oPoint1 = new PointF(1f, 1f);
            SolidBrush oBrushWrite = new SolidBrush(Color.Black);
            SolidBrush oBrush = new SolidBrush(Color.White);
            PrintDocument pd = new PrintDocument();


            // Now lets create the actual barcode image
            // with a rectangle filled with white color
            oGraphics.FillRectangle(oBrush, 0, 0, w, 1000);

            //string str = string.Empty;

            //str = Code.Substring(Code.Length - 5);

            // We have to put prefix and sufix of an asterisk (*),
            // in order to be a valid barcode

            oGraphics.DrawString("*" + Code + "*", oFont, oBrushWrite, oPoint);
            //if (pricecode != "")
            //{
            oGraphics.DrawString("\n ID NO :        " + _idno+ "\nCOMPANY NAME:        " + _companyname+ " \nDEPT:                   " + _dept + "     \nTYPE:               " + _type + "       \nBRAND AND MODEL:    " + _brandandmodelno + "              \nUSER:                     " + _currentuser+ "   ", oFont2, oBrushWrite, oPoint1);
            //}
            //else { oGraphics.DrawString("\nNEW ETFNO:        " + newetfno + " \nWIDTH                   " + width + "     \nWEIGHT:               " + weight + "       \nCOMPOSITION:    " + composition + "              \nCODE:                     " + "NULL" + " \nLOCATION :           " + location + " ", oFont2, oBrushWrite, oPoint1); }
            //Response.ContentType = "image/jpeg";
            //oBitmap.Save(Response.OutputStream, ImageFormat.Jpeg);
            NUMBER = Code;
            oBitmap.Save(GetBarcodeFilePath(NUMBER));
            //lblbarcodemsg.Text = "BARCODE NO : " + str;

            //System.Drawing.Image i = System.Drawing.Image.FromFile("D:\\BARCODE\\" + str + ".jpeg");

            pd.PrinterSettings.PrinterName = "ZDesigner TLP 2844";

            pd.PrintPage += new PrintPageEventHandler(pqr);

            //@"\\printserver\printer1"

            pd.PrinterSettings.PrinterName = "ZDesigner TLP 2844";

            Print_ITACCESSORIES(pd.PrinterSettings.PrinterName,_idno,_companyname,_dept,_brandandmodelno,_currentuser,_type);

            ////pd.PrinterSettings.PrinterName = "ZDesigner TLP 2844 on HOME (from SOHEL-PC) in session 1";
            //if (pd.PrinterSettings.IsValid == true)
            //{
            //    try
            //    {
            //        pd.Print();
            //    }
            //    catch (Exception ex) { throw ex; }
            //}  


        }
        public void InsertHistryDetail()
        {
            BO_Add_Fabric objfeb = new BO_Add_Fabric();
            BAL_Add_Febric balfeb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            objfeb.Price = txt_rate.Text.ToString();

            objfeb.MOQORD = txt_moqqty.Text.Trim();

            if (objfeb.MOQORD == "") { objfeb.MOQORD = "NULL"; }
            if (objfeb.MOQCOL == "") { objfeb.MOQCOL = "NULL"; }

            //if (objfeb.Price == "") { objfeb.Price = "0.00"; }
            if (objfeb.Price != "")
            {
                objfeb.Date = DateTime.Now;
                objfeb.PriceUnit = GetUnitCode(ddlpriceunit.Text.ToString());
                objfeb.PriceCode = GetPriceCode(Convert.ToDecimal(txt_rate.Text.ToString())).Trim() + "/" + GetUnitCode(ddlpriceunit.Text.ToString());
                objfeb.Regid = Common.UserID;
                objfeb.ETFNo = lblnewetfno.Text.Trim().ToString();
                objfeb.Remark = txtremark.Text.ToUpper();
                objfeb.MOQCOL = txt_moqcol.Text.Trim().ToString();
                objfeb.Recedate = Convert.ToDateTime(txtpricedate.Text.ToUpper());
                //objfeb.Price = txt_rate.Text.Trim().ToString();
                objfeb.MOQORD = txt_moqqty.Text.Trim().ToString();
                objfeb.SupplierID = Convert.ToInt32(ddlsuppliername.SelectedValue.ToString());

                try
                {

                    balfeb.insertH("insert", objfeb);
                }
                catch (Exception ex) { throw ex; }
                finally { }
            }
        }
        private bool Validation_ETFNO1()
        {
            bool flag = false;

            try
            {

                if (ddlswatchtype.Text.ToString().Trim() == "" || ddlswatchtype.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Please Select Swatch Type!"); ddlswatchtype.Focus();
                }

                else if (txt_art.Text.ToString().Trim() == "" || txt_art.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Art No!"); txt_art.Focus();
                }
                else if (ddlproductfebtype.Text.ToString().Trim() == "" || ddlproductfebtype.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Fabric Productname!"); ddlproductfebtype.Focus();
                }
                else if (txtlocation.Text.Trim() == "" || txtlocation.Text.Trim() == null)
                { MessageBox.Show("Required Location!", "Error"); txtlocation.Focus(); }

                else if (txtcolor.Text.Trim() == "" || txtcolor.Text.Trim() == null)
                { MessageBox.Show("Required Color!", "Error"); txtcolor.Focus(); }

                else if (txtremark.Text.Trim() == "" || txtremark.Text.Trim() == null)
                { MessageBox.Show("Required Remark!", "Error"); txtremark.Focus(); }

                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private void BARCODE11()
        {
            App_Code.erpdbDataContext d = new garment_erp2.App_Code.erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
            //(string barcodeno, string newetfno, string newetfno1, string width, string weight, string composition, string pricecode, string location, string artno, string pricedate, string code1)
            //{
            CreateBitmape(("121212"), "7357", "7357", "1441", "56", "100% POLYESTER", "TT/2", "L1920", "ARNO", "DD/DD/DD", "1", 0);

        }
        private void BARCODE()
        {
            //App_Code.erpdbDataContext d = new garment_erp2.App_Code.erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");


            //CreateBitmape((all[0].codetex), all[0].etfno, all[0].newetfno1, all[0].width, all[0].weight, all[0].composition, all[0].pricecode, all[0].location, all[0].artno, all[0].pricedatecode, all[0].newetfno);
        }

        public void CreateBitmape(string barcodeno, string newetfno, string newetfno1, string width, string weight, string composition, string pricecode, string location, string artno, string pricedate, string code1, Int32 _suppierid)
        {

            string Code = barcodeno.ToString();

            // Multiply the lenght of the code by 40 (just to have enough width)
            int w = Code.Length * 1000;
            //int w = Code.Length;

            // Create a bitmap object of the width that we calculated and height of 100
            Bitmap oBitmap = new Bitmap(w, 1000);

            // then create a Graphic object for the bitmap we just created.
            Graphics oGraphics = Graphics.FromImage(oBitmap);

            // Now create a Font object for the Barcode Font
            // (in this case the IDAutomationHC39M) of 18 point size
            Font oFont = new Font("IDAutomationHC39M", 10);

            Font oFont2 = new Font("Arial", 6);


            // Let's create the Point and Brushes for the barcode
            PointF oPoint = new PointF(1f, 90f);
            PointF oPoint1 = new PointF(1f, 1f);
            SolidBrush oBrushWrite = new SolidBrush(Color.Black);
            SolidBrush oBrush = new SolidBrush(Color.White);
            PrintDocument pd = new PrintDocument();


            // Now lets create the actual barcode image
            // with a rectangle filled with white color
            oGraphics.FillRectangle(oBrush, 0, 0, w, 1000);

            //string str = string.Empty;

            //str = Code.Substring(Code.Length - 5);

            // We have to put prefix and sufix of an asterisk (*),
            // in order to be a valid barcode

            oGraphics.DrawString("*" + Code + "*", oFont, oBrushWrite, oPoint);
            //if (pricecode != "")
            //{
            oGraphics.DrawString("\nNEW ETFNO:        " + newetfno1 + "\nART NO:        " + artno + " \nWIDTH                   " + width + "     \nWEIGHT:               " + weight + "       \nCOMPOSITION:    " + composition + "              \nCODE:                     " + pricecode + " " + pricedate + " " + newetfno + " \nLOCATION :           " + location + " ", oFont2, oBrushWrite, oPoint1);
            //}
            //else { oGraphics.DrawString("\nNEW ETFNO:        " + newetfno + " \nWIDTH                   " + width + "     \nWEIGHT:               " + weight + "       \nCOMPOSITION:    " + composition + "              \nCODE:                     " + "NULL" + " \nLOCATION :           " + location + " ", oFont2, oBrushWrite, oPoint1); }
            //oBitmap.Save(Response.OutputStream, ImageFormat.Jpeg);
            NUMBER = Code;
            oBitmap.Save(GetBarcodeFilePath(NUMBER));
            //lblbarcodemsg.Text = "BARCODE NO : " + str;

            //System.Drawing.Image i = System.Drawing.Image.FromFile("D:\\BARCODE\\" + str + ".jpeg");
            PrinterSettings settings = new PrinterSettings();
            //@"\\" + guestComputer + "\\SignInPrinter";
            //@"\\\\" + guestComputer + "\\SignInPrinter";

            //pd.PrinterSettings.PrinterName = "\\\\SOHEL-PC\\ZDesigner TLP 2844";
            pd.PrinterSettings.PrinterName = "ZDesigner TLP 2844";

            //pd.PrinterSettings.PrinterName = "\\\\sohel-pc\\" + GetDefaultPrinter() + "";
            //pd.PrinterSettings.PrinterName = "\\\\server\\ZDesigner TLP 2844";
            pd.PrintPage += new PrintPageEventHandler(pqr);

            //@"\\printserver\printer1"
            //"\\showroom\\ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = @"\\sohel-pc\" + GetDefaultPrinter();

            //pd.PrinterSettings.PrinterName = "\\\\sohel-pc\\" + GetDefaultPrinter() + "";
            //pd.PrinterSettings.PrinterName = "ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = "\\\\SOHEL-PC\\ZDesigner TLP 2844";
            pd.PrinterSettings.PrinterName = "ZDesigner TLP 2844";

            //lblprinterpath.Text = pd.PrinterSettings.PrinterName;
            Print(pd.PrinterSettings.PrinterName, NUMBER, newetfno1.ToString(), newetfno.ToString(), artno, width, weight, composition, pricecode, location, pricedate, "", _suppierid);

            //Print(pd.PrinterSettings.PrinterName, NUMBER, newetfno1.ToString(), newetfno.ToString(), artno, width, weight, composition, pricecode, location, pricedate);

            //SendBytesToPrinter(pd.PrinterSettings.PrinterName, NUMBER, newetfno1.ToString(), newetfno.ToString(), artno, width, weight, composition, pricecode, location, pricedate);
        }
        [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, Int32 dwCount, out Int32 dwWritten);

        public void Print(string printerName, string docName, string newetfno1, string newetfno, string artno, string width, string weight, string composition, string pricecode, string location, string pricedate, string cod1, Int32 _supplierid)
        {

            System.
           IntPtr lhPrinter = new System.IntPtr();

            DOCINFO di = new DOCINFO();

            int pcWritten = 0;

            string st1;

            di.pDocName = docName;

            di.pDataType =
            "RAW";

            //If lhPrinter is 0 then an error has occured
            //if (Convert.ToInt32(lhPrinter) == 0) { jsCall("printer error detected!.."); }

            try
            {

                PrintDirect.OpenPrinter(printerName, ref lhPrinter, 0);

                PrintDirect.StartDocPrinter(lhPrinter, 1, ref di);

                PrintDirect.StartPagePrinter(lhPrinter);

                //"^XA^CFD^FS\n^PON^FS\n^FWN^FS\n^LH020,30^FS\n^FO0,5^A0,N,50,50^FDSTART TEST^FS\n^FO0,50^A0,N,30,30^FD\nTOFUS MAXIMUS^FS\n^PQ1\n^XZ";

                /*

                * //ZPL2

                st1 = "^XA";

                st1 += "^LH50,50";

                st1 += "^FO0,0^AF^FD"+texteHaut+"^FS";

                st1 += "^FO50,50,^BC,50";

                st1 += "^FD"+code+"^FS";

                //st1 += "";

                st1 += "^XZ";

                */

                //EPL2

                st1 =
                "Q406,024\n\n";

                st1 +=
                "q831\n\n";

                st1 +=
                "\rN\n";

                st1 +=
               "\rN\n";

                st1 +=
               "\rN\n";

                st1 +=
               "\rN\n";

                st1 +=
                "A85,8,0,4,1,1,N,\"" + "ETF NO :" + newetfno1 + "" + "" + cod1 + "" + "\"\n";

                st1 +=
                "A85,37,0,4,1,1,N,\"" + "ART NO:" + "00" + artno + "00" + "" + "\"\n";

                st1 +=
                "A85,67,0,4,1,1,N,\"" + "COMPOSITION :" + composition + "\"\n";

                st1 +=
                "A85,97,0,4,1,1,N,\"" + "WEIGHT :" + weight + " WIDTH :" + width + "\"\n";

                st1 +=
                "A85,127,0,4,1,1,N,\"" + "REF CODE :" + pricecode + "  " + pricedate + "  " + newetfno + "\"\n";

                st1 +=
                "A85,157,0,4,1,1,N,\"" + "LOCATION :" + location + "\"\n";

                st1 +=
                "B85,187,0,1,4,12,160,B,\"" + docName + "/" + _supplierid + "\"\n";


                st1 +=
                "P1\n";

                PrintDirect.WritePrinter(lhPrinter, st1, st1.Length, ref pcWritten);

            }

            catch (Exception ex)
            {

                throw new ApplicationException(ex.Message);

            }

            PrintDirect.EndPagePrinter(lhPrinter);

            PrintDirect.EndDocPrinter(lhPrinter);

            PrintDirect.ClosePrinter(lhPrinter);

        }

        public string GetDefaultPrinter()
        {
            PrinterSettings settings = new PrinterSettings();


            foreach (string printer in PrinterSettings.InstalledPrinters)
            {

                settings.PrinterName = printer;
                if (settings.IsDefaultPrinter)
                {
                    return printer;
                }

            }
            return string.Empty;
        }


        public string GetSupplierName(int id)
        {
            string pattern = string.Empty;
            string dialcode = string.Empty;
            string suppcode = string.Empty;

            DataTable dt = new DataTable();
            BO_Add_Supplierdetail objsup = new BO_Add_Supplierdetail();
            BAL_Add_Supplierdetail balsup = new BAL_Add_Supplierdetail();
            objsup.Supplierid = id;
            dt = balsup.getsuppliername("getsuppliername", objsup);
            dialcode = dt.Rows[0]["dialcode"].ToString();
            suppcode = dt.Rows[0]["suppliercode"].ToString();

            string[] x = dialcode.Split('+');
            string y = suppcode.Substring(0, 1);
            if (x[0].ToString() != "")
            {
                pattern = y + x[0].ToString() + "/" + suppcode.Substring(1) + "/";
            }
            else
            {
                pattern = y + x[1].ToString() + "/" + suppcode.Substring(1) + "/";
            }//string suppliername = dt.Rows[0]["suppliercode"].ToString() + dt.Rows[0]["dialcode"].ToString();
            return pattern;
        }
        public void GetETFNOandDetails()
        {
            lblnewetfno.Text = "";
            //lblmsg.Text = "";
            string newetfno = string.Empty;
            Int32 counter = 0;
            //gvsmplelength.DataSource = null;
            BAL_Add_Febric balfeb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            Int32 digit = 0;
            dt = balfeb.getalldetalsbyartnosupplierid("getalldetalsbyartno", txt_art.Text.Trim().ToString(), Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()));
            if (dt.Rows.Count > 0)
            {
                //txtpantoneref.Text = dt.Rows[0]["pantoneref"].ToString();

                txtoldetfno.Text = dt.Rows[0]["etfno"].ToString();
                //supplierpattern = dt.Rows[0]["suppliercode"].ToString() + dt.Rows[0]["dialcode"].ToString();
                //txtcontruction.Text = dt.Rows[0]["contruction"].ToString();

                supplierpattern = GetSupplierName(Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()));


                dt2 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());
                // txtetfno.Text = dt2.Rows[0]["etfno"].ToString();
                //gvsmplelength.DataSource = null; gvsmplelength.DataBind();
                if (dt2.Rows.Count > 0)
                {
                    Bind_Subcategory(Convert.ToInt32(dt2.Rows[0]["categoryid"].ToString()));
                    ddlcategory.SelectedValue = (dt2.Rows[0]["categoryid"].ToString());
                    ddlsubcategory.SelectedValue = (dt2.Rows[0]["subcategoryid"].ToString());
                    Bind_Category();
                    txtleadtime.Text = dt2.Rows[0]["leadingtime"].ToString();
                    //txt_moqcol.Text = dt2.Rows[0]["moqcol"].ToString();
                    //txt_moqqty.Text = dt2.Rows[0]["moqord"].ToString();
                    txtcount.Text = dt2.Rows[0]["counteretf"].ToString();
                    //txtfinish.Text = dt2.Rows[0]["finishtype"].ToString();
                    txtdevref.Text = dt2.Rows[0]["devref"].ToString();
                    ddlcomposition.Text = dt2.Rows[0]["composition"].ToString();
                    txt_width.Text = dt2.Rows[0]["width"].ToString();
                    //Bind_WEIGHT();
                    ddlweight.Text = dt2.Rows[0]["weight"].ToString(); bind_febproducttype();
                    ddlproductfebtype.Text = dt2.Rows[0]["febproductid"].ToString();
                    txtcontruction.Text = dt2.Rows[0]["contruction"].ToString();
                    //txtpantoneref.Text = dt2.Rows[0]["pantoneref"].ToString();
                    _cntetfno = Convert.ToInt32(dt2.Rows[0]["newetfno1"].ToString());
                    lblnewetfno.Text = dt2.Rows[0]["newetfno"].ToString().Trim() + _cntetfno.ToString();
                    //gvsmplelength.DataSource = dt2;
                    //gvsmplelength.DataBind();
                    IsInsert = true;
                    txtlocation.Text = "";
                    txtfinish.Text = "";
                    txtcolor.Text = "";
                    //counter = "0000" + Convert.ToInt32(dt2.Rows[0]["newetfno"].ToString()) + 1;
                    //lblmsg.Text = "Swatch details found for this" + ddlsuppliername.SelectedItem.Text.ToUpper() + " particular art no: " + txt_art.Text.ToUpper() + "";
                    MessageBox.Show("Swatch details found for this" + ddlsuppliername.Text.ToUpper() + " particular art no: " + txt_art.Text.ToUpper() + "");
                }
                else
                {
                    counter = Convert.ToInt32(NEWETF()) + 3;

                    Int32 etfno = 0;
                    if (Convert.ToInt32(counter) <= 9)
                    {
                        _cntetfno = Convert.ToInt32("10011" + counter);
                        newetfno = supplierpattern + "10011" + counter;
                        lblnewetfno.Text = newetfno.ToString();
                    }
                    else if (Convert.ToInt32(counter) > 9 && Convert.ToInt32(counter) <= 99)
                    {
                        digit = 100110 + counter;
                        _cntetfno = digit;
                        newetfno = supplierpattern + digit;
                        lblnewetfno.Text = newetfno.ToString();
                    }
                    else if (Convert.ToInt32(counter) > 99 && Convert.ToInt32(counter) <= 999)
                    {
                        digit = 100110 + counter;
                        _cntetfno = digit;
                        newetfno = supplierpattern + digit;
                        lblnewetfno.Text = newetfno.ToString();
                    }

                    else if (Convert.ToInt32(counter) > 999 && Convert.ToInt32(counter) <= 9999)
                    {
                        digit = 100110 + counter;
                        _cntetfno = digit;
                        newetfno = supplierpattern + digit;
                        lblnewetfno.Text = newetfno.ToString();
                    }
                    else if (Convert.ToInt32(counter) > 9999 && Convert.ToInt32(counter) <= 99999)
                    {
                        digit = 100110 + counter;
                        _cntetfno = digit;
                        newetfno = supplierpattern + digit;
                        lblnewetfno.Text = newetfno.ToString();
                    }
                    lblnewetfno.Text = supplierpattern + _cntetfno.ToString();
                }
            }
            else
            {
                counter = Convert.ToInt32(NEWETF()) + 1;
                _cntetfno = counter;

                supplierpattern = GetSupplierName(Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()));
                Int32 etfno = 0;
                if (Convert.ToInt32(counter) <= 9)
                {
                    _cntetfno = Convert.ToInt32("10011" + counter);
                    newetfno = supplierpattern + "10011" + counter;
                    lblnewetfno.Text = newetfno.ToString();
                }
                else if (Convert.ToInt32(counter) > 9 && Convert.ToInt32(counter) <= 99)
                {
                    digit = 100110 + counter;
                    _cntetfno = digit;
                    newetfno = supplierpattern + digit;
                    lblnewetfno.Text = newetfno.ToString();
                }
                else if (Convert.ToInt32(counter) > 99 && Convert.ToInt32(counter) <= 999)
                {
                    digit = 100110 + counter;
                    _cntetfno = digit;
                    newetfno = supplierpattern + digit;
                    lblnewetfno.Text = newetfno.ToString();
                }

                else if (Convert.ToInt32(counter) > 999 && Convert.ToInt32(counter) <= 9999)
                {
                    digit = 100110 + counter;
                    _cntetfno = digit;
                    newetfno = supplierpattern + digit;
                    lblnewetfno.Text = newetfno.ToString();
                }
                else if (Convert.ToInt32(counter) > 9999 && Convert.ToInt32(counter) <= 99999)
                {
                    digit = 100110 + counter;
                    _cntetfno = digit;
                    newetfno = supplierpattern + digit;
                    lblnewetfno.Text = newetfno.ToString();
                }
                IsInsert = false;
                //Clear_SampleLength();
                //gvsmplelength.DataSource = null;
                //gvsmplelength.DataBind();
                //counter = Convert.ToInt32(NEWETF()) + 1;
                //supplierpattern = GetSupplierName(Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()));
                //newetfno = supplierpattern + lblnewetfno.Text;

                //newetfno = supplierpattern + "100" + counter;
                lblnewetfno.Text = supplierpattern + _cntetfno.ToString();
                //lblnewetfno.Text = newetfno.ToString();
            }
        }
        public string NEWETF()
        {

            BAL_Add_Febric balfeb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            BO_Add_Fabric objfeb = new BO_Add_Fabric();
            string strnewetf = string.Empty;
            dt = balfeb.getcount("getcount", objfeb);
            strnewetf = dt.Rows[0][0].ToString();
            return strnewetf;
        }

        private void btnaddfeb_Click(object sender, EventArgs e)
        {
            txtswatchdate.Text = DateTime.Now.ToShortDateString().ToString();

            //lblsmplength.Text = "";
            BO_Add_Fabric objfeb = new BO_Add_Fabric();
            BAL_Add_Febric balfeb = new BAL_Add_Febric();
            DataTable dt = new DataTable();


            if (Validation_ETFNO().Equals(true))
            {
                if (chkoldetfno.Checked == true)
                {
                    _cntetfno = Convert.ToInt32(txtoldetfnoadd.Text);
                    objfeb.ArtNo = txt_art.Text.Trim().ToString();
                    objfeb.RangeID = (Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()));
                    objfeb._NEWETFNO1 = _cntetfno;
                    if (balfeb.checkifexits_artnoetfno("checkifexist1", objfeb).Equals(false))
                    {
                        //UpdateRangeTable(Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()));
                        objfeb.Regid = Common.UserID;
                        objfeb.RangeID = 0;
                        objfeb.ArtNo = txt_art.Text.ToString();
                        objfeb.CategoryID = Convert.ToInt32(ddlcategory.SelectedValue.ToString());
                        objfeb.Composition = ddlcomposition.Text.ToString().ToUpper();
                        objfeb.Date = DateTime.Now;
                        objfeb.ETFNo = txtoldetfno.Text.Trim();
                        objfeb.IsETFNO = true;
                        objfeb.Remark = txtremark.Text.ToString();
                        objfeb.FabricProductID = Convert.ToInt32(ddlproductfebtype.SelectedValue.ToString());
                        objfeb.Weight = ddlweight.Text.ToString();
                        objfeb.Width = txt_width.Text.ToString();
                        objfeb.Location = txtlocation.Text.Trim().ToString();
                        objfeb.SupplierID = (Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()));
                        objfeb.SubCategoryID = Convert.ToInt32(ddlsubcategory.SelectedValue.ToString());
                        objfeb.NewETFNO = supplierpattern.ToString();// lblnewetfno.Text.Trim();
                        objfeb.SupplierID = Convert.ToInt32(ddlsuppliername.SelectedValue.ToString());

                        objfeb.LeadingTime = txtleadtime.Text.ToString();
                        objfeb.MOQORD = txt_moqqty.Text.ToString();
                        objfeb.MOQCOL = txt_moqcol.Text.ToString();
                        objfeb.Price = txt_rate.Text.ToString();
                        objfeb.PriceUnit = GetUnitCode(ddlpriceunit.Text.ToString());
                        //PCODE = objfeb.PriceUnit;
                        objfeb.PriceCode = GetPriceCode(Convert.ToDecimal(txt_rate.Text.ToString())).Trim() + "/" + GetUnitCode(ddlpriceunit.Text.ToString());
                        objfeb.CurrencyID = Convert.ToInt32(ddlcurrency.SelectedValue.ToString());
                        objfeb.DEVREF = txtdevref.Text.Trim();
                        objfeb.CounterRef = txtcount.Text.Trim();
                        objfeb.FinishingType = txtfinish.Text.Trim().ToUpper();
                        objfeb.PantoneRef = txtpantoneref.Text.ToUpper().Trim();
                        objfeb.Construction = txtcontruction.Text.Trim().ToUpper();
                        txtswatchdate.Text = DateTime.Now.ToShortDateString().ToString();
                        objfeb.WidthUnit = txt_width.Text.Trim();
                        objfeb.Color = txtcolor.Text.ToUpper().ToString();
                        objfeb.YARDCOUNT = txtyardcount.Text.Trim().ToUpper();
                        objfeb.DENSITY = txtdensity.Text.Trim().ToUpper();
                        objfeb.SWATCHTYPE = ddlswatchtype.Text.Trim();
                        objfeb.Swatchtype = ddlswatchtype.Text.Trim();
                        objfeb.Remark = txtremark.Text.Trim().ToUpper();

                        try
                        {
                            if (ddlswatchtype.Text == "SAMPLE LENGTH")
                            {

                                dt = balfeb.insert_etfdetails("update_etfdetails1", objfeb);

                                if (dt != null)
                                {
                                    InsertHistryDetail();
                                    Insertsamplelength_New();
                                    DataTable dt3 = new DataTable();

                                    dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                    //gvsmplelength.DataSource = dt3;
                                    //gvsmplelength.DataBind();

                                    //Clear_SampleLength();

                                }
                            }
                            if (ddlswatchtype.Text == "CARD")
                            {
                                //ADD DETAILS AND CARD/HANGER DETAILS

                                try
                                {
                                    dt = null;
                                    dt = balfeb.insert_etfdetails("update_etfdetails1", objfeb);
                                    if (dt != null)
                                    {
                                        InsertHANGERCARD_NEW();
                                        InsertHistryDetail();
                                        DataTable dt3 = new DataTable();

                                        dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                        //gvsmplelength.DataSource = dt3;
                                        //gvsmplelength.DataBind();

                                        //Clear_SampleLength();

                                    }
                                }
                                catch (Exception ex)
                                { throw ex; }

                            }

                            if (ddlswatchtype.Text == "HANGER")
                            {

                                try
                                {
                                    dt = null;
                                    objfeb.LengthType = null;

                                    dt = balfeb.insert_etfdetails("update_etfdetails1", objfeb);
                                    if (dt != null)
                                    {
                                        //balfeb.insert_cardandhanger("insert_hanger", objfeb);
                                        InsertHANGERCARD_NEW();
                                        InsertHistryDetail();
                                        DataTable dt3 = new DataTable();

                                        dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                        //gvsmplelength.DataSource = dt3;
                                        //gvsmplelength.DataBind();

                                        //Clear_SampleLength();

                                    }
                                }
                                catch (Exception ex)
                                { throw ex; }
                            }
                            if (ddlswatchtype.Text == "HANDLOOM")
                            {

                                try
                                {
                                    objfeb.Swatchtype = "HANDLOOM";

                                    dt = balfeb.insert_etfdetails("update_etfdetails1", objfeb);
                                    if (dt != null)
                                    {
                                        InsertLabdipsHandloom();
                                        InsertHistryDetail();
                                        DataTable dt3 = new DataTable();

                                        dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                        //gvsmplelength.DataSource = dt3;
                                        //gvsmplelength.DataBind();

                                        //Clear_SampleLength();
                                    }
                                }
                                catch (Exception ex)
                                { throw ex; }


                            }
                            if (ddlswatchtype.Text == "LABDIPS")
                            {
                                try
                                {
                                    objfeb.Swatchtype = "LABDIPS";

                                    dt = balfeb.insert_etfdetails("update_etfdetails1", objfeb);
                                    if (dt != null)
                                    {
                                        InsertLabdipsHandloom();
                                        InsertHistryDetail();
                                        DataTable dt3 = new DataTable();

                                        dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                        //gvsmplelength.DataSource = dt3;
                                        //gvsmplelength.DataBind();

                                        //Clear_SampleLength();
                                    }
                                }
                                catch (Exception ex)
                                { throw ex; }


                            }

                            if (ddlswatchtype.Text == "ARTICAL BOOK")
                            {
                                try
                                {
                                    objfeb.Swatchtype = "ARTICAL BOOK";

                                    dt = balfeb.insert_etfdetails("update_etfdetails1", objfeb);
                                    if (dt != null)
                                    {
                                        DataTable dt3 = new DataTable();

                                        dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                        //gvsmplelength.DataSource = dt3;
                                        //gvsmplelength.DataBind();

                                        //Clear_SampleLength();
                                    }
                                }
                                catch (Exception ex)
                                { throw ex; }


                            }

                            //lblsmplength.Visible = true;
                            // lblsmplength.Text = "ETF NO:-" + RID;
                            //Clear(); 
                        }
                        catch (Exception ex)
                        { throw ex; }
                    }
                    else
                    {

                        txtswatchdate.Text = DateTime.Now.ToShortDateString().ToString();


                        if (ddlswatchtype.Text == "SAMPLE LENGTH")
                        {
                            InsertHistryDetail();
                            Insertsamplelength_New();

                            DataTable dt3 = new DataTable();

                            dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                            //gvsmplelength.DataSource = dt3;
                            //gvsmplelength.DataBind();

                            //Clear_SampleLength();

                        }
                        if (ddlswatchtype.Text == "CARD")
                        {
                            //ADD DETAILS AND CARD/HANGER DETAILS

                            try
                            {
                                objfeb.Swatchtype = "CARD";
                                InsertHANGERCARD_NEW();
                                InsertHistryDetail();
                                DataTable dt3 = new DataTable();

                                dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                //gvsmplelength.DataSource = dt3;
                                //gvsmplelength.DataBind();

                                //Clear_SampleLength();

                            }
                            catch (Exception ex)
                            { throw ex; }

                        }

                        if (ddlswatchtype.Text == "HANGER")
                        {

                            try
                            {
                                //balfeb.insert_cardandhanger("insert_hanger", objfeb);
                                InsertHANGERCARD_NEW();
                                InsertHistryDetail();
                                DataTable dt3 = new DataTable();

                                dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                //gvsmplelength.DataSource = dt3;
                                //gvsmplelength.DataBind();

                                //Clear_SampleLength();

                            }
                            catch (Exception ex)
                            { throw ex; }
                        }
                        if (ddlswatchtype.Text == "HANDLOOM")
                        {

                            try
                            {
                                objfeb.Swatchtype = "HANDLOOM";
                                InsertLabdipsHandloom();
                                InsertHistryDetail();
                                DataTable dt3 = new DataTable();

                                dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                //gvsmplelength.DataSource = dt3;
                                //gvsmplelength.DataBind();

                                //Clear_SampleLength();

                            }
                            catch (Exception ex)
                            { throw ex; }


                        }
                        if (ddlswatchtype.Text == "LABDIPS")
                        {
                            try
                            {
                                objfeb.Swatchtype = "LABDIPS";
                                InsertLabdipsHandloom();
                                InsertHistryDetail();
                                DataTable dt3 = new DataTable();

                                dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                //gvsmplelength.DataSource = dt3;
                                //gvsmplelength.DataBind();

                                //Clear_SampleLength();

                            }
                            catch (Exception ex)
                            { throw ex; }


                        }

                        if (ddlswatchtype.Text == "ARTICAL BOOK")
                        {
                            try
                            {
                                objfeb.Swatchtype = "ARTICAL BOOK";

                                dt = balfeb.insert_etfdetails("update_etfdetails1", objfeb);
                                if (dt != null)
                                {
                                    DataTable dt3 = new DataTable();

                                    dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                    //gvsmplelength.DataSource = dt3;
                                    //gvsmplelength.DataBind();

                                    //Clear_SampleLength();
                                }
                            }
                            catch (Exception ex)
                            { throw ex; }


                        }
                    }



                }
                else
                {
                    objfeb.ArtNo = txt_art.Text.Trim().ToString();
                    objfeb.RangeID = (Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()));
                    objfeb._NEWETFNO1 = _cntetfno;


                    if (IsInsert == false)
                    {
                        if (balfeb.checkifexits_artnoetfno("checkifexist1", objfeb).Equals(false))
                        {
                            //UpdateRangeTable(Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()));
                            objfeb.Regid = Common.UserID;
                            objfeb.RangeID = 0;
                            objfeb.ArtNo = txt_art.Text.ToString();
                            objfeb.CategoryID = Convert.ToInt32(ddlcategory.SelectedValue.ToString());
                            objfeb.Composition = ddlcomposition.Text.ToString();
                            objfeb.Date = DateTime.Now;
                            objfeb.ETFNo = txtoldetfno.Text.Trim();
                            objfeb.IsETFNO = true;
                            objfeb.Remark = txtremark.Text.ToString();
                            objfeb.FabricProductID = Convert.ToInt32(ddlproductfebtype.SelectedValue.ToString());
                            objfeb.Weight = ddlweight.Text.ToString();
                            objfeb.Width = txt_width.Text.ToString();
                            objfeb.Location = txtlocation.Text.Trim().ToString();
                            objfeb.SupplierID = (Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()));
                            objfeb.SubCategoryID = Convert.ToInt32(ddlsubcategory.SelectedValue.ToString());
                            objfeb.NewETFNO = supplierpattern.ToString();// lblnewetfno.Text.Trim();
                            objfeb.SupplierID = Convert.ToInt32(ddlsuppliername.SelectedValue.ToString());

                            objfeb.LeadingTime = txtleadtime.Text.ToString();
                            objfeb.MOQORD = txt_moqqty.Text.ToString();
                            objfeb.MOQCOL = txt_moqcol.Text.ToString();
                            objfeb.Price = txt_rate.Text.ToString();
                            objfeb.PriceUnit = GetUnitCode(ddlpriceunit.Text.ToString());
                            //PCODE = objfeb.PriceUnit;
                            objfeb.PriceCode = GetPriceCode(Convert.ToDecimal(txt_rate.Text.ToString())).Trim() + "/" + GetUnitCode(ddlpriceunit.Text.ToString());
                            objfeb.CurrencyID = Convert.ToInt32(ddlcurrency.SelectedValue.ToString());
                            objfeb.DEVREF = txtdevref.Text.Trim();
                            objfeb.CounterRef = txtcount.Text.Trim();
                            objfeb.FinishingType = txtfinish.Text.Trim().ToUpper();

                            objfeb.PantoneRef = txtpantoneref.Text.ToUpper().Trim();
                            objfeb.Construction = txtcontruction.Text.Trim().ToUpper();
                            txtswatchdate.Text = DateTime.Now.ToShortDateString().ToString();
                            objfeb.WidthUnit = txt_width.Text.Trim();
                            objfeb.Color = txtcolor.Text.ToUpper().ToString();

                            objfeb.YARDCOUNT = txtyardcount.Text.Trim().ToUpper();
                            objfeb.DENSITY = txtdensity.Text.Trim().ToUpper();
                            objfeb.SWATCHTYPE = ddlswatchtype.Text.Trim();
                            objfeb.Swatchtype = ddlswatchtype.Text.Trim();
                            objfeb.Remark = txtremark.Text.Trim().ToUpper();

                            try
                            {
                                if (ddlswatchtype.Text == "SAMPLE LENGTH")
                                {

                                    dt = balfeb.insert_etfdetails("insert_etfdetails", objfeb);
                                    if (dt != null)
                                    {
                                        InsertHistryDetail();
                                        Insertsamplelength_New();
                                        DataTable dt3 = new DataTable();

                                        dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                        //gvsmplelength.DataSource = dt3;
                                        //gvsmplelength.DataBind();

                                        //Clear_SampleLength();

                                    }
                                }
                                if (ddlswatchtype.Text == "CARD")
                                {
                                    //ADD DETAILS AND CARD/HANGER DETAILS

                                    try
                                    {
                                        dt = null;
                                        dt = balfeb.insert_etfdetails("insert_etfdetails", objfeb);
                                        if (dt != null)
                                        {
                                            //objfeb.Swatchtype = "CARD";
                                            //dt = new DataTable();
                                            //dt = balfeb.insert_cardandhanger("insert_cardandhanger", objfeb);

                                            //Int32 sid = Convert.ToInt32(dt.Rows[0][0].ToString());
                                            //string artno = "00" + txt_art.Text.Trim() + "00";
                                            //string composition = txt_composition.Text.Trim();
                                            //string widht = txt_width.Text.Trim().ToUpper();
                                            //string weight = ddlweight.Text.ToUpper();
                                            //string pricecode = GetPriceCode(txt_rate.Text);
                                            //string location = txtlocation.Text.Trim().ToUpper();

                                            ////GENERATEBARCODE(sid, objlib.Legthtype, lblnewetfno.Text.Trim(), artno, composition, widht, weight, pricecode, location,);

                                            //string pricedate = GetPriceDATE(txtpricedate.Text.Trim());
                                            //GENERATEBARCODE(sid, objlib.Legthtype, lblnewetfno.Text.Trim(), artno, composition, widht, weight, pricecode, location, pricedate);

                                            InsertHANGERCARD_NEW();
                                            InsertHistryDetail();
                                            DataTable dt3 = new DataTable();

                                            dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                            //gvsmplelength.DataSource = dt3;
                                            //gvsmplelength.DataBind();

                                            //Clear_SampleLength();

                                        }
                                    }
                                    catch (Exception ex)
                                    { MessageBox.Show(ex.Message); }

                                }

                                if (ddlswatchtype.Text == "HANGER")
                                {

                                    try
                                    {
                                        dt = null;
                                        objfeb.LengthType = null;

                                        dt = balfeb.insert_etfdetails("insert_etfdetails", objfeb);
                                        if (dt != null)
                                        {
                                            //balfeb.insert_cardandhanger("insert_hanger", objfeb);
                                            InsertHANGERCARD_NEW();
                                            InsertHistryDetail();
                                            DataTable dt3 = new DataTable();

                                            dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                            //gvsmplelength.DataSource = dt3;
                                            //gvsmplelength.DataBind();

                                            //Clear_SampleLength();

                                        }
                                    }
                                    catch (Exception ex)
                                    { MessageBox.Show(ex.Message); }
                                }
                                if (ddlswatchtype.Text == "HANDLOOM")
                                {

                                    try
                                    {
                                        objfeb.Swatchtype = "HANDLOOM";

                                        dt = balfeb.insert_etfdetails("insert_etfdetails", objfeb);
                                        if (dt != null)
                                        {
                                            InsertLabdipsHandloom();
                                            InsertHistryDetail();
                                            DataTable dt3 = new DataTable();

                                            dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                            //gvsmplelength.DataSource = dt3;
                                            //gvsmplelength.DataBind();

                                            //Clear_SampleLength();
                                        }
                                    }
                                    catch (Exception ex)
                                    { MessageBox.Show(ex.Message); }


                                }
                                if (ddlswatchtype.Text == "LABDIPS")
                                {
                                    try
                                    {
                                        objfeb.Swatchtype = "LABDIPS";

                                        dt = balfeb.insert_etfdetails("insert_etfdetails", objfeb);
                                        if (dt != null)
                                        {
                                            InsertLabdipsHandloom();
                                            InsertHistryDetail();
                                            DataTable dt3 = new DataTable();

                                            dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                            //gvsmplelength.DataSource = dt3;
                                            //gvsmplelength.DataBind();

                                            //Clear_SampleLength();
                                        }
                                    }
                                    catch (Exception ex)
                                    { MessageBox.Show(ex.Message); }


                                }

                                //lblsmplength.Visible = true;
                                // lblsmplength.Text = "ETF NO:-" + RID;
                                //Clear(); 
                            }
                            catch (Exception ex)
                            { MessageBox.Show(ex.Message); }
                        }
                        else
                        {
                            //lblsmplength.Visible = true;
                            //lblsmplength.Text = "ArtNO " + txt_art.Text + " Already Exist this " + c.GetSupplierName(Convert.ToInt32(ddlsuppliername.Text.Trim().ToUpper()));
                        }
                    }
                    else
                    {
                        txtswatchdate.Text = DateTime.Now.ToShortDateString().ToString();


                        if (ddlswatchtype.Text == "SAMPLE LENGTH")
                        {
                            InsertHistryDetail();
                            Insertsamplelength_New();

                            DataTable dt3 = new DataTable();

                            dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                            //gvsmplelength.DataSource = dt3;
                            //gvsmplelength.DataBind();

                            //Clear_SampleLength();

                        }
                        if (ddlswatchtype.Text == "CARD")
                        {
                            //ADD DETAILS AND CARD/HANGER DETAILS

                            try
                            {
                                objfeb.Swatchtype = "CARD";
                                InsertHANGERCARD_NEW();
                                InsertHistryDetail();
                                DataTable dt3 = new DataTable();

                                dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                //gvsmplelength.DataSource = dt3;
                                //gvsmplelength.DataBind();

                                //Clear_SampleLength();

                            }
                            catch (Exception ex)
                            { MessageBox.Show(ex.Message); }

                        }

                        if (ddlswatchtype.Text == "HANGER")
                        {

                            try
                            {
                                //balfeb.insert_cardandhanger("insert_hanger", objfeb);
                                InsertHANGERCARD_NEW();
                                InsertHistryDetail();
                                DataTable dt3 = new DataTable();

                                dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                //gvsmplelength.DataSource = dt3;
                                //gvsmplelength.DataBind();

                                //Clear_SampleLength();

                            }
                            catch (Exception ex)
                            { MessageBox.Show(ex.Message); }
                        }
                        if (ddlswatchtype.Text == "HANDLOOM")
                        {

                            try
                            {
                                objfeb.Swatchtype = "HANDLOOM";
                                InsertLabdipsHandloom();
                                InsertHistryDetail();
                                DataTable dt3 = new DataTable();

                                dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                //gvsmplelength.DataSource = dt3;
                                //gvsmplelength.DataBind();

                                //Clear_SampleLength();

                            }
                            catch (Exception ex)
                            { throw ex; }


                        }
                        if (ddlswatchtype.Text == "LABDIPS")
                        {
                            try
                            {
                                objfeb.Swatchtype = "LABDIPS";
                                InsertLabdipsHandloom();
                                InsertHistryDetail();
                                DataTable dt3 = new DataTable();

                                dt3 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());

                                //gvsmplelength.DataSource = dt3;
                                //gvsmplelength.DataBind();

                                //Clear_SampleLength();

                            }
                            catch (Exception ex)
                            { MessageBox.Show(ex.Message); }


                        }
                    }
                    
                    MessageBox.Show(lblnewetfno.Text + " ETF NO GENERATED ", "FABRIC NUMBER", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TXTSEARCHETFNO.Text = lblnewetfno.Text.Trim();

                    
                }
                insert_etrhistrychart();
                if (DialogResult.Yes == MessageBox.Show("DO YOU WANT BAROCDE STICKER ?,?", "SHOWROOM BAROCDE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
                    var getall1 = (from x in context.supplieretfdetails
                                   where x.newetfno1 == _cntetfno.ToString()
                                   select x).ToList();
                    dataGridView1.DataSource = getall1;
                    Common.gridcolor1(dataGridView1);

                    for (Int32 KN = 0; KN < Convert.ToInt32(txtttlbarcode.Text); KN++)
                    {
                        CreateBitmape(getall1[0].supplieretfid.ToString(), getall1[0].newetfno.Trim().ToString(), getall1[0].newetfno1.Trim().ToString(), getall1[0].width.Trim().ToString(), getall1[0].weight.Trim().ToString(), getall1[0].composition.Trim().ToString(), getall1[0].pricecode.Trim().ToString(), getall1[0].leadingtime.Trim().ToString(), getall1[0].artno.Trim().ToString(), "1", getall1[0].pricecode.Trim().ToString(), Convert.ToInt32(getall1[0].supplierid));
                        //BARCODE();
                    }
                }


                
                clear();
            }
            //Add Print Barcode

            
        }
        private System.Drawing.Image ImageCrop1(System.Drawing.Image imgPhoto, int Width, int Height, int dWidth, int dHeight, int bWidth)
        {

            int sourceWidth = imgPhoto.Width;
            int sourceHeight = imgPhoto.Height;
            int destWidth = dWidth;
            int destHeight = dHeight;
            int borderWidth = bWidth;
            int sourceX = 0;
            int sourceY = 0;
            int destX = 0;
            int destY = 0;

            //If there is a border then center image and resize bitmap to add in 
            if (borderWidth != 0)
            {
                destX = borderWidth / 2;
                destY = borderWidth / 2;
                destHeight = destHeight + borderWidth;
                destWidth = destWidth + borderWidth;
            }
            //Draw the bitmap canvas - this is the final size of the created image 
            System.Drawing.Bitmap bmPhoto = new Bitmap(destWidth, destHeight, PixelFormat.Format24bppRgb);
            bmPhoto.SetResolution(imgPhoto.HorizontalResolution, imgPhoto.VerticalResolution);
            //set the resize filter 
            Graphics grPhoto = Graphics.FromImage(bmPhoto);
            grPhoto.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            //do the resizing from imgPhoto as source, then the destination size and position, then cropping rect 
            grPhoto.DrawImage(imgPhoto,
            new Rectangle(destX, destY, dWidth, dHeight),
            new Rectangle(sourceX, sourceY, sourceWidth, sourceHeight),
            GraphicsUnit.Pixel);
            //done with resize, release resources 
            grPhoto.Dispose();
            //return resized image to caller 
            return bmPhoto;
        }
        public void insert_etfimage()
        {
            SqlConnection con = new SqlConnection
                               (@"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro");
            //I have used a table named "tblUsers" and fill the fields
            SqlCommand com = new SqlCommand("insert into supplieretfimagelist (etfno,etfpicture) values(@etfno,@etfpicture)", con);

            //In here, I have to save the picturebox image to tblUsers
            //because you were not able to send the PictureBox1.Image
            //to field "fldPic" that is of kind
            //"image" in SQL SERVER EXPRESS, then you should do something else
            // and that is converting
            //your picture box image to an array of bytes and then sending
            //that array to database.
            //Below, we have used a stream which will be used to
            //contain our picturebox image bytes.
            MemoryStream stream = new MemoryStream();
            //through the instruction below, we save the
            //image to byte in the object "stream".
            //pb.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);


            //Below is the most important part, actually you are
            //transferring the bytes of the array
            //to the pic which is also of kind byte[]
            byte[] pic = stream.ToArray();

            com.Parameters.AddWithValue("@etfno", Convert.ToInt32(TXTSEARCHETFNO.Text.Trim()));
            com.Parameters.AddWithValue("@etfpicture", pic);
            try
            {
                con.Open();
                com.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        public void retriveimage_db()
        {

            //SqlConnection connect = new SqlConnection(@"Data Source=192.168.2.21\sqlexpress;Initial Catalog=te;Persist Security Info=True;User ID=euro;Password=euro");
            //connect.Open();
            //SqlCommand command = new SqlCommand("select etfpicture from supplieretfimagelist where etfno='" + TXTSEARCHETFNO.Text.Trim() + "'", connect);
            ////for retrieving the image field in SQL SERVER EXPRESS
            ////Database you should first bring
            ////that image in DataList or DataTable
            ////then add the content to the byte[] array.
            ////That's ALL!
            //SqlDataAdapter dp = new SqlDataAdapter(command);
            //DataSet ds = new DataSet("MyImages");

            //byte[] MyData = new byte[0];

            //dp.Fill(ds, "MyImages");
            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    btnimageupdate.Visible = true;
            //    DataRow myRow;
            //    myRow = ds.Tables["MyImages"].Rows[0];

            //    MyData = (byte[])myRow["etfpicture"];

            //    MemoryStream stream = new MemoryStream(MyData);
            //    //With the code below, you are in fact converting the byte array of image
            //    //to the real image.
            //    PBUPDATE.Image = Image.FromStream(stream);
            //    connect.Close();
            //}
        }

        private void insert_etrhistrychart()
        {
            BO_Add_Fabric objfeb = new BO_Add_Fabric();
            BAL_Add_Febric balfeb = new BAL_Add_Febric();
            DataTable dt = new DataTable();

            objfeb.ETFNo1 = Convert.ToInt32(_cntetfno);
            objfeb.Recedate = Convert.ToDateTime(txtswatchdate.Text.Trim());
            objfeb.PriceCode = GetPriceCode(Convert.ToDecimal(txt_rate.Text.ToString())).Trim() + "/" + GetUnitCode(ddlpriceunit.Text.ToString());
            objfeb.SWATCHTYPE = ddlswatchtype.Text.Trim();
            objfeb.Remark = txtremark.Text.Trim().ToUpper();
            objfeb.FabUserName = Common.Username1;
            objfeb.Length = txtlengthmtr.Text.Trim();
            objfeb.Optionno = txtoption.Text.Trim();
            try
            {
                balfeb.insert_etfhistrylist("insert_etfhistrylist", objfeb);

            }
            catch (Exception exp)
            { MessageBox.Show(exp.Message); }



        }


        private void clear()
        {

            txtcontruction.Text = "";
            txtcount.Text = "";
            txtdevref.Text = "";
            txtfinish.Text = "";
            txtlabdipsartref.Text = "";
            txtlabdipsref.Text = "";
            txtleadtime.Text = "";
            txtlengthmtr.Text = "";
            txtlocation.Text = "";
            txtlpono.Text = "";
            txtoldetfno.Text = "";
            txtoldetfnoadd.Text = "";
            txtoption.Text = "";
            txtpantoneref.Text = "";
            txtpricedate.Text = "";
            txtremark.Text = "";
            txtswatchdate.Text = "";
            txtcolor.Text = "";
            txt_width.Text = "";
            txt_rate.Text = "0.00";
            txt_moqqty.Text = "";
            txt_moqcol.Text = "";
            txt_art.Text = "";
            lblnewetfno.Text = "";
            chkoldetfno.Checked = false;
            txtoldetfno.Text = "";
            ddlsuppliername.Focus();
            txtdensity.Text = "";
            ddlcomposition.Text = "";
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void TXTSEARCHETFNO_KeyDown(object sender, KeyEventArgs e)
        {
            btnimageupdate.Visible = false;
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext(
    @"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
            if (e.KeyCode == Keys.Enter)
            {
                var getall = (from x in context.supplieretfdetails
                              join x2 in context.suppliercategories
                              on x.categoryid equals x2.categoryid
                              join x3 in context.suppliersubcategories
                              on x.subcategoryid equals x3.subcategoryid
                              where x.newetfno1 == TXTSEARCHETFNO.Text.Trim()
                              select new
                              {
                                  x.newetfno1,
                                  x.width,
                                  x.weight,
                                  x.actualweight,
                                  x.actualwidth,
                                  x.moqord,
                                  x.moqcol,
                                  x.leadingtime,
                                  x.finishtype,
                                  x.composition,
                                  x.contruction,
                                  x.pricecode,
                                  x2.categoryname,
                                  x3.subcategoryname,
                                  x.artno,
                                  x.yardcount,
                                  x.density,
                                  x.remark,
                                  x.supplierid,x.subcategoryid,x.categoryid


                              }).ToList();
                if (getall.Count() > 0)
                {
                    var getcategoryname = (from x in context.suppliercategories
                                           where x.categoryid == Convert.ToInt32(getall[0].categoryid)
                                           select x).ToList();

                    var getsubcategoryname = (from x in context.suppliersubcategories
                                              where x.subcategoryid == Convert.ToInt32(getall[0].subcategoryid)
                                              select x).ToList();

                    txtuparticalno.Text = getall[0].artno;
                    txtupcomposition.Text = getall[0].composition;
                    txtupweight.Text = getall[0].weight;
                    txtupwidth.Text = getall[0].width;
                    txtuppricecode.Text = getall[0].pricecode;
                    txtupmoqperclor.Text = getall[0].moqcol;
                    txtupmoqperorder.Text = getall[0].moqord;
                    txtupyardcnt.Text = getall[0].yardcount;
                    txtupleadtime.Text = getall[0].leadingtime;
                    txtupdensity.Text = getall[0].density;
                    txtupcontruction.Text = getall[0].contruction.Trim();
                    txtfinishtype.Text = getall[0].finishtype.Trim();
                    txtactualweigth.Text = getall[0].actualweight.Value.ToString();
                    txtactualwidth.Text = getall[0].actualwidth.Value.ToString();

                    textBox1.Text = "";
                    Bind_Supplier();
                    cmbsupplieramend.SelectedValue = Convert.ToInt32(getall[0].supplierid);
                    if (getall[0].remark != null)
                    {
                        textBox1.Text = getall[0].remark.Trim();
                    }
                    Bind_CategoryUPdate();
                    ddlUpdateCtg.SelectedValue = Convert.ToInt32(getall[0].categoryid);
                    Bind_SubcategoryUPdate(Convert.ToInt32(getall[0].categoryid));
                    ddlSubCtg.SelectedValue = Convert.ToInt32(getall[0].subcategoryid);
                    dataGridView1.DataSource = getall;
                    Common.gridcolor2(dataGridView1);
                }

                retriveimage_db();
            }

        }

        private void BTNUPDATE_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
            foreach (DataGridViewRow rw in dataGridView1.Rows)
            {
                this.Text = "PLEASE WAIT... WHILE UPDATING.";
                this.Enabled = false;
                //gvupdatefabric.Enabled = false;
                dataGridView1.Enabled = false;

                var getall = (from x in context.supplieretfdetails
                              where x.newetfno1 == TXTSEARCHETFNO.Text
                              select x).ToList();

                if (getall.Count() > 0)
                {
                    foreach (App_Code.supplieretfdetail sm in getall)
                    {
                        sm.weight = txtupweight.Text.Trim(); //rw.Cells["weight"].Value.ToString();
                        sm.width = txtupwidth.Text.Trim(); //rw.Cells["width"].Value.ToString();
                        sm.pricecode = txtuppricecode.Text.Trim(); //rw.Cells["contruction"].Value.ToString();
                        sm.composition = txtupcomposition.Text.Trim(); //rw.Cells["composition"].Value.ToString();
                        sm.artno = txtuparticalno.Text.Trim(); //rw.Cells["artno"].Value.ToString();
                        //sm.counteretf = rw.Cells["counteretf"].Value.ToString();
                        sm.yardcount = txtupyardcnt.Text.Trim();
                        sm.moqcol = txtupmoqperclor.Text.Trim();
                        sm.moqord = txtupmoqperorder.Text.Trim();
                        sm.leadingtime = txtupleadtime.Text.Trim();
                        sm.density = txtupdensity.Text.Trim();
                        sm.finishtype = txtfinishtype.Text.Trim();
                        sm.remark = textBox1.Text.Trim().ToUpper();
                        sm.contruction = txtupcontruction.Text.Trim();
                        sm.supplierid = Convert.ToInt32(cmbsupplieramend.SelectedValue.ToString());
                        sm.actualwidth = Convert.ToInt32(txtactualwidth.Text.Trim());
                        sm.actualweight = Convert.ToInt32(txtactualweigth.Text.Trim());
                        sm.categoryid = Convert.ToInt32(ddlUpdateCtg.SelectedValue.ToString());
                        sm.subcategoryid = Convert.ToInt32(ddlSubCtg.SelectedValue.ToString());
                        context.SubmitChanges();
                    }

                }

            }
            dataGridView1.Enabled = true;
            this.Enabled = true;
            this.Text = "UPDATE ETF NO ";
            var getall1 = (from x in context.supplieretfdetails
                           where x.newetfno1 == TXTSEARCHETFNO.Text
                           select x).ToList();
            dataGridView1.DataSource = getall1;
            Common.gridcolor1(dataGridView1);
            if (CHKIMAGE.Checked == true)
            {
                insert_etfimage();
            }
            MessageBox.Show("UPDATE DATA SUCCESSFULLY");

            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT BAROCDE STICKER ?,?", "SHOWROOM BAROCDE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                for (Int32 KN = 0; KN < Convert.ToInt32(TXTUPDATEBARCODE.Text); KN++)
                {
                    CreateBitmape(getall1[0].supplieretfid.ToString(), getall1[0].newetfno.Trim().ToString(), getall1[0].newetfno1.Trim().ToString(), getall1[0].width.Trim().ToString(), getall1[0].weight.Trim().ToString(), getall1[0].composition.Trim().ToString(), getall1[0].pricecode.Trim().ToString(), getall1[0].leadingtime.Trim().ToString(), getall1[0].artno.Trim().ToString(), "1", getall1[0].pricecode.Trim().ToString(), Convert.ToInt32(getall1[0].supplierid));
                    //BARCODE();
                }

            }
            txtupweight.Text = "";
            txtupwidth.Text = "";
            txtuppricecode.Text = "";
            txtupcomposition.Text = "";
            txtuparticalno.Text = "";
            txtupyardcnt.Text = "";
            txtupmoqperclor.Text = "";
            txtupmoqperorder.Text = "";
            txtupleadtime.Text = "";
            txtupdensity.Text = "";
            txtupcontruction.Text = "";
            textBox1.Text = "";

        }

        private void ddlswatchtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlswatchtype.Text == "SAMPLE LENGTH")
            {

                groupBox2.Visible = false;
                ddlengthtype.Enabled = true;
                txtlengthmtr.Enabled = true;
                txtlpono.Enabled = true;
            }
            if (ddlswatchtype.Text == "CARD")
            {
                groupBox2.Visible = false;
                ddlengthtype.Enabled = false;
                txtlpono.Enabled = false;
                txtlengthmtr.Enabled = false;
            }
            if (ddlswatchtype.Text == "HANGER")
            {
                groupBox2.Visible = false;
                ddlengthtype.Enabled = false;
                txtlpono.Enabled = false;
                txtlengthmtr.Enabled = false;
            }
            if (ddlswatchtype.Text == "LABDIPS")
            {
                groupBox2.Visible = true;
                ddlengthtype.Enabled = true;
                txtlpono.Enabled = true;
                txtlengthmtr.Enabled = false;
            }
            if (ddlswatchtype.Text == "HANDLOOM")
            {
                groupBox2.Visible = true;
                ddlengthtype.Enabled = true;
                txtlpono.Enabled = true;
                txtlengthmtr.Enabled = false;
            }

        }

        private void txt_art_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (chkoldetfno.Checked == true)
                {
                    BAL_Add_Febric balfeb = new BAL_Add_Febric();
                    DataTable dt2 = new DataTable();
                    lblnewetfno.Text = "";
                    string newetfno = string.Empty;
                    //gvsmplelength.DataSource = null;
                    //gvsmplelength.DataBind();
                    supplierpattern = GetSupplierName(Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()));

                    lblnewetfno.Text = supplierpattern + txtoldetfnoadd.Text;


                    dt2 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());
                    // txtetfno.Text = dt2.Rows[0]["etfno"].ToString();
                    //gvsmplelength.DataSource = null; gvsmplelength.DataBind();
                    if (dt2.Rows.Count > 0)
                    {
                        Bind_Subcategory(Convert.ToInt32(dt2.Rows[0]["categoryid"].ToString()));
                        ddlcategory.SelectedValue = (dt2.Rows[0]["categoryid"].ToString());
                        ddlsubcategory.SelectedValue = (dt2.Rows[0]["subcategoryid"].ToString());
                        Bind_Category();
                        txtleadtime.Text = dt2.Rows[0]["leadingtime"].ToString();
                        //txt_moqcol.Text = dt2.Rows[0]["moqcol"].ToString();
                        //txt_moqqty.Text = dt2.Rows[0]["moqord"].ToString();
                        txtcount.Text = dt2.Rows[0]["counteretf"].ToString();
                        //txtfinish.Text = dt2.Rows[0]["finishtype"].ToString();
                        txtdevref.Text = dt2.Rows[0]["devref"].ToString();
                        ddlcomposition.Text = dt2.Rows[0]["composition"].ToString();
                        txt_width.Text = dt2.Rows[0]["width"].ToString();
                        //Bind_WEIGHT();
                        ddlweight.Text = dt2.Rows[0]["weight"].ToString(); bind_febproducttype();
                        ddlproductfebtype.Text = dt2.Rows[0]["febproductid"].ToString();
                        txtcontruction.Text = dt2.Rows[0]["contruction"].ToString();
                        //txtpantoneref.Text = dt2.Rows[0]["pantoneref"].ToString();
                        _cntetfno = Convert.ToInt32(dt2.Rows[0]["newetfno1"].ToString());
                        lblnewetfno.Text = dt2.Rows[0]["newetfno"].ToString().Trim() + _cntetfno.ToString();
                        //gvsmplelength.DataSource = dt2;
                        //gvsmplelength.DataBind();
                        IsInsert = true;
                        txtlocation.Text = "";
                        txtfinish.Text = "";
                        txtcolor.Text = "";
                        //counter = "0000" + Convert.ToInt32(dt2.Rows[0]["newetfno"].ToString()) + 1;
                        //lblmsg.Text = "Swatch details found for this" + ddlsuppliername.SelectedItem.Text.ToUpper() + " particular art no: " + txt_art.Text.ToUpper() + "";
                        MessageBox.Show("Swatch details found for this" + ddlsuppliername.Text.ToUpper() + " particular art no: " + txt_art.Text.ToUpper() + "");
                    }
                }
                else if (chkoldetfno.Checked == false)
                {
                    //lblbarcodemsg.Text = "";
                    //bind_grid(txt_art.Text.Trim().ToString());
                    //GetETFNOandDetails();
                    if (txt_art.Text != "")
                    {
                        if (ddlsuppliername.SelectedValue != "") { GetETFNOandDetails(); }
                    }
                    else
                    {
                        lblnewetfno.Text = ""; //lblmsg.Text = ""; 
                    }
                }
            }
        }

        private void txt_art_Leave(object sender, EventArgs e)
        {
            if (chkoldetfno.Checked == true)
            {
                BAL_Add_Febric balfeb = new BAL_Add_Febric();
                DataTable dt2 = new DataTable();
                lblnewetfno.Text = "";
                string newetfno = string.Empty;
                //gvsmplelength.DataSource = null;
                //gvsmplelength.DataBind();
                supplierpattern = GetSupplierName(Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()));

                lblnewetfno.Text = supplierpattern + txtoldetfnoadd.Text;


                dt2 = balfeb.getalldetalsbysupplierid("getalldetalsbysupplierid", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), txt_art.Text.Trim().ToString());
                // txtetfno.Text = dt2.Rows[0]["etfno"].ToString();
                //gvsmplelength.DataSource = null; gvsmplelength.DataBind();
                if (dt2.Rows.Count > 0)
                {
                    Bind_Subcategory(Convert.ToInt32(dt2.Rows[0]["categoryid"].ToString()));
                    ddlcategory.SelectedValue = (dt2.Rows[0]["categoryid"].ToString());
                    ddlsubcategory.SelectedValue = (dt2.Rows[0]["subcategoryid"].ToString());
                    Bind_Category();
                    txtleadtime.Text = dt2.Rows[0]["leadingtime"].ToString();
                    //txt_moqcol.Text = dt2.Rows[0]["moqcol"].ToString();
                    //txt_moqqty.Text = dt2.Rows[0]["moqord"].ToString();
                    txtcount.Text = dt2.Rows[0]["counteretf"].ToString();
                    //txtfinish.Text = dt2.Rows[0]["finishtype"].ToString();
                    txtdevref.Text = dt2.Rows[0]["devref"].ToString();
                    ddlcomposition.Text = dt2.Rows[0]["composition"].ToString();
                    txt_width.Text = dt2.Rows[0]["width"].ToString();
                    //Bind_WEIGHT();
                    ddlweight.Text = dt2.Rows[0]["weight"].ToString(); bind_febproducttype();
                    ddlproductfebtype.Text = dt2.Rows[0]["febproductid"].ToString();
                    txtcontruction.Text = dt2.Rows[0]["contruction"].ToString();
                    //txtpantoneref.Text = dt2.Rows[0]["pantoneref"].ToString();
                    _cntetfno = Convert.ToInt32(dt2.Rows[0]["newetfno1"].ToString());
                    lblnewetfno.Text = dt2.Rows[0]["newetfno"].ToString().Trim() + _cntetfno.ToString();
                    //gvsmplelength.DataSource = dt2;
                    //gvsmplelength.DataBind();
                    IsInsert = true;
                    txtlocation.Text = "";
                    txtfinish.Text = "";
                    txtcolor.Text = "";
                    //counter = "0000" + Convert.ToInt32(dt2.Rows[0]["newetfno"].ToString()) + 1;
                    //lblmsg.Text = "Swatch details found for this" + ddlsuppliername.SelectedItem.Text.ToUpper() + " particular art no: " + txt_art.Text.ToUpper() + "";
                    MessageBox.Show("Swatch details found for this" + ddlsuppliername.Text.ToUpper() + " particular art no: " + txt_art.Text.ToUpper() + "");
                }
            }
            else if (chkoldetfno.Checked == false)
            {
                //lblbarcodemsg.Text = "";
                //bind_grid(txt_art.Text.Trim().ToString());
                //GetETFNOandDetails();
                if (txt_art.Text != "")
                {
                    if (ddlsuppliername.SelectedValue != "") { GetETFNOandDetails(); }
                }
                else
                {
                    lblnewetfno.Text = ""; //lblmsg.Text = ""; 
                }
            }
        }

        private void ddlcategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlcategory.SelectedIndex != 0)
            {
                if (ddlcategory.Text != "" && ddlcategory.Text != null && ddlcategory.Text != "--SELECT--" && ddlcategory.Text != "System.Data.DataRowView")
                {
                    Bind_Subcategory(Convert.ToInt32(ddlcategory.SelectedValue.ToString()));
                }
            }
        }
        public void Bind_Subcategory1(int id)
        {
            DataTable dt = new DataTable();
            BO_Add_Categorys objc = new BO_Add_Categorys();
            BAL_categorys balcate = new BAL_categorys();
            objc.CategoryID = Convert.ToInt32(id);
            //dt = balcate.getcategorys("getcategorys", objc);
            dt = balcate.subcategorynamebyid("subcategorynamebyid", objc);

            ddlsubcategory.DataSource = dt;
            ddlsubcategory.DisplayMember = "subcategoryname";
            ddlsubcategory.ValueMember = "subcategoryid";

        }

        private void chkoldetfno_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void bind_composition_master()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.IU_fabricdetails1("getcompositionlist");
            if (dt.Rows.Count > 0 && dt != null)
            {
                gvcomposition.DataSource = dt;
                Common.gridcolor1(gvcomposition);
            }
        }
        WebCam oWebCam = new WebCam();

        private void MAINETFLIST_Load(object sender, EventArgs e)
        {
            Bind_Supplier();
            bind_febproducttype(); bind_Categoryname_list();
            Bind_Category(); bind_PRODUCTNAME();

            bind_composition();
            bind_currency();
            bind_color();
            bind_composition_master();
            bind_Categoryname_master();
            txtcolor.Text = "";

            oWebCam = new WebCam();
            oWebCam.Dispose();
            //oWebCam.Container = pb;
            this.WindowState = FormWindowState.Maximized;
        }

        private void bind_PRODUCTNAME()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.IU_fabricdetails1("getfabproductdetails");
            if (dt.Rows.Count > 0 && dt != null)
            {
                gvproductname.DataSource = dt;
                Common.gridcolor1(gvproductname);
            }

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void txtcolor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT BAROCDE STICKER ?,?", "SHOWROOM BAROCDE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
                var getall1 = (from x in context.supplieretfdetails
                               where x.newetfno1 == TXTSEARCHETFNO.Text
                               select x).ToList();
                dataGridView1.DataSource = getall1;
                Common.gridcolor1(dataGridView1);

                MessageBox.Show("UPDATE DATA SUCCESSFULLY");

                if (DialogResult.Yes == MessageBox.Show("DO YOU WANT BAROCDE STICKER ?,?", "SHOWROOM BAROCDE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    for (Int32 KN = 0; KN < Convert.ToInt32(TXTUPDATEBARCODE.Text); KN++)
                    {
                        CreateBitmape(getall1[0].supplieretfid.ToString(), getall1[0].newetfno.Trim().ToString(), getall1[0].newetfno1.Trim().ToString(), getall1[0].width.Trim().ToString(), getall1[0].weight.Trim().ToString(), getall1[0].composition.Trim().ToString(), getall1[0].pricecode.Trim().ToString(), getall1[0].leadingtime.Trim().ToString(), getall1[0].artno.Trim().ToString(), "1", getall1[0].pricecode.Trim().ToString(), Convert.ToInt32(getall1[0].supplierid));
                        //BARCODE();
                    }
                }
            }
        }

        private void TXTSEARCHETFNO_TextChanged(object sender, EventArgs e)
        {

        }

        private bool Cheque_Unique()
        {
            bool flag = false;

            try
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();

                dt = bal.IU_fabricdetails("chkfabproductdetails", txtproductname_master.Text.ToString().Trim().ToUpper());
                if (dt == null || dt.Rows.Count <= 0)
                { flag = true; }
                else
                {
                    if (Convert.ToInt32(dt.Rows[0][0].ToString()) <= 0) { flag = true; }
                    else { flag = false; }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private bool Validation_productname()
        {
            bool flag = false;

            try
            {
                if (txtproductname_master.Text.ToString().Trim() == "" || txtproductname_master.Text.ToString().Trim() == null)
                { MessageBox.Show("Required FABRIC PRODUCT TYPE !"); txtproductname_master.Focus(); }
                else { flag = true; }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private void btnaddproductname_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");

            if (Validation_productname().Equals(true))
            {
                if (Cheque_Unique().Equals(true))
                {
                    App_Code.febricproductdetail f = new garment_erp2.App_Code.febricproductdetail()
                    {
                        febproudctname = txtproductname_master.Text.Trim().ToUpper(),
                    };

                    context.febricproductdetails.InsertOnSubmit(f);
                    context.SubmitChanges();
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY", "category");
                    bind_PRODUCTNAME();
                    bind_febproducttype();
                    ddlproductfebtype.Text = txtproductname_master.Text;
                    txtproductname_master.Text = ""; txtproductname_master.Focus();

                }
                else { MessageBox.Show("FABRIC PRODUCT TYPE  already exist!", "Error"); txtproductname_master.Focus(); }
            }

        }
        private bool Validation_cmp()
        {
            bool flag = false;

            try
            {
                if (txtcomposition_master.Text.ToString().Trim() == "" || txtcomposition_master.Text.ToString().Trim() == null)
                { MessageBox.Show("Required COMPOSITION NAME !"); txtcomposition_master.Focus(); }
                else { flag = true; }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private bool Cheque_Unique_cmp()
        {
            bool flag = false;

            try
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();

                dt = bal.IU_fabricdetails("check_getCMPONAME_showroom", txtcomposition_master.Text.ToString().Trim().ToUpper());
                if (dt == null || dt.Rows.Count <= 0)
                { flag = true; }
                else
                {
                    if (Convert.ToInt32(dt.Rows[0][0].ToString()) <= 0) { flag = true; }
                    else { flag = false; }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private void btnaddcomposition_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");

            if (Validation_cmp().Equals(true))
            {
                if (Cheque_Unique_cmp().Equals(true))
                {
                    App_Code.addcomposition a = new garment_erp2.App_Code.addcomposition()
                    {
                        composition = txtcomposition_master.Text.Trim().ToUpper(),

                    };
                    context.addcompositions.InsertOnSubmit(a);
                    context.SubmitChanges();
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY", "category");
                    bind_composition_master();
                    bind_composition();
                    ddlcomposition.Text = txtcomposition_master.Text;
                    txtcomposition_master.Text = ""; txtcomposition_master.Focus();
                }
                else { MessageBox.Show("COMPOSITION already exist!", "Error"); txtcomposition_master.Focus(); }
            }
        }

        private bool Validation_ctg()
        {
            bool flag = false;

            try
            {
                if (txtcategoryname.Text.ToString().Trim() == "" || txtcategoryname.Text.ToString().Trim() == null)
                { MessageBox.Show("Required categoryname !"); txtcategoryname.Focus(); }
                else { flag = true; }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private bool Cheque_Unique_ctg()
        {
            bool flag = false;

            try
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();

                dt = bal.IU_fabricdetails("check_getcategoryname_showroom1", txtcategoryname.Text.ToString().Trim().ToUpper());
                if (dt == null || dt.Rows.Count <= 0)
                { flag = true; }
                else
                {
                    if (Convert.ToInt32(dt.Rows[0][0].ToString()) <= 0) { flag = true; }
                    else { flag = false; }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }


        public void Bind_Subcategorybyctgid(int id)
        {
            DataTable dt = new DataTable();
            BO_Add_Categorys objc = new BO_Add_Categorys();
            BAL_categorys balcate = new BAL_categorys();
            objc.CategoryID = Convert.ToInt32(id);
            //dt = balcate.getcategorys("getcategorys", objc);
            dt = balcate.subcategorynamebyid("subcategorynamebyid", objc);

            gvsubcategoryname.DataSource = dt;

        }
        private void bind_Categoryname_list()
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt1 = null;
            dt = bal.IU_fabricdetails1("getcategoryname_showroom");
            dt1 = bal.Getpklist("getsubcategoryname_showroom");
            if (dt.Rows.Count > 0 && dt != null)
            {
                comboBox1.DataSource = dt;
                comboBox1.ValueMember = "categoryid";
                comboBox1.DisplayMember = "categoryname";
            }
            gvsubcategoryname.DataSource = dt1;
            gvsubcategoryname.Columns["categoryid"].Visible = false;
        }
        private void bind_Categoryname_master()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.Getpklist("getcategoryname_showroom");
            if (dt.Rows.Count > 0 && dt != null)
            {
                gvcategoryname.DataSource = dt;
            }

        }


        private void btnaddctg_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");

            if (Validation_ctg().Equals(true))
            {
                if (Cheque_Unique_ctg().Equals(true))
                {
                    App_Code.suppliercategory s = new garment_erp2.App_Code.suppliercategory()
                    {
                        categoryname = txtcategoryname.Text.Trim().ToUpper(),
                    };

                    context.suppliercategories.InsertOnSubmit(s);
                    context.SubmitChanges();
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY", "category");
                    bind_Categoryname_master();

                    ddlcategory.Text = txtcategoryname.Text.Trim().ToUpper();

                    txtcategoryname.Text = ""; txtcategoryname.Focus();

                }
                else { MessageBox.Show("Categoryname already exist!", "Error"); txtcategoryname.Focus(); }
            }

        }

        private bool Validation_subctg()
        {
            bool flag = false;

            try
            {
                if (txtsubcategoryname.Text.ToString().Trim() == "" || txtsubcategoryname.Text.ToString().Trim() == null)
                { MessageBox.Show("Required sub categoryname !"); txtsubcategoryname.Focus(); }
                else { flag = true; }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private bool Cheque_Unique_subcategory()
        {
            bool flag = false;

            try
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();

                dt = bal.IU_fabricdetails_subcategorynamebycategoryid("check_getsubcategoryname_showroom", txtsubcategoryname.Text.ToString().Trim().ToUpper(), Convert.ToInt32(comboBox1.SelectedValue.ToString()));
                if (dt == null || dt.Rows.Count <= 0)
                { flag = true; }
                else
                {
                    if (Convert.ToInt32(dt.Rows[0][0].ToString()) <= 0) { flag = true; }
                    else { flag = false; }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void btnadd_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");

            if (Validation_subctg().Equals(true))
            {
                if (Cheque_Unique_subcategory().Equals(true))
                {
                    App_Code.suppliersubcategory s = new garment_erp2.App_Code.suppliersubcategory()
                    {
                        categoryid = Convert.ToInt32(comboBox1.SelectedValue.ToString()),
                        subcategoryname = txtsubcategoryname.Text.Trim().ToUpper(),
                    };

                    context.suppliersubcategories.InsertOnSubmit(s);
                    context.SubmitChanges();
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY", "category");
                    Bind_Subcategorybyctgid(Convert.ToInt32(comboBox1.SelectedValue.ToString()));
                    ddlsubcategory.Text = txtsubcategoryname.Text;
                    txtsubcategoryname.Text = ""; txtsubcategoryname.Focus(); ;

                }
                else { MessageBox.Show("Sub Categoryname already exist!", "Error"); txtsubcategoryname.Focus(); }
            }
        }

        private bool Validation_COLOR()
        {
            bool flag = false;

            try
            {
                if (txtmastercolor.Text.ToString().Trim() == "" || txtmastercolor.Text.ToString().Trim() == null)
                { MessageBox.Show("Required COLOR name !"); txtmastercolor.Focus(); }
                else { flag = true; }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private bool Cheque_Unique_COLOR()
        {
            bool flag = false;

            try
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();

                dt = bal.IU_fabricdetails("check_getcolor_showroom", txtmastercolor.Text.ToString().Trim().ToUpper());
                if (dt == null || dt.Rows.Count <= 0)
                { flag = true; }
                else
                {
                    if (Convert.ToInt32(dt.Rows[0][0].ToString()) <= 0) { flag = true; }
                    else { flag = false; }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private void btnaddcolor_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");

            if (Validation_COLOR().Equals(true))
            {
                if (Cheque_Unique_COLOR().Equals(true))
                {
                    App_Code.addcolormaster a = new garment_erp2.App_Code.addcolormaster()
                    {
                        color = txtmastercolor.Text.Trim().ToUpper(),
                    };

                    context.addcolormasters.InsertOnSubmit(a);
                    context.SubmitChanges();
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY", "COLOR");
                    bind_color();
                    bind_master_color();
                    txtcolor.Text = txtmastercolor.Text;
                    txtmastercolor.Text = ""; txtmastercolor.Focus();

                }
                else { MessageBox.Show("COLOR already exist!", "Error"); txtcolor.Focus(); }
            }
        }

        private void bind_master_color()
        {

            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.IU_fabricdetails1("getcolormaster");
            if (dt.Rows.Count > 0 && dt != null)
            {
                gvcolor.DataSource = dt;
                Common.gridcolor2(gvcolor);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            oWebCam.Load();
            oWebCam.OpenConnection();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            oWebCam.SaveImage();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            oWebCam.Dispose();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            pnlimageview.Visible = false;

        }

        private void btnimageupdate_Click(object sender, EventArgs e)
        {
            pnlimageview.Visible = true;
            pnlimageview.BringToFront();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT BAROCDE STICKER ?,?", "IT ACCESSORIES BAROCDE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                if (gvITAccessories.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvITAccessories.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvITAccessories.SelectedRows[k].Index;

                        string _idno = string.Empty;

                        _idno = Convert.ToString(gvITAccessories["id", selectedIndex].Value.ToString());


                        string _companyname = string.Empty;

                        _companyname = Convert.ToString(gvITAccessories["companyname", selectedIndex].Value.ToString());

                        string _dept = string.Empty;

                        _dept = Convert.ToString(gvITAccessories["dept", selectedIndex].Value.ToString());


                        string _brandandmodelno = string.Empty;

                        _brandandmodelno = Convert.ToString(gvITAccessories["brandandmodelno", selectedIndex].Value.ToString());

                        string _currentuser = string.Empty;

                        _currentuser = Convert.ToString(gvITAccessories["_currentuser", selectedIndex].Value.ToString());

                        string _type = string.Empty;

                        _type = Convert.ToString(gvITAccessories["type", selectedIndex].Value.ToString());

                        CreateBitmape_itaccessories(_idno, _companyname, _dept, _brandandmodelno, _currentuser, _type);

                    }
                }

            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext(@"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
            //var getall1 = (from x in context.ITACCESSORies
            //               select x).ToList();
            //gvITAccessories.DataSource = getall1;
            //Common.gridcolor1(gvITAccessories);

        }

        private void txtbarcode_TextChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.getsupplieretflistbyid("GETNCLISTSENDTOCUSTOMERBYNCIDETFDETAILS", Convert.ToString(txtbarcode.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                dtmerge1.Merge(dt);
                GVNCITEMADD.DataSource = dtmerge1;
                Common.gridcolor2(GVNCITEMADD);
                txtbarcode.Text = ""; txtbarcode.Focus();
                //GETDETAILSBYNCIDZERO


            }
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(GVNCITEMADD.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < GVNCITEMADD.Rows.Count; i++)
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

        private void button9_Click(object sender, EventArgs e)
        {
            //getdateonoutlookexpress();
            //getexcell();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(GVNCITEMADD, sfd.FileName);
                MessageBox.Show("Data Exported");
            }
        }

        private void GVNCITEMADD_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void label60_Click(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void ddlUpdateCtg_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlUpdateCtg.SelectedIndex != 0)
            {
                if (ddlUpdateCtg.Text != "" && ddlUpdateCtg.Text != null && ddlUpdateCtg.Text != "--SELECT--" && ddlUpdateCtg.Text != "System.Data.DataRowView")
                {
                    Bind_SubcategoryUPdate(Convert.ToInt32(ddlUpdateCtg.SelectedValue.ToString()));
                }
            }
        }
    }
}
