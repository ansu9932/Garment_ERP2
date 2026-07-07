using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
namespace garment_erp2.fabricstore
{
    public partial class poissueddetails : Form
    {
        DataTable dtmain = new DataTable();

        public poissueddetails()
        {
            InitializeComponent();
        }

        private void poissueddetails_Load(object sender, EventArgs e)
        {
            control_disable();
            //BIND_POISSUEDDETAILS();
        }

        private void control_disable()
        {
            dptfrom.Enabled = false; dptto.Enabled = false;
            txtcolor.Enabled = false;
            TXTETFNO.Enabled = false;
            TXTPONO.Enabled = false;
            txtlpono.Enabled = false;
            txtcompanyrollno.Enabled = false;
            TXTFBDONO.Enabled = false;
        }

        private void BIND_POISSUEDDETAILS()
        {
            DataTable DT = new DataTable();
            BAL_booking bal = new BAL_booking();
            DT = null;
            //

            //DT = bal.Getcatelogwisesum("bind_poissueddetails", (txtgrvno.Text));

            DT = bal.Getpklist("bind_poissueddetails");

            gvfabricprint.DataSource = DT;


            gvfabricprint.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            gvfabricprint.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            gvfabricprint.AllowUserToOrderColumns = true;



            gvfabricprint.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvfabricprint.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


            gvfabricprint.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvfabricprint.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvfabricprint.RowHeadersDefaultCellStyle.BackColor = Color.Black;

            this.gvfabricprint.GridColor = Color.Black;
            this.gvfabricprint.BorderStyle = BorderStyle.FixedSingle;
            this.gvfabricprint.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvfabricprint.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvfabricprint.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }

        private void txtgrvno_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dtmain = null;
            //

            //DT = bal.Getcatelogwisesum("bind_poissueddetails", (txtgrvno.Text));

            dt = bal.Getpklist("bind_poissueddetails");

