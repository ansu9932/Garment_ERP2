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
    public partial class DEVELOPMENTCHATLIST : Form
    {
        public DEVELOPMENTCHATLIST()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }
        private void bind_openenquiry()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.checklist_pomislist1111("getswatchenquirydetailsbyopen1");
            gvDetailsopen.DataSource = dt;
            Common.gridcolor2(gvDetailsopen);
            gvDetailsopen.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void DEVELOPMENTCHATLIST_Load(object sender, EventArgs e)
        {
            bind_openenquiry();
        }

        private void gvDetailsopen_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                developmentchat d = new developmentchat();
                d._ENQN = Convert.ToInt32(gvDetailsopen["inquiryno", e.RowIndex].Value.ToString());
                d.Show();
            }
        }
    }
}
