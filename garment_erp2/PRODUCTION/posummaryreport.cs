using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PRODUCTION
{
    public partial class posummaryreport : Form
    {
        public posummaryreport()
        {
            InitializeComponent();

        }

        private void btnsearchpono_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //gvpowiseqty.DataSource = null;
            //dt = bal.IU_cuttingdept_pocontrolchart("getcutpcsforpo", txtpono.Text);
            //if (dt.Rows.Count > 0)
            //{

            //    gvpowiseqty.DataSource = dt;
            //    Common.gridcolor1(gvpowiseqty);
            //}
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt1 = new DataTable();
            dt1 = null;
            if (txtpono.Text != "")
            {
                gvhitwiseqty.DataSource = null;
                dt = bal.IU_cuttingdept("NEWmaindetails", Convert.ToInt32(txtpono.Text));

                if (dt.Rows.Count > 0)
                {
                    // getlayno(_pono, Convert.ToInt32(lblhitid.Text));
                    gvhitwiseqty.DataSource = dt;

                }
            }
            Common.gridcolor1(gvhitwiseqty);

            
            

        }
        //public void gettableformatesize_SENDINGMAIL_finalcuttingreport_newformate()
        //{
        //    DataColumn dc1 = new DataColumn();
        //    DataColumn dc2 = new DataColumn();
        //    DataColumn dc3 = new DataColumn();
        //    DataColumn dc31 = new DataColumn();
        //    DataColumn dc32 = new DataColumn();
        //    DataColumn dc321 = new DataColumn();

        //    DataTable dt = new DataTable();
        //    dt = new DataTable();
        //    BAL_booking bal = new BAL_booking();
        //    DataTable dtwaist = new DataTable();
        //    DataTable dtinseam = new DataTable();
        //    DataTable dtinseamwiseqty = new DataTable();

        //    dtwaist = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_waist", Convert.ToInt32(txtpo_marker.Text), _pono, lblcolorname.Text.Trim());
        //    if (dtwaist.Rows.Count > 0)
        //    {

        //        dc1 = new DataColumn("SIZE", typeof(string));
        //        dc32 = new DataColumn("TYPE", typeof(string));

        //        dt.Columns.Add(dc1);
        //        dt.Columns.Add(dc32);

        //        for (int m = 0; m < dtwaist.Rows.Count; m++)
        //        {
        //            dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString().ToUpper(), typeof(string));

        //            dt.Columns.Add(dc2);
        //        }
        //        dc31 = new DataColumn("TOTAL", typeof(string));

        //        dt.Columns.Add(dc31);

        //        gvfinalcuttingreport.DataSource = dt;

        //        dtinseam = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_inseam", Convert.ToInt32(txtpo_marker.Text), _pono, lblcolorname.Text.Trim());

        //        //END OF WAIST DISPLAYED
        //        if (dtinseam.Rows.Count > 0)
        //        {
        //            for (int k1 = 0; k1 < dtinseam.Rows.Count; k1++)
        //            {
        //                dtinseamwiseqty = bal.GETPACKINGLISTbyhitidandponoinseamANDCOLOR("getfinalqty_cuttingdept", Convert.ToInt32(txtpo_marker.Text), _pono, dtinseam.Rows[k1]["inseam"].ToString(), lblcolorname.Text.Trim());


        //                Int32 _sum = 0;

        //                DataRow dr = dt.NewRow();
        //                dr[0] = dtinseam.Rows[k1]["inseam"].ToString();
        //                if (dtinseamwiseqty.Rows.Count > 0)
        //                {
        //                    int m1 = 1;
        //                    dr[1] = "ORDERQTY";

        //                    for (m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
        //                    {
        //                        int mx = 0;
        //                        mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
        //                        //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
        //                        dr[mx] = dtinseamwiseqty.Rows[m1 - 1]["totalorderqty"].ToString();
        //                        //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
        //                        //dr[mx + 1] = _totalinseamwiseqty;
        //                        _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["totalorderqty"].ToString());
        //                    }
        //                    //dr[m1 + 1] = _sum;

        //                }


        //                //dr[k + 1] = "TOTAL";
        //                dr["TOTAL"] = _sum;
        //                dt.Rows.Add(dr);

        //                gvfinalcuttingreport.DataSource = dt;
        //                DataRow dr1 = dt.NewRow();

        //                _sum = 0;

        //                //dr[0] = inseamwiseqty[k].inseam;
        //                dr1[0] = dtinseam.Rows[k1]["inseam"].ToString();
        //                if (dtinseamwiseqty.Rows.Count > 0)
        //                {

        //                    dr1[1] = "CUT QTY";

        //                    for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
        //                    {
        //                        int mx = 0;
        //                        mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
        //                        dr1[mx] = dtinseamwiseqty.Rows[m1 - 1]["totalcutqty"].ToString();
        //                        //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
        //                        //dr[mx + 1] = _totalinseamwiseqty;
        //                        _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["totalcutqty"].ToString());

        //                    }
        //                    //dr[m1 + 1] = _sum;

        //                }


        //                //dr[k + 1] = "TOTAL";
        //                dr1["TOTAL"] = _sum;
        //                dt.Rows.Add(dr1);

        //                DataRow dr11 = dt.NewRow();


        //                _sum = 0;

        //                //dr[0] = inseamwiseqty[k].inseam;
        //                dr11[0] = dtinseam.Rows[k1]["inseam"].ToString();
        //                if (dtinseamwiseqty.Rows.Count > 0)
        //                {

        //                    dr11[1] = "[+/-]";

        //                    for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
        //                    {
        //                        int mx = 0;
        //                        mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
        //                        dr11[mx] = dtinseamwiseqty.Rows[m1 - 1]["+/-"].ToString();
        //                        //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
        //                        //dr[mx + 1] = _totalinseamwiseqty;
        //                        _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["+/-"].ToString());
        //                    }
        //                }


        //                //dr[k + 1] = "TOTAL";
        //                dr11["TOTAL"] = _sum;
        //                dt.Rows.Add(dr11);
        //            }

        //            gvfinalcuttingreport.DataSource = dt;
        //            final = dt;
        //            for (int ks = 0; ks < gvfinalcuttingreport.Columns.Count - 1; ks++)
        //            {
        //                gvfinalcuttingreport.Columns[ks].Width = 50;
        //            }
        //            gvfinalcuttingreport.Columns["TYPE"].Width = 90;


        //            Common.gridcolor1(gvfinalcuttingreport);
        //        }
        //    }
        //}
        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                gvpowiseqty.DataSource = null;
                dt = bal.IU_cuttingdept_pocontrolchart("getcutpcsforpo", txtpono.Text);
                if (dt.Rows.Count > 0)
                {
                    gvpowiseqty.DataSource = dt;

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (gvpowiseqty.Rows.Count > 0)
            {
                foreach (DataGridViewRow dr in gvpowiseqty.Rows)
                {
                    Int32 _hitid = 0;
                    _hitid = Convert.ToInt32(dr.Cells["hitid"].Value.ToString());

                    var update = (from x in context.poplandetails
                                  where x.hitid == _hitid
                                  select x).ToList();

                    if (update.Count() > 0)
                    {
                        foreach (App_Code.poplandetail pm in update)
                        {
                            pm.gradA = Convert.ToInt32(dr.Cells["GRADE A"].Value.ToString());
                            pm.gradB = Convert.ToInt32(dr.Cells["GRADE B"].Value.ToString());
                            pm.gradC = Convert.ToInt32(dr.Cells["GRADE C"].Value.ToString());
                            pm.linemissing = Convert.ToInt32(dr.Cells["linemissing"].Value.ToString());
                            pm.balancemissing = Convert.ToInt32(dr.Cells["balancemissing"].Value.ToString());
                            pm.shipqty = Convert.ToInt32(dr.Cells["shipqty"].Value.ToString());
                            pm.postatus = "PO SHIP";
                            pm.goodpcs = Convert.ToInt32(dr.Cells["goodpcs"].Value.ToString());
                            pm.datetime = DateTime.Now;
                            pm.totalcutpcs = Convert.ToInt32(dr.Cells["Cutqty"].Value.ToString());
                            context.SubmitChanges();

                        }
                    }

                }
                MessageBox.Show("Data Updted Successfully");
            }
        }

        private void gvpowiseqty_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            int num1;
            int num2;

            gvpowiseqty.Columns["pono"].ReadOnly = false;
            gvpowiseqty.Columns["color"].ReadOnly = false;
            gvpowiseqty.Columns["Cutqty"].ReadOnly = false;


            object val1 = gvpowiseqty.Rows[e.RowIndex].Cells["Cutqty"].Value;
            object gradeA = gvpowiseqty.Rows[e.RowIndex].Cells["GRADE A"].Value;
            object gradeB = gvpowiseqty.Rows[e.RowIndex].Cells["GRADE B"].Value;
            object gradeC = gvpowiseqty.Rows[e.RowIndex].Cells["GRADE C"].Value;
            object linedamange = gvpowiseqty.Rows[e.RowIndex].Cells["linemissing"].Value;
            object balancemissing = gvpowiseqty.Rows[e.RowIndex].Cells["balancemissing"].Value;
            object SHIPQTY = gvpowiseqty.Rows[e.RowIndex].Cells["shipqty"].Value;
            object _goodpcs = gvpowiseqty.Rows[e.RowIndex].Cells["goodpcs"].Value;

            if (val1.ToString() == "") { val1 = 0; }
            if ((gradeB).ToString() == "") { gradeB = 0; }
            if ((gradeA).ToString() == "") { gradeA = 0; }
            if ((gradeC).ToString() == "") { gradeC = 0; }
            if ((linedamange).ToString() == "") { linedamange = 0; }
            if ((SHIPQTY).ToString() == "") { SHIPQTY = 0; }
            if ((balancemissing).ToString() == "") { balancemissing = 0; }
            if ((_goodpcs).ToString() == "") { _goodpcs = 0; }

            object total = (object)(Convert.ToInt32(_goodpcs) + Convert.ToInt32(SHIPQTY) + Convert.ToInt32(gradeA) + Convert.ToInt32(gradeB) + Convert.ToInt32(gradeC) + Convert.ToInt32(linedamange));

            if (Convert.ToInt32(val1) >= Convert.ToInt32(balancemissing))
            {

                if (val1 != null && balancemissing != null && total != null)
                {
                    gvpowiseqty.Rows[e.RowIndex].Cells["balancemissing"].Value = (object)(Convert.ToInt32(val1) - Convert.ToInt32(total));
                }
                else
                {
                    gvpowiseqty.Rows[e.RowIndex].Cells["balancemissing"].Value = "Invalid Numbers";
                }
            }
            else
            {
                MessageBox.Show("INVALIDE PROCESS");
            }
        }

        private void gvpowiseqty_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvhitwiseqty_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvhitwiseqty.IsCurrentCellDirty)
            {
                gvhitwiseqty.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvhitwiseqty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
