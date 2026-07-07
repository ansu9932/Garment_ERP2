using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.Utility
{
    public partial class Books_Viewer : Form
    {
        public Books_Viewer()
        {
            InitializeComponent();
        }
        private void Books_Viewer_Load(object sender, EventArgs e)
        {
            string str = "";
             str = Application.StartupPath + "\\Resources\\0060583282 (1).pdf"; 
            webBrowser1.Navigate(str);
        }

    }
}
