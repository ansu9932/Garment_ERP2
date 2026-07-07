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
    public partial class POWISECUTTING : Form
    {
        List<string> ls = new List<string>();
        Int32 _Mid = 0;

        public POWISECUTTING()
        {
            InitializeComponent();
        }

        private void POWISECUTTING_Load(object sender, EventArgs e)
        {
            //BIND_POCUTQTY();
            this.WindowState = FormWindowState.Maximized;
            txtpono.Focus();
        }

        private void BIND_POCUTQTY()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.Getsubcategorynamebyid22("GETPOWISEMARKERLIST");
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor1(dataGridView1);

            }
        }

        private void txtpono_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Int32 _ITEMID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["markerid"].Value.ToString());
            if (_ITEMID > 0)
            {
                NEWMARKERFORMAT c = new NEWMARKERFORMAT();
                c._mid = _ITEMID;
                this.Close();
                c.WindowState = FormWindowState.Maximized;
                c.Show();
            }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }
        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            //if (CHKDAILYREPORT.Checked == false)
            //{
            //    Int32 _ITEMID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["markerid"].Value.ToString());
            //    if (_ITEMID > 0)
            //    {
            //        NEWMARKERFORMAT c = new NEWMARKERFORMAT();
            //        c._mid = _ITEMID;
            //        this.Close();
            //        c.WindowState = FormWindowState.Maximized;
            //        c.Show();
            //    }
            //}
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
                dsmainprint = bal.Getsummaryreportbypono1("Getsummaryreportbypono", (txtpono.Text.Trim()));

                if (dsmainprint.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.GetInvoiceListbyLandmarkVAT("Copy of finalcuttingreport", "", dsmainprint, "L");
                    r.Show();
                }
                this.Enabled = true;


            }
        }

        private void CHKDAILYREPORT_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKDAILYREPORT.Checked == true)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.BINDDDL2_username("getdailycuttinglist");
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);

                }

            }
            else { dataGridView1.DataSource = null; }
        }

        private void chkoperationwiselayqty_CheckedChanged(object sender, EventArgs e)
        {
            if (chkoperationwiselayqty.Checked == true)
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = null;
                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();

                dt = bal.getallitemdetailsbyname_itemmaster("GETPOWISEMARKERLISTbypono", txtpono.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor1(dataGridView1);
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    dataGridView1.Columns.Add(btn);
                    btn.HeaderText = "OperationAllocation";
                    btn.Text = "Click Me";
                    btn.Name = "btnupdatelayqty";
                    btn.Width = 120;
                    btn.UseColumnTextForButtonValue = true;

                }
            }
            else
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = null;
                dataGridView1.DataSource = null;
                dt = bal.getallitemdetailsbyname_itemmaster("GETPOWISEMARKERLISTbypono", txtpono.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor1(dataGridView1);

                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ls.Clear();
            BAL_booking bal = new BAL_booking();
            if (chkoperationwiselayqty.Checked == true)
            {
                if (e.ColumnIndex == dataGridView1.Columns["btnupdatelayqty"].Index && e.RowIndex >= 0)
                {
                    //gvmerchbuyerenquirylist.DataSource = null;
                    Int32 _id = 0;
                    _id = Convert.ToInt32(dataGridView1["markerid", e.RowIndex].Value.ToString());
                    string _pono = string.Empty;
                    _pono = (dataGridView1["pono", e.RowIndex].Value.ToString());

                    //CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE f = new garment_erp2.CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE();
                    CUTTING_SECTION.LayerwiseOperationAllocation f = new garment_erp2.CUTTING_SECTION.LayerwiseOperationAllocation();

                    f._PONO = (dataGridView1["pono", e.RowIndex].Value.ToString());
                    f._MID = Convert.ToInt32(dataGridView1["markerid", e.RowIndex].Value.ToString());
                    this.Close();
                    f.Show();

                }
            }
            else if (e.ColumnIndex == dataGridView1.Columns["btncuttngmarkerprint"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(dataGridView1["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (dataGridView1["pono", e.RowIndex].Value.ToString());

                string _clor = string.Empty;
                _clor = (dataGridView1["color", e.RowIndex].Value.ToString());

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
                string _pono = string.Empty;
                _pono = (dataGridView1["pono", e.RowIndex].Value.ToString());

                string _clor = string.Empty;
                _clor = (dataGridView1["color", e.RowIndex].Value.ToString());
                pnlView.Visible = true;

                gvView.DataSource = null;
                GetTableFormate_View(_id);
                getlaynowiseqty(_pono, _id);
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
                        dtlayerbase = bal.getdetailsbysizewithqty_new_layerChecked("getdetailsbysizewithqty_new_layerChecked", (txtpono.Text), _mid,_layno);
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
                        dtinseamqty1 = bal.getdetailsbysizewithqty11("getdetailsbysizewithqty11", (txtpono.Text), dtinseamqty.Rows[m1]["color"].ToString(), Convert.ToInt32(dtinseamqty.Rows[m1]["layno"].ToString()),_mid);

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

        private void button1_Click(object sender, EventArgs e)
        {
            if (chkmergepo.Checked == false)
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
                    DataTable merge = new DataTable();

                    dsmainprint = bal.GETCUTTINGREPORT("GETCUTTINGREPORT", (txtpono.Text.Trim()));

                    if (dsmainprint.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report("Copy (2) of Copy of cuttinglaypapaperreport", "", dsmainprint, "L");
                        r.Show();
                    }
                    this.Enabled = true;

                }
            }
            else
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
                    DataTable merge = new DataTable();
                    foreach (DataGridViewRow dr in dataGridView1.Rows)
                    {
                        dsmainprint = bal.GETCUTTINGREPORT("GETCUTTINGREPORT", (dr.Cells["pono"].Value.ToString()));
                        merge.Merge(dsmainprint);
                    }

                    if (merge.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report("Copy (2) of Copy of cuttinglaypapaperreport", "", merge, "L");
                        r.Show();
                    }
                    this.Enabled = true;

                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dt = bal.GetcuttingReport_SummaryList_DATE_FROM_TO("GETPOWISEMARKERLISTbypono_fromandto", Convert.ToDateTime(dateTimePicker1.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dateTimePicker2.Text.Trim()).ToString("dd/MMM/yyyy"));
            if (dt.Rows.Count > 0)
            {

                dataGridView1.DataSource = dt;
                Common.gridcolor2(dataGridView1);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                dataGridView1.Columns.Add(btn);
                btn.HeaderText = "markercuttigprint";
                btn.Text = "CUTTING MARKER PRINT";
                btn.Name = "btncuttngmarkerprint";
                btn.Width = 120;
                btn.UseColumnTextForButtonValue = true;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                dataGridView1.Columns.Add(btn1);
                btn1.HeaderText = "cuttingprint";
                btn1.Text = "CUTTING REPORT PRINT";
                btn1.Name = "btncuttngmarkerprint1";
                btn1.Width = 120;
                btn1.UseColumnTextForButtonValue = true;

            }
        }

        private void chkmergepo_CheckedChanged(object sender, EventArgs e)
        {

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

        private void btnClosed_Click(object sender, EventArgs e)
        {
            pnlView.Visible = false;
        }

        private void gvView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvlayerwiseqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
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
                    dtlayerbase = bal.GetLayerwiseCuttingQtybypono_newLayerbase("GetLayerwiseCuttingQtybypono_newLayerbase", (txtpono.Text.Trim()), _Mid,_layno);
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

        private void gvView_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            //DataGridViewRow tblrow = gvView.Rows[e.RowIndex];

            //Int32 _CNT = 0;
            //_CNT = gvView.ColumnCount;
            //gvView.Rows[e.RowIndex].Cells[_CNT].Style.BackColor = Color.BurlyWood;
        }
    }
}
