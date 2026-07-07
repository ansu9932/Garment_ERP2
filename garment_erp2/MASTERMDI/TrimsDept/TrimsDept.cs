using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.MASTERMDI.TrimsDept
{
    public partial class TrimsDept : Form
    {
        private int childFormNumber = 0;

        public TrimsDept()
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

        private void iMPORTCLEARANCEDASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {

            IMPORT_DEPT.FabricGoodsReadyToShip R = new IMPORT_DEPT.FabricGoodsReadyToShip();
            R._CTGMODE = "TRIMS";
            R.Show();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            sample.AddCourier a = new garment_erp2.sample.AddCourier();
            a.MdiParent = this;
            a.Show();
        }

        private void toolStripSplitButton4_ButtonClick(object sender, EventArgs e)
        {

        }

        private void aDDCOURIERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.AddCourier a = new garment_erp2.sample.AddCourier();
            a.MdiParent = this;
            a.Show();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Trims.Addgrv a = new garment_erp2.Trims.Addgrv();
            a.MdiParent = this;
            a.Show();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            TRIMS.grvdetails g = new garment_erp2.TRIMS.grvdetails();
            g.MdiParent = this;
            g.Show();
        }

        private void aDDJOBWORKGRVLSTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.addgrvjobworkd b = new garment_erp2.TRIMS.addgrvjobworkd();
            b.Show();
        }

        private void aCCOUNTINVOICEGENERATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.Trimsorderplacedetails t = new garment_erp2.Trims.Trimsorderplacedetails();
            t.MdiParent = this;
            t.Show();
        }

        private void aCCOUNTINVOICEVIEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.commontrimsorder c = new garment_erp2.TRIMS.commontrimsorder();
            c.MdiParent = this;
            c.Show();
        }

        private void tRIMSSTOCKDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.trimsstockdetails t = new garment_erp2.Trims.trimsstockdetails();
            t.Show();
        }

        private void tRIMSFORCASTPURCHASEORDERVIEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.TRIMSFORCASTORDERLIST T = new garment_erp2.TRIMS.TRIMSFORCASTORDERLIST();
            T.MdiParent = this;
            T.Show();
        }

        private void fABRICREPORTToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            TRIMS.SearchTrimsReport t = new garment_erp2.TRIMS.SearchTrimsReport();
            //t.MdiParent = this;
            t.Show();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            TRIMS.trimsissuedfrombom r = new garment_erp2.TRIMS.trimsissuedfrombom();
            r.MdiParent = this;
            r.Show();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            TRIMS.trimsfactorytofactory t = new garment_erp2.TRIMS.trimsfactorytofactory();
            t.MdiParent = this;
            t.Show();
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            TRIMS.trimsissuedfromstockgoods t = new garment_erp2.TRIMS.trimsissuedfromstockgoods();
            t.MdiParent = this;
            t.Show();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            Trims.RESERVE_TRIMS_FROM_STOCK t = new garment_erp2.Trims.RESERVE_TRIMS_FROM_STOCK();
            t.MdiParent = this;
            t.Show();
        }

        private void tRIMSRESERVEISSUEDDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.RESERVEDSTOCKISSUED r = new garment_erp2.TRIMS.RESERVEDSTOCKISSUED();
            r.MdiParent = this;
            r.Show();
        }

        private void tRIMSISSUEDFROMSTOCKDETAILToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.Trimsissuedfromstock t = new garment_erp2.Trims.Trimsissuedfromstock();
            t.MdiParent = this;
            t.Show();
        }

        private void tRIMSDOLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.dotrimslist d = new garment_erp2.TRIMS.dotrimslist();
            d.MdiParent = this;
            d.Show();
        }

        private void aDDJOBORDERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.addjobcutting j = new garment_erp2.sample.addjobcutting();
            j.MdiParent = this;
            j.Show();
        }

        private void bILLOFMATERIALLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.newbomlist B = new garment_erp2.sample.newbomlist();
            B.Show();
        }

        private void tOBEARRIVALGOODSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.grvdetails g = new garment_erp2.TRIMS.grvdetails();
            g.MdiParent = this;
            g.Show();
        }

        private void jOBWORKSTOCKDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            JOB_WORK.jobworkavailablestock c = new garment_erp2.JOB_WORK.jobworkavailablestock();
            c.Show();

        }

        private void pOSUMMARYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.POWISECUTTING p = new garment_erp2.CUTTING_SECTION.POWISECUTTING();
            p.MdiParent = this;
            p.Show();
        }

        private void fABRICREPORTDATEWISEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PACKING_DEPT.PACKINGSUMMARY psum = new garment_erp2.PACKING_DEPT.PACKINGSUMMARY();
            psum.Show();
        }

        private void aDDPETTYCASHToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PETTYCASH.s C = new garment_erp2.PETTYCASH.s();
            C.Show();
        }

        private void cOURIERDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.courierreport c = new garment_erp2.ACCOUNT.courierreport();
            c.MdiParent = this;
            c.Show();
        }

        private void MenuChangePassword_Click(object sender, EventArgs e)
        {
            Changepassword c = new Changepassword();
            c.MdiParent = this;
            c.Show();

        }
        private void logged_OUT(int p)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var update = (from x in context.registrations
                          where x.regid == p
                          select x).ToList();
            if (update.Count() > 0)
            {
                foreach (App_Code.registration rm in update)
                {
                    rm.logged = "N";
                    rm.codetype = "";
                    context.SubmitChanges();
                }
            }
        }
        private void TSButtonLogout_Click(object sender, EventArgs e)
        {
            logged_OUT(Common.UserID);
            Application.Exit();

        }

        private void TrimsDept_Load(object sender, EventArgs e)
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

        private void cREADITCDRACCOUNTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.Add_Trims_Supplier t = new garment_erp2.Trims.Add_Trims_Supplier();
            t.MdiParent = this;
            t.Show();
        }

        private void tRIMSITEMCREATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.Trimsmasterchart TM = new garment_erp2.TRIMS.Trimsmasterchart();
            TM.MdiParent = this;
            TM.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            logged_OUT(Common.UserID);
            Application.Exit();
        }

        private void iMPORTCLEARANCEDASHBOARDToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.IMPORTSHIPMENTCLEARLIST a = new IMPORT_DEPT.IMPORTSHIPMENTCLEARLIST();
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
            a.Show();
        }

        private void aCCOUNTDASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.SearchTrimsReport t = new garment_erp2.TRIMS.SearchTrimsReport();
            //t.MdiParent = this;
            t.Show();
        }

        private void bUYERORDERLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {

            PRODUCTION.productionplanning p = new garment_erp2.PRODUCTION.productionplanning();
            p._Mode = "ORDERVIEW";
            p.Show();
        }

        private void cREATEBUYERENQUIRYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.BUYERENQUIRYFORM b = new garment_erp2.sample.BUYERENQUIRYFORM();
            //b.MdiParent = this;
            b.Show();
        }

        private void cREATEBOOKINGNOToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void pURCHASEORDERBASEBOOKINGNOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.maintrimsorder a = new garment_erp2.sample.maintrimsorder();
            a.taskmode = "INSERT";
            a.MdiParent = this;
            a.Show();
        }

        private void aDDTRADINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRADING.AddTradingForm T = new TRADING.AddTradingForm();
            T.Show();
        }

        private void aPPROVALLISTOFTRADINGDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRADING.GETTRADINGDETAILSBYAPPROVEDoNLY T = new TRADING.GETTRADINGDETAILSBYAPPROVEDoNLY();
            T.Show();
        }

        private void trimsPaymentProcedureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountPaymentProcess.FabricPaymentProcess.FabricPaymentProcess A = new AccountPaymentProcess.FabricPaymentProcess.FabricPaymentProcess();
            A._RowMaterialType = "TRIMS";
            A.Show();
        }
    }
}
