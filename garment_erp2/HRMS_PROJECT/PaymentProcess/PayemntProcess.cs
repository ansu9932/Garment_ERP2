using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.PaymentProcess
{
    public partial class PayemntProcess : Form
    {
        public PayemntProcess()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //GENERATE PAYMENT VOUCHER NUMBER 
            //SP:Insert_PaymentVoucher

            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            obj.Regid = Common.UserID;
            obj.Tellyno = TXTTELLYNO.Text.Trim();
            obj.CashierComment = TXTCASHIERCOMMENT.Text.Trim().ToUpper();
            try
            {
                bal.Insert_PaymentVoucher("Insert_PaymentVoucher", obj);
                TXTCASHIERCOMMENT.Text = "";
                TXTTELLYNO.Text = "";
                Int32 _PaymentVoucherNo = 0;
                DataTable dt = new DataTable();
                dt = bal.Bind_ApplicantStatus("GetVoucherNo");
                if (dt.Rows.Count > 0)
                {
                    _PaymentVoucherNo = Convert.ToInt32(dt.Rows[0][0].ToString());

                }
                foreach (DataGridViewRow dr in gvEmpList.Rows)
                {
                    //UpdatePaymentVoucherNo
                    if (dr.Cells["id"].Value != null)
                    {
                        bal.UpdatePaymentVoucherNo("UpdatePaymentVoucherNo", _PaymentVoucherNo, Convert.ToInt32(dr.Cells["ID"].Value.ToString()));
                    }
                }


            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void PayemntProcess_Load(object sender, EventArgs e)
        {

        }
    }
}
