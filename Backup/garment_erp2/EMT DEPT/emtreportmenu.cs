using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class emtreportmenu : Form
    {
        public emtreportmenu()
        {
            InitializeComponent();
        }

        private void btnemtverification_Click(object sender, EventArgs e)
        {
            EMT_DEPT.GOODSVERIFICATIONBYEMT G = new GOODSVERIFICATIONBYEMT();
            this.Close();
            G.Show();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            EMT_DEPT.BALSTOCKREPORT G = new BALSTOCKREPORT();
            this.Close();
            G.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EMT_DEPT.GVDELEVERTPM G = new GVDELEVERTPM();
            this.Close();
            G.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            EMT_DEPT.EMTSTOREGECHARG G = new EMTSTOREGECHARG();
            this.Close();
            G.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            EMT_DEPT.EMTINOUT G = new EMTINOUT();
            this.Close();
            G.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            EMT_DEPT.SHORTAGEGOODS G = new SHORTAGEGOODS();
            this.Close();
            G.Show();

        }

        private void button9_Click(object sender, EventArgs e)
        {
            EMT_DEPT.EMTOPENNINGSTOCKREPORT G = new EMTOPENNINGSTOCKREPORT();
            this.Close();
            G.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            EMT_DEPT.emtonthwaylist G = new emtonthwaylist();
            this.Close();
            G.Show();
        }

        private void tbnemttpmaccount_Click(object sender, EventArgs e)
        {
            EMT_DEPT.MOTHERINVOICELIST G = new MOTHERINVOICELIST();
            this.Close();
            G.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            EMT_DEPT.balancepaymentlist G = new balancepaymentlist();
            this.Close();
            G.Show();

        }

        private void button10_Click(object sender, EventArgs e)
        {
            EMT_DEPT.INANDOUTVIEW VIEW = new INANDOUTVIEW();
            this.Close();
            VIEW.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            EMT_DEPT.EMTSTOCKVERFICATIONRECONSILE VIEW = new EMTSTOCKVERFICATIONRECONSILE();
            this.Close();
            VIEW.Show();
        }
    }
}
