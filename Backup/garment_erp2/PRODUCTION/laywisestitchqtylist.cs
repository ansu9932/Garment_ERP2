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
            gvlayqtylist.Columns.Clear();
            dt = bal.GETLAYWAISTQTYLIST("laywiseqtyupdatebyeachoperation11", TXTPONO.Text.Trim(), Convert.ToInt32(txtmarkerid.Text));
            if (dt.Rows.Count > 0)
            {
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

                //dt = bal.updatestitchqtybypartycuttingid("updatestitchqtybypartycuttingid", _id, _qty);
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
    }
}
