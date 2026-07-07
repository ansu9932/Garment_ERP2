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
    public partial class FabricBarcodeStickerPrint : Form
    {
        public FabricBarcodeStickerPrint()
        {
            InitializeComponent();
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GetBarcodeStickerPrintbyETFandColorOnly();
            }

        }

        private void GetBarcodeStickerPrintbyETFandColorOnly()
        {
            gvsizebreakdownlist.Columns.Clear();
            BAL_Add_Febric BALFAB = new BAL_Add_Febric();

            DataTable dt = new DataTable(); gvsizebreakdownlist.DataSource = dt;
            dt = BALFAB.GetBarcodeStickerPrintbyETFandColorOnly("GetBarcodeStickerPrintbyETFandColorOnly", txtinvoiceno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvsizebreakdownlist.DataSource = dt; Common.gridcolor2(gvsizebreakdownlist);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                gvsizebreakdownlist.Columns.Add(btn);
                btn.HeaderText = "Print";
                btn.Text = "Click Me";
                btn.Name = "btnBarocdePrint";
                btn.UseColumnTextForButtonValue = true;


            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //foreach (DataGridViewRow dr in gvsizebreakdownlist.Rows)
            //{
            //    CreateBitmape(dr.Cells["factoryname"].Value.ToString(), dr.Cells["etfno"].Value.ToString(), dr.Cells["color"].Value.ToString(), dr.Cells["qty/uom"].Value.ToString(), dr.Cells["location"].Value.ToString(), dr.Cells["$rate"].Value.ToString(), dr.Cells["WIDTH"].Value.ToString(), dr.Cells["WEIGHT"].Value.ToString(), dr.Cells["COMPOSITION"].Value.ToString());


            //}
            MessageBox.Show("NOT ALLOWED TO TAKE BARCODE PRINT..!");
        }

        void pqr(object o, PrintPageEventArgs e)
        {
            string url = string.Empty;
            url = "D://BARCODE/DEMO.jpeg";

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


        public void CreateBitmape(string factoryname_EURO, string factoryname_ugf, string factoryname_india, string etfno, string color, string _euroqty, string _ugfqty, string indiaqty, string _eurolocation, string _ugflocation, string _indialocation, string _eurorate, string _ugfrate, string _indiarate, string _eurowidth, string _ugfwidth, string _indiawidth, string _euroweight, string _ugfweight, string _indiaweight, string _eurocmp, string _ugfcmp, string _indcmp, string _ttlqtyallfactory)
        {

            string Code = factoryname_EURO.ToString() + factoryname_ugf.ToString() + factoryname_india.ToString();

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
            //}
            //else { oGraphics.DrawString("\nNEW ETFNO:        " + newetfno + " \nWIDTH                   " + width + "     \nWEIGHT:               " + weight + "       \nCOMPOSITION:    " + composition + "              \nCODE:                     " + "NULL" + " \nLOCATION :           " + location + " ", oFont2, oBrushWrite, oPoint1); }
            //oBitmap.Save(Response.OutputStream, ImageFormat.Jpeg);
            //lblbarcodemsg.Text = "BARCODE NO : " + str;

            //System.Drawing.Image i = System.Drawing.Image.FromFile("D:\\BARCODE\\" + str + ".jpeg");
            PrinterSettings settings = new PrinterSettings();
            //@"\\" + guestComputer + "\\SignInPrinter";
            //@"\\\\" + guestComputer + "\\SignInPrinter";

            //pd.PrinterSettings.PrinterName = "\\\\SOHEL-PC\\ZDesigner TLP 2844 (Copy 1)";
            //pd.PrinterSettings.PrinterName = TXTPATH.Text.Trim(); //@"\\Bhsrti-PC\" + GetDefaultPrinter() + "";
            pd.PrinterSettings.PrinterName = @"\\showroom\" + GetDefaultPrinter() + "";

            //pd.PrinterSettings.PrinterName = "\\\\sohel-pc\\" + GetDefaultPrinter() + "";
            //pd.PrinterSettings.PrinterName = "\\\\server\\ZDesigner TLP 2844";
            pd.PrintPage += new PrintPageEventHandler(pqr);

            //@"\\printserver\printer1"
            //"\\showroom\\ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = @"\\sohel-pc\" + GetDefaultPrinter();

            //pd.PrinterSettings.PrinterName = "\\\\sohel-pc\\" + GetDefaultPrinter() + "";
            //pd.PrinterSettings.PrinterName = @"\\showroom\ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = "\\\\SOHEL-PC\\ZDesigner TLP 2844 (Copy 1)";
            //pd.PrinterSettings.PrinterName = TXTPATH.Text.Trim();  //@"\\Bhsrti-PC\" + GetDefaultPrinter() + "";
            pd.PrinterSettings.PrinterName = @"\\showroom\" + GetDefaultPrinter() + "";

            //lblprinterpath.Text = pd.PrinterSettings.PrinterName;
            //Print(pd.PrinterSettings.PrinterName, factoryname, "", etfno, color, qty, Location, rate, _weight, _width, _composition, _ugffactory, _ugfqty);
            Print(pd.PrinterSettings.PrinterName, factoryname_EURO, factoryname_ugf, factoryname_india, etfno, color, _euroqty, _ugfqty, indiaqty, _eurolocation, _ugflocation, _indialocation, _eurorate, _ugfrate, _indiarate, _eurowidth, _ugfwidth, _indiawidth, _euroweight, _ugfweight, _indiaweight, _eurocmp, _ugfcmp, _indcmp, _ttlqtyallfactory);
            //Print(pd.PrinterSettings.PrinterName, NUMBER, newetfno1.ToString(), newetfno.ToString(), artno, width, weight, composition, pricecode, location, pricedate);

            //SendBytesToPrinter(pd.PrinterSettings.PrinterName, NUMBER, newetfno1.ToString(), newetfno.ToString(), artno, width, weight, composition, pricecode, location, pricedate);
        }
        [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, Int32 dwCount, out Int32 dwWritten);

        public void Print(string printerName, string factoryname_EURO, string factoryname_ugf, string factoryname_india, string etfno, string color, string _euroqty, string _ugfqty, string indiaqty, string _eurolocation, string _ugflocation, string _indialocation, string _eurorate, string _ugfrate, string _indiarate, string _eurowidth, string _ugfwidth, string _indiawidth, string _euroweight, string _ugfweight, string _indiaweight, string _eurocmp, string _ugfcmp, string _indcmp, string _ttlqtyallfactory)
        {


            System.
           IntPtr lhPrinter = new System.IntPtr();

            DOCINFO di = new DOCINFO();

            int pcWritten = 0;

            string st1;

            di.pDocName = "";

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
               "\rN\n";

                st1 +=
                "A85,12,0,4,1,1,N,\"" + "ETF NO :        "+ etfno + "" + "" + "\"\n";

                st1 +=
                "A85,37,0,4,1,1,N,\"" + "COLOR :        " + color + "\"\n";

                st1 +=
                "A85,67,0,4,1,1,N,\"" + "COMPOSITION :  " + _eurocmp + "\"\n";

                st1 +=
                "A85,97,0,4,1,1,N,\"" + "WIDTH :        " + _eurowidth + "\"\n";


                st1 +=
                "A85,127,0,4,1,1,N,\"" + "WEIGHT :      " + _euroweight + "\"\n";


                st1 +=
                "A85,157,0,4,1,1,N,\"" + "REF CODE :    " + _eurorate + "\"\n";

                st1 +=
                "A85,187,0,4,1,1,N,\"" + "EURO" + " : " + "[ " + _euroqty + "] " + "\"\n";

                st1 +=
                "A85,227,0,4,1,1,N,\"" + "UGF" + "  : " + "[ " + _ugfqty + " ] " + "\"\n";

                st1 +=
                "A85,257,0,4,1,1,N,\"" + "INDIA" + ": " + "[ " + indiaqty + " ] " + "\"\n";


                
                st1 +=
                "A85,290,0,4,1,1,N,\"" + "TOTAL : " + "[ " + (_ttlqtyallfactory) + "] " + "\"\n";
                
                st1 +=
                "A85,340,0,4,1,1,N,\"" + "Print Date : " + DateTime.Now + "\"\n";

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

        private void gvsizebreakdownlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsizebreakdownlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == gvsizebreakdownlist.Columns["btnBarocdePrint"].Index && e.RowIndex >= 0)
            {
                string _factoryname = string.Empty;
                string _etfno = string.Empty;
                string _color = string.Empty;
                string _location = string.Empty;
                string _qtyinuom = string.Empty;
                string _rate = string.Empty;

                string _width = string.Empty;
                string _weight = string.Empty;
                string _composition = string.Empty;

                _factoryname = gvsizebreakdownlist["factoryname", e.RowIndex].Value.ToString();
                _etfno = gvsizebreakdownlist["etfno", e.RowIndex].Value.ToString();
                _color = gvsizebreakdownlist["color", e.RowIndex].Value.ToString();

                DataTable dt = new DataTable();
                DataTable dt_EURO = new DataTable();
                DataTable dt_UGF = new DataTable();
                DataTable dt_INDIA = new DataTable();
                DataTable dt_all = new DataTable();

                BAL_Add_Febric BALFAB = new BAL_Add_Febric();
                dt_EURO = BALFAB.GetBarcodeStickerPrintbyETFandColorOnly1("GetBarcodeStickerPrintbyETFandColorOnly1_EURO", _etfno, _color);
                dt_UGF = BALFAB.GetBarcodeStickerPrintbyETFandColorOnly1("GetBarcodeStickerPrintbyETFandColorOnly1_UGF", _etfno, _color);
                dt_INDIA = BALFAB.GetBarcodeStickerPrintbyETFandColorOnly1("GetBarcodeStickerPrintbyETFandColorOnly1_INDIA", _etfno, _color);
                dt_all = BALFAB.GetBarcodeStickerPrintbyETFandColorOnly1("GetBarcodeStickerPrintbyETFandColorOnly1_All", _etfno, _color);

                string _eurostring = string.Empty;
                string _euroqty = string.Empty;
                string _EURORATE = string.Empty;
                string _EUROLOCATION = string.Empty;
                string _EUROWEIGHT = string.Empty;
                string _EUROWIDTH = string.Empty;
                string _EUROCOMPOSITION = string.Empty;

                string _ugfstring = string.Empty;
                string _ugfqty = "0";
                string _UGFlOCATION = string.Empty;
                string _UGFRATE = string.Empty;
                string _UGFWEIGHT = string.Empty;
                string _UGFWIDTH = string.Empty;
                string _UGFCOMPOSITION = string.Empty;

                string _INDIAstring = string.Empty;
                string _INDIAqty = "0";
                string _INDIALOCATION = string.Empty;
                string _INDIARATE = string.Empty;
                string _INDIAWEIGHT = string.Empty;
                string _INDIAWIDTH = string.Empty;
                string _INDIACOMPOSITION = string.Empty;


                if (dt_EURO.Rows.Count > 0)
                {


                    _eurostring = "EURO";
                    _euroqty = dt_EURO.Rows[0]["qtyuom"].ToString();
                    _EURORATE = dt_EURO.Rows[0]["$RATE"].ToString();
                    _EUROLOCATION = dt_EURO.Rows[0]["LOCATION"].ToString();
                    _EUROWEIGHT = dt_EURO.Rows[0]["WEIGHT"].ToString();  // gvsizebreakdownlist["WEIGHT", e.RowIndex].Value.ToString();
                    _EUROWIDTH = dt_EURO.Rows[0]["WIDTH"].ToString();  //gvsizebreakdownlist["WIDTH", e.RowIndex].Value.ToString();
                    _EUROCOMPOSITION = dt_EURO.Rows[0]["COMPOSITION"].ToString();  //gvsizebreakdownlist["COMPOSITION", e.RowIndex].Value.ToString();

                }
                if (dt_UGF.Rows.Count > 0)
                {


                    _ugfstring = "UGF";
                    _ugfqty = dt_UGF.Rows[0]["qtyuom"].ToString();
                    _UGFRATE = dt_UGF.Rows[0]["$RATE"].ToString();
                    _UGFlOCATION = dt_UGF.Rows[0]["LOCATION"].ToString();
                    _UGFWEIGHT = dt_UGF.Rows[0]["WEIGHT"].ToString();  // gvsizebreakdownlist["WEIGHT", e.RowIndex].Value.ToString();
                    _UGFWIDTH = dt_UGF.Rows[0]["WIDTH"].ToString();  //gvsizebreakdownlist["WIDTH", e.RowIndex].Value.ToString();
                    _UGFCOMPOSITION = dt_UGF.Rows[0]["COMPOSITION"].ToString();  //gvsizebreakdownlist["COMPOSITION", e.RowIndex].Value.ToString();
                }
                if (dt_INDIA.Rows.Count > 0)
                {


                    _INDIAstring = "INDIA";
                    _INDIAqty = dt_INDIA.Rows[0]["qtyuom"].ToString();
                    _INDIARATE = dt_INDIA.Rows[0]["$RATE"].ToString();
                    _INDIALOCATION = dt_INDIA.Rows[0]["LOCATION"].ToString();
                    _INDIAWEIGHT = dt_INDIA.Rows[0]["WEIGHT"].ToString();  // gvsizebreakdownlist["WEIGHT", e.RowIndex].Value.ToString();
                    _INDIAWIDTH = dt_INDIA.Rows[0]["WIDTH"].ToString();  //gvsizebreakdownlist["WIDTH", e.RowIndex].Value.ToString();
                    _INDIACOMPOSITION = dt_INDIA.Rows[0]["COMPOSITION"].ToString();  //gvsizebreakdownlist["COMPOSITION", e.RowIndex].Value.ToString();

                }

                //_location = dt.Rows[0]["LOCATION"].ToString(); //gvsizebreakdownlist["LOCATION", e.RowIndex].Value.ToString();
                ////_qtyinuom = dt.Rows[0]["qty/uom"].ToString();  //gvsizebreakdownlist["qty/uom", e.RowIndex].Value.ToString();
                //_rate = dt.Rows[0]["$rate"].ToString();    //gvsizebreakdownlist["$rate", e.RowIndex].Value.ToString();

                //_weight = dt.Rows[0]["WEIGHT"].ToString();  // gvsizebreakdownlist["WEIGHT", e.RowIndex].Value.ToString();
                //_width = dt.Rows[0]["WIDTH"].ToString();  //gvsizebreakdownlist["WIDTH", e.RowIndex].Value.ToString();
                //_composition = dt.Rows[0]["COMPOSITION"].ToString();  //gvsizebreakdownlist["COMPOSITION", e.RowIndex].Value.ToString();

                string _ttlqty = "0";
                _ttlqty = dt_all.Rows[0][0].ToString();
                //CreateBitmape(_factoryname, _etfno, _color, _euroqty, _location, _rate, _width, _weight, _composition, _ugfstring, _ugfqty);
                CreateBitmape(_eurostring, _ugfstring, _INDIAstring, _etfno, _color, _euroqty, _ugfqty, _INDIAqty, _EUROLOCATION, _UGFlOCATION, _INDIALOCATION, _EURORATE, _UGFRATE, _INDIARATE, _EUROWIDTH, _UGFWIDTH, _INDIAWIDTH, _EUROWEIGHT, _UGFWEIGHT, _INDIAWEIGHT, _EUROCOMPOSITION, _UGFCOMPOSITION, _INDIACOMPOSITION, _ttlqty);


            }
        }

        private void FabricBarcodeStickerPrint_Load(object sender, EventArgs e)
        {

        }

        private void FabricBarcodeStickerPrint_Load_1(object sender, EventArgs e)
        {

        }
    }
}
