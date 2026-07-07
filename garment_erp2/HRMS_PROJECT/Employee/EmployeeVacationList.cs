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
    public partial class EmployeeVacationList : Form
    {
        public EmployeeVacationList()
        {
            InitializeComponent();
        }
        private bool Validation_EMPLOYEEPROCESS()
        {
            bool flag = false;

            try
            {

                if (TXTEMPID.Text.ToString().Trim() == "" || TXTEMPID.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required EMPID!"); TXTEMPID.Focus();
                }
                if (rbtvacation.Checked == true)
                {
                    if (txtleavecomment.Text.ToString().Trim() == "" || txtleavecomment.Text.ToString().Trim() == null)
                    {
                        MessageBox.Show("Required Vacation Comment!"); txtleavecomment.Focus();
                    }

                    else
                    {
                        flag = true;
                    }
                }
                if (rbtcancallation.Checked == true)
                {
                    if (txtcancellationcomment.Text.ToString().Trim() == "" || txtcancellationcomment.Text.ToString().Trim() == null)
                    {
                        MessageBox.Show("Required Cancellation Comment!"); txtcancellationcomment.Focus();
                    }

                    else
                    {
                        flag = true;
                    }
                }
                if (rbtvisarenewa.Checked == true)
                {
                    if (txtcancellationcomment.Text.ToString().Trim() == "" || txtcancellationcomment.Text.ToString().Trim() == null)
                    {
                        MessageBox.Show("Required Cancellation Comment!"); txtcancellationcomment.Focus();
                    }

                    else
                    {
                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private bool Validation_ExistingRecord()
        {
            bool flag = false;

            try
            {
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtCheck = new DataTable();
                dtCheck = balemp.RequisionExistOrNotByEMPID("RequisionExistOrNotByEMPID", Convert.ToInt32(TXTEMPID.Text.Trim()));
                if (dtCheck.Rows.Count > 0)
                {
                    flag = false;
                    MessageBox.Show("Selected Employee Already Record Exist Please Check Record...!");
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

        private void btnAddVacation_Click(object sender, EventArgs e)
        {
            if (Validation_EMPLOYEEPROCESS().Equals(true))
            {
                if (Validation_ExistingRecord().Equals(true))
                {
                    if (rbtvacation.Checked == true)
                    {


                        HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
                        HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                        objemp.Empid = Convert.ToInt32(TXTEMPID.Text.Trim());
                        objemp.Leavecomment = txtleavecomment.Text.Trim().ToUpper();
                        objemp.LeaveRequestDate = Convert.ToDateTime(dtpLeaveRequestDate.Text.Trim());
                        objemp.VacationFrom = Convert.ToDateTime(dtpfrom.Text.Trim());
                        objemp.ReturnApxDate = Convert.ToDateTime(dtpReturnAproxDate.Text.Trim());
                        objemp.Regid = Common.UserID;
                        objemp.Status = "UNAPPROVED";
                        if (CHKHISTRY.Checked == true) { objemp.Status = "HISTRY"; }
                        //if (chkGuratentyPaper.Checked == true) { objemp.Gurrentypaperreceived = "YES"; }
                        //if (chkGuratentyPaper.Checked == false) { objemp.Gurrentypaperreceived = "NO"; }
                        objemp.IsActive = true;

                        if (rbtcancallation.Checked == true) { objemp.Leave = rbtcancallation.Text.Trim().ToUpper(); }
                        if (rbtofficialleave.Checked == true) { objemp.Leave = rbtofficialleave.Text.Trim().ToUpper(); }
                        if (rbtvacation.Checked == true) { objemp.Leave = rbtvacation.Text.Trim().ToUpper(); }
                        if (rbtvisarenewa.Checked == true) { objemp.Leave = rbtvisarenewa.Text.Trim().ToUpper(); }

                        try
                        {
                            balemp.Insert_Vacation("Insert_Vacation", objemp);
                            GetVacationList();
                            SendingMail1(rbtvacation.Text.Trim());
                            CLEAR();
                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                        }

                    }
                    else if (rbtcancallation.Checked == true)
                    {


                        HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
                        HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                        objemp.Empid = Convert.ToInt32(TXTEMPID.Text.Trim());
                        objemp.Leavecomment = txtcancellationcomment.Text.Trim().ToUpper();
                        objemp.LeaveRequestDate = Convert.ToDateTime(dtpcancellationdate.Text.Trim());
                        objemp.Regid = Common.UserID;
                        objemp.Status = "UNAPPROVED";
                        if (CHKHISTRY.Checked == true) { objemp.Status = "HISTRY"; }
                        //if (chkGuratentyPaper.Checked == true) { objemp.Gurrentypaperreceived = "YES"; }
                        //if (chkGuratentyPaper.Checked == false) { objemp.Gurrentypaperreceived = "NO"; }
                        objemp.IsActive = true;

                        if (rbtcancallation.Checked == true) { objemp.Leave = rbtcancallation.Text.Trim().ToUpper(); }
                        if (rbtofficialleave.Checked == true) { objemp.Leave = rbtofficialleave.Text.Trim().ToUpper(); }
                        if (rbtvacation.Checked == true) { objemp.Leave = rbtvacation.Text.Trim().ToUpper(); }
                        if (rbtvisarenewa.Checked == true) { objemp.Leave = rbtvisarenewa.Text.Trim().ToUpper(); }

                        objemp.Decisionrequiredearly = "NO";
                        if (chkdecision.Checked == true) { objemp.Decisionrequiredearly = "YES"; }

                        try
                        {
                            balemp.Insert_Cancellation("Insert_Cancellation", objemp);
                            GetCancellationList();
                            SendingMail1(rbtcancallation.Text.Trim());
                            CLEAR();
                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                        }

                    }

                    else if (rbtvisarenewa.Checked == true)
                    {


                        HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
                        HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                        objemp.Empid = Convert.ToInt32(TXTEMPID.Text.Trim());
                        objemp.Leavecomment = txtcancellationcomment.Text.Trim().ToUpper();
                        objemp.LeaveRequestDate = Convert.ToDateTime(dtpcancellationdate.Text.Trim());
                        objemp.Regid = Common.UserID;
                        objemp.Status = "UNAPPROVED";
                        if (CHKHISTRY.Checked == true) { objemp.Status = "HISTRY"; }
                        //if (chkGuratentyPaper.Checked == true) { objemp.Gurrentypaperreceived = "YES"; }
                        //if (chkGuratentyPaper.Checked == false) { objemp.Gurrentypaperreceived = "NO"; }
                        objemp.IsActive = true;

                        if (rbtcancallation.Checked == true) { objemp.Leave = rbtcancallation.Text.Trim().ToUpper(); }
                        if (rbtofficialleave.Checked == true) { objemp.Leave = rbtofficialleave.Text.Trim().ToUpper(); }
                        if (rbtvacation.Checked == true) { objemp.Leave = rbtvacation.Text.Trim().ToUpper(); }
                        if (rbtvisarenewa.Checked == true) { objemp.Leave = rbtvisarenewa.Text.Trim().ToUpper(); }

                        objemp.IsSalaryIncrement = "NO";

                        if (chksalaryincrement.Checked == true)
                        {
                            objemp.IsSalaryIncrement = "YES";
                        }
                        try
                        {
                            balemp.Insert_Cancellation("Insert_Cancellation", objemp);
                            GetCancellationList();
                            GetVacationList();
                            SendingMail1(rbtvisarenewa.Text.Trim());
                            CLEAR();
                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                        }

                    }
                }
            }

        }

        private void CLEAR()
        {
            TXTEMPID.Text = ""; TXTEMPID.Focus();
            txtleavecomment.Text = "";
            chksalaryincrement.Checked = false;
            txtcancellationcomment.Text = "";
            GVVISAHISTRYLIST.DataSource = null;
            gvyearlyleave.DataSource = null;
            gvEmpList.DataSource = null;
            gvVacationRequestList.DataSource = null;
            gvhistry.DataSource = null;
        }
        private void SendingMail1(string _Leavetype)
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
            dt = balemp.GETREQLISTBYEMPID("GETREQLISTBYEMPID", Convert.ToInt32(TXTEMPID.Text.Trim()), _Leavetype.ToUpper());

            StringBuilder stringBuilder = new StringBuilder();

            string tab = "\t";

            StringBuilder sb = new StringBuilder();




            sb.AppendLine("<html>");
            sb.AppendLine(tab + "<body>");
            sb.AppendLine(tab + tab + "<table border=1>");



            // headers.
            sb.Append(tab + tab + tab + "<tr>");

            foreach (DataColumn dc in dt.Columns)
            {
                sb.AppendFormat("<td>{0}</td>", dc.ColumnName);
            }

            sb.AppendLine("</tr>");

            // data rows
            foreach (DataRow dr in dt.Rows)
            {
                sb.Append(tab + tab + tab + "<tr>");

                foreach (DataColumn dc in dt.Columns)
                {
                    string cellValue = dr[dc] != null ? dr[dc].ToString() : "";
                    sb.AppendFormat("<td>{0}</td>", cellValue);
                }

                sb.AppendLine("</tr>");



            }

            sb.AppendLine(tab + tab + "</table>");
            sb.AppendLine(tab + "</body>");
            sb.AppendLine("</html>");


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
                msg.To.Add("custompro@fashionsforever.ae,hq@fashionsforever.ae,mktg@eurotrs.ae,admin@eurotrs.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = " EMP ID : " + TXTEMPID.Text + " EMP NAME : " + lblempname.Text + " TYPE: " + _Leavetype + " REQUEST GENERATED..";
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                msg.Body = sb.ToString();


                client.Send(msg);
                //InsertPinNumber(_password);
                MessageBox.Show("Successfully Sent Message.");
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
        private void GetCancellationList()
        {
            if (TXTEMPID.Text != "")
            {


                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = balemp.GetVacationListbyUnaproved("GetCancellationListbyUnaprovedbyempid", Convert.ToInt32(TXTEMPID.Text.Trim()));
                gvVacationRequestList.DataSource = dt;
                Common.gridcolor2(gvVacationRequestList);
            }
            else
            {
                MessageBox.Show("Please Mention Employee ID..!");
                TXTEMPID.Focus();
            }
        }
        private void GetVacationList()
        {
            pictureBox1.Image = null;
            pictureBox2.Image = null;
            gvVacationRequestList.Columns.Clear();
            if (TXTEMPID.Text != "")
            {

                if (rbtvacation.Checked == true)
                {
                    HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                    DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                    dt = balemp.GetVacationListbyUnaproved1("GetVacationListbyUnaproved", Convert.ToInt32(TXTEMPID.Text.Trim()));
                    gvVacationRequestList.DataSource = dt;
                    Common.gridcolor2(gvVacationRequestList);
                    pnlvacation.Visible = true;
                    MemoryStream stream = new MemoryStream();
                    stream = Common.GetEmployeeImage(Convert.ToInt32(TXTEMPID.Text.Trim()));
                    if (Convert.ToInt64(stream.Length.ToString()) > 0)
                    {
                        pictureBox1.Image = Image.FromStream(stream);
                    }
                }
                if (rbtcancallation.Checked == true)
                {
                    HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                    DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                    dt = balemp.GetVisaStatusListbyUnaprovedbyempid("GetVisaStatusListbyUnaprovedbyempid", Convert.ToInt32(TXTEMPID.Text.Trim()), rbtcancallation.Text.Trim());
                    gvVacationRequestList.DataSource = dt;
                    Common.gridcolor2(gvVacationRequestList);

                    MemoryStream stream = new MemoryStream();
                    stream = Common.GetEmployeeImage(Convert.ToInt32(TXTEMPID.Text.Trim()));
                    if (Convert.ToInt64(stream.Length.ToString()) > 0)
                    {
                        pictureBox2.Image = Image.FromStream(stream);
                    }

                }
                if (rbtvisarenewa.Checked == true)
                {
                    HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                    DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                    dt = balemp.GetVisaStatusListbyUnaprovedbyempid("GetVisaStatusListbyUnaprovedbyempid", Convert.ToInt32(TXTEMPID.Text.Trim()), rbtvisarenewa.Text.Trim());
                    gvVacationRequestList.DataSource = dt;
                    Common.gridcolor2(gvVacationRequestList);

                    MemoryStream stream = new MemoryStream();
                    stream = Common.GetEmployeeImage(Convert.ToInt32(TXTEMPID.Text.Trim()));
                    if (Convert.ToInt64(stream.Length.ToString()) > 0)
                    {
                        pictureBox2.Image = Image.FromStream(stream);
                    }

                }

                if (rbtofficialleave.Checked == true)
                {
                    HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                    DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                    dt = balemp.GetVisaStatusListbyUnaprovedbyempid("GetOfficialListbyUnaproved", Convert.ToInt32(TXTEMPID.Text.Trim()), rbtofficialleave.Text.Trim());
                    gvVacationRequestList.DataSource = dt;
                    Common.gridcolor2(gvVacationRequestList);

                    MemoryStream stream = new MemoryStream();
                    stream = Common.GetEmployeeImage(Convert.ToInt32(TXTEMPID.Text.Trim()));
                    if (Convert.ToInt64(stream.Length.ToString()) > 0)
                    {
                        pictureBox2.Image = Image.FromStream(stream);
                    }

                }

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvVacationRequestList.Columns.Add(btn);
                btn.HeaderText = "EDIT";
                btn.Text = "EDIT";
                btn.Name = "btnEdit";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

            }
        }

        private void TXTEMPID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
                dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()), Common.factoryid);
                gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);
                GetVacationList();
                if (dt.Rows.Count > 0)
                {
                    lblempname.Text = dt.Rows[0]["empname"].ToString();
                    CHKHISTRY.Checked = false;

                }
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TXTEMPID_TextChanged(object sender, EventArgs e)
        {

        }

        private void CHKHISTRY_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKHISTRY.Checked == true)
            {
                if (TXTEMPID.Text != "")
                {
                    pnlHistry.Visible = true; pnlHistry.BringToFront();
                    GetemployeeVisaRenewalList(); GetLeaveDetailsbyEmpID();
                    gethistry();
                }
                else
                {
                    MessageBox.Show("Please Mention Employee ID...!");
                    TXTEMPID.Focus();
                }
            }
            else if (CHKHISTRY.Checked == false)
            {
                pnlHistry.Visible = false;
            }
        }

        private void chktickethistry_CheckedChanged(object sender, EventArgs e)
        {

        }
        private bool Validation_CheckPointVacationHistryEntryOrNot()
        {
            bool flag = false;

            try
            {
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtCheck = new DataTable();
                string _from = string.Empty;
                string _to = string.Empty;

                _from = Convert.ToDateTime(dtpConfirmeDate_From.Text.Trim()).ToString("dd/MMM/yyyy");
                _to = Convert.ToDateTime(dtpConfirmeDate_To.Text.Trim()).ToString("dd/MMM/yyyy");

                dtCheck = balemp.CheckPointVacationHistryEntryOrNot("CheckPointVacationHistryEntryOrNot", Convert.ToInt32(TXTEMPID.Text.Trim()), _from, _to);
                if (dtCheck.Rows.Count > 0)
                {
                    flag = false;
                    MessageBox.Show("Selected Employee  Already Record Exist With This Duration ,  Please Check Record. Below Grid....!");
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
        private bool Validation_CheckPointVisaHistryEntryornot()
        {
            bool flag = false;

            try
            {
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtCheck = new DataTable();
                string _from = string.Empty;
                string _to = string.Empty;

                _from = Convert.ToDateTime(dtpvisafrom.Text.Trim()).ToString("dd/MMM/yyyy");
                _to = Convert.ToDateTime(dtpvisato.Text.Trim()).ToString("dd/MMM/yyyy");

                dtCheck = balemp.CheckPointVacationHistryEntryOrNot("CheckPointVisaHistryEntryornot", Convert.ToInt32(TXTEMPID.Text.Trim()), _from, _to);
                if (dtCheck.Rows.Count > 0)
                {
                    flag = false;
                    MessageBox.Show("Selected Employee  Already Record Exist With This Duration ,  Please Check Record. Below Grid....!");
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
        private bool Validation_Checkyearlyleaveexistornot()
        {
            bool flag = false;

            try
            {
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtCheck = new DataTable();

                dtCheck = balemp.Checkyearlyleaveexistornot("Checkyearlyleaveexistornot", Convert.ToInt32(TXTEMPID.Text.Trim()), txtyear.Text.Trim());
                if (dtCheck.Rows.Count > 0)
                {
                    flag = false;
                    MessageBox.Show("Selected Employee  Already Record Exist Year and Leave,  Please Check Record. Below Grid....!");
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
        private void button1_Click(object sender, EventArgs e)
        {
            if (Validation_CheckPointVacationHistryEntryOrNot().Equals(true))
            {


                HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                objemp.Empid = Convert.ToInt32(TXTEMPID.Text.Trim());
                //objemp.Leavecomment = txtemployeerequestremark.Text.Trim().ToUpper();
                //objemp.LeaveRequestDate = Convert.ToDateTime(dtpLeaveRequestDate.Text.Trim());
                // objemp.VacationFrom = Convert.ToDateTime(dtpemployeeRequestDate_From.Text.Trim());
                // objemp.ReturnApxDate = Convert.ToDateTime(dtpemployeeRequestDate_To.Text.Trim());

                //objemp.AuthoriedpersonLeaveFrom = Convert.ToDateTime(dtpTobeConfirmeDate_From.Text.Trim());
                //objemp.AuthorizedpersonLeaveTo = Convert.ToDateTime(dtpTobConfirmeDate_To.Text.Trim());
                //objemp.ApprovalComment = txtTobeConfirmRemark.Text.Trim().ToUpper();
                //objemp.Approvalbywhome = "GEETHANI";

                objemp.ConfirmLeaveFROM = Convert.ToDateTime(dtpConfirmeDate_From.Text.Trim());
                objemp.ConfirmTo = Convert.ToDateTime(dtpConfirmeDate_To.Text.Trim());
                objemp.ConfirmComment = txtConfirmRemark.Text.Trim().ToUpper();

                objemp.Regid = Common.UserID;
                objemp.Status = "UNAPPROVED";
                if (CHKHISTRY.Checked == true) { objemp.Status = "HISTRY"; }
                //if (chkGuratentyPaper.Checked == true) { objemp.Gurrentypaperreceived = "YES"; }
                //if (chkGuratentyPaper.Checked == false) { objemp.Gurrentypaperreceived = "NO"; }
                objemp.IsActive = true;

                //if (rbtcancallation.Checked == true) { objemp.Leave = rbtcancallation.Text.Trim().ToUpper(); }
                //if (rbttermination.Checked == true) { objemp.Leave = rbttermination.Text.Trim().ToUpper(); }
                //if (rbtvacation.Checked == true) { objemp.Leave = rbtvacation.Text.Trim().ToUpper(); }
                //if (rbtvisarenewa.Checked == true) { objemp.Leave = rbtvisarenewa.Text.Trim().ToUpper(); }
                objemp.Leave = rbtvacation.Text.Trim().ToUpper();

                try
                {
                    balemp.Insert_Vacation_hISTRY("Insert_Vacation_hISTRY", objemp);

                    gethistry();
                    GetemployeeVisaRenewalList1();
                    GetVacationList();
                    MessageBox.Show("Data Update Successfully...!");

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }
        private void GetemployeeVisaRenewalList1()
        {
            if (TXTEMPID.Text != "")
            {


                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); GVVISAHISTRYLIST.DataSource = dt;
                dt = balemp.GetemployeeVisaRenewalList("GetemployeeVisaRenewalList", Convert.ToInt32(TXTEMPID.Text.Trim()));
                GVVISAHISTRYLIST.DataSource = dt;
                Common.gridcolor2(GVVISAHISTRYLIST);
            }
        }
        private void gethistry()
        {
            string _leave = string.Empty;
            if (rbtcancallation.Checked == true) { _leave = rbtcancallation.Text.ToUpper(); }
            if (rbtvacation.Checked == true) { _leave = rbtvacation.Text.ToUpper(); }
            if (rbtvisarenewa.Checked == true) { _leave = rbtvisarenewa.Text.ToUpper(); }
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
            dt = balemp.GetVisaStatusListbyUnaprovedbyempid("gethistrybyempidandleavetype", Convert.ToInt32(TXTEMPID.Text.Trim()), _leave);
            gvhistry.DataSource = dt;
            Common.gridcolor2(gvhistry);

        }

        public bool Validation_Leave()
        {
            bool flage = false;
            if (txtyear.Text.ToString().Trim() == "" || txtyear.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required Year ...!"); txtyear.Focus();
            }
            else if (txtleave.Text.ToString().Trim() == "" || txtleave.Text.ToString().Trim() == null)
            {
                MessageBox.Show("Required No of Leave ...!"); txtleave.Focus();
            }
            else
            {
                flage = true;
            }
            return flage;
        }
        private void button1_Click_1(object sender, EventArgs e)
        {

            if (Validation_Leave().Equals(true))
            {
                if (Validation_Checkyearlyleaveexistornot().Equals(true))
                {


                    HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
                    HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                    objemp.Empid = Convert.ToInt32(TXTEMPID.Text.Trim());
                    objemp.Ttlleave = Convert.ToInt32(txtleave.Text.Trim());
                    objemp.Regid = Common.UserID;
                    objemp.IsActive = true;
                    objemp.Year = txtyear.Text.Trim().ToUpper();
                    objemp.Datetime = DateTime.Now;


                    try
                    {
                        balemp.Insert_YearlyLeave("Insert_YearlyLeave", objemp);
                        MessageBox.Show("Data Update Successfully...!");
                        GetLeaveDetailsbyEmpID();

                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
        }

        private void GetemployeeVisaRenewalList()
        {
            if (TXTEMPID.Text != "")
            {


                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); GVVISAHISTRYLIST.DataSource = dt;
                dt = balemp.GetemployeeVisaRenewalList("GetemployeeVisaRenewalList", Convert.ToInt32(TXTEMPID.Text.Trim()));
                GVVISAHISTRYLIST.DataSource = dt;
                Common.gridcolor2(GVVISAHISTRYLIST);
            }
        }
        private void GetLeaveDetailsbyEmpID()
        {
            if (TXTEMPID.Text != "")
            {


                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = balemp.GetVacationListbyUnaproved("GetLeaveDetailsbyEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()));
                gvyearlyleave.DataSource = dt;
                Common.gridcolor2(gvyearlyleave);
            }
        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbtvacation_CheckedChanged(object sender, EventArgs e)
        {
            pnlmigration.SendToBack();
            pnlmigration.Visible = false;

            if (rbtvacation.Checked == true)
            {
                btnAddVacation.Text = "&VACATION REQUEST FORM ";
                pnlvacation.Visible = true;
                pnlvacation.BringToFront();
                pnlcancallation.Visible = false;
                GetVacationList();
            }
        }

        private void rbtcancallation_CheckedChanged(object sender, EventArgs e)
        {
            pnlmigration.SendToBack();
            pnlmigration.Visible = false;

            if (rbtcancallation.Checked == true)
            {
                btnAddVacation.Text = "&Cancellation REQUEST FORM ";
                pnlvacation.Visible = false;
                pnlvacation.SendToBack();
                label22.Text = rbtcancallation.Text + "Request Date";
                label21.Text = rbtcancallation.Text + "Comment";

                GetVacationList();
                pnlcancallation.Visible = true;
                pnlcancallation.BringToFront();
                
            }
        }

        private void EmployeeVacationList_Load(object sender, EventArgs e)
        {
            pnlvacation.Visible = false;
            pnlcancallation.Visible = false;
            GetVacationList();
            this.WindowState = FormWindowState.Maximized;
            TXTEMPID.Focus();
        }

        private void rbtvisarenewa_CheckedChanged(object sender, EventArgs e)
        {
            pnlmigration.SendToBack();
            pnlmigration.Visible = false;

            if (rbtvisarenewa.Checked == true)
            {
                btnAddVacation.Text = "&Visa Renewal";
                pnlvacation.Visible = false;
                pnlvacation.SendToBack();
                label22.Text = rbtvisarenewa.Text + "Request Date";
                label21.Text = rbtvisarenewa.Text + "Comment";
                chksalaryincrement.Visible = true;
                GetVacationList();
                pnlcancallation.Visible = true;
                pnlcancallation.BringToFront();
                
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Validation_CheckPointVisaHistryEntryornot().Equals(true))
            {


                HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                objemp.Empid = Convert.ToInt32(TXTEMPID.Text.Trim());
                objemp.Regid = Common.UserID;
                objemp.IsActive = true;
                objemp.Datetime = DateTime.Now;
                objemp.ConfirmLeaveFROM = Convert.ToDateTime(dtpvisafrom.Text.Trim());
                objemp.ConfirmTo = Convert.ToDateTime(dtpvisato.Text.Trim());

                try
                {
                    balemp.Insert_VisaRenewalHistry("Insert_VisaRenewalHistry", objemp);
                    MessageBox.Show("Data Update Successfully...!");
                    GetemployeeVisaRenewalList();

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvVacationRequestList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            pnlmigration.Visible = false;


            if (e.ColumnIndex == gvVacationRequestList.Columns["btnEdit"].Index && e.RowIndex >= 0)
            {
                Int32 _VacationID = Convert.ToInt32(gvVacationRequestList["ID", e.RowIndex].Value.ToString());
                string _comment = gvVacationRequestList["comment", e.RowIndex].Value.ToString();
                txtcomment_migration.Text = _comment.ToUpper();
                string _leavetype = gvVacationRequestList["leavetype", e.RowIndex].Value.ToString();
                lblpreviousetype.Text = _leavetype.ToUpper();
                lblvacationid.Text = _VacationID.ToString();

                if (_VacationID > 0)
                {
                    pnlmigration.Visible = true;
                    pnlmigration.BringToFront();
                    if (_leavetype == "VACATION")
                    {
                        rbtVacation_migration.Checked = true;
                    }

                    if (_leavetype == "CANCALATION")
                    {
                        rbtcancalation_migration.Checked = true;
                    }

                    if (_leavetype == "OFFICIAL LEAVE")
                    {
                        rbtofficialleave_migration.Checked = true;
                    }

                    if (_leavetype == "VISA RENEWAL")
                    {
                        rbtvisarenewal_migration.Checked = true;
                    }

                }

            }
        }

        private void btnUpdateMigration_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            string _leavetype = string.Empty;

            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO UPDATE LEAVE MIGRATION.. ?,?", "LEAVE MIGRATION", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (rbtVacation_migration.Checked == true)
                {
                    _leavetype = rbtVacation_migration.Text.Trim().ToUpper();
                }
                if (rbtvisarenewal_migration.Checked == true)
                {
                    _leavetype = rbtvisarenewal_migration.Text.Trim().ToUpper();
                }
                if (rbtofficialleave_migration.Checked == true)
                {
                    _leavetype = rbtofficialleave_migration.Text.Trim().ToUpper();
                }
                if (rbtcancalation_migration.Checked == true)
                {
                    _leavetype = rbtcancalation_migration.Text.Trim().ToUpper();
                }

                balemp.Insert_MigrationHistry("Insert_MigrationHistry", Convert.ToInt32(lblvacationid.Text.Trim()), lblpreviousetype.Text.Trim().ToUpper(), _leavetype, Common.Username1);
                balemp.MigrationLeavetypeOnlyUnApproved("MigrationLeavetypeOnlyUnApproved", Convert.ToInt32(TXTEMPID.Text.Trim()), txtcomment_migration.Text.Trim().ToUpper(), _leavetype, Convert.ToInt32(lblvacationid.Text.Trim()));
                MessageBox.Show("Update Record Successfully...!");
                //TXTEMPID_KeyDown
                TXTEMPID.KeyDown += TXTEMPID_KeyDown;
                pnlmigration.Visible = false;

            }
        }
    }
}
