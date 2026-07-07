namespace garment_erp2.fabricstore
{
    partial class fabriconthewaydetails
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
            this.gvpodetails = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gvpodetails)).BeginInit();
            this.SuspendLayout();
            // 
            // gvpodetails
            // 
            this.gvpodetails.AllowUserToOrderColumns = true;
            this.gvpodetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvpodetails.Location = new System.Drawing.Point(21, 132);
            this.gvpodetails.Name = "gvpodetails";
            this.gvpodetails.Size = new System.Drawing.Size(1114, 286);
            this.gvpodetails.TabIndex = 1;
            // 
            // fabriconthewaydetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1147, 440);
            this.Controls.Add(this.gvpodetails);
            this.Name = "fabriconthewaydetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FABIC ON THE WAY";
            this.Load += new System.EventHandler(this.fabriconthewaydetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvpodetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gvpodetails;
    }
}