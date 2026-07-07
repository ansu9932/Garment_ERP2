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
    public partial class AccountSMSInvoice : Form
    {
        public AccountSMSInvoice()
        {
            InitializeComponent();

            dataGridView2.ColumnCount = 7;
            dataGridView2.Columns[0].HeaderText = "SAMPLEID";
            dataGridView2.Columns[1].HeaderText = "buyerstylename";
            dataGridView2.Columns[2].HeaderText = "buyerorderno";
            dataGridView2.Columns[3].HeaderText = "color";
            dataGridView2.Columns[4].HeaderText = "qty";
            dataGridView2.Columns[5].HeaderText = "UnitPrice";
            dataGridView2.Columns[6].HeaderText = "Curr";

        }
        private void bind_deleverybrandname()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.getbranddeleverylist("getbranddeleverylist");
            if (dt.Rows.Count > 0)
            {
                cmbbranddelevername.DataSource = dt;
                cmbbranddelevername.DisplayMember = "brandname";
                cmbbranddelevername.ValueMember = "brandid";
            }
        }
        private void bind_PAYMENTTERMS()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.getcontainerdetails("getpaymentdetails");
            if (dt.Rows.Count > 0)
            {
                ddlpaymentterms.DataSource = dt;
                ddlpaymentterms.DisplayMember = "paymentandterms";
                ddlpaymentterms.ValueMember = "paymentid";
            }
        }

        private void AccountSMSInvoice_Load(object sender, EventArgs e)
        {
            bind_portofloading();
            bind_portofdes();
            bind_hscode();
            this.WindowState = FormWindowState.Maximized;
            txtyear.Text = DateTime.Now.Year.ToString();
            txtinvoiceno.Text = "0";
            BIND_BANKNAME();
            bind_deleverybrandname();
            getsamplelistbyinvoicenozero();
            bind_PAYMENTTERMS();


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
        private void bind_portofdes()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            dt = balacc.getcustomerdetails("getportofdestination");
            ddlportofdestination.DataSource = dt;
            ddlportofdestination.DisplayMember = "portofdestination";
            ddlportofdestination.ValueMember = "portdesid";

        }
        private void bind_hscode()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.getcontainerdetails("gethscodedetails");
            if (dt.Rows.Count > 0)
            {
                ddlhscode.DataSource = dt;
                ddlhscode.DisplayMember = "hscodenumber";
                ddlhscode.ValueMember = "hscodeid";
            }
        }
        private void bind_portofloading()
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = null;
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            dt = balacc.getcustomerdetails("getportofloading");
            if (dt.Rows.Count > 0)
            {
                ddlportofloading.DataSource = dt;
                ddlportofloading.DisplayMember = "portofloading";
                ddlportofloading.ValueMember = "PORTID";

            }

        }
        private bool Validation_Invoice()
        {
            bool flag = false;

            try
            {

                if (txtinvoiceno.Text.ToString().Trim() == "" || txtinvoiceno.Text.ToString().Trim() == null || txtinvoiceno.Text.ToString().Trim() == "0")
                {
                    MessageBox.Show("Required INVOICE NO !"); txtinvoiceno.Focus();
                }
                else if (TXTQTY.Text.ToString().Trim() == "" || TXTQTY.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PCS!"); TXTQTY.Focus();
                }
                else if (txtdono.Text.ToString().Trim() == "" || txtdono.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required DONO!"); txtdono.Focus();
                }
                else
                {
                    flag = true;
                }

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void btnsave_Click(object sender, EventArgs e)
        {
            string _currencyname = string.Empty;

            _currencyname = "GBP";

            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {
                _currencyname = dr.Cells["CURRENCYNAME"].Value.ToString();
            }
            if (Validation_Invoice().Equals(true))
            {
                RS_N2W1 rs = new RS_N2W1();
                //lbltotalqtyinword.Text = rs.changeNumericToWords(Convert.ToDouble(lbltotalpo.Text)).ToUpper();
                //lblttamtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(lbltotalamt.Text)).ToUpper();

                

                //GENERATE INVOICE.. SP:insert_accountinvoice
                BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                //ddlbrandname

                objacc.Invoiceno = Convert.ToInt32(txtinvoiceno.Text.Trim());
                objacc.Invoicepattern = lblet.Text.Trim().ToUpper() + "" + txtinvoiceno.Text.Trim() + "/" + txtyear.Text.Trim().ToUpper();
                objacc.Datetime = Convert.ToDateTime(dtpinvoiceprintdate.Text.Trim());
                objacc.Bankid = Convert.ToInt32(ddlbank.SelectedValue.ToString());
                objacc.Customerid = Convert.ToInt32(cmbbranddelevername.SelectedValue.ToString());
                objacc.Byseaon = dtpbyseaon.Text.Trim();
                objacc.Paymentid = Convert.ToInt32(ddlpaymentterms.SelectedValue.ToString());
                objacc.Containernumber = txtcontainerno.Text.Trim().ToUpper();
                objacc.Containersize = txtcontainersize.Text.Trim().ToUpper();
                objacc.Vessel = txtvessel.Text.Trim().ToUpper();
                objacc.Voy = txtvoy.Text.Trim().ToUpper();
                objacc.Portid = Convert.ToInt32(ddlportofloading.SelectedValue.ToString());
                objacc.Year = DateTime.Now.Year.ToString();
                objacc.Hscodeid = Convert.ToInt32(ddlhscode.SelectedValue.ToString());
                objacc.Totalpcs = Convert.ToInt32(TXTQTY.Text);
                objacc.Totalamt = Convert.ToDecimal(txtttlamt.Text);
                objacc.Shipmode = ddlshipmode.Text.Trim().ToUpper();
                objacc.Oprvalue = decimal.Zero;
                objacc.Regid = Common.UserID;
                objacc.Remark = txtremark.Text.Trim().ToUpper();
                objacc.Fcyid = Convert.ToInt32(Common.fcyid);
                objacc.Awbno = txtawbno.Text.Trim().ToUpper();
                objacc.Portofdestination = ddlportofdestination.Text.Trim();
                objacc.Hdoverdate = Convert.ToDateTime(dtphandoverdate.Text.Trim());

                objacc.Portofdestination = ddlportofdestination.Text.Trim().ToUpper();
                decimal _discount = decimal.Zero;
                decimal _finalamt = decimal.Zero;
                objacc.Iggorderno = txtiggorderno.Text.Trim().ToUpper();
                if (txtdono.Text.Trim() == "") { txtdono.Text = "0"; }
                objacc.Dono = Convert.ToInt32(txtdono.Text.Trim());



                objacc.Finalamt = Convert.ToDecimal(txtttlamt.Text);
                rs = new RS_N2W1();

                if (_currencyname.ToUpper() == "GBP")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(objacc.Finalamt)).ToUpper();
                    //objacc.Amtinword = "(GBP) " + rs.changeCurrencyToWords_pound(Convert.ToDouble(objacc.Finalamt)).ToUpper();
                    objacc.Amtinword = rs.changeCurrencyToWords_pound(Convert.ToDouble(objacc.Finalamt)).ToUpper();

                }
                if (_currencyname.ToUpper() == "USD")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(objacc.Finalamt)).ToUpper();
                    //objacc.Amtinword = "(GBP) " + rs.changeCurrencyToWords_pound(Convert.ToDouble(objacc.Finalamt)).ToUpper();
                    objacc.Amtinword = rs.changeCurrencyToWords_USD(Convert.ToDouble(objacc.Finalamt)).ToUpper();

                }
                if (_currencyname.ToUpper() == "INR")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords_INR(Convert.ToDouble(objacc.Finalamt)).ToUpper();
                    //objacc.Amtinword = "(GBP) " + rs.changeCurrencyToWords_pound(Convert.ToDouble(objacc.Finalamt)).ToUpper();
                    objacc.Amtinword = rs.changeCurrencyToWords_INR(Convert.ToDouble(objacc.Finalamt)).ToUpper();

                }
                if (_currencyname.ToUpper() == "AED")
                {
                    txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(objacc.Finalamt)).ToUpper();
                    //objacc.Amtinword = "(GBP) " + rs.changeCurrencyToWords_pound(Convert.ToDouble(objacc.Finalamt)).ToUpper();
                    objacc.Amtinword = rs.changeCurrencyToWords(Convert.ToDouble(objacc.Finalamt)).ToUpper();

                }


                try
                {
                    objacc.Asnno = txtiggorderno.Text.Trim().ToUpper();
                    objacc.Additionalchargename = "";
                    objacc.Additionvalue = decimal.Zero;


                    DataTable dt = new DataTable();
                    dt = balacc.insert_accountinvoice("insert_SMSaccountinvoice", objacc);
                    updateinvoicenumber();
                    MessageBox.Show("Data Entered Successfully..!");
                    //INVOICEPRINT();
                    txtvoy.Text = "";
                    txtremark.Text = "";
                    txtvessel.Text = "";
                    txtawbno.Text = "";
                    getsamplelistbyinvoicenozero();
                    ACCOUNT.ACCOUNT_VIEW V = new ACCOUNT_VIEW();
                    V._INVOICENO = Convert.ToInt32(txtinvoiceno.Text.Trim());
                    V.Show(); this.Close();


                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

        private void updateinvoicenumber()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            balacc.UpdateInvoiceNobyzeroSMSOnly("UpdateInvoiceNobyzeroSMSOnly", Convert.ToInt32(txtinvoiceno.Text.Trim()), Common.UserID);
        }

        private void txtfbdonumber_KeyDown(object sender, KeyEventArgs e)
        {

        }



        private void txtfbdonumber_TextChanged(object sender, EventArgs e)
        {
            //BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            //bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            //DataTable dt = new DataTable();
            //dt = balacc.SearchSampleListbyStylename("SearchSampleListbyStylename", txtfbdonumber.Text.Trim());
            //if (dt.Rows.Count > 0)
            //{
            //    gvpurchaseorderlist.DataSource = dt;
            //    Common.gridcolor2(gvpurchaseorderlist);
            //}
            getsamplelistbyinvoicenozero();

        }

        private void getsamplelistbyinvoicenozero()
        {
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            dataGridView1.Columns.Clear();
            DataTable dt = new DataTable();
            dt = balacc.GetSampleListbyInvoiceZero("GetSampleListbyInvoiceZero");
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor2(dataGridView1);

                DataTable dtttl = new DataTable();
                dtttl = balacc.GetSampleListbyInvoiceZero("GetTTlPcsandTmtbySms");

                TXTQTY.Text = dtttl.Rows[0][0].ToString();
                txtttlamt.Text = dtttl.Rows[0][1].ToString();

                //GetTTlPcsandTmtbySms

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                dataGridView1.Columns.Add(btn);
                btn.HeaderText = "Delete";
                btn.Text = "Delete";
                btn.Name = "btnview";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

           
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
        }

        private void button6_Click(object sender, EventArgs e)
        {
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();


            foreach (DataGridViewRow dr in dataGridView2.Rows)
            {
                objacc.Regid = Common.UserID;
                objacc.Datetime = DateTime.Now;
                objacc.BuyerStyleName = Convert.ToString(dr.Cells[1].Value.ToString().Trim());
                objacc.BuyerOrderNo = Convert.ToString(dr.Cells[2].Value.ToString().Trim());
                objacc.Color = Convert.ToString(dr.Cells[3].Value.ToString().Trim());
                objacc.UnitPrice = Convert.ToDecimal(dr.Cells[5].Value.ToString().Trim());
                objacc.SampleID = Convert.ToInt32(dr.Cells[0].Value.ToString().Trim());
                objacc.SMSQty = Convert.ToInt32(dr.Cells[4].Value.ToString().Trim());
                objacc.Currency = Convert.ToString(dr.Cells[6].Value.ToString().Trim());

                //dataGridView2.Columns[0].HeaderText = "SAMPLEID";
                //dataGridView2.Columns[1].HeaderText = "buyerstylename";
                //dataGridView2.Columns[2].HeaderText = "buyerorderno";
                //dataGridView2.Columns[3].HeaderText = "color";
                //dataGridView2.Columns[4].HeaderText = "UnitPrice";


                try
                {
                    balacc.Insert_Sms("Insert_Sms", objacc);
                    getsamplelistbyinvoicenozero();
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }

        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = dataGridView2.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (dataGridView2.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(dataGridView2);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= dataGridView2.Columns.Count - 1 && iRowIndex <= dataGridView2.Rows.Count - 1)
                    {
                        DataGridViewCell cell = dataGridView2[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];


                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey].Trim();
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }
        }
        private DataGridViewCell GetStartCell(DataGridView dgView)
        {
            //get the smallest row,column index
            if (dgView.SelectedCells.Count == 0)
                return null;

            int rowIndex = dgView.Rows.Count - 1;
            int colIndex = dgView.Columns.Count - 1;

            foreach (DataGridViewCell dgvCell in dgView.SelectedCells)
            {
                if (dgvCell.RowIndex < rowIndex)
                    rowIndex = dgvCell.RowIndex;
                if (dgvCell.ColumnIndex < colIndex)
                    colIndex = dgvCell.ColumnIndex;

            }

            return dgView[colIndex, rowIndex];
        }

        private void ddlbank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbank.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GETACCOUNTNAME(Convert.ToInt32(ddlbank.SelectedValue.ToString()));
            }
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

        private void TXTQTY_TextChanged(object sender, EventArgs e)
        {

        }

        private void TXTUNITPRICE_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvpurchaseorderlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void deletedrowsselected()
        {
            if (this.dataGridView2.SelectedRows.Count > 0)
            {
                dataGridView2.Rows.RemoveAt(this.dataGridView2.SelectedRows[0].Index);
            }
        }
        private Dictionary<int, Dictionary<int, string>> ClipBoardValues(string clipboardValue)
        {
            Dictionary<int, Dictionary<int, string>> copyValues = new Dictionary<int, Dictionary<int, string>>();

            String[] lines = clipboardValue.Split('\n');

            for (int i = 0; i <= lines.Length - 1; i++)
            {
                copyValues[i] = new Dictionary<int, string>();
                String[] lineContent = lines[i].Split('\t');

                //if an empty cell value copied, then set the dictionay with an empty string
                //else Set value to dictionary
                if (lineContent.Length == 0)
                    copyValues[i][0] = string.Empty;
                else
                {
                    for (int j = 0; j <= lineContent.Length - 1; j++)
                        copyValues[i][j] = lineContent[j];
                }
            }
            return copyValues;
        }
        
        private void dataGridView2_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard();
                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue();
                            break;

                        case System.Windows.Forms.Keys.D:
                            deletedrowsselected();
                            break;

                        case System.Windows.Forms.Keys.A:
                            dataGridView2.Rows.Add();
                            break;

                    }
                    Common.gridcolor1(dataGridView2);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dataGridView2_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                bal.DeleteGetSampleListbyID("DeleteGetSampleListbyID",Convert.ToInt32((dataGridView1["id", e.RowIndex].Value.ToString())));
                getsamplelistbyinvoicenozero();
            }
        }

        private void txtinvoiceno_Leave(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            try
            {
                dt = balacc.checkinvoiceexistorno("checkinvoiceexistorno", Convert.ToInt32(txtinvoiceno.Text.Trim()), DateTime.Now.Year.ToString());
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show(txtinvoiceno.Text.ToUpper() + "  INVOICE ALREADY EXIST...!", "DUPLICATION NOT ALLOWED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtinvoiceno.Text = ""; txtinvoiceno.Focus();
                }
            }
            catch (Exception EXP)
            {
                MessageBox.Show(EXP.Message);
                txtinvoiceno.Focus();
            }

        
    }
    }
}
