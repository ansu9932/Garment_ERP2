namespace garment_erp2.PETTYCASH
{
    partial class masterpettycash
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.gvsupplierdetails = new System.Windows.Forms.DataGridView();
            this.btnsupplier = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.txtsuppliername = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.gvsubcategoryname = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtsubcategoryname = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.ddlcategoryname = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btncategoryname = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.txtcategoryname = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsupplierdetails)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsubcategoryname)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 35);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1188, 544);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.gvsupplierdetails);
            this.tabPage1.Controls.Add(this.btnsupplier);
            this.tabPage1.Controls.Add(this.label12);
            this.tabPage1.Controls.Add(this.txtsuppliername);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1180, 518);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "SUPPLIER DETAILS :: ";
            // 
            // gvsupplierdetails
            // 
            this.gvsupplierdetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvsupplierdetails.Location = new System.Drawing.Point(16, 145);
            this.gvsupplierdetails.Name = "gvsupplierdetails";
            this.gvsupplierdetails.Size = new System.Drawing.Size(1129, 365);
            this.gvsupplierdetails.TabIndex = 345;
            this.gvsupplierdetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvsupplierdetails_CellContentClick);
            // 
            // btnsupplier
            // 
            this.btnsupplier.BackColor = System.Drawing.Color.DarkKhaki;
            this.btnsupplier.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsupplier.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnsupplier.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsupplier.ForeColor = System.Drawing.Color.Firebrick;
            this.btnsupplier.Location = new System.Drawing.Point(16, 103);
            this.btnsupplier.Name = "btnsupplier";
            this.btnsupplier.Size = new System.Drawing.Size(74, 23);
            this.btnsupplier.TabIndex = 344;
            this.btnsupplier.Text = "&Add";
            this.btnsupplier.UseVisualStyleBackColor = false;
            this.btnsupplier.Click += new System.EventHandler(this.btnsupplier_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.DarkBlue;
            this.label12.Location = new System.Drawing.Point(13, 21);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(126, 15);
            this.label12.TabIndex = 343;
            this.label12.Text = "SUPPLIER NAME :";
            // 
            // txtsuppliername
            // 
            this.txtsuppliername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsuppliername.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsuppliername.Location = new System.Drawing.Point(16, 53);
            this.txtsuppliername.Name = "txtsuppliername";
            this.txtsuppliername.Size = new System.Drawing.Size(318, 23);
            this.txtsuppliername.TabIndex = 342;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.White;
            this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage2.Controls.Add(this.gvsubcategoryname);
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Controls.Add(this.panel1);
            this.tabPage2.Controls.Add(this.txtsubcategoryname);
            this.tabPage2.Controls.Add(this.label15);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.ddlcategoryname);
            this.tabPage2.Controls.Add(this.dataGridView1);
            this.tabPage2.Controls.Add(this.btncategoryname);
            this.tabPage2.Controls.Add(this.label13);
            this.tabPage2.Controls.Add(this.txtcategoryname);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1180, 518);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "PETTY CASH CATEGORY LIST";
            // 
            // gvsubcategoryname
            // 
            this.gvsubcategoryname.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvsubcategoryname.Location = new System.Drawing.Point(593, 74);
            this.gvsubcategoryname.Name = "gvsubcategoryname";
            this.gvsubcategoryname.Size = new System.Drawing.Size(552, 425);
            this.gvsubcategoryname.TabIndex = 354;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkKhaki;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Firebrick;
            this.button1.Location = new System.Drawing.Point(1071, 45);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(74, 23);
            this.button1.TabIndex = 353;
            this.button1.Text = "&Add";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Location = new System.Drawing.Point(567, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(2, 517);
            this.panel1.TabIndex = 352;
            // 
            // txtsubcategoryname
            // 
            this.txtsubcategoryname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsubcategoryname.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsubcategoryname.Location = new System.Drawing.Point(750, 45);
            this.txtsubcategoryname.Name = "txtsubcategoryname";
            this.txtsubcategoryname.Size = new System.Drawing.Size(266, 23);
            this.txtsubcategoryname.TabIndex = 351;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.DarkBlue;
            this.label15.Location = new System.Drawing.Point(590, 45);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(154, 15);
            this.label15.TabIndex = 350;
            this.label15.Text = "SUBCATEGORY NAME ";
            this.label15.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(590, 6);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 15);
            this.label4.TabIndex = 348;
            this.label4.Text = "CATEGORY NAME :";
            // 
            // ddlcategoryname
            // 
            this.ddlcategoryname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlcategoryname.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlcategoryname.FormattingEnabled = true;
            this.ddlcategoryname.Location = new System.Drawing.Point(750, 6);
            this.ddlcategoryname.Name = "ddlcategoryname";
            this.ddlcategoryname.Size = new System.Drawing.Size(266, 24);
            this.ddlcategoryname.TabIndex = 347;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(33, 74);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(527, 425);
            this.dataGridView1.TabIndex = 346;
            // 
            // btncategoryname
            // 
            this.btncategoryname.BackColor = System.Drawing.Color.DarkKhaki;
            this.btncategoryname.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btncategoryname.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btncategoryname.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncategoryname.ForeColor = System.Drawing.Color.Firebrick;
            this.btncategoryname.Location = new System.Drawing.Point(487, 9);
            this.btncategoryname.Name = "btncategoryname";
            this.btncategoryname.Size = new System.Drawing.Size(74, 23);
            this.btncategoryname.TabIndex = 344;
            this.btncategoryname.Text = "&Add";
            this.btncategoryname.UseVisualStyleBackColor = false;
            this.btncategoryname.Click += new System.EventHandler(this.btncategoryname_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.DarkBlue;
            this.label13.Location = new System.Drawing.Point(30, 9);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(126, 15);
            this.label13.TabIndex = 343;
            this.label13.Text = "CATEGORYNAME :";
            // 
            // txtcategoryname
            // 
            this.txtcategoryname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcategoryname.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcategoryname.Location = new System.Drawing.Point(162, 8);
            this.txtcategoryname.Name = "txtcategoryname";
            this.txtcategoryname.Size = new System.Drawing.Size(312, 23);
            this.txtcategoryname.TabIndex = 342;
            // 
            // masterpettycash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1223, 591);
            this.Controls.Add(this.tabControl1);
            this.Name = "masterpettycash";
            this.Text = "MASTER PETTY CASH  CATEGORY LIST :: ";
            this.Load += new System.EventHandler(this.masterpettycash_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsupplierdetails)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsubcategoryname)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnsupplier;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtsuppliername;
        private System.Windows.Forms.Button btncategoryname;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtcategoryname;
        private System.Windows.Forms.DataGridView gvsupplierdetails;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtsubcategoryname;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox ddlcategoryname;
        private System.Windows.Forms.DataGridView gvsubcategoryname;
        private System.Windows.Forms.Button button1;

    }
}