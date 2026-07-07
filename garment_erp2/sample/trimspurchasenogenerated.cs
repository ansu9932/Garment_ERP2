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
    public partial class trimspurchasenogenerated : Form
    {
        Int32 bomlistid = 0;
        public trimspurchasenogenerated()
        {
            InitializeComponent();
        }

        private bool Validation_PurchaseOrder_TRIMS()
        {
            bool flag = false;

            try
            {

                if (ddlsuppliername.Text.ToString().Trim() == "" || ddlsuppliername.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Supplier Name!"); ddlsuppliername.Focus();
                }
                else if (ddlportofdischarge.Text.ToString().Trim() == "" || ddlportofdischarge.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Port of Discharge!"); ddlportofdischarge.Focus();
                }
                else if (ddlpriceoption.Text.ToString().Trim() == "" || ddlpriceoption.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Price Option!"); ddlpriceoption.Focus();
                }
                else if (ddlshipby.Text.ToString().Trim() == "" || ddlshipby.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Shipby!"); ddlshipby.Focus();
                }
                else if (txtremark.Text.ToString().Trim() == "" || txtremark.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Remark!"); txtremark.Focus();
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

        private void trimspurchasenogenerated_Load(object sender, EventArgs e)
        {
            bind_supplier();
            bind_priceoption();
            BIND_PORTOFDISCHARGE();
            
        }

        private void bind_supplier()
        {
            erpdbDataContext context = new erpdbDataContext();
            var trimssupplier = (from x in context.trimssupplierdetails
                                 orderby x.suppliername ascending
                                 select new
                                 {
                                     x.suppliername,
                                     x.supplierid,
                                 }).ToList();
            if (trimssupplier.Count() > 0)
            {

                ddlsuppliername.DataSource = trimssupplier;
                ddlsuppliername.DisplayMember = "suppliername";
                ddlsuppliername.ValueMember = "supplierid";


            }

        }
        private void bind_priceoption()
        {
            erpdbDataContext context = new erpdbDataContext();
            var all = (from x in context.priceoptions
                       select new
                       {
                           x.priceoption1,

                       }).Distinct().ToList();
            ddlpriceoption.DataSource = all;
            ddlpriceoption.DisplayMember = "priceoption1";
            ddlpriceoption.ValueMember = "priceoption1";


        }
        private void BIND_PORTOFDISCHARGE()
        {
            erpdbDataContext context = new erpdbDataContext();
            var all = (from x in context.master_portofdischarges
                       select new
                       {
                           x.portofdischarge

                       }).Distinct().ToList();
            ddlportofdischarge.DataSource = all;
            ddlportofdischarge.DisplayMember = "portofdischarge";
            ddlportofdischarge.ValueMember = "portofdischarge";

        }
    }
}
