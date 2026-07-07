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
    public partial class EmployeeDisiplinaryList : Form
    {
        public EmployeeDisiplinaryList()
        {
            InitializeComponent();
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
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
                dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtempid.Text.Trim()),Common.factoryid);
                gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);
                GetDisiplinaryListbyEmpID();
                retriveimage_db1(Convert.ToInt32(txtempid.Text.Trim()));
              
            }
        }
        private void bind_currencyname()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var query1 = (from x in context.currencydetails
                          orderby x.currencyid descending
                          select new
                          {
                              x.currencyid,
                              x.currencyname,
                          }).ToList();

            ddlcurrency.DataSource = query1;
            ddlcurrency.DisplayMember = "currencyname";
            ddlcurrency.ValueMember = "currencyid";
            ddlcurrency.Text = "AED";

        }
        private void EmployeeDisiplinaryList_Load(object sender, EventArgs e)
        {
            bind_currencyname();
            GetDisiplinaryList();
            BIND_DISIPLINARYSUBJECT();
            GetDisplinaryListbysubectid();
            this.WindowState = FormWindowState.Maximized;
            
        }

        private void BIND_DISIPLINARYSUBJECT()
        {
            HR_BAL_ADD_MASTER bal=new HR_BAL_ADD_MASTER ();
            DataTable dt = new DataTable();

            dt = bal.GetMainCtgList("GetDisiplinarySUBJList");
            if(dt.Rows.Count > 0)
            {
                txtSubjectName.DataSource = dt;
                txtSubjectName.DisplayMember = "subjectname";
                txtSubjectName.ValueMember="disipsubjectid";

            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            //Insert Disciplinery List
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();

            objemp.Empid = Convert.ToInt32(txtempid.Text.Trim());
            objemp.Subjectname = txtSubjectName.Text.Trim().ToUpper();
            objemp.Statement = txtStatement.Text.Trim().ToUpper();
            objemp.Regid = Common.UserID;
            objemp.Datetime = DateTime.Now;
            objemp.IsActive = true;
            objemp.Currencyid = Convert.ToInt32(ddlcurrency.SelectedValue.ToString());
            objemp.Fineamt = Convert.ToDecimal(txtfineamt.Text.Trim());

            try
            {
                balemp.Insert_Disiplinery("Insert_Disiplinery", objemp);

                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                DataTable dtmain = new DataTable();
                gvEmpList.DataSource = dt;
                dt = bal.GetDisplinaryList_Report_EmpID("GetDisplinaryList_Report_EmpID", Convert.ToInt32(txtempid.Text.Trim()));
                gvEmpList.DataSource = dt;
                dtmain = dt;
                rptViewer r = new rptViewer();
                if (dtmain.Rows.Count > 0)
                {
                    r.View_Report_HR("employeememo_Report", "", dtmain, "P");
                    r.Show();
                }
                else
                {
                    MessageBox.Show("Details Not Found...! Please Check Below Grid Panel..");
                }

                GetDisiplinaryList(); BIND_DISIPLINARYSUBJECT();

               
                CLEAR();

                //if (DialogResult.Yes == MessageBox.Show("Do You want to Take Print  - GATE PASS?", "GATE PASS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                //{

                //    DataTable dtreport = new DataTable();
                //    bal = new HR_BAL_ADD_EMPLOYEE();
                //    dtreport = bal.GetPassID1("gETPASSLIST", Convert.ToInt32(LBLGATEPASSID.Text.Trim()));
                //    //getsummarylistbyinvoicenoFARAHONY
                //    if (dtreport.Rows.Count > 0)
                //    {
                //        rptViewer r = new rptViewer();
                //        r.View_Report_HR("getpass", "", dtreport, "P");

                //        r.Show();
                //    }
                //}

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void CLEAR()
        {
            txtempid.Text = "";
            txtfineamt.Text = "0";
            txtStatement.Text = "";
            txtSubjectName.Text = "";
            txtempid.Focus();
        }

        private void GetDisiplinaryList()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvDisiplinaryAction.DataSource = dt;
            dt = balemp.GetSubectDisplinaryList("GetSubectDisplinaryList");
            txtSubjectName.DataSource = dt;
            txtSubjectName.DisplayMember = "SUBJECTNAME";
            txtSubjectName.ValueMember = "SUBJECTNAME";
        }
        private void GetDisiplinaryListbyEmpID()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvDisiplinaryAction.DataSource = dt;
            dt = balemp.GetEmployeeListbyEmpID("GetDisplinaryListbyempidOnlyPending", Convert.ToInt32(txtempid.Text.Trim()),Common.factoryid);
            gvDisiplinaryAction.DataSource = dt;
            Common.gridcolor2(gvDisiplinaryAction);
        }
        private void GetDisplinaryListbysubectid()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = balemp.GetDisplinaryListbysubectid("GetDisplinaryListbysubectid", txtSubjectName.Text.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                txtStatement.Text = dt.Rows[0][0].ToString().ToUpper();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            CLEAR();
        }

        private void txtempid_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSubjectName_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetDisplinaryListbysubectid();
        }

        private void txtSubjectName_SelectedValueChanged(object sender, EventArgs e)
        {
            GetDisplinaryListbysubectid();
        }
    }
}
