namespace garment_erp2.PETTYCASHREPORT.PETTYCASH
{
    partial class PETTYCASHREPORT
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
            this.btnExport = new System.Windows.Forms.Button();
            this.gvpettycashrequisition = new System.Windows.Forms.DataGridView();
            this.btnViewReport = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            this.ddlsubcategoryid = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.ddlcategoryname = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpettycashrequisition)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnExport);
            this.panel1.Controls.Add(this.gvpettycashrequisition);
            this.panel1.Controls.Add(this.btnViewReport);
            this.panel1.Controls.Add(this.label15);
            this.panel1.Controls.Add(this.ddlsubcategoryid);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.ddlcategoryname);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1287, 607);
            this.panel1.TabIndex = 0;
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.Silver;
            this.btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExport.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.ForeColor = System.Drawing.Color.Black;
            this.btnExport.Location = new System.Drawing.Point(879, 28);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(293, 69);
            this.btnExport.TabIndex = 352;
            this.btnExport.Text = "&ExportToExcel";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // gvpettycashrequisition
            // 
            this.gvpettycashrequisition.AllowUserToAddRows = false;
            this.gvpettycashrequisition.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvpettycashrequisition.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvpettycashrequisition.Location = new System.Drawing.Point(37, 135);
            this.gvpettycashrequisition.Name = "gvpettycashrequisition";
            this.gvpettycashrequisition.Size = new System.Drawing.Size(1237, 452);
            this.gvpettycashrequisition.TabIndex = 351;
            // 
            // btnViewReport
            // 
            this.btnViewReport.BackColor = System.Drawing.Color.Silver;
            this.btnViewReport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnViewReport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnViewReport.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewReport.ForeColor = System.Drawing.Color.Black;
            this.btnViewReport.Location = new System.Drawing.Point(535, 28);
            this.btnViewReport.Name = "btnViewReport";
            this.btnViewReport.Size = new System.Drawing.Size(293, 69);
            this.btnViewReport.TabIndex = 350;
            this.btnViewReport.Text = "&VIEW REPORT";
            this.btnViewReport.UseVisualStyleBackColor = false;
            this.btnViewReport.Click += new System.EventHandler(this.btnViewReport_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.DarkBlue;
            this.label15.Location = new System.Drawing.Point(34, 76);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(154, 15);
            this.label15.TabIndex = 349;
            this.label15.Text = "SUBCATEGORY NAME ";
            // 
            // ddlsubcategoryid
            // 
            this.ddlsubcategoryid.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlsubcategoryid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlsubcategoryid.FormattingEnabled = true;
            this.ddlsubcategoryid.Location = new System.Drawing.Point(194, 73);
            this.ddlsubcategoryid.Name = "ddlsubcategoryid";
            this.ddlsubcategoryid.Size = new System.Drawing.Size(266, 24);
            this.ddlsubcategoryid.TabIndex = 348;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(34, 28);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 15);
            this.label4.TabIndex = 347;
            this.label4.Text = "CATEGORY NAME :";
            // 
            // ddlcategoryname
            // 
            this.ddlcategoryname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlcategoryname.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlcategoryname.FormattingEnabled = true;
            this.ddlcategoryname.Location = new System.Drawing.Point(194, 28);
            this.ddlcategoryname.Name = "ddlcategoryname";
            this.ddlcategoryname.Size = new System.Drawing.Size(266, 24);
            this.ddlcategoryname.TabIndex = 346;
            // 
            // PETTYCASHREPORT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1287, 607);
            this.Controls.Add(this.panel1);
            this.Name = "PETTYCASHREPORT";
            this.Text = "PETTYCASHREPORT";
            this.Load += new System.EventHandler(this.PETTYCASHREPORT_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpettycashrequisition)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox ddlsubcategoryid;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox ddlcategoryname;
        private System.Windows.Forms.Button btnViewReport;
        private System.Windows.Forms.DataGridView gvpettycashrequisition;
        private System.Windows.Forms.Button btnExport;
    }
}