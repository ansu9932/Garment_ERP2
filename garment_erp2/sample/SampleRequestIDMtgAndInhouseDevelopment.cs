using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class SampleRequestIDMtgAndInhouseDevelopment : Form
    {
        public SampleRequestIDMtgAndInhouseDevelopment()
        {
            InitializeComponent();
        }

        private void txtheight_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpath_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {

        }

        private void btnAddItem1_Click(object sender, EventArgs e)
        {

        }

        private void txttargetdate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void bind_season()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = null;
            dt = balacc.checklist_pomislist1111("getseasonlist");
            if (dt.Rows.Count > 0)
            {
                txtseason.DataSource = dt;
                txtseason.DisplayMember = "season";
                txtseason.ValueMember = "season";

            }
        }
        private void BIND_BRANDNAME()
        {

            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetBrandProfile11("GetBrandProfile11");
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandid";
                gvBrandList.DataSource = dt;
                Common.gridcolor2(gvBrandList);
            }
        }

        private void SampleRequestIDMtgAndInhouseDevelopment_Load(object sender, EventArgs e)
        {
            BIND_BRANDNAME();
            bind_season();
            GetSmpleRequestList();
            pnlCreate.Visible = false;
            this.WindowState = FormWindowState.Maximized;

        }
 

        private void btnCreate_Click(object sender, EventArgs e)
        {
            pnlCreate.Visible = true;
        }

        private void btnAddItem1_Click_1(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dradmin in gvBrandList.Rows)
            {
                if (Convert.ToBoolean(dradmin.Cells[0].Value) == true)
                {
                    Int32 _BRANDID = 0;
                    _BRANDID = Convert.ToInt32((dradmin.Cells["brandid"].Value.ToString()));

                    //INSERT_SampleRequestIDMtgAndInhouseDevelopment
                    BAL_Add_SampleLegthlibrary balsmp = new BAL_Add_SampleLegthlibrary();
                    BO_Add_Fabric obj = new BO_Add_Fabric();
                    obj.Date = DateTime.Now;
                    obj.Meetingdate = Convert.ToDateTime(dateTimePicker1.Text.Trim()).ToString("dd/MMM/yyyy");
                    obj.Brandid = Convert.ToInt32(ddlbrandname.SelectedValue.ToString());
                    obj.Selectiontype = lblselectiontype.Text.Trim();
                    obj.Season = txtseason.Text.Trim() + txtseasonyear.Text.Trim();
                    obj.Qty1 = Convert.ToDecimal(TXTQTY.Text.Trim());
                    obj.ETFNo1 = Convert.ToInt32(txtetfno.Text.Trim());
                    obj.Unitqty = "MTR";
                    obj.Username = Common.username;
                    obj.Status = "OPEN";
                    obj.SwatchDetails = txtswatchenquirydetails.Text.Trim().ToUpper();

                    obj.Color = txtcolor.Text.Trim().ToUpper();
                    try
                    {
                        balsmp.INSERT_SampleRequestIDMtgAndInhouseDevelopment("INSERT_SampleRequestIDMtgAndInhouseDevelopment", obj);
                        GetSmpleRequestList();

                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
            
        }
        public void GetSmpleRequestList()
        {
            dataGridView1.Columns.Clear();
            BAL_Add_SampleLegthlibrary balsmp = new BAL_Add_SampleLegthlibrary();
            DataTable dt = new DataTable();
            dt = balsmp.GetRequestListonlySmple("GetRequestListonlySmple");
            dataGridView1.DataSource = dt;
            Common.gridcolor2(dataGridView1);

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
            dataGridView1.Columns.Add(btn);
            btn.HeaderText = "Action";
            btn.Text = "Action!";
            btn.Name = "btnAction";
            btn.UseColumnTextForButtonValue = true;
            
        }

        private void rbtswatchenquiry_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtswatchenquiry.Checked == true)
            {
                lblselectiontype.Text = rbtswatchenquiry.Text.ToUpper();

            }
            else if (rbtsamplelengthrequired.Checked == true)
            {
                lblselectiontype.Text = rbtsamplelengthrequired.Text.ToUpper();
            }

        }

        private void rbtsamplelengthrequired_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtswatchenquiry.Checked == true)
            {
                lblselectiontype.Text = rbtswatchenquiry.Text.ToUpper();

            }
            else if (rbtsamplelengthrequired.Checked == true)
            {
                lblselectiontype.Text = rbtsamplelengthrequired.Text.ToUpper();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlCreate.Visible = false;
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["btnAction"].Index && e.RowIndex >= 0)
            {
                Int32 _id = 0;
                _id = Convert.ToInt32(dataGridView1["requestid", e.RowIndex].Value.ToString());

                sample.SmpleRequestView d = new SmpleRequestView();
                d._RID = Convert.ToInt32(_id);
                this.Close();
                d.Show();

            }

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
