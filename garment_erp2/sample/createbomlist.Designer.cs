namespace garment_erp2.sample
{
    partial class createbomlist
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
            this.gvorderlist = new System.Windows.Forms.DataGridView();
            this.chkgselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btncopy = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gvorderlist)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // gvorderlist
            // 
            this.gvorderlist.AllowUserToAddRows = false;
            this.gvorderlist.AllowUserToOrderColumns = true;
            this.gvorderlist.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ActiveBorder;
            this.gvorderlist.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.gvorderlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvorderlist.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkgselect});
            this.gvorderlist.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.gvorderlist.Location = new System.Drawing.Point(12, 40);
            this.gvorderlist.Name = "gvorderlist";
            this.gvorderlist.Size = new System.Drawing.Size(1231, 112);
            this.gvorderlist.TabIndex = 314;
            // 
            // chkgselect
            // 
            this.chkgselect.Frozen = true;
            this.chkgselect.HeaderText = "Select";
            this.chkgselect.Name = "chkgselect";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(14, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 15);
            this.label2.TabIndex = 313;
            this.label2.Text = "BOOK NO:";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(98, 13);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(319, 21);
            this.comboBox1.TabIndex = 312;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AllowUserToResizeColumns = false;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.ActiveBorder;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.dataGridView1.Location = new System.Drawing.Point(12, 192);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1231, 286);
            this.dataGridView1.TabIndex = 315;
            // 
            // btncopy
            // 
            this.btncopy.BackColor = System.Drawing.Color.Teal;
            this.btncopy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btncopy.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncopy.ForeColor = System.Drawing.Color.White;
            this.btncopy.Location = new System.Drawing.Point(1168, 155);
            this.btncopy.Name = "btncopy";
            this.btncopy.Size = new System.Drawing.Size(75, 25);
            this.btncopy.TabIndex = 316;
            this.btncopy.Text = "&Add";
            this.btncopy.UseVisualStyleBackColor = false;
            // 
            // createbomlist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1255, 482);
            this.Controls.Add(this.btncopy);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.gvorderlist);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBox1);
            this.Name = "createbomlist";
            this.Text = "createbomlist";
            this.Load += new System.EventHandler(this.createbomlist_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvorderlist)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gvorderlist;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkgselect;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btncopy;
    }
}