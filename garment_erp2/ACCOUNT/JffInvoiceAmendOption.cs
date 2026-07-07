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
    public partial class JffInvoiceAmendOption : Form
    {
        public JffInvoiceAmendOption()
        {
            InitializeComponent();
        }

        private void gvjffgoods_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            gvjffgoods.Columns.Clear();
            if (e.KeyCode == Keys.Enter)
            {
                txttotalgw.Text = "0";
                txtttlnw.Text = "0";
                txtttlpack.Text = "0";
                txtttamt.Text = "0";

                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                DataTable dtsum = new DataTable();
                dtreport = bal.gETSHOPDETAILSBYINVOICENO("gETdETAILSBYINVOICENO_uPDATE", Convert.ToInt32((txtinvoiceno.Text.Trim())));
                if (dtreport.Rows.Count > 0)
                {

                    dtsum = bal.gETSHOPDETAILSBYINVOICENO("Getsumbyinvoiceno", Convert.ToInt32((txtinvoiceno.Text.Trim())));


                    RS_N2W1 rs = new RS_N2W1();

                    txtamountinword.Text = rs.changeNumericToWords(Convert.ToDouble(dtsum.Rows[0]["Ttlamt"].ToString()));

                    txttotalgw.Text = dtsum.Rows[0]["ttlGW"].ToString();
                    txtttlnw.Text = dtsum.Rows[0]["TTlnw"].ToString();
                    txtttlpack.Text = dtsum.Rows[0]["totalqty"].ToString();
                    txtttamt.Text = dtsum.Rows[0]["Ttlamt"].ToString();
                    gvjffgoods.DataSource = dtreport;
                    Common.gridcolor2(gvjffgoods);

                    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                    gvjffgoods.Columns.Add(btn1);
                    btn1.HeaderText = "Delete";
                    btn1.Text = "Delete";
                    btn1.Name = "btnDelete";
                    btn1.Width = 90;
                    btn1.UseColumnTextForButtonValue = true;
                }
                else
                {
                    dtreport = bal.gETSHOPDETAILSBYINVOICENO("gETdETAILSBYINVOICENO_uPDATE_1", Convert.ToInt32((txtinvoiceno.Text.Trim())));
                
                    dtsum = bal.gETSHOPDETAILSBYINVOICENO("Getsumbyinvoiceno_1", Convert.ToInt32((txtinvoiceno.Text.Trim())));


                    RS_N2W1 rs = new RS_N2W1();

                    txtamountinword.Text = rs.changeNumericToWords(Convert.ToDouble(dtsum.Rows[0]["Ttlamt"].ToString()));

                    txttotalgw.Text = dtsum.Rows[0]["ttlGW"].ToString();
                    txtttlnw.Text = dtsum.Rows[0]["TTlnw"].ToString();
                    txtttlpack.Text = dtsum.Rows[0]["totalqty"].ToString();
                    txtttamt.Text = dtsum.Rows[0]["Ttlamt"].ToString();
                    gvjffgoods.DataSource = dtreport;
                    Common.gridcolor2(gvjffgoods);

                    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                    gvjffgoods.Columns.Add(btn1);
                    btn1.HeaderText = "Delete";
                    btn1.Text = "Delete";
                    btn1.Name = "btnDelete";
                    btn1.Width = 90;
                    btn1.UseColumnTextForButtonValue = true;
                }
            }

        }

        private void gvjffgoods_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvjffgoods.Columns["btnDelete"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataSet dtreport = new DataSet();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                Int32 _SHOPINVOICEITEMID = Convert.ToInt32((gvjffgoods["ID", e.RowIndex].Value.ToString()));
                //sp : DeleteAccountShopInvoiceItemListbyID
                bal.DeleteAccountShopInvoiceItemListbyID("DeleteAccountShopInvoiceItemListbyID", _SHOPINVOICEITEMID);

                txttotalgw.Text = "0";
                txtttlnw.Text = "0";
                txtttlpack.Text = "0";
                txtttamt.Text = "0";

                DataTable dtreport1 = new DataTable();
                bal = new bal_add_accountinvoice();
                DataTable dtsum = new DataTable();
                dtreport1 = bal.gETSHOPDETAILSBYINVOICENO("gETdETAILSBYINVOICENO_uPDATE", Convert.ToInt32((txtinvoiceno.Text.Trim())));
                if (dtreport1.Rows.Count > 0)
                {
                    dtsum = bal.gETSHOPDETAILSBYINVOICENO("Getsumbyinvoiceno", Convert.ToInt32((txtinvoiceno.Text.Trim())));

                    txttotalgw.Text = dtsum.Rows[0]["ttlGW"].ToString();
                    txtttlnw.Text = dtsum.Rows[0]["TTlnw"].ToString();
                    txtttlpack.Text = dtsum.Rows[0]["totalqty"].ToString();
                    txtttamt.Text = dtsum.Rows[0]["Ttlamt"].ToString();
                    RS_N2W1 rs = new RS_N2W1();

                    txtamountinword.Text = rs.changeNumericToWords(Convert.ToDouble(dtsum.Rows[0]["Ttlamt"].ToString()));
                    gvjffgoods.Columns.Clear();

                    gvjffgoods.DataSource = dtreport;
                    Common.gridcolor2(gvjffgoods);

                    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                    gvjffgoods.Columns.Add(btn1);
                    btn1.HeaderText = "Delete";
                    btn1.Text = "Delete";
                    btn1.Name = "btnDelete";
                    btn1.Width = 90;
                    btn1.UseColumnTextForButtonValue = true;
                }
            }

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            DataSet dtreport = new DataSet();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            try
            {


                bal.UpdateJffInvoicebyINvoiceno("UpdateJffInvoicebyINvoiceno", Convert.ToDecimal(txtttlpack.Text), Convert.ToDecimal(txtttamt.Text), Convert.ToString(txtamountinword.Text), Convert.ToDecimal(txttotalgw.Text), Convert.ToDecimal(txtttlnw.Text), Convert.ToString(TXTTOTALVOLUMN.Text), Convert.ToInt32(txtinvoiceno.Text));
                MessageBox.Show("INVOICE AMEND SUCCESSFULLY...!");
                ACCOUNT.jffinvoiceview A = new jffinvoiceview();
                this.Close();
                A.Show();
            }
            catch (Exception exp) { MessageBox.Show(exp.Message); }
        }
    }
}
