namespace garment_erp2.sample
{
    partial class ADDCUTTINGREPORT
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnsearchtopmanpo = new System.Windows.Forms.Button();
            this.txtcuttingpo = new System.Windows.Forms.TextBox();
            this.GVTOPMANDROP = new System.Windows.Forms.DataGridView();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnupdate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.GVTOPMANDROP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnsearchtopmanpo
            // 
            this.btnsearchtopmanpo.Location = new System.Drawing.Point(219, 12);
            this.btnsearchtopmanpo.Name = "btnsearchtopmanpo";
            this.btnsearchtopmanpo.Size = new System.Drawing.Size(100, 24);
            this.btnsearchtopmanpo.TabIndex = 25;
            this.btnsearchtopmanpo.Text = "SEARCH";
            this.btnsearchtopmanpo.UseVisualStyleBackColor = true;
            this.btnsearchtopmanpo.Click += new System.EventHandler(this.btnsearchtopmanpo_Click);
            // 
            // txtcuttingpo
            // 
            this.txtcuttingpo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcuttingpo.Location = new System.Drawing.Point(15, 14);
            this.txtcuttingpo.Name = "txtcuttingpo";
            this.txtcuttingpo.Size = new System.Drawing.Size(192, 20);
            this.txtcuttingpo.TabIndex = 26;
            this.txtcuttingpo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtcuttingpo_KeyDown);
            // 
            // GVTOPMANDROP
            // 
            this.GVTOPMANDROP.AllowUserToAddRows = false;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVTOPMANDROP.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.GVTOPMANDROP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVTOPMANDROP.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn1});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GVTOPMANDROP.DefaultCellStyle = dataGridViewCellStyle8;
            this.GVTOPMANDROP.Location = new System.Drawing.Point(21, 61);
            this.GVTOPMANDROP.Name = "GVTOPMANDROP";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVTOPMANDROP.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.GVTOPMANDROP.Size = new System.Drawing.Size(1160, 120);
            this.GVTOPMANDROP.TabIndex = 31;
            this.GVTOPMANDROP.CurrentCellDirtyStateChanged += new System.EventHandler(this.GVTOPMANDROP_CurrentCellDirtyStateChanged);
            this.GVTOPMANDROP.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVTOPMANDROP_CellContentClick);
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "SELECT";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(21, 203);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(712, 323);
            this.dataGridView1.TabIndex = 32;
            this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(748, 203);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(137, 42);
            this.btnupdate.TabIndex = 33;
            this.btnupdate.Text = "&Update Cutting Report";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // ADDCUTTINGREPORT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1227, 538);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.GVTOPMANDROP);
            this.Controls.Add(this.btnsearchtopmanpo);
            this.Controls.Add(this.txtcuttingpo);
            this.Name = "ADDCUTTINGREPORT";
            this.Text = "ADDCUTTINGREPORT";
            ((System.ComponentModel.ISupportInitialize)(this.GVTOPMANDROP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnsearchtopmanpo;
        private System.Windows.Forms.TextBox txtcuttingpo;
        private System.Windows.Forms.DataGridView GVTOPMANDROP;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnupdate;
    }
}