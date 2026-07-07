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
    public partial class EmployeeGetPassList : Form
    {
        public EmployeeGetPassList()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Add GetPass Employee List
            HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();

            obj.Empid = Convert.ToInt32(txtempid.Text.Trim());
            obj.Togo = txttogo.Text.Trim().ToUpper();
            obj.Outdate = txtfrom.Text.Trim();
            obj.Indate = txtto.Text.Trim();
            obj.Statementgatepass = txtStatement.Text.Trim().ToUpper() + " "  + txttogo.Text.Trim().ToUpper() + textBox3.Text.Trim() + " " + txtfrom.Text.Trim() + textBox6.Text.Trim() + " " + txtto.Text.Trim();
            obj.Regid = Common.UserID;
            obj.IsActive = true;
            try
            {
                bal.Insert_GetPassItemList("Insert_GetPassItemList", obj);
                GetPassListbyEmpIDbyzero();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }


        }

        private void GetPassListbyEmpIDbyzero()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetPassListbyEmpID("GetPassListbyEmpID");
            gvGetPassItemList.DataSource = dt;
            Common.gridcolor2(gvGetPassItemList);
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
                DataTable dtabsentlist = new DataTable();
                lblempleave.Text = "LEAVE DETAILS :";
                retriveimage_db1(Convert.ToInt32(txtempid.Text.Trim()));
                dtabsentlist = bal.GetVacationFullDetailsbyEmpID1("GetAbsentDetailsListbyempid", Convert.ToInt32(txtempid.Text.Trim()));
                if (dtabsentlist.Rows.Count > 0)
                {


                    lblempleave.Text = "EMP ID : " + txtempid.Text + " ABSENT DETAILS";
                    gvabsentlist.DataSource = dtabsentlist; Common.gridcolor2(gvabsentlist);
                    gvabsentlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    bal = new HR_BAL_ADD_EMPLOYEE();
                    DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
                    dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(txtempid.Text.Trim()), Common.factoryid);
                    gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);
                }
            }
        }

        private void txtfrom_TextChanged(object sender, EventArgs e)
        {

        }

        private void EmployeeGetPassList_Load(object sender, EventArgs e)
        {
            GetPassListbyEmpIDbyzero();
        }

        private void btnissuedgetpass_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();

            obj.GetPassIssueddate = Convert.ToDateTime(dtpissueddate.Text.Trim());
            obj.Regid = Common.UserID;
            obj.IsActive = true;
            
            try
            {
                bal.Insert_GetPassList("Insert_GetPassList", obj);
                updategetpassid();
                GetPassListbyEmpIDbyzero();

                if (DialogResult.Yes == MessageBox.Show("Do You want to Take Print  - GATE PASS?", "GATE PASS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    DataTable dtreport = new DataTable();
                    bal = new HR_BAL_ADD_EMPLOYEE();
                    dtreport = bal.GetPassID1("gETPASSLIST", Convert.ToInt32(LBLGATEPASSID.Text.Trim()));
                    //getsummarylistbyinvoicenoFARAHONY
                    if (dtreport.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report_HR("getpass", "", dtreport, "P");
                        
                        r.Show();
                    }
                }


            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }


        }

        private void updategetpassid()
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            dt = bal.GetPassID("GetPassID");
            if (dt.Rows.Count > 0)
            {
                LBLGATEPASSID.Text = dt.Rows[0][0].ToString();
                bal.UpdateGetPassIDbyzeron("UpdateGetPassIDbyzeron", Convert.ToInt32(dt.Rows[0][0].ToString()));
            }

        }
    }
}
