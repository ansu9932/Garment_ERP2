using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabric
{
    public partial class REQUIREDFABRICPURCHASEBASEONBUYUSAGE : Form
    {
        public REQUIREDFABRICPURCHASEBASEONBUYUSAGE()
        {
            InitializeComponent();
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
              
                DataTable dt1 = new DataTable();
                bal_add_accountinvoice  balacc = new bal_add_accountinvoice();
                gvrequiredfb.DataSource = dt1;
                dt1 = balacc.checklist_pomislist111("requiredfbbaseonbuyusage", (txtpono.Text.Trim()));
                gvrequiredfb.DataSource = dt1;

            }
        }
    }
}
