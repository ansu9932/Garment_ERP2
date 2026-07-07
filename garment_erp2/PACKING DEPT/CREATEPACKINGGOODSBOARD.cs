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
    public partial class CREATEPACKINGGOODSBOARD : Form
    {
        public CREATEPACKINGGOODSBOARD()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //GVTOPMANDROP.DataSource = null;
            //dt = null;
            //GVTOPMANDROP.DataSource = null;
            //dt = bal.IU_cuttingdept("powisehitqty1", Convert.ToInt32(txtpo_marker.Text.Trim().ToUpper()));

            //if (dt.Rows.Count > 0)
            //{
            //    GVTOPMANDROP.DataSource = dt;
            //    GVPACKINGLISTGENERATE.DataSource = null;

            //}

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

        private void button1_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            //foreach (DataGridViewRow rw in GVTOPMANDROP.Rows)
            //{
            //    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
            //    {
            //        Int32 _hitid = Convert.ToInt32(rw.Cells["hitid"].Value);

            //        var GETID = (from x in context.partywisecuttingdetails
            //                     where x.hitid == _hitid
            //                     select x).ToList();

            //        if (GETID.Count() > 0)
            //        {
            //            //int _noofrow = Convert.ToInt32(GETID.Count()) / Convert.ToInt32(TXTNOOFPACKTYPE.Text);
            //            int _noofrow = Convert.ToInt32(TXTNOOFPACKTYPE.Text) / Convert.ToInt32(GETID.Count());
            //            Int32 k = 0;
            //            Int32 k1 = 1;
            //            for (int j = 0; j < GETID.Count(); j++)
            //            {
            //                if (k1 == 1) { _noofrow = _noofrow ; }
            //                else { _noofrow = _noofrow + k1; }
            //                for (k = k1; k <= _noofrow; k++)
            //                {

            //                    App_Code.packinggoodsviabarcodescanning pk = new garment_erp2.App_Code.packinggoodsviabarcodescanning()
            //                    {
            //                        color = rw.Cells["color"].Value.ToString().Trim(),
            //                        hitid = _hitid,
            //                        datetime = DateTime.Now.ToString(),
            //                        packingqty = 0,
            //                        packtype = "CRTN",
            //                        packtypeno = k1,
            //                        partycuttingid = Convert.ToInt32(GETID[j].partycuttingid),
            //                        perpacktypeqty = Convert.ToInt32(TXTNOOFPACKTYPE.Text),
            //                        pono = txtpo_marker.Text.Trim().Trim(),
            //                        status = "OPEN",
            //                        username = Common.Username1,
            //                        size = GETID[j].size.Trim().ToString(),

            //                    };
            //                    context.packinggoodsviabarcodescannings.InsertOnSubmit(pk);
            //                    context.SubmitChanges();
            //                    k1 = k;
            //                }
            //            }
            //        }
            //    }
            //}
        }

        private void GVPACKINGLISTGENERATE_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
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
    }
}
