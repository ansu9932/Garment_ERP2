using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.TRADING
{
    public partial class FinalTradingConfirmation : Form
    {
       public Int32 _tradingid = 0;
        public FinalTradingConfirmation()
        {
            InitializeComponent();
        }
        private void bind_currencyname()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var query1 = (from x in context.currencynamedetails
                          orderby x.currencyid descending
                          select new
                          {
                              x.currencyid,
                              x.currencyname,
                          }).ToList();


            ddlcurrency_selling.DataSource = query1;
            ddlcurrency_selling.DisplayMember = "currencyname";
            ddlcurrency_selling.ValueMember = "currencyid";

        }
        private void FinalTradingConfirmation_Load(object sender, EventArgs e)
        {
            lbladminid.Text = _tradingid.ToString();
            BAL_ADD_TRADING BAL = new BAL_ADD_TRADING();
            DataTable dt = new DataTable();
            dt = BAL.GETTRADINGDETAILSBYUNAPPROVEDBYID("GETTRADINGDETAILSBYUNAPPROVEDBYID", Convert.ToInt32(lbladminid.Text.Trim()));
            GVITEMLIST.DataSource = dt;
            Common.gridcolor2(GVITEMLIST);
            bind_currencyname();
            _txtSupplierDeleveryDate.Text = Convert.ToDateTime(dt.Rows[0]["supplierdeleverydate"].ToString()).ToString("dd/MMM/yyyy");
            _txtSupplerIntodate.Text = Convert.ToDateTime(dt.Rows[0]["supplierintodate"].ToString()).ToString("dd/MMM/yyyy");
            _txtgeneralInstruction.Text = dt.Rows[0]["Generalterms"].ToString();
            _txtPackingInstruction.Text = dt.Rows[0]["PackingInstruction"].ToString();
            _txtSpecialInstruction.Text = dt.Rows[0]["SpecialInstruction"].ToString();
            GVITEMLIST.Columns["Generalterms"].Visible = false;
            GVITEMLIST.Columns["Generalterms"].Visible = false;
            GVITEMLIST.Columns["PackingInstruction"].Visible = false;
            GVITEMLIST.Columns["SpecialInstruction"].Visible = false;
            GVITEMLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            GVITEMLIST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }

        private void GVITEMLIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();
            BO_ADD_TRADING obj = new BO_ADD_TRADING();
            obj.Confirdatetime = DateTime.Now;
            obj.Confirmusername = Common.Username1;
            obj.Tradingid = Convert.ToInt32(lbladminid.Text.Trim());
            foreach (DataGridViewRow dr in GVITEMLIST.Rows)
            {
                Int32 _ID = 0;
                _ID = Convert.ToInt32(dr.Cells["tradingitemlist"].Value);

                decimal _sellingvalue = decimal.Zero;
                _sellingvalue = Convert.ToDecimal(dr.Cells["sellingprice"].Value);

                decimal _BuyingValue = decimal.Zero;
                _BuyingValue = Convert.ToDecimal(dr.Cells["buyingprice"].Value);

                baltrad.updatetradingconfirmation_admin11("updatetradingconfirmation_admin11", _ID, _sellingvalue, _BuyingValue,Convert.ToInt32(ddlcurrency_selling.SelectedValue.ToString())
                    ,Convert.ToDateTime(_txtSupplierDeleveryDate.Text.Trim())
                    , Convert.ToDateTime(_txtSupplerIntodate.Text.Trim()));


            }
            baltrad.updatetradingconfirmation_admin("updatetradingconfirmation_admin", obj);

            MessageBox.Show("Trading " + lbladminid.Text + " Approved Successfully...!");
            this.Close();
            TRADING.tradingconfirmationbyadmin A = new TRADING.tradingconfirmationbyadmin();
            A.Show();

        }

        private void dtpsupplierdeleverdate_ValueChanged(object sender, EventArgs e)
        {
            _txtSupplierDeleveryDate.Text = Convert.ToDateTime(dtpsupplierdeleverdate.Text.Trim()).ToString("dd/MMM/yyyy");
        }

        private void dtpSupplierIntodate_ValueChanged(object sender, EventArgs e)
        {
            _txtSupplerIntodate.Text = Convert.ToDateTime(dtpSupplierIntodate.Text.Trim()).ToString("dd/MMM/yyyy");


        }

        private void dtpsupplierdeleverdate_CloseUp(object sender, EventArgs e)
        {
            _txtSupplierDeleveryDate.Text = Convert.ToDateTime(dtpsupplierdeleverdate.Text.Trim()).ToString("dd/MMM/yyyy");

        }

        private void dtpSupplierIntodate_CloseUp(object sender, EventArgs e)
        {
            _txtSupplerIntodate.Text = Convert.ToDateTime(dtpSupplierIntodate.Text.Trim()).ToString("dd/MMM/yyyy");

        }

        private void chksupplierdeleverydate_CheckedChanged(object sender, EventArgs e)
        {
            dtpsupplierdeleverdate.Visible = false;
            if (chksupplierdeleverydate.Checked == true)
            {
                dtpsupplierdeleverdate.Visible = true;
            }
        }

        private void chksupplierintodate_CheckedChanged(object sender, EventArgs e)
        {
            dtpSupplierIntodate.Visible = false;
            if (chksupplierintodate.Checked == true)
            {
                dtpSupplierIntodate.Visible = true;
            }

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

            if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                System.Data.DataTable dtreport = new System.Data.DataTable();
                BAL_ADD_TRADING baltrad = new global::BAL_ADD_TRADING();
                dtreport = baltrad.GETTRADINGDETAILSBYUNAPPROVEDBYID("GetTradingdetailsbyTrading_Print", Convert.ToInt32(lbladminid.Text.Trim()));
                if (dtreport.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report_TradingReport("TradingPurchaseOrder", "", dtreport, "P");
                    r.Show();
                }
            }
        }
    }
}
