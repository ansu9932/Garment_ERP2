using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.OutStandingClear
{
    public partial class OutStandingInvoiceClearance : Form
    {
        public Int32 _CustID = 0;
        public OutStandingInvoiceClearance()
        {
            InitializeComponent();
        }

        private void _txtPIReference_TextChanged(object sender, EventArgs e)
        {

        }

        private void BIND_BANKNAME()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.ITEMWISEAVAILABELSTOCKLIST("GETBANKDETAILS");
            if (dt.Rows.Count > 0)
            {
                ddlBankName.DataSource = dt;
                ddlBankName.DisplayMember = "BANKNAME";
                ddlBankName.ValueMember = "BANKID";

            }
        }

        private void OutStandingInvoiceClearance_Load(object sender, EventArgs e)
        {
            BIND_BANKNAME(); GetOutStandingClear();



            this.WindowState = FormWindowState.Maximized;
        }

        public void GetOutStandingClear()
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtSum = new DataTable();
            gvGridOutStanding.DataSource = dt;
            dt = bal.GetOutStandingClear1("GetOutStandingClear",_CustID);
            dtSum = bal.GetOutStandingClear1("GetConfirmationAmtbyzero", _CustID);
            if (dt.Rows.Count > 0)
            {
                _txtConfirmAmt.Text = dtSum.Rows[0][0].ToString();

                if (chkDebit.Checked == true)
                {
                    _txtConfirmAmt.Text = Convert.ToString(Convert.ToDecimal(dtSum.Rows[0][0].ToString()) - Convert.ToDecimal(_txtDebiteNoteAmt.Text));
                    _txtConfirmAmt.Text = Convert.ToString(Convert.ToDecimal(_txtConfirmAmt.Text.Trim()) - Convert.ToDecimal(_txtcarrchgamt.Text));

                }
                
                gvGridOutStanding.DataSource = dt;
                Common.gridcolor2(gvGridOutStanding);
                gvGridOutStanding.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                decimal _ttllesvalue = decimal.Zero;
                if (_txtcarrchgamt.Text == "") { _txtcarrchgamt.Text = "0"; }
                if (_txtDebiteNoteAmt.Text == "") { _txtDebiteNoteAmt.Text = "0"; }


                DataTable dtSUMMARY = new DataTable();
                dtSUMMARY = bal.GetOutStandingClear1("GetCarrierChargesListbyZero_SUMMARY",_CustID);
                _txtcarrchgamt.Text = dtSUMMARY.Rows[0][0].ToString();

                DataTable dtSUMMARY1 = new DataTable();
                dtSUMMARY1 = bal.GetOutStandingClear1("GetDebiteNotListbyZero_SUMMARY",_CustID);
                _txtDebiteNoteAmt.Text = dtSUMMARY1.Rows[0][0].ToString();


                _ttllesvalue = Convert.ToDecimal(_txtDebiteNoteAmt.Text) + Convert.ToDecimal(_txtcarrchgamt.Text);
                _txtConfirmAmt.Text = Convert.ToString(Convert.ToDecimal(dtSum.Rows[0][0].ToString()) - Convert.ToDecimal(_ttllesvalue));

            }

        }

        public void GetFinalAmtbyInvoicenumber(Int32 _Invoiceno)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtCheck = new DataTable();
            gvGridOutStanding.DataSource = dt; _txtFinalAmt.Text = "0";

            dtCheck = bal.GetOutStandingClearListAll("CheckInvoicenumberExistOrNot", _Invoiceno);
            if (dtCheck.Rows.Count <= 0)
            {
                dt = bal.GetOutStandingClearListAll("GetFinalAmtbyInvoicenumber", _Invoiceno);
                if (dt.Rows.Count > 0)
                {
                    _txtFinalAmt.Text = dt.Rows[0][0].ToString();
                    _txtBalanceAmt.Text = dt.Rows[0][0].ToString();
                    _txtcfnamt.Text = dt.Rows[0][0].ToString();

                    decimal _ttllesvalue = decimal.Zero;
                    if (_txtcarrchgamt.Text == "") { _txtcarrchgamt.Text = "0"; }
                    if (_txtDebiteNoteAmt.Text == "") { _txtDebiteNoteAmt.Text = "0"; }

                    _ttllesvalue = Convert.ToDecimal(_txtDebiteNoteAmt.Text) + Convert.ToDecimal(_txtcarrchgamt.Text);
                    _txtConfirmAmt.Text = Convert.ToString(Convert.ToDecimal(_txtConfirmAmt.Text.Trim()) - Convert.ToDecimal(_ttllesvalue));


                }
            }
            else
            {
                MessageBox.Show("Selected Invoice Already Exist..!");
                _TxtInvoiceNo.Focus();
                GetOutStandingClear();
            }


        }
        public void GetOutStandingClearListAll(Int32 _OutStandingID)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvOutStandingClear.DataSource = dt;
            dt = bal.GetOutStandingClearListAll("GetOutStandingClearListAll", _OutStandingID);
            if (dt.Rows.Count > 0)
            {
                gvOutStandingClear.DataSource = dt;
                Common.gridcolor2(gvOutStandingClear);
                gvOutStandingClear.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }

        }
        private void _TxtInvoiceNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GetFinalAmtbyInvoicenumber(Convert.ToInt32(_TxtInvoiceNo.Text));
                _txtcfnamt.Focus();
            }
        }

        private void _txtChequeAmt_TextChanged(object sender, EventArgs e)
        {
            _txtConfirmAmt.ReadOnly = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            if (Convert.ToDecimal(_txtChequeAmt.Text) == Convert.ToDecimal(_txtConfirmAmt.Text))
            {
                try
                {

                    bal.Insert_OutStandingClear("Insert_OutStandingClear", Convert.ToInt32(ddlBankName.SelectedValue.ToString()), Convert.ToInt32(_txtChequeNo.Text.Trim())
                        , Convert.ToDateTime(dtpChequeDate.Text.Trim()), Convert.ToDecimal(_txtChequeAmt.Text.Trim()), ddlCurrency.Text.Trim()
                        , DateTime.Now, Common.UserID,_CustID);
                    Int32 _OutStandingID = 0;

                    dt = bal.GetOutStandingClear("GetOutstnadingNUmber");
                    if (dt.Rows.Count > 0)
                    {
                        _OutStandingID = Convert.ToInt32(dt.Rows[0][0].ToString());

                        bal.UpdateOutStandingClearBYId("UpdateOutStandingClearBYId", _OutStandingID);
                        bal.UpdateOutStandingClearBYId("UpdateOutStandingDebitenotBYId", _OutStandingID);

                    }



                    GetOutStandingClearListAll(_OutStandingID);
                    MessageBox.Show("Data Enter Successfully..!");
                    chkCarrierChg.Checked = false;
                    chkDebit.Checked = false;

                    bal = new global::bal_add_accountinvoice();
                    DataTable dtpRNT = new DataTable();
                    DataTable dtpRNT1 = new DataTable();
                    dtpRNT = bal.ReceivedVoucherBaseCustomerID("ReceivedVoucherBaseCustomerID1", _OutStandingID);

                    dtpRNT1 = bal.GetPartyOutstandingSummary("GetPartyOutstandingSummary", _CustID);

                    if (dt.Rows.Count > 0)
                    {
                        rptViewer rpt = new rptViewer();
                        rpt.View_Report_Receipt("ReceiptPrint - Copy", "", dtpRNT, "L", dtpRNT1);
                        rpt.Show();
                    }

                    AccountPaymentProcess.OutStandingClear.OutStandingPartywiseList A = new AccountPaymentProcess.OutStandingClear.OutStandingPartywiseList();
                    A._CID = _CustID;
                    this.Close();
                    A.Show();
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }

            }
            else
            {
                MessageBox.Show("Not Allowed To Closed , Confirmation Amount Must Be Match With ChequeAmt..");
            }
        }

        private void _TxtInvoiceNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkDebit_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDebit.Checked == true)
            {
                pnlDebiteNO.BringToFront();
                pnlDebiteNO.Visible = true;
                _txtDebiteNo.Focus();
            }
            else
            {
                pnlDebiteNO.SendToBack();
                pnlDebiteNO.Visible = false;
                _txtDebiteNo.Text = "0";
                _txtDebiteNoteAmt.Text = "0.0";
                _txtDebiteREason.Text = "";

            }
        }

        private void _txtDebiteNoteAmt_TextChanged(object sender, EventArgs e)
        {
            _TxtDebiteAmt.Text = _txtDebiteNoteAmt.Text;
            _TxtDebiteAmt.ReadOnly = true;
        }

        private void _txtDebiteNoteAmt_Leave(object sender, EventArgs e)
        {
            //GetOutStandingClear();
        }

        private void _TxtInvoiceNo_Leave(object sender, EventArgs e)
        {
            GetFinalAmtbyInvoicenumber(Convert.ToInt32(_TxtInvoiceNo.Text));
        }

        private void btnAddOutStanding_Click(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(_txtChequeAmt.Text) > 0)
            {
                if (Convert.ToDecimal(_txtcfnamt.Text) > 0)
                {

                    //sp:Insert_OutStandingClearList
                    bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                    try
                    {
                        string _status = string.Empty;
                        if (Convert.ToDecimal(_txtBalanceAmt.Text) <= 0)
                        {
                            _status = "FINAL CLOSED";
                        }
                        else
                        {
                            _status = "PART CLOSED";
                        }
                        bal.Insert_OutStandingClearList("Insert_OutStandingClearList", Convert.ToInt32(_TxtInvoiceNo.Text.Trim()), DateTime.Now, Convert.ToDecimal(_txtcfnamt.Text), Common.UserID, _txtNarration.Text.Trim(), _status.ToUpper());
                        GetOutStandingClear();
                        MessageBox.Show("Data Enter Successfully..!");
                        _TxtInvoiceNo.Focus();
                        _TxtInvoiceNo.SelectAll();
                        _txtcfnamt.Text = "0";
                        _txtBalanceAmt.Text = "0";
                        _txtFinalAmt.Text = "0";
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
                else
                {
                    MessageBox.Show("PLEASE Mention Amount..?");
                    _txtChequeAmt.Focus();
                }
            }
            else
            {
                MessageBox.Show("PLEASE Mention ChequeAmount..?");
                _txtChequeAmt.Focus();
            }
        }

        private void _txtcfnamt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAddOutStanding.Focus();
            }
        }

        private void _txtcfnamt_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(_txtcfnamt.Text) > Convert.ToDecimal(_txtBalanceAmt.Text))
            {
                MessageBox.Show("NOT ALLOWED EXCEED AMOUNT");
                _txtcfnamt.Focus();
            }
            else
            {
                _txtBalanceAmt.Text = Convert.ToString(Convert.ToDecimal(_txtFinalAmt.Text) - Convert.ToDecimal(_txtcfnamt.Text));
            }
        }

        private void _TxtDebiteAmt_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkCarrierChg_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCarrierChg.Checked == true)
            {
                PNLCARRIERCHG.Visible = true;
                _txtCarrierChgNo.Focus();
                PNLCARRIERCHG.BringToFront();
            }
            else
            {
                PNLCARRIERCHG.SendToBack();
                PNLCARRIERCHG.Visible = false;
                _txtCarrierChgNo.Text = "0";
                _txtCarrierChgAmt.Text = "0.0";
                _txtCarrierReason.Text = "";

            }
        }

        private void _txtCarrierChgAmt_TextChanged(object sender, EventArgs e)
        {
            //_txtcarrchgamt
            _txtcarrchgamt.Text = _txtCarrierChgAmt.Text;
            _txtcarrchgamt.ReadOnly = true;
        }

        private void _txtConfirmAmt_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            if (chkDebit.Checked == true)
            {
                bal.Insert_OutStandingDebiteNo111("Insert_OutStandingDebiteNo", 0, _txtDebiteNo.Text.Trim(), Convert.ToDecimal(_txtDebiteNoteAmt.Text.Trim()), _txtDebiteREason.Text.Trim().ToUpper(), DateTime.Now, Common.UserID,_CustID);
                DataTable dt = new DataTable();
                dt = bal.GetOutStandingClear("GetDebiteNotListbyZero");
                gvDebiteNo.DataSource = dt; Common.gridcolor2(gvDebiteNo);
                _TxtDebiteAmt.Text = "0";
                _txtDebiteNo.Text = "0";
                _txtDebiteREason.Text = "";
                _txtDebiteNo.Focus();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            pnlDebiteNO.Visible = false;
            _TxtDebiteAmt.Text = "0";
            _txtDebiteNo.Text = "0";
            _txtDebiteREason.Text = "0";
            DataTable dt = new DataTable();
            dt = bal.GetOutStandingClear1("GetDebiteNotListbyZero",_CustID);
            gvDebiteNo.DataSource = dt; Common.gridcolor2(gvDebiteNo);
            chkDebit.Checked = false;
            DataTable dtSUMMARY = new DataTable();
            dtSUMMARY = bal.GetOutStandingClear1("GetDebiteNotListbyZero_SUMMARY", _CustID);
            _txtDebiteNoteAmt.Text = dtSUMMARY.Rows[0][0].ToString();
            GetOutStandingClear();



        }

        private void btnAddCarrierChg_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();


            if (chkCarrierChg.Checked == true)
            {
                bal.Insert_OutStandingDebiteNo11("Insert_OutStandingDebiteNo1", 0, _txtCarrierChgNo.Text.Trim(), Convert.ToDecimal(_txtCarrierChgAmt.Text.Trim()), _txtCarrierReason.Text.Trim().ToUpper(), DateTime.Now, Common.UserID,ddltype.Text.Trim().ToUpper(),_CustID);

                DataTable dt = new DataTable();
                dt = bal.GetOutStandingClear1("GetCarrierChargesListbyZero",_CustID);
                gvCarrierChg.DataSource = dt; Common.gridcolor2(gvCarrierChg);
                _txtCarrierChgAmt.Text = "0";
                _txtCarrierChgNo.Text = "0";
                _txtCarrierReason.Text = "";
                _txtCarrierChgNo.Focus();
            }

        }

        private void button3_Click_1(object sender, EventArgs e)
        {

            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            PNLCARRIERCHG.Visible = false;
            _txtCarrierChgAmt.Text = "0";
            _txtCarrierChgNo.Text = "0";
            _txtCarrierReason.Text = "0";
            DataTable dt = new DataTable();
            dt = bal.GetOutStandingClear1("GetCarrierChargesListbyZero",_CustID);
            gvCarrierChg.DataSource = dt; Common.gridcolor2(gvCarrierChg);
            chkCarrierChg.Checked = false;
            DataTable dtSUMMARY = new DataTable();
            dtSUMMARY = bal.GetOutStandingClear1("GetCarrierChargesListbyZero_SUMMARY",_CustID);
            _txtcarrchgamt.Text = dtSUMMARY.Rows[0][0].ToString();

            GetOutStandingClear();

        }

        private void gvDebiteNo_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvCarrierChg_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}