using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.IO;
using Excel = Microsoft.Office.Interop.Excel;
using System.Globalization;
using System.Threading;

namespace garment_erp2.ADMIN
{
    public partial class NEWBOMFORMATE : Form
    {
        public string _bookitemid = string.Empty;
        StringFormat strFormat; //Used to format the grid rows.
        System.Collections.ArrayList arrColumnLefts = new System.Collections.ArrayList();//Used to save left coordinates of columns
        ArrayList arrColumnWidths = new ArrayList();//Used to save column widths
        int iCellHeight = 0; //Used to get/set the datagridview cell height
        int iTotalWidth = 0; //
        int iRow = 0;//Used as counter
        bool bFirstPage = false; //Used to check whether we are printing first page
        bool bNewPage = false;// Used to check whether we are printing a new page
        int iHeaderHeight = 0;

        DataTable dtmerge_exportexcell = new DataTable();


        public NEWBOMFORMATE()
        {
            InitializeComponent();
        }

        private void btnhitwiseqty_Click(object sender, EventArgs e)
        {

        }

        private void btnhistryofpolist_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtsearchbooking_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dtpto_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtpfrom_ValueChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkseason_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cmbbrandname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbseason_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void chkmerch_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void ddlcmbmerch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataTable totalpartyqty = new System.Data.DataTable();

