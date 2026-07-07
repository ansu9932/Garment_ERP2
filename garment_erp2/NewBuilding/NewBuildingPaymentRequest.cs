using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.NewBuilding
{
    public partial class NewBuildingPaymentRequest : Form
    {
        public Int32 _id = 0;
        public NewBuildingPaymentRequest()
        {
            InitializeComponent();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            BAL_Add_machinery bal = new BAL_Add_machinery();
            try
            {
                bal.InsertNewBuldingPaymentRequest("InsertNewBuldingPaymentRequest", Convert.ToInt32(LBLID.Text.Trim()),
                    Convert.ToDateTime(dtpFrom.Text.Trim()),
                    Convert.ToDateTime(dtpTo.Text.Trim()), Convert.ToInt32(_txtrdyToPayment.Text.Trim()),
                    Convert.ToInt32(_txtrdyToPayment.Text.Trim()), Common.UserID,
                    _txtRemark.Text.Trim().ToUpper(), "UNPAID");
                RequestGrid();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
        public void RequestedPaymentGrid()
        {
            DataTable dt = new DataTable();
            BAL_Add_machinery bal = new BAL_Add_machinery(); GVPAIDLIST.DataSource = dt;

            dt = bal.RequestForPaymentNewBuilding("GetrequestPaidLIstbyid", Convert.ToInt32(LBLID.Text));
            if (dt.Rows.Count > 0)
            {
                GVPAIDLIST.DataSource = dt;
                Common.gridcolor2(GVPAIDLIST);
                GVPAIDLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }

        }

        public void RequestGrid()
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            BAL_Add_machinery bal = new BAL_Add_machinery(); gvPaymentRequest.DataSource = dt;

            dt = bal.RequestForPaymentNewBuilding("GetrequestLIstbyid", Convert.ToInt32(LBLID.Text));
            dt1 = bal.RequestForPaymentNewBuilding("GetrequestPaidLIstbyid_SM", Convert.ToInt32(LBLID.Text));
            if (dt.Rows.Count > 0)
            {
                gvPaymentRequest.DataSource = dt;
                Common.gridcolor2(gvPaymentRequest);
                gvPaymentRequest.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                
            }
            if(dt1.Rows.Count > 0)
            {
                _TXTPAIDAMT.Text = dt1.Rows[0][0].ToString();
                _TXTBALAMT.Text = Convert.ToString(Convert.ToDecimal(_txtNeedtopayAmount.Text.Trim()) - Convert.ToDecimal(_TXTPAIDAMT.Text.Trim()));

            }

        }
        private void NewBuildingPaymentRequest_Load(object sender, EventArgs e)
        {
            
            this.WindowState = FormWindowState.Maximized;
            DataTable dt = new DataTable();
            BAL_Add_machinery bal = new BAL_Add_machinery();
            LBLID.Text = _id.ToString();
            dt = bal.RequestForPaymentNewBuilding("RequestForPaymentNewBuilding", Convert.ToInt32(LBLID.Text));
            if (dt.Rows.Count > 0)
            {
                txtCtgName.Text = dt.Rows[0]["categoryname"].ToString();
                _txtNeedtopayAmount.Text = dt.Rows[0]["NeedToPayamount"].ToString();
                RequestedPaymentGrid();
                RequestGrid();
            }
            
        }

        private void _txtrdyToPayment_TextChanged(object sender, EventArgs e)
        {
            //if (_txtrdyToPayment.Text == "") { _txtrdyToPayment.Text = "0"; }
            //if (Convert.ToDecimal(_txtrdyToPayment.Text) > Convert.ToDecimal(_txtNeedtopayAmount.Text.Trim()))
            //{
            //    MessageBox.Show("NOT ALLOWED ");
            //    _txtrdyToPayment.Focus();
            //}
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NewBuilding.NewBuildingList a = new NewBuildingList();
            a.Show();
            this.Close();

        }

        private void _txtrdyToPayment_Leave(object sender, EventArgs e)
        {
            if (_txtrdyToPayment.Text == "") { _txtrdyToPayment.Text = "0"; }
            if (Convert.ToDecimal(_txtrdyToPayment.Text) > Convert.ToDecimal(_TXTBALAMT.Text.Trim()))
            {
                MessageBox.Show("NOT ALLOWED ");
                _txtrdyToPayment.Focus();
            }
        }
    }
}
