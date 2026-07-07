using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.MASTERMDI.IMPORT_DEPARTMENT;
using System.IO;

namespace garment_erp2.MASTERMDI.IMPORT_DEPARTMENT
{
    public partial class Import_Department : Form
    {
        string hostname = null;
        string ipaddress = string.Empty;
        System.Net.IPHostEntry h = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName());

        TabPage tbp = new TabPage();
        public bool NextTab;
        public bool PreviousTab;
        private int xpos = 0, ypos = 0;

        private int childFormNumber = 0;
        public Import_Department()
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

        private void recurpmentListToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MenuChangePassword_Click(object sender, EventArgs e)
        {
            Changepassword a = new Changepassword();
            a.Show();
        }

        private void tOBEARRIVALGOODSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.ToBeArrivalGoods a = new IMPORT_DEPT.ToBeArrivalGoods();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void aWAITINGTOGOODSLANDEDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.AwaitingToGoodsLandding a = new IMPORT_DEPT.AwaitingToGoodsLandding();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void sTANDINGGURToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.ImportEClearanceBillDeposit a = new IMPORT_DEPT.ImportEClearanceBillDeposit();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void cASHBOOKCDRACCOUNTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.CDRAccountBook a = new IMPORT_DEPT.CDRAccountBook();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void sTANDINGGUARANTEEACCOUNTToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
            garment_erp2.IMPORT_DEPT.IMPORTCASHBOOK a = new IMPORT_DEPT.IMPORTCASHBOOK();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void TSButtonLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cDRACCOUNTPROCESSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.IMPORTCLEARANCECDRACCOUNT a = new IMPORT_DEPT.IMPORTCLEARANCECDRACCOUNT();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();

        }

        private void rEFUNDPROCESSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.ImportDepositRefund a = new IMPORT_DEPT.ImportDepositRefund();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
            
        }

        private void cREADITCDRACCOUNTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.CDRACCOUNTCREADIT a = new IMPORT_DEPT.CDRACCOUNTCREADIT();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void iMPORTREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.IMPORTSHIPMENTCLEARLIST a = new IMPORT_DEPT.IMPORTSHIPMENTCLEARLIST();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void iMPORTCLEARANCEDASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.IMPORT_DASHBOARD a = new IMPORT_DEPT.IMPORT_DASHBOARD();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void aCCOUNTDASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.ADMIN.InvoiceRegisterMenu a = new ADMIN.InvoiceRegisterMenu();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void cREADITSTANDINGGURRENTACCOUNTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.CREADITSTANDINGCHG a = new IMPORT_DEPT.CREADITSTANDINGCHG();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void aCCOUNTINVOICEGENERATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.ACCOUNT.accountinvoice a = new ACCOUNT.accountinvoice();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void aCCOUNTINVOICEVIEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.ACCOUNT.ACCOUNT_VIEW a = new ACCOUNT.ACCOUNT_VIEW();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void cUSTOMEINVOICEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.ACCOUNT.customeiteminvoicelist a = new ACCOUNT.customeiteminvoicelist();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void cUSTOMEINVOICEVIEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.ACCOUNT.VIEW_CUSTOMEINVOICE a = new ACCOUNT.VIEW_CUSTOMEINVOICE();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            garment_erp2.ACCOUNT.ReadyToShipGoodsListToMakeInvoice a = new ACCOUNT.ReadyToShipGoodsListToMakeInvoice();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void iNVOICEREGISTERMENUToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.ACCOUNT.INVOICE_REGISTER a = new ACCOUNT.INVOICE_REGISTER();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void aCCOUNTINVOICEREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pOSUMMARYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.PACKING_DEPT.PACKINGSUMMARY a = new PACKING_DEPT.PACKINGSUMMARY();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void aDDPETTYCASHToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.PETTYCASH.s a = new PETTYCASH.s();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void toolStripDropDownButton2_Click(object sender, EventArgs e)
        {

        }

        private void cUSTOMEINVOICEDUTYPAYCHARGESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.ACCOUNT.CustomeDutyChg a = new ACCOUNT.CustomeDutyChg();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();

        }

        private void cRATEBRANDPROFILEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.CreateAccountProfile a = new ADMIN.CreateAccountProfile();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void cUSTOMEINVOICEDUTYPAYCHARGESCONFIRMATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.ACCOUNT.PendingForwarderInvConfirmation a = new ACCOUNT.PendingForwarderInvConfirmation();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void cUSTOMEDUTYCHARGESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.ACCOUNT.DashboardDutyChargesList a = new ACCOUNT.DashboardDutyChargesList();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();

        }

        private void pettyCashReportToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            PETTYCASHREPORT.PETTYCASH.PETTYCASHREPORT a = new PETTYCASHREPORT.PETTYCASH.PETTYCASHREPORT();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();

        }

        private void bOMLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.newbomlist B = new garment_erp2.sample.newbomlist();
            B.Show();
        }

        private void iNVOICEAMENDOPTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.INVOICEAMENDOPTION A = new garment_erp2.ACCOUNT.INVOICEAMENDOPTION();
            A.Show();
        }

        private void tRADINGMASTERIDRAISEDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRADING.GETTRADINGDETAILSBYAPPROVEDoNLY T = new TRADING.GETTRADINGDETAILSBYAPPROVEDoNLY();
            T.Show();
        }

        private void tRADINGPRICECONFIRMATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRADING.tradingconfirmationbyadmin A = new TRADING.tradingconfirmationbyadmin();
            A.Show();
        }

        private void sHORTAGEQTYCNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EMT_DEPT.RETURNGOODS r = new EMT_DEPT.RETURNGOODS();
            r.Show();
        }

        private void tRADINGMASTERIDRAISEDNEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRADING.GenerateMasterbydono R = new TRADING.GenerateMasterbydono();
            R.Show();
        }

        private void pendingApprovalGoodsDeleveryNoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PackingDept.PendingApprovalDeleveryNote A = new PackingDept.PendingApprovalDeleveryNote();
            A.Show();
        }

        private void taxInvoiceGenerateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.ACCOUNT.TaxInvoice a = new ACCOUNT.TaxInvoice();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void toolStripSplitButton1_ButtonClick(object sender, EventArgs e)
        {

        }

        private void Import_Department_Load(object sender, EventArgs e)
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
    }
}
