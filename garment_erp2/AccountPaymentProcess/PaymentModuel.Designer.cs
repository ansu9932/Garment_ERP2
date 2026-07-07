namespace garment_erp2.AccountPaymentProcess
{
    partial class PaymentModuel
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
            this.btnEMPPaymentProcedure = new System.Windows.Forms.Button();
            this.btnTrimsPaymentProcedure = new System.Windows.Forms.Button();
            this.btnFabricPaymentProcedure = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnEMPPaymentProcedure);
            this.panel1.Controls.Add(this.btnTrimsPaymentProcedure);
            this.panel1.Controls.Add(this.btnFabricPaymentProcedure);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1139, 475);
            this.panel1.TabIndex = 1;
            // 
            // btnEMPPaymentProcedure
            // 
            this.btnEMPPaymentProcedure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnEMPPaymentProcedure.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEMPPaymentProcedure.Font = new System.Drawing.Font("Calibri", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEMPPaymentProcedure.Location = new System.Drawing.Point(36, 322);
            this.btnEMPPaymentProcedure.Margin = new System.Windows.Forms.Padding(4);
            this.btnEMPPaymentProcedure.Name = "btnEMPPaymentProcedure";
            this.btnEMPPaymentProcedure.Size = new System.Drawing.Size(467, 79);
            this.btnEMPPaymentProcedure.TabIndex = 2;
            this.btnEMPPaymentProcedure.Text = "Emt Payment Procedure";
            this.btnEMPPaymentProcedure.UseVisualStyleBackColor = false;
            // 
            // btnTrimsPaymentProcedure
            // 
            this.btnTrimsPaymentProcedure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnTrimsPaymentProcedure.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTrimsPaymentProcedure.Font = new System.Drawing.Font("Calibri", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrimsPaymentProcedure.Location = new System.Drawing.Point(36, 39);
            this.btnTrimsPaymentProcedure.Margin = new System.Windows.Forms.Padding(4);
            this.btnTrimsPaymentProcedure.Name = "btnTrimsPaymentProcedure";
            this.btnTrimsPaymentProcedure.Size = new System.Drawing.Size(467, 97);
            this.btnTrimsPaymentProcedure.TabIndex = 1;
            this.btnTrimsPaymentProcedure.Text = "Trims Payment Procedure";
            this.btnTrimsPaymentProcedure.UseVisualStyleBackColor = false;
            this.btnTrimsPaymentProcedure.Click += new System.EventHandler(this.btnTrimsPaymentProcedure_Click);
            // 
            // btnFabricPaymentProcedure
            // 
            this.btnFabricPaymentProcedure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnFabricPaymentProcedure.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnFabricPaymentProcedure.Font = new System.Drawing.Font("Calibri", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFabricPaymentProcedure.Location = new System.Drawing.Point(36, 186);
            this.btnFabricPaymentProcedure.Margin = new System.Windows.Forms.Padding(4);
            this.btnFabricPaymentProcedure.Name = "btnFabricPaymentProcedure";
            this.btnFabricPaymentProcedure.Size = new System.Drawing.Size(467, 88);
            this.btnFabricPaymentProcedure.TabIndex = 0;
            this.btnFabricPaymentProcedure.Text = "Fabric Payment Procedure";
            this.btnFabricPaymentProcedure.UseVisualStyleBackColor = false;
            // 
            // PaymentModuel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1139, 475);
            this.Controls.Add(this.panel1);
            this.Name = "PaymentModuel";
            this.Text = "PaymentModuel";
            this.Load += new System.EventHandler(this.PaymentModuel_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnEMPPaymentProcedure;
        private System.Windows.Forms.Button btnTrimsPaymentProcedure;
        private System.Windows.Forms.Button btnFabricPaymentProcedure;
    }
}