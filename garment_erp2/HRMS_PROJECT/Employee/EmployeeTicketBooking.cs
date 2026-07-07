using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Employee
{
    public partial class EmployeeTicketBooking : Form
    {
        public EmployeeTicketBooking()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Insert_TicketProfil
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();

            obj.EmpId = Convert.ToInt32(lblApplicantID.Text.Trim());
            obj.TicketNumber = txtTicketNumber.Text.Trim().ToUpper();
            obj.TicketBookingDate = Convert.ToDateTime(dtpArrivalDt.Text.Trim());
            obj.TicketBookedbyWhome = Common.username;
            obj.Datetime = DateTime.Now;
            obj.Regid = Common.UserID;
            obj.IsActive = true;
            obj.FlightName = txtFlightName.Text.Trim().ToUpper();
            obj.FlightNumber = txtflightnumber.Text.Trim().ToUpper();
            obj.Remark = TXTREMARK.Text.Trim().ToUpper();
            try
            {
                bal.Insert_TicketProfil_EMP("Insert_TicketProfil_emp", obj);
                bal.UpdateTicketDetailsbyempid("UpdateTicketDetailsbyempid", Convert.ToInt32(lblApplicantID.Text.Trim()));
                BIND_VACATIONApplicantOnly();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void BIND_VACATIONApplicantOnly()
        {
           HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getempRecurpmentDetails("EMPLOYEEVACATIONApplicantOnly");
            gvVsaAtt.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvVsaAtt.DataSource = dt; Common.gridcolor2(gvVsaAtt);
            }

        }

        private void EmployeeTicketBooking_Load(object sender, EventArgs e)
        {
            BIND_VACATIONApplicantOnly();
        }
    }
}
