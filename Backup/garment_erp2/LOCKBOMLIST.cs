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
    public partial class LOCKBOMLIST : Form
    {
        public LOCKBOMLIST()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void GETSTYLE()
        {

            //6/2/2014 12:00:00 AM
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.GETSTYLE("GETLOCKSTYLE");
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                dataGridView1.AllowUserToAddRows = false;
                Common.gridcolor1(dataGridView1);
            }
            else { this.Close(); }
        }
        private void LOCKBOMLIST_Load(object sender, EventArgs e)
        {
            GETSTYLE();

        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
