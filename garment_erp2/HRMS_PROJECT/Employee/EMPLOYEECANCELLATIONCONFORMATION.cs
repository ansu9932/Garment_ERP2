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

namespace garment_erp2.HRMS_PROJECT.Employee
{
    public partial class EMPLOYEECANCELLATIONCONFORMATION : Form
    {
        public EMPLOYEECANCELLATIONCONFORMATION()
        {
            InitializeComponent();
        }
        private void GetCancellationListApprovedOnly()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvVisaAppProcss.DataSource = dt;
            dt = balemp.GetVacationListbybyAPPROVEDONLY("GetCancellationbyAprovedList");
            gvVisaAppProcss.DataSource = dt;
            Common.gridcolor2(gvVisaAppProcss);

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvVisaAppProcss.Columns.Add(btn);
            btn.HeaderText = "Click Me";
            btn.Text = "Click Me";
            btn.Name = "btnClickMe";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;

        }

        private void EMPLOYEECANCELLATIONCONFORMATION_Load(object sender, EventArgs e)
        {
            GetCancellationListApprovedOnly();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();


            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();


            foreach (DataGridViewRow dremp in gvVisaAppProcss.Rows)
            {
                if (dremp.Cells[0].Value != null)
                {
                    Int32 _EmpId = 0;
                    _EmpId = Convert.ToInt32(dremp.Cells["EmpID"].Value);

                    string _type = string.Empty;
                    _type = Convert.ToString(dremp.Cells["Type"].Value);
                    if (_type.ToUpper() == "CANCALATION")
                    {
                        balemp.UpdateCancellationRemarkbyEmpID("UpdateCancellationRemarkbyEmpID", txtremark_applicant.Text.Trim().ToUpper(), Convert.ToInt32(dremp.Cells["ID"].Value));
                        SendingMail(dremp.Cells["EMPNAME"].Value.ToString(), _EmpId.ToString());

                    }
                    else
                    {
                        balemp.UpdateAbsconderRemarkbyEmpID("UpdateAbsconderRemarkbyEmpID", txtremark_applicant.Text.Trim().ToUpper(), Convert.ToInt32(dremp.Cells["ID"].Value));
                        SendingMailAbsconder(dremp.Cells["EMPNAME"].Value.ToString(), _EmpId.ToString());

                    }
                }


            }
            MessageBox.Show("Selected Employee Ready To Cancellation Confirmed");
            GetCancellationListApprovedOnly();
        }

        private void SendingMailAbsconder(string _empname, string _empid)
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();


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
                msg.To.Add("custompro@fashionsforever.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = " EMP ID : " + _empid + " EMP NAME : " + _empname.ToUpper() + " Absconder CONFIRMATATION DONE BY : " + Common.username + " PLEASE PROCESS WITH PAYMENT PROCESS FOR Absconder Employee ";
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                msg.Body = txtremark_applicant.Text.Trim();


                client.Send(msg);
                //InsertPinNumber(_password);

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void SendingMail(string _empname, string _empid)
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();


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
                msg.To.Add("custompro@fashionsforever.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = " EMP ID : " + _empid + " EMP NAME : " + _empname.ToUpper() + " CANCELLATION CONFIRMATATION DONE BY : " + Common.username + " PLEASE PROCESS WITH PAYMENT PROCESS FOR CANCELLATION ";
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                msg.Body = txtremark_applicant.Text.Trim();


                client.Send(msg);
                //InsertPinNumber(_password);

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }


        private void gvVisaAppProcss_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvVisaAppProcss.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {
                HRMS_PROJECT.Employee.EMPLOYEEvIEW A = new Employee.EMPLOYEEvIEW();
                //A._empid = Convert.ToInt32(gvVacationRequestList["EMP ID", e.RowIndex].Value.ToString());
                A._empid = Convert.ToInt32(gvVisaAppProcss["EMPID", e.RowIndex].Value.ToString());
                A.Show();
            }
        }

    }
}
