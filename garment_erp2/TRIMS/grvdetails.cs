using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.TRIMS
{
    public partial class grvdetails : Form
    {
        DataTable dtmain = new DataTable();
        public grvdetails()
        {
            InitializeComponent();
        }

        private void chkitemname_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void grvdetails_Load(object sender, EventArgs e)
        {
            //bind_grvlist();
        }
        private void bind_grvlist(Int32 _grvno)
        {
            

            DataTable dt1 = new DataTable();
            DataTable dt1Summary = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvreservestockdetails.DataSource = null;
            dt1 = bal.GetPOSheet("getgrvdetailsbypurchaseno", Convert.ToInt32(_grvno));
            dt1Summary = bal.GetPOSheet("getgrvdetailsbypurchaseno_Summary", Convert.ToInt32(_grvno));
            gvreservestockdetails.DataSource = dt1;
            dtmain = dt1;
            _txtGrossAmt.Text = dt1Summary.Rows[0][0].ToString();
        }
        private void bind_grvlist()
        {
            DataTable dt1 = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvreservestockdetails.DataSource = null;
            dt1 = bal.Gettrimsstock1("getgrvdetailsbypurchaseno_all");
            gvreservestockdetails.DataSource = dt1;
            dtmain = dt1;
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void chkmerch_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chksize_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void txtsize_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtcolor_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void chkreserveid_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void TXTRESERVEID_TextChanged(object sender, EventArgs e)
        {
            //if (txtgrvno.Text != "")
            //{
            //    bind_grvlist(Convert.ToInt32(txtgrvno.Text));
            //}
            //else
            //{
            //    bind_grvlist();
            //}
        }

        private void ddlmerch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnsearchgrvno_Click(object sender, EventArgs e)
        {
            bind_grvlist(Convert.ToInt32(txtgrvno.Text));
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            bind_grvlist();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnreserveprint_Click(object sender, EventArgs e)
        {
            ////get print priview
            ////print TRIMS PURCHASE ORDER List

            if (chkchargewithprint.Checked == true)
            {
                try
                {
                    if (DialogResult.Yes == MessageBox.Show("DO You Want to Print this STOCK record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {

                        //decimal ostk = 0;

                        System.Data.DataTable dtreport = new System.Data.DataTable();
                        BAL_booking bal = new BAL_booking();
                        dtreport = bal.IU_bomlist("grvmini", Convert.ToInt32(txtgrvno.Text));
                        if (dtreport.Rows.Count > 0)
                        {
                            rptViewer r = new rptViewer();
                            r.View_Report("addchargeswithgrvtrims", "", dtreport, "P");
                            r.Show();
                        }
                        else
                        {
                            MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }


                    }

                }
                catch (Exception ex)
                {
                    //Clear_Grid_Check();
                    MessageBox.Show(ex.Message, "Error");
                }

            }
            else
            {


                try
                {
                    if (DialogResult.Yes == MessageBox.Show("DO You Want to Print this stock record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {

                        //decimal ostk = 0;

                        System.Data.DataTable dtreport = new System.Data.DataTable();
                        BAL_booking bal = new BAL_booking();
                        dtreport = dtmain;
                        if (dtreport.Rows.Count > 0)
                        {
                            rptViewer r = new rptViewer();
                            r.View_Report("trimsgrvdetails", "", dtreport, "P");
                            r.Show();
                        }
                        else
                        {
                            MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }


                    }

                }
                catch (Exception ex)
                {
                    //Clear_Grid_Check();
                    MessageBox.Show(ex.Message, "Error");
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext CONTEXT = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            decimal _ttlamt = decimal.Round(000000);

            DataTable dtreport = new DataTable();
            dtreport = bal.IU_bomlist("grvmini", Convert.ToInt32(txtgrvno.Text));
            for (int i = 0; i < dtreport.Rows.Count; i++)
            {
                decimal _rec = Convert.ToDecimal(dtreport.Rows[i]["receivedqty"].ToString());
                decimal _unitprice = Convert.ToDecimal(dtreport.Rows[i]["unitinprice"].ToString());
                _ttlamt = _ttlamt + (_rec * _unitprice);

            }
            dt = bal.IU_bomlist("sumgrvno", Convert.ToInt32(txtgrvno.Text));
            decimal _grvsum1 = decimal.Zero;
            _grvsum1 = Convert.ToDecimal(_ttlamt) + Convert.ToDecimal(_txtAdditionalCharge.Text);

            App_Code.trimsgrvminimumcharge T = new garment_erp2.App_Code.trimsgrvminimumcharge()
            {
                datetime = DateTime.Now,
                grvno = Convert.ToInt32(txtgrvno.Text),
                //remark = TXTNARRATION.Text.Trim().ToUpper(),
                totalamt = Convert.ToDecimal(_txtAdditionalCharge.Text),
                username = Common.Username1,
                grandtotalamt = Convert.ToDecimal(_grvsum1),
            };
            CONTEXT.trimsgrvminimumcharges.InsertOnSubmit(T);
            CONTEXT.SubmitChanges();
            MessageBox.Show("CHARGES UPDATED ");
            _txtAdditionalCharge.Text = "";
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            Calculation();
        }
        public void Calculation()
        {
            
            if (_txtAdditionalCharge.Text == "") { _txtAdditionalCharge.Text = "0"; }
            if (_txtSalesExcludingVat.Text == "") { _txtSalesExcludingVat.Text = "0"; }
            if (_txtVatAmount.Text == "") { _txtVatAmount.Text = "0"; }
            if (_txtVatCharge.Text == "") { _txtVatCharge.Text = "0"; }


            decimal _othercharges = decimal.Zero;
            decimal _AdditionChgAmt = decimal.Zero;
            if (chkIsVatApplicable.Checked == true)
            {
                _txtVatCharge.Text = "5";
                _txtVatCharge.ReadOnly = true;
            }
            else if (chkIsVatApplicable.Checked == false)
            {
                _txtVatCharge.Text = "0";
                _txtVatCharge.ReadOnly = false;
            }

            _txtSalesExcludingVat.Text = Convert.ToString(Convert.ToDecimal(_txtAdditionalCharge.Text) + Convert.ToDecimal(_txtGrossAmt.Text));


            _othercharges = Convert.ToDecimal(100.00) - Convert.ToDecimal(_txtVatCharge.Text);
            _othercharges = _othercharges / 100;
            _AdditionChgAmt = _othercharges * Convert.ToDecimal(_txtGrossAmt.Text.Trim());
            _AdditionChgAmt = Convert.ToDecimal(_txtVatCharge.Text) * Convert.ToDecimal(_txtGrossAmt.Text.Trim());
            _AdditionChgAmt = _AdditionChgAmt / 100;
            _AdditionChgAmt = decimal.Round(_AdditionChgAmt, 2);
            _txtVatAmount.Text = _AdditionChgAmt.ToString();


            _txtNetAmountIncludingVat.Text = Convert.ToString(Convert.ToDecimal(_txtSalesExcludingVat.Text) + Convert.ToDecimal(_txtVatAmount.Text));

        }
        //private void chkaddcharge_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkaddcharge.Checked == true)
        //    {
        //        panel1.Visible = true;
        //    }
        //    else if (chkaddcharge.Checked == false)
        //    {
        //        panel1.Visible = false;
        //    }
        //}

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void chkIsVatApplicable_CheckedChanged(object sender, EventArgs e)
        {
            Calculation();
        }

        private void _txtVatAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void _txtVatCharge_TextChanged(object sender, EventArgs e)
        {
            Calculation();
        }

        private void txtgrvno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtgrvno.Text != "")
                {
                    bind_grvlist(Convert.ToInt32(txtgrvno.Text));
                }
                else
                {
                    bind_grvlist();
                }

            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            balacc.UpdateGrv_TrimsSection("UpdateGrv_TrimsSection", Convert.ToDecimal(_txtGrossAmt.Text.Trim()),
                Convert.ToDecimal(_txtSalesExcludingVat.Text.Trim()), Convert.ToDecimal(_txtNetAmountIncludingVat.Text.Trim()), Convert.ToInt32(txtgrvno.Text.Trim()));

            InsertVatDataList(Convert.ToDecimal(_txtVatCharge.Text.Trim()), Convert.ToInt32(txtgrvno.Text.Trim()), DateTime.Now, Convert.ToDecimal(_txtVatAmount.Text.Trim())
                , Convert.ToDecimal(_txtSalesExcludingVat.Text.Trim()), "");

        }
        public void InsertVatDataList(decimal _VatDiscount, Int32 _AccountInvoiceID, DateTime _datetime, decimal _VatAmt, decimal _ttlsalesexculidngamt
        , string _Currencyname)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            balacc.InsertVatDataList("InsertVatDataList_trimssection", _VatDiscount, _AccountInvoiceID, DateTime.Now, Common.UserID, _VatAmt, _ttlsalesexculidngamt, _Currencyname, "", "", "", "");

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

            //decimal ostk = 0;

            System.Data.DataTable dtreport = new System.Data.DataTable();
            BAL_booking bal = new BAL_booking();
            dtmain = bal.IU_bomlist("GRVTRIMS_Vat", Convert.ToInt32(txtgrvno.Text));

            dtreport = dtmain;
            if (dtreport.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report("trimsgrvdetails - Copy", "", dtreport, "L");
                r.Show();
            }
            else
            {
                MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }


        }
    }
}
