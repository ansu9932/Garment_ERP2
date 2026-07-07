using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;
namespace garment_erp2.EMT_DEPT
{
    public partial class RETURNGOODS : Form
    {
        public RETURNGOODS()
        {
            InitializeComponent();
        }

        private void txtlinecode_KeyDown(object sender, KeyEventArgs e)
        {
            GVBALSTOCK.Columns.Clear();

            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                dt = balmaster.GetInvoiceDetailsbyStyleno("GetInvoiceDetailsbyStyleno", txtlinecode.Text.Trim());
                GVBALSTOCK.DataSource = dt;
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                GVBALSTOCK.Columns.Add(btn1);
                btn1.HeaderText = "CLICK ME";
                btn1.Text = "Click Me..";
                btn1.Name = "btnproceed";
                btn1.UseColumnTextForButtonValue = true;
            }

        }

        private void GVBALSTOCK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVBALSTOCK.Columns["btnproceed"].Index && e.RowIndex >= 0)
            {
                Int32 _POID = 0;
                _POID = Convert.ToInt32(GVBALSTOCK["POID", e.RowIndex].Value.ToString());

                Int32 _styleorderitemid = 0;
                _styleorderitemid = Convert.ToInt32(GVBALSTOCK["styleorderitemid", e.RowIndex].Value.ToString());

                Int32 _INVOICENO = 0;
                _INVOICENO = Convert.ToInt32(GVBALSTOCK["INVOICENO", e.RowIndex].Value.ToString());
                lblreturnpoid.Text = _POID.ToString();
                lblstyleorderitemid.Text = _styleorderitemid.ToString();
                _txtinvno.Text = _INVOICENO.ToString();
                pnlview.Visible = true;
            }

        }

        private void GVBALSTOCK_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void RETURNGOODS_Load(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new App_Code.erpdbDataContext();
            string _Type = string.Empty;
            if (rbtReturnGoods.Checked == true)
            {
                _Type = rbtReturnGoods.Text.ToUpper();

            }
            else if (rbtShopQty.Checked == true)
            {
                _Type = rbtShopQty.Text.ToUpper();
            }
            RETURNGOODSITEMLIST r = new App_Code.RETURNGOODSITEMLIST()
            {
                buyerstyleno = txtlinecode.Text.Trim(),
                FaultyQty = Convert.ToInt32(_txtfaultyqty.Text.Trim()),
                Invoiceno = Convert.ToInt32(_txtinvno.Text.Trim()),
                poid = Convert.ToInt32(lblreturnpoid.Text.Trim()),
                styleorderitemid = Convert.ToInt32(lblstyleorderitemid.Text.Trim()),
                id = 0,
                type = _Type,
                regid = Common.UserID,

            };

            context.RETURNGOODSITEMLISTs.InsertOnSubmit(r);
            context.SubmitChanges();
            pnlview.Visible = false;

            var getall = (from x in context.RETURNGOODSITEMLISTs
                          where x.id == 0 && x.regid == Common.UserID
                          select x).ToList();
            if (getall.Count() > 0)
            {
                dataGridView1.DataSource = getall;
                Common.gridcolor2(dataGridView1);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new App_Code.erpdbDataContext();
            RETURNGOODSLIST r = new RETURNGOODSLIST()
            {
                datetime = DateTime.Now,
                partydebiteno = _txtdebitenono.Text.Trim(),
                isactive = true,
                regid = Common.UserID,
            };
            context.RETURNGOODSLISTs.InsertOnSubmit(r);
            context.SubmitChanges();

            var getall = (from x in context.RETURNGOODSITEMLISTs
                          where x.id == 0 && x.regid == Common.UserID
                          select x).ToList();
            if (getall.Count() > 0)
            {
                foreach (App_Code.RETURNGOODSITEMLIST s1 in getall)
                {
                    s1.id = r.id;
                    context.SubmitChanges();
                }
            }
            _txtdebitenono.Text = "";
            GVBALSTOCK.DataSource = null;
            dataGridView1.DataSource = null;
            _txtdebitenono.Text = "";
            MessageBox.Show("Data Enter Successfully..!");
            Print(r.id);
        }
        public void Print(Int32 _ID)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print ?", "RETURN GOODS/SHORT QTY ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                DataTable dt = new DataTable();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                dt = balmaster.ReturnGoodsPrintbyID("ReturnGoodsPrintbyID", _ID);

                if (dt.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;
                    rptViewer r = new rptViewer();
                    r.View_Report_EMTPRINT("RETURNGOODS", "", dt, "L");
                    r.Show();
                }
            }
            this.Enabled = true;
            this.Text = "RETURN GOODS AND SHORTAGE QTY ";

        }
        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnClosed_Click(object sender, EventArgs e)
        {
            pnlview.Visible = false;
            _txtfaultyqty.Text = "0"; _txtinvno.Text = "0";
        }

        private void rbtReturnGoods_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtReturnGoods.Checked == true) { label4.Text = rbtReturnGoods.Text.ToUpper(); }
            else if (rbtShopQty.Checked == true) { label4.Text = rbtShopQty.Text.ToUpper(); }
        }

        private void _txtInvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            GVBALSTOCK.Columns.Clear();

            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                dt = balmaster.GetInvoiceDetailsbyInvoiceno("GetInvoiceDetailsbyInvoiceno", Convert.ToInt32(_txtInvoiceno.Text.Trim()));
                GVBALSTOCK.DataSource = dt;
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                GVBALSTOCK.Columns.Add(btn1);
                btn1.HeaderText = "CLICK ME";
                btn1.Text = "Click Me..";
                btn1.Name = "btnproceed";
                btn1.UseColumnTextForButtonValue = true;
            }

        }
    }
}
