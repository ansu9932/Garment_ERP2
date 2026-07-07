using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.Production_DashBoard
{
    public partial class ProductionExecution : Form
    {
        public ProductionExecution()
        {
            InitializeComponent();
        }

        private void ProductionExecution_Load(object sender, EventArgs e)
        {

            Bind_WeekList();
            this.CenterToScreen();
        }
        private void Bind_WeekList()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvweekplnqty.Columns.Clear();
            //weekwisettlqtylist
            dt = bal.GetCategorylistbypocontrolchartlist("GETWKLISTCHART");
            gvweekplnqty.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                gvweekplnqty.DataSource = dt;
                gvweekplnqty.Columns["WID"].Visible = false;
                gvweekplnqty.Columns[0].Width = 60;
                gvweekplnqty.Columns[1].Width = 175;
                gvweekplnqty.Columns["PLAN QTY"].Width = 175;
                gvweekplnqty.Columns["ACHIVE QTY"].Width = 175;
                gvweekplnqty.Columns["PLANNINGID"].Visible = false;
                Common.gridcolor2(gvweekplnqty);

                gvweekplnqty.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                gvweekplnqty.DataSource = dt; Common.gridcolor2(gvweekplnqty);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                gvweekplnqty.Columns.Add(btn);
                btn.HeaderText = "Select";
                btn.Text = "Click Me";
                btn.Name = "btnClickMe";
                btn.UseColumnTextForButtonValue = true;
            }
        }

        private void gvweekplnqty_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvweekplnqty.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {

                Production_DashBoard.ProductionExecutionView c = new ProductionExecutionView();
                c._PlanningID = Convert.ToInt32(Convert.ToInt32(gvweekplnqty["PLANNINGID", e.RowIndex].Value.ToString()));
                c._PlanningFromAndTo = Convert.ToString(Convert.ToString(gvweekplnqty["PLANNINGDATEFROMANDTO", e.RowIndex].Value.ToString()));
                //c._BookingStatus = Convert.ToString(Convert.ToString(gvweekplnqty["BOOKINGSTATUS", e.RowIndex].Value.ToString()));
                this.Close();
                c.Show();

            }
        }

        private void gvweekplnqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {

            Common.RowPostPaint(sender, e);
        }

        private void gvweekplnqty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
