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

        public NEWGENERATEPACKINGLIST()
        {
            InitializeComponent();

            gvratio.ColumnCount = 3;
            gvratio.Columns[0].HeaderText = "SIZE";
            gvratio.Columns[1].HeaderText = "RATIO";
            gvratio.Columns[2].HeaderText = "QTY REQ.";

        }
        private void okButton_Click(object sender, EventArgs e)
        {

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
                            dtwaistqtymixctn = bal.getwaisthitwiseanddeleverywise_waist_mixcrtn("getwaisthitwiseanddeleverywise_waist_mixcrtn", Convert.ToInt32(lblasoshitid.Text), dtallwaist.Rows[w]["waist"].ToString());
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
                                        pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(dtwaistqtymixctn.Rows[w1]["totalbalfinalqty"].ToString());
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

                        for (int w = 0; w < dtallinseam.Rows.Count; w++)
                        {
                            _startincartno1 = _endingcartno1 + 1;
                            _endingcartno1 = _endingcartno1 + 1;
                            Int32 _start = _startincartno1;
                            Int32 _end = 0;
                            Int32 _unitinbox = 0;


                            DataTable dtinseamqtymixctn = new DataTable();
                            dtinseamqtymixctn = bal.getwaisthitwiseanddeleverywise_waist_mixcrtn("getwaisthitwiseanddeleverywise_inseam_mixcrtn", Convert.ToInt32(lblasoshitid.Text), lblcolorname.Text.Trim());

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
                                        pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(dtinseamqtymixctn.Rows[w1]["totalbalfinalqty"].ToString());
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

                        Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
                        //_balqty = Convert.ToInt32(dtmain.Rows[i][1].ToString());
                        _cutqty = Convert.ToInt32(dtmain.Rows[i]["TOTALBALANCEQTY"].ToString());
                        _calqty = Convert.ToInt32(dtmain.Rows[i]["TOTALBALANCEQTY"].ToString()) / Convert.ToInt32(TXTUNITBOX.Text);
                        if (Convert.ToInt32(dtmain.Rows[i]["TOTALBALANCEQTY"].ToString()) >= Convert.ToInt32(TXTUNITBOX.Text))
                        {



                            //30 CARTNO
                            //int j1 = 1;
                            _startincartno = _counter++;
                            getcartnolatest();

                            _endingcartno = _startincartno + _calqty;
                            _startincartno++;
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
                                pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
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
            MessageBox.Show("DATA ENTERED SUCCESSFULLY");
        }

        private void getcartnolatest()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            dt = bal.getcartno("getcartno", txtpo_marker.Text.Trim(), Convert.ToInt32(lblmarkerid.Text));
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

            dt_waist = bal.SUMMARYREPORT_getcutpcslayorder("GETCUTTPCSPO_WAIST", txtpo_marker.Text.Trim().ToUpper(), Convert.ToInt32(lblasoshitid.Text));

            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc311 = new DataColumn();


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
            dt.Columns.Add("CART DIMENTION");
            dt.Columns.Add("NW");
            dt.Columns.Add("GW");
            gvtopmainpackinglist.DataSource = dt;

            DataTable getvalueallocation_waist = new DataTable();
            DataTable getvalueallocation = new DataTable();
            //dtmain = bal.SUMMARYREPORT("getgoodspklist");
            dtmain = bal.updatepoplandetailscutqty("getgoodspklist", Convert.ToInt32(lblpoid.Text), Convert.ToInt32(lblasoshitid.Text));


            int _cnt = dtmain.Rows.Count;

            for (int i = 0; i < dtmain.Rows.Count; i++)
            {

                decimal _Tcrt = decimal.Zero;
                DataTable _totalcrt = new DataTable();
                _totalcrt = bal.SUMMARYREPORT_getrationtotal("getgoodspklist_qty_sum", dtmain.Rows[i]["CASE FROM - TO"].ToString(), Convert.ToInt32(lblpoid.Text), Convert.ToInt32(lblasoshitid.Text));
                getvalueallocation_waist = bal.SUMMARYREPORT_getrationtotal("getgoodspklist_qty_NEW_waist", dtmain.Rows[i]["CASE FROM - TO"].ToString(), Convert.ToInt32(lblpoid.Text), Convert.ToInt32(lblasoshitid.Text));
                getvalueallocation = bal.SUMMARYREPORT_getrationtotal("getgoodspklist_qty_NEW111", dtmain.Rows[i]["CASE FROM - TO"].ToString(), Convert.ToInt32(lblpoid.Text), Convert.ToInt32(lblasoshitid.Text));
                for (int i1 = 0; i1 < getvalueallocation.Rows.Count; i1++)
                {
                    DataRow dr = dt.NewRow();

                    //_Tcrt = Convert.ToDecimal((Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString())) / Convert.ToDecimal(getvalueallocation.Rows[i1]["unitperbox"].ToString()));
                    _Tcrt = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString());
                    _Tcrt = decimal.Round(_Tcrt);

                    decimal _nw = decimal.Zero;
                    decimal _gw = decimal.Zero;
                    //((tempshiftqty*0.5))+1*((tempshiftqty/unitperbox)) as [GW]

                    decimal _get = decimal.Zero;
                    //_get = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString()) / Convert.ToDecimal(_Tcrt);

                    _nw = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString()) * Convert.ToDecimal(0.5);
                    _gw = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString()) * Convert.ToDecimal(0.5);
                    _gw = _gw * 1;
                    _gw = _gw * _get;


                    //_Tcrt = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString());

                    //dr[gvtopmainpackinglist.Columns["PKITEMID"].Index] = getvalueallocation.Rows[i1]["PKITEMID"].ToString();
                    dr[gvtopmainpackinglist.Columns["FROM"].Index] = getvalueallocation.Rows[i1]["cartonfrom"].ToString();
                    dr[gvtopmainpackinglist.Columns["TO"].Index] = getvalueallocation.Rows[i1]["cartonto"].ToString();
                    dr[gvtopmainpackinglist.Columns["UNITS /BOX"].Index] = getvalueallocation.Rows[i1]["unitperbox"].ToString();
                    dr[gvtopmainpackinglist.Columns["INSEAM"].Index] = getvalueallocation.Rows[i1]["inseam"].ToString();
                    dr[gvtopmainpackinglist.Columns["NO OF CARTN"].Index] = getvalueallocation.Rows[i1]["TTCRTN"].ToString();
                    //dr[12] = dtmain.Rows[i]["TOTAL CART"].ToString();
                    dr[gvtopmainpackinglist.Columns["CART DIMENTION"].Index] = getvalueallocation.Rows[i1]["cartondimention"].ToString();

                    string _SIZE = getvalueallocation.Rows[i1]["WAIST"].ToString().Trim();
                    int _COLUMNSINDEX = 0;
                    _COLUMNSINDEX = gvtopmainpackinglist.Columns[_SIZE].Index;
                    dr[_COLUMNSINDEX] = getvalueallocation.Rows[i1]["totalpcs"].ToString();


                    //for (int i11 = 0; i11 < getvalueallocation_waist.Rows.Count; i11++)
                    //{

                    //    string _SIZE = getvalueallocation_waist.Rows[i11]["WAIST"].ToString().Trim();
                    //    int _COLUMNSINDEX = 0;
                    //    _COLUMNSINDEX = gvtopmainpackinglist.Columns[_SIZE].Index;
                    //    dr[_COLUMNSINDEX] = getvalueallocation_waist.Rows[i11]["totalpcs"].ToString();

                    //}

                    dr[gvtopmainpackinglist.Columns["NW"].Index] = _nw.ToString(); //getvalueallocation.Rows[i1]["NW"].ToString();
                    dr[gvtopmainpackinglist.Columns["GW"].Index] = _gw.ToString(); //getvalueallocation.Rows[i1]["GW"].ToString();
                    dt.Rows.Add(dr);
                    gvtopmainpackinglist.DataSource = dt;

                }

                Common.gridcolor1(gvtopmainpackinglist);

            }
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

            dt_waist = bal.SUMMARYREPORT_getcutpcslayorder("GETCUTTPCSPO_WAIST", txtpo_marker.Text.Trim().ToUpper(), Convert.ToInt32(lblasoshitid.Text));

            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc311 = new DataColumn();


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
            dt.Columns.Add("CART DIMENTION");
            dt.Columns.Add("NW");
            dt.Columns.Add("GW");
            GVFINALPKLIST.DataSource = dt;

            DataTable getvalueallocation = new DataTable();
            //dtmain = bal.SUMMARYREPORT("getgoodspklist");
            dtmain = bal.updatepoplandetailscutqty("getgoodspklist", Convert.ToInt32(lblpoid.Text), Convert.ToInt32(lblasoshitid.Text));


            int _cnt = dtmain.Rows.Count;

            for (int i = 0; i < dtmain.Rows.Count; i++)
            {

                DataRow dr = dt.NewRow();
                decimal _Tcrt = decimal.Zero;
                DataTable _totalcrt = new DataTable();
                _totalcrt = bal.SUMMARYREPORT_getrationtotal("getgoodspklist_qty_sum1", dtmain.Rows[i]["CASE FROM - TO"].ToString(), Convert.ToInt32(lblpoid.Text), Convert.ToInt32(lblasoshitid.Text));
                getvalueallocation = bal.SUMMARYREPORT_getrationtotal("getgoodspklist_qty1", dtmain.Rows[i]["CASE FROM - TO"].ToString(), Convert.ToInt32(lblpoid.Text), Convert.ToInt32(lblasoshitid.Text));
                for (int i1 = 0; i1 < getvalueallocation.Rows.Count; i1++)
                {

                    //_Tcrt = Convert.ToDecimal((Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString())) / Convert.ToDecimal(getvalueallocation.Rows[i1]["unitperbox"].ToString()));
                    _Tcrt = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString());
                    _Tcrt = decimal.Round(_Tcrt);

                    decimal _nw = decimal.Zero;
                    decimal _gw = decimal.Zero;
                    //((tempshiftqty*0.5))+1*((tempshiftqty/unitperbox)) as [GW]

                    decimal _get = decimal.Zero;
                    //_get = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString()) / Convert.ToDecimal(_Tcrt);

                    _nw = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString()) * Convert.ToDecimal(0.5);
                    _gw = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString()) * Convert.ToDecimal(0.5);
                    _gw = _gw * 1;
                    _gw = _gw * _get;


                    //_Tcrt = Convert.ToDecimal(_totalcrt.Rows[0]["totalpcs"].ToString());

                    //dr[GVFINALPKLIST.Columns["PKITEMID"].Index] = getvalueallocation.Rows[i1]["PKITEMID"].ToString();
                    dr[GVFINALPKLIST.Columns["FROM"].Index] = getvalueallocation.Rows[i1]["cartonfrom"].ToString();
                    dr[GVFINALPKLIST.Columns["TO"].Index] = getvalueallocation.Rows[i1]["cartonto"].ToString();
                    dr[GVFINALPKLIST.Columns["UNITS /BOX"].Index] = getvalueallocation.Rows[i1]["unitperbox"].ToString();
                    dr[GVFINALPKLIST.Columns["INSEAM"].Index] = getvalueallocation.Rows[i1]["inseam"].ToString();
                    dr[GVFINALPKLIST.Columns["NO OF CARTN"].Index] = getvalueallocation.Rows[i1]["TTCRTN"].ToString();
                    //dr[12] = dtmain.Rows[i]["TOTAL CART"].ToString();
                    dr[GVFINALPKLIST.Columns["CART DIMENTION"].Index] = getvalueallocation.Rows[i1]["cartondimention"].ToString();

                    string _SIZE = getvalueallocation.Rows[i1]["WAIST"].ToString().Trim();
                    int _COLUMNSINDEX = 0;
                    _COLUMNSINDEX = gvtopmainpackinglist.Columns[_SIZE].Index;
                    dr[_COLUMNSINDEX] = getvalueallocation.Rows[i1]["totalpcs"].ToString();
                    dr[GVFINALPKLIST.Columns["NW"].Index] = _nw.ToString(); //getvalueallocation.Rows[i1]["NW"].ToString();
                    dr[GVFINALPKLIST.Columns["GW"].Index] = _gw.ToString(); //getvalueallocation.Rows[i1]["GW"].ToString();

                }

                dt.Rows.Add(dr);
                GVFINALPKLIST.DataSource = dt;
                Common.gridcolor1(GVFINALPKLIST);

            }
            foreach (DataGridViewColumn dc in GVFINALPKLIST.Columns)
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

        private void NEWGENERATEPACKINGLIST_Load(object sender, EventArgs e)
        {
            bind_pklist_balancepklist();
            this.WindowState = FormWindowState.Maximized;
            //lbllastcartno.Text = "0";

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
            }

        }

        private void okButton_Click_1(object sender, EventArgs e)
        {
            bind_gvpowisebrifqty();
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
        }

        private void GETSUMMARYPOPACKED()
        {
            BAL_booking bal = new BAL_booking();
            DataTable summarypackinglist = new DataTable();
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

                    for (int k = 0; k < inseamwise.Rows.Count; k++)
                    {

                        DataTable inseamwiseqty1 = new DataTable();
                        inseamwiseqty1 = bal.GETPACKINGLISTbyhitidandinseam1("getinseamwisetotalqty1", _hid, inseamwise.Rows[k]["inseam"].ToString(), txtpo_marker.Text.Trim());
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
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;



            for (int C = 1; C <= _tcrtn; C++)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dtgetid = new DataTable();
                string _rsize = string.Empty;
                _startincartno1 = _endingcartno1;
                _endingcartno1 = _endingcartno1 + Convert.ToInt32(1);
                string _cartondigit = string.Empty;
                Int32 _cn = 0;
                _cartondigit = Convert.ToInt32(_startincartno1 + 1).ToString();
                _cn = _startincartno1 + 1;

                for (int C1 = 1; C1 <= _tsize; C1++)
                {
                    if (C1 == 1) { _rsize = TXTRATIONSIZE.Text; }
                    if (C1 == 2) { _rsize = TXTRATIOSIZE2.Text; }
                    if (C1 == 3) { _rsize = TXTRATIOSIZE3.Text; }


                    dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _rsize.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
                    Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

                    _balqty = Convert.ToInt32(_csizeqty);
                    App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                    {
                        cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                        size = _rsize,
                        tempshiftqty = _balqty,
                        unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                        cartonfrom = _cn,
                        cartonto = _cn,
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
                        cartondigit = _cartondigit,
                    };

                    context.packingitemlists.InsertOnSubmit(pk);
                    context.SubmitChanges();
                    var update = (from x in context.partywisecuttingdetails
                                  where x.partycuttingid == _partycuttingid
                                  select x).ToList();
                    if (update.Count() > 0)
                    {

                        foreach (App_Code.partywisecuttingdetail pk1 in update)
                        {
                            pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                            pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_csizeqty);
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


                dtreport = bal.cardboard("cardboard", txtpo_marker.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text));
                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PACKING LIST";
                    this.Enabled = true;

                    rptViewer r = new rptViewer();
                    r.View_Report_PONO("CARDBOARDPACKINGLIST", "", dtreport, "L");
                    r.Show();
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
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();

            if (gvlivepklist.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvlivepklist.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvlivepklist.SelectedRows[k].Index;
                    //rowID = int.Parse(gvtopmainpackinglist.Rows[selectedIndex].Cells["PKITEMID"].Value.ToString());

                    //foreach (DataGridViewRow cell in gvlivepklist.Rows)
                    //{
                    //_tempshiftqty += Convert.ToInt32(cell.Cells["qty"].Value.ToString());
                    dt = bal.updatepackinggoods("updatepackinggoodsnumber", Convert.ToInt32(gvlivepklist.Rows[selectedIndex].Cells[0].Value.ToString()), Convert.ToInt32(gvlivepklist.Rows[selectedIndex].Cells["qty"].Value.ToString()));

                    //}
                }
                LBLACTUALQTYSHIP.Text = _tempshiftqty.ToString();
                livepacking(); GETSUMMARYPOPACKED();
            }
            MessageBox.Show("final packed qty updated");

            //dt = bal.updatepackinggoods("updatepackinggoods", Convert.ToInt32(label36.Text), Convert.ToInt32(LBLACTUALQTYSHIP.Text));


            //if (dt.Rows.Count > 0)
            //{
            //    DataTable dt1 = new DataTable();
            //    var getpid = (from x in context.packingitemlists
            //                  where x.pkitemid == Convert.ToInt32(label36.Text)
            //                  select x).ToList();

            //    dt1 = bal.updatepackinggoods("partywisecuttingdetailsfinalpkedqty", Convert.ToInt32(getpid[0].partycuttingid), Convert.ToInt32(LBLACTUALQTYSHIP.Text));

            //    MessageBox.Show("final packed qty updated");
            //    gvlivepklist.DataSource = null;
            //    LBLFROM.Text = "0";
            //    LBLTO.Text = "0";
            //    LBLPLANNEDQTY.Text = "0";
            //    packingprintformat1();
            //}
            GETSUMMARYPOPACKED();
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
            if (Convert.ToInt32(TXTCRT2.Text) > 0)
            {
                _balqty = Convert.ToInt32(TXTCRT2.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE2.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            //dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpono.Text.Trim(), SIZE1.ToUpper(), Convert.ToInt32(lblmarkerid.Text), size.ToUpper(), lblcolorname.Text.Trim());

            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
            _startincartno1 = _endingcartno1 + 1;
            _endingcartno1 = _endingcartno1 + Convert.ToInt32(TXTCRT2.Text);
            string _cartondigit = string.Empty;
            _balqty = Convert.ToInt32(txtbalqty2.Text);
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE2.Text,
                actualshiftqty = 0,
                tempshiftqty = Convert.ToInt32(TXTPQTY2.Text) - _balqty,
                unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                cartonfrom = _startincartno1,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                cartonto = _endingcartno1,
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = _cartondigit,
            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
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
                _balqty = Convert.ToInt32(TXTCRT2.Text) * Convert.ToInt32(TXTUNITBOX.Text);
                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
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
            if (Convert.ToInt32(TXTCRT3.Text) > 0)
            {
                _balqty = Convert.ToInt32(TXTCRT3.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(TXTCRT3.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE3.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            //dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpono.Text.Trim(), SIZE1.ToUpper(), Convert.ToInt32(lblmarkerid.Text), size.ToUpper(), lblcolorname.Text.Trim());

            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
            _startincartno1 = _endingcartno1 + 1;
            _endingcartno1 = _endingcartno1 + Convert.ToInt32(TXTCRT3.Text);

            _balqty = Convert.ToInt32(txtbalqty3.Text);
            string _cartondigit = string.Empty;

            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE3.Text,
                tempshiftqty = Convert.ToInt32(TXTPQTY3.Text) - _balqty,
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                cartonfrom = _startincartno1,
                cartonto = _endingcartno1,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = _cartondigit,
            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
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
                _balqty = Convert.ToInt32(TXTCRT3.Text) * Convert.ToInt32(TXTUNITBOX.Text);
                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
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
            if (Convert.ToInt32(txtbalqty4.Text) > 0)
            {
                _balqty = Convert.ToInt32(TXTCRT4.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(TXTCRT4.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE4.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            //dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpono.Text.Trim(), SIZE1.ToUpper(), Convert.ToInt32(lblmarkerid.Text), size.ToUpper(), lblcolorname.Text.Trim());

            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
            _startincartno1 = _endingcartno1 + 1;
            _endingcartno1 = _endingcartno1 + Convert.ToInt32(TXTCRT4.Text);

            _balqty = Convert.ToInt32(txtbalqty4.Text);
            string _cartondigit = string.Empty;

            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE4.Text,
                tempshiftqty = Convert.ToInt32(TXTPQTY4.Text) - _balqty,
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                cartonfrom = _startincartno1,
                cartonto = _endingcartno1,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = _cartondigit,
            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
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
                _balqty = Convert.ToInt32(TXTCRT4.Text) * Convert.ToInt32(TXTUNITBOX.Text);
                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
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
            if (Convert.ToInt32(TXTCRT5.Text) > 0)
            {
                _balqty = Convert.ToInt32(TXTCRT5.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(TXTCRT5.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE5.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            //dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpono.Text.Trim(), SIZE1.ToUpper(), Convert.ToInt32(lblmarkerid.Text), size.ToUpper(), lblcolorname.Text.Trim());

            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
            _startincartno1 = _endingcartno1 + 1;
            _endingcartno1 = _endingcartno1 + Convert.ToInt32(TXTCRT5.Text);

            _balqty = Convert.ToInt32(txtbalqty5.Text);
            string _cartondigit = string.Empty;
            Int32 _cn = 0;
            for (int x = 0; x < _endingcartno1; x++)
            {
                if (x == 0)
                {
                    _cartondigit = Convert.ToInt32(_startincartno1).ToString();
                    _cn = _startincartno1;

                }
                else
                {
                    _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(_cn) + Convert.ToInt32(1));
                    _cn = Convert.ToInt32(_cn) + Convert.ToInt32(1);
                }
            }

            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE5.Text,
                tempshiftqty = Convert.ToInt32(TXTPQTY5.Text) - _balqty,
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                cartonfrom = _startincartno1,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                cartonto = _endingcartno1,
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = _cartondigit,
            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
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
                _balqty = Convert.ToInt32(TXTCRT5.Text) * Convert.ToInt32(TXTUNITBOX.Text);
                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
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
            if (Convert.ToInt32(txtbalqty1.Text) > 0)
            {
                _balqty = Convert.ToInt32(TXTCRT6.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(TXTCRT6.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE6.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            //dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpono.Text.Trim(), SIZE1.ToUpper(), Convert.ToInt32(lblmarkerid.Text), size.ToUpper(), lblcolorname.Text.Trim());

            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
            _startincartno1 = _endingcartno1 + 1;
            _endingcartno1 = _endingcartno1 + Convert.ToInt32(TXTCRT6.Text);

            _balqty = Convert.ToInt32(txtbalqty6.Text);
            string _cartondigit = string.Empty;
            Int32 _cn = 0;
            for (int x = 0; x < _endingcartno1; x++)
            {
                if (x == 0)
                {
                    _cartondigit = Convert.ToInt32(_startincartno1).ToString();
                    _cn = _startincartno1;
                }
                else
                {
                    _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(_cn) + Convert.ToInt32(1));
                    _cn = Convert.ToInt32(_cn) + Convert.ToInt32(1);
                }
            }

            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE6.Text,
                tempshiftqty = Convert.ToInt32(TXTPQTY6.Text) - _balqty,
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                cartonfrom = _startincartno1,
                cartonto = _endingcartno1,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = _cartondigit,
            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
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
                _balqty = Convert.ToInt32(TXTCRT6.Text) * Convert.ToInt32(TXTUNITBOX.Text);
                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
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
            if (Convert.ToInt32(TXTCRT7.Text) > 0)
            {
                _balqty = Convert.ToInt32(TXTCRT7.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            else
            {
                _balqty = Convert.ToInt32(TXTCRT7.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE7.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            //dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpono.Text.Trim(), SIZE1.ToUpper(), Convert.ToInt32(lblmarkerid.Text), size.ToUpper(), lblcolorname.Text.Trim());

            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
            _startincartno1 = _endingcartno1 + 1;
            _endingcartno1 = _endingcartno1 + Convert.ToInt32(TXTCRT7.Text);

            _balqty = Convert.ToInt32(txtbalqty7.Text);
            string _cartondigit = string.Empty;
            Int32 _cn = 0;
            for (int x = 0; x < _endingcartno1; x++)
            {
                if (x == 0)
                {
                    _cartondigit = Convert.ToInt32(_startincartno1).ToString();
                    _cn = _startincartno1;
                }
                else
                {
                    _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(_cn) + Convert.ToInt32(1));
                    _cn = Convert.ToInt32(_cn) + Convert.ToInt32(1);
                }
            }

            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE7.Text,
                tempshiftqty = Convert.ToInt32(TXTPQTY7.Text) - _balqty,
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                cartonfrom = _startincartno1,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                cartonto = _endingcartno1,
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = _cartondigit,
            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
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
                _balqty = Convert.ToInt32(TXTCRT7.Text) * Convert.ToInt32(TXTUNITBOX.Text);
                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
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
            if (Convert.ToInt32(TXTCRT8.Text) > 0)
            {
                _balqty = Convert.ToInt32(TXTCRT8.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(TXTCRT8.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE8.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            //dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpono.Text.Trim(), SIZE1.ToUpper(), Convert.ToInt32(lblmarkerid.Text), size.ToUpper(), lblcolorname.Text.Trim());

            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
            _startincartno1 = _endingcartno1 + 1;
            _endingcartno1 = _endingcartno1 + Convert.ToInt32(TXTCRT8.Text);

            _balqty = Convert.ToInt32(txtbalqty8.Text);
            string _cartondigit = string.Empty;
            Int32 _cn = 0;
            for (int x = 0; x < _endingcartno1; x++)
            {
                if (x == 0)
                {
                    _cartondigit = Convert.ToInt32(_startincartno1).ToString();
                    _cn = _startincartno1;
                }
                else
                {
                    _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(_cn) + Convert.ToInt32(1));
                    _cn = Convert.ToInt32(_cn) + Convert.ToInt32(1);
                }

            }
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE8.Text,
                tempshiftqty = Convert.ToInt32(TXTPQTY8.Text) - _balqty,
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                cartonfrom = _startincartno1,
                cartonto = _endingcartno1,
                packtype = "CARTNO",
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                partycuttingid = _partycuttingid,
                invoiceno = null,
                //balancepackqty = _balqty,
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = _cartondigit,
            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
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
                _balqty = Convert.ToInt32(TXTCRT8.Text) * Convert.ToInt32(TXTUNITBOX.Text);
                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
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
            if (Convert.ToInt32(TXTCRT9.Text) > 0)
            {
                _balqty = Convert.ToInt32(TXTCRT9.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(TXTCRT9.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE9.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            //dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpono.Text.Trim(), SIZE1.ToUpper(), Convert.ToInt32(lblmarkerid.Text), size.ToUpper(), lblcolorname.Text.Trim());

            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
            _startincartno1 = _endingcartno1 + 1;
            _endingcartno1 = _endingcartno1 + Convert.ToInt32(TXTCRT9.Text);

            _balqty = Convert.ToInt32(txtbalqty9.Text);
            string _cartondigit = string.Empty;
            Int32 _cn = 0;
            for (int x = 0; x < _endingcartno1; x++)
            {
                if (x == 0)
                {
                    _cartondigit = Convert.ToInt32(_startincartno1).ToString();
                    _cn = _startincartno1;
                }
                else
                {
                    _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(_cn) + Convert.ToInt32(1));
                    _cn = Convert.ToInt32(_cn) + Convert.ToInt32(1);
                }
            }

            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE9.Text,
                tempshiftqty = Convert.ToInt32(TXTPQTY9.Text) - _balqty,
                actualshiftqty = 0,
                unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                cartonfrom = _startincartno1,
                cartonto = _endingcartno1,
                packtype = "CARTNO",
                partycuttingid = _partycuttingid,
                invoiceno = null,
                //balancepackqty = _balqty,
                waist = dtgetid.Rows[0]["waist"].ToString(),
                inseam = dtgetid.Rows[0]["inseam"].ToString(),
                hitid = Convert.ToInt32(LBLHITID.Text),
                pono = Convert.ToInt32(txtpo_marker.Text),
                poid = Convert.ToInt32(lblpoid.Text),
                markerid = Convert.ToInt32(lblasoshitid.Text),
                cartondigit = _cartondigit,
            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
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
                _balqty = Convert.ToInt32(TXTCRT9.Text) * Convert.ToInt32(TXTUNITBOX.Text);
                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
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
            if (Convert.ToInt32(TXTCRT10.Text) > 0)
            {
                _balqty = Convert.ToInt32(TXTCRT10.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(TXTCRT10.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE10.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            //dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpono.Text.Trim(), SIZE1.ToUpper(), Convert.ToInt32(lblmarkerid.Text), size.ToUpper(), lblcolorname.Text.Trim());

            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
            _startincartno1 = _endingcartno1 + 1;
            _endingcartno1 = _endingcartno1 + Convert.ToInt32(TXTCRT10.Text);

            _balqty = Convert.ToInt32(txtbalqty10.Text);
            string _cartondigit = string.Empty;
            Int32 _cn = 0;
            for (int x = 0; x < _endingcartno1; x++)
            {
                if (x == 0)
                {
                    _cartondigit = Convert.ToInt32(_startincartno1).ToString();
                    _cn = _startincartno1;
                }
                else
                {
                    _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(_cn) + Convert.ToInt32(1));
                    _cn = Convert.ToInt32(_cn) + Convert.ToInt32(1);
                }
            }

            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE10.Text,
                tempshiftqty = Convert.ToInt32(TXTPQTY10.Text) - _balqty,
                actualshiftqty = 0,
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
                cartondigit = _cartondigit,
            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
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
                _balqty = Convert.ToInt32(TXTCRT10.Text) * Convert.ToInt32(TXTUNITBOX.Text);
                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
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
            if (Convert.ToInt32(txtbalqty11.Text) > 0)
            {
                _balqty = Convert.ToInt32(TXTCRT11.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            else
            {
                _balqty = Convert.ToInt32(TXTCRT11.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE11.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            //dtgetid = bal.updatestatusfortrims11("getpartycuttingidbysize1", txtpono.Text.Trim(), SIZE1.ToUpper(), Convert.ToInt32(lblmarkerid.Text), size.ToUpper(), lblcolorname.Text.Trim());

            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
            _startincartno1 = _endingcartno1 + 1;
            _endingcartno1 = _endingcartno1 + Convert.ToInt32(TXTCRT11.Text);

            _balqty = Convert.ToInt32(txtbalqty11.Text);
            string _cartondigit = string.Empty;
            Int32 _cn = 0;
            for (int x = 0; x < _endingcartno1; x++)
            {
                if (x == 0)
                {
                    _cartondigit = Convert.ToInt32(_startincartno1).ToString();
                    _cn = _startincartno1;
                }
                else
                {
                    _cartondigit = _cartondigit + "-" + Convert.ToInt32(Convert.ToInt32(_cn) + Convert.ToInt32(1));
                    _cn = Convert.ToInt32(_cn) + Convert.ToInt32(1);
                }
            }

            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
            {
                cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                size = TXTPSIZE11.Text,
                tempshiftqty = Convert.ToInt32(TXTPQTY11.Text) - _balqty,
                actualshiftqty = 0,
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
                cartondigit = _cartondigit,
            };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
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
                _balqty = Convert.ToInt32(TXTCRT11.Text) * Convert.ToInt32(TXTUNITBOX.Text);
                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
                    context.SubmitChanges();
                }
            }
        }
        public void createlayer_1()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _balqty = 0;


            BAL_booking bal = new BAL_booking();
            DataTable dtgetid = new DataTable();
            if (Convert.ToInt32(txtbalqty1.Text) > 0)
            {
                _balqty = Convert.ToInt32(TXTCRT1.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            else
            {
                _balqty = -Convert.ToInt32(TXTCRT1.Text) * Convert.ToInt32(TXTUNITBOX.Text);
            }
            dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), TXTPSIZE1.Text.Trim(), lblcolorname.Text.Trim(), Convert.ToInt32(lblmarkerid.Text.Trim()));
            Int32 _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());

            _startincartno1 = _endingcartno1;
            _endingcartno1 = _endingcartno1 + Convert.ToInt32(TXTCRT1.Text);
            string _cartondigit = string.Empty;

            _balqty = Convert.ToInt32(txtbalqty1.Text);
            App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
              {
                  cartondimention = TXTCARTDIMENT.Text.Trim().ToString(),
                  size = TXTPSIZE1.Text,
                  tempshiftqty = Convert.ToInt32(TXTPQTY1.Text) - _balqty,
                  actualshiftqty = 0,
                  unitperbox = Convert.ToInt32(TXTUNITBOX.Text),
                  cartonfrom = _startincartno1 + 1,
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
                  cartondigit = _cartondigit,

              };

            context.packingitemlists.InsertOnSubmit(pk);
            context.SubmitChanges();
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
                _balqty = Convert.ToInt32(TXTCRT1.Text) * Convert.ToInt32(TXTUNITBOX.Text);

                foreach (App_Code.partywisecuttingdetail pk1 in update)
                {
                    pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_balqty);
                    pk1.totalbalfinalqty = pk1.totalbalfinalqty - Convert.ToInt32(_balqty);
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
                                createlayer_1();
                                //createlaywisetotalsize1();
                                break;
                            case 2:
                                createlayer_1(); createlayer_2();
                                break;
                            case 3:
                                createlayer_1(); createlayer_2(); createlayer_3();
                                break;
                            case 4:
                                createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4();
                                break;
                            case 5:
                                createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5();
                                break;
                            case 6:
                                createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6();

                                break;
                            case 7:
                                createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7();
                                break;
                            case 8:
                                createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7(); createlayer_8();
                                break;
                            case 9:
                                createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7(); createlayer_8(); createlayer_9();
                                break;
                            case 10:
                                createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7(); createlayer_8(); createlayer_9(); createlayer_10();
                                break;
                            case 11:
                                createlayer_1(); createlayer_2(); createlayer_3(); createlayer_4(); createlayer_5(); createlayer_6(); createlayer_7(); createlayer_8(); createlayer_9(); createlayer_10(); createlayer_11();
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
            TXTRATIONSIZE.Text = ls[0].ToString();
            TXTRATIOSIZE2.Text = ls[1].ToString();
            TXTRATIOSIZE3.Text = ls[2].ToString();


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
            dt = bal.livepackinggoodslist("livepackinggoodslist", Convert.ToInt32(lblasoshitid.Text), txtpo_marker.Text.Trim());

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
            dt1 = null;
            dt1 = bal.livepackinggoodslist("livepackinggoodslist_LIVEPKD", Convert.ToInt32(lblasoshitid.Text), txtpo_marker.Text.Trim());

            if (dt1.Rows.Count > 0)
            {
                //LBLPLANNEDQTY.Text = dtsum.Rows[0][0].ToString();
                GVLIVEPACKEDQTY.DataSource = dt1;
                gvlivepklist.Columns["pkid"].Visible = false;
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
            if (TXTUNITBOX.Text != "")
            {

                _rqty = Convert.ToInt32(TXTRATIOQTY.Text) + Convert.ToInt32(TXTRATIOQTY2.Text) + Convert.ToInt32(TXTRATIOQTY3.Text);
                lblttrqty.Text = _rqty.ToString();
                lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTUNITBOX.Text) / Convert.ToInt32(Convert.ToInt32(TXTRATIO1.Text) + Convert.ToInt32(TXTRATIO2.Text) + Convert.ToInt32(TXTRATIO3.Text)));
                if (rbtratio.Checked == true)
                {
                    lblperpcscrt.Text = "0";
                    lblcRT.Text = Convert.ToString(Convert.ToInt32(lblttrqty.Text) / Convert.ToInt32(TXTUNITBOX.Text));

                    lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTUNITBOX.Text) / Convert.ToInt32(lblTsize.Text));
                    lblperpcscrt.Text = "   EACH SIZE   " + lblperpcscrt.Text + " PCS  REQUIRED ";

                }
            }
            else
            {
                MessageBox.Show("PLEASE MENTION REQUIRED QTY IN BOX"); TXTUNITBOX.Focus();
            }
            return _rqty;

        }
        public Int32 Calculate_ratioqty()
        {
            Int32 _rqty = 0;
            if (TXTUNITBOX.Text != "")
            {

                _rqty = Convert.ToInt32(TXTRATIO1.Text) + Convert.ToInt32(TXTRATIO2.Text) + Convert.ToInt32(TXTRATIO3.Text);
                lbltotalratio.Text = _rqty.ToString();
                lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTUNITBOX.Text) / Convert.ToInt32(_rqty));
                if (rbtratio.Checked == true)
                {
                    lblperpcscrt.Text = "0";
                    lblcRT.Text = Convert.ToString(Convert.ToInt32(tlblPriceTotal.Text) / Convert.ToInt32(TXTUNITBOX.Text));

                    lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTUNITBOX.Text) / Convert.ToInt32(lblTsize.Text));
                    lblperpcscrt.Text = "   EACH SIZE   " + lblperpcscrt.Text + "PCS  REQUIRED ";

                }
            }
            else
            {
                MessageBox.Show("PLEASE MENTION REQUIRED QTY IN BOX"); TXTUNITBOX.Focus();
            }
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
            _eachsizeqty = Convert.ToInt32(TXTPKPERCTN.Text);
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

            foreach (DataGridViewRow dr in gvratio.Rows)
            {
                _TT++;
            }
            _ttcrtt = Convert.ToInt32(txttotalratiopkdctn.Text);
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
                        cartonto = _endingcartno1 + i,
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
            Int32 _ratio = 0;
            Int32 _rqty = 0;
            Int32 i = 0;
            foreach (DataGridViewRow dr in gvratio.Rows)
            {
                i++;

            }
            foreach (DataGridViewRow dr in gvratio.Rows)
            {
                //string _size = dr.Cells[0].Value.ToString();
                _ratio += Convert.ToInt32(dr.Cells[1].Value.ToString());
                //gvratio.Rows[2].Cells[2].Value = (object)Convert.ToString(Convert.ToInt32(TXTNOOFPACK.Text) * Convert.ToInt32(dr.Cells[1].Value.ToString()));
                Int32 _QTY_REQU = 0;
                _QTY_REQU = Convert.ToInt32(Convert.ToInt32(TXTNOOFPACK.Text) * Convert.ToInt32(dr.Cells[1].Value.ToString()));
                //gvratio.Rows[3].Cells["NO RATIO PKT CTN"].Value = (object)Convert.ToString(_QTY_REQU / Convert.ToInt32(TXTPKPERCTN.Text));
                //dr.Cells[3].Value = Convert.ToString(_QTY_REQU / Convert.ToInt32(TXTPKPERCTN.Text));
                txttotalratiopkdctn.Text = Convert.ToString(Convert.ToInt32(TXTNOOFPACK.Text) / Convert.ToInt32(TXTPKPERCTN.Text));
                dr.Cells[2].Value = Convert.ToString((Convert.ToInt32(txttotalratiopkdctn.Text) * Convert.ToInt32(i)) * Convert.ToInt32(dr.Cells[1].Value.ToString()));

                lblttrqty.Text = _ratio.ToString();
                lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTPKPERCTN.Text) / Convert.ToInt32(_ratio));
                if (rbtratio.Checked == true)
                {
                    lblperpcscrt.Text = "0";
                    lblcRT.Text = Convert.ToString(Convert.ToInt32(lblttrqty.Text) / Convert.ToInt32(TXTPKPERCTN.Text));

                    lblperpcscrt.Text = Convert.ToString(Convert.ToInt32(TXTPKPERCTN.Text) / Convert.ToInt32(gvratio.Rows.Count));
                    lblperpcscrt.Text = "   EACH SIZE   " + lblperpcscrt.Text + " PCS  REQUIRED ";
                    lblttsize.Text = gvratio.Rows.Count.ToString();
                    txttotalratiopkdctn.Enabled = false;
                }
            }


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
                Int32 _PKID = 0;
                _PKID = Convert.ToInt32(gvlivepklist["ID", e.RowIndex].Value.ToString());
                MessageBox.Show(_PKID + "BARCODE PRINTER NOT AVAILABLE ");
            }
            if (e.ColumnIndex == gvlivepklist.Columns["btnfinalupdateqty1"].Index && e.RowIndex >= 0)
            {
                Int32 _PKID = 0;
                _PKID = Convert.ToInt32(gvlivepklist["ID", e.RowIndex].Value.ToString());
                Int32 _qty = 0;
                _qty = Convert.ToInt32(gvlivepklist["qty", e.RowIndex].Value.ToString());

                Int32 _pkitemid = 0;
                _pkitemid = Convert.ToInt32(gvlivepklist["ID2", e.RowIndex].Value.ToString());


                decimal _GW = 0;
                _GW = Convert.ToDecimal(gvlivepklist["GW", e.RowIndex].Value.ToString());

                Int32 _no1 = 0;
                _no1 = Convert.ToInt32(gvlivepklist["number", e.RowIndex].Value.ToString());

                //finalupdateqty();
                //packingprintformat();
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                Int32 _tempshiftqty = 0;
                //BAL_booking bal = new BAL_booking();
                //DataTable dt = new DataTable();

                dt = bal.updatepackinggoods1("updatepackinggoodsnumber", Convert.ToInt32(_PKID), Convert.ToInt32(_qty), _GW);
                dt = bal.updatepackinggoods1("updatepackinggoodsnumber_PKITEMID", Convert.ToInt32(_pkitemid), Convert.ToInt32(_qty), _GW);
                dt = bal.updatepackinggoods11("updatepackinggoodsnumber1", Convert.ToInt32(_PKID), Convert.ToInt32(_qty), _GW, _no1);


                LBLACTUALQTYSHIP.Text = _tempshiftqty.ToString();
                livepacking(); GETSUMMARYPOPACKED();
                MessageBox.Show("final packed qty updated");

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

    }
}
