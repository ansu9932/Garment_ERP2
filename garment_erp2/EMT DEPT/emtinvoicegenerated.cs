using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class emtinvoicegenerated : Form
    {
        public emtinvoicegenerated()
        {
            InitializeComponent();
        }

        private void emtinvoicegenerated_Load(object sender, EventArgs e)
        {
            BIND_MONTHANDYEAR();
            BIND_DCDATE();
        }

        private void BIND_DCDATE()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.getdaysLISTBYMONTHANDYEAR("getdaysLISTBYMONTHANDYEAR", ddlmonthandyear.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                ddldcdate.DataSource = dt;
                ddldcdate.DisplayMember = "DC DATE";
                ddldcdate.ValueMember = "DC DATE";

            }

        }

        private void BIND_MONTHANDYEAR()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            dt = balmaster.GETISSUEDDELEVERMONTHANDYEAR("GETISSUEDDELEVERMONTHANDYEAR");
            if (dt.Rows.Count > 0)
            {
                ddlmonthandyear.DataSource = dt;
                ddlmonthandyear.DisplayMember = "month";
                ddlmonthandyear.ValueMember = "month";

            }
        }

        private void BIND_WEEKLYSTOKLIST()
        {
            ////weeklcosinglist
            //BAL_MASTERCHART balm = new BAL_MASTERCHART();
            //DataTable dt = new DataTable();
            //decimal _storageval = decimal.Zero;
            //decimal _invalue = decimal.Zero;
            //decimal _outvalue = decimal.Zero;
            //decimal _totalamt = decimal.Zero;
            //Int32 _totalpcs = 0;

            //dt = balm.getserviceprovidername("weeklcosinglist");
            //if (dt.Rows.Count > 0)
            //{
            //    gvgenerateinvoice.DataSource = dt;
            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {
            //        _storageval = _storageval + Convert.ToDecimal(dt.Rows[i]["TOTAL STOREGE VALUE"].ToString());
            //        _invalue = _invalue + Convert.ToDecimal(dt.Rows[i]["TOTAL IN AMT"].ToString());
            //        _outvalue = _outvalue + Convert.ToDecimal(dt.Rows[i]["TOTAL OUT AMT"].ToString());
            //        _totalamt = _totalamt + Convert.ToDecimal(dt.Rows[i]["TOTAL IN AMT"].ToString());
            //        _totalpcs = _totalpcs + Convert.ToInt32(dt.Rows[i]["PCS"].ToString());
            //    }
            //    Common.gridcolor2(gvgenerateinvoice);
            //    txtinandoutchargeamt.Text = Convert.ToString(_invalue + _outvalue);
            //    txtstoregechartamt.Text = Convert.ToString(_storageval);
            //    txttotalpcs.Text = Convert.ToString(_totalpcs);

            //}
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void ddlmonthandyear_SelectedIndexChanged(object sender, EventArgs e)
        {
            BIND_DCDATE();
        }

        private void ddldcdate_SelectedIndexChanged(object sender, EventArgs e)
        {
            //pendingemtinvoice
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();




            dt = balmaster.getdaysLISTBYMONTHANDYEAR("pendingemtinvoice", ddldcdate.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvgenerateinvoice.DataSource = dt;
                Common.gridcolor2(gvgenerateinvoice);
                Int32 _PCS = 0; decimal _TTLAMT = decimal.Zero;
                txttotalpcs.Text = "0"; txtttamt.Text = "0";

                for (int k = 0; k < dt.Rows.Count; k++)
                {

                    txttotalpcs.Text = Convert.ToString(Convert.ToInt32(txttotalpcs.Text.Trim()) + Convert.ToInt32(dt.Rows[k]["ISSUEDQTY"].ToString()));
                    txtttamt.Text = Convert.ToString(Convert.ToDecimal(txtttamt.Text.Trim()) + Convert.ToDecimal(dt.Rows[k]["TOTALAMT"].ToString()));
                }

                //decimal _discount = decimal.Zero;
                //decimal _finalamt = decimal.Zero;
                //RS_N2W1 rs = new RS_N2W1();
                //if (txtdiscount.Text != "")
                //{
                //    _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtdiscount.Text);
                //    _discount = _discount / 100;
                //    _finalamt = _discount * Convert.ToDecimal(txtttamt.Text);
                //    _finalamt = decimal.Round(_finalamt, 2);
                //    TXTNETAMT.Text = _finalamt.ToString();
                //    txtamtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_finalamt)).ToUpper();
                //}

            }

        }

        private void txtdiscount_TextChanged(object sender, EventArgs e)
        {
            decimal _VatChage = decimal.Zero;
            decimal _VatChgAmt = decimal.Zero;
            _txtVatAmt.Text = "0";
            RS_N2W1 rs = new RS_N2W1();
            if (txtVatVal.Text != "")
            {
                _VatChage = Convert.ToDecimal(100.00) + Convert.ToDecimal(txtVatVal.Text);
                _VatChage = _VatChage / 100;
                _VatChgAmt = _VatChage * Convert.ToDecimal(txtttamt.Text.Trim());
                _VatChgAmt = _VatChgAmt - Convert.ToDecimal(txtttamt.Text.Trim());
                _VatChgAmt = decimal.Round(_VatChgAmt, 2);
                _txtVatAmt.Text = _VatChgAmt.ToString();
                TXTNETAMT.Text = Convert.ToString(Convert.ToDecimal(_txtVatAmt.Text) + Convert.ToDecimal(txtttamt.Text));
                txtamtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(TXTNETAMT.Text)).ToUpper();


            }
        }

        private void btnweekclosing_Click(object sender, EventArgs e)
        {
            //GENERATE INVOICE
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            Int32 _ChildInvoiceno = 0;
            Int32 _Id = 0;
            Int32 _tmsinvoice = 0;
            if (TXTREMARK.Text.Trim() != "")
            {
                DataTable dtdhlno = new DataTable();
                dtdhlno = balmaster.GETCHILDINVOICENOBYDHL("GETCHILDINVOICENOBYDHL");

                if (dtdhlno.Rows.Count > 0)
                {
                    _ChildInvoiceno = Convert.ToInt32(dtdhlno.Rows[0][0].ToString());
                }
                objmaster.Datetime = DateTime.Now;
                objmaster.Discount = Convert.ToDecimal(txtVatVal.Text);
                objmaster.Issuedqty = Convert.ToInt32(txttotalpcs.Text.Trim());
                objmaster.Ttfnlamt = Convert.ToDecimal(TXTNETAMT.Text.Trim());
                objmaster.Ttlamt = Convert.ToDecimal(txtttamt.Text.Trim());
                objmaster.Amtinword = Convert.ToString(txtamtinword.Text.Trim().ToUpper());
                objmaster.REGID = Common.UserID;
                objmaster.Remark = TXTREMARK.Text.Trim().ToUpper();
                objmaster.Ttlcrtn = _ttlcrtn.Text.Trim();
                objmaster.Ttlgw = _ttlgw.Text.Trim();
                objmaster.Ttlnw = _ttlnw.Text.Trim();
                objmaster.Invoicecode = "DHL";
                objmaster.ChildInvoiceno = _ChildInvoiceno;
                objmaster.Discountvalue = Convert.ToDecimal(_txtVatAmt.Text.Trim());


                try
                {
                    dt = balmaster.insert_tminvoice("insert_tminvoice", objmaster);

                    _Id = Convert.ToInt32(dt.Rows[0][0].ToString());
                    InsertVatDataList(Convert.ToDecimal(txtVatVal.Text.Trim()), _Id, DateTime.Now, Convert.ToDecimal(_txtVatAmt.Text.Trim()), "AED");

                    
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }

                foreach (DataGridViewRow dr in gvstockidwise.Rows)
                {
                    objmaster.Mdanumber = Convert.ToInt32(dr.Cells["MDANUMBER"].Value.ToString());
                    Int32 _stockid= Convert.ToInt32(dr.Cells["EMTSTOCKISSUEDID"].Value.ToString());
                    balmaster = new BAL_MASTERCHART();
                    //balmaster.updatetminvoicenumber("updatetminvoicenumber", Convert.ToInt32(objmaster.Mdanumber), Convert.ToInt32(_Id));
                    balmaster.updatetminvoicenumber_NEWemtstockissuedid("updatetminvoicenumber_NEWemtstockissuedid", Convert.ToInt32(objmaster.Mdanumber), Convert.ToInt32(_Id), _stockid);
                    

                }
                //dt = balmaster.gettmsinvoicegenerated("gettmsinvoicegenerated");
                MessageBox.Show("DHL " + _ChildInvoiceno + " INVOICE NUMBER GENERATED");
                BIND_DCDATE(); BIND_MONTHANDYEAR();
                tmsinvoiceprint(_ChildInvoiceno);
                clear();

            }
            else { MessageBox.Show("BLANK REMARK NOT ALLOWED", "Black Not Allowed", MessageBoxButtons.OK); TXTREMARK.Focus(); }
        }
        public void InsertVatDataList(decimal _VatDiscount, Int32 _AccountInvoiceID, DateTime _datetime, decimal _VatAmt,string _Currencyname)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            balacc.InsertVatDataList("InsertVatDataList_ChildInvoice", _VatDiscount, _AccountInvoiceID, DateTime.Now, Common.UserID, _VatAmt,0, _Currencyname, "", "", "", "");

        }

        private void tmsinvoiceprint(Int32 _TMSINVOICENO)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print TM INVOICE?", "DHL INVOICE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();
                BAL_MASTERCHART BALM = new BAL_MASTERCHART();
                DataTable dt = new DataTable();
                dtreport = BALM.tmsinvoicelistbyinvoiceno("tmsinvoicelistbyinvoiceno", _TMSINVOICENO);
                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;
                    rptViewer r = new rptViewer();
                    r.View_Report_PONO("emtinvoice - Copy", "", dtreport, "p");
                    r.Show();
                }
            }
        }

        private void clear()
        {
            chkupdate.Checked = false;
            txtupdatetmsinvoiceno.Text = "";
            txtVatVal.Text = "";
        }

        private void chkupdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkupdate.Checked == true)
            {
                txtupdatetmsinvoiceno.Text = "";
                txtupdatetmsinvoiceno.Focus();
            }
            else if (chkupdate.Checked == false)
            {
                txtupdatetmsinvoiceno.Text = "";

            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }


        private void CHKLOCATION_CheckedChanged(object sender, EventArgs e)
        {
            ddllocation.Visible = false;
            if (CHKLOCATION.Checked == true)
            {
                ddllocation.Visible = true;
                DataTable dt = new DataTable();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                dt = balmaster.DHLLocationOnly("DHLLocationOnly");
                if (dt.Rows.Count > 0)
                {
                    ddllocation.DataSource = dt;
                    ddllocation.DisplayMember = "buyerorderno";
                    ddllocation.ValueMember = "buyerorderno";

                }
            }
        }

        private void ddllocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART(); gvgenerateinvoice.DataSource = dt;

            if (ddllocation.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                dt = balmaster.getlocationwiselistbylocationid("getlocationwiselistbylocationid", Convert.ToString(ddllocation.Text.ToString()));
                dt1 = balmaster.getlocationwiselistbylocationid("getlocationwiselistbylocationid_stockidwise", Convert.ToString(ddllocation.Text.ToString()));

                if (dt.Rows.Count > 0)
                {
                    gvgenerateinvoice.DataSource = dt;
                    Common.gridcolor2(gvgenerateinvoice);
                    gvstockidwise.DataSource = dt1;
                    gvstockidwise.Visible = false;
                    txttotalpcs.Text = "0"; txtttamt.Text = "0";

                    for (int k = 0; k < dt.Rows.Count; k++)
                    {

                        txttotalpcs.Text = Convert.ToString(Convert.ToInt32(txttotalpcs.Text.Trim()) + Convert.ToInt32(dt.Rows[k]["ISSUEDQTY"].ToString()));
                        txtttamt.Text = Convert.ToString(Convert.ToDecimal(txtttamt.Text.Trim()) + Convert.ToDecimal(dt.Rows[k]["TOTALAMT"].ToString()));
                    }

                    decimal _discount = decimal.Zero;
                    decimal _finalamt = decimal.Zero;
                    RS_N2W1 rs = new RS_N2W1();
                    if (txtVatVal.Text != "")
                    {
                        _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtVatVal.Text);
                        _discount = _discount / 100;
                        _finalamt = _discount * Convert.ToDecimal(txtttamt.Text);
                        _finalamt = decimal.Round(_finalamt, 2);
                        TXTNETAMT.Text = _finalamt.ToString();
                        txtamtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_finalamt)).ToUpper();
                    }

                }
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txttotalpcs_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtttamt_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void TXTNETAMT_TextChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void _ttlnw_TextChanged(object sender, EventArgs e)
        {

        }

        private void _ttlgw_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
