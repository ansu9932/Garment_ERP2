using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.FundSection
{
    public partial class FundCategoryMaster : Form
    {
        public FundCategoryMaster()
        {
            InitializeComponent();
        }

        private void FundCategoryMaster_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            Bind_Factory();
            BindFundCategoryMaster();

            string monthyear = Common.GETMONTHS1(Convert.ToString(DateTime.Now.Month - 1)).ToString() + "/" + DateTime.Now.Year.ToString();
            _txtmonthyear.Text = monthyear.ToString();

            //tabControl1.TabPages.Remove(tabPage1);
            //tabControl1.TabPages.Remove(tabPage2);
            //tabControl1.TabPages.Remove(tabPage3);
            //tabControl1.TabPages.Remove(tabPage4);
            //tabControl1.TabPages.Remove(tabPage5);
            //tabControl1.TabPages.Remove(tabPage6);
            //if (Common.factoryid == 1)
            //{
            //    tabControl1.TabPages.Add(tabPage1);
            //    tabControl1.TabPages.Add(tabPage3);
            //    tabControl1.TabPages.Add(tabPage6);

            //}
            //else
            //{
            //    tabControl1.TabPages.Add(tabPage1);
            //    tabControl1.TabPages.Add(tabPage2);
            //    tabControl1.TabPages.Add(tabPage4);
            //    tabControl1.TabPages.Add(tabPage5);

            //    tabControl1.TabPages.Add(tabPage6);


            //}
        }

        private void btnFundCtg_Click(object sender, EventArgs e)
        {
            ////
            //bal_pettycash bal = new global::bal_pettycash();
            //bal.Insert_FundCategoryMaster("Insert_FundCategoryMaster", _txtFundCategoryMaster.Text.Trim().ToUpper(), DateTime.Now, Common.UserID, true);
            //_txtFundCategoryMaster.Text = "";
            //_txtFundCategoryMaster.Focus(); GetFundCategoryMaster();
            //MessageBox.Show("CATEGORY CREATED ...!");


        }
        public void Bind_Factory()
        {
            bal_pettycash bal = new global::bal_pettycash();
            DataTable dt = new DataTable();
            dt = bal.Bind_Factory("Bind_Factory");
            if (dt.Rows.Count > 0)
            {
                ddlfcy_Requested.DataSource = dt;
                ddlfcy_Requested.DisplayMember = "factoryname";
                ddlfcy_Requested.ValueMember = "fcyid";

            }
        }

        public void BindFundCategoryMaster()
        {
            bal_pettycash bal = new global::bal_pettycash();
            DataTable dt = new DataTable();
            dt = bal.Bind_Factory("BindFundCategoryMaster");
            if (dt.Rows.Count > 0)
            {
                ddlFundMainCtg.DataSource = dt;
                ddlFundMainCtg.DisplayMember = "MainCategoryname";
                ddlFundMainCtg.ValueMember = "FundMainCtgid";

                ddlMainCtg.DataSource = dt;
                ddlMainCtg.DisplayMember = "MainCategoryname";
                ddlMainCtg.ValueMember = "FundMainCtgid";
                

                ddlCategoryUsedExpences.DataSource = dt;
                ddlCategoryUsedExpences.DisplayMember = "MainCategoryname";
                ddlCategoryUsedExpences.ValueMember = "FundMainCtgid";
                

                ddlmainctg_Sending.DataSource = dt;
                ddlmainctg_Sending.DisplayMember = "MainCategoryname";
                ddlmainctg_Sending.ValueMember = "FundMainCtgid";

                ddlMainCtg_Rxd.DataSource = dt;
                ddlMainCtg_Rxd.DisplayMember = "MainCategoryname";
                ddlMainCtg_Rxd.ValueMember = "FundMainCtgid";
                
            }
        }
        public void GetFundCategoryMaster()
        {
            bal_pettycash bal = new global::bal_pettycash();
            DataTable dt = new DataTable();
            dt = bal.GetFundCategoryMaster("GetFundCategoryMaster");
            if (dt.Rows.Count > 0)
            {
                gvFundCategoryMaster.DataSource = dt;
                Common.gridcolor2(gvFundCategoryMaster);
                gvFundCategoryMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvFundCategoryMaster.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
        }

        private void btnShgCTG_Click(object sender, EventArgs e)
        {
            GetFundCategoryMaster();

        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            _txtFundCategoryMaster.Text = "";
            _txtFundCategoryMaster.Focus();
            GetFundCategoryMaster();

        }

        private void btnGenerateFundRequest_Click(object sender, EventArgs e)
        {
            bal_pettycash bal = new global::bal_pettycash();
            DataTable dt = new DataTable();
            DataTable dtCat = new DataTable();
            DataTable dtcheck = new DataTable();
            Int32 _FundCategoryID = 0;

            bal = new global::bal_pettycash();

            dtcheck = bal.CheckCtgexistinonMainCtg("CheckCtgexistinonMainCtg", txtCategoryname.Text.Trim(), Convert.ToInt32(ddlFundMainCtg.SelectedValue.ToString()));
            if (dtcheck.Rows.Count > 0)
            {
                _FundCategoryID = Convert.ToInt32(dtcheck.Rows[0]["fundcategoryid"].ToString());

                
            }
            else
            {
                dtCat = bal.Insert_FundCategoryMaster("Insert_FundCategoryMaster", txtCategoryname.Text.Trim().ToUpper(), DateTime.Now, Common.UserID, true
                    , Convert.ToInt32(ddlMainCtg.SelectedValue.ToString()));
                _FundCategoryID = Convert.ToInt32(dtCat.Rows[0][0].ToString());
            }



            GVFund_Request.DataSource = dt;
            bal.InsertFundExpenceDetails("InsertFundExpenceDetails", DateTime.Now, Convert.ToInt32(_FundCategoryID), Convert.ToDecimal(_txtfundReqAmt.Text.Trim())
                , ddlCurrency_Request.Text.Trim(), Common.Username1, Common.UserID, _txtrequestedFundremark.Text.Trim().ToUpper(),
                Common.factoryid, Convert.ToInt32(ddlfcy_Requested.SelectedValue.ToString()), _txtmonthyear.Text.Trim(), Convert.ToInt32(ddlMainCtg.SelectedValue.ToString()));

            bal = new global::bal_pettycash();

            dt = bal.GetFundDetailsAsRequestbyMainCtgid("GetFundDetailsAsRequestbyMainCtgid", Convert.ToInt32(ddlMainCtg.SelectedValue.ToString()));
            if (dt.Rows.Count > 0)
            {
                GVFund_Request.DataSource = dt;
                Common.gridcolor2(GVFund_Request);
                GVFund_Request.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVFund_Request.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
            MessageBox.Show("DATA ENTERD SUCCESSFULLY...!");
            Clear_All_Request();
        }

        private void btnClear_Request_Click(object sender, EventArgs e)
        {
            Clear_All_Request();
        }
        public void Clear_All_Request()
        {
            BindFundCategoryMaster();
            Bind_Factory();
            _txtFundCategoryMaster.Text = "";
            _txtfundReqAmt.Text = "";
            _txtrequestedFundremark.Text = "";

            bal_pettycash bal = new global::bal_pettycash();
            DataTable dt = new DataTable();

            dt = bal.GetFundDetailsAsRequestbyMainCtgid("GetFundDetailsAsRequestbyMainCtgid", Convert.ToInt32(ddlMainCtg.SelectedValue.ToString()));
            if (dt.Rows.Count > 0)
            {
                GVFund_Request.DataSource = dt;
                Common.gridcolor2(GVFund_Request);
                GVFund_Request.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVFund_Request.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }

        }

        public void Clear_All_Used()
        {
            BindFundCategoryMaster();
            Bind_Factory();
            _txtexpenceAmt.Text = "";
            _txtexpenceRemark.Text = "";

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //&LIST OF REQUESTED FUND  DETAILS 
            GVREQUESTEDFUNDLIST.Columns.Clear();
            bal_pettycash bal = new global::bal_pettycash();
            DataTable dt = new DataTable();
            GVREQUESTEDFUNDLIST.DataSource = dt;

            dt = bal.GetFundDetailsAsRequest("GetFundDetailsAsRequest");
            if (dt.Rows.Count > 0)
            {
                GVREQUESTEDFUNDLIST.DataSource = dt;
                Common.gridcolor2(GVREQUESTEDFUNDLIST);
                GVREQUESTEDFUNDLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVREQUESTEDFUNDLIST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

                GVREQUESTEDFUNDLIST.Columns.Add(btn11);
                btn11.HeaderText = "TRANSFER FUND";
                btn11.Text = "SENDING_FUND";
                btn11.Name = "btntransferfund";
                btn11.Width = 90;
                btn11.UseColumnTextForButtonValue = true;



            }
        }

        private void GVREQUESTEDFUNDLIST_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        //    lblSelectCtg_Sending.Text = "0";
        //    pnlSendingFund.Visible = false;
        //    //pnlSendingFund
        //    if (e.ColumnIndex == GVREQUESTEDFUNDLIST.Columns["btntransferfund"].Index && e.RowIndex >= 0)
        //    {
        //        bal_pettycash bal = new global::bal_pettycash();
        //        string _fundcategoryname = (GVREQUESTEDFUNDLIST["fundcategoryname", e.RowIndex].Value.ToString());
        //        string _RequestCurrency = (GVREQUESTEDFUNDLIST["RequestCurrency", e.RowIndex].Value.ToString());
        //        _txtRequestedCurr.Text = _RequestCurrency.ToString();
        //        ddl_Fund_Sending_Currency.Text = _RequestCurrency.ToString();
        //        decimal _RequestedAmt = Convert.ToDecimal(GVREQUESTEDFUNDLIST["RequestAmount", e.RowIndex].Value.ToString());
        //        ddl_Fund_Sending_Currency.Text = _RequestedAmt.ToString();
        //        _txtRequested_Amt_Sending.Text = _RequestedAmt.ToString();
        //        pnlSendingFund.Visible = true;
        //        lblSelectCtg_Sending.Text = _fundcategoryname.ToUpper() + " Requested Amt : " + _RequestedAmt.ToString();
        //        lblfundamtid.Text = (GVREQUESTEDFUNDLIST["FundAmtID", e.RowIndex].Value.ToString());

        //    }
        }

        private void btnSendingFund_Click(object sender, EventArgs e)
        {

            bal_pettycash bal = new global::bal_pettycash();
            DataTable dt = new DataTable();

            dt = bal.Insert_FundTransfer("Insert_FundTransfer", DateTime.Now, Convert.ToInt32(0), Convert.ToDecimal(_txtRequested_Amt_Sending.Text.Trim())
              , _txtRequestedCurr.Text.Trim(), Common.Username1, Common.UserID, _txt_Request_fund_Remark_Sending.Text.Trim().ToUpper(),
              Common.factoryid, Convert.ToInt32(ddlfcy_Requested.SelectedValue.ToString()), _txtmonthyear.Text.Trim(), Convert.ToInt32(ddlMainCtg.SelectedValue.ToString()));

            lblfundamtid.Text = dt.Rows[0][0].ToString();


            bal.UpdateFundTransferDetailsbySending("UpdateFundTransferDetailsbySending", Convert.ToDecimal(_txtFundRequestedAmt_Sending.Text.Trim())
                , Common.Username1, ddl_Fund_Sending_Currency.Text.Trim(), _txttellyVoucherNo_Sending.Text.Trim().ToUpper(),
                _txt_Request_fund_Remark_Sending.Text.Trim().ToUpper(), Convert.ToInt32(lblfundamtid.Text));

            bal.UpdateFundRequestAction("UpdateFundRequestAction", Convert.ToInt32(ddlMainCtg.SelectedValue.ToString()), _txtmonthyear.Text.Trim());

            lblfundamtid.Text = "0";
            lblSelectCtg_Sending.Text = "0";
            _txtFundRequestedAmt_Sending.Text = "0";
            _txttellyVoucherNo_Sending.Text = "";
            _txt_Request_fund_Remark_Sending.Text = "";


            GVREQUESTEDFUNDLIST.Columns.Clear();

            bal = new global::bal_pettycash();
             dt = new DataTable();
            GVREQUESTEDFUNDLIST.DataSource = dt;

            dt = bal.GetFundDetailsAsRequest("GetFundDetailsAsRequest");
            if (dt.Rows.Count > 0)
            {
                GVREQUESTEDFUNDLIST.DataSource = dt;
                Common.gridcolor2(GVREQUESTEDFUNDLIST);
                GVREQUESTEDFUNDLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVREQUESTEDFUNDLIST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

                GVREQUESTEDFUNDLIST.Columns.Add(btn11);
                btn11.HeaderText = "TRANSFER FUND";
                btn11.Text = "SENDING_FUND";
                btn11.Name = "btntransferfund";
                btn11.Width = 90;
                btn11.UseColumnTextForButtonValue = true;



            }
            pnlSendingFund.Visible = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            //&LIST OF SENDING  FUND  Agaist Requested Fund DETAILS 

            bal_pettycash bal = new global::bal_pettycash();
            DataTable dt = new DataTable();
            gvReceivedFund.DataSource = dt;

            dt = bal.GetFundDetailsAsRequest("GetFundDetailsAsSending");
            if (dt.Rows.Count > 0)
            {
                gvReceivedFund.DataSource = dt;
                Common.gridcolor2(GVREQUESTEDFUNDLIST);
                gvReceivedFund.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvReceivedFund.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

                gvReceivedFund.Columns.Add(btn11);
                btn11.HeaderText = "TRANSFERED FUND";
                btn11.Text = "Received_FUND";
                btn11.Name = "btntobereceivedfund";
                btn11.Width = 90;
                btn11.UseColumnTextForButtonValue = true;



            }
        }

        private void gvReceivedFund_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            lblReceivedCTG.Text = "0";
            PNLRECEIVEDFUND.Visible = false;
            //pnlSendingFund
            if (e.ColumnIndex == gvReceivedFund.Columns["btntobereceivedfund"].Index && e.RowIndex >= 0)
            {
                bal_pettycash bal = new global::bal_pettycash();
                Int32 _FundCategoryId = 0;
                string _fundcategoryname = (gvReceivedFund["MainCategoryname", e.RowIndex].Value.ToString());

                _FundCategoryId = Convert.ToInt32(gvReceivedFund["FundMainCtgid", e.RowIndex].Value.ToString());

                string _SendingCurrency = (gvReceivedFund["SendingCurrency", e.RowIndex].Value.ToString());
                string _RequestCurrency = (gvReceivedFund["RequestCurrency", e.RowIndex].Value.ToString());
                decimal _RequestedAmt = Convert.ToDecimal(gvReceivedFund["RequestAmount", e.RowIndex].Value.ToString());
                decimal _SendingAmount = Convert.ToDecimal(gvReceivedFund["SendingAmount", e.RowIndex].Value.ToString());

                _txtSending_Curr.Text = _SendingCurrency.ToString();
                _txtRequested_Curr1.Text = _RequestCurrency.ToString();

                ddlCurrency_Final.Text = _SendingCurrency.ToString();

                _txtRequestedAmt_ReceivedSection.Text = _RequestedAmt.ToString();
                _txtSendingAmount_RecivedSection.Text = _SendingAmount.ToString();
                PNLRECEIVEDFUND.Visible = true;
                lblReceivedCTG.Text = _fundcategoryname.ToUpper() + " Sending Amt : " + _SendingAmount.ToString() + " Agist Requested Amt :" + _RequestedAmt.ToString();
                lblFundAmtID_Rxd.Text = (gvReceivedFund["FundAmtID", e.RowIndex].Value.ToString());
                DataTable dtbalamt = new DataTable();
                dtbalamt = bal.GetCategorywiseBalAmt("GetCategorywiseBalAmt", _FundCategoryId);
                if (dtbalamt.Rows.Count > 0)
                {
                    _txtBalAmount.Text = dtbalamt.Rows[0][0].ToString();
                }

            }
        }

        private void btnReceivedFund_Click(object sender, EventArgs e)
        {
            bal_pettycash bal = new global::bal_pettycash();
            bal.UpdateFundTransferDetailsbyReceiver("UpdateFundTransferDetailsbyReceiver",
                Convert.ToDecimal(_txtreceivedAmt_Final.Text.Trim())
                , ddlCurrency_Final.Text.Trim(), Convert.ToDecimal(_conversionValue.Text.Trim()), Common.Username1
                , DateTime.Now, ddlFinalRemark.Text.Trim().ToUpper(), Convert.ToInt32(lblFundAmtID_Rxd.Text)
                , Convert.ToDecimal(_txtTotalBalAmt.Text));

            lblFundAmtID_Rxd.Text = "0";
            lblReceivedCTG.Text = "0";
            _txtreceivedAmt_Final.Text = "0";
            ddlFinalRemark.Text = "";
            _txtTotalBalAmt.Text = "0";
            _txtBalAmount.Text = "0";

            gvReceivedFund.Columns.Clear();
            bal = new global::bal_pettycash();
            DataTable dt = new DataTable();
            gvReceivedFund.DataSource = dt;

            dt = bal.GetFundDetailsAsRequest("GetFundDetailsAsSending");
            if (dt.Rows.Count > 0)
            {
                gvReceivedFund.DataSource = dt;
                Common.gridcolor2(GVREQUESTEDFUNDLIST);
                gvReceivedFund.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvReceivedFund.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

                gvReceivedFund.Columns.Add(btn11);
                btn11.HeaderText = "TRANSFERED FUND";
                btn11.Text = "Received_FUND";
                btn11.Name = "btntobereceivedfund";
                btn11.Width = 90;
                btn11.UseColumnTextForButtonValue = true;



            }
            PNLRECEIVEDFUND.Visible = false;
        }

        private void gvFundCategoryMaster_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVFund_Request_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVREQUESTEDFUNDLIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvReceivedFund_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dataGridView4_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dataGridView6_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void ddlCurrency_Final_SelectedIndexChanged(object sender, EventArgs e)
        {
            _conversionValue.Enabled = false;
            if (ddlCurrency_Final.Text.Trim() == _txtSending_Curr.Text.Trim())
            {
                _conversionValue.Enabled = false;
            }
            else
            {
                _conversionValue.Enabled = true;
            }
        }

        private void _conversionValue_TextChanged(object sender, EventArgs e)
        {
            if (_conversionValue.Text == "") { _conversionValue.Text = "1"; }
            _txtreceivedAmt_Final.Text = Convert.ToString(Convert.ToDecimal(_conversionValue.Text.Trim()) * Convert.ToDecimal(_txtSendingAmount_RecivedSection.Text.Trim()));
        }

        private void _txtreceivedAmt_Final_TextChanged(object sender, EventArgs e)
        {
            if (_txtBalAmount.Text == "") { _txtBalAmount.Text = "0"; }
            _txtTotalBalAmt.Text = Convert.ToString(Convert.ToDecimal(_txtBalAmount.Text.Trim()) + Convert.ToDecimal(_txtreceivedAmt_Final.Text.Trim()));
        }

        private void ddlCategoryUsedExpences_SelectedIndexChanged(object sender, EventArgs e)
        {
            _txtclosedingBal.Text = "0";
            bal_pettycash bal = new bal_pettycash();
            DataTable dtbalamt = new DataTable();
            Int32 _FundCategoryId = 0;
            if (ddlCategoryUsedExpences.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                _FundCategoryId = Convert.ToInt32(ddlCategoryUsedExpences.SelectedValue.ToString());
                dtbalamt = bal.GetCategorywiseBalAmt("GetCategorywiseBalAmt", _FundCategoryId);
                if (dtbalamt.Rows.Count > 0)
                {
                    _txtclosedingBal.Text = dtbalamt.Rows[0][0].ToString();

                    if (_txtexpenceAmt.Text == "") { _txtexpenceAmt.Text = "0"; }
                    _txtBalAmtToBe.Text = Convert.ToString(Convert.ToDecimal(_txtclosedingBal.Text) - Convert.ToDecimal(_txtexpenceAmt.Text));
                    _txtexpenceAmt.Focus();
                }
            }

            bal = new global::bal_pettycash();
            DataTable dt = new DataTable();
            dt = bal.GetFundDetailsAsRequest("GetFundDetailsAsUSEDFund"); gvExpenceVc.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvExpenceVc.DataSource = dt;
                Common.gridcolor2(GVFund_Request);
                gvExpenceVc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvExpenceVc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
        }

        private void _txtexpenceAmt_TextChanged(object sender, EventArgs e)
        {
            if (_txtexpenceAmt.Text == "")
            {
                _txtexpenceAmt.Text = "0";
            }
            _txtBalAmtToBe.Text = Convert.ToString(Convert.ToDecimal(_txtclosedingBal.Text) - Convert.ToDecimal(_txtexpenceAmt.Text));

        }

        private void btnAddExpences_Click(object sender, EventArgs e)
        {
            bal_pettycash bal = new global::bal_pettycash();
            DataTable dt = new DataTable();
            gvExpenceVc.DataSource = dt;

            DataTable dtbal = new DataTable();
            decimal _balanceamt = decimal.Zero;

            dtbal = bal.GetBalanceAmtbyFundCategoryID("GetBalanceAmtbyFundCategoryID", Convert.ToInt32(ddlFundMainCtg.SelectedValue.ToString()));
            if (dtbal.Rows.Count > 0)
            {
                _balanceamt = Convert.ToDecimal(dtbal.Rows[0]["BalAmount"].ToString());
                _balanceamt = _balanceamt - Convert.ToDecimal(_txtexpenceAmt.Text.Trim());
            }
            if (_balanceamt > 0)
            {

                bal.Insert_FundTransferUsedbyVoucher("Insert_FundTransferUsedbyVoucher", DateTime.Now, Convert.ToInt32(ddlFundMainCtg.SelectedValue.ToString())
                    , Common.username, Common.UserID, Common.factoryid, Convert.ToDecimal(_txtexpenceAmt.Text.Trim()), DateTime.Now, _txtexpenceRemark.Text.Trim().ToUpper()
                    , _balanceamt, Convert.ToInt32(ddlFundMainCtg.SelectedValue.ToString()));

                bal = new global::bal_pettycash();

                dt = bal.GetFundDetailsAsRequest("GetFundDetailsAsUSEDFund");
                if (dt.Rows.Count > 0)
                {
                    gvExpenceVc.DataSource = dt;
                    Common.gridcolor2(GVFund_Request);
                    gvExpenceVc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvExpenceVc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                }
                MessageBox.Show("DATA ENTERD SUCCESSFULLY...!");

                _txtclosedingBal.Text = "0";
                bal = new bal_pettycash();
                DataTable dtbalamt = new DataTable();
                Int32 _FundCategoryId = 0;
                if (ddlCategoryUsedExpences.SelectedValue.ToString() != "System.Data.DataRowView")
                {
                    _FundCategoryId = Convert.ToInt32(ddlCategoryUsedExpences.SelectedValue.ToString());
                    dtbalamt = bal.GetCategorywiseBalAmt("GetCategorywiseBalAmt", _FundCategoryId);
                    if (dtbalamt.Rows.Count > 0)
                    {
                        _txtclosedingBal.Text = dtbalamt.Rows[0][0].ToString();

                        if (_txtexpenceAmt.Text == "") { _txtexpenceAmt.Text = "0"; }
                        _txtBalAmtToBe.Text = Convert.ToString(Convert.ToDecimal(_txtclosedingBal.Text) - Convert.ToDecimal(_txtexpenceAmt.Text));
                        _txtexpenceAmt.Focus();
                    }
                }


                Clear_All_Used();
            }
            else
            {
                MessageBox.Show("BALANCE AMOUNT NAGATIVE NOT ALLOWED.."); _txtexpenceAmt.Focus();
            }
        }

        private void btnGenerateVoucher_Click(object sender, EventArgs e)
        {
            bal_pettycash bal = new global::bal_pettycash();
            DataTable dt = new DataTable();
            dt = bal.GetFundDetailsAsRequest("GetFundDetailsAsUSEDFund");
            if (dt.Rows.Count > 0)
            {
                DataTable dtvc = new DataTable();
                dtvc = bal.InsertFundVoucherNoGenerated("InsertFundVoucherNoGenerated", Common.UserID, DateTime.Now);
                if (dtvc.Rows.Count > 0)
                {
                    bal.UpdateVoucherNoForExpences("UpdateVoucherNoForExpences", Convert.ToInt32(dtvc.Rows[0][0].ToString()));
                }

                bal = new global::bal_pettycash();
                gvExpenceVc.DataSource = dt;

                dt = bal.GetFundDetailsAsRequest("GetFundDetailsAsUSEDFund");
                if (dt.Rows.Count > 0)
                {
                    gvExpenceVc.DataSource = dt;
                    Common.gridcolor2(GVFund_Request);
                    gvExpenceVc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvExpenceVc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                }

                _txtclosedingBal.Text = "0";
                bal = new bal_pettycash();
                DataTable dtbalamt = new DataTable();
                Int32 _FundCategoryId = 0;
                if (ddlCategoryUsedExpences.SelectedValue.ToString() != "System.Data.DataRowView")
                {
                    _FundCategoryId = Convert.ToInt32(ddlCategoryUsedExpences.SelectedValue.ToString());
                    dtbalamt = bal.GetCategorywiseBalAmt("GetCategorywiseBalAmt", _FundCategoryId);
                    if (dtbalamt.Rows.Count > 0)
                    {
                        _txtclosedingBal.Text = dtbalamt.Rows[0][0].ToString();

                        if (_txtexpenceAmt.Text == "") { _txtexpenceAmt.Text = "0"; }
                        _txtBalAmtToBe.Text = Convert.ToString(Convert.ToDecimal(_txtclosedingBal.Text) - Convert.ToDecimal(_txtexpenceAmt.Text));
                        _txtexpenceAmt.Focus();
                    }
                }


                Clear_All_Used();

                MessageBox.Show(dtvc.Rows[0][0].ToString() + "Voucher Created..!");
                gvExpenceVc.DataSource = null;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            bal_pettycash bal = new global::bal_pettycash();
            DataTable dt = new DataTable();
            dataGridView6.DataSource = dt;

            dt = bal.GetFundDetailsAsRequest("FundViewOnly");
            if (dt.Rows.Count > 0)
            {
                dataGridView6.DataSource = dt;
                Common.gridcolor2(dataGridView6);
                dataGridView6.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView6.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
        }

        private void ddlFundCtg_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlmainctg_Sending_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chksendingmainctg.Checked == true)
            {

                lblfundamtid.Text = "0";
                lblSelectCtg_Sending.Text = "0";
                _txtFundRequestedAmt_Sending.Text = "0";
                _txttellyVoucherNo_Sending.Text = "";
                _txt_Request_fund_Remark_Sending.Text = "";

                GVREQUESTEDFUNDLIST.Columns.Clear();
                bal_pettycash bal = new global::bal_pettycash();
                DataTable dt = new DataTable();
                DataTable dtsum = new DataTable();
                GVREQUESTEDFUNDLIST.DataSource = dt;

                dt = bal.GetFundDetailsAsRequestbyMainCtgid("GetFundDetailsAsRequestbyMainCtgid", Convert.ToInt32(ddlmainctg_Sending.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    GVREQUESTEDFUNDLIST.DataSource = dt;
                    Common.gridcolor2(GVREQUESTEDFUNDLIST);
                    GVREQUESTEDFUNDLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    GVREQUESTEDFUNDLIST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                    dtsum = bal.GetFundDetailsAsRequestbyMainCtgid("GetFundDetailsAsRequestbyMainCtgid_Summ", Convert.ToInt32(ddlmainctg_Sending.SelectedValue.ToString()));


                    string _fundcategoryname = ddlmainctg_Sending.Text.Trim();
                    string _RequestCurrency = dtsum.Rows[0][1].ToString();
                    _txtRequestedCurr.Text = _RequestCurrency.ToString();
                    ddl_Fund_Sending_Currency.Text = _RequestCurrency.ToString();
                    decimal _RequestedAmt = Convert.ToDecimal(dtsum.Rows[0][0].ToString());
                    ddl_Fund_Sending_Currency.Text = _RequestedAmt.ToString();
                    _txtRequested_Amt_Sending.Text = _RequestedAmt.ToString();
                    pnlSendingFund.Visible = true;
                    lblSelectCtg_Sending.Text = _fundcategoryname.ToUpper() + " Requested Amt : " + _RequestedAmt.ToString();
                    lblfundamtid.Text = (ddlmainctg_Sending.SelectedValue.ToString());

                }
            }
        }

        private void ddlmainctg_Sending_SelectedValueChanged(object sender, EventArgs e)
        {

            if (chksendingmainctg.Checked == true)
            {


                GVREQUESTEDFUNDLIST.Columns.Clear();
                bal_pettycash bal = new global::bal_pettycash();
                DataTable dt = new DataTable();
                DataTable dtsum = new DataTable();
                GVREQUESTEDFUNDLIST.DataSource = dt;

                dt = bal.GetFundDetailsAsRequestbyMainCtgid("GetFundDetailsAsRequestbyMainCtgid", Convert.ToInt32(ddlmainctg_Sending.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    GVREQUESTEDFUNDLIST.DataSource = dt;
                    Common.gridcolor2(GVREQUESTEDFUNDLIST);
                    GVREQUESTEDFUNDLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    GVREQUESTEDFUNDLIST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;



                    dtsum = bal.GetFundDetailsAsRequestbyMainCtgid("GetFundDetailsAsRequestbyMainCtgid_Summ", Convert.ToInt32(ddlmainctg_Sending.SelectedValue.ToString()));


                    string _fundcategoryname = ddlmainctg_Sending.Text.Trim();
                    string _RequestCurrency = dtsum.Rows[0][1].ToString();
                    _txtRequestedCurr.Text = _RequestCurrency.ToString();
                    ddl_Fund_Sending_Currency.Text = _RequestCurrency.ToString();
                    decimal _RequestedAmt = Convert.ToDecimal(dtsum.Rows[0][0].ToString());
                    ddl_Fund_Sending_Currency.Text = _RequestedAmt.ToString();
                    _txtRequested_Amt_Sending.Text = _RequestedAmt.ToString();
                    pnlSendingFund.Visible = true;
                    lblSelectCtg_Sending.Text = _fundcategoryname.ToUpper() + " Requested Amt : " + _RequestedAmt.ToString();
                    lblfundamtid.Text = (ddlmainctg_Sending.SelectedValue.ToString());

                }
            }
        }

        private void ddlMainCtg_Rxd_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chkreceivedctg.Checked == true)
            {

                gvReceivedFund.Columns.Clear();
                bal_pettycash bal = new global::bal_pettycash();
                DataTable dt = new DataTable();
                DataTable dtsum = new DataTable();
                gvReceivedFund.DataSource = dt;

                dt = bal.GetFundDetailsAsRequestbyMainCtgid("GetFundDetailsAsSending", Convert.ToInt32(ddlmainctg_Sending.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    gvReceivedFund.DataSource = dt;
                    Common.gridcolor2(gvReceivedFund);
                    gvReceivedFund.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvReceivedFund.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                    DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

                    gvReceivedFund.Columns.Add(btn11);
                    btn11.HeaderText = "TRANSFERED FUND";
                    btn11.Text = "Received_FUND";
                    btn11.Name = "btntobereceivedfund";
                    btn11.Width = 90;
                    btn11.UseColumnTextForButtonValue = true;

                }
            }
        }

        private void chkreceivedctg_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void chksendingmainctg_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
