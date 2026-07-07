using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.Media;
using System.Data.SqlClient;
using garment_erp2.fabric;

namespace garment_erp2
{
    public partial class MASTERPAGE : Form
    {
        //ActivityMonitor.ActivityMonitor _am = new ActivityMonitor.ActivityMonitor();
        string hostname = null;
        string ipaddress = string.Empty;
        System.Net.IPHostEntry h = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName());

        TabPage tbp = new TabPage();
        public bool NextTab;
        public bool PreviousTab;
        private int xpos = 0, ypos = 0;

        private int childFormNumber = 0;

        public MASTERPAGE()
        {
            InitializeComponent();

            ToolStripMenuItem lpoPrintMenuItem = new ToolStripMenuItem("LPO PRINT");
            lpoPrintMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.P;
            lpoPrintMenuItem.Click += fABRICORDERDETAILSToolStripMenuItem_Click;
            fABRICBOOKINGLISTToolStripMenuItem.DropDownItems.Add(lpoPrintMenuItem);

            //_am.WarningMinutes = 2;
            //_am.MaxMinutesIdle = 1;
            //   _am.Idle += new EventHandler(am_Idle);
            //activityMonitorBindingSource.DataSource = _am;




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
        private void GetMachineName()
        {

            //string[] cmdArgs = System.Environment.GetCommandLineArgs();
            //if ((cmdArgs != null) && (cmdArgs.Length > 1))
            //{ this.machineName = cmdArgs[1]; }
        }
        public void assign_merch()
        {
            sAMPLEPROCESSToolStripMenuItem.Enabled = false;

            tRIMSORDERPLACEDETAILSToolStripMenuItem.Enabled = false;
            cOMMONTRIMSORDERToolStripMenuItem.Enabled = false;
            fABRICBOOKINGLISTToolStripMenuItem.Enabled = false;
            aDDFABRICSUPPLIERToolStripMenuItem.Enabled = false;
            cOURIERToolStripMenuItem.Enabled = false;
            //fABRICToolStripMenuItem2.Enabled = false;
            fABRICISSUEDSECTIONToolStripMenuItem.Enabled = false;
            fABRICPACKINGLISTUPLOADINGToolStripMenuItem.Enabled = false;
            fABRICGENERATEGRVNOToolStripMenuItem.Enabled = false;
            uPDATESTOCKMANAGEToolStripMenuItem.Enabled = false;
            fABRICGOODSINSPECTIONToolStripMenuItem.Enabled = false;
            fABIRCFACTORYTOFACTORYREPORTToolStripMenuItem.Enabled = false;
            fABRICRESERVEDFROMSTOCKDETAILSToolStripMenuItem.Enabled = true;
            fABRICDEBITNOTELISTToolStripMenuItem.Enabled = false;
            fABRICDEBITNOTELISTToolStripMenuItem1.Enabled = false;
            fABRICETFNOGENERATEToolStripMenuItem.Enabled = false;
            tRIMSCOMMONSTOCKDETAILSToolStripMenuItem.Enabled = false;
            tRIMSREPORTToolStripMenuItem.Enabled = false;
            tRIMSISSUEDFROMBOMLISTToolStripMenuItem1.Enabled = false;
            tRIMSOLDSTOCKUPLOADINGToolStripMenuItem2.Enabled = false;
            aDDGRVToolStripMenuItem2.Enabled = false;
            gRVLISTToolStripMenuItem.Enabled = false;
            uPDATEGRVDETAILSToolStripMenuItem3.Enabled = false;
            tRIMSRESERVEBYMERCHToolStripMenuItem2.Enabled = false;
            tRIMSISSUEDFROMSTOCKDETAILSToolStripMenuItem2.Enabled = false;
            tRIMSISSUEDFACTORYTOFACTORYLISTToolStripMenuItem.Enabled = false;
            tRIMSCOMMONSTOCKDETAILSToolStripMenuItem.Enabled = false;
            fABRICRESERVEDFROMSTOCKDETAILSToolStripMenuItem.Enabled = true;
            //fABRICToolStripMenuItem2.Enabled = true;
            //Trims.RESERVE_TRIMS_FROM_STOCK t = new garment_erp2.Trims.RESERVE_TRIMS_FROM_STOCK();
            //tRIMSRESERVEBYMERCHToolStripMenuItem2.Enabled = fabric;
        }

        //private string string1 = "Welcome";
        //private string string2 = "Hello World";
        //private Timer timer = new Timer();
        //public Form1()
        //{
        //    InitializeComponent();
        //    timer.Interval = 3000;
        //    timer.Tick += (sender, args) =>
        //                      {
        //                          if (label1.Text == string1)
        //                              label1.Text = string2;
        //                          else
        //                              label1.Text = string1;
        //                      };
        //    timer.Start();
        //}


        private void MASTERPAGE_Load(object sender, EventArgs e)
        {
            pENDINGREQUISITINLISTMACHINERYToolStripMenuItem.Visible = false;
            pENDINGREQUISITIONLISTToolStripMenuItem.Visible = false;
            pAYMENTFORREQUISITIONLISTToolStripMenuItem.Visible = false;
            gENERATEREQUISIONLISTNUMBERToolStripMenuItem.Visible = false;

            try
            {
                //timer2.Start();
                ipaddress = (((IPAddress)h.AddressList.GetValue(0)).ToString());
                hostname = Dns.GetHostName();
                string username = Environment.UserName;

                notifyIcon1.ShowBalloonTip(2000, " EURO TROUSER ", "Welcome, " + Common.Username1 + "  COMPUTER NAME " + hostname + " !", ToolTipIcon.Info);

                notifyIcon1.Visible = true;
                //timer1.Enabled = true;

                if (Common.Username1.ToString() != "" && Common.Username1.ToString() != null)
                {
                    this.Text = "ERP System ::    " + "   EURO TROUSER MFG.CO. FZC    " + "    [Logged in user -  " + Common.Username1.ToString() + ",    DEPARTMENT  -   " + Common.department + "   , DATE-   " + DateTime.Now.ToString("dd/MMM/yyyy") + "  ]";

                    xpos = label1.Location.X;
                    ypos = label1.Location.Y;
                    timer2.Start();
                }
                else
                { this.Text = "ERP System"; }

                //assign_merch();
                bOOKINGCONFIRMATIONToolStripMenuItem.Visible = true;
                tmr_enquiry.Enabled = false;
                tmr_enquiry.Stop();
                tmrunapprovedlpolist.Enabled = false;
                tmrunapprovedlpolist.Stop();
                cONFIRMATIONToolStripMenuItem.Visible = false;
                if (Common.department == "ADMIN DEPT1")
                {
                    cONFIRMATIONToolStripMenuItem.Visible = true;
                }
                if (Common.department == "ADMIN DEPT")
                {
                    tmr_enquiry.Enabled = true;
                    tmr_enquiry.Start();

                    pENDINGREQUISITINLISTMACHINERYToolStripMenuItem.Visible = true;
                    pENDINGREQUISITIONLISTToolStripMenuItem.Visible = true;
                    iNVOICEPRICECONFIRMATIONToolStripMenuItem.Visible = true;
                    pOWISEPCSRATECONFIRMATIONToolStripMenuItem.Visible = true;
                    tmr_pettycash.Enabled = true;
                    tmr_pettycash.Start();
                    cONFIRMATIONToolStripMenuItem.Visible = true;
                    //TMRDEVELOPMENT.Enabled = true;
                    //TMRDEVELOPMENT.Start();

                }

                if (Common.department == "FABRIC DEPT")
                {
                    assign_merch(); bOOKINGCONFIRMATIONToolStripMenuItem.Visible = false;
                    GETLOCKSTYLE();
                    tRIMSRESERVEBYMERCHToolStripMenuItem2.Enabled = true;
                    TMRDEVELOPMENT.Enabled = true;
                    TMRDEVELOPMENT.Start();

                }
                if (Common.department == "MARCHANT")
                {
                    assign_merch(); bOOKINGCONFIRMATIONToolStripMenuItem.Visible = false;
                    GETLOCKSTYLE();
                    tRIMSRESERVEBYMERCHToolStripMenuItem2.Enabled = true;

                    //TMRDEVELOPMENT.Enabled = true;
                    //TMRDEVELOPMENT.Start();

                }
                if (Common.department == "TRIMS STORE")
                {
                    disableallright();
                    bOOKINGCONFIRMATIONToolStripMenuItem.Visible = false;
                    uPDATECMVLAUEToolStripMenuItem.Visible = false;
                    uPDATECMVLAUEToolStripMenuItem.Visible = false;
                    cUTTINGSECTIONToolStripMenuItem.Visible = false;
                    tmrunapprovedlpolist.Enabled = true;
                    tmrunapprovedlpolist.ToString();

                    //aDDMARKERPLANNINGToolStripMenuItem.Visible = false;
                    //mARKERPLANNINGDETAILSToolStripMenuItem.Visible = false;
                    //aDDPACKINGLISTToolStripMenuItem.Visible = false;
                    nEWMARKERPLToolStripMenuItem.Visible = false;
                    cREATEMARKERPLANNINGToolStripMenuItem.Visible = false;
                    fABRICCUTTINGLAYWISEToolStripMenuItem.Visible = false;
                    bUYERToolStripMenuItem.Visible = false;
                    fABRICToolStripMenuItem1.Visible = false;
                    tRIMSORDERDETAILSToolStripMenuItem2.Visible = false;
                    //uPLOADINGToolStripMenuItem.Visible = false;
                    pODETAILSToolStripMenuItem3.Visible = false;
                    rEPORTToolStripMenuItem.Visible = false;
                    sIZEToolStripMenuItem.Visible = false;
                    sAMPLECHARTToolStripMenuItem.Visible = false;
                    tRIMSSTORESECTIONToolStripMenuItem.Visible = false;
                    aDDFABRICCATEGORYNAMEToolStripMenuItem.Visible = false;
                    aDDFABRICSUBCATEGORYNAMEToolStripMenuItem.Visible = false;
                    aDDCOMPOSITIONToolStripMenuItem.Visible = false;
                    aDDToolStripMenuItem2.Visible = false;

                    aDDFABRICPRODUCTTYPEToolStripMenuItem.Visible = false;
                    aDDSHADREFERENCENAMEToolStripMenuItem.Visible = false;
                    cOMMONPURCHASEORDERToolStripMenuItem.Visible = false;

                    lANDMARKSIZEBREAKDOWNToolStripMenuItem.Visible = false;
                    uSERACCOUNTALLOCATIONToolStripMenuItem.Visible = false;
                    aDDToolStripMenuItem3.Visible = false;
                    aDDBUYERPROFILEToolStripMenuItem.Visible = false;
                    aCCOUNTCOURIERADDToolStripMenuItem.Visible = false;
                    aDDTRIMSITEMNUMBERToolStripMenuItem.Visible = false;
                    fABRICToolStripMenuItem1.Visible = false;
                    tRIMSORDERDETAILSToolStripMenuItem2.Visible = true;
                    tRIMSSTORESECTIONToolStripMenuItem.Visible = true;
                    cOMMONTRIMSORDERToolStripMenuItem.Enabled = false;
                    tRIMSORDERPLACEDETAILSToolStripMenuItem.Enabled = false;
                    pODETAILSToolStripMenuItem3.Visible = true;
                    //pURCHASEORDERToolStripMenuItem1.Visible = false;
                    pOCONTROLCHARTToolStripMenuItem.Visible = false;
                    nEWPOCONTROLCHARTToolStripMenuItem.Visible = false;
                    generatePackingLisToolStripMenuItem.Visible = false;
                    uPDATEPACKQTYToolStripMenuItem.Visible = false;
                    pOISSUEDDETAILSToolStripMenuItem.Visible = false;
                    pODETAILSToolStripMenuItem4.Visible = true;
                    cuttingReportToolStripMenuItem.Visible = true;
                    pACKINGSUMMARYToolStripMenuItem.Visible = true;
                    rEPORTToolStripMenuItem.Visible = true;
                    pACKINGSUMMARYToolStripMenuItem.Visible = true;
                    mENUALCUTTINGANDPACKINGUPDATEToolStripMenuItem.Visible = false;
                    bOOKINGCONFIRMATIONToolStripMenuItem.Visible = false;
                    tAGGINGVIEWToolStripMenuItem.Visible = false;
                    aCCOUNTINVOICEToolStripMenuItem.Visible = false;
                    eMTPAYMENTToolStripMenuItem.Visible = false;
                    eMTSTOCKToolStripMenuItem.Visible = false;
                    sEWINGLINEREPORTToolStripMenuItem.Visible = false;
                    pACKINGLISTREPORTToolStripMenuItem.Visible = false;
                    nEWFABRICREPORTToolStripMenuItem.Visible = false;
                    fABRICREPORTToolStripMenuItem1.Visible = false;
                    cuttingReportToolStripMenuItem.Visible = false;
                    fABRICINWORDREPORTToolStripMenuItem.Visible = false;
                    //mASTERBRIEFDETAILSToolStripMenuItem.Visible = false;
                    cOURIERREPORToolStripMenuItem.Visible = false;
                    dEVELOPMENTREPORTToolStripMenuItem.Visible = false;
                    sAMPLECHARTREPORTToolStripMenuItem.Visible = false;
                    nEWCOLLECTIONREPORTToolStripMenuItem.Visible = false;
                    cUTTINGSECTIONToolStripMenuItem.Visible = true;
                    cUTTINGPARTYWISELISTToolStripMenuItem.Visible = true;
                    aboutToolStripMenuItem.Visible = false;
                    eMTSTOCKREPORTToolStripMenuItem.Visible = false;

                    iNVOICEAMENDOPTIONToolStripMenuItem.Visible = false;
                    bOOKINGCONFIRMATIONToolStripMenuItem.Visible = false;
                    nEWMARKERPLToolStripMenuItem.Visible = false;
                    eMTINVOICEGENERATEToolStripMenuItem.Visible = false;
                    sHIPMENTLISTToolStripMenuItem.Visible = false;
                    eMTSTOCKREPORTToolStripMenuItem.Visible = false;
                }

                if (Common.department == "SAMPL")
                {
                    sAMPLEPROCESSToolStripMenuItem.Enabled = true;
                    bOOKINGCONFIRMATIONToolStripMenuItem.Visible = false;
                }
                if (Common.department == "CUTTING DEPT")
                {
                    //aDDMARKERPLANNINGToolStripMenuItem.Visible = true;
                    //mARKERPLANNINGDETAILSToolStripMenuItem.Visible = true;
                    //aDDPACKINGLISTToolStripMenuItem.Visible = true;
                    nEWMARKERPLToolStripMenuItem.Visible = true;
                    cREATEMARKERPLANNINGToolStripMenuItem.Visible = true;
                    fABRICCUTTINGLAYWISEToolStripMenuItem.Visible = true;
                    bUYERToolStripMenuItem.Visible = false;
                    fABRICToolStripMenuItem1.Visible = false;
                    tRIMSORDERDETAILSToolStripMenuItem2.Visible = false;
                    //uPLOADINGToolStripMenuItem.Visible = false;
                    pODETAILSToolStripMenuItem3.Visible = false;
                    rEPORTToolStripMenuItem.Visible = false;
                    sIZEToolStripMenuItem.Visible = false;
                    sAMPLECHARTToolStripMenuItem.Visible = false;
                    tRIMSSTORESECTIONToolStripMenuItem.Visible = false;
                    aDDFABRICCATEGORYNAMEToolStripMenuItem.Visible = false;
                    aDDFABRICSUBCATEGORYNAMEToolStripMenuItem.Visible = false;
                    aDDCOMPOSITIONToolStripMenuItem.Visible = false;
                    aDDToolStripMenuItem2.Visible = false;
                    bOOKINGCONFIRMATIONToolStripMenuItem.Visible = false;
                    aDDFABRICPRODUCTTYPEToolStripMenuItem.Visible = false;
                    aDDSHADREFERENCENAMEToolStripMenuItem.Visible = false;
                    cOMMONPURCHASEORDERToolStripMenuItem.Visible = false;

                    lANDMARKSIZEBREAKDOWNToolStripMenuItem.Visible = false;
                    uSERACCOUNTALLOCATIONToolStripMenuItem.Visible = false;
                    aDDToolStripMenuItem3.Visible = false;
                    aDDBUYERPROFILEToolStripMenuItem.Visible = false;
                    aCCOUNTCOURIERADDToolStripMenuItem.Visible = false;
                    aDDTRIMSITEMNUMBERToolStripMenuItem.Visible = false;

                    pODETAILSToolStripMenuItem3.Visible = true;
                    //pURCHASEORDERToolStripMenuItem1.Visible = false;
                    pOCONTROLCHARTToolStripMenuItem.Visible = false;
                    nEWPOCONTROLCHARTToolStripMenuItem.Visible = false;
                    generatePackingLisToolStripMenuItem.Visible = false;
                    uPDATEPACKQTYToolStripMenuItem.Visible = false;
                    pOISSUEDDETAILSToolStripMenuItem.Visible = false;
                    pODETAILSToolStripMenuItem4.Visible = true;
                    pACKINGSUMMARYToolStripMenuItem.Visible = true;
                }

                if (Common.department == "PRODUCTION MANAGER")
                {

                    lAYERWISEQTYUPDATEToolStripMenuItem.Visible = true;
                    //aDDMARKERPLANNINGToolStripMenuItem.Visible = false;
                    //mARKERPLANNINGDETAILSToolStripMenuItem.Visible = false;
                    //aDDPACKINGLISTToolStripMenuItem.Visible = true;
                    nEWMARKERPLToolStripMenuItem.Visible = true;
                    cREATEMARKERPLANNINGToolStripMenuItem.Visible = true;
                    fABRICCUTTINGLAYWISEToolStripMenuItem.Visible = true;
                    bUYERToolStripMenuItem.Visible = false;
                    fABRICToolStripMenuItem1.Visible = false;
                    tRIMSORDERDETAILSToolStripMenuItem2.Visible = false;
                    //uPLOADINGToolStripMenuItem.Visible = false;
                    pODETAILSToolStripMenuItem3.Visible = false;
                    rEPORTToolStripMenuItem.Visible = false;
                    sIZEToolStripMenuItem.Visible = false;
                    sAMPLECHARTToolStripMenuItem.Visible = false;
                    tRIMSSTORESECTIONToolStripMenuItem.Visible = false;
                    aDDFABRICCATEGORYNAMEToolStripMenuItem.Visible = false;
                    aDDFABRICSUBCATEGORYNAMEToolStripMenuItem.Visible = false;
                    aDDCOMPOSITIONToolStripMenuItem.Visible = false;
                    aDDToolStripMenuItem2.Visible = false;
                    bOOKINGCONFIRMATIONToolStripMenuItem.Visible = false;
                    aDDFABRICPRODUCTTYPEToolStripMenuItem.Visible = false;
                    aDDSHADREFERENCENAMEToolStripMenuItem.Visible = false;
                    cOMMONPURCHASEORDERToolStripMenuItem.Visible = false;

                    lANDMARKSIZEBREAKDOWNToolStripMenuItem.Visible = false;
                    uSERACCOUNTALLOCATIONToolStripMenuItem.Visible = false;
                    aDDToolStripMenuItem3.Visible = false;
                    aDDBUYERPROFILEToolStripMenuItem.Visible = false;
                    aCCOUNTCOURIERADDToolStripMenuItem.Visible = false;
                    aDDTRIMSITEMNUMBERToolStripMenuItem.Visible = false;

                    pODETAILSToolStripMenuItem3.Visible = true;
                    //pURCHASEORDERToolStripMenuItem1.Visible = false;
                    pOCONTROLCHARTToolStripMenuItem.Visible = false;
                    nEWPOCONTROLCHARTToolStripMenuItem.Visible = false;
                    generatePackingLisToolStripMenuItem.Visible = false;
                    uPDATEPACKQTYToolStripMenuItem.Visible = false;
                    pOISSUEDDETAILSToolStripMenuItem.Visible = true;
                    pODETAILSToolStripMenuItem4.Visible = true;

                    cuttingReportToolStripMenuItem.Visible = true;

                    fABRICREPORTToolStripMenuItem1.Visible = true;

                    pACKINGSUMMARYToolStripMenuItem.Visible = true;
                    cUSTOMECLEARToolStripMenuItem.Visible = true;
                    generatePackingLisToolStripMenuItem.Visible = true;
                    lAYERWISEQTYUPDATEToolStripMenuItem.Visible = true;
                    pACKINGSUMMARYToolStripMenuItem.Visible = true;
                    fABRICISSUEDVOUCHERToolStripMenuItem.Visible = true;
                    nEWMARKERPLToolStripMenuItem.Visible = false;
                    fABRICToolStripMenuItem1.Visible = true;
                    rEPORTToolStripMenuItem.Visible = true;
                }
                if (Common.department == "FABRIC STORE-ugf")
                {
                    disableallright();

                }
                if (Common.department.ToUpper() == "CUSTOM")
                {
                    mASTERToolStripMenuItem2.Visible = true;
                    fABRICToolStripMenuItem1.Visible = false;
                    tRIMSORDERDETAILSToolStripMenuItem2.Visible = false;
                    tRIMSSTORESECTIONToolStripMenuItem.Visible = false;
                    //uPLOADINGToolStripMenuItem.Visible = false;

                    pODETAILSToolStripMenuItem3.Visible = false;
                    rEPORTToolStripMenuItem.Visible = false;
                    sIZEToolStripMenuItem.Visible = false;
                    sAMPLECHARTToolStripMenuItem.Visible = false;
                    bUYERToolStripMenuItem.Visible = false;
                    cUTTINGSECTIONToolStripMenuItem.Visible = false;

                    aDDFABRICCATEGORYNAMEToolStripMenuItem.Visible = false;
                    aDDFABRICSUBCATEGORYNAMEToolStripMenuItem.Visible = false;
                    aDDCOMPOSITIONToolStripMenuItem.Visible = false;
                    aDDToolStripMenuItem2.Visible = false;
                    aDDFABRICPRODUCTTYPEToolStripMenuItem.Visible = false;
                    aDDSHADREFERENCENAMEToolStripMenuItem.Visible = false;
                    cOMMONPURCHASEORDERToolStripMenuItem.Visible = false;
                    lANDMARKSIZEBREAKDOWNToolStripMenuItem.Visible = false;
                    uSERACCOUNTALLOCATIONToolStripMenuItem.Visible = false;
                    aDDToolStripMenuItem3.Visible = false;
                    aDDBUYERPROFILEToolStripMenuItem.Visible = false;
                    mASTERUPDATEPOSIZEToolStripMenuItem.Visible = false;
                    aCCOUNTCOURIERADDToolStripMenuItem.Visible = false;
                    aDDTRIMSITEMNUMBERToolStripMenuItem.Visible = false;
                    uPDATECMVLAUEToolStripMenuItem.Visible = false;
                    aDDPORTOFLOADINGToolStripMenuItem.Visible = false;
                    aDDPRODUCTIONOPERATIONToolStripMenuItem.Visible = false;
                    cUSTOMECLEARToolStripMenuItem.Visible = true;

                }
                if (Common.department.ToUpper() == "PACKING DEPT")
                {
                    disableallright();
                    cUTTINGSECTIONToolStripMenuItem.Visible = true;
                    fABRICToolStripMenuItem1.Visible = true;
                    bUYERToolStripMenuItem.Visible = true;
                    generatePackingLisToolStripMenuItem.Visible = true;
                    pODETAILSToolStripMenuItem4.Visible = true;
                    bOMUPDATEToolStripMenuItem.Visible = true;
                    pACKINGSUMMARYToolStripMenuItem.Visible = true;
                }
                if (Common.department.ToUpper() == "ACCOUNT")
                {
                    disableallright();
                    cUTTINGSECTIONToolStripMenuItem.Visible = true;
                    fABRICToolStripMenuItem1.Visible = true;
                    bUYERToolStripMenuItem.Visible = true;
                    generatePackingLisToolStripMenuItem.Visible = true;
                    pODETAILSToolStripMenuItem4.Visible = true;
                    bOMUPDATEToolStripMenuItem.Visible = true;
                    pACKINGSUMMARYToolStripMenuItem.Visible = true;
                    pAYMENTFORREQUISITIONLISTToolStripMenuItem.Visible = true;
                    pENDINGREQUISITINLISTMACHINERYToolStripMenuItem.Visible = false;
                    pENDINGREQUISITIONLISTToolStripMenuItem.Visible = false;

                }
                if (Common.department.ToUpper() == "ACCOUNT1")
                {
                    //disableallright();
                    cUTTINGSECTIONToolStripMenuItem.Visible = true;
                    fABRICToolStripMenuItem1.Visible = true;
                    bUYERToolStripMenuItem.Visible = true;
                    generatePackingLisToolStripMenuItem.Visible = true;
                    pODETAILSToolStripMenuItem4.Visible = true;
                    bOMUPDATEToolStripMenuItem.Visible = true;
                    pACKINGSUMMARYToolStripMenuItem.Visible = true;
                    pAYMENTFORREQUISITIONLISTToolStripMenuItem.Visible = true;
                    pENDINGREQUISITINLISTMACHINERYToolStripMenuItem.Visible = false;


                    pENDINGREQUISITIONLISTToolStripMenuItem.Visible = true;
                    pAYMENTFORREQUISITIONLISTToolStripMenuItem.Visible = true;
                    gENERATEREQUISIONLISTNUMBERToolStripMenuItem.Visible = true;

                }
                if (Common.department.ToUpper() == "ACCOUNT CASHIER")
                {
                    disableallright();
                    cUTTINGSECTIONToolStripMenuItem.Visible = false;
                    fABRICToolStripMenuItem1.Visible = false;
                    bUYERToolStripMenuItem.Visible = false;
                    generatePackingLisToolStripMenuItem.Visible = true;
                    pODETAILSToolStripMenuItem4.Visible = false;
                    bOMUPDATEToolStripMenuItem.Visible = false;
                    pACKINGSUMMARYToolStripMenuItem.Visible = false;
                    pAYMENTFORREQUISITIONLISTToolStripMenuItem.Visible = false;

                    pENDINGREQUISITINLISTMACHINERYToolStripMenuItem.Visible = false;
                    pENDINGREQUISITIONLISTToolStripMenuItem.Visible = false;
                    gENERATEREQUISIONLISTNUMBERToolStripMenuItem.Visible = true;

                    tmr_pettycash.Enabled = true;
                    tmr_pettycash.Start();


                }
                if (Common.department.ToUpper() == "EXPORT DEPARTMENT")
                {
                    disableallright();
                    aCCOUNTINVOICEToolStripMenuItem.Visible = true;
                    vIEWToolStripMenuItem.Visible = true;
                    cHECKLISTMENUToolStripMenuItem.Visible = true;
                    rEPORTToolStripMenuItem.Visible = true;
                }

                //BAL_Userdetails baluser = new BAL_Userdetails();
                //DataTable dtright = new DataTable();
                //dtright = baluser.menuright("menuerightlistbyrole", Common.roleid);
                //if (dtright.Rows.Count > 0)
                //{

                //    for (Int32 _m = 0; _m < dtright.Rows.Count; _m++)
                //    {
                //        MenuStrip m = new MenuStrip();


                //        string _getmenu = string.Empty;
                //        _getmenu = dtright.Rows[_m][1].ToString();
                //        m.Items.Add(_getmenu);

                //    }
                //}

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public void disableallright()
        {
            aDDFABRICCATEGORYNAMEToolStripMenuItem.Visible = false;
            aDDFABRICSUBCATEGORYNAMEToolStripMenuItem.Visible = false;
            aDDCOMPOSITIONToolStripMenuItem.Visible = false;
            aDDToolStripMenuItem2.Visible = false;

            aDDFABRICPRODUCTTYPEToolStripMenuItem.Visible = false;
            aDDSHADREFERENCENAMEToolStripMenuItem.Visible = false;
            cOMMONPURCHASEORDERToolStripMenuItem.Visible = false;
            lANDMARKSIZEBREAKDOWNToolStripMenuItem.Visible = false;
            uSERACCOUNTALLOCATIONToolStripMenuItem.Visible = false;

            aDDToolStripMenuItem3.Visible = false;
            aDDBUYERPROFILEToolStripMenuItem.Visible = false;
            mASTERUPDATEPOSIZEToolStripMenuItem.Visible = false;
            aCCOUNTCOURIERADDToolStripMenuItem.Visible = false;
            aDDTRIMSITEMNUMBERToolStripMenuItem.Visible = false;
            uPDATECMVLAUEToolStripMenuItem.Visible = false;
            aDDPORTOFLOADINGToolStripMenuItem.Visible = false;
            cUSTOMECLEARToolStripMenuItem.Visible = false;
            aDDPRODUCTIONOPERATIONToolStripMenuItem.Visible = false;
            fABRICBOOKINGLISTToolStripMenuItem.Visible = false;
            bULKPROCESSToolStripMenuItem.Visible = false;
            aDDFABRICSUPPLIERToolStripMenuItem.Visible = false;
            cOURIERToolStripMenuItem.Visible = false;

            fABRICHISTRYToolStripMenuItem1.Visible = false;
            fABRICGRVDETAILSToolStripMenuItem2.Visible = false;
            uPDATESTOCKMANAGEToolStripMenuItem.Visible = false;
            fABRICGOODSINSPECTIONToolStripMenuItem.Visible = false;
            fABRICDEBITNOTELISTToolStripMenuItem.Visible = false;
            fABRICDEBITNOTELISTToolStripMenuItem1.Visible = false;
            fABRICISSUEDVOUCHERToolStripMenuItem.Visible = false;
            fABRICSHOWROOMDETAILSToolStripMenuItem.Visible = false;
            fABRICETFNOGENERATEToolStripMenuItem.Visible = false;
            tRIMSORDERDETAILSToolStripMenuItem2.Visible = false;
            tRIMSSTORESECTIONToolStripMenuItem.Visible = false;

            //uPLOADINGToolStripMenuItem.Visible = false;
            pOCONTROLCHARTToolStripMenuItem.Visible = false;
            pOISSUEDDETAILSToolStripMenuItem.Visible = false;
            nEWPOCONTROLCHARTToolStripMenuItem.Visible = false;
            generatePackingLisToolStripMenuItem.Visible = false;
            uPDATEPACKQTYToolStripMenuItem.Visible = false;
            pRODUCTIONPLANNINGToolStripMenuItem.Visible = false;
            bRANDWISEPACKINGLISTToolStripMenuItem.Visible = false;
            packqtyupdateToolStripMenuItem.Visible = false;
            bOMREPORTToolStripMenuItem.Visible = false;
            iMPORTPLANNINGToolStripMenuItem.Visible = false;
            bOOKINGCONFIRMATIONToolStripMenuItem.Visible = false;
            lAYERWISEQTYUPDATEToolStripMenuItem.Visible = false;
            sEWINGLINELAYERToolStripMenuItem.Visible = false;
            rEPORTToolStripMenuItem.Visible = false;
            sIZEToolStripMenuItem.Visible = false;
            sAMPLECHARTToolStripMenuItem.Visible = false;
            bUYERToolStripMenuItem.Visible = false;
            cUTTINGSECTIONToolStripMenuItem.Visible = false;
        }
        private void GETLOCKSTYLE()
        {
            LOCKBOMLIST l = new LOCKBOMLIST();
            l.StartPosition = FormStartPosition.CenterScreen;
            l.WindowState = FormWindowState.Normal;
            l.Show();


        }

        private void aDDGRVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.Addgrv l = new Trims.Addgrv();
            l.MdiParent = this;
            l.Show();

            //Performa_InvoiceList1 l = new Performa_InvoiceList1();
            //l.MdiParent = this;
            //l.Show();

        }

        private void gRVDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void aDDFABRICSUPPLIERNAMEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.addsupplierfabric f = new fabric.addsupplierfabric();
            f.MdiParent = this;
            f.Show();
        }

        private void eXITToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pODETAILSToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            PRODUCTION.PODETAILS p = new PRODUCTION.PODETAILS();
            p.MdiParent = this;
            p.Show();
        }

