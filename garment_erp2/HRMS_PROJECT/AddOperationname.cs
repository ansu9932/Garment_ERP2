using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT
{
    public partial class AddOperationname : Form
    {
        public AddOperationname()
        {
            InitializeComponent();
        }

        private void gvoperationnamelist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void txtoperationname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_employee balemp = new bal_add_employee();
                DataTable dt = new DataTable();
                BO_ADD_pcsrate objSalary = new BO_ADD_pcsrate();

                objSalary.Datetime = DateTime.Now;
                objSalary.Operationname = txtoperationname.Text.Trim().ToUpper();
                objSalary.Regid = Common.UserID;
                try
                {
                    balemp.insert_operationname("insert_operationname", objSalary);
                    bind_operationnamelist();
                    MessageBox.Show("Data Enter Successfully..!");
                    txtoperationname.Text = "";

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }

            }
        }

        private void bind_operationnamelist()
        {
            bal_add_employee balemp = new bal_add_employee();
            DataTable dt = new DataTable();
            dt = balemp.GETOPERATIONNAMELIST("GETOPERATIONNAMELIST");
            gvoperationnamelist.DataSource = dt;
        }

        private void AddOperationname_Load(object sender, EventArgs e)
        {
            bind_operationnamelist();
            txtoperationname.Focus();
        }
    }
}
