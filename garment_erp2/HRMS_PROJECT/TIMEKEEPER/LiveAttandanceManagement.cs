using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.TIMEKEEPER
{
    public partial class LiveAttandanceManagement : Form
    {
        public LiveAttandanceManagement()
        {
            InitializeComponent();
        }

        private void LiveAttandanceManagement_Load(object sender, EventArgs e)
        {
            timer2.Interval = 1000;//5 minutes
            timer2.Start();
            timer2.Tick += timer2_Tick;
            this.WindowState = FormWindowState.Maximized;

            lblMsg.Text = "ATTANDANCE MACHINE RECORDS...AS ON :: " + DateTime.Now.ToString();
            gvEmployeeAccomodation.DataSource = null;
            TestingTableLiveAttandanceManagement();
            this.WindowState = FormWindowState.Maximized;
            gvEmployeeAccomodation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvEmployeeAccomodation.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }
        public void TestingTableLiveAttandanceManagement()
        {
            lblMsg.Text = "ATTANDANCE MACHINE RECORDS...AS ON :: " + DateTime.Now.ToString();

            HR_BAL_ADD_EMPLOYEE bal = new global::HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvEmployeeAccomodation.DataSource = dt;
            dt = bal.TestingTableLiveAttandanceManagementbYfCYID("TestingTableLiveAttandanceManagementbYfCYID",Common.factoryid);
            if(dt.Rows.Count > 0)
            {
                gvEmployeeAccomodation.DataSource = dt;
                Common.gridcolor2(gvEmployeeAccomodation);

            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            TestingTableLiveAttandanceManagement();
        }

        private void gvEmployeeAccomodation_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender,e);
        }
    }
}
