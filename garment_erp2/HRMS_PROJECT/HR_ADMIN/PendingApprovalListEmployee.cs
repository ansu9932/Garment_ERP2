using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.HR_ADMIN
{
    public partial class PendingApprovalListEmployee : Form
    {
        public string _LeaveType = string.Empty;
        public string _FactoryName = String.Empty;

        public PendingApprovalListEmployee()
        {
            InitializeComponent();
        }

        private void PendingApprovalListEmployee_Load(object sender, EventArgs e)
        {
            LBLFCYNAME.Text = _FactoryName.ToUpper();
            LBLLEAVETYPE.Text = _LeaveType.ToUpper();

            //Absconder
            if (LBLLEAVETYPE.Text.ToUpper() == "Absconder")
            {
                gvPendingApprovalList.Columns.Clear();
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvPendingApprovalList.DataSource = dt;
                dt = balemp.GeteMPLOYEESTATUSListbyUnaprovedandfcyid("GetCancellationListbyUnaprovedAndFactoryname", LBLLEAVETYPE.Text.Trim(), LBLFCYNAME.Text.Trim());
                gvPendingApprovalList.DataSource = dt;
                Common.gridcolor2(gvPendingApprovalList);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvPendingApprovalList.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnClickMe";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;


            }

            if (LBLLEAVETYPE.Text.ToUpper() == "CANCALATION")
            {
                gvPendingApprovalList.Columns.Clear();
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvPendingApprovalList.DataSource = dt;
                dt = balemp.GeteMPLOYEESTATUSListbyUnaprovedandfcyid("GetCancellationListbyUnaprovedAndFactoryname", LBLLEAVETYPE.Text.Trim(), LBLFCYNAME.Text.Trim());
                gvPendingApprovalList.DataSource = dt;
                Common.gridcolor2(gvPendingApprovalList);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvPendingApprovalList.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnClickMe";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;


            }
            if (LBLLEAVETYPE.Text.ToUpper() == "VACATION")
            {
                gvPendingApprovalList.Columns.Clear();
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvPendingApprovalList.DataSource = dt;
                dt = balemp.GeteMPLOYEESTATUSListbyUnaprovedandfcyid("GetVacationListbyUnaprovedListbyFactoryAndLeaveType", LBLLEAVETYPE.Text.Trim(), LBLFCYNAME.Text.Trim());
                gvPendingApprovalList.DataSource = dt;
                Common.gridcolor2(gvPendingApprovalList);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvPendingApprovalList.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnClickMe";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

            }
            if (LBLLEAVETYPE.Text.ToUpper() == "OFFICIAL LEAVE")
            {
                gvPendingApprovalList.Columns.Clear();
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvPendingApprovalList.DataSource = dt;
                dt = balemp.GeteMPLOYEESTATUSListbyUnaprovedandfcyid("GetVacationListbyUnaprovedListbyFactoryAndLeaveType", LBLLEAVETYPE.Text.Trim(), LBLFCYNAME.Text.Trim());
                gvPendingApprovalList.DataSource = dt;
                Common.gridcolor2(gvPendingApprovalList);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvPendingApprovalList.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnClickMe";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

            }
            if (LBLLEAVETYPE.Text.ToUpper() == "VISA RENEWAL")
            {

                gvPendingApprovalList.Columns.Clear();
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvPendingApprovalList.DataSource = dt;
                dt = balemp.GeteMPLOYEESTATUSListbyUnaprovedandfcyid("GeteMPLOYEESTATUSListbyUnaprovedandfcyid", LBLLEAVETYPE.Text.Trim(), LBLFCYNAME.Text.Trim());
                gvPendingApprovalList.DataSource = dt;
                Common.gridcolor2(gvPendingApprovalList);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvPendingApprovalList.Columns.Add(btn);
                btn.HeaderText = "Click Me";
                btn.Text = "Click Me";
                btn.Name = "btnClickMe";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;
            }

            this.WindowState = FormWindowState.Maximized;
            gvPendingApprovalList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.HR_ADMIN.PENDINGAPPROVALLIST a = new PENDINGAPPROVALLIST();
            this.Close();
            a.Show();
            
        }

        private void gvPendingApprovalList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvPendingApprovalList.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {
                HRMS_PROJECT.HR_ADMIN.OnApprovalStage a1 = new OnApprovalStage();
                a1._LeaveType = LBLLEAVETYPE.Text.Trim().ToUpper();
                a1._FactoryName = LBLFCYNAME.Text.Trim().ToUpper();
                a1._empname = gvPendingApprovalList["EMPNAME", e.RowIndex].Value.ToString();
                if (_LeaveType.ToUpper() == "CANCALATION")
                {
                    a1._id = gvPendingApprovalList["ID", e.RowIndex].Value.ToString();
                    a1._vacationid = gvPendingApprovalList["ID", e.RowIndex].Value.ToString();
                
                }
                if (_LeaveType.ToUpper() == "VISA RENEWAL")
                {
                    a1._id = gvPendingApprovalList["ID", e.RowIndex].Value.ToString();
                    a1._vacationid = gvPendingApprovalList["ID", e.RowIndex].Value.ToString();

                }
                if (_LeaveType.ToUpper() == "VACATION")
                {
                    a1._id = gvPendingApprovalList["ID", e.RowIndex].Value.ToString();
                    a1._vacationid = gvPendingApprovalList["ID", e.RowIndex].Value.ToString();
                
                }
                if (_LeaveType.ToUpper() == "Absconder")
                {
                    a1._id = gvPendingApprovalList["ID", e.RowIndex].Value.ToString();
                    a1._vacationid = gvPendingApprovalList["ID", e.RowIndex].Value.ToString();

                }

                if (_LeaveType.ToUpper() == "OFFICIAL LEAVE")
                {
                    a1._id = gvPendingApprovalList["ID", e.RowIndex].Value.ToString();
                    a1._vacationid = gvPendingApprovalList["ID", e.RowIndex].Value.ToString();

                }
                
                a1._empid = gvPendingApprovalList["empid", e.RowIndex].Value.ToString();
                a1.Show();
                this.Close();
                
            }
        }

        private void gvPendingApprovalList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
