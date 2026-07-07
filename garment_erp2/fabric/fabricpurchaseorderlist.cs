using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;

namespace garment_erp2.fabric
{
    public partial class fabricpurchaseorderlist : Form
    {
        public Int32 _lpono = 0;
        public fabricpurchaseorderlist()
        {
            InitializeComponent();
        }

        private void fabricpurchaseorderlist_Load(object sender, EventArgs e)
        {
            ddlreferencetype.SelectedIndex = 0;
            Control_clear();
        }

        private void Control_clear()
        {
            txtTAmount.Text = "";
            txtTOrderqty.Text = "";
            txtTTamt.Text = "";
            txtusername.Text = "";
            txtsuppliername.Text = "";
            txtamtinword.Text = "";
            txtapprovedby.Text = "";
            TXTBANKNAME.Text = "";
            TXTPARTIALSHIPMENT.Text = "";
            txtpireference.Text = "";
            txtplanceofdelevery.Text = "";
            txtportofdischarge.Text = "";
            txtpriceoption.Text = "";
            txtshipby.Text = "";
            txtstatus.Text = "";
            gvfabricorder.DataSource = null;

        }

        private void txtsearchlpono_TextChanged(object sender, EventArgs e)
        {

        }
        public void bind_purchaseorder(Int32 _lpono)
        {
            //sp =fabricpurchaseorderbylpono

            txtusername.Text = Common.Username1;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt2 = null;
            gvfabricorder.DataSource = null;
            dt = bal.Getsubcategorynamebyid("fabricpurchaseorderbylpono", _lpono);
            if (dt.Rows.Count <= 0) { dt = bal.Getsubcategorynamebyid2("fabricpurchaseorderbylpono", _lpono); }

            dt2 = bal.Getsubcategorynamebyid("getsupplierdetailsbylpono", _lpono);
            if (dt2.Rows.Count <= 0) { dt2 = bal.Getsubcategorynamebyid2("getsupplierdetailsbylpono", _lpono); }

            dt3 = bal.Getsubcategorynamebyid("sum_bylpono", _lpono);
            if (dt3.Rows.Count <= 0) { dt3 = bal.Getsubcategorynamebyid2("sum_bylpono", _lpono); }
            //
            if (dt != null && dt.Rows.Count > 0)
            {
                gvfabricorder.DataSource = dt;

                gvfabricorder.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvfabricorder.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


                gvfabricorder.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvfabricorder.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvfabricorder.RowHeadersDefaultCellStyle.BackColor = Color.Black;


                if (dt2 != null && dt2.Rows.Count > 0)
                {
                    txtsuppliername.Text = dt2.Rows[0]["suppliername"].ToString();
                    txtshipby.Text = dt2.Rows[0]["shipby"].ToString();
                    txtpriceoption.Text = dt2.Rows[0]["priceoption"].ToString();
                    txtportofdischarge.Text = dt2.Rows[0]["portofdischarge"].ToString();
                    TXTPARTIALSHIPMENT.Text = dt2.Rows[0]["partialshipment"].ToString();
                    txtstatus.Text = dt.Rows[0]["status"].ToString();
                    TXTBANKNAME.Text = dt2.Rows[0]["bankname"].ToString();
                    txtapprovedby.Text = dt2.Rows[0]["approvedby"].ToString();
                    txtplanceofdelevery.Text = dt2.Rows[0]["finaldestination"].ToString();
                    if (dt3 != null && dt3.Rows.Count > 0)
                    {
                        txtTOrderqty.Text = dt3.Rows[0]["moq"].ToString();
                        txtTTamt.Text = dt3.Rows[0]["totalusdprice"].ToString();
                        txtTAmount.Text = dt3.Rows[0]["totalaedprice"].ToString();
                    }
                    lblcurrencyname.Text = dt.Rows[0]["currencyname"].ToString();
                    if (txtTAmount.Text.Trim() != "")
                    {
                        RS_N2W1 r = new RS_N2W1();
                        txtamtinword.Text = Convert.ToString(r.changeCurrencyToWords(Convert.ToDouble(txtTAmount.Text))).ToUpper();
                    }
                }
            }
            else
            {
                MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }
        private void btnsearchlpono_Click(object sender, EventArgs e)
        {
            Control_clear();
            if (txtsearchlpono.Text != "")
            {
                bind_purchaseorder(Convert.ToInt32(txtsearchlpono.Text));
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            gvfabricorder.DataSource = null;
        }

        private void btnprintgoods_Click(object sender, EventArgs e)
        {
            //print for purchase order fabric 
            BAL_booking b = new BAL_booking();
            DataTable dt = new DataTable();

            //get print priview
            //print FABRIC PURCHASE ORDER List


            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to Print this record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    //decimal ostk = 0;
                    if (txtsearchlpono.Text != "")
                    {

                        System.Data.DataTable dtreport = new System.Data.DataTable();
                        BAL_booking bal = new BAL_booking();
                        string reportName = "fabricpurchaseorder2";
                        //dt = b.GetPOSheet("fabricbookingdetails2", Convert.ToInt32(txtsearchlpono.Text));
                        dtreport = bal.IU_fabricdetails3("fabricbookingdetails2", Convert.ToInt32(txtsearchlpono.Text));

                        // Common Fabric LPOs are stored as forecast purchase orders.
                        if (dtreport.Rows.Count <= 0)
                        {
                            dtreport = bal.IU_cuttingdept("fabricbookingdetails2", Convert.ToInt32(txtsearchlpono.Text));
                            reportName = "fabricpurchaseorder2";
                        }

                        if (dtreport.Rows.Count > 0)
                        {
                            PrepareReferenceForPrint(dtreport);
                            ApplyAedVatAndRoundOff(dtreport);
                            rptViewer r = new rptViewer();
                            r.View_Report(reportName, "", dtreport, "P");
                            r.Show();
                        }
                        else
                        {
                            MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.ToString(), "Crystal Reports Error");
            }
        }

        private void txtsearchlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                try
                {

                    bind_purchaseorder(Convert.ToInt32(txtsearchlpono.Text));

                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void txtsearchlpono_Leave(object sender, EventArgs e)
        {
            try
            {

                bind_purchaseorder(Convert.ToInt32(txtsearchlpono.Text));

            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            fabric.fabricpurchaseorder f = new fabricpurchaseorder();
            f._lpono = Convert.ToInt32(txtsearchlpono.Text);
            f.mode = "EDIT";
            f.Show();
        }

        private void btnupdatepireference_Click(object sender, EventArgs e)
        {
            if (txtsearchlpono.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Lpo No", "PURCHASE NO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var updatepi = (from x in context.fabricpurchaseorderlists
                            where x.lpono == Convert.ToInt32(txtsearchlpono.Text)
                            select x).ToList();
            if (updatepi.Count() > 0)
            {
                foreach (App_Code.fabricpurchaseorderlist f in updatepi)
                {
                    if (ddlreferencetype.Text == "Invoice No")
                    {
                        f.invrefno = txtpireference.Text.Trim().ToUpper();
                    }
                    else
                    {
                        f.pireferenceno = txtpireference.Text.Trim().ToUpper();
                    }
                    context.SubmitChanges();
                }
                MessageBox.Show("Data Update Successfully");
                txtpireference.Text = "";
            }
        }

        private void PrepareReferenceForPrint(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0) { return; }

            if (!dt.Columns.Contains("referencelabel")) { dt.Columns.Add("referencelabel", typeof(string)); }
            if (!dt.Columns.Contains("referenceno")) { dt.Columns.Add("referenceno", typeof(string)); }

            foreach (DataRow row in dt.Rows)
            {
                string invoiceNo = dt.Columns.Contains("invrefno") ? Convert.ToString(row["invrefno"]).Trim() : "";
                string piNo = dt.Columns.Contains("pireferenceno") ? Convert.ToString(row["pireferenceno"]).Trim() : "";

                if (invoiceNo != "" && invoiceNo.ToUpper() != "NULL")
                {
                    row["referencelabel"] = "INVOICE NO";
                    row["referenceno"] = invoiceNo;
                    if (dt.Columns.Contains("pireferenceno")) { row["pireferenceno"] = invoiceNo; }
                }
                else
                {
                    row["referencelabel"] = "PI REFERENCE NO";
                    row["referenceno"] = piNo;
                }
            }
        }

        private void ApplyAedVatAndRoundOff(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0) { return; }
            if (!dt.Columns.Contains("currencyname")) { return; }

            const decimal vatRate = 0.05M;
            DateTime vatStartDate = new DateTime(2026, 7, 1);
            if (DateTime.Today < vatStartDate) { return; }

            string totalColumn = GetReportTotalColumn(dt);
            if (totalColumn == "") { return; }

            if (!dt.Columns.Contains("baseamount")) { dt.Columns.Add("baseamount", typeof(decimal)); }
            if (!dt.Columns.Contains("vatamount")) { dt.Columns.Add("vatamount", typeof(decimal)); }
            if (!dt.Columns.Contains("roundoff")) { dt.Columns.Add("roundoff", typeof(decimal)); }
            if (!dt.Columns.Contains("grandtotal")) { dt.Columns.Add("grandtotal", typeof(decimal)); }
            if (!dt.Columns.Contains("sumtotalamount")) { dt.Columns.Add("sumtotalamount", typeof(decimal)); }

            decimal baseTotal = decimal.Zero;
            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToString(row["currencyname"]).Trim().ToUpper() != "AED") { continue; }
                decimal baseAmount = GetDecimalValue(row, totalColumn);
                row["baseamount"] = baseAmount;
                baseTotal += baseAmount;
            }

            if (baseTotal > decimal.Zero)
            {
                decimal vatAmount = decimal.Round(baseTotal * vatRate, 2);
                decimal sumTotalAmount = baseTotal + vatAmount;
                decimal roundedTotal = decimal.Round(sumTotalAmount, 0, MidpointRounding.AwayFromZero);
                decimal roundOff = roundedTotal - sumTotalAmount;
                foreach (DataRow row in dt.Rows)
                {
                    row["baseamount"] = baseTotal;
                    row["vatamount"] = vatAmount;
                    row["sumtotalamount"] = sumTotalAmount;
                    row["roundoff"] = roundOff;
                    row["grandtotal"] = roundedTotal;
                }
            }
        }

        private string GetReportTotalColumn(DataTable dt)
        {
            if (dt.Columns.Contains("totalusdprice")) { return "totalusdprice"; }
            if (dt.Columns.Contains("totalaedprice")) { return "totalaedprice"; }
            if (dt.Columns.Contains("TOTALAMT")) { return "TOTALAMT"; }
            if (dt.Columns.Contains("totalamt")) { return "totalamt"; }
            return "";
        }

        private decimal GetDecimalValue(DataRow row, string columnName)
        {
            if (row[columnName] == null || row[columnName] == DBNull.Value) { return decimal.Zero; }
            decimal value = decimal.Zero;
            decimal.TryParse(row[columnName].ToString(), out value);
            return value;
        }
    }
}
