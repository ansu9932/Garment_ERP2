namespace garment_erp2.fabricstore
{
    partial class ROLLBACKFROMPRODUCTIONLINE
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
            this.pnlrollback = new System.Windows.Forms.Panel();
            this.LBLLOGGEDBY = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnsaveandclosed = new System.Windows.Forms.Button();
            this.gvitemwisesummary = new System.Windows.Forms.DataGridView();
            this.btnrollbackqty = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.button6 = new System.Windows.Forms.Button();
            this.gvrollbackstock = new System.Windows.Forms.DataGridView();
            this.dataGridViewCheckBoxColumn4 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.CHKACTUALQTY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label10 = new System.Windows.Forms.Label();
            this.txtrollbackfromcuttingsection = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.pnlrollback.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvitemwisesummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvrollbackstock)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pnlrollback);
            this.panel1.Controls.Add(this.btnrollbackqty);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.button6);
            this.panel1.Controls.Add(this.gvrollbackstock);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.txtrollbackfromcuttingsection);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 598);
            this.panel1.TabIndex = 3;
            // 
            // pnlrollback
            // 
            this.pnlrollback.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.pnlrollback.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.pnlrollback.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlrollback.Controls.Add(this.LBLLOGGEDBY);
            this.pnlrollback.Controls.Add(this.label2);
            this.pnlrollback.Controls.Add(this.btnsaveandclosed);
            this.pnlrollback.Controls.Add(this.gvitemwisesummary);
            this.pnlrollback.Location = new System.Drawing.Point(164, 130);
            this.pnlrollback.Name = "pnlrollback";
            this.pnlrollback.Size = new System.Drawing.Size(1138, 366);
            this.pnlrollback.TabIndex = 291;
            this.pnlrollback.UseWaitCursor = true;
            this.pnlrollback.Visible = false;
            // 
            // LBLLOGGEDBY
            // 
            this.LBLLOGGEDBY.AutoEllipsis = true;
            this.LBLLOGGEDBY.AutoSize = true;
            this.LBLLOGGEDBY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.LBLLOGGEDBY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLLOGGEDBY.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLLOGGEDBY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.LBLLOGGEDBY.Location = new System.Drawing.Point(762, 11);
            this.LBLLOGGEDBY.Name = "LBLLOGGEDBY";
            this.LBLLOGGEDBY.Size = new System.Drawing.Size(17, 19);
            this.LBLLOGGEDBY.TabIndex = 293;
            this.LBLLOGGEDBY.Text = "0";
            this.LBLLOGGEDBY.UseWaitCursor = true;
            // 
            // label2
            // 
            this.label2.AutoEllipsis = true;
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(18, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(166, 18);
            this.label2.TabIndex = 292;
            this.label2.Text = "ITEM WISE  SUMMARY ::";
            this.label2.UseWaitCursor = true;
            // 
            // btnsaveandclosed
            // 
            this.btnsaveandclosed.BackColor = System.Drawing.Color.OliveDrab;
            this.btnsaveandclosed.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsaveandclosed.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnsaveandclosed.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsaveandclosed.ForeColor = System.Drawing.Color.White;
            this.btnsaveandclosed.Location = new System.Drawing.Point(762, 305);
            this.btnsaveandclosed.Name = "btnsaveandclosed";
            this.btnsaveandclosed.Size = new System.Drawing.Size(357, 52);
            this.btnsaveandclosed.TabIndex = 292;
            this.btnsaveandclosed.Text = "&SAVE AND CLOSED";
            this.btnsaveandclosed.UseVisualStyleBackColor = false;
            this.btnsaveandclosed.UseWaitCursor = true;
            this.btnsaveandclosed.Click += new System.EventHandler(this.btnsaveandclosed_Click);
            // 
            // gvitemwisesummary
            // 
            this.gvitemwisesummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvitemwisesummary.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvitemwisesummary.Location = new System.Drawing.Point(18, 43);
            this.gvitemwisesummary.Name = "gvitemwisesummary";
            this.gvitemwisesummary.Size = new System.Drawing.Size(1101, 256);
            this.gvitemwisesummary.TabIndex = 290;
            this.gvitemwisesummary.UseWaitCursor = true;
            // 
            // btnrollbackqty
            // 
            this.btnrollbackqty.BackColor = System.Drawing.Color.OliveDrab;
            this.btnrollbackqty.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnrollbackqty.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnrollbackqty.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnrollbackqty.ForeColor = System.Drawing.Color.White;
            this.btnrollbackqty.Location = new System.Drawing.Point(927, 513);
            this.btnrollbackqty.Name = "btnrollbackqty";
            this.btnrollbackqty.Size = new System.Drawing.Size(422, 75);
            this.btnrollbackqty.TabIndex = 285;
            this.btnrollbackqty.Text = "&Ready To  ROLL Back From Cutting Dept";
            this.btnrollbackqty.Click += new System.EventHandler(this.btnrollbackqty_Click);
            // 
            // label1
            // 
            this.label1.AutoEllipsis = true;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(596, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(605, 41);
            this.label1.TabIndex = 289;
            this.label1.Text = "ROLL BACK FROM CUTTING DEPT :: ";
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.White;
            this.button6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button6.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button6.Location = new System.Drawing.Point(22, 30);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(86, 43);
            this.button6.TabIndex = 286;
            this.button6.Text = "&Select ALL";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // gvrollbackstock
            // 
            this.gvrollbackstock.AllowUserToAddRows = false;
            this.gvrollbackstock.AllowUserToOrderColumns = true;
            this.gvrollbackstock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvrollbackstock.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn4,
            this.CHKACTUALQTY});
            this.gvrollbackstock.Location = new System.Drawing.Point(22, 83);
            this.gvrollbackstock.Name = "gvrollbackstock";
            this.gvrollbackstock.Size = new System.Drawing.Size(1327, 420);
            this.gvrollbackstock.TabIndex = 282;
            // 
            // dataGridViewCheckBoxColumn4
            // 
            this.dataGridViewCheckBoxColumn4.Frozen = true;
            this.dataGridViewCheckBoxColumn4.HeaderText = "SELECT";
            this.dataGridViewCheckBoxColumn4.Name = "dataGridViewCheckBoxColumn4";
            // 
            // CHKACTUALQTY
            // 
            this.CHKACTUALQTY.Frozen = true;
            this.CHKACTUALQTY.HeaderText = "ACTUALQTY";
            this.CHKACTUALQTY.Name = "CHKACTUALQTY";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(114, 31);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(244, 39);
            this.label10.TabIndex = 284;
            this.label10.Text = "BARCODE ....";
            // 
            // txtrollbackfromcuttingsection
            // 
            this.txtrollbackfromcuttingsection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtrollbackfromcuttingsection.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtrollbackfromcuttingsection.Location = new System.Drawing.Point(364, 28);
            this.txtrollbackfromcuttingsection.Name = "txtrollbackfromcuttingsection";
            this.txtrollbackfromcuttingsection.Size = new System.Drawing.Size(209, 45);
            this.txtrollbackfromcuttingsection.TabIndex = 283;
            this.txtrollbackfromcuttingsection.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtrollbackfromcuttingsection_KeyDown);
            // 
            // ROLLBACKFROMPRODUCTIONLINE
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 598);
            this.Controls.Add(this.panel1);
            this.Name = "ROLLBACKFROMPRODUCTIONLINE";
            this.Text = "ROLLBACKFROMPRODUCTIONLINE";
            this.Load += new System.EventHandler(this.ROLLBACKFROMPRODUCTIONLINE_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlrollback.ResumeLayout(false);
            this.pnlrollback.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvitemwisesummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvrollbackstock)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button btnrollbackqty;
        private System.Windows.Forms.DataGridView gvrollbackstock;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn CHKACTUALQTY;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtrollbackfromcuttingsection;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gvitemwisesummary;
        private System.Windows.Forms.Panel pnlrollback;
        private System.Windows.Forms.Button btnsaveandclosed;
        private System.Windows.Forms.Label LBLLOGGEDBY;
        private System.Windows.Forms.Label label2;
    }
}