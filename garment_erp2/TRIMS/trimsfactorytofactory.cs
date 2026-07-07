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
    public partial class trimsfactorytofactory : Form
    {
        Int32 _grvitemid = 0;
        decimal _stockqty = decimal.Zero;

        public trimsfactorytofactory()
        {
            InitializeComponent();
        }
        private void Bind_SIZE(string _status)
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            if (_status.ToUpper() == "ALL")
            {
                var getitemname = (from x in context.trimsgoodsreceiveditemdetails
                                   join x2 in context.trimsorderitemdetails
                                   on x.lpono equals x2.lpono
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
            else
            {

                var getitemname = (from x in context.trimsgoodsreceiveditemdetails
                                   where x.size != null && x.stockstatus == _status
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
        }

        private void trimsfactorytofactory_Load(object sender, EventArgs e)
        {
            Control_tabindex();
            Bind_SIZE("ALL");
            Bind_COLOR("ALL");
            bind_item();
            btndelete.Enabled = false;
            btnsubmit.Enabled = false;

        }
        private void Bind_COLOR(string _status)
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            if (_status.ToUpper() == "ALL")
            {
                var getitemname = (from x in context.trimsgoodsreceiveditemdetails
                                   join x2 in context.trimsorderitemdetails
                                   on x.lpono equals x2.lpono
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
            else
            {

                var getitemname = (from x in context.trimsgoodsreceiveditemdetails
                                   where x.color != null && x.stockstatus == _status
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
        }
        private void Control_tabindex()
        {
            panel1.TabIndex = 0;

            chkgrvno.Checked = false;
            chkcolor.Checked = false;
            chkgrvno.Checked = false;
            chklpono.Checked = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Trims.trimsstockdetails ts = new garment_erp2.Trims.trimsstockdetails();
            ts.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //select all gvtrimsorderdetails 

            foreach (DataGridViewRow dr in gvtrimsitem.Rows)
            {

                dr.Cells[0].Value = true;
                btnsubmit.Enabled = true;
                btndelete.Enabled = true;
            }


        }
        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvtrimsitem.Rows)
            {

                dr.Cells[0].Value = false;
                btnsubmit.Enabled = false;
                btndelete.Enabled = false;
            }

        }

        private void gvtrimsitem_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Convert.ToInt32(gvtrimsitem.Rows[e.RowIndex].Cells["trimsitemid"].Value.ToString()) > 0)
            {
                btnsubmit.Enabled = true;
                btndelete.Enabled = true;

            }

        }

        private void txttotalorderqty_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            //search 
            gvtrimsstock.DataSource = null;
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
            } if (txtsize.Text != "")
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
            gvtrimsstock.DataSource = dt;
            gvtrimsstock.Columns["grvitemid"].Visible = false;
            gvtrimsstock.Columns["suppliername"].Visible = false;
            gvtrimsstock.Columns["lpoitemid"].Visible = false;
            gvtrimsstock.Columns["excessqty"].Visible = false;
            gvtrimsstock.Columns["shorageqty"].Visible = false;
            //gvtrimsstock.Columns["balanceqty"].Visible = false;
            gvtrimsstock.Columns["bookno"].Visible = false;

        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            //clear
            chkgrvno.Checked = false;
            chkcolor.Checked = false;
            chkgrvno.Checked = false;
            chklpono.Checked = false;
            chkitemname.Checked = false;
            chkitemref.Checked = false;
            chksize.Checked = false;
            chkshaderefe.Checked = false;

        }
        private bool Validation_donumber()
        {
            bool flag = false;

            try
            {

                if (txtdrivername.Text.ToString().Trim() == "" || txtdrivername.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Drivername!", "information", MessageBoxButtons.OK, MessageBoxIcon.Information); txtdrivername.Focus();
                }
                else if (txtfactoryname.Text.ToString().Trim() == "" || txtfactoryname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Factoryname!", "information", MessageBoxButtons.OK, MessageBoxIcon.Information); txtfactoryname.Focus();
                }
                else if (txtremark.Text.ToString().Trim() == "" || txtremark.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Blank Remark can not be entered.", "Blank Remark Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtremark.Focus();
                }
                else if (txtpono.Text.ToString().Trim() == "" || txtpono.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required po number.", "information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtremark.Focus();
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

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            //do number generated
            if (Validation_donumber().Equals(true))
            {

                trimsdonumber d = new trimsdonumber()
                {
                    date = DateTime.Now.ToString("dd/MMM/yyyy"),
                    regid = Common.UserID,
                    remark = txtremark.Text.Trim().ToUpper(),
                    senderfactoryname = Common.Factoryname,

                };
                context.trimsdonumbers.InsertOnSubmit(d);
                context.SubmitChanges();
                if (d.trimsdono > 0)
                {
                    var update = (from x in context.trimsdonumberitemdetails
                                  where x.trimsdono == 0 && x.regid == Common.UserID
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (trimsdonumberitemdetail ts in update)
                        {
                            ts.trimsdono = d.trimsdono;
                            context.SubmitChanges();
                        }
                    }
                    MessageBox.Show(d.trimsdono + "  DO NUMBER GENERATED", "DO NUMBER", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Clear_Grid_Check1();
                    Clear_Grid_Check();
                    bind_item();
                    CLEAR_ALL();
                }
            }
        }

        private void CLEAR_ALL()
        {
            gvtrimsitem.DataSource = null;
            gvtrimsstock.DataSource = null;
            txtremark.Text = "";
            txtsize.Text = "";
            txttotalorderqty.Text = "0";
            txtlpono.Text = "";
            txtgrvno.Text = "";
            txtissuedqty.Text = "";
            chkcolor.Checked = false;
            chkgrvno.Checked = false;
            chklpono.Checked = false;
            chksize.Checked = false;

        }

        private void chklpono_CheckedChanged(object sender, EventArgs e)
        {
            if (chklpono.Checked == true)
            {
                txtlpono.Enabled = true; txtlpono.Focus();
            }
            else if (chklpono.Checked == false)
            {
                txtlpono.Enabled = false;
                txtlpono.Text = "";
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
                txtgrvno.Enabled = false; txtgrvno.Enabled = false;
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
                txtsize.Enabled = false; txtsize.Enabled = false;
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
                txtcolor.Enabled = false; txtcolor.Enabled = false;
            }
        }
        public static bool Manange_trimsstock(string mode, Int32 _id, Int32 _newqty)
        {
            bool flag = false;
            try
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                DataTable stockdt = new DataTable();
                // stockdt = BALStock.Get_StockDetail1("ItemUnit", itemid, unitid, ptyp, Common.Userfirmid1);

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); flag = false; }
            return flag;


        }
        private void btnadditemfromstock_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            decimal _receivedqty = decimal.Zero;
            string _type = "";

            btnsubmit.Enabled = false;
            btndelete.Enabled = false;
            if (DialogResult.Yes == MessageBox.Show("You want to ADD  this record?", "ADD ITEM FROM STOCK ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                int i = 0;

                foreach (DataGridViewRow dr in gvtrimsstock.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        if (Convert.ToString(dr.Cells[1].Value).ToString() != "")
                        {
                            _grvitemid = Convert.ToInt32(dr.Cells["grvitemid"].Value.ToString());
                            _receivedqty = Convert.ToDecimal(dr.Cells["receivedqty"].Value.ToString());
                            if (CHKMULTIPLE.Checked == true)
                            {
                                _receivedqty = Convert.ToDecimal(dr.Cells["receivedqty"].Value.ToString());

                            }
                            else
                            {
                                _receivedqty = Convert.ToDecimal(dr.Cells[1].Value.ToString());
                            }
                            if (rbtcontainer.Checked == true)
                            {
                                _type = rbtcontainer.Text;
                            }
                            if (rbtroad.Checked == true)
                            {
                                _type = rbtroad.Text;
                            }
                            trimsdonumberitemdetail t = new trimsdonumberitemdetail()
                            {
                                drivername = txtdrivername.Text.Trim().ToUpper(),
                                fromfactoryname = Common.Factoryname,
                                isactive = true,
                                pono = txtpono.Text.Trim(),
                                qty = Convert.ToDecimal(_receivedqty),
                                regid = Common.UserID,
                                waytype = _type,
                                tofactoryname = txtfactoryname.Text.Trim().ToUpper(),
                                grvitemid = _grvitemid,
                                trimsdono = 0,
                                datetime = DateTime.Now,
                                remark = txtremark.Text.Trim().ToUpper(),
                                isjoborder = false,

                            };
                            context.trimsdonumberitemdetails.InsertOnSubmit(t);
                            context.SubmitChanges();
                            if (t.trimsitemid > 0)
                            {
                                App_Code.trimsissuedfrombomitemlist B = new garment_erp2.App_Code.trimsissuedfrombomitemlist()
                                {
                                    bomitemid = 0,
                                    datetime = DateTime.Now,
                                    grvitemid = Convert.ToInt32(_grvitemid),
                                    issuedqty = Convert.ToInt32(Convert.ToDecimal(_receivedqty)),
                                    poissuedstatus = "CLOSED",
                                    pono = txtpono.Text.Trim(),
                                    unitinqty = "",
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
                                    if (CHKMULTIPLE.Checked == true)
                                    {
                                        foreach (trimsgoodsreceiveditemdetail ts in GETstock)
                                        {
                                            ts.receivedqty = 0;
                                            ts.totalamt = 0;
                                            ts.totalaedamt = 0;
                                            context.SubmitChanges();
                                        }
                                    }
                                    else
                                    {
                                        foreach (trimsgoodsreceiveditemdetail ts in GETstock)
                                        {
                                            ts.receivedqty = GETstock[0].receivedqty - Convert.ToDecimal(_receivedqty);
                                            ts.totalamt = GETstock[0].unitinprice * Convert.ToDecimal(_receivedqty);
                                            ts.totalaedamt = (GETstock[0].unitinprice * Convert.ToDecimal(_receivedqty)) * Convert.ToDecimal(3.675);
                                            context.SubmitChanges();
                                        }
                                    }
                                    //search 

                                }
                            }

                        }
                    }
                }
                bind_item();
                gvtrimsstock.DataSource = null;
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
                } if (txtsize.Text != "")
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
                gvtrimsstock.DataSource = dt;
                gvtrimsstock.Columns["grvitemid"].Visible = false;
                gvtrimsstock.Columns["suppliername"].Visible = false;
                gvtrimsstock.Columns["lpoitemid"].Visible = false;
                gvtrimsstock.Columns["excessqty"].Visible = false;
                gvtrimsstock.Columns["shorageqty"].Visible = false;
//                gvtrimsstock.Columns["balanceqty"].Visible = false;
                gvtrimsstock.Columns["bookno"].Visible = false;

                //else { MessageBox.Show("PLEASE SELECT ANY ONE ", "information", MessageBoxButtons.OK, MessageBoxIcon.Information); }



            }
        }
        public void bind_item()
        {
            txttotalorderqty.Text = "0";
            gvtrimsitem.DataSource = null;
            erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.trimsdonumberitemdetails
                          where x.trimsdono == 0
                          select x).ToList();
            var getallSUM = (from x in context.trimsdonumberitemdetails
                             where x.trimsdono == 0
                             select x.qty).Sum().ToString();
            if (getall.Count() > 0)
            {

                gvtrimsitem.DataSource = getall;
                txttotalorderqty.Text = getallSUM.ToUpper();
            }

        }
        private void btndelete_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to delete this record?", "Delete Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    int i = 0;
                    foreach (DataGridViewRow dr in gvtrimsitem.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                        }
                    }

                    Int32 _lpoitemid = 0;
                    foreach (DataGridViewRow dr in gvtrimsitem.Rows)
                    {
                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dr.Cells["trimsitemid"].Value.ToString());

                                _grvitemid = Convert.ToInt32(dr.Cells["grvitemid"].Value.ToString());

                                var getitembookeddetails = (from x in context.trimsdonumberitemdetails
                                                            where x.trimsitemid == _lpoitemid
                                                            select x).ToList();
                                if (getitembookeddetails.Count() > 0)
                                {
                                    foreach (trimsdonumberitemdetail bitem in getitembookeddetails)
                                    {
                                        context.trimsdonumberitemdetails.DeleteOnSubmit(bitem);
                                    }
                                    try
                                    {
                                        context.SubmitChanges();


                                    }
                                    catch (Exception e1)
                                    {
                                        Console.WriteLine(e1);
                                    }
                                    //Manange_trimsstock("ADD", _grvitemid, Convert.ToInt32(getitembookeddetails[0].qty)).Equals(true);
                                    var GETstock = (from x in context.trimsgoodsreceiveditemdetails
                                                    where x.grvitemid == _grvitemid
                                                    select x).ToList();

                                    if (GETstock.Count() > 0)
                                    {
                                        foreach (trimsgoodsreceiveditemdetail ts in GETstock)
                                        {
                                            ts.receivedqty = GETstock[0].receivedqty + Convert.ToDecimal(txtissuedqty.Text);
                                            context.SubmitChanges();
                                        }
                                    } gvtrimsstock.DataSource = null;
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
                                    } if (txtsize.Text != "")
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
                                    gvtrimsstock.DataSource = dt;
                                    gvtrimsstock.Columns["grvitemid"].Visible = false;
                                    gvtrimsstock.Columns["suppliername"].Visible = false;
                                    gvtrimsstock.Columns["lpoitemid"].Visible = false;
                                    gvtrimsstock.Columns["excessqty"].Visible = false;
                                    gvtrimsstock.Columns["shorageqty"].Visible = false;
                                    gvtrimsstock.Columns["balanceqty"].Visible = false;
                                    gvtrimsstock.Columns["bookno"].Visible = false;
                                }


                            }
                        }
                    }

                }
                MessageBox.Show("DELETE DATA SUCCESSFULLY", "DELETE RECORD", MessageBoxButtons.OK, MessageBoxIcon.Information);

                bind_item();
                Clear_Grid_Check();
            }


            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void Clear_Grid_Check1()
        {
            foreach (DataGridViewRow dr in gvtrimsitem.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }

            }
        }

        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvtrimsstock.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }

        private void txtissuedqty_LostFocus(object sender, EventArgs e)
        {
            if (txtissuedqty.Text != "")
            {
                if (_stockqty < Convert.ToDecimal(txtissuedqty.Text))
                {
                    MessageBox.Show("issuedqty is greater than stock qty, please check stock qty", "Aler ?", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtissuedqty.Focus();
                }
            }

        }

        private void gvtrimsstock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Convert.ToDecimal(gvtrimsstock.Rows[e.RowIndex].Cells["receivedqty"].Value.ToString()) > 0)
            {
                _stockqty = Convert.ToDecimal(gvtrimsstock.Rows[e.RowIndex].Cells["receivedqty"].Value.ToString());

                txtissuedqty.Text = "";
            }
        }

        private void txtissuedqty_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvtrimsstock.Rows)
            {

                dr.Cells[0].Value = true;
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvtrimsstock.Rows)
            {

                dr.Cells[0].Value = null;
            }
        }

        private void gvtrimsstock_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvtrimsstock.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvtrimsstock.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            //lbltotalaed.Text = "Total Selected: " + gvfabricprint.SelectedCells.Count.ToString();
            _stockqty = sumNumbers;
            txtissuedqty.Text = sumNumbers.ToString();

        }

        private void chkitemname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemname.Checked == true)
            {
                txtitemname.Enabled = true; txtitemname.Focus();
            }
            else if (chkitemname.Checked == false)
            {
                txtitemname.Enabled = false;
                txtitemname.Text = "";
            }
        }

        private void chkitemref_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemref.Checked == true)
            {

                txtitemreference.Enabled = true; txtitemreference.Focus();
            }
            else if (chkitemref.Checked == false)
            {
                txtitemreference.Enabled = false;
                txtitemreference.Text = "";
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
                txtshaderefefence.Enabled = false;
                txtshaderefefence.Text = "";
            }
        }
    }
}
