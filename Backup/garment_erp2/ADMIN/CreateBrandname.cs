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
    public partial class CreateBrandname : Form
    {
        public CreateBrandname()
        {
            InitializeComponent();
        }

        private void CreateBrandname_Load(object sender, EventArgs e)
        {

            BIND_BRANDNAME();
            bind_dropboxbrandname();
        }

        

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            objmaster.Brandname = txtbrandname.Text.Trim().ToUpper();
            try
            {
                balmaster.insertbrandname("insertbrandname", objmaster);
                BIND_BRANDNAME(); bind_dropboxbrandname();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
                txtbrandname.Focus();
            }
        }
        private void bind_dropboxbrandname()
        {
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            DataTable dtbrand = new DataTable();
            dtbrand = balmaster.BIND_BRANDNAME("BIND_BRANDNAME");
            if (dtbrand.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dtbrand;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandid";

            }

        }
        private void BIND_BRANDNAME()
        {
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            DataTable dtbrand = new DataTable();
            dtbrand = balmaster.BIND_BRANDNAME("BIND_BRANDNAME");
            if (dtbrand.Rows.Count > 0)
            {
                gvbrandname.DataSource = dtbrand;
                Common.gridcolor2(gvbrandname);
                gvbrandname.Columns[0].Visible = false;

            }

        }

        private void btnaddcus_Click(object sender, EventArgs e)
        {
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();

            objmaster.Brandid = Convert.ToInt32(ddlbrandname.SelectedValue.ToString());
            objmaster.Buyername = txtbuyername.Text.Trim().ToUpper();
            objmaster.Mobileno = txtmobileno.Text.Trim().ToUpper();
            objmaster.Emailid = txtemailid.Text.Trim().ToUpper();
            try
            {
                balmaster.insercustomer("buyerprofile", objmaster);

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
    }
}
