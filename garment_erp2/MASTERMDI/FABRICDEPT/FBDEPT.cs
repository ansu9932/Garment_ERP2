using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.MASTERMDI.FABRICDEPT
{
    public partial class FBDEPT : Form
    {
        string hostname = null;
        string ipaddress = string.Empty;
        System.Net.IPHostEntry h = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName());

        TabPage tbp = new TabPage();
        public bool NextTab;
        public bool PreviousTab;
        private int xpos = 0, ypos = 0;

        private int childFormNumber = 0;

        public FBDEPT()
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

        private void aDDPETTYCASHToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.PETTYCASH.s a = new PETTYCASH.s();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void cREADITCDRACCOUNTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.addsupplierfabric a = new garment_erp2.fabric.addsupplierfabric();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();

        }

        private void iMPORTCLEARANCEDASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.IMPORTSHIPMENTCLEARLIST a = new IMPORT_DEPT.IMPORTSHIPMENTCLEARLIST();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void aCCOUNTDASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            sample.FABRICREPORTLIST b = new garment_erp2.sample.FABRICREPORTLIST();
            b.MdiParent = this;
            b.WindowState = FormWindowState.Maximized;
            b.Show();

        }

        private void aCCOUNTINVOICEGENERATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.MAINFABRICPURCHASELIST b = new fabric.MAINFABRICPURCHASELIST();
            b.MdiParent = this;
            b.WindowState = FormWindowState.Normal;
            b.Show();
        }

        private void aCCOUNTINVOICEVIEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.commonfabricorder c = new fabric.commonfabricorder();
            c.MdiParent = this;
            c.WindowState = FormWindowState.Maximized;
            c.Show();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            fabric.addcourierdetails a = new garment_erp2.fabric.addcourierdetails();
            a.mode = "INSERT";
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            IMPORT_DEPT.FabricGoodsReadyToShip R = new IMPORT_DEPT.FabricGoodsReadyToShip();
            R._CTGMODE = "FABRIC";
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void tOBEARRIVALGOODSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.grvdetails R = new garment_erp2.fabricstore.grvdetails();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void aWAITINGTOGOODSLANDEDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.pklistdetails R = new garment_erp2.fabricstore.pklistdetails();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void sTOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Admin.Fabric_Availabel R = new garment_erp2.Admin.Fabric_Availabel();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void fABRICSHORTAGELISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.DEBITNOTLIST R = new garment_erp2.fabricstore.DEBITNOTLIST();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void pOSUMMARYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.CREATEDEBITNOTLIST R = new garment_erp2.fabricstore.CREATEDEBITNOTLIST();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            fabric.MAINETFLIST R = new garment_erp2.fabric.MAINETFLIST();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            fabric.FABRICSHOWROOM R = new garment_erp2.fabric.FABRICSHOWROOM();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void fABRICSAMPLELENGTHToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.PENDINGSAMPLELENGTHLIST R = new sample.PENDINGSAMPLELENGTHLIST();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            sample.fabricdevelopmentchartlist R = new garment_erp2.sample.fabricdevelopmentchartlist();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            fabric.fabricnewcollection R = new fabric.fabricnewcollection();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void fABRICREPORTDATEWISEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.itemwiseinwordreport R = new garment_erp2.ADMIN.itemwiseinwordreport();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void fABRICREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.FabricReport R = new garment_erp2.ADMIN.FabricReport();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            sample.BUYERENQUIRYFORM R = new garment_erp2.sample.BUYERENQUIRYFORM();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void fABRICBARCODEPRINTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.FabricBarcodeStickerPrint R = new fabric.FabricBarcodeStickerPrint();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            fabric.addcourierdetails a = new garment_erp2.fabric.addcourierdetails();
            a.mode = "INSERT";
            a.MdiParent = this;
            a.Show();
        }

        private void toolStripDropDownButton3_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSplitButton3_ButtonClick(object sender, EventArgs e)
        {

        }

        private void toolStripDropDownButton2_Click(object sender, EventArgs e)
        {

        }

        private void TSButtonHome_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSplitButton6_ButtonClick(object sender, EventArgs e)
        {

        }

        private void toolStripSplitButton2_ButtonClick(object sender, EventArgs e)
        {

        }

        private void MenuChangePassword_Click(object sender, EventArgs e)
        {
            Changepassword c = new Changepassword();
            c.MdiParent = this;
            c.Show();
        }

        private void TSButtonLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void fABRICToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fABRICREPORTToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Admin.Fabric_Availabel R = new garment_erp2.Admin.Fabric_Availabel();
            R.MdiParent = this;
            R.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void fABRICPAYMENTPROCESSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountPaymentProcess.FabricPaymentProcess.FabricPaymentProcess A = new AccountPaymentProcess.FabricPaymentProcess.FabricPaymentProcess();
            A._RowMaterialType = "FABRIC";
            A.Show();
        }

        private void FBDEPT_Load(object sender, EventArgs e)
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
    }
}
