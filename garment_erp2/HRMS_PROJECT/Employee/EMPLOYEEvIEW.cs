using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
namespace garment_erp2.HRMS_PROJECT.Employee
{
    public partial class EMPLOYEEvIEW : Form
    {
        public Int32 _empid = 0;
        Int32 _tempempid = 0;
        public EMPLOYEEvIEW()
        {
            InitializeComponent();
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        public void retriveimage_db1(Int32 _empid,Int32 _fcyid)
        {
            pbemp.Image = null;
            MemoryStream stream = new MemoryStream();
            stream = Common.GetEmployeeImage1(_empid,_fcyid);
            if (Convert.ToInt32(stream.Length) > 0)
            {
                pbemp.Image = Image.FromStream(stream);
            }
        }

        public void retriveimage_db(Int32 _empid)
        {

            pbemp.Image = null;
            SqlConnection connect = new SqlConnection(@"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro"); //SqlConnection(@"Data Source=192.168.2.21\SQLEXPRESS;Initial Catalog=te;Integrated Security=True");
            connect.Open();
            SqlCommand command = new SqlCommand("select empimage from HRemployeeImageList where empid='" + _empid + "'", connect);
            //for retrieving the image field in SQL SERVER EXPRESS
            //Database you should first bring
            //that image in DataList or DataTable
            //then add the content to the byte[] array.
            //That's ALL!
            SqlDataAdapter dp = new SqlDataAdapter(command);
            DataSet ds = new DataSet("MyImages");

            byte[] MyData = new byte[0];

            dp.Fill(ds, "MyImages");
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow myRow;
                myRow = ds.Tables["MyImages"].Rows[0];

                MyData = (byte[])myRow["empimage"];

                MemoryStream stream = new MemoryStream(MyData);
                //With the code below, you are in fact converting the byte array of image
                //to the real image.
                pbemp.Image = Image.FromStream(stream);
                connect.Close();
            }
        }

