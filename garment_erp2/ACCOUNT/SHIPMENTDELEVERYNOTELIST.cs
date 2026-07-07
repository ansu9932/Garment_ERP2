using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ACCOUNT
{
    public partial class SHIPMENTDELEVERYNOTELIST : Form
    {
        public SHIPMENTDELEVERYNOTELIST()
        {
            InitializeComponent();
        }

        private void SHIPMENTDELEVERYNOTELIST_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            this.WindowState = FormWindowState.Maximized;
        }

        private void rbtdono_CheckedChanged(object sender, EventArgs e)
        {
             dataGridView1.Columns.Clear();

            if (rbtdono.Checked == true)
            {
                //ShipmntDolist
                bal_add_accountinvoice balAcc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balAcc.ShipmntDolist("ShipmntDolist");
                dataGridView1.DataSource = dt; Common.gridcolor2(dataGridView1);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                dataGridView1.Columns.Add(btn);
                btn.HeaderText = "DO PRINT";
                btn.Text = "DO PRINT";
                btn.Name = "btnPrint";
                btn.UseColumnTextForButtonValue = true;


            }
            else if (rbtdebiteno.Checked == true)
            {
                //ShipmentDowiseCMDebiteNoteList
                bal_add_accountinvoice balAcc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balAcc.ShipmntDolist("ShipmentDowiseCMDebiteNoteList");
                dataGridView1.DataSource = dt; Common.gridcolor2(dataGridView1);
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                dataGridView1.Columns.Add(btn);
                btn.HeaderText = "DEBITE NOTE PRINT";
                btn.Text = "DEBITE NOTE PRINT";
                btn.Name = "btnPrint";
                btn.UseColumnTextForButtonValue = true;
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["btnPrint"].Index && e.RowIndex >= 0)
            {
                if (rbtdono.Checked == true)
                {
                    Int32 _DONO = 0;
                    _DONO = Convert.ToInt32(dataGridView1["DONO", e.RowIndex].Value.ToString());

                    bal_add_accountinvoice balAcc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    dt = balAcc.ShipmntDolistbydono("ShipmntDolistbydono",_DONO);

                    rptViewer r = new rptViewer();

                    r.View_Report_PONO_ACCOUNT("invoicedeliveryreport", "", dt, "L");
                    r.Show();
                

                }
                else if (rbtdebiteno.Checked == true)
                {
                    Int32 _Debitenote = 0;
                    _Debitenote = Convert.ToInt32(dataGridView1["debitenoteid", e.RowIndex].Value.ToString());

                    bal_add_accountinvoice balAcc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    dt = balAcc.ShipmentDowiseCMDebiteNoteListbydebiteno("ShipmentDowiseCMDebiteNoteListbydebiteno", _Debitenote);

                    rptViewer r = new rptViewer();

                    r.View_Report_PONO_ACCOUNT("debitenotecm", "", dt, "L");
                    r.Show();
                
                }
                
            }

        }

        private void rbtdebiteno_CheckedChanged(object sender, EventArgs e)
        {
            dataGridView1.Columns.Clear();

            if (rbtdono.Checked == true)
            {
                //ShipmntDolist
                bal_add_accountinvoice balAcc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balAcc.ShipmntDolist("ShipmntDolist");
                dataGridView1.DataSource = dt; Common.gridcolor2(dataGridView1);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                dataGridView1.Columns.Add(btn);
                btn.HeaderText = "DO PRINT";
                btn.Text = "DO PRINT";
                btn.Name = "btnPrint";
                btn.UseColumnTextForButtonValue = true;


            }
            else if (rbtdebiteno.Checked == true)
            {
                //ShipmentDowiseCMDebiteNoteList
                bal_add_accountinvoice balAcc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balAcc.ShipmntDolist("ShipmentDowiseCMDebiteNoteList");
                dataGridView1.DataSource = dt; Common.gridcolor2(dataGridView1);
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                dataGridView1.Columns.Add(btn);
                btn.HeaderText = "DEBITE NOTE PRINT";
                btn.Text = "DEBITE NOTE PRINT";
                btn.Name = "btnPrint";
                btn.UseColumnTextForButtonValue = true;
            }

        }

        private void txtsearch_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
                dataGridView1.Columns.Clear();

                if (rbtdono.Checked == true)
                {
                    //ShipmntDolist
                    bal_add_accountinvoice balAcc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    dt = balAcc.ShipmntDolistbydono("ShipmntDolistbydono",Convert.ToInt32(txtsearch.Text.Trim()));
                    dataGridView1.DataSource = dt; Common.gridcolor2(dataGridView1);

                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                    dataGridView1.Columns.Add(btn);
                    btn.HeaderText = "DO PRINT";
                    btn.Text = "DO PRINT";
                    btn.Name = "btnPrint";
                    btn.UseColumnTextForButtonValue = true;


                }
                else if (rbtdebiteno.Checked == true)
                {
                    //ShipmentDowiseCMDebiteNoteList
                    bal_add_accountinvoice balAcc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    dt = balAcc.ShipmentDowiseCMDebiteNoteListbydebiteno("ShipmentDowiseCMDebiteNoteListbydebiteno", Convert.ToInt32(txtsearch.Text.Trim()));
                    dataGridView1.DataSource = dt; Common.gridcolor2(dataGridView1);
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                    dataGridView1.Columns.Add(btn);
                    btn.HeaderText = "DEBITE NOTE PRINT";
                    btn.Text = "DEBITE NOTE PRINT";
                    btn.Name = "btnPrint";
                    btn.UseColumnTextForButtonValue = true;
                }

            }
        }

        private void _txtsearchpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                dataGridView1.Columns.Clear();

                bal_add_accountinvoice balAcc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balAcc.ShipmntDolistbydono("SearchDoListbypono", Convert.ToInt32(_txtsearchpono.Text.Trim()));
                dataGridView1.DataSource = dt; Common.gridcolor2(dataGridView1);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                dataGridView1.Columns.Add(btn);
                btn.HeaderText = "DO PRINT";
                btn.Text = "DO PRINT";
                btn.Name = "btnPrint";
                btn.UseColumnTextForButtonValue = true;


            }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
