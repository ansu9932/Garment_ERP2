using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess
{
    public partial class PaymentModuel : Form
    {
        public PaymentModuel()
        {
            InitializeComponent();
        }

        private void PaymentModuel_Load(object sender, EventArgs e)
        {
            this.Text = "PAYMENT MENUE";
            this.CenterToScreen();
        }

        private void btnTrimsPaymentProcedure_Click(object sender, EventArgs e)
        {

        }
    }
}
