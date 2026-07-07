namespace garment_erp2.HRMS_PROJECT.Employee
{
    partial class EmployeeStampingRejectList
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlvsaAttHistry = new System.Windows.Forms.Panel();
            this.gvRecupmentView = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.lblApplicantID = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblEmpname = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblConfirmationComment = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblEmpID = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.dtpcancellationdate = new System.Windows.Forms.DateTimePicker();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.pnlvsaAttHistry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvRecupmentView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pnlvsaAttHistry);
            this.panel1.Controls.Add(this.gvRecupmentView);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1298, 601);
            this.panel1.TabIndex = 7;
            // 
            // pnlvsaAttHistry
            // 
            this.pnlvsaAttHistry.BackColor = System.Drawing.Color.White;
            this.pnlvsaAttHistry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlvsaAttHistry.Controls.Add(this.label1);
            this.pnlvsaAttHistry.Controls.Add(this.pictureBox1);
            this.pnlvsaAttHistry.Controls.Add(this.dtpcancellationdate);
            this.pnlvsaAttHistry.Controls.Add(this.lblEmpID);
            this.pnlvsaAttHistry.Controls.Add(this.btnSave);
            this.pnlvsaAttHistry.Controls.Add(this.label6);
            this.pnlvsaAttHistry.Controls.Add(this.lblConfirmationComment);
            this.pnlvsaAttHistry.Controls.Add(this.label7);
            this.pnlvsaAttHistry.Controls.Add(this.lblEmpname);
            this.pnlvsaAttHistry.Controls.Add(this.label4);
            this.pnlvsaAttHistry.Controls.Add(this.lblApplicantID);
            this.pnlvsaAttHistry.Controls.Add(this.label2);
            this.pnlvsaAttHistry.Location = new System.Drawing.Point(50, 117);
            this.pnlvsaAttHistry.Name = "pnlvsaAttHistry";
            this.pnlvsaAttHistry.Size = new System.Drawing.Size(1172, 412);
            this.pnlvsaAttHistry.TabIndex = 419;
            this.pnlvsaAttHistry.Visible = false;
            // 
            // gvRecupmentView
            // 
            this.gvRecupmentView.AllowUserToAddRows = false;
            this.gvRecupmentView.AllowUserToDeleteRows = false;
            this.gvRecupmentView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvRecupmentView.DefaultCellStyle = dataGridViewCellStyle5;
            this.gvRecupmentView.Location = new System.Drawing.Point(21, 69);
            this.gvRecupmentView.Name = "gvRecupmentView";
            this.gvRecupmentView.ReadOnly = true;
            this.gvRecupmentView.Size = new System.Drawing.Size(1277, 479);
            this.gvRecupmentView.TabIndex = 418;
            this.gvRecupmentView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvRecupmentView_CellClick);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(388, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(475, 33);
            this.label5.TabIndex = 411;
            this.label5.Text = "VISA STAMPING APPROVAL  REJECT ";
            // 
            // lblApplicantID
            // 
            this.lblApplicantID.AutoSize = true;
            this.lblApplicantID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblApplicantID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicantID.Location = new System.Drawing.Point(12, 50);
            this.lblApplicantID.Name = "lblApplicantID";
            this.lblApplicantID.Size = new System.Drawing.Size(14, 17);
            this.lblApplicantID.TabIndex = 466;
            this.lblApplicantID.Text = "-";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 17);
            this.label2.TabIndex = 465;
            this.label2.Text = "Applicant ID:";
            // 
            // lblEmpname
            // 
            this.lblEmpname.AutoSize = true;
            this.lblEmpname.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblEmpname.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpname.Location = new System.Drawing.Point(492, 90);
            this.lblEmpname.Name = "lblEmpname";
            this.lblEmpname.Size = new System.Drawing.Size(14, 17);
            this.lblEmpname.TabIndex = 468;
            this.lblEmpname.Text = "-";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(320, 90);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 17);
            this.label4.TabIndex = 467;
            this.label4.Text = "Emp Name";
            // 
            // lblConfirmationComment
            // 
            this.lblConfirmationComment.AutoSize = true;
            this.lblConfirmationComment.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblConfirmationComment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmationComment.Location = new System.Drawing.Point(12, 125);
            this.lblConfirmationComment.Name = "lblConfirmationComment";
            this.lblConfirmationComment.Size = new System.Drawing.Size(14, 17);
            this.lblConfirmationComment.TabIndex = 470;
            this.lblConfirmationComment.Text = "-";
            this.lblConfirmationComment.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(12, 90);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(156, 17);
            this.label7.TabIndex = 469;
            this.label7.Text = "Confirmation Comment";
            // 
            // lblEmpID
            // 
            this.lblEmpID.AutoSize = true;
            this.lblEmpID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEmpID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpID.Location = new System.Drawing.Point(492, 19);
            this.lblEmpID.Name = "lblEmpID";
            this.lblEmpID.Size = new System.Drawing.Size(14, 17);
            this.lblEmpID.TabIndex = 472;
            this.lblEmpID.Text = "-";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(320, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 17);
            this.label6.TabIndex = 471;
            this.label6.Text = "Emp ID:";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(615, 284);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(531, 110);
            this.btnSave.TabIndex = 451;
            this.btnSave.Text = "Request To Payment";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // dtpcancellationdate
            // 
            this.dtpcancellationdate.Location = new System.Drawing.Point(12, 216);
            this.dtpcancellationdate.Name = "dtpcancellationdate";
            this.dtpcancellationdate.Size = new System.Drawing.Size(186, 20);
            this.dtpcancellationdate.TabIndex = 475;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = global::garment_erp2.Properties.Resources.employee;
            this.pictureBox1.Location = new System.Drawing.Point(928, 19);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(218, 217);
            this.pictureBox1.TabIndex = 539;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 166);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 17);
            this.label1.TabIndex = 540;
            this.label1.Text = "Cancelation Date";
            // 
            // EmployeeStampingRejectList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1298, 601);
            this.Controls.Add(this.panel1);
            this.Name = "EmployeeStampingRejectList";
            this.Text = "EmployeeStampingRejectList";
            this.Load += new System.EventHandler(this.EmployeeStampingRejectList_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlvsaAttHistry.ResumeLayout(false);
            this.pnlvsaAttHistry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvRecupmentView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlvsaAttHistry;
        private System.Windows.Forms.DataGridView gvRecupmentView;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblConfirmationComment;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblEmpname;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblApplicantID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblEmpID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DateTimePicker dtpcancellationdate;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
    }
}