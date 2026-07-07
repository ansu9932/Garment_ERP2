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
using garment_erp2.App_Code;
using System.IO;


namespace garment_erp2.fabricstore
{
    public partial class pklistdetails : Form
    {
        string NUMBER = "";
        DataTable dtmain = new DataTable();
        DataTable dtlocationmerg = new DataTable();
        DataTable dtmerge_exportexcell = new DataTable();

        public pklistdetails()
        {
            InitializeComponent();
        }

        private void gvfabricprint_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }
        public void bind_pklist()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvpklist.DataSource = null;
            dt = bal.Getpklist("getpackinglistdetails");
            dtmain = null;
            if (dt.Rows.Count > 0)
            {
                dtmain = dt;
                gvpklist.DataSource = dt;

                gvpklist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvpklist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


                gvpklist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvpklist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvpklist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            }
        }
        private void pklistdetails_Load(object sender, EventArgs e)
        {
            control_disable();
            bind_pklist();
            BIND_MARK();
            BIND_lpono();
            BIND_ETF();
            Bin_Color();
            bind_location();
            bind_inv();
            
            
        }

        private void bind_inv()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.Getpklist("getpklistbyinvoiceonly");
            if (dt.Rows.Count > 0)
            {
                ddlinvoiceno.DataSource = dt;
                ddlinvoiceno.DisplayMember = "invoicereferenceno";
                ddlinvoiceno.ValueMember = "invoicereferenceno";
            }
        }

        private void bind_location()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_fabricdetails1("bindlocation1");
            if (dt.Rows.Count > 0)
            {
                ddllocation.DataSource = dt;
                ddllocation.DisplayMember = "location";
                ddllocation.ValueMember = "location";
            }
        }

        private void BIND_lpono()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            dt = bal.Gettrimsstock1("bindlpono");
            if (dt.Rows.Count > 0)
            {


                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i]["LPONO"].ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtlpono.AutoCompleteCustomSource = loc1;
            }
            else { txtlpono.AutoCompleteCustomSource.Clear(); }


        }
        private void BIND_MARK()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.IU_fabricdetails1("bindmark");
            if (dt.Rows.Count > 0)
            {
                txtmark.DataSource = dt;
                txtmark.DisplayMember = "mark";
                txtmark.ValueMember = "mark";
            }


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

        private void control_disable()
        {
            txtmark.Enabled = false;
            txtcolor.Enabled = false;
            txtetfno.Enabled = false;
            txtlpono.Enabled = false;
            dptfrom.Enabled = false;
            dptto.Enabled = false;
            ddllocation.Enabled = false;
            TXTCOMPANYROLL.Enabled = false;
            ddlinvoiceno.Enabled = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvpklist.DataSource = null;
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;
            dt = bal.Getpklist("getpklist");

            if (dt.Rows.Count > 0)
            {
                if (chkdate.Checked == true)
                {
                    dt = bal.Getpklistbydatewise("getpklistbysearchdatewise", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMM/yyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMM/yyy"));
                }

                if (chketfno.Checked == true)
                {
                    dt = bal.IU_fabricdetails("searchETFNO", (txtetfno.Text.Trim()));

                }

                if (chklpono.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dt.DefaultView;
                    dv1.RowFilter = "lpono='" + txtlpono.Text.Trim().ToUpper() + "'";
                    dt = dv1.ToTable();


                }
                if (chkcolor.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "color='" + txtcolor.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();

                }
                if (CHKMARK.Checked == true)
                {
                    dt = bal.IU_fabricdetails("searchmark", txtmark.Text.Trim());

                }
                if (dt.Rows.Count > 0)
                {

                    bool _ISROLL = false;
                    if (rbtyes.Checked == true)
                    {
                        _ISROLL = true;
                        DataView dv111 = new DataView();
                        dv111 = dt.DefaultView;
                        dv111.RowFilter = "isrollissued='" + _ISROLL + "'";
                        dt = dv111.ToTable();
                    }
                    if (rbtno.Checked == true)
                    {
                        _ISROLL = false;
                        DataView dv111 = new DataView();
                        dv111 = dt.DefaultView;
                        dv111.RowFilter = "isrollissued='" + _ISROLL + "'";
                        dt = dv111.ToTable();
                    }

                    if (checkBox5.Checked == true)
                    {
                        DataView dv1111 = new DataView();
                        dv1111 = dt.DefaultView;
                        dv1111.RowFilter = "invoicereferenceno='" + ddlinvoiceno.Text.Trim().ToUpper() + "'";
                        dt = dv1111.ToTable();
                    }

                    this.Text = "FABRIC PACKING LIST DETAILS";
                    this.Enabled = true;

                    dtmain = null;
                    dtmain = dt;
                    gvpklist.DataSource = dt;
                    dtmerge_exportexcell = dt;
                    gvpklist.EnableHeadersVisualStyles = false;

                    gvpklist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                    gvpklist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                    gvpklist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                    gvpklist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    gvpklist.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;
                    gvpklist.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;

                    gvpklist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                    gvpklist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                    this.gvpklist.GridColor = Color.Black;
                    this.gvpklist.BorderStyle = BorderStyle.FixedSingle;
                    this.gvpklist.CellBorderStyle =
                        DataGridViewCellBorderStyle.Single;
                    this.gvpklist.RowHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;
                    this.gvpklist.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;
                }
                else
                {

                    this.Text = "FABRIC PACKING LIST DETAILS";
                    this.Enabled = true;

                    MessageBox.Show("MATCHED DATA NOT FOUND!");
                }
            }

        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            //print option

            try
            {
                if (DialogResult.Yes == MessageBox.Show("DO You Want to Print this stock record?", "Edit Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    //decimal ostk = 0;

                    System.Data.DataTable dtreport = new System.Data.DataTable();
                    BAL_booking bal = new BAL_booking();
                    dtreport = dtmain;
                    if (dtreport.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report("fabricpackinglist", "", dtreport, "P");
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

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dptfrom.Enabled = true; dptto.Enabled = true; dptfrom.Focus();
            }
            else if (chkdate.Checked == false)
            {
                dptfrom.Enabled = false; dptto.Enabled = false;
            }
        }

        private void chklpono_CheckedChanged(object sender, EventArgs e)
        {
            if (chklpono.Checked == true)
            {
                txtlpono.Enabled = true; txtlpono.Text = ""; txtlpono.Focus();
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
                txtetfno.Enabled = true; txtetfno.Focus();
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
                txtcolor.Text = ""; txtcolor.Focus(); txtcolor.Enabled = true;
            }
            else if (chkcolor.Checked == false)
            {
                txtcolor.Enabled = false; txtcolor.Text = "";
            }
        }

        private void txtlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click

                this.btnDelete.PerformClick();
            }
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

        private void pklistdetails_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //barcode print 
            erpdbDataContext context = new erpdbDataContext();
            //for (int i = 0; i < gvpklist.Rows.Count; i++)
            // {
            if (checkBox4.Checked == true)
            {

                foreach (DataGridViewRow dr in GVLOCATION.Rows)
                {
                    if (dr.Cells[0].Value != null)
                    {

                        //Column 2 is the name column

                        //if ((gvpklist.Rows[i].Cells[0].Value.ToString()) != null && (gvpklist.Rows[i].Cells[0].Value.ToString()) != "null")
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {
                            int j = 0;

                            //Int32 _pklistuploadid = Convert.ToInt32(gvpklist.Rows[i].Cells["pklistuploadid"].Value.ToString());

                            Int32 _pklistuploadid = Convert.ToInt32(dr.Cells["pklistuploadid"].Value.ToString());
                            var getdetails = (from x in context.packinglistuploadeddetails
                                              where x.pklistuploadid == _pklistuploadid
                                              select x).ToList();
                            if (getdetails.Count() > 0)
                            {

                                CreateBitmape(getdetails[0].etfno, Convert.ToInt32(getdetails[0].lpono), getdetails[0].color, getdetails[0].codex, Convert.ToInt32(getdetails[0].rollno), getdetails[0].composition, Convert.ToDecimal(getdetails[0].receivedqty), getdetails[0].uniteqty, getdetails[0].location, getdetails[0].mark);

                            }
                        }
                    }
                }

            }
            else
            {

                foreach (DataGridViewRow dr in gvpklist.Rows)
                {
                    //if (dr.Cells[0].Value != null)
                    //{

                    //Column 2 is the name column

                    //if ((gvpklist.Rows[i].Cells[0].Value.ToString()) != null && (gvpklist.Rows[i].Cells[0].Value.ToString()) != "null")
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {
                        int j = 0;

                        //Int32 _pklistuploadid = Convert.ToInt32(gvpklist.Rows[i].Cells["pklistuploadid"].Value.ToString());

                        Int32 _pklistuploadid = Convert.ToInt32(dr.Cells["pklistuploadid"].Value.ToString());
                        var getdetails = (from x in context.packinglistuploadeddetails
                                          where x.pklistuploadid == _pklistuploadid
                                          select x).ToList();
                        if (getdetails.Count() > 0)
                        {

                            CreateBitmape(getdetails[0].etfno, Convert.ToInt32(getdetails[0].lpono), getdetails[0].color, getdetails[0].codex, Convert.ToInt32(getdetails[0].rollno), getdetails[0].composition, Convert.ToDecimal(getdetails[0].receivedqty), getdetails[0].uniteqty, getdetails[0].location, getdetails[0].mark);

                        }
                    }
                }

            }
        }
        void pqr(object o, PrintPageEventArgs e)
        {
            string url = string.Empty;
            url = "D://BARCODE/" + NUMBER + ".jpeg";

            System.Drawing.Image i = System.Drawing.Image.FromFile(url);
            Point p = new Point(100, 100);
            e.Graphics.DrawImage(i, p);
        }
        public void CreateBitmape(string etfno, Int32 lpono, string color, string codex, Int32 rollno, string composition, decimal receivedqty, string unitqty, string location, string mark)
        {
            //CreateBitmape(getdetails[0].etfno, getdetails[0].lpono, getdetails[0].color, getdetails[0].codex, getdetails[0].rollno, composition, getdetails[0].receivedqty, getdetails[0].uniteqty);

            string Code = codex;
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
            oGraphics.DrawString("\nETFNO:        " + etfno + "\nCOLOR:        " + color + " \nLPONO                   " + lpono + "     \nQTY:               " + receivedqty + "   " + unitqty + "       \nROLL NO:    " + rollno + "              \nLOCATION :           " + location + " ", oFont2, oBrushWrite, oPoint1);
            //}
            //else { oGraphics.DrawString("\nNEW ETFNO:        " + newetfno + " \nWIDTH                   " + width + "     \nWEIGHT:               " + weight + "       \nCOMPOSITION:    " + composition + "              \nCODE:                     " + "NULL" + " \nLOCATION :           " + location + " ", oFont2, oBrushWrite, oPoint1); }
            //Response.ContentType = "image/jpeg";
            //oBitmap.Save(Response.OutputStream, ImageFormat.Jpeg);
            NUMBER = Code;
            oBitmap.Save("D://BARCODE/" + NUMBER + ".jpeg");
            //lblbarcodemsg.Text = "BARCODE NO : " + str;

            //System.Drawing.Image i = System.Drawing.Image.FromFile("D:\\BARCODE\\" + str + ".jpeg");


            //pd.PrinterSettings.PrinterName = String.Format("{0}", @"\\SOHEL-PC ON\ZD");
            //pd.PrinterSettings.PrinterName = printerName;

            //pd.PrinterSettings.PrinterName = "\\SOHEL-PC\\ZD ON SOHEL-PC";
            //pd.PrinterSettings.PrinterName = @"\\SOHEL-PC\\ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = @"\\alex-PC\ZD";
            //pd.PrinterSettings.PrinterName = @"\\alex-PC\ZDesigner TLP 2844";

            //Type t = Type.GetTypeFromProgID("WScript.Network");
            //t.InvokeMember("SetDefaultPrinter", System.Reflection.BindingFlags.InvokeMethod, null, o, new object[] { name });

            string _computername = string.Empty;
            _computername = TXTCOMPUTERNAME.Text.Trim();
            //pd.PrinterSettings.PrinterName = @"\\" + _computername + "\\" + GetDefaultPrinter() + "";
            pd.PrinterSettings.PrinterName = _computername.Trim();
            

            //pd.PrinterSettings.PrinterName = @"\\rk\ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = @"\\SOHEL-PC\ZD";

            pd.PrintPage += new PrintPageEventHandler(pqr);

            //@"\\printserver\printer1"

            //pd.PrinterSettings.PrinterName = String.Format("{0}", @"\\SOHEL-PC ON\ZD");

            //string _computername = string.Empty;
            _computername = TXTCOMPUTERNAME.Text.Trim();
            //pd.PrinterSettings.PrinterName = @"\\" + _computername + "\\" + GetDefaultPrinter() + "";
            pd.PrinterSettings.PrinterName = _computername.Trim();
            
            //pd.PrinterSettings.PrinterName = @"\\rk\ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = @"\\SOHEL-PC\ZD";
            //pd.PrinterSettings.PrinterName = @"\\SOHEL-PC\\ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = @"\\alex-PC\\ZD";
            //pd.PrinterSettings.PrinterName = @"\\alex-PC\ZDesigner TLP 2844";

            for (Int32 j = 0; j < 3; j++)
            {
                Print(pd.PrinterSettings.PrinterName, codex, etfno, color, receivedqty, rollno, unitqty, lpono, mark, location);
            }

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
        public void Print(string printerName, string docName, string ETFNO, string color, decimal receivedqty, Int32 ROLLNO, string unitqty, Int32 lpono, string mark, string location)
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
                "A85,5,0,4,1,1,N,\"" + "ETF NO :" + ETFNO + "" + "\"\n";

                st1 +=
                "A85,37,0,4,1,1,N,\"" + "LPO NO :" + lpono + "" + "\"\n";

                st1 +=
                "A85,67,0,4,1,1,N,\"" + "COLOR :" + color + "\"\n";

                st1 +=
                "A85,97,0,4,1,1,N,\"" + "ROLL NO:" + docName + "    [" + mark + "] \"\n";

                st1 +=
                 "A85,127,0,4,1,1,N,\"" + "QTY :" + receivedqty + "  " + unitqty + "\"\n";

                st1 +=
                "A85,157,0,4,1,1,N,\"" + "NET WEIGHT:" + "" + "\"\n";

                st1 +=
                "A85,187,0,4,1,1,N,\"" + "LOCATION :" + location + "\"\n";

                st1 +=
                "B85,217,0,1,4,12,160,B,\"" + docName + "/" + ROLLNO + "\"\n";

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

        private void CHKMARK_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKMARK.Checked == true)
            {
                txtmark.Text = ""; txtmark.Enabled = true; txtmark.Focus();

            }
            else if (CHKMARK.Checked == false)
            {
                txtmark.Enabled = false; txtmark.Text = "";
            }

        }

        private void btnupdatepackinglist_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            //UPDATE grv
            decimal _receivedqty = decimal.Zero;
            string _invoiceno = string.Empty;
            string _location = string.Empty;
            string _color = string.Empty;
            string _etfno = string.Empty;
            Int32 _lpono = 0;

            Int32 _grvitemid = 0;
            decimal _unitprice = decimal.Zero;
            decimal _totaltrimsamt = decimal.Zero;
            string _currencyname = string.Empty;
            Int32 _sizeqty = 0;
            string _unitinqty = string.Empty;

            if (DialogResult.Yes == MessageBox.Show(" DO YOU WANT TO UPDATE LOCATION FABRIC PACKING LIST?,?", "PACKING LIST UPDATE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [UPDATING  Please Wait...]";
                this.Enabled = false;


                foreach (DataGridViewRow dr in GVLOCATION.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                    {

                        _grvitemid = Convert.ToInt32(dr.Cells["pklistuploadid"].Value.ToString());

                        if (_grvitemid > 0)
                        {
                            string _LOCATION = string.Empty;

                            _LOCATION = (dr.Cells["LOCATION"].Value.ToString());


                            var getdetailbyid = (from x in context.packinglistuploadeddetails
                                                 where x.pklistuploadid == _grvitemid
                                                 select x).ToList();
                            if (getdetailbyid.Count() > 0)
                            {

                                try
                                {
                                    foreach (packinglistuploadeddetail bitem in getdetailbyid)
                                    {
                                        bitem.location = (dr.Cells["LOCATION"].Value.ToString());

                                        context.SubmitChanges();

                                    }

                                    this.Text = "FABRIC PACKING LIST DETAILS";
                                    this.Enabled = true;

                                    context.SubmitChanges();


                                }
                                catch (Exception e1)
                                {
                                    this.Text = "FABRIC PACKING LIST DETAILS";
                                    this.Enabled = true;

                                    Console.WriteLine(e1);
                                }
                            }
                        }
                    }
                }
                MessageBox.Show("SELECTED ROW's UPDATED DATA SUCCESSFULY", "update stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnDelete.PerformClick();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvpklist.DataSource = null;
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;
            dt = bal.IU_fabricdetails1("chkrange");
            if (dt.Rows.Count > 0)
            {
                this.Text = "PACKING LIST DETAILS";
                this.Enabled = true;
                gvpklist.DataSource = dt;
                Common.gridcolor1(gvpklist);
            }
        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvpklist.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvpklist.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvpklist);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvpklist.Columns.Count - 1 && iRowIndex <= gvpklist.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvpklist[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];


                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey];
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }
        }
        private DataGridViewCell GetStartCell(DataGridView dgView)
        {
            //get the smallest row,column index
            if (dgView.SelectedCells.Count == 0)
                return null;

            int rowIndex = dgView.Rows.Count - 1;
            int colIndex = dgView.Columns.Count - 1;

            foreach (DataGridViewCell dgvCell in dgView.SelectedCells)
            {
                if (dgvCell.RowIndex < rowIndex)
                    rowIndex = dgvCell.RowIndex;
                if (dgvCell.ColumnIndex < colIndex)
                    colIndex = dgvCell.ColumnIndex;

            }

            return dgView[colIndex, rowIndex];
        }


        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard();

            //Clear selected cells
            foreach (DataGridViewCell dgvCell in gvpklist.SelectedCells)
                dgvCell.Value = string.Empty;
        }
        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard();

        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PasteClipboardValue();
        }

        private Dictionary<int, Dictionary<int, string>> ClipBoardValues(string clipboardValue)
        {
            Dictionary<int, Dictionary<int, string>> copyValues = new Dictionary<int, Dictionary<int, string>>();

            String[] lines = clipboardValue.Split('\n');

            for (int i = 0; i <= lines.Length - 1; i++)
            {
                copyValues[i] = new Dictionary<int, string>();
                String[] lineContent = lines[i].Split('\t');

                //if an empty cell value copied, then set the dictionay with an empty string
                //else Set value to dictionary
                if (lineContent.Length == 0)
                    copyValues[i][0] = string.Empty;
                else
                {
                    for (int j = 0; j <= lineContent.Length - 1; j++)
                        copyValues[i][j] = lineContent[j];
                }
            }
            return copyValues;
        }

        private void gvpklist_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard();
                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue();
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvpklist.Rows)
            {

                dr.Cells[0].Value = true;

            }
        }

        private void ddllocation_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void GVLOCATION_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                MessageBox.Show("LOCATION WISE PRINT WILL COME");
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                ddllocation.Enabled = true; ddllocation.Focus();
            }
            else if (checkBox2.Checked == false)
            {
                ddllocation.Enabled = false;
                GVLOCATION.DataSource = null;
            }
        }

        private void GVLOCATION_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvpklist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvpklist_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvpklist.Rows[e.RowIndex];
            if (tblrow.Cells["isrollissued"].Value.ToString().ToUpper() == "TRUE")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
            {
                TXTCOMPANYROLL.Enabled = true; TXTCOMPANYROLL.Text = ""; TXTCOMPANYROLL.Focus();
            }
            else if (checkBox3.Checked == false)
            {
                TXTCOMPANYROLL.Enabled = false; TXTCOMPANYROLL.Text = "";

            }
        }

        private void TXTCOMPANYROLL_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();

                if (checkBox3.Checked == true)
                {
                    DataTable dt = new DataTable();
                    dt = bal.IU_bomlist1("searchbycompanyroll", (TXTCOMPANYROLL.Text.Trim()));
                    GVLOCATION.DataSource = dt;
                    Common.gridcolor1(GVLOCATION);
                }
            }
        }
        private void ddllocation_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GVLOCATION.DataSource = null;
                erpdbDataContext context = new erpdbDataContext();
                if (checkBox2.Checked == true)
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = bal.IU_fabricdetails("locationwisedetails", ddllocation.Text.Trim().ToUpper());
                    if (dt.Rows.Count > 0)
                    {
                        //dtlocationmerg.Merge(dt);

                        if (chketfno.Checked == true)
                        {
                            DataView dv1 = new DataView();
                            dv1 = dt.DefaultView;
                            dv1.RowFilter = "ETFNO='" + txtetfno.Text.Trim().ToUpper() + "'";
                            dt = dv1.ToTable();
                        }
                        GVLOCATION.DataSource = dt;
                        Common.gridcolor1(GVLOCATION);
                    }
                }
                else
                {
                    GVLOCATION.DataSource = null;
                }

            }
        }
        protected string ExportDatatableToHtml(DataTable dt)
        {
            StringBuilder strHTMLBuilder = new StringBuilder();

            strHTMLBuilder.Append("<html >");
            strHTMLBuilder.Append("<head>");
            strHTMLBuilder.Append("</head>");
            strHTMLBuilder.Append("<body>");

            strHTMLBuilder.Append("<table border='1px' cellpadding='1' cellspacing='1' bgcolor='lightyellow' style='font-   family:Garamond; font-size:smaller'>");
            strHTMLBuilder.Append("<tr >");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<td >");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</td>");
            }
            strHTMLBuilder.Append("</tr>");
            foreach (DataRow myRow in dt.Rows)
            {
                strHTMLBuilder.Append("<tr >");
                foreach (DataColumn myColumn in dt.Columns)
                {
                    strHTMLBuilder.Append("<td >");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }
                strHTMLBuilder.Append("</tr>");
            }
            //Close tags.  
            strHTMLBuilder.Append("</table>");
            strHTMLBuilder.Append("</body>");
            strHTMLBuilder.Append("</html>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }
        private void button4_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "pklist.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                string HtmlBody = ExportDatatableToHtml(dtmerge_exportexcell);
                Encoding utf16 = Encoding.GetEncoding(1254);
                byte[] output = utf16.GetBytes(HtmlBody);

                FileStream fs = new FileStream(sfd.FileName, FileMode.Create);
                BinaryWriter bw = new BinaryWriter(fs);
                bw.Write(output, 0, output.Length);
                bw.Flush();
                bw.Close();
                fs.Close();
                MessageBox.Show("Convert Export To Excell Sheet Successfully");
            }
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked == true)
            {
                ddlinvoiceno.Enabled = true; ddlinvoiceno.Focus();
            }
            else if (checkBox5.Checked == false)
            {

                ddlinvoiceno.Enabled = false;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
