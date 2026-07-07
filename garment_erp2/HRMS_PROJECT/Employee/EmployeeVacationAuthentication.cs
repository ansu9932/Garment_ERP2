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
    public partial class EmployeeVacationAuthentication : Form
    {
        public EmployeeVacationAuthentication()
        {
            InitializeComponent();
        }

        private void EmployeeVacationAuthentication_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            GetVacationList();

        }
        private void GetVacationList()
        {
            if (rbtvacation.Checked == true)
            {


                gvVacationRequestList.Columns.Clear();
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = balemp.GetVacationListbybyAPPROVEDONLY("GetVacationListbyUnaprovedList");
                gvVacationRequestList.DataSource = dt;
                Common.gridcolor2(gvVacationRequestList);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvVacationRequestList.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnClickMe";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;


                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvVacationRequestList.Columns.Add(btn1);
                btn1.HeaderText = "VIEW";
                btn1.Text = "VIEW";
                btn1.Name = "btnVIEW";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;


            }
            else if (rbtcancallation.Checked == true)
            {


                gvVacationRequestList.Columns.Clear();
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = balemp.GetVacationListbybyAPPROVEDONLY("GetCancellationListbyUnaproved");
                gvVacationRequestList.DataSource = dt;
                Common.gridcolor2(gvVacationRequestList);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvVacationRequestList.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnClickMe";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvVacationRequestList.Columns.Add(btn1);
                btn1.HeaderText = "VIEW";
                btn1.Text = "VIEW";
                btn1.Name = "btnVIEW";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;

            }

            if (rbtvisarenewa.Checked == true)
            {
                gvVacationRequestList.Columns.Clear();
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = balemp.GeteMPLOYEESTATUSListbyUnaproved("GeteMPLOYEESTATUSListbyUnaproved", rbtvisarenewa.Text.Trim());
                gvVacationRequestList.DataSource = dt;
                Common.gridcolor2(gvVacationRequestList);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvVacationRequestList.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnClickMe";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvVacationRequestList.Columns.Add(btn1);
                btn1.HeaderText = "VIEW";
                btn1.Text = "VIEW";
                btn1.Name = "btnVIEW";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;

            }


        }
        private void DepartmentWiseListbyName(string _Deptname)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.DepartmentWiseListbyName("DepartmentWiseListbyName", _Deptname);
            if (dt.Rows.Count > 0)
            {
                gvDesignationList.DataSource = dt; 
                Common.gridcolor2(gvDesignationList);

            }
        }
        private void gvVacationRequestList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvVacationRequestList.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {
                pictureBox1.Image = null;
                if (rbtvacation.Checked == true)
                {
                    string _lEAVETYPE = string.Empty;
                    _lEAVETYPE = gvVacationRequestList["leavetype", e.RowIndex].Value.ToString();
                    LBLLEAVETYPE.Text = _lEAVETYPE.ToUpper();
                    if (_lEAVETYPE.ToUpper() != "VACATION")
                    {
                        dtpfrom.Visible = false; dtpto.Visible = false;
                        lblfrom.Visible = false; lblto.Visible = false;
                    }
                    txtempid.Text = gvVacationRequestList["EMPID", e.RowIndex].Value.ToString();
                    lblvacationid.Text = gvVacationRequestList["vacationid", e.RowIndex].Value.ToString();
                    pnlvsaAttHistry.Visible = true;


                    LBLFCYNAME.Text = gvVacationRequestList["FACTORYNAME", e.RowIndex].Value.ToString();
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
                if (rbtcancallation.Checked == true)
                {
                    string _lEAVETYPE = string.Empty;
                    _lEAVETYPE = gvVacationRequestList["leavetype", e.RowIndex].Value.ToString();
                    LBLLEAVETYPE.Text = _lEAVETYPE.ToUpper();
                    {
                        lblfrom.Text = "APPX CANC DT:";
                        dtpto.Visible = false;
                        lblto.Visible = false;
                        txtempid.Text = gvVacationRequestList["EMPID", e.RowIndex].Value.ToString();
                        lblvacationid.Text = gvVacationRequestList["id", e.RowIndex].Value.ToString();
                        pnlvsaAttHistry.Visible = true;

                        LBLFCYNAME.Text = gvVacationRequestList["FACTORYNAME", e.RowIndex].Value.ToString();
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

                if (rbtvisarenewa.Checked == true)
                {
                    string _lEAVETYPE = string.Empty;
                    _lEAVETYPE = gvVacationRequestList["leavetype", e.RowIndex].Value.ToString();
                    LBLLEAVETYPE.Text = _lEAVETYPE.ToUpper();
                    {
                        lblfrom.Visible = false;
                        dtpto.Visible = false;
                        lblto.Visible = false;
                        txtempid.Text = gvVacationRequestList["EMPID", e.RowIndex].Value.ToString();
                        lblvacationid.Text = gvVacationRequestList["id", e.RowIndex].Value.ToString();
                        pnlvsaAttHistry.Visible = true;

                        LBLFCYNAME.Text = gvVacationRequestList["FACTORYNAME", e.RowIndex].Value.ToString();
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
            }
            if (e.ColumnIndex == gvVacationRequestList.Columns["btnVIEW"].Index && e.RowIndex >= 0)
            {
                HRMS_PROJECT.Employee.EMPLOYEEvIEW A = new Employee.EMPLOYEEvIEW();
                A._empid = Convert.ToInt32(gvVacationRequestList["EMPID", e.RowIndex].Value.ToString());
                A.Show();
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
        private void btnSave_Click(object sender, EventArgs e)
        {

            if (rbtvacation.Checked == true)
            {
                HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                obj.Empid = Convert.ToInt32(txtempid.Text.Trim());
                obj.Datetime = DateTime.Now;
                obj.Regid = Common.UserID;
                obj.IsActive = true;
                obj.Leavecomment = txtComment.Text.Trim();
                if (rbtApproved.Checked == true) { obj.Status = rbtApproved.Text.ToUpper(); }
                if (rbtReject.Checked == true) { obj.Status = rbtReject.Text.ToUpper(); }
                if (rbthold.Checked == true) { obj.Status = rbthold.Text.ToUpper(); }
                obj.Approvalbywhome = Common.Username1;
                obj.AuthoriedpersonLeaveFrom = Convert.ToDateTime(dtpfrom.Text.Trim());
                obj.AuthorizedpersonLeaveTo = Convert.ToDateTime(dtpto.Text.Trim());
                obj.VacationID = Convert.ToInt32(lblvacationid.Text.Trim());

                try
                {
                    bal.UpdateApprovalVacation("UpdateApprovalVacation", obj);
                    SendingMail1("");
                    GetVacationList();
                    pnlvsaAttHistry.Visible = false;

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }

            }

            else if (rbtcancallation.Checked == true)
            {
                HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                obj.Empid = Convert.ToInt32(txtempid.Text.Trim());
                obj.Datetime = DateTime.Now;
                obj.Regid = Common.UserID;
                obj.IsActive = true;
                obj.Leavecomment = txtComment.Text.Trim();
                if (rbtApproved.Checked == true) { obj.Status = rbtApproved.Text.ToUpper(); }
                if (rbtReject.Checked == true) { obj.Status = rbtReject.Text.ToUpper(); }
                if (rbthold.Checked == true) { obj.Status = rbthold.Text.ToUpper(); }
                obj.Approvalbywhome = Common.Username1;
                obj.AuthoriedpersonLeaveFrom = Convert.ToDateTime(dtpfrom.Text.Trim());
                obj.VacationID = Convert.ToInt32(lblvacationid.Text.Trim());

                try
                {
                    bal.UpdateApprovalCANCALLATION("UpdateApprovalCANCALLATION", obj);
                    SendingMail1("");
                    GetVacationList();
                    pnlvsaAttHistry.Visible = false;
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }

            }
            else if (rbtvisarenewa.Checked == true)
            {
                HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                obj.Empid = Convert.ToInt32(txtempid.Text.Trim());
                obj.Datetime = DateTime.Now;
                obj.Regid = Common.UserID;
                obj.IsActive = true;
                obj.Leavecomment = txtComment.Text.Trim();
                if (rbtApproved.Checked == true) { obj.Status = rbtApproved.Text.ToUpper(); }
                if (rbtReject.Checked == true) { obj.Status = rbtReject.Text.ToUpper(); }
                if (rbthold.Checked == true) { obj.Status = rbthold.Text.ToUpper(); }
                obj.Approvalbywhome = Common.Username1;
                obj.AuthoriedpersonLeaveFrom = Convert.ToDateTime(dtpfrom.Text.Trim());
                obj.VacationID = Convert.ToInt32(lblvacationid.Text.Trim());

                try
                {
                    bal.UpdateApprovalCANCALLATION("UpdateApprovalCANCALLATION", obj);
                    SendingMail1("");
                    GetVacationList();
                    pnlvsaAttHistry.Visible = false;
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }

            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            pnlvsaAttHistry.Visible = false;
        }

        private void gvVacationRequestList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void rbtvacation_CheckedChanged(object sender, EventArgs e)
        {
            GetVacationList();
        }

        private void rbtcancallation_CheckedChanged(object sender, EventArgs e)
        {
            GetVacationList();
        }

        private void rbttermination_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtvisarenewa_CheckedChanged(object sender, EventArgs e)
        {
            GetVacationList();
        }
    }
}
