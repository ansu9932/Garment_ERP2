using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;
using System.Net.Mail;

namespace garment_erp2.SAMPLE_INCHART_DEPT
{
    public partial class sampleprocess : Form
    {

        erpdbDataContext context = new erpdbDataContext();

        public sampleprocess()
        {
            InitializeComponent();
        }

        private void sampleprocess_Load(object sender, EventArgs e)
        {
            binddata();
            Bind_SampleType();
            context = new erpdbDataContext();

            ddlcuttingmakername.Items.Add("HAMID Master");
            ddlcuttingmakername.Items.Add("PREM Master");
            ddlcuttingmakername.Items.Add("Krishna master");


            var query2 = (from x in context.samplemakerdepartments
                          join x2 in context.developmentusernamedetails
                          on x.samplemakerdeptid equals x2.samplemakerdeptid
                          where x.samplemakerdept == "SAMPLE MAKER"
                          select new
                          {
                              x2.username
                          }).Distinct().ToList();

            ddlsamplemakername.DataSource = query2;
            ddlsamplemakername.DisplayMember = "username";
            ddlsamplemakername.ValueMember = "username";



            var query4 = (from x in context.samplemakerdepartments
                          join x2 in context.developmentusernamedetails
                          on x.samplemakerdeptid equals x2.samplemakerdeptid
                          where x.samplemakerdept == "FINISHING"
                          select new
                          {
                              x2.username
                          }).ToList();


            ddlfinishingmaername.DataSource = query4;
            ddlfinishingmaername.DisplayMember = "username";
            ddlfinishingmaername.ValueMember = "username";

        }
        public void Bind_SampleType()
        {

            
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.Getsubcategorynamebyid22("BindOnlynotpendingbysampletype");
            if(dt.Rows.Count > 0)
            {
                ddlsampletype.DataSource = dt;
                ddlsampletype.DisplayMember = "SAMPLETYPE";
                ddlsampletype.ValueMember = "SAMPLETYPE";
            }
        }
        public void binddata()
        {
            if (chkSmpletype.Checked == true)
            {
                binddatagetsampledetailsnotpendingbysampletype();
            }
            else
            {
                gvpaternmaker.DataSource = null;
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                Int32 _ID = 0;
                dt = bal.Getsubcategorynamebyid22("getsampledetailsnotpending");
                gvpaternmaker.DataSource = dt;

                Common.gridcolor1(gvpaternmaker);
            }
        }

        public void binddatagetsampledetailsnotpendingbysampletype()
        {

            gvpaternmaker.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getsampledetailsnotpendingbysampletype("getsampledetailsnotpendingbysampletype",ddlsampletype.Text.Trim());
            gvpaternmaker.DataSource = dt;

            Common.gridcolor1(gvpaternmaker);
        }

        private void gvviewsmplelist_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvpaternmaker.Rows[e.RowIndex];


            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "HANDOVER")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Yellow;

                gvpaternmaker.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Yellow;
            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING")
            {
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;

            }

            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING/A")
            {
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING/B")
            {

                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "SAMPLE MAKER")
            {

                //gvplannedsample[1, 2].Style.BackColor = Color.Navy;
                //gvplannedsample[2, 2].Style.BackColor = Color.NavajoWhite;
                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString() == "LINE")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvpaternmaker.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "FINISHING")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

