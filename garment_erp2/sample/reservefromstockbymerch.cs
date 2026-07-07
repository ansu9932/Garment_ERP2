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
    public partial class reservefromstockbymerch : Form
    {
        DataTable dtmain = new DataTable();
        public reservefromstockbymerch()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void reservefromstockbymerch_Load(object sender, EventArgs e)
        {
            Control_Disable();
            BIND_FABRIC_RESERVED();
            bind_merch();

        }

        private void bind_merch()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("findusernamefabricreservedfromstockbymerch");
            if (dt.Rows.Count > 0)
            {
                ddlmerch.DataSource = dt;
                ddlmerch.DisplayMember = "username";
                ddlmerch.ValueMember = "username";
                ddlmerch.SelectedIndex = 0;
            }


        }
        private void Control_Disable()
        {
            TXTCOLOR.Enabled = false;
            TXTETFNO.Enabled = false;
            TXTLPONO.Enabled = false;
            //dateTimePicker1.Enabled = false;
            //dateTimePicker2.Enabled = false;

        }

        private void BIND_FABRIC_RESERVED()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //updatestatusfroreserveqty_fabric
            dt = bal.IU_cuttingdept11("fabricreservedfromstockbymerch1");
            if (dt.Rows.Count > 0)
            {
                gvreservestockdetails.DataSource = dt;
                dtmain = dt;
            }
            else
            {
                dtmain = null;
                gvreservestockdetails.DataSource = dt;
                MessageBox.Show("NO RECORDS FOUND!");
            }

            gvreservestockdetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            gvreservestockdetails.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            gvreservestockdetails.AllowUserToOrderColumns = true;
                


            gvreservestockdetails.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvreservestockdetails.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvreservestockdetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvreservestockdetails.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvreservestockdetails.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvreservestockdetails.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvreservestockdetails.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvreservestockdetails.GridColor = Color.Black;
            this.gvreservestockdetails.BorderStyle = BorderStyle.FixedSingle;
            this.gvreservestockdetails.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvreservestockdetails.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvreservestockdetails.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkdate.Checked == true)
            //{
            //    dateTimePicker1.Enabled = true; dateTimePicker2.Enabled = true;
            //    dateTimePicker1.Focus();
            //}
            //else if (chkdate.Checked == false)
            //{
            //    dateTimePicker1.Enabled = false; dateTimePicker2.Enabled = false;

            //}
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                TXTLPONO.Enabled = true; TXTLPONO.Text = ""; TXTLPONO.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                TXTLPONO.Enabled = false; TXTLPONO.Text = "";
            }
        }

        private void chkitemname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemname.Checked == true)
            {

                TXTETFNO.Enabled = true; TXTETFNO.Text = ""; TXTETFNO.Focus();
            }
            else if (chkitemname.Checked == false)
            {
                TXTETFNO.Enabled = false; TXTETFNO.Text = "";
            }
        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcolor.Checked == true)
            {

                TXTCOLOR.Enabled = true; TXTCOLOR.Text = ""; TXTCOLOR.Focus();
            }
            else if (chkcolor.Checked == false)
            {
                TXTCOLOR.Enabled = false; TXTCOLOR.Text = "";
            }
        }

        private void chkmerch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmerch.Checked == true)
            {

                ddlmerch.Enabled = true; ddlmerch.Focus();
            }
            else if (chkmerch.Checked == false)
            {
                ddlmerch.Enabled = false;
            }
        }

        private void btnsearchreservestock_Click(object sender, EventArgs e)
        {
            //SEARCH FABRIC RESERVED FROM STOCK
            if (checkBox1.Checked == true)
            {
                DataView dv = new DataView();
                dv = dtmain.DefaultView;
                dv.RowFilter = "lpono= '" + TXTLPONO.Text.Trim().ToUpper() + "'";
                dtmain = dv.ToTable();
            } 
            if (chkitemname.Checked == true)
            {
                DataView dv = new DataView();
                dv = dtmain.DefaultView;
                dv.RowFilter = "etfno= '" + TXTETFNO.Text.Trim().ToUpper() + "'";
                dtmain = dv.ToTable();
            }
            if (chkcolor.Checked == true)
            {
                DataView dv = new DataView();
                dv = dtmain.DefaultView;
                dv.RowFilter = "color= '" + TXTCOLOR.Text.Trim().ToUpper() + "'";
                dtmain = dv.ToTable();
            }
            if (chkmerch.Checked == true)
            {
                DataView dv = new DataView();
                dv = dtmain.DefaultView;
                dv.RowFilter = "username= '" + ddlmerch.Text.Trim().ToUpper() + "'";
                dtmain = dv.ToTable();
            }
            
            gvreservestockdetails.DataSource = dtmain;
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            Control_Disable(); BIND_FABRIC_RESERVED();
        }

        private void gvreservestockdetails_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvreservestockdetails.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvreservestockdetails.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            //lbltotal.Text = sumNumbers.ToString();

        }

        private void btnreserveprint_Click(object sender, EventArgs e)
        {
            //print option for reserveqty from stock 

            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    this.Text = this.Text + "     [Searching Please Wait...]";
                    this.Enabled = false;
                    System.Data.DataTable dtreport = new System.Data.DataTable();

                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    Int32 i = 0;
                    foreach (DataGridViewRow dr in gvreservestockdetails.Rows)
                    {

                        if (dr.Cells[0].Value != null)
                        {
                            i += 1;
                            Int32 _bomitemid = Convert.ToInt32(dr.Cells["ReserveID"].Value.ToString());
                            dt = bal.Getsubcategorynamebyid("fabricreservedfromstockbymerchbyreserveid", _bomitemid);
                            dtreport.Merge(dt);

                        }
                    }
                    if (i == 0)
                    {
                        dtreport = dtmain;
                    }
                    if (dtreport.Rows.Count > 0)
                    {

                        this.Text = "FABRIC RESERVED FROM STOCK ";
                        this.Enabled = true;

                        rptViewer r = new rptViewer();
                        r.View_Report("FABRICRESERVEDFROMSTOCK", "", dtreport, "L");
                        r.Show();
                    }
                    else
                    {
                        this.Text = "FABRIC RESERVED FROM STOCK ";
                        this.Enabled = true;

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
        public void updatestatus(Int32 _reserveqty)
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.IU_fabricdetails3("updatestatusfroreserveqty_fabric", Convert.ToInt32(_reserveqty));
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("ISSUED QTY Update Successfully", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //txtsearchlpono.Text = ""; txtsearchlpono.Focus();
            }
        }

        private void btnreserveprint_Click_1(object sender, EventArgs e)
        {
            //print option for reserveqty from stock 

            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    this.Text = this.Text + "     [Searching Please Wait...]";
                    this.Enabled = false;
                    System.Data.DataTable dtreport = new System.Data.DataTable();

                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    Int32 i = 0;
                    foreach (DataGridViewRow dr in gvreservestockdetails.Rows)
                    {

                        if (dr.Cells[0].Value != null)
                        {
                            i += 1;
                            Int32 _bomitemid = Convert.ToInt32(dr.Cells["ReserveID"].Value.ToString());
                            dt = bal.Getsubcategorynamebyid("fabricreservedfromstockbymerchbyreserveid", _bomitemid);
                            dtreport.Merge(dt);

                        }
                    }
                    if (i == 0)
                    {
                        dtreport = dtmain;
                    }
                    if (dtreport.Rows.Count > 0)
                    {

                        this.Text = "FABRIC RESERVED FROM STOCK LIST";
                        this.Enabled = true;

                        rptViewer r = new rptViewer();
                        r.View_Report("FABRICRESERVEDFROMSTOCK", "", dtreport, "L");
                        r.Show();
                    }
                    else
                    {
                        this.Text = "FABRIC RESERVED FROM STOCK ";
                        this.Enabled = true;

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
    }

}

