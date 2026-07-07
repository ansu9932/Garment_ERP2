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
    public partial class FABRICSUMMARY : Form
    {
        public FABRICSUMMARY()
        {
            InitializeComponent();
        }

        private void FABRICSUMMARY_Load(object sender, EventArgs e)
        {
            txtcolor.Text = "";
            txtetfno.Text = "";
            txtetfno.Enabled = false;
            txtcolor.Enabled = false;
            txtetfno.Focus();
            bind_etfno();
            bind_color();

        }

        private void bind_color()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("bindallcolor_issued");
            if (dt.Rows.Count > 0)
            {


                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i]["color"].ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtcolor.AutoCompleteCustomSource = loc1;
            }
            else { txtcolor.AutoCompleteCustomSource.Clear(); }


        }

        private void bind_etfno()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("bindetfno_issued");
            if (dt.Rows.Count > 0)
            {


                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i]["etfno"].ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtetfno.AutoCompleteCustomSource = loc1;
            }
            else { txtetfno.AutoCompleteCustomSource.Clear(); }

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
                txtcolor.Enabled = true;
                txtcolor.Text = "";
            }
            else if (chkcolor.Checked == false)
            {
                txtcolor.Enabled = false;
                txtcolor.Text = "";
            }
        }

        private void btnsearchfabric_Click(object sender, EventArgs e)
        {
            //

            DataTable dt = new DataTable();
            DataTable dtin = new DataTable();
            DataTable dtout = new DataTable();
            DataTable dt1 = new DataTable();

            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();

            dt1 = bal.Getitemnamestock("bind_poissueddetails_sum", txtetfno.Text.Trim());
            dtin = bal.Getitemnamestock("getinhouseetfdetails", txtetfno.Text.Trim());
            dtout = bal.Getitemnamestock("getAvailableetfdetails", txtetfno.Text.Trim());
            dt = bal.Getitemnamestock("bind_poissueddetails", txtetfno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                lblinword.Text = dtin.Rows[0][0].ToString();
                lblavailabelstock.Text = dtout.Rows[0][0].ToString();
                lbloutword.Text = "0";
                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    lbloutword.Text = Convert.ToString(Convert.ToDecimal(lbloutword.Text) + Convert.ToDecimal(dt.Rows[k][0].ToString()));
                }

                if (chkcolor.Checked == true)
                {
                    DataView dv111 = new DataView();
                    dv111 = dt.DefaultView;
                    dv111.RowFilter = "COLOR= '" + txtcolor.Text.Trim().ToUpper() + "'";
                    dt = dv111.ToTable();
                }

                gvtrimsorder.DataSource = dt;
            }

        }
    }
}
