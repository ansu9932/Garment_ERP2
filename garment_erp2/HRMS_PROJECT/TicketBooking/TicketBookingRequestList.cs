using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;


namespace garment_erp2.HRMS_PROJECT.TicketBooking
{

    public partial class TicketBookingRequestList : Form
    {
        string ticketpath = string.Empty;

        List<string> pdfFiles = new List<string>();
        public TicketBookingRequestList()
        {
            InitializeComponent();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void TicketBookingRequestList_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            if (rbtoneway.Checked == true)
            {
                pnlround.Visible = true;
                if (rbtoneway.Checked == true) { pnlround.Visible = false; }
            }
            GVVACATIONAPPROVEDONLY.DataSource = null;
            geticketbookingdetails();


            HR_BAL_ADD_EMPLOYEE bal1 = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt1 = new DataTable();
            dt1 = bal1.getflightdetails("getflightdetails");
            if (dt1.Rows.Count > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    loc1.Insert(i, dt1.Rows[i]["flightname"].ToString());
                    txtfligthname_vacation.AutoCompleteCustomSource = loc1;
                }
            }
            else { txtfligthname_vacation.AutoCompleteCustomSource.Clear(); }

            bal1 = new HR_BAL_ADD_EMPLOYEE();
            dt1 = new DataTable();
            dt1 = bal1.getflightdetails("getAgentName");
            if (dt1.Rows.Count > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    loc1.Insert(i, dt1.Rows[i]["agentname"].ToString());
                    ddlagentname.AutoCompleteCustomSource = loc1;

                }
            }
            else { ddlagentname.AutoCompleteCustomSource.Clear(); }


