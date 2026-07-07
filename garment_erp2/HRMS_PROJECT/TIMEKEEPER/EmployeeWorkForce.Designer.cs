namespace garment_erp2.HRMS_PROJECT.TIMEKEEPER
{
    partial class EmployeeWorkForce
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
            this.txtaddrow = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.gvAttendance = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button4 = new System.Windows.Forms.Button();
            this.ddlsection = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.ddlCountryList = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.ddloperation = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnSublocation = new System.Windows.Forms.Button();
            this.ddlsublocation = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ddlMainLocation = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAttendance)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.txtaddrow);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.gvAttendance);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1221, 618);
            this.panel1.TabIndex = 12;
            // 
            // txtaddrow
            // 
            this.txtaddrow.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtaddrow.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtaddrow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtaddrow.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtaddrow.Location = new System.Drawing.Point(179, 221);
            this.txtaddrow.Name = "txtaddrow";
            this.txtaddrow.Size = new System.Drawing.Size(306, 23);
            this.txtaddrow.TabIndex = 485;
            this.txtaddrow.TextChanged += new System.EventHandler(this.txtaddrow_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(31, 221);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 21);
            this.label2.TabIndex = 484;
            this.label2.Text = "CREATE ROW :";
            // 
            // gvAttendance
            // 
            this.gvAttendance.AllowUserToAddRows = false;
            this.gvAttendance.AllowUserToDeleteRows = false;
            this.gvAttendance.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.gvAttendance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvAttendance.Location = new System.Drawing.Point(179, 256);
            this.gvAttendance.Name = "gvAttendance";
            this.gvAttendance.Size = new System.Drawing.Size(621, 351);
            this.gvAttendance.TabIndex = 483;
            this.gvAttendance.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gvAttendance_KeyDown);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.button4);
            this.panel2.Controls.Add(this.ddlsection);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.button3);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.ddlCountryList);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.ddloperation);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.btnSublocation);
            this.panel2.Controls.Add(this.ddlsublocation);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.ddlMainLocation);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Location = new System.Drawing.Point(18, 52);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1190, 163);
            this.panel2.TabIndex = 482;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button4.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.Black;
            this.button4.Location = new System.Drawing.Point(481, 110);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(322, 45);
            this.button4.TabIndex = 499;
            this.button4.Text = "&UPDATE(OPERATION)";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // ddlsection
            // 
            this.ddlsection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlsection.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlsection.FormattingEnabled = true;
            this.ddlsection.Location = new System.Drawing.Point(160, 93);
            this.ddlsection.Name = "ddlsection";
            this.ddlsection.Size = new System.Drawing.Size(306, 24);
            this.ddlsection.TabIndex = 497;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 96);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(61, 17);
            this.label6.TabIndex = 498;
            this.label6.Text = "Section ";
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button3.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.Black;
            this.button3.Location = new System.Drawing.Point(1020, 67);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(118, 43);
            this.button3.TabIndex = 496;
            this.button3.Text = "FEMALE";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(1020, 11);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(118, 43);
            this.button2.TabIndex = 495;
            this.button2.Text = "MALE";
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
            this.button1.Location = new System.Drawing.Point(729, 55);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(243, 43);
            this.button1.TabIndex = 494;
            this.button1.Text = "&Update Country ";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ddlCountryList
            // 
            this.ddlCountryList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlCountryList.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlCountryList.FormattingEnabled = true;
            this.ddlCountryList.Location = new System.Drawing.Point(729, 14);
            this.ddlCountryList.Name = "ddlCountryList";
            this.ddlCountryList.Size = new System.Drawing.Size(243, 24);
            this.ddlCountryList.TabIndex = 492;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(625, 14);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 17);
            this.label4.TabIndex = 493;
            this.label4.Text = "COUNTRY ";
            // 
            // ddloperation
            // 
            this.ddloperation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddloperation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddloperation.FormattingEnabled = true;
            this.ddloperation.Location = new System.Drawing.Point(160, 131);
            this.ddloperation.Name = "ddloperation";
            this.ddloperation.Size = new System.Drawing.Size(306, 24);
            this.ddloperation.TabIndex = 490;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 131);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 17);
            this.label3.TabIndex = 491;
            this.label3.Text = "OPERATION:";
            // 
            // btnSublocation
            // 
            this.btnSublocation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSublocation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSublocation.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSublocation.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSublocation.ForeColor = System.Drawing.Color.Black;
            this.btnSublocation.Location = new System.Drawing.Point(481, 11);
            this.btnSublocation.Name = "btnSublocation";
            this.btnSublocation.Size = new System.Drawing.Size(127, 63);
            this.btnSublocation.TabIndex = 489;
            this.btnSublocation.Text = "&UPDATE";
            this.btnSublocation.UseVisualStyleBackColor = false;
            this.btnSublocation.Click += new System.EventHandler(this.btnSublocation_Click);
            // 
            // ddlsublocation
            // 
            this.ddlsublocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlsublocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlsublocation.FormattingEnabled = true;
            this.ddlsublocation.Location = new System.Drawing.Point(160, 50);
            this.ddlsublocation.Name = "ddlsublocation";
            this.ddlsublocation.Size = new System.Drawing.Size(306, 24);
            this.ddlsublocation.TabIndex = 487;
            this.ddlsublocation.SelectedIndexChanged += new System.EventHandler(this.ddlsublocation_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 17);
            this.label1.TabIndex = 488;
            this.label1.Text = "DESIGNATION:";
            // 
            // ddlMainLocation
            // 
            this.ddlMainLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlMainLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlMainLocation.FormattingEnabled = true;
            this.ddlMainLocation.Location = new System.Drawing.Point(160, 11);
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
            this.label13.Location = new System.Drawing.Point(12, 11);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(110, 17);
            this.label13.TabIndex = 486;
            this.label13.Text = "DEPARTMENT :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(375, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(435, 41);
            this.label5.TabIndex = 411;
            this.label5.Text = "EMPLOYEE WORK FORCE";
            // 
            // EmployeeWorkForce
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1221, 618);
            this.Controls.Add(this.panel1);
            this.Name = "EmployeeWorkForce";
            this.Text = "EmployeeWorkForce";
            this.Load += new System.EventHandler(this.EmployeeWorkForce_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAttendance)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnSublocation;
        private System.Windows.Forms.ComboBox ddlsublocation;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox ddlMainLocation;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtaddrow;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView gvAttendance;
        private System.Windows.Forms.ComboBox ddloperation;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox ddlCountryList;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ComboBox ddlsection;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button4;
    }
}