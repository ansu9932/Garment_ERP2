using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class anothersizebreakdownsheet : Form
    {
        public anothersizebreakdownsheet()
        {
            InitializeComponent();
        }

        private void btnallocationrowandcoloumns_Click(object sender, EventArgs e)
        {
            //string[] waist = txtcolumns.Text.Split(',');
            //string[] lenglenth = txtinputrow.Text.Split(',');
            
            //gvsizebreakdown.ColumnCount = waist.Count();
            ////gvsizebreakdown.Columns[0].HeaderText = "SIZE";
            ////gvsizebreakdown.Columns[1].HeaderText = "ORDERQTY";
            //string size = "";
            //size = waist[j] + "/" + lenglenth[i].ToUpper();

            //for (int j = 0; j < waist.Count(); j++)
            //{
            //    gvsizebreakdown.Columns[j].HeaderText = waist[j].ToString();
            //}
            //for (int i = 0; i < lenglenth.Count(); i++)
            //{
            //    //gvsizebreakdown.Rows[j].HeaderText = waist[j].ToString();
            //    gvsizebreakdown.Rows[j].Cells = lenglenth[i].ToStringq();
            //    //gvsizebreakdown.Rows[i].c
            //}
        }
    }
}
