namespace garment_erp2.HRMS_PROJECT.Employee
{
    partial class EmployeeTransferForm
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
            this.label3 = new System.Windows.Forms.Label();
            this._txtempid = new System.Windows.Forms.TextBox();
            this.gvEmpList = new System.Windows.Forms.DataGridView();
            this.gvEmployeeTransferDetails = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ddltransferfcyid = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this._txtrequestedby = new System.Windows.Forms.TextBox();
            this.ddlemployeetransferstatus = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btntransfer = new System.Windows.Forms.Button();
            this.pnlempnamelist.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmployeeTransferDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlempnamelist
            // 
            this.pnlempnamelist.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.pnlempnamelist.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlempnamelist.Controls.Add(this.btntransfer);
            this.pnlempnamelist.Controls.Add(this.ddlemployeetransferstatus);
            this.pnlempnamelist.Controls.Add(this.label5);
            this.pnlempnamelist.Controls.Add(this._txtrequestedby);
            this.pnlempnamelist.Controls.Add(this.label4);
            this.pnlempnamelist.Controls.Add(this.ddltransferfcyid);
            this.pnlempnamelist.Controls.Add(this.label2);
            this.pnlempnamelist.Controls.Add(this.label1);
            this.pnlempnamelist.Controls.Add(this.gvEmployeeTransferDetails);
            this.pnlempnamelist.Controls.Add(this.label3);
            this.pnlempnamelist.Controls.Add(this._txtempid);
            this.pnlempnamelist.Controls.Add(this.gvEmpList);
            this.pnlempnamelist.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlempnamelist.Location = new System.Drawing.Point(0, 0);
            this.pnlempnamelist.Name = "pnlempnamelist";
            this.pnlempnamelist.Size = new System.Drawing.Size(1316, 605);
            this.pnlempnamelist.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(11, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 31);
            this.label3.TabIndex = 440;
            this.label3.Text = "EMP ID ";
            // 
            // _txtempid
            // 
            this._txtempid.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this._txtempid.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this._txtempid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtempid.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtempid.Location = new System.Drawing.Point(132, 6);
            this._txtempid.Name = "_txtempid";
            this._txtempid.Size = new System.Drawing.Size(390, 35);
            this._txtempid.TabIndex = 439;
            this._txtempid.KeyDown += new System.Windows.Forms.KeyEventHandler(this._txtempid_KeyDown);
            // 
            // gvEmpList
            // 
            this.gvEmpList.AllowUserToAddRows = false;
            this.gvEmpList.AllowUserToDeleteRows = false;
            this.gvEmpList.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.gvEmpList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvEmpList.Location = new System.Drawing.Point(11, 47);
            this.gvEmpList.Name = "gvEmpList";
            this.gvEmpList.Size = new System.Drawing.Size(1292, 131);
            this.gvEmpList.TabIndex = 418;
            // 
            // gvEmployeeTransferDetails
            // 
            this.gvEmployeeTransferDetails.AllowUserToAddRows = false;
            this.gvEmployeeTransferDetails.AllowUserToDeleteRows = false;
            this.gvEmployeeTransferDetails.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.gvEmployeeTransferDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvEmployeeTransferDetails.Location = new System.Drawing.Point(11, 440);
            this.gvEmployeeTransferDetails.Name = "gvEmployeeTransferDetails";
            this.gvEmployeeTransferDetails.Size = new System.Drawing.Size(1300, 156);
            this.gvEmployeeTransferDetails.TabIndex = 441;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(11, 406);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(388, 31);
            this.label1.TabIndex = 442;
            this.label1.Text = "EMPLOYEE TRANSFER DETAILS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(11, 193);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(307, 31);
            this.label2.TabIndex = 443;
            this.label2.Text = "TRANSFER TO FACTORY";
            // 
            // ddltransferfcyid
            // 
            this.ddltransferfcyid.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddltransferfcyid.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddltransferfcyid.FormattingEnabled = true;
            this.ddltransferfcyid.Location = new System.Drawing.Point(11, 227);
            this.ddltransferfcyid.Name = "ddltransferfcyid";
            this.ddltransferfcyid.Size = new System.Drawing.Size(307, 33);
            this.ddltransferfcyid.TabIndex = 444;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(338, 193);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(203, 31);
            this.label4.TabIndex = 445;
            this.label4.Text = "REQUESTED BY";
            // 
            // _txtrequestedby
            // 
            this._txtrequestedby.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this._txtrequestedby.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this._txtrequestedby.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtrequestedby.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtrequestedby.Location = new System.Drawing.Point(338, 227);
            this._txtrequestedby.Name = "_txtrequestedby";
            this._txtrequestedby.Size = new System.Drawing.Size(207, 35);
            this._txtrequestedby.TabIndex = 446;
            // 
            // ddlemployeetransferstatus
            // 
            this.ddlemployeetransferstatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlemployeetransferstatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlemployeetransferstatus.FormattingEnabled = true;
            this.ddlemployeetransferstatus.Items.AddRange(new object[] {
            "Temporory",
            "Permenant"});
            this.ddlemployeetransferstatus.Location = new System.Drawing.Point(595, 227);
            this.ddlemployeetransferstatus.Name = "ddlemployeetransferstatus";
            this.ddlemployeetransferstatus.Size = new System.Drawing.Size(385, 33);
            this.ddlemployeetransferstatus.TabIndex = 448;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(595, 193);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(385, 31);
            this.label5.TabIndex = 447;
            this.label5.Text = "EMPLOYEE TRANSFER STATUS";
            // 
            // btntransfer
            // 
            this.btntransfer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btntransfer.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntransfer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btntransfer.Location = new System.Drawing.Point(1003, 193);
            this.btntransfer.Name = "btntransfer";
            this.btntransfer.Size = new System.Drawing.Size(289, 69);
            this.btntransfer.TabIndex = 484;
            this.btntransfer.Text = "&Transfer";
            this.btntransfer.UseVisualStyleBackColor = true;
            this.btntransfer.Click += new System.EventHandler(this.btntransfer_Click);
            // 
            // EmployeeTransferForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1316, 605);
            this.Controls.Add(this.pnlempnamelist);
            this.Name = "EmployeeTransferForm";
            this.Text = "EmployeeTransferForm";
            this.Load += new System.EventHandler(this.EmployeeTransferForm_Load);
            this.pnlempnamelist.ResumeLayout(false);
            this.pnlempnamelist.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmployeeTransferDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlempnamelist;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox _txtempid;
        private System.Windows.Forms.DataGridView gvEmpList;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gvEmployeeTransferDetails;
        private System.Windows.Forms.ComboBox ddlemployeetransferstatus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox _txtrequestedby;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox ddltransferfcyid;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btntransfer;
    }
}