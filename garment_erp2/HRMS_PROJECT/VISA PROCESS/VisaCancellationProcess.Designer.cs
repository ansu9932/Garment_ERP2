namespace garment_erp2.HRMS_PROJECT.VISA_PROCESS
{
    partial class VisaCancellationProcess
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
            this.panel4 = new System.Windows.Forms.Panel();
            this.rbtvisarenewal = new System.Windows.Forms.RadioButton();
            this.rbtcancellation = new System.Windows.Forms.RadioButton();
            this.pnlCharges = new System.Windows.Forms.Panel();
            this.ddlMainCtg = new System.Windows.Forms.ComboBox();
            this.gvVisaAppExpences = new System.Windows.Forms.DataGridView();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rbtCheque = new System.Windows.Forms.RadioButton();
            this.rbtCash = new System.Windows.Forms.RadioButton();
            this.ddlvisaType = new System.Windows.Forms.ComboBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.gvVisaAppProcss = new System.Windows.Forms.DataGridView();
            this.chkselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.lbltext = new System.Windows.Forms.Label();
            this.rbtVisaStamping = new System.Windows.Forms.RadioButton();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.pnlCharges.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVisaAppExpences)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVisaAppProcss)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.rbtVisaStamping);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.pnlCharges);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.gvVisaAppProcss);
            this.panel1.Controls.Add(this.lbltext);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1320, 616);
            this.panel1.TabIndex = 7;
            // 
            // panel4
            // 
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.rbtvisarenewal);
            this.panel4.Controls.Add(this.rbtcancellation);
            this.panel4.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel4.Location = new System.Drawing.Point(21, 11);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(407, 31);
            this.panel4.TabIndex = 473;
            // 
            // rbtvisarenewal
            // 
            this.rbtvisarenewal.AutoSize = true;
            this.rbtvisarenewal.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.rbtvisarenewal.Location = new System.Drawing.Point(211, 3);
            this.rbtvisarenewal.Name = "rbtvisarenewal";
            this.rbtvisarenewal.Size = new System.Drawing.Size(152, 20);
            this.rbtvisarenewal.TabIndex = 472;
            this.rbtvisarenewal.Text = "Ready To VisaRenewal";
            this.rbtvisarenewal.UseVisualStyleBackColor = true;
            this.rbtvisarenewal.CheckedChanged += new System.EventHandler(this.rbttermination_CheckedChanged);
            // 
            // rbtcancellation
            // 
            this.rbtcancellation.AutoSize = true;
            this.rbtcancellation.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.rbtcancellation.Location = new System.Drawing.Point(6, 3);
            this.rbtcancellation.Name = "rbtcancellation";
            this.rbtcancellation.Size = new System.Drawing.Size(191, 20);
            this.rbtcancellation.TabIndex = 471;
            this.rbtcancellation.Text = "READY TO CANCELLATION";
            this.rbtcancellation.UseVisualStyleBackColor = true;
            this.rbtcancellation.CheckedChanged += new System.EventHandler(this.rbtcancellation_CheckedChanged);
            // 
            // pnlCharges
            // 
            this.pnlCharges.BackColor = System.Drawing.Color.Transparent;
            this.pnlCharges.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCharges.Controls.Add(this.ddlMainCtg);
            this.pnlCharges.Controls.Add(this.gvVisaAppExpences);
            this.pnlCharges.Controls.Add(this.label2);
            this.pnlCharges.Location = new System.Drawing.Point(434, 372);
            this.pnlCharges.Name = "pnlCharges";
            this.pnlCharges.Size = new System.Drawing.Size(871, 200);
            this.pnlCharges.TabIndex = 433;
            // 
            // ddlMainCtg
            // 
            this.ddlMainCtg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlMainCtg.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlMainCtg.FormattingEnabled = true;
            this.ddlMainCtg.Location = new System.Drawing.Point(152, 3);
            this.ddlMainCtg.Name = "ddlMainCtg";
            this.ddlMainCtg.Size = new System.Drawing.Size(360, 24);
            this.ddlMainCtg.TabIndex = 431;
            this.ddlMainCtg.SelectedIndexChanged += new System.EventHandler(this.ddlMainCtg_SelectedIndexChanged);
            this.ddlMainCtg.SelectedValueChanged += new System.EventHandler(this.ddlMainCtg_SelectedValueChanged);
            // 
            // gvVisaAppExpences
            // 
            this.gvVisaAppExpences.AllowUserToAddRows = false;
            this.gvVisaAppExpences.AllowUserToDeleteRows = false;
            this.gvVisaAppExpences.BackgroundColor = System.Drawing.Color.DarkGray;
            this.gvVisaAppExpences.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvVisaAppExpences.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn1});
            this.gvVisaAppExpences.Location = new System.Drawing.Point(15, 33);
            this.gvVisaAppExpences.Name = "gvVisaAppExpences";
            this.gvVisaAppExpences.Size = new System.Drawing.Size(834, 162);
            this.gvVisaAppExpences.TabIndex = 422;
            this.gvVisaAppExpences.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvVisaAppExpences_CellContentClick);
            this.gvVisaAppExpences.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvVisaAppExpences_CurrentCellDirtyStateChanged);
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(15, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 17);
            this.label2.TabIndex = 430;
            this.label2.Text = "Select Main Ctg :";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(166, 59);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(157, 41);
            this.button2.TabIndex = 421;
            this.button2.Text = "&UnSelect All";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(21, 59);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(129, 41);
            this.button1.TabIndex = 420;
            this.button1.Text = "&Select All";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.ddlvisaType);
            this.panel2.Controls.Add(this.btnClear);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Location = new System.Drawing.Point(21, 372);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(407, 200);
            this.panel2.TabIndex = 419;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 17);
            this.label1.TabIndex = 431;
            this.label1.Text = "Payment Mode ";
            this.label1.Visible = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.rbtCheque);
            this.panel3.Controls.Add(this.rbtCash);
            this.panel3.Location = new System.Drawing.Point(117, 66);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(246, 27);
            this.panel3.TabIndex = 430;
            this.panel3.Visible = false;
            // 
            // rbtCheque
            // 
            this.rbtCheque.AutoSize = true;
            this.rbtCheque.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtCheque.Location = new System.Drawing.Point(93, 3);
            this.rbtCheque.Name = "rbtCheque";
            this.rbtCheque.Size = new System.Drawing.Size(90, 21);
            this.rbtCheque.TabIndex = 432;
            this.rbtCheque.Text = "CHEQUE";
            this.rbtCheque.UseVisualStyleBackColor = true;
            // 
            // rbtCash
            // 
            this.rbtCash.AutoSize = true;
            this.rbtCash.Checked = true;
            this.rbtCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtCash.Location = new System.Drawing.Point(3, 3);
            this.rbtCash.Name = "rbtCash";
            this.rbtCash.Size = new System.Drawing.Size(67, 21);
            this.rbtCash.TabIndex = 431;
            this.rbtCash.TabStop = true;
            this.rbtCash.Text = "CASH";
            this.rbtCash.UseVisualStyleBackColor = true;
            // 
            // ddlvisaType
            // 
            this.ddlvisaType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlvisaType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlvisaType.FormattingEnabled = true;
            this.ddlvisaType.Location = new System.Drawing.Point(3, 29);
            this.ddlvisaType.Name = "ddlvisaType";
            this.ddlvisaType.Size = new System.Drawing.Size(360, 24);
            this.ddlvisaType.TabIndex = 428;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(262, 113);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(101, 30);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "&Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(3, 6);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(80, 17);
            this.label14.TabIndex = 429;
            this.label14.Text = "VISA TYPE ";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(117, 113);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(117, 32);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // gvVisaAppProcss
            // 
            this.gvVisaAppProcss.AllowUserToAddRows = false;
            this.gvVisaAppProcss.AllowUserToDeleteRows = false;
            this.gvVisaAppProcss.BackgroundColor = System.Drawing.Color.DarkGray;
            this.gvVisaAppProcss.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvVisaAppProcss.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect});
            this.gvVisaAppProcss.Location = new System.Drawing.Point(21, 106);
            this.gvVisaAppProcss.Name = "gvVisaAppProcss";
            this.gvVisaAppProcss.Size = new System.Drawing.Size(1284, 260);
            this.gvVisaAppProcss.TabIndex = 418;
            this.gvVisaAppProcss.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvVisaAppProcss_CurrentCellDirtyStateChanged);
            // 
            // chkselect
            // 
            this.chkselect.Frozen = true;
            this.chkselect.HeaderText = "Select";
            this.chkselect.Name = "chkselect";
            // 
            // lbltext
            // 
            this.lbltext.AutoSize = true;
            this.lbltext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lbltext.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltext.Font = new System.Drawing.Font("Times New Roman", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltext.Location = new System.Drawing.Point(470, 11);
            this.lbltext.Name = "lbltext";
            this.lbltext.Size = new System.Drawing.Size(693, 41);
            this.lbltext.TabIndex = 411;
            this.lbltext.Text = "VISA CANCELLATION/RENEWAL PROCESS";
            // 
            // rbtVisaStamping
            // 
            this.rbtVisaStamping.AutoSize = true;
            this.rbtVisaStamping.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.rbtVisaStamping.Location = new System.Drawing.Point(351, 75);
            this.rbtVisaStamping.Name = "rbtVisaStamping";
            this.rbtVisaStamping.Size = new System.Drawing.Size(148, 18);
            this.rbtVisaStamping.TabIndex = 474;
            this.rbtVisaStamping.Text = "Ready To Visa Stamping";
            this.rbtVisaStamping.UseVisualStyleBackColor = true;
            this.rbtVisaStamping.Visible = false;
            // 
            // VisaCancellationProcess
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1320, 616);
            this.Controls.Add(this.panel1);
            this.Name = "VisaCancellationProcess";
            this.Text = "VisaCancellationProcess";
            this.Load += new System.EventHandler(this.VisaCancellationProcess_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.pnlCharges.ResumeLayout(false);
            this.pnlCharges.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVisaAppExpences)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVisaAppProcss)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlCharges;
        private System.Windows.Forms.ComboBox ddlMainCtg;
        private System.Windows.Forms.DataGridView gvVisaAppExpences;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rbtCheque;
        private System.Windows.Forms.RadioButton rbtCash;
        private System.Windows.Forms.ComboBox ddlvisaType;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView gvVisaAppProcss;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect;
        private System.Windows.Forms.Label lbltext;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.RadioButton rbtvisarenewal;
        private System.Windows.Forms.RadioButton rbtcancellation;
        private System.Windows.Forms.RadioButton rbtVisaStamping;
    }
}