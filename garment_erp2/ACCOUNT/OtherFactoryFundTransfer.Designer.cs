namespace garment_erp2.ACCOUNT
{
    partial class OtherFactoryFundTransfer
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.GVSummary = new System.Windows.Forms.DataGridView();
            this.chkSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnPaymentConfirmation = new System.Windows.Forms.Button();
            this.lblttlamt = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.GVSummary)).BeginInit();
            this.SuspendLayout();
            // 
            // GVSummary
            // 
            this.GVSummary.AllowUserToAddRows = false;
            this.GVSummary.AllowUserToDeleteRows = false;
            this.GVSummary.AllowUserToOrderColumns = true;
            this.GVSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVSummary.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkSelect});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVSummary.DefaultCellStyle = dataGridViewCellStyle3;
            this.GVSummary.Location = new System.Drawing.Point(12, 46);
            this.GVSummary.Name = "GVSummary";
            this.GVSummary.Size = new System.Drawing.Size(1250, 458);
            this.GVSummary.TabIndex = 458;
            // 
            // chkSelect
            // 
            this.chkSelect.HeaderText = "Select";
            this.chkSelect.Name = "chkSelect";
            // 
            // btnPaymentConfirmation
            // 
            this.btnPaymentConfirmation.BackColor = System.Drawing.Color.MediumAquamarine;
            this.btnPaymentConfirmation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPaymentConfirmation.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPaymentConfirmation.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPaymentConfirmation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnPaymentConfirmation.Location = new System.Drawing.Point(880, 510);
            this.btnPaymentConfirmation.Name = "btnPaymentConfirmation";
            this.btnPaymentConfirmation.Size = new System.Drawing.Size(382, 91);
            this.btnPaymentConfirmation.TabIndex = 459;
            this.btnPaymentConfirmation.Text = "Fund Transfer";
            this.btnPaymentConfirmation.UseVisualStyleBackColor = false;
            // 
            // lblttlamt
            // 
            this.lblttlamt.AutoSize = true;
            this.lblttlamt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblttlamt.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblttlamt.ForeColor = System.Drawing.Color.Blue;
            this.lblttlamt.Location = new System.Drawing.Point(21, 529);
            this.lblttlamt.Name = "lblttlamt";
            this.lblttlamt.Size = new System.Drawing.Size(26, 27);
            this.lblttlamt.TabIndex = 460;
            this.lblttlamt.Text = "0";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.MediumAquamarine;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.Location = new System.Drawing.Point(666, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(187, 35);
            this.button1.TabIndex = 461;
            this.button1.Text = "Print";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // OtherFactoryFundTransfer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1262, 603);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblttlamt);
            this.Controls.Add(this.btnPaymentConfirmation);
            this.Controls.Add(this.GVSummary);
            this.Name = "OtherFactoryFundTransfer";
            this.Text = "OtherFactoryFundTransfer";
            this.Load += new System.EventHandler(this.OtherFactoryFundTransfer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GVSummary)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView GVSummary;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkSelect;
        private System.Windows.Forms.Button btnPaymentConfirmation;
        private System.Windows.Forms.Label lblttlamt;
        private System.Windows.Forms.Button button1;
    }
}