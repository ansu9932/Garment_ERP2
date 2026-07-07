using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Master
{
    public partial class CreateEmployeeTimeSchedule : Form
    {
        public CreateEmployeeTimeSchedule()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvPayemnt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void CreateEmployeeTimeSchedule_Load(object sender, EventArgs e)
        {

        }

        private void CreateEmployeeTimeSchedule_Load_1(object sender, EventArgs e)
        {
            bind_timeschedule();
        }

        private void bind_timeschedule()
        {
            //gettimeschedule
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetDataListOnly("gettimeschedule");
            if (dt.Rows.Count > 0)
            {
                ddlscheduletype.DataSource = dt;
                ddlscheduletype.DisplayMember = "categoryname";
                ddlscheduletype.ValueMember = "timecategoryid";
            }
        }
        private void bind_timeschedulelist()
        {
            //gettimeschedule
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetDataListOnly("gettimeschedulelist");
            if (dt.Rows.Count > 0)
            {
                GvScheduler.DataSource = dt; Common.gridcolor2(GvScheduler);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Insert_TimeScheduler
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal=new HR_BAL_ADD_MASTER ();

            obj.Entrydatetime = DateTime.Now;
            obj.Startinghours = NUMBERUPDOWNHOUR_STARTING.Value.ToString();
            obj.Startingminuts = NUMBERUPDOWNMINUT_STARTINTIME.Value.ToString();
            obj.Endinghours = NUMBERUPDOWNHOUR_ENDING.Value.ToString();
            obj.Endingminuts = NUMBERUPDOWNMINUT_ENDINGTIME.Value.ToString();
            obj.Regid = Common.UserID;
            obj.IsActive = true;
            obj.Timecategoryid = Convert.ToInt32(ddlscheduletype.SelectedValue.ToString());
            try
            {
                bal.Insert_TimeScheduler("Insert_TimeScheduler", obj);
                bind_timeschedule(); bind_timeschedulelist();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }
    }
}
