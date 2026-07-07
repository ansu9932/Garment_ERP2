using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using System.Net;
using System.Net.Mail;
using garment_erp2.App_Code;

namespace garment_erp2.sample
{
    public partial class trimsreservefromstock : Form
    {
        public string _etfno;
        decimal _RESERVEQTY = decimal.Zero;
        Int32 _FSTOCKID = 0;
        public decimal _requiredqty = decimal.Zero;
        public decimal _avqty = decimal.Zero;
        public string _COLOR = "";
        public int[] OrderIdList;
        Int32 _bomitemid = 0;
        DataTable main = new DataTable();
        DataTable main1 = new DataTable();
        string ffstockid = "";
        public string _mode = string.Empty;
        erpdbDataContext context = new erpdbDataContext();
        public DataTable dtstock = new DataTable();


        public trimsreservefromstock()
        {
            InitializeComponent();
        }

        private void trimsreservefromstock_Load(object sender, EventArgs e)
        {
            txtsearchlpono.Visible = false;
            label6.Visible = false;
            if (_mode == "ONTHEWAYRESERVE")
            {
                txtsearchlpono.Visible = true;
                label6.Visible = true;

                DataTable dt1 = new DataTable();
                DataTable dt2 = new DataTable();
                DataTable dtmerge = new DataTable();
                DataTable merg = new DataTable();
                DataTable stock = new DataTable();
                BAL_booking bal = new BAL_booking();
                int grvitemid = 0;
                //stock = null;
                //dtmerge = null;
                gvbomlist.DataSource = null;
                gvtrimsstock.DataSource = null;

                for (int i = 0; i < OrderIdList.Length; i++)
                {
                    grvitemid = Convert.ToInt32(OrderIdList[i].ToString());
                    dt1 = bal.getbookinglistbyid("getbomlistbypendingbyuserid11", grvitemid);
                    //dt = bal.Getsubcategorynamebyid("getbomlistbypendingbyuserid", Convert.ToInt32(ddlbookno.Text));
                    if (dt1.Rows.Count > 0)
                    {
                        main1.Merge(dt1);

                        gvbomlist.DataSource = main1;
                        Common.gridcolor1(gvbomlist);
                    }

                }
            }
            else
            {
                bind_orderitemlist();
            }

        }
        private void bind_orderitemlist()
        {

            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dtmerge = new DataTable();
            DataTable merg = new DataTable();
            DataTable stock = new DataTable();
            BAL_booking bal = new BAL_booking();
            int grvitemid = 0;
            //stock = null;
            //dtmerge = null;
            gvbomlist.DataSource = null;
            gvtrimsstock.DataSource = null;

            if (OrderIdList != null)
            {
                for (int i = 0; i < OrderIdList.Length; i++)
                {
                    grvitemid = Convert.ToInt32(OrderIdList[i].ToString());
                    dt1 = bal.getbookinglistbyid("getbomlistbypendingbyuserid11", grvitemid);
                    //dt = bal.Getsubcategorynamebyid("getbomlistbypendingbyuserid", Convert.ToInt32(ddlbookno.Text));
                    if (dt1.Rows.Count > 0)
                    {
                        main1.Merge(dt1);

                        gvbomlist.DataSource = main1;
                        Common.gridcolor1(gvbomlist);
                        Common.GETPONOBYITEMID(Convert.ToInt32(dt1.Rows[0]["styleorderitemid"].ToString()));
                        gvtrimsstock.DataSource = null;
                        bal = new BAL_booking();
                        DataTable dt = new DataTable(); dt = null;
                        dt = bal.getbookinglistbyid("GETSTOCKLIBYITEMID", Convert.ToInt32(dt1.Rows[0]["ITEMID"].ToString()));

                        //var getstockitem = (from x in context.trimsgoodsreceiveditemdetails
                        //                    where x.itemname == dt1.Rows[i1]["subcategoryname"].ToString() && x.itemreferencename == dt1.Rows[i1]["itemreferencename"].ToString() && x.receivedqty > 0
                        //                    select new
                        //                    {
                        //                        x.date,
                        //                        x.grvno,
                        //                        x.grvitemid,
                        //                        x.invoiceno,
                        //                        x.itemname,
                        //                        x.itemreferencename,
                        //                        x.lpono,
                        //                        x.receivedqty,
                        //                        x.unitinqty,
                        //                        x.purchasename,
                        //                        x.shadereferencename,
                        //                        x.size,
                        //                        x.stylename,
                        //                        x.color,
                        //                        x.composition,
                        //                        x.currencyname,
                        //                        x.stockstatus
                        //                    }).ToList();
                        gvtrimsstock.DataSource = dt;


                        if (dtstock.Rows.Count > 0)
                        {
                            gvtrimsstock.DataSource = dtstock;
                        }
                        Common.gridcolor1(gvtrimsstock);

                    }
                }
            }
        }
        private void bind_orderitemlist1()
        {

            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dtmerge = new DataTable();
            DataTable merg = new DataTable();
            DataTable stock = new DataTable();
            BAL_booking bal = new BAL_booking();
            int grvitemid = 0;
            //stock = null;
            //dtmerge = null;
            gvbomlist.DataSource = null;
            gvtrimsstock.DataSource = null;
            for (int i = 0; i < OrderIdList.Length; i++)
            {
                grvitemid = Convert.ToInt32(OrderIdList[i].ToString());
                dt1 = bal.IU_fabricdetails3("getbomlistbypendingbyuserid11_new", grvitemid);
                //dt = bal.Getsubcategorynamebyid("getbomlistbypendingbyuserid", Convert.ToInt32(ddlbookno.Text));
                if (dt1.Rows.Count > 0)
                {
                    main1.Merge(dt1);

                    gvbomlist.DataSource = main1;
                    //lblbookno.Text = dt1.Rows[0]["BOOKNO"].ToString();
                    //lblbomitemid.Text = dt1.Rows[0]["bomitemid"].ToString();
                    //lblrequiredqty.Text = dt1.Rows[0]["TOTALQTY"].ToString();
                    gvtrimsstock.DataSource = null;

                }
            }

        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvtrimsstock_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvtrimsstock.IsCurrentCellDirty)
            {
                gvtrimsstock.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvtrimsstock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //button3.PerformClick();

            //lblstockqty.Text = "0";

            if (_mode == "ONTHEWAYRESERVE")
            {
                decimal _orderqty = decimal.Zero;
                foreach (DataGridViewRow rw in gvtrimsstock.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        _orderqty += Convert.ToDecimal(rw.Cells["PUR QTY"].Value.ToString());
                        TXTRESERVEQTY.Text = Convert.ToString(_orderqty.ToString());
                        _FSTOCKID = Convert.ToInt32(rw.Cells["LPOITEMID"].Value);
                        lblavailableqty.Text = Convert.ToString(_orderqty.ToString());
                    }

                }
            }
            else
            {
                decimal _orderqty = decimal.Zero;
                foreach (DataGridViewRow rw in gvtrimsstock.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        _orderqty += Convert.ToDecimal(rw.Cells["receivedqty"].Value.ToString());
                        TXTRESERVEQTY.Text = Convert.ToString(_orderqty.ToString());
                        _FSTOCKID = Convert.ToInt32(rw.Cells["grvitemid"].Value);
                        lblavailableqty.Text = Convert.ToString(_orderqty.ToString());
                    }

                }
            }
        }

        private void gvbomlist_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1)
            {
                int num1;
                int num2;
                string _availalbleqty = "";
                object val1 = (object)gvbomlist.Rows[e.RowIndex].Cells[1].Value;
                object val2 = gvbomlist.Rows[e.RowIndex].Cells["receivedqty"].Value;
                if (Convert.ToInt32(val1) > 1)
                {

                    if (Convert.ToDecimal(val1) > 0)
                    {
                        gvbomlist.Rows[e.RowIndex].Cells["receivedqty"].Value = Convert.ToInt32(val2) - Convert.ToInt32(val1);
                        //gvpowiseqty.Rows[e.RowIndex].Cells[4].Value = num1 - num2;
                    }
                    else
                    {
                        gvbomlist.Rows[e.RowIndex].Cells["receivedqty"].Value = "Invalid Numbers";
                    }
                }
                else
                {
                    gvbomlist.Rows[e.RowIndex].Cells["receivedqty"].Value = "Invalid Numbers";
                }
            }
        }
        public string getcompanyname(string id)
        {
            DataTable dt = new DataTable();
            string _emailid = "";
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var all = (from x in context.registrations
                       where x.username == id.Trim()
                       select new
                       {
                           x.companyid
                       }).ToList();
            if (all.Count() > 0)
            {
                _emailid = all[0].companyid.Trim();
            }
            return _emailid;
        }
        private void btnsave_Click(object sender, EventArgs e)
        {
            if (_mode == "ONTHEWAYRESERVE")
            {
                trimsreservefromstockbymerch m = new trimsreservefromstockbymerch()
                {
                    //bomitemid = c1.bomitemid,
                    date = DateTime.Now,
                    pono = txtpono.Text.Trim(),
                    bookno = Convert.ToInt32(lblbookno.Text),
                    regid = Common.UserID,
                    reserveqty = Convert.ToInt32(TXTRESERVEQTY.Text),
                    status = "RESERVE",
                    reserveid = Convert.ToInt32(0),
                    bomitemid = Convert.ToInt32(lblbomitemid.Text),
                    remark = TXTREMARK.Text.ToUpper(),
                    reservetype = "ONTHEWAY",
                    lpono = Convert.ToInt32(txtsearchlpono.Text),


                };
                context.trimsreservefromstockbymerches.InsertOnSubmit(m);
                context.SubmitChanges();

                if (m.reservestockid > 0)
                {
                    foreach (DataGridViewRow dr in gvtrimsstock.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            var updatestock = (from x in context.trimsorderitemdetails
                                               where x.lpoitemid == Convert.ToInt32(dr.Cells["lpoitemid"].Value)
                                               select x).ToList();
                            if (updatestock.Count() > 0)
                            {
                                decimal _VALU = Convert.ToDecimal(updatestock[0].RESERVEQTY) - Convert.ToDecimal(dr.Cells[1].Value);
                                foreach (trimsorderitemdetail stock in updatestock)
                                {
                                    stock.RESERVEQTY = Convert.ToInt32(Convert.ToDecimal(updatestock[0].RESERVEQTY) - Convert.ToDecimal(dr.Cells[1].Value));
                                    context.SubmitChanges();
                                }

                                var getbomupdate = (from x in context.createbomdetails
                                                    where x.bomitemid == Convert.ToInt32(lblbomitemid.Text)
                                                    select x).ToList();

                                if (getbomupdate.Count() > 0)
                                {
                                    if ((Convert.ToDecimal(txttotalqty.Text) - Convert.ToDecimal(TXTRESERVEQTY.Text)) <= 0)
                                    {
                                        foreach (createbomdetail c in getbomupdate)
                                        {
                                            c.reserveid = m.reservestockid;
                                            c.status = "RESERVE";
                                            c.totalqty = decimal.Zero;
                                            c.count = dr.Cells["size"].Value.ToString();
                                            c.reserveqty = c.reserveqty + Convert.ToInt32(TXTRESERVEQTY.Text.Trim());
                                            context.SubmitChanges();
                                        }
                                    }
                                    else
                                    {
                                        foreach (createbomdetail c in getbomupdate)
                                        {
                                            c.reserveid = m.reservestockid;
                                            c.status = "PENDING";
                                            c.count = dr.Cells["size"].Value.ToString();
                                            c.totalqty = Convert.ToDecimal(Convert.ToDecimal(txttotalqty.Text) - Convert.ToDecimal(dr.Cells[1].Value));
                                            c.reserveqty = c.reserveqty + Convert.ToInt32(TXTRESERVEQTY.Text.Trim());
                                            context.SubmitChanges();
                                        }
                                    }
                                }
                            }
                        }
                    }
                    //sendingmailtrims(m.reservestockid);
                    MessageBox.Show("QTY RESERVED FROM ONTHEWAY PURCHASE ORDER");
                    bind_orderitemlist();
                    if (gvtrimsstock.Rows.Count >= 0)
                    {
                        this.Close();
                    }

                }

            }
            else
            {
                trimsreservefromstockbymerch m = new trimsreservefromstockbymerch()
                {
                    //bomitemid = c1.bomitemid,
                    date = DateTime.Now,
                    pono = txtpono.Text.Trim(),
                    bookno = Convert.ToInt32(lblbookno.Text),
                    regid = Common.UserID,
                    reserveqty = Convert.ToInt32(TXTRESERVEQTY.Text),
                    status = "RESERVE",
                    reserveid = Convert.ToInt32(_FSTOCKID),
                    bomitemid = Convert.ToInt32(lblbomitemid.Text),
                    remark = TXTREMARK.Text.ToUpper(),
                    reservetype = "STOCK",

                };
                context.trimsreservefromstockbymerches.InsertOnSubmit(m);
                context.SubmitChanges();

                if (m.reservestockid > 0)
                {
                    foreach (DataGridViewRow dr in gvtrimsstock.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            var updatestock = (from x in context.trimsgoodsreceiveditemdetails
                                               where x.grvitemid == Convert.ToInt32(dr.Cells["grvitemid"].Value)
                                               select x).ToList();
                            if (updatestock.Count() > 0)
                            {
                                decimal _VALU = Convert.ToDecimal(updatestock[0].receivedqty) - Convert.ToDecimal(dr.Cells[1].Value);
                                foreach (trimsgoodsreceiveditemdetail stock in updatestock)
                                {
                                    stock.receivedqty = updatestock[0].receivedqty - Convert.ToDecimal(dr.Cells[1].Value);
                                    stock.totalamt = Convert.ToDecimal(_VALU) * stock.unitinprice;
                                    stock.totalaedamt = (Convert.ToDecimal(_VALU) * stock.unitinprice) * Convert.ToDecimal(3.675);
                                    context.SubmitChanges();
                                }

                                var getbomupdate = (from x in context.createbomdetails
                                                    where x.bomitemid == Convert.ToInt32(lblbomitemid.Text)
                                                    select x).ToList();

                                if (getbomupdate.Count() > 0)
                                {
                                    if ((Convert.ToDecimal(txttotalqty.Text) - Convert.ToDecimal(TXTRESERVEQTY.Text)) <= 0)
                                    {
                                        foreach (createbomdetail c in getbomupdate)
                                        {
                                            c.reserveid = m.reservestockid;
                                            c.status = "RESERVE";
                                            c.totalqty = decimal.Zero;
                                            c.count = dr.Cells["size"].Value.ToString();
                                            c.reserveqty = c.reserveqty + Convert.ToInt32(TXTRESERVEQTY.Text.Trim());
                                            context.SubmitChanges();
                                        }
                                    }
                                    else
                                    {
                                        foreach (createbomdetail c in getbomupdate)
                                        {
                                            c.reserveid = m.reservestockid;
                                            c.status = "PENDING";
                                            c.count = dr.Cells["size"].Value.ToString();
                                            c.totalqty = Convert.ToDecimal(Convert.ToDecimal(txttotalqty.Text) - Convert.ToDecimal(dr.Cells[1].Value));
                                            c.reserveqty = c.reserveqty + Convert.ToInt32(TXTRESERVEQTY.Text.Trim());
                                            context.SubmitChanges();
                                        }
                                    }
                                }
                            }
                        }
                    }
                    //sendingmailtrims(m.reservestockid);
                    MessageBox.Show("STOCK QTY RESERVED FROM STOCK");
                    this.Close();

                }
            }
        }

        private void sendingmailtrims(int p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dt = null;
            dt = bal.SUMMARYREPORT_commonstock("getreservestockbymerch", p);



            if (dt.Rows.Count > 0)
            {
                //string _fromemailid = getcompanyname(Common.Username1);
                StringBuilder stringBuilder = new StringBuilder();

                string tab = "\t";

                StringBuilder sb = new StringBuilder();

                sb.AppendLine("<html>");
                sb.AppendLine(tab + "<body>");
                sb.AppendLine(tab + tab + "<table border=1>");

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
                string _fromemailid = getcompanyname(Common.Username1);

                try
                {
                    SmtpClient client = new SmtpClient("smtp.fashions4ever.ae");
                    client.Port = 587;
                    client.EnableSsl = false;
                    client.Timeout = 100000;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = true;
                    client.Credentials = new NetworkCredential(
                      "erp@fashions4ever.ae", "sohel007");
                    MailMessage msg = new MailMessage();
                    //_fromemailid
                    msg.To.Add("trims_euro@fashions4ever.ae" + "," + _fromemailid);
                    msg.CC.Add("merchandising2@eurotrs.ae");
                    msg.From = new MailAddress("erp@fashions4ever.ae");
                    msg.Subject = "[ ITEMNAME : " + dt.Rows[0]["Itemname"].ToString() + " -> " + dt.Rows[0]["Itemreferencename"].ToString() + " ] " + " TRIMS RESERVE FROM STOCK ";
                    //msg.Body = "demo";
                    msg.IsBodyHtml = true;
                    msg.Body = sb.ToString().ToUpper();
                    client.Send(msg);
                    MessageBox.Show("Successfully Sent Message.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

        }
        private void bind_trimspending()
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = bal.IU_fabricdetails3("bindtrims_pending_all1", Common.UserID);
            gvbomlist.DataSource = null;

            if (dt.Rows.Count > 0)
            {
                gvbomlist.DataSource = dt;
                gvbomlist.Columns["bomitemid"].Visible = false;


                gvbomlist.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                gvbomlist.AllowUserToOrderColumns = true;


                gvbomlist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvbomlist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvbomlist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvbomlist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvbomlist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                gvbomlist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                gvbomlist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                this.gvbomlist.GridColor = Color.Black;
                this.gvbomlist.BorderStyle = BorderStyle.FixedSingle;
                this.gvbomlist.CellBorderStyle =
                    DataGridViewCellBorderStyle.Single;
                this.gvbomlist.RowHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;
                this.gvbomlist.ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;

            }
        }

        private void gvtrimsstock_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1)
            {
                if (_mode == "ONTHEWAYRESERVE")
                {
                    int num1;
                    int num2;
                    string _availalbleqty = "";
                    decimal _reserveqty = decimal.Zero;
                    foreach (DataGridViewRow dr in gvtrimsstock.Rows)
                    {
                        object val1 = (object)dr.Cells[1].Value;
                        object val2 = dr.Cells["PUR QTY"].Value;
                        if (val1 != null)
                        {


                            if (Convert.ToDecimal(val1) <= Convert.ToDecimal(val2))
                            {
                                //_reserveqty = Convert.ToDecimal(val1);

                                //gvpowiseqty.Rows[e.RowIndex].Cells["receivedqty"].Value = Convert.ToDecimal(val2) - Convert.ToDecimal(val1);
                                _reserveqty += Convert.ToDecimal(val1);

                                if (ffstockid != "")
                                    ffstockid = dr.Cells["LPOITEMID"].Value.ToString();
                                else
                                    ffstockid = ffstockid + "," + dr.Cells["LPOITEMID"].Value.ToString();

                                TXTRESERVEQTY.Text = _reserveqty.ToString();

                                ///txttotalqty.Text = Convert.ToString(Convert.ToInt32(txttotalqty.Text) + Convert.ToInt32(val1.ToString()));

                                //gvpowiseqty.Rows[e.RowIndex].Cells[4].Value = num1 - num2;
                            }
                            else
                            {
                                MessageBox.Show("INVALID NUMBER");
                                break;
                            }
                        }

                    }
                }
                else
                {
                    int num1;
                    int num2;
                    string _availalbleqty = "";
                    decimal _reserveqty = decimal.Zero;
                    foreach (DataGridViewRow dr in gvtrimsstock.Rows)
                    {
                        object val1 = (object)dr.Cells[1].Value;
                        object val2 = dr.Cells["receivedqty"].Value;
                        if (val1 != null)
                        {


                            if (Convert.ToDecimal(val1) <= Convert.ToDecimal(val2))
                            {
                                //_reserveqty = Convert.ToDecimal(val1);

                                //gvpowiseqty.Rows[e.RowIndex].Cells["receivedqty"].Value = Convert.ToDecimal(val2) - Convert.ToDecimal(val1);
                                _reserveqty += Convert.ToDecimal(val1);

                                if (ffstockid != "")
                                    ffstockid = dr.Cells["grvitemid"].Value.ToString();
                                else
                                    ffstockid = ffstockid + "," + dr.Cells["grvitemid"].Value.ToString();

                                TXTRESERVEQTY.Text = _reserveqty.ToString();

                                ///txttotalqty.Text = Convert.ToString(Convert.ToInt32(txttotalqty.Text) + Convert.ToInt32(val1.ToString()));

                                //gvpowiseqty.Rows[e.RowIndex].Cells[4].Value = num1 - num2;
                            }
                            else
                            {
                                MessageBox.Show("INVALID NUMBER");
                                break;
                            }
                        }

                    }
                }
            }

        }

        private void TXTRESERVEQTY_Leave(object sender, EventArgs e)
        {
            if (txttotalqty.Text == "") { txttotalqty.Text = "0"; }
            if (Convert.ToDecimal(lblavailableqty.Text) < Convert.ToDecimal(txttotalqty.Text))
            {
                MessageBox.Show("STOCK MUST NOT BE NAGATIVE");
                txttotalqty.Focus();
            }
            else
            {

                lblavailableqty.Text = Convert.ToString(Convert.ToDecimal(TXTRESERVEQTY.Text) - Convert.ToDecimal(txttotalqty.Text));
                lblrequiredqty.Text = Convert.ToString(Convert.ToDecimal(lblrequiredqty.Text) - Convert.ToDecimal(txttotalqty.Text));

            }

        }

        private void TXTSTOCKID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvtrimsstock.DataSource = null;
                var getstockitem = (from x in context.trimsgoodsreceiveditemdetails
                                    where x.grvitemid == Convert.ToInt32(TXTSTOCKID.Text)
                                    select new
                                    {
                                        x.date,
                                        x.grvno,
                                        x.grvitemid,
                                        x.invoiceno,
                                        x.itemname,
                                        x.itemreferencename,
                                        x.lpono,
                                        x.receivedqty,
                                        x.unitinqty,
                                        x.purchasename,
                                        x.shadereferencename,
                                        x.size,
                                        x.stylename,
                                        x.color,
                                        x.composition,
                                        x.currencyname,
                                        x.stockstatus
                                    }).ToList();
                gvtrimsstock.DataSource = getstockitem;
                Common.gridcolor1(gvtrimsstock);
            }
        }

        private void gvbomlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //button3.PerformClick();
            decimal _orderqty = decimal.Zero;
            //lblstockqty.Text = "0";
            foreach (DataGridViewRow rw in gvbomlist.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    txttotalqty.Text = (rw.Cells["totalqty"].Value.ToString());
                    lblbookno.Text = (rw.Cells["bookno"].Value.ToString());
                    lblbomitemid.Text = (rw.Cells["bomitemid"].Value.ToString());

                    txtpono.Text = Common.GETPONOBYITEMID(Convert.ToInt32((rw.Cells["styleorderitemid"].Value.ToString())));
                    txttotalqty.Text = (rw.Cells["TOTALQTY"].Value.ToString());
                    TXTREMARK.Text = txtpono.Text + "#  RESERVE FROM STOCK ";

                    //lblavailableqty.Text = Convert.ToString(_orderqty.ToString());
                }

            }
        }

        private void gvbomlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvbomlist.IsCurrentCellDirty)
            {
                gvbomlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void textBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //
                App_Code.erpdbDataContext context = new erpdbDataContext();
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.IU_bomlist2("getshadereffromstock", textBox1.Text.Trim());
                gvtrimsstock.DataSource = dt;

            }
        }

        private void txtsearchlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_forcastorder(Convert.ToInt32(txtsearchlpono.Text));
            }
        }

        private void bind_forcastorder(int p)
        {
            gvtrimsstock.DataSource = null;

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.GETPACKINGLISTbyhitid("getforcastbookinglistorder", p);
            if (dt.Rows.Count > 0)
            {
                gvtrimsstock.DataSource = dt;
                Common.gridcolor1(gvtrimsstock);

            }

        }

    }
}
