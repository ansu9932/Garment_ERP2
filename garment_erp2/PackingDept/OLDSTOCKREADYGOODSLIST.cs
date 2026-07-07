using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PackingDept
{
    public partial class OLDSTOCKREADYGOODSLIST : Form
    {
        public OLDSTOCKREADYGOODSLIST()
        {
            InitializeComponent();
        }
        public void Bind_Grid()
        {
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getdetails = (from x in context.PACKEDGOODSBALANCEPCS_OLDSTOCKs
                              join x2 in context.registrations
                              on x.regid equals x2.regid
                              orderby x.id descending
                              select new
                              {
                                  x.cartonno,
                                  x.size,
                                  x.qty,
                                  x.etfno,
                                  x.color,
                                  x.pono,
                                  x.stkrate,
                                  x.lotremark,
                                  x2.username
                              });
            if (getdetails.Count() > 0)
            {
                dataGridView1.DataSource = getdetails;
                Common.gridcolor2(dataGridView1);
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }

        }
        private void OLDSTOCKREADYGOODSLIST_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
            Bind_Grid();

        }
    }
}
