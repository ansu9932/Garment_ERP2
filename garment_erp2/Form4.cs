using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.SUMMARYREPORT("physicalqtylist_TEMP");
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                App_Code.temp_fabricstocklist fs = new garment_erp2.App_Code.temp_fabricstocklist()
                {
                    color = dt.Rows[j]["color"].ToString(),
                    ETFNO = dt.Rows[j]["etfno"].ToString(),
                    mainstockqty = decimal.Zero,
                    physicalqty = Convert.ToDecimal(dt.Rows[j]["physicalqty"].ToString()),
                    reserveqty = decimal.Zero,
                    totalrolls = Convert.ToInt32(dt.Rows[j]["total"].ToString()),
                    totalrolls1 = 0,
                };
                context.temp_fabricstocklists.InsertOnSubmit(fs);
                context.SubmitChanges();
            }
            MessageBox.Show("data updated");

        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.SUMMARYREPORT("mainstock");
            DataTable dt1 = new DataTable();
            dt1 = null;

            for (int j = 0; j < dt.Rows.Count; j++)
            {
                var ALL = (from x in context.temp_fabricstocklists
                           where x.ETFNO == dt.Rows[j]["etfno"].ToString() && x.color == dt.Rows[j]["color"].ToString()
                           select x).ToList();
                if (ALL.Count() > 0)
                {
                    foreach (App_Code.temp_fabricstocklist tmp in ALL)
                    {
                        tmp.mainstockqty = Convert.ToDecimal(dt.Rows[j]["qty"].ToString());
                        tmp.totalrolls1 = Convert.ToInt32(dt.Rows[j]["noofrolls"].ToString());
                        context.SubmitChanges();
                    }
                }

            }
            MessageBox.Show("data updated");

        }

        private void button3_Click(object sender, EventArgs e)
        {

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.SUMMARYREPORT("reserveqtylist");
            DataTable dt1 = new DataTable();
            dt1 = null;

            for (int j = 0; j < dt.Rows.Count; j++)
            {
                var ALL = (from x in context.temp_fabricstocklists
                           where x.ETFNO == dt.Rows[j]["etfno"].ToString() && x.color == dt.Rows[j]["color"].ToString()
                           select x).ToList();
                if (ALL.Count() > 0)
                {
                    foreach (App_Code.temp_fabricstocklist tmp in ALL)
                    {
                        tmp.reserveqty = Convert.ToDecimal(dt.Rows[j]["RESERVEQTY"].ToString());
                        context.SubmitChanges();
                    }
                }

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.SUMMARYREPORT("physicalqtylist");
            DataTable dt1 = new DataTable();
            dt1 = null;

            for (int j = 0; j < dt.Rows.Count; j++)
            {
                if (dt.Rows.Count > 0)
                {
                    dt1 = bal.SUMMARYREPORT2("updatefabrichistryrep", dt.Rows[j]["etfno"].ToString().Trim(), dt.Rows[j]["color"].ToString().Trim());

                    if (dt1.Rows.Count > 0)
                    {
                        var ALL = (from x in context.fabricetfhistryreports
                                   where x.etfhistryid == Convert.ToInt32(dt1.Rows[0]["etfhistryid"].ToString())

                                   select x).ToList();

                        if (ALL.Count() > 0)
                        {
                            if (dt1.Rows.Count > 0 && dt1 != null)
                            {
                                foreach (App_Code.fabricetfhistryreport tmp in ALL)
                                {
                                    tmp.balanceqty = Convert.ToDecimal(dt.Rows[0]["physicalqty"].ToString());
                                    tmp.totalrolls = Convert.ToInt32(dt.Rows[0]["total"].ToString());
                                    context.SubmitChanges();
                                }
                            }
                        }
                    }
                }
            }
            MessageBox.Show("updated");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            var all = (from x in context.fabricreservefromstockbymerches
                       select x).ToList();

            for (int j = 0; j < all.Count(); j++)
            {
                var getexfacdate = (from x in context.generatepos
                                    where x.pono == all[j].pono.Trim()
                                    select new
                                    {
                                        x.garmentdeleverdate,
                                    }).ToList();
                if (getexfacdate.Count() > 0)
                {
                    var all1 = (from x in context.fabricreservefromstockbymerches
                                where x.pono == all[j].pono.Trim()
                                select x).ToList();

                    if (all1.Count() > 0)
                    {
                        foreach (App_Code.fabricreservefromstockbymerch tmp in all1)
                        {
                            tmp.garmentdeleverdate = getexfacdate[0].garmentdeleverdate.Trim();
                            context.SubmitChanges();
                        }
                    }
                }



            }
            MessageBox.Show("updated");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("FABRICINWORD");
            decimal _balqty = decimal.Zero;
            DataTable chkdtetfhis = new DataTable();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var update = (from x in context.fabricitemavailablestocklists
                              where x.etfno == dt.Rows[i]["etfno"].ToString() && x.color == dt.Rows[i]["color"].ToString()
                              select x).ToList();
                if (update.Count() > 0)
                {
                    foreach (App_Code.fabricitemavailablestocklist a in update)
                    {
                        a.physicalqty = update[0].physicalqty;
                        context.SubmitChanges();
                    }
                }

            }
            MessageBox.Show("updated");
        }

        private void button5_Click(object sender, EventArgs e)
        {


            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.IU_cuttingdept11("updatesummaryreserveqty");
            DataTable dt1 = new DataTable();
            dt1 = null;

            for (int j = 0; j < dt.Rows.Count; j++)
            {
                var update = (from x in context.fabricitemavailablestocklists
                              where x.etfno == dt.Rows[j]["etfno"].ToString() && x.color == dt.Rows[j]["color"].ToString()
                              select x).ToList();
                if (update.Count() > 0)
                {
                    foreach (App_Code.fabricitemavailablestocklist fs in update)
                    {
                        fs.reserveqty = Convert.ToInt32(dt.Rows[j]["RESERVEQTY"].ToString());
                        context.SubmitChanges();
                    }
                }
            }
            MessageBox.Show("updated");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //gvpowiseqty.DataSource = null;
            dt = bal.IU_cuttingdept11("getcutpcsforpo");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    var gethitwisepo = (from x in context.poplandetails
                                        where x.hitid == Convert.ToInt32(dt.Rows[i]["hitid"].ToString())
                                        select x).ToList();
                    if (gethitwisepo.Count() > 0)
                    {
                        foreach (App_Code.poplandetail pm in gethitwisepo)
                        {
                            pm.totalcutpcs = Convert.ToInt32(dt.Rows[i]["Total CUT QTY"].ToString());
                            context.SubmitChanges();
                        }
                    }
                }


                //gvpowiseqty.DataSource = dt;

                //DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
                //DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
                //DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();
                //DataGridViewTextBoxColumn col4 = new DataGridViewTextBoxColumn();
                //col1.HeaderText = "GRADE A";
                //col2.HeaderText = "GRADE B";
                //col3.HeaderText = "GRADE C";
                //col4.HeaderText = "BALANCE MISSING";

                //gvpowiseqty.Columns.AddRange(new DataGridViewColumn[] { col1, col2, col3, col4 });

            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var get = (from x in context.breakdownsheets
                       select x).ToList();
            if (get.Count() > 0)
            {
                for (int i = 0; i < get.Count(); i++)
                {
                    var gethitwisepo = (from x in context.poplandetails
                                        where x.hitid == Convert.ToInt32(get[i].hitid)
                                        select x).ToList();
                    if (gethitwisepo.Count() > 0)
                    {
                        foreach (App_Code.poplandetail pm in gethitwisepo)
                        {
                            pm.postatus = "ISSUED";
                            context.SubmitChanges();
                        }

                    }
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.SUMMARYREPORT("tempissuedqty");
            DataTable dt1 = new DataTable();
            dt1 = null;

            for (int j = 0; j < dt.Rows.Count; j++)
            {
                var ALL = (from x in context.temp_fabricstocklists
                           where x.ETFNO == dt.Rows[j]["etfno"].ToString() && x.color == dt.Rows[j]["color"].ToString()
                           select x).ToList();
                if (ALL.Count() > 0)
                {
                    foreach (App_Code.temp_fabricstocklist tmp in ALL)
                    {
                        tmp.issuedqty = Convert.ToDecimal(dt.Rows[j]["ISSUEDQTY"].ToString());
                        context.SubmitChanges();
                    }
                }

            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.SUMMARYREPORT("groupbylpowise");
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                var getpklist = (from x in context.packinglistuploadeddetails
                                 where x.etfno == dt.Rows[j]["etfno"].ToString() && x.color == dt.Rows[j]["color"].ToString() && x.lpono == Convert.ToInt32(dt.Rows[j]["lpono"].ToString())
                                 select x).ToList();
                if (getpklist.Count() > 0)
                {
                    var getsupplierid = (from x in context.fabricpurchaseorderlists
                                         where x.lpono == Convert.ToInt32(dt.Rows[j]["lpono"].ToString())
                                         select x).ToList();

                    foreach (App_Code.packinglistuploadeddetail pk in getpklist)
                    {
                        //pk.unitprice = Convert.ToDecimal(dt.Rows[j]["inusedunitprice"].ToString());
                        pk.supplierid = Convert.ToInt32(getsupplierid[0].supplierid);
                        context.SubmitChanges();

                    }
                }
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.SUMMARYREPORT("physicalqtylist");
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                var ALL = (from x in context.fabricitemavailablestocklists
                           where x.etfno == dt.Rows[j]["etfno"].ToString() && x.color == dt.Rows[j]["color"].ToString()
                           select x).ToList();
                if (ALL.Count() > 0)
                {
                    foreach (App_Code.fabricitemavailablestocklist tmp in ALL)
                    {
                        tmp.physicalqty = Convert.ToDecimal(dt.Rows[j]["physicalqty"].ToString());
                        context.SubmitChanges();
                    }
                }
            }

            dt = null;
            dt = bal.SUMMARYREPORT("reserveqtylist");
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                var ALL = (from x in context.fabricitemavailablestocklists
                           where x.etfno == dt.Rows[j]["etfno"].ToString() && x.color == dt.Rows[j]["color"].ToString()
                           select x).ToList();
                if (ALL.Count() > 0)
                {
                    foreach (App_Code.fabricitemavailablestocklist tmp in ALL)
                    {
                        tmp.reserveqty = Convert.ToDecimal(dt.Rows[j]["RESERVEQTY"].ToString());
                        context.SubmitChanges();
                    }
                }
            }


            dt = null;
            dt = bal.SUMMARYREPORT("ontheway_summary1");
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                var ALL = (from x in context.fabricitemavailablestocklists
                           where x.etfno == dt.Rows[j]["etfno"].ToString() && x.color == dt.Rows[j]["color"].ToString()
                           select x).ToList();
                if (ALL.Count() > 0)
                {
                    foreach (App_Code.fabricitemavailablestocklist tmp in ALL)
                    {
                        tmp.onthewayqty = Convert.ToDecimal(dt.Rows[j]["qty"].ToString());
                        context.SubmitChanges();
                    }
                }
            }


        }

        private void button14_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            var updateid1 = (from x1 in context.styleorderitemdetails
                             select x1).ToList();

            if (updateid1.Count() > 0)
            {
                for (int x111 = 0; x111 < updateid1.Count(); x111++)
                {

                    var GETPONO = (from x in context.poplandetails
                                   join x2 in context.generatepos
                                   on x.hitid equals x2.hitid
                                   where x.isactive == true && x.bookitemid == updateid1[x111].styleorderitemid
                                   select new
                                   {
                                       x2.pono,
                                       x.bookitemid,
                                   }).ToList();
                    if (GETPONO.Count() > 0)
                    {

                        for (int x1 = 0; x1 < GETPONO.Count(); x1++)
                        {
                            var updateid = (from x11 in context.styleorderitemdetails
                                            where x11.styleorderitemid == GETPONO[x1].bookitemid
                                            select x11).ToList();
                            if (updateid.Count() > 0)
                            {
                                foreach (App_Code.styleorderitemdetail sm in updateid)
                                {
                                    sm.pono = GETPONO[x1].pono.Trim();
                                    context.SubmitChanges();
                                }
                            }
                        }
                    }
                }
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            var updateid1 = (from x1 in context.poissueddetails
                             select x1).ToList();

            if (updateid1.Count() > 0)
            {
                for (int x111 = 0; x111 < updateid1.Count(); x111++)
                {

                    var GETPONO = (from x in context.packinglistuploadeddetails
                                   where x.codex == updateid1[x111].codex
                                   select x).ToList();
                    if (GETPONO.Count() > 0)
                    {
                        foreach (App_Code.packinglistuploadeddetail sm in GETPONO)
                        {
                            sm.isrollissued = true;
                            context.SubmitChanges();
                        }
                    }
                }
            }




        }

        private void button17_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.SUMMARYREPORT("physicalqtylist_TEMP_HISTRY");
            for (int j = 0; j < dt.Rows.Count; j++)
            {



                App_Code.temp_fabricetfhistryreport fs = new garment_erp2.App_Code.temp_fabricetfhistryreport()
                {
                    color = dt.Rows[j]["color"].ToString(),
                    etfno = dt.Rows[j]["etfno"].ToString(),
                    factoryname = dt.Rows[j]["factoryname"].ToString(),
                    inhousedate = (dt.Rows[j]["datetime"].ToString()),
                    inhouseqty = dt.Rows[j]["physicalqty"].ToString(),
                    issuedqty = "",
                    lpono = (dt.Rows[j]["lpono"].ToString()),
                    pono = "",


                };
                context.temp_fabricetfhistryreports.InsertOnSubmit(fs);
                context.SubmitChanges();
            }
            dt = null;
            dt = bal.SUMMARYREPORT("POISSUED_TEMP_HISTRY");
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                App_Code.temp_fabricetfhistryreport fs = new garment_erp2.App_Code.temp_fabricetfhistryreport()
                {
                    color = dt.Rows[j]["color"].ToString(),
                    etfno = dt.Rows[j]["etfno"].ToString(),
                    factoryname = dt.Rows[j]["factoryname"].ToString(),
                    issuedqty = dt.Rows[j]["OUT WORD"].ToString(),
                    pono = dt.Rows[j]["pono"].ToString(),
                    lpono = dt.Rows[j]["lpono"].ToString(),
                    inhousedate = (dt.Rows[j]["Date"].ToString()),


                };
                context.temp_fabricetfhistryreports.InsertOnSubmit(fs);
                context.SubmitChanges();
            }

            MessageBox.Show("data updated");

        }

        private void button18_Click(object sender, EventArgs e)
        {

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            var all = (from x in context.fabricpurchaseitemorderlists
                       select x).ToList();
            if (all.Count() > 0)
            {
                for (int j = 0; j < all.Count(); j++)
                {
                    var getupdate = (from x in context.fabricpurchaseitemorderlists
                                     where x.lpoitemid == Convert.ToInt32(all[j].lpoitemid)
                                     select x).ToList();

                    if (getupdate.Count() > 0)
                    {
                        foreach (App_Code.fabricpurchaseitemorderlist fm in getupdate)
                        {
                            fm.vesselsailingdate = Convert.ToString(Convert.ToDateTime(getupdate[0].vesselsailingdate).ToString("dd/MMM/yyyy"));
                            context.SubmitChanges();
                        }
                    }
                }
            }
            MessageBox.Show("data updated");
        }

        private void button19_Click(object sender, EventArgs e)
        {

        }

        private void button20_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var all = (from x in context.sampleplanningcharts
            //           select x).ToList();
            //if (all.Count() > 0)
            //{
            //    for (int i = 0; i < all.Count(); i++)
            //    {
            //        var getsampleid = (from x in context.sampleplanningitemcharts
            //                           where x.id == Convert.ToInt32(all[i].ID)
            //                           select x).ToList();
            //        for (int i1 = 0; i1 < getsampleid.Count(); i1++)
            //        {
            //            var get = (from x in context.sampleplanrequests
            //                       where x.sampleid == Convert.ToInt32(getsampleid[i1].sampleid)
            //                       select x).ToList();
            //            if (get.Count() > 0)
            //            {
            //                foreach (App_Code.sampleplanrequest sm in get)
            //                {
            //                    sm.baseontype = all[i].basedontype.Trim().ToUpper();
            //                    context.SubmitChanges();
            //                }
            //            }

            //        }

            //    }
            //}
            //MessageBox.Show("updated");
        }

        private void button21_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var getall = (from x in context.cuttingmakerdetails
            //              select x).ToList();
            //if (getall.Count() > 0)
            //{
            //    for (int i = 0; i < getall.Count(); i++)
            //    {
            //        var update = (from x in context.sampleplanrequests
            //                      where x.sampleid == Convert.ToInt32(getall[i].sampleid)
            //                      select x).ToList();
            //        if (update.Count() > 0)
            //        {
            //            foreach (App_Code.sampleplanrequest sm in update)
            //            {
            //                sm.cuttingAintodate = Convert.ToDateTime(Convert.ToDateTime(getall[i].intodate).ToString("dd/MMM/yyyy"));
            //                sm.cuttingAsendtodate = Convert.ToDateTime(Convert.ToDateTime(getall[i].sendtodate).ToString("dd/MMM/yyyy"));

            //                sm.cuttingBintodate = Convert.ToDateTime(getall[i].intodate);
            //                sm.cuttingBsendtodate = Convert.ToDateTime(getall[i].sendtodate);

            //                context.SubmitChanges();
            //            }
            //        }
            //    }
            //}
        }

        private void button22_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.samplemakerdetails
                          select x).ToList();
            if (getall.Count() > 0)
            {
                for (int i = 0; i < getall.Count(); i++)
                {
                    var update = (from x in context.sampleplanrequests
                                  where x.sampleid == Convert.ToInt32(getall[i].sampleid)
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.sampleplanrequest sm in update)
                        {
                            sm.samplemakerintodate = Convert.ToDateTime(Convert.ToDateTime(getall[i].intodate).ToString("dd/MMM/yyyy"));
                            sm.samplemakersendtodate = Convert.ToDateTime(Convert.ToDateTime(getall[i].sendtodate).ToString("dd/MMM/yyyy"));
                            context.SubmitChanges();
                        }
                    }
                }
            }
        }

        private void button23_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.finishingdetails
                          select x).ToList();
            if (getall.Count() > 0)
            {
                for (int i = 0; i < getall.Count(); i++)
                {
                    var update = (from x in context.sampleplanrequests
                                  where x.sampleid == Convert.ToInt32(getall[i].sampleid)
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.sampleplanrequest sm in update)
                        {
                            sm.finishingmakerintodate = Convert.ToDateTime(Convert.ToDateTime(getall[i].intodate).ToString("dd/MMM/yyyy"));
                            sm.finishingmakersendtodate = Convert.ToDateTime(Convert.ToDateTime(getall[i].sendtodate).ToString("dd/MMM/yyyy"));
                            context.SubmitChanges();
                        }
                    }
                }
            }
        }

        private void button24_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.auditingmakerdetails
                          select x).ToList();
            if (getall.Count() > 0)
            {
                for (int i = 0; i < getall.Count(); i++)
                {
                    var update = (from x in context.sampleplanrequests
                                  where x.sampleid == Convert.ToInt32(getall[i].sampleid)
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.sampleplanrequest sm in update)
                        {
                            sm.auditmakerintodate = Convert.ToDateTime(Convert.ToDateTime(getall[i].intodate).ToString("dd/MMM/yyyy"));
                            sm.auditmakersendtodate = Convert.ToDateTime(Convert.ToDateTime(getall[i].sendtodate).ToString("dd/MMM/yyyy"));
                            context.SubmitChanges();
                        }
                    }
                }
            }
        }

        private void button25_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.washingdetails
                          select x).ToList();
            if (getall.Count() > 0)
            {
                for (int i = 0; i < getall.Count(); i++)
                {
                    var update = (from x in context.sampleplanrequests
                                  where x.sampleid == Convert.ToInt32(getall[i].sampleid)
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.sampleplanrequest sm in update)
                        {
                            sm.washingintodate = Convert.ToDateTime(Convert.ToDateTime(getall[i].intodate).ToString("dd/MMM/yyyy"));
                            sm.washingsendtodate = Convert.ToDateTime(Convert.ToDateTime(getall[i].sendtodate).ToString("dd/MMM/yyyy"));
                            context.SubmitChanges();
                        }
                    }
                }
            }
        }
    }
}
