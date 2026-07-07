using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.OutStandingClear
{
    public partial class OutStandingPartywiseList : Form
    {
        public Int32 _CID = 0;
        public OutStandingPartywiseList()
        {
            InitializeComponent();
        }

        public void ListOfOutstandingInvoice()
        {
            gvInvoiceList.Visible = false;
            gvOutStandingClear.Visible = true;
            gvInvoiceList.SendToBack();

            gvOutStandingClear.Columns.Clear();
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.ListOfOutstandingInvoice("ListOfOutstandingInvoice");
            if (dt.Rows.Count > 0)
            {
                gvOutStandingClear.DataSource = dt;
                Common.gridcolor2(gvOutStandingClear);
                gvOutStandingClear.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvOutStandingClear.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvOutStandingClear.Columns.Add(btn);
                btn.HeaderText = "ClickMe";
                btn.Text = "Click Me";
                btn.Name = "btnRdyToMakePayment";
                btn.Width = 220;
                btn.UseColumnTextForButtonValue = true;

            }


        }
        private void OutStandingPartywiseList_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            ListOfOutstandingInvoice();
        }

        private void gvOutStandingClear_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                string Brandname = string.Empty;

            }
        }

        private void gvOutStandingClear_Enter(object sender, EventArgs e)
        {

        }

        private void gvOutStandingClear_RowEnter(object sender, DataGridViewCellEventArgs e)
        {


        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ListOfOutstandingInvoice();
        }

        private void gvOutStandingClear_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvOutStandingClear.Columns["btnRdyToMakePayment"].Index && e.RowIndex >= 0)
            {


                string _Brandname = string.Empty;
                _Brandname = Convert.ToString(gvOutStandingClear["brandname", e.RowIndex].Value.ToString());
                string _year = string.Empty;
                _year = Convert.ToString(gvOutStandingClear["year", e.RowIndex].Value.ToString());

                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = bal.ListOFOutStandingBalanceInvoicelist("ListOFOutStandingBalanceInvoicelist", _year, _Brandname);
                if (dt.Rows.Count > 0)
                {
                    gvInvoiceList.Visible = true;
                    gvInvoiceList.DataSource = dt;
                    Common.gridcolor2(gvInvoiceList);
                    gvInvoiceList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvInvoiceList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                }
            }
        }

        private void gvOutStandingClear_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvOutStandingClear_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvOutStandingClear.Columns["btnRdyToMakePayment"].Index && e.RowIndex >= 0)
            {


                string _Brandname = string.Empty;
                _Brandname = Convert.ToString(gvOutStandingClear["COMPANYNAME", e.RowIndex].Value.ToString());
                string _year = string.Empty;
                _year = Convert.ToString(gvOutStandingClear["year", e.RowIndex].Value.ToString());

                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = bal.ListOFOutStandingBalanceInvoicelist("ListOFOutStandingBalanceInvoicelistFORMATE", _year, _Brandname);

                _CID = Convert.ToInt32(dt.Rows[0]["CUSTOMERID"].ToString());

                DataTable dt1 = new DataTable();
                dt1 = bal.ListOFOutStandingBalanceInvoicelist1("ListOFOutStandingBalanceInvoicelist1", _Brandname);
                if (dt.Rows.Count > 0)
                {

                    gvInvoiceList.Visible = true;
                    gvOutStandingClear.Visible = false;
                    gvOutStandingClear.SendToBack();
                    gvInvoiceList.DataSource = dt;
                    Common.gridcolor2(gvInvoiceList);
                    gvInvoiceList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvInvoiceList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                }
            }
        }

        private void gvInvoiceLIst_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvOutStandingClear_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AccountPaymentProcess.OutStandingClear.OutStandingInvoiceClearance A = new AccountPaymentProcess.OutStandingClear.OutStandingInvoiceClearance();
            A._CustID = _CID;
            this.Close();
            A.Show();
        }

        private void gvInvoiceList_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvInvoiceList.IsCurrentCellDirty)
            {
                gvInvoiceList.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnInvoiceOutStndClear_Click(object sender, EventArgs e)
        {
            //sp:Insert_OutStandingClearList
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            Int32 _cusid = 0;


            try
            {
                int k = 0;
                foreach (DataGridViewRow dr in gvInvoiceList.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {
                        k++;

                    }
                }
                if (k > 0)
                {
                    foreach (DataGridViewRow dr in gvInvoiceList.Rows)
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {
                            Int32 _InvoiceNo = 0;
                            decimal _balamt = decimal.Zero;
                            string _InoviceType = string.Empty;

                            _InvoiceNo = Convert.ToInt32(dr.Cells["invoiceno"].Value.ToString());
                            _cusid = Convert.ToInt32(dr.Cells["CUSTOMERID"].Value.ToString());
                            _InoviceType = Convert.ToString(dr.Cells["InoviceType"].Value.ToString());

                            _balamt = Convert.ToDecimal(dr.Cells["BAL"].Value.ToString());


                            string _status = string.Empty;

                            bal.Insert_OutStandingClearList1("Insert_OutStandingClearList", Convert.ToInt32(_InvoiceNo), DateTime.Now, Convert.ToDecimal(_balamt), Common.UserID, "", "FINAL CLOSED", _cusid, _InoviceType);

                        }
                    }
                    MessageBox.Show("Data Enter Successfully..!");
                    AccountPaymentProcess.OutStandingClear.OutStandingInvoiceClearance A = new AccountPaymentProcess.OutStandingClear.OutStandingInvoiceClearance();
                    A._CustID = _cusid;
                    this.Close();
                    A.Show();
                }
                else
                {
                    MessageBox.Show("Please Select Invoice ..!");

                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetOutStandingClear1("GetInvoiceListReceivedbyPartywise",_CID);
            gvInvoiceList.DataSource = dt;
            Common.gridcolor2(gvInvoiceList);

            gvInvoiceList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvInvoiceList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            gvInvoiceList.Columns["Customerid"].Visible = false;
            gvInvoiceList.Columns["ID"].Visible = false;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            ListOfOutstandingInvoice();
        }
    }
}
