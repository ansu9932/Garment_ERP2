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

namespace garment_erp2.HRMS_PROJECT.ApplicantRecuritment
{
    public partial class ApplicantTicketBooking : Form
    {
        List<string> pdfFiles = new List<string>();

        public ApplicantTicketBooking()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Insert_TicketProfil
            //HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            //HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();

            //obj.TempEmpid = Convert.ToInt32(lblApplicantID.Text.Trim());
            //obj.TicketNumber = txtticketNumber.Text.Trim().ToUpper();
            //obj.TicketBookingDate = Convert.ToDateTime(dtpArrivalDt.Text.Trim());
            //obj.TicketBookedbyWhome = Common.username;
            //obj.Datetime = DateTime.Now;
            //obj.Regid = Common.UserID;
            //obj.IsActive = true;
            //obj.FlightName = txtFlightName.Text.Trim().ToUpper();
            //obj.FlightNumber = txtflightnumber.Text.Trim().ToUpper();
            //obj.Remark = TXTREMARK.Text.Trim().ToUpper();
            //try
            //{
            //    bal.Insert_TicketProfil("Insert_TicketProfil", obj);
            //    bal.UpdateTicketDetailsbytempempid("UpdateTicketDetailsbytempempid", Convert.ToInt32(lblApplicantID.Text.Trim()), Convert.ToDateTime(dtpArrivalDt.Text.Trim()), Common.Username1, lblApplicantChargeType.Text.Trim().ToUpper());
            //    BIND_ArrivalApplicantOnly();
            //}
            //catch (Exception exp)
            //{
            //    MessageBox.Show(exp.Message);
            //}
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BAL_ADD_EMPLOYEE balm = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();

            obj.TempEmpid = Convert.ToInt32(lblApplicantID.Text.Trim());

            obj.TicketBookingType = "Applicant Ticket Booking";
            obj.DepartureFrom = Convert.ToDateTime(dtpDeparture.Text.Trim().ToUpper());
            obj.ArrivalTo = Convert.ToDateTime(dtpArrival.Text.Trim().ToUpper());



            obj.FlightName = txtflight_Applicant.Text.Trim().ToUpper();
            obj.FlightNumber = txtflightnumber_Applicant.Text.Trim().ToUpper();
            obj.TicketNumber = txtticketNumber.Text.Trim().ToUpper();
            obj.TicketAmount = Convert.ToDecimal(txtticketAmount_Applicant.Text.Trim());
            obj.AgentName = ddlagent_applicant.Text.Trim().ToUpper();
            obj.TicketBookedbyWhome = Common.username;
            obj.Datetime = DateTime.Now;
            obj.Regid = Common.UserID;
            obj.IsActive = true;
            obj.Remark = txtremark_applicant.Text.Trim().ToUpper();

            string extension = System.IO.Path.GetExtension(txtpath_applicant.Text.ToUpper());
            string fileName = System.IO.Path.GetFileNameWithoutExtension(txtpath_applicant.Text.ToUpper());
            obj.Isattachment = "NO";
            if (txtpath_applicant.Text != "") { obj.Isattachment = "YES"; }
            obj.Filename = fileName;
            obj.Extension = extension;

            try
            {

                DateTime _Departure_From = DateTime.Now;
                DateTime _ArrivalTo = DateTime.Now;
                _Departure_From = obj.DepartureFrom;
                _ArrivalTo = obj.ArrivalTo;
                AddTicketDocumentDetails();
                bal.Insert_TicketProfil("Insert_TicketProfil", obj);
                bal.UpdateTicketDetailsbytempempid("UpdateTicketDetailsbytempempid", Convert.ToInt32(lblApplicantID.Text.Trim()), Convert.ToDateTime(dtpArrival.Text.Trim()), Common.Username1, lblApplicantChargeType.Text.Trim().ToUpper());

                BIND_ArrivalApplicantOnly();
                SendingMail1(fileName, extension);
                PNLARRIVAL.Visible = false;
                applicantclear();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void applicantclear()
        {
            txtflight_Applicant.Text = "";
            txtdeparture.Text = "";
            txtarrival.Text = "";
            txtflightnumber_Applicant.Text = "";
            txtticketAmount_Applicant.Text = "";
            txtticketNumber.Text = "";
            txtremark_applicant.Text = "";
            ddlagent_applicant.Text = "";
            txtpath_applicant.Text = "";
        }
        public void BIND_ArrivalApplicantOnly()
        {
            gvVsaAtt.Columns.Clear();

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getempRecurpmentDetails("getVisaApplicatinDetails_IMMIGRATIONDONEoNLY");
            gvVsaAtt.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvVsaAtt.DataSource = dt; Common.gridcolor2(gvVsaAtt);
            }

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvVsaAtt.Columns.Add(btn);
            btn.HeaderText = "Arrival Process";
            btn.Text = "Update";
            btn.Name = "btnUpdate";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;
        }

