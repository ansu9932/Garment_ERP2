using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PerformaInvoice
{
    public partial class ReadyToConfirmedPerformaInvoice : Form
    {
        public ReadyToConfirmedPerformaInvoice()
        {
            InitializeComponent();
        }

        private void _txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {


                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                GVSummary.Columns.Clear();
                dt = balacc.GetPOBaseDetailsPINo("GetPOBaseDetailsPINo", _txtpono.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    GVSummary.DataSource = dt;
                    Common.gridcolor2(GVSummary);


                    DataGridViewButtonColumn btnconvert1 = new DataGridViewButtonColumn();

                    GVSummary.Columns.Add(btnconvert1);
                    btnconvert1.HeaderText = "Confirmed";
                    btnconvert1.Text = "Confirmed";
                    btnconvert1.Name = "btnConfirmed";
                    btnconvert1.UseColumnTextForButtonValue = true;
                }


                balacc = new bal_add_accountinvoice();
                dt = new DataTable();
                dt = balacc.GetPOBaseDetailsPINo("GetPOBaseDetailsPINo_Confirmed", _txtpono.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);

                }
            }
        }

        private void GVSummary_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();


            if (e.ColumnIndex == GVSummary.Columns["btnConfirmed"].Index && e.RowIndex >= 0)
            {
                Int32 _id = 0;
                _id = Convert.ToInt32(GVSummary["styleorderitemid", e.RowIndex].Value.ToString());

                DataTable dt = new DataTable();
                balacc.UPDATEBYSTYLEORDERITEMIDANDPI("UPDATEBYSTYLEORDERITEMIDANDPI", _id, Common.Username1);


                balacc = new bal_add_accountinvoice();
                dt = new DataTable();
                GVSummary.Columns.Clear();
                dt = balacc.GetPOBaseDetailsPINo("GetPOBaseDetailsPINo", _txtpono.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    GVSummary.DataSource = dt;
                    Common.gridcolor2(GVSummary);


                    DataGridViewButtonColumn btnconvert1 = new DataGridViewButtonColumn();

                    GVSummary.Columns.Add(btnconvert1);
                    btnconvert1.HeaderText = "Confirmed";
                    btnconvert1.Text = "Confirmed";
                    btnconvert1.Name = "btnConfirmed";
                    btnconvert1.UseColumnTextForButtonValue = true;
                }


                balacc = new bal_add_accountinvoice();
                dt = new DataTable();
                dt = balacc.GetPOBaseDetailsPINo("GetPOBaseDetailsPINo_Confirmed", _txtpono.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);

                }
                //UPDATEBYSTYLEORDERITEMIDANDPI
            }
        }
    }
}
