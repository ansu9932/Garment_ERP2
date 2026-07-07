namespace garment_erp2.TRIMS
{
    partial class suppliercallbackreminder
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
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCallTime = new System.Windows.Forms.Label();
            this.txtremark = new System.Windows.Forms.TextBox();
            this.btnSnooze = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblFileCode = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown1.Location = new System.Drawing.Point(161, 136);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.numericUpDown1.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(180, 22);
            this.numericUpDown1.TabIndex = 13;
            this.numericUpDown1.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(42, 138);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 16);
            this.label1.TabIndex = 12;
            this.label1.Text = "Snooze Duration :";
            // 
            // lblCallTime
            // 
            this.lblCallTime.AutoSize = true;
            this.lblCallTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCallTime.Location = new System.Drawing.Point(42, 50);
            this.lblCallTime.Name = "lblCallTime";
            this.lblCallTime.Size = new System.Drawing.Size(71, 16);
            this.lblCallTime.TabIndex = 9;
            this.lblCallTime.Text = "Call Time :";
            // 
            // txtremark
            // 
            this.txtremark.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtremark.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtremark.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtremark.Location = new System.Drawing.Point(161, 87);
            this.txtremark.Name = "txtremark";
            this.txtremark.ReadOnly = true;
            this.txtremark.Size = new System.Drawing.Size(180, 26);
            this.txtremark.TabIndex = 11;
            // 
            // btnSnooze
            // 
            this.btnSnooze.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSnooze.Location = new System.Drawing.Point(202, 181);
            this.btnSnooze.Name = "btnSnooze";
            this.btnSnooze.Size = new System.Drawing.Size(98, 29);
            this.btnSnooze.TabIndex = 15;
            this.btnSnooze.Text = "Snooze";
            this.btnSnooze.UseVisualStyleBackColor = true;
            this.btnSnooze.Click += new System.EventHandler(this.btnSnooze_Click);
            // 
            // btnStop
            // 
            this.btnStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStop.Location = new System.Drawing.Point(72, 181);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(98, 29);
            this.btnStop.TabIndex = 14;
            this.btnStop.Text = "Stop Alert";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // lblFileCode
            // 
            this.lblFileCode.AutoSize = true;
            this.lblFileCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFileCode.Location = new System.Drawing.Point(41, 93);
            this.lblFileCode.Name = "lblFileCode";
            this.lblFileCode.Size = new System.Drawing.Size(71, 16);
            this.lblFileCode.TabIndex = 10;
            this.lblFileCode.Text = "REMARK :";
            // 
            // suppliercallbackreminder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(383, 261);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblCallTime);
            this.Controls.Add(this.txtremark);
            this.Controls.Add(this.btnSnooze);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.lblFileCode);
            this.Name = "suppliercallbackreminder";
            this.Text = "suppliercallbackreminder";
            this.Load += new System.EventHandler(this.suppliercallbackreminder_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblCallTime;
        private System.Windows.Forms.TextBox txtremark;
        private System.Windows.Forms.Button btnSnooze;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblFileCode;
    }
}