        private void ApplicantTicketBooking_Load(object sender, EventArgs e)
        {
            BIND_ArrivalApplicantOnly();
            GetVacationListApprovedOnly();
            FlightName();
            FligthNumber();
            AgentName();
            TicektNumber();

        }
        public void FligthNumber()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getflightname = (from x in context.HRApplicantTicketProfiles
                                 where x.flightnumber != null
                                 select new
                                 {
                                     x.flightnumber
                                 }).Distinct().ToList();

            if (getflightname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getflightname.Count(); i++)
                {

                    loc1.Insert(i, getflightname[i].flightnumber.ToString());
                    txtflightnumber_Applicant.AutoCompleteCustomSource = loc1;
                    TXTFLIGHTNUMBER_VACATION.AutoCompleteCustomSource = loc1;
                }


            }
            else { txtflightnumber_Applicant.AutoCompleteCustomSource.Clear(); TXTFLIGHTNUMBER_VACATION.AutoCompleteCustomSource.Clear(); }

        }
        public void TicektNumber()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getflightname = (from x in context.HRApplicantTicketProfiles
                                 where x.TicketNumber != null
                                 select new
                                 {
                                     x.TicketNumber
                                 }).Distinct().ToList();

            if (getflightname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getflightname.Count(); i++)
                {

                    loc1.Insert(i, getflightname[i].TicketNumber.ToString());
                    txtticketNumber.AutoCompleteCustomSource = loc1;
                    txtticketnumber_vacation.AutoCompleteCustomSource = loc1;
                }


            }
            else { txtticketnumber_vacation.AutoCompleteCustomSource.Clear(); txtticketNumber.AutoCompleteCustomSource.Clear(); }

        }

        public void AgentName()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getflightname = (from x in context.HRApplicantTicketProfiles
                                 where x.agentname != null
                                 select new
                                 {
                                     x.agentname
                                 }).Distinct().ToList();

            if (getflightname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getflightname.Count(); i++)
                {

                    loc1.Insert(i, getflightname[i].agentname.ToString());
                    ddlagent_applicant.AutoCompleteCustomSource = loc1;
                    ddlagentname.AutoCompleteCustomSource = loc1;
                }


            }
            else { ddlagentname.AutoCompleteCustomSource.Clear(); ddlagent_applicant.AutoCompleteCustomSource.Clear(); }

        }
        public void FlightName()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getflightname = (from x in context.HRApplicantTicketProfiles
                                 where x.flightname != null
                                 select new
                                 {
                                     x.flightname
                                 }).Distinct().ToList();

            if (getflightname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getflightname.Count(); i++)
                {

                    loc1.Insert(i, getflightname[i].flightname.ToString());
                    txtfligthname_vacation.AutoCompleteCustomSource = loc1;
                    txtflight_Applicant.AutoCompleteCustomSource = loc1;
                }


            }
            else { txtfligthname_vacation.AutoCompleteCustomSource.Clear(); txtflight_Applicant.AutoCompleteCustomSource.Clear(); }

        }

        private void GetVacationListApprovedOnly()
        {
            GVVACATIONAPPROVEDONLY.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); GVVACATIONAPPROVEDONLY.DataSource = dt;
            dt = balemp.GetVacationListbybyAPPROVEDONLY("GetVacationListbyAprovedList");
            GVVACATIONAPPROVEDONLY.DataSource = dt;
            Common.gridcolor2(GVVACATIONAPPROVEDONLY);

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            GVVACATIONAPPROVEDONLY.Columns.Add(btn);
            btn.HeaderText = "Click Me";
            btn.Text = "Click Me";
            btn.Name = "btnClickMe";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;

        }

        private void gvVsaAtt_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            lblApplicantID.Text = "-";
            lblvisaexpiredate.Text = "-";
            LBLNATIONALITY.Text = "-";
            lblapplicantApxDate.Text = "-";
            lblApplicantChargeType.Text = "-";

            HR_BAL_ADD_MASTER BAL = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();

            if (e.ColumnIndex == gvVsaAtt.Columns["btnUpdate"].Index && e.RowIndex >= 0)
            {
                PNLARRIVAL.Visible = true;
                lblApplicantID.Text = Convert.ToString(gvVsaAtt["id", e.RowIndex].Value.ToString());
                lblvisaexpiredate.Text = Convert.ToString(gvVsaAtt["VISAEXPIREDATE", e.RowIndex].Value.ToString());
                LBLNATIONALITY.Text = Convert.ToString(gvVsaAtt["countryname", e.RowIndex].Value.ToString());
                lblApplicantChargeType.Text = Convert.ToString(gvVsaAtt["ApplicantTicketStatus", e.RowIndex].Value.ToString());
                lblapplicantApxDate.Text = Convert.ToString(gvVsaAtt["ApplicantArrivalApproxDate", e.RowIndex].Value.ToString());
                lblapplicantname.Text = Convert.ToString(gvVsaAtt["EmpName", e.RowIndex].Value.ToString());

            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            PNLARRIVAL.Visible = false;
        }

        private void GVVACATIONAPPROVEDONLY_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            pictureBox1.Image = null;

            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            if (e.ColumnIndex == GVVACATIONAPPROVEDONLY.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {
                lblvacationid.Text = GVVACATIONAPPROVEDONLY["ID", e.RowIndex].Value.ToString();
                TXTEMPID_VACATION.Text = GVVACATIONAPPROVEDONLY["EMP ID", e.RowIndex].Value.ToString();
                DataTable empbasic = new DataTable();
                empbasic = bal.GetEmployeeListbyEmpID("GetEmployeeDetailsbyEmpID", Convert.ToInt32(TXTEMPID_VACATION.Text), Common.factoryid);
                if (empbasic.Rows.Count > 0)
                {
                    TXTEMPNAME_VACATION.Text = empbasic.Rows[0]["empname"].ToString().ToUpper();
                    TXTDEPT_VACATION.Text = empbasic.Rows[0]["categoryname"].ToString().ToUpper();
                    TXTDESIGNATION_VACATION.Text = empbasic.Rows[0]["designationname"].ToString().ToUpper();
                    TXTVISAEXPIREDATE_VACATION.Text = empbasic.Rows[0]["VISAEXPIREDATE"].ToString().ToUpper();
                    TXTPASSPORTEXPIREDATE_VACATION.Text = empbasic.Rows[0]["PASSPORTEXPIREDATE"].ToString().ToUpper();

                    TXTEMPNAME_VACATION.ReadOnly = true;
                    TXTDEPT_VACATION.ReadOnly = true;
                    TXTDESIGNATION_VACATION.ReadOnly = true;
                    TXTVISAEXPIREDATE_VACATION.ReadOnly = true;
                    TXTPASSPORTEXPIREDATE_VACATION.ReadOnly = true;
                    TXTEMPID_VACATION.ReadOnly = true;

                    gvvacationbrieflist.DataSource = null;
                    DataTable vacationdetails = new DataTable();
                    if (rbtvacation.Checked == true)
                    {
                        vacationdetails = bal.GetEmployeeListbyEmpID("GetEmployeeVacationDetailsbyid", Convert.ToInt32(TXTEMPID_VACATION.Text), Common.factoryid);
                        gvvacationbrieflist.DataSource = vacationdetails;
                        Common.gridcolor2(gvvacationbrieflist);
                    }
                    if (rbtcancallation.Checked == true)
                    {
                        vacationdetails = bal.GetEmployeeListbyEmpID("GetEmployeeCANCELATIONDetailsbyid", Convert.ToInt32(TXTEMPID_VACATION.Text), Common.factoryid);
                        gvvacationbrieflist.DataSource = vacationdetails;
                        Common.gridcolor2(gvvacationbrieflist);
                    }

                }
                PNLTICKETHISTRY.Visible = true;
                MemoryStream stream = new MemoryStream();
                pictureBox1.Image = null;
                stream = Common.GetEmployeeImage(Convert.ToInt32(TXTEMPID_VACATION.Text.Trim()));
                if (Convert.ToInt64(stream.Length.ToString()) > 0)
                {
                    pictureBox1.Image = Image.FromStream(stream);
                }
            }

        }
        string path = string.Empty;
        string fname = string.Empty;

        private System.Drawing.Image ImageCrop(System.Drawing.Image imgPhoto, int Width, int Height, int dWidth, int dHeight, int bWidth)
        {

            int sourceWidth = imgPhoto.Width;
            int sourceHeight = imgPhoto.Height;
            int destWidth = dWidth;
            int destHeight = dHeight;
            int borderWidth = bWidth;
            int sourceX = 0;
            int sourceY = 0;
            int destX = 0;
            int destY = 0;

            //If there is a border then center image and resize bitmap to add in 
            if (borderWidth != 0)
            {
                destX = borderWidth / 2;
                destY = borderWidth / 2;
                destHeight = destHeight + borderWidth;
                destWidth = destWidth + borderWidth;
            }
            //Draw the bitmap canvas - this is the final size of the created image 
            System.Drawing.Bitmap bmPhoto = new Bitmap(destWidth, destHeight, PixelFormat.Format24bppRgb);
            bmPhoto.SetResolution(imgPhoto.HorizontalResolution, imgPhoto.VerticalResolution);
            //set the resize filter 
            Graphics grPhoto = Graphics.FromImage(bmPhoto);
            grPhoto.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            //do the resizing from imgPhoto as source, then the destination size and position, then cropping rect 
            grPhoto.DrawImage(imgPhoto,
            new Rectangle(destX, destY, dWidth, dHeight),
            new Rectangle(sourceX, sourceY, sourceWidth, sourceHeight),
            GraphicsUnit.Pixel);
            //done with resize, release resources 
            grPhoto.Dispose();
            //return resized image to caller 
            return bmPhoto;
        }
        private void PNLTICKETHISTRY_Paint(object sender, PaintEventArgs e)
        {

        }
        public void AddTicketDocumentDetails()
        {
            string installedPath = string.Empty;

            if (System.IO.File.Exists(txtpath_applicant.Text))
            {
                string lblap = lblApplicantID.Text.ToString().Trim() + DateTime.Now.Millisecond.ToString();
                //Check validation of Not Null for PurchaseId, Supplier Id, SupplierName, Bill No 
                //System.IO.Directory.Delete(Application.StartupPath + "\\ApplicantTicketEmployeeList\\" + lblApplicantID.Text.ToString().Trim(), true);
                if (!System.IO.Directory.Exists(Application.StartupPath + "\\ApplicantTicketEmployeeList\\" + lblap.Trim()))
                {
                    System.IO.Directory.CreateDirectory(Application.StartupPath + "\\ApplicantTicketEmployeeList\\" + lblap.Trim());
                }
                //Save file as Image_Path = fname;
                //System.IO.Directory.CreateDirectory(Application.StartupPath + "\\FABRICINVOICE\\" + txtuploadinginvoice.Text.ToString().Trim() + "\\" + ddlInvNo.Text.ToString().Trim());
                string path = Application.StartupPath + "\\ApplicantTicketEmployeeList\\" + lblap.Trim();
                installedPath = path;
                string myFilePath = path;
                string FileName = string.Empty;
                string extension = System.IO.Path.ChangeExtension(path, ".pdf");
                string fileName = System.IO.Path.GetFileName(path);



            }

            //Save pdf files in installedPath ??

            //foreach (string sourceFileName in pdfFiles)
            //{
            //    string destinationFileName = System.IO.Path.Combine(installedPath, System.IO.Path.GetFileName(sourceFileName));
            //    System.IO.File.Copy(sourceFileName, destinationFileName);
            //}
        }

        public void AddTicketDocumentDetails1()
        {
            string installedPath = string.Empty;

            if (System.IO.File.Exists(txtpath.Text))
            {
                //Check validation of Not Null for PurchaseId, Supplier Id, SupplierName, Bill No 

                if (!System.IO.Directory.Exists(Application.StartupPath + "\\TicketEmployeeList\\" + lblvacationid.Text.ToString().Trim()))
                {
                    System.IO.Directory.CreateDirectory(Application.StartupPath + "\\TicketEmployeeList\\" + lblvacationid.Text.ToString().Trim());
                }

                //Save file as Image_Path = fname;
                //System.IO.Directory.CreateDirectory(Application.StartupPath + "\\FABRICINVOICE\\" + txtuploadinginvoice.Text.ToString().Trim() + "\\" + ddlInvNo.Text.ToString().Trim());
                string path = Application.StartupPath + "\\TicketEmployeeList\\" + lblvacationid.Text.ToString().Trim();
                installedPath = path;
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

        private void btnsaveticketvacation_Click(object sender, EventArgs e)
        {
            //
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BAL_ADD_EMPLOYEE balm = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();

            if (rbtSingle.Checked == true)
            {
                
                obj.EmpId = Convert.ToInt32(TXTEMPID_VACATION.Text.Trim());
                if (rbtoneway.Checked == true)
                {
                    obj.TicketBookingType = rbtoneway.Text.ToUpper();
                    obj.DepartureFrom = Convert.ToDateTime(txtdeparturefrom_VACATION.Text.Trim().ToUpper());
                    obj.ArrivalTo = Convert.ToDateTime(txtarrivalto_VAC.Text.Trim().ToUpper());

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

                string extension = System.IO.Path.GetExtension(txtpath.Text.ToUpper());
                string fileName = System.IO.Path.GetFileNameWithoutExtension(txtpath.Text.ToUpper());
                obj.Isattachment = "NO";
                if (txtpath.Text != "") { obj.Isattachment = "YES"; }
                obj.Filename = fileName;
                obj.Extension = extension;

                if (rbtLoan.Checked == true) { obj.Ticketstatus = rbtLoan.Text.ToUpper(); }
                if (rbtcompanyprovided.Checked == true) { obj.Ticketstatus = rbtcompanyprovided.Text.ToUpper(); }
                if (rbtself.Checked == true) { obj.Ticketstatus = rbtself.Text.ToUpper(); }

                try
                {

                    DateTime _Departure_From = DateTime.Now;
                    DateTime _ArrivalTo = DateTime.Now;
                    _Departure_From = obj.DepartureFrom;
                    _ArrivalTo = obj.ArrivalTo;
                    AddTicketDocumentDetails1();
                    bal.Insert_TicketVACATION("Insert_TicketVACATION", obj);
                    balm.UpdateFinalTicketconfirm("UpdateFinalTicketconfirm", Convert.ToInt32(lblvacationid.Text.Trim()), _Departure_From, _ArrivalTo, txtremark_applicant.Text.Trim());
                    if (rbtvacation.Checked == true)
                    {
                        balm.UpdateEmployeeTicketConfirmed("UpdateEmployeeTicketConfirmed", Convert.ToInt32(lblvacationid.Text.Trim()));
                    }

                    if (rbtcancallation.Checked == true)
                    {
                        balm.UpdateEmployeeTicketConfirmed("UpdateCancellationEmployeeTicketConfirmed", Convert.ToInt32(lblvacationid.Text.Trim()));
                    }

                    MessageBox.Show("Data Update Successfully...");
                    SendingMail(fileName, extension);
                    CLEAR();

                    PNLTICKETHISTRY.Visible = false;
                    //GetVacationListApprovedOnly();

                    if (rbtvacation.Checked == true)
                    {
                        GetVacationListApprovedOnly();
                    }
                    else if (rbtcancallation.Checked == true)
                    {
                        GetCancellationListApprovedOnly();
                    }


                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
            else if (rbtMultiple.Checked == true)
            {
                //GVVACATIONAPPROVEDONLY
                if (GVVACATIONAPPROVEDONLY.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < GVVACATIONAPPROVEDONLY.SelectedRows.Count; k++)
                    {

                        int selectedIndex = GVVACATIONAPPROVEDONLY.SelectedRows[k].Index;

                        lblvacationid.Text = GVVACATIONAPPROVEDONLY["ID", selectedIndex].Value.ToString();
                        TXTEMPID_VACATION.Text = GVVACATIONAPPROVEDONLY["EMP ID", selectedIndex].Value.ToString();

                        
                        obj.EmpId = Convert.ToInt32(TXTEMPID_VACATION.Text.Trim());
                        if (rbtoneway.Checked == true)
                        {
                            obj.TicketBookingType = rbtoneway.Text.ToUpper();
                            obj.DepartureFrom = Convert.ToDateTime(txtdeparturefrom_VACATION.Text.Trim().ToUpper());
                            obj.ArrivalTo = Convert.ToDateTime(txtarrivalto_VAC.Text.Trim().ToUpper());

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

                        string extension = System.IO.Path.GetExtension(txtpath.Text.ToUpper());
                        string fileName = System.IO.Path.GetFileNameWithoutExtension(txtpath.Text.ToUpper());
                        obj.Isattachment = "NO";
                        if (txtpath.Text != "") { obj.Isattachment = "YES"; }
                        obj.Filename = fileName;
                        obj.Extension = extension;

                        if (rbtLoan.Checked == true) { obj.Ticketstatus = rbtLoan.Text.ToUpper(); }
                        if (rbtcompanyprovided.Checked == true) { obj.Ticketstatus = rbtcompanyprovided.Text.ToUpper(); }
                        if (rbtself.Checked == true) { obj.Ticketstatus = rbtself.Text.ToUpper(); }

                        try
                        {

                            DateTime _Departure_From = DateTime.Now;
                            DateTime _ArrivalTo = DateTime.Now;
                            _Departure_From = obj.DepartureFrom;
                            _ArrivalTo = obj.ArrivalTo;
                            AddTicketDocumentDetails1();
                            bal.Insert_TicketVACATION("Insert_TicketVACATION", obj);
                            balm.UpdateFinalTicketconfirm("UpdateFinalTicketconfirm", Convert.ToInt32(lblvacationid.Text.Trim()), _Departure_From, _ArrivalTo, txtremark_applicant.Text.Trim());
                            if (rbtvacation.Checked == true)
                            {
                                balm.UpdateEmployeeTicketConfirmed("UpdateEmployeeTicketConfirmed", Convert.ToInt32(lblvacationid.Text.Trim()));
                            }

                            if (rbtcancallation.Checked == true)
                            {
                                balm.UpdateEmployeeTicketConfirmed("UpdateCancellationEmployeeTicketConfirmed", Convert.ToInt32(lblvacationid.Text.Trim()));
                            }

                            MessageBox.Show("Data Update Successfully...");
                            SendingMail(fileName, extension);
                            

                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                        }
                    }
                }

            }
            CLEAR();

            PNLTICKETHISTRY.Visible = false;
            //GetVacationListApprovedOnly();

            if (rbtvacation.Checked == true)
            {
                GetVacationListApprovedOnly();
            }
            else if (rbtcancallation.Checked == true)
            {
                GetCancellationListApprovedOnly();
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

        private void button1_Click(object sender, EventArgs e)
        {
            PNLTICKETHISTRY.Visible = false;
            // SendingMail();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.CheckFileExists = true;
            openFileDialog.AddExtension = true;
            openFileDialog.Multiselect = true;
            openFileDialog.Filter = "PDF files (*.pdf)|*.pdf";

            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                foreach (string fileName in openFileDialog.FileNames)
                {
                    pdfFiles.Add(fileName);
                    txtpath.Text = fileName.ToUpper();
                }
            }
        }


        private void butsync_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void SendingMail(string filename, string extension)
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
                msg.To.Add("custompro@fashionsforever.ae,hq@fashionsforever.ae,timekeep@fashionsforever.ae,mktg@eurotrs.ae,logistics@eurotrs.ae,pro@eurotrs.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = " EMPID : " + TXTEMPID_VACATION.Text + "  NAME : " + TXTEMPNAME_VACATION.Text.ToUpper() + " TICKET CONFIRMATION";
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

        private void SendingMail1(string filename, string extension)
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
                string _path = Application.StartupPath + "\\ApplicantTicketEmployeeList\\" + lblApplicantID.Text.ToString().Trim() + "\\" + _gETFILENAME;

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
                msg.To.Add("custompro@fashionsforever.ae,hq@fashionsforever.ae,timekeep@fashionsforever.ae,mktg@eurotrs.ae,logistics@eurotrs.ae,pro@eurotrs.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = " Applicant ID : " + lblApplicantID.Text + "  NAME : " + lblapplicantname.Text.ToUpper() + "  TICKET CONFIRMATION";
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

        private void button2_Click_1(object sender, EventArgs e)
        {


        }

        private void rbtvacation_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtvacation.Checked == true)
            {
                GetVacationListApprovedOnly();
            }
            else if (rbtcancallation.Checked == true)
            {
                GetCancellationListApprovedOnly();
            }
        }

        private void GetCancellationListApprovedOnly()
        {
            GVVACATIONAPPROVEDONLY.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); GVVACATIONAPPROVEDONLY.DataSource = dt;
            dt = balemp.GetCancellationDon("GetCancellationDon");
            GVVACATIONAPPROVEDONLY.DataSource = dt;
            Common.gridcolor2(GVVACATIONAPPROVEDONLY);

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            GVVACATIONAPPROVEDONLY.Columns.Add(btn);
            btn.HeaderText = "Click Me";
            btn.Text = "Click Me";
            btn.Name = "btnClickMe";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;

        }

        private void rbtcancallation_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtvacation.Checked == true)
            {
                GetVacationListApprovedOnly();
            }
            else if (rbtcancallation.Checked == true)
            {
                GetCancellationListApprovedOnly();
            }
        }

        private void rbttermination_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtvacation.Checked == true)
            {
                GetVacationListApprovedOnly();
            }
            else if (rbtcancallation.Checked == true)
            {
                GetCancellationListApprovedOnly();
            }
        }

        private void rbtoneway_CheckedChanged(object sender, EventArgs e)
        {
            pnlround.Visible = true;
            if (rbtoneway.Checked == true) { pnlround.Visible = false; }
        }

        private void btnbrowser_applicant_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.CheckFileExists = true;
            openFileDialog.AddExtension = true;
            openFileDialog.Multiselect = true;
            openFileDialog.Filter = "PDF files (*.pdf)|*.pdf";

            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                foreach (string fileName in openFileDialog.FileNames)
                {
                    pdfFiles.Add(fileName);
                    txtpath_applicant.Text = fileName.ToUpper();
                }
            }
        }

        private void rbtroundtrip_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtroundtrip.Checked == true) { pnlround.Visible = true; }
        }

        private void txtdeparturenamefrom_VACATION_TextChanged(object sender, EventArgs e)
        {
            TXTDEPARTUREnameFROM_VAC.Text = txtdeparturenamefrom_VACATION.Text;
        }

        private void txtarrivalnameto_vacation_TextChanged(object sender, EventArgs e)
        {
            txtarrivalnameto_VAC.Text = txtarrivalnameto_vacation.Text;
        }

        private void PNLARRIVAL_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            PNLTICKETHISTRY.Visible = true;
        }

    }

}
