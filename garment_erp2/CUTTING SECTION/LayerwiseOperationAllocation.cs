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
    public partial class LayerwiseOperationAllocation : Form
    {
        public string _PONO = string.Empty;
        public Int32 _MID = 0;
        public Int32 _layno = 0;

        DataTable dtmerge = new DataTable();

        public LayerwiseOperationAllocation()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void LayerwiseOperationAllocation_Load(object sender, EventArgs e)
        {
            TXTPONO.Text = (_PONO.ToString());
            TXTMARKERID.Text = _MID.ToString();
            txtlayno.Text = _layno.ToString();
            EachMakerBaseLayerwiseTotalCutqty();

            bind_listoperation();
            this.WindowState = FormWindowState.Maximized;
        }

        private void bind_layerwiseqtylist()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvlayqtylist.Columns.Clear();
            dt = bal.getlaywiseqtyallocationeachoperation("getlaywiseqtyallocationeachoperation", (TXTPONO.Text.Trim()), Convert.ToInt32(TXTMARKERID.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                gvlayqtylist.DataSource = dt;
                Common.gridcolor1(gvlayqtylist);
                gvlayqtylist.Columns["partycuttingid"].Visible = false;


            }

        }
        private void EachMakerBaseLayerwiseTotalCutqty()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null; gvLayerbaseTotalCutqty.DataSource = dt;
            dt = bal.EachMakerBaseLayerwiseTotalCutqty_mID("EachMakerBaseLayerwiseTotalCutqty", (TXTPONO.Text.Trim()), Convert.ToInt32(TXTMARKERID.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                gvLayerbaseTotalCutqty.DataSource = dt;
                Common.gridcolor1(gvLayerbaseTotalCutqty);
                gvLayerbaseTotalCutqty.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvLayerbaseTotalCutqty.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;



            }

        }

        private void EachMakerBaseLayerwiseTotalCutqty_Sizewise(string _pono, Int32 _mid, Int32 _LAYNO)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvlayqtylist.DataSource = dt;

            dt = bal.EachMakerBaseLayerwiseTotalCutqty_Sizewise("EachMakerBaseLayerwiseTotalCutqty_Sizewise", (TXTPONO.Text.Trim())
                , Convert.ToInt32(TXTMARKERID.Text.Trim()), Convert.ToInt32(txtlayno.Text.Trim()));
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

        private void bind_listoperation()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.UPDATESEQPOID("getlist_operation1", Convert.ToInt32(1));
            gvoperationlist.DataSource = dt;
            Common.gridcolor2(gvoperationlist);

        }
        private void bind_layerwiseqtylist1()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvlayqtylist.Columns.Clear();
            dt = bal.GETLAYWAISTQTYLIST("GETLAYWAISTQTYLIST1", TXTPONO.Text.Trim(), Convert.ToInt32(TXTMARKERID.Text));
            if (dt.Rows.Count > 0)
            {
                gvlayqtylist.DataSource = dt;
                Common.gridcolor1(gvlayqtylist);
                gvlayqtylist.Columns["USERNAME"].Visible = false;
                //gvlayqtylist.Columns["LAYERID"].Visible = false;
                gvlayqtylist.Columns["PONO"].Visible = false;
                gvlayqtylist.Columns["LayQty"].Visible = false;
                gvlayqtylist.Columns["ration"].Visible = false;
                //gvlayqtylist.Columns["SIZEID"].Visible = false;
                gvlayqtylist.Columns["MARKERITEMID"].Visible = false;
                //gvlayqtylist.Columns["partycuttingid"].Visible = false;

            }

        }

        private DataTable GetPartycuttingidbysizeandponoandcolorandmarkerid(string _sz, string _color)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GetPartycuttingidbysizeandponoandcolorandmarkerid("GetPartycuttingidbysizeandponoandcolorandmarkerid",
                TXTPONO.Text.Trim(), _sz.ToString(), Convert.ToInt32(TXTMARKERID.Text), _color.ToString());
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
                                dtpoid = GetPartycuttingidbysizeandponoandcolorandmarkerid(dr11.Cells["size1"].Value.ToString(), dr11.Cells["color"].Value.ToString());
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
                                        barcode = Convert.ToInt32(TXTPONO.Text) + Convert.ToInt32(dr.Cells["productionopid"].Value.ToString()),
                                        layerid = Convert.ToInt32(dr11.Cells["LAYERID"].Value.ToString()),
                                        partycuttingid = Convert.ToInt32(_partycuttingid),
                                        sizeid = Convert.ToInt32(_SIZEID),
                                        qty = Convert.ToInt32(dr11.Cells["qty"].Value.ToString()),
                                        isscanning = false,
                                        pono = TXTPONO.Text.Trim(),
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
                EachMakerBaseLayerwiseTotalCutqty();

                bind_listoperation(); GetTableFormate_View();
                MessageBox.Show("LAYER WISE OPERATION ALLOCATED.");
            }
            else
            {
                MessageBox.Show("Please Select Factory.");
            }
        }




        public void GetTableFormate_View()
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

            dtwaist = bal.GetWaistListbypono("GetWaistListbypono", TXTPONO.Text.Trim());
            dt = bal.GetWaistListbypono("Getdetailsbyponowithoutsize", TXTPONO.Text.Trim());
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

                dtinseamqty = bal.GetWaistListbypono("getdetailsbysizewithqty", (TXTPONO.Text));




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
                        dtinseamqty1 = bal.getdetailsbysizewithqty1("getdetailsbysizewithqty1", (TXTPONO.Text), dtinseamqty.Rows[m1]["color"].ToString(), dtinseamqty.Rows[m1]["layerstatus"].ToString(), Convert.ToInt32(dtinseamqty.Rows[m1]["opid"].ToString()), Convert.ToInt32(dtinseamqty.Rows[m1]["layno"].ToString()),_MID);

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


            }
            this.Enabled = true;
            this.Cursor = Cursors.Default;

        }

        private void gvoperationlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvoperationlist.IsCurrentCellDirty)
            {
                gvoperationlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvLayerbaseTotalCutqty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvLayerbaseTotalCutqty_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == gvLayerbaseTotalCutqty.Columns["btnupdatelayqty"].Index && e.RowIndex >= 0)
            //{
            //    //gvmerchbuyerenquirylist.DataSource = null;

            //    Int32 _Mid = 0;
            //    Int32 _Layno = 0;
            //    _Mid = Convert.ToInt32(gvLayerbaseTotalCutqty["markerid", e.RowIndex].Value.ToString());
            //    _Layno = Convert.ToInt32(gvLayerbaseTotalCutqty["layno", e.RowIndex].Value.ToString());
            //    TXTMARKERID.Text = _Mid.ToString();
            //    txtlayno.Text = _Layno.ToString();
            //    EachMakerBaseLayerwiseTotalCutqty_Sizewise(TXTPONO.Text.Trim(), _Mid, _layno);

            //}
        }

        private void gvlayqtylist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvLayerbaseTotalCutqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvoperationlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvLayerbaseTotalCutqty_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvLayerbaseTotalCutqty.IsCurrentCellDirty)
            {
                gvLayerbaseTotalCutqty.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvlayqtylist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            dtmerge = new DataTable();
            foreach (DataGridViewRow dr11 in gvLayerbaseTotalCutqty.Rows)
            {

                if (dr11.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    if (Convert.ToBoolean(dr11.Cells[0].Value) == true)
                    {


                        Int32 _Mid = 0;
                        Int32 _Layno = 0;
                        _Mid = Convert.ToInt32(dr11.Cells["markerid"].Value.ToString());
                        _Layno = Convert.ToInt32(dr11.Cells["layno"].Value.ToString());
                        TXTMARKERID.Text = _Mid.ToString();
                        txtlayno.Text = _Layno.ToString();
                        EachMakerBaseLayerwiseTotalCutqty_Sizewise(TXTPONO.Text.Trim(), _Mid, _layno);
                    }

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bind_listoperation();
        }

        private void chkSelectFcy_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSelectFcy.Checked == true) { bind_fcyreport(); ddlfactoryname.Visible = true; }
            else { ddlfactoryname.Visible = false; }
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

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow rw in gvLayerbaseTotalCutqty.Rows)
            {
                rw.Cells[0].Value = true;
            }
        }

        private void gvlayqtylist_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvlayqtylist.Rows[e.RowIndex];

            if (tblrow.Cells["LAYER_ALLOCATED"].Value.ToString().ToUpper() == "YES")
            {
                tblrow.DefaultCellStyle.BackColor = Color.GreenYellow;

            }

            if (tblrow.Cells["LAYER_ALLOCATED"].Value.ToString().ToUpper() == "NO")
            {
                tblrow.DefaultCellStyle.BackColor = Color.WhiteSmoke;

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow rw in gvLayerbaseTotalCutqty.Rows)
            {
                rw.Cells[0].Value = false;
            }
        }

        private void gvView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
