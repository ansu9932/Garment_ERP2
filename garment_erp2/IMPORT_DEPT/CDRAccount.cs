using garment_erp2.App_Code.BAL;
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
    public partial class CDRAccount : Form
    {
        public Int32 _JobID = 0;
        public CDRAccount()
        {
            InitializeComponent();
        }

        private void btnbackjoblist_Click(object sender, EventArgs e)
        {
            IMPORTCLEARANCECDRACCOUNT a = new IMPORT_DEPT.IMPORTCLEARANCECDRACCOUNT();
            a.Show();
            this.Close();
        }

        private void CDRAccount_Load(object sender, EventArgs e)
        {
            BindCDRCategoryname();
            LBLJOBID1.Text = _JobID.ToString();
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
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
                dt1 = bal.GetImportCleardetailsbyJobID("GetCDRDetailsbyJOBID", Convert.ToInt32(LBLJOBID1.Text.Trim()));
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

        private void BindCDRCategoryname()
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetGoodsImportPlanning("BindCDRCategoryname");
            if (dt.Rows.Count > 0)
            {
                ddlBillofentryCtgname.DataSource = dt;
                ddlBillofentryCtgname.DisplayMember = "billofentrycategoryname";
                ddlBillofentryCtgname.ValueMember = "billofentrycategoryid";
                
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //InsertAccountCDR

            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            BO_ADD_IMPORTCLEAR obj = new App_Code.BO.BO_ADD_IMPORTCLEAR();

            DataTable getbalanceamt = new DataTable();
            getbalanceamt = bal.GetGoodsImportPlanning("GetBalanceAmtCDRDesc");
            decimal _balamt = decimal.Zero;
            if (getbalanceamt.Rows.Count > 0)
            {

                _balamt = Convert.ToDecimal(getbalanceamt.Rows[0]["balanceAmt"].ToString()) - Convert.ToDecimal(TXTCHARGES.Text.Trim());
                if (_balamt > 0)
                {
                    obj.Jobid = Convert.ToInt32(LBLJOBID1.Text.Trim());
                    obj.EntryDate = DateTime.Now;
                    obj.Billofentrydate = Convert.ToDateTime(dtpBillOfEntryDate.Text.Trim());
                    obj.Billofentrycategoryid = Convert.ToInt32(ddlBillofentryCtgname.SelectedValue.ToString());
                    obj.Charges = Convert.ToDecimal(TXTCHARGES.Text.Trim());
                    obj.CreaditAmt = decimal.Zero;
                    obj.BalanceAmt = _balamt;
                    obj.Regid = Common.UserID;

                    try
                    {
                        bal.InsertAccountCDR("InsertAccountCDR", obj);

                        if (CHKDUTYUPDATE.Checked == true)
                        {
                            //UPDATEDIRECTSTERLINGCHGBYJOBID
                            bal.UPDATEDIRECTSTERLINGCHGBYJOBID("UPDATEDIRECTSTERLINGCHGBYJOBID", Convert.ToInt32(LBLJOBID1.Text.Trim()));
                        }
                        GetAllDetailsCDRByJID();
                        BindCDRCategoryname();
                        TXTCHARGES.Text = "";
                    }
                    catch (Exception EXP)
                    {
                        MessageBox.Show(EXP.Message);
                    }
                }
                else
                {
                    MessageBox.Show("NOT ALLOWED TO SUBMIT....!,PLEASE CHECK CASH BOOK FOR CDR ACCOUNT BALANCE AMT...");
                    TXTCHARGES.Focus();
                }
            }
            else
            {
                MessageBox.Show("NOT ALLOWED TO SUBMIT....!,PLEASE CHECK CASH BOOK FOR CDR ACCOUNT...");
                TXTCHARGES.Focus();
            }
        }

        private void GetAllDetailsCDRByJID()
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetImportCleardetailsbyJobID("GetAllDetailsCDRByJID", Convert.ToInt32(LBLJOBID1.Text.Trim()));
            if(dt.Rows.Count > 0)
            {
                gvCDRAccountDetails.DataSource = dt;
                Common.gridcolor2(gvCDRAccountDetails);
                gvCDRAccountDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvCDRAccountDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }
        }
    }
}
