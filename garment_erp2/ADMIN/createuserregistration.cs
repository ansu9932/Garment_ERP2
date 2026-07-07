using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class createuserregistration : Form
    {
        private int selectedRegistrationId = 0;

        public createuserregistration()
        {
            InitializeComponent();
        }

        private void createuserregistration_Load(object sender, EventArgs e)
        {
            Control_Tabindex();
            bind_grdid(); bind_dropdownboxROL(); factorylist();
            ClearAll();
            txtfname.Focus();
            button1.Visible = true;
            pnlroll.BringToFront();
        }
        public void factorylist()
        {
            BAL_Userdetails baluser = new BAL_Userdetails();
            DataTable dt = new DataTable();
            dt = baluser.getroldetails("getfactorydetails");
            if (dt.Rows.Count > 0)
            {
                ddlfactoryname.DataSource = dt;
                ddlfactoryname.DisplayMember = "factoryname";
                ddlfactoryname.ValueMember = "fcyid";

            }

        }
        private void Control_Tabindex()
        {
            //txtfname.TabIndex = 1;
            //txtlname.TabIndex = 2;
            //txtemailid.TabIndex = 3;
            //ddlrolname.TabIndex = 4;
            //txtusername.TabIndex = 5;
            //txtpassword.TabIndex = 6;
            //txtcfmpassword.TabIndex = 7;
            //btnadd.TabIndex = 8;
            //txtfname.TabIndex = 9;

        }
        public void ClearAll()
        {
            selectedRegistrationId = 0;
            txtfname.Text = "";
            txtlname.Text = "";
            txtemailid.Text = "";
            //ddlrolname.SelectedIndex = 0;
            txtusername.Text = "";
            txtpassword.Text = "";
            txtcfmpassword.Text = "";
            txtfname.Focus();

        }

        private void bind_grdid(string _username)
        {
            BAL_Userdetails baluser = new BAL_Userdetails();
            DataTable dt = new DataTable();
            dt = baluser.searchusername("searchusername", txtusername.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvregistration.DataSource = dt;
                Common.gridcolor2(gvregistration);
            }
        }
        private void bind_grdid()
        {
            BAL_Userdetails baluser = new BAL_Userdetails();
            DataTable dt = new DataTable();
            dt = baluser.getroldetails("getregistration");
            if (dt.Rows.Count > 0)
            {
                gvregistration.DataSource = dt;
                Common.gridcolor2(gvregistration);
            }
        }
        private void bind_dropdownboxROL()
        {
            BAL_Userdetails baluser = new BAL_Userdetails();
            DataTable dt = new DataTable();
            dt = baluser.getroldetails("getroldetails");
            if (dt.Rows.Count > 0)
            {
                ddlrolname.DataSource = dt;
                ddlrolname.DisplayMember = "rolename";
                ddlrolname.ValueMember = "roleid";
            }
        }
        public bool Validation_REgistration()
        {
            bool flag = false;

            try
            {

                if (txtfname.Text.ToString().Trim() == "" || txtfname.Text.ToString().Trim() == null || txtfname.Text.ToString().Trim() == "0")
                {
                    MessageBox.Show("Required First Name!"); txtfname.Focus();
                }
                else if (txtlname.Text.ToString().Trim() == "" || txtlname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Last Name!"); txtlname.Focus();
                }

                else if (txtemailid.Text.ToString().Trim() == "" || txtemailid.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Company Email ID!"); txtemailid.Focus();
                }
                else if (ddlrolname.Text.ToString().Trim() == "" || ddlrolname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required RollName!"); ddlrolname.Focus();
                }

                else if (txtusername.Text.ToString().Trim() == "" || txtusername.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required UserName!"); txtusername.Focus();
                }

                else if (txtpassword.Text.ToString().Trim() == "" || txtpassword.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Password!"); txtpassword.Focus();
                }
                else if (ddlfactoryname.Text.ToString().Trim() == "" || ddlfactoryname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required FactoryName!"); ddlfactoryname.Focus();
                }
                else if (txtcfmpassword.Text.ToString().Trim() == "" || txtcfmpassword.Text.ToString().Trim() == null)
                {
                    string _pwd = txtpassword.Text.Trim();
                    string _cpwd = txtcfmpassword.Text.Trim();
                    if (_pwd != _cpwd)
                    {
                        MessageBox.Show("PASSWORD MISS MATCH...,PLEASE RE-CHECK IT...!");
                        txtcfmpassword.Focus(); txtcfmpassword.SelectAll();
                    }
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
        private void btnadd_Click(object sender, EventArgs e)
        {
            BAL_Userdetails baluser = new BAL_Userdetails();
            DataTable dt = new DataTable();
            BO_Add_Regi objuser = new BO_Add_Regi();

            if (Validation_REgistration().Equals(true))
            {


                objuser.Fname = txtfname.Text.Trim().ToUpper();
                objuser.Lname = txtlname.Text.Trim().ToUpper();
                objuser.RoleID = Convert.ToInt32(ddlrolname.SelectedValue.ToString());
                objuser.UserName = txtusername.Text.Trim().ToUpper();
                objuser.Password = txtpassword.Text.Trim().ToUpper();
                objuser.Department = ddlrolname.Text.Trim().ToUpper();
                objuser.CompanyID = txtemailid.Text.Trim().ToUpper();
                objuser.FactoryID = Convert.ToInt32(ddlfactoryname.SelectedValue.ToString());

                try
                {
                    baluser.insert_registration("INSERT", objuser);
                    MessageBox.Show("Data Enter Successfully....!");
                    ClearAll();
                    bind_grdid();

                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void gvregistration_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlroll.Visible = true;
            txtaddrole.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pnlroll.Visible = false;
            txtaddrole.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            App_Code.master_role role = new App_Code.master_role()
            {
                isactive = true,
                rolename = txtaddrole.Text.Trim().ToUpper(),
            };
            context.master_roles.InsertOnSubmit(role);
            context.SubmitChanges();
            txtaddrole.Text = "";
            pnlroll.Visible = false;
            bind_dropdownboxROL();
        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {
            bind_grdid(txtusername.Text.Trim());
        }

        private void txtcfmpassword_Leave(object sender, EventArgs e)
        {
            string _pwd = txtpassword.Text.Trim();
            string _cpwd = txtcfmpassword.Text.Trim();
            if (_pwd != _cpwd)
            {
                MessageBox.Show("PASSWORD MISS MATCH...!");
                txtcfmpassword.Focus(); txtcfmpassword.SelectAll();
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (selectedRegistrationId <= 0)
            {
                MessageBox.Show("Please select a user from user list!");
                gvregistration.Focus();
                return;
            }
            if (txtpassword.Text.Trim() == "")
            {
                MessageBox.Show("Required Password!");
                txtpassword.Focus();
                return;
            }
            if (txtcfmpassword.Text.Trim() == "")
            {
                MessageBox.Show("Required Confirm Password!");
                txtcfmpassword.Focus();
                return;
            }
            if (txtpassword.Text.Trim() != txtcfmpassword.Text.Trim())
            {
                MessageBox.Show("PASSWORD MISS MATCH...!");
                txtcfmpassword.Focus();
                txtcfmpassword.SelectAll();
                return;
            }

            try
            {
                App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
                var user = (from x in context.registrations
                            where x.regid == selectedRegistrationId
                            select x).FirstOrDefault();
                if (user == null)
                {
                    MessageBox.Show("Selected user not found!");
                    return;
                }

                user.password = txtpassword.Text.Trim().ToUpper();
                context.SubmitChanges();
                MessageBox.Show("PASSWORD CHANGED SUCCESSFULLY....!");
                ClearAll();
                bind_grdid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void gvregistration_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = gvregistration.Rows[e.RowIndex];
            int regid = 0;
            int.TryParse(GetGridValue(row, "regid"), out regid);
            selectedRegistrationId = regid;

            txtfname.Text = GetGridValue(row, "fname");
            txtlname.Text = GetGridValue(row, "lname");
            txtemailid.Text = GetGridValue(row, "companyid");
            txtusername.Text = GetGridValue(row, "username");
            txtpassword.Text = "";
            txtcfmpassword.Text = "";
            txtpassword.Focus();
        }

        private string GetGridValue(DataGridViewRow row, string columnName)
        {
            foreach (DataGridViewColumn column in gvregistration.Columns)
            {
                if (string.Equals(column.Name, columnName, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(column.DataPropertyName, columnName, StringComparison.OrdinalIgnoreCase))
                {
                    object value = row.Cells[column.Index].Value;
                    return value == null ? "" : value.ToString();
                }
            }
            return "";
        }
    }
}
