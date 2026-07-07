using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.SEWING_SECTION
{
    public partial class SEWING_LINE_PO_LIST : Form
    {
        public SEWING_LINE_PO_LIST()
        {
            InitializeComponent();
        }

        private void txtpono_TextChanged(object sender, EventArgs e)
        {
            
            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == dataGridView1.Columns["btnupdatelayqty"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(dataGridView1["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (dataGridView1["pono", e.RowIndex].Value.ToString());

                PRODUCTION.laywisestitchqtylist f = new garment_erp2.PRODUCTION.laywisestitchqtylist();

                f._PONO = (_pono.Trim());
                f._markerid = Convert.ToInt32(_id);
                this.Close();
                f.Show();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            dataGridView1.Columns.Clear();
            if (e.KeyCode== Keys.Enter )
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = null;
                dataGridView1.DataSource = null;
                dt = bal.getallitemdetailsbyname_itemmaster("GETPOWISEMARKERLISTbypono", txtpono.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor1(dataGridView1);
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    dataGridView1.Columns.Add(btn);
                    btn.HeaderText = "LayerQty";
                    btn.Text = "Click Me";
                    btn.Name = "btnupdatelayqty";
                    btn.Width = 90;
                    btn.UseColumnTextForButtonValue = true;
                }

            }
        }

        private void SEWING_LINE_PO_LIST_Load(object sender, EventArgs e)
        {

        }
    }
}
