using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.IMPORT_DEPT
{
    public partial class IMPORT_CLEARANCE_MENUE : Form
    {
        public IMPORT_CLEARANCE_MENUE()
        {
            InitializeComponent();
        }

        private void btnpomisreport_Click(object sender, EventArgs e)
        {
            IMPORT_DEPT.ToBeArrivalGoods A = new IMPORT_DEPT.ToBeArrivalGoods();
            A.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AwaitingToGoodsLandding A = new AwaitingToGoodsLandding();
            A.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            IMPORTCLEARANCECDRACCOUNT  A = new IMPORTCLEARANCECDRACCOUNT();
            A.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ImportEClearanceBillDeposit A = new IMPORT_DEPT.ImportEClearanceBillDeposit();
            A.Show();
            this.Close();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            ImportDepositRefund A = new IMPORT_DEPT.ImportDepositRefund();
            A.Show(); this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            IMPORTCASHBOOK A = new IMPORT_DEPT.IMPORTCASHBOOK();
            A.Show(); this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            CDRAccountBook A = new IMPORT_DEPT.CDRAccountBook();
            A.Show(); this.Close();

        }

        private void button7_Click(object sender, EventArgs e)
        {
            IMPORTSHIPMENTCLEARLIST A = new IMPORT_DEPT.IMPORTSHIPMENTCLEARLIST();
            A.Show(); this.Close();
        }

        private void IMPORT_CLEARANCE_MENUE_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
