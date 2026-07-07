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
    public partial class EmployeeTransferForm : Form
    {
        public EmployeeTransferForm()
        {
            InitializeComponent();
        }

        private void EmployeeTransferForm_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            bind_FactoryList();
            _txtrequestedby.Text = Common.username;

        }
        public void bind_FactoryList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetMainCtgList("GetFactoryDetails");
            if (dt.Rows.Count > 0)
            {
                ddltransferfcyid.DataSource = dt;
                ddltransferfcyid.DisplayMember = "factoryname";
                ddltransferfcyid.ValueMember = "fcyid";
            }

        }

        private void _txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
                 dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(_txtempid.Text.Trim()), Common.factoryid);
                if (dt.Rows.Count > 0)
                {
                    gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);
                }
                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable(); gvEmployeeTransferDetails.DataSource = dt;
                dt = bal.GetEmployeeTransferProfile("GetEmployeeTransferProfile", Convert.ToInt32(_txtempid.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    gvEmployeeTransferDetails.DataSource = dt; Common.gridcolor2(gvEmpList);
                }
            }
        }

        private void btntransfer_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            bal.Insert_EmployeeTransfer("Insert_EmployeeTransfer",
                Convert.ToInt32(_txtempid.Text.Trim()), Convert.ToInt32(ddltransferfcyid.SelectedValue.ToString())
                , Common.factoryid, Common.username, 0, DateTime.Now, DateTime.Now, "OPEN", ddlemployeetransferstatus.Text.Trim().ToUpper(), "", true);

             bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvEmployeeTransferDetails.DataSource = dt;
            dt = bal.GetEmployeeTransferProfile("GetEmployeeTransferProfile", Convert.ToInt32(_txtempid.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                gvEmployeeTransferDetails.DataSource = dt; Common.gridcolor2(gvEmpList);
            }
        }
    }
}
