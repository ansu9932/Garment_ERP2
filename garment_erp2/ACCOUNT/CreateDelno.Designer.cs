namespace garment_erp2.ACCOUNT
{
    partial class CreateDelno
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
            this.label2 = new System.Windows.Forms.Label();
            this.txtinvoiceno = new System.Windows.Forms.TextBox();
            this.GvShipmentItemList = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtpono = new System.Windows.Forms.TextBox();
            this.btnADD = new System.Windows.Forms.Button();
            this.gvreadytoshipgoods = new System.Windows.Forms.DataGridView();
            this.chkselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rbtinvoiceno = new System.Windows.Forms.RadioButton();
            this.rbtpono = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.ddlfactoryname = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.LBLDONO = new System.Windows.Forms.Label();
            this.btnGenerateDONO = new System.Windows.Forms.Button();
            this.ddlconsignee = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.GvShipmentItemList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvreadytoshipgoods)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(887, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 19);
            this.label2.TabIndex = 291;
            this.label2.Text = "PO NO ::";
            // 
            // txtinvoiceno
            // 
            this.txtinvoiceno.AcceptsTab = true;
            this.txtinvoiceno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtinvoiceno.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtinvoiceno.Location = new System.Drawing.Point(1095, 36);
            this.txtinvoiceno.Name = "txtinvoiceno";
            this.txtinvoiceno.Size = new System.Drawing.Size(177, 26);
            this.txtinvoiceno.TabIndex = 290;
            this.txtinvoiceno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtinvoiceno_KeyDown);
            // 
            // GvShipmentItemList
            // 
            this.GvShipmentItemList.AllowUserToAddRows = false;
            this.GvShipmentItemList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 10.25F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GvShipmentItemList.DefaultCellStyle = dataGridViewCellStyle1;
            this.GvShipmentItemList.Location = new System.Drawing.Point(12, 353);
            this.GvShipmentItemList.Name = "GvShipmentItemList";
            this.GvShipmentItemList.RowTemplate.Height = 50;
            this.GvShipmentItemList.Size = new System.Drawing.Size(1261, 239);
            this.GvShipmentItemList.TabIndex = 294;
            this.GvShipmentItemList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dataGridView1_RowPostPaint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1095, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 19);
            this.label1.TabIndex = 296;
            this.label1.Text = "INVOICE NO ::";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtpono
            // 
            this.txtpono.AcceptsTab = true;
            this.txtpono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpono.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpono.Location = new System.Drawing.Point(878, 34);
            this.txtpono.Name = "txtpono";
            this.txtpono.Size = new System.Drawing.Size(177, 26);
            this.txtpono.TabIndex = 295;
            this.txtpono.ControlRemoved += new System.Windows.Forms.ControlEventHandler(this.txtpono_ControlRemoved);
            this.txtpono.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpono_KeyDown);
            // 
            // btnADD
            // 
            this.btnADD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnADD.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnADD.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnADD.ForeColor = System.Drawing.Color.Black;
            this.btnADD.Location = new System.Drawing.Point(12, 316);
            this.btnADD.Name = "btnADD";
            this.btnADD.Size = new System.Drawing.Size(123, 32);
            this.btnADD.TabIndex = 297;
            this.btnADD.Text = "&ADD ";
            this.btnADD.UseVisualStyleBackColor = false;
            this.btnADD.Click += new System.EventHandler(this.btnADD_Click);
            // 
            // gvreadytoshipgoods
            // 
            this.gvreadytoshipgoods.AllowUserToAddRows = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvreadytoshipgoods.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.gvreadytoshipgoods.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvreadytoshipgoods.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvreadytoshipgoods.DefaultCellStyle = dataGridViewCellStyle3;
            this.gvreadytoshipgoods.Location = new System.Drawing.Point(12, 87);
            this.gvreadytoshipgoods.Name = "gvreadytoshipgoods";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvreadytoshipgoods.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.gvreadytoshipgoods.Size = new System.Drawing.Size(1260, 219);
            this.gvreadytoshipgoods.TabIndex = 379;
            this.gvreadytoshipgoods.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvreadytoshipgoods_CurrentCellDirtyStateChanged);
            this.gvreadytoshipgoods.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvreadytoshipgoods_RowPostPaint);
            // 
            // chkselect
            // 
            this.chkselect.Frozen = true;
            this.chkselect.HeaderText = "SELECT";
            this.chkselect.Name = "chkselect";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightCyan;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.rbtinvoiceno);
            this.panel1.Controls.Add(this.rbtpono);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(12, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(186, 51);
            this.panel1.TabIndex = 380;
            // 
            // rbtinvoiceno
            // 
            this.rbtinvoiceno.AutoSize = true;
            this.rbtinvoiceno.Location = new System.Drawing.Point(94, 31);
            this.rbtinvoiceno.Name = "rbtinvoiceno";
            this.rbtinvoiceno.Size = new System.Drawing.Size(87, 17);
            this.rbtinvoiceno.TabIndex = 382;
            this.rbtinvoiceno.Text = "INVOICE NO";
            this.rbtinvoiceno.UseVisualStyleBackColor = true;
            this.rbtinvoiceno.CheckedChanged += new System.EventHandler(this.rbtinvoiceno_CheckedChanged);
            // 
            // rbtpono
            // 
            this.rbtpono.AutoSize = true;
            this.rbtpono.Checked = true;
            this.rbtpono.Location = new System.Drawing.Point(8, 31);
            this.rbtpono.Name = "rbtpono";
            this.rbtpono.Size = new System.Drawing.Size(62, 17);
            this.rbtpono.TabIndex = 382;
            this.rbtpono.TabStop = true;
            this.rbtpono.Text = "PO NO ";
            this.rbtpono.UseVisualStyleBackColor = true;
            this.rbtpono.CheckedChanged += new System.EventHandler(this.rbtpono_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(4, 4);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 19);
            this.label3.TabIndex = 292;
            this.label3.Text = "DO BASE ON ::";
            // 
            // ddlfactoryname
            // 
            this.ddlfactoryname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlfactoryname.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlfactoryname.FormattingEnabled = true;
            this.ddlfactoryname.Location = new System.Drawing.Point(221, 36);
            this.ddlfactoryname.Name = "ddlfactoryname";
            this.ddlfactoryname.Size = new System.Drawing.Size(256, 24);
            this.ddlfactoryname.TabIndex = 383;
            this.ddlfactoryname.SelectedIndexChanged += new System.EventHandler(this.ddlfactoryname_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(221, 4);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(74, 17);
            this.label9.TabIndex = 382;
            this.label9.Text = "Consigner";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 63);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 19);
            this.label4.TabIndex = 384;
            this.label4.Text = "DO NO :";
            // 
            // LBLDONO
            // 
            this.LBLDONO.AutoSize = true;
            this.LBLDONO.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LBLDONO.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLDONO.ForeColor = System.Drawing.Color.Black;
            this.LBLDONO.Location = new System.Drawing.Point(130, 63);
            this.LBLDONO.Name = "LBLDONO";
            this.LBLDONO.Size = new System.Drawing.Size(18, 19);
            this.LBLDONO.TabIndex = 385;
            this.LBLDONO.Text = "0";
            // 
            // btnGenerateDONO
            // 
            this.btnGenerateDONO.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnGenerateDONO.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnGenerateDONO.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateDONO.ForeColor = System.Drawing.Color.Black;
            this.btnGenerateDONO.Location = new System.Drawing.Point(1114, 598);
            this.btnGenerateDONO.Name = "btnGenerateDONO";
            this.btnGenerateDONO.Size = new System.Drawing.Size(160, 33);
            this.btnGenerateDONO.TabIndex = 386;
            this.btnGenerateDONO.Text = "&Next";
            this.btnGenerateDONO.UseVisualStyleBackColor = false;
            this.btnGenerateDONO.Click += new System.EventHandler(this.btnGenerateDONO_Click);
            // 
            // ddlconsignee
            // 
            this.ddlconsignee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlconsignee.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlconsignee.FormattingEnabled = true;
            this.ddlconsignee.Location = new System.Drawing.Point(492, 36);
            this.ddlconsignee.Name = "ddlconsignee";
            this.ddlconsignee.Size = new System.Drawing.Size(334, 24);
            this.ddlconsignee.TabIndex = 388;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(492, 5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 17);
            this.label5.TabIndex = 387;
            this.label5.Text = "Consignee";
            // 
            // CreateDelno
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(1286, 633);
            this.Controls.Add(this.ddlconsignee);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.GvShipmentItemList);
            this.Controls.Add(this.btnGenerateDONO);
            this.Controls.Add(this.LBLDONO);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.ddlfactoryname);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gvreadytoshipgoods);
            this.Controls.Add(this.btnADD);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtpono);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtinvoiceno);
            this.Name = "CreateDelno";
            this.Text = "CREATE DELEVERY NOTE :: ";
            this.Load += new System.EventHandler(this.CreateDelno_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.GvShipmentItemList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvreadytoshipgoods)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtinvoiceno;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtpono;
        private System.Windows.Forms.Button btnADD;
        private System.Windows.Forms.DataGridView gvreadytoshipgoods;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rbtinvoiceno;
        private System.Windows.Forms.RadioButton rbtpono;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox ddlfactoryname;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label LBLDONO;
        private System.Windows.Forms.Button btnGenerateDONO;
        private System.Windows.Forms.DataGridView GvShipmentItemList;
        private System.Windows.Forms.ComboBox ddlconsignee;
        private System.Windows.Forms.Label label5;
    }
}