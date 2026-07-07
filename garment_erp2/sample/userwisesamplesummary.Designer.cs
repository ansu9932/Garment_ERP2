namespace garment_erp2.sample
{
    partial class userwisesamplesummary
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
            this.GVMERCHANDISERWISESUMMARY = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.GVMERCHANDISERWISESUMMARY)).BeginInit();
            this.SuspendLayout();
            // 
            // GVMERCHANDISERWISESUMMARY
            // 
            this.GVMERCHANDISERWISESUMMARY.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVMERCHANDISERWISESUMMARY.Location = new System.Drawing.Point(6, 4);
            this.GVMERCHANDISERWISESUMMARY.Name = "GVMERCHANDISERWISESUMMARY";
            this.GVMERCHANDISERWISESUMMARY.Size = new System.Drawing.Size(832, 462);
            this.GVMERCHANDISERWISESUMMARY.TabIndex = 0;
            // 
            // userwisesamplesummary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(868, 478);
            this.Controls.Add(this.GVMERCHANDISERWISESUMMARY);
            this.Name = "userwisesamplesummary";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MERCHANDISER WISE SUMMARY REPORT";
            this.Load += new System.EventHandler(this.userwisesamplesummary_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GVMERCHANDISERWISESUMMARY)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView GVMERCHANDISERWISESUMMARY;
    }
}