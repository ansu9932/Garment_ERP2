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
    public partial class fabricissuedfromstocklist : Form
    {
        public fabricissuedfromstocklist()
        {
            InitializeComponent();
        }

        private void fabricissuedfromstocklist_Load(object sender, EventArgs e)
        {
            bind_reservedstockissuedlist();
        }

        private void bind_reservedstockissuedlist()
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.IU_fabricdetails1("listgetfabricreservedfromstockdetailsbyreservedid");
            if (dt.Rows.Count > 0)
            {
                gvreservestockdetails.DataSource = dt;
            }
        }
    }
}
