namespace garment_erp2.sample
{
    partial class samplerequisionlist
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
            this.gvsmplerequision = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtsmpleid = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnsearch = new System.Windows.Forms.Button();
            this.TXTETNO = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtetfno = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.chkSelectRequision = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gvsmplerequision)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // gvsmplerequision
            // 
            this.gvsmplerequision.AllowUserToAddRows = false;
            this.gvsmplerequision.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvsmplerequision.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkSelectRequision});
            this.gvsmplerequision.Location = new System.Drawing.Point(23, 189);
            this.gvsmplerequision.Name = "gvsmplerequision";
            this.gvsmplerequision.Size = new System.Drawing.Size(1269, 392);
            this.gvsmplerequision.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.txtsmpleid);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.btnclear);
            this.panel2.Controls.Add(this.btnsearch);
            this.panel2.Controls.Add(this.TXTETNO);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.txtetfno);
            this.panel2.Controls.Add(this.label26);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(23, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1269, 171);
            this.panel2.TabIndex = 148;
            // 
            // txtsmpleid
            // 
            this.txtsmpleid.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtsmpleid.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtsmpleid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsmpleid.Location = new System.Drawing.Point(126, 110);
            this.txtsmpleid.Name = "txtsmpleid";
            this.txtsmpleid.Size = new System.Drawing.Size(139, 20);
            this.txtsmpleid.TabIndex = 254;
            this.txtsmpleid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsmpleid_KeyDown);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(7, 110);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(84, 15);
            this.label13.TabIndex = 253;
            this.label13.Text = "SAMPLE ID:";
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.White;
            this.btnclear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnclear.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnclear.Location = new System.Drawing.Point(359, 106);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(72, 25);
            this.btnclear.TabIndex = 233;
            this.btnclear.Text = "&PRINT";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.White;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnsearch.Location = new System.Drawing.Point(271, 106);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(72, 25);
            this.btnsearch.TabIndex = 232;
            this.btnsearch.Text = "&SEARCH";
            this.btnsearch.UseVisualStyleBackColor = false;
            // 
            // TXTETNO
            // 
            this.TXTETNO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTETNO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTETNO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTETNO.Location = new System.Drawing.Point(126, 78);
            this.TXTETNO.Name = "TXTETNO";
            this.TXTETNO.Size = new System.Drawing.Size(139, 20);
            this.TXTETNO.TabIndex = 225;
            this.TXTETNO.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXTETNO_KeyDown);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(7, 78);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(56, 15);
            this.label9.TabIndex = 224;
            this.label9.Text = "ET NO :";
            // 
            // txtetfno
            // 
            this.txtetfno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtetfno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtetfno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtetfno.Location = new System.Drawing.Point(126, 47);
            this.txtetfno.Name = "txtetfno";
            this.txtetfno.Size = new System.Drawing.Size(139, 20);
            this.txtetfno.TabIndex = 212;
            this.txtetfno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtetfno_KeyDown);
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(5, 47);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(56, 15);
            this.label26.TabIndex = 211;
            this.label26.Text = "ETF NO";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(8, 5);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(285, 17);
            this.label4.TabIndex = 51;
            this.label4.Text = "SEARCH SAMPLE REQUISION SHEET LIST";
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // chkSelectRequision
            // 
            this.chkSelectRequision.Frozen = true;
            this.chkSelectRequision.HeaderText = "Select";
            this.chkSelectRequision.Name = "chkSelectRequision";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.Location = new System.Drawing.Point(313, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(72, 25);
            this.button1.TabIndex = 255;
            this.button1.Text = "&Refresh";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // samplerequisionlist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1304, 586);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.gvsmplerequision);
            this.Name = "samplerequisionlist";
            this.Text = "SAMPLE REQUISION LIST";
            this.Load += new System.EventHandler(this.samplerequisionlist_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvsmplerequision)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gvsmplerequision;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkSelectRequision;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtsmpleid;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.TextBox TXTETNO;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtetfno;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
    }
}