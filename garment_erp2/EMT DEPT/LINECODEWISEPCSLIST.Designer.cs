namespace garment_erp2.EMT_DEPT
{
    partial class LINECODEWISEPCSLIST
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.okButton = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.TXTLINENUMBER = new System.Windows.Forms.TextBox();
            this.gvemtstocklist = new System.Windows.Forms.DataGridView();
            this.btnShowAllLineCode = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.TXTPHYQTY = new System.Windows.Forms.TextBox();
            this.TXTONTHEWAYQTY = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.TXTAVAILABELQTY = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.TXTBOOKQTY = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvemtstocklist)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightSkyBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.TXTBOOKQTY);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.TXTAVAILABELQTY);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.TXTONTHEWAYQTY);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.TXTPHYQTY);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnShowAllLineCode);
            this.panel1.Controls.Add(this.okButton);
            this.panel1.Controls.Add(this.btnPrint);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.TXTLINENUMBER);
            this.panel1.Controls.Add(this.gvemtstocklist);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1262, 656);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // okButton
            // 
            this.okButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.okButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.okButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.okButton.ForeColor = System.Drawing.Color.Firebrick;
            this.okButton.Location = new System.Drawing.Point(1047, 3);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(202, 105);
            this.okButton.TabIndex = 309;
            this.okButton.Text = "MAIN MENU";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Location = new System.Drawing.Point(894, 3);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(147, 54);
            this.btnPrint.TabIndex = 303;
            this.btnPrint.Text = "&PRINT";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(12, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 15);
            this.label2.TabIndex = 305;
            this.label2.Text = "LINE NO:";
            // 
            // TXTLINENUMBER
            // 
            this.TXTLINENUMBER.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTLINENUMBER.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTLINENUMBER.Location = new System.Drawing.Point(100, 11);
            this.TXTLINENUMBER.Name = "TXTLINENUMBER";
            this.TXTLINENUMBER.Size = new System.Drawing.Size(230, 24);
            this.TXTLINENUMBER.TabIndex = 304;
            this.TXTLINENUMBER.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXTLINENUMBER_KeyDown);
            // 
            // gvemtstocklist
            // 
            this.gvemtstocklist.AllowUserToAddRows = false;
            this.gvemtstocklist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvemtstocklist.DefaultCellStyle = dataGridViewCellStyle7;
            this.gvemtstocklist.Location = new System.Drawing.Point(11, 63);
            this.gvemtstocklist.Name = "gvemtstocklist";
            this.gvemtstocklist.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.gvemtstocklist.RowHeadersWidth = 70;
            this.gvemtstocklist.Size = new System.Drawing.Size(1030, 580);
            this.gvemtstocklist.TabIndex = 306;
            this.gvemtstocklist.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvemtstocklist_RowPostPaint);
            // 
            // btnShowAllLineCode
            // 
            this.btnShowAllLineCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnShowAllLineCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowAllLineCode.Location = new System.Drawing.Point(441, 3);
            this.btnShowAllLineCode.Name = "btnShowAllLineCode";
            this.btnShowAllLineCode.Size = new System.Drawing.Size(185, 54);
            this.btnShowAllLineCode.TabIndex = 310;
            this.btnShowAllLineCode.Text = "&Show All Linecode";
            this.btnShowAllLineCode.UseVisualStyleBackColor = false;
            this.btnShowAllLineCode.Click += new System.EventHandler(this.btnShowAllLineCode_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(1047, 130);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 15);
            this.label1.TabIndex = 311;
            this.label1.Text = "PHYSICAL QTY";
            // 
            // TXTPHYQTY
            // 
            this.TXTPHYQTY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTPHYQTY.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTPHYQTY.Location = new System.Drawing.Point(1164, 126);
            this.TXTPHYQTY.Name = "TXTPHYQTY";
            this.TXTPHYQTY.ReadOnly = true;
            this.TXTPHYQTY.Size = new System.Drawing.Size(85, 24);
            this.TXTPHYQTY.TabIndex = 312;
            // 
            // TXTONTHEWAYQTY
            // 
            this.TXTONTHEWAYQTY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTONTHEWAYQTY.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTONTHEWAYQTY.Location = new System.Drawing.Point(1164, 166);
            this.TXTONTHEWAYQTY.Name = "TXTONTHEWAYQTY";
            this.TXTONTHEWAYQTY.ReadOnly = true;
            this.TXTONTHEWAYQTY.Size = new System.Drawing.Size(85, 24);
            this.TXTONTHEWAYQTY.TabIndex = 314;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(1047, 171);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(113, 15);
            this.label3.TabIndex = 313;
            this.label3.Text = "ONTHE WAY QTY";
            // 
            // TXTAVAILABELQTY
            // 
            this.TXTAVAILABELQTY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTAVAILABELQTY.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTAVAILABELQTY.Location = new System.Drawing.Point(1164, 245);
            this.TXTAVAILABELQTY.Name = "TXTAVAILABELQTY";
            this.TXTAVAILABELQTY.ReadOnly = true;
            this.TXTAVAILABELQTY.Size = new System.Drawing.Size(85, 24);
            this.TXTAVAILABELQTY.TabIndex = 316;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(1047, 249);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 15);
            this.label4.TabIndex = 315;
            this.label4.Text = "AVAILABLE QTY";
            // 
            // TXTBOOKQTY
            // 
            this.TXTBOOKQTY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTBOOKQTY.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTBOOKQTY.Location = new System.Drawing.Point(1164, 205);
            this.TXTBOOKQTY.Name = "TXTBOOKQTY";
            this.TXTBOOKQTY.ReadOnly = true;
            this.TXTBOOKQTY.Size = new System.Drawing.Size(85, 24);
            this.TXTBOOKQTY.TabIndex = 318;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(1047, 208);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 15);
            this.label5.TabIndex = 317;
            this.label5.Text = "BOOK QTY";
            // 
            // LINECODEWISEPCSLIST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 656);
            this.Controls.Add(this.panel1);
            this.Name = "LINECODEWISEPCSLIST";
            this.Text = "LINECODEWISEPCSLIST";
            this.Load += new System.EventHandler(this.LINECODEWISEPCSLIST_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvemtstocklist)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TXTLINENUMBER;
        private System.Windows.Forms.DataGridView gvemtstocklist;
        private System.Windows.Forms.Button btnShowAllLineCode;
        private System.Windows.Forms.TextBox TXTONTHEWAYQTY;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TXTPHYQTY;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TXTAVAILABELQTY;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TXTBOOKQTY;
        private System.Windows.Forms.Label label5;

    }
}