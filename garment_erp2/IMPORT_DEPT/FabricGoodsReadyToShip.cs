using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code.BAL;
using garment_erp2.App_Code.BO;
namespace garment_erp2.IMPORT_DEPT
{
    public partial class FabricGoodsReadyToShip : Form
    {
        public string _CTGMODE = string.Empty;

        public FabricGoodsReadyToShip()
        {
            InitializeComponent();
        }
        public void searchtrims(Int32 lpono)
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt2 = null;
            dt3 = null;
            gvfabricorder.DataSource = null;

            dt = bal.fabricpurchaseorderbylpono("Getlpodetailsbylpono_Trimsection", lpono);

            gvfabricorder.Columns.Clear();
            if (dt != null && dt.Rows.Count > 0)
            {
                gvfabricorder.DataSource = dt;
                Common.gridcolor2(gvfabricorder);
                gvfabricorder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvfabricorder.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                gvfabricorder.Columns.Add(btn1);
                btn1.HeaderText = "RDY To Ship";
                btn1.Text = "Click Me";
                btn1.Name = "btnRdyToShip";
                btn1.UseColumnTextForButtonValue = true;
            }

        }
        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (_CTGMODE == "FABRIC")
                {
                    bind_purchaseorder11(Convert.ToInt32(txtpono.Text.Trim()));
                    GetGoodsImEportALREADYBYLPONO(Convert.ToInt32(txtpono.Text.Trim()));
                }
                if (_CTGMODE == "TRIMS")
                {
                    searchtrims(Convert.ToInt32(txtpono.Text.Trim()));
                    GetGoodsImEportALREADYBYLPONO_trim(Convert.ToInt32(txtpono.Text.Trim()));
                }
            }
        }

        private void GetGoodsImEportALREADYBYLPONO_trim(int _Lpono)
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = null;
            GVSHIPPINGPROCESS.DataSource = null;
            dt = bal.fabricpurchaseorderbylpono("GetGoodsImEportALREADYBYLPONO_trim", _Lpono);
            if (dt.Rows.Count > 0)
            {
                GVSHIPPINGPROCESS.DataSource = dt;
                Common.gridcolor2(GVSHIPPINGPROCESS);
                GVSHIPPINGPROCESS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVSHIPPINGPROCESS.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
        }
        private void GetGoodsImEportALREADYBYLPONO(int _Lpono)
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = null;
            GVSHIPPINGPROCESS.DataSource = null;
            dt = bal.fabricpurchaseorderbylpono("GetGoodsImEportALREADYBYLPONONEW", _Lpono);
            if (dt.Rows.Count > 0)
            {
                GVSHIPPINGPROCESS.DataSource = dt;
                Common.gridcolor2(GVSHIPPINGPROCESS);
                GVSHIPPINGPROCESS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVSHIPPINGPROCESS.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
        }

        public void bind_purchaseorder11(Int32 _lpono)
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt2 = null;
            dt3 = null;
            gvfabricorder.DataSource = null;

            dt = bal.fabricpurchaseorderbylpono("fabricpurchaseorderbylpono", _lpono);

            gvfabricorder.Columns.Clear();
            if (dt != null && dt.Rows.Count > 0)
            {
                gvfabricorder.DataSource = dt;
                gvfabricorder.Columns["lpoitemid"].Visible = false;
                gvfabricorder.Columns["composition"].Visible = false;
                gvfabricorder.Columns["width"].Visible = false;
                gvfabricorder.Columns["weight"].Visible = false;

                Common.gridcolor2(gvfabricorder);
                gvfabricorder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvfabricorder.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                gvfabricorder.Columns.Add(btn1);
                btn1.HeaderText = "RDY To Ship";
                btn1.Text = "Click Me";
                btn1.Name = "btnRdyToShip";
                btn1.UseColumnTextForButtonValue = true;

            }
        }

        private void gvfabricorder_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvfabricorder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvfabricorder.Columns["btnRdyToShip"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                if (_CTGMODE.ToUpper() == "FABRIC")
                {
                    DataTable dtreport = new DataTable();
                    BAL_ADD_IMPORTCLEAR bal = new BAL_ADD_IMPORTCLEAR();
                    dtreport = bal.fabricpurchaseorderbylpono("fabricpurchaseorderbylpoitemid", Convert.ToInt32(gvfabricorder["lpoitemid", e.RowIndex].Value.ToString()));
                    if (dtreport.Rows.Count > 0)
                    {
                        pnlview.Visible = true;
                        txtpurqty.Text = "0";
                        txtinvoiceqty.Text = "0";
                        txtexcess.Text = "0";
                        txtinvoiceamt.Text = "0";
                        lbllpoitemid.Text = gvfabricorder["lpoitemid", e.RowIndex].Value.ToString();
                        lblunitprice.Text = gvfabricorder["unitprice", e.RowIndex].Value.ToString();
                        txtpurqty.Text = dtreport.Rows[0]["Pur Qty"].ToString();
                        txtinvoiceqty.Text = dtreport.Rows[0]["Pur Qty"].ToString();
                        txtinvoiceqty.BackColor = Color.Bisque;
                        txtpurchaseby.Text = dtreport.Rows[0]["username"].ToString();

                        lblweight.Text = dtreport.Rows[0]["weight"].ToString();
                        lblwidth.Text = dtreport.Rows[0]["width"].ToString();
                        lblcmp.Text = dtreport.Rows[0]["composition"].ToString();
                        txtinvoiceqty.Focus();
                    }
                }
                if (_CTGMODE.ToUpper() == "TRIMS")
                {
                    pnlview.Visible = true;
                    txtpurqty.Text = "0";
                    txtinvoiceqty.Text = "0";
                    txtexcess.Text = "0";
                    txtinvoiceamt.Text = "0";
                    lbllpoitemid.Text = gvfabricorder["trimssubcategoryid", e.RowIndex].Value.ToString();
                    lblunitprice.Text = gvfabricorder["unitinprice", e.RowIndex].Value.ToString();
                    txtpurqty.Text = gvfabricorder["PUR QTY", e.RowIndex].Value.ToString();
                    txtinvoiceqty.Text = gvfabricorder["PUR QTY", e.RowIndex].Value.ToString();
                    txtinvoiceqty.BackColor = Color.Bisque;
                    txtpurchaseby.Text = gvfabricorder["PURCHASENAME", e.RowIndex].Value.ToString();

                    lblweight.Text = gvfabricorder["ITEMNAME", e.RowIndex].Value.ToString();
                    lblweight.Text = "ITEM :";
                    txtinvoiceqty.Focus();
                    txtinvoiceqty.SelectAll();
                }
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void btnClosed_Click(object sender, EventArgs e)
        {
            pnlview.Visible = false;
            lbllpoitemid.Text = "0";
            lblunitprice.Text = "0";
            txtinvoiceamt.Text = "0";
            txtinvoiceqty.Text = "0";
            txtexcess.Text = "0";
        }

        private void txtinvoiceqty_TextChanged(object sender, EventArgs e)
        {
            txtexcess.Text = Convert.ToString(Convert.ToDecimal(txtinvoiceqty.Text) - Convert.ToDecimal(txtpurqty.Text));
            txtinvoiceamt.Text = Convert.ToString(Convert.ToDecimal(lblunitprice.Text.Trim()) * Convert.ToDecimal(txtinvoiceqty.Text));
            txtinvoiceamt.ReadOnly = true;
            txtexcess.ReadOnly = true;
        }
        private void updateinvoiceqtyintolpo(int _lpoitemid, decimal _invoiceqty, string _date)
        {
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.updateinvoiceqty("UPDATEINVOICEQTYINTOLPO", _invoiceqty, _lpoitemid, _date);

            var updae = (from x in context.createbomdetails
                         where x.lpoitemid == _lpoitemid
                         select x).ToList();
            if (updae.Count() > 0)
            {
                foreach (App_Code.createbomdetail c in updae)
                {
                    c.ETAdate = Convert.ToDateTime(Convert.ToDateTime(_date).ToString("dd/MMM/yyyy"));
                    context.SubmitChanges();
                }
            }

        }
        private void btnReadyToShipQty_Click(object sender, EventArgs e)
        {
            if (_CTGMODE.ToUpper() == "FABRIC")
            {
                BIND_SHPPINGPORT();
                Insert_GoodsImportPlanning_FB();
                bind_purchaseorder11(Convert.ToInt32(txtpono.Text.Trim()));
                GetGoodsImEportALREADYBYLPONO(Convert.ToInt32(txtpono.Text.Trim()));


            }
            if (_CTGMODE.ToUpper() == "TRIMS")
            {
                if (txtinvoiceno.Text == "")
                {
                    BIND_SHPPINGPORT();
                }
                Insert_GoodsImportPlanning_TRIMS();
                searchtrims(Convert.ToInt32(txtpono.Text.Trim()));
                GetGoodsImEportALREADYBYLPONO_trim(Convert.ToInt32(txtpono.Text.Trim()));
            }



        }

        private void Insert_GoodsImportPlanning_FB()
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            BO_ADD_IMPORTCLEAR obj = new App_Code.BO.BO_ADD_IMPORTCLEAR();
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            string _status = "";
            if (rbtopen.Checked == true) { _status = "BAL FABRIC TO COME"; }
            else if (rbtclosed.Checked == true) { _status = "CLOSED"; }

            obj.Invoiceqtyentrydate = DateTime.Now;
            obj.Invoiceno = txtinvoiceno.Text.Trim().ToUpper();
            obj.Invoiceqty = Convert.ToDecimal(txtinvoiceqty.Text.Trim());
            obj.Lpoitemid = Convert.ToInt32(lbllpoitemid.Text.Trim());
            obj.RowMaterialCategoryname = "Fabric_Row_Material";
            obj.Shipmode = "SEA";
            obj.FabricUsername = Common.Username1;
            obj.Blno = txtblno.Text.Trim().ToUpper();
            obj.ETDDATE = Convert.ToDateTime(dtpETDdate.Text);
            obj.Shppingport = Convert.ToInt32(ddlshippingport.SelectedValue.ToString());


            try
            {
                bal.Insert_GoodsImportPlanning("Insert_GoodsImportPlanning", obj);

                App_Code.fabricpurchaseinvoicedetail b = new garment_erp2.App_Code.fabricpurchaseinvoicedetail()
                {
                    datetime = DateTime.Now,
                    grvno = 0,
                    importdate = "",
                    invoiceqty = Convert.ToDecimal(Convert.ToDecimal(txtinvoiceqty.Text.Trim())),
                    shippingdate = Convert.ToDateTime(dtpETDdate.Text).ToString("dd/MMM/yyyy"),
                    status = _status,
                    lpoitemid = Convert.ToInt32(lbllpoitemid.Text.Trim()),
                    username = Common.Username1,
                    invoiceno = txtinvoiceno.Text.Trim(),
                };
                context.fabricpurchaseinvoicedetails.InsertOnSubmit(b);
                context.SubmitChanges();

                updateinvoiceqtyintolpo(Convert.ToInt32(lbllpoitemid.Text.Trim()), Convert.ToDecimal(txtinvoiceqty.Text.Trim()), Convert.ToDateTime(dtpETDdate.Text).ToString("dd/MMM/yyyy"));
                pnlview.Visible = false;
                lbllpoitemid.Text = "0";
                lblunitprice.Text = "0";
                txtinvoiceamt.Text = "0";
                txtinvoiceqty.Text = "0";
                txtexcess.Text = "0";
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
        private void Insert_GoodsImportPlanning_TRIMS()
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            BO_ADD_IMPORTCLEAR obj = new App_Code.BO.BO_ADD_IMPORTCLEAR();
            obj.Invoiceqtyentrydate = DateTime.Now;
            obj.Invoiceno = txtinvoiceno.Text.Trim().ToUpper();
            obj.Invoiceqty = Convert.ToDecimal(txtinvoiceqty.Text.Trim());
            obj.Lpoitemid = Convert.ToInt32(0);
            obj.RowMaterialCategoryname = "TRIMS_Row_Material";
            obj.Shipmode = "SEA";
            obj.FabricUsername = Common.Username1;
            obj.Blno = txtblno.Text.Trim().ToUpper();
            obj.ETDDATE = Convert.ToDateTime(dtpETDdate.Text);
            obj.TRIMSSUBCATEGORYID = Convert.ToInt32(lbllpoitemid.Text.Trim());
            obj.LPONO = Convert.ToInt32(txtpono.Text.Trim());
            obj.Shppingport = Convert.ToInt32(ddlshippingport.SelectedValue.ToString());
            try
            {
                bal.Insert_GoodsImportPlanning_Trims("Insert_GoodsImportPlanning_Trims", obj);
                pnlview.Visible = false;
                lbllpoitemid.Text = "0";
                lblunitprice.Text = "0";
                txtinvoiceamt.Text = "0";
                txtinvoiceqty.Text = "0";
                txtexcess.Text = "0";
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        private void GVSHIPPINGPROCESS_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void pnlview_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnaddshippingport_Click(object sender, EventArgs e)
        {
            //sp:InsertShippingPort
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            bal.InsertShippingPort("InsertShippingPort", Common.Username1, txtshippingportAdd.Text.Trim().ToUpper());
            BIND_SHPPINGPORT();

        }

        private void BIND_SHPPINGPORT()
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetGoodsImportPlanning("GetShippingPort");
            if (dt.Rows.Count > 0)
            {
                ddlshippingport.DataSource = dt;
                ddlshippingport.DisplayMember = "shippingportname";
                ddlshippingport.ValueMember = "shippingportId";
            }

        }

        private void FabricGoodsReadyToShip_Load(object sender, EventArgs e)
        {
            BIND_SHPPINGPORT();
        }
    }
}
