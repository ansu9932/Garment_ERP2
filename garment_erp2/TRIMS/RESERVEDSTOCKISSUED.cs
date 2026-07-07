using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.TRIMS
{
    public partial class RESERVEDSTOCKISSUED : Form
    {
        public RESERVEDSTOCKISSUED()
        {
            InitializeComponent();
        }

        private void RESERVEDSTOCKISSUED_Load(object sender, EventArgs e)
        {
            BIND_RESERVED();
        }

        private void BIND_RESERVED()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_fabricdetails1("RESERVEDQTYISSUED");
            if (dt.Rows.Count > 0)
            {
                gvissuedfromstock.DataSource = dt;
                Common.gridcolor1(gvissuedfromstock);
            }
            //gvissuedfromstock
        }

        private void txtreserveid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtreserveid.Text != "")
                {
                    DataTable dt = new DataTable();
                    dt = null;
                    BAL_booking bal = new BAL_booking();
                    dt = bal.IU_fabricdetails3("RESERVEDQTYISSUED", Convert.ToInt32(txtreserveid.Text));

                    if (dt.Rows.Count > 0)
                    {
                        gvissuedfromstock.DataSource = dt;
                        Common.gridcolor1(gvissuedfromstock);
                    }
                }
            }
        }

        private void txtreserveid_TextChanged(object sender, EventArgs e)
        {
            if (txtreserveid.Text != "")
            {
                DataTable dt = new DataTable();
                dt = null;
                BAL_booking bal = new BAL_booking();
                dt = bal.IU_fabricdetails3("RESERVEDQTYISSUED", Convert.ToInt32(txtreserveid.Text));

                if (dt.Rows.Count > 0)
                {
                    gvissuedfromstock.DataSource = dt;
                    Common.gridcolor1(gvissuedfromstock);
                }
            }

        }
    }
}
