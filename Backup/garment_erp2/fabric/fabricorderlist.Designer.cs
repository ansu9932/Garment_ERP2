namespace garment_erp2.fabric
{
    partial class fabricorderlist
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
            this.ddlmerchname = new System.Windows.Forms.ComboBox();
            this.chkmerchandiser = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btncancel = new System.Windows.Forms.Button();
            this.btnsearch = new System.Windows.Forms.Button();
            this.gvorderlist = new System.Windows.Forms.DataGridView();
            this.chkgrid1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnVoucher = new System.Windows.Forms.Button();
            this.btnClear1 = new System.Windows.Forms.Button();
            this.btnprint = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvorderlist)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.ddlmerchname);
            this.panel1.Controls.Add(this.chkmerchandiser);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.btncancel);
            this.panel1.Controls.Add(this.btnsearch);
            this.panel1.Location = new System.Drawing.Point(40, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(885, 52);
            this.panel1.TabIndex = 76;
            // 
            // ddlmerchname
            // 
            this.ddlmerchname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlmerchname.FormattingEnabled = true;
            this.ddlmerchname.Location = new System.Drawing.Point(196, 18);
            this.ddlmerchname.Name = "ddlmerchname";
            this.ddlmerchname.Size = new System.Drawing.Size(207, 21);
            this.ddlmerchname.TabIndex = 210;
            this.ddlmerchname.SelectedIndexChanged += new System.EventHandler(this.ddlmerchname_SelectedIndexChanged);
            this.ddlmerchname.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ddlmerchname_KeyPress);
            this.ddlmerchname.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ddlmerchname_KeyDown);
            // 
            // chkmerchandiser
            // 
            this.chkmerchandiser.AutoSize = true;
            this.chkmerchandiser.Location = new System.Drawing.Point(29, 20);
            this.chkmerchandiser.Name = "chkmerchandiser";
            this.chkmerchandiser.Size = new System.Drawing.Size(15, 14);
            this.chkmerchandiser.TabIndex = 85;
            this.chkmerchandiser.UseVisualStyleBackColor = true;
            this.chkmerchandiser.CheckedChanged += new System.EventHandler(this.chkmerchandiser_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(53, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(137, 15);
            this.label6.TabIndex = 87;
            this.label6.Text = "Merchandiser Name";
            // 
            // btncancel
            // 
            this.btncancel.BackColor = System.Drawing.Color.White;
            this.btncancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btncancel.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btncancel.Location = new System.Drawing.Point(511, 15);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(70, 25);
            this.btncancel.TabIndex = 6;
            this.btncancel.Text = "&Clear";
            this.btncancel.UseVisualStyleBackColor = false;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.White;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnsearch.Location = new System.Drawing.Point(425, 15);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(70, 25);
            this.btnsearch.TabIndex = 5;
            this.btnsearch.Text = "&Search";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // gvorderlist
            // 
            this.gvorderlist.AllowUserToAddRows = false;
            this.gvorderlist.AllowUserToOrderColumns = true;
            this.gvorderlist.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.gvorderlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvorderlist.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkgrid1});
            this.gvorderlist.Location = new System.Drawing.Point(36, 131);
            this.gvorderlist.Name = "gvorderlist";
            this.gvorderlist.Size = new System.Drawing.Size(889, 389);
            this.gvorderlist.TabIndex = 77;
            this.gvorderlist.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvorderlist_RowPostPaint);
            this.gvorderlist.SelectionChanged += new System.EventHandler(this.gvorderlist_SelectionChanged);
            // 
            // chkgrid1
            // 
            this.chkgrid1.HeaderText = "Select";
            this.chkgrid1.Name = "chkgrid1";
            this.chkgrid1.Width = 50;
            // 
            // btnVoucher
            // 
            this.btnVoucher.BackColor = System.Drawing.Color.White;
            this.btnVoucher.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnVoucher.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVoucher.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnVoucher.Location = new System.Drawing.Point(36, 100);
            this.btnVoucher.Name = "btnVoucher";
            this.btnVoucher.Size = new System.Drawing.Size(194, 25);
            this.btnVoucher.TabIndex = 80;
            this.btnVoucher.Text = "Purchase &Voucher Details";
            this.btnVoucher.UseVisualStyleBackColor = false;
            this.btnVoucher.Click += new System.EventHandler(this.btnVoucher_Click);
            // 
            // btnClear1
            // 
            this.btnClear1.BackColor = System.Drawing.Color.White;
            this.btnClear1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClear1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnClear1.Location = new System.Drawing.Point(255, 100);
            this.btnClear1.Name = "btnClear1";
            this.btnClear1.Size = new System.Drawing.Size(70, 25);
            this.btnClear1.TabIndex = 81;
            this.btnClear1.Text = "Clear";
            this.btnClear1.UseVisualStyleBackColor = false;
            this.btnClear1.Click += new System.EventHandler(this.btnClear1_Click);
            // 
            // btnprint
            // 
            this.btnprint.BackColor = System.Drawing.Color.White;
            this.btnprint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnprint.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnprint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnprint.Location = new System.Drawing.Point(854, 100);
            this.btnprint.Name = "btnprint";
            this.btnprint.Size = new System.Drawing.Size(70, 27);
            this.btnprint.TabIndex = 82;
            this.btnprint.Text = "&Print";
            this.btnprint.UseVisualStyleBackColor = false;
            this.btnprint.Click += new System.EventHandler(this.btnprint_Click);
            // 
            // fabricorderlist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(949, 532);
            this.Controls.Add(this.btnprint);
            this.Controls.Add(this.btnClear1);
            this.Controls.Add(this.btnVoucher);
            this.Controls.Add(this.gvorderlist);
            this.Controls.Add(this.panel1);
            this.Name = "fabricorderlist";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FABRIC ORDER LIST ";
            this.Load += new System.EventHandler(this.fabricorderlist_Load);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.fabricorderlist_KeyUp);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.fabricorderlist_KeyDown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvorderlist)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox chkmerchandiser;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.DataGridView gvorderlist;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkgrid1;
        private System.Windows.Forms.ComboBox ddlmerchname;
        private System.Windows.Forms.Button btnVoucher;
        private System.Windows.Forms.Button btnClear1;
        private System.Windows.Forms.Button btnprint;
    }
}