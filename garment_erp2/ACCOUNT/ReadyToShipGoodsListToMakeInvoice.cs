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
    public partial class ReadyToShipGoodsListToMakeInvoice : Form
    {
        public ReadyToShipGoodsListToMakeInvoice()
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

        private void TXTPONO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //TobeRequireInvoicebyPono
                RS_N2W1 rs = new RS_N2W1();
                BO_MASTERCHART obj = new BO_MASTERCHART();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable(); gvreadytoshipgoods.DataSource = dt;
                DataTable dtsum = new DataTable();
                dt = balacc.TobeRequireInvoicebyPono("TobeRequireInvoicebyPono", TXTPONO.Text.Trim());
                if (dt.Rows.Count > 0) { gvreadytoshipgoods.DataSource = dt; Common.gridcolor2(gvreadytoshipgoods); }


            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvreadytoshipgoods.Rows)
            {
                if (dr.Cells[0].Value != null)
                {
                    Int32 _POID = Convert.ToInt32(dr.Cells["poid"].Value.ToString());
                    string _Shipmode = Convert.ToString(dr.Cells["shipmode"].Value.ToString());
                    string _Color = Convert.ToString(dr.Cells["color"].Value.ToString());
                    Int32 _hscodeid = Convert.ToInt32(ddlhscodenum.SelectedValue.ToString());
                    //Insert_readytoshippolist
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    dt = balacc.CheckExitReadyToPolist("CheckExitReadyToPolist", _POID, _Shipmode);
                    if (dt.Rows.Count == 0)
                    {
                        balacc.Insert_readytoshippolist("Insert_readytoshippolist", _POID, Common.UserID, _Shipmode, _hscodeid);
                        READYTOSHIPINVOICEBYZERO(); bind_hscode();
                    }
                    else
                    {
                        MessageBox.Show("Selected PO Already Exits ...? PONO " + dt.Rows[0]["PONO"].ToString() + " COLOR : " + _Color);
                    }
                }
            }
        }

        private void READYTOSHIPINVOICEBYZERO()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.READYTOSHIPINVOICEBYZERO("READYTOSHIPINVOICEBYZERO");
            GVLIST.DataSource = dt; Common.gridcolor2(GVLIST);

        }
        private void bind_hscode()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            //dt = bal.getcontainerdetails("gethscodedetails");
            dt = bal.gethscodelist("gethscodelist");

            if (dt.Rows.Count > 0)
            {
                ddlhscode.DataSource = dt;
                ddlhscode.DisplayMember = "hscodenumber";
                ddlhscode.ValueMember = "hscodenumber";
            }
        }
        private void ReadyToShipGoodsListToMakeInvoice_Load(object sender, EventArgs e)
        {
            READYTOSHIPINVOICEBYZERO(); bind_hscode();
            this.WindowState = FormWindowState.Maximized;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //insert_hscode
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.hscodedetail hs = new garment_erp2.App_Code.hscodedetail()
            {
                hscode = textBox4.Text.Trim(),
                hscodenumber = textBox3.Text.Trim(),
                type = textBox4.Text.Trim(),
            };
            context.hscodedetails.InsertOnSubmit(hs);
            context.SubmitChanges();
            textBox4.Text = "";
            textBox3.Text = "";
            bind_hscode();

        }
        private void bind_hscode1()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.getcontainerdetails("gethscodedetails");
            if (dt.Rows.Count > 0)
            {
                ddlhscode.DataSource = dt;
                ddlhscode.DisplayMember = "hscodenumber";
                ddlhscode.ValueMember = "hscodeid";
            }
        }

        private void ddlhscode_SelectedIndexChanged(object sender, EventArgs e)
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.gethscodedetailsbyname("gethscodedetailsbyname", ddlhscode.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                ddlhscodenum.DataSource = dt;
                ddlhscodenum.DisplayMember = "hscode";
                ddlhscodenum.ValueMember = "hscodeid";
            }
        }
    }
}
