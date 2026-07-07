using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OfficeOpenXml;


namespace garment_erp2.HRMS_PROJECT.UGFPETTYCASH
{
    public partial class ugfpettycashview : Form
    {
        public ugfpettycashview()
        {
            InitializeComponent();
        }

        private void ugfpettycashview_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            Getdetailsbyugfpettycash1();
        }
        private void Getdetailsbyugfpettycash1()
        {
            gvCreaditUGF.Columns.Clear();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            dt = balp.Getdetailsbyugfpettycash("Getdetailsbyugfpettycash");
            if (dt.Rows.Count > 0)
            {
                gvCreaditUGF.DataSource = dt;
                Common.gridcolor2(gvCreaditUGF);
                gvCreaditUGF.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvCreaditUGF.Columns["uniteitemid"].Visible = false;
                gvCreaditUGF.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvCreaditUGF.Columns.Add(btn);
                btn.HeaderText = "Details";
                btn.Text = "Details";
                btn.Name = "btnDetails";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;
            }

        }

        private void gvCreaditUGF_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvCreaditUGF_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvCreaditUGF.Columns["btnDetails"].Index && e.RowIndex >= 0)
            {
                Int32 _UniteItemid = 0;
                _UniteItemid = Convert.ToInt32(gvCreaditUGF["uniteitemid", e.RowIndex].Value.ToString());
                pnlugfpettydetails.Visible = true;
                LBLUNITEITEMID.Text = _UniteItemid.ToString();
                //GetDebitDetailsbyID
                bal_pettycash balp = new bal_pettycash();
                DataTable dt = new DataTable();
                dt = balp.GetDebitDetailsbyID("GetDebitDetailsbyID", _UniteItemid);
                gvDetails.DataSource = dt; Common.gridcolor2(gvDetails);


            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            pnlugfpettydetails.Visible = false;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            dt = balp.GetDebitDetailsbyID("GetDebitDetailsbyID", Convert.ToInt32(LBLUNITEITEMID.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                rptViewer rpt1 = new rptViewer();
                rpt1.View_Report_HRMS("UGFPettycash", "", dt, "P");
                rpt1.Show();
            }
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvCreaditUGF.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvCreaditUGF.Rows.Count; i++)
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
            SaveFileDialog sfd = new SaveFileDialog();
            gvCreaditUGF.Columns.Clear();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            dt = balp.Getdetailsbyugfpettycash111("Getdetailsbyugfpettycash1");
            gvCreaditUGF.DataSource = dt;
            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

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
    }
}
