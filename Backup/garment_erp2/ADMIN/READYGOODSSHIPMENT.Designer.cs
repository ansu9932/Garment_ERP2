namespace garment_erp2.ADMIN
{
    partial class READYGOODSSHIPMENT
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label21 = new System.Windows.Forms.Label();
            this.gvreadytoshipgoods = new System.Windows.Forms.DataGridView();
            this.ddlbrandname = new System.Windows.Forms.ComboBox();
            this.btnbrandwisesummary = new System.Windows.Forms.Button();
            this.PNLSUMMARY = new System.Windows.Forms.Panel();
            this.GVBRANDWISESUMMARY = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnprint = new System.Windows.Forms.Button();
            this.BTNEXPORTTOEXCEL = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvreadytoshipgoods)).BeginInit();
            this.PNLSUMMARY.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVBRANDWISESUMMARY)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1325, 678);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(505, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(235, 33);
            this.label1.TabIndex = 100;
            this.label1.Text = "SHIPMENT LIST";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.BTNEXPORTTOEXCEL);
            this.panel3.Controls.Add(this.btnprint);
            this.panel3.Controls.Add(this.PNLSUMMARY);
            this.panel3.Controls.Add(this.btnbrandwisesummary);
            this.panel3.Controls.Add(this.label21);
            this.panel3.Controls.Add(this.gvreadytoshipgoods);
            this.panel3.Controls.Add(this.ddlbrandname);
            this.panel3.Location = new System.Drawing.Point(6, 55);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1306, 622);
            this.panel3.TabIndex = 371;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(11, 15);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(105, 15);
            this.label21.TabIndex = 371;
            this.label21.Text = "BRAND NAME :";
            // 
            // gvreadytoshipgoods
            // 
            this.gvreadytoshipgoods.AllowUserToAddRows = false;
            this.gvreadytoshipgoods.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvreadytoshipgoods.Location = new System.Drawing.Point(14, 50);
            this.gvreadytoshipgoods.Name = "gvreadytoshipgoods";
            this.gvreadytoshipgoods.Size = new System.Drawing.Size(1287, 559);
            this.gvreadytoshipgoods.TabIndex = 367;
            this.gvreadytoshipgoods.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvreadytoshipgoods_RowPostPaint);
            // 
            // ddlbrandname
            // 
            this.ddlbrandname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlbrandname.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlbrandname.FormattingEnabled = true;
            this.ddlbrandname.Location = new System.Drawing.Point(162, 15);
            this.ddlbrandname.Name = "ddlbrandname";
            this.ddlbrandname.Size = new System.Drawing.Size(194, 28);
            this.ddlbrandname.TabIndex = 368;
            this.ddlbrandname.SelectedIndexChanged += new System.EventHandler(this.ddlbrandname_SelectedIndexChanged);
            // 
            // btnbrandwisesummary
            // 
            this.btnbrandwisesummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnbrandwisesummary.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnbrandwisesummary.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnbrandwisesummary.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbrandwisesummary.ForeColor = System.Drawing.Color.Black;
            this.btnbrandwisesummary.Location = new System.Drawing.Point(1045, 8);
            this.btnbrandwisesummary.Name = "btnbrandwisesummary";
            this.btnbrandwisesummary.Size = new System.Drawing.Size(256, 31);
            this.btnbrandwisesummary.TabIndex = 2;
            this.btnbrandwisesummary.Text = "&Summary ";
            this.btnbrandwisesummary.UseVisualStyleBackColor = false;
            this.btnbrandwisesummary.Click += new System.EventHandler(this.btnbrandwisesummary_Click);
            // 
            // PNLSUMMARY
            // 
            this.PNLSUMMARY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.PNLSUMMARY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PNLSUMMARY.Controls.Add(this.button1);
            this.PNLSUMMARY.Controls.Add(this.label2);
            this.PNLSUMMARY.Controls.Add(this.GVBRANDWISESUMMARY);
            this.PNLSUMMARY.Location = new System.Drawing.Point(261, 77);
            this.PNLSUMMARY.Name = "PNLSUMMARY";
            this.PNLSUMMARY.Size = new System.Drawing.Size(812, 404);
            this.PNLSUMMARY.TabIndex = 372;
            this.PNLSUMMARY.Visible = false;
            // 
            // GVBRANDWISESUMMARY
            // 
            this.GVBRANDWISESUMMARY.AllowUserToAddRows = false;
            this.GVBRANDWISESUMMARY.AllowUserToDeleteRows = false;
            this.GVBRANDWISESUMMARY.AllowUserToOrderColumns = true;
            this.GVBRANDWISESUMMARY.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVBRANDWISESUMMARY.Location = new System.Drawing.Point(61, 33);
            this.GVBRANDWISESUMMARY.Name = "GVBRANDWISESUMMARY";
            this.GVBRANDWISESUMMARY.ReadOnly = true;
            this.GVBRANDWISESUMMARY.Size = new System.Drawing.Size(708, 311);
            this.GVBRANDWISESUMMARY.TabIndex = 0;
            this.GVBRANDWISESUMMARY.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVBRANDWISESUMMARY_RowPostPaint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(264, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(190, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "BRAND WISE SUMMARY ";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(513, 358);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(256, 31);
            this.button1.TabIndex = 3;
            this.button1.Text = "&CLOSED";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnprint
            // 
            this.btnprint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnprint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnprint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnprint.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnprint.ForeColor = System.Drawing.Color.Black;
            this.btnprint.Location = new System.Drawing.Point(406, 15);
            this.btnprint.Name = "btnprint";
            this.btnprint.Size = new System.Drawing.Size(106, 32);
            this.btnprint.TabIndex = 373;
            this.btnprint.Text = "Print Voucher";
            this.btnprint.UseVisualStyleBackColor = false;
            this.btnprint.Click += new System.EventHandler(this.btnprint_Click);
            // 
            // BTNEXPORTTOEXCEL
            // 
            this.BTNEXPORTTOEXCEL.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.BTNEXPORTTOEXCEL.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.BTNEXPORTTOEXCEL.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BTNEXPORTTOEXCEL.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNEXPORTTOEXCEL.ForeColor = System.Drawing.Color.Black;
            this.BTNEXPORTTOEXCEL.Location = new System.Drawing.Point(729, 12);
            this.BTNEXPORTTOEXCEL.Name = "BTNEXPORTTOEXCEL";
            this.BTNEXPORTTOEXCEL.Size = new System.Drawing.Size(143, 32);
            this.BTNEXPORTTOEXCEL.TabIndex = 374;
            this.BTNEXPORTTOEXCEL.Text = "&ExportToExcel";
            this.BTNEXPORTTOEXCEL.UseVisualStyleBackColor = false;
            this.BTNEXPORTTOEXCEL.Click += new System.EventHandler(this.BTNEXPORTTOEXCEL_Click);
            // 
            // READYGOODSSHIPMENT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1325, 678);
            this.Controls.Add(this.panel1);
            this.Name = "READYGOODSSHIPMENT";
            this.Text = "READYGOODSSHIPMENT";
            this.Load += new System.EventHandler(this.READYGOODSSHIPMENT_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvreadytoshipgoods)).EndInit();
            this.PNLSUMMARY.ResumeLayout(false);
            this.PNLSUMMARY.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVBRANDWISESUMMARY)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.DataGridView gvreadytoshipgoods;
        private System.Windows.Forms.ComboBox ddlbrandname;
        private System.Windows.Forms.Button btnbrandwisesummary;
        private System.Windows.Forms.Panel PNLSUMMARY;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView GVBRANDWISESUMMARY;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnprint;
        private System.Windows.Forms.Button BTNEXPORTTOEXCEL;
    }
}