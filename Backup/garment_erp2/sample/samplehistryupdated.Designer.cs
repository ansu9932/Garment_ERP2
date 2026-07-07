namespace garment_erp2.sample
{
    partial class samplehistryupdated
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
            this.label1 = new System.Windows.Forms.Label();
            this.rctcomment = new System.Windows.Forms.RichTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.LBLHANDOVER = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(37, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "COMMENT :";
            // 
            // rctcomment
            // 
            this.rctcomment.Location = new System.Drawing.Point(111, 52);
            this.rctcomment.Name = "rctcomment";
            this.rctcomment.Size = new System.Drawing.Size(504, 316);
            this.rctcomment.TabIndex = 1;
            this.rctcomment.Text = "";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(111, 382);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(87, 38);
            this.button1.TabIndex = 2;
            this.button1.Text = "HANDOVER ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // LBLHANDOVER
            // 
            this.LBLHANDOVER.AutoSize = true;
            this.LBLHANDOVER.Location = new System.Drawing.Point(108, 18);
            this.LBLHANDOVER.Name = "LBLHANDOVER";
            this.LBLHANDOVER.Size = new System.Drawing.Size(13, 13);
            this.LBLHANDOVER.TabIndex = 3;
            this.LBLHANDOVER.Text = "0";
            // 
            // samplehistryupdated
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(657, 454);
            this.Controls.Add(this.LBLHANDOVER);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.rctcomment);
            this.Controls.Add(this.label1);
            this.Name = "samplehistryupdated";
            this.Text = "SAMPLE  COMMENT";
            this.Load += new System.EventHandler(this.samplehistryupdated_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RichTextBox rctcomment;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label LBLHANDOVER;
    }
}