using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class EMTOPENNINGSTOCKREPORT : Form
    {
        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
        public EMTOPENNINGSTOCKREPORT()
        {
            InitializeComponent();
        }

        private void GVEMTSTOCK_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void EMTOPENNINGSTOCKREPORT_Load(object sender, EventArgs e)
        {
            bind_stockreport();
            this.WindowState = FormWindowState.Maximized;
        }

        private void bind_stockreport()
        {
            balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtsumm = new DataTable();
            GVEMTSTOCK.DataSource = dt;
            dt = balacc.accountinvoice_view("OPENNINGVALUE");
            //dtsumm = balacc.accountinvoice_view("OPENNINGVALUE_summary");
            dtsumm = balacc.accountinvoice_view("closingstocksumary");
            
            if (dt.Rows.Count > 0)
            {
                GVEMTSTOCK.DataSource = dt;
                Common.gridcolor2(GVEMTSTOCK);
                gvsummary.DataSource = dtsumm;

                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                GVEMTSTOCK.Columns.Add(btn11);
                btn11.HeaderText = "DETAILS";
                btn11.Text = "VIEW";
                btn11.Name = "BTNVIEW";
                btn11.Width = 100;
                btn11.UseColumnTextForButtonValue = true;
            }
        }

        private void GVEMTSTOCK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVEMTSTOCK.Columns["BTNVIEW"].Index && e.RowIndex >= 0)
            {
                string _STYLENAME = GVEMTSTOCK["stylename", e.RowIndex].Value.ToString().Trim();
                balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.GOODSDELEVERTOTMBYSTYLENAME("GOODSDELEVERTOTMBYSTYLENAME", _STYLENAME);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    PNLVIEW.Visible = true;

                }

            }
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PNLVIEW.Visible = false;
        }

        private void PNLVIEW_Paint(object sender, PaintEventArgs e)
        {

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

        private void txtlinecode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                DataTable dtsumm = new DataTable();
                GVEMTSTOCK.DataSource = dt;
                dt = balacc.accountinvoice_view1("OPENNINGVALUE_stylename", txtlinecode.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    GVEMTSTOCK.DataSource = dt;
                    Common.gridcolor2(GVEMTSTOCK);
                }
                else
                {
                    bind_stockreport();
                }

            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
