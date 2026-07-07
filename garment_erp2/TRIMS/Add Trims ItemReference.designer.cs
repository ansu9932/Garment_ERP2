namespace garment_erp2.Trims
{
    partial class Add_Trims_ItemReference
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
            this.cmbtrimsitemname = new System.Windows.Forms.ComboBox();
            this.gvitemreference = new System.Windows.Forms.DataGridView();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnadditemreference = new System.Windows.Forms.Button();
            this.txtitemreference = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gvitemreference)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbtrimsitemname
            // 
            this.cmbtrimsitemname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbtrimsitemname.FormattingEnabled = true;
            this.cmbtrimsitemname.Location = new System.Drawing.Point(227, 26);
            this.cmbtrimsitemname.Name = "cmbtrimsitemname";
            this.cmbtrimsitemname.Size = new System.Drawing.Size(307, 21);
            this.cmbtrimsitemname.TabIndex = 245;
            // 
            // gvitemreference
            // 
            this.gvitemreference.AllowUserToOrderColumns = true;
            this.gvitemreference.BackgroundColor = System.Drawing.Color.SlateGray;
            this.gvitemreference.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvitemreference.Location = new System.Drawing.Point(37, 150);
            this.gvitemreference.Name = "gvitemreference";
            this.gvitemreference.Size = new System.Drawing.Size(755, 242);
            this.gvitemreference.TabIndex = 243;
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.White;
            this.btnclear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnclear.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnclear.Location = new System.Drawing.Point(305, 115);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(70, 25);
            this.btnclear.TabIndex = 242;
            this.btnclear.Text = "&CLEAR";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnadditemreference
            // 
            this.btnadditemreference.BackColor = System.Drawing.Color.White;
            this.btnadditemreference.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnadditemreference.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadditemreference.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnadditemreference.Location = new System.Drawing.Point(227, 115);
            this.btnadditemreference.Name = "btnadditemreference";
            this.btnadditemreference.Size = new System.Drawing.Size(70, 25);
            this.btnadditemreference.TabIndex = 241;
            this.btnadditemreference.Text = "&Add";
            this.btnadditemreference.UseVisualStyleBackColor = false;
            this.btnadditemreference.Click += new System.EventHandler(this.btnadditemreference_Click);
            // 
            // txtitemreference
            // 
            this.txtitemreference.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtitemreference.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtitemreference.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtitemreference.Location = new System.Drawing.Point(227, 71);
            this.txtitemreference.Multiline = true;
            this.txtitemreference.Name = "txtitemreference";
            this.txtitemreference.Size = new System.Drawing.Size(565, 26);
            this.txtitemreference.TabIndex = 240;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(34, 27);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(138, 15);
            this.label26.TabIndex = 239;
            this.label26.Text = "TRIMS ITEM NAME :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 15);
            this.label1.TabIndex = 246;
            this.label1.Text = "TRIMS ITEM REFERENCE";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(677, 9);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(115, 15);
            this.label10.TabIndex = 247;
            this.label10.Text = "* Required fields";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(798, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(13, 15);
            this.label2.TabIndex = 248;
            this.label2.Text = "*";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(540, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(13, 15);
            this.label3.TabIndex = 249;
            this.label3.Text = "*";
            // 
            // Add_Trims_ItemReference
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(813, 404);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbtrimsitemname);
            this.Controls.Add(this.gvitemreference);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btnadditemreference);
            this.Controls.Add(this.txtitemreference);
            this.Controls.Add(this.label26);
            this.Name = "Add_Trims_ItemReference";
            this.Text = "Add_Trims_ItemReference";
            this.Load += new System.EventHandler(this.Add_Trims_ItemReference_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvitemreference)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbtrimsitemname;
        private System.Windows.Forms.DataGridView gvitemreference;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnadditemreference;
        private System.Windows.Forms.TextBox txtitemreference;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}