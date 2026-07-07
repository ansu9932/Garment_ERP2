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
    public partial class TRIMSORDERSIZEWISE : Form
    {
        public Int32 bookno = 0;
        public TRIMSORDERSIZEWISE()
        {
            InitializeComponent();
        }

        private void TRIMSORDERSIZEWISE_Load(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getpodetails = (from x in context.hitwisesizechartdetails
                                join x2 in context.generatepos
                                on x.pono equals x2.pono
                                where x2.bookno == bookno.ToString()
                                select new
                                {
                                    x.size,
                                    x.orderqty,
                                    x.cutqty,
                                    x.pono,
                                    x2.bookno,
                                    x2.garmentdeleverdate,
                                }).ToList();

            gvbom.DataSource = getpodetails;

        }

        private void btnadd_Click(object sender, EventArgs e)
        {

        }
    }
}
