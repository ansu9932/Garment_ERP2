namespace garment_erp2.HRMS_PROJECT.ADMIN
{
    partial class PORATELIST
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblttlrate = new System.Windows.Forms.Label();
            this.gvoperationwiserate = new System.Windows.Forms.DataGridView();
            this.txtpono = new System.Windows.Forms.TextBox();
            this.label32 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvoperationwiserate)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.txtpono);
            this.panel1.Controls.Add(this.label32);
            this.panel1.Controls.Add(this.lblttlrate);
            this.panel1.Controls.Add(this.gvoperationwiserate);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1193, 618);
            this.panel1.TabIndex = 2;
            // 
            // lblttlrate
            // 
            this.lblttlrate.AutoSize = true;
            this.lblttlrate.BackColor = System.Drawing.Color.Black;
            this.lblttlrate.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblttlrate.ForeColor = System.Drawing.Color.White;
            this.lblttlrate.Location = new System.Drawing.Point(811, 615);
            this.lblttlrate.Name = "lblttlrate";
            this.lblttlrate.Size = new System.Drawing.Size(17, 19);
            this.lblttlrate.TabIndex = 402;
            this.lblttlrate.Text = "0";
            // 
            // gvoperationwiserate
            // 
            this.gvoperationwiserate.AllowUserToAddRows = false;
            this.gvoperationwiserate.AllowUserToDeleteRows = false;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvoperationwiserate.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.gvoperationwiserate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvoperationwiserate.DefaultCellStyle = dataGridViewCellStyle11;
            this.gvoperationwiserate.Location = new System.Drawing.Point(11, 74);
            this.gvoperationwiserate.Name = "gvoperationwiserate";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvoperationwiserate.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.gvoperationwiserate.Size = new System.Drawing.Size(1169, 531);
            this.gvoperationwiserate.TabIndex = 384;
            // 
            // txtpono
            // 
            this.txtpono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpono.Font = new System.Drawing.Font("Calibri", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpono.Location = new System.Drawing.Point(139, 8);
            this.txtpono.Name = "txtpono";
            this.txtpono.Size = new System.Drawing.Size(289, 32);
            this.txtpono.TabIndex = 404;
            this.txtpono.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpono_KeyDown);
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label32.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.Location = new System.Drawing.Point(20, 8);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(103, 35);
            this.label32.TabIndex = 403;
            this.label32.Text = "PO NO :";
            // 
            // PORATELIST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1193, 618);
            this.Controls.Add(this.panel1);
            this.Name = "PORATELIST";
            this.Text = "PORATELIST";
            this.Load += new System.EventHandler(this.PORATELIST_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvoperationwiserate)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblttlrate;
        private System.Windows.Forms.DataGridView gvoperationwiserate;
        private System.Windows.Forms.TextBox txtpono;
        private System.Windows.Forms.Label label32;
    }
}