using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Collections;

namespace garment_erp2.ACCOUNT
{
    public partial class ACCOUNT_VIEW : Form
    {
        public Int32 _INVOICENO = 0;
        public ACCOUNT_VIEW()
        {
            InitializeComponent();
        }
        private void bind_portofdes()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            dt = balacc.getcustomerdetails("getportofdestination");
            txtportofdes.DataSource = dt;
            txtportofdes.DisplayMember = "portofdestination";
            txtportofdes.ValueMember = "portdesid";

        }



        private void ACCOUNT_VIEW_Load(object sender, EventArgs e)
        {

            if (_INVOICENO > 0)
            {
                TXTSEARCHINVOICENO.Text = _INVOICENO.ToString();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.accountinvoice_viewbyinvoiceno1("accountinvoice_viewbyinvoiceno", Convert.ToInt32(TXTSEARCHINVOICENO.Text.Trim()), CmbYear.SelectedIndex.ToString());

                if (dt.Rows.Count > 0)
                {

                    if (dt.Rows.Count <= 0)
                    {
                        dt = balacc.GetSMSInvoice("GetSMSInvoice", Convert.ToInt32(TXTSEARCHINVOICENO.Text.Trim()));
                    }

                    gvaccountview.DataSource = dt;
                    Common.gridcolor2(gvaccountview);
                }
            }

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvaccountview.Columns.Add(btn);
            btn.HeaderText = "View";
            btn.Text = "Click Me";
            btn.Name = "btnview";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            gvaccountview.Columns.Add(btn1);
            btn1.HeaderText = "PCKLIST";
            btn1.Text = "VIEW";
            btn1.Name = "btnview1";
            btn1.Width = 90;
            btn1.UseColumnTextForButtonValue = true;


            DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

            gvaccountview.Columns.Add(btn11);
            btn11.HeaderText = "PRINT";
            btn11.Text = "PRINT";
            btn11.Name = "btnprint";
            btn11.Width = 90;
            btn11.UseColumnTextForButtonValue = true;


            DataGridViewButtonColumn btn111 = new DataGridViewButtonColumn();

            gvaccountview.Columns.Add(btn111);
            btn111.HeaderText = "PACK LIST";
            btn111.Text = "PACKING LIST";
            btn111.Name = "btnpack";
            btn111.Width = 90;
            btn111.UseColumnTextForButtonValue = true;


            bindcombobox();
        }

