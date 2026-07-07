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
    public partial class BOMLIST : Form
    {
        DataTable dtmain = new DataTable();
        public string _bookitemid = "";
        public BOMLIST()
        {
            InitializeComponent();
        }

        private void BOMLIST_Load(object sender, EventArgs e)
        {
            if (_bookitemid != "")
            {

                txtSupplierName.Text = _bookitemid.ToString();
                BAL_booking bal = new BAL_booking();
                bind_fabric(txtSupplierName.Text);
                if (txtSupplierName.Text != "")
                {
                    ddlpolist.DataSource = null;
                    DataTable dt = new DataTable();
                    dt = bal.Getbombybookno("getpodetailsbybookno", Convert.ToInt32(txtSupplierName.Text));
                    ddlpolist.DataSource = dt;
                    ddlpolist.DisplayMember = "pono";
                    ddlpolist.ValueMember = "pono";

                }
            }
            //bind_fabric(_bookitemid.ToString());
        }

        private void bind_fabric(string _bookno)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = null; dt1 = null;
            gvfabric.DataSource = dt;
            gvtrims.DataSource = dt1;
            dt = bal.GETfabricbom("bindfabric", _bookno);
            dt1 = bal.GETfabricbom("bindtrimsdetails", _bookno);
            if (dt.Rows.Count > 0)
            {

                gvfabric.DataSource = dt;
                lblusername.Text = "Username : " + dt.Rows[0]["username"].ToString().ToUpper();

                //gvfabric.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                //gvfabric.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                //gvfabric.AllowUserToOrderColumns = true;

                //gvtrims.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                //gvtrims.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                //gvtrims.AllowUserToOrderColumns = true;


                //gvfabric.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                //gvfabric.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                //gvfabric.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                //gvfabric.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                //gvfabric.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                //gvfabric.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                //gvfabric.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                //this.gvfabric.GridColor = Color.Black;
                //this.gvfabric.BorderStyle = BorderStyle.FixedSingle;
                //this.gvfabric.CellBorderStyle =
                //    DataGridViewCellBorderStyle.Single;
                //this.gvfabric.RowHeadersBorderStyle =
                //    DataGridViewHeaderBorderStyle.Single;
                //this.gvfabric.ColumnHeadersBorderStyle =
                //    DataGridViewHeaderBorderStyle.Single;


                //if (gvonthewaystock.Rows[e.RowIndex].Cells["isontheway"].Value != null && !string.IsNullOrEmpty(gvstock.Rows[e.RowIndex].Cells["isontheway"].Value.ToString()))
                //{
                //    if (gvonthewaystock.Rows[e.RowIndex].Cells["isontheway"].Value.ToString().Trim() == "YES")
                //        gvonthewaystock.Rows[e.RowIndex].DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.Cyan, ForeColor = Color.DarkBlue };
                //}
                //else
                //{
                //    gvonthewaystock.Rows[e.RowIndex].Cells[3].Style = gvstock.DefaultCellStyle;
                //}




            }
            if (dt1.Rows.Count > 0)
            {
                gvtrims.DataSource = dt1;
                dtmain = dt1;

                //gvtrims.CellFormatting += new DataGridViewCellFormattingEventHandler(gvtrims_CellFormatting);

                //gvtrims.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                //gvtrims.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                //gvtrims.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                //gvtrims.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                //gvtrims.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                //gvtrims.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                //gvtrims.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
            }
        }

        private void txtSupplierName_TextChanged(object sender, EventArgs e)
        {
            //BAL_booking bal = new BAL_booking();
            //bind_fabric(txtSupplierName.Text);
            //if (txtSupplierName.Text != "")
            //{
            //    ddlpolist.DataSource = null;
            //    DataTable dt = new DataTable();
            //    dt = bal.Getbombybookno("getpodetailsbybookno", Convert.ToInt32(txtSupplierName.Text));
            //    ddlpolist.DataSource = dt;
            //    ddlpolist.DisplayMember = "pono";
            //    ddlpolist.ValueMember = "pono";

            //}
        }

        private void ddlpolist_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chkpono.Checked == true)
            {
                if (ddlpolist.Text != "" && ddlpolist.Text != null && ddlpolist.Text != "--SELECT--" && ddlpolist.Text != "System.Data.DataRowView")
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;
                    dt = bal.getbomdetailsbybookandpowise("getpowisedetailsbom", (txtSupplierName.Text), (ddlpolist.Text));

                    if (dt.Rows.Count > 0 && dt != null)
                    {

                        //gvfabric.DataSource = dt;
                        gvtrims.DataSource = dt;
                    }

                }
            }
            else if (chkpono.Checked == false)
            {
                BAL_booking bal = new BAL_booking();
                bind_fabric(txtSupplierName.Text);
                if (txtSupplierName.Text != "")
                {
                    ddlpolist.DataSource = null;
                    DataTable dt = new DataTable();
                    dt = bal.Getbombybookno("getpodetailsbybookno", Convert.ToInt32(txtSupplierName.Text));
                    ddlpolist.DataSource = dt;
                    ddlpolist.DisplayMember = "pono";
                    ddlpolist.ValueMember = "pono";

                }
            }
        }

        private void chkpono_CheckedChanged(object sender, EventArgs e)
        {
            if (chkpono.Checked == true)
            {
                ddlpolist.Enabled = true; ddlpolist.Focus();
                if (ddlpolist.Text != "" && ddlpolist.Text != null && ddlpolist.Text != "--SELECT--" && ddlpolist.Text != "System.Data.DataRowView")
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;
                    dt = bal.getbomdetailsbybookandpowise("getpowisedetailsbom", (txtSupplierName.Text), (ddlpolist.Text));

                    if (dt.Rows.Count > 0 && dt != null)
                    {

                        //gvfabric.DataSource = dt;
                        gvtrims.DataSource = dt;

                    }

                }
            }
            else if (chkpono.Checked == false)
            {
                ddlpolist.Enabled = false;
                BAL_booking bal = new BAL_booking();
                bind_fabric(txtSupplierName.Text);
                if (txtSupplierName.Text != "")
                {
                    ddlpolist.DataSource = null;
                    DataTable dt = new DataTable();
                    dt = bal.Getbombybookno("getpodetailsbybookno", Convert.ToInt32(txtSupplierName.Text));
                    ddlpolist.DataSource = dt;
                    ddlpolist.DisplayMember = "pono";
                    ddlpolist.ValueMember = "pono";

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            //print option for bom list
            ////get print priview
            ////print TRIMS PURCHASE ORDER List


            try
            {
                if (DialogResult.Yes == MessageBox.Show("DO You Want to Print this stock record?", "Edit Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    //decimal ostk = 0;

                    System.Data.DataTable dtreport = new System.Data.DataTable();
                    BAL_booking bal = new BAL_booking();
                    dtreport = dtmain;
                    if (dtreport.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report("posheet", "", dtreport, "P");
                        r.Show();
                    }
                    else
                    {
                        MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }


                }

            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void txtSupplierName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                bind_fabric(txtSupplierName.Text);
                if (txtSupplierName.Text != "")
                {
                    ddlpolist.DataSource = null;
                    DataTable dt = new DataTable();
                    dt = bal.Getbombybookno("getpodetailsbybookno", Convert.ToInt32(txtSupplierName.Text));
                    ddlpolist.DataSource = dt;
                    ddlpolist.DisplayMember = "pono";
                    ddlpolist.ValueMember = "pono";

                }
            }
        }

        private void gvtrims_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
        }

        private void gvtrims_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            
            DataGridViewRow tblrow = gvtrims.Rows[e.RowIndex];
            if (tblrow.Cells["status"].Value.ToString() == "IN HOUSE")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }
            if (tblrow.Cells["status"].Value.ToString() == "RESERVE")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Aqua;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }
            else if (tblrow.Cells["status"].Value.ToString() == "APPROVED")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Yellow;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }
            else if (tblrow.Cells["status"].Value.ToString() == "UNAPPROVED")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Red;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }


            //gvtrims.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            tblrow.DefaultCellStyle.SelectionBackColor = Color.White;
            tblrow.DefaultCellStyle.SelectionForeColor = Color.Black;

        }

        private void gvfabric_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void gvtrims_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void gvfabric_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {

        }

        private void btnclear_Click(object sender, EventArgs e)
        {

        }
    }
}
