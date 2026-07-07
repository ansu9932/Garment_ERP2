using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net;

namespace garment_erp2
{
    public partial class MachineryChartMDI : Form
    {
        string hostname = null;
        string ipaddress = string.Empty;
        System.Net.IPHostEntry h = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName());
        TabPage tbp = new TabPage();
        public bool NextTab;
        public bool PreviousTab;
        private int xpos = 0, ypos = 0;

        private int childFormNumber = 0;

        public MachineryChartMDI()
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
        private void mACHINERYBRANDDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MACHINERY_CHART.MachineBrandCreate C = new garment_erp2.MACHINERY_CHART.MachineBrandCreate();
            C.Show();
        }

        private void MachineryChartMDI_Load(object sender, EventArgs e)
        {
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
                    this.Text = "ERP System ::    " + "   EURO TROUSER MFG.CO. FZC    " + "    [ Logged in user -  " + Common.Username1.ToString() + ",    DEPARTMENT  -   " + Common.department + "   , DATE-   " + DateTime.Now.ToString("dd/MMM/yyyy") + "  ]";

                    xpos = label1.Location.X;
                    ypos = label1.Location.Y;
                    timer2.Start();
                }
                else
                { this.Text = "ERP System"; }

                //assign_merch();
                tmr_enquiry.Enabled = false;
                tmr_enquiry.Stop();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void mACHINERYBRANDDETAILSToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            MACHINERY_CHART.MachineBrandCreate C = new garment_erp2.MACHINERY_CHART.MachineBrandCreate();
            C.Show();
        }

        private void mACHINERYDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MACHINERY_CHART.MACHINERYDETAILS M = new garment_erp2.MACHINERY_CHART.MACHINERYDETAILS();
            M.Show();
        }

        private void pURCHASEMACHINERYPARTSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MACHINERY_CHART.machinerycomponentpurchase M = new garment_erp2.MACHINERY_CHART.machinerycomponentpurchase();
            M.Show();
        }

        private void pURCHASEMACHINERYPARTSDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MACHINERY_CHART.machinerypartdetails M = new garment_erp2.MACHINERY_CHART.machinerypartdetails();
            M.Show();
        }

        private void pURCHASEMACHINERYDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MACHINERY_CHART.machinerypartsdetails M = new garment_erp2.MACHINERY_CHART.machinerypartsdetails();
            M.Show();
        }

        private void gRVPURCHASEMACHINERYToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void gRVPURCHASEMACHINERYPARTSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void aDDCASHREQUISITIONSHEEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PETTYCASH.s C = new garment_erp2.PETTYCASH.s();
            C.Show();
        }

        private void machineryPartIssuedDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MACHINERY_CHART.GetMachineryPartStockList M = new garment_erp2.MACHINERY_CHART.GetMachineryPartStockList();
            M.Show();

        }

        private void pETTYCASHLISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PETTYCASH.PETTYCASHLIST p = new garment_erp2.PETTYCASH.PETTYCASHLIST();
            p.Show();
        }
    }
}
