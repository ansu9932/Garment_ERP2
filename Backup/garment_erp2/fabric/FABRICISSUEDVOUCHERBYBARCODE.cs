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
    public partial class FABRICISSUEDVOUCHERBYBARCODE : Form
    {
        public string _PONO = string.Empty;
        public string _etfno = string.Empty;
        public string _color = string.Empty;
        public string _lpono = string.Empty;

        public FABRICISSUEDVOUCHERBYBARCODE()
        {
            InitializeComponent();
        }

        private void txtpono_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;


                dt = bal.getcolorwiseqty1("getfabricbombypono", txtpono.Text);

                if (dt.Rows.Count > 0 && dt != null)
                {
                    gvpolist.DataSource = dt;
                    Common.gridcolor1(gvpolist);
                }

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                gvpolist.Columns.Add(btn);
                btn.HeaderText = "PO";
                btn.Text = "ISSUE";
                btn.Name = "btnpo";
                btn.Width = 100;
                btn.UseColumnTextForButtonValue = true;

            }
        }

        private void gvpolist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == gvpolist.Columns["btnpo"].Index && e.RowIndex >= 0)
            {
                _etfno = Convert.ToString(gvpolist["ETFNO", e.RowIndex].Value.ToString());
                _color = Convert.ToString(gvpolist["color", e.RowIndex].Value.ToString());
                _lpono = Convert.ToString(gvpolist["lpono", e.RowIndex].Value.ToString());
                _PONO = txtpono.Text.Trim();

                fabric.fabrissubarcdoe sv = new fabrissubarcdoe();
                sv._lpono = _lpono.ToString();
                sv._etfno = _etfno.Trim().ToUpper();
                sv._color = _color.Trim().ToUpper();
                this.Close();
                sv.Show();
            }
        }

        private void FABRICISSUEDVOUCHERBYBARCODE_Load(object sender, EventArgs e)
        {

        }
    }
}
