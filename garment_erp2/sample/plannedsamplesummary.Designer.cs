namespace garment_erp2.sample
{
    partial class plannedsamplesummary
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
            this.gvplannedsamplesummary = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gvplannedsamplesummary)).BeginInit();
            this.SuspendLayout();
            // 
            // gvplannedsamplesummary
            // 
            this.gvplannedsamplesummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvplannedsamplesummary.Location = new System.Drawing.Point(12, 12);
            this.gvplannedsamplesummary.Name = "gvplannedsamplesummary";
            this.gvplannedsamplesummary.Size = new System.Drawing.Size(1234, 90);
            this.gvplannedsamplesummary.TabIndex = 0;
            // 
            // plannedsamplesummary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1258, 120);
            this.Controls.Add(this.gvplannedsamplesummary);
            this.Name = "plannedsamplesummary";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PLANNED SAMPLE SUMMARY";
            this.Load += new System.EventHandler(this.plannedsamplesummary_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvplannedsamplesummary)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gvplannedsamplesummary;
    }
}