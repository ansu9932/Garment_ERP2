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
    public partial class buyerinitialcstlist : Form
    {
        DataTable dtmerge_exportexcell = new DataTable();
        public buyerinitialcstlist()
        {
            InitializeComponent();
        }
        private void BIND_BRANDNAME()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getbrandnameandseasonbind("GetUserWiseBrandListbyregid");
            if (dt.Rows.Count > 0)
            {
                TXTBRANDNAME.DataSource = dt;
                TXTBRANDNAME.DisplayMember = "brandname";
                TXTBRANDNAME.ValueMember = "brandname";

            }

        }
        private void bind_season()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();

            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getbrandnameandseasonbind("getseasonlist");
            if (dt.Rows.Count > 0)
            {
                ddlSeason.DataSource = dt;
                ddlSeason.DisplayMember = "season";
                ddlSeason.ValueMember = "season";

            }
        }

        private void buyerinitialcstlist_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            BIND_BRANDNAME(); bind_season();

            _txtetfno.Enabled = false;
            TXTBRANDNAME.Enabled = false; ddlSeason.Enabled = false;

        }

        private void gvorderchart_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == gvorderchart.Columns["btnshowdetails111"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvorderchart["intialcstid", e.RowIndex].Value.ToString());

                string _etfno = string.Empty;
                _etfno = Convert.ToString(gvorderchart["etfno", e.RowIndex].Value.ToString());

                ADMIN.BuyerInitialCsting a = new BuyerInitialCsting();
                a._InitailCSTID = _id;
                a._ETFNO = _etfno;
                a._Productname = Convert.ToString(gvorderchart["productname", e.RowIndex].Value.ToString());
                a._Description = Convert.ToString(gvorderchart["description", e.RowIndex].Value.ToString());
                a.Show();
                this.Close();

            }
        }

        private void _txtetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new global::BAL_booking();
                DataTable dt = new DataTable();
                DataTable dt1 = new DataTable();
                dt = bal.GetBuyerCostingBriefDetailsListbyetfno("GetBuyerCostingBriefDetailsListbyetfno", _txtetfno.Text.Trim());
                dt1 = bal.GetBuyerCostingBriefDetailsListbyetfno("GetBuyerCostingBriefDetailsListbyetfno_ExportToExcel", _txtetfno.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt1;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    gvorderchart.DataSource = dt;
                    Common.gridcolor2(gvorderchart);
                    gvorderchart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dtmerge_exportexcell = dt1;

                }

            }

        }
        public void ListofInitialCst()
        {
            gvorderchart.Columns.Clear();
            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable(); dt = bal.GetBuyerCostingBriefDetails("GetBuyerCostingBriefDetailsList");
            if (dt.Rows.Count > 0)
            {
                gvorderchart.DataSource = dt;
                Common.gridcolor2(gvorderchart);
                gvorderchart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                DataGridViewButtonColumn btnconvert = new DataGridViewButtonColumn();

                gvorderchart.Columns.Add(btnconvert);
                btnconvert.HeaderText = "Convert";
                btnconvert.Text = "Convert";
                btnconvert.Name = "btnshowdetails111";
                btnconvert.UseColumnTextForButtonValue = true;

            }
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKETFNO.Checked == true)
            {
                _txtetfno.Enabled = true; _txtetfno.Focus();
            }
            else if (CHKETFNO.Checked == false)
            {
                _txtetfno.Enabled = false; _txtetfno.Text = "0";
            }
        }

        private void gvorderchart_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();

            if (CHKETFNO.Checked == true)
            {
                DataTable dtetfno = new DataTable();
                dt = bal.GetBuyerCostingBriefDetailsListbyetfno("GetBuyerCostingBriefDetailsListbyetfno", _txtetfno.Text.Trim());
                dtetfno = bal.GetBuyerCostingBriefDetailsListbyetfno("GetBuyerbyetfno_ExportToExcel", _txtetfno.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    dt1 = dtetfno;
                    dataGridView1.DataSource = dt1;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    gvorderchart.DataSource = dt;
                    Common.gridcolor2(gvorderchart);
                    gvorderchart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    if (CHKBRANDNAME.Checked == true)
                    {
                        DataTable dtbrandname = new DataTable();
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "brandname= '" + TXTBRANDNAME.Text.Trim().ToUpper() + "'";
                        dtbrandname = dv11.ToTable();
                        dt = dtbrandname;


                        DataTable dtbrandname1 = new DataTable();
                        DataView dv111 = new DataView();
                        dv111 = dt1.DefaultView;
                        dv111.RowFilter = "brandname= '" + TXTBRANDNAME.Text.Trim().ToUpper() + "'";
                        dtbrandname1 = dv111.ToTable();
                        dt1 = dtbrandname1;

                    }

                    if (CHKSEASON.Checked == true)
                    {
                        DataTable dtseason = new DataTable();
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "season= '" + ddlSeason.Text.Trim().ToUpper() + "'";
                        dtseason = dv11.ToTable();
                        dt = dtseason;



                        DataTable dtseason1 = new DataTable();
                        DataView dv111 = new DataView();
                        dv111 = dt1.DefaultView;
                        dv111.RowFilter = "season= '" + ddlSeason.Text.Trim().ToUpper() + "'";
                        dtseason1 = dv111.ToTable();
                        dt1 = dtseason1;

                    }

                }
                dtmerge_exportexcell = dt1;
            }

            else if (CHKBRANDNAME.Checked == true)
            {
                DataTable dtbrand = new DataTable();
                
                dt = bal.GetBuyerCostingBriefDetailsListbyBrandname("GetBuyerCostingBriefDetailsListbyBrandName", TXTBRANDNAME.Text.Trim());
                dtbrand = bal.GetBuyerCostingBriefDetailsListbyBrandname("GetBuyerCostingbyBrandname_ExportToExcel1111", TXTBRANDNAME.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    dt1 = dtbrand;
                    dataGridView1.DataSource = dt1;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    gvorderchart.DataSource = dt;
                    Common.gridcolor2(gvorderchart);
                    gvorderchart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    if (CHKSEASON.Checked == true)
                    {
                        DataTable dtseason = new DataTable();
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "season= '" + ddlSeason.Text.Trim().ToUpper() + "'";
                        dtseason = dv11.ToTable();
                        dt = dtseason;



                        DataTable dtseason1 = new DataTable();
                        DataView dv111 = new DataView();
                        dv111 = dt1.DefaultView;
                        dv111.RowFilter = "season= '" + ddlSeason.Text.Trim().ToUpper() + "'";
                        dtseason1 = dv111.ToTable();
                        dt1 = dtseason1;

                    }

                }
                dtmerge_exportexcell = dt1;
            }


            else if (CHKSEASON.Checked == true)
            {
                DataTable dtseason = new DataTable();
                dt = bal.GetBuyerCostingBriefDetailsListbySeason("GetBuyerCostingBriefDetailsListbySeason", ddlSeason.Text.Trim());
                dtseason = bal.GetBuyerCostingBriefDetailsListbySeason("GetBuyerCostingbySeason_ExportToExcel", ddlSeason.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    dt1 = dtseason;
                    dataGridView1.DataSource = dt1;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    gvorderchart.DataSource = dt;
                    Common.gridcolor2(gvorderchart);
                    gvorderchart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    

                }
            }
            dtmerge_exportexcell = dt1;
        }

        private void CHKBRANDNAME_CheckedChanged(object sender, EventArgs e)
        {

            if (CHKBRANDNAME.Checked == true)
            {
                TXTBRANDNAME.Enabled = true; TXTBRANDNAME.Focus();
            }
            else if (CHKBRANDNAME.Checked == false)
            {
                TXTBRANDNAME.Enabled = false; BIND_BRANDNAME();
            }
        }

        private void CHKSEASON_CheckedChanged(object sender, EventArgs e)
        {

            if (CHKSEASON.Checked == true)
            {
               ddlSeason.Enabled = true; ddlSeason.Focus();
            }
            else if (CHKSEASON.Checked == false)
            {
                ddlSeason.Enabled = false; bind_season();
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
        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel();
        }
    }
}
