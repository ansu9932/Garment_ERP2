namespace garment_erp2.PACKING_DEPT
{
    partial class GENERATEPACKINGLIST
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtpo_marker = new System.Windows.Forms.TextBox();
            this.button4 = new System.Windows.Forms.Button();
            this.GVTOPMANDROP = new System.Windows.Forms.DataGridView();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnupdate = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.ddlpacktype = new System.Windows.Forms.ComboBox();
            this.TXTPACKQTY = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.gvpksummaryreport = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.GVTOPMANDROP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvpksummaryreport)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 23;
            this.label1.Text = "PO NO :";
            // 
            // txtpo_marker
            // 
            this.txtpo_marker.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpo_marker.Location = new System.Drawing.Point(63, 12);
            this.txtpo_marker.Name = "txtpo_marker";
            this.txtpo_marker.Size = new System.Drawing.Size(192, 20);
            this.txtpo_marker.TabIndex = 22;
            this.txtpo_marker.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpo_marker_KeyDown);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(269, 10);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(78, 27);
            this.button4.TabIndex = 21;
            this.button4.Text = "SEARCH";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // GVTOPMANDROP
            // 
            this.GVTOPMANDROP.AllowUserToAddRows = false;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVTOPMANDROP.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.GVTOPMANDROP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVTOPMANDROP.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn1});
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GVTOPMANDROP.DefaultCellStyle = dataGridViewCellStyle11;
            this.GVTOPMANDROP.Location = new System.Drawing.Point(13, 47);
            this.GVTOPMANDROP.Name = "GVTOPMANDROP";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVTOPMANDROP.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.GVTOPMANDROP.Size = new System.Drawing.Size(1272, 120);
            this.GVTOPMANDROP.TabIndex = 32;
            this.GVTOPMANDROP.CurrentCellDirtyStateChanged += new System.EventHandler(this.GVTOPMANDROP_CurrentCellDirtyStateChanged);
            this.GVTOPMANDROP.ColumnDefaultCellStyleChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.GVTOPMANDROP_ColumnDefaultCellStyleChanged);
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
            this.dataGridView1.Location = new System.Drawing.Point(11, 226);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(796, 378);
            this.dataGridView1.TabIndex = 33;
            this.dataGridView1.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dataGridView1_RowPrePaint);
            this.dataGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEndEdit);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(458, 196);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(72, 26);
            this.btnupdate.TabIndex = 34;
            this.btnupdate.Text = "&ADD";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(237, 182);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 13);
            this.label3.TabIndex = 38;
            this.label3.Text = "PACK TYPE";
            // 
            // ddlpacktype
            // 
            this.ddlpacktype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlpacktype.FormattingEnabled = true;
            this.ddlpacktype.Items.AddRange(new object[] {
            "CRN",
            "PACK"});
            this.ddlpacktype.Location = new System.Drawing.Point(238, 200);
            this.ddlpacktype.Name = "ddlpacktype";
            this.ddlpacktype.Size = new System.Drawing.Size(192, 21);
            this.ddlpacktype.TabIndex = 39;
            // 
            // TXTPACKQTY
            // 
            this.TXTPACKQTY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTPACKQTY.Location = new System.Drawing.Point(12, 200);
            this.TXTPACKQTY.Name = "TXTPACKQTY";
            this.TXTPACKQTY.Size = new System.Drawing.Size(192, 20);
            this.TXTPACKQTY.TabIndex = 35;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 182);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 13);
            this.label2.TabIndex = 36;
            this.label2.Text = "ENTER NO";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // gvpksummaryreport
            // 
            this.gvpksummaryreport.AllowUserToAddRows = false;
            this.gvpksummaryreport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvpksummaryreport.Location = new System.Drawing.Point(817, 226);
            this.gvpksummaryreport.Name = "gvpksummaryreport";
            this.gvpksummaryreport.Size = new System.Drawing.Size(468, 378);
            this.gvpksummaryreport.TabIndex = 40;
            // 
            // GENERATEPACKINGLIST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1297, 631);
            this.Controls.Add(this.gvpksummaryreport);
            this.Controls.Add(this.ddlpacktype);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TXTPACKQTY);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.GVTOPMANDROP);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtpo_marker);
            this.Controls.Add(this.button4);
            this.Name = "GENERATEPACKINGLIST";
            this.Text = "GENERATEPACKINGLIST";
            this.Load += new System.EventHandler(this.GENERATEPACKINGLIST_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GVTOPMANDROP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvpksummaryreport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtpo_marker;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DataGridView GVTOPMANDROP;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox ddlpacktype;
        private System.Windows.Forms.TextBox TXTPACKQTY;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView gvpksummaryreport;
    }
}