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
    public partial class addsampledetails : Form
    {
        BO_Add_PlanReq objplan = new BO_Add_PlanReq();
        BAL_samplereq balsmpreq = new BAL_samplereq();
        BAL_samplereq balreq = new BAL_samplereq();
        BO_Add_Stylesdetails objstyles = new BO_Add_Stylesdetails();
        BAL_Add_styles balstyles = new BAL_Add_styles();
        DataTable dt = new DataTable();
        string PLDATE = "";
        public addsampledetails()
        {
            InitializeComponent();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
        private void addsampledetails_Load(object sender, EventArgs e)
        {
            Control_tabindex();
            Control_SampleRequisionsheet();

            //bind_season();
            //Bind_Enquiry();
            Bind_Factory();
            bind_sampletype();
            bind_sampleiddatewise(ddlbrandname.Text.Trim());
            Bind_Buyername();
            bind_sampletype();
            bind_sampledispatchlist(); bind_season();
            
        }

        public void bind_season()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = null;
            dt = balacc.checklist_pomislist1111("getseasonlist");
            if (dt.Rows.Count > 0)
            {
                ddlseason.DataSource = dt;
                ddlseason.DisplayMember = "season";
                ddlseason.ValueMember = "season";

            }

        }
        private void bind_sampledispatchlist()
        {
            GVBUYERSAMPLECOMMENT.DataSource = null;
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.GetTrimsMasterItemname("getallsamplelistdispatchsample");
            if (dt.Rows.Count > 0)
            {
                GVBUYERSAMPLECOMMENT.DataSource = dt;
                Common.gridcolor1(GVBUYERSAMPLECOMMENT);
            }
        }
        private void Bind_Enquiry()
        {
            //erpdbDataContext context = new erpdbDataContext();
            //var query = (from x in context.sampleinquirydetails
            //             where x.enquirystatus == "CLOSED" && x.regid == Common.UserID
            //             select new
            //             {
            //                 x.inquiryno
            //             }).ToList();

            //ddlenquiryno.DataSource = query;
            //ddlenquiryno.DisplayMember = "inquiryno";
            //ddlenquiryno.ValueMember = "inquiryno";

        }

        private void Bind_Factory()
        {
            BAL_Factory balfcy = new BAL_Factory();
            DataTable dt = new DataTable();
            BO_Add_Factory objfcy = new BO_Add_Factory();

            dt = balfcy.selectall("selectall", objfcy);

            ddlfactoryname.DataSource = dt;
            ddlfactoryname.DisplayMember = "factoryname";
            ddlfactoryname.ValueMember = "fcyid";

        }

        private void bind_season1()
        {
            BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            BAL_plane balplan = new BAL_plane();
            DataTable dt = new DataTable();
            dt = balplan.Bind_Searson("getsearson");
            if (dt.Rows.Count > 0)
            {

                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[0][0].ToString());
                    ddlseason.AutoCompleteCustomSource = loc1;

                }


            }
            else { ddlseason.AutoCompleteCustomSource.Clear(); }

        }
        private void Bind_Buyername()
        {
            //BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            //BAL_plane balplan = new BAL_plane();
            //DataTable dt = new DataTable();


            //objplan.RegID = Common.UserID;

            //dt = balplan.Bind_Grid("selectallbrandname", objplan);
            //if (dt.Rows.Count > 0)
            //{

            //    ddlbrandname.DataSource = dt;
            //    ddlbrandname.DisplayMember = "brandname";
            //    ddlbrandname.ValueMember = "brandname";

            //}
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            //dt = bal.GetDataListOnly("GetBrandProfile");
            dt = bal.GetUserWiseBrandListbyregid("GetUserWiseBrandListbyregid", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandname";

            }

        }
        private void bind_sampletype()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.IU_bomlist1("BINDMASTERTYPE");
            txtsampletype.DataSource = dt;
            txtsampletype.DisplayMember = "sampletype";
            txtsampletype.ValueMember = "sampletype";


        }

        private void Control_SampleRequisionsheet()
        {

            txtsmplrequisampleid.TabIndex = 0;
            txtbuyername.TabIndex = 1;
            txtsampletype1.TabIndex = 2;
            txtbuyerstyleno1.TabIndex = 3;
            TXTETFNO_REQUISION.TabIndex = 4;
            txtsamplesize.TabIndex = 5;
            txtsizeandnoofpcs.TabIndex = 6;
            txtetno1.TabIndex = 7;
            txtfabriccolor.TabIndex = 8;
            txtthreadqltyandcolorno.TabIndex = 9;
            txtpocketingqltyandcolour.TabIndex = 10;
            txtbindingcolour.TabIndex = 11;
            txtmainlabel.TabIndex = 12;
            txtsizelabel.TabIndex = 13;
            txtcarelabel.TabIndex = 14;
            txtotherlabelifany.TabIndex = 15;
            txtzippersizeandcolor.TabIndex = 16;
            txtbuttongqltyandsizeandcolor.TabIndex = 17;
            txthookandbar.TabIndex = 18;
            txthangtagplancement.TabIndex = 19;
            txtpolybag.TabIndex = 20;
            txtinterliningqltyandcolour.TabIndex = 21;
            txtfusingwaistband.TabIndex = 22;
            txtfusingflyandfacing.TabIndex = 23;
            txtotherdetails.TabIndex = 24;
            button1.TabIndex = 25;
            button2.TabIndex = 26;

        }

        private void Control_tabindex()
        {
            txtbuyerrefno.TabIndex = 0;
            txtsampletype.TabIndex = 1;
            ddlfactoryname.TabIndex = 2;
            txtetfno.TabIndex = 3;
            txtetno.TabIndex = 4;
            txtcolor.TabIndex = 5;
            txtbuyerrequestdate.TabIndex = 6;
            txtbuyerrequiredate.TabIndex = 7;
            ddlseason.TabIndex = 8;
            txtdescription.TabIndex = 9;
            txtsize.TabIndex = 10;
            txtqty.TabIndex = 11;
            txtlength.TabIndex = 12;
            txtblock.TabIndex = 13;
            txtbuyerstyleno.TabIndex = 14;
            txtbuyerpono.TabIndex = 15;

            txttargetdate1.TabIndex = 16;
            //ddlenquiryno.TabIndex = 17;
            btnadd.TabIndex = 17;
            btnclear.TabIndex = 18;

        }

        public DataTable getmax(string mode)
        {
            DataTable dt = new DataTable();
            balreq = new BAL_samplereq();
            dt = balreq.getmax(mode);
            return dt;
        }
        private bool Validation_SampleID()
        {
            bool flag = false;

            try
            {

                if (txtbuyerrefno.Text.ToString().Trim() == "" || txtbuyerrefno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required BuyerEMRef!"); txtbuyerrefno.Focus();
                }
                else if (txtsampletype.Text.ToString().Trim() == "" || txtsampletype.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required SampleType!"); txtsampletype.Focus();
                }
                else if (ddlfactoryname.Text.ToString().Trim() == "" || ddlfactoryname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Factoryname!"); ddlfactoryname.Focus();
                }
                else if (txtetfno.Text.ToString().Trim() == "" || txtetfno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ETFNO!"); txtetfno.Focus();
                }
                else if (txtetno.Text.ToString().Trim() == "" || txtetno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ETNO!"); txtetno.Focus();
                }
                else if (txtcolor.Text.ToString().Trim() == "" || txtcolor.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required color!"); txtcolor.Focus();
                }
                else if (ddlseason.Text.ToString().Trim() == "" || ddlseason.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Season!"); ddlseason.Focus();
                }
                else if (txtdescription.Text.ToString().Trim() == "" || txtdescription.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Description!"); txtdescription.Focus();
                }
                else if (txtsize.Text.ToString().Trim() == "" || txtsize.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Size!"); txtsize.Focus();
                }
                else if (txtqty.Text.ToString().Trim() == "" || txtqty.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Qty!"); txtqty.Focus();
                }
                else if (txtlength.Text.ToString().Trim() == "" || txtlength.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Lenght!"); txtlength.Focus();
                }
                else if (txtblock.Text.ToString().Trim() == "" || txtblock.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Block/fit!"); txtblock.Focus();
                }
                else if (txtbuyerstyleno.Text.ToString().Trim() == "" || txtbuyerstyleno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required BuyerStyleno!"); txtbuyerstyleno.Focus();
                }
                else if (txtpono.Text.ToString().Trim() == "" || txtpono.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PONO!"); txtpono.Focus();
                }
                else
                {
                    flag = true;
                }

                if (chkremark.Checked == true)
                {
                    flag = false;
                    if (txtoldsamplereqno.Text.ToString().Trim() == "" || txtoldsamplereqno.Text.ToString().Trim() == null)
                    {
                        MessageBox.Show("Required Oldsampleno!"); txtoldsamplereqno.Focus();
                    }
                    else if (ddlremakermistak.Text.ToString().Trim() == "" || ddlremakermistak.Text.ToString().Trim() == null)
                    {
                        MessageBox.Show("Please Select Option!"); ddlremakermistak.Focus();
                    }
                    else if (txtreason_remak.Text.ToString().Trim() == "" || txtreason_remak.Text.ToString().Trim() == null)
                    {
                        MessageBox.Show("Blank Reason can not be entered.", "Blank Reason Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtreason_remak.Focus();
                    }
                    else
                    {
                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private bool Validation_SampleInchargeDept()
        {
            bool flag = false;

            try
            {

                if (txtupremark.Text.ToString().Trim() == "" || txtupremark.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required REMARK!"); txtupremark.Focus();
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

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (Validation_SampleID().Equals(true))
            {
                Common c = new Common();
                string smplist = string.Empty;
                string patternastatus = "";
                if (rbtnew.Checked == true)
                {
                    patternastatus = "NEW";
                }
                if (rbtexisting.Checked == true)
                {
                    patternastatus = "EXISTING";
                }
                if (rbtmodified.Checked == true)
                {
                    patternastatus = "MODIFIED";
                }
                string sampleidlist = "";
                if (chkremark.Checked == true)
                {
                    objplan.IsRemak = true;
                    objplan.Oldsmpleid = Convert.ToInt32(txtoldsamplereqno.Text.Trim());
                    objplan.RemakReason = txtreason_remak.Text.ToUpper();
                    objplan.Remakbywhom = ddlremakermistak.Text.ToUpper();


                }
                else
                {
                    objplan.IsRemak = false;
                    objplan.RemakReason = null;
                    objplan.Remakbywhom = null;
                    objplan.Oldsmpleid = 0;

                }
                //if (chkenquiryno.Checked == true)
                //{
                //    objplan.EXFCYDATE = dtpexfactorydate.Text.Trim();

                //    //App_Code.erpdbDataContext context = new erpdbDataContext();
                //    //var getall = (from x in context.generatepos
                //    //              where x.pono == objplan.PONUMBER
                //    //              select x).ToList();

                //    //if (getall.Count() > 0)
                //    //{
                //    //    foreach (generatepo gm in getall)
                //    //    {
                //    //        gm.po
                //    //    }
                //    //}

                //}
                //else
                //{

                //    objplan.PONUMBER = "";
                //    objplan.EXFCYDATE = "";
                //}

                for (int i = 0; i < Convert.ToInt32(txtqty.Text.Trim()); i++)
                {
                    objplan.QTy = 1;
                    try
                    {
                        objplan.PONUMBER = txtpono.Text.Trim();
                        objplan.EXFCYDATE = getdeleverybypono(txtpono.Text.Trim());
                        objplan.BrandName = (ddlbrandname.Text.ToString());
                        objplan.BuyerName = (ddlbrandname.Text.ToString()); //c.GetBuyerName(objplan.Buyerid);
                        objplan.BuyerReqDate = Convert.ToDateTime(txtbuyerrequestdate.Text.Trim().ToString()).ToShortDateString();
                        objplan.BuyerEMRef = txtbuyerrefno.Text.Trim().ToString();
                        objplan.Color = txtcolor.Text.Trim().ToString();
                        objplan.EtNo = Convert.ToInt32(txtetno.Text.Trim());
                        objplan.BuyerRequiredDate = Convert.ToDateTime(txtbuyerrequiredate.Text.Trim().ToString()).ToShortDateString();
                        //Convert.ToInt32(txtaddetno.Text.Trim().ToString());
                        objplan.ETFNO = txtetfno.Text.Trim().ToString();
                        objplan.RegID = Common.UserID;
                        objplan.BuyerPONO = txtbuyerpono.Text.Trim().ToUpper();
                        objplan.BuyerStyleNo = txtbuyerstyleno.Text.Trim().ToUpper();

                        objplan.DESCRIPTION = txtdescription.Text.Trim().ToString();
                        objplan.SampleType = txtsampletype.Text.Trim();
                        objplan.Searson = ddlseason.Text.Trim() + "-" + txtseasonyear.Text.Trim();
                        objplan.Size = txtsize.Text.Trim();
                        objplan.Status = "pending";
                        objplan.Patternstatus = patternastatus.ToString();
                        objplan.TotalQty = Convert.ToInt32(txtqty.Text);
                        objplan.IsSampleID = true;
                        objplan.Block = txtblock.Text.Trim().ToString();
                        objplan.Length = txtlength.Text.Trim().ToString();
                        decimal len = decimal.Zero;
                        len = Convert.ToDecimal(txtlength.Text);
                        objplan.PerSampleTotalQty = len / objplan.TotalQty;
                        objplan.PerSampleTotalQty1 = objplan.PerSampleTotalQty.ToString();
                        objplan.IsPlanned = true;
                        objplan.IsActive = true;
                        objplan.TargetDate1 = Convert.ToDateTime(txttargetdate1.Text).ToShortDateString();
                        objplan.PlanDate1 = DateTime.Now.ToString("MM/dd/yyyy");
                        objplan.FactoryName = ddlfactoryname.Text.Trim();
                        DataTable dt2 = new DataTable();

                        dt2 = balsmpreq.GetProductioncapacity("prodctioncapacity");
                        Int32 proudctioncapacity = 0;
                        proudctioncapacity = Convert.ToInt32(dt2.Rows[0][1].ToString()); //capacity -4
                        DateTime date = DateTime.Now;

                        //sAMPLEid = Convert.ToInt32(dt.Rows[0][0].ToString());

                        DataTable dt4 = new DataTable();
                        Int32 cnt = 0;
                        dt4 = balsmpreq.GetTargetDate("targetdateorderwise"); //-targetdate and plandate / total count
                        int j = 0;
                        if (dt4.Rows.Count > 0)
                        {

                            cnt = Convert.ToInt32(dt4.Rows[0]["count"].ToString());
                            PLDATE = Convert.ToDateTime(dt4.Rows[0]["plandate"].ToString()).ToString("MM/dd/yyyy");
                            //PLDATE = DateTime.Now.ToShortDateString();

                            //objplan.PlanDate1 = Convert.ToDateTime(objplan.TargetDate1).AddDays(-4).ToShortDateString();
                            if (proudctioncapacity != cnt)
                            {
                                for (j = 0; j < dt4.Rows.Count; j++)
                                {
                                    //objplan.PlanDate1 = Convert.ToDateTime(objplan.TargetDate1).AddDays(-4).ToShortDateString();

                                    //PLDATE = Convert.ToDateTime(dt4.Rows[j]["plandate"].ToString()).ToShortDateString();
                                    objplan.PlanDate1 = (PLDATE);

                                    break;
                                }
                            }
                            else
                            {
                                //max date

                                objplan.PlanDate1 = Convert.ToDateTime(PLDATE).AddDays(1).ToString("MM/dd/yyyy");
                            }
                        }

                        else
                        {

                            DataTable dt5 = new DataTable();
                            dt5 = getmax("getmax");

                            //objplan.PlanDate1 = DateTime.Now.ToShortDateString();
                            objplan.PlanDate1 = dt5.Rows[0][0].ToString();
                            objplan.PlanDate1 = Convert.ToDateTime(objplan.PlanDate1).AddDays(1).ToString("MM/dd/yyyy");

                        }

                        dt = new DataTable();
                        //if (chkenquiryno.Checked == true)
                        //{
                        //    objplan.ENQUIRYNO = Convert.ToInt32(ddlenquiryno.Text);
                        //}
                        //else
                        //{
                        //    objplan.ENQUIRYNO = 0;
                        //}

                        dt = balsmpreq.IU_SampleReqPlan("Insert", objplan);

                        //SendRequesttoshowroom(Convert.ToInt32(dt.Rows[0][0].ToString()), objplan.ETFNO, objplan.Searson, objplan.Color, objplan.PerSampleTotalQty1);

                        //updateplandate(objplan);
                        //pnldetails.Visible = true;
                        if (i > 0)
                        {
                            sampleidlist = sampleidlist + "," + Convert.ToInt32(dt.Rows[0][0].ToString());

                            //lblsamplelist.Text = Convert.ToString("(" + lblsamplelist.Text + "," + Convert.ToInt32(dt.Rows[0][0].ToString()) + ")");
                        }
                        else
                        {

                            sampleidlist = Convert.ToString(Convert.ToInt32(dt.Rows[0][0].ToString()));
                            //sampleidlist = sampleidlist;
                        }

                        //lblsamplelist.Text = smplist.ToString();
                        //lblplanDate.Text = objplan.PlanDate1;
                        //tabcaddstyle.ActiveTabIndex = 0;
                    }

                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
                MessageBox.Show("SAMPLE ID - " + sampleidlist + "", "SAMPLE ID", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInquiery();
                //bind_sampleid();
                bind_sampleiddatewise(ddlbrandname.Text.Trim());
            }

        }
        public string getdeleverybypono(string pono)
        {
            string gmtdate = "";
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.generatepos
                          where x.pono == pono
                          select new
                          {
                              x.garmentdeleverdate,
                          }).ToList();
            if (getall.Count() > 0)
            {
                gmtdate = getall[0].garmentdeleverdate;
            }
            return gmtdate;

        }
        private void ClearInquiery()
        {
            //ddlenquiryno.SelectedIndex = 0;
            txtblock.Text = "";
            txtbuyerrefno.Text = "";
            txtbuyerrequestdate.Text = "";
            txtbuyerrequiredate.Text = "";
            //txtbuyerrequireddate.Text = "";
            txtcolor.Text = "";
            txtdescription.Text = "";
            txtetfno.Text = "";
            txtlength.Text = "";
            txtoldsamplereqno.Text = "";
            txtqty.Text = "";
            txtsize.Text = "";
            txttargetdate1.Text = "";

        }

        private void txtqty_TextChanged(object sender, EventArgs e)
        {
            if (txtqty.Text != "")
            {
                txtlength.Text = Convert.ToString(Convert.ToInt32(txtqty.Text) * 1.5);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearInquiery();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Validation_SampleInchargeDept().Equals(true))
            {
                foreach (DataGridViewRow dr in gvupdatesmplechar.Rows)
                {
                    if (dr.Cells[0] != null)
                    {
                        // Column 2 is the name column


                        Int32 _sampleid = Convert.ToInt32(dr.Cells["sampleid"].Value.ToString());
                        string _plandate = string.Empty;
                        //Label lblplandate1 = ((Label)row.FindControl("lblplandate"));
                        _plandate = (dr.Cells["plandate"].Value.ToString());

                        Int32 _etno = 0;
                        //Label lbletno1 = ((Label)row.FindControl("lbletno"));
                        _etno = Convert.ToInt32((dr.Cells["etno"].Value.ToString()));

                        SENDINGSAMPLETOINCHARGE(_sampleid, _plandate, _etno);

                    }

                }
                MessageBox.Show("Data Submit Successfully!");
                bind_sampleiddatewise(ddlbrandname.SelectedValue.ToString());
                ClearDetails();
            }

        }
        public void SENDINGSAMPLETOINCHARGE(Int32 SAMPLEID, string plandate, Int32 etno)
        {

            objplan = new BO_Add_PlanReq();
            balsmpreq = new BAL_samplereq();
            dt = new DataTable();

            objplan.SampleID = SAMPLEID;
            objplan.Remark = txtupremark.Text.Trim().ToString();
            objplan.RegID = Common.UserID;
            objplan.TrimsUpdate = Convert.ToDateTime(txtuptrimupdate.Text.Trim().ToString());
            objplan.FabricUpdateDate = Convert.ToDateTime(txtupdatefabricdate.Text.Trim().ToString());
            objplan.StyleUpdate = Convert.ToDateTime(txtupstyleupdate.Text.Trim().ToString());
            objplan.Status = "PATTERN";
            objplan.Remark = txtupremark.Text.ToUpper().ToString();
            if (chkpatternmaler.Checked == true) { objplan.Status = "PATTERN"; }
            if (chkallclear.Checked == true) { objplan.Status = "PATTERN"; }

            try
            {
                erpdbDataContext context1 = new erpdbDataContext();



                if (chkpatternmaler.Checked == true)
                {
                    erpdbDataContext context = new erpdbDataContext();
                    var query1 = (from x in context.sampleplanrequests.Where(x => x.sampleid == Convert.ToInt32(SAMPLEID))
                                  select x).ToList();
                    foreach (sampleplanrequest s in query1)
                    {

                        s.isfabricclear = false;
                        s.isallclear = false;
                        s.ispatternclear = true;
                        s.istrimsclear = false;
                        s.stylesampleupdate = DateTime.Now.ToString("MM/dd/yyyy");
                    }
                    context.SubmitChanges();
                    InsertPatterMakerSample(SAMPLEID);
                }
                if (chkallclear.Checked == true)
                {
                    erpdbDataContext context = new erpdbDataContext();
                    var query1 = (from x in context.sampleplanrequests.Where(x => x.sampleid == Convert.ToInt32(SAMPLEID))
                                  select x).ToList();
                    foreach (sampleplanrequest s in query1)
                    {
                        s.isfabricclear = true;
                        s.isallclear = true;
                        s.ispatternclear = true;
                        s.istrimsclear = true;
                        s.stylesampleupdate = DateTime.Now.ToString("MM/dd/yyyy");
                    }
                    context.SubmitChanges();

                    InsertPatterMakerSample(SAMPLEID);
                }

                var query12 = (from x in context1.sampleplanrequests.Where(x => x.sampleid == Convert.ToInt32(SAMPLEID))
                               select x).ToList();

                if (query12[0].ispatternclear == true || query12[0].isallclear == true)
                {

                    balsmpreq.updateplan("updateplan", objplan);
                    //tabcaddstyle.ActiveTabIndex = 1;


                }
                else
                {
                    MessageBox.Show("You Can't Submit Sample ,Please Confirm PATTERN ");

                }

                //bind_sampleiddatewise(txtbuyerrequireddate.Text.Trim());
            }
            catch (Exception ex)
            { throw ex; }
        }
        private void ClearDetails()
        {
            //chkfabricclear.Checked = false;
            chkallclear.Checked = false;
            chkpatternmaler.Checked = false;
            //ddlupseason.Text = "";
            //ddlupsmpleid.SelectedIndex = 0;
            txtetfno.Text = "";
            txtlength.Text = "";
            txtoldsamplereqno.Text = "";
            txtupremark.Text = "";
            txtupstyleupdate.Text = "";
            txtuptrimupdate.Text = "";
            txtupdatefabricdate.Text = "";
            txttargetdate1.Text = "";
        }
        public void Control_Enable()
        {
            //txtupremark.Enabled = true;
            //txtupstyleupdate.Enabled = true;
            //txtuptrimupdate.Enabled = true;
            btnupclear.Enabled = true;
            btnupsubmit.Enabled = true;
        }
        public void InsertPatterMakerSample(int SID)
        {
            erpdbDataContext context = new erpdbDataContext();
            patternmakerdetail p = new patternmakerdetail()
            {
                intodate = DateTime.Now.ToString("MM/dd/yyyy HH:mm"), //DateTime.Now.ToString("MM/dd/yyyy"),
                patternmakername = "PREM",
                sampleid = SID,
                samplemakerdeptid = 0

            };
            context.patternmakerdetails.InsertOnSubmit(p);
            context.SubmitChanges();

        }
        public void bind_sampleiddatewise(string date)
        {
            //ddlupsmpleid.Items.Clear();
            //ddlupsmpleid.Items.Clear();
            balsmpreq = new BAL_samplereq();
            objplan = new BO_Add_PlanReq();
            dt = new DataTable();
            if (date != "")
            {
                objplan.Status = "pending";
                objplan.IsActive = true;
                //objplan.BuyerReqDate = (date.ToString());
                //objplan.BuyerName = txtbuyername.Text.Trim();
                objplan.BuyerName = (date);
                objplan.IsSampleID = Convert.ToBoolean(true);
                objplan.RegID = Common.UserID;
                dt = null;
                dt = balsmpreq.selectallsampleidtruebydate("selectallsampleidtruebydate", objplan);

                gvupdatesmplechar.DataSource = null;


                if (dt.Rows.Count > 0)
                {
                    gvupdatesmplechar.DataSource = dt;

                    gvupdatesmplechar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                    gvupdatesmplechar.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                    gvupdatesmplechar.AllowUserToOrderColumns = true;


                    gvupdatesmplechar.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                    gvupdatesmplechar.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                    gvupdatesmplechar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    gvupdatesmplechar.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvupdatesmplechar.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvupdatesmplechar.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                    gvupdatesmplechar.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                    this.gvupdatesmplechar.GridColor = Color.Black;
                    this.gvupdatesmplechar.BorderStyle = BorderStyle.FixedSingle;
                    this.gvupdatesmplechar.CellBorderStyle =
                        DataGridViewCellBorderStyle.Single;
                    this.gvupdatesmplechar.RowHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;
                    this.gvupdatesmplechar.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;

                    Control_Enable();

                }

            }
        }

        private void ddlbrandname_SelectedIndexChanged(object sender, EventArgs e)
        {
            bind_sampleiddatewise(ddlbrandname.Text.Trim());
        }

        private void btnselectall_Click(object sender, EventArgs e)
        {

            foreach (DataGridViewRow dr in gvupdatesmplechar.Rows)
            {
                dr.Cells[0].Value = true;
            }

            Int32 _orderqty = 0;
            txtsmplrequisampleid.Text = "";
            string _sampleid = "0";
            string _ETFNO = "0";
            string _size = "";
            string _color = "";
            string _etno = "";
            Int32 _cnt = 0;
            string _smpletype = "";
            string _buyername = "";
            string _buyerstyleno = "";
            string _pono = "";


            foreach (DataGridViewRow rw in gvupdatesmplechar.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    _cnt = _cnt + 1;
                    if (_sampleid.ToString() == "0")
                    {
                        _sampleid = (rw.Cells["sampleid"].Value.ToString());
                    }
                    else
                    {
                        _sampleid = _sampleid.ToString() + "," + (rw.Cells["sampleid"].Value.ToString());
                    }

                    if (_ETFNO.ToString() == "0")
                    {
                        _ETFNO = (rw.Cells["ETFNO"].Value.ToString());
                    }
                    else
                    {
                        _ETFNO = _ETFNO.ToString() + "," + (rw.Cells["ETFNO"].Value.ToString());
                    }
                    if (_size.ToString() == "")
                    {
                        _size = (rw.Cells["size"].Value.ToString());
                    }
                    else
                    {
                        _size = _size.ToString() + "," + (rw.Cells["size"].Value.ToString());
                    }

                    if (_pono.ToString() == "")
                    {
                        _pono = (rw.Cells["pono"].Value.ToString());
                    }
                    else
                    {
                        _pono = _pono.ToString() + "," + (rw.Cells["pono"].Value.ToString());

                    }

                    if (_color.ToString() == "")
                    {
                        _color = (rw.Cells["color"].Value.ToString());
                    }
                    else
                    {
                        _color = _color.ToString() + "," + (rw.Cells["color"].Value.ToString());


                    }

                    if (_buyername.ToString() == "")
                    {
                        _buyername = (rw.Cells["buyername"].Value.ToString());
                    }
                    if (_buyerstyleno.ToString() == "")
                    {
                        _buyerstyleno = (rw.Cells["buyerstyleno"].Value.ToString());
                    }


                    //_smpletype = (rw.Cells["sampletype"].Value.ToString());

                    if (_smpletype.ToString() == "")
                    {
                        _smpletype = (rw.Cells["sampletype"].Value.ToString());
                    }
                    else
                    {
                        _smpletype = _smpletype.ToString() + "," + (rw.Cells["sampletype"].Value.ToString());
                    }

                    if (_etno.ToString() == "")
                    {
                        _etno = (rw.Cells["etno"].Value.ToString());
                    }
                    else
                    {
                        _etno = _etno.ToString() + "," + (rw.Cells["etno"].Value.ToString());
                    }
                }
            }
            txtsmplrequisampleid.Text = _sampleid.ToString();
            TXTETFNO_REQUISION.Text = _ETFNO.ToString();
            txtsamplesize.Text = _size.ToString();
            txtsampletype1.Text = _smpletype.ToString();
            txtfabriccolor.Text = _color.ToString();
            txtbuyername.Text = _buyername.Trim().ToString();
            txtbuyerstyleno1.Text = _buyerstyleno.ToString();
            txtetno1.Text = _etno.ToString();
            txtsizeandnoofpcs.Text = _cnt.ToString();
            txtpono_requisitionsheet.Text = _pono.ToString();

        }

        private void gvupdatesmplechar_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvupdatesmplechar.IsCurrentCellDirty)
            {
                gvupdatesmplechar.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvupdatesmplechar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //button3.PerformClick();
            Int32 _orderqty = 0;
            txtsmplrequisampleid.Text = "";
            string _sampleid = "0";
            string _ETFNO = "0";
            string _size = "";
            string _color = "";
            string _etno = "";
            Int32 _cnt = 0;
            string _smpletype = "";
            string _buyername = "";
            string _buyerstyleno = "";
            string _pono = "";


            foreach (DataGridViewRow rw in gvupdatesmplechar.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    _cnt = _cnt + 1;
                    if (_sampleid.ToString() == "0")
                    {
                        _sampleid = (rw.Cells["sampleid"].Value.ToString());
                    }
                    else
                    {
                        _sampleid = _sampleid.ToString() + "," + (rw.Cells["sampleid"].Value.ToString());
                    }

                    if (_ETFNO.ToString() == "0")
                    {
                        _ETFNO = (rw.Cells["ETFNO"].Value.ToString());
                    }
                    else
                    {
                        _ETFNO = _ETFNO.ToString() + "," + (rw.Cells["ETFNO"].Value.ToString());
                    }
                    if (_size.ToString() == "")
                    {
                        _size = (rw.Cells["size"].Value.ToString());
                    }
                    else
                    {
                        _size = _size.ToString() + "," + (rw.Cells["size"].Value.ToString());
                    }

                    if (_pono.ToString() == "")
                    {
                        _pono = (rw.Cells["pono"].Value.ToString());
                    }
                    else
                    {
                        _pono = _pono.ToString() + "," + (rw.Cells["pono"].Value.ToString());

                    }

                    if (_color.ToString() == "")
                    {
                        _color = (rw.Cells["color"].Value.ToString());
                    }
                    else
                    {
                        _color = _color.ToString() + "," + (rw.Cells["color"].Value.ToString());


                    }

                    if (_buyername.ToString() == "")
                    {
                        _buyername = (rw.Cells["buyername"].Value.ToString());
                    }
                    if (_buyerstyleno.ToString() == "")
                    {
                        _buyerstyleno = (rw.Cells["buyerstyleno"].Value.ToString());
                    }


                    //_smpletype = (rw.Cells["sampletype"].Value.ToString());

                    if (_smpletype.ToString() == "")
                    {
                        _smpletype = (rw.Cells["sampletype"].Value.ToString());
                    }
                    else
                    {
                        _smpletype = _smpletype.ToString() + "," + (rw.Cells["sampletype"].Value.ToString());
                    }

                    if (_etno.ToString() == "")
                    {
                        _etno = (rw.Cells["etno"].Value.ToString());
                    }
                    else
                    {
                        _etno = _etno.ToString() + "," + (rw.Cells["etno"].Value.ToString());
                    }
                }
            }
            txtsmplrequisampleid.Text = _sampleid.ToString();
            TXTETFNO_REQUISION.Text = _ETFNO.ToString();
            txtsamplesize.Text = _size.ToString();
            txtsampletype1.Text = _smpletype.ToString();
            txtfabriccolor.Text = _color.ToString();
            txtbuyername.Text = _buyername.Trim().ToString();
            txtbuyerstyleno1.Text = _buyerstyleno.ToString();
            txtetno1.Text = _etno.ToString();
            txtsizeandnoofpcs.Text = _cnt.ToString();
            txtpono_requisitionsheet.Text = _pono.ToString();

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chkremark_CheckedChanged(object sender, EventArgs e)
        {
            if (chkremark.Checked == true)
            {
                pnlremak.Visible = true;
                txtoldsamplereqno.Focus();
                ddlremakermistak.Items.Clear();
                ddlremakermistak.Items.Add("BUYER MISTAK");
                ddlremakermistak.Items.Add("PATTERN MAKER MISTAKE");
                ddlremakermistak.Items.Add("SAMPLE MAKER MISTAKE");
                ddlremakermistak.Items.Add("AUDIT MISTAKE");
                ddlremakermistak.Items.Add(Common.username1.ToUpper() + " MISTAKE");
            }
            else if (chkremark.Checked == false)
            {
                pnlremak.Visible = false;
                txtoldsamplereqno.Text = "";
                txtreason_remak.Text = "";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //add sample requision sheet
            //add data smple requisition sheet into database


            erpdbDataContext context = new erpdbDataContext();
            addsamplerequisitionsheet a = new addsamplerequisitionsheet()
            {
                bindingcolour = txtbindingcolour.Text,
                buttonqltyandsizeandcolor = txtbuttongqltyandsizeandcolor.Text,
                buyername = txtbuyername.Text.ToUpper(),
                buyerstyleno = txtbuyerstyleno1.Text.Trim(),
                carelabel = txtcarelabel.Text,
                date = DateTime.Now.ToString("MM/dd/yyyy"),
                etno = txtetno1.Text,
                fabriccolor = txtfabriccolor.Text,
                fabricqltyandetfno = TXTETFNO_REQUISION.Text,
                fusingflyandfacing = txtfusingflyandfacing.Text,
                fusingpktreinforcement = txtfusingpktreinforcement.Text,
                fusingpocketbone = txtfusingpocketbone.Text,
                fusingwaistband = txtfusingwaistband.Text,
                hangtagandplacement = txthangtagplancement.Text,
                hookandbar = txthookandbar.Text,
                interliningqlityandcolour = txtinterliningqltyandcolour.Text,
                mainlabel = txtmainlabel.Text,
                otherdetails = txtotherdetails.Text.Trim().ToUpper(),
                otherlabelsifany = txtotherlabelifany.Text,
                pocketingqltyandcolour = txtpocketingqltyandcolour.Text,
                polybag = txtpolybag.Text,
                regid = Common.UserID,
                remark = null,
                sampleid = txtsmplrequisampleid.Text.Trim(),
                samplesize = txtsamplesize.Text,
                sampletype = txtsampletype1.Text,
                sizeandnoofpcs = txtsizeandnoofpcs.Text,
                sizelabel = txtsizelabel.Text,
                threadqltyandcolorno = txtthreadqltyandcolorno.Text,
                zippersizeandcolor = txtzippersizeandcolor.Text

            };
            context.addsamplerequisitionsheets.InsertOnSubmit(a);
            context.SubmitChanges();
            if (a.requisitionid > 0)
            {
                var getall = (from x in context.addsamplerequisitionsheets
                              where x.requisitionid == a.requisitionid
                              select x).ToList();
                if (getall.Count() > 0)
                {
                    gvsmplerequision.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                    gvsmplerequision.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                    gvsmplerequision.AllowUserToOrderColumns = true;


                    gvsmplerequision.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                    gvsmplerequision.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                    gvsmplerequision.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    gvsmplerequision.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvsmplerequision.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvsmplerequision.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                    gvsmplerequision.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                    this.gvsmplerequision.GridColor = Color.Black;
                    this.gvsmplerequision.BorderStyle = BorderStyle.FixedSingle;
                    this.gvsmplerequision.CellBorderStyle =
                        DataGridViewCellBorderStyle.Single;
                    this.gvsmplerequision.RowHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;
                    this.gvsmplerequision.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;


                    gvsmplerequision.DataSource = getall;
                }


                MessageBox.Show("DATA ENTERED SUCCESSFULLY", "Sample Requision");
                ClearAll();
            }
        }
        private void ClearAll()
        {
            txtpocketingqltyandcolour.Text = "";
            txtbuttongqltyandsizeandcolor.Text = "";
            txtbuyername.Text = "";
            txtbuyerstyleno.Text = "";
            txtcarelabel.Text = "";
            txtetno.Text = "";
            txtfabriccolor.Text = "";
            TXTETFNO_REQUISION.Text = "";
            txtfusingflyandfacing.Text = "";
            txtfusingpktreinforcement.Text = "";
            txtfusingpocketbone.Text = "";
            txtfusingwaistband.Text = "";
            txthangtagplancement.Text = "";
            txthookandbar.Text = "";
            txtinterliningqltyandcolour.Text = "";
            txtmainlabel.Text = "";
            txtotherdetails.Text = "";
            txtotherlabelifany.Text = "";
            txtpocketingqltyandcolour.Text = "";
            txtpolybag.Text = "";
            txtsmplrequisampleid.Text = "";
            txtsamplesize.Text = "";
            txtsampletype.Text = "";
            txtsizeandnoofpcs.Text = "";
            txtsizelabel.Text = "";
            txtthreadqltyandcolorno.Text = "";
            txtzippersizeandcolor.Text = "";


        }

        private void TXTETFNO_REQUISION_TextChanged(object sender, EventArgs e)
        {

        }

        private void label32_Click(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void label37_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            //sample requision sheet print 
            //samplerequestion.rpt

            Int32 _requisitionid = 0;
            int i = 0;
            foreach (DataGridViewRow dr in gvsmplerequision.Rows)
            {
                if (dr.Cells[0].Value != null)
                {
                    i = i + 1;
                    _requisitionid = Convert.ToInt32(dr.Cells["requisitionid"].Value.ToString());
                }

            }
            if (i > 1)
            {
                if (DialogResult.OK == MessageBox.Show("Select only one REQUISION ,to Print", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                    foreach (DataGridViewRow dr in gvsmplerequision.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            dr.Cells[0].Value = null;
                        }
                    }

            }
            else
            {

                samplerequisionsheetprint(_requisitionid);
            }
        }

        private void samplerequisionsheetprint(Int32 _id)
        {
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            System.Data.DataTable dtreport = new System.Data.DataTable();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dtreport = bal.IU_fabricdetails3("getrequestionsheetforsampleid", _id);

            if (dtreport.Rows.Count > 0)
            {

                this.Text = "SAMPLE REQUISION SHEET.....";
                this.Enabled = true;
                rptViewer r = new rptViewer();
                r.View_Report("samplerequestion", "", dtreport, "P");
                r.Show();
                this.Cursor = Cursors.Arrow;

            }
        }

        private void chkenquiryno_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkenquiryno.Checked == true)
            //{
            //    txtpono.Enabled = true; dtpexfactorydate.Enabled = true;
            //}
            //else if (chkenquiryno.Checked == false)
            //{
            //    txtpono.Enabled = false; dtpexfactorydate.Enabled = false;
            //}
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            //try
            //{
            //    if (e.Modifiers == System.Windows.Forms.Keys.Control)
            //    {
            //        switch (e.KeyCode)
            //        {
            //            case System.Windows.Forms.Keys.C:
            //                CopyToClipboard();
            //                break;

            //            case System.Windows.Forms.Keys.V:
            //                PasteClipboardValue();
            //                break;

            //            case System.Windows.Forms.Keys.D:
            //                deletedrowsselected();
            //                break;


            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
        }


        //private void CopyToClipboard()
        //{
        //    //Copy to clipboard
        //    DataObject dataObj = dataGridView1.GetClipboardContent();
        //    if (dataObj != null)
        //        Clipboard.SetDataObject(dataObj);
        //}

        //private void PasteClipboardValue()
        //{
        //    //Show Error if no cell is selected
        //    if (dataGridView1.SelectedCells.Count == 0)
        //    {
        //        MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return;
        //    }

        //    //Get the satring Cell
        //    DataGridViewCell startCell = GetStartCell(dataGridView1);
        //    //Get the clipboard value in a dictionary
        //    Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

        //    int iRowIndex = startCell.RowIndex;
        //    foreach (int rowKey in cbValue.Keys)
        //    {
        //        int iColIndex = startCell.ColumnIndex;
        //        foreach (int cellKey in cbValue[rowKey].Keys)
        //        {
        //            //Check if the index is with in the limit
        //            if (iColIndex <= dataGridView1.Columns.Count - 1 && iRowIndex <= dataGridView1.Rows.Count - 1)
        //            {
        //                DataGridViewCell cell = dataGridView1[iColIndex, iRowIndex];
        //                //Copy to selected cells if 'chkPasteToSelectedCells' is checked
        //                //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
        //                //    (!chkPasteToSelectedCells.Checked))
        //                //    cell.Value = cbValue[rowKey][cellKey];


        //                if ((cell.Selected))
        //                    cell.Value = cbValue[rowKey][cellKey];
        //            }
        //            iColIndex++;
        //        }
        //        iRowIndex++;
        //    }
        //}

        private DataGridViewCell GetStartCell(DataGridView dgView)
        {
            //get the smallest row,column index
            if (dgView.SelectedCells.Count == 0)
                return null;

            int rowIndex = dgView.Rows.Count - 1;
            int colIndex = dgView.Columns.Count - 1;

            foreach (DataGridViewCell dgvCell in dgView.SelectedCells)
            {
                if (dgvCell.RowIndex < rowIndex)
                    rowIndex = dgvCell.RowIndex;
                if (dgvCell.ColumnIndex < colIndex)
                    colIndex = dgvCell.ColumnIndex;

            }

            return dgView[colIndex, rowIndex];
        }
        //private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    CopyToClipboard();

        //    //Clear selected cells
        //    foreach (DataGridViewCell dgvCell in dataGridView1.SelectedCells)
        //        dgvCell.Value = string.Empty;
        //}
        //private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    CopyToClipboard();

        //}

        //private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    PasteClipboardValue();
        //}

        private Dictionary<int, Dictionary<int, string>> ClipBoardValues(string clipboardValue)
        {
            Dictionary<int, Dictionary<int, string>> copyValues = new Dictionary<int, Dictionary<int, string>>();

            String[] lines = clipboardValue.Split('\n');

            for (int i = 0; i <= lines.Length - 1; i++)
            {
                copyValues[i] = new Dictionary<int, string>();
                String[] lineContent = lines[i].Split('\t');

                //if an empty cell value copied, then set the dictionay with an empty string
                //else Set value to dictionary
                if (lineContent.Length == 0)
                    copyValues[i][0] = string.Empty;
                else
                {
                    for (int j = 0; j <= lineContent.Length - 1; j++)
                        copyValues[i][j] = lineContent[j];
                }
            }
            return copyValues;
        }

        //private void deletedrowsselected()
        //{
        //    if (this.dataGridView1.SelectedRows.Count > 0)
        //    {
        //        dataGridView1.Rows.RemoveAt(this.dataGridView1.SelectedRows[0].Index);
        //    }
        //}

        //public DataTable gettable()
        //{
        //    var dataTable = new DataTable();

        //    Array.ForEach(
        //        dataGridView1.Columns.Cast<DataGridViewColumn>().ToArray(),
        //        arg => dataTable.Columns.Add(arg.HeaderText, arg.ValueType));
        //    Array.ForEach(
        //        dataGridView1.Rows.Cast<DataGridViewRow>().ToArray(),
        //        arg => dataTable.Rows.Add(arg.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value)));

        //    return dataTable;

        //}

        //private void button3_Click(object sender, EventArgs e)
        //{
        //    //if (DialogResult.Yes == MessageBox.Show(" DO YOU WANT TO UPDATE sample charge ?,?", "UPDATE samplechart", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
        //    //{
        //    //    App_Code.erpdbDataContext context = new erpdbDataContext();

        //    //    foreach (DataGridViewRow dr in dataGridView1.Rows)
        //    //    {
        //    //        var getpo = (from x in context.generatepos
        //    //                     where x.pono == (dr.Cells[1].Value.ToString().Trim())
        //    //                     select x).ToList();
        //    //        //_receivedqty = Convert.ToDecimal(dr.Cells[1].Value.ToString());
        //    //        string exfactory = getpo[0].garmentdeleverdate;

        //    //        var getdetailbyid = (from x in context.sampleplanrequests
        //    //                             where x.sampleid == Convert.ToInt32(dr.Cells[0].Value.ToString().Trim())
        //    //                             select x).ToList();
        //    //        if (getdetailbyid.Count() > 0)
        //    //        {
        //    //            foreach (App_Code.sampleplanrequest bitem in getdetailbyid)
        //    //            {
        //    //                bitem.pono = Convert.ToInt32(dr.Cells[1].Value.ToString().Trim());
        //    //                bitem.exfactorydate = exfactory.ToUpper().Trim();
        //    //                context.SubmitChanges();

        //    //            }
        //    //            try
        //    //            {
        //    //                context.SubmitChanges();
        //    //            }
        //    //            catch (Exception e1)
        //    //            {
        //    //                Console.WriteLine(e1);
        //    //            }
        //    //        }
        //    //        MessageBox.Show("UPDATE DATA SUCCESSFULY", "update", MessageBoxButtons.OK, MessageBoxIcon.Information);

        //    //    }

        //    //}
        //}

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtponobuyercomment_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    App_Code.erpdbDataContext context = new erpdbDataContext();
            //    var getall = (from x in context.sampleplanrequests
            //                  where x.pono == Convert.ToInt32(txtponobuyercomment.Text) && x.status == "HANDOVER"
            //                  select new
            //                  {
            //                      x.sampleid,
            //                      x.buyername,
            //                      x.sampletype,
            //                      x.searson,
            //                      x.size,
            //                      x.factoryname,
            //                      x.etfno,
            //                      x.etno,
            //                      x.buyerstyleno,
            //                      x.pono,
            //                      x.exfactorydate,
            //                      x.status,

            //                  }).ToList();

            //    if (getall.Count() > 0)
            //    {
            //        GVBUYERSAMPLECOMMENT.DataSource = getall;

            //    }
            //}
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //UPDATE BUYER STATUS
            App_Code.erpdbDataContext context = new erpdbDataContext();
            if (ddlbuyersamplestatus.Text != "")
            {
                if (GVBUYERSAMPLECOMMENT.SelectedRows.Count > 0)
                {
                    foreach (DataGridViewRow rw in GVBUYERSAMPLECOMMENT.SelectedRows)
                    {
                        Int32 _sampleid = Convert.ToInt32(rw.Cells["sampleid"].Value.ToString());
                        BAL_booking bal = new BAL_booking();
                        DataTable dt = new DataTable();
                        dt = null;
                        dt = bal.getcutbalanceqtylist("updatebuyercommentwithstatusbysid", txtbuyercomment.Text.Trim().ToUpper(), ddlbuyersamplestatus.Text.Trim(), _sampleid);

                    }
                    MessageBox.Show("selected row's sample dispatch to customer update successfully");
                }
                else
                {
                    MessageBox.Show("PLEASE SELECT ROWS'S FROM GRID PANEL");
                }

            }
            else
            {
                MessageBox.Show("please select status");
                ddlbuyersamplestatus.Focus();
            }
            bind_sampledispatchlist();
        }

        private void cmbbuyerstylenobuyercomment_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    App_Code.erpdbDataContext context = new erpdbDataContext();
            //    var getall = (from x in context.sampleplanrequests
            //                  where x.buyerstyleno == (cmbbuyerstylenobuyercomment.Text) && x.status == "HANDOVER"
            //                  select new
            //                  {
            //                      x.sampleid,
            //                      x.buyername,
            //                      x.sampletype,
            //                      x.searson,
            //                      x.size,
            //                      x.factoryname,
            //                      x.etfno,
            //                      x.etno,
            //                      x.buyerstyleno,
            //                      x.pono,
            //                      x.exfactorydate,
            //                      x.status,

            //                  }).ToList();

            //    if (getall.Count() > 0)
            //    {
            //        GVBUYERSAMPLECOMMENT.DataSource = getall;
            //    }
            //}
        }

        private void txtcopysampleid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_alldata(Convert.ToInt32(txtcopysampleid.Text));
            }
        }

        private void bind_alldata(Int32 _sampleid)
        {
            erpdbDataContext context = new erpdbDataContext();
            var all = (from x in context.sampleplanrequests
                       where x.sampleid == Convert.ToInt32(_sampleid)
                       select x).ToList();
            if (all.Count() > 0)
            {
                txtbuyerrefno.Text = all[0].buyeremref.Trim();
                txtsampletype.Text = all[0].sampletype.Trim();

                txtpono.Text = all[0].pono.ToString();

                ddlbrandname.Text = all[0].buyername.Trim();
                txtcolor.Text = all[0].color.Trim();

                txtetno.Text = all[0].etno.Trim();

                txtetfno.Text = all[0].etfno.Trim();


                txtdescription.Text = all[0].description.Trim();

                txtsampletype.Text = all[0].sampletype.Trim();

                ddlseason.Text = all[0].searson.Trim();

                txtsize.Text = all[0].size.Trim();
                txtblock.Text = all[0].block.Trim();
                txtqty.Text = all[0].qty.Trim();
                txtlength.Text = all[0].length.Trim();


            }
        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getdetailsbysamplerequestid(Convert.ToInt32(textBox1.Text.Trim()));
            }
        }

        private void getdetailsbysamplerequestid(Int32 _rid)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT_commonstock("getallrequestiddetailsbysample", _rid);
            if (dt.Rows.Count > 0)
            {
                var getall = (from x in context.addsamplerequisitionsheets
                              where x.requisitionid == _rid
                              select x).ToList();
                if (getall.Count() > 0)
                {
                    txtbindingcolour.Text = dt.Rows[0]["bindingcolour"].ToString();
                    txtbuttongqltyandsizeandcolor.Text = dt.Rows[0]["buttonqltyandsizeandcolor"].ToString();
                    txtbuyername.Text = dt.Rows[0]["buyername"].ToString();
                    txtbuyerstyleno1.Text = dt.Rows[0]["buyerstyleno"].ToString();
                    txtcarelabel.Text = dt.Rows[0]["carelabel"].ToString();
                    txtetno1.Text = dt.Rows[0]["etno"].ToString();
                    txtfabriccolor.Text = dt.Rows[0]["fabriccolor"].ToString();
                    TXTETFNO_REQUISION.Text = dt.Rows[0]["fabricqltyandetfno"].ToString();
                    txtfusingflyandfacing.Text = dt.Rows[0]["fusingflyandfacing"].ToString();
                    txtfusingpktreinforcement.Text = dt.Rows[0]["fusingpktreinforcement"].ToString();
                    txtfusingpocketbone.Text = dt.Rows[0]["fusingpocketbone"].ToString();
                    txtfusingwaistband.Text = dt.Rows[0]["fusingwaistband"].ToString();
                    txthangtagplancement.Text = dt.Rows[0]["hangtagandplacement"].ToString();
                    txthookandbar.Text = dt.Rows[0]["hookandbar"].ToString();
                    txtinterliningqltyandcolour.Text = dt.Rows[0]["interliningqlityandcolour"].ToString();
                    txtmainlabel.Text = dt.Rows[0]["mainlabel"].ToString();
                    txtotherdetails.Text = dt.Rows[0]["otherdetails"].ToString();
                    txtotherlabelifany.Text = dt.Rows[0]["otherlabelsifany"].ToString();
                    txtpocketingqltyandcolour.Text = dt.Rows[0]["pocketingqltyandcolour"].ToString();
                    txtpolybag.Text = dt.Rows[0]["polybag"].ToString();
                    txtsmplrequisampleid.Text = dt.Rows[0]["sampleid"].ToString();
                    txtsamplesize.Text = dt.Rows[0]["samplesize"].ToString();
                    txtsampletype1.Text = dt.Rows[0]["sampletype"].ToString();
                    txtsizeandnoofpcs.Text = dt.Rows[0]["sizeandnoofpcs"].ToString();
                    txtsizelabel.Text = dt.Rows[0]["sizelabel"].ToString();
                    txtthreadqltyandcolorno.Text = dt.Rows[0]["threadqltyandcolorno"].ToString();
                    txtzippersizeandcolor.Text = dt.Rows[0]["zippersizeandcolor"].ToString();
                }
            }
        }

        private void cmbsearchbuyerstyleno_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //private void textBox3_TextChanged(object sender, EventArgs e)
        //{
        //    DataTable datatable = new DataTable();

        //    DataView DV = new DataView(datatable);
        //    DV.RowFilter = string.Format("Name LIKE '%{0}%'", textBox3.Text);
        //    dataGridView1.DataSource = DV;
        //}

        private void txtseachsampleidforbuyercomment_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtponobuyercomment_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbbuyerstylenobuyercomment_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txthandoversampleid_TextChanged(object sender, EventArgs e)
        {
            if (txthandoversampleid.Text != "")
            {
                gvhandoverlistsample.DataSource = null;
                DataTable dt = new DataTable();
                dt = null;
                BAL_booking bal = new BAL_booking();
                dt = bal.GetDispatchbyid("getdispatchsampletocustomer", Convert.ToInt32(txthandoversampleid.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    gvhandoverlistsample.DataSource = dt;
                    Common.gridcolor1(gvhandoverlistsample);
                }
            }
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (gvhandoverlistsample.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow rw in gvhandoverlistsample.SelectedRows)
                {
                    Int32 _sampleid = Convert.ToInt32(rw.Cells["sampleid"].Value.ToString());
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    dt = null;
                    dt = bal.GetDispatchbyid("UPDATESAMPLEDISPATCHSTATUS", _sampleid);

                }
                MessageBox.Show("selected row's sample dispatch to customer update successfully");
            }
            bind_sampledispatchlist();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtdispatchstyleno_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvhandoverlistsample.DataSource = null;
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.GetDispatchbyname("getdispatchsampletocustomerbybuyerstyelno", txtdispatchstyleno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvhandoverlistsample.DataSource = dt;
                Common.gridcolor1(gvhandoverlistsample);
            }
        }

        private void txtdispatchpono_TextChanged(object sender, EventArgs e)
        {
            gvhandoverlistsample.DataSource = null;
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.GetDispatchbyname("getdispatchsampletocustomerbypono", txtdispatchpono.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvhandoverlistsample.DataSource = dt;
                Common.gridcolor1(gvhandoverlistsample);
            }
        }

        private void txtdispatchetno_TextChanged(object sender, EventArgs e)
        {
            gvhandoverlistsample.DataSource = null;
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.GetDispatchbyname("getdispatchsampletocustomerbyetno", txtdispatchetno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvhandoverlistsample.DataSource = dt;
                Common.gridcolor1(gvhandoverlistsample);
            }
        }

        private void txtdispatchetfno_TextChanged(object sender, EventArgs e)
        {
            gvhandoverlistsample.DataSource = null;
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.GetDispatchbyname("getdispatchsampletocustomerbyetfno", txtdispatchetfno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvhandoverlistsample.DataSource = dt;
                Common.gridcolor1(gvhandoverlistsample);
            }
        }

        private void txtdispatchbuyerpono_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void txtdispatchbuyerpono_KeyPress(object sender, KeyPressEventArgs e)
        {
            gvhandoverlistsample.DataSource = null;
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.GetDispatchbyname("getdispatchsampletocustomerbybuyerpono", txtdispatchbuyerpono.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvhandoverlistsample.DataSource = dt;
                Common.gridcolor1(gvhandoverlistsample);
            }
        }

        private void txtdispatchstyleno_KeyPress(object sender, KeyPressEventArgs e)
        {
            gvhandoverlistsample.DataSource = null;
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.GetDispatchbyname("getdispatchsampletocustomerbybuyerstyelno", txtdispatchstyleno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvhandoverlistsample.DataSource = dt;
                Common.gridcolor1(gvhandoverlistsample);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var update = (from x in context.addsamplerequisitionsheets
                          where x.requisitionid == Convert.ToInt32(textBox1.Text.Trim())
                          select x).ToList();
            if (update.Count() > 0)
            {

                foreach (App_Code.addsamplerequisitionsheet sm in update)
                {
                    sm.bindingcolour = txtbindingcolour.Text;
                    sm.buttonqltyandsizeandcolor = txtbuttongqltyandsizeandcolor.Text;
                    sm.buyername = txtbuyername.Text.ToUpper();
                    sm.buyerstyleno = txtbuyerstyleno1.Text.Trim();
                    sm.carelabel = txtcarelabel.Text;
                    sm.date = DateTime.Now.ToString("MM/dd/yyyy");
                    sm.etno = txtetno1.Text;
                    sm.fabriccolor = txtfabriccolor.Text;
                    sm.fabricqltyandetfno = TXTETFNO_REQUISION.Text;
                    sm.fusingflyandfacing = txtfusingflyandfacing.Text;
                    sm.fusingpktreinforcement = txtfusingpktreinforcement.Text;
                    sm.fusingpocketbone = txtfusingpocketbone.Text;
                    sm.fusingwaistband = txtfusingwaistband.Text;
                    sm.hangtagandplacement = txthangtagplancement.Text;
                    sm.hookandbar = txthookandbar.Text;
                    sm.interliningqlityandcolour = txtinterliningqltyandcolour.Text;
                    sm.mainlabel = txtmainlabel.Text;
                    sm.otherdetails = txtotherdetails.Text.Trim().ToUpper();
                    sm.otherlabelsifany = txtotherlabelifany.Text;
                    sm.pocketingqltyandcolour = txtpocketingqltyandcolour.Text;
                    sm.polybag = txtpolybag.Text;
                    sm.regid = Common.UserID;
                    sm.remark = null;
                    sm.sampleid = txtsmplrequisampleid.Text.Trim();
                    sm.samplesize = txtsamplesize.Text;
                    sm.sampletype = txtsampletype1.Text;
                    sm.sizeandnoofpcs = txtsizeandnoofpcs.Text;
                    sm.sizelabel = txtsizelabel.Text;
                    sm.threadqltyandcolorno = txtthreadqltyandcolorno.Text;
                    sm.zippersizeandcolor = txtzippersizeandcolor.Text;

                    context.SubmitChanges();
                    MessageBox.Show("UPDATE DATA SUCCESSFULLY");


                    var getall = (from x in context.addsamplerequisitionsheets
                                  where x.requisitionid == Convert.ToInt32(textBox1.Text.Trim())
                                  select x).ToList();
                    if (getall.Count() > 0)
                    {

                        Common.gridcolor1(gvsmplerequision);
                    }

                }
            }
        }

        private void txtdispatchetfno_Validated(object sender, EventArgs e)
        {

        }
    }
}
