using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;
using System.Data.SqlClient;


namespace garment_erp2
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //DataTable dt = new DataTable();
            //BAL_booking bal = new BAL_booking();
            //dt = bal.GetPACKINGLIST("getitemnameall");
            //if (dt.Rows.Count > 0)
            //{
            //    for (int i = 0; dt.Rows.Count; i++)
            //    {
            //        App_Code.tempitemdetail temp = new garment_erp2.App_Code.tempitemdetail()
            //        {
            //            itemname = dt.Rows[i][0].ToString().ToUpper(),
            //        };
            //        context.tempitemdetails.InsertOnSubmit(temp);

            //    }
            //    MessageBox.Show("UPDATED");
            //}
        }

        private void button1_Click(object sender, EventArgs e)
        {

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.GetPACKINGLIST("getitemnameall");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i <= dt.Rows.Count; i++)
                {
                    dt2 = bal.GETPACKINGLIST("getitemnameREFall", dt.Rows[i][0].ToString());
                    for (int i1 = 0; i1 <= dt2.Rows.Count; i1++)
                    {
                        App_Code.tempitemdetail temp = new garment_erp2.App_Code.tempitemdetail()
                        {
                            @ref = dt2.Rows[i1][0].ToString().ToUpper(),
                            itemname = dt.Rows[i][0].ToString().ToUpper(),
                        };
                        context.tempitemdetails.InsertOnSubmit(temp);
                    }
                }
                MessageBox.Show("UPDATED");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.GetPACKINGLIST("getitemnameall");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i <= dt.Rows.Count; i++)
                {
                    dt2 = bal.GETPACKINGLIST("getitemnameREFall", dt.Rows[i][0].ToString());
                    for (int i1 = 0; i1 <= dt2.Rows.Count; i1++)
                    {
                        dt3 = bal.GETPACKINGLIST("getitemnameshdall", dt2.Rows[i1][0].ToString());
                        for (int i11 = 0; i11 <= dt3.Rows.Count; i11++)
                        {
                            App_Code.tempitemdetail temp = new garment_erp2.App_Code.tempitemdetail()
                            {
                                @ref = dt2.Rows[i1][0].ToString().ToUpper(),
                                itemname = dt.Rows[i][0].ToString().ToUpper(),
                                shad = dt.Rows[i11][0].ToString().ToUpper(),
                            };
                            context.tempitemdetails.InsertOnSubmit(temp);
                        }
                    }
                }
                MessageBox.Show("UPDATED");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            DataTable dt4 = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.GetPACKINGLIST("getitemnameall");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt2 = bal.GETPACKINGLIST("getitemnameREFall", dt.Rows[i][0].ToString());
                    for (int i1 = 0; i1 < dt2.Rows.Count; i1++)
                    {
                        dt3 = bal.GETPACKINGLIST1("getitemnameshdall", dt.Rows[i][0].ToString(), dt2.Rows[i1][0].ToString());
                        for (int i11 = 0; i11 < dt3.Rows.Count; i11++)
                        {
                            dt4 = bal.GETPACKINGLIST11("getitemnamesizeall", dt.Rows[i][0].ToString(), dt2.Rows[i1][0].ToString(), dt3.Rows[i11][0].ToString());
                            for (int i111 = 0; i111 < dt4.Rows.Count; i111++)
                            {
                                App_Code.tempitemdetail temp = new garment_erp2.App_Code.tempitemdetail()
                                {
                                    @ref = dt2.Rows[i1][0].ToString().ToUpper(),
                                    itemname = dt.Rows[i][0].ToString().ToUpper(),
                                    shad = dt3.Rows[i11][0].ToString().ToUpper(),
                                    size = dt4.Rows[i111][0].ToString().ToUpper(),
                                    isactive = true,

                                };
                                context.tempitemdetails.InsertOnSubmit(temp);
                                context.SubmitChanges();
                            }
                        }
                    }
                }
                MessageBox.Show("UPDATED");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var all = (from x in context.trimsgoodsreceiveditemdetails
                       select x).ToList();
            if (all.Count() > 0)
            {
                for (int i = 0; i < all.Count(); i++)
                {
                    var getid = (from x in context.trimsreservefromstockbymerches
                                 where x.reservetype == "ONTHEWAY" && x.bomitemid == Convert.ToInt32("49786")  //&& x.bomitemid == Convert.ToInt32(all[i].lpoitemid)
                                 select x).ToList();
                    if (getid.Count() > 0)
                    {
                        foreach (App_Code.trimsreservefromstockbymerch tm in getid)
                        {
                            tm.reserveid = Convert.ToInt32(all[i].grvitemid);
                            context.SubmitChanges();
                        }
                    }
                }
            }
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            BIND_subcategoryname();
        }
        private void BIND_subcategoryname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("bindcategoryname");
            if (dt.Rows.Count > 0)
            {
                ddlitemname.DataSource = dt;
                ddlitemname.DisplayMember = "ITEMNAME";
                ddlitemname.ValueMember = "ITEMNAME";
            }

        }
        private void BIND_ref(string _itemname)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT_waist("binditemrefbycategoryname", ddlitemname.Text.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                ddlref.DataSource = dt;
                ddlref.DisplayMember = "REF";
                ddlref.ValueMember = "REF";
            }

        }
        private void BIND_shad(string _itemname, string _ref)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("bindSHADrefbycategoryname", ddlitemname.Text.Trim().ToUpper(), ddlref.Text.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                ddlshad.DataSource = dt;
                ddlshad.DisplayMember = "SHAD";
                ddlshad.ValueMember = "SHAD";
            }
        }
        private void BIND_size(string _itemname, string _ref, string _shad)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT_1("bindSIZErefbycategoryname", ddlitemname.Text.Trim().ToUpper(), ddlref.Text.Trim().ToUpper(), ddlshad.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                ddlsize.DataSource = dt;
                ddlsize.DisplayMember = "size";
                ddlsize.ValueMember = "size";
                textBox1.Text = dt.Rows[0][1].ToString();
            }
        }

        private void ddlitemname_SelectedIndexChanged(object sender, EventArgs e)
        {
            BIND_ref(ddlitemname.Text.Trim());
        }

        private void ddlref_SelectedIndexChanged(object sender, EventArgs e)
        {
            BIND_shad(ddlitemname.Text.Trim(), ddlref.Text.Trim().ToUpper());
        }

        private void ddlshad_SelectedIndexChanged(object sender, EventArgs e)
        {
            BIND_size(ddlitemname.Text.Trim(), ddlref.Text.Trim().ToUpper(), ddlshad.Text.Trim().ToUpper());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); dt = null;
            dt = bal.SUMMARYREPORT_stocklist("GETSTOCKLIBYITEMID", ddlitemname.Text.Trim(), ddlref.Text.Trim().ToUpper(), ddlshad.Text.Trim(), ddlsize.Text.Trim());
            dataGridView1.DataSource = dt;
            Common.gridcolor1(dataGridView1);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); dt = null;
            dt = bal.GETALL("SELECTALLITEMLIST");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    bal.updateitemidtostocklist("updateitemidtostocklist", dt.Rows[j]["ITEMNAME"].ToString(), dt.Rows[j]["REF"].ToString(), dt.Rows[j]["SHAD"].ToString(), dt.Rows[j]["size"].ToString(), Convert.ToInt32(dt.Rows[j]["tempid"].ToString()));
                }
            }

        }

        private void button7_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); dt = null;
            dt = bal.GETALL("selectalltrimslist");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    bal.updateitemidtoBOMLIST("updateitemidtoBOMLIST", Convert.ToInt32(dt.Rows[j]["itemid"].ToString()), Convert.ToInt32(dt.Rows[j]["lpoitemid"].ToString()));
                }
            }

            bal = new BAL_booking();
            dt = new DataTable(); dt = null;
            dt = bal.GETALL("selectalltrimslist");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    bal.updateitemidtoBOMLIST("updateitemidtoBOMLIST1", Convert.ToInt32(dt.Rows[j]["itemid"].ToString()), Convert.ToInt32(dt.Rows[j]["lpoitemid"].ToString()));
                }
            }

            bal = new BAL_booking();
            dt = new DataTable(); dt = null;
            dt = bal.GETALL("updateitemidbyreservedfromstock");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    bal.updateitemidtoBOMLIST("updateitemidtoBOMLIST1", Convert.ToInt32(dt.Rows[j]["itemid"].ToString()), Convert.ToInt32(dt.Rows[j]["bomitemid"].ToString()));
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); dt = null;

            dt = bal.GETALL("SELECTALLITEMLIST");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    bal.updateitemidtostocklist("updateitemidtoforcastlist", dt.Rows[j]["ITEMNAME"].ToString(), dt.Rows[j]["REF"].ToString(), dt.Rows[j]["SHAD"].ToString(), dt.Rows[j]["size"].ToString(), Convert.ToInt32(dt.Rows[j]["tempid"].ToString()));
                }
            }

            //dt = bal.GETALL("updateitemidintofabricandinternaltrims");
            //if (dt.Rows.Count > 0)
            //{
            //    for (int j = 0; j < dt.Rows.Count; j++)
            //    {
            //        App_Code.tempitemdetail tm = new garment_erp2.App_Code.tempitemdetail()
            //        {
            //            isactive = true,
            //            itemname = dt.Rows[j]["SUBCATEGORYNAME"].ToString(),
            //            @ref = dt.Rows[j]["ITEMREFERENCENAME"].ToString(),
            //            shad = dt.Rows[j]["shadereference"].ToString(),
            //            size = dt.Rows[j]["size"].ToString(),

            //        };
            //        context.tempitemdetails.InsertOnSubmit(tm);
            //        context.SubmitChanges();

            //        DataTable dt1 = new DataTable(); dt1 = null;
            //        dt1 = bal.getbomitemidlist("getbomitemidlist", dt.Rows[j]["SUBCATEGORYNAME"].ToString(), dt.Rows[j]["ITEMREFERENCENAME"].ToString(), dt.Rows[j]["shadereference"].ToString(), dt.Rows[j]["size"].ToString());
            //        for (int j1 = 0; j1 < dt1.Rows.Count; j1++)
            //        {
            //            bal.updateitemidtoBOMLIST("updateitemidtoBOMLIST", Convert.ToInt32(tm.tempid), Convert.ToInt32(dt1.Rows[j1]["bomitemid"].ToString()));
            //        }
            //    }
            //}

        }

        private void button9_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var all = (from x in context.createbomdetails
                       where x.itemid > 0 && x.issizewise == "NO"
                       select x).ToList();
            if (all.Count() > 0)
            {
                for (int j = 0; j < all.Count(); j++)
                {
                    var update = (from x in context.createbomdetails
                                  where x.bomitemid == Convert.ToInt32(all[j].bomitemid)
                                  select x).ToList();

                    var getsizeandshad = (from x in context.tempitemdetails
                                          where x.tempid == Convert.ToInt32(all[j].itemid)
                                          select x).ToList();

                    if (update.Count() > 0)
                    {
                        foreach (App_Code.createbomdetail c in update)
                        {
                            c.count = getsizeandshad[0].size.ToUpper();
                            c.shadereference = getsizeandshad[0].shad.ToUpper();
                            context.SubmitChanges();

                        }
                    }
                }
            }
        }

        private String GETMONTHS(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 1:
                    name = "JAN";
                    break;
                case 2:
                    name = "FAB";
                    break;
                case 3:
                    name = "MARCH";
                    break;
                case 4:
                    name = "APR";
                    break;
                case 5:
                    name = "MAY";
                    break;
                case 6:
                    name = "JUN";
                    break;
                case 7:
                    name = "JULY";
                    break;
                case 8:
                    name = "AUG";
                    break;
                case 9:
                    name = "SEP";
                    break;
                case 10:
                    name = "OCT";
                    break;
                case 11:
                    name = "NOV";
                    break;
                case 12:
                    name = "DEC";
                    break;
                default:

                    break;
            }
            return name;
        }

        private void UPDATE_LINEUP()
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dtweekend = new DataTable();
            dtweekend = null;
            DataTable DTFIRSTANDLAST = new DataTable();
            DTFIRSTANDLAST = null;
            var getdetails = (from x in context.generatepos
                              where x.isactive == true
                              orderby x.poid descending
                              select new
                              {
                                  x.plandate,
                                  x.poid,
                              }).ToList();

            //var getdetails = (from x in context.styleorderitemdetails
            //                  where x.styleorderid > 0 && x.plandate != null
            //                  select new
            //                  {
            //                      x.plandate,
            //                      x.styleorderitemid,
            //                  }).ToList();


            if (getdetails.Count() > 0)
            {
                for (int i = 0; i < getdetails.Count(); i++)
                {
                    if (getdetails[i].plandate != null)
                    {
                        DTFIRSTANDLAST = bal.getstartdate_month("GETFRISTANDLASTDATEOFMONTH", Convert.ToDateTime(getdetails[i].plandate));

                        Int32 _poid = 0;
                        string _YEAR = string.Empty;

                        string _month = GETMONTHS(Convert.ToDateTime(getdetails[i].plandate).Month.ToString());
                        Int32 _Day = Convert.ToInt32((Convert.ToDateTime(getdetails[i].plandate).Day.ToString()));
                        _poid = Convert.ToInt32(getdetails[i].poid);
                        string _FIRSTDATE = Convert.ToDateTime(DTFIRSTANDLAST.Rows[0]["FIRST"]).ToString("dd/MMM/yyyy");
                        string _LASTDATE = Convert.ToDateTime(DTFIRSTANDLAST.Rows[0]["LAST"]).ToString("dd/MMM/yyyy");
                        _YEAR = Convert.ToString(Convert.ToDateTime(getdetails[i].plandate).Year.ToString());
                        string _CHKMONTHANDYEAR = _month.Trim() + '/' + _YEAR.Trim();

                        var checkmonth = (from x in context.productionweekenddetails
                                          where x.month1 == _CHKMONTHANDYEAR
                                          select x).ToList();
                        if (checkmonth.Count() == 0)
                        {
                            dtweekend = bal.GETMONTHOFWEEKLIST("GETMONTHOFWEEKLIST", _FIRSTDATE, _LASTDATE);

                            for (int j = 0; j < dtweekend.Rows.Count; j++)
                            {
                                App_Code.productionweekenddetail pw = new productionweekenddetail()
                                {
                                    month1 = _month + '/' + _YEAR,
                                    datetime = DateTime.Now,
                                    isactive = true,
                                    startingdate = dtweekend.Rows[j]["SATURDAY"].ToString(),
                                    endingdate = dtweekend.Rows[j]["THURSDAY"].ToString(),
                                    weekno = Convert.ToInt32(dtweekend.Rows[j]["WEEK NO"].ToString()),
                                    regid = Common.UserID,
                                    MONTH = _month.Trim(),
                                    YEAR = _YEAR.Trim(),
                                };
                                context.productionweekenddetails.InsertOnSubmit(pw);
                                context.SubmitChanges();

                                for (int j1 = Convert.ToInt32(dtweekend.Rows[j]["Start_Day"].ToString()); j1 <= Convert.ToInt32(dtweekend.Rows[j]["End_Day"].ToString()); j1++)
                                {
                                    App_Code.PRODUCTIONWEEKLYDAYSLIST PWDAY = new PRODUCTIONWEEKLYDAYSLIST()
                                    {
                                        DATETIME = DateTime.Now,
                                        REGID = Common.UserID,
                                        DAYS = j1,
                                        WID = pw.WID,
                                        month = _month + '/' + _YEAR,

                                    };
                                    context.PRODUCTIONWEEKLYDAYSLISTs.InsertOnSubmit(PWDAY);
                                    context.SubmitChanges();
                                }

                            }

                            var getweekid = (from x in context.PRODUCTIONWEEKLYDAYSLISTs
                                             where x.DAYS == _Day && x.month == _CHKMONTHANDYEAR
                                             select new
                                             {
                                                 x.WID,
                                             }).ToList();
                            if (getweekid.Count() > 0)
                            {
                                updateweekid(_poid, Convert.ToInt32(getweekid[0].WID));
                            }
                            else
                            {
                                var getweekid1 = (from x in context.PRODUCTIONWEEKLYDAYSLISTs
                                                  where x.DAYS <= _Day && x.month == _CHKMONTHANDYEAR
                                                  select new
                                                  {
                                                      x.WID,
                                                  }).ToList();
                                if (getweekid1.Count() > 0)
                                {
                                    updateweekid(_poid, Convert.ToInt32(getweekid1[0].WID));
                                }
                            }
                        }
                        else
                        {
                            var getweekid = (from x in context.PRODUCTIONWEEKLYDAYSLISTs
                                             where x.DAYS == _Day && x.month == _CHKMONTHANDYEAR
                                             select new
                                             {
                                                 x.WID,
                                             }).ToList();
                            if (getweekid.Count() > 0)
                            {
                                updateweekid(_poid, Convert.ToInt32(getweekid[0].WID));
                            }
                            else
                            {
                                var getweekid1 = (from x in context.PRODUCTIONWEEKLYDAYSLISTs
                                                  where x.DAYS <= _Day && x.month == _CHKMONTHANDYEAR
                                                  select new
                                                  {
                                                      x.WID,
                                                  }).ToList();
                                if (getweekid1.Count() > 0)
                                {
                                    updateweekid(_poid, Convert.ToInt32(getweekid1[0].WID));
                                }
                            }
                        }

                    }
                }
            }
        }


        private void UPDATE_LINEUP_gmt()
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dtweekend = new DataTable();
            dtweekend = null;
            DataTable DTFIRSTANDLAST = new DataTable();
            DTFIRSTANDLAST = null;
            //var getdetails = (from x in context.generatepos
            //                  where x.isactive == true
            //                  orderby x.poid descending
            //                  select new
            //                  {
            //                      x.garmentdeleverdate,
            //                      x.poid,
            //                  }).ToList();

            var getdetails = (from x in context.styleorderitemdetails
                              where x.styleorderid >= 2961 && x.garmentdeleverydate != null
                              select new
                              {
                                  garmentdeleverdate = x.garmentdeleverydate,
                                  x.styleorderitemid,
                              }).ToList();


            if (getdetails.Count() > 0)
            {
                for (int i = 0; i < getdetails.Count(); i++)
                {
                    if (getdetails[i].garmentdeleverdate != null && getdetails[i].garmentdeleverdate != "-")
                    {
                        DTFIRSTANDLAST = bal.getstartdate_month("GETFRISTANDLASTDATEOFMONTH", Convert.ToDateTime(getdetails[i].garmentdeleverdate));

                        Int32 _poid = 0;
                        string _YEAR = string.Empty;

                        string _month = GETMONTHS(Convert.ToDateTime(getdetails[i].garmentdeleverdate).Month.ToString());
                        Int32 _Day = Convert.ToInt32((Convert.ToDateTime(getdetails[i].garmentdeleverdate).Day.ToString()));

                        _poid = bal.getpoidbybookitemid("getpoidbybookitemid", Convert.ToInt32(getdetails[i].styleorderitemid));
                        string _FIRSTDATE = Convert.ToDateTime(DTFIRSTANDLAST.Rows[0]["FIRST"]).ToString("dd/MMM/yyyy");
                        string _LASTDATE = Convert.ToDateTime(DTFIRSTANDLAST.Rows[0]["LAST"]).ToString("dd/MMM/yyyy");
                        _YEAR = Convert.ToString(Convert.ToDateTime(getdetails[i].garmentdeleverdate).Year.ToString());
                        string _CHKMONTHANDYEAR = _month.Trim() + '/' + _YEAR.Trim();
                        if (_poid > 0)
                        {
                            var checkmonth = (from x in context.productionweekenddetails1s
                                              where x.month1 == _CHKMONTHANDYEAR
                                              select x).ToList();
                            if (checkmonth.Count() == 0)
                            {
                                dtweekend = bal.GETMONTHOFWEEKLIST("GETMONTHOFWEEKLIST", _FIRSTDATE, _LASTDATE);

                                for (int j = 0; j < dtweekend.Rows.Count; j++)
                                {
                                    App_Code.productionweekenddetails1 pw = new productionweekenddetails1()
                                    {
                                        month1 = _month + '/' + _YEAR,
                                        datetime = DateTime.Now,
                                        isactive = true,
                                        startingdate = dtweekend.Rows[j]["SATURDAY"].ToString(),
                                        endingdate = dtweekend.Rows[j]["THURSDAY"].ToString(),
                                        weekno = Convert.ToInt32(dtweekend.Rows[j]["WEEK NO"].ToString()),
                                        regid = Common.UserID,
                                        MONTH = _month.Trim(),
                                        YEAR = _YEAR.Trim(),
                                    };
                                    context.productionweekenddetails1s.InsertOnSubmit(pw);
                                    context.SubmitChanges();

                                    for (int j1 = Convert.ToInt32(dtweekend.Rows[j]["Start_Day"].ToString()); j1 <= Convert.ToInt32(dtweekend.Rows[j]["End_Day"].ToString()); j1++)
                                    {
                                        App_Code.PRODUCTIONWEEKLYDAYSLIST1 PWDAY = new PRODUCTIONWEEKLYDAYSLIST1()
                                        {
                                            DATETIME = DateTime.Now,
                                            REGID = Common.UserID,
                                            DAYS = j1,
                                            WID = pw.WID,
                                            month = _month + '/' + _YEAR,

                                        };
                                        context.PRODUCTIONWEEKLYDAYSLIST1s.InsertOnSubmit(PWDAY);
                                        context.SubmitChanges();
                                    }

                                }

                                var getweekid = (from x in context.PRODUCTIONWEEKLYDAYSLIST1s
                                                 where x.DAYS == _Day && x.month == _CHKMONTHANDYEAR
                                                 select new
                                                 {
                                                     x.WID,
                                                 }).ToList();
                                if (getweekid.Count() > 0)
                                {
                                    //updateweekidbypoid_gmt_bookno(_poid, Convert.ToInt32(getweekid[0].WID));
                                    //updateweekidbypoid_gmt_bookno(_poid, Convert.ToInt32(getweekid1[0].WID));
                                    updateweekidbypoid_gmt(_poid, Convert.ToInt32(getweekid[0].WID));

                                }
                                else
                                {
                                    var getweekid1 = (from x in context.PRODUCTIONWEEKLYDAYSLISTs
                                                      where x.DAYS <= _Day && x.month == _CHKMONTHANDYEAR
                                                      select new
                                                      {
                                                          x.WID,
                                                      }).ToList();
                                    if (getweekid1.Count() > 0)
                                    {
                                        //updateweekidbypoid_gmt_bookno(_poid, Convert.ToInt32(getweekid1[0].WID));
                                        updateweekidbypoid_gmt(_poid, Convert.ToInt32(getweekid1[0].WID));

                                    }
                                }
                            }
                            else
                            {
                                var getweekid = (from x in context.PRODUCTIONWEEKLYDAYSLIST1s
                                                 where x.DAYS == _Day && x.month == _CHKMONTHANDYEAR
                                                 select new
                                                 {
                                                     x.WID,
                                                 }).ToList();
                                if (getweekid.Count() > 0)
                                {
                                    //updateweekidbypoid_gmt_bookno(_poid, Convert.ToInt32(getweekid[0].WID));
                                    //updateweekidbypoid_gmt_bookno(_poid, Convert.ToInt32(getweekid1[0].WID));
                                    updateweekidbypoid_gmt(_poid, Convert.ToInt32(getweekid[0].WID));

                                }
                                else
                                {
                                    var getweekid1 = (from x in context.PRODUCTIONWEEKLYDAYSLIST1s
                                                      where x.DAYS <= _Day + 1 && x.month == _CHKMONTHANDYEAR
                                                      select new
                                                      {
                                                          x.WID,
                                                      }).ToList();
                                    if (getweekid1.Count() > 0)
                                    {
                                        //updateweekidbypoid_gmt_bookno(_poid, Convert.ToInt32(getweekid1[0].WID));
                                        //updateweekidbypoid_gmt_bookno(_poid, Convert.ToInt32(getweekid1[0].WID));
                                        updateweekidbypoid_gmt(_poid, Convert.ToInt32(getweekid1[0].WID));

                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        private void updateweekid(Int32 _poid, Int32 _wid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.updateweekidbypoid("updateweekidbypoid", _poid, _wid);
        }
        private void updateweekidbypoid_gmt(Int32 _poid, Int32 _wid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.updateweekidbypoid_gmt("updateweekidbypoid_gmt", _poid, _wid);
        }
        private void updateweekidbypoid_gmt_bookno(Int32 _poid, Int32 _wid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.updateweekidbypoid_gmt("updateweekidbypoid_gmt_bookno", _poid, _wid);
        }
        public void updatestatus(Int32 _reserveqty)
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.IU_fabricdetails3("updatestatusfroreserveqty_fabric", Convert.ToInt32(_reserveqty));
            if (dt.Rows.Count > 0)
            {
                //MessageBox.Show("RESERVE QTY FOR THIS PO Update Successfully", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
        private void button10_Click(object sender, EventArgs e)
        {

            UPDATE_LINEUP();

            //App_Code.erpdbDataContext context = new erpdbDataContext();

            //var getdetails = (from x in context.fabricreservefromstockbymerches
            //                  select x).ToList();
            //if (getdetails.Count() > 0)
            //{
            //    for (int k = 0; k < getdetails.Count(); k++)
            //    {
            //        var getall = (from x in context.generatepos
            //                      where x.bookno == Convert.ToString(getdetails[k].bookno.ToString())
            //                      select x).ToList();

            //        if (getdetails.Count() > 0)
            //        {
            //            var getdetails1 = (from x in context.fabricreservefromstockbymerches
            //                               where x.bookno == Convert.ToInt32(getdetails[k].bookno.ToString())
            //                               select x).ToList();

            //            if (getdetails1.Count() > 0)
            //            {
            //                foreach (App_Code.fabricreservefromstockbymerch fs in getdetails1)
            //                {
            //                    fs.garmentdeleverdate = getall[0].garmentdeleverdate.Trim();
            //                    context.SubmitChanges();
            //                }
            //            }
            //        }
            //    }
            //}

            //var all = (from x in CONTEXT.generatepos
            //           select x).ToList();
            //for (int j = 0; j < all.Count(); j++)
            //{
            //    DataTable dtcnt = new DataTable();
            //    dtcnt = bal.bind_jobworkbyzero("roundqtysewingitem", Convert.ToInt32(all[j].bookno.Trim()));
            //    DataTable dtup = new DataTable();
            //    dtup = bal.updatetestcomposition("updatesewingitemcnt", Convert.ToInt32(all[j].bookno.Trim()), dtcnt.Rows[0][0].ToString());


            //}

            //string strSql = "";
            //System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection("Server=SOHEL-PC\\SQLEXPRESS;Initial Catalog=thisnew;Integrated Security=True");
            //DataTable dt = new DataTable();

            //System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("select *from styleorderitemdetails where styleorderid='" + Convert.ToInt32(textBox1.Text) + "'", conn);
            ////cmd = new System.Data.SqlClient.SqlCommand(cmd, conn);
            //System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cmd);

            //try
            //{
            //    da.Fill(dt);
            //    App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //    for (int j = 0; j < dt.Rows.Count; j++)
            //    {
            //        styleorderitemdetail item = new styleorderitemdetail()
            //        {
            //            buyercolorref = dt.Rows[j]["buyercolorref"].ToString(),
            //            buyerorderno = dt.Rows[j]["buyerorderno"].ToString(),
            //            buyerstyleno = dt.Rows[j]["buyerstyleno"].ToString(),
            //            color = dt.Rows[j]["color"].ToString(),
            //            buyercode = dt.Rows[j]["buyercode"].ToString(),
            //            currencyname = dt.Rows[j]["currencyname"].ToString(),
            //            currencyid = Convert.ToInt32(dt.Rows[j]["currencyid"].ToString()),
            //            etfno = dt.Rows[j]["etfno"].ToString(),
            //            garmentdeleverydate = dt.Rows[j]["garmentdeleverydate"].ToString(),
            //            garmentvalue = Convert.ToDecimal(dt.Rows[j]["garmentvalue"].ToString()),
            //            orderqty = Convert.ToInt32(dt.Rows[j]["orderqty"].ToString()),
            //            intodate = dt.Rows[j]["intodate"].ToString(),
            //            fabricrequirdinhousedate = dt.Rows[j]["fabricrequirdinhousedate"].ToString(),
            //            plandate = dt.Rows[j]["plandate"].ToString(),
            //            regid = Convert.ToInt32(dt.Rows[j]["regid"].ToString()),
            //            username = dt.Rows[j]["username"].ToString(),
            //            styleorderid = Convert.ToInt32(dt.Rows[j]["styleorderid"].ToString()),
            //            bookingstatus = dt.Rows[j]["bookingstatus"].ToString(),
            //            hit_qty = Convert.ToInt32(dt.Rows[j]["hit_qty"].ToString()),
            //            ispoplan = Convert.ToBoolean(dt.Rows[j]["ispoplan"].ToString()),
            //            issizetable = Convert.ToBoolean(dt.Rows[j]["issizetable"].ToString()),
            //            sizetablecreated = dt.Rows[j]["sizetablecreated"].ToString(),
            //            totalamt = Convert.ToDecimal(dt.Rows[j]["totalamt"].ToString()),
            //            totalamtaed = Convert.ToDecimal(dt.Rows[j]["totalamtaed"].ToString()),
            //            buyerenquiryid = Convert.ToInt32(dt.Rows[j]["buyerenquiryid"].ToString()),

            //        };
            //        context.styleorderitemdetails.InsertOnSubmit(item);
            //        context.SubmitChanges();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
            //finally
            //{
            //    conn.Close();
            //    cmd.Dispose();
            //}



        }

        private void button11_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var all = (from x in context.fabricpurchaseitemorderlists
                       join x2 in context.createbomdetails
                       on x.bookitemid equals x2.bomitemid
                       select new
                       {
                           x.lpoitemid,
                           x2.bomitemid,

                       }).ToList();
            if (all.Count > 0)
            {

                for (int i = 0; i < all.Count(); i++)
                {
                    var GET = (from x in context.createbomdetails
                               where x.bomitemid == all[i].bomitemid
                               select x).ToList();
                    if (GET.Count() > 0)
                    {
                        foreach (App_Code.createbomdetail c in GET)
                        {
                            c.lpoitemid = Convert.ToInt32(all[i].lpoitemid);
                            context.SubmitChanges();

                        }
                    }
                }
                MessageBox.Show("UPDATED");
            }
        }
        public Decimal Calculate_totalqty1(decimal _consuption, decimal _excess, Int32 _ORDERQTY1, string _size, string _unitpcs, Int32 _bomitemid)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            _ttqty = Convert.ToDecimal(_ORDERQTY1) * _consuption;
            _ttqty = _ttqty * totalexces;

            if (_size == null) { _size = "0"; }

            if (_unitpcs.Trim().ToUpper() == "PCS")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitpcs.Trim().ToUpper() == "YARD")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitpcs.Trim().ToUpper() == "GRS")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(144.00);
                _ttqty = decimal.Round(_ttqty);
            }
            else if (_unitpcs.Trim().ToUpper() == "CONES")
            {

                if (_size.Trim() == "40/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (_size.Trim() == "20/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (_size.Trim() == "20/4")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(2000.00);
                }
                else if (_size.Trim() == "TKT-120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (_size.Trim() == "TEX-18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (_size.Trim() == "TEX18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (_size.Trim() == "TEX30")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }

                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitpcs.ToUpper() == "DOZEN")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(12);
                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitpcs.ToUpper() == "BOX")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(6000);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (_unitpcs.ToUpper() == "COIL")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(35);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (_unitpcs.ToUpper() == "CRTN")
            {
                decimal _totalqty = decimal.Zero;

                //_totalqty = Convert.ToInt32(txtttqty.Text);

                //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                //ttqty = _totalqty / Convert.ToDecimal(_consuption);
                //_ttqty = Convert.ToDecimal(totalexces) * _totalqty;

                //_ttqty = Convert.ToDecimal(_ORDERQTY1) * _consuption;
                //_ttqty = _ttqty * totalexces;
                if (_consuption > 0)
                {
                    _totalqty = Convert.ToDecimal(_ORDERQTY1);
                    totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                    _totalqty = _totalqty / Convert.ToDecimal(_consuption);
                    _totalqty = Convert.ToDecimal(totalexces) * _totalqty;
                    _ttqty = _totalqty;
                    _ttqty = decimal.Round(_ttqty);
                }


            }

            if (_unitpcs.ToUpper() == "MTR")
            {


                _ttqty = decimal.Round(_ttqty);
            }
            if (_unitpcs.ToUpper() == "YARD")
            {


                _ttqty = (Convert.ToDecimal(_ttqty)) / Convert.ToDecimal(0.9144); //MTR TO YARD
                _ttqty = decimal.Round(_ttqty, 2);
                _ttqty = decimal.Round(_ttqty);
            }

            return _ttqty;
        }
        public Decimal Calculate_totalqty11(decimal _consuption, decimal _excess, Int32 _ORDERQTY1, string _size, string _unitpcs, Int32 _bomitemid)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            _ttqty = Convert.ToDecimal(_ORDERQTY1) * _consuption;
            _ttqty = _ttqty * totalexces;

            if (_size == null) { _size = "0"; }



            if (_unitpcs.ToUpper() == "MTR")
            {


                _ttqty = decimal.Round(_ttqty);
            }
            if (_unitpcs.ToUpper() == "YARD")
            {


                _ttqty = (Convert.ToDecimal(_ttqty)) / Convert.ToDecimal(0.9144); //MTR TO YARD
                _ttqty = decimal.Round(_ttqty, 2);
                _ttqty = decimal.Round(_ttqty);
            }

            return _ttqty;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext CONEXT = new erpdbDataContext();

            BAL_booking bl = new BAL_booking();
            //DataTable dt = new DataTable();
            //decimal _actualqty = decimal.Zero;
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt1 = bl.getlpoitemidbylponoandetfnoandcolor_bomlist("getlpoitemidbylponoandetfnoandcolor");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    //getstocklistbylponoandetfnoandcolor
                    dt2 = bl.getstocklistbylponoandetfnoandcolor_bomlist("getstocklistbylponoandetfnoandcolor", Convert.ToInt32(dt1.Rows[i]["lpono"].ToString()), dt1.Rows[i]["etfno"].ToString(), dt1.Rows[i]["color"].ToString());

                    for (int i1 = 0; i1 < dt2.Rows.Count; i1++)
                    {
                        dt3 = bl.updatelpoitemid("updatelpoitemidbystockid", Convert.ToInt32(dt2.Rows[i1]["lpono"].ToString()), dt2.Rows[i1]["etfno"].ToString(), dt2.Rows[i1]["color"].ToString(), Convert.ToInt32(dt1.Rows[i]["lpoitemid"].ToString()));

                    }
                }
            }

            //if (dt1.Rows.Count > 0)
            //{
            //    for (int j = 0; j < dt1.Rows.Count; j++)
            //    {
            //        var GETBOMITEMID = (from x in CONEXT.createbomdetails
            //                            where x.bomitemid == Convert.ToInt32(dt1.Rows[j]["bomitemid"].ToString())
            //                            select x).ToList();

            //        if (GETBOMITEMID.Count() > 0)
            //        {
            //            foreach (App_Code.createbomdetail c in GETBOMITEMID)
            //            {
            //                c.reserveqty = Convert.ToInt32(dt1.Rows[j]["reserveqty"].ToString());
            //                CONEXT.SubmitChanges();

            //            }

            //        }
            //    }
            //}

            //for (int jm = 1000; jm < 1415; jm++)
            //{

            //BAL_booking bl = new BAL_booking();
            //DataTable dt = new DataTable();
            //decimal _actualqty = decimal.Zero;
            //DataTable dt1 = new DataTable();
            //dt = bl.UPDATEALLCOLORWISEQTY("UPDATEALLCOLORWISEQTY");

            //for (int j = 0; j < dt.Rows.Count; j++)
            //{
            //    _actualqty = Calculate_totalqty1(Convert.ToDecimal(dt.Rows[j]["CONSUPTION"].ToString()), Convert.ToDecimal(dt.Rows[j]["EXCESS"].ToString()), Convert.ToInt32(dt.Rows[j]["TTLQTY"].ToString()), (dt.Rows[j]["size"].ToString()), (dt.Rows[j]["unitinqty"].ToString()), Convert.ToInt32(dt.Rows[j]["bomitemid"].ToString()));
            //    _actualqty = decimal.Round(_actualqty);
            //    dt1 = bl.UPDATEREQUIREDQTYBYBOMITEMID("UPDATEREQUIREDQTYBYBOMITEMID", _actualqty, Convert.ToInt32(dt.Rows[j]["bomitemid"].ToString()));
            //}

            // end of allcolor update

            //var GETALL = (from x in CONEXT.styleorderitemdetails
            //              where x.styleorderid == Convert.ToInt32(1647)
            //              select x).ToList();
            //if (GETALL.Count() > 0)
            //{
            //    for (int i = 0; i < GETALL.Count(); i++)
            //    {
            //        var getitemdetails = (from x in CONEXT.createbomdetails
            //                              where x.styleorderitemid == Convert.ToInt32(GETALL[i].styleorderitemid.ToString())
            //                              select x).ToList();

            //        if (getitemdetails.Count() > 0)
            //        {
            //            for (int j = 0; j < getitemdetails.Count(); j++)
            //            {
            //                decimal _EXCESS = decimal.Zero;
            //                decimal _CONS = decimal.Zero;
            //                string _unitinqy = string.Empty;
            //                string _size = string.Empty;

            //                Int32 _OQTY = 0;
            //                if (getitemdetails[j].excess != "")
            //                {
            //                    _EXCESS = Convert.ToDecimal(getitemdetails[j].excess);
            //                }
            //                if (getitemdetails[j].consuption != "")
            //                {
            //                    _CONS = Convert.ToDecimal(getitemdetails[j].consuption);
            //                }
            //                if (getitemdetails[j].unitinqty == null)
            //                {
            //                    _unitinqy = "0";
            //                }
            //                else
            //                {
            //                    _unitinqy = getitemdetails[j].unitinqty;
            //                }
            //                decimal _actualqty = decimal.Zero;

            //                if (getitemdetails[j].issizewise == "YES")
            //                {
            //                    if (getitemdetails[j].size != null)
            //                    {
            //                        _size = getitemdetails[j].size;
            //                    }
            //                    BAL_booking BAL = new BAL_booking();
            //                    DataTable DTS = new DataTable();
            //                    DTS = BAL.getwaisthitwiseanddeleverywise_waist_mixcrtn("UPDATESIZEBREAKDOWNSHEET", Convert.ToInt32(GETALL[i].styleorderitemid), _size);
            //                    if (DTS.Rows.Count > 0)
            //                    {
            //                        _OQTY = Convert.ToInt32(DTS.Rows[0][0].ToString());
            //                        _actualqty = Calculate_totalqty1(Convert.ToDecimal(_CONS), Convert.ToDecimal(_EXCESS), Convert.ToInt32(_OQTY), (_size), (_unitinqy), Convert.ToInt32(getitemdetails[j].bomitemid));
            //                        _actualqty = decimal.Round(_actualqty);
            //                    }
            //                }
            //                else if (getitemdetails[j].issizewise == "NO")
            //                {
            //                    if (getitemdetails[j].count != null)
            //                    {
            //                        _size = getitemdetails[j].count;
            //                    }

            //                    _OQTY = Convert.ToInt32(GETALL[i].orderqty);
            //                    _actualqty = Calculate_totalqty1(Convert.ToDecimal(_CONS), Convert.ToDecimal(_EXCESS), Convert.ToInt32(_OQTY), (_size), (_unitinqy), Convert.ToInt32(getitemdetails[j].bomitemid));
            //                    _actualqty = decimal.Round(_actualqty);


            //                }
            //                else if (getitemdetails[j].issizewise == null)
            //                {
            //                    if (getitemdetails[j].count != null)
            //                    {
            //                        _size = getitemdetails[j].count;
            //                    }

            //                    _OQTY = Convert.ToInt32(GETALL[i].orderqty);
            //                    _actualqty = Calculate_totalqty1(Convert.ToDecimal(_CONS), Convert.ToDecimal(_EXCESS), Convert.ToInt32(_OQTY), (_size), (_unitinqy), Convert.ToInt32(getitemdetails[j].bomitemid));
            //                    _actualqty = decimal.Round(_actualqty);


            //                }
            //                if (_unitinqy != "KGS")
            //                {
            //                    BAL_booking bl = new BAL_booking();
            //                    DataTable dt = new DataTable();
            //                    dt = bl.UPDATEREQUIREDQTYBYBOMITEMID("UPDATEREQUIREDQTYBYBOMITEMID", _actualqty, Convert.ToInt32(getitemdetails[j].bomitemid));
            //                }
            //                //var updatebomitemid = (from x in CONEXT.createbomdetails
            //                //                       where x.bomitemid == Convert.ToInt32(getitemdetails[j].bomitemid)
            //                //                       select x).ToList();

            //                //foreach (App_Code.createbomdetail c in updatebomitemid)
            //                //{
            //                //    c.totalrequiredqty = _actualqty;

            //                //    CONEXT.SubmitChanges();
            //                //}
            //            }
            //        }
            //    }
            //}
            ////}


            MessageBox.Show("updated");
        }

        private void button13_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GetPACKINGLIST("getgrvqtydetails111111");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    //decimal _grvqty = decimal.Zero;
                    //_grvqty = Convert.ToDecimal(dt.Rows[j]["acutalreceivedqty"].ToString());
                    Int32 _LPOITEMID = Convert.ToInt32(dt.Rows[j]["lpoitemid"].ToString());
                    var getitemid = (from x in context.createbomdetails
                                     where x.bomitemid == _LPOITEMID
                                     select new
                                     {
                                         x.itemid
                                     }).ToList();
                    if (getitemid.Count() > 0)
                    {
                        var itemup = (from x in context.trimsgoodsreceiveditemdetails
                                      where x.lpoitemid == _LPOITEMID
                                      select x).ToList();
                        if (itemup.Count() > 0)
                        {
                            foreach (App_Code.trimsgoodsreceiveditemdetail tm in itemup)
                            {
                                tm.itemid = Convert.ToInt32(getitemid[0].itemid);
                                context.SubmitChanges();
                            }
                        }

                    }

                    //bal = new BAL_booking();
                    //DataTable dt1 = new DataTable();
                    //dt1 = bal.updatervqtyupdate1("updatervqtyupdate1", Convert.ToInt32(dt.Rows[j]["lpoitemid"].ToString()), _grvqty);

                }
            }

            //var all = (from x in context.trimsgoodsreceiveditemdetails
            //           where x.stockstatus != "FORCAST BOOKING" && x.lpoitemid >= 64846
            //           select x).ToList();
            //if (all.Count() > 0)
            //{
            //    for (int i = 0; i < all.Count(); i++)
            //    {
            //        var bomitemid = (from x in context.createbomdetails
            //                         where x.bomitemid == all[i].lpoitemid
            //                         select x).ToList();
            //        if (bomitemid.Count() > 0)
            //        {
            //            foreach (App_Code.createbomdetail c in bomitemid)
            //            {
            //                c.grvqty = c.grvqty + Convert.ToInt32(all[i].acutalreceivedqty);
            //                context.SubmitChanges();

            //            }
            //        }
            //    }
            //}

        }

        private void button14_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext CONEXT = new erpdbDataContext();

            //for (int jm = 1000; jm < 1503; jm++)
            //{
            var getid = (from x in CONEXT.createbomdetails
                         where x.styleorderid == 1425
                         select x).ToList();
            if (getid.Count() > 0)
            {
                for (int i = 0; i < getid.Count(); i++)
                {
                    var getitemdetails = (from x in CONEXT.createbomdetails
                                          join x2 in CONEXT.trimssubcategorydetails
                                          on x.trimssubcategoryid equals x2.trimssubcategoryid
                                          where (x.styleorderid == getid[i].styleorderid) && (x2.trimscategoryid == 1)
                                          select x).ToList();

                    if (getitemdetails.Count() > 0)
                    {
                        for (int j = 0; j < getitemdetails.Count(); j++)
                        {
                            decimal _EXCESS = decimal.Zero;
                            decimal _CONS = decimal.Zero;
                            string _unitinqy = string.Empty;
                            string _size = string.Empty;

                            Int32 _OQTY = 0;
                            if (getitemdetails[j].excess != "")
                            {
                                _EXCESS = Convert.ToDecimal(getitemdetails[j].excess);
                            }
                            if (getitemdetails[j].consuption != "")
                            {
                                _CONS = Convert.ToDecimal(getitemdetails[j].consuption);
                            }
                            if (getitemdetails[j].unitinqty == null)
                            {
                                _unitinqy = "0";
                            }
                            else
                            {
                                _unitinqy = getitemdetails[j].unitinqty;
                            }
                            decimal _actualqty = decimal.Zero;


                            _OQTY = Convert.ToInt32(getitemdetails[j].orderqty);
                            _actualqty = Calculate_totalqty11(Convert.ToDecimal(_CONS), Convert.ToDecimal(_EXCESS), Convert.ToInt32(_OQTY), "", (_unitinqy), Convert.ToInt32(getitemdetails[j].bomitemid));
                            _actualqty = decimal.Round(_actualqty);

                            BAL_booking bl = new BAL_booking();
                            DataTable dt = new DataTable();
                            dt = bl.UPDATEREQUIREDQTYBYBOMITEMID("UPDATEREQUIREDQTYBYBOMITEMID", _actualqty, Convert.ToInt32(getitemdetails[j].bomitemid));


                        }
                    }
                }
            }
            //}

        }

        private void button15_Click(object sender, EventArgs e)
        {
            SqlConnection conn;
            conn = new SqlConnection(@"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro");


            SqlConnection conn1;
            conn1 = new SqlConnection(@"Data Source=SOHEL-PC\SQLEXPRESS;Initial Catalog=newtemp;Persist Security Info=True;User ID=euro;Password=euro");

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            conn.Open();

            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            conn1.Open();
            Int32 _HITID = 0;
            SqlCommand cmd1 = new SqlCommand("SELECT * FROM emtitemstockissueddetails WHERE MDANUMBER='880309775'", conn1);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd1);
            da.Fill(dt);
            App_Code.erpdbDataContext context = new erpdbDataContext();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                emtitemstockissueddetail ISSUED = new emtitemstockissueddetail()
                {
                    actualdcdate = Convert.ToDateTime(dt.Rows[i]["actualdcdate"].ToString()),
                    Addpcs = Convert.ToInt32(dt.Rows[i]["Addpcs"].ToString()),
                    bookeddate = Convert.ToDateTime(dt.Rows[i]["bookeddate"].ToString()),
                    danno = Convert.ToInt32(dt.Rows[i]["danno"].ToString()),
                    datetime = Convert.ToDateTime(dt.Rows[i]["datetime"].ToString()),
                    emtbookno = Convert.ToInt32(dt.Rows[i]["emtbookno"].ToString()),
                    emtitemlist = Convert.ToInt32(dt.Rows[i]["emtitemlist"].ToString()),
                    isactive = true,
                    issuedpackqty = Convert.ToInt32(dt.Rows[i]["issuedpackqty"].ToString()),
                    issuedqty = Convert.ToInt32(dt.Rows[i]["issuedqty"].ToString()),
                    istminvoicegenerated = true,
                    mdanumber = dt.Rows[i]["mdanumber"].ToString(),
                    regid = 98,
                    status = "CLOSED",
                    tminvoice = Convert.ToInt32(dt.Rows[i]["tminvoice"].ToString()),

                };
                context.emtitemstockissueddetails.InsertOnSubmit(ISSUED);
                context.SubmitChanges();
            }



        }

        private void UPDATE_LINEUP(string _pono)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dtweekend = new DataTable();
            dtweekend = null;
            DataTable DTFIRSTANDLAST = new DataTable();
            DTFIRSTANDLAST = null;
            var getdetails = (from x in context.styleorderitemdetails
                              where x.styleorderid > 0 && x.buyerenquiryid > 100
                              select new
                              {
                                  x.plandate,
                                  x.styleorderitemid,
                              }).ToList();

            if (getdetails.Count() > 0)
            {
                for (int i = 0; i < getdetails.Count(); i++)
                {
                    if (getdetails[i].plandate != null)
                    {
                        DTFIRSTANDLAST = bal.getstartdate_month("GETFRISTANDLASTDATEOFMONTH", Convert.ToDateTime(getdetails[i].plandate));

                        Int32 _poid = 0;
                        string _month = GETMONTHS(Convert.ToDateTime(getdetails[i].plandate).Month.ToString());
                        Int32 _Day = Convert.ToInt32((Convert.ToDateTime(getdetails[i].plandate).Day.ToString()));
                        _poid = Convert.ToInt32(getdetails[i].styleorderitemid);

                        var checkmonth = (from x in context.productionweekenddetails
                                          where x.month1 == _month
                                          select x).ToList();
                        if (checkmonth.Count() == 0)
                        {
                            dtweekend = bal.GETMONTHOFWEEKLIST("GETMONTHOFWEEKLIST", (DTFIRSTANDLAST.Rows[0]["FIRST"].ToString()), (DTFIRSTANDLAST.Rows[0]["LAST"].ToString()));

                            for (int j = 0; j < dtweekend.Rows.Count; j++)
                            {
                                App_Code.productionweekenddetail pw = new productionweekenddetail()
                                {
                                    month1 = _month,
                                    datetime = DateTime.Now,
                                    isactive = true,
                                    startingdate = dtweekend.Rows[j]["SATURDAY"].ToString(),
                                    endingdate = dtweekend.Rows[j]["THURSDAY"].ToString(),
                                    weekno = Convert.ToInt32(dtweekend.Rows[j]["WEEK NO"].ToString()),
                                    regid = Common.UserID,

                                };
                                context.productionweekenddetails.InsertOnSubmit(pw);
                                context.SubmitChanges();

                                for (int j1 = Convert.ToInt32(dtweekend.Rows[j]["Start_Day"].ToString()); j1 < Convert.ToInt32(dtweekend.Rows[j]["End_Day"].ToString()); j1++)
                                {
                                    App_Code.PRODUCTIONWEEKLYDAYSLIST PWDAY = new PRODUCTIONWEEKLYDAYSLIST()
                                    {
                                        DATETIME = DateTime.Now,
                                        REGID = Common.UserID,
                                        DAYS = j1,
                                        WID = pw.WID,
                                        month = _month,

                                    };
                                    context.PRODUCTIONWEEKLYDAYSLISTs.InsertOnSubmit(PWDAY);
                                    context.SubmitChanges();
                                }
                                //updateweekid(_poid, pw.WID);
                            }

                            var getweekid = (from x in context.PRODUCTIONWEEKLYDAYSLISTs
                                             where x.DAYS == _Day && x.month == _month
                                             select new
                                             {
                                                 x.WID,
                                             }).ToList();
                            if (getweekid.Count() > 0)
                            {
                                updateweekid(_poid, Convert.ToInt32(getweekid[0].WID));
                            }

                        }
                        else
                        {

                            //Int32 _poid = 0;
                            //string _month = GETMONTHS(Convert.ToDateTime(getdetails[i].plandate).Month.ToString());
                            //Int32 _Day = GETMONTHS(Convert.ToDateTime(getdetails[i].plandate).Day.ToString());
                            //_poid = Convert.ToInt32(getdetails[i].poid);

                            var getweekid = (from x in context.PRODUCTIONWEEKLYDAYSLISTs
                                             where x.DAYS == _Day && x.month == _month
                                             select new
                                             {
                                                 x.WID,
                                             }).ToList();
                            if (getweekid.Count() > 0)
                            {
                                updateweekid(_poid, Convert.ToInt32(getweekid[0].WID));
                            }
                        }

                    }
                }
            }

        }

        private void button16_Click(object sender, EventArgs e)
        {
            //UPDATE_LINEUP();

            UPDATE_LINEUP_gmt();
            App_Code.erpdbDataContext context = new erpdbDataContext();

            //bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = balacc.checklist_pomislist1111("updateshipmodebypoid");

            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    Int32 _poid = Convert.ToInt32(dt.Rows[i]["poid"].ToString());
            //    string _updateshipmode = dt.Rows[i]["shipby"].ToString().ToUpper();

            //    balacc.checklist_pomislist11111("updateshipmodebypoid1", _updateshipmode, _poid);

            //}

            //var getlpodetails = (from x in context.trimsorderitemdetails
            //                     where x.lpono == 191
            //                     select x).ToList();
            //if (getlpodetails.Count() > 0)
            //{
            //    for (int i = 0; i < 1; i++)
            //    {
            //        createbomdetail c = new createbomdetail()
            //        {
            //            styleorderitemid = getlpodetails[i].bookitemid,
            //            color = getlpodetails[i].color,
            //            composition = getlpodetails[i].composition,
            //            consuption = getlpodetails[i].usageperpc.ToString(),
            //            currencyid = getlpodetails[i].currencyid,
            //            currencynam = getlpodetails[i].currencyname,
            //            date = getlpodetails[i].date,
            //            gender = getlpodetails[i].gender,
            //            excess = getlpodetails[i].excess.ToString(),
            //            isallcolor = "NO",
            //            ISDYING = "NO",
            //            issizewise = "NO",
            //            shadereference = getlpodetails[i].shadereferenceno,
            //            reserveqty = getlpodetails[i].RESERVEQTY,
            //            reserveid = 0,
            //            regid = getlpodetails[i].regid,
            //            lpono = getlpodetails[i].lpono.ToString(),
            //            totalqty = getlpodetails[i].moq,
            //            totalrequiredqty = getlpodetails[i].moq,
            //            totaltrimsamt = getlpodetails[i].totalamt,
            //            trimssubcategoryid = getlpodetails[i].trimssubcategoryid,
            //            trimsunitprice = getlpodetails[i].unitinprice,
            //            unitinqty = getlpodetails[i].unitinqty,
            //            totalaed = getlpodetails[i].totalaedamt,
            //            size = getlpodetails[i].size,
            //            status = getlpodetails[i].status,
            //            itemreferencename = getlpodetails[i].itemreferenceno,
            //            itemname = getlpodetails[i].subcategoryname,
            //            isjoborder = "NO",
            //            itemid = 0,
            //            iscommonitem = "NO",
            //            styleorderid = 138,
            //            orderqty = 532,

            //        };
            //        context.createbomdetails.InsertOnSubmit(c);
            //        context.SubmitChanges();
            //    }
            //}

            //App_Code.erpdbDataContext context = new erpdbDataContext();
            //var GETPONO = (from x in context.generatepos
            //               select x).ToList();
            //for (int j = 0; j < GETPONO.Count(); j++)
            //{
            //    UPDATE_LINEUP(GETPONO[j].pono.Trim());
            //}
            //UPDATE_LINEUP();
            //App_Code.erpdbDataContext context = new erpdbDataContext();
            //var gethitid = (from x in context.poplandetails
            //                select x).ToList();
            //if (gethitid.Count() > 0)
            //{
            //    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //    DataTable dt = new DataTable(); dt = null;

            //    for (Int32 k = 0; k < gethitid.Count(); k++)
            //    {
            //        dt = balacc.gethitwisettlqtybreakdownshet("gethitwisettlqtybreakdownshet", Convert.ToInt32(gethitid[k].hitid.ToString()));
            //        if (dt.Rows[0][0].ToString() != "")
            //        {
            //            balacc.updateqtybyhitid1("updateqtybyhitid1", Convert.ToInt32(gethitid[k].hitid.ToString()), Convert.ToInt32(dt.Rows[0][0].ToString()));
            //        }
            //        else
            //        {
            //            dt = null;
            //            dt = balacc.gethitwisettlqtybreakdownshet("gethitwisettlqty", Convert.ToInt32(gethitid[k].hitid.ToString()));
            //            if (dt.Rows[0][0].ToString() != "")
            //            {
            //                balacc.updateqtybyhitid1("updateqtybyhitid1", Convert.ToInt32(gethitid[k].hitid.ToString()), Convert.ToInt32(dt.Rows[0][0].ToString()));
            //            }
            //        }
            //    }
            //}
        }
    }
}
