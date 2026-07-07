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
    public partial class SAMPLELINGDETAILS : Form
    {
        DataTable dtmain = new DataTable();
        public SAMPLELINGDETAILS()
        {
            InitializeComponent();
        }

        private void SAMPLELINGDETAILS_Load(object sender, EventArgs e)
        {
            Control_disable();
            bind_sampledetails();
            bind_brandname();
            bind_sampletype();
            bind_etfno();
            bind_color(); 
            bind_samplestatus();
        }

        private void Control_disable()
        {
            dptto.Enabled = false;
            dptfrom.Enabled = false;
            txtetno.Enabled = false;
            txtsampleid.Enabled = false;
            txtetfno.Enabled = false;
            txtcolor.Enabled = false;
            ddlsamplestuats.Enabled = false;
            ddlsampletype.Enabled = false;
            ddlbrandname.Enabled = false;
            
        }

        private void bind_color()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_fabricdetails5("bind_color_samplechart", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i][0].ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtcolor.AutoCompleteCustomSource = loc1;
            }
            else { txtcolor.AutoCompleteCustomSource.Clear(); }
        }

        private void bind_etfno()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_fabricdetails5("bind_etfno_samplechart", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i][0].ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtetfno.AutoCompleteCustomSource = loc1;
            }
            else { txtetfno.AutoCompleteCustomSource.Clear(); }
        }

        private void bind_samplestatus()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_fabricdetails5("getsamplestatus", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                ddlsamplestuats.DataSource = dt;
                ddlsamplestuats.DisplayMember = "status";
                ddlsamplestuats.ValueMember = "status";

            }

        }
        private void bind_sampletype()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_fabricdetails5("bind_smpletype_samplechart", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                ddlsampletype.DataSource = dt;
                ddlsampletype.DisplayMember = "sampletype";
                ddlsampletype.ValueMember = "sampletype";

            }
        }

        private void bind_brandname()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_fabricdetails5("bind_buyername_samplechart", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "buyername";
                ddlbrandname.ValueMember = "buyername";

            }
        }
        public void grid_color()
        {
            gvsamplechart.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvsamplechart.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvsamplechart.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvsamplechart.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvsamplechart.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvsamplechart.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvsamplechart.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvsamplechart.GridColor = Color.Black;
            this.gvsamplechart.BorderStyle = BorderStyle.FixedSingle;
            this.gvsamplechart.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvsamplechart.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvsamplechart.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }
        private void bind_sampledetails()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_samplereq bal = new BAL_samplereq();
            dt = bal.getpendingetno("selectall", Common.UserID);
            if (dt != null && dt.Rows.Count > 0)
            {
                gvsamplechart.DataSource = dt;
                gvsamplechart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                gvsamplechart.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                gvsamplechart.AllowUserToOrderColumns = true;
                //dataGridView1.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dtmain = dt;
                grid_color();

            }
        }

        private void gvsamplechart_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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
        private void txtcolor_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnsearch_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            BAL_samplereq bal1 = new BAL_samplereq();
            DataTable dt = new DataTable();

            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;

            dt = null;
            dt = bal1.getpendingetno("selectall", Common.UserID);
            if (dt != null && dt.Rows.Count > 0)
            {
                gvsamplechart.DataSource = dt;
                gvsamplechart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                gvsamplechart.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                gvsamplechart.AllowUserToOrderColumns = true;
                //dataGridView1.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dtmain = dt;
                grid_color();




                if (chkdate.Checked == true)
                {
                    dt = bal.IU_fabricdetailsdatewise("samplesearhcdatewisestock", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"));
                }

                if (chksampleid.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "sampleid= '" + txtsampleid.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (chketfno.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "etfno= '" + txtetfno.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (chkcolor.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "color= '" + txtcolor.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (chkbrandname.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "buyername= '" + ddlbrandname.Text + "'";
                    dt = dv11.ToTable();
                }
                if (chksampletype.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "sampletype= '" + ddlsampletype.Text + "'";
                    dt = dv11.ToTable();
                }
                if (chketno.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "etno= '" + txtetno.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (checkBox1.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "status= '" + ddlsamplestuats.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                this.Text = "SAMPLE CHART DETAILS";
                this.Enabled = true;
                dtmain = dt;
                gvsamplechart.DataSource = dtmain;

            }
        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dptfrom.Enabled = true; dptto.Enabled = true; dptfrom.Focus();
            }

            else if (chkdate.Checked == false)
            {
                dptfrom.Enabled = false; dptto.Enabled = false;
            }
        }

        private void chksampleid_CheckedChanged(object sender, EventArgs e)
        {
            if (chksampleid.Checked == true)
            {
                txtsampleid.Enabled = true; txtsampleid.Focus();
            }

            else if (chksampleid.Checked == false)
            {
                txtsampleid.Enabled = false; txtsampleid.Text = "";
            }
        }

        private void chketfno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketfno.Checked == true)
            {
                txtetfno.Enabled = true; txtetfno.Focus();
            }

            else if (chketfno.Checked == false)
            {
                txtetfno.Enabled = false; txtetfno.Text = "";
            }
        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcolor.Checked == true)
            {
                txtcolor.Enabled = true; txtcolor.Focus();
            }

            else if (chkcolor.Checked == false)
            {
                txtcolor.Enabled = false; txtcolor.Text = "";
            }
        }

        private void chkbrandname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbrandname.Checked == true)
            {

                ddlbrandname.Enabled = true; ddlbrandname.Focus();
            }

            else if (chkbrandname.Checked == false)
            {
                ddlbrandname.Enabled = false;
            }
        }

        private void chksampletype_CheckedChanged(object sender, EventArgs e)
        {
            if (chksampletype.Checked == true)
            {

                ddlsampletype.Enabled = true; ddlsampletype.Focus();
            }

            else if (chksampletype.Checked == false)
            {
                ddlsampletype.Enabled = false;
            }
        }

        private void chketno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketno.Checked == true)
            {

                txtetno.Enabled = true; txtetno.Focus();
            }

            else if (chketno.Checked == false)
            {
                txtetno.Enabled = false; txtetno.Text = "";
            }
        }

        private void txtsampleid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void txtetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void txtcolor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void txtetno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void ddlsampletype_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void ddlbrandname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            chkbrandname.Checked = false;
            chkcolor.Checked = false;
            chkdate.Checked = false;
            chketfno.Checked = false;
            chketno.Checked = false;
            chksampleid.Checked = false;
            chksampletype.Checked = false;
            btnsearch.PerformClick();
        }

        private void ddlsamplestuats_SelectedIndexChanged(object sender, EventArgs e)
        {
            //sampledetailsbystatus
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            if (checkBox1.Checked == true)
            {
                dt = bal.IU_fabricdetails("sampledetailsbystatus", ddlsamplestuats.Text.Trim());
                if (dt != null && dt.Rows.Count > 0)
                {
                    gvsamplechart.DataSource = dt;
                    gvsamplechart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                    gvsamplechart.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                    gvsamplechart.AllowUserToOrderColumns = true;
                    //dataGridView1.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    dtmain = dt;
                    grid_color();

                }
                else
                {
                    btnsearch.PerformClick();
                }
            }
        }

        private void ddlsampletype_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                ddlsamplestuats.Enabled = true;
            }
            else if (checkBox1.Checked == false)
            {
                ddlsamplestuats.Enabled = false;
                btnsearch.PerformClick();
            }

        }

        private void ddlsamplestuats_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }
    }
}
