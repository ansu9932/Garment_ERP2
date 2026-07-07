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
    public partial class userwisesamplesummary : Form
    {
        public DataTable dt = null;
        public userwisesamplesummary()
        {
            InitializeComponent();
        }

        private void userwisesamplesummary_Load(object sender, EventArgs e)
        {
            GVMERCHANDISERWISESUMMARY.DataSource = dt;

        }
    }
}
