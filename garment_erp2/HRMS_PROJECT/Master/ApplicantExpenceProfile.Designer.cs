namespace garment_erp2.HRMS_PROJECT.Master
{
    partial class ApplicantExpenceProfile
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
            this.tbcity = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.gvApplicantMainCtg = new System.Windows.Forms.DataGridView();
            this.btnAddMainCtg = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtApplicantMainCategoryList = new System.Windows.Forms.TextBox();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.ddlMainCategoryList = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.gvAppExpCtgNameList = new System.Windows.Forms.DataGridView();
            this.btnAddCtg = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.txtApplicantCtgname = new System.Windows.Forms.TextBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.ddlCurrencyname = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gvAppExpProfile = new System.Windows.Forms.DataGridView();
            this.btnAddExpences = new System.Windows.Forms.Button();
            this.label16 = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.ddlApplicantExpCtg = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rtbcash = new System.Windows.Forms.RadioButton();
            this.rbtCheque = new System.Windows.Forms.RadioButton();
            this.tbcity.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvApplicantMainCtg)).BeginInit();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAppExpCtgNameList)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAppExpProfile)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbcity
            // 
            this.tbcity.Controls.Add(this.tabPage2);
            this.tbcity.Controls.Add(this.tabPage1);
            this.tbcity.Controls.Add(this.tabPage3);
            this.tbcity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbcity.Location = new System.Drawing.Point(1, -1);
            this.tbcity.Name = "tbcity";
            this.tbcity.SelectedIndex = 0;
            this.tbcity.Size = new System.Drawing.Size(1201, 553);
            this.tbcity.TabIndex = 411;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage2.Controls.Add(this.gvApplicantMainCtg);
            this.tabPage2.Controls.Add(this.btnAddMainCtg);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.txtApplicantMainCategoryList);
            this.tabPage2.Location = new System.Drawing.Point(4, 24);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1193, 525);
            this.tabPage2.TabIndex = 3;
            this.tabPage2.Text = "Applicant Expence Main Category List";
            // 
            // gvApplicantMainCtg
            // 
            this.gvApplicantMainCtg.AllowUserToAddRows = false;
            this.gvApplicantMainCtg.AllowUserToDeleteRows = false;
            this.gvApplicantMainCtg.BackgroundColor = System.Drawing.Color.Linen;
            this.gvApplicantMainCtg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvApplicantMainCtg.Location = new System.Drawing.Point(70, 90);
            this.gvApplicantMainCtg.Name = "gvApplicantMainCtg";
            this.gvApplicantMainCtg.ReadOnly = true;
            this.gvApplicantMainCtg.Size = new System.Drawing.Size(1052, 418);
            this.gvApplicantMainCtg.TabIndex = 388;
            this.gvApplicantMainCtg.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvApplicantMainCtg_RowPostPaint);
            // 
            // btnAddMainCtg
            // 
            this.btnAddMainCtg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAddMainCtg.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAddMainCtg.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddMainCtg.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddMainCtg.ForeColor = System.Drawing.Color.Black;
            this.btnAddMainCtg.Location = new System.Drawing.Point(899, 17);
            this.btnAddMainCtg.Name = "btnAddMainCtg";
            this.btnAddMainCtg.Size = new System.Drawing.Size(223, 29);
            this.btnAddMainCtg.TabIndex = 387;
            this.btnAddMainCtg.Text = "&Save ";
            this.btnAddMainCtg.UseVisualStyleBackColor = false;
            this.btnAddMainCtg.Click += new System.EventHandler(this.btnAddMainCtg_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(70, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(281, 17);
            this.label3.TabIndex = 389;
            this.label3.Text = "Applicant Expence Main Category Name :: ";
            // 
            // txtApplicantMainCategoryList
            // 
            this.txtApplicantMainCategoryList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtApplicantMainCategoryList.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtApplicantMainCategoryList.Location = new System.Drawing.Point(355, 17);
            this.txtApplicantMainCategoryList.Multiline = true;
            this.txtApplicantMainCategoryList.Name = "txtApplicantMainCategoryList";
            this.txtApplicantMainCategoryList.Size = new System.Drawing.Size(528, 29);
            this.txtApplicantMainCategoryList.TabIndex = 386;
            this.txtApplicantMainCategoryList.TextChanged += new System.EventHandler(this.txtApplicantMainCategoryList_TextChanged);
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.ddlMainCategoryList);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.gvAppExpCtgNameList);
            this.tabPage1.Controls.Add(this.btnAddCtg);
            this.tabPage1.Controls.Add(this.label12);
            this.tabPage1.Controls.Add(this.txtApplicantCtgname);
            this.tabPage1.Location = new System.Drawing.Point(4, 24);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1193, 525);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Applicant Exp Catgname";
            // 
            // ddlMainCategoryList
            // 
            this.ddlMainCategoryList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlMainCategoryList.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlMainCategoryList.FormattingEnabled = true;
            this.ddlMainCategoryList.Location = new System.Drawing.Point(312, 25);
            this.ddlMainCategoryList.Name = "ddlMainCategoryList";
            this.ddlMainCategoryList.Size = new System.Drawing.Size(528, 24);
            this.ddlMainCategoryList.TabIndex = 387;
            this.ddlMainCategoryList.SelectedIndexChanged += new System.EventHandler(this.ddlMainCategoryList_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(35, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(245, 17);
            this.label4.TabIndex = 386;
            this.label4.Text = "Applicant Expence Category Name :: ";
            // 
            // gvAppExpCtgNameList
            // 
            this.gvAppExpCtgNameList.AllowUserToAddRows = false;
            this.gvAppExpCtgNameList.AllowUserToDeleteRows = false;
            this.gvAppExpCtgNameList.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.gvAppExpCtgNameList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvAppExpCtgNameList.Location = new System.Drawing.Point(35, 126);
            this.gvAppExpCtgNameList.Name = "gvAppExpCtgNameList";
            this.gvAppExpCtgNameList.ReadOnly = true;
            this.gvAppExpCtgNameList.Size = new System.Drawing.Size(1044, 376);
            this.gvAppExpCtgNameList.TabIndex = 2;
            this.gvAppExpCtgNameList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvAppExpCtgNameList_CellContentClick);
            this.gvAppExpCtgNameList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvAppExpCtgNameList_RowPostPaint);
            // 
            // btnAddCtg
            // 
            this.btnAddCtg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAddCtg.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAddCtg.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddCtg.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddCtg.ForeColor = System.Drawing.Color.Black;
            this.btnAddCtg.Location = new System.Drawing.Point(856, 73);
            this.btnAddCtg.Name = "btnAddCtg";
            this.btnAddCtg.Size = new System.Drawing.Size(223, 29);
            this.btnAddCtg.TabIndex = 1;
            this.btnAddCtg.Text = "&Save ";
            this.btnAddCtg.UseVisualStyleBackColor = false;
            this.btnAddCtg.Click += new System.EventHandler(this.btnAddCtg_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(35, 73);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(245, 17);
            this.label12.TabIndex = 385;
            this.label12.Text = "Applicant Expence Category Name :: ";
            this.label12.Click += new System.EventHandler(this.label12_Click);
            // 
            // txtApplicantCtgname
            // 
            this.txtApplicantCtgname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtApplicantCtgname.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtApplicantCtgname.Location = new System.Drawing.Point(312, 73);
            this.txtApplicantCtgname.Multiline = true;
            this.txtApplicantCtgname.Name = "txtApplicantCtgname";
            this.txtApplicantCtgname.Size = new System.Drawing.Size(528, 29);
            this.txtApplicantCtgname.TabIndex = 0;
            this.txtApplicantCtgname.TextChanged += new System.EventHandler(this.txtApplicantCtgname_TextChanged);
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.tabPage3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage3.Controls.Add(this.panel1);
            this.tabPage3.Controls.Add(this.label2);
            this.tabPage3.Controls.Add(this.ddlCurrencyname);
            this.tabPage3.Controls.Add(this.label1);
            this.tabPage3.Controls.Add(this.gvAppExpProfile);
            this.tabPage3.Controls.Add(this.btnAddExpences);
            this.tabPage3.Controls.Add(this.label16);
            this.tabPage3.Controls.Add(this.txtAmount);
            this.tabPage3.Controls.Add(this.ddlApplicantExpCtg);
            this.tabPage3.Location = new System.Drawing.Point(4, 24);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1193, 525);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Applicant Expence Ctg wise Profile ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(282, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 17);
            this.label2.TabIndex = 413;
            this.label2.Text = "Currency";
            // 
            // ddlCurrencyname
            // 
            this.ddlCurrencyname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlCurrencyname.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlCurrencyname.FormattingEnabled = true;
            this.ddlCurrencyname.Location = new System.Drawing.Point(282, 116);
            this.ddlCurrencyname.Name = "ddlCurrencyname";
            this.ddlCurrencyname.Size = new System.Drawing.Size(124, 24);
            this.ddlCurrencyname.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(245, 17);
            this.label1.TabIndex = 411;
            this.label1.Text = "Applicant Expence Category Name :: ";
            // 
            // gvAppExpProfile
            // 
            this.gvAppExpProfile.AllowUserToAddRows = false;
            this.gvAppExpProfile.AllowUserToDeleteRows = false;
            this.gvAppExpProfile.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvAppExpProfile.Location = new System.Drawing.Point(18, 161);
            this.gvAppExpProfile.Name = "gvAppExpProfile";
            this.gvAppExpProfile.ReadOnly = true;
            this.gvAppExpProfile.Size = new System.Drawing.Size(1141, 337);
            this.gvAppExpProfile.TabIndex = 7;
            this.gvAppExpProfile.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvAppExpProfile_RowPostPaint);
            // 
            // btnAddExpences
            // 
            this.btnAddExpences.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAddExpences.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAddExpences.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddExpences.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddExpences.ForeColor = System.Drawing.Color.Black;
            this.btnAddExpences.Location = new System.Drawing.Point(640, 14);
            this.btnAddExpences.Name = "btnAddExpences";
            this.btnAddExpences.Size = new System.Drawing.Size(519, 126);
            this.btnAddExpences.TabIndex = 6;
            this.btnAddExpences.Text = "&Save ";
            this.btnAddExpences.UseVisualStyleBackColor = false;
            this.btnAddExpences.Click += new System.EventHandler(this.btnAddExpences_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(18, 84);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(61, 17);
            this.label16.TabIndex = 406;
            this.label16.Text = "Amount ";
            // 
            // txtAmount
            // 
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmount.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.Location = new System.Drawing.Point(18, 116);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(213, 23);
            this.txtAmount.TabIndex = 4;
            // 
            // ddlApplicantExpCtg
            // 
            this.ddlApplicantExpCtg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlApplicantExpCtg.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlApplicantExpCtg.FormattingEnabled = true;
            this.ddlApplicantExpCtg.Location = new System.Drawing.Point(18, 47);
            this.ddlApplicantExpCtg.Name = "ddlApplicantExpCtg";
            this.ddlApplicantExpCtg.Size = new System.Drawing.Size(598, 24);
            this.ddlApplicantExpCtg.TabIndex = 3;
            this.ddlApplicantExpCtg.SelectedIndexChanged += new System.EventHandler(this.ddlApplicantExpCtg_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.rbtCheque);
            this.panel1.Controls.Add(this.rtbcash);
            this.panel1.Location = new System.Drawing.Point(429, 84);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(187, 55);
            this.panel1.TabIndex = 414;
            // 
            // rtbcash
            // 
            this.rtbcash.AutoSize = true;
            this.rtbcash.Location = new System.Drawing.Point(14, 30);
            this.rtbcash.Name = "rtbcash";
            this.rtbcash.Size = new System.Drawing.Size(57, 19);
            this.rtbcash.TabIndex = 0;
            this.rtbcash.Text = "CASH";
            this.rtbcash.UseVisualStyleBackColor = true;
            // 
            // rbtCheque
            // 
            this.rbtCheque.AutoSize = true;
            this.rbtCheque.Checked = true;
            this.rbtCheque.Location = new System.Drawing.Point(91, 30);
            this.rbtCheque.Name = "rbtCheque";
            this.rbtCheque.Size = new System.Drawing.Size(76, 19);
            this.rbtCheque.TabIndex = 1;
            this.rbtCheque.TabStop = true;
            this.rbtCheque.Text = "CHEQUE";
            this.rbtCheque.UseVisualStyleBackColor = true;
            // 
            // ApplicantExpenceProfile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1211, 549);
            this.Controls.Add(this.tbcity);
            this.Name = "ApplicantExpenceProfile";
            this.Text = "ApplicantExpenceProfile";
            this.Load += new System.EventHandler(this.ApplicantExpenceProfile_Load);
            this.tbcity.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvApplicantMainCtg)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAppExpCtgNameList)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAppExpProfile)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbcity;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView gvAppExpCtgNameList;
        private System.Windows.Forms.Button btnAddCtg;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtApplicantCtgname;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView gvAppExpProfile;
        private System.Windows.Forms.Button btnAddExpences;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.ComboBox ddlApplicantExpCtg;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox ddlCurrencyname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView gvApplicantMainCtg;
        private System.Windows.Forms.Button btnAddMainCtg;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtApplicantMainCategoryList;
        private System.Windows.Forms.ComboBox ddlMainCategoryList;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rbtCheque;
        private System.Windows.Forms.RadioButton rtbcash;
    }
}