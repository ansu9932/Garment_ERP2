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
    public partial class PaymentConfirmation : Form
    {
        public PaymentConfirmation()
        {
            InitializeComponent();
        }

        private void PnlCMCharges_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PaymentConfirmation_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            GVSummary.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable(); GVSummary.DataSource = dt;
            dt = balacc.getCMPoListbyConfirmationbypono_uNPAID1("getCMPoListbyConfirmationbypono_uNPAID1");

            if (dt.Rows.Count > 0)
            {
                GVSummary.DataSource = dt;
                Common.gridcolor2(GVSummary);

                DataGridViewButtonColumn btnconvert1 = new DataGridViewButtonColumn();

                GVSummary.Columns.Add(btnconvert1);
                btnconvert1.HeaderText = "Confirmation";
                btnconvert1.Text = "Confirmation";
                btnconvert1.Name = "btnshowdetails1111";
                btnconvert1.UseColumnTextForButtonValue = true;

            }
        }

        private void GVSummary_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == GVSummary.Columns["btnshowdetails1111"].Index && e.RowIndex >= 0)
            {
                Int32 _id = 0;
                _id = Convert.ToInt32(GVSummary["id", e.RowIndex].Value.ToString());

                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                balacc.UpdateConfirmationCMPaymentbyid("UpdateConfirmationCMPaymentbyid", Convert.ToInt32(_id));


                GVSummary.Columns.Clear();
                balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable(); GVSummary.DataSource = dt;
                dt = balacc.getCMPoListbyConfirmationbypono_uNPAID1("getCMPoListbyConfirmationbypono_uNPAID1");

                if (dt.Rows.Count > 0)
                {
                    GVSummary.DataSource = dt;
                    Common.gridcolor2(GVSummary);

                    DataGridViewButtonColumn btnconvert1 = new DataGridViewButtonColumn();

                    GVSummary.Columns.Add(btnconvert1);
                    btnconvert1.HeaderText = "Confirmation";
                    btnconvert1.Text = "Confirmation";
                    btnconvert1.Name = "btnshowdetails1111";
                    btnconvert1.UseColumnTextForButtonValue = true;

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            AccountPaymentProcess.CMPAYMENT.CMPAYMENTREPORT a = new AccountPaymentProcess.CMPAYMENT.CMPAYMENTREPORT();
            a.Show();
            this.Close();
        }
    }
}
