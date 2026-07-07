using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace garment_erp2.PRODUCTION
{
    public partial class PRODUCTIONDASHBOARD : Form
    {
        DataTable dtmerge_exportexcell = new DataTable();
        public PRODUCTIONDASHBOARD()
        {
            InitializeComponent();
        }

        private void PRODUCTIONDASHBOARD_Load(object sender, EventArgs e)
        {
            //timer1.Start();
            bind_operationlist();
            BIND_DAILYREPORT();
            this.WindowState = FormWindowState.Maximized;
        }
        private void bind_operationlist()
        {
            DataTable dtoperationlist = new DataTable();
            DataTable dtoperationlist1 = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataColumn dc_MID = new DataColumn();
            DataColumn dc_PONO = new DataColumn();
            DataColumn dc_COLOR = new DataColumn();
            DataColumn dc_CUTQTY = new DataColumn();
            DataColumn dc_LastUpdatedate = new DataColumn();
            DataColumn dcop = new DataColumn();
            DataColumn dcbrandname = new DataColumn();
            DataColumn TTl = new DataColumn();
            DataColumn dcpackedqty = new DataColumn();



            dtoperationlist1 = bal.GetRelationshipqty("getalloperationlist");
            if (dtoperationlist1.Rows.Count > 0)
            {

                dc_MID = new DataColumn("POQTY", typeof(string));
                dcbrandname = new DataColumn("BRND NAME", typeof(string));

                dc_PONO = new DataColumn("PO NO", typeof(string));
                dc_COLOR = new DataColumn("COLOR", typeof(string));
                dc_CUTQTY = new DataColumn("Cutqty", typeof(string));
                dc_LastUpdatedate = new DataColumn("UpdateDate", typeof(string));
                TTl = new DataColumn("TOTAL", typeof(string));
                dcpackedqty = new DataColumn("PACKED", typeof(string));

                dtoperationlist.Columns.Add(dcbrandname);
                dtoperationlist.Columns.Add(dc_PONO);
                dtoperationlist.Columns.Add(dc_COLOR);
                dtoperationlist.Columns.Add(dc_MID);
                dtoperationlist.Columns.Add(dc_CUTQTY);
                dtoperationlist.Columns.Add(dc_LastUpdatedate);



                for (int m = 0; m < dtoperationlist1.Rows.Count; m++)
                {
                    dcop = new DataColumn(dtoperationlist1.Rows[m]["operationname"].ToString().ToUpper(), typeof(string));
                    dtoperationlist.Columns.Add(dcop);
                }
                dtoperationlist.Columns.Add(dcpackedqty);
                gvproductiondashboard.DataSource = dtoperationlist;
            }
            DataTable dtmarkeridandponoandcolor = new DataTable();

            dtmarkeridandponoandcolor = bal.GetRelationshipqty("getmarkeridandponoandcolor_laywise");
            Int32 i = 0;
            DataTable dtoperationlist11 = new DataTable();

            for (i = 0; i < dtmarkeridandponoandcolor.Rows.Count; i++)
            {
                dtoperationlist11 = bal.getpoidandhitidbyponoandcolor("getalloperationwiseqtylist1", Convert.ToInt32(dtmarkeridandponoandcolor.Rows[i]["markerid"].ToString()), dtmarkeridandponoandcolor.Rows[i]["pono"].ToString(), dtmarkeridandponoandcolor.Rows[i]["color"].ToString());

                Int32 _sum = 0;
                DataRow dr_POQTY = dtoperationlist.NewRow();
                dr_POQTY[0] = dr_POQTY["PO NO"].ToString();
                int m1 = 0;
                for (m1 = 1; m1 <= (dtoperationlist11.Rows.Count); m1++)
                {
                    if (dtoperationlist11.Rows.Count > 0)
                    {
                        dr_POQTY[0] = dtoperationlist11.Rows[m1 - 1]["BRANDNAME"].ToString();
                        dr_POQTY[1] = dtoperationlist11.Rows[m1 - 1]["PONO"].ToString();
                        dr_POQTY[2] = dtoperationlist11.Rows[m1 - 1]["COLOR"].ToString();
                        dr_POQTY[3] = dtmarkeridandponoandcolor.Rows[i]["POQTY"].ToString(); //dtoperationlist11.Rows[m1 - 1][dtmarkeridandponoandcolor.Rows[i]["CUTQTY"].ToString()].ToString();
                        dr_POQTY[4] = dtmarkeridandponoandcolor.Rows[i]["CUTQTY"].ToString(); //dtoperationlist11.Rows[m1 - 1][dtmarkeridandponoandcolor.Rows[i]["CUTQTY"].ToString()].ToString();
                        dr_POQTY[5] = dtoperationlist11.Rows[m1 - 1]["UpdateDate"].ToString(); //dtoperationlist11.Rows[m1 - 1][dtmarkeridandponoandcolor.Rows[i]["CUTQTY"].ToString()].ToString();
                        dr_POQTY["PACKED"] = dtmarkeridandponoandcolor.Rows[i]["PACKEDQTY"].ToString(); //dtoperationlist11.Rows[m1 - 1][dtmarkeridandponoandcolor.Rows[i]["CUTQTY"].ToString()].ToString();
                        //dtmarkeridandponoandcolor.Rows[m1 - 1]["CUTQTY"].ToString();


                        int mx = 0;
                        mx = gvproductiondashboard.Columns[dtoperationlist11.Rows[m1 - 1]["operationname"].ToString().Trim()].Index;
                        dr_POQTY[mx] = dtoperationlist11.Rows[m1 - 1]["QTY"].ToString();


                    }

                }
                dtoperationlist.Rows.Add(dr_POQTY);
            }

            gvproductiondashboard.DataSource = dtoperationlist;
            Common.gridcolor1(gvproductiondashboard);

            gvproductiondashboard.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvproductiondashboard.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            ////gvproductiondashboard.Columns["MARKERID"].Width = 75;
            //gvproductiondashboard.Columns["PO NO"].Width = 70;
            //gvproductiondashboard.Columns["COLOR"].Width = 170;
            //gvproductiondashboard.Columns["BRND NAME"].Width = 250;
            //gvproductiondashboard.Columns[4].Width = 70;
            //gvproductiondashboard.Columns[5].Width = 70;
            //gvproductiondashboard.Columns[6].Width = 70;
            //gvproductiondashboard.Columns[7].Width = 70;
            //gvproductiondashboard.Columns[8].Width = 70;
            //gvproductiondashboard.Columns[9].Width = 70;
            //gvproductiondashboard.Columns[10].Width = 70;
            //gvproductiondashboard.Columns[11].Width = 70;
            //gvproductiondashboard.Columns[12].Width = 70;

            dtmerge_exportexcell = dtoperationlist;
        }

        private void btngeneratebarcode_Click(object sender, EventArgs e)
        {
            bind_operationlist();
            BIND_DAILYREPORT();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //timer1.Enabled = true;
            //bind_operationlist();
        }

        private void gvproductiondashboard_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            DataGridViewRow tblrow = gvproductiondashboard.Rows[e.RowIndex];


            gvproductiondashboard.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.AliceBlue;
            gvproductiondashboard.Rows[e.RowIndex].Cells[5].Style.ForeColor = Color.Navy;


        }

        private void gvproductiondashboard_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bind_operationlist();

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "productiondashboard.xls"; // Default File Name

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
            //MessageBox.Show("Data Exported");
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

        private void gvproductiondashboard_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvproductiondashboard.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvproductiondashboard.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }

            lblqty.Text = sumNumbers.ToString();
        }

        private void CHECKDAILY_CheckedChanged(object sender, EventArgs e)
        {
            if (CHECKDAILY.Checked == true)
            {
                BIND_DAILYREPORT();
            }
            else if (CHECKDAILY.Checked == false)
            {
                bind_operationlist();
            }
        }

        private void BIND_DAILYREPORT()
        {
            //BAL_booking BAL = new BAL_booking();
            //DataTable dt = new DataTable();

            //dt = BAL.GetCategorylistbypocontrolchartlist("dailyreport_productiondashboard");

            //DataTable dt1 = new DataTable();

            //dt1 = BAL.GetCategorylistbypocontrolchartlist("dailyreport_productiondashboard_sum");

            //DataRow dr = dt.NewRow();
            //dr[5] = "TOTAL";
            //dr[6] = dt1.Rows[0][0].ToString();
            //dt.Rows.Add(dr);
            //GVDAY2DAY.DataSource = dt;
            //Common.gridcolor1(GVDAY2DAY);
            //GVDAY2DAY.Columns["markerid"].Visible = false;
            //GVDAY2DAY.Columns[0].Width = 150;
            //GVDAY2DAY.Columns[1].Width = 150;
            //GVDAY2DAY.Columns[2].Width = 150;
            //GVDAY2DAY.Columns[3].Width = 150;
            //GVDAY2DAY.Columns[4].Width = 150;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var all = (from x in context.productionbarcodedetails
                       where x.productionbarcodeid > 43448
                       select x).ToList();
            if (all.Count() > 0)
            {
                for (int i = 0; i < all.Count(); i++)
                {
                    BAL_MASTERCHART balm = new BAL_MASTERCHART();
                    DataTable dt = new DataTable();
                    dt = balm.CheckEnquiryNumberClosed("getponoandcolorandmarkeridbypartycuttingid", Convert.ToInt32(all[i].partycuttingid.Value));
                    if (dt.Rows.Count > 0)
                    {
                        balm.updateponoandcolorandmarkeridbyid("updateponoandcolorandmarkeridbyid", dt.Rows[0]["pono"].ToString(), dt.Rows[0]["color"].ToString(), Convert.ToInt32(dt.Rows[0]["markerid"].ToString()), Convert.ToInt32(dt.Rows[0]["partycuttingid"].ToString()));
                    }
                }
            }

        }

        private void gvproductiondashboard_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
