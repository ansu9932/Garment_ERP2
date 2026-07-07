namespace garment_erp2.HRMS_PROJECT.VISA_PROCESS
{
    partial class VISARENEWALUNDERPROCESS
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
            this.button2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.TXTPASSPORTNUMBER = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtsaifzoneid = new System.Windows.Forms.TextBox();
            this.btnvisarenewalproces = new System.Windows.Forms.Button();
            this.gvVacationRequestList = new System.Windows.Forms.DataGridView();
            this.chkselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.txtreceiptno = new System.Windows.Forms.TextBox();
            this.dtpsubmitimmigrationdate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.CHKDOCUMENTSUBMITTOIMMIGRATION = new System.Windows.Forms.CheckBox();
            this.chkemirateidcardtype = new System.Windows.Forms.CheckBox();
            this.dtpmedicaldate = new System.Windows.Forms.DateTimePicker();
            this.dtpreceiptdate = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.chkmedicalneedtodo = new System.Windows.Forms.CheckBox();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVacationRequestList)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightCyan;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.gvVacationRequestList);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1300, 619);
            this.panel1.TabIndex = 9;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(1176, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(111, 39);
            this.button2.TabIndex = 469;
            this.button2.Text = "&Print (CASH)";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(21, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(218, 17);
            this.label2.TabIndex = 468;
            this.label2.Text = "VISA RENEAL UNDER PROCESS";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(943, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(130, 39);
            this.button1.TabIndex = 422;
            this.button1.Text = "&Print (CHEQUE)";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.txtreceiptno);
            this.panel3.Controls.Add(this.dtpsubmitimmigrationdate);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.CHKDOCUMENTSUBMITTOIMMIGRATION);
            this.panel3.Controls.Add(this.chkemirateidcardtype);
            this.panel3.Controls.Add(this.dtpmedicaldate);
            this.panel3.Controls.Add(this.dtpreceiptdate);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.chkmedicalneedtodo);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.TXTPASSPORTNUMBER);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.txtsaifzoneid);
            this.panel3.Controls.Add(this.btnvisarenewalproces);
            this.panel3.Location = new System.Drawing.Point(21, 389);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1266, 217);
            this.panel3.TabIndex = 421;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(530, 7);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(129, 17);
            this.label10.TabIndex = 481;
            this.label10.Text = "Pass Port Number ";
            // 
            // TXTPASSPORTNUMBER
            // 
            this.TXTPASSPORTNUMBER.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTPASSPORTNUMBER.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTPASSPORTNUMBER.Location = new System.Drawing.Point(712, 6);
            this.TXTPASSPORTNUMBER.Name = "TXTPASSPORTNUMBER";
            this.TXTPASSPORTNUMBER.ReadOnly = true;
            this.TXTPASSPORTNUMBER.Size = new System.Drawing.Size(195, 23);
            this.TXTPASSPORTNUMBER.TabIndex = 480;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 17);
            this.label1.TabIndex = 467;
            this.label1.Text = "SAIF ZONE CARD NO :";
            // 
            // txtsaifzoneid
            // 
            this.txtsaifzoneid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsaifzoneid.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsaifzoneid.Location = new System.Drawing.Point(258, 7);
            this.txtsaifzoneid.Name = "txtsaifzoneid";
            this.txtsaifzoneid.ReadOnly = true;
            this.txtsaifzoneid.Size = new System.Drawing.Size(239, 23);
            this.txtsaifzoneid.TabIndex = 466;
            // 
            // btnvisarenewalproces
            // 
            this.btnvisarenewalproces.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnvisarenewalproces.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnvisarenewalproces.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnvisarenewalproces.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnvisarenewalproces.ForeColor = System.Drawing.Color.Black;
            this.btnvisarenewalproces.Location = new System.Drawing.Point(932, 7);
            this.btnvisarenewalproces.Name = "btnvisarenewalproces";
            this.btnvisarenewalproces.Size = new System.Drawing.Size(195, 200);
            this.btnvisarenewalproces.TabIndex = 7;
            this.btnvisarenewalproces.Text = "Save";
            this.btnvisarenewalproces.UseVisualStyleBackColor = false;
            this.btnvisarenewalproces.Click += new System.EventHandler(this.btnvisarenewalproces_Click);
            // 
            // gvVacationRequestList
            // 
            this.gvVacationRequestList.AllowUserToAddRows = false;
            this.gvVacationRequestList.AllowUserToDeleteRows = false;
            this.gvVacationRequestList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvVacationRequestList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect});
            this.gvVacationRequestList.Location = new System.Drawing.Point(21, 52);
            this.gvVacationRequestList.Name = "gvVacationRequestList";
            this.gvVacationRequestList.Size = new System.Drawing.Size(1266, 329);
            this.gvVacationRequestList.TabIndex = 419;
            // 
            // chkselect
            // 
            this.chkselect.Frozen = true;
            this.chkselect.HeaderText = "Select";
            this.chkselect.Name = "chkselect";
            // 
            // txtreceiptno
            // 
            this.txtreceiptno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtreceiptno.Location = new System.Drawing.Point(258, 93);
            this.txtreceiptno.Name = "txtreceiptno";
            this.txtreceiptno.Size = new System.Drawing.Size(190, 20);
            this.txtreceiptno.TabIndex = 490;
            // 
            // dtpsubmitimmigrationdate
            // 
            this.dtpsubmitimmigrationdate.Location = new System.Drawing.Point(25, 162);
            this.dtpsubmitimmigrationdate.Name = "dtpsubmitimmigrationdate";
            this.dtpsubmitimmigrationdate.Size = new System.Drawing.Size(351, 20);
            this.dtpsubmitimmigrationdate.TabIndex = 489;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(25, 131);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(308, 17);
            this.label5.TabIndex = 488;
            this.label5.Text = "DOCUMENT SUBMIT TO IMMIGRATION DATE :";
            // 
            // CHKDOCUMENTSUBMITTOIMMIGRATION
            // 
            this.CHKDOCUMENTSUBMITTOIMMIGRATION.AutoSize = true;
            this.CHKDOCUMENTSUBMITTOIMMIGRATION.Location = new System.Drawing.Point(530, 131);
            this.CHKDOCUMENTSUBMITTOIMMIGRATION.Name = "CHKDOCUMENTSUBMITTOIMMIGRATION";
            this.CHKDOCUMENTSUBMITTOIMMIGRATION.Size = new System.Drawing.Size(232, 17);
            this.CHKDOCUMENTSUBMITTOIMMIGRATION.TabIndex = 487;
            this.CHKDOCUMENTSUBMITTOIMMIGRATION.Text = "DOCUMENT SUBMIT TO IMMIGRATION .";
            this.CHKDOCUMENTSUBMITTOIMMIGRATION.UseVisualStyleBackColor = true;
            // 
            // chkemirateidcardtype
            // 
            this.chkemirateidcardtype.AutoSize = true;
            this.chkemirateidcardtype.Location = new System.Drawing.Point(530, 94);
            this.chkemirateidcardtype.Name = "chkemirateidcardtype";
            this.chkemirateidcardtype.Size = new System.Drawing.Size(174, 17);
            this.chkemirateidcardtype.TabIndex = 486;
            this.chkemirateidcardtype.Text = "EMIRATES ID CARD TYPING ";
            this.chkemirateidcardtype.UseVisualStyleBackColor = true;
            // 
            // dtpmedicaldate
            // 
            this.dtpmedicaldate.Location = new System.Drawing.Point(258, 58);
            this.dtpmedicaldate.Name = "dtpmedicaldate";
            this.dtpmedicaldate.Size = new System.Drawing.Size(190, 20);
            this.dtpmedicaldate.TabIndex = 485;
            // 
            // dtpreceiptdate
            // 
            this.dtpreceiptdate.AutoSize = true;
            this.dtpreceiptdate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtpreceiptdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpreceiptdate.Location = new System.Drawing.Point(25, 91);
            this.dtpreceiptdate.Name = "dtpreceiptdate";
            this.dtpreceiptdate.Size = new System.Drawing.Size(88, 17);
            this.dtpreceiptdate.TabIndex = 484;
            this.dtpreceiptdate.Text = "Receipt No :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(25, 58);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(116, 17);
            this.label7.TabIndex = 483;
            this.label7.Text = "MEDICAL DATE :";
            // 
            // chkmedicalneedtodo
            // 
            this.chkmedicalneedtodo.AutoSize = true;
            this.chkmedicalneedtodo.Location = new System.Drawing.Point(530, 58);
            this.chkmedicalneedtodo.Name = "chkmedicalneedtodo";
            this.chkmedicalneedtodo.Size = new System.Drawing.Size(146, 17);
            this.chkmedicalneedtodo.TabIndex = 482;
            this.chkmedicalneedtodo.Text = "MEDICAL NEED TO DO ";
            this.chkmedicalneedtodo.UseVisualStyleBackColor = true;
            // 
            // VISARENEWALUNDERPROCESS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1300, 619);
            this.Controls.Add(this.panel1);
            this.Name = "VISARENEWALUNDERPROCESS";
            this.Text = "VISA RENEWAL UNDER PROCESS";
            this.Load += new System.EventHandler(this.VISARENEWALUNDERPROCESS_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVacationRequestList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvVacationRequestList;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnvisarenewalproces;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox TXTPASSPORTNUMBER;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtsaifzoneid;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtreceiptno;
        private System.Windows.Forms.DateTimePicker dtpsubmitimmigrationdate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox CHKDOCUMENTSUBMITTOIMMIGRATION;
        private System.Windows.Forms.CheckBox chkemirateidcardtype;
        private System.Windows.Forms.DateTimePicker dtpmedicaldate;
        private System.Windows.Forms.Label dtpreceiptdate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox chkmedicalneedtodo;
    }
}