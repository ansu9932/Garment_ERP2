namespace garment_erp2.EMT_DEPT
{
    partial class EMTSTOREGECHARG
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.LBLCLOSINGDT = new System.Windows.Forms.Label();
            this.okButton = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.gvsummary = new System.Windows.Forms.DataGridView();
            this.GVSTOREGEVALUE = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GVSTOREGEVALUE)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Info;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.LBLCLOSINGDT);
            this.panel1.Controls.Add(this.okButton);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.GVSTOREGEVALUE);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1339, 680);
            this.panel1.TabIndex = 2;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // LBLCLOSINGDT
            // 
            this.LBLCLOSINGDT.AutoSize = true;
            this.LBLCLOSINGDT.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLCLOSINGDT.ForeColor = System.Drawing.Color.DarkBlue;
            this.LBLCLOSINGDT.Location = new System.Drawing.Point(11, 80);
            this.LBLCLOSINGDT.Name = "LBLCLOSINGDT";
            this.LBLCLOSINGDT.Size = new System.Drawing.Size(14, 13);
            this.LBLCLOSINGDT.TabIndex = 106;
            this.LBLCLOSINGDT.Text = "0";
            // 
            // okButton
            // 
            this.okButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.okButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.okButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.okButton.ForeColor = System.Drawing.Color.Firebrick;
            this.okButton.Location = new System.Drawing.Point(919, 9);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(415, 57);
            this.okButton.TabIndex = 105;
            this.okButton.Text = "MAIN MENU";
            this.okButton.UseVisualStyleBackColor = false;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.gvsummary);
            this.panel3.Location = new System.Drawing.Point(919, 96);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(415, 488);
            this.panel3.TabIndex = 103;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(4, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 100;
            this.label3.Text = "SUMMARY:";
            // 
            // gvsummary
            // 
            this.gvsummary.AllowUserToAddRows = false;
            this.gvsummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvsummary.DefaultCellStyle = dataGridViewCellStyle4;
            this.gvsummary.Location = new System.Drawing.Point(7, 19);
            this.gvsummary.Name = "gvsummary";
            this.gvsummary.Size = new System.Drawing.Size(399, 419);
            this.gvsummary.TabIndex = 0;
            this.gvsummary.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvsummary_CellClick);
            this.gvsummary.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvsummary_CellContentClick);
            this.gvsummary.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvsummary_RowPostPaint);
            this.gvsummary.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.gvsummary_RowPrePaint);
            // 
            // GVSTOREGEVALUE
            // 
            this.GVSTOREGEVALUE.AllowUserToAddRows = false;
            this.GVSTOREGEVALUE.AllowUserToDeleteRows = false;
            this.GVSTOREGEVALUE.AllowUserToOrderColumns = true;
            this.GVSTOREGEVALUE.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GVSTOREGEVALUE.DefaultCellStyle = dataGridViewCellStyle3;
            this.GVSTOREGEVALUE.Location = new System.Drawing.Point(11, 96);
            this.GVSTOREGEVALUE.Name = "GVSTOREGEVALUE";
            this.GVSTOREGEVALUE.ReadOnly = true;
            this.GVSTOREGEVALUE.Size = new System.Drawing.Size(902, 572);
            this.GVSTOREGEVALUE.TabIndex = 104;
            this.GVSTOREGEVALUE.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVSTOREGEVALUE_CellClick);
            this.GVSTOREGEVALUE.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVSTOREGEVALUE_RowPostPaint);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Blue;
            this.button1.Location = new System.Drawing.Point(11, 9);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(902, 57);
            this.button1.TabIndex = 111;
            this.button1.Text = "&Print";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // EMTSTOREGECHARG
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1339, 680);
            this.Controls.Add(this.panel1);
            this.Name = "EMTSTOREGECHARG";
            this.Text = "EMTSTOREGECHARG";
            this.Load += new System.EventHandler(this.EMTSTOREGECHARG_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GVSTOREGEVALUE)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView gvsummary;
        private System.Windows.Forms.DataGridView GVSTOREGEVALUE;
        private System.Windows.Forms.Label LBLCLOSINGDT;
        private System.Windows.Forms.Button button1;
    }
}