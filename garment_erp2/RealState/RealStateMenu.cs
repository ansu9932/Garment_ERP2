using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.RealState
{
    public partial class RealStateMenu : Form
    {
        public RealStateMenu()
        {
            InitializeComponent();
        }

        private void btnpomisreport_Click(object sender, EventArgs e)
        {
            RealState.RealState_PropertyRegistration R = new RealState_PropertyRegistration();
            R.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RealState.LeaseProperty l = new LeaseProperty();
            l.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RealState.TatentProfile l = new RealState.TatentProfile();
            l.Show();
        }
    }
}
