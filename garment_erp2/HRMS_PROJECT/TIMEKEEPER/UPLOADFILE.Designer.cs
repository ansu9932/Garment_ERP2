namespace garment_erp2.HRMS_PROJECT.TIMEKEEPER
{
    partial class UPLOADFILE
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
            this.pnlTck = new System.Windows.Forms.Panel();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtaddrow = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.gvAttendance = new System.Windows.Forms.DataGridView();
            this.pnlTck.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAttendance)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTck
            // 
            this.pnlTck.BackColor = System.Drawing.Color.Transparent;
            this.pnlTck.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.pnlTck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTck.Controls.Add(this.checkBox1);
            this.pnlTck.Controls.Add(this.btnSave);
            this.pnlTck.Controls.Add(this.txtaddrow);
            this.pnlTck.Controls.Add(this.label1);
            this.pnlTck.Controls.Add(this.label5);
            this.pnlTck.Controls.Add(this.gvAttendance);
            this.pnlTck.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTck.Location = new System.Drawing.Point(0, 0);
            this.pnlTck.Name = "pnlTck";
            this.pnlTck.Size = new System.Drawing.Size(1243, 574);
            this.pnlTck.TabIndex = 440;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(381, 76);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(287, 17);
            this.checkBox1.TabIndex = 452;
            this.checkBox1.Text = "DO YOU WANT TO UPLOAD ATTENDANCE SHEET ";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(696, 67);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(244, 32);
            this.btnSave.TabIndex = 451;
            this.btnSave.Text = "UPLOADING DATA ";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Visible = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtaddrow
            // 
            this.txtaddrow.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtaddrow.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtaddrow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtaddrow.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtaddrow.Location = new System.Drawing.Point(135, 76);
            this.txtaddrow.Name = "txtaddrow";
            this.txtaddrow.Size = new System.Drawing.Size(183, 23);
            this.txtaddrow.TabIndex = 450;
            this.txtaddrow.TextChanged += new System.EventHandler(this.txtaddrow_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 21);
            this.label1.TabIndex = 449;
            this.label1.Text = "CREATE ROW :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(381, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(559, 41);
            this.label5.TabIndex = 447;
            this.label5.Text = "EMPLOYEE ATTENDANCE SHEET ";
            // 
            // gvAttendance
            // 
            this.gvAttendance.AllowUserToAddRows = false;
            this.gvAttendance.AllowUserToDeleteRows = false;
            this.gvAttendance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvAttendance.Location = new System.Drawing.Point(135, 105);
            this.gvAttendance.Name = "gvAttendance";
            this.gvAttendance.Size = new System.Drawing.Size(805, 442);
            this.gvAttendance.TabIndex = 444;
            this.gvAttendance.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvAttendance_RowPostPaint);
            this.gvAttendance.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gvAttendance_KeyDown);
            // 
            // UPLOADFILE
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1243, 574);
            this.Controls.Add(this.pnlTck);
            this.Name = "UPLOADFILE";
            this.Text = "ATTENDANCE SHEET UPLOADING ";
            this.Load += new System.EventHandler(this.UPLOADFILE_Load);
            this.pnlTck.ResumeLayout(false);
            this.pnlTck.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAttendance)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTck;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView gvAttendance;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtaddrow;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}