            if (txtsearchbooking.Text != "")
            {

                //BIND_BOMLIST(Convert.ToInt32(txtsearchbooking.Text));
                getbasicdetailsbyids();
                this.Enabled = true;
                bind_getitemdeleverylist();
                BIND_BOMLIST_new_powise1();



            }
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
                lbltotalqty.Text = dt.Rows[0]["total"].ToString();
                lblusername.Text = dt.Rows[0]["username"].ToString();
            }
        }
        public void bind_getitemdeleverylist()
        {

            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = null;
            GVDELEVERIES.DataSource = null;

            //dt = bal.getbookinglistbyid("getitemdeleverylist", Convert.ToInt32(_BOOKNO));
            dt = bal.getbomitemlistbyid_powise1("getitemdeleverylist", Convert.ToInt32(txtsearchbooking.Text));
            if (dt.Rows.Count > 0)
            {
                GVDELEVERIES.DataSource = dt;

                Common.gridcolor1(GVDELEVERIES);

                GVDELEVERIES.Columns[0].Width = 50;
                GVDELEVERIES.Columns[1].Width = 50;
                GVDELEVERIES.Columns[2].Width = 50;
                GVDELEVERIES.Columns[3].Width = 50;
                GVDELEVERIES.Columns[4].Width = 50;
                GVDELEVERIES.Columns[5].Width = 50;
                GVDELEVERIES.Columns[6].Width = 50;
                GVDELEVERIES.Columns[7].Width = 50;
                GVDELEVERIES.Columns[8].Width = 50;
                GVDELEVERIES.Columns[9].Width = 85;
                GVDELEVERIES.Columns[10].Width = 90;
                GVDELEVERIES.Columns[11].Width = 85;

                foreach (DataGridViewRow row in GVDELEVERIES.Rows)
                {
                    row.Height = 30;
                }

            }
        }
        private void BIND_BOMLIST_new(int _BOOKNO)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            DataColumn dc = new DataColumn("MAIN ITEM", typeof(string));
            DataColumn dc1 = new DataColumn("ITEM DESCRIPTION", typeof(string));
            DataColumn dc2 = new DataColumn("COLOR", typeof(string));
            DataColumn dc3 = new DataColumn("GAR PCS", typeof(string));
            DataColumn dc4 = new DataColumn("CONS.", typeof(string));
            DataColumn dc5 = new DataColumn("ALLOW(%)", typeof(string));
            DataColumn dc6 = new DataColumn("TTL", typeof(string));
            DataColumn dc7 = new DataColumn("REQUIRED QTY", typeof(string));
            DataColumn dc8 = new DataColumn("PURQTY/BAL.REQ.QTY", typeof(string));
            DataColumn dc9 = new DataColumn("UOM", typeof(string));
            DataColumn dc10 = new DataColumn("RESERVE QTY", typeof(string));
            DataColumn dc11 = new DataColumn("EX/[SH]", typeof(string));
            DataColumn dc12 = new DataColumn("STATUS", typeof(string));
            DataColumn dc13 = new DataColumn("LPO NO", typeof(string));
            DataColumn dc14 = new DataColumn("RESERVE ID", typeof(string));
            DataColumn dc15 = new DataColumn("PLACEMENT", typeof(string));
            DataColumn dc16 = new DataColumn("ETA DT", typeof(string));
            DataColumn dc17 = new DataColumn("REMARK", typeof(string));

            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataTable dtN = new System.Data.DataTable();

            dt.Columns.Add(dc);
            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);
            dt.Columns.Add(dc3);
            dt.Columns.Add(dc4);
            dt.Columns.Add(dc5);
            dt.Columns.Add(dc6);
            dt.Columns.Add(dc7);
            dt.Columns.Add(dc8);
            dt.Columns.Add(dc9);
            dt.Columns.Add(dc10);
            dt.Columns.Add(dc11);
            dt.Columns.Add(dc12);
            dt.Columns.Add(dc13);
            dt.Columns.Add(dc14);
            dt.Columns.Add(dc15);
            dt.Columns.Add(dc16);
            dt.Columns.Add(dc17);

            gvbomlist.DataSource = dt;
            System.Data.DataTable dtcategory = new System.Data.DataTable();
            dtcategory = null;

            System.Data.DataTable dtcategoryNAME = new System.Data.DataTable();
            dtcategoryNAME = null;

            System.Data.DataTable dtcategoryNAMELIST = new System.Data.DataTable();
            dtcategoryNAMELIST = null;

            dtcategory = bal.getbookinglistbyid("getcategorylist", Convert.ToInt32(_BOOKNO));
            if (dtcategory.Rows.Count > 0)
            {
                for (int i = 0; i < dtcategory.Rows.Count; i++)
                {
                    DataRow dr = dt.NewRow();
                    dr["MAIN ITEM"] = dtcategory.Rows[i][0].ToString();

                    dt.Rows.Add(dr);

                    // gvbomlist.DataSource = dt;
                    dtcategoryNAME = bal.getbomitemlistbyid("getitemanemlist", Convert.ToInt32(_BOOKNO), Convert.ToInt32(dtcategory.Rows[i]["trimscategoryid"].ToString()));

                    for (int i1 = 0; i1 < dtcategoryNAME.Rows.Count; i1++)
                    {
                        DataRow dr1 = dt.NewRow();
                        dr1["MAIN ITEM"] = dtcategoryNAME.Rows[i1][0].ToString();

                        dt.Rows.Add(dr1);
                        dtcategoryNAMELIST = bal.getbomitemlistbyid("getitemlistwisedetails", Convert.ToInt32(_BOOKNO), Convert.ToInt32(dtcategoryNAME.Rows[i1]["TRIMSSUBCATEGORYID"].ToString()), dtcategory.Rows[i][0].ToString());
                        //dtcategoryNAMELIST = bal.GetPACKINGLIST("getitemlistwisedetails", Convert.ToInt32(_BOOKNO), Convert.ToInt32(dtcategoryNAME.Rows[i1]["TRIMSSUBCATEGORYID"].ToString()), dtcategory.Rows[i][0].ToString());

                        Int32 _totalgarmentpcs = 0;
                        decimal _totalrequredqty = decimal.Zero;
                        decimal _totalreserveqty = decimal.Zero;

                        for (int i11 = 0; i11 < dtcategoryNAMELIST.Rows.Count; i11++)
                        {
                            decimal totalexces = decimal.Zero;
                            decimal _TTREQ_QTY = decimal.Zero;
                            decimal _ttl = decimal.Zero;
                            _ttl = (decimal.Round((Convert.ToDecimal(dtcategoryNAMELIST.Rows[i11]["consuption"].ToString()) * totalexces), 2));
                            if (dtcategoryNAMELIST.Rows[i11]["TOTALREQ.QTY"].ToString() != "")
                            {
                                _TTREQ_QTY = Convert.ToDecimal(dtcategoryNAMELIST.Rows[i11]["TOTALREQ.QTY"].ToString());
                            }

                            if (dtcategoryNAMELIST.Rows[i11]["EXCESS"].ToString() != "")
                            {
                                totalexces = Convert.ToDecimal(Convert.ToDecimal(dtcategoryNAMELIST.Rows[i11]["EXCESS"].ToString()) + Convert.ToDecimal("100.00")) / 100;
                            }
                            else
                            {
                                totalexces = Convert.ToDecimal(Convert.ToDecimal(0) + Convert.ToDecimal("100.00")) / 100;
                            }

                            Int32 _ORDQTYSZQTY = 0;
                            if (dtcategoryNAMELIST.Rows[i11]["ORD QTY /SZ QTY"].ToString() != "")
                            {
                                _ORDQTYSZQTY = Convert.ToInt32(dtcategoryNAMELIST.Rows[i11]["ORD QTY /SZ QTY"].ToString());
                            }
                            DataRow dr11 = dt.NewRow();
                            dr11["ITEM DESCRIPTION"] = dtcategoryNAMELIST.Rows[i11]["ITEM DESCRIPTION"].ToString();
                            dr11["COLOR"] = dtcategoryNAMELIST.Rows[i11]["COLOR"].ToString();
                            dr11["GAR PCS"] = dtcategoryNAMELIST.Rows[i11]["ORD QTY /SZ QTY"].ToString();
                            dr11["CONS."] = dtcategoryNAMELIST.Rows[i11]["consuption"].ToString();
                            dr11["ALLOW(%)"] = dtcategoryNAMELIST.Rows[i11]["EXCESS"].ToString();
                            dr11
                                ["TTL"] = Convert.ToString(decimal.Round((Convert.ToDecimal(dtcategoryNAMELIST.Rows[i11]["consuption"].ToString()) * totalexces), 2));
                            dr11["PURQTY/BAL.REQ.QTY"] = dtcategoryNAMELIST.Rows[i11]["TOTALQTY"].ToString();
                            dr11["REQUIRED QTY"] = dtcategoryNAMELIST.Rows[i11]["TOTALREQ.QTY"].ToString();
                            dr11["UOM"] = dtcategoryNAMELIST.Rows[i11]["UNITINQTY"].ToString();
                            dr11["RESERVE QTY"] = dtcategoryNAMELIST.Rows[i11]["RESERVE QTY"].ToString();
                            dr11["EX/[SH]"] = dtcategoryNAMELIST.Rows[i11]["EX/SH"].ToString();
                            dr11["RESERVE ID"] = dtcategoryNAMELIST.Rows[i11]["RESERVEID"].ToString();
                            dr11["STATUS"] = dtcategoryNAMELIST.Rows[i11]["status"].ToString();
                            dr11["LPO NO"] = dtcategoryNAMELIST.Rows[i11]["LPO NO"].ToString();
                            dr11["PLACEMENT"] = dtcategoryNAMELIST.Rows[i11]["placement"].ToString();
                            dr11["ETA DT"] = dtcategoryNAMELIST.Rows[i11]["etadate"].ToString();
                            dr11["REMARK"] = dtcategoryNAMELIST.Rows[i11]["REMARK"].ToString();


                            _totalgarmentpcs = _totalgarmentpcs + Convert.ToInt32(_ORDQTYSZQTY);
                            _totalrequredqty = _totalrequredqty + Convert.ToDecimal(_TTREQ_QTY);
                            //if (dtcategoryNAMELIST.Rows[i11]["RESERVE QTY"].ToString() == "")
                            //{
                            //    _totalreserveqty = _totalreserveqty + Convert.ToDecimal(decimal.Zero);
                            //}
                            //else
                            //{
                            //    _totalreserveqty = _totalreserveqty + Convert.ToDecimal(dtcategoryNAMELIST.Rows[i11]["RESERVE QTY"].ToString());
                            //}
                            dt.Rows.Add(dr11);
                        }

                        //DataRow drsub = dt.NewRow();
                        //drsub["MAIN ITEM"] = "SUB TOTAL";
                        //drsub["GAR PCS"] = _totalgarmentpcs.ToString();
                        //drsub["REQUIRED QTY"] = _totalrequredqty.ToString();
                        //drsub["RESERVE QTY"] = _totalreserveqty.ToString();
                        //if (_totalreserveqty > 0)
                        //{
                        //    drsub["EX/[SH]"] = _totalreserveqty - _totalrequredqty;
                        //}
                        //else
                        //{
                        //    drsub["EX/[SH]"] = 0;
                        //}
                        //dt.Rows.Add(drsub);

                    }


                }
            }
            dtN = dt;
            gvbomlist.DataSource = null;
            gvbomlist.DataSource = dtN;
            Common.gridcolor1(gvbomlist);
            gvbomlist.Columns[0].Width = 120;
            gvbomlist.AutoGenerateColumns = true;
            gvbomlist.Columns[1].Width = 150;
            gvbomlist.Columns[2].Width = 50;
            gvbomlist.Columns[3].Width = 50;
            gvbomlist.Columns[4].Width = 50;
            gvbomlist.Columns[5].Width = 50;
            gvbomlist.Columns[6].Width = 50;
            gvbomlist.Columns[7].Width = 50;
            gvbomlist.Columns[8].Width = 50;
            gvbomlist.Columns[9].Width = 50;
            gvbomlist.Columns[10].Width = 50;
            gvbomlist.Columns[11].Width = 50;
            gvbomlist.Columns[12].Width = 50;
            gvbomlist.Columns[13].Width = 50;
            gvbomlist.Columns[14].Width = 50;

        }

        private void BIND_BOMLIST_new_powise(int _BOOKNO)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            var GETBOOKNO = (from x in context.generatepos
                             where x.pono == _BOOKNO.ToString()
                             select new
                             {
                                 x.bookno
                             }).ToList();
            _BOOKNO = Convert.ToInt32(GETBOOKNO[0].bookno);

            DataColumn dc = new DataColumn("MAIN ITEM", typeof(string));
            DataColumn dc1 = new DataColumn("ITEM DESCRIPTION", typeof(string));
            DataColumn dc2 = new DataColumn("COLOR", typeof(string));
            DataColumn dc3 = new DataColumn("GAR PCS", typeof(string));
            DataColumn dc4 = new DataColumn("CONS.", typeof(string));
            DataColumn dc5 = new DataColumn("ALLOW(%)", typeof(string));
            DataColumn dc6 = new DataColumn("TTL", typeof(string));
            DataColumn dc7 = new DataColumn("REQUIRED QTY", typeof(string));
            DataColumn dc8 = new DataColumn("PURQTY/BAL.REQ.QTY", typeof(string));
            DataColumn dc9 = new DataColumn("UOM", typeof(string));
            DataColumn dc10 = new DataColumn("RESERVE QTY", typeof(string));
            DataColumn dc11 = new DataColumn("EX/[SH]", typeof(string));
            DataColumn dc12 = new DataColumn("STATUS", typeof(string));
            DataColumn dc13 = new DataColumn("LPO NO", typeof(string));
            DataColumn dc14 = new DataColumn("RESERVE ID", typeof(string));
            DataColumn dc15 = new DataColumn("PLACEMENT", typeof(string));
            DataColumn dc16 = new DataColumn("ETA DT", typeof(string));
            DataColumn dc17 = new DataColumn("REMARK", typeof(string));

            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataTable dtN = new System.Data.DataTable();

            dt.Columns.Add(dc);
            dt.Columns.Add(dc1);
            dt.Columns.Add(dc2);
            dt.Columns.Add(dc3);
            dt.Columns.Add(dc4);
            dt.Columns.Add(dc5);
            dt.Columns.Add(dc6);
            dt.Columns.Add(dc7);
            dt.Columns.Add(dc8);
            dt.Columns.Add(dc9);
            dt.Columns.Add(dc10);
            dt.Columns.Add(dc11);
            dt.Columns.Add(dc12);
            dt.Columns.Add(dc13);
            dt.Columns.Add(dc14);
            dt.Columns.Add(dc15);
            dt.Columns.Add(dc16);
            dt.Columns.Add(dc17);

            gvbomlist.DataSource = dt;
            System.Data.DataTable dtcategory = new System.Data.DataTable();
            dtcategory = null;

            System.Data.DataTable dtcategoryNAME = new System.Data.DataTable();
            dtcategoryNAME = null;

            System.Data.DataTable dtcategoryNAMELIST = new System.Data.DataTable();
            dtcategoryNAMELIST = null;

            dtcategory = bal.getbookinglistbyid("getcategorylist", Convert.ToInt32(_BOOKNO));
            if (dtcategory.Rows.Count > 0)
            {
                for (int i = 0; i < dtcategory.Rows.Count; i++)
                {
                    DataRow dr = dt.NewRow();
                    dr["MAIN ITEM"] = dtcategory.Rows[i][0].ToString();

                    dt.Rows.Add(dr);

                    // gvbomlist.DataSource = dt;
                    dtcategoryNAME = bal.getbomitemlistbyid("getitemanemlist", Convert.ToInt32(_BOOKNO), Convert.ToInt32(dtcategory.Rows[i]["trimscategoryid"].ToString()));

                    for (int i1 = 0; i1 < dtcategoryNAME.Rows.Count; i1++)
                    {
                        DataRow dr1 = dt.NewRow();
                        dr1["MAIN ITEM"] = dtcategoryNAME.Rows[i1][0].ToString();

                        dt.Rows.Add(dr1);
                        dtcategoryNAMELIST = bal.getbomitemlistbyid_new("getitemlistwisedetails_POWISE", Convert.ToInt32(txtsearchbooking.Text), Convert.ToInt32(dtcategoryNAME.Rows[i1]["TRIMSSUBCATEGORYID"].ToString()), dtcategory.Rows[i][0].ToString());
                        //dtcategoryNAMELIST = bal.GetPACKINGLIST("getitemlistwisedetails", Convert.ToInt32(_BOOKNO), Convert.ToInt32(dtcategoryNAME.Rows[i1]["TRIMSSUBCATEGORYID"].ToString()), dtcategory.Rows[i][0].ToString());

                        Int32 _totalgarmentpcs = 0;
                        decimal _totalrequredqty = decimal.Zero;
                        decimal _totalreserveqty = decimal.Zero;

                        for (int i11 = 0; i11 < dtcategoryNAMELIST.Rows.Count; i11++)
                        {
                            decimal totalexces = decimal.Zero;
                            decimal _TTREQ_QTY = decimal.Zero;
                            decimal _ttl = decimal.Zero;
                            _ttl = (decimal.Round((Convert.ToDecimal(dtcategoryNAMELIST.Rows[i11]["consuption"].ToString()) * totalexces), 2));
                            if (dtcategoryNAMELIST.Rows[i11]["TOTALREQ.QTY"].ToString() != "")
                            {
                                _TTREQ_QTY = Convert.ToDecimal(dtcategoryNAMELIST.Rows[i11]["TOTALREQ.QTY"].ToString());
                            }

                            if (dtcategoryNAMELIST.Rows[i11]["EXCESS"].ToString() != "")
                            {
                                totalexces = Convert.ToDecimal(Convert.ToDecimal(dtcategoryNAMELIST.Rows[i11]["EXCESS"].ToString()) + Convert.ToDecimal("100.00")) / 100;
                            }
                            else
                            {
                                totalexces = Convert.ToDecimal(Convert.ToDecimal(0) + Convert.ToDecimal("100.00")) / 100;
                            }

                            Int32 _ORDQTYSZQTY = 0;
                            if (dtcategoryNAMELIST.Rows[i11]["ORD QTY /SZ QTY"].ToString() != "")
                            {
                                _ORDQTYSZQTY = Convert.ToInt32(dtcategoryNAMELIST.Rows[i11]["ORD QTY /SZ QTY"].ToString());
                            }
                            DataRow dr11 = dt.NewRow();
                            dr11["ITEM DESCRIPTION"] = dtcategoryNAMELIST.Rows[i11]["ITEM DESCRIPTION"].ToString();
                            dr11["COLOR"] = dtcategoryNAMELIST.Rows[i11]["COLOR"].ToString();
                            dr11["GAR PCS"] = dtcategoryNAMELIST.Rows[i11]["ORD QTY /SZ QTY"].ToString();
                            dr11["CONS."] = dtcategoryNAMELIST.Rows[i11]["consuption"].ToString();
                            dr11["ALLOW(%)"] = dtcategoryNAMELIST.Rows[i11]["EXCESS"].ToString();
                            dr11
                                ["TTL"] = Convert.ToString(decimal.Round((Convert.ToDecimal(dtcategoryNAMELIST.Rows[i11]["consuption"].ToString()) * totalexces), 2));
                            dr11["PURQTY/BAL.REQ.QTY"] = dtcategoryNAMELIST.Rows[i11]["TOTALQTY"].ToString();
                            dr11["REQUIRED QTY"] = dtcategoryNAMELIST.Rows[i11]["TOTALREQ.QTY"].ToString();
                            dr11["UOM"] = dtcategoryNAMELIST.Rows[i11]["UNITINQTY"].ToString();
                            dr11["RESERVE QTY"] = dtcategoryNAMELIST.Rows[i11]["RESERVE QTY"].ToString();
                            dr11["EX/[SH]"] = dtcategoryNAMELIST.Rows[i11]["EX/SH"].ToString();
                            dr11["RESERVE ID"] = dtcategoryNAMELIST.Rows[i11]["RESERVEID"].ToString();
                            dr11["STATUS"] = dtcategoryNAMELIST.Rows[i11]["status"].ToString();
                            dr11["LPO NO"] = dtcategoryNAMELIST.Rows[i11]["LPO NO"].ToString();
                            dr11["PLACEMENT"] = dtcategoryNAMELIST.Rows[i11]["placement"].ToString();
                            dr11["ETA DT"] = dtcategoryNAMELIST.Rows[i11]["etadate"].ToString();
                            dr11["REMARK"] = dtcategoryNAMELIST.Rows[i11]["REMARK"].ToString();


                            _totalgarmentpcs = _totalgarmentpcs + Convert.ToInt32(_ORDQTYSZQTY);
                            _totalrequredqty = _totalrequredqty + Convert.ToDecimal(_TTREQ_QTY);
                            //if (dtcategoryNAMELIST.Rows[i11]["RESERVE QTY"].ToString() == "")
                            //{
                            //    _totalreserveqty = _totalreserveqty + Convert.ToDecimal(decimal.Zero);
                            //}
                            //else
                            //{
                            //    _totalreserveqty = _totalreserveqty + Convert.ToDecimal(dtcategoryNAMELIST.Rows[i11]["RESERVE QTY"].ToString());
                            //}
                            dt.Rows.Add(dr11);
                        }

                        //DataRow drsub = dt.NewRow();
                        //drsub["MAIN ITEM"] = "SUB TOTAL";
                        //drsub["GAR PCS"] = _totalgarmentpcs.ToString();
                        //drsub["REQUIRED QTY"] = _totalrequredqty.ToString();
                        //drsub["RESERVE QTY"] = _totalreserveqty.ToString();
                        //if (_totalreserveqty > 0)
                        //{
                        //    drsub["EX/[SH]"] = _totalreserveqty - _totalrequredqty;
                        //}
                        //else
                        //{
                        //    drsub["EX/[SH]"] = 0;
                        //}
                        //dt.Rows.Add(drsub);

                    }


                }
            }
            dtN = dt;
            dtmerge_exportexcell = dtN;
            gvbomlist.DataSource = null;
            gvbomlist.DataSource = dtN;
            Common.gridcolor1(gvbomlist);
            gvbomlist.Columns[0].Width = 120;
            gvbomlist.AutoGenerateColumns = true;
            gvbomlist.Columns[1].Width = 150;
            gvbomlist.Columns[2].Width = 50;
            gvbomlist.Columns[3].Width = 50;
            gvbomlist.Columns[4].Width = 50;
            gvbomlist.Columns[5].Width = 50;
            gvbomlist.Columns[6].Width = 50;
            gvbomlist.Columns[7].Width = 50;
            gvbomlist.Columns[8].Width = 50;
            gvbomlist.Columns[9].Width = 50;
            gvbomlist.Columns[10].Width = 50;
            gvbomlist.Columns[11].Width = 50;
            gvbomlist.Columns[12].Width = 50;
            gvbomlist.Columns[13].Width = 50;
            gvbomlist.Columns[14].Width = 50;

        }

        private void BIND_BOMLIST_new_powise1()
        {
             BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.packinglistsummaryreport("powisebomlist", txtsearchbooking.Text.Trim());
            gvbomlist.DataSource = dt;
            Common.gridcolor2(gvbomlist);
            gvbomlist.Columns[0].Width = 120;
            gvbomlist.Columns[1].Width = 150;
            gvbomlist.Columns[2].Width = 150;
            gvbomlist.Columns[3].Width = 50;
            gvbomlist.Columns[4].Width = 50;
            gvbomlist.Columns[5].Width = 50;
            gvbomlist.Columns[6].Width = 50;
            gvbomlist.Columns[7].Width = 50;
            gvbomlist.Columns[8].Width = 50;
            gvbomlist.Columns[9].Width = 50;
            gvbomlist.Columns[10].Width = 50;
            gvbomlist.Columns[11].Width = 50;
            gvbomlist.Columns[12].Width = 50;
            gvbomlist.Columns[13].Width = 50;
            gvbomlist.Columns[14].Width = 50;
            gvbomlist.Columns["trimscategoryid"].Visible = false;
            gvbomlist.Columns["trimssubcategoryid"].Visible = false;

            foreach (DataGridViewRow dr in gvbomlist.Rows)
            {
                dr.Height = 50;
            }
        }

        private void BIND_BOMLIST_powise(int _BOOKNO)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            //BAL_booking bal = new BAL_booking();
            //System.Data.DataTable dt = new System.Data.DataTable();
            //dt = null;
            ////dtcategoryNAMELIST = bal.getbomitemlistbyid_new("getitemlistwisedetails_POWISE", Convert.ToInt32(txtsearchbooking.Text), Convert.ToInt32(dtcategoryNAME.Rows[i1]["TRIMSSUBCATEGORYID"].ToString()), dtcategory.Rows[i][0].ToString());

            //dt = bal.getbookinglistbyid_powise("bindbomlist_monitor", Convert.ToInt32(_BOOKNO));
            //gvbomlist.DataSource = dt;
            //gvbomlist.Columns["trimssubcategoryid"].Visible = false;

            //Common.gridcolor1(gvbomlist);

            //foreach (DataGridViewRow row in gvbomlist.Rows)
            //{
            //    row.Height = 30;

            //}

        }
        private void BIND_BOMLIST(int _BOOKNO)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = null;

            dt = bal.getbookinglistbyid("bindbomlist_monitor", Convert.ToInt32(_BOOKNO));
            gvbomlist.DataSource = dt;
            gvbomlist.Columns["trimssubcategoryid"].Visible = false;

            Common.gridcolor1(gvbomlist);

            foreach (DataGridViewRow row in gvbomlist.Rows)
            {
                row.Height = 30;

            }

        }

        private void txtsearchbooking_KeyDown(object sender, KeyEventArgs e)
        {
            //BAL_booking bal = new BAL_booking();
            //System.Data.DataTable dt = new System.Data.DataTable();
            //System.Data.DataTable totalpartyqty = new System.Data.DataTable();
            //if (e.KeyCode == Keys.Enter)
            //{
            //    if (txtsearchbooking.Text != "")
            //    {
            //        //BIND_BOMLIST(Convert.ToInt32(txtsearchbooking.Text));
            //        BIND_BOMLIST_powise(Convert.ToInt32(txtsearchbooking.Text));
            //        getbasicdetailsbyids();
            //        bind_getitemdeleverylist();
            //    }
            //}
            if (e.KeyCode == Keys.Enter)
            {
                this.Enabled = false;
                BAL_booking bal = new BAL_booking();
                System.Data.DataTable dt = new System.Data.DataTable();
                System.Data.DataTable totalpartyqty = new System.Data.DataTable();

                if (txtsearchbooking.Text != "")
                {

                    //BIND_BOMLIST(Convert.ToInt32(txtsearchbooking.Text));
                    getbasicdetailsbyids();
                    this.Enabled = true;
                    bind_getitemdeleverylist();
                    //BIND_BOMLIST_new_powise(Convert.ToInt32(txtsearchbooking.Text));
                    BIND_BOMLIST_new_powise1();


                }
            }
        }

        private void NEWBOMFORMATE_Load(object sender, EventArgs e)
        {
            GVDELEVERIES.DataSource = null;
            if (_bookitemid != string.Empty)
            {
                txtsearchbooking.Text = _bookitemid.ToString();
                BIND_BOMLIST(Convert.ToInt32(txtsearchbooking.Text));
                getbasicdetailsbyids();
                bind_getitemdeleverylist();
            }
            this.WindowState = FormWindowState.Maximized;

        }

        private void gvbomlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvbomlist_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            //DataGridViewRow tblrow = gvbomlist.Rows[e.RowIndex];
            //if (tblrow.Cells["status"].Value.ToString().ToUpper() == "ORDER PLACE")
            //{
            //    gvbomlist.Rows[e.RowIndex].Cells["STATUS"].Style.BackColor = Color.Red;

            //}
            //else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            //{
            //    gvbomlist.Rows[e.RowIndex].Cells["STATUS"].Style.BackColor = Color.Red;

            //}
            //else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "APPROVED")
            //{
            //    gvbomlist.Rows[e.RowIndex].Cells["STATUS"].Style.BackColor = Color.Yellow;

            //}
            //else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "UNAPPROVED")
            //{
            //    gvbomlist.Rows[e.RowIndex].Cells["STATUS"].Style.BackColor = Color.Red;

            //}
            //else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "IN HOUSE")
            //{
            //    gvbomlist.Rows[e.RowIndex].Cells["STATUS"].Style.BackColor = Color.Green;

            //}
            //else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "RESERVE")
            //{

            //    gvbomlist.Rows[e.RowIndex].Cells["STATUS"].Style.BackColor = Color.Cyan;
            //}
            //else if (tblrow.Cells["MAIN ITEM"].Value.ToString().ToUpper() == "FABRIC ")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.Khaki;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;
            //    tblrow.Cells[1].ReadOnly = true;


            //}
            //else if (tblrow.Cells["MAIN ITEM"].Value.ToString().ToUpper() == "SUB TOTAL")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.BurlyWood;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;
            //    tblrow.Cells[1].ReadOnly = true;

            //}
            //else if (tblrow.Cells["MAIN ITEM"].Value.ToString().ToUpper() == "SEWING TRIMS")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.Khaki;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;
            //    tblrow.Cells[1].ReadOnly = true;

            //}
            //else if (tblrow.Cells["MAIN ITEM"].Value.ToString().ToUpper() == "PACKING TRIMS")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.Khaki;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;
            //    tblrow.Cells[1].ReadOnly = true;


            //}
            //else if (tblrow.Cells[1].Value.ToString().ToUpper() == "INTERNAL DETAILS")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.Khaki;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;
            //    tblrow.Cells[1].ReadOnly = true;

            //}

            //if (tblrow.Cells[1].Value.ToString().ToUpper() == "BALANCE_MISSING")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.Aqua;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;
            //    tblrow.Cells[1].ReadOnly = true;
            //    //tblrow.Cells[e.RowIndex].ReadOnly = true;
            //    tblrow.ReadOnly = true;
            //}
        }

        private void GVDELEVERIES_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // pageSetupDialog1 = new PageSetupDialog();
            //// pageSetupDialog1.Document.DocumentName = gvbomlist.DataSource;
            ////pageSetupDialog1.ShowDialog();
            // //pageSetupDialog1.AllowPrinter


            // PrintDialog printDialog = new PrintDialog();
            // printDialog.Document = printDocument1;
            // printDialog.AllowSelection = true;
            // printDialog.AllowSomePages = true;
            // //printDialog.UseEXDialog = true;
            // //Get the document
            // if (DialogResult.OK == printDialog.ShowDialog())
            // {
            //     printDocument1.DocumentName = "document";
            //     printDocument1.Print();
            // }
            // /*
            // Note: In case you want to show the Print Preview Dialog instead of 
            // Print Dialog then comment the above code and uncomment the following code
            // */

            // //Open the print preview dialog
            // PrintPreviewDialog objPPdialog = new PrintPreviewDialog();
            // objPPdialog.Document = printDocument1;
            // pageSetupDialog1.AllowMargins = true;
            // pageSetupDialog1.AllowOrientation = true;
            // pageSetupDialog1.AllowPaper = true;
            // pageSetupDialog1.AllowPrinter = true;
            // printDocument1.OriginAtMargins = true;
            // printDocument1.DefaultPageSettings.Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0);
            // objPPdialog.UseAntiAlias = true;
            // pageSetupDialog1.AllowMargins = true;
            // pageSetupDialog1.Document = printDocument1;
            // pageSetupDialog1.ShowDialog();

            // objPPdialog.ShowDialog();


            // //pageSetupDialog1.PrinterSettings = printDocument1.DefaultPageSettings;
            // //if(pageSetupDialog1.ShowDialog()== System.Windows.Forms.DialogResult.OK)
            // //{
            // //    printDocument1.DefaultPageSettings = pageSetupDialog1.PrinterSettings;
            // //}
            // //If SetupThePrinting() Then PrintDocument1.Print()

            //BOM-PRINT OPTION 
            this.Enabled = false;
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();

            dt = bal.getbookinglistbyid_powise__bomlist("bomprint_final", (txtsearchbooking.Text));
            if (dt.Rows.Count > 0)
            {
                this.Enabled = true;
                BAL_booking bal1 = new BAL_booking();
                System.Data.DataSet dt1 = new System.Data.DataSet();
                //GETPACKINGLISTbyhitid
                dt1 = bal1.getbookinglistbyid_powise_ds("getcolorwiseqtylistbystyleorderid1", Convert.ToInt32(txtsearchbooking.Text));
                rptViewer r = new rptViewer();
                r.View_Report_PONO11("BOMPRINT", "", dt, "L", dt1);

                //rptViewer r1 = new rptViewer();

                //r1.View_Report_PONO1("BOMPRINT", "", dt, "L", dt1);

                //obj.OpenSubreport("SubReportMurchantAct.rpt").SetDataSource(DTSubreport);

                r.Show();
            }
        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //try
            //{
            //    //Set the left margin
            //    int iLeftMargin = e.MarginBounds.Left;
            //    //Set the top margin
            //    int iTopMargin = e.MarginBounds.Top;
            //    //Whether more pages have to print or not
            //    bool bMorePagesToPrint = false;
            //    int iTmpWidth = 0;

            //    //For the first page to print set the cell width and header height
            //    if (bFirstPage)
            //    {
            //        foreach (DataGridViewColumn GridCol in gvbomlist.Columns)
            //        {
            //            iTmpWidth = (int)(Math.Floor((double)((double)GridCol.Width /
            //                (double)iTotalWidth * (double)iTotalWidth *
            //                ((double)e.MarginBounds.Width / (double)iTotalWidth))));

            //            iHeaderHeight = (int)(e.Graphics.MeasureString(GridCol.HeaderText,
            //                GridCol.InheritedStyle.Font, iTmpWidth).Height) + 11;

            //            // Save width and height of headers
            //            arrColumnLefts.Add(iLeftMargin);
            //            arrColumnWidths.Add(iTmpWidth);
            //            iLeftMargin += iTmpWidth;
            //        }
            //    }
            //    //Loop till all the grid rows not get printed
            //    while (iRow <= gvbomlist.Rows.Count - 1)
            //    {
            //        DataGridViewRow GridRow = gvbomlist.Rows[iRow];
            //        //Set the cell height
            //        iCellHeight = GridRow.Height + 5;
            //        int iCount = 0;
            //        //Check whether the current page settings allows more rows to print
            //        if (iTopMargin + iCellHeight >= e.MarginBounds.Height + e.MarginBounds.Top)
            //        {
            //            bNewPage = true;
            //            bFirstPage = false;
            //            bMorePagesToPrint = true;
            //            break;
            //        }
            //        else
            //        {
            //            if (bNewPage)
            //            {
            //                //Draw Header
            //                e.Graphics.DrawString("Customer Summary",
            //                    new Font(gvbomlist.Font, FontStyle.Bold),
            //                    Brushes.Black, e.MarginBounds.Left,
            //                    e.MarginBounds.Top - e.Graphics.MeasureString("Customer Summary",
            //                    new Font(gvbomlist.Font, FontStyle.Bold),
            //                    e.MarginBounds.Width).Height - 13);

            //                String strDate = DateTime.Now.ToLongDateString() + " " +
            //                    DateTime.Now.ToShortTimeString();
            //                //Draw Date
            //                e.Graphics.DrawString(strDate,
            //                    new Font(gvbomlist.Font, FontStyle.Bold), Brushes.Black,
            //                    e.MarginBounds.Left +
            //                    (e.MarginBounds.Width - e.Graphics.MeasureString(strDate,
            //                    new Microsoft.Office.Interop.Excel.Font(gvbomlist.Font, FontStyle.Bold),
            //                    e.MarginBounds.Width).Width),
            //                    e.MarginBounds.Top - e.Graphics.MeasureString("Customer Summary",
            //                    new Microsoft.Office.Interop.Excel.Font(new Microsoft.Office.Interop.Excel.Font(gvbomlist.Font, FontStyle.Bold),
            //                    FontStyle.Bold), e.MarginBounds.Width).Height - 13);

            //                //Draw Columns                 
            //                iTopMargin = e.MarginBounds.Top;
            //                foreach (DataGridViewColumn GridCol in gvbomlist.Columns)
            //                {
            //                    e.Graphics.FillRectangle(new SolidBrush(Color.LightGray),
            //                        new Rectangle((int)arrColumnLefts[iCount], iTopMargin,
            //                        (int)arrColumnWidths[iCount], iHeaderHeight));

            //                    e.Graphics.DrawRectangle(Pens.Black,
            //                        new Rectangle((int)arrColumnLefts[iCount], iTopMargin,
            //                        (int)arrColumnWidths[iCount], iHeaderHeight));

            //                    e.Graphics.DrawString(GridCol.HeaderText,
            //                        GridCol.InheritedStyle.Font,
            //                        new SolidBrush(GridCol.InheritedStyle.ForeColor),
            //                        new RectangleF((int)arrColumnLefts[iCount], iTopMargin,
            //                        (int)arrColumnWidths[iCount], iHeaderHeight), strFormat);
            //                    iCount++;
            //                }
            //                bNewPage = false;
            //                iTopMargin += iHeaderHeight;
            //            }
            //            iCount = 0;
            //            //Draw Columns Contents                
            //            foreach (DataGridViewCell Cel in GridRow.Cells)
            //            {
            //                if (Cel.Value != null)
            //                {
            //                    e.Graphics.DrawString(Cel.Value.ToString(),
            //                        Cel.InheritedStyle.Font,
            //                        new SolidBrush(Cel.InheritedStyle.ForeColor),
            //                        new RectangleF((int)arrColumnLefts[iCount],
            //                        (float)iTopMargin,
            //                        (int)arrColumnWidths[iCount], (float)iCellHeight),
            //                        strFormat);
            //                }
            //                //Drawing Cells Borders 
            //                e.Graphics.DrawRectangle(Pens.Black,
            //                    new Rectangle((int)arrColumnLefts[iCount], iTopMargin,
            //                    (int)arrColumnWidths[iCount], iCellHeight));
            //                iCount++;
            //            }
            //        }
            //        iRow++;
            //        iTopMargin += iCellHeight;
            //    }
            //    //If more lines exist, print another page.
            //    if (bMorePagesToPrint)
            //        e.HasMorePages = true;
            //    else
            //        e.HasMorePages = false;
            //}
            //catch (Exception exc)
            //{
            //    MessageBox.Show(exc.Message, "Error", MessageBoxButtons.OK,
            //       MessageBoxIcon.Error);
            //}
        }

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

            try
            {
                strFormat = new StringFormat();
                strFormat.Alignment = StringAlignment.Near;
                strFormat.LineAlignment = StringAlignment.Center;
                strFormat.Trimming = StringTrimming.EllipsisCharacter;

                arrColumnLefts.Clear();
                arrColumnWidths.Clear();
                iCellHeight = 0;
                iRow = 0;
                bFirstPage = true;
                bNewPage = true;

                // Calculating Total Widths
                iTotalWidth = 0;
                foreach (DataGridViewColumn dgvGridCol in gvbomlist.Columns)
                {
                    iTotalWidth += dgvGridCol.Width;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvbomlist_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.F1:
                            //EXPORT_EXCEL();
                            gridobjectcopyintoexcel();
                            
                            //

                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void copyAlltoClipboard()
        {
            gvbomlist.SelectAll();
            DataObject dataObj = gvbomlist.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }
        private void gridobjectcopyintoexcel()
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = txtsearchbooking.Text + ".xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                //System.IO.File.WriteAllText(@"D:\posheet.xls", HtmlBody);
                //System.IO.File.WriteAllText(Application.StartupPath + "d
                //System.IO.File.WriteAllText(Application.StartupPath + "/Report/" + txtsearchbooking.Text.Trim().ToUpper() + ".xls", HtmlBody);
                //System.IO.File.WriteAllText(Application.StartupPath + "D:/POSHEET/" + txtsearchbooking.Text.Trim().ToUpper() + ".xls", HtmlBody);



                //    ToCsV(gvbomlist, sfd.FileName);
                //    MessageBox.Show("Data Exported");
                //}

                //ExportExcel_new(dtmerge_exportexcell);

                string HtmlBody = ExportDatatableToHtml(dtmerge_exportexcell);
                //System.IO.File.WriteAllText(@"D:\posheet.xls", HtmlBody);
                //System.IO.File.WriteAllText(Application.StartupPath + "d
                System.IO.File.WriteAllText(Application.StartupPath + "/Report/" + txtsearchbooking.Text.Trim().ToUpper() + ".xls", HtmlBody);
                //System.IO.File.WriteAllText(Application.StartupPath + "D:/POSHEET/" + txtsearchbooking.Text.Trim().ToUpper() + ".xls", HtmlBody);
                //System.IO.File.WriteAllText(@"c:\abc.xls", HtmlBody);
                //Save("D://BARCODE/" + NUMBER + ".jpeg");

                Encoding utf16 = Encoding.GetEncoding(1254);
                byte[] output = utf16.GetBytes(HtmlBody);

                FileStream fs = new FileStream(sfd.FileName, FileMode.Create);
                BinaryWriter bw = new BinaryWriter(fs);
                bw.Write(output, 0, output.Length);
                bw.Flush();
                bw.Close();
                fs.Close();
            }
            MessageBox.Show("Convert Export To Excell Sheet Successfully , Please Check Path :- c:\abc.xls");

        }
        protected string ExportDatatableToHtml(DataTable dt)
        {
            StringBuilder strHTMLBuilder = new StringBuilder();
            BAL_booking bal = new BAL_booking();
            DataTable dtmain = new DataTable();
            dtmain = bal.exporttoexcellbasicdetails("exporttoexcellbasicdetails", Convert.ToInt32(txtsearchbooking.Text));


            strHTMLBuilder.Append("<html >");
            strHTMLBuilder.Append("<head>");
            strHTMLBuilder.Append("</head>");
            strHTMLBuilder.Append("<body>");
            strHTMLBuilder.Append("<table border='20px' cellpadding='1' cellspacing='1' bgcolor='lightcyan' forecolor='blue' style='font-   family:Verdana; font-size:smaller'>");
            strHTMLBuilder.Append("<tr>");

            foreach (DataColumn myColumn in dtmain.Columns)
            {
                strHTMLBuilder.Append("<td >");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</td>");
            }
            strHTMLBuilder.Append("</tr>");
            foreach (DataRow myRow in dtmain.Rows)
            {
                strHTMLBuilder.Append("<tr>");
                foreach (DataColumn myColumn in dtmain.Columns)
                {
                    strHTMLBuilder.Append("<td>");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }
                strHTMLBuilder.Append("</tr>");
            }
            strHTMLBuilder.Append("</table>");
            strHTMLBuilder.Append("</br>");
            strHTMLBuilder.Append("</br>");

            dt = new DataTable();
            dt = bal.packinglistsummaryreport("powisebomlist", txtsearchbooking.Text.Trim());
            
            strHTMLBuilder.Append("<table border='1px' cellpadding='1' cellspacing='1' bgcolor='lightyellow' style='font-   family:Garamond; font-size:smaller'>");
            strHTMLBuilder.Append("<tr >");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<td >");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</td>");
            }
            strHTMLBuilder.Append("</tr>");
            foreach (DataRow myRow in dt.Rows)
            {
                strHTMLBuilder.Append("<tr >");
                foreach (DataColumn myColumn in dt.Columns)
                {
                    strHTMLBuilder.Append("<td >");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }
                strHTMLBuilder.Append("</tr>");
            }
            //Close tags.  
            strHTMLBuilder.Append("</table>");
            strHTMLBuilder.Append("</body>");
            strHTMLBuilder.Append("</html>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }
        private void releaseObject1(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                MessageBox.Show("Exception Occured while releasing object " + ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }
        protected void ExportExcel_new(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0) return;
            Microsoft.Office.Interop.Excel.Application xlApp =
   new Microsoft.Office.Interop.Excel.Application();

            if (xlApp == null)
            {
                return;
            }
            System.Globalization.CultureInfo CurrentCI =
           System.Threading.Thread.CurrentThread.CurrentCulture;
            System.Threading.Thread.CurrentThread.CurrentCulture =
               new System.Globalization.CultureInfo("en-US");
            Microsoft.Office.Interop.Excel.Workbooks workbooks = xlApp.Workbooks;
            Microsoft.Office.Interop.Excel.Workbook workbook =
            workbooks.Add(Microsoft.Office.Interop.Excel.XlWBATemplate.xlWBATWorksheet);
            Microsoft.Office.Interop.Excel.Worksheet worksheet =
           (Microsoft.Office.Interop.Excel.Worksheet)workbook.Worksheets[1];
            Microsoft.Office.Interop.Excel.Range range;
            long totalCount = dt.Rows.Count;
            long rowRead = 0;
            float percent = 0;
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                worksheet.Cells[1, i + 1] = dt.Columns[i].ColumnName;
                range = (Microsoft.Office.Interop.Excel.Range)worksheet.Cells[1, i + 1];
                range.Interior.ColorIndex = 15;
                range.Font.Bold = true;

            }

            for (int r = 0; r < dt.Rows.Count; r++)
            {

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    worksheet.Cells[r + 2, i + 1] = dt.Rows[r][i].ToString();
                }
                rowRead++;
                percent = ((float)(100 * rowRead)) / totalCount;

            }

            xlApp.Visible = true;

        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvbomlist.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvbomlist.Rows.Count - 1; i++)
            {
                string stLine = "";
                for (int j = 0; j < data.Rows[i].Cells.Count; j++)
                    stLine = stLine.ToString() + Convert.ToString(data.Rows[i].Cells[j].Value) + "\t";
                stOutput += stLine + "\r\n";
            }
            Encoding utf16 = Encoding.GetEncoding(1254);
            byte[] output = utf16.GetBytes(stOutput);
            FileStream fs = new FileStream(file, FileMode.Create);
            BinaryWriter bw = new BinaryWriter(fs);
            bw.Write(output, 0, output.Length);
            bw.Flush();
            bw.Close();
            fs.Close();
        }

        private void EXPORT_EXCEL()
        {
            //getdateonoutlookexpress();
            //getexcell();
            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT CREATE EXPORT TO EXCEL SHEET ?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                SaveFileDialog sfd = new SaveFileDialog();

                sfd.Filter = "Excel Documents (*.xls)|*.xls";

                sfd.FileName = "export.xls"; // Default File Name

                if (sfd.ShowDialog() == DialogResult.OK)
                {

                    ToCsV(gvbomlist, sfd.FileName);
                    MessageBox.Show("Data Exported");
                }
            }

        }
        private void gvbomlist_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }
        private void gvbomlist_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

    }
}
