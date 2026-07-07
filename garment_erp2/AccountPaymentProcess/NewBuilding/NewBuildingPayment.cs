using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.NewBuilding
{
    public partial class NewBuildingPayment : Form
    {
        public NewBuildingPayment()
        {
            InitializeComponent();
        }

        private void NewBuildingPayment_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            RequestGrid();
            BIND_BANKNAME();
            GetPaymentNumber();
        }
        private void GetPaymentNumber()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GetPaymentNumber1("GetPaymentNumber1", Common.factoryid);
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
            DataTable dtSum = new DataTable();
            string _Paymenttype = string.Empty;
            _Paymenttype = "CHEQUE";
            BAL_Add_machinery balm = new BAL_Add_machinery();
            dtSum = balm.GetNewBuldingProcedureList("GetrequestLIstbyid11");

            //dtSum = balacc.GetPettyCashPaymentRequest_True1("GetPettyCashPaymentRequest_True_Sum", _Paymenttype, Convert.ToInt32(dradmin.Cells["PAYMENTID"].Value.ToString()));
            if (dtSum.Rows.Count > 0)
            {
                TXT_TOTALCHARGES.Text = Convert.ToString(Convert.ToDecimal(TXT_TOTALCHARGES.Text.Trim()) + Convert.ToDecimal(dtSum.Rows[0][0].ToString()));

            }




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
        public void RequestGrid()
        {
            DataTable dt = new DataTable();
            BAL_Add_machinery bal = new BAL_Add_machinery(); gvPaymentVC.DataSource = dt;

            dt = bal.GetNewBuldingProcedureList("GetrequestLIstbyid1");
            if (dt.Rows.Count > 0)
            {
                gvPaymentVC.DataSource = dt;
                Common.gridcolor2(gvPaymentVC);
                gvPaymentVC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }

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
            if (Convert.ToDecimal(TXT_TOTALCHARGES.Text.Trim()) > 0)
            {
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                string _paymenttype = string.Empty;
                string _ChequeNo = string.Empty;
                string _CheqDate = string.Empty;

                if (rbtCash.Checked == true) { _paymenttype = rbtCash.Text.ToUpper(); }
                if (rbtCheque.Checked == true) { _paymenttype = rbtCheque.Text.ToUpper(); _CheqDate = dateTimePicker1.Text.Trim(); _ChequeNo = textBox1.Text.Trim(); }
                if (rbtTr.Checked == true) { _paymenttype = rbtTr.Text.ToUpper(); }
                if (rbtTT.Checked == true) { _paymenttype = rbtTT.Text.ToUpper(); }

                Int32 _Pid = 0;
                DataTable dt = new DataTable();
                dt = bal.InsertPaymentEMT("InsertPaymentNEWBUILDNG", txtPaymentCode.Text.Trim(), Common.factoryid, Convert.ToInt32(ddlbank.SelectedValue.ToString()), _paymenttype, DateTime.Now, txtCurrency.Text.Trim(), txtNarration.Text.Trim().ToUpper(), Common.UserID, _ChequeNo, _CheqDate, Convert.ToInt32(lblPiD.Text.Trim()));
                _Pid = Convert.ToInt32(dt.Rows[0][0].ToString());


                foreach (DataGridViewRow dradmin in gvPaymentVC.Rows)
                {
                    if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                    {
                        lblPettycashID.Text = dradmin.Cells["PaymentID"].Value.ToString();
                        Int32 _Pymd = Convert.ToInt32(lblPettycashID.Text.Trim());
                        bal.Update_PaymentUnderProcess_PettyCashe("Update_PaymentUnderProcess_NEWBUILDING", Convert.ToInt32(lblPettycashID.Text.Trim()), _Pid);
                    }
                }

                RequestGrid();
                
                DataTable dtprint = new DataTable();
                dtprint = bal.GetPaidListByPID1("GetPaidListByPID_NEW_BUILDING_CHARGES", _Pid);

                rptViewer rpt = new rptViewer();
                rpt.View_Report_Paymentmode("Payment_New_Building", "", dtprint, "L");
                rpt.Show();
                pnlPayment.Visible = false;
            }
            else
            {
                MessageBox.Show("pLEASE Check Total Charges ...!");
            }
        }
    }
}
