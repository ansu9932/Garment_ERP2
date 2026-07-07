using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess.FabricPaymentProcess
{
    public partial class FabricPaymentProcess : Form
    {
        public string _RowMaterialType = string.Empty;

        public FabricPaymentProcess()
        {
            InitializeComponent();
        }

        private void pnlAdd_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblText_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void _TxtLpono_TextChanged(object sender, EventArgs e)
        {

        }

        private void FabricPaymentProcess_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            _TxtLpono.Focus();
            if (_RowMaterialType == "FABRIC")
            {
                lblRowMaterialType.Text = "FABRIC";
            }
            else
            {
                lblRowMaterialType.Text = "TRIMS";
            }

        }

        private void _TxtLpono_KeyDown(object sender, KeyEventArgs e)
        {
            _txtAmount.Text = "0";
            if (_txtPaidAmt.Text == "") { _txtPaidAmt.Text = "0"; }
            if (e.KeyCode == Keys.Enter)
            {
                checkBox1.Checked = false;
                txtAdditionalChgType.Text = "";
                _txtAdditionalAmt.Text = "0";

                if (lblRowMaterialType.Text.ToUpper() == "FABRIC")
                {
                    GetFabricPurchaseOrderbyLpono();
                    GetFabricPurchaseOrderSupplierAndTotalAmtbyLpono();
                    GetFabricPurchaseOrderPaidAmtbyLpono();
                    GetFabricPurchaseOrderPaidListbyLpono();

                    _txtAmount.Text = "0";
                    foreach (DataGridViewRow dradmin in GvAdd.Rows)
                    {
                        dradmin.Cells[0].Value = true;
                    }
                    if (_txtAmount.Text == "") { _txtAmount.Text = "0"; }
                    if (_txtPaidAmt.Text == "") { _txtPaidAmt.Text = "0"; }
                    decimal _netamt1 = decimal.Zero;
                    decimal _AMOUNT = decimal.Zero;
                    foreach (DataGridViewRow dr in GvAdd.Rows)
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {
                            if (rbtPurchaseBase.Checked == true)
                            {
                                _netamt1 = _netamt1 + Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString());
                                _AMOUNT = _AMOUNT + Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString());
                                _txtAmount.Text = Convert.ToString(_AMOUNT.ToString());
                                _txtNetAmt.Text = Convert.ToString(_netamt1.ToString());
                                _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_txtAmount.Text) - Convert.ToDecimal(_txtPaidAmt.Text));
                                // - Convert.ToDecimal(_txtPaidAmt.Text)
                            }

                            if (rbtGRVbase.Checked == true)
                            {
                                _netamt1 = _netamt1 + Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString());
                                _AMOUNT = _AMOUNT + Convert.ToDecimal(dr.Cells["INVOICE AMT"].Value.ToString());

                                _txtAmount.Text = Convert.ToString(_AMOUNT.ToString());
                                _txtNetAmt.Text = Convert.ToString(_netamt1.ToString());
                                _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_netamt1) - Convert.ToDecimal(_txtPaidAmt.Text));
                                // - Convert.ToDecimal(_txtPaidAmt.Text)
                            }

                        }
                    }

                }
                else
                {
                    GetTrimsPurchaseOrderbyLpono();
                    GetTrimsPurchaseOrderSupplierAndTotalAmtbyLpono();
                    GetTrimsPurchaseOrderPaidAmtbyLpono();
                    GetTrimsPurchaseOrderPaidListbyLpono();

                    foreach (DataGridViewRow dradmin in GvAdd.Rows)
                    {
                        dradmin.Cells[0].Value = true;
                    }

                    if (_txtPaidAmt.Text == "") { _txtPaidAmt.Text = "0"; }
                    decimal _netamt1 = decimal.Zero;
                    foreach (DataGridViewRow dr in GvAdd.Rows)
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {
                            if (rbtPurchaseBase.Checked == true)
                            {
                                _netamt1 = _netamt1 + Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString());
                                _txtNetAmt.Text = Convert.ToString(_netamt1.ToString());
                                if (Convert.ToDecimal(_txtPaidAmt.Text) > 0)
                                {
                                    _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_netamt1) - Convert.ToDecimal(_txtPaidAmt.Text));
                                }
                                else
                                {
                                    _txtAmount.Text = Convert.ToString(Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString()));
                                }
                                // - Convert.ToDecimal(_txtPaidAmt.Text)
                            }

                            if (rbtGRVbase.Checked == true)
                            {
                                _netamt1 = _netamt1 + Convert.ToDecimal(dr.Cells["INVOICE AMT"].Value.ToString());
                                _txtNetAmt.Text = Convert.ToString(_netamt1.ToString());
                                if (Convert.ToDecimal(_txtPaidAmt.Text) > 0)
                                {
                                    _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_netamt1) - Convert.ToDecimal(_txtPaidAmt.Text));
                                }
                                else
                                {
                                    _txtAmount.Text = Convert.ToString(Convert.ToDecimal(dr.Cells["INVOICE AMT"].Value.ToString()));
                                }
                                // - Convert.ToDecimal(_txtPaidAmt.Text)
                            }
                        }
                    }


                }
            }


            decimal _netamt11 = decimal.Zero;
            foreach (DataGridViewRow dr in GvAdd.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    if (rbtPurchaseBase.Checked == true)
                    {
                        _netamt11 = _netamt11 + Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString());
                        _txtNetAmt.Text = Convert.ToString(_netamt11.ToString());
                        if (Convert.ToDecimal(_txtPaidAmt.Text) > 0)
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_netamt11) - Convert.ToDecimal(_txtPaidAmt.Text));
                        }
                        else
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString()));
                        }
                        // - Convert.ToDecimal(_txtPaidAmt.Text)
                    }

                    if (rbtGRVbase.Checked == true)
                    {
                        _netamt11 = _netamt11 + Convert.ToDecimal(dr.Cells["INVOICE AMT"].Value.ToString());
                        _txtNetAmt.Text = Convert.ToString(_netamt11.ToString());
                        if (Convert.ToDecimal(_txtPaidAmt.Text) > 0)
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_netamt11) - Convert.ToDecimal(_txtPaidAmt.Text));
                        }
                        else
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(dr.Cells["INVOICE AMT"].Value.ToString()));
                        }
                        // - Convert.ToDecimal(_txtPaidAmt.Text)
                    }
                }
            }


        }
        public void GetTrimsPurchaseOrderbyLpono()
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetFabricPurchaseOrderPaidAmtbyLpono("GetTrimsPurchaseOrderbyLpono", Convert.ToInt32(_TxtLpono.Text.Trim()));
            GvAdd.DataSource = dt;
            Common.gridcolor2(GvAdd);
            GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }
        public void GetTrimsPurchaseOrderSupplierAndTotalAmtbyLpono()
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetFabricPurchaseOrderPaidAmtbyLpono("GetTrimsPurchaseOrderSupplierAndTotalAmtbyLpono", Convert.ToInt32(_TxtLpono.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                lblSupplierName.Text = dt.Rows[0]["suppliername"].ToString();
                _txtNetAmt.Text = dt.Rows[0]["TotalAmt"].ToString();
                _txtNetAmt.ReadOnly = true;

            }
        }
        public void GetTrimsPurchaseOrderPaidAmtbyLpono()
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetFabricPurchaseOrderPaidAmtbyLpono("GetTrimsPurchaseOrderPaidAmtbyLpono", Convert.ToInt32(_TxtLpono.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                _txtPaidAmt.Text = dt.Rows[0][0].ToString(); _txtPaidAmt.ReadOnly = true;
                _txtPaidAmt.ReadOnly = true;
            }
        }
        public void GetTrimsPurchaseOrderPaidListbyLpono()
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetFabricPurchaseOrderPaidAmtbyLpono("GetTRIMSPurchaseOrderPaidListbyLpono", Convert.ToInt32(_TxtLpono.Text.Trim()));
            gvPaymentVc.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                gvPaymentVc.DataSource = dt;
                Common.gridcolor2(gvPaymentVc);
                gvPaymentVc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvPaymentVc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }

            DataTable dt1 = new DataTable();
            dt = bal.GetFabricPurchaseOrderPaidAmtbyLpono("GetTRIMSsummarybylpono", Convert.ToInt32(_TxtLpono.Text.Trim()));
            dataGridView1.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor2(dataGridView1);
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
        }

        public void GetFabricPurchaseOrderSupplierAndTotalAmtbyLpono()
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetFabricPurchaseOrderPaidAmtbyLpono("GetFabricPurchaseOrderSupplierAndTotalAmtbyLpono", Convert.ToInt32(_TxtLpono.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                lblSupplierName.Text = dt.Rows[0]["suppliername"].ToString();
                _txtNetAmt.Text = dt.Rows[0]["TotalAmt"].ToString();
                _txtNetAmt.ReadOnly = true;

            }
        }
        public void GetFabricPurchaseOrderbyLpono()
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetFabricPurchaseOrderPaidAmtbyLpono("GetFabricPurchaseOrderbyLpono", Convert.ToInt32(_TxtLpono.Text.Trim()));
            GvAdd.DataSource = dt;
            Common.gridcolor2(GvAdd);
            GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


        }
        public void GetFabricPurchaseOrderPaidListbyLpono()
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetFabricPurchaseOrderPaidAmtbyLpono("GetFabricPurchaseOrderPaidListbyLpono", Convert.ToInt32(_TxtLpono.Text.Trim()));
            gvPaymentVc.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvPaymentVc.DataSource = dt;
                Common.gridcolor2(gvPaymentVc);
                gvPaymentVc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvPaymentVc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }

            DataTable dt1 = new DataTable();
            dt = bal.GetFabricPurchaseOrderPaidAmtbyLpono("Getfabricsummarybylpono", Convert.ToInt32(_TxtLpono.Text.Trim()));
            dataGridView1.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor2(dataGridView1);
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
        }

        public void GetFabricPurchaseOrderPaidAmtbyLpono()
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetFabricPurchaseOrderPaidAmtbyLpono("GetFabricPurchaseOrderPaidAmtbyLpono", Convert.ToInt32(_TxtLpono.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                _txtPaidAmt.Text = dt.Rows[0][0].ToString(); _txtPaidAmt.ReadOnly = true;
                _txtPaidAmt.ReadOnly = true;
            }
        }

        private void GvAdd_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _txtAmount.Text = "0";

            if (_txtAmount.Text == "") { _txtAmount.Text = "0"; }
            if (_txtPaidAmt.Text == "") { _txtPaidAmt.Text = "0"; }
            decimal _netamt1 = decimal.Zero;
            foreach (DataGridViewRow dr in GvAdd.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    if (rbtPurchaseBase.Checked == true)
                    {
                        _netamt1 = _netamt1 + Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString());
                        _txtNetAmt.Text = Convert.ToString(_netamt1.ToString());
                        if (Convert.ToDecimal(_txtPaidAmt.Text) > 0)
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_netamt1) - Convert.ToDecimal(_txtPaidAmt.Text));
                        }
                        else
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString()));
                        }
                        // - Convert.ToDecimal(_txtPaidAmt.Text)
                    }

                    if (rbtGRVbase.Checked == true)
                    {
                        _netamt1 = _netamt1 + Convert.ToDecimal(dr.Cells["INVOICE AMT"].Value.ToString());
                        _txtNetAmt.Text = Convert.ToString(_netamt1.ToString());
                        if (Convert.ToDecimal(_txtPaidAmt.Text) > 0)
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_netamt1) - Convert.ToDecimal(_txtPaidAmt.Text));
                        }
                        else
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(dr.Cells["INVOICE AMT"].Value.ToString()));
                        }
                        // - Convert.ToDecimal(_txtPaidAmt.Text)
                    }
                }
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnReadyToMakePayment_Click(object sender, EventArgs e)
        {
            AccountPaymentProcess.FabricPaymentProcess.GenerateFabricPaymentVoucher a = new AccountPaymentProcess.FabricPaymentProcess.GenerateFabricPaymentVoucher();
            a._Romaterial = lblRowMaterialType.Text.ToUpper();
            a.Show();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            //Insert_FabricPaymentProcess
            this.Enabled = false;
            if (lblRowMaterialType.Text.ToUpper() == "FABRIC")
            {


                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                Int32 _buyercode = 0;
                Int32 _lpoitemid = 0;

                if (Convert.ToDecimal(_txtBalAmt.Text.Trim()) < 0)
                {
                    MessageBox.Show("NOT ALLOWED...!");
                    _txtAmount.Focus();
                }
                else
                {
                    DataTable dtpaymentid = new DataTable();
                    if (rbtAdvancePayment.Checked == true)
                    {
                        _buyercode = Convert.ToInt32(Common.InsertBuyerCode("FABRIC_ROW_MATERIAL"));
                        dtpaymentid = bal.Insert_FabricPaymentProcess_Summary("Insert_FabricPaymentProcess_Summary", DateTime.Now, rbtAdvancePayment.Text.Trim().ToUpper(), Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(_txtAmount.Text.Trim()), Common.UserID, _buyercode.ToString());
                        foreach (DataGridViewRow dradmin in GvAdd.Rows)
                        {
                            if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dradmin.Cells["lpoitemid"].Value);
                                //_buyercode = Convert.ToInt32(dradmin.Cells["buyercode"].Value);

                                bal.Insert_FabricPaymentProcess("Insert_FabricPaymentProcess", DateTime.Now, Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(0), _buyercode, Common.UserID, Common.factoryid, _lpoitemid, Convert.ToInt32(dtpaymentid.Rows[0][0].ToString()));
                                bal.UpdateFabricItemIspaymentrequestedfalse("UpdateFabricItemIspaymentrequestedfalse", _lpoitemid);

                            }
                        }
                    }
                    else if (rbtBalancePayment.Checked == true)
                    {
                        _buyercode = Convert.ToInt32(Common.InsertBuyerCode("FABRIC_ROW_MATERIAL"));

                        dtpaymentid = bal.Insert_FabricPaymentProcess_Summary("Insert_FabricPaymentProcess_Summary", DateTime.Now, rbtBalancePayment.Text.Trim().ToUpper(), Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(_txtAmount.Text.Trim()), Common.UserID, _buyercode.ToString());
                        foreach (DataGridViewRow dradmin in GvAdd.Rows)
                        {
                            if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dradmin.Cells["lpoitemid"].Value);
                                //_buyercode = Convert.ToInt32(dradmin.Cells["buyercode"].Value);

                                bal.Insert_FabricPaymentProcess("Insert_FabricPaymentProcess", DateTime.Now, Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(0), _buyercode, Common.UserID, Common.factoryid, _lpoitemid, Convert.ToInt32(dtpaymentid.Rows[0][0].ToString()));
                                bal.UpdateFabricItemIspaymentrequestedfalse("UpdateFabricItemIspaymentrequestedfalse", _lpoitemid);

                            }
                        }
                    }
                    else if (rbtFullPayment.Checked == true)
                    {
                        _buyercode = Convert.ToInt32(Common.InsertBuyerCode("FABRIC_ROW_MATERIAL"));

                        dtpaymentid = bal.Insert_FabricPaymentProcess_Summary("Insert_FabricPaymentProcess_Summary", DateTime.Now, rbtFullPayment.Text.Trim(), Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(_txtAmount.Text.Trim()), Common.UserID, _buyercode.ToString());
                        foreach (DataGridViewRow dradmin in GvAdd.Rows)
                        {
                            if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dradmin.Cells["lpoitemid"].Value);
                                //_buyercode = Convert.ToInt32(dradmin.Cells["buyercode"].Value);

                                bal.Insert_FabricPaymentProcess("Insert_FabricPaymentProcess", DateTime.Now, Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(0), _buyercode, Common.UserID, Common.factoryid, _lpoitemid, Convert.ToInt32(dtpaymentid.Rows[0][0].ToString()));
                                bal.UpdateFabricItemIspaymentrequestedfalse("UpdateFabricItemIspaymentrequestedfalse", _lpoitemid);

                            }
                        }
                    }
                    if (checkBox1.Checked == true)
                    {
                        _buyercode = Convert.ToInt32(Common.InsertBuyerCode("FABRIC_ROW_MATERIAL"));

                        dtpaymentid = bal.Insert_FabricPaymentProcess_Summary("Insert_FabricPaymentProcess_Summary", DateTime.Now, txtAdditionalChgType.Text.Trim().ToUpper(), Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(_txtAdditionalAmt.Text.Trim()), Common.UserID, _buyercode.ToString());
                        //dtpaymentid = bal.Insert_FabricPaymentProcess_Summary("Insert_FabricPaymentProcess_Summary", DateTime.Now, "ADDITIONAL CHARGES", Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(0), Common.UserID);

                        foreach (DataGridViewRow dradmin in GvAdd.Rows)
                        {
                            if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dradmin.Cells["lpoitemid"].Value);
                                //_buyercode = Convert.ToInt32(dradmin.Cells["buyercode"].Value);

                                bal.Insert_FabricPaymentProcess("Insert_FabricPaymentProcess", DateTime.Now, Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(0), _buyercode, Common.UserID, Common.factoryid, _lpoitemid, Convert.ToInt32(dtpaymentid.Rows[0][0].ToString()));
                                bal.UpdateFabricItemIspaymentrequestedfalse("UpdateFabricItemIspaymentrequestedfalse", _lpoitemid);

                            }
                        }
                    }

                    DataTable dtsummary = new DataTable();
                    dtsummary = bal.GetFabricPaymentApprovalSp("GetFabricDetailsbyLponoPaymentRelated", Convert.ToInt32(_TxtLpono.Text.Trim()));
                    if (dtsummary.Rows.Count > 0)
                    {
                        if (dtsummary.Rows[0]["PAYMENTALLOWED"].ToString() == "NO")
                        {
                            bal.UpdateApprovalFabricbyAuthrizedPerson("UpdateApprovalFabricbyAuthrizedPersonREQUIRED", Convert.ToInt32(_TxtLpono.Text.Trim()), Common.Username1);
                            MessageBox.Show("DEAR " + Common.Username1 + "  SELECTED LPONO #" + _TxtLpono.Text.Trim() + " PAYMENT APPROVAL REQUIRED..");


                        }
                        if (dtsummary.Rows[0]["PAYMENTALLOWED"].ToString() == "YES")
                        {
                            bal.UpdateApprovalFabricbyAuthrizedPerson("UpdateApprovalFabricbyAuthrizedPersonNOTREQUIRED", Convert.ToInt32(_TxtLpono.Text.Trim()), Common.Username1);
                        }

                    }
                    GetFabricPurchaseOrderbyLpono();
                    GetFabricPurchaseOrderSupplierAndTotalAmtbyLpono();
                    GetFabricPurchaseOrderPaidAmtbyLpono();
                    GetFabricPurchaseOrderPaidListbyLpono();
                }
            }
            else
            {
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                Int32 _buyercode = 0;
                Int32 _lpoitemid = 0;

                if (Convert.ToDecimal(_txtBalAmt.Text.Trim()) < 0)
                {
                    MessageBox.Show("NOT ALLOWED...!");
                    _txtAmount.Focus();
                }
                else
                {

                    DataTable dtpaymentid = new DataTable();
                    if (rbtAdvancePayment.Checked == true)
                    {
                        _buyercode = Convert.ToInt32(Common.InsertBuyerCode("TRIMS_ROW_MATERIAL"));

                        dtpaymentid = bal.Insert_FabricPaymentProcess_Summary("Insert_TRIMSPaymentProcess_Summary", DateTime.Now, rbtAdvancePayment.Text.Trim().ToUpper(), Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(_txtAmount.Text.Trim()), Common.UserID, _buyercode.ToString());
                        foreach (DataGridViewRow dradmin in GvAdd.Rows)
                        {
                            if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dradmin.Cells["lpoitemid"].Value);

                                bal.Insert_FabricPaymentProcess("Insert_TRIMSPaymentProcess", DateTime.Now, Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(0), _buyercode, Common.UserID, Common.factoryid, _lpoitemid, Convert.ToInt32(dtpaymentid.Rows[0][0].ToString()));
                                //bal.UpdateFabricItemIspaymentrequestedfalse("UpdateTRIMSItemIspaymentrequestedfalse", _lpoitemid);

                            }
                        }
                    }
                    else if (rbtBalancePayment.Checked == true)
                    {
                        _buyercode = Convert.ToInt32(Common.InsertBuyerCode("TRIMS_ROW_MATERIAL"));


                        dtpaymentid = bal.Insert_FabricPaymentProcess_Summary("Insert_TRIMSPaymentProcess_Summary", DateTime.Now, rbtBalancePayment.Text.Trim().ToUpper(), Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(_txtAmount.Text.Trim()), Common.UserID, _buyercode.ToString());
                        foreach (DataGridViewRow dradmin in GvAdd.Rows)
                        {
                            if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dradmin.Cells["lpoitemid"].Value);

                                bal.Insert_FabricPaymentProcess("Insert_TRIMSPaymentProcess", DateTime.Now, Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(0), _buyercode, Common.UserID, Common.factoryid, _lpoitemid, Convert.ToInt32(dtpaymentid.Rows[0][0].ToString()));
                                //bal.UpdateFabricItemIspaymentrequestedfalse("UpdateTRIMSItemIspaymentrequestedfalse", _lpoitemid);

                            }
                        }
                    }
                    else if (rbtFullPayment.Checked == true)
                    {
                        _buyercode = Convert.ToInt32(Common.InsertBuyerCode("TRIMS_ROW_MATERIAL"));

                        dtpaymentid = bal.Insert_FabricPaymentProcess_Summary("Insert_TRIMSPaymentProcess_Summary", DateTime.Now, rbtFullPayment.Text.Trim(), Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(_txtAmount.Text.Trim()), Common.UserID, _buyercode.ToString());
                        foreach (DataGridViewRow dradmin in GvAdd.Rows)
                        {
                            if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dradmin.Cells["lpoitemid"].Value);

                                bal.Insert_FabricPaymentProcess("Insert_TRIMSPaymentProcess", DateTime.Now, Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(0), _buyercode, Common.UserID, Common.factoryid, _lpoitemid, Convert.ToInt32(dtpaymentid.Rows[0][0].ToString()));
                                //bal.UpdateFabricItemIspaymentrequestedfalse("UpdateTRIMSItemIspaymentrequestedfalse", _lpoitemid);

                            }
                        }
                    }
                    if (checkBox1.Checked == true)
                    {
                        _buyercode = Convert.ToInt32(Common.InsertBuyerCode("TRIMS_ROW_MATERIAL"));

                        dtpaymentid = bal.Insert_FabricPaymentProcess_Summary("Insert_TRIMSPaymentProcess_Summary", DateTime.Now, txtAdditionalChgType.Text.Trim().ToUpper(), Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(_txtAdditionalAmt.Text.Trim()), Common.UserID, _buyercode.ToString());
                        //dtpaymentid = bal.Insert_FabricPaymentProcess_Summary("Insert_FabricPaymentProcess_Summary", DateTime.Now, "ADDITIONAL CHARGES", Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(0), Common.UserID);
                        foreach (DataGridViewRow dradmin in GvAdd.Rows)
                        {
                            if (Convert.ToBoolean((dradmin.Cells[0].Value)) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dradmin.Cells["lpoitemid"].Value);

                                bal.Insert_FabricPaymentProcess("Insert_TRIMSPaymentProcess", DateTime.Now, Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(0), _buyercode, Common.UserID, Common.factoryid, _lpoitemid, Convert.ToInt32(dtpaymentid.Rows[0][0].ToString()));
                                //bal.UpdateFabricItemIspaymentrequestedfalse("UpdateTRIMSItemIspaymentrequestedfalse", _lpoitemid);

                            }
                        }
                    }


                    GetTrimsPurchaseOrderbyLpono();
                    GetTrimsPurchaseOrderSupplierAndTotalAmtbyLpono();
                    GetTrimsPurchaseOrderPaidAmtbyLpono();
                    GetTrimsPurchaseOrderPaidListbyLpono();
                }


            }
            this.Enabled = true;
            _txtAmount.Text = "0";
            _txtBalAmt.Text = "0";

        }

        private void GvAdd_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GvAdd.IsCurrentCellDirty)
            {
                GvAdd.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            _txtAmount.Text = "0";

            if (_txtAmount.Text == "") { _txtAmount.Text = "0"; }
            if (_txtPaidAmt.Text == "") { _txtPaidAmt.Text = "0"; }
            decimal _netamt1 = decimal.Zero;
            foreach (DataGridViewRow dr in GvAdd.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    if (rbtPurchaseBase.Checked == true)
                    {
                        _netamt1 = _netamt1 + Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString());
                        _txtNetAmt.Text = Convert.ToString(_netamt1.ToString());
                        if (Convert.ToDecimal(_txtPaidAmt.Text) > 0)
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_netamt1) - Convert.ToDecimal(_txtPaidAmt.Text));
                        }
                        else
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString()));
                        }
                        // - Convert.ToDecimal(_txtPaidAmt.Text)
                    }

                    if (rbtGRVbase.Checked == true)
                    {
                        _netamt1 = _netamt1 + Convert.ToDecimal(dr.Cells["INVOICE AMT"].Value.ToString());
                        _txtNetAmt.Text = Convert.ToString(_netamt1.ToString());
                        if (Convert.ToDecimal(_txtPaidAmt.Text) > 0)
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_netamt1) - Convert.ToDecimal(_txtPaidAmt.Text));
                        }
                        else
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(dr.Cells["INVOICE AMT"].Value.ToString()));
                        }
                        // - Convert.ToDecimal(_txtPaidAmt.Text)
                    }
                }
            }
        }

        private void _txtEntAmt_TextChanged(object sender, EventArgs e)
        {
            //if (Convert.ToDecimal(_txtEntAmt.Text) >= Convert.ToDecimal(_txtRdyToPay.Text.Trim()))
            //{
            //    MessageBox.Show("NOT ALLOWED..!");
            //    _txtEntAmt.Focus();
            //}
            //_txtRdyToPay.Text = Convert.ToString((Convert.ToDecimal(_txtLPOAmt.Text)- Convert.ToDecimal(_TxtPaidAmt.Text)));
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void _txtAmount_TextChanged(object sender, EventArgs e)
        {
            if (_txtPaidAmt.Text == "") { _txtPaidAmt.Text = "0"; }
            if (Convert.ToDecimal(_txtPaidAmt.Text) > 0)
            {
                if (_txtNetAmt.Text == "") { _txtNetAmt.Text = "0"; }
                string bal = string.Empty;
                bal = Convert.ToString(Convert.ToDecimal(_txtNetAmt.Text) - (Convert.ToDecimal(_txtAmount.Text) + Convert.ToDecimal(_txtPaidAmt.Text)));
                _txtBalAmt.Text = bal.ToString();

            }
        }

        private void btnListOfSupplier_Click(object sender, EventArgs e)
        {
            //Bind_ListOfSupplierDetails();
            if (pnlinvoicelist.Visible == true)
            {
                pnlinvoicelist.Visible = false;
            }
            else if (pnlinvoicelist.Visible == false)
            {
                pnlinvoicelist.Visible = true;
            }

        }
        public void Bind_ListOfSupplierDetails()
        {
            //bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            //DataTable dt = new DataTable();
            //DataTable dtCount = new DataTable();
            //dt = null; gvListOfSupplier.DataSource = dt;
            //dt = bal.BindListOfSupplier("BindListOfSupplier");
            //dtCount = bal.BindListOfSupplier("BindListOfSupplier_Count");
            //if (dt.Rows.Count > 0)
            //{
            //    pnlListOfSupplier.Visible = true;
            //    gvListOfSupplier.DataSource = dt;
            //    Common.gridcolor2(gvListOfSupplier);
            //    gvListOfSupplier.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //    gvListOfSupplier.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            //    _TXTTTLSUPPLIER.Text = dtCount.Rows[0][0].ToString();
            //    _TXTTOTALPURCHASEORDER.Text = dtCount.Rows[0][1].ToString();

            //}


        }

        private void gvListOfSupplier_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //Int32 _Lpono = 0;
            //_Lpono = Convert.ToInt32(gvListOfSupplier["LPONO", e.RowIndex].Value.ToString());
            //_TxtLpono.Text = _Lpono.ToString();

            //GetFabricPurchaseOrderbyLpono();
            //GetFabricPurchaseOrderSupplierAndTotalAmtbyLpono();
            //GetFabricPurchaseOrderPaidAmtbyLpono();
            //GetFabricPurchaseOrderPaidListbyLpono();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //pnlListOfSupplier.Visible = false;
        }

        private void txtpaymentpercentage_TextChanged(object sender, EventArgs e)
        {
            Discount();
        }
        public void Discount()
        {
            decimal _discount = decimal.Zero;
            decimal _finalamt = decimal.Zero;
            RS_N2W1 rs = new RS_N2W1();
            if (txtpaymentpercentage.Text != "")
            {
                _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtpaymentpercentage.Text);
                _discount = _discount / 100;
                _finalamt = _discount * Convert.ToDecimal(_txtNetAmt.Text);
                _finalamt = decimal.Round(_finalamt, 2);
                _txtAmount.Text = _finalamt.ToString();
                _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_txtNetAmt.Text) - Convert.ToDecimal(_txtAmount.Text));
            }
            txtpaymentpercentage1.Text = Convert.ToString(Convert.ToDecimal(100.00) - Convert.ToDecimal(txtpaymentpercentage.Text));
        }
        public void Discount_VALUE()
        {
            decimal _discount = decimal.Zero;
            decimal _finalamt = decimal.Zero;
            RS_N2W1 rs = new RS_N2W1();
            if (txtpaymentpercentage.Text != "")
            {
                _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtpaymentpercentage.Text);
                _discount = _discount / 100;
                _finalamt = _discount * Convert.ToDecimal(_txtNetAmt.Text);
                _finalamt = decimal.Round(_finalamt, 2);
                _txtAmount.Text = _finalamt.ToString();
                _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_txtNetAmt.Text) - Convert.ToDecimal(_txtAmount.Text));
            }
            txtpaymentpercentage1.Text = Convert.ToString(Convert.ToDecimal(100.00) - Convert.ToDecimal(txtpaymentpercentage.Text));
        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            _txtAmount.Text = "0";

            if (_txtAmount.Text == "") { _txtAmount.Text = "0"; }
            if (_txtPaidAmt.Text == "") { _txtPaidAmt.Text = "0"; }
            decimal _netamt1 = decimal.Zero;
            foreach (DataGridViewRow dr in GvAdd.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    if (rbtPurchaseBase.Checked == true)
                    {
                        _netamt1 = _netamt1 + Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString());
                        _txtNetAmt.Text = Convert.ToString(_netamt1.ToString());
                        if (Convert.ToDecimal(_txtPaidAmt.Text) > 0)
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_netamt1) - Convert.ToDecimal(_txtPaidAmt.Text));
                        }
                        else
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString()));
                        }
                        // - Convert.ToDecimal(_txtPaidAmt.Text)
                    }
                }
            }
        }

        private void rbtGRVbase_CheckedChanged(object sender, EventArgs e)
        {
            _txtAmount.Text = "0";

            if (_txtAmount.Text == "") { _txtAmount.Text = "0"; }
            if (_txtPaidAmt.Text == "") { _txtPaidAmt.Text = "0"; }
            decimal _netamt1 = decimal.Zero;
            decimal _Amount = decimal.Zero;
            foreach (DataGridViewRow dr in GvAdd.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {


                    if (rbtGRVbase.Checked == true)
                    {
                        _netamt1 = _netamt1 + Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString());
                        _txtNetAmt.Text = Convert.ToString(_netamt1.ToString());
                        if (Convert.ToDecimal(_txtPaidAmt.Text) > 0)
                        {
                            _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_netamt1) - Convert.ToDecimal(_txtPaidAmt.Text));
                        }
                        else
                        {
                            _Amount = _Amount + Convert.ToDecimal(dr.Cells["INVOICE AMT"].Value.ToString());
                            _txtAmount.Text = Convert.ToString(_Amount.ToString());
                        }
                        // - Convert.ToDecimal(_txtPaidAmt.Text)
                    }
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                _txtAdditionalAmt.ReadOnly = false;
                txtAdditionalChgType.ReadOnly = false;
            }
            else if (checkBox1.Checked == false)
            {
                _txtAdditionalAmt.ReadOnly = true;
                txtAdditionalChgType.ReadOnly = true;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvInvoiceList.Columns.Clear();
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvInvoiceList.DataSource = dt;
                dt = bal.GetTrimsInvoiceBaseListbyinvoiceno("GetTrimsInvoiceBaseListbyinvoiceno", textBox1.Text.Trim().ToUpper(), ddlsupplier1.Text.Trim().ToUpper());
                gvInvoiceList.DataSource = dt;
                Common.gridcolor2(gvInvoiceList);
                gvInvoiceList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvInvoiceList.Columns.Add(btn);
                btn.HeaderText = "ClickMe";
                btn.Text = "Click Me";
                btn.Name = "btnRdyToMakePayment";
                btn.Width = 220;
                btn.UseColumnTextForButtonValue = true;

            }
        }

        private void gvInvoiceList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvInvoiceList.Columns["btnRdyToMakePayment"].Index && e.RowIndex >= 0)
            {


                _TxtLpono.Text = Convert.ToString(gvInvoiceList["lpono", e.RowIndex].Value.ToString());
                _txtAmount.Text = "0";
                if (_txtPaidAmt.Text == "") { _txtPaidAmt.Text = "0"; }


                if (lblRowMaterialType.Text.ToUpper() == "FABRIC")
                {
                    GetFabricPurchaseOrderbyLpono();
                    GetFabricPurchaseOrderSupplierAndTotalAmtbyLpono();
                    GetFabricPurchaseOrderPaidAmtbyLpono();
                    GetFabricPurchaseOrderPaidListbyLpono();

                    _txtAmount.Text = "0";
                    foreach (DataGridViewRow dradmin in GvAdd.Rows)
                    {
                        dradmin.Cells[0].Value = true;
                    }
                    if (_txtAmount.Text == "") { _txtAmount.Text = "0"; }
                    if (_txtPaidAmt.Text == "") { _txtPaidAmt.Text = "0"; }
                    decimal _netamt1 = decimal.Zero;
                    foreach (DataGridViewRow dr in GvAdd.Rows)
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {
                            if (rbtPurchaseBase.Checked == true)
                            {
                                _netamt1 = _netamt1 + Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString());
                                _txtAmount.Text = Convert.ToString(Convert.ToDecimal(dr.Cells["Totalamt"].Value.ToString()));
                                _txtNetAmt.Text = Convert.ToString(_netamt1.ToString());
                                _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_txtAmount.Text) - Convert.ToDecimal(_txtPaidAmt.Text));
                                // - Convert.ToDecimal(_txtPaidAmt.Text)
                            }

                            if (rbtGRVbase.Checked == true)
                            {
                                _netamt1 = _netamt1 + Convert.ToDecimal(dr.Cells["INVOICE AMT"].Value.ToString());
                                _txtAmount.Text = Convert.ToString(Convert.ToDecimal(dr.Cells["INVOICE AMT"].Value.ToString()));
                                _txtNetAmt.Text = Convert.ToString(_netamt1.ToString());
                                _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_netamt1) - Convert.ToDecimal(_txtPaidAmt.Text));
                                // - Convert.ToDecimal(_txtPaidAmt.Text)
                            }

                        }
                    }

                }
                else
                {
                    GetTrimsPurchaseOrderbyLpono();
                    GetTrimsPurchaseOrderSupplierAndTotalAmtbyLpono();
                    GetTrimsPurchaseOrderPaidAmtbyLpono();
                    GetTrimsPurchaseOrderPaidListbyLpono();

                    foreach (DataGridViewRow dradmin in GvAdd.Rows)
                    {
                        dradmin.Cells[0].Value = true;
                    }

                    if (_txtPaidAmt.Text == "") { _txtPaidAmt.Text = "0"; }
                    rbtGRVbase.Checked = true;
                    txtpaymentpercentage.Text = "100";
                    decimal _netamt1 = decimal.Zero;

                    foreach (DataGridViewRow dr in GvAdd.Rows)
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {

                            if (rbtGRVbase.Checked == true)
                            {
                                _netamt1 = _netamt1 + Convert.ToDecimal(dr.Cells["INVOICE AMT"].Value.ToString());


                                if (txtpaymentpercentage.Text != "")
                                {
                                    decimal _invoiceamt = decimal.Zero;
                                    _invoiceamt = Convert.ToDecimal(gvInvoiceList["ttlamt", e.RowIndex].Value.ToString());

                                    _txtNetAmt.Text = Convert.ToString(_netamt1.ToString());

                                    _txtAmount.Text = _invoiceamt.ToString();
                                    _txtAmount.Text = Convert.ToString(Convert.ToDecimal(_invoiceamt));


                                }
                                pnlinvoicelist.Visible = false;

                                // - Convert.ToDecimal(_txtPaidAmt.Text)
                            }
                        }
                    }
                    if (Convert.ToDecimal(_txtPaidAmt.Text) > 0)
                    {
                        _txtBalAmt.Text = Convert.ToString(Convert.ToDecimal(_txtNetAmt.Text) - Convert.ToDecimal((Convert.ToDecimal(_txtAmount.Text) + Convert.ToDecimal(_txtPaidAmt.Text))));
                    }


                }
            }



        }

        private void gvInvoiceList_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvInvoiceList.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvInvoiceList.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            tlblPriceTotal.Text = "Sum: " + sumNumbers.ToString();
            tlblSelectedCellsTotal.Text = "Total Selected: " + gvInvoiceList.SelectedCells.Count.ToString();
        }

        private void gvInvoiceList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvInvoiceList_CellBorderStyleChanged(object sender, EventArgs e)
        {

        }
        private void Bind_Supplier(string _status)
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("trimssuppliernametocklist_all");

            if (dt.Rows.Count > 0)
            {
                ddlsupplier1.DataSource = dt;
                ddlsupplier1.DisplayMember = "suppliername";
                ddlsupplier1.ValueMember = "suppliername";
            }

        }
        private void chkSelectSupplier_CheckedChanged(object sender, EventArgs e)
        {
            ddlinvoicelist1.Enabled = false;
            if (chkSelectSupplier.Checked == true)
            {
                ddlinvoicelist1.Enabled = true;
                ddlsupplier1.Enabled = true;
                Bind_Supplier("ALL");
            }
            else
            {
                ddlsupplier1.Enabled = false;
                ddlinvoicelist1.Enabled = false;
            }
        }

        private void ddlsupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (chkSelectSupplier.Checked == true)
            //{
            //    DataTable dt2 = new DataTable();
            //    garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            //    BAL_booking bal = new BAL_booking();
            //    dt2 = bal.GetInvoicenobySupplierid("GetInvoicenobySupplierid",ddlsupplier.Text.Trim().ToUpper());

            //    if (dt2.Rows.Count > 0)
            //    {
            //        ddlinvoicelist.DataSource = dt2;
            //        ddlinvoicelist.DisplayMember = "invoiceno";
            //        ddlinvoicelist.ValueMember = "invoiceno";
            //    }
            //}
        }

        private void ddlinvoicelist_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlsupplier1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chkSelectSupplier.Checked == true)
            {
                DataTable dt2 = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt2 = bal.GetInvoicenobySupplierid("GetInvoicenobySupplierid", ddlsupplier1.Text.Trim().ToUpper());

                if (dt2.Rows.Count > 0)
                {
                    ddlinvoicelist1.DataSource = dt2;
                    ddlinvoicelist1.DisplayMember = "invoiceno";
                    ddlinvoicelist1.ValueMember = "invoiceno";
                }
            }
        }

        private void ddlinvoicelist1_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.Text = ddlinvoicelist1.Text.Trim();
            if (textBox1.Text != "")
            {
                gvInvoiceList.Columns.Clear();
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvInvoiceList.DataSource = dt;
                dt = bal.GetTrimsInvoiceBaseListbyinvoiceno("GetTrimsInvoiceBaseListbyinvoiceno", textBox1.Text.Trim().ToUpper(), ddlsupplier1.Text.Trim().ToUpper());
                gvInvoiceList.DataSource = dt;
                Common.gridcolor2(gvInvoiceList);
                gvInvoiceList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvInvoiceList.Columns.Add(btn);
                btn.HeaderText = "ClickMe";
                btn.Text = "Click Me";
                btn.Name = "btnRdyToMakePayment";
                btn.Width = 220;
                btn.UseColumnTextForButtonValue = true;
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            //Insert_FabricPaymentProcess
            this.Enabled = false;



            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            Int32 _buyercode = 0;
            Int32 _lpoitemid = 0;
            foreach (DataGridViewRow dradmin1 in gvInvoiceList.Rows)
            {
                Int32 _Lpono = 0;
                decimal _ttlamt = decimal.Zero;
                _Lpono = Convert.ToInt32(dradmin1.Cells["lpono"].Value);
                _ttlamt = Convert.ToDecimal(dradmin1.Cells["ttlamt"].Value);

                DataTable dtpaymentid = new DataTable();

                bal = new global::bal_add_accountinvoice();
                DataTable dtcheck = new DataTable();
                dtcheck = bal.CheckGetTrimsPurchaseOrderPaidAmtbyLpono("CheckGetTrimsPurchaseOrderPaidAmtbyLpono", _Lpono);
                if (dtcheck.Rows.Count == 0)
                {

                    DataTable dt = new DataTable();
                    dt = bal.GetFabricPurchaseOrderPaidAmtbyLpono("GetTrimsPurchaseOrderbyLpono", Convert.ToInt32(_Lpono));
                    GvAdd.DataSource = dt;
                    _buyercode = Convert.ToInt32(Common.InsertBuyerCode("TRIMS_ROW_MATERIAL"));


                    dtpaymentid = bal.Insert_FabricPaymentProcess_Summary("Insert_TRIMSPaymentProcess_Summary", DateTime.Now, rbtFullPayment.Text.Trim(), Convert.ToInt32(_Lpono), Convert.ToDecimal(_ttlamt), Common.UserID, _buyercode.ToString());
                    foreach (DataGridViewRow dradmin in GvAdd.Rows)
                    {

                        _lpoitemid = Convert.ToInt32(dradmin.Cells["lpoitemid"].Value);

                        bal.Insert_FabricPaymentProcess("Insert_TRIMSPaymentProcess", DateTime.Now, Convert.ToInt32(_Lpono), Convert.ToDecimal(0), _buyercode, Common.UserID, Common.factoryid, _lpoitemid, Convert.ToInt32(dtpaymentid.Rows[0][0].ToString()));
                        //bal.UpdateFabricItemIspaymentrequestedfalse("UpdateTRIMSItemIspaymentrequestedfalse", _lpoitemid);

                    }
                }
                else
                {
                    MessageBox.Show("ALRDY REQUESTED REGISTER LPNO NO #" + _Lpono);
                    pnlinvoicelist.Visible = true;

                }


            }

            pnlinvoicelist.Visible = false;

            this.Enabled = true;
            _txtAmount.Text = "0";
            _txtBalAmt.Text = "0";
        }

        public void PendingApprovalList()
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvPendingApprovalList.DataSource = dt;
            dt = bal.PendingFabricPurchaseOrderListApprovalList("PendingFabricPurchaseOrderListApprovalList");
            gvPendingApprovalList.DataSource = dt;
            Common.gridcolor2(gvPendingApprovalList);
            gvPendingApprovalList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvPendingApprovalList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }
        private void btnPendingApprovalList_Click(object sender, EventArgs e)
        {
            gvPendingApprovalList.DataSource = null;
            //Bind_ListOfSupplierDetails();
            if (pnlPendingApprovalList.Visible == true)
            {
                pnlPendingApprovalList.Visible = false; PendingApprovalList();
            }
            else if (pnlPendingApprovalList.Visible == false)
            {
                pnlPendingApprovalList.Visible = true; PendingApprovalList();
            }
        }
    }
}
