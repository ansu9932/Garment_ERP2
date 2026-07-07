using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.POCONTROLCHART
{
    public partial class POCONTROLCHARTLIST : Form
    {
        public POCONTROLCHARTLIST()
        {
            InitializeComponent();
        }

        private void POCONTROLCHARTLIST_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            bind_grid();
        }

        private void bind_grid()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null; gvpocontrolchartlistitemlist.DataSource = dt;
            dt = bal.pocontrolchart("pocontrolchart");
            if (dt.Rows.Count > 0)
            {
                gvpocontrolchartlistitemlist.DataSource = dt;
                Common.gridcolor2(gvpocontrolchartlistitemlist);
            }
        }

        private void rbtsummary_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtsummary.Checked == true)
            { posummary(); }
            else if (rbtbrandwisesummary.Checked == true) { BRANDWISEPOCONTROLCHARTLIST(); }
            else if (rbtproductwisesummary.Checked == true) { PRODUCTWISEPOCONTROLCHARTLIST(); }
            else if (rbtbrandwiseposummary.Checked == true) { POWISESUMMARY(); }
        }

        private void posummary()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null; gvsummary.DataSource = dt;
            dt = bal.pocontrolchart("POCONTROLCHARTSUMMARY");
            if (dt.Rows.Count > 0)
            {
                gvsummary.DataSource = dt;
                Common.gridcolor2(gvsummary);
            }
        }
        private void BRANDWISEPOCONTROLCHARTLIST()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null; gvsummary.DataSource = dt;
            dt = bal.pocontrolchart("BRANDWISEPOCONTROLCHARTLIST");
            if (dt.Rows.Count > 0)
            {
                gvsummary.DataSource = dt;
                Common.gridcolor2(gvsummary);
            }
        }

        private void PRODUCTWISEPOCONTROLCHARTLIST()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null; gvsummary.DataSource = dt;
            dt = bal.pocontrolchart("PRODUCTWISEPOCONTROLCHARTLIST");
            if (dt.Rows.Count > 0)
            {
                gvsummary.DataSource = dt;
                Common.gridcolor2(gvsummary);
            }
        }
        private void POWISESUMMARY()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null; gvsummary.DataSource = dt;
            dt = bal.pocontrolchart("POWISESUMMARY");
            if (dt.Rows.Count > 0)
            {
                gvsummary.DataSource = dt;
                Common.gridcolor2(gvsummary);
            }
        }

        private void rbtbrandwisesummary_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtsummary.Checked == true)
            { posummary(); }
            else if (rbtbrandwisesummary.Checked == true) { BRANDWISEPOCONTROLCHARTLIST(); }
            else if (rbtproductwisesummary.Checked == true) { PRODUCTWISEPOCONTROLCHARTLIST(); }
            else if (rbtbrandwiseposummary.Checked == true) { POWISESUMMARY(); }
        }

        private void rbtbrandwiseposummary_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtsummary.Checked == true)
            { posummary(); }
            else if (rbtbrandwisesummary.Checked == true) { BRANDWISEPOCONTROLCHARTLIST(); }
            else if (rbtproductwisesummary.Checked == true) { PRODUCTWISEPOCONTROLCHARTLIST(); }
            else if (rbtbrandwiseposummary.Checked == true) { POWISESUMMARY(); }
        }

        private void rbtproductwisesummary_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtsummary.Checked == true)
            { posummary(); }
            else if (rbtbrandwisesummary.Checked == true) { BRANDWISEPOCONTROLCHARTLIST(); }
            else if (rbtproductwisesummary.Checked == true) { PRODUCTWISEPOCONTROLCHARTLIST(); }
            else if (rbtbrandwiseposummary.Checked == true) { POWISESUMMARY(); }
        }

        private void TXTPONO_KeyDown(object sender, KeyEventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null; gvpocontrolchartlistitemlist.DataSource = dt;

            if (e.KeyCode == Keys.Enter)
            {
                
                dt = bal.getpocontrolchartlistbypono("getpocontrolchartlistbypono", TXTPONO.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvpocontrolchartlistitemlist.DataSource = dt;
                    Common.gridcolor2(gvpocontrolchartlistitemlist);
                }
            }

        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvpocontrolchartlistitemlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
