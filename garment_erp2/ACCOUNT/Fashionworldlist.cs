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
    public partial class Fashionworldlist : Form
    {
        public Fashionworldlist()
        {
            InitializeComponent();
        }

        private void Fashionworldlist_Load(object sender, EventArgs e)
        {
            gvFwList();
            this.WindowState = FormWindowState.Maximized;

        }
        private void gvFwList()
        {
            dataGridView1.Columns.Clear();
            DataTable dtreport = new DataTable();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();

            dataGridView1.DataSource = dtreport;
            dtreport = bal.GetSalesTrimsInvoiceList("GetFashionworlditemdescripotionbylIST");
            dataGridView1.DataSource = dtreport;
            Common.gridcolor2(dataGridView1);
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            dataGridView1.Columns.Add(btn);
            btn.HeaderText = "View";
            btn.Text = "Click Me";
            btn.Name = "btnview";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;



        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                //dtreport = bal.GettrimsdonumberSalesInvoiceBYINVOICENO("GettrimsdonumberSalesInvoiceBYINVOICENO", (GvSalesTrimsInvoice["INVOICENO", e.RowIndex].Value.ToString()));
                dtreport = bal.GetFashionworlditemdescripotionbylISTbyinvno("GetFashionworlditemdescripotionbylISTbyinvno", Convert.ToInt32((dataGridView1["InvoiceNO", e.RowIndex].Value.ToString())));

                if (dtreport.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report_EMTACCOUNT("FashionWorldINvoice", "", dtreport, "P");
                    r.Show();
                }
            }
        }
    }
}
