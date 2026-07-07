using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PACKING_DEPT
{
    public partial class PACKINGLISTFORMAT : Form
    {
        public PACKINGLISTFORMAT()
        {
            InitializeComponent();
        }

        private void gvhitwiseqty_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvhitwiseqty.IsCurrentCellDirty)
            {
                gvhitwiseqty.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
        public void gettableformatesize_SENDINGMAIL_finalcuttingreport_newformate()
        {
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamqty = new DataTable();
            BAL_booking bal = new BAL_booking();




            int i = 0;

            foreach (DataGridViewRow dr in gvhitwiseqty.Rows)
            {
                if (dr.Cells[0].Value != null)
                {
                    i = i + 1;
                    gvfinalcuttingreport.DataSource = null;


                }
            }
            if (i > 1)
            {

                if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))

                    foreach (DataGridViewRow dr in gvhitwiseqty.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            dr.Cells[0].Value = null;
                        }
                    }

            }
            else
            {
                DataTable dt = new DataTable();
                dt = new DataTable();

                foreach (DataGridViewRow drs in gvhitwiseqty.Rows)
                {
                    if (Convert.ToBoolean(drs.Cells[0].Value) == true)
                    {

                        lblmarkerid.Text = drs.Cells["markerid"].Value.ToString();

                        lblcolorname.Text = drs.Cells["color"].Value.ToString();
                        DataColumn dc1 = new DataColumn();
                        DataColumn dc2 = new DataColumn();
                        DataColumn dc3 = new DataColumn();
                        DataColumn dc31 = new DataColumn();
                        DataColumn dc32 = new DataColumn();
                        DataColumn dc321 = new DataColumn();

                        dt = new DataTable();
                        //BAL_booking bal = new BAL_booking();
                        //DataTable dtwaist = new DataTable();
                        //DataTable dtinseam = new DataTable();
                        DataTable dtinseamwiseqty = new DataTable();

                        dtwaist = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_waist", Convert.ToInt32(drs.Cells["markerid"].Value.ToString()), txtpono.Text.Trim(), lblcolorname.Text.Trim());
                        if (dtwaist.Rows.Count > 0)
                        {

                            dc1 = new DataColumn("SIZE", typeof(string));
                            dc32 = new DataColumn("TYPE", typeof(string));

                            dt.Columns.Add(dc1);
                            dt.Columns.Add(dc32);

                            for (int m = 0; m < dtwaist.Rows.Count; m++)
                            {
                                dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString().ToUpper(), typeof(string));

                                dt.Columns.Add(dc2);
                            }
                            dc31 = new DataColumn("TOTAL", typeof(string));

                            dt.Columns.Add(dc31);

                            gvfinalcuttingreport.DataSource = dt;

                            dtinseam = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_inseam", Convert.ToInt32(drs.Cells["markerid"].Value.ToString()), txtpono.Text.Trim(), lblcolorname.Text.Trim());

                            //END OF WAIST DISPLAYED
                            if (dtinseam.Rows.Count > 0)
                            {
                                for (int k1 = 0; k1 < dtinseam.Rows.Count; k1++)
                                {
                                    dtinseamwiseqty = bal.GETPACKINGLISTbyhitidandponoinseamANDCOLOR("getfinalqty_cuttingdept", Convert.ToInt32(drs.Cells["markerid"].Value.ToString()), txtpono.Text.Trim(), dtinseam.Rows[k1]["inseam"].ToString(), lblcolorname.Text.Trim());


                                    Int32 _sum = 0;

                                    DataRow dr = dt.NewRow();
                                    dr[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {
                                        int m1 = 1;
                                        dr[1] = "ORDERQTY";

                                        for (m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                            dr[mx] = dtinseamwiseqty.Rows[m1 - 1]["totalorderqty"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["totalorderqty"].ToString());
                                        }
                                        //dr[m1 + 1] = _sum;

                                    }


                                    //dr[k + 1] = "TOTAL";
                                    dr["TOTAL"] = _sum;
                                    dt.Rows.Add(dr);

                                    gvfinalcuttingreport.DataSource = dt;
                                    DataRow dr1 = dt.NewRow();

                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    dr1[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        dr1[1] = "CUT QTY";

                                        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            dr1[mx] = dtinseamwiseqty.Rows[m1 - 1]["totalcutqty"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["totalcutqty"].ToString());

                                        }
                                        //dr[m1 + 1] = _sum;

                                    }


                                    //dr[k + 1] = "TOTAL";
                                    dr1["TOTAL"] = _sum;
                                    dt.Rows.Add(dr1);

                                    DataRow dr11 = dt.NewRow();


                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    dr11[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        dr11[1] = "SHIPQTY";

                                        //for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        //{
                                        //    int mx = 0;
                                        //    mx = gvfinalcuttingreport.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                        //    dr11[mx] = dtinseamwiseqty.Rows[m1 - 1]["SHIPQTY"].ToString();
                                        //    //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                        //    //dr[mx + 1] = _totalinseamwiseqty;
                                        //    _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["SHIPQTY"].ToString());
                                        //}
                                    }


                                    //dr[k + 1] = "TOTAL";
                                    //dr11["TOTAL"] = _sum;
                                    dt.Rows.Add(dr11);
                                }

                                gvfinalcuttingreport.DataSource = dt;
                                for (int ks = 0; ks < gvfinalcuttingreport.Columns.Count - 1; ks++)
                                {
                                    gvfinalcuttingreport.Columns[ks].Width = 50;
                                }
                                gvfinalcuttingreport.Columns["TYPE"].Width = 90;


                                Common.gridcolor1(gvfinalcuttingreport);
                            }
                        }

                    }

                }
            }

        }
        public void gettablepocontrolchart()
        {
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamqty = new DataTable();
            BAL_booking bal = new BAL_booking();

            int i = 0;

            foreach (DataGridViewRow dr in gvhitwiseqty.Rows)
            {
                if (dr.Cells[0].Value != null)
                {
                    i = i + 1;
                    gvpocontrolchart.DataSource = null;


                }
            }
            if (i > 1)
            {

                if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))

                    foreach (DataGridViewRow dr in gvhitwiseqty.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            dr.Cells[0].Value = null;
                        }
                    }

            }
            else
            {
                DataTable dt = new DataTable();
                dt = new DataTable();

                foreach (DataGridViewRow drs in gvhitwiseqty.Rows)
                {
                    if (Convert.ToBoolean(drs.Cells[0].Value) == true)
                    {

                        lblmarkerid.Text = drs.Cells["markerid"].Value.ToString();

                        lblcolorname.Text = drs.Cells["color"].Value.ToString();
                        DataColumn dc1 = new DataColumn();
                        DataColumn dc2 = new DataColumn();
                        DataColumn dc3 = new DataColumn();
                        DataColumn dc31 = new DataColumn();
                        DataColumn dc32 = new DataColumn();
                        DataColumn dc321 = new DataColumn();

                        dt = new DataTable();
                        //BAL_booking bal = new BAL_booking();
                        //DataTable dtwaist = new DataTable();
                        //DataTable dtinseam = new DataTable();
                        DataTable dtinseamwiseqty = new DataTable();

                        dtwaist = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_waist", Convert.ToInt32(drs.Cells["markerid"].Value.ToString()), txtpono.Text.Trim(), lblcolorname.Text.Trim());
                        if (dtwaist.Rows.Count > 0)
                        {

                            dc1 = new DataColumn("SIZE", typeof(string));
                            dc32 = new DataColumn("TYPE", typeof(string));

                            dt.Columns.Add(dc1);
                            dt.Columns.Add(dc32);

                            for (int m = 0; m < dtwaist.Rows.Count; m++)
                            {
                                dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString().ToUpper(), typeof(string));

                                dt.Columns.Add(dc2);
                            }
                            dc31 = new DataColumn("TOTAL", typeof(string));

                            dt.Columns.Add(dc31);

                            gvpocontrolchart.DataSource = dt;

                            dtinseam = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_inseam", Convert.ToInt32(drs.Cells["markerid"].Value.ToString()), txtpono.Text.Trim(), lblcolorname.Text.Trim());

                            //END OF WAIST DISPLAYED
                            if (dtinseam.Rows.Count > 0)
                            {
                                for (int k1 = 0; k1 < dtinseam.Rows.Count; k1++)
                                {
                                    dtinseamwiseqty = bal.GETPACKINGLISTbyhitidandponoinseamANDCOLOR("getfinalqty_cuttingdept1", Convert.ToInt32(drs.Cells["markerid"].Value.ToString()), txtpono.Text.Trim(), dtinseam.Rows[k1]["inseam"].ToString(), lblcolorname.Text.Trim());


                                    Int32 _sum = 0;

                                    DataRow dr = dt.NewRow();
                                    dr[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {
                                        int m1 = 1;
                                        dr[1] = "ORDERQTY";

                                        for (m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvpocontrolchart.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                            dr[mx] = dtinseamwiseqty.Rows[m1 - 1]["totalorderqty"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["totalorderqty"].ToString());
                                        }
                                        //dr[m1 + 1] = _sum;

                                    }


                                    //dr[k + 1] = "TOTAL";
                                    dr["TOTAL"] = _sum;
                                    dt.Rows.Add(dr);

                                    gvpocontrolchart.DataSource = dt;
                                    DataRow dr1 = dt.NewRow();

                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    dr1[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        dr1[1] = "CUT_QTY";

                                        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvpocontrolchart.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            dr1[mx] = dtinseamwiseqty.Rows[m1 - 1]["totalcutqty"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["totalcutqty"].ToString());

                                        }
                                        //dr[m1 + 1] = _sum;

                                    }


                                    //dr[k + 1] = "TOTAL";
                                    dr1["TOTAL"] = _sum;
                                    dt.Rows.Add(dr1);

                                    DataRow dr111 = dt.NewRow();


                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    dr111[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        dr111[1] = "SHIPQTY";

                                        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvpocontrolchart.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            dr111[mx] = dtinseamwiseqty.Rows[m1 - 1]["SHIPQTY"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["SHIPQTY"].ToString());
                                        }
                                    }


                                    //dr[k + 1] = "TOTAL";
                                    dr111["TOTAL"] = _sum;
                                    dt.Rows.Add(dr111);

                                    DataRow dr1111 = dt.NewRow();

                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    dr1111[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        dr1111[1] = "BALANCEQTY";

                                        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvpocontrolchart.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            dr1111[mx] = dtinseamwiseqty.Rows[m1 - 1]["BALANCEQTY"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["BALANCEQTY"].ToString());
                                        }
                                    }


                                    //dr[k + 1] = "TOTAL";
                                    dr1111["TOTAL"] = _sum;
                                    dt.Rows.Add(dr1111);


                                    DataRow GOODS_PCS = dt.NewRow();


                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    GOODS_PCS[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        GOODS_PCS[1] = "GOODS_PCS";

                                        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvpocontrolchart.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            GOODS_PCS[mx] = dtinseamwiseqty.Rows[m1 - 1]["goodpcs"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["goodpcs"].ToString());
                                        }
                                    }


                                    //dr[k + 1] = "TOTAL";
                                    GOODS_PCS["TOTAL"] = _sum;
                                    dt.Rows.Add(GOODS_PCS);


                                    DataRow drgradA = dt.NewRow();


                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    drgradA[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        drgradA[1] = "GRADE_A";

                                        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvpocontrolchart.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            drgradA[mx] = dtinseamwiseqty.Rows[m1 - 1]["gradeA"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["gradeA"].ToString());
                                        }
                                    }


                                    //dr[k + 1] = "TOTAL";
                                    drgradA["TOTAL"] = _sum;
                                    dt.Rows.Add(drgradA);


                                    DataRow drgradb = dt.NewRow();


                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    drgradb[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        drgradb[1] = "GRADE_B";

                                        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvpocontrolchart.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            drgradb[mx] = dtinseamwiseqty.Rows[m1 - 1]["gradeB"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["gradeB"].ToString());
                                        }
                                    }


                                    //dr[k + 1] = "TOTAL";
                                    drgradb["TOTAL"] = _sum;
                                    dt.Rows.Add(drgradb);



                                    DataRow drgradC = dt.NewRow();


                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    drgradC[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        drgradC[1] = "GRADE_C";

                                        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvpocontrolchart.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            drgradC[mx] = dtinseamwiseqty.Rows[m1 - 1]["gradeC"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["gradeC"].ToString());
                                        }
                                    }


                                    //dr[k + 1] = "TOTAL";
                                    drgradC["TOTAL"] = _sum;
                                    dt.Rows.Add(drgradC);


                                    DataRow linedamange = dt.NewRow();


                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    linedamange[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        linedamange[1] = "LINE_DAMAGE";

                                        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvpocontrolchart.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            linedamange[mx] = dtinseamwiseqty.Rows[m1 - 1]["linedamange"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["linedamange"].ToString());
                                        }
                                    }


                                    //dr[k + 1] = "TOTAL";
                                    linedamange["TOTAL"] = _sum;
                                    dt.Rows.Add(linedamange);

                                    gvpocontrolchart.DataSource = dt;
                                    DataRow balancemissing = dt.NewRow();


                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    balancemissing[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        balancemissing[1] = "BALANCE_MISSING";

                                        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvpocontrolchart.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            balancemissing[mx] = dtinseamwiseqty.Rows[m1 - 1]["balancemissing"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["balancemissing"].ToString());
                                        }
                                    }


                                    //dr[k + 1] = "TOTAL";
                                    balancemissing["TOTAL"] = _sum;
                                    dt.Rows.Add(balancemissing);


                                }

                                gvpocontrolchart.DataSource = dt;
                                for (int ks = 0; ks < gvfinalcuttingreport.Columns.Count - 1; ks++)
                                {
                                    gvpocontrolchart.Columns[ks].Width = 50;
                                }
                                gvpocontrolchart.Columns["TYPE"].Width = 150;


                                Common.gridcolor1(gvpocontrolchart);
                            }
                        }

                    }

                }
            }
        }
        private void gvhitwiseqty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            gettableformatesize_SENDINGMAIL_finalcuttingreport_newformate();
            SHIPQTYLIST();
            gvpocontrolchart.DataSource = null;
            if (chkpocontrolchart.Checked == true)
            {
                gettablepocontrolchart();
            }

        }

        public void GETCELLVALUE_POCONTROLCHART()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            foreach (DataGridViewCell cell in gvpocontrolchart.SelectedCells)
            {
                string _INSEAM = gvpocontrolchart["SIZE", cell.RowIndex].Value.ToString();

                string _WAIST = (gvpocontrolchart.Columns[cell.ColumnIndex].HeaderText.Trim());

                string CELL_VAL = gvpocontrolchart.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();

                string ROW_TEXT = gvpocontrolchart["TYPE", cell.RowIndex].Value.ToString();
                DataTable dtgetid = new DataTable();
                BAL_booking bal = new BAL_booking();

                dtgetid = bal.updatepocontrolchart("getpartycuttingidbysize1", txtpono.Text.Trim(), _WAIST.ToUpper(), Convert.ToInt32(lblmarkerid.Text), _INSEAM.ToUpper(), lblcolorname.Text.Trim());
                if (dtgetid.Rows.Count > 0)
                {
                    Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
                    Int32 _goodpcs = 0;
                    Int32 _gradeA = 0;
                    Int32 _gradeB = 0;
                    Int32 _gradeC = 0;
                    Int32 _linedamange = 0;
                    Int32 _balancemissing = 0;
                    if (ROW_TEXT == "GOODS_PCS")
                    {
                        _goodpcs = Convert.ToInt32(CELL_VAL);
                        var getdetailsbyid = (from x in context.partywisecuttingdetails
                                              where x.partycuttingid == _partycuttingid
                                              select x).ToList();
                        if (getdetailsbyid.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pm in getdetailsbyid)
                            {
                                pm.goodpcs = _goodpcs;
                                context.SubmitChanges();
                            }
                        }

                    }
                    else if (ROW_TEXT == "GRADE_A")
                    {
                        _gradeA = Convert.ToInt32(CELL_VAL);
                        var getdetailsbyid = (from x in context.partywisecuttingdetails
                                              where x.partycuttingid == _partycuttingid
                                              select x).ToList();
                        if (getdetailsbyid.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pm in getdetailsbyid)
                            {
                                pm.gradeA = _gradeA;
                                context.SubmitChanges();
                            }
                        }
                    }
                    else if (ROW_TEXT == "GRADE_B")
                    {
                        _gradeB = Convert.ToInt32(CELL_VAL);
                        var getdetailsbyid = (from x in context.partywisecuttingdetails
                                              where x.partycuttingid == _partycuttingid
                                              select x).ToList();
                        if (getdetailsbyid.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pm in getdetailsbyid)
                            {
                                pm.gradeB = _gradeB;
                                context.SubmitChanges();
                            }
                        }
                    }
                    else if (ROW_TEXT == "LINE_DAMAGE")
                    {
                        _linedamange = Convert.ToInt32(CELL_VAL);
                        var getdetailsbyid = (from x in context.partywisecuttingdetails
                                              where x.partycuttingid == _partycuttingid
                                              select x).ToList();
                        if (getdetailsbyid.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pm in getdetailsbyid)
                            {
                                pm.linedamange = _linedamange;
                                context.SubmitChanges();
                            }
                        }
                    }
                    else if (ROW_TEXT == "GRADE_C")
                    {
                        _gradeC = Convert.ToInt32(CELL_VAL);
                        var getdetailsbyid = (from x in context.partywisecuttingdetails
                                              where x.partycuttingid == _partycuttingid
                                              select x).ToList();
                        if (getdetailsbyid.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pm in getdetailsbyid)
                            {
                                pm.gradeC = _gradeC;
                                context.SubmitChanges();
                            }
                        }
                    }
                    else if (ROW_TEXT == "BALANCE_MISSING")
                    {
                        _balancemissing = Convert.ToInt32(CELL_VAL);
                        var getdetailsbyid = (from x in context.partywisecuttingdetails
                                              where x.partycuttingid == _partycuttingid
                                              select x).ToList();
                        if (getdetailsbyid.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pm in getdetailsbyid)
                            {
                                pm.balancemissing = _balancemissing;
                                context.SubmitChanges();
                            }
                        }
                    }
                }

            }

            MessageBox.Show("PO CONTROL CHART UPDATED");

        }
        public bool VALIDATION_CHECK()
        {
            bool flag = false;
            try
            {

                foreach (DataGridViewCell cell in gvfinalcuttingreport.SelectedCells)
                {
                    string size = gvfinalcuttingreport["SIZE", cell.RowIndex].Value.ToString();

                    string SIZE1 = (gvfinalcuttingreport.Columns[cell.ColumnIndex].HeaderText.Trim());

                    string VAL = gvfinalcuttingreport.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();
                    string cVAL = gvfinalcuttingreport.Rows[cell.RowIndex - 1].Cells[cell.ColumnIndex].Value.ToString();
                    if (Convert.ToInt32(VAL) <= Convert.ToInt32(cVAL))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        MessageBox.Show("NOT ALLOWED TO SHIP MORE THEN CUT QTY ,PLEASE CHECK COLUMNS " + "WAIST : " + SIZE1 + " INSEAM  : " + size + " VALUE : " + VAL);
                        break;
                    }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        public void GETCELLVALUE()
        {
            if (VALIDATION_CHECK().Equals(true))
            {
                foreach (DataGridViewCell cell in gvfinalcuttingreport.SelectedCells)
                {
                    string size = gvfinalcuttingreport["SIZE", cell.RowIndex].Value.ToString();

                    string SIZE1 = (gvfinalcuttingreport.Columns[cell.ColumnIndex].HeaderText.Trim());

                    string VAL = gvfinalcuttingreport.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();
                    string cVAL = gvfinalcuttingreport.Rows[cell.RowIndex - 1].Cells[cell.ColumnIndex].Value.ToString();

                    DataTable dtgetid = new DataTable();
                    BAL_booking bal = new BAL_booking();

                    dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpono.Text.Trim(), SIZE1.ToUpper(), Convert.ToInt32(lblmarkerid.Text), size.ToUpper(), lblcolorname.Text.Trim());

                    Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
                    bal.updateshipqty("updateshipqty", Convert.ToInt32(VAL), _partycuttingid);


                    //MessageBox.Show("size: " + SIZE1 + "val " + VAL + "cutqty " + cVAL + "ID : " + _partycuttingid);

                    //ls.Add((dataGridView1.Columns[cell.ColumnIndex].HeaderText.Trim() + "" + size));
                    //ls1.Add(dataGridView1.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString());

                }
            }

        }
        private void btnsearchpono_Click(object sender, EventArgs e)
        {
            //search button 


            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt1 = new DataTable();
            dt1 = null;
            if (txtpono.Text != "")
            {
                gvhitwiseqty.DataSource = null;
                dt = bal.IU_cuttingdept("newmaindetails1_updatepk", Convert.ToInt32(txtpono.Text));

                if (dt.Rows.Count > 0)
                {
                    // getlayno(_pono, Convert.ToInt32(lblhitid.Text));
                    gvhitwiseqty.DataSource = dt;

                }
            }
            Common.gridcolor1(gvhitwiseqty);


        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearchpono.PerformClick();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GETCELLVALUE();
            //gettableformatesize_SENDINGMAIL_finalcuttingreport_newformate();
            SHIPQTYLIST();

        }

        private void SHIPQTYLIST()
        {
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamqty = new DataTable();
            BAL_booking bal = new BAL_booking();




            int i = 0;

            foreach (DataGridViewRow dr in gvhitwiseqty.Rows)
            {
                if (dr.Cells[0].Value != null)
                {
                    i = i + 1;
                    gvshipqty.DataSource = null;


                }
            }
            if (i > 1)
            {

                if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))

                    foreach (DataGridViewRow dr in gvhitwiseqty.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            dr.Cells[0].Value = null;
                        }
                    }

            }
            else
            {
                DataTable dt = new DataTable();
                dt = new DataTable();

                foreach (DataGridViewRow drs in gvhitwiseqty.Rows)
                {
                    if (Convert.ToBoolean(drs.Cells[0].Value) == true)
                    {

                        lblmarkerid.Text = drs.Cells["markerid"].Value.ToString();

                        lblcolorname.Text = drs.Cells["color"].Value.ToString();
                        DataColumn dc1 = new DataColumn();
                        DataColumn dc2 = new DataColumn();
                        DataColumn dc3 = new DataColumn();
                        DataColumn dc31 = new DataColumn();
                        DataColumn dc32 = new DataColumn();
                        DataColumn dc321 = new DataColumn();

                        dt = new DataTable();
                        //BAL_booking bal = new BAL_booking();
                        //DataTable dtwaist = new DataTable();
                        //DataTable dtinseam = new DataTable();
                        DataTable dtinseamwiseqty = new DataTable();

                        dtwaist = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_waist", Convert.ToInt32(drs.Cells["markerid"].Value.ToString()), txtpono.Text.Trim(), lblcolorname.Text.Trim());
                        if (dtwaist.Rows.Count > 0)
                        {

                            dc1 = new DataColumn("SIZE", typeof(string));
                            dc32 = new DataColumn("TYPE", typeof(string));

                            dt.Columns.Add(dc1);
                            dt.Columns.Add(dc32);

                            for (int m = 0; m < dtwaist.Rows.Count; m++)
                            {
                                dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString().ToUpper(), typeof(string));

                                dt.Columns.Add(dc2);
                            }
                            dc31 = new DataColumn("TOTAL", typeof(string));

                            dt.Columns.Add(dc31);

                            gvshipqty.DataSource = dt;

                            dtinseam = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_inseam", Convert.ToInt32(drs.Cells["markerid"].Value.ToString()), txtpono.Text.Trim(), lblcolorname.Text.Trim());

                            //END OF WAIST DISPLAYED
                            if (dtinseam.Rows.Count > 0)
                            {
                                for (int k1 = 0; k1 < dtinseam.Rows.Count; k1++)
                                {
                                    dtinseamwiseqty = bal.GETPACKINGLISTbyhitidandponoinseamANDCOLOR("getfinalqty_cuttingdept1", Convert.ToInt32(drs.Cells["markerid"].Value.ToString()), txtpono.Text.Trim(), dtinseam.Rows[k1]["inseam"].ToString(), lblcolorname.Text.Trim());


                                    Int32 _sum = 0;

                                    DataRow dr = dt.NewRow();
                                    dr[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {
                                        int m1 = 1;
                                        dr[1] = "ORDERQTY";

                                        for (m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvshipqty.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                            dr[mx] = dtinseamwiseqty.Rows[m1 - 1]["totalorderqty"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["totalorderqty"].ToString());
                                        }
                                        //dr[m1 + 1] = _sum;

                                    }


                                    //dr[k + 1] = "TOTAL";
                                    dr["TOTAL"] = _sum;
                                    dt.Rows.Add(dr);

                                    gvshipqty.DataSource = dt;
                                    DataRow dr1 = dt.NewRow();

                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    dr1[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        dr1[1] = "CUT QTY";

                                        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvshipqty.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            dr1[mx] = dtinseamwiseqty.Rows[m1 - 1]["totalcutqty"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["totalcutqty"].ToString());

                                        }
                                        //dr[m1 + 1] = _sum;

                                    }


                                    //dr[k + 1] = "TOTAL";
                                    dr1["TOTAL"] = _sum;
                                    dt.Rows.Add(dr1);

                                    DataRow dr111 = dt.NewRow();


                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    dr111[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        dr111[1] = "SHIPQTY";

                                        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvshipqty.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            dr111[mx] = dtinseamwiseqty.Rows[m1 - 1]["SHIPQTY"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["SHIPQTY"].ToString());
                                        }
                                    }


                                    //dr[k + 1] = "TOTAL";
                                    dr111["TOTAL"] = _sum;
                                    dt.Rows.Add(dr111);

                                    DataRow dr11 = dt.NewRow();


                                    _sum = 0;

                                    //dr[0] = inseamwiseqty[k].inseam;
                                    dr11[0] = dtinseam.Rows[k1]["inseam"].ToString();
                                    if (dtinseamwiseqty.Rows.Count > 0)
                                    {

                                        dr11[1] = "BALANCEQTY";

                                        for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                                        {
                                            int mx = 0;
                                            mx = gvshipqty.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                            dr11[mx] = dtinseamwiseqty.Rows[m1 - 1]["BALANCEQTY"].ToString();
                                            //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                            //dr[mx + 1] = _totalinseamwiseqty;
                                            _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["BALANCEQTY"].ToString());
                                        }
                                    }


                                    //dr[k + 1] = "TOTAL";
                                    dr11["TOTAL"] = _sum;
                                    dt.Rows.Add(dr11);
                                }

                                gvshipqty.DataSource = dt;
                                for (int ks = 0; ks < gvfinalcuttingreport.Columns.Count - 1; ks++)
                                {
                                    gvshipqty.Columns[ks].Width = 50;
                                }
                                gvshipqty.Columns["TYPE"].Width = 90;


                                Common.gridcolor1(gvshipqty);
                            }
                        }

                    }

                }
            }
        }

        private void gvfinalcuttingreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void gvshipqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void chkpocontrolchart_CheckedChanged(object sender, EventArgs e)
        {
            gvpocontrolchart.DataSource = null;
            if (chkpocontrolchart.Checked == true)
            {
                gettablepocontrolchart();
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void gvpocontrolchart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            string _val = this.gvpocontrolchart[e.ColumnIndex, e.RowIndex].Value.ToString();

            //string _inseam = this.gvpocontrolchart.Rows[e.RowIndex].Cells[e.RowIndex].Value.ToString();
            string _inseam = this.gvpocontrolchart.CurrentRow.Cells[0].Value.ToString();
            string _waist = (gvpocontrolchart.Columns[e.ColumnIndex].HeaderText.Trim().ToString());


            string size = gvpocontrolchart["SIZE", e.RowIndex].Value.ToString();

            string SIZE1 = (gvpocontrolchart.Columns[e.ColumnIndex].HeaderText.Trim());

            //string VAL = gvpocontrolchart.Rows[e.RowIndex - 2].Cells[e.ColumnIndex].Value.ToString(); //= gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
            //string cVAL = gvpocontrolchart.Rows[e.RowIndex - 1].Cells[e.ColumnIndex].Value.ToString();

            int i = 0;
            Int32 _INDEX = this.gvpocontrolchart.CurrentRow.Index;

            string X = gvpocontrolchart["TYPE", _INDEX].Value.ToString();
            //MessageBox.Show(gvpocontrolchart["TYPE", e.RowIndex + 1].Value.ToString());

            if (X == "GOODS_PCS")
            {
                string VAL = gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                string cVAL = gvpocontrolchart.Rows[e.RowIndex - 1].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodpcs = gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString(); //gvpocontrolchart.Rows[gvpocontrolchart.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString();

                string _getgoodA = gvpocontrolchart.Rows[_INDEX + 1].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodb = gvpocontrolchart.Rows[_INDEX + 1].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodc = gvpocontrolchart.Rows[_INDEX + 1].Cells[e.ColumnIndex].Value.ToString();
                string _linedamage = gvpocontrolchart.Rows[_INDEX + 1].Cells[e.ColumnIndex].Value.ToString();
                _INDEX = _INDEX + 5;

                try
                {


                    Int32 _balanceqty = 0;
                    _balanceqty = (Convert.ToInt32(cVAL)) - (Convert.ToInt32(_getgoodpcs) - Convert.ToInt32(_getgoodA) - Convert.ToInt32(_getgoodb) - Convert.ToInt32(_getgoodc) - Convert.ToInt32(_linedamage));
                    if (_balanceqty >= 0)
                    {
                        gvpocontrolchart.Rows[_INDEX].Cells[e.ColumnIndex].Value = _balanceqty.ToString();

                    }
                    else
                    {
                        MessageBox.Show("NOT ALLOWED TO MENTION QTY ! PLZ CHECK BALANCE MISSING QTY .", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = "0";
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


            }
            else if (X == "GRADE_A")
            {
                string VAL = gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();

                string cVAL = gvpocontrolchart.Rows[e.RowIndex - 2].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodpcs = gvpocontrolchart.Rows[e.RowIndex - 1].Cells[e.ColumnIndex].Value.ToString(); //gvpocontrolchart.Rows[gvpocontrolchart.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString();

                string _getgoodA = gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodb = gvpocontrolchart.Rows[e.RowIndex + (1)].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodc = gvpocontrolchart.Rows[e.RowIndex + (1)].Cells[e.ColumnIndex].Value.ToString();
                string _linedamage = gvpocontrolchart.Rows[e.RowIndex + (1)].Cells[e.ColumnIndex].Value.ToString();
                _INDEX = _INDEX + 4;
                try
                {
                    Int32 _balanceqty = 0;
                    _balanceqty = (Convert.ToInt32(cVAL)) - (Convert.ToInt32(_getgoodpcs) + Convert.ToInt32(_getgoodA) - Convert.ToInt32(_getgoodb) - Convert.ToInt32(_getgoodc) - Convert.ToInt32(_linedamage));
                    if (_balanceqty >= 0)
                    {
                        gvpocontrolchart.Rows[(_INDEX)].Cells[e.ColumnIndex].Value = _balanceqty.ToString();

                    }
                    else
                    {
                        MessageBox.Show("NOT ALLOWED TO MENTION QTY ! PLZ CHECK BALANCE MISSING QTY .", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = "0";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


            }

            else if (X == "GRADE_B")
            {
                string VAL = gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();

                string cVAL = gvpocontrolchart.Rows[e.RowIndex - 3].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodpcs = gvpocontrolchart.Rows[e.RowIndex - 2].Cells[e.ColumnIndex].Value.ToString(); //gvpocontrolchart.Rows[gvpocontrolchart.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString();

                string _getgoodA = gvpocontrolchart.Rows[e.RowIndex - 1].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodb = gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodc = gvpocontrolchart.Rows[e.RowIndex + 1].Cells[e.ColumnIndex].Value.ToString();
                string _linedamage = gvpocontrolchart.Rows[e.RowIndex + 1].Cells[e.ColumnIndex].Value.ToString();
                _INDEX = _INDEX + 3;
                try
                {
                    Int32 _balanceqty = 0;
                    _balanceqty = (Convert.ToInt32(cVAL)) - (Convert.ToInt32(_getgoodpcs) + Convert.ToInt32(_getgoodA) + Convert.ToInt32(_getgoodb) - Convert.ToInt32(_getgoodc) - Convert.ToInt32(_linedamage));
                    if (_balanceqty >= 0)
                    {
                        //gvpocontrolchart.Rows[(_INDEX - 3)].Cells[e.ColumnIndex].Value = _balanceqty.ToString();
                        gvpocontrolchart.Rows[(_INDEX)].Cells[e.ColumnIndex].Value = _balanceqty.ToString();
                    }
                    else
                    {
                        MessageBox.Show("NOT ALLOWED TO MENTION QTY ! PLZ CHECK BALANCE MISSING QTY .", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = "0";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


            }


            else if (X == "GRADE_C")
            {
                string VAL = gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();

                string cVAL = gvpocontrolchart.Rows[e.RowIndex - 4].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodpcs = gvpocontrolchart.Rows[e.RowIndex - 3].Cells[e.ColumnIndex].Value.ToString(); //gvpocontrolchart.Rows[gvpocontrolchart.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString();

                string _getgoodA = gvpocontrolchart.Rows[e.RowIndex - 2].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodb = gvpocontrolchart.Rows[e.RowIndex - 1].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodc = gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                string _linedamage = gvpocontrolchart.Rows[e.RowIndex + 1].Cells[e.ColumnIndex].Value.ToString();
                _INDEX = _INDEX + 2;
                try
                {
                    Int32 _balanceqty = 0;
                    _balanceqty = (Convert.ToInt32(cVAL)) - (Convert.ToInt32(_getgoodpcs) + Convert.ToInt32(_getgoodA) + Convert.ToInt32(_getgoodb) + Convert.ToInt32(_getgoodc) - Convert.ToInt32(_linedamage));
                    if (_balanceqty >= 0)
                    {
                        //gvpocontrolchart.Rows[(_INDEX - 5)].Cells[e.ColumnIndex].Value = _balanceqty.ToString();
                        gvpocontrolchart.Rows[(_INDEX)].Cells[e.ColumnIndex].Value = _balanceqty.ToString();
                    }
                    else
                    {
                        MessageBox.Show("NOT ALLOWED TO MENTION QTY ! PLZ CHECK BALANCE MISSING QTY .", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = "0";
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


            }
            else if (X == "LINE_DAMAGE")
            {
                string VAL = gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();

                string cVAL = gvpocontrolchart.Rows[e.RowIndex - 5].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodpcs = gvpocontrolchart.Rows[e.RowIndex - 4].Cells[e.ColumnIndex].Value.ToString(); //gvpocontrolchart.Rows[gvpocontrolchart.CurrentRow.Index].Cells[e.ColumnIndex].Value.ToString();

                string _getgoodA = gvpocontrolchart.Rows[e.RowIndex - 3].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodb = gvpocontrolchart.Rows[e.RowIndex - 2].Cells[e.ColumnIndex].Value.ToString();
                string _getgoodc = gvpocontrolchart.Rows[e.RowIndex - 1].Cells[e.ColumnIndex].Value.ToString();
                string _linedamage = gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                _INDEX = _INDEX + 1;
                try
                {

                    Int32 _balanceqty = 0;
                    _balanceqty = (Convert.ToInt32(cVAL)) - (Convert.ToInt32(_getgoodpcs) + Convert.ToInt32(_getgoodA) + Convert.ToInt32(_getgoodb) + Convert.ToInt32(_getgoodc) + Convert.ToInt32(_linedamage));
                    if (_balanceqty >= 0)
                    {
                        //gvpocontrolchart.Rows[(_INDEX - 7)].Cells[e.ColumnIndex].Value = _balanceqty.ToString();
                        gvpocontrolchart.Rows[(_INDEX)].Cells[e.ColumnIndex].Value = _balanceqty.ToString();
                    }
                    else
                    {
                        MessageBox.Show("NOT ALLOWED TO MENTION QTY ! PLZ CHECK BALANCE MISSING QTY .", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        gvpocontrolchart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = "0";
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


            }
            //LINE_DAMAGE

        }

        private void gvpocontrolchart_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void gvpocontrolchart_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvpocontrolchart.Rows[e.RowIndex];


            if (tblrow.Cells[1].Value.ToString().ToUpper() == "BALANCE_MISSING")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Aqua;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                tblrow.Cells[1].ReadOnly = true;
                //tblrow.Cells[e.RowIndex].ReadOnly = true;
                tblrow.ReadOnly = true;
            }
            else if (tblrow.Cells[1].Value.ToString().ToUpper() == "SHIPQTY")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.White;
                tblrow.Cells[1].ReadOnly = true;
                //tblrow.Cells[e.RowIndex].ReadOnly = true;
                tblrow.ReadOnly = true;
            }
            else if (tblrow.Cells[1].Value.ToString().ToUpper() == "CUT_QTY")
            {
                tblrow.DefaultCellStyle.BackColor = Color.YellowGreen;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                tblrow.Cells[1].ReadOnly = true;
                //tblrow.Cells[e.RowIndex].ReadOnly = true;
                tblrow.ReadOnly = true;
            }
            else if (tblrow.Cells[1].Value.ToString().ToUpper() == "ORDERQTY")
            {
                tblrow.DefaultCellStyle.BackColor = Color.BurlyWood;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                tblrow.Cells[1].ReadOnly = true;
                //tblrow.Cells[e.RowIndex].ReadOnly = true;
                tblrow.ReadOnly = true;
            }
            else if (tblrow.Cells[1].Value.ToString().ToUpper() == "BALANCEQTY")
            {
                tblrow.DefaultCellStyle.BackColor = Color.RosyBrown;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                tblrow.Cells[1].ReadOnly = true;
                //tblrow.Cells[e.RowIndex].ReadOnly = true;
                tblrow.ReadOnly = true;
            }


            //gvbomorderlist.Rows[e.RowIndex].Cells[16].Style.ForeColor = Color.Blue;
            //gvbomorderlist.Rows[e.RowIndex].Cells[16].Style.BackColor = Color.BurlyWood;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GETCELLVALUE_POCONTROLCHART();
        }

        private void gvshipqty_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            

        }

        private void gvfinalcuttingreport_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {

                Int32 _balanceqty = 0;
                Int32 _SHIPQTY = 0;
                Int32 _INDEX = this.gvfinalcuttingreport.CurrentRow.Index;

                _balanceqty = Convert.ToInt32(gvfinalcuttingreport.Rows[_INDEX - 1].Cells[e.ColumnIndex].Value.ToString());
                _SHIPQTY = Convert.ToInt32(gvfinalcuttingreport.Rows[_INDEX].Cells[e.ColumnIndex].Value.ToString());

                if (_balanceqty >= _SHIPQTY)
                {
                    gvfinalcuttingreport.Rows[_INDEX].Cells[e.ColumnIndex].Value = _balanceqty.ToString();

                }
                else
                {
                    MessageBox.Show("NOT ALLOWED TO MENTION SHIP QTY ! PLZ CHECK CUT_QTY .", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    gvfinalcuttingreport.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = "0";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void PACKINGLISTFORMAT_Load(object sender, EventArgs e)
        {

        }

    }
}
