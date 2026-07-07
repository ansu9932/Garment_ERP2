using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Master.Kandla
{
    public partial class Master_SalaryRateProfile : Form
    {
        public Master_SalaryRateProfile()
        {
            InitializeComponent();
        }

        private void Master_SalaryRateProfile_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            txtempid.Focus();
        }
        public bool CheckSalaryProfileRateListbyempid()
        {
            bool _flage = false;
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.CheckSalaryProfileRateListbyempid("CheckSalaryProfileRateListbyempid", Convert.ToInt32(txtempid.Text.Trim()));

            if (dt.Rows.Count > 0)
            {

                _flage = false;
            }
            else { _flage = true; }
            return _flage;
        }


        public void GetSalaryProfileRateListbyempid()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.CheckSalaryProfileRateListbyempid("GetSalaryProfileRateListbyempid",Convert.ToInt32(txtempid.Text.Trim()));
            gvoperationwisesalary.DataSource = dt;

            if (dt.Rows.Count > 0)
            {

                gvoperationwisesalary.DataSource = dt;
                Common.gridcolor2(gvoperationwisesalary);
                gvoperationwisesalary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvoperationwisesalary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                _txtBasicSalary.Text = dt.Rows[0]["BasicSalary"].ToString();
                _Rate.Text = dt.Rows[0]["rate"].ToString();
                

            }

        }
        public void GetSalaryProfileRateList()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetSalaryProfileRateList("GetSalaryProfileRateList");
            gvoperationwisesalary.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                gvoperationwisesalary.DataSource = dt;
                Common.gridcolor2(gvoperationwisesalary);
                gvoperationwisesalary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvoperationwisesalary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            //Insert_SalaryProfile_India
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            bool _IsSalaryFixed = false;
            if (chkIsSalaryFixed.Checked == true) { _IsSalaryFixed = true; }
            try
            {
                bal.Insert_SalaryProfile_India1("Insert_SalaryProfile_India", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid, Common.UserID, Convert.ToDecimal(_txtBasicSalary.Text.Trim()), Convert.ToDecimal(_Rate.Text.Trim()), _IsSalaryFixed);
                GetSalaryProfileRateList();
                txtempid.Text = "";
                txtempname.Text = "";
                _txtBasicSalary.Text = "0";
                _Rate.Text = "0";
                chkIsSalaryFixed.Checked = false;
                txtempid.Focus();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (CheckSalaryProfileRateListbyempid().Equals(true))
                {
                    HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                    DataTable dt = new DataTable();
                    dt = bal.CheckSalaryProfileRateListbyempid("Getempnamebyid", Convert.ToInt32(txtempid.Text.Trim()));

                    if (dt.Rows.Count > 0)
                    {
                        txtempname.Text = dt.Rows[0]["empname"].ToString();
                        btnAdd.Visible = true;
                        MemoryStream stream = new MemoryStream();
                        stream = Common.GetEmployeeImage(Convert.ToInt32(txtempid.Text.Trim()));
                        if (Convert.ToInt64(stream.Length.ToString()) > 0)
                        {
                            pbemp.Image = null;

                            pbemp.Image = Image.FromStream(stream);
                        }
                    }

                }
                else
                {
                    GetSalaryProfileRateListbyempid();
                    btnAdd.Visible = false;
                    MessageBox.Show("Selected Employee Id Salary Profile Already Created..!");
                }

            }
        }

        private void gvoperationwisesalary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Insert_SalaryProfile_India
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            bool _IsSalaryFixed = false;
            if (chkIsSalaryFixed.Checked == true) { _IsSalaryFixed = true; }
            try
            {
                bal.UpdateEmployeeSalaryRatebyID("UpdateEmployeeSalaryRatebyID", Convert.ToInt32(txtempid.Text.Trim()), Convert.ToDecimal(_txtBasicSalary.Text.Trim()), Convert.ToDecimal(_Rate.Text.Trim()), _IsSalaryFixed);
                GetSalaryProfileRateList();
                txtempid.Text = "";
                txtempname.Text = "";
                _txtBasicSalary.Text = "0";
                _Rate.Text = "0";
                chkIsSalaryFixed.Checked = false;
                txtempid.Focus();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
    }
}
