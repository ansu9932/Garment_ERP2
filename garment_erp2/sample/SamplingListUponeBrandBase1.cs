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
    public partial class SamplingListUponeBrandBase1 : Form
    {
        public SamplingListUponeBrandBase1()
        {
            InitializeComponent();
        }

        private void SamplingListUponeBrandBase_Load(object sender, EventArgs e)
        {
            BIND_BRANDNAME(); bind_sampletype();

        }
        private void bind_sampletype()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.IU_bomlist1("BINDMASTERTYPE");
            ddlsampletype.DataSource = dt;
            ddlsampletype.DisplayMember = "sampletype";
            ddlsampletype.ValueMember = "id";


        }
        private void BIND_BRANDNAME()
        {

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetBrandProfile11("GetBrandProfile11");
            if (dt.Rows.Count > 0)
            {
                gvBrandList.DataSource = dt;
                Common.gridcolor2(gvBrandList);
            }
        }

        private void btnAddItem1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            foreach (DataGridViewRow dradmin in gvBrandList.Rows)
            {
                if (Convert.ToBoolean(dradmin.Cells[0].Value) == true)
                {
                    Int32 _BRANDID = 0;
                    _BRANDID = Convert.ToInt32((dradmin.Cells["brandid"].Value.ToString()));
                    App_Code.SampleBaseOnBrandWise a = new App_Code.SampleBaseOnBrandWise()
                    {
                        brandid = _BRANDID,
                        Size = txtsize.Text.Trim(),
                        SampleType = Convert.ToInt32(ddlsampletype.SelectedValue.ToString()),
                    };
                    context.SampleBaseOnBrandWises.InsertOnSubmit(a);
                    context.SubmitChanges();
                }
            }
            BIND_BRANDNAME(); bind_sampletype();txtsize.Text = "";
            MessageBox.Show("Sample Type Allocate Successfully..!");
        }

        private void gvBrandList_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvBrandList.IsCurrentCellDirty)
            {
                gvBrandList.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
    }
}
