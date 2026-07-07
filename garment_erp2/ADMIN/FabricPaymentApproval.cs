using garment_erp2.App_Code;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class FabricPaymentApproval : Form
    {
        public FabricPaymentApproval()
        {
            InitializeComponent();
        }

        private void VIEWCOMMENTLIST(int p)
        {
            DataTable dt = new DataTable();
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();

            dt = bal.GetFabricPaymentApprovalSp("Getcommentpaymenthistrybylpono", Convert.ToInt32(_TxtLpono.Text.Trim()));

            //erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            List<string> ls = new List<string>();
            txtcomment.Text = "";
            if (dt.Rows.Count > 0)
                for (int j = 0; j < dt.Rows.Count; j++)
                {

                    _commentlist = "**************************************\n";
                    _commentlist += dt.Rows[j]["commentlist"].ToString();
                    _commentlist += "\n*********************";
                    ls.Add(_commentlist);
                }
            for (int j1 = 0; j1 < ls.Count(); j1++)
            {
                txtcomment.Text += ls[j1].ToString();


            }

        }
        private void _TxtLpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvFabricPurchaseOrder.Columns.Clear();
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                DataTable dtfabricpurchaseorder = new DataTable();
                DataTable dtsummary = new DataTable();
                DataTable dtpaymentrequest = new DataTable();
                dtsummary = bal.GetFabricPaymentApprovalSp("GetFabricDetailsbyLponoPaymentRelated", Convert.ToInt32(_TxtLpono.Text.Trim()));

                dtpaymentrequest = bal.GetFabricPaymentApprovalSp("GetFabricDetailsbyLponoPaymentRequested", Convert.ToInt32(_TxtLpono.Text.Trim()));
                dtfabricpurchaseorder = bal.GetFabricPaymentApprovalSp("GetFabricDetailsbyLponoPurchaseOrder", Convert.ToInt32(_TxtLpono.Text.Trim()));

                VIEWCOMMENTLIST(Convert.ToInt32(_TxtLpono.Text.Trim()));
                lblSupplierName.Text = dtfabricpurchaseorder.Rows[0]["suppliername"].ToString();
                gvFabricPurchaseOrder.DataSource = dtfabricpurchaseorder;
                gvPaymentSummary.DataSource = dtpaymentrequest;
                Common.gridcolor2(gvFabricPurchaseOrder);
                Common.gridcolor2(gvPaymentSummary);



                gvFabricPurchaseOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvFabricPurchaseOrder.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                gvPaymentSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvPaymentSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvFabricPurchaseOrder.Columns.Add(btn);
                btn.HeaderText = "Action";
                btn.Text = "Action";
                btn.Name = "btnAction";
                btn.Width = 120;
                btn.UseColumnTextForButtonValue = true;

            }
        }
        private void histryofcomments_APPROVED(int _lpono)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = txtcomment1.Text.Trim().ToUpper();

            string _header = "";
            string _status = "";
            string _placeby = "";
            _header = "DATE TIME :" + DateTime.Now + "\n";
            _placeby = "USERNAME : " + Common.Username1;

            _commentlist = _header + "\n" + _placeby + "\n" + txtcomment1.Text.Trim().ToUpper() + "\n\n";

            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            bal.InsertPaymentApprovalCommentHistry_fABRIC("Insert_PaymentHistryCommnet_FABRIC", Convert.ToInt32(_TxtLpono.Text.Trim()), Common.Username1, _commentlist.Trim().ToUpper());



        }
        private void btnApproval_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            bal.UpdateApprovalFabricbyAuthrizedPerson1("UpdateApprovalFabricbyAuthrizedPerson", Convert.ToInt32(_TxtLpono.Text.Trim()), Common.Username1, txtcomment1.Text.Trim().ToUpper());
            histryofcomments_APPROVED(Convert.ToInt32(_TxtLpono.Text.Trim()));
            MessageBox.Show("SELECTED LPONO #" + _TxtLpono.Text.Trim() + " PAYMENT APPROVAL SUCCESSFULLY..");
            gvFabricPurchaseOrder.DataSource = null;
            gvPaymentSummary.DataSource = null;
            _TxtLpono.Text = "";
            _TxtLpono.Focus();
            lblSupplierName.Text = "-";
            txtcomment1.Text = "";
            txtcomment.Text = "";

        }

        private void FabricPaymentApproval_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            _TxtLpono.Focus();
        }

        private void gvPaymentSummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvFabricPurchaseOrder_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvFabricPurchaseOrder.Rows[e.RowIndex];

            if (Convert.ToDecimal(tblrow.Cells["Ex/Sh"].Value) > 0)
            {
                tblrow.Cells["Ex/Sh"].Style.BackColor = Color.Bisque;

            }

            if (Convert.ToDecimal(tblrow.Cells["(%) Increase"].Value) > 0)

            {
                tblrow.Cells["(%) Increase"].Style.BackColor = Color.Bisque;

            }
            if (Convert.ToDecimal(tblrow.Cells["Excess_Amt"].Value) > 0)

            {
                tblrow.Cells["Excess_Amt"].Style.BackColor = Color.Bisque;

            }
        }

        private void gvFabricPurchaseOrder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvFabricPurchaseOrder.Columns["btnAction"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _lpoitemid = 0;
                _lpoitemid = Convert.ToInt32(gvFabricPurchaseOrder["lpoitemid", e.RowIndex].Value.ToString());
                _txtexcessAmt.Text = Convert.ToString(gvFabricPurchaseOrder["Excess_Amt", e.RowIndex].Value.ToString());
                _txtUnitPrice.Text = Convert.ToString(gvFabricPurchaseOrder["Unit Price", e.RowIndex].Value.ToString());
                _txtUnitPrice.ReadOnly = true;
                _txtLessQty.Text = "0";
                _txtLessAmt.Text = "0";
                //Unit Price
                if (Convert.ToDecimal(_txtexcessAmt.Text) > 0)
                {
                    if (rbtNoAction.Checked == true)
                    {
                        lbllpoitemid.Text = _lpoitemid.ToString();
                        lblActionName.Text = "You Have Selected " + rbtNoAction.Text.ToUpper() + "";
                        pnlAction.Visible = false;
                        lbltypename.Text = rbtNoAction.Text.ToUpper();
                        _txtLessAmt.Text = "0";
                        _txtValue.Text = "0";
                        _txtexcessAmt.Text = "0";
                    }
                    if (rbtdiscountwithPer.Checked == true)
                    {
                        lbllpoitemid.Text = _lpoitemid.ToString();
                        lblActionName.Text = "You Have Selected " + rbtdiscountwithPer.Text.ToUpper() + "";

                        pnlAction.Visible = true;
                        lbltypename.Text = rbtdiscountwithPer.Text.ToUpper();

                        _txtLessAmt.Text = "0";
                        _txtValue.Text = "0";
                        _txtexcessAmt.Text = "0";
                        _txtexcessAmt.Text = Convert.ToString(gvFabricPurchaseOrder["EX/SH", e.RowIndex].Value.ToString());

                    }
                    if (rbtLessValue.Checked == true)
                    {
                        lbllpoitemid.Text = _lpoitemid.ToString();
                        lblActionName.Text = "You Have Selected " + rbtLessValue.Text.ToUpper() + "";
                        pnlAction.Visible = true;
                        lbltypename.Text = rbtLessValue.Text.ToUpper();
                        _txtLessAmt.Text = "0";
                        _txtValue.Text = "0";
                        _txtexcessAmt.Text = "0";
                        _txtexcessAmt.Text = Convert.ToString(gvFabricPurchaseOrder["EX/SH", e.RowIndex].Value.ToString());
                    }
                }
                else
                {
                    MessageBox.Show("NOT ALLOWED PLEASE CHECK EXCESS AMT ");
                }
            }
        }

        private void rbtdiscountwithPer_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            Int32 _buyercode = 0;
            Int32 _lpoitemid = 0;
            DataTable dtpaymentid = new DataTable();

            _buyercode = Convert.ToInt32(Common.InsertBuyerCode("FABRIC_ROW_MATERIAL"));
            string _Actionname = string.Empty;
            _lpoitemid = Convert.ToInt32(lbllpoitemid.Text.Trim());

            if (rbtdiscountwithPer.Checked == true)
            {
                _Actionname = rbtdiscountwithPer.Text.ToUpper() + _txtValue.Text + " %";
                dtpaymentid = bal.Insert_FabricPaymentProcess_Summary_Action("Insert_FabricPaymentProcess_Summary_Action", DateTime.Now, _Actionname.ToUpper(), Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(_txtLessAmt.Text.Trim()), Common.UserID, _buyercode.ToString(), Convert.ToDecimal(_txtValue.Text.Trim()), rbtdiscountwithPer.Text.Trim());
            }

            if (rbtLessValue.Checked == true)
            {
                _Actionname = rbtLessValue.Text.ToUpper() + _txtValue.Text + " %";
                dtpaymentid = bal.Insert_FabricPaymentProcess_Summary_Action("Insert_FabricPaymentProcess_Summary_Action", DateTime.Now, _Actionname.ToUpper(), Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(_txtLessAmt.Text.Trim()), Common.UserID, _buyercode.ToString(), Convert.ToDecimal(_txtValue.Text.Trim()), rbtLessValue.Text.Trim());
            }


            bal.Insert_FabricPaymentProcess("Insert_FabricPaymentProcess", DateTime.Now, Convert.ToInt32(_TxtLpono.Text.Trim()), Convert.ToDecimal(0), _buyercode, Common.UserID, Common.factoryid, _lpoitemid, Convert.ToInt32(dtpaymentid.Rows[0][0].ToString()));
            bal.UpdateFabricItemIspaymentrequestedfalse("UpdateFabricItemIspaymentrequestedfalse", _lpoitemid);

            pnlAction.Visible = false;

            gvFabricPurchaseOrder.Columns.Clear();
            bal = new global::bal_add_accountinvoice();
            DataTable dtfabricpurchaseorder = new DataTable();
            DataTable dtsummary = new DataTable();
            DataTable dtpaymentrequest = new DataTable();
            dtsummary = bal.GetFabricPaymentApprovalSp("GetFabricDetailsbyLponoPaymentRelated", Convert.ToInt32(_TxtLpono.Text.Trim()));

            dtpaymentrequest = bal.GetFabricPaymentApprovalSp("GetFabricDetailsbyLponoPaymentRequested", Convert.ToInt32(_TxtLpono.Text.Trim()));
            dtfabricpurchaseorder = bal.GetFabricPaymentApprovalSp("GetFabricDetailsbyLponoPurchaseOrder", Convert.ToInt32(_TxtLpono.Text.Trim()));

            VIEWCOMMENTLIST(Convert.ToInt32(_TxtLpono.Text.Trim()));
            lblSupplierName.Text = dtfabricpurchaseorder.Rows[0]["suppliername"].ToString();
            gvFabricPurchaseOrder.DataSource = dtfabricpurchaseorder;
            gvPaymentSummary.DataSource = dtpaymentrequest;
            Common.gridcolor2(gvFabricPurchaseOrder);
            Common.gridcolor2(gvPaymentSummary);



            gvFabricPurchaseOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvFabricPurchaseOrder.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            gvPaymentSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvPaymentSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvFabricPurchaseOrder.Columns.Add(btn);
            btn.HeaderText = "Action";
            btn.Text = "Action";
            btn.Name = "btnAction";
            btn.Width = 120;
            btn.UseColumnTextForButtonValue = true;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlAction.Visible = false;
        }
        public void Calculation_ExessAmt()
        {
            if (_txtValue.Text == "") { _txtValue.Text = "0"; }
            if (_txtValue.Text != "0")
            {
                if (rbtLessValue.Checked == true)
                {
                    _txtLessQty.Text = Convert.ToString(Convert.ToDecimal(_txtexcessAmt.Text.Trim()) - Convert.ToDecimal(_txtValue.Text.Trim()));
                    _txtLessQty.ReadOnly = true;
                    decimal _ttlamt = decimal.Zero;
                    _ttlamt = Convert.ToDecimal(_txtLessQty.Text.Trim()) * Convert.ToDecimal(_txtUnitPrice.Text.Trim());
                    _txtLessAmt.Text = _ttlamt.ToString();
                    _txtLessAmt.ReadOnly = true;


                }
                if (rbtdiscountwithPer.Checked == true)
                {

                    decimal _othercharges = decimal.Zero;
                    decimal _AdditionChgAmt = decimal.Zero;

                    _othercharges = Convert.ToDecimal(100.00) - Convert.ToDecimal(_txtValue.Text);
                    _othercharges = _othercharges / 100;
                    _AdditionChgAmt = _othercharges * Convert.ToDecimal(_txtexcessAmt.Text.Trim());
                    _AdditionChgAmt = Convert.ToDecimal(_txtValue.Text) * Convert.ToDecimal(_txtexcessAmt.Text.Trim());
                    _AdditionChgAmt = _AdditionChgAmt / 100;
                    _AdditionChgAmt = decimal.Round(_AdditionChgAmt, 2);
                    _txtLessQty.Text = _AdditionChgAmt.ToString();
                    _txtLessQty.ReadOnly = true;

                    decimal _ttlamt = decimal.Zero;
                    _ttlamt = Convert.ToDecimal(_txtLessQty.Text.Trim()) * Convert.ToDecimal(_txtUnitPrice.Text.Trim());
                    _txtLessAmt.Text = _ttlamt.ToString();
                    _txtLessAmt.ReadOnly = true;


                    if (Convert.ToDecimal(_txtLessAmt.Text) > Convert.ToDecimal(_txtexcessAmt.Text))
                    {
                        _txtLessQty.BackColor = Color.Bisque;
                    }
                }
            }
        }
        private void _txtValue_TextChanged(object sender, EventArgs e)
        {
            Calculation_ExessAmt();
        }

        private void pnlAction_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