            bal1 = new HR_BAL_ADD_EMPLOYEE();
            dt1 = new DataTable();
            dt1 = bal1.getflightdetails("getdeparturefrom");
            if (dt1.Rows.Count > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    loc1.Insert(i, dt1.Rows[i]["departurefrom"].ToString());
                    txtdeparturenamefrom_VACATION.AutoCompleteCustomSource = loc1;

                }
            }
            else { txtdeparturenamefrom_VACATION.AutoCompleteCustomSource.Clear(); }


            bal1 = new HR_BAL_ADD_EMPLOYEE();
            dt1 = new DataTable();
            dt1 = bal1.getflightdetails("getarrivalto");
            if (dt1.Rows.Count > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    loc1.Insert(i, dt1.Rows[i]["getarrivalto"].ToString());
                    txtarrivalnameto_vacation.AutoCompleteCustomSource = loc1;

                }
            }
            else { txtarrivalnameto_vacation.AutoCompleteCustomSource.Clear(); }

            chkIspassport.Checked = false;
            chkIspassport.Text = "DEAR " + Common.Username1 + ",  DO YOU HAVE SELECTED EMPLOYEE PASSPORT WITH YOU ..?";

        }

        private void GVVACATIONAPPROVEDONLY_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void rbtNewArrival_CheckedChanged(object sender, EventArgs e)
        {
            GVVACATIONAPPROVEDONLY.DataSource = null;
            geticketbookingdetails();
        }

        private void geticketbookingdetails()
        {
            GVVACATIONAPPROVEDONLY.DataSource = null;
            rbthistry.Checked = false;
            chkIspassport.Visible = false;
            
            if (rbtNewArrival.Checked == true)
            {

                GVVACATIONAPPROVEDONLY.Columns.Clear();

                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
                DataTable dt = new DataTable();
                dt = bal.getempRecurpmentDetails("getVisaApplicatinDetails_IMMIGRATIONDONEoNLY");
                GVVACATIONAPPROVEDONLY.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    GVVACATIONAPPROVEDONLY.DataSource = dt; Common.gridcolor2(GVVACATIONAPPROVEDONLY);
                }


            }
            else if (rbtVacation.Checked == true)
            {
                GVVACATIONAPPROVEDONLY.Columns.Clear();
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); GVVACATIONAPPROVEDONLY.DataSource = dt;
                dt = balemp.GetVacationListbybyAPPROVEDONLY("GetVacationListbyAprovedList");
                GVVACATIONAPPROVEDONLY.DataSource = dt;
                Common.gridcolor2(GVVACATIONAPPROVEDONLY);
                chkIspassport.Visible = true;
                chkIspassport.Text = "DEAR " + Common.Username1 + ",  DO YOU HAVE SELECTED EMPLOYEE PASSPORT WITH YOU ..?";



            }
            else if (rbtcancallation.Checked == true)
            {
                GVVACATIONAPPROVEDONLY.Columns.Clear();
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); GVVACATIONAPPROVEDONLY.DataSource = dt;
                dt = balemp.GetCancellationDon("GetCancellationDon");
                GVVACATIONAPPROVEDONLY.DataSource = dt;
                Common.gridcolor2(GVVACATIONAPPROVEDONLY);


            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            lblSelectedUser.Text = "-";
            if (GVVACATIONAPPROVEDONLY.SelectedRows.Count > 0)
            {
                PNLTICKETHISTRY.Visible = true;
                if (rbtNewArrival.Checked == true)
                {
                    lblSelectedUser.Text = "DEAR " + Common.username + ", YOU HAVE SELECTED [ " + GVVACATIONAPPROVEDONLY.SelectedRows.Count.ToString() + " ] APPLICANT.";
                }
                else
                {
                    lblSelectedUser.Text = "DEAR " + Common.username + ", YOU HAVE SELECTED [ " + GVVACATIONAPPROVEDONLY.SelectedRows.Count.ToString() + " ] EMPLOYEE.";
                }

                if (rbtcancallation.Checked == true)
                {
                    rbtroundtrip.Enabled = false;
                    rbtLoan.Enabled = false;
                }
            }
            else
            {
                if (rbtNewArrival.Checked == true)
                {

                    MessageBox.Show("PLEASE SELECT APPLICANT...!");
                }
                else
                {
                    MessageBox.Show("PLEASE SELECT EMPLOYEE...!");
                }
            }



        }
        private void CLEAR()
        {
            txtpath.Text = "";
            txtdeparturenamefrom_VACATION.Text = "";
            txtarrivalnameto_vacation.Text = "";
            txtarrivalnameto_VAC.Text = "";
            TXTDEPARTUREnameFROM_VAC.Text = "";
            txtfligthname_vacation.Text = "";
            TXTFLIGHTNUMBER_VACATION.Text = "";
            txtticketnumber_vacation.Text = "";
            TXTTICKETAMOUNT_VACATION.Text = "";
            ddlagentname.Text = "";
            TXTREMARK_VACATION.Text = "";
            lblvacationid.Text = "0";
            GVVACATIONAPPROVEDONLY.DataSource = null;
            //geticketbookingdetails();

        }

        public void AddTicketDocumentDetails1(Int32 _ApplicantID, Int32 _VacationID)
        {

            string filetype;
            string filename;

            SqlConnection connect = new SqlConnection(@"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro");
            //SqlConnection(@"Data Source=192.168.2.21\SQLEXPRESS;Initial Catalog=te;Integrated Security=True");
            connect.Open();


            filename = txtpath.Text.Substring(Convert.ToInt32(txtpath.Text.LastIndexOf("\\")) + 1, txtpath.Text.Length - (Convert.ToInt32(txtpath.Text.LastIndexOf("\\")) + 1));
            filetype = txtpath.Text.Substring(Convert.ToInt32(txtpath.Text.LastIndexOf(".")) + 1, txtpath.Text.Length - (Convert.ToInt32(txtpath.Text.LastIndexOf(".")) + 1));

            //Validate user upload only specific bytes - un comment below lines if you need to validate only PDF files

            if (filetype.ToUpper() != "PDF")
            {
                MessageBox.Show("Upload Only PDF Files");


                return;
            }

            byte[] FileBytes = null;

            try
            {
                // Open file to read using file path
                FileStream FS = new FileStream(txtpath.Text, System.IO.FileMode.Open, System.IO.FileAccess.Read);

                // Add filestream to binary reader
                BinaryReader BR = new BinaryReader(FS);

                // get total byte length of the file
                long allbytes = new FileInfo(txtpath.Text).Length;

                // read entire file into buffer
                FileBytes = BR.ReadBytes((Int32)allbytes);

                // close all instances
                FS.Close();
                FS.Dispose();
                BR.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during File Read " + ex.ToString());
            }

            //Store File Bytes in database image filed 

            SqlCommand sqlcmd = new SqlCommand("insert into HRemployeevacationDocumentation(fname,fcontent,vacationid,datetime,isactive,username) values (@FN, @FB,@vacationid,@datetime,@isactive,@USERNAME)", connect);
            sqlcmd.Parameters.AddWithValue("@FN", filename);
            sqlcmd.Parameters.AddWithValue("@FB", FileBytes);
            sqlcmd.Parameters.AddWithValue("@vacationid", _VacationID);
            sqlcmd.Parameters.AddWithValue("@datetime", DateTime.Now);
            sqlcmd.Parameters.AddWithValue("@isactive", true);
            sqlcmd.Parameters.AddWithValue("@USERNAME", Common.username);

            sqlcmd.ExecuteNonQuery();
            connect.Close();

            //string installedPath = string.Empty;

            //if (System.IO.File.Exists(txtpath.Text))
            //{
            //    //Check validation of Not Null for PurchaseId, Supplier Id, SupplierName, Bill No 
            //    Random R = new Random();
            //    R.Next();
            //    Int32 _VAL = R.Next() + 1;
            //    //_VAL = Convert.ToInt32(lblvacationid.Text.Trim());
            //    ticketpath = Convert.ToString(Common.InsertBuyerCode("TICKETBOOKING"));  // Convert.ToInt32(lblvacationid.Text.Trim());

            //    if (!System.IO.Directory.Exists(Application.StartupPath + "\\TicketEmployeeList\\" + ticketpath.ToString()))
            //    {
            //        System.IO.Directory.CreateDirectory(Application.StartupPath + "\\TicketEmployeeList\\" + ticketpath.ToString());
            //    }

            //    //Save file as Image_Path = fname;
            //    //System.IO.Directory.CreateDirectory(Application.StartupPath + "\\FABRICINVOICE\\" + txtuploadinginvoice.Text.ToString().Trim() + "\\" + ddlInvNo.Text.ToString().Trim());
            //    string path = Application.StartupPath + "\\TicketEmployeeList\\" + ticketpath.ToString();
            //    installedPath = path;
            //    string myFilePath = path;
            //    string FileName = string.Empty;
            //    string extension = System.IO.Path.ChangeExtension(path, ".pdf");
            //    string fileName = System.IO.Path.GetFileName(path);

            //}

            ////Save pdf files in installedPath ??

            //foreach (string sourceFileName in pdfFiles)
            //{
            //    string destinationFileName = System.IO.Path.Combine(installedPath, System.IO.Path.GetFileName(sourceFileName));
            //    System.IO.File.Copy(sourceFileName, destinationFileName);
            //}
        }
        private void SendingMail(string filename, string extension, string _empid, string _empname, string _TYPE, string _fcyname)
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

                string _gETFILENAME = string.Empty;
                _gETFILENAME = filename + extension;
                //System.Net.Mail.Attachment attachment;
                // Get all the files in the sourceDir
                //string _path = Application.StartupPath + "\\TicketEmployeeList\\" + lblvacationid.Text.ToString().Trim() + "\\" + _gETFILENAME;
                //string _path = Application.StartupPath + "\\TicketEmployeeList\\" + ticketpath.ToString() + "\\" + _gETFILENAME;
                string _path = txtpath.Text.Trim().ToUpper();

                // Get the files that their extension are either pdf of xls. 
                Attachment attachment;
                //Load or add an attachment
                attachment = new Attachment(_path);
                //Save the attachment to a different path
                msg.Attachments.Add(attachment);
                //Now add the attachment to the message
                //Create an instance of the SmtpClient Class

                //_fromemailid
                //msg.To.Add("erp@fashionsforever.ae");
                //msg.To.Add("custompro@fashionsforever.ae,hq@fashionsforever.ae,timekeep@fashionsforever.ae,mktg@eurotrs.ae,pro@eurotrs.ae");

                if (_fcyname.ToUpper() == "EURO")
                {
                    msg.To.Add("custompro@fashionsforever.ae,hq@fashionsforever.ae,timekeep@fashionsforever.ae,eni@eurotrs.ae,mktg@eurotrs.ae");
                }
                else
                {
                    msg.To.Add("hq@fashionsforever.ae,mktg@eurotrs.ae,eni@eurotrs.ae,ugffab@eurotrs.ae,ugfprdn@eurotrs.ae,universal.garment.factory@gmail.com");
                }
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = "PLEASE FIND ATTACHED TICKET CONFIRMATION FOR " + _fcyname.ToUpper() + "  EMP ID # " + _empid + "  EMPNAME " + _empname + " FOR " + _TYPE + "";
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

        private void SendingMail_REVISEDTCKET(string filename, string extension)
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

                string _gETFILENAME = string.Empty;
                _gETFILENAME = filename + extension;
                //System.Net.Mail.Attachment attachment;
                // Get all the files in the sourceDir
                string _path = Application.StartupPath + "\\TicketEmployeeList\\" + lblvacationid.Text.ToString().Trim() + "\\" + _gETFILENAME;
                // Get the files that their extension are either pdf of xls. 
                Attachment attachment;
                //Load or add an attachment
                attachment = new Attachment(_path);
                //Save the attachment to a different path
                msg.Attachments.Add(attachment);
                //Now add the attachment to the message
                //Create an instance of the SmtpClient Class

                //_fromemailid
                msg.To.Add("erp@fashionsforever.ae");
                msg.To.Add("custompro@fashionsforever.ae,hq@fashionsforever.ae,timekeep@fashionsforever.ae,mktg@eurotrs.ae,eni@eurotrs.ae,pro@eurotrs.ae");
                //msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = "PLEASE FIND ATTACHED REVISED TICKET CONFIRMATION";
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

        private void SendingMail1(string filename, string extension, Int32 _TempID, string _applicantname, string _TYPE)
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

                string _gETFILENAME = string.Empty;
                _gETFILENAME = filename + extension;
                //System.Net.Mail.Attachment attachment;
                // Get all the files in the sourceDir
                //string _path = Application.StartupPath + "\\TicketEmployeeList\\" + lblvacationid.Text.ToString().Trim() + "\\" + _gETFILENAME;
                //string _path = Application.StartupPath + "\\ApplicantTicketEmployeeList\\" + ticketpath.ToString() + "\\" + _gETFILENAME;

                string _path = txtpath.Text.Trim().ToUpper();


                //System.IO.Directory.CreateDirectory(Application.StartupPath + "\\ApplicantTicketEmployeeList\\" + ticketpath.ToString());
                // Get the files that their extension are either pdf of xls. 
                Attachment attachment;
                //Load or add an attachment
                attachment = new Attachment(_path);
                //Save the attachment to a different path
                msg.Attachments.Add(attachment);
                //Now add the attachment to the message
                //Create an instance of the SmtpClient Class

                //_fromemailid
                //msg.To.Add("erp@fashionsforever.ae");
                msg.To.Add("custompro@fashionsforever.ae,hq@fashionsforever.ae,timekeep@fashionsforever.ae,mktg@eurotrs.ae,eni@eurotrs.ae,pro@eurotrs.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = " Applicant ID : " + _TempID.ToString() + " APPLICANT NAME : " + _applicantname + "  TICKET CONFIRMATION  " + _TYPE + "";
                //msg.Subject = "PLEASE FIND ATTACHED TICKET CONFIRMATION" + "EMP ID # " + _empid + "  EMPNAME " + _empname;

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

        public void AddTicketDocumentDetails(Int32 _ApplicantID, Int32 _VacationID)
        {
            string filetype;
            string filename;

            SqlConnection connect = new SqlConnection(@"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro");
            connect.Open();


            filename = txtpath.Text.Substring(Convert.ToInt32(txtpath.Text.LastIndexOf("\\")) + 1, txtpath.Text.Length - (Convert.ToInt32(txtpath.Text.LastIndexOf("\\")) + 1));
            filetype = txtpath.Text.Substring(Convert.ToInt32(txtpath.Text.LastIndexOf(".")) + 1, txtpath.Text.Length - (Convert.ToInt32(txtpath.Text.LastIndexOf(".")) + 1));

            //Validate user upload only specific bytes - un comment below lines if you need to validate only PDF files

            byte[] FileBytes = null;
            if (filetype.ToUpper() != "PDF")
            {
                FileStream FS = new FileStream(txtpath.Text, System.IO.FileMode.Open, System.IO.FileAccess.Read);

                // Add filestream to binary reader
                BinaryReader BR = new BinaryReader(FS);

                // get total byte length of the file
                long allbytes = new FileInfo(txtpath.Text).Length;

                // read entire file into buffer
                FileBytes = BR.ReadBytes((Int32)allbytes);

                // close all instances
                FS.Close();
                FS.Dispose();
                BR.Close();
            }


            try
            {
                // Open file to read using file path
                FileStream FS = new FileStream(txtpath.Text, System.IO.FileMode.Open, System.IO.FileAccess.Read);

                // Add filestream to binary reader
                BinaryReader BR = new BinaryReader(FS);

                // get total byte length of the file
                long allbytes = new FileInfo(txtpath.Text).Length;

                // read entire file into buffer
                FileBytes = BR.ReadBytes((Int32)allbytes);

                // close all instances
                FS.Close();
                FS.Dispose();
                BR.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during File Read " + ex.ToString());
            }

            //Store File Bytes in database image filed 

            SqlCommand sqlcmd = new SqlCommand("insert into HRemployeevacationDocumentation(vacationid,fname,fcontent,username,datetime,isactive) values (@vacationid,@FN, @FB,@USERNAME,@datetime,@isactive)", connect);
            sqlcmd.Parameters.AddWithValue("@FN", filename);
            sqlcmd.Parameters.AddWithValue("@FB", FileBytes);
            sqlcmd.Parameters.AddWithValue("@vacationid", _VacationID);
            sqlcmd.Parameters.AddWithValue("@datetime", DateTime.Now);
            sqlcmd.Parameters.AddWithValue("@USERNAME", Common.username);
            sqlcmd.Parameters.AddWithValue("isactive", true);

            sqlcmd.ExecuteNonQuery();
            connect.Close();



            //string installedPath = string.Empty;

            //if (System.IO.File.Exists(txtpath.Text))
            //{
            //    //Check validation of Not Null for PurchaseId, Supplier Id, SupplierName, Bill No 
            //    Random R = new Random();
            //    R.Next();
            //    //Int32 _VAL = R.Next() + 1;
            //    ticketpath = Convert.ToString(Common.InsertBuyerCode("TICKETBOOKING"));  //Convert.ToInt32(_ApplicantID.ToString());

            //    if (!System.IO.Directory.Exists(Application.StartupPath + "\\ApplicantTicketEmployeeList\\" + ticketpath.ToString()))
            //    {
            //        System.IO.Directory.CreateDirectory(Application.StartupPath + "\\ApplicantTicketEmployeeList\\" + ticketpath.ToString());
            //    }

            //    //Save file as Image_Path = fname;
            //    //System.IO.Directory.CreateDirectory(Application.StartupPath + "\\FABRICINVOICE\\" + txtuploadinginvoice.Text.ToString().Trim() + "\\" + ddlInvNo.Text.ToString().Trim());
            //    string path = Application.StartupPath + "\\ApplicantTicketEmployeeList\\" + ticketpath.ToString();
            //    installedPath = path;
            //    string myFilePath = path;
            //    string FileName = string.Empty;
            //    string extension = System.IO.Path.ChangeExtension(path, ".pdf");
            //    string fileName = System.IO.Path.GetFileName(path);

            //}

            ////Save pdf files in installedPath ??

            //foreach (string sourceFileName in pdfFiles)
            //{
            //    string destinationFileName = System.IO.Path.Combine(installedPath, System.IO.Path.GetFileName(sourceFileName));
            //    System.IO.File.Copy(sourceFileName, destinationFileName);
            //}

        }
        private void applicantclear()
        {
            txtfligthname_vacation.Text = "";
            txtdeparturefrom_VACATION.Text = "";
            txtarrivalnameto_VAC.Text = "";
            TXTFLIGHTNUMBER_VACATION.Text = "";
            TXTTICKETAMOUNT_VACATION.Text = "";
            txtticketnumber_vacation.Text = "";
            TXTREMARK_VACATION.Text = "";
            ddlagentname.Text = "";
            txtpath.Text = "";

        }
        private bool Validation_EMPLOYEETicketBookingProcess()
        {
            bool flag = false;

            try
            {



                if (txtdeparturenamefrom_VACATION.Text.ToString().Trim() == "" || txtdeparturenamefrom_VACATION.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required DEPARTURE NAME FROM !"); txtdeparturenamefrom_VACATION.Focus();
                    txtdeparturenamefrom_VACATION.BackColor = Color.RosyBrown;

                }
                else if (txtarrivalnameto_vacation.Text.ToString().Trim() == "" || txtarrivalnameto_vacation.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ARRIVAL NAME TO!"); txtarrivalnameto_vacation.Focus();
                    txtarrivalnameto_vacation.BackColor = Color.RosyBrown;
                }
                else if (txtfligthname_vacation.Text.ToString().Trim() == "" || txtfligthname_vacation.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required FLIGHT NAME!"); txtfligthname_vacation.Focus();
                    txtfligthname_vacation.BackColor = Color.RosyBrown;
                }
                else if (TXTFLIGHTNUMBER_VACATION.Text.ToString().Trim() == "" || TXTFLIGHTNUMBER_VACATION.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required FLIGHT NUMBER!"); TXTFLIGHTNUMBER_VACATION.Focus();
                    TXTFLIGHTNUMBER_VACATION.BackColor = Color.RosyBrown;
                }
                else if (txtticketnumber_vacation.Text.ToString().Trim() == "" || txtticketnumber_vacation.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required TICKET NUMBER!"); txtticketnumber_vacation.Focus();
                    txtticketnumber_vacation.BackColor = Color.RosyBrown;
                }
                else if (TXTTICKETAMOUNT_VACATION.Text.ToString().Trim() == "" || TXTTICKETAMOUNT_VACATION.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required TICKET AMOUNT!"); TXTTICKETAMOUNT_VACATION.Focus();
                    TXTTICKETAMOUNT_VACATION.BackColor = Color.RosyBrown;
                }
                else if (ddlagentname.Text.ToString().Trim() == "" || ddlagentname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Agent Name!"); ddlagentname.Focus();
                    ddlagentname.BackColor = Color.RosyBrown;
                }
                else if (TXTREMARK_VACATION.Text.ToString().Trim() == "" || TXTREMARK_VACATION.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Remark !"); TXTREMARK_VACATION.Focus();
                    TXTREMARK_VACATION.BackColor = Color.RosyBrown;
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
        private void btnsaveticketvacation_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BAL_ADD_EMPLOYEE balm = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            obj.DepartureFrom = DateTime.Now;
            obj.ArrivalTo = DateTime.Now;
            obj.DepartureTo = DateTime.Now;
            obj.ArrivalTo = DateTime.Now;

            Int32 _TempID = 0;
            Int32 _emp = 0;
            if (Validation_EMPLOYEETicketBookingProcess().Equals(true))
            {


                if (rbtNewArrival.Checked == true)
                {

                    string extension = System.IO.Path.GetExtension(txtpath.Text.ToUpper());
                    string fileName = System.IO.Path.GetFileNameWithoutExtension(txtpath.Text.ToUpper());
                    obj.Isattachment = "NO";
                    if (txtpath.Text != "") { obj.Isattachment = "YES"; }
                    obj.Filename = fileName;
                    obj.Extension = extension;
                    string _applicantname = string.Empty;

                    if (GVVACATIONAPPROVEDONLY.SelectedRows.Count > 0)
                    {
                        for (int k = 0; k < GVVACATIONAPPROVEDONLY.SelectedRows.Count; k++)
                        {

                            int selectedIndex = GVVACATIONAPPROVEDONLY.SelectedRows[k].Index;

                            lblvacationid.Text = GVVACATIONAPPROVEDONLY["ID", selectedIndex].Value.ToString();

                            obj.TempEmpid = Convert.ToInt32(GVVACATIONAPPROVEDONLY["Applicant ID", selectedIndex].Value.ToString());
                            _TempID = Convert.ToInt32(GVVACATIONAPPROVEDONLY["Applicant ID", selectedIndex].Value.ToString());

                            string _lblApplicantChargeType = string.Empty;
                            //_lblApplicantChargeType = GVVACATIONAPPROVEDONLY["ChargesType", selectedIndex].Value.ToString();

                            if (rbtLoan.Checked == true) { _lblApplicantChargeType = rbtLoan.Text.Trim().ToUpper(); }
                            if (rbtcompanyprovided.Checked == true) { _lblApplicantChargeType = rbtcompanyprovided.Text.Trim().ToUpper(); }
                            if (rbtself.Checked == true) { _lblApplicantChargeType = rbtself.Text.Trim().ToUpper(); }

                            obj.TicketBookingType = "Applicant Ticket Booking";
                            obj.DepartureFrom = Convert.ToDateTime(txtdeparturefrom_VACATION.Text.Trim().ToUpper());
                            obj.ArrivalTo = Convert.ToDateTime(txtarrivalto_vacation.Text.Trim().ToUpper());

                            if (rbtoneway.Checked == true)
                            {
                                obj.TicketBookingType = rbtoneway.Text.ToUpper();
                                obj.DepartureFrom = Convert.ToDateTime(txtdeparturefrom_VACATION.Text.Trim().ToUpper());
                                //obj.ArrivalTo = Convert.ToDateTime(txtarrivalto_VAC.Text.Trim().ToUpper());

                                obj.DepartureNameFrom = (txtdeparturenamefrom_VACATION.Text.Trim().ToUpper());
                                obj.ArrivalNameto = (txtarrivalnameto_VAC.Text.Trim().ToUpper());



                            }
                            if (rbtroundtrip.Checked == true)
                            {
                                obj.TicketBookingType = rbtroundtrip.Text.ToUpper();
                                obj.DepartureFrom = Convert.ToDateTime(txtdeparturefrom_VACATION.Text.Trim().ToUpper());
                                obj.DepartureTo = Convert.ToDateTime(TXTDEPARTUREFROM_VAC.Text.Trim().ToUpper());
                                obj.ArrivalFrom = Convert.ToDateTime(txtarrivalto_vacation.Text.Trim().ToUpper());
                                obj.ArrivalTo = Convert.ToDateTime(txtarrivalto_VAC.Text.Trim().ToUpper());

                                obj.DepartureNameFrom = (txtdeparturenamefrom_VACATION.Text.Trim().ToUpper());
                                obj.DepartureNameto = (TXTDEPARTUREnameFROM_VAC.Text.Trim().ToUpper());
                                obj.ArrivalNameFrom = (txtarrivalnameto_vacation.Text.Trim().ToUpper());
                                obj.ArrivalNameto = (txtarrivalnameto_VAC.Text.Trim().ToUpper());


                            }


                            obj.FlightName = txtfligthname_vacation.Text.Trim().ToUpper();
                            obj.FlightNumber = TXTFLIGHTNUMBER_VACATION.Text.Trim().ToUpper();
                            obj.TicketNumber = txtticketnumber_vacation.Text.Trim().ToUpper();
                            obj.TicketAmount = Convert.ToDecimal(TXTTICKETAMOUNT_VACATION.Text.Trim());
                            obj.AgentName = ddlagentname.Text.Trim().ToUpper();
                            obj.TicketBookedbyWhome = Common.username;
                            obj.Datetime = DateTime.Now;
                            obj.Regid = Common.UserID;
                            obj.IsActive = true;
                            obj.Remark = TXTREMARK_VACATION.Text.Trim().ToUpper();
                            _applicantname = Common.GetApplicantNamebyID(obj.TempEmpid);

                            if (rbtLoan.Checked == true) { obj.Ticketstatus = rbtLoan.Text.ToUpper(); }
                            if (rbtcompanyprovided.Checked == true) { obj.Ticketstatus = rbtcompanyprovided.Text.ToUpper(); }
                            if (rbtself.Checked == true) { obj.Ticketstatus = rbtself.Text.ToUpper(); }
                            obj.TicketAmount = Convert.ToDecimal(TXTTICKETAMOUNT_VACATION.Text.Trim());
                            obj.AgentName = ddlagentname.Text.Trim().ToUpper();

                            obj.Dateofbooking= Convert.ToDateTime(dtpDateOfBooking.Text.Trim().ToUpper());

                            try
                            {

                                DateTime _Departure_From = DateTime.Now;
                                DateTime _ArrivalTo = DateTime.Now;
                                _Departure_From = obj.DepartureFrom;
                                _ArrivalTo = obj.ArrivalTo;
                                AddTicketDocumentDetails(obj.TempEmpid, Convert.ToInt32(lblvacationid.Text.Trim()));
                                bal.Insert_TicketProfil_aPPLICANT("Insert_TicketProfil", obj);
                                bal.UpdateTicketDetailsbytempempid("UpdateTicketDetailsbytempempid", Convert.ToInt32(obj.TempEmpid.ToString()), Convert.ToDateTime(txtarrivalto_vacation.Text.Trim()), Common.Username1, _lblApplicantChargeType.ToUpper());


                            }
                            catch (Exception exp)
                            {
                                MessageBox.Show(exp.Message);
                            }


                        }
                        string _type = string.Empty;
                        _type = "NEW ARRIVAL";
                        SendingMail1(fileName, extension, _TempID, _applicantname, _type.ToUpper());
                        PNLTICKETHISTRY.Visible = false;


                    }
                    //applicantclear();

                }
                if (rbtcancallation.Checked == true)
                {
                    string extension = System.IO.Path.GetExtension(txtpath.Text.ToUpper());
                    string fileName = System.IO.Path.GetFileNameWithoutExtension(txtpath.Text.ToUpper());
                    obj.Isattachment = "NO";
                    if (txtpath.Text != "") { obj.Isattachment = "YES"; }
                    obj.Filename = fileName;
                    obj.Extension = extension;
                    string _empname = string.Empty;
                    Int32 _fcyid = 0;

                    if (GVVACATIONAPPROVEDONLY.SelectedRows.Count > 0)
                    {
                        for (int k = 0; k < GVVACATIONAPPROVEDONLY.SelectedRows.Count; k++)
                        {

                            int selectedIndex = GVVACATIONAPPROVEDONLY.SelectedRows[k].Index;

                            lblvacationid.Text = GVVACATIONAPPROVEDONLY["ID", selectedIndex].Value.ToString();

                            obj.EmpId = Convert.ToInt32(GVVACATIONAPPROVEDONLY["EMP ID", selectedIndex].Value.ToString());
                            _fcyid = Convert.ToInt32(GVVACATIONAPPROVEDONLY["fcyid", selectedIndex].Value.ToString());


                            _empname = Common.GetEmployeeNamebyEmpID(obj.EmpId);
                            _emp = obj.EmpId;

                            if (rbtoneway.Checked == true)
                            {
                                obj.TicketBookingType = rbtoneway.Text.ToUpper();
                                obj.DepartureFrom = Convert.ToDateTime(txtdeparturefrom_VACATION.Text.Trim().ToUpper());
                                //obj.ArrivalTo = Convert.ToDateTime(txtarrivalto_VAC.Text.Trim().ToUpper());

                                obj.DepartureNameFrom = (txtdeparturenamefrom_VACATION.Text.Trim().ToUpper());
                                obj.ArrivalNameto = (txtarrivalnameto_VAC.Text.Trim().ToUpper());



                            }
                            if (rbtroundtrip.Checked == true)
                            {
                                obj.TicketBookingType = rbtroundtrip.Text.ToUpper();
                                obj.DepartureFrom = Convert.ToDateTime(txtdeparturefrom_VACATION.Text.Trim().ToUpper());
                                obj.DepartureTo = Convert.ToDateTime(TXTDEPARTUREFROM_VAC.Text.Trim().ToUpper());
                                obj.ArrivalFrom = Convert.ToDateTime(txtarrivalto_vacation.Text.Trim().ToUpper());
                                obj.ArrivalTo = Convert.ToDateTime(txtarrivalto_VAC.Text.Trim().ToUpper());

                                obj.DepartureNameFrom = (txtdeparturenamefrom_VACATION.Text.Trim().ToUpper());
                                obj.DepartureNameto = (TXTDEPARTUREnameFROM_VAC.Text.Trim().ToUpper());
                                obj.ArrivalNameFrom = (txtarrivalnameto_vacation.Text.Trim().ToUpper());
                                obj.ArrivalNameto = (txtarrivalnameto_VAC.Text.Trim().ToUpper());


                            }

                            obj.FlightName = txtfligthname_vacation.Text.Trim().ToUpper();
                            obj.FlightNumber = TXTFLIGHTNUMBER_VACATION.Text.Trim().ToUpper();
                            obj.TicketNumber = txtticketnumber_vacation.Text.Trim().ToUpper();
                            obj.TicketAmount = Convert.ToDecimal(TXTTICKETAMOUNT_VACATION.Text.Trim());
                            obj.AgentName = ddlagentname.Text.Trim().ToUpper();
                            obj.TicketBookedbyWhome = Common.username;
                            obj.Datetime = DateTime.Now;
                            obj.Regid = Common.UserID;
                            obj.IsActive = true;
                            obj.Remark = TXTREMARK_VACATION.Text.Trim().ToUpper();
                            obj.VacationID = Convert.ToInt32(lblvacationid.Text.Trim());

                            obj.Dateofbooking = Convert.ToDateTime(dtpDateOfBooking.Text.Trim().ToUpper());
                            if (rbtLoan.Checked == true) { obj.Ticketstatus = rbtLoan.Text.ToUpper(); }
                            if (rbtcompanyprovided.Checked == true) { obj.Ticketstatus = rbtcompanyprovided.Text.ToUpper(); }
                            if (rbtself.Checked == true) { obj.Ticketstatus = rbtself.Text.ToUpper(); }

                            try
                            {

                                DateTime _Departure_From = DateTime.Now;
                                DateTime _ArrivalTo = DateTime.Now;
                                _Departure_From = obj.DepartureFrom;
                                _ArrivalTo = obj.ArrivalTo;
                                AddTicketDocumentDetails1(obj.EmpId, Convert.ToInt32(lblvacationid.Text.Trim()));
                                bal.Insert_TicketVACATION("Insert_TicketVACATION", obj);
                                balm.UpdateFinalTicketconfirm("UpdateFinalTicketconfirm", Convert.ToInt32(lblvacationid.Text.Trim()), _Departure_From, _ArrivalTo, TXTREMARK_VACATION.Text.Trim());
                                if (rbtVacation.Checked == true)
                                {
                                    balm.UpdateEmployeeTicketConfirmed("UpdateEmployeeTicketConfirmed", Convert.ToInt32(lblvacationid.Text.Trim()));
                                }

                                if (rbtcancallation.Checked == true)
                                {
                                    balm.UpdateEmployeeTicketConfirmed("UpdateCancellationEmployeeTicketConfirmed", Convert.ToInt32(lblvacationid.Text.Trim()));
                                }

                            }
                            catch (Exception exp)
                            {
                                MessageBox.Show(exp.Message);
                            }
                        }
                    }
                    MessageBox.Show("Data Update Successfully...");
                    string _type = string.Empty;
                    _type = "CANCELATION";
                    string _factoryname = string.Empty;
                    if (_fcyid == 1) { _factoryname = "EURO"; }
                    else { _factoryname = "UGF"; }
                    SendingMail(fileName, extension, _emp.ToString(), _empname, _type, _factoryname);

                    PNLTICKETHISTRY.Visible = false;

                }




                if (rbtVacation.Checked == true)
                {
                    string extension = System.IO.Path.GetExtension(txtpath.Text.ToUpper());
                    string fileName = System.IO.Path.GetFileNameWithoutExtension(txtpath.Text.ToUpper());
                    obj.Isattachment = "NO";
                    if (txtpath.Text != "") { obj.Isattachment = "YES"; }
                    obj.Filename = fileName;
                    obj.Extension = extension;
                    string _empname = string.Empty;
                    Int32 _fcyid = 0;
                    if (GVVACATIONAPPROVEDONLY.SelectedRows.Count > 0)
                    {
                        for (int k = 0; k < GVVACATIONAPPROVEDONLY.SelectedRows.Count; k++)
                        {

                            int selectedIndex = GVVACATIONAPPROVEDONLY.SelectedRows[k].Index;

                            lblvacationid.Text = GVVACATIONAPPROVEDONLY["ID", selectedIndex].Value.ToString();

                            obj.EmpId = Convert.ToInt32(GVVACATIONAPPROVEDONLY["EMP ID", selectedIndex].Value.ToString());
                            _empname = Common.GetEmployeeNamebyEmpID(obj.EmpId);
                            _emp = obj.EmpId;

                            _fcyid = Convert.ToInt32(GVVACATIONAPPROVEDONLY["fcyid", selectedIndex].Value.ToString());

                            if (rbtoneway.Checked == true)
                            {
                                obj.TicketBookingType = rbtoneway.Text.ToUpper();
                                obj.DepartureFrom = Convert.ToDateTime(txtdeparturefrom_VACATION.Text.Trim().ToUpper());
                                obj.ArrivalTo = Convert.ToDateTime(txtarrivalto_vacation.Text.Trim().ToUpper());

                                obj.DepartureNameFrom = (txtdeparturenamefrom_VACATION.Text.Trim().ToUpper());
                                obj.ArrivalNameto = (txtarrivalnameto_vacation.Text.Trim().ToUpper());



                            }
                            if (rbtroundtrip.Checked == true)
                            {
                                obj.TicketBookingType = rbtroundtrip.Text.ToUpper();
                                obj.DepartureFrom = Convert.ToDateTime(txtdeparturefrom_VACATION.Text.Trim().ToUpper());
                                obj.ArrivalTo = Convert.ToDateTime(txtarrivalto_vacation.Text.Trim().ToUpper());
                                obj.DepartureTo = Convert.ToDateTime(TXTDEPARTUREFROM_VAC.Text.Trim().ToUpper());
                                obj.ArrivalFrom = Convert.ToDateTime(txtarrivalto_VAC.Text.Trim().ToUpper());

                                obj.DepartureNameFrom = (txtdeparturenamefrom_VACATION.Text.Trim().ToUpper());
                                obj.ArrivalNameto = (txtarrivalnameto_vacation.Text.Trim().ToUpper());
                                obj.DepartureNameto = (TXTDEPARTUREnameFROM_VAC.Text.Trim().ToUpper());
                                obj.ArrivalNameFrom = (txtarrivalnameto_VAC.Text.Trim().ToUpper());


                            }

                            obj.FlightName = txtfligthname_vacation.Text.Trim().ToUpper();
                            obj.FlightNumber = TXTFLIGHTNUMBER_VACATION.Text.Trim().ToUpper();
                            obj.TicketNumber = txtticketnumber_vacation.Text.Trim().ToUpper();
                            obj.TicketAmount = Convert.ToDecimal(TXTTICKETAMOUNT_VACATION.Text.Trim());
                            obj.AgentName = ddlagentname.Text.Trim().ToUpper();
                            obj.TicketBookedbyWhome = Common.username;
                            obj.Datetime = DateTime.Now;
                            obj.Regid = Common.UserID;
                            obj.IsActive = true;
                            obj.Remark = TXTREMARK_VACATION.Text.Trim().ToUpper();
                            obj.VacationID = Convert.ToInt32(lblvacationid.Text.Trim());
                            obj.Dateofbooking = Convert.ToDateTime(dtpDateOfBooking.Text.Trim().ToUpper());

                            if (rbtLoan.Checked == true) { obj.Ticketstatus = rbtLoan.Text.ToUpper(); }
                            if (rbtcompanyprovided.Checked == true) { obj.Ticketstatus = rbtcompanyprovided.Text.ToUpper(); }
                            if (rbtself.Checked == true) { obj.Ticketstatus = rbtself.Text.ToUpper(); }

                            try
                            {

                                DateTime _Departure_From = DateTime.Now;
                                DateTime _ArrivalTo = DateTime.Now;
                                _Departure_From = obj.DepartureFrom;
                                _ArrivalTo = obj.ArrivalTo;
                                AddTicketDocumentDetails1(obj.EmpId, Convert.ToInt32(lblvacationid.Text.Trim()));
                                bal.Insert_TicketVACATION("Insert_TicketVACATION", obj);
                                balm.UpdateFinalTicketconfirm("UpdateFinalTicketconfirm", Convert.ToInt32(lblvacationid.Text.Trim()), _Departure_From, _ArrivalTo, TXTREMARK_VACATION.Text.Trim());
                                if (rbtVacation.Checked == true)
                                {
                                    if (chkIspassport.Checked == true)
                                    {
                                        balm.UpdateEmployeeTicketConfirmed("UpdateEmployeeTicketConfirmed", Convert.ToInt32(lblvacationid.Text.Trim()));
                                    }
                                    else
                                    {
                                        balm.UpdateEmployeeTicketConfirmed_TobeCollectPassport("UpdateEmployeeTicketConfirmed_TobeCollectPassport", Convert.ToInt32(lblvacationid.Text.Trim()));
                                    }
                                }
                                if (rbtcancallation.Checked == true)
                                {
                                    balm.UpdateEmployeeTicketConfirmed("UpdateCancellationEmployeeTicketConfirmed", Convert.ToInt32(lblvacationid.Text.Trim()));
                                }



                            }
                            catch (Exception exp)
                            {
                                MessageBox.Show(exp.Message);
                            }
                        }
                    }
                    MessageBox.Show("Data Update Successfully...");
                    string _type = string.Empty;
                    _type = "VACATION";
                    string _factoryname = string.Empty;
                    if (_fcyid == 1) { _factoryname = "EURO"; }
                    else { _factoryname = "UGF"; }
                    SendingMail(fileName, extension, _emp.ToString(), _empname, _type, _factoryname);

                    //SendingMail(fileName, extension, _emp.ToString(), _empname, _type);
                    CLEAR();

                    PNLTICKETHISTRY.Visible = false;

                }

                if (rbthistry.Checked == true)
                {
                    string extension = System.IO.Path.GetExtension(txtpath.Text.ToUpper());
                    string fileName = System.IO.Path.GetFileNameWithoutExtension(txtpath.Text.ToUpper());
                    obj.Isattachment = "NO";
                    if (txtpath.Text != "") { obj.Isattachment = "YES"; }
                    obj.Filename = fileName;
                    obj.Extension = extension;
                    string _empname = string.Empty;
                    if (GVVACATIONAPPROVEDONLY.SelectedRows.Count > 0)
                    {
                        for (int k = 0; k < GVVACATIONAPPROVEDONLY.SelectedRows.Count; k++)
                        {

                            int selectedIndex = GVVACATIONAPPROVEDONLY.SelectedRows[k].Index;

                            lblvacationid.Text = GVVACATIONAPPROVEDONLY["VACATION ID", selectedIndex].Value.ToString();

                            obj.EmpId = Convert.ToInt32(GVVACATIONAPPROVEDONLY["empid", selectedIndex].Value.ToString());
                            _empname = Common.GetEmployeeNamebyEmpID(obj.EmpId);
                            _emp = obj.EmpId;


                            if (rbtoneway.Checked == true)
                            {
                                obj.TicketBookingType = rbtoneway.Text.ToUpper();
                                obj.DepartureFrom = Convert.ToDateTime(txtdeparturefrom_VACATION.Text.Trim().ToUpper());
                                obj.ArrivalTo = Convert.ToDateTime(txtarrivalto_vacation.Text.Trim().ToUpper());

                                obj.DepartureNameFrom = (txtdeparturenamefrom_VACATION.Text.Trim().ToUpper());
                                obj.ArrivalNameto = (txtarrivalnameto_vacation.Text.Trim().ToUpper());



                            }
                            if (rbtroundtrip.Checked == true)
                            {
                                obj.TicketBookingType = rbtroundtrip.Text.ToUpper();
                                obj.DepartureFrom = Convert.ToDateTime(txtdeparturefrom_VACATION.Text.Trim().ToUpper());
                                obj.ArrivalTo = Convert.ToDateTime(txtarrivalto_vacation.Text.Trim().ToUpper());
                                obj.DepartureTo = Convert.ToDateTime(TXTDEPARTUREFROM_VAC.Text.Trim().ToUpper());
                                obj.ArrivalFrom = Convert.ToDateTime(txtarrivalto_VAC.Text.Trim().ToUpper());

                                obj.DepartureNameFrom = (txtdeparturenamefrom_VACATION.Text.Trim().ToUpper());
                                obj.ArrivalNameto = (txtarrivalnameto_vacation.Text.Trim().ToUpper());
                                obj.DepartureNameto = (TXTDEPARTUREnameFROM_VAC.Text.Trim().ToUpper());
                                obj.ArrivalNameFrom = (txtarrivalnameto_VAC.Text.Trim().ToUpper());


                            }

                            obj.FlightName = txtfligthname_vacation.Text.Trim().ToUpper();
                            obj.FlightNumber = TXTFLIGHTNUMBER_VACATION.Text.Trim().ToUpper();
                            obj.TicketNumber = txtticketnumber_vacation.Text.Trim().ToUpper();
                            obj.TicketAmount = Convert.ToDecimal(TXTTICKETAMOUNT_VACATION.Text.Trim());
                            obj.AgentName = ddlagentname.Text.Trim().ToUpper();
                            obj.TicketBookedbyWhome = Common.username;
                            obj.Datetime = DateTime.Now;
                            obj.Regid = Common.UserID;
                            obj.IsActive = true;
                            obj.Remark = TXTREMARK_VACATION.Text.Trim().ToUpper();
                            obj.VacationID = Convert.ToInt32(lblvacationid.Text.Trim());
                            obj.Dateofbooking = Convert.ToDateTime(dtpDateOfBooking.Text.Trim().ToUpper());

                            if (rbtLoan.Checked == true) { obj.Ticketstatus = rbtLoan.Text.ToUpper(); }
                            if (rbtcompanyprovided.Checked == true) { obj.Ticketstatus = rbtcompanyprovided.Text.ToUpper(); }
                            if (rbtself.Checked == true) { obj.Ticketstatus = rbtself.Text.ToUpper(); }

                            try
                            {

                                DateTime _Departure_From = DateTime.Now;
                                DateTime _ArrivalTo = DateTime.Now;
                                _Departure_From = obj.DepartureFrom;
                                _ArrivalTo = obj.ArrivalTo;
                                AddTicketDocumentDetails1(obj.EmpId, Convert.ToInt32(lblvacationid.Text.Trim()));
                                bal.Insert_TicketVACATION("Insert_TicketVACATION", obj);


                            }
                            catch (Exception exp)
                            {
                                MessageBox.Show(exp.Message);
                            }
                        }
                    }
                    MessageBox.Show("Data Update Successfully...");
                    CLEAR();
                    rbthistry.Checked = false;
                    PNLTICKETHISTRY.Visible = false;
                    if (rbthistry.Checked == false)
                    {
                        pnlhistry.Visible = false;
                    }
                    else if (rbthistry.Checked == true)
                    {
                        pnlhistry.Visible = true;
                    }

                }
                GVVACATIONAPPROVEDONLY.DataSource = null;
                geticketbookingdetails();
            }
        }

        private void rbtoneway_CheckedChanged(object sender, EventArgs e)
        {
            pnlround.Visible = true;
            if (rbtoneway.Checked == true) { pnlround.Visible = false; }
        }

        private void rbtroundtrip_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtroundtrip.Checked == true) { pnlround.Visible = true; }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.CheckFileExists = true;
            openFileDialog.AddExtension = true;
            openFileDialog.Multiselect = true;
            //openFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
            //openFileDialog.Filter = "Images (*.BMP;*.JPG;*.JPEG;)|*.BMP;*.JPG;*.JPEG;*.PNG;|PDF files (*.pdf)|*.pdf | All files (*.*)|*.*";
            openFileDialog.Filter = "Images (*.BMP;*.JPG;*.JPEG;)|*.BMP;*.JPG;*.JPEG;*.PNG;|PDF files (*.pdf)|*.pdf | All files (*.*)|*.*";


            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                foreach (string fileName in openFileDialog.FileNames)
                {
                    pdfFiles.Add(fileName);
                    txtpath.Text = fileName.ToUpper();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PNLTICKETHISTRY.Visible = false;
            // SendingMail();
        }

        private void rbtcancallation_CheckedChanged(object sender, EventArgs e)
        {
            GVVACATIONAPPROVEDONLY.DataSource = null;
            geticketbookingdetails();

        }

        private void rbtVacation_CheckedChanged(object sender, EventArgs e)
        {
            GVVACATIONAPPROVEDONLY.DataSource = null;
            geticketbookingdetails();
        }

        private void txtdeparturefrom_VACATION_ValueChanged(object sender, EventArgs e)
        {
            txtarrivalto_vacation.Text = txtdeparturefrom_VACATION.Text;
        }

        private void txtarrivalto_vacation_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtarrivalto_VAC_ValueChanged(object sender, EventArgs e)
        {
            TXTDEPARTUREFROM_VAC.Text = txtarrivalto_VAC.Text;
        }

        private void TXTDEPARTUREFROM_VAC_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtdeparturenamefrom_VACATION_TextChanged(object sender, EventArgs e)
        {
            TXTDEPARTUREnameFROM_VAC.Text = txtdeparturenamefrom_VACATION.Text;
        }

        private void txtarrivalnameto_vacation_TextChanged(object sender, EventArgs e)
        {
            txtarrivalnameto_VAC.Text = txtarrivalnameto_vacation.Text;
        }

        private void txtdeparturenamefrom_VACATION_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtdeparturenamefrom_VACATION_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtarrivalnameto_vacation_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtarrivalnameto_vacation_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);

        }

        private void txtarrivalnameto_VAC_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtarrivalnameto_VAC_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void TXTDEPARTUREnameFROM_VAC_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);

        }

        private void TXTDEPARTUREnameFROM_VAC_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtfligthname_vacation_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);

        }

        private void txtfligthname_vacation_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void TXTFLIGHTNUMBER_VACATION_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void TXTFLIGHTNUMBER_VACATION_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtticketnumber_vacation_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtticketnumber_vacation_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void TXTTICKETAMOUNT_VACATION_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void TXTTICKETAMOUNT_VACATION_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void ddlagentname_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void ddlagentname_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);

        }

        private void TXTREMARK_VACATION_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void TXTREMARK_VACATION_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void btnsaveticketvacation_MouseHover(object sender, EventArgs e)
        {

        }

        private void button2_MouseHover(object sender, EventArgs e)
        {

        }

        private void PNLVCREVISEDFORM_Paint(object sender, PaintEventArgs e)
        {

        }

        private void GVSEARCHEMP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtSearchVacation_TextChanged(object sender, EventArgs e)
        {

            DataTable dtvacationlist1 = new DataTable();
            DataTable dtvacationlist = new DataTable();
            //dtvacationlist = bal.GetVacationFullDetailsbyEmpID
        }

        private void rbtLoan_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void _txthistry_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (rbthistry.Checked == true)
                {
                    HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                    DataTable dt = new DataTable();
                    GVVACATIONAPPROVEDONLY.DataSource = dt;
                    dt = bal.GetVacationFullDetailsbyEmpID1("GETVACATIONDETAILSBYID1", Convert.ToInt32(_txthistry.Text.Trim()));

                    GVVACATIONAPPROVEDONLY.DataSource = dt;
                    Common.gridcolor2(GVVACATIONAPPROVEDONLY);

                }
            }
        }

        private void rbthistry_CheckedChanged(object sender, EventArgs e)
        {
            if (rbthistry.Checked == false)
            {
                pnlhistry.Visible = false;
            }
            else if (rbthistry.Checked == true)
            {
                pnlhistry.Visible = true;
                _txthistry.Focus();
                GVVACATIONAPPROVEDONLY.DataSource = null;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (rbtNewArrival.Checked == true) { applicantclear(); }
            else
            {
                CLEAR();
            }
        }
    }
}
