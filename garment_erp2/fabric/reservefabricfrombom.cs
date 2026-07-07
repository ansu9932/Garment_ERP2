using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.sample;
using System.Net.Mail;
using System.Net;

namespace garment_erp2.fabric
{
    public partial class reservefabricfrombom : Form
    {
        public string _etfno;
        decimal _RESERVEQTY = decimal.Zero;
        Int32 _FSTOCKID = 0;
        public decimal _requiredqty = decimal.Zero;
        public decimal _avqty = decimal.Zero;
        public string _COLOR = "";
        public int[] OrderIdList;
        string ffstockid = "";
        Int32 _bomitemid = 0;
        DataTable main = new DataTable();
        string _LPONO = "";
        public string _mode = string.Empty;
        public Int32 _BOOKNO = 0;
        App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

        public reservefabricfrombom()
        {
            InitializeComponent();
        }

        private void bind_orderitemlist()
        {
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dtmerge = new DataTable();
            DataTable merg = new DataTable();
            DataTable stock = new DataTable();
            BAL_booking bal = new BAL_booking();
            int bookitemid = 0;
            //stock = null;
            ////dtmerge = null;
            //gvbomlist.DataSource = null;
            //gvavailabelstock.DataSource = null;
            //for (int i = 0; i < OrderIdList.Length; i++)
            //{
            //    bookitemid = Convert.ToInt32(OrderIdList[i].ToString());
            //    dt1 = bal.getcolorwiseqty("getbomlistbyid", bookitemid);

            //    if (dt1.Rows.Count > 0)
            //    {
            //        gvbomlist.DataSource = dt1;
            //        lblrequiredqty.Text = dt1.Rows[0]["totalqty"].ToString();

            //        gvbomlist.Columns["styleorderitemid"].Visible = false;
            //        gvbomlist.Columns["bomitemid"].Visible = false;

            //        txtbookno.Text = dt1.Rows[0]["styleorderid"].ToString();
            //        txtetfno.Text = dt1.Rows[0]["etfno"].ToString();
            //        txtcolor.Text = dt1.Rows[0]["color"].ToString();
            //        //Availableqty
            //        dt2 = bal.getbomdetailsbybookandpowise("getstockbyetfnoandcolor", dt1.Rows[0]["etfno"].ToString(), dt1.Rows[0]["color"].ToString());
            //        if (dt2.Rows.Count > 0)
            //        {
            //            main = dt2;
            //            txtavailabelqty.Text = dt2.Rows[0]["PHYSICALQTY"].ToString();
            //            gvavailabelstock.DataSource = dt2;
            //            _bomitemid = Convert.ToInt32(dt1.Rows[0]["bomitemid"].ToString());
            //            _avqty = Convert.ToDecimal(txtavailabelqty.Text);
            //            //_FSTOCKID = Convert.ToInt32(dt2.Rows[0]["fstockid"].ToString());
            //        }
            //        else
            //        {
            //            MessageBox.Show("Not Available Stock");
            //        }
            //    }
            //}5

        }
        private void reservefabricfrombom_Load(object sender, EventArgs e)
        {
            //bind_orderitemlist();

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getetfno = (from x in context.createbomdetails
                            where x.bomitemid == Convert.ToInt32(OrderIdList[0])
                            select new
                            {
                                x.etfno,
                                x.color,
                                x.totalqty,
                                x.styleorderid,
                                x.bomitemid,
                                x.pono,

                            }).ToList();
            if (getetfno.Count() > 0)
            {
                var getpono = (from x in context.generatepos
                               where x.bookno == getetfno[0].styleorderid.Value.ToString()
                               select new
                               {
                                   x.pono,
                               }).ToList();

                _etfno = getetfno[0].etfno;
                _COLOR = getetfno[0].color;
                lblbomqty.Text = getetfno[0].totalqty.ToString();
                txtetfno.Text = _etfno;
                txtcolor.Text = _COLOR.ToString();
                txtbookno.Text = getetfno[0].styleorderid.Value.ToString();
                //txtpono.Text = getpono[0].pono.ToString();
                lblbomitemid.Text = getetfno[0].bomitemid.ToString();

            }
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.getbalfbstocklistbyetfnoandcolor("getbalfbstocklistbyetfnoandcolor", _etfno, _COLOR);
            if (dt.Rows.Count > 0)
            {


                gvavailabelstock.DataSource = dt;
                Common.gridcolor1(gvavailabelstock);
            }

            else
            {
                //MessageBox.Show("Stock must not be negative, Please enter proper used quantity!", "Error");
                MessageBox.Show("Not Available Stock");
                if (_mode == "RESERVE_BOMLIST")
                {

                    sample.addfabircinbomlist f = new addfabircinbomlist();
                    this.Close();
                    f.Show();
                }
                else
                {
                    sample.fabricrequesttobuyerform f = new fabricrequesttobuyerform();
                    this.Close();
                    f.Show();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            //if (gvavailabelstock.Rows[e.RowIndex].Cells["QTY"].Value.ToString() != "Index was out of range. Must be non-negative and less than the size of the collection.Parameter name: index")
            //{
            //    string PinInGrid = gvavailabelstock.Rows[e.RowIndex].Cells["QTY"].Value.ToString();
            //    //_FSTOCKID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["fstockid"].Value.ToString());
            //    _RESERVEQTY = _RESERVEQTY + Convert.ToDecimal(PinInGrid);
            //    txtavailabelqty.Text = _RESERVEQTY.ToString();
            //}

        }
        private bool Validation_FabricReserve()
        {
            bool flag = false;

            try
            {

                if (txtbookno.Text.ToString().Trim() == "" || txtbookno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Booking number!"); txtbookno.Focus();
                }
                else if (txtpono.Text.ToString().Trim() == "" || txtpono.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PONO!"); txtpono.Focus();
                }
                else if (txtcolor.Text.ToString().Trim() == "" || txtcolor.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Color!"); txtcolor.Focus();
                }
                else if (txtremark.Text.ToString().Trim() == "" || txtremark.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Remark!"); txtremark.Focus(); ;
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
        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            decimal _availabelreserveqty = decimal.Zero;
            decimal _reserveqty_booked = decimal.Zero;
            string _lpono_oldstock = string.Empty;
            string _gmtdate = string.Empty;

            var getgmtdate = (from x in context.generatepos
                              where x.bookno == txtbookno.Text.Trim()
                              select new
                              {
                                  x.garmentdeleverdate
                              }).ToList();
            if (getgmtdate.Count() > 0) { _gmtdate = getgmtdate[0].garmentdeleverdate.Trim(); }

            if (Validation_FabricReserve().Equals(true))
            {
                App_Code.fabricreservefromstockbymerch f = new garment_erp2.App_Code.fabricreservefromstockbymerch()
                {
                    bookno = Convert.ToInt32(txtbookno.Text),
                    date = DateTime.Now,
                    pono = txtpono.Text,
                    regid = Common.UserID,
                    remark = txtremark.Text.Trim().ToUpper(),
                    //reserveid = Convert.ToInt32(getupdatestock[0].fstockid),
                    reserveqty = Convert.ToInt32(txtavailabelqty.Text.Trim()),
                    status = "RESERVE",
                    bomitemid = Convert.ToInt32(lblbomitemid.Text),
                    reservetype = "STOCK",
                    lpono = _LPONO.ToString(),
                    garmentdeleverdate = _gmtdate.Trim(),

                };
                context.fabricreservefromstockbymerches.InsertOnSubmit(f);
                context.SubmitChanges();
                if (f.reservestockid > 0)
                {
                    foreach (DataGridViewRow dr in gvavailabelstock.Rows)
                    {
                        Int32 _LPOITEMID = 0;
                        if (dr.Cells[0].Value != null)
                        {
                            var updatestock = (from x in context.fabricstoredetails
                                               where x.fstockid == Convert.ToInt32(dr.Cells["fstockid"].Value)
                                               select x).ToList();
                            if (updatestock.Count() > 0)
                            {
                                _lpono_oldstock = updatestock[0].lpono.ToString();
                                //_LPOITEMID = Convert.ToInt32(updatestock[0].lpoitemid.ToString());


                                decimal _VALU = Convert.ToDecimal(updatestock[0].qty) - Convert.ToDecimal(dr.Cells[1].Value);
                                foreach (App_Code.fabricstoredetail stock in updatestock)
                                {
                                    stock.qty = updatestock[0].qty - Convert.ToDecimal(dr.Cells[1].Value);
                                    stock.amteffectedinusd = Convert.ToDecimal(_VALU) * stock.unitpriceusd;
                                    stock.amteffectedinaed = (Convert.ToDecimal(_VALU) * stock.unitpriceusd) * Convert.ToDecimal(3.675);
                                    
                                    context.SubmitChanges();
                                }
                            }
                        }
                    }

                    var getbomupdate = (from x in context.createbomdetails
                                        where x.bomitemid == Convert.ToInt32(lblbomitemid.Text)
                                        select x).ToList();

                    if (getbomupdate.Count() > 0)
                    {
                        if ((Convert.ToDecimal(lblbomqty.Text) - Convert.ToDecimal(txtavailabelqty.Text)) <= 0)
                        {
                            foreach (App_Code.createbomdetail c in getbomupdate)
                            {
                                c.reserveid = f.reservestockid;
                                c.itemreferencename = c.itemreferencename + "   STOCK LPO : " + _lpono_oldstock;
                                c.status = "RESERVE";
                                c.totalqty = decimal.Zero;
                                c.reserveqty = c.reserveqty + Convert.ToInt32(txtavailabelqty.Text);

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
                                c.totalqty = Convert.ToDecimal(Convert.ToDecimal(lblbomqty.Text) - Convert.ToDecimal(txtavailabelqty.Text));
                                c.reserveqty = c.reserveqty + Convert.ToInt32(txtavailabelqty.Text);
                                context.SubmitChanges();
                            }
                        }
                    }
                }

                MessageBox.Show(txtavailabelqty.Text + "  RESERVED FROM STOCK,STOCK UPDATED");

                //sendingmailtomerchandiser(Convert.ToInt32(lblbomitemid.Text));
                if (_mode == "RESERVE_BOMLIST")
                {
                    sample.addfabircinbomlist p = new addfabircinbomlist();
                    p._bookno = Convert.ToInt32(txtbookno.Text);
                    p.taskmode = "INSERT";
                    p.Show();
                    this.Close();

                }
                else
                {
                    sample.fabricrequesttobuyerform p = new garment_erp2.sample.fabricrequesttobuyerform();
                    p.Show();
                    this.Close();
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
        private void sendingmailtomerchandiser(int p)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_cuttingdept("SENDINGMAILRESERVEFABRIC", p);
            if (dt.Rows.Count > 0)
            {
                string _fromemailid = getcompanyname(dt.Rows[0]["USERNAME"].ToString());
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
                string _companyid = Common.companyid;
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
                    msg.To.Add("fabstore@eurotrs.ae" + "," + _fromemailid);
                    msg.CC.Add("kasez@eurotrs.ae");
                    msg.From = new MailAddress("erp@fashions4ever.ae");
                    msg.Subject = "FABRIC RESERVE FROM STOCK ";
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
        private void fabricavailableqty(string _color, string _etfno, decimal _reserveqty)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            var getavailableqty = (from x in context.fabricitemavailablestocklists
                                   where x.etfno == _etfno.Trim() && x.color == _color.Trim()
                                   select x).ToList();
            if (getavailableqty.Count() > 0)
            {
                foreach (App_Code.fabricitemavailablestocklist f in getavailableqty)
                {
                    f.reserveqty = getavailableqty[0].reserveqty + Convert.ToDecimal(_reserveqty);
                    //f.physicalqty = getavailableqty[0].physicalqty - Convert.ToDecimal(_reserveqty);

                    context.SubmitChanges();
                }
            }

        }

        private void txtreserveqty_LostFocus(object sender, EventArgs e)
        {
            //decimal _availebleqty = decimal.Zero;
            //decimal _requiredqty1 = decimal.Zero;
            //txtavailabelqty.Text = main.Rows[0]["AvailableQty"].ToString();

            //if (Convert.ToDecimal(txtreserveqty.Text) > Convert.ToDecimal(lblrequiredqty.Text))
            //{
            //    MessageBox.Show("Stock must not be negative, Please enter proper used quantity!", "Error"); txtreserveqty.Focus();
            //}
            //else
            //{
            //    _availebleqty = Convert.ToDecimal(txtavailabelqty.Text) - Convert.ToDecimal(txtreserveqty.Text);
            //    _requiredqty1 = Convert.ToDecimal(lblrequiredqty.Text) - Convert.ToDecimal(txtreserveqty.Text);
            //    txtavailabelqty.Text = _availebleqty.ToString();
            //    lblrequiredqty.Text = _requiredqty1.ToString();
            //    //lblrequiredqty.Text = _requiredqty1.ToString();
            //}
            ////txtreserveqty.LostFocus+=new EventHandler(txtreserveqty_LostFocus);
        }

        private void txtreserveqty_Leave(object sender, EventArgs e)
        {
            //decimal _availebleqty = decimal.Zero;
            //decimal _requiredqty1 = decimal.Zero;

            //if (Convert.ToDecimal(txtreserveqty.Text) > Convert.ToDecimal(_avqty))
            //{
            //    MessageBox.Show("Stock must not be negative, Please enter proper used quantity!", "Error"); txtreserveqty.Focus();
            //}
            //else
            //{
            //    if (Convert.ToDecimal(txtreserveqty.Text) > Convert.ToDecimal(lblrequiredqty.Text))
            //    {
            //        MessageBox.Show("RequiredQty must not be negative, Please enter proper used quantity!", "Error"); txtreserveqty.Focus();
            //    }
            //    else
            //    {
            //        _availebleqty = Convert.ToDecimal(_avqty) - Convert.ToDecimal(txtreserveqty.Text);
            //        _requiredqty1 = Convert.ToDecimal(lblrequiredqty.Text) - Convert.ToDecimal(txtreserveqty.Text);
            //        txtavailabelqty.Text = _availebleqty.ToString();

            //        lblrequiredqty.Text = _requiredqty1.ToString();
            //    }
            //}
        }

        private void s(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void gvavailabelstock_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvavailabelstock.IsCurrentCellDirty)
            {
                gvavailabelstock.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }


        }

        private void gvavailabelstock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _RESERVEQTY = 0;
            _FSTOCKID = 0;

            //button3.PerformClick();
            decimal _orderqty = decimal.Zero;
            //lblstockqty.Text = "0";
            _RESERVEQTY = 0;
            foreach (DataGridViewRow rw in gvavailabelstock.Rows)
            {

                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    //orderqty += Convert.ToDecimal(rw.Cells["qty"].Value.ToString());
                    //txtreserveqty.Text = Convert.ToString(_orderqty.ToString());
                    _FSTOCKID = Convert.ToInt32(rw.Cells["fstockid"].Value);
                    _RESERVEQTY = Convert.ToInt32(rw.Cells[1].Value);
                    //txtavailabelqty.Text = Convert.ToString(_orderqty.ToString());
                    txtavailabelqty.Text = _RESERVEQTY.ToString();
                    _LPONO = rw.Cells["LPONO"].Value.ToString();
                }

            }
        }

        private void gvavailabelstock_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1)
            {
                int num1;
                int num2;
                string _availalbleqty = "";
                decimal _reserveqty = decimal.Zero;
                txtavailabelqty.Text = "0";
                foreach (DataGridViewRow dr in gvavailabelstock.Rows)
                {
                    if (dr.Cells[0].Value != null)
                    {
                        object val1 = (object)dr.Cells[1].Value;
                        object val2 = dr.Cells["qty"].Value;
                        if (val1 != null)
                        {


                            if (Convert.ToDecimal(val1) <= Convert.ToDecimal(val2))
                            {
                                ffstockid = dr.Cells["fstockid"].Value.ToString();

                                txtavailabelqty.Text = Convert.ToString(Convert.ToInt32(txtavailabelqty.Text) + Convert.ToInt32(val1));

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
    }
}
