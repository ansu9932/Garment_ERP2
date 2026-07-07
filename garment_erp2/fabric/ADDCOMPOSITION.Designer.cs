namespace garment_erp2.fabric
{
    partial class ADDCOMPOSITION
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
            this.btnsearch = new System.Windows.Forms.Button();
            this.gvpklist = new System.Windows.Forms.DataGridView();
            this.txtetfno = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.gvpklist)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.White;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnsearch.Location = new System.Drawing.Point(250, 99);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(64, 24);
            this.btnsearch.TabIndex = 283;
            this.btnsearch.Text = "&ADD";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // gvpklist
            // 
            this.gvpklist.AllowUserToAddRows = false;
            this.gvpklist.AllowUserToOrderColumns = true;
            this.gvpklist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvpklist.Location = new System.Drawing.Point(250, 140);
            this.gvpklist.Name = "gvpklist";
            this.gvpklist.Size = new System.Drawing.Size(395, 290);
            this.gvpklist.TabIndex = 282;
            // 
            // txtetfno
            // 
            this.txtetfno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtetfno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtetfno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtetfno.Location = new System.Drawing.Point(251, 56);
            this.txtetfno.Name = "txtetfno";
            this.txtetfno.Size = new System.Drawing.Size(395, 20);
            this.txtetfno.TabIndex = 281;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(38, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 15);
            this.label1.TabIndex = 280;
            this.label1.Text = "ADD COMPOSITION :";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnsearch);
            this.panel1.Controls.Add(this.gvpklist);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(683, 477);
            this.panel1.TabIndex = 284;
            // 
            // ADDCOMPOSITION
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(683, 477);
            this.Controls.Add(this.txtetfno);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "ADDCOMPOSITION";
            this.Text = "ADDCOMPOSITION";
            this.Load += new System.EventHandler(this.ADDCOMPOSITION_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvpklist)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.DataGridView gvpklist;
        private System.Windows.Forms.TextBox txtetfno;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
    }
}