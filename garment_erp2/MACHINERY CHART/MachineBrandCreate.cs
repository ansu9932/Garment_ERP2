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
    public partial class MachineBrandCreate : Form
    {
        public MachineBrandCreate()
        {
            InitializeComponent();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            objm.Brandname = txtbrandname.Text.Trim().ToUpper();
            try
            {
                balm.INSERBRAND_MACHINERY("INSERBRAND_MACHINERY", objm);
                bind_brandname(); txtbrandname.Text = ""; txtbrandname.Focus();
                bind_dropboxbrandname();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void bind_dropboxbrandname()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.GETBRANDDETAILS("bind_brandname");
            ddlbrandname.DataSource = dt;
            ddlbrandname.DisplayMember = "brandname";
            ddlbrandname.ValueMember = "bid";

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
                //if (dt.Rows.Count > 0)
                //{
                //    txtmodelno.Text = dt.Rows[0]["modalno"].ToString();
                //    txtserialno.Text = dt.Rows[0]["serialno"].ToString();
                //}

            }
        }
        private void bind_brandnameType()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.GETBRANDDETAILS("GETBRANDDETAILSandtype");
            gvbrandtype.DataSource = dt;
            Common.gridcolor2(gvbrandtype);
            gvbrandtype.Columns[0].Visible = false;
            gvbrandtype.Columns[1].Width = 200;
            gvbrandtype.Columns[2].Width = 200;
        }

        private void bind_brandname()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.GETBRANDDETAILS("GETBRANDDETAILS");
            gvbrandname.DataSource = dt;
            Common.gridcolor2(gvbrandname);
            gvbrandname.Columns[0].Visible = false;
            gvbrandname.Columns[1].Width = 200;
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

            ddlcurrency_pur.DataSource = query1;
            ddlcurrency_pur.DisplayMember = "currencyname";
            ddlcurrency_pur.ValueMember = "currencyid";

        }
        private void MachineBrandCreate_Load(object sender, EventArgs e)
        {
            bind_dropboxbrandname();
            bind_brandname();
            bind_brandnameType();
            BIND_DEPT();
            BIND_supplier();
            bind_drpbox_dept();
            bind_drpbox_supplier();
            bind_currencyname();
            bind_brandnametype_dropbox();
            BIND_FACTORYNAME();
            getmachinedetailsbyPURCHASEORDERZERO();
            getmachinedetailsbyPURCHASEORDERZERO_APPROVED();
            this.WindowState = FormWindowState.Maximized;
        }

        private void BIND_FACTORYNAME()
        {
            //GETFACTORYNAME_MACHINERY
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = balacc.getcustomerdetails("GETFACTORYNAME_MACHINERY");
            if (dt.Rows.Count > 0)
            {
                ddlfactory.SelectedValue = Common.factoryid;
                ddlfactory.DataSource = dt;
                ddlfactory.DisplayMember = "FACTORYNAME";
                ddlfactory.ValueMember = "FCYID";


            }

        }

        private void btnaddtype_Click(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            objm.Bid = Convert.ToInt32(ddlbrandname.SelectedValue.ToString());
            objm.Brandtype = txtbrandtype.Text.Trim().ToUpper();
            objm.Modelno = txtmodalno.Text.Trim().ToUpper();
            objm.Serialno = txtsrno.Text.Trim().ToUpper();

            try
            {
                balm.INSERT_BRANDWISETYPE("INSERT_BRANDWISETYPE", objm);
                bind_brandnameType(); txtbrandtype.Text = ""; txtbrandtype.Focus();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void gvbrandname_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvbrandtype_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void btnadddept_Click(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            objm.Department = txtdepartment.Text.Trim().ToUpper();
            try
            {
                balm.insert_dept("insert_dept", objm);
                BIND_DEPT();
                bind_drpbox_dept();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void bind_drpbox_dept()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.GETBRANDDETAILS("bind_department");
            ddldept.DataSource = dt;
            ddldept.DisplayMember = "deptname";
            ddldept.ValueMember = "mdeptid";

        }

        private void BIND_DEPT()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.GETBRANDDETAILS("bind_department");
            gvdepartment.DataSource = dt;
            Common.gridcolor2(gvdepartment);
            gvdepartment.Columns[0].Visible = false;
            gvdepartment.Columns[1].Width = 200;
        }

        private void button1_Click(object sender, EventArgs e)
        {


        }

        private void btnaddpurchase_Click(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            string _purchasetye = string.Empty;
            if (rbtconsumer.Checked == true) { _purchasetye = rbtconsumer.Text.Trim().ToUpper(); }
            if (rbtelectric.Checked == true) { _purchasetye = rbtelectric.Text.Trim().ToUpper(); }
            if (rbtmachinery.Checked == true) { _purchasetye = rbtmachinery.Text.Trim().ToUpper(); }
            DataTable dt = new DataTable();
            objm.Deptid = Convert.ToInt32(ddldept.SelectedValue.ToString());
            objm.Bid = Convert.ToInt32(ddlbrand_pur.SelectedValue.ToString());
            objm.Machinetypeid = Convert.ToInt32(ddlbrandtype_pur.SelectedValue.ToString());
            objm.Modelno = txtmodelno.Text.Trim().ToUpper();
            objm.Serialno = txtserialno.Text.Trim().ToUpper();
            objm.Unitprice = Convert.ToDecimal(txtunitprice.Text.Trim());
            objm.Currencyid = Convert.ToInt32(ddlcurrency_pur.SelectedValue.ToString().Trim());
            //objm.Supplierid = Convert.ToInt32(ddlsuppliername.SelectedValue.ToString().Trim());
            objm.Fcyid = Convert.ToInt32(ddlfactory.SelectedValue.ToString());
            objm.Totalamt = Convert.ToDecimal(objm.Unitprice * Convert.ToDecimal(TXTPURQTY.Text));
            objm.Quantity = Convert.ToInt32(TXTPURQTY.Text);
            objm.Status = "UNAPPROVED";
            objm.PURCHASETYPE = _purchasetye.ToUpper();
            objm.Size = TXTSIZE.Text.Trim().ToUpper();
            objm.REF = TXTREF.Text.Trim().ToUpper();
            objm.DISCOUNT = Convert.ToInt32(txtdiscount.Text.Trim());
            objm.TOTALFINALAMT = Convert.ToDecimal(Convert.ToDecimal(objm.Unitprice * Convert.ToDecimal(TXTPURQTY.Text)));
            objm.Remark = txtremark.Text.Trim().ToUpper();

            decimal _discount = decimal.Zero;
            decimal _finalamt = decimal.Zero;
            if (txtdiscount.Text != "")
            {
                if (Convert.ToInt32(txtdiscount.Text) > 0)
                {
                    _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtdiscount.Text);
                    _discount = _discount / 100;
                    _finalamt = _discount * Convert.ToDecimal(Convert.ToDecimal(objm.Unitprice * Convert.ToDecimal(TXTPURQTY.Text)));
                    objm.TOTALFINALAMT = Convert.ToDecimal(_finalamt);
                }
            }


            try
            {
                balm.INSERT_MACHINEDETAILS("INSERT_MACHINEDETAILS", objm);
                txtmodelno.Text = "";
                txtserialno.Text = "";
                txtunitprice.Text = "";
                TXTPURQTY.Text = "0";
                txtremark.Text = "";
                getmachinedetailsbyPURCHASEORDERZERO();
                getmachinedetailsbyPURCHASEORDERZERO_APPROVED();
                MessageBox.Show("Data Enter Sucessfully..");

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
                getmachinedetailsbyPURCHASEORDERZERO_APPROVED();
            }
        }
        public void getmachinedetailsbyPURCHASEORDERZERO()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.getmachinedetailsbyPURCHASEORDERZERO("getmachinedetailsbyPURCHASEORDERZERO");
            dataGridView1.DataSource = dt;
            Common.gridcolor2(dataGridView1);

        }
        public void getmachinedetailsbyPURCHASEORDERZERO_APPROVED()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.getmachinedetailsbyPURCHASEORDERZERO("getmachinedetailsbyPURCHASEORDERZERO_APPROVED");
            GVPURCHASEORDER.DataSource = dt;
            Common.gridcolor2(GVPURCHASEORDER);

        }
        private void tabPage5_Click(object sender, EventArgs e)
        {

        }

        private void btnaddsupplier_Click(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            objm.Suppliername = TXTSUPPLIERNAME.Text.Trim().ToUpper();
            objm.Address = txtaddress.Text.Trim().ToUpper();
            objm.Country = txtcountry.Text.Trim().ToUpper();
            objm.Emailid = txtemailid.Text.Trim().ToUpper();
            objm.Mobileno = txtmobileno.Text.Trim().ToUpper();

            try
            {
                balm.insert_machinerysupplier("insert_machinerysupplier", objm);
                BIND_supplier();
                bind_drpbox_supplier();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void BIND_supplier()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.GETBRANDDETAILS("getsupplierdetails");
            gvsupplierdetails.DataSource = dt;
            Common.gridcolor2(gvsupplierdetails);
            gvsupplierdetails.Columns[0].Visible = false;
            gvsupplierdetails.Columns[1].Width = 200;


        }

        private void bind_drpbox_supplier()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.GETBRANDDETAILS("getsupplierdetails");
            ddlsuppliername.DataSource = dt;
            ddlsuppliername.DisplayMember = "suppliername";
            ddlsuppliername.ValueMember = "supplierid";

        }

        private void ddlbrand_pur_SelectedIndexChanged(object sender, EventArgs e)
        {
            bind_brandnametype_dropbox();
        }

        private void btnpurchasegoods_Click(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            objm.Regid = Common.UserID;
            DataTable dt = new DataTable();
            Int32 _UNITENO = 0;

            dt = balm.GETNUMBERPURCHASEORDER("GETNUMBERPURCHASEORDER");
            if (dt.Rows.Count > 0)
            {
                Int32 _PNO = 0;
                _PNO = Convert.ToInt32(dt.Rows[0][0].ToString());
                foreach (DataGridViewRow rw in GVPURCHASEORDER.Rows)
                {
                    if (rw.Cells[0].Value != null)
                    {
                        Int32 _MNO = 0;
                        _MNO = Convert.ToInt32(rw.Cells["machineunitno"].Value.ToString());


                        dt = balm.updatepurchasenoonmachineorder_NEW("updatepurchasenoonmachineorder_NEW", Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()), _PNO, _MNO);


                    }
                }
                MessageBox.Show(_PNO.ToString() + " PURCHASE ORDER NO GENERATED");
                getmachinedetailsbyPURCHASEORDERZERO_APPROVED();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in GVPURCHASEORDER.Rows)
            {

                dr.Cells[0].Value = true;

            }
        }

        private void ddlbrandtype_pur_SelectedIndexChanged(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            if (ddlbrandtype_pur.SelectedValue.ToString() != "System.Data.DataRowView" && ddlbrandtype_pur.SelectedValue.ToString() != "")
            {
                dt = balm.GETBRANDDETAILSandtypebyid("GETBRANDDETAILSandtypebyid1", Convert.ToInt32(ddlbrandtype_pur.SelectedValue.ToString()));
                ddlbrandtype_pur.DataSource = dt;
                ddlbrandtype_pur.DisplayMember = "BrandType";
                ddlbrandtype_pur.ValueMember = "machinetypeid";
                if (dt.Rows.Count > 0)
                {
                    txtmodelno.Text = dt.Rows[0]["modalno"].ToString();
                    txtserialno.Text = dt.Rows[0]["serialno"].ToString();
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            MACHINERY_CHART.machinerypartsdetails M = new garment_erp2.MACHINERY_CHART.machinerypartsdetails();
            M.Show();
        }
    }
}
