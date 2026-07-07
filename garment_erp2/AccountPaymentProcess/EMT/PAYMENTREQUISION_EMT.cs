using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.EMT
{
    public partial class PAYMENTREQUISION_EMT : Form
    {
        public PAYMENTREQUISION_EMT()
        {
            InitializeComponent();
        }

        private void PAYMENTREQUISION_EMT_Load(object sender, EventArgs e)
        {
            bind_UnpaidDetails();
            this.WindowState = FormWindowState.Maximized;
        }
        private void bind_UnpaidDetails()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.EMTPaymentList("GetEMTUnPaidDetails");
            if (dt.Rows.Count > 0)
            {
                gvPaymentVc.DataSource = dt;
                Common.gridcolor2(gvPaymentVc);
                gvPaymentVc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvPaymentVc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
        }
        private void bind_StorageCharges()
        {
            gvsummary.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            pnlMsg.Visible = true; pnlMsg.BringToFront(); pnlMsg.Show();
            this.Enabled = false;
            dt = balacc.EMTPaymentList("EMTPaymentList");
            if (dt.Rows.Count > 0)
            {
                pnlMsg.Visible = false;
                this.Enabled = true;
                gvsummary.DataSource = dt;
                Common.gridcolor2(gvsummary);
                gvsummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvsummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;



                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvsummary.Columns.Add(btn1);
                btn1.HeaderText = "Details";
                btn1.Text = "View";
                btn1.Name = "btnViewStorage";
                btn1.Width = 220;
                btn1.UseColumnTextForButtonValue = true;


            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //Create Payment Voucher....
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            if (rbtStorageChg.Checked == true)
            {
                foreach (DataGridViewRow dr1 in GvAdd.Rows)
                {
                    if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                    {
                        string _stylename = Convert.ToString(dr1.Cells["stylename"].Value.ToString());
                        
                        decimal _TotalCharges = decimal.Zero;

                        _TotalCharges = Convert.ToDecimal(dr1.Cells["TotalCharges"].Value.ToString()); //TotalCharges
                        string _closingdate = Convert.ToString(_txtclosingdate.Text.Trim());
                        string _emtinvoiceno = Convert.ToString(_txtemtinvoiceno.Text.Trim());
                        //_TotalCharges = Convert.ToDecimal((_txttotalcharges.Text.Trim()));
                        string _buyercode = Common.InsertBuyerCode("STORAGE_CHARGES");
                        Int32 _paymentid = 0;
                        DataTable dt = new DataTable();

                        dt = bal.Insert_Payment_EMT("Insert_Payment_EMT", DateTime.Now, Convert.ToInt32(_emtinvoiceno), Convert.ToInt32(_txtetfno.Text.Trim()), Common.UserID, _closingdate, 1, Convert.ToInt32(_buyercode), Convert.ToInt32(Common.fcyid), rbtStorageChg.Text.Trim(), Convert.ToDecimal(_TotalCharges), 0);

                        _paymentid = Convert.ToInt32(dt.Rows[0][0].ToString());

                        bal.UpdatePaymentProcess1("UpdatePaymentProcess", Convert.ToDateTime(_closingdate), _paymentid, _stylename);

                    }
                }

                bind_StorageCharges(); bind_UnpaidDetails(); MessageBox.Show("Data Update Successfully...!");

            }
            else if (rbtInOutChg.Checked == true)
            {

                foreach (DataGridViewRow dr1 in GvAdd.Rows)
                {
                    if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                    {
                        Int32 _emtid = 0;


                        decimal _TotalCharges = decimal.Zero;
                        string _closingdate = Convert.ToString(dr1.Cells["EMTDATE"].Value.ToString());
                        string _emtinvoiceno = Convert.ToString(_txtemtinvoiceno.Text.Trim());
                        _TotalCharges = Convert.ToDecimal((dr1.Cells["TotalCharges"].Value.ToString()));
                        string _buyercode = Common.InsertBuyerCode("IN_OUT_CHARGES");
                        Int32 _paymentid = 0;
                        DataTable dt = new DataTable();

                        dt = bal.Insert_Payment_EMT("Insert_Payment_EMT", DateTime.Now, Convert.ToInt32(_emtinvoiceno), Convert.ToInt32(_txtetfno.Text.Trim()), Common.UserID, _closingdate, 1, Convert.ToInt32(_buyercode), Convert.ToInt32(Common.fcyid), rbtInOutChg.Text.Trim(), Convert.ToDecimal(_TotalCharges), _emtid);

                        _paymentid = Convert.ToInt32(dt.Rows[0][0].ToString());

                        bal.UpdateInAndOutPaymentProcessbyemtdate("UpdateInAndOutPaymentProcessbyemtdate", Convert.ToString(_closingdate), _paymentid);
                    }
                }
                bind_InAndOutCharges(); bind_UnpaidDetails(); MessageBox.Show("Data Update Successfully...!");
                pnlAdd.Visible = false;
            }

        }
        private void gvsummary_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvsummary.IsCurrentCellDirty)
            {
                gvsummary.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvPaymentVc_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        public void GetDetailsBYSelection()
        {
            pnlAdditionalChg.Visible = false;

            if (rbtStorageChg.Checked == true)
            {
                bind_StorageCharges();
            }
            else if (rbtInOutChg.Checked == true)
            {
                bind_InAndOutCharges();
            }
            else if (rbtAdditionalChg.Checked == true)
            {
                pnlAdditionalChg.Visible = true;
                txtAdditionalChg.Focus();
            }
        }

        public void bind_InAndOutCharges()
        {
            gvsummary.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            pnlMsg.Visible = true; pnlMsg.BringToFront(); pnlMsg.Show();
            this.Enabled = false;
            dt = balacc.EMTPaymentList("GetInOutChgList");

            if (dt.Rows.Count > 0)
            {
                pnlMsg.Visible = false;
                this.Enabled = true;
                gvsummary.DataSource = dt;
                Common.gridcolor2(gvsummary);
                gvsummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvsummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvsummary.Columns.Add(btn);
                btn.HeaderText = "InOutChg";
                btn.Text = "Click Me";
                btn.Name = "btnView1";
                btn.Width = 220;
                btn.UseColumnTextForButtonValue = true;
            }
        }

        private void rbtStorageChg_CheckedChanged(object sender, EventArgs e)
        {
            GetDetailsBYSelection();
        }

        private void rbtInOutChg_CheckedChanged(object sender, EventArgs e)
        {
            GetDetailsBYSelection();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            GetDetailsBYSelection();
        }

        private void txtAdditionalChg_TextChanged(object sender, EventArgs e)
        {
            txtTotalCharges.Text = Convert.ToString(Convert.ToDecimal(txtQty.Text) * Convert.ToDecimal(txtAdditionalChg.Text));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlAdd.Visible = false;
        }

        private void gvsummary_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (rbtStorageChg.Checked == true)
            {
                _txtclosingdate.Text = Convert.ToString(gvsummary["CLOSG DT", e.RowIndex].Value.ToString());

                bal_add_accountinvoice acc = new bal_add_accountinvoice();
                DataTable dt = new DataTable(); DataTable dtSum = new DataTable();

                dt = acc.GetEmtclsngstockbyclosngdate1("GetEmtclsngstockbyclosngdate", Convert.ToDateTime(_txtclosingdate.Text.Trim()));
                dtSum = acc.GETSTORAGECHARGES_SUM("GETSTORAGECHARGES_SUM", Convert.ToDateTime(_txtclosingdate.Text.Trim()));

                pnlAdd.Visible = false;

                //inandoutcharges.rpt
                if (dt.Rows.Count > 0)
                {
                    decimal _ttlcharges = decimal.Zero;
                    _ttlcharges = _ttlcharges + Convert.ToDecimal(dtSum.Rows[0]["totalcharges"].ToString());
                    //_ttlcharges = _ttlcharges + Convert.ToDecimal(dtSum.Rows[1]["totalcharges"].ToString());

                    _txttotalcharges.Text = _ttlcharges.ToString();
                    //_txtttlqty.Text = dtSum.Rows[1]["deleverymethod"].ToString();
                    _txtctn.Text = dtSum.Rows[0]["deleverymethod"].ToString();

                    pnlAdd.Visible = true;
                    GvAdd.DataSource = dt;
                    Common.gridcolor2(GvAdd);
                    GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                }


            }
            else if (rbtInOutChg.Checked == true)
            {
                _txtclosingdate.Text = Convert.ToString(gvsummary["EMTDATE", e.RowIndex].Value.ToString());

                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable(); DataTable dtSum = new DataTable();
                dt = balacc.GetEmtDetailsbyemtdate1("GetEmtDetailsbyemtdate", _txtclosingdate.Text.Trim()); GvAdd.DataSource = dt;
                dtSum = balacc.GetEmtDetailsbyemtdate1("GetEmtDetailsbyemtdate_Sum", _txtclosingdate.Text.Trim()); GvAdd.DataSource = dt;
                pnlAdd.Visible = false;

                //inandoutcharges.rpt
                if (dt.Rows.Count > 0)
                {
                    _txttotalcharges.Text = dtSum.Rows[0]["totalcharges"].ToString();
                    _txtttlqty.Text = dtSum.Rows[0]["qty"].ToString();
                    _txtctn.Text = dtSum.Rows[0]["ctn"].ToString();
                    pnlAdd.Visible = true;
                    GvAdd.DataSource = dt;
                    Common.gridcolor2(GvAdd);
                    GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                }
            }

        }

        private void GvAdd_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GvAdd_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GvAdd.IsCurrentCellDirty)
            {
                GvAdd.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnAddChg_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            string _closingdate = Convert.ToString(Convert.ToDateTime(dtpfrom.Text).ToString("dd/MMM/yyyy"));
            string _emtinvoiceno = Convert.ToString(txtemtInvoiceno.Text.Trim());
            string _buyercode = Common.InsertBuyerCode("Additional Charges");

            //Int32 _paymentid = 0;
            DataTable dt = new DataTable();

            dt = bal.Insert_Payment_EMT("Insert_Payment_EMT", DateTime.Now, Convert.ToInt32(_emtinvoiceno), Convert.ToInt32(_txtetfno.Text.Trim()), Common.UserID, _closingdate, 1, Convert.ToInt32(_buyercode), Convert.ToInt32(Common.fcyid), txtAdditionalType.Text.Trim().ToUpper(), Convert.ToDecimal(txtTotalCharges.Text.Trim()), 1);
            MessageBox.Show("Data Update Successfully...!");
            //_paymentid = Convert.ToInt32(dt.Rows[0][0].ToString());

            //bal.UpdatePaymentProcess("UpdatePaymentProcess", Convert.ToDateTime(_closingdate), _paymentid);
            bind_UnpaidDetails();
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {

            txtTotalCharges.Text = Convert.ToString(Convert.ToDecimal(txtQty.Text) * Convert.ToDecimal(txtAdditionalChg.Text));
        }

        private void gvsummary_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr1 in GvAdd.Rows)
            {
                dr1.Cells[0].Value = true;
            }
        }
    }
}

