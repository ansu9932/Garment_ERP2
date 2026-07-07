namespace garment_erp2.sample
{
    partial class developmentchat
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
            this.pnlchatapplication = new System.Windows.Forms.Panel();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.btnsend_cuttinsendtocustomer = new System.Windows.Forms.Button();
            this.txtdevelopprocess_customer = new System.Windows.Forms.TextBox();
            this.label43 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.pnlchatapplication.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pnlchatapplication);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(664, 482);
            this.panel1.TabIndex = 1;
            // 
            // pnlchatapplication
            // 
            this.pnlchatapplication.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.pnlchatapplication.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlchatapplication.Controls.Add(this.richTextBox1);
            this.pnlchatapplication.Controls.Add(this.btnsend_cuttinsendtocustomer);
            this.pnlchatapplication.Controls.Add(this.txtdevelopprocess_customer);
            this.pnlchatapplication.Controls.Add(this.label43);
            this.pnlchatapplication.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlchatapplication.Location = new System.Drawing.Point(0, 0);
            this.pnlchatapplication.Name = "pnlchatapplication";
            this.pnlchatapplication.Size = new System.Drawing.Size(662, 480);
            this.pnlchatapplication.TabIndex = 270;
            // 
            // richTextBox1
            // 
            this.richTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.richTextBox1.Location = new System.Drawing.Point(24, 10);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(527, 374);
            this.richTextBox1.TabIndex = 256;
            this.richTextBox1.Text = "";
            this.richTextBox1.ZoomFactor = 2F;
            this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            this.richTextBox1.Enter += new System.EventHandler(this.richTextBox1_Enter);
            // 
            // btnsend_cuttinsendtocustomer
            // 
            this.btnsend_cuttinsendtocustomer.AllowDrop = true;
            this.btnsend_cuttinsendtocustomer.BackColor = System.Drawing.Color.CadetBlue;
            this.btnsend_cuttinsendtocustomer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsend_cuttinsendtocustomer.FlatAppearance.BorderSize = 2;
            this.btnsend_cuttinsendtocustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnsend_cuttinsendtocustomer.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsend_cuttinsendtocustomer.ForeColor = System.Drawing.Color.Transparent;
            this.btnsend_cuttinsendtocustomer.Location = new System.Drawing.Point(557, 409);
            this.btnsend_cuttinsendtocustomer.Name = "btnsend_cuttinsendtocustomer";
            this.btnsend_cuttinsendtocustomer.Size = new System.Drawing.Size(88, 59);
            this.btnsend_cuttinsendtocustomer.TabIndex = 255;
            this.btnsend_cuttinsendtocustomer.Text = "&SEND";
            this.btnsend_cuttinsendtocustomer.UseVisualStyleBackColor = false;
            this.btnsend_cuttinsendtocustomer.Click += new System.EventHandler(this.btnsend_cuttinsendtocustomer_Click);
            // 
            // txtdevelopprocess_customer
            // 
            this.txtdevelopprocess_customer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtdevelopprocess_customer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtdevelopprocess_customer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdevelopprocess_customer.Location = new System.Drawing.Point(24, 409);
            this.txtdevelopprocess_customer.Multiline = true;
            this.txtdevelopprocess_customer.Name = "txtdevelopprocess_customer";
            this.txtdevelopprocess_customer.Size = new System.Drawing.Size(527, 59);
            this.txtdevelopprocess_customer.TabIndex = 253;
            this.txtdevelopprocess_customer.TextChanged += new System.EventHandler(this.txtdevelopprocess_customer_TextChanged);
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label43.Location = new System.Drawing.Point(21, 387);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(85, 15);
            this.label43.TabIndex = 252;
            this.label43.Text = "MESSAGE ::";
            // 
            // developmentchat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 482);
            this.Controls.Add(this.panel1);
            this.Name = "developmentchat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DEVELOPMENT CHART";
            this.Load += new System.EventHandler(this.developmentchat_Load);
            this.panel1.ResumeLayout(false);
            this.pnlchatapplication.ResumeLayout(false);
            this.pnlchatapplication.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlchatapplication;
        private System.Windows.Forms.Button btnsend_cuttinsendtocustomer;
        private System.Windows.Forms.TextBox txtdevelopprocess_customer;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.RichTextBox richTextBox1;
    }
}