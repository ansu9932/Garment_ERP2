using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.TRIMS
{
    public partial class TrimsPaymentRequestSheet : Form
    {
        public TrimsPaymentRequestSheet()
        {
            InitializeComponent();
        }

        private void pnlColor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtsearchlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GetPaymentDetails_Trimsbylpono();
                GetPaymentDetails_Trimsbylpono1();
            }
        }
        public void GetPaymentDetails_Trimsbylpono()
        {
            App_Code.BAL.BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
            App_Code.BO.BO_ADD_PAYMENTPROCESS obj = new App_Code.BO.BO_ADD_PAYMENTPROCESS();

            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.GetLpoDetailsIsPAYMENTREQUESTED("GetPaymentDetails_Trimsbylpono", Convert.ToInt32(txtsearchlpono.Text.Trim()));
            System.Data.DataTable dt1 = new System.Data.DataTable();
            dt1 = bal.GetLpoDetailsIsPAYMENTREQUESTED("GetPaidAmtbyLpono", Convert.ToInt32(txtsearchlpono.Text.Trim()));

            if (dt.Rows.Count > 0)
            {
                lblPaidAmt.Text = "0";
                lblSuppliername.Text = dt.Rows[0]["suppliername"].ToString();
                _txtcurrency.Text = dt.Rows[0]["CURRENCY"].ToString();
                lblTotalAmt.Text = dt.Rows[0]["TOTALAMT"].ToString();
                _txtUserName.Text = dt.Rows[0]["USERNAME"].ToString();
                if (dt1.Rows.Count > 0)
                {
                    lblPaidAmt.Text = dt1.Rows[0][0].ToString();
                    lblTotalDueAmt.Text = Convert.ToString(Convert.ToDecimal(lblTotalAmt.Text) - Convert.ToDecimal(lblPaidAmt.Text));
                    //dataGridView1

                    bal_add_accountinvoice bal1 = new bal_add_accountinvoice();
                    DataTable dtgetdate = new DataTable();
                    dtgetdate = bal1.cstsheetpurchaseorderlistbylpono("cstsheetpurchaseorderlistbylpono", Convert.ToInt32(txtsearchlpono.Text.Trim()));
                    dataGridView1.DataSource = dtgetdate;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
            }

            //obj.Datetime = DateTime.Now;
            //obj.Buyercode = Common.InsertBuyerCode("TRIMS_ROW_MATERIAL");
            //obj.Rowmaterialtype = "TRIMS_ROW_MATERIAL";
            //obj.Lpono = Convert.ToInt32(txtsearchlpono.Text.Trim());
            //obj.TotalDueAmt = Convert.ToDecimal(txtDueAmt.Text.Trim());
            //obj.TotalAmt = Convert.ToDecimal(txtDueAmt.Text.Trim());
            //obj.Regid = Common.UserID;


            //try
            //{
            //    bal.InsertPaymentRequest_Advance("InsertPaymentRequest_Advance", obj);
            //    bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();

            //    bal.UpdateAdvancePaymentRequestbyLpoNO1("UpdateAdvancePaymentRequestbyLpoNO1", Convert.ToInt32(txtsearchlpono.Text.Trim()), txtPaymentType1.Text.Trim(), txtPaymentType2.Text.Trim(), Convert.ToInt32(txtDay.Text.Trim()), Convert.ToInt32(txtpaymentpercentage.Text), Convert.ToInt32(txtpaymentpercentage1.Text), DateTime.Now);
            //    pnlPaymentRequest.Visible = false;


            //}
            //catch (Exception EXP)
            //{
            //    MessageBox.Show(EXP.Message);
            //}
        }

        public void GetPaymentDetails_Trimsbylpono1()
        {
            App_Code.BAL.BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
            App_Code.BO.BO_ADD_PAYMENTPROCESS obj = new App_Code.BO.BO_ADD_PAYMENTPROCESS();

            System.Data.DataTable dt = new System.Data.DataTable();
            gvPaymentVc.DataSource = dt;
            dt = bal.GetLpoDetailsIsPAYMENTREQUESTED("GetPaidAmtListbyLpono", Convert.ToInt32(txtsearchlpono.Text.Trim()));
            gvPaymentVc.DataSource = dt;
            Common.gridcolor2(gvPaymentVc);
            gvPaymentVc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvPaymentVc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


            System.Data.DataTable dt1 = new System.Data.DataTable();
            gvUPdatepayment.DataSource = dt1;
            dt1 = bal.GetLpoDetailsIsPAYMENTREQUESTED("GetPaidAmtListbyLponoPIDZero", Convert.ToInt32(txtsearchlpono.Text.Trim()));
            gvUPdatepayment.DataSource = dt1;
            Common.gridcolor2(gvUPdatepayment);


        }

        private void TrimsPaymentRequestSheet_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void _txtPaidAmt_TextChanged(object sender, EventArgs e)
        {
            //decimal _paidamt = decimal.Zero;
            //_paidamt = Convert.ToDecimal(lblPaidAmt.Text);
            //_paidamt = _paidamt + Convert.ToDecimal(_txtPaidAmt.Text);

            //App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            //if (Convert.ToDecimal(lblTotalDueAmt.Text) >= Convert.ToDecimal(_paidamt))
            //{
                
            //}
            //else
            //{
            //    MessageBox.Show("NOT ALLOWED...!");
            //    _txtPaidAmt.Focus();

            //}
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            decimal _paidamt = decimal.Zero;
            _paidamt = Convert.ToDecimal(lblPaidAmt.Text);
            _paidamt = _paidamt + Convert.ToDecimal(_txtPaidAmt.Text);

            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            if (Convert.ToDecimal(lblTotalAmt.Text) >= Convert.ToDecimal(_paidamt))
            {
                App_Code.AccountPaymentProcedureItemList a = new App_Code.AccountPaymentProcedureItemList()
                {
                    datetime = DateTime.Now,
                    isactive = true,
                    lpono = Convert.ToInt32(txtsearchlpono.Text.Trim()),
                    rowmaterialtype = "TRIMS_ROW_MATERIAL",
                    paidamt = Convert.ToDecimal(_txtPaidAmt.Text.Trim()),
                    PaymentStatus = "UNPAID",
                    pid = 0,
                    regid = Common.UserID,
                    buyercode = Common.InsertBuyerCode("TRIMS_ROW_MATERIAL"),
                };
                context.AccountPaymentProcedureItemLists.InsertOnSubmit(a);
                context.SubmitChanges();
                MessageBox.Show("DATA ENTERED SUCCESSFULLY...!");
                GetPaymentDetails_Trimsbylpono();
                GetPaymentDetails_Trimsbylpono1();
            }
            else
            {
                MessageBox.Show("NOT ALLOWED...!");

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlPayment.Visible = false;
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
        private void button1_Click(object sender, EventArgs e)
        {
            pnlPayment.Visible = false;

            if (gvPaymentVc.Rows.Count > 0)
            {
                pnlPayment.Visible = true;
                txtFactoryname.Text = Common.Factoryname;
                txtPaymentCode.Text = Common.pAYMENTCODE;
                GetPaymentNumber(); BIND_BANKNAME();
                txtCurrency.Text = _txtcurrency.Text.Trim();
                TXT_TOTALCHARGES.Text = lblPaidAmt.Text.Trim();

            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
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

            if (rbtCash.Checked == true) { _paymenttype = rbtCash.Text.ToUpper(); }
            if (rbtCheque.Checked == true) { _paymenttype = rbtCheque.Text.ToUpper(); _CheqDate = dateTimePicker1.Text.Trim(); _ChequeNo = textBox1.Text.Trim(); }
            if (rbtTr.Checked == true) { _paymenttype = rbtTr.Text.ToUpper(); }
            if (rbtTT.Checked == true) { _paymenttype = rbtTT.Text.ToUpper(); }

            Int32 _Pid = 0;
            DataTable dt = new DataTable();
            dt = bal.InsertPaymentEMT("InsertPaymentEMT", txtPaymentCode.Text.Trim(), Common.factoryid, Convert.ToInt32(ddlbank.SelectedValue.ToString()), _paymenttype, DateTime.Now, txtCurrency.Text.Trim(), txtNarration.Text.Trim().ToUpper(), Common.UserID, _ChequeNo, _CheqDate,Convert.ToInt32(lblPiD.Text.Trim()));
            _Pid = Convert.ToInt32(dt.Rows[0][0].ToString());
            foreach (DataGridViewRow dradmin in gvUPdatepayment.Rows)
            {
                Int32 _Pymd = Convert.ToInt32(dradmin.Cells["PaymentRequestID"].Value);
                bal.UpdatePidbyRequestID("UpdatePidbyRequestID", Convert.ToInt32(_Pymd), _Pid);
            }

            GetPaymentDetails_Trimsbylpono();
            GetPaymentDetails_Trimsbylpono1();

            pnlPayment.Visible = false;
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
