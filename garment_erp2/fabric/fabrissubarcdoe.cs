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
    public partial class fabrissubarcdoe : Form
    {
        DataTable dtmain = new DataTable();
        public string _PONO = string.Empty;
        public string _etfno = string.Empty;
        public string _color = string.Empty;
        public string _lpono = string.Empty;


        public fabrissubarcdoe()
        {
            InitializeComponent();
        }

        private void fabrissubarcdoe_Load(object sender, EventArgs e)
        {
            txtetfno_bom.Text = _etfno.Trim();
            txtlpono_bom.Text = _lpono.Trim();
            txtcolor_bom.Text = _color.Trim();
            lblpono.Text = _PONO.Trim();
            txtbarcode.Focus();
        }

        private void txtbarcode_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            decimal _issuedqty = decimal.Zero;

            dt = null;
            dt = bal.IU_fabricdetails("getbarcodeqtyfrompackinglist", txtbarcode.Text.Trim());
            if (dt != null && dt.Rows.Count > 0)
            {
                _issuedqty += Convert.ToDecimal(dt.Rows[0]["qty"].ToString());
                dtmain.Merge(dt);
                gvfbissue.DataSource = dtmain;
                Common.gridcolor1(gvfbissue);
                txtbarcode.Text = ""; txtbarcode.Focus();
            }

        }
    }
}
