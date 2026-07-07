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
    public partial class MACHINERYDETAILS : Form
    {
        public MACHINERYDETAILS()
        {
            InitializeComponent();
        }

        private void gvbrandname_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void MACHINERYDETAILS_Load(object sender, EventArgs e)
        {
            bind_dropboxbrandname();
            bind_brandnametype_dropbox(); bind_fcyname_machinery();
            if (ddlbrandtype_pur.SelectedValue != null)
            {
                GETMACHINEDETAILS(Convert.ToInt32(ddlbrandtype_pur.SelectedValue.ToString()));
            }
        }

        private void GETMACHINEDETAILS(Int32 _MACHINEID)
        {
            //getmachinedetailsbyid

            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.getmachinedetailsbyid("getmachinedetailsbyid", _MACHINEID);

            gvmachinedetails.DataSource = dt;
            Common.gridcolor2(gvmachinedetails);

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
        public void bind_fcyname_machinery()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            dt = balm.GETBRANDDETAILSandtype("bind_fcyname_machinery");
            ddlfcynameTo.DataSource = dt;
            ddlfcynameTo.DisplayMember = "factoryname";
            ddlfcynameTo.ValueMember = "fcyid";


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

            }
        }

        private void rbttransfer_CheckedChanged(object sender, EventArgs e)
        {
            gvmachinedetails.Columns.Clear();
            if (rbttransfer.Checked == true)
            {
                BO_Add_machinery objm = new BO_Add_machinery();
                BAL_Add_machinery balm = new BAL_Add_machinery();
                DataTable dt = new DataTable();

                dt = balm.getmachinedetailsbyid("getmachinedetailsbyid", Convert.ToInt32(ddlbrandtype_pur.SelectedValue.ToString()));

                gvmachinedetails.DataSource = dt;
                Common.gridcolor2(gvmachinedetails);

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvmachinedetails.Columns.Add(btn1);
                btn1.HeaderText = rbttransfer.Text.Trim().ToUpper();
                btn1.Text = rbttransfer.Text.Trim();
                btn1.Name = "btntransfer";
                btn1.Width = 200;
                btn1.UseColumnTextForButtonValue = true;

            }
        }

        private void rbtsale_CheckedChanged(object sender, EventArgs e)
        {
            gvmachinedetails.Columns.Clear();
            if (rbtsale.Checked == true)
            {
                BO_Add_machinery objm = new BO_Add_machinery();
                BAL_Add_machinery balm = new BAL_Add_machinery();
                DataTable dt = new DataTable();

                dt = balm.getmachinedetailsbyid("getmachinedetailsbyid", Convert.ToInt32(ddlbrandtype_pur.SelectedValue.ToString()));

                gvmachinedetails.DataSource = dt;
                Common.gridcolor2(gvmachinedetails);

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvmachinedetails.Columns.Add(btn1);
                btn1.HeaderText = rbtsale.Text.Trim().ToUpper();
                btn1.Text = rbtsale.Text.Trim();
                btn1.Name = "btnsale";
                btn1.Width = 350;
                btn1.UseColumnTextForButtonValue = true;

            }
        }

        private void rbtload_CheckedChanged(object sender, EventArgs e)
        {
            gvmachinedetails.Columns.Clear();
            if (rbtload.Checked == true)
            {
                BO_Add_machinery objm = new BO_Add_machinery();
                BAL_Add_machinery balm = new BAL_Add_machinery();
                DataTable dt = new DataTable();

                dt = balm.getmachinedetailsbyid("getmachinedetailsbyid", Convert.ToInt32(ddlbrandtype_pur.SelectedValue.ToString()));

                gvmachinedetails.DataSource = dt;
                Common.gridcolor2(gvmachinedetails);

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvmachinedetails.Columns.Add(btn1);
                btn1.HeaderText = rbtload.Text.Trim().ToUpper();
                btn1.Text = rbtload.Text.Trim();
                btn1.Name = "btnloan";
                btn1.Width = 200;
                btn1.UseColumnTextForButtonValue = true;

            }
        }

        private void ddlbrandtype_pur_SelectedIndexChanged(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            gvmachinedetails.DataSource = dt;
            if (ddlbrandtype_pur.SelectedValue.ToString() != "System.Data.DataRowView" && ddlbrandtype_pur.SelectedValue.ToString() != "")
            {
                gvmachinedetails.DataSource = dt;

                dt = balm.GETBRANDDETAILSandtypebyid("GETBRANDDETAILSandtypebyid1", Convert.ToInt32(ddlbrandtype_pur.SelectedValue.ToString()));
                gvmachinedetails.DataSource = dt;
                
            }
        }

        private void ddlbrandtype_pur_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (ddlbrandtype_pur.SelectedValue != "System.Data.DataRowView")
            //{
            //    GETMACHINEDETAILS(Convert.ToInt32(ddlbrandtype_pur.SelectedValue.ToString()));
            //}
        }

        private void ddlbrand_pur_SelectedValueChanged(object sender, EventArgs e)
        {
            bind_brandnametype_dropbox();
        }

        private void pnltransfer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvmachinedetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (rbttransfer.Checked == true)
            {
                lblmachineunitno.Text = (gvmachinedetails["machineunitno", e.RowIndex].Value.ToString());
                if (lblmachineunitno.Text != "0")
                {
                    pnltransfer.Visible = true;
                }
            }
            else if (rbtcomponent.Checked == true)
            {
                lblmachineunitno.Text = (gvmachinedetails["BID", e.RowIndex].Value.ToString());

                MACHINERY_CHART.machinerycomponentpurchase M = new machinerycomponentpurchase();
                M._machinetypeid = Convert.ToInt32(ddlbrandtype_pur.SelectedValue.ToString());
                M._machineunitno = Convert.ToInt32(ddlbrand_pur.SelectedValue.ToString());
                M._brandname = ddlbrand_pur.Text.Trim().ToUpper();
                M._brandtype = ddlbrandtype_pur.Text.Trim().ToUpper();
                M.Show();
                this.Close();
            }
        }

        private void btntransfer_Click(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            objm.Fcyidto = Convert.ToInt32(ddlfcynameTo.SelectedValue.ToString());
            objm.Remark = txtremark_transfer.Text.Trim().ToUpper();
            objm.Machinetypeid = Convert.ToInt32(lblmachineunitno.Text);

            try
            {
                balm.insert_machinerysupplier("insert_machinetransfer", objm);

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void rbtcomponent_CheckedChanged(object sender, EventArgs e)
        {
            gvmachinedetails.Columns.Clear();
            if (rbtcomponent.Checked == true)
            {
                BO_Add_machinery objm = new BO_Add_machinery();
                BAL_Add_machinery balm = new BAL_Add_machinery();
                DataTable dt = new DataTable();
                gvmachinedetails.DataSource = dt;
                if (ddlbrandtype_pur.SelectedValue.ToString() != "System.Data.DataRowView" && ddlbrandtype_pur.SelectedValue.ToString() != "")
                {
                    gvmachinedetails.DataSource = dt;

                    dt = balm.GETBRANDDETAILSandtypebyid("GETBRANDDETAILSandtypebyid1", Convert.ToInt32(ddlbrandtype_pur.SelectedValue.ToString()));
                    gvmachinedetails.DataSource = dt;

                }
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvmachinedetails.Columns.Add(btn1);
                btn1.HeaderText = rbtcomponent.Text.Trim().ToUpper();
                btn1.Text = rbtcomponent.Text.Trim();
                btn1.Name = "btncomponent";
                btn1.Width = 200;
                btn1.UseColumnTextForButtonValue = true;

            }
        }

        private void ddlbrand_pur_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnltransfer.Visible = false;
        }
    }
}
