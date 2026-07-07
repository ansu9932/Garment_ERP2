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
    public partial class EmployeeVacationListForm : Form
    {
        public EmployeeVacationListForm()
        {
            InitializeComponent();
        }

        private void btnAddVacation_Click(object sender, EventArgs e)
        {
        }

        private void gvVacationRequestList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvEmpList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void EmployeeVacationListForm_Load(object sender, EventArgs e)
        {
            gvEmpList.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
            dt = bal.GetEmployeeList("GetVacationList");
            if (dt.Rows.Count > 0)
            {
                gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvEmpList.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnClickMe";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

            }
            gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            this.WindowState = FormWindowState.Maximized;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void gvEmpList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvEmpList.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {
                txtempid.Text = gvEmpList["empid", e.RowIndex].Value.ToString();
                LBLVACATIONID.Text = gvEmpList["vacationid", e.RowIndex].Value.ToString();
                txtempid.ReadOnly = true;
                pnlvsaAttHistry.Visible = true;

            }


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
            obj.Datetime = DateTime.Now;
            obj.Empid = Convert.ToInt32(txtempid.Text.Trim());
            obj.Regid = Common.UserID;
            obj.ReturnApxDate = Convert.ToDateTime(dateTimePicker1.Text.Trim());
            obj.Dateofjoing = Convert.ToDateTime(dtpjoinningdate.Text.Trim());
            obj.VacationID = Convert.ToInt32(LBLVACATIONID.Text);
            try
            {


                bal.Insert_RejoinningafterVacation("Insert_RejoinningafterVacation", obj);
                bal.UpdateEmployeeOnWorkingFromVacation("UpdateEmployeeOnWorkingFromVacation", Convert.ToInt32(txtempid.Text.Trim()));
                bal.UpdateEmployeeOnWorkingFromVacation1("UpdateEmployeeOnWorkingFromVacation1", Convert.ToInt32(LBLVACATIONID.Text.Trim()));

                gvEmpList.Columns.Clear();
                bal= new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
                dt = bal.GetEmployeeList("GetVacationList");
                if (dt.Rows.Count > 0)
                {
                    gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    gvEmpList.Columns.Add(btn);
                    btn.HeaderText = "Click Me";
                    btn.Text = "Click Me";
                    btn.Name = "btnClickMe";
                    btn.Width = 90;
                    btn.UseColumnTextForButtonValue = true;

                } 
                
                pnlvsaAttHistry.Visible = false;
                
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
            
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            pnlvsaAttHistry.Visible = false;    

        }

        private void gvEmpList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
