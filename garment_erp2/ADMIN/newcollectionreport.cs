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
    public partial class newcollectionreport : Form
    {
        public newcollectionreport()
        {
            InitializeComponent();
        }

        private void newcollectionreport_Load(object sender, EventArgs e)
        {
            uniqubrandname();
            BIND_NEWCOLLECTIONLIST();
        }

        public void uniqubrandname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_bomlist1("newcollectionmerch");
            comboBox1.DataSource = null;
            if (dt.Rows.Count > 0)
            {

                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    //ddlbrand1.Items.Add(dt.Rows[j]["brandname"].ToString());

                    comboBox1.DataSource = dt;
                    comboBox1.DisplayMember = "brandname";
                    comboBox1.ValueMember = "brandname";

                }

            }
        }


        private void BIND_NEWCOLLECTIONLIST()
        {
            //gvnewcollectionlist
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("getallitemnewcolection");
            gvnewcollectionlist.DataSource = null;
            if (dt.Rows.Count > 0)
            {
                gvnewcollectionlist.DataSource = dt;
                gvnewcollectionlist.Columns["ncitemid"].Visible = false;
                gvnewcollectionlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                gvnewcollectionlist.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                gvnewcollectionlist.AllowUserToOrderColumns = true;


                gvnewcollectionlist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvnewcollectionlist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvnewcollectionlist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvnewcollectionlist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvnewcollectionlist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                gvnewcollectionlist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                gvnewcollectionlist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                this.gvnewcollectionlist.GridColor = Color.Black;
                this.gvnewcollectionlist.BorderStyle = BorderStyle.FixedSingle;
                this.gvnewcollectionlist.CellBorderStyle =
                    DataGridViewCellBorderStyle.Single;
                this.gvnewcollectionlist.RowHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;
                this.gvnewcollectionlist.ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;

            }
        }

        private void ddlbrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void txtsearchnewcollection_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.IU_bomlist("getallitemnewcolection1", Convert.ToInt32(txtsearchnewcollection.Text));
                gvnewcollectionlist.DataSource = null;
                if (dt.Rows.Count > 0)
                {
                    gvnewcollectionlist.DataSource = dt;
                    Common.gridcolor1(gvnewcollectionlist);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void chkbrand_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbrand.Checked == true)
            {
                comboBox1.Enabled = true; comboBox1.Focus();
            }
            else if (chkbrand.Checked == false)
            {
                comboBox1.Enabled = false; 
            }
        }

        private void comboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
            if (chkbrand.Checked == true)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.IU_bomlist2("getallitemnewcolection1brndname", (comboBox1.Text.Trim()));
                gvnewcollectionlist.DataSource = null;

                if (dt.Rows.Count > 0)
                {
                    gvnewcollectionlist.DataSource = dt;


                    gvnewcollectionlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                    gvnewcollectionlist.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                    gvnewcollectionlist.AllowUserToOrderColumns = true;


                    gvnewcollectionlist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                    gvnewcollectionlist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                    gvnewcollectionlist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    gvnewcollectionlist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvnewcollectionlist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvnewcollectionlist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                    gvnewcollectionlist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                    this.gvnewcollectionlist.GridColor = Color.Black;
                    this.gvnewcollectionlist.BorderStyle = BorderStyle.FixedSingle;
                    this.gvnewcollectionlist.CellBorderStyle =
                        DataGridViewCellBorderStyle.Single;
                    this.gvnewcollectionlist.RowHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;
                    this.gvnewcollectionlist.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;

                }
            }
        }
    }
}
