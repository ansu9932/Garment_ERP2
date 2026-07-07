using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.CUTTING_SECTION
{
    public partial class fabricreadytocut : Form
    {
        public fabricreadytocut()
        {
            InitializeComponent();
        }

        private void btnviewdetails_Click(object sender, EventArgs e)
        {
            CUTTING_SECTION.MARKERWISELAYDETAILSLAYQTY f = new garment_erp2.CUTTING_SECTION.MARKERWISELAYDETAILSLAYQTY();
            f._PONO = (TXTPONO.Text);
            f._markerid = Convert.ToInt32(txtmarkerid.Text);
            this.Close();
            f.Show();

            //if (Common.department != "CUTTING DEPT")
            //{
            //    PRODUCTION.laywisestitchqtylist f = new garment_erp2.PRODUCTION.laywisestitchqtylist();

            //    f._PONO = (TXTPONO.Text.Trim());
            //    f._markerid = Convert.ToInt32(txtmarkerid.Text);
            //    this.Close();
            //    f.Show();
            //}
            //else
            //{
            //    if (chkbarcode.Checked == true)
            //    {
            //        CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE f = new garment_erp2.CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE();
            //        f._PONO = (TXTPONO.Text);
            //        f._MID = Convert.ToInt32(txtmarkerid.Text);
            //        this.Close();
            //        f.Show();
            //    }
            //    else
            //    {
            //        CUTTING_SECTION.MARKERWISELAYDETAILSLAYQTY f = new garment_erp2.CUTTING_SECTION.MARKERWISELAYDETAILSLAYQTY();
            //        f._PONO = (TXTPONO.Text);
            //        f._markerid = Convert.ToInt32(txtmarkerid.Text);
            //        this.Close();
            //        f.Show();
            //    }
            //}
        }

        private void fabricreadytocut_Load(object sender, EventArgs e)
        {
            TXTPONO.Focus();
        }
    }
}
