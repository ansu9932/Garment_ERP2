using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.TRIMS
{
    public partial class trimsissuedfromstockgoods : Form
    {
        public trimsissuedfromstockgoods()
        {
            InitializeComponent();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {



        }


        private void trimsissuedfromstockgoods_Load(object sender, EventArgs e)
        {
            Control_tabindex(); control_disable();
        }
        private void control_enable()
        {
            txtcolor.Enabled = true;
            txtgrvno.Enabled = true;
            txtlpono.Enabled = true;
            txtitemref.Enabled = true;
            txtitemname.Enabled = true;
            txtsize.Enabled = true;


        }
        private void control_disable()
        {
            txtcolor.Enabled = false;
            txtgrvno.Enabled = false;
            txtlpono.Enabled = false;
            txtitemref.Enabled = false;
            txtitemname.Enabled = false;
            txtsize.Enabled = false;


        }
        private void Control_tabindex()
        {
            panel1.TabIndex = 0;
            txtlpono.TabIndex = 1;
            txtgrvno.TabIndex = 2;
            txtitemname.TabIndex = 3;
            txtitemref.TabIndex = 4;
            txtsize.TabIndex = 5;
            txtcolor.TabIndex = 6;

        }

        private void button1_Click(object sender, EventArgs e)
        {


        }
        public void bind_item()
        {
            //txttotalorderqty.Text = "0";
            //gvtrimsitem.DataSource = null;
            //erpdbDataContext context = new erpdbDataContext();
            //var getallSUM = (from x in context.trimsdonumberitemdetails
            //                 where x.trimsdono == 0
            //                 select x.qty).Sum().ToString();
            //if (getall.Count() > 0)
            //{

            //    gvtrimsitem.DataSource = getall;
            //    txttotalorderqty.Text = getallSUM.ToUpper();
            //}

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            //search
            //search 
            gvtrimsissuedfromstock.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Gettrimsstock("trimsstock", "");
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
            if (txtitemref.Text != "")
            {
                DataView dv171 = new DataView();
                dv171 = dt.DefaultView;
                dv171.RowFilter = "itemreferencename= '" + txtitemref.Text.Trim().ToUpper() + "'";
                dt = dv171.ToTable();

            }

            if (txtitemname.Text != "")
            {
                DataView dv181 = new DataView();
                dv181 = dt.DefaultView;
                dv181.RowFilter = "itemname= '" + txtitemname.Text.Trim().ToUpper() + "'";
                dt = dv181.ToTable();

            }
            if (txtsize.Text != "")
            {
                DataView dv14 = new DataView();
                dv14 = dt.DefaultView;
                dv14.RowFilter = "size= '" + txtsize.Text.Trim().ToUpper() + "'";
                dt = dv14.ToTable();
            }
            if (txtcolor.Text != "")
            {
                DataView dv15 = new DataView();
                dv15 = dt.DefaultView;
                dv15.RowFilter = "color= '" + txtcolor.Text.Trim().ToUpper() + "'";
                dt = dv15.ToTable();
            }
            gvtrimsissuedfromstock.DataSource = dt;
            gvtrimsissuedfromstock.Columns["grvitemid"].Visible = false;
            gvtrimsissuedfromstock.Columns["suppliername"].Visible = false;
            gvtrimsissuedfromstock.Columns["lpoitemid"].Visible = false;
            gvtrimsissuedfromstock.Columns["excessqty"].Visible = false;
            gvtrimsissuedfromstock.Columns["shorageqty"].Visible = false;
            gvtrimsissuedfromstock.Columns["balanceqty"].Visible = false;
            gvtrimsissuedfromstock.Columns["bookno"].Visible = false;

        }
        public void search()
        {
            //search
            //search 
            gvtrimsissuedfromstock.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Gettrimsstock("trimsstock", "");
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
            if (txtitemref.Text != "")
            {
                DataView dv171 = new DataView();
                dv171 = dt.DefaultView;
                dv171.RowFilter = "itemreferencename= '" + txtitemref.Text.Trim().ToUpper() + "'";
                dt = dv171.ToTable();

            }

            if (txtitemname.Text != "")
            {
                DataView dv181 = new DataView();
                dv181 = dt.DefaultView;
                dv181.RowFilter = "itemname= '" + txtitemname.Text.Trim().ToUpper() + "'";
                dt = dv181.ToTable();

            }
            if (txtsize.Text != "")
            {
                DataView dv14 = new DataView();
                dv14 = dt.DefaultView;
                dv14.RowFilter = "size= '" + txtsize.Text.Trim().ToUpper() + "'";
                dt = dv14.ToTable();
            }
            if (txtcolor.Text != "")
            {
                DataView dv15 = new DataView();
                dv15 = dt.DefaultView;
                dv15.RowFilter = "color= '" + txtcolor.Text.Trim().ToUpper() + "'";
                dt = dv15.ToTable();
            }
            gvtrimsissuedfromstock.DataSource = dt;
            gvtrimsissuedfromstock.Columns["grvitemid"].Visible = false;
            gvtrimsissuedfromstock.Columns["suppliername"].Visible = false;
            gvtrimsissuedfromstock.Columns["lpoitemid"].Visible = false;
            gvtrimsissuedfromstock.Columns["excessqty"].Visible = false;
            gvtrimsissuedfromstock.Columns["shorageqty"].Visible = false;
            gvtrimsissuedfromstock.Columns["balanceqty"].Visible = false;
            gvtrimsissuedfromstock.Columns["bookno"].Visible = false;

        }
        private void btnclear_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void clear()
        {
            chkcolor.Checked = false;
            chksize.Checked = false;
            chkitemname.Checked = false;
            chkitemref.Checked = false;
            chksize.Checked = false;
            chkcolor.Checked = false;
            gvtrimsissuedfromstock.DataSource = null;
            txtpono.Text = ""; txtfactoryname.Text = ""; txtremark.Text = ""; txttotalorderqty.Text = "0";
        }

        private bool Validation_Issued()
        {
            bool flag = false;

            try
            {

                if (txtpono.Text.ToString().Trim() == "" || txtpono.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PO NO!"); txtpono.Focus();
                }
                else if (txtremark.Text.ToString().Trim() == "" || txtremark.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required REMARK!"); txtremark.Focus();
                }
                else if (txtfactoryname.Text.ToString().Trim() == "" || txtfactoryname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required FACTORYNAME !"); txtfactoryname.Focus();
                }
                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void btnissued_Click(object sender, EventArgs e)
        {
            //issued from stock 

            erpdbDataContext context = new erpdbDataContext();

            Int32 _grvitemid = 0;
            decimal _issuedqty = decimal.Zero;

            if (Validation_Issued().Equals(true))
            {
                if (DialogResult.Yes == MessageBox.Show("You want to ISSUE QTY FROM STOCK ?", "ISSUEING ITEM FROM STOCK ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    foreach (DataGridViewRow dr in gvtrimsissuedfromstock.Rows)
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToString(dr.Cells[1].Value).ToString() != "")
                            {
                                _grvitemid = Convert.ToInt32(dr.Cells["grvitemid"].Value.ToString());
                                _issuedqty = Convert.ToDecimal(dr.Cells[1].Value.ToString());

                                trimsissueddetail t = new trimsissueddetail()
                                {
                                    datetime = DateTime.Now,
                                    grvitemid = _grvitemid,
                                    factoryname = txtfactoryname.Text.ToUpper(),
                                    remark = txtremark.Text.ToUpper(),
                                    pono = txtpono.Text.ToUpper(),
                                    issueddate = DateTime.Now.ToString("dd/MMM/yyyy"),
                                    issuedqty = Convert.ToDecimal(_issuedqty),
                                    regid = Common.UserID,
                                };
                                context.trimsissueddetails.InsertOnSubmit(t);
                                context.SubmitChanges();
                                if (t.trimsissuedid > 0)
                                {
                                    App_Code.trimsissuedfrombomitemlist B = new garment_erp2.App_Code.trimsissuedfrombomitemlist()
                                    {
                                        bomitemid = 0,
                                        datetime = DateTime.Now,
                                        grvitemid = Convert.ToInt32(_grvitemid),
                                        issuedqty = Convert.ToInt32(Convert.ToDecimal(dr.Cells[1].Value)),
                                        poissuedstatus = "CLOSED",
                                        pono = txtpono.Text.Trim(),
                                        username = Common.Username1,
                                        remark = txtremark.Text.Trim().ToUpper(),
                                        isjoborder = false,
                                    };
                                    context.trimsissuedfrombomitemlists.InsertOnSubmit(B);
                                    context.SubmitChanges();

                                    //Manange_trimsstock("SUB", _grvitemid, Convert.ToInt32(txtissuedqty.Text)).Equals(true);

                                    var GETstock = (from x in context.trimsgoodsreceiveditemdetails
                                                    where x.grvitemid == _grvitemid
                                                    select x).ToList();

                                    if (GETstock.Count() > 0)
                                    {
                                        foreach (trimsgoodsreceiveditemdetail ts in GETstock)
                                        {
                                            ts.receivedqty = GETstock[0].receivedqty - Convert.ToDecimal(_issuedqty);
                                            ts.totalamt = GETstock[0].unitinprice * Convert.ToDecimal(_issuedqty);
                                            ts.totalaedamt = (GETstock[0].unitinprice * Convert.ToDecimal(_issuedqty)) * Convert.ToDecimal(3.675);
                                            context.SubmitChanges();
                                        }

                                    }
                                }
                            }
                        }
                    }
                    MessageBox.Show(txtpono.Text + " PO NO ISSUED QTY SUCCESSFULLY ", "issuing", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    search();
                }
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
                txtlpono.Text = ""; txtlpono.Enabled = false;
            }
        }

        private void chkgrvno_CheckedChanged(object sender, EventArgs e)
        {
            if (chkgrvno.Checked == true)
            {
                txtgrvno.Enabled = true; txtgrvno.Text = ""; txtgrvno.Focus();
            }
            else if (chkgrvno.Checked == false)
            {
                txtgrvno.Enabled = false; txtgrvno.Text = "";
            }

        }

        private void chkitemname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemname.Checked == true)
            {
                txtitemname.Enabled = true; txtitemname.Text = ""; txtitemname.Focus();

            }
            else if (chkitemname.Checked == false)
            {
                txtitemname.Enabled = false; txtitemname.Text = "";
            }
        }

        private void chkitemref_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemref.Checked == true)
            {

                txtitemref.Enabled = true; txtitemref.Text = ""; txtitemref.Focus();
            }
            else if (chkitemref.Checked == false)
            {
                txtitemref.Text = ""; txtitemref.Enabled = false;
            }

        }

        private void chksize_CheckedChanged(object sender, EventArgs e)
        {
            if (chksize.Checked == true)
            {

                txtsize.Enabled = true; txtsize.Text = ""; txtsize.Focus();

            }
            else if (chksize.Checked == false)
            {
                txtsize.Enabled = false; txtsize.Text = "";

            }

        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcolor.Checked == true)
            {

                txtcolor.Enabled = true; txtcolor.Text = ""; txtcolor.Focus();

            }
            else if (chkcolor.Checked == false)
            {
                txtcolor.Text = ""; txtcolor.Enabled = false;
            }


        }

        private void gvtrimsissuedfromstock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}