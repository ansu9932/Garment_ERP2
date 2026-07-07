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
    public partial class Add_Trims_ItemReference : Form
    {
        public Add_Trims_ItemReference()
        {
            InitializeComponent();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
           //clear
            txtitemreference.Text = "";
            cmbtrimsitemname.Focus();
        }

        private void btnadditemreference_Click(object sender, EventArgs e)
        {
            //btnadd itemreferenfe
        }

        private void Add_Trims_ItemReference_Load(object sender, EventArgs e)
        {
            Control_tabindex();
            bind_grid();
        }

        private void bind_grid()
        {
            
        }

        private void Control_tabindex()
        {
            cmbtrimsitemname.TabIndex = 0;
            txtitemreference.TabIndex = 1;
            
        }
    }
}
