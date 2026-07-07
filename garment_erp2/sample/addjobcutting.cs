using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.sample
{
    public partial class addjobcutting : Form
    {
        Int32 _styleoreritemid = 0;

        public addjobcutting()
        {
            InitializeComponent();
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void txtsize_LostFocus(object sender, EventArgs e)
        {
            if (txtsize.Text != "")
            {
                decimal _noofrunningyardperyard = decimal.Zero;
                decimal _needtobiascut = decimal.Zero;
                _noofrunningyardperyard = Convert.ToDecimal((Convert.ToDecimal(txtwidthinmm.Text)) - (200));
                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2) / Convert.ToDecimal(txtsize.Text);

                _needtobiascut = Convert.ToDecimal(txttotalrunningyard.Text) / (_noofrunningyardperyard);
                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                _needtobiascut = decimal.Round(_needtobiascut, 2);

                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                txtrunningyardperyard.Text = _noofrunningyardperyard.ToString();
                txtbiascut.Text = _needtobiascut.ToString();
            }
        }
        private void bind_createbomlist()
        {
            DataTable dt1 = new DataTable();
            DataTable dtmerge = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvorderlist.DataSource = null;
            Int32 _styleoreritemid = 0;
            dt1 = bal.Getsubcategorynamebyid1("getorderlistbybookno", Convert.ToInt32(txtbookno.Text.ToString()), Convert.ToInt32(Common.UserID));
            dtmerge.Merge(dt1);
            if (dtmerge != null && dtmerge.Rows.Count > 0)
            {
                //dtmain = dtmerge;
                gvorderlist.DataSource = dtmerge;
                //gvorderlist.Columns["orderqty"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                _styleoreritemid = Convert.ToInt32(dtmerge.Rows[0]["styleorderitemid"].ToString());
                Common.gridcolor1(gvorderlist);

            }
        }

        private void txtbookno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_createbomlist();
            }
        }

        private void gvorderlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //button3.PerformClick();
            TXTPONO.Text = "";
            lblbookqty.Text = "0";
            Int32 _orderqty = 0;
            string strpono = "";
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getpono = (from x in context.generatepos
                           where x.bookno == txtbookno.Text
                           select new
                           {
                               x.pono,
                           }).ToList();
            if (getpono.Count() > 0)
            {
                for (int k = 0; k < getpono.Count(); k++)
                {
                    if (k == 0)
                    {
                        strpono = getpono[k].pono.ToString();
                    }
                    else
                    {
                        if (strpono != getpono[k].pono.ToString())
                        {
                            strpono = strpono + "," + getpono[k].pono.ToString();
                        }
                    }
                }
            }
            TXTPONO.Text = strpono.ToString();
            int i = 0;

            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    _orderqty += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
                    txtcolor.Text = rw.Cells["color"].Value.ToString();
                    lblbookqty.Text = Convert.ToString(_orderqty.ToString());
                    _styleoreritemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                    txtetfno.Text = rw.Cells["etfno"].Value.ToString();
                }

            }
        }

        private void gvorderlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvorderlist.IsCurrentCellDirty)
            {
                gvorderlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void txttotalrunningyard_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtconsuption_TextChanged(object sender, EventArgs e)
        {
            if (CHKCOMMONSTOCK.Checked == true) { lblbookqty.Text = TXTCOMMONITEMORDERQTY.Text.Trim(); }

            txttotalrunningyard.Text = Convert.ToString(Convert.ToDecimal(txtconsuption.Text) * Convert.ToDecimal(lblbookqty.Text));


        }

        private void bind_grid()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvjobcuttinglist.DataSource = null;
            dt = bal.IU_bomlist1("JOBWORKLISTBYZERO");

            if (dt.Rows.Count > 0)
            {
                gvjobcuttinglist.DataSource = dt;
                Common.gridcolor1(gvjobcuttinglist);
            }
        }

        private void btnadd_Click_1(object sender, EventArgs e)
        {

        }

        private void txtsearchjobid_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtsearchjobid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                gvjoblistapproval.DataSource = null;

                dt = bal.IU_bomlist("JOBWORKLISTBYID1111", Convert.ToInt32(txtsearchjobid.Text));
                if (dt.Rows.Count == 0)
                {
                    dt = bal.IU_bomlist("JOBWORKLISTBYID", Convert.ToInt32(txtsearchjobid.Text));
                }
                gvjoblistapproval.Columns.Clear();

                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["STATUS"].ToString().ToUpper() != "APPROVED")
                    {
                        gvjoblistapproval.DataSource = dt;
                        Common.gridcolor1(gvjoblistapproval);

                        DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                        gvjoblistapproval.Columns.Add(btn1);
                        btn1.HeaderText = "EDIT";
                        btn1.Text = "EDIT";
                        btn1.Name = "btnedit";
                        btn1.Width = 100;
                        btn1.UseColumnTextForButtonValue = true;
                    }
                }
            }
        }
        public void bindjobworkbyzero()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            gvjobcuttinglist.DataSource = null;
            var getdetailsbyzero = (from x in context.createbomdetails
                                    where x.jobid == "0" && x.regid == Common.UserID
                                    select x).ToList();

            if (getdetailsbyzero.Count() > 0)
            {
                gvjobcuttinglist.DataSource = getdetailsbyzero;
                gvjobcuttinglist.Columns["bomitemid"].Visible = false;
                Common.gridcolor1(gvjobcuttinglist);
            }
        }
        private void btngeneratejobid_Click(object sender, EventArgs e)
        {
            string _jobworkstatus = "";

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (CHKCOMMONSTOCK.Checked == true)
            {
                _jobworkstatus = "COMMON STOCK";

            }
            else if (CHKCOMMONSTOCK.Checked == false)
            {
                _jobworkstatus = "UNAPPROVED";
            }
            App_Code.jobcuttinglist j = new garment_erp2.App_Code.jobcuttinglist()
            {
                jobworkcompanyname = txtjobworkcompanyname.Text.Trim().ToUpper(),
                approvaldatetime = null,
                approvedbyusername = null,
                datetime = DateTime.Now,
                fabricdonumber = 0,
                fabricusername = null,
                isactive = true,
                fabricweightissued = decimal.Zero,
                username = Common.Username1,
                status = _jobworkstatus.ToUpper(),

            };
            context.jobcuttinglists.InsertOnSubmit(j);
            context.SubmitChanges();
            if (j.jobid > 0)
            {
                foreach (DataGridViewRow dr in gvjobcuttinglist.Rows)
                {
                    Int32 _bomitemid = 0;
                    if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {
                            _bomitemid = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());


                            var getdetailsbyzero = (from x in context.createbomdetails
                                                    where x.jobid == "0" && x.regid == Common.UserID && x.bomitemid == _bomitemid
                                                    select x).ToList();
                            if (getdetailsbyzero.Count() > 0)
                            {
                                foreach (App_Code.createbomdetail jm in getdetailsbyzero)
                                {
                                    jm.jobid = j.jobid.ToString();
                                    jm.status = _jobworkstatus.ToString();
                                    context.SubmitChanges();
                                }
                            }
                        }
                    }
                }
                MessageBox.Show("JOBWORK " + j.jobid + " Number generated");
                bindjobworkbyzero();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void BIND_subcategoryname(Int32 p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getsubcategorynamebyid("bindcategoryname", p);
            if (dt.Rows.Count > 0)
            {

                ddlsubcategoryname.DataSource = dt;
                ddlsubcategoryname.DisplayMember = "subcategoryname";
                ddlsubcategoryname.ValueMember = "trimssubcategoryid";

            }

        }
        private void addjobcutting_Load(object sender, EventArgs e)
        {
            BIND_subcategoryname(5);
            bindjobworkbyzero();
            txtjobworkcompanyname.Text = "EURO TROUSER MFG.CO.(FZC)";
            this.WindowState = FormWindowState.Maximized;
        }
        private void btndelete_Click(object sender, EventArgs e)
        {
            //DELETE FROM BOMLIST
            erpdbDataContext context = new erpdbDataContext();

            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to delete this record?", "Delete Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    Int32 _lpoitemid = 0;
                    foreach (DataGridViewRow dr in gvjobcuttinglist.Rows)
                    {
                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());


                                var getitembookeddetails = (from x in context.createbomdetails
                                                            where x.bomitemid == _lpoitemid
                                                            select x).ToList();
                                if (getitembookeddetails.Count() > 0)
                                {
                                    foreach (createbomdetail bitem in getitembookeddetails)
                                    {
                                        context.createbomdetails.DeleteOnSubmit(bitem);
                                    }
                                    try
                                    {
                                        context.SubmitChanges();


                                    }
                                    catch (Exception e1)
                                    {
                                        Console.WriteLine(e1);
                                    }

                                }
                            }
                        }
                    }
                    MessageBox.Show("DELETE DATA SUCCESSFULLY", "DELETE RECORD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    bindjobworkbyzero();
                }

            }
            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvjobcuttinglist.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            //EDIT FROM BOMLIST
            erpdbDataContext context = new erpdbDataContext();

            try
            {

                if (DialogResult.Yes == MessageBox.Show("You want TO EDIT this record?", "EDIT Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    Int32 _lpoitemid = 0;
                    int i = 0;

                    foreach (DataGridViewRow dr in gvjobcuttinglist.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                        }
                    }
                    if (i > 1)
                    {
                        if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                            foreach (DataGridViewRow dr in gvjobcuttinglist.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    dr.Cells[0].Value = null;
                                }
                            }
                    }
                    else
                    {

                        foreach (DataGridViewRow dr in gvjobcuttinglist.Rows)
                        {
                            if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                            {
                                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                                {
                                    _lpoitemid = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());

                                    var getdetailsbyzero = (from x in context.createbomdetails
                                                            where x.bomitemid == _lpoitemid
                                                            select x).ToList();

                                    if (getdetailsbyzero.Count() > 0)
                                    {
                                        LBLJOBITEMID.Text = _lpoitemid.ToString();
                                        txtetfno.Text = getdetailsbyzero[0].etfno.ToString();
                                        TXTPONO.Text = getdetailsbyzero[0].pono.ToString();
                                        txtconsuption.Text = getdetailsbyzero[0].runningyard.ToString();
                                        txtcutttype.Text = getdetailsbyzero[0].cuttype.ToString();
                                        txtrunningyardperyard.Text = getdetailsbyzero[0].noofrunningyardperyard.ToString();
                                        txtsize.Text = getdetailsbyzero[0].size.ToString();
                                        txttotalrunningyard.Text = getdetailsbyzero[0].ttlrunningyard.ToString();
                                        txtunitprice.Text = getdetailsbyzero[0].trimsunitprice.ToString();
                                        txtwidthinmm.Text = getdetailsbyzero[0].fabricwidhinmm.ToString();
                                        txtbiascut.Text = getdetailsbyzero[0].needbiascut.ToString();
                                        btnadd.Text = "&Update";
                                    }

                                }
                            }
                        }
                    }

                }

            }


            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void txtsearchjobid_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnapproval_Click(object sender, EventArgs e)
        {
            //JOBWORK APPROVAL
            App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
            var GETJOBDETAILS = (from x in CONTEXT.jobcuttinglists
                                 where x.jobid == Convert.ToInt32(txtsearchjobid.Text)
                                 select x).ToList();
            if (GETJOBDETAILS.Count() > 0)
            {
                foreach (App_Code.jobcuttinglist jw in GETJOBDETAILS)
                {
                    jw.status = "APPROVED";
                    jw.approvedbyusername = Common.Username1;
                    jw.approvaldatetime = DateTime.Now;
                    CONTEXT.SubmitChanges();
                }

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                gvjoblistapproval.DataSource = null;
                dt = bal.IU_bomlist("JOBWORKLISTBYID", Convert.ToInt32(txtsearchjobid.Text));

                if (dt.Rows.Count > 0)
                {
                    gvjoblistapproval.DataSource = dt;
                    Common.gridcolor1(gvjoblistapproval);
                }

            }

        }

        private void btnunapproved_Click(object sender, EventArgs e)
        {
            // JOBWORK UNAPPROVED

            //JOBWORK APPROVAL
            App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
            var GETJOBDETAILS = (from x in CONTEXT.jobcuttinglists
                                 where x.jobid == Convert.ToInt32(txtsearchjobid.Text)
                                 select x).ToList();
            if (GETJOBDETAILS.Count() > 0)
            {
                foreach (App_Code.jobcuttinglist jw in GETJOBDETAILS)
                {
                    jw.status = "UNAPPROVED";
                    jw.approvedbyusername = Common.Username1;
                    jw.approvaldatetime = DateTime.Now;
                    CONTEXT.SubmitChanges();
                }

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                gvjoblistapproval.DataSource = null;
                dt = bal.IU_bomlist("JOBWORKLISTBYID", Convert.ToInt32(txtsearchjobid.Text));

                if (dt.Rows.Count > 0)
                {
                    gvjoblistapproval.DataSource = dt;
                    Common.gridcolor1(gvjoblistapproval);
                }

            }

        }

        private void btndeactive_Click(object sender, EventArgs e)
        {
            //JOB WORK DE-ACTIVE
            App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
            var GETJOBDETAILS = (from x in CONTEXT.jobcuttinglists
                                 where x.jobid == Convert.ToInt32(txtsearchjobid.Text)
                                 select x).ToList();
            if (GETJOBDETAILS.Count() > 0)
            {
                foreach (App_Code.jobcuttinglist jw in GETJOBDETAILS)
                {
                    jw.status = "DEACTIVE";
                    jw.approvedbyusername = Common.Username1;
                    jw.approvaldatetime = DateTime.Now;
                    jw.isactive = false;
                    CONTEXT.SubmitChanges();
                }

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                gvjoblistapproval.DataSource = null;
                dt = bal.IU_bomlist("JOBWORKLISTBYID", Convert.ToInt32(txtsearchjobid.Text));

                if (dt.Rows.Count > 0)
                {
                    gvjoblistapproval.DataSource = dt;
                    Common.gridcolor1(gvjoblistapproval);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //get print priview
            //print TRIMS PURCHASE ORDER List


            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to Print this record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    System.Data.DataTable dtreport = new System.Data.DataTable();
                    BAL_booking bal = new BAL_booking();
                    dtreport = bal.IU_bomlist("JOBWORKLISTBYID_print", Convert.ToInt32(txtsearchjobid.Text));
                    if (dtreport.Rows.Count == 0)
                    {
                        dtreport = bal.IU_bomlist("JOBWORKLISTBYID", Convert.ToInt32(txtsearchjobid.Text));
                    }
                    if (dtreport.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report("jobworkprint", "", dtreport, "L");
                        r.Show();
                    }
                    else
                    {
                        MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }

                }

            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void CHKCOMMONSTOCK_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKCOMMONSTOCK.Checked == true)
            {
                btngeneratejobid.Text = "COMMON STOCK";
                TXTCOMMONITEMORDERQTY.Visible = true;
            }
            else if (CHKCOMMONSTOCK.Checked == false)
            {
                btngeneratejobid.Text = "JOB ID";
                TXTCOMMONITEMORDERQTY.Visible = false;
            }
        }

        private void txtjobworkcompanyname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtsize_TextChanged(object sender, EventArgs e)
        {

            if (txtsize.Text != "")
            {
                decimal _noofrunningyardperyard = decimal.Zero;
                decimal _needtobiascut = decimal.Zero;
                _noofrunningyardperyard = Convert.ToDecimal((Convert.ToDecimal(txtwidthinmm.Text)) - (200));
                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2) / Convert.ToDecimal(txtsize.Text);

                _needtobiascut = Convert.ToDecimal(txttotalrunningyard.Text) / (_noofrunningyardperyard);
                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                _needtobiascut = decimal.Round(_needtobiascut, 2);

                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                txtrunningyardperyard.Text = _noofrunningyardperyard.ToString();
                txtbiascut.Text = _needtobiascut.ToString();
            }
        }

        private void txtetfno_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtwidthinch_TextChanged(object sender, EventArgs e)
        {
            txtwidthinmm.Text = Convert.ToString(Convert.ToDecimal(25.4) * Convert.ToDecimal(txtwidthinch.Text));
        }

        private void TXTSIZEINCH_TextChanged(object sender, EventArgs e)
        {
            txtsize.Text = Convert.ToString(Convert.ToDecimal(25.4) * Convert.ToDecimal(TXTSIZEINCH.Text));
        }

        private void pnltrimspurchasemode_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvjobcuttinglist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvorderlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //UPDATE 
            foreach (DataGridViewRow rw in gvjoblistapproval.Rows)
            {
                this.Text = "PLEASE WAIT....... WHILE UPDATING.";
                this.Enabled = false;
                gvjoblistapproval.Enabled = false;


                Int32 _bomitemid = Convert.ToInt32(rw.Cells["bomitemid"].Value.ToString());


                var updatelpo = (from x in context.createbomdetails
                                 where x.bomitemid == _bomitemid
                                 select x).ToList();
                if (updatelpo.Count() > 0)
                {
                    //Calculate_totalqty(Convert.ToInt32(rw.Cells["orderqty"].Value), Convert.ToDecimal(rw.Cells["consuption"].Value), Convert.ToDecimal(rw.Cells["consuption"].Value));

                    decimal _convervalue1 = decimal.Zero;
                    decimal totalaed = decimal.Zero;

                    foreach (App_Code.createbomdetail c in updatelpo)
                    {
                        c.lastupdatedate = DateTime.Now.ToString();
                        c.color = (rw.Cells["COLOR"].Value.ToString().Trim());
                        c.etfno = (rw.Cells["etfno"].Value.ToString().Trim());
                        c.fabdono = Convert.ToInt32(rw.Cells["fabdono"].Value.ToString().Trim());
                        context.SubmitChanges();
                    }
                }
                //updatesupplierdetails(Convert.ToInt32(txttrimspurchaseno.Text));
            }
            gvjoblistapproval.Enabled = true;
            this.Enabled = true;
            MessageBox.Show("UPDATE DATA SUCCESSFULLY");

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var getpono = (from x in context.generatepos
            //               where x.bookno == Convert.ToString(ddlbookno.Text)
            //               select new
            //               {
            //                   x.pono,
            //               }).ToList();
            //if (getpono.Count() > 0)
            //{
            //    for (int k = 0; k < getpono.Count(); k++)
            //    {
            //        if (k == 0)
            //        {
            //            strpono = getpono[k].pono.ToString();
            //        }
            //        else
            //        {
            //            if (strpono != getpono[k].pono.ToString())
            //            {
            //                strpono = strpono + "," + getpono[k].pono.ToString();
            //            }
            //        }
            //    }
            //}
            //TXTPONO.Text = strpono.ToString();

            //_orderqty += Convert.ToInt32(rw.Cells["orderqty"].Value.ToString());
            //txtcolor.Text = rw.Cells["color"].Value.ToString();
            //lblbookqty.Text = Convert.ToString(_orderqty.ToString());
            //_styleoreritemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
            //txtetfno.Text = rw.Cells["etfno"].Value.ToString();

            txttotalrunningyard.Text = Convert.ToString(Convert.ToDecimal(txtconsuption.Text) * Convert.ToDecimal(lblbookqty.Text.Trim()));

            decimal _noofrunningyardperyard = decimal.Zero;
            decimal _needtobiascut = decimal.Zero;
            _noofrunningyardperyard = Convert.ToDecimal((Convert.ToDecimal(txtwidthinmm.Text)) - (200));
            _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2) / Convert.ToDecimal(txtsize.Text);

            _needtobiascut = Convert.ToDecimal(txttotalrunningyard.Text) / (_noofrunningyardperyard);
            _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
            _needtobiascut = decimal.Round(_needtobiascut, 2);

            _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
            txtrunningyardperyard.Text = _noofrunningyardperyard.ToString();
            txtbiascut.Text = _needtobiascut.ToString();

            App_Code.createbomdetail j = new createbomdetail()
            {

                styleorderid = Convert.ToInt32(0),
                color = txtcolor.Text.Trim().ToUpper(),
                date = DateTime.Now.ToString("dd/MMM/yyyy"),
                cuttype = txtcutttype.Text.Trim().ToUpper(),
                itemname = ddlsubcategoryname.Text.Trim().ToUpper(),
                minwastage = Convert.ToString(200),
                needbiascut = Convert.ToDecimal(txtbiascut.Text),
                noofrunningyardperyard = Convert.ToDecimal(txtrunningyardperyard.Text),
                orderqty = Convert.ToInt32(lblbookqty.Text.Trim()),
                regid = Common.UserID,
                size = txtsize.Text.Trim(),
                runningyard = Convert.ToDecimal(txtconsuption.Text),
                consuption = Convert.ToDecimal(txtconsuption.Text).ToString(),
                count = txtsize.Text.Trim(),
                ttlrunningyard = Convert.ToDecimal(txttotalrunningyard.Text.Trim()),
                unitinqty = "YARD",
                trimsunitprice = Convert.ToDecimal(txtunitprice.Text),
                totaltrimsamt = Convert.ToDecimal(txtunitprice.Text) * Convert.ToDecimal(txtbiascut.Text),
                fabricwidhinmm = txtwidthinmm.Text.Trim(),
                etfno = txtetfno.Text.Trim().ToString(),
                jobid = "0",
                excess = "0",
                pono = TXTPONO.Text,

                lastupdatedate = null,
                status = "PENDING",
                isjoborder = "YES",
                styleorderitemid = Convert.ToInt32(0),
                totalqty = decimal.Zero,
                trimssubcategoryid = Convert.ToInt32(ddlsubcategoryname.SelectedValue.ToString()),
                itemreferencename = txtcutttype.Text.Trim().ToUpper(),
                fabdono = 0,
                totalrequiredqty = Convert.ToDecimal(txtbiascut.Text),
                isallcolor = "NO",
                ISDYING = "NO",
                issizewise = "NO",
                iscommonitem = "YES",

            };

            context.createbomdetails.InsertOnSubmit(j);
            context.SubmitChanges();
            //MessageBox.Show("JOB ID - " + j.jobitemid + "NUMBER GENERATED");
            bind_bomlist();
            txtcolor_joborder1.Text = "";
            txtcutttype.Text = "";
            ddlsubcategoryname.Text = "";
            txtbiascut.Text = "";
            txtrunningyardperyard.Text = "";
            lblbookqty.Text = "0";
            txtconsuption.Text = "0";
            txtwidthinmm.Text = "";
            txtbiascut.Text = "";
        }
        private void bind_bomlist()
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            gvjobcuttinglist.DataSource = dt;
            dt = bal.IU_bomlist_bomlist("_bmlist1", Convert.ToInt32(0));
            if (dt.Rows.Count > 0)
            {
                gvjobcuttinglist.DataSource = dt;
                Common.gridcolor2(gvjobcuttinglist);
                //gvbom.AutoSize = true;
                //gvbom.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvjobcuttinglist.Columns["BOMITEMID"].Visible = false;
                gvjobcuttinglist.Columns[0].Width = 50;
                gvjobcuttinglist.Columns["DATE"].Width = 80;
                gvjobcuttinglist.Columns["CATEGORYNAME"].Width = 80;
                gvjobcuttinglist.Columns["ITEM NAME"].Width = 130;
                gvjobcuttinglist.Columns["ITEM DESCRIPTION"].Width = 350;
                gvjobcuttinglist.Columns["GMT COL"].Width = 85;
                gvjobcuttinglist.Columns["ORD  QTY"].Width = 50;
                gvjobcuttinglist.Columns["CONS."].Width = 50;
                gvjobcuttinglist.Columns["EXE  (%)"].Width = 50;
                gvjobcuttinglist.Columns["UOM"].Width = 50;
                gvjobcuttinglist.Columns["REQ  QTY"].Width = 50;
                gvjobcuttinglist.Columns["status"].Width = 90;

            }
        }
        private void txttotalrunningyard_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void gvjoblistapproval_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            if (e.ColumnIndex == gvjoblistapproval.Columns["btnedit"].Index && e.RowIndex >= 0)
            {
                Int32 _bomitemid = 0;
                _bomitemid = Convert.ToInt32(gvjoblistapproval["bomitemid", e.RowIndex].Value.ToString());


                var getall = (from x in context.createbomdetails
                              where x.bomitemid == _bomitemid
                              select x).ToList();
                if (getall.Count() > 0)
                {
                    pnljoborder.Visible = true;
                    txtetfno_joborder1.Text = getall[0].etfno.Trim();
                    txtcolor_joborder1.Text = getall[0].color.Trim();
                    TXTPONO11.Text = getall[0].pono.Trim();
                    txtneedbiascut1.Text = getall[0].needbiascut.ToString();
                    txtwithinmm1.Text = getall[0].fabricwidhinmm.Trim();
                    txtwithinch1.Text = Convert.ToString(Convert.ToDecimal(txtwithinmm1.Text) / Convert.ToDecimal(25.4)).ToString();
                    txtrunningyardconsuption1.Text = getall[0].runningyard.ToString();
                    txttotalrunningyds1.Text = getall[0].ttlrunningyard.ToString();
                    txtsizeMM1.Text = getall[0].size.Trim();
                    txtsizeinch11.Text = Convert.ToString(Convert.ToDecimal(txtsizeMM1.Text) / Convert.ToDecimal(25.4));
                    txtnoofrunningyard1.Text = getall[0].noofrunningyardperyard.ToString();
                    txtunitprice_joborder1.Text = getall[0].trimsunitprice.ToString();
                    lblorderqty.Text = getall[0].orderqty.ToString();
                    lblbomitemid.Text = _bomitemid.ToString();
                    

                }

                //EMT_DEPT.EMTISSUEDQTYLIST LIST = new EMTISSUEDQTYLIST();
                //LIST._EMTID = _EMTID;
                //LIST._stylename = gvemtstocklist["stylename", e.RowIndex].Value.ToString().Trim();
                //LIST.Show();
                //this.Close();

            }
        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            pnljoborder.Visible = false;
        }

        private void txtwithinch_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtrunningyardconsuption_TextChanged(object sender, EventArgs e)
        {
            txttotalrunningyds1.Text = Convert.ToString(Convert.ToDecimal(txtrunningyardconsuption1.Text) * Convert.ToDecimal(lblorderqty.Text));
        }

        private void txtsizeinch1_TextChanged(object sender, EventArgs e)
        {
            txtsizeMM1.Text = Convert.ToString(Convert.ToDecimal(25.4) * Convert.ToDecimal(txtsizeinch11.Text));
        }

        private void txtsizeMM_TextChanged(object sender, EventArgs e)
        {
            if (txtsizeinch11.Text != "")
            {
                decimal _noofrunningyardperyard = decimal.Zero;
                decimal _needtobiascut = decimal.Zero;
                _noofrunningyardperyard = Convert.ToDecimal((Convert.ToDecimal(txtwithinmm1.Text)) - (200));
                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2) / Convert.ToDecimal(txtsizeMM1.Text);

                _needtobiascut = Convert.ToDecimal(txttotalrunningyds1.Text) / (_noofrunningyardperyard);
                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                _needtobiascut = decimal.Round(_needtobiascut, 2);

                _noofrunningyardperyard = decimal.Round(_noofrunningyardperyard, 2);
                txtnoofrunningyard1.Text = _noofrunningyardperyard.ToString();
                txtneedbiascut1.Text = _needtobiascut.ToString();
            }
        }

        private void txtnoofrunningyard_TextChanged(object sender, EventArgs e)
        {

        }

        private void TXTPONO1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            decimal _ttlrunningyard = decimal.Zero;
            _ttlrunningyard = Convert.ToDecimal(txtneedbiascut1.Text.Trim()) * Convert.ToDecimal(txtunitprice_joborder1.Text.Trim());

            bal.updatejobworkdetailsbybomitemid("updatejobworkdetailsbybomitemid", "", Convert.ToDecimal(txtneedbiascut1.Text.Trim()), Convert.ToDecimal(txtnoofrunningyard1.Text.Trim()), Convert.ToString(txtsizeMM1.Text.Trim()), Convert.ToDecimal(txtrunningyardconsuption1.Text.Trim()), Convert.ToDecimal(txttotalrunningyds1.Text.Trim()), txtwithinmm1.Text.Trim(), txtetfno_joborder1.Text.Trim(), txtcolor_joborder1.Text.Trim(), Convert.ToInt32(lblbomitemid.Text), Convert.ToDecimal(txtunitprice_joborder1.Text));
            pnljoborder.Visible = false;

            txtetfno_joborder1.Text = "";
            txtcolor_joborder1.Text = "";
            TXTPONO11.Text = "";
            txtneedbiascut1.Text = "0";
            txtwithinmm1.Text = "0";
            txtwithinch1.Text = "0";
            txtrunningyardconsuption1.Text = "0";
            txttotalrunningyds1.Text = "0";
            txtsizeMM1.Text = "0";
            txtsizeinch11.Text = "0";
            txtnoofrunningyard1.Text = "0";
            txtunitprice_joborder1.Text = "0";
            lblorderqty.Text = "0";
            lblbomitemid.Text = "0";

        }

        private void txttotalrunningyds1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtwithinch1_TextChanged(object sender, EventArgs e)
        {
              txtwithinmm1.Text = Convert.ToString(Convert.ToDecimal(25.4) * Convert.ToDecimal(txtwithinch1.Text));
        }
    }
}

