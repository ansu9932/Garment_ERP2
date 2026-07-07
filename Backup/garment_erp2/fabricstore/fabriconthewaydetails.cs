using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabricstore
{
    public partial class fabriconthewaydetails : Form
    {
        public string _etfno;
        public fabriconthewaydetails()
        {
            InitializeComponent();
        }

        private void fabriconthewaydetails_Load(object sender, EventArgs e)
        {
            bind_fabric(_etfno);

        }
        private void bind_fabric(string _etfno)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = bal.getfabricontheway("getonthewaystock", _etfno);
            if (dt.Rows.Count > 0)
            {

                gvpodetails.DataSource = dt;
            }
        }
    }
}
