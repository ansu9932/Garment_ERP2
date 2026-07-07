namespace garment_erp2.ADMIN
{
    partial class newcollectionreport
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.chkbrand = new System.Windows.Forms.CheckBox();
            this.txtsearchnewcollection = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.gvnewcollectionlist = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvnewcollectionlist)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.chkbrand);
            this.panel1.Controls.Add(this.txtsearchnewcollection);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Location = new System.Drawing.Point(21, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1203, 88);
            this.panel1.TabIndex = 241;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(221, 48);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(258, 21);
            this.comboBox1.TabIndex = 243;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            this.comboBox1.SelectedValueChanged += new System.EventHandler(this.comboBox1_SelectedValueChanged);
            // 
            // chkbrand
            // 
            this.chkbrand.AutoSize = true;
            this.chkbrand.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkbrand.Location = new System.Drawing.Point(18, 49);
            this.chkbrand.Name = "chkbrand";
            this.chkbrand.Size = new System.Drawing.Size(118, 21);
            this.chkbrand.TabIndex = 242;
            this.chkbrand.Text = "brand name:";
            this.chkbrand.UseVisualStyleBackColor = true;
            this.chkbrand.CheckedChanged += new System.EventHandler(this.chkbrand_CheckedChanged);
            // 
            // txtsearchnewcollection
            // 
            this.txtsearchnewcollection.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtsearchnewcollection.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtsearchnewcollection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsearchnewcollection.Location = new System.Drawing.Point(221, 16);
            this.txtsearchnewcollection.Name = "txtsearchnewcollection";
            this.txtsearchnewcollection.Size = new System.Drawing.Size(258, 20);
            this.txtsearchnewcollection.TabIndex = 239;
            this.txtsearchnewcollection.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsearchnewcollection_KeyDown);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(15, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(149, 15);
            this.label6.TabIndex = 238;
            this.label6.Text = "NEW COLLECTION ID:";
            // 
            // gvnewcollectionlist
            // 
            this.gvnewcollectionlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvnewcollectionlist.Location = new System.Drawing.Point(21, 129);
            this.gvnewcollectionlist.Name = "gvnewcollectionlist";
            this.gvnewcollectionlist.Size = new System.Drawing.Size(1203, 426);
            this.gvnewcollectionlist.TabIndex = 242;
            // 
            // newcollectionreport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkKhaki;
            this.ClientSize = new System.Drawing.Size(1236, 567);
            this.Controls.Add(this.gvnewcollectionlist);
            this.Controls.Add(this.panel1);
            this.Name = "newcollectionreport";
            this.Text = "NEW COLLECTION REPORT";
            this.Load += new System.EventHandler(this.newcollectionreport_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvnewcollectionlist)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox chkbrand;
        private System.Windows.Forms.TextBox txtsearchnewcollection;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridView gvnewcollectionlist;
    }
}