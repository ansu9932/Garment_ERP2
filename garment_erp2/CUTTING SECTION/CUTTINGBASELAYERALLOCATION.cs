using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.CUTTING_SECTION
{
    public partial class CUTTINGBASELAYERALLOCATION : Form
    {
        List<string> ls = new List<string>();
        Int32 _Mid = 0;
        public string _PONO = string.Empty;
        public Int32 _MID = 0;
        public Int32 _layno = 0;

        DataTable dtmerge = new DataTable();
        DataTable dtmerge_exportexcell = new DataTable();


        public CUTTINGBASELAYERALLOCATION()
        {
            InitializeComponent();
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = null; dataGridView1.Columns.Clear();
                dataGridView1.DataSource = null;
                dt = bal.getallitemdetailsbyname_itemmaster("GETPOWISEMARKERLISTbypono", txtpono.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor1(dataGridView1);



                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    dataGridView1.Columns.Add(btn);
                    btn.HeaderText = "markercuttigprint";
                    btn.Text = "LAY MARKER PRINT";
                    btn.Name = "btncuttngmarkerprint";
                    btn.Width = 120;
                    btn.UseColumnTextForButtonValue = true;

                    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                    dataGridView1.Columns.Add(btn1);
                    btn1.HeaderText = "cuttingprint";
                    btn1.Text = "REPORT PRINT";
                    btn1.Name = "btncuttngmarkerprint1";
                    btn1.Width = 120;
                    btn1.UseColumnTextForButtonValue = true;


                    DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

                    dataGridView1.Columns.Add(btn2);
                    btn2.HeaderText = "LayerDetails";
                    btn2.Text = "Details";
                    btn2.Name = "btncuttngmarkerprint11";
                    btn2.Width = 120;
                    btn2.UseColumnTextForButtonValue = true;

                }
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Final Cutting Report?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                DataTable dsmainprint = new DataTable();
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();
                dsmainprint = null;
                BAL_booking bal = new BAL_booking();
                dsmainprint = bal._getsummaryreport_cuttingdept("getsummaryreport_cuttingdept", (txtpono.Text.Trim()));

                if (dsmainprint.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report("Copy of Copy of finalcuttingreport", "", dsmainprint, "L");
                    r.Show();
                }
                this.Enabled = true;


            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ls.Clear();
            BAL_booking bal = new BAL_booking();
          
            if (e.ColumnIndex == dataGridView1.Columns["btncuttngmarkerprint"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(dataGridView1["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (dataGridView1["pono", e.RowIndex].Value.ToString());

                string _clor = string.Empty;
                _clor = (dataGridView1["color", e.RowIndex].Value.ToString());
                string _fcyname = string.Empty;
                _fcyname = (dataGridView1["fcyname", e.RowIndex].Value.ToString());
                lblfcyname.Text = _fcyname;
                lblcolorname.Text = _clor.ToUpper();

                bal = new BAL_booking();
                DataTable merge = new DataTable();
                DataTable dsmainprint = new DataTable();

                dsmainprint = bal.GETCUTTINGREPORT1("GETCUTTINGREPORT", (_pono), _clor);

                if (dsmainprint.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report("Copy (2) of Copy of cuttinglaypapaperreport", "", dsmainprint, "L");
                    r.Show();
                }


            }
            else if (e.ColumnIndex == dataGridView1.Columns["btncuttngmarkerprint1"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(dataGridView1["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (dataGridView1["pono", e.RowIndex].Value.ToString());

                string _color = string.Empty;
                _color = (dataGridView1["color", e.RowIndex].Value.ToString());
                lblcolorname.Text = _color.ToUpper();

                string _fcyname = string.Empty;
                _fcyname = (dataGridView1["fcyname", e.RowIndex].Value.ToString());
                lblfcyname.Text = _fcyname;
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

            else if (e.ColumnIndex == dataGridView1.Columns["btncuttngmarkerprint11"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(dataGridView1["markerid", e.RowIndex].Value.ToString());

                _Mid = _id;
                _MID = _id;
                string _pono = string.Empty;
                _pono = (dataGridView1["pono", e.RowIndex].Value.ToString());

                string _clor = string.Empty;
                _clor = (dataGridView1["color", e.RowIndex].Value.ToString());
                lblcolorname.Text = _clor.Trim();
                string _fcyname = string.Empty;
                _fcyname = (dataGridView1["fcyname", e.RowIndex].Value.ToString());
                lblfcyname.Text = _fcyname;
                pnlView.Visible = true;
                tbl.Visible = true;
                gvView.DataSource = null;
                GetTableFormate_View(_id);
                getlaynowiseqty(_pono, _id);
                GetTableFormate_View_Allocation();
            }
        }

        private void button6_Click(object sender, EventArgs e)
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
            DataTable dsmainprint = new DataTable();
            this.Text = this.Text + "     [Searching Please Wait...]    ";
            this.Enabled = false;
            System.Data.DataTable dtreport = new System.Data.DataTable();
            dsmainprint = null;
            BAL_booking bal = new BAL_booking();
            dsmainprint = new DataTable();
            DataTable dtlayerbase = new DataTable();
            dsmainprint = bal.GetLayerwiseCuttingQtybypono_newLayerbase1("GetLayerwiseCuttingQtybypono_newLayerbase1", (txtpono.Text.Trim()), _Mid);

            if (ls.Count() > 0)
            {
                dsmainprint = new DataTable();
                for (int k = 0; k < ls.Count(); k++)
                {

                    int _layno = 0;
                    _layno = Convert.ToInt32(ls[k]);
                    dtlayerbase = bal.GetLayerwiseCuttingQtybypono_newLayerbase("GetLayerwiseCuttingQtybypono_newLayerbase", (txtpono.Text.Trim()), _Mid, _layno);
                    dsmainprint.Merge(dtlayerbase);

                }
            }

            if (dsmainprint.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report("LayerwiseReport", "", dsmainprint, "L");
                r.Show();
            }
            this.Enabled = true;
            this.Text = "     [Cutting Report]    ";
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
        private void btnClosed_Click(object sender, EventArgs e)
        {
            pnlView.Visible = false;
            tbl.Visible = false;
        }

        private void gvView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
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

        private void button3_Click(object sender, EventArgs e)
        {
            DataTable dsmainprint = new DataTable();
            this.Text = this.Text + "     [Searching Please Wait...]    ";
            this.Enabled = false;
            System.Data.DataTable dtreport = new System.Data.DataTable();
            dsmainprint = null;
            BAL_booking bal = new BAL_booking();
            dsmainprint = bal.GetLayerwiseCuttingQtybypono("GetLayerwiseCuttingQtybypono", (txtpono.Text.Trim()));

            if (dsmainprint.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report("LayerwiseReport", "", dsmainprint, "L");
                r.Show();
            }
            this.Enabled = true;
            this.Text = "     [Cutting Report]    ";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DataTable dsmainprint = new DataTable();
            this.Text = this.Text + "     [Searching Please Wait...]    ";
            this.Enabled = false;
            System.Data.DataTable dtreport = new System.Data.DataTable();
            dsmainprint = null;
            BAL_booking bal = new BAL_booking();
            dsmainprint = bal.Layerwise_output_Print("Layerwise_output_Print", (txtpono.Text.Trim()));

            if (dsmainprint.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report("LayerwiseReport - Copy", "", dsmainprint, "L");
                r.Show();
            }
            this.Enabled = true;
            this.Text = "     [Cutting Report]    ";
        }
        private void bind_listoperation()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.UPDATESEQPOID("getlist_operation1", Convert.ToInt32(1));
            gvoperationlist.DataSource = dt;
            Common.gridcolor2(gvoperationlist);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bind_listoperation();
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



        public void GetTableFormate_View_Allocation()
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
            dataGridView2.DataSource = null;
            dt = new DataTable();

            dc1 = new DataColumn("Layno", typeof(string));
            dt.Columns.Add(dc1);
            dc2 = new DataColumn("PONO", typeof(string));
            dt.Columns.Add(dc2);
            dc3 = new DataColumn("COLOR", typeof(string));
            dt.Columns.Add(dc3);
            dc5 = new DataColumn("OPERATIONNAME", typeof(string));
            dt.Columns.Add(dc5);
            dc4 = new DataColumn("OPID", typeof(string));
            dt.Columns.Add(dc4);

            dc6 = new DataColumn("LayerStatus", typeof(string));
            dt.Columns.Add(dc6);

            dc7 = new DataColumn("factoryname", typeof(string));
            dt.Columns.Add(dc7);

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

                dataGridView2.DataSource = dt;

                //DataRow dr = dt.NewRow();
                DataTable dtinseamqty = new DataTable();

                dtinseamqty = bal.GetWaistListbypono("getdetailsbysizewithqty", (txtpono.Text));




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
                        dr[r + 4] = dtinseamqty.Rows[m1]["opid"].ToString();
                        dr[r + 5] = dtinseamqty.Rows[m1]["layerstatus"].ToString();
                        dr[r + 6] = dtinseamqty.Rows[m1]["factoryname"].ToString();

                        DataTable dtinseamqty1 = new DataTable();
                        int _ttlqty = 0;
                        dtinseamqty1 = bal.getdetailsbysizewithqty1("getdetailsbysizewithqty1", (txtpono.Text), dtinseamqty.Rows[m1]["color"].ToString(), dtinseamqty.Rows[m1]["layerstatus"].ToString(), Convert.ToInt32(dtinseamqty.Rows[m1]["opid"].ToString()), Convert.ToInt32(dtinseamqty.Rows[m1]["layno"].ToString()), _MID);

                        for (int m11 = 1; m11 <= dtinseamqty1.Rows.Count; m11++)
                        {
                            int mx = 0;
                            mx = dataGridView2.Columns[dtinseamqty1.Rows[m11 - 1]["size"].ToString()].Index;

                            //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                            dr[mx] = dtinseamqty1.Rows[m11 - 1]["cutqty"].ToString(); //dtinseamqty[m1 - 1].balanceqty;
                            _ttlqty = _ttlqty + Convert.ToInt32(dtinseamqty1.Rows[m11 - 1]["cutqty"].ToString());


                        }
                        dr["Total"] = _ttlqty.ToString();
                        dt.Rows.Add(dr);
                    }

                }
                dataGridView2.DataSource = dt;
                Common.gridcolor2(dataGridView2);
                dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dataGridView2.Columns["layerstatus"].Visible = false;


            }
            this.Enabled = true;
            this.Cursor = Cursors.Default;

        }

        private DataTable GetPartycuttingidbysizeandponoandcolorandmarkerid(string _sz, string _color,Int32 _mid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GetPartycuttingidbysizeandponoandcolorandmarkerid("GetPartycuttingidbysizeandponoandcolorandmarkerid",
                txtpono.Text.Trim(), _sz.ToString(), Convert.ToInt32(_mid), _color.ToString());
            if (dt.Rows.Count > 0)
            {
                return dt;
            }
            return dt;
        }
        public bool CheckLayerIdExistOrNot(Int32 _Layerid, Int32 _ProductionOpid)
        {
            bool Flage = true;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.CheckLayeridbaseoperationbaseexistornot("CheckLayeridbaseoperationbaseexistornot", _Layerid, _ProductionOpid);
            if (dt.Rows.Count > 0)
            {
                Flage = false;
            }

            return Flage;
        }
        private void btngeneratebarcode_Click(object sender, EventArgs e)
        {
            dtmerge = null;
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _cnt = 0;
            if (chkSelectFcy.Checked == true)
            {
                foreach (DataGridViewRow dr11 in gvlayqtylist.Rows)
                {
                    this.Enabled = false;

                    _cnt = _cnt + 1;
                    foreach (DataGridViewRow dr in gvoperationlist.Rows)
                    {
                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                            {
                                Int32 _poid = 0;
                                Int32 _partycuttingid = 0;
                                Int32 _SIZEID = 0;

                                DataTable dtpoid = new DataTable();
                                dtpoid = GetPartycuttingidbysizeandponoandcolorandmarkerid(dr11.Cells["size1"].Value.ToString(), dr11.Cells["color"].Value.ToString(),Convert.ToInt32(dr11.Cells["markerid"].Value.ToString()));
                                if (dtpoid.Rows.Count > 0)
                                {
                                    _poid = Convert.ToInt32(dtpoid.Rows[0]["poid"].ToString());
                                    _partycuttingid = Convert.ToInt32(dtpoid.Rows[0]["partycuttingid"].ToString());
                                    _SIZEID = Convert.ToInt32(dtpoid.Rows[0]["SIZEID"].ToString());
                                }
                                //var getpoid = (from x in context.partywisecuttingdetails
                                //               where x.partycuttingid == Convert.ToInt32(dr11.Cells["partycuttingid"].Value.ToString())
                                //               select x.poid).ToList();
                                //if (getpoid.Count() > 0) { _poid = Convert.ToInt32(getpoid[0].Value.ToString()); }

                                if (CheckLayerIdExistOrNot(Convert.ToInt32(dr11.Cells["LAYERID"].Value.ToString()), Convert.ToInt32(dr.Cells["productionopid"].Value.ToString())).Equals(true))
                                {

                                    App_Code.productionbarcodedetail b = new garment_erp2.App_Code.productionbarcodedetail()
                                    {

                                        datetime = DateTime.Now,
                                        productionopid = Convert.ToInt32(dr.Cells["productionopid"].Value.ToString()),
                                        regid = Common.UserID,
                                        actualqty = 0,
                                        barcode = Convert.ToInt32(txtpono.Text) + Convert.ToInt32(dr.Cells["productionopid"].Value.ToString()),
                                        layerid = Convert.ToInt32(dr11.Cells["LAYERID"].Value.ToString()),
                                        partycuttingid = Convert.ToInt32(_partycuttingid),
                                        sizeid = Convert.ToInt32(_SIZEID),
                                        qty = Convert.ToInt32(dr11.Cells["qty"].Value.ToString()),
                                        isscanning = false,
                                        pono = txtpono.Text.Trim(),
                                        operationstatus = "OPEN",
                                        markerid = Convert.ToInt32(dr11.Cells["markerid"].Value.ToString()),
                                        isactive = true,
                                        color = dr11.Cells["COLOR"].Value.ToString(),
                                        barcodenumber = "",
                                        poid = _poid,
                                        fcyid = Convert.ToInt32(ddlfactoryname.SelectedValue.ToString()),
                                        LayerStatus = "RUNNING ON LINE",
                                        LayerRunningdt = DateTime.Now,
                                        donumber = 0,
                                        unitprice = decimal.Zero,
                                    };
                                    context.productionbarcodedetails.InsertOnSubmit(b);
                                    context.SubmitChanges();
                                }
                                else
                                {
                                    MessageBox.Show(dr11.Cells["SIZE1"].Value.ToString() + " SIZE ALRDY ALLOCATED WITH OPERATION" + dr.Cells["OPERATIONNAME"].Value.ToString());
                                    continue;
                                }

                            }
                        }

                    }

                }
                this.Enabled = true;
                gvlayqtylist.DataSource = null;
                //EachMakerBaseLayerwiseTotalCutqty();

                bind_listoperation(); GetTableFormate_View_Allocation();
                MessageBox.Show("LAYER WISE OPERATION ALLOCATED.Please Check 3rd Tab");
            }
            else
            {
                MessageBox.Show("Please Select Factory.");
            }
        }

        private void gvSummaryRelationShip_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        private void deletebypolist()
        {
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            balm.deletedroppolistbyuserid("deletedroppolistbyuserid", Common.UserID);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            //VIEW REPORT

            DataTable dtrel = new DataTable();
            BAL_booking bal = new BAL_booking();
            dtrel = bal.GetRelationshipqty("Getallrelationship_LayerPlanning");

            gvrelationlist.DataSource = dtrel;
            gvrelationlist.Columns[1].Visible = false;


            foreach (DataGridViewRow dr2 in gvrelationlist.Rows)
            {
                dr2.Cells[0].Value = true;
            }
            deletebypolist();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            viewsizewiseqty();
        }

        public void viewsizewiseqty()
        {

            gvSummaryRelationShip.Columns.Clear();
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = balm.BIND_BRANDNAME1("posummaryonlypolicetrouser_waist", txtpono.Text.Trim());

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
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);


                gvSummaryRelationShip.DataSource = dt;

                dtinseamwiseqty = balm.factorywisepolicetrssummary("factorywisepolicetrssummary", lblcolorname.Text.Trim().ToUpper(), lblfcyname.Text.Trim().ToUpper());

                BAL_booking bal1 = new BAL_booking();
                DataTable dtrel = new DataTable();
                dtrel = bal1.GetRelationshipqty("Getallrelationship");

                ls.Clear();
                foreach (DataGridViewRow dr in gvrelationlist.Rows)
                {
                    if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {

                            ls.Add(dr.Cells[2].Value.ToString().ToUpper());

                        }
                    }
                }

                int m1 = 1;

                DataTable newdt = new DataTable();
                DataTable newdt1 = new DataTable();
                BAL_booking bal = new BAL_booking();

                gvSummaryRelationShip.DataSource = dt;
                DataTable n1 = new DataTable();
                // foreach (DataGridViewRow dr1 in gvcolor.Rows)
                //{

                newdt = bal.packinglistsummaryreport1("polistbrifdetails_allcolor", txtpono.Text.Trim(), lblcolorname.Text.Trim().ToUpper());
                n1.Merge(newdt);
                //}
                newdt = n1;

                Int32 _mc = 0;
                foreach (DataGridViewRow drs in gvlayerwiseqty.Rows)
                {

                    if (Convert.ToBoolean(drs.Cells[0].Value) == true)
                    {
                        _mc = _mc + 1;
                    }
                }
                if (_mc > 0)
                {
                    newdt = new DataTable();
                    n1 = new DataTable();
                    foreach (DataGridViewRow dr11 in gvlayerwiseqty.Rows)
                    {
                        if (Convert.ToBoolean(dr11.Cells[0].Value) == true)
                        {
                            balm = new BAL_MASTERCHART();

                            newdt = balm.getalllaynobyid1("getalllaynobyid1bysize", dr11.Cells["layno"].Value.ToString());
                            n1.Merge(newdt);
                        }
                    }
                    newdt = n1;
                    DataTable newdt11 = new DataTable();
                    newdt1 = newdt;

                    Int32 _sum = 0;
                    DataRow dr_POQTY = dt.NewRow();
                    dr_POQTY[0] = "";
                    Int32 _szqty = 0;
                    dr_POQTY[1] = "CUT QTY";

                    for (m1 = 1; m1 <= (dtwaist.Rows.Count); m1++)
                    {

                        DataView dv11 = new DataView();
                        dv11 = newdt1.DefaultView;
                        dv11.RowFilter = "size= '" + dtwaist.Rows[m1 - 1]["size"].ToString().Trim() + "'";
                        newdt11 = dv11.ToTable();

                        int ttlsizeqty = 0;
                        for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                        {
                            int mx = 0;

                            mx = gvSummaryRelationShip.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;

                            ttlsizeqty = ttlsizeqty + Convert.ToInt32(newdt11.Rows[m11]["CUT_QTY"].ToString());
                            dr_POQTY[mx] = ttlsizeqty.ToString();

                            _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["CUT_QTY"].ToString());
                        }



                        //dr[k + 1] = "TOTAL";

                    }
                    dr_POQTY["TOTAL"] = _sum;
                    dt.Rows.Add(dr_POQTY);
                }
                else
                {
                    n1 = new DataTable();
                    DataTable newdt11 = new DataTable();
                    //foreach (DataGridViewRow dr1 in gvcolor.Rows)
                    //{
                    newdt = bal.packinglistsummaryreport1("polistbrifdetails_allcolor", txtpono.Text.Trim(), lblcolorname.Text.Trim().ToUpper());
                    n1.Merge(newdt);
                    //}
                    newdt = n1;
                    newdt11 = newdt;
                    newdt1 = newdt;
                    for (int i = 0; i < ls.Count(); i++)
                    {
                        Int32 _sum = 0;
                        DataRow dr_POQTY = dt.NewRow();
                        dr_POQTY[0] = "";
                        Int32 _szqty = 0;
                        dr_POQTY[1] = ls[i].ToString().ToUpper();

                        for (m1 = 1; m1 <= (dtwaist.Rows.Count); m1++)
                        {

                            DataView dv11 = new DataView();
                            dv11 = newdt1.DefaultView;
                            dv11.RowFilter = "size= '" + dtwaist.Rows[m1 - 1]["size"].ToString().Trim() + "'";
                            newdt11 = dv11.ToTable();

                            int ttlsizeqty = 0;
                            for (int m11 = 1; m11 <= (newdt11.Rows.Count); m11++)
                            {
                                int mx = 0;

                                mx = gvSummaryRelationShip.Columns[newdt11.Rows[m11 - 1]["size"].ToString().Trim()].Index;

                                ttlsizeqty = ttlsizeqty + Convert.ToInt32(newdt11.Rows[m11 - 1][ls[i].ToString().ToUpper()].ToString());
                                dr_POQTY[mx] = ttlsizeqty.ToString();

                                _sum = _sum + Convert.ToInt32(newdt11.Rows[m11 - 1][ls[i].ToString().ToUpper()].ToString());
                            }

                        }


                        //dr[k + 1] = "TOTAL";
                        dr_POQTY["TOTAL"] = _sum;
                        dt.Rows.Add(dr_POQTY);

                    }

                }


                //dr[k + 1] = "TOTAL";


            }

            gvSummaryRelationShip.DataSource = dt;

            for (int ks = 0; ks < gvSummaryRelationShip.Columns.Count - 1; ks++)
            {
                gvSummaryRelationShip.Columns[ks].Width = 50;
            }
            gvSummaryRelationShip.Columns["TYPE"].Width = 90;
            foreach (DataGridViewRow dr1111111 in gvSummaryRelationShip.Rows)
            {
                dr1111111.Height = 40;
            }

            Common.gridcolor2(gvSummaryRelationShip);


            dtmerge_exportexcell = dt;
        }

        private void CUTTINGBASELAYERALLOCATION_Load(object sender, EventArgs e)
        {

        }

        private void btnok_Click(object sender, EventArgs e)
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
    }
}
