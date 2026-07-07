namespace garment_erp2.CHECK_LIST_ADMIN
{
    partial class invoicecmreport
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.GVINVOICELIST = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.GVSUMMARY = new System.Windows.Forms.DataGridView();
            this.btnmainmenu = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rbtreadygoods = new System.Windows.Forms.RadioButton();
            this.rbtshiped = new System.Windows.Forms.RadioButton();
            this.chkfcyname = new System.Windows.Forms.CheckBox();
            this.label11 = new System.Windows.Forms.Label();
            this.ddlfactoryname = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.dtpfrom = new System.Windows.Forms.DateTimePicker();
            this.dtpto = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.chkfrom = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtinvoiceno = new System.Windows.Forms.TextBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnPrint_Summary = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVINVOICELIST)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVSUMMARY)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnPrint_Summary);
            this.panel1.Controls.Add(this.btnPrint);
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Controls.Add(this.btnmainmenu);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1345, 706);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(11, 139);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1333, 562);
            this.tabControl1.TabIndex = 4;
            // 
            // tabPage1
            // 
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.GVINVOICELIST);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1325, 536);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "DETAILS ::";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // GVINVOICELIST
            // 
            this.GVINVOICELIST.AllowUserToAddRows = false;
            this.GVINVOICELIST.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVINVOICELIST.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GVINVOICELIST.Location = new System.Drawing.Point(3, 3);
            this.GVINVOICELIST.Name = "GVINVOICELIST";
            this.GVINVOICELIST.ReadOnly = true;
            this.GVINVOICELIST.Size = new System.Drawing.Size(1317, 528);
            this.GVINVOICELIST.TabIndex = 0;
            this.GVINVOICELIST.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.GVINVOICELIST.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVINVOICELIST_RowPostPaint);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.GVSUMMARY);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1325, 536);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "MONTHLY Summary REPORT";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // GVSUMMARY
            // 
            this.GVSUMMARY.AllowUserToAddRows = false;
            this.GVSUMMARY.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVSUMMARY.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GVSUMMARY.Location = new System.Drawing.Point(3, 3);
            this.GVSUMMARY.Name = "GVSUMMARY";
            this.GVSUMMARY.ReadOnly = true;
            this.GVSUMMARY.Size = new System.Drawing.Size(1319, 530);
            this.GVSUMMARY.TabIndex = 1;
            this.GVSUMMARY.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVSUMMARY_RowPostPaint_1);
            // 
            // btnmainmenu
            // 
            this.btnmainmenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnmainmenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmainmenu.Location = new System.Drawing.Point(1157, 11);
            this.btnmainmenu.Name = "btnmainmenu";
            this.btnmainmenu.Size = new System.Drawing.Size(183, 109);
            this.btnmainmenu.TabIndex = 3;
            this.btnmainmenu.Text = "MAIN MENU";
            this.btnmainmenu.UseVisualStyleBackColor = false;
            this.btnmainmenu.Click += new System.EventHandler(this.btnmainmenu_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.chkfcyname);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.ddlfactoryname);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.dtpfrom);
            this.panel2.Controls.Add(this.dtpto);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.chkfrom);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.txtinvoiceno);
            this.panel2.Location = new System.Drawing.Point(11, 11);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(933, 109);
            this.panel2.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.rbtreadygoods);
            this.panel3.Controls.Add(this.rbtshiped);
            this.panel3.Location = new System.Drawing.Point(643, 11);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(240, 33);
            this.panel3.TabIndex = 256;
            // 
            // rbtreadygoods
            // 
            this.rbtreadygoods.AutoSize = true;
            this.rbtreadygoods.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtreadygoods.Location = new System.Drawing.Point(110, 3);
            this.rbtreadygoods.Name = "rbtreadygoods";
            this.rbtreadygoods.Size = new System.Drawing.Size(129, 21);
            this.rbtreadygoods.TabIndex = 1;
            this.rbtreadygoods.TabStop = true;
            this.rbtreadygoods.Text = "READY GOODS";
            this.rbtreadygoods.UseVisualStyleBackColor = true;
            // 
            // rbtshiped
            // 
            this.rbtshiped.AutoSize = true;
            this.rbtshiped.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtshiped.Location = new System.Drawing.Point(16, 4);
            this.rbtshiped.Name = "rbtshiped";
            this.rbtshiped.Size = new System.Drawing.Size(76, 21);
            this.rbtshiped.TabIndex = 0;
            this.rbtshiped.TabStop = true;
            this.rbtshiped.Text = "SHIPED";
            this.rbtshiped.UseVisualStyleBackColor = true;
            // 
            // chkfcyname
            // 
            this.chkfcyname.AutoSize = true;
            this.chkfcyname.Location = new System.Drawing.Point(339, 70);
            this.chkfcyname.Name = "chkfcyname";
            this.chkfcyname.Size = new System.Drawing.Size(15, 14);
            this.chkfcyname.TabIndex = 255;
            this.chkfcyname.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(362, 68);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(123, 15);
            this.label11.TabIndex = 254;
            this.label11.Text = "FACTORY NAME ::";
            // 
            // ddlfactoryname
            // 
            this.ddlfactoryname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlfactoryname.FormattingEnabled = true;
            this.ddlfactoryname.Items.AddRange(new object[] {
            "EURO",
            "UGF",
            "INDIA"});
            this.ddlfactoryname.Location = new System.Drawing.Point(491, 70);
            this.ddlfactoryname.Name = "ddlfactoryname";
            this.ddlfactoryname.Size = new System.Drawing.Size(126, 21);
            this.ddlfactoryname.TabIndex = 253;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(643, 54);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(240, 50);
            this.button1.TabIndex = 33;
            this.button1.Text = "SEARCH";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dtpfrom
            // 
            this.dtpfrom.Location = new System.Drawing.Point(106, 20);
            this.dtpfrom.Name = "dtpfrom";
            this.dtpfrom.Size = new System.Drawing.Size(199, 20);
            this.dtpfrom.TabIndex = 32;
            // 
            // dtpto
            // 
            this.dtpto.Location = new System.Drawing.Point(374, 20);
            this.dtpto.Name = "dtpto";
            this.dtpto.Size = new System.Drawing.Size(243, 20);
            this.dtpto.TabIndex = 31;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(336, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 17);
            this.label2.TabIndex = 30;
            this.label2.Text = "TO ";
            // 
            // chkfrom
            // 
            this.chkfrom.AutoSize = true;
            this.chkfrom.Location = new System.Drawing.Point(8, 20);
            this.chkfrom.Name = "chkfrom";
            this.chkfrom.Size = new System.Drawing.Size(60, 17);
            this.chkfrom.TabIndex = 29;
            this.chkfrom.Text = "FROM ";
            this.chkfrom.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 17);
            this.label1.TabIndex = 28;
            this.label1.Text = "INVOICE NO :";
            // 
            // txtinvoiceno
            // 
            this.txtinvoiceno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtinvoiceno.Location = new System.Drawing.Point(106, 66);
            this.txtinvoiceno.Name = "txtinvoiceno";
            this.txtinvoiceno.Size = new System.Drawing.Size(199, 20);
            this.txtinvoiceno.TabIndex = 27;
            this.txtinvoiceno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtinvoiceno_KeyDown);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Location = new System.Drawing.Point(950, 11);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(201, 50);
            this.btnPrint.TabIndex = 34;
            this.btnPrint.Text = "&Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnPrint_Summary
            // 
            this.btnPrint_Summary.BackColor = System.Drawing.Color.White;
            this.btnPrint_Summary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint_Summary.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint_Summary.Location = new System.Drawing.Point(950, 70);
            this.btnPrint_Summary.Name = "btnPrint_Summary";
            this.btnPrint_Summary.Size = new System.Drawing.Size(201, 50);
            this.btnPrint_Summary.TabIndex = 35;
            this.btnPrint_Summary.Text = "&Summary";
            this.btnPrint_Summary.UseVisualStyleBackColor = false;
            this.btnPrint_Summary.Click += new System.EventHandler(this.btnPrint_Summary_Click);
            // 
            // invoicecmreport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1345, 706);
            this.Controls.Add(this.panel1);
            this.Name = "invoicecmreport";
            this.Text = "INVOICE CM REPORT";
            this.Load += new System.EventHandler(this.invoicecmreport_Load);
            this.panel1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.GVINVOICELIST)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.GVSUMMARY)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView GVINVOICELIST;
        private System.Windows.Forms.Button btnmainmenu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtinvoiceno;
        private System.Windows.Forms.DateTimePicker dtpfrom;
        private System.Windows.Forms.DateTimePicker dtpto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkfrom;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox chkfcyname;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox ddlfactoryname;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rbtreadygoods;
        private System.Windows.Forms.RadioButton rbtshiped;
        private System.Windows.Forms.DataGridView GVSUMMARY;
        private System.Windows.Forms.Button btnPrint_Summary;
        private System.Windows.Forms.Button btnPrint;
    }
}