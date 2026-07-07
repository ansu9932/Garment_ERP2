using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabric
{
    public partial class viascanninggetinformation : Form
    {
        DataTable dtmerge = new DataTable();
        public viascanninggetinformation()
        {
            InitializeComponent();
        }

        private void txtbarcode_TextChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.getsupplieretflistbyid("getsupplieretflistbyid", Convert.ToString(txtbarcode.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                dtmerge.Merge(dt);
                GVNCITEMADD.DataSource = dtmerge;
                Common.gridcolor2(GVNCITEMADD);
                txtbarcode.Text = ""; txtbarcode.Focus();
                //GETDETAILSBYNCIDZERO


            }
        }
    }
}
