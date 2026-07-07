using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.AccountPaymentProcess
{
    public partial class PAYMENTCONFIRMATIONMODE : Form
    {
        public string _Romaterial = string.Empty;
        public string _Suppliername = string.Empty;
        public PAYMENTCONFIRMATIONMODE()
        {
            InitializeComponent();
        }

        private void PAYMENTCONFIRMATIONMODE_Load(object sender, EventArgs e)
        {
            bind_list();
        }
        public void bind_list()
        {
            if (_Romaterial == "FABRIC")
            {
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                DataTable dtSummary = new DataTable(); GVSummary.DataSource = dtSummary;
                dtSummary = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDFABRICVCBYSUPPLIERNAME_sUMMARY1", _Suppliername);
                //RDYTOGENERATDFABRICVCBYSUPPLIERNAME_sUMMARY
                if (dtSummary.Rows.Count > 0)
                {
                    GVSummary.DataSource = dtSummary;
                    Common.gridcolor2(GVSummary);
                    GVSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    GVSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;



                }
            }
            else
            {
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                DataTable dtSummary = new DataTable();
                dtSummary = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDTRIMSVCBYSUPPLIERNAME_Summary1", _Suppliername);

                if (dtSummary.Rows.Count > 0)
                {


                    GVSummary.DataSource = dtSummary;
                    Common.gridcolor2(GVSummary);
                    GVSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    GVSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                }
            }
        }


        private void GVSummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void btnPaymentConfirmation_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dtcheck = new DataTable();

            foreach (DataGridViewRow dradmin11 in GVSummary.Rows)
            {

                Int32 _paymentid = 0;

                _paymentid = Convert.ToInt32(dradmin11.Cells["paymentid"].Value);//Convert.ToInt32(gvExpence["REQUESTID", e.RowIndex].Value.ToString());
                bal.UpdatePaymentconfirmation("UpdatePaymentconfirmation_false", _paymentid);


            }

            foreach (DataGridViewRow dradmin1 in GVSummary.Rows)
            {
                if (Convert.ToBoolean(dradmin1.Cells[0].Value) == true)
                {

                    Int32 _paymentid = 0;
                    if (_Romaterial.ToUpper() == "FABRIC")
                    {
                        //GetFabricExcessPaymentCheckPOINTBYLPONO
                        dtcheck = bal.GetFabricExcessPaymentCheckPOINTBYLPONO("GetFabricExcessPaymentCheckPOINTBYLPONO", Convert.ToInt32(dradmin1.Cells["LPONO"].Value));
                        if (Convert.ToString(dtcheck.Rows[0]["PAYMENTALLOWED"].ToString()) == "NO")
                        {
                            if (Convert.ToString(dtcheck.Rows[0]["isapproved"].ToString().ToUpper()) == "TRUE")
                            {
                                _paymentid = Convert.ToInt32(dradmin1.Cells["paymentid"].Value);//Convert.ToInt32(gvExpence["REQUESTID", e.RowIndex].Value.ToString());
                                bal.UpdatePaymentconfirmation("UpdatePaymentconfirmation", _paymentid);
                            }
                            else
                            {
                                MessageBox.Show("NOT ALLOWED EXCESS PAYMENT PLEASE CHECK LPONO ", +Convert.ToInt32(dradmin1.Cells["LPONO"].Value) + " ");
                                return;
                            }
                        }
                        else
                        {
                            _paymentid = Convert.ToInt32(dradmin1.Cells["paymentid"].Value);//Convert.ToInt32(gvExpence["REQUESTID", e.RowIndex].Value.ToString());
                            bal.UpdatePaymentconfirmation("UpdatePaymentconfirmation", _paymentid);
                        }

                    }
                    else
                    {
                        _paymentid = Convert.ToInt32(dradmin1.Cells["paymentid"].Value);//Convert.ToInt32(gvExpence["REQUESTID", e.RowIndex].Value.ToString());
                        bal.UpdatePaymentconfirmation("UpdatePaymentconfirmation", _paymentid);

                    }


                }

            }



            AccountPaymentProcess.FabricPaymentProcess.GenerateFabricPaymentVoucher g = new FabricPaymentProcess.GenerateFabricPaymentVoucher();
            g._Suppliername = _Suppliername;
            g._Romaterial = _Romaterial;
            g.Show(); this.Close();
            //GenerateFabricPaymentVoucher
        }

        private void GVSummary_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            decimal _TTLAMT = decimal.Zero;
            foreach (DataGridViewRow dradmin1 in GVSummary.Rows)
            {
                if (Convert.ToBoolean(dradmin1.Cells[0].Value) == true)
                {

                    _TTLAMT = _TTLAMT + Convert.ToDecimal(dradmin1.Cells["PAIDAMT"].Value);

                }
            }
            LBLCHARGE.Text = _TTLAMT.ToString();
        }
        private void GVSummary_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GVSummary.IsCurrentCellDirty)
            {
                GVSummary.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void GVSummary_RowPostPaint_1(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void chkInvoiceBased_CheckedChanged(object sender, EventArgs e)
        {
            if (chkInvoiceBased.Checked == true)
            {
                bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                DataTable dtSummary = new DataTable();
                dtSummary = bal.RDYTOGENERATDTRIMSVC_OnlySupplier("RDYTOGENERATDTRIMSVCBYSUPPLIERNAME_Summary11", _Suppliername);

                if (dtSummary.Rows.Count > 0)
                {


                    gvInvoiceBased.DataSource = dtSummary;
                    Common.gridcolor2(gvInvoiceBased);
                    gvInvoiceBased.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    gvInvoiceBased.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                }
            }
            else
            {
                gvInvoiceBased.DataSource = null;
                gvInvoiceBased.Visible = false;
            }
        }

        private void gvInvoiceBased_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //DataTable dtmerge = new DataTable();
            //GVSummary.DataSource = null;
            //foreach (DataGridViewRow dradmin1 in gvInvoiceBased.Rows)
            //{
            //    if (Convert.ToBoolean(dradmin1.Cells[0].Value) == true)
            //    {
            //        string _invoiceno = string.Empty;
            //        _invoiceno = Convert.ToString(dradmin1.Cells["invoiceno"].Value);


            //        bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            //        DataTable dtSummary = new DataTable();
            //        dtSummary = bal.RDYTOGENERATDTRIMSVCBYSUPPLIERNAME_Summary111("RDYTOGENERATDTRIMSVCBYSUPPLIERNAME_Summary111", _Suppliername,_invoiceno);
            //        dtmerge.Merge(dtSummary);
            //        if (dtmerge.Rows.Count > 0)
            //        {


            //            GVSummary.DataSource = dtmerge;
            //            Common.gridcolor2(GVSummary);
            //            GVSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //            GVSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            //        }

            //        foreach (DataGridViewRow dradmin11 in GVSummary.Rows)
            //        {
            //            dradmin11.Cells[0].Value = true;


            //        }
            //    }
            //}
        }

        private void gvInvoiceBased_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvInvoiceBased.IsCurrentCellDirty)
            {
                gvInvoiceBased.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataTable dtmerge = new DataTable();
            GVSummary.DataSource = null;
            foreach (DataGridViewRow dradmin1 in gvInvoiceBased.Rows)
            {
                if (Convert.ToBoolean(dradmin1.Cells[0].Value) == true)
                {
                    string _invoiceno = string.Empty;
                    _invoiceno = Convert.ToString(dradmin1.Cells["invoiceno"].Value);


                    bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
                    DataTable dtSummary = new DataTable();
                    dtSummary = bal.RDYTOGENERATDTRIMSVCBYSUPPLIERNAME_Summary111("RDYTOGENERATDTRIMSVCBYSUPPLIERNAME_Summary111", _Suppliername, _invoiceno);
                    dtmerge.Merge(dtSummary);
                    if (dtmerge.Rows.Count > 0)
                    {


                        GVSummary.DataSource = dtmerge;
                        Common.gridcolor2(GVSummary);
                        GVSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        GVSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    }
                    foreach (DataGridViewRow dradmin11 in GVSummary.Rows)
                    {
                        dradmin11.Cells[0].Value = true;


                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dradmin1 in gvInvoiceBased.Rows)
            {
                dradmin1.Cells[0].Value = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dradmin1 in gvInvoiceBased.Rows)
            {
                dradmin1.Cells[0].Value = false;
            }
        }
    }
}
