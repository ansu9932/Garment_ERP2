namespace garment_erp2.MACHINERY_CHART
{
    partial class machinerypartsdetails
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pnlgrvno = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.lblmachineunitno = new System.Windows.Forms.Label();
            this.btngrvno = new System.Windows.Forms.Button();
            this.txtbillofentry = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtinvoiceno = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlgrvno.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Verdana", 8F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridView1.Location = new System.Drawing.Point(12, 41);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(1342, 533);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dataGridView1_RowPostPaint);
            // 
            // pnlgrvno
            // 
            this.pnlgrvno.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.pnlgrvno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlgrvno.Controls.Add(this.button1);
            this.pnlgrvno.Controls.Add(this.lblmachineunitno);
            this.pnlgrvno.Controls.Add(this.btngrvno);
            this.pnlgrvno.Controls.Add(this.txtbillofentry);
            this.pnlgrvno.Controls.Add(this.label1);
            this.pnlgrvno.Controls.Add(this.txtinvoiceno);
            this.pnlgrvno.Controls.Add(this.label3);
            this.pnlgrvno.Location = new System.Drawing.Point(343, 100);
            this.pnlgrvno.Name = "pnlgrvno";
            this.pnlgrvno.Size = new System.Drawing.Size(557, 211);
            this.pnlgrvno.TabIndex = 1;
            this.pnlgrvno.Visible = false;
            this.pnlgrvno.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlgrvno_Paint);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Location = new System.Drawing.Point(489, -1);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(63, 37);
            this.button1.TabIndex = 327;
            this.button1.Text = "&CLOSED";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblmachineunitno
            // 
            this.lblmachineunitno.AutoSize = true;
            this.lblmachineunitno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblmachineunitno.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmachineunitno.Location = new System.Drawing.Point(16, 10);
            this.lblmachineunitno.Name = "lblmachineunitno";
            this.lblmachineunitno.Size = new System.Drawing.Size(2, 22);
            this.lblmachineunitno.TabIndex = 326;
            // 
            // btngrvno
            // 
            this.btngrvno.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btngrvno.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btngrvno.Location = new System.Drawing.Point(182, 138);
            this.btngrvno.Name = "btngrvno";
            this.btngrvno.Size = new System.Drawing.Size(209, 37);
            this.btngrvno.TabIndex = 325;
            this.btngrvno.Text = "GRV NO";
            this.btngrvno.UseVisualStyleBackColor = false;
            this.btngrvno.Click += new System.EventHandler(this.btngrvno_Click);
            // 
            // txtbillofentry
            // 
            this.txtbillofentry.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtbillofentry.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtbillofentry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbillofentry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbillofentry.Location = new System.Drawing.Point(182, 90);
            this.txtbillofentry.Name = "txtbillofentry";
            this.txtbillofentry.Size = new System.Drawing.Size(209, 22);
            this.txtbillofentry.TabIndex = 324;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 22);
            this.label1.TabIndex = 323;
            this.label1.Text = "BILL OF ENTRY :";
            // 
            // txtinvoiceno
            // 
            this.txtinvoiceno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtinvoiceno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtinvoiceno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtinvoiceno.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtinvoiceno.Location = new System.Drawing.Point(182, 50);
            this.txtinvoiceno.Name = "txtinvoiceno";
            this.txtinvoiceno.Size = new System.Drawing.Size(209, 22);
            this.txtinvoiceno.TabIndex = 322;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 22);
            this.label3.TabIndex = 321;
            this.label3.Text = "INVOICE NO :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(12, 9);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(350, 22);
            this.label12.TabIndex = 325;
            this.label12.Text = "PURCHASE LIST OF MACHINERY DETAILS :;";
            // 
            // machinerypartsdetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(1366, 586);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.pnlgrvno);
            this.Controls.Add(this.dataGridView1);
            this.Name = "machinerypartsdetails";
            this.Text = "MACHINERY DETAILS:";
            this.Load += new System.EventHandler(this.machinerypartsdetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlgrvno.ResumeLayout(false);
            this.pnlgrvno.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel pnlgrvno;
        private System.Windows.Forms.Button btngrvno;
        private System.Windows.Forms.TextBox txtbillofentry;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtinvoiceno;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblmachineunitno;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label12;
    }
}