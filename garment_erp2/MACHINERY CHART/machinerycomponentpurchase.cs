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
    public partial class machinerycomponentpurchase : Form
    {
        public Int32 _machinetypeid = 0;
        public Int32 _machineunitno = 0;
        public string _brandname = string.Empty;
        public string _brandtype = string.Empty;
        public machinerycomponentpurchase()
        {
            InitializeComponent();
        }

        private void machinerycomponentpurchase_Load(object sender, EventArgs e)
        {
            LBLmachinetypeid.Text = _machinetypeid.ToString();
            LBLmachineunitno.Text = _machineunitno.ToString();
            ddlbrandtype_pur.Text = _brandtype.ToUpper();
            ddlbrand_pur.Text = _brandname.ToUpper();

            BIND_supplier(); bind_currencyname();
            bind_dropboxbrandname();
            bind_brandnametype_dropbox();
            bind_component();
            bind_size(); bind_ref();
            bind_machinerydetailsbyzero();
            this.WindowState = FormWindowState.Maximized;

        }

        private void bind_machinerydetailsbyzero()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.GETBRANDDETAILS("getmachinepurchasedetailsbyzero");
            gvpurchasecomponent.DataSource = dt;
            Common.gridcolor2(gvpurchasecomponent);

        }
        private void bind_dropboxbrandname()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            ddlbrandtype_pur.SelectedValue = _machineunitno.ToString();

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
                ddlbrandtype_pur.Text = _machinetypeid.ToString();

                ddlbrandtype_pur.DataSource = dt;
                ddlbrandtype_pur.DisplayMember = "BrandType";
                ddlbrandtype_pur.ValueMember = "machinetypeid";

            }
        }
        private void bind_currencyname()
        {
            //currencydetails
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var query1 = (from x in context.currencydetails
                          select new
                          {
                              x.currencyid,
                              x.currencyname,
                          }).ToList();

            ddlcurrency.DataSource = query1;
            ddlcurrency.DisplayMember = "currencyname";
            ddlcurrency.ValueMember = "currencyid";
        }
        private void BIND_supplier()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.GETBRANDDETAILS("getsupplierdetails");
            if (dt.Rows.Count > 0)
            {
                ddlsuppliername.DataSource = dt;
                ddlsuppliername.DisplayMember = "suppliername";
                ddlsuppliername.ValueMember = "supplierid";

            }


        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnpurchase_Click(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            objm.COMPONENTID = Convert.ToInt32(ddlcomponent.SelectedValue.ToString());
            objm.Machinetypeid = Convert.ToInt32(LBLmachinetypeid.Text.Trim());
            objm.Supplierid = Convert.ToInt32(ddlsuppliername.SelectedValue.ToString());
            objm.Purqty = Convert.ToInt32(txtpurqty.Text);
            objm.Unitprice = Convert.ToDecimal(txtunitprice.Text);
            objm.Currencyid = Convert.ToInt32(ddlcurrency.SelectedValue.ToString());
            objm.Totalamt = Convert.ToDecimal(objm.Purqty) * Convert.ToDecimal(objm.Unitprice);
            objm.Datetime = DateTime.Now;
            objm.Status = "NO";
            objm.Regid = Common.UserID;
            objm.Machineunitno = Convert.ToInt32(LBLmachineunitno.Text);
            objm.Machinerefid = Convert.ToInt32(ddlref.SelectedValue.ToString());
            objm.Machinesizeid = Convert.ToInt32(ddlsize.SelectedValue.ToString());



            try
            {
                DataTable dt = new DataTable();
                dt = balm.insert_machinerycomponent("insert_machinerycomponent", objm);
                MessageBox.Show("DATA ENTERED SUCCESSFULLY..!");
                BIND_PURCHASEORDER_GRID(Convert.ToInt32(dt.Rows[0][0].ToString()));
                bind_machinerydetailsbyzero();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }


        }

        private void BIND_PURCHASEORDER_GRID(Int32 _pid)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.getmachinepartpurchasedetails("getmachinepartpurchasedetails", _pid);
            if (dt.Rows.Count > 0)
            {
                gvpurchasecomponent.DataSource = dt;
                Common.gridcolor2(gvpurchasecomponent);
            }
        }

        private void btnaddcomponent_Click(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            objm.Regid = Common.UserID;
            objm.Datetime = DateTime.Now;
            objm._ref1 = txtref.Text.Trim().ToUpper();


            try
            {
                balm.insert_MACHINEref("insert_ref", objm);
                MessageBox.Show("DATA ENTERED SUCCESSFULLY..!");
                txtref.Text = "";
                bind_ref();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void bind_size()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            dt = balm.getmachinesizedetails("getmachinesizedetails");
            if (dt.Rows.Count > 0)
            {
                ddlsize.DataSource = dt;
                ddlsize.DisplayMember = "size";
                ddlsize.ValueMember = "componentsizeid";

            }
        }

        private void bind_ref()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            dt = balm.getmachinerefdetails("getmachinerefdetails");
            if (dt.Rows.Count > 0)
            {
                ddlref.DataSource = dt;
                ddlref.DisplayMember = "ref";
                ddlref.ValueMember = "componentrefid";

            }
        }

        private void btnaddcm_Click(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            objm.Component = txtcomponent.Text.Trim().ToUpper();
            objm.Regid = Common.UserID;
            objm.Machinetypeid = Convert.ToInt32(LBLmachinetypeid.Text);
            objm.Datetime = DateTime.Now;

            try
            {
                balm.insert_machinecomponent("insert_machinecomponent", objm);
                MessageBox.Show("DATA ENTERED SUCCESSFULLY..!");
                txtcomponent.Text = "";
                bind_component();


            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void bind_component()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            dt = balm.getcomponentdetasbyid("getcomponentdetasbyid", Convert.ToInt32(LBLmachinetypeid.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                ddlcomponent.DataSource = dt;
                ddlcomponent.DisplayMember = "componentname";
                ddlcomponent.ValueMember = "componentid";

            }
        }

        private void btnmachinesize_Click(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            objm.Regid = Common.UserID;
            objm.Datetime = DateTime.Now;
            objm.Size = txtsize.Text.Trim().ToUpper();


            try
            {
                balm.insert_MACHINESIZE("insert_size", objm);
                MessageBox.Show("DATA ENTERED SUCCESSFULLY..!");
                txtsize.Text = "";
                bind_size();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void ddlbrand_pur_SelectedIndexChanged(object sender, EventArgs e)
        {
            bind_brandnametype_dropbox();
        }

        private void ddlbrandtype_pur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbrandtype_pur.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                bind_component();
            }
        }

        private void btnpurchasegoods_Click(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            objm.Regid = Common.UserID;
            DataTable dt = new DataTable();
            dt = balm.updatepurchasenoonmachine("updatepurchasenoonmachine", objm);
            bind_machinerydetailsbyzero();
            MessageBox.Show(dt.Rows[0][0].ToString() + " PURCHASE ORDER NO GENERATED");
            MACHINERYPRINT(Convert.ToInt32(dt.Rows[0][0].ToString()));

        }
        private void MACHINERYPRINT(Int32 _PID)
        {
            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("You want to Print ?", "MACHINERY PURCHASE ORDER?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();

                BAL_Add_machinery bal = new BAL_Add_machinery();
                DataTable dt = new DataTable();
                dtreport = bal.getmachinepurchasedetailsbyid1("getmachinepurchasedetailsbyid", _PID);
                if (dtreport.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report_PONO_MACHINERY("PURCHASEMACHINERYREPORT", "", dtreport, "p");
                    r.Show();
                }


            }
        }
    }
}
