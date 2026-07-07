using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using System.Net.Mail;
using System.Net;
using garment_erp2.App_Code;

namespace garment_erp2.sample
{
    public partial class addfabircinbomlist : Form
    {
        DataTable dtm = new DataTable();
        DataTable dtmain = new DataTable();
        public int[] OrderIdList;
        Int32 _Oqty = 0;
        Int32 _BOMID = 0;
        public string mode = "";
        public string taskmode = "";
        public string _bookedqty = "";
        Int32 _styleoreritemid = 0;
        decimal _oldqty = decimal.Zero;
        DataTable sendingmerg = new DataTable();
        public Int32 _bookno = 0;
        public addfabircinbomlist()
        {
            InitializeComponent();
            ddlbookno.Text = _bookno.ToString();
            taskmode = "INSERT";
        }

        private void btnselectall_orders_Click(object sender, EventArgs e)
        {

            //_Oqty=0;
            //foreach (DataGridViewRow grow in gvorderlist.Rows)
            //{
            //    CheckBox chkStat = grow.FindControl("chkStatus") as CheckBox;
            //    int index = grow.RowIndex;

            //    if (chkStat.Checked)
            //    {

            //        //Write some code if checkbox is checked

            //        _Oqty = _Oqty + Convert.ToInt32(gvorderlist.Rows[index].Cells["orderqty"].Value.ToString());

            //    }
            //    else
            //    {
            //        //Write some code if checkbox is not checked
            //    }
            //}

            //foreach (DataGridViewRow rw in gvorderlist.Rows)
            //{
            //    rw.Cells[0].Value = true;
            //}
            //_Oqty = 0;
            //for (int j = 0; j < dtmain.Rows.Count; j++)
            //{

            //    _Oqty = _Oqty + Convert.ToInt32(dtmain.Rows[j]["orderqty"].ToString());

            //}
            //txtfabttqty.Text = _Oqty.ToString();
            //txtetfno.Text = dtmain.Rows[0]["etfno"].ToString();
            //txtfabcolr.Text = dtmain.Rows[0]["color"].ToString();
            //ddlunitfabr.SelectedValue = "1";
        }

        private void btnunselectall_orders_Click(object sender, EventArgs e)
        {

            foreach (DataGridViewRow dr in gvorderlist.Rows)
            {

                dr.Cells[0].Value = false;
            }
            txtfabttqty.Text = "0";
            txtetfno.Text = "";
            txtfabcolr.Text = "";
            ddlunitfabr.SelectedValue = "1";
        }

        private void ddlunitfabr_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtfabexcess.Text == "")
            {
                txtfabexcess.Text = "0";
            }
            if (txtfabconsup.Text == "")
            {
                txtfabconsup.Text = "0";
            }
            Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Int32 _orderqty = 0;
            txtfabttqty.Text = "0";

            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {

                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {

                    _orderqty += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                    //txtetfno.Text = rw.Cells["etfno"].Value.ToString();
                    //txtfabcolr.Text = rw.Cells["color"].Value.ToString();

                    _styleoreritemid = Convert.ToInt32(rw.Cells["STYLEORDERITEMID"].Value.ToString());
                }

            }
            txtfabttqty.Text = Convert.ToString(_orderqty.ToString());

