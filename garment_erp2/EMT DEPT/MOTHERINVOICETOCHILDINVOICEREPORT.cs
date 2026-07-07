using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class MOTHERINVOICETOCHILDINVOICEREPORT : Form
    {
        public MOTHERINVOICETOCHILDINVOICEREPORT()
        {
            InitializeComponent();
        }

        private void MOTHERINVOICETOCHILDINVOICEREPORT_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            BIND_GRID();

        }

        private void BIND_GRID()
        {
            //GETMOTHERTOCHILDINVOICELIST
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GETMOTHERTOCHILDINVOICELIST("GETMOTHERTOCHILDINVOICELIST_LIST");
            if (dt.Rows.Count > 0)
            {
                gvemtstocklist.DataSource = dt;
                Common.gridcolor2(gvemtstocklist);

            }
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
            this.WindowState = FormWindowState.Maximized;
        }

        private void gvemtstocklist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            if (TXTLINENUMBER.Text.Trim() != "")
            {
                dt = balacc.Getstyledetailslistbystylename("SEARCHGETMOTHERTOCHILDINVOICELIST_LISTBYLINECODE", TXTLINENUMBER.Text.Trim());

            }
            else
            {
                dt = balacc.GETMOTHERTOCHILDINVOICELIST("GETMOTHERTOCHILDINVOICELIST_LIST");
            }

            if (dt.Rows.Count > 0)
            {
                this.Enabled = false;
                rptViewer view = new rptViewer();
                view.View_Report_EMTPRINT("MotherInvoiceList", "", dt, "L");
                view.Show();
                this.Enabled = true;
            }
        }

        private void TXTLINENUMBER_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                gvemtstocklist.DataSource = null;
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.Getstyledetailslistbystylename("SEARCHGETMOTHERTOCHILDINVOICELIST_LISTBYLINECODE", TXTLINENUMBER.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvemtstocklist.DataSource = dt;
                    Common.gridcolor2(gvemtstocklist);
                }
            }
        }

        private void okButton_Click_1(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvemtstocklist.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvemtstocklist.Rows.Count - 1; i++)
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

                ToCsV(gvemtstocklist, sfd.FileName);
                MessageBox.Show("Data Exported");
            }
        }
    }
}
