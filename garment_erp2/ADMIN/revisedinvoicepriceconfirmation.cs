using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class revisedinvoicepriceconfirmation : Form
    {
        public revisedinvoicepriceconfirmation()
        {
            InitializeComponent();
        }

        private void revisedinvoicepriceconfirmation_Load(object sender, EventArgs e)
        {
            BIND_GRID();
            this.WindowState = FormWindowState.Maximized;
        }

        private void BIND_GRID()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvinvoicelist.DataSource = dt;
            dt = balacc.ChangePricebyunapproved("ChangePricebyunapproved");

            if (dt.Rows.Count > 0)
            {
                gvinvoicelist.Columns.Clear();
                gvinvoicelist.DataSource = dt;
                Common.gridcolor2(gvinvoicelist);


                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvinvoicelist.Columns.Add(btn);
                btn.HeaderText = "View";
                btn.Text = "Click Me";
                btn.Name = "btnview";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;
            }
            //else { MessageBox.Show("THERE IS NO PENDING INVOICE PRICE CONFIRMATION...! "); }
        }

        private void gvinvoicelist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvinvoicelist.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                lblid.Text = (gvinvoicelist["id", e.RowIndex].Value.ToString());
                lblhitid.Text = (gvinvoicelist["hitid", e.RowIndex].Value.ToString());
                txtreason.Text = (gvinvoicelist["reason", e.RowIndex].Value.ToString());
                DataTable dt = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dt = bal.GETBASICDETAILSBYID_ACCOUNTHISTRY("GETBASICDETAILSBYID_ACCOUNTHISTRY", Convert.ToInt32(lblid.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    lblnewprice.Text = dt.Rows[0]["newgmtvalue"].ToString();
                    lblnewoldprice.Text = dt.Rows[0]["gmtvalue"].ToString();

                }

                pnlapprovale.Visible = true;
                txtreason.ReadOnly = true;

            }
        }

        private void btnconfirmation_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            if (txtcomment.Text != "")
            {

                balacc.updatepriceconfirmationbyid("updatepriceconfirmationbyid", txtcomment.Text.Trim().ToUpper(), Common.Username1, Convert.ToInt32(lblid.Text.Trim()));
                balacc.updatepriceconfirmationbyid_dropwise("updatepriceconfirmationbyid_dropwise", Convert.ToDecimal(lblnewprice.Text), Convert.ToInt32(lblhitid.Text));
                BIND_GRID();
                pnlapprovale.Visible = false;
            }
            else { MessageBox.Show("BLANK COMMENT NOT ALLOWED, PLEASE MENTION COMMENT "); txtcomment.Focus(); }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlapprovale.Visible = false;
            txtcomment.Text = "";
            txtreason.Text = "";
            BIND_GRID();

        }
    }
}
