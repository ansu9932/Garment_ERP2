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
    public partial class AgencyPayemnt : Form
    {
        public AgencyPayemnt()
        {
            InitializeComponent();
        }

        private void AgencyPayemnt_Load(object sender, EventArgs e)
        {
            bind_AgencyList(); bind_AgencyPaymentList();

        }
        private void bind_AgencyPaymentList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetDataListOnly_hr("GetAgencyPayemntList");
            if (dt.Rows.Count > 0)
            {
                gvPayemnt.DataSource = dt;
                Common.gridcolor2(gvPayemnt);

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
            obj.Payemnt = txtPayemnt.Text.Trim().ToUpper();
            obj.IsActive = true;
            obj.Datetime = DateTime.Now;
            obj.Regid = Common.UserID;

            try
            {
                bal.Insert_PayemntList("Insert_PayemntList", obj);
                txtPayemnt.Text = "";
                bind_AgencyList();
                bind_AgencyPaymentList();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void ddlAgencyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable(); gvPayemnt.DataSource = dt;

            if (ddlAgencyName.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = bal.GetAgencyPayemntListbyID("GetAgencyPayemntListbyID", Convert.ToInt32(ddlAgencyName.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    gvPayemnt.DataSource = dt;
                    Common.gridcolor2(gvPayemnt);

                }
            }
        }

    }
}
