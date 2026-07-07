namespace garment_erp2.HRMS_PROJECT.HR_ADMIN
{
    partial class PENDINGAPPROVALLIST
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.gvPendingApprovalList = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvPendingApprovalList)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.gvPendingApprovalList);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(923, 487);
            this.panel1.TabIndex = 0;
            // 
            // gvPendingApprovalList
            // 
            this.gvPendingApprovalList.AllowUserToAddRows = false;
            this.gvPendingApprovalList.AllowUserToDeleteRows = false;
            this.gvPendingApprovalList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 22F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvPendingApprovalList.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvPendingApprovalList.Location = new System.Drawing.Point(22, 22);
            this.gvPendingApprovalList.Name = "gvPendingApprovalList";
            this.gvPendingApprovalList.ReadOnly = true;
            this.gvPendingApprovalList.Size = new System.Drawing.Size(869, 440);
            this.gvPendingApprovalList.TabIndex = 420;
            this.gvPendingApprovalList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvPendingApprovalList_CellClick);
            this.gvPendingApprovalList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvPendingApprovalList_RowPostPaint);
            // 
            // PENDINGAPPROVALLIST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(923, 487);
            this.Controls.Add(this.panel1);
            this.Name = "PENDINGAPPROVALLIST";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pending Approval List ";
            this.Load += new System.EventHandler(this.PENDINGAPPROVALLIST_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvPendingApprovalList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvPendingApprovalList;
    }
}