using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.MACHINERY_CHART
{
    public partial class machinerypartdetails : Form
    {
        public machinerypartdetails()
        {
            InitializeComponent();
        }

        private void machinerypartdetails_Load(object sender, EventArgs e)
        {
            getmachinepurchasedetailsONLY();
        }
        private void getmachinepurchasedetailsONLY()
        {
            dataGridView1.Columns.Clear();
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.GETBRANDDETAILS("getmachinepurchasedetailsONLY");
            dataGridView1.DataSource = dt;
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            dataGridView1.Columns.Add(btn);
            btn.HeaderText = "PRINT";
            btn.Text = "PRINT";
            btn.Name = "btnmachinePrint";
            btn.Width = 120;
            btn.UseColumnTextForButtonValue = true;

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            dataGridView1.Columns.Add(btn1);
            btn1.HeaderText = "GRVNO";
            btn1.Text = "GRVNO";
            btn1.Name = "btnmachineGRVNO";
            btn1.Width = 120;
            btn1.UseColumnTextForButtonValue = true;

            Common.gridcolor2(dataGridView1);

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 19 && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _PID = 0;
                _PID = Convert.ToInt32(dataGridView1["purchaseno", e.RowIndex].Value.ToString());
                lblmachineunitno.Text = _PID.ToString();

                if (DialogResult.Yes == MessageBox.Show("You want to Print ?", "MACHINERY PARTS PURCHASE ORDER?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    System.Data.DataTable dtreport = new System.Data.DataTable();

                    BAL_Add_machinery bal = new BAL_Add_machinery();
                    DataTable dt = new DataTable();
                    dtreport = bal.getmachinepurchasedetailsbyid1("getmachinepurchasedetailsbyid", _PID);
                    if (dtreport.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report_PONO_MACHINERY("PURCHASEMACHINERYREPORT", "", dtreport, "p");
                        r.Show();
                    }



                }

            }

            if (e.ColumnIndex == 20 && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _PID = 0;
                _PID = Convert.ToInt32(dataGridView1["purchaseno", e.RowIndex].Value.ToString());
                lblmachineunitno.Text = _PID.ToString();

                pnlgrvno.Visible = true;
            }
        }

        private void btngrvno_Click(object sender, EventArgs e)
        {
            BAL_Add_machinery balmach = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            dt = balmach.updatemachinegrvno("updatemachinepartsgrvno", Convert.ToInt32(lblmachineunitno.Text), txtbillofentry.Text.Trim().ToUpper(), txtinvoiceno.Text.Trim().ToUpper());
            MessageBox.Show("DATA UPDATE SUCCESSFULLY");
            pnlgrvno.Visible = false; getmachinepurchasedetailsONLY();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlgrvno.Visible = false; getmachinepurchasedetailsONLY();
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
