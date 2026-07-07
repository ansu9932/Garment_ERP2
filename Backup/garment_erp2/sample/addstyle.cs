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
    public partial class addstyle : Form
    {
        BO_Add_Stylesdetails objstyles = new BO_Add_Stylesdetails();
        BAL_Add_styles balstyles = new BAL_Add_styles();
        DataTable dt = new DataTable();
        DataTable dt2 = new DataTable();
        BAL_samplereq balsmplreq = new BAL_samplereq();
        //BO_Add_SamplePlan objsmplreq = new BO_Add_SamplePlan();
        BO_Add_PlanReq objplan = new BO_Add_PlanReq();


        public addstyle()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnviewdetails_Click(object sender, EventArgs e)
        {

            InsertStyles();
            InsertStylesFeatures(); Clearstyles();


        }

        private void addstyle_Load(object sender, EventArgs e)
        {
            Bind_SampleID();
            Bind_Products(); Bind_Categoryname(); Bind_ETNo(); bind_wbandtype();
            bind_sampletypes(); Bind_Buyername(); bind_season();
        }

        private void Bind_Categoryname()
        {
            //BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            //BAL_samplereq balsmpreq = new BAL_samplereq();
            //DataTable dt2 = new DataTable();


            //ddlcategorytypes.Items.Clear();
            //dt2 = balsmpreq.getproducts("getcategoryname", objplan);
            //if (dt2.Rows.Count > 0)
            //{
            //    //ddlsampletype.SelectedIndex = 0;
            //    ddlcategorytypes.DataSource = dt2;
            //    ddlcategorytypes.DataTextField = "categoryname";
            //    ddlcategorytypes.DataValueField = "categoryname";
            //    ddlcategorytypes.DataBind();
            //}
            //else
            //{
            //    ddlcategorytypes.SelectedIndex = 0;
            //}

        }


        private void bind_wbandtype()
        {
            //BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            //BAL_samplereq balsmpreq = new BAL_samplereq();
            //DataTable dt2 = new DataTable();

            //ddlwbantype.Items.Clear();
            //dt2 = balsmpreq.getproducts("getwbandtype", objplan);
            //if (dt2.Rows.Count > 0)
            //{
            //    //ddlsampletype.SelectedIndex = 0;
            //    ddlwbantype.DataSource = dt2;
            //    ddlwbantype.DataTextField = "wbantype";
            //    ddlwbantype.DataValueField = "wbantype";
            //    ddlwbantype.DataBind();
            //}
            //else
            //{
            //    ddlwbantype.SelectedIndex = 0;
            //}

        }

        private void Bind_Buyername()
        {

            //BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            //BAL_plane balplan = new BAL_plane();
            //DataTable dt = new DataTable();

            //objplan.RegID = Convert.ToInt32(Session["UserID"].ToString());

            //dt = balplan.Bind_Grid("selectallbrandname", objplan);
            //if (dt.Rows.Count > 0)
            //{
            //    ddlbrandname.Items.Clear();
            //    ddlbrandname.DataSource = dt;
            //    ddlbrandname.DataTextField = "brandname";
            //    ddlbrandname.DataValueField = "brandname";
            //    ddlbrandname.DataBind();
            //    ddlbrandname.Items.Insert(0, "--SELECT--");
            //}
            //else
            //{
            //    ddlbrandname.Items.Insert(0, "--SELECT--");
            //}
        }
        private void Bind_ETNo()
        {
            //BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            //BAL_plane balplan = new BAL_plane();
            //DataTable dt = new DataTable();
            //objplan.RegID = Convert.ToInt32(Session["UserID"].ToString());

            //dt = balplan.etnopendingbyid("etnopending", objplan);

            //if (dt.Rows.Count > 0)
            //{
            //    ddletno.DataSource = dt;
            //    ddletno.DataTextField = "etno";
            //    ddletno.DataValueField = "etno";
            //    ddletno.DataBind();
            //    ddletno.Items.Insert(0, "--SELECT--");
            //}
            //else
            //{
            //    ddletno.Items.Insert(0, "--SELECT--");
            //}
        }
        private void bind_season()
        {
            //BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            //BAL_plane balplan = new BAL_plane();
            //DataTable dt = new DataTable();
            //dt = balplan.Bind_Searson("getsearson");
            //if (dt.Rows.Count > 0)
            //{
            //    ddlseason.DataSource = dt;
            //    ddlseason.DataTextField = "searson";
            //    ddlseason.DataValueField = "searson";
            //    ddlseason.DataBind();

            //}
        }
        private void bind_sampletypes()
        {
            //BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            //BAL_samplereq balsmpreq = new BAL_samplereq();
            //DataTable dt2 = new DataTable();

            //ddlsampletype.Items.Clear();
            //dt2 = balsmpreq.getsampletypes("getsampletypes", objplan);
            //if (dt2.Rows.Count > 0)
            //{
            //    //ddlsampletype.SelectedIndex = 0;
            //    ddlsampletype.DataSource = dt2;
            //    ddlsampletype.DataTextField = "sampletype";
            //    ddlsampletype.DataValueField = "sampletype";
            //    ddlsampletype.DataBind();
            //}
            //else
            //{
            //    ddlsampletype.SelectedIndex = 0;
            //}
        }
        private void Bind_Products()
        {
            //BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            //BAL_samplereq balsmpreq = new BAL_samplereq();
            //DataTable dt2 = new DataTable();


            //ddlproduct.Items.Clear();
            //dt2 = balsmpreq.getsampletypes("getproudcts", objplan);
            //if (dt2.Rows.Count > 0)
            //{
            //    //ddlsampletype.SelectedIndex = 0;
            //    ddlproduct.DataSource = dt2;
            //    ddlproduct.DataTextField = "producttype";
            //    ddlproduct.DataValueField = "producttype";
            //    ddlproduct.DataBind();
            //}
            //else
            //{
            //    ddlproduct.SelectedIndex = 0;
            //}

        }

        private void Clearstyles()
        {
            txtbindingref.Text = "";
            txtblock.Text = "";

            txtbuyerrefno.Text = "";
            txtcurtainref.Text = "";
            txtwbandno1.Text = "";
            txtwbandno2.Text = "";
            txtwbandno3.Text = "";
            txtwband4.Text = "";
            txtdesc.Text = "";
            txtetfno.Text = "";
            txtfinishing.Text = "";
            txtpktingref.Text = "";
            txtremark.Text = "";
            txtspecref.Text = "";
            txtstyle_1.Text = "";
            txtstyle_2.Text = "";
            txtstyle_3.Text = "";
            txtstyle_4.Text = "";
            txtstyle_5.Text = "";
            txtstyle_6.Text = "";
            txtstyle_7.Text = "";
            txtstyle_8.Text = "";
            txtstyle_9.Text = "";
            txtwband4.Text = "";
            txtwbandno1.Text = "";
            txtwbandno2.Text = "";
            txtwbandno3.Text = "";

        }



        public void InsertStyles()
        {
            objstyles = new BO_Add_Stylesdetails();
            balstyles = new BAL_Add_styles();
            Common C = new Common();

            //objstyles = new BO_Add_Stylesdetails();
            //balstyles = new BAL_Add_styles();


            objstyles.Buyername = ddlbrandname.Text.ToString();

            objstyles.Buyerref = txtbuyerrefno.Text.Trim().ToString();
            objstyles.Block = txtblock.Text.Trim().ToString();
            objstyles.Bindingref = txtbindingref.Text.Trim().ToString();
            objstyles.Categoryname = ddlcategorytypes.Text.Trim().ToString();
            objstyles.Curtainref = txtcurtainref.Text.Trim().ToString();
            objstyles.Date = DateTime.Now;
            objstyles.Etfno1 = (txtetfno.Text.Trim().ToString());
            objstyles.Finishingtype = txtfinishing.Text.Trim().ToString();
            objstyles.Isactive = true;
            objstyles.Packingref = txtpktingref.Text.Trim().ToString();
            objstyles.Producttype = ddlproduct.Text.Trim().ToString();
            objstyles.Regid = Common.UserID;
            objstyles.Remark = txtremark.Text.Trim().ToString();
            objstyles.Sampletype = ddlsampletype.Text.Trim().ToString();
            objstyles.Season = ddlseason.Text.Trim().ToString();
            objstyles.Wbandno1 = txtwbandno1.Text.Trim().ToString();
            objstyles.Wbandno2 = txtwbandno2.Text.Trim().ToString();
            objstyles.Wbandno3 = txtwbandno3.Text.Trim().ToString();
            objstyles.Wbandno4 = txtwband4.Text.Trim().ToString();
            objstyles.Wbantype = ddlwbantype.Text.Trim().ToString();
            objstyles.Stylefeaturepath = "";
            objstyles.Isedited = false;
            objstyles.Smpleid = 0; //Convert.ToInt32(ddlstylesampleid.Text.Trim().ToString());
            objstyles.Status = "pending";
            objstyles.Descriptionpath = "";
            objstyles.Specpath = "";
            objstyles.Frontpocket = txtfrtpkt.Text.Trim().ToUpper();
            objstyles.Seam = txtseam.Text.Trim().ToUpper();
            //if (rbtetno.SelectedValue == "Add")
            //{
            //    objstyles.Smpleid = Convert.ToInt32(ddlstylesampleid.Text.Trim());

            //}
            //else
            //{
            //    objstyles.Smpleid = Convert.ToInt32(ddletno.SelectedValue.ToString());//etno
            //}
            objstyles.SpecDetails = txtspecref.Text.ToUpper();
            objstyles.DescDetails = txtdesc.Text.ToUpper();
            objstyles.BuyerID = 0;

            try
            {


                dt = new DataTable();
                dt = balstyles.insert("insert", objstyles);
                LBLETNO.Text = dt.Rows[0][0].ToString();

                objstyles.Stylefeature1 = txtstyle_1.Text.Trim().ToString();
                objstyles.Stylefeature2 = txtstyle_2.Text.Trim().ToString();
                objstyles.Stylefeature3 = txtstyle_3.Text.Trim().ToString();
                objstyles.Stylefeature4 = txtstyle_4.Text.Trim().ToString();
                objstyles.Stylefeature5 = txtstyle_5.Text.Trim().ToString();
                objstyles.Stylefeature6 = txtstyle_6.Text.Trim().ToString();
                objstyles.Stylefeature7 = txtstyle_7.Text.Trim().ToString();
                objstyles.Stylefeature8 = txtstyle_8.Text.Trim().ToString();
                objstyles.Stylefeature9 = txtstyle_9.Text.Trim().ToString();
                objstyles.Stylefeature10 = txtstyle_10.Text.Trim().ToString();

                objstyles.Updatetime = DateTime.Now;
                objstyles.Regid = Common.UserID;
                objstyles.Etno = Convert.ToInt32(LBLETNO.Text);

                try { balstyles.insert_features("insert", objstyles); MessageBox.Show("ET NO : - " + LBLETNO.Text); }
                catch (Exception ex) { throw ex; }
                finally { }
                

            }
            catch (Exception ex)
            { throw ex; }
            finally
            { }

        }

        public void InsertStylesFeatures()
        {
           

        }
        private void Bind_SampleID()
        {
            ////objstyles = new BO_Add_Stylesdetails();
            ////dt = new DataTable();
            ////dt2 = new DataTable();
            ////balstyles = new BAL_Add_styles();
            ////objstyles.Status = "pending";
            ////objstyles.Isedited = false;
            ////dt = balstyles.selectetnotrue("selectetnotrue", objstyles);
            ////objplan.IsActive = true;
            ////objplan.IsSampleID = true;
            ////objplan.Status = "pending";
            ////dt2 = balsmplreq.selectallsampleidtrue("selectallsampleidtrue", objplan);
            ////if (dt2.Rows.Count > 0)
            ////{
            ////    try
            ////    {
            ////        ddletno.SelectedIndex = 0;
            ////        ddletno.DataSource = dt;
            ////        ddletno.DataTextField = "etno";
            ////        ddletno.DataValueField = "etno";
            ////        ddletno.DataBind();

            ////        ddlstylesampleid.SelectedIndex = 0;
            ////        ddlstylesampleid.DataSource = dt2;
            ////        ddlstylesampleid.DataTextField = "sampleid";
            ////        ddlstylesampleid.DataValueField = "sampleid";
            ////        ddlstylesampleid.DataBind();


            //ddlstylesampleid.Items.Clear();

            //BAL_samplereq balsmpreq = new BAL_samplereq();
            //BO_Add_PlanReq objplan = new BO_Add_PlanReq();
            //dt = new DataTable();

            //objplan.Status = "pending";
            //objplan.IsActive = true;
            //objplan.BuyerReqDate = txtsmpldate.Text.ToString();
            //objplan.IsSampleID = Convert.ToBoolean(true);
            //objplan.RegID = Convert.ToInt32(Session["UserID"].ToString());
            //dt = balsmpreq.selectallsampleidtruebydate("selectallsampleidtruebydate", objplan);

            //if (dt.Rows.Count > 0)
            //{
            //    //ddlupsmpleid.SelectedIndex = 0;
            //    ddlstylesampleid.DataSource = dt;
            //    ddlstylesampleid.DataTextField = "sampleid";
            //    ddlstylesampleid.DataValueField = "sampleid";
            //    ddlstylesampleid.DataBind();
            //}

        }

    }

}
