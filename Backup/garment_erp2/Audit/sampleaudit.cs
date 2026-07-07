using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.Audit
{
    public partial class sampleaudit : Form
    {
        public sampleaudit()
        {
            InitializeComponent();
        }

        private void sampleaudit_Load(object sender, EventArgs e)
        {
            Bind_Grid();
        }
        private void Bind_Grid()
        {
            BAL_audit balaudit = new BAL_audit();
            DataTable dt = new DataTable();
            dt = balaudit.getauditprofile_ADMIN("getdetailsbyid1");
            if (dt.Rows.Count > 0)
            {
                gvauditmaster.DataSource = dt;
                Common.gridcolor1(gvauditmaster);
            }
        }
        private bool Validation_SampleAudit()
        {
            bool flag = false;

            try
            {

                if (txtauditcomment.Text.ToString().Trim() == "" || txtauditcomment.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Blank Audit can not be entered.", "Blank Remark Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtauditcomment.Focus();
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

        public void Insercommentrecord()
        {
            if (Validation_SampleAudit().Equals(true))
            {
                string _auditstatus = string.Empty;


                for (int i = 0; i < gvauditmaster.SelectedRows.Count; i++)
                {
                    if (rbtapproved.Checked == true) { _auditstatus = rbtapproved.Text; }
                    else if (rbtreject.Checked == true) { _auditstatus = rbtreject.Text; }

                    // Column 2 is the name column

                    Int32 _smid = Convert.ToInt32(gvauditmaster.SelectedRows[i].Cells["sampleid"].Value);
                    App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                    var getsampleid = (from x in context.sampleplanrequests
                                       where x.sampleid == _smid
                                       select x).ToList();
                    if (getsampleid.Count() > 0)
                    {
                        foreach (App_Code.sampleplanrequest sm in getsampleid)
                        {
                            sm.status = "HANDOVER";
                            sm.auditmakername = Common.Username1;
                            sm.auditcomment = txtauditcomment.Text.Trim().ToUpper();
                            sm.auditstatus = _auditstatus.ToUpper();
                            sm.auditmakersendtodate = DateTime.Now;
                            sm.handoverdate = DateTime.Now.ToString("dd/MMM/yyyy");
                            context.SubmitChanges();
                        }
                    }
                }
                MessageBox.Show("Selected Sampling Row's Upadate SUCCESSFULLY");
                Bind_Grid();
            }

        }
        private void btnupdateaudit_Click(object sender, EventArgs e)
        {
            Insercommentrecord();
        }

        private void txtetno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_audit balaudit = new BAL_audit();
                DataTable dt = new DataTable();
                dt = balaudit.getauditprofile_ADMIN("getdetailsbyid1");
                if (dt.Rows.Count > 0)
                {
                    DataView dv1 = new DataView();
                    dv1 = dt.DefaultView;
                    dv1.RowFilter = "etno= '" + txtetno.Text.Trim().ToUpper() + "'";
                    dt = dv1.ToTable();

                    if (dt.Rows.Count > 0)
                    {
                        gvauditmaster.DataSource = dt;
                        Common.gridcolor1(gvauditmaster);
                    }

                }
            }
        }

        private void gvauditmaster_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void txtsampleid_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtsampleid.Text != "")
            {
                if (e.KeyCode == Keys.Enter)
                {
                    getsampledetailsbyid(Convert.ToInt32(txtsampleid.Text));
                }
            }
        }

        private void getsampledetailsbyid(int p)
        {
            BAL_audit balaudit = new BAL_audit();
            DataTable dt = new DataTable();
            dt = balaudit.getauditprofile_ADMIN("getdetailsbyid1");
            if (dt.Rows.Count > 0)
            {
                DataView dv1 = new DataView();
                dv1 = dt.DefaultView;
                dv1.RowFilter = "sampleid= '" + txtsampleid.Text.Trim().ToUpper() + "'";
                dt = dv1.ToTable();

                if (dt.Rows.Count > 0)
                {
                    gvauditmaster.DataSource = dt;
                    Common.gridcolor1(gvauditmaster);
                }
                else
                {
                    gvauditmaster.DataSource = null;
                    string _status = Common.GETSAMPLESTATUS(p);
                    MessageBox.Show("SELECTED " + txtsampleid.Text + "Status - " + _status + "");
                    txtsampleid.Focus();
                }
            }

        }
    }
}
