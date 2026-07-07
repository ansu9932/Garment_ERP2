using garment_erp2.App_Code.BAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess
{
    public partial class AdvancePayment_TrimsSection : Form
    {
        public AdvancePayment_TrimsSection()
        {
            InitializeComponent();
        }

        private void btnClosed_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnRdyToMakePayment_Click(object sender, EventArgs e)
        {
            
            Int32 _ID = 0;
            BAL_ADD_PAYMENTPROCESS bal = new BAL_ADD_PAYMENTPROCESS();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.GetPaymentDetails_Trimsbylpono("PendingPayment_AdvanceList");
            if (dt.Rows.Count > 0)
            {


                foreach (DataGridViewRow dr1 in gvPendingAdvancePayment.Rows)
                {
                    if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                    {

                        _ID = Convert.ToInt32(dr1.Cells["ID"].Value.ToString());
                        bal.UpdateAdvancePaymentRequestbyLpoNO("UpdateRdyToMakePayment_Advance", _ID);

                    }
                }
                AccountPaymentProcess.TrimsPaymentModual p = new TrimsPaymentModual();
                if (rbtAdvance.Checked == true) { p._paymentmode = rbtAdvance.Text.ToUpper(); }
                if (rbtFullpayment.Checked == true) { p._paymentmode = rbtFullpayment.Text.ToUpper(); }
                p.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("NO PENDING PAYMENT LIST ");
            }
        }

        private void gvTrimsOrder_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvPendingAdvancePayment.IsCurrentCellDirty)
            {
                gvPendingAdvancePayment.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void AdvancePayment_TrimsSection_Load(object sender, EventArgs e)
        {

        }

        private void rbtAdvance_CheckedChanged(object sender, EventArgs e)
        {
            BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
            System.Data.DataTable dt = new System.Data.DataTable();
            gvPendingAdvancePayment.DataSource = dt;
            dt = bal.GetPaymentDetails_Trimsbylpono("PendingPayment_AdvanceList");
            gvPendingAdvancePayment.DataSource = dt;
            Common.gridcolor2(gvPendingAdvancePayment);
        }

        private void rbtFullpayment_CheckedChanged(object sender, EventArgs e)
        {
            BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
            System.Data.DataTable dt = new System.Data.DataTable();
            gvPendingAdvancePayment.DataSource = dt;
            dt = bal.GetPaymentDetails_Trimsbylpono("PendingPayment_AdvanceList");
            gvPendingAdvancePayment.DataSource = dt;
            Common.gridcolor2(gvPendingAdvancePayment);
        }
    }
}
