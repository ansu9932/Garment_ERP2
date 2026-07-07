using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class bomindexlist : Form
    {
        public DataTable dt = null;
        public DataTable dtbrand = null;
        public DataTable dtcolor = null;
        DataTable merg = new DataTable();
        public bomindexlist()
        {
            InitializeComponent();
        }

        private void bomindexlist_Load(object sender, EventArgs e)
        {
            if (dt.Rows.Count > 0)
            {
                gvbomindex.DataSource = dt;
                gvbomindex.Columns["regid"].Visible = false;
                gvbomindex.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvbomindex.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvbomindex.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvbomindex.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvbomindex.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                gvbomindex.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                gvbomindex.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                this.gvbomindex.GridColor = Color.Black;
                this.gvbomindex.BorderStyle = BorderStyle.FixedSingle;
                this.gvbomindex.CellBorderStyle =
                    DataGridViewCellBorderStyle.Single;
                this.gvbomindex.RowHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;
                this.gvbomindex.ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;

            }

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

            gvbomindex.DataSource = dtbrand;
            gvbomindex.Columns["regid"].Visible = false;
            gvbomindex.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvbomindex.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvbomindex.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvbomindex.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvbomindex.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvbomindex.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvbomindex.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvbomindex.GridColor = Color.Black;
            this.gvbomindex.BorderStyle = BorderStyle.FixedSingle;
            this.gvbomindex.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvbomindex.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvbomindex.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            gvbomindex.DataSource = dtcolor;
            gvbomindex.Columns["regid"].Visible = false;
            gvbomindex.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvbomindex.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvbomindex.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvbomindex.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvbomindex.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvbomindex.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvbomindex.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvbomindex.GridColor = Color.Black;
            this.gvbomindex.BorderStyle = BorderStyle.FixedSingle;
            this.gvbomindex.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvbomindex.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvbomindex.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            gvbomindex.DataSource = dt;
            gvbomindex.Columns["regid"].Visible = false;
            gvbomindex.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvbomindex.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvbomindex.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvbomindex.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvbomindex.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvbomindex.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvbomindex.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvbomindex.GridColor = Color.Black;
            this.gvbomindex.BorderStyle = BorderStyle.FixedSingle;
            this.gvbomindex.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvbomindex.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvbomindex.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }

        private void gvbomindex_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvbomindex.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvbomindex.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            tlblPriceTotal.Text = "GRAND TOTAL: " + sumNumbers.ToString();
            //tlblSelectedCellsTotal.Text = "Total Selected: " + gvpklist.SelectedCells.Count.ToString();
        }

        private void gvbomindex_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            DataGridViewRow tblrow = gvbomindex.Rows[e.RowIndex];


            if (tblrow.Cells["PO STATUS"].Value.ToString().ToUpper() == "ISSUED")
            {
                gvbomindex.Rows[e.RowIndex].Cells["PO STATUS"].Style.ForeColor = Color.Pink;
                gvbomindex.Rows[e.RowIndex].Cells["PO STATUS"].Style.BackColor = Color.Green;

            }

            if (tblrow.Cells["PO STATUS"].Value.ToString().ToUpper() == "PENDING")
            {
                gvbomindex.Rows[e.RowIndex].Cells["PO STATUS"].Style.ForeColor = Color.Black;
                gvbomindex.Rows[e.RowIndex].Cells["PO STATUS"].Style.BackColor = Color.BurlyWood;
            }
            if (tblrow.Cells["PO STATUS"].Value.ToString().ToUpper() == "CANCEL")
            {
                gvbomindex.Rows[e.RowIndex].Cells["PO STATUS"].Style.ForeColor = Color.Black;
                gvbomindex.Rows[e.RowIndex].Cells["PO STATUS"].Style.BackColor = Color.Red;
            }


        }

        private void gvbomindex_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }
    }
}
