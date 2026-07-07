using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess
{

    public partial class EmtPaymentList : Form
    {
        Int32 _Pid1 = 0;
        DataTable dtmain = new DataTable();
        public EmtPaymentList()
        {
            InitializeComponent();
        }

        private void EmtPaymentList_Load(object sender, EventArgs e)
        {
            GetPaidList();
        }
        private void GetPaidList()
        {
            GvExpenses.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.EMTPaymentList("GetPaidList");
            if (dt.Rows.Count > 0)
            {
                GvExpenses.DataSource = dt;
                Common.gridcolor2(GvExpenses);
                GvExpenses.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                GvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                GvExpenses.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnProcess";
                btn.Width = 220;
                btn.UseColumnTextForButtonValue = true;

            }
        }

        private void GvExpenses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            if (e.ColumnIndex == GvExpenses.Columns["btnProcess"].Index && e.RowIndex >= 0)
            {
                Int32 _PaymentID = Convert.ToInt32(GvExpenses["PID", e.RowIndex].Value.ToString());
                string _Status = string.Empty;
                _Status = Convert.ToString(GvExpenses["STATUS", e.RowIndex].Value.ToString());
                lblStatus.Text = _Status.ToUpper();
                lblStatus.Visible = false;
                if (_Status == "SERVICES_PROVIDER_CHARGES")
                {
                    GvPayment.DataSource = null; pnlPayment.Visible = false;
                    DataTable dt = new DataTable();
                    dtmain = dt;
                    if (_PaymentID > 0)
                    {
                        pnlPayment.Visible = true;
                        txtPaymentCode.Text = Convert.ToString(GvExpenses["Payment Code", e.RowIndex].Value.ToString());
                        dt = bal.GetPaidListByPID("GetPaidListByPID_SERVICES_PROVIDER_CHARGES", _PaymentID);
                        dtmain = dt;
                        GvPayment.DataSource = dt;
                        Common.gridcolor2(GvPayment);
                        GvPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvPayment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    }

                }
                if (_Status == "CUSTOME_DUTY_CHARGES")
                {
                    GvPayment.DataSource = null; pnlPayment.Visible = false;
                    DataTable dt = new DataTable();
                    dtmain = dt;
                    if (_PaymentID > 0)
                    {
                        pnlPayment.Visible = true;
                        txtPaymentCode.Text = Convert.ToString(GvExpenses["Payment Code", e.RowIndex].Value.ToString());
                        dt = bal.GetPaidListByPID("GetPaidListByPID_CUSTOME_DUTY_CHARGES", _PaymentID);
                        dtmain = dt;
                        GvPayment.DataSource = dt;
                        Common.gridcolor2(GvPayment);
                        GvPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvPayment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    }

                }
                if (_Status == "PETTY_CASH_CHARGES")
                {
                    GvPayment.DataSource = null; pnlPayment.Visible = false;
                    DataTable dt = new DataTable();
                    dtmain = dt;
                    if (_PaymentID > 0)
                    {
                        pnlPayment.Visible = true;
                        txtPaymentCode.Text = Convert.ToString(GvExpenses["Payment Code", e.RowIndex].Value.ToString());
                        dt = bal.GetPaidListByPID("GetPaidListByPID_PETTY_CASH_CHARGES", _PaymentID);
                        dtmain = dt;
                        GvPayment.DataSource = dt;
                        Common.gridcolor2(GvPayment);
                        GvPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvPayment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    }

                }
                if (_Status == "FABRIC_ROW_MATERIAL")
                {
                    GvPayment.DataSource = null; pnlPayment.Visible = false;
                    DataTable dt = new DataTable();
                    dtmain = dt;
                    if (_PaymentID > 0)
                    {
                        _Pid1 = _PaymentID;
                        pnlPayment.Visible = true;
                        txtPaymentCode.Text = Convert.ToString(GvExpenses["Payment Code", e.RowIndex].Value.ToString());
                        dt = bal.GetPaidListByPID1("GetFabricPaymentVoucherListbyPaymentCode", _PaymentID);



                        dtmain = dt;
                        GvPayment.DataSource = dt;
                        Common.gridcolor2(GvPayment);
                        GvPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvPayment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    }

                }
                if (_Status == "TRIMS_ROW_MATERIAL")
                {
                    GvPayment.DataSource = null; pnlPayment.Visible = false;
                    DataTable dt = new DataTable();
                    dtmain = dt;
                    if (_PaymentID > 0)
                    {
                        _Pid1 = _PaymentID;

                        pnlPayment.Visible = true;
                        txtPaymentCode.Text = Convert.ToString(GvExpenses["Payment Code", e.RowIndex].Value.ToString());
                        dt = bal.GetPaidListByPID1("GetTrimsPaymentVoucherListbyPaymentCode", _PaymentID);
                        dtmain = dt;
                        GvPayment.DataSource = dt;
                        Common.gridcolor2(GvPayment);
                        GvPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvPayment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    }

                }
                if (_Status == "VISA_RENEWAL_CHARGES")
                {
                    GvPayment.DataSource = null; pnlPayment.Visible = false;
                    DataTable dt = new DataTable();
                    dtmain = dt;
                    if (_PaymentID > 0)
                    {
                        pnlPayment.Visible = true;
                        txtPaymentCode.Text = Convert.ToString(GvExpenses["Payment Code", e.RowIndex].Value.ToString());
                        dt = bal.GetPaidListByPID1("GetVisaRenwalPaymentVoucherListbyPaymentCode", _PaymentID);
                        dtmain = dt;
                        GvPayment.DataSource = dt;
                        Common.gridcolor2(GvPayment);
                        GvPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvPayment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    }

                }
                if (_Status == "VISA_Stamping_CHARGES")
                {
                    GvPayment.DataSource = null; pnlPayment.Visible = false;
                    DataTable dt = new DataTable();
                    dtmain = dt;
                    if (_PaymentID > 0)
                    {
                        pnlPayment.Visible = true;
                        txtPaymentCode.Text = Convert.ToString(GvExpenses["Payment Code", e.RowIndex].Value.ToString());
                        dt = bal.GetPaidListByPID1("GetVisaRenwalPaymentVoucherListbyPaymentCode", _PaymentID);
                        dtmain = dt;
                        GvPayment.DataSource = dt;
                        Common.gridcolor2(GvPayment);
                        GvPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvPayment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;



                    }

                }
                if (_Status == "New_Arrival_Applicant")
                {
                    GvPayment.DataSource = null; pnlPayment.Visible = false;
                    DataTable dt = new DataTable();
                    dtmain = dt;
                    if (_PaymentID > 0)
                    {
                        pnlPayment.Visible = true;
                        txtPaymentCode.Text = Convert.ToString(GvExpenses["Payment Code", e.RowIndex].Value.ToString());
                        dt = bal.GetPaidListByPID1("GetApplicantNewArrivalListbyPID", _PaymentID);
                        dtmain = dt;
                        GvPayment.DataSource = dt;
                        Common.gridcolor2(GvPayment);
                        GvPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvPayment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    }

                }

                if (_Status == "NEW_BUILDING_CHARGES")
                {
                    GvPayment.DataSource = null; pnlPayment.Visible = false;
                    DataTable dt = new DataTable();
                    dtmain = dt;
                    if (_PaymentID > 0)
                    {
                        pnlPayment.Visible = true;
                        txtPaymentCode.Text = Convert.ToString(GvExpenses["Payment Code", e.RowIndex].Value.ToString());
                        dt = bal.GetPaidListByPID1("GetPaidListByPID_NEW_BUILDING_CHARGES", _PaymentID);
                        dtmain = dt;
                        GvPayment.DataSource = dt;
                        Common.gridcolor2(GvPayment);
                        GvPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvPayment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    }

                }

                if (_Status == "Property_Maintant_CHARGES")
                {


                    GvPayment.DataSource = null; pnlPayment.Visible = false;
                    DataTable dt = new DataTable();
                    dtmain = dt;
                    if (_PaymentID > 0)
                    {
                        pnlPayment.Visible = true;
                        txtPaymentCode.Text = Convert.ToString(GvExpenses["Payment Code", e.RowIndex].Value.ToString());
                        dt = bal.GetPaidListByPID_Realestate("GetPropertyReal_EstatePropertyPaymentProcess_Maintance_Payment", _PaymentID);
                        dtmain = dt;
                        GvPayment.DataSource = dt;
                        Common.gridcolor2(GvPayment);
                        GvPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvPayment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    }

                }

                if (lblStatus.Text.ToUpper() == "CM_CHARGES")
                {

                    GvPayment.DataSource = null; pnlPayment.Visible = false;
                    DataTable dt = new DataTable();
                    dtmain = dt;
                    if (_PaymentID > 0)
                    {
                        pnlPayment.Visible = true;
                        txtPaymentCode.Text = Convert.ToString(GvExpenses["Payment Code", e.RowIndex].Value.ToString());
                        dt = bal.GetCMValuePrintbyPiD("GetCMValuePrintbyPiD", _PaymentID);
                        dtmain = dt;
                        GvPayment.DataSource = dt;
                        Common.gridcolor2(GvPayment);
                        GvPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvPayment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    }

                }


                if (lblStatus.Text.ToUpper() == "TICKET_BOOKING_CHARGES")
                {

                    GvPayment.DataSource = null; pnlPayment.Visible = false;
                    DataTable dt = new DataTable();
                    HR_BAL_ADD_EMPLOYEE bal1 = new global::HR_BAL_ADD_EMPLOYEE();
                    dtmain = dt;
                    if (_PaymentID > 0)
                    {
                        pnlPayment.Visible = true;
                        txtPaymentCode.Text = Convert.ToString(GvExpenses["Payment Code", e.RowIndex].Value.ToString());
                        dt = bal1.Print_BookedTicketPaymentVCbypid("Print_BookedTicketPaymentVCbypid", _PaymentID);
                        dtmain = dt;
                        GvPayment.DataSource = dt;
                        Common.gridcolor2(GvPayment);
                        GvPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GvPayment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    }



                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlPayment.Visible = false;
            GvPayment.DataSource = null;
        }

        private void GvExpenses_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GvPayment_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dtmain.Rows.Count > 0)
            {
                if (lblStatus.Text.ToUpper() == "FABRIC_ROW_MATERIAL")
                {
                    DataTable print = new DataTable();
                    DataTable print1 = new DataTable();
                    bal_add_accountinvoice bal = new bal_add_accountinvoice();

                    print = bal.GetPaidListByPID1("GetFabricPaymentVoucherListbyPaymentCode", _Pid1);
                    print1 = bal.GetPaidListByPID1("GetFabricPaymentCodebySummaryPaid", _Pid1);
                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_Paymentmode1("Payment_Fabric_Rowmaterial", "", print, "L", print1);
                    rpt.Show();

                }
                if (lblStatus.Text.ToUpper() == "TRIMS_ROW_MATERIAL")
                {
                    DataTable print = new DataTable();
                    DataTable print1 = new DataTable();
                    bal_add_accountinvoice bal = new bal_add_accountinvoice();

                    print = bal.GetPaidListByPID1("GetTrimsPaymentVoucherListbyPaymentCode", _Pid1);
                    print1 = bal.GetPaidListByPID1("GetTRIMSPaymentCodebySummaryPaid", _Pid1);
                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_Paymentmode1("Payment_Trims_Rowmaterial", "", print, "L", print1);
                    rpt.Show();

                }

                if (lblStatus.Text.ToUpper() == "SERVICES_PROVIDER_CHARGES")
                {
                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_EMTPRINT("emtpaymentprocedure", "", dtmain, "L");
                    rpt.Show();

                }
                if (lblStatus.Text.ToUpper() == "CUSTOME_DUTY_CHARGES")
                {
                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_Paymentmode("CustomeDutyPayment", "", dtmain, "L");
                    rpt.Show();

                }

                if (lblStatus.Text.ToUpper() == "PETTY_CASH_CHARGES")
                {
                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_Paymentmode("Payment_PettyCash", "", dtmain, "L");
                    rpt.Show();

                }
                if (lblStatus.Text.ToUpper() == "VISA_RENEWAL_CHARGES")
                {
                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_Paymentmode("Visa_Renewal_Charges", "", dtmain, "L");
                    rpt.Show();

                }
                
                if (lblStatus.Text.ToUpper() == "VISA_STAMPING_CHARGES")
                {

                    DataTable dtprint = new DataTable();
                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_Paymentmode("Visa_Stamping_Charges", "", dtmain, "L");
                    rpt.Show();

                }
                if (lblStatus.Text.ToUpper() == "VISA_Stamping_CHARGES")
                {

                    DataTable dtprint = new DataTable();
                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_Paymentmode("Visa_Stamping_Charges", "", dtprint, "L");
                    rpt.Show();

                }
                if (lblStatus.Text.ToUpper() == "NEW_ARRIVAL_APPLICANT")
                {
                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_Paymentmode("ApplicantPaymentCharges", "", dtmain, "L");
                    rpt.Show();

                }

                if (lblStatus.Text.ToUpper() == "NEW_BUILDING_CHARGES")
                {
                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_Paymentmode("Payment_New_Building", "", dtmain, "L");
                    rpt.Show();

                }

                if (lblStatus.Text.ToUpper() == "Property_Maintant_CHARGES")
                {

                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_Paymentmode("Payment_RealEstate", "", dtmain, "L");
                    rpt.Show();


                }
                if (lblStatus.Text.ToUpper() == "CM_CHARGES")
                {

                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_Paymentmode("Payment_CM_Charges", "", dtmain, "L");
                    rpt.Show();


                }

                if (lblStatus.Text.ToUpper() == "TICKET_BOOKING_CHARGES")
                {

                    rptViewer r = new rptViewer();
                    r.View_Report_HR_PaymentReport("Payment_TicketBooking", "rpt", dtmain, "L");
                    //r.View_Report_HR("demoimage", "rpt", dt, "P");
                    r.Show();



                }

            }
        }

        private void btnCrPrint_Click(object sender, EventArgs e)
        {
            if (dtmain.Rows.Count > 0)
            {
                rptViewer rpt = new rptViewer();
                rpt.View_Report_EMTPRINT("emtpaymentprocedure - Copy", "", dtmain, "L");
                rpt.Show();
            }
        }
    }
}
