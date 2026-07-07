namespace garment_erp2.EMT_DEPT
{
    partial class STOCKRECONCILATIONREPORT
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlList = new System.Windows.Forms.Panel();
            this.pnlLineCodeList = new System.Windows.Forms.Panel();
            this.btnPrintLinecode = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.GvLineCodeList = new System.Windows.Forms.DataGridView();
            this.lblSelectedEmtReconcilationDate = new System.Windows.Forms.Label();
            this.btnPrint = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.okButton = new System.Windows.Forms.Button();
            this.gvstockverfication = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.pnlList.SuspendLayout();
            this.pnlLineCodeList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvLineCodeList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvstockverfication)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlList
            // 
            this.pnlList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pnlList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlList.Controls.Add(this.pnlLineCodeList);
            this.pnlList.Controls.Add(this.btnPrint);
            this.pnlList.Controls.Add(this.label1);
            this.pnlList.Controls.Add(this.dateTimePicker1);
            this.pnlList.Controls.Add(this.okButton);
            this.pnlList.Controls.Add(this.gvstockverfication);
            this.pnlList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlList.Location = new System.Drawing.Point(0, 0);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(1310, 688);
            this.pnlList.TabIndex = 4;
            // 
            // pnlLineCodeList
            // 
            this.pnlLineCodeList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pnlLineCodeList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLineCodeList.Controls.Add(this.button1);
            this.pnlLineCodeList.Controls.Add(this.btnPrintLinecode);
            this.pnlLineCodeList.Controls.Add(this.button2);
            this.pnlLineCodeList.Controls.Add(this.GvLineCodeList);
            this.pnlLineCodeList.Controls.Add(this.lblSelectedEmtReconcilationDate);
            this.pnlLineCodeList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLineCodeList.Location = new System.Drawing.Point(0, 0);
            this.pnlLineCodeList.Name = "pnlLineCodeList";
            this.pnlLineCodeList.Size = new System.Drawing.Size(1308, 686);
            this.pnlLineCodeList.TabIndex = 375;
            this.pnlLineCodeList.Visible = false;
            this.pnlLineCodeList.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLineCodeList_Paint);
            // 
            // btnPrintLinecode
            // 
            this.btnPrintLinecode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnPrintLinecode.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPrintLinecode.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPrintLinecode.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintLinecode.ForeColor = System.Drawing.Color.Firebrick;
            this.btnPrintLinecode.Location = new System.Drawing.Point(803, 3);
            this.btnPrintLinecode.Name = "btnPrintLinecode";
            this.btnPrintLinecode.Size = new System.Drawing.Size(240, 45);
            this.btnPrintLinecode.TabIndex = 374;
            this.btnPrintLinecode.Text = "&Print";
            this.btnPrintLinecode.UseVisualStyleBackColor = false;
            this.btnPrintLinecode.Click += new System.EventHandler(this.btnPrintLinecode_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Firebrick;
            this.button2.Location = new System.Drawing.Point(1049, 3);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(240, 45);
            this.button2.TabIndex = 105;
            this.button2.Text = "Back";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // GvLineCodeList
            // 
            this.GvLineCodeList.AllowUserToAddRows = false;
            this.GvLineCodeList.AllowUserToDeleteRows = false;
            this.GvLineCodeList.AllowUserToOrderColumns = true;
            this.GvLineCodeList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GvLineCodeList.DefaultCellStyle = dataGridViewCellStyle5;
            this.GvLineCodeList.Location = new System.Drawing.Point(11, 54);
            this.GvLineCodeList.Name = "GvLineCodeList";
            this.GvLineCodeList.Size = new System.Drawing.Size(1278, 622);
            this.GvLineCodeList.TabIndex = 104;
            this.GvLineCodeList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GvLineCodeList_RowPostPaint);
            // 
            // lblSelectedEmtReconcilationDate
            // 
            this.lblSelectedEmtReconcilationDate.AutoSize = true;
            this.lblSelectedEmtReconcilationDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSelectedEmtReconcilationDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedEmtReconcilationDate.Location = new System.Drawing.Point(20, 10);
            this.lblSelectedEmtReconcilationDate.Name = "lblSelectedEmtReconcilationDate";
            this.lblSelectedEmtReconcilationDate.Size = new System.Drawing.Size(327, 27);
            this.lblSelectedEmtReconcilationDate.TabIndex = 373;
            this.lblSelectedEmtReconcilationDate.Text = "EMT RECONCILATION DATE ::";
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnPrint.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.Firebrick;
            this.btnPrint.Location = new System.Drawing.Point(803, 3);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(240, 45);
            this.btnPrint.TabIndex = 374;
            this.btnPrint.Text = "&Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Location = new System.Drawing.Point(21, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 15);
            this.label1.TabIndex = 373;
            this.label1.Text = "EMT RECONCILATION DATE ::";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(190, 11);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(209, 20);
            this.dateTimePicker1.TabIndex = 372;
            this.dateTimePicker1.CloseUp += new System.EventHandler(this.dateTimePicker1_CloseUp);
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // okButton
            // 
            this.okButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.okButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.okButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.okButton.ForeColor = System.Drawing.Color.Firebrick;
            this.okButton.Location = new System.Drawing.Point(1049, 3);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(240, 45);
            this.okButton.TabIndex = 105;
            this.okButton.Text = "MAIN MENU";
            this.okButton.UseVisualStyleBackColor = false;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // gvstockverfication
            // 
            this.gvstockverfication.AllowUserToAddRows = false;
            this.gvstockverfication.AllowUserToDeleteRows = false;
            this.gvstockverfication.AllowUserToOrderColumns = true;
            this.gvstockverfication.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvstockverfication.DefaultCellStyle = dataGridViewCellStyle6;
            this.gvstockverfication.Location = new System.Drawing.Point(11, 54);
            this.gvstockverfication.Name = "gvstockverfication";
            this.gvstockverfication.Size = new System.Drawing.Size(1278, 622);
            this.gvstockverfication.TabIndex = 104;
            this.gvstockverfication.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvstockverfication_CellClick);
            this.gvstockverfication.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvstockverfication_RowPostPaint);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Firebrick;
            this.button1.Location = new System.Drawing.Point(468, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(312, 45);
            this.button1.TabIndex = 375;
            this.button1.Text = "&Print Size Wise";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // STOCKRECONCILATIONREPORT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1310, 688);
            this.Controls.Add(this.pnlList);
            this.Name = "STOCKRECONCILATIONREPORT";
            this.Text = "STOCK RECONCILATION REPORT";
            this.Load += new System.EventHandler(this.STOCKRECONCILATIONREPORT_Load);
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            this.pnlLineCodeList.ResumeLayout(false);
            this.pnlLineCodeList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvLineCodeList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvstockverfication)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.DataGridView gvstockverfication;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Panel pnlLineCodeList;
        private System.Windows.Forms.Button btnPrintLinecode;
        private System.Windows.Forms.Label lblSelectedEmtReconcilationDate;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView GvLineCodeList;
        private System.Windows.Forms.Button button1;
    }
}