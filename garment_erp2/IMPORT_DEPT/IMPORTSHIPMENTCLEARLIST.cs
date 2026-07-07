using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code.BAL;
using System.IO;

namespace garment_erp2.IMPORT_DEPT
{
    public partial class IMPORTSHIPMENTCLEARLIST : Form
    {
        DataTable dtmerge_exportexcell = new DataTable();
        public IMPORTSHIPMENTCLEARLIST()
        {
            InitializeComponent();
        }

        private void IMPORTSHIPMENTCLEARLIST_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            ImportList();
        }

        private void ImportList()
        {
            DataTable dt = new DataTable();
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            dt = bal.GetGoodsImportPlanning("ImportList");
            gvCDRAccountDetails.DataSource = dt; dtmerge_exportexcell = dt;
            Common.gridcolor2(gvCDRAccountDetails);
            gvCDRAccountDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvCDRAccountDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


            gvCDRAccountDetails.Columns["IsGoodsArrived"].Visible = false;
            gvCDRAccountDetails.Columns["IsDoReceived"].Visible = false;
            gvCDRAccountDetails.Columns["ISCDRCLOSED"].Visible = false;
            gvCDRAccountDetails.Columns["ISDubaiCustomeClosed"].Visible = false;
        }

        private void gvCDRAccountDetails_BindingContextChanged(object sender, EventArgs e)
        {
             
        }

        private void gvCDRAccountDetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender,e);
        }

        private void gvCDRAccountDetails_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvCDRAccountDetails.Rows[e.RowIndex];


            if (tblrow.Cells["IsGoodsArrived"].Value.ToString().ToUpper() == "Y")
            {
               gvCDRAccountDetails.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
            }
            if (tblrow.Cells["IsDoReceived"].Value.ToString().ToUpper() == "Y")
            {
                gvCDRAccountDetails.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
            }
            if (tblrow.Cells["ISCDRCLOSED"].Value.ToString().ToUpper() == "Y")
            {
                gvCDRAccountDetails.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
            }
            if (tblrow.Cells["ISDubaiCustomeClosed"].Value.ToString().ToUpper() == "Y")
            {
                gvCDRAccountDetails.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
            }

            if (tblrow.Cells["IsGoodsArrived"].Value.ToString().ToUpper() == "N")
            {
                gvCDRAccountDetails.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Red;
            }
            if (tblrow.Cells["IsDoReceived"].Value.ToString().ToUpper() == "N")
            {
                gvCDRAccountDetails.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Red;
            }
            if (tblrow.Cells["ISCDRCLOSED"].Value.ToString().ToUpper() == "N")
            {
                gvCDRAccountDetails.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Red;
            }
            if (tblrow.Cells["ISDubaiCustomeClosed"].Value.ToString().ToUpper() == "N")
            {
                gvCDRAccountDetails.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Red;
            }


        }

        private void BTNREFRESH_Click(object sender, EventArgs e)
        {
            ImportList();
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvCDRAccountDetails.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvCDRAccountDetails.Rows.Count; i++)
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

        private void btnback_Click(object sender, EventArgs e)
        {
            IMPORT_DEPT.IMPORT_CLEARANCE_MENUE A = new IMPORT_DEPT.IMPORT_CLEARANCE_MENUE();
            this.Close(); A.Show();
        }
    }
}
