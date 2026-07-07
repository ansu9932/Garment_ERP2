namespace garment_erp2.TRIMS
{
    partial class grvdetails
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtgrvno = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnsearchgrvno = new System.Windows.Forms.Button();
            this.gvreservestockdetails = new System.Windows.Forms.DataGridView();
            this.chkSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnreserveprint = new System.Windows.Forms.Button();
            this.lbltotal = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this._txtAdditionalCharge = new System.Windows.Forms.TextBox();
            this.chkchargewithprint = new System.Windows.Forms.CheckBox();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.chkIsVatApplicable = new System.Windows.Forms.CheckBox();
            this.pnlVat = new System.Windows.Forms.Panel();
            this._txtVatAmount = new System.Windows.Forms.TextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this._txtAdditionalChargeType = new System.Windows.Forms.TextBox();
            this._txtVatCharge = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this._txtNetAmountIncludingVat = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this._txtSalesExcludingVat = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this._txtGrossAmt = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gvreservestockdetails)).BeginInit();
            this.pnlVat.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtgrvno
            // 
            this.txtgrvno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtgrvno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtgrvno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtgrvno.Location = new System.Drawing.Point(95, 29);
            this.txtgrvno.Name = "txtgrvno";
            this.txtgrvno.Size = new System.Drawing.Size(311, 20);
            this.txtgrvno.TabIndex = 235;
            this.txtgrvno.TextChanged += new System.EventHandler(this.TXTRESERVEID_TextChanged);
            this.txtgrvno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtgrvno_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 15);
            this.label3.TabIndex = 234;
            this.label3.Text = "GRV NO";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.White;
            this.btnclear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnclear.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnclear.Location = new System.Drawing.Point(528, 22);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(72, 31);
            this.btnclear.TabIndex = 233;
            this.btnclear.Text = "&CLEAR";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnsearchgrvno
            // 
            this.btnsearchgrvno.BackColor = System.Drawing.Color.White;
            this.btnsearchgrvno.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearchgrvno.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearchgrvno.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnsearchgrvno.Location = new System.Drawing.Point(423, 22);
            this.btnsearchgrvno.Name = "btnsearchgrvno";
            this.btnsearchgrvno.Size = new System.Drawing.Size(88, 31);
            this.btnsearchgrvno.TabIndex = 232;
            this.btnsearchgrvno.Text = "SEARCH ";
            this.btnsearchgrvno.UseVisualStyleBackColor = false;
            this.btnsearchgrvno.Click += new System.EventHandler(this.btnsearchgrvno_Click);
            // 
            // gvreservestockdetails
            // 
            this.gvreservestockdetails.AllowUserToAddRows = false;
            this.gvreservestockdetails.AllowUserToOrderColumns = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvreservestockdetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.gvreservestockdetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvreservestockdetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkSelect});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvreservestockdetails.DefaultCellStyle = dataGridViewCellStyle5;
            this.gvreservestockdetails.Location = new System.Drawing.Point(16, 119);
            this.gvreservestockdetails.Name = "gvreservestockdetails";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvreservestockdetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.gvreservestockdetails.Size = new System.Drawing.Size(1248, 334);
            this.gvreservestockdetails.TabIndex = 147;
            // 
            // chkSelect
            // 
            this.chkSelect.Frozen = true;
            this.chkSelect.HeaderText = "Select";
            this.chkSelect.Name = "chkSelect";
            // 
            // btnreserveprint
            // 
            this.btnreserveprint.BackColor = System.Drawing.Color.White;
            this.btnreserveprint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnreserveprint.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnreserveprint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnreserveprint.Location = new System.Drawing.Point(16, 83);
            this.btnreserveprint.Name = "btnreserveprint";
            this.btnreserveprint.Size = new System.Drawing.Size(85, 30);
            this.btnreserveprint.TabIndex = 250;
            this.btnreserveprint.Text = "Print";
            this.btnreserveprint.UseVisualStyleBackColor = false;
            this.btnreserveprint.Click += new System.EventHandler(this.btnreserveprint_Click);
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.ForeColor = System.Drawing.Color.Red;
            this.lbltotal.Location = new System.Drawing.Point(525, 90);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(15, 15);
            this.lbltotal.TabIndex = 249;
            this.lbltotal.Text = "0";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(435, 90);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(67, 15);
            this.label15.TabIndex = 248;
            this.label15.Text = "Total Qty:";
            this.label15.Click += new System.EventHandler(this.label15_Click);
            // 
            // _txtAdditionalCharge
            // 
            this._txtAdditionalCharge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtAdditionalCharge.Location = new System.Drawing.Point(209, 40);
            this._txtAdditionalCharge.Name = "_txtAdditionalCharge";
            this._txtAdditionalCharge.Size = new System.Drawing.Size(153, 20);
            this._txtAdditionalCharge.TabIndex = 1;
            this._txtAdditionalCharge.Text = "0";
            this._txtAdditionalCharge.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // chkchargewithprint
            // 
            this.chkchargewithprint.AutoSize = true;
            this.chkchargewithprint.Location = new System.Drawing.Point(189, 90);
            this.chkchargewithprint.Name = "chkchargewithprint";
            this.chkchargewithprint.Size = new System.Drawing.Size(104, 17);
            this.chkchargewithprint.TabIndex = 253;
            this.chkchargewithprint.Text = "ADD CHARGES";
            this.chkchargewithprint.UseVisualStyleBackColor = true;
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // chkIsVatApplicable
            // 
            this.chkIsVatApplicable.AutoSize = true;
            this.chkIsVatApplicable.Location = new System.Drawing.Point(18, 99);
            this.chkIsVatApplicable.Name = "chkIsVatApplicable";
            this.chkIsVatApplicable.Size = new System.Drawing.Size(119, 17);
            this.chkIsVatApplicable.TabIndex = 254;
            this.chkIsVatApplicable.Text = "IsVat Applicable (%)";
            this.chkIsVatApplicable.UseVisualStyleBackColor = true;
            this.chkIsVatApplicable.CheckedChanged += new System.EventHandler(this.chkIsVatApplicable_CheckedChanged);
            // 
            // pnlVat
            // 
            this.pnlVat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlVat.Controls.Add(this._txtVatAmount);
            this.pnlVat.Controls.Add(this.btnUpdate);
            this.pnlVat.Controls.Add(this.label6);
            this.pnlVat.Controls.Add(this._txtAdditionalChargeType);
            this.pnlVat.Controls.Add(this._txtVatCharge);
            this.pnlVat.Controls.Add(this.chkIsVatApplicable);
            this.pnlVat.Controls.Add(this.label5);
            this.pnlVat.Controls.Add(this._txtAdditionalCharge);
            this.pnlVat.Controls.Add(this.label4);
            this.pnlVat.Controls.Add(this._txtNetAmountIncludingVat);
            this.pnlVat.Controls.Add(this.label2);
            this.pnlVat.Controls.Add(this._txtSalesExcludingVat);
            this.pnlVat.Controls.Add(this.label1);
            this.pnlVat.Controls.Add(this._txtGrossAmt);
            this.pnlVat.Location = new System.Drawing.Point(15, 457);
            this.pnlVat.Name = "pnlVat";
            this.pnlVat.Size = new System.Drawing.Size(1038, 172);
            this.pnlVat.TabIndex = 255;
            // 
            // _txtVatAmount
            // 
            this._txtVatAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtVatAmount.Location = new System.Drawing.Point(209, 97);
            this._txtVatAmount.Name = "_txtVatAmount";
            this._txtVatAmount.Size = new System.Drawing.Size(153, 20);
            this._txtVatAmount.TabIndex = 260;
            this._txtVatAmount.Text = "0";
            this._txtVatAmount.TextChanged += new System.EventHandler(this._txtVatAmount_TextChanged);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.White;
            this.btnUpdate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnUpdate.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnUpdate.Location = new System.Drawing.Point(726, 113);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(301, 42);
            this.btnUpdate.TabIndex = 259;
            this.btnUpdate.Text = "&Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(376, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(151, 15);
            this.label6.TabIndex = 258;
            this.label6.Text = "Addtional Charge Type";
            // 
            // _txtAdditionalChargeType
            // 
            this._txtAdditionalChargeType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtAdditionalChargeType.Location = new System.Drawing.Point(379, 40);
            this._txtAdditionalChargeType.Name = "_txtAdditionalChargeType";
            this._txtAdditionalChargeType.Size = new System.Drawing.Size(432, 20);
            this._txtAdditionalChargeType.TabIndex = 257;
            // 
            // _txtVatCharge
            // 
            this._txtVatCharge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtVatCharge.Location = new System.Drawing.Point(156, 98);
            this._txtVatCharge.Name = "_txtVatCharge";
            this._txtVatCharge.Size = new System.Drawing.Size(31, 20);
            this._txtVatCharge.TabIndex = 256;
            this._txtVatCharge.Text = "0";
            this._txtVatCharge.TextChanged += new System.EventHandler(this._txtVatCharge_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(15, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(121, 15);
            this.label5.TabIndex = 255;
            this.label5.Text = "Additional Charge";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(15, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(172, 15);
            this.label4.TabIndex = 253;
            this.label4.Text = "Net Amount Including VAT";
            // 
            // _txtNetAmountIncludingVat
            // 
            this._txtNetAmountIncludingVat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtNetAmountIncludingVat.Location = new System.Drawing.Point(209, 128);
            this._txtNetAmountIncludingVat.Name = "_txtNetAmountIncludingVat";
            this._txtNetAmountIncludingVat.Size = new System.Drawing.Size(153, 20);
            this._txtNetAmountIncludingVat.TabIndex = 252;
            this._txtNetAmountIncludingVat.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(13, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(174, 15);
            this.label2.TabIndex = 251;
            this.label2.Text = "Total Sales Excluding VAT";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // _txtSalesExcludingVat
            // 
            this._txtSalesExcludingVat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtSalesExcludingVat.Location = new System.Drawing.Point(208, 69);
            this._txtSalesExcludingVat.Name = "_txtSalesExcludingVat";
            this._txtSalesExcludingVat.Size = new System.Drawing.Size(153, 20);
            this._txtSalesExcludingVat.TabIndex = 250;
            this._txtSalesExcludingVat.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(15, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 15);
            this.label1.TabIndex = 249;
            this.label1.Text = "Total Amount";
            // 
            // _txtGrossAmt
            // 
            this._txtGrossAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtGrossAmt.Location = new System.Drawing.Point(209, 11);
            this._txtGrossAmt.Name = "_txtGrossAmt";
            this._txtGrossAmt.Size = new System.Drawing.Size(153, 20);
            this._txtGrossAmt.TabIndex = 2;
            this._txtGrossAmt.Text = "0";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.Location = new System.Drawing.Point(617, 21);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(85, 30);
            this.button1.TabIndex = 256;
            this.button1.Text = "Print";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // grvdetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1296, 639);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pnlVat);
            this.Controls.Add(this.chkchargewithprint);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.txtgrvno);
            this.Controls.Add(this.btnreserveprint);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.btnsearchgrvno);
            this.Controls.Add(this.gvreservestockdetails);
            this.Name = "grvdetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GOODS RECEIVED  LIST";
            this.Load += new System.EventHandler(this.grvdetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvreservestockdetails)).EndInit();
            this.pnlVat.ResumeLayout(false);
            this.pnlVat.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtgrvno;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnsearchgrvno;
        private System.Windows.Forms.DataGridView gvreservestockdetails;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkSelect;
        private System.Windows.Forms.Button btnreserveprint;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox _txtAdditionalCharge;
        private System.Windows.Forms.CheckBox chkchargewithprint;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.CheckBox chkIsVatApplicable;
        private System.Windows.Forms.Panel pnlVat;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox _txtNetAmountIncludingVat;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox _txtSalesExcludingVat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox _txtGrossAmt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox _txtVatCharge;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox _txtAdditionalChargeType;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.TextBox _txtVatAmount;
        private System.Windows.Forms.Button button1;
    }
}