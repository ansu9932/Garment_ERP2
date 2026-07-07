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
    public partial class updatedeleveryconformation : Form
    {
        public updatedeleveryconformation()
        {
            InitializeComponent();
        }

        private void TXTMDANUMBER_TextChanged(object sender, EventArgs e)
        {
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = balm.CHECKMDANUMBER("CHECKMDANUMBER", TXTMDANUMBER.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvemtissuedlist.DataSource = dt;
                Common.gridcolor2(gvemtissuedlist);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            if (chkdcdate.Checked == true)
            {

                dt = balm.UPDATEGOODSCONFORMATIONBYMDANUMBER1("UPDATEGOODSCONFORMATIONBYMDANUMBER1", TXTMDANUMBER.Text.Trim(), Convert.ToInt32(TXTDANNO.Text.Trim()), Convert.ToInt32(TXTBOOKNO.Text.Trim()), Convert.ToDateTime(dtpdcdate.Text));

                balm = new BAL_MASTERCHART();
                dt = new DataTable();
                dt = balm.CHECKMDANUMBER("CHECKMDANUMBER", TXTMDANUMBER.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvemtissuedlist.DataSource = dt;
                    Common.gridcolor2(gvemtissuedlist);
                }
                MessageBox.Show("updated");
            }
            else
            {

                dt = balm.UPDATEGOODSCONFORMATIONBYMDANUMBER("UPDATEGOODSCONFORMATIONBYMDANUMBER", TXTMDANUMBER.Text.Trim(), Convert.ToInt32(TXTDANNO.Text.Trim()), Convert.ToInt32(TXTBOOKNO.Text.Trim()));

                balm = new BAL_MASTERCHART();
                dt = new DataTable();
                dt = balm.CHECKMDANUMBER("CHECKMDANUMBER", TXTMDANUMBER.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvemtissuedlist.DataSource = dt;
                    Common.gridcolor2(gvemtissuedlist);
                }
                MessageBox.Show("updated");
            }
            
        }
    }
}
