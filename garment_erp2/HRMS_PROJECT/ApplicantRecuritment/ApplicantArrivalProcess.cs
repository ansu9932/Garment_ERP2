using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.ApplicantRecuritment
{
    public partial class ApplicantArrivalProcess : Form
    {
        public ApplicantArrivalProcess()
        {
            InitializeComponent();
        }

        private void pnlTck_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvVsaAtt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER BAL = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();

            HR_BAL_ADD_MASTER bal1 = new HR_BAL_ADD_MASTER();

            obj.TempEmpid = Convert.ToInt32(lblApplicantID.Text);
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            obj.Regid = Common.UserID;
            if (rbtLoan.Checked == true) { obj.ApplicantTicketStatus = rbtLoan.Text.ToUpper(); }
            if (rbtself.Checked == true) { obj.ApplicantTicketStatus = rbtself.Text.ToUpper(); }
            if (rbtcompanyprovided.Checked == true) { obj.ApplicantTicketStatus = rbtcompanyprovided.Text.ToUpper(); }
            obj.ApplicantApproxDate = Convert.ToDateTime(dtpArrivalDt.Text.Trim());
            string _ApplicantTckStatus = string.Empty;
            _ApplicantTckStatus = obj.ApplicantTicketStatus;
            try
            {
                if (chkIsPaidByCmp.Checked == true)
                {
                    foreach (DataGridViewRow drexpen in gvVisaAttesCharges.Rows)
                    {
                        if (Convert.ToBoolean(drexpen.Cells[0].Value) == true)
                        {

                            Int32 _AppExpId = 0;
                            _AppExpId = Convert.ToInt32(drexpen.Cells["AppExpId"].Value);
                            decimal _Amount = decimal.Zero;
                            _Amount = Convert.ToDecimal(drexpen.Cells["Amount"].Value);

                            obj.AppExpId = _AppExpId;
                            obj.TempEmpid = Convert.ToInt32(lblApplicantID.Text);
                            obj.Datetime = DateTime.Now;
                            obj.IsActive = true;
                            obj.Regid = Common.UserID;

                            obj.Payemnt = drexpen.Cells["Paymentmode"].Value.ToString();
                            obj.Regid = Common.UserID;
                            obj.Amount = Convert.ToDecimal(_Amount);

                            string _Subcategoryname = string.Empty;
                            _Subcategoryname = Convert.ToString(drexpen.Cells["SubCategoryName"].Value);

                            decimal _AMOUNT = decimal.Zero;
                            _AMOUNT = Convert.ToDecimal(drexpen.Cells["Amount"].Value);

                            if (rbtcomppanyprovided_payment.Checked == true)
                            {
                                obj.VisaStatusChargesCtg = rbtcomppanyprovided_payment.Text.ToUpper();

                            }
                            if (rbtloan_payment.Checked == true)
                            {
                                obj.VisaStatusChargesCtg = rbtloan_payment.Text.ToUpper();
                            }
                            if (rbtself_payment.Checked == true)
                            {
                                obj.VisaStatusChargesCtg = rbtself_payment.Text.ToUpper();

                            }
                            

                            try
                            {
                                bal1.Insert_VsaAttest11("Insert_VsaAttest11", obj);
                                if (chkIsPaidByCmp.Checked == true)
                                {
                                    bal1.Insert_AppplicantExpenceProcess("Insert_AppplicantExpenceProcess", obj);

                                }

                            }
                            catch (Exception exp)
                            {
                                MessageBox.Show(exp.Message);
                            }
                        }

                    }
                }
                if (chkISTck.Checked == true)
                {
                    BAL.Insert_ApplicantArrivalProcess("Insert_ApplicantArrivalProcess", obj);
                }

                if (chkISTck.Checked == false)
                {
                    BAL.Insert_ApplicantArrivalProcess_TOBEARRIVAL("Insert_ApplicantArrivalProcess_TOBEARRIVAL", obj);
                }

                BIND_IMMIGRATIONPROCESSONLY();
                SendingMail(_ApplicantTckStatus);
                PNLARRIVAL.Visible = false;

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void SendingMail(string _ApplicantTickStatus)
        {
            try
            {
                System.Net.Mail.SmtpClient client = new SmtpClient("mailv.emirates.net.ae");


                client.Port = 25;
                client.EnableSsl = false;
                client.Timeout = 100000;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(
                  "erp@fashionsforever.ae", "sohel007");
                MailMessage msg = new MailMessage();

                msg.To.Add("hq@fashionsforever.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = "PLEASE CHECK TICKET BOOKING PROCESS MENU NEW APPLICANT ARRIVAL LIST - APPLICANT REQUIRED TICKET BOOKING && Ticket Status " + _ApplicantTickStatus;
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                msg.Body = "PLZ DO NEED FULL";


                client.Send(msg);
                //InsertPinNumber(_password);
                MessageBox.Show("Successfully Sent Message.");
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
        private void bind_ddlApplicantMainCtg()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetMainCtgList("GetMainCtgList");
            if (dt.Rows.Count > 0)
            {
                ddlMainCtg.DataSource = dt;
                ddlMainCtg.DisplayMember = "MainCategoryName";
                ddlMainCtg.ValueMember = "ApplicantmainCtgID";
            }

        }

        private void ApplicantArrivalProcess_Load(object sender, EventArgs e)
        {
            BIND_IMMIGRATIONPROCESSONLY(); bind_ddlApplicantMainCtg();
            this.CenterToScreen();

        }

        public void BIND_IMMIGRATIONPROCESSONLY()
        {
            gvVsaAtt.Columns.Clear();

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getempRecurpmentDetails("getVisaApplicatinDetails_ImmigrationProcessoNLY");
            gvVsaAtt.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvVsaAtt.DataSource = dt; Common.gridcolor2(gvVsaAtt);
            }

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvVsaAtt.Columns.Add(btn);
            btn.HeaderText = "Update";
            btn.Text = "Update";
            btn.Name = "btnUpdate";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;


        }

        private void gvVsaAtt_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            lblApplicantID.Text = "-";
            lblvisaexpiredate.Text = "-";
            LBLNATIONALITY.Text = "-";
            HR_BAL_ADD_MASTER BAL = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();

            if (e.ColumnIndex == gvVsaAtt.Columns["btnUpdate"].Index && e.RowIndex >= 0)
            {
                PNLARRIVAL.Visible = true;
                lblApplicantID.Text = Convert.ToString(gvVsaAtt["id", e.RowIndex].Value.ToString());
                lblvisaexpiredate.Text = Convert.ToString(gvVsaAtt["VISAEXPIREDATE", e.RowIndex].Value.ToString());
                LBLNATIONALITY.Text = Convert.ToString(gvVsaAtt["countryname", e.RowIndex].Value.ToString());



            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            PNLARRIVAL.Visible = false;
        }

        private void chkIsPaidByCmp_CheckedChanged(object sender, EventArgs e)
        {
            bind_ddlApplicantMainCtg();
            pnlCharges.Visible = false;
            if (chkIsPaidByCmp.Checked == true)
            {
                pnlCharges.Visible = true;
                gvVisaAttesCharges.Enabled = true;
            }
            else if (chkIsPaidByCmp.Checked == false)
            {
                pnlCharges.Visible = false;
                gvVisaAttesCharges.Enabled = false;
            }
        }
        private void GetApplicantExpenceValuationlistbyMainCtgID()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            gvVisaAttesCharges.DataSource = dt; dt = bal.GetApplicantExpenceValuationlistbyMainCtgID("GetApplicantExpenceValuationlistbyMainCtgID", Convert.ToInt32(ddlMainCtg.SelectedValue.ToString()));

            gvVisaAttesCharges.DataSource = dt; Common.gridcolor2(gvVisaAttesCharges);

        }
        private void ddlMainCtg_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMainCtg.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GetApplicantExpenceValuationlistbyMainCtgID();
            }
        }

        private void ddlMainCtg_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlMainCtg.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GetApplicantExpenceValuationlistbyMainCtgID();
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void rbtcomppanyprovided_payment_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtcomppanyprovided_payment.Checked == true)
            {
                lblapplicantpaymenttext.Text = "ABOVE SELECTED CHARGES FOR THIS APPLICANT PROVIDED BY " + rbtcomppanyprovided_payment.Text.ToUpper();
            }
            if (rbtloan_payment.Checked == true)
            {
                lblapplicantpaymenttext.Text = "ABOVE SELECTED CHARGES FOR THIS APPLICANT AS " + rbtloan_payment.Text.ToUpper();
            }
            if (rbtself_payment.Checked == true)
            {
                lblapplicantpaymenttext.Text = "ABOVE SELECTED CHARGES FOR THIS APPLICANT PAID BY " + rbtself_payment.Text.ToUpper();

            }
        }

        private void rbtself_payment_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtcomppanyprovided_payment.Checked == true)
            {
                lblapplicantpaymenttext.Text = "ABOVE SELECTED CHARGES FOR THIS APPLICANT PROVIDED BY " + rbtcomppanyprovided_payment.Text.ToUpper();
            }
            if (rbtloan_payment.Checked == true)
            {
                lblapplicantpaymenttext.Text = "ABOVE SELECTED CHARGES FOR THIS APPLICANT AS " + rbtloan_payment.Text.ToUpper();
            }
            if (rbtself_payment.Checked == true)
            {
                lblapplicantpaymenttext.Text = "ABOVE SELECTED CHARGES FOR THIS APPLICANT PAID BY " + rbtself_payment.Text.ToUpper();

            }
        }

        private void rbtloan_payment_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtcomppanyprovided_payment.Checked == true)
            {
                lblapplicantpaymenttext.Text = "ABOVE SELECTED CHARGES FOR THIS APPLICANT PROVIDED BY " + rbtcomppanyprovided_payment.Text.ToUpper();
            }
            if (rbtloan_payment.Checked == true)
            {
                lblapplicantpaymenttext.Text = "ABOVE SELECTED CHARGES FOR THIS APPLICANT AS " + rbtloan_payment.Text.ToUpper();
            }
            if (rbtself_payment.Checked == true)
            {
                lblapplicantpaymenttext.Text = "ABOVE SELECTED CHARGES FOR THIS APPLICANT PAID BY " + rbtself_payment.Text.ToUpper();

            }
        }
    }
}
