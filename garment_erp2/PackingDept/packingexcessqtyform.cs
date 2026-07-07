using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PackingDept
{
    public partial class packingexcessqtyform : Form
    {
        public packingexcessqtyform()
        {
            InitializeComponent();
        }

        private void packingexcessqtyform_Load(object sender, EventArgs e)
        {
            this.Text = "WARNNING";
            this.CenterToScreen();
        }
    }
}
