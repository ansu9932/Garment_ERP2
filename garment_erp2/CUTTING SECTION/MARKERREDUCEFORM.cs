using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.CUTTING_SECTION
{
    public partial class MARKERREDUCEFORM : Form
    {
        public Int32 _PONO_REDUCE = 0;
        public string _REDUCELAYERNO = string.Empty;
        public string _REDUCECOLOR = string.Empty;
        public Int32 _REDUCE_RATION = 0;
        public Int32 _hitid = 0;
        public string _color = string.Empty;
        public Int32 _poid = 0;
        public MARKERREDUCEFORM()
        {
            InitializeComponent();
        }

        private void MARKERREDUCEFORM_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void gvposizesheet_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void deletedrowsselected()
        {
            if (this.gvposizesheet.SelectedRows.Count > 0)
            {
                gvposizesheet.Rows.RemoveAt(this.gvposizesheet.SelectedRows[0].Index);
            }
        }
        private void gvposizesheet_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Modifiers == System.Windows.Forms.Keys.Control)
            {
                switch (e.KeyCode)
                {
                    case System.Windows.Forms.Keys.D:
                        deletedrowsselected();
                        break;

                    case System.Windows.Forms.Keys.A:
                        gvposizesheet.Rows.Add();
                        break;
                }
            }
        }

        private void MARKERREDUCEFORM_Load(object sender, EventArgs e)
        {
            TXTPONO_REDUCE.Text = _PONO_REDUCE.ToString();
            LBLLAYERNO.Text = "LAYER NO :" + _REDUCELAYERNO.Trim().ToString();

        }
        public void UPDATECUTQTY()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            dt1 = bal.SUMMARYREPORT_getcutpcslayorder("gettotalcutqtybypowiseandhitid", TXTPONO_REDUCE.Text.Trim(), _hitid);
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    dt2 = bal.updatepoplandetailscutqty("updatepartycuttingorder", Convert.ToInt32(dt1.Rows[i]["TOTAL CUTQTY"].ToString()), Convert.ToInt32(dt1.Rows[i]["sizeid"].ToString()));
                    dt2 = bal.updatepoplandetailscutqty("updatepoplandetailscutqty", Convert.ToInt32(dt1.Rows[i]["TOTAL CUTQTY"].ToString()), Convert.ToInt32(dt1.Rows[i]["HITID"].ToString()));
                }
            }
        }
        private void btnallocation_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();

            var getall1 = (from x in context.cuttinglayerqtydetails
                           where x.pono == TXTPONO_REDUCE.Text.Trim().ToString() && x.markerid == Convert.ToInt32(_hitid) && x.color == _REDUCECOLOR.Trim()
                           select x).ToList();

            if (getall1.Count() > 0)
            {
                foreach (DataGridViewRow rw in gvposizesheet.Rows)
                {

                    string _sizefrom = (rw.Cells[0].Value).ToString().Trim().ToUpper();
                    string _sizeto = (rw.Cells[2].Value).ToString().Trim().ToUpper();
                    Int32 _reduceqty = Convert.ToInt32(rw.Cells[1].Value);



                    DataTable dtgetid = new DataTable();
                    dtgetid = bal.IU_cuttingdept_getid("newgetidbysizeandhitid", Convert.ToInt32(_hitid), _PONO_REDUCE.ToString(), _REDUCECOLOR, _sizefrom.Trim());


                    var getbreakdownqty = (from x in context.cuttinglayerqtydetails
                                           where x.size1 == _sizefrom.Trim() && x.markerid == _hitid && x.pono == (TXTPONO_REDUCE.Text) && x.layno == Convert.ToInt32(_REDUCELAYERNO)
                                           select x).ToList();

                    if (getbreakdownqty.Count() > 0)
                    {
                        //Int32 _balpcs = 0;
                        //_balpcs = Convert.ToInt32(getbreakdownqty[0].totalcutpcs) -  _reduceqty;

                        //_balpcs = _balpcs * Convert.ToInt32(getbreakdownqty[0].ration);
                        //foreach (App_Code.cuttinglayerqtydetail up in getbreakdownqty)
                        //{
                        //    up.totalcutpcs = _balpcs;
                        //    context.SubmitChanges();
                        //}

                        var getupdateparty = (from x in context.partywisecuttingdetails
                                              where x.sizeid == getbreakdownqty[0].sizeid
                                              select x).ToList();
                        if (getupdateparty.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pmss in getupdateparty)
                            {
                                pmss.totalbalanceqty = pmss.totalbalanceqty - (Convert.ToInt32(_reduceqty) * Convert.ToInt32(getbreakdownqty[0].ration));
                                context.SubmitChanges();
                            }
                        }

                        App_Code.cuttinglayerqtydetail c = new garment_erp2.App_Code.cuttinglayerqtydetail()
                        {

                            username = Common.Username1,
                            ratioqty = Convert.ToInt32(_reduceqty),
                            ration = Convert.ToInt32(getbreakdownqty[0].ration),
                            markerlength = decimal.Zero,
                            datetime = DateTime.Now,
                            size1 = _sizeto.Trim(),
                            color = _REDUCECOLOR.Trim(),
                            pono = TXTPONO_REDUCE.Text,
                            layno = Convert.ToInt32(_REDUCELAYERNO),
                            totallayqty = Convert.ToInt32(Convert.ToInt32(getbreakdownqty[0].ration) * Convert.ToInt32(_reduceqty)),
                            //layerid = Convert.ToInt32(lbllayerno.Text),
                            totalcutpcs = Convert.ToInt32(Convert.ToInt32(getbreakdownqty[0].ration) * Convert.ToInt32(_reduceqty)),
                            hitid = Convert.ToInt32(_hitid),
                            markerid = Convert.ToInt32(_hitid),
                            //balanceqty = Convert.ToInt32(Convert.ToInt32(rw.Cells[1].Value.ToString()) * Convert.ToInt32(txtrationqty.Text)),
                            sizeid = Convert.ToInt32(dtgetid.Rows[0]["id"].ToString()),
                            balanceqty = Convert.ToInt32(_reduceqty),
                            reducesize = "( " + _sizefrom.ToString() + " -> " + _sizeto + " )   " + "Reduceqty " + _reduceqty,
                            sizefromreduceqty = _reduceqty,
                            isreduce = true,
                            reducesizefrom = _sizefrom,
                            reducesizeto = _sizeto,
                            islayerupdated = false,

                        };
                        context.cuttinglayerqtydetails.InsertOnSubmit(c);
                        context.SubmitChanges();
                        if (c.layerid > 0)
                        {

                            var getall = (from x in context.cuttinglayerqtydetails
                                          where x.layerid == c.layerid && x.size1 == _sizefrom.Trim()
                                          select x).ToList();
                            for (int j = 0; j < getall.Count(); j++)
                            {
                                var update = (from x in context.markerhitwiseplanninglists
                                              where x.markeritemid == Convert.ToInt32(dtgetid.Rows[0]["id"].ToString()) && x.markerid == getall[j].markerid
                                              select x).ToList();
                                if (update.Count() > 0)
                                {
                                    foreach (App_Code.markerhitwiseplanninglist bm in update)
                                    {
                                        bm.balanceqty = update[0].balanceqty + (Convert.ToInt32(getall[j].ration) * Convert.ToInt32(_reduceqty));
                                        //bm.balanceqty = update[0].balanceqty - Convert.ToInt32(_reduceqty);
                                        if (bm.balanceqty <= 0) { bm.balanceqty = 0; }
                                        context.SubmitChanges();
                                    }
                                }
                                var chkcutting = (from x in context.partywisecuttingdetails
                                                  where x.sizeid == getall[j].sizeid && x.markerid == getall[j].markerid
                                                  select x).ToList();
                                if (chkcutting.Count() > 0)
                                {
                                    foreach (App_Code.partywisecuttingdetail pm in chkcutting)
                                    {
                                        pm.totalbalanceqty = (Convert.ToInt32(getall[j].ration) * Convert.ToInt32(_reduceqty));
                                        pm.totalcutqty = (Convert.ToInt32(getall[j].ration) * Convert.ToInt32(_reduceqty));
                                        pm.wid = Common.GetwaistID(chkcutting[0].waist.Trim());
                                        pm.inseamid = Common.GetInseamID(chkcutting[0].inseam.Trim());
                                        context.SubmitChanges();

                                    }

                                }
                                else
                                {
                                    string _w = string.Empty;
                                    string _i = string.Empty;
                                    var getwaistandinseamnumber = (from x in context.markerhitwiseplanninglists
                                                                   where x.markeritemid == getall[j].sizeid
                                                                   select x).ToList();
                                    if (getwaistandinseamnumber.Count() > 0)
                                    {
                                        _w = (getwaistandinseamnumber[0].waist);
                                        _i = (getwaistandinseamnumber[0].inseam);
                                    }

                                    App_Code.partywisecuttingdetail p = new garment_erp2.App_Code.partywisecuttingdetail()
                                    {
                                        color = getall[j].color,
                                        hitid = getall[j].hitid,
                                        markerid = getall[j].markerid,
                                        pono = getall[j].pono,
                                        totalbalanceqty = getall[j].totalcutpcs,
                                        totalcutqty = getall[j].totalcutpcs,
                                        sizeid = getall[j].sizeid,
                                        waist = _w.ToString().Trim(),
                                        inseam = _i.ToString().Trim(),
                                        size = _sizeto,
                                        poid = _poid,
                                        wid = Common.GetwaistID(_w.ToString().Trim()),
                                        inseamid = Common.GetInseamID(_i.ToString().Trim()),
                                        totalfinalqty = 0,
                                        totalpressqty = 0,
                                        totalbalfinalqty = 0,
                                    };
                                    context.partywisecuttingdetails.InsertOnSubmit(p);
                                    context.SubmitChanges();
                                }
                            }

                            dtgetid = new DataTable();
                            dtgetid = bal.IU_cuttingdept_getid("newgetidbysizeandhitid", Convert.ToInt32(_hitid), _PONO_REDUCE.ToString(), _REDUCECOLOR, _sizeto.Trim());


                            var getall11 = (from x in context.cuttinglayerqtydetails
                                            where x.layerid == c.layerid && x.size1 == _sizeto.Trim()
                                            select x).ToList();
                            for (int j = 0; j < getall11.Count(); j++)
                            {
                                var update = (from x in context.markerhitwiseplanninglists
                                              where x.markeritemid == Convert.ToInt32(dtgetid.Rows[0]["id"].ToString()) && x.markerid == getall11[j].markerid
                                              select x).ToList();
                                if (update.Count() > 0)
                                {
                                    foreach (App_Code.markerhitwiseplanninglist bm in update)
                                    {
                                        bm.balanceqty = update[0].balanceqty - (Convert.ToInt32(getall11[j].ration) * Convert.ToInt32(_reduceqty));
                                        //bm.balanceqty = update[0].balanceqty - Convert.ToInt32(_reduceqty);
                                        if (bm.balanceqty <= 0) { bm.balanceqty = 0; }
                                        context.SubmitChanges();
                                    }
                                }
                                var chkcutting = (from x in context.partywisecuttingdetails
                                                  where x.sizeid == getall11[j].sizeid && x.markerid == getall11[j].markerid
                                                  select x).ToList();
                                if (chkcutting.Count() > 0)
                                {
                                    foreach (App_Code.partywisecuttingdetail pm in chkcutting)
                                    {
                                        pm.totalbalanceqty = (Convert.ToInt32(getall11[j].ration) * Convert.ToInt32(_reduceqty));
                                        pm.totalcutqty = (Convert.ToInt32(getall11[j].ration) * Convert.ToInt32(_reduceqty));
                                        pm.wid = Common.GetwaistID(chkcutting[0].waist.Trim());
                                        pm.inseamid = Common.GetInseamID(chkcutting[0].inseam.Trim());
                                        context.SubmitChanges();

                                    }

                                }
                                else
                                {
                                    string _w = string.Empty;
                                    string _i = string.Empty;
                                    var getwaistandinseamnumber = (from x in context.markerhitwiseplanninglists
                                                                   where x.markeritemid == getall[j].sizeid
                                                                   select x).ToList();
                                    if (getwaistandinseamnumber.Count() > 0)
                                    {
                                        _w = (getwaistandinseamnumber[0].waist);
                                        _i = (getwaistandinseamnumber[0].inseam);
                                    }

                                    App_Code.partywisecuttingdetail p = new garment_erp2.App_Code.partywisecuttingdetail()
                                    {
                                        color = getall11[j].color,
                                        hitid = getall11[j].hitid,
                                        markerid = getall11[j].markerid,
                                        pono = getall11[j].pono,
                                        totalbalanceqty = getall11[j].totalcutpcs,
                                        totalcutqty = getall11[j].totalcutpcs,
                                        sizeid = getall11[j].sizeid,
                                        waist = _w.ToString().Trim(),
                                        inseam = _i.ToString().Trim(),
                                        size = _sizeto,
                                        poid = _poid,
                                        wid = Common.GetwaistID(_w.ToString().Trim()),
                                        inseamid = Common.GetInseamID(_i.ToString().Trim()),
                                        totalfinalqty = 0,
                                        totalpressqty = 0,
                                        totalbalfinalqty = 0,
                                    };
                                    context.partywisecuttingdetails.InsertOnSubmit(p);
                                    context.SubmitChanges();
                                }
                            }

                        }
                    }
                }
                UPDATECUTQTY();
                this.Close();
            }

        }


    }

}
