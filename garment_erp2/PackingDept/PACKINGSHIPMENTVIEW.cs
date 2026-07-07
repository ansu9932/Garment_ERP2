using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PackingDept
{
    public partial class PACKINGSHIPMENTVIEW : Form
    {
        public PACKINGSHIPMENTVIEW()
        {
            InitializeComponent();
            

        }

        private void PACKINGSHIPMENTVIEW_Load(object sender, EventArgs e)
        {
            //timer2.Interval = 300000;//5 minutes
            timer2.Interval = 1000;//5 minutes
            timer2.Start();
            timer2.Tick += timer2_Tick;
            this.WindowState = FormWindowState.Maximized;
        }

        void timer2_Tick(object sender, EventArgs e)
        {
            RefreshMyForm();
        }


        private void RefreshMyForm()
        {

            //update form with latest Data
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.GetPackingView("GetPackingView");
            gvlivepklist.DataSource = dt;
            Common.gridcolor2(gvlivepklist);
            gvlivepklist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvlivepklist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
           
        }

        private void gvlivepklist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }
    }
}
