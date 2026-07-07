namespace garment_erp2.POCONTROLCHART
{
    partial class POCONTROLCHARTLIST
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.rbtproductwisesummary = new System.Windows.Forms.RadioButton();
            this.rbtsummary = new System.Windows.Forms.RadioButton();
            this.rbtbrandwiseposummary = new System.Windows.Forms.RadioButton();
            this.rbtbrandwisesummary = new System.Windows.Forms.RadioButton();
            this.panel3 = new System.Windows.Forms.Panel();
            this.gvsummary = new System.Windows.Forms.DataGridView();
            this.label15 = new System.Windows.Forms.Label();
            this.TXTPONO = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.gvpocontrolchartlistitemlist = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvpocontrolchartlistitemlist)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.gvpocontrolchartlistitemlist);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 742);
            this.panel1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.TXTPONO);
            this.panel2.Controls.Add(this.label19);
            this.panel2.Location = new System.Drawing.Point(11, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1344, 185);
            this.panel2.TabIndex = 401;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Transparent;
            this.panel4.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.rbtproductwisesummary);
            this.panel4.Controls.Add(this.rbtsummary);
            this.panel4.Controls.Add(this.rbtbrandwiseposummary);
            this.panel4.Controls.Add(this.rbtbrandwisesummary);
            this.panel4.Location = new System.Drawing.Point(503, 4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(233, 174);
            this.panel4.TabIndex = 369;
            // 
            // rbtproductwisesummary
            // 
            this.rbtproductwisesummary.AutoSize = true;
            this.rbtproductwisesummary.Location = new System.Drawing.Point(13, 73);
            this.rbtproductwisesummary.Name = "rbtproductwisesummary";
            this.rbtproductwisesummary.Size = new System.Drawing.Size(170, 17);
            this.rbtproductwisesummary.TabIndex = 4;
            this.rbtproductwisesummary.TabStop = true;
            this.rbtproductwisesummary.Text = "PRODUCT WISE SUMMARY ";
            this.rbtproductwisesummary.UseVisualStyleBackColor = true;
            this.rbtproductwisesummary.CheckedChanged += new System.EventHandler(this.rbtproductwisesummary_CheckedChanged);
            // 
            // rbtsummary
            // 
            this.rbtsummary.AutoSize = true;
            this.rbtsummary.Location = new System.Drawing.Point(13, 3);
            this.rbtsummary.Name = "rbtsummary";
            this.rbtsummary.Size = new System.Drawing.Size(80, 17);
            this.rbtsummary.TabIndex = 2;
            this.rbtsummary.TabStop = true;
            this.rbtsummary.Text = "SUMMARY";
            this.rbtsummary.UseVisualStyleBackColor = true;
            this.rbtsummary.CheckedChanged += new System.EventHandler(this.rbtsummary_CheckedChanged);
            // 
            // rbtbrandwiseposummary
            // 
            this.rbtbrandwiseposummary.AutoSize = true;
            this.rbtbrandwiseposummary.Location = new System.Drawing.Point(13, 50);
            this.rbtbrandwiseposummary.Name = "rbtbrandwiseposummary";
            this.rbtbrandwiseposummary.Size = new System.Drawing.Size(201, 17);
            this.rbtbrandwiseposummary.TabIndex = 1;
            this.rbtbrandwiseposummary.TabStop = true;
            this.rbtbrandwiseposummary.Text = "BRAND WISE PO WISE SUMMARY";
            this.rbtbrandwiseposummary.UseVisualStyleBackColor = true;
            this.rbtbrandwiseposummary.CheckedChanged += new System.EventHandler(this.rbtbrandwiseposummary_CheckedChanged);
            // 
            // rbtbrandwisesummary
            // 
            this.rbtbrandwisesummary.AutoSize = true;
            this.rbtbrandwisesummary.Location = new System.Drawing.Point(13, 27);
            this.rbtbrandwisesummary.Name = "rbtbrandwisesummary";
            this.rbtbrandwisesummary.Size = new System.Drawing.Size(155, 17);
            this.rbtbrandwisesummary.TabIndex = 0;
            this.rbtbrandwisesummary.TabStop = true;
            this.rbtbrandwisesummary.Text = "BRAND WISE SUMMARY ";
            this.rbtbrandwisesummary.UseVisualStyleBackColor = true;
            this.rbtbrandwisesummary.CheckedChanged += new System.EventHandler(this.rbtbrandwisesummary_CheckedChanged);
            // 
            // panel3
            // 
            this.panel3.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.gvsummary);
            this.panel3.Location = new System.Drawing.Point(742, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(597, 176);
            this.panel3.TabIndex = 368;
            // 
            // gvsummary
            // 
            this.gvsummary.AllowUserToAddRows = false;
            this.gvsummary.AllowUserToDeleteRows = false;
            this.gvsummary.BackgroundColor = System.Drawing.SystemColors.Control;
            this.gvsummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Cambria", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvsummary.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvsummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvsummary.Location = new System.Drawing.Point(0, 0);
            this.gvsummary.Name = "gvsummary";
            this.gvsummary.ReadOnly = true;
            this.gvsummary.Size = new System.Drawing.Size(595, 174);
            this.gvsummary.TabIndex = 402;
            this.gvsummary.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvpocontrolchartlistitemlist_RowPostPaint);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label15.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label15.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Blue;
            this.label15.Location = new System.Drawing.Point(6, 4);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(338, 33);
            this.label15.TabIndex = 367;
            this.label15.Text = "PO CONTROL CHART LIST";
            // 
            // TXTPONO
            // 
            this.TXTPONO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTPONO.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTPONO.Location = new System.Drawing.Point(109, 142);
            this.TXTPONO.Name = "TXTPONO";
            this.TXTPONO.Size = new System.Drawing.Size(235, 26);
            this.TXTPONO.TabIndex = 366;
            this.TXTPONO.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXTPONO_KeyDown);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.BackColor = System.Drawing.Color.Transparent;
            this.label19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label19.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(6, 144);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(78, 21);
            this.label19.TabIndex = 365;
            this.label19.Text = "PO NO  :: ";
            // 
            // gvpocontrolchartlistitemlist
            // 
            this.gvpocontrolchartlistitemlist.AllowUserToAddRows = false;
            this.gvpocontrolchartlistitemlist.AllowUserToDeleteRows = false;
            this.gvpocontrolchartlistitemlist.BackgroundColor = System.Drawing.Color.Silver;
            this.gvpocontrolchartlistitemlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Cambria", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvpocontrolchartlistitemlist.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvpocontrolchartlistitemlist.Location = new System.Drawing.Point(11, 194);
            this.gvpocontrolchartlistitemlist.Name = "gvpocontrolchartlistitemlist";
            this.gvpocontrolchartlistitemlist.ReadOnly = true;
            this.gvpocontrolchartlistitemlist.Size = new System.Drawing.Size(1352, 525);
            this.gvpocontrolchartlistitemlist.TabIndex = 400;
            this.gvpocontrolchartlistitemlist.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvpocontrolchartlistitemlist_RowPostPaint);
            // 
            // POCONTROLCHARTLIST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 742);
            this.Controls.Add(this.panel1);
            this.Name = "POCONTROLCHARTLIST";
            this.Text = "POCONTROLCHARTLIST";
            this.Load += new System.EventHandler(this.POCONTROLCHARTLIST_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvpocontrolchartlistitemlist)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvpocontrolchartlistitemlist;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox TXTPONO;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView gvsummary;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.RadioButton rbtproductwisesummary;
        private System.Windows.Forms.RadioButton rbtsummary;
        private System.Windows.Forms.RadioButton rbtbrandwiseposummary;
        private System.Windows.Forms.RadioButton rbtbrandwisesummary;
    }
}