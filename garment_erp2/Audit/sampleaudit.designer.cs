namespace garment_erp2.Audit
{
    partial class sampleaudit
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.txtsampleid = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rbtreject = new System.Windows.Forms.RadioButton();
            this.rbtapproved = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.txtauditcomment = new System.Windows.Forms.TextBox();
            this.btnupdateaudit = new System.Windows.Forms.Button();
            this.gvauditmaster = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtetno = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvauditmaster)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MistyRose;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtsampleid);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtauditcomment);
            this.panel1.Controls.Add(this.btnupdateaudit);
            this.panel1.Controls.Add(this.gvauditmaster);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtetno);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1252, 586);
            this.panel1.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(399, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 13);
            this.label4.TabIndex = 44;
            this.label4.Text = "Sample ID:";
            // 
            // txtsampleid
            // 
            this.txtsampleid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsampleid.Location = new System.Drawing.Point(518, 11);
            this.txtsampleid.Name = "txtsampleid";
            this.txtsampleid.Size = new System.Drawing.Size(192, 20);
            this.txtsampleid.TabIndex = 43;
            this.txtsampleid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsampleid_KeyDown);
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Location = new System.Drawing.Point(3, 48);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1244, 2);
            this.panel3.TabIndex = 42;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(11, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 13);
            this.label3.TabIndex = 41;
            this.label3.Text = "STATUS:";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.rbtreject);
            this.panel2.Controls.Add(this.rbtapproved);
            this.panel2.Location = new System.Drawing.Point(150, 154);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(221, 44);
            this.panel2.TabIndex = 40;
            // 
            // rbtreject
            // 
            this.rbtreject.AutoSize = true;
            this.rbtreject.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtreject.Location = new System.Drawing.Point(118, 9);
            this.rbtreject.Name = "rbtreject";
            this.rbtreject.Size = new System.Drawing.Size(72, 17);
            this.rbtreject.TabIndex = 1;
            this.rbtreject.Text = "REJECT";
            this.rbtreject.UseVisualStyleBackColor = true;
            // 
            // rbtapproved
            // 
            this.rbtapproved.AutoSize = true;
            this.rbtapproved.Checked = true;
            this.rbtapproved.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtapproved.Location = new System.Drawing.Point(3, 9);
            this.rbtapproved.Name = "rbtapproved";
            this.rbtapproved.Size = new System.Drawing.Size(92, 17);
            this.rbtapproved.TabIndex = 0;
            this.rbtapproved.TabStop = true;
            this.rbtapproved.Text = "APPROVED";
            this.rbtapproved.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(11, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(122, 13);
            this.label2.TabIndex = 39;
            this.label2.Text = "SAMPLE COMMENT";
            // 
            // txtauditcomment
            // 
            this.txtauditcomment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtauditcomment.Location = new System.Drawing.Point(150, 62);
            this.txtauditcomment.Multiline = true;
            this.txtauditcomment.Name = "txtauditcomment";
            this.txtauditcomment.Size = new System.Drawing.Size(1089, 77);
            this.txtauditcomment.TabIndex = 38;
            // 
            // btnupdateaudit
            // 
            this.btnupdateaudit.BackColor = System.Drawing.Color.Tan;
            this.btnupdateaudit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnupdateaudit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdateaudit.ForeColor = System.Drawing.Color.Firebrick;
            this.btnupdateaudit.Location = new System.Drawing.Point(518, 153);
            this.btnupdateaudit.Name = "btnupdateaudit";
            this.btnupdateaudit.Size = new System.Drawing.Size(192, 41);
            this.btnupdateaudit.TabIndex = 37;
            this.btnupdateaudit.Text = "&Submit Audit";
            this.btnupdateaudit.UseVisualStyleBackColor = false;
            this.btnupdateaudit.Click += new System.EventHandler(this.btnupdateaudit_Click);
            // 
            // gvauditmaster
            // 
            this.gvauditmaster.AllowUserToAddRows = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvauditmaster.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.gvauditmaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvauditmaster.DefaultCellStyle = dataGridViewCellStyle5;
            this.gvauditmaster.Location = new System.Drawing.Point(150, 251);
            this.gvauditmaster.Name = "gvauditmaster";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvauditmaster.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.gvauditmaster.Size = new System.Drawing.Size(1087, 322);
            this.gvauditmaster.TabIndex = 36;
            this.gvauditmaster.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvauditmaster_RowPostPaint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(11, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 35;
            this.label1.Text = "ET NO :";
            // 
            // txtetno
            // 
            this.txtetno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtetno.Location = new System.Drawing.Point(150, 11);
            this.txtetno.Name = "txtetno";
            this.txtetno.Size = new System.Drawing.Size(192, 20);
            this.txtetno.TabIndex = 34;
            this.txtetno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtetno_KeyDown);
            // 
            // sampleaudit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1252, 586);
            this.Controls.Add(this.panel1);
            this.Name = "sampleaudit";
            this.Text = "SAMPLE AUDIT ";
            this.Load += new System.EventHandler(this.sampleaudit_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvauditmaster)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnupdateaudit;
        private System.Windows.Forms.DataGridView gvauditmaster;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtetno;
        private System.Windows.Forms.TextBox txtauditcomment;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton rbtapproved;
        private System.Windows.Forms.RadioButton rbtreject;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtsampleid;
    }
}