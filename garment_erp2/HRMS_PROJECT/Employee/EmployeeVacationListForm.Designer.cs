namespace garment_erp2.HRMS_PROJECT.Employee
{
    partial class EmployeeVacationListForm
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
            this.pnlvsaAttHistry = new System.Windows.Forms.Panel();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpjoinningdate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtempid = new System.Windows.Forms.TextBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.gvEmpList = new System.Windows.Forms.DataGridView();
            this.LBLVACATIONID = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.pnlvsaAttHistry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pnlvsaAttHistry);
            this.panel1.Controls.Add(this.gvEmpList);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1236, 586);
            this.panel1.TabIndex = 10;
            // 
            // pnlvsaAttHistry
            // 
            this.pnlvsaAttHistry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlvsaAttHistry.Controls.Add(this.LBLVACATIONID);
            this.pnlvsaAttHistry.Controls.Add(this.dateTimePicker1);
            this.pnlvsaAttHistry.Controls.Add(this.label1);
            this.pnlvsaAttHistry.Controls.Add(this.dtpjoinningdate);
            this.pnlvsaAttHistry.Controls.Add(this.label3);
            this.pnlvsaAttHistry.Controls.Add(this.label2);
            this.pnlvsaAttHistry.Controls.Add(this.txtempid);
            this.pnlvsaAttHistry.Controls.Add(this.btnExit);
            this.pnlvsaAttHistry.Controls.Add(this.btnSave);
            this.pnlvsaAttHistry.Location = new System.Drawing.Point(243, 221);
            this.pnlvsaAttHistry.Name = "pnlvsaAttHistry";
            this.pnlvsaAttHistry.Size = new System.Drawing.Size(618, 267);
            this.pnlvsaAttHistry.TabIndex = 424;
            this.pnlvsaAttHistry.Visible = false;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(187, 56);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(239, 20);
            this.dateTimePicker1.TabIndex = 419;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Enabled = false;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(21, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 17);
            this.label1.TabIndex = 418;
            this.label1.Text = "Entry Date :";
            // 
            // dtpjoinningdate
            // 
            this.dtpjoinningdate.Location = new System.Drawing.Point(187, 94);
            this.dtpjoinningdate.Name = "dtpjoinningdate";
            this.dtpjoinningdate.Size = new System.Drawing.Size(239, 20);
            this.dtpjoinningdate.TabIndex = 417;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Enabled = false;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(21, 94);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(156, 17);
            this.label3.TabIndex = 415;
            this.label3.Text = "Date of Joinning Date :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(22, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 17);
            this.label2.TabIndex = 414;
            this.label2.Text = "Emp ID";
            // 
            // txtempid
            // 
            this.txtempid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtempid.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtempid.Location = new System.Drawing.Point(187, 16);
            this.txtempid.Name = "txtempid";
            this.txtempid.Size = new System.Drawing.Size(239, 23);
            this.txtempid.TabIndex = 0;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Black;
            this.btnExit.Location = new System.Drawing.Point(540, 3);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(73, 30);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "&Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(187, 148);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(239, 56);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "&Submit ";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // gvEmpList
            // 
            this.gvEmpList.AllowUserToAddRows = false;
            this.gvEmpList.AllowUserToDeleteRows = false;
            this.gvEmpList.BackgroundColor = System.Drawing.Color.White;
            this.gvEmpList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvEmpList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvEmpList.Location = new System.Drawing.Point(0, 0);
            this.gvEmpList.Name = "gvEmpList";
            this.gvEmpList.Size = new System.Drawing.Size(1234, 584);
            this.gvEmpList.TabIndex = 418;
            this.gvEmpList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvEmpList_CellClick);
            this.gvEmpList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvEmpList_CellContentClick);
            this.gvEmpList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvEmpList_RowPostPaint);
            // 
            // LBLVACATIONID
            // 
            this.LBLVACATIONID.AutoSize = true;
            this.LBLVACATIONID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLVACATIONID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLVACATIONID.Location = new System.Drawing.Point(557, 76);
            this.LBLVACATIONID.Name = "LBLVACATIONID";
            this.LBLVACATIONID.Size = new System.Drawing.Size(17, 17);
            this.LBLVACATIONID.TabIndex = 420;
            this.LBLVACATIONID.Text = "0";
            // 
            // EmployeeVacationListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1236, 586);
            this.Controls.Add(this.panel1);
            this.Name = "EmployeeVacationListForm";
            this.Text = "EmployeeVacationListForm";
            this.Load += new System.EventHandler(this.EmployeeVacationListForm_Load);
            this.panel1.ResumeLayout(false);
            this.pnlvsaAttHistry.ResumeLayout(false);
            this.pnlvsaAttHistry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvEmpList;
        private System.Windows.Forms.Panel pnlvsaAttHistry;
        private System.Windows.Forms.DateTimePicker dtpjoinningdate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtempid;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LBLVACATIONID;
    }
}