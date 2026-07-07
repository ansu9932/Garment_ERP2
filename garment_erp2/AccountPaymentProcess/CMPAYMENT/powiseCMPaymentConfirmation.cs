using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.CMPAYMENT
{
    public partial class powiseCMPaymentConfirmation : Form
    {
        public powiseCMPaymentConfirmation()
        {
            InitializeComponent();
        }

        private void GVSummary_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GVSummary.IsCurrentCellDirty)
            {
                GVSummary.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void _txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            GVSummary.Columns.Clear();
            dt = balacc.getcmvaluebypono_Paymentprocedure("getcmvaluebypono_Paymentprocedure", _txtpono.Text.Trim());

            if (dt.Rows.Count > 0)
            {
                GVSummary.DataSource = dt;
                Common.gridcolor2(GVSummary);


                DataGridViewButtonColumn btnconvert1 = new DataGridViewButtonColumn();

                GVSummary.Columns.Add(btnconvert1);
                btnconvert1.HeaderText = "RdyToMakePaymentRequest";
                btnconvert1.Text = "RdyToMakePaymentRequest";
                btnconvert1.Name = "btnshowdetails1111";
                btnconvert1.UseColumnTextForButtonValue = true;
            }


            balacc = new bal_add_accountinvoice();
            dt = new DataTable();
            dt = balacc.getcmvaluebypono_Paymentprocedure("getCMPoListbyConfirmationbypono", _txtpono.Text.Trim());

            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor2(dataGridView1);

            }
        }

        private void powiseCMPaymentConfirmation_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void GVSummary_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == GVSummary.Columns["btnshowdetails1111"].Index && e.RowIndex >= 0)
            {
                Int32 _id = 0;
                _id = Convert.ToInt32(GVSummary["styleorderitemid", e.RowIndex].Value.ToString());

                Int32 _poid = 0;
                _poid = Convert.ToInt32(GVSummary["poid", e.RowIndex].Value.ToString());

                Int32 _POQTY = 0;
                _POQTY = Convert.ToInt32(GVSummary["POQTY", e.RowIndex].Value.ToString());

                Int32 _CUTQTY = 0;
                _CUTQTY = Convert.ToInt32(GVSummary["CUTQTY", e.RowIndex].Value.ToString());

                Int32 _SHIPQTY = 0;
                _SHIPQTY = Convert.ToInt32(GVSummary["SHIPQTY", e.RowIndex].Value.ToString());

                Int32 _BAL = 0;
                _BAL = Convert.ToInt32(GVSummary["BAL", e.RowIndex].Value.ToString());

                decimal _cmvalue = decimal.Zero;
                _cmvalue = Convert.ToDecimal(GVSummary["CM VALUE", e.RowIndex].Value.ToString());

                string _curreny = string.Empty;
                _curreny = Convert.ToString(GVSummary["CURRENCYNAME", e.RowIndex].Value.ToString());

                lblcurrencyname.Text = _curreny.ToString();
                lblcurr.Text = _curreny.ToString();
                _txtcmvalue.Text = _cmvalue.ToString();
                _txtpoqty.Text = _POQTY.ToString();
                _txtcutqty.Text = _CUTQTY.ToString();
                _txtshipqty.Text = _SHIPQTY.ToString();
                _txtbalqty.Text = _BAL.ToString();
                lblpoid.Text = _poid.ToString();
                lblstyleorderitemid.Text = _id.ToString();
                PnlCMCharges.Visible = true; PnlCMCharges.BringToFront();
                txtcmqty.Text = _CUTQTY.ToString();


                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.CheckWhetherpoidexistorno("CheckWhetherpoidexistorno",_poid);

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("PAYEMNT ALREADY EXIST..!");
                    PnlCMCharges.Visible = false; PnlCMCharges.SendToBack();

                }

            }

        }

        private void txtcmqty_TextChanged(object sender, EventArgs e)
        {
            if (txtcmqty.Text != "")
            {
                _txtTotalCM.Text = Convert.ToString(Convert.ToDecimal(txtcmqty.Text) * Convert.ToDecimal(_txtcmvalue.Text));

            }
        }

        private void txtcmqty_Leave(object sender, EventArgs e)
        {
            if (Convert.ToInt32(txtcmqty.Text) > (Convert.ToInt32(_txtcutqty.Text)))
            {
                MessageBox.Show("NOT ALLOWED TO MENTION MORE THEN CUT QTY ...!");
                txtcmqty.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            balacc.Insert_CM_PaymentProcedure("Insert_CM_PaymentProcedure", Convert.ToInt32(lblpoid.Text.Trim())
                , Convert.ToInt32(lblstyleorderitemid.Text), Convert.ToInt32(txtcmqty.Text.Trim()), Common.UserID, Common.factoryid, 0, DateTime.Now, Common.username);

            PnlCMCharges.Visible = false;
            PnlCMCharges.SendToBack();

            balacc = new bal_add_accountinvoice();
            dt = new DataTable();
            dt = balacc.getcmvaluebypono_Paymentprocedure("getCMPoListbyConfirmationbypono", _txtpono.Text.Trim());

            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor2(dataGridView1);

            }
        }

        private void btnaddqtycolorwise_Click(object sender, EventArgs e)
        {
            PnlCMCharges.Visible = false;
        }
    }
}
