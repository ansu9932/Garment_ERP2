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
    public partial class fabricissuedetfhistryreport : Form
    {
        DataTable merg = new DataTable();
        public fabricissuedetfhistryreport()
        {
            InitializeComponent();
        }

        private void btnsearchfabric_Click(object sender, EventArgs e)
        {
            bind_etfhistry();

            if (chketfno.Checked == true)
            {
                DataView dv1 = new DataView();
                dv1 = merg.DefaultView;
                dv1.RowFilter = "etfno= '" + txtetfno.Text.Trim().ToUpper() + "'";
                merg = dv1.ToTable();

            }
            if (chkcolor.Checked == true)
            {
                DataView dv1 = new DataView();
                dv1 = merg.DefaultView;
                dv1.RowFilter = "color= '" + txtcolor.Text.Trim().ToUpper() + "'";
                merg = dv1.ToTable();

            }
            if (chklpono.Checked == true)
            {
                DataView dv1 = new DataView();
                dv1 = merg.DefaultView;
                dv1.RowFilter = "lpono= '" + txtlpono.Text.Trim().ToUpper() + "'";
                merg = dv1.ToTable();

            }
            if (checkBox1.Checked == true)
            {
                DataView dv1 = new DataView();
                dv1 = merg.DefaultView;
                dv1.RowFilter = "pono= '" + txtpono.Text.Trim().ToUpper() + "'";
                merg = dv1.ToTable();

                lbltotalqty.Text = "0";
                for (int j = 0; j < merg.Rows.Count; j++)
                {
                    lbltotalqty.Text = Convert.ToString(Convert.ToDecimal(lbltotalqty.Text) + Convert.ToDecimal(merg.Rows[j]["OUT WORD"].ToString()));
                }

            }

            gvtrimsorder.DataSource = merg;
        }

        private void fabricissuedetfhistryreport_Load(object sender, EventArgs e)
        {
            bind_etfhistry();
        }

        private void bind_etfhistry()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvtrimsorder.DataSource = null;
            dt = bal.Getpklist("getetfhistrydetails_new");
            if (dt.Rows.Count > 0)
            {
                gvtrimsorder.DataSource = dt;
                merg = dt;
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            bind_etfhistry();
        }

        private void chketfno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketfno.Checked == true)
            {
                txtetfno.Focus(); txtetfno.Enabled = true;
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
                txtcolor.Focus(); txtcolor.Enabled = true;
            }
            else if (chkcolor.Checked == false)
            {
                txtcolor.Enabled = false; txtcolor.Text = "";
            }
        }

        private void chklpono_CheckedChanged(object sender, EventArgs e)
        {
            if (chklpono.Checked == true)
            {

                txtlpono.Focus(); txtlpono.Enabled = true;
            }
            else if (chklpono.Checked == false)
            {
                txtlpono.Enabled = false; txtlpono.Text = "";
            }

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {

                txtpono.Focus(); txtpono.Enabled = true;
            }
            else if (checkBox1.Checked == false)
            {
                txtpono.Enabled = false; txtpono.Text = "";
            }

        }
    }
}
