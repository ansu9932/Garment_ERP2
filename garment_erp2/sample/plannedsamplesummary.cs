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
    public partial class plannedsamplesummary : Form
    {
        public plannedsamplesummary()
        {
            InitializeComponent();
        }

        private void plannedsamplesummary_Load(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("SUMMARYOFPLANNEDSAMPLELIST");
            gvplannedsamplesummary.DataSource = dt;
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                gvplannedsamplesummary.Columns[j].Width = 80;
            }
        }
    }
}
