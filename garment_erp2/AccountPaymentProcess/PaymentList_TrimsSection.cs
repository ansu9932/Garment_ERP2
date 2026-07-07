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
namespace garment_erp2.AccountPaymentProcess
{
    public partial class PaymentList_TrimsSection : Form
    {
        public PaymentList_TrimsSection()
        {
            InitializeComponent();
        }

        private void gvsupplierlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string _suppliername = string.Empty;
            _suppliername = Convert.ToString(gvsupplierlist["Supplier Name", e.RowIndex].Value.ToString());
            BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
            DataTable dt = new DataTable();
            dt = bal.GetPaymentDetailsListbySupplier("GetPaymentDetailsListbySupplier", _suppliername);
            gvList.DataSource = dt;
            Common.gridcolor2(gvList);
        }

        private void txtChequeNo_TextChanged(object sender, EventArgs e)
        {
            BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
            DataTable dt = new DataTable();
            dt = bal.GetPaymentDetails_Trimsbylpono("PendingPayment_AdvanceList_Suppliername");
            gvsupplierlist.DataSource = dt;
            Common.gridcolor2(gvsupplierlist);

        }

        private void PaymentList_TrimsSection_Load(object sender, EventArgs e)
        {
            BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
            DataTable dt = new DataTable();
            dt = bal.GetPaymentDetails_Trimsbylpono("PendingPayment_AdvanceList_Suppliername");
            gvsupplierlist.DataSource = dt;
            Common.gridcolor2(gvsupplierlist);
        }
    }
}
