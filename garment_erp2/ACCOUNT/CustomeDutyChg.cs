using garment_erp2.App_Code;
using garment_erp2.App_Code.BAL;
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
    public partial class CustomeDutyChg : Form
    {
        public CustomeDutyChg()
        {
            InitializeComponent();
        }
        private void BindCategoryname()
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetGoodsImportPlanning("BindCDRCategoryname");
            if (dt.Rows.Count > 0)
            {
                ddlDutyChg.DataSource = dt;
                ddlDutyChg.DisplayMember = "billofentrycategoryname";
                ddlDutyChg.ValueMember = "billofentrycategoryid";

            }
        }

        private void GetAgentNameWiseChargesList1(Int32 _AgentID)
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetAgentNameWiseChargesList("GetAgentNameWiseChargesList", _AgentID);
            if (dt.Rows.Count > 0)
            {
                gvAgentChg.DataSource = dt;
                Common.gridcolor2(gvAgentChg);


            }
        }
        private void GetAgentNameWiseChargesList(Int32 _AgentID)
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetAgentNameWiseChargesList("GetAgentNameWiseChargesList", _AgentID);
            if (dt.Rows.Count > 0)
            {
                gvAgentFees.DataSource = dt;
                Common.gridcolor2(gvAgentFees);


            }
        }

        private void BindAgentNameList()
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetGoodsImportPlanning("GetAgentNameList");
            if (dt.Rows.Count > 0)
            {
                ddlAgent.DataSource = dt;
                ddlAgent.DisplayMember = "AgentName";
                ddlAgent.ValueMember = "AgentID";

                ddlAgent1.DataSource = dt;
                ddlAgent1.DisplayMember = "AgentName";
                ddlAgent1.ValueMember = "AgentID";


                gvAgentProfile.DataSource = dt;
                Common.gridcolor2(gvAgentProfile);

                if (ddlAgent.SelectedValue != null && ddlAgent.SelectedValue.ToString() != "System.Data.DataRowView")
                {
                    GetAgentNameWiseChargesList(Convert.ToInt32(ddlAgent.SelectedValue.ToString()));
                }

            }
        }

        private void CustomeDutyChg_Load(object sender, EventArgs e)
        {
            BindCategoryname();
            GetCustomeDutyCHGListZero(); BindAgentNameList();
        }

        private void txtPercentage_TextChanged(object sender, EventArgs e)
        {
            decimal _discount = decimal.Zero;
            decimal _finalamt = decimal.Zero;
            RS_N2W1 rs = new RS_N2W1();
            if (txtnetAmt_Cus.Text == "") { txtnetAmt_Cus.Text = "0"; }
            if (txtPercentage.Text != "")
            {
                _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtPercentage.Text);
                _discount = _discount / 100;
                _finalamt = _discount * Convert.ToDecimal(txtnetAmt_Cus.Text);
                _finalamt = decimal.Round(_finalamt, 2);
                txtNetAmt.Text = _finalamt.ToString();
                Txtttlchg.Text = Convert.ToString(Convert.ToDecimal(txtnetAmt_Cus.Text) - Convert.ToDecimal(txtNetAmt.Text));
                RS_N2W1 RS = new global::RS_N2W1();
                txtAmtInword.Text = RS.changeCurrencyToWords_pound(Convert.ToDouble(txtNetAmt.Text));
            }
        }

        public bool Validation()
        {
            bool Flage = true;
            if (txtCustomeInvoice.Text == "")
            {
                MessageBox.Show("PLEASE ENTER CUSTOME INVOICE NO ..!");
                txtCustomeInvoice.Focus(); Flage = false;
            }
            return Flage;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            if (Validation().Equals(true))
            {
                if (rbtcustomeinvoice.Checked == true)
                {
                    DataTable dt = new DataTable();
                    dt = bal.GetCustomeDutyCHGListbycLOSEDid("CheckDutyChargesPaidOrNobyInv", Convert.ToInt32(txtCustomeInvoice.Text.Trim()));
                    if (dt.Rows.Count <= 0)
                    {
                        string _buyercode = Common.InsertBuyerCode("Custome_Duty_Charges");

                        CustomeInvoiceDutyPayCharge a1 = new App_Code.CustomeInvoiceDutyPayCharge()
                        {
                            Percentage = Convert.ToDecimal(txtPercentage.Text.Trim()),
                            CustomeInvoiceNo = Convert.ToInt32(txtCustomeInvoice.Text.Trim()),
                            CategoryID = Convert.ToInt32(ddlDutyChg.SelectedValue.ToString()),
                            EntryDatetime = DateTime.Now,
                            IsActive = true,
                            Regid = Common.UserID,
                            TotalCharges = Convert.ToDecimal(Txtttlchg.Text.Trim()),
                            AmountInword = txtAmtInword.Text.Trim().ToUpper(),
                            NetAmount = Convert.ToDecimal(txtnetAmt_Cus.Text.Trim()),
                            ClosedID = 0,
                            IsForwarderInvRxd = false,
                            BuyerCode = _buyercode,
                            fcyid = Common.factoryid,
                            PaymentStatus = "UNPAID",
                            pid = 0,
                            IsCustomeDutyChg = false,
                            Ascid = 1,

                        };
                        context.CustomeInvoiceDutyPayCharges.InsertOnSubmit(a1);
                        context.SubmitChanges();
                        //bind grid
                        GetCustomeDutyCHGListZero();
                        clear();
                    }
                    else { MessageBox.Show("SELECTED  " + txtCustomeInvoice.Text.Trim() + " ALREADY PAID CHARGES.,Please Search And Check Invoice...."); txtCustomeInvoice.Focus(); }
                }
                else if (rbtinvoiceno.Checked == true)
                {
                    DataTable dt = new DataTable();
                    dt = bal.GetCustomeDutyCHGListbycLOSEDid("CheckDutyChargesPaidOrNobyInv", Convert.ToInt32(txtCustomeInvoice.Text.Trim()));
                    if (dt.Rows.Count <= 0)
                    {
                        string _buyercode = Common.InsertBuyerCode("Custome_Duty_Charges");

                        CustomeInvoiceDutyPayCharge a1 = new App_Code.CustomeInvoiceDutyPayCharge()
                        {
                            Percentage = Convert.ToInt32(txtPercentage.Text.Trim()),
                            CustomeInvoiceNo = Convert.ToInt32(txtCustomeInvoice.Text.Trim()),
                            CategoryID = Convert.ToInt32(ddlDutyChg.SelectedValue.ToString()),
                            EntryDatetime = DateTime.Now,
                            IsActive = true,
                            Regid = Common.UserID,
                            TotalCharges = Convert.ToDecimal(Txtttlchg.Text.Trim()),
                            AmountInword = txtAmtInword.Text.Trim().ToUpper(),
                            NetAmount = Convert.ToDecimal(txtnetAmt_Cus.Text.Trim()),
                            ClosedID = 0,
                            IsForwarderInvRxd = false,
                            BuyerCode = _buyercode,
                            fcyid = Common.factoryid,
                            PaymentStatus = "UNPAID",
                            pid = 0,
                            IsCustomeDutyChg = false,
                            Ascid = 1,

                        };
                        context.CustomeInvoiceDutyPayCharges.InsertOnSubmit(a1);
                        context.SubmitChanges();
                        //bind grid
                        GetCustomeDutyCHGListZero();
                        clear();
                    }
                    else { MessageBox.Show("SELECTED  " + txtCustomeInvoice.Text.Trim() + " ALREADY PAID CHARGES.,Please Search And Check Invoice...."); txtCustomeInvoice.Focus(); }
                }
            }
        }
        public void clear()
        {
            txtCustomeInvoice.Text = "";
            txtnetAmt_Cus.Text = "";
            txtPercentage.Text = "";
            txtAmtInword.Text = "";
            Txtttlchg.Text = "";
        }
        private void GetCustomeDutyCHGListZero()
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.GetCustomeDutyCHGListZero("GetCustomeDutyCHGListZero");
            gvView.DataSource = dt;
            Common.gridcolor2(gvView);
            gvView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            gvView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

        }
        private string Getcurrencyinvoicebase()
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.Getcurrencyinvoicebase("Getcurrencyinvoicebase", Convert.ToInt32(txtCustomeInvoice.Text.Trim()));
            string _currencyname = string.Empty;
            _currencyname = dt.Rows[0]["currencyname"].ToString();
            return _currencyname;
        }

        private void txtCustomeInvoice_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);

        }

        private void txtCustomeInvoice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (rbtcustomeinvoice.Checked == true)
                {
                    App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
                    var getall = (from x in context.customeinvoicegenerateds
                                  where x.customeinvoiceno == Convert.ToInt32(txtCustomeInvoice.Text.Trim())
                                  select x).ToList();
                    if (getall.Count() > 0)
                    {
                        txtnetAmt_Cus.Text = getall[0].totalamt.Value.ToString();
                        decimal _discount = decimal.Zero;
                        decimal _finalamt = decimal.Zero;
                        RS_N2W1 rs = new RS_N2W1();
                        if (txtPercentage.Text != "")
                        {
                            _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtPercentage.Text);
                            _discount = _discount / 100;
                            _finalamt = _discount * Convert.ToDecimal(txtnetAmt_Cus.Text);
                            _finalamt = decimal.Round(_finalamt, 2);
                            txtNetAmt.Text = _finalamt.ToString();
                            Txtttlchg.Text = Convert.ToString(Convert.ToDecimal(txtnetAmt_Cus.Text) - Convert.ToDecimal(txtNetAmt.Text));
                            RS_N2W1 RS = new global::RS_N2W1();
                            txtAmtInword.Text = RS.changeCurrencyToWords_pound(Convert.ToDouble(txtNetAmt.Text));
                        }

                    }
                    else { MessageBox.Show("Details Not Found ....! "); }
                }
                else if (rbtinvoiceno.Checked == true)
                {
                    App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
                    var getall = (from x in context.accountinvoicegenerateds
                                  where x.invoiceno == Convert.ToInt32(txtCustomeInvoice.Text.Trim())
                                  select x).ToList();
                    if (getall.Count() > 0)
                    {
                        txtnetAmt_Cus.Text = getall[0].finaltotalamt.Value.ToString();
                        txtNetAmt.Text = getall[0].finaltotalamt.Value.ToString();
                        textBox1.Text = Getcurrencyinvoicebase().ToUpper();
                        RS_N2W1 RS = new global::RS_N2W1();
                        if (textBox1.Text.ToUpper() == "USD") { txtAmtInword.Text = RS.changeCurrencyToWords_USD(Convert.ToDouble(Txtttlchg.Text)); }
                        if (textBox1.Text.ToUpper() == "GBP") { txtAmtInword.Text = RS.changeCurrencyToWords_pound(Convert.ToDouble(Txtttlchg.Text)); }
                        if (textBox1.Text.ToUpper() == "AED") { txtAmtInword.Text = RS.changeCurrencyToWords(Convert.ToDouble(Txtttlchg.Text)); }
                        if (textBox1.Text.ToUpper() == "INR") { txtAmtInword.Text = RS.changeCurrencyToWords_INR(Convert.ToDouble(Txtttlchg.Text)); }



                    }
                    else
                    {
                        MessageBox.Show("Details Not Found ....! ");
                    }

                }


            }

        }
        private void btnClosed_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            Int32 _ClosedId = 0;

            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            _ClosedId = bal.GetMadClosedID_CustomeDutyChg("GetMadClosedID_CustomeDutyChg");

            var all = (from x in context.CustomeInvoiceDutyPayCharges
                       where x.ClosedID == 0 && x.Regid == Common.UserID
                       select x).ToList();
            if (all.Count() > 0)
            {
                foreach (CustomeInvoiceDutyPayCharge ad in all)
                {
                    ad.ClosedID = _ClosedId;
                    context.SubmitChanges();
                }
            }
            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO PRINT?,?", "CUSTOME INVOICE CHARGES", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                LBLWAISTMESG.Visible = true;
                bal = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = bal.GetCustomeDutyCHGListbycLOSEDid("GetCustomeDutyCHGListbycLOSEDid", _ClosedId);
                if (dt.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report_PONO_ACCOUNT("CustomeDutyChg", "", dt, "P");
                    r.Show();
                    LBLWAISTMESG.Visible = false;
                }
                else { LBLWAISTMESG.Visible = false; MessageBox.Show("ERRROR"); }

            }
            GetCustomeDutyCHGListZero();


        }

        private void txtCustomeInvoice_EnabledChanged(object sender, EventArgs e)
        {

        }

        private void txtCustomeInvoice_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            if (rbtcustomeinvoice.Checked == true)
            {


                DataTable dt = new DataTable();
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                dt = bal.GetCustomeDutyCHGListbycLOSEDid("CheckDutyChargesPaidOrNobyInv", Convert.ToInt32(txtCustomeInvoice.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    gvView.DataSource = dt;
                    Common.gridcolor2(gvView);
                    gvView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    gvView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
            }
        }

        private void rbtcustomeinvoice_CheckedChanged(object sender, EventArgs e)
        {
            panel2.Visible = false;
            pnlCustomeButton.Visible = false;
            if (rbtcustomeinvoice.Checked == true)
            {
                label1.Text = "CUSTOME INVOICE BASE PAYMENT REQUEST";
                this.Text = "CUSTOME INVOICE BASE PAYMENT REQUEST";
                panel2.Visible = false;
                pnlCustomeButton.Visible = true;
            }
            else if (rbtinvoiceno.Checked == true)
            {
                label1.Text = "ACCOUNT INVOICE BASE PAYMENT REQUEST";
                this.Text = "ACCOUNT INVOICE BASE PAYMENT REQUEST"; panel2.Visible = true;
                pnlCustomeButton.Visible = false;
            }
        }

        private void rbtinvoiceno_CheckedChanged(object sender, EventArgs e)
        {
            panel2.Visible = false;
            pnlCustomeButton.Visible = false;
            if (rbtcustomeinvoice.Checked == true)
            {
                label1.Text = "CUSTOME INVOICE BASE PAYMENT REQUEST";
                this.Text = "CUSTOME INVOICE BASE PAYMENT REQUEST";
                panel2.Visible = false;
                pnlCustomeButton.Visible = false;
            }
            else if (rbtinvoiceno.Checked == true)
            {
                label1.Text = "ACCOUNT INVOICE BASE PAYMENT REQUEST";
                this.Text = "ACCOUNT INVOICE BASE PAYMENT REQUEST";
                txtPercentage.Text = "0";
                panel2.Visible = true;
                pnlCustomeButton.Visible = false;
            }
        }

        private void Txtttlchg_TextChanged(object sender, EventArgs e)
        {
            if (txtCustomeInvoice.Text == "") { txtCustomeInvoice.Text = "0"; }

            if (rbtinvoiceno.Checked == true)
            {
                if (Convert.ToInt32(txtCustomeInvoice.Text) > 0)
                {
                    App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
                    var getall = (from x in context.accountinvoicegenerateds
                                  where x.invoiceno == Convert.ToInt32(txtCustomeInvoice.Text.Trim())
                                  select x).ToList();
                    if (getall.Count() > 0)
                    {
                        txtnetAmt_Cus.Text = getall[0].finaltotalamt.Value.ToString();
                        textBox1.Text = Getcurrencyinvoicebase().ToUpper();

                        RS_N2W1 RS = new global::RS_N2W1();
                        if (textBox1.Text.ToUpper() == "USD") { txtAmtInword.Text = RS.changeCurrencyToWords_USD(Convert.ToDouble(Txtttlchg.Text)); }
                        if (textBox1.Text.ToUpper() == "GBP") { txtAmtInword.Text = RS.changeCurrencyToWords_pound(Convert.ToDouble(Txtttlchg.Text)); }
                        if (textBox1.Text.ToUpper() == "AED") { txtAmtInword.Text = RS.changeCurrencyToWords(Convert.ToDouble(Txtttlchg.Text)); }
                        if (textBox1.Text.ToUpper() == "INR") { txtAmtInword.Text = RS.changeCurrencyToWords_INR(Convert.ToDouble(Txtttlchg.Text)); }



                    }
                    else
                    {
                        MessageBox.Show("Details Not Found ....! ");
                    }
                }
            }
        }

        private void gvAgentFees_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void ddlAgent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlAgent.SelectedValue != null && ddlAgent.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GetAgentNameWiseChargesList(Convert.ToInt32(ddlAgent.SelectedValue.ToString()));
            }
        }

        private void ddlDutyChg_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAgentFee_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            if (_TxtAgentInv.Text == "")
            {
                MessageBox.Show("MUST REQUIRED AGENT INVOICE NO #");
                return;
            }
            if (rbtinvoiceno.Checked == true)
            {
                DataTable dt = new DataTable();
                dt = bal.GetCustomeDutyCHGListbycLOSEDid("CheckDutyChargesPaidOrNobyInv1", Convert.ToInt32(txtCustomeInvoice.Text.Trim()));

                DataTable dtGW = new DataTable();
                dtGW = bal.GetCustomeDutyCHGListbycLOSEDid("GETGROSSWEIGTHBYINVOICENO", Convert.ToInt32(txtCustomeInvoice.Text.Trim()));
                if (dt.Rows.Count <= 0)
                {
                    string _buyercode = Common.InsertBuyerCode("AccountInvoice_Agent_Charges");
                    foreach (DataGridViewRow dr in gvAgentFees.Rows)
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value.ToString()) == true)
                        {
                            RS_N2W1 rs = new RS_N2W1();
                            decimal _totalcharges = decimal.Zero;
                            _totalcharges = Convert.ToDecimal(dr.Cells["Charges"].Value.ToString());
                            if (dr.Cells["IsCalculationRequired"].Value.ToString().ToUpper() == "YES")
                            {
                                _totalcharges = Convert.ToDecimal(Convert.ToDecimal(dtGW.Rows[0][0].ToString()) * Convert.ToDecimal(dr.Cells["Charges"].Value.ToString()));
                            }

                            CustomeInvoiceDutyPayCharge a1 = new App_Code.CustomeInvoiceDutyPayCharge()
                            {
                                Percentage = Convert.ToInt32(txtPercentage.Text.Trim()),
                                CustomeInvoiceNo = Convert.ToInt32(txtCustomeInvoice.Text.Trim()),
                                CategoryID = Convert.ToInt32(ddlAgent.SelectedValue.ToString()),
                                EntryDatetime = DateTime.Now,
                                IsActive = true,
                                Regid = Common.UserID,
                                TotalCharges = _totalcharges,

                                AmountInword = rs.changeNumericToWords(Convert.ToDouble(Convert.ToDecimal(_totalcharges))), //Convert.ToDecimal(dr.Cells["Charges"].Value.ToString()),
                                NetAmount = _totalcharges,
                                ClosedID = 0,
                                IsForwarderInvRxd = true,
                                BuyerCode = _buyercode,
                                fcyid = Common.factoryid,
                                PaymentStatus = "UNPAID",
                                pid = 0,
                                IsCustomeDutyChg = false,
                                Ascid = 1,
                                ForwarderName = ddlAgent.Text.ToUpper(),
                                ForwarderConfirmationDate = DateTime.Now,
                                ForwarderInvoiceNo = _TxtAgentInv.Text.ToUpper(),
                                ForwarderVat = decimal.Zero,
                                AgentFeeTypeID = Convert.ToInt32((dr.Cells["ID"].Value.ToString())),
                            };
                            context.CustomeInvoiceDutyPayCharges.InsertOnSubmit(a1);
                            context.SubmitChanges();
                            //bind grid
                        }
                    }

                    Int32 _ClosedId = 0;
                    bal = new bal_add_accountinvoice();
                    _ClosedId = bal.GetMadClosedID_CustomeDutyChg("GetMadClosedID_CustomeDutyChg");

                    var all = (from x in context.CustomeInvoiceDutyPayCharges
                               where x.ClosedID == 0 && x.Regid == Common.UserID
                               select x).ToList();
                    if (all.Count() > 0)
                    {
                        foreach (CustomeInvoiceDutyPayCharge ad in all)
                        {
                            ad.ClosedID = _ClosedId;
                            context.SubmitChanges();
                        }
                    }

                    GetCustomeDutyCHGListZero();
                    clear();
                }
                else { MessageBox.Show("SELECTED  " + txtCustomeInvoice.Text.Trim() + " ALREADY PAID CHARGES.,Please Search And Check Invoice...."); txtCustomeInvoice.Focus(); }
            }
        }

        private void gvAgentFees_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvAgentFees.IsCurrentCellDirty)
            {
                gvAgentFees.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void pnlinvoicetype_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAddAgentName_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            context.CommandTimeout = 130 * 60;
            App_Code.AgentNameList a = new App_Code.AgentNameList()
            {
                AgentName = _txtAgentName.Text.Trim().ToUpper(),
                Datetime = DateTime.Now,
                Isactive = true,
                regid = Common.UserID,

            };
            context.AgentNameLists.InsertOnSubmit(a);
            context.SubmitChanges();
            BindAgentNameList();
            _txtAgentName.Text = "";
        }

        private void ddlAgent1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlAgent1.SelectedValue != null && ddlAgent1.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GetAgentNameWiseChargesList1(Convert.ToInt32(ddlAgent1.SelectedValue.ToString()));
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new App_Code.erpdbDataContext();
            App_Code.AgentFreeTypeList a = new App_Code.AgentFreeTypeList()
            {
                AgentID = Convert.ToInt32(ddlAgent1.SelectedValue.ToString()),
                Charges = Convert.ToDecimal(_txtCharges1.Text.Trim()),
                FeesType = tabPage2.Text.Trim().ToUpper(),
                IsActive = true,
                Regid = Common.UserID,
            };
            context.AgentFreeTypeLists.InsertOnSubmit(a);
            context.SubmitChanges();
            _txtCharges1.Text = "0";
            tabPage2.Text = "";
            if (ddlAgent1.SelectedValue != null && ddlAgent1.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GetAgentNameWiseChargesList1(Convert.ToInt32(ddlAgent1.SelectedValue.ToString()));
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            erpdbDataContext context = new App_Code.erpdbDataContext();
            string _CALCULATIONREQUIRED = string.Empty;
            _CALCULATIONREQUIRED = "NO";
            if (chkCal.Checked == true)
            {
                _CALCULATIONREQUIRED = "YES";

            }
            App_Code.AgentFreeTypeList a = new App_Code.AgentFreeTypeList()
            {
                AgentID = Convert.ToInt32(ddlAgent1.SelectedValue.ToString()),
                Charges = Convert.ToDecimal(_txtCharges1.Text.Trim()),
                FeesType = tabPage2.Text.Trim().ToUpper(),
                IsActive = true,
                Regid = Common.UserID,
                IsCalculationRequired = _CALCULATIONREQUIRED.ToUpper(),

            };
            context.AgentFreeTypeLists.InsertOnSubmit(a);
            context.SubmitChanges();
            _txtCharges1.Text = "0";
            tabPage2.Text = "";
            chkCal.Checked = false;
            if (ddlAgent1.SelectedValue != null && ddlAgent1.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GetAgentNameWiseChargesList1(Convert.ToInt32(ddlAgent1.SelectedValue.ToString()));
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddAgentName_Click_1(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            App_Code.AgentNameList a = new App_Code.AgentNameList()
            {
                AgentName = _txtAgentName.Text.Trim().ToUpper(),
                Datetime = DateTime.Now,
                Isactive = true,
                regid = Common.UserID,

            };
            context.AgentNameLists.InsertOnSubmit(a);
            context.SubmitChanges();
            BindAgentNameList();
            _txtAgentName.Text = "";
        }

        private void btnAgentProfile_Click(object sender, EventArgs e)
        {
            if (tabControl1.Visible == true)
            {
                tabControl1.Visible = false;
            }
            else
            {
                if (tabControl1.Visible == false)
                {
                    tabControl1.Visible = true;
                }
            }
        }

        private void ddlAgent1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}