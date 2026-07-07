namespace garment_erp2.Trims
{
    partial class ADD_TRIMS_ITEMNAME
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
            this.txtitemname = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnadditemname = new System.Windows.Forms.Button();
            this.gvtrimsitemname = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbcategoryname = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gvtrimsitemname)).BeginInit();
            this.SuspendLayout();
            // 
            // txtitemname
            // 
            this.txtitemname.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtitemname.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtitemname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtitemname.Location = new System.Drawing.Point(164, 74);
            this.txtitemname.Multiline = true;
            this.txtitemname.Name = "txtitemname";
            this.txtitemname.Size = new System.Drawing.Size(311, 25);
            this.txtitemname.TabIndex = 214;
            this.txtitemname.TextChanged += new System.EventHandler(this.txtitemname_TextChanged);
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(20, 74);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(138, 15);
            this.label26.TabIndex = 213;
            this.label26.Text = "TRIMS ITEM NAME :";
            this.label26.Click += new System.EventHandler(this.label26_Click);
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.White;
            this.btnclear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnclear.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnclear.Location = new System.Drawing.Point(242, 118);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(72, 26);
            this.btnclear.TabIndex = 235;
            this.btnclear.Text = "&CLEAR";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnadditemname
            // 
            this.btnadditemname.BackColor = System.Drawing.Color.White;
            this.btnadditemname.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnadditemname.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadditemname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnadditemname.Location = new System.Drawing.Point(164, 118);
            this.btnadditemname.Name = "btnadditemname";
            this.btnadditemname.Size = new System.Drawing.Size(72, 26);
            this.btnadditemname.TabIndex = 234;
            this.btnadditemname.Text = "&Add";
            this.btnadditemname.UseVisualStyleBackColor = false;
            this.btnadditemname.Click += new System.EventHandler(this.btnadditemname_Click);
            // 
            // gvtrimsitemname
            // 
            this.gvtrimsitemname.AllowUserToOrderColumns = true;
            this.gvtrimsitemname.BackgroundColor = System.Drawing.Color.SlateGray;
            this.gvtrimsitemname.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvtrimsitemname.Location = new System.Drawing.Point(23, 166);
            this.gvtrimsitemname.Name = "gvtrimsitemname";
            this.gvtrimsitemname.Size = new System.Drawing.Size(647, 264);
            this.gvtrimsitemname.TabIndex = 236;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 15);
            this.label1.TabIndex = 237;
            this.label1.Text = "TRIMS Category :";
            // 
            // cmbcategoryname
            // 
            this.cmbcategoryname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbcategoryname.FormattingEnabled = true;
            this.cmbcategoryname.Location = new System.Drawing.Point(164, 29);
            this.cmbcategoryname.Name = "cmbcategoryname";
            this.cmbcategoryname.Size = new System.Drawing.Size(311, 21);
            this.cmbcategoryname.TabIndex = 238;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(555, 9);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(115, 15);
            this.label10.TabIndex = 239;
            this.label10.Text = "* Required fields";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(481, 29);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(17, 15);
            this.label11.TabIndex = 240;
            this.label11.Text = "* ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(481, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(17, 15);
            this.label2.TabIndex = 241;
            this.label2.Text = "* ";
            // 
            // ADD_TRIMS_ITEMNAME
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(697, 454);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.cmbcategoryname);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gvtrimsitemname);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btnadditemname);
            this.Controls.Add(this.txtitemname);
            this.Controls.Add(this.label26);
            this.Name = "ADD_TRIMS_ITEMNAME";
            this.Text = "ADD_TRIMS_ITEMNAME";
            this.Load += new System.EventHandler(this.ADD_TRIMS_ITEMNAME_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvtrimsitemname)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtitemname;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnadditemname;
        private System.Windows.Forms.DataGridView gvtrimsitemname;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbcategoryname;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label2;
    }
}