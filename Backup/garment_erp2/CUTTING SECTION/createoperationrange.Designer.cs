namespace garment_erp2.CUTTING_SECTION
{
    partial class createoperationrange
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.gvproductname = new System.Windows.Forms.DataGridView();
            this.btnproductname = new System.Windows.Forms.Button();
            this.txtproductname = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.gvsection = new System.Windows.Forms.DataGridView();
            this.btnoperation = new System.Windows.Forms.Button();
            this.txtoperationname = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.txtoperationpanellist = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtop_No = new System.Windows.Forms.TextBox();
            this.GVOPERATIONPANELLIST = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.btnok = new System.Windows.Forms.Button();
            this.ddlproductname = new System.Windows.Forms.ComboBox();
            this.label35 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvproductname)).BeginInit();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsection)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVOPERATIONPANELLIST)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1267, 627);
            this.panel1.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(11, 13);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1228, 591);
            this.tabControl1.TabIndex = 314;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.Transparent;
            this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage2.Controls.Add(this.gvproductname);
            this.tabPage2.Controls.Add(this.btnproductname);
            this.tabPage2.Controls.Add(this.txtproductname);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1220, 565);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "CREATE PRODUCT NAME";
            // 
            // gvproductname
            // 
            this.gvproductname.AllowUserToAddRows = false;
            this.gvproductname.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvproductname.Location = new System.Drawing.Point(180, 133);
            this.gvproductname.Name = "gvproductname";
            this.gvproductname.Size = new System.Drawing.Size(623, 301);
            this.gvproductname.TabIndex = 319;
            // 
            // btnproductname
            // 
            this.btnproductname.BackColor = System.Drawing.Color.CadetBlue;
            this.btnproductname.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnproductname.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnproductname.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnproductname.ForeColor = System.Drawing.Color.White;
            this.btnproductname.Location = new System.Drawing.Point(180, 60);
            this.btnproductname.Name = "btnproductname";
            this.btnproductname.Size = new System.Drawing.Size(93, 26);
            this.btnproductname.TabIndex = 318;
            this.btnproductname.Text = "&Submit";
            this.btnproductname.UseVisualStyleBackColor = false;
            this.btnproductname.Click += new System.EventHandler(this.btnproductname_Click);
            // 
            // txtproductname
            // 
            this.txtproductname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtproductname.Enabled = false;
            this.txtproductname.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtproductname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.txtproductname.Location = new System.Drawing.Point(180, 18);
            this.txtproductname.Name = "txtproductname";
            this.txtproductname.Size = new System.Drawing.Size(294, 23);
            this.txtproductname.TabIndex = 316;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(35, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 15);
            this.label4.TabIndex = 317;
            this.label4.Text = "PRODUCT NAME:";
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.LightGreen;
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.gvsection);
            this.tabPage1.Controls.Add(this.btnoperation);
            this.tabPage1.Controls.Add(this.txtoperationname);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1220, 565);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "CREATE CHECK JUNCTION  (CHECK POINT)";
            // 
            // gvsection
            // 
            this.gvsection.AllowUserToAddRows = false;
            this.gvsection.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvsection.Location = new System.Drawing.Point(194, 59);
            this.gvsection.Name = "gvsection";
            this.gvsection.Size = new System.Drawing.Size(501, 476);
            this.gvsection.TabIndex = 315;
            // 
            // btnoperation
            // 
            this.btnoperation.BackColor = System.Drawing.Color.CadetBlue;
            this.btnoperation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnoperation.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnoperation.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnoperation.ForeColor = System.Drawing.Color.White;
            this.btnoperation.Location = new System.Drawing.Point(724, 12);
            this.btnoperation.Name = "btnoperation";
            this.btnoperation.Size = new System.Drawing.Size(72, 26);
            this.btnoperation.TabIndex = 315;
            this.btnoperation.Text = "&Submit";
            this.btnoperation.UseVisualStyleBackColor = false;
            this.btnoperation.Click += new System.EventHandler(this.btnoperation_Click);
            // 
            // txtoperationname
            // 
            this.txtoperationname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtoperationname.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtoperationname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.txtoperationname.Location = new System.Drawing.Point(194, 12);
            this.txtoperationname.Name = "txtoperationname";
            this.txtoperationname.Size = new System.Drawing.Size(501, 23);
            this.txtoperationname.TabIndex = 303;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(14, 13);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(159, 15);
            this.label3.TabIndex = 304;
            this.label3.Text = "CREATE  CHECK POINT";
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.Bisque;
            this.tabPage3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage3.Controls.Add(this.txtoperationpanellist);
            this.tabPage3.Controls.Add(this.label1);
            this.tabPage3.Controls.Add(this.txtop_No);
            this.tabPage3.Controls.Add(this.GVOPERATIONPANELLIST);
            this.tabPage3.Controls.Add(this.label2);
            this.tabPage3.Controls.Add(this.btnok);
            this.tabPage3.Controls.Add(this.ddlproductname);
            this.tabPage3.Controls.Add(this.label35);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1220, 565);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "OPERATION CHART";
            // 
            // txtoperationpanellist
            // 
            this.txtoperationpanellist.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtoperationpanellist.Enabled = false;
            this.txtoperationpanellist.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtoperationpanellist.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.txtoperationpanellist.Location = new System.Drawing.Point(161, 49);
            this.txtoperationpanellist.Name = "txtoperationpanellist";
            this.txtoperationpanellist.Size = new System.Drawing.Size(206, 23);
            this.txtoperationpanellist.TabIndex = 315;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(8, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 15);
            this.label1.TabIndex = 314;
            this.label1.Text = "OPERATION LIST";
            // 
            // txtop_No
            // 
            this.txtop_No.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtop_No.Enabled = false;
            this.txtop_No.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtop_No.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.txtop_No.Location = new System.Drawing.Point(161, 88);
            this.txtop_No.Name = "txtop_No";
            this.txtop_No.Size = new System.Drawing.Size(72, 23);
            this.txtop_No.TabIndex = 301;
            // 
            // GVOPERATIONPANELLIST
            // 
            this.GVOPERATIONPANELLIST.AllowUserToAddRows = false;
            this.GVOPERATIONPANELLIST.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVOPERATIONPANELLIST.Location = new System.Drawing.Point(161, 167);
            this.GVOPERATIONPANELLIST.Name = "GVOPERATIONPANELLIST";
            this.GVOPERATIONPANELLIST.Size = new System.Drawing.Size(622, 374);
            this.GVOPERATIONPANELLIST.TabIndex = 313;
            this.GVOPERATIONPANELLIST.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 15);
            this.label2.TabIndex = 306;
            this.label2.Text = "PRODCUT NAME:";
            // 
            // btnok
            // 
            this.btnok.BackColor = System.Drawing.Color.CadetBlue;
            this.btnok.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnok.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnok.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnok.ForeColor = System.Drawing.Color.White;
            this.btnok.Location = new System.Drawing.Point(161, 128);
            this.btnok.Name = "btnok";
            this.btnok.Size = new System.Drawing.Size(72, 26);
            this.btnok.TabIndex = 311;
            this.btnok.Text = "&Submit";
            this.btnok.UseVisualStyleBackColor = false;
            this.btnok.Click += new System.EventHandler(this.btnok_Click);
            // 
            // ddlproductname
            // 
            this.ddlproductname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlproductname.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.ddlproductname.FormattingEnabled = true;
            this.ddlproductname.Items.AddRange(new object[] {
            "-----SELECT-------------"});
            this.ddlproductname.Location = new System.Drawing.Point(161, 14);
            this.ddlproductname.Name = "ddlproductname";
            this.ddlproductname.Size = new System.Drawing.Size(206, 21);
            this.ddlproductname.TabIndex = 305;
            this.ddlproductname.SelectedIndexChanged += new System.EventHandler(this.ddlproductname_SelectedIndexChanged);
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label35.Location = new System.Drawing.Point(61, 89);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(54, 15);
            this.label35.TabIndex = 302;
            this.label35.Text = "OP NO:";
            // 
            // createoperationrange
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1267, 627);
            this.Controls.Add(this.panel1);
            this.Name = "createoperationrange";
            this.Text = "PRODUCTION OPERATION LIST";
            this.Load += new System.EventHandler(this.createoperationrange_Load);
            this.panel1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvproductname)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsection)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVOPERATIONPANELLIST)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox ddlproductname;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.TextBox txtop_No;
        private System.Windows.Forms.Button btnok;
        private System.Windows.Forms.DataGridView GVOPERATIONPANELLIST;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnoperation;
        private System.Windows.Forms.TextBox txtoperationname;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnproductname;
        private System.Windows.Forms.TextBox txtproductname;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView gvsection;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView gvproductname;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtoperationpanellist;
    }
}