using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace garment_erp2.PACKING_DEPT
{
    public partial class PACKINGSUMMARY : Form
    {
        List<string> ls = new List<string>();
        DataTable dtmerge_exportexcell = new DataTable();
        public string _pono = string.Empty;
        public string _color = string.Empty;

        public PACKINGSUMMARY()
        {
            InitializeComponent();
        }

        private void PACKINGSUMMARY_Load(object sender, EventArgs e)
        {
            //TableFormate();
            //RelationshipQty();
            pnlrelationlist.Visible = true; ls.Clear();
            DataTable dtrel = new DataTable();
            BAL_booking bal = new BAL_booking();
            dtrel = bal.GetRelationshipqty("Getallrelationship");

            gvrelationlist.DataSource = dtrel;
            gvrelationlist.Columns[1].Visible = false;
            txtpo_marker.Text = _pono.Trim();

            DataTable dtcolor = new DataTable(); dtcolor = null;
            dtcolor = bal.packinglistsummaryreport("getcolorbypono", txtpo_marker.Text.Trim());
            gvcolor.DataSource = dtcolor;

            Common.gridcolor2(gvrelationlist);
            if (txtpo_marker.Text != "") { RelationshipQty(); }
            this.WindowState = FormWindowState.Maximized;
            deletebypolist();
        }

        private void deletebypolist()
        {
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            balm.deletedroppolistbyuserid("deletedroppolistbyuserid", Common.UserID);
        }
        public void RelationshipQty()
        {
            gvrelationshp.Columns.Clear();
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = bal.packinglistsummaryreport("polistbrifdetailsBYsize", txtpo_marker.Text.Trim());
            if (dtwaist.Rows.Count > 0)
            {

                dc1 = new DataColumn("SIZE", typeof(string));
                dc32 = new DataColumn("TYPE", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dc32);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["size"].ToString().ToUpper(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);


                gvrelationshp.DataSource = dt;

                dtinseamwiseqty = bal.packinglistsummaryreport("polistbrifdetails_allcolor", txtpo_marker.Text.Trim());

                DataTable dtrel = new DataTable();
                dtrel = bal.GetRelationshipqty("Getallrelationship");

                ls.Clear();
                foreach (DataGridViewRow dr in gvrelationlist.Rows)
                {
                    if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {

                            ls.Add(dr.Cells[2].Value.ToString().ToUpper());

                        }
                    }
                }

                int m1 = 1;
                for (int i = 0; i < ls.Count(); i++)
                {
                    Int32 _sum = 0;
                    DataRow dr_POQTY = dt.NewRow();
                    dr_POQTY[0] = "";

                    for (m1 = 1; m1 <= (dtinseamwiseqty.Rows.Count); m1++)
                    {


                        if (dtinseamwiseqty.Rows.Count > 0)
                        {


                            dr_POQTY[1] = ls[i].ToString().ToUpper();


                            int mx = 0;
                            mx = gvrelationshp.Columns[dtinseamwiseqty.Rows[m1 - 1]["size"].ToString().Trim()].Index;
                            //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                            dr_POQTY[mx] = dtinseamwiseqty.Rows[m1 - 1][ls[i].ToString().ToUpper()].ToString();
                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                            //dr[mx + 1] = _totalinseamwiseqty;
                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1][ls[i].ToString().ToUpper()].ToString());
                        }
                        //dr[m1 + 1] = _sum;

                    }


                    //dr[k + 1] = "TOTAL";
                    dr_POQTY["TOTAL"] = _sum;
                    dt.Rows.Add(dr_POQTY);

                }
                gvrelationshp.DataSource = dt;

                for (int ks = 0; ks < gvrelationshp.Columns.Count - 1; ks++)
                {
                    gvrelationshp.Columns[ks].Width = 50;
                }
                gvrelationshp.Columns["TYPE"].Width = 90;
                foreach (DataGridViewRow dr1111111 in gvrelationshp.Rows)
                {
                    dr1111111.Height = 40;
                }

                Common.gridcolor2(gvrelationshp);

            }
            dtmerge_exportexcell = dt;
        }

        public void RelationshipQty_COLORWISE()
        {
            gvrelationshp.Columns.Clear();
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = bal.packinglistsummaryreport("polistbrifdetailsBYsize", txtpo_marker.Text.Trim());
            if (dtwaist.Rows.Count > 0)
            {

                dc1 = new DataColumn("SIZE", typeof(string));
                dc32 = new DataColumn("TYPE", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dc32);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["size"].ToString().ToUpper(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);


                gvrelationshp.DataSource = dt;

                dtinseamwiseqty = bal.polistbrifdetails_COLORWISE("polistbrifdetails_COLORWISE", txtpo_marker.Text.Trim(), LBLCOLOR.Text.Trim());

                DataTable dtrel = new DataTable();
                dtrel = bal.GetRelationshipqty("Getallrelationship");

                ls.Clear();
                foreach (DataGridViewRow dr in gvrelationlist.Rows)
                {
                    if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {

                            ls.Add(dr.Cells[2].Value.ToString().ToUpper());

                        }
                    }
                }

                int m1 = 1;
                for (int i = 0; i < ls.Count(); i++)
                {
                    Int32 _sum = 0;
                    DataRow dr_POQTY = dt.NewRow();
                    dr_POQTY[0] = "";

                    for (m1 = 1; m1 <= (dtinseamwiseqty.Rows.Count); m1++)
                    {


                        if (dtinseamwiseqty.Rows.Count > 0)
                        {


                            dr_POQTY[1] = ls[i].ToString().ToUpper();


                            int mx = 0;
                            mx = gvrelationshp.Columns[dtinseamwiseqty.Rows[m1 - 1]["size"].ToString().Trim()].Index;
                            //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                            dr_POQTY[mx] = dtinseamwiseqty.Rows[m1 - 1][ls[i].ToString().ToUpper()].ToString();
                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                            //dr[mx + 1] = _totalinseamwiseqty;
                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1][ls[i].ToString().ToUpper()].ToString());
                        }
                        //dr[m1 + 1] = _sum;

                    }


                    //dr[k + 1] = "TOTAL";
                    dr_POQTY["TOTAL"] = _sum;
                    dt.Rows.Add(dr_POQTY);

                }
                gvrelationshp.DataSource = dt;

                for (int ks = 0; ks < gvrelationshp.Columns.Count - 1; ks++)
                {
                    gvrelationshp.Columns[ks].Width = 50;
                }
                gvrelationshp.Columns["TYPE"].Width = 90;
                foreach (DataGridViewRow dr1111111 in gvrelationshp.Rows)
                {
                    dr1111111.Height = 40;
                }

                Common.gridcolor2(gvrelationshp);

            }
            dtmerge_exportexcell = dt;
        }
        public void TableFormate()
        {
            //DataColumn dc1 = new DataColumn();
            //DataColumn dc2 = new DataColumn();
            //DataColumn dc3 = new DataColumn();
            //DataColumn dc31 = new DataColumn();
            //DataColumn dc32 = new DataColumn();
            //DataColumn dc321 = new DataColumn();

            //DataTable dt = new DataTable();
            //dt = new DataTable();
            //BAL_booking bal = new BAL_booking();
            //DataTable dtwaist = new DataTable();
            //DataTable dtinseam = new DataTable();
            //DataTable dtinseamwiseqty = new DataTable();

            //dtwaist = bal.packinglistsummaryreport("polistbrifdetailsBYWAIST", "9343");
            //if (dtwaist.Rows.Count > 0)
            //{

            //    dc1 = new DataColumn("SIZE", typeof(string));
            //    dc32 = new DataColumn("TYPE", typeof(string));

            //    dt.Columns.Add(dc1);
            //    dt.Columns.Add(dc32);

            //    for (int m = 0; m < dtwaist.Rows.Count; m++)
            //    {
            //        dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString().ToUpper(), typeof(string));

            //        dt.Columns.Add(dc2);
            //    }
            //    dc31 = new DataColumn("TOTAL", typeof(string));

            //    dt.Columns.Add(dc31);


            //    dataGridView1.DataSource = dt;

            //    dtinseamwiseqty = bal.packinglistsummaryreport("polistbrifdetails", "9343");


            //    Int32 _sum = 0;
            //    DataRow dr_POQTY = dt.NewRow();
            //    dr_POQTY[0] = "";
            //    if (dtinseamwiseqty.Rows.Count > 0)
            //    {
            //        int m1 = 1;
            //        dr_POQTY[1] = "PO QTY";

            //        for (m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
            //        {
            //            int mx = 0;
            //            mx = dataGridView1.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
            //            //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
            //            dr_POQTY[mx] = dtinseamwiseqty.Rows[m1 - 1]["PO_QTY"].ToString();
            //            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
            //            //dr[mx + 1] = _totalinseamwiseqty;
            //            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["PO_QTY"].ToString());
            //        }
            //        //dr[m1 + 1] = _sum;

            //    }


            //    //dr[k + 1] = "TOTAL";
            //    dr_POQTY["TOTAL"] = _sum;
            //    dt.Rows.Add(dr_POQTY);

            //    dataGridView1.DataSource = dt;
            //    _sum = 0;


            //    DataRow dr = dt.NewRow();
            //    dr[0] = "";
            //    if (dtinseamwiseqty.Rows.Count > 0)
            //    {
            //        int m1 = 1;
            //        dr[1] = "CUT QTY";

            //        for (m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
            //        {
            //            int mx = 0;
            //            mx = dataGridView1.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
            //            //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
            //            dr[mx] = dtinseamwiseqty.Rows[m1 - 1]["CUT_Qty"].ToString();
            //            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
            //            //dr[mx + 1] = _totalinseamwiseqty;
            //            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["CUT_Qty"].ToString());
            //        }
            //        //dr[m1 + 1] = _sum;

            //    }


            //    //dr[k + 1] = "TOTAL";
            //    dr["TOTAL"] = _sum;
            //    dt.Rows.Add(dr);

            //    dataGridView1.DataSource = dt;
            //    _sum = 0;


            //    DataRow dr_ST = dt.NewRow();
            //    dr_ST[0] = "";
            //    if (dtinseamwiseqty.Rows.Count > 0)
            //    {
            //        int m1 = 1;
            //        dr_ST[1] = "STITCH QTY";

            //        for (m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
            //        {
            //            int mx = 0;
            //            mx = dataGridView1.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
            //            //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
            //            dr_ST[mx] = dtinseamwiseqty.Rows[m1 - 1]["STITCH_QTY"].ToString();
            //            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
            //            //dr[mx + 1] = _totalinseamwiseqty;
            //            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["STITCH_QTY"].ToString());
            //        }
            //        //dr[m1 + 1] = _sum;

            //    }


            //    //dr[k + 1] = "TOTAL";
            //    dr_ST["TOTAL"] = _sum;
            //    dt.Rows.Add(dr_ST);

            //    dataGridView1.DataSource = dt;

            //    DataRow dr1 = dt.NewRow();

            //    _sum = 0;

            //    //dr[0] = inseamwiseqty[k].inseam;
            //    dr1[0] = "";
            //    if (dtinseamwiseqty.Rows.Count > 0)
            //    {

            //        dr1[1] = "PACKED QTY";

            //        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
            //        {
            //            int mx = 0;
            //            mx = dataGridView1.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
            //            dr1[mx] = dtinseamwiseqty.Rows[m1 - 1]["Packed_Qty"].ToString();
            //            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
            //            //dr[mx + 1] = _totalinseamwiseqty;
            //            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["Packed_Qty"].ToString());

            //        }
            //        //dr[m1 + 1] = _sum;

            //    }


            //    //dr[k + 1] = "TOTAL";
            //    dr1["TOTAL"] = _sum;
            //    dt.Rows.Add(dr1);

            //    DataRow dr11 = dt.NewRow();

            //    _sum = 0;

            //    //dr[0] = inseamwiseqty[k].inseam;
            //    dr11[0] = "";
            //    if (dtinseamwiseqty.Rows.Count > 0)
            //    {

            //        dr11[1] = "Delever Qty";

            //        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
            //        {
            //            int mx = 0;
            //            mx = dataGridView1.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
            //            dr11[mx] = dtinseamwiseqty.Rows[m1 - 1]["Delever_Qty"].ToString();
            //            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
            //            //dr[mx + 1] = _totalinseamwiseqty;
            //            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["Delever_Qty"].ToString());

            //        }
            //        //dr[m1 + 1] = _sum;

            //    }


            //    //dr[k + 1] = "TOTAL";
            //    dr11["TOTAL"] = _sum;
            //    dt.Rows.Add(dr11);

            //    for (int ks = 0; ks < dataGridView1.Columns.Count - 1; ks++)
            //    {
            //        dataGridView1.Columns[ks].Width = 50;
            //    }
            //    dataGridView1.Columns["TYPE"].Width = 90;
            //    foreach (DataGridViewRow dr111111 in dataGridView1.Rows)
            //    {
            //        dr111111.Height = 40;
            //    }

            //    Common.gridcolor1(dataGridView1);

            //}
        }

        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            //DataGridViewRow tblrow = dataGridView1.Rows[e.RowIndex];


            //if (tblrow.Cells[1].Value.ToString().ToUpper() == "PO QTY")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.Cyan;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;
            //    tblrow.Cells[1].ReadOnly = true;
            //    //tblrow.Cells[e.RowIndex].ReadOnly = true;
            //    tblrow.ReadOnly = true;
            //}
            //else if (tblrow.Cells[1].Value.ToString().ToUpper() == "PACKED QTY")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.Yellow;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;
            //    tblrow.Cells[1].ReadOnly = true;
            //    //tblrow.Cells[e.RowIndex].ReadOnly = true;
            //    tblrow.ReadOnly = true;
            //}
            //else if (tblrow.Cells[1].Value.ToString().ToUpper() == "Delever Qty")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.LightGreen;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;
            //    tblrow.Cells[1].ReadOnly = true;
            //    //tblrow.Cells[e.RowIndex].ReadOnly = true;
            //    tblrow.ReadOnly = true;
            //}
            //else if (tblrow.Cells[1].Value.ToString().ToUpper() == "CUT QTY")
            //{
            //    tblrow.DefaultCellStyle.BackColor = Color.RosyBrown;
            //    tblrow.DefaultCellStyle.ForeColor = Color.Black;
            //    tblrow.Cells[1].ReadOnly = true;
            //    //tblrow.Cells[e.RowIndex].ReadOnly = true;
            //    tblrow.ReadOnly = true;
            //}

        }

        private void btnrelationclosed_Click(object sender, EventArgs e)
        {
            pnlrelationlist.Visible = false;
            ls.Clear();
            chkrelationship.Checked = false;
        }

        private void btnshowrelationlist_Click(object sender, EventArgs e)
        {
            if (LBLCOLOR.Text != "")
            {
                RelationshipQty_COLORWISE();
            }
            else
            {
                RelationshipQty();
            }
        }

        private void chkrelationship_CheckedChanged(object sender, EventArgs e)
        {
            if (chkrelationship.Checked == true)
            {
                pnlrelationlist.Visible = true; ls.Clear();
                DataTable dtrel = new DataTable();
                BAL_booking bal = new BAL_booking();
                dtrel = bal.GetRelationshipqty("Getallrelationship");

                gvrelationlist.DataSource = dtrel;
                gvrelationlist.Columns[1].Visible = false;
                Common.gridcolor2(gvrelationlist);

            }
            else if (chkrelationship.Checked == false)
            {
                pnlrelationlist.Visible = false;
                ls.Clear();
            }
        }
        protected string ExportDatatableToHtml(DataTable dt)
        {
            StringBuilder strHTMLBuilder = new StringBuilder();

            strHTMLBuilder.Append("<html >");
            strHTMLBuilder.Append("<head>");
            strHTMLBuilder.Append("</head>");
            strHTMLBuilder.Append("<body>");

            strHTMLBuilder.Append("<table border='1px' cellpadding='1' cellspacing='1' bgcolor='lightyellow' style='font-   family:Garamond; font-size:Larger'>");
            strHTMLBuilder.Append("<tr >");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<td >");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</td>");
            }
            strHTMLBuilder.Append("</tr>");
            foreach (DataRow myRow in dt.Rows)
            {
                strHTMLBuilder.Append("<tr >");
                foreach (DataColumn myColumn in dt.Columns)
                {
                    strHTMLBuilder.Append("<td >");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }
                strHTMLBuilder.Append("</tr>");
            }
            //Close tags.  
            strHTMLBuilder.Append("</table>");
            strHTMLBuilder.Append("</body>");
            strHTMLBuilder.Append("</html>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //if (chkpolicetrs.Checked == true)
            //{
            //    RelationshipQty_COLORWISE_policetrs();
            //}
            //else if (LBLCOLOR.Text != "")
            //{
            //    RelationshipQty_COLORWISE();
            //}
            //else
            //{
            //    RelationshipQty();
            //}
            
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";
            string date = string.Empty;
            date = DateTime.Now.ToString("ddmmmyyyy");
            sfd.FileName = date + ".xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                string HtmlBody = ExportDatatableToHtml(dtmerge_exportexcell);
                Encoding utf16 = Encoding.GetEncoding(1254);
                byte[] output = utf16.GetBytes(HtmlBody);

                FileStream fs = new FileStream(sfd.FileName, FileMode.Create);
                BinaryWriter bw = new BinaryWriter(fs);
                bw.Write(output, 0, output.Length);
                bw.Flush();
                bw.Close();
                fs.Close();
                MessageBox.Show("Convert Export To Excell Sheet Successfully");
            }
            //MessageBox.Show("Data Exported");
        }

        private void gvrelationlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (chkmerge.Checked == true)
            //{
            //    RelationshipQty_COLORWISE_policetrs_FACTORYWISE();
            //}
            //else if (chkpolicetrs.Checked == true)
            //{
            //    RelationshipQty_COLORWISE_policetrs();
            //}
            //else if (LBLCOLOR.Text != "")
            //{
            //    RelationshipQty_COLORWISE();
            //}
            //else
            //{
            //    RelationshipQty();
            //}
            //viewsizewiseqty();
        }

        private void gvrelationlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvrelationlist.IsCurrentCellDirty)
            {
                gvrelationlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void txtpo_marker_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                var GETCOLORNAME = (from x in context.generatepos
                                    join x2 in context.poplandetails
                                    on x.hitid equals x2.hitid
                                    join x3 in context.styleorderitemdetails
                                    on x2.bookitemid equals x3.styleorderitemid
                                    where x.pono == txtpo_marker.Text.Trim()
                                    select new
                                    {
                                        x3.color,
                                    }).ToList();
                if (GETCOLORNAME.Count() > 0)
                {
                    for (int i = 0; i < GETCOLORNAME.Count(); i++)
                    {
                        App_Code.dropcuttingreporttable d = new garment_erp2.App_Code.dropcuttingreporttable()
                        {
                            pono = txtpo_marker.Text.Trim(),
                            regid = Common.UserID,
                            color = GETCOLORNAME[i].color.Trim().ToUpper(),

                        };

                        context.dropcuttingreporttables.InsertOnSubmit(d);
                        context.SubmitChanges();
                    }
                    gvcolor.Columns.Clear();

                    var getpolist = (from x in context.dropcuttingreporttables
                                     where x.regid == Common.UserID && x.pono == txtpo_marker.Text.Trim()

                                     select new
                                     {
                                         x.pono,
                                         x.color
                                     }).ToList();

                    gvcolor.DataSource = getpolist;
                    Common.gridcolor2(gvcolor);
                    txtpo_marker.Text = ""; txtpo_marker.Focus();
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    gvcolor.Columns.Add(btn);
                    btn.HeaderText = "LayerDetails";
                    btn.Text = "Click Me";
                    btn.Name = "btnupdatelayqty";
                    btn.Width = 90;
                    btn.UseColumnTextForButtonValue = true;

                }
            }
        }

        private void txtpo_marker_LostFocus(object sender, EventArgs e)
        {
            RelationshipQty();
        }

        private void gvcolor_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvcolor.IsCurrentCellDirty)
            {
                gvcolor.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void txtpo_marker_TextChanged(object sender, EventArgs e)
        {

        }

        private void BIND_COLOR()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            gvcolor.DataSource = dt;
            dt = bal.getcolorbypono("getcolorbypono", txtpo_marker.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvcolor.DataSource = dt;
                Common.gridcolor2(gvcolor);
            }

        }

        private void gvcolor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //LBLCOLOR.Text = "";
            //foreach (DataGridViewRow dr in gvcolor.Rows)
            //{
            //    if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
            //    {
            //        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
            //        {
            //            LBLCOLOR.Text = dr.Cells[1].Value.ToString().ToUpper();
            //            //ls.Add(dr.Cells[2].Value.ToString().ToUpper());

            //        }
            //    }
            //}
            //if (LBLCOLOR.Text != "")
            //{
            //    RelationshipQty_COLORWISE();
            //}
            //else
            //{
            //    RelationshipQty();
            //}

        }

        private void chkpolicetrs_CheckedChanged(object sender, EventArgs e)
        {
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dtcolor = new DataTable();
            dtcolor = balm.BIND_BRANDNAME("posummaryonlypolicetrouser_color");
            cmbpolicetrscolor.DataSource = dtcolor;
            cmbpolicetrscolor.DisplayMember = "color";
            cmbpolicetrscolor.ValueMember = "color";


            if (chkfcynanme.Checked == true)
            {
                RelationshipQty_COLORWISE_policetrs_FACTORYWISE();
            }
            else if (chkpolicetrs.Checked == true)
            {
                RelationshipQty_COLORWISE_policetrs();
            }
            else if (LBLCOLOR.Text != "")
            {
                RelationshipQty_COLORWISE();
            }
            else
            {
                RelationshipQty();
            }

        }

        private void cmbpolicetrscolor_SelectedIndexChanged(object sender, EventArgs e)
        {
            RelationshipQty_COLORWISE_policetrs();
        }

        private void RelationshipQty_COLORWISE_policetrs()
        {
            gvrelationshp.Columns.Clear();
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = balm.BIND_BRANDNAME("posummaryonlypolicetrouser_waist");

            if (dtwaist.Rows.Count > 0)
            {

                dc1 = new DataColumn("SIZE", typeof(string));
                dc32 = new DataColumn("TYPE", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dc32);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["size"].ToString().ToUpper(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);


                gvrelationshp.DataSource = dt;

                dtinseamwiseqty = balm.emtdispatchtodcprint("posummaryonlypolicetrouser", cmbpolicetrscolor.Text.Trim().ToUpper());

                BAL_booking bal1 = new BAL_booking();
                DataTable dtrel = new DataTable();
                dtrel = bal1.GetRelationshipqty("Getallrelationship");

                ls.Clear();
                foreach (DataGridViewRow dr in gvrelationlist.Rows)
                {
                    if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {

                            ls.Add(dr.Cells[2].Value.ToString().ToUpper());

                        }
                    }
                }

                int m1 = 1;
                for (int i = 0; i < ls.Count(); i++)
                {
                    Int32 _sum = 0;
                    DataRow dr_POQTY = dt.NewRow();
                    dr_POQTY[0] = "";

                    for (m1 = 1; m1 <= (dtinseamwiseqty.Rows.Count); m1++)
                    {


                        if (dtinseamwiseqty.Rows.Count > 0)
                        {


                            dr_POQTY[1] = ls[i].ToString().ToUpper();


                            int mx = 0;
                            mx = gvrelationshp.Columns[dtinseamwiseqty.Rows[m1 - 1]["size"].ToString().Trim()].Index;
                            //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                            dr_POQTY[mx] = dtinseamwiseqty.Rows[m1 - 1][ls[i].ToString().ToUpper()].ToString();
                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                            //dr[mx + 1] = _totalinseamwiseqty;
                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1][ls[i].ToString().ToUpper()].ToString());
                        }
                        //dr[m1 + 1] = _sum;

                    }


                    //dr[k + 1] = "TOTAL";
                    dr_POQTY["TOTAL"] = _sum;
                    dt.Rows.Add(dr_POQTY);

                }
                gvrelationshp.DataSource = dt;

                for (int ks = 0; ks < gvrelationshp.Columns.Count - 1; ks++)
                {
                    gvrelationshp.Columns[ks].Width = 50;
                }
                gvrelationshp.Columns["TYPE"].Width = 90;
                foreach (DataGridViewRow dr1111111 in gvrelationshp.Rows)
                {
                    dr1111111.Height = 40;
                }

                Common.gridcolor2(gvrelationshp);

            }
            dtmerge_exportexcell = dt;
        }

        private void ddlfactoryname_SelectedIndexChanged(object sender, EventArgs e)
        {
            RelationshipQty_COLORWISE_policetrs_FACTORYWISE();
        }

        public void viewsizewiseqty()
        {
            gvrelationshp.Columns.Clear();
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = balm.BIND_BRANDNAME1("posummaryonlypolicetrouser_waist", lblponono.Text.Trim());

            if (dtwaist.Rows.Count > 0)
            {

                dc1 = new DataColumn("SIZE", typeof(string));
                dc32 = new DataColumn("TYPE", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dc32);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["size"].ToString().ToUpper(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);


                gvrelationshp.DataSource = dt;

                dtinseamwiseqty = balm.factorywisepolicetrssummary("factorywisepolicetrssummary", LBLCOLOR.Text.Trim().ToUpper(), ddlfactoryname.Text.Trim().ToUpper());

                BAL_booking bal1 = new BAL_booking();
                DataTable dtrel = new DataTable();
                dtrel = bal1.GetRelationshipqty("Getallrelationship");

                ls.Clear();
                foreach (DataGridViewRow dr in gvrelationlist.Rows)
                {
                    if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {

                            ls.Add(dr.Cells[2].Value.ToString().ToUpper());

                        }
                    }
                }

                int m1 = 1;

                DataTable newdt = new DataTable();
                DataTable newdt1 = new DataTable();
                BAL_booking bal = new BAL_booking();

                gvrelationshp.DataSource = dt;
                DataTable n1 = new DataTable();
                // foreach (DataGridViewRow dr1 in gvcolor.Rows)
                //{

                newdt = bal.packinglistsummaryreport1("polistbrifdetails_allcolor", lblponono.Text.Trim(), LBLCOLOR.Text.Trim().ToUpper());
                n1.Merge(newdt);
                //}
                newdt = n1;

                Int32 _mc = 0;
                foreach (DataGridViewRow drs in gvlayerwiseqty.Rows)
                {

                    if (Convert.ToBoolean(drs.Cells[0].Value) == true)
                    {
                        _mc = _mc + 1;
                    }
                }
                if (_mc > 0)
                {
                    newdt = new DataTable();
                    n1 = new DataTable();
                    foreach (DataGridViewRow dr11 in gvlayerwiseqty.Rows)
                    {
                        if (Convert.ToBoolean(dr11.Cells[0].Value) == true)
                        {
                            balm = new BAL_MASTERCHART();

                            newdt = balm.getalllaynobyid1("getalllaynobyid1bysize", dr11.Cells["layno"].Value.ToString());
                            n1.Merge(newdt);
                        }
                    }
                    newdt = n1;
                    DataTable newdt11 = new DataTable();
                    newdt1 = newdt;

                    Int32 _sum = 0;
                    DataRow dr_POQTY = dt.NewRow();
                    dr_POQTY[0] = "";
                    Int32 _szqty = 0;
                    dr_POQTY[1] = "CUT QTY";

                    for (m1 = 1; m1 <= (dtwaist.Rows.Count); m1++)
                    {

                        DataView dv11 = new DataView();
                        dv11 = newdt1.DefaultView;
                        dv11.RowFilter = "size= '" + dtwaist.Rows[m1 - 1]["size"].ToString().Trim() + "'";
                        newdt11 = dv11.ToTable();

                        int ttlsizeqty = 0;
                        for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                        {
                            int mx = 0;

                            mx = gvrelationshp.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;

                            ttlsizeqty = ttlsizeqty + Convert.ToInt32(newdt11.Rows[m11]["CUT_QTY"].ToString());
                            dr_POQTY[mx] = ttlsizeqty.ToString();

                            _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["CUT_QTY"].ToString());
                        }



                        //dr[k + 1] = "TOTAL";

                    }
                    dr_POQTY["TOTAL"] = _sum;
                    dt.Rows.Add(dr_POQTY);
                }
                else
                {
                    n1 = new DataTable();
                    DataTable newdt11 = new DataTable();
                    //foreach (DataGridViewRow dr1 in gvcolor.Rows)
                    //{
                    newdt = bal.packinglistsummaryreport1("polistbrifdetails_allcolor", lblponono.Text.Trim(), LBLCOLOR.Text.Trim().ToUpper());
                    n1.Merge(newdt);
                    //}
                    newdt = n1;
                    newdt11 = newdt;
                    newdt1 = newdt;
                    for (int i = 0; i < ls.Count(); i++)
                    {
                        Int32 _sum = 0;
                        DataRow dr_POQTY = dt.NewRow();
                        dr_POQTY[0] = "";
                        Int32 _szqty = 0;
                        dr_POQTY[1] = ls[i].ToString().ToUpper();

                        for (m1 = 1; m1 <= (dtwaist.Rows.Count); m1++)
                        {

                            DataView dv11 = new DataView();
                            dv11 = newdt1.DefaultView;
                            dv11.RowFilter = "size= '" + dtwaist.Rows[m1 - 1]["size"].ToString().Trim() + "'";
                            newdt11 = dv11.ToTable();

                            int ttlsizeqty = 0;
                            for (int m11 = 1; m11 <= (newdt11.Rows.Count); m11++)
                            {
                                int mx = 0;

                                mx = gvrelationshp.Columns[newdt11.Rows[m11 - 1]["size"].ToString().Trim()].Index;

                                ttlsizeqty = ttlsizeqty + Convert.ToInt32(newdt11.Rows[m11 - 1][ls[i].ToString().ToUpper()].ToString());
                                dr_POQTY[mx] = ttlsizeqty.ToString();

                                _sum = _sum + Convert.ToInt32(newdt11.Rows[m11 - 1][ls[i].ToString().ToUpper()].ToString());
                            }

                        }


                        //dr[k + 1] = "TOTAL";
                        dr_POQTY["TOTAL"] = _sum;
                        dt.Rows.Add(dr_POQTY);

                    }

                }


                //dr[k + 1] = "TOTAL";


            }

            gvrelationshp.DataSource = dt;

            for (int ks = 0; ks < gvrelationshp.Columns.Count - 1; ks++)
            {
                gvrelationshp.Columns[ks].Width = 50;
            }
            gvrelationshp.Columns["TYPE"].Width = 90;
            foreach (DataGridViewRow dr1111111 in gvrelationshp.Rows)
            {
                dr1111111.Height = 40;
            }

            Common.gridcolor2(gvrelationshp);


            dtmerge_exportexcell = dt;
        }
        private void RelationshipQty_COLORWISE_policetrs_FACTORYWISE()
        {
            gvrelationshp.Columns.Clear();
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = balm.BIND_BRANDNAME("posummaryonlypolicetrouser_waist");

            if (dtwaist.Rows.Count > 0)
            {

                dc1 = new DataColumn("SIZE", typeof(string));
                dc32 = new DataColumn("TYPE", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dc32);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["size"].ToString().ToUpper(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);


                gvrelationshp.DataSource = dt;

                dtinseamwiseqty = balm.factorywisepolicetrssummary("factorywisepolicetrssummary", cmbpolicetrscolor.Text.Trim().ToUpper(), ddlfactoryname.Text.Trim().ToUpper());

                BAL_booking bal1 = new BAL_booking();
                DataTable dtrel = new DataTable();
                dtrel = bal1.GetRelationshipqty("Getallrelationship");

                ls.Clear();
                foreach (DataGridViewRow dr in gvrelationlist.Rows)
                {
                    if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {

                            ls.Add(dr.Cells[2].Value.ToString().ToUpper());

                        }
                    }
                }

                int m1 = 1;

                DataTable newdt = new DataTable();
                DataTable newdt1 = new DataTable();
                BAL_booking bal = new BAL_booking();

                gvrelationshp.DataSource = dt;
                DataTable n = new DataTable();
                DataTable n1 = new DataTable();
                if (chkmerge.Checked == true)
                {
                    string[] _poono = txtpo_marker.Text.ToString().Trim().Split(',');
                    for (Int32 mer = 0; mer < _poono.Count(); mer++)
                    {
                        newdt = bal.packinglistsummaryreport("polistbrifdetails_allcolor", _poono[mer].ToString());

                        DataView dv1111 = new DataView();
                        dv1111 = newdt.DefaultView;
                        dv1111.RowFilter = "PONO= '" + _poono[mer].ToString() + "'";
                        n = dv1111.ToTable();
                        n1.Merge(n);
                    }
                    newdt = n1;
                }
                else
                {
                    newdt = bal.packinglistsummaryreport("polistbrifdetails_allcolor", txtpo_marker.Text.Trim());

                    if (txtpo_marker.Text != "")
                    {
                        DataView dv1111 = new DataView();
                        dv1111 = newdt.DefaultView;
                        dv1111.RowFilter = "PONO= '" + txtpo_marker.Text.Trim() + "'";
                        newdt = dv1111.ToTable();
                    }
                }
                if (chkfcynanme.Checked == true)
                {
                    DataView dv1111 = new DataView();
                    dv1111 = newdt.DefaultView;
                    dv1111.RowFilter = "factoryname= '" + ddlfactoryname.Text.Trim() + "'";
                    newdt = dv1111.ToTable();
                }

                if (chkpolicetrs.Checked == true)
                {
                    DataView dv111 = new DataView();
                    dv111 = newdt.DefaultView;
                    dv111.RowFilter = "color= '" + cmbpolicetrscolor.Text.Trim() + "'";
                    newdt = dv111.ToTable();

                    if (chkfcynanme.Checked == true)
                    {
                        DataView dv1111 = new DataView();
                        dv1111 = newdt.DefaultView;
                        dv1111.RowFilter = "factoryname= '" + ddlfactoryname.Text.Trim() + "'";
                        newdt = dv1111.ToTable();
                    }
                }
                DataTable newdt11 = new DataTable();
                newdt1 = newdt;
                for (int i = 0; i < ls.Count(); i++)
                {
                    Int32 _sum = 0;
                    DataRow dr_POQTY = dt.NewRow();
                    dr_POQTY[0] = "";
                    Int32 _szqty = 0;
                    dr_POQTY[1] = ls[i].ToString().ToUpper();

                    for (m1 = 1; m1 <= (dtwaist.Rows.Count); m1++)
                    {

                        DataView dv11 = new DataView();
                        dv11 = newdt1.DefaultView;
                        dv11.RowFilter = "size= '" + dtwaist.Rows[m1 - 1]["size"].ToString().Trim() + "'";
                        newdt11 = dv11.ToTable();

                        int ttlsizeqty = 0;
                        for (int m11 = 1; m11 <= (newdt11.Rows.Count); m11++)
                        {
                            int mx = 0;

                            mx = gvrelationshp.Columns[newdt11.Rows[m11 - 1]["size"].ToString().Trim()].Index;

                            ttlsizeqty = ttlsizeqty + Convert.ToInt32(newdt11.Rows[m11 - 1][ls[i].ToString().ToUpper()].ToString());
                            dr_POQTY[mx] = ttlsizeqty.ToString();

                            _sum = _sum + Convert.ToInt32(newdt11.Rows[m11 - 1][ls[i].ToString().ToUpper()].ToString());
                        }

                    }


                    //dr[k + 1] = "TOTAL";
                    dr_POQTY["TOTAL"] = _sum;
                    dt.Rows.Add(dr_POQTY);

                }
                gvrelationshp.DataSource = dt;

                for (int ks = 0; ks < gvrelationshp.Columns.Count - 1; ks++)
                {
                    gvrelationshp.Columns[ks].Width = 50;
                }
                gvrelationshp.Columns["TYPE"].Width = 90;
                foreach (DataGridViewRow dr1111111 in gvrelationshp.Rows)
                {
                    dr1111111.Height = 40;
                }

                Common.gridcolor2(gvrelationshp);

            }
            dtmerge_exportexcell = dt;
        }

        private void chkfcynanme_CheckedChanged(object sender, EventArgs e)
        {
            if (chkfcynanme.Checked == true)
            {
                RelationshipQty_COLORWISE_policetrs_FACTORYWISE();
            }
            else if (chkpolicetrs.Checked == true)
            {
                RelationshipQty_COLORWISE_policetrs();
            }
            else if (LBLCOLOR.Text != "")
            {
                RelationshipQty_COLORWISE();
            }
            else
            {
                RelationshipQty();
            }
        }

        private void chkmerge_CheckedChanged(object sender, EventArgs e)
        {
            RelationshipQty_COLORWISE_policetrs_FACTORYWISE();

        }

        private void getlaynowiseqty(string _pono)
        {
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable mergelay = new DataTable();
            DataTable n1 = new DataTable();

            mergelay = balm.getalllaynobyid1("getalllaynobyid1", _pono.Trim());
            gvlayerwiseqty.DataSource = mergelay;
            Common.gridcolor2(gvlayerwiseqty);
            //gvlayerwiseqty.Columns[0].Width = 50;
            //gvlayerwiseqty.Columns[1].Width = 50;
            //gvlayerwiseqty.Columns[2].Width = 75;


        }

        private void button2_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();

            DataTable mergkey = new DataTable();
            DataTable netwdt = new DataTable();
            foreach (DataGridViewRow dr in gvcolor.Rows)
            {
                //netwdt = balm.getalllaynobyid1("markerreportsummaryponoandcolor", dr.Cells["pono"].Value.ToString());
                netwdt = bal.GETCUTTINGREPORT1("GETCUTTINGREPORT", dr.Cells["pono"].Value.ToString(), LBLCOLOR.Text.Trim());
                

            }
            mergkey.Merge(netwdt);
            DataTable dsmainprint = new DataTable();
            this.Text = this.Text + "     [Searching Please Wait...]    ";
            this.Enabled = false;
            if (mergkey.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report("Copy (2) of Copy of cuttinglaypapaperreport", "", mergkey, "L");
                r.Show();
            }
            this.Enabled = true;
            this.Text = "PO SUMMARY REPORT...";
        }

        private void button3_Click(object sender, EventArgs e)
        {

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.dropcuttingreporttable d = new garment_erp2.App_Code.dropcuttingreporttable()
            {
                pono = txtpo_marker.Text.Trim(),
                regid = Common.UserID,

            };

            context.dropcuttingreporttables.InsertOnSubmit(d);
            context.SubmitChanges();
            gvcolor.Columns.Clear();
            var getpolist = (from x in context.dropcuttingreporttables
                             where x.regid == Common.UserID
                             select new
                             {
                                 x.pono
                             }).ToList();

            gvcolor.DataSource = getpolist;
            Common.gridcolor2(gvcolor);
            txtpo_marker.Text = ""; txtpo_marker.Focus();


            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvcolor.Columns.Add(btn);
            btn.HeaderText = "LayerDetails";
            btn.Text = "Click Me";
            btn.Name = "btnupdatelayqty";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;

        }

        private void gvlayerwiseqty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            viewsizewiseqty();
        }

        private void gvlayerwiseqty_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvlayerwiseqty.IsCurrentCellDirty)
            {
                gvlayerwiseqty.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvcolor_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvcolor.Columns["btnupdatelayqty"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;

                string _pono = string.Empty;
                _pono = (gvcolor["pono", e.RowIndex].Value.ToString());
                lblponono.Text = _pono;
                LBLCOLOR.Text = (gvcolor["COLOR", e.RowIndex].Value.ToString());
                getlaynowiseqty(_pono);
            }
        }

        private void BTNSUMMARY_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();

            DataTable mergkey = new DataTable();
            DataTable netwdt = new DataTable();
            foreach (DataGridViewRow dr in gvcolor.Rows)
            {
                netwdt = balm.getalllaynobyid1("markerreportsummaryponoandcolor", dr.Cells["pono"].Value.ToString());
                mergkey.Merge(netwdt);

            }

            DataTable dsmainprint = new DataTable();
            this.Text = this.Text + "     [Searching Please Wait...]    ";
            this.Enabled = false;
            if (mergkey.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report("Copy (2) of Copy (2) of Copy of cuttinglaypapaperreport", "", mergkey, "L");
                r.Show();
            }
            this.Enabled = true;
            this.Text = "PO SUMMARY REPORT...";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvlayerwiseqty.Rows)
            {
                dr.Cells[0].Value = true;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //VIEW REPORT
            deletebypolist();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            viewsizewiseqty();
        }

        private void gvlayerwiseqty_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            BAL_MASTERCHART balm = new BAL_MASTERCHART();

            DataTable mergkey = new DataTable();
            DataTable netwdt = new DataTable();
            foreach (DataGridViewRow dr in gvcolor.Rows)
            {
                netwdt = balm.POPROCESS("POPROCESS", dr.Cells["pono"].Value.ToString());
                mergkey.Merge(netwdt);

            }

            DataTable dsmainprint = new DataTable();
            this.Text = this.Text + "     [Searching Please Wait...]    ";
            this.Enabled = false;
            if (mergkey.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report("Copy of Copy (2) of Copy (2) of Copy of cuttinglaypapaperreport", "", mergkey, "L");
                r.Show();
            }
            this.Enabled = true;
            this.Text = "PO SUMMARY REPORT...";
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }


    }
}
