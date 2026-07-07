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
    public partial class VisaRenewalDone : Form
    {
        public string _Type = string.Empty;
        public VisaRenewalDone()
        {
            InitializeComponent();
        }
        private void GetemployeeVisaRenewalList(Int32 _EmpID)
        {
            if (_EmpID.ToString() != "")
            {


                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); GVVISAHISTRYLIST.DataSource = dt;
                dt = balemp.GetemployeeVisaRenewalList("UpdateVisaRenewalDateOnlyAndHistry", Convert.ToInt32(_EmpID));
                GVVISAHISTRYLIST.DataSource = dt;
                Common.gridcolor2(GVVISAHISTRYLIST);
            }
        }
        private void btnRenwalVisaClosed_Click(object sender, EventArgs e)
        {
            if (_Type == "STAMPING DONE")
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();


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


                        objemp.Type = "Stamping Closed";
                        objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);

                        objemp.Empid = Convert.ToInt32(dr.Cells["EMPID"].Value); ;
                        objemp.Regid = Common.UserID;
                        objemp.IsActive = true;
                        objemp.Datetime = DateTime.Now;
                        objemp.ConfirmLeaveFROM = Convert.ToDateTime(dtpvisarenewalperiodfrom.Text.Trim());
                        objemp.ConfirmTo = Convert.ToDateTime(dtprenewalvisaperiodto.Text.Trim());

                        try
                        {
                            bal.UpdateVisaStampingDateOnlyAndHistry("UpdateVisaStampingDateOnlyAndHistry", Convert.ToInt32(objemp.Empid), Convert.ToDateTime(dtprenewalvisaperiodto.Text.Trim()).ToString("dd/MMM/yyyy"));
                            bal.UpdateaPPLICANTVisaStampingcLOSED("UpdateaPPLICANTVisaStampingcLOSED", Convert.ToInt32(objemp.ID));
                            bal.Insert_VisaRenewalHistry("Insert_VisaRenewalHistry", objemp);
                            MessageBox.Show("Data Update Successfully...!");
                            GetemployeeVisaRenewalList(objemp.Empid);
                            bal = new HR_BAL_ADD_EMPLOYEE();
                            DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                            dt = bal.READYTOVISARENEWALPROCESS("VisaStampingDone");
                            gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);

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
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();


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


                        objemp.Type = "Renewal Done";
                        objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);

                        objemp.Empid = Convert.ToInt32(dr.Cells["EMP ID"].Value); ;
                        objemp.Regid = Common.UserID;
                        objemp.IsActive = true;
                        objemp.Datetime = DateTime.Now;
                        objemp.ConfirmLeaveFROM = Convert.ToDateTime(dtpvisarenewalperiodfrom.Text.Trim());
                        objemp.ConfirmTo = Convert.ToDateTime(dtprenewalvisaperiodto.Text.Trim());

                        try
                        {
                            bal.UpdateVisaRenewalUnderProcess("UpdateVisaRenewalDateOnlyAndHistry", Convert.ToInt32(objemp.ID));
                            bal.Insert_VisaRenewalHistry("Insert_VisaRenewalHistry", objemp);
                            MessageBox.Show("Data Update Successfully...!");
                            GetemployeeVisaRenewalList(objemp.Empid);
                            bal = new HR_BAL_ADD_EMPLOYEE();
                            DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                            dt = bal.READYTOVISARENEWALPROCESS("VISARenewalDone");
                            gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);

                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                        }
                    }
                }
            }
        }

        private void VisaRenewalDone_Load(object sender, EventArgs e)
        {
            if(_Type== "STAMPING DONE")
            {
                btnRenwalVisaClosed.Text = "Visa Stamping Done";

                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = bal.READYTOVISARENEWALPROCESS("VisaStampingDone");
                gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);


            }
            else
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = bal.READYTOVISARENEWALPROCESS("VISARenewalDone");
                gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);

            }

        }
    }
}
