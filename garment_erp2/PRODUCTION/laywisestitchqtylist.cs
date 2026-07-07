using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PRODUCTION
{
    public partial class laywisestitchqtylist : Form
    {

        List<string> ls = new List<string>();
        DataTable dtmerg = new DataTable();

        public string _mode = string.Empty;
        public string _PONO = "";
        public string _color = "";
        public Int32 _layerno = 0;
        public Int32 _markerid = 0;

        public laywisestitchqtylist()
        {
            InitializeComponent();
        }

        private void txtmarkerid_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void laywisestitchqtylist_Load(object sender, EventArgs e)
        {
            //TXTPONO.Text = (_PONO.ToString());
            //txtmarkerid.Text = _markerid.ToString();
            //bind_alllayer();
            //bind_layerwiseqtylist();
            //this.WindowState = FormWindowState.Maximized;

        }


        public void GetTableFormate_View(int _mid)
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
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dtwaist = new DataTable();
            DataTable dtdetails = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = bal.GetWaistListbypono("GetWaistListbypono", TXTPONO.Text.Trim());
            //dt = bal.GetWaistListbypono("Getdetailsbyponowithoutsize", TXTPONO.Text.Trim());
            gvView.DataSource = null;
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

                gvView.DataSource = dt;

                //DataRow dr = dt.NewRow();
                DataTable dtinseamqty = new DataTable();

                dtinseamqty = bal.getdetailsbysizewithqtybymarkeridandcolor("getdetailsbysizewithqtybymarkeridandcolor", (TXTPONO.Text),Convert.ToInt32(txtmarkerid.Text.Trim()));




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
                        dtinseamqty1 = bal.getdetailsbysizewithqty1("getdetailsbysizewithqty1", (TXTPONO.Text), dtinseamqty.Rows[m1]["color"].ToString(), dtinseamqty.Rows[m1]["layerstatus"].ToString(), Convert.ToInt32(dtinseamqty.Rows[m1]["opid"].ToString()), Convert.ToInt32(dtinseamqty.Rows[m1]["layno"].ToString()), _mid);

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
                gvView.Columns["layerstatus"].Visible = false;
                gvView.Columns["PONO"].Width = 20;
                gvView.Columns["LAYNO"].Width = 15;
                gvView.Columns["OPID"].Width = 15;
                gvView.Columns["FACTORYNAME"].Width = 35;

            }
            this.Enabled = true;
            this.Cursor = Cursors.Default;

        }

        private void bind_alllayer()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvlayerlist.DataSource = dt;
            dt = bal.GETLAYWAISTQTYLIST("getalllaynobyid1", TXTPONO.Text.Trim(), Convert.ToInt32(txtmarkerid.Text));
            if (dt.Rows.Count > 0)
            {
                gvlayerlist.DataSource = dt;
                Common.gridcolor1(gvlayerlist);
                gvlayerlist.Columns[0].Width = 50;
                gvlayerlist.Columns[1].Width = 50;
            }

        }

        private void bind_layerwiseqtylist()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dtView = new DataTable();
            dtView = null;
            gvlayqtylist.Columns.Clear();
            dt = bal.GETLAYWAISTQTYLIST("laywiseqtyupdatebyeachoperation11", TXTPONO.Text.Trim(), Convert.ToInt32(txtmarkerid.Text));
            dtView = bal.getdashboardbypono("getdashboardbypono", TXTPONO.Text.Trim());
            if (dtView.Rows.Count > 0)
            {
                //gvView.DataSource = dtView;

                //gvView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                //gvView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                //gvView.Columns["Layerstatus"].Visible = false;

                gvlayqtylist.DataSource = dt;
                Common.gridcolor1(gvlayqtylist);
                gvlayqtylist.Columns["OPID"].Visible = false;
                //gvlayqtylist.Columns["LAYERID"].Visible = false;
                gvlayqtylist.Columns["PONO"].Visible = false;
                //gvlayqtylist.Columns["fnlQTY"].Visible = false;
                gvlayqtylist.Columns["SIZEID"].Visible = false;
                gvlayqtylist.Columns["partycuttingid"].Visible = false;

                foreach (DataGridViewRow row in gvlayqtylist.Rows)
                {
                    row.Height = 25;
                }
                foreach (DataGridViewColumn col in gvlayqtylist.Columns)
                {
                    col.Width = 65;
                }

                gvlayqtylist.Columns["OPERATIONNAME"].Width = 150;
                gvlayqtylist.Columns["color"].Width = 150;

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvlayqtylist.Columns.Add(btn);
                btn.HeaderText = "LayerQty";
                btn.Text = "Update";
                btn.Name = "btnupdatelayqty";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;
            }
        }

        private void bind_layerwiseqtylist_search()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = null;
            gvlayqtylist.Columns.Clear();
            dt = bal.GETLAYWAISTQTYLIST("laywiseqtyupdatebyeachoperation1", TXTPONO.Text.Trim(), Convert.ToInt32(txtmarkerid.Text));
            if (dt.Rows.Count > 0)
            {
                if (ls.Count() > 0)
                {
                    dt1 = dt; dtmerg = new DataTable();
                    for (int j = 0; j < ls.Count(); j++)
                    {
                        DataView dv12 = new DataView();
                        dv12 = dt.DefaultView;
                        dv12.RowFilter = "LAYNO= '" + ls[j].Trim() + "'";
                        dt1 = dv12.ToTable();
                        dtmerg.Merge(dt1);
                    }
                }
                gvlayqtylist.DataSource = null;
                gvlayqtylist.DataSource = dtmerg;
                Common.gridcolor1(gvlayqtylist);
                gvlayqtylist.Columns["OPID"].Visible = false;
                //gvlayqtylist.Columns["LAYERID"].Visible = false;
                gvlayqtylist.Columns["PONO"].Visible = false;
                //gvlayqtylist.Columns["fnlQTY"].Visible = false;
                gvlayqtylist.Columns["SIZEID"].Visible = false;
                gvlayqtylist.Columns["partycuttingid"].Visible = false;
                foreach (DataGridViewRow row in gvlayqtylist.Rows)
                {
                    row.Height = 25;
                }

                foreach (DataGridViewColumn col in gvlayqtylist.Columns)
                {
                    col.Width = 65;
                }

                gvlayqtylist.Columns["OPERATIONNAME"].Width = 150;
                gvlayqtylist.Columns["color"].Width = 150;
            }

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvlayqtylist.Columns.Add(btn);
            btn.HeaderText = "LayerQty";
            btn.Text = "Update";
            btn.Name = "btnupdatelayqty";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;

        }
        private void gvlayqtylist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == gvlayqtylist.Columns["btnupdatelayqty"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvlayqtylist["partycuttingid", e.RowIndex].Value.ToString());

                Int32 _LAYNO = 0;
                _LAYNO = Convert.ToInt32(gvlayqtylist["LAYNO", e.RowIndex].Value.ToString());

                Int32 _qty = 0;
                _qty = Convert.ToInt32(gvlayqtylist["QTY", e.RowIndex].Value.ToString());

                DataTable dt = new DataTable();
                dt = bal.updatestitchqtybypartycuttingid("updatestitchqtybypartycuttingid", _id, _qty);
                DataTable dt1 = new DataTable();
                dt1 = bal.updatestitchqtybypartycuttingid("updatecuttinglayqtyisstitch", Convert.ToInt32(gvlayqtylist["sizeid", e.RowIndex].Value.ToString()));

                MessageBox.Show(_LAYNO + "  LAYER STITCH QTY UPDATE SUCCESSFULLY");

                bind_layerwiseqtylist();
            }
        }

        private void btnviewdetails_Click(object sender, EventArgs e)
        {
            PACKING_DEPT.PACKINGSUMMARY psum = new garment_erp2.PACKING_DEPT.PACKINGSUMMARY();
            psum._pono = TXTPONO.Text.Trim();
            psum.Show();

        }
        public void sewinglineupdatation()
        {
            //sewinglineupdate
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.sewinglineupdate("sewinglineupdate", TXTPONO.Text.Trim());

            for (int k = 0; k < dt.Rows.Count; k++)
            {
                Int32 _qty = 0;
                _qty = Convert.ToInt32(dt.Rows[k]["stitchqty"].ToString());

                Int32 _partycuttingid = 0;
                _partycuttingid = Convert.ToInt32(dt.Rows[k]["PARTYCUTTINGID"].ToString());

                balacc.updatepackedqtybypartycuttingid("updatestitchqtybypartycuttingid", Convert.ToInt32(_partycuttingid), Convert.ToInt32(_qty));

            }

        }
        private void button1_Click(object sender, EventArgs e)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //DateTime layerdatetime = Convert.ToDateTime(Convert.ToDateTime(dateTimePicker1.Text).ToString("yyyy-MM-dd").ToString());

            //for (int i = 0; i < gvlayqtylist.SelectedRows.Count; i++)
            //{

            //    //Int32 _HITID = Convert.ToInt32(gvmasterpolist.SelectedRows[i].Cells["HITID"].Value);

            //    Int32 _id = 0;
            //    _id = Convert.ToInt32(gvlayqtylist.SelectedRows[i].Cells["partycuttingid"].Value.ToString());

            //    Int32 _PID = 0;
            //    _PID = Convert.ToInt32(gvlayqtylist.SelectedRows[i].Cells["PID"].Value.ToString());

            //    Int32 _LAYNO = 0;
            //    _LAYNO = Convert.ToInt32(gvlayqtylist.SelectedRows[i].Cells["LAYNO"].Value.ToString());

            //    Int32 _sizeid = 0;
            //    _sizeid = Convert.ToInt32(gvlayqtylist.SelectedRows[i].Cells["LAYERID"].Value.ToString());

            //    Int32 _qty = 0;
            //    _qty = Convert.ToInt32((gvlayqtylist.SelectedRows[i].Cells["QTY"].Value.ToString()));

            //    //dt = bal.updatestitchqtybypartycuttingid("updatestitchqtybypartycuttingid", _id, _qty);
            //    DataTable dt1 = new DataTable();
            //    dt1 = bal.updatestitchqtybypartycuttingid1("updatecuttinglayqtyisstitch", Convert.ToInt32(_sizeid), layerdatetime);

            //    DataTable dt11 = new DataTable();
            //    dt11 = bal.updateoperationwiseqty1("updateoperationwiseqty", Convert.ToInt32(_PID), Common.UserID, layerdatetime);


            //}
            //if (gvlayqtylist.SelectedRows.Count > 0)
            //{
            //    sewinglineupdatation(); 
            //    MessageBox.Show("SELECTED LAYER STITCH QTY UPDATE SUCCESSFULLY");
            //}
            //else
            //{
            //    sewinglineupdatation(); MessageBox.Show("Please Select LAYER Row");
            //}

            //bind_alllayer();
            //bind_layerwiseqtylist();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DateTime layerdatetime = Convert.ToDateTime(Convert.ToDateTime(dateTimePicker1.Text).ToString("yyyy-MM-dd").ToString());

            for (int i = 0; i < gvlayqtylist.SelectedRows.Count; i++)
            {

                //Int32 _HITID = Convert.ToInt32(gvmasterpolist.SelectedRows[i].Cells["HITID"].Value);

                Int32 _id = 0;
                _id = Convert.ToInt32(gvlayqtylist.SelectedRows[i].Cells["partycuttingid"].Value.ToString());

                Int32 _PID = 0;
                _PID = Convert.ToInt32(gvlayqtylist.SelectedRows[i].Cells["PID"].Value.ToString());

                Int32 _LAYNO = 0;
                _LAYNO = Convert.ToInt32(gvlayqtylist.SelectedRows[i].Cells["LAYNO"].Value.ToString());

                Int32 _sizeid = 0;
                _sizeid = Convert.ToInt32(gvlayqtylist.SelectedRows[i].Cells["LAYERID"].Value.ToString());

                Int32 _qty = 0;
                _qty = Convert.ToInt32((gvlayqtylist.SelectedRows[i].Cells["QTY"].Value.ToString()));

                string _OPERATIONNAME = string.Empty;
                _OPERATIONNAME = gvlayqtylist.SelectedRows[i].Cells["OPERATIONNAME"].Value.ToString();

                if (_OPERATIONNAME.ToUpper() == "TOPSTITCH")
                {
                    dt = bal.updatestitchqtybypartycuttingid("updatestitchqtybypartycuttingid", _id, _qty);

                }
                DataTable dt1 = new DataTable();
                dt1 = bal.updatestitchqtybypartycuttingid1("updatecuttinglayqtyisstitch", Convert.ToInt32(_sizeid), layerdatetime);

                DataTable dt11 = new DataTable();
                dt11 = bal.updateoperationwiseqty1("updateoperationwiseqty", Convert.ToInt32(_PID), Common.UserID, layerdatetime);


            }
            if (gvlayqtylist.SelectedRows.Count > 0)
            {
                sewinglineupdatation();
                MessageBox.Show("SELECTED LAYER STITCH QTY UPDATE SUCCESSFULLY");
            }
            else
            {
                sewinglineupdatation(); MessageBox.Show("Please Select LAYER Row");
            }

            bind_alllayer();
            bind_layerwiseqtylist();
            GetTableFormate_View(Convert.ToInt32(txtmarkerid.Text.Trim()));

        }

        private void gvlayqtylist_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            //Common.RowPostPaint(sender, e);

        }

        private void gvlayqtylist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvlayqtylist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvlayerlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvlayerlist.IsCurrentCellDirty)
            {
                gvlayerlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvlayerlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ls.Clear();
            foreach (DataGridViewRow dr in gvlayerlist.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {

                        ls.Add(dr.Cells[1].Value.ToString().ToUpper());

                    }
                }
            }
            bind_layerwiseqtylist_search();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bind_alllayer();
            bind_layerwiseqtylist();
            PNLCHANGEPONO.Visible = false;
            txtchangepono.Text = "";
            dataGridView1.DataSource = null;

        }

        private void txtchangepono_KeyDown(object sender, KeyEventArgs e)
        {
            dataGridView1.Columns.Clear();
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = null;
                dataGridView1.DataSource = null;
                dt = bal.getallitemdetailsbyname_itemmaster("GETPOWISEMARKERLISTbypono", txtchangepono.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor1(dataGridView1);
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    dataGridView1.Columns.Add(btn);
                    btn.HeaderText = "LayerQty";
                    btn.Text = "Click Me";
                    btn.Name = "btnupdatelayqty";
                    btn.Width = 90;
                    btn.UseColumnTextForButtonValue = true;
                }

            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == dataGridView1.Columns["btnupdatelayqty"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(dataGridView1["markerid", e.RowIndex].Value.ToString());
                
                string _pono = string.Empty;
                _pono = (dataGridView1["pono", e.RowIndex].Value.ToString());

                PRODUCTION.laywisestitchqtylist f = new garment_erp2.PRODUCTION.laywisestitchqtylist();
                TXTPONO.Text = _pono.Trim();
                txtmarkerid.Text = _id.ToString();

                PNLCHANGEPONO.Visible = false;
                txtchangepono.Text = "";
                dataGridView1.DataSource = null;

                GetTableFormate_View(_id);
                bind_alllayer();
                bind_layerwiseqtylist();

            }
        }

        private void btnclosedpnl_Click(object sender, EventArgs e)
        {
            PNLCHANGEPONO.Visible = false;
            txtchangepono.Text = "";
            dataGridView1.DataSource = null;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            PNLCHANGEPONO.Visible = true;
            txtchangepono.Focus();
            dataGridView1.DataSource = null;
            PNLCHANGEPONO.BringToFront();

        }

        private void gvlayerlist_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvlayerlist.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvlayerlist.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }

            lblqty.Text = sumNumbers.ToString();
        }

        private void gvlayqtylist_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvlayqtylist.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvlayqtylist.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }

            lblqty.Text = sumNumbers.ToString();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {


            //if (e.ColumnIndex == this.gvView.Columns["S"].Index)

            //{
            //    Int32 _Value = 0;
            //    _Value = Convert.ToInt32(e.Value);

            //    if (_Value.ToString() != "")

            //    {

            //        //LayerStatus
            //        e.CellStyle.BackColor = Color.White;
            //        if (this.gvView.Rows[e.ColumnIndex].Cells["s"].Value.ToString() != "0" && this.gvView.Rows[e.ColumnIndex].Cells["LayerStatus"].Value.ToString() == "OUT")
            //        {
            //            e.CellStyle.BackColor = Color.Green;
            //        }
            //        else if (this.gvView.Rows[e.ColumnIndex].Cells["m"].Value.ToString() != "0" && this.gvView.Rows[e.ColumnIndex].Cells["LayerStatus"].Value.ToString() == "OUT")
            //        {
            //            e.CellStyle.BackColor = Color.Green;
            //        }

            //        else if (this.gvView.Rows[e.ColumnIndex].Cells["xl"].Value.ToString() != "0" && this.gvView.Rows[e.ColumnIndex].Cells["LayerStatus"].Value.ToString() == "OUT")
            //        {
            //            e.CellStyle.BackColor = Color.Green;
            //        }
            //        else
            //        {
            //            e.CellStyle.BackColor = Color.Pink;
            //        }

            //    }


            //}


            //DataTable dt = new DataTable();
            //BAL_booking bal = new BAL_booking();
            //dt = null;
            //dt = bal.GetWaistListbypono("GetWaistListbypono", TXTPONO.Text.Trim());

            //for (int j = 0; j < dt.Rows.Count; j++)
            //{
            //    if (gvView.Rows[e.RowIndex].Cells["LayerStatus"].Value.ToString() == "OUT")
            //    {

            //        gvView.Rows[e.RowIndex].Cells[dt.Rows[j][0].ToString()].Style.BackColor = Color.Green;

            //    }
            //    if (gvView.Rows[e.RowIndex].Cells["LayerStatus"].Value.ToString() == "RUNNING ON LINE")
            //    {
            //        gvView.Rows[e.RowIndex].Cells[dt.Rows[j][0].ToString()].Style.BackColor = Color.Pink;

            //        //e.CellStyle.BackColor = Color.Pink;

            //    }
            //}

        }

        private void button4_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DateTime layerdatetime = Convert.ToDateTime(Convert.ToDateTime(dateTimePicker1.Text).ToString("yyyy-MM-dd").ToString());

            for (int i = 0; i < gvlayqtylist.SelectedRows.Count; i++)
            {

                //Int32 _HITID = Convert.ToInt32(gvmasterpolist.SelectedRows[i].Cells["HITID"].Value);

                Int32 _id = 0;
                _id = Convert.ToInt32(gvlayqtylist.SelectedRows[i].Cells["partycuttingid"].Value.ToString());

                Int32 _PID = 0;
                _PID = Convert.ToInt32(gvlayqtylist.SelectedRows[i].Cells["PID"].Value.ToString());

                Int32 _LAYNO = 0;
                _LAYNO = Convert.ToInt32(gvlayqtylist.SelectedRows[i].Cells["LAYNO"].Value.ToString());

                Int32 _sizeid = 0;
                _sizeid = Convert.ToInt32(gvlayqtylist.SelectedRows[i].Cells["LAYERID"].Value.ToString());

                Int32 _qty = 0;
                _qty = Convert.ToInt32((gvlayqtylist.SelectedRows[i].Cells["QTY"].Value.ToString()));

                string _OPERATIONNAME = string.Empty;
                _OPERATIONNAME = gvlayqtylist.SelectedRows[i].Cells["OPERATIONNAME"].Value.ToString();

                DataTable dt11 = new DataTable();
                dt11 = bal.UpdateRunningLayerbyLayerid("UpdateRunningLayerbyLayerid", Convert.ToInt32(_sizeid));


            }
            if (gvlayqtylist.SelectedRows.Count > 0)
            {
                sewinglineupdatation();
                MessageBox.Show("SELECTED LAYER On Running Line UPDATE SUCCESSFULLY");
            }
            else
            {
                sewinglineupdatation(); MessageBox.Show("Please Select LAYER Row");
            }

            bind_alllayer();
            bind_layerwiseqtylist();
        }

        private void gvView_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void checkForSurveyColour()
        {

            foreach (DataGridViewRow row in gvView.Rows)
            {
                try
                {
                    string CNumColour = string.Empty;
                    CNumColour = gvView.CurrentRow.Cells["Layerstatus"].FormattedValue.ToString();
                    if (CNumColour != null)
                    {
                        foreach (DataGridViewCell cells in row.Cells)
                        {
                            if (CNumColour == "OUT")
                            {
                                cells.Style.ForeColor = Color.Green;

                            }
                            else
                            {
                                cells.Style.ForeColor = Color.Black;
                            }
                            if (CNumColour == "RUNNING ON LINE")
                            {
                                cells.Style.ForeColor = Color.Pink;

                            }

                            else
                            {
                                cells.Style.ForeColor = Color.Black;
                            }
                        }
                    }


                }
                catch (System.Exception ex)
                {

                }
            }


        }
        private void gvView_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            //if (gvView.Rows[e.RowIndex].Cells["LayerStatus"].Value.ToString() == "OUT")
            //{

            //    gvView.Rows[e.RowIndex].Cells[dt.Rows[j][0].ToString()].Style.BackColor = Color.Green;

            //}
            //if (gvView.Rows[e.RowIndex].Cells["LayerStatus"].Value.ToString() == "RUNNING ON LINE")
            //{
            //    gvView.Rows[e.RowIndex].Cells[dt.Rows[j][0].ToString()].Style.BackColor = Color.Pink;

            //    //e.CellStyle.BackColor = Color.Pink;

            //}

            DataGridViewRow tblrow = gvView.Rows[e.RowIndex];

            
            if (tblrow.Cells["LayerStatus"].Value.ToString().ToUpper() == "RUNNING ON LINE")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.Cells[0].Style.BackColor = Color.WhiteSmoke;
                tblrow.Cells[1].Style.BackColor = Color.WhiteSmoke;
                tblrow.Cells[2].Style.BackColor = Color.WhiteSmoke;
                tblrow.Cells[3].Style.BackColor = Color.WhiteSmoke;
                tblrow.Cells[4].Style.BackColor = Color.WhiteSmoke;
                tblrow.Cells[5].Style.BackColor = Color.WhiteSmoke;
                tblrow.Cells[6].Style.BackColor = Color.WhiteSmoke;

            }


            if (tblrow.Cells["LayerStatus"].Value.ToString().ToUpper() == "OUT")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.Cells[0].Style.BackColor = Color.WhiteSmoke;
                tblrow.Cells[1].Style.BackColor = Color.WhiteSmoke;
                tblrow.Cells[2].Style.BackColor = Color.WhiteSmoke;
                tblrow.Cells[3].Style.BackColor = Color.WhiteSmoke;
                tblrow.Cells[4].Style.BackColor = Color.WhiteSmoke;
                tblrow.Cells[5].Style.BackColor = Color.WhiteSmoke;
                tblrow.Cells[6].Style.BackColor = Color.WhiteSmoke;

            }

        }
        private void gvView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void PNLCHANGEPONO_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
