using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PETTYCASHREPORT.PETTYCASH
{
    public partial class PETTYCASHREPORT : Form
    {
        DataTable dtmerge_exportexcell = new DataTable();
        public PETTYCASHREPORT()
        {
            InitializeComponent();
        }
        private void bind_categoryname()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();

            dt = balp.getpettrycashcategorylist("getpettrycashcategorylist");
            if (dt.Rows.Count > 0)
            {
                ddlcategoryname.DataSource = dt;
                ddlcategoryname.DisplayMember = "categoryname";
                ddlcategoryname.ValueMember = "petteycashcategroyid";


            }
            getsubcategorylistbycategoryid();

        }
        private void getpettrycashsubcategorylist()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();

            dt = balp.getpettrycashcategorylist("getpettrycashsubcategorylist");
            if (dt.Rows.Count > 0)
            {
                ddlsubcategoryid.DataSource = dt;
                ddlsubcategoryid.DisplayMember = "subcategoryname";
                ddlsubcategoryid.ValueMember = "pettycashsubcategoryid";


            }

        }

        public void getsubcategorylistbycategoryid()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            dt = balp.getpettrycashsubcategorylistbycategoryid("getpettrycashsubcategorylistbycategoryid", Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()));
            ddlsubcategoryid.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                ddlsubcategoryid.DataSource = dt;
                ddlsubcategoryid.DisplayMember = "subcategoryname";
                ddlsubcategoryid.ValueMember = "pettycashsubcategoryid";
            }
        }
        private void PETTYCASHREPORT_Load(object sender, EventArgs e)
        {
            bind_categoryname(); getpettrycashsubcategorylist();

        }

        private void btnViewReport_Click(object sender, EventArgs e)
        {
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            dt = balp.GetPettycashReport("GetPettycashReport", Convert.ToString(ddlcategoryname.Text.ToString()), Convert.ToString(ddlsubcategoryid.Text.ToString()));
            
            if (dt.Rows.Count > 0)
            {
                dtmerge_exportexcell = dt;
                gvpettycashrequisition.DataSource = dt;
                Common.gridcolor2(gvpettycashrequisition);
                gvpettycashrequisition.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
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
        public void ExportToExcel()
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
        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportToExcel();

        }
    }
}
