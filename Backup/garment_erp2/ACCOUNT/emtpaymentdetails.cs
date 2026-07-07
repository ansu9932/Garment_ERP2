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
    public partial class emtpaymentdetails : Form
    {
        public string _emtinvoiceno = string.Empty;
        public emtpaymentdetails()
        {
            InitializeComponent();
        }

        private bool Validation_Payment()
        {
            bool flag = false;

            try
            {

                if (txtaccountno.Text.ToString().Trim() == "" || txtaccountno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required AccountNo!"); txtaccountno.Focus();
                }
                else if (TXTBANKACCOUNTNO.Text.ToString().Trim() == "" || TXTBANKACCOUNTNO.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required B/AccountNo!"); TXTBANKACCOUNTNO.Focus();
                }
                else if (txtremark.Text.ToString().Trim() == "" || txtremark.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Remark!"); txtremark.Focus();
                }
                else if (txttalyno.Text.ToString().Trim() == "" || txttalyno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required TallyNo!"); txttalyno.Focus();
                }
                else if (rbtCheque.Checked == true)
                {
                    if (txtcheque.Text.ToString().Trim() == "" || txtcheque.Text.ToString().Trim() == null)
                    {
                        MessageBox.Show("Required Cheque!"); txtcheque.Focus();
                    }
                }
                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();

            if (Validation_Payment().Equals(true))
            {
                objmaster.Accountno = txtaccountno.Text.Trim();
                objmaster.BANDACCOUTNO = TXTBANKACCOUNTNO.Text.Trim();
                objmaster.Bankid = Convert.ToInt32(ddlbname.SelectedValue.ToString());
                objmaster.Emtdate = dtpemtdate.Text.Trim();
                objmaster.Paymentdate = dtppaymentdate.Text.Trim();
                objmaster.Paymentremark = txtremark.Text.Trim().ToUpper();
                objmaster.Tallyno = txttalyno.Text.Trim().ToUpper();
                if (rbtCash.Checked == true)
                {
                    objmaster.Paymenttype = "CASH"; objmaster.Chequeno = "-";
                }
                if (rbtCheque.Checked == true)
                {
                    objmaster.Paymenttype = "CHEQUE"; objmaster.Chequeno = txtcheque.Text.Trim().ToUpper();
                }
                objmaster.Emtinvoiceno = lblemtinvoiceno.Text.Trim().ToUpper();
                objmaster.REGID = Common.UserID;

                if (rbtAdvance.Checked == true) { objmaster.Paidby = rbtAdvance.Text.ToUpper(); }
                if (rbtFull.Checked == true) { objmaster.Paidby = rbtFull.Text.ToUpper(); }
                if (rbtttpayment.Checked == true) { objmaster.Paidby = rbtttpayment.Text.ToUpper(); }

                try
                {
                    balmaster.updateemtinvoiceno("updateemtinvoiceno", objmaster);
                    MessageBox.Show("PAYMENT DETAILS UPDATE SUCCESSFULLY");
                    if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO PRINT ?", "EMT INVOICE PRINT?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {

                        DataTable dt = new DataTable();
                        balmaster = new BAL_MASTERCHART();
                        dt = balmaster.getemtDETAILinvoicebyunpaid("getprintemtvoucher", lblemtinvoiceno.Text.Trim());
                        if (dt.Rows.Count > 0)
                        {
                            rptViewer r = new rptViewer();
                            r.View_Report_EMTACCOUNT("emtaccountpaymentprint", "", dt, "P");

                            r.Show();

                        }
                    }
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
        }

        private void emtpaymentdetails_Load(object sender, EventArgs e)
        {
            lblemtinvoiceno.Text = _emtinvoiceno.Trim().ToUpper();
            BIND_EMTINVOICEDETAILS();
            GETSUPPLIERNAMEBYEMTINVOICENO();
            BIND_BANKNAME();
            GETACCOUNTNAME(Convert.ToInt32(ddlbname.SelectedValue.ToString()));
        }

        private void GETACCOUNTNAME(int p)
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.GETACCOUNTNOBYBANKID("GETACCOUNTNOBYBANKID", p);
            if (dt.Rows.Count > 0)
            {
                TXTBANKACCOUNTNO.Text = dt.Rows[0]["ACCOUNTNO"].ToString();
            }
        }

        private void BIND_BANKNAME()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.ITEMWISEAVAILABELSTOCKLIST("GETBANKDETAILS");
            if (dt.Rows.Count > 0)
            {
                ddlbname.DataSource = dt;
                ddlbname.DisplayMember = "BANKNAME";
                ddlbname.ValueMember = "BANKID";

            }
        }

        private void GETSUPPLIERNAMEBYEMTINVOICENO()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.getemtDETAILinvoicebyunpaid("GETSERVICEPROVIDERNAMEBYID", lblemtinvoiceno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                LBLSERVICEPROVIDERNAME.Text = dt.Rows[0]["serviceprovidername"].ToString();
            }
        }
        private void BIND_EMTINVOICEDETAILS()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.getemtDETAILinvoicebyunpaid("getemtDETAILinvoicebyunpaid1", lblemtinvoiceno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                lblinandoutamt.Text = dt.Rows[0]["inandoutamt"].ToString();
                lblstoregeamt.Text = dt.Rows[0]["storegeamt"].ToString();
                lbldamt.Text = dt.Rows[0]["dueamt"].ToString();
                lblstoregecurrency.Text = "GBP";
                lblinandoutcurrency.Text = "GBP";
                txtapprovedbywhome.Text = dt.Rows[0]["username"].ToString().ToUpper();

            }
        }
        private void rbtCheque_CheckedChanged(object sender, EventArgs e)
        {
            txtcheque.Enabled = true;
        }

        private void rbtCash_CheckedChanged(object sender, EventArgs e)
        {
            txtcheque.Enabled = false;

        }

        private void ddlbname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbname.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GETACCOUNTNAME(Convert.ToInt32(ddlbname.SelectedValue.ToString()));
            }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.getemtDETAILinvoicebyunpaid("getprintemtvoucher", lblemtinvoiceno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report_EMTACCOUNT("emtaccountpaymentprint", "", dt, "L");

                r.Show();

            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            ACCOUNT.EMTINVOICELISTBYUNPAID e1 = new EMTINVOICELISTBYUNPAID();
            e1.Show();
            this.Close();
        }
    }
}
