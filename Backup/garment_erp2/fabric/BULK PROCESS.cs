using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace garment_erp2.fabric
{
    public partial class BULK_PROCESS : Form
    {
        Int32 _lpono_master = 0;
        public BULK_PROCESS()
        {
            InitializeComponent();
        }

      

        private void BULK_PROCESS_Load(object sender, EventArgs e)
        {

        }
        public void alldata(Int32 _lpono)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dataGridView1.DataSource = dt;
            
            dt = bal.getbookinglistbyid("getdetailsbulkprocebylponumber", _lpono);
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor1(dataGridView1);

            }

        }
        private void btnsearchlpono_Click(object sender, EventArgs e)
        {
            if (txtsearchlpono.Text != "")
            {
                bind_purchaseorder1(Convert.ToInt32(txtsearchlpono.Text));
                alldata(Convert.ToInt32(txtsearchlpono.Text));
            }
        }
        public void bind_purchaseorder1(Int32 _lpono)
        {


            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt2 = null;
            dt3 = null;
            gvfabricprocess.DataSource = null;
            //dt = bal.Getsubcategorynamebyid("fabricpurchaseorderbylpono", _lpono);
            dt = bal.getbookinglistbyid("fabricpurchaseorderbylpono_NEW", _lpono);

            if (dt.Rows.Count <= 0) { dt = bal.Getsubcategorynamebyid2("fabricpurchaseorderbylpono", _lpono); }


            if (dt != null && dt.Rows.Count > 0)
            {
                gvfabricprocess.DataSource = dt;
                gvfabricprocess.Columns["LPOITEMID"].Visible = false;
                Common.gridcolor1(gvfabricprocess);
                
            }
        }

        private void txtsearchlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_purchaseorder1(Convert.ToInt32(txtsearchlpono.Text));
            }
        }
        private bool Validation_BULKPROCESS()
        {
            bool flag = false;

            try
            {

                if (ddlswatchtype.Text.ToString().Trim() == "" || ddlswatchtype.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Select Swatch Type!"); ddlswatchtype.Focus();
                }
                else if (ddlstatus.Text.ToString().Trim() == "" || ddlstatus.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Selection Status!"); ddlstatus.Focus();
                }
                else if (txtcomment.Text.ToString().Trim() == "" || txtcomment.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("BLANK COMMENT/REMARK NOT ALLOWED !", "BLANK COMMENT", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtcomment.Focus();
                }
                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (Validation_BULKPROCESS().Equals(true))
            {
                foreach (DataGridViewRow rw in gvfabricprocess.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        _lpono_master = Convert.ToInt32(rw.Cells["lpono"].Value);
                        App_Code.fabricbulkprocess b = new garment_erp2.App_Code.fabricbulkprocess()
                        {
                            comment = txtcomment.Text.Trim().ToUpper(),
                            datetime = DateTime.Now,
                            status = ddlstatus.Text.Trim().ToUpper(),
                            lpoitemid = Convert.ToInt32(rw.Cells["lpoitemid"].Value),
                            lpono = Convert.ToInt32(rw.Cells["lpono"].Value),
                            swatchtype = ddlswatchtype.Text.Trim().ToUpper(),
                            username = Common.Username1,
                        };
                        context.fabricbulkprocesses.InsertOnSubmit(b);
                        context.SubmitChanges();

                    }

                }
                MessageBox.Show("DATA ENTERED SUCCESSFULLY");
                alldata(Convert.ToInt32(_lpono_master));
                Clear_Grid_Check();
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvfabricprocess.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }

        private void gvfabricprocess_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvfabricprocess.IsCurrentCellDirty)
            {
                gvfabricprocess.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

    }
}
