using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;

namespace garment_erp2.CUSTOME_DEPT
{
    public partial class CUSTOMEDEPT : Form
    {
        public CUSTOMEDEPT()
        {
            InitializeComponent();
        }

        private void btnaddsupplier_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.custome_supplierdetail sup = new garment_erp2.App_Code.custome_supplierdetail()
            {
                isactive = true,
                regid = Common.UserID,
                suppliername = txtsuppliername.Text.Trim().ToUpper(),
            };
            context.custome_supplierdetails.InsertOnSubmit(sup);
            context.SubmitChanges();
            MessageBox.Show("Data Entered Successfully");
            bind_supplierlist();
            ddlsupplierlist_imort.Text = txtsuppliername.Text.Trim();
            ddlsupplierlist_imort.Text = "";

        }

        private void bind_supplierlist()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            dt = bal.BIND_SUPPLIERLIST("BIND_SUPPLIERLIST");

            ddlsupplierlist_imort.DataSource = dt;
            ddlsupplierlist_imort.DisplayMember = "SUPPLIERNAME";
            ddlsupplierlist_imort.ValueMember = "SUPPLIERID";


            gvsupplierlist.DataSource = dt;
            Common.gridcolor1(gvsupplierlist);

        }

        private void btnadditem_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.customeitemname item = new garment_erp2.App_Code.customeitemname()
            {
                itemname = txtitemname.Text.Trim().ToUpper(),

            };
            context.customeitemnames.InsertOnSubmit(item);
            context.SubmitChanges();
            MessageBox.Show("Data Entered Successfully");
            bind_itemlist();
            ddlitemname_import.Text = txtitemname.Text;
            txtitemname.Text = ""; txtitemname.Focus();


        }

        private void bind_itemlist()
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            dt = bal.BIND_SUPPLIERLIST("BIND_IMPORT_ITEM");
            if (dt.Rows.Count > 0)
            {
                ddlitemname_import.DataSource = dt;
                ddlitemname_import.DisplayMember = "itemname";
                ddlitemname_import.ValueMember = "customeitemnameid";
                gvitemlist.DataSource = dt;
                Common.gridcolor2(gvitemlist);
            }
        }

        private void CUSTOMEDEPT_Load(object sender, EventArgs e)
        {
            bind_itemlist();
            bind_supplierlist();
            bind_currencyname();
            bind_itemlist_IMPORT();
            bind_billofentrylist();
            bind_billofentrydetails();
        }

        private void bind_billofentrydetails()
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvviewlist.Columns.Clear();
            gvviewlist.DataSource = dt;
            dt = bal.BIND_SUPPLIERLIST("viewdetails_billofentry_IMPORTLIST");

            gvviewlist.DataSource = dt;
            Common.gridcolor2(gvviewlist);

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvviewlist.Columns.Add(btn);
            btn.HeaderText = "Details";
            btn.Text = "Click Me";
            btn.Name = "btnshowdetails";
            btn.UseColumnTextForButtonValue = true;


        }

        private void bind_billofentrylist()
        {


            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            dt = bal.BIND_SUPPLIERLIST("bind_billofentry");
            if (dt.Rows.Count > 0)
            {
                cmb_import_billofentry.DataSource = dt;
                cmb_import_billofentry.DisplayMember = "IMOPORT_BILL_OF_ENTRY";
                cmb_import_billofentry.ValueMember = "IMOPORT_BILL_OF_ENTRY";
            }
        }
        private void bind_currencyname()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var query1 = (from x in context.currencydetails
                          orderby x.currencyid descending
                          select new
                          {
                              x.currencyid,
                              x.currencyname,
                          }).ToList();

            ddlcurrencyname_import.DataSource = query1;
            ddlcurrencyname_import.DisplayMember = "currencyname";
            ddlcurrencyname_import.ValueMember = "currencyid";

        }

        private bool Validation_ExportList()
        {
            bool flag = false;

            try
            {

                if (txtexport_billofentry.Text.ToString().Trim() == "" || txtexport_billofentry.Text.ToString().Trim() == null)
                {

                    MessageBox.Show("Required Export Bill OF Entry !"); txtexport_billofentry.Focus();
                }
                else if (TXTEXPORTREMARK.Text.ToString().Trim() == "" || TXTEXPORTREMARK.Text.ToString().Trim() == null)
                {

                    MessageBox.Show("Required Export Remark !"); TXTEXPORTREMARK.Focus();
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

        private bool Validation_AddImportlist()
        {
            bool flag = false;

            try
            {

                if (txtbillofentry_import.Text.ToString().Trim() == "" || txtbillofentry_import.Text.ToString().Trim() == null)
                {

                    MessageBox.Show("Required Import Bill OF Entry !"); txtbillofentry_import.Focus();
                }
                else if (txtremark_import.Text.ToString().Trim() == "" || txtremark_import.Text.ToString().Trim() == null)
                {

                    MessageBox.Show("Required Import Remark !"); txtremark_import.Focus();
                }
                else if (txttqty_import.Text.ToString().Trim() == "" || txttqty_import.Text.ToString().Trim() == null || txttqty_import.Text.ToString().Trim() == "0")
                {

                    MessageBox.Show("Required Import Qty!"); txttqty_import.Focus();
                }
                else if (txtinvoiceno_import.Text.ToString().Trim() == "" || txtinvoiceno_import.Text.ToString().Trim() == null || txtinvoiceno_import.Text.ToString().Trim() == "0")
                {

                    MessageBox.Show("Required Import Invoice NO!"); txtinvoiceno_import.Focus();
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

        private void btnadd_importitem_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (Validation_AddImportlist().Equals(true))
            {
                App_Code.customeimportitemdetail item = new garment_erp2.App_Code.customeimportitemdetail()
                {
                    currencyid = Convert.ToInt32(ddlcurrencyname_import.SelectedValue.ToString()),
                    datetime = Convert.ToDateTime(dtpimport.Text),
                    import_billofentry = (txtbillofentry_import.Text),
                    invoiceno = txtinvoiceno_import.Text.Trim(),
                    isactive = true,
                    qty = Convert.ToDecimal(txttqty_import.Text),
                    regid = Common.UserID,
                    remark = txtremark_import.Text.Trim().ToUpper(),
                    supplierid = Convert.ToInt32(ddlsupplierlist_imort.SelectedValue.ToString()),
                    totalamt = Convert.ToDecimal(txtttamt_import.Text),
                    unitprice = Convert.ToDecimal(txttqty_import.Text) / Convert.ToDecimal(txtttamt_import.Text),
                    custome_masterfbid = Convert.ToInt32(ddlitemname_import.SelectedValue.ToString()),
                    INWORDQTY = Convert.ToDecimal(txttqty_import.Text),
                    customeimprtid = 0
                };
                context.customeimportitemdetails.InsertOnSubmit(item);
                context.SubmitChanges();
                MessageBox.Show("Data Entered Successfully");
                txtttamt_import.Text = ""; txttqty_import.Text = "";
                bind_itemlist_IMPORT(); bind_billofentrydetails(); BIND_viewdetails_billofentry();
            }
        }

        private void bind_itemlist_IMPORT()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            dt = bal.BIND_SUPPLIERLIST("BIND_ITEMLIST_IMPORT");
            if (dt.Rows.Count > 0)
            {
                gvitem_import.DataSource = dt;
                Common.gridcolor2(gvitem_import);
            }
        }

        private void btnsubmit_billofentry_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.customeimportdetail import = new garment_erp2.App_Code.customeimportdetail()
            {
                datetime = DateTime.Now,
                isactive = true,
                regid = Common.UserID
            };
            context.customeimportdetails.InsertOnSubmit(import);
            context.SubmitChanges();
            if (import.customeimprtid > 0)
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = bal.update_importitemlist("update_importitemlist", import.customeimprtid);
                MessageBox.Show(import.customeimprtid + " UPDATE SUCCESSFULLY");
            }
            bind_itemlist_IMPORT();
            bind_billofentrylist();
            bind_billofentrydetails();
            gvitem_import.DataSource = null;
            txttqty_import.Text = "0"; txtremark_import.Text = ""; txtinvoiceno_import.Text = ""; txtbillofentry_import.Text = "";
        }

        private void cmb_import_billofentry_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            if (cmb_import_billofentry.Text != "")
            {
                dt = bal.bind_IMPORTLISTbyimportbillofentry("bind_IMPORTLISTbyimportbillofentry", cmb_import_billofentry.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvexportlist.DataSource = dt;
                    gvexportlist.Columns["customeimportitemid"].Visible = false;
                    Common.gridcolor2(gvexportlist);
                    BIND_viewdetails_billofentry();
                }
            }
        }

        private void btnadditemfromstock_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            if (Validation_ExportList().Equals(true))
            {
                decimal _issuedqty = decimal.Zero;
                decimal _qty = decimal.Zero;
                Int32 _cusid = 0;
                if (DialogResult.Yes == MessageBox.Show("You want to Issue Qty this record?", "Issue Bill Of Entry ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    int i = 0;

                    foreach (DataGridViewRow dr in gvexportlist.Rows)
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToString(dr.Cells[1].Value).ToString() != "")
                            {
                                _cusid = Convert.ToInt32(dr.Cells["customeimportitemid"].Value.ToString());
                                _issuedqty = Convert.ToDecimal(dr.Cells[1].Value.ToString());
                                _qty = Convert.ToDecimal(dr.Cells["qty"].Value.ToString());
                                if (_issuedqty > _qty)
                                {
                                    MessageBox.Show("Not Allowed ! please check issued qty ");
                                    dr.Cells[0].Selected = true;
                                    break;
                                }
                                custome_exportdetail export = new custome_exportdetail()
                                {
                                    customeimportitemid = _cusid,
                                    issuedqty = _issuedqty,
                                    datetime = Convert.ToDateTime(dtpexport.Text),
                                    export_billofentry = txtexport_billofentry.Text.Trim().ToUpper(),
                                    remark = TXTEXPORTREMARK.Text.Trim().ToUpper(),
                                    isactive = true,
                                    status = "OPEN",
                                };
                                context.custome_exportdetails.InsertOnSubmit(export);
                                context.SubmitChanges();
                                BIND_viewdetails_billofentry();
                            }
                        }

                    }
                    MessageBox.Show("Data Entered Successfully");

                }
            }
        }

        private void BIND_viewdetails_billofentry()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvissuedqtylist.DataSource = dt;
            dt = bal.bind_IMPORTLISTbyimportbillofentry("viewdetails_billofentry", cmb_import_billofentry.Text.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                gvissuedqtylist.DataSource = dt;
                Common.gridcolor2(gvissuedqtylist);
            }

        }

        private void btnexportbillofentry_Click(object sender, EventArgs e)
        {

            Int32 _cusid = 0;
            decimal _balqty = decimal.Zero;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            foreach (DataGridViewRow dr in gvissuedqtylist.Rows)
            {
                _cusid = Convert.ToInt32(dr.Cells["customeimportitemid"].Value.ToString());
                _balqty = Convert.ToDecimal(dr.Cells["BalQty"].Value.ToString());

                //gvissuedqtylist.DataSource = dt;
                dt = bal.updateissuedqty("updateissuedqty", _cusid, _balqty);

            }
            if (gvissuedqtylist.Rows.Count > 0) { MessageBox.Show("UPDATE STOCK SUCCESSFULLY"); }
            bind_billofentrydetails();
            BIND_viewdetails_billofentry();
            txtexport_billofentry.Text = ""; TXTEXPORTREMARK.Text = "";

        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void gvviewlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == gvviewlist.Columns["btnshowdetails"].Index && e.RowIndex >= 0)
            {
                Int32 _id = 0;
                _id = Convert.ToInt32(gvviewlist["customeimportitemid", e.RowIndex].Value.ToString());

                string _str = string.Empty;
                _str = Convert.ToString(gvviewlist["import_billofentry", e.RowIndex].Value.ToString());

                pnlviewissued.Visible = true;
                lblsectedbillofentry.Text = _str.ToUpper();

                DataTable dtwkid = new DataTable();
                dtwkid = bal.viewdetails_billofentry_EXPORTLIST_ISSSUEDLIST("viewdetails_billofentry_EXPORTLIST_ISSSUEDLIST", _id);


                gvexe.DataSource = dtwkid;
                Common.gridcolor1(gvexe);
                //pnlfinalexe.Visible = true;
                //panel16.Visible = true;
                //pnlfinalexe.BringToFront();
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            pnlviewissued.Visible = false;
        }
        private void txtbillofentry_import_LostFocus(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.billofentrycheck("billofentrycheck", txtbillofentry_import.Text.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show(txtbillofentry_import.Text.Trim().ToUpper() + " Already Exist");
                txtbillofentry_import.Focus();
            }

        }

    }
}
