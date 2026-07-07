using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabric
{
    public partial class addcolor : Form
    {
        public string mode = string.Empty;

        public addcolor()
        {
            InitializeComponent();
        }
        private bool Validation()
        {
            bool flag = false;

            try
            {
                if (txtcolor.Text.ToString().Trim() == "" || txtcolor.Text.ToString().Trim() == null)
                { MessageBox.Show("Required COLOR Name !"); txtcolor.Focus(); }
                else { flag = true; }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private bool Cheque_Unique()
        {
            bool flag = false;

            try
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();

                dt = bal.IU_fabricdetails("check_getcolor_showroom", txtcolor.Text.ToString().Trim().ToUpper());
                if (dt == null || dt.Rows.Count <= 0)
                { flag = true; }
                else
                {
                    if (Convert.ToInt32(dt.Rows[0][0].ToString()) <= 0) { flag = true; }
                    else { flag = false; }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void btnaddcolor_Click(object sender, EventArgs e)
        {
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                    
            if (Validation().Equals(true))
            {
                if (Cheque_Unique().Equals(true))
                {

                    objmaster.Color = txtcolor.Text.Trim().ToUpper();
                    objmaster.Datetime = DateTime.Now;
                    
                    try
                    {
                        balmaster.insert_color("insert_color", objmaster);
                        MessageBox.Show("DATA ENTERED SUCCESSFULLY", "COLOR");
                        txtcolor.Text = ""; txtcolor.Focus();
                        bind_color();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                else { MessageBox.Show("COLOR already exist!", "Error"); txtcolor.Focus(); }
            }
        }

        private void addcolor_Load(object sender, EventArgs e)
        {
            txtcolor.Text = ""; txtcolor.Focus();
            txtcolor.TabIndex = 0;
            btnaddcolor.TabIndex = 1;
            gvcolor.TabIndex = 2;
            txtcolor.TabIndex = 3;
            bind_color();
        }

        private void bind_color()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.IU_fabricdetails1("getcolormaster");
            if (dt.Rows.Count > 0 && dt != null)
            {
                gvcolor.DataSource = dt;
                Common.gridcolor2(gvcolor);

            }

        }
    }
}
