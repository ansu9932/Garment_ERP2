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
            //PRESSING_DEPT.PRESSINGLIST c = new garment_erp2.PRESSING_DEPT.PRESSINGLIST();
            //this.Close(); c.Show();

            fabric.FabricETFReport c = new fabric.FabricETFReport();
            this.Close(); c.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //HRMS.SalaryReport S = new HRMS.SalaryReport();
            //S.Show();
            //this.Close();
            CHECK_LIST_ADMIN.FabricBalanceMIS c = new FabricBalanceMIS();
            this.Close(); c.Show();
        }

        private void btntrimscost_Click(object sender, EventArgs e)
        {
            ADMIN.checklisttrimspurchaseorderlist c = new ADMIN.checklisttrimspurchaseorderlist();
            c.Show();
            this.Close();
        }

        private void BTNCUTTINGREPORT_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.finalcuttingreport_summarylist f = new garment_erp2.CUTTING_SECTION.finalcuttingreport_summarylist();
            f.Show();
            this.Close();
        }

        private void checklistmenu_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            sample.PENDINGSAMPLELENGTHLIST s = new sample.PENDINGSAMPLELENGTHLIST();
            s.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ADMIN.BOM_REPORT B = new garment_erp2.ADMIN.BOM_REPORT();
            B.Show();
        }
    }
}
