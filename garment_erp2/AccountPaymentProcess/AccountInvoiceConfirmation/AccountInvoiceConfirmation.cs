using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.AccountInvoiceConfirmation
{
    public partial class AccountInvoiceConfirmation : Form
    {
        string _InvoiceType = string.Empty;
        string _Year = string.Empty;

        public AccountInvoiceConfirmation()
        {
            InitializeComponent();
        }

        private void AccountInvoiceConfirmation_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            InvoiceSummaryWithBrandwise();

        }
        public void InvoiceSummaryWithBrandwise()
        {
            gvsummary_master.Columns.Clear();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable InvoiceSummary = new DataTable();
            gvsummary_master.DataSource = InvoiceSummary;
            InvoiceSummary = bal.InvoiceRegisterSummary("getinvoicelistonly");
            gvsummary_master.DataSource = InvoiceSummary;
            Common.gridcolor2(gvsummary_master);
            gvsummary_master.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvsummary_master.Columns.Add(btn);
            btn.HeaderText = "DETAILS";
            btn.Text = "DETAIL";
            btn.Name = "btnClick";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;
        }

        private void gvInvoiceList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvsummary_master_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvInvoiceList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsummary_master_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvsummary_master.Columns["btnClick"].Index && e.RowIndex >= 0)
            {
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvInvoiceList.Columns.Clear();
                //InoviceType
                //YEAR

                //SP : GetInvoiceDetailsbyInvoiceTypeAndYear
                //SP : GetInvoiceDetailsbyInvoiceTypeAndYearAndCustomerid
                //SP : GetInvoiceDetailsbyInvoiceTypeAndCustomerid

                gvInvoiceList.DataSource = dt;
                _InvoiceType = gvsummary_master["BRANDNAME", e.RowIndex].Value.ToString();
                _Year = gvsummary_master["year", e.RowIndex].Value.ToString();

                //dt = bal.GetConfirmationListAccountInvoiceListbyBrandname("GetConfirmationListAccountInvoiceListbyBrandname", _Year, _InvoiceType);
                dt = bal.GetConfirmationListAccountInvoiceListbyBrandname1("ListOFOutStandingBalanceInvoicelistFORMATE_false", _Year, _InvoiceType);

                gvInvoiceList.DataSource = dt;
                Common.gridcolor2(gvInvoiceList);
                gvInvoiceList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvInvoiceList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvInvoiceList.Columns.Add(btn);
                btn.HeaderText = "Tally Posting";
                btn.Text = "Click Me";
                btn.Name = "btntallypost";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;



                bal = new global::bal_add_accountinvoice();
                DataTable dt1 = new DataTable();

                dt = bal.GetConfirmationListAccountInvoiceListbyBrandname1("ListOFOutStandingBalanceInvoicelistFORMATE_true", _Year, _InvoiceType);
                gvTallypostedTallyvoucherList.DataSource = dt;
                Common.gridcolor2(gvTallypostedTallyvoucherList);
                gvTallypostedTallyvoucherList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvTallypostedTallyvoucherList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


            }
        }

        private void txttallyamtgbp_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnupdatetailly_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            if (Convert.ToInt32(txttallyno.Text) > 0)
            {


                if (Convert.ToDecimal(_txtnetamount.Text.Trim()) == Convert.ToDecimal(_tallyamount.Text.Trim()))
                {
                    Int32 _Invoiceno = 0;

                    _Invoiceno = Convert.ToInt32(_txtinvoiceno.Text); // int.Parse(gvInvoiceList.Rows[selectedIndex].Cells["INVOICENO"].Value.ToString()); //Convert.ToInt32(gvExpence["REQUESTID", e.RowIndex].Value.ToString());

                    string _type = string.Empty;

                    _type = Convert.ToString(lblinvoicetype.Text.Trim()); //Convert.ToInt32(gvExpence["REQUESTID", e.RowIndex].Value.ToString());

                    if (_type.ToUpper() == "TRADING")
                    {
                        bal.UpdateIsoutstandingByInvoiceno("UpdateIsoutstandingByInvoiceno1", _Invoiceno, Common.Username1, txttallyno.Text.Trim(), Convert.ToDateTime(dtptaillydate.Text).ToString("dd/MMM/yyyy"), Convert.ToDecimal(_tallyamount.Text.Trim()));
                    }
                    else
                    {
                        bal.UpdateIsoutstandingByInvoiceno("UpdateIsoutstandingByInvoiceno", _Invoiceno, Common.Username1, txttallyno.Text.Trim(), Convert.ToDateTime(dtptaillydate.Text).ToString("dd/MMM/yyyy"), Convert.ToDecimal(_tallyamount.Text.Trim()));
                    }
                    _txtnetamount.Text = "0";
                    txttallyno.Text = "0";
                    _tallyamount.Text = "0";
                    _txtinvoiceno.Text = "0";
                    lblinvoicetype.Text = "";
                    pnltallyposting.Visible = false;
                    bal = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();

                    gvInvoiceList.Columns.Clear();
                    gvInvoiceList.DataSource = dt;

                    dt = bal.GetConfirmationListAccountInvoiceListbyBrandname1("ListOFOutStandingBalanceInvoicelistFORMATE_false", _Year, _InvoiceType);
                    gvInvoiceList.DataSource = dt;
                    Common.gridcolor2(gvInvoiceList);
                    gvInvoiceList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvInvoiceList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    gvInvoiceList.Columns.Add(btn);
                    btn.HeaderText = "Tally Posting";
                    btn.Text = "Click Me";
                    btn.Name = "btntallypost";
                    btn.Width = 90;
                    btn.UseColumnTextForButtonValue = true;


                    bal = new global::bal_add_accountinvoice();
                    DataTable dt1 = new DataTable();

                    dt1 = bal.GetConfirmationListAccountInvoiceListbyBrandname1("ListOFOutStandingBalanceInvoicelistFORMATE_true", _Year, _InvoiceType);
                    gvTallypostedTallyvoucherList.DataSource = dt1;
                    Common.gridcolor2(gvTallypostedTallyvoucherList);
                    gvTallypostedTallyvoucherList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvTallypostedTallyvoucherList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                    InvoiceSummaryWithBrandwise();
                }
                else
                {
                    MessageBox.Show("Dear " + Common.Username1 + " TALLY AMOUNT AND INVOICE AMOUNT MISS MATCH, Please Check Amount ....!");
                    _tallyamount.Focus();

                }
            }
            else
            {
                MessageBox.Show("Please Mention Tally No ...!");
                txttallyno.Focus();

            }
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvInvoiceList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvInvoiceList.Columns["btntallypost"].Index && e.RowIndex >= 0)
            {

                Int32 _Invoiceno = 0;


                _Invoiceno = Convert.ToInt32(gvInvoiceList["INVOICENO", e.RowIndex].Value.ToString()); //Convert.ToInt32(gvExpence["REQUESTID", e.RowIndex].Value.ToString());
                _txtinvoiceno.Text = _Invoiceno.ToString();
                string _type = string.Empty;

                _type = Convert.ToString(gvInvoiceList["InoviceType", e.RowIndex].Value.ToString()); //Convert.ToInt32(gvExpence["REQUESTID", e.RowIndex].Value.ToString());
                lblinvoicetype.Text = _type.ToString();

                decimal _netamount = decimal.Zero;
                _netamount = Convert.ToDecimal(Convert.ToString(gvInvoiceList["netamt", e.RowIndex].Value.ToString()));

                pnltallyposting.Visible = true;
                _txtnetamount.Text = _netamount.ToString();
                _tallyamount.Text = _netamount.ToString();

            }
        }

        private void gvInvoiceList_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvTallypostedTallyvoucherList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
