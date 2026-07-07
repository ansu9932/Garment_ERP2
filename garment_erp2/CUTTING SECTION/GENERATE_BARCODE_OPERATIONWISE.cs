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
    public partial class GENERATE_BARCODE_OPERATIONWISE : Form
    {
        public string _PONO = string.Empty;
        public Int32 _MID = 0;
        public Int32 _layno = 0;

        public GENERATE_BARCODE_OPERATIONWISE()
        {
            InitializeComponent();
        }

        private void GENERATE_BARCODE_OPERATIONWISE_Load(object sender, EventArgs e)
        {
            TXTPONO.Text = (_PONO.ToString());
            TXTMARKERID.Text = _MID.ToString();
            txtlayno.Text = _layno.ToString();
            bind_layerwiseqtylist();
            barcodelist();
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
                gvlayqtylist.Columns["LAYERID"].Visible = false;
                //gvlayqtylist.Columns["MARKERITEMID"].Visible = false;
                gvlayqtylist.Columns["partycuttingid"].Visible = false;


            }

        }

        private void barcodelist()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null; gvbarcodelist.DataSource = dt;
            //dt = bal.barcodelist_sewingsection("barcodelist_sewingsection", Convert.ToInt32(TXTMARKERID.Text), (TXTPONO.Text));
            //if (dt.Rows.Count > 0)
            //{
            //    gvbarcodelist.DataSource = dt;
            //    Common.gridcolor1(gvbarcodelist);

            //    foreach (DataGridViewRow row in gvbarcodelist.Rows)
            //    {
            //        row.Height = 15;
            //    }

            //}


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

        private void btngeneratebarcode_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _cnt = 0;
            foreach (DataGridViewRow dr11 in gvlayqtylist.Rows)
            {

                _cnt = _cnt + 1;
                foreach (DataGridViewRow dr in gvoperationlist.Rows)
                {
                    if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {
                            Int32 _poid = 0;
                            var getpoid = (from x in context.partywisecuttingdetails
                                           where x.partycuttingid == Convert.ToInt32(dr11.Cells["partycuttingid"].Value.ToString())
                                           select x.poid).ToList();
                            if (getpoid.Count() > 0) { _poid = Convert.ToInt32(getpoid[0].Value.ToString()); }

                            App_Code.productionbarcodedetail b = new garment_erp2.App_Code.productionbarcodedetail()
                            {

                                datetime = DateTime.Now,
                                productionopid = Convert.ToInt32(dr.Cells["productionopid"].Value.ToString()),
                                regid = Common.UserID,
                                actualqty = 0,
                                barcode = Convert.ToInt32(TXTPONO.Text) + Convert.ToInt32(dr.Cells["productionopid"].Value.ToString()),
                                layerid = Convert.ToInt32(dr11.Cells["LAYERID"].Value.ToString()),
                                partycuttingid = Convert.ToInt32(dr11.Cells["partycuttingid"].Value.ToString()),
                                sizeid = Convert.ToInt32(dr11.Cells["SIZEID"].Value.ToString()),
                                qty = Convert.ToInt32(dr11.Cells["qty"].Value.ToString()),
                                isscanning = false,
                                pono = TXTPONO.Text.Trim(),
                                operationstatus = "OPEN",
                                markerid = Convert.ToInt32(TXTMARKERID.Text),
                                isactive = true,
                                color = dr11.Cells["COLOR"].Value.ToString(),
                                barcodenumber = "",
                                poid = _poid,


                            };
                            context.productionbarcodedetails.InsertOnSubmit(b);
                            context.SubmitChanges();

                        }
                    }

                }

            }
            MessageBox.Show("LAYER WISE OPERATION ALLOCATED.");
            barcodelist();
        }

        private void gvoperationlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvoperationlist.IsCurrentCellDirty)
            {
                gvoperationlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
