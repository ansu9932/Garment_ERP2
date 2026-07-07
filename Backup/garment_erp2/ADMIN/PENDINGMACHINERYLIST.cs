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
    public partial class PENDINGMACHINERYLIST : Form
    {
        public PENDINGMACHINERYLIST()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in GVPENDINGLIST.Rows)
            {

                dr.Cells[0].Value = true;

            }
        }

        private void PENDINGMACHINERYLIST_Load(object sender, EventArgs e)
        {
            getmachinedetailsbyPURCHASEORDERZERO_UNAPPROVED();
        }
        public void getmachinedetailsbyPURCHASEORDERZERO_UNAPPROVED()
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            dt = balm.getmachinedetailsbyPURCHASEORDERZERO("getmachinedetailsbyPURCHASEORDERZERO_UNAPPROVED");
            GVPENDINGLIST.DataSource = dt;
            Common.gridcolor2(GVPENDINGLIST);

        }

        private void button8_Click(object sender, EventArgs e)
        {
            BO_Add_machinery objm = new BO_Add_machinery();
            BAL_Add_machinery balm = new BAL_Add_machinery();
            DataTable dt = new DataTable();

            foreach (DataGridViewRow rw in GVPENDINGLIST.Rows)
            {
                if (rw.Cells[0].Value != null)
                {

                    dt = balm.updatepurchasenoonmachineorder_APPROVED("updatepurchasenoonmachineorder_APPROVED", Common.Username1, TXTREMARK.Text.Trim().ToUpper(), Convert.ToInt32(rw.Cells["machineunitno"].Value.ToString()));


                }
            }
            getmachinedetailsbyPURCHASEORDERZERO_UNAPPROVED();

        }
    }
}
