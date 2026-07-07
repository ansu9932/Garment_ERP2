namespace garment_erp2.sample
{
    partial class Requestchangegmtvaluebyinvoice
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
            this.txtinvoiceno = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.gvinvoicelist = new System.Windows.Forms.DataGridView();
            this.txtnewgarmentvalue = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtreason = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnrequest = new System.Windows.Forms.Button();
            this.lblhitid = new System.Windows.Forms.Label();
            this.TXTOLDGMTVALUE = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblpoid = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvinvoicelist)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblpoid);
            this.panel1.Controls.Add(this.TXTOLDGMTVALUE);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.lblhitid);
            this.panel1.Controls.Add(this.btnrequest);
            this.panel1.Controls.Add(this.txtreason);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtnewgarmentvalue);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.gvinvoicelist);
            this.panel1.Controls.Add(this.txtinvoiceno);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1296, 571);
            this.panel1.TabIndex = 0;
            // 
            // txtinvoiceno
            // 
            this.txtinvoiceno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtinvoiceno.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtinvoiceno.Location = new System.Drawing.Point(24, 26);
            this.txtinvoiceno.Name = "txtinvoiceno";
            this.txtinvoiceno.Size = new System.Drawing.Size(297, 23);
            this.txtinvoiceno.TabIndex = 369;
            this.txtinvoiceno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtinvoiceno_KeyDown);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(21, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(93, 15);
            this.label5.TabIndex = 368;
            this.label5.Text = "INVOICE NO :";
            // 
            // gvinvoicelist
            // 
            this.gvinvoicelist.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvinvoicelist.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gvinvoicelist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvinvoicelist.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvinvoicelist.Location = new System.Drawing.Point(24, 72);
            this.gvinvoicelist.Name = "gvinvoicelist";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvinvoicelist.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gvinvoicelist.Size = new System.Drawing.Size(979, 486);
            this.gvinvoicelist.TabIndex = 371;
            this.gvinvoicelist.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvinvoicelist_CellClick);
            // 
            // txtnewgarmentvalue
            // 
            this.txtnewgarmentvalue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnewgarmentvalue.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnewgarmentvalue.Location = new System.Drawing.Point(1159, 106);
            this.txtnewgarmentvalue.Name = "txtnewgarmentvalue";
            this.txtnewgarmentvalue.Size = new System.Drawing.Size(88, 23);
            this.txtnewgarmentvalue.TabIndex = 373;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1156, 79);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 15);
            this.label1.TabIndex = 372;
            this.label1.Text = "NEW PRICE :";
            // 
            // txtreason
            // 
            this.txtreason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtreason.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtreason.Location = new System.Drawing.Point(1018, 198);
            this.txtreason.Multiline = true;
            this.txtreason.Name = "txtreason";
            this.txtreason.Size = new System.Drawing.Size(245, 155);
            this.txtreason.TabIndex = 375;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1015, 164);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 15);
            this.label2.TabIndex = 374;
            this.label2.Text = "REASON  :";
            // 
            // btnrequest
            // 
            this.btnrequest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnrequest.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnrequest.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnrequest.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnrequest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnrequest.Location = new System.Drawing.Point(1018, 372);
            this.btnrequest.Name = "btnrequest";
            this.btnrequest.Size = new System.Drawing.Size(245, 45);
            this.btnrequest.TabIndex = 376;
            this.btnrequest.Text = "Request To Approval";
            this.btnrequest.UseVisualStyleBackColor = false;
            this.btnrequest.Click += new System.EventHandler(this.btnrequest_Click);
            // 
            // lblhitid
            // 
            this.lblhitid.AutoSize = true;
            this.lblhitid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblhitid.Location = new System.Drawing.Point(1061, 27);
            this.lblhitid.Name = "lblhitid";
            this.lblhitid.Size = new System.Drawing.Size(15, 15);
            this.lblhitid.TabIndex = 377;
            this.lblhitid.Text = "0";
            // 
            // TXTOLDGMTVALUE
            // 
            this.TXTOLDGMTVALUE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTOLDGMTVALUE.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTOLDGMTVALUE.Location = new System.Drawing.Point(1018, 106);
            this.TXTOLDGMTVALUE.Name = "TXTOLDGMTVALUE";
            this.TXTOLDGMTVALUE.Size = new System.Drawing.Size(88, 23);
            this.TXTOLDGMTVALUE.TabIndex = 379;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1015, 79);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 15);
            this.label3.TabIndex = 378;
            this.label3.Text = "GMT VALUE :";
            // 
            // lblpoid
            // 
            this.lblpoid.AutoSize = true;
            this.lblpoid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpoid.Location = new System.Drawing.Point(1209, 26);
            this.lblpoid.Name = "lblpoid";
            this.lblpoid.Size = new System.Drawing.Size(15, 15);
            this.lblpoid.TabIndex = 380;
            this.lblpoid.Text = "0";
            // 
            // Requestchangegmtvaluebyinvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1296, 571);
            this.Controls.Add(this.panel1);
            this.Name = "Requestchangegmtvaluebyinvoice";
            this.Text = "REQUEST TO CHANGE GARMENT VALUE  BY INVOICE NO  ::";
            this.Load += new System.EventHandler(this.Requestchangegmtvaluebyinvoice_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvinvoicelist)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtinvoiceno;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView gvinvoicelist;
        private System.Windows.Forms.TextBox txtreason;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtnewgarmentvalue;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblhitid;
        private System.Windows.Forms.Button btnrequest;
        private System.Windows.Forms.TextBox TXTOLDGMTVALUE;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblpoid;
    }
}