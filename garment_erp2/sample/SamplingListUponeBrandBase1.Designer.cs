namespace garment_erp2.sample
{
    partial class SamplingListUponeBrandBase1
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlCreate = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtsize = new System.Windows.Forms.TextBox();
            this.gvBrandList = new System.Windows.Forms.DataGridView();
            this.SELECT = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnAddItem1 = new System.Windows.Forms.Button();
            this.ddlsampletype = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.pnlCreate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvBrandList)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.PowderBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pnlCreate);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1233, 511);
            this.panel1.TabIndex = 0;
            // 
            // pnlCreate
            // 
            this.pnlCreate.BackColor = System.Drawing.Color.Azure;
            this.pnlCreate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCreate.Controls.Add(this.label1);
            this.pnlCreate.Controls.Add(this.txtsize);
            this.pnlCreate.Controls.Add(this.gvBrandList);
            this.pnlCreate.Controls.Add(this.btnAddItem1);
            this.pnlCreate.Controls.Add(this.ddlsampletype);
            this.pnlCreate.Controls.Add(this.label4);
            this.pnlCreate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCreate.Location = new System.Drawing.Point(0, 0);
            this.pnlCreate.Name = "pnlCreate";
            this.pnlCreate.Size = new System.Drawing.Size(1231, 509);
            this.pnlCreate.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(10, 143);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 18);
            this.label1.TabIndex = 372;
            this.label1.Text = "SIZE ";
            // 
            // txtsize
            // 
            this.txtsize.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtsize.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtsize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsize.Location = new System.Drawing.Point(13, 165);
            this.txtsize.Name = "txtsize";
            this.txtsize.Size = new System.Drawing.Size(273, 20);
            this.txtsize.TabIndex = 5;
            // 
            // gvBrandList
            // 
            this.gvBrandList.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvBrandList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gvBrandList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvBrandList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SELECT});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvBrandList.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvBrandList.Location = new System.Drawing.Point(596, 10);
            this.gvBrandList.Name = "gvBrandList";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvBrandList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gvBrandList.Size = new System.Drawing.Size(623, 471);
            this.gvBrandList.TabIndex = 371;
            this.gvBrandList.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvBrandList_CurrentCellDirtyStateChanged);
            // 
            // SELECT
            // 
            this.SELECT.Frozen = true;
            this.SELECT.HeaderText = "CHKSELECT";
            this.SELECT.Name = "SELECT";
            // 
            // btnAddItem1
            // 
            this.btnAddItem1.BackColor = System.Drawing.Color.CadetBlue;
            this.btnAddItem1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAddItem1.Font = new System.Drawing.Font("Calibri", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddItem1.ForeColor = System.Drawing.Color.White;
            this.btnAddItem1.Location = new System.Drawing.Point(13, 263);
            this.btnAddItem1.Name = "btnAddItem1";
            this.btnAddItem1.Size = new System.Drawing.Size(545, 218);
            this.btnAddItem1.TabIndex = 8;
            this.btnAddItem1.Text = "Add";
            this.btnAddItem1.UseVisualStyleBackColor = false;
            this.btnAddItem1.Click += new System.EventHandler(this.btnAddItem1_Click);
            // 
            // ddlsampletype
            // 
            this.ddlsampletype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlsampletype.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlsampletype.FormattingEnabled = true;
            this.ddlsampletype.Location = new System.Drawing.Point(13, 95);
            this.ddlsampletype.Name = "ddlsampletype";
            this.ddlsampletype.Size = new System.Drawing.Size(545, 26);
            this.ddlsampletype.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(10, 62);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(189, 18);
            this.label4.TabIndex = 323;
            this.label4.Text = "Select Sample Type ::";
            // 
            // SamplingListUponeBrandBase1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1233, 511);
            this.Controls.Add(this.panel1);
            this.Name = "SamplingListUponeBrandBase1";
            this.Text = "SamplingListUponeBrandBase";
            this.Load += new System.EventHandler(this.SamplingListUponeBrandBase_Load);
            this.panel1.ResumeLayout(false);
            this.pnlCreate.ResumeLayout(false);
            this.pnlCreate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvBrandList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlCreate;
        private System.Windows.Forms.DataGridView gvBrandList;
        private System.Windows.Forms.DataGridViewCheckBoxColumn SELECT;
        private System.Windows.Forms.Button btnAddItem1;
        private System.Windows.Forms.ComboBox ddlsampletype;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtsize;
    }
}