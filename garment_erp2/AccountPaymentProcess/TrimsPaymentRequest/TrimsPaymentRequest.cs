using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.TrimsPaymentRequest
{
    public partial class TrimsPaymentRequest : Form
    {
        public TrimsPaymentRequest()
        {
            InitializeComponent();
        }

        private void TrimsPaymentRequest_Load(object sender, EventArgs e)
        {
            GetTrimsSupplierPaymentRequestList();
            this.WindowState = FormWindowState.Maximized;

        }

        public void GetTrimsSupplierPaymentRequestbyLpono(string _Lpono)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable(); GvAdd.DataSource = dt;
            GvAdd.Columns.Clear();
            dt = balacc.GetTrismPaymentRequestListbylpono("GetTrismPaymentRequestListbylpono",_Lpono);
            if (dt.Rows.Count > 0)
            {
                pnlAdd.Visible = true;
                GvAdd.DataSource = dt;
                Common.gridcolor2(GvAdd);
                GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                _txtDays.Text = dt.Rows[0]["Day1"].ToString();
                _txtpayment_terms_condition.Text = dt.Rows[0]["Payment_Terms_Condition"].ToString();
                _txtPIReference.Text = dt.Rows[0]["PI NO"].ToString();
                _TXTPAYMENTREQUESTDATE.Text = dt.Rows[0]["PaymentReq.Dt"].ToString();
                _txtTotalAmt.Text = dt.Rows[0]["TTL AMT"].ToString();
                _TxtUsername.Text = dt.Rows[0]["USERNAME"].ToString();

                GvAdd.Columns["Payment_Terms_Condition"].Visible = false;
                GvAdd.Columns["Day1"].Visible = false;
                GvAdd.Columns["PI NO"].Visible = false;
                GvAdd.Columns["TTL AMT"].Visible = false;
                GvAdd.Columns["username"].Visible = false;
                GvAdd.Columns["Per"].Visible = false;
                GvAdd.Columns["PaymentReq.Dt"].Visible = false;


            }
        }

        public void GetTrimsSupplierPaymentRequestList()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable(); gvExpence.DataSource = dt;
            gvExpence.Columns.Clear();
            dt = balacc.GetTrimsSupplierPaymentRequestList("GetTrimsSupplierPaymentRequestList");
            if (dt.Rows.Count > 0)
            {
                gvExpence.DataSource = dt;
                Common.gridcolor2(gvExpence);
                gvExpence.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvExpence.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvExpence.Columns.Add(btn);
                btn.HeaderText = "ClickMe";
                btn.Text = "Click Me";
                btn.Name = "btnView1";
                btn.Width = 220;
                btn.UseColumnTextForButtonValue = true;
            }
        }

        private void gvExpence_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvExpence.Columns["btnView1"].Index && e.RowIndex >= 0)
            {

                lblSupplierName.Text = Convert.ToString(gvExpence["Supplier Name", e.RowIndex].Value.ToString());

                GetTrimsSupplierPaymentRequestbyLpono(Convert.ToString(gvExpence["Lpo No", e.RowIndex].Value.ToString()));


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlAdd.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {

        }
    }
}
