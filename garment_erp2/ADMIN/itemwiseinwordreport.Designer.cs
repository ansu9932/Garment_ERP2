namespace garment_erp2.ADMIN
{
    partial class itemwiseinwordreport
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.gvpklist = new System.Windows.Forms.DataGridView();
            this.label26 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dptto = new System.Windows.Forms.DateTimePicker();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpklist)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.gvpklist);
            this.panel1.Controls.Add(this.label26);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.dptto);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1235, 609);
            this.panel1.TabIndex = 237;
            // 
            // gvpklist
            // 
            this.gvpklist.AllowUserToAddRows = false;
            this.gvpklist.AllowUserToOrderColumns = true;
            this.gvpklist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvpklist.Location = new System.Drawing.Point(36, 72);
            this.gvpklist.Name = "gvpklist";
            this.gvpklist.Size = new System.Drawing.Size(1159, 524);
            this.gvpklist.TabIndex = 253;
            this.gvpklist.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvpklist_RowPostPaint);
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.ForeColor = System.Drawing.Color.Blue;
            this.label26.Location = new System.Drawing.Point(33, 8);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(170, 15);
            this.label26.TabIndex = 50;
            this.label26.Text = "FABRIC ISSUED REPORT";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(58, 40);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 15);
            this.label4.TabIndex = 143;
            this.label4.Text = "Date :";
            // 
            // dptto
            // 
            this.dptto.Location = new System.Drawing.Point(109, 40);
            this.dptto.Name = "dptto";
            this.dptto.Size = new System.Drawing.Size(342, 20);
            this.dptto.TabIndex = 144;
            this.dptto.CloseUp += new System.EventHandler(this.dptto_CloseUp);
            this.dptto.ValueChanged += new System.EventHandler(this.dptto_ValueChanged);
            // 
            // itemwiseinwordreport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1235, 609);
            this.Controls.Add(this.panel1);
            this.Name = "itemwiseinwordreport";
            this.Text = "FABRIC ISSUED REPORT";
            this.Load += new System.EventHandler(this.itemwiseinwordreport_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpklist)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dptto;
        private System.Windows.Forms.DataGridView gvpklist;
    }
}