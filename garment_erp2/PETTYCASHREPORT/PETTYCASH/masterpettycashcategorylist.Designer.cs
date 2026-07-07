namespace garment_erp2.PETTYCASH
{
    partial class masterpettycashcategorylist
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
            this.btncategoryname = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.txtcategoryname = new System.Windows.Forms.TextBox();
            this.gvpettycashrequisition = new System.Windows.Forms.DataGridView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.txtsubcategoryname = new System.Windows.Forms.TextBox();
            this.gvsubcategorylist = new System.Windows.Forms.DataGridView();
            this.btnaddsub = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.ddlcategoryname = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpettycashrequisition)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsubcategorylist)).BeginInit();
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
            this.panel1.Size = new System.Drawing.Size(1273, 590);
            this.panel1.TabIndex = 2;
            // 
            // btncategoryname
            // 
            this.btncategoryname.BackColor = System.Drawing.Color.DarkKhaki;
            this.btncategoryname.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btncategoryname.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btncategoryname.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncategoryname.ForeColor = System.Drawing.Color.Firebrick;
            this.btncategoryname.Location = new System.Drawing.Point(458, 19);
            this.btncategoryname.Name = "btncategoryname";
            this.btncategoryname.Size = new System.Drawing.Size(74, 23);
            this.btncategoryname.TabIndex = 341;
            this.btncategoryname.Text = "&Add";
            this.btncategoryname.UseVisualStyleBackColor = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.DarkBlue;
            this.label13.Location = new System.Drawing.Point(6, 19);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(126, 15);
            this.label13.TabIndex = 323;
            this.label13.Text = "CATEGORYNAME :";
            // 
            // txtcategoryname
            // 
            this.txtcategoryname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcategoryname.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcategoryname.Location = new System.Drawing.Point(165, 19);
            this.txtcategoryname.Name = "txtcategoryname";
            this.txtcategoryname.Size = new System.Drawing.Size(277, 23);
            this.txtcategoryname.TabIndex = 322;
            this.txtcategoryname.TextChanged += new System.EventHandler(this.txtcategoryname_TextChanged);
            // 
            // gvpettycashrequisition
            // 
            this.gvpettycashrequisition.AllowUserToAddRows = false;
            this.gvpettycashrequisition.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvpettycashrequisition.Location = new System.Drawing.Point(165, 65);
            this.gvpettycashrequisition.Name = "gvpettycashrequisition";
            this.gvpettycashrequisition.Size = new System.Drawing.Size(1004, 456);
            this.gvpettycashrequisition.TabIndex = 328;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(11, 11);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1257, 574);
            this.tabControl1.TabIndex = 342;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.label13);
            this.tabPage1.Controls.Add(this.btncategoryname);
            this.tabPage1.Controls.Add(this.txtcategoryname);
            this.tabPage1.Controls.Add(this.gvpettycashrequisition);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1249, 548);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "PETTY CASH CATEGORY NAME ";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.ddlcategoryname);
            this.tabPage2.Controls.Add(this.btnaddsub);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.txtsubcategoryname);
            this.tabPage2.Controls.Add(this.gvsubcategorylist);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1249, 548);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "PETTY CASH SUBCATEGORY LIST";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(34, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(158, 15);
            this.label1.TabIndex = 330;
            this.label1.Text = "SUB CATEGORYNAME :";
            // 
            // txtsubcategoryname
            // 
            this.txtsubcategoryname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsubcategoryname.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsubcategoryname.Location = new System.Drawing.Point(216, 66);
            this.txtsubcategoryname.Name = "txtsubcategoryname";
            this.txtsubcategoryname.Size = new System.Drawing.Size(277, 23);
            this.txtsubcategoryname.TabIndex = 329;
            // 
            // gvsubcategorylist
            // 
            this.gvsubcategorylist.AllowUserToAddRows = false;
            this.gvsubcategorylist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvsubcategorylist.Location = new System.Drawing.Point(216, 142);
            this.gvsubcategorylist.Name = "gvsubcategorylist";
            this.gvsubcategorylist.Size = new System.Drawing.Size(1015, 395);
            this.gvsubcategorylist.TabIndex = 331;
            // 
            // btnaddsub
            // 
            this.btnaddsub.BackColor = System.Drawing.Color.DarkKhaki;
            this.btnaddsub.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnaddsub.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnaddsub.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaddsub.ForeColor = System.Drawing.Color.Firebrick;
            this.btnaddsub.Location = new System.Drawing.Point(216, 100);
            this.btnaddsub.Name = "btnaddsub";
            this.btnaddsub.Size = new System.Drawing.Size(72, 29);
            this.btnaddsub.TabIndex = 342;
            this.btnaddsub.Text = "&Add";
            this.btnaddsub.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(34, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 15);
            this.label4.TabIndex = 344;
            this.label4.Text = "CATEGORY NAME :";
            // 
            // ddlcategoryname
            // 
            this.ddlcategoryname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlcategoryname.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlcategoryname.FormattingEnabled = true;
            this.ddlcategoryname.Location = new System.Drawing.Point(216, 22);
            this.ddlcategoryname.Name = "ddlcategoryname";
            this.ddlcategoryname.Size = new System.Drawing.Size(277, 24);
            this.ddlcategoryname.TabIndex = 343;
            // 
            // masterpettycashcategorylist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1273, 590);
            this.Controls.Add(this.panel1);
            this.Name = "masterpettycashcategorylist";
            this.Text = "MASTER PETTY CASH CATEGORY LIST";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvpettycashrequisition)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsubcategorylist)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btncategoryname;
        private System.Windows.Forms.TextBox txtcategoryname;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DataGridView gvpettycashrequisition;
        private System.Windows.Forms.Button btnaddsub;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtsubcategoryname;
        private System.Windows.Forms.DataGridView gvsubcategorylist;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox ddlcategoryname;
    }
}