namespace garment_erp2.fabric
{
    partial class etfwisehistry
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gvonthewayLIST = new System.Windows.Forms.DataGridView();
            this.tlblSelectedCellsTotal = new System.Windows.Forms.Label();
            this.tlblPriceTotal = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gvonthewayLIST)).BeginInit();
            this.SuspendLayout();
            // 
            // gvonthewayLIST
            // 
            this.gvonthewayLIST.AllowUserToAddRows = false;
            this.gvonthewayLIST.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvonthewayLIST.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gvonthewayLIST.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvonthewayLIST.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvonthewayLIST.Location = new System.Drawing.Point(12, 46);
            this.gvonthewayLIST.Name = "gvonthewayLIST";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvonthewayLIST.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gvonthewayLIST.Size = new System.Drawing.Size(828, 210);
            this.gvonthewayLIST.TabIndex = 248;
            this.gvonthewayLIST.Visible = false;
            this.gvonthewayLIST.SelectionChanged += new System.EventHandler(this.gvonthewayLIST_SelectionChanged);
            // 
            // tlblSelectedCellsTotal
            // 
            this.tlblSelectedCellsTotal.AutoSize = true;
            this.tlblSelectedCellsTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tlblSelectedCellsTotal.Location = new System.Drawing.Point(551, 30);
            this.tlblSelectedCellsTotal.Name = "tlblSelectedCellsTotal";
            this.tlblSelectedCellsTotal.Size = new System.Drawing.Size(41, 13);
            this.tlblSelectedCellsTotal.TabIndex = 258;
            this.tlblSelectedCellsTotal.Text = "label1";
            // 
            // tlblPriceTotal
            // 
            this.tlblPriceTotal.AutoSize = true;
            this.tlblPriceTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tlblPriceTotal.Location = new System.Drawing.Point(373, 27);
            this.tlblPriceTotal.Name = "tlblPriceTotal";
            this.tlblPriceTotal.Size = new System.Drawing.Size(41, 13);
            this.tlblPriceTotal.TabIndex = 257;
            this.tlblPriceTotal.Text = "label1";
            // 
            // etfwisehistry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(872, 271);
            this.Controls.Add(this.tlblSelectedCellsTotal);
            this.Controls.Add(this.tlblPriceTotal);
            this.Controls.Add(this.gvonthewayLIST);
            this.Name = "etfwisehistry";
            this.Text = "ONE THE WAY DETAILS";
            this.Load += new System.EventHandler(this.etfwisehistry_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvonthewayLIST)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gvonthewayLIST;
        private System.Windows.Forms.Label tlblSelectedCellsTotal;
        private System.Windows.Forms.Label tlblPriceTotal;
    }
}