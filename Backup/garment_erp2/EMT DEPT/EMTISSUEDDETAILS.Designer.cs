namespace garment_erp2.EMT_DEPT
{
    partial class EMTISSUEDDETAILS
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.gvsizechartlist = new System.Windows.Forms.DataGridView();
            this.gvemtissuedlist = new System.Windows.Forms.DataGridView();
            this.TXTBUYERSTYLENAME = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsizechartlist)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvemtissuedlist)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.gvemtissuedlist);
            this.panel1.Controls.Add(this.TXTBUYERSTYLENAME);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1326, 677);
            this.panel1.TabIndex = 3;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.gvsizechartlist);
            this.panel2.Location = new System.Drawing.Point(1079, 81);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(235, 574);
            this.panel2.TabIndex = 298;
            // 
            // gvsizechartlist
            // 
            this.gvsizechartlist.AllowUserToAddRows = false;
            this.gvsizechartlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvsizechartlist.DefaultCellStyle = dataGridViewCellStyle6;
            this.gvsizechartlist.Location = new System.Drawing.Point(3, 3);
            this.gvsizechartlist.Name = "gvsizechartlist";
            this.gvsizechartlist.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.gvsizechartlist.RowHeadersWidth = 70;
            this.gvsizechartlist.Size = new System.Drawing.Size(223, 564);
            this.gvsizechartlist.TabIndex = 289;
            this.gvsizechartlist.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvsizechartlist_RowPostPaint);
            // 
            // gvemtissuedlist
            // 
            this.gvemtissuedlist.AllowUserToAddRows = false;
            this.gvemtissuedlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvemtissuedlist.DefaultCellStyle = dataGridViewCellStyle5;
            this.gvemtissuedlist.Location = new System.Drawing.Point(11, 81);
            this.gvemtissuedlist.Name = "gvemtissuedlist";
            this.gvemtissuedlist.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.gvemtissuedlist.RowHeadersWidth = 70;
            this.gvemtissuedlist.Size = new System.Drawing.Size(1061, 574);
            this.gvemtissuedlist.TabIndex = 288;
            this.gvemtissuedlist.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvemtissuedlist_RowPostPaint);
            this.gvemtissuedlist.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvemtissuedlist_CellClick);
            this.gvemtissuedlist.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvemtissuedlist_CellContentClick);
            // 
            // TXTBUYERSTYLENAME
            // 
            this.TXTBUYERSTYLENAME.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTBUYERSTYLENAME.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTBUYERSTYLENAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTBUYERSTYLENAME.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTBUYERSTYLENAME.Location = new System.Drawing.Point(186, 13);
            this.TXTBUYERSTYLENAME.Name = "TXTBUYERSTYLENAME";
            this.TXTBUYERSTYLENAME.Size = new System.Drawing.Size(303, 38);
            this.TXTBUYERSTYLENAME.TabIndex = 297;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(11, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(158, 35);
            this.label3.TabIndex = 296;
            this.label3.Text = "LINE NO :";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Olive;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Location = new System.Drawing.Point(1178, 13);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(128, 40);
            this.button1.TabIndex = 296;
            this.button1.Text = "&Main Menu";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // EMTISSUEDDETAILS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1326, 677);
            this.Controls.Add(this.panel1);
            this.Name = "EMTISSUEDDETAILS";
            this.Text = "EMTISSUEDDETAILS";
            this.Load += new System.EventHandler(this.EMTISSUEDDETAILS_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvsizechartlist)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvemtissuedlist)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvemtissuedlist;
        private System.Windows.Forms.TextBox TXTBUYERSTYLENAME;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView gvsizechartlist;
        private System.Windows.Forms.Button button1;
    }
}