using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.TicketBookingPaymentProcess
{
    public partial class AgentBaseInvoiceList : Form
    {
        public AgentBaseInvoiceList()
        {
            InitializeComponent();
        }

        private void AgentBaseInvoiceList_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            Pendingtobepayemnt();
            Awaitingtobepayemnt();
        }
        public void Pendingtobepayemnt()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvPendingInvoice.Columns.Clear();
            dt = bal.BindDropBoxTicketInvoiceList("Pendingtobepayemnt");
            if (dt.Rows.Count > 0)
            {
                gvPendingInvoice.DataSource = dt; 
                Common.gridcolor2(gvPendingInvoice);
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvPendingInvoice.Columns.Add(btn1);
                btn1.HeaderText = "Add";
                btn1.Text = "RequestedToPayment";
                btn1.Name = "btnPending";
                btn1.UseColumnTextForButtonValue = true;
                gvPendingInvoice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvPendingInvoice.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
        }
        public void Awaitingtobepayemnt()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvAwaitingInvoiceno.Columns.Clear();
            dt = bal.BindDropBoxTicketInvoiceList("Awaitingtobepayemnt");
            if (dt.Rows.Count > 0)
            {
                gvAwaitingInvoiceno.DataSource = dt;
                Common.gridcolor2(gvAwaitingInvoiceno);
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvAwaitingInvoiceno.Columns.Add(btn1);
                btn1.HeaderText = "RollBack";
                btn1.Text = "RollBack";
                btn1.Name = "btnAwaiting";
                btn1.UseColumnTextForButtonValue = true;

                gvAwaitingInvoiceno.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvAwaitingInvoiceno.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {

            AccountPaymentProcess.TicketBookingPaymentProcess.TicketBookingProcess a = new AccountPaymentProcess.TicketBookingPaymentProcess.TicketBookingProcess();
            this.Close();
            a.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvPendingInvoice_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvPendingInvoice.Columns["btnPending"].Index && e.RowIndex >= 0)
            {
                string _invoiceno = string.Empty;
                _invoiceno = Convert.ToString(gvPendingInvoice["invoiceno", e.RowIndex].Value.ToString());
                string _AGENTNAME = string.Empty;
                _AGENTNAME = Convert.ToString(gvPendingInvoice["AGENTNAME", e.RowIndex].Value.ToString());

                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                bal.UpdatePaymentRequestedbyAGENTNAME("UpdatePaymentRequestedbyAGENTNAME_true", _invoiceno, _AGENTNAME);
                Pendingtobepayemnt();
                Awaitingtobepayemnt();
            }
        }

        private void gvAwaitingInvoiceno_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvAwaitingInvoiceno.Columns["btnAwaiting"].Index && e.RowIndex >= 0)
            {
                string _invoiceno = string.Empty;
                _invoiceno = Convert.ToString(gvAwaitingInvoiceno["invoiceno", e.RowIndex].Value.ToString());
                string _AGENTNAME = string.Empty;
                _AGENTNAME = Convert.ToString(gvAwaitingInvoiceno["AGENTNAME", e.RowIndex].Value.ToString());

                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                bal.UpdatePaymentRequestedbyAGENTNAME("UpdatePaymentRequestedbyAGENTNAME_false", _invoiceno, _AGENTNAME);
                Pendingtobepayemnt();
                Awaitingtobepayemnt();
            }
        }
    }
}
