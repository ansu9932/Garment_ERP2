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
    public partial class AddCourier : Form
    {
        public AddCourier()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.impandexportcouriermerchdept i = new garment_erp2.App_Code.impandexportcouriermerchdept()
            {
                awbno = txtawbno.Text.Trim().ToUpper(),
                brandname = txtbuyername.Text.Trim().ToUpper(),
                buyername = txtbuyername.Text.Trim().ToUpper(),
                couriercharge = ddlcourierstatus.Text.Trim().ToUpper(),
                couriercompany = txtcourierservices.Text.Trim().ToUpper(),
                date = DateTime.Now,
                merchantname = Common.Username1,
                regid = Common.UserID,
                doctype = rbtdoc.Text,
                noofpkg = txtnoofpacks.Text,
                weigth = txtweight.Text,
                couriertype = ddlcouriertype.Text.Trim().ToUpper(),
                remark = txtremark.Text.Trim().ToUpper(),
            };
            context.impandexportcouriermerchdepts.InsertOnSubmit(i);
            context.SubmitChanges();
            if (i.merchcourierid > 0)
            {
                App_Code.invoicedetail iv = new garment_erp2.App_Code.invoicedetail()
                {
                    awbno = txtawbno.Text.Trim().ToUpper(),
                    charges = decimal.Zero,
                    courierservices = txtcourierservices.Text.Trim().ToUpper(),
                    couriertype = ddlcouriertype.Text.Trim().ToUpper(),
                    doctype = rbtdoc.Text,
                    noofpaking = txtnoofpacks.Text,
                    receiver = Common.Username1,
                    sender = txtbuyername.Text.Trim().ToUpper(),
                    status = "PENDING",
                    weigth = txtweight.Text,
                    shipmentdate = Convert.ToDateTime(dptdispacheddate.Text).ToString("dd/MMM/yyyy"),
                    paymentduedate = null,
                    paymentstatus = "UNPAID",
                    invoiceno = null,
                    remark = txtremark.Text.Trim().ToUpper(),
                };
                context.invoicedetails.InsertOnSubmit(iv);
                context.SubmitChanges();
                if (iv.invoiceid > 0)
                {
                    var get = (from x in context.impandexportcouriermerchdepts
                               where x.awbno == txtawbno.Text.Trim()
                               select x).ToList();
                    if (get.Count() > 0) { gvcourier.DataSource = get; }
                    MessageBox.Show("AWB NO " + txtawbno.Text + " DETAILS ENTERED SUCCESSFULLY");
                    btnsearch.Visible = true;
                    panel3.Visible = true;
                }
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void dptto_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            CLEAR();
        }

        private void CLEAR()
        {
            txtweight.Text = "";
            txtremark.Text = "";
            txtnoofpacks.Text = "";
            txtcourierservices.Text = "";
            txtbuyername.Text = "";
            txtawbno.Text = "";

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            //print option for courier details..
            string awbno1 = txtawbno.Text.Trim();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist2("courierlistmerch", txtawbno.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                System.Data.DataTable dtreport = new System.Data.DataTable();

                dtreport = dt;
                if (dtreport.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report("courierdetails1", "", dtreport, "P");
                    r.Show();

                }
            }

        }

        private void AddCourier_Load(object sender, EventArgs e)
        {
            CLEAR();
            Control_tabindex();
        }

        private void Control_tabindex()
        {
            panel1.TabIndex = 1;
            dptdispacheddate.TabIndex = 2;
            txtbuyername.TabIndex = 3;
            txtweight.TabIndex = 4;
            txtnoofpacks.TabIndex = 5;
            txtawbno.TabIndex = 6;
            txtcourierservices.TabIndex = 7;
            panel2.TabIndex = 8;
            rbtdoc.TabIndex = 9;
            rbtnondoc.TabIndex = 10;
            ddlcourierstatus.TabIndex = 11;
            ddlcouriertype.TabIndex = 12;
            txtremark.TabIndex = 13;
            btnsave.TabIndex = 14;
            btnclear.TabIndex = 15;
            gvcourier.Focus();
            btnsearch.TabIndex = 16;
            dptdispacheddate.TabIndex = 18;
        }
    }
}
