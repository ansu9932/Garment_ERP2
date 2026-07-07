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
    public partial class EMPLOYEEVIEW_INDIA : Form
    {
        public Int32 _empid = 0;
        public EMPLOYEEVIEW_INDIA()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnsearchpanel_Click(object sender, EventArgs e)
        {
            if (pnlempnamelist.Visible == false)
            {
                pnlempnamelist.Visible = true;
                pnlempnamelist.BringToFront();
                txtsearchempname.Focus();
            }
            else if (pnlempnamelist.Visible = true)
            {
                pnlempnamelist.Visible = false;


            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvEmpList.Columns.Clear();
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
                dt = bal.GetEmployeeListbyidd("GetEmployeeListbyidd", Convert.ToInt32(textBox1.Text.Trim().ToUpper()), Common.factoryid);
                gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

                gvEmpList.Columns.Add(btn2);
                btn2.HeaderText = "View";
                btn2.Text = "View";
                btn2.Name = "btnView";
                btn2.Width = 90;
                btn2.UseColumnTextForButtonValue = true;
            }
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

        private void txtsearchempname_TextChanged(object sender, EventArgs e)
        {
            gvEmpList.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvEmpList.DataSource = dt;
            dt = bal.GetEmployeeListbyname("GetEmployeeListbyname", txtsearchempname.Text.Trim().ToUpper(), Common.factoryid);
            gvEmpList.DataSource = dt; Common.gridcolor2(gvEmpList);
            gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

            gvEmpList.Columns.Add(btn2);
            btn2.HeaderText = "View";
            btn2.Text = "View";
            btn2.Name = "btnView";
            btn2.Width = 90;
            btn2.UseColumnTextForButtonValue = true;
        }

        private void gvEmpList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvEmpList.Columns["btnView"].Index && e.RowIndex >= 0)
            {
                _empid = Convert.ToInt32(gvEmpList["empid", e.RowIndex].Value.ToString());

                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(_empid), Common.factoryid);
                if (dt.Rows.Count > 0)
                {
                    TXTEMPID.Text = dt.Rows[0]["EmpID"].ToString().ToUpper();
                    txtempname.Text = dt.Rows[0]["EmpName"].ToString().ToUpper();
                    txtfcyname.Text = dt.Rows[0]["factoryname"].ToString().ToUpper();
                    txtdesignation.Text = dt.Rows[0]["DesignationName"].ToString().ToUpper();
                    //txtcityname.Text = dt.Rows[0]["cityname"].ToString().ToUpper();
                    TXTOPERATION.Text = dt.Rows[0]["operationname"].ToString().ToUpper();
                    TXTCOUNTRY.Text = dt.Rows[0]["countryname"].ToString().ToUpper();
                    txtpassportnumber.Text = dt.Rows[0]["PassportNumber"].ToString().ToUpper();
                    TXTGENDER.Text = dt.Rows[0]["GENDER"].ToString().ToUpper();
                    //txtlname.Text = dt.Rows[0]["lastname"].ToString().ToUpper();
                    TXTDOJ.Text = dt.Rows[0]["DOJ"].ToString().ToUpper();
                    TXTDEPT.Text = dt.Rows[0]["Categoryname"].ToString().ToUpper();

                    _TXTPFNUMBER.Text = dt.Rows[0]["PF NUMBER"].ToString().ToUpper();
                    _TXTPANCARDNO.Text = dt.Rows[0]["PAN CARDNO"].ToString().ToUpper();
                    _TXTaDHARCARDNO.Text = dt.Rows[0]["ADHAR CARDNO"].ToString().ToUpper();
                    _TXTDOB.Text = dt.Rows[0]["DOB"].ToString().ToUpper();
                    TXTDOJ.Text = dt.Rows[0]["DOJ"].ToString().ToUpper();
                    txtpassportnumber.Text = dt.Rows[0]["PassportNumber"].ToString().ToUpper();
                    TXTGENDER.Text = dt.Rows[0]["GENDER"].ToString().ToUpper();
                    TXTCOUNTRY.Text = dt.Rows[0]["countryname"].ToString().ToUpper();


                    retriveimage_db1(Convert.ToInt32(TXTEMPID.Text));
                    this.WindowState = FormWindowState.Normal;
                    pnlempnamelist.Visible = false;

                    GetSalaryProfileList(Convert.ToInt32(TXTEMPID.Text));

                    GetAdvanceLoanList(Convert.ToInt32(TXTEMPID.Text));



                }
            }
        }
        public void GetSalaryProfileList(Int32 _empid)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            gvSalaryProfile.DataSource = dt;
            dt = bal.CheckSalaryProfileRateListbyempid("GetSalaryProfileRateListbyempid", _empid);
            if (dt.Rows.Count > 0)
            {
                gvSalaryProfile.DataSource = dt;
                Common.gridcolor2(gvSalaryProfile);
            }

        }

        public void GetAdvanceLoanList(Int32 _empid)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            gvAdvance.DataSource = dt;
            dt = bal.CheckSalaryProfileRateListbyempid("GetAdvanceLoanListbyempid1", _empid);
            if (dt.Rows.Count > 0)
            {
                gvAdvance.DataSource = dt;
                Common.gridcolor2(gvAdvance);
            }

        }

        private void EMPLOYEEVIEW_INDIA_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }
    }

}
