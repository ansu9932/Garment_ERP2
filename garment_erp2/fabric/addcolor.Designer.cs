namespace garment_erp2.fabric
{
    partial class addcolor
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
            this.btnaddcolor = new System.Windows.Forms.Button();
            this.gvcolor = new System.Windows.Forms.DataGridView();
            this.txtcolor = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gvcolor)).BeginInit();
            this.SuspendLayout();
            // 
            // btnaddcolor
            // 
            this.btnaddcolor.BackColor = System.Drawing.Color.White;
            this.btnaddcolor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnaddcolor.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaddcolor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnaddcolor.Location = new System.Drawing.Point(559, 32);
            this.btnaddcolor.Name = "btnaddcolor";
            this.btnaddcolor.Size = new System.Drawing.Size(67, 31);
            this.btnaddcolor.TabIndex = 287;
            this.btnaddcolor.Text = "&Add";
            this.btnaddcolor.UseVisualStyleBackColor = false;
            this.btnaddcolor.Click += new System.EventHandler(this.btnaddcolor_Click);
            // 
            // gvcolor
            // 
            this.gvcolor.AllowUserToAddRows = false;
            this.gvcolor.AllowUserToOrderColumns = true;
            this.gvcolor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvcolor.Location = new System.Drawing.Point(148, 69);
            this.gvcolor.Name = "gvcolor";
            this.gvcolor.Size = new System.Drawing.Size(478, 507);
            this.gvcolor.TabIndex = 286;
            // 
            // txtcolor
            // 
            this.txtcolor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtcolor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtcolor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcolor.Location = new System.Drawing.Point(148, 35);
            this.txtcolor.Name = "txtcolor";
            this.txtcolor.Size = new System.Drawing.Size(395, 20);
            this.txtcolor.TabIndex = 285;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(7, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 15);
            this.label1.TabIndex = 284;
            this.label1.Text = "ADD COLOR:";
            // 
            // addcolor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(798, 588);
            this.Controls.Add(this.btnaddcolor);
            this.Controls.Add(this.gvcolor);
            this.Controls.Add(this.txtcolor);
            this.Controls.Add(this.label1);
            this.Name = "addcolor";
            this.Text = "ADD COLOR";
            this.Load += new System.EventHandler(this.addcolor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvcolor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnaddcolor;
        private System.Windows.Forms.DataGridView gvcolor;
        private System.Windows.Forms.TextBox txtcolor;
        private System.Windows.Forms.Label label1;
    }
}