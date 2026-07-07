namespace garment_erp2.HRMS_PROJECT.Employee
{
    partial class EmployeeWorkForceReport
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
            this.GvEmpList = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnSublocation = new System.Windows.Forms.Button();
            this.ddlsublocation = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ddlMainLocation = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gvDesignationList = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.gvDeptList = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvEmpList)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvDesignationList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDeptList)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1235, 685);
            this.panel1.TabIndex = 11;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.GvEmpList);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.gvDesignationList);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.gvDeptList);
            this.panel2.Location = new System.Drawing.Point(18, 64);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1206, 608);
            this.panel2.TabIndex = 482;
            // 
            // GvEmpList
            // 
            this.GvEmpList.AllowUserToAddRows = false;
            this.GvEmpList.AllowUserToDeleteRows = false;
            this.GvEmpList.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.GvEmpList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GvEmpList.Location = new System.Drawing.Point(3, 132);
            this.GvEmpList.Name = "GvEmpList";
            this.GvEmpList.Size = new System.Drawing.Size(699, 458);
            this.GvEmpList.TabIndex = 488;
            this.GvEmpList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GvEmpList_RowPostPaint);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.btnSublocation);
            this.panel3.Controls.Add(this.ddlsublocation);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.ddlMainLocation);
            this.panel3.Controls.Add(this.label13);
            this.panel3.Location = new System.Drawing.Point(3, 5);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(699, 105);
            this.panel3.TabIndex = 487;
            // 
            // btnSublocation
            // 
            this.btnSublocation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSublocation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSublocation.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSublocation.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSublocation.ForeColor = System.Drawing.Color.Black;
            this.btnSublocation.Location = new System.Drawing.Point(472, 26);
            this.btnSublocation.Name = "btnSublocation";
            this.btnSublocation.Size = new System.Drawing.Size(208, 63);
            this.btnSublocation.TabIndex = 489;
            this.btnSublocation.Text = "&View Report";
            this.btnSublocation.UseVisualStyleBackColor = false;
            this.btnSublocation.Click += new System.EventHandler(this.btnSublocation_Click);
            // 
            // ddlsublocation
            // 
            this.ddlsublocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlsublocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlsublocation.FormattingEnabled = true;
            this.ddlsublocation.Location = new System.Drawing.Point(160, 65);
            this.ddlsublocation.Name = "ddlsublocation";
            this.ddlsublocation.Size = new System.Drawing.Size(306, 24);
            this.ddlsublocation.TabIndex = 487;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 17);
            this.label2.TabIndex = 488;
            this.label2.Text = "Designation:";
            // 
            // ddlMainLocation
            // 
            this.ddlMainLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlMainLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlMainLocation.FormattingEnabled = true;
            this.ddlMainLocation.Location = new System.Drawing.Point(160, 26);
            this.ddlMainLocation.Name = "ddlMainLocation";
            this.ddlMainLocation.Size = new System.Drawing.Size(306, 24);
            this.ddlMainLocation.TabIndex = 485;
            this.ddlMainLocation.SelectedIndexChanged += new System.EventHandler(this.ddlMainLocation_SelectedIndexChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(12, 26);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(43, 17);
            this.label13.TabIndex = 486;
            this.label13.Text = "Dept:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(709, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(250, 17);
            this.label1.TabIndex = 486;
            this.label1.Text = "DESIGNATION WISE EMPLOYEE LIST";
            // 
            // gvDesignationList
            // 
            this.gvDesignationList.AllowUserToAddRows = false;
            this.gvDesignationList.AllowUserToDeleteRows = false;
            this.gvDesignationList.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.gvDesignationList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvDesignationList.Location = new System.Drawing.Point(708, 25);
            this.gvDesignationList.Name = "gvDesignationList";
            this.gvDesignationList.Size = new System.Drawing.Size(481, 248);
            this.gvDesignationList.TabIndex = 485;
            this.gvDesignationList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvDesignationList_RowPostPaint);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(708, 278);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(251, 17);
            this.label3.TabIndex = 484;
            this.label3.Text = "DEPARTMENT WISE EMPLOYEE LIST";
            // 
            // gvDeptList
            // 
            this.gvDeptList.AllowUserToAddRows = false;
            this.gvDeptList.AllowUserToDeleteRows = false;
            this.gvDeptList.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.gvDeptList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvDeptList.Location = new System.Drawing.Point(708, 306);
            this.gvDeptList.Name = "gvDeptList";
            this.gvDeptList.Size = new System.Drawing.Size(481, 284);
            this.gvDeptList.TabIndex = 459;
            this.gvDeptList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvDeptList_RowPostPaint);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(375, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(565, 41);
            this.label5.TabIndex = 411;
            this.label5.Text = "EMPLOYEE WORKFORCE REPORT";
            // 
            // EmployeeWorkForceReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1235, 685);
            this.Controls.Add(this.panel1);
            this.Name = "EmployeeWorkForceReport";
            this.Text = "EmployeeWorkForceReport";
            this.Load += new System.EventHandler(this.EmployeeWorkForceReport_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvEmpList)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvDesignationList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDeptList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView gvDeptList;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gvDesignationList;
        private System.Windows.Forms.DataGridView GvEmpList;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnSublocation;
        private System.Windows.Forms.ComboBox ddlsublocation;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox ddlMainLocation;
        private System.Windows.Forms.Label label13;
    }
}