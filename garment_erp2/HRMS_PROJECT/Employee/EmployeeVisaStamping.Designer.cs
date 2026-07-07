namespace garment_erp2.HRMS_PROJECT.Employee
{
    partial class EmployeeVisaStamping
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
            this.dataGridViewCheckBoxColumn2 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlCharges = new System.Windows.Forms.Panel();
            this.gvVisaAttesCharges = new System.Windows.Forms.DataGridView();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ddlMainCtg = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnUnSelectAll = new System.Windows.Forms.Button();
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rbtCheque = new System.Windows.Forms.RadioButton();
            this.rbtCash = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnRequestToCashier = new System.Windows.Forms.Button();
            this.gvEmployeeVisaStamping = new System.Windows.Forms.DataGridView();
            this.chkselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.pnlCharges.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVisaAttesCharges)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmployeeVisaStamping)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewCheckBoxColumn2
            // 
            this.dataGridViewCheckBoxColumn2.Frozen = true;
            this.dataGridViewCheckBoxColumn2.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn2.Name = "dataGridViewCheckBoxColumn2";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pnlCharges);
            this.panel1.Controls.Add(this.btnUnSelectAll);
            this.panel1.Controls.Add(this.btnSelectAll);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.gvEmployeeVisaStamping);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1311, 577);
            this.panel1.TabIndex = 8;
            // 
            // pnlCharges
            // 
            this.pnlCharges.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlCharges.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCharges.Controls.Add(this.gvVisaAttesCharges);
            this.pnlCharges.Controls.Add(this.ddlMainCtg);
            this.pnlCharges.Controls.Add(this.label2);
            this.pnlCharges.Location = new System.Drawing.Point(361, 337);
            this.pnlCharges.Name = "pnlCharges";
            this.pnlCharges.Size = new System.Drawing.Size(921, 225);
            this.pnlCharges.TabIndex = 432;
            // 
            // gvVisaAttesCharges
            // 
            this.gvVisaAttesCharges.AllowUserToAddRows = false;
            this.gvVisaAttesCharges.AllowUserToDeleteRows = false;
            this.gvVisaAttesCharges.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.gvVisaAttesCharges.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvVisaAttesCharges.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn1});
            this.gvVisaAttesCharges.Location = new System.Drawing.Point(152, 38);
            this.gvVisaAttesCharges.Name = "gvVisaAttesCharges";
            this.gvVisaAttesCharges.Size = new System.Drawing.Size(748, 177);
            this.gvVisaAttesCharges.TabIndex = 422;
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // ddlMainCtg
            // 
            this.ddlMainCtg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlMainCtg.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlMainCtg.FormattingEnabled = true;
            this.ddlMainCtg.Location = new System.Drawing.Point(152, 3);
            this.ddlMainCtg.Name = "ddlMainCtg";
            this.ddlMainCtg.Size = new System.Drawing.Size(360, 24);
            this.ddlMainCtg.TabIndex = 431;
            this.ddlMainCtg.SelectedIndexChanged += new System.EventHandler(this.ddlMainCtg_SelectedIndexChanged);
            this.ddlMainCtg.SelectedValueChanged += new System.EventHandler(this.ddlMainCtg_SelectedValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(15, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 17);
            this.label2.TabIndex = 430;
            this.label2.Text = "Select Main Ctg :";
            // 
            // btnUnSelectAll
            // 
            this.btnUnSelectAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnUnSelectAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnUnSelectAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnUnSelectAll.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUnSelectAll.ForeColor = System.Drawing.Color.Black;
            this.btnUnSelectAll.Location = new System.Drawing.Point(165, 5);
            this.btnUnSelectAll.Name = "btnUnSelectAll";
            this.btnUnSelectAll.Size = new System.Drawing.Size(157, 44);
            this.btnUnSelectAll.TabIndex = 421;
            this.btnUnSelectAll.Text = "&UnSelect All";
            this.btnUnSelectAll.UseVisualStyleBackColor = false;
            this.btnUnSelectAll.Click += new System.EventHandler(this.btnUnSelectAll_Click);
            // 
            // btnSelectAll
            // 
            this.btnSelectAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSelectAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSelectAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSelectAll.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectAll.ForeColor = System.Drawing.Color.Black;
            this.btnSelectAll.Location = new System.Drawing.Point(21, 5);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(129, 44);
            this.btnSelectAll.TabIndex = 420;
            this.btnSelectAll.Text = "&Select All";
            this.btnSelectAll.UseVisualStyleBackColor = false;
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gainsboro;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.txtRemark);
            this.panel2.Controls.Add(this.btnClear);
            this.panel2.Controls.Add(this.btnRequestToCashier);
            this.panel2.Location = new System.Drawing.Point(11, 337);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(344, 216);
            this.panel2.TabIndex = 419;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(7, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 17);
            this.label3.TabIndex = 434;
            this.label3.Text = "Payment Mode ";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.rbtCheque);
            this.panel3.Controls.Add(this.rbtCash);
            this.panel3.Location = new System.Drawing.Point(127, 6);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(212, 27);
            this.panel3.TabIndex = 433;
            // 
            // rbtCheque
            // 
            this.rbtCheque.AutoSize = true;
            this.rbtCheque.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtCheque.Location = new System.Drawing.Point(87, 3);
            this.rbtCheque.Name = "rbtCheque";
            this.rbtCheque.Size = new System.Drawing.Size(90, 21);
            this.rbtCheque.TabIndex = 432;
            this.rbtCheque.Text = "CHEQUE";
            this.rbtCheque.UseVisualStyleBackColor = true;
            // 
            // rbtCash
            // 
            this.rbtCash.AutoSize = true;
            this.rbtCash.Checked = true;
            this.rbtCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtCash.Location = new System.Drawing.Point(3, 3);
            this.rbtCash.Name = "rbtCash";
            this.rbtCash.Size = new System.Drawing.Size(67, 21);
            this.rbtCash.TabIndex = 431;
            this.rbtCash.TabStop = true;
            this.rbtCash.Text = "CASH";
            this.rbtCash.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 15);
            this.label1.TabIndex = 432;
            this.label1.Text = "Remark ::";
            // 
            // txtRemark
            // 
            this.txtRemark.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtRemark.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemark.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemark.Location = new System.Drawing.Point(5, 70);
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.Size = new System.Drawing.Size(324, 89);
            this.txtRemark.TabIndex = 431;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(228, 168);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(101, 32);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "&Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // btnRequestToCashier
            // 
            this.btnRequestToCashier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnRequestToCashier.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnRequestToCashier.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRequestToCashier.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRequestToCashier.ForeColor = System.Drawing.Color.Black;
            this.btnRequestToCashier.Location = new System.Drawing.Point(4, 168);
            this.btnRequestToCashier.Name = "btnRequestToCashier";
            this.btnRequestToCashier.Size = new System.Drawing.Size(218, 32);
            this.btnRequestToCashier.TabIndex = 4;
            this.btnRequestToCashier.Text = "&REQUEST TO CASHIER";
            this.btnRequestToCashier.UseVisualStyleBackColor = false;
            this.btnRequestToCashier.Click += new System.EventHandler(this.btnRequestToCashier_Click);
            // 
            // gvEmployeeVisaStamping
            // 
            this.gvEmployeeVisaStamping.AllowUserToAddRows = false;
            this.gvEmployeeVisaStamping.AllowUserToDeleteRows = false;
            this.gvEmployeeVisaStamping.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.gvEmployeeVisaStamping.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvEmployeeVisaStamping.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect});
            this.gvEmployeeVisaStamping.Location = new System.Drawing.Point(10, 55);
            this.gvEmployeeVisaStamping.Name = "gvEmployeeVisaStamping";
            this.gvEmployeeVisaStamping.Size = new System.Drawing.Size(1271, 276);
            this.gvEmployeeVisaStamping.TabIndex = 418;
            // 
            // chkselect
            // 
            this.chkselect.Frozen = true;
            this.chkselect.HeaderText = "Select";
            this.chkselect.Name = "chkselect";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(417, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(564, 41);
            this.label5.TabIndex = 411;
            this.label5.Text = "EMPLOYEE  VISA STAMPING  LIST";
            // 
            // EmployeeVisaStamping
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1311, 577);
            this.Controls.Add(this.panel1);
            this.Name = "EmployeeVisaStamping";
            this.Text = "EmployeeVisaStamping";
            this.Load += new System.EventHandler(this.EmployeeVisaStamping_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlCharges.ResumeLayout(false);
            this.pnlCharges.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVisaAttesCharges)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmployeeVisaStamping)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlCharges;
        private System.Windows.Forms.DataGridView gvVisaAttesCharges;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.ComboBox ddlMainCtg;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnUnSelectAll;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rbtCheque;
        private System.Windows.Forms.RadioButton rbtCash;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnRequestToCashier;
        private System.Windows.Forms.DataGridView gvEmployeeVisaStamping;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2;
    }
}