using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.MACHINERY_CHART
{
    public partial class GetMachineryPartStockList : Form
    {
        public GetMachineryPartStockList()
        {
            InitializeComponent();
        }
        private void GETMACHINEDETAILS(Int32 _MACHINEID)
        {
            //getmachinedetailsbyid
            GvStockLst.Columns.Clear();
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            GvStockLst.DataSource = dt;
            dt = balm.getmachinedetailsbyid("GetDetailsbyID", _MACHINEID);

            GvStockLst.DataSource = dt; DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            GvStockLst.Columns.Add(btn);
            btn.HeaderText = "Issued";
            btn.Text = "RdyToIssied";
            btn.Name = "btnIssued";
            btn.Width = 120;
            btn.UseColumnTextForButtonValue = true;


            Common.gridcolor2(GvStockLst);

        }
        private void bind_dropboxbrandname()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.GETBRANDDETAILS("bind_brandname");
            ddlbrand_pur.DataSource = dt;
            ddlbrand_pur.DisplayMember = "brandname";
            ddlbrand_pur.ValueMember = "bid";


        }
        public void bind_brandnametype_dropbox()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            if (ddlbrand_pur.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = balm.GETBRANDDETAILSandtypebyid("GETBRANDDETAILSandtypebyid", Convert.ToInt32(ddlbrand_pur.SelectedValue.ToString()));
                ddlbrandtype_pur.DataSource = dt;
                ddlbrandtype_pur.DisplayMember = "BrandType";
                ddlbrandtype_pur.ValueMember = "machinetypeid";

                GETMACHINEDETAILS(Convert.ToInt32(ddlbrandtype_pur.SelectedValue.ToString()));

            }
        }
        private void GetMachineryPartStockList_Load(object sender, EventArgs e)
        {
            bind_dropboxbrandname();
            bind_brandnametype_dropbox(); 
            if (ddlbrandtype_pur.SelectedValue != null)
            {
                GETMACHINEDETAILS(Convert.ToInt32(ddlbrandtype_pur.SelectedValue.ToString()));
            }

            //getmachinepurchasedetailsONLY();
        }
        private void getmachinepurchasedetailsONLY()
        {
            GvStockLst.Columns.Clear();
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.GETBRANDDETAILS("getmachinepurchasedetailsONLY");
            GvStockLst.DataSource = dt;
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            GvStockLst.Columns.Add(btn);
            btn.HeaderText = "Issued";
            btn.Text = "RdyToIssied";
            btn.Name = "btnIssued";
            btn.Width = 120;
            btn.UseColumnTextForButtonValue = true;

            Common.gridcolor2(GvStockLst);

        }

        private void ddlbrand_pur_SelectedIndexChanged(object sender, EventArgs e)
        {
            bind_brandnametype_dropbox();
        }

        private void ddlbrand_pur_SelectedValueChanged(object sender, EventArgs e)
        {
            bind_brandnametype_dropbox();
        }

        private void ddlbrandtype_pur_SelectedIndexChanged(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            GvStockLst.DataSource = dt;
            if (ddlbrandtype_pur.SelectedValue.ToString() != "System.Data.DataRowView" && ddlbrandtype_pur.SelectedValue.ToString() != "")
            {
                GETMACHINEDETAILS(Convert.ToInt32(ddlbrandtype_pur.SelectedValue.ToString()));

            }
        }

        private void GvStockLst_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