            string _isallcolor = "NO";
            if (chkcolor.Checked == true)
            {
                _isallcolor = "YES";

            }
            string _status = "";
            if (txtpqtyfabr.Text == "0") { _status = "RESERVE"; } else { _status = "PENDING"; }
            //if (txtreserveqty.Text == "") { txtreserveqty.Text = "0"; }
            //if (txtreserveid.Text == "") { txtreserveid.Text = "0"; }
            erpdbDataContext context = new erpdbDataContext();
            //add creating bom
            if (txtfabexcess.Text == "")
            {
                txtfabexcess.Text = "0";
            }
            if (txtfabconsup.Text == "")
            {
                txtfabconsup.Text = "0";
            }
            decimal _ttrequiredqty = decimal.Zero;
            _ttrequiredqty = Calculate_totalqty_fabric1(Convert.ToInt32(txtfabttqty.Text), ddlunitfabr.Text.Trim().ToUpper(), Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));

            if (Validation_Fabric().Equals(true))
            {
                if (taskmode == "INSERT")
                {
                    createbomdetail c1 = new createbomdetail()
                    {
                        composition = txtfabcomp.Text.Trim().ToUpper(),
                        trimssubcategoryid = Convert.ToInt32(ddlsubcategoryname.SelectedValue.ToString()),

                        styleorderitemid = _styleoreritemid,
                        buyercolorref = txtfabbcr.Text.Trim().ToUpper(),
                        color = txtfabcolr.Text.Trim().ToUpper(),
                        consuption = Convert.ToString(txtfabconsup.Text),
                        date = DateTime.Now.ToString("dd/MMM/yyyy"),
                        etfno = txtetfno.Text.Trim().ToUpper(),
                        excess = Convert.ToString(txtfabexcess.Text),
                        lpono = null,
                        orderqty = Convert.ToInt32(txtfabttqty.Text),
                        regid = Common.UserID,
                        remark = "",
                        reserveqty = Convert.ToInt32(0),
                        currencyid = 0,
                        styleorderid = Convert.ToInt32(ddlbookno.Text.ToString()),
                        status = _status,
                        totalqty = Convert.ToDecimal(txtpqtyfabr.Text.Trim().ToUpper()),
                        unitinqty = ddlunitfabr.Text.Trim().ToUpper(),
                        username = Common.userfirmname1,
                        totalrequiredqty = _ttrequiredqty,
                        lpoitemid = 0,
                        weight = TXTWEIGHT.Text,
                        width = TXTWIDTH.Text,
                        isallcolor = _isallcolor,
                        itemid = 0,


                    };
                    context.createbomdetails.InsertOnSubmit(c1);
                    context.SubmitChanges();
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY");
                    button2.Text = "&Add";
                    btnedit.Enabled = true;
                    //fabricavailablestock(c1.bomitemid, "ADD");
                    //Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));
                    bind_bomlistbypending_FABRIC();
                    clear_fabricpanel();
                    Clear_Grid_Check1();
                    //bind_bomlistbypending();
                }
                else
                {
                    Int32 _bid = 0;
                    var getitembookeddetails = (from x in context.createbomdetails
                                                where x.bomitemid == _BOMID
                                                select x).ToList();

                    if (getitembookeddetails.Count() > 0)
                    {
                        foreach (createbomdetail c in getitembookeddetails)
                        {
                            c.composition = txtfabcomp.Text.Trim().ToUpper();
                            c.styleorderitemid = getitembookeddetails[0].styleorderitemid;
                            c.buyercolorref = txtfabbcr.Text.Trim().ToUpper();
                            c.color = txtfabcolr.Text.Trim().ToUpper();
                            c.consuption = Convert.ToString(txtfabconsup.Text);
                            c.date = DateTime.Now.ToString("dd/MMM/yyyy");
                            c.etfno = txtetfno.Text.Trim().ToUpper();
                            c.excess = Convert.ToString(txtfabexcess.Text);
                            c.lpono = null;
                            //c.orderqty = Convert.ToInt32(txtfabttqty.Text);
                            c.regid = Common.UserID;
                            c.remark = "";
                            c.currencyid = 0;
                            c.styleorderid = Convert.ToInt32(ddlbookno.Text.ToString());
                            c.trimssubcategoryid = Convert.ToInt32(ddlsubcategoryname.SelectedValue.ToString());
                            c.status = getitembookeddetails[0].status;
                            c.totalqty = Convert.ToDecimal(txtpqtyfabr.Text.Trim().ToUpper()) - Convert.ToDecimal(getitembookeddetails[0].reserveqty);
                            c.unitinqty = ddlunitfabr.Text.Trim().ToUpper();
                            c.totalrequiredqty = _ttrequiredqty;
                            c.weight = TXTWEIGHT.Text;
                            c.width = TXTWIDTH.Text;
                            c.isallcolor = _isallcolor;
                            c.itemid = 0;

                            context.SubmitChanges();
                        }
                        MessageBox.Show("DATA UPDATE SUCCESSFULLY");
                        taskmode = "INSERT";
                        button2.Text = "&Add";
                        btnedit.Enabled = true;
                        btndelete.Enabled = true;
                        //Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));
                        bind_bomlistbypending_FABRIC();
                        clear_fabricpanel();
                        Clear_Grid_Check();
                        //fabricavailablestock(_bid, "MINUS");
                        _oldqty = decimal.Zero;

                    }
                }
            }
        }

        private void fabricavailablestock(int p, string mode)
        {
            //erpdbDataContext context = new erpdbDataContext();
            //if (mode == "ADD")
            //{


            //    var getall = (from x in context.createbomdetails
            //                  where x.bomitemid == p
            //                  select new
            //                  {
            //                      x.etfno,
            //                      x.color,
            //                      x.totalqty
            //                  }).ToList();

            //    if (getall.Count() > 0)
            //    {
            //        for (int j = 0; j < getall.Count(); j++)
            //        {
            //            var availableqtyupdate = (from x in context.fabricitemavailablestocklists
            //                                      where x.etfno == getall[j].etfno && x.color == getall[j].color
            //                                      select x).ToList();
            //            if (availableqtyupdate.Count() > 0)
            //            {
            //                foreach (fabricitemavailablestocklist a in availableqtyupdate)
            //                {
            //                    a.reserveqty = a.reserveqty + getall[0].totalqty;
            //                    context.SubmitChanges();
            //                }
            //            }
            //        }
            //    }
            //}
            //else if (mode == "MINUS")
            //{

            //    var getall1 = (from x in context.createbomdetails
            //                   where x.bomitemid == p
            //                   select new
            //                   {
            //                       x.etfno,
            //                       x.color,
            //                       x.totalqty
            //                   }).ToList();

            //    if (getall.Count() > 0)
            //    {
            //        for (int j = 0; j < getall.Count(); j++)
            //        {
            //            var availableqtyupdate = (from x in context.fabricitemavailablestocklists
            //                                      where x.etfno == getall[j].etfno && x.color == getall[j].color
            //                                      select x).ToList();
            //            if (availableqtyupdate.Count() > 0)
            //            {
            //                foreach (fabricitemavailablestocklist a in availableqtyupdate)
            //                {
            //                    a.reserveqty = a.reserveqty - _oldqty;
            //                    a.reserveqty = a.reserveqty + getall1[0].totalqty;
            //                    context.SubmitChanges();
            //                }
            //            }
            //        }
            //    }
            //}
            //else if (mode == "DELETE")
            //{

            //    var getall1 = (from x in context.createbomdetails
            //                   where x.bomitemid == p
            //                   select new
            //                   {
            //                       x.etfno,
            //                       x.color,
            //                       x.totalqty
            //                   }).ToList();

            //    if (getall.Count() > 0)
            //    {
            //        for (int j = 0; j < getall.Count(); j++)
            //        {
            //            var availableqtyupdate = (from x in context.fabricitemavailablestocklists
            //                                      where x.etfno == getall[j].etfno && x.color == getall[j].color
            //                                      select x).ToList();
            //            if (availableqtyupdate.Count() > 0)
            //            {
            //                foreach (fabricitemavailablestocklist a in availableqtyupdate)
            //                {
            //                    a.reserveqty = a.reserveqty - _oldqty;
            //                    context.SubmitChanges();
            //                }
            //            }
            //        }
            //    }
            //}
        }

        private void clear_fabricpanel()
        {

            txtfabcomp.Text = "";
            txtfabbcr.Text = "";
            txtfabcolr.Text = "";
            txtfabconsup.Text = "";
            txtetfno.Text = "";
            txtfabexcess.Text = "";
            txtfabttqty.Text = "0";
            txtpqtyfabr.Text = "";

        }


        private bool Validation_Fabric()
        {
            bool flag = false;

            try
            {

                if (txtetfno.Text.ToString().Trim() == "" || txtetfno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ETFNO!"); txtetfno.Focus();
                }
                else if (txtfabcolr.Text.ToString().Trim() == "" || txtfabcolr.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Color!"); txtfabcolr.Focus();
                }
                else if (ddlunitfabr.Text.ToString().Trim() == "" || ddlunitfabr.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Unit!"); ddlunitfabr.Focus();
                }
                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }


        private bool Validation_Delete_byreserveqty(Int32 _bomitemid)
        {
            bool flag = false;

            try
            {

                if (_bomitemid > 0)
                {
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;
                    dt = bal.getbookinglistbyid("chkreserveqtybydeletemode", _bomitemid);
                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("YOU HAVE RESERVE SELECTED ITEM PLEASE CHECK RESERVEQTY, NOT ALLOW DELETE RECORD", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        flag = false;
                    }

                }
                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }


        private bool Validation_BookingConfirmation()
        {
            bool flag = false;

            try
            {

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal._bookingview("checkbookingstatus", Convert.ToInt32(ddlbookno.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    flag = false;
                    MessageBox.Show("Without Conformation Booking ,Can't Proceed ! Contact with Authorized Person ", "Information");
                }
                else { flag = true; }

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private bool Validation_kgs()
        {
            bool flag = false;

            try
            {

                if (TXTWIDTH.Text.ToString().Trim() == "" || TXTWIDTH.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Width!"); TXTWIDTH.Focus();
                }
                else if (TXTWEIGHT.Text.ToString().Trim() == "" || TXTWEIGHT.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Weigth!"); TXTWEIGHT.Focus();
                }
                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        public void Calculate_totalqty_fabric(decimal _consuption, decimal _excess)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            //_ttqty = Convert.ToDecimal(txtttqty.Text) * _consuption;
            //_ttqty = _ttqty * totalexces;


            txtpqtyfabr.Text = _ttqty.ToString();

            if (ddlunitfabr.Text.ToUpper() == "MTR")
            {
                totalexces = Convert.ToDecimal(Convert.ToDecimal(txtfabexcess.Text) + Convert.ToDecimal("100.00")) / 100;

                _ttqty = Convert.ToDecimal(txtfabttqty.Text) * Convert.ToDecimal(txtfabconsup.Text);

                _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);

                _ttqty = decimal.Round(_ttqty);
            }
            if (ddlunitfabr.Text.ToUpper() == "YARD")
            {

                totalexces = Convert.ToDecimal(Convert.ToDecimal(txtfabexcess.Text) + Convert.ToDecimal("100.00")) / 100;

                _ttqty = Convert.ToDecimal(txtfabttqty.Text) * Convert.ToDecimal(txtfabconsup.Text);


                _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);

                _ttqty = (Convert.ToDecimal(_ttqty)) / Convert.ToDecimal(0.9144); //MTR TO YARD
                _ttqty = decimal.Round(_ttqty, 2);
                _ttqty = decimal.Round(_ttqty);
            }
            if (ddlunitfabr.Text.ToUpper() == "KGS")
            {
                if (Validation_kgs().Equals(true))
                {
                    decimal _totalcal = decimal.Zero;
                    _totalcal = Convert.ToDecimal(TXTWEIGHT.Text) * Convert.ToDecimal(TXTWIDTH.Text);

                    totalexces = Convert.ToDecimal(Convert.ToDecimal(txtfabexcess.Text) + Convert.ToDecimal("100.00")) / 100;

                    _ttqty = Convert.ToDecimal(txtfabttqty.Text) * Convert.ToDecimal(txtfabconsup.Text);

                    _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);
                    _ttqty = Convert.ToDecimal(_totalcal) * Convert.ToDecimal(_ttqty);
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(1000);
                }
            }
            txtpqtyfabr.Text = _ttqty.ToString();

        }

        public decimal Calculate_totalqty_fabric1(Int32 _qty, string _unitqty, decimal _consuption, decimal _excess)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            //_ttqty = Convert.ToDecimal(txtttqty.Text) * _consuption;
            //_ttqty = _ttqty * totalexces;


            //txtpqtyfabr.Text = _ttqty.ToString();

            if (_unitqty.ToUpper() == "MTR")
            {

                totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

                _ttqty = Convert.ToDecimal(_qty) * Convert.ToDecimal(_consuption);


                _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);

                _ttqty = decimal.Round(_ttqty);
            }
            if (_unitqty.ToUpper() == "YARD")
            {

                totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

                _ttqty = Convert.ToDecimal(_qty) * Convert.ToDecimal(_consuption);


                _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);

                _ttqty = (Convert.ToDecimal(_ttqty)) / Convert.ToDecimal(0.9144); //MTR TO YARD
                _ttqty = decimal.Round(_ttqty, 2);
                _ttqty = decimal.Round(_ttqty);
            }
            if (_unitqty.ToUpper() == "KGS")
            {
                if (Validation_kgs().Equals(true))
                {
                    decimal _totalcal = decimal.Zero;
                    _totalcal = Convert.ToDecimal(TXTWEIGHT.Text) * Convert.ToDecimal(TXTWIDTH.Text);

                    totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

                    _ttqty = Convert.ToDecimal(_qty) * Convert.ToDecimal(_consuption);

                    _ttqty = Convert.ToDecimal(_ttqty) * Convert.ToDecimal(totalexces);
                    _ttqty = Convert.ToDecimal(_totalcal) * Convert.ToDecimal(_ttqty);
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(1000);
                }
            }
            return _ttqty;
            //txtpqtyfabr.Text = _ttqty.ToString();

        }
        private void bind_bomlistbypending_FABRIC()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            decimal _oqty = decimal.Zero;
            dt = null;
            gvbom.DataSource = null; gvbom.Columns.Clear();
            dt = bal.getbookinglistbyid("getbomlistbypendingbyuserid_FABRIC", Convert.ToInt32(ddlbookno.Text.ToString()));
            if (dt.Rows.Count > 0)
            {

                //DataGridViewButtonColumn btn2 = new DataGridViewButtonColumn();
                //gvbom.Columns.Add(btn2);
                //btn2.HeaderText = "ORDER PLACE";
                //btn2.Text = "ORDER PLACE";
                //btn2.Name = "btnorderplace";
                //btn2.UseColumnTextForButtonValue = true;
                //btn2.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                //btn2.DefaultCellStyle.BackColor = Color.Bisque;


                //DataGridViewButtonColumn btn3 = new DataGridViewButtonColumn();
                //gvbom.Columns.Add(btn3);
                //btn3.HeaderText = "OntheWay";
                //btn3.Text = "OntheWay";
                //btn3.Name = "btnOntheway";
                //btn3.UseColumnTextForButtonValue = true;
                //btn3.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                //btn3.DefaultCellStyle.BackColor = Color.Bisque;


                //DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                //gvbom.Columns.Add(btn);
                //btn.HeaderText = "RESERVE FROM STOCK";
                //btn.Text = "RESERVE";
                //btn.Name = "btnreserveqty_new";
                //btn.UseColumnTextForButtonValue = true;
                //btn.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                //btn.DefaultCellStyle.BackColor = Color.Bisque;
                //button1.AutoEllipsis = true;



                //DataGridViewButtonColumn btnE = new DataGridViewButtonColumn();
                //gvbom.Columns.Add(btnE);
                //btnE.HeaderText = "Edit";
                //btnE.Text = "Edit";
                //btnE.Name = "btnEdit";
                //btnE.UseColumnTextForButtonValue = true;
                //btnE.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                //btnE.DefaultCellStyle.BackColor = Color.Bisque;
                //button1.AutoEllipsis = true;

                gvbom.DataSource = dt;
                gvbom.Columns["bomitemid"].Visible = true;
                Common.gridcolor1(gvbom);





            }
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                _oqty = _oqty + Convert.ToDecimal(dt.Rows[j]["totalqty"].ToString());
                //_taedamt = _taedamt + Convert.ToDecimal(dt.Rows[j]["TotalAED"].ToString());

            }
            txtpurchaseorderqty.Text = _oqty.ToString();

        }
        private void bind_bomlistbypending()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            decimal _oqty = decimal.Zero;
            decimal _taedamt = decimal.Zero;
            dt = null;
            gvbom.DataSource = null;
            dt = bal.Getsubcategorynamebyid("getbomlistbypendingbyuserid", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                gvbom.DataSource = dt;
            }
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                _oqty = _oqty + Convert.ToDecimal(dt.Rows[j]["totalqty"].ToString());
                _taedamt = _taedamt + Convert.ToDecimal(dt.Rows[j]["TotalAED"].ToString());

            }
            txtpurchaseorderqty.Text = _oqty.ToString();

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to delete this record?", "Delete Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    Int32 _lpoitemid = 0;
                    foreach (DataGridViewRow dr in gvbom.Rows)
                    {
                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());

                                if (Validation_Delete_byreserveqty(_lpoitemid).Equals(false))
                                {
                                    var getitembookeddetails = (from x in context.createbomdetails
                                                                where x.bomitemid == _lpoitemid
                                                                select x).ToList();
                                    if (getitembookeddetails.Count() > 0)
                                    {
                                        foreach (createbomdetail bitem in getitembookeddetails)
                                        {
                                            context.createbomdetails.DeleteOnSubmit(bitem);
                                        }
                                        try
                                        {
                                            context.SubmitChanges();


                                        }
                                        catch (Exception e1)
                                        {
                                            Console.WriteLine(e1);
                                        }

                                    }
                                    MessageBox.Show("DELETE DATA SUCCESSFULLY", "DELETE RECORD", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                }
                                //fabricavailablestock(_lpoitemid, "DELETE");


                            }
                        }
                    }

                }
                //bind_bomlistbypending();
                bind_bomlistbypending_FABRIC();
                //Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));
                Clear_Grid_Check();
            }


            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            try
            {

                if (DialogResult.Yes == MessageBox.Show("You want to EDIT this record?", "EDIT Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    Int32 _lpoitemid = 0;
                    int i = 0;

                    foreach (DataGridViewRow dr in gvbom.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                        }
                    }
                    if (i > 1)
                    {
                        if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                            foreach (DataGridViewRow dr in gvbom.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    dr.Cells[0].Value = null;
                                }
                            }
                    }
                    else
                    {

                        foreach (DataGridViewRow dr in gvbom.Rows)
                        {
                            if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                            {
                                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                                {
                                    _lpoitemid = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                    _BOMID = _lpoitemid;

                                    getdetailsbybomid_fabric(_BOMID);
                                    Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));

                                }
                            }
                        }
                    }

                }
                //MessageBox.Show("UPDATE DATA SUCCESSFULLY", "DELETE RECORD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //bind_bomlistbypending();

            }


            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void getdetailsbybomid_fabric(int _BOMID)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dt = bal.Getbombybookno("getbomdetailsbyid", _BOMID);

            if (dt.Rows.Count > 0)
            {

                ddlsubcategoryname.Text = Common.getsubcategorynamebyid1(Convert.ToInt32(dt.Rows[0]["trimssubcategoryid"].ToString()));
                txtetfno.Text = dt.Rows[0]["etfno"].ToString();
                txtfabcolr.Text = dt.Rows[0]["color"].ToString();
                txtfabbcr.Text = dt.Rows[0]["buyercolorref"].ToString();
                txtfabttqty.Text = dt.Rows[0]["orderqty"].ToString();
                txtpqtyfabr.Text = dt.Rows[0]["totalqty"].ToString();
                ddlunitfabr.SelectedValue = dt.Rows[0]["unitinqty"].ToString();
                txtfabconsup.Text = dt.Rows[0]["consuption"].ToString();
                txtfabexcess.Text = dt.Rows[0]["excess"].ToString();

                button2.Text = "&UPDATE";
                btnedit.Enabled = true;
                btndelete.Enabled = false;
                taskmode = "UPDATE";
                _oldqty = Convert.ToDecimal(dt.Rows[0]["totalqty"].ToString());
            }

        }

        private void Clear_Grid_Check1()
        {
            foreach (DataGridViewRow dr in gvorderlist.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }
        private void Clear_Grid_Check()
        {
            //foreach (DataGridViewRow dr in gvbom.Rows)
            //{
            //    if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
            //    {
            //        dr.Cells[0].Value = null;
            //    }
            //}
        }

        private void addfabircinbomlist_Load(object sender, EventArgs e)
        {
            panel1.Visible = true;
            txtpreparedby.Text = Common.username1.ToUpper();
            control_tabindex();
            bind_book();
            bind_categoryname();
            ddlbookno.Focus();
            bind_bomlistbypending_FABRIC();
            if (_bookno > 0)
            {
                ddlbookno.Text = _bookno.ToString();
                ddlbookno.Focus();
                bind_createbomlist();
                bind_bomlistbypending_FABRIC();
            }
            this.WindowState = FormWindowState.Maximized;
           // gvbom.Rows.Add(true);
           // gvbom.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void control_tabindex()
        {
            ddlbookno.TabIndex = 0;
            ddlsubcategoryname.TabIndex = 1;
            txtetfno.TabIndex = 2;
            txtfabcolr.TabIndex = 3;
            txtfabbcr.TabIndex = 4;
            txtfabttqty.TabIndex = 5;
            txtfabconsup.TabIndex = 6;
            txtfabexcess.TabIndex = 7;
            ddlunitfabr.TabIndex = 8;
            txtfabcomp.TabIndex = 9;
            txtpqtyfabr.TabIndex = 10;
            txtpqtyfabr.TabIndex = 11;
            button2.TabIndex = 12;
            ddlbookno.TabIndex = 13;
        }

        private void bind_color()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("bindallcolor");
            if (dt.Rows.Count > 0)
            {


                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i]["color"].ToString());
                    txtfabcolr.AutoCompleteCustomSource = loc1;

                }


            }
            else { txtfabcolr.AutoCompleteCustomSource.Clear(); }

        }


        private void bind_book()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getbookinglistbyid("getbookingnumber", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                ddlbookno.DataSource = dt;
                ddlbookno.DisplayMember = "styleorderid";
                ddlbookno.ValueMember = "styleorderid";
                //bind_createbomlist();
            }
        }
        private void BIND_subcategoryname(Int32 p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GETALL("bindcategoryname");
            if (dt.Rows.Count > 0)
            {

                ddlsubcategoryname.DataSource = dt;
                ddlsubcategoryname.DisplayMember = "subcategoryname";
                ddlsubcategoryname.ValueMember = "trimssubcategoryid";

            }

        }



        private void bind_categoryname()
        {

            BIND_subcategoryname(Convert.ToInt32(1));

        }

        private void ddlcategoryname_SelectedIndexChanged(object sender, EventArgs e)
        {
            //BIND_subcategoryname(Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()));
        }

        private void txtfabconsup_TextChanged(object sender, EventArgs e)
        {
            if (txtfabexcess.Text == "")
            {
                txtfabexcess.Text = "0";
            }
            if (txtfabconsup.Text == "")
            {
                txtfabconsup.Text = "0";
            }
            Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));
            txttotalrunningyard.Text = Convert.ToString(Convert.ToDecimal(txtfabconsup.Text) * Convert.ToDecimal(txtfabttqty.Text));

        }

        private void txtfabexcess_TextChanged(object sender, EventArgs e)
        {
            if (txtfabexcess.Text == "")
            {
                txtfabexcess.Text = "0";
            }
            if (txtfabconsup.Text == "")
            {
                txtfabconsup.Text = "0";
            }
            Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));
        }

        private void txtfabconsup_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtfabcolr_Leave(object sender, EventArgs e)
        {
            ////lblavailablestockqty.Text = "";
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = null;
            //dt = bal.Getonthewaystock("GETONETHEWAYSTOCKDETAILS1");


            //DataView dv111 = new DataView();
            //dv111 = dt.DefaultView;
            //dv111.RowFilter = "ETFNO= '" + txtetfno.Text.Trim().ToUpper() + "'";
            //dt = dv111.ToTable();


            //DataView dv11 = new DataView();
            //dv11 = dt.DefaultView;
            //dv11.RowFilter = "color='" + txtfabcolr.Text.Trim().ToUpper() + "'";
            //dt = dv11.ToTable();
            //if (dt.Rows.Count > 0 && dt != null)
            //{
            //    //txtreserveqty.Enabled = true;
            //    //lblavv.Visible = true;
            //    //lblavailablestockqty.Text = dt.Rows[0]["AvailableQty"].ToString();
            //}
        }

        private void button1_Click(object sender, EventArgs e)
        {
            clear_fabricpanel();
        }

        private void ddlbookno_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlbookno.SelectedValue.ToString() != "System.Data.DataRowView" || ddlbookno.Text != "System.Data.DataRowView")
            //{

            //    bind_createbomlist();
            //    bind_bomlistbypending_FABRIC();
            //}
        }

        private void bind_createbomlist()
        {
            DataTable dt1 = new DataTable();
            DataTable dtmerge = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvorderlist.DataSource = null;
            dt1 = null;
            dt1 = bal.Getsubcategorynamebyid("getorderlistbybookno", Convert.ToInt32(ddlbookno.Text.ToString()));
            //dtmerge.Merge(dt1);
            if (dt1 != null && dt1.Rows.Count > 0)
            {
                //dtmain = dtmerge;
                gvorderlist.DataSource = dt1;
                //gvorderlist.Columns["orderqty"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                _styleoreritemid = Convert.ToInt32(dt1.Rows[0]["styleorderitemid"].ToString());
                gvorderlist.Columns["styleorderitemid"].Visible = false;
                //txtbuyername.Text = Common.username1.ToUpper();
                //txtpurchaseorderdate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
                Common.gridcolor1(gvorderlist);
            }
        }
        decimal _tqty = decimal.Zero;

        private void gvorderlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Int32 _orderqty = 0;
            txtfabttqty.Text = "0";
            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    _orderqty += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                    txtetfno.Text = rw.Cells["etfno"].Value.ToString();
                    txtfabcolr.Text = rw.Cells["color"].Value.ToString();
                    _styleoreritemid = Convert.ToInt32(rw.Cells["STYLEORDERITEMID"].Value.ToString());
                    txtfabttqty.Text = Convert.ToString(_orderqty.ToString());
                }
                txtfabbcr.Focus();
            }

        }


        private void gvorderlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvorderlist_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            //decimal totalAmount = decimal.Zero;
            //{
            //    try
            //    {
            //        if ((bool)this.gvorderlist[e.ColumnIndex, e.RowIndex].Value == true)
            //        {
            //            totalAmount = totalAmount - decimal.Parse(gvorderlist.Rows[gvorderlist.CurrentCell.RowIndex].Cells["dataGridViewTextBoxColumn3"].Value.ToString());
            //            txtfabttqty.Text = totalAmount.ToString();
            //        }
            //        else if ((bool)this.gvorderlist[e.ColumnIndex, e.RowIndex].Value == false)
            //        {
            //            totalAmount = totalAmount + decimal.Parse(gvorderlist.Rows[gvorderlist.CurrentCell.RowIndex].Cells["dataGridViewTextBoxColumn3"].Value.ToString());
            //            txtfabttqty.Text = totalAmount.ToString();
            //        }
            //    }
            //    catch { };
            //}
        }

        private void gvorderlist_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            //button3.PerformClick();
            Int32 _orderqty = 0;
            txtfabttqty.Text = "0";
            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    _orderqty += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                    txtetfno.Text = rw.Cells["etfno"].Value.ToString();
                    txtfabcolr.Text = rw.Cells["color"].Value.ToString();
                    _styleoreritemid = Convert.ToInt32(rw.Cells["STYLEORDERITEMID"].Value.ToString());
                    txtfabttqty.Text = Convert.ToString(_orderqty.ToString());
                }
                txtfabbcr.Focus();
            }
        }

        private void gvorderlist_CellValueChanged_1(object sender, DataGridViewCellEventArgs e)
        {

            //          Dim checked As Boolean = Boolean.Parse(dgv.CurrentRow.Cells(gCol.PlateIsLabeled).Value.ToString) = True
            //Dim targetSessionName As String = dgv.CurrentRow.Cells(gCol.SessionName).Value.ToString
            //Dim targetPlateBarcode As String = dgv.CurrentRow.Cells(gCol.PlateBarcode).Value.ToString
            //Dim targetAssayName As String = dgv.CurrentRow.Cells(gCol.AssayName).Value.ToString
            //For Each irow As DataGridViewRow In dgv.Rows
            //    If irow.Index <> dgv.CurrentRow.Index Then
            //        Dim PlateBarcode As String = irow.Cells(gCol.PlateBarcode).Value.ToString
            //        Dim AssayName As String = irow.Cells(gCol.AssayName).Value.ToString
            //        Dim SessionName As String = irow.Cells(gCol.SessionName).Value.ToString
            //        If PlateBarcode = targetPlateBarcode _
            //        And AssayName = targetAssayName _
            //        And SessionName = targetSessionName _
            //        Then
            //            irow.Cells(gCol.PlateIsLabeled).Value = checked
            //        End If
            //    End If
            //Next

            //foreach (DataGridViewRow row in gvorderlist.Rows)
            //{
            //    // number 3 represents the 4th column of dgv
            //    DataGridViewCheckBoxCell chk1 = row.Cells[0] as DataGridViewCheckBoxCell;
            //    if (Convert.ToBoolean(chk1.Value) == true)
            //    {
            //        MessageBox.Show("this cell checked");
            //    }
            //    else
            //    {
            //    }
            //}
        }

        private void gvorderlist_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            button3.PerformClick();
        }

        private void gvorderlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {

            //    If dgv.IsCurrentCellDirty Then
            //    dgv.CommitEdit(DataGridViewDataErrorContexts.Commit)
            //End If
            if (gvorderlist.IsCurrentCellDirty)
            {
                gvorderlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void ddlbookno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                bind_createbomlist();
                bind_bomlistbypending_FABRIC();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Int32 _orderqty = 0;
            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    _orderqty += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                    txtfabttqty.Text = Convert.ToString(_orderqty.ToString());
                }
            }
        }

        private void ddlbookno_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void txtetfno_TextChanged(object sender, EventArgs e)
        {
            txtfabcomp.Text = "";
            TXTWEIGHT.Text = ""; TXTWIDTH.Text = "";

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getbasicetfdetailsbyetfno("GETBASICETFDETAILS", txtetfno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                txtfabcomp.Text = dt.Rows[0]["composition"].ToString();
                TXTWEIGHT.Text = dt.Rows[0]["WEIGHT"].ToString();
                TXTWIDTH.Text = dt.Rows[0]["WIDTH"].ToString();
            }
        }

        private void txtetfno_Leave(object sender, EventArgs e)
        {
            txtfabcomp.Text = "";
            TXTWEIGHT.Text = ""; TXTWIDTH.Text = "";


            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getbasicetfdetailsbyetfno("GETBASICETFDETAILS", txtetfno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                txtfabcomp.Text = dt.Rows[0]["composition"].ToString();
                TXTWEIGHT.Text = dt.Rows[0]["WEIGHT"].ToString();
                TXTWIDTH.Text = dt.Rows[0]["WIDTH"].ToString();
            }

        }

        private void btnreservefromstock_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            if (Validation_BookingConfirmation().Equals(true))
            {
                foreach (DataGridViewRow dr1 in gvbom.Rows)
                {
                    if (dr1.Cells[0].Value != null)
                    {
                        Int32 _bomitemid = Convert.ToInt32(dr1.Cells["bomitemid"].Value.ToString());


                        try
                        {
                            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO RESERVE QTY FROM STOCK ?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                            {
                                int i = 0;
                                foreach (DataGridViewRow dr in gvbom.Rows)
                                {
                                    if (dr.Cells[0].Value != null)
                                    {
                                        i++;
                                    }
                                }
                                if (i > 1)
                                { MessageBox.Show("please select any one record"); break; }
                                if (i > 0)
                                {
                                    int[] OrderIdList = new int[i];
                                    int j = 0;
                                    foreach (DataGridViewRow dr in gvbom.Rows)
                                    {
                                        if (dr.Cells[0].Value != null)
                                        {
                                            OrderIdList[j] = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                            j++;
                                        }
                                    }
                                    if (j > 0)
                                    {
                                        BAL_booking bal = new BAL_booking();
                                        DataTable dt = new DataTable();
                                        dt = bal.getstocklistbyetfnoandcolor("getstocklistbyetfnoandcolor", dr1.Cells["ETFNO"].Value.ToString().Trim(), dr1.Cells["COLOR"].Value.ToString().Trim());
                                        if (dt.Rows.Count > 0)
                                        {
                                            fabric.reservefabricfrombom p = new garment_erp2.fabric.reservefabricfrombom();

                                            //p.mode = "Insert";
                                            p.OrderIdList = OrderIdList;
                                            p._mode = "RESERVE_BOMLIST";
                                            p._BOOKNO = Convert.ToInt32(ddlbookno.Text);
                                            p.Show();
                                            this.Close();
                                        }

                                        else
                                        {
                                            MessageBox.Show("No STOCK FOUND ! Selected Record !", "Error");

                                        }

                                    }
                                    else
                                    {
                                        MessageBox.Show("No record selected!", "Error");

                                    }
                                }
                                Clear_Grid_Check();
                            }
                        }
                        catch (Exception ex)
                        {
                            Clear_Grid_Check();
                            MessageBox.Show(ex.Message, "Error");
                        }

                    }
                }
            }
        }

        private void gvbom_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvbom.IsCurrentCellDirty)
            {
                gvbom.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            foreach (DataGridViewRow dr1 in gvbom.Rows)
            {
                if (dr1.Cells[0].Value != null)
                {
                    Int32 _bomitemid = Convert.ToInt32(dr1.Cells["bomitemid"].Value.ToString());
                    var chkstatus = (from x in context.createbomdetails
                                     where x.bomitemid == _bomitemid && x.status == "PENDING"
                                     select new
                                     {
                                         x.status
                                     }).ToList();

                    if (chkstatus.Count() > 0)
                    {


                        try
                        {
                            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO RESERVE QTY FROM ONTHEWAY PURCHASE ORDER?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                            {
                                int i = 0;
                                foreach (DataGridViewRow dr in gvbom.Rows)
                                {
                                    if (dr.Cells[0].Value != null)
                                    {
                                        i++;
                                    }
                                }
                                if (i > 0)
                                {
                                    int[] OrderIdList = new int[i];
                                    int j = 0;
                                    foreach (DataGridViewRow dr in gvbom.Rows)
                                    {
                                        if (dr.Cells[0].Value != null)
                                        {
                                            OrderIdList[j] = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                            j++;
                                        }
                                    }
                                    if (j > 0)
                                    {


                                        BAL_booking bal = new BAL_booking();
                                        DataTable dt = new DataTable();
                                        dt = bal.Getonthewaystock_byetfnocolor_CHECK("chkeckgetonthewayqtylist", dr1.Cells["ETFNO"].Value.ToString(), dr1.Cells["COLOR"].Value.ToString());
                                        if (dt.Rows.Count > 0)
                                        {
                                            fabric.reservefromonthewaystock p = new garment_erp2.fabric.reservefromonthewaystock();
                                            p.OrderIdList = OrderIdList;
                                            p._mode = "RESERVE_BOMLIST";
                                            p._bookno = Convert.ToInt32(ddlbookno.Text);
                                            p.Show();
                                            this.Close();
                                        }

                                        else
                                        {
                                            MessageBox.Show("ITEM DETAILS NOT FOUND ! PLEASE CHECK FABRIC REPORT ETF AND COLOR KEYWORD, Selected Record !", "Error");

                                        }

                                    }
                                    else
                                    {
                                        MessageBox.Show("No record selected!", "Error");

                                    }

                                }
                                Clear_Grid_Check1();
                            }
                        }
                        catch (Exception ex)
                        {
                            Clear_Grid_Check1();
                            MessageBox.Show(ex.Message, "Error");
                        }
                    }
                    else
                    {
                        MessageBox.Show("PLEASE CHECK STATUS!", "Error");
                        Clear_Grid_Check1();
                    }
                }
            }
        }
        private void sendingmailtomerchandiser(DataTable sendingmail)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = sendingmail;
            if (dt.Rows.Count > 0)
            {
                string _fromemailid = (dt.Rows[0]["USERNAME"].ToString());
                StringBuilder stringBuilder = new StringBuilder();

                string tab = "\t";

                StringBuilder sb = new StringBuilder();

                sb.AppendLine("<html>");
                sb.AppendLine(tab + "<body>");
                sb.AppendLine(tab + tab + "<table border=2>");

                // headers.
                sb.Append(tab + tab + tab + "<tr>");

                foreach (DataColumn dc in dt.Columns)
                {
                    sb.AppendFormat("<td>{0}</td>", dc.ColumnName);
                }

                sb.AppendLine("</tr>");

                // data rows
                foreach (DataRow dr in dt.Rows)
                {
                    sb.Append(tab + tab + tab + "<tr>");

                    foreach (DataColumn dc in dt.Columns)
                    {
                        string cellValue = dr[dc] != null ? dr[dc].ToString() : "";
                        sb.AppendFormat("<td>{0}</td>", cellValue);
                    }

                    sb.AppendLine("</tr>");
                }

                sb.AppendLine(tab + tab + "</table>");
                sb.AppendLine(tab + "</body>");
                sb.AppendLine("</html>");
                string _companyid = Common.companyid;
                try
                {
                    SmtpClient client = new SmtpClient("smtp.fashionsforever.ae");
                    client.Port = 587;
                    client.EnableSsl = false;
                    client.Timeout = 100000;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = true;
                    client.Credentials = new NetworkCredential(
                      "erp@fashionsforever.ae", "sohel007");
                    MailMessage msg = new MailMessage();
                    //_fromemailid
                    msg.To.Add("merchandising3@eurotrs.ae" + "," + Common.companyid);
                    msg.From = new MailAddress("erp@fashionsforever.ae");
                    msg.Subject = "FABRIC PURCHASE ORDER REQUEST";
                    //msg.Body = "demo";
                    msg.IsBodyHtml = true;
                    msg.Body = sb.ToString();

                    //msg.Body = stringBuilder.ToString();
                    //mail.Body = "<html><body><p><font color=blue>ERP - DEMO</font></p><br>"
                    //+ "<tr><td>USER NAME </td><TD>" + Common.username1 + "</TD></tr></ul></b></font></body></html>";
                    //+"<tr><td colospan=2>THIS MAIL SENT(AUTO) FROM ERP SYSTEM</td></tr></ul></b></font></body></html>";

                    client.Send(msg);
                    MessageBox.Show("Successfully Sent Message.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal1 = new BAL_booking();

            try
            {
                if (Validation_BookingConfirmation().Equals(true))
                {
                    if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want to send requisition to fabric dept. ?", "Requisition FOR Purchase Fabric Goods?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {
                        Int32 _lpoitemid = 0;
                        Int32 _bookno = 0;
                        foreach (DataGridViewRow dr in gvbom.Rows)
                        {
                            if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                            {
                                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                                {
                                    _bookno = Convert.ToInt32(dr.Cells["styleorderid"].Value.ToString());


                                    var getitembookeddetails = (from x in context.createbomdetails
                                                                where x.bomitemid == Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString())
                                                                select x).ToList();
                                    if (getitembookeddetails.Count() > 0)
                                    {
                                        foreach (createbomdetail bitem in getitembookeddetails)
                                        {
                                            bitem.status = "ORDER PLACE";
                                        }
                                        try
                                        {
                                            context.SubmitChanges();

                                            DataTable dtsend = new DataTable();
                                            dtsend = bal1.IU_bomlist("SENDINGMAILTOFABRICDEPTBYBOMITEMID", Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString()));
                                            sendingmerg.Merge(dtsend);


                                        }
                                        catch (Exception e1)
                                        {
                                            Console.WriteLine(e1);
                                        }


                                    }
                                }
                            }
                        }
                        MessageBox.Show("SELECTED ITEM ORDER PLACED", "FABRIC ORDER", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //sendEMailThroughOUTLOOK(Convert.ToInt32(_bookno), Session["companyid"].ToString());
                        //sendEMailThroughOUTLOOK(Convert.ToInt32(_bookno), Common.companyid);

                    }
                    bind_createbomlist();
                    bind_bomlistbypending_FABRIC();
                    //bind_bomlistbypending();
                    //bind_fabric(txtSupplierName.Text);
                    sendingmailtomerchandiser(sendingmerg);
                    //BAL_booking bal = new BAL_booking();
                    //DataTable dt = new DataTable();
                    //DataTable dt1 = new DataTable();
                    //dt = bal.getcolorwiseqty("bindfabric_pending_all1", Common.UserID);
                    //gvbom.DataSource = null;
                    //if (dt.Rows.Count > 0)
                    //{
                    //    gvbom.DataSource = dt;
                    //    Common.gridcolor1(gvbom);
                    //    gvbom.Columns["bomitemid"].Visible = false;
                    //}
                    Clear_Grid_Check1();

                }
            }


            catch (Exception ex)
            {
                Clear_Grid_Check1();
                MessageBox.Show(ex.Message, "Error");

            }
        }

        private void gvbom_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            gvavailabelstock.Columns.Clear();

            if (e.ColumnIndex == gvbom.Columns["btnorderplace"].Index && e.RowIndex >= 0)
            {
                erpdbDataContext context = new erpdbDataContext();
                BAL_booking bal1 = new BAL_booking();

                try
                {
                    if (Validation_BookingConfirmation().Equals(true))
                    {
                        if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want to send requisition to fabric dept. ?", "Requisition FOR Purchase Fabric Goods?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                        {
                            Int32 _bookno = 0;
                            Int32 _BOMITEMID = 0;
                            _bookno = Convert.ToInt32(gvbom["styleorderid", e.RowIndex].Value.ToString());
                            _BOMITEMID = Convert.ToInt32(gvbom["BOMITEMID", e.RowIndex].Value.ToString());


                            var getitembookeddetails = (from x in context.createbomdetails
                                                        where x.bomitemid == Convert.ToInt32(_BOMITEMID)
                                                        select x).ToList();
                            if (getitembookeddetails.Count() > 0)
                            {
                                foreach (createbomdetail bitem in getitembookeddetails)
                                {
                                    bitem.status = "ORDER PLACE";
                                    context.SubmitChanges();

                                }
                                try
                                {

                                    DataTable dtsend = new DataTable();
                                    dtsend = bal1.IU_bomlist("SENDINGMAILTOFABRICDEPTBYBOMITEMID", Convert.ToInt32(_BOMITEMID));
                                    sendingmerg.Merge(dtsend);


                                }
                                catch (Exception e1)
                                {
                                    Console.WriteLine(e1);
                                }


                            }
                            MessageBox.Show("SELECTED ITEM ORDER PLACED", "FABRIC ORDER", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //sendEMailThroughOUTLOOK(Convert.ToInt32(_bookno), Session["companyid"].ToString());
                            //sendEMailThroughOUTLOOK(Convert.ToInt32(_bookno), Common.companyid);

                        }
                        bind_createbomlist();
                        bind_bomlistbypending_FABRIC();
                        sendingmailtomerchandiser(sendingmerg);

                        Clear_Grid_Check1();

                    }
                }


                catch (Exception ex)
                {
                    Clear_Grid_Check1();
                    MessageBox.Show(ex.Message, "Error");

                }

            }
            else if (e.ColumnIndex == gvbom.Columns["btnEdit"].Index && e.RowIndex >= 0)
            {

                Int32 _bookno = 0;
                Int32 _BOMITEMID = 0;
                _bookno = Convert.ToInt32(gvbom["styleorderid", e.RowIndex].Value.ToString());
                _BOMITEMID = Convert.ToInt32(gvbom["BOMITEMID", e.RowIndex].Value.ToString());


                getdetailsbybomid_fabric(_BOMITEMID);
                Calculate_totalqty_fabric(Convert.ToDecimal(txtfabconsup.Text), Convert.ToDecimal(txtfabexcess.Text));



            }

            else if (e.ColumnIndex == gvbom.Columns["btnreserveqty_new"].Index && e.RowIndex >= 0)
            {
                string _ETFNO = string.Empty;
                _ETFNO = (gvbom["ETFNO", e.RowIndex].Value.ToString().Trim());
                string _COLOR = string.Empty;
                _COLOR = (gvbom["COLOR", e.RowIndex].Value.ToString().Trim());
                textBox1.Text = _ETFNO.ToString();
                txtcolor.Text = _COLOR.ToString();
                txtbookno.Text = ddlbookno.Text;
                textBox2.Text = (gvbom["pono", e.RowIndex].Value.ToString().Trim());
                Int32 _BOMITEMID = 0;
                _BOMITEMID = Convert.ToInt32(gvbom["BOMITEMID", e.RowIndex].Value.ToString());
                lblbomitemid.Text = _BOMITEMID.ToString();
                lblbomqty.Text = Convert.ToString(gvbom["totalqty", e.RowIndex].Value.ToString());
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();

                try
                {
                    dt = bal.getbalfbstocklistbyetfnoandcolor("getbalfbstocklistbyetfnoandcolor", _ETFNO, _COLOR);

                    if (dt.Rows.Count > 0)
                    {
                        gvavailabelstock.DataSource = dt;
                        pnlReservation.Visible = true;

                        DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                        gvavailabelstock.Columns.Add(btn);
                        btn.HeaderText = "Buy";
                        btn.Text = "Buy";
                        btn.Name = "btnbuy";
                        btn.UseColumnTextForButtonValue = true;
                        btn.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                        btn.DefaultCellStyle.BackColor = Color.Bisque;


                    }

                    else
                    {
                        gvavailabelstock.Columns.Clear(); pnlReservation.Visible = false;
                        MessageBox.Show("No STOCK FOUND ! Selected Record !", "Error");

                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error");
                }


                //}
            }
        }
        private void RBTSTCUT_CheckedChanged(object sender, EventArgs e)
        {
            if (RBTSTCUT.Checked == true)
            {
                PNLJOBORDER.Visible = false;

            }
            else if (RBTSTCUT.Checked == false)
            {
                PNLJOBORDER.Visible = false;
            }
        }

        private void RBTBAISCUT_CheckedChanged(object sender, EventArgs e)
        {
            if (RBTBAISCUT.Checked == true)
            {
                PNLJOBORDER.Visible = true;

            }
            else if (RBTBAISCUT.Checked == false)
            {
                PNLJOBORDER.Visible = false;
            }

        }

        private void TXTSIZEINCH_TextChanged(object sender, EventArgs e)
        {
            txtsize.Text = Convert.ToString(Convert.ToDecimal(25.4) * Convert.ToDecimal(TXTSIZEINCH.Text));
        }

        private void txtwidthinch_TextChanged(object sender, EventArgs e)
        {
            txtwidthinmm.Text = Convert.ToString(Convert.ToDecimal(25.4) * Convert.ToDecimal(txtwidthinch.Text));
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                panel4.Visible = true;
            }
            else if (checkBox1.Checked == false)
            {
                panel4.Visible = false;
            }
        }

        private void txtsize_TextChanged(object sender, EventArgs e)
        {
            if (txtsize.Text != "")
            {
                decimal _noofrunningyardperyard = decimal.Zero;
                decimal _needtobiascut = decimal.Zero;
                _noofrunningyardperyard = Convert.ToDecimal((Convert.ToDecimal(txtwidthinmm.Text)) - (200));
                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2) / Convert.ToDecimal(txtsize.Text);

                _needtobiascut = Convert.ToDecimal(txttotalrunningyard.Text) / (_noofrunningyardperyard);
                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                _needtobiascut = decimal.Round(_needtobiascut, 2);

                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                txtrunningyardperyard.Text = _noofrunningyardperyard.ToString();
                txtbiascut.Text = _needtobiascut.ToString();
            }

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private string VerifyNumeric(string text)
        {
            double value = 0;
            double.TryParse(text, out value);
            return value.ToString(); // could format here too.
        }

        private void txtfabexcess_Leave(object sender, EventArgs e)
        {
            txtfabexcess.Text = VerifyNumeric(txtfabexcess.Text);
            if (Convert.ToInt32(txtfabexcess.Text) > 5)
            {
                MessageBox.Show("Not Allowed more then 5 digit...!!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtfabexcess.Focus();
            }
        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            string _lpono_oldstock = string.Empty;
            string _gmtdate = string.Empty;

            var getgmtdate = (from x in context.generatepos
                              where x.bookno == txtbookno.Text.Trim()
                              select new
                              {
                                  x.garmentdeleverdate
                              }).ToList();
            if (getgmtdate.Count() > 0) { _gmtdate = getgmtdate[0].garmentdeleverdate.Trim(); }
            App_Code.fabricreservefromstockbymerch f = new garment_erp2.App_Code.fabricreservefromstockbymerch()
            {
                bookno = Convert.ToInt32(txtbookno.Text),
                date = DateTime.Now,
                pono = textBox2.Text,
                regid = Common.UserID,
                remark = txtremark.Text.Trim().ToUpper(),
                //reserveid = Convert.ToInt32(getupdatestock[0].fstockid),
                reserveqty = Convert.ToInt32(_txtResqty.Text.Trim()),
                status = "RESERVE",
                bomitemid = Convert.ToInt32(lblbomitemid.Text),
                reservetype = "STOCK",
                lpono = _txtlpono.Text.Trim(),
                garmentdeleverdate = _gmtdate.Trim(),

            };
            context.fabricreservefromstockbymerches.InsertOnSubmit(f);
            context.SubmitChanges();
            if (f.reservestockid > 0)
            {

                var getbomupdate = (from x in context.createbomdetails
                                    where x.bomitemid == Convert.ToInt32(lblbomitemid.Text)
                                    select x).ToList();

                if (getbomupdate.Count() > 0)
                {
                    if ((Convert.ToDecimal(lblbomqty.Text) - Convert.ToDecimal(_txtResqty.Text)) <= 0)
                    {
                        foreach (App_Code.createbomdetail c in getbomupdate)
                        {
                            c.reserveid = f.reservestockid;
                            c.itemreferencename = c.itemreferencename + "   STOCK LPO : " + _txtlpono.Text.Trim();
                            c.status = "RESERVE";
                            c.totalqty = decimal.Zero;
                            c.reserveqty = c.reserveqty + Convert.ToInt32(_txtResqty.Text);

                            context.SubmitChanges();
                        }
                    }
                    else
                    {
                        foreach (App_Code.createbomdetail c in getbomupdate)
                        {
                            c.reserveid = f.reservestockid;
                            c.itemreferencename = c.itemreferencename + "   STOCK LPO :" + _lpono_oldstock;
                            c.status = "PENDING";
                            c.totalqty = Convert.ToDecimal(Convert.ToDecimal(lblbomqty.Text) - Convert.ToDecimal(_txtResqty.Text));
                            c.reserveqty = c.reserveqty + Convert.ToInt32(_txtResqty.Text);
                            context.SubmitChanges();
                        }
                    }
                }
            }

            MessageBox.Show(_txtResqty.Text + "  RESERVED FROM STOCK,STOCK UPDATED");
            bind_createbomlist();
            bind_bomlistbypending_FABRIC();

            pnlReservation.Visible = false;
        }

        private void pnlReservation_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void gvavailabelstock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvavailabelstock.Columns["btnbuy"].Index && e.RowIndex >= 0)
            {
                string _lpono = string.Empty;
                _lpono = (gvavailabelstock["lpono", e.RowIndex].Value.ToString().Trim());
                _txtlpono.Text = _lpono.Trim();
                txtremark.Text = "stock qty reserve from lpono :" + _txtlpono.Text + " etfno :" + txtetfno.Text + " color :" + txtcolor.Text.Trim();
                txtremark.ReadOnly = true;
                _txtlpono.ReadOnly = true;
                _txtstockqty.Text = (gvavailabelstock["qty", e.RowIndex].Value.ToString().Trim());
                _txtstockqty.ReadOnly = true;

            }
        }

        private void txtavailabelqty_TextChanged(object sender, EventArgs e)
        {

        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void gvavailabelstock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void _txtResqty_TextChanged(object sender, EventArgs e)
        {
            txtremark.Text = "Stock Qty Reserve From Lpono :" + _txtlpono.Text + " Etfno :" + txtetfno.Text + " Color :" + txtcolor.Text.Trim() + "ReserveQty : " + _txtResqty.Text.Trim();
            _txtbalqty.Text = "0";
            _txtbalqty.Text = Convert.ToString(Convert.ToDecimal(_txtstockqty.Text.Trim()) - Convert.ToDecimal(_txtResqty.Text.Trim()));
            _txtbalqty.ReadOnly = true;
            if (Convert.ToDecimal(_txtbalqty.Text.Trim()) < 0)
            {
                MessageBox.Show("STOCK NON NAGATIVE NOT ALLOWED., PLEASE CHECK LPO  STOCK QTY AND RESERVE QTY ");
                _txtResqty.Focus();
                _txtResqty.SelectAll();
            }

        }

        private void button8_Click(object sender, EventArgs e)
        {
            pnlReservation.Visible = false;
        }
    }
}
