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
    public partial class PENDINGAPPROVALLIST : Form
    {
        public PENDINGAPPROVALLIST()
        {
            InitializeComponent();
        }

        private void PENDINGAPPROVALLIST_Load(object sender, EventArgs e)
        {
            GetPendingApprovalList();
            this.CenterToScreen();

        }

        private void GetPendingApprovalList()
        {
            gvPendingApprovalList.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetPendingApprovalList("GetPendingApprovalList");
            gvPendingApprovalList.DataSource = dt;
            Common.gridcolor2(gvPendingApprovalList);
            
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvPendingApprovalList.Columns.Add(btn);
            btn.HeaderText = "PROCEED";
            btn.Text = "Click Me";
            btn.Name = "btnClickMe";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;
            gvPendingApprovalList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvPendingApprovalList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


        }

        private void gvPendingApprovalList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvPendingApprovalList.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {
                HRMS_PROJECT.HR_ADMIN.PendingApprovalListEmployee a = new PendingApprovalListEmployee();
                a._LeaveType = gvPendingApprovalList["leavetype", e.RowIndex].Value.ToString();
                a._FactoryName = gvPendingApprovalList["factoryname", e.RowIndex].Value.ToString();
                this.Close();
                a.Show();
                //pictureBox1.Image = null;
                //if (rbtvacation.Checked == true)
                //{
                //    string _lEAVETYPE = string.Empty;
                //    _lEAVETYPE = gvVacationRequestList["leavetype", e.RowIndex].Value.ToString();
                //    LBLLEAVETYPE.Text = _lEAVETYPE.ToUpper();
                //    if (_lEAVETYPE.ToUpper() != "VACATION")
                //    {
                //    }
                //}
            }
        }

        private void gvPendingApprovalList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
