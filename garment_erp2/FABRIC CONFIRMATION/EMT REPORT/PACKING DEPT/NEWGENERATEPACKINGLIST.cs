using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Net.Mail;

namespace garment_erp2.PACKING_DEPT
{
    public partial class NEWGENERATEPACKINGLIST : Form
    {
        List<string> ls = new List<string>();
        List<string> ls1 = new List<string>();
        List<string> lsratio = new List<string>();
        Int32 _startincartno1 = 0;
        Int32 _endingcartno1 = 0;
        Int32 _tsize = 0;
        Int32 _tsizeqty = 0;
        Int32 _tcrtn = 0;
        Int32 _eachsizeqty = 0;
        Int32 _unibox = 0;
        Int32 _csizeqty = 0;
        DataTable dtplpklist = new DataTable();
        DataTable dtfnlpklist = new DataTable();
        DataTable readytoshipqtyexporttoexcel = new DataTable();
        public NEWGENERATEPACKINGLIST()
        {
            InitializeComponent();

            gvratio.ColumnCount = 5;
            gvratio.Columns[0].HeaderText = "SIZE";
            gvratio.Columns[1].HeaderText = "RATIO";
            gvratio.Columns[2].HeaderText = "QTY REQ.";
            gvratio.Columns[3].HeaderText = "NO OF CTN";
            gvratio.Columns[4].HeaderText = "BAL QTY";

        }
        private void okButton_Click(object sender, EventArgs e)
        {

        }

        public void TableFormate()
        {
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

            dtwaist = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_waist", Convert.ToInt32(lblasoshitid.Text), txtpo_marker.Text.Trim(), lblcolorname.Text.Trim());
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

                GVSIZEWISESUMMARY.DataSource = dt;

                dtinseam = bal.GETPACKINGLISTbyhitidandponoinseam("getfinalqty_cuttingdept_inseam", Convert.ToInt32(lblasoshitid.Text), txtpo_marker.Text.Trim(), lblcolorname.Text.Trim());

                //END OF WAIST DISPLAYED
                if (dtinseam.Rows.Count > 0)
                {
                    for (int k1 = 0; k1 < dtinseam.Rows.Count; k1++)
                    {
                        dtinseamwiseqty = bal.TABLEFORMATE_PCKINGLIST("TABLEFORMATE_PCKINGLIST", (txtpo_marker.Text), lblcolorname.Text.Trim(), dtinseam.Rows[k1]["inseam"].ToString(), Convert.ToInt32(lblasoshitid.Text));


                        Int32 _sum = 0;

                        DataRow dr = dt.NewRow();
                        dr[0] = dtinseam.Rows[k1]["inseam"].ToString();
                        if (dtinseamwiseqty.Rows.Count > 0)
                        {
                            int m1 = 1;
                            dr[1] = "FINAL QTY";

                            for (m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = GVSIZEWISESUMMARY.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                dr[mx] = dtinseamwiseqty.Rows[m1 - 1]["fnlqty"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["fnlqty"].ToString());
                            }
                            //dr[m1 + 1] = _sum;

                        }


                        //dr[k + 1] = "TOTAL";
                        dr["TOTAL"] = _sum;
                        dt.Rows.Add(dr);

                        GVSIZEWISESUMMARY.DataSource = dt;
                        DataRow dr1 = dt.NewRow();

                        _sum = 0;

                        //dr[0] = inseamwiseqty[k].inseam;
                        dr1[0] = dtinseam.Rows[k1]["inseam"].ToString();
                        if (dtinseamwiseqty.Rows.Count > 0)
                        {

                            dr1[1] = "PACKED QTY";

                            for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = GVSIZEWISESUMMARY.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                dr1[mx] = dtinseamwiseqty.Rows[m1 - 1]["pckedqty"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["pckedqty"].ToString());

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

                            dr11[1] = "[+/-]";

                            for (int m1 = 1; m1 <= dtinseamwiseqty.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = GVSIZEWISESUMMARY.Columns[dtinseamwiseqty.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                dr11[mx] = dtinseamwiseqty.Rows[m1 - 1]["balqty"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(dtinseamwiseqty.Rows[m1 - 1]["balqty"].ToString());
                            }
                        }

                        //dr[k + 1] = "TOTAL";
                        dr11["TOTAL"] = _sum;
                        dt.Rows.Add(dr11);
                    }

                    GVSIZEWISESUMMARY.DataSource = dt;
                    //final = dt;
                    for (int ks = 0; ks < GVSIZEWISESUMMARY.Columns.Count - 1; ks++)
                    {
                        GVSIZEWISESUMMARY.Columns[ks].Width = 50;
                    }
                    GVSIZEWISESUMMARY.Columns["TYPE"].Width = 90;
                    Common.gridcolor1(GVSIZEWISESUMMARY);
                }
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            ////create packing list


            string _pktype = string.Empty;
            getcartnolatest();
            if (rbtcarton.Checked == true)
            {
                _pktype = rbtcarton.Text.Trim().ToUpper();
            }
            else if (rbthanging.Checked == true)
            {
                _pktype = rbthanging.Text.Trim().ToUpper();
            }
            else if (rbtloop.Checked == true)
            {
                _pktype = rbtloop.Text.Trim().ToUpper();
            }

            if (checkBox1.Checked == false)
            {
                if (CHKMIXCRTN.Checked == true)
                {
                    App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                    DataTable dtinseamqty = new DataTable();
                    ls.Clear(); ls1.Clear();
                    DataTable dtwaist = new DataTable();
                    BAL_booking bal = new BAL_booking();
                    DataTable dtinseam = new DataTable();
                    string _cartondigit = string.Empty;
                    if (rbtwaist.Checked == true)
                    {
                        DataTable dtallwaist = new DataTable();
                        dtallwaist = bal.getwaisthitwiseanddeleverywise_waist_mixcrtn("getwaisthitwiseanddeleverywise", Convert.ToInt32(lblasoshitid.Text), lblcolorname.Text.Trim());

                        for (int w = 0; w < dtallwaist.Rows.Count; w++)
                        {
                            _startincartno1 = _endingcartno1 + 1;
                            _endingcartno1 = _endingcartno1 + 1;
                            Int32 _start = _startincartno1;
                            Int32 _end = 0;

                            DataTable dtwaistqtymixctn = new DataTable();
                            dtwaistqtymixctn = bal.getwaisthitwiseanddeleverywise_waist_mixcrtn1("getwaisthitwiseanddeleverywise_waist_mixcrtn1", Convert.ToInt32(lblasoshitid.Text), dtallwaist.Rows[w]["waist"].ToString(), lblcolorname.Text.Trim());
                            Int32 _unitinbox = 0;

                            for (int w1 = 0; w1 < dtwaistqtymixctn.Rows.Count; w1++)
                            {
                                _unitinbox = Convert.ToInt32(dtwaistqtymixctn.Rows[w1]["totalbalfinalqty"].ToString());
                                App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                                {

                                    cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                                    size = dtwaistqtymixctn.Rows[w1]["size"].ToString(),
                                    tempshiftqty = Convert.ToInt32(dtwaistqtymixctn.Rows[w1]["totalbalfinalqty"].ToString()),
                                    unitperbox = Convert.ToInt32(_unitinbox),
                                    cartonfrom = _startincartno1,
                                    cartonto = _endingcartno1,
                                    packtype = _pktype,
                                    partycuttingid = Convert.ToInt32(dtwaistqtymixctn.Rows[w1]["partycuttingid"].ToString()),
                                    invoiceno = null,
                                    waist = dtwaistqtymixctn.Rows[w1]["waist"].ToString(),
                                    inseam = dtwaistqtymixctn.Rows[w1]["inseam"].ToString(),
                                    //balancepackqty = _balqty,
                                    hitid = Convert.ToInt32(LBLHITID.Text),
                                    pono = Convert.ToInt32(txtpo_marker.Text),
                                    poid = Convert.ToInt32(lblpoid.Text),
                                    markerid = Convert.ToInt32(lblasoshitid.Text),
                                    actualshiftqty = 0,
                                    cartondigit = _startincartno1.ToString(),
                                };

                                context.packingitemlists.InsertOnSubmit(pk);
                                context.SubmitChanges();
                                var updatedigit = (from x in context.packingitemlists
                                                   where x.pkitemid == pk.pkitemid
                                                   select x).ToList();
                                if (updatedigit.Count() > 0)
                                {
                                    //Int32 _start = 0;
                                    //Int32 _end = 0;
                                    //Int32 _val = 0;
                                    _end = Convert.ToInt32(updatedigit[0].cartonto);
                                    _start = Convert.ToInt32(updatedigit[0].cartonfrom);
                                    for (int x = _start; x <= _end; x++)
                                    {
                                        if (x == _start)
                                        {
                                            _cartondigit = Convert.ToString(_start);
                                            App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                                            {
                                                isactive = true,
                                                number = x,
                                                pkitemid = pk.pkitemid,
                                                status = "PACKING PROCESS",
                                                qty = Convert.ToInt32(dtwaistqtymixctn.Rows[w1]["totalbalfinalqty"].ToString()),

                                            };
                                            context.packingitemlistnumbers.InsertOnSubmit(n);
                                            context.SubmitChanges();

                                        }
                                        else
                                        {
                                            _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(x));
                                            App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                                            {
                                                isactive = true,
                                                number = x,
                                                pkitemid = pk.pkitemid,
                                                status = "PACKING PROCESS",
                                                qty = Convert.ToInt32(dtwaistqtymixctn.Rows[w1]["totalbalfinalqty"].ToString()),


                                            };
                                            context.packingitemlistnumbers.InsertOnSubmit(n);
                                            context.SubmitChanges();


                                        }

                                    }
                                    foreach (App_Code.packingitemlist pkm in updatedigit)
                                    {
                                        pkm.cartondigit = _cartondigit;
                                        context.SubmitChanges();
                                    }
                                }


                                var update = (from x in context.partywisecuttingdetails
                                              where x.partycuttingid == Convert.ToInt32(dtwaistqtymixctn.Rows[w1]["partycuttingid"].ToString())
                                              select x).ToList();
                                if (update.Count() > 0)
                                {
                                    foreach (App_Code.partywisecuttingdetail pk1 in update)
                                    {
                                        //pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(dtwaistqtymixctn.Rows[w1]["totalbalfinalqty"].ToString());
                                        pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(dtwaistqtymixctn.Rows[w1]["totalbalfinalqty"].ToString());
                                        context.SubmitChanges();
                                    }
                                }


                            }

                        }

                    }
                    else if (rbtmixinseam.Checked == true)
                    {
                        DataTable dtallinseam = new DataTable();
                        dtallinseam = bal.GETPACKINGLISTbyhitid("getinseamhitwiseanddeleverywise", Convert.ToInt32(lblasoshitid.Text));
                        //dtallwaist = bal.getwaisthitwiseanddeleverywise_waist_mixcrtn("getwaisthitwiseanddeleverywise", Convert.ToInt32(lblasoshitid.Text), lblcolorname.Text.Trim());

                        for (int w = 0; w < dtallinseam.Rows.Count; w++)
                        {
                            _startincartno1 = _endingcartno1 + 1;
                            _endingcartno1 = _endingcartno1 + 1;
                            Int32 _start = _startincartno1;
                            Int32 _end = 0;
                            Int32 _unitinbox = 0;


                            DataTable dtinseamqtymixctn = new DataTable();
                            //dtinseamqtymixctn = bal.getwaisthitwiseanddeleverywise_waist_mixcrtn1("getwaisthitwiseanddeleverywise_inseam_mixcrtn", Convert.ToInt32(lblasoshitid.Text), lblcolorname.Text.Trim());
                            dtinseamqtymixctn = bal.getwaisthitwiseanddeleverywise_waist_mixcrtn1("getwaisthitwiseanddeleverywise_inseam_mixcrtn", Convert.ToInt32(lblasoshitid.Text), dtallinseam.Rows[w]["inseam"].ToString(), lblcolorname.Text.Trim());

                            for (int w1 = 0; w1 < dtinseamqtymixctn.Rows.Count; w1++)
                            {
                                _unitinbox = Convert.ToInt32(dtinseamqtymixctn.Rows[w1]["totalbalfinalqty"].ToString());

                                App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                                {
                                    cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                                    size = dtinseamqtymixctn.Rows[w1]["size"].ToString(),
                                    tempshiftqty = Convert.ToInt32(dtinseamqtymixctn.Rows[w1]["totalbalfinalqty"].ToString()),
                                    unitperbox = Convert.ToInt32(_unitinbox),
                                    cartonfrom = _startincartno1,
                                    cartonto = _endingcartno1,
                                    packtype = _pktype,
                                    partycuttingid = Convert.ToInt32(dtinseamqtymixctn.Rows[w1]["partycuttingid"].ToString()),
                                    invoiceno = null,
                                    waist = dtinseamqtymixctn.Rows[w1]["waist"].ToString(),
                                    inseam = dtinseamqtymixctn.Rows[w1]["inseam"].ToString(),
                                    //balancepackqty = _balqty,
                                    hitid = Convert.ToInt32(LBLHITID.Text),
                                    pono = Convert.ToInt32(txtpo_marker.Text),
                                    poid = Convert.ToInt32(lblpoid.Text),
                                    markerid = Convert.ToInt32(lblasoshitid.Text),
                                    actualshiftqty = 0,
                                    cartondigit = _startincartno1.ToString(),
                                };

                                context.packingitemlists.InsertOnSubmit(pk);
                                context.SubmitChanges();
                                var updatedigit = (from x in context.packingitemlists
                                                   where x.pkitemid == pk.pkitemid
                                                   select x).ToList();
                                if (updatedigit.Count() > 0)
                                {
                                    //Int32 _start = 0;
                                    //Int32 _end = 0;
                                    //Int32 _val = 0;
                                    _end = Convert.ToInt32(updatedigit[0].cartonto);
                                    _start = Convert.ToInt32(updatedigit[0].cartonfrom);
                                    for (int x = _start; x <= _end; x++)
                                    {

                                        if (x == _start)
                                        {

                                            _cartondigit = Convert.ToString(_start);
                                            App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                                            {
                                                isactive = true,
                                                number = x,
                                                pkitemid = pk.pkitemid,
                                                status = "PACKING PROCESS",
                                                qty = Convert.ToInt32(dtinseamqtymixctn.Rows[w1]["totalbalfinalqty"].ToString()),

                                            };
                                            context.packingitemlistnumbers.InsertOnSubmit(n);
                                            context.SubmitChanges();

                                        }
                                        else
                                        {
                                            _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(x));
                                            App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                                            {
                                                isactive = true,
                                                number = x,
                                                pkitemid = pk.pkitemid,
                                                status = "PACKING PROCESS",
                                                qty = Convert.ToInt32(dtinseamqtymixctn.Rows[w1]["totalbalfinalqty"].ToString()),


                                            };
                                            context.packingitemlistnumbers.InsertOnSubmit(n);
                                            context.SubmitChanges();


                                        }

                                    }
                                    foreach (App_Code.packingitemlist pkm in updatedigit)
                                    {
                                        pkm.cartondigit = _cartondigit;
                                        context.SubmitChanges();
                                    }
                                }

                                var update = (from x in context.partywisecuttingdetails
                                              where x.partycuttingid == Convert.ToInt32(dtinseamqtymixctn.Rows[w1]["partycuttingid"].ToString())
                                              select x).ToList();
                                if (update.Count() > 0)
                                {
                                    foreach (App_Code.partywisecuttingdetail pk1 in update)
                                    {
                                        //pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(dtinseamqtymixctn.Rows[w1]["totalbalfinalqty"].ToString());
                                        pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(dtinseamqtymixctn.Rows[w1]["totalbalfinalqty"].ToString());
                                        context.SubmitChanges();
                                    }
                                }


                            }

                        }
                    }
                    //foreach (DataGridViewCell cell in gvsizewiseqtydeleverwise.SelectedCells)
                    //{
                    //    string size = gvsizewiseqtydeleverwise["SIZE", cell.RowIndex].Value.ToString();

                    //    //TXTQTY1.Text = gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();

                    //    if (checkBox1.Checked == true)
                    //    {
                    //        string _sz = (gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "/" + size);
                    //        string _val = gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();

                    //        Int32 _balqty = 0;
                    //        string _cartondigit = string.Empty;

                    //        DataTable dtgetid = new DataTable();
                    //        dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _sz.ToString(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
                    //        Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

                    //        _balqty = Convert.ToInt32(_val);
                    //        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                    //        {
                    //            cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                    //            size = _sz.Trim(),
                    //            tempshiftqty = _balqty,
                    //            unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                    //            cartonfrom = _startincartno1,
                    //            cartonto = _endingcartno1,
                    //            packtype = "CARTNO",
                    //            partycuttingid = _partycuttingid,
                    //            invoiceno = null,
                    //            waist = dtgetid.Rows[0]["waist"].ToString(),
                    //            inseam = dtgetid.Rows[0]["inseam"].ToString(),
                    //            //balancepackqty = _balqty,
                    //            hitid = Convert.ToInt32(LBLHITID.Text),
                    //            pono = Convert.ToInt32(txtpo_marker.Text),
                    //            poid = Convert.ToInt32(lblpoid.Text),
                    //            markerid = Convert.ToInt32(lblasoshitid.Text),
                    //            actualshiftqty = 0,
                    //            cartondigit = _startincartno1.ToString(),
                    //        };

                    //        context.packingitemlists.InsertOnSubmit(pk);
                    //        context.SubmitChanges();
                    //        var updatedigit = (from x in context.packingitemlists
                    //                           where x.pkitemid == pk.pkitemid
                    //                           select x).ToList();
                    //        if (updatedigit.Count() > 0)
                    //        {
                    //            //Int32 _start = 0;
                    //            //Int32 _end = 0;
                    //            //Int32 _val = 0;
                    //            _end = Convert.ToInt32(updatedigit[0].cartonto);
                    //            _start = Convert.ToInt32(updatedigit[0].cartonfrom);
                    //            for (int x = _start; x <= _end; x++)
                    //            {

                    //                if (x == _start)
                    //                {

                    //                    _cartondigit = Convert.ToString(_start);
                    //                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                    //                    {
                    //                        isactive = true,
                    //                        number = x,
                    //                        pkitemid = pk.pkitemid,
                    //                        status = "PACKING PROCESS",
                    //                        qty = Convert.ToInt32(TXTUNITBOX.Text),

                    //                    };
                    //                    context.packingitemlistnumbers.InsertOnSubmit(n);
                    //                    context.SubmitChanges();

                    //                }
                    //                else
                    //                {
                    //                    _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(x));
                    //                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                    //                    {
                    //                        isactive = true,
                    //                        number = x,
                    //                        pkitemid = pk.pkitemid,
                    //                        status = "PACKING PROCESS",
                    //                        qty = Convert.ToInt32(TXTUNITBOX.Text),


                    //                    };
                    //                    context.packingitemlistnumbers.InsertOnSubmit(n);
                    //                    context.SubmitChanges();


                    //                }

                    //            }
                    //            foreach (App_Code.packingitemlist pkm in updatedigit)
                    //            {
                    //                pkm.cartondigit = _cartondigit;
                    //                context.SubmitChanges();
                    //            }
                    //        }


                    //        var update = (from x in context.partywisecuttingdetails
                    //                      where x.partycuttingid == _partycuttingid
                    //                      select x).ToList();
                    //        if (update.Count() > 0)
                    //        {
                    //            foreach (App_Code.partywisecuttingdetail pk1 in update)
                    //            {
                    //                pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                    //                pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
                    //                context.SubmitChanges();
                    //            }
                    //        }

                    //    }
                    //    else
                    //    {

                    //        string _sz = (gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "" + size);
                    //        string _val = gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();

                    //        Int32 _balqty = 0;

                    //        string _cartondigit = string.Empty;

                    //        DataTable dtgetid = new DataTable();
                    //        dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _sz.ToString(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
                    //        Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());



                    //        _balqty = Convert.ToInt32(_val);
                    //        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                    //        {
                    //            cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                    //            size = _sz.Trim(),
                    //            tempshiftqty = _balqty,
                    //            unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                    //            cartonfrom = _startincartno1,
                    //            cartonto = _endingcartno1,
                    //            packtype = "CARTNO",
                    //            partycuttingid = _partycuttingid,
                    //            invoiceno = null,
                    //            waist = dtgetid.Rows[0]["waist"].ToString(),
                    //            inseam = dtgetid.Rows[0]["inseam"].ToString(),
                    //            //balancepackqty = _balqty,
                    //            hitid = Convert.ToInt32(LBLHITID.Text),
                    //            pono = Convert.ToInt32(txtpo_marker.Text),
                    //            poid = Convert.ToInt32(lblpoid.Text),
                    //            markerid = Convert.ToInt32(lblasoshitid.Text),
                    //            actualshiftqty = 0,
                    //            cartondigit = _startincartno1.ToString(),
                    //        };

                    //        context.packingitemlists.InsertOnSubmit(pk);
                    //        context.SubmitChanges();

                    //        var updatedigit = (from x in context.packingitemlists
                    //                           where x.pkitemid == pk.pkitemid
                    //                           select x).ToList();
                    //        if (updatedigit.Count() > 0)
                    //        {
                    //            //Int32 _start = 0;
                    //            //Int32 _end = 0;
                    //            //Int32 _val = 0;
                    //            _end = Convert.ToInt32(updatedigit[0].cartonto);
                    //            _start = Convert.ToInt32(updatedigit[0].cartonfrom);
                    //            for (int x = _start; x <= _end; x++)
                    //            {

                    //                if (x == _start)
                    //                {

                    //                    _cartondigit = Convert.ToString(_start);
                    //                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                    //                    {
                    //                        isactive = true,
                    //                        number = x,
                    //                        pkitemid = pk.pkitemid,
                    //                        status = "PACKING PROCESS",
                    //                        qty = Convert.ToInt32(TXTUNITBOX.Text),

                    //                    };
                    //                    context.packingitemlistnumbers.InsertOnSubmit(n);
                    //                    context.SubmitChanges();

                    //                }
                    //                else
                    //                {
                    //                    _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(x));
                    //                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                    //                    {
                    //                        isactive = true,
                    //                        number = x,
                    //                        pkitemid = pk.pkitemid,
                    //                        status = "PACKING PROCESS",
                    //                        qty = Convert.ToInt32(TXTUNITBOX.Text),


                    //                    };
                    //                    context.packingitemlistnumbers.InsertOnSubmit(n);
                    //                    context.SubmitChanges();


                    //                }

                    //            }
                    //            foreach (App_Code.packingitemlist pkm in updatedigit)
                    //            {
                    //                pkm.cartondigit = _cartondigit;
                    //                context.SubmitChanges();
                    //            }
                    //        }


                    //        var update = (from x in context.partywisecuttingdetails
                    //                      where x.partycuttingid == _partycuttingid
                    //                      select x).ToList();
                    //        if (update.Count() > 0)
                    //        {
                    //            foreach (App_Code.partywisecuttingdetail pk1 in update)
                    //            {
                    //                pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                    //                pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
                    //                context.SubmitChanges();
                    //            }
                    //        }



                    //    }

                    //}
                }
                else
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dtmain = new DataTable();
                    dtmain = null;
                    DataTable dtgetid = new DataTable();
                    dtgetid = null;
                    App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                    dtmain = bal.getbalanceqtyfromsizeperpono1("GETCUTTPCSPO_createPK", txtpo_marker.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblasoshitid.Text));
                    Int32 _counter = 0;

                    for (int i = 0; i < dtmain.Rows.Count; i++)
                    {

                        Int32 _balqty = 0;
                        Int32 _cutqty = 0;
                        Int32 _calqty = 0;
                        Int32 _startincartno = 0;
                        Int32 _endingcartno = 0;
                        Int32 _chkqty = 0;

                        string _cartondigit = string.Empty;
                        dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", dtmain.Rows[i]["pono"].ToString(), dtmain.Rows[i]["WAIST"].ToString(), Convert.ToInt32(dtmain.Rows[i]["markerid"].ToString()), dtmain.Rows[i]["inseam"].ToString(), lblcolorname.Text.Trim());
                        //dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpono.Text.Trim(), SIZE1.ToUpper(), Convert.ToInt32(lblmarkerid.Text), size.ToUpper(), lblcolorname.Text.Trim());
                        getcartnolatest();
                        Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
                        //_balqty = Convert.ToInt32(dtmain.Rows[i][1].ToString());
                        _cutqty = Convert.ToInt32(dtmain.Rows[i]["TOTALBALANCEQTY"].ToString());
                        _calqty = Convert.ToInt32(dtmain.Rows[i]["TOTALBALANCEQTY"].ToString()) / Convert.ToInt32(TXTUNITBOX.Text);
                        if (Convert.ToInt32(dtmain.Rows[i]["TOTALBALANCEQTY"].ToString()) >= Convert.ToInt32(TXTUNITBOX.Text))
                        {



                            //30 CARTNO
                            //int j1 = 1;

                            _startincartno = _counter++;

                            _endingcartno = _startincartno + _calqty;
                            _startincartno++;

                            //getcartnolatest();
                            if (rbtratioandsgl.Checked == true)
                            {

                                DataTable ct = new DataTable();
                                ct = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));
                                //ct = bal.getcartno("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text));
                                if (ct.Rows.Count > 0)
                                {
                                    //lbllastcartno.Text = dt.Rows[0]["cartonto"].ToString();
                                    _endingcartno1 = Convert.ToInt32(ct.Rows[0]["cartonto"].ToString());
                                    _startincartno1 = Convert.ToInt32(ct.Rows[0]["cartonto"].ToString());

                                    Int32 X1 = _startincartno1 + 1;
                                    Int32 X2 = _endingcartno1 + 1;
                                    _startincartno = X1;
                                    _endingcartno = X2;

                                }
                                else
                                {
                                    _endingcartno1 = 0; _startincartno1 = 0;
                                }
                            }


                            _balqty = _calqty * Convert.ToInt32(TXTUNITBOX.Text);
                            _chkqty = Convert.ToInt32(dtmain.Rows[i]["TOTALBALANCEQTY"].ToString()) - _balqty;
                            if (_chkqty <= 0) { _chkqty = 0; }


                            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                            {
                                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                                size = dtmain.Rows[i]["SIZE"].ToString(),
                                tempshiftqty = _balqty,
                                actualshiftqty = 0,
                                //noofcartno = Convert.ToInt32(_cutqty / _calqty),
                                waist = dtmain.Rows[i]["waist"].ToString(),
                                inseam = dtmain.Rows[i]["inseam"].ToString(),
                                unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                                cartonfrom = _startincartno,
                                cartonto = _endingcartno,
                                packtype = _pktype,
                                partycuttingid = _partycuttingid,
                                invoiceno = null,
                                balancepackqty = _chkqty,
                                hitid = Convert.ToInt32(lblasoshitid.Text),
                                pono = Convert.ToInt32(txtpo_marker.Text),
                                poid = Convert.ToInt32(lblpoid.Text),
                                markerid = Convert.ToInt32(lblasoshitid.Text),
                            };

                            context.packingitemlists.InsertOnSubmit(pk);
                            context.SubmitChanges();
                            _counter = _endingcartno;

                            var updatedigit = (from x in context.packingitemlists
                                               where x.pkitemid == pk.pkitemid
                                               select x).ToList();
                            if (updatedigit.Count() > 0)
                            {
                                Int32 _start = 0;
                                Int32 _end = 0;
                                Int32 _val = 0;
                                _end = Convert.ToInt32(updatedigit[0].cartonto);
                                _start = Convert.ToInt32(updatedigit[0].cartonfrom);
                                Int32 _LASTCRTN = 0;
                                Int32 _START1 = 0;
                                for (int x = _start; x < (_start + _calqty); x++)
                                {

                                    if (x == _start)
                                    {

                                        _cartondigit = Convert.ToString(_start);
                                        _LASTCRTN = _start;

                                        App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                                        {
                                            isactive = true,
                                            number = x,
                                            pkitemid = pk.pkitemid,
                                            status = "PACKING PROCESS",
                                            qty = Convert.ToInt32(TXTUNITBOX.Text),

                                        };
                                        context.packingitemlistnumbers.InsertOnSubmit(n);
                                        context.SubmitChanges();

                                    }
                                    else
                                    {
                                        _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(x));
                                        _LASTCRTN = x;
                                        App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                                        {
                                            isactive = true,
                                            number = x,
                                            pkitemid = pk.pkitemid,
                                            status = "PACKING PROCESS",
                                            qty = Convert.ToInt32(TXTUNITBOX.Text),


                                        };
                                        context.packingitemlistnumbers.InsertOnSubmit(n);
                                        context.SubmitChanges();


                                    }

                                }
                                foreach (App_Code.packingitemlist pkm in updatedigit)
                                {
                                    pkm.cartondigit = _cartondigit;
                                    pkm.cartonto = _LASTCRTN;
                                    context.SubmitChanges();
                                }
                            }

                            //lbllastcartno.Text = _counter.ToString();

