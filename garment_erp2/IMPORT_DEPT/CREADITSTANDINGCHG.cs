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
    public partial class CREADITSTANDINGCHG : Form
    {
        public CREADITSTANDINGCHG()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            BO_ADD_IMPORTCLEAR obj = new BO_ADD_IMPORTCLEAR();
            BAL_ADD_IMPORTCLEAR bal = new BAL_ADD_IMPORTCLEAR();

            obj.Jobid = Convert.ToInt32(0);
            obj.Entrydatetime = DateTime.Now;
            obj.CreaditAmt = Convert.ToDecimal(txtcreaditamt.Text.Trim());
            obj.DepositeAmt = decimal.Zero;
            obj.BalanceAmt = Convert.ToDecimal(txtbalamt.Text.Trim());
            obj.Regid = Common.UserID;
            obj.IssubmissionRefund = true;


            try
            {
                bal.InsertDubaiCustomeProcess_CREADIT("InsertDubaiCustomeProcess_CREADIT", obj);
                GetDetails_IsDubaiCustomeFalse();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void GetDetails_IsDubaiCustomeFalse()
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            gvCDRAccountDetails.DataSource = dt;
            dt = bal.GetGoodsImportPlanning("GetdetailsonlyTwo_StandingGurrante");
            gvCDRAccountDetails.DataSource = dt;
            Common.gridcolor2(gvCDRAccountDetails);

            gvCDRAccountDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvCDRAccountDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DataTable dt1 = new DataTable();
            dt1 = bal.GetGoodsImportPlanning("top1GetdetailsonlyTwo_StandingGurrante");
            if (dt1.Rows.Count > 0)
            {
                txtcurrentbalanceamt.Text = dt1.Rows[0]["BALANCEAMT"].ToString();
            }

        }

        private void CREADITSTANDINGCHG_Load(object sender, EventArgs e)
        {
            GetDetails_IsDubaiCustomeFalse();
            txtcreaditamt.Focus();
            txtcreaditamt.SelectAll();
            this.WindowState = FormWindowState.Maximized;
        }

        private void txtcreaditamt_TextChanged(object sender, EventArgs e)
        {
            txtbalamt.Text = "0.00";
            txtbalamt.Text = Convert.ToString(Convert.ToDecimal(txtcurrentbalanceamt.Text) + Convert.ToDecimal(txtcreaditamt.Text));    

        }
    }
}
