using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabric
{
    public partial class FABRICINVOICEVIEWDOC : Form
    {
        public FABRICINVOICEVIEWDOC()
        {
            InitializeComponent();
        }
    


        private void gvInvList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {

                string st = gvInvList.Rows[e.RowIndex].Cells["invoiceno"].Value.ToString().Trim();
                string fname = gvInvList.Rows[e.RowIndex].Cells["filename"].Value.ToString().Trim();

                string imgpath = Application.StartupPath.ToString() + "\\FABRICINVOICE\\";
                imgpath = imgpath.Trim() + "\\" + st.Trim() + "\\" + fname.ToString();
                if (imgpath.Trim() != "")
                { pictureBox1.Load(imgpath); }
                //Load_Image(imgpath); 

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        private void FABRICINVOICEVIEWDOC_Load(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("fabricinvoiceuploadingdocuments");
            if (dt.Rows.Count > 0)
            {


                ddlInvNo.DataSource = dt;
                ddlInvNo.DisplayMember = "invoiceno";
                ddlInvNo.ValueMember = "invoiceno";

            }
        }

        private void ddlInvNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlInvNo.Text != "" && ddlInvNo.Text != null && ddlInvNo.Text != "System.Data.DataRowView" && ddlInvNo.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                var getinv = (from x in context.fabricinvoiceuploadingdocuments
                              select new
                              {
                                  x.invoiceno,
                                  x.filename,
                                  x.username,
                              }).ToList();
                if (getinv.Count() > 0)
                {
                    gvInvList.DataSource = getinv;
                }
            }
        }

        private void gvInvList_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {

            if (gvInvList.IsCurrentCellDirty)
            {
                gvInvList.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
       
   

        public void zoom()
        {

        }
       

    }
}
