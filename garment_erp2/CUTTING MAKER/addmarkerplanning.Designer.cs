namespace garment_erp2.CUTTING_SECTION
{
    partial class addmarkerplanning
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtpono = new System.Windows.Forms.TextBox();
            this.btnsearchpono = new System.Windows.Forms.Button();
            this.gvpowiseqty = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.CHKSELECT = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.txtmarkerlength = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label5 = new System.Windows.Forms.Label();
            this.lblconsuptionperpc = new System.Windows.Forms.Label();
            this.lbltotalfabricqty = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btncreatelayer = new System.Windows.Forms.Button();
            this.txtration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chkrationqty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpowiseqty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btncreatelayer);
            this.panel1.Controls.Add(this.lbltotalfabricqty);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.lblconsuptionperpc);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.txtmarkerlength);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.gvpowiseqty);
            this.panel1.Controls.Add(this.txtpono);
            this.panel1.Controls.Add(this.btnsearchpono);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1310, 584);
            this.panel1.TabIndex = 0;
            // 
            // txtpono
            // 
            this.txtpono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpono.Location = new System.Drawing.Point(11, 34);
            this.txtpono.Name = "txtpono";
            this.txtpono.Size = new System.Drawing.Size(210, 20);
            this.txtpono.TabIndex = 275;
            this.txtpono.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpono_KeyDown);
            // 
            // btnsearchpono
            // 
            this.btnsearchpono.BackColor = System.Drawing.Color.White;
            this.btnsearchpono.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearchpono.ForeColor = System.Drawing.Color.Blue;
            this.btnsearchpono.Location = new System.Drawing.Point(227, 32);
            this.btnsearchpono.Name = "btnsearchpono";
            this.btnsearchpono.Size = new System.Drawing.Size(74, 26);
            this.btnsearchpono.TabIndex = 274;
            this.btnsearchpono.Text = "&Search";
            this.btnsearchpono.UseVisualStyleBackColor = false;
            this.btnsearchpono.Click += new System.EventHandler(this.btnsearchpono_Click);
            // 
            // gvpowiseqty
            // 
            this.gvpowiseqty.AllowUserToAddRows = false;
            this.gvpowiseqty.AllowUserToDeleteRows = false;
            this.gvpowiseqty.AllowUserToOrderColumns = true;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvpowiseqty.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.gvpowiseqty.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvpowiseqty.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CHKSELECT,
            this.txtration,
            this.chkrationqty});
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvpowiseqty.DefaultCellStyle = dataGridViewCellStyle11;
            this.gvpowiseqty.Location = new System.Drawing.Point(11, 66);
            this.gvpowiseqty.Name = "gvpowiseqty";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvpowiseqty.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.gvpowiseqty.Size = new System.Drawing.Size(531, 489);
            this.gvpowiseqty.TabIndex = 280;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Location = new System.Drawing.Point(11, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(210, 15);
            this.label4.TabIndex = 281;
            this.label4.Text = "PO WISE QTY SIZE BREAK DOWN LIST";
            // 
            // CHKSELECT
            // 
            this.CHKSELECT.HeaderText = "SELECT";
            this.CHKSELECT.Name = "CHKSELECT";
            // 
            // txtmarkerlength
            // 
            this.txtmarkerlength.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmarkerlength.Location = new System.Drawing.Point(565, 37);
            this.txtmarkerlength.Name = "txtmarkerlength";
            this.txtmarkerlength.Size = new System.Drawing.Size(109, 20);
            this.txtmarkerlength.TabIndex = 287;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Location = new System.Drawing.Point(565, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 15);
            this.label3.TabIndex = 286;
            this.label3.Text = "MARKER LENGTH :";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn1});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridView1.Location = new System.Drawing.Point(565, 75);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dataGridView1.Size = new System.Drawing.Size(586, 481);
            this.dataGridView1.TabIndex = 288;
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.HeaderText = "SELECT";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            this.dataGridViewCheckBoxColumn1.ReadOnly = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Location = new System.Drawing.Point(1167, 96);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(122, 15);
            this.label5.TabIndex = 289;
            this.label5.Text = "CONSUPTION PER PC";
            // 
            // lblconsuptionperpc
            // 
            this.lblconsuptionperpc.AutoSize = true;
            this.lblconsuptionperpc.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblconsuptionperpc.Location = new System.Drawing.Point(1167, 135);
            this.lblconsuptionperpc.Name = "lblconsuptionperpc";
            this.lblconsuptionperpc.Size = new System.Drawing.Size(15, 15);
            this.lblconsuptionperpc.TabIndex = 290;
            this.lblconsuptionperpc.Text = "0";
            // 
            // lbltotalfabricqty
            // 
            this.lbltotalfabricqty.AutoSize = true;
            this.lbltotalfabricqty.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbltotalfabricqty.Location = new System.Drawing.Point(1167, 222);
            this.lbltotalfabricqty.Name = "lbltotalfabricqty";
            this.lbltotalfabricqty.Size = new System.Drawing.Size(15, 15);
            this.lbltotalfabricqty.TabIndex = 292;
            this.lbltotalfabricqty.Text = "0";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Location = new System.Drawing.Point(1167, 183);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(113, 15);
            this.label7.TabIndex = 291;
            this.label7.Text = "TOTAL FABRIC QTY:";
            // 
            // btncreatelayer
            // 
            this.btncreatelayer.BackColor = System.Drawing.Color.White;
            this.btncreatelayer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncreatelayer.ForeColor = System.Drawing.Color.Blue;
            this.btncreatelayer.Location = new System.Drawing.Point(419, 34);
            this.btncreatelayer.Name = "btncreatelayer";
            this.btncreatelayer.Size = new System.Drawing.Size(122, 26);
            this.btncreatelayer.TabIndex = 293;
            this.btncreatelayer.Text = "&Create Layer";
            this.btncreatelayer.UseVisualStyleBackColor = false;
            this.btncreatelayer.Click += new System.EventHandler(this.btncreatelayer_Click);
            // 
            // txtration
            // 
            this.txtration.HeaderText = "Ration";
            this.txtration.Name = "txtration";
            // 
            // chkrationqty
            // 
            this.chkrationqty.HeaderText = "RationQty";
            this.chkrationqty.Name = "chkrationqty";
            // 
            // addmarkerplanning
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1310, 584);
            this.Controls.Add(this.panel1);
            this.Name = "addmarkerplanning";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MARKER PLANNING ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.addmarkerplanning_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpowiseqty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtpono;
        private System.Windows.Forms.Button btnsearchpono;
        private System.Windows.Forms.DataGridView gvpowiseqty;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridViewCheckBoxColumn CHKSELECT;
        private System.Windows.Forms.TextBox txtmarkerlength;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblconsuptionperpc;
        private System.Windows.Forms.Label lbltotalfabricqty;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btncreatelayer;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtration;
        private System.Windows.Forms.DataGridViewTextBoxColumn chkrationqty;
    }
}