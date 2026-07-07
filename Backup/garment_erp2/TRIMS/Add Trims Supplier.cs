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
    public partial class Add_Trims_Supplier : Form
    {
        public Add_Trims_Supplier()
        {
            InitializeComponent();
        }

        private void Add_Trims_Supplier_Load(object sender, EventArgs e)
        {
            control_tabindex();
            clear();
        }

        private void btncompany_Click(object sender, EventArgs e)
        {

        }
        public void clear()
        {
            txtcompanyname.Text = "";
            txtcity.Text = "";
            txtaddress.Text = "";
            txtcountryname.Text = "";
            txtcpnname.Text = "";
            txtemailid.Text = "";
            txtfax.Text = "";
            txtmobileno.Text = "";
            txttelno.Text = "";
            txtcompanyname.Focus();

        }
        public void control_tabindex()
        {
            txtcompanyname.TabIndex = 0;
            txtcpnname.TabIndex = 1;
            txtaddress.TabIndex = 2;
            txtemailid.TabIndex = 3;
            txtcountryname.TabIndex = 4;
            txtcity.TabIndex = 5;
            txtmobileno.TabIndex = 6;
            txttelno.TabIndex = 7;
            txtfax.TabIndex = 8;
            btncompany.TabIndex = 9;
            button1.TabIndex = 10;
            txtcompanyname.TabIndex = 11;


        }
        private bool Validations()
        {
            bool flag = false;

            try
            {
                if (txtcompanyname.Text.ToString() == "" && txtcompanyname.Text.ToString() == null)
                { MessageBox.Show("Required Company Name!", "Error"); txtcompanyname.Focus(); }
                else if (txtcpnname.Text == "" && txtcpnname.Text == null)
                { MessageBox.Show("Required Contact Person Name!", "Error"); txtcompanyname.Focus(); }
                else if (txtaddress.Text == "" && txtaddress.Text == null)
                { MessageBox.Show("Required Address!", "Error"); txtaddress.Focus(); }
                else if (txtemailid.Text == "" && txtemailid.Text == null)
                { MessageBox.Show("Required EmailID!", "Error"); txtemailid.Focus(); }
                else if (txtcountryname.Text == "" && txtcountryname.Text == null)
                { MessageBox.Show("Required Countryname!", "Error"); txtcountryname.Focus(); }
                else if (txtcity.Text == "" && txtcity.Text == null)
                { MessageBox.Show("Required Cityname!", "Error"); txtcity.Focus(); }
                else { flag = true; }

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            clear();
        }
    }
}
