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
    public partial class INVOICEAMENDOPTION : Form
    {
        public INVOICEAMENDOPTION()
        {
            InitializeComponent();
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_invoicepackedqtysizewise();
                bind_invoicepackedqtysizewise1();
            }
        }

        private void bind_invoicepackedqtysizewise1()
        {
            bal_add_accountinvoice balcc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balcc.BALANCEPAYMENTDETAILSbytminvoiceno("livepackinggoodslistbyinvoiceno", Convert.ToInt32(txtinvoiceno.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                GVINOUT.DataSource = dt; Common.gridcolor2(GVINOUT);
            }
        }
        private void bind_invoicepackedqtysizewise()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.accountinvoicegenerateds
                          where x.invoiceno == Convert.ToInt32(txtinvoiceno.Text.Trim())
                          select x).ToList();
            if (getall.Count() > 0)
            {
                if (getall[0].discountchargename != null)
                {
                    txtdiscountname.Text = getall[0].discountchargename.Trim();
                }
                if (getall[0].discountvalue.ToString() != null)
                {
                    txtdiscountvalue.Text = getall[0].discountvalue.ToString();
                }
                if (getall[0].finaltotalamt.ToString() != null)
                {
                    txtnetamt.Text = getall[0].finaltotalamt.ToString();
                }
                if (getall[0].totalamt.ToString() != null)
                {
                    txtgrossamt.Text = getall[0].totalamt.ToString();
                }
                if (getall[0].totalaminword.Trim().ToString() != null)
                {
                    txtamtinword.Text = getall[0].totalaminword.Trim().ToString();
                }
                if (getall[0].discount.ToString() != null)
                {
                    txtdiscount.Text = getall[0].discount.ToString();
                }

            }
            var getall1 = (from x in context.packingitemlistnumbers
                           join x2 in context.generatepos
                           on x.poid equals x2.poid
                           join x3 in context.styleorderitemdetails
                           on x2.bookno equals x3.styleorderid.ToString()
                           where x.invoiceno == Convert.ToInt32(txtinvoiceno.Text.Trim())
                           select new
                           {
                               x3.currencyname
                           }).ToList();
            if (getall1.Count() > 0)
            {
                lblcurrency.Text = getall1[0].currencyname.Trim();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext CONTEXT = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in CONTEXT.accountinvoicegenerateds
                          where x.invoiceno == Convert.ToInt32(txtinvoiceno.Text.Trim()) && x.IsOutStanding == false
                          select x).ToList();
            if (getall.Count() > 0)
            {
                foreach (App_Code.accountinvoicegenerated a in getall)
                {
                    a.datetime = Convert.ToDateTime(dtpdate.Text.Trim());
                    a.totalaminword = txtamtinword.Text.Trim().ToUpper();
                    a.totalamt = Convert.ToDecimal(txtgrossamt.Text.Trim());
                    a.finaltotalamt = Convert.ToDecimal(txtnetamt.Text.Trim());
                    a.discount = Convert.ToDecimal(txtdiscount.Text.Trim());
                    a.discountchargename = txtdiscountname.Text.Trim().ToUpper();
                    a.discountvalue = Convert.ToDecimal(txtdiscountvalue.Text.Trim());
                    a.revisedcomment = TXTREMARK.Text.Trim().ToUpper();

                    CONTEXT.SubmitChanges();

                }
                MessageBox.Show("UPDATED SUCCESSFULLY...!");
            }
            else
            {
                var getall1 = (from x in CONTEXT.accountinvoicegenerateds
                               where x.invoiceno == Convert.ToInt32(txtinvoiceno.Text.Trim()) && x.IsOutStanding == true
                               select x).ToList();
                if (getall1.Count() > 0)
                {
                    MessageBox.Show("DEAR " + Common.Username1 + " NOT ALLOWED TO AMEND INVOICE Because Tally Posted By  " + getall1[0].taillyupdatebywhom + " "); txtinvoiceno.Focus();
                }
                else { MessageBox.Show("NOT ALLOWED TO AMEND INVOICE "); txtinvoiceno.Focus(); }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in GVINOUT.Rows)
            {
                Int32 _pkid = 0;
                _pkid = Convert.ToInt32(dr.Cells["pkid"].Value.ToString());
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                balacc.updatestatusbyinvoiceno("updatestatusbyinvoiceno", _pkid);
                balacc.invoicedeactive("invoicedeactive", Convert.ToInt32(txtinvoiceno.Text.Trim()));

            }
        }

        private void INVOICEAMENDOPTION_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void txtdiscount_TextChanged(object sender, EventArgs e)
        {
            decimal _discount = decimal.Zero;
            decimal _finalamt = decimal.Zero;
            RS_N2W1 rs = new RS_N2W1();
            if (txtdiscount.Text != "")
            {
                _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtdiscount.Text);
                _discount = _discount / 100;
                _finalamt = _discount * Convert.ToDecimal(txtgrossamt.Text);
                _finalamt = decimal.Round(_finalamt, 2);

                txtdiscountvalue.Text = Convert.ToString(Convert.ToDecimal(txtdiscount.Text) * Convert.ToDecimal(txtgrossamt.Text));
                txtdiscountvalue.Text = Convert.ToString(Convert.ToDecimal(txtdiscountvalue.Text) / 100);

                txtdiscountvalue.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(txtdiscountvalue.Text), 2));
                txtnetamt.Text = _finalamt.ToString();

                txtnetamt.Text = Convert.ToString(Convert.ToDecimal(txtgrossamt.Text.Trim()) - Convert.ToDecimal(txtdiscountvalue.Text.Trim()));

                if (lblcurrency.Text.Trim().ToUpper() == "AED")
                {
                    txtamtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txtnetamt.Text)).ToUpper();
                }
                else if (lblcurrency.Text.Trim().ToUpper() == "GBP")
                {
                    txtamtinword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(txtnetamt.Text)).ToUpper();
                }
                else if (lblcurrency.Text.Trim().ToUpper() == "USD")
                {
                    txtamtinword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(txtnetamt.Text)).ToUpper();
                }
            }
        }
    }
}