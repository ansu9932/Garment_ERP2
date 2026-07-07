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
    public partial class UPDATESTYLEORDERITEMDETAILS : Form
    {
        public UPDATESTYLEORDERITEMDETAILS()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext CONTEXT = new garment_erp2.App_Code.erpdbDataContext();

            var get = (from x in CONTEXT.createbomdetails
                       where x.bomitemid == Convert.ToInt32(txtbomitemid.Text.Trim())
                       select x).ToList();

            if (get.Count() > 0)
            {
                foreach (App_Code.createbomdetail cm in get)
                {
                    cm.styleorderitemid = Convert.ToInt32(txtitemid.Text.Trim());
                    CONTEXT.SubmitChanges();
                }
                MessageBox.Show("UPDATED");
            }
        }

        private void UPDATESTYLEORDERITEMDETAILS_Load(object sender, EventArgs e)
        {

        }
    }
}
