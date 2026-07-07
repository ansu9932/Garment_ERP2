using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code.BAL;
using garment_erp2.App_Code.BO;

namespace garment_erp2.AccountPaymentProcess
{
    public partial class TrimsPaymentModual : Form
    {
        public string _paymentmode = string.Empty;
        public TrimsPaymentModual()
        {
            InitializeComponent();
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
        private void TrimsPaymentModual_Load(object sender, EventArgs e)
        {
            //Load ::
            BIND_BANKNAME();
            lblpaymentType.Text = _paymentmode.ToUpper();
            GetLpoDetails();
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void GetLpoDetails()
        {
            BAL_ADD_PAYMENTPROCESS balpay = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
            DataTable dt = new DataTable();
            DataTable dtSum = new DataTable();
            gvRdyToMakePayment.DataSource = dt;

            dt = balpay.GetPaymentDetails_Trimsbylpono("PendingPayment_AdvanceList_RDYTOMAKEPAYMENT");
            dtSum = balpay.GetPaymentDetails_Trimsbylpono("PendingPayment_AdvanceList_RDYTOMAKEPAYMENT_sum");
            if (dt.Rows.Count > 0)
            {
                gvRdyToMakePayment.DataSource = dt; Common.gridcolor2(gvRdyToMakePayment);
                gvRdyToMakePayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvRdyToMakePayment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                if (Convert.ToDecimal(dtSum.Rows[0][0].ToString()) > 0)
                {
                    txtRequestedAmt.Text = dtSum.Rows[0][0].ToString();
                    LBLCURRENCYNAME.Text = dtSum.Rows[0][1].ToString();

                    ddlcurrencyname.Text = dtSum.Rows[0][1].ToString();
                    txtpaidamt.Text = dtSum.Rows[0][0].ToString();
                    lblpaidcurrency.Text = dtSum.Rows[0][1].ToString();
                }

            }



        }

        private void gvTrimsOrder_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtpercentage_TextChanged(object sender, EventArgs e)
        {

        }

        private void ddlcurrencyname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


        }

        private void txtpaidamt_paid_TextChanged(object sender, EventArgs e)
        {
        }

        private void gvTrimsOrder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtconversion_TextChanged(object sender, EventArgs e)
        {
            RS_N2W1 rs = new RS_N2W1();
            txtpaidamt.Text = Convert.ToString(Convert.ToDecimal(txtconversion.Text.Trim()) * Convert.ToDecimal(txtRequestedAmt.Text.Trim()));
            if (lblpaidcurrency.Text.Trim().ToUpper() == "AED")
            {
                txtAmountInword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txtpaidamt.Text.Trim())).ToUpper();
            }
            else if (lblpaidcurrency.Text.Trim().ToUpper() == "GBP")
            {
                txtAmountInword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(txtpaidamt.Text.Trim())).ToUpper();
            }
            else if (lblpaidcurrency.Text.Trim().ToUpper() == "USD")
            {
                txtAmountInword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(txtpaidamt.Text.Trim())).ToUpper();
            }

        }

        private void ddlcurrencyname_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            RS_N2W1 rs = new RS_N2W1();
            txtpaidamt.Text = Convert.ToString(Convert.ToDecimal(txtconversion.Text.Trim()) * Convert.ToDecimal(txtRequestedAmt.Text.Trim()));
            lblpaidcurrency.Text = ddlcurrencyname.Text;
            if (lblpaidcurrency.Text.Trim().ToUpper() == "AED")
            {
                txtAmountInword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txtpaidamt.Text.Trim())).ToUpper();
            }
            else if (lblpaidcurrency.Text.Trim().ToUpper() == "GBP")
            {
                txtAmountInword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(txtpaidamt.Text.Trim())).ToUpper();
            }
            else if (lblpaidcurrency.Text.Trim().ToUpper() == "USD")
            {
                txtAmountInword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(txtpaidamt.Text.Trim())).ToUpper();
            }
        }

        private void gvRdyToMakePayment_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnSaveClosed_Click(object sender, EventArgs e)
        {
            RS_N2W1 rs = new global::RS_N2W1();

            BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
            BO_ADD_PAYMENTPROCESS obj = new App_Code.BO.BO_ADD_PAYMENTPROCESS();
            obj.Chequeno = txtChequeNo.Text.Trim().ToUpper();
            obj.Chequedate = Convert.ToDateTime(dtpChequeDate.Text.Trim());
            obj.Totalpaidamt = Convert.ToDecimal(txtRequestedAmt.Text.Trim());
            obj.Actualpaidamt = Convert.ToDecimal(txtpaidamt.Text.Trim());
            obj.Currencyname = lblpaidcurrency.Text.Trim();
            obj.Bankid = Convert.ToInt32(ddlbank.SelectedValue.ToString());
            obj.Remark = txtnarration.Text.Trim().ToUpper();
            obj.Tallyno = txtTallyNo.Text.Trim().ToUpper();
            obj.Regid = Common.UserID;
            obj.Conversion = Convert.ToDecimal(txtconversion.Text.Trim());
            
            if (lblpaidcurrency.Text.Trim().ToUpper() == "AED")
            {
                txtAmountInword.Text = rs.changeCurrencyToWords(Convert.ToDouble(obj.Actualpaidamt)).ToUpper();
            }
            else if (lblpaidcurrency.Text.Trim().ToUpper() == "GBP")
            {
                txtAmountInword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(obj.Actualpaidamt)).ToUpper();
            }
            else if (lblpaidcurrency.Text.Trim().ToUpper() == "USD")
            {
                txtAmountInword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(obj.Actualpaidamt)).ToUpper();
            }
            obj.Amtinword = txtAmountInword.Text.Trim().ToUpper();

            try
            {
                bal.InsertPaymentProcess("InsertPaymentProcess", obj);
                DataTable dt = new DataTable();
                dt = bal.GetPaymentDetails_Trimsbylpono("GetpaymentIdbylatest");
                Int32 _payemntId = 0;
                _payemntId = Convert.ToInt32(dt.Rows[0][0].ToString());

                foreach (DataGridViewRow dr1 in gvRdyToMakePayment.Rows)
                {
                    bal.UpdatePayment_Advance("UpdatePayment_Advance", Convert.ToInt32(dr1.Cells["ID"].Value.ToString()), _payemntId);
                }
                GetLpoDetails();
                MessageBox.Show("Data Updated Sucessfully...!");
                AccountPaymentProcess.AdvancePayment_TrimsSection a = new AccountPaymentProcess.AdvancePayment_TrimsSection();
                a.Show(); this.Close();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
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