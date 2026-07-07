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
    public partial class GenerateFabricPaymentVoucher : Form
    {
        public string _Romaterial = string.Empty;
        public string _Suppliername = string.Empty;
        public GenerateFabricPaymentVoucher()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void BIND_BANKNAME()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.ITEMWISEAVAILABELSTOCKLIST("GETBANKDETAILS");
            if (dt.Rows.Count > 0)
            {
                ddlbank.DataSource = dt;
                ddlbank.DisplayMember = "BANKNAME";
                ddlbank.ValueMember = "BANKID";

            }
        }
        private void GetPaymentNumber()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GetPaymentNumber1("GetPaymentNumber1", Common.factoryid);
            if (dt.Rows.Count > 0)
            {
                txtPaymentCode.Text = Common.pAYMENTCODE + '-' + Convert.ToInt32(dt.Rows[0][0].ToString());
                lblPiD.Text = Convert.ToString(dt.Rows[0][0].ToString());

            }
            else
            {
                txtPaymentCode.Text = Common.pAYMENTCODE + '-' + Convert.ToInt32(1);
                lblPiD.Text = "1";
            }
            txtFactoryname.Text = Common.Factoryname;
            DataTable dtSum = new DataTable();
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            if (_Romaterial == "FABRIC")
            {
                dtSum = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDFABRICVC_sum", _Suppliername);


            }
            else
            {
                dtSum = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDTRIMSVC_sum", _Suppliername);

            }
            if (dtSum.Rows.Count > 0)
            {

                TXT_TOTALCHARGES.Text = dtSum.Rows[0][0].ToString();
                _TXTFNLAMT.Text = dtSum.Rows[0][0].ToString();
            }


        }

        private void GenerateFabricPaymentVoucher_Load(object sender, EventArgs e)
        {
            ddlTrimsSupplier.Text = _Suppliername;
            ddlcurrency.Text = "AED";
            Readytogeneratedvc();
            BIND_BANKNAME();
            pnlPayment.Visible = true;

            GVSummary.Columns.Clear();

            if (_Suppliername != "")
            {

                if (_Romaterial == "FABRIC")
                {
                    bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                    DataTable dt = new DataTable(); GvAdd.DataSource = dt;
                    dt = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDFABRICVCBYSUPPLIERNAME", ddlTrimsSupplier.Text.Trim());
                    DataTable dtSummary = new DataTable(); GVSummary.DataSource = dt;
                    dtSummary = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDFABRICVCBYSUPPLIERNAME_sUMMARY", ddlTrimsSupplier.Text.Trim());
                    //RDYTOGENERATDFABRICVCBYSUPPLIERNAME_sUMMARY
                    if (dt.Rows.Count > 0)
                    {

                        GvAdd.DataSource = dt;
                        Common.gridcolor2(GvAdd);
                        GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                        GVSummary.DataSource = dtSummary;
                        Common.gridcolor2(GVSummary);
                        GVSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GVSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                        DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                        GVSummary.Columns.Add(btn1);
                        btn1.HeaderText = "histry";
                        btn1.Text = "Click Me";
                        btn1.Name = "btnhistry";
                        btn1.UseColumnTextForButtonValue = true;


                        DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();


                        GVSummary.Columns.Add(btn11);
                        btn11.HeaderText = "ROLLBACK";
                        btn11.Text = "Click Me";
                        btn11.Name = "btnrollback";
                        btn11.UseColumnTextForButtonValue = true;


                    }
                }
                else
                {
                    bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                    DataTable dt = new DataTable(); GvAdd.DataSource = dt;
                    dt = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDTRIMSVCBYSUPPLIERNAME", ddlTrimsSupplier.Text.Trim());
                    DataTable dtSummary = new DataTable(); GVSummary.DataSource = dt;
                    dtSummary = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDTRIMSVCBYSUPPLIERNAME_Summary", ddlTrimsSupplier.Text.Trim());

                    if (dt.Rows.Count > 0)
                    {

                        GvAdd.DataSource = dt;
                        Common.gridcolor2(GvAdd);
                        GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                        GVSummary.DataSource = dtSummary;
                        Common.gridcolor2(GVSummary);
                        GVSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GVSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                        DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();



                        GVSummary.Columns.Add(btn1);
                        btn1.HeaderText = "histry";
                        btn1.Text = "Click Me";
                        btn1.Name = "btnhistry";
                        btn1.UseColumnTextForButtonValue = true;


                        DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();


                        GVSummary.Columns.Add(btn11);
                        btn11.HeaderText = "ROLLBACK";
                        btn11.Text = "Click Me";
                        btn11.Name = "btnrollback";
                        btn11.UseColumnTextForButtonValue = true;

                    }
                }
            }
            if (GvAdd.Rows.Count > 0)
            {
                pnlPayment.Visible = true;
                txtFactoryname.Text = Common.Factoryname;
                txtPaymentCode.Text = Common.pAYMENTCODE;
                GetPaymentNumber();

            }

            foreach (DataGridViewRow dr1 in GvAdd.Rows)
            {
                dr1.Cells[0].Value = true;
                txtCurrency.Text = dr1.Cells["Curr"].Value.ToString();

            }
            this.WindowState = FormWindowState.Maximized;
        }
        public void Readytogeneratedvc()
        {
            if (_Romaterial == "FABRIC")
            {

                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                DataTable dt = new DataTable(); GvAdd.DataSource = dt;
                dt = bal.RDYTOGENERATDFABRICVC_sum("RDYTOGENERATDFABRICVC");
                DataTable dtSupplier = new DataTable();
                dtSupplier = bal.RDYTOGENERATDFABRICVC_sum("RDYTOGENERATDFABRICVC_FBSUPPLIERONLY");
                if (dt.Rows.Count > 0)
                {
                    GvAdd.DataSource = dt;
                    Common.gridcolor2(GvAdd);
                    GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                }

                DataTable dt1 = new DataTable();
                dt1 = bal.RDYTOGENERATDFABRICVC_sum("RDYTOGENERATDFABRICVC1");
                dataGridView1.DataSource = dt1;
                if (dt1.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt1;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                }
            }
            else
            {
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                DataTable dt = new DataTable(); GvAdd.DataSource = dt;
                DataTable dtSupplier = new DataTable();
                dt = bal.RDYTOGENERATDFABRICVC_sum("RDYTOGENERATDTRIMSVC");
                dtSupplier = bal.RDYTOGENERATDFABRICVC_sum("RDYTOGENERATDTRIMSVC_OnlySupplier");
                if (dt.Rows.Count > 0)
                {
                    GvAdd.DataSource = dt;
                    Common.gridcolor2(GvAdd);
                    GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                }
                DataTable dt1 = new DataTable();
                dt1 = bal.RDYTOGENERATDFABRICVC_sum("RDYTOGENERATDTRIMSVC1");
                dataGridView1.DataSource = dt1;
                if (dt1.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt1;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                }
            }
        }

        private void btnClosedPayment_Click(object sender, EventArgs e)
        {
            if (txtNarration.Text != "")
            {
                if (_Romaterial == "FABRIC")
                {

                    if (Convert.ToDecimal(TXT_TOTALCHARGES.Text.Trim()) > 0)
                    {
                        bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                        string _paymenttype = string.Empty;
                        string _ChequeNo = string.Empty;
                        string _CheqDate = string.Empty;

                        if (rbtCash.Checked == true) { _paymenttype = rbtCash.Text.ToUpper(); }
                        if (rbtCheque.Checked == true) { _paymenttype = rbtCheque.Text.ToUpper(); _CheqDate = dateTimePicker1.Text.Trim(); _ChequeNo = textBox1.Text.Trim(); }
                        if (rbtTr.Checked == true) { _paymenttype = rbtTr.Text.ToUpper(); }
                        if (rbtTT.Checked == true) { _paymenttype = rbtTT.Text.ToUpper(); }

                        Int32 _Pid = 0;
                        DataTable dt = new DataTable();
                        dt = bal.InsertPaymentfABRIC("InsertPaymentfABRIC", txtPaymentCode.Text.Trim(), Common.factoryid, Convert.ToInt32(ddlbank.SelectedValue.ToString()), _paymenttype, DateTime.Now, ddlcurrency.Text.Trim(), txtNarration.Text.Trim().ToUpper(), Common.UserID, _ChequeNo, _CheqDate, Convert.ToInt32(lblPiD.Text.Trim()), _TXTCONVERSION.Text.Trim(), Convert.ToDecimal(_TXTFNLAMT.Text.Trim()));
                        _Pid = Convert.ToInt32(dt.Rows[0][0].ToString());
                        foreach (DataGridViewRow dradmin in GvAdd.Rows)
                        {
                            Int32 _Pymd = Convert.ToInt32(dradmin.Cells["ID"].Value);
                            bal.Update_PaymentUnderProcess_PettyCashe("Update_PaymentUnderProcess_FABRIC", Convert.ToInt32(_Pymd), _Pid);

                        }
                        foreach (DataGridViewRow dradmin1 in GvAdd.Rows)
                        {
                            if (Convert.ToBoolean(dradmin1.Cells[0].Value) == true)
                            {

                                Int32 _Pymd1 = Convert.ToInt32(dradmin1.Cells["PAYMENTID"].Value);
                                bal.Update_PaymentUnderProcess_PettyCashe("Update_PaymentUnderProcess_FABRIC1", Convert.ToInt32(_Pymd1), _Pid);
                            }
                        }


                        pnlPayment.Visible = true;
                        Readytogeneratedvc();
                        MessageBox.Show(_Pid + " Payment Code Generated  Successfully..!");

                        DataTable print = new DataTable();
                        DataTable print1 = new DataTable();
                        if (_Pid > 0)
                        {
                            print = bal.GetPaidListByPID1("GetFabricPaymentVoucherListbyPaymentCode", _Pid);
                            print1 = bal.GetPaidListByPID1("GetFabricPaymentCodebySummaryPaid", _Pid);
                            rptViewer rpt = new rptViewer();
                            rpt.View_Report_Paymentmode1("Payment_Fabric_Rowmaterial", "", print, "L", print1);
                            rpt.Show();

                        }
                    }
                    else
                    {
                        MessageBox.Show("PLEASE Check Total Charges ...!");
                    }
                }
                else
                {
                    if (Convert.ToDecimal(TXT_TOTALCHARGES.Text.Trim()) > 0)
                    {
                        bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                        string _paymenttype = string.Empty;
                        string _ChequeNo = string.Empty;
                        string _CheqDate = string.Empty;

                        if (rbtCash.Checked == true) { _paymenttype = rbtCash.Text.ToUpper(); }
                        if (rbtCheque.Checked == true) { _paymenttype = rbtCheque.Text.ToUpper(); _CheqDate = dateTimePicker1.Text.Trim(); _ChequeNo = textBox1.Text.Trim(); }
                        if (rbtTr.Checked == true) { _paymenttype = rbtTr.Text.ToUpper(); }
                        if (rbtTT.Checked == true) { _paymenttype = rbtTT.Text.ToUpper(); }

                        Int32 _Pid = 0;
                        DataTable dt = new DataTable();
                        dt = bal.InsertPaymentfABRIC("InsertPaymenttrims", txtPaymentCode.Text.Trim(), Common.factoryid, Convert.ToInt32(ddlbank.SelectedValue.ToString()), _paymenttype, DateTime.Now, ddlcurrency.Text.Trim(), txtNarration.Text.Trim().ToUpper(), Common.UserID, _ChequeNo, _CheqDate, Convert.ToInt32(lblPiD.Text.Trim()), _TXTCONVERSION.Text.Trim(), Convert.ToDecimal(_TXTFNLAMT.Text.Trim()));
                        _Pid = Convert.ToInt32(dt.Rows[0][0].ToString());
                        foreach (DataGridViewRow dradmin in GvAdd.Rows)
                        {
                            Int32 _Pymd = Convert.ToInt32(dradmin.Cells["ID"].Value);
                            bal.Update_PaymentUnderProcess_PettyCashe("Update_PaymentUnderProcess_FABRIC", Convert.ToInt32(_Pymd), _Pid);

                        }
                        foreach (DataGridViewRow dradmin1 in GvAdd.Rows)
                        {
                            Int32 _Pymd1 = Convert.ToInt32(dradmin1.Cells["PAYMENTID"].Value);
                            bal.Update_PaymentUnderProcess_PettyCashe("Update_PaymentUnderProcess_FABRIC1", Convert.ToInt32(_Pymd1), _Pid);

                        }


                        pnlPayment.Visible = true;
                        Readytogeneratedvc();
                        MessageBox.Show(_Pid + " Payment Code Generated  Successfully..!");


                        DataTable print = new DataTable();
                        DataTable print1 = new DataTable();

                        if (_Pid > 0)
                        {


                            print = bal.GetPaidListByPID1("GetTrimsPaymentVoucherListbyPaymentCode", _Pid);
                            print1 = bal.GetPaidListByPID1("GetTRIMSPaymentCodebySummaryPaid", _Pid);
                            rptViewer rpt = new rptViewer();
                            rpt.View_Report_Paymentmode1("Payment_Trims_Rowmaterial", "", print, "L", print1);
                            rpt.Show();


                        }

                    }
                    else
                    {
                        MessageBox.Show("PLEASE Check Total Charges ...!");
                    }

                }
                if (_Romaterial == "FABRIC")
                {

                    AccountPaymentProcess.PaymentSupplierLst a = new AccountPaymentProcess.PaymentSupplierLst();
                    a._RowMaterial = "FABRIC";
                    a.Show();

                }
                else
                {
                    AccountPaymentProcess.PaymentSupplierLst a = new AccountPaymentProcess.PaymentSupplierLst();
                    a._RowMaterial = "TRIMS";
                    a.Show();

                }
                this.Close();
            }
            else { MessageBox.Show("Please Mention Remark ....!"); }


        }
        private void GETACCOUNTNAME(int p)
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.GETACCOUNTNOBYBANKID("GETACCOUNTNOBYBANKID", p);
            if (dt.Rows.Count > 0)
            {
                txtaccountno.Text = dt.Rows[0]["ACCOUNTNO"].ToString();
                txtaddress.Text = dt.Rows[0]["bankaddress"].ToString();
                txtbankpoboxno.Text = dt.Rows[0]["bankpoboxno"].ToString();

            }
        }

        private void ddlbank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbank.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GETACCOUNTNAME(Convert.ToInt32(ddlbank.SelectedValue.ToString()));
            }
        }

        private void ddlcurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            _TXTFNLAMT.Text = Convert.ToString(Convert.ToDecimal(TXT_TOTALCHARGES.Text) * Convert.ToDecimal(_TXTCONVERSION.Text));
            _TXTFNLAMT.ReadOnly = true;
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr1 in GvAdd.Rows)
            {
                dr1.Cells[0].Value = true;
                txtCurrency.Text = dr1.Cells["Curr"].Value.ToString();

            }
        }

        private void ddlTrimsSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            //bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            //DataTable dt = new DataTable(); GvAdd.DataSource = dt;
            //dt = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDFABRICVCBYSUPPLIERNAME", ddlTrimsSupplier.Text.Trim());
            //if (dt.Rows.Count > 0)
            //{

            //    GvAdd.DataSource = dt;
            //    Common.gridcolor2(GvAdd);
            //    GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //    GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            //}


        }

        private void GvAdd_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_Romaterial == "FABRIC")
            {

                AccountPaymentProcess.PaymentSupplierLst a = new AccountPaymentProcess.PaymentSupplierLst();
                a._RowMaterial = "FABRIC";
                a.Show();

            }
            else
            {
                AccountPaymentProcess.PaymentSupplierLst a = new AccountPaymentProcess.PaymentSupplierLst();
                a._RowMaterial = "TRIMS";
                a.Show();

            }
            this.Close();
        }

        private void GvAdd_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GvAdd.IsCurrentCellDirty)
            {
                GvAdd.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void GvAdd_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void btnclosedpanel_Click(object sender, EventArgs e)
        {
            pnlhistry.Visible = false;
            gvhistrylpono.DataSource = null;
        }

        private void GVSummary_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVSummary.Columns["btnhistry"].Index && e.RowIndex >= 0)
            {
                string _lpono = Convert.ToString(GVSummary["lpono", e.RowIndex].Value.ToString());
                DataTable dthistry = new DataTable(); dthistry = null;
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                dthistry = balmaster.getlpohistry("getlpohistrybylpono", _lpono);
                if (dthistry.Rows.Count > 0)
                {
                    pnlhistry.Visible = true;
                    gvhistrylpono.DataSource = dthistry;
                    Common.gridcolor2(gvhistrylpono);
                    gvhistrylpono.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    gvhistrylpono.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }

            }

            if (e.ColumnIndex == GVSummary.Columns["btnrollback"].Index && e.RowIndex >= 0)
            {
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                Int32 _paymentid = Convert.ToInt32(GVSummary["paymentid", e.RowIndex].Value.ToString());
                if(_paymentid> 0)
                {
                    bal.UpdatePaymentconfirmation("UpdatePaymentconfirmation_false", _paymentid);

                }
            }



            ddlTrimsSupplier.Text = _Suppliername;
            ddlcurrency.Text = "AED";
            Readytogeneratedvc();
            BIND_BANKNAME();
            pnlPayment.Visible = true;

            GVSummary.Columns.Clear();

            if (_Suppliername != "")
            {

                if (_Romaterial == "FABRIC")
                {
                    bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                    DataTable dt = new DataTable(); GvAdd.DataSource = dt;
                    dt = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDFABRICVCBYSUPPLIERNAME", ddlTrimsSupplier.Text.Trim());
                    DataTable dtSummary = new DataTable(); GVSummary.DataSource = dt;
                    dtSummary = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDFABRICVCBYSUPPLIERNAME_sUMMARY", ddlTrimsSupplier.Text.Trim());
                    //RDYTOGENERATDFABRICVCBYSUPPLIERNAME_sUMMARY
                    if (dt.Rows.Count > 0)
                    {

                        GvAdd.DataSource = dt;
                        Common.gridcolor2(GvAdd);
                        GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                        GVSummary.DataSource = dtSummary;
                        Common.gridcolor2(GVSummary);
                        GVSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GVSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                        DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                        GVSummary.Columns.Add(btn1);
                        btn1.HeaderText = "histry";
                        btn1.Text = "Click Me";
                        btn1.Name = "btnhistry";
                        btn1.UseColumnTextForButtonValue = true;


                        DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();


                        GVSummary.Columns.Add(btn11);
                        btn11.HeaderText = "ROLLBACK";
                        btn11.Text = "Click Me";
                        btn11.Name = "btnrollback";
                        btn11.UseColumnTextForButtonValue = true;


                    }
                }
                else
                {
                    bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                    DataTable dt = new DataTable(); GvAdd.DataSource = dt;
                    dt = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDTRIMSVCBYSUPPLIERNAME", ddlTrimsSupplier.Text.Trim());
                    DataTable dtSummary = new DataTable(); GVSummary.DataSource = dt;
                    dtSummary = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDTRIMSVCBYSUPPLIERNAME_Summary", ddlTrimsSupplier.Text.Trim());

                    if (dt.Rows.Count > 0)
                    {

                        GvAdd.DataSource = dt;
                        Common.gridcolor2(GvAdd);
                        GvAdd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvAdd.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                        GVSummary.DataSource = dtSummary;
                        Common.gridcolor2(GVSummary);
                        GVSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GVSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                        DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();



                        GVSummary.Columns.Add(btn1);
                        btn1.HeaderText = "histry";
                        btn1.Text = "Click Me";
                        btn1.Name = "btnhistry";
                        btn1.UseColumnTextForButtonValue = true;


                        DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();


                        GVSummary.Columns.Add(btn11);
                        btn11.HeaderText = "ROLLBACK";
                        btn11.Text = "Click Me";
                        btn11.Name = "btnrollback";
                        btn11.UseColumnTextForButtonValue = true;

                    }
                }
            }
            if (GvAdd.Rows.Count > 0)
            {
                pnlPayment.Visible = true;
                txtFactoryname.Text = Common.Factoryname;
                txtPaymentCode.Text = Common.pAYMENTCODE;
                GetPaymentNumber();

            }

            foreach (DataGridViewRow dr1 in GvAdd.Rows)
            {
                dr1.Cells[0].Value = true;
                txtCurrency.Text = dr1.Cells["Curr"].Value.ToString();

            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dt = new DataTable();
            if (_Romaterial == "FABRIC")
            {
                dt = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("getpaymenthistrybysupplierbase_fb", ddlTrimsSupplier.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    pnlhistry.Visible = true;
                    gvhistrylpono.DataSource = dt;
                    Common.gridcolor2(gvhistrylpono);
                    gvhistrylpono.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    gvhistrylpono.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
            }
            else
            {
                dt = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("getpaymenthistrybysupplierbase_tm", ddlTrimsSupplier.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    pnlhistry.Visible = true;
                    gvhistrylpono.DataSource = dt;
                    Common.gridcolor2(gvhistrylpono);
                    gvhistrylpono.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    gvhistrylpono.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
            }
        }
    }
}
