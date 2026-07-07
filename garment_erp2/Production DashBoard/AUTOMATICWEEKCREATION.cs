using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.Production_DashBoard
{
    public partial class AUTOMATICWEEKCREATION : Form
    {
        public AUTOMATICWEEKCREATION()
        {
            InitializeComponent();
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
        private void UPDATE_LINEUP_gmt()
        {
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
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
                              where x.styleorderid >= 1000 && x.garmentdeleverydate != null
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
                                    App_Code.productionweekenddetails1 pw = new App_Code.productionweekenddetails1()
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
                                        App_Code.PRODUCTIONWEEKLYDAYSLIST1 PWDAY = new App_Code.PRODUCTIONWEEKLYDAYSLIST1()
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

        private void AUTOMATICWEEKCREATION_Load(object sender, EventArgs e)
        {
            UPDATE_LINEUP_gmt();
        }
    }
}
