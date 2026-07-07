using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class Requestchangegmtvaluebyinvoice : Form
    {
        public Requestchangegmtvaluebyinvoice()
        {
            InitializeComponent();
        }
        public bool Validation_Request()
        {
            bool flage = true;
            if (txtinvoiceno.Text == "" || txtinvoiceno.Text == null || txtinvoiceno.Text == "0")
            { MessageBox.Show("Required Invoiceno...!"); flage = false; txtinvoiceno.Focus(); }
            else if (txtnewgarmentvalue.Text == "" || txtnewgarmentvalue.Text == null || txtnewgarmentvalue.Text == "0")
            { MessageBox.Show("Required New Garment Value"); flage = false; txtnewgarmentvalue.Focus(); }
            else if (TXTOLDGMTVALUE.Text == "" || TXTOLDGMTVALUE.Text == null || TXTOLDGMTVALUE.Text == "0")
            { MessageBox.Show("Required Old Garment Value"); flage = false; TXTOLDGMTVALUE.Focus(); }
            else if (txtreason.Text == "" || txtreason.Text == null)
            { MessageBox.Show("Required Reason..!"); flage = false; txtreason.Focus(); }
            return flage;
        }
        private void btnrequest_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            if (Validation_Request().Equals(true))
            {
                if (Convert.ToInt32(lblhitid.Text) > 0)
                {

                    dt = balacc.checkhitidexistornot("checkhitidexistornot", Convert.ToInt32(lblhitid.Text));
                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("SELECTED DROP ALREADY MENTION TO REQUEST CHANGE PRICE ");
                        lblhitid.Text = "0"; lblpoid.Text = "0";
                    }
                    else
                    {
                        try
                        {
                            balacc.insert_invoicehistryrequest("insert_invoicehistryrequest", Convert.ToInt32(txtinvoiceno.Text.Trim()), txtreason.Text.Trim().ToUpper(), Convert.ToDecimal(TXTOLDGMTVALUE.Text.Trim()), Convert.ToDecimal(txtnewgarmentvalue.Text.Trim().ToUpper()), Common.Username1, Convert.ToInt32(lblhitid.Text),Convert.ToInt32(lblpoid.Text));
                            MessageBox.Show("SELECTED DROP REQUIRED TO BE CHANGE GARMENT PRICE SUCCESSFULLY..!!... ");
                            lblhitid.Text = "0";
                            TXTOLDGMTVALUE.Text = "0";
                            txtnewgarmentvalue.Text = "0";
                            txtreason.Text = "";
                            lblpoid.Text = "0";
                        }
                        catch (Exception exp)
                        { MessageBox.Show(exp.Message); }
                    }
                }
                else
                {
                    MessageBox.Show("PLEASE SELECT DROP ");

                }
            }
        }

        private void Requestchangegmtvaluebyinvoice_Load(object sender, EventArgs e)
        {

        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvinvoicelist.Columns.Clear();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.accountinvoice_viewbyinvoiceno("accountinvoice_viewbyinvoiceno",Convert.ToInt32(txtinvoiceno.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                   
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
            }
        }

        private void gvinvoicelist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvinvoicelist.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                lblhitid.Text = (gvinvoicelist["hitid", e.RowIndex].Value.ToString());
                TXTOLDGMTVALUE.Text = (gvinvoicelist["garmentvalue", e.RowIndex].Value.ToString());
                lblpoid.Text = (gvinvoicelist["poid", e.RowIndex].Value.ToString());
                TXTOLDGMTVALUE.ReadOnly = true;
            }
        }
    }
}
