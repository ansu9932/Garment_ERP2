using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2
{
    public partial class Changepassword : Form
    {
        public Changepassword()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.registrations
                          where x.regid == Common.UserID
                          select x).ToList();
            if (getall.Count() > 0)
            {
                foreach (App_Code.registration r in getall)
                {
                    r.password = txtchangepassword.Text.Trim();
                    context.SubmitChanges();

                }
                MessageBox.Show("PASSWORD CHANGED");

                Form1 F = new Form1();
                this.Close();
                F.Show();
            }
        }

        private void Changepassword_Load(object sender, EventArgs e)
        {
            txtusername.Text = Common.username1;
            txtchangepassword.Focus();
        }
    }
}