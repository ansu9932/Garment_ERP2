using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.JFF
{
    public partial class createshopitem : Form
    {
        public createshopitem()
        {
            InitializeComponent();
        }

        private void createshopitem_Load(object sender, EventArgs e)
        {
            bind_currencyname(); Getshoppinglistbyregid(); bind_deleverybrandname();
            bind_season();
            this.CenterToScreen();
        }
        private void bind_season()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = null;
            dt = balacc.checklist_pomislist1111("getseasonlist");
            if (dt.Rows.Count > 0)
            {
                txtseason.DataSource = dt;
                txtseason.DisplayMember = "season";
                txtseason.ValueMember = "season";

            }
        }

        private void bind_currencyname()
        {

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetSalaryPackageProfile("Bind_Currency");
            if (dt.Rows.Count > 0)
            {
                ddlcurrency.DataSource = dt;
                ddlcurrency.DisplayMember = "currencyname";
                ddlcurrency.ValueMember = "currencyid";
                ddlcurrency.Text = "AED";

                //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                //var query1 = (from x in context.currencydetails
                //              orderby x.currencyid descending
                //              select new
                //              {
                //                  x.currencyid,
                //                  x.currencyname,
                //              }).ToList();

                //ddlcurrency1.DataSource = query1;
                //ddlcurrency1.DisplayMember = "currencyname";
                //ddlcurrency1.ValueMember = "currencyid";

            }
        }
        private bool Validation_ShopGenerateNo()
        {
            bool flag = false;

            try
            {



                if (TXTPRODUCTNAME.Text.ToString().Trim() == "" || TXTPRODUCTNAME.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ProductName!"); TXTPRODUCTNAME.Focus();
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

        private bool Validation_ShopItemList()
        {
            bool flag = false;

            try
            {



                if (TXTSTYLENAME.Text.ToString().Trim() == "" || TXTSTYLENAME.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required StyleName!"); TXTSTYLENAME.Focus();
                }

                else if (TXTETFNO.Text.ToString().Trim() == "" || TXTETFNO.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ETF NO..!"); TXTETFNO.Focus();
                }

                else if (TXTCOLOR.Text.ToString().Trim() == "" || TXTCOLOR.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Color..!"); TXTCOLOR.Focus();
                }
                else if (TXTETNO.Text.ToString().Trim() == "" || TXTETNO.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ET NO..!"); TXTETNO.Focus();
                }
                else if (txtdonumber.Text.ToString().Trim() == "" || txtdonumber.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required DoNumber..!"); txtdonumber.Focus();
                }
                else if (TXTQTY.Text.ToString().Trim() == "" || TXTQTY.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Qty..!"); TXTQTY.Focus();
                }
                else if (txtunitprice.Text.ToString().Trim() == "" || txtunitprice.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required UnitPrice..!"); txtunitprice.Focus();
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

        private void okButton_Click(object sender, EventArgs e)
        {
            bal_add_customer bal = new bal_add_customer();
            if (Validation_ShopItemList().Equals(true))
            {
                try
                {
                    string _Season = string.Empty;
                    _Season = txtseason.Text.Trim().ToUpper() + txtseasonyear.Text.Trim().ToUpper();

                    bal.Insert_ShopItem("Insert_ShopItem", TXTSTYLENAME.Text.Trim().ToUpper(), TXTETFNO.Text.Trim().ToUpper(), TXTCOLOR.Text.Trim().ToUpper(), Convert.ToInt32(TXTETNO.Text.Trim()), Convert.ToInt32(TXTQTY.Text.Trim()), Convert.ToInt32(ddlcurrency.SelectedValue.ToString()), Common.UserID, _Season, Convert.ToDecimal(txtunitprice.Text.Trim()), Convert.ToInt32(txtdonumber.Text.Trim()));

                    MessageBox.Show("Data Entered Successfully...!");
                    TXTSTYLENAME.Text = "";
                    TXTCOLOR.Text = "";
                    TXTETFNO.Text = "";
                    TXTETNO.Text = "";
                    TXTQTY.Text = "";
                    txtdonumber.Text = "";
                    Getshoppinglistbyregid();


                }
                catch (Exception exp)
                {

                }
            }
        }

        private void Getshoppinglistbyregid()
        {
            GVSHOPITEM.Columns.Clear();
            bal_add_customer bal = new bal_add_customer();
            DataTable dt = new DataTable(); GVSHOPITEM.DataSource = dt;

            dt = bal.Getshoppinglistbyregid("Getshoppinglistbyregid", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                GVSHOPITEM.DataSource = dt;
                Common.gridcolor2(GVSHOPITEM);


                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                GVSHOPITEM.Columns.Add(btn);
                btn.HeaderText = "Delete";
                btn.Text = "Delete";
                btn.Name = "btnDelete";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

            }
        }
        private void bind_deleverybrandname()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.getbranddeleverylist("getbranddeleverylist");
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandid";
            }
        }
        private void btnGeneratePo_Click(object sender, EventArgs e)
        {
            bal_add_customer bal = new bal_add_customer();
            if (Validation_ShopGenerateNo().Equals(true))
            {   
                try
                {
                    bal.Insert_ShopBooking("Insert_ShopBooking", Convert.ToInt32(ddlbrandname.SelectedValue.ToString()), Common.UserID, TXTPRODUCTNAME.Text.Trim().ToUpper());
                    DataTable dt = new DataTable();
                    bal = new bal_add_customer();

                    dt = bal.Getshoppinglistbyregid("getShopbookingNumberbyid", Common.UserID);
                    bal.UpdateShopBooknubyzeroandregid("UpdateShopBooknubyzeroandregid", Convert.ToInt32(dt.Rows[0][0].ToString()), Common.UserID);
                    MessageBox.Show(dt.Rows[0][0].ToString() + " ORDER NUMBER GENERATED..! ");
                    TXTPRODUCTNAME.Text = ""; bind_deleverybrandname();
                    GVSHOPITEM.DataSource = null;
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }

            }

        }

        private void txtseasonyear_TextChanged(object sender, EventArgs e)
        {

        }

        private void GVSHOPITEM_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVSHOPITEM.Columns["btndelete"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                bal.Deleteshoppinglistbyshopitemid("Deleteshoppinglistbyshopitemid", Convert.ToInt32(GVSHOPITEM[0, e.RowIndex].Value.ToString()));
                Getshoppinglistbyregid();       
            }
        }
    }
}
