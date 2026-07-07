using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PRODUCTION
{
    public partial class bomdetails : Form
    {
        public string _bookitemid;
        public bomdetails()
        {
            InitializeComponent();
        }

        private void bomdetails_Load(object sender, EventArgs e)
        {
            bind_fabric(_bookitemid);
        }

        private void bind_fabric(string _bookitemid)
        {
            
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = bal.GETfabricbom("bindfabric", _bookitemid);
            dt1 = bal.GETfabricbom("bindtrimsdetails", _bookitemid);
            if (dt.Rows.Count > 0)
            {

                gvfabric.DataSource = dt;
            }
            if (dt1.Rows.Count > 0)
            {
                gvtrims.DataSource = dt1;
            }
        }
    }
}
