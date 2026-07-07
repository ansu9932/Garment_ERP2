using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class NewCollectionMenu : Form
    {
        public NewCollectionMenu()
        {
            InitializeComponent();
        }

        private void btnnclistsendtocustomer_Click(object sender, EventArgs e)
        {
            //GET NEW COLLECTION LIST FOR SENDING TO CUSTOMER
            sample.NEWCOLLECTIONLISTSENDTOCUSTOMER S = new NEWCOLLECTIONLISTSENDTOCUSTOMER();
            S.Show();

        }

        private void btnnccustomerrespons_Click(object sender, EventArgs e)
        {
            sample.NCCUSTOMERRESPONS S = new NCCUSTOMERRESPONS();
            S.Show();

        }

        private void btnncview_Click(object sender, EventArgs e)
        {

        }
    }
}
