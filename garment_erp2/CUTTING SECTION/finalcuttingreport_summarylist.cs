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
        DataTable dtprint = new DataTable();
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
            //Final_Cutting_Report_Summary();
            this.WindowState = FormWindowState.Maximized;
        }

        private void txtpono_TextChanged(object sender, EventArgs e)
        {
            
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
                gvfinalcuttingreport.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                DataTable dtpowise = new DataTable();
                gvpowisettlcutqty.DataSource = dtpowise; 
                dtpowise = bal.GetcuttingReport_SummaryList_DATE_FROM_TO("powiseGetcuttingReport_SummaryList_DATE_FROM_TO", Convert.ToDateTime(dateTimePicker1.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dateTimePicker2.Text.Trim()).ToString("dd/MMM/yyyy"));
                gvpowisettlcutqty.DataSource = dtpowise;
                Common.gridcolor2(gvpowisettlcutqty);
                gvpowisettlcutqty.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                DataTable dtsum = new DataTable();
                DataTable dtsum1 = new DataTable();
                dtsum = bal.GetcuttingReport_SummaryList_DATE_FROM_TO("SUMGetcuttingReport_SummaryList_DATE_FROM_TO", Convert.ToDateTime(dateTimePicker1.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dateTimePicker2.Text.Trim()).ToString("dd/MMM/yyyy"));
                lblsectedqty.Text = dtsum.Rows[0][0].ToString();

                dtprint = dt;

            }
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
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
                    gvfinalcuttingreport.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                    DataTable dtpowise = new DataTable();
                    gvpowisettlcutqty.DataSource = dtpowise;
                    dtpowise = bal.getallitemdetailsbyname_itemmaster("GetcuttingReport_SummaryList1", txtpono.Text.Trim());
                    gvpowisettlcutqty.DataSource = dtpowise;
                    Common.gridcolor2(gvpowisettlcutqty);
                    gvpowisettlcutqty.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    dtprint = dt;
                    lblsectedqty.Text = "0";
                }

            }
        }

        private void gvfinalcuttingreport_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvfinalcuttingreport.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvfinalcuttingreport.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            lblsectedqty.Text = "Sum: " + sumNumbers.ToString();
            
        }

        private void gvpowisettlcutqty_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvpowisettlcutqty.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvpowisettlcutqty.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            lblsectedqty.Text = "Sum: " + sumNumbers.ToString();
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            if (dtprint.Rows.Count > 0)
            {
                rptViewer rpt = new rptViewer();
                rpt.View_Report("DATEWISECUTTINGREPORT", "", dtprint, "P");
                rpt.Show();
            }
        }

        private void btnmainmenu_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.checklistmenu E = new CHECK_LIST_ADMIN.checklistmenu();
            this.Close(); E.Show();
            this.WindowState = FormWindowState.Maximized;
        }

        private void gvpowisettlcutqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
