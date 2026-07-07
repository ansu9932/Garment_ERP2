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
    public partial class OtherFactoryJobworkApproval : Form
    {
        List<string> ls = new List<string>();
        Int32 _Mid = 0;
        public string _PONO = string.Empty;
        public Int32 _MID = 0;
        public Int32 _layno = 0;

        DataTable dtmerge = new DataTable();
        DataTable dtmerge_exportexcell = new DataTable();

        public OtherFactoryJobworkApproval()
        {
            InitializeComponent();
        }

        private void gvSummary_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void gvSummary_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            BAL_booking bal = new BAL_booking();
             if (e.ColumnIndex == gvSummary.Columns["btncuttngmarkerprint1"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvSummary["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (gvSummary["pono", e.RowIndex].Value.ToString());

                string _color = string.Empty;
                _color = (gvSummary["color", e.RowIndex].Value.ToString());

                bal = new BAL_booking();
                DataTable dsmainprint = new DataTable();
                dsmainprint = bal.GETPACKINGLISTbyhitidandponoinseam("finalcutqtyprint_markerqty", Convert.ToInt32(_id), _pono.Trim(), _color.Trim());

                if (dsmainprint.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report("Copy of finalcuttingreport", "", dsmainprint, "L");
                    r.Show();
                }


            }
            else if (e.ColumnIndex == gvSummary.Columns["btnRdyCon1"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvSummary["markerid", e.RowIndex].Value.ToString());

                _Mid = _id;
                _MID = _id;
                string _pono = string.Empty;
                _pono = (gvSummary["pono", e.RowIndex].Value.ToString());

                string _clor = string.Empty;
                _clor = (gvSummary["color", e.RowIndex].Value.ToString());
                lblcolorname.Text = _clor.Trim();
                string _fcyname = string.Empty;
                _fcyname = (gvSummary["fcyname", e.RowIndex].Value.ToString());
                lblfcyname.Text = _fcyname;
                pnlView.Visible = true;
                gvView.DataSource = null;
                GetTableFormate_View(_id);
                getlaynowiseqty(_pono, _id);
                ViewOperationbasePricebyponoandcolor(_id);
                //GetTableFormate_View_Allocation();
            }
        }


        private void getlaynowiseqty(string _pono, Int32 _id)
        {
            BAL_booking balm = new global::BAL_booking();
            DataTable mergelay = new DataTable();
            DataTable n1 = new DataTable();
            gvlayerwiseqty.DataSource = mergelay;
            mergelay = balm.getalllaynobyid1_MarkerID("getalllaynobyid1_MarkerID", _pono.Trim(), _id);
            gvlayerwiseqty.DataSource = mergelay;
            Common.gridcolor2(gvlayerwiseqty);
            gvlayerwiseqty.Columns[0].Width = 30;
            gvlayerwiseqty.Columns[1].Width = 50;
            gvlayerwiseqty.Columns[2].Width = 80;

        }
        public void GetTableFormate_View(Int32 _mid)
        {
            this.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc4 = new DataColumn();
            DataColumn dc5 = new DataColumn();
            DataColumn dc6 = new DataColumn();
            DataColumn dc7 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            //DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dtwaist = new DataTable();
            DataTable dtdetails = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = bal.GetWaistListbypono("GetWaistListbypono", txtpono.Text.Trim());
            //dt = bal.GetWaistListbypono("Getdetailsbyponowithoutsize", txtpono.Text.Trim());
            gvView.DataSource = null;
            dt = new DataTable();

            dc1 = new DataColumn("Layno", typeof(string));
            dt.Columns.Add(dc1);
            dc2 = new DataColumn("PONO", typeof(string));
            dt.Columns.Add(dc2);
            dc3 = new DataColumn("COLOR", typeof(string));
            dt.Columns.Add(dc3);

            //dt.Columns.Add(dc31);


            if (dtwaist.Rows.Count > 0)
            {


                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["size"].ToString().ToUpper(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);

                gvView.DataSource = dt;

                //DataRow dr = dt.NewRow();
                DataTable dtinseamqty = new DataTable();

                dtinseamqty = bal.getdetailsbysizewithqty_new("getdetailsbysizewithqty_new", (txtpono.Text), _mid);


                DataTable dtlayerbase = new DataTable();
                if (ls.Count() > 0)
                {
                    dtinseamqty = new DataTable();
                    for (int k = 0; k < ls.Count(); k++)
                    {
                        int _layno = 0;
                        _layno = Convert.ToInt32(ls[k]);
                        dtlayerbase = bal.getdetailsbysizewithqty_new_layerChecked("getdetailsbysizewithqty_new_layerChecked", (txtpono.Text), _mid, _layno);
                        dtinseamqty.Merge(dtlayerbase);

                    }
                }


                if (dtinseamqty.Rows.Count > 0)
                {
                    for (int m1 = 0; m1 < dtinseamqty.Rows.Count; m1++)
                    {
                        int r = 0;
                        DataRow dr = dt.NewRow();
                        dr[r] = dtinseamqty.Rows[m1]["layno"].ToString();
                        dr[r + 1] = dtinseamqty.Rows[m1]["pono"].ToString();
                        dr[r + 2] = dtinseamqty.Rows[m1]["color"].ToString();

                        DataTable dtinseamqty1 = new DataTable();
                        int _ttlqty = 0;
                        dtinseamqty1 = bal.getdetailsbysizewithqty11("getdetailsbysizewithqty11", (txtpono.Text), dtinseamqty.Rows[m1]["color"].ToString(), Convert.ToInt32(dtinseamqty.Rows[m1]["layno"].ToString()), _mid);

                        for (int m11 = 1; m11 <= dtinseamqty1.Rows.Count; m11++)
                        {
                            int mx = 0;
                            mx = gvView.Columns[dtinseamqty1.Rows[m11 - 1]["size"].ToString()].Index;

                            //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                            dr[mx] = dtinseamqty1.Rows[m11 - 1]["cutqty"].ToString(); //dtinseamqty[m1 - 1].balanceqty;
                            _ttlqty = _ttlqty + Convert.ToInt32(dtinseamqty1.Rows[m11 - 1]["cutqty"].ToString());


                        }
                        dr["Total"] = _ttlqty.ToString();
                        dt.Rows.Add(dr);
                    }

                }
                gvView.DataSource = dt;
                Common.gridcolor2(gvView);
                gvView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


            }
            this.Enabled = true;
            this.Cursor = Cursors.Default;

        }


        public void GetTableFormate_View_CONFIRMED(Int32 _mid)
        {
            this.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc4 = new DataColumn();
            DataColumn dc5 = new DataColumn();
            DataColumn dc6 = new DataColumn();
            DataColumn dc7 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dcOperation = new DataColumn();
            DataColumn dcfcyname = new DataColumn();
            DataColumn dcUnitprice = new DataColumn();
            //DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dtwaist = new DataTable();
            DataTable dtdetails = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = bal.GetWaistListbypono("GetWaistListbypono", txtpono.Text.Trim());
            //dt = bal.GetWaistListbypono("Getdetailsbyponowithoutsize", txtpono.Text.Trim());
            gvConfirmedDetails.DataSource = null;
            dt = new DataTable();

            dc1 = new DataColumn("Layno", typeof(string));
            dt.Columns.Add(dc1);
            dc2 = new DataColumn("PONO", typeof(string));
            dt.Columns.Add(dc2);
            dc3 = new DataColumn("COLOR", typeof(string));
            dt.Columns.Add(dc3);

            dcOperation = new DataColumn("Operationname", typeof(string));
            dt.Columns.Add(dcOperation);

            dcfcyname= new DataColumn("Factoryname", typeof(string));
            dt.Columns.Add(dcfcyname);

            dcUnitprice = new DataColumn("UnitPrice", typeof(string));
            dt.Columns.Add(dcUnitprice);

            //dt.Columns.Add(dc31);


            if (dtwaist.Rows.Count > 0)
            {


                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["size"].ToString().ToUpper(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);

                gvConfirmedDetails.DataSource = dt;

                //DataRow dr = dt.NewRow();
                DataTable dtinseamqty = new DataTable();

                dtinseamqty = bal.getdetailsbysizewithqty_new("getdetailsbysizewithqty_new1", (txtpono.Text), _mid);



                if (dtinseamqty.Rows.Count > 0)
                {
                    for (int m1 = 0; m1 < dtinseamqty.Rows.Count; m1++)
                    {
                        int r = 0;
                        DataRow dr = dt.NewRow();
                        dr[r] = dtinseamqty.Rows[m1]["layno"].ToString();
                        dr[r + 1] = dtinseamqty.Rows[m1]["pono"].ToString();
                        dr[r + 2] = dtinseamqty.Rows[m1]["color"].ToString();
                        dr[r + 3] = dtinseamqty.Rows[m1]["operationname"].ToString();
                        dr[r + 4] = dtinseamqty.Rows[m1]["factoryname"].ToString();
                        dr[r + 5] = dtinseamqty.Rows[m1]["UnitPrice"].ToString();

                        DataTable dtinseamqty1 = new DataTable();
                        int _ttlqty = 0;
                        dtinseamqty1 = bal.getdetailsbysizewithqty111("getdetailsbysizewithqty111", (txtpono.Text), dtinseamqty.Rows[m1]["color"].ToString(), Convert.ToInt32(dtinseamqty.Rows[m1]["layno"].ToString()), _mid
                            , Convert.ToInt32(dtinseamqty.Rows[m1]["opid"].ToString()));

                        for (int m11 = 1; m11 <= dtinseamqty1.Rows.Count; m11++)
                        {
                            int mx = 0;
                            mx = gvConfirmedDetails.Columns[dtinseamqty1.Rows[m11 - 1]["size"].ToString()].Index;

                            //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                            dr[mx] = dtinseamqty1.Rows[m11 - 1]["cutqty"].ToString(); //dtinseamqty[m1 - 1].balanceqty;
                            _ttlqty = _ttlqty + Convert.ToInt32(dtinseamqty1.Rows[m11 - 1]["cutqty"].ToString());


                        }
                        dr["Total"] = _ttlqty.ToString();
                        dt.Rows.Add(dr);
                    }

                }
                gvConfirmedDetails.DataSource = dt;
                Common.gridcolor2(gvConfirmedDetails);
                gvConfirmedDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvConfirmedDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


            }
            this.Enabled = true;
            this.Cursor = Cursors.Default;

        }
        private void btnsearch_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            if (chkSelectFcy.Checked == true)
            {
                foreach (DataGridViewRow dr11 in gvoperationlist.Rows)
                {
                    this.Enabled = false;


                    foreach (DataGridViewRow dr in gvlayqtylist.Rows)
                    {
                        this.Enabled = false;
                        if (dr11.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToBoolean(dr11.Cells[0].Value) == true)
                            {
                                Int32 _opid = 0;
                                _opid = Convert.ToInt32(dr11.Cells["productionopid"].Value.ToString());

                                decimal _unitprice = decimal.Zero;
                                _unitprice = Convert.ToDecimal(dr11.Cells["Unitprice"].Value.ToString());

                                DataTable dtcheck = new DataTable();
                                dtcheck = bal.CheckViewOperationbasePricebyponoandcolor("CheckViewOperationbasePricebyponoandcolor", _opid, Convert.ToInt32(dr.Cells["layerid"].Value.ToString()));
                                if (dtcheck.Rows.Count <= 0)
                                {
                                    bal.Insert_OtherFactoryPriceConfirmation("Insert_OtherFactoryPriceConfirmation", lblpono.Text.Trim(), lblcolorname.Text.Trim(), _opid, Common.username, _unitprice
                                        , Convert.ToInt32(ddlfactoryname.SelectedValue.ToString()),Convert.ToInt32(dr.Cells["layerid"].Value.ToString()));
                                }
                                else
                                {
                                    MessageBox.Show("NOT ALLOWED AGAIN PRICE CONFIRMATION - PLEASE CHECK SECOND TAB CONFIRMED DETAILS..!");
                                    break;

                                }
                            }
                        }


                    }
                    
                }

                MessageBox.Show("Selected OPERATION Price Confirmed Successfully..!");
                bind_listoperation();
            }
            this.Enabled = true;
            ViewOperationbasePricebyponoandcolor(_MID);

        }

        private void gvoperationlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvoperationlist.IsCurrentCellDirty)
            {
                gvoperationlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void bind_listoperation()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvoperationlist.DataSource = dt;
            dt = bal.getlist_operation1("getlist_operation1", (txtpono.Text.Trim()), (lblcolorname.Text.Trim()));
            gvoperationlist.DataSource = dt;
            Common.gridcolor2(gvoperationlist);

        }

        private void ViewOperationbasePricebyponoandcolor(Int32 _MD)
        {
            GetTableFormate_View_CONFIRMED(_MD);
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //gvConfirmedDetails.DataSource = dt;
            //dt = bal.getlist_operation1("ViewOperationbasePricebyponoandcolor", (lblpono.Text.Trim()), (lblcolorname.Text.Trim()));
            //gvConfirmedDetails.DataSource = dt;
            //Common.gridcolor2(gvConfirmedDetails);
            //gvConfirmedDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //gvConfirmedDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


            //bal= new BAL_booking();
            //dt = new DataTable();
            //dt = null;
            //gvLayerbaseQty.DataSource = dt;
            //dt = bal.getlist_operation1("LayerwiseTTlQtybyponoandcolor", (lblpono.Text.Trim()), (lblcolorname.Text.Trim()));
            //gvLayerbaseQty.DataSource = dt;
            //Common.gridcolor2(gvLayerbaseQty);
            //gvLayerbaseQty.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //gvLayerbaseQty.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            bind_listoperation();
            //ViewOperationbasePricebyponoandcolor();
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable(); DataTable dtsUMMARY = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = null; gvSummary.Columns.Clear();
                gvSummary.DataSource = null;
                dt = bal.getallitemdetailsbyname_itemmaster("GETPOWISEMARKERLISTbypono1", txtpono.Text.Trim());
                dtsUMMARY = bal.SUMMARYOFPOWISECUTTINGQTY("SUMMARYOFPOWISECUTTINGQTY", txtpono.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvSummary.DataSource = dt;
                    Common.gridcolor1(gvSummary);



                    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                    gvSummary.Columns.Add(btn1);
                    btn1.HeaderText = "cuttingprint";
                    btn1.Text = "PRINT";
                    btn1.Name = "btncuttngmarkerprint1";
                    btn1.Width = 120;
                    btn1.UseColumnTextForButtonValue = true;



                    bind_listoperation();
                    

                    DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

                    gvSummary.Columns.Add(btn2);
                    btn2.HeaderText = "Details";
                    btn2.Text = "LayerDetails";
                    btn2.Name = "btnRdyCon1";
                    btn2.Width = 120;
                    btn2.UseColumnTextForButtonValue = true;

                    lblcolorname.Text = "0";
                    lblpono.Text = "0";

                    lblttlordqty.Text = "0";
                    lblttlpoqty.Text = "0";
                    lblttlcutqty.Text = "0";

                    lblttlordqty.Text = "ORDQTY #" + dtsUMMARY.Rows[0]["ORDERQTY"].ToString();
                    lblttlpoqty.Text = "POQTY #" + dtsUMMARY.Rows[0]["PO QTY"].ToString();
                    lblttlcutqty.Text = "CUTQTY #" + dtsUMMARY.Rows[0]["CUT QTY"].ToString();


                }
            }
        }

        private void gvSummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvoperationlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvConfirmedDetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void OtherFactoryJobworkApproval_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void gvLayerbaseQty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        private void bind_fcyreport()
        {
            DataTable dt = new DataTable();
            BAL_ADD_TRADING tr = new BAL_ADD_TRADING();
            dt = tr.BIND_BRANDNAME("bind_FCYNAME");
            if (dt.Rows.Count > 0)
            {
                ddlfactoryname.DataSource = dt;
                ddlfactoryname.DisplayMember = "factoryname";
                ddlfactoryname.ValueMember = "fcyid";

            }
        }
        private void chkSelectFcy_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSelectFcy.Checked == true) { bind_fcyreport(); ddlfactoryname.Visible = true; }
            else { ddlfactoryname.Visible = false; }
        }

        private void txtoperationpanellist_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnok_Click(object sender, EventArgs e)
        {
        
        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.productionoperationnamelist subop = new garment_erp2.App_Code.productionoperationnamelist()
            {
                datetime = DateTime.Now,
                isactive = true,
                operationname = txtoperationpanellist.Text.Trim().ToUpper(),
                opnumber = Convert.ToInt32(txtop_No.Text.Trim()),
                regid = Common.UserID,
                productid = Convert.ToInt32(1),

            };

            context.productionoperationnamelists.InsertOnSubmit(subop);
            context.SubmitChanges();
            if (subop.opid > 0)
            {
                txtoperationpanellist.Text = "";
                txtop_No.Text = "0";
                txtoperationpanellist.Focus();
                MessageBox.Show("New Operation Create SUCCESSFULLY");
                bind_listoperation();

            }
        }
        private void EachMakerBaseLayerwiseTotalCutqty_Sizewise(string _pono, Int32 _mid, Int32 _LAYNO)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvlayqtylist.DataSource = dt;

            dt = bal.EachMakerBaseLayerwiseTotalCutqty_Sizewise("EachMakerBaseLayerwiseTotalCutqty_Sizewise", (txtpono.Text.Trim())
                , Convert.ToInt32(_mid), Convert.ToInt32(_LAYNO));
            if (dt.Rows.Count > 0)
            {
                dtmerge.Merge(dt);
                gvlayqtylist.DataSource = dtmerge;
                Common.gridcolor1(gvlayqtylist);
                gvlayqtylist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvlayqtylist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvlayqtylist.Columns["IsLayerUpdated"].Visible = false;
            }

        }
        private void button5_Click(object sender, EventArgs e)
        {
            ls.Clear();
            foreach (DataGridViewRow dr in gvlayerwiseqty.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {

                        ls.Add(dr.Cells[1].Value.ToString().ToUpper());

                    }
                }
            }

            GetTableFormate_View(_Mid);
            dtmerge = new DataTable();

            foreach (DataGridViewRow dr11 in gvlayerwiseqty.Rows)
            {

                if (dr11.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    if (Convert.ToBoolean(dr11.Cells[0].Value) == true)
                    {


                        Int32 _Layno = 0;
                        //_Mid = Convert.ToInt32(dr11.Cells["markerid"].Value.ToString());
                        _Layno = Convert.ToInt32(dr11.Cells["layno"].Value.ToString());
                        EachMakerBaseLayerwiseTotalCutqty_Sizewise(txtpono.Text.Trim(), _Mid, _Layno);
                    }

                }
            }
        }

        private void gvLayerbaseQty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvSummary_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvView_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvView.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvView.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            tlblPriceTotal.Text = "Sum: " + sumNumbers.ToString();
            tlblSelectedCellsTotal.Text = "Total Selected: " + gvView.SelectedCells.Count.ToString();
        }

        private void gvlayerwiseqty_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvlayerwiseqty.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvlayerwiseqty.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            tlblPriceTotal.Text = "Sum: " + sumNumbers.ToString();
            tlblSelectedCellsTotal.Text = "Total Selected: " + gvlayerwiseqty.SelectedCells.Count.ToString();
        }
    }
}
