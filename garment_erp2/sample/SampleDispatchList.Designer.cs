namespace garment_erp2.sample
{
    partial class SampleDispatchList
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
            this.gvhandoverlistsample = new System.Windows.Forms.DataGridView();
            this.label8 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvhandoverlistsample)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.gvhandoverlistsample);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1276, 597);
            this.panel1.TabIndex = 2;
            // 
            // gvhandoverlistsample
            // 
            this.gvhandoverlistsample.AllowUserToAddRows = false;
            this.gvhandoverlistsample.AllowUserToOrderColumns = true;
            this.gvhandoverlistsample.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvhandoverlistsample.Location = new System.Drawing.Point(18, 64);
            this.gvhandoverlistsample.Name = "gvhandoverlistsample";
            this.gvhandoverlistsample.Size = new System.Drawing.Size(1233, 511);
            this.gvhandoverlistsample.TabIndex = 456;
            this.gvhandoverlistsample.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvhandoverlistsample_CellClick);
            this.gvhandoverlistsample.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvhandoverlistsample_RowPostPaint);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label8.Location = new System.Drawing.Point(13, 11);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(295, 31);
            this.label8.TabIndex = 257;
            this.label8.Text = "Sample Dispatch List";
            // 
            // SampleDispatchList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1276, 597);
            this.Controls.Add(this.panel1);
            this.Name = "SampleDispatchList";
            this.Text = "SampleDispatchList";
            this.Load += new System.EventHandler(this.SampleDispatchList_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvhandoverlistsample)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvhandoverlistsample;
        private System.Windows.Forms.Label label8;
    }
}