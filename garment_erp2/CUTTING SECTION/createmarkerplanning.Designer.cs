namespace garment_erp2.CUTTING_SECTION
{
    partial class createmarkerplanning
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnupdatemarker = new System.Windows.Forms.Button();
            this.gvlayersummary = new System.Windows.Forms.DataGridView();
            this.lbllayerno = new System.Windows.Forms.Label();
            this.gvlayerqtysizewise = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.txtrationqty = new System.Windows.Forms.TextBox();
            this.btnaddlayer = new System.Windows.Forms.Button();
            this.gvposizesheet = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtpo_marker = new System.Windows.Forms.TextBox();
            this.button4 = new System.Windows.Forms.Button();
            this.txtselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.txtration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvlayersummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvlayerqtysizewise)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvposizesheet)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnupdatemarker);
            this.panel1.Controls.Add(this.gvlayersummary);
            this.panel1.Controls.Add(this.lbllayerno);
            this.panel1.Controls.Add(this.gvlayerqtysizewise);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtrationqty);
            this.panel1.Controls.Add(this.btnaddlayer);
            this.panel1.Controls.Add(this.gvposizesheet);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtpo_marker);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 657);
            this.panel1.TabIndex = 0;
            // 
            // btnupdatemarker
            // 
            this.btnupdatemarker.Location = new System.Drawing.Point(887, 314);
            this.btnupdatemarker.Name = "btnupdatemarker";
            this.btnupdatemarker.Size = new System.Drawing.Size(93, 30);
            this.btnupdatemarker.TabIndex = 39;
            this.btnupdatemarker.Text = "&Update";
            this.btnupdatemarker.UseVisualStyleBackColor = true;
            this.btnupdatemarker.Click += new System.EventHandler(this.btnupdatemarker_Click);
            // 
            // gvlayersummary
            // 
            this.gvlayersummary.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvlayersummary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gvlayersummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvlayersummary.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvlayersummary.Location = new System.Drawing.Point(887, 350);
            this.gvlayersummary.Name = "gvlayersummary";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvlayersummary.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gvlayersummary.Size = new System.Drawing.Size(362, 294);
            this.gvlayersummary.TabIndex = 38;
            // 
            // lbllayerno
            // 
            this.lbllayerno.AutoSize = true;
            this.lbllayerno.Location = new System.Drawing.Point(734, 23);
            this.lbllayerno.Name = "lbllayerno";
            this.lbllayerno.Size = new System.Drawing.Size(0, 13);
            this.lbllayerno.TabIndex = 37;
            this.lbllayerno.Visible = false;
            // 
            // gvlayerqtysizewise
            // 
            this.gvlayerqtysizewise.AllowUserToAddRows = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvlayerqtysizewise.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.gvlayerqtysizewise.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvlayerqtysizewise.DefaultCellStyle = dataGridViewCellStyle5;
            this.gvlayerqtysizewise.Location = new System.Drawing.Point(14, 350);
            this.gvlayerqtysizewise.Name = "gvlayerqtysizewise";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvlayerqtysizewise.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.gvlayerqtysizewise.Size = new System.Drawing.Size(867, 294);
            this.gvlayerqtysizewise.TabIndex = 37;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(893, 62);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 13);
            this.label4.TabIndex = 36;
            this.label4.Text = "&LayQty:";
            // 
            // txtrationqty
            // 
            this.txtrationqty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtrationqty.Location = new System.Drawing.Point(896, 78);
            this.txtrationqty.Name = "txtrationqty";
            this.txtrationqty.Size = new System.Drawing.Size(192, 20);
            this.txtrationqty.TabIndex = 35;
            // 
            // btnaddlayer
            // 
            this.btnaddlayer.Location = new System.Drawing.Point(896, 104);
            this.btnaddlayer.Name = "btnaddlayer";
            this.btnaddlayer.Size = new System.Drawing.Size(93, 30);
            this.btnaddlayer.TabIndex = 30;
            this.btnaddlayer.Text = "&Add";
            this.btnaddlayer.UseVisualStyleBackColor = true;
            this.btnaddlayer.Click += new System.EventHandler(this.btnaddlayer_Click);
            // 
            // gvposizesheet
            // 
            this.gvposizesheet.AllowUserToAddRows = false;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvposizesheet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.gvposizesheet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvposizesheet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtselect,
            this.txtration});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvposizesheet.DefaultCellStyle = dataGridViewCellStyle8;
            this.gvposizesheet.Location = new System.Drawing.Point(14, 65);
            this.gvposizesheet.Name = "gvposizesheet";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvposizesheet.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.gvposizesheet.Size = new System.Drawing.Size(867, 264);
            this.gvposizesheet.TabIndex = 29;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 20;
            this.label1.Text = "PO NO :";
            // 
            // txtpo_marker
            // 
            this.txtpo_marker.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpo_marker.Location = new System.Drawing.Point(64, 25);
            this.txtpo_marker.Name = "txtpo_marker";
            this.txtpo_marker.Size = new System.Drawing.Size(192, 20);
            this.txtpo_marker.TabIndex = 18;
            this.txtpo_marker.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpo_marker_KeyDown);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(270, 23);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(78, 27);
            this.button4.TabIndex = 17;
            this.button4.Text = "SEARCH";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // txtselect
            // 
            this.txtselect.Frozen = true;
            this.txtselect.HeaderText = "select";
            this.txtselect.Name = "txtselect";
            // 
            // txtration
            // 
            this.txtration.HeaderText = "RATION";
            this.txtration.Name = "txtration";
            // 
            // createmarkerplanning
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 657);
            this.Controls.Add(this.panel1);
            this.Name = "createmarkerplanning";
            this.Text = "CREATE MARKER PLANNING";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.createmarkerplanning_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvlayersummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvlayerqtysizewise)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvposizesheet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtpo_marker;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gvposizesheet;
        private System.Windows.Forms.Button btnaddlayer;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtrationqty;
        private System.Windows.Forms.DataGridView gvlayerqtysizewise;
        private System.Windows.Forms.Label lbllayerno;
        private System.Windows.Forms.DataGridView gvlayersummary;
        private System.Windows.Forms.Button btnupdatemarker;
        private System.Windows.Forms.DataGridViewCheckBoxColumn txtselect;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtration;
    }
}