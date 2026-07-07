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
    public partial class CREATEDEBITNOTLIST : Form
    {
        public CREATEDEBITNOTLIST()
        {
            InitializeComponent();
        }

        private void gvpklist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void CREATEDEBITNOTLIST_Load(object sender, EventArgs e)
        {
            Control_DISABLE();
            BIND_DEBITLIST();
        }

        private void Control_DISABLE()
        {
            txtdebiteno.Enabled = false;
            txtetfno.Enabled = false;
            txtlpono.Enabled = false;
            txtcolor.Enabled = false;   
        }

        private void BIND_DEBITLIST()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            gvpklist.DataSource = null;
            dt = bal.Getpklist("fabricdebitnotelist_create");
            if (dt.Rows.Count > 0)
            {
                gvpklist.DataSource = dt;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //print for debitenote 
            //print option for reserveqty from stock 

            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to Print Debite note Record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    this.Text = this.Text + "     [Searching Please Wait...]";
                    this.Enabled = false;
                    System.Data.DataTable dtreport = new System.Data.DataTable();

                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();

                    Int32 _bomitemid = Convert.ToInt32(txtdebiteno.Text);
                    dt = bal.Getsubcategorynamebyid("fabricdebitnotelist_createbydebitenoteid", _bomitemid);
                    dtreport.Merge(dt);

                    if (dtreport.Rows.Count > 0)
                    {

                        this.Text = "FABRIC DEBIT NOTE CREATED";
                        this.Enabled = true;

                        rptViewer r = new rptViewer();
                        r.View_Report("DEBITEFABRICFROMSTOCK", "", dtreport, "L");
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
                txtlpono.Enabled = true; txtlpono.Text = ""; txtlpono.Focus();
            }
            else if (chklpono.Checked == false)
            {
                txtlpono.Enabled = false; txtlpono.Text = "";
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

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {

                txtdebiteno.Enabled = true; txtdebiteno.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                txtdebiteno.Enabled = false; txtdebiteno.Text = "";
            }
        }
    }
}
