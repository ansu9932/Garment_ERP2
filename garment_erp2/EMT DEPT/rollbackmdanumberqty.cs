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
    public partial class rollbackmdanumberqty : Form
    {
        public rollbackmdanumberqty()
        {
            InitializeComponent();
        }

        private void rollbackmdanumberqty_Load(object sender, EventArgs e)
        {

        }

        private void txtmdanumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getmdanumberdetails();
            }

        }

        private void getmdanumberdetails()
        {
            //bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //DataTable dt = new DataTable();
            //dt = balacc.rollbackqtybymdanumber("rollbackqtybymdanumber", txtmdanumber.Text.Trim());
            //if (dt.Rows.Count > 0)
            //{
            //    GVSIZEWISESUMMARY.DataSource = dt;
            //    Common.gridcolor2(GVSIZEWISESUMMARY);
            //}
        }

        private void btnrollback_Click(object sender, EventArgs e)
        {

        }
    }
}
