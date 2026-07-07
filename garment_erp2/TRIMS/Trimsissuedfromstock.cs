using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.Trims
{
    public partial class Trimsissuedfromstock : Form
    {
        DataTable dttotal = new DataTable();
        public Trimsissuedfromstock()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void bind_merch()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpodetails("bindallmerch");
            if (dt.Rows.Count > 0)
            {
               ddlmerch.DataSource = dt;
               ddlmerch.DisplayMember = "username";
               ddlmerch.ValueMember = "regid";
                //comboBox1.Items.Insert(0, "--select---");


            }

        }
        private void Trimsissuedfromstock_Load(object sender, EventArgs e)
        {
            bind_issuedstock();
            gettotalqty(dttotal);
            bind_merch();
            control_disable();

            Bind_Itemname("ALL");
            Bind_ItemReferecen("ALL");
            Bind_SHADEREF("ALL");
            Bind_SIZE("ALL");
            Bind_COLOR("ALL");
            clear();
        }

        private void control_disable()
        {
            txtcolor.Enabled = false;
            txtgrvno.Enabled = false;
            txtitemname.Enabled = false;
            txtlpono.Enabled = false;
            txtshaderefefence.Enabled = false;
            txtsize.Enabled = false;
           
        }

        private void Bind_Itemname(string p)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getitemname = (from x in context.trimsgoodsreceiveditemdetails
                               where x.itemname != null 
                               select new
                               {
                                   x.itemname,
                               }).ToList();

            if (getitemname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getitemname.Count(); i++)
                {

                    loc1.Insert(i, getitemname[i].itemname.ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtitemname.AutoCompleteCustomSource = loc1;
            }
            else { txtitemname.AutoCompleteCustomSource.Clear(); }

        }

        private void Bind_ItemReferecen(string p)
        {
            
        }

        private void Bind_SHADEREF(string p)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getitemname = (from x in context.trimsgoodsreceiveditemdetails
                               where x.shadereferencename != null 
                               select new
                               {
                                   x.shadereferencename,
                               }).ToList();

            if (getitemname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getitemname.Count(); i++)
                {

                    loc1.Insert(i, getitemname[i].shadereferencename.ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtshaderefefence.AutoCompleteCustomSource = loc1;
            }
            else { txtshaderefefence.AutoCompleteCustomSource.Clear(); }
           
        }

        private void Bind_SIZE(string p)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getitemname = (from x in context.trimsgoodsreceiveditemdetails
                               where x.size != null 
                               select new
                               {
                                   x.size,
                               }).ToList();

            if (getitemname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getitemname.Count(); i++)
                {

                    loc1.Insert(i, getitemname[i].size.ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

           txtsize.AutoCompleteCustomSource = loc1;
            }
            else { txtsize.AutoCompleteCustomSource.Clear(); }
           
        }

        private void Bind_COLOR(string p)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getitemname = (from x in context.trimsgoodsreceiveditemdetails
                               where x.color != null 
                               select new
                               {
                                   x.color,
                               }).ToList();

            if (getitemname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getitemname.Count(); i++)
                {

                    loc1.Insert(i, getitemname[i].color.ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtcolor.AutoCompleteCustomSource = loc1;
            }
            else { txtcolor.AutoCompleteCustomSource.Clear(); }
        }

        private void clear()
        {
            chkcolor.Checked = false;
            chkdate.Checked = false;
            chkgrvno.Checked = false;
            chkitemname.Checked = false;
            chklpono.Checked = false;
            chkmerch.Checked = false;
            chkshaderefe.Checked = false;
            chksize.Checked = false;
        }
        public void gettotalqty(DataTable dt)
        {

            lbltotal.Text = "0";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                lbltotal.Text = Convert.ToString(Convert.ToDecimal(lbltotal.Text) + Convert.ToDecimal(dt.Rows[i]["issuedqty"].ToString()));
            }
            //RS_N2W1 rs = new RS_N2W1();
            //lbltotalqtyinword.Text = rs.changeNumericToWords((lbltoalqty.Text)).ToUpper();
        }
        private void bind_issuedstock()
        {

            gvissuedfromstock.DataSource = null;
            dttotal = null;
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("getissueddetailsfromstock");
            gvissuedfromstock.DataSource = dt;
            dttotal = dt;
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            lbltotal.Text = "0";
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = dttotal;
            if (dttotal.Rows.Count > 0)
            {
                // "ItemId= '" + Get_ItemName(txtitemname.Text) + "'";
                if (chkdate.Checked == true)
                {
                    dt = bal.SerchTrimsDatewise("searhcdatewisestock", dateTimePicker1.Text, dateTimePicker2.Text);
                }
                if (txtitemname.Text != "")
                {
                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "itemname= '" + txtitemname.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();
                }

                if (txtitemreference.Text != "")
                {
                    DataView dv13 = new DataView();
                    dv13 = dt.DefaultView;
                    dv13.RowFilter = "itemreferencename='" + txtitemreference.Text.Trim().ToUpper() + "'";
                    dt = dv13.ToTable();
                } 
                if (txtshaderefefence.Text != "")
                {
                    DataView dv13 = new DataView();
                    dv13 = dt.DefaultView;
                    dv13.RowFilter = "shadereferencename='" + txtshaderefefence.Text.Trim().ToUpper() + "'";
                    dt = dv13.ToTable();
                }
                if (txtsize.Text != "")
                {
                    DataView dv14 = new DataView();
                    dv14 = dt.DefaultView;
                    dv14.RowFilter = "size='" + txtsize.Text.Trim().ToUpper() + "'";
                    dt = dv14.ToTable();
                }
                if (chkmerch.Checked == true)
                {
                    DataView dv141 = new DataView();
                    dv141 = dt.DefaultView;
                    dv141.RowFilter = "purchasename='" + ddlmerch.Text.Trim().ToUpper() + "'";
                    dt = dv141.ToTable();
                }
                if (txtcolor.Text != "")
                {
                    DataView dv15 = new DataView();
                    dv15 = dt.DefaultView;
                    dv15.RowFilter = "color='" + txtcolor.Text.Trim().ToUpper() + "'";
                    dt = dv15.ToTable();
                }
                if (txtlpono.Text != "")
                {
                    DataView dv16 = new DataView();
                    dv16 = dt.DefaultView;
                    dv16.RowFilter = "lpono= '" + txtlpono.Text.Trim().ToUpper() + "'";
                    dt = dv16.ToTable();
                }
                if (txtgrvno.Text != "")
                {
                    DataView dv17 = new DataView();
                    dv17 = dt.DefaultView;
                    dv17.RowFilter = "grvno= '" + txtgrvno.Text.Trim().ToUpper() + "'";
                    dt = dv17.ToTable();

                }
            }

            gvissuedfromstock.DataSource = dt;
            gettotalqty(dt);
            
        }

        private void ddlmerch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            chkcolor.Checked = false;
            chkdate.Checked = false;
            chkgrvno.Checked = false;
            chkitemname.Checked = false;
            chklpono.Checked = false;
            chkmerch.Checked = false;
            chkshaderefe.Checked = false;
            chksize.Checked = false;
            bind_issuedstock();
        }

        private void chkitemname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemname.Checked == true)
            {
                txtitemname.Enabled = true; txtitemname.Focus();
            }
            else if (chkitemname.Checked == false)
            {
                txtitemname.Enabled = false; txtitemname.Text = ""; txtitemname.Focus();
            }
        }

        private void chkshaderefe_CheckedChanged(object sender, EventArgs e)
        {
            if (chkshaderefe.Checked == true)
            {

                txtshaderefefence.Enabled = true; txtshaderefefence.Focus();
            }
            else if (chkshaderefe.Checked == false)
            {
                txtshaderefefence.Enabled = false; txtshaderefefence.Text = ""; txtshaderefefence.Focus();
            }
        }

        private void chkgrvno_CheckedChanged(object sender, EventArgs e)
        {
            if (chkgrvno.Checked == true)
            {

                txtgrvno.Enabled = true; txtgrvno.Focus();
            }
            else if (chkgrvno.Checked == false)
            {
                txtgrvno.Enabled = false; txtgrvno.Text = ""; txtgrvno.Focus();
            }
        }

        private void chksize_CheckedChanged(object sender, EventArgs e)
        {
            if (chksize.Checked == true)
            {

                txtsize.Enabled = true; txtsize.Focus();
            }
            else if (chksize.Checked == false)
            {
                txtsize.Enabled = false; txtsize.Text = ""; txtsize.Focus();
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

                txtcolor.Enabled = false; txtcolor.Text = ""; txtcolor.Focus();
            }

        }

        private void chklpono_CheckedChanged(object sender, EventArgs e)
        {
            if (chklpono.Checked == true)
            {

                txtlpono.Enabled = true; txtlpono.Focus();
            }
            else if (chklpono.Checked == false)
            {

                txtlpono.Enabled = false; txtlpono.Text = ""; txtlpono.Focus();
            }
        }

        private void chkmerch_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {

                txtitemreference.Enabled = true; txtitemreference.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                txtitemreference.Enabled = false; txtitemreference.Text = ""; txtitemreference.Focus();
            }
        }
    }
}
