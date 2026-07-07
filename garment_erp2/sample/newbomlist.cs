using garment_erp2.App_Code;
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
    public partial class newbomlist : Form
    {
        DataTable dtmain = new DataTable();
        DataTable dtsewing = new DataTable();
        DataTable dtpacking = new DataTable();
        string _lpono = string.Empty;
        public string _bookitemid = "";
        public Int32 _bookno = 0;

        public newbomlist()
        {
            InitializeComponent();
        }

        private void newbomlist_Load(object sender, EventArgs e)
        {
            if (_bookitemid != "")
            {
                txtSupplierName.Text = _bookitemid.ToString();
                BAL_booking bal = new BAL_booking();
                bind_fabric(txtSupplierName.Text);

            }
            ////ddlcmbmerch.Items.Clear();
            //DataTable dtmer = new DataTable();
            //dtmer = null;
            //BAL_booking bal2 = new BAL_booking();
            //dtmer = bal2.IU_bomlist1("getmarchant");
            //if (dtmer.Rows.Count > 0)
            //{
            //    ddlcmbmerch.DataSource = dtmer;
            //    ddlcmbmerch.DisplayMember = "username";
            //    ddlcmbmerch.ValueMember = "regid";

            //}
            if (_bookno > 0)
            {
                txtSupplierName.Text = _bookno.ToString();
                gvfabric.DataSource = null;
                GVJOBWORKLIST.DataSource = null;
                GVMAINLIST.DataSource = null;
                gvpkingtrims.DataSource = null;
                gvsewingtrims.DataSource = null;


                BAL_booking bal = new BAL_booking();
                bind_fabric(txtSupplierName.Text);
                ApprovalStage();
                bktrmcst();
            }

        }
        public void datagridcolor(DataGridView gv)
        {
            gv.EnableHeadersVisualStyles = false;

            gv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            gv.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gv.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gv.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;
            gv.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;

            //gv.RowsDefaultCellStyle.SelectionBackColor = Color.Black;
            gv.RowsDefaultCellStyle.SelectionForeColor = Color.Black;


            gv.GridColor = Color.Black;
            gv.BorderStyle = BorderStyle.FixedSingle;
            gv.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            gv.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            gv.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
        }
        private void bind_fabric(string _bookno)
        {
            lblindiaprice.Visible = false;
                    
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            sewingtreewise.Nodes.Clear();
            PACKINGTREEVIEW.Nodes.Clear();


            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt11 = new DataTable();
            DataTable dt22 = new DataTable();
            DataTable DTJOB = new DataTable();
            dt = null; dt1 = null;
            gvfabric.DataSource = null;
            gvsewingtrims.DataSource = null; ;
            gvpkingtrims.DataSource = null;
            GVJOBWORKLIST.DataSource = null;
            DTJOB = null;

            DTJOB = bal.IU_bomlist("JOBWORKLISTBYBOOKNO", Convert.ToInt32(_bookno));

            dt = bal.IU_bomlist("bindfabric", Convert.ToInt32(_bookno));
            dt1 = bal.IU_bomlist("bindsewingtrims", Convert.ToInt32(_bookno));
            dt2 = bal.IU_bomlist("bindpackingtrims", Convert.ToInt32(_bookno));

            dt11 = bal.IU_bomlist("bindsewingtrims1", Convert.ToInt32(_bookno));
            dt22 = bal.IU_bomlist("bindpackingtrims1", Convert.ToInt32(_bookno));

            DataTable dtbom = new DataTable();
            GVBOMLIST.Columns.Clear();
            dtbom = bal.GETBOMLIST("GETBOMLIST_newformate", Convert.ToInt32(_bookno));
            GVBOMLIST.DataSource = dtbom;
            GVBOMLIST.Columns[0].Visible = false;
            Common.gridcolor1(GVBOMLIST);
            
            GVBOMLIST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            GVBOMLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            GVBOMLIST.DefaultCellStyle.BackColor = Color.AliceBlue;

            GVBOMLIST.Columns[1].Frozen = true;

            if (DTJOB.Rows.Count > 0)
            {
                GVJOBWORKLIST.DataSource = DTJOB;
            }

            //if (dt.Rows.Count > 0)

            DataTable dtmainlist1 = bal.maindetails_booking("maindetails", Convert.ToInt32(_bookno));

            if (dtmainlist1.Rows.Count > 0)
            {
                lblproductname.Text = dtmainlist1.Rows[0]["productname"].ToString();
                //lbldeleverterms.Text = "DELEVER TERMS : " + getdetailsbybookno[0].deleveryterms;
                lbletno.Text = dtmainlist1.Rows[0]["etno"].ToString();
                //lblhandfeelref.Text = "HANDFEEL REF: " + getdetailsbybookno[0].handloomref;
                lblregisterdate.Text = dtmainlist1.Rows[0]["date"].ToString();
                lblseason.Text = dtmainlist1.Rows[0]["season"].ToString();
                //lblshipby.Text = "SHIP BY : " + getdetailsbybookno[0].shipby;

                lblbrandname.Text = dtmainlist1.Rows[0]["brandname"].ToString();

                lblbomstatus.Text = "STATUS : " + dtmainlist1.Rows[0]["bomstatus"].ToString() + " ON " + dtmainlist1.Rows[0]["BOMCLOSINGDATE"].ToString();

                lbltotalqty.Text = dtmainlist1.Rows[0]["ttlqty"].ToString();
                lblusername.Text = dtmainlist1.Rows[0]["USERNAME"].ToString();
                LBLCM_VALUE.Text = dtmainlist1.Rows[0]["cm_value"].ToString();
                lnkbuyerenquiryno.Text = dtmainlist1.Rows[0]["buyerenquiryid"].ToString();

                DataTable dtmainlist = bal.IU_bomlist("maindetails", Convert.ToInt32(_bookno));
                GVMAINLIST.DataSource = dtmainlist;


                bal_add_accountinvoice bal1 = new bal_add_accountinvoice();
                DataTable dtindia = new DataTable();
                dtindia = bal1.cstsheetpurchaseorderlistbylpono("GetIndiaCostingValuebyenquiryid", Convert.ToInt32(txtSupplierName.Text.Trim()));
                label3.Text = "CM VALUE";

                if (dtindia.Rows.Count > 0)
                {
                    label3.Text = "INDIA CM VAL : ";
                    LBLCM_VALUE.Text = LBLCM_VALUE.Text = "INDIA :";
                    LBLCM_VALUE.Text = dtindia.Rows[0]["fcycmvalue"].ToString();
                    lblindiaprice.Visible = true;
                    lblindiaprice.Text = "India Price $" + dtindia.Rows[0]["indiaprice"].ToString();
                }


            }

            if (dt11.Rows.Count > 0)
            {

                sewingtreewise.Nodes.Clear();

                ddlsewingitemname.DataSource = dt11;
                ddlsewingitemname.DisplayMember = "ITEMNAME";
                ddlsewingitemname.ValueMember = "ITEMNAME";
                for (int j = 0; j < dt11.Rows.Count; j++)
                {
                    sewingtreewise.Nodes.Add(dt11.Rows[j]["ITEMNAME"].ToString());
                    

                }
                sewingtreewise.Nodes.Add("ALL");
            }

            if (dt22.Rows.Count > 0)
            {

                PACKINGTREEVIEW.Nodes.Clear();

                for (int j = 0; j < dt22.Rows.Count; j++)
                {
                    PACKINGTREEVIEW.Nodes.Add(dt22.Rows[j]["ITEMNAME"].ToString());

                }
                PACKINGTREEVIEW.Nodes.Add("ALL");
            }
            gvfabric.DataSource = dt;
            gvsewingtrims.DataSource = dt1;
            gvpkingtrims.DataSource = dt2;

            //gvsewingtrims.Columns[5].Frozen = true;
            //gvpkingtrims.Columns[5].Frozen = true;


            dtsewing = dt1;
            dtpacking = dt2;

            datagridcolor(gvfabric);
            datagridcolor(GVJOBWORKLIST);
            datagridcolor(GVMAINLIST);
            datagridcolor(gvpkingtrims);
            datagridcolor(gvsewingtrims);


            if (dt.Rows.Count > 0)
            {
                //lblusername.Text = "Username : " + dt.Rows[0]["username"].ToString().ToUpper();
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
            //if (chkpono.Checked == true)
            //{
            //    if (ddlpolist.Text != "" && ddlpolist.Text != null && ddlpolist.Text != "--SELECT--" && ddlpolist.Text != "System.Data.DataRowView")
            //    {
            //        BAL_booking bal = new BAL_booking();
            //        DataTable dt = new DataTable();
            //        dt = null;
            //        dt = bal.getbomdetailsbybookandpowise("getpowisedetailsbom", (txtSupplierName.Text), (ddlpolist.Text));

            //        if (dt.Rows.Count > 0 && dt != null)
            //        {

            //            //gvfabric.DataSource = dt;
            //            gvtrims.DataSource = dt;

            //        }

            //    }
            //}
            //else if (chkpono.Checked == false)
            //{
            //    BAL_booking bal = new BAL_booking();
            //    bind_fabric(txtSupplierName.Text);
            //    if (txtSupplierName.Text != "")
            //    {
            //        ddlpolist.DataSource = null;
            //        DataTable dt = new DataTable();
            //        dt = bal.Getbombybookno("getpodetailsbybookno", Convert.ToInt32(txtSupplierName.Text));
            //        ddlpolist.DataSource = dt;
            //        ddlpolist.DisplayMember = "pono";
            //        ddlpolist.ValueMember = "pono";

            //    }
            //}
        }

        private void chkpono_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkpono.Checked == true)
            //{
            //    ddlpolist.Enabled = true; ddlpolist.Focus();
            //    if (ddlpolist.Text != "" && ddlpolist.Text != null && ddlpolist.Text != "--SELECT--" && ddlpolist.Text != "System.Data.DataRowView")
            //    {
            //        BAL_booking bal = new BAL_booking();
            //        DataTable dt = new DataTable();
            //        dt = null;
            //        dt = bal.getbomdetailsbybookandpowise("getpowisedetailsbom", (txtSupplierName.Text), (ddlpolist.Text));

            //        if (dt.Rows.Count > 0 && dt != null)
            //        {

            //            //gvfabric.DataSource = dt;
            //            gvtrims.DataSource = dt;

            //        }

            //    }
            //}
            //else if (chkpono.Checked == false)
            //{
            //    ddlpolist.Enabled = false;
            //    BAL_booking bal = new BAL_booking();
            //    bind_fabric(txtSupplierName.Text);
            //    if (txtSupplierName.Text != "")
            //    {
            //        ddlpolist.DataSource = null;
            //        DataTable dt = new DataTable();
            //        dt = bal.Getbombybookno("getpodetailsbybookno", Convert.ToInt32(txtSupplierName.Text));
            //        ddlpolist.DataSource = dt;
            //        ddlpolist.DisplayMember = "pono";
            //        ddlpolist.ValueMember = "pono";

            //    }
            //}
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
                gvfabric.DataSource = null;
                GVJOBWORKLIST.DataSource = null;
                GVMAINLIST.DataSource = null;
                gvpkingtrims.DataSource = null;
                gvsewingtrims.DataSource = null;


                BAL_booking bal = new BAL_booking();
                bind_fabric(txtSupplierName.Text);
                ApprovalStage();
                bktrmcst();
            }
        }

        private void bktrmcst()
        {
            lblenquirytrimsvalue.Text = "0";

            DataTable dtreport = new DataTable();
            DataTable dtsumcst = new DataTable();
            DataTable dtindia = new DataTable();

            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            dtreport = bal.cstsheetpurchaseorderlistbylpono("cstsheetpurchaseorderlistbybookno", Convert.ToInt32(txtSupplierName.Text.Trim()));
            dtsumcst = bal.cstsheetpurchaseorderlistbylpono("cstsheetpurchaseorderlistbybooknottl", Convert.ToInt32(txtSupplierName.Text.Trim()));

            dtindia = bal.cstsheetpurchaseorderlistbylpono("GetIndiaCostingValuebyenquiryid", Convert.ToInt32(txtSupplierName.Text.Trim()));


            if (dtreport.Rows.Count > 0)
            {
                

                GVBOOKINGCST.DataSource = dtreport;
                Common.gridcolor2(GVBOOKINGCST);
                GVBOOKINGCST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                if (dtsumcst.Rows.Count > 0)
                {
                    lblenquirytrimsvalue.Text = dtsumcst.Rows[0][0].ToString();
                    //lbltrmcost.Text = dtsumcst.Rows[0][0].ToString();
                }
                GVBOOKINGCST.Columns["BOOKNO"].Visible = false;
                GVBOOKINGCST.Columns["buyerstyleno"].Visible = false;
                GVBOOKINGCST.Columns["PRODUCTNAME"].Visible = false;
                GVBOOKINGCST.Columns["CONSUPTION"].Width = 50;
                GVBOOKINGCST.Columns["EXCESS"].Width = 50;

            }
        }
        public void ApprovalStage()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            GVAPPROVALSTAGE.DataSource = dt;
            dt = bal.BIND_HISTRYaPPROVALpROCESSBYID("getApprovalStageList", Convert.ToInt32(txtSupplierName.Text.Trim()));
            GVAPPROVALSTAGE.DataSource = dt;
            Common.gridcolor2(GVAPPROVALSTAGE);
        }
        private void gvtrims_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
        }

        private void gvtrims_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {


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
            DataGridViewRow tblrow = gvfabric.Rows[e.RowIndex];
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "IN HOUSE")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "RESERVE")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Aqua;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "TO BE CONFORMED")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Yellow;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Red;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "ORDER PLACE")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Red;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {

        }

        private void gvsewingtrims_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            DataGridViewRow tblrow = gvsewingtrims.Rows[e.RowIndex];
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
            else if (tblrow.Cells["status"].Value.ToString() == "STOCK")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Aquamarine;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        private void gvsewingtrims_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvpkingtrims_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvpkingtrims_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            DataGridViewRow tblrow = gvpkingtrims.Rows[e.RowIndex];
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
            else if (tblrow.Cells["status"].Value.ToString() == "STOCK")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Aquamarine;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
            }

        }

        private void gvfabric_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chksewingitemname_CheckedChanged(object sender, EventArgs e)
        {
            if (chksewingitemname.Checked == true)
            {
                ddlsewingitemname.Enabled = true; ddlsewingitemname.Focus();


            }
            else if (chksewingitemname.Checked == false)
            {
                ddlsewingitemname.Enabled = false;
                bind_fabric((txtSupplierName.Text));
            }
        }

        private void ddlsewingitemname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                searchsewingtrims();
            }
        }

        private void searchsewingtrims_tree()
        {
            BAL_booking bal = new BAL_booking();

            dtsewing = bal.IU_bomlist("bindsewingtrims", Convert.ToInt32(txtSupplierName.Text));
            if (sewingtreewise.SelectedNode.Text.Trim().ToUpper() == "ALL")
            {
                bind_fabric(txtSupplierName.Text);
            }
            else
            {
                DataView dv11 = new DataView();
                dv11 = dtsewing.DefaultView;
                dv11.RowFilter = "ITEMNAME= '" + sewingtreewise.SelectedNode.Text + "'";
                dtsewing = dv11.ToTable();
                gvsewingtrims.DataSource = dtsewing;
                //gvsewingtrims.Columns[5].Frozen = true;

            }
        }
        private void searchsewingtrims()
        {
            BAL_booking bal = new BAL_booking();

            dtsewing = bal.IU_bomlist("bindsewingtrims", Convert.ToInt32(txtSupplierName.Text));

            DataView dv11 = new DataView();
            dv11 = dtsewing.DefaultView;
            dv11.RowFilter = "ITEMNAME= '" + ddlsewingitemname.Text.Trim().ToUpper() + "'";
            dtsewing = dv11.ToTable();
            gvsewingtrims.DataSource = dtsewing;
            //gvsewingtrims.Columns[5].Frozen = true;

        }

        private void ddlsewingitemname_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void ddlsewingitemname_SelectedIndexChanged(object sender, EventArgs e)
        {
            searchsewingtrims();
        }

        private void sewingtreewise_AfterSelect(object sender, TreeViewEventArgs e)
        {
            searchsewingtrims_tree();

            //dataGridView1.DataSource = dt;
        }

        private void PACKINGTREEVIEW_AfterSelect(object sender, TreeViewEventArgs e)
        {
            searchpackingtrims_tree();

        }

        private void searchpackingtrims_tree()
        {
            BAL_booking bal = new BAL_booking();

            dtpacking = bal.IU_bomlist("bindpackingtrims", Convert.ToInt32(txtSupplierName.Text));

            if (PACKINGTREEVIEW.SelectedNode.Text.Trim().ToUpper() == "ALL")
            {
                bind_fabric(txtSupplierName.Text);

            }
            else
            {
                DataView dv11 = new DataView();
                dv11 = dtpacking.DefaultView;
                dv11.RowFilter = "ITEMNAME= '" + PACKINGTREEVIEW.SelectedNode.Text + "'";
                dtpacking = dv11.ToTable();
                gvpkingtrims.DataSource = dtpacking;
                //gvpkingtrims.Columns[5].Frozen = true;

            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click_1(object sender, EventArgs e)
        {
            //print option for bom list
            ////get print priview
            ////print TRIMS PURCHASE ORDER List


            try
            {
                if (DialogResult.Yes == MessageBox.Show("DO You Want to Print this stock record?", "Edit Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    //decimal ostk = 0;

                    //System.Data.DataTable dtreport = new System.Data.DataTable();
                    //BAL_booking bal = new BAL_booking();
                    //dtreport = bal.IU_bomlist("getpodetails", Convert.ToInt32(textBox1.Text));
                    //if (dtreport.Rows.Count > 0)
                    //{
                    //    rptViewer r = new rptViewer();
                    //    r.View_Report("Copy of Copy of posheet.rpt", "", dtreport, "P");
                    //    r.Show();
                    //}
                    //else
                    //{
                    //    MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    //}


                }

            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            foreach (DataGridViewRow dr in gvsewingtrims.Rows)
            {
                var getall = (from x in context.createbomdetails
                              where x.bomitemid == Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString())
                              select x).ToList();
                if (getall.Count() > 0)
                {
                    foreach (App_Code.createbomdetail c in getall)
                    {
                        c.placement = dr.Cells["placement"].Value.ToString().ToUpper();
                        c.itemreferencename = dr.Cells["itemreferencename"].Value.ToString().ToUpper();
                        c.remark = dr.Cells["remark"].Value.ToString().ToUpper();
                        context.SubmitChanges();
                    }
                }
            }
            BAL_booking bal = new BAL_booking();
            bind_fabric(txtSupplierName.Text);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //gvpkingtrims 
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            foreach (DataGridViewRow dr in gvpkingtrims.Rows)
            {
                var getall = (from x in context.createbomdetails
                              where x.bomitemid == Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString())
                              select x).ToList();
                if (getall.Count() > 0)
                {
                    foreach (App_Code.createbomdetail c in getall)
                    {
                        c.placement = dr.Cells["placement"].Value.ToString().ToUpper();
                        c.itemreferencename = dr.Cells["itemreferencename"].Value.ToString().ToUpper();
                        c.shadereference = dr.Cells["shadereference"].Value.ToString().ToUpper();
                        c.remark = dr.Cells["remark"].Value.ToString().ToUpper();
                        context.SubmitChanges();
                    }
                }
            }
            BAL_booking bal = new BAL_booking();
            bind_fabric(txtSupplierName.Text);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //gvpkingtrims 
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            foreach (DataGridViewRow dr in GVJOBWORKLIST.Rows)
            {
                var getall = (from x in context.createbomdetails
                              where x.bomitemid == Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString())
                              select x).ToList();
                if (getall.Count() > 0)
                {
                    foreach (App_Code.createbomdetail c in getall)
                    {
                        c.placement = dr.Cells["placement"].Value.ToString().ToUpper();
                        c.itemreferencename = dr.Cells["itemreferencename"].Value.ToString().ToUpper();
                        //c.remark = dr.Cells["remark"].Value.ToString().ToUpper();
                        context.SubmitChanges();
                    }
                }
            }
            BAL_booking bal = new BAL_booking();
            bind_fabric(txtSupplierName.Text);

        }

        private void ddlcmbmerch_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlbooking.Text != "" && ddlbooking.Text != null && ddlbooking.Text != "System.Data.DataRowView")


        }

        private void ddlcmbmerch_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (checkBox1.Checked == true)
            //{
            //    App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //    if (ddlcmbmerch.SelectedValue.ToString() != "System.Data.DataRowView")
            //    {
            //        txtSupplierName.DataSource = null;
            //        BAL_booking bal = new BAL_booking();
            //        DataTable dt = new DataTable();
            //        dt = null;

            //        gvfabric.DataSource = null;
            //        GVJOBWORKLIST.DataSource = null;
            //        GVMAINLIST.DataSource = null;
            //        gvpkingtrims.DataSource = null;
            //        gvsewingtrims.DataSource = null;

            //        dt = bal.IU_bomlist("getbookingdescbymerch", Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()));
            //        if (dt.Rows.Count > 0)
            //        {
            //            txtSupplierName.DataSource = dt;
            //            txtSupplierName.DisplayMember = "bookno";
            //            txtSupplierName.ValueMember = "regid";
            //        }
            //    }
            //}
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            //if (checkBox1.Checked == true)
            //{
            //    ddlcmbmerch.Enabled = true;
            //    ddlcmbmerch.Focus();
            //}
            //else if (checkBox1.Checked == false)
            //{
            //    ddlcmbmerch.Enabled = false;
            //}
        }

        private void ddlcmbmerch_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void gvfabric_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            _lpono = null;
            if (e.Button == MouseButtons.Right)
            {
                _lpono = null;

                _lpono = gvfabric[e.ColumnIndex, e.RowIndex].Value.ToString();

                gvfabric.ContextMenuStrip = contextMenuStrip1;

            }
        }
        private void contextMenuStrip1_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("SHIPPINGGOODSLIST");
            MessageBox.Show(_lpono);
        }

        private void contextMenuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            try
            {
                ToolStripItem item = e.ClickedItem;
                string _LPONO = string.Empty;

                if (e.ClickedItem.Text.ToLower() == "INVOICEQTY")
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;
                    dt = bal.SUMMARYREPORT("SHIPPINGGOODSLIST");
                    MessageBox.Show(_lpono);
                }
            }
            catch (Exception e1)
            {
                MessageBox.Show(e1.Message);
            }
        }

        private void contextMenuStrip1_Opened(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            if (menu != null)
            {
                menu.Show();
            }
        }

        private void iNVOICEQTYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.SUMMARYREPORT("SHIPPINGGOODSLIST");
            //MessageBox.Show(_lpono);
            fabric.fabricinvoiceqtylist fb = new garment_erp2.fabric.fabricinvoiceqtylist();
            fb._lpono = Convert.ToInt32(_lpono);
            fb.Show();

        }
        private DataTable bind_viewbuyerenquirylist_histry()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //gvenquiryitemlist.DataSource = null;
            dt = bal.selectallbuyerenquiryhistryreportlist11("selectallbuyerenquiryhistryreportlist1", Convert.ToInt32(lnkbuyerenquiryno.Text.Trim()));

            return dt;
        }

        private void lnkbuyerenquiryno_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnlenquirylist.Visible = true;
            pnlenquirylist.BringToFront();
            //gvenquiryitemlist.DataSource = null;
            DataTable dt1 = new DataTable();
            dt1 = bind_viewbuyerenquirylist_histry();
            //gvenquiryitemlist.DataSource = dt1;
            if (dt1.Rows.Count > 0)
            {
                pnlenquirylist.BringToFront();

                pnlenquirylist.Height = 1262;
                richTextBox1.Height = 1000;

                LBLOPENTIME.Text = dt1.Rows[0]["OPENTIME"].ToString();
                LBLCLOSINGTIME.Text = dt1.Rows[0]["closingdatetime"].ToString();
                LBLENQUIRYSTATUS.Text = dt1.Rows[0]["ENQSTATUS"].ToString().ToUpper();

                VIEWCOMMENTLIST_Admin(Convert.ToInt32(lnkbuyerenquiryno.Text.Trim()));
                //    gvenquiryitemlist.Columns["styleorderitemid"].Visible = false;
                //  Common.gridcolor2(gvenquiryitemlist);
            }

        }
        private void VIEWCOMMENTLIST_Admin(int p)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            List<string> ls = new List<string>();
            List<string> lsC = new List<string>();
            richTextBox1.Text = "";

            var getcomment = (from x in context.garmentcostinglists
                              where x.buyerenquiryid == p
                              orderby x.gmtcstid descending
                              select x).ToList();
            if (getcomment.Count() > 0)
            {
                _commentlist = getcomment[0].condition.ToUpper();
                if (getcomment.Count() > 0)
                {
                    Font font = new Font("Tahoma", 8, FontStyle.Regular);
                    richTextBox1.SelectionFont = font;
                    richTextBox1.ForeColor = Color.Blue;
                    richTextBox1.Text += _commentlist.ToUpper();
                    richTextBox1.SelectionBackColor = Color.BurlyWood;
                    richTextBox1.SelectionAlignment = HorizontalAlignment.Center;

                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pnlenquirylist.Visible = false;
            richTextBox1.Text = "";
            LBLCLOSINGTIME.Text = "";
            LBLOPENTIME.Text = "";
        }

        private void GVBOMLIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVBOMLIST_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = GVBOMLIST.Rows[e.RowIndex];
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "IN HOUSE")
            {
                //tblrow.DefaultCellStyle.BackColor = Color.Green;
                //tblrow.DefaultCellStyle.ForeColor = Color.Black;
                tblrow.Cells[1].Style.BackColor = Color.Green;
                tblrow.Cells[1].Style.ForeColor = Color.Black;


            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "RESERVE")
            {
                tblrow.Cells[1].Style.BackColor = Color.Aqua;
                tblrow.Cells[1].Style.ForeColor = Color.Black;


            }

            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "APPROVED")
            {
                tblrow.Cells[1].Style.BackColor = Color.Yellow;
                tblrow.Cells[1].Style.ForeColor = Color.Black;

            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "TO BE CONFORMED")
            {
                tblrow.Cells[1].Style.BackColor = Color.Yellow;
                tblrow.Cells[1].Style.ForeColor = Color.Black;

            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            {

                tblrow.Cells[1].Style.BackColor = Color.Red;
                tblrow.Cells[1].Style.ForeColor = Color.Black;

            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "ORDER PLACE")
            {
                tblrow.Cells[1].Style.BackColor = Color.Red;
                tblrow.Cells[1].Style.ForeColor = Color.Black;

            }

        }

        private void PNLBOOKNO_Paint(object sender, PaintEventArgs e)
        {

        }

        private void GVBOOKINGCST_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < GVBOOKINGCST.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(GVBOOKINGCST.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            //lbltotalaed.Text = "Total Selected: " + gvfabricprint.SelectedCells.Count.ToString();
            lbltrmcost.Text = "Sum: " + sumNumbers.ToString();
        }

        private void GVBOOKINGCST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnsearchpanel_Click(object sender, EventArgs e)
        {
            if (pnlempnamelist.Visible == false)
            {
                pnlempnamelist.Visible = true;
                txtbuyerstylename.Focus();
            }
            else if (pnlempnamelist.Visible == true)
            {
                pnlempnamelist.Visible = false;


            }
        }

        private void txtbuyerorderno_TextChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); gvOrderList.Columns.Clear();

            gvOrderList.DataSource = dt;
            dt = bal.SearchOrderDetailsbyBuyerorderno("SearchOrderDetailsbyBuyerorderno", txtbuyerorderno.Text.Trim().ToUpper());
            gvOrderList.DataSource = dt;
            DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

            gvOrderList.Columns.Add(btn2);
            btn2.HeaderText = "View";
            btn2.Text = "View";
            btn2.Name = "btnView";
            btn2.Width = 90;
            btn2.UseColumnTextForButtonValue = true;
        }

        private void txtbuyerstylename_TextChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvOrderList.Columns.Clear();

            gvOrderList.DataSource = dt;
            dt = bal.SearchOrderDetailsbyBuyerStylename("SearchOrderDetailsbyBuyerStylename", txtbuyerstylename.Text.Trim().ToUpper());
            gvOrderList.DataSource = dt;

            DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();

            gvOrderList.Columns.Add(btn2);
            btn2.HeaderText = "View";
            btn2.Text = "View";
            btn2.Name = "btnView";
            btn2.Width = 90;
            btn2.UseColumnTextForButtonValue = true;

        }

        private void gvOrderList_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == gvOrderList.Columns["btnView"].Index && e.RowIndex >= 0)
            {
                txtSupplierName.Text = Convert.ToString(gvOrderList["bookno", e.RowIndex].Value.ToString());

                gvfabric.DataSource = null;
                GVJOBWORKLIST.DataSource = null;
                GVMAINLIST.DataSource = null;
                gvpkingtrims.DataSource = null;
                gvsewingtrims.DataSource = null;
                pnlempnamelist.Visible = false;

                BAL_booking bal = new BAL_booking();
                bind_fabric(txtSupplierName.Text);
                ApprovalStage();
                bktrmcst();
            }
        }

        private void TXTPONO_KeyDown(object sender, KeyEventArgs e)
        {
            erpdbDataContext CONTEXT = new erpdbDataContext();
            var GETBOOKNO = (from x in CONTEXT.generatepos where x.pono == TXTPONO.Text.Trim() select x.bookno).ToList();
            if (GETBOOKNO.Count() > 0) 
            {
                txtSupplierName.Text = GETBOOKNO[0].ToString();

                gvfabric.DataSource = null;
                GVJOBWORKLIST.DataSource = null;
                GVMAINLIST.DataSource = null;
                gvpkingtrims.DataSource = null;
                gvsewingtrims.DataSource = null;


                BAL_booking bal = new BAL_booking();
                bind_fabric(txtSupplierName.Text);
                ApprovalStage();
                bktrmcst();

            }


        }
      
        private void btnBomPrint_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();

            dt = bal.GetBomPrintByBooking("GetBomPrintByBooking", Convert.ToInt32(txtSupplierName.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                this.Enabled = true;
                BAL_booking bal1 = new BAL_booking();
                System.Data.DataSet dt1 = new System.Data.DataSet();
                dt1 = bal1.getcolorwiseqtylistbystyleorderid1("getcolorwiseqtylistbystyleorderid1", Convert.ToInt32(txtSupplierName.Text.Trim()));
                rptViewer r = new rptViewer();
                r.View_Report_PONO11("BOMPRINT", "", dt, "L", dt1);
                r.Show();
            }
            else
            {

                this.Enabled = true;
            }
        }

        private void TXTPONO_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
