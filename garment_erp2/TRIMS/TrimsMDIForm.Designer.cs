namespace garment_erp2.TRIMS
{
    partial class TrimsMDIForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TrimsMDIForm));
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
            this.TSButtonHome = new System.Windows.Forms.ToolStripDropDownButton();
            this.MenuHome1 = new System.Windows.Forms.ToolStripMenuItem();
            this.MemuHome2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TSButtonAdmin = new System.Windows.Forms.ToolStripDropDownButton();
            this.ToolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
            this.MenuChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
            this.TSButtonLogout = new System.Windows.Forms.ToolStripButton();
            this.MenuClient1 = new System.Windows.Forms.ToolStripMenuItem();
            this.TSButtonClient = new System.Windows.Forms.ToolStripDropDownButton();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.grvListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ToolStrip1
            // 
            this.ToolStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.ToolStrip1.ImageScalingSize = new System.Drawing.Size(57, 45);
            this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSButtonHome,
            this.ToolStripSeparator3,
            this.TSButtonClient,
            this.ToolStripSeparator1,
            this.TSButtonAdmin,
            this.ToolStripSeparator10,
            this.TSButtonLogout,
            this.toolStripDropDownButton1});
            this.ToolStrip1.Location = new System.Drawing.Point(0, 0);
            this.ToolStrip1.Name = "ToolStrip1";
            this.ToolStrip1.Size = new System.Drawing.Size(1308, 65);
            this.ToolStrip1.TabIndex = 24;
            this.ToolStrip1.Text = "ToolStrip1";
            // 
            // TSButtonHome
            // 
            this.TSButtonHome.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuHome1,
            this.MemuHome2,
            this.toolStripMenuItem1,
            this.toolStripMenuItem3});
            this.TSButtonHome.Image = ((System.Drawing.Image)(resources.GetObject("TSButtonHome.Image")));
            this.TSButtonHome.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TSButtonHome.Name = "TSButtonHome";
            this.TSButtonHome.Size = new System.Drawing.Size(76, 62);
            this.TSButtonHome.Text = "Accessories";
            this.TSButtonHome.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.TSButtonHome.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.TSButtonHome.Click += new System.EventHandler(this.TSButtonHome_Click);
            // 
            // MenuHome1
            // 
            this.MenuHome1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.MenuHome1.Name = "MenuHome1";
            this.MenuHome1.Size = new System.Drawing.Size(218, 22);
            this.MenuHome1.Text = "Purchase Order Approval ";
            this.MenuHome1.Click += new System.EventHandler(this.MenuHome1_Click);
            // 
            // MemuHome2
            // 
            this.MemuHome2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.MemuHome2.Name = "MemuHome2";
            this.MemuHome2.Size = new System.Drawing.Size(218, 22);
            this.MemuHome2.Text = "Common Purchase Order";
            this.MemuHome2.Click += new System.EventHandler(this.MemuHome2_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(218, 22);
            this.toolStripMenuItem1.Text = "Common Purchase Order View";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // ToolStripSeparator3
            // 
            this.ToolStripSeparator3.Name = "ToolStripSeparator3";
            this.ToolStripSeparator3.Size = new System.Drawing.Size(6, 65);
            // 
            // ToolStripSeparator1
            // 
            this.ToolStripSeparator1.Name = "ToolStripSeparator1";
            this.ToolStripSeparator1.Size = new System.Drawing.Size(6, 65);
            // 
            // TSButtonAdmin
            // 
            this.TSButtonAdmin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItem4,
            this.MenuChangePassword});
            this.TSButtonAdmin.Image = ((System.Drawing.Image)(resources.GetObject("TSButtonAdmin.Image")));
            this.TSButtonAdmin.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TSButtonAdmin.Name = "TSButtonAdmin";
            this.TSButtonAdmin.Size = new System.Drawing.Size(70, 62);
            this.TSButtonAdmin.Text = "User";
            this.TSButtonAdmin.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.TSButtonAdmin.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // ToolStripMenuItem4
            // 
            this.ToolStripMenuItem4.Name = "ToolStripMenuItem4";
            this.ToolStripMenuItem4.Size = new System.Drawing.Size(157, 6);
            // 
            // MenuChangePassword
            // 
            this.MenuChangePassword.Name = "MenuChangePassword";
            this.MenuChangePassword.Size = new System.Drawing.Size(160, 22);
            this.MenuChangePassword.Text = "Change Password";
            this.MenuChangePassword.Click += new System.EventHandler(this.MenuChangePassword_Click);
            // 
            // ToolStripSeparator10
            // 
            this.ToolStripSeparator10.Name = "ToolStripSeparator10";
            this.ToolStripSeparator10.Size = new System.Drawing.Size(6, 65);
            // 
            // TSButtonLogout
            // 
            this.TSButtonLogout.Image = ((System.Drawing.Image)(resources.GetObject("TSButtonLogout.Image")));
            this.TSButtonLogout.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TSButtonLogout.Name = "TSButtonLogout";
            this.TSButtonLogout.Size = new System.Drawing.Size(61, 62);
            this.TSButtonLogout.Text = "Quit";
            this.TSButtonLogout.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.TSButtonLogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // MenuClient1
            // 
            this.MenuClient1.Name = "MenuClient1";
            this.MenuClient1.Size = new System.Drawing.Size(152, 22);
            this.MenuClient1.Text = "Trims Stock ";
            // 
            // TSButtonClient
            // 
            this.TSButtonClient.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuClient1});
            this.TSButtonClient.Image = ((System.Drawing.Image)(resources.GetObject("TSButtonClient.Image")));
            this.TSButtonClient.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TSButtonClient.Name = "TSButtonClient";
            this.TSButtonClient.Size = new System.Drawing.Size(79, 62);
            this.TSButtonClient.Text = "Stock Utility ";
            this.TSButtonClient.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.TSButtonClient.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(218, 22);
            this.toolStripMenuItem3.Text = "----------------------------";
            // 
            // toolStripDropDownButton1
            // 
            this.toolStripDropDownButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2,
            this.grvListToolStripMenuItem});
            this.toolStripDropDownButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripDropDownButton1.Image")));
            this.toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            this.toolStripDropDownButton1.Size = new System.Drawing.Size(84, 62);
            this.toolStripDropDownButton1.Text = "Store Section";
            this.toolStripDropDownButton1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.toolStripDropDownButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(152, 22);
            this.toolStripMenuItem2.Text = "Add Grv ";
            // 
            // grvListToolStripMenuItem
            // 
            this.grvListToolStripMenuItem.Name = "grvListToolStripMenuItem";
            this.grvListToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.grvListToolStripMenuItem.Text = "Grv List";
            // 
            // TrimsMDIForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1308, 619);
            this.Controls.Add(this.ToolStrip1);
            this.IsMdiContainer = true;
            this.Name = "TrimsMDIForm";
            this.Text = "TrimsMDIForm";
            this.Load += new System.EventHandler(this.TrimsMDIForm_Load);
            this.ToolStrip1.ResumeLayout(false);
            this.ToolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        internal System.Windows.Forms.ToolStrip ToolStrip1;
        internal System.Windows.Forms.ToolStripDropDownButton TSButtonHome;
        internal System.Windows.Forms.ToolStripMenuItem MenuHome1;
        internal System.Windows.Forms.ToolStripMenuItem MemuHome2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        internal System.Windows.Forms.ToolStripSeparator ToolStripSeparator3;
        internal System.Windows.Forms.ToolStripSeparator ToolStripSeparator1;
        internal System.Windows.Forms.ToolStripDropDownButton TSButtonAdmin;
        internal System.Windows.Forms.ToolStripSeparator ToolStripMenuItem4;
        internal System.Windows.Forms.ToolStripMenuItem MenuChangePassword;
        internal System.Windows.Forms.ToolStripSeparator ToolStripSeparator10;
        internal System.Windows.Forms.ToolStripButton TSButtonLogout;
        internal System.Windows.Forms.ToolStripDropDownButton TSButtonClient;
        internal System.Windows.Forms.ToolStripMenuItem MenuClient1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        internal System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;
        internal System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem grvListToolStripMenuItem;
    }
}



