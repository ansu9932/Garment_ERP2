using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PACKING_DEPT
{
    public partial class GENERATEPACKINGLIST : Form
    {
        public GENERATEPACKINGLIST()
        {
            InitializeComponent();
            dataGridView1.ColumnCount = 1;
            dataGridView1.Columns[0].HeaderText = "SHIFT QTY";
            //dataGridView1.Columns[1].HeaderText = "FROM";
            //dataGridView1.Columns[2].HeaderText = "TO";

        }

        private void GVTOPMANDROP_ColumnDefaultCellStyleChanged(object sender, DataGridViewColumnEventArgs e)
        {

        }

        private void GVTOPMANDROP_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GVTOPMANDROP.IsCurrentCellDirty)
            {
                GVTOPMANDROP.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void GVTOPMANDROP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable merg = new DataTable();
            int i = 0;

            //dt = bal.IU_bomlist("mainsizebreakdownsheet", Convert.ToInt32(txttopmansizepono.Text.Trim().ToUpper()));

            Int32 _hitd = 0;

            foreach (DataGridViewRow rw1 in GVTOPMANDROP.Rows)
            {
                if (Convert.ToBoolean(rw1.Cells[0].Value) == true)
                {

                    i = i + 1;
                    _hitd = Convert.ToInt32(rw1.Cells["hitid"].Value.ToString());
                }
            }
            if (i == 1)
            {
                foreach (DataGridViewRow rw in GVTOPMANDROP.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        dt = bal.IU_cuttingdept("powisehitqty", Convert.ToInt32(_hitd));
                        if (dt.Rows.Count > 0)
                        {
                            dataGridView1.DataSource = dt;
                            dataGridView1.Columns["hitid"].Visible = false;
                            dataGridView1.Columns["partycuttingid"].Visible = false;

                        }
                    }

                }
            }
            else
            {
                MessageBox.Show("please select any one item");

            }
            gridcolor();
        }

        private void GENERATEPACKINGLIST_Load(object sender, EventArgs e)
        {

        }
        public void gridcolor()
        {

            gvpksummaryreport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            gvpksummaryreport.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            gvpksummaryreport.AllowUserToOrderColumns = true;

            gvpksummaryreport.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvpksummaryreport.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


            gvpksummaryreport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvpksummaryreport.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvpksummaryreport.RowHeadersDefaultCellStyle.BackColor = Color.Black;

            this.gvpksummaryreport.GridColor = Color.Black;
            this.gvpksummaryreport.BorderStyle = BorderStyle.FixedSingle;
            this.gvpksummaryreport.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvpksummaryreport.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvpksummaryreport.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;


            GVTOPMANDROP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            GVTOPMANDROP.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            GVTOPMANDROP.AllowUserToOrderColumns = true;

            GVTOPMANDROP.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            GVTOPMANDROP.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


            GVTOPMANDROP.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            GVTOPMANDROP.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            GVTOPMANDROP.RowHeadersDefaultCellStyle.BackColor = Color.Black;

            this.GVTOPMANDROP.GridColor = Color.Black;
            this.GVTOPMANDROP.BorderStyle = BorderStyle.FixedSingle;
            this.GVTOPMANDROP.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.GVTOPMANDROP.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.GVTOPMANDROP.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;


            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            dataGridView1.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            dataGridView1.AllowUserToOrderColumns = true;

            dataGridView1.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dataGridView1.RowHeadersDefaultCellStyle.BackColor = Color.Black;

            this.dataGridView1.GridColor = Color.Black;
            this.dataGridView1.BorderStyle = BorderStyle.FixedSingle;
            this.dataGridView1.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.dataGridView1.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.dataGridView1.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;


        }


        private void button4_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            GVTOPMANDROP.DataSource = null;
            dt = null;
            GVTOPMANDROP.DataSource = null;
            dt = bal.IU_cuttingdept("powisehitqty1", Convert.ToInt32(txtpo_marker.Text.Trim().Trim().Trim().ToUpper()));

            if (dt.Rows.Count > 0)
            {
                GVTOPMANDROP.DataSource = dt;
                dataGridView1.DataSource = null;

            }
            bindpksummary();
            gridcolor();
        }

        private void txtpo_marker_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button4.PerformClick();
            }
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == 0)
            //{
            //    int num1;
            //    int num2;

            //    object val1 = dataGridView1.Rows[e.RowIndex].Cells["totalbalanceqty"].Value;
            //    object val2 = dataGridView1.Rows[e.RowIndex].Cells[0].Value;
            //    if (Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["totalbalanceqty"].Value) >= Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value))
            //    {

            //        if (val1 != null && val2 != null
            //          && Int32.TryParse(val1.ToString(), out num1)
            //          && Int32.TryParse(val2.ToString(), out num2))
            //        {
            //            dataGridView1.Rows[e.RowIndex].Cells["totalbalanceqty"].Value = num1 - num2;
            //        }
            //        else
            //        {
            //            dataGridView1.Rows[e.RowIndex].Cells["totalbalanceqty"].Value = "Invalid Numbers";
            //        }
            //    }
            //    else
            //    {
            //        dataGridView1.Rows[e.RowIndex].Cells["totalbalanceqty"].Value = "Invalid Numbers";

            //    }
            //}
        }

        public void bindpksummary()
        {
            gvpksummaryreport.DataSource = null;
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getallpklistdata = (from x in context.packingitemgoodssummaries
                                    where x.pono == txtpo_marker.Text.Trim().Trim().Trim()
                                    select new
                                    {
                                        x.pono,
                                        x.color,
                                        x.totalpcs,
                                        x.packtype,
                                        x.noofsize,
                                        x.cartonno,

                                    }).ToList();
            if (getallpklistdata.Count() > 0)
            {
                gvpksummaryreport.DataSource = getallpklistdata;
            }
        }
        private void btnupdate_Click(object sender, EventArgs e)
        {
            //packing list update

            string[] cartno = TXTPACKQTY.Text.Trim().Split('-');

            //_W = Convert.ToInt32(cartno[0].Trim().ToString());
            //_I = Convert.ToInt32(waist[1].Trim().ToString());


            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            Int32 _HITID = 0;
            string _COLOR = string.Empty;
            Int32 i = 0;
            Int32 _noofpcs = 0;
            string _totalsizze = string.Empty;
            Int32 _cnt = 0;
            Int32 _pcs = 0;
            foreach (DataGridViewRow dr in dataGridView1.SelectedRows)
            {

                for (int j = Convert.ToInt32(cartno[0].ToString()); j <= Convert.ToInt32(cartno[1].ToString()); j++)
                {
                    _pcs = Convert.ToInt32(dr.Cells[0].Value);
                    _cnt = _cnt + 1;
                    _noofpcs = _noofpcs + Convert.ToInt32(dr.Cells[0].Value);
                }

                _totalsizze = _totalsizze + "," + dr.Cells["size"].Value.ToString().Trim();

            }
            foreach (DataGridViewRow rw in dataGridView1.SelectedRows)
            {
                _COLOR = rw.Cells["color"].Value.ToString().Trim();
                _HITID = Convert.ToInt32(rw.Cells["hitid"].Value);

                for (int j = Convert.ToInt32(cartno[0].ToString()); j <= Convert.ToInt32(cartno[1].ToString()); j++)
                {
                    App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                    {
                        size = rw.Cells["size"].Value.ToString().Trim(),
                        shiftqty = Convert.ToInt32(rw.Cells[0].Value),
                        partycuttingid = Convert.ToInt32(rw.Cells["partycuttingid"].Value),
                        updatebywhomdate = Common.Username1,
                        packtype = ddlpacktype.Text.Trim(),
                        noofpcsperpackingtype = _noofpcs,
                        cartonno = j.ToString(),
                    };

                    context.packingitemlists.InsertOnSubmit(pk);
                    context.SubmitChanges();

                    if (pk.pkid > 0)
                    {
                        var updatecuttpcs = (from x in context.partywisecuttingdetails
                                             where x.partycuttingid == Convert.ToInt32(rw.Cells["partycuttingid"].Value)
                                             select x).ToList();
                        if (updatecuttpcs.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pm in updatecuttpcs)
                            {
                                pm.totalbalanceqty = pm.totalbalanceqty - Convert.ToInt32(rw.Cells[0].Value);
                                context.SubmitChanges();
                            }
                        }
                    }
                }



            }

            App_Code.packingitemgoodssummary pk1 = new garment_erp2.App_Code.packingitemgoodssummary()
            {

                color = _COLOR.Trim(),
                datetime = DateTime.Now,
                hitid = Convert.ToInt32(_HITID),
                username = Common.Username1,
                totalpcs = _pcs * Convert.ToInt32(_cnt),
                pono = txtpo_marker.Text.Trim().Trim().Trim(),
                packtype = ddlpacktype.Text.Trim(),
                noofsize = _totalsizze.Trim(),
                //pkid = pk.pkid,
                cartonno = TXTPACKQTY.Text.Trim().ToString(),
            };
            context.packingitemgoodssummaries.InsertOnSubmit(pk1);
            context.SubmitChanges();

            //button4.PerformClick();
            GVTOPMANDROP.CellContentClick+=new DataGridViewCellEventHandler(GVTOPMANDROP_CellContentClick);
            bindpksummary();

            gridcolor();
        }

        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
