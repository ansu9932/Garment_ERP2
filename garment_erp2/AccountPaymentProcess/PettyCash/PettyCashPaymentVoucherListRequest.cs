using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.PettyCash
{
    public partial class PettyCashPaymentVoucherListRequest : Form
    {
        public PettyCashPaymentVoucherListRequest()
        {
            InitializeComponent();
        }

        private void PettyCashPaymentVoucherListRequest_Load(object sender, EventArgs e)
        {
            GetCategoryDetailsby();
            BIND_BANKNAME(); GetPaymentNumber();
            GetPettyCashPaymentRequest_False();
            GetPettyCashPaymentRequest_True(0);
            this.WindowState = FormWindowState.Maximized;

        }
        public void GetPettyCashPaymentRequest_False()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable(); gvExpence.DataSource = dt;

            string _Paymenttype = string.Empty;
            if (radioButton3.Checked == true)
            {
                _Paymenttype = rbtCash.Text.ToUpper();
            }
            else if (radioButton4.Checked == true)
            {
                _Paymenttype = rbtCheque.Text.ToUpper();
            }
            dt = balacc.GetPettyCashPaymentRequest_False("GetPettyCashPaymentRequest_False", _Paymenttype);
            if (dt.Rows.Count > 0)
            {
                gvExpence.DataSource = dt;
                Common.gridcolor2(gvExpence);
                gvExpence.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvExpence.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                //DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                //gvExpence.Columns.Add(btn);
                //btn.HeaderText = "ClickMe";
                //btn.Text = "Click Me";
                //btn.Name = "btnView1";
                //btn.Width = 220;
                //btn.UseColumnTextForButtonValue = true;

            }
        }
        public void GetPettyCashPaymentRequest_True(Int32 _Rid)
        {
            string _Paymenttype = string.Empty;
            if (radioButton3.Checked == true)
            {
                _Paymenttype = rbtCash.Text.ToUpper();
            }
            else if (radioButton4.Checked == true)
            {
                _Paymenttype = rbtCheque.Text.ToUpper();
            }



            if (_Rid > 0)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvPaymentVC.DataSource = dt;
                dt = balacc.GetPettycashRequestIDBaseTotalAmt("GetPettycashRequestIDBaseTotalAmt", _Paymenttype);
                gvPaymentVC.DataSource = dt;
                Common.gridcolor2(gvPaymentVC);
                gvPaymentVC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                DataTable dtPrnt = new DataTable();
                dtPrnt = balacc.PETTYCASHSUMMARYVOUCHERbyrequisionid("PETTYCASHSUMMARYVOUCHERbyrequisionid", Convert.ToInt32(_Rid));
                if (dtPrnt.Rows.Count > 0)
                {
                    rptViewer rpt = new rptViewer();
                    //rpt.View_Report_PETTYCASH("PETTYCASHREPORT - Copy (2) - Copy", "", dtPrnt, "L");
                    rpt.View_Report_PETTYCASH("PETTYCASHSUMMARYVOUCHER", "", dtPrnt, "L");
                    
                    rpt.Show();
                }
            }
            else
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvPaymentVC.DataSource = dt;
                dt = balacc.GetPettyCashPaymentRequest_True11("GetPettycashRequestIDBaseTotalAmt", _Paymenttype);
                gvPaymentVC.DataSource = dt;
                Common.gridcolor2(gvPaymentVC);
                gvPaymentVC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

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
            if (radioButton3.Checked == true)
            {
                _Paymenttype = rbtCash.Text.ToUpper();
            }
            else if (radioButton4.Checked == true)
            {
                _Paymenttype = rbtCheque.Text.ToUpper();
            }
            LBLTTLAMT.Text = "0"; TXT_TOTALCHARGES.Text = "0";
            foreach (DataGridViewRow dradmin in gvPaymentVC.Rows)
            {
                if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                {

                    dtSum = balacc.GetPettyCashPaymentRequest_True1("GetPettyCashPaymentRequest_True_Sum", _Paymenttype, Convert.ToInt32(dradmin.Cells["Requision ID"].Value.ToString()));
                    if (dtSum.Rows.Count > 0)
                    {
                        LBLTTLAMT.Text = Convert.ToString(Convert.ToDecimal(LBLTTLAMT.Text.Trim()) + Convert.ToDecimal(dtSum.Rows[0][0].ToString()));
                        TXT_TOTALCHARGES.Text = Convert.ToString(Convert.ToDecimal(TXT_TOTALCHARGES.Text.Trim()) + Convert.ToDecimal(dtSum.Rows[0][0].ToString()));

                    }

                }
            }



        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlPayment.Visible = false;

            if (gvPaymentVC.Rows.Count > 0)
            {
                pnlPayment.Visible = true;
                txtFactoryname.Text = Common.Factoryname;
                txtPaymentCode.Text = Common.pAYMENTCODE;
                GetPaymentNumber();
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
                dt = bal.InsertPaymentEMT("InsertPaymentPettyCash", txtPaymentCode.Text.Trim(), Common.factoryid, Convert.ToInt32(ddlbank.SelectedValue.ToString()), _paymenttype, DateTime.Now, txtCurrency.Text.Trim(), txtNarration.Text.Trim().ToUpper(), Common.UserID, _ChequeNo, _CheqDate, Convert.ToInt32(lblPiD.Text.Trim()));
                _Pid = Convert.ToInt32(dt.Rows[0][0].ToString());


                foreach (DataGridViewRow dradmin in gvPaymentVC.Rows)
                {
                    if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                    {
                        lblPettycashID.Text = dradmin.Cells["Requision ID"].Value.ToString();
                        Int32 _StampingChargeID = 0;
                        DataTable get_StampingChargeID = new DataTable();
                        get_StampingChargeID = bal.GetPettyCashStampingChargebyRequestID("GetPettyCashStampingChargebyRequestID1", Convert.ToInt32(lblPettycashID.Text.Trim()));
                        if (get_StampingChargeID.Rows.Count > 0)
                        {
                            for (int k = 0; k < get_StampingChargeID.Rows.Count; k++)
                            {
                                _StampingChargeID = Convert.ToInt32(get_StampingChargeID.Rows[k][0].ToString());

                                bal.Update_PaymentUnderProcess_sTAMPING("Update_PaymentUnderProcess_sTAMPING", Convert.ToInt32(_StampingChargeID), _Pid);
                            }
                        }


                        Int32 _ApplicantExpenceID = 0;
                        DataTable get_ApplicantExpenceID = new DataTable();
                        get_ApplicantExpenceID = bal.GetPettyCashStampingChargebyRequestID("GetPettyCashStampingChargebyRequestID1_ApplicantExpenceID", Convert.ToInt32(lblPettycashID.Text.Trim()));
                        if (get_ApplicantExpenceID.Rows.Count > 0)
                        {
                            for (int k = 0; k < get_ApplicantExpenceID.Rows.Count; k++)
                            {
                                _ApplicantExpenceID = Convert.ToInt32(get_ApplicantExpenceID.Rows[k][0].ToString());

                                bal.Update_PaymentUnderProcess_sTAMPING("Update_PaymentUnderProcess_ExpenceProcess", Convert.ToInt32(_ApplicantExpenceID), _Pid);
                            }
                        }


                        Int32 _Pymd = Convert.ToInt32(lblPettycashID.Text.Trim());
                        bal.Update_PaymentUnderProcess_PettyCashe("Update_PaymentUnderProcess_PettyCashe", Convert.ToInt32(lblPettycashID.Text.Trim()), _Pid);

                        
                    }
                }

                GetPettyCashPaymentRequest_False();
                GetPettyCashPaymentRequest_True(0);

                DataTable dtprint = new DataTable();
                dtprint = bal.GetPaidListByPID("GetPaidListByPID_PETTY_CASH_CHARGES", _Pid);

                rptViewer rpt = new rptViewer();
                rpt.View_Report_Paymentmode("Payment_PettyCash", "", dtprint, "L");
                rpt.Show();
                pnlPayment.Visible = false;
            }
            else
            {
                MessageBox.Show("pLEASE Check Total Charges ...!");
            }
        }

        private void gvExpence_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvExpence.IsCurrentCellDirty)
            {
                gvExpence.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();

            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            objp.Datetime = DateTime.Now;
            objp.Totalamt = Convert.ToDecimal(0);
            objp.Regid = Common.UserID;
            try
            {
                balp.insert("insert", objp);


            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);

            }
            DataTable getnumber = new DataTable();
            getnumber = balp.generatepettrycashcategorylistbycashior("getpettycashnumber");
            if (getnumber.Rows.Count > 0)
            {

                foreach (DataGridViewRow dradmin in gvExpence.Rows)
                {
                    if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                    {
                        Int32 _REQUESTID = Convert.ToInt32(dradmin.Cells["REQUESTID"].Value);
                        bal.Update_PaymentUnderProcessONlyPettycash("Update_PaymentUnderProcessONlyPettycash", DateTime.Now, _REQUESTID, Common.Username1);
                        balp.updaterequestnumberbycashior1("updaterequestnumberbycashior", Convert.ToInt32(getnumber.Rows[0][0].ToString()), Convert.ToInt32(Convert.ToInt32(_REQUESTID)));

                    }
                }
                MessageBox.Show(Convert.ToInt32(getnumber.Rows[0][0].ToString()) + " REQUESITION NUMBER GENERATED..!");

                GetPettyCashPaymentRequest_False();
                GetPettyCashPaymentRequest_True(Convert.ToInt32(getnumber.Rows[0][0].ToString()));
            }
        }

        private void gvExpence_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvPaymentVC_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void rbtCheque_CheckedChanged(object sender, EventArgs e)
        {
            pnlChequeDetails.Visible = false;
            if (rbtCheque.Checked == true)
            {
                pnlChequeDetails.Visible = true;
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            GetPettyCashPaymentRequest_False();
            GetPettyCashPaymentRequest_True(0);

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            GetPettyCashPaymentRequest_False();
            GetPettyCashPaymentRequest_True(0);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlPayment.Visible = false;
        }

        private void gvExpence_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == gvExpence.Columns["btnView1"].Index && e.RowIndex >= 0)
            //{
            //    Int32 _RequestID = 0;

            //    _RequestID = Convert.ToInt32(gvExpence["REQUESTID", e.RowIndex].Value.ToString());
            //    garment_erp2.PETTYCASHREPORT.PETTYCASH.UpdatePettyCash a = new PETTYCASHREPORT.PETTYCASH.UpdatePettyCash();
            //    a._RequestID = _RequestID;
            //    a.Show();


            //}
        }
        private void EDITROWS()
        {
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want EDIT SELECTED ROW'S RECORD . ?", "EDIT RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (gvExpence.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvExpence.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvExpence.SelectedRows[k].Index;

                        Int32 _RequestID = 0;

                        _RequestID = int.Parse(gvExpence.Rows[selectedIndex].Cells["REQUESTID"].Value.ToString());//Convert.ToInt32(gvExpence["REQUESTID", e.RowIndex].Value.ToString());
                        garment_erp2.PETTYCASHREPORT.PETTYCASH.UpdatePettyCash a = new PETTYCASHREPORT.PETTYCASH.UpdatePettyCash();
                        a._RequestID = _RequestID;
                        a.Show();


                    }
                }
            }
        }

        private void gvExpence_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Modifiers == System.Windows.Forms.Keys.Control)
            {
                switch (e.KeyCode)
                {
                    case System.Windows.Forms.Keys.E:
                        EDITROWS();
                        break;

                        //case System.Windows.Forms.Keys.E:
                        //    EDITROWS();
                        //    break;

                }
            }
        }

        private void gvPaymentVC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == gvPaymentVC.Columns["btnRdyToMakePayment"].Index && e.RowIndex >= 0)
            //{
            //    lblPettycashID.Text = "0";
            //    lblPettycashID.Text = Convert.ToString(gvPaymentVC["Requision ID", e.RowIndex].Value.ToString());
            //    TXT_TOTALCHARGES.Text = Convert.ToString(gvPaymentVC["TTL AMT", e.RowIndex].Value.ToString());

            //    pnlPayment.Visible = false;

            //    if (Convert.ToInt32(lblPettycashID.Text) > 0)
            //    {
            //        pnlPayment.Visible = true;
            //        txtFactoryname.Text = Common.Factoryname;
            //        txtPaymentCode.Text = Common.pAYMENTCODE;
            //        GetPaymentNumber();
            //    }

            //}

            //if (e.ColumnIndex == gvPaymentVC.Columns["btnPrintRequision"].Index && e.RowIndex >= 0)
            //{
            //    lblPettycashID.Text = Convert.ToString(gvPaymentVC["Requision ID", e.RowIndex].Value.ToString());


            //    if (Convert.ToInt32(lblPettycashID.Text) > 0)
            //    {

            //        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //        DataTable dt = new DataTable();
            //        string _Paymenttype = string.Empty;
            //        if (radioButton3.Checked == true)
            //        {
            //            _Paymenttype = rbtCash.Text.ToUpper();
            //        }
            //        else if (radioButton4.Checked == true)
            //        {
            //            _Paymenttype = rbtCheque.Text.ToUpper();
            //        }
            //        dt = balacc.GetPettyCashPaymentRequest_Truebyrequisionid("GetPettyCashPaymentRequest_Truebyrequisionid", _Paymenttype, Convert.ToInt32(lblPettycashID.Text.Trim()));
            //        if (dt.Rows.Count > 0)
            //        {
            //            rptViewer rpt = new rptViewer();
            //            rpt.View_Report_PETTYCASH("PETTYCASHREPORT - Copy (2) - Copy", "", dt, "L");
            //            rpt.Show();
            //        }
            //    }

            //}
        }

        private void gvPaymentVC_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvPaymentVC.IsCurrentCellDirty)
            {
                gvPaymentVC.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dradmin in gvPaymentVC.Rows)
            {
                if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                {
                    GetPettyCashPaymentRequest_True(Convert.ToInt32(dradmin.Cells["Requision ID"].Value));
                }
            }

        }
    }
}
