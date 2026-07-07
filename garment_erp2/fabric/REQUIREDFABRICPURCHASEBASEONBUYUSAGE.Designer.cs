namespace garment_erp2.fabric
{
    partial class REQUIREDFABRICPURCHASEBASEONBUYUSAGE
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
            this.txtpono = new System.Windows.Forms.TextBox();
            this.label59 = new System.Windows.Forms.Label();
            this.gvrequiredfb = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvrequiredfb)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.gvrequiredfb);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtpono);
            this.panel1.Controls.Add(this.label59);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1257, 183);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(16, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 29);
            this.label1.TabIndex = 351;
            this.label1.Text = "ETF NO  :";
            // 
            // txtpono
            // 
            this.txtpono.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtpono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpono.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpono.Location = new System.Drawing.Point(152, 17);
            this.txtpono.Name = "txtpono";
            this.txtpono.Size = new System.Drawing.Size(227, 37);
            this.txtpono.TabIndex = 350;
            this.txtpono.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpono_KeyDown);
            // 
            // label59
            // 
            this.label59.AutoSize = true;
            this.label59.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label59.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label59.ForeColor = System.Drawing.Color.DarkBlue;
            this.label59.Location = new System.Drawing.Point(422, 17);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(699, 31);
            this.label59.TabIndex = 349;
            this.label59.Text = "REQUIRED FABIRC BASE ON BUY USAGE CONSUPTION";
            // 
            // gvrequiredfb
            // 
            this.gvrequiredfb.AllowUserToAddRows = false;
            this.gvrequiredfb.AllowUserToOrderColumns = true;
            this.gvrequiredfb.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.gvrequiredfb.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvrequiredfb.Location = new System.Drawing.Point(21, 74);
            this.gvrequiredfb.Name = "gvrequiredfb";
            this.gvrequiredfb.ReadOnly = true;
            this.gvrequiredfb.Size = new System.Drawing.Size(1225, 85);
            this.gvrequiredfb.TabIndex = 353;
            // 
            // REQUIREDFABRICPURCHASEBASEONBUYUSAGE
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1257, 183);
            this.Controls.Add(this.panel1);
            this.Name = "REQUIREDFABRICPURCHASEBASEONBUYUSAGE";
            this.Text = "REQUIRED FABIRC BASE ON BUY USAGE CONSUPTION";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvrequiredfb)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvrequiredfb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtpono;
        private System.Windows.Forms.Label label59;

    }
}