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
    public partial class AgencyTermsandConditionList : Form
    {
        public AgencyTermsandConditionList()
        {
            InitializeComponent();
        }

        private void AgencyTermsandConditionList_Load(object sender, EventArgs e)
        {
            bind_AgencyList();
            bind_AgencyTermsAndCondition();
        }

        private void bind_AgencyTermsAndCondition()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetDataListOnly_hr("GetAgencyTermsAndConditionList");
            if (dt.Rows.Count > 0)
            {
                gvAgencyTermsCondition.DataSource = dt;
                Common.gridcolor2(gvAgencyTermsCondition);

            }
        }

        private void bind_AgencyList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetDataListOnly_hr("getAgencyList");
            if (dt.Rows.Count > 0)
            {
                ddlAgencyName.DataSource = dt;
                ddlAgencyName.DisplayMember = "Agencyname";
                ddlAgencyName.ValueMember = "AgencyID";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Insert Agency Terms And Condition 

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            obj.AgencyID = Convert.ToInt32(ddlAgencyName.SelectedValue.ToString());
            obj.AgencyTermsAndCondition = txtTermsAndCondition.Text.Trim().ToUpper();
            obj.IsActive = true;
            obj.Datetime = DateTime.Now;
            obj.Regid = Common.UserID;

            try
            {
                bal.Insert_AgencyTerms("Insert_AgencyTerms", obj);
                txtTermsAndCondition.Text = "";
                bind_AgencyList();
                bind_AgencyTermsAndCondition();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void ddlAgencyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable(); gvAgencyTermsCondition.DataSource = dt;
                  
            if (ddlAgencyName.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = bal.GetAgencyTermsAndConditionListBYID("GetAgencyTermsAndConditionListBYID", Convert.ToInt32(ddlAgencyName.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    gvAgencyTermsCondition.DataSource = dt;
                    Common.gridcolor2(gvAgencyTermsCondition);

                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTermsAndCondition.Text = "";
            bind_AgencyList();
            bind_AgencyTermsAndCondition();
        }
    }
}
