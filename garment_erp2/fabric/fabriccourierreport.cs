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
    public partial class fabriccourierreport : Form
    {
        string _chargable = "";
        string _type = "";
        public fabriccourierreport()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void fabriccourierreport_Load(object sender, EventArgs e)
        {
            comboBox1.Text = "IMPORT";
            dateTimePicker1.Enabled = false;
            dateTimePicker2.Enabled = false;
            TXTSENDER.Enabled = false;
            txtawbno.Enabled = false;
            bind_sender();

            if (RBTCHARGEBLE.Checked == true)
            {
                _chargable = "CHARGES";
            }
            if (RBTFREE.Checked == true)
            {
                _chargable = "FREE";
            }

            _type = comboBox1.Text;
            
            bind_grid(_chargable, _type);
        }

        private void bind_grid(string _chargable, string _type)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvtrimsreport.DataSource = null;
            dt = bal.IU_fabricdetails4("couriertypefabricreport", _chargable, _type);
            gvtrimsreport.DataSource = dt;

        }

        private void bind_grid()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvtrimsreport.DataSource = null;
            dt = bal.Getpklist("couriertypefabricreport");
            gvtrimsreport.DataSource = dt;

        }

        private void bind_sender()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.Getpklist("couriertypefabricreport_supplier");
            if (dt.Rows.Count > 0)
            {


                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    loc1.Insert(i, dt.Rows[i]["couriercompany"].ToString());
                    TXTSENDER.AutoCompleteCustomSource = loc1;

                }
            }
            else { TXTSENDER.AutoCompleteCustomSource.Clear(); }

        }

        private void BTNLPONO_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();

            if (RBTCHARGEBLE.Checked == true)
            {
                _chargable = "CHARGES";
            }
            if (RBTFREE.Checked == true)
            {
                _chargable = "FREE";
            }
            _type = comboBox1.Text;
            
            //bind_grid(_chargable, _type);
            gvtrimsreport.DataSource = null;
            dt = bal.IU_fabricdetails4("couriertypefabricreport", _chargable, _type);

            gvtrimsreport.DataSource = dt;

            gvtrimsreport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            gvtrimsreport.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            gvtrimsreport.AllowUserToOrderColumns = true;
            
            gvtrimsreport.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvtrimsreport.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvtrimsreport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvtrimsreport.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvtrimsreport.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvtrimsreport.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvtrimsreport.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvtrimsreport.GridColor = Color.Black;
            this.gvtrimsreport.BorderStyle = BorderStyle.FixedSingle;
            this.gvtrimsreport.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvtrimsreport.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvtrimsreport.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;



            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;

            if (dt.Rows.Count > 0)
            {

                this.Text = "FABRIC COURIER REPORT";
                this.Enabled = true;

                if (chkdate.Checked == true)
                {
                    dt = bal.Searchdatewisecourier1("searhcdatewisecourier", dateTimePicker1.Text, dateTimePicker2.Text, _chargable, _type);
                }
                if (chksender.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "couriercompany= '" + TXTSENDER.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (chkawbno.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "awbno= '" + txtawbno.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }

                gvtrimsreport.DataSource = dt;


                gvtrimsreport.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvtrimsreport.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvtrimsreport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvtrimsreport.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvtrimsreport.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                gvtrimsreport.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                gvtrimsreport.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                this.gvtrimsreport.GridColor = Color.Black;
                this.gvtrimsreport.BorderStyle = BorderStyle.FixedSingle;
                this.gvtrimsreport.CellBorderStyle =
                    DataGridViewCellBorderStyle.Single;
                this.gvtrimsreport.RowHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;
                this.gvtrimsreport.ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;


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

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dateTimePicker1.Enabled = true; dateTimePicker2.Enabled = true; dateTimePicker1.Focus();
            }
            else if (chkdate.Checked == false)
            {
                dateTimePicker1.Enabled = false; dateTimePicker2.Enabled = false;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chksender.Checked == true)
            {
                TXTSENDER.Enabled = true; TXTSENDER.Focus();
            }
            else if (chksender.Checked == false)
            {
                TXTSENDER.Enabled = false; TXTSENDER.Text = "";

            }
        }

        private void chkawbno_CheckedChanged(object sender, EventArgs e)
        {
            if (chkawbno.Checked == true)
            {
                txtawbno.Enabled = true; txtawbno.Focus();
            }
            else if (chkawbno.Checked == false)
            {
                txtawbno.Enabled = false; txtawbno.Text = "";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            chkawbno.Checked = false;
            chkdate.Checked = false; chksender.Checked = false;
        }

        private void RBTCHARGEBLE_CheckedChanged(object sender, EventArgs e)
        {
            if (RBTCHARGEBLE.Checked == true)
            {
                RBTCHARGEBLE.Checked = true;
                RBTFREE.Checked = false;
            }

            BTNLPONO.PerformClick();
        }

        private void RBTFREE_CheckedChanged(object sender, EventArgs e)
        {
            if (RBTFREE.Checked == true)
            {
                RBTFREE.Checked = true;
                RBTCHARGEBLE.Checked = false;
                BTNLPONO.PerformClick();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //take print for awbno
            //fabriccouriers.rpt



            try
            {

                //decimal ostk = 0;

                System.Data.DataTable dtreport = new System.Data.DataTable();
                BAL_booking bal = new BAL_booking();
                if (txtawbno.Text != "")
                {
                    dtreport = bal.IU_fabricdetails("getfabricawbno", txtawbno.Text.ToString());
                    if (dtreport.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report("fabriccouriers", "", dtreport, "P");
                        r.Show();
                    }
                    else
                    {
                        MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                }
                else
                {
                    MessageBox.Show("Please Enter Awbno!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }


            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }

        }
    }
}
