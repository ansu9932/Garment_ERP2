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
    public partial class DEMOBARCODEREADER : Form
    {
        public DEMOBARCODEREADER()
        {
            InitializeComponent();
        }

        private void DEMOBARCODEREADER_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }
        
        private void timer1_Tick(object sender, EventArgs e)
        {
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.BIND_BRANDNAME("BARCODETAGGIN");
            dataGridView1.DataSource = dt;
            Common.gridcolor2(dataGridView1);
        }
    }
}
