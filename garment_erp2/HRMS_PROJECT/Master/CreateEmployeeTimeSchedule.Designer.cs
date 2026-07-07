namespace garment_erp2.HRMS_PROJECT.Master
{
    partial class CreateEmployeeTimeSchedule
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
            this.label2 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.GvScheduler = new System.Windows.Forms.DataGridView();
            this.ddlscheduletype = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.NUMBERUPDOWNMINUT_STARTINTIME = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.NUMBERUPDOWNHOUR_STARTING = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.NUMBERUPDOWNMINUT_ENDINGTIME = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.NUMBERUPDOWNHOUR_ENDING = new System.Windows.Forms.NumericUpDown();
            this.btnclosed = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvScheduler)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUMBERUPDOWNMINUT_STARTINTIME)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUMBERUPDOWNHOUR_STARTING)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUMBERUPDOWNMINUT_ENDINGTIME)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUMBERUPDOWNHOUR_ENDING)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnclosed);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.GvScheduler);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.ddlscheduletype);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1184, 502);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(39, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(185, 17);
            this.label2.TabIndex = 385;
            this.label2.Text = "SELECT SCHEDULE TYPE :";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Verdana", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(954, 69);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(217, 52);
            this.btnSave.TabIndex = 386;
            this.btnSave.Text = "ADD";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // GvScheduler
            // 
            this.GvScheduler.AllowUserToAddRows = false;
            this.GvScheduler.AllowUserToDeleteRows = false;
            this.GvScheduler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GvScheduler.Location = new System.Drawing.Point(233, 140);
            this.GvScheduler.Name = "GvScheduler";
            this.GvScheduler.ReadOnly = true;
            this.GvScheduler.Size = new System.Drawing.Size(938, 263);
            this.GvScheduler.TabIndex = 387;
            this.GvScheduler.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvPayemnt_CellContentClick);
            // 
            // ddlscheduletype
            // 
            this.ddlscheduletype.FormattingEnabled = true;
            this.ddlscheduletype.Location = new System.Drawing.Point(233, 23);
            this.ddlscheduletype.Name = "ddlscheduletype";
            this.ddlscheduletype.Size = new System.Drawing.Size(263, 21);
            this.ddlscheduletype.TabIndex = 384;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(39, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 17);
            this.label3.TabIndex = 388;
            this.label3.Text = "STARTING TIME :";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.NUMBERUPDOWNMINUT_STARTINTIME);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.NUMBERUPDOWNHOUR_STARTING);
            this.panel2.Location = new System.Drawing.Point(233, 69);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(263, 52);
            this.panel2.TabIndex = 389;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(130, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 15);
            this.label1.TabIndex = 387;
            this.label1.Text = "MINUTS :";
            // 
            // NUMBERUPDOWNMINUT_STARTINTIME
            // 
            this.NUMBERUPDOWNMINUT_STARTINTIME.Location = new System.Drawing.Point(199, 16);
            this.NUMBERUPDOWNMINUT_STARTINTIME.Name = "NUMBERUPDOWNMINUT_STARTINTIME";
            this.NUMBERUPDOWNMINUT_STARTINTIME.Size = new System.Drawing.Size(59, 20);
            this.NUMBERUPDOWNMINUT_STARTINTIME.TabIndex = 386;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(3, 17);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(64, 15);
            this.label8.TabIndex = 385;
            this.label8.Text = "HOURS :";
            // 
            // NUMBERUPDOWNHOUR_STARTING
            // 
            this.NUMBERUPDOWNHOUR_STARTING.Location = new System.Drawing.Point(68, 16);
            this.NUMBERUPDOWNHOUR_STARTING.Name = "NUMBERUPDOWNHOUR_STARTING";
            this.NUMBERUPDOWNHOUR_STARTING.Size = new System.Drawing.Size(56, 20);
            this.NUMBERUPDOWNHOUR_STARTING.TabIndex = 384;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(514, 84);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 17);
            this.label4.TabIndex = 390;
            this.label4.Text = "ENDING TIME :";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.NUMBERUPDOWNMINUT_ENDINGTIME);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.NUMBERUPDOWNHOUR_ENDING);
            this.panel3.Location = new System.Drawing.Point(644, 69);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(290, 52);
            this.panel3.TabIndex = 390;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(130, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 15);
            this.label5.TabIndex = 387;
            this.label5.Text = "MINUTS :";
            // 
            // NUMBERUPDOWNMINUT_ENDINGTIME
            // 
            this.NUMBERUPDOWNMINUT_ENDINGTIME.Location = new System.Drawing.Point(204, 16);
            this.NUMBERUPDOWNMINUT_ENDINGTIME.Name = "NUMBERUPDOWNMINUT_ENDINGTIME";
            this.NUMBERUPDOWNMINUT_ENDINGTIME.Size = new System.Drawing.Size(56, 20);
            this.NUMBERUPDOWNMINUT_ENDINGTIME.TabIndex = 386;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(3, 17);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 15);
            this.label6.TabIndex = 385;
            this.label6.Text = "HOURS :";
            // 
            // NUMBERUPDOWNHOUR_ENDING
            // 
            this.NUMBERUPDOWNHOUR_ENDING.Location = new System.Drawing.Point(68, 16);
            this.NUMBERUPDOWNHOUR_ENDING.Name = "NUMBERUPDOWNHOUR_ENDING";
            this.NUMBERUPDOWNHOUR_ENDING.Size = new System.Drawing.Size(56, 20);
            this.NUMBERUPDOWNHOUR_ENDING.TabIndex = 384;
            // 
            // btnclosed
            // 
            this.btnclosed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnclosed.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnclosed.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnclosed.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclosed.ForeColor = System.Drawing.Color.Black;
            this.btnclosed.Location = new System.Drawing.Point(1034, 426);
            this.btnclosed.Name = "btnclosed";
            this.btnclosed.Size = new System.Drawing.Size(137, 52);
            this.btnclosed.TabIndex = 391;
            this.btnclosed.Text = "&Closed ";
            this.btnclosed.UseVisualStyleBackColor = false;
            // 
            // CreateEmployeeTimeSchedule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 502);
            this.Controls.Add(this.panel1);
            this.Name = "CreateEmployeeTimeSchedule";
            this.Text = "Create Time Schedule ";
            this.Load += new System.EventHandler(this.CreateEmployeeTimeSchedule_Load_1);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvScheduler)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUMBERUPDOWNMINUT_STARTINTIME)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUMBERUPDOWNHOUR_STARTING)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUMBERUPDOWNMINUT_ENDINGTIME)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUMBERUPDOWNHOUR_ENDING)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView GvScheduler;
        private System.Windows.Forms.ComboBox ddlscheduletype;
        private System.Windows.Forms.Button btnclosed;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown NUMBERUPDOWNMINUT_ENDINGTIME;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown NUMBERUPDOWNHOUR_ENDING;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown NUMBERUPDOWNMINUT_STARTINTIME;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown NUMBERUPDOWNHOUR_STARTING;
        private System.Windows.Forms.Label label3;

    }
}