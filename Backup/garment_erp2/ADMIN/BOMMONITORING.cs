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
    public partial class BOMMONITORING : Form
    {
        DataTable dtbrand = new DataTable();
        DataTable dtseason = new DataTable();
        DataTable BOMINDEX = new DataTable();
        DataTable BOMINDEX_brand = new DataTable();
        DataTable BOMINDEX_color = new DataTable();
        public string _bookitemid = string.Empty;
        public BOMMONITORING()
        {
            InitializeComponent();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chkseason_CheckedChanged(object sender, EventArgs e)
        {
            if (chkseason.Checked == true)
            {
                cmbseason.Enabled = true; cmbseason.Focus();
            }
            else if (chkseason.Checked == false)
            {
                cmbseason.Enabled = false;
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtsearchbooking_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BIND_BOMLIST(Convert.ToInt32(txtsearchbooking.Text));
            }
        }

        private void BIND_BOMLIST(int _BOOKNO)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            DataTable dtfabcnt = new DataTable();
            DataTable dtgrvfabcnt = new DataTable();
            dtfabcnt = null;
            dtgrvfabcnt = null;

            DataTable dtSEWINGcnt = new DataTable();
            DataTable dtGRVSEWINGcnt = new DataTable();
            dtSEWINGcnt = null;
            dtGRVSEWINGcnt = null;

            DataTable dtPACKcnt = new DataTable();
            DataTable dtGRVPACKcnt = new DataTable();
            dtPACKcnt = null;
            dtGRVPACKcnt = null;

            var getusername = (from x in context.styleordernumbers
                               join x2 in context.registrations
                               on x.regid equals x2.regid
                               where x.styleorderid == Convert.ToInt32(_BOOKNO)
                               select new
                               {
                                   x2.username

                               }).ToList();

            if (getusername.Count() > 0)
            {
                LBLUSERNAME.Text = getusername[0].username.ToUpper();
            }

            dt = bal.IU_bomlist("bindbomlist_monitor", Convert.ToInt32(_BOOKNO));
            gvbomlist.DataSource = dt;
            gvbomlist.Columns["trimssubcategoryid"].Visible = false;

            gvbomlist.Columns[0].Width = 350;
            gvbomlist.Columns[1].Width = 250;

            //gvbomlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            //gvbomlist.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            //gvbomlist.AllowUserToOrderColumns = true;


            dtfabcnt = bal.IU_bomlist("bindbomlist_monitor_fabric", Convert.ToInt32(_BOOKNO));
            dtgrvfabcnt = bal.IU_bomlist("bindbomlist_monitor_fabric1", Convert.ToInt32(_BOOKNO));

            dtSEWINGcnt = bal.IU_bomlist("bindbomlist_monitor_sewing", Convert.ToInt32(_BOOKNO));
            dtGRVSEWINGcnt = bal.IU_bomlist("bindbomlist_monitor_sewing1", Convert.ToInt32(_BOOKNO));

            dtPACKcnt = bal.IU_bomlist("bindbomlist_monitor_PACKING", Convert.ToInt32(_BOOKNO));
            dtGRVPACKcnt = bal.IU_bomlist("bindbomlist_monitor_PACKING1", Convert.ToInt32(_BOOKNO));

            if (dtSEWINGcnt.Rows.Count > 0)
            {
                lblsewingtotal.Text = dtSEWINGcnt.Rows[0][0].ToString();
            }
            else
            {
                lblsewingtotal.Text = "0";
            }
            if (dtfabcnt.Rows.Count > 0)
            {
                lblfabcnt.Text = dtfabcnt.Rows[0][0].ToString();
            }
            else
            {
                lblfabcnt.Text = "0";
            }
            if (dtgrvfabcnt.Rows.Count > 0)
            {
                lblgrvfbcnt.Text = dtgrvfabcnt.Rows[0][0].ToString();
            }
            else
            {
                lblgrvfbcnt.Text = "0";
            }
            if (dtGRVSEWINGcnt.Rows.Count > 0)
            {
                lblgrvsewcnt.Text = dtGRVSEWINGcnt.Rows[0][0].ToString();
            }
            else
            {
                lblgrvsewcnt.Text = "0";
            }

            if (dtPACKcnt.Rows.Count > 0)
            {
                lblpckcnt.Text = dtPACKcnt.Rows[0][0].ToString();
            }
            else
            {
                lblpckcnt.Text = dtPACKcnt.Rows[0][0].ToString();
            }
            if (dtGRVPACKcnt.Rows.Count > 0)
            {
                lblgrvpckcnt.Text = dtGRVPACKcnt.Rows[0][0].ToString();
            }
            else
            {
                lblgrvpckcnt.Text = "0";
            }

            Common.gridcolor1(gvbomlist);

            foreach (DataGridViewRow row in gvbomlist.Rows)
            {
                row.Height = 30;
            }

            bom_orderlist();

            gvnodebomorder.Nodes.Clear();
            DataTable dtsw = new DataTable();
            dtsw = bal.GETPACKINGLISTbyhitid("allitemlistbybooking", Convert.ToInt32(txtsearchbooking.Text.Trim()));

            for (int j = 0; j < dtsw.Rows.Count; j++)
            {
                gvnodebomorder.Nodes.Add(dtsw.Rows[j]["ITEMNAME"].ToString());
            }
            gvnodebomorder.Nodes.Add("ALL");

            foreach (DataGridViewRow row in gvbomlist.Rows)
            {
                row.Height = 30;
            }
        }
        public void bom_orderlist()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dtjob = new DataTable();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();

            dt1 = null;
            dt = null;
            dt1 = bal.IU_bomlist("JOBWORKLISTBYBOOKNO", Convert.ToInt32(txtsearchbooking.Text));
            dt = bal.IU_bomlist("bindbomorderlist", Convert.ToInt32(txtsearchbooking.Text));

            if (dt1.Rows.Count > 0)
            {
                GVJOBID.DataSource = dt1;
                Common.gridcolor1(GVJOBID);
            }

            if (dt.Rows.Count > 0)
            {
                gvbomorderlist.DataSource = dt;
                Common.gridcolor1(gvbomorderlist);

                gvbomlist.Columns[0].Width = 350;
                gvbomlist.Columns[1].Width = 200;

                foreach (DataGridViewRow row in gvbomorderlist.Rows)
                {
                    row.Height = 50;

                }
                foreach (DataGridViewRow row in GVJOBID.Rows)
                {
                    row.Height = 35;

                }
            }
        }
        private void btnsearch_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable totalpartyqty = new DataTable();
            totalpartyqty = null;

            if (checkBox1.Checked == true)
            {
                //getbookingdescbydelever

                dt = bal.IU_bomlist3("SUMMARYgetbomindexlistbydeleverywise", Convert.ToDateTime(dtpfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dtpto.Text).ToString("dd/MMMM/yyyy"));

                BOMINDEX_color = bal.IU_bomlist3("colorwisepoqty", Convert.ToDateTime(dtpfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dtpto.Text).ToString("dd/MMMM/yyyy"));

                BOMINDEX_brand = bal.IU_bomlist3("brandwisepoqty", Convert.ToDateTime(dtpfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dtpto.Text).ToString("dd/MMMM/yyyy"));
                
                totalpartyqty = bal.IU_bomlist3("totalqtydatewisepartywise", Convert.ToDateTime(dtpfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dtpto.Text).ToString("dd/MMMM/yyyy"));
                btnbomindex.Text = "&LIST OF PARTY ORDER" + "(" + totalpartyqty.Rows[0][0].ToString() + ")";

            }
            if (chkmerch.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {
                    DataView dv11111 = new DataView();
                    dv11111 = dt.DefaultView;
                    dv11111.RowFilter = "regid= '" + Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()) + "'";
                    dt = dv11111.ToTable();


                    DataView dv1111111111 = new DataView();
                    dv1111111111 = BOMINDEX_brand.DefaultView;
                    dv1111111111.RowFilter = "regid= '" + Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()) + "'";
                    BOMINDEX_brand = dv1111111111.ToTable();

                    DataView dv11111111111 = new DataView();
                    dv11111111111 = BOMINDEX_color.DefaultView;
                    dv11111111111.RowFilter = "regid= '" + Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()) + "'";
                    BOMINDEX_color = dv11111111111.ToTable();


                    txtsearchbooking.DataSource = dt;
                    txtsearchbooking.DisplayMember = "bookno";
                    txtsearchbooking.ValueMember = "bookno";
                }

            }
            if (chkseason.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {
                    DataView dv11111 = new DataView();
                    dv11111 = dt.DefaultView;
                    dv11111.RowFilter = "season= '" + (cmbseason.Text.ToString()) + "'";
                    dt = dv11111.ToTable();


                    txtsearchbooking.DataSource = dt;
                    txtsearchbooking.DisplayMember = "bookno";
                    txtsearchbooking.ValueMember = "bookno";

                }
            }
            if (checkBox2.Checked == true)
            {
                if (dt.Rows.Count > 0)
                {
                    DataView dv11111 = new DataView();
                    dv11111 = dt.DefaultView;
                    dv11111.RowFilter = "brandname= '" + (cmbbrandname.Text.ToString()) + "'";
                    dt = dv11111.ToTable();
                    txtsearchbooking.DataSource = dt;
                    txtsearchbooking.DisplayMember = "bookno";
                    txtsearchbooking.ValueMember = "bookno";

                }
            }
            else
            {
                if (dt.Rows.Count > 0)
                {
                    txtsearchbooking.DataSource = dt;
                    txtsearchbooking.DisplayMember = "bookno";
                    txtsearchbooking.ValueMember = "bookno";
                }
            }
            BOMINDEX = dt;



            if (txtsearchbooking.Text != "")
            {
                BIND_BOMLIST(Convert.ToInt32(txtsearchbooking.Text));
            }
        }

        private void gvbomlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvbomorderlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void gvbomlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

            gv.RowsDefaultCellStyle.SelectionBackColor = Color.Pink;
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

        private void BOMMONITORING_Load(object sender, EventArgs e)
        {
            Control_disable();
            bind_merchname();
            Bind_brandname();
            Bind_season();
            txtsearchbooking.Text = _bookitemid.ToString();
            if (txtsearchbooking.Text != "") { btnsearch.PerformClick(); }

        }
        public void bind_merchname()
        {
            BAL_booking bal2 = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal2.IU_bomlist1("getmarchant");
            if (dt.Rows.Count > 0)
            {
                ddlcmbmerch.DataSource = dt;
                ddlcmbmerch.DisplayMember = "username";
                ddlcmbmerch.ValueMember = "regid";
            }
        }
        private void Control_disable()
        {
            ddlcmbmerch.Enabled = false;
            cmbbrandname.Enabled = false;
            cmbseason.Enabled = false;
            dtpfrom.Enabled = false;
            dtpto.Enabled = false;

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void chkmerch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmerch.Checked == true)
            {
                ddlcmbmerch.Enabled = true; ddlcmbmerch.Focus();
            }
            else if (chkmerch.Checked == false)
            {
                ddlcmbmerch.Enabled = false;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                cmbbrandname.Enabled = true; cmbbrandname.Focus();
            }
            else if (checkBox2.Checked == false)
            {
                cmbbrandname.Enabled = false;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                dtpfrom.Enabled = true; dtpfrom.Focus();
                dtpto.Enabled = true;
                //btnlistofpartyorder.Visible = true;
            }
            else if (checkBox1.Checked == false)
            {
                dtpfrom.Enabled = false;
                dtpto.Enabled = false;
                //btnlistofpartyorder.Visible = false;
            }
        }

        private void CHKto_CheckedChanged(object sender, EventArgs e)
        {

        }

        public void Bind_brandname()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("bindbrandname_bookinglist");
            if (dt.Rows.Count > 0)
            {

                dtbrand = dt;
                cmbbrandname.DataSource = dt;
                cmbbrandname.DisplayMember = "brandname";
                cmbbrandname.ValueMember = "brandname";
            }

        }
        public void Bind_season()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("bindseason_bookinglist");
            if (dt.Rows.Count > 0)
            {
                dtseason = dt;
                cmbseason.DataSource = dt;
                cmbseason.DisplayMember = "season";
                cmbseason.ValueMember = "season";
            }

        }
        private void ddlcmbmerch_SelectedValueChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt1 = new DataTable();
            dt1 = null;
            DataTable dt2 = new DataTable();
            dt2 = null;
            if (chkmerch.Checked == true)
            {
                BAL_booking bal = new BAL_booking();
                dt = bal.IU_bomlist("getbookingdescbymerch", Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()));
                if (ddlcmbmerch.SelectedValue.ToString() != "System.Data.DataRowView")
                {
                    if (dt.Rows.Count > 0)
                    {


                        DataView dv111 = new DataView();
                        dv111 = dtseason.DefaultView;
                        dv111.RowFilter = "regid= '" + Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()) + "'";
                        dt1 = dv111.ToTable();

                        cmbseason.DataSource = dt1;
                        cmbseason.DisplayMember = "season";
                        cmbseason.ValueMember = "season";


                        DataView dv1111 = new DataView();
                        dv1111 = dtbrand.DefaultView;
                        dv1111.RowFilter = "regid= '" + Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()) + "'";
                        dt2 = dv1111.ToTable();

                        cmbbrandname.DataSource = dt2;
                        cmbbrandname.DisplayMember = "brandname";
                        cmbbrandname.ValueMember = "brandname";


                        DataView dv11111 = new DataView();
                        dv11111 = dt.DefaultView;
                        dv11111.RowFilter = "regid= '" + Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()) + "'";
                        dt = dv11111.ToTable();

                        txtsearchbooking.DataSource = dt;
                        txtsearchbooking.DisplayMember = "bookno";
                        txtsearchbooking.ValueMember = "bookno";

                    }
                }
            }
        }

        private void cmbseason_SelectedValueChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt1 = new DataTable();
            dt1 = null;
            DataTable dt2 = new DataTable();
            dt2 = null;
            BAL_booking bal = new BAL_booking();
            //dt = bal.IU_bomlist("getbookingdescbymerch", (cmbseason.Text.ToString()));
            if (chkseason.Checked == true)
            {
                dt = bal.IU_bomlist2("getbookingdescbyseason", (cmbseason.Text.ToString()));


                DataView dv1111 = new DataView();
                dv1111 = dtbrand.DefaultView;
                dv1111.RowFilter = "brandname= '" + (cmbbrandname.Text.ToString()) + "'";
                dt2 = dv1111.ToTable();

                cmbbrandname.DataSource = dt2;
                cmbbrandname.DisplayMember = "brandname";
                cmbbrandname.ValueMember = "brandname";



                DataView dv11111 = new DataView();
                dv11111 = dt.DefaultView;
                dv11111.RowFilter = "regid= '" + Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()) + "'";
                dt = dv11111.ToTable();

                txtsearchbooking.DataSource = dt;
                txtsearchbooking.DisplayMember = "bookno";
                txtsearchbooking.ValueMember = "bookno";


            }
            BOMINDEX = dt;
        }

        private void cmbbrandname_SelectedValueChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            if (checkBox2.Checked == true)
            {
                //dt = bal.IU_bomlist("getbookingdescbymerch", (cmbseason.Text.ToString()));
                if (cmbseason.SelectedValue.ToString() != "System.Data.DataRowView" && cmbseason.Text != null)
                {

                    dt = bal.IU_bomlist2("getbookingdescbybrandname", (cmbbrandname.Text.ToString()));


                    DataView dv11111 = new DataView();
                    dv11111 = dt.DefaultView;
                    dv11111.RowFilter = "regid= '" + Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()) + "'";
                    dt = dv11111.ToTable();

                    txtsearchbooking.DataSource = dt;
                    txtsearchbooking.DisplayMember = "bookno";
                    txtsearchbooking.ValueMember = "bookno";


                }
            }
            BOMINDEX = dt;
        }

        private void txtsearchbooking_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void btnbookinglist_Click(object sender, EventArgs e)
        {
            sample.bookingviewlist t = new garment_erp2.sample.bookingviewlist();
            t.booking = Convert.ToInt32(txtsearchbooking.Text);
            t.Show();

        }

        private void btnhitwiseqty_Click(object sender, EventArgs e)
        {
            ADMIN.hitwiseqtylist t = new hitwiseqtylist();

            t._bookno = Convert.ToInt32(txtsearchbooking.Text);
            t.Show();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void GVJOBID_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvbomorderlist_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvbomorderlist_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            DataGridViewRow tblrow = gvbomorderlist.Rows[e.RowIndex];
            if (tblrow.Cells["status"].Value.ToString() == "IN HOUSE")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }
            if (tblrow.Cells["status"].Value.ToString() == "Trims Delever Date")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }

            if (tblrow.Cells["status"].Value.ToString() == "TO BE CONFORMED")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Yellow;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }
            if (tblrow.Cells["status"].Value.ToString() == "ORDER PLACE")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Red;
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

            gvbomorderlist.Rows[e.RowIndex].Cells[16].Style.ForeColor = Color.Blue;
            gvbomorderlist.Rows[e.RowIndex].Cells[16].Style.BackColor = Color.BurlyWood;
        }

        private void GVJOBID_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            //DataGridViewRow tblrow = GVJOBID.Rows[e.RowIndex];
            //if (tblrow.Cells["status"].Value.ToString() == "IN HOUSE")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.Green;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;

            //}
            //if (tblrow.Cells["status"].Value.ToString() == "RESERVE")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.Aqua;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;

            //}
            //else if (tblrow.Cells["status"].Value.ToString() == "APPROVED")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.Yellow;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;

            //}
            //else if (tblrow.Cells["status"].Value.ToString() == "UNAPPROVED")
            //{

            //    tblrow.DefaultCellStyle.BackColor = Color.Red;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;

            //}
            //else if (tblrow.Cells["status"].Value.ToString() == "STOCK")
            //{

            //    tblrow.DefaultCellStyle.BackColor = Color.Aquamarine;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;
            //}

        }

        private void gvbomlist_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvbomlist.Rows[e.RowIndex];
            if (tblrow.Cells["STATUS"].Value.ToString() != "null")
            {
                if (tblrow.Cells["STATUS"].Value.ToString() == "PENDING")
                {
                    tblrow.DefaultCellStyle.BackColor = Color.White;
                    tblrow.DefaultCellStyle.ForeColor = Color.Black;

                    this.gvbomlist.BorderStyle = BorderStyle.FixedSingle;
                    this.gvbomlist.CellBorderStyle =
                        DataGridViewCellBorderStyle.Single;
                    this.gvbomlist.RowHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;
                    this.gvbomlist.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;



                }
                if (tblrow.Cells["status"].Value.ToString() == "TO BE CONFORMED")
                {
                    tblrow.DefaultCellStyle.BackColor = Color.Yellow;
                    tblrow.DefaultCellStyle.ForeColor = Color.Black;

                }
                if (tblrow.Cells["status"].Value.ToString() == "IN HOUSE")
                {
                    tblrow.DefaultCellStyle.BackColor = Color.Green;
                    tblrow.DefaultCellStyle.ForeColor = Color.Black;

                }
                if (tblrow.Cells["status"].Value.ToString() == "RESERVE")
                {
                    tblrow.DefaultCellStyle.BackColor = Color.Cyan;
                    tblrow.DefaultCellStyle.ForeColor = Color.Black;

                }
                else if (tblrow.Cells["status"].Value.ToString() == "APPROVED")
                {
                    tblrow.DefaultCellStyle.BackColor = Color.Yellow;
                    tblrow.DefaultCellStyle.ForeColor = Color.Black;

                }
                else if (tblrow.Cells["status"].Value.ToString() == "ORDER PLACE")
                {
                    tblrow.DefaultCellStyle.BackColor = Color.Red;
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
        }

        private void btnlistofpartyorder_Click(object sender, EventArgs e)
        {
            ADMIN.listofpartyorder t = new listofpartyorder();


            t._from = Convert.ToDateTime(dtpfrom.Text).ToString("dd/MMMM/yyyy");
            t._to = Convert.ToDateTime(dtpto.Text).ToString("dd/MMMM/yyyy");
            t.Show();

        }

        private void btnhistryofbooking_Click(object sender, EventArgs e)
        {
            ADMIN.addstylecmvalue A = new addstylecmvalue();
            A._mode = "UPDATE";
            A.Show();
        }

        private void ddlcmbmerch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = new DataTable();
                dt = null;
                DataTable dt1 = new DataTable();
                dt1 = null;
                DataTable dt2 = new DataTable();
                dt2 = null;
                if (chkmerch.Checked == true)
                {
                    BAL_booking bal = new BAL_booking();
                    dt = bal.IU_bomlist("getbookingdescbymerch", Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()));
                    if (ddlcmbmerch.SelectedValue.ToString() != "System.Data.DataRowView")
                    {
                        if (dt.Rows.Count > 0)
                        {


                            DataView dv111 = new DataView();
                            dv111 = dtseason.DefaultView;
                            dv111.RowFilter = "regid= '" + Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()) + "'";
                            dt1 = dv111.ToTable();

                            cmbseason.DataSource = dt1;
                            cmbseason.DisplayMember = "season";
                            cmbseason.ValueMember = "season";


                            DataView dv1111 = new DataView();
                            dv1111 = dtbrand.DefaultView;
                            dv1111.RowFilter = "regid= '" + Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()) + "'";
                            dt2 = dv1111.ToTable();

                            cmbbrandname.DataSource = dt2;
                            cmbbrandname.DisplayMember = "brandname";
                            cmbbrandname.ValueMember = "brandname";


                            DataView dv11111 = new DataView();
                            dv11111 = dt.DefaultView;
                            dv11111.RowFilter = "regid= '" + Convert.ToInt32(ddlcmbmerch.SelectedValue.ToString()) + "'";
                            dt = dv11111.ToTable();

                            txtsearchbooking.DataSource = dt;
                            txtsearchbooking.DisplayMember = "bookno";
                            txtsearchbooking.ValueMember = "bookno";

                        }
                    }
                }
            }
        }

        private void btnbomindex_Click(object sender, EventArgs e)
        {
            btnbomindex.BackColor = System.Drawing.Color.Red;
            btnbomindex.ForeColor = System.Drawing.Color.White;

            //merchandiserwise,seasonwise,brandwise,deleverywisem,
            BAL_booking bal = new BAL_booking();

            DataTable dt = new DataTable();
            dt = null;
            DataTable dt1 = new DataTable();
            dt1 = null;
            DataTable dt2 = new DataTable();
            dt2 = null;
           
            sample.bomindexlist b = new garment_erp2.sample.bomindexlist();
            b.dt = BOMINDEX;
            b.dtbrand = BOMINDEX_brand;
            b.dtcolor = BOMINDEX_color;
            b.Show();

        }

        private void btnbomprint_Click(object sender, EventArgs e)
        {
            //BOM-PRINT OPTION 

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_bomlist("bindbomlist_monitor", Convert.ToInt32(txtsearchbooking.Text));
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report("BOMPRINT", "", dt, "L");
                    r.Show();
                }
            }
        }

        private void btnbomorderprint_Click(object sender, EventArgs e)
        {
            //BOM-ORDER PRINT OPTION 


        }
        private void searchsewingtrims_tree()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dtsewing = new DataTable();
            dtsewing = null;
            if (gvnodebomorder.SelectedNode.Text.Trim().ToUpper() == "ALL")
            {
                BIND_BOMLIST(Convert.ToInt32(txtsearchbooking.Text));
            }
            else
            {
                dtsewing = bal.IU_bomlist("bindbomorderlist", Convert.ToInt32(txtsearchbooking.Text));
                DataView dv11 = new DataView();
                dv11 = dtsewing.DefaultView;
                dv11.RowFilter = "ITEMNAME= '" + gvnodebomorder.SelectedNode.Text + "'";
                dtsewing = dv11.ToTable();
                gvbomorderlist.DataSource = dtsewing;
                Common.gridcolor1(gvbomorderlist);

                foreach (DataGridViewRow row in gvbomorderlist.Rows)
                {
                    row.Height = 30;
                }

            }
        }
        private void sewingtreewise_AfterSelect(object sender, TreeViewEventArgs e)
        {
            searchsewingtrims_tree();
        }
    }
}
