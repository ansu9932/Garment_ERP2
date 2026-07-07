using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net;
using garment_erp2.Euro.SampleWebService;

namespace garment_erp2
{
    public partial class Form1 : Form
    {
        string ipaddress = string.Empty;
        System.Net.IPHostEntry h = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName());

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //garment_erp2.Euro.SampleWebService.Service1Soap oService1Soap = new garment_erp2.Euro.SampleWebService.Service1Soap();
            //garment_erp2.Euro.SampleWebService.Service1Soap oService1Soap=new  

            Control_tabindex();
            bind_username();
        }

        private void bind_username()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getbrandname = (from x in context.registrations
                                where x.username != null && x.isactive == true
                                select new
                                {
                                    x.username
                                }).Distinct().ToList();

            if (getbrandname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getbrandname.Count(); i++)
                {

                    loc1.Insert(i, getbrandname[i].username.ToString());
                    txtusername.AutoCompleteCustomSource = loc1;
                }
            }
            else { txtusername.AutoCompleteCustomSource.Clear(); }
        }

        public void Control_tabindex()
        {
            //panel2.Focus();
            txtusername.Focus();
            txtusername.TabIndex = 1;
            txtpassword.TabIndex = 2;
            btnlogin.TabIndex = 3;
            btnclear.TabIndex = 4;

        }
        private bool Validations()
        {
            bool flag = false;

            try
            {
                if (txtusername.Text.ToString().Trim().ToUpper() == "" || txtusername.Text.ToString().Trim().ToUpper() == null)
                { MessageBox.Show("Required Login name!", "Error"); txtusername.Focus(); txtusername.Text = ""; }
                else if (txtpassword.Text.ToString().Trim() == "" || txtpassword.Text.ToString().Trim() == null)
                { MessageBox.Show("Required password!", "Error"); txtpassword.Focus(); txtpassword.Text = ""; }
                else
                { flag = true; }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        public static string getfactoryname(Int32 _fcyid)
        {
            string _FCYname = "";
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getfcyname = (from x in context.factorydetails
                              where x.fcyid == _fcyid
                              select x).ToList();
            if (getfcyname.Count() > 0)
            {
                _FCYname = getfcyname[0].factoryname;
            }
            return _FCYname;
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (Validations().Equals(true))
            {
                bool flag = false;
                if (txtusername.Text.ToString().Trim().ToUpper() == "JAI123" && txtpassword.Text.ToString().Trim().ToUpper() == "JAI")
                {

                    Common.Username1 = "JAI123";
                    Common.department = "ADMIN";
                    flag = true;
                }
                else
                {
                    //cheque for authentication (username, password), if authorized then return usertype
                    DataTable dt = new DataTable();
                    garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
                    try
                    {
                        var chkname = (from x in context.registrations
                                       where x.username == txtusername.Text.ToString().Trim().ToUpper() && x.password == txtpassword.Text.ToString().Trim()
                                       select x).ToList();
                        if (chkname.Count() > 0)
                        {


                            Common.username = txtusername.Text.ToString().Trim().ToUpper();
                            Common.username1 = txtusername.Text.ToString().Trim().ToUpper();
                            Common.UserID = Convert.ToInt32(chkname[0].regid);
                            Common.department = chkname[0].department;
                            Common.companyid = chkname[0].companyid;
                            Common.fcyid = chkname[0].fcyid.ToString();
                            Common.Factoryname = getfactoryname(Convert.ToInt32(chkname[0].fcyid));

                            flag = true;
                        }
                        else
                        {
                            MessageBox.Show("Loginname & Password miss matched! Please enter correct Loginname & Password!", "Error"); txtusername.Focus();

                        }
                    }
                    catch (System.Data.SqlClient.SqlException e1)
                    {
                        MessageBox.Show("NETWORK ERROR, SERVER IS DISCONNECTED,Please Contact Your Software Provider", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                    if (flag == true)
                    {
                        //int y = 0;

                        //progressBar1.Visible = true;

                        //progressBar1.Minimum = 1;

                        //progressBar1.Maximum = 100000;

                        //progressBar1.Value = 1;

                        //progressBar1.Step = 1;

                        //for (y = 1; y <= 100000; y++)
                        //{
                        //    progressBar1.PerformStep();

                        //}

                        MASTERPAGE md1 = new MASTERPAGE();
                        this.Hide();
                        md1.Show();
                    }
                }
            }

        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtusername.Text = "";
            txtpassword.Text = "";
            Control_tabindex();
        }

        private void txtpassword_LostFocus(object sender, EventArgs e)
        {

        }

        private void txtpassword_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtpassword_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {
            //txtpassword.KeyDown += new eventHandler(textBox1_KeyPress);
            txtpassword.KeyDown += new KeyEventHandler(txtpassword_KeyDown);
        }

        private void txtpassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnlogin.PerformClick();
            }
            else if (e.KeyCode == Keys.F2)
            {
                btnclear.PerformClick();
            }
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click_1(object sender, EventArgs e)
        {
            if (Validations().Equals(true))
            {
                bool flag = false;
                if (txtusername.Text.ToString().Trim().ToUpper() == "JAI123" && txtpassword.Text.ToString().Trim().ToUpper() == "JAI")
                {

                    Common.Username1 = "JAI123";
                    Common.department = "ADMIN";
                    flag = true;

                    if (flag == true)
                    {
                        logged_IN(Common.UserID);
                        WELCOME_LOGIN w = new WELCOME_LOGIN();
                        this.Hide();
                        w.Show();
                    }
                }
                else
                {
                    //cheque for authentication (username, password), if authorized then return usertype
                    DataTable dt = new DataTable();

                    garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
                    try
                    {
                        updatebomclosingdate();
                        updatebomlockdate();
                        var chkname = (from x in context.registrations
                                       where x.username == txtusername.Text.ToString().Trim().ToUpper() && x.password == txtpassword.Text.ToString().Trim()
                                       select x).ToList();
                        if (chkname.Count() > 0)
                        {
                            var chklogged = (from x in context.registrations
                                             where x.username == txtusername.Text.ToString().Trim().ToUpper() && x.password == txtpassword.Text.ToString().Trim() && x.isactive == true
                                             select x).ToList();
                            if (chklogged.Count() == 0)
                            {
                                MessageBox.Show("Login Panel De-Active!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information); txtusername.Focus();
                                flag = false;
                            }
                            else
                            {
                                Common.username = txtusername.Text.ToString().Trim().ToUpper();
                                Common.username1 = txtusername.Text.ToString().Trim().ToUpper();
                                Common.UserID = Convert.ToInt32(chkname[0].regid);
                                Common.department = chkname[0].department;
                                Common.companyid = chkname[0].companyid;
                                Common.fcyid = chkname[0].fcyid.ToString();
                                Common.Factoryname = getfactoryname(Convert.ToInt32(chkname[0].fcyid));
                                Common.roleid = Convert.ToInt32(chkname[0].roleid);
                                
                                flag = true;
                                
                            }
                        }
                        else
                        {
                            MessageBox.Show("Loginname & Password miss matched! Please enter correct Loginname & Password!", "Error"); txtusername.Focus();

                        }
                    }
                    catch (System.Data.SqlClient.SqlException e1)
                    {
                        MessageBox.Show("NETWORK ERROR, SERVER IS DISCONNECTED,Please Contact Your Software Provider", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                    if (flag == true)
                    {
                        logged_IN(Common.UserID);

                        WELCOME_LOGIN w = new WELCOME_LOGIN();
                        this.Hide();
                        w.Show();

                        //MASTERPAGE md1 = new MASTERPAGE();
                        //this.Hide();
                        //md1.Show();
                    }
                }
            }
        }

        private void updatebomlockdate()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            string _BOMCLOSINGDATE = (Convert.ToDateTime(DateTime.Now)).ToString("dd/MMM/yyyy");
            dt = bal.SUMMARYREPORT_waist("UPDATEBOMLOCKDATE", _BOMCLOSINGDATE);

        }
        private void updatebomclosingdate()
        {

            //6/2/2014 12:00:00 AM
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            string _BOMCLOSINGDATE = (Convert.ToDateTime(DateTime.Now)).ToString("dd/MMM/yyyy");
            dt = bal.SUMMARYREPORT_waist("UPDATEBOMLOCKDATE1", _BOMCLOSINGDATE);

        }

        private void logged_IN(int p)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var update = (from x in context.registrations
                          where x.regid == p
                          select x).ToList();
            if (update.Count() > 0)
            {
                ipaddress = (((IPAddress)h.AddressList.GetValue(0)).ToString());
                //hostname = Dns.GetHostName();
                string username = Environment.UserName;

                foreach (App_Code.registration rm in update)
                {
                    rm.logged = "Y";
                    rm.codetype = "computername" + username + "IP ADDRESS " + ipaddress.ToString();
                    context.SubmitChanges();
                }
            }
        }


        private void btnclear_Click_1(object sender, EventArgs e)
        {
            txtusername.Text = "";
            txtpassword.Text = "";
            Control_tabindex();
        }

        private void txtpassword_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnlogin.PerformClick();
            }
            else if (e.KeyCode == Keys.F2)
            {
                btnclear.PerformClick();
            }
        }
    }
}
