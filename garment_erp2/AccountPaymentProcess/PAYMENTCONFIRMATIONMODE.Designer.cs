namespace garment_erp2.AccountPaymentProcess
{
    partial class PAYMENTCONFIRMATIONMODE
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnPaymentConfirmation = new System.Windows.Forms.Button();
            this.ddlTrimsSupplier = new System.Windows.Forms.Label();
            this.GVSummary = new System.Windows.Forms.DataGridView();
            this.chkSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.LBLCHARGE = new System.Windows.Forms.Label();
            this.gvInvoiceBased = new System.Windows.Forms.DataGridView();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.chkInvoiceBased = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.GVSummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvInvoiceBased)).BeginInit();
            this.SuspendLayout();
            // 
            // btnPaymentConfirmation
            // 
            this.btnPaymentConfirmation.BackColor = System.Drawing.Color.MediumAquamarine;
            this.btnPaymentConfirmation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPaymentConfirmation.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPaymentConfirmation.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPaymentConfirmation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnPaymentConfirmation.Location = new System.Drawing.Point(533, 469);
            this.btnPaymentConfirmation.Name = "btnPaymentConfirmation";
            this.btnPaymentConfirmation.Size = new System.Drawing.Size(382, 94);
            this.btnPaymentConfirmation.TabIndex = 455;
            this.btnPaymentConfirmation.Text = "Payment Confirmation";
            this.btnPaymentConfirmation.UseVisualStyleBackColor = false;
            this.btnPaymentConfirmation.Click += new System.EventHandler(this.btnPaymentConfirmation_Click);
            // 
            // ddlTrimsSupplier
            // 
            this.ddlTrimsSupplier.AutoSize = true;
            this.ddlTrimsSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlTrimsSupplier.Location = new System.Drawing.Point(12, 469);
            this.ddlTrimsSupplier.Name = "ddlTrimsSupplier";
            this.ddlTrimsSupplier.Size = new System.Drawing.Size(159, 25);
            this.ddlTrimsSupplier.TabIndex = 456;
            this.ddlTrimsSupplier.Text = "Select Supplier";
            // 
            // GVSummary
            // 
            this.GVSummary.AllowUserToAddRows = false;
            this.GVSummary.AllowUserToDeleteRows = false;
            this.GVSummary.AllowUserToOrderColumns = true;
            this.GVSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVSummary.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkSelect});
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVSummary.DefaultCellStyle = dataGridViewCellStyle15;
            this.GVSummary.Location = new System.Drawing.Point(12, 34);
            this.GVSummary.Name = "GVSummary";
            this.GVSummary.Size = new System.Drawing.Size(903, 422);
            this.GVSummary.TabIndex = 457;
            this.GVSummary.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVSummary_CellContentClick);
            this.GVSummary.CurrentCellDirtyStateChanged += new System.EventHandler(this.GVSummary_CurrentCellDirtyStateChanged);
            this.GVSummary.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVSummary_RowPostPaint_1);
            // 
            // chkSelect
            // 
            this.chkSelect.HeaderText = "Select";
            this.chkSelect.Name = "chkSelect";
            // 
            // LBLCHARGE
            // 
            this.LBLCHARGE.AutoSize = true;
            this.LBLCHARGE.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLCHARGE.Location = new System.Drawing.Point(12, 536);
            this.LBLCHARGE.Name = "LBLCHARGE";
            this.LBLCHARGE.Size = new System.Drawing.Size(24, 25);
            this.LBLCHARGE.TabIndex = 458;
            this.LBLCHARGE.Text = "0";
            this.LBLCHARGE.Click += new System.EventHandler(this.label1_Click);
            // 
            // gvInvoiceBased
            // 
            this.gvInvoiceBased.AllowUserToAddRows = false;
            this.gvInvoiceBased.AllowUserToDeleteRows = false;
            this.gvInvoiceBased.AllowUserToOrderColumns = true;
            this.gvInvoiceBased.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvInvoiceBased.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn1});
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvInvoiceBased.DefaultCellStyle = dataGridViewCellStyle16;
            this.gvInvoiceBased.Location = new System.Drawing.Point(932, 34);
            this.gvInvoiceBased.Name = "gvInvoiceBased";
            this.gvInvoiceBased.Size = new System.Drawing.Size(380, 422);
            this.gvInvoiceBased.TabIndex = 459;
            this.gvInvoiceBased.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvInvoiceBased_CellContentClick);
            this.gvInvoiceBased.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvInvoiceBased_CurrentCellDirtyStateChanged);
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // chkInvoiceBased
            // 
            this.chkInvoiceBased.AutoSize = true;
            this.chkInvoiceBased.Location = new System.Drawing.Point(932, 14);
            this.chkInvoiceBased.Name = "chkInvoiceBased";
            this.chkInvoiceBased.Size = new System.Drawing.Size(115, 17);
            this.chkInvoiceBased.TabIndex = 460;
            this.chkInvoiceBased.Text = "Invoice Based Amt";
            this.chkInvoiceBased.UseVisualStyleBackColor = true;
            this.chkInvoiceBased.CheckedChanged += new System.EventHandler(this.chkInvoiceBased_CheckedChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.MediumAquamarine;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.Location = new System.Drawing.Point(932, 462);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(382, 94);
            this.button1.TabIndex = 461;
            this.button1.Text = "Merge";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.MediumAquamarine;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button2.Location = new System.Drawing.Point(1071, 5);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(92, 26);
            this.button2.TabIndex = 462;
            this.button2.Text = "&Select All";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.MediumAquamarine;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button3.Location = new System.Drawing.Point(1179, 5);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(99, 26);
            this.button3.TabIndex = 463;
            this.button3.Text = "&UnSelect all";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // PAYMENTCONFIRMATIONMODE
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1324, 577);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.chkInvoiceBased);
            this.Controls.Add(this.gvInvoiceBased);
            this.Controls.Add(this.LBLCHARGE);
            this.Controls.Add(this.GVSummary);
            this.Controls.Add(this.ddlTrimsSupplier);
            this.Controls.Add(this.btnPaymentConfirmation);
            this.Name = "PAYMENTCONFIRMATIONMODE";
            this.Text = "PAYMENTCONFIRMATIONMODE";
            this.Load += new System.EventHandler(this.PAYMENTCONFIRMATIONMODE_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GVSummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvInvoiceBased)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnPaymentConfirmation;
        private System.Windows.Forms.Label ddlTrimsSupplier;
        private System.Windows.Forms.DataGridView GVSummary;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkSelect;
        private System.Windows.Forms.Label LBLCHARGE;
        private System.Windows.Forms.DataGridView gvInvoiceBased;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.CheckBox chkInvoiceBased;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
    }
}