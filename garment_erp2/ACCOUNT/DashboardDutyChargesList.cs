using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ACCOUNT
{
    public partial class DashboardDutyChargesList : Form
    {
        public DashboardDutyChargesList()
        {
            InitializeComponent();
        }

        private void gvView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void DashboardDutyChargesList_Load(object sender, EventArgs e)
        {
            PendingForwarderInvoiceConfirmation();
        }
        private void PendingForwarderInvoiceConfirmation()
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetCustomeDutyCHGListZero("DashBoardForwarderDutyPaidCustome");
            gvView.DataSource = dt;
            Common.gridcolor2(gvView);
            gvView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            gvView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

        }

        private void BTNREFRESH_Click(object sender, EventArgs e)
        {
            PendingForwarderInvoiceConfirmation();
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
        private void button1_Click(object sender, EventArgs e)
        {
            //getdateonoutlookexpress();
            //getexcell();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                DataTable dt = (DataTable)gvView.DataSource;
                string HtmlBody = ExportDatatableToHtml(dt);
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

        private void button2_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = bal.GetCustomeDutyCHGListZero("DashBoardForwarderDutyPaidCustome");
            this.Enabled = false;
            if (dt.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report_PONO_ACCOUNT("CustomeDutyChg - Copy", "", dt, "L");
                this.Enabled = true;
                r.Show();
                
            }
            else { MessageBox.Show("DETAIL NOT FOUND..!"); }
        }
    }
}
