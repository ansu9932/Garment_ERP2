using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class accountverficationform : Form
    {
        public Int32 _INVOICENO = 0;
        public Int32 _ISCHECK = 0;
        public accountverficationform()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void accountverficationform_Load(object sender, EventArgs e)
        {
            //BIND_INVOICE();
            if (_INVOICENO > 0)
            {
                ddlinvoiceno.Text = _INVOICENO.ToString();
                getdetailsbyinvoiceno(ddlinvoiceno.Text.Trim().ToString());
            }
            this.WindowState = FormWindowState.Maximized;
        }

        private void BIND_INVOICE()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.accountinvoice_view("getinvoicelist");
            if (dt.Rows.Count > 0)
            {
                ddlinvoiceno.DataSource = dt;
                ddlinvoiceno.DisplayMember = "invoiceno";
                ddlinvoiceno.ValueMember = "invoiceno";

            }
        }

        private void ddlinvoiceno_SelectedIndexChanged(object sender, EventArgs e)
        {
            //getdetailsbyinvoiceno(ddlinvoiceno.SelectedValue.ToString());
        }

        private void getdetailsbyinvoiceno(string invoiceno)
        {
            gvrelationshp.Columns.Clear();

            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getdetailsbyinvoiceno("getdetailsbyinvoiceno1", invoiceno);
            if (dt.Rows.Count == 0) { dt = balacc.searchGOODSDELEVERTOTM_CHILDinvoice("GETINVOICESIZEWISEQTYLISTBYINVOICENO", invoiceno); _ISCHECK = 1; }
            if (dt.Rows.Count > 0)
            {

                gvrelationshp.DataSource = dt;
                Common.gridcolor2(gvrelationshp);

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvrelationshp.Columns.Add(btn1);
                btn1.HeaderText = "DETAILS/VIEW";
                btn1.Text = "VIEW";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;
            }
        }

        private void gvrelationshp_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvrelationshp_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //btnsizewiseqty

            if (e.ColumnIndex == gvrelationshp.Columns["btnsizewiseqty"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                if (_ISCHECK == 0)
                {
                    Int32 _emtid = 0;
                    _emtid = Convert.ToInt32(gvrelationshp["emtid", e.RowIndex].Value.ToString());

                    string _stylename = string.Empty;
                    _stylename = (gvrelationshp["stylename", e.RowIndex].Value.ToString());

                    string _pono = string.Empty;
                    _pono = (gvrelationshp["pono", e.RowIndex].Value.ToString());

                    getdetailsbyemtid(_emtid);
                    pnlsize.Visible = true;
                    lblemtid.Text = _emtid.ToString();
                    lbllinecode.Text = _stylename.Trim().ToString();
                    lblpono.Text = _pono.ToString();

                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dtbasic = new DataTable();
                    dtbasic = balacc.getdetailsbyemtid("getdetailsbyemtid_BASIC", _emtid);
                    if (dtbasic.Rows.Count > 0)
                    {
                        TXTGMTVALUE.Text = dtbasic.Rows[0]["gmtvalue"].ToString();
                        TXTPCS.Text = dtbasic.Rows[0]["invoiceqty"].ToString();
                        TXTTTLPACKQTY.Text = dtbasic.Rows[0]["totalpackqty"].ToString();
                        TXTDIFFERENCE.Text = "0";
                        TXTTOTALAMT.Text = dtbasic.Rows[0]["TOTAL AMT"].ToString();
                    }
                }
                else
                {
                    Int32 _emtid = 0;
                    _emtid = Convert.ToInt32(gvrelationshp["emtid", e.RowIndex].Value.ToString());

                    string _stylename = string.Empty;
                    _stylename = (gvrelationshp["stylename", e.RowIndex].Value.ToString());

                    string _pono = string.Empty;
                    _pono = (gvrelationshp["pono", e.RowIndex].Value.ToString());

                    string _COLOR = string.Empty;
                    _COLOR = (gvrelationshp["COLOR", e.RowIndex].Value.ToString());

                   // getdetailsbyemtid(_emtid);
                    pnlsize.Visible = true;
                    lblemtid.Text = _emtid.ToString();
                    lbllinecode.Text = _stylename.Trim().ToString();
                    lblpono.Text = _pono.ToString();

                    //bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    //DataTable dtbasic = new DataTable();
                    //dtbasic = balacc.getdetailsbyemtid("getdetailsbyemtid_BASIC", _emtid);
                    //if (dtbasic.Rows.Count > 0)
                    //{
                    //    TXTGMTVALUE.Text = dtbasic.Rows[0]["gmtvalue"].ToString();
                    //    TXTPCS.Text = dtbasic.Rows[0]["invoiceqty"].ToString();
                    //    TXTTTLPACKQTY.Text = dtbasic.Rows[0]["totalpackqty"].ToString();
                    //    TXTDIFFERENCE.Text = "0";
                    //    TXTTOTALAMT.Text = dtbasic.Rows[0]["TOTAL AMT"].ToString();
                    //}
                }
            }

        }

        private void getdetailsbyemtid(int _emtid)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getdetailsbyemtid("getdetailsbyemtid", _emtid);
            if (dt.Rows.Count > 0)
            {
                gvsizebreakdownlist.DataSource = dt;
                Common.gridcolor2(gvsizebreakdownlist);
            }

        }

        private void gvrelationshp_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvrelationshp.IsCurrentCellDirty)
            {
                gvrelationshp.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnviewreport_Click(object sender, EventArgs e)
        {
            //verfication list
            //UPDATEPACKQTYBYEMTITEMLIST
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            foreach (DataGridViewRow dr in gvsizebreakdownlist.Rows)
            {
                balacc.UPDATEPACKQTYBYEMTITEMLIST("UPDATEPACKQTYBYEMTITEMLIST", Convert.ToInt32(dr.Cells["qty"].Value.ToString()), TXTDIFFREMAR.Text.Trim().ToUpper(), Convert.ToInt32(TXTDIFFERENCE.Text), Common.Username1, Convert.ToInt32(dr.Cells["EMTITEMLIST"].Value.ToString()));
                balacc.UPDATEgmtvalue("UPDATEgmtvalue", Convert.ToDecimal(TXTGMTVALUE.Text), Convert.ToInt32(lblemtid.Text.Trim()));

            }
            lblemtid.Text = "0";
            lbllinecode.Text = "";
            lblpono.Text = "";

            TXTGMTVALUE.Text = "0";
            TXTPCS.Text = "0";
            TXTTTLPACKQTY.Text = "0";
            TXTDIFFERENCE.Text = "0";

            pnlsize.Visible = false;
            MessageBox.Show("PACKING LIST VERFICATION SUCCESSFULLY...!");
            BIND_INVOICE();
            getdetailsbyinvoiceno(ddlinvoiceno.SelectedValue.ToString());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlsize.Visible = false;
            lblemtid.Text = "0";
            lbllinecode.Text = "";
            lblpono.Text = "";

            TXTGMTVALUE.Text = "0";
            TXTPCS.Text = "0";
            TXTTTLPACKQTY.Text = "0";
            TXTDIFFERENCE.Text = "0";

        }

        private void gvsizebreakdownlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnprint_Click(object sender, EventArgs e)
        {

            System.Data.DataTable dtreport = new System.Data.DataTable();

            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt = new DataTable();

            dtreport = bal.getinvoicedetailsbyinvoiceno("accountverficationprint", ddlinvoiceno.Text.Trim());
            if (dtreport.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report_PONO_ACCOUNT("Copy of VERFICATIONFINALPACKINGLIST", "", dtreport, "L");
                r.Show();
            }
        }

        private void ddlinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getdetailsbyinvoiceno(ddlinvoiceno.Text.Trim());
            }
        }
    }
}
