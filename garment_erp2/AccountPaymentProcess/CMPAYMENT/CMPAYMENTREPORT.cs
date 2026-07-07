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
    public partial class CMPAYMENTREPORT : Form
    {
        public CMPAYMENTREPORT()
        {
            InitializeComponent();
        }

        private void _txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {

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
                dt = bal.InsertPaymentcm("InsertPaymentCM", txtPaymentCode.Text.Trim(), Common.factoryid, Convert.ToInt32(ddlbank.SelectedValue.ToString()), _paymenttype, DateTime.Now, txtCurrency.Text.Trim(), txtNarration.Text.Trim().ToUpper(), Common.UserID, _ChequeNo, _CheqDate, Convert.ToInt32(lblPiD.Text.Trim()),Convert.ToDecimal(_txtfinalcharges.Text.Trim()));
                _Pid = Convert.ToInt32(dt.Rows[0][0].ToString());
                foreach (DataGridViewRow dradmin in gvExpence.Rows)
                {
                    Int32 _Pymd = Convert.ToInt32(dradmin.Cells["id"].Value);
                    bal.Update_PaymentUnderProcess_PettyCashe("Update_PaymentUnderProcess_cM", Convert.ToInt32(_Pymd), _Pid);
                }




                DataTable dtprint = new DataTable();
                dtprint = bal.GetCMValuePrintbyPiD("GetCMValuePrintbyPiD", _Pid);
                rptViewer rpt = new rptViewer();
                rpt.View_Report_Paymentmode("Payment_CM_Charges", "", dtprint, "L");
                rpt.Show();



                gvExpence.Columns.Clear();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                dt = new DataTable(); gvExpence.DataSource = dt;
                dt = balacc.getCMPoListbyConfirmationbypono_uNPAID1("getCMPoListbyConfirmationbypono_uNPAID11");

                DataTable dtSUM = new DataTable();
                dtSUM = balacc.getCMPoListbyConfirmationbypono_uNPAID1("getCMPoListbyConfirmationbypono_uNPAID11_SUM");


                if (dt.Rows.Count > 0)
                {
                    gvExpence.DataSource = dt;
                    Common.gridcolor2(gvExpence);

                    txtCurrency.Text = dtSUM.Rows[0][1].ToString();
                    TXT_TOTALCHARGES.Text = dtSUM.Rows[0][0].ToString();

                    DataGridViewButtonColumn btnconvert1 = new DataGridViewButtonColumn();

                    gvExpence.Columns.Add(btnconvert1);
                    btnconvert1.HeaderText = "Confirmation";
                    btnconvert1.Text = "Confirmation";
                    btnconvert1.Name = "btnshowdetails1111";
                    btnconvert1.UseColumnTextForButtonValue = true;

                }

                BIND_BANKNAME(); GetPaymentNumber();

            }
            else
            {
                MessageBox.Show("pLEASE Check Total Charges ...!");
            }
        }

        private void CMPAYMENTREPORT_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            gvExpence.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable(); gvExpence.DataSource = dt;
            dt = balacc.getCMPoListbyConfirmationbypono_uNPAID1("getCMPoListbyConfirmationbypono_uNPAID11");

            DataTable dtSUM = new DataTable();
            dtSUM = balacc.getCMPoListbyConfirmationbypono_uNPAID1("getCMPoListbyConfirmationbypono_uNPAID11_SUM");


            if (dt.Rows.Count > 0)
            {
                gvExpence.DataSource = dt;
                Common.gridcolor2(gvExpence);

                txtCurrency.Text = dtSUM.Rows[0][1].ToString();
                TXT_TOTALCHARGES.Text = dtSUM.Rows[0][0].ToString();

                _txtfinalcharges.Text = Convert.ToString(TXT_TOTALCHARGES.Text.Trim());

                DataGridViewButtonColumn btnconvert1 = new DataGridViewButtonColumn();

                gvExpence.Columns.Add(btnconvert1);
                btnconvert1.HeaderText = "Confirmation";
                btnconvert1.Text = "Confirmation";
                btnconvert1.Name = "btnshowdetails1111";
                btnconvert1.UseColumnTextForButtonValue = true;

            }

            BIND_BANKNAME(); GetPaymentNumber();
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
            if (rbtCash.Checked == true)
            {
                _Paymenttype = rbtCash.Text.ToUpper();
            }
            else if (rbtCheque.Checked == true)
            {
                _Paymenttype = rbtCheque.Text.ToUpper();
            }

            else if (rbtTr.Checked == true)
            {
                _Paymenttype = rbtTr.Text.ToUpper();
            }

            else if (rbtTT.Checked == true)
            {
                _Paymenttype = rbtTT.Text.ToUpper();
            }

        }

        private void gvExpence_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == gvExpence.Columns["btnshowdetails1111"].Index && e.RowIndex >= 0)
            {
                Int32 _id = 0;
                _id = Convert.ToInt32(gvExpence["id", e.RowIndex].Value.ToString());

                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                balacc.UpdateConfirmationCMPaymentbyid("UpdateConfirmationCMPaymentbyid_false", Convert.ToInt32(_id));


                gvExpence.Columns.Clear();
                balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable(); gvExpence.DataSource = dt;
                dt = balacc.getCMPoListbyConfirmationbypono_uNPAID1("getCMPoListbyConfirmationbypono_uNPAID11");

                if (dt.Rows.Count > 0)
                {
                    gvExpence.DataSource = dt;
                    Common.gridcolor2(gvExpence);

                    DataGridViewButtonColumn btnconvert1 = new DataGridViewButtonColumn();

                    gvExpence.Columns.Add(btnconvert1);
                    btnconvert1.HeaderText = "Confirmation";
                    btnconvert1.Text = "Confirmation";
                    btnconvert1.Name = "btnshowdetails1111";
                    btnconvert1.UseColumnTextForButtonValue = true;

                }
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
        private void ddlbank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbank.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GETACCOUNTNAME(Convert.ToInt32(ddlbank.SelectedValue.ToString()));
            }
        }
    }
}
