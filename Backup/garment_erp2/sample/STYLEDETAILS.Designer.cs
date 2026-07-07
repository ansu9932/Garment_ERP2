namespace garment_erp2.sample
{
    partial class STYLEDETAILS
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.TXTETNO = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 77);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1215, 398);
            this.dataGridView1.TabIndex = 0;
            // 
            // TXTETNO
            // 
            this.TXTETNO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTETNO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTETNO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTETNO.Location = new System.Drawing.Point(74, 9);
            this.TXTETNO.Name = "TXTETNO";
            this.TXTETNO.Size = new System.Drawing.Size(178, 20);
            this.TXTETNO.TabIndex = 260;
            this.TXTETNO.TextChanged += new System.EventHandler(this.TXTETNO_TextChanged);
            this.TXTETNO.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXTETNO_KeyDown);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(12, 9);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(56, 15);
            this.label20.TabIndex = 259;
            this.label20.Text = "ET NO :";
            // 
            // STYLEDETAILS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1239, 487);
            this.Controls.Add(this.TXTETNO);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.dataGridView1);
            this.Name = "STYLEDETAILS";
            this.Text = "STYLEDETAILS";
            this.Load += new System.EventHandler(this.STYLEDETAILS_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox TXTETNO;
        private System.Windows.Forms.Label label20;
    }
}