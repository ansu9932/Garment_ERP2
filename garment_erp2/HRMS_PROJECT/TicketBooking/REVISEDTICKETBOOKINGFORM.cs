using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.TicketBooking
{
    public partial class REVISEDTICKETBOOKINGFORM : Form
    {
        public REVISEDTICKETBOOKINGFORM()
        {
            InitializeComponent();
        }

        private void PNLTICKETHISTRY_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TXTSEARCHEMPNAME_TextChanged(object sender, EventArgs e)
        {
            GVSEARCHEMPNAME.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); GVSEARCHEMPNAME.DataSource = dt;
            dt = bal.GetVacationFullDetailsbyEmpnAME("GetVacationFullDetailsbyEmpnAME", TXTSEARCHEMPNAME.Text.Trim().ToUpper());
            GVSEARCHEMPNAME.DataSource = dt; Common.gridcolor2(GVSEARCHEMPNAME);
            GVSEARCHEMPNAME.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

            GVSEARCHEMPNAME.Columns.Add(btn2);
            btn2.HeaderText = "View";
            btn2.Text = "View";
            btn2.Name = "btnView";
            btn2.Width = 90;
            btn2.UseColumnTextForButtonValue = true;
        }

        private void GVSEARCHEMPNAME_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVSEARCHEMPNAME.Columns["btnView"].Index && e.RowIndex >= 0)
            {
                //_empid = Convert.ToInt32(GVSEARCHEMPNAME["empid", e.RowIndex].Value.ToString());
                TicketBooking.RevisedTicketBookingConfirmation a = new RevisedTicketBookingConfirmation();
                a._vid= Convert.ToInt32(GVSEARCHEMPNAME["ID", e.RowIndex].Value.ToString());
                a._empid = Convert.ToInt32(GVSEARCHEMPNAME["EMPID", e.RowIndex].Value.ToString());
                this.Close();
                a.Show();
                
            }
        }

        private void REVISEDTICKETBOOKINGFORM_Load(object sender, EventArgs e)
        {

        }
    }
}
