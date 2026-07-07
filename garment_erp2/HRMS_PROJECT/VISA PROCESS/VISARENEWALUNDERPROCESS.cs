using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.VISA_PROCESS
{
    public partial class VISARENEWALUNDERPROCESS : Form
    {
        public string _type = string.Empty;
        public VISARENEWALUNDERPROCESS()
        {
            InitializeComponent();
        }

        private void VISARENEWALUNDERPROCESS_Load(object sender, EventArgs e)
        {
            BIND_GRID();
            this.WindowState = FormWindowState.Maximized;
        }

        private void BIND_GRID()
        {
            if (_type == "READY TO VISA STAMPING Confirmation")
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = bal.READYTOVISARENEWALPROCESS("ReadyToMakePaymentForVisaStamping");
                gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);

            }
            else
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = bal.READYTOVISARENEWALPROCESS("VISARENEWALUNDERPROCESS");
                gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);
            }
        }

        private void btnvisarenewalproces_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();

            if (_type == "READY TO VISA STAMPING Confirmation")
            {
                foreach (DataGridViewRow dr in gvVacationRequestList.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {
                        string _TYPE = string.Empty;
                        string _IsMedicalDon = string.Empty;
                        string _IsemirateIDCardTyping = string.Empty;
                        string _medicaldate = string.Empty;
                        string _receptno = string.Empty;
                        string _documentsubmittoimmigration = string.Empty;


                        objemp.Type = "VISA Stamping Proceed";
                        objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);


                        objemp.Empid = Convert.ToInt32(dr.Cells["EMPID"].Value); ;
                        Int32 _vid = 0;
                        _vid = objemp.ID;
                        _documentsubmittoimmigration = "NO";
                        _IsMedicalDon = "NO";
                        _IsemirateIDCardTyping = "NO";
                        if (chkmedicalneedtodo.Checked == true)
                        {
                            _IsMedicalDon = "YES";
                        }
                        if (chkemirateidcardtype.Checked == true)
                        {
                            _IsemirateIDCardTyping = "YES";

                        }

                        if (CHKDOCUMENTSUBMITTOIMMIGRATION.Checked == true)
                        {
                            _documentsubmittoimmigration = "YES";
                        }
                        _medicaldate = Convert.ToString(Convert.ToDateTime(dtpmedicaldate.Text.Trim()).ToString("dd/MMM/yyyy"));
                        _receptno = txtreceiptno.Text.Trim().ToUpper();
                        try
                        {

                            bal.UpdateVisaRenewalDocumentation("UpdateVisaStampingDocumentation", Convert.ToInt32(_vid), _IsMedicalDon, _IsemirateIDCardTyping, _medicaldate, _receptno, _documentsubmittoimmigration);

                            BIND_GRID();
                            MessageBox.Show("Data Enter Successfully...!");
                            //txtreceiptno.Text = "";
                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                        }
                    }
                }

            }
            else
            {


                foreach (DataGridViewRow dr in gvVacationRequestList.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {
                        string _TYPE = string.Empty;
                        string _IsMedicalDon = string.Empty;
                        string _IsemirateIDCardTyping = string.Empty;
                        string _medicaldate = string.Empty;
                        string _receptno = string.Empty;
                        string _documentsubmittoimmigration = string.Empty;


                        objemp.Type = "VISA RENEWAL UNDER PROCESS";
                        objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);


                        objemp.Empid = Convert.ToInt32(dr.Cells["EMP ID"].Value); ;
                        Int32 _vid = 0;
                        _vid = objemp.ID;
                        _documentsubmittoimmigration = "NO";
                        _IsMedicalDon = "NO";
                        _IsemirateIDCardTyping = "NO";
                        if (chkmedicalneedtodo.Checked == true)
                        {
                            _IsMedicalDon = "YES";
                        }
                        if (chkemirateidcardtype.Checked == true)
                        {
                            _IsemirateIDCardTyping = "YES";

                        }

                        if (CHKDOCUMENTSUBMITTOIMMIGRATION.Checked == true)
                        {
                            _documentsubmittoimmigration = "YES";
                        }
                        _medicaldate = Convert.ToString(Convert.ToDateTime(dtpmedicaldate.Text.Trim()).ToString("dd/MMM/yyyy"));
                        _receptno = txtreceiptno.Text.Trim().ToUpper();
                        try
                        {

                            bal.UpdateVisaRenewalDocumentation("UpdateVisaRenewalDocumentation", Convert.ToInt32(_vid), _IsMedicalDon, _IsemirateIDCardTyping, _medicaldate, _receptno, _documentsubmittoimmigration);

                            BIND_GRID();
                            MessageBox.Show("Data Enter Successfully...!");
                            //txtreceiptno.Text = "";
                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                        }
                    }
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        DataTable dtmain = new DataTable();
        private void button1_Click(object sender, EventArgs e)
        {
            // print 
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
            dtmain = new DataTable();
            DataTable dt = new DataTable();
            foreach (DataGridViewRow dr in gvVacationRequestList.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {

                    dt = bal.GetEmployeeVisaRenewalListPrint("GetEmployeeVisaRenewalListPrint_cHEQUEONLY", Convert.ToInt32(dr.Cells["ID"].Value));
                    //dtmain.Merge(dt);
                    rptViewer r = new rptViewer();
                    r.View_Report_HR("VISA PROCESS - Copy", "rpt", dt, "L");
                    //r.View_Report_HR("demoimage", "rpt", dt, "P");
                    r.Show();
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // print 
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
            dtmain = new DataTable(); DataTable dt = new DataTable();

            foreach (DataGridViewRow dr in gvVacationRequestList.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    dt = bal.GetEmployeeVisaRenewalListPrint("GetEmployeeVisaRenewalListPrint_CASH", Convert.ToInt32(dr.Cells["ID"].Value));
                    dtmain.Merge(dt);

                }

            }
            rptViewer r = new rptViewer();
            r.View_Report_HR("VISA PROCESS - Copy - Copy", "rpt", dtmain, "L");
            //r.View_Report_HR("demoimage", "rpt", dt, "P");
            r.Show();
        }
    }
}
