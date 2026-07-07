using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Master
{
    public partial class ApplicantExpenceProfile : Form
    {
        public ApplicantExpenceProfile()
        {
            InitializeComponent();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void ApplicantExpenceProfile_Load(object sender, EventArgs e)
        {
            bind_currencyname();
            GetApplicantVisaCategoryList(); GetApplicantExpenceValuationlist();
            GetApplicantExpenceMainCategoryList();
        }
        private void bind_currencyname()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var query1 = (from x in context.currencydetails
                          orderby x.currencyid descending
                          select new
                          {
                              x.currencyid,
                              x.currencyname,
                          }).ToList();

            ddlCurrencyname.DataSource = query1;
            ddlCurrencyname.DisplayMember = "currencyname";
            ddlCurrencyname.ValueMember = "currencyid";
            ddlCurrencyname.Text = "AED";

        }



        private void btnAddCtg_Click(object sender, EventArgs e)
        {
            //Insert :: 
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            obj.ApplicantExpenceCategoryname = txtApplicantCtgname.Text.Trim().ToUpper();
            obj.IsActive = true;
            obj.Datetime = DateTime.Now;
            obj.ApplicantMainCtgID = Convert.ToInt32(ddlMainCategoryList.SelectedValue.ToString());
            
            try
            {
                bal.Insert_VisaApplicantCategory("Insert_VisaApplicantCategory", obj);
                GetApplicantVisaCategoryList();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void GetApplicantVisaCategoryList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getempRecurpmentDetails("GetApplicantVisaCategoryList");

            gvAppExpCtgNameList.DataSource = dt; Common.gridcolor2(gvAppExpCtgNameList);

            if (dt.Rows.Count > 0)
            {
                ddlApplicantExpCtg.DataSource = dt;
                ddlApplicantExpCtg.DisplayMember = "CategoryName";
                ddlApplicantExpCtg.ValueMember = "ApplicatantExpenceCatID";

            }
        }

        private void btnAddExpences_Click(object sender, EventArgs e)
        {
            //Insert :: 
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();

            obj.ApplicatantExpenceCatID = Convert.ToInt32(ddlApplicantExpCtg.SelectedValue.ToString());
            obj.IsActive = true;
            obj.Datetime = DateTime.Now;
            obj.CurrencyId = Convert.ToInt32(ddlCurrencyname.SelectedValue.ToString());
            obj.Value = Convert.ToDecimal(txtAmount.Text.Trim());
            if (rbtCheque.Checked == true) { obj.Paymentcode = rbtCheque.Text.Trim().ToUpper(); }
            if (rtbcash.Checked == true) { obj.Paymentcode = rtbcash.Text.Trim().ToUpper(); }

            try
            {
                bal.Insert_VisaApplicationExpencebyCategorywise("Insert_VisaApplicationExpencebyCategorywise", obj);
                GetApplicantExpenceValuationlist();
                txtAmount.Text = "0";
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void GetApplicantExpenceValuationlist()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getempRecurpmentDetails("GetApplicantExpenceValuationlist");

            gvAppExpProfile.DataSource = dt; Common.gridcolor2(gvAppExpProfile);
            gvAppExpProfile.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvAppExpProfile.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void txtApplicantCtgname_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvAppExpCtgNameList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAddMainCtg_Click(object sender, EventArgs e)
        {
            //Insert_ApplicantExpenceMainCategoryList
            HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();

            obj.MainCategoryName = txtApplicantMainCategoryList.Text.Trim().ToUpper();
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            obj.Regid = Common.UserID;
            try
            {
                bal.Insert_ApplicantExpenceMainCategoryList("Insert_ApplicantExpenceMainCategoryList", obj);
                GetApplicantExpenceMainCategoryList();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void GetApplicantExpenceMainCategoryList()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvApplicantMainCtg.DataSource = dt;
            dt = bal.GetEmployeeList("GetApplicantExpenceMainCategoryList");
            if (dt.Rows.Count > 0)
            {
                gvApplicantMainCtg.DataSource = dt; Common.gridcolor2(gvApplicantMainCtg);

                ddlMainCategoryList.DataSource = dt;
                ddlMainCategoryList.DisplayMember = "MainCategoryName";
                ddlMainCategoryList.ValueMember = "ApplicantMainCtgID";

                GetCategoryListbyMaindID();
            }
        }

        private void txtApplicantMainCategoryList_TextChanged(object sender, EventArgs e)
        {

        }

        private void ddlMainCategoryList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMainCategoryList.SelectedValue.ToString() != "System.Data.DataViewRow")
            {
                GetCategoryListbyMaindID();
            }
        }

        private void GetCategoryListbyMaindID()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            if (ddlMainCategoryList.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                DataTable dt = new DataTable(); gvAppExpCtgNameList.DataSource = dt;
                dt = bal.GetCategoryListbyMaindID("GetCategoryListbyMaindID", Convert.ToInt32(ddlMainCategoryList.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    gvAppExpCtgNameList.DataSource = dt;
                    Common.gridcolor2(gvAppExpCtgNameList);
                }
            }
        }
        private void GetApplicantExpenceValuationlistbyMainCtgID()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            gvAppExpProfile.DataSource = dt; dt = bal.GetApplicantExpenceValuationlistbyMainCtgID("GetApplicantExpenceValuationlistbyMainCtgID", Convert.ToInt32(ddlApplicantExpCtg.SelectedValue.ToString()));

            gvAppExpProfile.DataSource = dt; Common.gridcolor2(gvAppExpProfile);
            gvAppExpProfile.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

        }
        private void ddlApplicantExpCtg_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlApplicantExpCtg.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GetApplicantExpenceValuationlistbyMainCtgID();
            }
        }

        private void gvAppExpProfile_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvAppExpCtgNameList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvApplicantMainCtg_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
