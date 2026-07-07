using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.payroll
{
    public partial class CreateFoodsAllowance : Form
    {

        public CreateFoodsAllowance()
        {
            InitializeComponent();
        }

        private void CreateFoodsAllowance_Load(object sender, EventArgs e)
        {
            GetFULLMONTHOFFOODALLOWANCE(); GetFULLMONTHOFFOODALLOWANCE_Summary();
            this.WindowState = FormWindowState.Maximized;
        }
        public void GetFULLMONTHOFFOODALLOWANCE_Summary()
        {
            HR_BAL_ADD_EMPLOYEE bal = new global::HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            LBLFOODALLOWANCE_cash.Text = "0";
            dt = bal.GetSummaryOfFoodAllowance("GetSummaryOfFoodAllowance", DateTime.Now.Month, DateTime.Now.Year.ToString());
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    if (dt.Rows[j][1].ToString() == "CASH ON HAND")
                    {
                        LBLFOODALLOWANCE_cash.Text = dt.Rows[j][2].ToString();
                    }
                    else { lblbanktransfer.Text = dt.Rows[j][2].ToString(); }

                }
            }
        }
        public void GetFULLMONTHOFFOODALLOWANCE()
        {
            
            HR_BAL_ADD_EMPLOYEE bal = new global::HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            GvEmpList.DataSource = dt;
            dt = bal.CheckFoodAllowanceCreateOrNot("GetFULLMONTHOFFOODALLOWANCE", DateTime.Now.Month, DateTime.Now.Year.ToString());
            if (dt.Rows.Count > 0)
            {
                GvEmpList.DataSource = dt;
                Common.gridcolor2(GvEmpList);
                lblmonthandyear.Text = Common.GETMONTHS1(DateTime.Now.Month.ToString()) + "/" + DateTime.Now.Year.ToString() + " FOOD ALLOWANCE";

            }
        }

        private void btnClosedFd_Click(object sender, EventArgs e)
        {
            //closed
            //sp:UpdateFoodAllowanceClosed
            HR_BAL_ADD_EMPLOYEE bal = new global::HR_BAL_ADD_EMPLOYEE();

            DataTable dtCHECK = new DataTable();
            dtCHECK = bal.CheckFoodAllowanceCreateOrNot("CHECKUpdateFoodAllowanceClosed", DateTime.Now.Month, DateTime.Now.Year.ToString());
            if (dtCHECK.Rows.Count <= 0)
            {
                bal.UpdateFoodAllowanceClosed("UpdateFoodAllowanceClosed", DateTime.Now.Month, DateTime.Now.Year.ToString(), Common.InsertBuyerCode("FOOD ALLOWANCE"));
                MessageBox.Show(Common.GETMONTHS1(DateTime.Now.Month.ToString()) + "/" + DateTime.Now.Year.ToString() + " FOOD ALLOWANCE CLOSED...");

                //insert_request_FOODALLOWANCE
                string _Details = string.Empty;
                _Details = "STAFF FOOD ALLOWANCE FOR THE MONTH OF " + lblmonthandyear.Text + "";
                //STAFF FOOD ALLOWANCE FOR THE MONTH OF JANUARY 2017
                bal.insert_request_FOODALLOWANCE("insert_request_FOODALLOWANCE", Common.UserID, _Details, Convert.ToDecimal(LBLFOODALLOWANCE_cash.Text.Trim()), Common.factoryid, Common.InsertBuyerCode("INSERT_FOODALLOWANCE"));


                //FoodAllowance
                if (DialogResult.Yes == MessageBox.Show("DO You Want to Print Food Allowance?", "Food Allowance?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    bal = new global::HR_BAL_ADD_EMPLOYEE();
                    DataTable dt = new DataTable();
                    dt = bal.CheckFoodAllowanceCreateOrNot("GetFULLMONTHOFFOODALLOWANCE", DateTime.Now.Month, DateTime.Now.Year.ToString());
                    if (dt.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report_hrmrs_FoodAllownace("FoodAllowance", "", dt, "L");
                        r.Refresh();
                        r.Show();

                    }

                }
            }
            else
            {
                if (DialogResult.Yes == MessageBox.Show("DO You Want to Print Food Allowance?", "Food Allowance?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    bal = new global::HR_BAL_ADD_EMPLOYEE();
                    DataTable dt = new DataTable();
                    dt = bal.CheckFoodAllowanceCreateOrNot("GetFULLMONTHOFFOODALLOWANCE", DateTime.Now.Month, DateTime.Now.Year.ToString());
                    if (dt.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report_hrmrs_FoodAllownace("FoodAllowance", "", dt, "L");
                        r.Refresh();
                        r.Show();

                    }

                }
            }
        }
        private void GvEmpList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
