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
    public partial class AWBTRACKING : Form
    {
        public AWBTRACKING()
        {
            InitializeComponent();
        }

        private void txtawbno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //webBrowser1.Url=  http://www.dhl.ae/content/ae/en/express/tracking.shtml?brand=DHL&AWB=6920260340%0D%0A";
                //"http://www.dhl.com/content/g0/en/express/tracking.shtml?brand=DHL&AWB=9219204142";
                //webBrowser1.Url.AbsolutePath =  "http://www.dhl.ae/content/ae/en/express/tracking.shtml?brand=DHL&AWB=" + txtawbno.Text.Trim() + "%0D%0A";
                webBrowser1.Navigate(new Uri("http://www.dhl.ae/content/ae/en/express/tracking.shtml?brand=DHL&AWB=" + txtawbno.Text.Trim() + "%0D%0A"));
            }
        }

        private void AWBTRACKING_Load(object sender, EventArgs e)
        {

        }
    }
}
