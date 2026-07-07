using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT
{
    public partial class MAINHRMS : Form
    {
        private int childFormNumber = 0;
        string[] pics = { "hr_image1.jpg", "hr_image2.jpg", "hr_image3.jpg" };

        TabPage tbp = new TabPage();
        public bool NextTab;
        public bool PreviousTab;
        private int xpos = 0, ypos = 0;



        public MAINHRMS()
        {
            InitializeComponent();
        }
        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }


        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void rECUPMENTEMPLOYEEToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void recruitmentToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void mASTERAGENCYToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void MenuHome1_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ApplicantRecuritment.ApplicantDirectRecuirpment A = new ApplicantRecuritment.ApplicantDirectRecuirpment();
            A.MdiParent = this;
            A.Show();
        }

        private void TSButtonLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MAINHRMS_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            if (Common.department == "TIME KEEPER")
            {
                toolStripDropDownButton1.Visible = false;
                TSButtonHome.Visible = false;
                toolStripSplitButton1.Visible = false;
                toolStripSplitButton2.Visible = false;
                toolStripSplitButton3.Visible = false;
                toolStripSplitButton5.Visible = false;

                toolStripDropDownButton1.Visible = false;
                TSButtonHome.Visible = false;
                TSButtonSearch.Visible = false;
                toolStripSplitButton1.Visible = false;
                toolStripSplitButton3.Visible = false;
                toolStripSplitButton7.Visible = false;
                toolStripSplitButton2.Visible = false;
                toolStripSplitButton5.Visible = false;
                toolStripSplitButton6.Visible = false;

                toolStripSplitButton4.Visible = true;
            }

            //TSButtonAdmin
            MemoryStream stream = new MemoryStream();
            stream = Common.GetEmployeeImage(Convert.ToInt32(Common.empid));
            if (Convert.ToInt64(stream.Length.ToString()) > 0)
            {
                TSButtonAdmin.Image = Image.FromStream(stream);
            }
            //timer1.Enabled = true;

        }
        int i = 0;

        private void timer1_Tick(object sender, EventArgs e)
        {
           

        }
        private void MASTERPAGE_MdiChildActivate(object sender, EventArgs e)
        {


        }
        void ActiveMdiChild_FormClosed(object sender, FormClosedEventArgs e)
        {
            ((sender as Form).Tag as TabPage).Dispose();
        }

        private void AddNewTab(Form frm)
        {

            TabControl tabControl = new TabControl();
            TabPage tab = new TabPage(frm.Text);

            frm.TopLevel = false;

            frm.Parent = tab;

            frm.Visible = true;
            tabControl.TabPages.Add(tab);

            frm.Location = new Point((tab.Width - frm.Width) / 2, (tab.Height - frm.Height) / 2);

            tabControl.SelectedTab = tab;

        }
        private void cREATEAGENCYPROFILEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.AgencyProfile A = new Master.AgencyProfile();
            A.MdiParent = this;
            A.Show();
        }


        private void tbform_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void MAINHRMS_MdiChildActivate(object sender, EventArgs e)
        {

        }

        private void ToolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void cRATEAGNYTERMSCONDITIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.AgencyTermsandConditionList A = new Master.AgencyTermsandConditionList();
            A.MdiParent = this;
            A.Show();
        }

        private void cREATEAGNCYPAYMENToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.AgencyPayemnt A = new Master.AgencyPayemnt();
            A.MdiParent = this;
            A.Show();
        }

        private void cREATESERVICEFEEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.AgencyServicesFee A = new Master.AgencyServicesFee();
            A.MdiParent = this;
            A.Show();
        }

        private void MemuHome2_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ApplicantRecuritment.ApplicantGroupRecommodate A = new ApplicantRecuritment.ApplicantGroupRecommodate();
            A.MdiParent = this;
            A.Show();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ApplicantRecuritment.ApplicantRecrupmentViaAgency A = new ApplicantRecuritment.ApplicantRecrupmentViaAgency();
            A.MdiParent = this;
            A.Show();
        }

        private void recrupmentListToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void TSButtonHome_Click(object sender, EventArgs e)
        {

        }

        private void recurpmentListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ApplicantRecuritment.RecrupmentList A = new ApplicantRecuritment.RecrupmentList();
            A.MdiParent = this;
            A.Show();
        }

        private void visaApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.VISA_PROCESS.ApplicantVisaApp A = new VISA_PROCESS.ApplicantVisaApp();
            A.MdiParent = this;
            A.Show();
        }

        private void cREATEAPPLICANTEXPENCEPROFILToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.ApplicantExpenceProfile A = new Master.ApplicantExpenceProfile();
            A.MdiParent = this;
            A.Show();
        }

        private void visaApplicationRxdToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.VISA_PROCESS.VisaAppicationRxd A = new VISA_PROCESS.VisaAppicationRxd();
            A.MdiParent = this;
            A.Show();
        }

        private void visaAttestationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.VISA_PROCESS.VisaAttestationApplicant A = new VISA_PROCESS.VisaAttestationApplicant();
            A.MdiParent = this;
            A.Show();
        }

        private void employeeOrientationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EmployeeOrientation A = new Employee.EmployeeOrientation();
            A.MdiParent = this;
            A.Show();

        }

        private void employeeVisaStampingToolStripMenuItem_Click(object sender, EventArgs e)
        {


        }

        private void createAccomodationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.EmployeeAccomodationList A = new Master.EmployeeAccomodationList();
            A.MdiParent = this;
            A.Show();

        }

        private void cretaeRolToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.EmployeeDesignation A = new Master.EmployeeDesignation();
            A.MdiParent = this;
            A.Show();

        }

        private void toolStripDropDownButton1_Click(object sender, EventArgs e)
        {

        }

        private void visaAttestationApprovalListToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void employeeVisaStampoingAuthenticationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.VISA_PROCESS.PendingVsaAttestationList A = new VISA_PROCESS.PendingVsaAttestationList();
            A.MdiParent = this;
            A.Show();
        }

        private void eMPLOYEENAMEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Common.factoryid == 3)
            {

                HRMS_PROJECT.Master.Kandla.EMPLOYEEVIEW_INDIA A = new Master.Kandla.EMPLOYEEVIEW_INDIA();
                A.MdiParent = this;
                A.Show();
            }
            else
            {
                HRMS_PROJECT.Employee.EMPLOYEEvIEW A = new Employee.EMPLOYEEvIEW();
                //HRMS_PROJECT.Master.Kandla.EMPLOYEEVIEW_INDIA A = new Master.Kandla.EMPLOYEEVIEW_INDIA();
                A.MdiParent = this;
                A.Show();
            }
        }

        private void employeeVacantionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EmployeeVacationList A = new Employee.EmployeeVacationList();
            A.MdiParent = this;
            A.Show();

        }

        private void employeeVacationAuthenticationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.HR_ADMIN.PENDINGAPPROVALLIST A = new HR_ADMIN.PENDINGAPPROVALLIST();
            //HRMS_PROJECT.Employee.EmployeeVacationAuthentication A = new Employee.EmployeeVacationAuthentication();
            A.MdiParent = this;
            A.Show();

        }

        private void employeeCardUpdationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Common.factoryid == 3)
            {
                HRMS_PROJECT.Employee.EmployeeDetailsUpdation A = new Employee.EmployeeDetailsUpdation();
                A.MdiParent = this;
                A.Show();
            }
            else
            {
                HRMS_PROJECT.Employee.ICardUpdation A = new Employee.ICardUpdation();
                A.MdiParent = this;
                A.Show();
            }
        }

        private void employeeDisiplinaryActionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EmployeeDisiplinaryList A = new Employee.EmployeeDisiplinaryList();
            A.MdiParent = this;
            A.Show();

        }

        private void MenuCreateUser_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.HRUPLOADINGFORM A = new HRUPLOADINGFORM();
            A.MdiParent = this;
            A.Show();

        }

        private void applicantArrivalProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ApplicantRecuritment.ApplicantArrivalProcess A = new ApplicantRecuritment.ApplicantArrivalProcess();
            A.MdiParent = this;
            A.Show();

        }

        private void aDDPETTYCASHToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PETTYCASH.s A = new PETTYCASH.s();
            A.MdiParent = this;
            A.Show();
        }

        private void uPLOADATTENDANCESHEETToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.TIMEKEEPER.UPLOADFILE A = new TIMEKEEPER.UPLOADFILE();
            A.MdiParent = this;
            A.Show();
        }

        private void tICKETBOOKINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ApplicantRecuritment.ApplicantTicketBooking A = new ApplicantRecuritment.ApplicantTicketBooking();
            A.MdiParent = this;
            A.Show();

        }

        private void MenuClient1_Click(object sender, EventArgs e)
        {

        }

        private void MenuChangePassword_Click(object sender, EventArgs e)
        {
            Changepassword c = new Changepassword();
            c.MdiParent = this;
            c.Show();
        }

        private void cREATEDToolStripMenuItem_Click(object sender, EventArgs e)
        {

            HRMS_PROJECT.Master.Add_Disiplinary A = new Master.Add_Disiplinary();
            A.MdiParent = this;
            A.Show();
        }

        private void eMPLOYEETICKETBOOKINGToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cREATECOMPANYPOLICTYToolStripMenuItem_Click(object sender, EventArgs e)
        {

            HRMS_PROJECT.Master.Add_CompanyPolicty A = new Master.Add_CompanyPolicty();
            A.MdiParent = this;
            A.Show();
        }

        private void employeeInsuranceClaimToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void employeePassportReadyToIssueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.PassportIssuerForm A = new Employee.PassportIssuerForm();
            A.MdiParent = this;
            A.Show();
        }

        private void employeeReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EmployeeReport A = new Employee.EmployeeReport();
            A.MdiParent = this;
            A.Show();
        }

        private void employeeBasicSalaryHistryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Common.factoryid == 3)
            {

                HRMS_PROJECT.SALARY_INDIA.SALARYSHEET_ACCOUNT A = new SALARY_INDIA.SALARYSHEET_ACCOUNT();
                A.MdiParent = this;
                A.Show();
            }
            else
            {
                HRMS_PROJECT.Employee.EmployeeBasicSalaryHistry A = new Employee.EmployeeBasicSalaryHistry();
                A.MdiParent = this;
                A.Show();
            }
        }

        private void uPLOADINGEMPLOYEELISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.HRUPLOADINGFORM A = new HRUPLOADINGFORM();
            A.MdiParent = this;
            A.Show();
        }

        private void TSButtonSearch_ButtonClick(object sender, EventArgs e)
        {

        }

        private void toolStripSplitButton2_ButtonClick(object sender, EventArgs e)
        {

        }

        private void cREATETIMESCDHULEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.CreateEmployeeTimeSchedule A = new Master.CreateEmployeeTimeSchedule();
            A.MdiParent = this;
            A.Show();
        }

        private void eMPLOYEEATTENDANCEVIEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.TIMEKEEPER.EmployeeAttendanceReport A = new TIMEKEEPER.EmployeeAttendanceReport();
            A.MdiParent = this;
            A.Show();
        }

        private void mYDASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.mydashboard A = new Employee.mydashboard();
            A.MdiParent = this;
            A.Show();
        }

        private void eMPLOYEEACCOMODATIONALLOCATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.TIMEKEEPER.EmployeeAccomodationList A = new TIMEKEEPER.EmployeeAccomodationList();
            A.MdiParent = this;
            A.Show();

        }

        private void eMPLOYEEWORKFORCEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.TIMEKEEPER.EmployeeWorkForce A = new TIMEKEEPER.EmployeeWorkForce();
            A.MdiParent = this;
            A.Show();

        }

        private void eMPLOYEEATTENDANCEREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.TIMEKEEPER.EmployeeAttendanceReport A = new TIMEKEEPER.EmployeeAttendanceReport();
            A.MdiParent = this;
            A.Show();
        }

        private void eMPLOYEEEXPIREDATEREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EmployeeReport A = new Employee.EmployeeReport();
            A.MdiParent = this;
            A.Show();
        }

        private void eMPLOYEEWORKFORCEREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EmployeeWorkForceReport A = new Employee.EmployeeWorkForceReport();
            A.MdiParent = this;
            A.Show();
        }

        private void eMPLOYEEACCOMODATIONREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EmployeeAccomodationReport A = new Employee.EmployeeAccomodationReport();
            A.MdiParent = this;
            A.Show();
        }

        private void cUSTOMECLEARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUSTOME_DEPT.CUSTOMEDEPT C = new garment_erp2.CUSTOME_DEPT.CUSTOMEDEPT();
            C.Show();
        }

        private void aDDCASHREQUISIONSHEETToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PETTYCASH.s C = new garment_erp2.PETTYCASH.s();
            C.Show();
        }

        private void gENERATEREQUISIONLISTNUMBERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PETTYCASH.generaterequisionbypendinglist G = new garment_erp2.PETTYCASH.generaterequisionbypendinglist();

            G.Show();
        }

        private void cASHPENDINGREQUISITIONLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PETTYCASH.CASHREQUISITIONSHEETLIST_UNAPPROVE C = new garment_erp2.PETTYCASH.CASHREQUISITIONSHEETLIST_UNAPPROVE();
            C.Show();
        }

        private void pAYMENTFORREQUISITIONLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PETTYCASH.CASHFLOWPAYMENT c1 = new garment_erp2.PETTYCASH.CASHFLOWPAYMENT();
            c1.Show();
        }

        private void pENDINGREQUISITINLISTMACHINERYToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void pETTYCASHLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PETTYCASH.PETTYCASHLIST p = new garment_erp2.PETTYCASH.PETTYCASHLIST();
            p.Show();
        }

        private void uGFPETTYCASHToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UGFPETTYCASH.ugfpettycash p = new UGFPETTYCASH.ugfpettycash();
            p.Show();
        }

        private void uGFPETTYCASHVIEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UGFPETTYCASH.ugfpettycashview p = new UGFPETTYCASH.ugfpettycashview();
            p.Show();
        }

        private void uGFCREADITAMOUNTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UGFPETTYCASH.ugfcreaditpettycash p = new UGFPETTYCASH.ugfcreaditpettycash();
            p.Show();

        }

        private void visaApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VISA_PROCESS.VISAPROCESSVIEW p = new VISA_PROCESS.VISAPROCESSVIEW();
            p.MdiParent = this;
            p.Show();
        }

        private void visaBasicDetailsUpdationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VISA_PROCESS.visadetails p = new VISA_PROCESS.visadetails();
            p.MdiParent = this;
            p.Show();
        }

        private void eMPLOYEEVACATIONREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.PassportIssuerForm A = new Employee.PassportIssuerForm();
            A.MdiParent = this;
            A._TYPE = "EMPLOYEE REPORT";
            A.Show();
        }

        private void employeeVacationListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Employee.EmployeeVacationListForm p = new Employee.EmployeeVacationListForm();
            p.MdiParent = this;
            p.Show();
        }

        private void bEFOREARRIVALToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cREATEINSURANCECOMPANYPROFILEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Master.Add_InsuranceProfile A = new Master.Add_InsuranceProfile();
            A.MdiParent = this; A.Show();
        }

        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {

        }

        private void visaCancellationProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VISA_PROCESS.VisaCancellationProcess A = new VISA_PROCESS.VisaCancellationProcess();
            A.MdiParent = this; A.Show();
        }

        private void toolStripSplitButton7_ButtonClick(object sender, EventArgs e)
        {

        }

        private void employeeGetPassToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EmployeeGetPassList A = new Employee.EmployeeGetPassList();
            A.MdiParent = this; A.Show();
        }

        private void eMPLOYEEPAYMENTPROCEDUREToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EMPLOYEEPAYMENTPROCEDURE A = new Employee.EMPLOYEEPAYMENTPROCEDURE();
            A.MdiParent = this; A.Show();
        }

        private void aFTERARRIVALToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Employee.EmployeeInsurence p = new Employee.EmployeeInsurence();
            p.MdiParent = this;
            p.Show();
        }

        private void afterArrivalToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Employee.EmployeeInsurence p = new Employee.EmployeeInsurence();
            p.MdiParent = this;
            p.Show();
        }

        private void employeeAuthenticationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void vISACANCALLATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void vISASTAMPINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EmployeeVisaStamping A = new Employee.EmployeeVisaStamping();
            A.MdiParent = this;
            A.Show();
        }

        private void toolStripSplitButton3_ButtonClick(object sender, EventArgs e)
        {

        }

        private void vISARENEWALToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void vISACANToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VISA_PROCESS.VisaCancellationProcess A = new VISA_PROCESS.VisaCancellationProcess();
            A._TYPE = "CANCELLATION";
            A.MdiParent = this; A.Show();
        }

        private void eMPLOYEECANCELLATIONCONFIRMATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VISA_PROCESS.VisaCancellationProcess A = new VISA_PROCESS.VisaCancellationProcess();
            A._TYPE = "VISARENEWAL";
            A.MdiParent = this; A.Show();
        }

        private void eMPLOYEECANCELLATIONCONFIRMATIONToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EMPLOYEECANCELLATIONCONFORMATION A = new Employee.EMPLOYEECANCELLATIONCONFORMATION();
            A.MdiParent = this;
            A.Show();
        }

        private void vISACANCELLATIONUNDERPROCESSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.VISA_PROCESS.PASSPORTRECEIVED A = new VISA_PROCESS.PASSPORTRECEIVED();
            A.MdiParent = this;
            A.Show();
        }

        private void pASSPORTRECEIVEDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.VISA_PROCESS.PASSPORTRECEIVED A = new VISA_PROCESS.PASSPORTRECEIVED();
            A.MdiParent = this;
            A.Show();
        }

        private void vISARENEWALUNDERPROCESSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.VISA_PROCESS.VISARENEWALUNDERPROCESS A = new VISA_PROCESS.VISARENEWALUNDERPROCESS();
            A.MdiParent = this;
            A.Show();
        }

        private void vISARENEWALDONEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.VISA_PROCESS.VisaRenewalDone A = new VISA_PROCESS.VisaRenewalDone();
            A.MdiParent = this;
            A.Show();

        }

        private void vISASTAMPINGPAYMENTPROCEDUREToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VISA_PROCESS.VisaCancellationProcess A = new VISA_PROCESS.VisaCancellationProcess();
            A._TYPE = "READY TO VISA STAMPING";
            A.MdiParent = this; A.Show();
        }

        private void vISASTAMPINGUNDERPROCESSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.VISA_PROCESS.VISARENEWALUNDERPROCESS A = new VISA_PROCESS.VISARENEWALUNDERPROCESS();
            A._type = "READY TO VISA STAMPING Confirmation";

            A.MdiParent = this;
            A.Show();
        }

        private void vISASTAMPINGDONEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.VISA_PROCESS.VisaRenewalDone A = new VISA_PROCESS.VisaRenewalDone();
            A._Type = "STAMPING DONE";
            A.MdiParent = this;
            A.Show();

            //HRMS_PROJECT.VISA_PROCESS.VISARENEWALUNDERPROCESS A = new VISA_PROCESS.VISARENEWALUNDERPROCESS();
            //A.MdiParent = this;
            //A.Show();
        }

        private void eMPLOYEEDISIPLINERYREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Report_Section.DisiplinaryReport A = new Report_Section.DisiplinaryReport();
            A.MdiParent = this;
            A.Show();
        }

        private void toolStripSplitButton4_ButtonClick(object sender, EventArgs e)
        {

        }

        private void eMPLOYEEGETPASSREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Report_Section.GetPass_Report A = new Report_Section.GetPass_Report();
            A.MdiParent = this;
            A.Show();
        }

        private void requestingApplicantAgencyPaymentListToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void newTicketBookingProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.TicketBooking.TicketBookingRequestList A = new TicketBooking.TicketBookingRequestList();
            A.MdiParent = this;
            A.Show();
        }

        private void toolStripSplitButton5_ButtonClick(object sender, EventArgs e)
        {

        }

        private void rEVISEDTICKETBOOKINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TicketBooking.REVISEDTICKETBOOKINGFORM A = new TicketBooking.REVISEDTICKETBOOKINGFORM();
            A.MdiParent = this;
            A.Show();
        }

        private void lIVEATTANDANCEMANAGEMENTSYSTEMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TIMEKEEPER.LiveAttandanceManagement A = new TIMEKEEPER.LiveAttandanceManagement();
            A.MdiParent = this;
            A.Show();
        }

        private void pendingAgencyPaymentListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EmployeeDetailsUpdation A = new Employee.EmployeeDetailsUpdation();
            A.MdiParent = this;
            A.Show();

        }

        private void cREATESALARYPROFILEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.Kandla.Master_SalaryRateProfile A = new Master.Kandla.Master_SalaryRateProfile();
            A.MdiParent = this;
            A.Show();

        }

        private void employeeSalarySheetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.SALARY_INDIA.SALARYSHEET_ACCOUNT A = new SALARY_INDIA.SALARYSHEET_ACCOUNT();
            A.MdiParent = this;
            A.Show();
        }

        private void employeeAdvanceProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.Kandla.EmployeeLoadDetails A = new Master.Kandla.EmployeeLoadDetails();
            A.MdiParent = this;
            A.Show();

        }

        private void employeeProfessionalTaxSlabProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.Kandla.EmployeeProfessionalTax A = new Master.Kandla.EmployeeProfessionalTax();
            A.MdiParent = this;
            A.Show();

        }

        private void dEVICECONNECTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //MACHINECONNECTIVITY A = new garment_erp2.MACHINECONNECTIVITY();
            //A.MdiParent = this;
            //A.Show();

        }

        private void pettyCashConfirmationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountPaymentProcess.PettyCash.PettyCashPaymentVoucherListRequest a = new AccountPaymentProcess.PettyCash.PettyCashPaymentVoucherListRequest();
            a.Show();
        }

        private void gENERATEREQUISIONLISTNUMBERToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            PETTYCASH.generaterequisionbypendinglist G = new garment_erp2.PETTYCASH.generaterequisionbypendinglist();
            G.Show();
        }

        private void cASHPENDINGREQUISITIONLISTToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            PETTYCASH.CASHREQUISITIONSHEETLIST_UNAPPROVE C = new garment_erp2.PETTYCASH.CASHREQUISITIONSHEETLIST_UNAPPROVE();
            C.Show();
        }

        private void pAYMENTFORREQUISITIONLISTToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            PETTYCASH.CASHFLOWPAYMENT c1 = new garment_erp2.PETTYCASH.CASHFLOWPAYMENT();
            c1.Show();
        }

        private void pETTYCASHLISTToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            PETTYCASH.PETTYCASHLIST p = new garment_erp2.PETTYCASH.PETTYCASHLIST();
            p.Show();
        }

        private void vISARENEWALPAYMENTCONFIRMATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountPaymentProcess.VISARENWALPROCESS.VISARENEWALPAYMENTPROCESS A = new AccountPaymentProcess.VISARENWALPROCESS.VISARENEWALPAYMENTPROCESS();
            A.Show();
        }

        private void pAYMENTLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountPaymentProcess.EmtPaymentList a = new AccountPaymentProcess.EmtPaymentList();
            a.Show();
        }

        private void passportReleseFormToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void eMPLOYEEAWAITINGTOEXITFROMAIRPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.VISA_PROCESS.AWAITINGTOCANCELLEMPLOYEE A = new VISA_PROCESS.AWAITINGTOCANCELLEMPLOYEE();
            A.MdiParent = this;
            A.Show();
        }

        private void createSalaryProfileToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (Common.factoryid == 3)
            {
                SALARY_INDIA.SALARYSHEET_ACCOUNT A = new SALARY_INDIA.SALARYSHEET_ACCOUNT();
                A.MdiParent = this;
                A.Show();

            }
            else
            {
                SALARY_INDIA.SALARYSHEET_EURO A = new SALARY_INDIA.SALARYSHEET_EURO();
                A.MdiParent = this;
                A.Show();

            }
        }

        private void createFoodAllowanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SALARY_INDIA.FoodAllowance A = new SALARY_INDIA.FoodAllowance();
            A.MdiParent = this;
            A.Show();
        }

        private void rEALESTATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RealState.RealStateMenu a = new RealState.RealStateMenu();
            a.MdiParent = this;
            a.Show();
        }

        private void vISASTAMPNGPAYMENTCONFIRMATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountPaymentProcess.VISARENWALPROCESS.VISASTAMPINGPROCESS A = new AccountPaymentProcess.VISARENWALPROCESS.VISASTAMPINGPROCESS();
            A.Show();
        }

        private void employeeLeaveGraduityPaymentProcedureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EmployeeLeaveSalaryAndGradutityCalculation A = new Employee.EmployeeLeaveSalaryAndGradutityCalculation();
            A.MdiParent = this;
            A.Show();
        }
        private void pettyCashReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PETTYCASHREPORT.PETTYCASH.PETTYCASHREPORT a = new PETTYCASHREPORT.PETTYCASH.PETTYCASHREPORT();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();

        }

        private void eMPLOYEEPASSPORTWITHCOMPANYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.VISA_PROCESS.PassportwithCompanyList A = new VISA_PROCESS.PassportwithCompanyList();
            A.MdiParent = this;
            A.Show();
        }

        private void eMPLOYEEPASSPORTWITHCOMPANYToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.EmployeeVacationPassWithCmp A = new Employee.EmployeeVacationPassWithCmp();
            A.MdiParent = this;
            A.Show();
        }

        private void eMPLOYEEPASSPORTCOLLOECTFROMIMMIGRATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.READYTOVACATION A = new Employee.READYTOVACATION();
            A.MdiParent = this;
            A.Show();

        }

        private void pOWISECUTQTYUPDATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.POWISECUTQTYUPDATE A = new HRMS_PROJECT.POWISECUTQTYUPDATE();
            A.MdiParent = this;
            A.Show();

        }

        private void employeeSalaryReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SALARY_INDIA.EmployeeSalaryReport A = new SALARY_INDIA.EmployeeSalaryReport();
            A.MdiParent = this;
            A.Show();
        }

        private void salesInvoiceTallyPostingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountPaymentProcess.AccountInvoiceConfirmation.AccountInvoiceConfirmation A = new AccountPaymentProcess.AccountInvoiceConfirmation.AccountInvoiceConfirmation();
            A.Show();
        }

        private void eMPLOYEEUPDATEPUNCHINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Employee.UpdatePunchingRecord A = new Employee.UpdatePunchingRecord();
            A.MdiParent = this;
            A.Show();
        }

        private void eMPLOYEEVACATIONPROCESSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void hRAPPLICANTPROCESSPAYMENTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountPaymentProcess.ApplicantVisaPayment.NewArrivalPaymentProcess A = new AccountPaymentProcess.ApplicantVisaPayment.NewArrivalPaymentProcess();
            A.Show();
        }

        private void employeeTransferFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Employee.EmployeeTransferForm A = new Employee.EmployeeTransferForm();
            A.Show();
        }

        private void employeeTransferOrientationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Employee.TransferEmployeeOrientation A = new Employee.TransferEmployeeOrientation();
            A.Show();
        }

        private void employeeVisaStampingRejectListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Employee.EmployeeStampingRejectList A = new Employee.EmployeeStampingRejectList();
            A.Show();
        }

        private void salesRowmaterialInvoiceTallyPostingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountPaymentProcess.AccountInvoiceConfirmation.AccountInvoiceRowmaterial A = new AccountPaymentProcess.AccountInvoiceConfirmation.AccountInvoiceRowmaterial();
            A.Show();

        }

        private void ticketReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TicketBooking.TicketBookingReport A = new TicketBooking.TicketBookingReport();
            A.Show();
        }

        private void toolStripSplitButton6_ButtonClick(object sender, EventArgs e)
        {

        }

        private void eMPLOYEECANCELLATIONPROCESSONIMMIGRATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VISA_PROCESS.VISACANCELLATIONUNDERPROCESS A = new VISA_PROCESS.VISACANCELLATIONUNDERPROCESS();
            A.MdiParent = this;
            A.Show();
        }
    }
}
