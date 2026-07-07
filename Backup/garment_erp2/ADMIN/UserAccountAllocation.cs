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
            BIND_BRANDNAME(); BIND_Username();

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

        private void BIND_Username()
        {
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            DataTable dtuname = new DataTable();
            dtuname = balmaster.BIND_BRANDNAME("bind_userlist");
            if (dtuname.Rows.Count > 0)
            {
                ddlusername.DataSource= dtuname;
                ddlusername.DisplayMember = "username";
                ddlusername.ValueMember = "regid";
                
            }

        }

        private void btnallocation_Click(object sender, EventArgs e)
        {
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();

            if (gvbrandname.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvbrandname.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvbrandname.SelectedRows[k].Index;

                    objmaster.Datetime = DateTime.Now;
                    objmaster.REGID = Convert.ToInt32(ddlusername.SelectedValue.ToString());
                    objmaster.Allocationregid = Common.UserID;
                    objmaster.Brandid = Convert.ToInt32(gvbrandname["brandid", selectedIndex].Value.ToString());

                    try
                    {
                        balmaster.insertbrandwiseuserallocation("insertbrandwiseuserallocation", objmaster);
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
                MessageBox.Show("Select Brand Allocation Successfully...!");

            }
            else { MessageBox.Show("Please Select Row's...!"); }
        }

        private void gvbrandname_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    }
}
