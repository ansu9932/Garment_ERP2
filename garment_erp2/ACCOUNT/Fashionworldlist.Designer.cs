namespace garment_erp2.ACCOUNT
{
    partial class Fashionworldlist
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
            this.PNLeuroindia = new System.Windows.Forms.Panel();
            this.panel12 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.PNLeuroindia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // PNLeuroindia
            // 
            this.PNLeuroindia.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.PNLeuroindia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PNLeuroindia.Controls.Add(this.dataGridView1);
            this.PNLeuroindia.Controls.Add(this.panel12);
            this.PNLeuroindia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PNLeuroindia.Location = new System.Drawing.Point(0, 0);
            this.PNLeuroindia.Name = "PNLeuroindia";
            this.PNLeuroindia.Size = new System.Drawing.Size(1301, 604);
            this.PNLeuroindia.TabIndex = 412;
            // 
            // panel12
            // 
            this.panel12.BackColor = System.Drawing.Color.Black;
            this.panel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel12.Location = new System.Drawing.Point(2, 40);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(1296, 3);
            this.panel12.TabIndex = 408;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(11, 67);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1255, 494);
            this.dataGridView1.TabIndex = 409;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // Fashionworldlist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1301, 604);
            this.Controls.Add(this.PNLeuroindia);
            this.Name = "Fashionworldlist";
            this.Text = "Fashionworldlist";
            this.Load += new System.EventHandler(this.Fashionworldlist_Load);
            this.PNLeuroindia.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PNLeuroindia;
        private System.Windows.Forms.Panel panel12;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}