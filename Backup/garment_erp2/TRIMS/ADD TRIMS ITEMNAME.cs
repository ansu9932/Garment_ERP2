using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.Trims
{
    public partial class ADD_TRIMS_ITEMNAME : Form
    {
        public string _mode = string.Empty;

        public ADD_TRIMS_ITEMNAME()
        {
            InitializeComponent();
        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void ADD_TRIMS_ITEMNAME_Load(object sender, EventArgs e)
        {
            txtitemname.Text = "";
            txtitemname.Focus();
            txtitemname.TabIndex = 0;
            btnadditemname.TabIndex = 1;
            gvtrimsitemname.TabIndex = 2;
            btnclear.TabIndex = 3;
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtitemname.Text = "";
            txtitemname.Focus();
            txtitemname.TabIndex = 0;
            btnadditemname.TabIndex = 1;
            gvtrimsitemname.TabIndex = 2;
            btnclear.TabIndex = 3;

        }

        private void btnadditemname_Click(object sender, EventArgs e)
        {
            //add trims itemname 
            sample.maintrimsorder m = new garment_erp2.sample.maintrimsorder();
            m.PassValue(txtitemname.Text.Trim());
            this.Close();
            
        }

        private void txtitemname_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
