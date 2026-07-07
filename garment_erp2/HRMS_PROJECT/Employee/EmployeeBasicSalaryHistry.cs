using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Employee
{
    public partial class EmployeeBasicSalaryHistry : Form
    {
        public EmployeeBasicSalaryHistry()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
        private bool Validation_SalaryBasic()
        {
            bool flag = false;

            try
            {

                if (txtempid.Text.ToString().Trim() == "" || txtempid.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required EmpID!"); txtempid.Focus();
                }
                else if (txtAmount.Text.ToString().Trim() == "" || txtAmount.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Amount..!!!"); txtAmount.Focus();
                }

                else if (txtbasicsalarycomment.Text.ToString().Trim() == "" || txtbasicsalarycomment.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Comment!!!"); txtbasicsalarycomment.Focus();
                }

                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private bool Validation_Increament()
        {
            bool flag = false;

            try
            {



                if (txtempid_increment.Text.ToString().Trim() == "" || txtempid_increment.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required EmpID!"); txtempid_increment.Focus();
                }
                else if (txtAmount_Increment.Text.ToString().Trim() == "" || txtAmount_Increment.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Amount..!!!"); txtAmount_Increment.Focus();
                }
                else if (TXTINCREAMENTCOMMENT.Text.ToString().Trim() == "" || TXTINCREAMENTCOMMENT.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Comment!!!"); TXTINCREAMENTCOMMENT.Focus();
                }

                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }


        private void btnAddSalaryPackages_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();

            if (Validation_SalaryBasic().Equals(true))
            {
                decimal _TotalSalary = decimal.Zero;
                //Insert_HRemployeeSalaryProfile
                objemp.Empid = Convert.ToInt32(txtempid.Text.Trim());
                objemp.Salarypackagetype = Convert.ToInt32(ddlsalaryPackageType.SelectedValue.ToString().Trim());
                objemp.Regid = Common.UserID;
                objemp.IsActive = true;
                objemp.Entrydatetime = DateTime.Now;
                objemp.SalaryComment = txtbasicsalarycomment.Text.Trim().ToUpper();
                objemp.Currencyid = Convert.ToInt32(ddlcurrency.SelectedValue.ToString());
                objemp.Startingdate = Convert.ToDateTime(dtpstartingdate.Text.Trim());
                objemp.Fcyid = Common.factoryid;

                if (RBTJOINNING.Checked == true)
                {
                    objemp.Type = RBTJOINNING.Text.ToUpper();
                    objemp.BasicSalary = Convert.ToDecimal(txtAmount.Text.Trim());
                    _TotalSalary = Convert.ToDecimal(txtAmount.Text.Trim());
                    objemp.TotalSalary = GetTotalSalaryPackageProfileBYEMPID() + _TotalSalary;

                }
                if (RBTINCREMENT.Checked == true)
                {
                    objemp.Type = RBTINCREMENT.Text.ToUpper();
                    objemp.BasicSalary = Convert.ToDecimal(txtAmount.Text.Trim());
                    _TotalSalary = Convert.ToDecimal(txtAmount.Text.Trim());
                    objemp.TotalSalary = GetTotalSalaryPackageProfileBYEMPID() + _TotalSalary;

                }
                if (rbtDecreament.Checked == true)
                {
                    objemp.Type = rbtDecreament.Text.ToUpper();
                    objemp.BasicSalary = -Convert.ToDecimal(txtAmount.Text.Trim());
                    _TotalSalary = Convert.ToDecimal(txtAmount.Text.Trim());
                    objemp.TotalSalary = GetTotalSalaryPackageProfileBYEMPID() - _TotalSalary;


                }
                if (rbtdirectsummary.Checked == true)
                {
                    objemp.Type = rbtdirectsummary.Text.ToUpper();
                    objemp.BasicSalary = -Convert.ToDecimal(txtAmount.Text.Trim());
                    _TotalSalary = Convert.ToDecimal(txtAmount.Text.Trim());
                    objemp.TotalSalary = _TotalSalary;


                }

                try
                {
                    balemp.Insert_HRemployeeSalaryProfile("Insert_HRemployeeSalaryProfile", objemp);
                    balemp.InsertHistrySalaryINcrement("InsertHistrySalaryINcrement", Convert.ToDecimal(txtAmount.Text.Trim()), Common.UserID, objemp.Type, Convert.ToInt32(txtempid.Text.Trim()), ddlsalaryPackageType.Text.Trim(), objemp.Startingdate);
                    SalaryHistryUpdateAfterIncreamentOrdecrement(objemp.Startingdate, objemp.Type);


                    GetSalaryPackageProfileBYEMPID(); Getsummaryofsalaryemployee();
                    ClearBasicSalary();
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

        public void SalaryHistryUpdateAfterIncreamentOrdecrement(DateTime _startingdate, string _type)
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = balemp.GetSalaryHistryAFterIncrement("GetSalaryHistryAFterIncrement", Convert.ToInt32(txtempid.Text.Trim().ToUpper()), _startingdate, Common.factoryid);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    balemp.InsertHistrySalaryINcrement("InsertHistrySalaryINcrement", Convert.ToDecimal(dt.Rows[i]["AMOUNT"].ToString()), Common.UserID, _type, Convert.ToInt32(txtempid.Text.Trim()), dt.Rows[i]["PACKAGENAME"].ToString(), _startingdate);
                }
            }


        }
        private void ClearBasicSalary()
        {
            txtempid.Text = "";
            txtbasicsalarycomment.Text = "";

        }
        private void GetSalaryPackageProfile()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetSalaryPackageProfile("GetSalaryPackageProfile1");
            if (dt.Rows.Count > 0)
            {
                ddlsalaryPackageType.DataSource = dt;
                ddlsalaryPackageType.DisplayMember = "PackageName";
                ddlsalaryPackageType.ValueMember = "SalaryPackgId";

                ddlsalarypackage_increament.DataSource = dt;
                ddlsalarypackage_increament.DisplayMember = "PackageName";
                ddlsalarypackage_increament.ValueMember = "SalaryPackgId";


            }
        }

        private void bind_currencyname()
        {




            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetSalaryPackageProfile("Bind_Currency");
            if (dt.Rows.Count > 0)
            {
                ddlcurrency.DataSource = dt;
                ddlcurrency.DisplayMember = "currencyname";
                ddlcurrency.ValueMember = "currencyid";
                ddlcurrency.Text = "AED";

                ddlcurrency_Increment.DataSource = dt;
                ddlcurrency_Increment.DisplayMember = "currencyname";
                ddlcurrency_Increment.ValueMember = "currencyid";
                ddlcurrency_Increment.Text = "AED";


            }

        }

        private void btnsave_Incre_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            if (Validation_Increament().Equals(true))
            {
                //Insert_HRemployeeSalaryProfile
                objemp.Empid = Convert.ToInt32(txtempid_increment.Text.Trim());
                objemp.Salarypackagetype = Convert.ToInt32(ddlsalarypackage_increament.SelectedValue.ToString().Trim());
                objemp.Regid = Common.UserID;
                objemp.IsActive = true;
                objemp.Entrydatetime = DateTime.Now;
                objemp.SalaryComment = TXTINCREAMENTCOMMENT.Text.Trim().ToUpper();
                objemp.Increamentamount = Convert.ToDecimal(txtAmount_Increment.Text.Trim());
                objemp.Currencyid = Convert.ToInt32(ddlcurrency.SelectedValue.ToString());
                objemp.Startingdate = Convert.ToDateTime(dtpstartingdate.Text.Trim());
                objemp.Fcyid = Common.factoryid;
                objemp.TotalSalary = GetTotalSalaryPackageProfileBYEMPID();


                try
                {
                    balemp.Insert_HRemployeeIncrementHistry("Insert_HRemployeeIncrementHistry", objemp);
                    GetEmployeeIncrementListbyempid();
                    txtempid_increment.Text = "";
                    txtAmount_Increment.Text = "";
                    TXTINCREAMENTCOMMENT.Text = "";
                    txtempid_increment.Focus();

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }

        }

        private decimal GetTotalSalaryPackageProfileBYEMPID()
        {
            decimal _ttlamt = decimal.Zero;
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();

            dt = balemp.GetTotalSalaryPackageProfileBYEMPID("GetTotalSalaryPackageProfileBYEMPID", Convert.ToInt32(txtempid.Text.Trim().ToUpper()), Common.factoryid);
            if (dt.Rows.Count > 0)
            {
                _ttlamt = Convert.ToDecimal(dt.Rows[0][0].ToString());
            }
            return _ttlamt;

        }

        private void GetSalaryPackageProfileBYEMPID()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            gvSalaryPackage.DataSource = dt;
            dt = balemp.GetSalaryPackageProfileBYEMPID("GetSalaryPackageProfileBYEMPID", Convert.ToInt32(txtempid.Text.Trim().ToUpper()), Common.factoryid);
            gvSalaryPackage.DataSource = dt;
            Common.gridcolor2(gvSalaryPackage);
            gvSalaryPackage.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvSalaryPackage.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }

        private void Getsummaryofsalaryemployee()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            gvSummarySalary.DataSource = dt;
            dt = balemp.Getsummaryofsalaryemployee("Getsummaryofsalaryemployee", Convert.ToInt32(txtempid.Text.Trim().ToUpper()), Common.factoryid);
            gvSummarySalary.DataSource = dt;
            Common.gridcolor2(gvSummarySalary);
            gvSummarySalary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvSummarySalary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }
        private void GetEmployeeIncrementList()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            gvincrementlist.DataSource = dt;
            dt = balemp.GetEmployeeIncrementListbyempid("GetEmployeeIncrementListbyempid", Convert.ToInt32(txtempid_increment.Text.Trim()));
            gvincrementlist.DataSource = dt;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtempid_increment_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtempid_increment_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GetEmployeeIncrementListbyempid();
            }
        }

        private void GetEmployeeIncrementListbyempid()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvincrementlist.DataSource = dt;
            dt = balemp.GetSalaryPackageProfileBYEMPID("GetEmployeeIncrementListbyempid", Convert.ToInt32(txtempid_increment.Text.Trim()), Common.factoryid);
            gvincrementlist.DataSource = dt;

        }

        private void GetSalaryPackageProfileBYEMPID1()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvSalaryPackage.DataSource = dt;
            dt = balemp.GetSalaryPackageProfileBYEMPID("GetSalaryPackageProfileBYEMPID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
            gvSalaryPackage.DataSource = dt;

        }
        public void retriveimage_db1(Int32 _empid)
        {
            pbemp.Image = null;
            MemoryStream stream = new MemoryStream();
            stream = Common.GetEmployeeImage(_empid);
            if (Convert.ToInt32(stream.Length) > 0)
            {
                pbemp.Image = Image.FromStream(stream);
            }
        }
        private void txtempid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                pbemp.Image = null;
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
                if (dt.Rows.Count > 0)
                {

                    txtempname.Text = dt.Rows[0]["EmpName"].ToString().ToUpper();
                    TXTDEPT.Text = dt.Rows[0]["Categoryname"].ToString().ToUpper();

                    retriveimage_db1(Convert.ToInt32(txtempid.Text));


                }
                GetSalaryPackageProfileBYEMPID(); Getsummaryofsalaryemployee();
            }
        }

        private void EmployeeBasicSalaryHistry_Load(object sender, EventArgs e)
        {
            GetSalaryPackageProfile(); bind_currencyname();
            this.WindowState = FormWindowState.Maximized;
            txtempid.Focus();

        }

        private void gvSalaryPackage_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }

        private void gvSalaryPackage_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvSummarySalary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();

            System.Data.DataTable dt = new System.Data.DataTable();
            dt = balemp.GetsalaryHistryPrint("GetsalaryHistryPrint", Convert.ToInt32(txtempid.Text.Trim().ToUpper()), Common.factoryid);

            if (dt.Rows.Count > 0)
            {
                this.Enabled = true;
                BAL_booking bal1 = new BAL_booking();
                System.Data.DataTable dt1 = new System.Data.DataTable();
                dt1 = balemp.SummaryOFSalarybyempid("SummaryOFSalarybyempid", Convert.ToInt32(txtempid.Text.Trim().ToUpper()), Common.factoryid);
                System.Data.DataSet dt11 = new DataSet();
                dt11 = balemp.GettotalLeavebyEmpid("GettotalLeavebyEmpid", Convert.ToInt32(txtempid.Text.Trim().ToUpper()), Common.factoryid);

                rptViewer r = new rptViewer();
                r.View_Report_SalaryPrint("SALARYPROFILE", "", dt, "P", dt1, dt11);
                r.Show();
            }
            else
            {

                this.Enabled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            foreach (DataGridViewRow dr in gvSalaryPackage.Rows)
            {
                HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();


                //Insert_HRemployeeSalaryProfile
                objemp.Empid = Convert.ToInt32(txtempid.Text.Trim());
                objemp.Regid = Common.UserID;
                objemp.IsActive = true;
                objemp.Startingdate = Convert.ToDateTime(dr.Cells["STARTING DATE"].Value.ToString());
                objemp.Fcyid = Common.factoryid;
                objemp.Type = Convert.ToString(dr.Cells["TYPE"].Value.ToString());
                objemp.Amount = Convert.ToDecimal(dr.Cells["AMOUNT"].Value.ToString());
                //objemp.TotalSalary = GetTotalSalaryPackageProfileBYEMPID() + _TotalSalary;


                try
                {
                    balemp.InsertHistrySalaryINcrement("InsertHistrySalaryINcrement", Convert.ToDecimal(objemp.Amount), Common.UserID, objemp.Type, Convert.ToInt32(txtempid.Text.Trim()), Convert.ToString(dr.Cells["packagename"].Value.ToString()), objemp.Startingdate);
                    SalaryHistryUpdateAfterIncreamentOrdecrement(objemp.Startingdate, objemp.Type);

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }
    }
}
