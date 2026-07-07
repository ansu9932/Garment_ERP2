using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2
{
    public partial class WELCOME_LOGIN : Form
    {
        string[] pics = { "beach umbrella.jpg", "Grassy.jpg", "forestfall.jpg" };


        public WELCOME_LOGIN()
        {
            InitializeComponent();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        Int32 i = 0;

        private void WELCOME_LOGIN_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            progressBar1.Increment(1);
            lblcalculateper.Text = progressBar1.Value.ToString();

           // if (progressBar1.Value >= 100)
            {
                if (Common.department == "MACHINERY DEPT")
                {
                    MachineryChartMDI md1 = new MachineryChartMDI();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();
                }
                else if (Common.department == "Receptionalist")
                {
                    HRMS_PROJECT.TicketSystemMDIForm md1 = new HRMS_PROJECT.TicketSystemMDIForm();
                    //HRMS.HRSMS md1 = new HRMS.HRSMS();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();
                }

                else if (Common.department == "ADMIN ASISTANT")
                {
                    HRMS_PROJECT.MAINHRMS md1 = new HRMS_PROJECT.MAINHRMS();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();

                }
                else if (Common.department == "ADMIN DEPT")
                {
                    //HRMS_PROJECT.MAINHRMS md1 = new HRMS_PROJECT.MAINHRMS();
                    //this.Hide();
                    //md1.Show();
                    //timer1.Stop();


                    MASTERPAGE md1 = new MASTERPAGE();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();

                }

                //else if (Common.department == "ADMIN DEPT")
                //{
                //    HRMS_PROJECT.MAINHRMS md1 = new HRMS_PROJECT.MAINHRMS();
                //    this.Hide();
                //    md1.Show();
                //    timer1.Stop();

                //}
                else if (Common.department == "TIME KEEPER")

                {
                    HRMS_PROJECT.MAINHRMS md1 = new HRMS_PROJECT.MAINHRMS();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();
                }

                else if (Common.department == "Cashier")
                {
                    HRMS_PROJECT.MAINHRMS md1 = new HRMS_PROJECT.MAINHRMS();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();

                }

                else if (Common.department == "ERPHR")
                {
                    HRMS_PROJECT.MAINHRMS md1 = new HRMS_PROJECT.MAINHRMS();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();
                }
                else if (Common.department == "ACCOUNT CASHIER")
                {
                    HRMS_PROJECT.MAINHRMS md1 = new HRMS_PROJECT.MAINHRMS();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();
                }
                else if (Common.department == "TRIMS")
                {
                    MASTERMDI.TrimsDept.TrimsDept md1 = new MASTERMDI.TrimsDept.TrimsDept();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();

                }
                else if (Common.department == "ADMIN SUPER CONTROL")
                {
                    MASTERMDI.SuperControler.AdminSuperControler md1 = new MASTERMDI.SuperControler.AdminSuperControler(); this.Hide();
                    md1.Show();
                    timer1.Stop();

                }
                else if (Common.department == "CUTTING DEPARTMENT")
                {
                    MASTERMDI.CUTTING_DEPT.CUTTINGDEPT md1 = new MASTERMDI.CUTTING_DEPT.CUTTINGDEPT();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();

                }
                else if (Common.department.ToUpper() == "ACCOUNT /  EXPORT DEPARTMENT")
                {
                    MASTERMDI.IMPORT_DEPARTMENT.Import_Department md1 = new MASTERMDI.IMPORT_DEPARTMENT.Import_Department();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();

                }
                else if (Common.department.ToUpper() == "FABRIC DEPT")
                {
                    MASTERMDI.FABRICDEPT.FBDEPT md1 = new MASTERMDI.FABRICDEPT.FBDEPT();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();

                }
                else if (Common.department.ToUpper() == "ERP")
                {
                    MASTERMDI.FABRICDEPT.FBDEPT md1 = new MASTERMDI.FABRICDEPT.FBDEPT();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();
                }
                else if (Common.department.ToUpper() == "Real Estate"|| Common.department.ToUpper() == "REAL ESTATE")
                {
                  //  MASTERMDI.RealState.RealStateMenu rd1 = new MASTERMDI.FABRICDEPT.FBDEPT();
                    RealState.RealStateMenu rd1 = new RealState.RealStateMenu();
                    this.Hide();
                    rd1.Show();
                    timer1.Stop();
                }

                else
                {

                    MASTERPAGE md1 = new MASTERPAGE();
                    this.Hide();
                    md1.Show();
                    timer1.Stop();
                }
            }

            //i++;
            //if (i < 0)
            //{
            //    i = pics.Length;
            //}
            //if (pics.Length == i)
            //{
            //    i = 0;
            //}
            //pictureBox1.Image = Image.FromFile("Resource/" + pics[i]);

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }
    }
}
