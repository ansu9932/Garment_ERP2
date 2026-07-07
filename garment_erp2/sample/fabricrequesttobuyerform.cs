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
    public partial class fabricrequesttobuyerform : Form
    {
        DataTable sendingmerg = new DataTable();

        public fabricrequesttobuyerform()
        {
            InitializeComponent();
        }

        private void txtSupplierName_TextChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            bind_fabric(txtSupplierName.Text);

        }

        private void bind_fabric(string _bookno)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = bal.GETfabricbom("bindfabric_pending1", _bookno);
            gvfabric.DataSource = null;
            if (dt.Rows.Count > 0)
            {
                gvfabric.DataSource = dt;
                gvfabric.Columns["bomitemid"].Visible = false;
            }

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal1 = new BAL_booking();

            try
            {
                if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want to send requisition to fabric dept. ?", "Requisition FOR Purchase Fabric Goods?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    Int32 _lpoitemid = 0;
                    Int32 _bookno = 0;
                    foreach (DataGridViewRow dr in gvfabric.Rows)
                    {
                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                _bookno = Convert.ToInt32(dr.Cells["bookno"].Value.ToString());


                                var getitembookeddetails = (from x in context.createbomdetails
                                                            where x.bomitemid == _lpoitemid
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
                                        dtsend = bal1.IU_bomlist("SENDINGMAILTOFABRICDEPTBYBOMITEMID", _lpoitemid);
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
                //bind_bomlistbypending();
                //bind_fabric(txtSupplierName.Text);
                sendingmailtomerchandiser(sendingmerg);
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                DataTable dt1 = new DataTable();
                dt = bal.getcolorwiseqty("bindfabric_pending_all1", Common.UserID);
                gvfabric.DataSource = null;
                if (dt.Rows.Count > 0)
                {
                    gvfabric.DataSource = dt;
                    gvfabric.Columns["bomitemid"].Visible = false;
                }
                Clear_Grid_Check();

            }


            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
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
                    msg.To.Add("merchandising3@eurotrs.ae" + "," + Common.companyid);
                    msg.From = new MailAddress("erp@fashions4ever.ae");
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
        private string ConvertDataTableToHTMLTable(Int32 _bookno)
        {
            StringBuilder sbuilder = new StringBuilder();
            sbuilder.Append("<html><head></head><title>Converting the datatable to a html table</title></head><body>");
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_fabricdetails3("GETORDERPLACE_Mailtofabricsection", _bookno);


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


        public void sendEMailThroughOUTLOOK(Int32 _bookno, string senderemailid)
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
                oMsg.HTMLBody = ConvertDataTableToHTMLTable(_bookno);
                //Add an attachment.
                //String sDisplayName = "MyAttachment";
                //int iPosition = (int)oMsg.Body.Length + 1;
                //int iAttachType = (int)Microsoft.Office.Interop.Outlook.OlAttachmentType.olByValue;
                //now attached the file
                //Microsoft.Office.Interop.Outlook.Attachment oAttach = oMsg.Attachments.Add(@"D:\\aaa.jpg", iAttachType, iPosition, sDisplayName);
                //Subject line
                oMsg.Subject = "FABRIC BOOKING REQUISION DETAILS";
                // Add a recipient.
                Microsoft.Office.Interop.Outlook.Recipients oRecips = (Microsoft.Office.Interop.Outlook.Recipients)oMsg.Recipients;
                // Change the recipient in the next line if necessary.
                Microsoft.Office.Interop.Outlook.Recipient oRecip = (Microsoft.Office.Interop.Outlook.Recipient)oRecips.Add("erp@fashions4ever.ae");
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

            //var query1 = (from x in context.styleorderitemdetails
            //              join x2 in context.styleordernumbers
            //              on x.styleorderid equals x2.styleorderid
            //              join x3 in context.createbomdetails
            //              on x.styleorderitemid equals x3.styleorderitemid
            //              join x4 in context.trimssubcategorydetails
            //              on x3.trimssubcategoryid equals x4.trimssubcategoryid
            //              where x.styleorderid == _bookno && x3.status == "ORDER PLACE"
            //              select new
            //              {
            //                  //x.subcategoryname,
            //                  x4.subcategoryname,
            //                  x.etfno,
            //                  x.color,
            //                  x.buyercolorref,
            //                  bookno = x2.styleorderid,
            //                  x2.date,
            //                  x2.brandname,
            //                  x2.season,
            //                  //x2.garmentdeliverdate,
            //                  x.garmentdeleverydate,
            //                  //x2.fabricrequiredinhousedate,
            //                  x.fabricrequirdinhousedate,
            //                  //x.fabricinunit,
            //                  fabricinunit = x3.unitinqty,
            //                  x3.totalqty,
            //                  purchasestatus = x3.status,
            //                  USERNAME = c.GetUserName(x2.regid.Value.ToString()),
            //              }).ToList();

            //if (query1.Count() > 0)
            //{
            //    List<string> ls = new List<string>();
            //    string _subcategoryname = query1[0].subcategoryname;
            //    string _brandname = query1[0].brandname;
            //    string _etfno = query1[0].etfno;
            //    Int32 _orderqty = Convert.ToInt32(query1[0].totalqty);
            //    string _fabricinunit = query1[0].fabricinunit;
            //    string _season = query1[0].season;
            //    string _gmt = query1[0].garmentdeleverydate;
            //    string _fabricinhousedate = query1[0].fabricrequirdinhousedate;
            //    string _buyercolorreference = query1[0].buyercolorref;
            //    string _color = query1[0].color;
            //    string _pstat = query1[0].purchasestatus;
            //    string _uname = query1[0].USERNAME;
            //    string _var = string.Empty;
            //    string _var1 = string.Empty;
            //    for (int i = 0; i < query1.Count(); i++)
            //    {
            //        if (i == 0)
            //        {
            //            _var = "ETF NO " + query1[i].etfno + "<br/> COLOR " + query1[i].color + "<br/>  BUYER COLOR REF " + query1[i].buyercolorref + "<br/>  TOTAL  QTY " + query1[i].totalqty + "<br/>  UNIT IN QTY " + query1[i].fabricinunit;
            //            _var1 = _var;
            //        }
            //        else
            //        {
            //            _var = "ETF NO " + query1[i].etfno + "<br/> COLOR " + query1[i].color + "<br/>  BUYER COLOR REF " + query1[i].buyercolorref + "<br/>  TOTAL QTY " + query1[i].totalqty + "<br/>  UNIT IN QTY " + query1[i].fabricinunit;

            //            _var1 = "<br/>   &&  " + _var;
            //        }
            //    }

            //    System.Net.Mail.SmtpClient server = new System.Net.Mail.SmtpClient();
            //    server.Port = 587;
            //    server.EnableSsl = true;
            //    server.Host = "smtp.fashions4ever.ae";
            //    server.Credentials = new System.Net.NetworkCredential("erp@fashions4ever.ae", "sohel007");
            //    server.UseDefaultCredentials = false;
            //    //senderemailid
            //    MailMessage mail = new MailMessage();
            //    mail.From = new MailAddress("erp@fashions4ever.ae");

            //    mail.To.Add("erp@fashions4ever.ae");
            //    //mail.To.Add(senderemailid + "," + "merchandising3@eurotrs.ae");
            //    //mail.CC.Add("euro_trs@emirates.net.ae");

            //    mail.Subject = "ERP - FABRIC BOOKING DETAILS";
            //    mail.Body = "<html><body><p><font color=blue>ERP - FABRIC BOOKING</font></p><br>"
            //      + "<font color=blue>"
            //      + "<table border=1>"
            //      + "<tr><td>Brand Name:</td><td>" + _brandname + "</td></tr>"
            //      + "<tr><td>BOOK NO:</td><td> " + _bookno + " </td></tr>"
            //      + "<tr><td>Fabric Type :</td><td>" + _subcategoryname + "</td></tr>"
            //      + "<tr><td>Season:</td><td>" + _season + "</td></tr>"
            //      + "<tr><td>Garment Deliver Date:</td><td>" + _gmt + "</td></tr>"
            //      + "<tr><td>Fabric IN HOUSE DATE:</td><td>" + _fabricinhousedate + "</td></tr>"
            //      + "<tr><td>DESCRIP TION:</td><td>" + _var1 + "</td></tr>"
            //      + "<tr><td>USERNAME:</td><td>" + _uname + "</td></tr>"
            //      + "<tr><td colospan=2>THIS MAIL SENT(AUTO) FROM ERP SYSTEM</td></tr></ul></b></font></body></html>";


            //    mail.IsBodyHtml = true;

            //    try
            //    {
            //        //this.Cursor = Cursor.
            //        //this.Cursor = Cursors.WaitCursor;
            //        server.Send(mail);
            //        //this.Cursor = Cursors.Arrow;
            //        MessageBox.Show("MAIL SENT SUCCESSFULLY", "MAIL", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //        //lblmessage1.Text = "SENT";
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show("MAIL NOT SENT ,Due to some reason" + ex.Message, "MAIL", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //}
        }


        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvfabric.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            foreach (DataGridViewRow dr1 in gvfabric.Rows)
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
                            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO RESERVE QTY FROM STOCK ?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                            {
                                int i = 0;
                                foreach (DataGridViewRow dr in gvfabric.Rows)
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
                                    foreach (DataGridViewRow dr in gvfabric.Rows)
                                    {
                                        if (dr.Cells[0].Value != null)
                                        {
                                            OrderIdList[j] = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                            j++;
                                        }
                                    }
                                    if (j > 0)
                                    {
                                        fabric.reservefabricfrombom p = new garment_erp2.fabric.reservefabricfrombom();

                                        //p.mode = "Insert";
                                        p.OrderIdList = OrderIdList;
                                        p.Show();
                                        this.Close();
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
                    else
                    {
                        MessageBox.Show("PLEASE CHECK STATUS!", "Error");
                        Clear_Grid_Check();
                    }
                }
            }
        }

        private void fabricrequesttobuyerform_Load(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = bal.getcolorwiseqty("bindfabric_pending_all1", Common.UserID);
            gvfabric.DataSource = null;
            if (dt.Rows.Count > 0)
            {
                gvfabric.DataSource = dt;
                gvfabric.Columns["bomitemid"].Visible = false;
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            foreach (DataGridViewRow dr1 in gvfabric.Rows)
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
                                foreach (DataGridViewRow dr in gvfabric.Rows)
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
                                    foreach (DataGridViewRow dr in gvfabric.Rows)
                                    {
                                        if (dr.Cells[0].Value != null)
                                        {
                                            OrderIdList[j] = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                            j++;
                                        }
                                    }
                                    if (j > 0)
                                    {

                                        fabric.reservefromonthewaystock p = new garment_erp2.fabric.reservefromonthewaystock();

                                        //p.mode = "Insert";
                                        p.OrderIdList = OrderIdList;
                                        p.Show();
                                        this.Close();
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
                    else
                    {
                        MessageBox.Show("PLEASE CHECK STATUS!", "Error");
                        Clear_Grid_Check();
                    }
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
