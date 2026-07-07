namespace garment_erp2
{
    partial class UPDATESTYLEORDERITEMDETAILS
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
            this.label10 = new System.Windows.Forms.Label();
            this.txtbomitemid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtitemid = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(26, 27);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(98, 19);
            this.label10.TabIndex = 17;
            this.label10.Text = "BOMITEMID";
            // 
            // txtbomitemid
            // 
            this.txtbomitemid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbomitemid.Location = new System.Drawing.Point(148, 27);
            this.txtbomitemid.Name = "txtbomitemid";
            this.txtbomitemid.Size = new System.Drawing.Size(217, 20);
            this.txtbomitemid.TabIndex = 16;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(26, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 19);
            this.label1.TabIndex = 19;
            this.label1.Text = "STYLEITEMID:";
            // 
            // txtitemid
            // 
            this.txtitemid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtitemid.Location = new System.Drawing.Point(148, 66);
            this.txtitemid.Name = "txtitemid";
            this.txtitemid.Size = new System.Drawing.Size(217, 20);
            this.txtitemid.TabIndex = 18;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(148, 101);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(114, 30);
            this.button1.TabIndex = 20;
            this.button1.Text = "UPDATE";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // UPDATESTYLEORDERITEMDETAILS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(373, 137);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtitemid);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtbomitemid);
            this.Name = "UPDATESTYLEORDERITEMDETAILS";
            this.Text = "UPDATESTYLEORDERITEMDETAILS";
            this.Load += new System.EventHandler(this.UPDATESTYLEORDERITEMDETAILS_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtbomitemid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtitemid;
        private System.Windows.Forms.Button button1;
    }
}