using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Employee
{
    public partial class EmployeeStampingRejectList : Form
    {
        public EmployeeStampingRejectList()
        {
            InitializeComponent();
        }

        private void EmployeeStampingRejectList_Load(object sender, EventArgs e)
        {
            getempRecurpmentDetails();
            this.WindowState = FormWindowState.Maximized;

        }
        private void getempRecurpmentDetails()
        {
            gvRecupmentView.Columns.Clear();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.VisaStampingRejectList("VisaStampingRejectList");
            if (dt.Rows.Count > 0)
            {
                gvRecupmentView.DataSource = dt; Common.gridcolor2(gvRecupmentView);
            }

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvRecupmentView.Columns.Add(btn);
            btn.HeaderText = "Click Me";
            btn.Text = "Click Me";
            btn.Name = "btnClickMe";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;


        }

        private void gvRecupmentView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvRecupmentView.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {
                lblApplicantID.Text = gvRecupmentView["id", e.RowIndex].Value.ToString();
                lblEmpID.Text = gvRecupmentView["empid", e.RowIndex].Value.ToString();
                string _comment = gvRecupmentView["comment", e.RowIndex].Value.ToString();
                string _commentdate = gvRecupmentView["FINAL CONF DATE", e.RowIndex].Value.ToString();
                string _commentusername = gvRecupmentView["VISA STAMPING CONFI BY", e.RowIndex].Value.ToString();

                lblConfirmationComment.Text = _comment + " Confirm Date On " + _commentdate + " Confirmed by " + _commentusername;

                lblEmpname.Text = Common.GetEmployeeNamebyEmpID(Convert.ToInt32(gvRecupmentView["empid", e.RowIndex].Value.ToString()));
                pnlvsaAttHistry.Visible = true;


                MemoryStream stream = new MemoryStream();
                stream = Common.GetEmployeeImage(Convert.ToInt32(lblEmpID.Text.Trim()));
                if (Convert.ToInt64(stream.Length.ToString()) > 0)
                {
                    pictureBox1.Image = Image.FromStream(stream);
                }



            }
        }


        private void ddlMainCtg_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ddlMainCtg_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void SendingMail1(string _Leavetype)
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

                //_fromemailid
                //msg.To.Add("erp@fashionsforever.ae");
                msg.To.Add("custompro@fashionsforever.ae,hq@fashionsforever.ae,pro@eurotrs.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = " EMP ID : " + lblEmpID.Text + " EMP NAME :" + lblEmpname.Text + " " + _Leavetype + " Stamping Reject mode Approved..";

                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                msg.Body = "PLZ PROCEED NEXT STEP..!";


                client.Send(msg);
                //InsertPinNumber(_password);
                MessageBox.Show("Successfully Sent Message.");
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            objemp.Empid = Convert.ToInt32(lblEmpID.Text.Trim());
            objemp.Leavecomment = lblConfirmationComment.Text.Trim().ToUpper();
            objemp.LeaveRequestDate = Convert.ToDateTime(DateTime.Now);
            objemp.Regid = Common.UserID;
            objemp.Status = "Approved";
            objemp.IsActive = true;

            objemp.Leave = "CANCALATION";
            objemp.Decisionrequiredearly = "NO";

            try
            {
                DataTable dtvacationid = new DataTable();
                dtvacationid = balemp.Insert_Cancellation_sTAMPINGrEJECT("Insert_Cancellation_sTAMPINGrEJECT", objemp);
                if (dtvacationid.Rows.Count > 0)
                {

                    HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
                    HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                    obj.Empid = Convert.ToInt32(lblEmpID.Text.Trim());
                    obj.Datetime = DateTime.Now;
                    obj.Regid = Common.UserID;
                    obj.IsActive = true;
                    obj.Leavecomment = lblConfirmationComment.Text.Trim();
                    obj.Status = "Approved";

                    obj.Approvalbywhome = Common.Username1;
                    obj.AuthoriedpersonLeaveFrom = Convert.ToDateTime(dtpcancellationdate.Text.Trim());
                    obj.VacationID = Convert.ToInt32(dtvacationid.Rows[0][0].ToString());

                    try
                    {

                        bal.UpdateApprovalCANCALLATION("UpdateApprovalCANCALLATION", obj);
                        bal.UpdateOkToStampRejectionbyApplicantID("UpdateOkToStampRejectionbyApplicantID",Convert.ToInt32(lblApplicantID.Text.Trim()));
                        SendingMail1("CANCALATION");

                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }



                    pnlvsaAttHistry.Visible = false;
                    //SendingMail1("CANCALATION");
                    getempRecurpmentDetails();
                }


            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }


        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}