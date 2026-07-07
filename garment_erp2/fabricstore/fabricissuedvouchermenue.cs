using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabricstore
{
    public partial class fabricissuedvouchermenue : Form
    {
        public fabricissuedvouchermenue()
        {
            InitializeComponent();
        }

        private void btnpoissuedvoucher_Click(object sender, EventArgs e)
        {

        }

        private void btnrollbackfromcuttingdept_Click(object sender, EventArgs e)
        {
            ROLLBACKFROMPRODUCTIONLINE r = new ROLLBACKFROMPRODUCTIONLINE();
            r.Show(); this.Close();
        }
    }
}
