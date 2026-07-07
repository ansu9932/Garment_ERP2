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
    public partial class POWISECUTQTYUPDATE : Form
    {
        public POWISECUTQTYUPDATE()
        {
            InitializeComponent();
        }

        public int getpowisecutqty()
        {
            Int32 _cutqty = 0;
            bal_add_employee bal = new global::bal_add_employee();
            DataTable dt = new DataTable();
            dt = bal.getpowisecutqty("getpowisecutqty", Convert.ToInt32(txtpono.Text.Trim()));
            if(dt.Rows.Count > 0)
            {
                _cutqty = Convert.ToInt32(dt.Rows[0][0].ToString());
                
            }
            txtcutqty.Text = _cutqty.ToString();
            return _cutqty;
        }
        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getpowisecutqty();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bal_add_employee bal = new global::bal_add_employee();
            DataTable dt = new DataTable();
            if (Convert.ToInt32(txtcutqty.Text) > 0)
            {
                bal.UpdatePonoCutqty("ADDPonoCutqty", Convert.ToInt32(txtpono.Text.Trim()), Convert.ToInt32(txtcutqty.Text.Trim()));
                MessageBox.Show("ADDING  CUTQTY");
            }

        }

        private void POWISECUTQTYUPDATE_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bal_add_employee bal = new global::bal_add_employee();
            DataTable dt = new DataTable();
            if (Convert.ToInt32(txtcutqty.Text) > 0)
            {
                bal.UpdatePonoCutqty("UpdatePonoCutqty", Convert.ToInt32(txtpono.Text.Trim()), Convert.ToInt32(txtcutqty.Text.Trim()));
                MessageBox.Show("UPDATED CUTQTY");

            }

        }
    }
}
