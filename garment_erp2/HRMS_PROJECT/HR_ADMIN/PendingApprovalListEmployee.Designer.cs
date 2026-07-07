namespace garment_erp2.HRMS_PROJECT.HR_ADMIN
{
    partial class PendingApprovalListEmployee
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
            this.btnSave = new System.Windows.Forms.Button();
            this.LBLFCYNAME = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.LBLLEAVETYPE = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.gvPendingApprovalList = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvPendingApprovalList)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.LBLFCYNAME);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.LBLLEAVETYPE);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.gvPendingApprovalList);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 682);
            this.panel1.TabIndex = 1;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(1134, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(223, 40);
            this.btnSave.TabIndex = 548;
            this.btnSave.Text = "Main Menu";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // LBLFCYNAME
            // 
            this.LBLFCYNAME.AutoSize = true;
            this.LBLFCYNAME.BackColor = System.Drawing.Color.White;
            this.LBLFCYNAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLFCYNAME.CausesValidation = false;
            this.LBLFCYNAME.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLFCYNAME.ForeColor = System.Drawing.Color.Black;
            this.LBLFCYNAME.Location = new System.Drawing.Point(263, 51);
            this.LBLFCYNAME.Name = "LBLFCYNAME";
            this.LBLFCYNAME.Size = new System.Drawing.Size(16, 21);
            this.LBLFCYNAME.TabIndex = 547;
            this.LBLFCYNAME.Text = "-";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.White;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.CausesValidation = false;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(27, 51);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(145, 21);
            this.label9.TabIndex = 546;
            this.label9.Text = "FACTORY NAME :";
            // 
            // LBLLEAVETYPE
            // 
            this.LBLLEAVETYPE.AutoSize = true;
            this.LBLLEAVETYPE.BackColor = System.Drawing.Color.White;
            this.LBLLEAVETYPE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLLEAVETYPE.CausesValidation = false;
            this.LBLLEAVETYPE.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLLEAVETYPE.ForeColor = System.Drawing.Color.Black;
            this.LBLLEAVETYPE.Location = new System.Drawing.Point(263, 11);
            this.LBLLEAVETYPE.Name = "LBLLEAVETYPE";
            this.LBLLEAVETYPE.Size = new System.Drawing.Size(16, 21);
            this.LBLLEAVETYPE.TabIndex = 545;
            this.LBLLEAVETYPE.Text = "-";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.CausesValidation = false;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(27, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 21);
            this.label4.TabIndex = 544;
            this.label4.Text = "LEAVE TYPE :";
            // 
            // gvPendingApprovalList
            // 
            this.gvPendingApprovalList.AllowUserToAddRows = false;
            this.gvPendingApprovalList.AllowUserToDeleteRows = false;
            this.gvPendingApprovalList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvPendingApprovalList.Location = new System.Drawing.Point(27, 109);
            this.gvPendingApprovalList.Name = "gvPendingApprovalList";
            this.gvPendingApprovalList.ReadOnly = true;
            this.gvPendingApprovalList.Size = new System.Drawing.Size(1330, 522);
            this.gvPendingApprovalList.TabIndex = 420;
            this.gvPendingApprovalList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvPendingApprovalList_CellClick);
            this.gvPendingApprovalList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvPendingApprovalList_RowPostPaint);
            // 
            // PendingApprovalListEmployee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 682);
            this.Controls.Add(this.panel1);
            this.Name = "PendingApprovalListEmployee";
            this.Text = "PendingApprovalListEmployee";
            this.Load += new System.EventHandler(this.PendingApprovalListEmployee_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvPendingApprovalList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvPendingApprovalList;
        private System.Windows.Forms.Label LBLFCYNAME;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label LBLLEAVETYPE;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnSave;
    }
}