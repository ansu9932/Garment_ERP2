using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace garment_erp2.sample
{
    public partial class samplelinglist : Form
    {
        public Int32 _ID = 0;
        public int[] OrderIdList;
        public samplelinglist()
        {
            InitializeComponent();
        }
        public void bind_summary_sampletype()
        {
            GVSUMMARY_SAMPLETYPE.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("SAMPLETYPE_SUMMARYREPORT");
            GVSUMMARY_SAMPLETYPE.DataSource = dt;
            Common.gridcolor2(GVSUMMARY_SAMPLETYPE);

            //GVSUMMARY_SAMPLETYPE
        }
        public void BUYERWISE_SUMMARYREPORT()
        {
            GVSUMMARY_BUYERWISE.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("BUYERWISE_SUMMARYREPORT");
            GVSUMMARY_BUYERWISE.DataSource = dt;
            Common.gridcolor2(GVSUMMARY_BUYERWISE);

            //GVSUMMARY_SAMPLETYPE
        }
        private void samplelinglist_Load(object sender, EventArgs e)
        {
            txtsearchplannnedsampleid.Enabled = false;
            ddlfactoryname.Enabled = false;
            ddlbrandname.Enabled = false;
            DDLMERCH.Enabled = false;
            ddlplanneddate.Enabled = false;
            bind_brandname();
            bind_merchandiser();
            bind_sampletype();
            bind_planneddate();
            binddata();
            bind_status();
            bind_summary_sampletype();
            BUYERWISE_SUMMARYREPORT();

        }
        public void bind_brandname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("viewplanninglist_brandname");
            ddlbrandname.DataSource = dt;
            ddlbrandname.DisplayMember = "buyername";
            ddlbrandname.ValueMember = "buyername";
        }
        public void bind_merchandiser()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("viewplanninglist_merchname");
            DDLMERCH.DataSource = dt;
            DDLMERCH.DisplayMember = "username";
            DDLMERCH.ValueMember = "username";

        }
        public void bind_status()
        {
            chkstatuslist.Items.Clear();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("viewplanninglist_status");
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                chkstatuslist.Items.Add(dt.Rows[j][0].ToString());
            }


        }
        public void bind_planneddate()
        {
            chkstatuslist.Items.Clear();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("viewplanninglist_PLANDATE");
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                ddlplanneddate.Items.Add(dt.Rows[j][0].ToString());
            }

        }
        public void bind_sampletype()
        {
            chksampletype.Items.Clear();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("viewplanninglist_sampletype");
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                chksampletype.Items.Add(dt.Rows[j][0].ToString());
            }
        }
        public void binddata()
        {
            gvviewsmplelist.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dtsummaryfactorywise = new DataTable();

            dtsummaryfactorywise = null;
            dt = bal.viewplanninglistbyfactorysummary("viewplanninglistbyfactorysummary");
            gvsummaryfactorywise.DataSource = dt;
            Common.gridcolor2(gvsummaryfactorywise);


            dt = null;
            dt = bal.IU_bomlist("viewplanninglist", _ID);
            gvviewsmplelist.DataSource = dt;

            Common.gridcolor2(gvviewsmplelist);
            lblplannedsmaple.Text = "TOTAL SAMPLE : " + dt.Rows.Count;

            gvplannedsamplesummary.DataSource = null;
            DataTable dtsummary = new DataTable();
            dtsummary = null;
            dtsummary = bal.IU_bomlist1("SUMMARYOFSAMPLEPLANNEDCHART");
            gvplannedsamplesummary.DataSource = dtsummary;
            datagridcolor(gvplannedsamplesummary);

            for (int k = 0; k < gvplannedsamplesummary.Columns.Count; k++)
            {
                gvplannedsamplesummary.Columns[k].Width = 70;
            }
            Common.gridcolor1(gvplannedsamplesummary);

        }
        public void 
            datagridcolor(DataGridView gv)
        {
            gv.EnableHeadersVisualStyles = false;

            gv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            gv.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gv.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gv.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;
            gv.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;

            gv.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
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
        private void gvviewsmplelist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvviewsmplelist_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            DataGridViewRow tblrow = gvviewsmplelist.Rows[e.RowIndex];


            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "HANDOVER")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvviewsmplelist.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvviewsmplelist.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvviewsmplelist.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Yellow;
                gvviewsmplelist.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Yellow;
                gvviewsmplelist.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Yellow;

                gvviewsmplelist.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Yellow;
                gvviewsmplelist.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Yellow;
                gvviewsmplelist.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Yellow;
            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING")
            {
                gvviewsmplelist.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;

            }

            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING/A")
            {
                gvviewsmplelist.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING/B")
            {

                gvviewsmplelist.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "SAMPLE MAKER")
            {

                //gvplannedsample[1, 2].Style.BackColor = Color.Navy;
                //gvplannedsample[2, 2].Style.BackColor = Color.NavajoWhite;
                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvviewsmplelist.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString() == "LINE")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvviewsmplelist.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "FINISHING")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvviewsmplelist.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

                gvviewsmplelist.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Green;


            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "WASHING")
            {


                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvviewsmplelist.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

                gvviewsmplelist.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Green;
                gvviewsmplelist.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "AUDIT")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvviewsmplelist.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvviewsmplelist.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvviewsmplelist.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Yellow;
                gvviewsmplelist.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Yellow;
                gvviewsmplelist.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Yellow;
                gvviewsmplelist.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Yellow;
                gvviewsmplelist.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Yellow;
                gvviewsmplelist.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Yellow;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            {

                gvviewsmplelist.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Red;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PATTERN")
            {

                gvviewsmplelist.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;

            }


            gvviewsmplelist.Rows[e.RowIndex].Cells[10].Style.ForeColor = Color.Blue;
            gvviewsmplelist.Rows[e.RowIndex].Cells[10].Style.BackColor = Color.BurlyWood;

        }

        private void gvviewsmplelist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            gvviewsmplelist.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("viewplanninglist");

            if (dt.Rows.Count > 0)
            {
                if (chkdate.Checked == true)
                {
                    dt = bal.IU_bomlist2("viewplanninglistBYPLANDATE", (ddlplanneddate.Text.ToString()));
                    
                }

                if (chkbrandname.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "buyername= '" + ddlbrandname.Text + "'";
                    dt = dv11.ToTable();
                }
                if (chkfcyname.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "FCYNAME= '" + ddlfactoryname.Text + "'";
                    dt = dv11.ToTable();
                }
                if (CHKMER.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "USERNAME= '" + DDLMERCH.Text + "'";
                    dt = dv11.ToTable();
                }
                //if (chklocation.Checked == true)
                //{
                //    DataView dv11 = new DataView();
                //    dv11 = dt.DefaultView;
                //    dv11.RowFilter = "locationtype= '" + ddllocation.Text + "'";
                //    dt = dv11.ToTable();
                //}

                
                DataTable newdt = new DataTable();
                DataTable newdt3 = new DataTable();
                List<string> lstype = new List<string>();
                List<string> lsstatus = new List<string>();

                foreach (var item in chkstatuslist.CheckedItems)
                {
                    lsstatus.Add(item.ToString());
                    //str = str + "," + item.ToString();
                }
                foreach (var item1 in chksampletype.CheckedItems)
                {

                    lstype.Add(item1.ToString());
                    //str = str + "," + item.ToString();
                }
                if (chksmpleid.Checked == true)
                {
                    DataView dvsmple = new DataView();
                    dvsmple = dt.DefaultView;
                    dvsmple.RowFilter = "sampleid= '" + txtsearchplannnedsampleid.Text + "'";
                    dt = dvsmple.ToTable();
                }

                if (lstype.Count() > 0)
                {
                    for (int x = 0; x < lstype.Count(); x++)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "sampletype= '" + lstype[x].ToString().ToUpper() + "'";
                        dt = dv11.ToTable();
                        newdt.Merge(dt);
                    }
                    dt = newdt;

                }
                if (lsstatus.Count() > 0)
                {
                    if (newdt.Rows.Count == 0)
                    { newdt = dt; }
                    for (int x = 0; x < lsstatus.Count(); x++)
                    {
                        DataView dv111 = new DataView();
                        dv111 = newdt.DefaultView;
                        dv111.RowFilter = "status= '" + lsstatus[x].ToString().ToUpper() + "'";
                        dt = dv111.ToTable();
                        newdt3.Merge(dt);
                    }
                    dt = newdt3;
                }
            }
            gvviewsmplelist.DataSource = dt;
            Common.gridcolor1(gvviewsmplelist);
            lblplannedsmaple.Text = "TOTAL SAMPLE  :  " + dt.Rows.Count.ToString();
        }
        public void factorywisesummarylist()
        {
            DataTable dtsummaryfactorywise = new DataTable();
            BAL_booking bal = new BAL_booking();
            dtsummaryfactorywise = null;
            dtsummaryfactorywise = bal.viewplanninglistbyfactorysummary("viewplanninglistbyfactorysummary");
            gvsummaryfactorywise.DataSource = dtsummaryfactorywise;
            Common.gridcolor2(gvsummaryfactorywise);


        }
        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                ddlplanneddate.Enabled = true; ddlplanneddate.Focus();
            }
            else if (chkdate.Checked == false)
            {
                ddlplanneddate.Enabled = false;
                binddata();
            }
        }

        private void chkbrandname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbrandname.Checked == true)
            {
                ddlbrandname.Enabled = true; ddlbrandname.Focus();
            }
            else if (chkbrandname.Checked == false)
            {
                ddlbrandname.Enabled = false; ddlbrandname.Text = "";
            }
        }

        private void CHKMER_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKMER.Checked == true)
            {

                DDLMERCH.Enabled = true; DDLMERCH.Focus();
            }
            else if (CHKMER.Checked == false)
            {
                DDLMERCH.Enabled = false; DDLMERCH.Text = "";
            }
        }

        private void ddlplanneddate_SelectedValueChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();

            if (ddlplanneddate.Text != "System.Data.DataRowView")
            {
                dt = bal.IU_bomlist2("viewplanninglistBYPLANDATE", (ddlplanneddate.Text.ToString()));
                gvviewsmplelist.DataSource = dt;
                Common.gridcolor1(gvviewsmplelist);
                lblplannedsmaple.Text = "TOTAL SAMPLE : " + dt.Rows.Count.ToString();

            }
        }

        private void gvviewsmplelist_KeyDown(object sender, KeyEventArgs e)
        {
            int i = 0;
            for (i = 0; i < gvviewsmplelist.SelectedRows.Count; )
            {
                i++;
            }
            int[] OrderIdList = new int[i];
            int j = 0;

            for (j = 0; j < gvviewsmplelist.SelectedRows.Count; )
            {
                OrderIdList[j] = Convert.ToInt32(gvviewsmplelist.SelectedRows[j].Cells["sampleid"].Value.ToString());
                j++;
            }

            if (e.Modifiers == System.Windows.Forms.Keys.Control)
            {
                switch (e.KeyCode)
                {

                    case System.Windows.Forms.Keys.H:
                        samplehistryupdated s = new samplehistryupdated();
                        s.OrderIdList = OrderIdList;
                        s.Show();
                        break;

                }
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            foreach (DataGridViewRow dr in gvviewsmplelist.SelectedRows)
            {
                //lblmessage.Visible = true;

                //_itemid = Convert.ToInt32(gvplannedsample.Rows[0].Cells["itemid"].Value);
                //_itemid = Convert.ToInt32(dr.Cells["itemid"].Value);

                //_itemid = Convert.ToInt32(dr.Cells["itemid"].Value);

                var getupdat = (from x in context.sampleplanningitemcharts
                                where x.sampleid == Convert.ToInt32(dr.Cells["sampleid"].Value)
                                select x).ToList();
                if (getupdat.Count() > 0)
                {
                    foreach (App_Code.sampleplanningitemchart smm in getupdat)
                    {
                        smm.productionplanfcyname = "EURO";
                        context.SubmitChanges();
                    }

                    var getsmpleid = (from x in context.sampleplanrequests
                                      where x.sampleid == getupdat[0].sampleid
                                      select x).ToList();
                    if (getsmpleid.Count() > 0)
                    {
                        foreach (App_Code.sampleplanrequest s in getsmpleid)
                        {
                            s.factoryname = "EURO";
                            context.SubmitChanges();
                        }
                    }
                }

            }
            MessageBox.Show("UPDATED EURO FACTORYNAME");
            binddata();
            btnsearch.PerformClick();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            foreach (DataGridViewRow dr in gvviewsmplelist.SelectedRows)
            {
                var getupdat = (from x in context.sampleplanningitemcharts
                                where x.sampleid == Convert.ToInt32(dr.Cells["sampleid"].Value)
                                select x).ToList();
                if (getupdat.Count() > 0)
                {
                    foreach (App_Code.sampleplanningitemchart smm in getupdat)
                    {
                        smm.productionplanfcyname = "UGF";
                        context.SubmitChanges();
                    }

                    var getsmpleid = (from x in context.sampleplanrequests
                                      where x.sampleid == getupdat[0].sampleid
                                      select x).ToList();
                    if (getsmpleid.Count() > 0)
                    {
                        foreach (App_Code.sampleplanrequest s in getsmpleid)
                        {
                            s.factoryname = "UGF";
                            context.SubmitChanges();
                        }
                    }
                }

            }
            MessageBox.Show("UPDATED EURO FACTORYNAME");
            binddata(); 
            btnsearch.PerformClick();
        }

        private void btnupdateplandate_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            foreach (DataGridViewRow dr in gvviewsmplelist.SelectedRows)
            {
                var getupdat = (from x in context.sampleplanningitemcharts
                                where x.sampleid == Convert.ToInt32(dr.Cells["sampleid"].Value)
                                select x).ToList();
                if (getupdat.Count() > 0)
                {
                    foreach (App_Code.sampleplanningitemchart smm in getupdat)
                    {
                        smm.plandate = Convert.ToDateTime(dtpeupdateplandate.Text.Trim()).ToString("dd/MMM/yyyy");
                        context.SubmitChanges();
                    }
                    var getsmpleid = (from x in context.sampleplanrequests
                                      where x.sampleid == getupdat[0].sampleid
                                      select x).ToList();
                    if (getsmpleid.Count() > 0)
                    {
                        foreach (App_Code.sampleplanrequest s in getsmpleid)
                        {
                            s.plandate = Convert.ToDateTime(dtpeupdateplandate.Text.Trim()).ToString("dd/MMM/yyyy");
                            context.SubmitChanges();
                        }
                    }
                }

            }
            MessageBox.Show("UPDATED SELECTED SAMPLE LIST PLANDATE");
            binddata();
            btnsearch.PerformClick();

        }

        private void txtsearchplannnedsampleid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvviewsmplelist.DataSource = null;
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.IU_bomlist1("viewplanninglist");

                if (dt.Rows.Count > 0)
                {
                    if (chksmpleid.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "sampleid= '" + txtsearchplannnedsampleid.Text + "'";
                        dt = dv11.ToTable();
                    }
                }
                gvviewsmplelist.DataSource = dt;
                Common.gridcolor1(gvviewsmplelist);

            }
        }

        private void chkfcyname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkfcyname.Checked == true)
            {
                ddlfactoryname.Enabled = true; ddlfactoryname.Focus();
            }
            else if (chkfcyname.Checked == false)
            {
                ddlfactoryname.Enabled = false;
            }
        }

        private void chksmpleid_CheckedChanged(object sender, EventArgs e)
        {
            if (chksmpleid.Checked == true)
            {
                txtsearchplannnedsampleid.Enabled = true;
                txtsearchplannnedsampleid.Text = "";

            }
            else if (chksmpleid.Checked == false)
            {
                txtsearchplannnedsampleid.Enabled = false;
                txtsearchplannnedsampleid.Text = "";
            }
        }

        private void btnexporttoexcell_Click(object sender, EventArgs e)
        {
            //getdateonoutlookexpress();
            //getexcell();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(gvviewsmplelist, sfd.FileName);
                MessageBox.Show("Data Exported");
            }

        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            gvviewsmplelist.Columns["BUYERNAME"].Visible = false;
            gvviewsmplelist.Columns["season"].Visible = false;
            gvviewsmplelist.Columns["TargetDate"].Visible = false;
            gvviewsmplelist.Columns["Exfactorydate"].Visible = false;
            gvviewsmplelist.Columns["STATUS"].Visible = false;
            

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvviewsmplelist.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvviewsmplelist.Rows.Count; i++)
            {
                string stLine = "";
                for (int j = 0; j < data.Rows[i].Cells.Count; j++)
                    stLine = stLine.ToString() + Convert.ToString(data.Rows[i].Cells[j].Value) + "\t";
                stOutput += stLine + "\r\n";
            }
            Encoding utf16 = Encoding.GetEncoding(1254);
            byte[] output = utf16.GetBytes(stOutput);
            FileStream fs = new FileStream(file, FileMode.Create);
            BinaryWriter bw = new BinaryWriter(fs);
            bw.Write(output, 0, output.Length);
            bw.Flush();
            bw.Close();
            fs.Close();
        }

        private void btnsummaryreport_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            string _LOCATIONTYPE = "";
            if (rbtline.Checked == true) { _LOCATIONTYPE = "LINE"; }
            else if (rbtsampleroom.Checked == true) { _LOCATIONTYPE = "SAMPLE ROOM"; }
            foreach (DataGridViewRow dr in gvviewsmplelist.SelectedRows)
            {
                var getupdat = (from x in context.sampleplanrequests
                                where x.sampleid == Convert.ToInt32(dr.Cells["sampleid"].Value)
                                select x).ToList();
                if (getupdat.Count() > 0)
                {
                    foreach (App_Code.sampleplanrequest smm in getupdat)
                    {
                        smm.locationtype = _LOCATIONTYPE.ToUpper();
                        context.SubmitChanges();
                    }
                }
            }
            MessageBox.Show("SELECTED ROW UPDATED");
            binddata();
            btnsearch.PerformClick();

        }

        private void gvsummaryfactorywise_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            foreach (DataGridViewRow dr in gvviewsmplelist.SelectedRows)
            {
                var getupdat = (from x in context.sampleplanrequests
                                where x.sampleid == Convert.ToInt32(dr.Cells["sampleid"].Value)
                                select x).ToList();
                if (getupdat.Count() > 0)
                {
                    foreach (App_Code.sampleplanrequest smm in getupdat)
                    {
                        smm.samplereason = dr.Cells["SMPL STOP REASON"].Value.ToString();
                        context.SubmitChanges();
                    }
                }
            }
            MessageBox.Show("SELECTED ROW UPDATED");
            binddata();
            btnsearch.PerformClick();

        }
    }
}
