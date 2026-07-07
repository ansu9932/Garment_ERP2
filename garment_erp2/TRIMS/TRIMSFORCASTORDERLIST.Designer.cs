namespace garment_erp2.TRIMS
{
    partial class TRIMSFORCASTORDERLIST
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
            this.gvforcastbooking = new System.Windows.Forms.DataGridView();
            this.chkselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnprintgoods = new System.Windows.Forms.Button();
            this.btnviewdetails = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gvforcastbooking)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gvforcastbooking
            // 
            this.gvforcastbooking.AllowUserToAddRows = false;
            this.gvforcastbooking.AllowUserToOrderColumns = true;
            this.gvforcastbooking.BackgroundColor = System.Drawing.Color.SlateGray;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvforcastbooking.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gvforcastbooking.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvforcastbooking.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvforcastbooking.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvforcastbooking.Location = new System.Drawing.Point(12, 76);
            this.gvforcastbooking.Name = "gvforcastbooking";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvforcastbooking.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gvforcastbooking.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.gvforcastbooking.Size = new System.Drawing.Size(1262, 458);
            this.gvforcastbooking.TabIndex = 230;
            this.gvforcastbooking.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvforcastbooking_RowPostPaint);
            this.gvforcastbooking.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gvforcastbooking_KeyDown);
            this.gvforcastbooking.ImeModeChanged += new System.EventHandler(this.gvforcastbooking_ImeModeChanged);
            // 
            // chkselect
            // 
            this.chkselect.Frozen = true;
            this.chkselect.HeaderText = "SELECT";
            this.chkselect.Name = "chkselect";
            this.chkselect.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.chkselect.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // btnprintgoods
            // 
            this.btnprintgoods.BackColor = System.Drawing.Color.White;
            this.btnprintgoods.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnprintgoods.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnprintgoods.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnprintgoods.Location = new System.Drawing.Point(194, 42);
            this.btnprintgoods.Name = "btnprintgoods";
            this.btnprintgoods.Size = new System.Drawing.Size(68, 28);
            this.btnprintgoods.TabIndex = 242;
            this.btnprintgoods.Text = "&PRINT";
            this.btnprintgoods.UseVisualStyleBackColor = false;
            this.btnprintgoods.Click += new System.EventHandler(this.btnprintgoods_Click);
            // 
            // btnviewdetails
            // 
            this.btnviewdetails.BackColor = System.Drawing.Color.White;
            this.btnviewdetails.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnviewdetails.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnviewdetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnviewdetails.Location = new System.Drawing.Point(15, 42);
            this.btnviewdetails.Name = "btnviewdetails";
            this.btnviewdetails.Size = new System.Drawing.Size(126, 28);
            this.btnviewdetails.TabIndex = 244;
            this.btnviewdetails.Text = "&View Details";
            this.btnviewdetails.UseVisualStyleBackColor = false;
            this.btnviewdetails.Click += new System.EventHandler(this.btnviewdetails_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1286, 546);
            this.panel1.TabIndex = 245;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "SIZE AND COLOR WISE PRINT",
            "SHAD AND COLOR WISE PRINT"});
            this.comboBox1.Location = new System.Drawing.Point(341, 45);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(290, 21);
            this.comboBox1.TabIndex = 247;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label1.Location = new System.Drawing.Point(6, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(441, 20);
            this.label1.TabIndex = 246;
            this.label1.Text = "PURCHASE TRIMS LIST (PRESS F6 UPDATE PI NO)";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label13.Location = new System.Drawing.Point(500, 231);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(282, 20);
            this.label13.TabIndex = 242;
            this.label13.Text = "PURCHASE TRIMS REPORT (F5)";
            // 
            // TRIMSFORCASTORDERLIST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1286, 546);
            this.Controls.Add(this.btnviewdetails);
            this.Controls.Add(this.btnprintgoods);
            this.Controls.Add(this.gvforcastbooking);
            this.Controls.Add(this.panel1);
            this.Name = "TRIMSFORCASTORDERLIST";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FORCAST BOOKING LIST ";
            this.Load += new System.EventHandler(this.TRIMSFORCASTORDERLIST_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvforcastbooking)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gvforcastbooking;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect;
        private System.Windows.Forms.Button btnprintgoods;
        private System.Windows.Forms.Button btnviewdetails;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}