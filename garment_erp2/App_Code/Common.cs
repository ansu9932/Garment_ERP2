using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using System.Text.RegularExpressions;
using System.IO;

namespace garment_erp2
{
    class Common
    {
        public static string username1, usertype1, userfirmname1, fyear1, username, factoryname, department, companyid, fcyid, _pAYMENTCODE;
        private static int userfirmid1, userid;
        public static Int32 roleid, factoryid, empid;

        public static Int32 Empid
        {
            get { return Common.empid; }
            set { Common.empid = value; }
        }

        BO_Add_Supplierdetail objsupp = new BO_Add_Supplierdetail();
        BAL_Add_Supplierdetail balsupp = new BAL_Add_Supplierdetail();


        public Int32 FactoryID
        {
            get { return Common.factoryid; }
            set { Common.factoryid = value; }
        }

        public Int32 RoleID
        {
            get { return Common.roleid; }
            set { Common.roleid = value; }
        }
        public static string Factoryname
        {
            get { return Common.factoryname; }
            set { Common.factoryname = value; }
        }
        public static string pAYMENTCODE
        {
            get { return Common._pAYMENTCODE; }
            set { Common._pAYMENTCODE = value; }
        }
        public static void GetColor(object sender, EventArgs e)
        {
            ((TextBox)sender).BackColor = Color.Pink;

        }
        public static void GetColor_VALIDATION(object sender, EventArgs e)
        {
            ((TextBox)sender).BorderStyle = BorderStyle.Fixed3D;
            ((TextBox)sender).BackColor = Color.Purple;


        }
        public static void LostColor(object sender, EventArgs e)
        {
            ((TextBox)sender).BackColor = Color.White;

        }
        public static bool GetFabricReferenceRegisterInDatabase(string _mode, string _etfno)
        {
            bool _flage = false;
            DataTable dt = new DataTable();
            BAL_Add_Febric bal = new global::BAL_Add_Febric();
            dt = bal.GetFabricReferenceRegisterInDatabase("GetFabricReferenceRegisterInDatabase", _etfno);
            if (dt.Rows.Count > 0)
            {
                _flage = true;
                return _flage;
            }
            return _flage;

        }
        public static bool GetETNOReferenceRegisterInDatabase(string _mode, Int32 _etno)
        {
            bool _flage = false;
            DataTable dt = new DataTable();
            BAL_Add_Febric bal = new global::BAL_Add_Febric();
            dt = bal.GetETNOReferenceRegisterInDatabase("GetETNOReferenceRegisterInDatabase", _etno);
            if (dt.Rows.Count > 0)
            {
                _flage = true;
                return _flage;
            }
            return _flage;

        }
        private int RandomNumber(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }
        public string GenerateBuyerCode()
        {

            StringBuilder builder = new StringBuilder();
            builder.Append(RandomNumber(0, 9999999));
            return builder.ToString();
        }
        public static string Departmentname
        {
            get { return Common.department; }
            set { Common.department = value; }
        }

        public static string Username1
        {
            get { return Common.username; }
            set { Common.username = value; }
        }

        public static int UserID
        {
            get { return Common.userid; }
            set { Common.userid = value; }
        }

