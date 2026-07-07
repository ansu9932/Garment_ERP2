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
    public partial class TicketSystemMDIForm : Form
    {
        private int childFormNumber = 0;

        public TicketSystemMDIForm()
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

        private void cREATEINSURANCECOMPANYPROFILEToolStripMenuItem_Click(object sender, EventArgs e)
        {

            HRMS.powiserateallocation H = new HRMS.powiserateallocation();
            H.MdiParent = this;
            H.Show(); 
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void recurpmentListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS.POWISEOPERATIONWISETRANSACTIONFORM H = new HRMS.POWISEOPERATIONWISETRANSACTIONFORM();
            H.MdiParent = this;
            H.Show();
        }

        private void eMPLOYEEEXPIREDATEREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS.SalaryReport H = new HRMS.SalaryReport();
            H.MdiParent = this;
            H.Show();
        }

        private void eMPLOYEEATTENDANCEREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ADMIN.PORATELIST H = new ADMIN.PORATELIST();
            H.MdiParent = this;
            H.Show(); 
        }

        private void MenuChangePassword_Click(object sender, EventArgs e)
        {
            Changepassword H = new Changepassword();
            H.MdiParent = this;
            H.Show(); 
        }

        private void cUTTINGREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.POWISECUTTING p = new garment_erp2.CUTTING_SECTION.POWISECUTTING();
            p.MdiParent = this;
            p.Show();
        }

        private void sAMPLECHARTREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.samplereport s = new garment_erp2.sample.samplereport();
            //s.MdiParent = this;
            s.Show();

        }

        private void TSButtonLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void TicketSystemMDIForm_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            //TSButtonAdmin
            MemoryStream stream = new MemoryStream();
            stream = Common.GetEmployeeImage(Convert.ToInt32(Common.empid));
            if (Convert.ToInt64(stream.Length.ToString()) > 0)
            {
                TSButtonAdmin.Image = Image.FromStream(stream);
            }
        }

        private void sampleProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SAMPLE_INCHART_DEPT.sampleprocess s = new garment_erp2.SAMPLE_INCHART_DEPT.sampleprocess();
            s.MdiParent = this;
            s.Show();
        }

        private void sEWINGLINEREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.ADMIN.PRODUCTIONSEWINGLINEREPORT P = new garment_erp2.ADMIN.PRODUCTIONSEWINGLINEREPORT();
            P.Show();
        }

        private void sEWINGLINEUPDATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PRODUCTION.laywisestitchqtylist S = new garment_erp2.PRODUCTION.laywisestitchqtylist();
            S.MdiParent = this;
            S.Show();
        }

        private void oPERATIONWISETARGETQTYALLOCATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Production_DashBoard.ProductionOperationTargetQtyConfirmation H = new Production_DashBoard.ProductionOperationTargetQtyConfirmation();
            H.MdiParent = this;
            H.Show();
        }

        private void aDDTRANSACTIONPRODUCTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Production_DashBoard.TransactionOperation H = new Production_DashBoard.TransactionOperation();
            H.MdiParent = this;
            H.Show();

        }

        private void pOWISERATECONFIRMATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ADMIN.PO_WISE_RATE_CONFIRMATION P = new HRMS_PROJECT.ADMIN.PO_WISE_RATE_CONFIRMATION();
            P.Show();
        }

        private void pENDINGAPPROVALRECRUIPMENTLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ApplicantRecuritment.RecrupmentList A = new HRMS_PROJECT.ApplicantRecuritment.RecrupmentList();
            A.MdiParent = this;
            A.Show();
        }
    }
}
