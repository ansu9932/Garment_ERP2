using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ACCOUNT
{
    public partial class JFFDELEVERYITEMLIST : Form
    {
        public JFFDELEVERYITEMLIST()
        {
            InitializeComponent();
        }

        private void TXTPONO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (rbtproductionpcs.Checked == true)
                {
                    bind_gridbypono();
                    GetInvoiceJFFDetailsbyInvoiceZero();

                }
                else if (rbtbalancepcs.Checked == true)
                {
                    bind_gridbypono();
                    getinvoiceitemlistbypocontrolchart();

                }
            }
        }

        private void getinvoiceitemlistbypocontrolchart()
        {
            //getpocontrolchartlistbypono
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); gvpocontrolchartlistitemlist.Columns.Clear();
            gvpocontrolchartlistitemlist.DataSource = dt;
            dt = bal.getinvoiceitemlistbypocontrolchart("getinvoiceitemlistbypocontrolchart", Common.Username1);
            if (dt.Rows.Count > 0) 
            {
                gvpocontrolchartlistitemlist.DataSource = dt; Common.gridcolor2(gvpocontrolchartlistitemlist); 
            }
            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            gvpocontrolchartlistitemlist.Columns.Add(btn1);
            btn1.HeaderText = "Delete";
            btn1.Text = "Delete";
            btn1.Name = "btnDelete";
            btn1.Width = 90;
            btn1.UseColumnTextForButtonValue = true;

        }
        private void bind_gridbypono()
        {
            //getpocontrolchartlistbypono
            if (rbtbalancepcs.Checked == true)
            {


                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable(); gvpocontrolchartlist.DataSource = dt;
                dt = bal.getpocontrolchartlistbypono("getpocontrolchartlistbypono", TXTPONO.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvpocontrolchartlist.DataSource = dt; Common.gridcolor2(gvpocontrolchartlist);
                    gvpocontrolchartlist.Columns[1].Visible = false;
                }
            }
            else if (rbtproductionpcs.Checked == true)
            {
                DataTable dt = new DataTable();
                gvpocontrolchartlist.DataSource = dt;
                bal_add_customer bal = new bal_add_customer();

                dt = bal.GetshopinglistbyBOOKNO("GetshopinglistbyBOOKNO", Convert.ToInt32(TXTPONO.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    gvpocontrolchartlist.DataSource = dt; Common.gridcolor2(gvpocontrolchartlist);
                }

            }
        }

        private void gvpocontrolchartlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvpocontrolchartlist.IsCurrentCellDirty)
            {
                gvpocontrolchartlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

        }

        private void gvpocontrolchartlistitemlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvpocontrolchartlistitemlist.IsCurrentCellDirty)
            {
                gvpocontrolchartlistitemlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvpocontrolchartlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            lblbalancepcsid.Text = "0";
            txtstockqty.Text = "0";
            txtdeleverqty.Text = "0";
            if (rbtproductionpcs.Checked == true)
            {
                
                foreach (DataGridViewRow dr1 in gvpocontrolchartlist.Rows)
                {


                    if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                    {
                        txtstockqty.Text = Convert.ToString(dr1.Cells["PO QTY"].Value.ToString());
                        lblshopitemid.Text = Convert.ToString(dr1.Cells["shopitemid"].Value.ToString());
                        txtdeleverqty.Text = Convert.ToString(dr1.Cells["PO QTY"].Value.ToString());
                        txtunitprice.Text = Convert.ToString(dr1.Cells["unitprice"].Value.ToString());
                    }
                }
            }
            else if (rbtbalancepcs.Checked == true)
            {


                foreach (DataGridViewRow dr1 in gvpocontrolchartlist.Rows)
                {


                    if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                    {
                        lblbalancepcsid.Text = Convert.ToString(dr1.Cells["BALANCEPCSID"].Value.ToString());
                        txtstockqty.Text = Convert.ToString(dr1.Cells["balqty"].Value.ToString());
                        txtdeleverqty.Text = Convert.ToString(dr1.Cells["balqty"].Value.ToString());
                        txtunitprice.Text = Convert.ToString(dr1.Cells["unitprice"].Value.ToString());
                    }
                }
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            //insert_deleveritemlistfrompocontrolchart

            //Add Delever Item List from Euro / Ugf
            BAL_booking bal = new BAL_booking();
            bal_add_customer bal1 = new bal_add_customer();
            if (rbtbalancepcs.Checked == true)
            {
                foreach (DataGridViewRow dr1 in gvpocontrolchartlist.Rows)
                {


                    if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                    {
                        lblbalancepcsid.Text = Convert.ToString(dr1.Cells["BALANCEPCSID"].Value.ToString());
                        txtstockqty.Text = Convert.ToString(dr1.Cells["balqty"].Value.ToString());
                        txtdeleverqty.Text = Convert.ToString(dr1.Cells["balqty"].Value.ToString());
                        bal1.Insert_ShopInvoiceItemList("Insert_ShopInvoiceItemList", 0, DateTime.Now, Convert.ToInt32(lblbalancepcsid.Text.Trim()), 0, rbtbalancepcs.Text.ToUpper(), Common.UserID, DateTime.Now, Convert.ToInt32(txtdeleverqty.Text.Trim()),Convert.ToDecimal(txtunitprice.Text.Trim()));
                    }
                }

                getinvoiceitemlistbypocontrolchart(); bind_gridbypono();

            }
            else if (rbtproductionpcs.Checked == true)
            {
                bal1.Insert_ShopInvoiceItemList("Insert_ShopInvoiceItemList", 0, DateTime.Now, 0, Convert.ToInt32(lblshopitemid.Text.Trim()), rbtproductionpcs.Text.ToUpper(), Common.UserID, DateTime.Now, Convert.ToInt32(txtdeleverqty.Text.Trim()), Convert.ToDecimal(txtunitprice.Text.Trim()));
                GetInvoiceJFFDetailsbyInvoiceZero();
                bind_gridbypono();
            }
        }

        private void GetInvoiceJFFDetailsbyInvoiceZero()
        {
            bal_add_customer bal1 = new bal_add_customer();
            DataTable dt = new DataTable(); gvpocontrolchartlistitemlist.Columns.Clear();
            dt = bal1.GetInvoiceJFFDetailsbyInvoiceZero("GetInvoiceJFFDetailsbyInvoiceZero");
            gvpocontrolchartlistitemlist.DataSource = dt;
            Common.gridcolor2(gvpocontrolchartlistitemlist);

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            gvpocontrolchartlistitemlist.Columns.Add(btn1);
            btn1.HeaderText = "Delete";
            btn1.Text = "Delete";
            btn1.Name = "btnDelete";
            btn1.Width = 90;
            btn1.UseColumnTextForButtonValue = true;

            
        }

        private void JFFDELEVERYITEMLIST_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
            ACCOUNT.jfffrominvoice j = new jfffrominvoice();
            this.Close();
            j.Show();
        }

        private void TXTPONO_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtdeleverqty_Leave(object sender, EventArgs e)
        {
            Int32 _Delqty = 0;
            _Delqty = Convert.ToInt32(txtdeleverqty.Text.Trim());
            bal_add_customer bal = new bal_add_customer();
            DataTable dt = new DataTable();
            if (rbtbalancepcs.Checked == true)
            {
                dt = bal.CheckDeleverqty_balancePCS("CheckDeleverqty_balancePCS", Convert.ToInt32(lblbalancepcsid.Text.Trim()));
            }
            if (rbtproductionpcs.Checked == true)
            {
                dt = bal.CheckDeleverqty_balancePCS("CheckDeleverqty_PRODUCTIONPCS", Convert.ToInt32(lblshopitemid.Text.Trim()));
            }
            if (dt.Rows[0][0].ToString() != "")
            {
                _Delqty = _Delqty + Convert.ToInt32(dt.Rows[0][0].ToString());
            }
            if (_Delqty > Convert.ToInt32(txtstockqty.Text.Trim()))
            {
                MessageBox.Show("NOT ALLOWED TO DELEVER MORE QTY COMPARE BALANCE QTY");
                txtdeleverqty.Focus();
            }
        }

        private void gvpocontrolchartlistitemlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvpocontrolchartlistitemlist.Columns["btnDelete"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataSet dtreport = new DataSet();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                Int32 _SHOPINVOICEITEMID = Convert.ToInt32((gvpocontrolchartlistitemlist["SHOPINVOICEITEMID", e.RowIndex].Value.ToString()));
                //sp : DeleteAccountShopInvoiceItemListbyID
                bal.DeleteAccountShopInvoiceItemListbyID("DeleteAccountShopInvoiceItemListbyID", _SHOPINVOICEITEMID);
                if (rbtproductionpcs.Checked == true)
                {
                    bind_gridbypono();
                    GetInvoiceJFFDetailsbyInvoiceZero();

                }
                else if (rbtbalancepcs.Checked == true)
                {
                    bind_gridbypono();
                    getinvoiceitemlistbypocontrolchart();

                }
            }
        }

        private void gvpocontrolchartlistitemlist_CellBorderStyleChanged(object sender, EventArgs e)
        {

        }
    }
}