                            var update = (from x in context.partywisecuttingdetails
                                          where x.partycuttingid == _partycuttingid
                                          select x).ToList();
                            if (update.Count() > 0)
                            {
                                foreach (App_Code.partywisecuttingdetail pk1 in update)
                                {
                                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
                                    if (pk1.totalbalfinalqty <= 0) { pk1.totalbalfinalqty = 0; }
                                    context.SubmitChanges();
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                DataTable dtinseamqty = new DataTable();
                ls.Clear(); ls1.Clear();
                DataTable dtwaist = new DataTable();
                BAL_booking bal = new BAL_booking();
                DataTable dtinseam = new DataTable();

                getcartnolatest();

                _startincartno1 = _endingcartno1 + 1;
                _endingcartno1 = _endingcartno1 + 1;
                Int32 _start = _startincartno1;
                Int32 _end = 0;
                string _cartondigit = string.Empty;


                foreach (DataGridViewCell cell in gvsizewiseqtydeleverwise.SelectedCells)
                {
                    string size = gvsizewiseqtydeleverwise["SIZE", cell.RowIndex].Value.ToString();

                    if (checkBox1.Checked == true)
                    {
                        string _sz = (gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "/" + size);
                        string _val = gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();

                        Int32 _balqty = 0;

                        DataTable dtgetid = new DataTable();
                        dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _sz.ToString(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
                        Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

                        _balqty = Convert.ToInt32(_val);
                        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                        {
                            cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                            size = _sz.Trim(),
                            tempshiftqty = Convert.ToInt32(_balqty),
                            unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                            cartonfrom = _startincartno1,
                            cartonto = _endingcartno1,
                            packtype = _pktype,
                            partycuttingid = _partycuttingid,
                            invoiceno = null,
                            waist = dtgetid.Rows[0]["waist"].ToString(),
                            inseam = dtgetid.Rows[0]["inseam"].ToString(),
                            //balancepackqty = _balqty,
                            hitid = Convert.ToInt32(LBLHITID.Text),
                            pono = Convert.ToInt32(txtpo_marker.Text),
                            poid = Convert.ToInt32(lblpoid.Text),
                            markerid = Convert.ToInt32(lblasoshitid.Text),
                            actualshiftqty = 0,
                            cartondigit = _startincartno1.ToString(),
                        };

                        context.packingitemlists.InsertOnSubmit(pk);
                        context.SubmitChanges();

                        var updatedigit = (from x in context.packingitemlists
                                           where x.pkitemid == pk.pkitemid
                                           select x).ToList();
                        if (updatedigit.Count() > 0)
                        {
                            //Int32 _start = 0;
                            //Int32 _end = 0;
                            //Int32 _val = 0;
                            _end = Convert.ToInt32(updatedigit[0].cartonto);
                            _start = Convert.ToInt32(updatedigit[0].cartonfrom);
                            for (int x = _start; x <= _end; x++)
                            {

                                if (x == _start)
                                {

                                    _cartondigit = Convert.ToString(_start);
                                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                                    {
                                        isactive = true,
                                        number = x,
                                        pkitemid = pk.pkitemid,
                                        status = "PACKING PROCESS",
                                        qty = Convert.ToInt32(TXTUNITBOX.Text),

                                    };
                                    context.packingitemlistnumbers.InsertOnSubmit(n);
                                    context.SubmitChanges();

                                }
                                else
                                {
                                    _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(x));
                                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                                    {
                                        isactive = true,
                                        number = x,
                                        pkitemid = pk.pkitemid,
                                        status = "PACKING PROCESS",
                                        qty = Convert.ToInt32(TXTUNITBOX.Text),


                                    };
                                    context.packingitemlistnumbers.InsertOnSubmit(n);
                                    context.SubmitChanges();


                                }

                            }
                            foreach (App_Code.packingitemlist pkm in updatedigit)
                            {
                                pkm.cartondigit = _cartondigit;
                                context.SubmitChanges();
                            }
                        }

                        var update = (from x in context.partywisecuttingdetails
                                      where x.partycuttingid == _partycuttingid
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pk1 in update)
                            {
                                //pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                                pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
                                context.SubmitChanges();
                            }
                        }

                    }
                    else
                    {

                        string _sz = (gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "" + size);
                        string _val = gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();

                        Int32 _balqty = 0;

                        string _cartondigit1 = string.Empty;

                        DataTable dtgetid = new DataTable();
                        dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _sz.ToString(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
                        Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());



                        _balqty = Convert.ToInt32(_val);
                        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                        {
                            cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                            size = _sz.Trim(),
                            tempshiftqty = Convert.ToInt32(_balqty),
                            unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                            cartonfrom = _startincartno1,
                            cartonto = _endingcartno1,
                            packtype = _pktype,
                            partycuttingid = _partycuttingid,
                            invoiceno = null,
                            waist = dtgetid.Rows[0]["waist"].ToString(),
                            inseam = dtgetid.Rows[0]["inseam"].ToString(),
                            //balancepackqty = _balqty,
                            hitid = Convert.ToInt32(LBLHITID.Text),
                            pono = Convert.ToInt32(txtpo_marker.Text),
                            poid = Convert.ToInt32(lblpoid.Text),
                            markerid = Convert.ToInt32(lblasoshitid.Text),
                            actualshiftqty = 0,
                            cartondigit = _startincartno1.ToString(),
                        };

                        context.packingitemlists.InsertOnSubmit(pk);
                        context.SubmitChanges();

                        var updatedigit = (from x in context.packingitemlists
                                           where x.pkitemid == pk.pkitemid
                                           select x).ToList();
                        if (updatedigit.Count() > 0)
                        {
                            _end = Convert.ToInt32(updatedigit[0].cartonto);
                            _start = Convert.ToInt32(updatedigit[0].cartonfrom);
                            for (int x = _start; x <= _end; x++)
                            {

                                if (x == _start)
                                {

                                    _cartondigit = Convert.ToString(_start);
                                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                                    {
                                        isactive = true,
                                        number = x,
                                        pkitemid = pk.pkitemid,
                                        status = "PACKING PROCESS",
                                        qty = Convert.ToInt32(TXTUNITBOX.Text),

                                    };
                                    context.packingitemlistnumbers.InsertOnSubmit(n);
                                    context.SubmitChanges();

                                }
                                else
                                {
                                    _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(x));
                                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                                    {
                                        isactive = true,
                                        number = x,
                                        pkitemid = pk.pkitemid,
                                        status = "PACKING PROCESS",
                                        qty = Convert.ToInt32(TXTUNITBOX.Text),


                                    };
                                    context.packingitemlistnumbers.InsertOnSubmit(n);
                                    context.SubmitChanges();


                                }

                            }
                            foreach (App_Code.packingitemlist pkm in updatedigit)
                            {
                                pkm.cartondigit = _cartondigit;
                                context.SubmitChanges();
                            }
                        }

                        var update = (from x in context.partywisecuttingdetails
                                      where x.partycuttingid == _partycuttingid
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pk1 in update)
                            {
                                //pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                                pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
                                context.SubmitChanges();
                            }
                        }



                    }
                }

            }
            gettableformatesize_SENDINGMAIL();
            bind_pklist();
            bind_pklist_balancepklist();
            packingprintformat(); packingprintformat1();
            getcartnolatest();
            GETSUMMARYPOPACKED();
            livepacking();
            UPDATEPOSTATUS();

            MessageBox.Show("DATA ENTERED SUCCESSFULLY");
        }

        private void UPDATEPOSTATUS()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var gethitid = (from x in context.generatepos
                            where x.poid == Convert.ToInt32(lblpoid.Text)
                            select new
                            {
                                x.hitid
                            }).ToList();
            if (gethitid.Count() > 0)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.UPDATESEQPOID("updatepostatusbyhitid", Convert.ToInt32(gethitid[0].hitid));
            }
        }

        private void getcartnolatest()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            if (chkcontinue.Checked == true)
            {
                dt = bal.getcartno_containue("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text));
            }
            else
            {
                dt = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));
            }
            if (dt.Rows.Count > 0)
            {
                //lbllastcartno.Text = dt.Rows[0]["cartonto"].ToString();
                _endingcartno1 = Convert.ToInt32(dt.Rows[0]["cartonto"].ToString());
                _startincartno1 = Convert.ToInt32(dt.Rows[0]["cartonto"].ToString());

            }
            else
            {
                _endingcartno1 = 0; _startincartno1 = 0;
            }

        }
        private void bind_pklist_balancepklist()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;

            //dt = bal.SUMMARYREPORT("SUMMARYREPORT_getcartnofromandto");
            //gvbalancepackinglist.DataSource = dt;
            //Common.gridcolor1(gvbalancepackinglist);
            //gvbalancepackinglist.Columns["HITID"].Visible = false;

        }
        private void bind_pklist()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            dt = bal.SUMMARYREPORT("getgoodspklist");
            gvtopmainpackinglist.DataSource = dt;
            Common.gridcolor1(gvtopmainpackinglist);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            packingprintformat();
        }

        private void packingprintformat()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dtmain = new DataTable();
            dtmain = null;

            DataTable dt = new DataTable();

            DataTable dt_waist = new DataTable();
            dt_waist = null;

            dt_waist = bal.SUMMARYREPORT_getcutpcslayorder("GETCUTTPCSPO_WAIST", txtpo_marker.Text.Trim().ToUpper(), Convert.ToInt32(lblasoshitid.Text),"");

            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc311 = new DataColumn();
            DataColumn dc3111 = new DataColumn();


            //dt.Columns.Add("PKITEMID");
            dt.Columns.Add("FROM");
            dt.Columns.Add("TO");
            dt.Columns.Add("INSEAM");

            List<string> ls = new List<string>();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (dt_waist.Rows.Count > 0)
            {
                for (int m = 0; m < dt_waist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dt_waist.Rows[m][0].ToString().Trim(), typeof(string));

                    dt.Columns.Add(dc2);
                    ls.Add(dt_waist.Rows[m][0].ToString().Trim());
                    //ls.Add(dc2);
                }
            }
            dt.Columns.Add("NO OF CARTN");
            dt.Columns.Add("UNITS /BOX");
            dt.Columns.Add("TOTAL PCS");
            dt.Columns.Add("CART DIMENTION");
            dt.Columns.Add("NW");
            dt.Columns.Add("GW");
            gvtopmainpackinglist.DataSource = dt;

            DataTable getvalueallocation_waist = new DataTable();
            DataTable getvalueallocation = new DataTable();
            //dtmain = bal.SUMMARYREPORT("getgoodspklist");
            dtmain = bal.updatepoplandetailscutqty("getgoodspklist", Convert.ToInt32(lblpoid.Text), Convert.ToInt32(lblasoshitid.Text));
            gvtopmainpackinglist.DataSource = dtmain;

            //int _cnt = dtmain.Rows.Count;

            //for (int i = 0; i < dtmain.Rows.Count; i++)
            //{

            //    decimal _Tcrt = decimal.Zero;
            //    DataTable _totalcrt = new DataTable();
            //    _totalcrt = bal.SUMMARYREPORT_getrationtotal("getgoodspklist_qty_sum", dtmain.Rows[i]["CASE FROM - TO"].ToString(), Convert.ToInt32(lblpoid.Text), Convert.ToInt32(lblasoshitid.Text));
            //    getvalueallocation_waist = bal.SUMMARYREPORT_getrationtotal("getgoodspklist_qty_NEW_waist", dtmain.Rows[i]["CASE FROM - TO"].ToString(), Convert.ToInt32(lblpoid.Text), Convert.ToInt32(lblasoshitid.Text));
            //    getvalueallocation = bal.SUMMARYREPORT_getrationtotal("getgoodspklist_qty_NEW111", dtmain.Rows[i]["CASE FROM - TO"].ToString(), Convert.ToInt32(lblpoid.Text), Convert.ToInt32(lblasoshitid.Text));
            //    for (int i1 = 0; i1 < getvalueallocation.Rows.Count; i1++)
            //    {
            //        DataRow dr = dt.NewRow();

            //        //_Tcrt = Convert.ToDecimal((Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString())) / Convert.ToDecimal(getvalueallocation.Rows[i1]["unitperbox"].ToString()));
            //        _Tcrt = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString());
            //        _Tcrt = decimal.Round(_Tcrt);

            //        decimal _nw = decimal.Zero;
            //        decimal _gw = decimal.Zero;
            //        //((tempshiftqty*0.5))+1*((tempshiftqty/unitperbox)) as [GW]

            //        decimal _get = decimal.Zero;
            //        //_get = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString()) / Convert.ToDecimal(_Tcrt);

            //        _nw = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString()) * Convert.ToDecimal(0.5);
            //        _gw = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString()) * Convert.ToDecimal(0.5);
            //        _gw = _gw * 1;
            //        _gw = _gw * _get;


            //        //_Tcrt = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString());

            //        //dr[gvtopmainpackinglist.Columns["PKITEMID"].Index] = getvalueallocation.Rows[i1]["PKITEMID"].ToString();
            //        dr[gvtopmainpackinglist.Columns["FROM"].Index] = getvalueallocation.Rows[i1]["cartonfrom"].ToString();
            //        dr[gvtopmainpackinglist.Columns["TO"].Index] = getvalueallocation.Rows[i1]["cartonto"].ToString();
            //        dr[gvtopmainpackinglist.Columns["UNITS /BOX"].Index] = getvalueallocation.Rows[i1]["unitperbox"].ToString();
            //        dr[gvtopmainpackinglist.Columns["INSEAM"].Index] = getvalueallocation.Rows[i1]["inseam"].ToString();
            //        dr[gvtopmainpackinglist.Columns["NO OF CARTN"].Index] = getvalueallocation.Rows[i1]["TTCRTN"].ToString();
            //        //dr[12] = dtmain.Rows[i]["TOTAL CART"].ToString();
            //        dr[gvtopmainpackinglist.Columns["CART DIMENTION"].Index] = getvalueallocation.Rows[i1]["cartondimention"].ToString();

            //        string _SIZE = getvalueallocation.Rows[i1]["WAIST"].ToString().Trim();
            //        int _COLUMNSINDEX = 0;
            //        _COLUMNSINDEX = gvtopmainpackinglist.Columns[_SIZE].Index;
            //        dr[_COLUMNSINDEX] = getvalueallocation.Rows[i1]["totalpcs"].ToString();

            //        dr[gvtopmainpackinglist.Columns["TOTAL PCS"].Index] = Convert.ToInt32(getvalueallocation.Rows[i1]["unitperbox"].ToString()) * Convert.ToInt32(getvalueallocation.Rows[i1]["TTCRTN"].ToString());

            //        //for (int i11 = 0; i11 < getvalueallocation_waist.Rows.Count; i11++)
            //        //{

            //        //    string _SIZE = getvalueallocation_waist.Rows[i11]["WAIST"].ToString().Trim();
            //        //    int _COLUMNSINDEX = 0;
            //        //    _COLUMNSINDEX = gvtopmainpackinglist.Columns[_SIZE].Index;
            //        //    dr[_COLUMNSINDEX] = getvalueallocation_waist.Rows[i11]["totalpcs"].ToString();

            //        //}

            //        dr[gvtopmainpackinglist.Columns["NW"].Index] = _nw.ToString(); //getvalueallocation.Rows[i1]["NW"].ToString();
            //        dr[gvtopmainpackinglist.Columns["GW"].Index] = _gw.ToString(); //getvalueallocation.Rows[i1]["GW"].ToString();

            //        dt.Rows.Add(dr);
            //        gvtopmainpackinglist.DataSource = dt;
            //        dtplpklist = dt;
            //    }

            //    Common.gridcolor1(gvtopmainpackinglist);

            //}
            //dtplpklist = dt;
            foreach (DataGridViewColumn dc in gvtopmainpackinglist.Columns)
            {
                dc.Width = 38;
            }
            bal = new BAL_booking();
            DataTable summary = new DataTable();
            summary = bal.getsummaryreport_packinglist("getsummaryreport_packinglist", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text));
            lblfinalcutqty.Text = "0";
            lblbaltoshipqty.Text = "0";
            lblshipqty.Text = "0";

            if (summary.Rows.Count > 0)
            {

                lblfinalcutqty.Text = summary.Rows[0][0].ToString();
                lblbaltoshipqty.Text = summary.Rows[0][1].ToString();
                lblshipqty.Text = summary.Rows[0][2].ToString();

            }


        }


        private void packingprintformat1()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dtmain = new DataTable();
            dtmain = null;

            DataTable dt = new DataTable();

            DataTable dt_waist = new DataTable();
            dt_waist = null;

            dt_waist = bal.SUMMARYREPORT_getcutpcslayorder("GETCUTTPCSPO_WAIST", txtpo_marker.Text.Trim().ToUpper(), Convert.ToInt32(lblasoshitid.Text),"");

            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc311 = new DataColumn();
            DataColumn dc3111 = new DataColumn();


            //dt.Columns.Add("PKITEMID");
            dt.Columns.Add("FROM");
            dt.Columns.Add("TO");
            dt.Columns.Add("UNITS /BOX");
            dt.Columns.Add("INSEAM");

            List<string> ls = new List<string>();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (dt_waist.Rows.Count > 0)
            {
                for (int m = 0; m < dt_waist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dt_waist.Rows[m][0].ToString().Trim(), typeof(string));

                    dt.Columns.Add(dc2);
                    ls.Add(dt_waist.Rows[m][0].ToString().Trim());
                    //ls.Add(dc2);
                }
            }
            dt.Columns.Add("NO OF CARTN");
            dt.Columns.Add("TOTAL PCS");
            dt.Columns.Add("CART DIMENTION");
            dt.Columns.Add("NW");
            dt.Columns.Add("GW");
            GVFINALPKLIST.DataSource = dt;

            DataTable getvalueallocation = new DataTable();
            //dtmain = bal.SUMMARYREPORT("getgoodspklist");
            dtmain = bal.xlspackinglistformate("xlspackinglistformate1", Convert.ToInt32(lblpoid.Text), txtpo_marker.Text.Trim());


            int _cnt = dtmain.Rows.Count;

            for (int i1 = 0; i1 < dtmain.Rows.Count; i1++)
            {
                DataTable dtfromandtobypkid = new DataTable();
                dtfromandtobypkid = bal.getfromandtobypkkid("getfromandtobypkkid", Convert.ToInt32(dtmain.Rows[i1]["pkkid"].ToString()));

                for (int i111 = 0; i111 < dtfromandtobypkid.Rows.Count; i111++)
                {
                    DataRow dr = dt.NewRow();
                    DataTable dtfromandtobypkid1 = new DataTable();
                    dtfromandtobypkid1 = bal.getfromandtobypkkid1("getfromandtobypkkid1", Convert.ToInt32(dtmain.Rows[i1]["pkkid"].ToString()), dtfromandtobypkid.Rows[i111]["inseam"].ToString());

                    for (int i11 = 0; i11 < dtfromandtobypkid1.Rows.Count; i11++)
                    {

                        dr[GVFINALPKLIST.Columns["FROM"].Index] = dtfromandtobypkid.Rows[0]["from"].ToString();
                        dr[GVFINALPKLIST.Columns["TO"].Index] = dtfromandtobypkid.Rows[0]["to"].ToString();
                        dr[GVFINALPKLIST.Columns["UNITS /BOX"].Index] = dtfromandtobypkid.Rows[i111]["qty"].ToString();
                        dr[GVFINALPKLIST.Columns["TOTAL PCS"].Index] = dtfromandtobypkid.Rows[i111]["qty"].ToString();
                        dr[GVFINALPKLIST.Columns["INSEAM"].Index] = dtfromandtobypkid.Rows[i111]["inseam"].ToString();
                        dr[GVFINALPKLIST.Columns["NO OF CARTN"].Index] = "0"; //Convert.ToInt32(dtmain.Rows[i1]["qty"].ToString()) / Convert.ToInt32(dtmain.Rows[i1]["unitperbox"].ToString());
                        //dr[12] = dtmain.Rows[i]["TOTAL CART"].ToString();
                        dr[GVFINALPKLIST.Columns["CART DIMENTION"].Index] = dtfromandtobypkid1.Rows[i11]["cartondimention"].ToString();

                        string _SIZE = dtfromandtobypkid1.Rows[i11]["WAIST"].ToString().Trim();
                        int _COLUMNSINDEX = 0;
                        _COLUMNSINDEX = GVFINALPKLIST.Columns[_SIZE].Index;
                        dr[_COLUMNSINDEX] = dtfromandtobypkid1.Rows[i11]["qty"].ToString();
                        dr[GVFINALPKLIST.Columns["NW"].Index] = "0"; //getvalueallocation.Rows[i1]["NW"].ToString();
                        dr[GVFINALPKLIST.Columns["GW"].Index] = dtfromandtobypkid.Rows[0]["gw"].ToString(); //getvalueallocation.Rows[i1]["GW"].ToString();



                    }
                    dt.Rows.Add(dr);
                    GVFINALPKLIST.DataSource = dt;
                }
                //GVFINALPKLIST.Columns[2].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                //GVFINALPKLIST.Columns[1].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                Common.gridcolor1(GVFINALPKLIST);
            }

            foreach (DataGridViewColumn dc in GVFINALPKLIST.Columns)
            {
                dc.Width = 38;
            }
            dtfnlpklist = dt;
            bal = new BAL_booking();
            DataTable summary = new DataTable();
            summary = bal.getsummaryreport_packinglist("getsummaryreport_packinglist", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text));
            lblfinalcutqty.Text = "0";
            lblbaltoshipqty.Text = "0";
            lblshipqty.Text = "0";

            if (summary.Rows.Count > 0)
            {

                lblfinalcutqty.Text = summary.Rows[0][0].ToString();
                lblbaltoshipqty.Text = summary.Rows[0][1].ToString();
                lblshipqty.Text = summary.Rows[0][2].ToString();

            }


        }
        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVPACKINGLIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //getcartnolatest();
            //string _type = string.Empty;
            //Int32 _cartno = 0;
            //Int32 _cartno1 = 0;
            //Int32 _TOTALCRTN = 0;
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //foreach (DataGridViewRow rw1 in gvbalancepackinglist.SelectedRows)
            //{
            //    _TOTALCRTN = _TOTALCRTN + Convert.ToInt32(rw1.Cells["balancepackqty"].Value);
            //}
            //_cartno = Convert.ToInt32(lbllastcartno.Text);
            //_cartno++;
            //int _counter1 = 0;
            //foreach (DataGridViewRow rw in gvbalancepackinglist.SelectedRows)
            //{
            //    //int selectedIndex = GVPACKINGLIST.SelectedRows[rw.DataGridView].Index;

            //    string _SIZE = rw.Cells["SIZE"].Value.ToString();
            //    DataTable dtgetid1 = new DataTable();
            //    BAL_booking bal = new BAL_booking();

            //    dtgetid1 = bal.getbasicetfdetailsbyetfno("updategetpartycuttingidbysize", _SIZE);

            //    Int32 _partycuttingid1 = Convert.ToInt32(dtgetid1.Rows[0][0].ToString());

            //    App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            //    {
            //        cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
            //        size = _SIZE,
            //        tempshiftqty = Convert.ToInt32(rw.Cells["balancepackqty"].Value),
            //        actualshiftqty = 0,
            //        waist = rw.Cells["WAIST"].Value.ToString(),
            //        inseam = rw.Cells["INSEAM"].Value.ToString(),
            //        unitperbox = Convert.ToInt32(_TOTALCRTN),
            //        cartonfrom = _cartno,
            //        cartonto = _cartno,
            //        packtype = "CARTNO",
            //        partycuttingid = _partycuttingid1,
            //        invoiceno = null,
            //        balancepackqty = 0,
            //        hitid = Convert.ToInt32(lblasoshitid.Text),
            //        pono = Convert.ToInt32(txtpo_marker.Text),
            //        poid = Convert.ToInt32(lblpoid.Text),
            //        markerid = Convert.ToInt32(lblasoshitid.Text),
            //    };

            //    context.packingitemlists.InsertOnSubmit(pk);
            //    context.SubmitChanges();
            //    lbllastcartno.Text = _cartno.ToString();
            //    var getuppk = (from x in context.packingitemlists
            //                   where x.pkitemid == Convert.ToInt32(rw.Cells["pkitemid"].Value)
            //                   select x).ToList();
            //    if (getuppk.Count() > 0)
            //    {
            //        foreach (App_Code.packingitemlist pkitem in getuppk)
            //        {
            //            pkitem.balancepackqty = 0;
            //            context.SubmitChanges();
            //        }
            //    }

            //    var update = (from x in context.partywisecuttingdetails
            //                  where x.partycuttingid == _partycuttingid1
            //                  select x).ToList();
            //    if (update.Count() > 0)
            //    {
            //        foreach (App_Code.partywisecuttingdetail pk1 in update)
            //        {
            //            pk1.totalpackqty = pk1.totalpackqty + (Convert.ToInt32(rw.Cells["balancepackqty"].Value));
            //            pk1.totalbalfinalqty = pk1.totalbalfinalqty - (Convert.ToInt32(rw.Cells["balancepackqty"].Value));
            //            context.SubmitChanges();
            //        }
            //    }
            //}
            //bind_pklist_balancepklist();
            //bind_pklist();
            //gettableformatesize_SENDINGMAIL();
        }
        private void getcustomerdetails()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = balacc.getcustomerdetails("getcustomerdetails");
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandid";
            }
        }
        private void NEWGENERATEPACKINGLIST_Load(object sender, EventArgs e)
        {
            bind_pklist_balancepklist();
            this.WindowState = FormWindowState.Maximized;
            BIND_POCONTROCHARTCATEGORYNAMELIST();
            bind_balancepcslist(); getcustomerdetails();
            //lbllastcartno.Text = "0";
        }

        private void BIND_POCONTROCHARTCATEGORYNAMELIST()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvpocontrolchartlist.DataSource = dt;
            dt = bal.GetCategorylistbypocontrolchartlist("GetCategorylistbypocontrolchartlist");
            if (dt.Rows.Count > 0)
            {
                gvpocontrolchartlist.DataSource = dt;
                Common.gridcolor2(gvpocontrolchartlist);
            }
        }
        public void gettableformatesize_SENDINGMAIL_finalcuttingreport()
        {
            //DataColumn dc1 = new DataColumn();
            //DataColumn dc2 = new DataColumn();
            //DataColumn dc3 = new DataColumn();
            //DataColumn dc31 = new DataColumn();

            //DataTable dt = new DataTable();
            //dt = new DataTable();

            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var getwaist = (from x in context.partywisecuttingdetails
            //                where x.pono == (txtpo_marker.Text) && x.color == lblcolorname.Text.Trim()
            //                && x.size != "0"
            //                select new
            //                {
            //                    x.waist,
            //                }).Distinct().ToList();
            //if (getwaist.Count() > 0)
            //{
            //    dc1 = new DataColumn("SIZE", typeof(string));

            //    dt.Columns.Add(dc1);

            //    for (int m = 0; m < getwaist.Count(); m++)
            //    {
            //        dc2 = new DataColumn(getwaist[m].waist.ToString().Trim(), typeof(string));

            //        dt.Columns.Add(dc2);
            //    }
            //    dc31 = new DataColumn("TOTAL", typeof(string));

            //    dt.Columns.Add(dc31);

            //    gvfinalcuttingreport.DataSource = dt;
            //}

            ////END OF WAIST DISPLAYED


            //var inseamwiseqty = (from x in context.partywisecuttingdetails
            //                     where x.pono == (txtpo_marker.Text) && x.color == lblcolorname.Text.Trim()
            //                     orderby x.inseam descending
            //                     select new
            //                     {
            //                         x.inseam,

            //                     }).Distinct().ToList();

            //if (inseamwiseqty.Count() > 0)
            //{

            //    for (int k = 0; k < inseamwiseqty.Count(); k++)
            //    {
            //        Int32 _sum = 0;

            //        var getwaist_INSEAM = (from x in context.partywisecuttingdetails
            //                               where x.pono == (txtpo_marker.Text.Trim()) && x.inseam == inseamwiseqty[k].inseam && x.color == lblcolorname.Text.Trim()
            //                               select new
            //                               {
            //                                   x.waist,
            //                               }).Distinct().ToList();
            //        if (getwaist_INSEAM.Count() > 0)
            //        {
            //            DataRow dr = dt.NewRow();
            //            for (int g = 0; g < getwaist_INSEAM.Count(); g++)
            //            {

            //                var inseamwiseqty1 = (from x in context.partywisecuttingdetails
            //                                      where x.pono == (txtpo_marker.Text.Trim()) && x.inseam == inseamwiseqty[k].inseam && x.waist == getwaist_INSEAM[g].waist && x.color == lblcolorname.Text.Trim()
            //                                      orderby x.inseam descending

            //                                      select new
            //                                      {
            //                                          x.inseam,
            //                                          x.totalfinalqty,

            //                                      }).Distinct().ToList();



            //                dr[0] = inseamwiseqty[k].inseam;

            //                if (inseamwiseqty1.Count() > 0)
            //                {
            //                    int m1 = 1;
            //                    for (m1 = 1; m1 <= inseamwiseqty1.Count(); m1++)
            //                    {
            //                        int mx = 0;
            //                        mx = gvfinalcuttingreport.Columns[getwaist_INSEAM[g].waist.ToString().Trim()].Index;
            //                        //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
            //                        dr[mx] = inseamwiseqty1[m1 - 1].totalfinalqty;
            //                        //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
            //                        //dr[mx + 1] = _totalinseamwiseqty;
            //                        _sum = _sum + Convert.ToInt32(inseamwiseqty1[m1 - 1].totalfinalqty);
            //                    }
            //                    //dr[m1 + 1] = _sum;

            //                }

            //            }
            //            //dr[k + 1] = "TOTAL";
            //            dr["TOTAL"] = _sum;
            //            dt.Rows.Add(dr);


            //        }

            //    }
            //}

            //gvfinalcuttingreport.DataSource = dt;
            //for (int ks = 0; ks < gvfinalcuttingreport.Columns.Count - 1; ks++)
            //{
            //    gvfinalcuttingreport.Columns[ks].Width = 50;
            //}

            //Common.gridcolor1(gvfinalcuttingreport);

        }
        private void button2_Click_1(object sender, EventArgs e)
        {


            //{
            //    string _type = string.Empty;
            //    Int32 _cartno = 0;
            //    Int32 _cartno1 = 0;
            //    App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //    if (rbtmultiple.Checked == true)
            //    {
            //        _cartno = Convert.ToInt32(lbllastcartno.Text);
            //        _cartno1 = Convert.ToInt32(lbllastcartno.Text);
            //        _cartno1++;
            //        _cartno1++;

            //        foreach (DataGridViewRow rw in gvbalancepackinglist.SelectedRows)
            //        {
            //            //int selectedIndex = GVPACKINGLIST.SelectedRows[rw.DataGridView].Index;

            //            string _SIZE = rw.Cells["SIZE"].Value.ToString();

            //            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            //            {
            //                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
            //                size = _SIZE,
            //                tempshiftqty = Convert.ToInt32(rw.Cells["balancepackqty"].Value),
            //                waist = rw.Cells["WAIST"].Value.ToString(),
            //                inseam = rw.Cells["INSEAM"].Value.ToString(),
            //                unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
            //                cartonfrom = _cartno,
            //                cartonto = _cartno1,
            //                packtype = "CARTNO",
            //                //partycuttingid = Convert.ToInt32(dtmain.Rows[i]["partycuttingid"].ToString()),
            //                corebywarehousetype = "CORE BY",
            //                invoiceno = null,
            //                balancepackqty = 0,

            //            };

            //            context.packingitemlists.InsertOnSubmit(pk);
            //            context.SubmitChanges();
            //            lbllastcartno.Text = _cartno1.ToString();
            //            var getuppk = (from x in context.packingitemlists
            //                           where x.pkid == Convert.ToInt32(rw.Cells["pkid"].Value)
            //                           select x).ToList();
            //            if (getuppk.Count() > 0)
            //            {
            //                foreach (App_Code.packingitemlist pkitem in getuppk)
            //                {
            //                    pkitem.balancepackqty = 0;
            //                    context.SubmitChanges();
            //                }
            //            }
            //        }
            //        bind_pklist_balancepklist();
            //        bind_pklist();
            //    }
            //    else if (rbtsingle.Checked == true)
            //    {
            //        _cartno = Convert.ToInt32(lbllastcartno.Text);
            //        _cartno++;

            //        foreach (DataGridViewRow rw in gvbalancepackinglist.SelectedRows)
            //        {
            //            //int selectedIndex = GVPACKINGLIST.SelectedRows[rw.DataGridView].Index;

            //            string _SIZE = rw.Cells["SIZE"].Value.ToString();

            //            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            //            {
            //                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
            //                size = _SIZE,
            //                tempshiftqty = Convert.ToInt32(rw.Cells["balancepackqty"].Value),
            //                waist = rw.Cells["WAIST"].Value.ToString(),
            //                inseam = rw.Cells["INSEAM"].Value.ToString(),
            //                unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
            //                cartonfrom = _cartno,
            //                cartonto = _cartno,
            //                packtype = "CARTNO",
            //                //partycuttingid = Convert.ToInt32(dtmain.Rows[i]["partycuttingid"].ToString()),
            //                corebywarehousetype = "CORE BY",
            //                invoiceno = null,
            //                balancepackqty = 0,

            //            };

            //            context.packingitemlists.InsertOnSubmit(pk);
            //            context.SubmitChanges();
            //            lbllastcartno.Text = _cartno.ToString();
            //            var getuppk = (from x in context.packingitemlists
            //                           where x.pkid == Convert.ToInt32(rw.Cells["pkid"].Value)
            //                           select x).ToList();
            //            if (getuppk.Count() > 0)
            //            {
            //                foreach (App_Code.packingitemlist pkitem in getuppk)
            //                {
            //                    pkitem.balancepackqty = 0;
            //                    context.SubmitChanges();
            //                }
            //            }
            //        }
            //        bind_pklist_balancepklist(); bind_pklist();
            //    }

        }

        private void txtpo_marker_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_gvpowisebrifqty();
            }
        }

        private void bind_gvpowisebrifqty()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //GETPODETAILSDELEVERWISE
            dt = bal.GETPACKINGLIST("GETPODETAILSDELEVERWISE", txtpo_marker.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvpowisebrifqty.DataSource = dt;
                Common.gridcolor1(gvpowisebrifqty);

                GETSUMMARYPOPACKED();
            }

        }

        private bool CheckwhetherTrimsIssuedOrNot()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            bool _flag= false;
            //GETPODETAILSDELEVERWISE
            dt = bal.GETPACKINGLIST("CheckwhetherTrimsIssuedOrNot", txtpo_marker.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                _flag = true;


            }
            return _flag;
        }
        private bool GetTrimsDetailsbyponoApprovedOnly()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            bool _flag = true;
            //GETPODETAILSDELEVERWISE
            dt = bal.GETPACKINGLIST("GetTrimsDetailsbyponoApprovedOnly", txtpo_marker.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                _flag = false;


            }
            return _flag;
        }

        private void okButton_Click_1(object sender, EventArgs e)
        {
            if (CheckwhetherTrimsIssuedOrNot().Equals(true))
            {
                if (GetTrimsDetailsbyponoApprovedOnly().Equals(true))
                {
                    bind_gvpowisebrifqty();
                    GetTotalPackQty();

                }

                else
                {
                    MessageBox.Show("THIS PONO TRIMS MATERIAL STILL STATUS IS APPROVED MUST BE IN HOUSE AND ISSUED , NOT ALLOWED TO PROCEED., PLEASE CONTACT TRIMS DEPT , MATRIAL IN HOUSE OR NOT");
                    txtpo_marker.Focus();
                    GVFINALPKLIST.DataSource = null;
                    gvbalancepcslist.DataSource = null;
                    gvfinalpksummary.DataSource = null;
                    gvlivepklist.DataSource = null;
                    gvpowisebrifqty.DataSource = null;
                    gvreadygoods.DataSource = null;

                }
            }
            else
            {
                MessageBox.Show("THIS PONO TRIMS MATERIAL NOT ISSUED , NOT ALLOWED TO PROCEED., PLEASE CONTACT TRIMS DEPT , MATRIAL ISSUED OR NOT");
                txtpo_marker.Focus();
                GVFINALPKLIST.DataSource = null;
                gvbalancepcslist.DataSource = null;
                gvfinalpksummary.DataSource = null;
                gvlivepklist.DataSource = null;
                gvpowisebrifqty.DataSource = null;
                gvreadygoods.DataSource = null;

            }

        }
        public void GetTotalPackQty()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();

            dt = balacc.Gettotalpackqtybypoid("Gettotalpackqtybypoid", Convert.ToInt32(txtpo_marker.Text.Trim()));

            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    Int32 _partycuttingid = 0;

                    _partycuttingid = Convert.ToInt32(dt.Rows[j]["partycuttingid"].ToString());

                    Int32 _qty = 0;

                    _qty = Convert.ToInt32(dt.Rows[j]["qty"].ToString());


                    balacc.UpdatePackqtybypartycuttingid("UpdatePackqtybypartycuttingid", _partycuttingid, _qty);

                }
            }

        }
        private void gvpowisebrifqty_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvpowisebrifqty.IsCurrentCellDirty)
            {
                gvpowisebrifqty.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvpowisebrifqty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            gettableformatesize_SENDINGMAIL();
            bind_pklist();
            bind_pklist_balancepklist();
            packingprintformat(); packingprintformat1();
            getcartnolatest();
            GETSUMMARYPOPACKED();
            livepacking();
            TableFormate();
            bind_balancepcslist();
            getpocontrolchart();
            getdetailsby();
        }
        public void getdetailsby()
        {
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = balm.getdetailsbyhitid("getdetailsbyhitid", txtpo_marker.Text.Trim(), Convert.ToInt32(LBL_HITID.Text));
            gvsizewise_policetrs.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvsizewise_policetrs.DataSource = dt;
                Common.gridcolor2(gvsizewise_policetrs);
            }
        }
        private void bind_balancepcslist()
        {
            //getpocontrolchartlist_update
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvbalancepcslist.Columns.Clear();
            gvbalancepcslist.DataSource = dt;


            //dtinseamwiseqty = bal.polistbrifdetails_COLORWISE("polistbrifdetails_COLORWISE", txtpo_marker.Text.Trim(), LBLCOLOR.Text.Trim());

            dt = bal.polistbrifdetails_COLORWISE("getpocontrolchartlist_update", txtpo_marker.Text.Trim(), lblcolorname.Text.Trim());

            gvbalancepcslist.DataSource = dt;
            Common.gridcolor1(gvbalancepcslist);

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
            gvbalancepcslist.Columns.Add(btn1);
            btn1.HeaderText = "SELECT";
            btn1.Text = "Click Me..";
            btn1.Name = "BTNBALQTY";
            btn1.UseColumnTextForButtonValue = true;


        }

        private void GETSUMMARYPOPACKED()
        {
            BAL_booking bal = new BAL_booking();
            DataTable summarypackinglist = new DataTable();
            gvfinalpksummary.DataSource = summarypackinglist;
            summarypackinglist = bal.packinglistplannedsummary("packinglistplannedsummary", txtpo_marker.Text.Trim());

            gvfinalpksummary.DataSource = summarypackinglist;
            Common.gridcolor1(gvfinalpksummary);
            gvfinalpksummary.Columns[0].Width = 50;
            gvfinalpksummary.Columns[1].Width = 50;
            gvfinalpksummary.Columns[2].Width = 50;
            gvfinalpksummary.Columns[3].Width = 50;
            gvfinalpksummary.Columns[4].Width = 50;
            gvfinalpksummary.Columns[5].Width = 50;


        }
        public void gettableformatesize_readygoods()
        {
            DataColumn dcto = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dcfrom = new DataColumn();
            DataColumn dcinseam = new DataColumn();
            DataColumn dcttlcrtn = new DataColumn();
            DataColumn dcperpcsctn = new DataColumn();
            DataColumn dcnw = new DataColumn();
            DataColumn dcttlpcs = new DataColumn();

            DataTable dt = new DataTable();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            BO_MASTERCHART obj = new BO_MASTERCHART();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dtwaist = new DataTable();

            dtwaist = bal.getwaistdetailsbypoid("getwaisthitwiseanddeleverywise", Convert.ToInt32(lblpoid.Text));

            if (dtwaist.Rows.Count > 0)
            {

                dcfrom = new DataColumn("FROM", typeof(string));
                dcto = new DataColumn("TO", typeof(string));
                dcinseam = new DataColumn("INSEAM", typeof(string));

                dt.Columns.Add(dcfrom);
                dt.Columns.Add(dcto);
                dt.Columns.Add(dcinseam);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dcttlcrtn = new DataColumn("NOOFCTN", typeof(string));
                dcperpcsctn = new DataColumn("PCS/CTN", typeof(string));
                dc31 = new DataColumn("TOTAL", typeof(string));
                dcnw = new DataColumn("GW", typeof(string));

                dt.Columns.Add(dcttlcrtn);
                dt.Columns.Add(dcperpcsctn);
                dt.Columns.Add(dc31);
                dt.Columns.Add(dcnw);

                gvreadygoods.DataSource = dt;


                //END OF WAIST DISPLAYED

            }
            string _waist = string.Empty;
            string _inseam = string.Empty;
            string _size1 = string.Empty;
            DataTable getmkey = new DataTable();
            Int32 _tcrtn1 = 0;
            Int32 _ttlqty1 = 0;
            getmkey = bal.getwaistdetailsbypoid("getmergekeylist", Convert.ToInt32(lblpoid.Text));

            DataTable RANGE = new DataTable();
            for (int kR = 0; kR < getmkey.Rows.Count; kR++)
            {
                DataTable inseamwiseqty1 = new DataTable();
                //inseamwise = balacc.finalpackinglist("finalpackinglist",
                inseamwiseqty1 = balacc.finalpackinglist("getinseamwisemergekey", Convert.ToInt32(lblpoid.Text), getmkey.Rows[kR][0].ToString());

                if (inseamwiseqty1.Rows.Count > 0)
                {


                    DataRow dr = dt.NewRow();
                    dr[0] = inseamwiseqty1.Rows[0]["FROM"].ToString();
                    dr[1] = inseamwiseqty1.Rows[0]["to"].ToString();
                    dr[2] = inseamwiseqty1.Rows[0]["INSEAM"].ToString();
                    dr["NOOFCTN"] = inseamwiseqty1.Rows[0]["NOOFCTN"].ToString();
                    dr["PCS/CTN"] = inseamwiseqty1.Rows[0]["PCS/CRTN"].ToString();
                    dr["GW"] = inseamwiseqty1.Rows[0]["GW"].ToString();

                    Int32 _sum = 0;
                    _tcrtn1 = _tcrtn1 + Convert.ToInt32(inseamwiseqty1.Rows[0]["NOOFCTN"].ToString());
                    int m1 = 1;
                    for (m1 = 1; m1 <= inseamwiseqty1.Rows.Count; m1++)
                    {

                        int mx = 0;
                        mx = gvreadygoods.Columns[inseamwiseqty1.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                        dr[mx] = inseamwiseqty1.Rows[m1 - 1]["SHIPQTY"].ToString();
                        _sum = _sum + Convert.ToInt32(inseamwiseqty1.Rows[m1 - 1]["SHIPQTY"].ToString());
                        _ttlqty1 = _ttlqty1 + Convert.ToInt32(inseamwiseqty1.Rows[m1 - 1]["SHIPQTY"].ToString());

                    }
                    dr["TOTAL"] = _sum;
                    dt.Rows.Add(dr);
                }
            }
            DataRow dr1 = dt.NewRow();
            dr1[dtwaist.Rows.Count + 3] = _tcrtn1.ToString();
            dr1[dtwaist.Rows.Count + 5] = _ttlqty1.ToString();

            dt.Rows.Add(dr1);
            gvreadygoods.DataSource = dt;
            readytoshipqtyexporttoexcel = dt;
            for (int ks = 0; ks < gvreadygoods.Columns.Count - 1; ks++)
            {
                gvreadygoods.Columns[ks].Width = 50;
            }

            Common.gridcolor1(gvreadygoods);

        }
        public void gettableformatesize_SENDINGMAIL()
        {
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dtwaist = new DataTable();
            Int32 _hid = 0;
            dtwaist = null;
            //GETPODETAILSDELEVERWISE
            int i = 0;

            foreach (DataGridViewRow dr in gvpowisebrifqty.Rows)
            {
                if (dr.Cells[0].Value != null)
                {
                    i = i + 1;
                }
            }
            if (i > 1)
            {

                if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))

                    foreach (DataGridViewRow dr in gvpowisebrifqty.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            dr.Cells[0].Value = null;
                        }
                    }

            }
            else
            {
                foreach (DataGridViewRow dr1 in gvpowisebrifqty.Rows)
                {
                    if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                    {
                        lblasoshitid.Text = "0";
                        _hid = Convert.ToInt32(dr1.Cells["markerid"].Value);
                        lblmarkerid.Text = dr1.Cells["markerid"].Value.ToString();
                        lblasoshitid.Text = _hid.ToString();
                        lblcolorname.Text = dr1.Cells["COLOR"].Value.ToString();
                        LBLHITID.Text = lblasoshitid.Text;
                        LBL_HITID.Text = (dr1.Cells["HITID"].Value).ToString();

                        dtwaist = bal.GETPACKINGLISTbyhitid("getwaisthitwiseanddeleverywise", _hid);
                        lblpoid.Text = dr1.Cells["poid"].Value.ToString();
                        if (dtwaist.Rows.Count > 0)
                        {

                            dc1 = new DataColumn("SIZE", typeof(string));

                            dt.Columns.Add(dc1);

                            for (int m = 0; m < dtwaist.Rows.Count; m++)
                            {
                                dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString(), typeof(string));

                                dt.Columns.Add(dc2);
                            }
                            dc31 = new DataColumn("TOTAL", typeof(string));

                            dt.Columns.Add(dc31);

                            gvsizewiseqtydeleverwise.DataSource = dt;


                            //END OF WAIST DISPLAYED

                        }
                    }
                }

                DataTable inseamwise = new DataTable();
                inseamwise = bal.GETPACKINGLISTbyhitid("getinseamhitwiseanddeleverywise", _hid);

                if (inseamwise.Rows.Count > 0)
                {
                    string _waist = string.Empty;
                    string _inseam = string.Empty;
                    string _size1 = string.Empty;
                    for (int k = 0; k < inseamwise.Rows.Count; k++)
                    {

                        DataTable inseamwiseqty1 = new DataTable();
                        inseamwiseqty1 = bal.GETPACKINGLISTbyhitidandinseam1("getinseamwisetotalqty1", _hid, inseamwise.Rows[k]["inseam"].ToString(), txtpo_marker.Text.Trim(), lblcolorname.Text.Trim());
                        Int32 _sum = 0;

                        if (inseamwiseqty1.Rows.Count > 0)
                        {
                            DataRow dr = dt.NewRow();
                            dr[0] = inseamwise.Rows[k]["inseam"].ToString();

                            int m1 = 1;
                            for (m1 = 1; m1 <= inseamwiseqty1.Rows.Count; m1++)
                            {

                                int mx = 0;
                                mx = gvsizewiseqtydeleverwise.Columns[inseamwiseqty1.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                dr[mx] = inseamwiseqty1.Rows[m1 - 1]["totalbalfinalqty"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(inseamwiseqty1.Rows[m1 - 1]["totalbalfinalqty"].ToString());
                            }
                            dr["TOTAL"] = _sum;
                            dt.Rows.Add(dr);


                        }

                    }
                }
            }
            gvsizewiseqtydeleverwise.DataSource = dt;
            for (int ks = 0; ks < gvsizewiseqtydeleverwise.Columns.Count - 1; ks++)
            {
                gvsizewiseqtydeleverwise.Columns[ks].Width = 50;
            }

            Common.gridcolor1(gvsizewiseqtydeleverwise);
            gettableformatesize_SENDINGMAIL_finalcuttingreport();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            foreach (DataGridViewCell cell in gvtopmainpackinglist.SelectedCells)
            {
                DataTable dtwaist = new DataTable();
                BAL_booking bal = new BAL_booking();
                string _QTY = string.Empty;

                Int32 _partycuttid = 0;

                //string _SIZE = gvpackqty.Columns[dtwaist.Rows[j]["WAIST"].ToString().Trim()].Index; 
                // string _SIZE = dtwaist.Rows[j]["WAIST"].ToString().Trim();
                int _COLUMNSINDEX = 0;
                string _SIZE = (gvtopmainpackinglist.Columns[cell.ColumnIndex].HeaderText.Trim());

                //string size = gvpackqty[_SIZE, cell.RowIndex].Value.ToString();
                string _cartfrom = gvtopmainpackinglist[0, cell.RowIndex].Value.ToString();
                string _cartto = gvtopmainpackinglist[1, cell.RowIndex].Value.ToString();
                string _inseam = gvtopmainpackinglist["INSEAM", cell.RowIndex].Value.ToString();

                var pkid = (from x in context.partywisecuttingdetails
                            where x.waist == _SIZE && x.inseam == _inseam.Trim() && x.pono == txtpo_marker.Text.Trim() && x.color == lblcolorname.Text.Trim() && x.markerid == Convert.ToInt32(lblmarkerid.Text)
                            select x).ToList();
                if (pkid.Count() > 0)
                {
                    _partycuttid = pkid[0].partycuttingid;

                }
                _QTY = gvtopmainpackinglist.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString().Trim();
                if (_QTY == "") { _QTY = "0"; }
                if (_QTY != "0")
                {

                    var update = (from x in context.partywisecuttingdetails
                                  where x.partycuttingid == _partycuttid
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.partywisecuttingdetail pk in update)
                        {
                            pk.totalpackqty = pk.totalpackqty + Convert.ToInt32(_QTY);
                            context.SubmitChanges();
                        }
                    }
                }
            }
            MessageBox.Show("DATA UPDATED SUCCESSFULLY");

        }

        private void gvtopmainpackinglist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvbalancepackinglist_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }

        private void gvbalancepackinglist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvbalancepackinglist_SelectionChanged(object sender, EventArgs e)
        {
            //decimal nextNumber = 0;
            //decimal sumNumbers = 0;

            //for (int i = 0; i < gvbalancepackinglist.SelectedCells.Count; i++)
            //{
            //    try
            //    {
            //        nextNumber = Convert.ToDecimal(gvbalancepackinglist.SelectedCells[i].Value.ToString());


            //        sumNumbers += nextNumber;
            //    }
            //    catch (Exception)
            //    {
            //        //throw;
            //    }
            //}
            //label8.Text = "Sum: " + sumNumbers.ToString();

        }

        private void tabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void labelProductName_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void logoPictureBox_Click(object sender, EventArgs e)
        {

        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void gvsizewiseqtydeleverwise_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void LBLTOTALCRT_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtpo_marker_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblcolorname_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblasoshitid_Click(object sender, EventArgs e)
        {

        }

        private void LBLHITID_Click(object sender, EventArgs e)
        {

        }

        private void lblmarkerid_Click(object sender, EventArgs e)
        {

        }

        private void lblpoid_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void TXTCARTDIMENT_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void TXTUNITBOX_TextChanged(object sender, EventArgs e)
        {
            LBLTOTALCRT.Text = Convert.ToString(Convert.ToInt32(tlblPriceTotal.Text) / Convert.ToInt32(TXTUNITBOX.Text));
            if (rbtratio.Checked == true)
            {
                lblperpcscrt.Text = "0";
                lblcRT.Text = Convert.ToString(Convert.ToInt32(tlblPriceTotal.Text) / Convert.ToInt32(TXTUNITBOX.Text));

                lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTUNITBOX.Text) / Convert.ToInt32(lblTsize.Text));
                lblperpcscrt.Text = "   EACH SIZE   " + lblperpcscrt.Text + "    REQUIRED ";

            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rbtcarton_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbthanging_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void gvtopmainpackinglist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvbalancepackinglist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void lbllastcartno_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_2(object sender, EventArgs e)
        {

        }

        private void rbtratio_CheckedChanged(object sender, EventArgs e)
        {
            groupBox1.Visible = false;

            if (rbtratio.Checked == true)
            {
                groupBox1.Text = rbtratio.Text.Trim().ToUpper();
                groupBox1.Visible = true;
                btnratio.Text = rbtratio.Text.Trim().ToUpper();
                rbtsolidsize.Visible = false;
                lblTsize.Text = gvsizewiseqtydeleverwise.SelectedCells.Count.ToString();
                txtpackidauto.Text = "1";
            }


        }
        public void selectedgrivcellvalue1()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            DataTable dtinseamqty = new DataTable();
            ls.Clear(); ls1.Clear();
            DataTable dtwaist = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dtinseam = new DataTable();

            foreach (DataGridViewCell cell in gvsizewiseqtydeleverwise.SelectedCells)
            {
                string size = gvsizewiseqtydeleverwise["SIZE", cell.RowIndex].Value.ToString();

                TXTPSIZE1.Text = (gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "" + size);

                //TXTQTY1.Text = gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();

                if (checkBox1.Checked == true)
                {
                    ls.Add((gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "/" + size));
                    ls1.Add(gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString());


                }
                else
                {
                    ls.Add((gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "" + size));
                    ls1.Add(gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString());

                }
                lblmixqty.Text = "0";
                for (int j = 0; j < ls1.Count(); j++)
                {
                    lblmixqty.Text = Convert.ToString(Convert.ToInt32(lblmixqty.Text) + Convert.ToInt32(ls1[j].Trim().ToString()));
                }
            }


            //if (txtnoofsize.Text == "") { txtnoofsize.Text = "0"; }
            //txtnoofsize.Text = Convert.ToString(Convert.ToInt32(dataGridView1.SelectedCells.Count));
            GETNOOFBOX1((Convert.ToInt32(gvsizewiseqtydeleverwise.SelectedCells.Count)));
            txtnoofsize.Text = gvsizewiseqtydeleverwise.SelectedCells.Count.ToString();
        }
        public void selectedgrivcellvalue()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            DataTable dtinseamqty = new DataTable();
            ls.Clear(); ls1.Clear();
            DataTable dtwaist = new DataTable();
            BAL_booking bal = new BAL_booking();
            DataTable dtinseam = new DataTable();

            foreach (DataGridViewCell cell in gvsizewiseqtydeleverwise.SelectedCells)
            {
                string size = gvsizewiseqtydeleverwise["SIZE", cell.RowIndex].Value.ToString();

                //TXTSIZENO1.Text = (gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "" + size);

                //TXTQTY1.Text = gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();

                ls.Add((gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "" + size));
                ls1.Add(gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString());


            }


            //if (txtnoofsize.Text == "") { txtnoofsize.Text = "0"; }
            //txtnoofsize.Text = Convert.ToString(Convert.ToInt32(dataGridView1.SelectedCells.Count));
            GETNOOFBOX((Convert.ToInt32(gvsizewiseqtydeleverwise.SelectedCells.Count)));
            //lbltotalsize.Text = gvsizewiseqtydeleverwise.SelectedCells.Count.ToString();
            txtnoofsize.Text = gvsizewiseqtydeleverwise.SelectedCells.Count.ToString();
        }
        private void GETNOOFBOX(int p)
        {
            //Int32 _noofsize = 0;
            //_noofsize = Convert.ToInt32(p);
            //TXTRATIONSIZE.Visible = false;
            //TXTRATIONSIZE2.Visible = false;
            //TXTRATIONSIZE3.Visible = false;

            //TXTRATIONO1.Visible = false;
            //TXTRATIONO2.Visible = false;
            //TXTRATIONO3.Visible = false;


            //switch (_noofsize)
            //{
            //    case 1:
            //        TXTRATIONSIZE.Visible = true;
            //        TXTRATIONO1.Visible = true;
            //        TXTRATIONSIZE.Text = ls[0].Trim().ToString();
            //        break;
            //    case 2:
            //        TXTSIZENO1.Visible = true;
            //        TXTSIZENO2.Visible = true;
            //        TXTRATIONO1.Visible = true;
            //        TXTRATIONO2.Visible = true;
            //        TXTSIZENO1.Text = ls[0].Trim().ToString();
            //        TXTSIZENO2.Text = ls[1].Trim().ToString();

            //        TXTQTY1.Text = ls1[0].Trim().ToString();
            //        TXTQTY2.Text = ls1[1].Trim().ToString();

            //        _tsizeqty = Convert.ToInt32(TXTQTY1.Text) + Convert.ToInt32(TXTQTY2.Text);
            //        _tsize = 2;
            //        break;
            //    case 3:
            //        TXTSIZENO1.Visible = true;
            //        TXTSIZENO2.Visible = true;
            //        TXTSIZENO3.Visible = true;
            //        TXTRATIONO1.Visible = true;
            //        TXTRATIONO2.Visible = true;
            //        TXTRATIONO3.Visible = true;

            //        TXTSIZENO1.Text = ls[0].Trim().ToString();
            //        TXTSIZENO2.Text = ls[1].Trim().ToString();
            //        TXTSIZENO3.Text = ls[2].Trim().ToString();


            //        TXTQTY1.Text = ls1[0].Trim().ToString();
            //        TXTQTY2.Text = ls1[1].Trim().ToString();
            //        TXTQTY3.Text = ls1[2].Trim().ToString();

            //        _tsizeqty = Convert.ToInt32(TXTQTY1.Text) + Convert.ToInt32(TXTQTY2.Text) + Convert.ToInt32(TXTQTY3.Text);
            //        _tsize = 3;
            //        break;
            //    case 4:
            //        TXTSIZENO1.Visible = true;
            //        TXTSIZENO2.Visible = true;
            //        TXTSIZENO3.Visible = true;
            //        TXTSIZENO4.Visible = true;

            //        TXTRATIONO1.Visible = true;
            //        TXTRATIONO2.Visible = true;
            //        TXTRATIONO3.Visible = true;
            //        TXTRATIONO4.Visible = true;


            //        TXTSIZENO1.Text = ls[0].Trim().ToString();
            //        TXTSIZENO2.Text = ls[1].Trim().ToString();
            //        TXTSIZENO3.Text = ls[2].Trim().ToString();
            //        TXTSIZENO4.Text = ls[3].Trim().ToString();

            //        TXTQTY1.Text = ls1[0].Trim().ToString();
            //        TXTQTY2.Text = ls1[1].Trim().ToString();
            //        TXTQTY3.Text = ls1[2].Trim().ToString();
            //        TXTQTY4.Text = ls1[3].Trim().ToString();

            //        _tsizeqty = Convert.ToInt32(TXTQTY1.Text) + Convert.ToInt32(TXTQTY2.Text) + Convert.ToInt32(TXTQTY3.Text) + Convert.ToInt32(TXTQTY4.Text);
            //        _tsize = 4;
            //        break;
            //    case 5:
            //        TXTSIZENO1.Visible = true;
            //        TXTSIZENO2.Visible = true;
            //        TXTSIZENO3.Visible = true;
            //        TXTSIZENO4.Visible = true;
            //        TXTSIZENO5.Visible = true;

            //        TXTRATIONO1.Visible = true;
            //        TXTRATIONO2.Visible = true;
            //        TXTRATIONO3.Visible = true;
            //        TXTRATIONO4.Visible = true;
            //        TXTRATIONO5.Visible = true;

            //        TXTSIZENO1.Text = ls[0].Trim().ToString();
            //        TXTSIZENO2.Text = ls[1].Trim().ToString();
            //        TXTSIZENO3.Text = ls[2].Trim().ToString();
            //        TXTSIZENO4.Text = ls[3].Trim().ToString();
            //        TXTSIZENO5.Text = ls[4].Trim().ToString();


            //        TXTQTY1.Text = ls1[0].Trim().ToString();
            //        TXTQTY2.Text = ls1[1].Trim().ToString();
            //        TXTQTY3.Text = ls1[2].Trim().ToString();
            //        TXTQTY4.Text = ls1[3].Trim().ToString();
            //        TXTQTY5.Text = ls1[4].Trim().ToString();

            //        _tsizeqty = Convert.ToInt32(TXTQTY1.Text) + Convert.ToInt32(TXTQTY2.Text) + Convert.ToInt32(TXTQTY3.Text) + Convert.ToInt32(TXTQTY4.Text) + Convert.ToInt32(TXTQTY5.Text);
            //        _tsize = 5;
            //        break;
            //    default:

            //        break;
            //}
        }
        private void GETNOOFBOX1(int p)
        {
            Int32 _noofsize = 0;
            _noofsize = Convert.ToInt32(p);
            TXTPSIZE1.Visible = false;
            TXTPSIZE2.Visible = false;
            TXTPSIZE3.Visible = false;
            TXTPSIZE4.Visible = false;
            TXTPSIZE5.Visible = false;
            TXTPSIZE6.Visible = false;
            TXTPSIZE7.Visible = false;
            TXTPSIZE8.Visible = false;
            TXTPSIZE9.Visible = false;
            TXTPSIZE10.Visible = false;
            TXTPSIZE11.Visible = false;

            TXTPQTY1.Visible = false;
            TXTPQTY2.Visible = false;
            TXTPQTY3.Visible = false;
            TXTPQTY4.Visible = false;
            TXTPQTY5.Visible = false;
            TXTPQTY6.Visible = false;
            TXTPQTY7.Visible = false;
            TXTPQTY8.Visible = false;
            TXTPQTY9.Visible = false;
            TXTPQTY10.Visible = false;
            TXTPQTY11.Visible = false;


            switch (_noofsize)
            {
                case 1:
                    TXTPSIZE1.Visible = true;
                    TXTPQTY1.Visible = true;
                    TXTPSIZE1.Text = ls[0].Trim().ToString();
                    TXTPQTY1.Text = ls1[0].Trim().ToString();

                    break;
                case 2:
                    TXTPSIZE1.Visible = true;
                    TXTPQTY1.Visible = true;
                    TXTPSIZE1.Text = ls[0].Trim().ToString();
                    TXTPQTY1.Text = ls1[0].Trim().ToString();

                    TXTPSIZE2.Visible = true;
                    TXTPQTY2.Visible = true;
                    TXTPSIZE2.Text = ls[1].Trim().ToString();
                    TXTPQTY2.Text = ls1[1].Trim().ToString();


                    break;
                case 3:
                    TXTPSIZE1.Visible = true;
                    TXTPQTY1.Visible = true;
                    TXTPSIZE1.Text = ls[0].Trim().ToString();
                    TXTPQTY1.Text = ls1[0].Trim().ToString();

                    TXTPSIZE2.Visible = true;
                    TXTPQTY2.Visible = true;
                    TXTPSIZE2.Text = ls[1].Trim().ToString();
                    TXTPQTY2.Text = ls1[1].Trim().ToString();

                    TXTPSIZE3.Visible = true;
                    TXTPQTY3.Visible = true;
                    TXTPSIZE3.Text = ls[2].Trim().ToString();
                    TXTPQTY3.Text = ls1[2].Trim().ToString();


                    break;
                case 4:
                    TXTPSIZE1.Visible = true;
                    TXTPQTY1.Visible = true;
                    TXTPSIZE1.Text = ls[0].Trim().ToString();
                    TXTPQTY1.Text = ls1[0].Trim().ToString();

                    TXTPSIZE2.Visible = true;
                    TXTPQTY2.Visible = true;
                    TXTPSIZE2.Text = ls[1].Trim().ToString();
                    TXTPQTY2.Text = ls1[1].Trim().ToString();

                    TXTPSIZE3.Visible = true;
                    TXTPQTY3.Visible = true;
                    TXTPSIZE3.Text = ls[2].Trim().ToString();
                    TXTPQTY3.Text = ls1[2].Trim().ToString();

                    TXTPSIZE4.Visible = true;
                    TXTPQTY4.Visible = true;
                    TXTPSIZE4.Text = ls[3].Trim().ToString();
                    TXTPQTY4.Text = ls1[3].Trim().ToString();



                    break;
                case 5:
                    TXTPSIZE1.Visible = true;
                    TXTPQTY1.Visible = true;
                    TXTPSIZE1.Text = ls[0].Trim().ToString();
                    TXTPQTY1.Text = ls1[0].Trim().ToString();

                    TXTPSIZE2.Visible = true;
                    TXTPQTY2.Visible = true;
                    TXTPSIZE2.Text = ls[1].Trim().ToString();
                    TXTPQTY2.Text = ls1[1].Trim().ToString();

                    TXTPSIZE3.Visible = true;
                    TXTPQTY3.Visible = true;
                    TXTPSIZE3.Text = ls[2].Trim().ToString();
                    TXTPQTY3.Text = ls1[2].Trim().ToString();

                    TXTPSIZE4.Visible = true;
                    TXTPQTY4.Visible = true;
                    TXTPSIZE4.Text = ls[3].Trim().ToString();
                    TXTPQTY4.Text = ls1[3].Trim().ToString();

                    TXTPSIZE5.Visible = true;
                    TXTPQTY5.Visible = true;
                    TXTPSIZE5.Text = ls[4].Trim().ToString();
                    TXTPQTY5.Text = ls1[4].Trim().ToString();


                    break;

                case 6:
                    TXTPSIZE1.Visible = true;
                    TXTPQTY1.Visible = true;
                    TXTPSIZE1.Text = ls[0].Trim().ToString();
                    TXTPQTY1.Text = ls1[0].Trim().ToString();

                    TXTPSIZE2.Visible = true;
                    TXTPQTY2.Visible = true;
                    TXTPSIZE2.Text = ls[1].Trim().ToString();
                    TXTPQTY2.Text = ls1[1].Trim().ToString();

                    TXTPSIZE3.Visible = true;
                    TXTPQTY3.Visible = true;
                    TXTPSIZE3.Text = ls[2].Trim().ToString();
                    TXTPQTY3.Text = ls1[2].Trim().ToString();

                    TXTPSIZE4.Visible = true;
                    TXTPQTY4.Visible = true;
                    TXTPSIZE4.Text = ls[3].Trim().ToString();
                    TXTPQTY4.Text = ls1[3].Trim().ToString();

                    TXTPSIZE5.Visible = true;
                    TXTPQTY5.Visible = true;
                    TXTPSIZE5.Text = ls[4].Trim().ToString();
                    TXTPQTY5.Text = ls1[4].Trim().ToString();

                    TXTPSIZE6.Visible = true;
                    TXTPQTY6.Visible = true;
                    TXTPSIZE6.Text = ls[5].Trim().ToString();
                    TXTPQTY6.Text = ls1[5].Trim().ToString();

                    break;
                case 7:
                    TXTPSIZE1.Visible = true;
                    TXTPQTY1.Visible = true;
                    TXTPSIZE1.Text = ls[0].Trim().ToString();
                    TXTPQTY1.Text = ls1[0].Trim().ToString();

                    TXTPSIZE2.Visible = true;
                    TXTPQTY2.Visible = true;
                    TXTPSIZE2.Text = ls[1].Trim().ToString();
                    TXTPQTY2.Text = ls1[1].Trim().ToString();

                    TXTPSIZE3.Visible = true;
                    TXTPQTY3.Visible = true;
                    TXTPSIZE3.Text = ls[2].Trim().ToString();
                    TXTPQTY3.Text = ls1[2].Trim().ToString();

                    TXTPSIZE4.Visible = true;
                    TXTPQTY4.Visible = true;
                    TXTPSIZE4.Text = ls[3].Trim().ToString();
                    TXTPQTY4.Text = ls1[3].Trim().ToString();

                    TXTPSIZE5.Visible = true;
                    TXTPQTY5.Visible = true;
                    TXTPSIZE5.Text = ls[4].Trim().ToString();
                    TXTPQTY5.Text = ls1[4].Trim().ToString();

                    TXTPSIZE6.Visible = true;
                    TXTPQTY6.Visible = true;
                    TXTPSIZE6.Text = ls[5].Trim().ToString();
                    TXTPQTY6.Text = ls1[5].Trim().ToString();

                    TXTPSIZE7.Visible = true;
                    TXTPQTY7.Visible = true;
                    TXTPSIZE7.Text = ls[6].Trim().ToString();
                    TXTPQTY7.Text = ls1[6].Trim().ToString();

                    break;
                case 8:
                    TXTPSIZE1.Visible = true;
                    TXTPQTY1.Visible = true;
                    TXTPSIZE1.Text = ls[0].Trim().ToString();
                    TXTPQTY1.Text = ls1[0].Trim().ToString();

                    TXTPSIZE2.Visible = true;
                    TXTPQTY2.Visible = true;
                    TXTPSIZE2.Text = ls[1].Trim().ToString();
                    TXTPQTY2.Text = ls1[1].Trim().ToString();

                    TXTPSIZE3.Visible = true;
                    TXTPQTY3.Visible = true;
                    TXTPSIZE3.Text = ls[2].Trim().ToString();
                    TXTPQTY3.Text = ls1[2].Trim().ToString();

                    TXTPSIZE4.Visible = true;
                    TXTPQTY4.Visible = true;
                    TXTPSIZE4.Text = ls[3].Trim().ToString();
                    TXTPQTY4.Text = ls1[3].Trim().ToString();

                    TXTPSIZE5.Visible = true;
                    TXTPQTY5.Visible = true;
                    TXTPSIZE5.Text = ls[4].Trim().ToString();
                    TXTPQTY5.Text = ls1[4].Trim().ToString();

                    TXTPSIZE6.Visible = true;
                    TXTPQTY6.Visible = true;
                    TXTPSIZE6.Text = ls[5].Trim().ToString();
                    TXTPQTY6.Text = ls1[5].Trim().ToString();

                    TXTPSIZE7.Visible = true;
                    TXTPQTY7.Visible = true;
                    TXTPSIZE7.Text = ls[6].Trim().ToString();
                    TXTPQTY7.Text = ls1[6].Trim().ToString();


                    TXTPSIZE8.Visible = true;
                    TXTPQTY8.Visible = true;
                    TXTPSIZE8.Text = ls[7].Trim().ToString();
                    TXTPQTY8.Text = ls1[7].Trim().ToString();


                    break;
                case 9:
                    TXTPSIZE1.Visible = true;
                    TXTPQTY1.Visible = true;
                    TXTPSIZE1.Text = ls[0].Trim().ToString();
                    TXTPQTY1.Text = ls1[0].Trim().ToString();

                    TXTPSIZE2.Visible = true;
                    TXTPQTY2.Visible = true;
                    TXTPSIZE2.Text = ls[1].Trim().ToString();
                    TXTPQTY2.Text = ls1[1].Trim().ToString();

                    TXTPSIZE3.Visible = true;
                    TXTPQTY3.Visible = true;
                    TXTPSIZE3.Text = ls[2].Trim().ToString();
                    TXTPQTY3.Text = ls1[2].Trim().ToString();

                    TXTPSIZE4.Visible = true;
                    TXTPQTY4.Visible = true;
                    TXTPSIZE4.Text = ls[3].Trim().ToString();
                    TXTPQTY4.Text = ls1[3].Trim().ToString();

                    TXTPSIZE5.Visible = true;
                    TXTPQTY5.Visible = true;
                    TXTPSIZE5.Text = ls[4].Trim().ToString();
                    TXTPQTY5.Text = ls1[4].Trim().ToString();

                    TXTPSIZE6.Visible = true;
                    TXTPQTY6.Visible = true;
                    TXTPSIZE6.Text = ls[5].Trim().ToString();
                    TXTPQTY6.Text = ls1[5].Trim().ToString();

                    TXTPSIZE7.Visible = true;
                    TXTPQTY7.Visible = true;
                    TXTPSIZE7.Text = ls[6].Trim().ToString();
                    TXTPQTY7.Text = ls1[6].Trim().ToString();


                    TXTPSIZE8.Visible = true;
                    TXTPQTY8.Visible = true;
                    TXTPSIZE8.Text = ls[7].Trim().ToString();
                    TXTPQTY8.Text = ls1[7].Trim().ToString();

                    TXTPSIZE9.Visible = true;
                    TXTPQTY9.Visible = true;
                    TXTPSIZE9.Text = ls[8].Trim().ToString();
                    TXTPQTY9.Text = ls1[8].Trim().ToString();

                    break;
                case 10:
                    TXTPSIZE1.Visible = true;
                    TXTPQTY1.Visible = true;
                    TXTPSIZE1.Text = ls[0].Trim().ToString();
                    TXTPQTY1.Text = ls1[0].Trim().ToString();

                    TXTPSIZE2.Visible = true;
                    TXTPQTY2.Visible = true;
                    TXTPSIZE2.Text = ls[1].Trim().ToString();
                    TXTPQTY2.Text = ls1[1].Trim().ToString();

                    TXTPSIZE3.Visible = true;
                    TXTPQTY3.Visible = true;
                    TXTPSIZE3.Text = ls[2].Trim().ToString();
                    TXTPQTY3.Text = ls1[2].Trim().ToString();

                    TXTPSIZE4.Visible = true;
                    TXTPQTY4.Visible = true;
                    TXTPSIZE4.Text = ls[3].Trim().ToString();
                    TXTPQTY4.Text = ls1[3].Trim().ToString();

                    TXTPSIZE5.Visible = true;
                    TXTPQTY5.Visible = true;
                    TXTPSIZE5.Text = ls[4].Trim().ToString();
                    TXTPQTY5.Text = ls1[4].Trim().ToString();

                    TXTPSIZE6.Visible = true;
                    TXTPQTY6.Visible = true;
                    TXTPSIZE6.Text = ls[5].Trim().ToString();
                    TXTPQTY6.Text = ls1[5].Trim().ToString();

                    TXTPSIZE7.Visible = true;
                    TXTPQTY7.Visible = true;
                    TXTPSIZE7.Text = ls[6].Trim().ToString();
                    TXTPQTY7.Text = ls1[6].Trim().ToString();


                    TXTPSIZE8.Visible = true;
                    TXTPQTY8.Visible = true;
                    TXTPSIZE8.Text = ls[7].Trim().ToString();
                    TXTPQTY8.Text = ls1[7].Trim().ToString();

                    TXTPSIZE9.Visible = true;
                    TXTPQTY9.Visible = true;
                    TXTPSIZE9.Text = ls[8].Trim().ToString();
                    TXTPQTY9.Text = ls1[8].Trim().ToString();

                    TXTPSIZE10.Visible = true;
                    TXTPQTY10.Visible = true;
                    TXTPSIZE10.Text = ls[9].Trim().ToString();
                    TXTPQTY10.Text = ls1[9].Trim().ToString();

                    break;
                case 11:
                    TXTPSIZE1.Visible = true;
                    TXTPQTY1.Visible = true;
                    TXTPSIZE1.Text = ls[0].Trim().ToString();
                    TXTPQTY1.Text = ls1[0].Trim().ToString();

                    TXTPSIZE2.Visible = true;
                    TXTPQTY2.Visible = true;
                    TXTPSIZE2.Text = ls[1].Trim().ToString();
                    TXTPQTY2.Text = ls1[1].Trim().ToString();

                    TXTPSIZE3.Visible = true;
                    TXTPQTY3.Visible = true;
                    TXTPSIZE3.Text = ls[2].Trim().ToString();
                    TXTPQTY3.Text = ls1[2].Trim().ToString();

                    TXTPSIZE4.Visible = true;
                    TXTPQTY4.Visible = true;
                    TXTPSIZE4.Text = ls[3].Trim().ToString();
                    TXTPQTY4.Text = ls1[3].Trim().ToString();

                    TXTPSIZE5.Visible = true;
                    TXTPQTY5.Visible = true;
                    TXTPSIZE5.Text = ls[4].Trim().ToString();
                    TXTPQTY5.Text = ls1[4].Trim().ToString();

                    TXTPSIZE6.Visible = true;
                    TXTPQTY6.Visible = true;
                    TXTPSIZE6.Text = ls[5].Trim().ToString();
                    TXTPQTY6.Text = ls1[5].Trim().ToString();

                    TXTPSIZE7.Visible = true;
                    TXTPQTY7.Visible = true;
                    TXTPSIZE7.Text = ls[6].Trim().ToString();
                    TXTPQTY7.Text = ls1[6].Trim().ToString();


                    TXTPSIZE8.Visible = true;
                    TXTPQTY8.Visible = true;
                    TXTPSIZE8.Text = ls[7].Trim().ToString();
                    TXTPQTY8.Text = ls1[7].Trim().ToString();

                    TXTPSIZE9.Visible = true;
                    TXTPQTY9.Visible = true;
                    TXTPSIZE9.Text = ls[8].Trim().ToString();
                    TXTPQTY9.Text = ls1[8].Trim().ToString();

                    TXTPSIZE10.Visible = true;
                    TXTPQTY10.Visible = true;
                    TXTPSIZE10.Text = ls[9].Trim().ToString();
                    TXTPQTY10.Text = ls1[9].Trim().ToString();

                    TXTPSIZE11.Visible = true;
                    TXTPQTY11.Visible = true;
                    TXTPSIZE11.Text = ls[10].Trim().ToString();
                    TXTPQTY11.Text = ls1[10].Trim().ToString();


                    break;

                default:

                    break;
            }
        }

        private void gvsizewiseqtydeleverwise_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvsizewiseqtydeleverwise.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvsizewiseqtydeleverwise.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            tlblPriceTotal.Text = sumNumbers.ToString();
            //tlblSelectedCellsTotal.Text = "Total Selected: " + gvpklist.SelectedCells.Count.ToString();
        }

        private void rbtsingle_CheckedChanged(object sender, EventArgs e)
        {
            rbtsolidsize.Visible = true;
            groupBox1.Visible = false;
            //if (rbtsingle.Checked == true)
            //{
            //    groupBox1.Text = rbtsingle.Text.Trim().ToUpper();
            //    groupBox1.Visible = true;
            //    btnratio.Text = rbtsingle.Text.Trim().ToUpper();

            //    lblTsize.Text = gvsizewiseqtydeleverwise.SelectedCells.Count.ToString();

            //}
        }

        private void gvsizewiseqtydeleverwise_Click(object sender, EventArgs e)
        {
            selectedgrivcellvalue();
        }

        private void gvsizewiseqtydeleverwise_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {

            Common.RowPostPaint(sender, e);
        }

        private void TXTUNITBOX_Leave(object sender, EventArgs e)
        {
            if (TXTUNITBOX.Text != "")
            {
                LBLTOTALCRT.Text = Convert.ToString(Convert.ToInt32(tlblPriceTotal.Text) / Convert.ToInt32(TXTUNITBOX.Text));
            }
        }

        private void gvpowisebrifqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        public Int32 _GETTOTALRATIO(Int32 _R1, Int32 _R2, Int32 _R3, Int32 _R4, Int32 _R5)
        {
            Int32 _TOTALRATIO = 0;
            //_TOTALRATIO = _R1 + _R2 + _R3 + _R4 + _R5;
            //LBLTOTALRATIO.Text = _TOTALRATIO.ToString();
            return _TOTALRATIO;
        }
        public Int32 _GETTOTALRATIO_QTY(Int32 _R1, Int32 _R2, Int32 _R3, Int32 _R4, Int32 _R5)
        {
            Int32 _TOTALRATIOQTY = 0;
            _TOTALRATIOQTY = _R1 + _R2 + _R3 + _R4 + _R5;
            ////lbltotalratioqty.Text = _TOTALRATIOQTY.ToString();
            //LBLPERCRTNPCS.Text = Convert.ToString(Convert.ToInt32(lbltotalratioqty.Text) / Convert.ToInt32(LBLTOTALRATIO.Text));
            //lblactualrequiredcrtn.Text = Convert.ToString(Convert.ToInt32(lbltotalratioqty.Text) / Convert.ToInt32(LBLPERCRTNPCS.Text));
            ////LBLTOTALRATIO.Text = Convert.ToString(Convert.ToInt32(lbltotalratioqty.Text) / Convert.ToInt32(LBLTOTALRATIO.Text));
            return _TOTALRATIOQTY;

        }
        //private void TXTRATIONO1_Leave(object sender, EventArgs e)
        //{
        //    if (TXTRATIONO1.Text == "") { TXTRATIONO1.Text = "0"; }
        //    _GETTOTALRATIO(Convert.ToInt32(TXTRATIONO1.Text), 0, 0, 0, 0);

        //}

        //private void TXTRATIONO2_Leave(object sender, EventArgs e)
        //{
        //    if (TXTRATIONO2.Text == "") { TXTRATIONO2.Text = "0"; }
        //    _GETTOTALRATIO(Convert.ToInt32(TXTRATIONO1.Text), Convert.ToInt32(TXTRATIONO2.Text), 0, 0, 0);
        //}

        //private void TXTRATIONO3_Leave(object sender, EventArgs e)
        //{
        //    if (TXTRATIONO3.Text == "") { TXTRATIONO3.Text = "0"; }
        //    _GETTOTALRATIO(Convert.ToInt32(TXTRATIONO1.Text), Convert.ToInt32(TXTRATIONO2.Text), Convert.ToInt32(TXTRATIONO3.Text), 0, 0);
        //}

        //private void TXTRATIONO4_Leave(object sender, EventArgs e)
        //{
        //    if (TXTRATIONO4.Text == "") { TXTRATIONO4.Text = "0"; }
        //    _GETTOTALRATIO(Convert.ToInt32(TXTRATIONO1.Text), Convert.ToInt32(TXTRATIONO2.Text), Convert.ToInt32(TXTRATIONO3.Text), Convert.ToInt32(TXTRATIONO4.Text), 0);
        //}

        //private void TXTRATIONO5_Leave(object sender, EventArgs e)
        //{
        //    if (TXTRATIONO5.Text == "") { TXTRATIONO5.Text = "0"; }
        //    _GETTOTALRATIO(Convert.ToInt32(TXTRATIONO1.Text), Convert.ToInt32(TXTRATIONO2.Text), Convert.ToInt32(TXTRATIONO3.Text), Convert.ToInt32(TXTRATIONO4.Text), Convert.ToInt32(TXTRATIONO5.Text));
        //}

        //private void TXTQTY1_Leave(object sender, EventArgs e)
        //{
        //    if (TXTQTY1.Text == "") { TXTQTY1.Text = "0"; }
        //    _GETTOTALRATIO_QTY(Convert.ToInt32(TXTQTY1.Text), 0, 0, 0, 0);
        //}

        //private void TXTQTY2_Leave(object sender, EventArgs e)
        //{
        //    if (TXTQTY2.Text == "") { TXTQTY2.Text = "0"; }
        //    _GETTOTALRATIO_QTY(Convert.ToInt32(TXTQTY1.Text), Convert.ToInt32(TXTQTY2.Text), 0, 0, 0);
        //}

        //private void TXTQTY3_Leave(object sender, EventArgs e)
        //{
        //    if (TXTQTY3.Text == "") { TXTQTY3.Text = "0"; }
        //    _GETTOTALRATIO_QTY(Convert.ToInt32(TXTQTY1.Text), Convert.ToInt32(TXTQTY2.Text), Convert.ToInt32(TXTQTY3.Text), 0, 0);
        //}

        //private void TXTQTY4_Leave(object sender, EventArgs e)
        //{
        //    if (TXTQTY4.Text == "") { TXTQTY4.Text = "0"; }
        //    _GETTOTALRATIO_QTY(Convert.ToInt32(TXTQTY1.Text), Convert.ToInt32(TXTQTY2.Text), Convert.ToInt32(TXTQTY3.Text), Convert.ToInt32(TXTQTY4.Text), 0);
        //}

        //private void TXTQTY5_Leave(object sender, EventArgs e)
        //{
        //    if (TXTQTY5.Text == "") { TXTQTY5.Text = "0"; }
        //    _GETTOTALRATIO_QTY(Convert.ToInt32(TXTQTY1.Text), Convert.ToInt32(TXTQTY2.Text), Convert.ToInt32(TXTQTY3.Text), Convert.ToInt32(TXTQTY4.Text), Convert.ToInt32(TXTQTY5.Text));
        //}

        private void btncreaterationwise_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //Int32 _balqty = 0;



            //for (int C = 1; C <= _tcrtn; C++)
            //{
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dtgetid = new DataTable();
            //    string _rsize = string.Empty;
            //    _startincartno1 = _endingcartno1;
            //    _endingcartno1 = _endingcartno1 + Convert.ToInt32(1);
            //    string _cartondigit = string.Empty;
            //    Int32 _cn = 0;
            //    _cartondigit = Convert.ToInt32(_startincartno1 + 1).ToString();
            //    _cn = _startincartno1 + 1;

            //    for (int C1 = 1; C1 <= _tsize; C1++)
            //    {
            //        if (C1 == 1) { _rsize = TXTRATIONSIZE.Text; }
            //        if (C1 == 2) { _rsize = TXTRATIOSIZE2.Text; }
            //        if (C1 == 3) { _rsize = TXTRATIOSIZE3.Text; }


            //        dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _rsize.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            //        Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

            //        _balqty = Convert.ToInt32(_csizeqty);
            //        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            //        {
            //            cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
            //            size = _rsize,
            //            tempshiftqty = _balqty,
            //            unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
            //            cartonfrom = _cn,
            //            cartonto = _cn,
            //            packtype = "CARTNO",
            //            partycuttingid = _partycuttingid,
            //            invoiceno = null,
            //            waist = dtgetid.Rows[0]["waist"].ToString(),
            //            inseam = dtgetid.Rows[0]["inseam"].ToString(),
            //            //balancepackqty = _balqty,
            //            hitid = Convert.ToInt32(LBLHITID.Text),
            //            pono = Convert.ToInt32(txtpo_marker.Text),
            //            poid = Convert.ToInt32(lblpoid.Text),
            //            markerid = Convert.ToInt32(lblasoshitid.Text),
            //            cartondigit = _cartondigit,
            //        };

            //        context.packingitemlists.InsertOnSubmit(pk);
            //        context.SubmitChanges();
            //        var update = (from x in context.partywisecuttingdetails
            //                      where x.partycuttingid == _partycuttingid
            //                      select x).ToList();
            //        if (update.Count() > 0)
            //        {

            //            foreach (App_Code.partywisecuttingdetail pk1 in update)
            //            {
            //                pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
            //                pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_csizeqty);
            //                context.SubmitChanges();
            //            }
            //        }
            //    }
            //}
            //MessageBox.Show("DATA ENTERED SUCCESSFULLY");

            //bind_pklist();
            //bind_pklist_balancepklist();
            //packingprintformat();
            //gettableformatesize_SENDINGMAIL();
        }
        private void gvtopmainpackinglist_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvbalancepackinglist_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        public void finalupdateqty()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            foreach (DataGridViewCell cell in gvtopmainpackinglist.SelectedCells)
            {
                DataTable dtwaist = new DataTable();
                BAL_booking bal = new BAL_booking();
                string _QTY = string.Empty;

                Int32 _partycuttid = 0;

                //string _SIZE = gvpackqty.Columns[dtwaist.Rows[j]["WAIST"].ToString().Trim()].Index; 
                // string _SIZE = dtwaist.Rows[j]["WAIST"].ToString().Trim();
                int _COLUMNSINDEX = 0;
                string _SIZE = (gvtopmainpackinglist.Columns[cell.ColumnIndex].HeaderText.Trim());

                //string size = gvpackqty[_SIZE, cell.RowIndex].Value.ToString();
                string _cartfrom = gvtopmainpackinglist[0, cell.RowIndex].Value.ToString();
                string _cartto = gvtopmainpackinglist[1, cell.RowIndex].Value.ToString();
                string _inseam = gvtopmainpackinglist[3, cell.RowIndex].Value.ToString();

                var pkid = (from x in context.partywisecuttingdetails
                            where x.waist == _SIZE && x.inseam == _inseam.Trim() && x.pono == txtpo_marker.Text.Trim() && x.color == lblcolorname.Text.Trim() && x.markerid == Convert.ToInt32(lblmarkerid.Text)
                            select x).ToList();
                if (pkid.Count() > 0)
                {
                    _partycuttid = pkid[0].partycuttingid;


                    Int32 _BALQTY = 0;
                    _QTY = gvtopmainpackinglist.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString().Trim();
                    if (_QTY == "") { _QTY = "0"; }
                    if (_QTY != "0")
                    {
                        var update1 = (from x in context.packingitemlists
                                       where x.partycuttingid == _partycuttid
                                       select x).ToList();
                        if (update1.Count() > 0)
                        {
                            if (Convert.ToInt32(_QTY) < Convert.ToInt32(update1[0].tempshiftqty))
                            {
                                _BALQTY = Convert.ToInt32(update1[0].tempshiftqty) - Convert.ToInt32(_QTY);

                                foreach (App_Code.packingitemlist pk in update1)
                                {
                                    pk.tempshiftqty = pk.tempshiftqty - _BALQTY;
                                    context.SubmitChanges();
                                }


                                var update = (from x in context.partywisecuttingdetails
                                              where x.partycuttingid == _partycuttid
                                              select x).ToList();
                                if (update.Count() > 0)
                                {
                                    foreach (App_Code.partywisecuttingdetail pk in update)
                                    {
                                        pk.totalbalfinalqty = pk.totalbalfinalqty + Convert.ToInt32(_BALQTY);
                                        context.SubmitChanges();
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("NOT ALLOWED");
                                gvtopmainpackinglist.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value = _QTY.ToString();

                            }

                        }
                    }
                }
            }
            MessageBox.Show("DATA UPDATED SUCCESSFULLY");

        }
        private void button4_Click(object sender, EventArgs e)
        {
            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "CARD BOARD PRINT?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                Int32 i = 0;
                //dtreport = dtmain;

                Int32 _lpoitemid = 0;


                dtreport = bal.cardboard1("cardboard", Convert.ToInt32(lblpoid.Text));
                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PACKING LIST";
                    this.Enabled = true;

                    rptViewer r = new rptViewer();
                    if (checkBox6.Checked == false)
                    {
                        r.View_Report_PONO("CARDBOARDPACKINGLIST", "", dtreport, "L");
                        r.Show();
                    }
                    else
                    {
                        r.View_Report_PONO("Copy (2) of CARDBOARDPACKINGLIST.rpt", "", dtreport, "L");
                        r.Show();
                    }


                }

                this.Text = "PACKING LIST";
                this.Enabled = true;

            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //finalupdateqty();
            //packingprintformat();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            Int32 _tempshiftqty = 0;
            if (Validation_BetweenShipQtyAndCutQtyLive().Equals(false))
            {
                if (gvlivepklist.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvlivepklist.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvlivepklist.SelectedRows[k].Index;

                        Int32 _PKID = 0;
                        _PKID = Convert.ToInt32(gvlivepklist["ID", selectedIndex].Value.ToString());
                        Int32 _qty = 0;
                        _qty = Convert.ToInt32(gvlivepklist["qty", selectedIndex].Value.ToString());

                        Int32 _pkitemid = 0;
                        _pkitemid = Convert.ToInt32(gvlivepklist["ID2", selectedIndex].Value.ToString());


                        //decimal _GW = 0;
                        //_GW = Convert.ToDecimal(gvlivepklist["GW", selectedIndex].Value.ToString());

                        Int32 _no1 = 0;
                        _no1 = Convert.ToInt32(gvlivepklist["number", selectedIndex].Value.ToString());

                        context = new garment_erp2.App_Code.erpdbDataContext();

                        dt = bal.updatepackinggoods_shd("updatepackinggoodsnumber", Convert.ToInt32(_PKID), Convert.ToInt32(_qty), Convert.ToDecimal(TXTGGW.Text), txtshadno.Text.Trim());
                        dt = bal.updatepackinggoods1("updatepackinggoodsnumber_PKITEMID", Convert.ToInt32(_pkitemid), Convert.ToInt32(_qty), Convert.ToDecimal(TXTGGW.Text));
                        dt = bal.updatepackinggoods11("updatepackinggoodsnumber1", Convert.ToInt32(_PKID), Convert.ToInt32(_qty), Convert.ToDecimal(TXTGGW.Text), _no1);


                        LBLACTUALQTYSHIP.Text = _tempshiftqty.ToString();

                    }
                    livepacking(); GETSUMMARYPOPACKED();
                }
                MessageBox.Show("final packed qty updated");


                GETSUMMARYPOPACKED();
            }
        }

        private void tabPage5_Click(object sender, EventArgs e)
        {

        }

        private void TXTPSIZE11_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnaddselectedcellvalue_Click(object sender, EventArgs e)
        {
            selectedgrivcellvalue1();
        }


        private void TXTUBOX_Leave(object sender, EventArgs e)
        {
            if (TXTUNITBOX.Text != "")
            {
                if (TXTPQTY1.Text == "") { TXTPQTY1.Text = "0"; }
                if (TXTPQTY2.Text == "") { TXTPQTY2.Text = "0"; }
                if (TXTPQTY3.Text == "") { TXTPQTY3.Text = "0"; }
                if (TXTPQTY4.Text == "") { TXTPQTY4.Text = "0"; }
                if (TXTPQTY5.Text == "") { TXTPQTY5.Text = "0"; }
                if (TXTPQTY6.Text == "") { TXTPQTY6.Text = "0"; }
                if (TXTPQTY7.Text == "") { TXTPQTY7.Text = "0"; }
                if (TXTPQTY8.Text == "") { TXTPQTY8.Text = "0"; }
                if (TXTPQTY9.Text == "") { TXTPQTY9.Text = "0"; }
                if (TXTPQTY10.Text == "") { TXTPQTY10.Text = "0"; }
                if (TXTPQTY11.Text == "") { TXTPQTY11.Text = "0"; }


                if (txtbalqty1.Text == "") { txtbalqty1.Text = "0"; }
                if (txtbalqty2.Text == "") { txtbalqty2.Text = "0"; }
                if (txtbalqty3.Text == "") { txtbalqty3.Text = "0"; }
                if (txtbalqty4.Text == "") { txtbalqty4.Text = "0"; }
                if (txtbalqty5.Text == "") { txtbalqty5.Text = "0"; }
                if (txtbalqty6.Text == "") { txtbalqty6.Text = "0"; }
                if (txtbalqty7.Text == "") { txtbalqty7.Text = "0"; }
                if (txtbalqty8.Text == "") { txtbalqty8.Text = "0"; }
                if (txtbalqty9.Text == "") { txtbalqty9.Text = "0"; }
                if (txtbalqty10.Text == "") { txtbalqty10.Text = "0"; }
                if (txtbalqty11.Text == "") { txtbalqty11.Text = "0"; }

                txtbalqty1.Text = Convert.ToString(Convert.ToInt32(TXTPQTY1.Text) - Convert.ToInt32(TXTUNITBOX.Text));
                txtbalqty2.Text = Convert.ToString(Convert.ToInt32(TXTPQTY2.Text) - Convert.ToInt32(TXTUNITBOX.Text));
                txtbalqty3.Text = Convert.ToString(Convert.ToInt32(TXTPQTY3.Text) - Convert.ToInt32(TXTUNITBOX.Text));
                txtbalqty4.Text = Convert.ToString(Convert.ToInt32(TXTPQTY4.Text) - Convert.ToInt32(TXTUNITBOX.Text));
                txtbalqty5.Text = Convert.ToString(Convert.ToInt32(TXTPQTY5.Text) - Convert.ToInt32(TXTUNITBOX.Text));
                txtbalqty6.Text = Convert.ToString(Convert.ToInt32(TXTPQTY6.Text) - Convert.ToInt32(TXTUNITBOX.Text));
                txtbalqty7.Text = Convert.ToString(Convert.ToInt32(TXTPQTY7.Text) - Convert.ToInt32(TXTUNITBOX.Text));
                txtbalqty8.Text = Convert.ToString(Convert.ToInt32(TXTPQTY8.Text) - Convert.ToInt32(TXTUNITBOX.Text));
                txtbalqty9.Text = Convert.ToString(Convert.ToInt32(TXTPQTY9.Text) - Convert.ToInt32(TXTUNITBOX.Text));
                txtbalqty10.Text = Convert.ToString(Convert.ToInt32(TXTPQTY10.Text) - Convert.ToInt32(TXTUNITBOX.Text));
                txtbalqty11.Text = Convert.ToString(Convert.ToInt32(TXTPQTY11.Text) - Convert.ToInt32(TXTUNITBOX.Text));


                TXTCRT1.Text = Convert.ToString(Convert.ToInt32(TXTPQTY1.Text) / Convert.ToInt32(TXTUNITBOX.Text));
                TXTCRT2.Text = Convert.ToString(Convert.ToInt32(TXTPQTY2.Text) / Convert.ToInt32(TXTUNITBOX.Text));
                TXTCRT3.Text = Convert.ToString(Convert.ToInt32(TXTPQTY3.Text) / Convert.ToInt32(TXTUNITBOX.Text));
                TXTCRT4.Text = Convert.ToString(Convert.ToInt32(TXTPQTY4.Text) / Convert.ToInt32(TXTUNITBOX.Text));
                TXTCRT5.Text = Convert.ToString(Convert.ToInt32(TXTPQTY5.Text) / Convert.ToInt32(TXTUNITBOX.Text));
                TXTCRT6.Text = Convert.ToString(Convert.ToInt32(TXTPQTY6.Text) / Convert.ToInt32(TXTUNITBOX.Text));
                TXTCRT7.Text = Convert.ToString(Convert.ToInt32(TXTPQTY7.Text) / Convert.ToInt32(TXTUNITBOX.Text));
                TXTCRT8.Text = Convert.ToString(Convert.ToInt32(TXTPQTY8.Text) / Convert.ToInt32(TXTUNITBOX.Text));
                TXTCRT9.Text = Convert.ToString(Convert.ToInt32(TXTPQTY9.Text) / Convert.ToInt32(TXTUNITBOX.Text));
                TXTCRT10.Text = Convert.ToString(Convert.ToInt32(TXTPQTY10.Text) / Convert.ToInt32(TXTUNITBOX.Text));
                TXTCRT11.Text = Convert.ToString(Convert.ToInt32(TXTPQTY11.Text) / Convert.ToInt32(TXTUNITBOX.Text));


                txtbalqty1.Text = Convert.ToString((Convert.ToInt32(TXTPQTY1.Text)) - ((Convert.ToInt32(TXTCRT1.Text) * Convert.ToInt32(TXTUNITBOX.Text))));
                txtbalqty2.Text = Convert.ToString((Convert.ToInt32(TXTPQTY2.Text)) - ((Convert.ToInt32(TXTCRT2.Text) * Convert.ToInt32(TXTUNITBOX.Text))));
                txtbalqty3.Text = Convert.ToString((Convert.ToInt32(TXTPQTY3.Text)) - ((Convert.ToInt32(TXTCRT3.Text) * Convert.ToInt32(TXTUNITBOX.Text))));
                txtbalqty4.Text = Convert.ToString((Convert.ToInt32(TXTPQTY4.Text)) - ((Convert.ToInt32(TXTCRT4.Text) * Convert.ToInt32(TXTUNITBOX.Text))));
                txtbalqty5.Text = Convert.ToString((Convert.ToInt32(TXTPQTY5.Text)) - ((Convert.ToInt32(TXTCRT5.Text) * Convert.ToInt32(TXTUNITBOX.Text))));
                txtbalqty6.Text = Convert.ToString((Convert.ToInt32(TXTPQTY6.Text)) - ((Convert.ToInt32(TXTCRT6.Text) * Convert.ToInt32(TXTUNITBOX.Text))));
                txtbalqty7.Text = Convert.ToString((Convert.ToInt32(TXTPQTY7.Text)) - ((Convert.ToInt32(TXTCRT7.Text) * Convert.ToInt32(TXTUNITBOX.Text))));
                txtbalqty8.Text = Convert.ToString((Convert.ToInt32(TXTPQTY8.Text)) - ((Convert.ToInt32(TXTCRT8.Text) * Convert.ToInt32(TXTUNITBOX.Text))));
                txtbalqty9.Text = Convert.ToString((Convert.ToInt32(TXTPQTY9.Text)) - ((Convert.ToInt32(TXTCRT9.Text) * Convert.ToInt32(TXTUNITBOX.Text))));
                txtbalqty10.Text = Convert.ToString((Convert.ToInt32(TXTPQTY10.Text)) - ((Convert.ToInt32(TXTCRT10.Text) * Convert.ToInt32(TXTUNITBOX.Text))));
                txtbalqty11.Text = Convert.ToString((Convert.ToInt32(TXTPQTY11.Text)) - ((Convert.ToInt32(TXTCRT11.Text) * Convert.ToInt32(TXTUNITBOX.Text))));

            }
        }
        public void createlayer_2()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;


            BAL_booking bal = new BAL_booking();
            DataTable dtgetid = new DataTable();

            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE2.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

            string _cartondigit = string.Empty;

            _balqty = Convert.ToInt32(txtbalqty1.Text);
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE2.Text,
                tempshiftqty = Convert.ToInt32(txtbalqty2.Text),
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUBOX.Text),
                cartonfrom = Convert.ToInt32(txtasossplcrtn.Text),
                cartonto = Convert.ToInt32(txtasossplcrtn.Text),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = txtasossplcrtn.Text.Trim(),

            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
            var updatedigit = (from x in context.packingitemlists
                               where x.pkitemid == pk.pkitemid
                               select x).ToList();
            if (updatedigit.Count() > 0)
            {

                App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                {
                    isactive = true,
                    number = Convert.ToInt32(txtasossplcrtn.Text),
                    pkitemid = pk.pkitemid,
                    status = "PACKING PROCESS",
                    qty = Convert.ToInt32(txtbalqty2.Text),

                };
                context.packingitemlistnumbers.InsertOnSubmit(n);
                context.SubmitChanges();

            }

            var update = (from x in context.partywisecuttingdetails
                          where x.partycuttingid == _partycuttingid
                          select x).ToList();
            if (update.Count() > 0)
            {

                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(txtbalqty2.Text);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(txtbalqty2.Text);
                    context.SubmitChanges();
                }
            }
        }
        public void createlayer_3()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;


            BAL_booking bal = new BAL_booking();
            DataTable dtgetid = new DataTable();

            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE3.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

            string _cartondigit = string.Empty;

            _balqty = Convert.ToInt32(txtbalqty3.Text);
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE3.Text,
                tempshiftqty = Convert.ToInt32(txtbalqty3.Text),
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUBOX.Text),
                cartonfrom = Convert.ToInt32(txtasossplcrtn.Text),
                cartonto = Convert.ToInt32(txtasossplcrtn.Text),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = txtasossplcrtn.Text.Trim(),

            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
            var updatedigit = (from x in context.packingitemlists
                               where x.pkitemid == pk.pkitemid
                               select x).ToList();
            if (updatedigit.Count() > 0)
            {

                App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                {
                    isactive = true,
                    number = Convert.ToInt32(txtasossplcrtn.Text),
                    pkitemid = pk.pkitemid,
                    status = "PACKING PROCESS",
                    qty = Convert.ToInt32(txtbalqty3.Text),

                };
                context.packingitemlistnumbers.InsertOnSubmit(n);
                context.SubmitChanges();

            }

            var update = (from x in context.partywisecuttingdetails
                          where x.partycuttingid == _partycuttingid
                          select x).ToList();
            if (update.Count() > 0)
            {

                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(txtbalqty3.Text);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(txtbalqty3.Text);
                    context.SubmitChanges();
                }
            }

        }
        public void createlayer_4()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;


            BAL_booking bal = new BAL_booking();
            DataTable dtgetid = new DataTable();

            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE4.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

            string _cartondigit = string.Empty;

            _balqty = Convert.ToInt32(txtbalqty1.Text);
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE4.Text,
                tempshiftqty = Convert.ToInt32(txtbalqty4.Text),
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUBOX.Text),
                cartonfrom = Convert.ToInt32(txtasossplcrtn.Text),
                cartonto = Convert.ToInt32(txtasossplcrtn.Text),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = txtasossplcrtn.Text.Trim(),

            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
            var updatedigit = (from x in context.packingitemlists
                               where x.pkitemid == pk.pkitemid
                               select x).ToList();
            if (updatedigit.Count() > 0)
            {

                App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                {
                    isactive = true,
                    number = Convert.ToInt32(txtasossplcrtn.Text),
                    pkitemid = pk.pkitemid,
                    status = "PACKING PROCESS",
                    qty = Convert.ToInt32(txtbalqty4.Text),

                };
                context.packingitemlistnumbers.InsertOnSubmit(n);
                context.SubmitChanges();

            }

            var update = (from x in context.partywisecuttingdetails
                          where x.partycuttingid == _partycuttingid
                          select x).ToList();
            if (update.Count() > 0)
            {

                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(txtbalqty4.Text);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(txtbalqty4.Text);
                    context.SubmitChanges();
                }
            }
        }

        public void createlayer_5()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;


            BAL_booking bal = new BAL_booking();
            DataTable dtgetid = new DataTable();

            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE5.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

            string _cartondigit = string.Empty;

            _balqty = Convert.ToInt32(txtbalqty5.Text);
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE5.Text,
                tempshiftqty = Convert.ToInt32(txtbalqty5.Text),
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUBOX.Text),
                cartonfrom = Convert.ToInt32(txtasossplcrtn.Text),
                cartonto = Convert.ToInt32(txtasossplcrtn.Text),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = txtasossplcrtn.Text.Trim(),

            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
            var updatedigit = (from x in context.packingitemlists
                               where x.pkitemid == pk.pkitemid
                               select x).ToList();
            if (updatedigit.Count() > 0)
            {

                App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                {
                    isactive = true,
                    number = Convert.ToInt32(txtasossplcrtn.Text),
                    pkitemid = pk.pkitemid,
                    status = "PACKING PROCESS",
                    qty = Convert.ToInt32(txtbalqty5.Text),

                };
                context.packingitemlistnumbers.InsertOnSubmit(n);
                context.SubmitChanges();

            }

            var update = (from x in context.partywisecuttingdetails
                          where x.partycuttingid == _partycuttingid
                          select x).ToList();
            if (update.Count() > 0)
            {

                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(txtbalqty5.Text);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(txtbalqty5.Text);
                    context.SubmitChanges();
                }
            }
        }
        public void createlayer_6()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;


            BAL_booking bal = new BAL_booking();
            DataTable dtgetid = new DataTable();

            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE6.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

            string _cartondigit = string.Empty;

            _balqty = Convert.ToInt32(txtbalqty6.Text);
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE6.Text,
                tempshiftqty = Convert.ToInt32(txtbalqty6.Text),
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUBOX.Text),
                cartonfrom = Convert.ToInt32(txtasossplcrtn.Text),
                cartonto = Convert.ToInt32(txtasossplcrtn.Text),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = txtasossplcrtn.Text.Trim(),

            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
            var updatedigit = (from x in context.packingitemlists
                               where x.pkitemid == pk.pkitemid
                               select x).ToList();
            if (updatedigit.Count() > 0)
            {

                App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                {
                    isactive = true,
                    number = Convert.ToInt32(txtasossplcrtn.Text),
                    pkitemid = pk.pkitemid,
                    status = "PACKING PROCESS",
                    qty = Convert.ToInt32(txtbalqty6.Text),

                };
                context.packingitemlistnumbers.InsertOnSubmit(n);
                context.SubmitChanges();

            }

            var update = (from x in context.partywisecuttingdetails
                          where x.partycuttingid == _partycuttingid
                          select x).ToList();
            if (update.Count() > 0)
            {

                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(txtbalqty6.Text);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(txtbalqty6.Text);
                    context.SubmitChanges();
                }
            }
        }
        public void createlayer_7()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;


            BAL_booking bal = new BAL_booking();
            DataTable dtgetid = new DataTable();

            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE7.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

            string _cartondigit = string.Empty;

            _balqty = Convert.ToInt32(txtbalqty6.Text);
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE7.Text,
                tempshiftqty = Convert.ToInt32(txtbalqty7.Text),
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUBOX.Text),
                cartonfrom = Convert.ToInt32(txtasossplcrtn.Text),
                cartonto = Convert.ToInt32(txtasossplcrtn.Text),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = txtasossplcrtn.Text.Trim(),

            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
            var updatedigit = (from x in context.packingitemlists
                               where x.pkitemid == pk.pkitemid
                               select x).ToList();
            if (updatedigit.Count() > 0)
            {

                App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                {
                    isactive = true,
                    number = Convert.ToInt32(txtasossplcrtn.Text),
                    pkitemid = pk.pkitemid,
                    status = "PACKING PROCESS",
                    qty = Convert.ToInt32(txtbalqty7.Text),

                };
                context.packingitemlistnumbers.InsertOnSubmit(n);
                context.SubmitChanges();

            }

            var update = (from x in context.partywisecuttingdetails
                          where x.partycuttingid == _partycuttingid
                          select x).ToList();
            if (update.Count() > 0)
            {

                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(txtbalqty7.Text);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(txtbalqty7.Text);
                    context.SubmitChanges();
                }
            }
        }
        public void createlayer_8()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;


            BAL_booking bal = new BAL_booking();
            DataTable dtgetid = new DataTable();

            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE8.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

            string _cartondigit = string.Empty;

            _balqty = Convert.ToInt32(txtbalqty8.Text);
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE8.Text,
                tempshiftqty = Convert.ToInt32(txtbalqty8.Text),
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUBOX.Text),
                cartonfrom = Convert.ToInt32(txtasossplcrtn.Text),
                cartonto = Convert.ToInt32(txtasossplcrtn.Text),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = txtasossplcrtn.Text.Trim(),

            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
            var updatedigit = (from x in context.packingitemlists
                               where x.pkitemid == pk.pkitemid
                               select x).ToList();
            if (updatedigit.Count() > 0)
            {

                App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                {
                    isactive = true,
                    number = Convert.ToInt32(txtasossplcrtn.Text),
                    pkitemid = pk.pkitemid,
                    status = "PACKING PROCESS",
                    qty = Convert.ToInt32(txtbalqty8.Text),

                };
                context.packingitemlistnumbers.InsertOnSubmit(n);
                context.SubmitChanges();

            }

            var update = (from x in context.partywisecuttingdetails
                          where x.partycuttingid == _partycuttingid
                          select x).ToList();
            if (update.Count() > 0)
            {

                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(txtbalqty8.Text);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(txtbalqty8.Text);
                    context.SubmitChanges();
                }
            }
        }
        public void createlayer_9()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;


            BAL_booking bal = new BAL_booking();
            DataTable dtgetid = new DataTable();

            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE9.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

            string _cartondigit = string.Empty;

            _balqty = Convert.ToInt32(txtbalqty9.Text);
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE9.Text,
                tempshiftqty = Convert.ToInt32(txtbalqty9.Text),
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUBOX.Text),
                cartonfrom = Convert.ToInt32(txtasossplcrtn.Text),
                cartonto = Convert.ToInt32(txtasossplcrtn.Text),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = txtasossplcrtn.Text.Trim(),

            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
            var updatedigit = (from x in context.packingitemlists
                               where x.pkitemid == pk.pkitemid
                               select x).ToList();
            if (updatedigit.Count() > 0)
            {

                App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                {
                    isactive = true,
                    number = Convert.ToInt32(txtasossplcrtn.Text),
                    pkitemid = pk.pkitemid,
                    status = "PACKING PROCESS",
                    qty = Convert.ToInt32(txtbalqty9.Text),

                };
                context.packingitemlistnumbers.InsertOnSubmit(n);
                context.SubmitChanges();

            }

            var update = (from x in context.partywisecuttingdetails
                          where x.partycuttingid == _partycuttingid
                          select x).ToList();
            if (update.Count() > 0)
            {

                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(txtbalqty9.Text);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(txtbalqty9.Text);
                    context.SubmitChanges();
                }
            }

        }
        public void createlayer_10()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;


            BAL_booking bal = new BAL_booking();
            DataTable dtgetid = new DataTable();

            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE10.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

            string _cartondigit = string.Empty;

            _balqty = Convert.ToInt32(txtbalqty10.Text);
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE10.Text,
                tempshiftqty = Convert.ToInt32(txtbalqty10.Text),
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUBOX.Text),
                cartonfrom = Convert.ToInt32(txtasossplcrtn.Text),
                cartonto = Convert.ToInt32(txtasossplcrtn.Text),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = txtasossplcrtn.Text.Trim(),

            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
            var updatedigit = (from x in context.packingitemlists
                               where x.pkitemid == pk.pkitemid
                               select x).ToList();
            if (updatedigit.Count() > 0)
            {

                App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                {
                    isactive = true,
                    number = Convert.ToInt32(txtasossplcrtn.Text),
                    pkitemid = pk.pkitemid,
                    status = "PACKING PROCESS",
                    qty = Convert.ToInt32(txtbalqty10.Text),

                };
                context.packingitemlistnumbers.InsertOnSubmit(n);
                context.SubmitChanges();

            }

            var update = (from x in context.partywisecuttingdetails
                          where x.partycuttingid == _partycuttingid
                          select x).ToList();
            if (update.Count() > 0)
            {

                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(txtbalqty10.Text);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(txtbalqty10.Text);
                    context.SubmitChanges();
                }
            }

        }
        public void createlayer_11()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;


            BAL_booking bal = new BAL_booking();
            DataTable dtgetid = new DataTable();

            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE11.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

            string _cartondigit = string.Empty;

            _balqty = Convert.ToInt32(txtbalqty11.Text);
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE11.Text,
                tempshiftqty = Convert.ToInt32(txtbalqty11.Text),
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUBOX.Text),
                cartonfrom = Convert.ToInt32(txtasossplcrtn.Text),
                cartonto = Convert.ToInt32(txtasossplcrtn.Text),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = txtasossplcrtn.Text.Trim(),

            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
            var updatedigit = (from x in context.packingitemlists
                               where x.pkitemid == pk.pkitemid
                               select x).ToList();
            if (updatedigit.Count() > 0)
            {

                App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                {
                    isactive = true,
                    number = Convert.ToInt32(txtasossplcrtn.Text),
                    pkitemid = pk.pkitemid,
                    status = "PACKING PROCESS",
                    qty = Convert.ToInt32(txtbalqty11.Text),

                };
                context.packingitemlistnumbers.InsertOnSubmit(n);
                context.SubmitChanges();

            }

            var update = (from x in context.partywisecuttingdetails
                          where x.partycuttingid == _partycuttingid
                          select x).ToList();
            if (update.Count() > 0)
            {

                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(txtbalqty11.Text);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(txtbalqty11.Text);
                    context.SubmitChanges();
                }
            }

        }
        public void AsosSplQty()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;


            BAL_booking bal = new BAL_booking();
            DataTable dtgetid = new DataTable();

            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE1.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

            string _cartondigit = string.Empty;

            _balqty = Convert.ToInt32(txtbalqty1.Text);
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE1.Text,
                tempshiftqty = Convert.ToInt32(txtbalqty1.Text),
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUBOX.Text),
                cartonfrom = Convert.ToInt32(txtasossplcrtn.Text),
                cartonto = Convert.ToInt32(txtasossplcrtn.Text),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = txtasossplcrtn.Text.Trim(),

            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
            var updatedigit = (from x in context.packingitemlists
                               where x.pkitemid == pk.pkitemid
                               select x).ToList();
            if (updatedigit.Count() > 0)
            {

                App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                {
                    isactive = true,
                    number = Convert.ToInt32(txtasossplcrtn.Text),
                    pkitemid = pk.pkitemid,
                    status = "PACKING PROCESS",
                    qty = Convert.ToInt32(txtbalqty1.Text),

                };
                context.packingitemlistnumbers.InsertOnSubmit(n);
                context.SubmitChanges();

            }

            var update = (from x in context.partywisecuttingdetails
                          where x.partycuttingid == _partycuttingid
                          select x).ToList();
            if (update.Count() > 0)
            {

                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(txtbalqty1.Text);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(txtbalqty1.Text);
                    context.SubmitChanges();
                }
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            Int32 _HITID1 = 0;
            string layno = string.Empty;
            string _color_reduce = string.Empty;
            dt1 = null;
            if (CHKMIXCRTN.Checked == false)
            {
                if (TXTUNITBOX.Text != "")
                {
                    if (DialogResult.Yes == MessageBox.Show("DO YOU WANT CREATE PACKING LIST PLANNING ?", "PACKING LIST PLANNING", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {


                        this.Enabled = false;
                        this.Text = "[PLEASE WAIT WHILTE UPDATE PACKING LIST..............]";

                        switch (Convert.ToInt32(txtnoofsize.Text))
                        {
                            case 1:
                                AsosSplQty();
                                //createlaywisetotalsize1();
                                break;
                            case 2:
                                AsosSplQty(); createlayer_2();
                                break;
                            case 3:
                                AsosSplQty(); createlayer_2(); createlayer_3();
                                break;
                            case 4:
                                AsosSplQty(); createlayer_2(); createlayer_3(); createlayer_4();
                                break;
                            case 5:
                                AsosSplQty(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5();
                                break;
                            case 6:
                                AsosSplQty(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6();

                                break;
                            case 7:
                                AsosSplQty(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7();
                                break;
                            case 8:
                                AsosSplQty(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7(); createlayer_8();
                                break;
                            case 9:
                                AsosSplQty(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7(); createlayer_8(); createlayer_9();
                                break;
                            case 10:
                                AsosSplQty(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7(); createlayer_8(); createlayer_9(); createlayer_10();
                                break;
                            case 11:
                                AsosSplQty(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7(); createlayer_8(); createlayer_9(); createlayer_10(); createlayer_11();
                                break;
                            default:

                                break;
                        }

                    }
                    this.Enabled = true;
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY");

                    bind_pklist();
                    bind_pklist_balancepklist();
                    packingprintformat();
                    gettableformatesize_SENDINGMAIL();
                }

            }
            else
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                DataTable dtinseamqty = new DataTable();
                ls.Clear(); ls1.Clear();
                DataTable dtwaist = new DataTable();
                bal = new BAL_booking();
                DataTable dtinseam = new DataTable();


                _startincartno1 = _endingcartno1 + 1;
                _endingcartno1 = _endingcartno1 + 1;
                Int32 _start = _startincartno1;
                Int32 _end = 0;

                foreach (DataGridViewCell cell in gvsizewiseqtydeleverwise.SelectedCells)
                {
                    string size = gvsizewiseqtydeleverwise["SIZE", cell.RowIndex].Value.ToString();


                    //TXTQTY1.Text = gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();

                    if (checkBox1.Checked == true)
                    {
                        string _sz = (gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "/" + size);
                        string _val = gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();

                        Int32 _balqty = 0;
                        string _cartondigit = string.Empty;

                        DataTable dtgetid = new DataTable();
                        dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _sz.ToString(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
                        Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

                        _balqty = Convert.ToInt32(_val);
                        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                        {
                            cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                            size = TXTPSIZE1.Text,
                            tempshiftqty = _balqty,
                            unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                            cartonfrom = _startincartno1,
                            cartonto = _endingcartno1,
                            packtype = "CARTNO",
                            partycuttingid = _partycuttingid,
                            invoiceno = null,
                            waist = dtgetid.Rows[0]["waist"].ToString(),
                            inseam = dtgetid.Rows[0]["inseam"].ToString(),
                            //balancepackqty = _balqty,
                            hitid = Convert.ToInt32(LBLHITID.Text),
                            pono = Convert.ToInt32(txtpo_marker.Text),
                            poid = Convert.ToInt32(lblpoid.Text),
                            markerid = Convert.ToInt32(lblasoshitid.Text),
                            actualshiftqty = 0,
                            cartondigit = _startincartno1.ToString(),
                        };

                        context.packingitemlists.InsertOnSubmit(pk);
                        context.SubmitChanges();
                        App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                        {
                            isactive = true,
                            number = _startincartno1,
                            pkitemid = pk.pkitemid,
                            status = "PACKING PROCESS",
                            qty = 0,

                        };
                        context.packingitemlistnumbers.InsertOnSubmit(n);
                        context.SubmitChanges();


                        var update = (from x in context.partywisecuttingdetails
                                      where x.partycuttingid == _partycuttingid
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pk1 in update)
                            {
                                pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                                pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
                                context.SubmitChanges();
                            }
                        }

                    }
                    else
                    {

                        string _sz = (gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "" + size);
                        string _val = gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();

                        Int32 _balqty = 0;

                        string _cartondigit = string.Empty;

                        DataTable dtgetid = new DataTable();
                        dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _sz.ToString(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
                        Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());



                        _balqty = Convert.ToInt32(_val);
                        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                        {
                            cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                            size = TXTPSIZE1.Text,
                            tempshiftqty = _balqty,
                            unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                            cartonfrom = _startincartno1,
                            cartonto = _endingcartno1,
                            packtype = "CARTNO",
                            partycuttingid = _partycuttingid,
                            invoiceno = null,
                            waist = dtgetid.Rows[0]["waist"].ToString(),
                            inseam = dtgetid.Rows[0]["inseam"].ToString(),
                            //balancepackqty = _balqty,
                            hitid = Convert.ToInt32(LBLHITID.Text),
                            pono = Convert.ToInt32(txtpo_marker.Text),
                            poid = Convert.ToInt32(lblpoid.Text),
                            markerid = Convert.ToInt32(lblasoshitid.Text),
                            actualshiftqty = 0,
                            cartondigit = _startincartno1.ToString(),
                        };

                        context.packingitemlists.InsertOnSubmit(pk);
                        context.SubmitChanges();

                        App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                        {
                            isactive = true,
                            number = _startincartno1,
                            pkitemid = pk.pkitemid,
                            status = "PACKING PROCESS",
                            qty = 0,

                        };
                        context.packingitemlistnumbers.InsertOnSubmit(n);
                        context.SubmitChanges();


                        var update = (from x in context.partywisecuttingdetails
                                      where x.partycuttingid == _partycuttingid
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pk1 in update)
                            {
                                pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                                pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
                                context.SubmitChanges();
                            }
                        }



                    }

                }
                MessageBox.Show("DATA ENTERED SUCCESSFULLY");

                bind_pklist();
                bind_pklist_balancepklist();
                packingprintformat();
                gettableformatesize_SENDINGMAIL();
            }
            GETSUMMARYPOPACKED();
        }

        private void CHKMIXCRTN_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKMIXCRTN.Checked == true) { lblmixqty.Visible = true; pnlmix.Visible = true; }
            else if (CHKMIXCRTN.Checked == false) { lblmixqty.Visible = false; pnlmix.Visible = false; }
        }

        private void TXTUBOX_TextChanged(object sender, EventArgs e)
        {
            if (TXTUNITBOX.Text != "")
            {
                LBLTOTALCRT.Text = Convert.ToString(Convert.ToInt32(tlblPriceTotal.Text) / Convert.ToInt32(TXTUNITBOX.Text));
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            //calculate ratio pack 

            _tcrtn = _tsizeqty / _unibox;
            Int32 _csizeqty = 0;
            _csizeqty = Convert.ToInt32(TXTUNITBOX.Text) / _tsize;
            lblmsgratio.Text = "EACH SIZE " + _csizeqty + " PCS REQUIRED ";

        }

        private void button7_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewCell cell in gvsizewiseqtydeleverwise.SelectedCells)
            {
                string size = gvsizewiseqtydeleverwise["SIZE", cell.RowIndex].Value.ToString();

                TXTPSIZE1.Text = (gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "" + size);

                //TXTQTY1.Text = gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString();

                if (checkBox1.Checked == true)
                {
                    ls.Add((gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "/" + size));
                    ls1.Add(gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString());


                }
                else
                {
                    ls.Add((gvsizewiseqtydeleverwise.Columns[cell.ColumnIndex].HeaderText.Trim() + "" + size));
                    ls1.Add(gvsizewiseqtydeleverwise.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString());

                }

            }


            _tcrtn = _tsizeqty / Convert.ToInt32(TXTUNITBOX.Text);
            _csizeqty = Convert.ToInt32(TXTUNITBOX.Text) / _tsize;
            lblttsize.Text = "EACH SIZE " + _csizeqty + " PCS REQUIRED ";
            lblTsize.Text = _tsizeqty.ToString();
            lblcRT.Text = _tcrtn.ToString();
            lblperpcscrt.Text = _csizeqty.ToString();
            lblttsize.Text = _tsize.ToString();


        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

            if (gvtopmainpackinglist.SelectedRows.Count > 0)
            {
                int rowID = 0;

                LBLFROM.Text = "0";
                LBLTO.Text = "0";
                LBLPLANNEDQTY.Text = "0";

                for (int k = 0; k < gvtopmainpackinglist.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvtopmainpackinglist.SelectedRows[k].Index;

                    //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                    rowID = int.Parse(gvtopmainpackinglist.Rows[selectedIndex].Cells["PKITEMID"].Value.ToString());
                    //string  sql = "DELETE FROM Table1 WHERE RowID = @RowID";

                    LBLFROM.Text = gvtopmainpackinglist.Rows[selectedIndex].Cells[1].Value.ToString();
                    LBLTO.Text = gvtopmainpackinglist.Rows[selectedIndex].Cells[2].Value.ToString();




                }
                gvlivepklist.DataSource = null;
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                DataTable dtsum = new DataTable();
                dt = null;
                dt = bal.SUMMARYREPORT_commonstock("livepackinggoodslist", rowID);
                dtsum = bal.SUMMARYREPORT_commonstock("sumpackinggoods", rowID);

                if (dt.Rows.Count > 0)
                {
                    LBLPLANNEDQTY.Text = dtsum.Rows[0][0].ToString();
                    gvlivepklist.DataSource = dt;
                    gvlivepklist.Columns["pkid"].Visible = false;
                    gvlivepklist.Columns["pkitemid"].Visible = false;
                    label36.Text = rowID.ToString();
                    Common.gridcolor1(gvlivepklist);

                }
            }


        }
        private void AddColumnsProgrammatically(Int32 ColumnCount)
        {
            // I created these columns at function scope but if you want to access 
            // easily from other parts of your class, just move them to class scope.
            // E.g. Declare them outside of the function...
            DataGridViewButtonCell cell = new DataGridViewButtonCell();

            for (int i = 0; i < ColumnCount; i++)
            {
                gvlivepklist.Columns.Add(new DataGridViewColumn() { CellTemplate = cell, FillWeight = 1 });
            }
        }
        protected void BTNPRINT_BARCODE1_click(object sender, EventArgs e)
        {
            MessageBox.Show("COMMING SOOON");
        }
        public void livepacking()
        {
            gvlivepklist.DataSource = null;
            gvlivepklist.Columns.Clear();
            gvlivepklist.Rows.Clear();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.livepackinggoodslist("livepackinggoodslist", Convert.ToInt32(lblasoshitid.Text), txtpo_marker.Text.Trim(), lblcolorname.Text.Trim().ToUpper(), Convert.ToInt32(lblpoid.Text));
            gvlivepklist.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                //LBLPLANNEDQTY.Text = dtsum.Rows[0][0].ToString();
                gvlivepklist.DataSource = dt;
                //gvlivepklist.Columns["pkid"].Visible = false;
                gvlivepklist.Columns["pkitemid"].Visible = false;
                gvlivepklist.Columns[0].Width = 30;
                gvlivepklist.Columns[1].Width = 30;
                gvlivepklist.Columns[2].Width = 50;
                gvlivepklist.Columns[3].Width = 50;
                gvlivepklist.Columns[4].Width = 50;
                gvlivepklist.Columns[5].Width = 50;
                gvlivepklist.Columns[6].Width = 50;
                gvlivepklist.Columns[7].Width = 50;

                Common.gridcolor1(gvlivepklist);
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                gvlivepklist.Columns.Add(btn);
                btn.HeaderText = "FinalUpdateQty";
                btn.Text = "FinalUpdateQty";
                btn.Name = "btnfinalupdateqty1";
                btn.UseColumnTextForButtonValue = true;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvlivepklist.Columns.Add(btn1);
                btn1.HeaderText = "PRINT_BARCODE";
                btn1.Text = "PRINT_BARCODE";
                btn1.Name = "BTNPRINT_BARCODE1";
                btn1.UseColumnTextForButtonValue = true;

            }
            DataTable dt1 = new DataTable();
            dt1 = bal.livepackinggoodslist("livepackinggoodslist_LIVEPKD", Convert.ToInt32(lblasoshitid.Text), txtpo_marker.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblpoid.Text));
            GVLIVEPACKEDQTY.DataSource = dt1;
            if (dt1.Rows.Count > 0)
            {
                //LBLPLANNEDQTY.Text = dtsum.Rows[0][0].ToString();
                GVLIVEPACKEDQTY.DataSource = dt1;
                GVLIVEPACKEDQTY.Columns["pkid"].Visible = false;
                GVLIVEPACKEDQTY.Columns["pkitemid"].Visible = false;

                Common.gridcolor1(GVLIVEPACKEDQTY);

            }
            //livepackinggoodslist_LIVEPKD
        }

        private void gvtopmainpackinglist_MouseClick(object sender, MouseEventArgs e)
        {

            if (e.Button == MouseButtons.Right)
            {


                gvtopmainpackinglist.ContextMenuStrip = contextMenuStrip1;

            }
        }

        private void gvtopmainpackinglist_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage3_Click_1(object sender, EventArgs e)
        {

        }

        private void gvlivepklist_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {


            //if (gvtopmainpackinglist.SelectedRows.Count > 0)
            //{
            //    int rowID = 0;

            //    LBLFROM.Text = "0";
            //    LBLTO.Text = "0";
            //    LBLPLANNEDQTY.Text = "0";

            //    for (int k = 0; k < gvtopmainpackinglist.SelectedRows.Count; k++)
            //    {
            //        int selectedIndex = gvtopmainpackinglist.SelectedRows[k].Index;

            //        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
            //        rowID = int.Parse(gvtopmainpackinglist.Rows[selectedIndex].Cells["PKITEMID"].Value.ToString());
            //        //string  sql = "DELETE FROM Table1 WHERE RowID = @RowID";

            //        LBLFROM.Text = gvtopmainpackinglist.Rows[selectedIndex].Cells[1].Value.ToString();
            //        LBLTO.Text = gvtopmainpackinglist.Rows[selectedIndex].Cells[2].Value.ToString();




            //    }
            //    App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            //    bal = new BAL_booking();
            //    dt = new DataTable();
            //    DataTable dtsum = new DataTable();
            //    dt = null;
            //    dt = bal.SUMMARYREPORT_commonstock("livepackinggoodslist", rowID);
            //    dtsum = bal.SUMMARYREPORT_commonstock("sumpackinggoods", rowID);

            //    if (dt.Rows.Count > 0)
            //    {
            //        gvlivepklist.DataSource = null;
            //        LBLPLANNEDQTY.Text = dtsum.Rows[0][0].ToString();
            //        gvlivepklist.DataSource = dt;
            //        gvlivepklist.Columns["pkid"].Visible = false;
            //        gvlivepklist.Columns["pkitemid"].Visible = false;
            //        label36.Text = rowID.ToString();
            //        Common.gridcolor1(gvlivepklist);

            //    }
            //}

        }

        private void gvlivepklist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvlivepklist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvlivepklist_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvlivepklist.Rows[e.RowIndex];


            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PACKED")
            {
                gvlivepklist.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;

            }

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click_1(object sender, EventArgs e)
        {

        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {

        }
        public Int32 Calculate_ratioqty1()
        {
            Int32 _rqty = 0;
            //if (TXTUNITBOX.Text != "")
            //{

            //    _rqty = Convert.ToInt32(TXTRATIOQTY.Text) + Convert.ToInt32(TXTRATIOQTY2.Text) + Convert.ToInt32(TXTRATIOQTY3.Text);
            //    lblttrqty.Text = _rqty.ToString();
            //    lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTUNITBOX.Text) / Convert.ToInt32(Convert.ToInt32(TXTRATIO1.Text) + Convert.ToInt32(TXTRATIO2.Text) + Convert.ToInt32(TXTRATIO3.Text)));
            //    if (rbtratio.Checked == true)
            //    {
            //        lblperpcscrt.Text = "0";
            //        lblcRT.Text = Convert.ToString(Convert.ToInt32(lblttrqty.Text) / Convert.ToInt32(TXTUNITBOX.Text));

            //        lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTUNITBOX.Text) / Convert.ToInt32(lblTsize.Text));
            //        lblperpcscrt.Text = "   EACH SIZE   " + lblperpcscrt.Text + " PCS  REQUIRED ";

            //    }
            //}
            //else
            //{
            //    MessageBox.Show("PLEASE MENTION REQUIRED QTY IN BOX"); TXTUNITBOX.Focus();
            //}
            return _rqty;

        }
        public Int32 Calculate_ratioqty()
        {
            Int32 _rqty = 0;
            //if (TXTUNITBOX.Text != "")
            //{

            //    _rqty = Convert.ToInt32(TXTRATIO1.Text) + Convert.ToInt32(TXTRATIO2.Text) + Convert.ToInt32(TXTRATIO3.Text);
            //    lbltotalratio.Text = _rqty.ToString();
            //    lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTUNITBOX.Text) / Convert.ToInt32(_rqty));
            //    if (rbtratio.Checked == true)
            //    {
            //        lblperpcscrt.Text = "0";
            //        lblcRT.Text = Convert.ToString(Convert.ToInt32(tlblPriceTotal.Text) / Convert.ToInt32(TXTUNITBOX.Text));

            //        lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTUNITBOX.Text) / Convert.ToInt32(lblTsize.Text));
            //        lblperpcscrt.Text = "   EACH SIZE   " + lblperpcscrt.Text + "PCS  REQUIRED ";

            //    }
            //}
            //else
            //{
            //    MessageBox.Show("PLEASE MENTION REQUIRED QTY IN BOX"); TXTUNITBOX.Focus();
            //}
            return _rqty;

        }
        private void TXTRATIOQTY_LostFocus(object sender, EventArgs e)
        {

        }

        private void TXTRATIO2_LostFocus(object sender, EventArgs e)
        {

        }

        private void TXTRATIO3_LostFocus(object sender, EventArgs e)
        {

        }

        private void TXTRATIO1_TextChanged(object sender, EventArgs e)
        {
            Calculate_ratioqty();
        }

        private void TXTRATIO2_TextChanged(object sender, EventArgs e)
        {
            Calculate_ratioqty();
        }

        private void TXTRATIO3_TextChanged(object sender, EventArgs e)
        {
            Calculate_ratioqty();
        }

        private void TXTRATIOQTY_TextChanged(object sender, EventArgs e)
        {
            Calculate_ratioqty1();
        }

        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TXTRATIOQTY3_TextChanged(object sender, EventArgs e)
        {
            Calculate_ratioqty1();
        }

        private void TXTRATIOQTY2_TextChanged(object sender, EventArgs e)
        {
            Calculate_ratioqty1();
        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvratio.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvratio.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvratio);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvratio.Columns.Count - 1 && iRowIndex <= gvratio.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvratio[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];


                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey].Trim();
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }
        }
        private DataGridViewCell GetStartCell(DataGridView dgView)
        {
            //get the smallest row,column index
            if (dgView.SelectedCells.Count == 0)
                return null;

            int rowIndex = dgView.Rows.Count - 1;
            int colIndex = dgView.Columns.Count - 1;

            foreach (DataGridViewCell dgvCell in dgView.SelectedCells)
            {
                if (dgvCell.RowIndex < rowIndex)
                    rowIndex = dgvCell.RowIndex;
                if (dgvCell.ColumnIndex < colIndex)
                    colIndex = dgvCell.ColumnIndex;

            }

            return dgView[colIndex, rowIndex];
        }
        private void deletedrowsselected()
        {
            if (this.gvratio.SelectedRows.Count > 0)
            {
                gvratio.Rows.RemoveAt(this.gvratio.SelectedRows[0].Index);
            }
        }
        private Dictionary<int, Dictionary<int, string>> ClipBoardValues(string clipboardValue)
        {
            Dictionary<int, Dictionary<int, string>> copyValues = new Dictionary<int, Dictionary<int, string>>();

            String[] lines = clipboardValue.Split('\n');

            for (int i = 0; i <= lines.Length - 1; i++)
            {
                copyValues[i] = new Dictionary<int, string>();
                String[] lineContent = lines[i].Split('\t');

                //if an empty cell value copied, then set the dictionay with an empty string
                //else Set value to dictionary
                if (lineContent.Length == 0)
                    copyValues[i][0] = string.Empty;
                else
                {
                    for (int j = 0; j <= lineContent.Length - 1; j++)
                        copyValues[i][j] = lineContent[j];
                }
            }
            return copyValues;
        }
        private void gvratio_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard();
                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue();
                            break;

                        case System.Windows.Forms.Keys.D:
                            deletedrowsselected();
                            break;

                        case System.Windows.Forms.Keys.A:
                            gvratio.Rows.Add();
                            break;

                    }
                    Common.gridcolor1(gvratio);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void gvratio_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

        }

        private void gvratio_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {





        }

        private void button2_Click_3(object sender, EventArgs e)
        {
            Int32 _ratio = 0;
            Int32 _rqty = 0;
            if (TXTUNITBOX.Text != "")
            {
                foreach (DataGridViewRow dr in gvratio.Rows)
                {
                    //string _size = dr.Cells[0].Value.ToString();
                    _ratio += Convert.ToInt32(dr.Cells[1].Value.ToString());
                    _rqty += Convert.ToInt32(dr.Cells[2].Value.ToString());

                    //_rqty = Convert.ToInt32(TXTRATIOQTY.Text) + Convert.ToInt32(TXTRATIOQTY2.Text) + Convert.ToInt32(TXTRATIOQTY3.Text);
                    lblttrqty.Text = _rqty.ToString();
                    lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTUNITBOX.Text) / Convert.ToInt32(_ratio));
                    if (rbtratio.Checked == true)
                    {
                        lblperpcscrt.Text = "0";
                        lblcRT.Text = Convert.ToString(Convert.ToInt32(lblttrqty.Text) / Convert.ToInt32(TXTUNITBOX.Text));

                        lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTUNITBOX.Text) / Convert.ToInt32(gvratio.Rows.Count));
                        lblperpcscrt.Text = "   EACH SIZE   " + lblperpcscrt.Text + " PCS  REQUIRED ";

                    }
                }
            }
            else
            {
                MessageBox.Show("please mention unit box"); TXTUNITBOX.Focus();
            }
        }

        private void rbtratioandsgl_CheckedChanged(object sender, EventArgs e)
        {
            groupBox1.Visible = false;
            if (rbtratioandsgl.Checked == true)
            {
                groupBox1.Text = rbtratioandsgl.Text.Trim().ToUpper();
                groupBox1.Visible = true;
                btnratio.Text = rbtratioandsgl.Text.Trim().ToUpper();

                lblTsize.Text = gvsizewiseqtydeleverwise.SelectedCells.Count.ToString();

            }
        }

        private void btnratio_Click(object sender, EventArgs e)
        {
            getcartnolatest();
            calculateqty_rationchart();
            gettableformatesize_SENDINGMAIL();
            bind_pklist();
            bind_pklist_balancepklist();
            packingprintformat(); packingprintformat1();
            getcartnolatest();
            GETSUMMARYPOPACKED();
            livepacking();
            MessageBox.Show("DATA ENTERED SUCCESSFULLY");
        }

        private void calculateqty_rationchart()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            Int32 _eachsizeqty = 0;
            //_eachsizeqty = Convert.ToInt32(TXTPKPERCTN.Text);
            Int32 _ttcrtt = 0;
            Int32 _TT = 0;
            string _pktype = string.Empty;
            if (rbtcarton.Checked == true)
            {
                _pktype = rbtcarton.Text.Trim().ToUpper();
            }
            else if (rbthanging.Checked == true)
            {
                _pktype = rbthanging.Text.Trim().ToUpper();
            }
            else if (rbtloop.Checked == true)
            {
                _pktype = rbtloop.Text.Trim().ToUpper();
            }

            //foreach (DataGridViewRow dr in gvratio.Rows)
            //{
            //    _TT++;
            //}
            //_ttcrtt = Convert.ToInt32(txttotalratiopkdctn.Text);
            if (checkBox4.Checked == true)
            {
                Int32 _CRTN = 0;
                bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;

                for (int s = 1; s <= Convert.ToInt32(TXTPKPERCTN.Text); s++)
                {
                    dt = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));
                    getcartnolatest();
                    if (chkcontinue.Checked == true)
                    {
                        dt = bal.getcartno_containue("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text));
                    }
                    else
                    {
                        dt = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));
                    }

                    if (dt.Rows.Count > 0)
                    {
                        _CRTN = Convert.ToInt32(dt.Rows[0]["cartonto"].ToString()); ;
                    }

                    foreach (DataGridViewRow dr in gvratio.SelectedRows)
                    {
                        string _size = dr.Cells[0].Value.ToString();

                        Int32 _balqty = 0;

                        string _cartondigit = string.Empty;

                        DataTable dtgetid = new DataTable();
                        dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _size.ToString(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
                        Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());


                        _balqty = (Convert.ToInt32(dr.Cells[3].Value.ToString()));
                        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                        {

                            cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                            size = _size.Trim(),
                            tempshiftqty = Convert.ToInt32(_balqty),
                            unitperbox = Convert.ToInt32(dr.Cells[1].Value.ToString()),
                            cartonfrom = _CRTN + 1,
                            cartonto = _CRTN + 1,
                            packtype = _pktype,
                            partycuttingid = _partycuttingid,
                            invoiceno = null,
                            waist = dtgetid.Rows[0]["waist"].ToString(),
                            inseam = dtgetid.Rows[0]["inseam"].ToString(),
                            //balancepackqty = _balqty,
                            hitid = Convert.ToInt32(LBLHITID.Text),
                            pono = Convert.ToInt32(txtpo_marker.Text),
                            poid = Convert.ToInt32(lblpoid.Text),
                            markerid = Convert.ToInt32(lblasoshitid.Text),
                            actualshiftqty = 0,
                            cartondigit = _CRTN.ToString(),
                            PACKID = txtpackidauto.Text.Trim().ToUpper(),
                            PACKBARCODE = txtbarcodenumber.Text.Trim(),
                            packingwaytype = txtwarehousename.Text.ToUpper(),

                        };

                        context.packingitemlists.InsertOnSubmit(pk);
                        context.SubmitChanges();

                        App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                        {
                            isactive = true,
                            number = _CRTN + 1,
                            pkitemid = pk.pkitemid,
                            status = "PACKING PROCESS",
                            qty = Convert.ToInt32(_balqty),
                            PACKTYPE = _pktype.ToUpper(),
                            mergekey = 0,
                            poid = Convert.ToInt32(lblpoid.Text),
                            datetime = DateTime.Now,
                            grossweight = decimal.Zero,
                            partycuttingid = _partycuttingid,
                            mdanumber = txtwarehousename.Text.ToUpper(),

                        };
                        context.packingitemlistnumbers.InsertOnSubmit(n);
                        context.SubmitChanges();

                        var update = (from x in context.partywisecuttingdetails
                                      where x.partycuttingid == _partycuttingid
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pk1 in update)
                            {
                                pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
                                context.SubmitChanges();
                            }
                        }

                    }
                }


            }
            if (CHKMIXXXXX.Checked == true)
            {
                Int32 _CRTN = 0;
                bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;


                dt = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));
                getcartnolatest();
                if (chkcontinue.Checked == true)
                {
                    dt = bal.getcartno_containue("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text));
                }
                else
                {
                    dt = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));
                }

                if (dt.Rows.Count > 0)
                {
                    _CRTN = Convert.ToInt32(dt.Rows[0]["cartonto"].ToString()); ;
                }

                foreach (DataGridViewRow dr in gvratio.SelectedRows)
                {
                    string _size = dr.Cells[0].Value.ToString();

                    Int32 _balqty = 0;

                    string _cartondigit = string.Empty;

                    DataTable dtgetid = new DataTable();
                    dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _size.ToString(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
                    Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());


                    _balqty = (Convert.ToInt32(dr.Cells[3].Value.ToString()));
                    App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                    {
                        cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                        size = _size.Trim(),
                        tempshiftqty = Convert.ToInt32(_balqty),
                        unitperbox = Convert.ToInt32(dr.Cells[1].Value.ToString()),
                        cartonfrom = _CRTN + 1,
                        cartonto = _CRTN + 1,
                        packtype = _pktype,
                        partycuttingid = _partycuttingid,
                        invoiceno = null,
                        waist = dtgetid.Rows[0]["waist"].ToString(),
                        inseam = dtgetid.Rows[0]["inseam"].ToString(),
                        //balancepackqty = _balqty,
                        hitid = Convert.ToInt32(LBLHITID.Text),
                        pono = Convert.ToInt32(txtpo_marker.Text),
                        poid = Convert.ToInt32(lblpoid.Text),
                        markerid = Convert.ToInt32(lblasoshitid.Text),
                        actualshiftqty = 0,
                        cartondigit = _CRTN.ToString(),
                        PACKID = txtpackidauto.Text.Trim().ToUpper(),
                        PACKBARCODE = txtbarcodenumber.Text.Trim(),
                        packingwaytype = txtwarehousename.Text.ToUpper(),
                    };

                    context.packingitemlists.InsertOnSubmit(pk);
                    context.SubmitChanges();

                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                    {
                        isactive = true,
                        number = _CRTN + 1,
                        pkitemid = pk.pkitemid,
                        status = "PACKING PROCESS",
                        qty = Convert.ToInt32(_balqty),
                        PACKTYPE = _pktype.ToUpper(),
                        mergekey = 0,
                        poid = Convert.ToInt32(lblpoid.Text),
                        datetime = DateTime.Now,
                        grossweight = decimal.Zero,
                        partycuttingid = _partycuttingid,
                        mdanumber = txtwarehousename.Text.ToUpper(),

                    };
                    context.packingitemlistnumbers.InsertOnSubmit(n);
                    context.SubmitChanges();

                    var update = (from x in context.partywisecuttingdetails
                                  where x.partycuttingid == _partycuttingid
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.partywisecuttingdetail pk1 in update)
                        {
                            pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
                            context.SubmitChanges();
                        }
                    }

                }



            }
            else if (CHKSIZEROUND.Checked == true)
            {
                int _CRTN = 0;

                int i = 0;



                foreach (DataGridViewRow dr in gvratio.Rows)
                {
                    bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;

                    dt = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));
                    getcartnolatest();
                    if (chkcontinue.Checked == true)
                    {
                        dt = bal.getcartno_containue("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text));
                    }
                    else
                    {
                        dt = bal.getcartno1("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text), Convert.ToInt32(lblpoid.Text.Trim()));
                    }

                    if (dt.Rows.Count > 0)
                    {
                        _CRTN = Convert.ToInt32(dt.Rows[0]["cartonto"].ToString());
                    }
                    else { _CRTN = 0; }
                    for (i = 1; i <= Convert.ToInt32(dr.Cells[3].Value.ToString()); i++)
                    {
                        string _size = dr.Cells[0].Value.ToString();

                        Int32 _balqty = 0;

                        string _cartondigit = string.Empty;

                        DataTable dtgetid = new DataTable();
                        dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _size.ToString(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
                        Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());


                        _balqty = (Convert.ToInt32(dr.Cells[1].Value.ToString()));
                        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                        {
                            cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                            size = _size.Trim(),
                            tempshiftqty = Convert.ToInt32(_balqty),
                            unitperbox = Convert.ToInt32(dr.Cells[1].Value.ToString()),
                            cartonfrom = _CRTN + i,
                            cartonto = _CRTN + i,
                            packtype = _pktype,
                            partycuttingid = _partycuttingid,
                            invoiceno = null,
                            waist = dtgetid.Rows[0]["waist"].ToString(),
                            inseam = dtgetid.Rows[0]["inseam"].ToString(),
                            //balancepackqty = _balqty,
                            hitid = Convert.ToInt32(LBLHITID.Text),
                            pono = Convert.ToInt32(txtpo_marker.Text),
                            poid = Convert.ToInt32(lblpoid.Text),
                            markerid = Convert.ToInt32(lblasoshitid.Text),
                            actualshiftqty = 0,
                            cartondigit = _CRTN.ToString(),
                            PACKID = txtpackidauto.Text.Trim().ToUpper(),
                            PACKBARCODE = txtbarcodenumber.Text.Trim(),
                            packingwaytype = txtwarehousename.Text.ToUpper(),
                        };

                        context.packingitemlists.InsertOnSubmit(pk);
                        context.SubmitChanges();

                        App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                        {
                            isactive = true,
                            number = _CRTN + i,
                            pkitemid = pk.pkitemid,
                            status = "PACKING PROCESS",
                            qty = Convert.ToInt32(_balqty),
                            PACKTYPE = _pktype.ToUpper(),
                            mergekey = 0,
                            poid = Convert.ToInt32(lblpoid.Text),
                            datetime = DateTime.Now,
                            grossweight = decimal.Zero,
                            mdanumber = txtwarehousename.Text.ToUpper(),



                        };
                        context.packingitemlistnumbers.InsertOnSubmit(n);
                        context.SubmitChanges();

                        var update = (from x in context.partywisecuttingdetails
                                      where x.partycuttingid == _partycuttingid
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pk1 in update)
                            {
                                pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
                                context.SubmitChanges();
                            }
                        }

                    }
                }


            }
            else
            {
                for (int i = 1; i <= Convert.ToInt32(txttotalratiopkdctn.Text); i++)
                {
                    foreach (DataGridViewRow dr in gvratio.Rows)
                    {
                        string _size = dr.Cells[0].Value.ToString();

                        Int32 _balqty = 0;

                        string _cartondigit = string.Empty;

                        DataTable dtgetid = new DataTable();
                        dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _size.ToString(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
                        Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());


                        if (chksgle.Checked == true)
                        {
                            //_balqty = (Convert.ToInt32(TXTPKPERCTN.Text) / _TT) * Convert.ToInt32(dr.Cells[1].Value.ToString());
                            _balqty = Convert.ToInt32(dr.Cells[2].Value.ToString());

                        }
                        else
                        {
                            //_balqty = Convert.ToInt32(dr.Cells[1].Value.ToString());
                            _balqty = (Convert.ToInt32(TXTPKPERCTN.Text) / _TT);
                        }
                        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                        {
                            cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                            size = _size.Trim(),
                            tempshiftqty = Convert.ToInt32(_balqty),
                            unitperbox = Convert.ToInt32(TXTPKPERCTN.Text),
                            cartonfrom = _startincartno1 + i,
                            cartonto = _startincartno1 + i,
                            packtype = _pktype,
                            partycuttingid = _partycuttingid,
                            invoiceno = null,
                            waist = dtgetid.Rows[0]["waist"].ToString(),
                            inseam = dtgetid.Rows[0]["inseam"].ToString(),
                            //balancepackqty = _balqty,
                            hitid = Convert.ToInt32(LBLHITID.Text),
                            pono = Convert.ToInt32(txtpo_marker.Text),
                            poid = Convert.ToInt32(lblpoid.Text),
                            markerid = Convert.ToInt32(lblasoshitid.Text),
                            actualshiftqty = 0,
                            cartondigit = _startincartno1.ToString(),
                            PACKID = txtpackidauto.Text.Trim().ToUpper(),
                            PACKBARCODE = txtbarcodenumber.Text.Trim(),
                            packingwaytype = "GALAXY BY RATIO PACK -MIX CTN",
                        };

                        context.packingitemlists.InsertOnSubmit(pk);
                        context.SubmitChanges();

                        App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                        {
                            isactive = true,
                            number = _startincartno1 + i,
                            pkitemid = pk.pkitemid,
                            status = "PACKING PROCESS",
                            qty = Convert.ToInt32(_balqty),
                            PACKTYPE = _pktype.ToUpper(),
                            mergekey = 0,
                            poid = Convert.ToInt32(lblpoid.Text),
                            datetime = DateTime.Now,
                            grossweight = decimal.Zero,
                            mdanumber = txtwarehousename.Text.ToUpper(),




                        };
                        context.packingitemlistnumbers.InsertOnSubmit(n);
                        context.SubmitChanges();

                        var update = (from x in context.partywisecuttingdetails
                                      where x.partycuttingid == _partycuttingid
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pk1 in update)
                            {
                                pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
                                context.SubmitChanges();
                            }
                        }

                    }
                }
            }

            bal_add_accountinvoice balACC = new bal_add_accountinvoice();
            balACC.finalpackinglist1("updatepostatus_PACKINGPROCESS", Convert.ToInt32(LBL_HITID.Text.Trim()));


        }

        private void gvratio_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void TXTPKPERCTN_TextChanged(object sender, EventArgs e)
        {
            //Int32 _ratio = 0;
            //Int32 _rqty = 0;
            //Int32 i = 0;
            //foreach (DataGridViewRow dr in gvratio.Rows)
            //{
            //    i++;

            //}
            //foreach (DataGridViewRow dr in gvratio.Rows)
            //{
            //    //string _size = dr.Cells[0].Value.ToString();
            //    _ratio += Convert.ToInt32(dr.Cells[1].Value.ToString());
            //    //gvratio.Rows[2].Cells[2].Value = (object)Convert.ToString(Convert.ToInt32(TXTNOOFPACK.Text) * Convert.ToInt32(dr.Cells[1].Value.ToString()));
            //    Int32 _QTY_REQU = 0;
            //    _QTY_REQU = Convert.ToInt32(Convert.ToInt32(TXTNOOFPACK.Text) * Convert.ToInt32(dr.Cells[1].Value.ToString()));
            //    //gvratio.Rows[3].Cells["NO RATIO PKT CTN"].Value = (object)Convert.ToString(_QTY_REQU / Convert.ToInt32(TXTPKPERCTN.Text));
            //    //dr.Cells[3].Value = Convert.ToString(_QTY_REQU / Convert.ToInt32(TXTPKPERCTN.Text));
            //    txttotalratiopkdctn.Text = Convert.ToString(Convert.ToInt32(TXTNOOFPACK.Text) / Convert.ToInt32(TXTPKPERCTN.Text));
            //    dr.Cells[2].Value = Convert.ToString((Convert.ToInt32(txttotalratiopkdctn.Text) * Convert.ToInt32(i)) * Convert.ToInt32(dr.Cells[1].Value.ToString()));

            //    lblttrqty.Text = _ratio.ToString();
            //    lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTPKPERCTN.Text) / Convert.ToInt32(_ratio));
            //    if (rbtratio.Checked == true)
            //    {
            //        lblperpcscrt.Text = "0";
            //        lblcRT.Text = Convert.ToString(Convert.ToInt32(lblttrqty.Text) / Convert.ToInt32(TXTPKPERCTN.Text));

            //        lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTPKPERCTN.Text) / Convert.ToInt32(gvratio.Rows.Count));
            //        lblperpcscrt.Text = "   EACH SIZE   " + lblperpcscrt.Text + " PCS  REQUIRED ";
            //        lblttsize.Text = gvratio.Rows.Count.ToString();
            //        txttotalratiopkdctn.Enabled = false;
            //    }
            //}

        }

        private void button3_Click_2(object sender, EventArgs e)
        {

        }

        private void gvlivepklist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == gvlivepklist.Columns["BTNPRINT_BARCODE1"].Index && e.RowIndex >= 0)
            //{
            //    MessageBox.Show("BUTTONG ON ROW {0} CLICKED", e.RowIndex + gvlivepklist["ID",e.RowIndex].Value.ToString());
            //}
            if (e.ColumnIndex == gvlivepklist.Columns["BTNPRINT_BARCODE1"].Index && e.RowIndex >= 0)
            {

                LBLPKID.Text = Convert.ToString(Convert.ToInt32(gvlivepklist["ID", e.RowIndex].Value.ToString()));


                LBLPKITEMID.Text = Convert.ToString(Convert.ToInt32(gvlivepklist["ID2", e.RowIndex].Value.ToString()));


                lblcrtn_barcode.Text = Convert.ToString(Convert.ToInt32(gvlivepklist["number", e.RowIndex].Value.ToString()));

                LBLCHECKPCS.Text = Convert.ToString(Convert.ToInt32(gvlivepklist["QTY", e.RowIndex].Value.ToString()));
                LBLREQUIREDPCS.Text = LBLCHECKPCS.Text;
                lblmd.Text = Convert.ToString(gvlivepklist["mdanumber", e.RowIndex].Value.ToString());
                LBLMDNA.Text = Convert.ToString(gvlivepklist["mdanumber", e.RowIndex].Value.ToString());
                GVPACKEDSCANNING.DataSource = null;
                PNLPKBARCODE.Visible = true;
                txtpkbarcode.Focus();
                lblpcs.Text = "0";
                lblsizename.Text = Convert.ToString((gvlivepklist["size", e.RowIndex].Value.ToString()));

                //MessageBox.Show(" COMMING SOON BARCODE");
            }
            if (e.ColumnIndex == gvlivepklist.Columns["btnfinalupdateqty1"].Index && e.RowIndex >= 0)
            {

            }
        }

        private void rbtloop_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtmutiratio_CheckedChanged(object sender, EventArgs e)
        {
            groupBox1.Visible = false;
            if (rbtmutiratio.Checked == true)
            {
                groupBox1.Text = rbtmutiratio.Text.Trim().ToUpper();
                groupBox1.Visible = true;
                btnratio.Text = rbtmutiratio.Text.Trim().ToUpper();
                rbtsolidsize.Visible = false;

                lblTsize.Text = gvsizewiseqtydeleverwise.SelectedCells.Count.ToString();

            }
        }

        private void rbtmultiratiosingle_CheckedChanged(object sender, EventArgs e)
        {
            groupBox1.Visible = false;
            if (rbtmultiratiosingle.Checked == true)
            {
                groupBox1.Text = rbtmultiratiosingle.Text.Trim().ToUpper();
                groupBox1.Visible = true;
                btnratio.Text = rbtmultiratiosingle.Text.Trim().ToUpper();

                lblTsize.Text = gvsizewiseqtydeleverwise.SelectedCells.Count.ToString();

            }
        }

        private void rbtcarton_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button3_Click_3(object sender, EventArgs e)
        {
            printDocument1.Print();

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap bm = new Bitmap(this.gvtopmainpackinglist.Width, this.gvtopmainpackinglist.Height);
            gvtopmainpackinglist.DrawToBitmap(bm, new Rectangle(0, 0, this.gvtopmainpackinglist.Width, this.gvtopmainpackinglist.Height));
            e.Graphics.DrawImage(bm, 0, 0);
        }

        private void gvlivepklist_SelectionChanged(object sender, EventArgs e)
        {
            //LBLSEL

            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvlivepklist.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvlivepklist.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }

            LBLSEL.Text = sumNumbers.ToString();

        }

        private void txtpo_marker_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                if (CheckwhetherTrimsIssuedOrNot().Equals(true))
                {
                    if (GetTrimsDetailsbyponoApprovedOnly().Equals(true))
                    {
                        GetTotalPackQty();
                        bind_gvpowisebrifqty();

                    }

                    else
                    {
                        MessageBox.Show("THIS PONO TRIMS MATERIAL STILL STATUS IS APPROVED MUST BE IN HOUSE AND ISSUED , NOT ALLOWED TO PROCEED., PLEASE CONTACT TRIMS DEPT , MATRIAL IN HOUSE OR NOT");
                        txtpo_marker.Focus();
                        GVFINALPKLIST.DataSource = null;
                        gvbalancepcslist.DataSource = null;
                        gvfinalpksummary.DataSource = null;
                        gvlivepklist.DataSource = null;
                        gvpowisebrifqty.DataSource = null;
                        gvreadygoods.DataSource = null;

                    }
                }
                else
                {
                    MessageBox.Show("THIS PONO TRIMS MATERIAL NOT ISSUED , NOT ALLOWED TO PROCEED., PLEASE CONTACT TRIMS DEPT , MATRIAL ISSUED OR NOT");
                    txtpo_marker.Focus();
                    GVFINALPKLIST.DataSource = null;
                    gvbalancepcslist.DataSource = null;
                    gvfinalpksummary.DataSource = null;
                    gvlivepklist.DataSource = null;
                    gvpowisebrifqty.DataSource = null;
                    gvreadygoods.DataSource = null;

                }


            }

        }
        protected string ExportDatatableToHtml_cartboard(DataTable dt)
        {
            StringBuilder strHTMLBuilder = new StringBuilder();

            strHTMLBuilder.Append("<html >");
            strHTMLBuilder.Append("<head>");
            strHTMLBuilder.Append("</head>");
            strHTMLBuilder.Append("<body>");

            strHTMLBuilder.Append("<table border='1px' cellpadding='2' cellspacing='2' bgcolor='lightyellow' style='font-   family:Garamond; font-size:Larger'>");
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

        protected string ExportDatatableToHtml_fnl(DataTable dt)
        {
            StringBuilder strHTMLBuilder = new StringBuilder();

            strHTMLBuilder.Append("<html >");
            strHTMLBuilder.Append("<head>");
            strHTMLBuilder.Append("</head>");
            strHTMLBuilder.Append("<body>");

            strHTMLBuilder.Append("<table border='1px' cellpadding='2' cellspacing='2' bgcolor='lightyellow' style='font-   family:Garamond; font-size:Larger'>");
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

        protected string ExportDatatableToHtml(DataTable dt)
        {
            StringBuilder strHTMLBuilder = new StringBuilder();

            strHTMLBuilder.Append("<html >");
            strHTMLBuilder.Append("<head>");
            strHTMLBuilder.Append("</head>");
            strHTMLBuilder.Append("<body>");

            strHTMLBuilder.Append("<table border='1px' cellpadding='2' cellspacing='2' bgcolor='lightyellow' style='font-   family:Garamond; font-size:Larger'>");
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

        private void btnplanningexporttoexcellformate_Click(object sender, EventArgs e)
        {

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "masterchart.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                string HtmlBody = ExportDatatableToHtml(dtplpklist);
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
        }

        private void button8_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "masterchart.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                string HtmlBody = ExportDatatableToHtml(dtfnlpklist);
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

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            TableFormate();
            getpocontrolchart();
        }

        private void getpocontrolchart()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvpocontrolchart.Columns.Clear();

            gvpocontrolchart.DataSource = dt;
            dt = bal.DISPLYPOCONTROLCHART("DISPLYPOCONTROLCHART", Convert.ToInt32(lblmarkerid.Text), txtpo_marker.Text.Trim(), lblcolorname.Text.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                gvpocontrolchart.DataSource = dt;
                gvpocontrolchart.Columns[0].Visible = false;
                gvpocontrolchart.Columns[1].Visible = false;
                gvpocontrolchart.Columns[2].Visible = false;
                gvpocontrolchart.Columns["SIZE"].Width = 50;
                gvpocontrolchart.Columns["qty"].Width = 50;
                gvpocontrolchart.Columns["TYPE"].Width = 85;
                Common.gridcolor2(gvpocontrolchart);


                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvpocontrolchart.Columns.Add(btn1);
                btn1.HeaderText = "DELETE";
                btn1.Text = "btndelete";
                btn1.Name = "Delete";
                btn1.UseColumnTextForButtonValue = true;

            }

        }

        private void txtsearchcrtn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                if (txtsearchcrtn.Text != "")
                {
                    dt = bal.livepackinggoodslistbycrtnowthpoid("livepackinggoodslistbycrtnowthpoid", Convert.ToInt32(lblasoshitid.Text), txtpo_marker.Text.Trim(), lblcolorname.Text.Trim().ToUpper(), Convert.ToInt32(txtsearchcrtn.Text), Convert.ToInt32(lblpoid.Text));
                    gvlivepklist.DataSource = dt;
                    Common.gridcolor2(gvlivepklist);
                }
                else { livepacking(); }

            }
        }

        private void txtsearchcrtn_TextChanged(object sender, EventArgs e)
        {

        }

        private void CHKASOSSPECIAL_HITWISE_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKHITWISEQTY.Checked == true)
            {
                dataGridView1.DataSource = null;
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                var getall = (from x in context.breakdownsheets
                              where x.hitid == Convert.ToInt32(LBL_HITID.Text)
                              select new
                              {
                                  x.ID,
                                  x.size,
                                  x.waist,
                                  x.inseam,
                                  x.balanceqty
                              }).ToList();
                if (getall.Count() > 0)
                {
                    dataGridView1.DataSource = getall;
                    Common.gridcolor2(dataGridView1);
                }
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (chkhitwiseupdateqty.Checked == true)
            {
                foreach (DataGridViewRow dr in dataGridView1.Rows)
                {
                    var update = (from x in context.partywisecuttingdetails
                                  where x.size == dr.Cells["size"].Value.ToString() && x.pono == dr.Cells["pono"].Value.ToString() && x.color == dr.Cells["color"].Value.ToString() && x.markerid == Convert.ToInt32(lblmarkerid.Text)
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.partywisecuttingdetail pk1 in update)
                        {
                            pk1.totalbalfinalqty = Convert.ToInt32(dr.Cells["balanceqty"].Value.ToString());
                            context.SubmitChanges();
                        }
                    }

                }


            }

            if (CHKHITWISEQTY.Checked == true)
            {
                string _pktype = string.Empty;
                getcartnolatest();
                if (rbtcarton.Checked == true)
                {
                    _pktype = rbtcarton.Text.Trim().ToUpper();
                }
                else if (rbthanging.Checked == true)
                {
                    _pktype = rbthanging.Text.Trim().ToUpper();
                }
                else if (rbtloop.Checked == true)
                {
                    _pktype = rbtloop.Text.Trim().ToUpper();
                }
                BAL_booking bal = new BAL_booking();
                DataTable dtmain = new DataTable();
                dtmain = null;
                DataTable dtgetid = new DataTable();
                dtgetid = null;
                dtmain = bal.getbalanceqtyfromsizeperpono1("GETCUTTPCSPO_createPK", txtpo_marker.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblasoshitid.Text));
                Int32 _counter = 0;

                foreach (DataGridViewRow dr in dataGridView1.Rows)
                {
                    Int32 _balqty = 0;
                    Int32 _cutqty = 0;
                    Int32 _calqty = 0;
                    Int32 _startincartno = 0;
                    Int32 _endingcartno = 0;
                    Int32 _chkqty = 0;

                    Int32 rowID = Convert.ToInt32(dr.Cells["id"].Value.ToString());
                    Int32 _Uqty = Convert.ToInt32(dr.Cells["balanceqty"].Value.ToString());

                    string _cartondigit = string.Empty;
                    dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpo_marker.Text.Trim(), dr.Cells["waist"].Value.ToString(), Convert.ToInt32(lblmarkerid.Text.Trim()), dr.Cells["inseam"].Value.ToString(), lblcolorname.Text.Trim());
                    //dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpono.Text.Trim(), SIZE1.ToUpper(), Convert.ToInt32(lblmarkerid.Text), size.ToUpper(), lblcolorname.Text.Trim());
                    getcartnolatest();
                    Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
                    //_balqty = Convert.ToInt32(dtmain.Rows[i][1].ToString());
                    _cutqty = Convert.ToInt32(dr.Cells["balanceqty"].Value.ToString());
                    _calqty = Convert.ToInt32(dr.Cells["balanceqty"].Value.ToString()) / Convert.ToInt32(TXTUNITBOX.Text);
                    if (Convert.ToInt32(dr.Cells["balanceqty"].Value.ToString()) >= Convert.ToInt32(TXTUNITBOX.Text))
                    {
                        //30 CARTNO
                        //int j1 = 1;
                        _startincartno = _counter++;

                        _endingcartno = _startincartno + _calqty;
                        _startincartno++;

                        //getcartnolatest();
                        if (rbtratioandsgl.Checked == true)
                        {

                            DataTable ct = new DataTable();
                            ct = bal.getcartno("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text));
                            if (ct.Rows.Count > 0)
                            {
                                //lbllastcartno.Text = dt.Rows[0]["cartonto"].ToString();
                                _endingcartno1 = Convert.ToInt32(ct.Rows[0]["cartonto"].ToString());
                                _startincartno1 = Convert.ToInt32(ct.Rows[0]["cartonto"].ToString());

                                Int32 X1 = _startincartno1 + 1;
                                Int32 X2 = _endingcartno1 + 1;
                                _startincartno = X1;
                                _endingcartno = X2;

                            }
                            else
                            {
                                _endingcartno1 = 0; _startincartno1 = 0;
                            }
                        }


                        _balqty = _calqty * Convert.ToInt32(TXTUNITBOX.Text);
                        _chkqty = Convert.ToInt32(dr.Cells["balanceqty"].Value.ToString()) - _balqty;
                        if (_chkqty <= 0) { _chkqty = 0; }


                        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                        {
                            cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                            size = dr.Cells["size"].Value.ToString(),
                            tempshiftqty = _balqty,
                            actualshiftqty = 0,
                            //noofcartno = Convert.ToInt32(_cutqty / _calqty),
                            waist = dr.Cells["waist"].Value.ToString(),
                            inseam = dr.Cells["inseam"].Value.ToString(),
                            unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                            cartonfrom = _startincartno,
                            cartonto = _endingcartno,
                            packtype = _pktype,
                            partycuttingid = _partycuttingid,
                            invoiceno = null,
                            balancepackqty = _chkqty,
                            hitid = Convert.ToInt32(lblasoshitid.Text),
                            pono = Convert.ToInt32(txtpo_marker.Text),
                            poid = Convert.ToInt32(lblpoid.Text),
                            markerid = Convert.ToInt32(lblasoshitid.Text),
                            corebywarehousetype = "SKELM QTY",
                        };

                        context.packingitemlists.InsertOnSubmit(pk);
                        context.SubmitChanges();
                        _counter = _endingcartno;

                        DataTable dtupdate = new DataTable();
                        dtupdate = bal.updategethitwiseqtybyhitid("updategethitwiseqtybyhitid", Convert.ToInt32(rowID), _chkqty);

                        var updatedigit = (from x in context.packingitemlists
                                           where x.pkitemid == pk.pkitemid
                                           select x).ToList();
                        if (updatedigit.Count() > 0)
                        {
                            Int32 _start = 0;
                            Int32 _end = 0;
                            Int32 _val = 0;
                            _end = Convert.ToInt32(updatedigit[0].cartonto);
                            _start = Convert.ToInt32(updatedigit[0].cartonfrom);
                            Int32 _LASTCRTN = 0;
                            Int32 _START1 = 0;
                            for (int x = _start; x < (_start + _calqty); x++)
                            {

                                if (x == _start)
                                {

                                    _cartondigit = Convert.ToString(_start);
                                    _LASTCRTN = _start;

                                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                                    {
                                        isactive = true,
                                        number = x,
                                        pkitemid = pk.pkitemid,
                                        status = "PACKING PROCESS",
                                        qty = Convert.ToInt32(TXTUNITBOX.Text),

                                    };
                                    context.packingitemlistnumbers.InsertOnSubmit(n);
                                    context.SubmitChanges();

                                }
                                else
                                {
                                    _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(x));
                                    _LASTCRTN = x;
                                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                                    {
                                        isactive = true,
                                        number = x,
                                        pkitemid = pk.pkitemid,
                                        status = "PACKING PROCESS",
                                        qty = Convert.ToInt32(TXTUNITBOX.Text),


                                    };
                                    context.packingitemlistnumbers.InsertOnSubmit(n);
                                    context.SubmitChanges();


                                }

                            }
                            foreach (App_Code.packingitemlist pkm in updatedigit)
                            {
                                pkm.cartondigit = _cartondigit;
                                pkm.cartonto = _LASTCRTN;
                                context.SubmitChanges();
                            }
                        }

                        //lbllastcartno.Text = _counter.ToString();

                        var update = (from x in context.partywisecuttingdetails
                                      where x.partycuttingid == _partycuttingid
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pk1 in update)
                            {
                                pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
                                if (pk1.totalbalfinalqty <= 0) { pk1.totalbalfinalqty = 0; }
                                context.SubmitChanges();
                            }
                        }
                    }
                }
            }
            if (CHKASOSSPLQTY.Checked == true)
            {



                int _counter = 0;
                Int32 _crtn = Convert.ToInt32(txtspcrtn.Text);


                Int32 _balqty = 0;


                BAL_booking bal = new BAL_booking();
                DataTable dtgetid = new DataTable();

                DataTable gethitwisebalqty = new DataTable();

                gethitwisebalqty = bal.gethitwiseqtybyhitid("gethitwiseqtybyhitid", Convert.ToInt32(LBL_HITID.Text));

                if (gethitwisebalqty.Rows.Count > 0)
                {
                    for (int j = 0; j < gethitwisebalqty.Rows.Count; j++)
                    {
                        Int32 rowID = Convert.ToInt32(gethitwisebalqty.Rows[j]["id"].ToString().ToString());
                        Int32 _qty = Convert.ToInt32(gethitwisebalqty.Rows[j]["balanceqty"].ToString());

                        string _ssz = gethitwisebalqty.Rows[j]["size"].ToString().ToUpper();

                        _counter = _counter + _qty;

                        //_counter=14

                        if (_counter > (Convert.ToInt32(txtuom_spl.Text)))
                        {
                            _qty = _qty - (_counter - Convert.ToInt32(txtuom_spl.Text));


                        }

                        dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _ssz.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
                        Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

                        string _cartondigit = string.Empty;
                        txtspcrtn.Text = _crtn.ToString();
                        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                        {
                            cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                            size = _ssz.Trim().ToUpper(),
                            tempshiftqty = Convert.ToInt32(_qty),
                            actualshiftqty = 0,
                            unitperbox = Convert.ToInt32(txtuom_spl.Text),
                            cartonfrom = Convert.ToInt32(txtspcrtn.Text),
                            cartonto = Convert.ToInt32(txtspcrtn.Text),
                            packtype = "CARTNO",
                            partycuttingid = _partycuttingid,
                            invoiceno = null,
                            waist = dtgetid.Rows[0]["waist"].ToString(),
                            inseam = dtgetid.Rows[0]["inseam"].ToString(),
                            //balancepackqty = _balqty,
                            hitid = Convert.ToInt32(LBLHITID.Text),
                            pono = Convert.ToInt32(txtpo_marker.Text),
                            poid = Convert.ToInt32(lblpoid.Text),
                            markerid = Convert.ToInt32(lblasoshitid.Text),
                            cartondigit = txtspcrtn.Text.Trim(),

                        };

                        context.packingitemlists.InsertOnSubmit(pk);
                        context.SubmitChanges();
                        if (pk.pkitemid > 0)
                        {
                            DataTable dtupdate = new DataTable();
                            dtupdate = bal.updategethitwiseqtybyhitid("updategethitwiseqtybyhitid", Convert.ToInt32(rowID), _qty);

                            var updatedigit = (from x in context.packingitemlists
                                               where x.pkitemid == pk.pkitemid
                                               select x).ToList();
                            if (updatedigit.Count() > 0)
                            {

                                App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                                {
                                    isactive = true,
                                    number = Convert.ToInt32(txtspcrtn.Text),
                                    pkitemid = pk.pkitemid,
                                    status = "PACKING PROCESS",
                                    qty = Convert.ToInt32(_qty),

                                };
                                context.packingitemlistnumbers.InsertOnSubmit(n);
                                context.SubmitChanges();

                            }

                            var update = (from x in context.partywisecuttingdetails
                                          where x.partycuttingid == _partycuttingid
                                          select x).ToList();
                            if (update.Count() > 0)
                            {

                                foreach (App_Code.partywisecuttingdetail pk1 in update)
                                {
                                    //pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_qty);
                                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_qty);
                                    context.SubmitChanges();
                                }
                            }

                            if (_counter > (Convert.ToInt32(txtuom_spl.Text)))
                            {
                                _crtn = (_crtn + 1); _counter = 0;
                                txtspcrtn.Text = Convert.ToString(Convert.ToInt32(_crtn));
                                gethitwisebalqty = bal.gethitwiseqtybyhitid("gethitwiseqtybyhitid", Convert.ToInt32(LBL_HITID.Text));

                            }
                        }
                    }
                }

            }
        }

        private void CHKASOSSPLQTY_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKASOSSPLQTY.Checked == true)
            {
                dataGridView1.DataSource = null;
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                var getall = (from x in context.breakdownsheets
                              where x.hitid == Convert.ToInt32(LBL_HITID.Text)
                              select new
                              {
                                  x.ID,
                                  x.size,
                                  x.waist,
                                  x.inseam,
                                  x.balanceqty
                              }).ToList();
                if (getall.Count() > 0)
                {
                    dataGridView1.DataSource = getall;
                    Common.gridcolor2(dataGridView1);
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.packingitemlistnumbersummary PKKID = new garment_erp2.App_Code.packingitemlistnumbersummary()
            {
                datetime = DateTime.Now,
                isactive = true,
                regid = Common.UserID,

            };
            context.packingitemlistnumbersummaries.InsertOnSubmit(PKKID);
            context.SubmitChanges();
            if (PKKID.PKKID > 0)
            {


                BAL_booking bal = new BAL_booking();

                bal.Final_Cartonpacklist("updatepostatus_readytoship", Convert.ToInt32(LBL_HITID.Text.Trim()));

                bind_gvpowisebrifqty();


                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.finalpackinglist1("readymodeprint_create", Convert.ToInt32(lblpoid.Text));
                DataTable dtpackedqty = new DataTable();
                dtpackedqty = balacc.updatepackedqtybyreadytoshipmode("updatepackedqtybyreadytoshipmode", (txtpo_marker.Text.Trim()));

                for (int k = 0; k < dtpackedqty.Rows.Count; k++)
                {
                    Int32 _qty = 0;
                    _qty = Convert.ToInt32(dtpackedqty.Rows[k]["packedqty"].ToString());

                    Int32 _partycuttingid = 0;
                    _partycuttingid = Convert.ToInt32(dtpackedqty.Rows[k]["PARTYCUTTINGID"].ToString());

                    balacc.updatepackedqtybypartycuttingid("updatepackedqtybypartycuttingid", Convert.ToInt32(_partycuttingid), Convert.ToInt32(_qty));

                }

                BAL_MASTERCHART balm = new BAL_MASTERCHART();
                DataTable dtget = new DataTable();
                dtget = balm.getpkidbyinvoicefalse("getpkidbyinvoicefalse", Convert.ToInt32(lblpoid.Text));
                for (int j = 0; j < dtget.Rows.Count; j++)
                {
                    balm.updatepkkidbypkid("updatepkkidbypkid", PKKID.PKKID, Convert.ToInt32(dtget.Rows[j][0].ToString()));
                }

                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    App_Code.packingitemlistnumbernew pn = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["shipqty"].ToString(),
                        size = dt.Rows[k]["waist"].ToString(),
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,

                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn);
                    context.SubmitChanges();



                    App_Code.packingitemlistnumbernew pn2 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["NO OF CTN"].ToString(),
                        size = "TTL CTN",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn2);
                    context.SubmitChanges();

                    App_Code.packingitemlistnumbernew pn21 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["PCS/CRTN"].ToString(),
                        size = "PCS/ CRTN",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn21);
                    context.SubmitChanges();


                    App_Code.packingitemlistnumbernew pn211 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["SHIPQTY"].ToString(),
                        size = "TTL PCS",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn211);
                    context.SubmitChanges();

                    App_Code.packingitemlistnumbernew pn1 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["gw"].ToString(),
                        size = "GW",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn1);
                    context.SubmitChanges();


                    App_Code.packingitemlistnumbernew pn11 = new garment_erp2.App_Code.packingitemlistnumbernew()
                    {
                        from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                        inseam = dt.Rows[k]["inseam"].ToString(),
                        isactive = true,
                        mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                        poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                        pono = dt.Rows[k]["pono"].ToString(),
                        regid = Common.UserID,
                        shipqty = dt.Rows[k]["SHADNUMBER"].ToString(),
                        size = "SHADNUMBER",
                        to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                        PKKID = PKKID.PKKID,
                    };
                    context.packingitemlistnumbernews.InsertOnSubmit(pn11);
                    context.SubmitChanges();


                }
            }
            MessageBox.Show("DATA UPDATE SUCCESSFULLY IN READY TO SHIP MODE");
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void gvbalancepcslist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvbalancepcslist.Columns["BTNBALQTY"].Index && e.RowIndex >= 0)
            {
                Int32 _partycuttingid = 0;
                _partycuttingid = Convert.ToInt32(gvbalancepcslist["partycuttingid", e.RowIndex].Value.ToString());

                //Int32 _pkitemid = 0;
                //_pkitemid = Convert.ToInt32(gvbalancepcslist["pkitemid", e.RowIndex].Value.ToString());

                Int32 _BALQTY = 0;
                _BALQTY = Convert.ToInt32(gvbalancepcslist["BALQTY", e.RowIndex].Value.ToString());
                LBLBALPOCONTROLQTY.Text = _BALQTY.ToString();
                LBLPOCONTROLID.Text = _partycuttingid.ToString();

            }
        }

        private void btnbalancepcs_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _val = 0;
            for (int i1 = 0; i1 < gvpocontrolchartlist.SelectedRows.Count; i1++)
            {
                _val = _val + Convert.ToInt32(gvpocontrolchartlist.SelectedRows[i1].Cells[2].Value.ToString());
            }
            DataTable dtbalpcs = new DataTable();
            dtbalpcs = balacc.GetBalancePcsByPoid("GetBalancePcsByPoid", Convert.ToInt32(lblpoid.Text.Trim()));

            DataTable dtupdatedcnt = new DataTable();
            dtupdatedcnt = balacc.GetBalancePcsByPoid("GetUpdatebalancepcsbypoid", Convert.ToInt32(lblpoid.Text.Trim()));

            if (dtbalpcs.Rows.Count > 0) { lblBalnacePOpcs.Text = dtbalpcs.Rows[0]["Balqty"].ToString(); }
            int _ttlqty = 0;
            _ttlqty = _val + Convert.ToInt32(dtupdatedcnt.Rows[0][0].ToString());

            if (_val <= Convert.ToInt32(LBLBALPOCONTROLQTY.Text))
            {
                if (_ttlqty <= Convert.ToInt32(lblBalnacePOpcs.Text.Trim()))
                {
                    for (int i = 0; i < gvpocontrolchartlist.SelectedRows.Count; i++)
                    {
                        App_Code.productionbalancepcschartlist bal1 = new garment_erp2.App_Code.productionbalancepcschartlist()
                        {
                            datetime = DateTime.Now,
                            isactive = true,
                            partycuttingid = Convert.ToInt32(LBLPOCONTROLID.Text),
                            regid = Common.UserID,
                            pocontrolchartid = Convert.ToInt32(gvpocontrolchartlist.SelectedRows[i].Cells[0].Value.ToString()),
                            balqty = Convert.ToInt32(gvpocontrolchartlist.SelectedRows[i].Cells["Qty"].Value.ToString()),
                            poid = Convert.ToInt32(lblpoid.Text),
                            remark = _txtpocontrol_remak_balqty.Text.Trim().ToUpper(),

                        };
                        context.productionbalancepcschartlists.InsertOnSubmit(bal1);
                        context.SubmitChanges();
                    }
                    bal.updatepocontrolchart("updatepocontrolchart", Convert.ToInt32(LBLPKITEMID_UPDATEBALQTY.Text.Trim()));
                    bal.updatepocontrolchart("updatepocontrolchartBYCLOSED", Convert.ToInt32(LBLPOCONTROLID.Text.Trim()));

                    BIND_POCONTROCHARTCATEGORYNAMELIST();
                    bind_balancepcslist();
                    LBLPOCONTROLID.Text = "0";
                    LBLBALPOCONTROLQTY.Text = "0";
                }
                else { MessageBox.Show("NOT ALLOWED ! PLEASE CHECK BALANCE QTY", "PO CONTROL CHART", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
            else { MessageBox.Show("NOT ALLOWED ! PLEASE CHECK BALANCE QTY", "PO CONTROL CHART", MessageBoxButtons.OK, MessageBoxIcon.Warning); }

            //LBLPKITEMID_UPDATEBALQTY


        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chkfinalupdate_CheckedChanged(object sender, EventArgs e)
        {
            gvupdatefinalpklist.Columns.Clear();

            if (chkfinalupdate.Checked == true)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                gvupdatefinalpklist.DataSource = dt;
                dt = bal.getlaywiseqtyallocationeachoperation1("updatefinalclosedpklist", Convert.ToInt32(lblpoid.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    gvupdatefinalpklist.DataSource = dt;
                    Common.gridcolor2(gvupdatefinalpklist);

                    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                    gvupdatefinalpklist.Columns.Add(btn1);
                    btn1.HeaderText = "SELECT";
                    btn1.Text = "Click Me..";
                    btn1.Name = "btnpkUPDATE";
                    btn1.UseColumnTextForButtonValue = true;
                    gvupdatefinalpklist.Columns["PONO"].Visible = false;
                    gvupdatefinalpklist.Columns["COLOR"].Visible = false;
                    gvupdatefinalpklist.Columns["POID"].Visible = false;
                    gvupdatefinalpklist.Columns["PKID"].Visible = false;
                    gvupdatefinalpklist.Columns["PKITEMID"].Visible = false;
                    gvupdatefinalpklist.Columns["PLN_TO"].Visible = false;
                    gvupdatefinalpklist.Columns["PLN_FROM"].Visible = false;
                    gvupdatefinalpklist.Columns["MARKERID"].Visible = false;
                    gvupdatefinalpklist.Columns["partycuttingid"].Visible = false;

                    gvupdatefinalpklist.Columns["GW"].Width = 50;
                    gvupdatefinalpklist.Columns["SIZE"].Width = 50;
                    gvupdatefinalpklist.Columns["FNLQTY"].Width = 50;
                }
            }
        }

        private void btnupdatefinalpk_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt_packedqty = new DataTable();
            //TXTUPDATEPKCEDQTY

            dt = bal.Final_Cartonpacklist1("updatepackedqty_new_crt", Convert.ToInt32(TXTUPDATEPKCEDQTY.Text.Trim()), Convert.ToInt32(LBLPKID_UPDATEFINAL.Text.Trim()));

            dt_packedqty = bal.Final_Cartonpacklist1("updatepackedqty_new", Convert.ToInt32(TXTUPDATEPKCEDQTY.Text.Trim()), Convert.ToInt32(LBLPKITEMID_UPDATEFINAL.Text.Trim()));

            dt_packedqty = bal.Final_Cartonpacklist("sumfinalqtybypartycuttingid", Convert.ToInt32(LBLPARTYCUTTINGID_UPDATEFINAL.Text.Trim()));
            bal.updatepackedqty("updatepackedqty_packinglist", Convert.ToInt32(LBLPARTYCUTTINGID_UPDATEFINAL.Text.Trim()), Convert.ToInt32(dt_packedqty.Rows[0][0].ToString()));

            LBLPARTYCUTTINGID_UPDATEFINAL.Text = "0";

            LBLPKITEMID_UPDATEFINAL.Text = "0";

            LBLPKID_UPDATEFINAL.Text = "0";
        }

        private void gvupdatefinalpklist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvupdatefinalpklist.Columns["btnpkUPDATE"].Index && e.RowIndex >= 0)
            {
                LBLPARTYCUTTINGID_UPDATEFINAL.Text = (gvupdatefinalpklist["partycuttingid", e.RowIndex].Value.ToString());

                LBLPKITEMID_UPDATEFINAL.Text = (gvupdatefinalpklist["PKITEMID", e.RowIndex].Value.ToString());

                LBLPKID_UPDATEFINAL.Text = (gvupdatefinalpklist["PKID", e.RowIndex].Value.ToString());


            }
        }

        private void btnprintsummary_Click(object sender, EventArgs e)
        {
            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Summary?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                Int32 i = 0;
                //dtreport = dtmain;

                Int32 _lpoitemid = 0;

                if (CHKFRHMTL.Checked == true)
                {


                    dtreport = bal.PackingSummary_FRHMTL("packinglistsummaryprint_FRHMTL", Convert.ToInt32(LBLHITID.Text), txtpo_marker.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblpoid.Text));
                    if (dtreport.Rows.Count > 0)
                    {
                        this.Text = "PACKING LIST";
                        this.Enabled = true;

                        rptViewer r = new rptViewer();
                        r.View_Report_PONO("FARAH PACKINGLISTSUMMARYPRINT", "", dtreport, "L");
                        r.Show();
                    }
                }
                else
                {

                    dtreport = bal.PackingSummary("packinglistsummaryprint", Convert.ToInt32(lblpoid.Text));
                    if (dtreport.Rows.Count > 0)
                    {
                        this.Text = "PACKING LIST";
                        this.Enabled = true;

                        rptViewer r = new rptViewer();
                        r.View_Report_PONO("PACKINGLISTSUMMARYPRINT", "", dtreport, "L");
                        r.Show();
                    }
                }
                this.Text = "PACKING LIST";
                this.Enabled = true;

            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.packingitemlistnumbers
                          where x.poid == Convert.ToInt32(lblpoid.Text)
                          select x).ToList();
            if (getall.Count() > 0)
            {
                foreach (App_Code.packingitemlistnumber pk in getall)
                {
                    //pk.invoicepattern = txtinvoiceno.Text.Trim();
                    pk.mdanumber = txtmdanumber.Text.Trim();
                    pk.lastupdatedate = DateTime.Now;
                    context.SubmitChanges();

                }
                MessageBox.Show("INVOICE UPDATE SUCCESSFULLY");

            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Summary?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                Int32 i = 0;
                //dtreport = dtmain;

                Int32 _lpoitemid = 0;


                dtreport = bal.PackingSummary("packinglistprintformate", Convert.ToInt32(lblpoid.Text));
                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PACKING LIST";
                    this.Enabled = true;

                    rptViewer r = new rptViewer();
                    r.View_Report_PONO("Copy of ASOSPACKINGLIST", "", dtreport, "L");
                    r.Show();
                }

                this.Text = "PACKING LIST";
                this.Enabled = true;

            }
        }

        public bool Validation_BetweenShipQtyAndCutQtyLive()
        {


            bool flage = false;
            if (gvlivepklist.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvlivepklist.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvlivepklist.SelectedRows[k].Index;

                    Int32 _qty = 0;
                    _qty = Convert.ToInt32(gvlivepklist["qty", selectedIndex].Value.ToString());



                    string _sz = string.Empty;
                    _sz = Convert.ToString(gvlivepklist["size", selectedIndex].Value.ToString());


                    bal_add_accountinvoice bal = new bal_add_accountinvoice();
                    DataTable dtCutQty = new DataTable();
                    DataTable dtPackQty = new DataTable();

                    dtCutQty = bal.CheckListSizewiseponoandcolor("GetSizewiseCutqtybyponoandcolor", Convert.ToInt32(lblpoid.Text.Trim()), _sz.Trim().ToUpper(), lblcolorname.Text.Trim().ToUpper(), txtpo_marker.Text.Trim().ToUpper());
                    dtPackQty = bal.CheckListSizewiseponoandcolor("GetSizewisePackqtybyponoandcolor", Convert.ToInt32(lblpoid.Text.Trim()), _sz.Trim().ToUpper(), lblcolorname.Text.Trim().ToUpper(), txtpo_marker.Text.Trim().ToUpper());
                    Int32 _CutQty = 0;
                    Int32 _PackQty = 0;
                    _CutQty = Convert.ToInt32(dtCutQty.Rows[0][0].ToString());
                    _PackQty = _qty + Convert.ToInt32(dtPackQty.Rows[0][0].ToString());

                    if (_PackQty > _CutQty)
                    {
                        flage = true;
                        MessageBox.Show("Dear " + Common.username1 + " Not Allowed To Pack More Than Cut Qty Please Check  -> , size : " + _sz + " -> , Cutqty : " + _CutQty + " ,PackQty : " + _PackQty + "");
                        break;
                    }

                }
            }
            return flage;
        }

        public bool Validation_BetweenShipQtyAndCutQty()
        {


            bool flage = false;
            if (GVLIVEPACKEDQTY.SelectedRows.Count > 0)
            {
                for (int k = 0; k < GVLIVEPACKEDQTY.SelectedRows.Count; k++)
                {
                    int selectedIndex = GVLIVEPACKEDQTY.SelectedRows[k].Index;

                    Int32 _qty = 0;
                    _qty = Convert.ToInt32(GVLIVEPACKEDQTY["qty", selectedIndex].Value.ToString());

                    string _sz = string.Empty;
                    _sz = Convert.ToString(GVLIVEPACKEDQTY["size", selectedIndex].Value.ToString());

                    bal_add_accountinvoice bal = new bal_add_accountinvoice();
                    DataTable dtCutQty = new DataTable();
                    DataTable dtPackQty = new DataTable();

                    dtCutQty = bal.CheckListSizewiseponoandcolor("GetSizewiseCutqtybyponoandcolor", Convert.ToInt32(lblpoid.Text.Trim()), _sz.Trim().ToUpper(), lblcolorname.Text.Trim().ToUpper(), txtpo_marker.Text.Trim().ToUpper());
                    dtPackQty = bal.CheckListSizewiseponoandcolor("GetSizewisePackqtybyponoandcolor", Convert.ToInt32(lblpoid.Text.Trim()), _sz.Trim().ToUpper(), lblcolorname.Text.Trim().ToUpper(), txtpo_marker.Text.Trim().ToUpper());
                    Int32 _CutQty = 0;
                    Int32 _PackQty = 0;
                    _CutQty = Convert.ToInt32(dtCutQty.Rows[0][0].ToString());
                    _PackQty = _qty + Convert.ToInt32(dtPackQty.Rows[0][0].ToString());

                    if (_PackQty > _CutQty)
                    {
                        flage = true;
                        MessageBox.Show("Dear " + Common.username1 + " Not Allowed To Pack More Than Cut Qty Please Check  -> , size : " + _sz + " -> , Cutqty : " + _CutQty + " ,PackQty : " + _PackQty + "");
                        break;
                    }
                }
            }
            return flage;
        }
        public bool Validation_BetweenShipQtyAndCutQty_Update()
        {


            bool flage = false;
            if (GVLIVEPACKEDQTY.SelectedRows.Count > 0)
            {
                for (int k = 0; k < GVLIVEPACKEDQTY.SelectedRows.Count; k++)
                {
                    int selectedIndex = GVLIVEPACKEDQTY.SelectedRows[k].Index;

                    Int32 _qty = 0;
                    _qty = Convert.ToInt32(txtupdatepackqty.Text.Trim());

                    string _sz = string.Empty;
                    _sz = Convert.ToString(GVLIVEPACKEDQTY["size", selectedIndex].Value.ToString());

                    bal_add_accountinvoice bal = new bal_add_accountinvoice();
                    DataTable dtCutQty = new DataTable();
                    DataTable dtPackQty = new DataTable();

                    dtCutQty = bal.CheckListSizewiseponoandcolor("GetSizewiseCutqtybyponoandcolor", Convert.ToInt32(lblpoid.Text.Trim()), _sz.Trim().ToUpper(), lblcolorname.Text.Trim().ToUpper(), txtpo_marker.Text.Trim().ToUpper());
                    dtPackQty = bal.CheckListSizewiseponoandcolor("GetSizewisePackqtybyponoandcolor", Convert.ToInt32(lblpoid.Text.Trim()), _sz.Trim().ToUpper(), lblcolorname.Text.Trim().ToUpper(), txtpo_marker.Text.Trim().ToUpper());
                    Int32 _CutQty = 0;
                    Int32 _PackQty = 0;
                    _CutQty = Convert.ToInt32(dtCutQty.Rows[0][0].ToString());
                    _PackQty = _qty + Convert.ToInt32(dtPackQty.Rows[0][0].ToString());

                    if (_PackQty > _CutQty)
                    {
                        flage = true;
                        MessageBox.Show("Dear " + Common.username1 + " Not Allowed To Pack More Than Cut Qty Please Check  -> , size : " + _sz + " -> , Cutqty : " + _CutQty + " ,PackQty : " + _PackQty + "");
                        break;
                    }
                }
            }
            return flage;
        }
        private void btnpckedupdate_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            Int32 _tempshiftqty = 0;

            if (Validation_BetweenShipQtyAndCutQty_Update().Equals(false))
            {
                if (GVLIVEPACKEDQTY.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < GVLIVEPACKEDQTY.SelectedRows.Count; k++)
                    {
                        int selectedIndex = GVLIVEPACKEDQTY.SelectedRows[k].Index;

                        Int32 _PKID = 0;
                        _PKID = Convert.ToInt32(GVLIVEPACKEDQTY["PKID", selectedIndex].Value.ToString());

                        Int32 _PKitemID = 0;
                        _PKitemID = Convert.ToInt32(GVLIVEPACKEDQTY["pkitemid", selectedIndex].Value.ToString());

                        Int32 _qty = 0;
                        _qty = Convert.ToInt32(GVLIVEPACKEDQTY["qty", selectedIndex].Value.ToString());
                        _qty = _qty + Convert.ToInt32(txtupdatepackqty.Text.Trim());
                        decimal _GW = 0;
                        _GW = Convert.ToDecimal(GVLIVEPACKEDQTY["GW", selectedIndex].Value.ToString());

                        Int32 _no1 = 0;
                        _no1 = Convert.ToInt32(GVLIVEPACKEDQTY["number", selectedIndex].Value.ToString());

                        string _sz = string.Empty;
                        _sz = Convert.ToString(GVLIVEPACKEDQTY["size", selectedIndex].Value.ToString());

                        context = new garment_erp2.App_Code.erpdbDataContext();

                        //  dt = bal.updatepackinggoods1("updatepackinggoodsnumber", Convert.ToInt32(_PKID), Convert.ToInt32(_qty), _GW);
                        //dt = bal.updatepackinggoods1("updatepackinggoodsnumber_PKITEMID", Convert.ToInt32(_pkitemid), Convert.ToInt32(_qty), _GW);
                        dt = bal.updatepackinggoods11("updatepackinggoodsnumber1", Convert.ToInt32(_PKID), Convert.ToInt32(_qty), _GW, _no1);


                        bal.UPDATACTUALQTYLISTandsize("UPDATACTUALQTYLIST", Convert.ToInt32(_PKitemID), _sz.Trim());

                        DataTable dtpartycuttingid = new DataTable();
                        dtpartycuttingid = bal.UPDATACTUALQTYLIST("getpartycuttingidnbypkitemid", Convert.ToInt32(_PKitemID));
                        if (dtpartycuttingid.Rows.Count > 0)
                        {

                            bal.UPDATACTUALQTYLIST("UPDATACTUALQTYonpckedqtyLIST", Convert.ToInt32(dtpartycuttingid.Rows[0][0].ToString()));
                        }
                        //DataTable get = new DataTable();
                        //get = bal.UPDATACTUALQTYLIST("getQTYANDFINALCARTONBYPKITEMID", Convert.ToInt32(_PKitemID));
                        //if (get.Rows.Count > 0)
                        //{
                        //    for (int s = 0; s < get.Rows.Count; s++)
                        //    {
                        //        bal.UPDATEQTYANDFINALCARTONBYPKITEMID("UPDATEQTYANDFINALCARTONBYPKITEMID", Convert.ToInt32(_PKitemID), Convert.ToInt32(get.Rows[s]["QTY"].ToString()), Convert.ToInt32(get.Rows[s]["FINAL-FROM"].ToString()), Convert.ToInt32(get.Rows[s]["FINAL-TO"].ToString()));
                        //    }
                        //}

                    }
                    livepacking(); GETSUMMARYPOPACKED();
                }
                MessageBox.Show("UPDATED final packed qty updated");


                GETSUMMARYPOPACKED();
            }
        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void gvratio_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage12_Click(object sender, EventArgs e)
        {

        }

        private void chklandmark_CheckedChanged(object sender, EventArgs e)
        {
            //if (chklandmark.Checked == true)
            //{
            //    BIND_TERRITORYSTICKERLIST();
            //}
        }

        private void BIND_TERRITORYSTICKERLIST()
        {
            DataTable dt = new DataTable();
            gvsizewise_policetrs.DataSource = dt;
            BAL_booking bal = new BAL_booking();

        }

        private void txtpono_policetrs_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_policetrs();
            }
        }

        private void bind_policetrs()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.check_getproductname("polictrssizeqtylist", txtpcsperctn.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvsizewise_policetrs.DataSource = dt;
                Common.gridcolor2(gvsizewise_policetrs);
            }
        }

        private void BTNPOLICETRS_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //Int32 _tempshiftqty = 0;

            //if (gvsizewise_policetrs.SelectedRows.Count > 0)
            //{
            //    for (int k = 0; k < gvsizewise_policetrs.SelectedRows.Count; k++)
            //    {
            //        int selectedIndex = gvsizewise_policetrs.SelectedRows[k].Index;

            //        Int32 _PARTYCUTTINGID = 0;
            //        _PARTYCUTTINGID = Convert.ToInt32(gvsizewise_policetrs["PARTYCUTTINGID", selectedIndex].Value.ToString());
            //        Int32 _qty = 0;
            //        _qty = Convert.ToInt32(gvsizewise_policetrs["UPDATEPACKQTY", selectedIndex].Value.ToString());


            //        context = new garment_erp2.App_Code.erpdbDataContext();
            //        bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            //        //dt = bal.createbundleno("updatepackedqty", Convert.ToInt32(_qty), Convert.ToInt32(_PARTYCUTTINGID));
            //        dt = balacc.updatepackedqtybyid("updatepackedqtybyid", Convert.ToInt32(_PARTYCUTTINGID), Convert.ToInt32(_qty));

            //    }
            //    MessageBox.Show("packed qty updated");
            //    bind_policetrs();
            //}
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            Int32 ctn = 0;
            foreach (DataGridViewRow dr in gvsizewise_policetrs.Rows)
            {
                ctn = ctn + 1;
                Int32 _getqty = 0;
                _getqty = Convert.ToInt32(dr.Cells["qty"].Value.ToString());
                Int32 _requiredqty = 0;
                Int32 _balqty = 0;
                Int32 _partycuttingid = 0;
                if (_getqty >= Convert.ToInt32(txtpcsperctn.Text))
                {
                    _balqty = _getqty % Convert.ToInt32(txtpcsperctn.Text);
                    _requiredqty = _getqty / Convert.ToInt32(txtpcsperctn.Text);
                    _partycuttingid = Convert.ToInt32(dr.Cells["partycuttingid"].Value.ToString());


                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                    {
                        datetime = DateTime.Now,
                        isactive = true,
                        number = ctn,
                        status = "PACKING PROCESS",
                        qty = Convert.ToInt32(txtpcsperctn.Text),
                        PACKTYPE = "CARTON",
                        mergekey = 0,
                        poid = Convert.ToInt32(lblpoid.Text),
                        grossweight = Convert.ToDecimal(0),
                        SHADNUMBER = "0",
                        partycuttingid = _partycuttingid,
                        lastupdatedate = DateTime.Now,
                        invoicedonumber = 0,
                        invoiceno = 0,
                        invoicepattern = "",


                    };
                    context.packingitemlistnumbers.InsertOnSubmit(n);
                    context.SubmitChanges();
                }
            }

            Int32 _ttlqty = 0;
            ctn = ctn + 1;
            //

            foreach (DataGridViewRow dr in gvsizewise_policetrs.Rows)
            {

                Int32 _partycuttingid = 0;
                Int32 _getqty = 0;
                _getqty = Convert.ToInt32(dr.Cells["qty"].Value.ToString());

                _ttlqty = _ttlqty + _getqty;


                if (_ttlqty <= Convert.ToInt32(txtpcsperctn.Text))
                {
                    _partycuttingid = Convert.ToInt32(dr.Cells["partycuttingid"].Value.ToString());

                    App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                    {
                        datetime = DateTime.Now,
                        isactive = true,
                        number = ctn,
                        status = "PACKING PROCESS",
                        qty = Convert.ToInt32(_ttlqty),
                        PACKTYPE = "CARTON",
                        mergekey = 0,
                        poid = Convert.ToInt32(lblpoid.Text),
                        grossweight = Convert.ToDecimal(0),
                        SHADNUMBER = "0",
                        partycuttingid = _partycuttingid,
                        lastupdatedate = DateTime.Now,
                        invoicedonumber = 0,
                        invoiceno = 0,
                        invoicepattern = "",


                    };
                    context.packingitemlistnumbers.InsertOnSubmit(n);
                    context.SubmitChanges();
                }
            }

        }

        private void CHKSIZEROUND_CheckedChanged(object sender, EventArgs e)
        {
            //gvratio.Columns[0].HeaderText = "SIZE";
            //gvratio.Columns[1].HeaderText = "RATIO";
            //gvratio.Columns[2].HeaderText = "QTY REQ.";
            //gvratio.Columns[3].HeaderText = "NO OF CTN";
            //gvratio.Columns[4].HeaderText = "BAL QTY";

            foreach (DataGridViewRow dr in gvratio.Rows)
            {
                dr.Cells[3].Value = Convert.ToString(Convert.ToInt32(dr.Cells[2].Value.ToString()) / (Convert.ToInt32(dr.Cells[1].Value.ToString())));

                Int32 _TTLQTY = (Convert.ToInt32(dr.Cells[1].Value.ToString()) * (Convert.ToInt32(dr.Cells[3].Value.ToString())));

                dr.Cells[4].Value = Convert.ToString(Convert.ToInt32(dr.Cells[2].Value.ToString()) - _TTLQTY);

            }
        }

        private void chksgle_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void gvfinalpksummary_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //Int32 _tempshiftqty = 0;

            //if (GVLIVEPACKEDQTY.SelectedRows.Count > 0)
            //{
            //    App_Code.packingitemlistnumbersummary sum = new garment_erp2.App_Code.packingitemlistnumbersummary()
            //    {
            //        datetime = DateTime.Now,
            //        regid = Common.UserID,
            //    };
            //    context.packingitemlistnumbersummaries.InsertOnSubmit(sum);
            //    context.SubmitChanges();

            //    if (sum.PKKID > 0)
            //    {
            //        for (int k = 0; k < GVLIVEPACKEDQTY.SelectedRows.Count; k++)
            //        {
            //            int selectedIndex = GVLIVEPACKEDQTY.SelectedRows[k].Index;

            //            Int32 _PKID = 0;
            //            _PKID = Convert.ToInt32(GVLIVEPACKEDQTY["PKID", selectedIndex].Value.ToString());

            //            Int32 _PKitemID = 0;
            //            _PKitemID = Convert.ToInt32(GVLIVEPACKEDQTY["pkitemid", selectedIndex].Value.ToString());

            //            Int32 _qty = 0;
            //            _qty = Convert.ToInt32(GVLIVEPACKEDQTY["qty", selectedIndex].Value.ToString());

            //            decimal _GW = 0;
            //            _GW = Convert.ToDecimal(GVLIVEPACKEDQTY["GW", selectedIndex].Value.ToString());

            //            Int32 _no1 = 0;
            //            _no1 = Convert.ToInt32(GVLIVEPACKEDQTY["number", selectedIndex].Value.ToString());

            //            string _sz = string.Empty;
            //            _sz = Convert.ToString(GVLIVEPACKEDQTY["size", selectedIndex].Value.ToString());

            //            context = new garment_erp2.App_Code.erpdbDataContext();
            //            var getall = (from x in context.packingitemlistnumbers
            //                          where x.pkid == _PKID
            //                          select x).ToList();
            //            if (getall.Count() > 0)
            //            {
            //                foreach (App_Code.packingitemlistnumber pks in getall)
            //                {
            //                    pks.PKKID = sum.PKKID;
            //                    context.SubmitChanges();
            //                }
            //            }

            //            DataTable dtpartycuttingid = new DataTable();
            //            dtpartycuttingid = bal.UPDATACTUALQTYLIST("getpartycuttingidnbypkitemid", Convert.ToInt32(_PKitemID));
            //            if (dtpartycuttingid.Rows.Count > 0)
            //            {

            //            }

            //        }
            //        updatesizewisesummary(sum.PKKID);
            //        livepacking(); GETSUMMARYPOPACKED();
            //    }
            //}

            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //Int32 _tempshiftqty = 0;

            if (GVLIVEPACKEDQTY.SelectedRows.Count > 0)
            {
                BAL_Add_Febric balfb = new BAL_Add_Febric();
                DataTable dtmergekey = new DataTable();
                dtmergekey = balfb.getmergekeynumber("getmergekeynumber", Convert.ToInt32(lblpoid.Text));
                Int32 _mkey = 0;

                if (dtmergekey.Rows.Count > 0)
                {
                    _mkey = Convert.ToInt32(dtmergekey.Rows[0][0].ToString()) + 1;
                }
                else { _mkey = 1; }
                for (int k = 0; k < GVLIVEPACKEDQTY.SelectedRows.Count; k++)
                {
                    int selectedIndex = GVLIVEPACKEDQTY.SelectedRows[k].Index;

                    Int32 _PKID = 0;
                    _PKID = Convert.ToInt32(GVLIVEPACKEDQTY["PKID", selectedIndex].Value.ToString());

                    string _SHNO = string.Empty;
                    _SHNO = Convert.ToString(GVLIVEPACKEDQTY["SHADNO", selectedIndex].Value.ToString());

                    dtmergekey = balfb.updatemergekeynumber1("updatemergekeynumber", _PKID, Convert.ToInt32(_mkey), Convert.ToInt32(lblpoid.Text), _SHNO);

                }
            }
            livepacking(); GETSUMMARYPOPACKED();
            gettableformatesize_readygoods();
        }

        private void updatesizewisesummary(int p)
        {
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            BO_MASTERCHART objmaster = new BO_MASTERCHART();
            objmaster.Pkkid = p;
            dt = balmaster.getpackedqtysummary("getpackedqtysummary", p);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    objmaster.Partycuttingid = Convert.ToInt32(dt.Rows[i]["partycuttingid"].ToString());
                    objmaster.Poid = Convert.ToInt32(lblpoid.Text);
                    objmaster.Qty = Convert.ToInt32(dt.Rows[i]["qty"].ToString());
                    objmaster.To = Convert.ToInt32(dt.Rows[i]["to"].ToString());
                    objmaster.From = Convert.ToInt32(dt.Rows[i]["from"].ToString());
                    objmaster.Gw = Convert.ToDecimal(dt.Rows[i]["gw"].ToString());
                    objmaster.Pkkid = Convert.ToInt32(p);

                    try
                    {
                        balmaster.updatepackedqtysummary("updatepackedqtysummary", objmaster);

                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
        }

        private void txtpono_policetrs_TextChanged(object sender, EventArgs e)
        {

        }

        private void label56_Click(object sender, EventArgs e)
        {

        }

        private void GVFINALPKLIST_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

        }



        private void btnfinalprint_Click(object sender, EventArgs e)
        {
            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("You want to Print PackingList?", "FINAL PACKING LIST ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();

                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                Int32 i = 0;
                //dtreport = dtmain;

                Int32 _lpoitemid = 0;


                dtreport = bal.finalpackinglist1("FINALPACKINGLIST_PRINT", Convert.ToInt32(lblpoid.Text));

                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "FINAL PACKING LIST";
                    this.Enabled = true;

                    if (cmbfinalpacking.Text == "")
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report_PONO_ACCOUNT("Copy of FINALPACKINGLIST", "", dtreport, "p");
                        r.Show();
                    }
                    else if (cmbfinalpacking.Text.Trim() == "FARAH AND MATALAN PACKINGLIST")
                    {

                        rptViewer r = new rptViewer();
                        r.View_Report_PONO_ACCOUNT("FARAHANDMATALENFINALPACKINGLIST", "", dtreport, "L");
                        r.Show();
                    }
                    else if (cmbfinalpacking.Text.Trim() == "ASOS AND TOPMAN PACKING LIST")
                    {

                        rptViewer r = new rptViewer();
                        r.View_Report_PONO_ACCOUNT("ASOSFINALPACKINGLIST", "", dtreport, "p");
                        r.Show();
                    }

                    if (cmbfinalpacking.Text.Trim() == "LANDMARK")
                    {
                        bal_add_accountinvoice balacc1 = new bal_add_accountinvoice();
                        DataTable dt1 = balacc1.checklist_pomislist11("landmarkinvoiceprintsummary_PK1", Convert.ToInt32(lblpoid.Text.Trim()));
                        dtreport = dt1;
                        rptViewer r = new rptViewer();
                        r.View_Report_PONO_ACCOUNT("LANDMARKPCKLIST", "", dtreport, "L");
                        r.Show();
                    }
                    else if (cmbfinalpacking.Text == "LANDMARK INVOICE1")
                    {
                        DataSet ds = new DataSet();

                        rptViewer r = new rptViewer();
                        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                        ds = balacc.landmarkinvoiceprintsummary("landmarkinvoiceprintsummary_PK1", Convert.ToInt32(lblpoid.Text.Trim()));
                        r = new rptViewer();

                        r.View_Report_PONO_ACCOUNT1_LANDMARK("landmarkpackinglist", "", ds, "l");
                        r.Show();
                    }
                    else if (cmbfinalpacking.Text == "LANDMARK INVOICE2")
                    {
                        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                        DataTable dt1 = balacc.landmarkinvoiceprintsummary1("landmarkinvoiceprintsummary1", Convert.ToInt32(lblpoid.Text.Trim()));

                        rptViewer r = new rptViewer();
                        r = new rptViewer();

                        r.View_Report_PONO1_landmark1("landmarkpackinglist", "", dt1, "P");

                        r.Show();
                    }
                }
                else
                {
                    if (cmbfinalpacking.Text.Trim() == "LANDMARK")
                    {
                        bal_add_accountinvoice balacc1 = new bal_add_accountinvoice();
                        DataTable dt1 = balacc1.checklist_pomislist11("landmarkinvoiceprintsummary_PK1", Convert.ToInt32(lblpoid.Text.Trim()));
                        dtreport = dt1;
                        rptViewer r = new rptViewer();
                        r.View_Report_PONO_ACCOUNT("LANDMARKPCKLIST", "", dtreport, "L");
                        r.Show();
                    }
                    else if (cmbfinalpacking.Text == "LANDMARK INVOICE1")
                    {
                        DataSet ds = new DataSet();

                        rptViewer r = new rptViewer();
                        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                        ds = balacc.landmarkinvoiceprintsummary("landmarkinvoiceprintsummary_PK1", Convert.ToInt32(lblpoid.Text.Trim()));
                        r = new rptViewer();

                        r.View_Report_PONO_ACCOUNT1_LANDMARK("landmarkpackinglist", "", ds, "l");
                        r.Show();
                    }
                    else if (cmbfinalpacking.Text == "LANDMARK INVOICE2")
                    {
                        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                        DataTable dt1 = balacc.landmarkinvoiceprintsummary1("landmarkinvoiceprintsummary1", Convert.ToInt32(lblpoid.Text.Trim()));

                        rptViewer r = new rptViewer();
                        r = new rptViewer();

                        r.View_Report_PONO1_landmark1("landmarkpackinglist", "", dt1, "P");

                        r.Show();
                    }
                }
                this.Text = "PACKING LIST";
                this.Enabled = true;

            }
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            lblmdanumber.Text = "0";
            gvreadygoods.DataSource = null;
            if (checkBox5.Checked == true)
            {
                gettableformatesize_readygoods();
            }
            App_Code.erpdbDataContext c = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in c.packingitemlistnumbers
                          where x.poid == Convert.ToInt32(lblpoid.Text)
                          select x).ToList();
            if (getall.Count() > 0)
            {
                lblmdanumber.Text = " MDA NUMBER : " + getall[0].mdanumber.Trim();
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "masterchart.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                string HtmlBody = ExportDatatableToHtml_fnl(readytoshipqtyexporttoexcel);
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
        }

        private void btnprint_Click(object sender, EventArgs e)
        {

        }

        private void ddlbrandname_SelectedIndexChanged(object sender, EventArgs e)
        {
            RS_N2W1 rs = new RS_N2W1();
            BO_MASTERCHART obj = new BO_MASTERCHART();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            dt = balacc.getinvoicedetailsbyinvoiceno("readytoshipgoodsdetails_onlyshipgoodsbybrandname", ddlbrandname.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvreadytoshipgoods.DataSource = dt;
                Common.gridcolor2(gvreadytoshipgoods);
            }
        }

        private void btninvoicedonumber_Click(object sender, EventArgs e)
        {
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            objacc.Towhom = txtdrivername.Text.Trim().ToUpper();
            if (rbtroad.Checked == true)
            {
                objacc.Waytype = "ROAD";
            }
            if (rbtcontainer.Checked == true)
            {
                objacc.Waytype = "CONTAINER";
            }
            objacc.Remark = txtremark1.Text.Trim().ToUpper();
            objacc.BRANDNAME = ddlbrandname.Text.Trim().ToUpper();
            objacc.Fcyid = Convert.ToInt32(Common.fcyid);
            objacc.Regid = Common.UserID;
            objacc.Datetime = DateTime.Now;

            DataTable dt = new DataTable();
            try
            {
                dt = balacc.insertinvoicedonumber("insertinvoicedonumber", objacc);
                foreach (DataGridViewRow dr in gvreadytoshipgoods.Rows)
                {
                    balacc.updateinvoicenodono("updateinvoicenodono", Convert.ToInt32(dr.Cells["poid"].Value.ToString()), Convert.ToInt32(dt.Rows[0][0].ToString()));

                }
                txtremark1.Text = "";
                txtdrivername.Text = "";
                DataTable dtprint = new DataTable();
                dtprint = balacc.getinvoicedonumberprint("getinvoicedonumberprint", Convert.ToInt32(dt.Rows[0][0].ToString()));
                if (dtprint.Rows.Count > 0)
                {

                    rptViewer r = new rptViewer();
                    r.View_Report_PONO_ACCOUNT("invoicedeliveryreport", "", dtprint, "P");
                    r.Show();

                }

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void button15_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            balacc.updateinvoiceno("taggingbarcodeupdate", Convert.ToInt32(txtbarcodehitid.Text), txtbarcodetagging.Text.Trim().ToUpper());
        }

        private void button16_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            bal.finalpackinglist1("updatepostatus_readygoods", Convert.ToInt32(LBL_HITID.Text.Trim()));

            MessageBox.Show("DATA UPDATE SUCCESSFULLY IN READY GOODS MODE..!");
        }

        private void txtpkbarcode_TextChanged(object sender, EventArgs e)
        {
            getbarcodedata(txtpkbarcode.Text.Trim());


        }

        public void getbarcodedata(string _barcode)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            dt2 = null;
            Int32 _cnt = 0;

            if (Convert.ToInt32(_barcode.Length) == Convert.ToInt32(_TXTBARCODEDIGIT.Text.Trim()))
            {
                GVPACKEDSCANNING.DataSource = dt;
                dt = balacc.GETBARCODEDETAILS_PO_PACKEDQTY("GETBARCODEDETAILS_PO_PACKEDQTY", txtpo_marker.Text.Trim(), lblcolorname.Text.Trim(), _barcode.Trim());
                if (dt.Rows.Count > 0)
                {
                    if (lblsizename.Text.Trim().ToUpper() == Convert.ToString(dt.Rows[0]["size"].ToString().Trim()))
                    {
                        if (dt.Rows.Count > 0)
                        {
                            if (Validation_BarcodeScanningSizewiseQtyCheck().Equals(false))
                            {
                                _cnt = Convert.ToInt32(lblpcs.Text) + 1;
                                lblpcs.Text = _cnt.ToString();
                                txtpkbarcode.Text = ""; txtpkbarcode.Focus();
                            }
                            if (Convert.ToInt32(LBLREQUIREDPCS.Text.Trim()) < Convert.ToInt32(lblpcs.Text.Trim()))
                            {
                                MessageBox.Show("WARNNNING :NOTE ALLOWED TO PACKED MORE THAN PLANNING QTY , PLEASE CHECK SIZE BASE QTY ", "WARNNING NOT ALLOWED..", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txtbarcodenumber.Focus();
                                lblpcs.Text = LBLREQUIREDPCS.Text;
                                PackingDept.packingexcessqtyform A = new PackingDept.packingexcessqtyform();
                                A.ShowDialog();
                            }
                            else
                            {
                                Insert_EachPcsScanning(Convert.ToInt32(LBLPKID.Text.Trim()), "CORRECT", Convert.ToString(dt.Rows[0]["size"].ToString().Trim()), 1, Common.UserID);
                                GVPACKEDSCANNING.DataSource = dt;
                                Common.gridcolor2(GVPACKEDSCANNING);
                                GVPACKEDSCANNING.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                                GVPACKEDSCANNING.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                                txtpkbarcode1.Text = "";
                                txtpkbarcode1.Focus();

                            }
                        }
                    }
                    else
                    {
                        //MessageBox.Show("ERROR : PLEASE CHECK GARMENT SIZE ", "SIZE WRONG", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Insert_EachPcsScanning(Convert.ToInt32(LBLPKID.Text.Trim()), "NEED TO REMOVE", Convert.ToString(dt.Rows[0]["size"].ToString().Trim()), 1, Common.UserID);
                        PNLWRONGSIZE.Visible = true;
                        LBLWRONGMSG.Text = Convert.ToString(dt.Rows[0]["size"].ToString().Trim());
                        lblCorrectSize.Text = lblsizename.Text.Trim().ToUpper();
                        LBLREMOVE.Text = Convert.ToString(dt.Rows[0]["size"].ToString().Trim());
                        LBLCORRECT.Text = lblsizename.Text.Trim().ToUpper();
                        LBLWRONGMSG.Text = "DEAR " + Common.Username1 + ", WRONG SIZE BARCODE SCANNED , PLEASE CALL TO SUPERVISER TO CORRECT BARCODE , ";
                        PNLPKBARCODE.Enabled = false;
                        lblWrongSize.Text = Convert.ToString(dt.Rows[0]["size"].ToString().Trim());
                        //Insert_EachPcsScanning

                        //txtpkbarcode.Focus();
                        //txtpkbarcode.SelectAll();

                    }
                }
                //else
                //{

                //    ////checkponoGETBARCODEDETAILS_PO_PACKEDQTY
                //    //DataTable check = new DataTable();
                //    //check = balacc.checkponoGETBARCODEDETAILS_PO_PACKEDQTY("checkponoGETBARCODEDETAILS_PO_PACKEDQTY", _barcode.Trim());
                //    //if (check.Rows.Count > 0)
                //    //{
                //    //    MessageBox.Show("SELECTED BARCODE PO NO " + check.Rows[0]["PONO"].ToString() + " PLEASE CHECK PONO", "WRONG PO NO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    //    txtpkbarcode.SelectAll();

                //    //}
                //}
            }
        }

        public void getbarcodedata_TopRight(string _barcode)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            dt2 = null;

            if (Convert.ToInt32(_barcode.Length) == Convert.ToInt32(_TXTBARCODEDIGIT.Text.Trim()))
            {
                dt = balacc.GETBARCODEDETAILS_PO_PACKEDQTY("GETBARCODEDETAILS_PO_PACKEDQTY", txtpo_marker.Text.Trim(), lblcolorname.Text.Trim(), _barcode.Trim());
                if (dt.Rows.Count > 0)
                {
                    if (lblsizename.Text.Trim().ToUpper() == Convert.ToString(dt.Rows[0]["size"].ToString().Trim()))
                    {
                        if (dt.Rows.Count > 0)
                        {
                            if (Convert.ToInt32(LBLREQUIREDPCS.Text.Trim()) < Convert.ToInt32(lblpcs.Text.Trim()))
                            {
                                MessageBox.Show("WARNNNING :NOTE ALLOWED TO PACKED MORE THAN PLANNING QTY , PLEASE CHECK SIZE BASE QTY ", "WARNNING NOT ALLOWED..", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txtbarcodenumber.Focus();
                                lblpcs.Text = LBLREQUIREDPCS.Text;
                                PackingDept.packingexcessqtyform A = new PackingDept.packingexcessqtyform();
                                A.ShowDialog();
                            }
                            txtpkbarcode.Text = "";
                            txtpkbarcode.Focus();
                        }
                    }
                    else
                    {
                        //MessageBox.Show("ERROR : PLEASE CHECK GARMENT SIZE ", "SIZE WRONG", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Insert_EachPcsScanning(Convert.ToInt32(LBLPKID.Text.Trim()), "Wrong Size Barcode Mention", Convert.ToString(dt.Rows[0]["size"].ToString().Trim()), 0, Common.UserID);
                        PNLWRONGSIZE.Visible = true;
                        LBLWRONGMSG.Text = Convert.ToString(dt.Rows[0]["size"].ToString().Trim());
                        lblCorrectSize.Text = lblsizename.Text.Trim().ToUpper();
                        LBLREMOVE.Text = Convert.ToString(dt.Rows[0]["size"].ToString().Trim());
                        LBLCORRECT.Text = lblsizename.Text.Trim().ToUpper();
                        LBLWRONGMSG.Text = "DEAR " + Common.Username1 + ", WRONG SIZE BARCODE SCANNED , PLEASE CALL TO SUPERVISER TO CORRECT BARCODE , ";
                        PNLPKBARCODE.Enabled = false;
                        lblWrongSize.Text = Convert.ToString(dt.Rows[0]["size"].ToString().Trim());
                        //Insert_EachPcsScanning



                        //txtpkbarcode.Focus();
                        //txtpkbarcode.SelectAll();

                    }
                }
            }
        }

        public void getbarcodedata_TopRight_Upperbarcode(string _barcode)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            dt2 = null;

            if (Convert.ToInt32(_barcode.Length) == Convert.ToInt32(_TXTBARCODEDIGIT.Text.Trim()))
            {
                dt = balacc.GETBARCODEDETAILS_PO_PACKEDQTY_MATLEN("GETBARCODEDETAILS_PO_PACKEDQTY_MATLEN", txtpo_marker.Text.Trim(), lblcolorname.Text.Trim(), _barcode.Trim());
                if (dt.Rows.Count > 0)
                {
                    if (lblsizename.Text.Trim().ToUpper() == Convert.ToString(dt.Rows[0]["size"].ToString().Trim()))
                    {
                        if (dt.Rows.Count > 0)
                        {

                            if (Convert.ToInt32(LBLREQUIREDPCS.Text.Trim()) < Convert.ToInt32(lblpcs.Text.Trim()))
                            {
                                MessageBox.Show("WARNNNING :NOTE ALLOWED TO PACKED MORE THAN PLANNING QTY , PLEASE CHECK SIZE BASE QTY ", "WARNNING NOT ALLOWED..", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txtbarcodenumber.Focus();
                                lblpcs.Text = LBLREQUIREDPCS.Text;

                            }
                            txtpkbarcode.Text = "";
                            txtpkbarcode.Focus();
                        }
                    }
                    else
                    {
                        //MessageBox.Show("ERROR : PLEASE CHECK GARMENT SIZE ", "SIZE WRONG", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Insert_EachPcsScanning(Convert.ToInt32(LBLPKID.Text.Trim()), "Wrong Size Barcode Mention", Convert.ToString(dt.Rows[0]["size"].ToString().Trim()), 0, Common.UserID);
                        PNLWRONGSIZE.Visible = true;
                        LBLWRONGMSG.Text = Convert.ToString(dt.Rows[0]["size"].ToString().Trim());
                        lblCorrectSize.Text = lblsizename.Text.Trim().ToUpper();
                        LBLREMOVE.Text = Convert.ToString(dt.Rows[0]["size"].ToString().Trim());
                        LBLCORRECT.Text = lblsizename.Text.Trim().ToUpper();
                        LBLWRONGMSG.Text = "DEAR " + Common.Username1 + ", WRONG SIZE BARCODE SCANNED , PLEASE CALL TO SUPERVISER TO CORRECT BARCODE , ";
                        PNLPKBARCODE.Enabled = false;
                        lblWrongSize.Text = Convert.ToString(dt.Rows[0]["size"].ToString().Trim());
                        //Insert_EachPcsScanning

                        //txtpkbarcode.Focus();
                        //txtpkbarcode.SelectAll();

                    }
                }
                //else
                //{

                //    //checkponoGETBARCODEDETAILS_PO_PACKEDQTY
                //    DataTable check = new DataTable();
                //    check = balacc.checkponoGETBARCODEDETAILS_PO_PACKEDQTY_Matlen("checkponoGETBARCODEDETAILS_PO_PACKEDQTY_Matlen", _barcode.Trim());
                //    if (check.Rows.Count > 0)
                //    {
                //        MessageBox.Show("SELECTED BARCODE PO NO " + check.Rows[0]["PONO"].ToString() + " PLEASE CHECK PONO", "WRONG PO NO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //        txtpkbarcode.SelectAll();

                //    }
                //}
            }
        }

        private void Insert_EachPcsScanning(Int32 _pkid, string _remark, string _size, Int32 _qty, Int32 _regid)
        {
            BAL_booking bal = new BAL_booking();
            bal.Insert_EachPcsScanning("Insert_EachPcsScanning", _pkid, _qty, _remark, _regid, _size);

        }

        public bool Validation_BarcodeScanningSizewiseQtyCheck()
        {
            bool flage = false;
            if (GVPACKEDSCANNING.Rows.Count > 0)
            {
                foreach (DataGridViewRow dr in GVPACKEDSCANNING.Rows)
                {


                    Int32 _qty = 0;
                    _qty = Convert.ToInt32(lblpcs.Text.Trim()) + 1;

                    string _sz = string.Empty;
                    _sz = Convert.ToString(lblsizename.Text.Trim().ToUpper());



                    bal_add_accountinvoice bal = new bal_add_accountinvoice();
                    DataTable dtCutQty = new DataTable();
                    DataTable dtPackQty = new DataTable();

                    dtCutQty = bal.CheckListSizewiseponoandcolor("GetSizewiseCutqtybyponoandcolor", Convert.ToInt32(lblpoid.Text.Trim()), _sz.Trim().ToUpper(), lblcolorname.Text.Trim().ToUpper(), txtpo_marker.Text.Trim().ToUpper());
                    dtPackQty = bal.CheckListSizewiseponoandcolor("GetSizewisePackqtybyponoandcolor", Convert.ToInt32(lblpoid.Text.Trim()), _sz.Trim().ToUpper(), lblcolorname.Text.Trim().ToUpper(), txtpo_marker.Text.Trim().ToUpper());
                    Int32 _CutQty = 0;
                    Int32 _PackQty = 0;
                    _CutQty = Convert.ToInt32(dtCutQty.Rows[0][0].ToString());
                    _PackQty = _qty + Convert.ToInt32(dtPackQty.Rows[0][0].ToString());

                    if (_PackQty > _CutQty)
                    {
                        flage = true;
                        MessageBox.Show("Dear " + Common.username1 + " Not Allowed To Pack More Than Cut Qty Please Check  -> , size : " + _sz + " -> , Cutqty : " + _CutQty + " ,PackQty : " + _PackQty + "");
                        break;
                    }
                }
            }
            return flage;
        }

        private void btnclosed_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            Int32 _tempshiftqty = 0;
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();

            if (Convert.ToInt32(lblpcs.Text) > 0)
            {
                if (Convert.ToInt32(lblpcs.Text) >= Convert.ToInt32(LBLCHECKPCS.Text))
                {
                    dt = bal.updatepackinggoods1("updatepackinggoodsnumber", Convert.ToInt32(LBLPKID.Text.Trim()), Convert.ToInt32(lblpcs.Text), Convert.ToDecimal(TXTGGW.Text.Trim()));
                    dt = bal.updatepackinggoods1("updatepackinggoodsnumber_PKITEMID", Convert.ToInt32(LBLPKITEMID.Text.Trim()), Convert.ToInt32(lblpcs.Text), Convert.ToDecimal(TXTGGW.Text.Trim()));
                    dt = bal.updatepackinggoods11_chklist("updatepackinggoodsnumber1", Convert.ToInt32(LBLPKID.Text.Trim()), Convert.ToInt32(lblpcs.Text), Convert.ToDecimal(TXTGGW.Text.Trim()), Convert.ToInt32(lblcrtn_barcode.Text.Trim()));

                    LBLACTUALQTYSHIP.Text = _tempshiftqty.ToString();
                    livepacking(); GETSUMMARYPOPACKED();
                    MessageBox.Show("PACKED QTY UPDATED...!");

                    PNLPKBARCODE.Visible = false; GVPACKEDSCANNING.DataSource = null;
                    lblsizename.Text = "";
                    livepacking(); GETSUMMARYPOPACKED();
                    if (chkbarcode.Checked == true)
                    {
                        GENERATEPRINTBARCODE(Convert.ToInt32(lblcrtn_barcode.Text.Trim()), Convert.ToInt32(LBLPKID.Text.Trim()));
                    }
                }
                else { MessageBox.Show("NO ALLOWED TO PACKED QTY MORE THEN PLANNED QTY "); }
            }
        }

        private void GENERATEPRINTBARCODE(Int32 _PKID, Int32 _PKID1)
        {
            //LBLPKID.Text.Trim()
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getbarcodepackingitemlistnumberbypkid1_mdanumber("getbarcodepackingitemlistnumberbypkid", Convert.ToInt32(_PKID), txtpo_marker.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblpoid.Text), lblmd.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                string _size = string.Empty;
                Int32 _qty = 0;
                for (int a = 0; a < dt.Rows.Count; a++)
                {
                    if (a == 0)
                    {
                        _size = dt.Rows[a]["SIZE"].ToString().Trim();
                        _qty = Convert.ToInt32(dt.Rows[a]["qty"].ToString());
                    }
                    else
                    {
                        _size = _size + "," + dt.Rows[a]["SIZE"].ToString();
                        _qty = _qty + Convert.ToInt32(dt.Rows[a]["qty"].ToString());
                    }

                }
                string _barcode1 = string.Empty;
                _barcode1 = GenerateNumber(_PKID1);
                balacc.UpdateLOADINGBARCODE("UpdateLOADINGBARCODE", Convert.ToInt32(_PKID1), _barcode1);

                CreateBitmape(dt.Rows[0]["buyerstyleno"].ToString(), dt.Rows[0]["ETNO"].ToString(), dt.Rows[0]["COLOR"].ToString(), _size.Trim(), _qty.ToString(), dt.Rows[0]["BARCODE"].ToString(), dt.Rows[0]["NUMBER"].ToString(), _barcode1);

            }

        }

        private void button17_Click(object sender, EventArgs e)
        {
            GVPACKEDSCANNING.DataSource = null;
            PNLPKBARCODE.Visible = false;
            lblsizename.Text = "";
        }
        string NUMBER = "";

        void pqr(object o, PrintPageEventArgs e)
        {
            string url = string.Empty;
            url = "D://BARCODE/" + NUMBER + ".jpeg";

            System.Drawing.Image i = System.Drawing.Image.FromFile(url);
            Point p = new Point(100, 100);
            e.Graphics.DrawImage(i, p);
        }
        private string RandomString(int size, bool lowerCase)
        {
            StringBuilder builder = new StringBuilder();
            Random random = new Random();
            char ch;
            for (int i = 0; i < size; i++)
            {
                ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                builder.Append(ch);
            }
            if (lowerCase)
                return builder.ToString().ToLower();
            return builder.ToString();
        }
        private int RandomNumber(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }
        public string GetPassword()
        {

            string _poid = Convert.ToString(lblpoid.Text.Trim()) + Convert.ToString(txtpo_marker.Text.Trim());
            Int32 _poid1 = 0;
            _poid1 = Convert.ToInt32(_poid);
            StringBuilder builder = new StringBuilder();
            builder.Append(RandomString(3, true));
            builder.Append(RandomNumber(0009, _poid1));
            builder.Append(RandomString(2, false));
            return builder.ToString();
        }
        public string GenerateNumber(Int32 _PKID1)
        {
            string _poid = Convert.ToString(lblpoid.Text.Trim()) + Convert.ToString(_PKID1) + Convert.ToString(lblmarkerid.Text.Trim());
            _poid = _poid.Substring(0, 13);
            return _poid;
        }

        public void CreateBitmape(string _buyerstylename, string _ETNO, string _color, string _size, string _qty, string _barcode, string _CARTONNO, string _newbarcode)
        {

            //CreateBitmape(getdetails[0].etfno, getdetails[0].lpono, getdetails[0].color, getdetails[0].codex, getdetails[0].rollno, composition, getdetails[0].receivedqty, getdetails[0].uniteqty);
            _barcode = _newbarcode;
            string Code = _barcode;
            // Multiply the lenght of the code by 40 (just to have enough width)
            int w = Code.Length * 1000;

            // Create a bitmap object of the width that we calculated and height of 100
            Bitmap oBitmap = new Bitmap(w, 1000);

            // then create a Graphic object for the bitmap we just created.
            Graphics oGraphics = Graphics.FromImage(oBitmap);

            // Now create a Font object for the Barcode Font
            // (in this case the IDAutomationHC39M) of 18 point size
            Font oFont = new Font("IDAutomationHC39M", 12);

            Font oFont2 = new Font("Arial", 6);


            // Let's create the Point and Brushes for the barcode
            PointF oPoint = new PointF(1f, 90f);
            PointF oPoint1 = new PointF(1f, 1f);
            SolidBrush oBrushWrite = new SolidBrush(Color.Black);
            SolidBrush oBrush = new SolidBrush(Color.White);
            PrintDocument pd = new PrintDocument();


            // Now lets create the actual barcode image
            // with a rectangle filled with white color
            oGraphics.FillRectangle(oBrush, 0, 0, w, 1000);

            //string str = string.Empty;

            //str = Code.Substring(Code.Length - 5);

            // We have to put prefix and sufix of an asterisk (*),
            // in order to be a valid barcode

            oGraphics.DrawString("*" + Code + "*", oFont, oBrushWrite, oPoint);
            //if (pricecode != "")
            //{
            oGraphics.DrawString("\nSTYLENAME:        " + _buyerstylename + "\n_ETNO:        " + _ETNO + " \nCOLOR                   " + _color + " \nSIZE                   " + _size + "     \nPCS:               " + _qty + " \nCRTNO:               " + _CARTONNO + "", oFont2, oBrushWrite, oPoint1);
            //}
            //else { oGraphics.DrawString("\nNEW ETFNO:        " + newetfno + " \nWIDTH                   " + width + "     \nWEIGHT:               " + weight + "       \nCOMPOSITION:    " + composition + "              \nCODE:                     " + "NULL" + " \nLOCATION :           " + location + " ", oFont2, oBrushWrite, oPoint1); }
            //Response.ContentType = "image/jpeg";
            //oBitmap.Save(Response.OutputStream, ImageFormat.Jpeg);
            NUMBER = Code;
            oBitmap.Save("D://BARCODE/" + _barcode + ".jpeg");
            //lblbarcodemsg.Text = "BARCODE NO : " + str;

            //System.Drawing.Image i = System.Drawing.Image.FromFile("D:\\BARCODE\\" + str + ".jpeg");


            //pd.PrinterSettings.PrinterName = String.Format("{0}", @"\\SOHEL-PC ON\ZD");
            //pd.PrinterSettings.PrinterName = printerName;

            //pd.PrinterSettings.PrinterName = "\\SOHEL-PC\\ZD ON SOHEL-PC";
            //pd.PrinterSettings.PrinterName = @"\\SOHEL-PC\\ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = @"\\alex-PC\ZD";
            //pd.PrinterSettings.PrinterName = @"\\alex-PC\ZDesigner TLP 2844";

            //Type t = Type.GetTypeFromProgID("WScript.Network");
            //t.InvokeMember("SetDefaultPrinter", System.Reflection.BindingFlags.InvokeMethod, null, o, new object[] { name });
            string _computername = string.Empty;
            _computername = TXTCOMPUTERNAME.Text.Trim();
            //pd.PrinterSettings.PrinterName = @"\\" + _computername + "\\" + GetDefaultPrinter() + "";
            pd.PrinterSettings.PrinterName = _computername.Trim();
            //pd.PrinterSettings.PrinterName = @"\\SOHEL-PC\ZD";

            pd.PrintPage += new PrintPageEventHandler(pqr);

            //@"\\printserver\printer1"

            //pd.PrinterSettings.PrinterName = String.Format("{0}", @"\\SOHEL-PC ON\ZD");

            //pd.PrinterSettings.PrinterName = @"\\praveen\ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = @"\\showroom\" + GetDefaultPrinter() + "";

            _computername = TXTCOMPUTERNAME.Text.Trim();
            //pd.PrinterSettings.PrinterName = @"\\" + _computername + "\\" + GetDefaultPrinter() + "";
            pd.PrinterSettings.PrinterName = _computername.Trim();
            //pd.PrinterSettings.PrinterName = @"\\SOHEL-PC\ZD";
            //pd.PrinterSettings.PrinterName = @"\\SOHEL-PC\\ZDesigner TLP 2844";
            //pd.PrinterSettings.PrinterName = @"\\alex-PC\\ZD";
            //pd.PrinterSettings.PrinterName = @"\\alex-PC\ZDesigner TLP 2844";

            for (Int32 j = 0; j < Convert.ToInt32(txtbarcodeprintno.Text.Trim()); j++)
            {
                Print(pd.PrinterSettings.PrinterName, _buyerstylename, _ETNO, _color, _size, _qty, _barcode, _CARTONNO);
            }

        }
        [StructLayout(LayoutKind.Sequential)]

        public struct DOCINFO
        {

            [
            MarshalAs(UnmanagedType.LPWStr)]

            public string pDocName;

            [
            MarshalAs(UnmanagedType.LPWStr)]

            public string pOutputFile;

            [
            MarshalAs(UnmanagedType.LPWStr)]

            public string pDataType;

        }

        public
        class PrintDirect
        {

            [
            DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = false,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long OpenPrinter(string pPrinterName, ref IntPtr phPrinter, int pDefault);

            [
            DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = false,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long StartDocPrinter(IntPtr hPrinter, int Level, ref DOCINFO pDocInfo);



            [
            DllImport(

            "winspool.drv"
            , CharSet = CharSet.Unicode, ExactSpelling = true,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long StartPagePrinter(IntPtr hPrinter);

            [
            DllImport("winspool.drv", CharSet = CharSet.Ansi, ExactSpelling = true,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long WritePrinter(IntPtr hPrinter, string data, int buf, ref int pcWritten);

            [
            DllImport("winspool.drv", CharSet = CharSet.Unicode, ExactSpelling = true,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long EndPagePrinter(IntPtr hPrinter);

            [
            DllImport("winspool.drv"

            , CharSet =
            CharSet.Unicode, ExactSpelling = true,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long EndDocPrinter(IntPtr hPrinter);

            [
            DllImport(

            "winspool.drv"
            , CharSet = CharSet.Unicode, ExactSpelling = true,

            CallingConvention =
            CallingConvention.StdCall)]

            public static extern long ClosePrinter(IntPtr hPrinter);

        }
        public void Print(string printerName, string _buyerstylename, string _ETNO, string _color, string _size, string _qty, string _barcode, string _CRTNO)
        {

            System.
           IntPtr lhPrinter = new System.IntPtr();

            DOCINFO di = new DOCINFO();

            int pcWritten = 0;

            string st1;

            di.pDocName = _barcode;

            di.pDataType =
            "RAW";

            //If lhPrinter is 0 then an error has occured
            //if (Convert.ToInt32(lhPrinter) == 0) { jsCall("printer error detected!.."); }
            try
            {

                PrintDirect.OpenPrinter(printerName, ref lhPrinter, 0);

                PrintDirect.StartDocPrinter(lhPrinter, 1, ref di);

                PrintDirect.StartPagePrinter(lhPrinter);

                //"^XA^CFD^FS\n^PON^FS\n^FWN^FS\n^LH020,30^FS\n^FO0,5^A0,N,50,50^FDSTART TEST^FS\n^FO0,50^A0,N,30,30^FD\nTOFUS MAXIMUS^FS\n^PQ1\n^XZ";

                /*

                * //ZPL2

                st1 = "^XA";

                st1 += "^LH50,50";

                st1 += "^FO0,0^AF^FD"+texteHaut+"^FS";

                st1 += "^FO50,50,^BC,50";

                st1 += "^FD"+code+"^FS";

                //st1 += "";

                st1 += "^XZ";

                */

                //EPL2

                st1 =
                 "Q406,024\n";

                st1 +=
                "q831\n";

                st1 +=
                "\rN\n";

                st1 +=
                "\rN\n";


                st1 +=
                "A85,5,0,4,1,1,N,\"" + "STYLENAME:" + _buyerstylename + "" + "\"\n";

                st1 +=
                "A85,37,0,4,1,1,N,\"" + "ET NO:" + _ETNO + "" + "\"\n";

                st1 +=
                "A85,67,0,4,1,1,N,\"" + "COLOR :" + _color + "\"\n";

                st1 +=
                "A85,97,0,4,1,1,N,\"" + "SIZE:" + _size + "\"\n";

                st1 +=
                 "A85,127,0,4,1,1,N,\"" + "QTY:" + _qty + "\"\n";

                st1 +=
                "A85,157,0,4,1,1,N,\"" + "CRTNO:" + _CRTNO + "\"\n";

                st1 +=
                "B85,187,0,1,4,12,160,B,\"" + _barcode + "\"\n";

                st1 +=
                "P1\n";

                PrintDirect.WritePrinter(lhPrinter, st1, st1.Length, ref pcWritten);

            }

            catch (Exception ex)
            {

                throw new ApplicationException(ex.Message);

            }

            PrintDirect.EndPagePrinter(lhPrinter);

            PrintDirect.EndDocPrinter(lhPrinter);

            PrintDirect.ClosePrinter(lhPrinter);

        }
        public string GetDefaultPrinter()
        {
            PrinterSettings settings = new PrinterSettings();


            foreach (string printer in PrinterSettings.InstalledPrinters)
            {

                settings.PrinterName = printer;
                if (settings.IsDefaultPrinter)
                {
                    return printer;
                }

            }
            return string.Empty;
        }

        private void button18_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt = new DataTable();

            if (gvlivepklist.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvlivepklist.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvlivepklist.SelectedRows[k].Index;

                    Int32 _PKID = 0;
                    _PKID = Convert.ToInt32(gvlivepklist["ID", selectedIndex].Value.ToString());
                    //deletepackingitemlistnumberbypkid    
                    bal.deletepackingitemlistnumberbypkid("deletepackingitemlistnumberbypkid", _PKID);

                }
                livepacking(); GETSUMMARYPOPACKED();
                MessageBox.Show("SELECT ROW DELETED SUCCESSFULLY");
            }



            GETSUMMARYPOPACKED();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (GVLIVEPACKEDQTY.SelectedRows.Count > 0)
            {
                for (int k = 0; k < GVLIVEPACKEDQTY.SelectedRows.Count; k++)
                {
                    int selectedIndex = GVLIVEPACKEDQTY.SelectedRows[k].Index;

                    Int32 _PKID = 0;
                    _PKID = Convert.ToInt32(GVLIVEPACKEDQTY["PKID", selectedIndex].Value.ToString());

                    Int32 _number = 0;
                    _number = Convert.ToInt32(GVLIVEPACKEDQTY["number", selectedIndex].Value.ToString());
                    lblmd.Text = Convert.ToString(GVLIVEPACKEDQTY["mdanumber", selectedIndex].Value.ToString());

                    if (chkbarcode.Checked == true)
                    {
                        GENERATEPRINTBARCODE(Convert.ToInt32(_number), _PKID);
                    }
                }
            }
        }

        private void TXTCOMPUTERNAME_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BTNDELTEGOODS_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            if (GVGOODSPACKED.SelectedRows.Count > 0)
            {
                for (int k = 0; k < GVGOODSPACKED.SelectedRows.Count; k++)
                {
                    int selectedIndex = GVGOODSPACKED.SelectedRows[k].Index;
                    Int32 _PKID = 0;
                    _PKID = Convert.ToInt32(GVGOODSPACKED["PKID", selectedIndex].Value.ToString());
                    balacc = new bal_add_accountinvoice();

                    balacc.DELETEGOODSBYPKID("DELETEGOODSBYPKID", _PKID);


                }

                balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.GETPACKINGLISTCORRECT("GETPACKINGLISTCORRECT", Convert.ToInt32(lblpoid.Text));
                if (dt.Rows.Count > 0)
                {
                    GVGOODSPACKED.DataSource = dt;
                    Common.gridcolor2(GVGOODSPACKED);

                }
            }
            else
            {
                MessageBox.Show("please select row'");
            }
        }

        private void btnshowdetails_Click(object sender, EventArgs e)
        {

            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.GETPACKINGLISTCORRECT("GETPACKINGLISTCORRECT", Convert.ToInt32(lblpoid.Text));
            if (dt.Rows.Count > 0)
            {
                GVGOODSPACKED.DataSource = dt;
                Common.gridcolor2(GVGOODSPACKED);

            }
        }

        private void BTNUPDATEPACKINGGOODS_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            if (GVGOODSPACKED.SelectedRows.Count > 0)
            {
                for (int k = 0; k < GVGOODSPACKED.SelectedRows.Count; k++)
                {
                    int selectedIndex = GVGOODSPACKED.SelectedRows[k].Index;

                    Int32 _PKID = 0;
                    _PKID = Convert.ToInt32(GVGOODSPACKED["PKID", selectedIndex].Value.ToString());

                    Int32 _QTY = 0;
                    _QTY = Convert.ToInt32(GVGOODSPACKED["QTY", selectedIndex].Value.ToString());

                    Int32 _NUMBER = 0;
                    _NUMBER = Convert.ToInt32(GVGOODSPACKED["NUMBER", selectedIndex].Value.ToString());

                    balacc = new bal_add_accountinvoice();
                    balacc.UPDATEPACKEDGOODSBYPKID("UPDATEPACKEDGOODSBYPKID", _PKID, _NUMBER, _QTY);


                }

                balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.GETPACKINGLISTCORRECT("GETPACKINGLISTCORRECT", Convert.ToInt32(lblpoid.Text));
                if (dt.Rows.Count > 0)
                {
                    GVGOODSPACKED.DataSource = dt;
                    Common.gridcolor2(GVGOODSPACKED);

                }
            }
            else
            {
                MessageBox.Show("please select row'");
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.packingitemlistnumbersummary PKKID = new garment_erp2.App_Code.packingitemlistnumbersummary()
            {
                datetime = DateTime.Now,
                isactive = true,
                regid = Common.UserID,

            };
            context.packingitemlistnumbersummaries.InsertOnSubmit(PKKID);
            context.SubmitChanges();
            if (PKKID.PKKID > 0)
            {


                BAL_booking bal = new BAL_booking();

                bal.Final_Cartonpacklist_PARTCLOSING("updatepostatus_PARTCLOSING", Convert.ToInt32(LBL_HITID.Text.Trim()));

                bind_gvpowisebrifqty();


                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.finalpackinglist1("readymodeprint_create", Convert.ToInt32(lblpoid.Text));
                DataTable dtpackedqty = new DataTable();
                dtpackedqty = balacc.updatepackedqtybyreadytoshipmode("updatepackedqtybyreadytoshipmode", (txtpo_marker.Text.Trim()));

                for (int k = 0; k < dtpackedqty.Rows.Count; k++)
                {
                    Int32 _qty = 0;
                    _qty = Convert.ToInt32(dtpackedqty.Rows[k]["packedqty"].ToString());

                    Int32 _partycuttingid = 0;
                    _partycuttingid = Convert.ToInt32(dtpackedqty.Rows[k]["PARTYCUTTINGID"].ToString());

                    balacc.updatepackedqtybypartycuttingid("updatepackedqtybypartycuttingid", Convert.ToInt32(_partycuttingid), Convert.ToInt32(_qty));

                }

                BAL_MASTERCHART balm = new BAL_MASTERCHART();
                DataTable dtget = new DataTable();
                dtget = balm.getpkidbyinvoicefalse("getpkidbyinvoicefalse", Convert.ToInt32(lblpoid.Text));
                for (int j = 0; j < dtget.Rows.Count; j++)
                {
                    balm.updatepkkidbypkid("updatepkkidbypkid", PKKID.PKKID, Convert.ToInt32(dtget.Rows[j][0].ToString()));
                }

                string _cHECKsHIPMODE = dt.Rows[0]["shipmode"].ToString();
                Int32 _cHECKPOID = Convert.ToInt32(dt.Rows[0]["poid"].ToString());
                DataTable dtcheckpoint = new DataTable();
                dtcheckpoint = balm.Checkpointbypackinglistnewformate("Checkpointbypackinglistnewformate", _cHECKPOID, _cHECKsHIPMODE);
                if (dtcheckpoint.Rows.Count <= 0)
                {

                    for (int k = 0; k < dt.Rows.Count; k++)
                    {
                        App_Code.packingitemlistnumbernew pn = new garment_erp2.App_Code.packingitemlistnumbernew()
                        {
                            from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                            inseam = dt.Rows[k]["inseam"].ToString(),
                            isactive = true,
                            mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                            poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                            pono = dt.Rows[k]["pono"].ToString(),
                            regid = Common.UserID,
                            shipqty = dt.Rows[k]["shipqty"].ToString(),
                            size = dt.Rows[k]["waist"].ToString(),
                            to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                            PKKID = PKKID.PKKID,
                            shipmode = dt.Rows[k]["shipmode"].ToString(),
                            fcyid = Common.factoryid,
                            invoiceno = "0",
                        };
                        context.packingitemlistnumbernews.InsertOnSubmit(pn);
                        context.SubmitChanges();



                        App_Code.packingitemlistnumbernew pn2 = new garment_erp2.App_Code.packingitemlistnumbernew()
                        {
                            from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                            inseam = dt.Rows[k]["inseam"].ToString(),
                            isactive = true,
                            mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                            poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                            pono = dt.Rows[k]["pono"].ToString(),
                            regid = Common.UserID,
                            shipqty = dt.Rows[k]["NO OF CTN"].ToString(),
                            size = "TTL CTN",
                            to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                            PKKID = PKKID.PKKID,
                            shipmode = dt.Rows[k]["shipmode"].ToString(),
                            fcyid = Common.factoryid,
                            invoiceno = "0",
                        };
                        context.packingitemlistnumbernews.InsertOnSubmit(pn2);
                        context.SubmitChanges();

                        App_Code.packingitemlistnumbernew pn21 = new garment_erp2.App_Code.packingitemlistnumbernew()
                        {
                            from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                            inseam = dt.Rows[k]["inseam"].ToString(),
                            isactive = true,
                            mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                            poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                            pono = dt.Rows[k]["pono"].ToString(),
                            regid = Common.UserID,
                            shipqty = dt.Rows[k]["PCS/CRTN"].ToString(),
                            size = "PCS/ CRTN",
                            to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                            PKKID = PKKID.PKKID,
                            shipmode = dt.Rows[k]["shipmode"].ToString(),
                            fcyid = Common.factoryid,
                            invoiceno = "0",
                        };
                        context.packingitemlistnumbernews.InsertOnSubmit(pn21);
                        context.SubmitChanges();


                        App_Code.packingitemlistnumbernew pn211 = new garment_erp2.App_Code.packingitemlistnumbernew()
                        {
                            from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                            inseam = dt.Rows[k]["inseam"].ToString(),
                            isactive = true,
                            mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                            poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                            pono = dt.Rows[k]["pono"].ToString(),
                            regid = Common.UserID,
                            shipqty = dt.Rows[k]["SHIPQTY"].ToString(),
                            size = "TTL PCS",
                            to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                            PKKID = PKKID.PKKID,
                            shipmode = dt.Rows[k]["shipmode"].ToString(),
                            fcyid = Common.factoryid,
                            invoiceno = "0",
                        };
                        context.packingitemlistnumbernews.InsertOnSubmit(pn211);
                        context.SubmitChanges();

                        App_Code.packingitemlistnumbernew pn1 = new garment_erp2.App_Code.packingitemlistnumbernew()
                        {
                            from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                            inseam = dt.Rows[k]["inseam"].ToString(),
                            isactive = true,
                            mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                            poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                            pono = dt.Rows[k]["pono"].ToString(),
                            regid = Common.UserID,
                            shipqty = dt.Rows[k]["gw"].ToString(),
                            size = "GW",
                            to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                            PKKID = PKKID.PKKID,
                            shipmode = dt.Rows[k]["shipmode"].ToString(),
                            fcyid = Common.factoryid,
                            invoiceno = "0",
                        };
                        context.packingitemlistnumbernews.InsertOnSubmit(pn1);
                        context.SubmitChanges();


                        App_Code.packingitemlistnumbernew pn11 = new garment_erp2.App_Code.packingitemlistnumbernew()
                        {
                            from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                            inseam = dt.Rows[k]["inseam"].ToString(),
                            isactive = true,
                            mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                            poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                            pono = dt.Rows[k]["pono"].ToString(),
                            regid = Common.UserID,
                            shipqty = dt.Rows[k]["SHADNUMBER"].ToString(),
                            size = "SHADNUMBER",
                            to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                            PKKID = PKKID.PKKID,
                            shipmode = dt.Rows[k]["shipmode"].ToString(),
                            fcyid = Common.factoryid,
                            invoiceno = "0",
                        };
                        context.packingitemlistnumbernews.InsertOnSubmit(pn11);
                        context.SubmitChanges();


                    }
                }
            }
            GetTotalPackQty();
            MessageBox.Show("DATA UPDATE SUCCESSFULLY IN PARTY CLOSING MODE");
        }

        private void button21_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.packingitemlistnumbersummary PKKID = new garment_erp2.App_Code.packingitemlistnumbersummary()
            {
                datetime = DateTime.Now,
                isactive = true,
                regid = Common.UserID,

            };
            context.packingitemlistnumbersummaries.InsertOnSubmit(PKKID);
            context.SubmitChanges();
            if (PKKID.PKKID > 0)
            {


                BAL_booking bal = new BAL_booking();

                bal.Final_Cartonpacklist_FINALCLOSING("updatepostatus_FINALCLOSING", Convert.ToInt32(LBL_HITID.Text.Trim()));

                bind_gvpowisebrifqty();


                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.finalpackinglist1("readymodeprint_create", Convert.ToInt32(lblpoid.Text));
                DataTable dtpackedqty = new DataTable();
                dtpackedqty = balacc.updatepackedqtybyreadytoshipmode("updatepackedqtybyreadytoshipmode", (txtpo_marker.Text.Trim()));

                for (int k = 0; k < dtpackedqty.Rows.Count; k++)
                {
                    Int32 _qty = 0;
                    _qty = Convert.ToInt32(dtpackedqty.Rows[k]["packedqty"].ToString());

                    Int32 _partycuttingid = 0;
                    _partycuttingid = Convert.ToInt32(dtpackedqty.Rows[k]["PARTYCUTTINGID"].ToString());

                    balacc.updatepackedqtybypartycuttingid("updatepackedqtybypartycuttingid", Convert.ToInt32(_partycuttingid), Convert.ToInt32(_qty));

                }

                BAL_MASTERCHART balm = new BAL_MASTERCHART();
                DataTable dtget = new DataTable();
                dtget = balm.getpkidbyinvoicefalse("getpkidbyinvoicefalse", Convert.ToInt32(lblpoid.Text));
                for (int j = 0; j < dtget.Rows.Count; j++)
                {
                    balm.updatepkkidbypkid("updatepkkidbypkid", PKKID.PKKID, Convert.ToInt32(dtget.Rows[j][0].ToString()));
                }
                string _cHECKsHIPMODE = dt.Rows[0]["shipmode"].ToString();
                Int32 _cHECKPOID = Convert.ToInt32(dt.Rows[0]["poid"].ToString());
                DataTable dtcheckpoint = new DataTable();
                dtcheckpoint = balm.Checkpointbypackinglistnewformate("Checkpointbypackinglistnewformate", _cHECKPOID, _cHECKsHIPMODE);
                if (dtcheckpoint.Rows.Count <= 0)
                {



                    for (int k = 0; k < dt.Rows.Count; k++)
                    {
                        App_Code.packingitemlistnumbernew pn = new garment_erp2.App_Code.packingitemlistnumbernew()
                        {
                            from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                            inseam = dt.Rows[k]["inseam"].ToString(),
                            isactive = true,
                            mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                            poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                            pono = dt.Rows[k]["pono"].ToString(),
                            regid = Common.UserID,
                            shipqty = dt.Rows[k]["shipqty"].ToString(),
                            size = dt.Rows[k]["waist"].ToString(),
                            to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                            PKKID = PKKID.PKKID,
                            shipmode = dt.Rows[k]["shipmode"].ToString(),
                            fcyid = Common.factoryid,
                            invoiceno = "0",

                        };
                        context.packingitemlistnumbernews.InsertOnSubmit(pn);
                        context.SubmitChanges();



                        App_Code.packingitemlistnumbernew pn2 = new garment_erp2.App_Code.packingitemlistnumbernew()
                        {
                            from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                            inseam = dt.Rows[k]["inseam"].ToString(),
                            isactive = true,
                            mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                            poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                            pono = dt.Rows[k]["pono"].ToString(),
                            regid = Common.UserID,
                            shipqty = dt.Rows[k]["NO OF CTN"].ToString(),
                            size = "TTL CTN",
                            to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                            PKKID = PKKID.PKKID,
                            shipmode = dt.Rows[k]["shipmode"].ToString(),
                            fcyid = Common.factoryid,
                            invoiceno = "0",

                        };
                        context.packingitemlistnumbernews.InsertOnSubmit(pn2);
                        context.SubmitChanges();

                        App_Code.packingitemlistnumbernew pn21 = new garment_erp2.App_Code.packingitemlistnumbernew()
                        {
                            from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                            inseam = dt.Rows[k]["inseam"].ToString(),
                            isactive = true,
                            mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                            poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                            pono = dt.Rows[k]["pono"].ToString(),
                            regid = Common.UserID,
                            shipqty = dt.Rows[k]["PCS/CRTN"].ToString(),
                            size = "PCS/ CRTN",
                            to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                            PKKID = PKKID.PKKID,
                            fcyid = Common.factoryid,
                            invoiceno = "0",
                            shipmode = dt.Rows[k]["shipmode"].ToString(),
                        };
                        context.packingitemlistnumbernews.InsertOnSubmit(pn21);
                        context.SubmitChanges();


                        App_Code.packingitemlistnumbernew pn211 = new garment_erp2.App_Code.packingitemlistnumbernew()
                        {
                            from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                            inseam = dt.Rows[k]["inseam"].ToString(),
                            isactive = true,
                            mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                            poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                            pono = dt.Rows[k]["pono"].ToString(),
                            regid = Common.UserID,
                            shipqty = dt.Rows[k]["SHIPQTY"].ToString(),
                            size = "TTL PCS",
                            to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                            PKKID = PKKID.PKKID,
                            shipmode = dt.Rows[k]["shipmode"].ToString(),
                            fcyid = Common.factoryid,
                            invoiceno = "0",

                        };
                        context.packingitemlistnumbernews.InsertOnSubmit(pn211);
                        context.SubmitChanges();

                        App_Code.packingitemlistnumbernew pn1 = new garment_erp2.App_Code.packingitemlistnumbernew()
                        {
                            from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                            inseam = dt.Rows[k]["inseam"].ToString(),
                            isactive = true,
                            mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                            poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                            pono = dt.Rows[k]["pono"].ToString(),
                            regid = Common.UserID,
                            shipqty = dt.Rows[k]["gw"].ToString(),
                            size = "GW",
                            to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                            PKKID = PKKID.PKKID,
                            fcyid = Common.factoryid,
                            invoiceno = "0",
                            shipmode = dt.Rows[k]["shipmode"].ToString(),


                        };
                        context.packingitemlistnumbernews.InsertOnSubmit(pn1);
                        context.SubmitChanges();


                        App_Code.packingitemlistnumbernew pn11 = new garment_erp2.App_Code.packingitemlistnumbernew()
                        {
                            from1 = Convert.ToInt32(dt.Rows[k]["from"].ToString()),
                            inseam = dt.Rows[k]["inseam"].ToString(),
                            isactive = true,
                            mergekey = Convert.ToInt32(dt.Rows[k]["mergekey"].ToString()),
                            poid = Convert.ToInt32(dt.Rows[k]["poid"].ToString()),
                            pono = dt.Rows[k]["pono"].ToString(),
                            regid = Common.UserID,
                            shipqty = dt.Rows[k]["SHADNUMBER"].ToString(),
                            size = "SHADNUMBER",
                            to1 = Convert.ToInt32(dt.Rows[k]["TO"].ToString()),
                            PKKID = PKKID.PKKID,
                            shipmode = dt.Rows[k]["shipmode"].ToString(),
                            fcyid = Common.factoryid,
                            invoiceno = "0",

                        };
                        context.packingitemlistnumbernews.InsertOnSubmit(pn11);
                        context.SubmitChanges();

                    }
                }
            }
            MAINTAINCTNBYPOID(Convert.ToInt32(lblpoid.Text));
            GetTotalPackQty();
            MessageBox.Show("DATA UPDATE SUCCESSFULLY IN FINAL CLOSED MODE");
        }

        private void MAINTAINCTNBYPOID(Int32 POID)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.maintainctnbypoid("maintainctnbypoid", POID);
            if (dt.Rows.Count > 0)
            {
                for (Int32 i = 0; i < dt.Rows.Count; i++)
                {

                    DataTable dt1 = new DataTable();
                    dt1 = balacc.pckdgetdetailsbyid("pckdgetdetailsbyid", POID, Convert.ToInt32(dt.Rows[i]["TO1"].ToString()));

                    for (Int32 i1 = 0; i1 < dt1.Rows.Count; i1++)
                    {
                        if (i1 >= 1)
                        {
                            balacc.updatemaintainctnbypoid("updatemaintainctnbypoid", Convert.ToInt32(dt1.Rows[i1]["pkid"].ToString()));
                        }
                    }
                }
            }


        }

        private void button22_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            DataTable dt = new DataTable();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            if (gvshipmodeupdate.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvshipmodeupdate.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvshipmodeupdate.SelectedRows[k].Index;

                    Int32 _PKID = 0;
                    _PKID = Convert.ToInt32(gvshipmodeupdate["PKID", selectedIndex].Value.ToString());


                    balacc.updateshipmode_pkdept("updateshipmode_pkdept", _PKID, CMBSHIPMODE.Text.ToUpper());

                }

            }
            MessageBox.Show("UPDATED SHIP MODE");
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox7.Checked == true)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = null;
                dt = balacc.checkinvoiceexistorno("getpackeddetailsbyid", Convert.ToInt32(lblpoid.Text),"");
                gvshipmodeupdate.DataSource = dt;
                Common.gridcolor2(gvshipmodeupdate);
            }
            else
            {
                gvshipmodeupdate.DataSource = null;
            }
        }

        private void txttagg_allocation_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gettaggingallocation();
            }
        }

        private void gettaggingallocation()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvtaggingallocationsection.DataSource = dt;
            dt = balacc.checklist_pomislist("gettaggallocationdetailsbypono", txttagg_allocation.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvtaggingallocationsection.DataSource = dt;
                Common.gridcolor2(gvtaggingallocationsection);
            }
        }

        private void btntagallocation_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            foreach (DataGridViewRow dr in gvtaggingallocationsection.SelectedRows)
            {
                Int32 _poid = 0;
                _poid = Convert.ToInt32(dr.Cells["poid"].Value.ToString());

                Int32 _Hitid = 0;
                _Hitid = Convert.ToInt32(dr.Cells["hitid"].Value.ToString());


                DataTable dt = new DataTable();
                dt = balacc.checklist_pomislist11("checkpoidexitsornotintag", _poid);

                if (dt.Rows.Count == 0)
                {
                    App_Code.productionpressinglist pr = new garment_erp2.App_Code.productionpressinglist()
                    {
                        datetime = DateTime.Now,
                        poid = _poid,
                        username = Common.Username1,

                    };
                    context.productionpressinglists.InsertOnSubmit(pr);
                    context.SubmitChanges();
                    balacc.checklist_pomislist11("updatebreakdownsheetpressingpcs", _Hitid);

                }
            }
            MessageBox.Show("Data Updated Successfully");
            gvtaggingallocationsection.DataSource = null;

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void tabPage13_Click(object sender, EventArgs e)
        {

        }

        private void tabPage18_Click(object sender, EventArgs e)
        {

        }

        private void gvpocontrolchart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //btndelete

            if (e.RowIndex >= 0)
            {
                BAL_booking bal = new BAL_booking();
                bal.DeactivePocontrolChartbyid("DeactivePocontrolChartbyid", Convert.ToInt32(gvpocontrolchart["ID", e.RowIndex].Value.ToString()));
            }
        }

        private void txtshadno_TextChanged(object sender, EventArgs e)
        {

        }

        private void PNLPKBARCODE_Paint(object sender, PaintEventArgs e)
        {

        }
        private void InsertPinNumber(string _Password)
        {
            BAL_booking bal = new BAL_booking();
            string PinCode = string.Empty;
            PinCode = _Password.ToUpper();
            bal.UpdatePincodebypkid("UpdatePincodebypkid", Convert.ToInt32(LBLPKID.Text.Trim()), _Password);
        }

        private static string MakePassword(int pl)
        {
            string possibles = "ABCDEFGHJKLMNOPQRSTUVWX%YZ0123456789";
            char[] passwords = new char[pl];
            Random rd = new Random();

            for (int i = 0; i < pl; i++)
            {
                passwords[i] = possibles[rd.Next(0, possibles.Length)];
            }
            return new string(passwords);
        }

        private void btnGeneratePINNUMBER_Click(object sender, EventArgs e)
        {

            string _password = string.Empty;
            _password = MakePassword(4);
            try
            {
                SmtpClient client = new SmtpClient("mailv.emirates.net.ae");


                client.Port = 25;
                client.EnableSsl = false;
                client.Timeout = 100000;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.Credentials = new System.Net.NetworkCredential(
                  "erp@fashionsforever.ae", "sohel007");
                MailMessage msg = new MailMessage();

                //_fromemailid
                msg.To.Add("julie@fashionsforever.ae");
                msg.Bcc.Add("mktg@eurotrs.ae,erp@fashionsforever.ae,jai@eurotrs.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");



                msg.Subject = "WRONG SIZE SCANNING  PIN NUMBER - PONO :: " + txtpo_marker.Text.Trim() + " / COLOR ::" + lblcolorname.Text.Trim() + " CORRECT SIZE " + lblCorrectSize.Text.Trim() + " WRONG SIZE SCANNED " + lblWrongSize.Text.Trim() + " PLEASE CORRECT - CRTON " + txtsearchcrtn.Text.Trim() + "  AND DO NEED FULL";
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                msg.Body = "USING THIS    PIN NUMBER [ " + _password.ToString() + "]    UNLOCK AND REMOVED WRONG SIZE BARCODE SCANNING....";

                client.Send(msg);
                InsertPinNumber(_password);
                MessageBox.Show("Successfully Sent Message.");
                pnlRemoveBarcode.Visible = true;
                PNLWRONGSIZE.Visible = false;
                txtenterpinnumber.Focus();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void txtRemoveBarocde_TextChanged(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            BAL_booking bal1 = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            dt2 = null;
            Int32 _cnt = 0;

            if (txtRemoveBarocde.Text.Trim() != "")
            {
                dt = balacc.GETBARCODEDETAILS_PO_PACKEDQTY("GETBARCODEDETAILS_PO_PACKEDQTY", txtpo_marker.Text.Trim(), lblcolorname.Text.Trim(), txtRemoveBarocde.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    if (txtenterpinnumber.Text.Trim() != "")
                    {
                        DataTable dtcheck = new DataTable();
                        dtcheck = bal1.CheckPincodewithsize("CheckPincodewithsize", LBLREMOVE.Text.Trim(), txtenterpinnumber.Text.Trim());
                        if (dtcheck.Rows.Count > 0)
                        {
                            if (LBLREMOVE.Text.Trim().ToUpper() == Convert.ToString(dt.Rows[0]["size"].ToString().Trim()))
                            {
                                if (dt.Rows.Count > 0)
                                {

                                    Insert_EachPcsScanning(Convert.ToInt32(LBLPKID.Text.Trim()), "REMOVED", LBLREMOVE.Text.Trim(), 1, Common.UserID);
                                    pnlRemoveBarcode.Visible = false;
                                    PNLPKBARCODE.Enabled = true;
                                    txtpkbarcode.Text = "";
                                    txtpkbarcode.Focus();

                                }
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("WITH OUT PIN CODE NOT ALLOWED TO REMOVE BARCODE ");
                        txtenterpinnumber.Focus();
                        txtRemoveBarocde.Text = "";

                    }
                }
            }

        }

        private void txtpkbarcode1_TextChanged(object sender, EventArgs e)
        {
            if (chkmatlen.Checked == false)
            {
                getbarcodedata_TopRight(txtpkbarcode1.Text.Trim());
            }
            else
            {
                getbarcodedata_TopRight_Upperbarcode(txtpkbarcode1.Text.Trim());
            }
        }


    }
}
