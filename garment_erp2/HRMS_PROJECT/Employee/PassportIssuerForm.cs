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

    public partial class PassportIssuerForm : Form
    {
        public string _TYPE = string.Empty;
        public PassportIssuerForm()
        {
            InitializeComponent();
        }

        private void PassportIssuerForm_Load(object sender, EventArgs e)
        {

            this.WindowState = FormWindowState.Maximized;
            GetVacationList();
            bind_grid(); bind_vacationprooflist();
        }
        private void GetVacationList()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
            dt = balemp.GetVacationListbybyAPPROVEDONLY("GetVacationListbyTICKETCONFIRMED");
            gvVacationRequestList.DataSource = dt;
            Common.gridcolor2(gvVacationRequestList);

        }
        private void GetCancellationListbyTICKETCONFIRMED()
        {
            //HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            //DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
            //dt = balemp.GetVacationListbybyAPPROVEDONLY("GetCancellationListbyTICKETCONFIRMED");
            //gvVacationRequestList.DataSource = dt;
            //Common.gridcolor2(gvVacationRequestList);

            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
            dt = balemp.GetVacationListbybyAPPROVEDONLY("GETCANCELLATIONONREADYMODE");
            gvVacationRequestList.DataSource = dt;
            Common.gridcolor2(gvVacationRequestList);

        }

        private void gvVacationRequestList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == gvVacationRequestList.Columns["btnVIEW"].Index && e.RowIndex >= 0)
            //{
            //    HRMS_PROJECT.Employee.EMPLOYEEvIEW A = new Employee.EMPLOYEEvIEW();
            //    A._empid = Convert.ToInt32(gvVacationRequestList["EMP ID", e.RowIndex].Value.ToString());
            //    A.Show();
            //}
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

                    if (rbtvacation.Checked == true)
                    {
                        objemp.Type = rbtvacation.Text.ToUpper();
                        objemp.ID = Convert.ToInt32(dr.Cells["VACATION ID"].Value);

                    }


                    if (rbtAwaitingToGoExit.Checked == true)
                    {
                        objemp.Type = rbtvacation.Text.ToUpper();
                        objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);

                    }

                    if (rbtRenewalDone.Checked == true)
                    {
                        objemp.Type = rbtvacation.Text.ToUpper();
                        objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);

                    }
                    if (rbtVisaCancellationUnderProcess.Checked == true)
                    {
                        objemp.Type = rbtvacation.Text.ToUpper();
                        objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);

                    }
                    if (rbtVisaRenewalUnderProcess.Checked == true)
                    {
                        objemp.Type = rbtvacation.Text.ToUpper();
                        objemp.ID = Convert.ToInt32(dr.Cells["VACATION ID"].Value);

                    }

                    string _isgurrentypaper = string.Empty;
                    _isgurrentypaper = "no";
                    if (checkBox1.Checked == true) { _isgurrentypaper = "yes"; }
                    objemp.Empid = Convert.ToInt32(dr.Cells["EMP ID"].Value); ;
                    objemp.PassportStatus = "PASSPORT WITH COMPANY";
                    objemp.Passportreleaserequestdate = Convert.ToDateTime(dtppassportrequestdate.Text.Trim());
                    objemp.Passportreleasedate = Convert.ToDateTime(dtppassportreleasedate.Text.Trim());
                    objemp.Passportsubmitcutoffdate = Convert.ToDateTime(dtppassportcuttoffsubmiteddate.Text.Trim());
                    objemp.PassportRemark = txtComment.Text.Trim().ToUpper();
                    objemp.Gurrentypaperreceived = _isgurrentypaper;
                    objemp.Regid = Common.UserID;
                    Int32 _vid = 0;
                    _vid = objemp.ID;
                    objemp.FirstName = Convert.ToString(txtcontactno.Text.Trim());

                    try
                    {
                        bal.InsertPassportIssuedDetails("InsertPassportIssuedDetails", objemp);
                        if (rbtvacation.Checked == true)
                        {

                            bal.UpdateAWAITINGTOGOVACATION("UpdateAWAITINGTOGOVACATION", Convert.ToInt32(_vid));
                            bal.UpdateVacationidOnEmpID("UpdateVacationidOnEmpID", Convert.ToInt32(_vid));
                            bind_vacationprooflist();
                        }
                        //if (rbtcancellation.Checked == true)
                        //{
                        //    bal.UpdateAWAITINGTOGOVACATION("UpdateReadyToCancel", Convert.ToInt32(_vid));
                        //}

                        //if (rbtvisarenewal.Checked == true)
                        //{
                        //    bal.UpdateAWAITINGTOGOVACATION("UpdateReadyToVisaRenewal", Convert.ToInt32(_vid));
                        //}
                        bind_grid();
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
        }

        private void rbtvacation_CheckedChanged(object sender, EventArgs e)
        {
            bind_grid();
        }

        private void bind_grid()
        {
            pnlVacationPassPortRelease.Visible = false;
            if (rbtvacation.Checked == true)
            {
                gvVacationRequestList.DataSource = null;
                GetVacationList();
                pnlVacationPassPortRelease.Visible = true;
            }
            //else if (rbtcancellation.Checked == true)
            //{
            //    gvVacationRequestList.DataSource = null;
            //    GetCancellationListbyTICKETCONFIRMED();

            //}
            else if (rbtpassportrenewal.Checked == true)
            {
                gvVacationRequestList.DataSource = null;

            }

            //else if (rbtvisarenewal.Checked == true)
            //{
            //    checkBox1.Visible = false;
            //    gvVacationRequestList.DataSource = null;
            //    HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            //    DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
            //    dt = balemp.GeteMPLOYEESTATUSListbyUnaproved("GeteMPLOYEESTATUSListbyAPPROVEDONLY", rbtvisarenewal.Text.Trim());
            //    gvVacationRequestList.DataSource = dt;
            //    Common.gridcolor2(gvVacationRequestList);


            //}
            else if (rbtOnvacatioin.Checked == true)
            {
                gvVacationRequestList.DataSource = null;

                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = balemp.READYTOVISARENEWALPROCESS("GetDetailsEmployeebyPassportWithEmployee");
                //dt = balemp.GeteMPLOYEESTATUSListbyUnaproved("GetCancellationDon", "CANCALATION");
                gvVacationRequestList.DataSource = dt;
                Common.gridcolor2(gvVacationRequestList);

            }

            else if (rbtAwaitingToGoExit.Checked == true)
            {
                gvVacationRequestList.DataSource = null;

                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = balemp.READYTOVISARENEWALPROCESS("GetCancellationDon1");
                //dt = balemp.GeteMPLOYEESTATUSListbyUnaproved("GetCancellationDon", "CANCALATION");
                gvVacationRequestList.DataSource = dt;
                Common.gridcolor2(gvVacationRequestList);

            }

            else if (rbtpassportwithcompany.Checked == true)
            {
                gvVacationRequestList.DataSource = null;
                GetDetailsEmployeebyPassportWithCompany();

            }
            else if (rbtVisaRenewalUnderProcess.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = bal.READYTOVISARENEWALPROCESS("VISARENEWALUNDERPROCESS");
                gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);

            }
            else if (rbtVisaCancellationUnderProcess.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = bal.READYTOVISARENEWALPROCESS("VISACANCELLATIONUNDERPROCESS");
                gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);
            }
            else if (rbtRenewalDone.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVacationRequestList.DataSource = dt;
                dt = bal.READYTOVISARENEWALPROCESS("VISARenewalDone");
                gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);
            }
        }

        private void GetDetailsEmployeebyPassportWithCompany()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();

            dt = bal.GetDetailsEmployeebyPassportWithCompany1("GetDetailsEmployeebyPassportWithCompany");
            if (dt.Rows.Count > 0)
            {
                gvVacationRequestList.DataSource = dt; Common.gridcolor2(gvVacationRequestList);
            }
        }

        private void rbtcancellation_CheckedChanged(object sender, EventArgs e)
        {
            bind_grid();
        }

        private void rbtvisarenewal_CheckedChanged(object sender, EventArgs e)
        {
            bind_grid();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rbtpassportrenewal_CheckedChanged(object sender, EventArgs e)
        {
            bind_grid();
        }

        private void rbtother_CheckedChanged(object sender, EventArgs e)
        {
            bind_grid();
        }

        private void gvVacationRequestList_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvVacationRequestList.IsCurrentCellDirty)
            {
                gvVacationRequestList.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void rbtpassportwithcompany_CheckedChanged(object sender, EventArgs e)
        {
            bind_grid();
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //balm.UpdateEmployeeTicketConfirmed("UpdateCancellationEmployeeTicketConfirmed", Convert.ToInt32(lblvacationid.Text.Trim()));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvVacationRequestList.Rows)
            {
                if (dr.Cells[0].Value != null)
                {
                    HRMS_PROJECT.Employee.EMPLOYEEvIEW A = new Employee.EMPLOYEEvIEW();
                    //A._empid = Convert.ToInt32(gvVacationRequestList["EMP ID", e.RowIndex].Value.ToString());
                    A._empid = Convert.ToInt32(dr.Cells["EMP ID"].Value.ToString());
                    A.Show();
                }
            }
        }

        private void rbtVisaRenewalUnderProcess_CheckedChanged(object sender, EventArgs e)
        {
            bind_grid();
        }

        private void btnvisarenewalproces_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();

            foreach (DataGridViewRow dr in gvVacationRequestList.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    string _TYPE = string.Empty;
                    string _IsMedicalDon = string.Empty;
                    string _IsemirateIDCardTyping = string.Empty;
                    string _medicaldate = string.Empty;
                    string _receptno = string.Empty;
                    string _documentsubmittoimmigration = string.Empty;


                    if (rbtVisaRenewalUnderProcess.Checked == true)
                    {
                        objemp.Type = rbtVisaRenewalUnderProcess.Text.ToUpper();
                        objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);
                    }


                    objemp.Empid = Convert.ToInt32(dr.Cells["EMP ID"].Value); ;
                    Int32 _vid = 0;
                    _vid = objemp.ID;
                    _documentsubmittoimmigration = "NO";
                    _IsMedicalDon = "NO";
                    _IsemirateIDCardTyping = "NO";
                    if (chkmedicalneedtodo.Checked == true)
                    {
                        _IsMedicalDon = "YES";
                    }
                    if (chkemirateidcardtype.Checked == true)
                    {
                        _IsemirateIDCardTyping = "YES";

                    }

                    if (CHKDOCUMENTSUBMITTOIMMIGRATION.Checked == true)
                    {
                        _documentsubmittoimmigration = "YES";
                    }
                    _medicaldate = Convert.ToString(Convert.ToDateTime(dtpmedicaldate.Text.Trim()).ToString("dd/MMM/yyyy"));
                    _receptno = txtreceiptno.Text.Trim().ToUpper();
                    try
                    {

                        if (rbtVisaRenewalUnderProcess.Checked == true)
                        {
                            bal.UpdateVisaRenewalDocumentation("UpdateVisaRenewalDocumentation", Convert.ToInt32(_vid), _IsMedicalDon, _IsemirateIDCardTyping, _medicaldate, _receptno, _documentsubmittoimmigration);
                        }
                        bind_grid();
                        MessageBox.Show("Data Enter Successfully...!");
                        txtreceiptno.Text = "";
                        checkBox1.Checked = false;
                        chkmedicalneedtodo.Checked = false;
                        chkemirateidcardtype.Checked = false;
                        CHKDOCUMENTSUBMITTOIMMIGRATION.Checked = false;
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
        }

        private void rbtVisaCancellationUnderProcess_CheckedChanged(object sender, EventArgs e)
        {
            bind_grid();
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


                    if (rbtVisaCancellationUnderProcess.Checked == true)
                    {
                        objemp.Type = rbtVisaCancellationUnderProcess.Text.ToUpper();
                        objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);
                    }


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

                        if (rbtVisaCancellationUnderProcess.Checked == true)
                        {
                            bal.UpdateVisaCancellationDocumentation("UpdateVisaCancellationDocumentation", Convert.ToInt32(_vid), _CancellationDate, _receptno, _documentsubmittoimmigration);
                        }
                        bind_grid();
                        MessageBox.Show("Data Enter Successfully...!");
                        txtreceiptno.Text = "";
                        checkBox1.Checked = false;
                        chkmedicalneedtodo.Checked = false;
                        chkemirateidcardtype.Checked = false;
                        CHKDOCUMENTSUBMITTOIMMIGRATION.Checked = false;
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();

            foreach (DataGridViewRow dr in gvVacationRequestList.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {

                    if (rbtAwaitingToGoExit.Checked == true)
                    {
                        objemp.Type = rbtVisaCancellationUnderProcess.Text.ToUpper();
                        objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);
                    }


                    objemp.Empid = Convert.ToInt32(dr.Cells["EMP ID"].Value); ;
                    Int32 _vid = 0;
                    _vid = objemp.ID;

                    try
                    {

                        if (rbtAwaitingToGoExit.Checked == true)
                        {
                            bal.UpdateEmployeeFinalExit("UpdateEmployeeFinalExit", Convert.ToInt32(_vid), Convert.ToString(Convert.ToDateTime(dateTimePicker1.Text.Trim()).ToString("dd/MMM/yyyy")), objemp.Empid);
                        }

                        bind_grid();
                        MessageBox.Show("Data Enter Successfully...!");
                        txtreceiptno.Text = "";
                        checkBox1.Checked = false;
                        chkmedicalneedtodo.Checked = false;
                        chkemirateidcardtype.Checked = false;
                        CHKDOCUMENTSUBMITTOIMMIGRATION.Checked = false;
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rbtRenewalDone_CheckedChanged(object sender, EventArgs e)
        {
            bind_grid();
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

        private void rbtAwaitingToGoExit_CheckedChanged(object sender, EventArgs e)
        {
            bind_grid();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
        private void GetemployeeVisaRenewalList(Int32 _EmpID)
        {
            if (_EmpID.ToString() != "")
            {


                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); GVVISAHISTRYLIST.DataSource = dt;
                dt = balemp.GetemployeeVisaRenewalList("UpdateVisaRenewalDateOnlyAndHistry", Convert.ToInt32(_EmpID));
                GVVISAHISTRYLIST.DataSource = dt;
                Common.gridcolor2(GVVISAHISTRYLIST);
            }
        }
        private void btnRenwalVisaClosed_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();


            foreach (DataGridViewRow dr in gvVacationRequestList.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    string _TYPE = string.Empty;
                    string _IsMedicalDon = string.Empty;
                    string _IsemirateIDCardTyping = string.Empty;
                    string _medicaldate = string.Empty;
                    string _receptno = string.Empty;
                    string _documentsubmittoimmigration = string.Empty;


                    if (rbtRenewalDone.Checked == true)
                    {
                        objemp.Type = rbtVisaRenewalUnderProcess.Text.ToUpper();
                        objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);

                        objemp.Empid = Convert.ToInt32(dr.Cells["EMP ID"].Value); ;
                        objemp.Regid = Common.UserID;
                        objemp.IsActive = true;
                        objemp.Datetime = DateTime.Now;
                        objemp.ConfirmLeaveFROM = Convert.ToDateTime(dtpvisarenewalperiodfrom.Text.Trim());
                        objemp.ConfirmTo = Convert.ToDateTime(dtprenewalvisaperiodto.Text.Trim());

                        try
                        {
                            if (rbtRenewalDone.Checked == true)
                            {
                                bal.UpdateVisaRenewalUnderProcess("UpdateVisaRenewalDateOnlyAndHistry", Convert.ToInt32(objemp.ID));
                                bal.Insert_VisaRenewalHistry("Insert_VisaRenewalHistry", objemp);
                                MessageBox.Show("Data Update Successfully...!");
                                GetemployeeVisaRenewalList(objemp.Empid);
                                bind_grid();
                            }

                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                        }
                    }
                }
            }
        }

        private void GVVISAHISTRYLIST_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btnPassportOnHandWithVacationProcess_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();

            foreach (DataGridViewRow dr in gvVacationRequestList.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {

                    if (rbtpassportwithcompany.Checked == true)
                    {
                        objemp.Type = rbtVisaCancellationUnderProcess.Text.ToUpper();
                        objemp.ID = Convert.ToInt32(dr.Cells["ID"].Value);
                        objemp.PassportIssuedId = Convert.ToInt32(dr.Cells["PID"].Value);



                        objemp.Empid = Convert.ToInt32(dr.Cells["EMP ID"].Value); ;
                        Int32 _vid = 0;
                        _vid = objemp.ID;

                        try
                        {

                            if (rbtpassportwithcompany.Checked == true)
                            {
                                bal.UpdateOnhandPassportDateAndComment("UpdateOnhandPassportDateAndComment", Convert.ToInt32(objemp.Empid), Convert.ToInt32(_vid), txtonhandpassportdaycomment.Text.Trim().ToUpper(), Convert.ToString(Convert.ToDateTime(dtpOnhandPassportDayDate.Text).ToString("dd/MMM/yyyy")), objemp.PassportIssuedId);
                            }
                            bind_grid();
                            MessageBox.Show("Data Enter Successfully...!");
                            txtreceiptno.Text = "";
                            checkBox1.Checked = false;
                            chkmedicalneedtodo.Checked = false;
                            chkemirateidcardtype.Checked = false;
                            CHKDOCUMENTSUBMITTOIMMIGRATION.Checked = false;
                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show(exp.Message);
                        }
                    }
                }
            }
        }

        private void rbtOnvacatioin_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
