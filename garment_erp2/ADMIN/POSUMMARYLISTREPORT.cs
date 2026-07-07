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
    public partial class POSUMMARYLISTREPORT : Form
    {
        DataTable merge = new DataTable();
        public POSUMMARYLISTREPORT()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
        public void getbasicdetailsbyids()
        {

            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = null;

            //dt = bal.getbomitemlistbyid("getbasicdetailsbyids", Convert.ToInt32(txtsearchbooking.Text), Common.UserID);
            dt = bal.getbomitemlistbyid_powise("getbasicdetailsbyids", Convert.ToInt32(txtsearchbooking.Text), Common.UserID);

            if (dt.Rows.Count > 0)
            {
                lblbrandname.Text = dt.Rows[0]["brandname"].ToString();
                lbletno.Text = dt.Rows[0]["etno"].ToString();
                lblproductname.Text = dt.Rows[0]["productname"].ToString();
                lblregisterdate.Text = dt.Rows[0]["date"].ToString();
                lblseason.Text = dt.Rows[0]["season"].ToString();
                lblusername.Text = dt.Rows[0]["username"].ToString();
            }
        }
        public void getpocontrolchartlist()
        {
            //merge = new DataTable();
            //DataTable dt = new DataTable();
            //BAL_booking bal = new BAL_booking();
            //dt = null;
            //DataTable dt2 = new DataTable();
            //GVDELEVERIES.Columns.Clear();
            //dt2 = null;

            //DataTable dt3 = new DataTable();
            //dt3 = null;

            //DataTable dt2_SUM = new DataTable();
            //dt2_SUM = null;
            //dt2 = bal.getallrollpowise("GETCUTQTYBYPONO", txtsearchbooking.Text.Trim());
            ////FABRICISSUEDBYPONOANDCOLOR
            //if (dt2.Rows.Count > 0)
            //{
            //    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            //    GVDELEVERIES.Columns.Add(btn);
            //    btn.HeaderText = "CUTTING REPORT";
            //    btn.Text = "CUTTIN";
            //    btn.Name = "btncuttingreport";
            //    btn.UseColumnTextForButtonValue = true;

            //    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            //    GVDELEVERIES.Columns.Add(btn1);
            //    btn1.HeaderText = "PACKING REPORT";
            //    btn1.Text = "PACKING";
            //    btn1.Name = "btnpackingreport";
            //    btn1.UseColumnTextForButtonValue = true;

            //    GVDELEVERIES.DataSource = dt2;
            //    GVDELEVERIES.Columns["STYLEORDERITEMID"].Visible = false;
            //    GVDELEVERIES.Columns["STATUS"].Width = 50;
            //    GVDELEVERIES.Columns["PONO"].Width = 50;
            //    GVDELEVERIES.Columns["FCY NAME"].Width = 50;
            //    GVDELEVERIES.Columns["PO QTY"].Width = 35;
            //    GVDELEVERIES.Columns["PACK QTY"].Width = 35;
            //    GVDELEVERIES.Columns["CUT QTY"].Width = 35;
            //    GVDELEVERIES.Columns["BAL QTY"].Width = 35;

            //    Common.gridcolor2(GVDELEVERIES);
            //    for (int i = 0; i < dt2.Rows.Count; i++)
            //    {
            //        dt = bal.GETCUTTINGLAYQTYREPORTBYPONOANDMARKERID("GETCUTTINGLAYQTYREPORTBYPONOANDMARKERID", txtsearchbooking.Text.Trim(), (dt2.Rows[i]["color"].ToString()), Convert.ToInt32(dt2.Rows[i]["markerid"].ToString()));
            //        dt3 = bal.FABRICISSUEDBYPONOANDCOLOR("FABRICISSUEDBYPONOANDCOLOR", txtsearchbooking.Text.Trim(), (dt2.Rows[i]["color"].ToString()), (dt2.Rows[i]["ETFNO"].ToString()));
            //        if (dt3.Rows.Count > 0)
            //        {
            //            dt2_SUM = bal.GETCUTTINGLAYQTYREPORTBYPONOANDMARKERID_SUM("GETCUTTINGLAYQTYREPORTBYPONOANDMARKERID_SUM", txtsearchbooking.Text.Trim(), (dt2.Rows[i]["color"].ToString()), Convert.ToInt32(dt2.Rows[i]["markerid"].ToString()));

            //            if (dt.Rows.Count > 0)
            //            {
            //                DataRow dr_FB = dt.NewRow();
            //                dr_FB[1] = "FABRIC ISSUED QTY";
            //                dr_FB[2] = dt3.Rows[0][1].ToString();
            //                dr_FB[3] = dt3.Rows[0][2].ToString();

            //                DataRow dr = dt.NewRow();
            //                dr[1] = dt2_SUM.Rows[0][0].ToString();
            //                dr[8] = dt2_SUM.Rows[0][1].ToString();
            //                dr[9] = dt2_SUM.Rows[0][2].ToString();

            //                DataRow dr1 = dt.NewRow();
            //                dr1[1] = "MARKERCONSUPTION";
            //                dr1[8] = decimal.Round((Convert.ToDecimal(dt2_SUM.Rows[0][1].ToString()) / Convert.ToDecimal(dt2_SUM.Rows[0][2].ToString())), 2);

            //                DataRow dr2 = dt.NewRow();
            //                dr2[1] = "CUTTING CONSUP.";
            //                dr2[8] = decimal.Round((Convert.ToDecimal(Convert.ToDecimal(dt3.Rows[0]["ISSUED QTY"].ToString()) / Convert.ToDecimal(dt2.Rows[i]["CUT QTY"].ToString()))), 2);

            //                DataRow dr3 = dt.NewRow();
            //                dr3[1] = "SHIPMENT CONSUP.";
            //                dr3[8] = "0";
            //                if (dt2.Rows[i]["PACK QTY"].ToString() != "")
            //                {
            //                    if (Convert.ToDecimal(dt2.Rows[i]["PACK QTY"].ToString()) != 0)
            //                    {
            //                        dr3[8] = decimal.Round((Convert.ToDecimal(Convert.ToDecimal(dt3.Rows[0]["ISSUED QTY"].ToString()) / Convert.ToDecimal(dt2.Rows[i]["PACK QTY"].ToString()))), 2);
            //                    }
            //                }
            //                dt.Rows.Add(dr);
            //                dt.Rows.Add(dr_FB);
            //                dt.Rows.Add(dr1);
            //                dt.Rows.Add(dr2);
            //                dt.Rows.Add(dr3);
            //                merge.Merge(dt);

            //                GVPOCONTROLCHART.DataSource = merge;

            //                Common.gridcolor2(GVPOCONTROLCHART);
            //            }
            //        }
            //        else
            //        {
            //            MessageBox.Show("FABRIC ISSUED DETAILS NOT FOUND..!");
            //            txtsearchbooking.Focus();
            //        }
            //    }

            //}

            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            //getpocontrolchartlist1
            //DataTable dtcheck = new DataTable();
            //dtcheck = balacc.getpocontrolchartlist("checkcuttingmenually", txtsearchbooking.Text.Trim());
            //if (dtcheck.Rows.Count > 0)
            //{
            //    dt = balacc.getpocontrolchartlist("getpocontrolchartlist", txtsearchbooking.Text.Trim());
            //}
            //else {

            dt = balacc.getpocontrolchartlist("getpocontrolchartprintoption1111", txtsearchbooking.Text.Trim());
            //}
            DataTable dt1 = new DataTable();
            dt1 = balacc.getpocontrolchartlist("GETSTYLEDETAILS", txtsearchbooking.Text.Trim());

            DataTable dt11 = new DataTable();
            dt11 = balacc.getpocontrolchartlist("GETBUYUSAGECOST", txtsearchbooking.Text.Trim());

            if (dt.Rows.Count > 0)
            {
                GVPOCONTROLCHART.Columns.Clear();
                GVDELEVERIES.DataSource = dt1;
                LBLFBISSUEDQTY.Text = dt.Rows[0]["FBISSUEDQTY"].ToString();
                lblcostusage.Text = "0";
                if (dt11.Rows.Count > 0)
                {
                    lblcostusage.Text = dt11.Rows[0][0].ToString();
                }
                GVPOCONTROLCHART.DataSource = dt;

                Common.gridcolor2(GVPOCONTROLCHART);
                Common.gridcolor2(GVDELEVERIES);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                GVPOCONTROLCHART.Columns.Add(btn);
                btn.HeaderText = "BALPCSLIST";
                btn.Text = "BALPCSLIST";
                btn.Name = "btnbalpcslist";
                btn.UseColumnTextForButtonValue = true;


                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                GVPOCONTROLCHART.Columns.Add(btn1);
                btn1.HeaderText = "DELEVER DETAILS";
                btn1.Text = "DETAILS";
                btn1.Name = "btnbalpcslist1";
                btn1.UseColumnTextForButtonValue = true;

                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

                GVPOCONTROLCHART.Columns.Add(btn11);
                btn11.HeaderText = "SIZE CHART";
                btn11.Text = "DETAILS";
                btn11.Name = "btnbalpcslist11";
                btn11.UseColumnTextForButtonValue = true;

                DataGridViewButtonColumn btn111 = new DataGridViewButtonColumn();

                GVPOCONTROLCHART.Columns.Add(btn111);
                btn111.HeaderText = "PRINT";
                btn111.Text = "PRINT";
                btn111.Name = "btnbalpcslist111";
                btn111.UseColumnTextForButtonValue = true;


            }

        }
        private void btnsearch_Click(object sender, EventArgs e)
        {
            getbasicdetailsbyids();
            getpocontrolchartlist();

        }

        private void txtsearchbooking_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getbasicdetailsbyids();
                getpocontrolchartlist();
            }
        }

        private void GVPOCONTROLCHART_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        public void TableFormate_packingqty(string _pono, string _color, Int32 _markerid)
        {
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_waist", Convert.ToInt32(_markerid), _pono, _color);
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

                gvfinalcuttingreport.DataSource = dt;

                dtinseam = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_inseam", Convert.ToInt32(_markerid), _pono, _color);

                //END OF WAIST DISPLAYED
                if (dtinseam.Rows.Count > 0)
                {
                    for (int k1 = 0; k1 < dtinseam.Rows.Count; k1++)
                    {
                        dtinseamwiseqty = bal.TABLEFORMATE_PCKINGLIST("TABLEFORMATE_PCKINGLIST", (_pono), _color, dtinseam.Rows[k1]["inseam"].ToString(), Convert.ToInt32(_markerid));


                        Int32 _sum = 0;

                        DataRow dr = dt.NewRow();
                        dr[0] = dtinseam.Rows[k1]["inseam"].ToString();
                        if (dtinseamwiseqty.Rows.Count > 0)
                        {
                            int m1 = 1;
                            dr[1] = "FINAL QTY";

                            for (m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                dr[mx] = dtinseamwiseqty.Rows[m1 - 1]["fnlqty"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["fnlqty"].ToString());
                            }
                            //dr[m1 + 1] = _sum;

                        }


                        //dr[k + 1] = "TOTAL";
                        dr["TOTAL"] = _sum;
                        dt.Rows.Add(dr);

                        gvfinalcuttingreport.DataSource = dt;
                        DataRow dr1 = dt.NewRow();

                        _sum = 0;

                        //dr[0] = inseamwiseqty[k].inseam;
                        dr1[0] = dtinseam.Rows[k1]["inseam"].ToString();
                        if (dtinseamwiseqty.Rows.Count > 0)
                        {

                            dr1[1] = "PACKED QTY";

                            for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                dr1[mx] = dtinseamwiseqty.Rows[m1 - 1]["pckedqty"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["pckedqty"].ToString());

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

                            dr11[1] = "[+/-]";

                            for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                dr11[mx] = dtinseamwiseqty.Rows[m1 - 1]["balqty"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["balqty"].ToString());
                            }
                        }

                        //dr[k + 1] = "TOTAL";
                        dr11["TOTAL"] = _sum;
                        dt.Rows.Add(dr11);
                    }

                    gvfinalcuttingreport.DataSource = dt;
                    //final = dt;
                    for (int ks = 0; ks < gvfinalcuttingreport.Columns.Count - 1; ks++)
                    {
                        gvfinalcuttingreport.Columns[ks].Width = 50;
                    }
                    gvfinalcuttingreport.Columns["TYPE"].Width = 90;
                    Common.gridcolor1(gvfinalcuttingreport);
                }
            }
        }

        private void POSUMMARYLISTREPORT_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }
        private void getpocontrolchart_GRADE(Int32 _markerid, string _pono, string _color)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvgrade.DataSource = dt;
            dt = bal.DISPLYPOCONTROLCHART("DISPLYPOCONTROLCHART", Convert.ToInt32(_markerid), _pono, _color);
            if (dt.Rows.Count > 0)
            {
                gvgrade.DataSource = dt;
                gvgrade.Columns[0].Visible = false;
                gvgrade.Columns[1].Visible = false;
                gvgrade.Columns[2].Visible = false;
                gvgrade.Columns["SIZE"].Width = 50;
                gvgrade.Columns["qty"].Width = 50;
                gvgrade.Columns["TYPE"].Width = 85;
                Common.gridcolor2(gvgrade);
                pnlcuttingreport.Visible = true;
            }

            gettablepocontrolchart_GRADING(_markerid, _pono, _color);


        }
        public void gettablepocontrolchart_GRADING(Int32 _MID, string _PONO, string _COLOR)
        {
            pnlcuttingreport.Visible = true;
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamqty = new DataTable();

            int i = 0;

            DataTable dt = new DataTable();
            dt = new DataTable();


            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();
            BAL_booking bal1 = new BAL_booking();
            dt = new DataTable();
            //BAL_booking bal = new BAL_booking();
            //DataTable dtwaist = new DataTable();
            //DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            dtwaist = bal.GETPOCONTROLCHART_SIZE("GETPOCONTROLCHART_SIZE", _PONO.ToUpper(), _COLOR.Trim(), Convert.ToInt32(_MID));
            if (dtwaist.Rows.Count > 0)
            {

                dc1 = new DataColumn("SIZE", typeof(string));
                dc32 = new DataColumn("TYPE", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dc32);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["SIZE"].ToString().ToUpper(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);

                gvgrade.DataSource = dt;


                Int32 _sum = 0;



                DataTable dt_grand = bal1.DISPLYPOCONTROLCHART("DISPLYPOCONTROLCHART", Convert.ToInt32(_MID), _PONO, _COLOR);

                DataTable dt_grandLIST = bal1.DISPLYPOCONTROLCHART1("GETPOCONTROLCHART_SIZE_GRADLIST", Convert.ToInt32(_MID), _PONO, _COLOR);

                for (int k = 0; k < dt_grandLIST.Rows.Count; k++)
                {
                    DataTable dt_grandLISTQTY = bal.DISPLYPOCONTROLCHART_NEW("DISPLYPOCONTROLCHART_NEW", _PONO, _COLOR, Convert.ToInt32(_MID), dt_grandLIST.Rows[k]["TYPE"].ToString());
                    DataRow GOODS_PCS = dt.NewRow();
                    GOODS_PCS[1] = dt_grandLIST.Rows[k]["TYPE"].ToString();

                    for (int m1 = 1; m1 <= dt_grandLISTQTY.Rows.Count; m1++)
                    {
                        int mx = 0;
                        mx = gvgrade.Columns[dt_grandLISTQTY.Rows[m1 - 1]["size"].ToString().Trim()].Index;
                        GOODS_PCS[mx] = dt_grandLISTQTY.Rows[m1 - 1]["QTY"].ToString();
                        _sum = _sum + Convert.ToInt32(dt_grandLISTQTY.Rows[m1 - 1]["QTY"].ToString());
                    }
                    dt.Rows.Add(GOODS_PCS);
                }

                gvgrade.DataSource = dt;
                for (int ks = 0; ks < gvgrade.Columns.Count - 1; ks++)
                {
                    gvgrade.Columns[ks].Width = 50;
                }
                gvgrade.Columns[1].Width = 100;

                Common.gridcolor1(gvgrade);
            }

        }
        private void RBTPOCONTROLCHART_CheckedChanged(object sender, EventArgs e)
        {

        }
        public void gettableformatesize_finalcuttingreport(Int32 _markerid, string _pono, string _color)
        {
            pnlcuttingreport.Visible = true;
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_waist", Convert.ToInt32(_markerid), _pono, _color.Trim());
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

                gvfinalcuttingreport.DataSource = dt;

                dtinseam = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_inseam", Convert.ToInt32(_markerid), _pono, _color.Trim());

                //END OF WAIST DISPLAYED
                if (dtinseam.Rows.Count > 0)
                {
                    for (int k1 = 0; k1 < dtinseam.Rows.Count; k1++)
                    {
                        dtinseamwiseqty = bal.GETPACKINGLISTbyhitidandponoinseamANDCOLOR("getfinalqty_cuttingdept", _markerid, _pono, dtinseam.Rows[k1]["inseam"].ToString(), _color.Trim());


                        Int32 _sum = 0;

                        DataRow dr = dt.NewRow();
                        dr[0] = dtinseam.Rows[k1]["inseam"].ToString();
                        if (dtinseamwiseqty.Rows.Count > 0)
                        {
                            int m1 = 1;
                            dr[1] = "ORDERQTY";

                            for (m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                dr[mx] = dtinseamwiseqty.Rows[m1 - 1]["totalorderqty"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["totalorderqty"].ToString());
                            }
                            //dr[m1 + 1] = _sum;

                        }


                        //dr[k + 1] = "TOTAL";
                        dr["TOTAL"] = _sum;
                        dt.Rows.Add(dr);

                        gvfinalcuttingreport.DataSource = dt;
                        DataRow dr1 = dt.NewRow();

                        _sum = 0;

                        //dr[0] = inseamwiseqty[k].inseam;
                        dr1[0] = dtinseam.Rows[k1]["inseam"].ToString();
                        if (dtinseamwiseqty.Rows.Count > 0)
                        {

                            dr1[1] = "CUT QTY";

                            for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                dr1[mx] = dtinseamwiseqty.Rows[m1 - 1]["totalcutqty"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["totalcutqty"].ToString());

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

                            dr11[1] = "[+/-]";

                            for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                dr11[mx] = dtinseamwiseqty.Rows[m1 - 1]["+/-"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["+/-"].ToString());
                            }
                        }


                        //dr[k + 1] = "TOTAL";
                        dr11["TOTAL"] = _sum;
                        dt.Rows.Add(dr11);
                    }

                    gvfinalcuttingreport.DataSource = dt;
                    //final = dt;
                    for (int ks = 0; ks < gvfinalcuttingreport.Columns.Count - 1; ks++)
                    {
                        gvfinalcuttingreport.Columns[ks].Width = 50;
                    }
                    gvfinalcuttingreport.Columns["TYPE"].Width = 90;
                    Common.gridcolor1(gvfinalcuttingreport);
                }
            }
        }
        private void GVDELEVERIES_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //BAL_booking bal = new BAL_booking();

            //if (e.ColumnIndex == GVDELEVERIES.Columns["btncuttingreport"].Index && e.RowIndex >= 0)
            //{
            //    //gvmerchbuyerenquirylist.DataSource = null;
            //    Int32 _markerid = 0;
            //    _markerid = Convert.ToInt32(GVDELEVERIES["markerid", e.RowIndex].Value.ToString());

            //    string _pono = string.Empty;
            //    _pono = (GVDELEVERIES["pono", e.RowIndex].Value.ToString());

            //    string _color = string.Empty;
            //    _color = (GVDELEVERIES["color", e.RowIndex].Value.ToString());

            //    gettableformatesize_finalcuttingreport(_markerid, _pono, _color);

            //}

            //else if (e.ColumnIndex == GVDELEVERIES.Columns["btnpackingreport"].Index && e.RowIndex >= 0)
            //{
            //    //gvmerchbuyerenquirylist.DataSource = null;
            //    Int32 _markerid = 0;
            //    _markerid = Convert.ToInt32(GVDELEVERIES["markerid", e.RowIndex].Value.ToString());

            //    string _pono = string.Empty;
            //    _pono = (GVDELEVERIES["pono", e.RowIndex].Value.ToString());

            //    string _color = string.Empty;
            //    _color = (GVDELEVERIES["color", e.RowIndex].Value.ToString());
            //    pnlcuttingreport.Visible = true;
            //    TableFormate_packingqty(_pono, _color, _markerid);
            //    getpocontrolchart_GRADE(_markerid, _pono, _color);
            //}
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlcuttingreport.Visible = false;
        }

        private void GVDELEVERIES_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVPOCONTROLCHART_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVPOCONTROLCHART.Columns["btnbalpcslist"].Index && e.RowIndex >= 0)
            {
                Int32 _markerid = 0;
                //_markerid = Convert.ToInt32(GVPOCONTROLCHART["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (GVPOCONTROLCHART["pono", e.RowIndex].Value.ToString());

                string _color = string.Empty;
                _color = (GVPOCONTROLCHART["color", e.RowIndex].Value.ToString());
                getpocontrolchart_GRADE(_markerid, _pono, _color);

            }
            if (e.ColumnIndex == GVPOCONTROLCHART.Columns["btnbalpcslist1"].Index && e.RowIndex >= 0)
            {
                Int32 _markerid = 0;
                //_markerid = Convert.ToInt32(GVPOCONTROLCHART["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (GVPOCONTROLCHART["pono", e.RowIndex].Value.ToString());

                string _color = string.Empty;
                _color = (GVPOCONTROLCHART["color", e.RowIndex].Value.ToString());
                invoicewisedeleverylist(_pono, _color);

            }

            if (e.ColumnIndex == GVPOCONTROLCHART.Columns["btnbalpcslist11"].Index && e.RowIndex >= 0)
            {
                Int32 _markerid = 0;
                //_markerid = Convert.ToInt32(GVPOCONTROLCHART["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (GVPOCONTROLCHART["pono", e.RowIndex].Value.ToString());

                string _color = string.Empty;
                _color = (GVPOCONTROLCHART["color", e.RowIndex].Value.ToString());
                GETSIZEBREAKUPLISTBYPONO(_pono, _color);

            }

            if (e.ColumnIndex == GVPOCONTROLCHART.Columns["btnbalpcslist111"].Index && e.RowIndex >= 0)
            {
                Int32 _markerid = 0;
                //_markerid = Convert.ToInt32(GVPOCONTROLCHART["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (GVPOCONTROLCHART["pono", e.RowIndex].Value.ToString());

                string _color = string.Empty;
                _color = (GVPOCONTROLCHART["color", e.RowIndex].Value.ToString());

                Int32 _lpono = 0;
                if (DialogResult.Yes == MessageBox.Show("You want to Print PO CONTROL CHART?", "PO CONTROL CHART?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    this.Text = "     [Searching Please Wait...]    ";
                    this.Enabled = false;
                    System.Data.DataTable dtreport = new System.Data.DataTable();

                    bal_add_accountinvoice bal = new bal_add_accountinvoice();
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    DataTable dtPOCONTROL = new DataTable();
                    DataTable dtGRADE = new DataTable();
                    Int32 i = 0;
                    //dtreport = dtmain;

                    Int32 _lpoitemid = 0;

                    dtPOCONTROL = bal.INVOICEDETAILSBYPONO("getpocontrolchartprintoption1", _pono, _color);

                    dtGRADE = bal.INVOICEDETAILSBYPONO("getpocontrolgradeprint", _pono, _color);

                    DataTable INVOICEQTY = bal.INVOICEDETAILSBYPONO("INVOICEDETAILSBYPONO", _pono, _color);
                    DataTable SZQTY = bal.INVOICEDETAILSBYPONO("GETSIZEBREAKUPLISTBYPONO", _pono, _color);
                    DataTable SZQTY1 = bal.GetPowiseandColorWiseReserveQty("GetPowiseandColorWiseReserveQty", _pono, _color);

                    if (dtPOCONTROL.Rows.Count > 0)
                    {
                        this.Enabled = true;
                        rptViewer r = new rptViewer();
                        //dtGRADE.Merge(SZQTY);
                        //dtPOCONTROL.Merge(dtGRADE);
                        //dtPOCONTROL.Merge(INVOICEQTY);

                        //r.View_Report_PONO11_POREPORT1("Copy (2) of POCONTROLCHARTLIST", "", dtPOCONTROL, "L");
                        //r.View_Report_PONO11_POREPORT("Copy (2) of POCONTROLCHARTLIST", "", dtGRADE, "L");
                        //r.View_Report_PONO11_POREPORT("Copy (2) of POCONTROLCHARTLIST", "", INVOICEQTY, "L");
                        //r.View_Report_PONO11_POREPORT("Copy (2) of POCONTROLCHARTLIST", "", SZQTY, "L");
                        r.View_Report_PONO11_POREPORT1("POCONTROLCHARTLIST", "", dtPOCONTROL, "L", INVOICEQTY, SZQTY, dtGRADE, SZQTY1);
                        //r.Show();

                        //if (dtGRADE.Rows.Count > 0)
                        //{
                        //    rptViewer r1 = new rptViewer();
                        //    r1.View_Report_PONO("Copy of POCONTROLCHARTLIST", "", dtGRADE, "L");
                        //    r1.Show();

                        //}


                        //r.View_Report_PONO11_POREPORT("POCONTROLCHARTLIST", "", dtPOCONTROL, "L", dtGRADE);
                        r.Show();

                    }
                    else
                    {
                        this.Enabled = true;
                        this.Text = "PO CONTROL CHART";
                        MessageBox.Show("Details Not Found...!");
                    }

                }

            }


        }

        private void GETSIZEBREAKUPLISTBYPONO(string _pono, string _color)
        {
            gvgrade.Columns.Clear();
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            bal_add_accountinvoice balm = new bal_add_accountinvoice();
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = balm.INVOICEDETAILSBYPONO("onlysizeGETSIZEBREAKUPLISTBYPONO", _pono, _color);

            if (dtwaist.Rows.Count > 0)
            {

                dc1 = new DataColumn("SIZE", typeof(string));
                dc32 = new DataColumn("TYPE", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dc32);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["size"].ToString().ToUpper(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                Int32 ttlsizeqty = 0;
                DataRow dr_POQTY = dt.NewRow();

                dc31 = new DataColumn("TOTAL", typeof(string));
                dt.Columns.Add(dc31);
                gvgrade.DataSource = dt;

                DataTable newdt11 = new DataTable();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                newdt11 = balacc.INVOICEDETAILSBYPONO("GETSIZEBREAKUPLISTBYPONO", _pono, _color);

                Int32 _sum = 0;
                dr_POQTY["TYPE"] = "ORDQTY";
                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = gvgrade.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;

                    ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["ORDQTY"].ToString());
                    dr_POQTY[mx] = ttlsizeqty.ToString();

                    _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["ORDQTY"].ToString());

                }
                dr_POQTY["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY);
                gvgrade.DataSource = dt;
                Common.gridcolor2(gvgrade);


                _sum = 0;
                DataRow dr_POQTY1 = dt.NewRow();
                dr_POQTY1["TYPE"] = "PO_QTY";

                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = gvgrade.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;

                    ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["PO_QTY"].ToString());
                    dr_POQTY1[mx] = ttlsizeqty.ToString();

                    _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["PO_QTY"].ToString());

                }
                dr_POQTY1["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY1);
                gvgrade.DataSource = dt;
                Common.gridcolor2(gvgrade);



                _sum = 0;
                DataRow dr_POQTY11 = dt.NewRow();
                dr_POQTY11["TYPE"] = "CUT_Qty";

                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = gvgrade.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;

                    ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["CUT_Qty"].ToString());
                    dr_POQTY11[mx] = ttlsizeqty.ToString();

                    _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["CUT_Qty"].ToString());

                }
                dr_POQTY11["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY11);
                gvgrade.DataSource = dt;
                Common.gridcolor2(gvgrade);



                _sum = 0;
                DataRow dr_POQTY111 = dt.NewRow();
                dr_POQTY111["TYPE"] = "SHIPQTY";

                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = gvgrade.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;

                    ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["Packed_Qty"].ToString());
                    dr_POQTY111[mx] = ttlsizeqty.ToString();

                    _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["Packed_Qty"].ToString());

                }
                dr_POQTY111["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY111);
                gvgrade.DataSource = dt;
                Common.gridcolor2(gvgrade);

                _sum = 0;
                DataRow dr_POQTY1111 = dt.NewRow();
                dr_POQTY1111["TYPE"] = "BALQTY";

                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = gvgrade.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;

                    ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["BAL"].ToString());
                    dr_POQTY1111[mx] = ttlsizeqty.ToString();

                    _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["BAL"].ToString());

                }
                dr_POQTY1111["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY1111);
                gvgrade.DataSource = dt;
                Common.gridcolor2(gvgrade);
                pnlcuttingreport.Visible = true;

            }
            for (int ks = 0; ks < gvgrade.Columns.Count - 1; ks++)
            {
                gvgrade.Columns[ks].Width = 50;
            }
            //gvgrade.Columns["TYPE"].Width = 90;
            foreach (DataGridViewRow dr1111111 in gvgrade.Rows)
            {
                dr1111111.Height = 40;
            }
            Common.gridcolor2(gvgrade);
        }

        private void invoicewisedeleverylist(string _pono, string _color)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvgrade.DataSource = dt;
            dt = balacc.INVOICEDETAILSBYPONO("INVOICEDETAILSBYPONO", _pono, _color);
            if (dt.Rows.Count > 0)
            {
                gvgrade.DataSource = dt;
                Int32 _totalinvoiceqty = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _totalinvoiceqty = _totalinvoiceqty + Convert.ToInt32(dt.Rows[i]["SHIPQTY"].ToString());

                }
                DataRow dr = dt.NewRow();
                dr[3] = _totalinvoiceqty.ToString();
                dt.Rows.Add(dr);
                gvgrade.DataSource = dt;
                Common.gridcolor2(gvgrade);
                pnlcuttingreport.Visible = true;
            }



        }

        private void button1_Click(object sender, EventArgs e)
        {
            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("You want to Print PO CONTROL CHART?", "PO CONTROL CHART?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();

                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                DataTable dtPOCONTROL = new DataTable();
                DataTable dtGRADE = new DataTable();
                Int32 i = 0;
                //dtreport = dtmain;

                Int32 _lpoitemid = 0;

                dtPOCONTROL = bal.getpocontrolchartlist("getpocontrolchartprintoption1", txtsearchbooking.Text.Trim());

                dtGRADE = bal.getpocontrolchartlist("getpocontrolgradeprint", txtsearchbooking.Text.Trim());

                if (dtPOCONTROL.Rows.Count > 0)
                {
                    this.Enabled = true;
                    rptViewer r = new rptViewer();
                    dtPOCONTROL.Merge(dtGRADE);
                    //r.View_Report_PONO11_POREPORT("POCONTROLCHARTLIST", "", dtPOCONTROL, "L",);
                    //r.Show();

                    //if (dtGRADE.Rows.Count > 0)
                    //{
                    //    rptViewer r1 = new rptViewer();
                    //    r1.View_Report_PONO("Copy of POCONTROLCHARTLIST", "", dtGRADE, "L");
                    //    r1.Show();

                    //}


                    //r.View_Report_PONO11_POREPORT("POCONTROLCHARTLIST", "", dtPOCONTROL, "L", dtGRADE);
                    r.Show();

                }
                else
                {
                    this.Enabled = true;
                    this.Text = "PO CONTROL CHART";
                    MessageBox.Show("Details Not Found...!");
                }

            }
        }

        private void gvgrade_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
