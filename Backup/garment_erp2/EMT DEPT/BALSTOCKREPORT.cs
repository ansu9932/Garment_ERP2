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
    public partial class BALSTOCKREPORT : Form
    {
        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
        DataTable dtmain = new DataTable();
        public BALSTOCKREPORT()
        {
            InitializeComponent();
        }

        private void BALSTOCKREPORT_Load(object sender, EventArgs e)
        {
            bind_goodsBALSTOCK();
            bind_summary();
            this.WindowState = FormWindowState.Maximized;
        }
        private void bind_summary()
        {
            balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GETVERIFIEDEMTGOODS("BALSTOCKREPORTSUMMARY");
            if (dt.Rows.Count > 0)
            {
                gvsummary.DataSource = dt; 
                Common.gridcolor2(gvsummary);

            }
        }

        private void bind_goodsBALSTOCK()
        {
            balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GETVERIFIEDEMTGOODS("BALSTOCKREPORT");
            if (dt.Rows.Count > 0)
            {
                GVBALSTOCK.DataSource = dt; dtmain = dt;
                Common.gridcolor2(GVBALSTOCK);

            }
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVBALSTOCK_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void txtlinecode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BIND_GRID(txtlinecode.Text.Trim());
            }
        }

        private void BIND_GRID(string LINECODE)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            balacc = new bal_add_accountinvoice();
            dt = balacc.GOODSDELEVERTOTMBYSTYLENAME("BALSTOCKREPORTbystylename_SUMMARY", LINECODE.Trim());
            GVBALSTOCK.Columns.Clear();
            if (dt.Rows.Count > 0)
            {
                GVBALSTOCK.DataSource = dt; dtmain = dt;
                Common.gridcolor2(GVBALSTOCK);

                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                GVBALSTOCK.Columns.Add(btn11);
                btn11.HeaderText = "DETAILS";
                btn11.Text = "VIEW";
                btn11.Name = "BTNVIEW1";
                btn11.Width = 100;
                btn11.UseColumnTextForButtonValue = true;
            }
            else
            {
                bind_goodsBALSTOCK();
            }
        }
        private void BIND_GRID_invoiceno(string LINECODE)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            balacc = new bal_add_accountinvoice();
            dt = balacc.GOODSDELEVERTOTMBYSTYLENAME("BALSTOCKREPORTbyINVOICENO", LINECODE.Trim());
            if (dt.Rows.Count > 0)
            {
                GVBALSTOCK.DataSource = dt; dtmain = dt;
                Common.gridcolor2(GVBALSTOCK);

            }
            else
            {
                bind_goodsBALSTOCK();
            }
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BIND_GRID_invoiceno(txtinvoiceno.Text.Trim());
            }

        }

        private void GVBALSTOCK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (txtlinecode.Text.Trim() != "")
            {
                if (e.ColumnIndex == GVBALSTOCK.Columns["BTNVIEW1"].Index && e.RowIndex >= 0)
                {
                    string _STYLENAME = GVBALSTOCK["LINECODE", e.RowIndex].Value.ToString().Trim();
                    balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    dt = balacc.GOODSDELEVERTOTMBYSTYLENAME("BALSTOCKREPORTbystylename", _STYLENAME);
                    if (dt.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dt; dtmain = dt;
                        Common.gridcolor2(dataGridView1);
                        PNLVIEW.Visible = true;

                    }

                }
            }
        }

        private void btnclosed_Click(object sender, EventArgs e)
        {
            PNLVIEW.Visible = false;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < dataGridView1.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(dataGridView1.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            tlblPriceTotal.Text = "Sum: " + sumNumbers.ToString();

        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            //BALSTOCKREPORTbyemtdate
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            balacc = new bal_add_accountinvoice();
            string _from = Convert.ToDateTime(dtpfrom.Text).ToString("dd/MMM/yyyy");
            string _to = Convert.ToDateTime(dtpto.Text).ToString("dd/MMM/yyyy");
            GVBALSTOCK.Columns.Clear();
            dt = balacc.BALSTOCKREPORTbyemtdate("BALSTOCKREPORTbyemtdate",_from , _to);
            if (dt.Rows.Count > 0)
            {
                GVBALSTOCK.DataSource = dt; dtmain = dt;
                Common.gridcolor2(GVBALSTOCK);

            }
            else
            {
                bind_goodsBALSTOCK();
            }

        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print ?", "BAL STOCK REPORT ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();
                //BAL_MASTERCHART BALM = new BAL_MASTERCHART();
                //DataTable dt = new DataTable();
                ////dtreport = BALM.tmsinvoicelistbyinvoiceno("tmsinvoicelistbyinvoiceno", _TMSINVOICENO);
                //dtreport = balacc.GETVERIFIEDEMTGOODS("BALSTOCKREPORT");
           
                if (dtmain.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;
                    rptViewer r = new rptViewer();
                    if (chklinecode.Checked == true)
                    {
                        r.View_Report_EMTPRINT("Copy of emtBALreport", "", dtmain, "L");
                    }
                    else
                    {
                        r.View_Report_EMTPRINT("emtBALreport", "", dtmain, "L");
                    }
                    r.Show();
                }
            }
        }

        private void chklinecode_CheckedChanged(object sender, EventArgs e)
        {
            if (chklinecode.Checked == false)
            {
                bind_goodsBALSTOCK();
                bind_summary();
            }
            else
            {
                bind_goodsBALSTOCK_LINECODEWISEONLY();
                bind_summary();
            }
        }

        private void bind_goodsBALSTOCK_LINECODEWISEONLY()
        {
            balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GETVERIFIEDEMTGOODS("BALSTOCKREPORT_LINECODEWISE");
            if (dt.Rows.Count > 0)
            {
                GVBALSTOCK.DataSource = dt; dtmain = dt;
                Common.gridcolor2(GVBALSTOCK);

            }
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(GVBALSTOCK.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < GVBALSTOCK.Rows.Count - 1; i++)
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

                ToCsV(GVBALSTOCK, sfd.FileName);
                MessageBox.Show("Data Exported");
            }
        }
    }
}
