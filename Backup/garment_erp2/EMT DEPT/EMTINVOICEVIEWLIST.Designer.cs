namespace garment_erp2.EMT_DEPT
{
    partial class EMTINVOICEVIEWLIST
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.BTNPRINT = new System.Windows.Forms.Button();
            this.gvemtinvoicelist = new System.Windows.Forms.DataGridView();
            this.TXTSEARCHINVOICENO = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvemtinvoicelist)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.BTNPRINT);
            this.panel1.Controls.Add(this.gvemtinvoicelist);
            this.panel1.Controls.Add(this.TXTSEARCHINVOICENO);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1304, 591);
            this.panel1.TabIndex = 5;
            // 
            // BTNPRINT
            // 
            this.BTNPRINT.BackColor = System.Drawing.Color.Black;
            this.BTNPRINT.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.BTNPRINT.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNPRINT.ForeColor = System.Drawing.Color.White;
            this.BTNPRINT.Location = new System.Drawing.Point(1122, 20);
            this.BTNPRINT.Name = "BTNPRINT";
            this.BTNPRINT.Size = new System.Drawing.Size(126, 42);
            this.BTNPRINT.TabIndex = 294;
            this.BTNPRINT.Text = "&PRINT";
            this.BTNPRINT.UseVisualStyleBackColor = false;
            this.BTNPRINT.Click += new System.EventHandler(this.BTNPRINT_Click);
            // 
            // gvemtinvoicelist
            // 
            this.gvemtinvoicelist.AllowUserToAddRows = false;
            this.gvemtinvoicelist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvemtinvoicelist.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvemtinvoicelist.Location = new System.Drawing.Point(11, 81);
            this.gvemtinvoicelist.Name = "gvemtinvoicelist";
            this.gvemtinvoicelist.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.gvemtinvoicelist.RowHeadersWidth = 70;
            this.gvemtinvoicelist.Size = new System.Drawing.Size(1237, 608);
            this.gvemtinvoicelist.TabIndex = 288;
            // 
            // TXTSEARCHINVOICENO
            // 
            this.TXTSEARCHINVOICENO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTSEARCHINVOICENO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTSEARCHINVOICENO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTSEARCHINVOICENO.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTSEARCHINVOICENO.Location = new System.Drawing.Point(255, 13);
            this.TXTSEARCHINVOICENO.Name = "TXTSEARCHINVOICENO";
            this.TXTSEARCHINVOICENO.Size = new System.Drawing.Size(262, 38);
            this.TXTSEARCHINVOICENO.TabIndex = 297;
            this.TXTSEARCHINVOICENO.TextChanged += new System.EventHandler(this.TXTSEARCHINVOICENO_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(11, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(216, 35);
            this.label3.TabIndex = 296;
            this.label3.Text = "EMT INVOICE";
            // 
            // EMTINVOICEVIEWLIST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1304, 591);
            this.Controls.Add(this.panel1);
            this.Name = "EMTINVOICEVIEWLIST";
            this.Text = "EMT INVOICE LIST VIEW ::";
            this.Load += new System.EventHandler(this.EMTINVOICEVIEWLIST_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvemtinvoicelist)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BTNPRINT;
        private System.Windows.Forms.DataGridView gvemtinvoicelist;
        private System.Windows.Forms.TextBox TXTSEARCHINVOICENO;
        private System.Windows.Forms.Label label3;

    }
}