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
    public partial class PENDINGSAMPLELENGTHLIST : Form
    {
        public PENDINGSAMPLELENGTHLIST()
        {
            InitializeComponent();
        }
        private void bind_suppliername()
        {
            BO_Add_Supplierdetail objsup = new BO_Add_Supplierdetail();
            BAL_Add_Supplierdetail balsup = new BAL_Add_Supplierdetail();
            DataTable dt = new DataTable();
            AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
            dt = balsup.selectall("selectall", objsup);
            if (dt.Rows.Count > 0)
            {
                ddlsuppliername.DataSource = dt;
                ddlsuppliername.DisplayMember = "suppliername";
                ddlsuppliername.ValueMember = "supplierid";

            }
        }
        private void BIND_MERCH()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("bindmerch");

            cmbsearchusername.DataSource = dt;
            cmbsearchusername.DisplayMember = "USERNAME";
            cmbsearchusername.ValueMember = "regid";
        }

        private void PENDINGSAMPLELENGTHLIST_Load(object sender, EventArgs e)
        {
            control_disable(); BIND_MERCH();
            this.WindowState = FormWindowState.Maximized;
            cstsheetpurchaseorderlistby();
            cstsheetpurchaseorderlistby_action(); bind_suppliername(); BIND_MERCHCONFIRMATIONLIST();
        }

        private void control_disable()
        {
            txtsearchsmpleid.Enabled = false;
            TXTSEARCHETFNO.Enabled = false;
            cmbsearchusername.Enabled = false;

        }
        public void cstsheetpurchaseorderlistby_action()
        {

            GVACTION.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            GVACTION.DataSource = dt;
            dt = balacc.PENDINGSAMPLELENGTHLIST_action("PENDINGSAMPLELENGTHLIST_action");
            if (dt.Rows.Count > 0) { GVACTION.DataSource = dt; Common.gridcolor2(GVACTION); }
            GVACTION.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            GVACTION.Columns.Add(btn);
            btn.HeaderText = "ACTION View";
            btn.Text = "Click Me";
            btn.Name = "btnview";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;


            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            GVACTION.Columns.Add(btn1);
            btn1.HeaderText = "HISTRY View";
            btn1.Text = "HISTRY";
            btn1.Name = "btnhistry";
            btn1.Width = 90;
            btn1.UseColumnTextForButtonValue = true;

        }
        public void cstsheetpurchaseorderlistby()
        {

            gvpendingsamplelengthlist.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvpendingsamplelengthlist.DataSource = dt;
            dt = balacc.cstsheetpurchaseorderlist("PENDINGSAMPLELENGTHLIST");
            if (dt.Rows.Count > 0) { gvpendingsamplelengthlist.DataSource = dt; Common.gridcolor2(gvpendingsamplelengthlist); }
            gvpendingsamplelengthlist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvpendingsamplelengthlist.Columns.Add(btn);
            btn.HeaderText = "ACTION";
            btn.Text = "Click Me";
            btn.Name = "btnview";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            gvpendingsamplelengthlist.Columns.Add(btn1);
            btn1.HeaderText = "HISTRY View";
            btn1.Text = "HISTRY";
            btn1.Name = "btnhistry";
            btn1.Width = 90;
            btn1.UseColumnTextForButtonValue = true;


        }

        private void gvpendingsamplelengthlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvpendingsamplelengthlist.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;

                decimal _length = Convert.ToDecimal(gvpendingsamplelengthlist["length", e.RowIndex].Value.ToString());
                Int32 _SMPLEID = Convert.ToInt32(gvpendingsamplelengthlist["SAMPLEID", e.RowIndex].Value.ToString());
                txtetfno_action.Text = gvpendingsamplelengthlist["ETFNO", e.RowIndex].Value.ToString();
                txtcolor_action.Text = gvpendingsamplelengthlist["COLOR", e.RowIndex].Value.ToString();

                pnlviewitem.Visible = true;
                txtrequiredsmplelength.Text = _length.ToString();
                TXTSAMPLEID.Text = _SMPLEID.ToString();



                pnlviewitem.BringToFront();
                pnldisplay.SendToBack();

            }
            else if (e.ColumnIndex == gvpendingsamplelengthlist.Columns["btnhistry"].Index && e.RowIndex >= 0)
            {   
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable(); gvview.DataSource = dt;
                dt = balacc.view_samplelengthistrybysampleid("view_samplelengthistrybysampleid", Convert.ToInt32(gvpendingsamplelengthlist["SAMPLEID", e.RowIndex].Value.ToString()));

                if (dt.Rows.Count > 0)
                {
                    lblsmplemain.Text = dt.Rows[0]["sampleid"].ToString();
                    lblbrandnamemain.Text = dt.Rows[0]["buyername"].ToString();
                    lblgeneratedatemain.Text = dt.Rows[0]["GeneratedDate"].ToString();
                    lblseasonmain.Text = dt.Rows[0]["searson"].ToString();
                    lblcreatebymain.Text = dt.Rows[0]["username"].ToString();

                    pnldisplay.Visible = true;
                    gvmain.DataSource = dt;
                    Common.gridcolor2(gvmain);
                    gvmain.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    gvmain.Columns["sampleid"].Visible = false;
                    gvmain.Columns["buyername"].Visible = false;
                    gvmain.Columns["GeneratedDate"].Visible = false;
                    gvmain.Columns["searson"].Visible = false;
                    gvmain.Columns["username"].Visible = false;
                    gvmain.Columns["SUPPLIERNAME"].Width = 100;

                    pnldisplay.BringToFront();
                    pnlviewitem.SendToBack();
                }
            }
        

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlviewitem.Visible = false;
        }

        private void btnsamplelength_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            BAL_Add_Febric balfeb = new BAL_Add_Febric();
            BO_Add_Fabric objfeb = new BO_Add_Fabric();
            objfeb.Username = Common.Username1;
            string _stocktype = string.Empty;
            if (rbtrequesttomill.Checked == true) { _stocktype = rbtrequesttomill.Text.ToUpper(); }
            if (rbtshowroom.Checked == true) { _stocktype = rbtshowroom.Text.ToUpper(); }
            if (rbtstock.Checked == true) { _stocktype = rbtstock.Text.ToUpper(); }

            objfeb.Stocktype = _stocktype;
            objfeb.Comment = txtsmplelengthdetails.Text.Trim().ToUpper();
            objfeb.ETFNo1 = Convert.ToInt32(txtetfno_action.Text.Trim());
            objfeb.Color = txtcolor_action.Text.Trim();
            objfeb.Status = "ACTION";
            objfeb.Username = Common.Username1;
            objfeb.Isactive = true;
            objfeb.Sampleid = Convert.ToInt32(TXTSAMPLEID.Text.Trim());

            try
            {
                balfeb.insertlengthhistry("insertlengthhistry", objfeb);


                balfeb.updatesamplelengthrequestbyfabricdept("updatesamplelengthrequestbyfabricdept", Convert.ToInt32(TXTSAMPLEID.Text.Trim()));


                clearpending();

                pnlviewitem.Visible = false;
                cstsheetpurchaseorderlistby();
                cstsheetpurchaseorderlistby_action();

            }
            catch (Exception exp)
            { MessageBox.Show(exp.Message); }

            //if (txtsmplelengthdetails.Text != "")
            //{

            //    balacc.issuedsmplelength("issuedsmplelength", txtsmplelengthdetails.Text.Trim().ToUpper(), Common.Username1, Convert.ToDecimal(txtissuedsmplelength.Text.Trim()),Convert.ToInt32(TXTSAMPLEID.Text.Trim()));
            //    pnlviewitem.Visible = false;
            //    txtsmplelengthdetails.Text = "";

            //}



        }

        private void clearpending()
        {
            txtsmplelengthdetails.Text = "";
            txtetfno_action.Text = "";
            txtcolor_action.Text = "";
            TXTSAMPLEID.Text = "";


        }

        private void gvpendingsamplelengthlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void txtsearchsmpleid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvpendingsamplelengthlist.Columns.Clear();

                //PENDINGSAMPLELENGTHLISTBYSMPLEID
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.PENDINGSAMPLELENGTHLISTBYSMPLEID("PENDINGSAMPLELENGTHLISTBYSMPLEID", txtsearchsmpleid.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    gvpendingsamplelengthlist.DataSource = dt; Common.gridcolor2(gvpendingsamplelengthlist);
                    gvpendingsamplelengthlist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    gvpendingsamplelengthlist.Columns.Add(btn);
                    btn.HeaderText = "Issue Smple Length";
                    btn.Text = "Click Me";
                    btn.Name = "btnview";
                    btn.Width = 90;
                    btn.UseColumnTextForButtonValue = true;

                    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                    gvpendingsamplelengthlist.Columns.Add(btn1);
                    btn1.HeaderText = "HISTRY View";
                    btn1.Text = "HISTRY";
                    btn1.Name = "btnhistry";
                    btn1.Width = 90;
                    btn1.UseColumnTextForButtonValue = true;


                }
            }
        }

        private void TXTSEARCHETFNO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gvpendingsamplelengthlist.Columns.Clear();

                //PENDINGSAMPLELENGTHLISTBYSMPLEID
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.PENDINGSAMPLELENGTHLISTBYetfno("PENDINGSAMPLELENGTHLISTBYetfno", TXTSEARCHETFNO.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    gvpendingsamplelengthlist.DataSource = dt; Common.gridcolor2(gvpendingsamplelengthlist);
                    gvpendingsamplelengthlist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    gvpendingsamplelengthlist.Columns.Add(btn);
                    btn.HeaderText = "Issue Smple Length";
                    btn.Text = "Click Me";
                    btn.Name = "btnview";
                    btn.Width = 90;
                    btn.UseColumnTextForButtonValue = true;

                    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                    gvpendingsamplelengthlist.Columns.Add(btn1);
                    btn1.HeaderText = "HISTRY View";
                    btn1.Text = "HISTRY";
                    btn1.Name = "btnhistry";
                    btn1.Width = 90;
                    btn1.UseColumnTextForButtonValue = true;


                }
            }
        }

        private void pnlviewitem_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtsmplelengthdetails_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtcolor_action_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnaction_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            BAL_Add_Febric balfeb = new BAL_Add_Febric();
            BO_Add_Fabric objfeb = new BO_Add_Fabric();
            objfeb.Username = Common.Username1;
            string _stocktype = string.Empty;
            if (rbtrequesttomill_action.Checked == true) { _stocktype = rbtrequesttomill_action.Text.ToUpper(); }
            if (rbtshowroom_action.Checked == true) { _stocktype = rbtshowroom_action.Text.ToUpper(); }
            if (rbtstock_action.Checked == true) { _stocktype = rbtstock_action.Text.ToUpper(); }
            if (txtawbno.Text == "") { txtawbno.Text = "0"; }

            if (CHKSUPPLIERLIST.Checked == true)
            {
                objfeb.Awbno = Convert.ToInt32(txtawbno.Text.Trim());
                objfeb.SupplierID = Convert.ToInt32(ddlsuppliername.SelectedValue.ToString());
                objfeb.Lengthdate = Convert.ToDateTime(dtpinhousedate.Text.Trim());
            }
            objfeb.Stocktype = _stocktype;
            objfeb.Comment = txtsamplelengthdetails_action.Text.Trim().ToUpper();
            objfeb.ETFNo1 = Convert.ToInt32(txtetfno_action1.Text.Trim());
            objfeb.Color = txtcolor_action1.Text.Trim();
            objfeb.Status = "ACTION";
            objfeb.Username = Common.Username1;
            objfeb.Isactive = true;
            objfeb.Sampleid = Convert.ToInt32(txtsampleid_action.Text.Trim());

            try
            {
                balfeb.insertlengthhistry1("insertlengthhistry", objfeb);

                if (rbtrequesttomill_action.Checked == true)
                {
                    balfeb.updatesamplelengthrequestbystatus("updatesamplelengthrequestbystatus", rbtrequesttomill_action.Text.ToUpper(), Convert.ToInt32(txtsampleid_action.Text.Trim()));
                }
                if (rbtshowroom_action.Checked == true)
                {
                    balfeb.updatesamplelengthrequestbystatus("updatesamplelengthrequestbystatus", rbtshowroom_action.Text.ToUpper(), Convert.ToInt32(txtsampleid_action.Text.Trim()));
                }
                if (rbtstock_action.Checked == true)
                {
                    balfeb.updatesamplelengthrequestbystatus("updatesamplelengthrequestbystatus", rbtstock_action.Text.ToUpper(), Convert.ToInt32(txtsampleid_action.Text.Trim()));
                }


                if (chksendingtomerch.Checked == true)
                {
                    DataTable dt1 = new DataTable();
                    balfeb = new BAL_Add_Febric();
                    objfeb.Sampleid = Convert.ToInt32(txtsampleid_action.Text.Trim());
                    objfeb.Username = Common.Username1;

                    balfeb.updatesamplelengthTOSENDING("updatesamplelengthTOSENDING", objfeb);

                    BIND_MERCHCONFIRMATIONLIST();
                }
                cstsheetpurchaseorderlistby();
                cstsheetpurchaseorderlistby_action();
                clearpending1();
                pnlviewitem.Visible = false;

            }
            catch (Exception exp)
            { MessageBox.Show(exp.Message); }

        }

        private void BIND_MERCHCONFIRMATIONLIST()
        {
            DataTable dt = new DataTable();
            gvawaitingconfirmation.Columns.Clear();
            BAL_Add_Febric balfeb = new BAL_Add_Febric();
            BO_Add_Fabric objfeb = new BO_Add_Fabric();
            gvawaitingconfirmation.DataSource = dt;
            dt = balfeb.view_samplelengthistrybySENDTOMERCH("view_samplelengthistrybySENDTOMERCH", Common.UserID);
            if (dt.Rows.Count > 0) { gvawaitingconfirmation.DataSource = dt; Common.gridcolor2(gvawaitingconfirmation); }

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvawaitingconfirmation.Columns.Add(btn);
            btn.HeaderText = "ACTION";
            btn.Text = "Accept";
            btn.Name = "btnaccept";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;



        }

        private void clearpending1()
        {
            txtsamplelengthdetails_action.Text = "";
            txtetfno_action1.Text = "";
            txtcolor_action1.Text = "";
            txtsampleid_action.Text = "";
            txtawbno.Text = "";

        }

        private void GVACTION_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVACTION.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;

                decimal _length = Convert.ToDecimal(GVACTION["length", e.RowIndex].Value.ToString());
                Int32 _SMPLEID = Convert.ToInt32(GVACTION["SAMPLEID", e.RowIndex].Value.ToString());
                txtetfno_action1.Text = GVACTION["ETFNO", e.RowIndex].Value.ToString();
                txtcolor_action1.Text = GVACTION["COLOR", e.RowIndex].Value.ToString();
                txtoption_action1.Text = GVACTION["STATUS", e.RowIndex].Value.ToString();
                if (txtoption_action1.Text == "REQUEST TO MILL") { rbtrequesttomill_action.Checked = true; }
                if (txtoption_action1.Text == "IN STOCK") { rbtstock_action.Checked = true; }
                if (txtoption_action1.Text == "IN SHOW ROOM") { rbtshowroom_action.Checked = true; }

                pnlaction.Visible = true;
                txtrequestlength_action1.Text = _length.ToString();
                txtsampleid_action.Text = _SMPLEID.ToString();
                pnlaction.BringToFront();
                pnlactionview.SendToBack();


            }

            else if (e.ColumnIndex == GVACTION.Columns["btnhistry"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;

                decimal _length = Convert.ToDecimal(GVACTION["length", e.RowIndex].Value.ToString());
                Int32 _SMPLEID = Convert.ToInt32(GVACTION["SAMPLEID", e.RowIndex].Value.ToString());
                txtetfno_action1.Text = GVACTION["ETFNO", e.RowIndex].Value.ToString();
                txtcolor_action1.Text = GVACTION["COLOR", e.RowIndex].Value.ToString();

                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable(); gvview.DataSource = dt;
                dt = balacc.view_samplelengthistrybysampleid("view_samplelengthistrybysampleid", _SMPLEID);

                if (dt.Rows.Count > 0)
                {
                    lblsampleid.Text = dt.Rows[0]["sampleid"].ToString();
                    lblbrandname.Text = dt.Rows[0]["buyername"].ToString();
                    lblgenerateddate.Text = dt.Rows[0]["GeneratedDate"].ToString();
                    lblseason.Text = dt.Rows[0]["searson"].ToString();
                    lblusername.Text = dt.Rows[0]["username"].ToString();

                    pnlactionview.Visible = true;
                    gvview.DataSource = dt;
                    Common.gridcolor2(gvview);
                    gvview.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    gvview.Columns["sampleid"].Visible = false;
                    gvview.Columns["buyername"].Visible = false;
                    gvview.Columns["GeneratedDate"].Visible = false;
                    gvview.Columns["searson"].Visible = false;
                    gvview.Columns["username"].Visible = false;
                    gvview.Columns["SUPPLIERNAME"].Width = 100;

                    pnlactionview.BringToFront();
                    pnlaction.SendToBack();
                }
            }

        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            pnlaction.Visible = false;
        }

        private void chkchange_CheckedChanged(object sender, EventArgs e)
        {
            if (chkchange.Checked == true)
            { pnlchangeoption.Visible = true; }
            else if (chkchange.Checked == false)
            { pnlchangeoption.Visible = false; }
        }

        private void btnactionexit_Click(object sender, EventArgs e)
        {
            pnlactionview.Visible = false;
        }

        private void gvawaitingconfirmation_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvawaitingconfirmation.Columns["btnaccept"].Index && e.RowIndex >= 0)
            {
                if (DialogResult.Yes == MessageBox.Show("Are You Sure Received Sample Length Is Correct...??", "Sample Length Confirmation ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    Int32 _SMPLEID = Convert.ToInt32(gvawaitingconfirmation["SAMPLEID", e.RowIndex].Value.ToString());

                    DataTable dt1 = new DataTable();
                    BAL_Add_Febric balfeb = new BAL_Add_Febric();
                    BO_Add_Fabric objfeb = new BO_Add_Fabric();


                    objfeb.Stocktype = gvawaitingconfirmation["STATUS", e.RowIndex].Value.ToString();
                    objfeb.Comment = "RECEIVED ON " + DateTime.Now;
                    objfeb.ETFNo1 = Convert.ToInt32(gvawaitingconfirmation["ETFNO", e.RowIndex].Value.ToString());
                    objfeb.Color = Convert.ToString(gvawaitingconfirmation["COLOR", e.RowIndex].Value.ToString());
                    objfeb.Status = "RECEIVED";
                    objfeb.Username = Common.Username1;
                    objfeb.Isactive = true;
                    objfeb.Sampleid = Convert.ToInt32(_SMPLEID);

                    balfeb.insertlengthhistry1("insertlengthhistry", objfeb);

                    objfeb.Sampleid = Convert.ToInt32(_SMPLEID);
                    objfeb.Username = Common.Username1;
                    balfeb.updatesamplelengthTOSENDING("updatesamplelength", objfeb);


                    BIND_MERCHCONFIRMATIONLIST();
                    cstsheetpurchaseorderlistby_action();
                }
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CHKSUPPLIERLIST_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKSUPPLIERLIST.Checked == true) { pnlupdate.Enabled = true; }
            else if (CHKSUPPLIERLIST.Checked == false) { pnlupdate.Enabled = false; }
        }

        private void gvawaitingconfirmation_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvpendingsamplelengthlist_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVACTION_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dataGridView2_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void chksearchsampleid_CheckedChanged(object sender, EventArgs e)
        {
            if (chksearchsampleid.Checked == true)
            { txtsearchsmpleid.Enabled = true; }
            else if (chksearchsampleid.Checked == false)
            { txtsearchsmpleid.Enabled = false; }

        }

        private void chksearchetfno_CheckedChanged(object sender, EventArgs e)
        {
            if (chksearchetfno.Checked == true)
            { TXTSEARCHETFNO.Enabled = true; }
            else if (chksearchetfno.Checked == false)
            { TXTSEARCHETFNO.Enabled = false; }


        }

        private void chkmerch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmerch.Checked == true)
            { cmbsearchusername.Enabled = true; }
            else if (chkmerch.Checked == false)
            { cmbsearchusername.Enabled = false; }

        }

        private void cmbsearchusername_SelectedValueChanged(object sender, EventArgs e)
        {
            if (chkmerch.Checked == true)
            {
                gvpendingsamplelengthlist.Columns.Clear();

                //PENDINGSAMPLELENGTHLISTBYSMPLEID
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.PENDINGSAMPLELENGTHLISTBYmerchid("PENDINGSAMPLELENGTHLISTBYmerchid", Convert.ToInt32(cmbsearchusername.SelectedValue.ToString()));

                if (dt.Rows.Count > 0)
                {
                    gvpendingsamplelengthlist.DataSource = dt; Common.gridcolor2(gvpendingsamplelengthlist);
                    gvpendingsamplelengthlist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    gvpendingsamplelengthlist.Columns.Add(btn);
                    btn.HeaderText = "Issue Smple Length";
                    btn.Text = "Click Me";
                    btn.Name = "btnview";
                    btn.Width = 90;
                    btn.UseColumnTextForButtonValue = true;


                }
            }
        }

        private void btnexitmain_Click(object sender, EventArgs e)
        {
            pnldisplay.Visible = false;
        }
    }
}
