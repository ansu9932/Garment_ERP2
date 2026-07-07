using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.ADMIN
{
    public partial class PORATELIST : Form
    {
        public PORATELIST()
        {
            InitializeComponent();
        }

        private void PORATELIST_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            BIND_GRID();
        }

        public void BIND_GRID()
        {
            DataTable dt = new DataTable();
            if (txtpono.Text.Trim() != "")
            {
                gvoperationwiserate.DataSource = dt;
                bal_add_employee balemp = new bal_add_employee();

                dt = balemp.gettotalcutqtybypono("GetPORateListbypono", Convert.ToInt32(txtpono.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    gvoperationwiserate.DataSource = dt;
                    Common.gridcolor2(gvoperationwiserate);
                }
            }
            else
            {
                gvoperationwiserate.DataSource = dt;
                bal_add_employee balemp = new bal_add_employee();
                dt = balemp.GETOPERATIONNAMELIST("GetPORateListOnly");
                if (dt.Rows.Count > 0)
                {
                    gvoperationwiserate.DataSource = dt;
                    Common.gridcolor2(gvoperationwiserate);
                }
            }
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BIND_GRID();
            }
        }
    }
}
