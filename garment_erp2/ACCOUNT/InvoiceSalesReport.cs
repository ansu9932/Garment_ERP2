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
    public partial class InvoiceSalesReport : Form
    {
        public InvoiceSalesReport()
        {
            InitializeComponent();
        }

        private void dtpto_ValueChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            ddlbrandname.Enabled = false;
            DataTable dt = new DataTable();
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            if (checkBox1.Checked == true)
            {
                string _from = Convert.ToDateTime(dtpfrom.Text).ToString("dd/MMM/yyyy");
                string _to = Convert.ToDateTime(dtpto.Text).ToString("dd/MMM/yyyy");

                dt = bal.GetBrandnamebydatewise("GetBrandnamebydatewise", _from, _to);
                if(dt.Rows.Count > 0)
                {
                    ddlbrandname.DataSource = dt;
                    ddlbrandname.DisplayMember = "brandname";
                    ddlbrandname.ValueMember = "brandname";
                    ddlbrandname.Enabled = true;
                }
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {

            ddlbrandname.Enabled = false;
            DataTable dt = new DataTable(); gvSalesReport.DataSource = dt;
            DataTable dtSummary = new DataTable(); gvsummary.DataSource = dtSummary;
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            if (checkBox1.Checked == true)
            {
                string _from = Convert.ToDateTime(dtpfrom.Text).ToString("dd/MMM/yyyy");
                string _to = Convert.ToDateTime(dtpto.Text).ToString("dd/MMM/yyyy");

                dt = bal.DATEWISE_SALES_POLIST("DATEWISE_SALES_POLIST", _from, _to,ddlbrandname.Text.Trim());
                dtSummary = bal.DATEWISE_SALES_POLIST("DATEWISE_SALES_POLIST_Summary", _from, _to, ddlbrandname.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvSalesReport.DataSource = dt;
                    Common.gridcolor2(gvSalesReport);
                    gvSalesReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvSalesReport.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    gvsummary.DataSource = dtSummary;
                    Common.gridcolor2(gvsummary);
                    gvsummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvsummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    ddlbrandname.Enabled = true;

                }
            }
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvSalesReport.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvSalesReport.Rows.Count - 1; i++)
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

        private void button1_Click(object sender, EventArgs e)
        {
            //EXPORT TO EXCEL....

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(gvSalesReport, sfd.FileName);
                MessageBox.Show("Data Exported");
            }
        }

        private void gvSalesReport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvPolist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
