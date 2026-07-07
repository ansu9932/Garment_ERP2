using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;


namespace garment_erp2.PackingDept
{
    public partial class SelectedPackingListPackingProcess : Form
    {
        List<string> ls = new List<string>();
        List<string> ls1 = new List<string>();
        List<string> lsratio = new List<string>();
        Int32 _startincartno1 = 0;
        Int32 _endingcartno1 = 0;
        Int32 _tsize = 0;
        Int32 _tsizeqty = 0;
        Int32 _tcrtn = 0;
        Int32 _eachsizeqty = 0;
        Int32 _unibox = 0;
        Int32 _csizeqty = 0;
        DataTable dtplpklist = new DataTable();
        DataTable dtfnlpklist = new DataTable();
        DataTable readytoshipqtyexporttoexcel = new DataTable();


        public Int32 _POID = 0;
        public Int32 _Mid = 0;
        public string _BuyerStyelno = string.Empty;
        public string _BuyerOrdno = string.Empty;
        public string _PONO = string.Empty;
        public string _Color = string.Empty;
        public SelectedPackingListPackingProcess()
        {
            InitializeComponent();
        }
        private void GETSIZEBREAKUPLISTBYPONO(string _pono, string _color)
        {

            GVSIZECHARTLIST.Columns.Clear();
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            bal_add_accountinvoice balm = new bal_add_accountinvoice();
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = balm.INVOICEDETAILSBYPONO("onlysizeGETSIZEBREAKUPLISTBYPONO", _pono, _color);

            if (dtwaist.Rows.Count > 0)
            {

                dc1 = new DataColumn("SIZE", typeof(string));
                dc32 = new DataColumn("TYPE", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dc32);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["size"].ToString().ToUpper(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                Int32 ttlsizeqty = 0;
                DataRow dr_POQTY = dt.NewRow();

                dc31 = new DataColumn("TOTAL", typeof(string));
                dt.Columns.Add(dc31);
                GVSIZECHARTLIST.DataSource = dt;

                DataTable newdt11 = new DataTable();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                newdt11 = balacc.INVOICEDETAILSBYPONO("GETSIZEBREAKUPLISTBYPONO", _pono, _color);

                Int32 _sum = 0;
                dr_POQTY["TYPE"] = "ORDQTY";
                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = GVSIZECHARTLIST.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;

                    ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["ORDQTY"].ToString());
                    dr_POQTY[mx] = ttlsizeqty.ToString();

                    _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["ORDQTY"].ToString());

                }
                dr_POQTY["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY);
                GVSIZECHARTLIST.DataSource = dt;
                Common.gridcolor2(GVSIZECHARTLIST);


                _sum = 0;
                DataRow dr_POQTY1 = dt.NewRow();
                dr_POQTY1["TYPE"] = "PO_QTY";

                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = GVSIZECHARTLIST.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;

                    ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["PO_QTY"].ToString());
                    dr_POQTY1[mx] = ttlsizeqty.ToString();

