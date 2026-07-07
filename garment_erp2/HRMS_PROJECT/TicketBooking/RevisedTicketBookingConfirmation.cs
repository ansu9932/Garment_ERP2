using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.TicketBooking
{
    public partial class RevisedTicketBookingConfirmation : Form
    {
        string _ticketpath = string.Empty;
        List<string> pdfFiles = new List<string>();
        public Int32 _vid = 0;
        public Int32 _empid = 0;
        public RevisedTicketBookingConfirmation()
        {
            InitializeComponent();
        }
        public void retriveimage_db1(Int32 _empid)
        {
            pbemp.Image = null;
            MemoryStream stream = new MemoryStream();
            stream = Common.GetEmployeeImage(_empid);
            if (Convert.ToInt32(stream.Length) > 0)
            {
                pbemp.Image = Image.FromStream(stream);
            }
        }

        private void RevisedTicketBookingConfirmation_Load(object sender, EventArgs e)
        {
            lblSelectedUser.Text = "YOU HAVE SELECTED 1 USER ONLY..!";
            lblvacationid.Text = _vid.ToString();
            TXTEMPID.Text = _empid.ToString();


            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()), Common.factoryid);
            if (dt.Rows.Count > 0)
            {
                TXTEMPID.Text = dt.Rows[0]["EmpID"].ToString().ToUpper();
                txtempname.Text = dt.Rows[0]["EmpName"].ToString().ToUpper();
                txtfcyname.Text = dt.Rows[0]["factoryname"].ToString().ToUpper();
                txtdesignation.Text = dt.Rows[0]["DesignationName"].ToString().ToUpper();
                //txtcityname.Text = dt.Rows[0]["cityname"].ToString().ToUpper();
                TXTOPERATION.Text = dt.Rows[0]["operationname"].ToString().ToUpper();
                TXTCOUNTRY.Text = dt.Rows[0]["countryname"].ToString().ToUpper();
                TXTGENDER.Text = dt.Rows[0]["GENDER"].ToString().ToUpper();
                //txtlname.Text = dt.Rows[0]["lastname"].ToString().ToUpper();
                txtsaifzoneid.Text = dt.Rows[0]["saifzoneid"].ToString().ToUpper();
                TXTDOJ.Text = dt.Rows[0]["DOJ"].ToString().ToUpper();
                TXTDEPT.Text = dt.Rows[0]["Categoryname"].ToString().ToUpper();

                retriveimage_db1(Convert.ToInt32(TXTEMPID.Text));


            }

            DataTable dt1 = new DataTable();
            HR_BAL_ADD_EMPLOYEE bal1 = new HR_BAL_ADD_EMPLOYEE();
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

            this.WindowState = FormWindowState.Maximized;

        }
        private void SendingMail_REVISEDTCKET(string filename, string extension, string _VAL)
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

                string _path = Application.StartupPath + "\\TicketEmployeeList\\" + _ticketpath.ToString() + "\\" + _gETFILENAME;


                //string _path = Application.StartupPath + "\\TicketEmployeeList\\" + _VAL.ToString();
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
                if (txtfcyname.Text.Trim().ToUpper() == "EURO")
                {
                    msg.To.Add("custompro@fashionsforever.ae,hq@fashionsforever.ae,timekeep@fashionsforever.ae,mktg@eurotrs.ae");
                }
                else
                {
                    msg.To.Add("custompro@fashionsforever.ae,hq@fashionsforever.ae,mktg@eurotrs.ae,ugffab@eurotrs.ae,ugfprdn@eurotrs.ae,universal.garment.factory@gmail.com");
                }

                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = " PLEASE FIND ATTACHED  Revised/Return (TICKET)  CONFIRMATION FOR " + txtfcyname.Text.Trim() + "  EMPID : " + TXTEMPID.Text.Trim().ToString() + " EMP NAME : " + txtempname.Text.Trim().ToUpper() + "  TICKET CONFIRMATION  ";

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
        }
        string path1 = string.Empty;
        public void AddTicketDocumentDetails1(Int32 _ApplicantID, Int32 _VacationID)
        {

            string filetype;
            string filename;

            //SqlConnection connect = new SqlConnection(@"Data Source=SOHEL-PC\SQLEXPRESS;Initial Catalog=newtemp;Persist Security Info=True;User ID=euro;Password=euro"); //SqlConnection(@"Data Source=192.168.2.21\SQLEXPRESS;Initial Catalog=te;Integrated Security=True");
           // SqlConnection connect = new SqlConnection(@"DataSource = 172.16.2.21\SQLEXPRESS; Initial Catalog = trouser; Persist Security Info = True; User ID = euro; Password = euro");
            SqlConnection connect = new SqlConnection(@"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro");
            connect.Open();

            filename = txtpath.Text.Substring(Convert.ToInt32(txtpath.Text.LastIndexOf("\\")) + 1, txtpath.Text.Length - (Convert.ToInt32(txtpath.Text.LastIndexOf("\\")) + 1));
            filetype = txtpath.Text.Substring(Convert.ToInt32(txtpath.Text.LastIndexOf(".")) + 1, txtpath.Text.Length - (Convert.ToInt32(txtpath.Text.LastIndexOf(".")) + 1));

            //Validate user upload only specific bytes - un comment below lines if you need to validate only PDF files

            byte[] FileBytes = null;
            if (filetype.ToUpper() != "PDF")
            {

                //MessageBox.Show("Upload Only PDF Files");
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
                //return;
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

            SqlCommand sqlcmd = new SqlCommand("insert into HRemployeevacationDocumentation(fname,fcontent,vacationid,datetime,isactive,username) values (@FN, @FB,@vacationid,@datetime,@isactive,@USERNAME)", connect);
            sqlcmd.Parameters.AddWithValue("@FN", filename);
            sqlcmd.Parameters.AddWithValue("@FB", FileBytes);
            sqlcmd.Parameters.AddWithValue("@vacationid", _VacationID);
            sqlcmd.Parameters.AddWithValue("@datetime", DateTime.Now);
            sqlcmd.Parameters.AddWithValue("@isactive", true);
            sqlcmd.Parameters.AddWithValue("@USERNAME", Common.username);

            sqlcmd.ExecuteNonQuery();
            connect.Close();




            string installedPath = string.Empty;

            if (System.IO.File.Exists(txtpath.Text))
            {
                //Check validation of Not Null for PurchaseId, Supplier Id, SupplierName, Bill No 
                Random R = new Random();
                R.Next();
                Int32 _VAL = R.Next() + 1;
                _VAL = _VAL + Convert.ToInt32(lblvacationid.Text.Trim());

                _ticketpath = Convert.ToString(Common.InsertBuyerCode("Revised_TICKETBOOKING"));  // Convert.ToInt32(lblvacationid.Text.Trim());

                if (!System.IO.Directory.Exists(Application.StartupPath + "\\TicketEmployeeList\\" + _ticketpath.ToString()))
                {
                    System.IO.Directory.CreateDirectory(Application.StartupPath + "\\TicketEmployeeList\\" + _ticketpath.ToString());
                }

                //Save file as Image_Path = fname;
                //System.IO.Directory.CreateDirectory(Application.StartupPath + "\\FABRICINVOICE\\" + txtuploadinginvoice.Text.ToString().Trim() + "\\" + ddlInvNo.Text.ToString().Trim());
                string path = Application.StartupPath + "\\TicketEmployeeList\\" + _ticketpath.ToString();
                installedPath = path;
                path1 = installedPath;
                string myFilePath = path;
                string FileName = string.Empty;
                string extension = System.IO.Path.ChangeExtension(path, ".pdf");
                string fileName = System.IO.Path.GetFileName(path);

            }

            //Save pdf files in installedPath ??

            foreach (string sourceFileName in pdfFiles)
            {
                string destinationFileName = System.IO.Path.Combine(installedPath, System.IO.Path.GetFileName(sourceFileName));
                System.IO.File.Copy(sourceFileName, destinationFileName);
            }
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
            //REVISED TICKET 

            if (Validation_EMPLOYEETicketBookingProcess().Equals(true))
            {

                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
                HR_BAL_ADD_EMPLOYEE balm = new HR_BAL_ADD_EMPLOYEE();
                HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
                string extension = System.IO.Path.GetExtension(txtpath.Text.ToUpper());
                string fileName = System.IO.Path.GetFileNameWithoutExtension(txtpath.Text.ToUpper());
                obj.Isattachment = "NO";
                if (txtpath.Text != "") { obj.Isattachment = "YES"; }
                obj.Filename = fileName;
                obj.Extension = extension;

                lblvacationid.Text = Convert.ToString(_vid);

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

                obj.EmpId = Convert.ToInt32(TXTEMPID.Text.Trim());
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



                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }

                MessageBox.Show("Data Update Successfully...");

                SendingMail_REVISEDTCKET(fileName, extension, path1);
                CLEAR();


            }
        }
        private void PNLTICKETHISTRY_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtdesignation_TextChanged(object sender, EventArgs e)
        {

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

        private void rbtLoan_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.CheckFileExists = true;
            openFileDialog.AddExtension = true;
            openFileDialog.Multiselect = true;
            //openFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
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

        private void BTNBACK_Click(object sender, EventArgs e)
        {
            TicketBooking.REVISEDTICKETBOOKINGFORM a = new REVISEDTICKETBOOKINGFORM();
            a.Show();
            this.Close();
        }

        private void txtdeparturenamefrom_VACATION_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtdeparturenamefrom_VACATION_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtarrivalnameto_vacation_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtarrivalnameto_vacation_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtarrivalnameto_VAC_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtarrivalnameto_VAC_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void TXTDEPARTUREnameFROM_VAC_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void TXTDEPARTUREnameFROM_VAC_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void txtfligthname_vacation_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void TXTFLIGHTNUMBER_VACATION_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void TXTFLIGHTNUMBER_VACATION_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);

        }

        private void txtfligthname_vacation_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);

        }

        private void txtticketnumber_vacation_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void txtticketnumber_vacation_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void TXTTICKETAMOUNT_VACATION_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void TXTTICKETAMOUNT_VACATION_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void ddlagentname_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void ddlagentname_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }

        private void TXTREMARK_VACATION_Leave(object sender, EventArgs e)
        {
            Common.LostColor(sender, e);
        }

        private void TXTREMARK_VACATION_Enter(object sender, EventArgs e)
        {
            Common.GetColor(sender, e);
        }


    }
}
