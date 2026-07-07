namespace garment_erp2.HRMS_PROJECT.Employee
{
    partial class EmployeeReport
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
            this.lblcnt = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.rbtpassportexpiredate = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSearchEmployee = new System.Windows.Forms.Button();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.rbtvisaexpiredate = new System.Windows.Forms.RadioButton();
            this.rbtdateofjoinning = new System.Windows.Forms.RadioButton();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.gvEmpList = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rbtEuro = new System.Windows.Forms.RadioButton();
            this.rbtUGF = new System.Windows.Forms.RadioButton();
            this.rbtAll = new System.Windows.Forms.RadioButton();
            this.gvsummary = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.gvEmpList);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1338, 596);
            this.panel1.TabIndex = 9;
            // 
            // lblcnt
            // 
            this.lblcnt.AutoSize = true;
            this.lblcnt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblcnt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcnt.Location = new System.Drawing.Point(558, 167);
            this.lblcnt.Name = "lblcnt";
            this.lblcnt.Size = new System.Drawing.Size(57, 17);
            this.lblcnt.TabIndex = 483;
            this.lblcnt.Text = "FROM :";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lblcnt);
            this.panel2.Controls.Add(this.gvsummary);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.rbtpassportexpiredate);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.btnSearchEmployee);
            this.panel2.Controls.Add(this.dtpFrom);
            this.panel2.Controls.Add(this.rbtvisaexpiredate);
            this.panel2.Controls.Add(this.rbtdateofjoinning);
            this.panel2.Controls.Add(this.dtpTo);
            this.panel2.Location = new System.Drawing.Point(18, 64);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1307, 200);
            this.panel2.TabIndex = 482;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(356, 4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 17);
            this.label2.TabIndex = 482;
            this.label2.Text = "TO : ";
            // 
            // rbtpassportexpiredate
            // 
            this.rbtpassportexpiredate.AutoSize = true;
            this.rbtpassportexpiredate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtpassportexpiredate.Location = new System.Drawing.Point(10, 138);
            this.rbtpassportexpiredate.Name = "rbtpassportexpiredate";
            this.rbtpassportexpiredate.Size = new System.Drawing.Size(198, 19);
            this.rbtpassportexpiredate.TabIndex = 2;
            this.rbtpassportexpiredate.TabStop = true;
            this.rbtpassportexpiredate.Text = "PASSPORT EXPIRE DATE :";
            this.rbtpassportexpiredate.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 17);
            this.label1.TabIndex = 480;
            this.label1.Text = "FROM :";
            // 
            // btnSearchEmployee
            // 
            this.btnSearchEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSearchEmployee.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSearchEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSearchEmployee.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchEmployee.ForeColor = System.Drawing.Color.Black;
            this.btnSearchEmployee.Location = new System.Drawing.Point(356, 69);
            this.btnSearchEmployee.Name = "btnSearchEmployee";
            this.btnSearchEmployee.Size = new System.Drawing.Size(259, 88);
            this.btnSearchEmployee.TabIndex = 450;
            this.btnSearchEmployee.Text = "&SEARCH REPORT";
            this.btnSearchEmployee.UseVisualStyleBackColor = false;
            this.btnSearchEmployee.Click += new System.EventHandler(this.btnSearchEmployee_Click);
            // 
            // dtpFrom
            // 
            this.dtpFrom.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFrom.Location = new System.Drawing.Point(10, 24);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(236, 26);
            this.dtpFrom.TabIndex = 481;
            // 
            // rbtvisaexpiredate
            // 
            this.rbtvisaexpiredate.AutoSize = true;
            this.rbtvisaexpiredate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtvisaexpiredate.Location = new System.Drawing.Point(10, 104);
            this.rbtvisaexpiredate.Name = "rbtvisaexpiredate";
            this.rbtvisaexpiredate.Size = new System.Drawing.Size(165, 19);
            this.rbtvisaexpiredate.TabIndex = 1;
            this.rbtvisaexpiredate.TabStop = true;
            this.rbtvisaexpiredate.Text = "VISA EXPIRED DATE :";
            this.rbtvisaexpiredate.UseVisualStyleBackColor = true;
            // 
            // rbtdateofjoinning
            // 
            this.rbtdateofjoinning.AutoSize = true;
            this.rbtdateofjoinning.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtdateofjoinning.Location = new System.Drawing.Point(10, 69);
            this.rbtdateofjoinning.Name = "rbtdateofjoinning";
            this.rbtdateofjoinning.Size = new System.Drawing.Size(151, 19);
            this.rbtdateofjoinning.TabIndex = 0;
            this.rbtdateofjoinning.TabStop = true;
            this.rbtdateofjoinning.Text = "DATE OF JOINNING";
            this.rbtdateofjoinning.UseVisualStyleBackColor = true;
            // 
            // dtpTo
            // 
            this.dtpTo.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTo.Location = new System.Drawing.Point(356, 24);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(259, 26);
            this.dtpTo.TabIndex = 464;
            // 
            // gvEmpList
            // 
            this.gvEmpList.AllowUserToAddRows = false;
            this.gvEmpList.AllowUserToDeleteRows = false;
            this.gvEmpList.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.gvEmpList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvEmpList.Location = new System.Drawing.Point(18, 270);
            this.gvEmpList.Name = "gvEmpList";
            this.gvEmpList.Size = new System.Drawing.Size(1307, 288);
            this.gvEmpList.TabIndex = 459;
            this.gvEmpList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvEmpList_RowPostPaint);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(375, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(341, 41);
            this.label5.TabIndex = 411;
            this.label5.Text = "EMPLOYEE REPORT";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.rbtAll);
            this.panel3.Controls.Add(this.rbtUGF);
            this.panel3.Controls.Add(this.rbtEuro);
            this.panel3.Location = new System.Drawing.Point(10, 163);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(236, 31);
            this.panel3.TabIndex = 483;
            // 
            // rbtEuro
            // 
            this.rbtEuro.AutoSize = true;
            this.rbtEuro.Location = new System.Drawing.Point(3, 3);
            this.rbtEuro.Name = "rbtEuro";
            this.rbtEuro.Size = new System.Drawing.Size(56, 17);
            this.rbtEuro.TabIndex = 0;
            this.rbtEuro.Text = "EURO";
            this.rbtEuro.UseVisualStyleBackColor = true;
            // 
            // rbtUGF
            // 
            this.rbtUGF.AutoSize = true;
            this.rbtUGF.Location = new System.Drawing.Point(80, 3);
            this.rbtUGF.Name = "rbtUGF";
            this.rbtUGF.Size = new System.Drawing.Size(47, 17);
            this.rbtUGF.TabIndex = 1;
            this.rbtUGF.Text = "UGF";
            this.rbtUGF.UseVisualStyleBackColor = true;
            // 
            // rbtAll
            // 
            this.rbtAll.AutoSize = true;
            this.rbtAll.Checked = true;
            this.rbtAll.Location = new System.Drawing.Point(172, 3);
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.Size = new System.Drawing.Size(44, 17);
            this.rbtAll.TabIndex = 2;
            this.rbtAll.TabStop = true;
            this.rbtAll.Text = "ALL";
            this.rbtAll.UseVisualStyleBackColor = true;
            // 
            // gvsummary
            // 
            this.gvsummary.AllowUserToAddRows = false;
            this.gvsummary.AllowUserToDeleteRows = false;
            this.gvsummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvsummary.Location = new System.Drawing.Point(681, 24);
            this.gvsummary.Name = "gvsummary";
            this.gvsummary.ReadOnly = true;
            this.gvsummary.Size = new System.Drawing.Size(331, 150);
            this.gvsummary.TabIndex = 484;
            // 
            // EmployeeReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1338, 596);
            this.Controls.Add(this.panel1);
            this.Name = "EmployeeReport";
            this.Text = "EmployeeReport";
            this.Load += new System.EventHandler(this.EmployeeReport_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvEmpList;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSearchEmployee;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rbtpassportexpiredate;
        private System.Windows.Forms.RadioButton rbtvisaexpiredate;
        private System.Windows.Forms.RadioButton rbtdateofjoinning;
        private System.Windows.Forms.Label lblcnt;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rbtAll;
        private System.Windows.Forms.RadioButton rbtUGF;
        private System.Windows.Forms.RadioButton rbtEuro;
        private System.Windows.Forms.DataGridView gvsummary;
    }
}