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
    public partial class EmployeeVacationPassWithCmp : Form
    {
        public EmployeeVacationPassWithCmp()
        {
            InitializeComponent();
        }
        private void GetVacationList()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
            dt = balemp.GetVacationListbybyAPPROVEDONLY1("GetEmployeeVacation_PassportwithCompany");
            gvVacationRequestList.DataSource = dt;
            Common.gridcolor2(gvVacationRequestList);

        }
        private DataTable GetLastWorkingDaysByID( Int32 _empid)
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); 
            dt = balemp.GetLastWorkingDaysByID("GetLastWorkingDaysByID", _empid);
            return dt;
            

        }
        private void EmployeeVacationPassWithCmp_Load(object sender, EventArgs e)
        {
            gvVacationRequestList.DataSource = null;
            GetVacationList();
            this.WindowState = FormWindowState.Maximized;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();

            foreach (DataGridViewRow dr in gvVacationRequestList.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {

                    objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);



                    objemp.Empid = Convert.ToInt32(dr.Cells["EMP ID"].Value); ;
                    Int32 _vid = 0;
                    _vid = objemp.ID;
                    DataTable dtlastworkingdays = new DataTable();
                    DateTime _lastwkdays = DateTime.Now;
                    dtlastworkingdays = GetLastWorkingDaysByID(objemp.Empid);
                    if(dtlastworkingdays.Rows.Count > 0)
                    {
                        _lastwkdays = Convert.ToDateTime(dtlastworkingdays.Rows[0][0].ToString());
                    }
                    bal.UpdatePassportDetailsHandovertoEmployee1("UpdatePassportDetailsHandovertoEmployee1", Convert.ToInt32(objemp.Empid), Convert.ToInt32(_vid), txtonhandpassportdaycomment.Text.Trim().ToUpper(), Convert.ToString(Convert.ToDateTime(dateTimePicker1.Text).ToString("dd/MMM/yyyy")),_lastwkdays);


                }

            }
            MessageBox.Show("Data Enter Successfully...!");

            gvVacationRequestList.DataSource = null;

            GetVacationList();
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
