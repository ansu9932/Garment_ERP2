using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.fabric
{
    public partial class addcourierdetails : Form
    {
        string DebitNO = "";
        public string mode;
        string str = string.Empty;
        bool Insert = false;
        DataTable dtmain = new DataTable();
        string _awbno = "";
        public addcourierdetails()
        {
            InitializeComponent();

        }
        private void Bind_MerchantName()
        {
            Common c = new Common();

            DataTable dt = new DataTable();
            dt = c.GetMerchantNames("getmerchantnames");
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                chkuserlist.Items.Add(dt.Rows[j]["username"].ToString());
            }
            chkuserlist.Items.Add("JAI SIR");
            chkuserlist.Items.Add("IRFAN JI");
            chkuserlist.Items.Add("PERSONAL NAME");
        }
        private void Bind_fabrictype()
        {

            chkfabrictype.Items.Add("SAMPLE LENGTH");
            chkfabrictype.Items.Add("HANGER");
            chkfabrictype.Items.Add("CARD");
            chkfabrictype.Items.Add("HANDLOOM");
            chkfabrictype.Items.Add("LABDIPS");
            chkfabrictype.Items.Add("PERSONAL PARSAL");

        }
        private void CHKSWATCHTYPE_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void InvoiceDetails(BO_Add_ImportExportMerch objcourier)
        {
            erpdbDataContext context = new erpdbDataContext();
            DataTable dt = new DataTable();
            BAL_ImportExportMerch balcourier = new BAL_ImportExportMerch();
            string _type = "";
            if (RBTIMP.Checked == true) { _type = "IMPORT"; }
            else if (RBTEXPO.Checked == true) { _type = "EXPORT"; }
            objcourier.Couriertype = _type;
            objcourier.SHIPMENTDATE = DateTime.Now.ToShortDateString();

            if (objcourier.Couriertype.ToUpper() == "IMPORT")
            {
                objcourier.Received = Common.Username1;
                objcourier.Sender = txtsuppliername.Text.Trim().ToUpper();
            }
            else if (objcourier.Couriertype.ToUpper() == "EXPORT")
            {
                objcourier.Received = txtsuppliername.Text.Trim().ToUpper();
                objcourier.Sender = Common.Username1;
            }

            objcourier.AWBNO = (txtawbno.Text.Trim().ToString());
            objcourier.CourierCompanyName = txtcouriercompany.Text.ToUpper().ToString();
            objcourier.CourierStatus = ddlcourierstatus.Text.ToUpper();
            objcourier.Weight = txtweightkgs.Text.Trim();
            objcourier.NOOfPacking = txtnoofpkt.Text.Trim();
            objcourier.Doctype = rbtdoctype.Text.ToUpper();
            objcourier.CourierCompanyName = txtcouriercompany.Text.ToUpper();
            objcourier.Paymentstatus = "unpaid";
            objcourier.Paymentduedate = "NULL";
            objcourier.STATUS = "pending";
            objcourier.Remark = txtremark.Text.Trim();

            dt = balcourier.IU_INVOICEDETAILS("insert", objcourier);


            if (dt.Rows.Count > 0)
            {
                Int32 id = Convert.ToInt32(dt.Rows[0][0].ToString());

                if (DebitNO == "DEBIT")
                {
                    //pnldebitno.Visible = true;
                    DebitNotDetail d = new DebitNotDetail()
                    {
                        Date = DateTime.Now.ToShortDateString(),
                        Debitnotamt = decimal.Zero,
                        invoiceid = id,
                        invoiceno = "null",
                        Remark = "null",
                        status = "open",
                        //debitnotesubject = txtdebitnopurpose.Text.Trim().ToUpper()

                    };
                    context.DebitNotDetails.InsertOnSubmit(d);
                    context.SubmitChanges();

                }
            }
        }
        private void Clear()
        {
            txtawbno.Text = "";
            //txtcouriercharges.Text = "";
            //txtdate.Text = "";
            txtnoofpkt.Text = "";
            txtremark.Text = "";
            txtweightkgs.Text = "";
            txtcouriercompany.Text = "";
            //txtcouriercharges.Text = "";


        }
        private bool CheckAwbno()
        {
            bool flag = false;

            try
            {

                if (txtawbno.Text.ToString().Trim() == "" || txtawbno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Awbno!"); txtawbno.Focus();
                }
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.IU_fabricdetails("getfabricawbno", txtawbno.Text.Trim().ToString());
                if (dt.Rows.Count > 0)
                {
                    if (Common.userfirmname1 == dt.Rows[0]["username"].ToString())
                    {
                        MessageBox.Show(txtawbno.Text + " Awbno already exist!!.", "AWBNO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(txtawbno.Text + " Awbno already entered by  " + dt.Rows[0]["username"].ToString() + "", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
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
        private bool Validation_FabricCourier()
        {
            bool flag = false;

            try
            {

                if (txtcouriercompany.Text.ToString().Trim() == "" || txtcouriercompany.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Courier Company!"); txtcouriercompany.Focus();
                }
                else if (txtsuppliername.Text.ToString().Trim() == "" || txtsuppliername.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Suppliername!"); txtsuppliername.Focus();
                }
                else if (txtweightkgs.Text.ToString().Trim() == "" || txtweightkgs.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Weight(kgs)!"); txtweightkgs.Focus();
                }
                else if (txtnoofpkt.Text.ToString().Trim() == "" || txtnoofpkt.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Noofpkts!"); txtnoofpkt.Focus();
                }
                else if (txtawbno.Text.ToString().Trim() == "" || txtawbno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Awbno!"); txtawbno.Focus();
                }
                else if (txtremark.Text.ToString().Trim() == "" || txtremark.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Remark!"); txtremark.Focus();
                }
                else if (ddlcourierstatus.Text.ToString().Trim() == "" || ddlcourierstatus.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Courier status!"); ddlcourierstatus.Focus();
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
            //ADD COURIER DETAILS
            //if (txtcouriercharges.Text == "") { txtcouriercharges.Text = "0"; }
            //insert import and export details
            //lblmsg.Text = "";
            App_Code.erpdbDataContext context = new erpdbDataContext();
            if (mode == "INSERT") { Insert = true; }
            else { Insert = false; }

            if (CheckAwbno().Equals(true))
            {
                if (Validation_FabricCourier().Equals(true))
                {
                    string str = "";
                    foreach (var item in chkuserlist.CheckedItems)
                    {
                        str = str + "," + item.ToString();
                    }
                    string str1 = "";
                    foreach (var item1 in chkfabrictype.CheckedItems)
                    {
                        str1 = str1 + "," + item1.ToString();
                    }
                    BO_Add_ImportExportMerch objcourier = new BO_Add_ImportExportMerch();
                    BAL_ImportExportMerch balcourier = new BAL_ImportExportMerch();
                    DataTable dt = new DataTable();
                    string _type = "";
                    string doctype = "";

                    if (rbtdoctype.Checked == true) { doctype = rbtdoctype.Text; }
                    else if (rbtnondoctype.Checked == true) { doctype = rbtnondoctype.Text; }


                    if (RBTIMP.Checked == true) { _type = "IMPORT"; }
                    else if (RBTEXPO.Checked == true) { _type = "EXPORT"; }
                    objcourier.Couriertype = _type;

                    objcourier.Developmentno = 0;
                    if (txtdevelopmentno.Text != "")
                    {
                        objcourier.Developmentno = Convert.ToInt32(txtdevelopmentno.Text.ToString());
                    }
                    _awbno = txtawbno.Text.Trim();
                    objcourier.SupplierName = txtsuppliername.Text.ToUpper().ToString();
                    objcourier.Artno = txtartno.Text.Trim();
                    objcourier.Swatchtype = str1.ToString();
                    objcourier.COLOR = txtcolor.Text.Trim().ToUpper();
                    //objcourier.DATE = Convert.ToDateTime(txtdate.Text.Trim().ToString());
                    objcourier.DATE1 = DateTime.Now.ToShortDateString();
                    objcourier.AWBNO = (txtawbno.Text.Trim().ToString());
                    //objcourier.Couriercharger = Convert.ToDecimal(txtcouriercharges.Text.Trim());
                    objcourier.CourierCompanyName = txtcouriercompany.Text.ToUpper().ToString();
                    objcourier.CourierStatus = ddlcourierstatus.Text.ToUpper();
                    objcourier.Couriertype = _type;
                    objcourier.Merchantname = Common.userfirmname1;
                    objcourier.RegID = Common.UserID;
                    objcourier.Weight = txtweightkgs.Text.Trim();
                    objcourier.NOOfPacking = txtnoofpkt.Text.Trim();
                    objcourier.Merchantname = str.ToString();
                    objcourier.RegID = Common.UserID;
                    objcourier.Remark = txtremark.Text.Trim().ToUpper().ToString();
                    objcourier.ETFNO = txtetfno.Text.Trim();
                    objcourier.Newetfno = txtetfno.Text.Trim();
                    objcourier.Artno = txtartno.Text.Trim();
                    objcourier.Doctype = doctype;


                    try
                    {
                        if (Insert == true)
                        {
                            dt = balcourier.IU_ImportExportFabric("insert", objcourier);
                            if (dt.Rows.Count > 0)
                            {
                                if (objcourier.CourierStatus.ToUpper() == "FREE")
                                {
                                    //Response.Redirect("~/fabric/importexportcourierdetails.aspx");
                                    InvoiceDetails(objcourier);
                                }

                                if (objcourier.CourierStatus.ToUpper() == "CHARGES")
                                {
                                    InvoiceDetails(objcourier);

                                    //Response.Redirect("~/fabric/importexportcourierdetails.aspx");
                                }
                                else if (objcourier.CourierStatus.ToUpper() == "PAID BY PARTYWISE")
                                {

                                    DebitNO = "DEBIT";
                                    InvoiceDetails(objcourier);
                                    //                            Response.Redirect("~/fabric/importexportcourierdetails.aspx");
                                }
                            }
                            MessageBox.Show("Data Entered Successfully");
                            btnadd.Text = "&Add";
                            btnedit.Enabled = true;

                        }
                        else
                        {
                            objcourier.RegID = Common.UserID;
                            dt = balcourier.IU_ImportExportFabric("update", objcourier);
                            if (dt.Rows.Count > 0)
                            {
                                if (objcourier.CourierStatus.ToUpper() == "FREE")
                                {
                                    //Response.Redirect("~/fabric/importexportcourierdetails.aspx");
                                }

                                if (objcourier.CourierStatus.ToUpper() == "CHARGES")
                                {
                                    InvoiceDetails(objcourier);

                                    //Response.Redirect("~/fabric/importexportcourierdetails.aspx");
                                }
                                else if (objcourier.CourierStatus.ToUpper() == "PAID BY PARTYWISE")
                                {

                                    DebitNO = "DEBIT";
                                    InvoiceDetails(objcourier);
                                    //Response.Redirect("~/fabric/importexportcourierdetails.aspx");
                                }
                                //Response.Redirect("~/fabric/importexportcourierdetails.aspx");
                            }
                            MessageBox.Show("Data UPDATE Successfully");
                            btnadd.Text = "&Add";
                            btnedit.Enabled = true;
                        }


                        var getawbno = (from x in context.impandexportcourierfabricdepts
                                        join x2 in context.registrations
                                        on x.regid equals x2.regid
                                        where x.awbno == _awbno.ToString()
                                        select new
                                        {
                                            x.date,
                                            x.suppliername,
                                            x.couriercompany,
                                            x.awbno,
                                            x.doctype,
                                            x.noofpkg,
                                            x.swatchtype,
                                            x.weigth,
                                            x.courierstatus,
                                            x.couriertype,
                                            x.developmentno,
                                            x.etfno,
                                            x.color,
                                            x.artno,
                                            x.merchantname,
                                            x.newetfno,
                                            x.remark,
                                            x2.username
                                        }).ToList();
                        if (getawbno.Count() > 0)
                        {
                            dataGridView1.DataSource = getawbno;
                            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                            dataGridView1.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                            dataGridView1.AllowUserToOrderColumns = true;

                        }

                        txtsuppliername.Text = "";
                        txtweightkgs.Text = "";
                        txtremark.Text = "";
                        txtnoofpkt.Text = "";
                        txtetfno.Text = "";
                        txtdevelopmentno.Text = "";
                        txtcouriercompany.Text = ""; txtcolor.Text = ""; txtawbno.Text = ""; txtartno.Text = "";
                        txtcouriercompany.Focus();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    finally
                    { }

                }
            }
        }
        private void btnclear_Click(object sender, EventArgs e)
        {
            //CLEAR ALL DATA
            txtsuppliername.Text = "";
            txtweightkgs.Text = "";
            txtremark.Text = "";
            txtnoofpkt.Text = "";
            txtetfno.Text = "";
            txtdevelopmentno.Text = "";
            txtcouriercompany.Text = ""; txtcolor.Text = ""; txtawbno.Text = ""; txtartno.Text = "";
            txtcouriercompany.Focus();
        }

        private void addcourierdetails_Load(object sender, EventArgs e)
        {
            Control_tabindex();
            if (mode == "insert") { btnedit.Enabled = false; Insert = true; }
            else if (mode == "update") { btnedit.Enabled = true; Insert = false; btnadd.Text = "&Update"; };
            Bind_MerchantName();
            Bind_fabrictype();
            bind_couriercompany();
            bind_suppliername();

        }

        private void Control_tabindex()
        {
            txtsuppliername.TabIndex = 1;
            txtcouriercompany.TabIndex = 2;
            panel2.TabIndex = 3;
            RBTIMP.TabIndex = 4;
            RBTEXPO.TabIndex = 5;
            txtweightkgs.TabIndex = 6;
            txtnoofpkt.TabIndex = 7;
            txtawbno.TabIndex = 8;
            txtetfno.TabIndex = 9;
            txtcolor.TabIndex = 10;
            txtartno.TabIndex = 11;
            chkuserlist.TabIndex = 12;
            txtremark.TabIndex = 13;
            chkfabrictype.TabIndex = 14;
            rbtdoctype.TabIndex = 15;
            rbtnondoctype.TabIndex = 16;
            ddlcourierstatus.TabIndex = 17;
            txtdevelopmentno.TabIndex = 18;
            btnadd.TabIndex = 19;
            txtcouriercompany.TabIndex = 20;

        }

        private void bind_couriercompany()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            var getitemname = (from x in context.impandexportcourierfabricdepts
                               where x.couriercompany != null
                               select new
                               {
                                   x.couriercompany,
                               }).Distinct().ToList();

            if (getitemname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getitemname.Count(); i++)
                {

                    loc1.Insert(i, getitemname[i].couriercompany.ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtcouriercompany.AutoCompleteCustomSource = loc1;
            }
            else { txtcouriercompany.AutoCompleteCustomSource.Clear(); }


        }

        private void bind_suppliername()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            var getitemname = (from x in context.impandexportcourierfabricdepts
                               where x.suppliername != null
                               select new
                               {
                                   x.suppliername,
                               }).Distinct().ToList();

            if (getitemname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getitemname.Count(); i++)
                {

                    loc1.Insert(i, getitemname[i].suppliername.ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtsuppliername.AutoCompleteCustomSource = loc1;
            }
            else { txtsuppliername.AutoCompleteCustomSource.Clear(); }

        }

        private void txtremark_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            //take print for awbno
            //fabriccouriers.rpt



            try
            {

                //decimal ostk = 0;

                System.Data.DataTable dtreport = new System.Data.DataTable();
                BAL_booking bal = new BAL_booking();
                dtreport = bal.IU_fabricdetails("getfabricawbno", _awbno.ToString());
                if (dtreport.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report("fabriccouriers", "", dtreport, "P");
                    r.Show();
                }
                else
                {
                    MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }




            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }

            ////DataTable dt = Get_StockList1();
            ////rptViewer r = new rptViewer();
            ////r.View_Report("StockList", "", dt, "P");
            ////r.Show();
            ////this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            btnadd.Text = "&Update";
            mode = "update";
            System.Data.DataTable dtreport = new System.Data.DataTable();
            BAL_booking bal = new BAL_booking();
            dtreport = bal.IU_fabricdetails("getfabricawbno", _awbno.ToString());
            if (dtreport.Rows.Count > 0)
            {
                txtsuppliername.Text = dtreport.Rows[0]["suppliername"].ToString();
                txtweightkgs.Text = dtreport.Rows[0]["weigth"].ToString();
                txtremark.Text = dtreport.Rows[0]["remark"].ToString();
                txtnoofpkt.Text = dtreport.Rows[0]["noofpkg"].ToString();
                txtetfno.Text = dtreport.Rows[0]["newetfno"].ToString();
                txtdevelopmentno.Text = dtreport.Rows[0]["developmentno"].ToString();
                txtcouriercompany.Text = dtreport.Rows[0]["couriercompany"].ToString();
                txtcolor.Text = dtreport.Rows[0]["color"].ToString();
                txtawbno.Text = dtreport.Rows[0]["awbno"].ToString();
                txtartno.Text = dtreport.Rows[0]["artno"].ToString();

            }
        }
    }
}