            dt = bal.IU_fabricdetails("bind_poissueddetails_allrolls", TXTETFNO.Text);
            if (dt.Rows.Count > 0)
            {
                if (chkdate.Checked == true)
                {
                    dt = bal.Getpklistbydatewise("getPOISSUEDDETAILSbysearchdatewise", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMM/yyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMM/yyy"));
                }

                if (chketfno.Checked == true)
                {
                    DataView dv111 = new DataView();
                    dv111 = dt.DefaultView;
                    dv111.RowFilter = "ETFNO= '" + TXTETFNO.Text.Trim().ToUpper() + "'";
                    dt = dv111.ToTable();

                }
                if (chkcolor.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "color='" + txtcolor.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();

                }
                if (chklpono1.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "lpono='" + txtlpono.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();

                }


                if (chklpono.Checked == true)
                {
                    DataView dv111 = new DataView();
                    dv111 = dt.DefaultView;
                    dv111.RowFilter = "PONO= '" + TXTPONO.Text.Trim().ToUpper() + "'";
                    dt = dv111.ToTable();

                }
                if (chkdate.Checked == true)
                {
                    dt = bal.Getpklistbydatewise("getPOISSUEDDETAILSbysearchdatewise", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMM/yyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMM/yyy"));
                }
                //dtmain = dt;


                if (chklpono.Checked == true)
                {
                    dtmain = bal.IU_fabricdetails5("getpoissuedrollsbyetfnoandpono", Convert.ToInt32(TXTPONO.Text));

                    DataView dv111 = new DataView();
                    dv111 = dtmain.DefaultView;
                    dv111.RowFilter = "PONO= '" + TXTPONO.Text.Trim().ToUpper() + "'";
                    dtmain = dv111.ToTable();


                    if (chketfno.Checked == true)
                    {
                        DataView dv1111 = new DataView();
                        dv1111 = dtmain.DefaultView;
                        dv1111.RowFilter = "ETFNO= '" + TXTETFNO.Text.Trim().ToUpper() + "'";
                        dtmain = dv1111.ToTable();

                    }
                    if (chkcolor.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dtmain.DefaultView;
                        dv11.RowFilter = "color='" + txtcolor.Text.Trim().ToUpper() + "'";
                        dtmain = dv11.ToTable();

                    }

                    if (chklpono.Checked == true)
                    {
                        DataView dv11111 = new DataView();
                        dv11111 = dtmain.DefaultView;
                        dv11111.RowFilter = "PONO= '" + TXTPONO.Text.Trim().ToUpper() + "'";
                        dt = dv11111.ToTable();

                    }
                }

            }
            else
            {
                if (chkdate.Checked == true)
                {
                    dt = bal.Getpklistbydatewise("getPOISSUEDDETAILSbysearchdatewise", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMM/yyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMM/yyy"));
                }
                //dtmain = dt;


                if (chklpono.Checked == true)
                {
                    dtmain = bal.IU_fabricdetails5("getpoissuedrollsbyetfnoandpono", Convert.ToInt32(TXTPONO.Text));

                    DataView dv111 = new DataView();
                    dv111 = dtmain.DefaultView;
                    dv111.RowFilter = "PONO= '" + TXTPONO.Text.Trim().ToUpper() + "'";
                    dtmain = dv111.ToTable();


                    if (chketfno.Checked == true)
                    {
                        DataView dv1111 = new DataView();
                        dv1111 = dtmain.DefaultView;
                        dv1111.RowFilter = "ETFNO= '" + TXTETFNO.Text.Trim().ToUpper() + "'";
                        dtmain = dv1111.ToTable();

                    }
                    if (chkcolor.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dtmain.DefaultView;
                        dv11.RowFilter = "color='" + txtcolor.Text.Trim().ToUpper() + "'";
                        dtmain = dv11.ToTable();

                    }
                    if (chklpono.Checked == true)
                    {
                        DataView dv1111 = new DataView();
                        dv1111 = dtmain.DefaultView;
                        dv1111.RowFilter = "PONO= '" + TXTPONO.Text.Trim().ToUpper() + "'";
                        dt = dv1111.ToTable();

                    }
                }

            }

            GVROLLS.DataSource = dt;
            gvfabricprint.DataSource = dtmain;

            Common.gridcolor2(gvfabricprint);

            Common.gridcolor2(GVROLLS);


        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            ////get print priview
            ////print TRIMS PURCHASE ORDER List

            try
            {
                if (DialogResult.Yes == MessageBox.Show("DO You Want to Print Record?", "PO ISSUED VOUCHER Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    //decimal ostk = 0;

                    System.Data.DataTable dtreport = new System.Data.DataTable();
                    BAL_booking bal = new BAL_booking();
                    if (checkBox1.Checked == false)
                    {
                        dtreport = dtmain;
                        if (dtreport.Rows.Count > 0)
                        {
                            rptViewer r = new rptViewer();
                            r.View_Report("POISSIEDDETAILS", "", dtreport, "P");
                            r.Show();
                        }
                        else
                        {
                            MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                    else
                    {
                        FABRICPRINTOPTION(Convert.ToInt32(TXTFBDONO.Text));

                    }

                }

            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }

        }
        private void FABRICPRINTOPTION(int _FBDONO)
        {
            System.Data.DataTable dtreport = new System.Data.DataTable();
            BAL_booking bal = new BAL_booking();

            //dtreport = balfb.poissuedfabricvoucherbyfbdono("poissuedfabricvoucherbyfbdono", _FBDONO);
            dtreport = bal.GETFABRICDETAILSBYDONUMBER("poissuedfabricvoucherbyfbdono", Convert.ToInt32(TXTFBDONO.Text.Trim()), Common.factoryname);
            if (dtreport.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report("NEWFBVOUCHERPRINT", "", dtreport, "L");
                r.Show();
            }
            else
            {
                MessageBox.Show("Matched Data Not Found......!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }
        private void gvfabricprint_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dptfrom.Enabled = true; dptto.Enabled = true;
                dptfrom.Focus();
            }
            else if (chkdate.Checked == false)
            {
                dptfrom.Enabled = false; dptto.Enabled = false;
            }
        }

        private void chklpono_CheckedChanged(object sender, EventArgs e)
        {
            if (chklpono.Checked == true)
            {
                TXTPONO.Enabled = true;
                TXTPONO.Text = ""; TXTPONO.Focus();

            }
            else if (chklpono.Checked == false)
            {
                TXTPONO.Enabled = false;
                TXTPONO.Text = ""; TXTPONO.Focus();
            }

        }

        private void chketfno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketfno.Checked == true)
            {
                TXTETFNO.Enabled = true;
                TXTETFNO.Text = ""; TXTETFNO.Focus();

            }
            else if (chketfno.Checked == false)
            {
                TXTETFNO.Enabled = false;
                TXTETFNO.Text = ""; TXTETFNO.Focus();
            }

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcolor.Checked == true)
            {
                txtcolor.Enabled = true;
                txtcolor.Text = ""; txtcolor.Focus();

            }
            else if (chkcolor.Checked == false)
            {
                txtcolor.Enabled = false;
                txtcolor.Text = ""; txtcolor.Focus();
            }
        }

        private void TXTPONO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void TXTETFNO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void txtcolor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }

        private void GVROLLS_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvfabricprint_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void CHKLPONO1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chklpono1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (chklpono1.Checked == true)
            {

                txtlpono.Enabled = true;
                txtlpono.Text = ""; txtlpono.Focus();

            }
            else if (chklpono1.Checked == false)
            {
                txtlpono.Enabled = false;
                txtlpono.Text = ""; txtlpono.Focus();
            }


        }

        private void txtlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void chkcmproll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcmproll.Checked == true)
            {
                txtcompanyrollno.Enabled = true; txtcompanyrollno.Focus();
            }
            else if (chkcmproll.Checked == false)
            {
                txtcompanyrollno.Enabled = false; txtcompanyrollno.Text = "";
            }
        }

        private void txtcompanyrollno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();

                if (chkcmproll.Checked == true)
                {
                    DataTable dt = new DataTable();
                    dt = bal.IU_bomlist1("searchbycompanyroll1", (txtcompanyrollno.Text.Trim()));
                    GVROLLS.DataSource = dt;

                }

            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                TXTFBDONO.Enabled = true; TXTFBDONO.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                TXTFBDONO.Enabled = false; TXTFBDONO.Text = "";
            }
        }

        private void TXTFBDONO_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            System.Data.DataTable dtreport = new System.Data.DataTable();

            BAL_booking bal = new BAL_booking();

            ////get print priview
            if (checkBox1.Checked == true)
            {

                dtreport = bal.GETFABRICDETAILSBYDONUMBER("GETFABRICDETAILSBYDONUMBER", Convert.ToInt32(TXTFBDONO.Text.Trim()),Common.factoryname);
            }
            if (dtreport.Rows.Count > 0)
            {

                try
                {
                    //decimal ostk = 0;


                    rptViewer r = new rptViewer();
                    r.View_Report("FABRICDOPRINT", "", dtreport, "P");
                    r.Show();

                }
                catch (Exception ex)
                {
                    //Clear_Grid_Check();
                    MessageBox.Show(ex.Message, "Error");
                }

            }
            else
            {
                MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }
    }
}