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
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.GVINVOICELIST = new System.Windows.Forms.DataGridView();
            this.panel4 = new System.Windows.Forms.Panel();
            this.GVSUMMARY = new System.Windows.Forms.DataGridView();
            this.btnmainmenu = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtinvoiceno = new System.Windows.Forms.TextBox();
            this.chkfrom = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpto = new System.Windows.Forms.DateTimePicker();
            this.dtpfrom = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVINVOICELIST)).BeginInit();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVSUMMARY)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnmainmenu);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1286, 706);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.dtpfrom);
            this.panel2.Controls.Add(this.dtpto);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.chkfrom);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.txtinvoiceno);
            this.panel2.Location = new System.Drawing.Point(11, 11);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(923, 109);
            this.panel2.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.GVINVOICELIST);
            this.panel3.Location = new System.Drawing.Point(11, 139);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(923, 560);
            this.panel3.TabIndex = 1;
            // 
            // GVINVOICELIST
            // 
            this.GVINVOICELIST.AllowUserToAddRows = false;
            this.GVINVOICELIST.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVINVOICELIST.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GVINVOICELIST.Location = new System.Drawing.Point(0, 0);
            this.GVINVOICELIST.Name = "GVINVOICELIST";
            this.GVINVOICELIST.ReadOnly = true;
            this.GVINVOICELIST.Size = new System.Drawing.Size(921, 558);
            this.GVINVOICELIST.TabIndex = 0;
            this.GVINVOICELIST.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVINVOICELIST_RowPostPaint);
            this.GVINVOICELIST.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.GVSUMMARY);
            this.panel4.Location = new System.Drawing.Point(940, 138);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(333, 563);
            this.panel4.TabIndex = 2;
            // 
            // GVSUMMARY
            // 
            this.GVSUMMARY.AllowUserToAddRows = false;
            this.GVSUMMARY.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVSUMMARY.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GVSUMMARY.Location = new System.Drawing.Point(0, 0);
            this.GVSUMMARY.Name = "GVSUMMARY";
            this.GVSUMMARY.ReadOnly = true;
            this.GVSUMMARY.Size = new System.Drawing.Size(331, 561);
            this.GVSUMMARY.TabIndex = 0;
            this.GVSUMMARY.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVSUMMARY_RowPostPaint);
            // 
            // btnmainmenu
            // 
            this.btnmainmenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnmainmenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmainmenu.Location = new System.Drawing.Point(950, 11);
            this.btnmainmenu.Name = "btnmainmenu";
            this.btnmainmenu.Size = new System.Drawing.Size(322, 109);
            this.btnmainmenu.TabIndex = 3;
            this.btnmainmenu.Text = "MAIN MENU";
            this.btnmainmenu.UseVisualStyleBackColor = false;
            this.btnmainmenu.Click += new System.EventHandler(this.btnmainmenu_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 17);
            this.label1.TabIndex = 28;
            this.label1.Text = "INVOICE NO :";
            // 
            // txtinvoiceno
            // 
            this.txtinvoiceno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtinvoiceno.Location = new System.Drawing.Point(106, 74);
            this.txtinvoiceno.Name = "txtinvoiceno";
            this.txtinvoiceno.Size = new System.Drawing.Size(223, 20);
            this.txtinvoiceno.TabIndex = 27;
            this.txtinvoiceno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtinvoiceno_KeyDown);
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
            // dtpto
            // 
            this.dtpto.Location = new System.Drawing.Point(374, 20);
            this.dtpto.Name = "dtpto";
            this.dtpto.Size = new System.Drawing.Size(200, 20);
            this.dtpto.TabIndex = 31;
            // 
            // dtpfrom
            // 
            this.dtpfrom.Location = new System.Drawing.Point(106, 20);
            this.dtpfrom.Name = "dtpfrom";
            this.dtpfrom.Size = new System.Drawing.Size(224, 20);
            this.dtpfrom.TabIndex = 32;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(478, 58);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(96, 33);
            this.button1.TabIndex = 33;
            this.button1.Text = "SEARCH";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // invoicecmreport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1286, 706);
            this.Controls.Add(this.panel1);
            this.Name = "invoicecmreport";
            this.Text = "INVOICE CM REPORT";
            this.Load += new System.EventHandler(this.invoicecmreport_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.GVINVOICELIST)).EndInit();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.GVSUMMARY)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView GVINVOICELIST;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.DataGridView GVSUMMARY;
        private System.Windows.Forms.Button btnmainmenu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtinvoiceno;
        private System.Windows.Forms.DateTimePicker dtpfrom;
        private System.Windows.Forms.DateTimePicker dtpto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkfrom;
        private System.Windows.Forms.Button button1;
    }
}