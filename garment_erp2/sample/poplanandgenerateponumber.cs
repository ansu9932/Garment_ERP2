using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.sample
{
    public partial class poplanandgenerateponumber : Form
    {
        Int32 _styleitemid = 0;
        public poplanandgenerateponumber()
        {
            InitializeComponent();

        }

        private void txtbookno_LostFocus(object sender, EventArgs e)
        {

        }

        private void txtbookno_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void AddColumnsProgrammatically(Int32 ColumnCount)
        {

            //Private WithEvents dtp As New DateTimePicker
            DataGridViewTextBoxCell cell = new DataGridViewTextBoxCell();
            gvpoplan.ColumnCount = 3;

            gvpoplan.Columns[0].HeaderText = "SELECT";
            gvpoplan.Columns[1].HeaderText = "QTY";
            gvpoplan.Columns[2].HeaderText = "PO CODE";

            gvpoplan.Rows.Add(ColumnCount);

        }
        private void txtnumberofhits_TextChanged(object sender, EventArgs e)
        {
            //gvpoplan.Rows.Clear();
            //AddColumnsProgrammatically(Convert.ToInt32(txtnumberofhits.Text));
        }

        private void btnbooking_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            //gvpoplan.Rows.Clear();
            //gvpoplan.Columns.Clear();
            //AddColumnsProgrammatically(Co nvert.ToInt32(txtnumberofhits.Text));
            //gvpoplan.Rows.Add(Convert.ToInt32(txtnumberofhits.Text));
            string _gmtdate = "";
            foreach (DataGridViewRow dr in gvbookingdetails.Rows)
            {
                //GridViewRow row = gvpoplandetails.Rows[i];
                //bool isChecked = ((CheckBox)row.FindControl("chkSelect")).Checked;
                //chksum=600
                //txtqty.text= 700
                //if(700 < 600)

                string gmtdate = string.Empty;
                string _type = "";
                string _intodate = "";
                string _plandate = "";
                if (radioButton1.Checked == true)
                {
                    _type = "SINGLE";
                }
                if (radioButton2.Checked == true)
                {
                    _type = "MULTIPLE";
                }

                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    Int32 biteid = Convert.ToInt32(dr.Cells["styleorderitemid"].Value.ToString()); //Convert.ToInt32(gvpoplandetails.DataKeys[i].Value.ToString());
                    //TextBox _txtqty = ((TextBox)row.FindControl("txtqty"));
                    //txtqty.Text = _txtqty.Text;

                    var chkqtyperid = (from x in context.styleorderitemdetails
                                       where x.styleorderitemid == biteid
                                       select x).ToList();

                    Int32 chksum = 0;
                    chksum = Convert.ToInt32(chkqtyperid[0].hit_qty.ToString());
                    if (radioButton2.Checked == true)
                    {
                        Int32 _poplanqty = 0;
                        _poplanqty = Convert.ToInt32(txtnumberofhits.Text);
                        if (_poplanqty > chksum)
                        {
                            MessageBox.Show("EXCESS QTY NOT ALLOWED TO POPLAN, PLZ CHECK ORDERQTY AND POPLANQTY");
                            break;
                            txtnumberofhits.Focus();
                        }
                    }
                    if (radioButton1.Checked == true)
                    {
                        txtnumberofhits.Text = chkqtyperid[0].hit_qty.Value.ToString();
                        _gmtdate = Convert.ToString(chkqtyperid[0].garmentdeleverydate.Trim());
                        _intodate = chkqtyperid[0].intodate.Trim().ToUpper();
                        _plandate = chkqtyperid[0].plandate.Trim().ToUpper();

                    }
                    else if (radioButton2.Checked == true)
                    {
                        _gmtdate = Convert.ToString(Convert.ToDateTime(dateTimePicker1.Text).ToString("dd/MMM/yyyy"));
                        _intodate = (Convert.ToDateTime(dateTimePicker1.Text).AddMonths(1)).ToString("dd/MMM/yyyy");
                        _plandate = Convert.ToString(Convert.ToDateTime(dateTimePicker1.Text).AddDays(-15).ToString("dd/MMM/yyyy"));

                    }

                    //if (Convert.ToInt32(txtqty.Text) <= chksum)
                    //{
                    App_Code.poplandetail p = new garment_erp2.App_Code.poplandetail()
                    {
                        garmentdeliverdate = _gmtdate, //Convert.ToString(Convert.ToDateTime(dateTimePicker1.Text).ToString("dd/MMM/yyyy")),
                        intodate = _intodate,
                        plandate = _plandate,
                        delevertype = _type.ToString().ToUpper(),
                        isactive = true,
                        ispo = false,
                        poplancode = txtpoplancode.Text.ToUpper(),
                        qty = Convert.ToInt32(txtnumberofhits.Text),
                        bookitemid = biteid,
                        issizetable = false,
                        postatus = "PENDING",
                        datetime = DateTime.Now,
                        plnqty = 0,

                    };
                    context.poplandetails.InsertOnSubmit(p);
                    context.SubmitChanges();
                    foreach (styleorderitemdetail f in chkqtyperid)
                    {

                        f.hit_qty = Convert.ToInt32(Convert.ToInt32(chkqtyperid[0].hit_qty) - Convert.ToInt32(txtnumberofhits.Text));
                        context.SubmitChanges();


                    }
                    if (Convert.ToInt32(chkqtyperid[0].hit_qty.ToString()) == 0)
                    {
                        foreach (styleorderitemdetail f in chkqtyperid)
                        {
                            f.ispoplan = true;
                            context.SubmitChanges();

                        }

                    }
                }

            }
            Bind_poplandetails(); Bind_hitplandetails();


        }

        private void Bind_hitplandetails()
        {
            Common c = new Common();
            erpdbDataContext context = new erpdbDataContext();
            gvpoplan.DataSource = null;
            var query1 = (from x in context.styleorderitemdetails
                          join x2 in context.poplandetails
                          on x.styleorderitemid equals x2.bookitemid
                          join x3 in context.styleordernumbers
                          on x.styleorderid equals x3.styleorderid
                          where x2.ispo == false && x2.isactive == true
                          && x3.regid == Common.UserID
                          select new
                          {
                              x.color,
                              x.etfno,
                              x3.etno,
                              x3.styleorderid,
                              x.styleorderitemid,
                              x2.qty,
                              x2.garmentdeliverdate,
                              x2.hitid,
                              x2.delevertype,
                              x2.poplancode,
                              x.hit_qty,
                              x.username,

                          }).ToList();
            if (query1.Count() > 0)
            {
                txtnumberofhits.Text = "";
                //txtpoplancode.Text = "";
                gvpoplan.DataSource = query1;

                button1.Visible = true;
            }

        }
        private void Bind_poplandetails()
        {
            Common c = new Common();
            erpdbDataContext context = new erpdbDataContext();
            gvbookingdetails.DataSource = null;
            if (txtbookno.Text != "")
            {
                var query1 = (from x in context.styleorderitemdetails
                              join x2 in context.styleordernumbers
                              on x.styleorderid equals x2.styleorderid
                              orderby x.color ascending
                              where x.ispoplan == false && x.styleorderid == Convert.ToInt32(txtbookno.Text)
                              select new
                              {
                                  x.orderqty,
                                  x.color,
                                  x.garmentdeleverydate,
                                  x.styleorderid,
                                  x2.date,
                                  x.buyerorderno,
                                  x.buyerstyleno,
                                  x2.brandname,
                                  x.etfno,
                                  x2.etno,
                                  x2.season,
                                  x2.productname,
                                  x.styleorderitemid,
                                  x.hit_qty,
                                  x.bookingstatus,

                                  //x.orderqty,
                                  //  x.color,
                                  //x.bookno,
                                  //x2.date,
                                  //x2.brandname,
                                  //x2.etfno,
                                  //x2.etno,
                                  //x2.season,
                                  //x2.description,
                                  //x2.fit,
                                  //x2.purchasestatus,
                                  //x.bookitemid,
                                  USERNAME = c.GetUserName(x2.regid.Value.ToString()),
                              }).ToList();
                if (query1.Count() > 0)
                {
                    gvbookingdetails.DataSource = query1;

                }

            }
            else
            {
                gvbookingdetails.DataSource = null;
                var query1 = (from x in context.styleorderitemdetails
                              join x2 in context.styleordernumbers
                              on x.styleorderid equals x2.styleorderid
                              orderby x.color ascending
                              where x.ispoplan == false
                              select new
                              {
                                  x.orderqty,
                                  x.color,
                                  x.garmentdeleverydate,
                                  x.styleorderid,
                                  x2.date,
                                  x.buyerorderno,
                                  x.buyerstyleno,
                                  x2.brandname,
                                  x.etfno,
                                  x2.etno,
                                  x2.season,
                                  x2.productname,
                                  x.styleorderitemid,
                                  x.bookingstatus,
                                  //x.orderqty,
                                  //  x.color,
                                  //x.bookno,
                                  //x2.date,
                                  //x2.brandname,
                                  //x2.etfno,
                                  //x2.etno,
                                  //x2.season,
                                  //x2.description,
                                  //x2.fit,
                                  //x2.purchasestatus,
                                  //x.bookitemid,
                                  USERNAME = c.GetUserName(x2.regid.Value.ToString()),
                              }).ToList();
                if (query1.Count() > 0)
                {
                    gvbookingdetails.DataSource = query1;

                }

            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //GENERATE PO NO
            erpdbDataContext context = new erpdbDataContext();
            bool _ISGENERATEPO = false;
            foreach (DataGridViewRow dr1 in gvpoplan.Rows)
            {

                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {
                    _ISGENERATEPO = true;
                }
            }
            if (_ISGENERATEPO == true)
            {
                generateponumber g = new generateponumber()
                {
                    isactive = true,
                    //cuttinginstruction = txtcuttinginstruction.Text.Trim().ToUpper(),
                    //packinginstruction = txtpackinginstruction.Text.Trim().ToUpper(),
                    //stichinginstruction = txtstichinginstruction.Text.Trim().ToUpper(),
                    regid = Common.UserID,
                    status = "PENDING",
                    datetime = DateTime.Now,

                };
                context.generateponumbers.InsertOnSubmit(g);
                context.SubmitChanges();
                if (g.pono > 0)
                {


                    foreach (DataGridViewRow dr in gvpoplan.Rows)
                    {

                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {
                            var getdetails = (from x in context.poplandetails
                                              join x2 in context.styleorderitemdetails
                                              on x.bookitemid equals x2.styleorderitemid
                                              where x.hitid == Convert.ToInt32(dr.Cells["hitid"].Value.ToString())
                                              select new
                                              {
                                                  x.hitid,
                                                  x.bookitemid,
                                                  x.garmentdeliverdate,
                                                  x.intodate,
                                                  x.poplancode,
                                                  x.qty,
                                                  x.plandate,
                                                  x2.styleorderid,
                                              }).ToList();

                            Int32 hitid1 = Convert.ToInt32(getdetails[0].hitid);
                            generatepo po = new generatepo()
                            {

                                garmentdeleverdate = getdetails[0].garmentdeliverdate,
                                intodate = Convert.ToDateTime(getdetails[0].garmentdeliverdate).AddMonths(1).ToString("dd/MMM/yyyy"),
                                plandate = Convert.ToString(Convert.ToDateTime(getdetails[0].garmentdeliverdate).AddDays(-18).ToString("dd/MMM/yyyy")),
                                bookno = (getdetails[0].styleorderid).Value.ToString(),
                                isactive = true,
                                issizechart = false,
                                hitid = hitid1,
                                factoryname = comboBox1.Text, //Session["factoryname"].ToString(),
                                //factoryid = Common.fcyid,
                                pono = (g.pono).ToString(),
                                WID = 0,
                                isplanned = "NO",
                                isextention = "NO",
                                datetime = DateTime.Now,
                            };
                            context.generatepos.InsertOnSubmit(po);
                            context.SubmitChanges();

                            var chkhitdetails = (from x in context.poplandetails
                                                 where x.hitid == hitid1
                                                 select x).ToList();
                            if (chkhitdetails.Count() > 0)
                            {
                                foreach (poplandetail h in chkhitdetails)
                                {
                                    h.ispo = true;
                                    context.SubmitChanges();
                                    //Bind_poplandetails();
                                    //Bind_hitplandetails();
                                }

                                Int32 sid = 0;
                                var update = (from x in context.styleorderitemdetails
                                              where x.styleorderitemid == chkhitdetails[0].bookitemid
                                              select x).ToList();
                                if (update.Count() > 0)
                                {
                                    if (update[0].pono != g.pono.ToString())
                                    {
                                        if (update[0].pono == "-")
                                        {
                                            foreach (styleorderitemdetail sm in update)
                                            {
                                                sm.pono = g.pono.ToString();
                                                context.SubmitChanges();
                                            }
                                        }
                                        else
                                        {
                                            foreach (styleorderitemdetail sm in update)
                                            {
                                                sm.pono = sm.pono + "," + g.pono.ToString();
                                                context.SubmitChanges();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                }
                MessageBox.Show(g.pono + " PO NUMBER GENERATED ");
                UPDATE_LINEUP(g.pono.ToString());
                Bind_poplandetails(); Bind_hitplandetails();
            }
            else
            {
                MessageBox.Show("please select checkbox");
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

        private void UPDATE_LINEUP(string _pono)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dtweekend = new DataTable();
            dtweekend = null;
            DataTable DTFIRSTANDLAST = new DataTable();
            DTFIRSTANDLAST = null;
            var getdetails = (from x in context.generatepos
                              where x.pono == _pono && x.isactive == true
                              select new
                              {
                                  x.plandate,
                                  x.poid,
                              }).ToList();

            if (getdetails.Count() > 0)
            {
                for (int i = 0; i < getdetails.Count(); i++)
                {
                    DTFIRSTANDLAST = bal.getstartdate_month("GETFRISTANDLASTDATEOFMONTH", Convert.ToDateTime(getdetails[i].plandate));

                    Int32 _poid = 0;
                    string _month = GETMONTHS(Convert.ToDateTime(getdetails[i].plandate).Month.ToString());
                    Int32 _Day = Convert.ToInt32((Convert.ToDateTime(getdetails[i].plandate).Day.ToString()));
                    _poid = Convert.ToInt32(getdetails[i].poid);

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

        private void updateweekid(Int32 _poid, Int32 _wid)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //dt = bal.updateweekidbypoid("updateweekidbypoid", _wid, _poid);
            dt = bal.updateweekidbypoid("updateweekidbypoid", _poid, _wid);

        }

        private void gvbookingdetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //try
            //{
            //    if (Convert.ToInt32(gvbookingdetails.Rows[e.RowIndex].Cells["bookno"].Value.ToString()) > 0)
            //    {
            //        //POItmID = Convert.ToInt32(gvOrderItemlist.Rows[e.RowIndex].Cells[1].Value.ToString());
            //        _styleitemid = Convert.ToInt32(gvbookingdetails.Rows[e.RowIndex].Cells["styleorderitemid"].Value.ToString());
            //        var getqty = (from x in context.styleorderitemdetails
            //                      where x.styleorderitemid == _styleitemid
            //                      select x).ToList();

            //        if (getqty.Count() > 0)
            //        {
            //            txtnumberofhits.Text = getqty[0].orderqty.ToString();
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{ MessageBox.Show(ex.Message, "Error"); }
        }

        private void poplanandgenerateponumber_Load(object sender, EventArgs e)
        {
            txtnumberofhits.Enabled = false;
            Bind_hitplandetails();
            bind_factorylist();
            //Bind_poplandetails();
        }
        public void bind_factorylist()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCompanyList("GetFactoryDetails");
            if (dt.Rows.Count > 0)
            {
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "factoryname";
                comboBox1.ValueMember = "factoryname";
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtbookno_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtbookno_KeyDown(object sender, KeyEventArgs e)
        {
            gvbookingdetails.DataSource = null;
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.IU_fabricdetails3("getorderlistbyid1", Convert.ToInt32(txtbookno.Text));
                if (dt.Rows.Count > 0)
                {
                    gvbookingdetails.DataSource = dt;
                }
                else
                {

                    MessageBox.Show("Already PO No Generated,please check BOM LIST details");
                    txtbookno.Focus();
                }
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            txtnumberofhits.Enabled = false;
            if (radioButton2.Checked == true)
            {
                txtnumberofhits.Enabled = true;
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            txtnumberofhits.Enabled = false;

        }

        private void gvbookingdetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvbookingdetails.IsCurrentCellDirty)
            {
                gvbookingdetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

        }

        private void gvpoplan_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvpoplan.IsCurrentCellDirty)
            {
                gvpoplan.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

        }
    }
}
