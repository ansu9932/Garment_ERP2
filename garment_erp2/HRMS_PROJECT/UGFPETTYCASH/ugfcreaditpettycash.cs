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

namespace garment_erp2.HRMS_PROJECT.UGFPETTYCASH
{
    public partial class ugfcreaditpettycash : Form
    {
        public ugfcreaditpettycash()
        {
            InitializeComponent();
        }

        private void btnRandomNumber_Click(object sender, EventArgs e)
        {
            string _password = string.Empty;
            _password = MakePassword(10);
            try
            {
                SmtpClient client = new SmtpClient("mailv.emirates.net.ae");

                
                client.Port = 25;
                client.EnableSsl = false;
                client.Timeout = 100000;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(
                  "erp@fashionsforever.ae", "sohel007");
                MailMessage msg = new MailMessage();
               
                //_fromemailid
                msg.To.Add("erp@fashionsforever.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = "PIN NUMBER";
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                msg.Body = _password.ToString();


                client.Send(msg);
                InsertPinNumber(_password);
                MessageBox.Show("Successfully Sent Message.");
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

           

        }

        private void InsertPinNumber(string _Password)
        {
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            obj.PinCode = _Password.ToUpper();
            bal.InsertPinNumber_UGFPettyCash("InsertPinNumber_UGFPettyCash", obj);
        }

        private static string MakePassword(int pl)
        {
            string possibles = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWX$%@!YZ0123456789";
            char[] passwords = new char[pl];
            Random rd = new Random();

            for (int i = 0; i < pl; i++)
            {
                passwords[i] = possibles[rd.Next(0, possibles.Length)];
            }
            return new string(passwords);
        }
    }
}
