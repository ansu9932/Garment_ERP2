using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.CUTTING_SECTION
{
    public partial class UPDATEFINALCUTTINGREPORT : Form
    {
        public UPDATEFINALCUTTINGREPORT()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void ddlsubcategoryname1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                DataTable dt = new DataTable();
                dt = null; gvsizewise_policetrs.DataSource = dt;

                dt = balmaster.FINALCUTTINGQTYBYPONO("FINALCUTTINGQTYBYPONO", txtpono.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvsizewise_policetrs.DataSource = dt;
                    Common.gridcolor2(gvsizewise_policetrs);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            Int32 _tempshiftqty = 0;

            if (gvsizewise_policetrs.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvsizewise_policetrs.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvsizewise_policetrs.SelectedRows[k].Index;

                    Int32 _PARTYCUTTINGID = 0;
                    _PARTYCUTTINGID = Convert.ToInt32(gvsizewise_policetrs["PARTYCUTTINGID", selectedIndex].Value.ToString());
                    Int32 _qty = 0;
                    _qty = Convert.ToInt32(gvsizewise_policetrs["UPDATEQTY", selectedIndex].Value.ToString());



                    dt = balmaster.UPDATEFINALCUTTINGQTYBYPONO("UPDATEFINALCUTTINGQTYBYPONOBYADD", Convert.ToInt32(_PARTYCUTTINGID), Convert.ToInt32(_qty));

                }
                MessageBox.Show("qty updated successfully");

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            Int32 _tempshiftqty = 0;

            if (gvsizewise_policetrs.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvsizewise_policetrs.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvsizewise_policetrs.SelectedRows[k].Index;

                    Int32 _PARTYCUTTINGID = 0;
                    _PARTYCUTTINGID = Convert.ToInt32(gvsizewise_policetrs["PARTYCUTTINGID", selectedIndex].Value.ToString());
                    Int32 _qty = 0;
                    _qty = Convert.ToInt32(gvsizewise_policetrs["UPDATEQTY", selectedIndex].Value.ToString());



                    dt = balmaster.UPDATEFINALCUTTINGQTYBYPONO("UPDATEFINALCUTTINGQTYBYPONOBYMINU", Convert.ToInt32(_PARTYCUTTINGID), Convert.ToInt32(_qty));

                }
                MessageBox.Show("qty updated successfully");

            }

        }
    }
}
