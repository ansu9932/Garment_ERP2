using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class InvoiceRegisterMenu : Form
    {
        public InvoiceRegisterMenu()
        {
            InitializeComponent();
        }

        private void InvoiceRegisterMenu_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            bind_InvoiceSummary();
        }
        private void bind_InvoiceSummary()
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable InvoiceSummary = new DataTable();
            gvInvoiceSummary.DataSource = InvoiceSummary;
            InvoiceSummary = bal.InvoiceRegisterSummary("InvoiceRegisterSummary");
            gvInvoiceSummary.DataSource = InvoiceSummary;
            Common.gridcolor2(gvInvoiceSummary);
            gvInvoiceList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvInvoiceSummary.Columns[0].Width = 150;
            gvInvoiceSummary.Columns[1].Width = 50;
            gvInvoiceSummary.Columns[2].Width = 50;

        }

        private void rbtyearlyinvoicesummary_CheckedChanged(object sender, EventArgs e)
        {
            bind_InvoiceSummaryList();
        }

        private void bind_InvoiceSummaryList()
        {
            gvsummary_master.Columns.Clear();
            if (rbtyearlyinvoicesummary.Checked == true)
            {


                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                DataTable InvoiceSummary = new DataTable();
                gvsummary_master.DataSource = InvoiceSummary;
                InvoiceSummary = bal.InvoiceRegisterSummary("InvoiceRegisterSummarybyYearly");
                gvsummary_master.DataSource = InvoiceSummary;
                Common.gridcolor2(gvsummary_master);
                gvsummary_master.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvsummary_master.Columns.Add(btn);
                btn.HeaderText = "DETAILS";
                btn.Text = "DETAIL";
                btn.Name = "btnClick";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;


            }
            if (rbtinvoicewisebrand.Checked == true)
            {


                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                DataTable InvoiceSummary = new DataTable();
                gvsummary_master.DataSource = InvoiceSummary;
                InvoiceSummary = bal.InvoiceRegisterSummary("InvoiceSummaryBrandWise");
                gvsummary_master.DataSource = InvoiceSummary;
                Common.gridcolor2(gvsummary_master);
                gvsummary_master.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvsummary_master.Columns.Add(btn);
                btn.HeaderText = "DETAILS";
                btn.Text = "DETAIL";
                btn.Name = "btnClick";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

            }
            if (rbtinvoicesummarywithbrandandyear.Checked == true)
            {


                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                DataTable InvoiceSummary = new DataTable();
                gvsummary_master.DataSource = InvoiceSummary;
                InvoiceSummary = bal.InvoiceRegisterSummary("InvoiceSummaryBrandWiseWithYearly");
                gvsummary_master.DataSource = InvoiceSummary;
                Common.gridcolor2(gvsummary_master);
                gvsummary_master.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvsummary_master.Columns.Add(btn);
                btn.HeaderText = "DETAILS";
                btn.Text = "DETAIL";
                btn.Name = "btnClick";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

            }
        }

        private void rbtinvoicewisebrand_CheckedChanged(object sender, EventArgs e)
        {
            bind_InvoiceSummaryList();
        }

        private void rbtinvoicesummarywithbrandandyear_CheckedChanged(object sender, EventArgs e)
        {
            bind_InvoiceSummaryList();
        }

        private void gvInvoiceSummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsummary_master_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvInvoiceList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsummary_master_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvsummary_master.Columns["btnClick"].Index && e.RowIndex >= 0)
            {
                if (rbtyearlyinvoicesummary.Checked == true)
                {
                    bal_add_accountinvoice bal = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    string _InvoiceType = string.Empty;
                    string _Year = string.Empty;

                    //InoviceType
                    //YEAR

                    //SP : GetInvoiceDetailsbyInvoiceTypeAndYear
                    //SP : GetInvoiceDetailsbyInvoiceTypeAndYearAndCustomerid
                    //SP : GetInvoiceDetailsbyInvoiceTypeAndCustomerid

                    _InvoiceType = gvsummary_master["INVOICE TYPE", e.RowIndex].Value.ToString();
                    _Year = gvsummary_master["year", e.RowIndex].Value.ToString();

                    if (_InvoiceType == "INDIA TO BUYER")
                    {
                        dt = bal.GetInvoiceDetailsbyInvoiceTypeAndYear("GetInvoiceDetailsbyInvoiceTypeAndYear", _InvoiceType, _Year);
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);
                    }
                    else if (_InvoiceType == "ACCOUNT EXPORT INVOICE")
                    {
                        dt = bal.GetInvoiceDetailsbyInvoiceTypeAndYear("GetInvoiceDetailsbyInvoiceTypeAndYear", _InvoiceType, _Year);
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);
                    }
                    else if (_InvoiceType == "EURO TO JFF")
                    {
                        //GetEuroToJffInvoiceList
                        dt = bal.GetEuroToJffInvoiceList("GetEuroToJffInvoiceList");
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);

                    }
                    else if (_InvoiceType == "EURO SUPPLIER INDIA")
                    {
                        //GETINDIAINVOICELIST
                        dt = bal.GetEuroToJffInvoiceList("GETINDIAINVOICELIST");
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);
                    }
                    else if (_InvoiceType == "SMS INVOICE")
                    {
                        dt = bal.GetInvoiceDetailsbyInvoiceTypeAndYear("GetInvoiceDetailsbyInvoiceTypeAndYear", _InvoiceType, _Year);
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);
                    }

                }
                if (rbtinvoicewisebrand.Checked == true)
                {
                    bal_add_accountinvoice bal = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    string _InvoiceType = string.Empty;
                    string _CompanyName = string.Empty;


                    _InvoiceType = gvsummary_master["INVOICE TYPE", e.RowIndex].Value.ToString();
                    _CompanyName = gvsummary_master["companyname", e.RowIndex].Value.ToString();
                    if (_InvoiceType == "INDIA TO BUYER")
                    {
                        dt = bal.GetInvoiceDetailsbyInvoiceTypeAndCustomername("GetInvoiceDetailsbyInvoiceTypeAndCustomername", _InvoiceType, _CompanyName);
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);
                    }
                    else if (_InvoiceType == "ACCOUNT EXPORT INVOICE")
                    {
                        dt = bal.GetInvoiceDetailsbyInvoiceTypeAndCustomername("GetInvoiceDetailsbyInvoiceTypeAndCustomername", _InvoiceType, _CompanyName);
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);
                    }
                    else if (_InvoiceType == "EURO TO JFF")
                    {
                        //GetEuroToJffInvoiceList
                        dt = bal.GetEuroToJffInvoiceList("GetEuroToJffInvoiceList");
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);

                    }
                    else if (_InvoiceType == "EURO SUPPLIER INDIA")
                    {
                        //GETINDIAINVOICELIST
                        dt = bal.GetEuroToJffInvoiceList("GETINDIAINVOICELIST");
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);
                    }
                    else if (_InvoiceType == "SMS INVOICE")
                    {
                        dt = bal.GetInvoiceDetailsbyInvoiceTypeAndCustomername("GetInvoiceDetailsbyInvoiceTypeAndCustomername", _InvoiceType, _CompanyName);
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);
                    }
                }
                if (rbtinvoicesummarywithbrandandyear.Checked == true)
                {
                    bal_add_accountinvoice bal = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    string _InvoiceType = string.Empty;
                    string _CompanyName = string.Empty;
                    string _year = string.Empty;


                    _InvoiceType = gvsummary_master["INVOICE TYPE", e.RowIndex].Value.ToString();
                    _CompanyName = gvsummary_master["companyname", e.RowIndex].Value.ToString();
                    _year = gvsummary_master["year", e.RowIndex].Value.ToString();
                        
                    if (_InvoiceType == "INDIA TO BUYER")
                    {
                        dt = bal.GetInvoiceDetailsbyInvoiceTypeAndYearAndCustomerid("GetInvoiceDetailsbyInvoiceTypeAndYearAndCustomerid", _InvoiceType, _year, _CompanyName);
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);
                    }
                    else if (_InvoiceType == "ACCOUNT EXPORT INVOICE")
                    {
                        dt = bal.GetInvoiceDetailsbyInvoiceTypeAndYearAndCustomerid("GetInvoiceDetailsbyInvoiceTypeAndYearAndCustomerid", _InvoiceType, _year, _CompanyName);
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);

                    }
                    else if (_InvoiceType == "EURO TO JFF")
                    {
                        //GetEuroToJffInvoiceList
                        dt = bal.GetEuroToJffInvoiceList("GetEuroToJffInvoiceList");
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);

                    }
                    else if (_InvoiceType == "EURO SUPPLIER INDIA")
                    {
                        //GETINDIAINVOICELIST
                        dt = bal.GetEuroToJffInvoiceList("GETINDIAINVOICELIST");
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);
                    }
                    else if (_InvoiceType == "SMS INVOICE")
                    {
                        dt = bal.GetInvoiceDetailsbyInvoiceTypeAndYearAndCustomerid("GetInvoiceDetailsbyInvoiceTypeAndYearAndCustomerid", _InvoiceType, _year, _CompanyName);
                        gvInvoiceList.DataSource = dt;
                        Common.gridcolor2(gvInvoiceList);
                    }
                }


            }
        }

        private void gvInvoiceSummary_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
