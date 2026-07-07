namespace garment_erp2.ADMIN
{
    partial class Fabricpurchaseorderlist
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
            this.BTNPRINT = new System.Windows.Forms.Button();
            this.TXTSEARCHINVOICENO = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.datagridviewLPO = new System.Windows.Forms.DataGridView();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.lblyear = new System.Windows.Forms.Label();
            this.btnsearch = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.datagridviewLPO)).BeginInit();
            this.SuspendLayout();
            // 
            // BTNPRINT
            // 
            this.BTNPRINT.BackColor = System.Drawing.Color.Black;
            this.BTNPRINT.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.BTNPRINT.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNPRINT.ForeColor = System.Drawing.Color.White;
            this.BTNPRINT.Location = new System.Drawing.Point(739, 33);
            this.BTNPRINT.Name = "BTNPRINT";
            this.BTNPRINT.Size = new System.Drawing.Size(126, 42);
            this.BTNPRINT.TabIndex = 298;
            this.BTNPRINT.Text = "&PRINT";
            this.BTNPRINT.UseVisualStyleBackColor = false;
            this.BTNPRINT.Click += new System.EventHandler(this.BTNPRINT_Click);
            // 
            // TXTSEARCHINVOICENO
            // 
            this.TXTSEARCHINVOICENO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTSEARCHINVOICENO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTSEARCHINVOICENO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTSEARCHINVOICENO.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTSEARCHINVOICENO.Location = new System.Drawing.Point(240, 37);
            this.TXTSEARCHINVOICENO.Name = "TXTSEARCHINVOICENO";
            this.TXTSEARCHINVOICENO.Size = new System.Drawing.Size(262, 38);
            this.TXTSEARCHINVOICENO.TabIndex = 300;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(28, 37);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 35);
            this.label3.TabIndex = 299;
            this.label3.Text = "LPO NO";
            // 
            // datagridviewLPO
            // 
            this.datagridviewLPO.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datagridviewLPO.Location = new System.Drawing.Point(12, 122);
            this.datagridviewLPO.Name = "datagridviewLPO";
            this.datagridviewLPO.Size = new System.Drawing.Size(1104, 455);
            this.datagridviewLPO.TabIndex = 301;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Select",
            "2015",
            "2016",
            "2017",
            "2018"});
            this.comboBox1.Location = new System.Drawing.Point(240, 93);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(157, 21);
            this.comboBox1.TabIndex = 303;
            // 
            // lblyear
            // 
            this.lblyear.AutoSize = true;
            this.lblyear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblyear.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblyear.Location = new System.Drawing.Point(28, 79);
            this.lblyear.Name = "lblyear";
            this.lblyear.Size = new System.Drawing.Size(78, 35);
            this.lblyear.TabIndex = 304;
            this.lblyear.Text = "year";
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.Black;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.White;
            this.btnsearch.Location = new System.Drawing.Point(560, 33);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(126, 42);
            this.btnsearch.TabIndex = 305;
            this.btnsearch.Text = "&Search";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // Fabricpurchaseorderlist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1128, 589);
            this.Controls.Add(this.btnsearch);
            this.Controls.Add(this.lblyear);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.datagridviewLPO);
            this.Controls.Add(this.BTNPRINT);
            this.Controls.Add(this.TXTSEARCHINVOICENO);
            this.Controls.Add(this.label3);
            this.Name = "Fabricpurchaseorderlist";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.datagridviewLPO)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BTNPRINT;
        private System.Windows.Forms.TextBox TXTSEARCHINVOICENO;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView datagridviewLPO;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label lblyear;
        private System.Windows.Forms.Button btnsearch;
    }
}