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
    
    public partial class etfwisehistry : Form
    {
        public string _etfno;
        public string _COLOR;
        public etfwisehistry()
        {
            InitializeComponent();
        }

        private void etfwisehistry_Load(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.Getonthewaystock("getonthewaylistbyetfno");
            if (dt.Rows.Count > 0)
            {
                DataView dv111 = new DataView();
                dv111 = dt.DefaultView;
                dv111.RowFilter = "ETFNO= '" + _etfno.Trim().ToString() + "'";
                dt = dv111.ToTable();

                DataView dv11 = new DataView();
                dv11 = dt.DefaultView;
                dv11.RowFilter = "color='" + _COLOR.Trim().ToUpper() + "'";
                dt = dv11.ToTable();

                gvonthewayLIST.Visible = true;
                gvonthewayLIST.DataSource = dt;
                //getqty(dt);


                gvonthewayLIST.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvonthewayLIST.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


                gvonthewayLIST.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvonthewayLIST.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvonthewayLIST.RowHeadersDefaultCellStyle.BackColor = Color.Black;

            }
        }

        private void gvonthewayLIST_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvonthewayLIST.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvonthewayLIST.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            tlblPriceTotal.Text = "Sum: " + sumNumbers.ToString();
            tlblSelectedCellsTotal.Text = "Total Selected: " + gvonthewayLIST.SelectedCells.Count.ToString();
        }
    }
}
