using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;

namespace garment_erp2.sample
{
    public partial class onthewayreserveqty : Form
    {
        public Int32 _BOOKNO = 0;
        public onthewayreserveqty()
        {
            InitializeComponent();
        }

        private void gvbom_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvbom.IsCurrentCellDirty)
            {
                gvbom.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellDirty)
            {
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
        private void getitemlistbyid(int p)
        {
            //getitemlistbyitemid
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getbookinglistbyid("getitemlistbyitemid", Convert.ToInt32(p));
            if (dt.Rows.Count > 0)
            {
                //BIND_subcategoryname();
                gvbom.DataSource = dt;
                Common.gridcolor1(dataGridView1);
            }
        }
        private void txtitemnumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    getitemlistbyid(Convert.ToInt32(txtitemnumber.Text));

                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //button3.PerformClick();
            Int32 _orderqty = 0;
            TXTRESERVEQTY.Text = "0";
            int i = 0;


            foreach (DataGridViewRow rw in dataGridView1.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    _orderqty += Convert.ToInt32(rw.Cells["TOTALQTY"].Value.ToString());
                    //txtcolor.Text = rw.Cells["color"].Value.ToString();
                    TXTRESERVEQTY.Text = Convert.ToString(_orderqty.ToString());
                    //_styleoreritemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                }

            }
        }

        private void gvbom_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Int32 _orderqty = 0;
            TXTPURQTY.Text = "0";
            foreach (DataGridViewRow rw in gvbom.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    _orderqty += Convert.ToInt32(rw.Cells["RESERVEQTY"].Value.ToString());
                    //txtcolor.Text = rw.Cells["color"].Value.ToString();
                    TXTPURQTY.Text = Convert.ToString(_orderqty.ToString());
                    //_styleoreritemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                }

            }
        }

        private void btnreservefromstocklist_Click(object sender, EventArgs e)
        {
            //erpdbDataContext context = new erpdbDataContext();
            //foreach (DataGridViewRow dr1 in dataGridView1.Rows)
            //{
            //    if (dr1.Cells[0].Value != null)
            //    {

            //        foreach (DataGridViewRow dr in gvbom.Rows)
            //        {
            //            if (dr.Cells[0].Value != null)
            //            {
            //                Int32 _bomitemid = Convert.ToInt32(dr1.Cells["bomitemid"].Value.ToString());
            //                string PONO = string.Empty;
            //                PONO = Common.GETPONOBYITEMID(Convert.ToInt32(dr1.Cells["styleorderitemid"].Value.ToString()));

            //                trimsreservefromstockbymerch m = new trimsreservefromstockbymerch()
            //                {
            //                    //bomitemid = c1.bomitemid,
            //                    date = DateTime.Now,
            //                    pono = PONO.Trim(),
            //                    bookno = Convert.ToInt32(txtbookno.Text.Trim()),
            //                    regid = Common.UserID,
            //                    reserveqty = Convert.ToInt32(dr.Cells["totalqty"].Value.ToString()),
            //                    status = "RESERVE",
            //                    //reserveid = Convert.ToInt32(_FSTOCKID),
            //                    bomitemid = Convert.ToInt32(_bomitemid),
            //                    remark = txtremark.Text.ToUpper(),
            //                    reservetype = "ONTHWAY",

            //                };
            //                context.trimsreservefromstockbymerches.InsertOnSubmit(m);
            //                context.SubmitChanges();


            //            }
            //            //sendingmailtrims(m.reservestockid);
            //            MessageBox.Show("STOCK QTY RESERVED FROM STOCK");
            //            this.Close();

            //        }

            //        var updatestock = (from x in context.trimsorderitemdetails
            //                           where x.lpoitemid == Convert.ToInt32(dr.Cells["LPOITEMID"].Value)
            //                           select x).ToList();
            //        if (updatestock.Count() > 0)
            //        {
            //            decimal _VALU = Convert.ToDecimal(updatestock[0].RESERVEQTY) - Convert.ToDecimal(TXTRESERVEQTY.Text);
            //            foreach (trimsorderitemdetail stock in updatestock)
            //            {
            //                stock.RESERVEQTY = _VALU;
            //                context.SubmitChanges();
            //            }
            //        }
            //    }
            //}
        }

        private void onthewayreserveqty_Load(object sender, EventArgs e)
        {

        }
    }
}
