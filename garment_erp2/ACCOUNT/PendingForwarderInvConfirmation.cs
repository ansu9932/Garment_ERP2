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
    public partial class PendingForwarderInvConfirmation : Form
    {
        public PendingForwarderInvConfirmation()
        {
            InitializeComponent();
        }

        private void btnClosed_Click(object sender, EventArgs e)
        {
            pnlview.Visible = false;
        }

        private void PendingForwarderInvConfirmation_Load(object sender, EventArgs e)
        {
            PendingForwarderInvoiceConfirmation();

        }
        private void PendingForwarderInvoiceConfirmation()
        {
            gvView.Columns.Clear();
               bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetCustomeDutyCHGListZero("PendingForwarderInvoiceConfirmation");
            gvView.DataSource = dt;
            Common.gridcolor2(gvView);
            gvView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            gvView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvView.Columns.Add(btn);
            btn.HeaderText = "Forwarder";
            btn.Text = "Confirmation";
            btn.Name = "btnview";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;

        }

        private void gvView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvView.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                txtCustomeInvNo.Text = (gvView["CustomeInvoiceNo", e.RowIndex].Value.ToString());
                txtTotalChag.Text = (gvView["TotalCharges", e.RowIndex].Value.ToString());
                pnlview.Visible = true;
            }
        }
        public bool Validation()
        {
            bool Flage = true;
            if (txtForwarderInvNO.Text == "")
            {
                MessageBox.Show("PLEASE ENTER Forwarder Invoice No ..!");
                txtForwarderInvNO.Focus(); Flage = false;
            }
            if (txtForwarderName.Text == "")
            {
                MessageBox.Show("PLEASE ENTER txtForwarderName..!");
                txtForwarderName.Focus(); Flage = false;
            }
            if (txtVat.Text == "")
            {
                MessageBox.Show("PLEASE ENTER Vat..!");
                txtVat.Focus(); Flage = false;
            }
            //if (Convert.ToInt32(txtVat.Text) <= 0)
            //{
            //    MessageBox.Show("Vat Must Be Required.?");
            //    txtVat.Focus(); Flage = false;
            //}
            if (txtForwarderInvNO.Text != "")
            {
                //CheckFwInvoiceExistOrNot
                DataTable dt = new DataTable();
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                dt = bal.CheckFwInvoiceExistOrNot("CheckFwInvoiceExistOrNot", txtForwarderInvNO.Text.Trim());
                if(dt.Rows.Count > 0)
                {
                    MessageBox.Show("Forwarder Invoice No Already Exist..!");
                    txtForwarderInvNO.Focus(); Flage = false;
                }

            }
            return Flage;
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            if (Validation().Equals(true))
            {
                if (Convert.ToInt32(txtPer.Text.Trim()) <= 3)
                {
                    bal.UPdateForwarderDetailsbyCustomeInvoice("UPdateForwarderDetailsbyCustomeInvoice", Convert.ToDecimal(txtVat.Text.Trim()), txtForwarderInvNO.Text.Trim().ToUpper(), txtForwarderName.Text.Trim().ToUpper(), Convert.ToInt32(txtCustomeInvNo.Text.Trim()), Convert.ToDateTime(txtForwarderConfDate.Text.Trim()));
                    pnlview.Visible = false;
                    PendingForwarderInvoiceConfirmation();
                }
                else
                {
                    MessageBox.Show("Dear " + Common.Username1 + " Not Allowed Vat More Than 3 % To Comare Duty Charges...???");
                    pnlview.Visible = true;
                }
            }
            
        }

        private void txtVat_TextChanged(object sender, EventArgs e)
        {
            decimal _discount = decimal.Zero;
            if (txtVat.Text != "")
            {
                _discount = Convert.ToDecimal(txtVat.Text) / Convert.ToDecimal(txtTotalChag.Text);
                _discount = _discount * 100;
                _discount = decimal.Round(_discount, 0);
                txtPer.Text = _discount.ToString();

            }
        }

        private void gvView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void txtForwarderInvNO_Leave(object sender, EventArgs e)
        {
           
        }
    }
}
