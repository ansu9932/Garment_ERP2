using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Text;
using System.IO;
using System.Data.OleDb;
using System.Configuration;
namespace garment_erp2
{
    public partial class Aboutus : Form
    {
        
        public Aboutus()
        {
            InitializeComponent();
        }

        private void Aboutus_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           
        }

        private void Aboutus_Load(object sender, EventArgs e)
        {
            
            lblname.Text = ConfigurationSettings.AppSettings["ClientName"].ToString();
            lblCode.Text = ConfigurationSettings.AppSettings["ClientCode"].ToString();
            lblIDate.Text = ConfigurationSettings.AppSettings["InstallationDate"].ToString();
            lblEDate.Text = ConfigurationSettings.AppSettings["ExpirationDate"].ToString();
            lblversion.Text = ConfigurationSettings.AppSettings["SoftwareVersion"].ToString();
            
        }

        private void Get_Date()
        {
            try
            {
                lblIDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                lblEDate.Text = DateTime.Now.AddDays(30).ToString("dd-MMM-yyyy");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        
    }

}
