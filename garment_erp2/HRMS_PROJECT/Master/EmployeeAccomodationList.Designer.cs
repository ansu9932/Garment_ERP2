namespace garment_erp2.HRMS_PROJECT.Master
{
    partial class EmployeeAccomodationList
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
            this.tbcity = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.gvMainLocation = new System.Windows.Forms.DataGridView();
            this.btnAddMainLocation = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.txtMainLocation = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.txtCapacity = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gvSubLocation = new System.Windows.Forms.DataGridView();
            this.btnSublocation = new System.Windows.Forms.Button();
            this.txtSubLocation = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.ddlMainLocation = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.ddlMainLocation1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this._TXTTOWERANDBLOCK = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ddlRoom = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbcity.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvMainLocation)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvSubLocation)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // tbcity
            // 
            this.tbcity.Controls.Add(this.tabPage1);
            this.tbcity.Controls.Add(this.tabPage3);
            this.tbcity.Controls.Add(this.tabPage2);
            this.tbcity.Location = new System.Drawing.Point(12, 12);
            this.tbcity.Name = "tbcity";
            this.tbcity.SelectedIndex = 0;
            this.tbcity.Size = new System.Drawing.Size(1193, 608);
            this.tbcity.TabIndex = 411;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.gvMainLocation);
            this.tabPage1.Controls.Add(this.btnAddMainLocation);
            this.tabPage1.Controls.Add(this.label12);
            this.tabPage1.Controls.Add(this.txtMainLocation);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1185, 582);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "CREATE MAIN LOCATION ";
            // 
            // gvMainLocation
            // 
            this.gvMainLocation.AllowUserToAddRows = false;
            this.gvMainLocation.AllowUserToDeleteRows = false;
            this.gvMainLocation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvMainLocation.Location = new System.Drawing.Point(162, 57);
            this.gvMainLocation.Name = "gvMainLocation";
            this.gvMainLocation.ReadOnly = true;
            this.gvMainLocation.Size = new System.Drawing.Size(886, 496);
            this.gvMainLocation.TabIndex = 1;
            // 
            // btnAddMainLocation
            // 
            this.btnAddMainLocation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAddMainLocation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAddMainLocation.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddMainLocation.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddMainLocation.ForeColor = System.Drawing.Color.Black;
            this.btnAddMainLocation.Location = new System.Drawing.Point(449, 11);
            this.btnAddMainLocation.Name = "btnAddMainLocation";
            this.btnAddMainLocation.Size = new System.Drawing.Size(107, 23);
            this.btnAddMainLocation.TabIndex = 1;
            this.btnAddMainLocation.Text = "&Save ";
            this.btnAddMainLocation.UseVisualStyleBackColor = false;
            this.btnAddMainLocation.Click += new System.EventHandler(this.btnAddMainLocation_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(27, 11);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(108, 17);
            this.label12.TabIndex = 385;
            this.label12.Text = "Main Location :";
            // 
            // txtMainLocation
            // 
            this.txtMainLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMainLocation.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMainLocation.Location = new System.Drawing.Point(162, 11);
            this.txtMainLocation.Name = "txtMainLocation";
            this.txtMainLocation.Size = new System.Drawing.Size(264, 23);
            this.txtMainLocation.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.White;
            this.tabPage2.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage2.Controls.Add(this.ddlRoom);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.txtCapacity);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.gvSubLocation);
            this.tabPage2.Controls.Add(this.btnSublocation);
            this.tabPage2.Controls.Add(this.txtSubLocation);
            this.tabPage2.Controls.Add(this.label14);
            this.tabPage2.Controls.Add(this.ddlMainLocation);
            this.tabPage2.Controls.Add(this.label13);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1185, 582);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "CREATE SUB LOCATION ";
            // 
            // txtCapacity
            // 
            this.txtCapacity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCapacity.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCapacity.Location = new System.Drawing.Point(742, 48);
            this.txtCapacity.Name = "txtCapacity";
            this.txtCapacity.Size = new System.Drawing.Size(72, 23);
            this.txtCapacity.TabIndex = 4;
            this.txtCapacity.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(742, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 17);
            this.label1.TabIndex = 411;
            this.label1.Text = "Capacity";
            // 
            // gvSubLocation
            // 
            this.gvSubLocation.AllowUserToAddRows = false;
            this.gvSubLocation.AllowUserToDeleteRows = false;
            this.gvSubLocation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvSubLocation.Location = new System.Drawing.Point(27, 113);
            this.gvSubLocation.Name = "gvSubLocation";
            this.gvSubLocation.ReadOnly = true;
            this.gvSubLocation.Size = new System.Drawing.Size(1021, 432);
            this.gvSubLocation.TabIndex = 6;
            // 
            // btnSublocation
            // 
            this.btnSublocation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSublocation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSublocation.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSublocation.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSublocation.ForeColor = System.Drawing.Color.Black;
            this.btnSublocation.Location = new System.Drawing.Point(840, 34);
            this.btnSublocation.Name = "btnSublocation";
            this.btnSublocation.Size = new System.Drawing.Size(208, 47);
            this.btnSublocation.TabIndex = 5;
            this.btnSublocation.Text = "&Save ";
            this.btnSublocation.UseVisualStyleBackColor = false;
            this.btnSublocation.Click += new System.EventHandler(this.btnSublocation_Click);
            // 
            // txtSubLocation
            // 
            this.txtSubLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSubLocation.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSubLocation.Location = new System.Drawing.Point(543, 49);
            this.txtSubLocation.Name = "txtSubLocation";
            this.txtSubLocation.Size = new System.Drawing.Size(184, 23);
            this.txtSubLocation.TabIndex = 3;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(543, 23);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(115, 17);
            this.label14.TabIndex = 403;
            this.label14.Text = "ROOM NUMBER";
            // 
            // ddlMainLocation
            // 
            this.ddlMainLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlMainLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlMainLocation.FormattingEnabled = true;
            this.ddlMainLocation.Location = new System.Drawing.Point(27, 48);
            this.ddlMainLocation.Name = "ddlMainLocation";
            this.ddlMainLocation.Size = new System.Drawing.Size(306, 24);
            this.ddlMainLocation.TabIndex = 2;
            this.ddlMainLocation.SelectedIndexChanged += new System.EventHandler(this.ddlMainLocation_SelectedIndexChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(27, 23);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(118, 17);
            this.label13.TabIndex = 402;
            this.label13.Text = "MAIN LOCATION ";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dataGridView1);
            this.tabPage3.Controls.Add(this.button1);
            this.tabPage3.Controls.Add(this._TXTTOWERANDBLOCK);
            this.tabPage3.Controls.Add(this.label3);
            this.tabPage3.Controls.Add(this.ddlMainLocation1);
            this.tabPage3.Controls.Add(this.label2);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1185, 582);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "TOWER AND BLOCK ";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // ddlMainLocation1
            // 
            this.ddlMainLocation1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlMainLocation1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlMainLocation1.FormattingEnabled = true;
            this.ddlMainLocation1.Location = new System.Drawing.Point(21, 62);
            this.ddlMainLocation1.Name = "ddlMainLocation1";
            this.ddlMainLocation1.Size = new System.Drawing.Size(306, 24);
            this.ddlMainLocation1.TabIndex = 403;
            this.ddlMainLocation1.SelectedIndexChanged += new System.EventHandler(this.ddlMainLocation1_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(21, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 17);
            this.label2.TabIndex = 404;
            this.label2.Text = "MAIN LOCATION ";
            // 
            // _TXTTOWERANDBLOCK
            // 
            this._TXTTOWERANDBLOCK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._TXTTOWERANDBLOCK.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._TXTTOWERANDBLOCK.Location = new System.Drawing.Point(382, 62);
            this._TXTTOWERANDBLOCK.Name = "_TXTTOWERANDBLOCK";
            this._TXTTOWERANDBLOCK.Size = new System.Drawing.Size(236, 23);
            this._TXTTOWERANDBLOCK.TabIndex = 405;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(382, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(139, 17);
            this.label3.TabIndex = 406;
            this.label3.Text = "TOWER/BLOCK NO :";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(673, 39);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(208, 47);
            this.button1.TabIndex = 407;
            this.button1.Text = "&Save ";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(21, 105);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(1021, 432);
            this.dataGridView1.TabIndex = 408;
            // 
            // ddlRoom
            // 
            this.ddlRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlRoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlRoom.FormattingEnabled = true;
            this.ddlRoom.Location = new System.Drawing.Point(352, 49);
            this.ddlRoom.Name = "ddlRoom";
            this.ddlRoom.Size = new System.Drawing.Size(162, 24);
            this.ddlRoom.TabIndex = 412;
            this.ddlRoom.SelectedIndexChanged += new System.EventHandler(this.ddlRoom_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(352, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(139, 17);
            this.label4.TabIndex = 413;
            this.label4.Text = "TOWER AND BLOCK";
            // 
            // EmployeeAccomodationList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(1217, 619);
            this.Controls.Add(this.tbcity);
            this.Name = "EmployeeAccomodationList";
            this.Text = "EmployeeAccomodationList";
            this.Load += new System.EventHandler(this.EmployeeAccomodationList_Load);
            this.tbcity.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvMainLocation)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvSubLocation)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbcity;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView gvMainLocation;
        private System.Windows.Forms.Button btnAddMainLocation;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtMainLocation;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView gvSubLocation;
        private System.Windows.Forms.Button btnSublocation;
        private System.Windows.Forms.TextBox txtSubLocation;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox ddlMainLocation;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtCapacity;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox _TXTTOWERANDBLOCK;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox ddlMainLocation1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox ddlRoom;
        private System.Windows.Forms.Label label4;
    }
}