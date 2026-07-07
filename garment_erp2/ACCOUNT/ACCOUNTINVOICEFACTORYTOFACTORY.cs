using garment_erp2.App_Code;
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
    public partial class ACCOUNTINVOICEFACTORYTOFACTORY : Form
    {
        public ACCOUNTINVOICEFACTORYTOFACTORY()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void txtremark_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void ddlportofloading_SelectedIndexChanged(object sender, EventArgs e)
        {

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

        private void ddlshipmode_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtcontainerno.Enabled = true;
            txtcontainersize.Enabled = true;
            txtblno.Enabled = true;
            txtvessel.Enabled = true;
            txtvoy.Enabled = true;

            LBLSHIPMODE.Text = "";
            LBLSHIPMODE.Text = "BY" + LBLSHIPMODE.Text + "ON";
            if (ddlshipmode.Text.Trim() == "ROAD")
            {
                txtcontainerno.Enabled = false;
                txtcontainersize.Enabled = false;
                txtblno.Enabled = false;
                txtvessel.Enabled = false;
                txtvoy.Enabled = false;
            }
        }

        private void ACCOUNTINVOICEFACTORYTOFACTORY_Load(object sender, EventArgs e)
        {
            LBLSHIPMODE.Text = "BY" + LBLSHIPMODE.Text + "ON";
            bind_portofloading();
            bind_portofdes();
            bind_hscode();
            this.WindowState = FormWindowState.Maximized;
            txtyear.Text = DateTime.Now.Year.ToString();
            txtinvoiceno.Text = "0";
            bind_supplierdetailsbyzero();
            ddldeleveryterms.Text = "CNF";
            getinvoicenumber();

            if (rbtsupptoindia.Checked == true)
            {
                pnlsuppliertoindia.Visible = true;
                PNLeuroindia.Visible = false;
            }
            else if (rbteurotoindia.Checked == true)
            {
                PNLeuroindia.Visible = true;
                pnlsuppliertoindia.Visible = false;
                GetEuroToIndiaDoList();
            }
        }

        private void UPDATEINDIAINVOICENUMBER()
        {
            BO_ADD_ACCOUNTINVOICE OBJACC = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            balacc.UPDATEINDIAINVOICENUMBER("UPDATEINDIAINVOICENUMBER", Convert.ToInt32(txtinvoiceno.Text), Common.UserID);

        }

        private void getinvoicenumber()
        {
            BO_ADD_ACCOUNTINVOICE OBJACC = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.bind_indialistbyzeron("getindiainvoicenumber");
            if (dt.Rows.Count > 0)
            {
                txtinvoiceno.Text = Convert.ToString(Convert.ToInt32(dt.Rows[0][0].ToString()) + 1);
            }
            else { txtinvoiceno.Text = "1"; }
            txtinvoiceno.ReadOnly = true;

        }

        private void bind_supplierdetailsbyzero()
        {
            //gvsupplierindiainvoice
            BO_ADD_ACCOUNTINVOICE OBJACC = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();

            RS_N2W1 rs = new RS_N2W1();


            txttotalgw.Text = "0";
            TXTTOTALROLL.Text = "0";
            txtttlnw.Text = "0";
            TXTQTY.Text = "0";
            txtttlamt.Text = "0";
            txtpurqty.Text = "0";
            txtAmountInWord.Text = "";


            gvsupplierindiainvoice.DataSource = dt;
            dt = balacc.bind_indialistbyzeron("bind_indialistbyzeron");
            gvsupplierindiainvoice.DataSource = dt;
            Common.gridcolor2(gvsupplierindiainvoice);

            DataTable dt1 = new DataTable();
            dt1 = balacc.bind_indialistbyzeron("bind_supplierlistbyzero_sum");
            if (dt1.Rows.Count > 0)
            {
                txttotalgw.Text = dt1.Rows[0]["gw"].ToString();
                TXTTOTALROLL.Text = dt1.Rows[0]["TTLROLL"].ToString();
                txtttlnw.Text = dt1.Rows[0]["NW"].ToString();
                TXTQTY.Text = dt1.Rows[0]["qty"].ToString();
                txtttlamt.Text = dt1.Rows[0]["ttlamt"].ToString();
                txtpurqty.Text = dt1.Rows[0]["purqty"].ToString();
                txtAmountInWord.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(txtttlamt.Text));

            }

        }

        private void gvpurchaseorderlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvpurchaseorderlist.IsCurrentCellDirty)
            {
                gvpurchaseorderlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
        public void bind_purchaseorder11(Int32 _lpono)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt2 = null;
            dt3 = null;
            gvpurchaseorderlist.DataSource = null;
            //dt = bal.Getsubcategorynamebyid("fabricpurchaseorderbylpono", _lpono);
            dt = bal.getbookinglistbyid("fabricpurchaseorderbylpono_NEW", _lpono);

            if (dt.Rows.Count <= 0) { dt = bal.Getsubcategorynamebyid2("fabricpurchaseorderbylpono", _lpono); }


            if (dt != null && dt.Rows.Count > 0)
            {
                gvpurchaseorderlist.DataSource = dt;
                Common.gridcolor1(gvpurchaseorderlist);
            }
        }
        private void gvpurchaseorderlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Int32 _orderqty = 0;
            Int32 _LPOITEMID = 0;
            Int32 i = 0;
            if (rbtFbSection.Checked == true)
            {
                foreach (DataGridViewRow rw in gvpurchaseorderlist.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        i = i + 1;
                    }
                }
                if (i == 1)
                {
                    foreach (DataGridViewRow rw in gvpurchaseorderlist.Rows)
                    {
                        if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                        {
                            LBLLPOITEMID.Text = Convert.ToString(rw.Cells["LPOITEMID"].Value.ToString());
                            txtinvqty.Text = Convert.ToDecimal(rw.Cells["moq"].Value.ToString()).ToString();

                        }

                    }
                }
                else
                {
                    MessageBox.Show("PLEASE SELECT ANY ONE ROW MATERIAL");
                    bind_purchaseorder11(Convert.ToInt32(txtfbdonumber.Text.Trim()));
                }
            }
            else if (rbtTrmsSection.Checked == true)
            {
                foreach (DataGridViewRow rw in gvpurchaseorderlist.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        i = i + 1;
                    }
                }
                if (i == 1)
                {
                    foreach (DataGridViewRow rw in gvpurchaseorderlist.Rows)
                    {
                        if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                        {
                            LBLLPOITEMID.Text = Convert.ToString(rw.Cells["trimssubcategoryid"].Value.ToString());
                            txtinvqty.Text = Convert.ToDecimal(rw.Cells["totalqty"].Value.ToString()).ToString();
                            lbltype.Text = Convert.ToString(rw.Cells["TYPE1"].Value.ToString()).ToString();

                        }

                    }
                }
                else
                {
                    MessageBox.Show("PLEASE SELECT ANY ONE ROW MATERIAL");
                    searchtrims(Convert.ToInt32(txtfbdonumber.Text.Trim()));
                }
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            BO_ADD_ACCOUNTINVOICE OBJACC = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            if (rbtFbSection.Checked == true)
            {

                OBJACC.Lpoitemid = Convert.ToInt32(LBLLPOITEMID.Text.Trim());
                OBJACC.Invoicedate = Convert.ToString(Convert.ToDateTime(dtpinvdate.Text).ToString("dd/MMM/yyyy"));
                OBJACC.Supplierinv = Convert.ToString(txtfbinvoiceno.Text.Trim());
                OBJACC.Invoiceqty = Convert.ToDecimal(txtinvqty.Text.Trim());
                OBJACC.NW = Convert.ToDecimal(txtnw.Text.Trim());
                OBJACC.GW = Convert.ToDecimal(txtgw.Text.Trim());
                OBJACC.TTLROLL = Convert.ToInt32(txtttlrol.Text.Trim());
                OBJACC.Rowmaterialtype = "SUPPLIER TO INDIA FACOTRY";
                OBJACC.Regid = Common.UserID;
                OBJACC.TYPE = "FABRIC SECTION";

                try
                {
                    balacc.INSERT_INVOICEITEMLIST("INSERT_INVOICEITEMLIST", OBJACC);
                    bind_purchaseorder11(Convert.ToInt32(txtfbdonumber.Text.Trim()));
                    txtinvqty.Text = "0";
                    txtnw.Text = "0"; txtgw.Text = "0";
                    LBLLPOITEMID.Text = "0";
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY...!");
                    bind_supplierdetailsbyzero();
                }
                catch (Exception exp)
                { MessageBox.Show(exp.Message); }
            }
            else if (rbtTrmsSection.Checked == true)
            {

                OBJACC.Lpoitemid = Convert.ToInt32(LBLLPOITEMID.Text.Trim());
                OBJACC.Invoicedate = Convert.ToString(Convert.ToDateTime(dtpinvdate.Text).ToString("dd/MMM/yyyy"));
                OBJACC.Supplierinv = Convert.ToString(txtfbinvoiceno.Text.Trim());
                OBJACC.Invoiceqty = Convert.ToDecimal(txtinvqty.Text.Trim());
                OBJACC.NW = Convert.ToDecimal(txtnw.Text.Trim());
                OBJACC.GW = Convert.ToDecimal(txtgw.Text.Trim());
                OBJACC.TTLROLL = Convert.ToInt32(txtttlrol.Text.Trim());
                OBJACC.Rowmaterialtype = "SUPPLIER TO INDIA FACOTRY";
                OBJACC.Regid = Common.UserID;
                OBJACC.TYPE = lbltype.Text.Trim();
                OBJACC.PONO = txtfbdonumber.Text.Trim();

                try
                {
                    balacc.INSERT_INVOICEITEMLIST_TRIMS("INSERT_INVOICEITEMLIST_TRIMS", OBJACC);
                    bind_purchaseorder11(Convert.ToInt32(txtfbdonumber.Text.Trim()));
                    txtinvqty.Text = "0";
                    txtnw.Text = "0"; txtgw.Text = "0";
                    LBLLPOITEMID.Text = "0";
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY...!");
                    bind_supplierdetailsbyzero();
                }
                catch (Exception exp)
                { MessageBox.Show(exp.Message); }

            }
        }
        private void updateinvoiceqtyintolpo(int _lpoitemid, decimal _invoiceqty, string _date)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.updateinvoiceqty("UPDATEINVOICEQTYINTOLPO", _invoiceqty, _lpoitemid, _date);

        }

        public void searchtrims(Int32 lpono)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvpurchaseorderlist.DataSource = null;

            dt = bal.GetLPODetailsbyID_iNV("GetLPODetailsbyID", Convert.ToInt32(lpono));
            if (dt.Rows.Count == 0)
            {
                dt = bal.GetLPODetailsbyID_iNV("Getlpodetailsbyid1", Convert.ToInt32(lpono));

            }
            if (dt.Rows.Count > 0)
            {
                gvpurchaseorderlist.DataSource = dt;

                Common.gridcolor1(gvpurchaseorderlist);


            }

        }
        private void txtfbdonumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (rbtFbSection.Checked == true)
                {
                    bind_purchaseorder11(Convert.ToInt32(txtfbdonumber.Text.Trim()));
                }
                else if (rbtTrmsSection.Checked == true)
                {
                    searchtrims(Convert.ToInt32(txtfbdonumber.Text.Trim()));

                }
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            RS_N2W1 rs = new RS_N2W1();
            //lbltotalqtyinword.Text = rs.changeNumericToWords(Convert.ToDouble(lbltotalpo.Text)).ToUpper();
            //lblttamtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(lbltotalamt.Text)).ToUpper();
            string _currencyname = string.Empty;
            foreach (DataGridViewRow dr11 in gvsupplierindiainvoice.Rows)
            {
                _currencyname = Convert.ToString(dr11.Cells["currencyname"].Value.ToString());
                //if (Convert.ToBoolean(dr11.Cells[0].Value) == true)
                //{
                //    //currencyname
                //    _currencyname = Convert.ToString(dr11.Cells["currencyname"].Value.ToString());
                //}
            }


            //GENERATE INVOICE.. SP:insert_accountinvoice
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //ddlbrandname

            objacc.Invoiceno = Convert.ToInt32(txtinvoiceno.Text.Trim());
            objacc.Invoicepattern = lblet.Text.Trim().ToUpper() + "" + txtinvoiceno.Text.Trim() + "/" + txtyear.Text.Trim().ToUpper();
            objacc.Datetime = Convert.ToDateTime(dtpinvoiceprintdate.Text.Trim());
            objacc.Byseaon = dtpbyseaon.Text.Trim();
            objacc.Containernumber = txtcontainerno.Text.Trim().ToUpper();
            objacc.Containersize = txtcontainersize.Text.Trim().ToUpper();
            objacc.Vessel = txtvessel.Text.Trim().ToUpper();
            objacc.Voy = txtvoy.Text.Trim().ToUpper();
            objacc.Blno = txtblno.Text.Trim().ToUpper();
            objacc.Portid = Convert.ToInt32(ddlportofloading.SelectedValue.ToString());
            objacc.Year = DateTime.Now.Year.ToString();
            objacc.Hscodeid = Convert.ToInt32(ddlhscode.SelectedValue.ToString());
            objacc.Totalamt = Convert.ToDecimal(txtttlamt.Text);
            objacc.Shipmode = ddlshipmode.Text.Trim().ToUpper();
            objacc.Regid = Common.UserID;
            objacc.Remark = txtremark.Text.Trim().ToUpper();
            objacc.Fcyid = Convert.ToInt32(Common.fcyid);
            objacc.Awbno = txtawbno.Text.Trim().ToUpper();
            objacc.Portofdestination = ddlportofdestination.Text.Trim();

            objacc.Portofdestination = ddlportofdestination.Text.Trim().ToUpper();
            decimal _finalamt = decimal.Zero;
            objacc.TTLROLL = Convert.ToInt32(TXTTOTALROLL.Text);
            objacc.TTLPACKAGES = Convert.ToString(TXTTOTALROLL.Text);
            objacc.TTLNW = Convert.ToDecimal(txtttlnw.Text);
            objacc.TTLGW = Convert.ToDecimal(txttotalgw.Text);
            objacc.Invoiceqty = Convert.ToDecimal(TXTQTY.Text.Trim());
            objacc.Deleveryterms = ddldeleveryterms.Text.Trim().ToUpper();
            

            //txttotalgw.Text = dt1.Rows[0]["gw"].ToString();
            //TXTTOTALROLL.Text = dt1.Rows[0]["TTLROLL"].ToString();
            //txtttlnw.Text = dt1.Rows[0]["NW"].ToString();
            //TXTQTY.Text = dt1.Rows[0]["qty"].ToString();
            //txtttlamt.Text = dt1.Rows[0]["ttlamt"].ToString();
            //txtpurqty.Text = dt1.Rows[0]["purqty"].ToString();
            //txtAmountInWord.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(txtttlamt.Text));


            objacc.Totalamt = Convert.ToDecimal(txtttlamt.Text);
            txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txtttlamt.Text)).ToUpper();
            objacc.Rowmaterialtype = "SUPPLIER TO INDIA FACTORY";

            txtAmtinword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(txtttlamt.Text)).ToUpper();
            if (_currencyname.ToUpper() == "AED")
            {
                txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(txtttlamt.Text)).ToUpper();
            }
            else if (_currencyname.ToUpper() == "GBP")
            {
                txtAmtinword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(txtttlamt.Text)).ToUpper();
            }
            else if (_currencyname.ToUpper() == "USD")
            {
                txtAmtinword.Text = rs.changeCurrencyToWords_USD(Convert.ToDouble(txtttlamt.Text)).ToUpper();
            }
            objacc.AmountInWord = txtAmtinword.Text.Trim().ToUpper();
            
            try
            {
                balacc.insert_IndiaInvoice("insert_IndiaInvoice", objacc);
                UPDATEINDIAINVOICENUMBER();
                bind_supplierdetailsbyzero();
                MessageBox.Show("Invoice No Generated Successfully...!");
                if (DialogResult.Yes == MessageBox.Show("Do You want to Take Print Supplier - India INVOICE?", "India INVOICE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    DataTable dtreport = new DataTable();
                    bal_add_accountinvoice bal = new bal_add_accountinvoice();

                    dtreport = bal.getsuppliertoindiainvoiceprintbyinvoiceid("getsuppliertoindiainvoiceprintbyinvoiceid", Convert.ToInt32(txtinvoiceno.Text.Trim()));
                    //getsummarylistbyinvoicenoFARAHONY
                    if (dtreport.Rows.Count > 0)
                    {
                        if (ddlshipmode.Text.Trim().ToUpper() == "ROAD")
                        {
                            rptViewer r = new rptViewer();
                            r.View_Report_EMTACCOUNT("SupplierIndiaInvoice_ROAD", "", dtreport, "P");
                            r.Show();
                        }
                        else
                        {
                            rptViewer r = new rptViewer();
                            r.View_Report_EMTACCOUNT("SupplierIndiaInvoice", "", dtreport, "P");
                            r.Show();
                        }
                    }
                    this.Close();
                }
                

            }
            catch (Exception exp1)
            {
                MessageBox.Show(exp1.Message);
            }

        }

        private void TXTQTY_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtttlamt_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtinvoiceno_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void rbtsupptoindia_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtsupptoindia.Checked == true)
            {
                pnlsuppliertoindia.Visible = true;
                PNLeuroindia.Visible = false;
            }
            else if (rbteurotoindia.Checked == true)
            {
                PNLeuroindia.Visible = true;
                pnlsuppliertoindia.Visible = false;
                GetEuroToIndiaDoList();
            }
        }

        private void rbteurotoindia_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtsupptoindia.Checked == true)
            {
                pnlsuppliertoindia.Visible = true;
                PNLeuroindia.Visible = false;
            }
            else if (rbteurotoindia.Checked == true)
            {
                PNLeuroindia.Visible = true;
                pnlsuppliertoindia.Visible = false;
                GetEuroToIndiaDoList();
            }
        }

        private void txtdonumber1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GetDetails();
            }
        }

        private void GetDetails()
        {
            BO_ADD_ACCOUNTINVOICE OBJACC = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();


            OBJACC.Lpoitemid = Convert.ToInt32(txtdonumber1.Text.Trim());
            OBJACC.Invoicedate = Convert.ToString(Convert.ToDateTime(dtpinvoiceprintdate.Text).ToString("dd/MMM/yyyy"));
            OBJACC.Supplierinv = Convert.ToString(txtfbinvoiceno.Text.Trim());
            OBJACC.Rowmaterialtype = "EURO TO INDIA FACOTRY";
            OBJACC.Regid = Common.UserID;
            if (rbtfabricsection.Checked == true)
            {
                OBJACC.ItemDescription = rbtfabricsection.Text.Trim().ToUpper();
            }
            if (rbtaccessories.Checked == true)
            {
                OBJACC.ItemDescription = rbtaccessories.Text.Trim().ToUpper();
            }
            

            try
            {
                balacc.INSERT_EuroIndia("INSERT_EuroIndia", OBJACC);
                MessageBox.Show("DATA ENTERED SUCCESSFULLY...!");
                GetEuroToIndiaDoList();
                
            }
            catch (Exception exp)
            { MessageBox.Show(exp.Message); }

        }

        private void GetEuroToIndiaDoList()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dtSUM = new DataTable();
            RS_N2W1 RS = new RS_N2W1();
                
            dt = balacc.GetEuroToIndiaDoList("GetEuroToIndiaDoList");
            if (dt.Rows.Count > 0)
            {


                gvdoitemlisteurotoindia.DataSource = dt; Common.gridcolor2(gvdoitemlisteurotoindia);
                dt1 = balacc.GetEuroToIndiaDoList("GetAccoriesListOnly");
                dtSUM = balacc.GetEuroToIndiaDoList("summaryEuroIndia");
                gveurotoindiaList.DataSource = dt1; Common.gridcolor2(gveurotoindiaList);
                if (dtSUM.Rows.Count > 0)
                {
                    txtttlamt_eurotoindia.Text = dtSUM.Rows[0][0].ToString();
                    txtttlamt_eurotoindia.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(txtttlamt_eurotoindia.Text.Trim()), 2));
                    txtttlamtinword_eurotoindia.Text = RS.changeCurrencyToWords_USD(Convert.ToDouble(txtttlamt_eurotoindia.Text.Trim())).ToUpper();
                    txtttlamtinword_eurotoindia.ReadOnly = true;
                    txtttlamtinword_eurotoindia.Enabled = true;
                    txtttlamt_eurotoindia.ReadOnly = true;
                    txtttlamt_eurotoindia.Enabled = true;
                }
            }
        }

        private void gvdoitemlisteurotoindia_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gveurotoindiaList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }

}
