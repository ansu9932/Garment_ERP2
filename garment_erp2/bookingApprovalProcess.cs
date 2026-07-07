using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2
{
    public partial class bookingApprovalProcess : Form
    {
        public bookingApprovalProcess()
        {
            InitializeComponent();
        }

        private void bookingApprovalProcess_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.bind_brandnameandseasonandusername("temp_SendingMail");
            
            sendingmailtomerchandiser(dt);
            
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
        private void sendingmailtomerchandiser(DataTable dt)
        {

            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = bal.IU_bomlist("SENDINGMAILBYLPONO", p);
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
                    SmtpClient client = new SmtpClient("mailv.emirates.net.ae");
                    client.Port = 25;
                    client.EnableSsl = false;
                    client.Timeout = 100000;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = true;
                    client.Credentials = new NetworkCredential(
                      "erp@fashionsforever.ae", "sohel007");
                    MailMessage msg = new MailMessage();
                    //_fromemailid
                    //msg.To.Add("erp@fashionsforever.ae" + "," + _fromemailid);
                    msg.To.Add("ram@eurotrs.ae");
                    msg.From = new MailAddress("erp@fashionsforever.ae");
                    msg.Subject = "Test Mail..,";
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
    }
}
