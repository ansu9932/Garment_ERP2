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
    public partial class FabricReport : Form
    {
        DataTable dtmerge_exportexcell = new DataTable();
        public FabricReport()
        {
            InitializeComponent();
        }

        private void FabricReport_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            BIND_FABRICITEMLIST();
             BIND_MONTHWISETOTALQTY_summaryreport_master();
           
        }

        
        private void BIND_MONTHWISETOTALQTY_summaryreport_master()
        {

            gvfbreport.DataSource = null;
            DataTable dt = new DataTable();
            BAL_Add_Febric BALFAB = new BAL_Add_Febric();
            dt = BALFAB.TOTALFABVALUE("FACTORYWISETOTALFABVALUE");
            if (dt.Rows.Count > 0)
            {
                gvfbreport.DataSource = dt;

                Common.gridcolor2(gvfbreport);
            }

        }

        private void BIND_FABRICITEMLIST()
        {
            //pnlsearchetfno.Visible = true;
            gvfbreport.DataSource = null;
            DataTable dt = new DataTable();
            BAL_Add_Febric BALFAB = new BAL_Add_Febric();
            dt = BALFAB.TOTALFABVALUE("TOTALFABVALUE");
            if (dt.Rows.Count > 0)
            {
                gvfbreport.DataSource = dt;

                Common.gridcolor2(gvfbreport);
            }
        }

        private void gvfbreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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
        private void button7_Click(object sender, EventArgs e)
        {
            //export to excell formate:

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "FbReport.xls"; // Default File Name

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

        private void btnprint_Click(object sender, EventArgs e)
        {
            //ITEMWISEFBREPORT.rpt

            this.Enabled = false;
            System.Data.DataTable dt = new System.Data.DataTable();
            BAL_booking bal = new BAL_booking();
            //dtmerge_exportexcell = bal.FABRICREPORT("ITEMWISELIST");

            //dt = bal.getbookinglistbyid_powise__bomlist("bomprint_final", (txtsearchbooking.Text));
            if (dtmerge_exportexcell.Rows.Count > 0)
            {
                this.Enabled = true;
                rptViewer r = new rptViewer();
                r.View_Report_PONO("ITEMWISEFBREPORT", "", dtmerge_exportexcell, "L");

                r.Show();
            }
        }

       

       

        private void button1_Click(object sender, EventArgs e)
        {
            BIND_FABRICITEMLIST();
        }

        private void gvsummary_master_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsummary_master_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {


        }

        private void gvfbreport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void CHKHISTRY_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void gvfbreport_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            gvfbreport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            

        }
        
    }
}
