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
    public partial class addgrvjobworkd : Form
    {
        public addgrvjobworkd()
        {
            InitializeComponent();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            //if (Validation_GRVAPPROVAL().Equals(true))
            //{
            if (txtsearchjobid.Text != "")
            {
                searchtrims(Convert.ToInt32(txtsearchjobid.Text)); bind_grid_jobword();
            }
            else
            {
                MessageBox.Show("Required Job ID", "JOB NO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtsearchjobid.Text = ""; txtsearchjobid.Focus();

            }
        }
        public void searchtrims(Int32 lpono)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvtrimsorderdetails.DataSource = null;
            dt = bal.IU_bomlist("JOBWORKLISTBYID", Convert.ToInt32(txtsearchjobid.Text));

            if (dt.Rows.Count > 0)
            {
                gvtrimsorderdetails.DataSource = dt;
                Common.gridcolor1(gvtrimsorderdetails);
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                foreach (DataGridViewRow dr in gvtrimsorderdetails.Rows)
                {

                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        // = Convert.ToInt32(dr.Cells["lpoitemid"].Value.ToString().Trim());
                        //_receivedqty = Convert.ToDecimal(dr.Cells[1].Value.ToString().Trim()); //receivedqty
                        //_balanceqty = Convert.ToDecimal(dr.Cells["BALQTY"].Value.ToString().Trim());
                        decimal _percentage = decimal.Zero;
                        _percentage = Convert.ToDecimal(1.00);
                        if (dr.Cells["cuttype"].Value.ToString().ToUpper() == "BAIS CUT")
                        {
                            _percentage = Convert.ToDecimal(1.28);
                        }
                        App_Code.jobworkstocklist jw = new garment_erp2.App_Code.jobworkstocklist()
                        {
                            bomitemid = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString().Trim()),
                            codex = 0,
                            color =Convert.ToString(dr.Cells["color"].Value.ToString().ToUpper()),
                            composition = Convert.ToString(dr.Cells["composition"].Value.ToString().Trim().ToUpper()),
                            cuttype = Convert.ToString(dr.Cells["cuttype"].Value.ToString().Trim().ToUpper()),
                            date = DateTime.Now.ToString("dd/MMM/yyyy"),
                            //DateTime ckDate = DateTime.Parse("13/Jan/2015"),
                            dono = Convert.ToInt32(dr.Cells["fabdono"].Value.ToString().Trim()),
                            etfno = Convert.ToString(dr.Cells["etfno"].Value.ToString().Trim().ToUpper()),
                            grossweightissue = decimal.Zero,
                            invoiceno = Convert.ToString(txtinvoiceno.Text.Trim().ToUpper()),
                            isactive = true,
                            itemid = 0,
                            jobcost = decimal.Zero,
                            itemname = Convert.ToString(dr.Cells["itemname"].Value.ToString().Trim().ToUpper()),
                            location = Convert.ToString(txtlocation.Text.Trim().ToUpper().Trim()),
                            noofcoils = Convert.ToDecimal(dr.Cells[1].Value.ToString().Trim().ToUpper()),
                            ydspercoils = Convert.ToDecimal(dr.Cells[2].Value.ToString().Trim().ToUpper()),
                            totalfebqty=0,
                            totalcost=0,
                            totaladdtvacst=0,
                            invoicenoofcoils = Convert.ToDecimal(dr.Cells[1].Value.ToString().Trim().ToUpper()),
                            invoiceydspercoils = Convert.ToDecimal(dr.Cells[2].Value.ToString().Trim().ToUpper()),
                            otherreferencename = null,
                            jobid = Convert.ToInt32(dr.Cells["jobid"].Value.ToString()),
                            peryds = 0,
                            size = Convert.ToString(dr.Cells["size"].Value.ToString().ToUpper().Trim()),
                            stockstatus = Convert.ToString(dr.Cells["stockstatus"].Value.ToString().ToUpper().Trim()),
                            username = Common.Username1,
                            grossweightreceived = Convert.ToDecimal(0),
                            purchasename=null,
                            percentage = 0,
                            deleverno = Convert.ToString(txtdelevernote.Text.Trim().ToUpper().Trim()),
                            totalrunningyds = Convert.ToDecimal(dr.Cells["ttlrunningyard"].Value.ToString().ToUpper()),
                            grvno = 0,
                            regid = Convert.ToInt32(Common.UserID),
                            addpercentage = _percentage,
                        };
                        context.jobworkstocklists.InsertOnSubmit(jw);
                        context.SubmitChanges();
                        bind_grid_jobword();

                    }
                }
                MessageBox.Show("DATA ENTER SUCCESSFULLY");

       
        }

        private void bind_grid_jobword()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.bind_jobworkbyzero("bind_jobworkbyzero", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                gvgrvdetails.DataSource = dt;
                Common.gridcolor1(gvgrvdetails);
            }

        }

        private void gvtrimsorderdetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {

        }

        private void txtsearchjobid_TextChanged(object sender, EventArgs e)
        {
            //if (Validation_GRVAPPROVAL().Equals(true))
            //{
            if (txtsearchjobid.Text != "")
            {
                searchtrims(Convert.ToInt32(txtsearchjobid.Text)); bind_grid_jobword();
            }
            else
            {
                MessageBox.Show("Required Job ID", "JOB NO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtsearchjobid.Text = ""; txtsearchjobid.Focus();

            }
        }

        private void btngrvadd_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.grvnojobworkdetail gw = new garment_erp2.App_Code.grvnojobworkdetail()
            {
                datetime = DateTime.Now,
                isactive = true,
                regid = Common.UserID,
            };
            context.grvnojobworkdetails.InsertOnSubmit(gw);
            context.SubmitChanges();
            if (gw.jobworkgrvno > 0)
            {
                var getall = (from x in context.jobworkstocklists
                              where x.grvno == 0 && x.regid == Common.UserID
                              select x).ToList();
                if (getall.Count > 0)
                {
                    foreach (App_Code.jobworkstocklist jw in getall)
                    {
                        jw.grvno = gw.jobworkgrvno;
                        context.SubmitChanges();
                    }
                }
                MessageBox.Show(gw.jobworkgrvno + " GRV NO GENERATED");
                CLEAR_aLL();
            }
        }

        private void CLEAR_aLL()
        {
            gvgrvdetails.DataSource = null;
            gvtrimsorderdetails.DataSource = null;
            txtdelevernote.Text = "";
            txtgwreceived.Text = "";
            txtinvoiceno.Text = "";

        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("NOT ALLOWED");
        }

        private void btnselectall_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvtrimsorderdetails.Rows)
            {

                dr.Cells[0].Value = true;
            }
        }

        private void btnunselect_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvtrimsorderdetails.Rows)
            {

                dr.Cells[0].Value = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvgrvdetails.Rows)
            {

                dr.Cells[0].Value = true;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvgrvdetails.Rows)
            {

                dr.Cells[0].Value = false;
            }
        }
    }
}
