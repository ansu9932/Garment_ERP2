using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2
{
    public partial class WELCOME_LOGIN : Form
    {
        public WELCOME_LOGIN()
        {
            InitializeComponent();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void WELCOME_LOGIN_Load(object sender, EventArgs e)
        {
            timer1.Start();
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
            progressBar1.Increment(1);
            lblcalculateper.Text= progressBar1.Value.ToString();

            if (progressBar1.Value >= 100)
            {
                if (Common.department == "MACHINERY DEPT")
                {
                    MachineryChartMDI md1 = new MachineryChartMDI();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();
                }
                else
                {
                    MASTERPAGE md1 = new MASTERPAGE();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();
                }
            }
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {
           
        }
    }
}
