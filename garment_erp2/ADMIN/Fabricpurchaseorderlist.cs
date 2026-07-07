using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class Fabricpurchaseorderlist : Form
    {
        public Fabricpurchaseorderlist()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BAL_MASTERCHART BALM = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = BALM.LPOlist("FabricLPOdetails");
            //dt=
            if (dt.Rows.Count > 0)
            {
                datagridviewLPO.DataSource = dt;
                Common.gridcolor2(datagridviewLPO);
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            BAL_MASTERCHART BALM = new BAL_MASTERCHART();

            DataTable dt = new DataTable();

            if(comboBox1.SelectedText.ToString() == null)
            { 
               dt = BALM.LPOlist_search("FabricLPOdetails_search", TXTSEARCHINVOICENO.Text);
            }
            else
            {
               dt = BALM.LPOlist_search("FabricLPOdetails_search", comboBox1.SelectedText.ToString());
            }
            //dt=
            if (dt.Rows.Count > 0)
            {
                datagridviewLPO.DataSource = dt;
                Common.gridcolor2(datagridviewLPO);
            }

        }

        private void BTNPRINT_Click(object sender, EventArgs e)
        {

        }
    }
}
