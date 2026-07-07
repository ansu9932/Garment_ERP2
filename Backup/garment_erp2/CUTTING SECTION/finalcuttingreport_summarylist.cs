using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.CUTTING_SECTION
{
    public partial class finalcuttingreport_summarylist : Form
    {
        public finalcuttingreport_summarylist()
        {
            InitializeComponent();
        }
        public void Final_Cutting_Report_Summary()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.BINDDDL2_username("getdailycuttinglist");
            if (dt.Rows.Count > 0)
            {

                gvfinalcuttingreport.DataSource = dt;
                Common.gridcolor2(gvfinalcuttingreport);

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                gvfinalcuttingreport.Columns.Add(btn1);
                btn1.HeaderText = "Cutting Report";
                btn1.Text = "Click Me";
                btn1.Name = "btnCuttingSummary";
                btn1.UseColumnTextForButtonValue = true;


            }
        }
        private void finalcuttingreport_summarylist_Load(object sender, EventArgs e)
        {
            Final_Cutting_Report_Summary();
        }

        private void txtpono_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            gvfinalcuttingreport.DataSource = null;
            dt = bal.getallitemdetailsbyname_itemmaster("GetcuttingReport_SummaryList", txtpono.Text.Trim());
            if (dt.Rows.Count > 0)
            {

                gvfinalcuttingreport.DataSource = dt;
                Common.gridcolor1(gvfinalcuttingreport);

            }
        }

        private void gvfinalcuttingreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvfinalcuttingreport_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            gvfinalcuttingreport.DataSource = null;
            dt = bal.GetcuttingReport_SummaryList_DATE_FROM_TO("GetcuttingReport_SummaryList_DATE_FROM_TO",Convert.ToDateTime(dateTimePicker1.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dateTimePicker2.Text.Trim()).ToString("dd/MMM/yyyy"));
            if (dt.Rows.Count > 0)
            {

                gvfinalcuttingreport.DataSource = dt;
                Common.gridcolor2(gvfinalcuttingreport);

            }
        }
    }
}
