using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.pdfview
{
    public partial class pdfview : Form
    {
        public string _path = string.Empty;
        public pdfview()
        {
            InitializeComponent();
        }
        private void OpenPdf(string filePath)
        {
            if ((filePath != ""))
            {
                webBrowser1.Visible = true;
                webBrowser1.Navigate(@filePath);
            }
        }


        private void pdfview_Load(object sender, EventArgs e)
        {
            OpenPdf(_path);

        }
    }
}
