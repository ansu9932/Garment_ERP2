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

namespace garment_erp2.IMPORT_DEPT
{
    public partial class ImportDepositEntryForm : Form
    {
        public Int32 _JobID = 0;
        public ImportDepositEntryForm()
        {
            InitializeComponent();
        }

        private void btnbackjoblist_Click(object sender, EventArgs e)
        {
            ImportEClearanceBillDeposit a = new IMPORT_DEPT.ImportEClearanceBillDeposit();
            a.Show();
            this.Close();
        }

        private void ImportDepositEntryForm_Load(object sender, EventArgs e)
        {
            LBLJOBID1.Text = _JobID.ToString();
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable GetCreaditAmt = new DataTable();
            GetCreaditAmt = bal.GetGoodsImportPlanning("GetAccountCreaditbyDubaiCustome");
            DataTable GetCreaditAmt1 = new DataTable();
            GetCreaditAmt1 = bal.GetGoodsImportPlanning("GetAccountBalancebyDubaiCustome");
            string _msg = string.Empty;
            _msg = "Creadit Amout On  " + GetCreaditAmt.Rows[0]["Entry Dt"].ToString() + "by " + GetCreaditAmt.Rows[0]["username"].ToString();
            if (GetCreaditAmt.Rows.Count > 0)
            {
                txtCreaditAmt.Text = GetCreaditAmt.Rows[0]["CreaditAmt"].ToString();
                txtCreaditAmt.ReadOnly = true;
                txtBalanceAmt.ReadOnly = true;
                lblcreaditmsg.Text = _msg.ToUpper();
                txtcurrentbal.Text= GetCreaditAmt1.Rows[0]["BalanceAmt"].ToString();
            }
            DataTable dt = new DataTable();
            dt = bal.GetImportCleardetailsbyJobID("CheckGoodsCDRUPdateORnotbyJOBID", Convert.ToInt32(LBLJOBID1.Text.Trim()));

            LBLJOBID.Text = "";
            LBLJOBID.Text = "JOB ID # " + _JobID + "Row Material Details...";
            if (dt.Rows.Count > 0)
            {
                lblcontainerno.Text = dt.Rows[0]["containerno"].ToString().ToUpper();
                lblcontainertype.Text = dt.Rows[0]["containertype"].ToString().ToUpper();
                lbletadate.Text = dt.Rows[0]["GoodsClearDate"].ToString().ToUpper();
                lbljobdate.Text = dt.Rows[0]["Entry Datetime"].ToString().ToUpper();
                lblpickdt.Text = dt.Rows[0]["Pick by WhomeLocation"].ToString().ToUpper();

                DataTable dt1 = new DataTable();
                dt1 = bal.GetImportCleardetailsbyJobID("CheckRecordDubaiCustomebyJobID", Convert.ToInt32(LBLJOBID1.Text.Trim()));
                gvjobdetails.DataSource = dt1;
                Common.gridcolor2(gvjobdetails);

                DataTable dt11 = new DataTable();
                dt11 = bal.GetImportCleardetailsbyJobID("GetCDRDetailsbyJOBID_Chg", Convert.ToInt32(LBLJOBID1.Text.Trim()));
                gvCDRAccountDetails.DataSource = dt11;
                Common.gridcolor2(gvCDRAccountDetails);

                GetAllDetailsCDRByJID();

            }
            this.WindowState = FormWindowState.Maximized;
        }

        private void GetAllDetailsCDRByJID()
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetImportCleardetailsbyJobID("GetAllDetailsCDRByJID", Convert.ToInt32(LBLJOBID1.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                gvCDRAccountDetails.DataSource = dt;
                Common.gridcolor2(gvCDRAccountDetails);
                gvCDRAccountDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvCDRAccountDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //InsertDubaiCustomeProcess
            BO_ADD_IMPORTCLEAR obj = new BO_ADD_IMPORTCLEAR();
            BAL_ADD_IMPORTCLEAR bal = new BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetImportCleardetailsbyJobID("CheckRecordDubaiCustomebyJobID", Convert.ToInt32(LBLJOBID1.Text.Trim()));
            if (dt.Rows.Count <= 0)
            {

                obj.Jobid = Convert.ToInt32(LBLJOBID1.Text.Trim());
                obj.Billofentrydate = Convert.ToDateTime(dtpBillOfEntryDate.Text.Trim());
                obj.Entrydatetime = DateTime.Now;
                obj.CreaditAmt = decimal.Zero;
                obj.DepositeAmt = Convert.ToDecimal(txtCharges.Text.Trim());
                obj.BalanceAmt = Convert.ToDecimal(txtBalanceAmt.Text.Trim());
                obj.Regid = Common.UserID;
                obj.IssubmissionRefund = false;
                try
                {
                    bal.InsertDubaiCustomeProcess("InsertDubaiCustomeProcess", obj);
                    txtCharges.Text = "0";
                    txtBalanceAmt.Text = "0";
                    txtCreaditAmt.Text = "0";

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
            else
            {
                gvjobdetails.DataSource = dt;
                Common.gridcolor2(gvjobdetails);
                gvjobdetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvjobdetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                MessageBox.Show("Selected JOB ID Already Deposite Amt ,Please Check Record...!");

            }
        }

        private void txtCharges_TextChanged(object sender, EventArgs e)
        {
            txtBalanceAmt.Text = "0";
            txtBalanceAmt.Text = Convert.ToString(Convert.ToDecimal(txtcurrentbal.Text.Trim())- Convert.ToDecimal(txtCharges.Text.Trim()));
            if(Convert.ToDecimal(txtBalanceAmt.Text) < 0)
            {
                MessageBox.Show("Balance Amt Non-Nagative , Not Allowed...!");
                txtCharges.Focus();
                txtCharges.SelectAll();
                txtBalanceAmt.ReadOnly = true;
            }
        }
    }
}
