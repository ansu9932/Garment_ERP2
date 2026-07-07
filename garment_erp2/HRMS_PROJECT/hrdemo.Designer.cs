namespace garment_erp2.HRMS_PROJECT
{
    partial class hrdemo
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
            this.txtpath_applicant = new System.Windows.Forms.TextBox();
            this.btnbrowser_applicant = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtpath_applicant
            // 
            this.txtpath_applicant.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpath_applicant.Location = new System.Drawing.Point(177, 52);
            this.txtpath_applicant.Name = "txtpath_applicant";
            this.txtpath_applicant.Size = new System.Drawing.Size(279, 20);
            this.txtpath_applicant.TabIndex = 572;
            // 
            // btnbrowser_applicant
            // 
            this.btnbrowser_applicant.BackColor = System.Drawing.Color.White;
            this.btnbrowser_applicant.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnbrowser_applicant.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbrowser_applicant.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnbrowser_applicant.Location = new System.Drawing.Point(462, 48);
            this.btnbrowser_applicant.Name = "btnbrowser_applicant";
            this.btnbrowser_applicant.Size = new System.Drawing.Size(70, 25);
            this.btnbrowser_applicant.TabIndex = 574;
            this.btnbrowser_applicant.Text = "Browse";
            this.btnbrowser_applicant.UseVisualStyleBackColor = false;
            this.btnbrowser_applicant.Click += new System.EventHandler(this.btnbrowser_applicant_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(29, 53);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 15);
            this.label3.TabIndex = 573;
            this.label3.Text = "Upload Document:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(177, 87);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(279, 41);
            this.button1.TabIndex = 575;
            this.button1.Text = "&Upload";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // hrdemo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1048, 515);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtpath_applicant);
            this.Controls.Add(this.btnbrowser_applicant);
            this.Controls.Add(this.label3);
            this.Name = "hrdemo";
            this.Text = "hrdemo";
            this.Load += new System.EventHandler(this.hrdemo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtpath_applicant;
        private System.Windows.Forms.Button btnbrowser_applicant;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
    }
}