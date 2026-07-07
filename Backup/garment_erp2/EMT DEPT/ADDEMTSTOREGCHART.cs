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
    public partial class ADDEMTSTOREGCHART : Form
    {
        public ADDEMTSTOREGCHART()
        {
            InitializeComponent();
        }

        private void txtitemnumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_gvpowisebrifqty();

            }
        }
        private void bind_gvpowisebrifqty()
        {
            BAL_booking bal = new BAL_booking();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = null;
            //GETPODETAILSDELEVERWISE
            dt = balmaster.FINALCUTTINGQTYBYPONO("getemtdetailsbypono", txtitemnumber.Text.Trim());
            gvpowisebrifqty.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvpowisebrifqty.Columns.Add(btn1);
                btn1.HeaderText = "SELECT";
                btn1.Text = "Click Me..";
                btn1.Name = "btnproceed";
                btn1.UseColumnTextForButtonValue = true;

                gvpowisebrifqty.DataSource = dt;
                Common.gridcolor1(gvpowisebrifqty);

            }
        }

        private void gvpowisebrifqty_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvpowisebrifqty.Columns["btnproceed"].Index && e.RowIndex >= 0)
            {
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                DataTable dtcheckpostatus = new DataTable();
                dtcheckpostatus = balmaster.checkpostatus("checkpostatus", Convert.ToInt32(gvpowisebrifqty["poid", e.RowIndex].Value.ToString()));
                if (dtcheckpostatus.Rows.Count > 0)
                {
                    Int32 markerid = 0;
                    markerid = Convert.ToInt32(gvpowisebrifqty["markerid", e.RowIndex].Value.ToString());
                    EMT_DEPT.emtstockupdation em = new emtstockupdation();
                    em._markerid = markerid;
                    em._PONO = txtitemnumber.Text.Trim();
                    em._stylename = gvpowisebrifqty["BUYERSTYLENO", e.RowIndex].Value.ToString();
                    em._color = gvpowisebrifqty["color", e.RowIndex].Value.ToString().ToUpper();
                    em.Show();
                }
                else
                {
                    MessageBox.Show("NOT ALLOWED ALLOCATE GOOODS INTO EMT STORAGE WARE HOUSE, PLEASE CHECK PO STATUS..?", "EMT", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }
        }

        private void ADDEMTSTOREGCHART_Load(object sender, EventArgs e)
        {
            
            txtitemnumber.Focus();
        }

        private void txtitemnumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvpowisebrifqty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
