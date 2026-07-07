using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2
{
    public partial class masterportofloading : Form
    {
        public masterportofloading()
        {
            InitializeComponent();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            BO_MASTERCHART obj = new BO_MASTERCHART();
            
            obj.Portofloading = txtportofloading.Text.Trim().ToUpper();
            obj.Datetime = DateTime.Now;
            obj.REGID = Common.UserID;
            
            try
            {
                bal.insert_portmaster("insert_portmaster", obj);
                MessageBox.Show("Data Entered Successfully");
                txtportofloading.Text = ""; txtportofloading.Focus();
                bind_portofloading();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
        private void gvportofloading_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void masterportofloading_Load(object sender, EventArgs e)
        {
            bind_portofloading();
        }

        private void bind_portofloading()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            gvportofloading.DataSource = dt;
            dt = bal.BIND_BRANDNAME("GETPORTOFLOADINGDETAILS");
            gvportofloading.DataSource = dt;
            Common.gridcolor2(gvportofloading);

        }
    }
}
