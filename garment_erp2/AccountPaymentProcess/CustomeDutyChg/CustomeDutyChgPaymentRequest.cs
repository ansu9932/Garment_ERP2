using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.CustomeDutyChg
{
    public partial class CustomeDutyChgPaymentRequest : Form
    {
        public CustomeDutyChgPaymentRequest()
        {
            InitializeComponent();
        }

        private void GvExpenses_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            //if (GvExpenses.IsCurrentCellDirty)
            //{
            //    GvExpenses.CommitEdit(DataGridViewDataErrorContexts.Commit);
            //}
        }

        private void CustomeDutyChgPaymentRequest_Load(object sender, EventArgs e)
        {
            BIND_BANKNAME(); GetCategoryDetailsby(); getpaymentrequestlist();
            txtCurrency.Text = "AED";
            //Getdutychargesrdytomakepayment();
            this.Enabled = true;

        }
        private void BIND_BANKNAME()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.ITEMWISEAVAILABELSTOCKLIST("GETBANKDETAILS");
            if (dt.Rows.Count > 0)
            {
                ddlbank.DataSource = dt;
                ddlbank.DisplayMember = "BANKNAME";
                ddlbank.ValueMember = "BANKID";

            }
        }
        private void GetCategoryDetailsby()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.EMTPaymentList("GetCategoryDetailsby");
            if (dt.Rows.Count > 0)
            {
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "Categoryname";
                comboBox1.ValueMember = "Acid";
            }
        }
        private void GetEMTUnPaidDetails()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.EMTPaymentList("GetEMTUnPaidDetails");
            if (dt.Rows.Count > 0)
            {
                gvPaymentVc.DataSource = dt;
                Common.gridcolor2(gvPaymentVc);
                gvPaymentVc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvPaymentVc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
        }
        private void GetPaymentNumber()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            TXT_TOTALCHARGES.Text = "0.00";
            dt = balacc.GetPaymentNumber1("GetPaymentNumber1",Common.factoryid);
          
            if (dt.Rows.Count > 0)
            {
                txtPaymentCode.Text = Common.pAYMENTCODE + '-' + Convert.ToInt32(dt.Rows[0][0].ToString());
                lblPiD.Text = Convert.ToString(dt.Rows[0][0].ToString());
                
            }
            else
            {
                txtPaymentCode.Text = Common.pAYMENTCODE + '-' + Convert.ToInt32(1);
                lblPiD.Text = "1";
               
            }
            txtFactoryname.Text = Common.Factoryname;

        }

        private void ddlbank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbank.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GETACCOUNTNAME(Convert.ToInt32(ddlbank.SelectedValue.ToString()));
            }
        }
        private void GETACCOUNTNAME(int p)
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.GETACCOUNTNOBYBANKID("GETACCOUNTNOBYBANKID", p);
            if (dt.Rows.Count > 0)
            {
                txtaccountno.Text = dt.Rows[0]["ACCOUNTNO"].ToString();
                txtaddress.Text = dt.Rows[0]["bankaddress"].ToString();
                txtbankpoboxno.Text = dt.Rows[0]["bankpoboxno"].ToString();

            }
        }

        private void btnClosedPayment_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            string _paymenttype = string.Empty;
            string _ChequeNo = string.Empty;
            string _CheqDate = string.Empty;

            if (txtNarration.Text != "")
            {


                if (rbtCash.Checked == true) { _paymenttype = rbtCash.Text.ToUpper(); }
                if (rbtCheque.Checked == true) { _paymenttype = rbtCheque.Text.ToUpper(); _CheqDate = dateTimePicker1.Text.Trim(); _ChequeNo = textBox1.Text.Trim(); }
                if (rbtTr.Checked == true) { _paymenttype = rbtTr.Text.ToUpper(); }
                if (rbtTT.Checked == true) { _paymenttype = rbtTT.Text.ToUpper(); }

                Int32 _Pid = 0;
                DataTable dt = new DataTable();
                dt = bal.InsertPaymentEMT("InsertPaymentCUSTOMEDUTY", txtPaymentCode.Text.Trim(), Common.factoryid, Convert.ToInt32(ddlbank.SelectedValue.ToString()), _paymenttype, DateTime.Now, txtCurrency.Text.Trim(), txtNarration.Text.Trim().ToUpper(), Common.UserID, _ChequeNo, _CheqDate, Convert.ToInt32(lblPiD.Text.Trim()));
                _Pid = Convert.ToInt32(dt.Rows[0][0].ToString());
                foreach (DataGridViewRow dradmin in gvPaymentVc.Rows)
                {

                    Int32 _PaymentID = Convert.ToInt32(dradmin.Cells["id"].Value);
                    bal.UpdateInAndOutPaymentProcess1("UpdateCustomeInvoiceDutyChg_TRUE_PId", Convert.ToInt32(_Pid), _PaymentID);
                }

                pnlPayment.Visible = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlPayment.Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //bal_add_accountinvoice bal = new bal_add_accountinvoice();
            //foreach (DataGridViewRow dradmin in GvExpenses.Rows)
            //{
            //    if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
            //    {
            //        Int32 _PaymentID = Convert.ToInt32(dradmin.Cells["ID"].Value);
            //        bal.UpdateInAndOutPaymentProcess1("UpdateCustomeInvoiceDutyChg_TRUE", Convert.ToInt32(comboBox1.SelectedValue.ToString()), _PaymentID);
            //    }
            //}
            //getpaymentrequestlist(); Getdutychargesrdytomakepayment();
        }
        private void Getdutychargesrdytomakepayment()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            this.Enabled = false;
            dt = balacc.EMTPaymentList("CustomeInvoiceDutyChgListbyPIDZeroFalse");
            if (dt.Rows.Count > 0)
            {
                this.Enabled = true;
                gvPaymentVc.DataSource = dt;
                Common.gridcolor2(gvPaymentVc);
                gvPaymentVc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvPaymentVc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }
        }
        private void getpaymentrequestlist()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            this.Enabled = false; gvPaymentVc.DataSource = dt;

            dt = balacc.EMTPaymentList("CustomeInvoiceDutyChgListbyPIDZeroFalse");
            if (dt.Rows.Count > 0)
            {
                this.Enabled = true;
                gvPaymentVc.DataSource = dt;
                Common.gridcolor2(gvPaymentVc);
                gvPaymentVc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvPaymentVc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (gvPaymentVc.Rows.Count > 0)
            {
                pnlPayment.Visible = true;
                txtFactoryname.Text = Common.Factoryname;
                txtPaymentCode.Text = Common.pAYMENTCODE;
                GetPaymentNumber();
                decimal _TTlCharges = decimal.Zero;
                foreach (DataGridViewRow dradmin in gvPaymentVc.Rows)
                {
                    _TTlCharges = _TTlCharges + Convert.ToDecimal(dradmin.Cells["TotalCharges"].Value);

                }
                TXT_TOTALCHARGES.Text = _TTlCharges.ToString();
            }
        }

        private void rbtCheque_CheckedChanged(object sender, EventArgs e)
        {
            pnlChequeDetails.Visible = false;
            if (rbtCheque.Checked == true)
            {
                pnlChequeDetails.Visible = true;
            }
        }

        private void rbtTr_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
