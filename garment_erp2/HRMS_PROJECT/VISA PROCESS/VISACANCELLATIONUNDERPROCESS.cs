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
    public partial class VISACANCELLATIONUNDERPROCESS : Form
    {
        public VISACANCELLATIONUNDERPROCESS()
        {
            InitializeComponent();
        }

        private void gvVacationRequestList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void VISACANCELLATIONUNDERPROCESS_Load(object sender, EventArgs e)
        {
            BIND_GRID();
            this.WindowState = FormWindowState.Maximized;
        }

        private void BIND_GRID()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
            dt = bal.READYTOVISARENEWALPROCESS("VISACANCELLATIONUNDERPROCESS");
            gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);
        }

        private void btnAwaitingToGoExit_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();

            foreach (DataGridViewRow dr in gvVacationRequestList.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    string _receptno = string.Empty;
                    string _documentsubmittoimmigration = string.Empty;
                    string _CancellationDate = string.Empty;


                    objemp.Type = "VISA CANCELLATION UNDER PROCESS";
                    objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);


                    objemp.Empid = Convert.ToInt32(dr.Cells["EMP ID"].Value); ;
                    Int32 _vid = 0;
                    _vid = objemp.ID;
                    _documentsubmittoimmigration = "NO";

                    if (chkcancellationpaperreceived.Checked == true)
                    {
                        _documentsubmittoimmigration = "YES";
                    }
                    _CancellationDate = Convert.ToString(Convert.ToDateTime(dtpcancelldate.Text.Trim()).ToString("dd/MMM/yyyy"));
                    _receptno = txtcancellrefno.Text.Trim().ToUpper();
                    try
                    {

                        bal.UpdateVisaCancellationDocumentation("UpdateVisaCancellationDocumentation", Convert.ToInt32(_vid), _CancellationDate, _receptno, _documentsubmittoimmigration);
                        BIND_GRID();
                        MessageBox.Show("Data Enter Successfully...!");

                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
        }

        private void dtpcancelldate_ValueChanged(object sender, EventArgs e)
        {
           txttobeexit.Text = Convert.ToString(Convert.ToDateTime(dtpcancelldate.Text).AddDays(25));
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvVacationRequestList_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvVacationRequestList.IsCurrentCellDirty)
            {
                gvVacationRequestList.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
    }
}
