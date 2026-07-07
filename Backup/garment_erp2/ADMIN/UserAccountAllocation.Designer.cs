namespace garment_erp2.ADMIN
{
    partial class UserAccountAllocation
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
            this.label1 = new System.Windows.Forms.Label();
            this.ddlusername = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.gvbrandname = new System.Windows.Forms.DataGridView();
            this.btnallocation = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvbrandname)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.ddlusername);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.gvbrandname);
            this.panel1.Controls.Add(this.btnallocation);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1243, 485);
            this.panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(450, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(417, 24);
            this.label1.TabIndex = 318;
            this.label1.Text = " ACCOUNT ALLOCATION SELECT GRID ROW ";
            // 
            // ddlusername
            // 
            this.ddlusername.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlusername.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlusername.FormattingEnabled = true;
            this.ddlusername.Location = new System.Drawing.Point(147, 11);
            this.ddlusername.Name = "ddlusername";
            this.ddlusername.Size = new System.Drawing.Size(223, 30);
            this.ddlusername.TabIndex = 317;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(23, 14);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(118, 24);
            this.label6.TabIndex = 316;
            this.label6.Text = "&USERNAME";
            // 
            // gvbrandname
            // 
            this.gvbrandname.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvbrandname.Location = new System.Drawing.Point(23, 48);
            this.gvbrandname.Name = "gvbrandname";
            this.gvbrandname.Size = new System.Drawing.Size(1207, 388);
            this.gvbrandname.TabIndex = 315;
            this.gvbrandname.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvbrandname_CellContentClick);
            // 
            // btnallocation
            // 
            this.btnallocation.BackColor = System.Drawing.Color.Black;
            this.btnallocation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnallocation.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnallocation.ForeColor = System.Drawing.Color.White;
            this.btnallocation.Location = new System.Drawing.Point(538, 439);
            this.btnallocation.Name = "btnallocation";
            this.btnallocation.Size = new System.Drawing.Size(135, 39);
            this.btnallocation.TabIndex = 314;
            this.btnallocation.Text = "&ALLOCATION";
            this.btnallocation.UseVisualStyleBackColor = false;
            this.btnallocation.Click += new System.EventHandler(this.btnallocation_Click);
            // 
            // UserAccountAllocation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1243, 485);
            this.Controls.Add(this.panel1);
            this.Name = "UserAccountAllocation";
            this.Text = "User Account Allocation";
            this.Load += new System.EventHandler(this.UserAccountAllocation_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvbrandname)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox ddlusername;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView gvbrandname;
        private System.Windows.Forms.Button btnallocation;
        private System.Windows.Forms.Label label1;
    }
}