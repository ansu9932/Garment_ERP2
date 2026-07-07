using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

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
            //BIND_FABRICITEMLIST();
            //BIND_MONTHWISETOTALQTY_summaryreport_master();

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
            // bal_add_accountinvoice bal = new bal_add_accountinvoice();
            // DataTable dt = new DataTable(); gvfbreport.DataSource = dt;
            //dt= bal.fabricstockreportbydatewise("fabricstockreportbydatewise", Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy"));
            //if (dt.Rows.Count > 0) { gvfbreport.DataSource = dt; Common.gridcolor2(gvfbreport); }

            //DataTable dtsummary = new DataTable(); gvsummary_master.DataSource = dtsummary;
            //dtsummary = bal.fabricstockreportbydatewise("fabricstockreportbydatewise_summary", Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy"));
            //if (dtsummary.Rows.Count > 0) { gvsummary_master.DataSource = dtsummary; Common.gridcolor2(gvsummary_master); }

            FABRICFILTER();



            //DataTable dtsummary = new DataTable(); gvsummary_master.DataSource = dtsummary;
            //dtsummary = bal.fabricstockreportbydatewise("fabricstockreportbydatewise_summary", Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy"));
            //if (dtsummary.Rows.Count > 0) { gvsummary_master.DataSource = dtsummary; Common.gridcolor2(gvsummary_master); }


        }

        private void FABRICFILTER()
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            if (chkdate.Checked == true)
            {
                DataTable dt = new DataTable(); gvfbreport.DataSource = dt;
                dt = bal.GetFabricStockReportbyDateWise("GetFabricStockReportbyDateWise", Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy"));
                if (dt.Rows.Count > 0) { gvfbreport.DataSource = dt; Common.gridcolor2(gvfbreport); }

                if (chketfno.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "ETFNO= '" + txtsearchetfno.Text.Trim() + "'";
                    dt = dv11.ToTable();
                }
                if (chklpono.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "LPONO= '" + txtsearchlpono.Text.Trim() + "'";
                    dt = dv11.ToTable();
                }
                if (chkAge.Checked == true)
                {
                    dt = bal.GetFabricStockReportbyAgeDate("GetFabricStockReportbyAgeDate", Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy"),Convert.ToInt32(txtAge.Text.Trim()));
                    if (dt.Rows.Count > 0) { gvfbreport.DataSource = dt; Common.gridcolor2(gvfbreport); }
                    dtmerge_exportexcell = dt;
                }
                dtmerge_exportexcell = dt;
            }
            else
            {
                if (chketfno.Checked == true)
                {
                    DataTable dt = new DataTable(); gvfbreport.DataSource = dt;
                    dt = bal.GetFabricStockReportbyetfno("GetFabricStockReportbyetfno", txtsearchetfno.Text.Trim());
                    if (dt.Rows.Count > 0) { gvfbreport.DataSource = dt; Common.gridcolor2(gvfbreport); }
                    dtmerge_exportexcell = dt;

                }
                if (chklpono.Checked == true)
                {
                    DataTable dt = new DataTable(); gvfbreport.DataSource = dt;
                    dt = bal.GetFabricStockReportbyetfno("GetFabricStockReportbylpono", txtsearchlpono.Text.Trim());
                    if (dt.Rows.Count > 0) { gvfbreport.DataSource = dt; Common.gridcolor2(gvfbreport); }
                    dtmerge_exportexcell = dt;
                }

                if (chkAge.Checked == true)
                {
                    DataTable dt = new DataTable(); gvfbreport.DataSource = dt;
                    dt = bal.GetFabricStockReportbyAge("GetFabricStockReportbyAge", Convert.ToInt32(txtAge.Text.Trim()));
                    if (dt.Rows.Count > 0) { gvfbreport.DataSource = dt; Common.gridcolor2(gvfbreport); }
                    dtmerge_exportexcell = dt;
                }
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

        private void btnPrint_Click_1(object sender, EventArgs e)
        {
            if (dtmerge_exportexcell.Rows.Count > 0)
            {
                rptViewer rpt = new rptViewer();
                rpt.View_Report("CuttingReport_Account", "", dtmerge_exportexcell, "L");
                rpt.Show();
            }

        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dtpfrom.Enabled = true; dtpto.Enabled = true;
            }
            else if (chkdate.Checked == false)
            {
                dtpfrom.Enabled = false; dtpto.Enabled = false;
            }
        }

        private void chketfno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketfno.Checked == true)
            {
                txtsearchetfno.Enabled = true;
            }
            else if (chketfno.Checked == false)
            {
                txtsearchetfno.Enabled = false;
            }
        }

        private void chklpono_CheckedChanged(object sender, EventArgs e)
        {
            if (chklpono.Checked == true)
            {
                txtsearchlpono.Enabled = true;
            }
            else if (chketfno.Checked == false)
            {
                txtsearchlpono.Enabled = false;
            }
        }

        private void txtsearchetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                FABRICFILTER();
            }
        }

        private void txtsearchlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                FABRICFILTER();
            }
        }

        private void txtAge_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                FABRICFILTER();
            }
        }

        private void chkAge_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAge.Checked == true)
            {
                txtAge.Enabled = true;
            }
            else if (chkAge.Checked == false)
            {
                txtAge.Enabled = false;
            }
        }

        private void dtpClosingStockAsOn_CloseUp(object sender, EventArgs e)
        {
            GetClosingStock();
        }

        private void GetClosingStock()
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
           
            DataTable dt = new DataTable(); gvfbreport.DataSource = dt;
            dt = bal.GetFabricStockReportbyDateWise_ClosingStock("GetFabricStockReportbyDateWise_ClosingStock", Convert.ToDateTime(dtpClosingStockAsOn.Text.Trim()).ToString("dd/MMM/yyyy"));
            if (dt.Rows.Count > 0) { gvfbreport.DataSource = dt; Common.gridcolor2(gvfbreport); }

        }

        private void btnClosingStockPrint_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();

            DataTable dt = new DataTable(); 
            dt = bal.GetFabricStockReportbyDateWise_ClosingStock("GetFabricStockReportbyDateWise_ClosingStock", Convert.ToDateTime(dtpClosingStockAsOn.Text.Trim()).ToString("dd/MMM/yyyy"));
            if (dt.Rows.Count > 0)
            {
                

                rptViewer rpt = new rptViewer();
                rpt.View_Report("CuttingReport_Account - Copy", "", dt, "p");
                rpt.Show();
            }

        }

    }
}
