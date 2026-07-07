using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ACCOUNT
{
    public partial class courierreport : Form
    {
        DataTable dt = new DataTable();
        BO_Add_ImportExportMerch objcourier = new BO_Add_ImportExportMerch();
        BAL_ImportExportMerch balcourier = new BAL_ImportExportMerch();
        DataTable main = new DataTable();
        public courierreport()
        {
            InitializeComponent();
        }

        public void control_disable()
        {
            ddlawbno.Enabled = false;
            cmbinvoiceno.Enabled = false;
            cmbsender.Enabled = false;
            cmbreceiver.Enabled = false;

        }
        public void control_enable()
        {
            ddlawbno.Enabled = true;
            cmbinvoiceno.Enabled = true;
            cmbsender.Enabled = true;

        }
        private void courierreport_Load(object sender, EventArgs e)
        {
            control_disable();
            BIND_INVOICE();
            bind_merchname(); bind_receiver();
            bind_invoicedetails();
        }

        private void bind_invoicedetails()
        {
            BAL_booking bal2 = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal2.GetPACKINGLIST("getinvoicedetails");
            if (dt.Rows.Count > 0)
            {
                gvtrimsreport.DataSource = dt;
                Common.gridcolor1(gvtrimsreport);
            }
        }
        public void bind_receiverbyinvoiceno()
        {
            BAL_booking bal2 = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal2.GETPACKINGLIST("getreceiverbyinvoiceno", cmbinvoiceno.Text.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                cmbreceiver.DataSource = dt;
                cmbreceiver.DisplayMember = "receiver";
                cmbreceiver.ValueMember = "receiver";
            }

        }

        public void bind_merchnamebyinvoiceno()
        {
            BAL_booking bal2 = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal2.GETPACKINGLIST("getsenderlistbyinvoiceno", cmbinvoiceno.Text.Trim().ToUpper());
            
            if (dt.Rows.Count > 0)
            {
                cmbsender.DataSource = dt;
                cmbsender.DisplayMember = "sender";
                cmbsender.ValueMember = "sender";
            }

        }
        public void bind_receiver()
        {
            BAL_booking bal2 = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal2.GetPACKINGLIST("getreceiver");
            if (dt.Rows.Count > 0)
            {
                cmbreceiver.DataSource = dt;
                cmbreceiver.DisplayMember = "receiver";
                cmbreceiver.ValueMember = "receiver";
            }

        }

        public void bind_merchname()
        {
            BAL_booking bal2 = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal2.GetPACKINGLIST("getsenderlist");
            if (dt.Rows.Count > 0)
            {
                cmbsender.DataSource = dt;
                cmbsender.DisplayMember = "sender";
                cmbsender.ValueMember = "sender";
            }

        }

        private void BIND_INVOICE()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GetPACKINGLIST("getinvoicenolist");
            if (dt != null && dt.Rows.Count > 0)
            {
                cmbinvoiceno.DataSource = dt;
                cmbinvoiceno.DisplayMember = "invoiceno";
                cmbinvoiceno.ValueMember = "invoiceno";

            }

        }

        private void gvtrimsreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvtrimsreport_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvtrimsreport.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvtrimsreport.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            lbltotal.Text = "Sum: " + sumNumbers.ToString();
        }

        private void BTNLPONO_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GetPACKINGLIST("getinvoicedetails");
            if (dt != null && dt.Rows.Count > 0)
            {
                gvtrimsreport.DataSource = dt;
                if (checkBox2.Checked == true)
                {
                    DataView dv1111111111 = new DataView();
                    dv1111111111 = dt.DefaultView;
                    dv1111111111.RowFilter = "awbno= '" + (ddlawbno.Text.ToString()) + "'";
                    dt = dv1111111111.ToTable();

                }
                if (chksender.Checked == true)
                {
                    DataView dv1111111111 = new DataView();
                    dv1111111111 = dt.DefaultView;
                    dv1111111111.RowFilter = "sender= '" + (cmbsender.Text.ToString().Trim()) + "'";
                    dt = dv1111111111.ToTable();

                }
                if (chkinvoiceno.Checked == true)
                {
                    DataView dv1111111111 = new DataView();
                    dv1111111111 = dt.DefaultView;
                    dv1111111111.RowFilter = "Invoiceno= '" + (cmbinvoiceno.Text.ToString().Trim()) + "'";
                    dt = dv1111111111.ToTable();

                }
                if (chkreciver.Checked == true)
                {
                    DataView dv1111111111 = new DataView();
                    dv1111111111 = dt.DefaultView;
                    dv1111111111.RowFilter = "receiver= '" + (cmbreceiver.Text.ToString().Trim()) + "'";
                    dt = dv1111111111.ToTable();

                }
                main = dt;
                gvtrimsreport.DataSource = dt;
                Common.gridcolor1(gvtrimsreport);

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                ddlawbno.Focus(); ddlawbno.Enabled = true;
            }
            else if (checkBox2.Checked == false)
            {
                ddlawbno.Enabled = false; ddlawbno.Text = "";
            }
        }

        private void chkinvoiceno_CheckedChanged(object sender, EventArgs e)
        {
            if (chkinvoiceno.Checked == true)
            {
                cmbinvoiceno.Enabled = true; cmbinvoiceno.Focus();
            }
            else if (chkinvoiceno.Checked == false)
            {
                cmbinvoiceno.Enabled = false; cmbinvoiceno.Text = "";
            }
        }

        private void chksender_CheckedChanged(object sender, EventArgs e)
        {
            if (chksender.Checked == true)
            {
                cmbsender.Enabled = true; cmbsender.Focus();
            }
            else if (chksender.Checked == false)
            {
                cmbsender.Enabled = false; cmbsender.Text = ""; bind_merchname();
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            //BOM-PRINT OPTION 

            BAL_booking bal = new BAL_booking();

            if (main.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report("ALLDATAaccountcourierreport", "", main, "L");
                r.Show();
            }

        }

        private void chkreciver_CheckedChanged(object sender, EventArgs e)
        {
            if (chkreciver.Checked == true)
            {
                cmbreceiver.Enabled = true; cmbreceiver.Focus();
            }
            else if (chksender.Checked == false)
            {
                cmbreceiver.Enabled = false; cmbreceiver.Text = ""; bind_receiver();
            }
        }

        private void cmbinvoiceno_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chkinvoiceno.Checked == true)
            {
                bind_merchnamebyinvoiceno();
                bind_receiverbyinvoiceno();
            }
        }
    }
}
