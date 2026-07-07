namespace garment_erp2.AccountPaymentProcess
{
    partial class EmtPaymentList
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlPayment = new System.Windows.Forms.Panel();
            this.btnCrPrint = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.txtPaymentCode = new System.Windows.Forms.TextBox();
            this.GvPayment = new System.Windows.Forms.DataGridView();
            this.button2 = new System.Windows.Forms.Button();
            this.lblPaymentCode = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.GvExpenses = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.pnlPayment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvPayment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GvExpenses)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pnlPayment);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.GvExpenses);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1361, 621);
            this.panel1.TabIndex = 2;
            // 
            // pnlPayment
            // 
            this.pnlPayment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPayment.Controls.Add(this.lblStatus);
            this.pnlPayment.Controls.Add(this.btnCrPrint);
            this.pnlPayment.Controls.Add(this.btnPrint);
            this.pnlPayment.Controls.Add(this.txtPaymentCode);
            this.pnlPayment.Controls.Add(this.GvPayment);
            this.pnlPayment.Controls.Add(this.button2);
            this.pnlPayment.Controls.Add(this.lblPaymentCode);
            this.pnlPayment.Location = new System.Drawing.Point(61, 99);
            this.pnlPayment.Name = "pnlPayment";
            this.pnlPayment.Size = new System.Drawing.Size(1184, 480);
            this.pnlPayment.TabIndex = 428;
            this.pnlPayment.Visible = false;
            // 
            // btnCrPrint
            // 
            this.btnCrPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnCrPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnCrPrint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCrPrint.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCrPrint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnCrPrint.Location = new System.Drawing.Point(769, 11);
            this.btnCrPrint.Name = "btnCrPrint";
            this.btnCrPrint.Size = new System.Drawing.Size(204, 32);
            this.btnCrPrint.TabIndex = 450;
            this.btnCrPrint.Text = "&Cross Tab Print";
            this.btnCrPrint.UseVisualStyleBackColor = false;
            this.btnCrPrint.Click += new System.EventHandler(this.btnCrPrint_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPrint.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnPrint.Location = new System.Drawing.Point(480, 11);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(159, 32);
            this.btnPrint.TabIndex = 449;
            this.btnPrint.Text = "&Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // txtPaymentCode
            // 
            this.txtPaymentCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPaymentCode.Enabled = false;
            this.txtPaymentCode.Location = new System.Drawing.Point(143, 11);
            this.txtPaymentCode.Name = "txtPaymentCode";
            this.txtPaymentCode.ReadOnly = true;
            this.txtPaymentCode.Size = new System.Drawing.Size(163, 20);
            this.txtPaymentCode.TabIndex = 448;
            // 
            // GvPayment
            // 
            this.GvPayment.AllowUserToAddRows = false;
            this.GvPayment.AllowUserToDeleteRows = false;
            this.GvPayment.AllowUserToOrderColumns = true;
            this.GvPayment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 8.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GvPayment.DefaultCellStyle = dataGridViewCellStyle1;
            this.GvPayment.Location = new System.Drawing.Point(17, 55);
            this.GvPayment.Name = "GvPayment";
            this.GvPayment.Size = new System.Drawing.Size(1143, 406);
            this.GvPayment.TabIndex = 447;
            this.GvPayment.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GvPayment_RowPostPaint);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button2.Location = new System.Drawing.Point(1048, 11);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(112, 32);
            this.button2.TabIndex = 446;
            this.button2.Text = "&CLOSED";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // lblPaymentCode
            // 
            this.lblPaymentCode.AutoSize = true;
            this.lblPaymentCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentCode.Location = new System.Drawing.Point(14, 11);
            this.lblPaymentCode.Name = "lblPaymentCode";
            this.lblPaymentCode.Size = new System.Drawing.Size(111, 15);
            this.lblPaymentCode.TabIndex = 431;
            this.lblPaymentCode.Text = "Payment Code #";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(20, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(372, 19);
            this.label2.TabIndex = 423;
            this.label2.Text = "Services Provider(Debit) ---->  Bank (Creadit)";
            // 
            // GvExpenses
            // 
            this.GvExpenses.AllowUserToAddRows = false;
            this.GvExpenses.AllowUserToDeleteRows = false;
            this.GvExpenses.AllowUserToOrderColumns = true;
            this.GvExpenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GvExpenses.DefaultCellStyle = dataGridViewCellStyle2;
            this.GvExpenses.Location = new System.Drawing.Point(20, 31);
            this.GvExpenses.Name = "GvExpenses";
            this.GvExpenses.Size = new System.Drawing.Size(1336, 565);
            this.GvExpenses.TabIndex = 0;
            this.GvExpenses.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GvExpenses_CellClick);
            this.GvExpenses.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GvExpenses_RowPostPaint);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(347, 37);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(111, 15);
            this.lblStatus.TabIndex = 451;
            this.lblStatus.Text = "Payment Code #";
            this.lblStatus.Visible = false;
            // 
            // EmtPaymentList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1361, 621);
            this.Controls.Add(this.panel1);
            this.Name = "EmtPaymentList";
            this.Text = "EmtPaymentList";
            this.Load += new System.EventHandler(this.EmtPaymentList_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlPayment.ResumeLayout(false);
            this.pnlPayment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvPayment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GvExpenses)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView GvExpenses;
        private System.Windows.Forms.Panel pnlPayment;
        private System.Windows.Forms.DataGridView GvPayment;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label lblPaymentCode;
        private System.Windows.Forms.TextBox txtPaymentCode;
        private System.Windows.Forms.Button btnCrPrint;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Label lblStatus;
    }
}