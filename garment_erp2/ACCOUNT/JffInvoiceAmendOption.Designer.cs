namespace garment_erp2.ACCOUNT
{
    partial class JffInvoiceAmendOption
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
            this.panel6 = new System.Windows.Forms.Panel();
            this.txtinvoiceno = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txtttamt = new System.Windows.Forms.TextBox();
            this.label39 = new System.Windows.Forms.Label();
            this.gvjffgoods = new System.Windows.Forms.DataGridView();
            this.txtamountinword = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.TXTTOTALVOLUMN = new System.Windows.Forms.TextBox();
            this.label35 = new System.Windows.Forms.Label();
            this.txtttlnw = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txttotalgw = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.txtttlpack = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.btnsave = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel6.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvjffgoods)).BeginInit();
            this.SuspendLayout();
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel6.Controls.Add(this.btnsave);
            this.panel6.Controls.Add(this.txtinvoiceno);
            this.panel6.Controls.Add(this.panel3);
            this.panel6.Controls.Add(this.label15);
            this.panel6.Controls.Add(this.label3);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel6.Location = new System.Drawing.Point(0, 0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1282, 665);
            this.panel6.TabIndex = 5;
            // 
            // txtinvoiceno
            // 
            this.txtinvoiceno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtinvoiceno.Location = new System.Drawing.Point(109, 57);
            this.txtinvoiceno.Name = "txtinvoiceno";
            this.txtinvoiceno.Size = new System.Drawing.Size(185, 20);
            this.txtinvoiceno.TabIndex = 376;
            this.txtinvoiceno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtinvoiceno_KeyDown);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.txtttamt);
            this.panel3.Controls.Add(this.label39);
            this.panel3.Controls.Add(this.gvjffgoods);
            this.panel3.Controls.Add(this.txtamountinword);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.TXTTOTALVOLUMN);
            this.panel3.Controls.Add(this.label35);
            this.panel3.Controls.Add(this.txtttlnw);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.txttotalgw);
            this.panel3.Controls.Add(this.label30);
            this.panel3.Controls.Add(this.txtttlpack);
            this.panel3.Controls.Add(this.label28);
            this.panel3.Location = new System.Drawing.Point(13, 144);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1250, 480);
            this.panel3.TabIndex = 370;
            // 
            // txtttamt
            // 
            this.txtttamt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtttamt.Location = new System.Drawing.Point(800, 26);
            this.txtttamt.Name = "txtttamt";
            this.txtttamt.Size = new System.Drawing.Size(138, 20);
            this.txtttamt.TabIndex = 407;
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label39.Location = new System.Drawing.Point(798, 8);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(85, 15);
            this.label39.TabIndex = 406;
            this.label39.Text = "TOTAL AMT:";
            // 
            // gvjffgoods
            // 
            this.gvjffgoods.AllowUserToAddRows = false;
            this.gvjffgoods.AllowUserToDeleteRows = false;
            this.gvjffgoods.AllowUserToOrderColumns = true;
            this.gvjffgoods.BackgroundColor = System.Drawing.SystemColors.ControlDark;
            this.gvjffgoods.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvjffgoods.Location = new System.Drawing.Point(14, 52);
            this.gvjffgoods.Name = "gvjffgoods";
            this.gvjffgoods.ReadOnly = true;
            this.gvjffgoods.Size = new System.Drawing.Size(1210, 342);
            this.gvjffgoods.TabIndex = 398;
            this.gvjffgoods.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvjffgoods_CellClick);
            this.gvjffgoods.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvjffgoods_RowPostPaint);
            // 
            // txtamountinword
            // 
            this.txtamountinword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtamountinword.Enabled = false;
            this.txtamountinword.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtamountinword.ForeColor = System.Drawing.Color.Blue;
            this.txtamountinword.Location = new System.Drawing.Point(14, 427);
            this.txtamountinword.Name = "txtamountinword";
            this.txtamountinword.Size = new System.Drawing.Size(1210, 23);
            this.txtamountinword.TabIndex = 397;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(11, 409);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(137, 15);
            this.label4.TabIndex = 396;
            this.label4.Text = "AMOUNT IN WORD :";
            // 
            // TXTTOTALVOLUMN
            // 
            this.TXTTOTALVOLUMN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTTOTALVOLUMN.Location = new System.Drawing.Point(159, 26);
            this.TXTTOTALVOLUMN.Name = "TXTTOTALVOLUMN";
            this.TXTTOTALVOLUMN.Size = new System.Drawing.Size(121, 20);
            this.TXTTOTALVOLUMN.TabIndex = 395;
            this.TXTTOTALVOLUMN.Text = "0";
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label35.Location = new System.Drawing.Point(156, 8);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(69, 15);
            this.label35.TabIndex = 394;
            this.label35.Text = "VOLUMN:";
            // 
            // txtttlnw
            // 
            this.txtttlnw.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtttlnw.Location = new System.Drawing.Point(487, 26);
            this.txtttlnw.Name = "txtttlnw";
            this.txtttlnw.Size = new System.Drawing.Size(76, 20);
            this.txtttlnw.TabIndex = 391;
            this.txtttlnw.Text = "0";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(484, 8);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(79, 15);
            this.label12.TabIndex = 390;
            this.label12.Text = "TOTAL NW:";
            // 
            // txttotalgw
            // 
            this.txttotalgw.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttotalgw.Location = new System.Drawing.Point(402, 26);
            this.txttotalgw.Name = "txttotalgw";
            this.txttotalgw.Size = new System.Drawing.Size(76, 20);
            this.txttotalgw.TabIndex = 383;
            this.txttotalgw.Text = "0";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.Location = new System.Drawing.Point(399, 8);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(79, 15);
            this.label30.TabIndex = 382;
            this.label30.Text = "TOTAL GW:";
            // 
            // txtttlpack
            // 
            this.txtttlpack.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtttlpack.Location = new System.Drawing.Point(665, 26);
            this.txtttlpack.Name = "txtttlpack";
            this.txtttlpack.Size = new System.Drawing.Size(116, 20);
            this.txtttlpack.TabIndex = 381;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(662, 8);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(92, 15);
            this.label28.TabIndex = 380;
            this.label28.Text = "TOTAL PACK:";
            // 
            // btnsave
            // 
            this.btnsave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnsave.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsave.ForeColor = System.Drawing.Color.Black;
            this.btnsave.Location = new System.Drawing.Point(1046, 57);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(192, 65);
            this.btnsave.TabIndex = 1;
            this.btnsave.Text = "Save";
            this.btnsave.UseVisualStyleBackColor = false;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label15.Font = new System.Drawing.Font("Times New Roman", 24.75F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Blue;
            this.label15.Location = new System.Drawing.Point(475, 4);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(475, 39);
            this.label15.TabIndex = 350;
            this.label15.Text = "JFF INVOICE AMEND OPTION ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 57);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 15);
            this.label3.TabIndex = 294;
            this.label3.Text = "INVOICE NO :";
            // 
            // JffInvoiceAmendOption
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1282, 665);
            this.Controls.Add(this.panel6);
            this.Name = "JffInvoiceAmendOption";
            this.Text = "JffInvoiceAmendOption";
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvjffgoods)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.TextBox txtinvoiceno;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtttamt;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.DataGridView gvjffgoods;
        private System.Windows.Forms.TextBox txtamountinword;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TXTTOTALVOLUMN;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.TextBox txtttlnw;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txttotalgw;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.TextBox txtttlpack;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label3;
    }
}