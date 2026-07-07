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
    public partial class itemwiseinwordreport : Form
    {
        public itemwiseinwordreport()
        {
            InitializeComponent();
        }
        private void gvpklist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }



        private void dptto_CloseUp(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            gvpklist.DataSource = dt;
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            dt = bal.getfactorywisedailyissueddetails("getfactorywisedailyissueddetails", Convert.ToDateTime(dptto.Text.Trim().ToString()).ToString("dd/MMM/yyyy"));
            gvpklist.DataSource = dt;
            Common.gridcolor2(gvpklist);
        }

        private void itemwiseinwordreport_Load(object sender, EventArgs e)
        {

        }

        private void dptto_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
