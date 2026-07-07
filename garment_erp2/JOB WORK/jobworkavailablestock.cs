using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.JOB_WORK
{
    public partial class jobworkavailablestock : Form
    {
        public jobworkavailablestock()
        {
            InitializeComponent();
        }

        private void jobworkavailablestock_Load(object sender, EventArgs e)
        {
            bind_itemname();
            bind_size();
            bind_ETFNO(); GETCUTTYPE_JOBORDER(); GETCOLOR_JOBORDER();
            this.WindowState = FormWindowState.Maximized;
        }
        private void GETCOLOR_JOBORDER()
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            dt = balfb.GETITEMNAME_JOBORDER("GETCOLOR_JOBORDER");
            if (dt.Rows.Count > 0)
            {
                ddlcolor.DataSource = dt;
                ddlcolor.DisplayMember = "COLOR";
                ddlcolor.ValueMember = "COLOR";

            }
        }
        private void GETCUTTYPE_JOBORDER()
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            dt = balfb.GETITEMNAME_JOBORDER("GETCUTTYPE_JOBORDER");
            if (dt.Rows.Count > 0)
            {
                ddlcuttype.DataSource = dt;
                ddlcuttype.DisplayMember = "CUTTYPE";
                ddlcuttype.ValueMember = "CUTTYPE";

            }
        }
        private void bind_itemname()
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            dt = balfb.GETITEMNAME_JOBORDER("GETITEMNAME_JOBORDER");
            if (dt.Rows.Count > 0)
            {
                ddlitemname.DataSource = dt;
                ddlitemname.DisplayMember = "itemname";
                ddlitemname.ValueMember = "itemname";

            }
        }
        private void bind_size()
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            dt = balfb.GETITEMNAME_JOBORDER("GETSIZE_JOBORDER");
            if (dt.Rows.Count > 0)
            {
                ddlsize.DataSource = dt;
                ddlsize.DisplayMember = "size";
                ddlsize.ValueMember = "size";

            }

        }
        private void bind_ETFNO()
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            dt = balfb.GETITEMNAME_JOBORDER("GETETFNO_JOBORDER");
            if (dt.Rows.Count > 0)
            {
                ddletfno.DataSource = dt;
                ddletfno.DisplayMember = "ETFNO";
                ddletfno.ValueMember = "ETFNO";

            }

        }
        public void GETDETAILSBYSTOCKID(string _ITEMNAME)
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            dt = null;
            dt = balfb.GETJOBWORKDETAILSBYITEMNAME("GETJOBWORKDETAILSBYITEMNAME", _ITEMNAME);
            if (dt.Rows.Count > 0)
            {
                gvjobworkavailable.DataSource = dt;
                Common.gridcolor2(gvjobworkavailable);
            }
        }
        private void btnsearch_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("COMMING SOON");
            GETDETAILSBYSTOCKID(ddlitemname.Text.Trim().ToUpper());
        }
    }
}
