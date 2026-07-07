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
    public partial class CreateDelno : Form
    {
        public CreateDelno()
        {
            InitializeComponent();
        }

        private void gvreadytoshipgoods_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvreadytoshipgoods.IsCurrentCellDirty)
            {
                gvreadytoshipgoods.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnADD_Click(object sender, EventArgs e)
        {
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            foreach (DataGridViewRow dr in gvreadytoshipgoods.Rows)
            {
                if (dr.Cells[0].Value != null)
                {
                    Int32 _POID = Convert.ToInt32(dr.Cells["poid"].Value.ToString());
                    objacc.Fcyid = Convert.ToInt32(ddlfactoryname.SelectedValue.ToString());
                    objacc.Custid = Convert.ToInt32(ddlconsignee.SelectedValue.ToString());
                    objacc.Invoiceno = Convert.ToInt32(txtinvoiceno.Text.Trim());
                    DataTable chk = new DataTable();
                    chk = balacc.Checkpoidbaseonfactoryidexitsornot("Checkpoidbaseonfactoryidexitsornot", objacc.Fcyid, _POID, objacc.Custid, objacc.Invoiceno);
                    if (chk.Rows.Count <= 0)
                    {
                        objacc.Datetime = DateTime.Now;
                        objacc.Poid = _POID;
                        objacc.Username = Common.Username1;
                        objacc.Regid = Common.UserID;
                        

                        balacc.Insert_ShipInvitem("Insert_ShipInvitem", objacc);
                    }
                }
            }
            GetShipmentDeleveryDoItemListbyzero();
            if (rbtpono.Checked == true)
            {
                GetReadyGoodsListPOListbyPONO();
            }
            else if (rbtinvoiceno.Checked == true)
            {
                GetReadyGoodsListPOListbyINVNO();
            }
        }

        public void GetShipmentDeleveryDoItemListbyzero()
        {
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable(); GvShipmentItemList.DataSource = dt;

            dt = balacc.GetShipmentDeleveryDoItemListbyzero("GetShipmentDeleveryDoItemListbyzero", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                GvShipmentItemList.DataSource = dt;
                Common.gridcolor2(GvShipmentItemList);

            }

        }

        private void CLEAR_ITEM()
        {

        }

        private void CreateDelno_Load(object sender, EventArgs e)
        {
            Bind_Factoryname();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void gvreadytoshipgoods_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void rbtpono_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtpono.Checked == true)
            {
                txtpono.Enabled = true;
                txtpono.Focus();
                txtinvoiceno.Enabled = false;

            }
            else if (rbtinvoiceno.Checked == true)
            {
                txtpono.Enabled = false;
                txtinvoiceno.Focus();
                txtinvoiceno.Enabled = true;
            }
        }

        private void rbtinvoiceno_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtpono.Checked == true)
            {
                txtpono.Enabled = true;
                txtpono.Focus();
                txtinvoiceno.Enabled = false;

            }
            else if (rbtinvoiceno.Checked == true)
            {
                txtpono.Enabled = false;
                txtinvoiceno.Focus();
                txtinvoiceno.Enabled = true;
            }
        }

        private void CreateDelno_Load_1(object sender, EventArgs e)
        {
            Bind_Factoryname();
            GetShipmentDeleveryDoItemListbyzero(); bind_deleverybrandname();
            this.WindowState = FormWindowState.Maximized;
        }
        private void bind_deleverybrandname()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.getbranddeleverylist("getbranddeleverylist");
            if (dt.Rows.Count > 0)
            {
                ddlconsignee.DataSource = dt;
                ddlconsignee.DisplayMember = "brandname";
                ddlconsignee.ValueMember = "brandid";
            }
        }
        private void Bind_Factoryname()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.getbranddeleverylist("getbranddeleverylist");
            if (dt.Rows.Count > 0)
            {
                ddlfactoryname.DataSource = dt;
                ddlfactoryname.DisplayMember = "brandname";
                ddlfactoryname.ValueMember = "brandid";
            }
        }

        private void ddlfactoryname_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetDonoBaseOnFactorywise();
        }

        public void GetDonoBaseOnFactorywise()
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            if (ddlfactoryname.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = bal.GetDonoBaseOnFactorywise1("GetDonoBaseOnFactorywise1");
                Int32 _dono = 0;
                _dono = 1;
                if (dt.Rows.Count > 0)
                {
                    _dono = Convert.ToInt32(dt.Rows[0][0].ToString());
                    _dono = _dono + 1;

                }
                LBLDONO.Text = _dono.ToString();
            }
        }

        private void txtpono_ControlRemoved(object sender, ControlEventArgs e)
        {

        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (rbtpono.Checked == true)
                {
                    GetReadyGoodsListPOListbyPONO();
                }
                else if (rbtinvoiceno.Checked == true)
                {
                    GetReadyGoodsListPOListbyINVNO();
                }
            }
        }

        private void GetReadyGoodsListPOListbyPONO()
        {
            //GetReadyGoodsListPOListbyPONO
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvreadytoshipgoods.DataSource = dt;
            dt = bal.GetReadyGoodsListPOListbyPONO("GetReadyGoodsListPOListbyPONO", txtpono.Text.Trim());
            gvreadytoshipgoods.DataSource = dt;
            Common.gridcolor2(gvreadytoshipgoods);

        }
        private void GetReadyGoodsListPOListbyINVNO()
        {
            //GetReadyGoodsListPOListbyINVNO
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvreadytoshipgoods.DataSource = dt;
            if (txtinvoiceno.Text != "")
            {
                dt = bal.GetReadyGoodsListPOListbyINVNO("GetReadyGoodsListPOListbyINVNO", Convert.ToInt32(txtinvoiceno.Text.Trim()));
                gvreadytoshipgoods.DataSource = dt;
                Common.gridcolor2(gvreadytoshipgoods);
            }
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (rbtpono.Checked == true)
                {
                    GetReadyGoodsListPOListbyPONO();
                }
                else if (rbtinvoiceno.Checked == true)
                {
                    GetReadyGoodsListPOListbyINVNO();
                }
            }
        }

        private void btnGenerateDONO_Click(object sender, EventArgs e)
        {
            PackingDept.ShipmentDeleveryNoteForm S = new PackingDept.ShipmentDeleveryNoteForm();
            S._dono = LBLDONO.Text.Trim();
            S._consigner = ddlfactoryname.Text.Trim();
            S._fcyid = Convert.ToString(ddlfactoryname.SelectedValue.ToString());
            S._invoiceno = txtinvoiceno.Text.Trim().ToString();
            S._consignee = ddlconsignee.Text.Trim().ToString();
            S._fcyid1 = Convert.ToString(ddlconsignee.SelectedValue.ToString());
            
            if (rbtpono.Checked == true)
            {
                S._Doraisebaseon = "PO BASE DO RAISED";
            }
            if (rbtinvoiceno.Checked == true)
            {
                S._Doraisebaseon = "INVOICE BASE DO RAISED";
            }


            this.Close();
            S.Show();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnClosed_Click(object sender, EventArgs e)
        {

        }

    }
}
