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
    public partial class Add_CompanyPolicty : Form
    {
        public Add_CompanyPolicty()
        {
            InitializeComponent();
        }

        private void Add_CompanyPolicty_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            this.WindowState = FormWindowState.Normal;
            txtCompanyPolicty.Focus();
            GetCompanyPolictyList();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            if (txtCompanyPolicty.Text != "")
            {
                bal.Insert_CompanyPolicy("Insert_CompanyPolicy", txtCompanyPolicty.Text.Trim().ToUpper(), Common.UserID);
                MessageBox.Show("Data Entered Successfully...!");
                txtCompanyPolicty.Text = ""; txtCompanyPolicty.Focus();
                GetCompanyPolictyList();
            }
        }
        public void GetCompanyPolictyList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetMainCtgList("GetCompanyPolicyList");
            if (dt.Rows.Count > 0)
            {
                gvCompanyPolicty.DataSource = dt; Common.gridcolor2(gvCompanyPolicty);
                gvCompanyPolicty.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
