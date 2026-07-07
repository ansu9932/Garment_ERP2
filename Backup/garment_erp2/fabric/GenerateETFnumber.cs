using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Drawing.Printing;
using System.Drawing.Imaging;

namespace garment_erp2.fabric
{
    public partial class GenerateETFnumber : Form
    {
        string supplierpattern = "";
        Int32 _cntetfno = 0;
        string NUMBER = "";
        bool IsInsert = false;
        string RateCode = "";
        Common c = new Common();
        BO_Add_samplelengthlibrary objlib = new BO_Add_samplelengthlibrary();
        BAL_Add_SampleLegthlibrary ballib = new BAL_Add_SampleLegthlibrary();
        string path = string.Empty;
        string fname = string.Empty;

        public GenerateETFnumber()
        {
            InitializeComponent();
        }

        private void GenerateETFnumber_Load(object sender, EventArgs e)
        {
            Bind_Supplier();
            bind_febproducttype();
            Bind_Category();
            bind_composition();
            bind_currency();
            bind_color();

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

        private void ddlcategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlcategory.Text != "" && ddlcategory.Text != null && ddlcategory.Text != "--SELECT--" && ddlcategory.Text != "System.Data.DataRowView")
            {
                Bind_Subcategory(Convert.ToInt32(ddlcategory.SelectedValue.ToString()));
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
            url = "D://BARCODE/" + NUMBER + ".jpeg";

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
            oBitmap.Save("D://BARCODE/" + NUMBER + ".jpeg");
            //lblbarcodemsg.Text = "BARCODE NO : " + str;

            //System.Drawing.Image i = System.Drawing.Image.FromFile("D:\\BARCODE\\" + str + ".jpeg");

            pd.PrinterSettings.PrinterName = @"\\showroom\ZDesigner TLP 2844";

            pd.PrintPage += new PrintPageEventHandler(pqr);

            //@"\\printserver\printer1"

            pd.PrinterSettings.PrinterName = @"\\showroom\ZDesigner TLP 2844";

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

        private void chkoldetfno_CheckedChanged(object sender, EventArgs e)
        {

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
        private bool Validation_ETFNO()
        {
            bool flag = false;

            try
            {

                if (ddlswatchtype.Text.ToString().Trim() == "" || ddlswatchtype.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Please Select Swatch Type!"); ddlswatchtype.Focus();
                }
                else if (txtcontruction.Text.ToString().Trim() == "" || txtcontruction.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required CONTRUCTION !"); txtcontruction.Focus();
                }
                else if (txtleadtime.Text.ToString().Trim() == "" || txtleadtime.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required LeadTime !"); txtleadtime.Focus();
                }
                else if (txt_art.Text.ToString().Trim() == "" || txt_art.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Art No!"); txt_art.Focus();
                }
                else if (ddlproductfebtype.Text.ToString().Trim() == "" || ddlproductfebtype.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Fabric Productname!"); ddlproductfebtype.Focus();
                }
                //else if (txtpantoneref.Text.ToString().Trim() == "" || txtpantoneref.Text.ToString().Trim() == null)
                //{
                //    MessageBox.Show("Required Pantoneref!"); txtpantoneref.Focus();
                //}
                else if (ddlweight.Text.Trim() == "" || ddlweight.Text.Trim() == null)
                { MessageBox.Show("Required Weight!", "Error"); ddlweight.Focus(); }

                else if (txt_width.Text.Trim() == "" || txt_width.Text.Trim() == null)
                { MessageBox.Show("Required Width!", "Error"); txt_width.Focus(); }

                else if (txt_moqcol.Text.Trim() == "" || txt_moqcol.Text.Trim() == null)
                { MessageBox.Show("Required moq/color!", "Error"); txt_moqcol.Focus(); }

                else if (txt_moqqty.Text.Trim() == "" || txt_moqqty.Text.Trim() == null)
                { MessageBox.Show("Required moq/qty!", "Error"); txt_moqqty.Focus(); }

                else if (txt_rate.Text.Trim() == "" || txt_rate.Text.Trim() == null)
                { MessageBox.Show("Required Rate!", "Error"); txt_rate.Focus(); }

                else if (ddlcurrency.Text.Trim() == "" || ddlcurrency.Text.Trim() == null)
                { MessageBox.Show("Required Currency!", "Error"); ddlcurrency.Focus(); }

                else if (ddlpriceunit.Text.Trim() == "" || ddlpriceunit.Text.Trim() == null)
                { MessageBox.Show("Required PriceUnit!", "Error"); ddlpriceunit.Focus(); }

                else if (txtcount.Text.Trim() == "" || txtcount.Text.Trim() == null)
                { MessageBox.Show("Required Counterref!", "Error"); txtcount.Focus(); }

                else if (txtfinish.Text.Trim() == "" || txtfinish.Text.Trim() == null)
                { MessageBox.Show("Required Finishing Ref!", "Error"); txtfinish.Focus(); }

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
                    //gvsmplelength.DataSource = null;
                    //gvsmplelength.DataBind();
                    //Bitmap b = (Bitmap)pb.Image;
                    //fname = Application.StartupPath + "\\FABRICSHOWROOMIMAGE\\" + _cntetfno + ".JPEG";
                    
                    //b.Save(fname, System.Drawing.Imaging.ImageFormat.Jpeg);
                    //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                    //App_Code.fabricshowroomimagedetail i = new garment_erp2.App_Code.fabricshowroomimagedetail()
                    //{
                    //    etfno = _cntetfno.ToString(),
                    //    imagename = _cntetfno + ".JPEG",
                    //};
                    //context.fabricshowroomimagedetails.InsertOnSubmit(i);
                    //context.SubmitChanges();

                    MessageBox.Show(lblnewetfno.Text + " ETF NO GENERATED ", "FABRIC NUMBER", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (DialogResult.Yes == MessageBox.Show("DO YOU WANT BAROCDE STICKER ?,?", "SHOWROOM BAROCDE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {
                        BARCODE();
                    }

                }

            }
        }

        private void BARCODE()
        {
            App_Code.erpdbDataContext d = new garment_erp2.App_Code.erpdbDataContext();
            if (ddlswatchtype.Text == "SAMPLE LENGTH")
            {

                var all = (from x in d.supplieretfdetails
                           join x2 in d.samplelengthlibraries
                           on x.newetfno1 equals x2.newetfno1 into g
                           join x3 in d.barcodedetails
                           on g.Single().smplengthid equals x3.libid
                           where x.artno == txt_art.Text.ToString()
                           select new
                           {
                               x.etfno,
                               x.newetfno1,
                               x.weight,
                               g.Single().pricedatecode,
                               x.width,
                               x.newetfno,
                               x3.codetex,
                               x3.libid,
                               g.Single().location,
                               x.pricecode,
                               x.composition,
                               x.artno,
                           }).ToList();

                if (all.Count() > 0)
                {

                    CreateBitmape((all[0].codetex), all[0].etfno, all[0].newetfno1, all[0].width, all[0].weight, all[0].composition, all[0].pricecode, all[0].location, all[0].artno, all[0].pricedatecode, all[0].newetfno);
                }

            }
            if (ddlswatchtype.Text == "CARD")
            {

                var all = (from x in d.supplieretfdetails
                           join x2 in d.hangerlibraries
                           on x.newetfno1 equals x2.newetfno1 into g
                           join x3 in d.barcodedetails
                           on g.Single().hangerid equals x3.libid
                           where x.artno == txt_art.Text.ToString()
                           select new
                           {
                               x.etfno,
                               x.newetfno1,
                               x.weight,
                               x.width,
                               x3.libid,
                               x.newetfno,
                               g.Single().pricedatecode,
                               g.Single().location,
                               x.pricecode,
                               x3.codetex,
                               x.composition,
                               x.artno,
                           }).ToList();

                if (all.Count() > 0)
                {
                    CreateBitmape((all[0].codetex), all[0].etfno, all[0].newetfno1, all[0].width, all[0].weight, all[0].composition, all[0].pricecode, all[0].location, all[0].artno, all[0].pricedatecode, all[0].newetfno);
                }

            }
            if (ddlswatchtype.Text == "HANGER")
            {

                var all = (from x in d.supplieretfdetails
                           join x2 in d.hangerlibraries
                           on x.newetfno1 equals x2.newetfno1 into g
                           join x3 in d.barcodedetails
                           on g.Single().hangerid equals x3.libid
                           where x.artno == txt_art.Text.ToString()
                           select new
                           {
                               x.etfno,
                               x.newetfno1,
                               x.weight,
                               x.newetfno,
                               x.width,
                               x3.libid,
                               g.Single().pricedatecode,
                               g.Single().location,
                               x.pricecode,
                               x3.codetex,
                               x.composition,
                               x.artno,
                           }).ToList();

                if (all.Count() > 0)
                {
                    CreateBitmape((all[0].codetex), all[0].etfno, all[0].newetfno1, all[0].width, all[0].weight, all[0].composition, all[0].pricecode, all[0].location, all[0].artno, all[0].pricedatecode, all[0].newetfno);
                }

            }
            if (ddlswatchtype.Text == "LABDIPS")
            {

                var all = (from x in d.supplieretfdetails
                           join x2 in d.handlooplibraries
                           on x.newetfno1 equals x2.newetfno1 into g
                           join x3 in d.barcodedetails
                           on g.Single().labdipslibid equals x3.libid
                           where x.artno == txt_art.Text.ToString()
                           select new
                           {
                               x.etfno,
                               x.newetfno1,
                               x.weight,
                               x.newetfno,
                               x3.codetex,
                               x.width,
                               x3.libid,
                               g.Single().location,
                               g.Single().pricedatecode,
                               x.pricecode,
                               x.composition,
                               x.artno,
                           }).ToList();

                if (all.Count() > 0)
                {
                    CreateBitmape((all[0].codetex), all[0].etfno, all[0].newetfno1, all[0].width, all[0].weight, all[0].composition, all[0].pricecode, all[0].location, all[0].artno, all[0].pricedatecode, all[0].newetfno);
                }

            }

            if (ddlswatchtype.Text == "HANDLOOM")
            {

                var all = (from x in d.supplieretfdetails
                           join x2 in d.handlooplibraries
                           on x.newetfno1 equals x2.newetfno1 into g
                           join x3 in d.barcodedetails
                           on g.Single().labdipslibid equals x3.libid
                           where x.artno == txt_art.Text.ToString()
                           select new
                           {
                               x.etfno,
                               x.newetfno1,
                               x.weight,
                               x3.codetex,
                               x.newetfno,
                               x.width,
                               x3.libid,
                               g.Single().location,
                               g.Single().pricedatecode,
                               x.pricecode,
                               x.composition,
                               x.artno,
                           }).ToList();


                if (all.Count() > 0)
                {
                    CreateBitmape((all[0].codetex), all[0].etfno, all[0].newetfno1, all[0].width, all[0].weight, all[0].composition, all[0].pricecode, all[0].location, all[0].artno, all[0].pricedatecode, all[0].newetfno);
                }

            }
        }

        public void CreateBitmape(string barcodeno, string newetfno, string newetfno1, string width, string weight, string composition, string pricecode, string location, string artno, string pricedate, string code1)
        {

            string Code = barcodeno.ToString();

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
            oGraphics.DrawString("\nNEW ETFNO:        " + newetfno1 + "\nART NO:        " + artno + " \nWIDTH                   " + width + "     \nWEIGHT:               " + weight + "       \nCOMPOSITION:    " + composition + "              \nCODE:                     " + pricecode + " " + pricedate + " " + newetfno + " \nLOCATION :           " + location + " ", oFont2, oBrushWrite, oPoint1);
            //}
            //else { oGraphics.DrawString("\nNEW ETFNO:        " + newetfno + " \nWIDTH                   " + width + "     \nWEIGHT:               " + weight + "       \nCOMPOSITION:    " + composition + "              \nCODE:                     " + "NULL" + " \nLOCATION :           " + location + " ", oFont2, oBrushWrite, oPoint1); }
            //oBitmap.Save(Response.OutputStream, ImageFormat.Jpeg);
            NUMBER = Code;
            oBitmap.Save("D://BARCODE/" + NUMBER + ".jpeg");
            //lblbarcodemsg.Text = "BARCODE NO : " + str;

            //System.Drawing.Image i = System.Drawing.Image.FromFile("D:\\BARCODE\\" + str + ".jpeg");
            PrinterSettings settings = new PrinterSettings();
            //@"\\" + guestComputer + "\\SignInPrinter";
            //@"\\\\" + guestComputer + "\\SignInPrinter";

            pd.PrinterSettings.PrinterName = "\\\\showroom\\ZDesigner TLP 2844";

            //pd.PrinterSettings.PrinterName = "\\\\sohel-pc\\" + GetDefaultPrinter() + "";
            //pd.PrinterSettings.PrinterName = "\\\\server\\ZDesigner TLP 2844";
            pd.PrintPage += new PrintPageEventHandler(pqr);

            //@"\\printserver\printer1"
            //"\\showroom\\ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = @"\\sohel-pc\" + GetDefaultPrinter();

            //pd.PrinterSettings.PrinterName = "\\\\sohel-pc\\" + GetDefaultPrinter() + "";
            pd.PrinterSettings.PrinterName = "\\\\showroom\\ZDesigner TLP 2844";

            //lblprinterpath.Text = pd.PrinterSettings.PrinterName;
            Print(pd.PrinterSettings.PrinterName, NUMBER, newetfno1.ToString(), newetfno.ToString(), artno, width, weight, composition, pricecode, location, pricedate, "");

            //Print(pd.PrinterSettings.PrinterName, NUMBER, newetfno1.ToString(), newetfno.ToString(), artno, width, weight, composition, pricecode, location, pricedate);

            //SendBytesToPrinter(pd.PrinterSettings.PrinterName, NUMBER, newetfno1.ToString(), newetfno.ToString(), artno, width, weight, composition, pricecode, location, pricedate);
        }
        [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, Int32 dwCount, out Int32 dwWritten);

        public void Print(string printerName, string docName, string newetfno1, string newetfno, string artno, string width, string weight, string composition, string pricecode, string location, string pricedate, string cod1)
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
                "Q406,024\n";

                st1 +=
                "q831\n";

                st1 +=
                "\rN\n";


                st1 +=
                "A85,5,0,4,1,1,N,\"" + "NEW ETF NO :" + newetfno1 + "" + "" + cod1 + "" + "\"\n";

                st1 +=
                "A85,37,0,4,1,1,N,\"" + "ART NO:" + "00" + artno + "00" + "" + "\"\n";

                st1 +=
                "A85,67,0,4,1,1,N,\"" + "COMPOSITION :" + composition + "\"\n";

                st1 +=
                "A85,97,0,4,1,1,N,\"" + "WEIGHT :" + weight + "\"\n";

                st1 +=
                 "A85,127,0,4,1,1,N,\"" + "WIDTH :" + width + "\"\n";

                st1 +=
                "A85,157,0,4,1,1,N,\"" + "REF CODE :" + pricecode + "  " + pricedate + "  " + newetfno + "\"\n";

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

        private void txt_art_TextChanged(object sender, EventArgs e)
        {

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

        private void btnclear_Click(object sender, EventArgs e)
        {
            clear();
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
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bind_color(); bind_composition(); bind_currency(); bind_febproducttype(); Bind_Category(); Bind_Subcategory(Convert.ToInt32(ddlcategory.SelectedValue.ToString()));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string fpath = txtpath.Text;
                string[] str = txtpath.Text.ToString().Split('\\');
                fname = str[str.Length - 1];
                //str = fname.Split('.');
                //string fext = str[str.Length - 1];
                //fname = txtBillNo.Text.Trim() + "." + fext.Trim();

                //File saving structur -- Supplier Name >> Bill No >> file name
                if (fpath != "")
                {
                    if (System.IO.File.Exists(txtpath.Text))
                    {
                        //Check validation of Not Null for PurchaseId, Supplier Id, SupplierName, Bill No 

                        if (!System.IO.Directory.Exists(Application.StartupPath + "\\SellDocuments\\" + lblnewetfno.Text.ToString()))
                        {
                            System.IO.Directory.CreateDirectory(Application.StartupPath + "\\SellDocuments\\" + lblnewetfno.Text.ToString().Trim());
                        }

                        //Save file as Image_Path = fname;
                        //System.IO.Directory.CreateDirectory(Application.StartupPath + "\\SellDocuments\\" + lblnewetfno.Text.ToString().Trim());
                        string path = Application.StartupPath + "\\SellDocuments\\" + "\\" + lblnewetfno.Text.ToString().Trim();
                        string imgpath = path;
                        pb.Image.Save(path + "\\" + fname);
                        int iHeight = 0;
                        int iWidth = 0;
                        int tHeight = 0;
                        int tWidth = 0;
                        int borderHeight = 0;
                        int borderWidth = 0;
                        int borderSize = 6;
                        System.Drawing.Image image = System.Drawing.Image.FromFile(txtpath.Text.ToString());
                        iHeight = image.Height;
                        iWidth = image.Width;
                        tHeight = 520;
                        tWidth = 393;
                        // create the actual thumbnail image 
                        borderHeight = tHeight;
                        borderWidth = tWidth;
                        //resize by calling function and passing size parameters 
                        System.Drawing.Image thumbnailimage = ImageCrop(image, borderWidth, borderHeight, tWidth, tHeight, borderSize);
                        //thumbnailimage.Save(Application.StartupPath + "/Upload_Photo/";

                        imgpath = imgpath.Trim() + fname.Trim();
                        if (!System.IO.File.Exists(imgpath))
                        {
                            thumbnailimage.Save(imgpath);
                        }
                        else
                        {
                            System.IO.File.Delete(imgpath);
                            thumbnailimage.Save(imgpath);
                        }

                        //Invoice_DocAdd();

                        pb.Image = ImageCrop(image, borderWidth, borderHeight, tWidth, tHeight, borderSize);


                    }
                    else { MessageBox.Show("File not found!", "Error"); }
                }
                else
                {
                    MessageBox.Show("Please Select File!", "Error");
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }
        private System.Drawing.Image ImageCrop(System.Drawing.Image imgPhoto, int Width, int Height, int dWidth, int dHeight, int bWidth)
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
        private void button3_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Get Data";
            openFileDialog1.InitialDirectory = @"C:\";
            openFileDialog1.RestoreDirectory = true;
            openFileDialog1.Filter = "Images (*.BMP;*.JPG;*.JPEG;*.PNG)|*.BMP;*.JPG;*.JPEG;*.PNG|All files (*.*)|*.*";
            openFileDialog1.ShowDialog();

            DialogResult dr = this.openFileDialog1.ShowDialog();
            if (dr == System.Windows.Forms.DialogResult.OK)
            {
                // Read the files
                foreach (String file in openFileDialog1.FileNames)
                {
                    // Create a PictureBox.
                    try
                    {
                        Image loadedImage = Image.FromFile(file);
                        pb.Height = loadedImage.Height;
                        pb.Width = loadedImage.Width;
                        pb.Image = loadedImage;
                        txtpath.Text = openFileDialog1.FileName;
                    }
                    catch (Exception ex)
                    {
                        // Could not load the image - probably related to Windows file system permissions.
                        MessageBox.Show("Cannot display the image: " + file.Substring(file.LastIndexOf('\\'))
                            + ". You may not have permission to read the file, or " +
                            "it may be corrupt.\n\nReported error: " + ex.Message);
                    }
                }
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
        
    }
}