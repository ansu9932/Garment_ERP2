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
    public partial class VIEW_CUSTOMEINVOICE : Form
    {
        public Int32 _INVOICENO = 0;

        public VIEW_CUSTOMEINVOICE()
        {
            InitializeComponent();
        }

        private void VIEW_CUSTOMEINVOICE_Load(object sender, EventArgs e)
        {
            if (_INVOICENO > 0)
            {
                TXTSEARCHINVOICENO.Text = _INVOICENO.ToString();
            }
            bal_add_customer balacc = new bal_add_customer();
            DataTable dt = new DataTable();
            dt = balacc.GETCUSTOMEDETAILSBYZERO("accountinvoice_view");
            if (dt.Rows.Count > 0)
            {
                gvaccountview.DataSource = dt;
                Common.gridcolor2(gvaccountview);

            }

        }

        private void TXTSEARCHINVOICENO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (TXTSEARCHINVOICENO.Text != "")
                {


                    bal_add_customer balacc = new bal_add_customer();
                    DataTable dt = new DataTable();
                    dt = balacc.getcustominvoicedetailsbyinvoiceno("getcustominvoicedetailsbyinvoiceno", Convert.ToInt32(TXTSEARCHINVOICENO.Text.Trim()));
                    if (dt.Rows.Count > 0)
                    {
                        gvaccountview.DataSource = dt;
                        Common.gridcolor2(gvaccountview);

                    }
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataTable dtreport = new DataTable();
            bal_add_customer bal = new bal_add_customer();

            dtreport = bal.getcustominvoicedetailsbyinvoiceno("getcustominvoicedetailsbyinvoiceno", Convert.ToInt32(TXTSEARCHINVOICENO.Text.Trim()));
            //getsummarylistbyinvoicenoFARAHONY
            if (dtreport.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();

                if (dtreport.Rows[0]["SHIPMODE"].ToString() == "AIR")
                {
                    r.View_Report_CustomeInvoicePrint("CUSTOMETOPMANWITHOUTDISCOUNT_AIR", "", dtreport, "P");
                    //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                    r.Show();
                }
                else if (dtreport.Rows[0]["SHIPMODE"].ToString() == "SEA")
                {
                    r.View_Report_CustomeInvoicePrint("CUSTOMETOPMANWITHOUTDISCOUNT_SEA", "", dtreport, "P");
                    //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                    r.Show();
                }
                else if (dtreport.Rows[0]["SHIPMODE"].ToString() == "ROAD")
                {
                    r.View_Report_CustomeInvoicePrint("CUSTOMETOPMANWITHOUTDISCOUNT_SEA", "", dtreport, "P");
                    //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                    r.Show();
                }
                else
                {
                    MessageBox.Show("PRINT NOT COMMING , PLEASE CONTACT SOFTWARE PROVIDER...!");
                    //r.View_Report_CustomeInvoicePrint("CUSTOMETOPMANWITHOUTDISCOUNT_AIR - Copy", "", dtreport, "P");
                    ////r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                    //r.Show();
                }
            }

        }
    }
}
