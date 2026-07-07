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
    public partial class ACCOUNT_VIEW : Form
    {
        public Int32 _INVOICENO = 0;
        public ACCOUNT_VIEW()
        {
            InitializeComponent();
        }

        private void ACCOUNT_VIEW_Load(object sender, EventArgs e)
        {

            if (_INVOICENO > 0)
            {
                TXTSEARCHINVOICENO.Text = _INVOICENO.ToString();
            }
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.accountinvoice_view("accountinvoice_view");
            if (dt.Rows.Count > 0)
            {
                gvaccountview.DataSource = dt;
                Common.gridcolor2(gvaccountview);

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
            PNLVIEW.Visible = false;
        }

        private void gvaccountview_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvaccountview.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.getinvoicedetailsbyinvoiceno("getinvoicedetailsbyinvoiceno1", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
                if (dtreport.Rows.Count > 0)
                {
                    txtinvoiceno.Text = (gvaccountview["INVOICENO", e.RowIndex].Value.ToString());
                    txtshipmode.Text = dtreport.Rows[0]["shipmode"].ToString();
                    txtsize.Text = dtreport.Rows[0]["containersize"].ToString();
                    txtvesselno.Text = dtreport.Rows[0]["vessel"].ToString();
                    txtvoy.Text = dtreport.Rows[0]["voy"].ToString();
                    txtremark.Text = dtreport.Rows[0]["REMARK"].ToString();
                    txtprepareby.Text = "-";
                    txtportofloading.Text = dtreport.Rows[0]["PORTOFLOADING"].ToString();
                    txtportofdes.Text = dtreport.Rows[0]["SHIPMODE"].ToString();
                    txtpaymentterms.Text = dtreport.Rows[0]["portofdestination"].ToString();
                    txthscode.Text = dtreport.Rows[0]["HSCODENUMBER"].ToString();
                    txtcontainerno.Text = dtreport.Rows[0]["containerno"].ToString();
                    txtbankname.Text = dtreport.Rows[0]["BANKNAME"].ToString();
                    txtawbno.Text = dtreport.Rows[0]["AWBNO"].ToString();
                    txtaddress.Text = dtreport.Rows[0]["BANKADDRESS"].ToString();
                    txtacno.Text = dtreport.Rows[0]["ACCOUNTNO"].ToString();
                    PNLVIEW.Visible = true;
                }

            }
            else if (e.ColumnIndex == gvaccountview.Columns["btnpack"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataSet dtreport = new DataSet();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                string _invoiceno = (gvaccountview["INVOICENO", e.RowIndex].Value.ToString());
                dtreport = bal.invoicebasepackinglist1("invoicebasepackinglist", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
                DataSet dtreport1 = bal.invoicebasepackinglist1("getsummarylistbyinvoiceno", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
                //getsummarylistbyinvoicenoFARAHONY
                if (dtreport.Tables[0].Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    if (cmbinvoiceoption.Text == "MATALENANDFARAH INVOICE")
                    {
                        dtreport1 = bal.invoicebasepackinglist1("getsummarylistbyinvoicenoFARAHONY", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));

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
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.getinvoicedetailsbyinvoiceno("getinvoicedetailsbyinvoiceno1", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;

                    //rptViewer r = new rptViewer();
                    //r.View_Report_PONO_ACCOUNT("invoicewisepackinglist", "", dtreport, "p");
                    //r.Show();



                    if (cmbinvoiceoption.Text == "IGG INVOICE")
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report_PONO_ACCOUNT("IGGACCOUNTINVOICE", "", dtreport, "p");
                        r.Show();

                    }
                    else
                    {
                        if (dtreport.Rows[0]["shipmode"].ToString() == "AIR")
                        {
                            //ASOS
                            //TOPMAN/ARCD

                            if (cmbinvoiceoption.Text == "TOPMAN/ARCD")
                            {
                                if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNT"].ToString()) > 0)
                                {
                                    dtreport = bal.checklist_pomislist111("TPMAIRCOSTINVOICELIST", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
                                    
                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("TOPMANWITHDISCOUNT_AIR", "", dtreport, "p");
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

                            else if (cmbinvoiceoption.Text == "ASOS")
                            {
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

                                if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("FARAHANDMATALENDISCOUNT_AIR", "", dtreport, "p");
                                    r.Show();
                                }
                                else
                                {
                                    dtreport = bal.checklist_pomislist111("farahinvoiceformat_spl", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));
              

                                    rptViewer r = new rptViewer();
                                    //r.View_Report_PONO_ACCOUNT("FARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                    r.View_Report_PONO_ACCOUNT("NewFARAHMATALENWITHOUTDISCOUNT_AIR", "", dtreport, "p");
                                    r.Show();
                                }
                            }
                        }




                        if (dtreport.Rows[0]["shipmode"].ToString() == "SEA")
                        {

                            if (cmbinvoiceoption.Text == "TOPMAN/ARCD")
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

                            else if (cmbinvoiceoption.Text == "ASOS")
                            {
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

                                if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("FARAHANDMATALENDISCOUNT_SEA", "", dtreport, "p");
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
                        else if (dtreport.Rows[0]["shipmode"].ToString() == "ROAD")
                        {
                            dtreport = bal.getinvoicedetailsbyinvoiceno("landmarksp_getinvoicedetails", (gvaccountview["INVOICENO", e.RowIndex].Value.ToString()));


                            if (cmbinvoiceoption.Text.Trim() == "LANDMARK INVOICE")
                            {

                                if (Convert.ToDecimal(dtreport.Rows[0]["DISCOUNTVALUE"].ToString()) > 0)
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("Copy of SPAEINVOICEPRINT", "", dtreport, "p");
                                    r.Show();
                                }
                                else
                                {
                                    rptViewer r = new rptViewer();
                                    r.View_Report_PONO_ACCOUNT("Copy of SPAEINVOICEPRINT", "", dtreport, "p");
                                    r.Show();
                                }
                            }
                        }
                    }
                }

                this.Text = "ACCOUNT INVOICE VIEW";
                this.Enabled = true;
            }


            //print_accountinginvoicebase
        }

        private void getpackinglist(string _invoiceno, int _poid, string _color)
        {
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = bal.getfinalqty_cuttingdept_waist("getfinalqty_cuttingdept_waist", Convert.ToInt32(_poid), _invoiceno);
            if (dtwaist.Rows.Count > 0)
            {

                dc1 = new DataColumn("SIZE", typeof(string));
                dc32 = new DataColumn("TYPE", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dc32);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString().ToUpper(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);

                GVSIZEWISESUMMARY.DataSource = dt;

                dtinseam = bal.getfinalqty_cuttingdept_waist("getfinalqty_cuttingdept_inseam", Convert.ToInt32(_poid), _invoiceno);

                //END OF WAIST DISPLAYED
                if (dtinseam.Rows.Count > 0)
                {
                    for (int k1 = 0; k1 < dtinseam.Rows.Count; k1++)
                    {
                        dtinseamwiseqty = bal.TABLEFORMATE_PCKINGLIST("TABLEFORMATE_PCKINGLIST", _poid, _invoiceno, dtinseam.Rows[k1]["inseam"].ToString());

                        Int32 _sum = 0;

                        DataRow dr = dt.NewRow();
                        dr[0] = dtinseam.Rows[k1]["inseam"].ToString();
                        if (dtinseamwiseqty.Rows.Count > 0)
                        {
                            int m1 = 1;
                            dr[1] = "CUT_QTY";

                            for (m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = GVSIZEWISESUMMARY.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                dr[mx] = dtinseamwiseqty.Rows[m1 - 1]["CUT_QTY"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["CUT_QTY"].ToString());
                            }
                            //dr[m1 + 1] = _sum;

                        }


                        //dr[k + 1] = "TOTAL";
                        dr["TOTAL"] = _sum;
                        dt.Rows.Add(dr);

                        GVSIZEWISESUMMARY.DataSource = dt;
                        DataRow dr1 = dt.NewRow();

                        _sum = 0;

                        //dr[0] = inseamwiseqty[k].inseam;
                        dr1[0] = dtinseam.Rows[k1]["inseam"].ToString();
                        if (dtinseamwiseqty.Rows.Count > 0)
                        {

                            dr1[1] = "PACKED_QTY";

                            for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = GVSIZEWISESUMMARY.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                dr1[mx] = dtinseamwiseqty.Rows[m1 - 1]["PACKED_QTY"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["PACKED_QTY"].ToString());

                            }
                            //dr[m1 + 1] = _sum;

                        }


                        //dr[k + 1] = "TOTAL";
                        dr1["TOTAL"] = _sum;
                        dt.Rows.Add(dr1);

                        DataRow dr11 = dt.NewRow();


                        _sum = 0;

                        //dr[0] = inseamwiseqty[k].inseam;
                        dr11[0] = dtinseam.Rows[k1]["inseam"].ToString();
                        if (dtinseamwiseqty.Rows.Count > 0)
                        {

                            dr11[1] = "EX/[-SH]]";

                            for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = GVSIZEWISESUMMARY.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                dr11[mx] = dtinseamwiseqty.Rows[m1 - 1]["BALQTY"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["BALQTY"].ToString());
                            }
                        }

                        //dr[k + 1] = "TOTAL";
                        dr11["TOTAL"] = _sum;
                        dt.Rows.Add(dr11);
                    }

                    GVSIZEWISESUMMARY.DataSource = dt;
                    //final = dt;
                    for (int ks = 0; ks < GVSIZEWISESUMMARY.Columns.Count - 1; ks++)
                    {
                        GVSIZEWISESUMMARY.Columns[ks].Width = 50;
                    }
                    GVSIZEWISESUMMARY.Columns["TYPE"].Width = 90;
                    Common.gridcolor1(GVSIZEWISESUMMARY);
                    panel2.Visible = true;
                    panel2.BringToFront();
                    PNLVIEW.Visible = true;

                }
            }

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
                    dt = balacc.accountinvoice_view("accountinvoice_view");
                    if (dt.Rows.Count > 0)
                    {
                        DataView dv11_1 = new DataView();
                        dv11_1 = dt.DefaultView;
                        dv11_1.RowFilter = "INVOICENO='" + TXTSEARCHINVOICENO.Text.Trim().ToUpper() + "'";
                        dt = dv11_1.ToTable();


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

        private void TXTSEARCHINVOICENO_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
