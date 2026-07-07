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

namespace garment_erp2.HRMS_PROJECT.HR_ADMIN
{
    public partial class OnApprovalStage : Form
    {
        public string _FactoryName = string.Empty;
        public string _LeaveType = string.Empty;
        public string _empid = string.Empty;
        public string _empname = string.Empty;
        public string _vacationid = string.Empty;
        public string _id = string.Empty;

        public OnApprovalStage()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.HR_ADMIN.PendingApprovalListEmployee a = new PendingApprovalListEmployee();
            a._FactoryName = LBLFCYNAME.Text.Trim();
            a._LeaveType = LBLLEAVETYPE.Text.Trim();
            txtempid.Text = _empid.ToString();
            LBLEMPNAME.Text = _empname.ToUpper();
            this.Close();
            a.Show();

        }

        private void OnApprovalStage_Load(object sender, EventArgs e)
        {
            LBLFCYNAME.Text = _FactoryName.ToUpper();
            LBLLEAVETYPE.Text = _LeaveType.ToUpper();
            LBLEMPNAME.Text = _empname.ToUpper();

            this.WindowState = FormWindowState.Maximized;
            GetView();

        }

        private void GetView()
        {
            if (LBLLEAVETYPE.Text.Trim().ToUpper() == "VACATION")
            {
                if (LBLLEAVETYPE.Text.ToUpper() != "VACATION")
                {
                    dtpfrom.Visible = false; dtpto.Visible = false;
                    lblfrom.Visible = false; lblto.Visible = false;
                }
                txtempid.Text = _empid.ToString(); //gvVacationRequestList["EMPID", e.RowIndex].Value.ToString();
                lblvacationid.Text = _vacationid.ToString(); //gvVacationRequestList["vacationid", e.RowIndex].Value.ToString();
                pnlvsaAttHistry.Visible = true;


                //LBLFCYNAME.Text = gvVacationRequestList["FACTORYNAME", e.RowIndex].Value.ToString();
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtsummary = new DataTable();
                dtsummary = bal.GetReportbyFcyandstatus_DESIGNATIONByID("GetReportbyFcyandstatus_DESIGNATIONByID", LBLFCYNAME.Text.ToUpper(), Convert.ToInt32(txtempid.Text.Trim()));
                dtsummary = bal.GetReportbyFcyandstatus_DESIGNATIONByID("GetReportbyFcyandstatus_DESIGNATIONB", LBLFCYNAME.Text.ToUpper(), Convert.ToInt32(dtsummary.Rows[0]["desid"].ToString()));

                gvDesignationList.DataSource = dtsummary; Common.gridcolor2(gvDesignationList);


                MemoryStream stream = new MemoryStream();
                stream = Common.GetEmployeeImage(Convert.ToInt32(txtempid.Text.Trim()));
                if (Convert.ToInt64(stream.Length.ToString()) > 0)
                {
                    pictureBox1.Image = Image.FromStream(stream);
                }

            }
            if (LBLLEAVETYPE.Text.Trim().ToUpper() == "CANCALATION")
            {

                lblfrom.Text = "APPX CANC DT:";
                dtpto.Visible = false;
                lblto.Visible = false;
                txtempid.Text = _empid.ToString(); //gvVacationRequestList["EMPID", e.RowIndex].Value.ToString();
                lblvacationid.Text = _id.ToString(); //gvVacationRequestList["id", e.RowIndex].Value.ToString();
                pnlvsaAttHistry.Visible = true;

                //LBLFCYNAME.Text = gvVacationRequestList["FACTORYNAME", e.RowIndex].Value.ToString();
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtsummary = new DataTable();
                dtsummary = bal.GetReportbyFcyandstatus_DESIGNATIONByID("GetReportbyFcyandstatus_DESIGNATIONByID", LBLFCYNAME.Text.ToUpper(), Convert.ToInt32(txtempid.Text.Trim()));
                dtsummary = bal.GetReportbyFcyandstatus_DESIGNATIONByID("GetReportbyFcyandstatus_DESIGNATIONB", LBLFCYNAME.Text.ToUpper(), Convert.ToInt32(dtsummary.Rows[0]["desid"].ToString()));

                gvDesignationList.DataSource = dtsummary; Common.gridcolor2(gvDesignationList);

                MemoryStream stream = new MemoryStream();
                stream = Common.GetEmployeeImage(Convert.ToInt32(txtempid.Text.Trim()));
                if (Convert.ToInt64(stream.Length.ToString()) > 0)
                {
                    pictureBox1.Image = Image.FromStream(stream);
                }

            }
            if (LBLLEAVETYPE.Text.Trim().ToUpper() == "VISA RENEWAL")
            {


                lblfrom.Visible = false;
                dtpto.Visible = false;
                lblto.Visible = false;
                txtempid.Text = _empid.ToString(); //gvVacationRequestList["EMPID", e.RowIndex].Value.ToString();
                lblvacationid.Text = _vacationid.ToString(); //gvVacationRequestList["id", e.RowIndex].Value.ToString();
                pnlvsaAttHistry.Visible = true;

                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtsummary = new DataTable();
                dtsummary = bal.GetReportbyFcyandstatus_DESIGNATIONByID("GetReportbyFcyandstatus_DESIGNATIONByID", LBLFCYNAME.Text.ToUpper(), Convert.ToInt32(txtempid.Text.Trim()));
                dtsummary = bal.GetReportbyFcyandstatus_DESIGNATIONByID("GetReportbyFcyandstatus_DESIGNATIONB", LBLFCYNAME.Text.ToUpper(), Convert.ToInt32(dtsummary.Rows[0]["desid"].ToString()));
                gvDesignationList.DataSource = dtsummary; Common.gridcolor2(gvDesignationList);


                MemoryStream stream = new MemoryStream();
                stream = Common.GetEmployeeImage(Convert.ToInt32(txtempid.Text.Trim()));
                if (Convert.ToInt64(stream.Length.ToString()) > 0)
                {
                    pictureBox1.Image = Image.FromStream(stream);
                }


            }
            if (LBLLEAVETYPE.Text.Trim().ToUpper() == "OFFICIAL LEAVE")
            {
                
                txtempid.Text = _empid.ToString(); //gvVacationRequestList["EMPID", e.RowIndex].Value.ToString();
                lblvacationid.Text = _vacationid.ToString(); //gvVacationRequestList["vacationid", e.RowIndex].Value.ToString();
                pnlvsaAttHistry.Visible = true;


                //LBLFCYNAME.Text = gvVacationRequestList["FACTORYNAME", e.RowIndex].Value.ToString();
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtsummary = new DataTable();
                dtsummary = bal.GetReportbyFcyandstatus_DESIGNATIONByID("GetReportbyFcyandstatus_DESIGNATIONByID", LBLFCYNAME.Text.ToUpper(), Convert.ToInt32(txtempid.Text.Trim()));
                dtsummary = bal.GetReportbyFcyandstatus_DESIGNATIONByID("GetReportbyFcyandstatus_DESIGNATIONB", LBLFCYNAME.Text.ToUpper(), Convert.ToInt32(dtsummary.Rows[0]["desid"].ToString()));

                gvDesignationList.DataSource = dtsummary; Common.gridcolor2(gvDesignationList);


                MemoryStream stream = new MemoryStream();
                stream = Common.GetEmployeeImage(Convert.ToInt32(txtempid.Text.Trim()));
                if (Convert.ToInt64(stream.Length.ToString()) > 0)
                {
                    pictureBox1.Image = Image.FromStream(stream);
                }

            }
            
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
                msg.Subject = " EMP ID : " + txtempid.Text + " EMP NAME :" + LBLEMPNAME.Text + " " + _Leavetype + " Approved..";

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

        private bool Validation_APPROVALSTAGE()
        {
            bool flag = false;

            try
            {
                if (txtComment.Text.ToString().Trim() == "" || txtComment.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required COMMENT!"); txtComment.Focus();
                }
                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Validation_APPROVALSTAGE().Equals(true))
            {
                if (LBLLEAVETYPE.Text.Trim().ToUpper() == "VACATION")
                {
                    HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
                    HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                    obj.Empid = Convert.ToInt32(txtempid.Text.Trim());
                    obj.Datetime = DateTime.Now;
                    obj.Regid = Common.UserID;
                    obj.IsActive = true;
                    obj.Leavecomment = txtComment.Text.Trim();
                    if (rbtApproved.Checked == true) { obj.Status = rbtApproved.Text.ToUpper(); }
                    if (rbtReject.Checked == true)
                    {
                         

                        if (rbtvacation.Checked == true)
                        {
                            obj.Status = rbtvacation.Text.Trim();
                            LBLLEAVETYPE.Text = rbtvacation.Text.Trim();
                        }
                        if (rbtvisarenewa.Checked == true)
                        {
                            obj.Status = rbtvisarenewa.Text.Trim();
                            LBLLEAVETYPE.Text = rbtvisarenewa.Text.Trim();
                        }
                        if (rbtcancallation.Checked == true)
                        {
                            obj.Status = rbtcancallation.Text.Trim();
                            LBLLEAVETYPE.Text = rbtcancallation.Text.Trim();

                        }
                    }
                    if (rbthold.Checked == true) { obj.Status = rbthold.Text.ToUpper(); }
                    obj.Approvalbywhome = Common.Username1;
                    obj.AuthoriedpersonLeaveFrom = Convert.ToDateTime(dtpfrom.Text.Trim());
                    obj.AuthorizedpersonLeaveTo = Convert.ToDateTime(dtpto.Text.Trim());
                    obj.VacationID = Convert.ToInt32(lblvacationid.Text.Trim());

                    try
                    {
                        if (rbtReject.Checked == true)
                        {
                            bal.UpdateApprovalCANCALLATIONtovisarenewal("UpdateApprovalCANCALLATIONtovisarenewal", obj);
                        }
                        else
                        {
                            bal.UpdateApprovalVacation("UpdateApprovalVacation", obj);
                        }
                        
                        
                        SendingMail1(LBLLEAVETYPE.Text.Trim().ToUpper());

                        HRMS_PROJECT.HR_ADMIN.PendingApprovalListEmployee a = new PendingApprovalListEmployee();
                        a._FactoryName = LBLFCYNAME.Text.Trim();
                        a._LeaveType = LBLLEAVETYPE.Text.Trim();
                        txtempid.Text = _empid.ToString();

                        this.Close();
                        a.Show();

                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }

                }

                else if (LBLLEAVETYPE.Text.Trim().ToUpper() == "OFFICIAL LEAVE")
                {
                    HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
                    HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                    obj.Empid = Convert.ToInt32(txtempid.Text.Trim());
                    obj.Datetime = DateTime.Now;
                    obj.Regid = Common.UserID;
                    obj.IsActive = true;
                    obj.Leavecomment = txtComment.Text.Trim();
                    if (rbtApproved.Checked == true) { obj.Status = rbtApproved.Text.ToUpper(); }
                    if (rbtReject.Checked == true)
                    {


                        if (rbtvacation.Checked == true)
                        {
                            obj.Status = rbtvacation.Text.Trim();
                            LBLLEAVETYPE.Text = rbtvacation.Text.Trim();
                        }
                        if (rbtvisarenewa.Checked == true)
                        {
                            obj.Status = rbtvisarenewa.Text.Trim();
                            LBLLEAVETYPE.Text = rbtvisarenewa.Text.Trim();
                        }
                        if (rbtcancallation.Checked == true)
                        {
                            obj.Status = rbtcancallation.Text.Trim();
                            LBLLEAVETYPE.Text = rbtcancallation.Text.Trim();

                        }
                    }
                    if (rbthold.Checked == true) { obj.Status = rbthold.Text.ToUpper(); }
                    obj.Approvalbywhome = Common.Username1;
                    obj.AuthoriedpersonLeaveFrom = Convert.ToDateTime(dtpfrom.Text.Trim());
                    obj.AuthorizedpersonLeaveTo = Convert.ToDateTime(dtpto.Text.Trim());
                    obj.VacationID = Convert.ToInt32(lblvacationid.Text.Trim());

                    try
                    {
                        if (rbtReject.Checked == true)
                        {
                            bal.UpdateApprovalCANCALLATIONtovisarenewal("UpdateApprovalCANCALLATIONtovisarenewal", obj);
                        }
                        else
                        {
                            bal.UpdateApprovalVacation("UpdateApprovalVacation", obj);
                        }


                        SendingMail1(LBLLEAVETYPE.Text.Trim().ToUpper());

                        HRMS_PROJECT.HR_ADMIN.PendingApprovalListEmployee a = new PendingApprovalListEmployee();
                        a._FactoryName = LBLFCYNAME.Text.Trim();
                        a._LeaveType = LBLLEAVETYPE.Text.Trim();
                        txtempid.Text = _empid.ToString();

                        this.Close();
                        a.Show();

                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }

                }

                else if (LBLLEAVETYPE.Text.Trim().ToUpper() == "CANCALATION")
                {
                    HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
                    HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                    obj.Empid = Convert.ToInt32(txtempid.Text.Trim());
                    obj.Datetime = DateTime.Now;
                    obj.Regid = Common.UserID;
                    obj.IsActive = true;
                    obj.Leavecomment = txtComment.Text.Trim();
                    if (rbtApproved.Checked == true) { obj.Status = rbtApproved.Text.ToUpper(); }
                    if (rbtReject.Checked == true)
                    {
                        //obj.Status = "APPROVED"; //rbtReject.Text.ToUpper();
                        //if (rbtvacation.Checked == true)
                        //{
                        //    obj.Status = rbtvacation.Text.Trim();
                        //}
                        //if (rbtvisarenewa.Checked == true)
                        //{
                        //    obj.Status = rbtvisarenewa.Text.Trim();

                        //}
                        //if (rbtcancallation.Checked == true)
                        //{
                        //    obj.Status = rbtcancallation.Text.Trim();

                        //}

                        if (rbtvacation.Checked == true)
                        {
                            obj.Status = rbtvacation.Text.Trim();
                            LBLLEAVETYPE.Text = rbtvacation.Text.Trim();
                        }
                        if (rbtvisarenewa.Checked == true)
                        {
                            obj.Status = rbtvisarenewa.Text.Trim();
                            LBLLEAVETYPE.Text = rbtvisarenewa.Text.Trim();
                        }
                        if (rbtcancallation.Checked == true)
                        {
                            obj.Status = rbtcancallation.Text.Trim();
                            LBLLEAVETYPE.Text = rbtcancallation.Text.Trim();

                        }

                    }
                    if (rbthold.Checked == true) { obj.Status = rbthold.Text.ToUpper(); }
                    obj.Approvalbywhome = Common.Username1;
                    obj.AuthoriedpersonLeaveFrom = Convert.ToDateTime(dtpfrom.Text.Trim());
                    obj.VacationID = Convert.ToInt32(lblvacationid.Text.Trim());

                    try
                    {
                        if (rbtReject.Checked == true)
                        {
                            bal.UpdateApprovalCANCALLATIONtovisarenewal("UpdateApprovalCANCALLATIONtovisarenewal", obj);
                        }
                        else
                        {
                            bal.UpdateApprovalCANCALLATION("UpdateApprovalCANCALLATION", obj);
                        }
                        //SendingMail1("");
                        SendingMail1(LBLLEAVETYPE.Text.Trim().ToUpper());

                        HRMS_PROJECT.HR_ADMIN.PendingApprovalListEmployee a = new PendingApprovalListEmployee();
                        a._FactoryName = LBLFCYNAME.Text.Trim();
                        a._LeaveType = LBLLEAVETYPE.Text.Trim();
                        txtempid.Text = _empid.ToString();

                        this.Close();
                        a.Show();
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }

                }

                //abco
                else if (LBLLEAVETYPE.Text.Trim().ToUpper() == "ABSCONDER")
                {
                    HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
                    HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                    obj.Empid = Convert.ToInt32(txtempid.Text.Trim());
                    obj.Datetime = DateTime.Now;
                    obj.Regid = Common.UserID;
                    obj.IsActive = true;
                    obj.Leavecomment = txtComment.Text.Trim();
                    if (rbtApproved.Checked == true) { obj.Status = rbtApproved.Text.ToUpper(); }
                    if (rbtReject.Checked == true)
                    {

                        if (rbtvacation.Checked == true)
                        {
                            obj.Status = rbtvacation.Text.Trim();
                            LBLLEAVETYPE.Text = rbtvacation.Text.Trim();
                        }
                        if (rbtvisarenewa.Checked == true)
                        {
                            obj.Status = rbtvisarenewa.Text.Trim();
                            LBLLEAVETYPE.Text = rbtvisarenewa.Text.Trim();
                        }
                        if (rbtcancallation.Checked == true)
                        {
                            obj.Status = rbtcancallation.Text.Trim();
                            LBLLEAVETYPE.Text = rbtcancallation.Text.Trim();

                        }

                    }
                    if (rbthold.Checked == true) { obj.Status = rbthold.Text.ToUpper(); }
                    obj.Approvalbywhome = Common.Username1;
                    obj.AuthoriedpersonLeaveFrom = Convert.ToDateTime(dtpfrom.Text.Trim());
                    obj.VacationID = Convert.ToInt32(lblvacationid.Text.Trim());

                    try
                    {
                        if (rbtReject.Checked == true)
                        {
                            bal.UpdateApprovalCANCALLATIONtovisarenewal("UpdateApprovalCANCALLATIONtovisarenewal", obj);
                        }
                        else
                        {
                            bal.UpdateApprovalCANCALLATION("UpdateApprovalCANCALLATION", obj);
                        }
                        //SendingMail1("");
                        SendingMail1(LBLLEAVETYPE.Text.Trim().ToUpper());

                        HRMS_PROJECT.HR_ADMIN.PendingApprovalListEmployee a = new PendingApprovalListEmployee();
                        a._FactoryName = LBLFCYNAME.Text.Trim();
                        a._LeaveType = LBLLEAVETYPE.Text.Trim();
                        txtempid.Text = _empid.ToString();

                        this.Close();
                        a.Show();
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }

                }

                else if (LBLLEAVETYPE.Text.Trim().ToUpper() == "VISA RENEWAL")
                {
                    HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
                    HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                    obj.Empid = Convert.ToInt32(txtempid.Text.Trim());
                    obj.Datetime = DateTime.Now;
                    obj.Regid = Common.UserID;
                    obj.IsActive = true;
                    obj.Leavecomment = txtComment.Text.Trim();
                    if (rbtApproved.Checked == true) { obj.Status = rbtApproved.Text.ToUpper(); }
                    if (rbtReject.Checked == true)
                    {
                        //obj.Status = rbtReject.Text.ToUpper();
                        //if (rbtvacation.Checked == true)
                        //{
                        //    obj.Status = rbtvacation.Text.Trim();
                        //}
                        //if (rbtvisarenewa.Checked == true)
                        //{
                        //    obj.Status = rbtvisarenewa.Text.Trim();

                        //}
                        //if (rbtcancallation.Checked == true)
                        //{
                        //    obj.Status = rbtcancallation.Text.Trim();

                        //}
                        if (rbtvacation.Checked == true)
                        {
                            obj.Status = rbtvacation.Text.Trim();
                            LBLLEAVETYPE.Text = rbtvacation.Text.Trim();
                        }
                        if (rbtvisarenewa.Checked == true)
                        {
                            obj.Status = rbtvisarenewa.Text.Trim();
                            LBLLEAVETYPE.Text = rbtvisarenewa.Text.Trim();
                        }
                        if (rbtcancallation.Checked == true)
                        {
                            obj.Status = rbtcancallation.Text.Trim();
                            LBLLEAVETYPE.Text = rbtcancallation.Text.Trim();

                        }


                    }
                    if (rbthold.Checked == true) { obj.Status = rbthold.Text.ToUpper(); }
                    obj.Approvalbywhome = Common.Username1;
                    obj.AuthoriedpersonLeaveFrom = Convert.ToDateTime(dtpfrom.Text.Trim());
                    obj.VacationID = Convert.ToInt32(lblvacationid.Text.Trim());

                    try
                    {
                        if (rbtReject.Checked == true)
                        {
                            bal.UpdateApprovalCANCALLATIONtovisarenewal("UpdateApprovalCANCALLATIONtovisarenewal", obj);
                        }
                        else
                        {
                            bal.UpdateApprovalCANCALLATION("UpdateApprovalCANCALLATION", obj);
                        }
                                                
                        //SendingMail1("");
                        SendingMail1(LBLLEAVETYPE.Text.Trim().ToUpper());

                        HRMS_PROJECT.HR_ADMIN.PendingApprovalListEmployee a = new PendingApprovalListEmployee();
                        a._FactoryName = LBLFCYNAME.Text.Trim();
                        a._LeaveType = LBLLEAVETYPE.Text.Trim();
                        txtempid.Text = _empid.ToString();

                        this.Close();
                        a.Show();

                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }

                }
            }
            button1.PerformClick();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EMPLOYEEvIEW A = new Employee.EMPLOYEEvIEW();
            A._empid = Convert.ToInt32(txtempid.Text.Trim());
            A.Show();
        }

        private void ChkFullDetails_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkFullDetails.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtsummary = new DataTable();
                dtsummary = bal.GetReportbyFcyandstatus_DESIGNATIONByID("GetReportbyFcyandstatus_DESIGNATIONByID", LBLFCYNAME.Text.ToUpper(), Convert.ToInt32(txtempid.Text.Trim()));
                dtsummary = bal.GetReportbyFcyandstatus_DESIGNATIONByID("GetReportbyFcyandstatus_DESIGNATIONB_eMPNAME", LBLFCYNAME.Text.ToUpper(), Convert.ToInt32(dtsummary.Rows[0]["desid"].ToString()));

                gvDesignationList.DataSource = dtsummary; Common.gridcolor2(gvDesignationList);

            }
            else if (ChkFullDetails.Checked == false)
            {
                //LBLFCYNAME.Text = gvVacationRequestList["FACTORYNAME", e.RowIndex].Value.ToString();
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtsummary = new DataTable();
                dtsummary = bal.GetReportbyFcyandstatus_DESIGNATIONByID("GetReportbyFcyandstatus_DESIGNATIONByID", LBLFCYNAME.Text.ToUpper(), Convert.ToInt32(txtempid.Text.Trim()));
                dtsummary = bal.GetReportbyFcyandstatus_DESIGNATIONByID("GetReportbyFcyandstatus_DESIGNATIONB", LBLFCYNAME.Text.ToUpper(), Convert.ToInt32(dtsummary.Rows[0]["desid"].ToString()));

                gvDesignationList.DataSource = dtsummary; Common.gridcolor2(gvDesignationList);

            }
        }

        private void rbtReject_CheckedChanged(object sender, EventArgs e)
        {
            pnltransfer.Visible = false;
            if (rbtReject.Checked == true)
            {
                pnltransfer.Visible = true;
                pnltransfer.Focus();
            }
        }
    }
}
