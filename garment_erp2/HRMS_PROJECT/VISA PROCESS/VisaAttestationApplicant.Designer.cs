namespace garment_erp2.HRMS_PROJECT.VISA_PROCESS
{
    partial class VisaAttestationApplicant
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
            this.pnlCharges = new System.Windows.Forms.Panel();
            this.gvVisaAttesCharges = new System.Windows.Forms.DataGridView();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ddlMainCtg = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.chkIsPaidByCmp = new System.Windows.Forms.CheckBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblsendingdate = new System.Windows.Forms.Label();
            this.dtpsendingdate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.rbtEmail = new System.Windows.Forms.RadioButton();
            this.rbtCourier = new System.Windows.Forms.RadioButton();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rbtCheque = new System.Windows.Forms.RadioButton();
            this.rbtCash = new System.Windows.Forms.RadioButton();
            this.lblsendingtype = new System.Windows.Forms.Label();
            this.txtemailid = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.gvVsaAtt = new System.Windows.Forms.DataGridView();
            this.chkselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label5 = new System.Windows.Forms.Label();
            this.dataGridViewCheckBoxColumn2 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel1.SuspendLayout();
            this.pnlCharges.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVisaAttesCharges)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVsaAtt)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pnlCharges);
            this.panel1.Controls.Add(this.chkIsPaidByCmp);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.gvVsaAtt);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1310, 618);
            this.panel1.TabIndex = 7;
            // 
            // pnlCharges
            // 
            this.pnlCharges.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlCharges.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCharges.Controls.Add(this.gvVisaAttesCharges);
            this.pnlCharges.Controls.Add(this.ddlMainCtg);
            this.pnlCharges.Controls.Add(this.label2);
            this.pnlCharges.Location = new System.Drawing.Point(371, 365);
            this.pnlCharges.Name = "pnlCharges";
            this.pnlCharges.Size = new System.Drawing.Size(921, 240);
            this.pnlCharges.TabIndex = 432;
            this.pnlCharges.Visible = false;
            // 
            // gvVisaAttesCharges
            // 
            this.gvVisaAttesCharges.AllowUserToAddRows = false;
            this.gvVisaAttesCharges.AllowUserToDeleteRows = false;
            this.gvVisaAttesCharges.BackgroundColor = System.Drawing.Color.AliceBlue;
            this.gvVisaAttesCharges.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvVisaAttesCharges.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn1});
            this.gvVisaAttesCharges.Location = new System.Drawing.Point(15, 31);
            this.gvVisaAttesCharges.Name = "gvVisaAttesCharges";
            this.gvVisaAttesCharges.Size = new System.Drawing.Size(860, 192);
            this.gvVisaAttesCharges.TabIndex = 422;
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // ddlMainCtg
            // 
            this.ddlMainCtg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlMainCtg.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlMainCtg.FormattingEnabled = true;
            this.ddlMainCtg.Location = new System.Drawing.Point(152, 3);
            this.ddlMainCtg.Name = "ddlMainCtg";
            this.ddlMainCtg.Size = new System.Drawing.Size(723, 24);
            this.ddlMainCtg.TabIndex = 431;
            this.ddlMainCtg.SelectedIndexChanged += new System.EventHandler(this.ddlMainCtg_SelectedIndexChanged);
            this.ddlMainCtg.SelectedValueChanged += new System.EventHandler(this.ddlMainCtg_SelectedValueChanged);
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
            // chkIsPaidByCmp
            // 
            this.chkIsPaidByCmp.AutoSize = true;
            this.chkIsPaidByCmp.Location = new System.Drawing.Point(371, 344);
            this.chkIsPaidByCmp.Name = "chkIsPaidByCmp";
            this.chkIsPaidByCmp.Size = new System.Drawing.Size(136, 17);
            this.chkIsPaidByCmp.TabIndex = 423;
            this.chkIsPaidByCmp.Text = "PAID BY COMPANY..?";
            this.chkIsPaidByCmp.UseVisualStyleBackColor = true;
            this.chkIsPaidByCmp.CheckedChanged += new System.EventHandler(this.chkIsPaidByCmp_CheckedChanged);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(165, 5);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(157, 44);
            this.button2.TabIndex = 421;
            this.button2.Text = "&UnSelect All";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(21, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(129, 44);
            this.button1.TabIndex = 420;
            this.button1.Text = "&Select All";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lblsendingdate);
            this.panel2.Controls.Add(this.dtpsendingdate);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.lblsendingtype);
            this.panel2.Controls.Add(this.txtemailid);
            this.panel2.Controls.Add(this.btnClear);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Location = new System.Drawing.Point(21, 339);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(344, 266);
            this.panel2.TabIndex = 419;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // lblsendingdate
            // 
            this.lblsendingdate.AutoSize = true;
            this.lblsendingdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsendingdate.Location = new System.Drawing.Point(7, 122);
            this.lblsendingdate.Name = "lblsendingdate";
            this.lblsendingdate.Size = new System.Drawing.Size(82, 15);
            this.lblsendingdate.TabIndex = 439;
            this.lblsendingdate.Text = "Email Ref ::";
            // 
            // dtpsendingdate
            // 
            this.dtpsendingdate.Location = new System.Drawing.Point(6, 140);
            this.dtpsendingdate.Name = "dtpsendingdate";
            this.dtpsendingdate.Size = new System.Drawing.Size(329, 20);
            this.dtpsendingdate.TabIndex = 438;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 55);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 17);
            this.label4.TabIndex = 436;
            this.label4.Text = "Sending Way ::";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 17);
            this.label3.TabIndex = 434;
            this.label3.Text = "Payment Mode ";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.rbtEmail);
            this.panel4.Controls.Add(this.rbtCourier);
            this.panel4.Location = new System.Drawing.Point(6, 75);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(326, 27);
            this.panel4.TabIndex = 435;
            // 
            // rbtEmail
            // 
            this.rbtEmail.AutoSize = true;
            this.rbtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtEmail.Location = new System.Drawing.Point(109, 1);
            this.rbtEmail.Name = "rbtEmail";
            this.rbtEmail.Size = new System.Drawing.Size(81, 21);
            this.rbtEmail.TabIndex = 432;
            this.rbtEmail.Text = "EMAIL :";
            this.rbtEmail.UseVisualStyleBackColor = true;
            this.rbtEmail.CheckedChanged += new System.EventHandler(this.rbtEmail_CheckedChanged);
            // 
            // rbtCourier
            // 
            this.rbtCourier.AutoSize = true;
            this.rbtCourier.Checked = true;
            this.rbtCourier.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtCourier.Location = new System.Drawing.Point(3, 0);
            this.rbtCourier.Name = "rbtCourier";
            this.rbtCourier.Size = new System.Drawing.Size(100, 21);
            this.rbtCourier.TabIndex = 431;
            this.rbtCourier.TabStop = true;
            this.rbtCourier.Text = "COURIER ";
            this.rbtCourier.UseVisualStyleBackColor = true;
            this.rbtCourier.CheckedChanged += new System.EventHandler(this.rbtCourier_CheckedChanged);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.rbtCheque);
            this.panel3.Controls.Add(this.rbtCash);
            this.panel3.Location = new System.Drawing.Point(6, 25);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(329, 27);
            this.panel3.TabIndex = 433;
            // 
            // rbtCheque
            // 
            this.rbtCheque.AutoSize = true;
            this.rbtCheque.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtCheque.Location = new System.Drawing.Point(112, 1);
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
            this.rbtCash.Location = new System.Drawing.Point(3, 0);
            this.rbtCash.Name = "rbtCash";
            this.rbtCash.Size = new System.Drawing.Size(67, 21);
            this.rbtCash.TabIndex = 431;
            this.rbtCash.TabStop = true;
            this.rbtCash.Text = "CASH";
            this.rbtCash.UseVisualStyleBackColor = true;
            // 
            // lblsendingtype
            // 
            this.lblsendingtype.AutoSize = true;
            this.lblsendingtype.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsendingtype.Location = new System.Drawing.Point(3, 163);
            this.lblsendingtype.Name = "lblsendingtype";
            this.lblsendingtype.Size = new System.Drawing.Size(82, 15);
            this.lblsendingtype.TabIndex = 432;
            this.lblsendingtype.Text = "Email Ref ::";
            // 
            // txtemailid
            // 
            this.txtemailid.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtemailid.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtemailid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtemailid.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtemailid.Location = new System.Drawing.Point(7, 181);
            this.txtemailid.Name = "txtemailid";
            this.txtemailid.Size = new System.Drawing.Size(329, 23);
            this.txtemailid.TabIndex = 431;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(228, 219);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(101, 30);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "&Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(3, 219);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(203, 32);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // gvVsaAtt
            // 
            this.gvVsaAtt.AllowUserToAddRows = false;
            this.gvVsaAtt.AllowUserToDeleteRows = false;
            this.gvVsaAtt.BackgroundColor = System.Drawing.SystemColors.GrayText;
            this.gvVsaAtt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvVsaAtt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect});
            this.gvVsaAtt.Location = new System.Drawing.Point(21, 61);
            this.gvVsaAtt.Name = "gvVsaAtt";
            this.gvVsaAtt.Size = new System.Drawing.Size(1271, 272);
            this.gvVsaAtt.TabIndex = 418;
            // 
            // chkselect
            // 
            this.chkselect.Frozen = true;
            this.chkselect.HeaderText = "Select";
            this.chkselect.Name = "chkselect";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(434, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(572, 41);
            this.label5.TabIndex = 411;
            this.label5.Text = "PENDING  VISA ATTESTATION LIST";
            // 
            // dataGridViewCheckBoxColumn2
            // 
            this.dataGridViewCheckBoxColumn2.Frozen = true;
            this.dataGridViewCheckBoxColumn2.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn2.Name = "dataGridViewCheckBoxColumn2";
            // 
            // VisaAttestationApplicant
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1310, 618);
            this.Controls.Add(this.panel1);
            this.Name = "VisaAttestationApplicant";
            this.Text = "VisaAttestationApplicant";
            this.Load += new System.EventHandler(this.VisaAttestationApplicant_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlCharges.ResumeLayout(false);
            this.pnlCharges.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVisaAttesCharges)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVsaAtt)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvVisaAttesCharges;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView gvVsaAtt;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chkIsPaidByCmp;
        private System.Windows.Forms.Label lblsendingtype;
        private System.Windows.Forms.TextBox txtemailid;
        private System.Windows.Forms.ComboBox ddlMainCtg;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnlCharges;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rbtCheque;
        private System.Windows.Forms.RadioButton rbtCash;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.RadioButton rbtEmail;
        private System.Windows.Forms.RadioButton rbtCourier;
        private System.Windows.Forms.Label lblsendingdate;
        private System.Windows.Forms.DateTimePicker dtpsendingdate;
    }
}