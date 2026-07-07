using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code.BO;
using garment_erp2.App_Code.BAL;

namespace garment_erp2.EMT_DEPT
{
    public partial class AccountRemmitanceForm : Form
    {
        public AccountRemmitanceForm()
        {
            InitializeComponent();
        }

        private void AccountRemmitanceForm_Load(object sender, EventArgs e)
        {
            txtChildInvoice.Text = "";
            txtChildInvoice.Focus();
            this.WindowState = FormWindowState.Maximized;
            bind_Remmitance();
        }

        private void txtChildInvoice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                //dt = balacc.GETVERIFIEDEMTGOODS("GOODSDELEVERTOTM");
                dt = balacc.GOODSDELEVERTOTM_montherinvoice_SEARCH("SEARCHCHILDINVOICELISTBYCHILDINVOICE", txtChildInvoice.Text.Trim());
                 
                if (dt.Rows.Count > 0)
                {
                    gvemtstoregeqty.DataSource = dt;
                    Common.gridcolor2(gvemtstoregeqty);

                     balacc = new bal_add_accountinvoice();
                     dt = new DataTable();
                     dt = balacc.searchGOODSDELEVERTOTM_CHILDinvoice("searchGOODSDELEVERTOTM_CHILDinvoice", txtChildInvoice.Text.Trim());
                   
                    if (dt.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dt;
                        Common.gridcolor2(dataGridView1);

                        BO_ADD_PAYMENTPROCESS objpay = new BO_ADD_PAYMENTPROCESS();
                        objpay.Tminvoiceno = Convert.ToInt32(txtChildInvoice.Text.Trim());
                        objpay.Datetime = DateTime.Now;
                        objpay.Status = "OPEN";
                        objpay.Regid = Common.UserID;
                        objpay.PaymentMethod = "BACS";
                        try
                        {

                            BAL_ADD_PAYMENTPROCESS bal = new BAL_ADD_PAYMENTPROCESS();
                            bal.Insert_AccountRemmitancePaymentList("Insert_AccountRemmitancePaymentList", objpay);
                            txtChildInvoice.Text = "";
                            txtChildInvoice.Focus();
                            bind_Remmitance();
                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                            txtChildInvoice.Focus();
                        }
                        
                    }
                }
            }
        }

        private void bind_Remmitance()
        {
            BAL_ADD_PAYMENTPROCESS bal = new BAL_ADD_PAYMENTPROCESS();
            DataTable dt = new DataTable(); dataGridView2.DataSource = dt;
            dt = bal.GETLISTREMMITANCE("GETLISTREMMITANCE");
            if (dt.Rows.Count > 0)
            {
                dataGridView2.DataSource = dt;
                Common.gridcolor2(dataGridView2);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
        }

        private void gvemtstoregeqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dataGridView2_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
