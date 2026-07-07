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
    public partial class READYTOVACATION : Form
    {
        public READYTOVACATION()
        {
            InitializeComponent();
        }
        private void GetVacationList()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
            dt = balemp.GetVacationListbybyAPPROVEDONLY("GetVacationListbyTICKETCONFIRMED");
            gvVacationRequestList.DataSource = dt;
            Common.gridcolor2(gvVacationRequestList);

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();

            foreach (DataGridViewRow dr in gvVacationRequestList.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    string _TYPE = string.Empty;

                    objemp.Type = "Ready To Vacation";
                    objemp.ID = Convert.ToInt32(dr.Cells["VACATION ID"].Value);


                    string _isgurrentypaper = string.Empty;
                    _isgurrentypaper = "no";
                    if (checkBox1.Checked == true) { _isgurrentypaper = "yes"; }
                    objemp.Empid = Convert.ToInt32(dr.Cells["EMP ID"].Value); ;
                    objemp.PassportStatus = "PASSPORT WITH COMPANY";
                    objemp.Passportreleaserequestdate = Convert.ToDateTime(dtppassportrequestdate.Text.Trim());
                    objemp.Passportreleasedate = Convert.ToDateTime(dtppassportreleasedate.Text.Trim());
                    //objemp.Passportsubmitcutoffdate = Convert.ToDateTime(dtppassportcuttoffsubmiteddate.Text.Trim());
                    objemp.PassportRemark = txtComment.Text.Trim().ToUpper();
                    objemp.Gurrentypaperreceived = _isgurrentypaper;
                    objemp.Regid = Common.UserID;
                    Int32 _vid = 0;
                    _vid = objemp.ID;
                    objemp.FirstName = Convert.ToString(txtcontactno.Text.Trim());

                    try
                    {
                        bal.InsertPassportIssuedDetails("InsertPassportIssuedDetails", objemp);

                        bal.UpdateAWAITINGTOGOVACATION1("UpdateAWAITINGTOGOVACATION1", Convert.ToInt32(_vid));
                        bal.UpdateVacationidOnEmpID("UpdateVacationidOnEmpID", Convert.ToInt32(_vid));
                        bind_vacationprooflist();

                        MessageBox.Show("Data Enter Successfully...!");
                        txtComment.Text = "";
                        checkBox1.Checked = false;

                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }

               
            }
            gvVacationRequestList.DataSource = null;
            GetVacationList();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //VacationProofInsert
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            bal.VacationProofInsert("VacationProofInsert", Convert.ToInt32(txtempidref.Text.Trim()), Common.UserID);
            txtempidref.Focus(); txtempidref.SelectAll();
            bind_vacationprooflist();
        }
        private void bind_vacationprooflist()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); dataGridView1.DataSource = dt;
            dt = bal.GetVacationListProof("GetVacationListProof"); dataGridView1.DataSource = dt;


        }

        private void READYTOVACATION_Load(object sender, EventArgs e)
        {
            gvVacationRequestList.DataSource = null;
            GetVacationList();
            this.WindowState = FormWindowState.Maximized;
        }

        private void gvVacationRequestList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
