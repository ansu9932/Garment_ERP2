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
    public partial class fabricorderlist : Form
    {
        DataTable dtmain = new DataTable();
        public fabricorderlist()
        {
            InitializeComponent();
        }

        private void fabricorderlist_Load(object sender, EventArgs e)
        {
            ddlmerchname.Enabled = false;
            Control_tabindex();
            bind_fabricorderlist();
            bind_merch();
        }

        private void bind_merch()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getsubcategoryname("bindallmerch_fabricorder");
            if (dt.Rows.Count > 0)
            {

                ddlmerchname.DataSource = dt;
                ddlmerchname.DisplayMember = "username";
                ddlmerchname.ValueMember = "regid";
                //comboBox1.Items.Insert(0, "--select---");


            }
        }

        private void bind_fabricorderlist()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //sp -getfabricorderlist

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getontheways("getfabricorderlist");
            gvorderlist.DataSource = null;
            dtmain = dt;
            if (dt.Rows.Count > 0)
            {
                gvorderlist.DataSource = dt;
                gvorderlist.Columns["styleorderitemid"].Visible = false;
                gvorderlist.Columns["bomitemid"].Visible = false;

                gvorderlist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvorderlist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvorderlist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvorderlist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvorderlist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                gvorderlist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                gvorderlist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                SetBorderAndGridlineStyles();

            }

        }
        private void clear()
        {
            chkmerchandiser.Checked = false;
        }
        private void Control_tabindex()
        {
            panel1.TabIndex = 0;
            chkmerchandiser.TabIndex = 3;
            ddlmerchname.TabIndex = 4;
            btnsearch.TabIndex = 5;
            btncancel.TabIndex = 6;
            gvorderlist.TabIndex = 7;
            btnVoucher.TabIndex = 8;
            btnClear1.TabIndex = 9;

        }

        private void btnVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to enter purchase fabric voucher detail?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    int i = 0;
                    foreach (DataGridViewRow dr in gvorderlist.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i++;
                        }
                    }
                    if (i > 0)
                    {
                        int[] OrderIdList = new int[i];
                        int j = 0;
                        foreach (DataGridViewRow dr in gvorderlist.Rows)
                        {
                            if (dr.Cells[0].Value != null)
                            {
                                OrderIdList[j] = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                j++;
                            }
                        }
                        if (j > 0)
                        {
                            fabricpurchaseorder p = new fabricpurchaseorder();
                            p.mode = "Insert";
                            p.OrderIdList = OrderIdList;
                            p.Show();
                            this.Close();
                        }
                        else { MessageBox.Show("No record selected!", "Error"); }
                    }
                    else { MessageBox.Show("No record selected!", "Error"); }
                    Clear_Grid_Check();
                }
            }
            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvorderlist.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }

        private void btnClear1_Click(object sender, EventArgs e)
        {
            Clear_Grid_Check(); clear();
        }
        private void chkmerchandiser_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmerchandiser.Checked == true)
            {
                ddlmerchname.Enabled = true; ddlmerchname.Focus();
            }
            else if (chkmerchandiser.Checked == false)
            {
                ddlmerchname.Enabled = false;
                bind_fabricorderlist();

            }
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            ddlmerchname.Enabled = false;
            Control_tabindex();
            bind_fabricorderlist();
            chkmerchandiser.Checked = false;
            //bind_merch();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            gvorderlist.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getontheways("getfabricorderlist");

            if (dt.Rows.Count > 0)
            {
                dtmain = dt;
                if (chkmerchandiser.Checked == true)
                {
                    DataView dv1 = new DataView();
                    dv1 = dtmain.DefaultView;
                    dv1.RowFilter = "merchandisername= '" + ddlmerchname.Text.Trim().ToUpper() + "'";
                    dt = dv1.ToTable();
                }
                dtmain = dt;
                gvorderlist.DataSource = dt;

                gvorderlist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvorderlist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvorderlist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvorderlist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvorderlist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                gvorderlist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                gvorderlist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
                SetBorderAndGridlineStyles();

            }
            else
            {
                MessageBox.Show("Matched Data Not Found!", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void SetBorderAndGridlineStyles()
        {
            this.gvorderlist.GridColor = Color.Black;
            this.gvorderlist.BorderStyle = BorderStyle.FixedSingle;
            this.gvorderlist.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvorderlist.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvorderlist.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;


            this.gvorderlist.GridColor = Color.Black;
            this.gvorderlist.BorderStyle = BorderStyle.FixedSingle;
            this.gvorderlist.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvorderlist.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvorderlist.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
        }

        private void gvorderlist_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void gvorderlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void ddlmerchname_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void ddlmerchname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnsearch.PerformClick();
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) this.Close();
            bool res = base.ProcessCmdKey(ref msg, keyData);
            return res;
        }
        private void fabricorderlist_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { this.Close(); }
        }

        private void fabricorderlist_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
        private void btnprint_Click(object sender, EventArgs e)
        {
            //print optin for purchase order list 
            //fabricorderlistfrommerch.rpt

            //get print priview
            //print TRIMS PURCHASE ORDER List


            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    this.Text = this.Text + "     [Searching Please Wait...]";
                    this.Enabled = false;
                    System.Data.DataTable dtreport = new System.Data.DataTable();

                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    Int32 i = 0;
                    foreach (DataGridViewRow dr in gvorderlist.Rows)
                    {

                        if (dr.Cells[0].Value != null)
                        {
                            i += 1;
                            Int32 _bomitemid = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                            dt = bal.GetPOSheet("getfabricorderlistbyid", _bomitemid);
                            dtreport.Merge(dt);

                        }
                    }
                    if (i == 0)
                    {
                        dtreport = dtmain;
                    }
                    if (dtreport.Rows.Count > 0)
                    {

                        this.Text = "FABRIC ORDER LIST";
                        this.Enabled = true;

                        rptViewer r = new rptViewer();
                        r.View_Report("fabricorderlistfrommerch", "", dtreport, "L");
                        r.Show();
                    }
                    else
                    {
                        this.Text = "FABRIC ORDER LIST";
                        this.Enabled = true;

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

        private void ddlmerchname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
