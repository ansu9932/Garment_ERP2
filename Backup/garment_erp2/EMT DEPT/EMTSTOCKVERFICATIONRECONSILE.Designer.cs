namespace garment_erp2.EMT_DEPT
{
    partial class EMTSTOCKVERFICATIONRECONSILE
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtremark = new System.Windows.Forms.TextBox();
            this.btnverification = new System.Windows.Forms.Button();
            this.okButton = new System.Windows.Forms.Button();
            this.gvstockverfication = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvstockverfication)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtremark);
            this.panel1.Controls.Add(this.btnverification);
            this.panel1.Controls.Add(this.okButton);
            this.panel1.Controls.Add(this.gvstockverfication);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1302, 628);
            this.panel1.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(833, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 13);
            this.label1.TabIndex = 108;
            this.label1.Text = "REMARK ::";
            // 
            // txtremark
            // 
            this.txtremark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtremark.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtremark.Location = new System.Drawing.Point(836, 70);
            this.txtremark.Multiline = true;
            this.txtremark.Name = "txtremark";
            this.txtremark.Size = new System.Drawing.Size(373, 89);
            this.txtremark.TabIndex = 107;
            // 
            // btnverification
            // 
            this.btnverification.BackColor = System.Drawing.Color.White;
            this.btnverification.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnverification.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnverification.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnverification.ForeColor = System.Drawing.Color.Firebrick;
            this.btnverification.Location = new System.Drawing.Point(836, 165);
            this.btnverification.Name = "btnverification";
            this.btnverification.Size = new System.Drawing.Size(373, 34);
            this.btnverification.TabIndex = 106;
            this.btnverification.Text = "VERIFICATION";
            this.btnverification.UseVisualStyleBackColor = false;
            this.btnverification.Click += new System.EventHandler(this.btnverification_Click);
            // 
            // okButton
            // 
            this.okButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.okButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.okButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.okButton.ForeColor = System.Drawing.Color.Firebrick;
            this.okButton.Location = new System.Drawing.Point(11, 3);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(240, 45);
            this.okButton.TabIndex = 105;
            this.okButton.Text = "MAIN MENU";
            this.okButton.UseVisualStyleBackColor = false;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // gvstockverfication
            // 
            this.gvstockverfication.AllowUserToAddRows = false;
            this.gvstockverfication.AllowUserToDeleteRows = false;
            this.gvstockverfication.AllowUserToOrderColumns = true;
            this.gvstockverfication.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvstockverfication.DefaultCellStyle = dataGridViewCellStyle3;
            this.gvstockverfication.Location = new System.Drawing.Point(11, 54);
            this.gvstockverfication.Name = "gvstockverfication";
            this.gvstockverfication.Size = new System.Drawing.Size(819, 550);
            this.gvstockverfication.TabIndex = 104;
            this.gvstockverfication.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvstockverfication_RowPostPaint);
            this.gvstockverfication.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVBALSTOCK_CellContentClick);
            // 
            // EMTSTOCKVERFICATIONRECONSILE
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1302, 628);
            this.Controls.Add(this.panel1);
            this.Name = "EMTSTOCKVERFICATIONRECONSILE";
            this.Text = "EMT STOCK VERFICATION ";
            this.Load += new System.EventHandler(this.EMTSTOCKVERFICATIONRECONSILE_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvstockverfication)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.DataGridView gvstockverfication;
        private System.Windows.Forms.Button btnverification;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtremark;
    }
}