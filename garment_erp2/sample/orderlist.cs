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
    public partial class orderlist : Form
    {
        public orderlist()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnpendingapprovalprocess_Click(object sender, EventArgs e)
        {
            sample.pendingapprovalprocess p = new pendingapprovalprocess();
            p.Show();
        }

        private void btncreateenquiry_Click(object sender, EventArgs e)
        {
            sample.BUYERENQUIRYFORM b = new garment_erp2.sample.BUYERENQUIRYFORM();
            //b.MdiParent = this;
            b.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            sample.ADDBOMLIST A = new garment_erp2.sample.ADDBOMLIST();
            A.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            sample.buyerorder B = new garment_erp2.sample.buyerorder();
            
            B.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            sample.poplanandgenerateponumber P = new garment_erp2.sample.poplanandgenerateponumber();
            P.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            sample.sizebreakdownallocationtostyle s = new garment_erp2.sample.sizebreakdownallocationtostyle();
            s.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            sample.poissuedvoucher P = new garment_erp2.sample.poissuedvoucher();
            P.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            sample.poissuedvoucher P = new garment_erp2.sample.poissuedvoucher();
            P.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ADMIN.BOM_REPORT B = new garment_erp2.ADMIN.BOM_REPORT();
            B.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            sample.maintrimsorder a = new garment_erp2.sample.maintrimsorder();
            a.taskmode = "INSERT";
            a.Show();
        }
    }
}
