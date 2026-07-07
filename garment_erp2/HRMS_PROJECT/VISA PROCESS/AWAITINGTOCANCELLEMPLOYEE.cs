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
    public partial class AWAITINGTOCANCELLEMPLOYEE : Form
    {
        public AWAITINGTOCANCELLEMPLOYEE()
        {
            InitializeComponent();
        }

        private void AWAITINGTOCANCELLEMPLOYEE_Load(object sender, EventArgs e)
        {
            gvVacationRequestList.DataSource = null;

            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
            dt = balemp.READYTOVISARENEWALPROCESS("GetCancellationDon1_FinalExit1");
            //dt = balemp.GeteMPLOYEESTATUSListbyUnaproved("GetCancellationDon", "CANCALATION");
            gvVacationRequestList.DataSource = dt;
            Common.gridcolor2(gvVacationRequestList);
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
                    objemp.Empid = Convert.ToInt32(dr.Cells["EMP ID"].Value);
                    Int32 _vid = 0;
                    _vid = objemp.ID;

                    try
                    {
                        bal.UpdateEmployeeFinalExit("UpdateEmployeeFinalExit", Convert.ToInt32(_vid), Convert.ToString(Convert.ToDateTime(dateTimePicker1.Text.Trim()).ToString("dd/MMM/yyyy")), objemp.Empid);
                        MessageBox.Show("SELECTED EMPLOYEE CANCELLATION UPDATE Successfully...!");
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }

            gvVacationRequestList.DataSource = null;

            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
            dt = balemp.READYTOVISARENEWALPROCESS("GetCancellationDon1_FinalExit");
            //dt = balemp.GeteMPLOYEESTATUSListbyUnaproved("GetCancellationDon", "CANCALATION");
            gvVacationRequestList.DataSource = dt;
            Common.gridcolor2(gvVacationRequestList);

            gvVacationRequestList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

        }

        private void gvVacationRequestList_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvVacationRequestList.IsCurrentCellDirty)
            {
                gvVacationRequestList.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvVacationRequestList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
