using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.CHECK_LIST_ADMIN
{
    public partial class checklistmenu : Form
    {
        public checklistmenu()
        {
            InitializeComponent();
        }

        private void btnpomisreport_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.pomisreport G = new pomisreport();
            this.Close();
            G.Show();
        }

        private void btnemtreconreport_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.EMTRECON c = new EMTRECON();
            this.Close(); c.Show();
        }

        private void btnenquirychecklist_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.enquiryreportlist c = new enquiryreportlist();
            this.Close(); c.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.invoicecmreport c = new invoicecmreport();
            this.Close(); c.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PRESSING_DEPT.PRESSINGLIST c = new garment_erp2.PRESSING_DEPT.PRESSINGLIST();
            this.Close(); c.Show();
        }
    }
}
