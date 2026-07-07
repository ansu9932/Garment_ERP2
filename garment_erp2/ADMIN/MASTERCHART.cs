using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class MASTERCHART : Form
    {
        public MASTERCHART()
        {
            InitializeComponent();
        }

        private void MASTERCHART_Load(object sender, EventArgs e)
        {
            bind_podetails();
        }
        private void bind_podetails()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvmasterreport.DataSource = null;
            dt = bal.IU_bomlist1("masterreportbriefdetails");
            if (dt.Rows.Count > 0)
            {

                gvmasterreport.DataSource = dt;
                gvmasterreport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                gvmasterreport.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                gvmasterreport.AllowUserToOrderColumns = true;


                gvmasterreport.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvmasterreport.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvmasterreport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvmasterreport.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvmasterreport.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                gvmasterreport.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                gvmasterreport.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                this.gvmasterreport.GridColor = Color.Black;
                this.gvmasterreport.BorderStyle = BorderStyle.FixedSingle;
                this.gvmasterreport.CellBorderStyle =
                    DataGridViewCellBorderStyle.Single;
                this.gvmasterreport.RowHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;
                this.gvmasterreport.ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;


            }

        }
    }
}