                    _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["PO_QTY"].ToString());

                }
                dr_POQTY1["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY1);
                GVSIZECHARTLIST.DataSource = dt;
                Common.gridcolor2(GVSIZECHARTLIST);



                _sum = 0;
                DataRow dr_POQTY11 = dt.NewRow();
                dr_POQTY11["TYPE"] = "CUT_Qty";

                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = GVSIZECHARTLIST.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;

                    ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["CUT_Qty"].ToString());
                    dr_POQTY11[mx] = ttlsizeqty.ToString();

                    _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["CUT_Qty"].ToString());

                }
                dr_POQTY11["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY11);
                GVSIZECHARTLIST.DataSource = dt;
                Common.gridcolor2(GVSIZECHARTLIST);



                _sum = 0;
                DataRow dr_POQTY111 = dt.NewRow();
                dr_POQTY111["TYPE"] = "PACKEDQTY";

                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = GVSIZECHARTLIST.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;
                    if (newdt11.Rows[m11]["Packed_Qty"].ToString() != "")
                    {
                        ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["Packed_Qty"].ToString());

                        dr_POQTY111[mx] = ttlsizeqty.ToString();

                        _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["Packed_Qty"].ToString());
                    }
                }
                dr_POQTY111["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY111);
                GVSIZECHARTLIST.DataSource = dt;
                Common.gridcolor2(GVSIZECHARTLIST);

                _sum = 0;
                DataRow dr_POQTY1111 = dt.NewRow();
                dr_POQTY1111["TYPE"] = "BALQTY";

                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = GVSIZECHARTLIST.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;
                    if (newdt11.Rows[m11]["BAL"].ToString() != "")
                    {
                        ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["BAL"].ToString());
                        dr_POQTY1111[mx] = ttlsizeqty.ToString();

                        _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["BAL"].ToString());
                    }
                }
                dr_POQTY1111["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY1111);
                GVSIZECHARTLIST.DataSource = dt;
                Common.gridcolor2(GVSIZECHARTLIST);
                //pnlcuttingreport.Visible = true;

            }
            for (int ks = 0; ks < GVSIZECHARTLIST.Columns.Count - 1; ks++)
            {
                GVSIZECHARTLIST.Columns[ks].Width = 50;
            }
            //gvgrade.Columns["TYPE"].Width = 90;
            foreach (DataGridViewRow dr1111111 in GVSIZECHARTLIST.Rows)
            {
                dr1111111.Height = 20;
            }
            Common.gridcolor2(GVSIZECHARTLIST);
        }

        private void SelectedPackingListPackingProcess_Load(object sender, EventArgs e)
        {
            txtpo_marker.Text = _PONO.Trim();
            lblpoid.Text = _POID.ToString();
            TXTBUYERORDERNO.Text = _BuyerOrdno.ToString();
            TXTBUYERSTYLENO.Text = _BuyerStyelno.ToString();
            TXTCOLOR.Text = _Color.ToString();
            lblmarkerid.Text = _Mid.ToString();
            GETSUMMARYPOPACKED();
            livepacking();
            GETSIZEBREAKUPLISTBYPONO(txtpo_marker.Text.Trim(), TXTCOLOR.Text.Trim());
        }

        private void gvlivepklist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == gvlivepklist.Columns["BTNPRINT_BARCODE1"].Index && e.RowIndex >= 0)
            //{
            //    MessageBox.Show("BUTTONG ON ROW {0} CLICKED", e.RowIndex + gvlivepklist["ID",e.RowIndex].Value.ToString());
            //}
            if (e.ColumnIndex == gvlivepklist.Columns["BTNPRINT_BARCODE1"].Index && e.RowIndex >= 0)
            {

                LBLPKID.Text = Convert.ToString(Convert.ToInt32(gvlivepklist["ID", e.RowIndex].Value.ToString()));


                LBLPKITEMID.Text = Convert.ToString(Convert.ToInt32(gvlivepklist["ID2", e.RowIndex].Value.ToString()));


                lblcrtn_barcode.Text = Convert.ToString(Convert.ToInt32(gvlivepklist["number", e.RowIndex].Value.ToString()));

                LBLCHECKPCS.Text = Convert.ToString(Convert.ToInt32(gvlivepklist["QTY", e.RowIndex].Value.ToString()));

                GVPACKEDSCANNING.DataSource = null;
                PNLPKBARCODE.Visible = true;
                txtpkbarcode.Focus();
                lblpcs.Text = "0";
                lblsizename.Text = Convert.ToString((gvlivepklist["size", e.RowIndex].Value.ToString()));

                //MessageBox.Show(" COMMING SOON BARCODE");
            }
            if (e.ColumnIndex == gvlivepklist.Columns["btnfinalupdateqty1"].Index && e.RowIndex >= 0)
            {
                Int32 _PKID = 0;
                _PKID = Convert.ToInt32(gvlivepklist["ID", e.RowIndex].Value.ToString());
                Int32 _qty = 0;
                _qty = Convert.ToInt32(gvlivepklist["qty", e.RowIndex].Value.ToString());

                Int32 _pkitemid = 0;
                _pkitemid = Convert.ToInt32(gvlivepklist["ID2", e.RowIndex].Value.ToString());

                decimal _GW = 0;
                _GW = Convert.ToDecimal(TXTGGW1.Text.Trim());

                Int32 _no1 = 0;
                _no1 = Convert.ToInt32(gvlivepklist["number", e.RowIndex].Value.ToString());

                //finalupdateqty();
                //packingprintformat();
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                Int32 _tempshiftqty = 0;
                //BAL_booking bal = new BAL_booking();
                //DataTable dt = new DataTable();

                dt = bal.updatepackinggoods1("updatepackinggoodsnumber", Convert.ToInt32(_PKID), Convert.ToInt32(_qty), _GW);
                dt = bal.updatepackinggoods1("updatepackinggoodsnumber_PKITEMID", Convert.ToInt32(_pkitemid), Convert.ToInt32(_qty), _GW);
                dt = bal.updatepackinggoods11("updatepackinggoodsnumber1", Convert.ToInt32(_PKID), Convert.ToInt32(_qty), _GW, _no1);

                //LBLACTUALQTYSHIP.Text = _tempshiftqty.ToString();
                livepacking(); GETSUMMARYPOPACKED();
                MessageBox.Show("PACKED QTY UPDATED...!");
            }
            GETSIZEBREAKUPLISTBYPONO(txtpo_marker.Text.Trim(), TXTCOLOR.Text.Trim());
        }
        private void GETSUMMARYPOPACKED()
        {
            BAL_booking bal = new BAL_booking();
            DataTable summarypackinglist = new DataTable();
            gvfinalpksummary.DataSource = summarypackinglist;
            summarypackinglist = bal.packinglistplannedsummary("packinglistplannedsummary", txtpo_marker.Text.Trim());

            gvfinalpksummary.DataSource = summarypackinglist;
            Common.gridcolor2(gvfinalpksummary);
            gvfinalpksummary.Columns[0].Width = 50;
            gvfinalpksummary.Columns[1].Width = 50;
            gvfinalpksummary.Columns[2].Width = 50;
            gvfinalpksummary.Columns[3].Width = 50;
            gvfinalpksummary.Columns[4].Width = 50;
            gvfinalpksummary.Columns[5].Width = 50;


        }
        public void livepacking()
        {
            gvlivepklist.DataSource = null;
            gvlivepklist.Columns.Clear();
            gvlivepklist.Rows.Clear();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.livepackinggoodslist("livepackinggoodslist", Convert.ToInt32(lblmarkerid.Text), txtpo_marker.Text.Trim(), TXTCOLOR.Text.Trim().ToUpper(), Convert.ToInt32(lblpoid.Text));
            gvlivepklist.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                //LBLPLANNEDQTY.Text = dtsum.Rows[0][0].ToString();
                gvlivepklist.DataSource = dt;
                //gvlivepklist.Columns["pkid"].Visible = false;
                gvlivepklist.Columns["pkitemid"].Visible = false;
                gvlivepklist.Columns[0].Width = 30;
                gvlivepklist.Columns[1].Width = 30;
                gvlivepklist.Columns[2].Width = 50;
                gvlivepklist.Columns[3].Width = 50;
                gvlivepklist.Columns[4].Width = 50;
                gvlivepklist.Columns[5].Width = 50;
                gvlivepklist.Columns[6].Width = 50;
                gvlivepklist.Columns[7].Width = 50;

                Common.gridcolor1(gvlivepklist);

                Common.gridcolor1(gvlivepklist);
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                gvlivepklist.Columns.Add(btn);
                btn.HeaderText = "FinalUpdateQty";
                btn.Text = "FinalUpdateQty";
                btn.Name = "btnfinalupdateqty1";
                btn.UseColumnTextForButtonValue = true;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvlivepklist.Columns.Add(btn1);
                btn1.HeaderText = "PRINT_BARCODE";
                btn1.Text = "PRINT_BARCODE";
                btn1.Name = "BTNPRINT_BARCODE1";
                btn1.UseColumnTextForButtonValue = true;

            }

            //livepackinggoodslist_LIVEPKD
            DataTable dt1 = new DataTable();
            dt1 = bal.livepackinggoodslist("livepackinggoodslist_LIVEPKD", Convert.ToInt32(lblmarkerid.Text), txtpo_marker.Text.Trim(), TXTCOLOR.Text.Trim(), Convert.ToInt32(lblpoid.Text));
            GVLIVEPACKEDQTY.DataSource = dt1;
            if (dt1.Rows.Count > 0)
            {
                //LBLPLANNEDQTY.Text = dtsum.Rows[0][0].ToString();
                GVLIVEPACKEDQTY.DataSource = dt1;
                GVLIVEPACKEDQTY.Columns["pkid"].Visible = false;
                GVLIVEPACKEDQTY.Columns["pkitemid"].Visible = false;

                Common.gridcolor1(GVLIVEPACKEDQTY);

            }
        }

        private void gvlivepklist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVLIVEPACKEDQTY_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button17_Click(object sender, EventArgs e)
        {
            GVPACKEDSCANNING.DataSource = null;
            PNLPKBARCODE.Visible = false;
            lblsizename.Text = "";
        }
        private void GENERATEPRINTBARCODE(Int32 _PKID)
        {
            //LBLPKID.Text.Trim()
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getbarcodepackingitemlistnumberbypkid1("getbarcodepackingitemlistnumberbypkid", Convert.ToInt32(_PKID), txtpo_marker.Text.Trim(), TXTCOLOR.Text.Trim(), Convert.ToInt32(lblpoid.Text));
            if (dt.Rows.Count > 0)
            {
                string _size = string.Empty;
                Int32 _qty = 0;
                for (int a = 0; a < dt.Rows.Count; a++)
                {
                    if (a == 0)
                    {
                        _size = dt.Rows[a]["SIZE"].ToString().Trim();
                        _qty = Convert.ToInt32(dt.Rows[a]["qty"].ToString());
                    }
                    else
                    {
                        _size = _size + "," + dt.Rows[a]["SIZE"].ToString();
                        _qty = _qty + Convert.ToInt32(dt.Rows[a]["qty"].ToString());
                    }

                }

                CreateBitmape(dt.Rows[0]["buyerstyleno"].ToString(), dt.Rows[0]["ETNO"].ToString(), dt.Rows[0]["COLOR"].ToString(), _size.Trim(), _qty.ToString(), dt.Rows[0]["BARCODE"].ToString(), dt.Rows[0]["NUMBER"].ToString());

            }

        }
        string NUMBER = "";

        void pqr(object o, PrintPageEventArgs e)
        {
            string url = string.Empty;
            url = "D://BARCODE/" + NUMBER + ".jpeg";

            System.Drawing.Image i = System.Drawing.Image.FromFile(url);
            Point p = new Point(100, 100);
            e.Graphics.DrawImage(i, p);
        }
        public void CreateBitmape(string _buyerstylename, string _ETNO, string _color, string _size, string _qty, string _barcode, string _CARTONNO)
        {
            //CreateBitmape(getdetails[0].etfno, getdetails[0].lpono, getdetails[0].color, getdetails[0].codex, getdetails[0].rollno, composition, getdetails[0].receivedqty, getdetails[0].uniteqty);

            string Code = _barcode;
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
            oGraphics.DrawString("\nSTYLENAME:        " + _buyerstylename + "\n_ETNO:        " + _ETNO + " \nCOLOR                   " + _color + " \nSIZE                   " + _size + "     \nPCS:               " + _qty + " \nCRTNO:               " + _CARTONNO + "", oFont2, oBrushWrite, oPoint1);
            //}
            //else { oGraphics.DrawString("\nNEW ETFNO:        " + newetfno + " \nWIDTH                   " + width + "     \nWEIGHT:               " + weight + "       \nCOMPOSITION:    " + composition + "              \nCODE:                     " + "NULL" + " \nLOCATION :           " + location + " ", oFont2, oBrushWrite, oPoint1); }
            //Response.ContentType = "image/jpeg";
            //oBitmap.Save(Response.OutputStream, ImageFormat.Jpeg);
            NUMBER = Code;
            oBitmap.Save("D://BARCODE/" + _barcode + ".jpeg");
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
            //pd.PrinterSettings.PrinterName = @"\\SOHEL-PC\ZD";

            pd.PrintPage += new PrintPageEventHandler(pqr);

            //@"\\printserver\printer1"

            //pd.PrinterSettings.PrinterName = String.Format("{0}", @"\\SOHEL-PC ON\ZD");

            //pd.PrinterSettings.PrinterName = @"\\praveen\ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = @"\\showroom\" + GetDefaultPrinter() + "";

            _computername = TXTCOMPUTERNAME.Text.Trim();
            //pd.PrinterSettings.PrinterName = @"\\" + _computername + "\\" + GetDefaultPrinter() + "";
            pd.PrinterSettings.PrinterName = _computername.Trim();
            //pd.PrinterSettings.PrinterName = @"\\SOHEL-PC\ZD";
            //pd.PrinterSettings.PrinterName = @"\\SOHEL-PC\\ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = @"\\alex-PC\\ZD";
            //pd.PrinterSettings.PrinterName = @"\\alex-PC\ZDesigner TLP 2844";

            for (Int32 j = 0; j < Convert.ToInt32(txtbarcodeprintno.Text.Trim()); j++)
            {
                Print(pd.PrinterSettings.PrinterName, _buyerstylename, _ETNO, _color, _size, _qty, _barcode, _CARTONNO);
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
        public void Print(string printerName, string _buyerstylename, string _ETNO, string _color, string _size, string _qty, string _barcode, string _CRTNO)
        {

            System.
           IntPtr lhPrinter = new System.IntPtr();

            DOCINFO di = new DOCINFO();

            int pcWritten = 0;

            string st1;

            di.pDocName = _barcode;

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
                "\rN\n";


                st1 +=
                "A85,5,0,4,1,1,N,\"" + "STYLENAME:" + _buyerstylename + "" + "\"\n";

                st1 +=
                "A85,37,0,4,1,1,N,\"" + "ET NO:" + _ETNO + "" + "\"\n";

                st1 +=
                "A85,67,0,4,1,1,N,\"" + "COLOR :" + _color + "\"\n";

                st1 +=
                "A85,97,0,4,1,1,N,\"" + "SIZE:" + _size + "\"\n";

                st1 +=
                 "A85,127,0,4,1,1,N,\"" + "QTY:" + _qty + "\"\n";

                st1 +=
                "A85,157,0,4,1,1,N,\"" + "CRTNO:" + _CRTNO + "\"\n";

                st1 +=
                "B85,187,0,1,4,12,160,B,\"" + _barcode + "\"\n";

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

        private void btnclosed_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            Int32 _tempshiftqty = 0;
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();

            if (Convert.ToInt32(lblpcs.Text) > 0)
            {
                if (Convert.ToInt32(lblpcs.Text) >= Convert.ToInt32(LBLCHECKPCS.Text))
                {
                    dt = bal.updatepackinggoods1("updatepackinggoodsnumber", Convert.ToInt32(LBLPKID.Text.Trim()), Convert.ToInt32(lblpcs.Text), Convert.ToDecimal(TXTGGW.Text.Trim()));
                    dt = bal.updatepackinggoods1("updatepackinggoodsnumber_PKITEMID", Convert.ToInt32(LBLPKITEMID.Text.Trim()), Convert.ToInt32(lblpcs.Text), Convert.ToDecimal(TXTGGW.Text.Trim()));
                    dt = bal.updatepackinggoods11_chklist("updatepackinggoodsnumber1", Convert.ToInt32(LBLPKID.Text.Trim()), Convert.ToInt32(lblpcs.Text), Convert.ToDecimal(TXTGGW.Text.Trim()), Convert.ToInt32(lblcrtn_barcode.Text.Trim()));

                    //LBLACTUALQTYSHIP.Text = _tempshiftqty.ToString();
                    livepacking(); GETSUMMARYPOPACKED();
                    MessageBox.Show("PACKED QTY UPDATED...!");

                    PNLPKBARCODE.Visible = false; GVPACKEDSCANNING.DataSource = null;
                    lblsizename.Text = "";
                    livepacking(); GETSUMMARYPOPACKED();
                    if (chkbarcode.Checked == true)
                    {
                        GENERATEPRINTBARCODE(Convert.ToInt32(lblcrtn_barcode.Text.Trim()));
                    }
                }
                else { MessageBox.Show("NO ALLOWED TO PACKED QTY MORE THEN PLANNED QTY "); }
            }
            GETSIZEBREAKUPLISTBYPONO(txtpo_marker.Text.Trim(), TXTCOLOR.Text.Trim());
        }

        private void txtsearchcrtn_TextChanged(object sender, EventArgs e)
        {

        }
        private void bind_gvpowisebrifqty()
        {
            GETSUMMARYPOPACKED();


        }

        private void txtsearchcrtn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                if (txtsearchcrtn.Text != "")
                {
                    dt = bal.livepackinggoodslistbycrtno("livepackinggoodslistbycrtno", Convert.ToInt32(lblmarkerid.Text), txtpo_marker.Text.Trim(), TXTCOLOR.Text.Trim().ToUpper(), Convert.ToInt32(txtsearchcrtn.Text));
                    gvlivepklist.DataSource = dt;
                    Common.gridcolor2(gvlivepklist);
                }
                else { livepacking(); }

            }
        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button21_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.packingitemlistnumbersummary PKKID = new garment_erp2.App_Code.packingitemlistnumbersummary()
            {
                datetime = DateTime.Now,
                isactive = true,
                regid = Common.UserID,

            };
            context.packingitemlistnumbersummaries.InsertOnSubmit(PKKID);
            context.SubmitChanges();
            if (PKKID.PKKID > 0)
            {


                BAL_booking bal = new BAL_booking();

                bal.Final_Cartonpacklist_FINALCLOSING("updatepostatus_FINALCLOSING", Convert.ToInt32(lblpoid.Text.Trim()));

                bind_gvpowisebrifqty();


                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.finalpackinglist1("readymodeprint_create", Convert.ToInt32(lblpoid.Text));
                DataTable dtpackedqty = new DataTable();
                dtpackedqty = balacc.updatepackedqtybyreadytoshipmode("updatepackedqtybyreadytoshipmode", (txtpo_marker.Text.Trim()));

                for (int k = 0; k < dtpackedqty.Rows.Count; k++)
                {
                    Int32 _qty = 0;
                    _qty = Convert.ToInt32(dtpackedqty.Rows[k]["packedqty"].ToString());

                    Int32 _partycuttingid = 0;
                    _partycuttingid = Convert.ToInt32(dtpackedqty.Rows[k]["PARTYCUTTINGID"].ToString());

                    balacc.updatepackedqtybypartycuttingid("updatepackedqtybypartycuttingid", Convert.ToInt32(_partycuttingid), Convert.ToInt32(_qty));

                }

                BAL_MASTERCHART balm = new BAL_MASTERCHART();
                DataTable dtget = new DataTable();
                dtget = balm.getpkidbyinvoicefalse("getpkidbyinvoicefalse", Convert.ToInt32(lblpoid.Text));
                for (int j = 0; j < dtget.Rows.Count; j++)
                {
                    balm.updatepkkidbypkid("updatepkkidbypkid", PKKID.PKKID, Convert.ToInt32(dtget.Rows[j][0].ToString()));
                }

                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    App_Code.packingitemlistnumbernew pn = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["shipqty"].ToString(),
                        size = dt.Rows[k]["waist"].ToString(),
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                        shipmode = dt.Rows[k]["shipmode"].ToString(),
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn);
                    context.SubmitChanges();



                    App_Code.packingitemlistnumbernew pn2 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["NO OF CTN"].ToString(),
                        size = "TTL CTN",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                        shipmode = dt.Rows[k]["shipmode"].ToString(),
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn2);
                    context.SubmitChanges();

                    App_Code.packingitemlistnumbernew pn21 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["PCS/CRTN"].ToString(),
                        size = "PCS/ CRTN",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn21);
                    context.SubmitChanges();


                    App_Code.packingitemlistnumbernew pn211 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["SHIPQTY"].ToString(),
                        size = "TTL PCS",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                        shipmode = dt.Rows[k]["shipmode"].ToString(),
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn211);
                    context.SubmitChanges();

                    App_Code.packingitemlistnumbernew pn1 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["gw"].ToString(),
                        size = "GW",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn1);
                    context.SubmitChanges();


                    App_Code.packingitemlistnumbernew pn11 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["SHADNUMBER"].ToString(),
                        size = "SHADNUMBER",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                        shipmode = dt.Rows[k]["shipmode"].ToString(),

                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn11);
                    context.SubmitChanges();


                }
            }
            MAINTAINCTNBYPOID(Convert.ToInt32(lblpoid.Text));
            MessageBox.Show("DATA UPDATE SUCCESSFULLY IN FINAL CLOSED MODE");
        }

        private void MAINTAINCTNBYPOID(Int32 POID)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.maintainctnbypoid("maintainctnbypoid", POID);
            if (dt.Rows.Count > 0)
            {
                for (Int32 i = 0; i < dt.Rows.Count; i++)
                {

                    DataTable dt1 = new DataTable();
                    dt1 = balacc.pckdgetdetailsbyid("pckdgetdetailsbyid", POID, Convert.ToInt32(dt.Rows[i]["TO1"].ToString()));

                    for (Int32 i1 = 0; i1 < dt1.Rows.Count; i1++)
                    {
                        if (i1 >= 1)
                        {
                            balacc.updatemaintainctnbypoid("updatemaintainctnbypoid", Convert.ToInt32(dt1.Rows[i1]["pkid"].ToString()));
                        }
                    }
                }
            }


        }

        private void btnfinalprint_Click(object sender, EventArgs e)
        {
            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("You want to Print PackingList?", "FINAL PACKING LIST ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();

                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                Int32 i = 0;
                //dtreport = dtmain;

                Int32 _lpoitemid = 0;


                dtreport = bal.finalpackinglist1("FINALPACKINGLIST_PRINT", Convert.ToInt32(lblpoid.Text));

                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "FINAL PACKING LIST";
                    this.Enabled = true;


                    rptViewer r = new rptViewer();
                    r.View_Report_PONO_ACCOUNT("FARAHANDMATALENFINALPACKINGLIST", "", dtreport, "L");
                    r.Show();


                }

                this.Text = "PACKING LIST";
                this.Enabled = true;

            }
        }

        private void CMBSHIPMODE_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button22_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            DataTable dt = new DataTable();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            if (GVLIVEPACKEDQTY.SelectedRows.Count > 0)
            {
                for (int k = 0; k < GVLIVEPACKEDQTY.SelectedRows.Count; k++)
                {
                    int selectedIndex = GVLIVEPACKEDQTY.SelectedRows[k].Index;

                    Int32 _PKID = 0;
                    _PKID = Convert.ToInt32(GVLIVEPACKEDQTY["PKID", selectedIndex].Value.ToString());


                    balacc.updateshipmode_pkdept("updateshipmode_pkdept", _PKID, CMBSHIPMODE.Text.ToUpper());

                }

            }
            MessageBox.Show("UPDATED SHIP MODE");   
        }
        public void gettableformatesize_readygoods()
        {
            DataColumn dcto = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dcfrom = new DataColumn();
            DataColumn dcinseam = new DataColumn();
            DataColumn dcttlcrtn = new DataColumn();
            DataColumn dcperpcsctn = new DataColumn();
            DataColumn dcnw = new DataColumn();
            DataColumn dcttlpcs = new DataColumn();

            DataTable dt = new DataTable();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            BO_MASTERCHART obj = new BO_MASTERCHART();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dtwaist = new DataTable();

            dtwaist = bal.getwaistdetailsbypoid("getwaisthitwiseanddeleverywise", Convert.ToInt32(lblpoid.Text));

            if (dtwaist.Rows.Count > 0)
            {

                dcfrom = new DataColumn("FROM", typeof(string));
                dcto = new DataColumn("TO", typeof(string));
                dcinseam = new DataColumn("INSEAM", typeof(string));

                dt.Columns.Add(dcfrom);
                dt.Columns.Add(dcto);
                dt.Columns.Add(dcinseam);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dcttlcrtn = new DataColumn("NOOFCTN", typeof(string));
                dcperpcsctn = new DataColumn("PCS/CTN", typeof(string));
                dc31 = new DataColumn("TOTAL", typeof(string));
                dcnw = new DataColumn("GW", typeof(string));

                dt.Columns.Add(dcttlcrtn);
                dt.Columns.Add(dcperpcsctn);
                dt.Columns.Add(dc31);
                dt.Columns.Add(dcnw);

                gvreadygoods.DataSource = dt;
                Common.gridcolor2(gvreadygoods);


                //END OF WAIST DISPLAYED

            }
            string _waist = string.Empty;
            string _inseam = string.Empty;
            string _size1 = string.Empty;
            DataTable getmkey = new DataTable();
            Int32 _ttlcrtn1 = 0;
            Int32 _tcrtn1 = 0;
            Int32 _ttlqty1 = 0;
            getmkey = bal.getwaistdetailsbypoid("getmergekeylist", Convert.ToInt32(lblpoid.Text));

            DataTable RANGE = new DataTable();
            for (int kR = 0; kR < getmkey.Rows.Count; kR++)
            {
                DataTable inseamwiseqty1 = new DataTable();
                //inseamwise = balacc.finalpackinglist("finalpackinglist",
                inseamwiseqty1 = balacc.finalpackinglist("getinseamwisemergekey", Convert.ToInt32(lblpoid.Text), getmkey.Rows[kR][0].ToString());

                if (inseamwiseqty1.Rows.Count > 0)
                {


                    DataRow dr = dt.NewRow();
                    dr[0] = inseamwiseqty1.Rows[0]["FROM"].ToString();
                    dr[1] = inseamwiseqty1.Rows[0]["to"].ToString();
                    dr[2] = inseamwiseqty1.Rows[0]["INSEAM"].ToString();
                    dr["NOOFCTN"] = inseamwiseqty1.Rows[0]["NOOFCTN"].ToString();
                    dr["PCS/CTN"] = inseamwiseqty1.Rows[0]["PCS/CRTN"].ToString();
                    dr["GW"] = inseamwiseqty1.Rows[0]["GW"].ToString();

                    Int32 _sum = 0;
                    _tcrtn1 = _tcrtn1 + Convert.ToInt32(inseamwiseqty1.Rows[0]["NOOFCTN"].ToString());
                    int m1 = 1;
                    for (m1 = 1; m1 <= inseamwiseqty1.Rows.Count; m1++)
                    {

                        int mx = 0;
                        mx = gvreadygoods.Columns[inseamwiseqty1.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                        dr[mx] = inseamwiseqty1.Rows[m1 - 1]["SHIPQTY"].ToString();
                        _sum = _sum + Convert.ToInt32(inseamwiseqty1.Rows[m1 - 1]["SHIPQTY"].ToString());
                        _ttlqty1 = _ttlqty1 + Convert.ToInt32(inseamwiseqty1.Rows[m1 - 1]["SHIPQTY"].ToString());

                    }
                    dr["TOTAL"] = _sum;
                    dt.Rows.Add(dr);
                }
            }
            DataRow dr1 = dt.NewRow();
            dr1[dtwaist.Rows.Count + 3] = _tcrtn1.ToString();
            dr1[dtwaist.Rows.Count + 5] = _ttlqty1.ToString();

            dt.Rows.Add(dr1);
            gvreadygoods.DataSource = dt;
            readytoshipqtyexporttoexcel = dt;
            for (int ks = 0; ks < gvreadygoods.Columns.Count - 1; ks++)
            {
                gvreadygoods.Columns[ks].Width = 50;
            }

            Common.gridcolor1(gvreadygoods);

        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (GVLIVEPACKEDQTY.SelectedRows.Count > 0)
            {
                BAL_Add_Febric balfb = new BAL_Add_Febric();
                DataTable dtmergekey = new DataTable();
                dtmergekey = balfb.getmergekeynumber("getmergekeynumber", Convert.ToInt32(lblpoid.Text));
                Int32 _mkey = 0;

                if (dtmergekey.Rows.Count > 0)
                {
                    _mkey = Convert.ToInt32(dtmergekey.Rows[0][0].ToString()) + 1;
                }
                else { _mkey = 1; }
                for (int k = 0; k < GVLIVEPACKEDQTY.SelectedRows.Count; k++)
                {
                    int selectedIndex = GVLIVEPACKEDQTY.SelectedRows[k].Index;

                    Int32 _PKID = 0;
                    _PKID = Convert.ToInt32(GVLIVEPACKEDQTY["PKID", selectedIndex].Value.ToString());

                    string _SHNO = string.Empty;
                    _SHNO = Convert.ToString(GVLIVEPACKEDQTY["SHADNO", selectedIndex].Value.ToString());

                    dtmergekey = balfb.updatemergekeynumber1("updatemergekeynumber", _PKID, Convert.ToInt32(_mkey), Convert.ToInt32(lblpoid.Text), _SHNO);

                }
            }
            livepacking(); GETSUMMARYPOPACKED();
            gettableformatesize_readygoods();
        }

        private void button20_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.packingitemlistnumbersummary PKKID = new garment_erp2.App_Code.packingitemlistnumbersummary()
            {
                datetime = DateTime.Now,
                isactive = true,
                regid = Common.UserID,

            };
            context.packingitemlistnumbersummaries.InsertOnSubmit(PKKID);
            context.SubmitChanges();
            if (PKKID.PKKID > 0)
            {


                BAL_booking bal = new BAL_booking();

                bal.Final_Cartonpacklist_FINALCLOSING("updatepostatus_FINALCLOSING", Convert.ToInt32(lblpoid.Text.Trim()));

                bind_gvpowisebrifqty();


                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.finalpackinglist1("readymodeprint_create", Convert.ToInt32(lblpoid.Text));
                DataTable dtpackedqty = new DataTable();
                dtpackedqty = balacc.updatepackedqtybyreadytoshipmode("updatepackedqtybyreadytoshipmode", (txtpo_marker.Text.Trim()));

                for (int k = 0; k < dtpackedqty.Rows.Count; k++)
                {
                    Int32 _qty = 0;
                    _qty = Convert.ToInt32(dtpackedqty.Rows[k]["packedqty"].ToString());

                    Int32 _partycuttingid = 0;
                    _partycuttingid = Convert.ToInt32(dtpackedqty.Rows[k]["PARTYCUTTINGID"].ToString());

                    balacc.updatepackedqtybypartycuttingid("updatepackedqtybypartycuttingid", Convert.ToInt32(_partycuttingid), Convert.ToInt32(_qty));

                }

                BAL_MASTERCHART balm = new BAL_MASTERCHART();
                DataTable dtget = new DataTable();
                dtget = balm.getpkidbyinvoicefalse("getpkidbyinvoicefalse", Convert.ToInt32(lblpoid.Text));
                for (int j = 0; j < dtget.Rows.Count; j++)
                {
                    balm.updatepkkidbypkid("updatepkkidbypkid", PKKID.PKKID, Convert.ToInt32(dtget.Rows[j][0].ToString()));
                }

                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    App_Code.packingitemlistnumbernew pn = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["shipqty"].ToString(),
                        size = dt.Rows[k]["waist"].ToString(),
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                        shipmode = dt.Rows[k]["shipmode"].ToString(),
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn);
                    context.SubmitChanges();



                    App_Code.packingitemlistnumbernew pn2 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["NO OF CTN"].ToString(),
                        size = "TTL CTN",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                        shipmode = dt.Rows[k]["shipmode"].ToString(),
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn2);
                    context.SubmitChanges();

                    App_Code.packingitemlistnumbernew pn21 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["PCS/CRTN"].ToString(),
                        size = "PCS/ CRTN",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn21);
                    context.SubmitChanges();


                    App_Code.packingitemlistnumbernew pn211 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["SHIPQTY"].ToString(),
                        size = "TTL PCS",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                        shipmode = dt.Rows[k]["shipmode"].ToString(),
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn211);
                    context.SubmitChanges();

                    App_Code.packingitemlistnumbernew pn1 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["gw"].ToString(),
                        size = "GW",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn1);
                    context.SubmitChanges();


                    App_Code.packingitemlistnumbernew pn11 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["SHADNUMBER"].ToString(),
                        size = "SHADNUMBER",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                        shipmode = dt.Rows[k]["shipmode"].ToString(),

                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn11);
                    context.SubmitChanges();


                }
            }
            MAINTAINCTNBYPOID(Convert.ToInt32(lblpoid.Text));
            MessageBox.Show("DATA UPDATE SUCCESSFULLY IN Party Closed MODE");
        }
    }


}
