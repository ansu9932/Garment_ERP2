using garment_erp2.App_Code.BAL;
using garment_erp2.App_Code.BO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.IMPORT_DEPT
{
    public partial class CDRACCOUNTCREADIT : Form
    {
        public CDRACCOUNTCREADIT()
        {
            InitializeComponent();
        }
        private void BindCDRCategoryname()
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetGoodsImportPlanning("BindCDRCategoryname");
            DataTable dt1 = new DataTable();
            dt1 = bal.GetGoodsImportPlanning("GETLAST2ROWDETAILSONLY_cdr");
            if (dt.Rows.Count > 0)
            {
                ddlBillofentryCtgname.DataSource = dt;
                ddlBillofentryCtgname.DisplayMember = "billofentrycategoryname";
                ddlBillofentryCtgname.ValueMember = "billofentrycategoryid";
                gvCDRAccountDetails.DataSource = dt1;
                Common.gridcolor2(gvCDRAccountDetails);
                gvCDRAccountDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvCDRAccountDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
        }
        public bool ValidationCreaditCDRAccount()
        {
            bool _Flage = true;
            if (txtcreaditamt.Text == "")
            {
                MessageBox.Show("REQUIRED CREADIT AMT!");
                txtcreaditamt.Focus();
                _Flage = false;
            }
            else if (txttallyno.Text == "")
            {
                MessageBox.Show("REQUIRED Tally No!");
                txttallyno.Focus();
                _Flage = false;
            }
            else if (txtcheckquno.Text == "")
            {
                MessageBox.Show("REQUIRED Cheque No!");
                txttallyno.Focus();
                _Flage = false;
            }

            else if (Convert.ToDecimal(txtcreaditamt.Text) <= 0)
            {
                MessageBox.Show("CREADIT AMOUNT MUST BE GREATHER THAN ZERO..!");
                _Flage = false;
            }
            return _Flage;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            BO_ADD_IMPORTCLEAR obj = new App_Code.BO.BO_ADD_IMPORTCLEAR();

            if (ValidationCreaditCDRAccount().Equals(true))
            {
                obj.Jobid = Convert.ToInt32(0);
                obj.EntryDate = DateTime.Now;
                obj.Billofentrycategoryid = Convert.ToInt32(ddlBillofentryCtgname.SelectedValue.ToString());
                obj.Charges = decimal.Zero;
                obj.CreaditAmt = Convert.ToDecimal(txtcreaditamt.Text.Trim());
                obj.BalanceAmt = Convert.ToDecimal(txtbalamt.Text.Trim());
                obj.Regid = Common.UserID;
                obj.Tallyno = txttallyno.Text.Trim().ToUpper();
                obj.Chequeno = txtcheckquno.Text.Trim().ToUpper();

                try
                {
                    bal.InsertAccountCDR_CREADIT("InsertAccountCDR_CREADIT", obj);
                    BindCDRCategoryname();
                    Clear();
                    MessageBox.Show("DATA ENTER SUCCESSFULLY...");
                }
                catch (Exception EXP)
                {
                    MessageBox.Show(EXP.Message);
                }
            }
        }

        private void Clear()
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            txtcurrentbalanceamt.Text = "0";
            DataTable getbalanceamt = new DataTable();
            getbalanceamt = bal.GetGoodsImportPlanning("GetBalanceAmtCDRDesc");
            decimal _balamt = decimal.Zero;
            if (getbalanceamt.Rows.Count > 0)
            {

                _balamt = Convert.ToDecimal(getbalanceamt.Rows[0]["balanceAmt"].ToString()) + Convert.ToDecimal(txtcreaditamt.Text.Trim());
                txtcurrentbalanceamt.Text = _balamt.ToString();

            }

            txtbalamt.Text = txtcurrentbalanceamt.Text;
            txtcheckquno.Text = string.Empty;
            txttallyno.Text = string.Empty;
            txtcreaditamt.Text = "0";


        }
        

        private void txtcurrentbalanceamt_TextChanged(object sender, EventArgs e)
        {

        }

        private void CDRACCOUNTCREADIT_Load(object sender, EventArgs e)
        {
            BindCDRCategoryname();
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            txtcurrentbalanceamt.Text = "0";
            txtcreaditamt.Text = "0";
            DataTable getbalanceamt = new DataTable();
            getbalanceamt = bal.GetGoodsImportPlanning("GetBalanceAmtCDRDesc");
            decimal _balamt = decimal.Zero;
            if (getbalanceamt.Rows.Count > 0)
            {

                _balamt = Convert.ToDecimal(getbalanceamt.Rows[0]["balanceAmt"].ToString()) + Convert.ToDecimal(txtcreaditamt.Text.Trim());
                txtcurrentbalanceamt.Text = _balamt.ToString();
                txtcreaditamt.Text = "0";
                txtbalamt.Text = Convert.ToString(Convert.ToDecimal(txtcurrentbalanceamt.Text.Trim()) + Convert.ToDecimal(txtcreaditamt.Text));

            }
        }

        private void txtcreaditamt_TextChanged(object sender, EventArgs e)
        {


            txtbalamt.Text = Convert.ToString(Convert.ToDecimal(txtcurrentbalanceamt.Text.Trim()) + Convert.ToDecimal(txtcreaditamt.Text));

        }
    }
}
