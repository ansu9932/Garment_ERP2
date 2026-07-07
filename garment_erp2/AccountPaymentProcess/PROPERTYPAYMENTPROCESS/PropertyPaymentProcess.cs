using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.PROPERTYPAYMENTPROCESS
{
    public partial class PropertyPaymentProcess : Form
    {
        public PropertyPaymentProcess()
        {
            InitializeComponent();
        }

        private void PropertyPaymentProcess_Load(object sender, EventArgs e)
        {
            GetCategoryDetailsby();
            BIND_BANKNAME(); GetPaymentNumber();
            GetPettyCashPaymentRequest_False();
            GetPettyCashPaymentRequest_True();
            this.WindowState = FormWindowState.Maximized;
        }

        public void GetPettyCashPaymentRequest_False()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable(); gvExpence.DataSource = dt;

            string _Paymenttype = string.Empty;

            dt = balacc.GetPropertyReal_EstatePropertyPaymentProcess_Maintance_FALSE("GetPropertyReal_EstatePropertyPaymentProcess_Maintance_FALSE");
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
        public void GetPettyCashPaymentRequest_True()
        {
             
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvPaymentVC.DataSource = dt;
                dt = balacc.GetPropertyReal_EstatePropertyPaymentProcess_Maintance_FALSE("GetPropertyReal_EstatePropertyPaymentProcess_Maintance_TRUE");
                gvPaymentVC.DataSource = dt;
                Common.gridcolor2(gvPaymentVC);
                gvPaymentVC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

        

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
            
            LBLTTLAMT.Text = "0"; TXT_TOTALCHARGES.Text = "0";
            foreach (DataGridViewRow dradmin in gvPaymentVC.Rows)
            {
                if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                {

                    dtSum = balacc.GetPropertyReal_EstatePropertyPaymentProcess_Maintance_FALSE("GetPropertyPaymentRequest_True_Sum");
                    if (dtSum.Rows.Count > 0)
                    {
                        LBLTTLAMT.Text = Convert.ToString(Convert.ToDecimal(LBLTTLAMT.Text.Trim()) + Convert.ToDecimal(dtSum.Rows[0][0].ToString()));
                        TXT_TOTALCHARGES.Text = Convert.ToString(Convert.ToDecimal(TXT_TOTALCHARGES.Text.Trim()) + Convert.ToDecimal(dtSum.Rows[0][0].ToString()));

                    }

                }
            }



        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();

            foreach (DataGridViewRow dradmin in gvExpence.Rows)
            {
                if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                {
                    Int32 _REQUESTID = Convert.ToInt32(dradmin.Cells["ID"].Value);
                    bal.UpdatePaymentStatus_RealEstate("UpdatePaymentStatus", DateTime.Now, _REQUESTID, Common.Username1);

                }
            }
            GetPettyCashPaymentRequest_False();
            GetPettyCashPaymentRequest_True();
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
                dt = bal.InsertPaymentEMT("InsertRealEstate_Maintance", txtPaymentCode.Text.Trim(), Common.factoryid, Convert.ToInt32(ddlbank.SelectedValue.ToString()), _paymenttype, DateTime.Now, txtCurrency.Text.Trim(), txtNarration.Text.Trim().ToUpper(), Common.UserID, _ChequeNo, _CheqDate, Convert.ToInt32(lblPiD.Text.Trim()));
                _Pid = Convert.ToInt32(dt.Rows[0][0].ToString());


                foreach (DataGridViewRow dradmin in gvPaymentVC.Rows)
                {
                    if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                    {
                        lblPettycashID.Text = dradmin.Cells["ID"].Value.ToString();
                        Int32 _Pymd = Convert.ToInt32(lblPettycashID.Text.Trim());
                        bal.Update_RealEstate_Payment("Update_RealEstate_Payment", Convert.ToInt32(lblPettycashID.Text.Trim()), _Pid);
                    }
                }

                GetPettyCashPaymentRequest_False();
                GetPettyCashPaymentRequest_True();

                DataTable dtprint = new DataTable();
                dtprint = bal.GetPaidListByPID_Realestate("GetPropertyReal_EstatePropertyPaymentProcess_Maintance_Payment", _Pid);

                rptViewer rpt = new rptViewer();
                rpt.View_Report_Paymentmode("Payment_RealEstate", "", dtprint, "L");
                rpt.Show();
                pnlPayment.Visible = false;
            }
            else
            {
                MessageBox.Show("pLEASE Check Total Charges ...!");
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

        private void gvExpence_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvExpence.IsCurrentCellDirty)
            {
                gvExpence.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlPayment.Visible = false;
        }
    }
}
