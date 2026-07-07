using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace garment_erp2.ADMIN
{
    public partial class READYGOODSSHIPMENT : Form
    {
        DataTable DTMAIN = new DataTable();
        public READYGOODSSHIPMENT()
        {
            InitializeComponent();
        }


        private void getcustomerdetails()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = balacc.getcustomerdetails("getcustomerdetails");
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandid";
            }
        }
        private void READYGOODSSHIPMENT_Load(object sender, EventArgs e)
        {
            getcustomerdetails();
            BIND_READYSHIPMENTLIST();
        }

        private void BIND_READYSHIPMENTLIST()
        {
            RS_N2W1 rs = new RS_N2W1();
            BO_MASTERCHART obj = new BO_MASTERCHART();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            dt = balacc.readytoshipgoodsdetails_onlyshipgoods_LIST("readytoshipgoodsdetails_onlyshipgoods_LIST");
            if (dt.Rows.Count > 0)
            {
                gvreadytoshipgoods.DataSource = dt;
                DTMAIN = dt; 
                Common.gridcolor2(gvreadytoshipgoods);
                gvreadytoshipgoods.Columns["POID"].Visible = false;
                gvreadytoshipgoods.Columns["HITID"].Visible = false;
            }

        }

        private void ddlbrandname_SelectedIndexChanged(object sender, EventArgs e)
        {
            RS_N2W1 rs = new RS_N2W1();
            BO_MASTERCHART obj = new BO_MASTERCHART();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            gvreadytoshipgoods.DataSource = dt;
            dt = balacc.getinvoicedetailsbyinvoiceno("readytoshipgoodsdetails_onlyshipgoodsbybrandname", ddlbrandname.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvreadytoshipgoods.DataSource = dt;
                DTMAIN = dt;
                Common.gridcolor2(gvreadytoshipgoods);
            }

        }

        private void btnbrandwisesummary_Click(object sender, EventArgs e)
        {
            PNLSUMMARY.Visible = true;

            BO_MASTERCHART obj = new BO_MASTERCHART();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            dt = balacc.readytoshipgoodsdetails_onlyshipgoods_LIST("brandwisereadygoodslist");
            if (dt.Rows.Count > 0)
            {
                GVBRANDWISESUMMARY.DataSource = dt;
                Common.gridcolor2(GVBRANDWISESUMMARY);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PNLSUMMARY.Visible = false;
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("comming soon");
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
        private void BTNEXPORTTOEXCEL_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "masterchart.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                string HtmlBody = ExportDatatableToHtml(DTMAIN);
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

        private void GVBRANDWISESUMMARY_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvreadytoshipgoods_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
