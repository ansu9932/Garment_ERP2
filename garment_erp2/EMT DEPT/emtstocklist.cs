using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace garment_erp2.EMT_DEPT
{
    public partial class emtstocklist : Form
    {
        DataTable dtmerge_exportexcell = new DataTable();
        public emtstocklist()
        {
            InitializeComponent();
        }

        private void emtstocklist_Load(object sender, EventArgs e)
        {
            //bind_EMTSTOCKLIST();
            //BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            //DataTable dtsum = new DataTable();

            //dtsum = balmaster.ITEMWISEAVAILABELSTOCKLIST("GETEMTDETAILSSUMX");
            //lblstgvalue.Text = dtsum.Rows[0]["STOREGE VALUE"].ToString();
            //lbltotalpcs.Text = dtsum.Rows[0]["BALQTY"].ToString();

            this.WindowState = FormWindowState.Maximized;

        }
        private void bind_EMTSTOCKLIST()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            gvemtstocklist.DataSource = dt;
            gvemtstocklist.Columns.Clear();
            dt = balmaster.ITEMWISEAVAILABELSTOCKLIST("EMTSTOCKCHARTDETAILS");
            if (dt.Rows.Count > 0)
            {
                gvemtstocklist.DataSource = dt;
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvemtstocklist.Columns.Add(btn1);
                btn1.HeaderText = "TO BE ISSUE";
                btn1.Text = "Click Me..";
                btn1.Name = "btnproceed";
                btn1.Width = 100;
                btn1.UseColumnTextForButtonValue = true;


                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                gvemtstocklist.Columns.Add(btn11);
                btn11.HeaderText = "ISSUED DETAILS";
                btn11.Text = "ISSUEDDETAIL";
                btn11.Name = "ISSUEDDETAILS";
                btn11.Width = 100;
                btn11.UseColumnTextForButtonValue = true;



                //DataGridViewButtonColumn btn111 = new DataGridViewButtonColumn();
                //gvemtstocklist.Columns.Add(btn111);
                //btn111.HeaderText = "ISSUED DETAILS";
                //btn111.Text = "UPDATE DEL QTY";
                //btn111.Name = "BTNDELEVERQTY";
                //btn111.Width = 100;
                //btn111.UseColumnTextForButtonValue = true;


                Common.gridcolor2(gvemtstocklist);

                gvemtstocklist.Columns[0].Width = 60;
                gvemtstocklist.Columns[1].Width = 120;
                gvemtstocklist.Columns[2].Width = 140;
                gvemtstocklist.Columns[3].Width = 80;
                gvemtstocklist.Columns[4].Width = 80;
                gvemtstocklist.Columns[5].Width = 80;
                gvemtstocklist.Columns[6].Width = 80;
                gvemtstocklist.Columns[7].Width = 80;
                gvemtstocklist.Columns[8].Width = 80;
                gvemtstocklist.Columns[9].Width = 80;

                dtmerge_exportexcell = dt;
                Int32 _totalpcs = 0;
                decimal _storegevalue = decimal.Zero;
                decimal _gmtamt=decimal.Zero;

                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    _storegevalue = Convert.ToDecimal(_storegevalue + Convert.ToDecimal(dt.Rows[j]["TTL ST CHARG"].ToString()));
                    _gmtamt = Convert.ToDecimal(_gmtamt+ Convert.ToDecimal(dt.Rows[j]["TOTAL AMT"].ToString()));
                    //_totalpcs = Convert.ToInt32(_totalpcs + Convert.ToInt32(dt.Rows[j]["BAL QTY"].ToString()));

                }
                lblstgvalue.Text = _storegevalue.ToString();
                lbltotalpcs.Text = _totalpcs.ToString();
            }
        }

        private void gvemtstocklist_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == gvemtstocklist.Columns["btnproceed"].Index && e.RowIndex >= 0)
            {
                Int32 _EMTID = 0;
                _EMTID = Convert.ToInt32(gvemtstocklist["EMTID", e.RowIndex].Value.ToString());
                EMT_DEPT.EMTISSUEDQTYLIST LIST = new EMTISSUEDQTYLIST();
                LIST._EMTID = _EMTID;
                LIST._stylename = gvemtstocklist["stylename", e.RowIndex].Value.ToString().Trim();
                LIST._Poid =Convert.ToInt32( gvemtstocklist["poid", e.RowIndex].Value.ToString().Trim());
                LIST.Show();
                this.Close();

            }


            //else if (e.ColumnIndex == gvemtstocklist.Columns["BTNDELEVERQTY"].Index && e.RowIndex >= 0)
            //{
            //    //Int32 _EMTID = 0;
            //    //_EMTID = Convert.ToInt32(gvemtstocklist["EMTID", e.RowIndex].Value.ToString());
            //    //EMT_DEPT.EMTISSUEDDETAILS LIST = new EMTISSUEDDETAILS();
            //    //LIST._stylename = gvemtstocklist["stylename", e.RowIndex].Value.ToString().Trim();
            //    //LIST.Show();
            //}
            else if (e.ColumnIndex == gvemtstocklist.Columns["ISSUEDDETAILS"].Index && e.RowIndex >= 0)
            {
                Int32 _EMTID = 0;
                _EMTID = Convert.ToInt32(gvemtstocklist["EMTID", e.RowIndex].Value.ToString());
                DataTable dt = new DataTable();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();

                dt = balmaster.EMTSTOCKCHARTDETAILSsizewise_issuedqty("EMTSTOCKCHARTDETAILSsizewise_issuedqty", gvemtstocklist["stylename", e.RowIndex].Value.ToString());
                if (dt.Rows.Count > 0)
                {

                    EMT_DEPT.EMTISSUEDDETAILS LIST = new EMTISSUEDDETAILS();
                    LIST._stylename = gvemtstocklist["stylename", e.RowIndex].Value.ToString().Trim();
                    LIST.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("NOT ISSUED DETAILS FOUND!");
                }

            }

          
        }

        private void gvemtstocklist_CellBorderStyleChanged(object sender, EventArgs e)
        {

        }

        private void btnweekclosing_Click(object sender, EventArgs e)
        {
            EMT_DEPT.emtweekclosing WK = new emtweekclosing();
            this.Close();
            WK.Show();

        }

        private void gvemtstocklist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvemtstocklist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void ddllinenumber_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddllinenumber_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void TXTLINENUMBER_TextChanged(object sender, EventArgs e)
        {
            //DataTable dt = new DataTable();
            //BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            //gvemtstocklist.DataSource = dt;
            //gvemtstocklist.Columns.Clear();

            //dt = balmaster.SEARCHEMTSTOCKCHARTDETAILS("SEARCHEMTSTOCKCHARTDETAILS", TXTLINENUMBER.Text.Trim());
            //if (dt.Rows.Count > 0)
            //{
            //    gvemtstocklist.DataSource = dt;
            //    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
            //    gvemtstocklist.Columns.Add(btn1);
            //    btn1.HeaderText = "TO BE ISSUE";
            //    btn1.Text = "Click Me..";
            //    btn1.Name = "btnproceed";
            //    btn1.UseColumnTextForButtonValue = true;
            //    dtmerge_exportexcell = dt;

            //    DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
            //    gvemtstocklist.Columns.Add(btn11);
            //    btn11.HeaderText = "ISSUED DETAILS";
            //    btn11.Text = "ISSUEDDETAIL";
            //    btn11.Name = "ISSUEDDETAILS";
            //    btn11.UseColumnTextForButtonValue = true;

            //    Common.gridcolor2(gvemtstocklist);
            //    gvemtstocklist.Columns[0].Width = 60;
            //    gvemtstocklist.Columns[1].Width = 120;
            //    gvemtstocklist.Columns[2].Width = 140;
            //    gvemtstocklist.Columns[3].Width = 80;
            //    gvemtstocklist.Columns[4].Width = 80;
            //    gvemtstocklist.Columns[5].Width = 80;
            //    gvemtstocklist.Columns[6].Width = 80;
            //    gvemtstocklist.Columns[7].Width = 80;
            //    gvemtstocklist.Columns[8].Width = 80;
            //    gvemtstocklist.Columns[9].Width = 80;

            //    Int32 _totalpcs = 0;
            //    decimal _storegevalue = decimal.Zero;
            //    decimal _gmtamt = decimal.Zero;

            //    //for (int j = 0; j < dt.Rows.Count; j++)
            //    //{
            //    //    _storegevalue = Convert.ToDecimal(_storegevalue + Convert.ToDecimal(dt.Rows[j]["TTL ST CHARG"].ToString()));
            //    //    _gmtamt = Convert.ToDecimal(_gmtamt + Convert.ToDecimal(dt.Rows[j]["TOTAL AMT"].ToString()));
            //    //    _totalpcs = Convert.ToInt32(_totalpcs + Convert.ToInt32(dt.Rows[j]["BAL QTY"].ToString()));

            //    //}
            //    lblstgvalue.Text = _storegevalue.ToString();
            //    lbltotalpcs.Text = _totalpcs.ToString();
            //    lblgmtamt.Text = _gmtamt.ToString();
            //}
        }

        private void button1_Click(object sender, EventArgs e)
        {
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

        private void button3_Click(object sender, EventArgs e)
        {
            BAL_booking bal1 = new BAL_booking();
            if (dtmerge_exportexcell.Rows.Count > 0)
            {
                this.Enabled = false;
                rptViewer rpt = new rptViewer();
                rpt.View_Report_PONO("emtstockreport", "", dtmerge_exportexcell, "L");
                rpt.Show();
                this.Enabled = true;
            }

        }

        private void TXTLINENUMBER_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                DataTable dtSummary = new DataTable();
                DataTable dtSummary1 = new DataTable();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                gvemtstocklist.DataSource = dt;
                gvemtstocklist.Columns.Clear();

                dt = balmaster.SEARCHEMTSTOCKCHARTDETAILS("SEARCHEMTSTOCKCHARTDETAILS", TXTLINENUMBER.Text.Trim());
                dtSummary = balmaster.GetSummarybystylename("GetSummarybystylename", TXTLINENUMBER.Text.Trim());
                dtSummary1 = balmaster.GetSummarybystylename("BalanceBoxbyStylename", TXTLINENUMBER.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvemtstocklist.DataSource = dt;

                    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                    gvemtstocklist.Columns.Add(btn1);
                    btn1.HeaderText = "TO BE ISSUE";
                    btn1.Text = "Click Me..";
                    btn1.Name = "btnproceed";
                    btn1.UseColumnTextForButtonValue = true;
                    dtmerge_exportexcell = dt;

                    DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                    gvemtstocklist.Columns.Add(btn11);
                    btn11.HeaderText = "ISSUED DETAILS";
                    btn11.Text = "ISSUEDDETAIL";
                    btn11.Name = "ISSUEDDETAILS";
                    btn11.UseColumnTextForButtonValue = true;

                    Common.gridcolor2(gvemtstocklist);
                    gvemtstocklist.Columns[0].Width = 60;
                    gvemtstocklist.Columns[1].Width = 120;
                    gvemtstocklist.Columns[2].Width = 140;
                    gvemtstocklist.Columns[3].Width = 80;
                    gvemtstocklist.Columns[4].Width = 80;
                    gvemtstocklist.Columns[5].Width = 80;
                    gvemtstocklist.Columns[6].Width = 80;
                    gvemtstocklist.Columns[7].Width = 80;
                    gvemtstocklist.Columns[8].Width = 80;
                    gvemtstocklist.Columns[9].Width = 80;

                    Int32 _totalpcs = 0;
                    decimal _storegevalue = decimal.Zero;
                    decimal _gmtamt = decimal.Zero;

                    //for (int j = 0; j < dt.Rows.Count; j++)
                    //{
                    //    _storegevalue = Convert.ToDecimal(_storegevalue + Convert.ToDecimal(dt.Rows[j]["TTL ST CHARG"].ToString()));
                    //    _gmtamt = Convert.ToDecimal(_gmtamt + Convert.ToDecimal(dt.Rows[j]["TOTAL AMT"].ToString()));
                    //    _totalpcs = Convert.ToInt32(_totalpcs + Convert.ToInt32(dt.Rows[j]["BAL QTY"].ToString()));

                    //}
                    lblstgvalue.Text = _storegevalue.ToString();
                    lbltotalpcs.Text = _totalpcs.ToString();
                    if (dtSummary.Rows.Count > 0)
                    {
                        lblbox.Text = dtSummary1.Rows[0]["BOX"].ToString();
                        lbltotalpcs.Text = dtSummary.Rows[0]["BALQTY"].ToString();
                        lblstgvalue.Text = dtSummary.Rows[0]["BALQTY1"].ToString();

                    }
                }
            }
        }

        private void TXTLINENUMBER_ImeModeChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //loading print 
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();

            dt = bal.EMTPRINT_LADGE("EMTPRINT_LADGE", Convert.ToString(TXTLINENUMBER.Text.Trim()));
            dt1 = bal.EMTPRINT_LADGE("GETSTYLEWISEpRINTBYSTYLENAME", Convert.ToString(TXTLINENUMBER.Text.Trim()));
            //GETSTYLEWISEpRINTBYSTYLENAME

            if (dt.Rows.Count > 0)
            {

                rptViewer rpt = new rptViewer();
                rpt.View_Report_PONO("emtledjer - Copy", "", dt, "L");
                rpt.Show();

                rptViewer rpt1 = new rptViewer();
                rpt1.View_Report_PONO("emtledjer", "", dt1, "L");
                rpt1.Show();

            }
        }

        private void btnInvoiceBase_Click(object sender, EventArgs e)
        {
            //loading print 
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();

            dt = bal.EMTPRINT_LADGE("EMTPRINT_LADGE", Convert.ToString(TXTLINENUMBER.Text.Trim()));
            dt1 = bal.EMTPRINT_LADGE("GETSTYLEWISEpRINTBYSTYLENAME", Convert.ToString(TXTLINENUMBER.Text.Trim()));
            //GETSTYLEWISEpRINTBYSTYLENAME

            if (dt.Rows.Count > 0)
            {

                rptViewer rpt = new rptViewer();
                rpt.View_Report_PONO("emtledjer-POBASE", "", dt, "L");
                rpt.Show();

                
            }

            ////loading print 
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //DataTable dt1 = new DataTable();
            //DataTable merge = new DataTable();

            //dt = bal.GETTOTALINVOICELISTBYSTYLENAME("GETTOTALINVOICELISTBYSTYLENAME", Convert.ToString(TXTLINENUMBER.Text.Trim()));
            //for (int k = 0; k < dt.Rows.Count; k++)
            //{
            //    dt1 = bal.GETMOTHERTOCHLIDRELATIONDETAILSBYINVOICENO("GETMOTHERTOCHLIDRELATIONDETAILSBYINVOICENO", Convert.ToString(TXTLINENUMBER.Text.Trim()),Convert.ToInt32(dt.Rows[k]["INVOICENO"].ToString()));
            //    merge.Merge(dt1);
            //}

            ////GETSTYLEWISEpRINTBYSTYLENAME

            //if (merge.Rows.Count > 0)
            //{
            //    rptViewer rpt1 = new rptViewer();
            //    rpt1.View_Report_PONO("emtledjer - Copy - Copy (2)", "", merge, "L");
            //    rpt1.Show();

            //}
        }

    }
}