        public void bindcombobox()
        {
            ArrayList myAL = new ArrayList();
            for (int year = 2014; year <= DateTime.UtcNow.Year; ++year)
            {
                
                myAL.Add(year);
                
            }
            CmbYear.DataSource = myAL;
            CmbYear.SelectedIndex = CmbYear.Items.Count - 1; 
        }
        private void gvaccountview_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtawbno_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void gvaccountview_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvaccountview.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                //DataTable dtreport = new DataTable();
                //bal_add_accountinvoice bal = new bal_add_accountinvoice();
                //dtreport = bal.getinvoicedetailsbyinvoiceno("getinvoicedetailsbyinvoiceno1", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                //if (dtreport.Rows.Count > 0)
                //{
                //    txtinvoiceno.Text = (gvaccountview["INVOICENO", e.RowIndex].Value.ToString());
                //    txtshipmode.Text = dtreport.Rows[0]["shipmode"].ToString();
                //    txtsize.Text = dtreport.Rows[0]["containersize"].ToString();
                //    txtvesselno.Text = dtreport.Rows[0]["vessel"].ToString();
                //    txtvoy.Text = dtreport.Rows[0]["voy"].ToString();
                //    txtremark.Text = dtreport.Rows[0]["REMARK"].ToString();
                //    txtprepareby.Text = "-";
                //    txtportofloading.Text = dtreport.Rows[0]["PORTOFLOADING"].ToString();
                //    txtportofdes.Text = dtreport.Rows[0]["SHIPMODE"].ToString();
                //    txtpaymentterms.Text = dtreport.Rows[0]["portofdestination"].ToString();
                //    txthscode.Text = dtreport.Rows[0]["HSCODENUMBER"].ToString();
                //    txtcontainerno.Text = dtreport.Rows[0]["containerno"].ToString();
                //    txtbankname.Text = dtreport.Rows[0]["BANKNAME"].ToString();
                //    txtawbno.Text = dtreport.Rows[0]["AWBNO"].ToString();
                //    txtaddress.Text = dtreport.Rows[0]["BANKADDRESS"].ToString();
                //    txtacno.Text = dtreport.Rows[0]["ACCOUNTNO"].ToString();
                //    PNLVIEW.Visible = true;
                //}

            }
            else if (e.ColumnIndex == gvaccountview.Columns["btnpack"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataSet dtreport = new DataSet();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                string _invoiceno = (gvaccountview["INVOICENO", e.RowIndex].Value.ToString());
                dtreport = bal.invoicebasepackinglist1("invoicebasepackinglist", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()),"");
                DataSet dtreport1 = bal.invoicebasepackinglist1("getsummarylistbyinvoiceno", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()),"");
                //getsummarylistbyinvoicenoFARAHONY
                if (dtreport.Tables[0].Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    if (cmbinvoiceoption.Text == "MATALENANDFARAH INVOICE")
                    {
                        dtreport1 = bal.invoicebasepackinglist1("getsummarylistbyinvoicenoFARAHONY", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()),"");

                        r.View_Report_PONO_ACCOUNT_ds("Copy (2) of Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");
                        //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                        r.Show();
                    }
                    else if (cmbinvoiceoption.Text == "LANDMARK INVOICE1")
                    {
                        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                        dtreport1 = balacc.landmarkinvoiceprintsummary("landmarkinvoiceprintsummary_PK", Convert.ToInt32(gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
                        r = new rptViewer();

                        r.View_Report_PONO_ACCOUNT1_LANDMARK("landmarkpackinglist", "", dtreport1, "l");
                        r.Show();
                    }
                    else if (cmbinvoiceoption.Text == "LANDMARK INVOICE2")
                    {
                        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                        DataTable dt1 = balacc.landmarkinvoiceprintsummary1("landmarkinvoiceprintsummary", Convert.ToInt32(gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
                        r = new rptViewer();

                        r.View_Report_PONO1_landmark1("landmarkpackinglist", "", dt1, "P");
                        r.Show();
                    }
                    else
                    {
                        r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");
                        r.Show();
                    }
                }
                else
                {
                    rptViewer r = new rptViewer();

                    if (cmbinvoiceoption.Text == "LANDMARK INVOICE1")
                    {
                        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                        dtreport1 = balacc.landmarkinvoiceprintsummary("landmarkinvoiceprintsummary_PK", Convert.ToInt32(gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
                        r = new rptViewer();

                        r.View_Report_PONO_ACCOUNT1_LANDMARK("landmarkpackinglist", "", dtreport1, "l");
                        r.Show();
                    }
                    else if (cmbinvoiceoption.Text == "LANDMARK INVOICE2")
                    {
                        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                        dtreport1 = balacc.landmarkinvoiceprintsummary("landmarkinvoiceprintsummary", Convert.ToInt32(gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
                        r = new rptViewer();

                        r.View_Report_PONO1_landmark("landmarkpackinglist", "", dtreport1, "P");
                        r.Show();
                    }

                    else if (cmbinvoiceoption.Text == "LANDMARK INVOICE2")
                    {
                        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                        DataTable dt1 = balacc.landmarkinvoiceprintsummary1("landmarkinvoiceprintsummary", Convert.ToInt32(gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
                        r = new rptViewer();

                        r.View_Report_PONO1_landmark("landmarkpackinglist", "", dtreport1, "P");
                        r.Show();
                    }
                }


            }

            else if (e.ColumnIndex == gvaccountview.Columns["btnprint"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataTable dtreport11 = new DataTable();
                DataTable dtreport1 = new DataTable();
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.getinvoicedetailsbyinvoiceno("getinvoicedetailsbyinvoiceno1", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                if (dtreport.Rows.Count <= 0)
                {
                    dtreport = bal.GetSMSInvoice("GetSMSInvoice", Convert.ToInt32((gvaccountview["INVOICENO", e.RowIndex].Value.ToString())));
                    //dtreport = bal.getinvoicedetailsbyinvoiceno_new("getinvoicedetailsbyinvoiceno_new", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                }
                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;

                    //rptViewer r = new rptViewer();
                    //r.View_Report_PONO_ACCOUNT("invoicewisepackinglist", "", dtreport, "p");
                    //r.Show();
                    rptViewer r1 = new rptViewer();

                    if (cmbinvoiceoption.Text == "SMS INVOICE")
                    {
                        dtreport11 = bal.GetSMSInvoice("GetSMSInvoice", Convert.ToInt32((gvaccountview["INVOICENO", e.RowIndex].Value.ToString())));
                        if (dtreport.Rows.Count <= 0)
                        {
                            dtreport11 = bal.GetSmsInvoiceby_New("GetSmsInvoiceby_New", Convert.ToInt32((gvaccountview["INVOICENO", e.RowIndex].Value.ToString())));
                        }
                        r1.View_Report_PONO_ACCOUNT("SMSEXPORTINVOICE", "", dtreport11, "P");
                        //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                        r1.Show();
                    }
                    if (cmbinvoiceoption.Text == "HEATONS")
                    {
                      //  dtreport = bal.GetHealtonInvoiceList("GetHealtonInvoiceList", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                        rptViewer r = new rptViewer();
                        r.ResetText();
                        r.View_Report_PONO_ACCOUNT("healtone", "", dtreport, "p");
                        r.Show();
                    }

                    else
                    {

                        if (cmbinvoiceoption.Text == "IGG INVOICE")
                        {
                            rptViewer r = new rptViewer();

                            r.View_Report_PONO_ACCOUNT("IGGACCOUNTINVOICE", "", dtreport, "p");
                            r.Show();

                        }
                        if (cmbinvoiceoption.Text == "DEFAULT FORMATE")
                        {
                            dtreport = bal.getinvoicedetailsbyinvoiceno1Dubaipolce("getinvoicedetailsbyinvoiceno1Dubaipolce", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
                            rptViewer r = new rptViewer();

                            r.View_Report_PONO_ACCOUNT("dubaipolice", "", dtreport, "p");
                            r.Show();

                        }
                        else
                        {
                            if (dtreport.Rows.Count > 0)
                            {

                                if (dtreport.Rows[0]["shipmode"].ToString() == "AIR")
                                {
                                    //ASOS
                                    //TOPMAN/ARCD

                                    if (cmbinvoiceoption.Text == "TOPMAN/ARCD" || cmbinvoiceoption.Text == "NEW LOOK" || cmbinvoiceoption.Text == "New Look")
                                    {
                                        if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNT"].ToString()) > 0)
                                        {
                                            dtreport = bal.checklist_pomislist111("TPMAIRCOSTINVOICELIST", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("TOPMANWITHDISCOUNT_AIR1", "", dtreport, "p");
                                            r.Show();
                                        }
                                        else
                                        {
                                            dtreport = bal.checklist_pomislist111("TPMAIRCOSTINVOICELIST", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("TOPMANWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                            r.Show();
                                        }
                                    }

                                    else if (cmbinvoiceoption.Text == "WOOLSY")
                                    {
                                        dtreport = bal.getinvoiceprintbywoolsy("getinvoiceprintbywoolsy", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()), CmbYear.SelectedIndex.ToString());

                                        if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("ASOSWITHDISCOUNT_AIR", "", dtreport, "p");
                                            r.Show();
                                        }
                                        else
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("ASOSWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                            r.Show();
                                        }
                                    }
                                    else if (cmbinvoiceoption.Text == "MATALENANDFARAH INVOICE")
                                    {
                                        DataTable dtsumation = new DataTable();
                                        dtsumation = bal.checklist_pomislist111("GetSummationOfInvoice", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
                                        RS_N2W1 rs = new RS_N2W1();
                                        string _OPRAND = string.Empty;
                                        _OPRAND = dtsumation.Rows[0]["Operand"].ToString();
                                        if (_OPRAND.ToUpper() == "ADD")
                                        {
                                            decimal _discountvalue = decimal.Zero;
                                            decimal _discount = decimal.Zero;
                                            decimal _NetAmt = decimal.Zero;
                                            decimal _finalamt = decimal.Zero;
                                            _discount = Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                            _finalamt = _discount + Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString());
                                            _finalamt = decimal.Round(_finalamt, 2);

                                            _discountvalue = _discount;

                                            _discountvalue = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(_discountvalue), 2));

                                            string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_finalamt));

                                            bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()), Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()), _finalamt, _discountvalue, _AmtInWord);

                                        }
                                        else if (_OPRAND.ToUpper() == "LESS")
                                        {


                                            decimal _discountvalue = decimal.Zero;
                                            decimal _discount = decimal.Zero;
                                            decimal _NetAmt = decimal.Zero;
                                            decimal _finalamt = decimal.Zero;
                                            _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                            _discount = _discount / 100;
                                            _finalamt = _discount * Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString());
                                            _finalamt = decimal.Round(_finalamt, 2);

                                            _discountvalue = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString()) * Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                            _discountvalue = Convert.ToDecimal(Convert.ToDecimal(_discountvalue) / 100);

                                            _discountvalue = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(_discountvalue), 2));
                                            _NetAmt = _finalamt;

                                            _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()) - Convert.ToDecimal(_discountvalue));
                                            string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_NetAmt));
                                            bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()), _finalamt, _NetAmt, _discountvalue, _AmtInWord);

                                        }
                                        //SP::UPdateTotalAmtInwordbyInvoiceno
                                        else
                                        {
                                            decimal _discountvalue = decimal.Zero;
                                            decimal _discount = decimal.Zero;
                                            decimal _NetAmt = decimal.Zero;
                                            decimal _finalamt = decimal.Zero;
                                            _discount = Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                            _finalamt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                            _finalamt = decimal.Round(_finalamt, 2);

                                            _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));

                                            _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                            _finalamt = decimal.Round(_NetAmt, 2);


                                            string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_NetAmt));
                                            bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()), _finalamt, _NetAmt, _discountvalue, _AmtInWord);

                                        }

                                        if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                        {
                                            dtreport = bal.checklist_pomislist111("farahinvoiceformat_spl", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("NewFARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                            //r.View_Report_PONO_ACCOUNT("FARAHANDMATALENDISCOUNT_SEA", "", dtreport, "p");
                                            r.Show();
                                        }
                                        else
                                        {
                                            dtreport = bal.checklist_pomislist111("farahinvoiceformat_spl", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("NewFARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                            //r.View_Report_PONO_ACCOUNT("NewFARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                            //r.View_Report_PONO_ACCOUNT("FARAHANDMATALENWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                            r.Show();
                                        }

                                    }
                                }

                                if (dtreport.Rows[0]["shipmode"].ToString() == "SEA")
                                {
                                    if (cmbinvoiceoption.Text == "JDWILLIAMS")
                                    {
                                        if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("JDWILLIAMWITHDISCOUNT_AIR - Copy", "", dtreport, "p");
                                            r.Show();
                                        }
                                        else
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("JDWILLIAMWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                            r.Show();
                                        }
                                    }

                                }
                                if (dtreport.Rows[0]["shipmode"].ToString() == "AIR")
                                {
                                    if (cmbinvoiceoption.Text == "JDWILLIAMS")
                                    {
                                        if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("JDWILLIAMWITHDISCOUNT_AIR - Copy", "", dtreport, "p");
                                            r.Show();
                                        }
                                        else
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("JDWILLIAMWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                            r.Show();
                                        }
                                    }

                                }
                                if (dtreport.Rows[0]["shipmode"].ToString() == "SEA")
                                {

                                    if (cmbinvoiceoption.Text == "TOPMAN/ARCD" || cmbinvoiceoption.Text == "NEW LOOK" || cmbinvoiceoption.Text == "New Look")
                                    {
                                        if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("TOPMANWITHDISCOUNT_SEA", "", dtreport, "p");
                                            r.Show();
                                        }
                                        else
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("TOPMANWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                            r.Show();
                                        }
                                    }

                                    else if (cmbinvoiceoption.Text == "WOOLSY")
                                    {
                                        dtreport = bal.getinvoiceprintbywoolsy("getinvoiceprintbywoolsy", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()), CmbYear.SelectedIndex.ToString());

                                        if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("ASOSWITHDISCOUNT_SEA", "", dtreport, "p");
                                            r.Show();
                                        }
                                        else
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("ASOSWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                            r.Show();
                                        }
                                    }

                                    else if (cmbinvoiceoption.Text == "MATALENANDFARAH INVOICE")
                                    {
                                        DataTable dtsumation = new DataTable();
                                        dtsumation = bal.checklist_pomislist111("GetSummationOfInvoice", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
                                        RS_N2W1 rs = new RS_N2W1();
                                        string _OPRAND = string.Empty;
                                        _OPRAND = dtsumation.Rows[0]["Operand"].ToString();
                                        if (_OPRAND == "ADD")
                                        {
                                            decimal _discountvalue = decimal.Zero;
                                            decimal _discount = decimal.Zero;
                                            decimal _NetAmt = decimal.Zero;
                                            decimal _finalamt = decimal.Zero;
                                            _discount = Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                            _finalamt = _discount + Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString());
                                            _finalamt = decimal.Round(_finalamt, 2);

                                            _discountvalue = _discount + Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString());

                                            _discountvalue = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(_discountvalue), 2));
                                            _NetAmt = _discountvalue;

                                            string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_NetAmt));

                                            bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()), _finalamt, _NetAmt, _discountvalue, _AmtInWord);

                                        }
                                        else if (_OPRAND == "LESS")
                                        {


                                            decimal _discountvalue = decimal.Zero;
                                            decimal _discount = decimal.Zero;
                                            decimal _NetAmt = decimal.Zero;
                                            decimal _finalamt = decimal.Zero;
                                            _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                            _discount = _discount / 100;
                                            _finalamt = _discount * Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString());
                                            _finalamt = decimal.Round(_finalamt, 2);

                                            _discountvalue = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString()) * Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                            _discountvalue = Convert.ToDecimal(Convert.ToDecimal(_discountvalue) / 100);

                                            _discountvalue = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(_discountvalue), 2));
                                            _NetAmt = _finalamt;

                                            _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()) - Convert.ToDecimal(_discountvalue));
                                            string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_NetAmt));
                                            bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()), _finalamt, _NetAmt, _discountvalue, _AmtInWord);

                                        }
                                        //SP::UPdateTotalAmtInwordbyInvoiceno
                                        else
                                        {
                                            decimal _discountvalue = decimal.Zero;
                                            decimal _discount = decimal.Zero;
                                            decimal _NetAmt = decimal.Zero;
                                            decimal _finalamt = decimal.Zero;
                                            _discount = Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                            _finalamt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                            _finalamt = decimal.Round(_finalamt, 2);

                                            _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));

                                            _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                            _finalamt = decimal.Round(_NetAmt, 2);


                                            string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_NetAmt));
                                            bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()), _finalamt, _NetAmt, _discountvalue, _AmtInWord);

                                        }

                                        if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("NewFARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                            //r.View_Report_PONO_ACCOUNT("FARAHANDMATALENDISCOUNT_SEA", "", dtreport, "p");
                                            r.Show();
                                        }
                                        else
                                        {
                                            dtreport = bal.checklist_pomislist111("farahinvoiceformat_spl", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                                            rptViewer r = new rptViewer();
                                            //r.View_Report_PONO_ACCOUNT("FARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                            r.View_Report_PONO_ACCOUNT("NewFARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                            //r.View_Report_PONO_ACCOUNT("FARAHANDMATALENWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                            r.Show();
                                        }
                                    }


                                }
                                if (dtreport.Rows[0]["shipmode"].ToString() == "ROAD")
                                {


                                    if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH IKAE")
                                    {
                                        dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));


                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("ICONICINVOICEFORMATE - Copy", "", dtreport, "p");
                                        r.Show();
                                    }
                                    if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH SPAE")
                                    {
                                        dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));


                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("SPLASHINVOICEFORMATE - Copy", "", dtreport, "p");
                                        r.Show();
                                    }
                                    if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH RNA SPLASH")
                                    {
                                        dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));


                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("SPLASHINVOICEFORMATE", "", dtreport, "p");
                                        r.Show();
                                    }
                                    if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH RNA ICONIC")
                                    {
                                        dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));


                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("ICONICINVOICEFORMATE", "", dtreport, "p");
                                        r.Show();
                                    }

                                }
                                else if (dtreport.Rows[0]["shipmode"].ToString() == "SEA")
                                {


                                    if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH IKAE")
                                    {
                                        dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));


                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("ICONICINVOICEFORMATE - Copy", "", dtreport, "p");
                                        r.Show();
                                    }
                                    if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH SPAE")
                                    {
                                        dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("SPLASHINVOICEFORMATE - Copy", "", dtreport, "p");
                                        r.Show();
                                    }
                                    if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH RNA SPLASH")
                                    {
                                        dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("SPLASHINVOICEFORMATE", "", dtreport, "p");
                                        r.Show();
                                    }
                                    if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH RNA ICONIC")
                                    {

                                        dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("ICONICINVOICEFORMATE", "", dtreport, "p");
                                        r.Show();
                                    }

                                    if (cmbinvoiceoption.Text.Trim() == "BURTON")
                                    {
                                       dtreport = bal.BurtonInvoicebyinvoiceno("BurtonInvoicebyinvoiceno", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()), CmbYear.SelectedIndex.ToString());
                                        if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("BURTON_SEA_DISCOUNT", "", dtreport, "p");
                                            r.Show();
                                        }
                                        else
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("BURTON_SEA", "", dtreport, "p");
                                            r.Show();
                                        }
                                    }

                                }
                                else if (dtreport.Rows[0]["shipmode"].ToString() == "AIR")
                                {


                                    if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH IKAE")
                                    {
                                        dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));


                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("ICONICINVOICEFORMATE - Copy", "", dtreport, "p");
                                        r.Show();
                                    }
                                    if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH SPAE")
                                    {
                                        dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("SPLASHINVOICEFORMATE - Copy", "", dtreport, "p");
                                        r.Show();
                                    }
                                    if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH RNA SPLASH")
                                    {
                                        dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));


                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("SPLASHINVOICEFORMATE", "", dtreport, "p");
                                        r.Show();
                                    }
                                    if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH RNA ICONIC")
                                    {
                                        dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("ICONICINVOICEFORMATE", "", dtreport, "p");
                                        r.Show();
                                    }
                                    if (cmbinvoiceoption.Text.Trim() == "BURTON")
                                    {
                                       dtreport = bal.BurtonInvoicebyinvoiceno("BurtonInvoicebyinvoiceno", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()), CmbYear.SelectedIndex.ToString());
                                        if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("BURTON_AIR_DISCOUNT", "", dtreport, "p");
                                            r.Show();
                                        }
                                        else
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("BURTON_AIR", "", dtreport, "p");
                                            r.Show();
                                        }
                                    }

                                    //BURTON



                                }
                            }
                        }
                        //SMSEXPORTINVOICE
                    }
                }
                this.Text = "ACCOUNT INVOICE VIEW";
                this.Enabled = true;
            }


            //print_accountinginvoicebase
        }

        private void getpackinglist(string _invoiceno, int _poid, string _color)
        {
            //DataColumn dc1 = new DataColumn();
            //DataColumn dc2 = new DataColumn();
            //DataColumn dc3 = new DataColumn();
            //DataColumn dc31 = new DataColumn();
            //DataColumn dc32 = new DataColumn();
            //DataColumn dc321 = new DataColumn();

            //DataTable dt = new DataTable();
            //dt = new DataTable();
            //bal_add_accountinvoice bal = new bal_add_accountinvoice();
            //DataTable dtwaist = new DataTable();
            //DataTable dtinseam = new DataTable();
            //DataTable dtinseamwiseqty = new DataTable();

            //dtwaist = bal.getfinalqty_cuttingdept_waist("getfinalqty_cuttingdept_waist", Convert.ToInt32(_poid), _invoiceno);
            //if (dtwaist.Rows.Count > 0)
            //{

            //    dc1 = new DataColumn("SIZE", typeof(string));
            //    dc32 = new DataColumn("TYPE", typeof(string));

            //    dt.Columns.Add(dc1);
            //    dt.Columns.Add(dc32);

            //    for (int m = 0; m < dtwaist.Rows.Count; m++)
            //    {
            //        dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString().ToUpper(), typeof(string));

            //        dt.Columns.Add(dc2);
            //    }
            //    dc31 = new DataColumn("TOTAL", typeof(string));

            //    dt.Columns.Add(dc31);

            //    GVSIZEWISESUMMARY.DataSource = dt;

            //    dtinseam = bal.getfinalqty_cuttingdept_waist("getfinalqty_cuttingdept_inseam", Convert.ToInt32(_poid), _invoiceno);

            //    //END OF WAIST DISPLAYED
            //    if (dtinseam.Rows.Count > 0)
            //    {
            //        for (int k1 = 0; k1 < dtinseam.Rows.Count; k1++)
            //        {
            //            dtinseamwiseqty = bal.TABLEFORMATE_PCKINGLIST("TABLEFORMATE_PCKINGLIST", _poid, _invoiceno, dtinseam.Rows[k1]["inseam"].ToString());

            //            Int32 _sum = 0;

            //            DataRow dr = dt.NewRow();
            //            dr[0] = dtinseam.Rows[k1]["inseam"].ToString();
            //            if (dtinseamwiseqty.Rows.Count > 0)
            //            {
            //                int m1 = 1;
            //                dr[1] = "CUT_QTY";

            //                for (m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
            //                {
            //                    int mx = 0;
            //                    mx = GVSIZEWISESUMMARY.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
            //                    //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
            //                    dr[mx] = dtinseamwiseqty.Rows[m1 - 1]["CUT_QTY"].ToString();
            //                    //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
            //                    //dr[mx + 1] = _totalinseamwiseqty;
            //                    _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["CUT_QTY"].ToString());
            //                }
            //                //dr[m1 + 1] = _sum;

            //            }


            //            //dr[k + 1] = "TOTAL";
            //            dr["TOTAL"] = _sum;
            //            dt.Rows.Add(dr);

            //            GVSIZEWISESUMMARY.DataSource = dt;
            //            DataRow dr1 = dt.NewRow();

            //            _sum = 0;

            //            //dr[0] = inseamwiseqty[k].inseam;
            //            dr1[0] = dtinseam.Rows[k1]["inseam"].ToString();
            //            if (dtinseamwiseqty.Rows.Count > 0)
            //            {

            //                dr1[1] = "PACKED_QTY";

            //                for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
            //                {
            //                    int mx = 0;
            //                    mx = GVSIZEWISESUMMARY.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
            //                    dr1[mx] = dtinseamwiseqty.Rows[m1 - 1]["PACKED_QTY"].ToString();
            //                    //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
            //                    //dr[mx + 1] = _totalinseamwiseqty;
            //                    _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["PACKED_QTY"].ToString());

            //                }
            //                //dr[m1 + 1] = _sum;

            //            }


            //            //dr[k + 1] = "TOTAL";
            //            dr1["TOTAL"] = _sum;
            //            dt.Rows.Add(dr1);

            //            DataRow dr11 = dt.NewRow();


            //            _sum = 0;

            //            //dr[0] = inseamwiseqty[k].inseam;
            //            dr11[0] = dtinseam.Rows[k1]["inseam"].ToString();
            //            if (dtinseamwiseqty.Rows.Count > 0)
            //            {

            //                dr11[1] = "EX/[-SH]]";

            //                for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
            //                {
            //                    int mx = 0;
            //                    mx = GVSIZEWISESUMMARY.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
            //                    dr11[mx] = dtinseamwiseqty.Rows[m1 - 1]["BALQTY"].ToString();
            //                    //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
            //                    //dr[mx + 1] = _totalinseamwiseqty;
            //                    _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["BALQTY"].ToString());
            //                }
            //            }

            //            //dr[k + 1] = "TOTAL";
            //            dr11["TOTAL"] = _sum;
            //            dt.Rows.Add(dr11);
            //        }

            //        GVSIZEWISESUMMARY.DataSource = dt;
            //        //final = dt;
            //        for (int ks = 0; ks < GVSIZEWISESUMMARY.Columns.Count - 1; ks++)
            //        {
            //            GVSIZEWISESUMMARY.Columns[ks].Width = 50;
            //        }
            //        GVSIZEWISESUMMARY.Columns["TYPE"].Width = 90;
            //        Common.gridcolor1(GVSIZEWISESUMMARY);
            //        panel2.Visible = true;
            //        panel2.BringToFront();
            //        PNLVIEW.Visible = true;

            //    }
            //}

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void gvaccountview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TXTSEARCHINVOICENO_KeyDown(object sender, KeyEventArgs e)
        {
            gvaccountview.Columns.Clear();
            if (e.KeyCode == Keys.Enter)
            {
                if (TXTSEARCHINVOICENO.Text != "")
                {
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    dt = balacc.accountinvoice_viewbyinvoiceno1("accountinvoice_viewbyinvoiceno", Convert.ToInt32(TXTSEARCHINVOICENO.Text.Trim()),CmbYear.SelectedItem.ToString());

                    Convert.ToUInt32(CmbYear.SelectedIndex.ToString());

                    if (dt.Rows.Count <= 0)
                    {
                        dt = balacc.GetSMSInvoice("GetSMSInvoice", Convert.ToInt32(TXTSEARCHINVOICENO.Text.Trim()), CmbYear.SelectedItem.ToString());
                    }

                    if (dt.Rows.Count > 0)
                    {
                        gvaccountview.DataSource = dt;
                        Common.gridcolor2(gvaccountview);
                    }
                }

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvaccountview.Columns.Add(btn);
                btn.HeaderText = "View";
                btn.Text = "Click Me";
                btn.Name = "btnview";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

                //DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                //gvaccountview.Columns.Add(btn1);
                //btn1.HeaderText = "PCKLIST";
                //btn1.Text = "VIEW";
                //btn1.Name = "btnview1";
                //btn1.Width = 90;
                //btn1.UseColumnTextForButtonValue = true;


                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

                gvaccountview.Columns.Add(btn11);
                btn11.HeaderText = "PRINT";
                btn11.Text = "PRINT";
                btn11.Name = "btnprint";
                btn11.Width = 90;
                btn11.UseColumnTextForButtonValue = true;

                DataGridViewButtonColumn btn111 = new DataGridViewButtonColumn();

                gvaccountview.Columns.Add(btn111);
                btn111.HeaderText = "PACK LIST";
                btn111.Text = "PACKING LIST";
                btn111.Name = "btnpack";
                btn111.Width = 90;
                btn111.UseColumnTextForButtonValue = true;

            }
        }

       

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnInvoicePrint_Click(object sender, EventArgs e)
        {
            if (TXTSEARCHINVOICENO.Text != "")
            {
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.GetInvoiceListbyLandmarkVAT("GetInvoiceListbyLandmarkVAT", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                if (dtreport.Rows.Count > 0)
                {
                    rptViewer r1 = new rptViewer();
                    r1.GetInvoiceListbyLandmarkVAT("LandMarkInvoice_Vat", "", dtreport, "P");
                    
                    r1.Show();
                }
            }
            
            
            //DataSet dtreport = new DataSet();
            //DataSet dtreport1 = new DataSet();
            //DataTable dtreport12 = new DataTable();
            //bal_add_accountinvoice bal = new bal_add_accountinvoice();

            //dtreport = bal.invoicebasepackinglist1("getsummarylistbyinvoicenoFARAHONY", TXTSEARCHINVOICENO.Text.Trim());
            //if (dtreport.Tables[0].Rows.Count > 0)
            //{
            //    rptViewer r = new rptViewer();
            //    foreach (DataGridViewRow dr in gvaccountview.Rows)
            //    {
            //        DataTable dt = new DataTable();
            //        dt = bal.GetInvoiceBasePackinglistMultipleInvoice("GetInvoiceBasePackinglistMultipleInvoice", Convert.ToInt32(dr.Cells["poid"].Value.ToString()));
            //        dtreport12.Merge(dt);
            //    }

            //    r.View_Report_PONO_ACCOUNT("farahmultipleinvoiceno", "", dtreport12, "L");
            //    r.Show();
            //}
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //gvmerchbuyerenquirylist.DataSource = null;
            DataTable dtreport11 = new DataTable();
            DataTable dtreport1 = new DataTable();
            DataTable dtreport = new DataTable();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            dtreport = bal.getinvoicedetailsbyinvoiceno("getinvoicedetailsbyinvoiceno1", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

            if (dtreport.Rows.Count <= 0)
            {
                dtreport = bal.GetSMSInvoice("GetSMSInvoice", Convert.ToInt32(TXTSEARCHINVOICENO.Text.Trim()), CmbYear.SelectedItem.ToString());
                //dtreport = bal.getinvoicedetailsbyinvoiceno_new("getinvoicedetailsbyinvoiceno_new", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

            }
            if (dtreport.Rows.Count > 0)
            {
                this.Text = "PLEASE WHILE ......";
                this.Enabled = true;

                //rptViewer r = new rptViewer();
                //r.View_Report_PONO_ACCOUNT("invoicewisepackinglist", "", dtreport, "p");
                //r.Show();
                rptViewer r1 = new rptViewer();

                if (cmbinvoiceoption.Text == "SMS INVOICE")
                {
                    dtreport11 = bal.GetSMSInvoice("GetSMSInvoice", Convert.ToInt32((TXTSEARCHINVOICENO.Text.Trim())), CmbYear.SelectedItem.ToString());
                  
                    if (dtreport.Rows.Count <= 0)
                    {
                        dtreport11 = bal.GetSmsInvoiceby_New("GetSmsInvoiceby_New", Convert.ToInt32((TXTSEARCHINVOICENO.Text.Trim())), CmbYear.SelectedItem.ToString());
                    }
                    r1.View_Report_PONO_ACCOUNT("SMSEXPORTINVOICE", "", dtreport11, "P");
                    //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                    r1.Show();
                }
                if (cmbinvoiceoption.Text == "HEATONS")
                {
                    dtreport = bal.GetHealtonInvoiceList("GetHealtonInvoiceList", (TXTSEARCHINVOICENO.Text.Trim()), CmbYear.SelectedItem.ToString());

                    rptViewer r = new rptViewer();
                    r.ResetText();
                    r.View_Report_PONO_ACCOUNT("healtone", "", dtreport, "p");
                    r.Show();
                }

                else
                {

                    if (cmbinvoiceoption.Text == "IGG INVOICE")
                    {
                        rptViewer r = new rptViewer();

                        r.View_Report_PONO_ACCOUNT("IGGACCOUNTINVOICE", "", dtreport, "p");
                        r.Show();

                    }
                    if (cmbinvoiceoption.Text == "DEFAULT FORMATE")
                    {
                        dtreport = bal.getinvoicedetailsbyinvoiceno1Dubaipolce("getinvoicedetailsbyinvoiceno1Dubaipolce", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());
                        rptViewer r = new rptViewer();

                        r.View_Report_PONO_ACCOUNT("dubaipolice", "", dtreport, "p");
                        r.Show();

                    }
                    else if (cmbinvoiceoption.Text == "Trutax Limited")
                    {
                        dtreport = bal.getinvoicedetailsbyinvoiceno1Dubaipolce("getinvoicedetailsbyinvoiceno1Trutax", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());
                        rptViewer r = new rptViewer();

                        r.View_Report_PONO_ACCOUNT("Trutax", "", dtreport, "p");
                        r.Show();

                    }
                    else
                    {
                        if (dtreport.Rows.Count > 0)
                        {

                            if (dtreport.Rows[0]["shipmode"].ToString() == "AIR")
                            {
                                //ASOS
                                //TOPMAN/ARCD

                                  if (cmbinvoiceoption.Text == "TOPMAN/ARCD" )
                                //if (cmbinvoiceoption.Text == "TOPMAN/ARCD")
                                {
                                    if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNT"].ToString()) > 0)
                                    {
                                        dtreport = bal.checklist_pomislist111("TPMAIRCOSTINVOICELIST", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("TOPMANWITHDISCOUNT_AIR1", "", dtreport, "p");
                                        r.Show();
                                    }
                                    else
                                    {
                                        dtreport = bal.checklist_pomislist111("TPMAIRCOSTINVOICELIST", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("TOPMANWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                        r.Show();
                                    }
                                }
                                //for New look brand.
                                else  if (cmbinvoiceoption.Text == "NEW LOOK" || cmbinvoiceoption.Text == "New Look")
                                {
                                    if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNT"].ToString()) > 0)
                                    {
                                        dtreport = bal.checklist_pomislist111("NEWLOOKAIRCOSTINVOICELIST", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("NEWLOOKWITHDISCOUNT_AIR1", "", dtreport, "p");
                                        r.Show();
                                    }
                                    else
                                    {
                                        dtreport = bal.checklist_pomislist111("NEWLOOKAIRCOSTINVOICELIST", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                        rptViewer r = new rptViewer();
                                        //change here
                                        // r.View_Report_PONO_ACCOUNT("TOPMANWITHOUTDISCOUNT_SEA", "", dtreport, "p");

                                        r.View_Report_PONO_ACCOUNT("NEWLOOKWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                        r.Show();
                                    }
                                }
                                else if (cmbinvoiceoption.Text == "WOOLSY")
                                {
                                    dtreport = bal.getinvoiceprintbywoolsy("getinvoiceprintbywoolsy", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                    if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("ASOSWITHDISCOUNT_AIR", "", dtreport, "p");
                                        r.Show();
                                    }
                                    else
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("ASOSWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                        r.Show();
                                    }
                                }
                                else if (cmbinvoiceoption.Text == "MATALENANDFARAH INVOICE")
                                {
                                    DataTable dtsumation = new DataTable();
                                    dtsumation = bal.checklist_pomislist111("GetSummationOfInvoice", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());
                                    RS_N2W1 rs = new RS_N2W1();
                                    string _OPRAND = string.Empty;
                                    _OPRAND = dtsumation.Rows[0]["Operand"].ToString();
                                    if (_OPRAND.ToUpper() == "ADD")
                                    {
                                        decimal _discountvalue = decimal.Zero;
                                        decimal _discount = decimal.Zero;
                                        decimal _NetAmt = decimal.Zero;
                                        decimal _finalamt = decimal.Zero;
                                        _discount = Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                        _finalamt = _discount + Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString());
                                        _finalamt = decimal.Round(_finalamt, 2);

                                        _discountvalue = _discount;

                                        _discountvalue = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(_discountvalue), 2));

                                        string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_finalamt));

                                        bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", TXTSEARCHINVOICENO.Text.Trim(), Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()), _finalamt, _discountvalue, _AmtInWord);

                                    }
                                    else if (_OPRAND.ToUpper() == "LESS")
                                    {


                                        decimal _discountvalue = decimal.Zero;
                                        decimal _discount = decimal.Zero;
                                        decimal _NetAmt = decimal.Zero;
                                        decimal _finalamt = decimal.Zero;
                                        _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                        _discount = _discount / 100;
                                        _finalamt = _discount * Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString());
                                        _finalamt = decimal.Round(_finalamt, 2);

                                        _discountvalue = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString()) * Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                        _discountvalue = Convert.ToDecimal(Convert.ToDecimal(_discountvalue) / 100);

                                        _discountvalue = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(_discountvalue), 2));
                                        _NetAmt = _finalamt;

                                        _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()) - Convert.ToDecimal(_discountvalue));
                                        string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_NetAmt));
                                        bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", TXTSEARCHINVOICENO.Text.Trim(), _finalamt, _NetAmt, _discountvalue, _AmtInWord);

                                    }
                                    //SP::UPdateTotalAmtInwordbyInvoiceno
                                    else
                                    {
                                        decimal _discountvalue = decimal.Zero;
                                        decimal _discount = decimal.Zero;
                                        decimal _NetAmt = decimal.Zero;
                                        decimal _finalamt = decimal.Zero;
                                        _discount = Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                        _finalamt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                        _finalamt = decimal.Round(_finalamt, 2);

                                        _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));

                                        _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                        _finalamt = decimal.Round(_NetAmt, 2);


                                        string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_NetAmt));
                                        bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", TXTSEARCHINVOICENO.Text.Trim(), _finalamt, _NetAmt, _discountvalue, _AmtInWord);

                                    }

                                    if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                    {
                                        dtreport = bal.checklist_pomislist111("farahinvoiceformat_spl", TXTSEARCHINVOICENO.Text.Trim(),CmbYear.SelectedItem.ToString());

                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("NewFARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                        //r.View_Report_PONO_ACCOUNT("FARAHANDMATALENDISCOUNT_SEA", "", dtreport, "p");
                                        r.Show();
                                    }
                                    else
                                    {
                                        dtreport = bal.checklist_pomislist111("farahinvoiceformat_spl", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("NewFARAHMATALENWITHOUTDISCOUNT_AIR - Copy", "", dtreport, "p");
                                        //r.View_Report_PONO_ACCOUNT("NewFARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                        //r.View_Report_PONO_ACCOUNT("FARAHANDMATALENWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                        r.Show();
                                    }

                                }


                                else if (cmbinvoiceoption.Text == "MATALENANDFARAH INVOICE(WithoutUpcharge)")
                                {
                                    DataTable dtsumation = new DataTable();
                                    dtsumation = bal.checklist_pomislist111("GetSummationOfInvoiceWithoutUpcharge", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());
                                    RS_N2W1 rs = new RS_N2W1();
                                    string _OPRAND = string.Empty;
                                    _OPRAND = dtsumation.Rows[0]["Operand"].ToString();
                                    if (_OPRAND.ToUpper() == "ADD")
                                    {
                                        decimal _discountvalue = decimal.Zero;
                                        decimal _discount = decimal.Zero;
                                        decimal _NetAmt = decimal.Zero;
                                        decimal _finalamt = decimal.Zero;
                                        _discount = Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                        _finalamt = _discount + Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString());
                                        _finalamt = decimal.Round(_finalamt, 2);

                                        _discountvalue = _discount;

                                        _discountvalue = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(_discountvalue), 2));

                                        string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_finalamt));

                                        bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", TXTSEARCHINVOICENO.Text.Trim(), Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()), _finalamt, _discountvalue, _AmtInWord);

                                    }
                                    else if (_OPRAND.ToUpper() == "LESS")
                                    {
                                        decimal _discountvalue = decimal.Zero;
                                        decimal _discount = decimal.Zero;
                                        decimal _NetAmt = decimal.Zero;
                                        decimal _finalamt = decimal.Zero;
                                        _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                        _discount = _discount / 100;
                                        _finalamt = _discount * Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString());
                                        _finalamt = decimal.Round(_finalamt, 2);

                                        _discountvalue = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString()) * Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                        _discountvalue = Convert.ToDecimal(Convert.ToDecimal(_discountvalue) / 100);

                                        _discountvalue = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(_discountvalue), 2));
                                        _NetAmt = _finalamt;

                                        _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()) - Convert.ToDecimal(_discountvalue));
                                        string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_NetAmt));
                                        bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", TXTSEARCHINVOICENO.Text.Trim(), _finalamt, _NetAmt, _discountvalue, _AmtInWord);

                                    }
                                    //SP::UPdateTotalAmtInwordbyInvoiceno
                                    else
                                    {
                                        decimal _discountvalue = decimal.Zero;
                                        decimal _discount = decimal.Zero;
                                        decimal _NetAmt = decimal.Zero;
                                        decimal _finalamt = decimal.Zero;
                                        _discount = Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                        _finalamt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                        _finalamt = decimal.Round(_finalamt, 2);

                                        _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));

                                        _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                        _finalamt = decimal.Round(_NetAmt, 2);


                                        string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_NetAmt));
                                        bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", TXTSEARCHINVOICENO.Text.Trim(), _finalamt, _NetAmt, _discountvalue, _AmtInWord);

                                    }

                                    if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                    {
                                        dtreport = bal.checklist_pomislist111("farahinvoiceformat_splWithoutUpcharge", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("NewFARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                        //r.View_Report_PONO_ACCOUNT("FARAHANDMATALENDISCOUNT_SEA", "", dtreport, "p");
                                        r.Show();
                                    }
                                    else
                                    {
                                        dtreport = bal.checklist_pomislist111("farahinvoiceformat_splWithoutUpcharge", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("NewFARAHMATALENWITHOUTDISCOUNT_AIR - Copy", "", dtreport, "p");
                                        //r.View_Report_PONO_ACCOUNT("NewFARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                        //r.View_Report_PONO_ACCOUNT("FARAHANDMATALENWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                        r.Show();
                                    }

                                }

                            }

                            if (dtreport.Rows[0]["shipmode"].ToString() == "SEA")
                            {
                                if (cmbinvoiceoption.Text == "JDWILLIAMS")
                                {
                                    if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("JDWILLIAMWITHDISCOUNT_AIR - Copy", "", dtreport, "p");
                                        r.Show();
                                    }
                                    else
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("JDWILLIAMWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                        r.Show();
                                    }
                                }

                            }
                            if (dtreport.Rows[0]["shipmode"].ToString() == "AIR")
                            {
                                if (cmbinvoiceoption.Text == "JDWILLIAMS")
                                {
                                    if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("JDWILLIAMWITHDISCOUNT_AIR - Copy", "", dtreport, "p");
                                        r.Show();
                                    }
                                    else
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("JDWILLIAMWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                        r.Show();
                                    }
                                }

                            }
                            if (dtreport.Rows[0]["shipmode"].ToString() == "SEA")
                            {

                                if (cmbinvoiceoption.Text == "TOPMAN/ARCD" || cmbinvoiceoption.Text == "Top man/arcd")
                                //  if (cmbinvoiceoption.Text == "TOPMAN/ARCD")
                                {

                                  
                                        if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("TOPMANWITHDISCOUNT_SEA", "", dtreport, "p");
                                            r.Show();
                                        }
                                        else
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("TOPMANWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                            r.Show();
                                        }
                                    
                                }

                                //for new look brand
                                if (cmbinvoiceoption.Text == "NEW LOOK" || cmbinvoiceoption.Text == "New Look")
                                  //  if (cmbinvoiceoption.Text == "TOPMAN/ARCD")
                                    {


                                        if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("TOPMANWITHDISCOUNT_SEA1", "", dtreport, "p");
                                            r.Show();
                                        }
                                        else
                                        {
                                            rptViewer r = new rptViewer();
                                            r.View_Report_PONO_ACCOUNT("TOPMANWITHOUTDISCOUNT_SEA1", "", dtreport, "p");
                                            r.Show();
                                        }

                                    }

                                    else if (cmbinvoiceoption.Text == "WOOLSY")
                                {
                                    dtreport = bal.getinvoiceprintbywoolsy("getinvoiceprintbywoolsy", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                    if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("ASOSWITHDISCOUNT_SEA", "", dtreport, "p");
                                        r.Show();
                                    }
                                    else
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("ASOSWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                        r.Show();
                                    }
                                }

                                else if (cmbinvoiceoption.Text == "MATALENANDFARAH INVOICE")
                                {
                                    DataTable dtsumation = new DataTable();
                                    dtsumation = bal.checklist_pomislist111("GetSummationOfInvoice", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());
                                    RS_N2W1 rs = new RS_N2W1();
                                    string _OPRAND = string.Empty;
                                    _OPRAND = dtsumation.Rows[0]["Operand"].ToString();
                                    if (_OPRAND == "ADD")
                                    {
                                        decimal _discountvalue = decimal.Zero;
                                        decimal _discount = decimal.Zero;
                                        decimal _NetAmt = decimal.Zero;
                                        decimal _finalamt = decimal.Zero;
                                        _discount = Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                        _finalamt = _discount + Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString());
                                        _finalamt = decimal.Round(_finalamt, 2);

                                        _discountvalue = _discount + Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString());

                                        _discountvalue = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(_discountvalue), 2));
                                        _NetAmt = _discountvalue;

                                        string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_NetAmt));

                                        bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", TXTSEARCHINVOICENO.Text.Trim(), _finalamt, _NetAmt, _discountvalue, _AmtInWord);

                                    }
                                    else if (_OPRAND == "LESS")
                                    {


                                        decimal _discountvalue = decimal.Zero;
                                        decimal _discount = decimal.Zero;
                                        decimal _NetAmt = decimal.Zero;
                                        decimal _finalamt = decimal.Zero;
                                        _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                        _discount = _discount / 100;
                                        _finalamt = _discount * Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString());
                                        _finalamt = decimal.Round(_finalamt, 2);

                                        _discountvalue = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString()) * Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                        _discountvalue = Convert.ToDecimal(Convert.ToDecimal(_discountvalue) / 100);

                                        _discountvalue = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(_discountvalue), 2));
                                        _NetAmt = _finalamt;

                                        _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()) - Convert.ToDecimal(_discountvalue));
                                        string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_NetAmt));
                                        bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", TXTSEARCHINVOICENO.Text.Trim(), _finalamt, _NetAmt, _discountvalue, _AmtInWord);

                                    }
                                    //SP::UPdateTotalAmtInwordbyInvoiceno
                                    else
                                    {
                                        decimal _discountvalue = decimal.Zero;
                                        decimal _discount = decimal.Zero;
                                        decimal _NetAmt = decimal.Zero;
                                        decimal _finalamt = decimal.Zero;
                                        _discount = Convert.ToDecimal(dtsumation.Rows[0]["Discount"].ToString());
                                        _finalamt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                        _finalamt = decimal.Round(_finalamt, 2);

                                        _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));

                                        _NetAmt = Convert.ToDecimal(Convert.ToDecimal(dtsumation.Rows[0]["TotalAmt"].ToString()));
                                        _finalamt = decimal.Round(_NetAmt, 2);


                                        string _AmtInWord = rs.changeCurrencyToWords_pound(Convert.ToDouble(_NetAmt));
                                        bal.UPdateTotalAmtInwordbyInvoiceno("UPdateTotalAmtInwordbyInvoiceno", TXTSEARCHINVOICENO.Text.Trim(), _finalamt, _NetAmt, _discountvalue, _AmtInWord);

                                    }

                                    if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("FARAHANDMATALENDISCOUNT_SEA", "", dtreport, "p");
                                        //r.View_Report_PONO_ACCOUNT("FARAHANDMATALENDISCOUNT_SEA", "", dtreport, "p");
                                        r.Show();
                                    }
                                    else
                                    {
                                        dtreport = bal.checklist_pomislist111("farahinvoiceformat_spl", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                        rptViewer r = new rptViewer();
                                        //r.View_Report_PONO_ACCOUNT("FARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                        r.View_Report_PONO_ACCOUNT("FARAHANDMATALENWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                        //r.View_Report_PONO_ACCOUNT("FARAHANDMATALENWITHOUTDISCOUNT_SEA", "", dtreport, "p");
                                        r.Show();
                                    }
                                }


                            }
                            if (dtreport.Rows[0]["shipmode"].ToString() == "ROAD")
                            {


                                if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH IKAE")
                                {
                                    dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());


                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("ICONICINVOICEFORMATE - Copy", "", dtreport, "p");
                                    r.Show();
                                }
                                if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH SPAE")
                                {
                                    dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());


                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("SPLASHINVOICEFORMATE - Copy", "", dtreport, "p");
                                    r.Show();
                                }
                                if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH RNA SPLASH")
                                {
                                    dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());


                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("SPLASHINVOICEFORMATE", "", dtreport, "p");
                                    r.Show();
                                }
                                if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH RNA ICONIC")
                                {
                                    dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());


                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("ICONICINVOICEFORMATE", "", dtreport, "p");
                                    r.Show();
                                }

                            }
                            else if (dtreport.Rows[0]["shipmode"].ToString() == "SEA")
                            {


                                if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH IKAE")
                                {
                                    dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());


                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("ICONICINVOICEFORMATE - Copy", "", dtreport, "p");
                                    r.Show();
                                }
                                if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH SPAE")
                                {
                                    dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("SPLASHINVOICEFORMATE - Copy", "", dtreport, "p");
                                    r.Show();
                                }
                                if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH RNA SPLASH")
                                {
                                    dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("SPLASHINVOICEFORMATE", "", dtreport, "p");
                                    r.Show();
                                }
                                if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH RNA ICONIC")
                                {

                                    dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("ICONICINVOICEFORMATE", "", dtreport, "p");
                                    r.Show();
                                }

                                if (cmbinvoiceoption.Text.Trim() == "BURTON")
                                {
                                    dtreport = bal.BurtonInvoicebyinvoiceno("BurtonInvoicebyinvoiceno", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());
                                    if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("BURTON_SEA_DISCOUNT", "", dtreport, "p");
                                        r.Show();
                                    }
                                    else
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("BURTON_SEA", "", dtreport, "p");
                                        r.Show();
                                    }
                                }

                            }
                            else if (dtreport.Rows[0]["shipmode"].ToString() == "AIR")
                            {


                                if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH IKAE")
                                {
                                    dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());


                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("ICONICINVOICEFORMATE - Copy", "", dtreport, "p");
                                    r.Show();
                                }
                                if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH SPAE")
                                {
                                    dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("SPLASHINVOICEFORMATE - Copy", "", dtreport, "p");
                                    r.Show();
                                }
                                if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH RNA SPLASH")
                                {
                                    dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());


                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("SPLASHINVOICEFORMATE", "", dtreport, "p");
                                    r.Show();
                                }
                                if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE WITH RNA ICONIC")
                                {
                                    dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("ICONICINVOICEFORMATE", "", dtreport, "p");
                                    r.Show();
                                }
                                if (cmbinvoiceoption.Text.Trim() == "BURTON")
                                {
                                    dtreport = bal.BurtonInvoicebyinvoiceno("BurtonInvoicebyinvoiceno", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());
                                    if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("BURTON_AIR_DISCOUNT", "", dtreport, "p");
                                        r.Show();
                                    }
                                    else
                                    {
                                        rptViewer r = new rptViewer();
                                        r.View_Report_PONO_ACCOUNT("BURTON_AIR", "", dtreport, "p");
                                        r.Show();
                                    }
                                }

                                //BURTON



                            }
                        }
                    }
                    //SMSEXPORTINVOICE
                }
            }
            this.Text = "ACCOUNT INVOICE VIEW";
            this.Enabled = true;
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
                txtportofloading.DataSource = dt;
                txtportofloading.DisplayMember = "portofloading";
                txtportofloading.ValueMember = "PORTID";

            }

        }
        private void button3_Click(object sender, EventArgs e)
        {
            bind_portofdes();

            bind_portofloading();
            DataTable dtreport = new DataTable();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            dtreport = bal.GetInvoiceBasicDetails("GetInvoiceBasicDetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

            if (dtreport.Rows.Count > 0)
            {
                txtinvoiceno.Text = TXTSEARCHINVOICENO.Text.Trim();
                ddlshipmode.Text = dtreport.Rows[0]["shipmode"].ToString();
                txtsize.Text = dtreport.Rows[0]["containersize"].ToString();
                txtvesselno.Text = dtreport.Rows[0]["vessel"].ToString();
                txtvoy.Text = dtreport.Rows[0]["voy"].ToString();
                txtportofloading.Text = dtreport.Rows[0]["portofloading"].ToString();
                txtportofdes.Text = dtreport.Rows[0]["portofdestination"].ToString();
                txtcontainerno.Text = dtreport.Rows[0]["containerno"].ToString();
                ddlpriceoption.Text = dtreport.Rows[0]["deleveryterms"].ToString();
                txtiggorderno.Text = dtreport.Rows[0]["asnno"].ToString();
                txtdono.Text = dtreport.Rows[0]["challenno"].ToString();
                dtpinvoiceprintdate.Text = dtreport.Rows[0]["datetime"].ToString();
                dtpbyseaon.Text = dtreport.Rows[0]["byseadate"].ToString();
                txtAwbNo.Text = dtreport.Rows[0]["awbno"].ToString();
                txtcontainerno.Text = dtreport.Rows[0]["containerno"].ToString();
                txtsize.Text = dtreport.Rows[0]["containersize"].ToString();
                txtvesselno.Text = dtreport.Rows[0]["vessel"].ToString();
                txtvoy.Text = dtreport.Rows[0]["voy"].ToString();

                pnlEdit.Visible = true;

            }


        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                bal.UpdateInvoiceBasicDetails("UpdateInvoiceBasicDetails", TXTSEARCHINVOICENO.Text.Trim(),
                   txtdono.Text.Trim(), txtvoy.Text.Trim(), txtvesselno.Text.Trim(), txtsize.Text.Trim(), txtcontainerno.Text.Trim().ToUpper(),
                   txtAwbNo.Text.Trim(), ddlshipmode.Text.Trim(), Convert.ToDateTime(dtpinvoiceprintdate.Text.Trim()),
                   dtpbyseaon.Text.Trim(), Convert.ToInt32(txtportofloading.SelectedValue.ToString()), ddlpriceoption.Text.Trim(),
                   txtiggorderno.Text.Trim(), txtportofdes.Text.Trim());

                //UpdateInvoiceBasicDetails
                bind_portofdes();

                bind_portofloading();
                DataTable dtreport = new DataTable();
                bal = new bal_add_accountinvoice();
                dtreport = bal.GetInvoiceBasicDetails("GetInvoiceBasicDetails", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                if (dtreport.Rows.Count > 0)
                {
                    txtinvoiceno.Text = TXTSEARCHINVOICENO.Text.Trim();
                    ddlshipmode.Text = dtreport.Rows[0]["shipmode"].ToString();
                    txtsize.Text = dtreport.Rows[0]["containersize"].ToString();
                    txtvesselno.Text = dtreport.Rows[0]["vessel"].ToString();
                    txtvoy.Text = dtreport.Rows[0]["voy"].ToString();
                    txtportofloading.Text = dtreport.Rows[0]["portofloading"].ToString();
                    txtportofdes.Text = dtreport.Rows[0]["portofdestination"].ToString();
                    txtcontainerno.Text = dtreport.Rows[0]["containerno"].ToString();
                    ddlpriceoption.Text = dtreport.Rows[0]["deleveryterms"].ToString();
                    txtiggorderno.Text = dtreport.Rows[0]["asnno"].ToString();
                    txtdono.Text = dtreport.Rows[0]["challenno"].ToString();
                    dtpinvoiceprintdate.Text = dtreport.Rows[0]["datetime"].ToString();
                    dtpbyseaon.Text = dtreport.Rows[0]["byseadate"].ToString();
                    txtAwbNo.Text = dtreport.Rows[0]["awbno"].ToString();
                    txtcontainerno.Text = dtreport.Rows[0]["containerno"].ToString();
                    txtsize.Text = dtreport.Rows[0]["containersize"].ToString();
                    txtvesselno.Text = dtreport.Rows[0]["vessel"].ToString();
                    txtvoy.Text = dtreport.Rows[0]["voy"].ToString();

                    pnlEdit.Visible = true;

                    MessageBox.Show("Updated!");

                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            pnlEdit.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ////gvmerchbuyerenquirylist.DataSource = null;
            DataSet dtreport = new DataSet();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();

            string _invoiceno = TXTSEARCHINVOICENO.Text.Trim();
            // dtreport = bal.invoicebasepackinglist1("invoicebasepackinglist", _invoiceno, CmbYear.SelectedItem.ToString());
            //DataSet dtreport1 = bal.invoicebasepackinglist1("getsummarylistbyinvoiceno", _invoiceno, CmbYear.SelectedItem.ToString());
            dtreport = bal.invoicebasepackinglist1("invoicebasepackinglist", _invoiceno, CmbYear.SelectedItem.ToString()); // dropdown ma thi year parameter pass kari de and store procedure ma pan ? 
            DataSet dtreport1 = bal.invoicebasepackinglist1("getsummarylistbyinvoiceno", _invoiceno,"");
            //getsummarylistbyinvoicenoFARAHONY
            if (dtreport.Tables[0].Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                if (cmbinvoiceoption.Text == "MATALENANDFARAH INVOICE")
                {
                    //  dtreport1 = bal.invoicebasepackinglist1("getsummarylistbyinvoicenoFARAHONY", _invoiceno, CmbYear.SelectedItem.ToString());
                    dtreport1 = bal.invoicebasepackinglist1("getsummarylistbyinvoicenoFARAHONY", _invoiceno, CmbYear.SelectedItem.ToString()); 

                    r.View_Report_PONO_ACCOUNT_ds("Copy (2) of Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");
                    //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                    r.Show();
                }
                else if (cmbinvoiceoption.Text == "LANDMARK INVOICE1")
                {
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    dtreport1 = balacc.landmarkinvoiceprintsummary("landmarkinvoiceprintsummary_PK", Convert.ToInt32(_invoiceno), CmbYear.SelectedItem.ToString());
                    r = new rptViewer();

                    r.View_Report_PONO_ACCOUNT1_LANDMARK("landmarkpackinglist", "", dtreport1, "l");
                    r.Show();
                }
                else if (cmbinvoiceoption.Text == "LANDMARK INVOICE2")
                {
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dt1 = balacc.landmarkinvoiceprintsummary1("landmarkinvoiceprintsummary", Convert.ToInt32(_invoiceno), CmbYear.SelectedItem.ToString());
                    r = new rptViewer();

                    r.View_Report_PONO1_landmark1("landmarkpackinglist", "", dt1, "P");
                    r.Show();
                }
                else
                {
                    r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");
                    r.Show();
                }
            }
            else
            {
                rptViewer r = new rptViewer();

                if (cmbinvoiceoption.Text == "LANDMARK INVOICE1")
                {
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    dtreport1 = balacc.landmarkinvoiceprintsummary("landmarkinvoiceprintsummary_PK", Convert.ToInt32(_invoiceno), CmbYear.SelectedItem.ToString());
                    r = new rptViewer();

                    r.View_Report_PONO_ACCOUNT1_LANDMARK("landmarkpackinglist", "", dtreport1, "l");
                    r.Show();
                }
                else if (cmbinvoiceoption.Text == "LANDMARK INVOICE2")
                {
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    dtreport1 = balacc.landmarkinvoiceprintsummary("landmarkinvoiceprintsummary", Convert.ToInt32(_invoiceno), CmbYear.SelectedItem.ToString());
                    r = new rptViewer();

                    r.View_Report_PONO1_landmark("landmarkpackinglist", "", dtreport1, "P");
                    r.Show();
                }

                else if (cmbinvoiceoption.Text == "LANDMARK INVOICE2")
                {
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dt1 = balacc.landmarkinvoiceprintsummary1("landmarkinvoiceprintsummary", Convert.ToInt32(_invoiceno), CmbYear.SelectedItem.ToString());
                    r = new rptViewer();

                    r.View_Report_PONO1_landmark("landmarkpackinglist", "", dtreport1, "P");
                    r.Show();
                }
            }


        }

        private void button5_Click(object sender, EventArgs e)
        {
            //gvmerchbuyerenquirylist.DataSource = null;
            if (TXTSEARCHINVOICENO.Text != "")
            {
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.GetInvoiceBasicDetails("GetLandMarkSummarybyInvoiceno", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                if (dtreport.Rows.Count > 0)
                {
                    rptViewer r1 = new rptViewer();
                    r1.View_Report_PONO_ACCOUNT("LandmarkSummaryPrint", "", dtreport, "P");
                    //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                    r1.Show();
                }
            }
        }

        private void btnCommonPrint_Click(object sender, EventArgs e)
        {
            if (TXTSEARCHINVOICENO.Text != "")
            {
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.GetInvoiceBasicDetails("GetDefaultSummarybyInvoiceno", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                if (dtreport.Rows.Count > 0)
                {
                    rptViewer r1 = new rptViewer();
                    r1.View_Report_PONO_ACCOUNT("IGGACCOUNTINVOICE - Copy (2)", "", dtreport, "P");
                    //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                    r1.Show();
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (TXTSEARCHINVOICENO.Text != "")
            {
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.GetIndiaFactoryInvoiceFormatebyInvoiceno("GetIndiaFactoryInvoiceFormatebyInvoiceno", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                if (dtreport.Rows.Count > 0)
                {
                    rptViewer r1 = new rptViewer();
                    r1.View_Report_PONO_ACCOUNT_INDIA("INVOICEFORMATE", "", dtreport, "P");
                    //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                    r1.Show();
                }
            }
        }

        private void btnTaxIGG_Click(object sender, EventArgs e)
        {
            if (TXTSEARCHINVOICENO.Text != "")
            {
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.GetInvoiceListbyLandmarkVAT("GetInvoiceDetailsIGGOnly", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                if (dtreport.Rows.Count > 0)
                {
                    rptViewer r1 = new rptViewer();
                    r1.GetInvoiceListbyLandmarkVAT("IGGACCOUNTINVOICE_vat", "", dtreport, "P");

                    r1.Show();
                }
            }

        }

        private void btnDubaiPolice_Click(object sender, EventArgs e)
        {

            if (TXTSEARCHINVOICENO.Text != "")
            {
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.GetInvoiceListbyLandmarkVAT("GetInvoiceListbyDubaiPolice_Set", TXTSEARCHINVOICENO.Text.Trim(), CmbYear.SelectedItem.ToString());

                if (dtreport.Rows.Count > 0)
                {
                    rptViewer r1 = new rptViewer();
                    r1.GetInvoiceListbyLandmarkVAT("dubaipolice_VAT", "", dtreport, "P");

                    r1.Show();
                }
            }
        }

        private void lblselect_Click(object sender, EventArgs e)
        {

        }
    }
}