        private void EMPLOYEEvIEW_Load(object sender, EventArgs e)
        {
            //HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            //DataTable dt = new DataTable();
            //dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(_empid), Common.factoryid);
            //if (dt.Rows.Count > 0)
            //{
            //    TXTEMPID.Text = dt.Rows[0]["EmpID"].ToString().ToUpper();
            //    txtempname.Text = dt.Rows[0]["EmpName"].ToString().ToUpper();
            //    txtfcyname.Text = dt.Rows[0]["factoryname"].ToString().ToUpper();
            //    txtdesignation.Text = dt.Rows[0]["DesignationName"].ToString().ToUpper();
            //    txtcityname.Text = dt.Rows[0]["cityname"].ToString().ToUpper();
            //    txtstate.Text = dt.Rows[0]["statename"].ToString().ToUpper();
            //    txtcountryname.Text = dt.Rows[0]["countryname"].ToString().ToUpper();
            //    txtvisanumber.Text = dt.Rows[0]["visanumber"].ToString().ToUpper();
            //    txtvisaexpiredate.Text = dt.Rows[0]["expirevisadate"].ToString().ToUpper();
            //    txtpassportnumber.Text = dt.Rows[0]["PassportNumber"].ToString().ToUpper();
            //    txtpassportexpiredate.Text = dt.Rows[0]["PassportExpireDate"].ToString().ToUpper();
            //    txtfname.Text = dt.Rows[0]["firstname"].ToString().ToUpper();
            //    txtlname.Text = dt.Rows[0]["lastname"].ToString().ToUpper();

            //    retriveimage_db1(Convert.ToInt32(TXTEMPID.Text));
            //    this.WindowState = FormWindowState.Normal;
            //    pnlempnamelist.Visible = false;

            //    DataTable dthistry = new DataTable();
            //    dthistry = bal.GetEmployeeHistryListbyID("GetEmployeeHistryListbyID", Convert.ToInt32(dt.Rows[0]["tempEmpID"].ToString().ToUpper()));
            //    gvVisaApplicantDetails.DataSource = dthistry;
            //    GvVisaAttestation.DataSource = dthistry;
            //    GvVisaStamping.DataSource = dthistry;

            //    DataTable dtvacationlist = new DataTable();
            //    dtvacationlist = bal.GetVacationListbybyEmpID("GetVacationListbybyEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()));
            //    gvVacationList.DataSource = dtvacationlist;
            //    Common.gridcolor2(gvVacationList);

            //    DataTable dtdisplinary = new DataTable(); gvDisiplinaryAction.DataSource = dt;
            //    dtdisplinary = bal.GetEmployeeListbyEmpID("GetDisplinaryListbyempid", Convert.ToInt32(TXTEMPID.Text.Trim()), Common.factoryid);
            //    gvDisiplinaryAction.DataSource = dtdisplinary;
            //    Common.gridcolor2(gvDisiplinaryAction);



            //    DataTable dtINSURANCE = new DataTable();
            //    bal = new HR_BAL_ADD_EMPLOYEE();
            //    dtINSURANCE = new DataTable(); gvinsuranceList.DataSource = dt;
            //    dtINSURANCE = bal.GetVacationListbybyEmpID("GetInsuranceListByEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()));
            //    gvinsuranceList.DataSource = dt;
            //    Common.gridcolor2(gvinsuranceList);
            //}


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
                txtvisaexpiredate.Text = dt.Rows[0]["expirevisadate"].ToString().ToUpper();
                txtpassportnumber.Text = dt.Rows[0]["PassportNumber"].ToString().ToUpper();
                txtpassportexpiredate.Text = dt.Rows[0]["PassportExpireDate"].ToString().ToUpper();
                TXTGENDER.Text = dt.Rows[0]["GENDER"].ToString().ToUpper();
                //txtlname.Text = dt.Rows[0]["lastname"].ToString().ToUpper();
                txtsaifzoneid.Text = dt.Rows[0]["saifzoneid"].ToString().ToUpper();
                txtemirateIDno.Text = dt.Rows[0]["emirateIDnumber"].ToString().ToUpper();
                TXTEMIRATEIDEXPIREDATE.Text = dt.Rows[0]["EmirateIDExpireDate"].ToString().ToUpper();

                txthealthcardIdNumber.Text = dt.Rows[0]["healthCardIDNumber"].ToString().ToUpper();
                TXTHEALTHCARDEXPIREDATE.Text = dt.Rows[0]["HealthCardIDNumberExpireDate"].ToString().ToUpper();
                TXTDOJ.Text = dt.Rows[0]["DOJ"].ToString().ToUpper();
                TXTDEPT.Text = dt.Rows[0]["Categoryname"].ToString().ToUpper();


                retriveimage_db1(Convert.ToInt32(TXTEMPID.Text),0);
                this.WindowState = FormWindowState.Normal;
                pnlempnamelist.Visible = false;

                DataTable dthistry = new DataTable();
                dthistry = bal.GetEmployeeHistryListbyID("GetEmployeeHistryVisaListbyID1", Convert.ToInt32(dt.Rows[0]["tempEmpID"].ToString().ToUpper()));
                gvVisaApplicantDetails.DataSource = dthistry;
                GvVisaStamping.DataSource = dthistry;

                DataTable dtvacationlist1 = new DataTable();
                DataTable dtvacationlist = new DataTable();
                dtvacationlist = bal.GetVacationFullDetailsbyEmpID1("GETVACATIONDETAILSBYID", Convert.ToInt32(TXTEMPID.Text.Trim()));
                
                gvVacationList.DataSource = dtvacationlist;
                Common.gridcolor2(gvVacationList);
                dtvacationlist1 = bal.GetVacationFullDetailsbyEmpID1("GetVacationFullDetailsbyEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()));


                DataTable dtdisplinary = new DataTable(); gvDisiplinaryAction.DataSource = dt;
                dtdisplinary = bal.GetEmployeeListbyEmpID("GetDisplinaryListbyempid", Convert.ToInt32(TXTEMPID.Text.Trim()), Common.factoryid);
                gvDisiplinaryAction.DataSource = dtdisplinary;
                Common.gridcolor2(gvDisiplinaryAction);



                DataTable dtINSURANCE = new DataTable();
                bal = new HR_BAL_ADD_EMPLOYEE();
                dtINSURANCE = new DataTable(); gvinsuranceList.DataSource = dtINSURANCE;
                dtINSURANCE = bal.GetEmployeeListbyEmpID("GetInsuranceListByEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()), Common.factoryid);
                gvinsuranceList.DataSource = dtINSURANCE;
                Common.gridcolor2(gvinsuranceList);


                DataTable dtticketdetails = new DataTable();
                bal = new HR_BAL_ADD_EMPLOYEE();
                gvTicketSystem.DataSource = dtticketdetails;
                dtticketdetails = new DataTable(); gvTicketSystem.DataSource = dtticketdetails;
                dtticketdetails = bal.GetTicketByEmpID("GetTicketByEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()));
                gvTicketSystem.DataSource = dtticketdetails;
                Common.gridcolor2(gvTicketSystem);



                DataTable dtbasicSalary = new DataTable();
                bal = new HR_BAL_ADD_EMPLOYEE();
                dtbasicSalary = new DataTable(); gvBasicSalaryList.DataSource = dtbasicSalary;
                dtbasicSalary = bal.GetEmployeeListbyEmpID("GetSalaryPackageProfileBYEMPID", Convert.ToInt32(TXTEMPID.Text.Trim()), Common.factoryid);
                gvBasicSalaryList.DataSource = dtbasicSalary;
                Common.gridcolor2(gvBasicSalaryList);

                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtSalarySumm = new DataTable();
                gvSalarySummary.DataSource = dtSalarySumm;
                dtSalarySumm = balemp.Getsummaryofsalaryemployee("Getsummaryofsalaryemployee", Convert.ToInt32(TXTEMPID.Text.Trim().ToUpper()), Common.factoryid);
                gvSalarySummary.DataSource = dtSalarySumm;
                Common.gridcolor2(gvSalarySummary);
                gvSalarySummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvSalarySummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                DataTable dtAutoGraduty = new DataTable();
                bal = new HR_BAL_ADD_EMPLOYEE();
                dtAutoGraduty = new DataTable(); GvGradutiy.DataSource = dtAutoGraduty;
                dtAutoGraduty = bal.AutoCalculateLeaveSalaryAndGradutity("AutoCalculateLeaveSalaryAndGradutity", Convert.ToInt32(TXTEMPID.Text.Trim()), Common.factoryid);
                GvGradutiy.DataSource = dtAutoGraduty;
                Common.gridcolor2(GvGradutiy);




                bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dtabsentlist = new DataTable();
                dtabsentlist = bal.GetVacationFullDetailsbyEmpID1("GetAbsentDetailsListbyempid", Convert.ToInt32(TXTEMPID.Text.Trim()));
                gvabsentlist.DataSource = dtabsentlist; Common.gridcolor2(gvabsentlist);
                gvabsentlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                GetLeaveDetailsbyEmpID();
                GetemployeeVisaRenewalList();
                bind_leavesalaryhistry(Convert.ToInt32(TXTEMPID.Text.Trim())); 
                DataGridViewButtonColumn btnvaca = new DataGridViewButtonColumn();

                gvVacationList.Columns.Add(btnvaca);
                btnvaca.HeaderText = "View";
                btnvaca.Text = "View";
                btnvaca.Name = "btnView";
                btnvaca.Width = 90;
                btnvaca.UseColumnTextForButtonValue = true;
                this.WindowState = FormWindowState.Maximized;
                this.CenterToScreen();
                TXTEMPID.Enabled = true;

            }
        }
        
        private void GetemployeeVisaRenewalList()
        {
            if (TXTEMPID.Text != "")
            {


                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); GVVISAHISTRYLIST.DataSource = dt;
                dt = balemp.GetemployeeVisaRenewalList("GetemployeeVisaRenewalList", Convert.ToInt32(TXTEMPID.Text.Trim()));
                GVVISAHISTRYLIST.DataSource = dt;
                Common.gridcolor2(GVVISAHISTRYLIST);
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
        private void GetLeaveDetailsbyEmpID()
        {
            if (TXTEMPID.Text != "")
            {


                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvyearlylist.DataSource = dt;
                DataTable dtsum = new DataTable();
                dt = balemp.GetVacationListbyUnaproved("GetLeaveDetailsbyEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()));
                dtsum = balemp.GetsumLeaveDetailsbyEmpID("GetsumLeaveDetailsbyEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()));
                gvyearlylist.DataSource = dt;
                Common.gridcolor2(gvyearlylist);
                if (dtsum.Rows.Count > 0)
                {
                    lbltotalleave.Text = dtsum.Rows[0][0].ToString();
                }
            }
        }

        private void gvEmpList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvEmpList.Columns["btnView"].Index && e.RowIndex >= 0)
            {
                Int32 _fcyid = 0;
                _empid = Convert.ToInt32(gvEmpList["empid", e.RowIndex].Value.ToString());

                _fcyid = Convert.ToInt32(gvEmpList["fcyid", e.RowIndex].Value.ToString());

                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                dt = bal.GetEmployeeListbyEmpID("GetEmployeeListbyEmpID", Convert.ToInt32(_empid), _fcyid);
                if (dt.Rows.Count > 0)
                {
                    TXTEMPID.Text = dt.Rows[0]["EmpID"].ToString().ToUpper();
                    txtempname.Text = dt.Rows[0]["EmpName"].ToString().ToUpper();
                    txtfcyname.Text = dt.Rows[0]["factoryname"].ToString().ToUpper();
                    txtdesignation.Text = dt.Rows[0]["DesignationName"].ToString().ToUpper();
                    //txtcityname.Text = dt.Rows[0]["cityname"].ToString().ToUpper();
                    TXTOPERATION.Text = dt.Rows[0]["operationname"].ToString().ToUpper();
                    TXTCOUNTRY.Text = dt.Rows[0]["countryname"].ToString().ToUpper();
                    txtvisaexpiredate.Text = dt.Rows[0]["expirevisadate"].ToString().ToUpper();
                    txtpassportnumber.Text = dt.Rows[0]["PassportNumber"].ToString().ToUpper();
                    txtpassportexpiredate.Text = dt.Rows[0]["PassportExpireDate"].ToString().ToUpper();
                    TXTGENDER.Text = dt.Rows[0]["GENDER"].ToString().ToUpper();
                    //txtlname.Text = dt.Rows[0]["lastname"].ToString().ToUpper();
                    txtsaifzoneid.Text = dt.Rows[0]["saifzoneid"].ToString().ToUpper();
                    txtemirateIDno.Text = dt.Rows[0]["emirateIDnumber"].ToString().ToUpper();
                    TXTEMIRATEIDEXPIREDATE.Text = dt.Rows[0]["EmirateIDExpireDate"].ToString().ToUpper();

                    txthealthcardIdNumber.Text = dt.Rows[0]["healthCardIDNumber"].ToString().ToUpper();
                    TXTHEALTHCARDEXPIREDATE.Text = dt.Rows[0]["HealthCardIDNumberExpireDate"].ToString().ToUpper();
                    TXTDOJ.Text = dt.Rows[0]["DOJ"].ToString().ToUpper();
                    TXTDEPT.Text = dt.Rows[0]["Categoryname"].ToString().ToUpper();

                    _tempempid = Convert.ToInt32(dt.Rows[0]["tempEmpID"].ToString().ToUpper());
                    retriveimage_db1(Convert.ToInt32(TXTEMPID.Text),_fcyid);
                    this.WindowState = FormWindowState.Normal;
                    pnlempnamelist.Visible = false;

                    GvVisaStamping.DataSource = null;
                    gvvisacost.DataSource = null;
                        
                    DataTable dthistry = new DataTable();
                    DataTable dthistry1 = new DataTable();
                    DataTable dthistry2 = new DataTable();
                    dthistry = bal.GetEmployeeHistryListbyID("GetEmployeeHistryVisaListbyID1", Convert.ToInt32(dt.Rows[0]["tempEmpID"].ToString().ToUpper()));
                    gvVisaApplicantDetails.DataSource = dthistry;
                    Common.gridcolor2(gvVisaApplicantDetails);
                    
                    gvVisaApplicantDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    
                    //dthistry1 = bal.VisaExpencecharges("VisaExpencecharges", Convert.ToInt32(dt.Rows[0]["tempEmpID"].ToString().ToUpper()));
                    //GvVisaStamping.DataSource = dthistry1;
                    //Common.gridcolor2(GvVisaStamping);
                    //GvVisaStamping.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    //dthistry2 = bal.VisaExpencecharges("VisaCostbytempempid", Convert.ToInt32(TXTEMPID.Text.Trim()));
                    //gvvisacost.DataSource = dthistry2;
                    //Common.gridcolor2(gvvisacost);
                    //gvvisacost.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    DataTable dtvacationlist1 = new DataTable();
                    DataTable dtvacationlist = new DataTable();
                    dtvacationlist = bal.GetVacationFullDetailsbyEmpID1("GETVACATIONDETAILSBYID", Convert.ToInt32(TXTEMPID.Text.Trim()));

                    gvVacationList.DataSource = dtvacationlist;
                    Common.gridcolor2(gvVacationList);
                    dtvacationlist1 = bal.GetVacationFullDetailsbyEmpID1("GetVacationFullDetailsbyEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()));

                    DataTable dtticketdetails = new DataTable();
                    bal = new HR_BAL_ADD_EMPLOYEE();
                    gvTicketSystem.DataSource = dtticketdetails;
                    dtticketdetails = new DataTable(); gvTicketSystem.DataSource = dtticketdetails;
                    dtticketdetails = bal.GetTicketByEmpID("GetTicketByEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()));
                    gvTicketSystem.DataSource = dtticketdetails;
                    Common.gridcolor2(gvTicketSystem);




                    DataTable dtdisplinary = new DataTable(); gvDisiplinaryAction.DataSource = dt;
                    dtdisplinary = bal.GetEmployeeListbyEmpID("GetDisplinaryListbyempid", Convert.ToInt32(TXTEMPID.Text.Trim()), _fcyid);
                    gvDisiplinaryAction.DataSource = dtdisplinary;
                    Common.gridcolor2(gvDisiplinaryAction);



                    DataTable dtINSURANCE = new DataTable();
                    bal = new HR_BAL_ADD_EMPLOYEE();
                    dtINSURANCE = new DataTable(); gvinsuranceList.DataSource = dtINSURANCE;
                    dtINSURANCE = bal.GetEmployeeListbyEmpID("GetInsuranceListByEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()), _fcyid);
                    gvinsuranceList.DataSource = dtINSURANCE;
                    Common.gridcolor2(gvinsuranceList);


                    


                    DataTable dtbasicSalary = new DataTable();
                    bal = new HR_BAL_ADD_EMPLOYEE();
                    dtbasicSalary = new DataTable(); gvBasicSalaryList.DataSource = dtbasicSalary;
                    dtbasicSalary = bal.GetEmployeeListbyEmpID("GetSalaryPackageProfileBYEMPID", Convert.ToInt32(TXTEMPID.Text.Trim()), _fcyid);
                    gvBasicSalaryList.DataSource = dtbasicSalary;
                    Common.gridcolor2(gvBasicSalaryList);

                    HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                    DataTable dtSalarySumm = new DataTable();
                    gvSalarySummary.DataSource = dtSalarySumm;
                    dtSalarySumm = balemp.Getsummaryofsalaryemployee("Getsummaryofsalaryemployee", Convert.ToInt32(TXTEMPID.Text.Trim().ToUpper()), _fcyid);
                    gvSalarySummary.DataSource = dtSalarySumm;
                    Common.gridcolor2(gvSalarySummary);
                    gvSalarySummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvSalarySummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                    DataTable dtAutoGraduty = new DataTable();
                    bal = new HR_BAL_ADD_EMPLOYEE();
                    dtAutoGraduty = new DataTable(); GvGradutiy.DataSource = dtAutoGraduty;
                    dtAutoGraduty = bal.AutoCalculateLeaveSalaryAndGradutity("AutoCalculateLeaveSalaryAndGradutity", Convert.ToInt32(TXTEMPID.Text.Trim()), _fcyid);
                    GvGradutiy.DataSource = dtAutoGraduty;
                    Common.gridcolor2(GvGradutiy);



                    bal = new HR_BAL_ADD_EMPLOYEE();
                    DataTable dtabsentlist = new DataTable();
                    dtabsentlist = bal.GetVacationFullDetailsbyEmpID1("GetAbsentDetailsListbyempid", Convert.ToInt32(TXTEMPID.Text.Trim()));
                    gvabsentlist.DataSource = dtabsentlist; Common.gridcolor2(gvabsentlist);
                    gvabsentlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    GetLeaveDetailsbyEmpID();
                    GetemployeeVisaRenewalList();
                    bind_leavesalaryhistry(Convert.ToInt32(TXTEMPID.Text.Trim()));
                    DataGridViewButtonColumn btnvaca = new DataGridViewButtonColumn();

                    gvVacationList.Columns.Add(btnvaca);
                    btnvaca.HeaderText = "View";
                    btnvaca.Text = "View";
                    btnvaca.Name = "btnView";
                    btnvaca.Width = 90;
                    btnvaca.UseColumnTextForButtonValue = true;

                    TXTEMPID.Enabled = true;

                }
            }
        }
        private void bind_leavesalaryhistry(int _Empid)
        {
            //HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            //DataTable dt = new DataTable();
            //GvGradutiy.DataSource = dt;
            //dt = bal.GetLeaveSalaryHistryByEmPID("GetLeaveSalaryHistryByEmPID", _Empid);
            //GvGradutiy.DataSource = dt; Common.gridcolor2(GvGradutiy);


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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

       

       
        private void gvVacationList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SqlCommand sqlcmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            DataTable dt = new DataTable();
            if (e.ColumnIndex == gvVacationList.Columns["btnView"].Index && e.RowIndex >= 0)
            {
                string _gETFILENAME = string.Empty;
                _gETFILENAME = gvVacationList["filename1", e.RowIndex].Value.ToString() + gvVacationList["extension", e.RowIndex].Value.ToString();

                string _path = Application.StartupPath + "\\TicketEmployeeList\\" + gvVacationList["VACATION ID", e.RowIndex].Value.ToString() + "\\" + _gETFILENAME;
                pdfview.pdfview pdf = new pdfview.pdfview();
                pdf._path = _path;
                //pdf.Show();
                SqlConnection connect = new SqlConnection(@"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro"); //SqlConnection(@"Data Source=192.168.2.21\SQLEXPRESS;Initial Catalog=te;Integrated Security=True");
                connect.Open();

                if (e.ColumnIndex == 0)
                {
                    string id;
                    FileStream FS = null;
                    byte[] dbbyte;

                    //Get selected file ID field
                    id = gvVacationList.Rows[e.RowIndex].Cells[1].Value.ToString();

                    sqlcmd = new SqlCommand("select * from HRemployeevacationDocumentation where vacationid='" + id + "'", connect);
                    da = new SqlDataAdapter(sqlcmd);
                    dt = new DataTable();
                    da.Fill(dt);
                    connect.Close();


                    if (dt.Rows.Count > 0)
                    {
                        //Get a stored PDF bytes
                        dbbyte = (byte[])dt.Rows[0]["fcontent"];

                        //store file Temporarily 
                        string filepath =  "D:\\temp.pdf";


                        //Assign File path create file
                        FS = new FileStream(filepath, System.IO.FileMode.Create);

                        //Write bytes to create file
                        FS.Write(dbbyte, 0, dbbyte.Length);

                        //Close FileStream instance
                        FS.Close();


                        // Open fila after write 

                        //Create instance for process class
                        Process Proc = new Process();

                        //assign file path for process
                        Proc.StartInfo.FileName = filepath;
                        Proc.Start();
                    }
                    connect.Close();
                }

            }
        }


        private void btnPrint_Click(object sender, EventArgs e)
        {
            rptViewer r = new rptViewer();

            DataSet dtreport = new DataSet();
            DataSet dtreport1 = new DataSet();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();

            dtreport = bal.GetVacationFullDetailsbyEmpID("GetVacationFullDetailsbyEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()));
            dtreport1 = bal.GetVacationFullDetailsbyEmpID("GetLeaveyearlybyempid", Convert.ToInt32(TXTEMPID.Text.Trim()));
            if (dtreport.Tables[0].Rows.Count > 0)
            {
                r.View_Report_hrmrs_vacation("REQUSITIONFORVACATION", "", dtreport, dtreport1, "P");
                //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                r.Show();
            }
        }

        private void btnDisiplinary_Click(object sender, EventArgs e)
        {
            rptViewer r = new rptViewer();

            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); 
            dt = balemp.GetDisiplinaryListbyEmpID1("GetDisiplinaryListbyEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()), Common.factoryid);

            if (dt.Rows.Count > 0)
            {
                r.View_Report_HR("employeememo", "", dt, "P");
                //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                r.Show();
            }
        }

        private void tabPage8_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
         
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

        private void TXTDOJ_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpassportnumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click_1(object sender, EventArgs e)
        {

        }

        private void txtemirateIDno_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtvisaexpiredate_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpassportexpiredate_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvEmpList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TXTEMPID_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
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
                    txtvisaexpiredate.Text = dt.Rows[0]["expirevisadate"].ToString().ToUpper();
                    txtpassportnumber.Text = dt.Rows[0]["PassportNumber"].ToString().ToUpper();
                    txtpassportexpiredate.Text = dt.Rows[0]["PassportExpireDate"].ToString().ToUpper();
                    TXTGENDER.Text = dt.Rows[0]["GENDER"].ToString().ToUpper();
                    //txtlname.Text = dt.Rows[0]["lastname"].ToString().ToUpper();
                    txtsaifzoneid.Text = dt.Rows[0]["saifzoneid"].ToString().ToUpper();
                    txtemirateIDno.Text = dt.Rows[0]["emirateIDnumber"].ToString().ToUpper();
                    TXTEMIRATEIDEXPIREDATE.Text = dt.Rows[0]["EmirateIDExpireDate"].ToString().ToUpper();

                    txthealthcardIdNumber.Text = dt.Rows[0]["healthCardIDNumber"].ToString().ToUpper();
                    TXTHEALTHCARDEXPIREDATE.Text = dt.Rows[0]["HealthCardIDNumberExpireDate"].ToString().ToUpper();
                    TXTDOJ.Text = dt.Rows[0]["DOJ"].ToString().ToUpper();
                    TXTDEPT.Text = dt.Rows[0]["Categoryname"].ToString().ToUpper();
                    Int32 _fcyid = 0;
                    _fcyid = Convert.ToInt32(dt.Rows[0]["fcyid"].ToString().ToUpper());

                    _tempempid = Convert.ToInt32(dt.Rows[0]["tempEmpID"].ToString().ToUpper());

                    retriveimage_db1(Convert.ToInt32(TXTEMPID.Text),_fcyid);
                    this.WindowState = FormWindowState.Normal;
                    pnlempnamelist.Visible = false;

                    DataTable dthistry = new DataTable();
                    dthistry = bal.GetEmployeeHistryListbyID("GetEmployeeHistryVisaListbyID1", Convert.ToInt32(dt.Rows[0]["tempEmpID"].ToString().ToUpper()));
                    gvVisaApplicantDetails.DataSource = dthistry;
                    GvVisaStamping.DataSource = dthistry;

                    DataTable dtvacationlist1 = new DataTable();
                    DataTable dtvacationlist = new DataTable();
                    dtvacationlist = bal.GetVacationFullDetailsbyEmpID1("GETVACATIONDETAILSBYID", Convert.ToInt32(TXTEMPID.Text.Trim()));

                    gvVacationList.DataSource = dtvacationlist;
                    Common.gridcolor2(gvVacationList);
                    dtvacationlist1 = bal.GetVacationFullDetailsbyEmpID1("GetVacationFullDetailsbyEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()));


                    DataTable dtdisplinary = new DataTable(); gvDisiplinaryAction.DataSource = dt;
                    dtdisplinary = bal.GetEmployeeListbyEmpID("GetDisplinaryListbyempid", Convert.ToInt32(TXTEMPID.Text.Trim()), _fcyid);
                    gvDisiplinaryAction.DataSource = dtdisplinary;
                    Common.gridcolor2(gvDisiplinaryAction);



                    DataTable dtINSURANCE = new DataTable();
                    bal = new HR_BAL_ADD_EMPLOYEE();
                    dtINSURANCE = new DataTable(); gvinsuranceList.DataSource = dtINSURANCE;
                    dtINSURANCE = bal.GetEmployeeListbyEmpID("GetInsuranceListByEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()), _fcyid);
                    gvinsuranceList.DataSource = dtINSURANCE;
                    Common.gridcolor2(gvinsuranceList);



                    DataTable dtticketdetails = new DataTable();
                    bal = new HR_BAL_ADD_EMPLOYEE();
                    gvTicketSystem.DataSource = dtticketdetails;
                    dtticketdetails = new DataTable(); gvTicketSystem.DataSource = dtticketdetails;
                    dtticketdetails = bal.GetTicketByEmpID("GetTicketByEmpID", Convert.ToInt32(TXTEMPID.Text.Trim()));
                    gvTicketSystem.DataSource = dtticketdetails;
                    Common.gridcolor2(gvTicketSystem);



                    DataTable dtbasicSalary = new DataTable();
                    bal = new HR_BAL_ADD_EMPLOYEE();
                    dtbasicSalary = new DataTable(); gvBasicSalaryList.DataSource = dtbasicSalary;
                    dtbasicSalary = bal.GetEmployeeListbyEmpID("GetSalaryPackageProfileBYEMPID", Convert.ToInt32(TXTEMPID.Text.Trim()), _fcyid);
                    gvBasicSalaryList.DataSource = dtbasicSalary;
                    Common.gridcolor2(gvBasicSalaryList);

                    HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
                    DataTable dtSalarySumm = new DataTable();
                    gvSalarySummary.DataSource = dtSalarySumm;
                    dtSalarySumm = balemp.Getsummaryofsalaryemployee("Getsummaryofsalaryemployee", Convert.ToInt32(TXTEMPID.Text.Trim().ToUpper()), _fcyid);
                    gvSalarySummary.DataSource = dtSalarySumm;
                    Common.gridcolor2(gvSalarySummary);
                    gvSalarySummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvSalarySummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                    DataTable dtAutoGraduty = new DataTable();
                    bal = new HR_BAL_ADD_EMPLOYEE();
                    dtAutoGraduty = new DataTable(); GvGradutiy.DataSource = dtAutoGraduty;
                    dtAutoGraduty = bal.AutoCalculateLeaveSalaryAndGradutity("AutoCalculateLeaveSalaryAndGradutity", Convert.ToInt32(TXTEMPID.Text.Trim()), _fcyid);
                    GvGradutiy.DataSource = dtAutoGraduty;
                    Common.gridcolor2(GvGradutiy);




                    bal = new HR_BAL_ADD_EMPLOYEE();
                    DataTable dtabsentlist = new DataTable();
                    dtabsentlist = bal.GetVacationFullDetailsbyEmpID1("GetAbsentDetailsListbyempid", Convert.ToInt32(TXTEMPID.Text.Trim()));
                    gvabsentlist.DataSource = dtabsentlist; Common.gridcolor2(gvabsentlist);
                    gvabsentlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    GetLeaveDetailsbyEmpID();
                    GetemployeeVisaRenewalList();
                    bind_leavesalaryhistry(Convert.ToInt32(TXTEMPID.Text.Trim()));
                    DataGridViewButtonColumn btnvaca = new DataGridViewButtonColumn();

                    gvVacationList.Columns.Add(btnvaca);
                    btnvaca.HeaderText = "View";
                    btnvaca.Text = "View";
                    btnvaca.Name = "btnView";
                    btnvaca.Width = 90;
                    btnvaca.UseColumnTextForButtonValue = true;
                    this.WindowState = FormWindowState.Maximized;
                    TXTEMPID.Enabled = true;

                }

            }
        }

        private void btnTicketPrint_Click(object sender, EventArgs e)
        {
            rptViewer r = new rptViewer();

            DataTable dtreport = new DataTable();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();

            dtreport = bal.GetTicketDetailsbyemployeeidprint("GetTicketDetailsbyemployeeidprint", Convert.ToInt32(TXTEMPID.Text.Trim()));
            if (dtreport.Rows.Count> 0)
            {
                r.View_Report_hrmrs_FoodAllownace("employeeticketdetails", "", dtreport, "L");
                //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                r.Show();
            }
        }

        private void pnlempnamelist_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //visa cost...
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dthistry1 = new DataTable();
            DataTable dthistry2 = new DataTable();

            
            dthistry1 = bal.EmployeePaymentViewbyID("EmployeePaymentViewbyID", Convert.ToInt32(_tempempid), Convert.ToInt32(TXTEMPID.Text.Trim()));
            GvVisaStamping.DataSource = dthistry1;
            Common.gridcolor2(GvVisaStamping);
            GvVisaStamping.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            dthistry2 = bal.VisaExpencecharges("VisaCostbytempempid", Convert.ToInt32(TXTEMPID.Text.Trim()));
            gvvisacost.DataSource = dthistry2;
            Common.gridcolor2(gvvisacost);
            gvvisacost.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;


        }

        private void gvVisaApplicantDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
