using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;
using garment_erp2.App_Code;

namespace garment_erp2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.GETPACKINGLIST("onethewayqty");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    var chkupdate = (from x in context.fabricstoredetails
                                     where x.etfno == dt.Rows[j]["ETFNO"].ToString() && x.color == dt.Rows[j]["COLOR"].ToString()
                                     select x).ToList();


                    if (chkupdate.Count() > 0)
                    {
                        foreach (App_Code.fabricstoredetail f in chkupdate)
                        {
                            //f.date = Convert.ToString(Convert.ToDateTime(chkupdate[0].date.ToString()).ToString("dd/MMM/yyyy"));
                            f.onethewayqty = Convert.ToString(dt.Rows[j]["onthewayqty"].ToString());
                            //f.balanceqty = dt.Rows[j]["availableqty"].ToString();
                            f.isontheway = "YES";
                            context.SubmitChanges();
                        }
                    }
                    else
                    {
                        foreach (App_Code.fabricstoredetail f in chkupdate)
                        {
                            //f.date = Convert.ToString(Convert.ToDateTime(chkupdate[0].date.ToString()).ToString("dd/MMM/yyyy"));
                            f.onethewayqty = "-";
                            f.isontheway = "NO";
                            context.SubmitChanges();
                        }
                    }

                    //App_Code.fabriconethewaydetail f = new garment_erp2.App_Code.fabriconethewaydetail()
                    //{
                    //    bookitemid = Convert.ToInt32(dt.Rows[j]["bookitemid"].ToString()),
                    //    //bookno = Convert.ToInt32(dt.Rows[j]["bookno"].ToString()),
                    //    buyername = "INOKA",
                    //    color = dt.Rows[j]["color"].ToString(),
                    //    etfno = dt.Rows[j]["etfno"].ToString(),
                    //    //brandname = dt.Rows[j]["brandname"].ToString(),
                    //    lpono = Convert.ToInt32(dt.Rows[j]["lpono"].ToString()),
                    //    //merchname = dt.Rows[j]["username"].ToString(),
                    //    //merchrequiredqty = Convert.ToDecimal(dt.Rows[j]["totalqty"].ToString()),
                    //    moq = Convert.ToDecimal(dt.Rows[j]["moq"].ToString()),
                    //    status = dt.Rows[j]["status"].ToString(),
                    //    //vesselsailingdate = dt.Rows[j]["vesselselingdate"].ToString(),
                    //    //intodat = dt.Rows[j]["intodate"].ToString(),
                    //    //gmtdate = dt.Rows[j]["garmentdeleverydate"].ToString(),
                    //    //isactive = true,

                    //};
                    //context.fabriconethewaydetails.InsertOnSubmit(f);
                    //context.SubmitChanges();
                }
                MessageBox.Show("onthewayfabric update successfully");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.GETPACKINGLIST("stocklist");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    var update = (from x in context.createbomdetails
                                  where ((x.lpono == (dt.Rows[j]["lpono"].ToString())) && (x.etfno == dt.Rows[j]["etfno"].ToString()))
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.createbomdetail f in update)
                        {
                            f.status = "IN HOUSE";
                            f.grvno = dt.Rows[j]["grvno"].ToString();
                            f.grvdate = dt.Rows[j]["date"].ToString();
                            f.invoiceno = dt.Rows[j]["invoiceno"].ToString();
                            context.SubmitChanges();
                        }

                    }
                    else
                    {
                        var oldupdate = (from x2 in context.fabricpurchaseitemorderlists
                                         join x in context.fabricpurchaseitemorders
                                         on x2.bookitemid equals x.bookitemid
                                         select new
                                         {
                                             x2.bookitemid
                                         }).ToList();
                        if (oldupdate.Count() > 0)
                        {
                            for (int k = 0; k <= oldupdate.Count(); k++)
                            {
                                var updatelpo = (from x in context.fabricpurchaseitemorders
                                                 where x.bookitemid == oldupdate[k].bookitemid
                                                 select x).ToList();
                                if (updatelpo.Count() > 0)
                                {
                                    foreach (App_Code.fabricpurchaseitemorder fm in updatelpo)
                                    {
                                        fm.status = "IN HOUSE";
                                        context.SubmitChanges();
                                    }
                                }
                                else
                                {
                                    var updatelpo1 = (from x in context.createbomdetails
                                                      where x.bomitemid == oldupdate[k].bookitemid
                                                      select x).ToList();
                                    if (updatelpo.Count() > 0)
                                    {
                                        foreach (App_Code.createbomdetail fm1 in updatelpo1)
                                        {
                                            fm1.status = "IN HOUSE";
                                            context.SubmitChanges();
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                MessageBox.Show("ONE THE WAY STOCK UPDATE SUCCESSFULLY");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string _connectionstring = "Data Source=192.168.1.101;Initial Catalog=eurotrouser;Persist Security Info=True;User ID=euro;Password=euro";
            string _connectionstring1 = "Data Source=.;Initial Catalog=thisnew;Integrated Security=True";
            SqlConnection source = new SqlConnection(_connectionstring1);
            SqlConnection destination = new SqlConnection(_connectionstring);
            SqlCommand cmd = new SqlCommand("truncate table grvnogenerated", destination);
            source.Open();
            destination.Open();
            cmd.ExecuteNonQuery();
            cmd = new SqlCommand("select *from grvnogenerated", source);
            SqlDataReader reader = cmd.ExecuteReader();
            cmd.CommandTimeout = 10000;
            SqlBulkCopy bulkdata = new SqlBulkCopy(destination);
            bulkdata.DestinationTableName = "grvnogenerated";
            bulkdata.WriteToServer(reader);
            bulkdata.Close();
            destination.Close();
            source.Close();
            MessageBox.Show("data transfered successfully");
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var update = (from x in context.fabricstoredetails
            //              select x).ToList();
            //if (update.Count() > 0)
            //{

            //    foreach (App_Code.fabricstoredetail f in update)
            //    {
            //        f.unitpriceaed = Convert.ToDecimal(3.675) * f.unitpriceusd;
            //        f.amteffectedinaed = f.qty * (Convert.ToDecimal(3.675) * f.unitpriceusd);
            //        f.amteffectedinusd = f.qty * f.unitpriceusd;
            //        context.SubmitChanges();
            //    }
            //}
            //MessageBox.Show("data transfered successfully");

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //display chart 
            //Chart1.DataBindTable(myReader, "Name");
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("getfabricstock");

            chart1.DataSource = dt;

            chart1.ChartAreas["ChartArea1"].Visible = true;

            // Set the chart area alignment. This will cause the axes to align vertically.

            // Disable X Axis Labels for the first chart area.
            chart1.ChartAreas["ChartArea1"].AxisX.LabelStyle.Enabled = false;

            // Disable End labels for Y axes.
            chart1.ChartAreas["ChartArea1"].AxisY.LabelStyle.IsEndLabelVisible = false;



            chart1.ChartAreas["ChartArea1"].Position.X = 5;
            chart1.ChartAreas["ChartArea1"].Position.Y = 10;
            chart1.ChartAreas["ChartArea1"].Position.Width = 90;
            chart1.ChartAreas["ChartArea1"].Position.Height = 40;

            chart1.Series["Series1"].XValueType = ChartValueType.Date;

            chart1.Series["Series1"].XValueMember = "date";
            chart1.Series["Series1"].YValueMembers = "etfno";
            chart1.DataBind();
            //chart1.bin(dt.Rows.Count,dt.Rows[0]["etfno"].ToString());

        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
        double oldSelStart = -1;
        double oldSelEnd = -1;

        private void chart1_AxisViewChanged(object sender, ViewEventArgs e)
        {
            double newSelStart = chart1.ChartAreas["Default"].CursorX.SelectionStart;
            double newSelEnd = chart1.ChartAreas["Default"].CursorX.SelectionEnd;
            const double TOLERANCE = 0.1;

            if (Math.Abs(oldSelEnd - newSelEnd) > TOLERANCE || Math.Abs(newSelStart - oldSelStart) > TOLERANCE)
            {
                oldSelStart = newSelStart;
                oldSelEnd = newSelEnd;

                //Zoom has actually changed do your stuff
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            string _connectionstring = "Data Source=192.168.1.101;Initial Catalog=eurotrouser;Persist Security Info=True;User ID=euro;Password=euro";
            string _connectionstring1 = "Data Source=.;Initial Catalog=thisnew;Integrated Security=True";
            SqlConnection source = new SqlConnection(_connectionstring);
            SqlConnection destination = new SqlConnection(_connectionstring1);
            //SqlCommand cmd = new SqlCommand("select *from fabricstoredetails where fstockid >=" + 1781 + "", destination);
            SqlCommand cmd = new SqlCommand("truncate from fabricstoredetails", destination);
            source.Open();
            destination.Open();
            //cmd.ExecuteNonQuery();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i <= dt.Rows.Count; i++)
                {
                    App_Code.fabricstoredetail f = new garment_erp2.App_Code.fabricstoredetail()
                    {
                        Ages = dt.Rows[0]["ages"].ToString(),
                        amteffectedinaed = Convert.ToDecimal(dt.Rows[i]["amteffectedinaed"].ToString()),
                        amteffectedinusd = Convert.ToDecimal(dt.Rows[i]["amteffectedinusd"].ToString()),
                        bookno = dt.Rows[i]["bookno"].ToString(),
                        brandname = dt.Rows[i]["brandname"].ToString(),
                        color = dt.Rows[i]["color"].ToString(),
                        composition = dt.Rows[i]["composition"].ToString(),
                        date = dt.Rows[i]["date"].ToString(),
                        etfno = dt.Rows[i]["etfno"].ToString(),
                        factoryname = dt.Rows[i]["factoryname"].ToString(),
                        fyear = dt.Rows[i]["fyear"].ToString(),
                        grvno = Convert.ToInt32(dt.Rows[i]["grvno"].ToString()),
                        invoiceno = dt.Rows[i]["invoiceno"].ToString(),
                        isontheway = dt.Rows[i]["ages"].ToString(),
                        location = dt.Rows[i]["location"].ToString(),
                        lpono = Convert.ToInt32(dt.Rows[i]["lpono"].ToString()),
                        noofrolls = Convert.ToInt32(dt.Rows[i]["noofrolls"].ToString()),
                        purchaseusername = dt.Rows[i]["purchaseusername"].ToString(),
                        qty = Convert.ToDecimal(dt.Rows[i]["qty"].ToString()),
                        status = dt.Rows[i]["status"].ToString(),
                        //unitpriceaed = Convert.ToDecimal(dt.Rows[i]["unitpriceaed"].ToString()),
                        unitpriceusd = Convert.ToDecimal(dt.Rows[i]["unitpriceusd"].ToString()),
                        unitqty = dt.Rows[i]["unitqty"].ToString(),
                        username = dt.Rows[i]["username"].ToString(),
                        weave = dt.Rows[i]["weave"].ToString(),
                        weight = dt.Rows[i]["weight"].ToString(),

                    };
                    context.fabricstoredetails.InsertOnSubmit(f);
                    context.SubmitChanges();
                }
            }

            destination.Close();
            source.Close();
            MessageBox.Show("data transfered successfully");

        }

        private void button6_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            //dt = bal.Gettrimsstock1("getfabricstock");
            var update = (from x in context.createbomdetails
                          join x2 in context.fabricstoredetails
                          on x.lpono equals Convert.ToString(x2.lpono)
                          join x3 in context.styleorderitemdetails
                          on x.styleorderid equals x3.styleorderid
                          select new
                          {
                              x.lpono,
                              x3.bookingstatus,
                              x.styleorderid

                          }).ToList();
            if (update.Count() > 0)
            {
                var getall = (from x in context.fabricstoredetails
                              where x.lpono == Convert.ToInt32(update[0].lpono)
                              select x).ToList();
                if (getall.Count() > 0)
                {
                    foreach (App_Code.fabricstoredetail f in getall)
                    {
                        f.status = update[0].bookingstatus.ToString();
                        context.SubmitChanges();
                    }
                }
                //foreach (App_Code.fabricstoredetail f in update)
                //{
                //    f.status = update[0].bookingstatus;
                //    //f.grvno = dt.Rows[0]["grvno"].ToString();
                //    context.SubmitChanges();
                //}
                MessageBox.Show("ONE THE WAY STOCK UPDATE SUCCESSFULLY");

            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            //update grvno,grvdate,invoiceno into bom list

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            var getall = (from x in context.trimsgoodsreceiveditemdetails
                          select x).ToList();
            if (getall.Count() > 0)
            {
                for (int j = 0; j < getall.Count(); j++)
                {
                    var update = (from x in context.createbomdetails
                                  where x.bomitemid == getall[j].lpoitemid && x.bomitemid >= 3021
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (App_Code.createbomdetail f in update)
                        {
                            f.status = "IN HOUSE";
                            f.grvno = getall[j].grvno.ToString();
                            f.grvdate = getall[j].date.ToString();
                            f.invoiceno = getall[j].invoiceno.ToString();
                            context.SubmitChanges();
                        }

                    }
                }
                MessageBox.Show("ONE THE WAY STOCK UPDATE SUCCESSFULLY");
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            var update = (from x in context.createbomdetails
                          where x.bomitemid >= 3210
                          select x).ToList();
            if (update.Count() > 0)
            {
                for (int j = 0; j < update.Count(); j++)
                {
                    var getall = (from x in context.createbomdetails
                                  where x.bomitemid == update[j].bomitemid
                                  select x).ToList();
                    if (getall.Count() > 0)
                    {
                        decimal _totalaed = decimal.Zero;

                        foreach (App_Code.createbomdetail f in getall)
                        {
                            _totalaed = Convert.ToDecimal(getall[0].trimsunitprice) * Convert.ToDecimal(3.678);
                            f.totalaed = _totalaed * getall[0].totalqty;
                            context.SubmitChanges();
                        }
                    }
                }
                MessageBox.Show("BOM AED AMT UPDATED...");
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            sendEMailThroughOUTLOOK(899, "jrt@eurotrs.ae", "jrt@eurotrs.ae");

        }

        private string ConvertDataTableToHTMLTable()
        {
            StringBuilder sbuilder = new StringBuilder();
            sbuilder.Append("<html><head></head><title>Converting the datatable to a html table</title></head><body>");
            DataTable dt = GetDataTableFromNorthwind();

            sbuilder.Append("<table border=1><tr>");

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sbuilder.Append("<td><strong>" + dt.Columns[i].ColumnName + "</strong></td>");
            }

            sbuilder.Append("</tr>");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                sbuilder.Append("<tr>");
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    sbuilder.Append("<td>" + dt.Rows[i][j].ToString() + "</td>");
                }
                sbuilder.Append("</tr>");
            }

            sbuilder.Append("</table>");

            sbuilder.Append("</body></html>");
            return sbuilder.ToString();
        }

        private DataTable GetDataTableFromNorthwind()
        {
            DataTable dt = new DataTable();
            string connStr = "Data Source=192.168.1.101;Initial Catalog=eurotrouser;Persist Security Info=True;User ID=euro;Password=euro";
            string cmdText = "SELECT *FROM REGISTRATION WHERE REGID=1";
            SqlConnection conn = new SqlConnection(connStr);
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            conn.Close();
            conn = null;

            return dt;
        }
        public void sendEMailThroughOUTLOOK(Int32 _bookno, string senderemailid, string towhome)
        {
            erpdbDataContext context = new erpdbDataContext();


            Common c = new Common();
            try
            {
                // Create the Outlook application.
                Microsoft.Office.Interop.Outlook.Application oApp = new Microsoft.Office.Interop.Outlook.Application();
                // Create a new mail item.
                Microsoft.Office.Interop.Outlook.MailItem oMsg = (Microsoft.Office.Interop.Outlook.MailItem)oApp.CreateItem(Microsoft.Office.Interop.Outlook.OlItemType.olMailItem);
                // Set HTMLBody. 
                //add the body of the email
                oMsg.HTMLBody = ConvertDataTableToHTMLTable();
                //Add an attachment.
                //String sDisplayName = "MyAttachment";
                //int iPosition = (int)oMsg.Body.Length + 1;
                //int iAttachType = (int)Microsoft.Office.Interop.Outlook.OlAttachmentType.olByValue;
                //now attached the file
                //Microsoft.Office.Interop.Outlook.Attachment oAttach = oMsg.Attachments.Add(@"D:\\aaa.jpg", iAttachType, iPosition, sDisplayName);
                //Subject line
                oMsg.Subject = "TEST MAIL";
                // Add a recipient.
                Microsoft.Office.Interop.Outlook.Recipients oRecips = (Microsoft.Office.Interop.Outlook.Recipients)oMsg.Recipients;
                // Change the recipient in the next line if necessary.
                Microsoft.Office.Interop.Outlook.Recipient oRecip = (Microsoft.Office.Interop.Outlook.Recipient)oRecips.Add("jrt@eurotrs.ae");
                oRecip.Resolve();
                // Send.
                oMsg.Send();
                // Clean up.
                oRecip = null;
                oRecips = null;
                oMsg = null;
                oApp = null;
                MessageBox.Show("Successful!");
            }//end of try block
            catch (System.Exception ex)
            {
            }//end of catch
        }

        private void button10_Click(object sender, EventArgs e)
        {
            //ITEM WISE STOCK NEED TO ENTER IN DATABASE
            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_cuttingdept11("FABRICINWORD");
            if (dt.Rows.Count > 0)
            {
                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    App_Code.fabricitemavailablestocklist I = new fabricitemavailablestocklist()
                    {
                        etfno = dt.Rows[k]["etfno"].ToString(),
                        color = dt.Rows[k]["color"].ToString(),
                        onthewayqty = decimal.Zero,
                        physicalqty = Convert.ToDecimal(dt.Rows[k]["inword"].ToString()),
                        reserveqty = decimal.Zero,
                    };
                    context.fabricitemavailablestocklists.InsertOnSubmit(I);
                    context.SubmitChanges();
                }
                MessageBox.Show("updated itemwise stock");
            }

        }

        private void button11_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.poissueddetails
                          join x2 in context.packinglistuploadeddetails
                          on x.codex equals x2.codex
                          select new
                          {
                              x2.codex
                          }).ToList();
            if (getall.Count() > 0)
            {

                for (int j = 0; j < getall.Count(); j++)
                {
                    var getall1 = (from x in context.packinglistuploadeddetails
                                   where x.codex == getall[j].codex
                                   select x).ToList();
                    if (getall1.Count() > 0)
                    {
                        foreach (packinglistuploadeddetail p in getall1)
                        {
                            p.isrollissued = true;
                            context.SubmitChanges();
                        }
                    }
                }
                MessageBox.Show("DONE");
            }

        }

        private void button12_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //updatestatusfroreserveqty_fabric
            dt = bal.IU_cuttingdept11("MERCHRESERVESTOCKLIST");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    var updateavailabelqty = (from x in context.fabricitemavailablestocklists
                                              where x.etfno == dt.Rows[j]["etfno"].ToString() && x.color == dt.Rows[j]["color"].ToString()
                                              select x).ToList();
                    if (updateavailabelqty.Count() > 0)
                    {
                        foreach (fabricitemavailablestocklist fm in updateavailabelqty)
                        {
                            fm.reserveqty = fm.reserveqty + Convert.ToDecimal(dt.Rows[j]["FINAL QTY"].ToString());
                            context.SubmitChanges();
                        }

                    }
                }
                MessageBox.Show("updated reserveqty");
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //updatestatusfroreserveqty_fabric
            dt = bal.IU_cuttingdept11("FABRICISSUED");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    var updateavailabelqty = (from x in context.fabricitemavailablestocklists
                                              where x.etfno == dt.Rows[j]["etfno"].ToString() && x.color == dt.Rows[j]["color"].ToString()
                                              select x).ToList();
                    if (updateavailabelqty.Count() > 0)
                    {
                        foreach (fabricitemavailablestocklist fm in updateavailabelqty)
                        {
                            fm.onthewayqty = fm.onthewayqty + Convert.ToDecimal(dt.Rows[j]["outword"].ToString());
                            context.SubmitChanges();
                        }

                    }
                }
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            //ITEM WISE STOCK NEED TO ENTER IN DATABASE
            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_fabricdetails1("physicalqtytrimsitemwise");
            if (dt.Rows.Count > 0)
            {
                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    App_Code.trimsitemavailabelestocklist I = new trimsitemavailabelestocklist()
                    {
                        color = dt.Rows[k]["color"].ToString(),
                        itemname = dt.Rows[k]["color"].ToString(),
                        itemreferencename = dt.Rows[k]["color"].ToString(),
                        onthewayqty = decimal.Zero,
                        physicalqty = Convert.ToDecimal(dt.Rows[k]["PHYSICALQTY"].ToString()),
                        reserveqty = decimal.Zero,
                        shadereferencename = dt.Rows[k]["shadereferencename"].ToString(),
                        size = dt.Rows[k]["size"].ToString(),
                        unitinqty = dt.Rows[k]["unitinqty"].ToString(),

                    };
                    context.trimsitemavailabelestocklists.InsertOnSubmit(I);
                    context.SubmitChanges();
                }
                MessageBox.Show("updated itemwise stock");
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //updatestatusfroreserveqty_fabric
            dt = bal.IU_fabricdetails1("onthewayqtytrimsitemwise");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    string _size = "";
                    string _color = "";
                    string _itemname = "";
                    string _itemref = "";
                    string _shad = "";

                    _itemname = dt.Rows[j]["itemname"].ToString().Trim();
                    _itemref = dt.Rows[j]["itemname"].ToString().Trim();
                    _color = dt.Rows[j]["itemname"].ToString().Trim();
                    _size = dt.Rows[j]["itemname"].ToString().Trim();
                    _shad = dt.Rows[j]["itemname"].ToString().Trim();

                    dt = bal.IU_TRIMSONTEHWAYSTOCKQTY("onthewayqtytrimsitemwise", _size, _color, _itemname, _itemref, _shad);

                    //var updateavailabelqty = (from x in context.trimsitemavailabelestocklists
                    //                          where ((x.itemname.Trim() == dt.Rows[j]["itemname"].ToString().Trim()) && (x.itemreferencename.Trim() == dt.Rows[j]["itemreferencename"].ToString().Trim()) && (x.size.Trim() == dt.Rows[j]["size"].ToString().Trim()) && (x.color.Trim() == dt.Rows[j]["color"].ToString().Trim()) && (x.shadereferencename.Trim() == dt.Rows[j]["shadereference"].ToString().Trim()) && (x.unitinqty.Trim() == dt.Rows[j]["unitinqty"].ToString().Trim()))
                    //                          select x).ToList();
                    //if (updateavailabelqty.Count() > 0)
                    //{
                    //    foreach (trimsitemavailabelestocklist fm in updateavailabelqty)
                    //    {
                    //        fm.onthewayqty = fm.onthewayqty + Convert.ToDecimal(dt.Rows[j]["ONTHEWAY"].ToString());
                    //        context.SubmitChanges();
                    //    }

                    //}
                }
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //updatestatusfroreserveqty_fabric
            dt = bal.Getpklist("fabricreservedfromstockbymerch");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    var updateavailabelqty = (from x in context.trimsitemavailabelestocklists
                                              where x.itemname == dt.Rows[j]["itemname"].ToString() && x.itemreferencename == dt.Rows[j]["itemreferencename"].ToString() && x.size == dt.Rows[j]["size"].ToString() && x.color == dt.Rows[j]["color"].ToString() && x.shadereferencename == dt.Rows[j]["shadereference"].ToString() && x.unitinqty == dt.Rows[j]["unitinqty"].ToString()
                                              select x).ToList();
                    if (updateavailabelqty.Count() > 0)
                    {
                        foreach (trimsitemavailabelestocklist fm in updateavailabelqty)
                        {
                            fm.reserveqty = fm.reserveqty + Convert.ToDecimal(dt.Rows[j]["reserveqty"].ToString());
                            context.SubmitChanges();
                        }

                    }
                }
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.trimsgoodsreceiveditemdetails
                          select new
                          {
                              x.receivedqty,
                              x.currencyname,
                              x.unitinprice,
                              x.grvitemid
                          }).ToList();
            if (getall.Count() > 0)
            {
                for (int j = 0; j < getall.Count(); j++)
                {
                    
                    decimal _conversionvalue = decimal.Zero;
                    if (getall[j].currencyname.ToUpper().Trim()== "AED")
                    {
                        _conversionvalue = Convert.ToDecimal(3.675);
                    }
                    else
                    {
                        _conversionvalue = Common.Get_currencyconversion(getall[j].currencyname.ToUpper().Trim());
                        _conversionvalue = _conversionvalue * Convert.ToDecimal(getall[j].unitinprice);
                    }

                    var update = (from x in context.trimsgoodsreceiveditemdetails
                                  where x.grvitemid == getall[j].grvitemid
                                  select x).ToList();
                    foreach (trimsgoodsreceiveditemdetail tm in update)
                    {
                        tm.totalamt = Convert.ToDecimal(update[0].unitinprice) * Convert.ToDecimal(update[0].receivedqty);
                        tm.totalaedamt = (Convert.ToDecimal(_conversionvalue) * Convert.ToDecimal(update[0].receivedqty));
                        context.SubmitChanges();
                    }
                }
                MessageBox.Show("updated valuation stock");
            }

        }

        private void button18_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.fabricstoredetails
                          select x).ToList();
            if (getall.Count() > 0)
            {
                for (int k = 0; k < getall.Count(); k++)
                {
                    var getfstockid = (from x in context.fabricstoredetails
                                       where x.fstockid == Convert.ToInt32(getall[k].fstockid)
                                       select x).ToList();
                    if (getfstockid.Count() > 0)
                    {
                        foreach (App_Code.fabricstoredetail fs in getfstockid)
                        {
                            fs.amteffectedinusd = fs.qty * fs.unitpriceusd;
                            fs.unitpriceaed = fs.unitpriceusd * Convert.ToDecimal(3.675);
                            fs.amteffectedinaed = (fs.qty) * Convert.ToDecimal(fs.unitpriceaed);
                            
                            context.SubmitChanges();

                        }
                    }
                }
                MessageBox.Show("UPDATED");
            }
        }

        private void Form2_Load_1(object sender, EventArgs e)
        {

        }


    }
}
