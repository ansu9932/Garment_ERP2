namespace garment_erp2.fabric
{
    partial class ADDFABRICTYPE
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.btnsearch.Location = new System.Drawing.Point(289, 81);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(76, 28);
            this.btnsearch.TabIndex = 279;
            this.btnsearch.Text = "&ADD";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // gvpklist
            // 
            this.gvpklist.AllowUserToAddRows = false;
            this.gvpklist.AllowUserToOrderColumns = true;
            this.gvpklist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvpklist.DefaultCellStyle = dataGridViewCellStyle4;
            this.gvpklist.Location = new System.Drawing.Point(288, 123);
            this.gvpklist.Name = "gvpklist";
            this.gvpklist.Size = new System.Drawing.Size(639, 318);
            this.gvpklist.TabIndex = 278;
            this.gvpklist.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvpklist_RowPostPaint);
            // 
            // txtetfno
            // 
            this.txtetfno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtetfno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtetfno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtetfno.Location = new System.Drawing.Point(289, 52);
            this.txtetfno.Name = "txtetfno";
            this.txtetfno.Size = new System.Drawing.Size(395, 20);
            this.txtetfno.TabIndex = 277;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(76, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(171, 15);
            this.label1.TabIndex = 276;
            this.label1.Text = "FABRIC PRODUCT TYPE :";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.gvpklist);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(957, 468);
            this.panel1.TabIndex = 280;
            // 
            // ADDFABRICTYPE
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(957, 468);
            this.Controls.Add(this.btnsearch);
            this.Controls.Add(this.txtetfno);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "ADDFABRICTYPE";
            this.Text = "FABRIC PRODUCT TYEP ";
            this.Load += new System.EventHandler(this.ADDFABRICTYPE_Load);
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