namespace garment_erp2.HRMS_PROJECT.VISA_PROCESS
{
    partial class VisaRenewalDone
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
            this.gvVacationRequestList = new System.Windows.Forms.DataGridView();
            this.chkselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel7 = new System.Windows.Forms.Panel();
            this.GVVISAHISTRYLIST = new System.Windows.Forms.DataGridView();
            this.btnRenwalVisaClosed = new System.Windows.Forms.Button();
            this.dtprenewalvisaperiodto = new System.Windows.Forms.DateTimePicker();
            this.label17 = new System.Windows.Forms.Label();
            this.dtpvisarenewalperiodfrom = new System.Windows.Forms.DateTimePicker();
            this.label15 = new System.Windows.Forms.Label();
            this.dtpEmployeeVisaRenewalCollectionCardNewDate = new System.Windows.Forms.DateTimePicker();
            this.label14 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVacationRequestList)).BeginInit();
            this.panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVVISAHISTRYLIST)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.panel7);
            this.panel1.Controls.Add(this.gvVacationRequestList);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1195, 609);
            this.panel1.TabIndex = 9;
            // 
            // gvVacationRequestList
            // 
            this.gvVacationRequestList.AllowUserToAddRows = false;
            this.gvVacationRequestList.AllowUserToDeleteRows = false;
            this.gvVacationRequestList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvVacationRequestList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect});
            this.gvVacationRequestList.Location = new System.Drawing.Point(14, 15);
            this.gvVacationRequestList.Name = "gvVacationRequestList";
            this.gvVacationRequestList.Size = new System.Drawing.Size(1168, 358);
            this.gvVacationRequestList.TabIndex = 419;
            // 
            // chkselect
            // 
            this.chkselect.Frozen = true;
            this.chkselect.HeaderText = "Select";
            this.chkselect.Name = "chkselect";
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel7.Controls.Add(this.GVVISAHISTRYLIST);
            this.panel7.Controls.Add(this.btnRenwalVisaClosed);
            this.panel7.Controls.Add(this.dtprenewalvisaperiodto);
            this.panel7.Controls.Add(this.label17);
            this.panel7.Controls.Add(this.dtpvisarenewalperiodfrom);
            this.panel7.Controls.Add(this.label15);
            this.panel7.Controls.Add(this.dtpEmployeeVisaRenewalCollectionCardNewDate);
            this.panel7.Controls.Add(this.label14);
            this.panel7.Location = new System.Drawing.Point(11, 381);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(1149, 215);
            this.panel7.TabIndex = 425;
            // 
            // GVVISAHISTRYLIST
            // 
            this.GVVISAHISTRYLIST.AllowUserToAddRows = false;
            this.GVVISAHISTRYLIST.AllowUserToDeleteRows = false;
            this.GVVISAHISTRYLIST.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.GVVISAHISTRYLIST.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVVISAHISTRYLIST.Location = new System.Drawing.Point(572, 13);
            this.GVVISAHISTRYLIST.Name = "GVVISAHISTRYLIST";
            this.GVVISAHISTRYLIST.Size = new System.Drawing.Size(560, 171);
            this.GVVISAHISTRYLIST.TabIndex = 488;
            // 
            // btnRenwalVisaClosed
            // 
            this.btnRenwalVisaClosed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnRenwalVisaClosed.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnRenwalVisaClosed.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRenwalVisaClosed.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRenwalVisaClosed.ForeColor = System.Drawing.Color.Black;
            this.btnRenwalVisaClosed.Location = new System.Drawing.Point(26, 135);
            this.btnRenwalVisaClosed.Name = "btnRenwalVisaClosed";
            this.btnRenwalVisaClosed.Size = new System.Drawing.Size(466, 49);
            this.btnRenwalVisaClosed.TabIndex = 434;
            this.btnRenwalVisaClosed.Text = "Visa Renewal Process Closed";
            this.btnRenwalVisaClosed.UseVisualStyleBackColor = false;
            this.btnRenwalVisaClosed.Click += new System.EventHandler(this.btnRenwalVisaClosed_Click);
            // 
            // dtprenewalvisaperiodto
            // 
            this.dtprenewalvisaperiodto.Location = new System.Drawing.Point(284, 96);
            this.dtprenewalvisaperiodto.Name = "dtprenewalvisaperiodto";
            this.dtprenewalvisaperiodto.Size = new System.Drawing.Size(208, 20);
            this.dtprenewalvisaperiodto.TabIndex = 433;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(284, 76);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(190, 17);
            this.label17.TabIndex = 432;
            this.label17.Text = "RENEWAL VISA PERIOD TO ";
            // 
            // dtpvisarenewalperiodfrom
            // 
            this.dtpvisarenewalperiodfrom.Location = new System.Drawing.Point(26, 96);
            this.dtpvisarenewalperiodfrom.Name = "dtpvisarenewalperiodfrom";
            this.dtpvisarenewalperiodfrom.Size = new System.Drawing.Size(208, 20);
            this.dtpvisarenewalperiodfrom.TabIndex = 431;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(26, 76);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(212, 17);
            this.label15.TabIndex = 430;
            this.label15.Text = "RENEWAL VISA PERIOD FROM ";
            // 
            // dtpEmployeeVisaRenewalCollectionCardNewDate
            // 
            this.dtpEmployeeVisaRenewalCollectionCardNewDate.Location = new System.Drawing.Point(26, 33);
            this.dtpEmployeeVisaRenewalCollectionCardNewDate.Name = "dtpEmployeeVisaRenewalCollectionCardNewDate";
            this.dtpEmployeeVisaRenewalCollectionCardNewDate.Size = new System.Drawing.Size(219, 20);
            this.dtpEmployeeVisaRenewalCollectionCardNewDate.TabIndex = 429;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(26, 13);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(304, 17);
            this.label14.TabIndex = 428;
            this.label14.Text = "Employee Renewa New Card Collection Date :";
            // 
            // VisaRenewalDone
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1195, 609);
            this.Controls.Add(this.panel1);
            this.Name = "VisaRenewalDone";
            this.Text = "VisaRenewalDone";
            this.Load += new System.EventHandler(this.VisaRenewalDone_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvVacationRequestList)).EndInit();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVVISAHISTRYLIST)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvVacationRequestList;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.DataGridView GVVISAHISTRYLIST;
        private System.Windows.Forms.Button btnRenwalVisaClosed;
        private System.Windows.Forms.DateTimePicker dtprenewalvisaperiodto;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.DateTimePicker dtpvisarenewalperiodfrom;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.DateTimePicker dtpEmployeeVisaRenewalCollectionCardNewDate;
        private System.Windows.Forms.Label label14;
    }
}