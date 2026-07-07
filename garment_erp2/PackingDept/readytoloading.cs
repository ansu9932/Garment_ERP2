using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PackingDept
{
    public partial class readytoloading : Form
    {
        public readytoloading()
        {
            InitializeComponent();
        }

        private void readytoloading_Load(object sender, EventArgs e)
        {
            this.Text = "READY TO LOADING GOODS";
            this.CenterToScreen();
        }

        private void btnviewdetails_Click(object sender, EventArgs e)
        {
            PackingDept.BarocdePacking pk = new BarocdePacking();
            pk._Invoiceno = txtinvoiceno.Text.Trim();
            pk.Show();
            this.Close();
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PackingDept.BarocdePacking pk = new BarocdePacking();
                pk._Invoiceno = txtinvoiceno.Text.Trim();
                pk.Show();
                this.Close();
            
            }
        }
    }
}
