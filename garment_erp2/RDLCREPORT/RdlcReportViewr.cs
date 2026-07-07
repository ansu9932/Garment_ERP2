using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.RDLCREPORT
{
    public partial class RdlcReportViewr : Form
    {
        public RdlcReportViewr()
        {
            InitializeComponent();
        }

        private void RdlcReportViewr_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }
    }
}
