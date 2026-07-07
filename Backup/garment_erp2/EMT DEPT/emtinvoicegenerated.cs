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

                decimal _discount = decimal.Zero;
                decimal _finalamt = decimal.Zero;
                RS_N2W1 rs = new RS_N2W1();
                if (txtdiscount.Text != "")
                {
                    _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtdiscount.Text);
                    _discount = _discount / 100;
                    _finalamt = _discount * Convert.ToDecimal(txtttamt.Text);
                    _finalamt = decimal.Round(_finalamt, 2);
                    TXTNETAMT.Text = _finalamt.ToString();
                    txtamtinword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(_finalamt)).ToUpper();
                }

            }
        }

        private void txtdiscount_TextChanged(object sender, EventArgs e)
        {
            decimal _discount = decimal.Zero;
            decimal _finalamt = decimal.Zero;
            RS_N2W1 rs = new RS_N2W1();
            if (txtdiscount.Text != "")
            {
                _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtdiscount.Text);
                _discount = _discount / 100;
                _finalamt = _discount * Convert.ToDecimal(txtttamt.Text);
                _finalamt = decimal.Round(_finalamt, 2);
                TXTNETAMT.Text = _finalamt.ToString();
                txtamtinword.Text = rs.changeCurrencyToWords_pound(Convert.ToDouble(_finalamt)).ToUpper();
            }
        }

        private void btnweekclosing_Click(object sender, EventArgs e)
        {
            //GENERATE INVOICE
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            Int32 _tmsinvoice = 0;
            if (TXTREMARK.Text.Trim() != "")
            {

                objmaster.Datetime = DateTime.Now;
                objmaster.Discount = Convert.ToDecimal(txtdiscount.Text);
                objmaster.Issuedqty = Convert.ToInt32(txttotalpcs.Text.Trim());
                objmaster.Ttfnlamt = Convert.ToDecimal(TXTNETAMT.Text.Trim());
                objmaster.Ttlamt = Convert.ToDecimal(txtttamt.Text.Trim());
                objmaster.Amtinword = Convert.ToString(txtamtinword.Text.Trim().ToUpper());
                objmaster.REGID = Common.UserID;
                objmaster.Remark = TXTREMARK.Text.Trim().ToUpper();

                if (txtdiscount.Text != "")
                {
                    decimal _discount = decimal.Zero;
                    decimal _finalamt = decimal.Zero;
                    RS_N2W1 rs = new RS_N2W1();
                    if (txtdiscount.Text != "")
                    {
                        _discount = Convert.ToDecimal(txtttamt.Text) * Convert.ToDecimal(txtdiscount.Text);
                        _discount = _discount / 100;
                        _finalamt = decimal.Round(_finalamt, 2);
                        objmaster.Discountvalue = Convert.ToDecimal(_discount);


                    }
                }

                if (chkupdate.Checked == false)
                {
                    try
                    {
                        balmaster.insert_tminvoice("insert_tminvoice", objmaster);
                        dt = balmaster.gettmsinvoicegenerated("gettmsinvoicegenerated");
                        MessageBox.Show(Convert.ToInt32(dt.Rows[0][0].ToString()) + " INVOICE NUMBER GENERATED");
                        _tmsinvoice = Convert.ToInt32(dt.Rows[0][0].ToString());
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }

                    foreach (DataGridViewRow dr in gvgenerateinvoice.Rows)
                    {
                        objmaster.Mdanumber = Convert.ToInt32(dr.Cells["MDANUMBER"].Value.ToString());
                        balmaster = new BAL_MASTERCHART();
                        balmaster.updatetminvoicenumber("updatetminvoicenumber", Convert.ToInt32(objmaster.Mdanumber), Convert.ToInt32(dt.Rows[0][0].ToString()));
                    }


                }
                else if (chkupdate.Checked == true)
                {
                    try
                    {
                        objmaster.Tmsinv = Convert.ToInt32(txtupdatetmsinvoiceno.Text.Trim());

                        balmaster.update_tminvoice("updatetmsinvoicenumber_menually", objmaster);
                        _tmsinvoice = Convert.ToInt32(txtupdatetmsinvoiceno.Text.Trim());
                        foreach (DataGridViewRow dr in gvgenerateinvoice.Rows)
                        {
                            objmaster.Mdanumber = Convert.ToInt32(dr.Cells["MDANUMBER"].Value.ToString());
                            balmaster = new BAL_MASTERCHART();
                            balmaster.updatetminvoicenumber("updatetminvoicenumber", Convert.ToInt32(objmaster.Mdanumber), Convert.ToInt32(txtupdatetmsinvoiceno.Text.Trim()));
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }



                }
                BIND_DCDATE(); BIND_MONTHANDYEAR();
                tmsinvoiceprint(_tmsinvoice);
                clear();

            }
            else { MessageBox.Show("BLANK REMARK NOT ALLOWED", "Black Not Allowed", MessageBoxButtons.OK); TXTREMARK.Focus(); }
        }

        private void tmsinvoiceprint(Int32 _TMSINVOICENO)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print TM INVOICE?", "TOPMAN INVOICE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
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
                    r.View_Report_PONO("emtinvoice", "", dtreport, "p");
                    r.Show();
                }
            }
        }

        private void clear()
        {
            chkupdate.Checked = false;
            txtupdatetmsinvoiceno.Text = "";
            txtdiscount.Text = "";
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
    }
}
