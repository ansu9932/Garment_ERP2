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
    public partial class EMTBOOKINGLIST : Form
    {
        public EMTBOOKINGLIST()
        {
            InitializeComponent();
        }

        private void EMTBOOKINGLIST_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            GVDC.DataSource = dt;
            GVDC.Columns.Clear();
            dt = balmaster.EMTBookinglIST("EMTBookinglIST");
            if (dt.Rows.Count > 0)
            {
                GVDC.DataSource = dt;
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                GVDC.Columns.Add(btn1);
                btn1.HeaderText = "TO BE ISSUE";
                btn1.Text = "Click Me..";
                btn1.Name = "btnproceed";
                btn1.Width = 100;
                btn1.UseColumnTextForButtonValue = true;

                Common.gridcolor2(GVDC);

            }
        }

        private void GVDC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVDC.Columns["btnproceed"].Index && e.RowIndex >= 0)
            {
                EMT_DEPT.updatedeleveryconformation LIST = new updatedeleveryconformation();
                LIST._Stylename = GVDC["stylename", e.RowIndex].Value.ToString().Trim();
                LIST._bookeddate = GVDC["BOOKED QTY", e.RowIndex].Value.ToString().Trim();
                LIST._dcdate = GVDC["DC DATE", e.RowIndex].Value.ToString().Trim();
                LIST._IssuedBox = GVDC["BOOKED CRTN", e.RowIndex].Value.ToString().Trim();
                LIST._mdanumber = GVDC["mdanumber", e.RowIndex].Value.ToString().Trim();
                LIST._Issuedqty = GVDC["BOOKED QTY", e.RowIndex].Value.ToString().Trim();
                LIST.Show();
                this.Close();

            }


        }

        private void GVDC_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
