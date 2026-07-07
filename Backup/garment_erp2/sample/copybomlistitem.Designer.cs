namespace garment_erp2.sample
{
    partial class copybomlistitem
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gvbomlist = new System.Windows.Forms.DataGridView();
            this.btncopy = new System.Windows.Forms.Button();
            this.btnselectall = new System.Windows.Forms.Button();
            this.txtsearchbooking = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.gvorderlist = new System.Windows.Forms.DataGridView();
            this.chknewcopy = new System.Windows.Forms.CheckBox();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridViewCheckBoxColumn2 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.chkgselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.txtselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gvbomlist)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvorderlist)).BeginInit();
            this.SuspendLayout();
            // 
            // gvbomlist
            // 
            this.gvbomlist.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvbomlist.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gvbomlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvbomlist.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtselect});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvbomlist.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvbomlist.Location = new System.Drawing.Point(21, 255);
            this.gvbomlist.Name = "gvbomlist";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvbomlist.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gvbomlist.Size = new System.Drawing.Size(1201, 371);
            this.gvbomlist.TabIndex = 1;
            this.gvbomlist.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gvbomlist_KeyDown);
            // 
            // btncopy
            // 
            this.btncopy.BackColor = System.Drawing.Color.Teal;
            this.btncopy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btncopy.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncopy.ForeColor = System.Drawing.Color.White;
            this.btncopy.Location = new System.Drawing.Point(132, 222);
            this.btncopy.Name = "btncopy";
            this.btncopy.Size = new System.Drawing.Size(75, 25);
            this.btncopy.TabIndex = 251;
            this.btncopy.Text = "&Copy\r\n";
            this.btncopy.UseVisualStyleBackColor = false;
            this.btncopy.Click += new System.EventHandler(this.btncopy_Click);
            // 
            // btnselectall
            // 
            this.btnselectall.BackColor = System.Drawing.Color.Teal;
            this.btnselectall.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnselectall.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnselectall.ForeColor = System.Drawing.Color.White;
            this.btnselectall.Location = new System.Drawing.Point(21, 222);
            this.btnselectall.Name = "btnselectall";
            this.btnselectall.Size = new System.Drawing.Size(96, 27);
            this.btnselectall.TabIndex = 252;
            this.btnselectall.Text = "&Select All";
            this.btnselectall.UseVisualStyleBackColor = false;
            this.btnselectall.Click += new System.EventHandler(this.btnselectall_Click);
            // 
            // txtsearchbooking
            // 
            this.txtsearchbooking.FormattingEnabled = true;
            this.txtsearchbooking.Location = new System.Drawing.Point(387, 228);
            this.txtsearchbooking.Name = "txtsearchbooking";
            this.txtsearchbooking.Size = new System.Drawing.Size(319, 21);
            this.txtsearchbooking.TabIndex = 253;
            this.txtsearchbooking.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsearchbooking_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(303, 229);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 15);
            this.label1.TabIndex = 254;
            this.label1.Text = "BOOK NO:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(23, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 15);
            this.label2.TabIndex = 256;
            this.label2.Text = "BOOK NO:";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(107, 5);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(319, 21);
            this.comboBox1.TabIndex = 255;
            this.comboBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.comboBox1_KeyDown);
            // 
            // gvorderlist
            // 
            this.gvorderlist.AllowUserToAddRows = false;
            this.gvorderlist.AllowUserToOrderColumns = true;
            this.gvorderlist.AllowUserToResizeColumns = false;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.ActiveBorder;
            this.gvorderlist.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvorderlist.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.gvorderlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvorderlist.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkgselect});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvorderlist.DefaultCellStyle = dataGridViewCellStyle6;
            this.gvorderlist.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.gvorderlist.Location = new System.Drawing.Point(21, 32);
            this.gvorderlist.Name = "gvorderlist";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvorderlist.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.gvorderlist.Size = new System.Drawing.Size(1201, 177);
            this.gvorderlist.TabIndex = 311;
            this.gvorderlist.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvorderlist_CurrentCellDirtyStateChanged);
            this.gvorderlist.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvorderlist_CellContentClick);
            // 
            // chknewcopy
            // 
            this.chknewcopy.AutoSize = true;
            this.chknewcopy.Location = new System.Drawing.Point(1118, 230);
            this.chknewcopy.Name = "chknewcopy";
            this.chknewcopy.Size = new System.Drawing.Size(104, 17);
            this.chknewcopy.TabIndex = 312;
            this.chknewcopy.Text = "NEWFORMATE";
            this.chknewcopy.UseVisualStyleBackColor = true;
            this.chknewcopy.CheckedChanged += new System.EventHandler(this.chknewcopy_CheckedChanged);
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "SELECT";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // dataGridViewCheckBoxColumn2
            // 
            this.dataGridViewCheckBoxColumn2.Frozen = true;
            this.dataGridViewCheckBoxColumn2.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn2.Name = "dataGridViewCheckBoxColumn2";
            // 
            // chkgselect
            // 
            this.chkgselect.Frozen = true;
            this.chkgselect.HeaderText = "Select";
            this.chkgselect.Name = "chkgselect";
            // 
            // txtselect
            // 
            this.txtselect.Frozen = true;
            this.txtselect.HeaderText = "SELECT";
            this.txtselect.Name = "txtselect";
            // 
            // copybomlistitem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1246, 636);
            this.Controls.Add(this.chknewcopy);
            this.Controls.Add(this.gvorderlist);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtsearchbooking);
            this.Controls.Add(this.btnselectall);
            this.Controls.Add(this.btncopy);
            this.Controls.Add(this.gvbomlist);
            this.Name = "copybomlistitem";
            this.Text = "copybomlistitem";
            this.Load += new System.EventHandler(this.copybomlistitem_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvbomlist)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvorderlist)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gvbomlist;
        private System.Windows.Forms.Button btncopy;
        private System.Windows.Forms.Button btnselectall;
        private System.Windows.Forms.ComboBox txtsearchbooking;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridView gvorderlist;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkgselect;
        private System.Windows.Forms.DataGridViewCheckBoxColumn txtselect;
        private System.Windows.Forms.CheckBox chknewcopy;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2;
    }
}