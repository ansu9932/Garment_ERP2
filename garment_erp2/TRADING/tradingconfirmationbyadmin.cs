using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.TRADING
{
    public partial class tradingconfirmationbyadmin : Form
    {
        public tradingconfirmationbyadmin()
        {
            InitializeComponent();
        }

        private void tradingconfirmationbyadmin_Load(object sender, EventArgs e)
        {
            getitemlistbyUNAPPROVED();
        }
        private void getitemlistbyUNAPPROVED()
        {
            gvtradingform.Columns.Clear();
            BO_ADD_TRADING objtrad = new BO_ADD_TRADING();
            BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();
            DataTable dt = new DataTable();

            dt = baltrad.BIND_BRANDNAME("GETTRADINGDETAILSBYUNAPPROVED");
            gvtradingform.DataSource = dt;

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            gvtradingform.Columns.Add(btn1);
            btn1.HeaderText = "VIEW";
            btn1.Text = "VIEW";
            btn1.Name = "btnshowdetails";
            btn1.UseColumnTextForButtonValue = true;


            DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

            gvtradingform.Columns.Add(btn11);
            btn11.HeaderText = "Proceed";
            btn11.Text = "Proceed Approval";
            btn11.Name = "btnshowdetails1";
            btn11.UseColumnTextForButtonValue = true;



            DataGridViewButtonColumn btn111 = new DataGridViewButtonColumn();

            gvtradingform.Columns.Add(btn111);
            btn111.HeaderText = "Print";
            btn111.Text = "Print";
            btn111.Name = "btnshowdetails11";
            btn111.UseColumnTextForButtonValue = true;


            Common.gridcolor2(gvtradingform);

        }

        private void gvtradingform_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvtradingform.Columns["btnshowdetails"].Index && e.RowIndex >= 0)
            {
                Int32 _id = 0;
                _id = Convert.ToInt32(gvtradingform["TRADID", e.RowIndex].Value.ToString());

                lbladminid.Text = _id.ToString();
                BAL_ADD_TRADING BAL = new BAL_ADD_TRADING();
                DataTable dt = new DataTable();
                dt = BAL.GETTRADINGDETAILSBYUNAPPROVEDBYID("GETTRADINGDETAILSBYUNAPPROVEDBYID", Convert.ToInt32(lbladminid.Text.Trim()));
                GVITEMLIST.DataSource = dt;
                Common.gridcolor2(GVITEMLIST);
                pnladmin.Visible = true;


            }
            if (e.ColumnIndex == gvtradingform.Columns["btnshowdetails1"].Index && e.RowIndex >= 0)
            {
                Int32 _id = 0;
                _id = Convert.ToInt32(gvtradingform["TRADID", e.RowIndex].Value.ToString());

                lbladminid.Text = _id.ToString();

                TRADING.FinalTradingConfirmation a = new TRADING.FinalTradingConfirmation();
                a._tradingid = _id;
                a.Show();
            }
            if (e.ColumnIndex == gvtradingform.Columns["btnshowdetails11"].Index && e.RowIndex >= 0)
            {
                Int32 _id = 0;
                _id = Convert.ToInt32(gvtradingform["TRADID", e.RowIndex].Value.ToString());

                if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    this.Text = this.Text + "     [Searching Please Wait...]    ";
                    this.Enabled = false;
                    System.Data.DataTable dtreport = new System.Data.DataTable();
                    BAL_ADD_TRADING baltrad = new global::BAL_ADD_TRADING();
                    dtreport = baltrad.GETTRADINGDETAILSBYUNAPPROVEDBYID("GetTradingdetailsbyTrading_Print", _id);
                    if (dtreport.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report_TradingReport("TradingPurchaseOrder", "", dtreport, "P");
                        r.Show();
                    }
                }
                this.Enabled = true;
                this.Text = "     [Trading Form]    ";

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnladmin.Visible = true;
            GVITEMLIST.DataSource = null;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();
            BO_ADD_TRADING obj = new BO_ADD_TRADING();
            obj.Confirdatetime = DateTime.Now;
            obj.Confirmusername = Common.Username1;
            obj.Tradingid = Convert.ToInt32(lbladminid.Text.Trim());
            foreach (DataGridViewRow dr in GVITEMLIST.Rows)
            {
                Int32 _ID = 0;
                _ID = Convert.ToInt32(dr.Cells["tradingitemlist"].Value);

                decimal _sellingvalue = decimal.Zero;
                _sellingvalue = Convert.ToDecimal(dr.Cells["sellingprice"].Value);

                decimal _BuyingValue = decimal.Zero;
                _BuyingValue = Convert.ToDecimal(dr.Cells["buyingprice"].Value);

                baltrad.updatetradingconfirmation_admin1("updatetradingconfirmation_admin1", _ID, _sellingvalue, _BuyingValue,0);


            }
            baltrad.updatetradingconfirmation_admin("updatetradingconfirmation_admin", obj);

            MessageBox.Show("Trading " + lbladminid.Text + " Approved Successfully...!");
            getitemlistbyUNAPPROVED();
            pnladmin.Visible = false;

        }

        private void gvtradingform_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
