using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.MASTERMDI.CUTTING_DEPT
{
    public partial class CUTTINGDEPT : Form
    {
        string hostname = null;
        string ipaddress = string.Empty;
        System.Net.IPHostEntry h = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName());

        TabPage tbp = new TabPage();
        public bool NextTab;
        public bool PreviousTab;
        private int xpos = 0, ypos = 0;

        private int childFormNumber = 0; 
        
        public CUTTINGDEPT()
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

        private void mASTERUPDATEPOSIZEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 F = new Form3();
            F.MdiParent = this;
            F.Show();
        }

        private void CUTTINGDEPT_Load(object sender, EventArgs e)
        {
            
            try
            {
                //timer2.Start();
                ipaddress = (((IPAddress)h.AddressList.GetValue(0)).ToString());
                hostname = Dns.GetHostName();
                string username = Environment.UserName;

                notifyIcon1.ShowBalloonTip(2000, " INDIA FACTORY", "Welcome, " + Common.Username1 + "  COMPUTER NAME " + hostname + " !", ToolTipIcon.Info);

                notifyIcon1.Visible = true;
                //timer1.Enabled = true;

                if (Common.Username1.ToString() != "" && Common.Username1.ToString() != null)
                {
                    this.Text = "ERP System ::    " + "   INDIA FACTORY    " + "    [Logged in user -  " + Common.Username1.ToString() + ",    DEPARTMENT  -   " + Common.department + "   , DATE-   " + DateTime.Now.ToString("dd/MMM/yyyy") + "  ]";

                    xpos = label1.Location.X;
                    ypos = label1.Location.Y;
                    timer2.Start();
                }
                else
                { this.Text = "ERP System"; }

             
               

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void changePassowrdToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Changepassword c = new Changepassword();
            c.MdiParent = this;
            c.Show();
        }

        private void fABRICPACKINGLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fabricstore.pklistdetails p = new garment_erp2.fabricstore.pklistdetails();
            p.MdiParent = this;
            p.Show();
        }

        private void fABRICAVAILABLESTOCKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Admin.Fabric_Availabel f = new garment_erp2.Admin.Fabric_Availabel();
            f.MdiParent = this;
            f.Show();
        }

        private void tRIMSSTOCKDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Trims.trimsstockdetails t = new garment_erp2.Trims.trimsstockdetails();
            t.Show();
        }

        private void pODETAILSToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            PRODUCTION.PODETAILS p = new garment_erp2.PRODUCTION.PODETAILS();
            p.Show();
        }

        private void cuttingReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.finalcuttingreport_summarylist f = new garment_erp2.CUTTING_SECTION.finalcuttingreport_summarylist();
            f.Show();
        }

        private void pACKINGSUMMARYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PACKING_DEPT.PACKINGSUMMARY psum = new garment_erp2.PACKING_DEPT.PACKINGSUMMARY();
            psum.Show();
        }

        private void bOMLISTToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            sample.newbomlist B = new garment_erp2.sample.newbomlist();
            B.Show();
        }

        private void cREATEMARKERPLANNINGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.createmarkerplanningmode N = new garment_erp2.CUTTING_SECTION.createmarkerplanningmode();
            N.MdiParent = this;
            N.Show();
        }

        private void nEWMARKERPLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.NEWMARKERFORMAT N = new garment_erp2.CUTTING_SECTION.NEWMARKERFORMAT();
            N.MdiParent = this;
            N.Show();
        }

        private void fABRICCUTTINGLAYWISEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.fabricreadytocut f = new garment_erp2.CUTTING_SECTION.fabricreadytocut();
            f.MdiParent = this;
            f.Show();
        }

        private void cUTTINGPARTYWISELISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.POWISECUTTING p = new garment_erp2.CUTTING_SECTION.POWISECUTTING();
            p.MdiParent = this;
            p.Show();
        }

        private void ccToolsToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (!ccToolsToolStripMenuItem2.Checked)
            {

                ccToolprocess.Start();
                ccToolsToolStripMenuItem2.Checked = true;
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

        private void calenderToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (monthCalendar1.Visible)
                monthCalendar1.Visible = false;
            else
                monthCalendar1.Visible = true;
        }

        private void exITToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            logged_OUT(Common.UserID);
            Application.Exit();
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
    }
}