        public static string FinancialYear1
        {
            get { return Common.fyear1; }
            set { Common.fyear1 = value; }
        }
        public static void gridcolor1(DataGridView gv)
        {
            gv.EnableHeadersVisualStyles = false;

            //gv.AllowUserToResizeRows = true;
            //gv.AllowUserToOrderColumns = true;



            gv.RowsDefaultCellStyle.BackColor = Color.AliceBlue;
            gv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightSteelBlue;

            gv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gv.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;


            gv.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;

            gv.RowsDefaultCellStyle.SelectionBackColor = Color.Pink;
            gv.RowsDefaultCellStyle.SelectionForeColor = Color.Blue;

            gv.GridColor = Color.Black;
            gv.BorderStyle = BorderStyle.FixedSingle;
            gv.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            gv.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            gv.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
        }
        public static void gridcolor2(DataGridView gv)
        {
            gv.EnableHeadersVisualStyles = false;

            gv.AllowUserToResizeRows = true;
            gv.AllowUserToOrderColumns = true;

            gv.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gv.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gv.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;

            
            gv.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;
            gv.RowsDefaultCellStyle.SelectionBackColor = Color.Black;
            gv.RowsDefaultCellStyle.SelectionForeColor = Color.White;

            gv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter;
            gv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Verdana", 8);
            gv.DefaultCellStyle.Font =
                new Font("Verdana", 9);

            gv.GridColor = Color.SandyBrown;
            gv.BorderStyle = BorderStyle.FixedSingle;
            gv.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            gv.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            gv.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;



        }
        public static void gridcolor(DataGridView gv)
        {
            gv.EnableHeadersVisualStyles = false;

            gv.AllowUserToResizeRows = true;
            gv.AllowUserToOrderColumns = true;

            gv.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gv.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gv.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;

            gv.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;
            gv.RowsDefaultCellStyle.SelectionBackColor = Color.Pink;
            gv.RowsDefaultCellStyle.SelectionForeColor = Color.Blue;

            gv.GridColor = Color.Black;
            gv.BorderStyle = BorderStyle.FixedSingle;
            gv.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            gv.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            gv.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            gv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Verdana", 8);
            gv.DefaultCellStyle.Font =
                new Font("Verdana", 9);
        }
        public static void RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,


            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, grid.Font, SystemBrushes.ControlDarkDark, headerBounds, centerFormat);

        }
        public static string GETPONOBYITEMID(Int32 _ITEMID)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            string _pono = "";
            dt = bal.SUMMARYREPORT_commonstock("getponamebyitemid", Convert.ToInt32(_ITEMID));
            if (dt.Rows.Count > 0)
            {
                _pono = dt.Rows[0][0].ToString();
            }

            return _pono;
        }
        public DataTable gettrimsitemlistbyitemid(Int32 _ITEMID)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            string _pono = "";
            dt = bal.Getsubcategorynamebyid2("getallitemdetailsbyid", Convert.ToInt32(_ITEMID));
            if (dt.Rows.Count > 0)
            {
                return dt;
            }

            return dt;
        }
        public static string GETSAMPLESTATUS(Int32 _ITEMID)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            string _pono = "";
            dt = bal.SUMMARYREPORT_commonstock("GETSAMPLESTATUS", Convert.ToInt32(_ITEMID));
            if (dt.Rows.Count > 0)
            {
                _pono = dt.Rows[0][0].ToString();
            }

            return _pono;
        }

        public static string GetApplicantNamebyID(Int32 _TID)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            string _Empname = "";
            dt = bal.GetApplicantNamebyID("GetApplicantNamebyID", Convert.ToInt32(_TID));
            if (dt.Rows.Count > 0)
            {
                _Empname = dt.Rows[0][0].ToString();
            }

            return _Empname;
        }

        public static string GetEmployeeNamebyEmpID(Int32 _TID)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            string _Empname = "";
            dt = bal.GetApplicantNamebyID("GetEmployeeNamebyEmpID", Convert.ToInt32(_TID));
            if (dt.Rows.Count > 0)
            {
                _Empname = dt.Rows[0][0].ToString();
            }

            return _Empname;
        }

        public static string getbrandnamebypono(Int32 pono)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            string _brandname = "";
            dt = bal.getcolorwiseqty("getbrandnamebypono", Convert.ToInt32(pono));
            if (dt.Rows.Count > 0)
            {
                _brandname = dt.Rows[0][0].ToString();
            }

            return _brandname;
        }
        public static string Validate_Date1(string dt)
        {
            string new_date = "";
            try
            {
                string lsMode = dt;
                if ((lsMode.Length > 10) || (lsMode.Length < 10)) { new_date = "DT"; }
                else if (Convert.ToInt32(lsMode.Substring(4)) < 1900) { new_date = "Y"; }
                else if ((Convert.ToInt32(lsMode.Substring(2, 2)) > 12) || (Convert.ToInt32(lsMode.Substring(0, 2)) < 1)) { new_date = "M"; }
                else if ((Convert.ToInt32(lsMode.Substring(0, 2)) < 1) || (Convert.ToInt32(lsMode.Substring(2, 2)) > 31)) { new_date = "D"; }
                else
                {
                    string d1, m1, y1;
                    m1 = lsMode.Substring(2, 2);
                    d1 = lsMode.Substring(0, 2);
                    y1 = lsMode.Substring(4);
                    string dt1 = m1 + "/" + d1 + "/" + y1;

                    int d, m, y;
                    d = Convert.ToInt32(d1);
                    m = Convert.ToInt32(m1);
                    y = Convert.ToInt32(y1);

                    DateTime dtt = new DateTime(y, m, d, 12, 0, 0);

                    if (((m == 1) || (m == 3) || (m == 5) || (m == 7) || (m == 8) || (m == 10) || (m == 12)) && (Convert.ToInt32(d) > 31)) { new_date = "D31"; }
                    else if (((m == 4) || (m == 6) || (m == 9) || (m == 11)) && (Convert.ToInt32(d) > 30)) { new_date = "D30"; }
                    else if (((m == 2) && (y / 4 == 0)) && (Convert.ToInt32(d) > 29)) { new_date = "D29"; }
                    else if (((m == 2) && (y / 4 != 0)) && (Convert.ToInt32(d) > 28)) { new_date = "D28"; }
                    else { new_date = Convert.ToDateTime(dtt.ToString()).ToShortDateString(); }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
                new_date = "";
            }
            return new_date;
        }
        public static string Validate_Date11(string dt)
        {
            string new_date = "";
            try
            {
                string lsMode = dt;

                string d1, m1, y1;
                m1 = lsMode.Substring(2, 2);
                d1 = lsMode.Substring(0, 2);
                y1 = lsMode.Substring(4);
                string dt1 = m1 + "/" + d1 + "/" + y1;
                int d, m, y;
                d = Convert.ToInt32(d1);
                m = Convert.ToInt32(m1);
                y = Convert.ToInt32(y1);

                DateTime dtt = new DateTime(y, m, d, 12, 0, 0);

                if (((m == 1) || (m == 3) || (m == 5) || (m == 7) || (m == 8) || (m == 10) || (m == 12)) && (Convert.ToInt32(d) > 31)) { new_date = "D31"; }
                else if (((m == 4) || (m == 6) || (m == 9) || (m == 11)) && (Convert.ToInt32(d) > 30)) { new_date = "D30"; }
                else if (((m == 2) && (y / 4 == 0)) && (Convert.ToInt32(d) > 29)) { new_date = "D29"; }
                else if (((m == 2) && (y / 4 != 0)) && (Convert.ToInt32(d) > 28)) { new_date = "D28"; }
                else { new_date = Convert.ToDateTime(dtt.ToString()).ToShortDateString(); }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
                new_date = "";
            }
            return new_date;
        }
        public string GetUserName(string id)
        {
            DataTable dt = new DataTable();
            BAL_Userdetails baluser = new BAL_Userdetails();
            BO_Add_Userdetails objuser = new BO_Add_Userdetails();
            objuser.RegID = Convert.ToInt32(id);
            dt = baluser.getusername("getusername", objuser);
            string uname = string.Empty;
            if (dt.Rows.Count > 0)
            {
                uname = dt.Rows[0]["username"].ToString();

            }
            return uname;
        }

        public static string Validate_Date(string txt)
        {
            string new_date = Validate_Date1(txt);
            if (new_date == "DT") { MessageBox.Show("Enter Proper Date", "Error"); new_date = ""; }
            else if (new_date == "Y") { MessageBox.Show("Enter Proper Year", "Error"); new_date = ""; }
            else if (new_date == "M") { MessageBox.Show("Enter Proper Month", "Error"); new_date = ""; }
            else if (new_date == "D") { MessageBox.Show("Enter Proper Day", "Error"); new_date = ""; }
            else if (new_date == "D31") { MessageBox.Show("Max. days for the month is 31", "Error"); new_date = ""; }
            else if (new_date == "D30") { MessageBox.Show("Max. days for the month is 30", "Error"); new_date = ""; }
            else if (new_date == "D29") { MessageBox.Show("Max. days for the month is 29", "Error"); new_date = ""; }
            else if (new_date == "D28") { MessageBox.Show("Max. days for the month is 28", "Error"); new_date = ""; }
            return new_date;
        }
        public static Int32 gettotalqtybyweeklyplanned(Int32 _wid, string _FCYNAME)
        {
            Int32 _cp = 0;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getfactorywiseweeklyplanlist("getfactorywiseweeklyplanlist", _wid, _FCYNAME);
            if (dt.Rows.Count > 0)
            {
                _cp = Convert.ToInt32(dt.Rows[0]["PO QTY"].ToString());
            }
            return _cp;
        }
        public static Int32 GetwaistID(string _waistname)
        {
            Int32 _wid = 0;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getidbyname("getwaistidbyname", _waistname);
            if (dt.Rows.Count > 0)
            {
                _wid = Convert.ToInt32(dt.Rows[0]["wid"].ToString());
            }
            return _wid;
        }
        public static Int32 GetInseamID(string _inseam)
        {
            Int32 _iid = 0;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getidbyname("getinseamidbyname", _inseam);
            if (dt.Rows.Count > 0)
            {
                _iid = Convert.ToInt32(dt.Rows[0]["iid"].ToString());
            }

            return _iid;
        }
        public static Int32 getfactorywisecapacity(Int32 _fcyid)
        {
            Int32 _cp = 0;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getpolistbypoid("getfactorywisecapacity", _fcyid);
            _cp = Convert.ToInt32(dt.Rows[0]["linecapacity"].ToString());
            return _cp;
        }
        public static string Get_Date(DateTime dt)
        {
            if (dt.ToString() == "" || dt == null) { dt = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")); }
            string d, m, y, dt1;
            d = dt.Day.ToString();
            m = dt.Month.ToString();
            y = dt.Year.ToString();
            if (m.Length < 2) { m = "0" + m; }
            if (d.Length < 2) { d = "0" + d; }

            dt1 = d + m + y;
            return dt1;
        }
        

        public DataTable GetMerchantNames(string mode)
        {
            DataTable dt = new DataTable();
            BAL_samplereq balreq = new BAL_samplereq();
            dt = balreq.GetMerchantNames(mode);
            return dt;
        }
        public static string CalculateAge(DateTime dat)
        {

            //Function Call (Common.CalculateAge(Convert.ToDateTime(dtpInvDate.Value.ToShortDateString())), "Age = Year, Month, Day");

            int year = 0;
            int month = 0;
            int day = 0;

            year = DateTime.Now.Year - dat.Year;
            if (DateTime.Now.Month > dat.Month)
            {
                if (DateTime.Now.Day >= dat.Day)
                {
                    month = DateTime.Now.Month - dat.Month;
                    day = DateTime.Now.Day - dat.Day;
                }
                else if (DateTime.Now.Day < dat.Day)
                {
                    month = (DateTime.Now.Month - dat.Month) - 1;
                    if (dat.Month == 1 || dat.Month == 3 || dat.Month == 5 || dat.Month == 7 || dat.Month == 8 || dat.Month == 10 || dat.Month == 12)
                    { day = (31 - dat.Day) + DateTime.Now.Day; }
                    else if (dat.Month == 4 || dat.Month == 6 || dat.Month == 9 || dat.Month == 11)
                    { day = (30 - dat.Day) + DateTime.Now.Day; }
                    else if (dat.Month == 2 && DateTime.Now.Year % 4 == 0)
                    { day = (29 - dat.Day) + DateTime.Now.Day; }
                    else if (dat.Month == 2 && DateTime.Now.Year % 4 != 0)
                    { day = (28 - dat.Day) + DateTime.Now.Day; }
                }
            }
            else if (DateTime.Now.Month == dat.Month)
            {
                if (DateTime.Now.Day < dat.Day)
                {
                    year--;
                    month = 11;
                    day = dat.Day - DateTime.Now.Day;
                }
                else if (DateTime.Now.Day >= dat.Day)
                {
                    month = DateTime.Now.Month - dat.Month;
                    day = DateTime.Now.Day - dat.Day;
                }
            }
            else if (DateTime.Now.Month < dat.Month)
            {
                year--;
                month = (12 - dat.Month) + DateTime.Now.Month;
                if (DateTime.Now.Day >= dat.Day)
                { day = DateTime.Now.Day - dat.Day; }
                else if (DateTime.Now.Day < dat.Day)
                {
                    if (DateTime.Now.Month - 1 == 1 || DateTime.Now.Month - 1 == 3 || DateTime.Now.Month - 1 == 5 || DateTime.Now.Month - 1 == 7 || DateTime.Now.Month - 1 == 8 || DateTime.Now.Month - 1 == 10 || DateTime.Now.Month - 1 == 12)
                    { day = (31 - dat.Day) + DateTime.Now.Day; month = month - 1; }
                    else if (DateTime.Now.Month - 1 == 4 || DateTime.Now.Month - 1 == 6 || DateTime.Now.Month - 1 == 9 || DateTime.Now.Month - 1 == 11)
                    { day = (30 - dat.Day) + DateTime.Now.Day; month = month - 1; }
                    else if (DateTime.Now.Month - 1 == 2 && DateTime.Now.Year % 4 == 0)
                    { day = (29 - dat.Day) + DateTime.Now.Day; month = month - 1; }
                    else if (DateTime.Now.Month - 1 == 2 && DateTime.Now.Year % 4 != 0)
                    { day = (28 - dat.Day) + DateTime.Now.Day; month = month - 1; }
                }
            }
            string age = year.ToString() + "," + month.ToString() + "," + day.ToString();
            return age;
        }

        public static string CurrentFinancialYear(DateTime dat)
        {
            string fyear = "";
            if (dat.ToString() == "" || dat == null) { dat = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")); }
            int y = dat.Year;
            int m = dat.Month;
            if (m <= 3)
            { fyear = y - 1 + "-" + y.ToString().Substring(2); }
            else if (m > 3)
            { fyear = y + "-" + (y + 1).ToString().Substring(2); }
            return fyear;
        }
        private static String GETMONTHS(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 1:
                    name = "JAN";
                    break;
                case 2:
                    name = "FAB";
                    break;
                case 3:
                    name = "MARCH";
                    break;
                case 4:
                    name = "APR";
                    break;
                case 5:
                    name = "MAY";
                    break;
                case 6:
                    name = "JUN";
                    break;
                case 7:
                    name = "JULY";
                    break;
                case 8:
                    name = "AUG";
                    break;
                case 9:
                    name = "SEP";
                    break;
                case 10:
                    name = "OCT";
                    break;
                case 11:
                    name = "NOV";
                    break;
                case 12:
                    name = "DEC";
                    break;
                default:

                    break;
            }
            return name;
        }
        public static string GETMONTHS1(string digit)
        {
            int digt = Convert.ToInt32(digit);
            string name = null;
            switch (digt)
            {
                case 1:
                    name = "JAN";
                    break;
                case 2:
                    name = "FAB";
                    break;
                case 3:
                    name = "MARCH";
                    break;
                case 4:
                    name = "APR";
                    break;
                case 5:
                    name = "MAY";
                    break;
                case 6:
                    name = "JUN";
                    break;
                case 7:
                    name = "JULY";
                    break;
                case 8:
                    name = "AUG";
                    break;
                case 9:
                    name = "SEP";
                    break;
                case 10:
                    name = "OCT";
                    break;
                case 11:
                    name = "NOV";
                    break;
                case 12:
                    name = "DEC";
                    break;
                default:

                    break;
            }
            return name;
        }
        public static string GETYEAR(DateTime dat)
        {
            string fyear = "";
            if (dat.ToString() == "" || dat == null) { dat = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")); }
            int y = dat.Year;
            int m = dat.Month;
            fyear = y.ToString();
            //if (m <= 3)
            //{ fyear = y - 1 + "-" + y.ToString().Substring(2); }
            //else if (m > 3)
            //{ fyear = y + "-" + (y + 1).ToString().Substring(2); }
            return fyear;
        }

        public static bool Manage_Stock(decimal receivedqty, string _etfno, string _color, Int32 _lpono)
        {
            //Manage Stock
            //mod = Add / Subtract
            //mod1 = T/Both

            bool flag = true;
            BAL_booking bal = new BAL_booking();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            try
            {

            }
            catch (Exception ex)
            { flag = false; MessageBox.Show(ex.Message, "Error"); }
            return flag;
        }
        public static decimal Get_currencyconversion_fabric(string _currencyname1)
        {
            decimal a = 0;
            try
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.SUMMARYREPORT_waist("getconversionvaluecurrencyname", _currencyname1);
                if (dt != null && dt.Rows.Count > 0)
                { a = Convert.ToDecimal(dt.Rows[0]["currencyvalue"].ToString()); }

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); a = 0; }
            return a;
        }
        public static decimal Get_currencyconversion(string _currencyname1)
        {
            decimal a = 0;
            try
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.getfabricontheway("getconversionvaluecurrencyname", _currencyname1);
                if (dt != null && dt.Rows.Count > 0)
                { a = Convert.ToDecimal(dt.Rows[0]["currencyvalue"].ToString()); }
                else { a = Convert.ToDecimal(3.678); }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); a = 0; }
            return a;
        }
        public static bool isDecimal(string Str)
        {
            Regex regex = new Regex(@"((\b[0-9]+)?\.)?[0-9]+\b");
            return regex.IsMatch(Str);
        }
        public static bool isDecimal1(string Str)
        {
            Regex regex = new Regex(@"(([0-9]).)?[0-9]");
            return regex.IsMatch(Str);
        }
        public static bool isDigit(string Str)
        {
            Regex regex = new Regex(@"^[-+]?[0-9]*\.?[0-9]+$");
            return regex.IsMatch(Str);
        }
        public DataTable GetSupplier()
        {
            DataTable dt = new DataTable();
            objsupp = new BO_Add_Supplierdetail();
            balsupp = new BAL_Add_Supplierdetail();
            dt = balsupp.selectall("selectall", objsupp);
            return dt;

        }
        public String PriceCode(String digit)
        {
            int digt = Convert.ToInt32(digit);

            String name = "";

            switch (digt)
            {

                case 1:

                    name = "T";

                    break;

                case 2:

                    name = "A";

                    break;

                case 3:

                    name = "M";

                    break;

                case 4:

                    name = "E";

                    break;

                case 5:

                    name = "I";

                    break;

                case 6:

                    name = "S";

                    break;

                case 7:

                    name = "G";

                    break;

                case 8:

                    name = "O";

                    break;

                case 9:

                    name = "L";

                    break;

                case 0:

                    name = "D";

                    break;

            }

            return name;

        }
        public static int GetSupplierid(string name)
        {
            DataTable dt = new DataTable();
            BO_Add_Supplierdetail objsup = new BO_Add_Supplierdetail();
            BAL_Add_Supplierdetail balsup = new BAL_Add_Supplierdetail();
            int supplierid = 0; objsup.Suppliername = name;
            dt = balsup.searchbysuppliername("getsupplierid", objsup);
            if (dt.Rows.Count > 0)
            {
                supplierid = Convert.ToInt32(dt.Rows[0]["supplierid"].ToString());
            }
            return supplierid;
        }
        public static string GenerateBuyercode()
        {
            DataTable dt = new DataTable();
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            dt = bal.GetBuyerCode("GetBuyerCode");
            string _buyercode = string.Empty;
            if (dt.Rows.Count > 0)
            {
                Int64 _buyercode1 = 0;
                _buyercode1 = Convert.ToInt64(dt.Rows[0]["buyercode"].ToString()) + 1;
                _buyercode = Convert.ToString(_buyercode1);
            }
            else
            {
                _buyercode = "1000001";
            }
            return _buyercode;
        }
        public static string InsertBuyerCode(string _Ctgname)
        {
            DataTable dt = new DataTable();
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            string _buyercode = string.Empty;
            string _bcode = string.Empty;

            _buyercode = GenerateBuyercode();

            dt = bal.InsertBuyerCode("InsertBuyerCode", _buyercode, DateTime.Now, Common.factoryid, Common.UserID,_Ctgname);
            Int32 _ID = 0;
            if (dt.Rows.Count > 0)
            {
                _ID = Convert.ToInt32(dt.Rows[0][0].ToString());
                dt = new DataTable();
                bal = new global::bal_add_accountinvoice();
                dt = bal.GetBuyerCode1("GetBuyerCode", _ID);
                _bcode = Convert.ToString(dt.Rows[0][0].ToString());

                //GetBuyerCodebyID
            }
            return _bcode;

        }
        public static string GetSupplierName(int id)
        {
            DataTable dt = new DataTable();
            BO_Add_Supplierdetail objsup = new BO_Add_Supplierdetail();
            BAL_Add_Supplierdetail balsup = new BAL_Add_Supplierdetail();
            objsup.Supplierid = id;
            dt = balsup.getsuppliername("getsuppliername", objsup);
            string suppliername = (dt.Rows[0]["suppliername"].ToString());
            return suppliername;

        }
        public static string getsubcategorynamebyid1(int id)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();

            dt = bal.Getbombybookno("getsubcategorynamebyid1", id);
            string subcategoryname = (dt.Rows[0]["subcategoryname"].ToString());
            return subcategoryname;
        }
        public DataTable master_category_etfno(int id)
        {
            string _categoryname = "";
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getcolorwiseqty("getetfhistrydetails", id);
            return dt;
        }
        public string GetSupplierName_Trims(int id)
        {
            DataTable dt = new DataTable();
            BO_Add_Supplierdetail objsup = new BO_Add_Supplierdetail();
            BAL_Add_Supplierdetail balsup = new BAL_Add_Supplierdetail();
            objsup.Supplierid = id;
            dt = balsup.getsuppliername("getsuppliername_trims", objsup);
            string suppliername = (dt.Rows[0]["suppliername"].ToString());
            return suppliername;
        }
        public static MemoryStream GetEmployeeImage1(Int32 _EmpID,Int32 _fcyid)
        {
            DataSet ds = new DataSet("MyImages");
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            MemoryStream stream = new MemoryStream();
            byte[] MyData = new byte[0];
            ds = bal.GetEmployeeImage("GetEmployeeImage", _EmpID, Convert.ToInt32(_fcyid));
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow myRow;
                myRow = ds.Tables[0].Rows[0];

                MyData = (byte[])myRow["empimage"];

                stream = new MemoryStream(MyData);
                //With the code below, you are in fact converting the byte array of image
                //to the real image.

            }
            return stream;
        }
        public static MemoryStream GetEmployeeImage(Int32 _EmpID)
        {
            DataSet ds = new DataSet("MyImages");
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            MemoryStream stream = new MemoryStream();
            byte[] MyData = new byte[0];
            ds = bal.GetEmployeeImage("GetEmployeeImage", _EmpID, Convert.ToInt32(Common.fcyid));
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow myRow;
                myRow = ds.Tables[0].Rows[0];

                MyData = (byte[])myRow["empimage"];

                stream = new MemoryStream(MyData);
                //With the code below, you are in fact converting the byte array of image
                //to the real image.

            }
            return stream;
        }

        public static MemoryStream getTatentAttachmentListbyunitnobyid(Int32 _ID)
        {
            DataSet ds = new DataSet("MyImages");
            BAL_booking bal = new BAL_booking();
            MemoryStream stream = new MemoryStream();
            byte[] MyData = new byte[0];
            ds = bal.getPropertyAttachmentListbyunitnobyid("getTatentAttachmentListbyunitnobyid", Convert.ToInt32(_ID));

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow myRow;
                myRow = ds.Tables[0].Rows[0];

                MyData = (byte[])myRow["empimage"];

                stream = new MemoryStream(MyData);
                //With the code below, you are in fact converting the byte array of image
                //to the real image.

            }
            return stream;
        }
        public static MemoryStream GetPROPERTYImage(Int32 _ID)
        {
            DataSet ds = new DataSet("MyImages");
            BAL_booking bal = new BAL_booking();
            MemoryStream stream = new MemoryStream();
            byte[] MyData = new byte[0];
            ds = bal.getPropertyAttachmentListbyunitnobyid("getPropertyAttachmentListbyunitnobyid", Convert.ToInt32(_ID));

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow myRow;
                myRow = ds.Tables[0].Rows[0];

                MyData = (byte[])myRow["empimage"];

                stream = new MemoryStream(MyData);
                //With the code below, you are in fact converting the byte array of image
                //to the real image.

            }
            return stream;
        }

        public static MemoryStream GetEmployeeImage1(Int32 _EmpID)
        {
            DataSet ds = new DataSet("MyImages");
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            MemoryStream stream = new MemoryStream();
            byte[] MyData = new byte[0];
            ds = bal.GetEmployeeImage("GetEmployeeImage1", _EmpID, Convert.ToInt32(Common.fcyid));
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow myRow;
                myRow = ds.Tables[0].Rows[0];

                MyData = (byte[])myRow["empimage"];

                stream = new MemoryStream(MyData);
                //With the code below, you are in fact converting the byte array of image
                //to the real image.

            }
            return stream;
        }

    }

}
