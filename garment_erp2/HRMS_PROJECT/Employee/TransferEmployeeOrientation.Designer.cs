namespace garment_erp2.HRMS_PROJECT.Employee
{
    partial class TransferEmployeeOrientation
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
            this.pnlempnamelist = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.gvEmployeeTransferDetails = new System.Windows.Forms.DataGridView();
            this.gvEmpList = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlempnamelist.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmployeeTransferDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlempnamelist
            // 
            this.pnlempnamelist.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.pnlempnamelist.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlempnamelist.Controls.Add(this.label1);
            this.pnlempnamelist.Controls.Add(this.gvEmployeeTransferDetails);
            this.pnlempnamelist.Controls.Add(this.label3);
            this.pnlempnamelist.Controls.Add(this.gvEmpList);
            this.pnlempnamelist.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlempnamelist.Location = new System.Drawing.Point(0, 0);
            this.pnlempnamelist.Name = "pnlempnamelist";
            this.pnlempnamelist.Size = new System.Drawing.Size(1269, 609);
            this.pnlempnamelist.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(11, 330);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(388, 31);
            this.label1.TabIndex = 442;
            this.label1.Text = "EMPLOYEE TRANSFER DETAILS";
            // 
            // gvEmployeeTransferDetails
            // 
            this.gvEmployeeTransferDetails.AllowUserToAddRows = false;
            this.gvEmployeeTransferDetails.AllowUserToDeleteRows = false;
            this.gvEmployeeTransferDetails.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.gvEmployeeTransferDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvEmployeeTransferDetails.Location = new System.Drawing.Point(11, 374);
            this.gvEmployeeTransferDetails.Name = "gvEmployeeTransferDetails";
            this.gvEmployeeTransferDetails.Size = new System.Drawing.Size(1300, 222);
            this.gvEmployeeTransferDetails.TabIndex = 441;
            // 
            // gvEmpList
            // 
            this.gvEmpList.AllowUserToAddRows = false;
            this.gvEmpList.AllowUserToDeleteRows = false;
            this.gvEmpList.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.gvEmpList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvEmpList.Location = new System.Drawing.Point(11, 47);
            this.gvEmpList.Name = "gvEmpList";
            this.gvEmpList.Size = new System.Drawing.Size(1292, 233);
            this.gvEmpList.TabIndex = 418;
            this.gvEmpList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvEmpList_CellClick);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(11, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(455, 31);
            this.label3.TabIndex = 440;
            this.label3.Text = "TRANSFER EMPLOYEE ORIENTATION";
            // 
            // TransferEmployeeOrientation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1269, 609);
            this.Controls.Add(this.pnlempnamelist);
            this.Name = "TransferEmployeeOrientation";
            this.Text = "TransferEmployeeOrientation";
            this.Load += new System.EventHandler(this.TransferEmployeeOrientation_Load);
            this.pnlempnamelist.ResumeLayout(false);
            this.pnlempnamelist.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmployeeTransferDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlempnamelist;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gvEmployeeTransferDetails;
        private System.Windows.Forms.DataGridView gvEmpList;
        private System.Windows.Forms.Label label3;
    }
}