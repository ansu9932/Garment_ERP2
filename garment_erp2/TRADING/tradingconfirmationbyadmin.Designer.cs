namespace garment_erp2.TRADING
{
    partial class tradingconfirmationbyadmin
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
            this.pnladmin = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.GVITEMLIST = new System.Windows.Forms.DataGridView();
            this.lbladminid = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gvtradingform = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.pnladmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVITEMLIST)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvtradingform)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pnladmin);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.gvtradingform);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1299, 637);
            this.panel1.TabIndex = 1;
            // 
            // pnladmin
            // 
            this.pnladmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.pnladmin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnladmin.Controls.Add(this.button1);
            this.pnladmin.Controls.Add(this.button12);
            this.pnladmin.Controls.Add(this.GVITEMLIST);
            this.pnladmin.Controls.Add(this.lbladminid);
            this.pnladmin.Location = new System.Drawing.Point(15, 281);
            this.pnladmin.Name = "pnladmin";
            this.pnladmin.Size = new System.Drawing.Size(1271, 351);
            this.pnladmin.TabIndex = 429;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.Location = new System.Drawing.Point(1139, 33);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(127, 114);
            this.button1.TabIndex = 378;
            this.button1.Text = "&CLOSED";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button12
            // 
            this.button12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.button12.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button12.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button12.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button12.Location = new System.Drawing.Point(1143, 222);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(131, 120);
            this.button12.TabIndex = 377;
            this.button12.Text = "&CONFIRMED ";
            this.button12.UseVisualStyleBackColor = false;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // GVITEMLIST
            // 
            this.GVITEMLIST.AllowUserToAddRows = false;
            this.GVITEMLIST.AllowUserToDeleteRows = false;
            this.GVITEMLIST.AllowUserToOrderColumns = true;
            this.GVITEMLIST.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVITEMLIST.DefaultCellStyle = dataGridViewCellStyle1;
            this.GVITEMLIST.Location = new System.Drawing.Point(3, 33);
            this.GVITEMLIST.Name = "GVITEMLIST";
            this.GVITEMLIST.Size = new System.Drawing.Size(1130, 309);
            this.GVITEMLIST.TabIndex = 376;
            // 
            // lbladminid
            // 
            this.lbladminid.AutoSize = true;
            this.lbladminid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbladminid.Location = new System.Drawing.Point(158, 5);
            this.lbladminid.Name = "lbladminid";
            this.lbladminid.Size = new System.Drawing.Size(15, 15);
            this.lbladminid.TabIndex = 375;
            this.lbladminid.Text = "0";
            this.lbladminid.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Calibri", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(15, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(385, 35);
            this.label1.TabIndex = 428;
            this.label1.Text = "CONFIRMATION TRADING FORM ";
            // 
            // gvtradingform
            // 
            this.gvtradingform.AllowUserToAddRows = false;
            this.gvtradingform.AllowUserToDeleteRows = false;
            this.gvtradingform.AllowUserToOrderColumns = true;
            this.gvtradingform.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvtradingform.Location = new System.Drawing.Point(15, 46);
            this.gvtradingform.Name = "gvtradingform";
            this.gvtradingform.ReadOnly = true;
            this.gvtradingform.Size = new System.Drawing.Size(1271, 229);
            this.gvtradingform.TabIndex = 426;
            this.gvtradingform.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvtradingform_CellClick);
            this.gvtradingform.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvtradingform_CellContentClick);
            // 
            // tradingconfirmationbyadmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1299, 637);
            this.Controls.Add(this.panel1);
            this.Name = "tradingconfirmationbyadmin";
            this.Text = "TRADING CONFIRMATION BY ADMIN ";
            this.Load += new System.EventHandler(this.tradingconfirmationbyadmin_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnladmin.ResumeLayout(false);
            this.pnladmin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVITEMLIST)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvtradingform)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gvtradingform;
        private System.Windows.Forms.Panel pnladmin;
        private System.Windows.Forms.Label lbladminid;
        private System.Windows.Forms.DataGridView GVITEMLIST;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.Button button1;
    }
}