namespace garment_erp2.TRIMS
{
    partial class forstcastbookingview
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
            this.txtpurchasedate = new System.Windows.Forms.TextBox();
            this.txtsuppliername = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.gvItem = new System.Windows.Forms.DataGridView();
            this.label24 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtoqty = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTamt = new System.Windows.Forms.TextBox();
            this.txtremark = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtprepared = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvItem)).BeginInit();
            this.SuspendLayout();
            // 
            // txtpurchasedate
            // 
            this.txtpurchasedate.Location = new System.Drawing.Point(122, 58);
            this.txtpurchasedate.Name = "txtpurchasedate";
            this.txtpurchasedate.ReadOnly = true;
            this.txtpurchasedate.Size = new System.Drawing.Size(167, 20);
            this.txtpurchasedate.TabIndex = 225;
            // 
            // txtsuppliername
            // 
            this.txtsuppliername.Location = new System.Drawing.Point(123, 88);
            this.txtsuppliername.Name = "txtsuppliername";
            this.txtsuppliername.ReadOnly = true;
            this.txtsuppliername.Size = new System.Drawing.Size(390, 20);
            this.txtsuppliername.TabIndex = 224;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(14, 89);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(107, 15);
            this.label6.TabIndex = 223;
            this.label6.Text = "Supplier Name:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(14, 59);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(105, 15);
            this.label8.TabIndex = 222;
            this.label8.Text = "Purchase Date:";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.gvItem);
            this.panel2.Location = new System.Drawing.Point(17, 141);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(888, 210);
            this.panel2.TabIndex = 226;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(9, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 15);
            this.label1.TabIndex = 219;
            this.label1.Text = "Item Detail:";
            // 
            // gvItem
            // 
            this.gvItem.AllowUserToAddRows = false;
            this.gvItem.AllowUserToOrderColumns = true;
            this.gvItem.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.gvItem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvItem.Location = new System.Drawing.Point(10, 31);
            this.gvItem.Name = "gvItem";
            this.gvItem.Size = new System.Drawing.Size(848, 167);
            this.gvItem.TabIndex = 166;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(135, 404);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(34, 15);
            this.label24.TabIndex = 229;
            this.label24.Text = "AED.";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(20, 405);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(95, 15);
            this.label15.TabIndex = 228;
            this.label15.Text = "Total Amount:";
            // 
            // txtoqty
            // 
            this.txtoqty.Location = new System.Drawing.Point(173, 374);
            this.txtoqty.Name = "txtoqty";
            this.txtoqty.ReadOnly = true;
            this.txtoqty.Size = new System.Drawing.Size(82, 20);
            this.txtoqty.TabIndex = 227;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 379);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 15);
            this.label3.TabIndex = 231;
            this.label3.Text = "TOTAL QTY :";
            // 
            // txtTamt
            // 
            this.txtTamt.Location = new System.Drawing.Point(175, 404);
            this.txtTamt.Name = "txtTamt";
            this.txtTamt.ReadOnly = true;
            this.txtTamt.Size = new System.Drawing.Size(82, 20);
            this.txtTamt.TabIndex = 230;
            this.txtTamt.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtremark
            // 
            this.txtremark.Location = new System.Drawing.Point(173, 430);
            this.txtremark.Name = "txtremark";
            this.txtremark.ReadOnly = true;
            this.txtremark.Size = new System.Drawing.Size(703, 20);
            this.txtremark.TabIndex = 233;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 435);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 15);
            this.label2.TabIndex = 232;
            this.label2.Text = "REMARK :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(660, 365);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 15);
            this.label4.TabIndex = 234;
            this.label4.Text = "PREPARED BY ";
            // 
            // txtprepared
            // 
            this.txtprepared.Location = new System.Drawing.Point(770, 364);
            this.txtprepared.Name = "txtprepared";
            this.txtprepared.ReadOnly = true;
            this.txtprepared.Size = new System.Drawing.Size(108, 20);
            this.txtprepared.TabIndex = 235;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button2.Image = global::garment_erp2.Properties.Resources.Previous;
            this.button2.Location = new System.Drawing.Point(17, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(36, 39);
            this.button2.TabIndex = 225;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(925, 483);
            this.panel1.TabIndex = 236;
            // 
            // forstcastbookingview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(925, 483);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.txtprepared);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtremark);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTamt);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txtoqty);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.txtpurchasedate);
            this.Controls.Add(this.txtsuppliername);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.panel1);
            this.Name = "forstcastbookingview";
            this.Text = "FORCAST BOOKING LIST ";
            this.Load += new System.EventHandler(this.forstcastbookingview_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvItem)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtpurchasedate;
        private System.Windows.Forms.TextBox txtsuppliername;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gvItem;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtoqty;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTamt;
        private System.Windows.Forms.TextBox txtremark;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtprepared;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel panel1;
    }
}