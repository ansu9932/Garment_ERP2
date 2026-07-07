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
    public partial class GenerateFashionwordInvoice : Form
    {
        public GenerateFashionwordInvoice()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }
        private void bind_deleverybrandname()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.getbranddeleverylist("getbranddeleverylist");
            if (dt.Rows.Count > 0)
            {
                cmbbranddelevername.DataSource = dt;
                cmbbranddelevername.DisplayMember = "brandname";
                cmbbranddelevername.ValueMember = "brandid";
            }
        }
        private void GetFashionworlditemdescripotionbyzero()
        {
            BO_ADD_ACCOUNTINVOICE OBJACC = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable(); GVFW.DataSource = dt;
            dt = balacc.getSalesTrimsinvoicenumber1("GetFashionworlditemdescripotionbyzero");
            GVFW.DataSource = dt;
            Common.gridcolor2(GVFW);

        }

        private void getinvoicenumber()
        {
            BO_ADD_ACCOUNTINVOICE OBJACC = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getSalesTrimsinvoicenumber1("GetFashionWorldInvNumberByLpono");
            if (dt.Rows.Count > 0)
            {
                _TXTFWINVOICENO.Text = Convert.ToString(Convert.ToInt32(dt.Rows[0][0].ToString()) + 1);
            }
            else { _TXTFWINVOICENO.Text = "1"; }
            _TXTFWINVOICENO.ReadOnly = true;

        }
        private void GenerateFashionwordInvoice_Load(object sender, EventArgs e)
        {
            bind_deleverybrandname(); getinvoicenumber();
            ddlcurrencyname.Text = "AED";
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnItem_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            decimal _ttlamt = decimal.Zero;
            _ttlamt = Convert.ToDecimal(Convert.ToDecimal(_txtqty.Text.Trim()) * Convert.ToDecimal(_txtrate.Text.Trim()));

            balacc.Insert_FashionWorldInv("Insert_FashionWorldInv", Convert.ToInt32(cmbbranddelevername.SelectedValue.ToString()), Common.UserID, DateTime.Now, Convert.ToInt32(_TXTDONO.Text.Trim()), Convert.ToDateTime(dtpdodate.Text.Trim()), _txtitemdescription.Text.Trim(), Convert.ToInt32(_txtqty.Text.Trim()), Convert.ToString(ddluom.Text.Trim()), Convert.ToDecimal(_txtrate.Text.Trim()), ddlcurrencyname.Text.Trim(), _ttlamt);
            GetFashionworlditemdescripotionbyzero();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = balacc.GetAmtInwordbyzero1("GetAmtInwordbyzero");
            string _currencyname = string.Empty;
            _currencyname = dt.Rows[0]["Currencyname"].ToString();
            RS_N2W1 rs = new RS_N2W1();
            
            balacc.UPdateFWIDbyzero("UPdateFWIDbyzero", Convert.ToInt32(_TXTFWINVOICENO.Text.Trim()),Convert.ToString(rs.changeCurrencyToWords_pound(Convert.ToDouble(dt.Rows[0][0].ToString())).ToUpper()));

            GetFashionworlditemdescripotionbyzero();

        }
    }
}
