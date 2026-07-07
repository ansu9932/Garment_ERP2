using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class sizeprofilecreate : Form
    {
        public sizeprofilecreate()
        {
            InitializeComponent();
        }

        private void btnwaist_Click(object sender, EventArgs e)
        {
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            objmaster.Waist = txtwaist.Text.Trim().ToUpper();
            objmaster.REGID = Common.UserID;
            objmaster.Datetime = DateTime.Now;
            try
            {
                balmaster.insert_waist("insert_waist", objmaster);
                bind_grid_waist();
                txtwaist.Text = ""; txtwaist.Focus();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
                
            }
        }

        private void bind_grid_waist()
        {
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            DataTable dt = new DataTable();
            dt = balmaster.sizeprofile("getwaistlist");
            if (dt.Rows.Count > 0)
            {
                gvwaist.DataSource = dt;
                Common.gridcolor2(gvwaist);
            }
        }

        private void btninseam_Click(object sender, EventArgs e)
        {
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            objmaster.Inseam = txtinseam.Text.Trim().ToUpper();
            objmaster.REGID = Common.UserID;
            objmaster.Datetime = DateTime.Now;
            try
            {
                balmaster.insert_inseam("INSERT_INSEAM", objmaster);
                bind_grid_inseam();
                txtinseam.Text = ""; txtinseam.Focus();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);

            }
        }

        private void bind_grid_inseam()
        {
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            DataTable dt = new DataTable();
            dt = balmaster.sizeprofile("getinseamlist");
            if (dt.Rows.Count > 0)
            {
                gvinseam.DataSource = dt;
                Common.gridcolor2(gvinseam);
            }
        }

        private void sizeprofilecreate_Load(object sender, EventArgs e)
        {
            bind_grid_waist();
            bind_grid_inseam();
        }
    }
}
