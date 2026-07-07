using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class EMTSTOCKVERFICATIONRECONSILE : Form
    {
        public EMTSTOCKVERFICATIONRECONSILE()
        {
            InitializeComponent();
        }

        private void GVBALSTOCK_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void EMTSTOCKVERFICATIONRECONSILE_Load(object sender, EventArgs e)
        {
            bind_BALSTOCKREPORT();

        }
        private void bind_BALSTOCKREPORT()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GETVERIFIEDEMTGOODS("BALSTOCKREPORT_RECONS");
            if (dt.Rows.Count > 0)
            {
                gvstockverfication.DataSource = dt;
                Common.gridcolor2(gvstockverfication);

            }
        }

        private void gvstockverfication_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnverification_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            foreach (DataGridViewRow dr in gvstockverfication.Rows)
            {
                App_Code.emtstockverficationitemdetail v = new garment_erp2.App_Code.emtstockverficationitemdetail()
                {
                    comment = dr.Cells["COMMENT"].Value.ToString().ToUpper(),
                    datetime = DateTime.Now,
                    euroqty = Convert.ToInt32(dr.Cells["QTY"].Value.ToString()),
                    regid = Common.UserID,
                    remark = txtremark.Text.Trim().ToUpper(),
                    serviceproviderqtyqty = Convert.ToInt32(dr.Cells["EMTQTY"].Value.ToString()),
                    status = "OPEN",
                    stylename = dr.Cells["LINECODE"].Value.ToString().ToUpper(),
                    totalpackqty = Convert.ToInt32(dr.Cells["QTY IN PACK"].Value.ToString()),
                    diffrence = Convert.ToInt32(dr.Cells["EMTQTY"].Value.ToString()) - Convert.ToInt32(dr.Cells["QTY"].Value.ToString()),

                };
                context.emtstockverficationitemdetails.InsertOnSubmit(v);
                context.SubmitChanges();
            }
            MessageBox.Show("DATA VERFIED SUCCESSFULLY");
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();

            this.WindowState = FormWindowState.Maximized;
        }
    }
}
