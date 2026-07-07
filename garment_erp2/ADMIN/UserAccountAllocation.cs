using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class UserAccountAllocation : Form
    {
        public UserAccountAllocation()
        {
            InitializeComponent();
        }

        private void btnweekclosing_Click(object sender, EventArgs e)
        {

        }

        private void UserAccountAllocation_Load(object sender, EventArgs e)
        {
            BIND_Companylist();
            BIND_Username();
            BIND_BRANDNAMEbycompanyid();
            GetUserWiseBrandListbyregid();
        }

        private void GetUserWiseBrandListbyregid()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            gvuserwisebrandlist.DataSource = dt;
            if (ddlusername.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = bal.GetUserWiseBrandListbyregid("GetUserWiseBrandListbyregid", Convert.ToInt32(ddlusername.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    gvuserwisebrandlist.DataSource = dt;
                    Common.gridcolor2(gvuserwisebrandlist);
                }
            }
        }

        private void BIND_BRANDNAMEbycompanyid()
        {
            if (ddlcompanylist.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
                HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
                DataTable dt = new DataTable();
                obj.Companyid = Convert.ToInt32(ddlcompanylist.SelectedValue.ToString());
                dt = bal.GetBrandProfilebycompanyid("GetBrandProfilebycompanyid", obj);
                if (dt.Rows.Count > 0)
                {
                    gvbrandlistbycompanyid.DataSource = dt;
                    Common.gridcolor2(gvbrandlistbycompanyid);
                }
            }
        }
        private void BIND_Companylist()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCompanyList("GetCompanyList");
            if (dt.Rows.Count > 0)
            {
                ddlcompanylist.DataSource = dt;
                ddlcompanylist.DisplayMember = "COMPANYNAME";
                ddlcompanylist.ValueMember = "COMPANYID";
            }

        }

        private void BIND_Username()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCompanyList("GetUserListonlymerch");
            if (dt.Rows.Count > 0)
            {

                ddlusername.DataSource = dt;
                ddlusername.DisplayMember = "username";
                ddlusername.ValueMember = "regid";

            }

        }

        private void btnallocation_Click(object sender, EventArgs e)
        {

        }

        private void gvbrandname_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ddlcompanylist_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlcompanylist.SelectedValue.ToString() != "System.Data.DataRowView" || ddlcompanylist.SelectedValue.ToString() != "null")
            {
                BIND_BRANDNAMEbycompanyid();
            }
        }

        private void ddlusername_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlusername.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GetUserWiseBrandListbyregid();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            foreach (DataGridViewRow dr in gvbrandlistbycompanyid.Rows)
            {
                if (dr.Cells[0].Value != null)
                {

                    obj.Regid = Convert.ToInt32(ddlusername.SelectedValue.ToString());
                    obj.Brandid = Convert.ToInt32(dr.Cells["brandid"].Value.ToString());
                    obj.Datetime = DateTime.Now;
                    obj.IsActive = true;
                    obj.Allocationusername = Common.username1;
                    try
                    {
                        bal.Insert_UserWiseAllocation("Insert_UserWiseAllocation", obj);

                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
            MessageBox.Show("Data Update Successfully..!");
            BIND_BRANDNAMEbycompanyid(); BIND_Username();
            BIND_Companylist();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvbrandlistbycompanyid.Rows)
            {
                dr.Cells[0].Value = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvbrandlistbycompanyid.Rows)
            {
                dr.Cells[0].Value = false;
            }
        }

    }
}
