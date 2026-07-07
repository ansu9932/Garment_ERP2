using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Master
{
    public partial class Add_Disiplinary : Form
    {
        public Add_Disiplinary()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            if (txtDisiplinarySubect.Text != "")
            {
                bal.Insert_DisiplinarySubject("Insert_DisiplinarySubject", txtDisiplinarySubect.Text.Trim().ToUpper(), Common.UserID);
                MessageBox.Show("Data Entered Successfully..!");
                txtDisiplinarySubect.Text = ""; txtDisiplinarySubect.Focus();
                GetDisiplinaryList();
            }
        }

        private void GetDisiplinaryList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetMainCtgList("GetDisiplinarySUBJList");
            if (dt.Rows.Count > 0) 
            {
                gvDisiplinary.DataSource = dt; Common.gridcolor2(gvDisiplinary);
                gvDisiplinary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                 
            }
        }

        private void Add_Disiplinary_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            this.WindowState = FormWindowState.Normal;
            GetDisiplinaryList();
            txtDisiplinarySubect.Focus();
        }
    }
}
