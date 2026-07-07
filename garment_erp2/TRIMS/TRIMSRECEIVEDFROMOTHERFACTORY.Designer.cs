namespace garment_erp2.TRIMS
{
    partial class TRIMSRECEIVEDFROMOTHERFACTORY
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.TXTPONO = new System.Windows.Forms.TextBox();
            this.btnsearch = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.gvtrimsbom = new System.Windows.Forms.DataGridView();
            this.SELECT = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtremark = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtfactoryname = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtdrivername = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.rbtcontainer = new System.Windows.Forms.RadioButton();
            this.rbtroad = new System.Windows.Forms.RadioButton();
            this.button4 = new System.Windows.Forms.Button();
            this.txtreceivedqty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gvtrimsbom)).BeginInit();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // TXTPONO
            // 
            this.TXTPONO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTPONO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTPONO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTPONO.Location = new System.Drawing.Point(93, 23);
            this.TXTPONO.Name = "TXTPONO";
            this.TXTPONO.Size = new System.Drawing.Size(227, 20);
            this.TXTPONO.TabIndex = 236;
            this.TXTPONO.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXTPONO_KeyDown);
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.Tan;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.Firebrick;
            this.btnsearch.Location = new System.Drawing.Point(351, 23);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(390, 28);
            this.btnsearch.TabIndex = 237;
            this.btnsearch.Text = "&Received ";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(33, 23);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(54, 15);
            this.label10.TabIndex = 235;
            this.label10.Text = "PO NO:";
            // 
            // gvtrimsbom
            // 
            this.gvtrimsbom.AllowUserToAddRows = false;
            this.gvtrimsbom.AllowUserToDeleteRows = false;
            this.gvtrimsbom.BackgroundColor = System.Drawing.Color.SlateGray;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvtrimsbom.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gvtrimsbom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvtrimsbom.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SELECT,
            this.txtreceivedqty});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvtrimsbom.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvtrimsbom.Location = new System.Drawing.Point(36, 69);
            this.gvtrimsbom.Name = "gvtrimsbom";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvtrimsbom.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gvtrimsbom.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.gvtrimsbom.Size = new System.Drawing.Size(1230, 446);
            this.gvtrimsbom.TabIndex = 238;
            this.gvtrimsbom.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvtrimsbom_CurrentCellDirtyStateChanged);
            // 
            // SELECT
            // 
            this.SELECT.Frozen = true;
            this.SELECT.HeaderText = "CHKSELECT";
            this.SELECT.Name = "SELECT";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Red;
            this.label15.Location = new System.Drawing.Point(948, 526);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(13, 15);
            this.label15.TabIndex = 327;
            this.label15.Text = "*";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Red;
            this.label13.Location = new System.Drawing.Point(576, 545);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(13, 15);
            this.label13.TabIndex = 326;
            this.label13.Text = "*";
            // 
            // txtremark
            // 
            this.txtremark.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtremark.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtremark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtremark.Location = new System.Drawing.Point(746, 554);
            this.txtremark.Multiline = true;
            this.txtremark.Name = "txtremark";
            this.txtremark.Size = new System.Drawing.Size(369, 50);
            this.txtremark.TabIndex = 324;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(746, 526);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 15);
            this.label4.TabIndex = 323;
            this.label4.Text = "REMARK";
            // 
            // txtfactoryname
            // 
            this.txtfactoryname.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtfactoryname.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtfactoryname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtfactoryname.Location = new System.Drawing.Point(493, 577);
            this.txtfactoryname.Name = "txtfactoryname";
            this.txtfactoryname.Size = new System.Drawing.Size(211, 20);
            this.txtfactoryname.TabIndex = 322;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(490, 545);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 15);
            this.label5.TabIndex = 321;
            this.label5.Text = "TO FACTRY";
            // 
            // txtdrivername
            // 
            this.txtdrivername.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtdrivername.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtdrivername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdrivername.Location = new System.Drawing.Point(36, 577);
            this.txtdrivername.Name = "txtdrivername";
            this.txtdrivername.Size = new System.Drawing.Size(211, 20);
            this.txtdrivername.TabIndex = 320;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(33, 552);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(105, 15);
            this.label6.TabIndex = 319;
            this.label6.Text = "DRIVER NAME ";
            // 
            // panel5
            // 
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel5.Controls.Add(this.rbtcontainer);
            this.panel5.Controls.Add(this.rbtroad);
            this.panel5.Location = new System.Drawing.Point(276, 570);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(194, 27);
            this.panel5.TabIndex = 318;
            // 
            // rbtcontainer
            // 
            this.rbtcontainer.AutoSize = true;
            this.rbtcontainer.Checked = true;
            this.rbtcontainer.Font = new System.Drawing.Font("Verdana", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtcontainer.Location = new System.Drawing.Point(73, 5);
            this.rbtcontainer.Name = "rbtcontainer";
            this.rbtcontainer.Size = new System.Drawing.Size(99, 17);
            this.rbtcontainer.TabIndex = 8;
            this.rbtcontainer.TabStop = true;
            this.rbtcontainer.Text = "CONTAINER";
            this.rbtcontainer.UseVisualStyleBackColor = true;
            // 
            // rbtroad
            // 
            this.rbtroad.AutoSize = true;
            this.rbtroad.Font = new System.Drawing.Font("Verdana", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtroad.Location = new System.Drawing.Point(3, 5);
            this.rbtroad.Name = "rbtroad";
            this.rbtroad.Size = new System.Drawing.Size(64, 17);
            this.rbtroad.TabIndex = 7;
            this.rbtroad.Text = "ROAD ";
            this.rbtroad.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Tan;
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button4.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.Firebrick;
            this.button4.Location = new System.Drawing.Point(1143, 552);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(123, 52);
            this.button4.TabIndex = 328;
            this.button4.Text = "&GENERATE DO NUMBER";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // txtreceivedqty
            // 
            this.txtreceivedqty.HeaderText = "ReceivedQty";
            this.txtreceivedqty.Name = "txtreceivedqty";
            // 
            // TRIMSRECEIVEDFROMOTHERFACTORY
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1278, 616);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txtremark);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtfactoryname);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtdrivername);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.gvtrimsbom);
            this.Controls.Add(this.TXTPONO);
            this.Controls.Add(this.btnsearch);
            this.Controls.Add(this.label10);
            this.Name = "TRIMSRECEIVEDFROMOTHERFACTORY";
            this.Text = "TRIMSRECEIVEDFROMOTHERFACTORY";
            ((System.ComponentModel.ISupportInitialize)(this.gvtrimsbom)).EndInit();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TXTPONO;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView gvtrimsbom;
        private System.Windows.Forms.DataGridViewCheckBoxColumn SELECT;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtremark;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtfactoryname;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtdrivername;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.RadioButton rbtcontainer;
        private System.Windows.Forms.RadioButton rbtroad;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtreceivedqty;
    }
}