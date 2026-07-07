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
    public partial class EmployeeList : Form
    {
        public EmployeeList()
        {
            InitializeComponent();
        }

        private void txtflightname_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtempname_TextChanged(object sender, EventArgs e)
        {
            gvEmpList.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
            dt = bal.GetEmployeeListbyname("GetEmployeeListbyname", txtempname.Text.Trim().ToUpper(),Common.factoryid);
            gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);

            DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

            gvEmpList.Columns.Add(btn2);
            btn2.HeaderText = "View";
            btn2.Text = "View";
            btn2.Name = "btnView";
            btn2.Width = 90;
            btn2.UseColumnTextForButtonValue = true;

        }

        private void EmployeeList_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }

        private void gvEmpList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvEmpList.Columns["btnView"].Index && e.RowIndex >= 0)
            {
                Employee.EMPLOYEEvIEW v = new EMPLOYEEvIEW();
                v._empid = Convert.ToInt32(gvEmpList["empid", e.RowIndex].Value.ToString());
                v.Show();
                this.Close();


            }
        }
    }
}
