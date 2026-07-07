using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class hitwiseqtylist : Form
    {
        public Int32 _bookno = 0;
        public hitwiseqtylist()
        {
            InitializeComponent();
        }

        private void hitwiseqtylist_Load(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dtmainlist = bal.IU_bomlist("maindetails", Convert.ToInt32(_bookno));
            GVMAINLIST.DataSource = dtmainlist;
        }
    }
}
