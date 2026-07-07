namespace garment_erp2.sample
{
    partial class onthewayreserveqty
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label59 = new System.Windows.Forms.Label();
            this.txtitemnumber = new System.Windows.Forms.TextBox();
            this.gvbom = new System.Windows.Forms.DataGridView();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridViewCheckBoxColumn2 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.TXTPURQTY = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.TXTRESERVEQTY = new System.Windows.Forms.TextBox();
            this.btnreservefromstocklist = new System.Windows.Forms.Button();
            this.txtremark = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gvbom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label59
            // 
            this.label59.AutoSize = true;
            this.label59.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label59.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label59.ForeColor = System.Drawing.Color.DarkBlue;
            this.label59.Location = new System.Drawing.Point(28, 9);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(62, 15);
            this.label59.TabIndex = 344;
            this.label59.Text = "ITEM ID:";
            // 
            // txtitemnumber
            // 
            this.txtitemnumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtitemnumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtitemnumber.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtitemnumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.txtitemnumber.Location = new System.Drawing.Point(111, 8);
            this.txtitemnumber.Name = "txtitemnumber";
            this.txtitemnumber.Size = new System.Drawing.Size(142, 23);
            this.txtitemnumber.TabIndex = 343;
            this.txtitemnumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtitemnumber_KeyDown);
            // 
            // gvbom
            // 
            this.gvbom.AllowUserToAddRows = false;
            this.gvbom.AllowUserToOrderColumns = true;
            dataGridViewCellStyle21.SelectionBackColor = System.Drawing.SystemColors.ActiveBorder;
            this.gvbom.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle21;
            this.gvbom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvbom.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn1});
            this.gvbom.Location = new System.Drawing.Point(31, 48);
            this.gvbom.Name = "gvbom";
            this.gvbom.Size = new System.Drawing.Size(1184, 168);
            this.gvbom.TabIndex = 345;
            this.gvbom.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvbom_CurrentCellDirtyStateChanged);
            this.gvbom.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvbom_CellContentClick);
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "SELECT";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            this.dataGridViewCheckBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            dataGridViewCellStyle22.SelectionBackColor = System.Drawing.SystemColors.ActiveBorder;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle22;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn2});
            this.dataGridView1.Location = new System.Drawing.Point(31, 291);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1184, 225);
            this.dataGridView1.TabIndex = 348;
            this.dataGridView1.CurrentCellDirtyStateChanged += new System.EventHandler(this.dataGridView1_CurrentCellDirtyStateChanged);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // dataGridViewCheckBoxColumn2
            // 
            this.dataGridViewCheckBoxColumn2.Frozen = true;
            this.dataGridViewCheckBoxColumn2.HeaderText = "SELECT";
            this.dataGridViewCheckBoxColumn2.Name = "dataGridViewCheckBoxColumn2";
            this.dataGridViewCheckBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(380, 222);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 15);
            this.label2.TabIndex = 350;
            this.label2.Text = "PUR QTY:";
            // 
            // TXTPURQTY
            // 
            this.TXTPURQTY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.TXTPURQTY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTPURQTY.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTPURQTY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.TXTPURQTY.Location = new System.Drawing.Point(456, 222);
            this.TXTPURQTY.Name = "TXTPURQTY";
            this.TXTPURQTY.Size = new System.Drawing.Size(142, 23);
            this.TXTPURQTY.TabIndex = 349;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(345, 258);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 15);
            this.label3.TabIndex = 352;
            this.label3.Text = "RESERVE QTY:";
            // 
            // TXTRESERVEQTY
            // 
            this.TXTRESERVEQTY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.TXTRESERVEQTY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTRESERVEQTY.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTRESERVEQTY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.TXTRESERVEQTY.Location = new System.Drawing.Point(456, 257);
            this.TXTRESERVEQTY.Name = "TXTRESERVEQTY";
            this.TXTRESERVEQTY.Size = new System.Drawing.Size(142, 23);
            this.TXTRESERVEQTY.TabIndex = 351;
            // 
            // btnreservefromstocklist
            // 
            this.btnreservefromstocklist.BackColor = System.Drawing.Color.Tan;
            this.btnreservefromstocklist.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnreservefromstocklist.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnreservefromstocklist.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnreservefromstocklist.ForeColor = System.Drawing.Color.Maroon;
            this.btnreservefromstocklist.Location = new System.Drawing.Point(1107, 223);
            this.btnreservefromstocklist.Name = "btnreservefromstocklist";
            this.btnreservefromstocklist.Size = new System.Drawing.Size(87, 28);
            this.btnreservefromstocklist.TabIndex = 353;
            this.btnreservefromstocklist.Text = "&RESERVE ";
            this.btnreservefromstocklist.UseVisualStyleBackColor = false;
            this.btnreservefromstocklist.Click += new System.EventHandler(this.btnreservefromstocklist_Click);
            // 
            // txtremark
            // 
            this.txtremark.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtremark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtremark.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtremark.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.txtremark.Location = new System.Drawing.Point(692, 222);
            this.txtremark.Multiline = true;
            this.txtremark.Name = "txtremark";
            this.txtremark.Size = new System.Drawing.Size(409, 57);
            this.txtremark.TabIndex = 354;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(617, 223);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 15);
            this.label4.TabIndex = 355;
            this.label4.Text = "REMARK:";
            // 
            // onthewayreserveqty
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1227, 528);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtremark);
            this.Controls.Add(this.btnreservefromstocklist);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TXTRESERVEQTY);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TXTPURQTY);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.gvbom);
            this.Controls.Add(this.label59);
            this.Controls.Add(this.txtitemnumber);
            this.Name = "onthewayreserveqty";
            this.Text = "ON THE WAY RESERVE QTY";
            this.Load += new System.EventHandler(this.onthewayreserveqty_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvbom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label59;
        private System.Windows.Forms.TextBox txtitemnumber;
        private System.Windows.Forms.DataGridView gvbom;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TXTPURQTY;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TXTRESERVEQTY;
        private System.Windows.Forms.Button btnreservefromstocklist;
        private System.Windows.Forms.TextBox txtremark;
        private System.Windows.Forms.Label label4;
    }
}