                gvpaternmaker.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Green;


            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "WASHING")
            {


                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

                gvpaternmaker.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "AUDIT")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Yellow;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            {

                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Red;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PATTERN")
            {

                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;

            }
            gvpaternmaker.Rows[e.RowIndex].Cells[10].Style.ForeColor = Color.Blue;
            gvpaternmaker.Rows[e.RowIndex].Cells[10].Style.BackColor = Color.BurlyWood;

            gvpaternmaker.Rows[e.RowIndex].Cells[9].Style.ForeColor = Color.Brown;
            gvpaternmaker.Rows[e.RowIndex].Cells[9].Style.BackColor = Color.CornflowerBlue;

        }

        private void gvpaternmaker_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void txtsampleid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getsampledetails(Convert.ToInt32(txtsampleid.Text));
            }
        }

        private void getsampledetails(int p)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();

            var GETSMPLID = (from x in context.sampleplanrequests
                             where x.sampleid == p
                             select x).ToList();
            if (GETSMPLID.Count() > 0)
            {
                gvpaternmaker.DataSource = GETSMPLID;

            }

        }

        private void gvpaternmaker_KeyDown(object sender, KeyEventArgs e)
        {
            //gpaudit.Visible = false;
            //gpcuttingsection.Visible = false;
            //gpfinishing.Visible = false;
            //gpsamplemaker.Visible = false;
            //gpwashing.Visible = false;
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.F1:
                            gpcuttingsection.Visible = true;
                            gpcuttingsection.BackColor = System.Drawing.Color.BurlyWood;
                            break;

                        case System.Windows.Forms.Keys.F2:
                            gpsamplemaker.Visible = true;
                            gpsamplemaker.BackColor = System.Drawing.Color.BurlyWood; break;

                        case System.Windows.Forms.Keys.F3:
                            gpfinishing.Visible = true;
                            gpfinishing.BackColor = System.Drawing.Color.BurlyWood;
                            break;

                        case System.Windows.Forms.Keys.F4:
                            gpaudit.Visible = true;
                            gpaudit.BackColor = System.Drawing.Color.BurlyWood;
                            break;

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btncuttingA_Click(object sender, EventArgs e)
        {
            string _STATUS = string.Empty;
            Int32 _SAMPLEID = 0;
            _STATUS = "CUTTING/A";

            UPDATESAMPLEID_CUTTINGA(_STATUS, _SAMPLEID, ddlcuttingmakername.Text.Trim().ToUpper());
            MessageBox.Show("SELECTED ROW'S UPDATED SUCCESSFULLY");
            binddata();
            gpaudit.Visible = false;
            gpcuttingsection.Visible = false;
            gpfinishing.Visible = false;
            gpsamplemaker.Visible = false;
            gpwashing.Visible = false;
        }

        private void UPDATESAMPLEID_WASHING(string _STATUS, int _SAMPLEID, string _WASHING)
        {

            for (int i = 0; i < gvpaternmaker.SelectedRows.Count; i++)
            {
                Int32 _smid = Convert.ToInt32(gvpaternmaker.SelectedRows[i].Cells["sampleid"].Value);

                var UPdate = (from x in context.sampleplanrequests
                              where x.sampleid == _smid
                              select x).ToList();
                if (UPdate.Count() > 0)
                {
                    foreach (App_Code.sampleplanrequest sm in UPdate)
                    {
                        sm.status = "WASHING";
                        sm.washingintodate = DateTime.Now;
                        sm.finishingmakersendtodate = DateTime.Now;
                        context.SubmitChanges();
                    }
                }
            }
        }
        public void InsertWASHINGMakerSample(int SID)
        {
            erpdbDataContext context = new erpdbDataContext();


            washingdetail p = new washingdetail()
            {

                intodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"), //DateTime.Now.ToString("MM/dd/yyyy"),
                sampleid = SID,

            };
            context.washingdetails.InsertOnSubmit(p);
            context.SubmitChanges();
            if (p.wid != 0)
            {
                var query1 = (from x in context.finishingdetails
                              where x.sampleid == SID
                              select x).ToList();
                foreach (finishingdetail s in query1)
                {
                    s.sendtodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"); //DateTime.Now.ToString("MM/dd/yyyy");
                }
                context.SubmitChanges();
            }

        }
        public void InsertAuditingMakerSample(int SID)
        {
            erpdbDataContext context = new erpdbDataContext();

            var chkquery = (from x in context.sampleplanrequests
                            where x.sampleid == SID
                            select x).ToList();
            if (chkquery[0].status.ToUpper() != "WASHING")
            {
                auditingmakerdetail p = new auditingmakerdetail()
                {
                    intodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"), //DateTime.Now.ToString("MM/dd/yyyy"),
                    auditername = "JOBI",
                    sampleid = SID,


                };
                context.auditingmakerdetails.InsertOnSubmit(p);
                context.SubmitChanges();

                if (p.aid != 0)
                {
                    var query1 = (from x in context.finishingdetails
                                  where x.sampleid == SID
                                  select x).ToList();
                    foreach (finishingdetail s in query1)
                    {
                        s.sendtodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"); //DateTime.Now.ToString("MM/dd/yyyy");
                    }
                    context.SubmitChanges();
                }
            }
            else
            {
                auditingmakerdetail p = new auditingmakerdetail()
                {
                    intodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"), //DateTime.Now.ToString("MM/dd/yyyy"),
                    auditername = "JOBI",
                    sampleid = SID,

                };
                context.auditingmakerdetails.InsertOnSubmit(p);
                context.SubmitChanges();

                if (p.aid != 0)
                {
                    var query1 = (from x in context.washingdetails
                                  where x.sampleid == SID
                                  select x).ToList();
                    foreach (washingdetail s in query1)
                    {
                        s.sendtodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"); //DateTime.Now.ToString("MM/dd/yyyy");
                    }
                    context.SubmitChanges();
                }
            }
        }
        public void InsertHandoverMakerSample(int SID)
        {
            erpdbDataContext context = new erpdbDataContext();

            handoverdetail p = new handoverdetail()
            {
                intodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"), //DateTime.Now.ToString("MM/dd/yyyy"),
                sampleid = SID,
                samplemakerdeptid = 0

            };
            context.handoverdetails.InsertOnSubmit(p);
            context.SubmitChanges();
            if (p.hid != 0)
            {
                var query1 = (from x in context.auditingmakerdetails
                              where x.sampleid == SID
                              select x).ToList();
                foreach (auditingmakerdetail s in query1)
                {
                    s.sendtodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"); //DateTime.Now.ToString("MM/dd/yyyy");
                }
                context.SubmitChanges();
            }
        }
        public void InsertCuttingMakerSample(int SID)
        {
            //erpdbDataContext context = new erpdbDataContext();
            //cuttingmakerdetail p = new cuttingmakerdetail()
            //{
            //    intodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"),//DateTime.Now.ToString("MM/dd/yyyy"),

            //    cuttingmakername =  ddlcuttingmaker.SelectedItem.Text.Trim().ToUpper(),
            //    sampleid = SID,
            //    samplemakerdeptid = Convert.ToInt32(ddlcuttingmaker.SelectedIndex),

            //};
            //context.cuttingmakerdetails.InsertOnSubmit(p);
            //context.SubmitChanges();
            //if (p.cid != 0)
            //{
            //    var query1 = (from x in context.patternmakerdetails
            //                  where x.sampleid == SID
            //                  select x).ToList();
            //    foreach (patternmakerdetail s in query1)
            //    {
            //        s.sendtodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm");
            //    }
            //    context.SubmitChanges();
            //}
        }


        public void InsertSampleMakerSample(int SID)
        {

            erpdbDataContext context = new erpdbDataContext();
            samplemakerdetail p = new samplemakerdetail()
            {
                intodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"),//DateTime.Now.ToString("MM/dd/yyyy"),
                samplemakername = ddlsamplemakername.Text.Trim().ToUpper(),
                sampleid = SID,
                isline = false,
                type = "SAMPLE MAKER",

            };
            context.samplemakerdetails.InsertOnSubmit(p);
            context.SubmitChanges();
            if (p.sid != 0)
            {
                var query1 = (from x in context.cuttingmakerdetails
                              where x.sampleid == SID
                              select x).ToList();
                foreach (cuttingmakerdetail s in query1)
                {
                    s.sendtodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"); //DateTime.Now.ToString("MM/dd/yyyy");
                }
                context.SubmitChanges();
            }

        }

        public void InsertFinishingMakerSample(int SID)
        {
            //erpdbDataContext context = new erpdbDataContext();
            //finishingdetail p = new finishingdetail()
            //{
            //    intodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"), //DateTime.Now.ToString("MM/dd/yyyy"),
            //    finishingmakername = ddlfinishing.SelectedItem.Text.Trim().ToUpper(),
            //    sampleid = SID,
            //    samplemakerdeptid = Convert.ToInt32(ddlfinishing.SelectedIndex)

            //};
            //context.finishingdetails.InsertOnSubmit(p);
            //context.SubmitChanges();
            //if (p.fid != 0)
            //{
            //    var query1 = (from x in context.samplemakerdetails
            //                  where x.sampleid == SID
            //                  select x).ToList();
            //    foreach (samplemakerdetail s in query1)
            //    {
            //        s.sendtodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"); //DateTime.Now.ToString("MM/dd/yyyy");
            //    }
            //    context.SubmitChanges();
            //}


        }
        private void UPDATESAMPLEID_FINISING(string _STATUS, int _SAMPLEID, string _FINISHING)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            for (int i = 0; i < gvpaternmaker.SelectedRows.Count; i++)
            {
                Int32 _smid = Convert.ToInt32(gvpaternmaker.SelectedRows[i].Cells["sampleid"].Value);

                var getupdate = (from x in context.sampleplanrequests
                                 where x.sampleid == _smid && x.factoryname == "EURO"
                                 select x).ToList();
                if (getupdate.Count() > 0)
                {

                    foreach (App_Code.sampleplanrequest sm in getupdate)
                    {
                        sm.status = "FINISHING";
                        sm.finishingmakerintodate = DateTime.Now;
                        sm.finishingmakername = _FINISHING.ToUpper();
                        sm.samplemakersendtodate = DateTime.Now;
                        context.SubmitChanges();
                    }
                }
            }
        }
        private void UPDATESAMPLEID_AUDIT(string _STATUS, int _SAMPLEID, string _SMPLEMAKERNAME)
        {

            for (int i = 0; i < gvpaternmaker.SelectedRows.Count; i++)
            {
                Int32 _smid = Convert.ToInt32(gvpaternmaker.SelectedRows[i].Cells["sampleid"].Value);

                var getupdate = (from x in context.sampleplanrequests
                                 where x.sampleid == _smid && x.factoryname == "EURO"
                                 select x).ToList();
                if (getupdate.Count() > 0)
                {
                    foreach (App_Code.sampleplanrequest sm in getupdate)
                    {
                        sm.status = "AUDIT";
                        sm.samplemakersendtodate = DateTime.Now;
                        sm.auditmakername = "JOBI";
                        sm.auditmakerintodate = Convert.ToDateTime(DateTime.Now.ToString("dd/MMM/yyyy"));
                        context.SubmitChanges();
                    }
                }
                InsertAuditingMakerSample(_smid);
            }
        }
        private void UPDATESAMPLEID_SAMPLEMAKERNAME(string _STATUS, int _SAMPLEID, string _SMPLEMAKERNAME)
        {

            for (int i = 0; i < gvpaternmaker.SelectedRows.Count; i++)
            {
                Int32 _smid = Convert.ToInt32(gvpaternmaker.SelectedRows[i].Cells["sampleid"].Value);

                var getupdate = (from x in context.sampleplanrequests
                                 where x.sampleid == _smid
                                 select x).ToList();
                if (getupdate.Count() > 0)
                {
                    foreach (sampleplanrequest sm in getupdate)
                    {
                        sm.status = "SAMPLE MAKER";
                        sm.samplemakerintodate = DateTime.Now;
                        sm.samplemakername = ddlsamplemakername.Text.Trim().ToUpper();
                        sm.cuttingBsendtodate = DateTime.Now;
                        context.SubmitChanges();
                    }
                }
                InsertSampleMakerSample(_smid);
            }
        }
        private void UPDATESAMPLEID_CUTTINGB(string _STATUS, int _SAMPLEID)
        {

            for (int i = 0; i < gvpaternmaker.SelectedRows.Count; i++)
            {
                Int32 _smid = Convert.ToInt32(gvpaternmaker.SelectedRows[i].Cells["sampleid"].Value);

                var getupdate = (from x in context.sampleplanrequests
                                 where x.sampleid == _smid
                                 select x).ToList();
                if (getupdate.Count() > 0)
                {
                    foreach (App_Code.sampleplanrequest sm in getupdate)
                    {
                        sm.status = "CUTTING/B";
                        sm.cuttingBintodate = DateTime.Now;

                        context.SubmitChanges();
                    }
                }
                InsertCuttingMakerSample(_smid);
            }

        }
        private void UPDATESAMPLEID_CUTTINGA(string _STATUS, int _SAMPLEID, string _name)
        {

            for (int i = 0; i < gvpaternmaker.SelectedRows.Count; i++)
            {
                Int32 _smid = Convert.ToInt32(gvpaternmaker.SelectedRows[i].Cells["sampleid"].Value);

                var getupdate = (from x in context.sampleplanrequests
                                 where x.sampleid == _smid
                                 select x).ToList();
                if (getupdate.Count() > 0)
                {
                    foreach (App_Code.sampleplanrequest sm in getupdate)
                    {
                        sm.status = "CUTTING/A";
                        sm.cuttingAintodate = DateTime.Now;
                        sm.cuttingmakername = _name.Trim().ToUpper();
                        context.SubmitChanges();
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string _STATUS = string.Empty;
            Int32 _SAMPLEID = 0;
            _STATUS = "CUTTING/A";

            UPDATESAMPLEID_CUTTINGA(_STATUS, _SAMPLEID, ddlcuttingmakername.Text.Trim().ToUpper());
            MessageBox.Show("SELECTED ROW'S UPDATED SUCCESSFULLY");
            binddata();
            gpaudit.Visible = false;
            gpcuttingsection.Visible = false;
            gpfinishing.Visible = false;
            gpsamplemaker.Visible = false;
            gpwashing.Visible = false;
        }

        private void btncuttingb_Click(object sender, EventArgs e)
        {
            string _STATUS = string.Empty;
            Int32 _SAMPLEID = 0;
            _STATUS = "CUTTING/B";

            UPDATESAMPLEID_CUTTINGB(_STATUS, _SAMPLEID);
            MessageBox.Show("SELECTED ROW'S UPDATED SUCCESSFULLY");
            binddata();
            gpaudit.Visible = false;
            gpcuttingsection.Visible = false;
            gpfinishing.Visible = false;
            gpsamplemaker.Visible = false;
            gpwashing.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string _STATUS = string.Empty;
            Int32 _SAMPLEID = 0;
            _STATUS = "SAMPLE MAKER";

            UPDATESAMPLEID_SAMPLEMAKERNAME(_STATUS, _SAMPLEID, ddlsamplemakername.Text.Trim().ToUpper());

            MessageBox.Show("SELECTED ROW'S UPDATED SUCCESSFULLY");
            binddata();
            gpaudit.Visible = false;
            gpcuttingsection.Visible = false;
            gpfinishing.Visible = false;
            gpsamplemaker.Visible = false;
            gpwashing.Visible = false;
        }

        private void btnaudit_Click(object sender, EventArgs e)
        {
            string _STATUS = string.Empty;
            Int32 _SAMPLEID = 0;
            _STATUS = "AUDIT";

            UPDATESAMPLEID_AUDIT(_STATUS, _SAMPLEID, "JOBI");
            MessageBox.Show("SELECTED ROW'S UPDATED SUCCESSFULLY");
            binddata();
            gpaudit.Visible = false;
            gpcuttingsection.Visible = false;
            gpfinishing.Visible = false;
            gpsamplemaker.Visible = false;
            gpwashing.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string _STATUS = string.Empty;
            Int32 _SAMPLEID = 0;
            _STATUS = "WASHING";

            UPDATESAMPLEID_WASHING(_STATUS, _SAMPLEID, ddlcuttingmakername.Text.Trim().ToUpper());
            MessageBox.Show("SELECTED ROW'S UPDATED SUCCESSFULLY");
            binddata();
            gpaudit.Visible = false;
            gpcuttingsection.Visible = false;
            gpfinishing.Visible = false;
            gpsamplemaker.Visible = false;
            gpwashing.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string _STATUS = string.Empty;
            Int32 _SAMPLEID = 0;
            _STATUS = "FINISHING";

            UPDATESAMPLEID_FINISING(_STATUS, _SAMPLEID, ddlfinishingmaername.Text.Trim().ToUpper());
            MessageBox.Show("SELECTED ROW'S UPDATED SUCCESSFULLY");
            binddata();
            gpaudit.Visible = false;
            gpcuttingsection.Visible = false;
            gpfinishing.Visible = false;
            gpsamplemaker.Visible = false;
            gpwashing.Visible = false;
        }

        private void rbtcuttingA_CheckedChanged(object sender, EventArgs e)
        {
            gpaudit.Visible = false;
            gpcuttingsection.Visible = false;
            gpfinishing.Visible = false;
            gpsamplemaker.Visible = false;
            gpwashing.Visible = false;

            if (PATTERNDONE.Checked == true)
            {
                gpcuttingsection.Visible = true;
            }
            else if (rbtcuttingB.Checked == true)
            {
                gpcuttingsection.Visible = true;
            }
            else if (Allocated.Checked == true)
            {
                gpsamplemaker.Visible = true;
            }
            else if (rbtwashing.Checked == true)
            {
                gpwashing.Visible = true;
            }
            else if (rbtfinishing.Checked == true)
            {
                gpfinishing.Visible = true;
            }
            else if (rbtaudit.Checked == true)
            {
                gpaudit.Visible = true;
            }

        }

        private void chksmplcomment_CheckedChanged(object sender, EventArgs e)
        {
            pnlsendingmail.Visible = false;
            if (chksmplcomment.Checked == true)
            {
                pnlsendingmail.Visible = true;
            }
        }
        public string getcompanyname(string id)
        {
            DataTable dt = new DataTable();
            string _emailid = "";
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var all = (from x in context.registrations
                       where x.username == id.Trim()
                       select new
                       {
                           x.companyid
                       }).ToList();
            if (all.Count() > 0)
            {
                _emailid = all[0].companyid.Trim();
            }
            return _emailid;
        }
        private void btnsendingmailandcomment_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < gvpaternmaker.SelectedRows.Count; i++)
            {
                Int32 _smid = Convert.ToInt32(gvpaternmaker.SelectedRows[i].Cells["sampleid"].Value);
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.Getsubcategorynamebyid2("getdetailsbysampleid_mail", _smid);
                sendingmailtomerchandiser(_smid, dt);
            }
        }
        private void sendingmailtomerchandiser(int p, DataTable dt)
        {

            string _fromemailid = getcompanyname(dt.Rows[0]["USERNAME"].ToString());
            //string _fromemailid = getcompanyname(dt.Rows[0]["USERNAME"].ToString());
            StringBuilder stringBuilder = new StringBuilder();

            string tab = "\t";

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("<html>");
            sb.AppendLine(tab + "<body>");
            sb.AppendLine(tab + tab + "<table border=1>");

            // headers.
            sb.Append(tab + tab + tab + "<tr>");

            foreach (DataColumn dc in dt.Columns)
            {
                sb.AppendFormat("<td>{0}</td>", dc.ColumnName);
            }

            sb.AppendLine("</tr>");

            // data rows
            foreach (DataRow dr in dt.Rows)
            {
                sb.Append(tab + tab + tab + "<tr>");

                foreach (DataColumn dc in dt.Columns)
                {
                    string cellValue = dr[dc] != null ? dr[dc].ToString() : "";
                    sb.AppendFormat("<td>{0}</td>", cellValue);
                }

                sb.AppendLine("</tr>");
            }

            sb.AppendLine(tab + tab + "</table>");
            sb.AppendLine(tab + "</body>");
            sb.AppendLine("</html>");
            string _companyid = Common.companyid;
            try
            {
                //SmtpClient client = new SmtpClient("smtp.fashions4ever.ae");
                System.Net.Mail.SmtpClient client = new SmtpClient("mailv.emirates.net.ae");


                client.Port = 587;
                client.EnableSsl = false;
                client.Timeout = 100000;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = true;
                client.Credentials = new System.Net.NetworkCredential(
                  "erp@fashionsforever.ae", "sohel007");
                MailMessage msg = new MailMessage();
                //_fromemailid
                msg.To.Add(_fromemailid);
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = txtsubject.Text.Trim().ToUpper() + " Sample Id # " + dt.Rows[0]["SAMPLEID"].ToString();
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                msg.Body = txtsamplecomment.Text.Trim().ToUpper() + tab + tab + sb.ToString();

                //msg.Body = stringBuilder.ToString();
                //mail.Body = "<html><body><p><font color=blue>ERP - DEMO</font></p><br>"
                //+ "<tr><td>USER NAME </td><TD>" + Common.username1 + "</TD></tr></ul></b></font></body></html>";
                //+"<tr><td colospan=2>THIS MAIL SENT(AUTO) FROM ERP SYSTEM</td></tr></ul></b></font></body></html>";

                client.Send(msg);
                MessageBox.Show("Successfully Sent Message.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void rbtcuttingB_CheckedChanged(object sender, EventArgs e)
        {
            gpaudit.Visible = false;
            gpcuttingsection.Visible = false;
            gpfinishing.Visible = false;
            gpsamplemaker.Visible = false;
            gpwashing.Visible = false;

            if (PATTERNDONE.Checked == true)
            {
                gpcuttingsection.Visible = true;
            }
            else if (rbtcuttingB.Checked == true)
            {
                gpcuttingsection.Visible = true;
            }
            else if (Allocated.Checked == true)
            {
                gpsamplemaker.Visible = true;
            }
            else if (rbtwashing.Checked == true)
            {
                gpwashing.Visible = true;
            }
            else if (rbtfinishing.Checked == true)
            {
                gpfinishing.Visible = true;
            }
            else if (rbtaudit.Checked == true)
            {
                gpaudit.Visible = true;
            }

        }

        private void rbtsamplemaker_CheckedChanged(object sender, EventArgs e)
        {
            gpaudit.Visible = false;
            gpcuttingsection.Visible = false;
            gpfinishing.Visible = false;
            gpsamplemaker.Visible = false;
            gpwashing.Visible = false;

            if (PATTERNDONE.Checked == true)
            {
                gpcuttingsection.Visible = true;
            }
            else if (rbtcuttingB.Checked == true)
            {
                gpcuttingsection.Visible = true;
            }
            else if (Allocated.Checked == true)
            {
                gpsamplemaker.Visible = true;
            }
            else if (rbtwashing.Checked == true)
            {
                gpwashing.Visible = true;
            }
            else if (rbtfinishing.Checked == true)
            {
                gpfinishing.Visible = true;
            }
            else if (rbtaudit.Checked == true)
            {
                gpaudit.Visible = true;
            }

        }

        private void rbtfinishing_CheckedChanged(object sender, EventArgs e)
        {
            gpaudit.Visible = false;
            gpcuttingsection.Visible = false;
            gpfinishing.Visible = false;
            gpsamplemaker.Visible = false;
            gpwashing.Visible = false;

            if (PATTERNDONE.Checked == true)
            {
                gpcuttingsection.Visible = true;
            }
            else if (rbtcuttingB.Checked == true)
            {
                gpcuttingsection.Visible = true;
            }
            else if (Allocated.Checked == true)
            {
                gpsamplemaker.Visible = true;
            }
            else if (rbtwashing.Checked == true)
            {
                gpwashing.Visible = true;
            }
            else if (rbtfinishing.Checked == true)
            {
                gpfinishing.Visible = true;
            }
            else if (rbtaudit.Checked == true)
            {
                gpaudit.Visible = true;
            }

        }

        private void rbtwashing_CheckedChanged(object sender, EventArgs e)
        {
            gpaudit.Visible = false;
            gpcuttingsection.Visible = false;
            gpfinishing.Visible = false;
            gpsamplemaker.Visible = false;
            gpwashing.Visible = false;

            if (PATTERNDONE.Checked == true)
            {
                gpcuttingsection.Visible = true;
            }
            else if (rbtcuttingB.Checked == true)
            {
                gpcuttingsection.Visible = true;
            }
            else if (Allocated.Checked == true)
            {
                gpsamplemaker.Visible = true;
            }
            else if (rbtwashing.Checked == true)
            {
                gpwashing.Visible = true;
            }
            else if (rbtfinishing.Checked == true)
            {
                gpfinishing.Visible = true;
            }
            else if (rbtaudit.Checked == true)
            {
                gpaudit.Visible = true;
            }

        }

        private void rbtaudit_CheckedChanged(object sender, EventArgs e)
        {
            gpaudit.Visible = false;
            gpcuttingsection.Visible = false;
            gpfinishing.Visible = false;
            gpsamplemaker.Visible = false;
            gpwashing.Visible = false;

            if (PATTERNDONE.Checked == true)
            {
                gpcuttingsection.Visible = true;
            }
            else if (rbtcuttingB.Checked == true)
            {
                gpcuttingsection.Visible = true;
            }
            else if (Allocated.Checked == true)
            {
                gpsamplemaker.Visible = true;
            }
            else if (rbtwashing.Checked == true)
            {
                gpwashing.Visible = true;
            }
            else if (rbtfinishing.Checked == true)
            {
                gpfinishing.Visible = true;
            }
            else if (rbtaudit.Checked == true)
            {
                gpaudit.Visible = true;
            }

        }

        private void gvpaternmaker_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void TXTPONO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvpaternmaker.DataSource = null;
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                Int32 _ID = 0;
                dt = bal.Getsubcategorynamebyid22("getsampledetailsnotpending");


                DataView dv11 = new DataView();
                dv11 = dt.DefaultView;
                dv11.RowFilter = "pono= '" + TXTPONO.Text.Trim().ToUpper() + "'";
                dt = dv11.ToTable();
                gvpaternmaker.DataSource = dt;
                Common.gridcolor(gvpaternmaker);
            }

        }

        private void textBox5_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvpaternmaker.DataSource = null;
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                Int32 _ID = 0;
                dt = bal.Getsubcategorynamebyid22("getsampledetailsnotpending");


                DataView dv11 = new DataView();
                dv11 = dt.DefaultView;
                dv11.RowFilter = "ETFNO= '" + textBox5.Text.Trim().ToUpper() + "'";
                dt = dv11.ToTable();
                gvpaternmaker.DataSource = dt;
                Common.gridcolor(gvpaternmaker);
            }

        }

        private void textBox6_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            binddata();
        }

        private void textBox6_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvpaternmaker.DataSource = null;
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                Int32 _ID = 0;
                dt = bal.Getsubcategorynamebyid22("getsampledetailsnotpending");


                DataView dv11 = new DataView();
                dv11 = dt.DefaultView;
                dv11.RowFilter = "ETNO= '" + textBox6.Text.Trim().ToUpper() + "'";
                dt = dv11.ToTable();
                gvpaternmaker.DataSource = dt;
                Common.gridcolor(gvpaternmaker);
            }
        }

        private void gvpaternmaker_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvpaternmaker.Rows[e.RowIndex];


            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "HANDOVER")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Yellow;

                gvpaternmaker.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Yellow;
            }
            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING")
            {
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;

            }

            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING/A")
            {
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUTTING/B")
            {

                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "SAMPLE MAKER")
            {

                //gvplannedsample[1, 2].Style.BackColor = Color.Navy;
                //gvplannedsample[2, 2].Style.BackColor = Color.NavajoWhite;
                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString() == "LINE")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "FINISHING")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

                gvpaternmaker.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Green;


            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "WASHING")
            {


                tblrow.DefaultCellStyle.BackColor = Color.Pink;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Green;

                gvpaternmaker.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Green;
                gvpaternmaker.Rows[e.RowIndex].Cells[7].Style.BackColor = Color.Green;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "AUDIT")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;
                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvpaternmaker.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Yellow;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            {

                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Red;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PATTERN")
            {

                gvpaternmaker.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;

            }

        }

        private void chkSmpletype_CheckedChanged(object sender, EventArgs e)
        {
            ddlsampletype.Enabled = false;
            if (chkSmpletype.Checked == true)
            {
                ddlsampletype.Enabled = true;
                binddata();
                Bind_SampleType();
            }
            else
            {
                binddata(); Bind_SampleType();
                ddlsampletype.Enabled = false;
            }
        }

        private void ddlsampletype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chkSmpletype.Checked == true) { binddata(); }
        }

        private void ddlsampletype_SelectedValueChanged(object sender, EventArgs e)
        {
            if (chkSmpletype.Checked == true) { binddata(); }
        }
    }
}
