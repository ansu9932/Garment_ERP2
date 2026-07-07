using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Employee
{
    public partial class EmployeeAccomodationReport : Form
    {
        public EmployeeAccomodationReport()
        {
            InitializeComponent();
        }

        private void EmployeeAccomodationReport_Load(object sender, EventArgs e)
        {
            GetsubLocationwithCapacity();
            SummaryAccomodation();
            this.WindowState = FormWindowState.Maximized;
        }

        private void SummaryAccomodation()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GetCategroyWiseDesignation("SummaryAccomodation");
            if (dt.Rows.Count > 0)
            {
                txtttlspace.Text = dt.Rows[0][0].ToString();
                txtallocatedspace.Text = dt.Rows[0][1].ToString();
                txtfreespace.Text = dt.Rows[0][2].ToString();
            }
        }

        private void GetsubLocationwithCapacity()
        {
            gvEmployeeAccomodation.Columns.Clear();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = null;
            gvEmployeeAccomodation.DataSource = dt;
            dt = bal.GetCategroyWiseDesignation("GetsubLocationwithCapacity");
            if (dt.Rows.Count > 0)
            {
                gvEmployeeAccomodation.DataSource = dt;
                Common.gridcolor2(gvEmployeeAccomodation);
                gvEmployeeAccomodation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

                gvEmployeeAccomodation.Columns.Add(btn2);
                btn2.HeaderText = "View";
                btn2.Text = "View";
                btn2.Name = "btnAdd";
                btn2.Width = 90;
                btn2.UseColumnTextForButtonValue = true;
            }
        }

        private void gvEmployeeAccomodation_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            PNLACCOMODATION.Visible = false;

            if (e.ColumnIndex == gvEmployeeAccomodation.Columns["btnAdd"].Index && e.RowIndex >= 0)
            {
                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
                DataTable dt = new DataTable();
                GVACCOMODATIONLIST.DataSource = dt;
                lblsublocation.Text = gvEmployeeAccomodation[1, e.RowIndex].Value.ToString();
                dt = bal.GetLocationwithCapacitybyMainLocationID("GetCountEmployeeAccomodationSublocationbyid", Convert.ToInt32(lblsublocation.Text.Trim().ToString()));
                if (dt.Rows.Count > 0)
                {
                    PNLACCOMODATION.Visible = true;
                    lbllocation.Text = dt.Rows[0]["SUBLOCATION"].ToString();


                    GVACCOMODATIONLIST.DataSource = dt; Common.gridcolor2(GVACCOMODATIONLIST);
                    GVACCOMODATIONLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }

            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            PNLACCOMODATION.Visible = false;
            GVACCOMODATIONLIST.DataSource = null;

        }

        private void GVACCOMODATIONLIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvEmployeeAccomodation_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            GetsubLocationwithCapacity();
            SummaryAccomodation();
        }
    }
}
