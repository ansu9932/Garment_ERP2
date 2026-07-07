using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.MASTERMDI.SuperControler
{
    public partial class AdminSuperControler : Form
    {
        private int childFormNumber = 0;

        public AdminSuperControler()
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

        private void pRODUCTIONDASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Production_DashBoard.ProductionExecution p = new Production_DashBoard.ProductionExecution();
            //p.MdiParent = this;
            p.Show();
        }

        private void aCCOUNTDASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.InvoiceRegisterMenu ts = new ADMIN.InvoiceRegisterMenu();
            ts.MdiParent = this;
            ts.Show();
        }

        private void bOMLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.newbomlist B = new garment_erp2.sample.newbomlist();
            B.Show();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.createmarkerplanningmode N = new garment_erp2.CUTTING_SECTION.createmarkerplanningmode();
            N.MdiParent = this;
            N.Show();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.NEWMARKERFORMAT N = new garment_erp2.CUTTING_SECTION.NEWMARKERFORMAT();
            N.MdiParent = this;
            N.Show();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.fabricreadytocut f = new garment_erp2.CUTTING_SECTION.fabricreadytocut();
            f.MdiParent = this;
            f.Show();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.POWISECUTTING p = new garment_erp2.CUTTING_SECTION.POWISECUTTING();
            p.MdiParent = this;
            p.Show();
        }

        private void pOWISEEACHLAYEREACHOPERATIONALLOCATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE B = new garment_erp2.CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE();
            B.Show();
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            PRODUCTION.productionplanning p = new garment_erp2.PRODUCTION.productionplanning();
            p.MdiParent = this;
            p._Mode = "CREATE PLANNING";
            p.Show();

        }

        private void pLANNEDPOLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Production_DashBoard.ProductionExecution p = new Production_DashBoard.ProductionExecution();
            //p.MdiParent = this;
            p.Show();
        }

        private void sEWINGLINELAYERUPDATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //SEWING_SECTION.SEWING_LINE_PO_LIST S = new garment_erp2.SEWING_SECTION.SEWING_LINE_PO_LIST();
            PRODUCTION.laywisestitchqtylist S = new garment_erp2.PRODUCTION.laywisestitchqtylist();
            S.MdiParent = this;
            S.Show();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            PackingDept.CreatePackingListPlanning C = new PackingDept.CreatePackingListPlanning();
            C.MdiParent = this;
            C.Show();
        }

        private void pACKINGLISTDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pOCONTROLCHARTLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POCONTROLCHART.POCONTROLCHARTLIST p = new POCONTROLCHART.POCONTROLCHARTLIST();
            p.Show();
        }

        private void pOWISEPCSRATECONFIRMATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void pOWISERATECONFIRMATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ADMIN.PO_WISE_RATE_CONFIRMATION P = new HRMS_PROJECT.ADMIN.PO_WISE_RATE_CONFIRMATION();
            P.Show();

        }

        private void MenuChangePassword_Click(object sender, EventArgs e)
        {
            Changepassword c = new Changepassword();
            c.MdiParent = this;
            c.Show();
        }

        private void cASHBOOKCDRACCOUNTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PackingDept.PACKINGSHIPMENTVIEW A = new PackingDept.PACKINGSHIPMENTVIEW();
            A.Show();
        }

        private void sTANDINGGUARANTEEACCOUNTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.finalcuttingreport_summarylist f = new garment_erp2.CUTTING_SECTION.finalcuttingreport_summarylist();
            f.Show();
        }

        private void iMPORTREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pOSUMMARYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PACKING_DEPT.PACKINGSUMMARY psum = new garment_erp2.PACKING_DEPT.PACKINGSUMMARY();
            psum.Show();

        }

        private void pOMISREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.pomisreport G = new CHECK_LIST_ADMIN.pomisreport();
            this.Close();
            G.Show();
        }

        private void sALARYREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS.SalaryReport S = new HRMS.SalaryReport();
            S.Show();

        }

        private void tRIMSCSTINGREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cHECKLISTMENUEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.checklistmenu c = new garment_erp2.CHECK_LIST_ADMIN.checklistmenu();
            c.Show();
        }

        private void sEWINGLINEREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.PRODUCTIONSEWINGLINEREPORT P = new garment_erp2.ADMIN.PRODUCTIONSEWINGLINEREPORT();
            P.Show();
        }

        private void AdminSuperControler_Load(object sender, EventArgs e)
        {
            if (Common.Username1.ToString() != "" && Common.Username1.ToString() != null)
            {
                this.Text = "ERP System ::    " + "   EURO TROUSER MFG.CO. FZC    " + "    [Logged in user -  " + Common.Username1.ToString() + ",    DEPARTMENT  -   " + Common.department + "   , DATE-   " + DateTime.Now.ToString("dd/MMM/yyyy") + "  ]";

            }
            else
            { this.Text = "ERP System"; }

            this.WindowState = FormWindowState.Maximized;
            //TSButtonAdmin
            MemoryStream stream = new MemoryStream();
            stream = Common.GetEmployeeImage(Convert.ToInt32(Common.empid));
            if (Convert.ToInt64(stream.Length.ToString()) > 0)
            {
                TSButtonAdmin.Image = Image.FromStream(stream);
            }
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {

            Admin.Fabric_Availabel R = new garment_erp2.Admin.Fabric_Availabel();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void tRIMSSTOCKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.trimsstockdetails t = new garment_erp2.Trims.trimsstockdetails();
            t.Show();
        }

        private void jOBWORKSTOCKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            JOB_WORK.JOBWORKSTOCKLIST jw = new garment_erp2.JOB_WORK.JOBWORKSTOCKLIST();
            jw.Show();
        }

        private void sPLITWAISTINSEAMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 A = new garment_erp2.Form3();
            A.Show();
        }

        private void pENDINGAPPROVALRECRUIPMENTLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ApplicantRecuritment.RecrupmentList A = new HRMS_PROJECT.ApplicantRecuritment.RecrupmentList();
            A.MdiParent = this;
            A.Show();
        }

        private void employeeAttendanceReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.TIMEKEEPER.EmployeeAttendanceReport A = new HRMS_PROJECT.TIMEKEEPER.EmployeeAttendanceReport();
            A.MdiParent = this;
            A.Show();
        }

        private void mASTERPOLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 F = new Form3();
            F.MdiParent = this;
            F.Show();
        }

        private void TSButtonLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void employeeDashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Employee.mydashboard A = new HRMS_PROJECT.Employee.mydashboard();
            A.MdiParent = this;
            A.Show();
        }

        private void employeeListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.Kandla.EMPLOYEEVIEW_INDIA A = new HRMS_PROJECT.Master.Kandla.EMPLOYEEVIEW_INDIA();
            A.MdiParent = this;
            A.Show();
        }

        private void aDDPETTYCASHToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PETTYCASH.s C = new garment_erp2.PETTYCASH.s();
            C.Show();
        }

        private void toolStripSplitButton5_ButtonClick(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {

        }

        private void createSalaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.SALARY_INDIA.SALARYSHEET_ACCOUNT a = new HRMS_PROJECT.SALARY_INDIA.SALARYSHEET_ACCOUNT();
            a.Show();
        }

        private void cREATESALARYPROFILEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.Kandla.Master_SalaryRateProfile A = new HRMS_PROJECT.Master.Kandla.Master_SalaryRateProfile();
            A.MdiParent = this;
            A.Show();

        }

        private void cREATEEMPLOYEEADVANCEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.Master.Kandla.EmployeeLoadDetails A = new HRMS_PROJECT.Master.Kandla.EmployeeLoadDetails();
            A.MdiParent = this;
            A.Show();
        }

        private void fINALQTYUPDATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.UPDATEFINALCUTTINGREPORT U = new garment_erp2.CUTTING_SECTION.UPDATEFINALCUTTINGREPORT();
            U.Show();
        }
    }
}
