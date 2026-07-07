using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.VISARENWALPROCESS
{
    public partial class VISARENEWALPAYMENTPROCESS : Form
    {
        public VISARENEWALPAYMENTPROCESS()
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
            dtSum = balacc.GetPettyCashPaymentRequest_True("GetVISARENEWALPaymentRequest_True_Sum", _Paymenttype);

            if (dtSum.Rows.Count > 0)
            {
                LBLTTLAMT.Text = dtSum.Rows[0][0].ToString();
                TXT_TOTALCHARGES.Text = LBLTTLAMT.Text.Trim();
            }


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
            dt = balacc.GetPettyCashPaymentRequest_False("GetvISARENEWALPaymentRequest_False", _Paymenttype);
            if (dt.Rows.Count > 0)
            {
                gvExpence.DataSource = dt;
                Common.gridcolor2(gvExpence);
                gvExpence.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvExpence.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }
        }
        public void GetPettyCashPaymentRequest_True()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable(); gvPaymentVC.DataSource = dt;
            DataTable dtSum = new DataTable();
            LBLTTLAMT.Text = "0";

            string _Paymenttype = string.Empty;
            if (radioButton3.Checked == true)
            {
                _Paymenttype = rbtCash.Text.ToUpper();
            }
            else if (radioButton4.Checked == true)
            {
                _Paymenttype = rbtCheque.Text.ToUpper();
            }
            dt = balacc.GetPettyCashPaymentRequest_True("GetVISARENEWALPaymentRequest_True", _Paymenttype);

            //dt = balacc.EMTPaymentList("GetPettyCashPaymentRequest_True");
            dtSum = balacc.GetPettyCashPaymentRequest_True("GetVISARENEWALPaymentRequest_True_Sum", _Paymenttype);
            if (dt.Rows.Count > 0)
            {
                gvPaymentVC.DataSource = dt;
                Common.gridcolor2(gvExpence);
                gvPaymentVC.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvPaymentVC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                if (dtSum.Rows.Count > 0)
                {
                    LBLTTLAMT.Text = dtSum.Rows[0][0].ToString();
                    TXT_TOTALCHARGES.Text = LBLTTLAMT.Text.Trim();
                }
            }
        }
        private void VISARENEWALPAYMENTPROCESS_Load(object sender, EventArgs e)
        {
            GetCategoryDetailsby();
            BIND_BANKNAME(); GetPaymentNumber();
            GetPettyCashPaymentRequest_False();
            GetPettyCashPaymentRequest_True();
            this.WindowState = FormWindowState.Maximized;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            button4.Visible = false;
            GetPettyCashPaymentRequest_False();
            GetPettyCashPaymentRequest_True();
            if (radioButton3.Checked == true)
            {
                button4.Visible = true;
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            GetPettyCashPaymentRequest_False();
            GetPettyCashPaymentRequest_True();
            if (radioButton3.Checked == true)
            {
                button4.Visible = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            foreach (DataGridViewRow dradmin in gvExpence.Rows)
            {
                if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                {
                    Int32 _REQUESTID = Convert.ToInt32(dradmin.Cells["id"].Value);

                    if (dradmin.Cells["PAYMENTMODE"].Value.ToString().ToUpper() == "CHEQUE")
                    {
                        bal.Update_PaymentUnderProcessONlyPettycash("ReadyTomakePaymentPaymentCodebyVacationID", DateTime.Now, _REQUESTID, Common.Username1);
                    }
                    else
                    {
                        bal.Update_PaymentUnderProcessONlyPettycash("ReadyTomakePaymentPaymentCodebyVacationID1", DateTime.Now, _REQUESTID, Common.Username1);
                    }
                }
            }
            GetPettyCashPaymentRequest_False();
            GetPettyCashPaymentRequest_True();
        }

        private void gvExpence_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvExpence.IsCurrentCellDirty)
            {
                gvExpence.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvPaymentVC_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvPaymentVC.IsCurrentCellDirty)
            {
                gvPaymentVC.CommitEdit(DataGridViewDataErrorContexts.Commit);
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

        private void rbtCheque_CheckedChanged(object sender, EventArgs e)
        {
            pnlChequeDetails.Visible = false;
            if (rbtCheque.Checked == true)
            {
                pnlChequeDetails.Visible = true;
            }
        }

        private void rbtCash_CheckedChanged(object sender, EventArgs e)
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
                dt = bal.InsertPaymentEMT("InsertPaymentVISARENEWAL", txtPaymentCode.Text.Trim(), Common.factoryid, Convert.ToInt32(ddlbank.SelectedValue.ToString()), _paymenttype, DateTime.Now, txtCurrency.Text.Trim(), txtNarration.Text.Trim().ToUpper(), Common.UserID, _ChequeNo, _CheqDate, Convert.ToInt32(lblPiD.Text.Trim()));
                _Pid = Convert.ToInt32(dt.Rows[0][0].ToString());
                foreach (DataGridViewRow dradmin in gvPaymentVC.Rows)
                {
                    Int32 _Pymd = Convert.ToInt32(dradmin.Cells["id"].Value);
                    bal.Update_PaymentUnderProcess_PettyCashe("Update_PaymentUnderProcess_VISARENEWAL", Convert.ToInt32(_Pymd), _Pid);
                }

                GetPettyCashPaymentRequest_False();
                GetPettyCashPaymentRequest_True();

                DataTable dtprint = new DataTable();
                dtprint = bal.GetPaidListByPID1("GetVisaRenwalPaymentVoucherListbyPaymentCode", _Pid);
                rptViewer rpt = new rptViewer();
                rpt.View_Report_Paymentmode("Visa_Renewal_Charges", "", dtprint, "L");
                rpt.Show();

                pnlPayment.Visible = false;
            }
            else
            {
                MessageBox.Show("pLEASE Check Total Charges ...!");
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

        private void button2_Click(object sender, EventArgs e)
        {
            pnlPayment.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //gvExpence
            foreach (DataGridViewRow dr in gvExpence.Rows)
            {
                dr.Cells[0].Value = true;
            }

        }

        private void gvExpence_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (radioButton3.Checked == true)
            //{


            //    if (e.ColumnIndex == gvExpence.Columns["btnDetails"].Index && e.RowIndex >= 0)
            //    {
            //        Int32 _id = 0;
            //        _id = Convert.ToInt32(gvExpence["ID", e.RowIndex].Value.ToString());

            //        Int32 _ctgid = 0;
            //        string _empid1 = string.Empty;
            //        Int32 _Subctgid = 0;
            //        decimal _Amount = decimal.Zero;

            //        string _Ctgname = string.Empty;
            //        _Ctgname = Convert.ToString(gvExpence["MAINCATEGORYNAME", e.RowIndex].Value.ToString());

            //        string _SubCtgname = string.Empty;
            //        _SubCtgname = Convert.ToString(gvExpence["SUBCATG", e.RowIndex].Value.ToString());

            //        _Amount = decimal.Zero;
            //        _Amount = Convert.ToDecimal(gvExpence["AMOUNT", e.RowIndex].Value.ToString());

            //        _empid1 = Convert.ToString(gvExpence["EMP ID", e.RowIndex].Value.ToString());


            //        BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            //        bal_pettycash balp = new bal_pettycash();
            //        DataTable dtcheck = new DataTable();
            //        dtcheck = balp.CheckPettycashCatgexistornot("CheckPettycashCatgexistornot", _Ctgname);
            //        if (dtcheck.Rows.Count <= 0)
            //        {
            //            objp.Categoryname = _Ctgname.ToUpper();
            //            objp.Datetime = DateTime.Now;
            //            objp.Regid = Common.UserID;

            //            try
            //            {

            //                balp.petteycashcategory_insert("petteycashcategory_insert", objp);
            //            }
            //            catch (Exception exp)
            //            {
            //                MessageBox.Show(exp.Message);
            //            }
            //        }

            //        DataTable dtcheck1 = new DataTable();
            //        dtcheck1 = balp.CheckPettycashCatgexistornot("CheckPettycashCatgexistornot", _Ctgname);
            //        _ctgid = Convert.ToInt32(dtcheck1.Rows[0][0].ToString());
            //        objp = new BO_ADD_PETTYCASH();
            //        balp = new bal_pettycash();
            //        dtcheck = new DataTable();

            //        dtcheck = balp.CheckPettycashSubCatgexistornot("CheckPettycashSubCatgexistornot", _SubCtgname, Convert.ToInt32(_ctgid));

            //        if (dtcheck.Rows.Count <= 0)
            //        {

            //            objp.Subcategoryname = _SubCtgname;
            //            objp.Categoryid = Convert.ToInt32(_ctgid);

            //            objp.Datetime = DateTime.Now;
            //            objp.Regid = Common.UserID;

            //            try
            //            {
            //                balp.petteycashsubcategory_insert("petteycashsubcategory_insert", objp);
            //            }
            //            catch (Exception exp)
            //            {
            //                MessageBox.Show(exp.Message);
            //            }
            //        }
            //        DataTable dtcheck2 = new DataTable();

            //        dtcheck2 = balp.CheckPettycashSubCatgexistornot("CheckPettycashSubCatgexistornot", _SubCtgname, Convert.ToInt32(_ctgid));
            //        _Subctgid = Convert.ToInt32(dtcheck2.Rows[0][0].ToString());

            //        HR_BAL_ADD_EMPLOYEE bal = new global::HR_BAL_ADD_EMPLOYEE();

            //        string _Details = string.Empty;
            //        _Details = "AUTO TRANSFER TO PETTY CASH ID #" + _empid1 + " - " + _Ctgname + " FOR THE " + _SubCtgname + "CHARGES OF " + _Amount + " CONFIRMED BY " + Common.Username1;
            //        //STAFF FOOD ALLOWANCE FOR THE MONTH OF JANUARY 2017
            //        Int32 _REQUESTID = 0;
            //        _REQUESTID = bal.insert_request_AUTOTRANSFER("insert_request_AUTOTRANSFER",
            //            Common.UserID, Common.Username1, _ctgid, _empid1, _Details, Convert.ToDecimal(_Amount), _Subctgid, Common.factoryid, Common.InsertBuyerCode("AUTO_TRANSFER_PETTYCASH")
            //            , "CASH", _id);

            //        bal.UpdateTransferToPettyCashbyStampingChargeID("UpdateTransferToPettyCashbyStampingChargeID", Common.Username1, _REQUESTID, _id);

            //        GetPettyCashPaymentRequest_False();
            //        GetPettyCashPaymentRequest_True();


            //    }
            //}
        }

        private void gvExpence_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dradmin in gvExpence.Rows)
            {
                if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                {
                   // Int32 _REQUESTID = Convert.ToInt32(dradmin.Cells["id"].Value);
                    Int32 _id = 0;
                    _id = Convert.ToInt32(Convert.ToInt32(dradmin.Cells["id"].Value));

                    Int32 _ctgid = 0;
                    string _empid1 = string.Empty;
                    Int32 _Subctgid = 0;
                    decimal _Amount = decimal.Zero;

                    string _Ctgname = string.Empty;
                    _Ctgname = Convert.ToString(dradmin.Cells["MAINCATEGORYNAME"].Value.ToString());

                    string _SubCtgname = string.Empty;
                    _SubCtgname = Convert.ToString(dradmin.Cells["SUBCATG"].Value.ToString());

                    _Amount = decimal.Zero;
                    _Amount = Convert.ToDecimal(dradmin.Cells["AMOUNT"].Value.ToString());

                    _empid1 = Convert.ToString(dradmin.Cells["EMP ID"].Value.ToString());


                    BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
                    bal_pettycash balp = new bal_pettycash();
                    DataTable dtcheck = new DataTable();
                    dtcheck = balp.CheckPettycashCatgexistornot("CheckPettycashCatgexistornot", _Ctgname);
                    if (dtcheck.Rows.Count <= 0)
                    {
                        objp.Categoryname = _Ctgname.ToUpper();
                        objp.Datetime = DateTime.Now;
                        objp.Regid = Common.UserID;

                        try
                        {

                            balp.petteycashcategory_insert("petteycashcategory_insert", objp);
                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                        }
                    }

                    DataTable dtcheck1 = new DataTable();
                    dtcheck1 = balp.CheckPettycashCatgexistornot("CheckPettycashCatgexistornot", _Ctgname);
                    _ctgid = Convert.ToInt32(dtcheck1.Rows[0][0].ToString());
                    objp = new BO_ADD_PETTYCASH();
                    balp = new bal_pettycash();
                    dtcheck = new DataTable();

                    dtcheck = balp.CheckPettycashSubCatgexistornot("CheckPettycashSubCatgexistornot", _SubCtgname, Convert.ToInt32(_ctgid));

                    if (dtcheck.Rows.Count <= 0)
                    {

                        objp.Subcategoryname = _SubCtgname;
                        objp.Categoryid = Convert.ToInt32(_ctgid);

                        objp.Datetime = DateTime.Now;
                        objp.Regid = Common.UserID;

                        try
                        {
                            balp.petteycashsubcategory_insert("petteycashsubcategory_insert", objp);
                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                        }
                    }
                    DataTable dtcheck2 = new DataTable();

                    dtcheck2 = balp.CheckPettycashSubCatgexistornot("CheckPettycashSubCatgexistornot", _SubCtgname, Convert.ToInt32(_ctgid));
                    _Subctgid = Convert.ToInt32(dtcheck2.Rows[0][0].ToString());

                    HR_BAL_ADD_EMPLOYEE bal = new global::HR_BAL_ADD_EMPLOYEE();

                    string _Details = string.Empty;
                    _Details = "AUTO TRANSFER TO PETTY CASH ID #" + _empid1 + " - " + _Ctgname + " FOR THE " + _SubCtgname + "CHARGES OF " + _Amount + " CONFIRMED BY " + Common.Username1;
                    //STAFF FOOD ALLOWANCE FOR THE MONTH OF JANUARY 2017

                    DataTable checkstampingid = new DataTable();

                    checkstampingid = balp.Checktransferemployeeexistornot("Checktransferemployeeexistornot", Convert.ToInt32(_id));
                    if (checkstampingid.Rows.Count == 0)
                    {
                        Int32 _REQUESTID = 0;
                        _REQUESTID = bal.insert_request_AUTOTRANSFER("insert_request_AUTOTRANSFER",
                            Common.UserID, Common.Username1, _ctgid, _empid1, _Details, Convert.ToDecimal(_Amount), _Subctgid, Common.factoryid, Common.InsertBuyerCode("AUTO_TRANSFER_PETTYCASH")
                            , "CASH", _id);

                        bal.UpdateTransferToPettyCashbyStampingChargeID("UpdateTransferToPettyCashbyStampingChargeID", Common.Username1, _REQUESTID, _id);

                    }

                }
                MessageBox.Show("SELECTED PAYMENT TRANSFERED INTO PETTY CASH DATABASE..");

            }
            GetPettyCashPaymentRequest_False();
            GetPettyCashPaymentRequest_True();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new global::HR_BAL_ADD_EMPLOYEE();
            DataTable print = new DataTable();
            string _payemntmode = string.Empty;
            if (radioButton4.Checked == true) { _payemntmode = radioButton4.Text.Trim().ToUpper(); }
            if (radioButton3.Checked == true) { _payemntmode = radioButton3.Text.Trim().ToUpper(); }

            print = bal.NewArrivalApplicant_Print1("VisaRenewal_Print", _payemntmode);
            if (print.Rows.Count > 0)
            {
                rptViewer rpt = new rptViewer();
                rpt.View_Report_Paymentmode("Visa_Renewal_Print", "", print, "L");
                rpt.Show();
            }
            else
            {
                MessageBox.Show("NO PAYMENT CONFIRMATION REQUESTED ");
            }
        }
    }
}
