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
    public partial class INVOICE_REGISTER : Form
    {
        public INVOICE_REGISTER()
        {
            InitializeComponent();
        }

        private void INVOICE_REGISTER_Load(object sender, EventArgs e)
        {
            this.CenterToParent();

        }

        private void btnfactorytofactoryaccountinvoicegenerated_Click(object sender, EventArgs e)
        {
            ACCOUNT.ACCOUNTINVOICEFACTORYTOFACTORY Afcy = new ACCOUNTINVOICEFACTORYTOFACTORY();
            this.Close();
            Afcy.Show();
        }

        private void btnjffdeleverqty_Click(object sender, EventArgs e)
        {
            //go to jff form delever qty list 

            ACCOUNT.JFFDELEVERYITEMLIST Afcy = new JFFDELEVERYITEMLIST();
            this.Close();
            Afcy.Show();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            ACCOUNT.ACCOUNTINVOICEFACTORYTOFACTORY Afcy = new ACCOUNTINVOICEFACTORYTOFACTORY();
            this.Close();
            Afcy.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ACCOUNT.AccountSMSInvoice Afcy = new AccountSMSInvoice();
            this.Close();
            Afcy.Show();

        }

        private void button9_Click(object sender, EventArgs e)
        {
            ACCOUNT.SupplierToIndiaInvoiceView a = new SupplierToIndiaInvoiceView();
            this.Close();
            a.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ACCOUNT.ACCOUNT_VIEW V = new ACCOUNT_VIEW();
            this.Close(); 
            V.Show(); 

        }

        private void btnpomisreport_Click(object sender, EventArgs e)
        {
            ACCOUNT.GenerateFashionwordInvoice V = new ACCOUNT.GenerateFashionwordInvoice();
            this.Close();
            V.Show();
        }

        private void btnjffdeleverqtyview_Click(object sender, EventArgs e)
        {
            ACCOUNT.jffinvoiceview V = new jffinvoiceview();
            this.Close();
            V.Show(); 

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }

        private void BTNCUTTINGREPORT_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {
            ACCOUNT.AccountSalesTrims V = new ACCOUNT.AccountSalesTrims();
            V.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            ACCOUNT.TrimsSalesList V = new ACCOUNT.TrimsSalesList();
            V.Show();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ACCOUNT.Fashionworldlist v = new Fashionworldlist();
            v.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            PerformaInvoice.PerformaInvoice a = new PerformaInvoice.PerformaInvoice();
            a.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            PerformaInvoice.PerformaInvoiceView A = new PerformaInvoice.PerformaInvoiceView();
            A.Show();
        }

        private void btnviewfactorytofactorylist_Click(object sender, EventArgs e)
        {

        }
    }
}
