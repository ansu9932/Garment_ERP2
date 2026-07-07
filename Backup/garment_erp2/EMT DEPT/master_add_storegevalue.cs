using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class master_add_storegevalue : Form
    {
        public master_add_storegevalue()
        {
            InitializeComponent();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            BO_MASTERCHART objm = new BO_MASTERCHART();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();

            objm.Serviceprovidername = txtserviceprovidername.Text.Trim().ToUpper();
            objm.Contactperson = TXTCONTACTPERSONNAME.Text.Trim().ToUpper();
            objm.Emailid = txtemailid.Text.Trim().ToUpper();
            objm.Address = txtaddress.Text.Trim().ToUpper();
            objm.Website = txtwebsite.Text.Trim().ToUpper();
            objm.ISACTIVE = true;

            try
            {
                balm.INSER_SERVICEPROVIDERPROFILE("INSER_SERVICEPROVIDERPROFILE", objm);
                BIND_SERVICEPROVIDERPROFILE();
                BIND_SERVICEPROVIDERNAME();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);

            }
        }

        private void BIND_SERVICEPROVIDERPROFILE()
        {
            BO_MASTERCHART objm = new BO_MASTERCHART();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = balm.getserviceprovidername("getserviceprovidername");
            if (dt.Rows.Count > 0)
            {
                GVSERVICEPROVIDER.DataSource = dt;
                Common.gridcolor2(GVSERVICEPROVIDER);
            }

        }

        private void master_add_storegevalue_Load(object sender, EventArgs e)
        {
            BIND_SERVICEPROVIDERPROFILE(); BIND_TASKPROFILE();
            BIND_SERVICEPROVIDERNAME(); BIND_SERVICEPROVIDERNAME();
        }

        private void BIND_SERVICEPROVIDERNAME()
        {
            BO_MASTERCHART objm = new BO_MASTERCHART();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = balm.getserviceprovidername("getserviceprovidername");
            if (dt.Rows.Count > 0)
            {
                ddlserviceprovidername.DataSource = dt;
                ddlserviceprovidername.DisplayMember = "serviceprovidername";
                ddlserviceprovidername.ValueMember = "serviceproviderid";
            }


        }

        private void btnaddtask_Click(object sender, EventArgs e)
        {
            BO_MASTERCHART objm = new BO_MASTERCHART();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();

            objm.Serviceproviderid = Convert.ToInt32(ddlserviceprovidername.SelectedValue.ToString());
            objm.Tasktype = ddltasktype.Text.Trim().ToUpper();
            objm.Unitprice = Convert.ToDecimal(txtunitprice.Text.Trim().ToUpper());
            objm.Pricevaliditytime = Convert.ToString(Convert.ToDateTime(dtppricevaliditydate.Text.Trim()).ToString("dd/MMM/yyyy"));
            objm.REGID = Common.UserID;
            objm.ISACTIVE = true;

            try
            {
                balm.INSERT_TASKDETAILS("INSERT_TASKDETAILS", objm);
                BIND_TASKPROFILE();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);

            }
        }

        private void BIND_TASKPROFILE()
        {
            BO_MASTERCHART objm = new BO_MASTERCHART();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = balm.getserviceprovidername("gettaskdetails");
            if (dt.Rows.Count > 0)
            {
                gvtaskdetails.DataSource = dt;
                DataGridViewButtonColumn btn111 = new DataGridViewButtonColumn();

                gvtaskdetails.Columns.Add(btn111);
                btn111.HeaderText = "UPDATE";
                btn111.Text = "UPDATE";
                btn111.Name = "btnshowdetails11";
                btn111.UseColumnTextForButtonValue = true;

                Common.gridcolor2(gvtaskdetails);
            }

        }

        private void gvtaskdetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvtaskdetails.Columns["btnshowdetails11"].Index && e.RowIndex >= 0)
            {
                Int32 _TASKID = 0;
                _TASKID = Convert.ToInt32(gvtaskdetails["TASKID", e.RowIndex].Value.ToString().Trim().ToString());


                string _pricevaliditydate = string.Empty;
                _pricevaliditydate = Convert.ToString(gvtaskdetails["PRICEVALIDITYDATE", e.RowIndex].Value.ToString().Trim().ToString());

                BAL_MASTERCHART balm = new BAL_MASTERCHART();
                balm.updatepricevaliditybytaskid("updatepricevaliditybytaskid", _TASKID, _pricevaliditydate);
            }
        }
    }
}
