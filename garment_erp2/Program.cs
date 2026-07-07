using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace garment_erp2
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new   Form1());
            //Application.Run(new RDLCREPORT.RdlcReportViewr());
           // Application.Run(new Production_DashBoard.AUTOMATICWEEKCREATION());
            //Application.Run(new AccountPaymentProcess.TrimsPaymentModual());

            //Application.Run(new EMTCLOSINGFORM());

            //Application.Run(new RDLCVIEW());
          //  Application.Run(new HRMS_PROJECT.AutoTimerEmplist());
          // Application.Run(new HRMS_PROJECT.hrdemo());
            //Application.Run(new TRIMS.TrimsMDIForm());

        }
    }
}