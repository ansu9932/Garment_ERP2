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
    public partial class TransferEmployeeOrientation : Form
    {
        public TransferEmployeeOrientation()
        {
            InitializeComponent();
        }

        private void TransferEmployeeOrientation_Load(object sender, EventArgs e)
        {
            label3.Text = "TRANSFER EMPLOYEE ORIENTATION ONLY " + Common.factoryname;
            this.WindowState = FormWindowState.Maximized;
            gvEmpList.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
            dt = bal.GetEmployeeTransferProfile_ORIENTATION("GetEmployeeTransferProfile_ORIENTATION", Common.factoryid);
            if (dt.Rows.Count > 0)
            {
                gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);

                DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

                gvEmpList.Columns.Add(btn2);
                btn2.HeaderText = "New EMPID";
                btn2.Text = "New EmpID";
                btn2.Name = "btnEmpid";
                btn2.Width = 90;
                btn2.UseColumnTextForButtonValue = true;

            }

            bal = new HR_BAL_ADD_EMPLOYEE();
            dt = new DataTable(); gvEmployeeTransferDetails.DataSource = dt;
            dt = bal.GetEmployeeTransferProfile_ORIENTATION_aLLFCY("GetEmployeeTransferProfile_ORIENTATION_aLLFCY");
            if (dt.Rows.Count > 0)
            {
                gvEmployeeTransferDetails.DataSource = dt; Common.gridcolor2(gvEmployeeTransferDetails);
            }

        }

        private void gvEmpList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvEmpList.Columns["btnEmpid"].Index && e.RowIndex >= 0)
            {
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                Int32 _transfertofcyid = 0;
                _transfertofcyid = Convert.ToInt32(gvEmpList["transfertofcyid", e.RowIndex].Value.ToString());

                Int32 _empid = 0;
                _empid = Convert.ToInt32(gvEmpList["empid", e.RowIndex].Value.ToString());


                dt = balemp.GetEmployeeList1("GetEmployeeList", Convert.ToInt32(_transfertofcyid));
                Int32 _newempid = Convert.ToInt32(dt.Rows[0][0].ToString());
                balemp = new HR_BAL_ADD_EMPLOYEE();
                Int32 _id = balemp.Insert_NewEmployeeID("Insert_NewEmployeeID", _empid, 1);
                balemp.UpdateNewEmployeeID("UpdateNewEmployeeID", _id, _newempid);
                balemp.UpdateNewIDconfired("UpdateNewIDconfired", _empid, _newempid, Common.username);
                balemp.UpdateEmployeeTransferbyEmpid("UpdateEmployeeTransferbyEmpid", _empid);



                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                gvEmpList.Columns.Clear();
                dt = new DataTable(); gvEmpList.DataSource = dt;

                dt = bal.GetEmployeeTransferProfile_ORIENTATION("GetEmployeeTransferProfile_ORIENTATION", Common.factoryid);
                if (dt.Rows.Count > 0)
                {
                    gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);

                    DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

                    gvEmpList.Columns.Add(btn2);
                    btn2.HeaderText = "New EMPID";
                    btn2.Text = "New EmpID";
                    btn2.Name = "btnEmpid";
                    btn2.Width = 90;
                    btn2.UseColumnTextForButtonValue = true;

                }

                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable(); gvEmployeeTransferDetails.DataSource = dt;
                dt = bal.GetEmployeeTransferProfile_ORIENTATION_aLLFCY("GetEmployeeTransferProfile_ORIENTATION_aLLFCY");
                if (dt.Rows.Count > 0)
                {
                    gvEmployeeTransferDetails.DataSource = dt; Common.gridcolor2(gvEmployeeTransferDetails);
                }

                MessageBox.Show(_newempid + " New ID Generated");
            }


        }
    }
}
