using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class rdytopackchildinvoice : Form
    {
        public string _mdanumber = string.Empty;
        public string _Locationname = string.Empty;
        public rdytopackchildinvoice()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void GVDC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void rdytopackchildinvoice_Load(object sender, EventArgs e)
        {
            TXTMDANUMBER.Text = _mdanumber.ToUpper();
            _txtLocationname.Text = _Locationname.ToUpper();
            EMTBookinglIST();
        }
        private void EMTBookinglIST()
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            GVDC.DataSource = dt;
            dt = balmaster.GetReadyToPackedGoodsFromStock("GetReadyToPackedGoodsFromStock");
            if (dt.Rows.Count > 0)
            {
                GVDC.DataSource = dt; Common.gridcolor2(GVDC);
            }
        }
    }
}
