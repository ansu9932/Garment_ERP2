namespace garment_erp2.sample
{
    partial class trimspurchaselist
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.gvtrims = new System.Windows.Forms.DataGridView();
            this.chkselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnviewdetails = new System.Windows.Forms.Button();
            this.ddlprintoption = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnprint = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnsearch = new System.Windows.Forms.Button();
            this.txttrimspurchaseno = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvtrims)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1261, 486);
            this.panel2.TabIndex = 149;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.gvtrims);
            this.groupBox1.Controls.Add(this.btnviewdetails);
            this.groupBox1.Controls.Add(this.ddlprintoption);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btnprint);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(26, 85);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1212, 398);
            this.groupBox1.TabIndex = 148;
            this.groupBox1.TabStop = false;
            // 
            // gvtrims
            // 
            this.gvtrims.AllowUserToAddRows = false;
            this.gvtrims.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvtrims.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect});
            this.gvtrims.Location = new System.Drawing.Point(22, 53);
            this.gvtrims.Name = "gvtrims";
            this.gvtrims.Size = new System.Drawing.Size(1184, 334);
            this.gvtrims.TabIndex = 239;
            // 
            // chkselect
            // 
            this.chkselect.Frozen = true;
            this.chkselect.HeaderText = "SELECT";
            this.chkselect.Name = "chkselect";
            // 
            // btnviewdetails
            // 
            this.btnviewdetails.BackColor = System.Drawing.Color.White;
            this.btnviewdetails.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnviewdetails.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnviewdetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnviewdetails.Location = new System.Drawing.Point(22, 20);
            this.btnviewdetails.Name = "btnviewdetails";
            this.btnviewdetails.Size = new System.Drawing.Size(105, 28);
            this.btnviewdetails.TabIndex = 238;
            this.btnviewdetails.Text = "&ViewDetails";
            this.btnviewdetails.UseVisualStyleBackColor = false;
            this.btnviewdetails.Click += new System.EventHandler(this.btnviewdetails_Click);
            // 
            // ddlprintoption
            // 
            this.ddlprintoption.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlprintoption.FormattingEnabled = true;
            this.ddlprintoption.Items.AddRange(new object[] {
            "ITEM REF WISE TOTALQTY ",
            "SIZE WISE TOTALQTY",
            "COLOR WISE TOTALQTY",
            "SHADE REFERENCE SIZE WISE TOTAL QTY ",
            "SHADE REFERENCE AND COLOR WISE TOTAL QTY ",
            "SPLBARCODEWITHSTYLENAME",
            "SPLWASHCARELABLE",
            "WASH CARE LABEL",
            "FARAHWASH CARE LABEL WITH SHAD",
            "FARAHWASH CARE LABEL WITH SHAD WITH BARCODE",
            "FARAHWASH CARE LABEL WITH BARCODE",
            "BARCODE WITH SIZE AND COLOR"});
            this.ddlprintoption.Location = new System.Drawing.Point(838, 20);
            this.ddlprintoption.Name = "ddlprintoption";
            this.ddlprintoption.Size = new System.Drawing.Size(266, 23);
            this.ddlprintoption.TabIndex = 237;
            this.ddlprintoption.SelectedIndexChanged += new System.EventHandler(this.ddlprintoption_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(725, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 15);
            this.label2.TabIndex = 236;
            this.label2.Text = "PRINT OPTION:";
            // 
            // btnprint
            // 
            this.btnprint.BackColor = System.Drawing.Color.White;
            this.btnprint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnprint.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnprint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnprint.Location = new System.Drawing.Point(1121, 19);
            this.btnprint.Name = "btnprint";
            this.btnprint.Size = new System.Drawing.Size(85, 28);
            this.btnprint.TabIndex = 235;
            this.btnprint.Text = "&Print";
            this.btnprint.UseVisualStyleBackColor = false;
            this.btnprint.Click += new System.EventHandler(this.btnprint_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnsearch);
            this.panel1.Controls.Add(this.txttrimspurchaseno);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(27, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1208, 64);
            this.panel1.TabIndex = 147;
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.White;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnsearch.Location = new System.Drawing.Point(304, 24);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(92, 25);
            this.btnsearch.TabIndex = 239;
            this.btnsearch.Text = "&Search";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // txttrimspurchaseno
            // 
            this.txttrimspurchaseno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txttrimspurchaseno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txttrimspurchaseno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttrimspurchaseno.Location = new System.Drawing.Point(106, 27);
            this.txttrimspurchaseno.Name = "txttrimspurchaseno";
            this.txttrimspurchaseno.Size = new System.Drawing.Size(182, 20);
            this.txttrimspurchaseno.TabIndex = 235;
            this.txttrimspurchaseno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txttrimspurchaseno_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(11, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 15);
            this.label1.TabIndex = 143;
            this.label1.Text = "LPO NO:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(953, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(224, 15);
            this.label4.TabIndex = 51;
            this.label4.Text = "SEARCH  TRIMS PURCHASE LIST";
            // 
            // trimspurchaselist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1261, 486);
            this.Controls.Add(this.panel2);
            this.Name = "trimspurchaselist";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TRIMS PURCHASE LIST ";
            this.Load += new System.EventHandler(this.trimspurchaselist_Load);
            this.panel2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvtrims)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnprint;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txttrimspurchaseno;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox ddlprintoption;
        private System.Windows.Forms.Button btnviewdetails;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.DataGridView gvtrims;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect;
    }
}