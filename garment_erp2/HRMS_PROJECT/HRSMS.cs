// using Org.BouncyCastle.Utilities.Net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS
{

    public partial class HRSMS : Form
    {
        private int childFormNumber = 0;
        string hostname = null;
        string ipaddress = string.Empty;
        //System.Net.IPHostEntry h = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName());
        TabPage tbp = new TabPage();
        public bool NextTab;
        public bool PreviousTab;
        private int xpos = 0, ypos = 0;

        
        public HRSMS()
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

        private void oPERATIONWISERATEALLOCATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {

            HRMS.powiserateallocation H = new powiserateallocation();
            H.MdiParent = this;
            H.Show(); 
        }

        private void aDDTRANSACTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS.POWISEOPERATIONWISETRANSACTIONFORM H = new POWISEOPERATIONWISETRANSACTIONFORM();
            H.MdiParent = this;
            H.Show();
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
        private void HRSMS_MdiChildActivate(object sender, EventArgs e)
        {

           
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

        private void HRSMS_Load(object sender, EventArgs e)
        {
            try
            {
                
                if (Common.Username1.ToString() != "" && Common.Username1.ToString() != null)
                {
                    this.Text = "ERP System ::    " + "   EURO TROUSER MFG.CO. FZC    " + "    [Logged in user -  " + Common.Username1.ToString() + ",    DEPARTMENT  -   " + Common.department + "   , DATE-   " + DateTime.Now.ToString("dd/MMM/yyyy") + "  ]";

                }
                else
                { this.Text = "ERP System"; }

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.WindowState = FormWindowState.Maximized;
        }

        private void rEPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS.SalaryReport H= new  SalaryReport();
            H.MdiParent = this;
            H.Show();
        }

        private void sAMPLECHARTUPDATEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sample.samplereport s = new garment_erp2.sample.samplereport();
            //s.MdiParent = this;
            s.Show();
        }

        private void HRSMS_MdiChildActivate_1(object sender, EventArgs e)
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

        private void cUTTINGREPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.POWISECUTTING p = new garment_erp2.CUTTING_SECTION.POWISECUTTING();
            p.MdiParent = this;
            p.Show();
        }

        private void aDDOPERATIONNAMEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.AddOperationname H = new HRMS_PROJECT.AddOperationname();
            H.MdiParent = this;
            H.Show(); 
        }

        private void pOLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HRMS_PROJECT.ADMIN.PORATELIST H = new HRMS_PROJECT.ADMIN.PORATELIST();
            H.MdiParent = this;
            H.Show(); 
        }
    }
}
