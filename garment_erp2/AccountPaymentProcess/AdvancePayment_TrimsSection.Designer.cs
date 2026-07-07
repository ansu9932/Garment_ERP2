namespace garment_erp2.AccountPaymentProcess
{
    partial class AdvancePayment_TrimsSection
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
            this.btnRdyToMakePayment = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rbtFullpayment = new System.Windows.Forms.RadioButton();
            this.rbtAdvance = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.gvPendingAdvancePayment = new System.Windows.Forms.DataGridView();
            this.chkSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvPendingAdvancePayment)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnRdyToMakePayment);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.gvPendingAdvancePayment);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 601);
            this.panel1.TabIndex = 4;
            // 
            // btnRdyToMakePayment
            // 
            this.btnRdyToMakePayment.BackColor = System.Drawing.Color.CadetBlue;
            this.btnRdyToMakePayment.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnRdyToMakePayment.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRdyToMakePayment.ForeColor = System.Drawing.Color.Black;
            this.btnRdyToMakePayment.Location = new System.Drawing.Point(22, 79);
            this.btnRdyToMakePayment.Name = "btnRdyToMakePayment";
            this.btnRdyToMakePayment.Size = new System.Drawing.Size(268, 28);
            this.btnRdyToMakePayment.TabIndex = 379;
            this.btnRdyToMakePayment.Text = "Rdy To Make Payment";
            this.btnRdyToMakePayment.UseVisualStyleBackColor = false;
            this.btnRdyToMakePayment.Click += new System.EventHandler(this.btnRdyToMakePayment_Click);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.rbtFullpayment);
            this.panel2.Controls.Add(this.rbtAdvance);
            this.panel2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.Location = new System.Drawing.Point(191, 7);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(255, 27);
            this.panel2.TabIndex = 378;
            // 
            // rbtFullpayment
            // 
            this.rbtFullpayment.AutoSize = true;
            this.rbtFullpayment.Font = new System.Drawing.Font("Verdana", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtFullpayment.Location = new System.Drawing.Point(125, 5);
            this.rbtFullpayment.Name = "rbtFullpayment";
            this.rbtFullpayment.Size = new System.Drawing.Size(110, 17);
            this.rbtFullpayment.TabIndex = 8;
            this.rbtFullpayment.Text = "Full Payment";
            this.rbtFullpayment.UseVisualStyleBackColor = true;
            this.rbtFullpayment.CheckedChanged += new System.EventHandler(this.rbtFullpayment_CheckedChanged);
            // 
            // rbtAdvance
            // 
            this.rbtAdvance.AutoSize = true;
            this.rbtAdvance.Checked = true;
            this.rbtAdvance.Font = new System.Drawing.Font("Verdana", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtAdvance.Location = new System.Drawing.Point(17, 5);
            this.rbtAdvance.Name = "rbtAdvance";
            this.rbtAdvance.Size = new System.Drawing.Size(81, 17);
            this.rbtAdvance.TabIndex = 6;
            this.rbtAdvance.TabStop = true;
            this.rbtAdvance.Text = "Advance";
            this.rbtAdvance.UseVisualStyleBackColor = true;
            this.rbtAdvance.CheckedChanged += new System.EventHandler(this.rbtAdvance_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkBlue;
            this.label5.Location = new System.Drawing.Point(19, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(166, 14);
            this.label5.TabIndex = 377;
            this.label5.Text = "PENDING REQUEST LIST :";
            // 
            // gvPendingAdvancePayment
            // 
            this.gvPendingAdvancePayment.AllowUserToAddRows = false;
            this.gvPendingAdvancePayment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvPendingAdvancePayment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkSelect});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvPendingAdvancePayment.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvPendingAdvancePayment.Location = new System.Drawing.Point(22, 113);
            this.gvPendingAdvancePayment.Name = "gvPendingAdvancePayment";
            this.gvPendingAdvancePayment.Size = new System.Drawing.Size(1332, 465);
            this.gvPendingAdvancePayment.TabIndex = 349;
            this.gvPendingAdvancePayment.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvTrimsOrder_CurrentCellDirtyStateChanged);
            // 
            // chkSelect
            // 
            this.chkSelect.Frozen = true;
            this.chkSelect.HeaderText = "Select";
            this.chkSelect.Name = "chkSelect";
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // AdvancePayment_TrimsSection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 601);
            this.Controls.Add(this.panel1);
            this.Name = "AdvancePayment_TrimsSection";
            this.Text = "AdvancePayment_TrimsSection";
            this.Load += new System.EventHandler(this.AdvancePayment_TrimsSection_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvPendingAdvancePayment)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvPendingAdvancePayment;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rbtFullpayment;
        private System.Windows.Forms.RadioButton rbtAdvance;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnRdyToMakePayment;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkSelect;
    }
}