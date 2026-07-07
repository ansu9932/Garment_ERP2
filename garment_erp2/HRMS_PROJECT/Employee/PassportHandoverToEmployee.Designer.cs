namespace garment_erp2.HRMS_PROJECT.Employee
{
    partial class PassportHandoverToEmployee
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
            this.panel6 = new System.Windows.Forms.Panel();
            this.dtpOnhandPassportDayDate = new System.Windows.Forms.DateTimePicker();
            this.label10 = new System.Windows.Forms.Label();
            this.btnPassportOnHandWithVacationProcess = new System.Windows.Forms.Button();
            this.gvVacationRequestList = new System.Windows.Forms.DataGridView();
            this.chkselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel1.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVacationRequestList)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Azure;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.panel6);
            this.panel1.Controls.Add(this.gvVacationRequestList);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1274, 602);
            this.panel1.TabIndex = 10;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.LightGray;
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel6.Controls.Add(this.dtpOnhandPassportDayDate);
            this.panel6.Controls.Add(this.label10);
            this.panel6.Controls.Add(this.btnPassportOnHandWithVacationProcess);
            this.panel6.Location = new System.Drawing.Point(21, 397);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1229, 173);
            this.panel6.TabIndex = 420;
            // 
            // dtpOnhandPassportDayDate
            // 
            this.dtpOnhandPassportDayDate.Location = new System.Drawing.Point(285, 43);
            this.dtpOnhandPassportDayDate.Name = "dtpOnhandPassportDayDate";
            this.dtpOnhandPassportDayDate.Size = new System.Drawing.Size(219, 20);
            this.dtpOnhandPassportDayDate.TabIndex = 434;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(75, 43);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(203, 17);
            this.label10.TabIndex = 433;
            this.label10.Text = "PASSPORT HAND OVER DATE";
            // 
            // btnPassportOnHandWithVacationProcess
            // 
            this.btnPassportOnHandWithVacationProcess.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPassportOnHandWithVacationProcess.Location = new System.Drawing.Point(528, 43);
            this.btnPassportOnHandWithVacationProcess.Name = "btnPassportOnHandWithVacationProcess";
            this.btnPassportOnHandWithVacationProcess.Size = new System.Drawing.Size(218, 69);
            this.btnPassportOnHandWithVacationProcess.TabIndex = 0;
            this.btnPassportOnHandWithVacationProcess.Text = "Passport with Employee";
            this.btnPassportOnHandWithVacationProcess.UseVisualStyleBackColor = false;
            this.btnPassportOnHandWithVacationProcess.Click += new System.EventHandler(this.btnPassportOnHandWithVacationProcess_Click);
            // 
            // gvVacationRequestList
            // 
            this.gvVacationRequestList.AllowUserToAddRows = false;
            this.gvVacationRequestList.AllowUserToDeleteRows = false;
            this.gvVacationRequestList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvVacationRequestList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect});
            this.gvVacationRequestList.Location = new System.Drawing.Point(21, 31);
            this.gvVacationRequestList.Name = "gvVacationRequestList";
            this.gvVacationRequestList.Size = new System.Drawing.Size(1229, 355);
            this.gvVacationRequestList.TabIndex = 419;
            // 
            // chkselect
            // 
            this.chkselect.Frozen = true;
            this.chkselect.HeaderText = "Select";
            this.chkselect.Name = "chkselect";
            // 
            // PassportHandoverToEmployee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1274, 602);
            this.Controls.Add(this.panel1);
            this.Name = "PassportHandoverToEmployee";
            this.Text = "PassportHandoverToEmployee";
            this.Load += new System.EventHandler(this.PassportHandoverToEmployee_Load);
            this.panel1.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVacationRequestList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.DateTimePicker dtpOnhandPassportDayDate;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnPassportOnHandWithVacationProcess;
        private System.Windows.Forms.DataGridView gvVacationRequestList;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect;
    }
}