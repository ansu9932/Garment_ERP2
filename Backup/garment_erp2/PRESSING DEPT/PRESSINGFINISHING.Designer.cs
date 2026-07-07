namespace garment_erp2.PRESSING_DEPT
{
    partial class PRESSINGFINISHING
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.txtbarcodescanning = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 17);
            this.label1.TabIndex = 26;
            this.label1.Text = "BARCODE..............";
            // 
            // txtbarcodescanning
            // 
            this.txtbarcodescanning.AcceptsTab = true;
            this.txtbarcodescanning.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbarcodescanning.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbarcodescanning.Location = new System.Drawing.Point(162, 16);
            this.txtbarcodescanning.Multiline = true;
            this.txtbarcodescanning.Name = "txtbarcodescanning";
            this.txtbarcodescanning.Size = new System.Drawing.Size(284, 32);
            this.txtbarcodescanning.TabIndex = 25;
            this.txtbarcodescanning.TextChanged += new System.EventHandler(this.txtbarcodescanning_TextChanged);
            this.txtbarcodescanning.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txtbarcodescanning_PreviewKeyDown);
            this.txtbarcodescanning.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtbarcodescanning_KeyDown);
            this.txtbarcodescanning.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtbarcodescanning_KeyUp);
            this.txtbarcodescanning.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbarcodescanning_KeyPress);
            this.txtbarcodescanning.LostFocus += new System.EventHandler(this.txtbarcodescanning_LostFocus);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.Location = new System.Drawing.Point(162, 64);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 50;
            this.dataGridView1.Size = new System.Drawing.Size(1050, 483);
            this.dataGridView1.TabIndex = 27;
            // 
            // PRESSINGFINISHING
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1289, 585);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtbarcodescanning);
            this.Name = "PRESSINGFINISHING";
            this.Text = "PRESSING FINISHING FORM";
            this.Load += new System.EventHandler(this.PRESSINGFINISHING_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtbarcodescanning;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}