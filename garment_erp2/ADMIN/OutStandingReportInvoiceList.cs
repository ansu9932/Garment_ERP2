using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class OutStandingReportInvoiceList : Form
    {
        DataTable dtmerge_exportexcell = new DataTable();
        public Int32 _CustomerId = 0;
        public string _Brandname = string.Empty;
        public string _Year = string.Empty;
        public OutStandingReportInvoiceList()
        {
            InitializeComponent();
        }

        private void OutStandingReportInvoiceList_Load(object sender, EventArgs e)
        {
            PendingListOfPartywiseInvoiceList(_CustomerId);
            PendingApprovalPartywiseInvoie(_CustomerId);
            lblpartyName.Text = _Brandname + " O U T S T A N D I N G " + " L I S T " + _Year.ToUpper();
            this.WindowState = FormWindowState.Maximized;
        }

        private void PendingApprovalPartywiseInvoie(int _CustomerId)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetDebiteNotListbyPendingApproval1("GetDebiteNotListbyPendingApproval", _CustomerId);
            if (dt.Rows.Count > 0)
            {

                gvDebiteNote.DataSource = dt;
                Common.gridcolor2(gvDebiteNote);
                gvDebiteNote.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvDebiteNote.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }

            bal = new global::bal_add_accountinvoice();
            dt = new DataTable();
            dt = bal.GetDebiteNotListbyPendingApproval1("ReceivedVoucherBaseCustomerID", _CustomerId);
            if (dt.Rows.Count > 0)
            {

                GVPAYMENTRECEIVED.DataSource = dt;
                Common.gridcolor2(GVPAYMENTRECEIVED);
                GVPAYMENTRECEIVED.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVPAYMENTRECEIVED.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }

        }

        private void PendingListOfPartywiseInvoiceList(int _CustomerId)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvInvoiceList.Visible = true;
            dt = bal.ListOFOutStandingBalanceInvoicelist("ListOFOutStandingBalanceInvoicelistFORMATE_EXPORT", _Year, _Brandname);
            if (dt.Rows.Count > 0)
            {

                gvInvoiceList.DataSource = dt;
                Common.gridcolor2(gvInvoiceList);
                gvInvoiceList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvInvoiceList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ADMIN.OutStandingReport R = new OutStandingReport();
            R.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            gvInvoiceList.Visible = true;
            dt = bal.ReceivedVoucherBaseCustomerID("ReceivedVoucherBaseCustomerID", _CustomerId);

            dt1 = bal.GetPartyOutstandingSummary("GetPartyOutstandingSummary", _CustomerId);

            if (dt.Rows.Count > 0)
            {
                rptViewer rpt = new rptViewer();
                rpt.View_Report_Receipt("ReceiptPrint - Copy", "", dt, "L", dt1);
                rpt.Show();
            }

        }

        private void GVPAYMENTRECEIVED_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvDebiteNote_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvInvoiceList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        protected string ExportDatatableToHtml(DataTable dt)
        {
            StringBuilder strHTMLBuilder = new StringBuilder();

            strHTMLBuilder.Append("<html >");
            strHTMLBuilder.Append("<head>");
            strHTMLBuilder.Append("</head>");
            strHTMLBuilder.Append("<body>");

            strHTMLBuilder.Append("<table border='1px' cellpadding='1' cellspacing='1' bgcolor='lightyellow' style='font-   family:Garamond; font-size:Larger'>");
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
        private void btnExportExcel_Click(object sender, EventArgs e)
        {

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "masterchart.xls"; // Default File Name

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
    }
}
