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

    public partial class factorytofactoryhistry : Form
    {
        DataTable dtmain = new DataTable();
        public factorytofactoryhistry()
        {
            InitializeComponent();
        }

        private void factorytofactoryhistry_Load(object sender, EventArgs e)
        {
            Control_Disable();
            //bind_sender();
            //bind_receiver();
            bind_factorytofactoryhistry();
        }
        private void Control_Disable()
        {
            dptfrom.Enabled = false;
            dptto.Enabled = false;
            txtlpono.Enabled = false;
            txtpono.Enabled = false;
            txtreceiver.Enabled = false;
            txtsender.Enabled = false;
            txtcolor.Enabled = false;
            txtetfno.Enabled = false;
            txtdonumber.Enabled = false;
        }
        private void Control_Enable()
        {
            dptfrom.Enabled = false;
            dptto.Enabled = false;
            txtlpono.Enabled = false;
            txtpono.Enabled = false;
            txtreceiver.Enabled = false;
            txtsender.Enabled = false;
            txtcolor.Enabled = false;
            txtetfno.Enabled = false;
            txtdonumber.Enabled = false;
        }

        private void bind_receiver()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.GETPACKINGLIST("getreceiver");
            if (dt.Rows.Count > 0)
            {


                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i]["tofactoryname"].ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtreceiver.AutoCompleteCustomSource = loc1;
            }
            else { txtreceiver.AutoCompleteCustomSource.Clear(); }

        }

        private void bind_sender()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.GETPACKINGLIST("getsender");
            if (dt.Rows.Count > 0)
            {


                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i]["senderfactoryname"].ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtsender.AutoCompleteCustomSource = loc1;
            }
            else { txtsender.AutoCompleteCustomSource.Clear(); }

        }

        private void bind_factorytofactoryhistry()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dtmain = null;
            GVfactorytofactoryhis.DataSource = null;
            dt = bal.Getpklist("fcytofcyhistryreport");
            if (dt.Rows.Count > 0)
            {
                dtmain = dt;
                GVfactorytofactoryhis.DataSource = dt;
                Common.gridcolor1(GVfactorytofactoryhis);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bind_factorytofactoryhistry();
        }
        private void SetBorderAndGridlineStyles()
        {
            this.GVfactorytofactoryhis.GridColor = Color.Black;
            this.GVfactorytofactoryhis.BorderStyle = BorderStyle.FixedSingle;
            this.GVfactorytofactoryhis.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.GVfactorytofactoryhis.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.GVfactorytofactoryhis.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            GVfactorytofactoryhis.DataSource = null;
            BAL_booking bal = new BAL_booking();
            dtmain = bal.Getpklist("fcytofcyhistryreport");
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;

            if (dtmain.Rows.Count > 0)
            {
                if (chkdate.Checked == true)
                {
                    dtmain = bal.Getpklistbydatewise("getfabricFACTORYTOFACTORYcdatewise", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMM/yyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMM/yyy"));

                }
                if (chksender.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dtmain.DefaultView;
                    dv1.RowFilter = "sender= '" + txtsender.Text.Trim().ToUpper() + "'";
                    dtmain = dv1.ToTable();

                }
                if (chkreceiver.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dtmain.DefaultView;
                    dv1.RowFilter = "receiver= '" + txtreceiver.Text.Trim().ToUpper() + "'";
                    dtmain = dv1.ToTable();

                }
                if (chkslpono.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dtmain.DefaultView;
                    dv1.RowFilter = "lpono= '" + txtlpono.Text.Trim().ToUpper() + "'";
                    dtmain = dv1.ToTable();

                }
                if (chketfno.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dtmain.DefaultView;
                    dv1.RowFilter = "etfno= '" + txtetfno.Text.Trim().ToUpper() + "'";
                    dtmain = dv1.ToTable();

                }
                if (chkcolor.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dtmain.DefaultView;
                    dv1.RowFilter = "color= '" + txtcolor.Text.Trim().ToUpper() + "'";
                    dtmain = dv1.ToTable();

                }
                if (chkpono.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dtmain.DefaultView;
                    dv1.RowFilter = "pono= '" + txtpono.Text.Trim().ToUpper() + "'";
                    dtmain = dv1.ToTable();

                }
                if (checkBox1.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dtmain.DefaultView;
                    dv1.RowFilter = "donumber= '" + txtdonumber.Text.Trim().ToUpper() + "'";
                    dtmain = dv1.ToTable();

                }

                this.Text = "FACTORY TO FACTORY GOODS TRANSFER DETAILS";
                this.Enabled = true;

                GVfactorytofactoryhis.DataSource = dtmain;
            }
            else
            {
                GVfactorytofactoryhis.DataSource = null;
                MessageBox.Show("MATCHED DATA NOT FOUND!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Control_Disable(); bind_factorytofactoryhistry(); 
        }

        private void GVfactorytofactoryhis_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < GVfactorytofactoryhis.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(GVfactorytofactoryhis.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            tlblPriceTotal.Text = "Sum: " + sumNumbers.ToString();
            tlblSelectedCellsTotal.Text = "Total Selected: " + GVfactorytofactoryhis.SelectedCells.Count.ToString();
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

        private void chksender_CheckedChanged(object sender, EventArgs e)
        {
            if (chksender.Checked == true)
            {
                txtsender.Enabled = true; txtsender.Focus(); txtsender.Text = "";
            }
            else if (chksender.Checked == false)
            {
                txtsender.Enabled = false; txtsender.Text = "";
            }
        }

        private void chkreceiver_CheckedChanged(object sender, EventArgs e)
        {
            if (chkreceiver.Checked == true)
            {
                txtreceiver.Enabled = true; txtreceiver.Focus(); txtreceiver.Text = "";
            }
            else if (chkreceiver.Checked == false)
            {
                txtreceiver.Enabled = false; txtreceiver.Text = "";
            }
        }

        private void chkpono_CheckedChanged(object sender, EventArgs e)
        {
            if (chkpono.Checked == true)
            {
                txtpono.Enabled = true; txtpono.Focus(); txtpono.Text = "";
            }
            else if (chkpono.Checked == false)
            {
                txtpono.Enabled = false; txtpono.Text = "";
            }
        }

        private void chkslpono_CheckedChanged(object sender, EventArgs e)
        {
            if (chkpono.Checked == true)
            {
                txtlpono.Enabled = true; txtlpono.Focus(); txtlpono.Text = "";
            }
            else if (chkpono.Checked == false)
            {
                txtlpono.Enabled = false; txtlpono.Text = "";
            }
        }

        private void chketfno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketfno.Checked == true)
            {
                txtetfno.Enabled = true; txtetfno.Focus(); txtetfno.Text = "";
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
                txtcolor.Enabled = true; txtcolor.Focus(); txtcolor.Text = "";
            }
            else if (chkcolor.Checked == false)
            {
                txtcolor.Enabled = false; txtcolor.Text = "";
            }
        }

        private void GVfactorytofactoryhis_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void txtsender_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                this.btnDelete.PerformClick();
            }
        }

        private void txtreceiver_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                this.btnDelete.PerformClick();
            }
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                this.btnDelete.PerformClick();
            }
        }

        private void txtlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                this.btnDelete.PerformClick();
            }
        }

        private void txtetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                this.btnDelete.PerformClick();
            }
        }

        private void txtcolor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                this.btnDelete.PerformClick();
            }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            ////get print priview
            
            try
            {
                if (DialogResult.Yes == MessageBox.Show("DO You Want to Print Record?", "DO Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    //decimal ostk = 0;

                    System.Data.DataTable dtreport = new System.Data.DataTable();
                    dtreport = dtmain;
                    if (dtreport.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report("FABRICDOPRINT", "", dtreport, "P");
                        r.Show();
                    }
                    else
                    {
                        MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }


                }

            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                txtdonumber.Enabled = true; txtdonumber.Text = ""; txtdonumber.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                txtdonumber.Enabled = false; txtdonumber.Text = ""; 
            }
        }

        private void txtdonumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                this.btnDelete.PerformClick();
            }
        }
    }
}
