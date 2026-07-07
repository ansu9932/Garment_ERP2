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
    public partial class PASSPORTRECEIVED : Form
    {
        public PASSPORTRECEIVED()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PASSPORTRECEIVED_Load(object sender, EventArgs e)
        {
            gvVacationRequestList.DataSource = null;
            GetDetailsEmployeebyPassportWithCompany();

        }
        private void GetDetailsEmployeebyPassportWithCompany()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();

            dt = bal.GetCancellationDon("GetCancellationDon1");
            if (dt.Rows.Count > 0)
            {
                gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);
            }
        }

        private void btnPassportOnHandWithVacationProcess_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();

            foreach (DataGridViewRow dr in gvVacationRequestList.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {

                    objemp.Type = "PASSPORT WITH COMPANY";
                    objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);
                    //objemp.PassportIssuedId = Convert.ToInt32(dr.Cells["PID"].Value);

                    objemp.Empid = Convert.ToInt32(dr.Cells["EMP ID"].Value);
                    Int32 _vid = 0;
                    _vid = objemp.ID;

                    try
                    {

                        bal.UpdateOnhandPassportDateAndComment("UpdateOnhandPassportDateAndComment_Cancel", Convert.ToInt32(objemp.Empid), Convert.ToInt32(_vid), txtonhandpassportdaycomment.Text.Trim().ToUpper(), Convert.ToString(Convert.ToDateTime(dtpOnhandPassportDayDate.Text).ToString("dd/MMM/yyyy")), objemp.PassportIssuedId);

                        GetDetailsEmployeebyPassportWithCompany();
                        MessageBox.Show("Data Enter Successfully...!");

                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }

                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }
    }
}
