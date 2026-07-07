using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.FABRIC_CONFIRMATION
{
    public partial class FABRICFORCASTCONFIRMATION : Form
    {
        public FABRICFORCASTCONFIRMATION()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void gvfabricorder_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {

        }

        private void btnprintgoods_Click(object sender, EventArgs e)
        {

        }

        private void txtsearchlpono_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtsearchlpono_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_purchaseorder1(Convert.ToInt32(txtsearchlpono.Text));
            }
        }
        public void bind_purchaseorder1(Int32 _lpono)
        {


            txtusername.Text = Common.Username1;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt2 = null;
            dt3 = null;
            gvfabricorder.DataSource = null;
            dt = bal.GETPURCHASEORDERLISTBYLPONO("GETPURCHASEORDERLISTBYLPONO", _lpono);

            if (dt.Rows.Count <= 0) { dt = bal.GETPURCHASEORDERLISTBYLPONO("fabricpurchaseorderbylpono", _lpono); }

            dt2 = bal.Getsubcategorynamebyid("getsupplierdetailsbylpono", _lpono);

            if (dt2.Rows.Count <= 0) { dt = bal.Getsubcategorynamebyid2("getsupplierdetailsbylpono", _lpono); }

            dt3 = bal.Getsubcategorynamebyid("sum_bylpono", _lpono);
            if (dt3.Rows.Count <= 0) { dt = bal.Getsubcategorynamebyid2("sum_bylpono", _lpono); }

            if (dt != null && dt.Rows.Count > 0)
            {
                gvfabricorder.DataSource = dt;
                Common.gridcolor2(gvfabricorder);
                gvfabricorder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvfabricorder.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvfabricorder.Columns["ApprovalDatetime"].Visible = false;
                gvfabricorder.Columns["Approvedbywhome"].Visible = false;
                gvfabricorder.Columns["ID"].Visible = false;

                if (dt2 != null && dt2.Rows.Count > 0)
                {
                    txtsuppliername.Text = dt2.Rows[0]["suppliername"].ToString();
                    txtshipby.Text = dt2.Rows[0]["shipby"].ToString();
                    txtpriceoption.Text = dt2.Rows[0]["priceoption"].ToString();
                    txtportofdischarge.Text = dt2.Rows[0]["portofdischarge"].ToString();
                    TXTPARTIALSHIPMENT.Text = dt2.Rows[0]["partialshipment"].ToString();
                    txtstatus.Text = dt.Rows[0]["status"].ToString();
                    TXTBANKNAME.Text = dt2.Rows[0]["bankname"].ToString();

                    txtusername.Text = dt2.Rows[0]["username"].ToString();

                    txtplanceofdelevery.Text = dt2.Rows[0]["finaldestination"].ToString();
                    txtTOrderqty.Text = dt3.Rows[0]["moq"].ToString();
                    txtTTamt.Text = dt3.Rows[0]["totalusdprice"].ToString();
                    decimal _A = decimal.Zero;
                    _A = (Convert.ToDecimal(dt3.Rows[0]["totalusdprice"].ToString()) * Convert.ToDecimal(3.675));
                    _A = decimal.Round(_A, 2);
                    txtTAmount.Text = Convert.ToString(_A.ToString());
                    lblcurrencyname.Text = dt.Rows[0]["CURR"].ToString();
                    TXTAPPROVALBYWHOM.Text = dt.Rows[0]["Approvedbywhome"].ToString();
                    TXTAPPROVALDATE.Text = dt.Rows[0]["ApprovalDatetime"].ToString();
                    RS_N2W1 r = new RS_N2W1();
                    txtamtinword.Text = Convert.ToString(r.changeCurrencyToWords(Convert.ToDouble(txtTAmount.Text))).ToUpper();
                }
            }
        }

        private void gvfabricorder_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void FABRICFORCASTCONFIRMATION_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            txtsearchlpono.Focus();
        }

        private void BTNAPPROVED_Click(object sender, EventArgs e)
        {
            //FABRICPURCHASEORDERCONFIRMATIONBYLPONO

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GETPURCHASEORDERLISTBYLPONO_APPROVAL("FABRICPURCHASEORDERCONFIRMATIONBYLPONO", Convert.ToInt32(txtsearchlpono.Text.Trim()), Common.Username1);
            bind_purchaseorder1(Convert.ToInt32(txtsearchlpono.Text));
            MessageBox.Show("APPROVAL UPDATE SUCCESSFULY");


        }
    }
}