        private void tRIMSORDERDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.Trimsorderplacedetails ts = new Trims.Trimsorderplacedetails();
            ts.MdiParent = this;
            ts.Show();
        }

        private void tRIMSRESERVEBYMERCHToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.RESERVE_TRIMS_FROM_STOCK ts = new Trims.RESERVE_TRIMS_FROM_STOCK();
            ts.MdiParent = this;
            ts.Show();

        }

        private void tRIMSOLDSTOCKUPLOADINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.trimsolduploadstock ts = new Trims.trimsolduploadstock();
            ts.MdiParent = this;
            ts.Show();

        }

        private void tRIMSINVOICEUPLOADINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.trimsinvoiceupload ts = new Trims.trimsinvoiceupload();
            ts.MdiParent = this;
            ts.Show();


        }

        private void mASTERToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dEMOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //TRIMS.BOOKINGDETAILS ts = new garment_erp2.TRIMS.BOOKINGDETAILS();
            ////fabric.demo ts = new fabric.demo();
            //ts.MdiParent = this;
            //ts.Show();
        }

        private void cOMMONSTOCKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.commonfabricorder c = new fabric.commonfabricorder();
            c.MdiParent = this;
            c.Show();
        }

        private void tRIMSSTOCKDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.trimsstockdetails ts = new Trims.trimsstockdetails();
            ts.MdiParent = this;
            ts.Show();
        }

        private void uPDATEGRVDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void uPDATEGRVDETAILSToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            TRIMS.grvdetails ts = new garment_erp2.TRIMS.grvdetails();
            ts.MdiParent = this;
            ts.Show();

        }

        private void fABRICSTOCKDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {


        }

        private void pURCHASEORDERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.purchaseorder p = new garment_erp2.sample.purchaseorder();
            p.MdiParent = this;
            p.Show();
        }

        private void menuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (e.CloseReason == CloseReason.WindowsShutDown) return;

            // Confirm user wants to close
            switch (MessageBox.Show(this, "Are you sure you want to close?", "Closing", MessageBoxButtons.YesNo))
            {
                case DialogResult.No:
                    e.Cancel = true;
                    break;
                default:
                    logged_OUT(Common.UserID);
                    break;
            }
        }
        private void logged_OUT(int p)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext(
    @"Data Source=172.16.2.21,1433;Initial Catalog=trouser;User ID=erp_client;Password=Q7#mR2_vL9@pX4sK");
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
        private void lOGINToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Form1 f = new Form1();
            f.Show();
            this.Close();


        }

        private void MASTERPAGE_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { this.Close(); }
            else if (e.KeyCode == Keys.F2)
            {
                Trims.trimsstockdetails t = new garment_erp2.Trims.trimsstockdetails();
                t.MdiParent = this;
                t.Show();
            }
            else if (e.KeyCode == Keys.F1)
            {
                Trims.Trimsorderplacedetails ts = new Trims.Trimsorderplacedetails();
                ts.MdiParent = this;
                ts.Show();
            }
        }

        private void MASTERPAGE_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
        private void addBookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.buyerorder b = new garment_erp2.sample.buyerorder();
            b.MdiParent = this;
            b.Show();

        }

        private void bOOKINGLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.bookinglist b = new garment_erp2.sample.bookinglist();
            b.MdiParent = this;
            b.Show();
        }

        private void tRIMSISSUEDFROMSTOCKToolStripMenuItem_Click(object sender, EventArgs e)
        {

            TRIMS.trimsissuedfromstockgoods ts = new garment_erp2.TRIMS.trimsissuedfromstockgoods();
            ts.MdiParent = this;
            ts.Show();
        }

        private void sIZEBREAKDOWNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.sizebreakdownallocationtostyle s = new garment_erp2.sample.sizebreakdownallocationtostyle();
            s.MdiParent = this;
            s.Show();
        }

        private void uPDATEGRVDETAILSToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            garment_erp2.TRIMS.updategrvdetails ts = new garment_erp2.TRIMS.updategrvdetails();
            ts.MdiParent = this;
            ts.Show();
        }

        private void bOMLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            garment_erp2.sample.BOMLIST b = new garment_erp2.sample.BOMLIST();
            b.MdiParent = this;
            b.Show();
        }

        private void fABRICSTOCKDETAILSToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            fabric.fabricstock fs = new garment_erp2.fabric.fabricstock();
            fs.MdiParent = this;
            fs.Show();
        }

        private void fABRICHISTRYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.FABRICSUMMARY fs = new garment_erp2.fabric.FABRICSUMMARY();
            fs.MdiParent = this;
            fs.Show();
        }

        private void tRIMSFACTROYTOFACTRYTRANSFERGOODSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.trimsfactorytofactory F = new garment_erp2.TRIMS.trimsfactorytofactory();
            F.MdiParent = this;
            F.Show();

        }

        private void dOLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.dotrimslist F = new garment_erp2.TRIMS.dotrimslist();
            F.MdiParent = this;
            F.Show();


        }

        private void pACKINGLISTUPLOADINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.uploadingfile F = new garment_erp2.fabricstore.uploadingfile();
            F.MdiParent = this;
            F.Show();
        }

        private void tRIMSISSUEDFROMBOMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.trimsissuedfrombom B = new garment_erp2.TRIMS.trimsissuedfrombom();
            B.MdiParent = this;
            B.Show();

        }

        private void fABRICORDERLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.fabricorderlist f = new garment_erp2.fabric.fabricorderlist();
            f.MdiParent = this;
            f.Show();
        }

        private void aDDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.addcourierdetails f = new garment_erp2.fabric.addcourierdetails();
            f.mode = "INSERT";
            f.MdiParent = this;
            f.Show();
        }

        private void cOURIERDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tRIMSISSUEDFROMSTOCKDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Trims.Trimsissuedfromstock ts = new garment_erp2.Trims.Trimsissuedfromstock();
            ts.MdiParent = this;
            ts.Show();
        }

        private void fABRICGRVDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.grvdetails G = new garment_erp2.fabricstore.grvdetails();
            G.MdiParent = this;
            G.Show();
        }

        private void tRIMSCOMMONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.commontrimsorder c = new garment_erp2.TRIMS.commontrimsorder();
            c.MdiParent = this;
            c.Show();
        }

        private void calenderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (monthCalendar1.Visible)
                monthCalendar1.Visible = false;
            else
                monthCalendar1.Visible = true;
        }

        private void ccToolsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void calToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!calToolStripMenuItem.Checked)
            {
                calcprocess.Start();
                calToolStripMenuItem.Checked = true;
            }
            else
            {
                try
                {
                    calcprocess.Kill();
                }
                catch (Exception)
                { }
                calcprocess.Start();
            }
        }

        private void tRIMSSEARCHREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.SearchTrimsReport c = new garment_erp2.TRIMS.SearchTrimsReport();
            c.MdiParent = this;
            c.Show();
        }

        private void pODETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fABRICONETHEWAYDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.FabricReport F = new garment_erp2.fabric.FabricReport();
            F.MdiParent = this;
            F.Show();

        }

        private void masterToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void tRIMSORDERDETAILSToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void tRIMSToolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void gOODSRECEIVEDDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tRIMSToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void tRIMSToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {

        }

        private void tRIMSORDERDETAILSToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {

        }

        private void tRIMSRESERVEBYMERCHToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void tRIMSOLDSTOCKUPLOADINGToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void tRIMSINVOICEUPLOADINGToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void tRIMSSTOCKDETAILSToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void tRIMSISSUEDFROMSTOCKToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void tRIMSFACTORYTOFACTROYGOODSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tRIMSCOMMONPURCHASEToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fABRICBOOKINGLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MAINFABRICPURCHASELIST p = new MAINFABRICPURCHASELIST();
            p.MdiParent = this;
            p.Show();
        }

        private void aDDToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            fabric.addsupplierfabric a = new garment_erp2.fabric.addsupplierfabric();
            a.MdiParent = this;
            a.Show();
        }

        private void aDDCOURIERToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            fabric.addcourierdetails a = new garment_erp2.fabric.addcourierdetails();
            a.mode = "INSERT";
            a.MdiParent = this;
            a.Show();
        }

        private void fABRICSTOCKDETAILSToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            //fabric.fabricstock f = new garment_erp2.fabric.fabricstock();
            //f.MdiParent = this;
            //f.Show();
        }

        private void eDITToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void eDITCOURIERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.fabriccourierreport f = new garment_erp2.fabric.fabriccourierreport();
            f.MdiParent = this;
            f.Show();
        }

        private void cOMMONTRIMSORDERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.commontrimsorder c = new garment_erp2.TRIMS.commontrimsorder();
            c.MdiParent = this;
            c.Show();
        }

        private void tRIMSREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.SearchTrimsReport t = new garment_erp2.TRIMS.SearchTrimsReport();
            //t.MdiParent = this;
            t.Show();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            this.toolStripStatusLabel1.Text = DateTime.Now.ToString("dd/MMM/yyyy hh:mm:ss");


            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = bal.GETPACKINGLIST("stocklist");
            //if (dt.Rows.Count > 0)
            //{
            //    for (int j = 0; j < dt.Rows.Count; j++)
            //    {
            //        var update = (from x in context.createbomdetails
            //                      where ((x.lpono == (dt.Rows[j]["lpono"].ToString())) && (x.etfno == dt.Rows[j]["etfno"].ToString()))
            //                      select x).ToList();
            //        if (update.Count() > 0)
            //        {
            //            foreach (App_Code.createbomdetail f in update)
            //            {
            //                f.status = "IN HOUSE";
            //                f.grvno = dt.Rows[j]["grvno"].ToString();
            //                f.grvdate = dt.Rows[j]["date"].ToString();
            //                f.invoiceno = dt.Rows[j]["invoiceno"].ToString();
            //                context.SubmitChanges();
            //            }

            //        }
            //    }
            //    //MessageBox.Show("ONE THE WAY STOCK UPDATE SUCCESSFULLY");
            //}

            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var all = (from x in context.trimsorderdetails
            //           where x.status == "UNAPPROVED"
            //           select x).ToList();

            //timer1.Enabled = true;
            //timer1.Interval = 1000;
            ////notifyIcon1.ShowBalloonTip(100, "EURO", all.Count() + " New Message(s) Received", ToolTipIcon.Info);
            //notifyIcon1.ShowBalloonTip(110, "EURO", "(" + all.Count() + ")" + "  LPO UNAPPROVED,PLZ CHECK TRIMS REPORT", ToolTipIcon.Info);

            //string _connectionstring1 = "Data Source=204.93.174.60;Initial Catalog=euro123_eurotrs1;Persist Security Info=True;User ID=euro123_me;Password=me1234";
            //string _connectionstring = "Data Source=192.168.1.101;Initial Catalog=eurotrouser;Persist Security Info=True;User ID=euro;Password=euro";
            //SqlConnection source = new SqlConnection(_connectionstring);
            //SqlConnection destination = new SqlConnection(_connectionstring1);
            //SqlCommand cmd = new SqlCommand("truncate table fabricpurchaseitemorderlist", destination);
            //source.Open();
            //destination.Open();
            //cmd.ExecuteNonQuery();
            //cmd = new SqlCommand("select *from fabricpurchaseitemorderlist", source);
            //SqlDataReader reader = cmd.ExecuteReader();
            //cmd.CommandTimeout = 1000;

            //SqlBulkCopy bulkdata = new SqlBulkCopy(destination);
            //bulkdata.DestinationTableName = "fabricpurchaseitemorderlist";
            //bulkdata.WriteToServer(reader);
            //bulkdata.Close();%
            //destination.Close();
            //source.Close();
            ////notifyIcon1.ShowBalloonTip(110, "EURO", "PO'S TRANSFERED SUCCESSFULY", ToolTipIcon.Info);
            //MessageBox.Show("data transfered successfully");
        }
        private void tRIMSORDERPLACEDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.Trimsorderplacedetails t = new garment_erp2.Trims.Trimsorderplacedetails();
            t.MdiParent = this;
            t.Show();
        }
        private void calucatorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!calucatorToolStripMenuItem.Checked)
            {
                calcprocess.Start();
                calucatorToolStripMenuItem.Checked = true;
            }
            else
            {
                try
                {
                    calcprocess.Kill();
                }
                catch (Exception)
                { }
                calcprocess.Start();
            }
        }

        private void ccToolsToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (!ccToolsToolStripMenuItem.Checked)
            {

                ccToolprocess.Start();
                ccToolsToolStripMenuItem.Checked = true;
            }
            else
            {
                try
                {
                    ccToolprocess.Kill();
                }
                catch (Exception)
                { }

                ccToolprocess.Start();
            }
        }

        private void calenderToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (monthCalendar1.Visible)
                monthCalendar1.Visible = false;
            else
                monthCalendar1.Visible = true;
        }

        private void gRVLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.grvdetails g = new garment_erp2.TRIMS.grvdetails();
            g.MdiParent = this;
            g.Show();
        }

        private void fABRICHISTRYToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            fabricstore.FABRICISSUEDBYBARCODE f = new garment_erp2.fabricstore.FABRICISSUEDBYBARCODE();
            f.MdiParent = this;
            f.Show();
        }

        private void uploadingpdfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.uploadingfarahordersheet f = new garment_erp2.sample.uploadingfarahordersheet();
            f.MdiParent = this;
            f.Show();
        }

        private void bREAKDOWNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.uploadingfile U = new garment_erp2.fabricstore.uploadingfile();
            U.MdiParent = this;
            U.Show();
        }

        private void tRIMSSTOCKDETAILSToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Trims.trimsstockdetails t = new garment_erp2.Trims.trimsstockdetails();
            t.Show();
        }

        private void tRIMSRESERVEBYMERCHToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Trims.RESERVE_TRIMS_FROM_STOCK t = new garment_erp2.Trims.RESERVE_TRIMS_FROM_STOCK();
            t.MdiParent = this;
            t.Show();
        }

        private void tRIMSISSUEDFACTORYTOFACTORYLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.trimsfactorytofactory t = new garment_erp2.TRIMS.trimsfactorytofactory();
            t.MdiParent = this;
            t.Show();
        }

        private void tRIMSSUPPLIERDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.Add_Trims_Supplier t = new garment_erp2.Trims.Add_Trims_Supplier();
            t.MdiParent = this;
            t.Show();
        }

        private void tRIMITEMNAMEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.ADD_TRIMS_ITEMNAME t = new garment_erp2.Trims.ADD_TRIMS_ITEMNAME();
            t.MdiParent = this;
            t.Show();
        }

        private void tRIMSITEMREFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.Add_Trims_ItemReference t = new garment_erp2.Trims.Add_Trims_ItemReference();
            t.MdiParent = this;
            t.Show();
        }

        private void tRIMSISSUEDFROMBOMLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.trimsissuedfrombom t = new garment_erp2.TRIMS.trimsissuedfrombom();
            t.MdiParent = this;
            t.Show();
        }

        private void tRIMSCOMMONSTOCKDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.TRIMSFORCASTORDERLIST T = new garment_erp2.TRIMS.TRIMSFORCASTORDERLIST();
            T.MdiParent = this;
            T.Show();
        }

        private void aDDGRVToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Trims.Addgrv a = new garment_erp2.Trims.Addgrv();
            a.MdiParent = this;
            a.Show();
        }

        private void uPDATEGRVDETAILSToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            TRIMS.updategrvdetails U = new garment_erp2.TRIMS.updategrvdetails();
            U.MdiParent = this;
            U.Show();
        }

        private void bUYERORDERDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pURCHASEORDERToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            sample.purchaseorder P = new garment_erp2.sample.purchaseorder();
            P.taskmode = "INSERT";
            P.MdiParent = this;
            P.Show();
        }

        private void bOOKINGLISTToolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void bOMLISTToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            sample.newbomlist B = new garment_erp2.sample.newbomlist();
            B.Show();
        }

        private void fABRICPACKINGLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.pklistdetails p = new garment_erp2.fabricstore.pklistdetails();
            p.MdiParent = this;
            p.Show();
        }

        private void fABRICGRVDETAILSToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            fabricstore.grvdetails g = new garment_erp2.fabricstore.grvdetails();
            g.MdiParent = this;
            g.Show();
        }

        private void fABRICISSUEDSECTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.fabricissueddetails f = new garment_erp2.fabricstore.fabricissueddetails();
            f.MdiParent = this;
            f.Show();
        }

        private void fABRICPACKINGLISTUPLOADINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.uploadingpackinglist up = new garment_erp2.fabricstore.uploadingpackinglist();
            up.MdiParent = this;
            up.Show();

        }

        private void sIZETABLEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.sizebreakdownallocationtostyle s = new garment_erp2.sample.sizebreakdownallocationtostyle();
            s.MdiParent = this;
            s.Show();

        }

        private void fABRICGENERATEGRVNOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.generategrvno g = new garment_erp2.fabricstore.generategrvno();
            g.MdiParent = this;
            g.Show();
        }

        private void pURCHASEToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tRIMSPURCHASEORDERBOMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.purchasetrimsorder p = new garment_erp2.sample.purchasetrimsorder();
            p.MdiParent = this;
            p.Show();
        }

        private void pURCHASEFABRICREQUESTBOMBASEDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.fabricrequesttobuyerform r = new garment_erp2.sample.fabricrequesttobuyerform();
            r.MdiParent = this;
            r.Show();
        }

        private void fABRICORDERDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.fabricpurchaseorderlist F = new garment_erp2.fabric.fabricpurchaseorderlist();
            F.MdiParent = this;
            F.Show();
        }

        private void uPDATESTOCKMANAGEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.updatestock up = new garment_erp2.fabricstore.updatestock();
            up.MdiParent = this;
            up.Show();
        }

        private void fABRICGOODSINSPECTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.fabricgoodsinspection G = new garment_erp2.fabricstore.fabricgoodsinspection();
            G.MdiParent = this;
            G.Show();
        }

        private void MASTERPAGE_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void fABIRCFACTORYTOFACTORYREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.factorytofactoryhistry f = new garment_erp2.fabricstore.factorytofactoryhistry();
            f.MdiParent = this;
            f.Show();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Aboutus a = new Aboutus();
            //a.MdiParent = this;
            //a.Show();
        }

        private void tRIMSISSUEDFROMSTOCKDETAILSToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            TRIMS.trimsissuedfromstockgoods t = new garment_erp2.TRIMS.trimsissuedfromstockgoods();
            t.MdiParent = this;
            t.Show();
        }

        private void tRIMSISSUEDFROMSTOCKDETAILToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.Trimsissuedfromstock t = new garment_erp2.Trims.Trimsissuedfromstock();
            t.MdiParent = this;
            t.Show();
        }
        private void fABRICToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            fabric.fabricissuedetfhistryreport F = new garment_erp2.fabric.fabricissuedetfhistryreport();
            F.MdiParent = this;
            F.Show();
        }

        private void fABRICCOURIERREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fABRICRESERVEDFROMSTOCKDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.fabricreservedfromstockbymerch F = new garment_erp2.fabric.fabricreservedfromstockbymerch();
            F.MdiParent = this;
            F.Show();
        }

        private void fABRICDEBITNOTELISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.DEBITNOTLIST p = new garment_erp2.fabricstore.DEBITNOTLIST();
            p.MdiParent = this;
            p.Show();

        }

        private void fABRICDEBITNOTELISTToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            fabricstore.CREATEDEBITNOTLIST c = new garment_erp2.fabricstore.CREATEDEBITNOTLIST();
            c.MdiParent = this;
            c.Show();
        }

        private void fABRICISSUEDVOUCHERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.poissueddetails p = new garment_erp2.fabricstore.poissueddetails();
            p.MdiParent = this;
            p.Show();
        }

        private void pOPLANToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.poplanandgenerateponumber P = new garment_erp2.sample.poplanandgenerateponumber();
            P.MdiParent = this;
            P.Show();
        }

        private void fABRICSHOWROOMDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.FABRICSHOWROOM f = new garment_erp2.fabric.FABRICSHOWROOM();
            f.MdiParent = this;
            f.Show();
        }

        private void aDDCOURIERDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void aDDFABRICCATEGORYNAMEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.ADDFABRICCATEGORY A = new garment_erp2.fabric.ADDFABRICCATEGORY();
            A.MdiParent = this;
            A.Show();
        }

        private void aDDFABRICSUBCATEGORYNAMEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.ADDSUBCATEGORYNAME A = new garment_erp2.fabric.ADDSUBCATEGORYNAME();
            A.MdiParent = this;
            A.Show();
        }

        private void exITToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            logged_OUT(Common.UserID);
            Application.Exit();

        }

        private void aDDCOMPOSITIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.ADDCOMPOSITION a = new garment_erp2.fabric.ADDCOMPOSITION();
            a.MdiParent = this;
            a.Show();
        }

        private void aDDToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            fabric.addcolor a = new garment_erp2.fabric.addcolor();
            a.MdiParent = this;
            a.Show();
        }

        private void aDDFABRICPRODUCTTYPEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.ADDFABRICTYPE a = new garment_erp2.fabric.ADDFABRICTYPE();
            a.MdiParent = this;
            a.Show();
        }

        private void aDDFABRICBOMToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void aDDFABRICBOMToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            sample.addfabircinbomlist a = new garment_erp2.sample.addfabircinbomlist();
            a.taskmode = "INSERT";
            a.MdiParent = this;
            a.Show();
        }

        private void fABRICBOMLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.fabricrequesttobuyerform a = new garment_erp2.sample.fabricrequesttobuyerform();
            a.MdiParent = this;
            a.Show();
        }

        private void rESERVEDISSUEDDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.RESERVEDSTOCKISSUED r = new garment_erp2.TRIMS.RESERVEDSTOCKISSUED();
            r.MdiParent = this;
            r.Show();
        }

        private void tRIMSISSUEDFROMBOMLISTToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            TRIMS.trimsissuedfrombom r = new garment_erp2.TRIMS.trimsissuedfrombom();
            r.MdiParent = this;
            r.Show();
        }

        private void tRIMSOLDSTOCKUPLOADINGToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Trims.trimsolduploadstock T = new garment_erp2.Trims.trimsolduploadstock();
            T.MdiParent = this;
            T.Show();
        }

        private void fABRICETFNOGENERATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.MAINETFLIST g = new garment_erp2.fabric.MAINETFLIST();
            //g.MdiParent = this;
            g.Show();
        }

        private void aDDSAMPLEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.addsampledetails a = new garment_erp2.sample.addsampledetails();
            a.MdiParent = this;
            a.Show();
        }

        private void aDDTRIMSBOMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.purchasetrimsorder a = new garment_erp2.sample.purchasetrimsorder();
            a.taskmode = "INSERT";
            a.MdiParent = this;
            a.Show();
        }

        private void sAMPLEDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.SAMPLELINGDETAILS s = new garment_erp2.sample.SAMPLELINGDETAILS();
            s.MdiParent = this;
            s.Show();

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
        private void aDDBOOKINGToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            sample.buyerorder B = new garment_erp2.sample.buyerorder();
            B.MdiParent = this;
            B.Show();

            //B.MdiParent = this;
            //B.TopLevel = false;
            //tbp.Controls.Add(B);
            //B.Dock = DockStyle.Fill;
            //B.Show();
            //AddNewTab(B);

            //Form2 frm = new Form2();
            //frm.TopLevel = false;
            //tabPage1.Controls.Add(frm);
            //frm.Dock = DockStyle.Fill;
            //frm.Show();

        }

        private void bOOKINGLISTToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            sample.bookinglist B = new garment_erp2.sample.bookinglist();
            B.MdiParent = this;
            B.Show();
        }

        private void aCCOUNTCOURIERREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.courierreport c = new garment_erp2.ACCOUNT.courierreport();
            c.MdiParent = this;
            c.Show();
        }

        private void pODETAILSToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            PRODUCTION.PODETAILS p = new garment_erp2.PRODUCTION.PODETAILS();
            p.Show();
        }

        private void tRIMSORDERDETAILSToolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void rESERVEDFABRICISSUEDFROMSTOCKLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.fabricissuedfromstocklist f = new garment_erp2.fabricstore.fabricissuedfromstocklist();
            f.MdiParent = this;
            f.Show();
        }

        private void aDDFABRICSUPPLIERToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cOURIERToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fABRICRESERVEDBYMERCHToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.reservefromstockbymerch s = new garment_erp2.sample.reservefromstockbymerch();
            s.MdiParent = this;
            s.Show();
        }

        private void fABRICAVAILABLESTOCKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Admin.Fabric_Availabel f = new garment_erp2.Admin.Fabric_Availabel();
            f.MdiParent = this;
            f.Show();
        }

        private void tRIMSBOMLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.trimsorderlist f = new garment_erp2.sample.trimsorderlist();
            f.MdiParent = this;
            f.Show();

        }

        private void tRIMSPURCHASELISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.trimspurchaselist f = new garment_erp2.sample.trimspurchaselist();
            f.MdiParent = this;
            f.Show();


        }
        private void aDDCOURIERToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            sample.AddCourier a = new garment_erp2.sample.AddCourier();
            a.MdiParent = this;
            a.Show();
        }

        private void bUYERToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void bUYERPROFILEToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dOLISTToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            TRIMS.dotrimslist d = new garment_erp2.TRIMS.dotrimslist();
            d.MdiParent = this;
            d.Show();
        }

        private void aDDMARKERPLANNINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.createmarkerplanning a = new garment_erp2.CUTTING_SECTION.createmarkerplanning();
            a.MdiParent = this;
            a.Show();

        }

        private void pOCONTROLCHARTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PRODUCTION.addpocontrolchart A = new garment_erp2.PRODUCTION.addpocontrolchart();
            A.MdiParent = this;
            A.Show();
        }

        private void aDDSHADREFERENCENAMEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.addshadereference A = new garment_erp2.TRIMS.addshadereference();
            A.MdiParent = this;
            A.Show();
        }

        private void uPDATEPURCHASEORDERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.updatetrimsorder u = new garment_erp2.sample.updatetrimsorder();
            u.MdiParent = this;
            u.Show();

        }

        private void MASTERPAGE_KeyUp_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { this.Close(); }
            else if (e.KeyCode == Keys.F1)
            {
                Trims.trimsstockdetails t = new garment_erp2.Trims.trimsstockdetails();
                t.MdiParent = this;
                t.Show();
            }
            else if (e.KeyCode == Keys.F2)
            {
                Trims.Trimsorderplacedetails ts = new Trims.Trimsorderplacedetails();
                ts.MdiParent = this;
                ts.Show();
            }
            else if (e.KeyCode == Keys.F3)
            {
                sample.purchasetrimsorder ts1 = new garment_erp2.sample.purchasetrimsorder();
                ts1.MdiParent = this;
                ts1.Show();
            }
        }

        private void nEWADDTRIMSBOMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.maintrimsorder a = new garment_erp2.sample.maintrimsorder();
            a.taskmode = "INSERT";
            a.MdiParent = this;
            a.Show();

        }

        private void fABRICPURCHASEORDERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricpurchaseorder p = new fabricpurchaseorder();
            p.mode = "Insert";
            p.MdiParent = this;
            p.Show();

        }

        private void nEWMAINBULKORDERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MAINFABRICPURCHASELIST p = new MAINFABRICPURCHASELIST();
            p.MdiParent = this;
            p.Show();
        }

        private void uPDATEETFNOToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dEVELOPMENTCHCHARTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.fabricdevelopmentchartlist f = new garment_erp2.sample.fabricdevelopmentchartlist();
            //f.MdiParent = this;
            f.Show();
        }

        private void cOMMONPURCHASEORDERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            commonfabricorder c = new commonfabricorder();
            c.MdiParent = this;
            c.Show();
        }

        private void aDDJOBORDERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.addjobcutting j = new garment_erp2.sample.addjobcutting();
            j.MdiParent = this;
            j.Show();
        }

        private void aDDCOSTINGSTYLEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.ADDCOSTINGSTYLE C = new garment_erp2.sample.ADDCOSTINGSTYLE();
            C.MdiParent = this;
            C.Show();
        }

        private void sAMPLEREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.samplereport s = new garment_erp2.sample.samplereport();
            //s.MdiParent = this;
            s.Show();

        }

        private void pOISSUEDDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.poissuedvoucher P = new garment_erp2.sample.poissuedvoucher();
            P.MdiParent = this;
            P.Show();
        }

        private void sAMPLECHARTToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fABRICNEWCOLLECTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.fabricnewcollection P = new fabricnewcollection();
            P.MdiParent = this;
            P.Show();

        }

        private void lANDMARKSIZEBREAKDOWNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.landmarkgroupsizechart L = new garment_erp2.sample.landmarkgroupsizechart();
            L.MdiParent = this;
            L.Show();
        }

        private void nEWCOLLECTIONREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.newcollectionreport n = new garment_erp2.ADMIN.newcollectionreport();
            n.MdiParent = this;
            n.Show();
        }

        private void cOURIERREPORToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.courierreport c = new garment_erp2.ACCOUNT.courierreport();
            c.MdiParent = this;
            c.Show();
        }

        private void nEWBOMLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.BOMMONITORING B = new garment_erp2.ADMIN.BOMMONITORING();
            B.MdiParent = this;
            B.Show();
        }

        private void changePassowrdToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Changepassword c = new Changepassword();
            c.MdiParent = this;
            c.Show();
        }

        private void dOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.fabricinvoiceuploading f = new fabricinvoiceuploading();
            f.MdiParent = this;
            f.Show();
        }

        private void vIEWFABRICINVOICEToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cOPYBOMLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.copybomlistitem c = new garment_erp2.sample.copybomlistitem();
            c.Show();

        }

        private void cREATEBOMLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.createbomlist c = new garment_erp2.sample.createbomlist();
            c.MdiParent = this;
            c.Show();
        }

        private void aWBTRACKINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AWBTRACKING c = new AWBTRACKING();
            c.MdiParent = this;
            c.Show();
        }

        private void sAMPLEPROCESSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SAMPLE_INCHART_DEPT.sampleprocess s = new garment_erp2.SAMPLE_INCHART_DEPT.sampleprocess();
            s.MdiParent = this;
            s.Show();
        }

        private void aDDSTYLEToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void bOMUPDATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PRODUCTION.bomupdate b = new garment_erp2.PRODUCTION.bomupdate();
            b.MdiParent = this;
            b.Show();
        }

        private void fABRICREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.FABRICREPORTLIST b = new garment_erp2.sample.FABRICREPORTLIST();
            b.MdiParent = this;
            b.Show();

        }

        private void mASTERBRIEFDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.MASTERCHART m = new garment_erp2.ADMIN.MASTERCHART();
            m.MdiParent = this;
            m.Show();

        }

        private void tRIMSToolStripMenuItem2_Click_1(object sender, EventArgs e)
        {

        }

        private void aDDPACKINGLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //PACKING_DEPT.GENERATEPACKINGLIST g = new garment_erp2.PACKING_DEPT.GENERATEPACKINGLIST();
            //g.MdiParent = this;
            //g.Show();

            PACKING_DEPT.CREATEPACKINGGOODSBOARD g = new garment_erp2.PACKING_DEPT.CREATEPACKINGGOODSBOARD();
            g.MdiParent = this;
            g.Show();
        }

        private void aDDCUTTINGREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.ADDCUTTINGREPORT a = new garment_erp2.sample.ADDCUTTINGREPORT();
            a.MdiParent = this;
            a.Show();

        }

        private void bARCODEPRESSINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PRESSING_DEPT.PRESSINGFINISHING P = new garment_erp2.PRESSING_DEPT.PRESSINGFINISHING();
            P.MdiParent = this;
            P.Show();
        }

        private void nEWMARKERPLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.NEWMARKERFORMAT N = new garment_erp2.CUTTING_SECTION.NEWMARKERFORMAT();
            N.MdiParent = this;
            N.Show();
        }

        private void mASTERUPDATEPOSIZEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 F = new Form3();
            F.MdiParent = this;
            F.Show();
        }

        private void mASTERUPDATESTYLEITEMIDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UPDATESTYLEORDERITEMDETAILS UP = new UPDATESTYLEORDERITEMDETAILS();
            UP.MdiParent = this;
            UP.Show();
        }

        private void mASTERToolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void nEWPOCONTROLCHARTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PRODUCTION.posummaryreport A = new garment_erp2.PRODUCTION.posummaryreport();
            A.MdiParent = this;
            A.Show();
        }

        private void sAMPLEREQUISIONDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.samplerequisionlist C = new garment_erp2.sample.samplerequisionlist();
            C.MdiParent = this;
            C.Show();
        }

        private void cREATEMARKERPLANNINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.createmarkerplanningmode N = new garment_erp2.CUTTING_SECTION.createmarkerplanningmode();
            N.MdiParent = this;
            N.Show();
        }

        private void fABRICToolStripMenuItem3_Click(object sender, EventArgs e)
        {

        }

        private void aDDToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            sample.addstyle S = new garment_erp2.sample.addstyle();
            S.MdiParent = this;
            S.Show();
        }

        private void aDDSTYLEDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {

            sample.STYLEDETAILS S = new garment_erp2.sample.STYLEDETAILS();
            S.MdiParent = this;
            S.Show();
        }

        private void fABRICCUTTINGLAYWISEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.fabricreadytocut f = new garment_erp2.CUTTING_SECTION.fabricreadytocut();
            f.MdiParent = this;
            f.Show();
        }

        private void cOUToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void generatePackingLisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PACKING_DEPT.NEWGENERATEPACKINGLIST n = new garment_erp2.PACKING_DEPT.NEWGENERATEPACKINGLIST();
            n.Show();
        }

        private void sAMPLEAUDITDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Audit.sampleaudit s = new garment_erp2.Audit.sampleaudit();
            s.MdiParent = this;
            s.Show();
        }

        private void aCCOUNTCOURIERADDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.addcourierchart s = new garment_erp2.ACCOUNT.addcourierchart();
            s.MdiParent = this;
            s.Show();
        }

        private void bULKPROCESSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.BULK_PROCESS b = new BULK_PROCESS();
            b.MdiParent = this;
            b.Show();
        }

        private void aDDTRIMSITEMNUMBERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.Trimsmasterchart TM = new garment_erp2.TRIMS.Trimsmasterchart();
            TM.MdiParent = this;
            TM.Show();
        }

        private void uPDATEPACKQTYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PACKING_DEPT.UPDATEPACKINGLIST PK = new garment_erp2.PACKING_DEPT.UPDATEPACKINGLIST();
            PK.MdiParent = this;
            PK.Show();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {

        }

        private void cUTTINGPARTYWISELISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.POWISECUTTING p = new garment_erp2.CUTTING_SECTION.POWISECUTTING();
            p.MdiParent = this;
            p.Show();
        }

        private void uPDATECMVLAUEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.UserAccountAllocation P = new garment_erp2.ADMIN.UserAccountAllocation();
            P.MdiParent = this;
            P.Show();
        }

        private void dAILYSAMPLEREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dEVELOPMENTREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pRODUCTIONPLANNINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PRODUCTION.productionplanning p = new garment_erp2.PRODUCTION.productionplanning();
            //p.MdiParent = this;
            p.Show();
        }

        private void bRANDWISEPACKINGLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PACKING_DEPT.brandwisepackinglist b = new garment_erp2.PACKING_DEPT.brandwisepackinglist();
            b.MdiParent = this;
            b.Show();
        }

        private void nEWBOMFORMATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.NEWBOMFORMATE b = new garment_erp2.ADMIN.NEWBOMFORMATE();
            b.Show();
        }

        private void bUYERENQUIRYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.BUYERENQUIRYFORM b = new garment_erp2.sample.BUYERENQUIRYFORM();
            //b.MdiParent = this;
            b.Show();
        }

        private void nEWSIZETABLEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.newsizetable s = new garment_erp2.sample.newsizetable();
            s.MdiParent = this;
            s.Show();
        }

        private void MASTERPAGE_MdiChildActivate(object sender, EventArgs e)
        {

            if (this.ActiveMdiChild == null)
                tbform.Visible = false; // If no any child form, hide tabControl
            else
            {
                this.ActiveMdiChild.WindowState = FormWindowState.Maximized; // Child form always maximized

                // If child form is new and no has tabPage, create new tabPage
                if (this.ActiveMdiChild.Tag == null)
                {
                    // Add a tabPage to tabControl with child form caption
                    TabPage tp = new TabPage(this.ActiveMdiChild.Text);
                    tp.Tag = this.ActiveMdiChild;
                    tp.Parent = tbform;
                    tbform.SelectedTab = tp;

                    this.ActiveMdiChild.Tag = tp;
                    this.ActiveMdiChild.FormClosed += new FormClosedEventHandler(ActiveMdiChild_FormClosed);
                }

                if (!tbform.Visible) tbform.Visible = true;
            }
        }
        void ActiveMdiChild_FormClosed(object sender, FormClosedEventArgs e)
        {
            ((sender as Form).Tag as TabPage).Dispose();
        }

        private void tbform_SelectedIndexChanged(object sender, EventArgs e)
        {

            if ((tbform.SelectedTab != null) && (tbform.SelectedTab.Tag != null))
                (tbform.SelectedTab.Tag as Form).Select();
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }

        private void packqtyupdateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PACKING_DEPT.PACKINGLISTFORMAT b = new garment_erp2.PACKING_DEPT.PACKINGLISTFORMAT();
            b.Show();
        }

        private void timer2_Tick_1(object sender, EventArgs e)
        {

        }

        private void aDDGRVJOBWORKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.addgrvjobworkd b = new garment_erp2.TRIMS.addgrvjobworkd();
            b.Show();
        }

        private void upToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.addstylecmvalue P = new garment_erp2.ADMIN.addstylecmvalue();
            P.MdiParent = this;
            P.Show();
        }

        private void bOMREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.BOM_REPORT B = new garment_erp2.ADMIN.BOM_REPORT();
            B.Show();
        }

        private void fABRICINWORDREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.itemwiseinwordreport I = new garment_erp2.ADMIN.itemwiseinwordreport();
            I.Show();
        }

        private void pODETAILSToolStripMenuItem3_Click(object sender, EventArgs e)
        {

        }

        private void iMPORTPLANNINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IMPORT_DEPT.CREATE_IMPORTPLANNING C = new garment_erp2.IMPORT_DEPT.CREATE_IMPORTPLANNING();
            C.Show();
        }

        private void aDDPORTOFLOADINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            masterportofloading m = new masterportofloading();
            m.Show();
        }

        private void jOBWORKSTOCKLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            JOB_WORK.JOBWORKSTOCKLIST jw = new garment_erp2.JOB_WORK.JOBWORKSTOCKLIST();
            jw.Show();
        }

        private void vIEWPRODUCTIONPLANNEDToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cUSTOMECLEARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUSTOME_DEPT.CUSTOMEDEPT C = new garment_erp2.CUSTOME_DEPT.CUSTOMEDEPT();
            C.Show();
        }

        private void createBOMToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            sample.ADDBOMLIST A = new garment_erp2.sample.ADDBOMLIST();
            A.Show();
        }

        private void bOMORDERLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.BOMORDERLISTSHEET B = new garment_erp2.sample.BOMORDERLISTSHEET();
            B.Show();
        }

        private void tRIMSAVAILABLESTOCKLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.TRIMSAVAILABLESTOCKLIST TV = new garment_erp2.TRIMS.TRIMSAVAILABLESTOCKLIST();
            TV.Show();
        }

        private void bOOKINGCONFIRMATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.bookingconfirmation b = new garment_erp2.ADMIN.bookingconfirmation();
            b.Show();
        }

        private void cuttingReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.finalcuttingreport_summarylist f = new garment_erp2.CUTTING_SECTION.finalcuttingreport_summarylist();
            f.Show();
        }

        private void fABRICREPORTToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ADMIN.FabricReport FR = new garment_erp2.ADMIN.FabricReport();
            FR.Show();
        }
        private void pACKINGSUMMARYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PACKING_DEPT.PACKINGSUMMARY psum = new garment_erp2.PACKING_DEPT.PACKINGSUMMARY();
            psum.Show();

        }

        private void lAYWISEQTYUPDATEToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void aDDPRODUCTIONOPERATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.createoperationrange C = new garment_erp2.CUTTING_SECTION.createoperationrange();
            C.Show();
        }

        private void bAROCDEGENERATEOPERATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE B = new garment_erp2.CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE();
            B.Show();
        }

        private void lAYERWISEQTYUPDATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.fabricreadytocut f = new garment_erp2.CUTTING_SECTION.fabricreadytocut();
            f.MdiParent = this;
            f.Show();
        }

        private void nEWFABRICREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.fabricstockreport FS = new fabricstockreport();
            FS.MdiParent = this;
            FS.Show();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.FABRICRECEIVEDCONFORMATION f = new garment_erp2.fabricstore.FABRICRECEIVEDCONFORMATION();
            f.MdiParent = this;
            f.Show();
        }

        private void pRODUCTIONDASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PRODUCTION.PRODUCTIONDASHBOARD B = new garment_erp2.PRODUCTION.PRODUCTIONDASHBOARD();
            B.MdiParent = this;
            B.Show();
        }

        private void sEWINGLINELAYERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //SEWING_SECTION.SEWING_LINE_PO_LIST S = new garment_erp2.SEWING_SECTION.SEWING_LINE_PO_LIST();
            PRODUCTION.laywisestitchqtylist S = new garment_erp2.PRODUCTION.laywisestitchqtylist();
            S.MdiParent = this;
            S.Show();
        }

        private void tmr_enquiry_Tick(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            tmr_enquiry.Start();
            //notifyIcon1.Dispose();
            dt = bal.BINDDDL2_username("getenquirylistbyopen");
            if (dt.Rows.Count > 0)
            {
                notifyIcon1.ShowBalloonTip(2000, " EURO TROUSER ", "Please Check " + dt.Rows[0][0].ToString() + " Pending Fabric Buy Enquiry List", ToolTipIcon.Warning);

                notifyIcon1.Visible = true;
            }

        }

        private void pACKINGLISTREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.POSUMMARYLISTREPORT PK = new garment_erp2.ADMIN.POSUMMARYLISTREPORT();
            PK.Show();
        }
        private void sEWINGLINEREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.PRODUCTIONSEWINGLINEREPORT P = new garment_erp2.ADMIN.PRODUCTIONSEWINGLINEREPORT();
            P.Show();
        }
        private void fINALQTYUPDATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.UPDATEFINALCUTTINGREPORT U = new garment_erp2.CUTTING_SECTION.UPDATEFINALCUTTINGREPORT();
            U.Show();
        }

        private void pOCONTROLCHARTREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.POSUMMARYLISTREPORT PK = new garment_erp2.ADMIN.POSUMMARYLISTREPORT();
            PK.Show();
        }

        private void aDDEMTSTOREDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //EMT_DEPT.ADDEMTSTOREGCHART EMT = new garment_erp2.EMT_DEPT.ADDEMTSTOREGCHART();
            //EMT.Show();

            //EMT_DEPT.emtinword EMT = new garment_erp2.EMT_DEPT.emtinword();
            //EMT.Show();

            EMT_DEPT.EMTINWORDPROCESSBYINVOICENO emt = new garment_erp2.EMT_DEPT.EMTINWORDPROCESSBYINVOICENO();
            emt.Show();
        }

        private void eMTSTOCKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EMT_DEPT.emtstocklist STOCK = new garment_erp2.EMT_DEPT.emtstocklist();
            STOCK.Show();
        }

        private void eMTPHYSICALToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EMT_DEPT.physicalemtqtyupdate P = new garment_erp2.EMT_DEPT.physicalemtqtyupdate();
            P.Show();
        }

        private void eMTPAYMENTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.EMTINVOICELISTBYUNPAID U = new garment_erp2.ACCOUNT.EMTINVOICELISTBYUNPAID();
            U.Show();
        }

        private void sIZEPROFILEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.sizeprofilecreate SZ = new garment_erp2.sample.sizeprofilecreate();
            SZ.Show();
        }
        private void tmrfbreminder_Tick(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                BAL_MASTERCHART bal = new BAL_MASTERCHART();

                dt = null;
                tmrfbreminder.Start();
                //notifyIcon1.Dispose();
                dt = bal.BIND_BRANDNAME("getfactorywisedailyissueddetails_ttotaletf");
                if (dt.Rows.Count > 0)
                {
                    notifyIcon1.ShowBalloonTip(2000, " FABRIC ISSUED VOUCHER ", "Please Check Total (" + dt.Rows.Count + ") ETF ISSUED ..CHECK FABRIC REPORT", ToolTipIcon.Info);

                    notifyIcon1.Visible = true;
                }
            }
            catch (System.Data.SqlClient.SqlException)
            {
                System.Data.SqlClient.SqlConnection.ClearAllPools();
            }
        }

        private void aCCOUNTINVOICEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.accountinvoice a = new garment_erp2.ACCOUNT.accountinvoice();
            a.Show();
        }

        private void aDDBUYERPROFILEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.masterfcycapacity A = new ADMIN.masterfcycapacity();
            A.Show();
        }

        private void rEPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tAGGINGVIEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DEMOBARCODEREADER D = new DEMOBARCODEREADER();
            D.Show();
        }

        private void aDDSERVICEPROVIDERSTOREGECHARTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EMT_DEPT.master_add_storegevalue m = new garment_erp2.EMT_DEPT.master_add_storegevalue();
            m.Show();
        }

        private void eMTWEEKLYSTOCKLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EMT_DEPT.emtinvoicegenerated e1 = new garment_erp2.EMT_DEPT.emtinvoicegenerated();
            e1.Show();
        }

        private void mENUALCUTTINGANDPACKINGUPDATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.menualcuttingandpackinglistupdate m = new garment_erp2.ADMIN.menualcuttingandpackinglistupdate();
            m.Show();
        }

        private void pURCHASEORDEROUTSIDESHOPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PURCHASE_ORDER_OUT_SIDE_SHOP.PURCHASEORDEROUTSIDESHOP p = new PURCHASE_ORDER_OUT_SIDE_SHOP.PURCHASEORDEROUTSIDESHOP();
            p.Show();
        }

        private void eMTINVOICEGENERATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EMT_DEPT.emtinvoicegenerated e1 = new garment_erp2.EMT_DEPT.emtinvoicegenerated();
            e1.Show();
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

        private void pENDINGREQUISITIONLISTToolStripMenuItem_Click(object sender, EventArgs e)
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
            ADMIN.PENDINGMACHINERYLIST P = new garment_erp2.ADMIN.PENDINGMACHINERYLIST();
            P.Show();
        }

        private void tmr_pettycash_Tick(object sender, EventArgs e)
        {// tmr_pettycash
            DataTable dt = new DataTable();
            bal_pettycash bal = new bal_pettycash();
            dt = null;
            tmr_pettycash.Start();
            //notifyIcon1.Dispose();
            dt = bal.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashior");

            if (dt.Rows.Count > 0)
            {
                notifyIcon1.ShowBalloonTip(2000, " EURO TROUSER ", "Please Check Total [ " + dt.Rows.Count.ToString() + " ] Pending Petty Cash Requisition Sheet", ToolTipIcon.Warning);

                notifyIcon1.Visible = true;
            }

        }

        private void pETTYCASHLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PETTYCASH.PETTYCASHLIST p = new garment_erp2.PETTYCASH.PETTYCASHLIST();
            p.Show();
        }

        private void vIEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.ACCOUNT_VIEW V = new garment_erp2.ACCOUNT.ACCOUNT_VIEW();
            V.Show();

        }

        private void iNVOICEVERFICATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EMT_DEPT.accountverficationform v = new garment_erp2.EMT_DEPT.accountverficationform();
            v.Show();
        }

        private void sHIPMENTLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.ReadyToShipGoodsListToMakeInvoice R = new ACCOUNT.ReadyToShipGoodsListToMakeInvoice();

            this.WindowState = FormWindowState.Maximized;
            R.Show();
        }

        private void dELEVERYCONFORMATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EMT_DEPT.EMTBOOKINGLIST R = new garment_erp2.EMT_DEPT.EMTBOOKINGLIST();
            R.Show();

            //EMT_DEPT.updatedeleveryconformation R = new garment_erp2.EMT_DEPT.updatedeleveryconformation();
            //this.WindowState = FormWindowState.Maximized;
            //R.Show();
        }

        private void eMTINVOICELISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EMT_DEPT.EMTINVOICEVIEWLIST l = new garment_erp2.EMT_DEPT.EMTINVOICEVIEWLIST();
            this.WindowState = FormWindowState.Maximized;
            l.Show();
        }

        private void eMTSTOCKREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EMT_DEPT.emtreportmenu E = new garment_erp2.EMT_DEPT.emtreportmenu();
            E.Show();
        }

        private void fABRICToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void iNVOICEAMENDOPTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.INVOICEAMENDOPTION A = new garment_erp2.ACCOUNT.INVOICEAMENDOPTION();
            A.Show();
        }

        private void cHECKLISTMENUToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.checklistmenu c = new garment_erp2.CHECK_LIST_ADMIN.checklistmenu();
            c.Show();
        }

        private void sAMPLECHARTREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void TMRDEVELOPMENT_Tick(object sender, EventArgs e)
        {


            //DataTable dt = new DataTable();
            //bal_add_accountinvoice BALACC = new bal_add_accountinvoice();
            //dt = null;

            //TMRDEVELOPMENT.Start();

            ////notifyIcon1.Dispose();
            //if (Common.department == "FABRIC" || Common.department == "FABRIC DEPT")
            //{
            //    dt = BALACC.GETENQUIRYLIST("getdevelopmentchecklist1");
            //    if (dt.Rows.Count == 0) { notifyIcon2.Visible = false; }
            //}
            //else
            //{
            //    dt = BALACC.GETENQUIRYLIST("getdevelopmentchecklist");
            //    if (dt.Rows.Count == 0) { notifyIcon2.Visible = false;}
            //}

            //if (dt.Rows.Count > 0)
            //{
            //    TMRDEVELOPMENT.Enabled = true;
            //    notifyIcon2.ShowBalloonTip(2000, " DEVELOPMENT CHART ", "Please Check ENQUIRY NO [ " + dt.Rows[0][0].ToString() + " ] MESSAGE SENT BY MERCHANDISER ", ToolTipIcon.Warning);
            //    notifyIcon2.Visible = true;
            //    notifyIcon2.Text = dt.Rows[0][0].ToString();

            //}
            //if (dt.Rows.Count > 0)
            //{
            //    App_Code.erpdbDataContext context = new erpdbDataContext();
            //    var getupdate = (from x in context.chatdevelopmentprocesses
            //                     where x.enquiryid == dt.Rows[0][0].ToString() && x.messagestatus == "CLOSED"
            //                     select x).ToList();
            //    if (getupdate.Count() > 0)
            //    {
            //        notifyIcon2.Dispose();
            //    }
            //}

        }

        private void lISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.DEVELOPMENTCHATLIST c = new garment_erp2.sample.DEVELOPMENTCHATLIST();
            c.Show();

        }

        private void notifyIcon1_Click(object sender, EventArgs e)
        {

        }

        private void notifyIcon1_BalloonTipClicked(object sender, EventArgs e)
        {

        }

        private void notifyIcon2_BalloonTipShown(object sender, EventArgs e)
        {

        }

        private void notifyIcon2_BalloonTipClicked(object sender, EventArgs e)
        {
            sample.developmentchat d = new garment_erp2.sample.developmentchat();
            d.Close();
            d.Dispose();
            d = new garment_erp2.sample.developmentchat();
            d._ENQN = Convert.ToInt32(notifyIcon2.Text);
            d.ShowDialog();


        }

        private void tRIMSSTORESECTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void jOBAVAILABLESTOCKLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            JOB_WORK.jobworkavailablestock c = new garment_erp2.JOB_WORK.jobworkavailablestock();
            c.Show();

        }

        private void uSERACCOUNTALLOCATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.createuserregistration c = new ADMIN.createuserregistration();
            c.Show();
        }

        private void aDDPETTYCASHCATEGORYLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PETTYCASH.masterpettycash M = new PETTYCASH.masterpettycash();
            M.Show();

        }

        private void cREATETRIMSITEMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.createtrimsitem M = new TRIMS.createtrimsitem();
            M.Show();
        }

        private void eTFDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void aDDCUSTOMEINVOICEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.customeiteminvoicelist C = new ACCOUNT.customeiteminvoicelist();
            C.Show();
        }

        private void vIEWCUSTOMEINVOICEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.VIEW_CUSTOMEINVOICE V = new garment_erp2.ACCOUNT.VIEW_CUSTOMEINVOICE();
            V.Show();
        }

        private void aDDToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            ADMIN.CreateAccountProfile a = new ADMIN.CreateAccountProfile();
            a.Show();
        }

        private void aDDTRADINGFORMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRADING.AddTradingForm T = new TRADING.AddTradingForm();
            T.Show();
        }

        private void vIEWToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            TRADING.tradingconfirmationbyadmin A = new TRADING.tradingconfirmationbyadmin();
            A.Show();
        }

        private void iNVOICEPRICEREQUESTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.Requestchangegmtvaluebyinvoice R = new sample.Requestchangegmtvaluebyinvoice();
            R.Show();
        }

        private void iNVOICEPRICECONFIRMATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.revisedinvoicepriceconfirmation R = new ADMIN.revisedinvoicepriceconfirmation();
            R.Show();
        }

        private void pOWISEPCSRATECONFIRMATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ADMIN.PO_WISE_RATE_CONFIRMATION P = new HRMS_PROJECT.ADMIN.PO_WISE_RATE_CONFIRMATION();
            P.Show();
        }

        private void fABRICSAMPLELENGTHToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.PENDINGSAMPLELENGTHLIST P = new sample.PENDINGSAMPLELENGTHLIST();
            P.Show();
        }

        private void fABRICISSUEDVOUCHERMENUToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.fabricissuedvouchermenue m = new fabricstore.fabricissuedvouchermenue();
            m.Show();
        }

        private void iNVOICEREGISTERMENUToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.INVOICE_REGISTER m = new ACCOUNT.INVOICE_REGISTER();
            m.Show();
        }

        private void tmrunapprovedlpolist_Tick(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            tmrunapprovedlpolist.Start();
            //notifyIcon1.Dispose();
            dt = bal.lpolistbyunapproved("lpolistbyunapproved");
            if (dt.Rows.Count > 0)
            {
                notifyIcon1.ShowBalloonTip(2000, " TRIMS SECTION", "Please Check Trims Purchase Order  Total : [ " + dt.Rows.Count + " ]  UnApproved List", ToolTipIcon.Warning);
                notifyIcon1.Visible = true;
            }

        }

        private void sAMPLECHARTMENUToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.SAMPLEBUYERCRITICALPATH p = new sample.SAMPLEBUYERCRITICALPATH();
            p.Show();
        }

        private void oRDERMENUToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.orderlist p = new sample.orderlist();
            p.Show();
        }

        private void pOCONTROLCHARTUTILITYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POCONTROLCHART.POCONTROLCHARTLIST p = new POCONTROLCHART.POCONTROLCHARTLIST();
            p.Show();
        }

        private void nEWCOLLECTIONMENUToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.NewCollectionMenu P = new sample.NewCollectionMenu();
            P.Show();
        }

        private void aDDSHOPBOOKINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            JFF.createshopitem P = new JFF.createshopitem();
            P.Show();
        }

        private void viewToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            JFF.ShopViewlist P = new JFF.ShopViewlist();
            P.Show();
        }

        private void cOMMONPURCHASEORDERToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            commonfabricorder c = new commonfabricorder();
            c.MdiParent = this;
            c.Show();
        }

        private void tRIMSRECEIVEDFROMOTHERFACTORYLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TRIMS.TRIMSRECEIVEDFROMOTHERFACTORY ts = new TRIMS.TRIMSRECEIVEDFROMOTHERFACTORY();
            ts.MdiParent = this;
            ts.Show();
        }

        private void invoiceReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ADMIN.InvoiceRegisterMenu ts = new ADMIN.InvoiceRegisterMenu();
            ts.MdiParent = this;
            ts.Show();
        }

        private void lOADINGGOODSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PackingDept.readytoloading A = new PackingDept.readytoloading();
            A.Show();

            //PackingDept.BarocdePacking pk = new PackingDept.BarocdePacking();
            //pk.MdiParent = this;
            //pk.Show();

        }

        private void nEWCREATEPKLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PackingDept.CreatePackingListPlanning C = new PackingDept.CreatePackingListPlanning();
            C.MdiParent = this;
            C.Show();
        }

        private void fABRICBarcodePrintToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabric.FabricBarcodeStickerPrint C = new FabricBarcodeStickerPrint();
            C.MdiParent = this;
            C.Show();
        }

        private void cUTTINGSECTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mDANUMBERUPDATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EMT_DEPT.MDANUMBERAMENDREQ R = new garment_erp2.EMT_DEPT.MDANUMBERAMENDREQ();
            R.MdiParent = this;
            R.Show();
        }

        private void cREATEDELNOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.CreateDelno R = new ACCOUNT.CreateDelno();
            R.Show();
        }

        private void buyerBarocdeAllocationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PackingDept.BuyerBarcodeAllocation R = new PackingDept.BuyerBarcodeAllocation();
            R.Show();
        }

        private void sampleRequestIDMtgAndInhouseDevelopmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.SampleRequestIDMtgAndInhouseDevelopment R = new sample.SampleRequestIDMtgAndInhouseDevelopment();

            R.Show();
        }

        private void dELNOTLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ACCOUNT.SHIPMENTDELEVERYNOTELIST R = new ACCOUNT.SHIPMENTDELEVERYNOTELIST();
            R.Show();
        }

        private void pACKINGVIEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PackingDept.PACKINGSHIPMENTVIEW A = new PackingDept.PACKINGSHIPMENTVIEW();
            A.Show();
        }

        private void fABRICFORCASTPURCHASEORDERToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fORCASTPURCHASEORDERCONFIRMATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FABRIC_CONFIRMATION.FABRICFORCASTCONFIRMATION F = new FABRIC_CONFIRMATION.FABRICFORCASTCONFIRMATION();
            F.Show();
        }

        private void bUYERENQUIRYToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            sample.BUYERENQUIRYFORM b = new garment_erp2.sample.BUYERENQUIRYFORM();
            //b.MdiParent = this;
            b.Show();
        }

        private void sampleRequestProductionSampleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.ProductionSampleRequestCreate b = new garment_erp2.sample.ProductionSampleRequestCreate();
            //b.MdiParent = this;
            b.Show();
        }

        private void mASTERPRODUCTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {

            PRODUCTION.productionplanning p = new garment_erp2.PRODUCTION.productionplanning();
            p.MdiParent = this;
            p._Mode = "ORDERVIEW";
            p.Show();
        }

        private void cREATEPRODUCTIONPLANNINGToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void pRODUCTIONRESULTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Production_DashBoard.ProductionExecution p = new Production_DashBoard.ProductionExecution();
            //p.MdiParent = this;
            p.Show();
        }

        private void pOWISEPCSRATECONFIRMATIONToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ADMIN.PO_WISE_RATE_CONFIRMATION P = new HRMS_PROJECT.ADMIN.PO_WISE_RATE_CONFIRMATION();
            P.Show();
        }

        private void fABRICIMPORTREADYTOSHIPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IMPORT_DEPT.FabricGoodsReadyToShip R = new IMPORT_DEPT.FabricGoodsReadyToShip();
            R._CTGMODE = "FABRIC";
            R.Show();
        }

        private void iMPORTCLEARANCEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IMPORT_DEPT.IMPORT_CLEARANCE_MENUE R = new IMPORT_DEPT.IMPORT_CLEARANCE_MENUE();
            R.Show();
        }

        private void tRIMIMPORTRDYTOSHIPToolStripMenuItem_Click(object sender, EventArgs e)
        {

            IMPORT_DEPT.FabricGoodsReadyToShip R = new IMPORT_DEPT.FabricGoodsReadyToShip();
            R._CTGMODE = "TRIMS";
            R.Show();
        }

        private void uPDATEOLDSTOCKREADYGOODSPCSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PackingDept.OLDSTOCKREADINGGOODSBALANCEPCS A = new PackingDept.OLDSTOCKREADINGGOODSBALANCEPCS();
            A.Show();
        }

        private void oldStockListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PackingDept.OLDSTOCKREADYGOODSLIST A = new PackingDept.OLDSTOCKREADYGOODSLIST();
            A.Show();
        }

        private void lIVEPACKINGLISTVIEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PackingDept.PACKINGSHIPMENTVIEW A = new PackingDept.PACKINGSHIPMENTVIEW();
            A.Show();
        }
    }
}
