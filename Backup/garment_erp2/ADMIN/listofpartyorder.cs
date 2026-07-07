using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class listofpartyorder : Form
    {
        public string _from = string.Empty;
        public string _to = string.Empty;

        public listofpartyorder()
        {
            InitializeComponent();
        }

        private void listofpartyorder_Load(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_bomlist3("getbookingdescbydelever", _from, _to);
            gvpartyorderlist.DataSource = dt;
            label1.Text = "FROM : - " + _from.ToUpper();
            label2.Text = "TO: - " + _to.ToUpper();

            gvpartyorderlist.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            gvpartyorderlist.AllowUserToOrderColumns = true;

            gvpartyorderlist.Columns["REGID"].Visible = false;
            gvpartyorderlist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvpartyorderlist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvpartyorderlist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvpartyorderlist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvpartyorderlist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvpartyorderlist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvpartyorderlist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvpartyorderlist.GridColor = Color.Black;
            this.gvpartyorderlist.BorderStyle = BorderStyle.FixedSingle;
            this.gvpartyorderlist.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvpartyorderlist.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvpartyorderlist.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }

        private void gvpartyorderlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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
