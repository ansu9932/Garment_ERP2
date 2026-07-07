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
    public partial class AgencyServicesFee : Form
    {
        public AgencyServicesFee()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Insert Agency Services Fee ::

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            obj.AgencyID = Convert.ToInt32(ddlAgencyName.SelectedValue.ToString());
            obj.ServiceName = txtServices.Text.Trim().ToUpper();
            obj.AgencyCharges = Convert.ToDecimal(txtCharges.Text.Trim());
            obj.IsActive = true;
            obj.Datetime = DateTime.Now;
            obj.Regid = Common.UserID;
            obj.CurrencyId = Convert.ToInt32(ddlcurrency.SelectedValue.ToString());
            
            try
            {
                bal.Insert_AgencyFee("Insert_AgencyFee", obj);
                txtCharges.Text = ""; txtServices.Text = "";
                bind_AgencyList();
                bind_AgencyServicesList();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {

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

        private void AgencyServicesFee_Load(object sender, EventArgs e)
        {
            bind_AgencyList();
            bind_AgencyServicesList(); bind_currencyname();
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

            ddlcurrency.DataSource = query1;
            ddlcurrency.DisplayMember = "currencyname";
            ddlcurrency.ValueMember = "currencyid";
            ddlcurrency.Text = "AED";

        }
        private void bind_AgencyServicesList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetDataListOnly_hr("GetAgencyServicesFee");
            if (dt.Rows.Count > 0)
            {
                gvPayemnt.DataSource = dt;
                Common.gridcolor2(gvPayemnt);

            }
        }
    }
}
