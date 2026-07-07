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
    public partial class Test : Form
    {
        public Test()
        {
            InitializeComponent();
        }

        private void Test_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'bom.IU_bomlist' table. You can move, or remove it, as needed.
            this.iU_bomlistTableAdapter.Fill(this.bom.IU_bomlist);

        }

        private void buttonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PRODUCTION.PODETAILS p = new garment_erp2.PRODUCTION.PODETAILS();
            p.Show();
        }

        private void rahulToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
