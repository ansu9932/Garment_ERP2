using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.EMT
{
    public partial class PaymentRequisionListSCreen : Form
    {
        public PaymentRequisionListSCreen()
        {
            InitializeComponent();
        }

        private void PaymentRequisionListSCreen_Load(object sender, EventArgs e)
        {
            GetCategoryDetailsby(); GetEMTUnPaidDetails_PaymentUnderProcess(); GetEMTUnPaidDetails();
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
            //bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //DataTable dt = new DataTable();
            //dt = balacc.EMTPaymentList("GetEMTUnPaidDetails");
            //if (dt.Rows.Count > 0)
            //{
            //    GvExpenses.DataSource = dt;
            //    Common.gridcolor2(GvExpenses);
            //    GvExpenses.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            //    GvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //}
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
        private void GetEMTUnPaidDetails_PaymentUnderProcess()
        {
            //gvPaymentVc.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable(); DataTable dtsUM = new DataTable();
            DataTable dtsUM1 = new DataTable(); gvPaymentVc.DataSource = dt;
            GVSUMMARY.DataSource = dtsUM;

            dt = balacc.EMTPaymentList("GetEMTUnPaidDetails_PaymentUnderProcess");
            dtsUM = balacc.EMTPaymentList("GETPAYMENTSUMMARY");
            dtsUM1 = balacc.EMTPaymentList("GetTTlAmtOnly");
            if (dt.Rows.Count > 0)
            {
                gvPaymentVc.DataSource = dt;
                Common.gridcolor2(gvPaymentVc);
                gvPaymentVc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvPaymentVc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;


                GVSUMMARY.DataSource = dtsUM;
                Common.gridcolor2(GVSUMMARY);
                GVSUMMARY.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                GVSUMMARY.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                LBLTTLAMT.Text = dtsUM1.Rows[0][0].ToString();
                TXT_TOTALCHARGES.Text = LBLTTLAMT.Text.Trim();
                //DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                //gvPaymentVc.Columns.Add(btn);
                //btn.HeaderText = "ROLL BACK";
                //btn.Text = "ROLLBACK";
                //btn.Name = "btnrollback";
                //btn.Width = 220;
                //btn.UseColumnTextForButtonValue = true;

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
                GetPaymentNumber();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //bal_add_accountinvoice bal = new bal_add_accountinvoice();
            //foreach (DataGridViewRow dradmin in GvExpenses.Rows)
            //{
            //    if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
            //    {
            //        Int32 _PaymentID = Convert.ToInt32(dradmin.Cells["ID"].Value);
            //        bal.UpdateInAndOutPaymentProcess1("Update_PaymentUnderProcess", Convert.ToInt32(comboBox1.SelectedValue.ToString()), _PaymentID);
            //    }
            //}
            //GetEMTUnPaidDetails_PaymentUnderProcess(); GetEMTUnPaidDetails();
        }

        private void gvPaymentVc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == gvPaymentVc.Columns["btnrollback"].Index && e.RowIndex >= 0)
            //{
            //    Int32 _PaymentID = Convert.ToInt32(gvPaymentVc["ID", e.RowIndex].Value.ToString());

            //    bal_add_accountinvoice bal = new bal_add_accountinvoice();
            //    bal.UpdateInAndOutPaymentProcess("Update_PaymentUnderProcess_RollBack", _PaymentID);


            //}
            //GetEMTUnPaidDetails_PaymentUnderProcess(); GetEMTUnPaidDetails();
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

        private void rbtCash_CheckedChanged(object sender, EventArgs e)
        {
            pnlChequeDetails.Visible = false;

        }

        private void rbtCheque_CheckedChanged(object sender, EventArgs e)
        {
            pnlChequeDetails.Visible = false;
            if (rbtCheque.Checked == true)
            {
                pnlChequeDetails.Visible = true;
            }

        }

        private void rbtTT_CheckedChanged(object sender, EventArgs e)
        {
            pnlChequeDetails.Visible = false;

        }

        private void rbtTr_CheckedChanged(object sender, EventArgs e)
        {
            pnlChequeDetails.Visible = false;

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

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
            dt = bal.InsertPaymentEMT("InsertPaymentEMT", txtPaymentCode.Text.Trim(), Common.factoryid, Convert.ToInt32(ddlbank.SelectedValue.ToString()), _paymenttype, DateTime.Now, txtCurrency.Text.Trim(), txtNarration.Text.Trim().ToUpper(), Common.UserID, _ChequeNo, _CheqDate, Convert.ToInt32(lblPiD.Text.Trim()));
            _Pid = Convert.ToInt32(dt.Rows[0][0].ToString());
            foreach (DataGridViewRow dradmin in gvPaymentVc.Rows)
            {
                Int32 _Pymd = Convert.ToInt32(dradmin.Cells["ID"].Value);
                bal.UpdateInAndOutPaymentProcess1("Update_PaymentUnderProcess_fINAL", _Pid, Convert.ToInt32(_Pymd));
            }

            GetEMTUnPaidDetails_PaymentUnderProcess(); GetEMTUnPaidDetails();
            pnlPayment.Visible = false;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlPayment.Visible = false;
        }

        private void GvExpenses_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            //if (gvPaymentVc.IsCurrentCellDirty)
            //{
            //    gvPaymentVc.CommitEdit(DataGridViewDataErrorContexts.Commit);
            //}
        }

        private void gvPaymentVc_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
