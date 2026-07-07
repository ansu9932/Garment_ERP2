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
    public partial class emtinword : Form
    {
        Int32 _cnt = 0;
        public Int32 _INVOICENO = 0;
        public emtinword()
        {
            InitializeComponent();
        }
        private void getdetailsbyinvoiceno(string invoiceno)
        {
            _cnt = 0;
            gvrelationshp.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getdetailsbyinvoiceno1("GETINVOICEDETAILSBYINVOICENO111", Convert.ToInt32(invoiceno.Trim()));
            gvrelationshp.DataSource = dt;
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
        private void ddlinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getdetailsbyinvoiceno(ddlinvoiceno.Text.Trim());
            }
        }

        private void gvrelationshp_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvrelationshp_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvrelationshp.IsCurrentCellDirty)
            {
                gvrelationshp.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvrelationshp_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //btnsizewiseqty
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dtcheckstyleorderitemid = new DataTable();

            if (e.ColumnIndex == gvrelationshp.Columns["btnsizewiseqty"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;

                Int32 _styleorderitemid = Convert.ToInt32(gvrelationshp["STYLEORDERITEMID", e.RowIndex].Value.ToString());
                dtcheckstyleorderitemid = balacc.getdetailsbyemtid_BASIC1("checkdetailsbystyleorderitemid", _styleorderitemid);


                if (dtcheckstyleorderitemid.Rows.Count == 0)
                {

                    Int32 _emtid = 0;
                    //_emtid = Convert.ToInt32(gvrelationshp["emtid", e.RowIndex].Value.ToString());
                    string _stylename = string.Empty;

                    _stylename = (gvrelationshp["stylename", e.RowIndex].Value.ToString());

                    string _pono = string.Empty;
                    _pono = (gvrelationshp["pono", e.RowIndex].Value.ToString());

                    //string _COLOR = string.Empty;
                    //_COLOR = (gvrelationshp["COLOR", e.RowIndex].Value.ToString());
                    //LCOLOR.Text = _COLOR.ToUpper();

                    getviewsizeqtybyid(Convert.ToInt32(ddlinvoiceno.Text.Trim()), Convert.ToInt32((gvrelationshp["STYLEORDERITEMID", e.RowIndex].Value.ToString())));
                    pnlsize.Visible = true;
                    lblemtid.Text = _emtid.ToString();
                    lbllinecode.Text = _stylename.Trim().ToString();
                    lblpono.Text = _pono.ToString();

                    balacc = new bal_add_accountinvoice();
                    DataTable dtbasic = new DataTable();
                    dtbasic = balacc.getdetailsbyemtid("getdetailsbyemtid_BASIC", _emtid);
                    if (dtbasic.Rows.Count > 0)
                    {
                        TXTPCS.Text = dtbasic.Rows[0]["invoiceqty"].ToString();
                        TXTTTLPACKQTY.Text = dtbasic.Rows[0]["totalpackqty"].ToString();
                        txtgarmentvalue.Text = dtbasic.Rows[0]["gmtvalue"].ToString();
                        TXTTOTALAMT.Text = dtbasic.Rows[0]["TOTAL AMT"].ToString();
                    }
                    else
                    {
                        if (dtbasic.Rows.Count > 0)
                        {
                            dtbasic = balacc.getdetailsbyemtid_BASIC1("getdetailsbyemtid_BASIC1", _styleorderitemid);

                            TXTPCS.Text = dtbasic.Rows[0]["invoiceqty"].ToString();
                            TXTTTLPACKQTY.Text = dtbasic.Rows[0]["totalpackqty"].ToString();
                            txtgarmentvalue.Text = dtbasic.Rows[0]["gmtvalue"].ToString();
                            TXTTOTALAMT.Text = dtbasic.Rows[0]["TOTAL AMT"].ToString();
                        }
                    }

                }

                else
                {
                    MessageBox.Show("SELECTED DROP ALREADY UPLOADED , PLEASE CHECK STOCK DETAILS ....", "ALTER MESSG", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
        }
        private void getviewsizeqtybyid(int INVOICENO, Int32 _ID)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getdetailsbyemtid1("getviewsizeqtybyid", INVOICENO, _ID);
            if (dt.Rows.Count > 0)
            {
                gvsizebreakdownlist.DataSource = dt;
                Common.gridcolor2(gvsizebreakdownlist);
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

        private void ddlinvoiceno_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlsize.Visible = false;
            CLEAR();
        }

        private void btnviewreport_Click(object sender, EventArgs e)
        {
            //verfication list
            //UPDATEPACKQTYBYEMTITEMLIST


            if (_cnt == 1)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                foreach (DataGridViewRow dr in gvsizebreakdownlist.Rows)
                {
                    balacc.UPDATEPACKQTYBYEMTITEMLIST1("UPDATEPACKQTYBYEMTITEMLIST1", Convert.ToInt32(dr.Cells["qty"].Value.ToString()), TXTEMAILPROOF.Text.Trim().ToUpper(), Convert.ToInt32(0), Common.Username1, Convert.ToInt32(dr.Cells["EMTITEMLIST"].Value.ToString()), TXTEMAILPROOF.Text.Trim().ToUpper(), Convert.ToInt32(TXTTTLPACKQTY.Text.Trim()));
                    //balacc.UPDATEgmtvalue("UPDATEgmtvalue", Convert.ToDecimal(TXTGMTVALUE.Text), Convert.ToInt32(lblemtid.Text.Trim()));

                }
                lblemtid.Text = "0";
                lbllinecode.Text = "";
                lblpono.Text = "";

                TXTPCS.Text = "0";
                TXTTTLPACKQTY.Text = "0";

                pnlsize.Visible = false;
                MessageBox.Show("PACKING LIST EMT INWORD  SUCCESSFULLY...!");
                BIND_INVOICE();
                CLEAR();
                getdetailsbyinvoiceno(ddlinvoiceno.Text.Trim());


            }
            else
            {

                //
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                Int32 _tempshiftqty = 0;



                if (gvsizebreakdownlist.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvsizebreakdownlist.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvsizebreakdownlist.SelectedRows[k].Index;

                        Int32 _PARTYCUTTINGID = 0;
                        _PARTYCUTTINGID = Convert.ToInt32(gvsizebreakdownlist["PARTYCUTTINGID", selectedIndex].Value.ToString());
                        Int32 _qty = 0;
                        _qty = Convert.ToInt32(gvsizebreakdownlist["QTY", selectedIndex].Value.ToString());
                        string _waist = gvsizebreakdownlist["waist", selectedIndex].Value.ToString();
                        string _inseam = gvsizebreakdownlist["inseam", selectedIndex].Value.ToString();


                        context = new garment_erp2.App_Code.erpdbDataContext();
                        App_Code.emtitemliststockdetail ITEM = new garment_erp2.App_Code.emtitemliststockdetail()
                        {
                            datetime = DateTime.Now,
                            emtid = 0,
                            inseam = _inseam.Trim(),
                            isactive = true,
                            partywisecuttingid = _PARTYCUTTINGID,
                            regid = Common.UserID,
                            size = gvsizebreakdownlist["size", selectedIndex].Value.ToString(),
                            sizeqty = _qty,
                            balsizeqty = _qty,
                            emtindate = Convert.ToDateTime(Convert.ToDateTime(dateTimePicker1.Text.Trim()).ToString("dd/MMM/yyyy")),
                            wid = 0,
                            color = gvsizebreakdownlist["COLOR", selectedIndex].Value.ToString(), //gvpackedqtylist["UPDATEEMTSTOCKQTY", selectedIndex].Value.ToString(),
                            pono = gvsizebreakdownlist["PONO", selectedIndex].Value.ToString(),
                            waist = _waist.Trim(),
                            noofpackqty = Convert.ToInt32(TXTTTLPACKQTY.Text),
                            ratioqty = Convert.ToInt32(Convert.ToInt32(TXTPERPACKQTY.Text) * Convert.ToInt32(TXTTTLPACKQTY.Text)),
                            perpackqty = Convert.ToInt32(TXTPERPACKQTY.Text),
                            serviceproviderid = 1,
                            INVOICENO1 = Convert.ToInt32(ddlinvoiceno.Text.Trim()),
                            invoiceqty = Convert.ToInt32(gvsizebreakdownlist["DeleverQTY", selectedIndex].Value.ToString()),
                            isemt = true,
                            styleorderitemid = Convert.ToInt32(gvsizebreakdownlist["STYLEORDERITEMID", selectedIndex].Value.ToString()),

                        };
                        context.emtitemliststockdetails.InsertOnSubmit(ITEM);
                        context.SubmitChanges();

                    }


                    dt = new DataTable();
                    DataTable dt1 = new DataTable();
                    DataTable dt2 = new DataTable();
                    BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                    DataTable dtgmt = new DataTable();
                    Int32 _poid = 0;
                    decimal _gmtvalue = decimal.Zero;
                    dtgmt = balmaster.getgmtvaluebyponoandcolor("packedqtybyponoandmarkerid", lblpono.Text.Trim(), LCOLOR.Text.Trim());
                    if (dtgmt.Rows.Count > 0)
                    {
                        _poid = Convert.ToInt32(dtgmt.Rows[0]["poid"].ToString());
                        _gmtvalue = Convert.ToDecimal(dtgmt.Rows[0]["garmentvalue"].ToString());
                    }

                    context = new garment_erp2.App_Code.erpdbDataContext();
                    App_Code.emtstockdetail stock = new garment_erp2.App_Code.emtstockdetail()
                    {
                        datetime = DateTime.Now,
                        emaildetails = TXTEMAILPROOF.Text.Trim().ToUpper(),
                        isactive = true,
                        regid = Common.UserID,
                        status = "closed",
                        totalqty = 0,
                        stylename = lbllinecode.Text.Trim(),
                        issuedqty = 0,
                        totalcarton = 0,
                        taskid_in = 1,
                        taskid_out = 2,
                        taskstoregechart = 3,
                        ratioqty = Convert.ToInt32(Convert.ToInt32(TXTPERPACKQTY.Text) * Convert.ToInt32(TXTTTLPACKQTY.Text)),
                        totalpackqty = Convert.ToInt32(TXTTTLPACKQTY.Text),
                        unitpackqty = Convert.ToInt32(TXTPERPACKQTY.Text),
                        emtdate = Convert.ToDateTime(dateTimePicker1.Text).ToString("dd/MMM/yyyy"),
                        gmtvalue = _gmtvalue,

                    };
                    context.emtstockdetails.InsertOnSubmit(stock);
                    context.SubmitChanges();
                    if (stock.emtid > 0)
                    {
                        dt = balmaster.updateemtitemlist("updateemtitemlist", stock.emtid, Common.UserID);
                        dt1 = balmaster.updateemtitemlist("getemtitemlist", stock.emtid, Common.UserID);

                        if (dt1.Rows.Count > 0)
                        {
                            //updatetotalqtybyemtid
                            dt2 = balmaster.updatetotalqtybyemtid("updatetotalqtybyemtid", stock.emtid, Common.UserID, Convert.ToInt32(dt1.Rows[0][0].ToString()));

                        }
                    }
                    MessageBox.Show("PACKING LIST EMT INWORD  SUCCESSFULLY...!");
                    CLEAR();
                }
                else { MessageBox.Show("Please Select Row List"); gvsizebreakdownlist.Focus(); }
                pnlsize.Visible = false;
            }
        }

        public void CLEAR()
        {
            TXTEMAILPROOF.Text = "";
            TXTTOTALAMT.Text = "0";
            TXTTTLPACKQTY.Text = "0";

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

        private void emtinword_Load(object sender, EventArgs e)
        {
            BIND_INVOICE();
            CLEAR();
            if (_INVOICENO > 0)
            {
                ddlinvoiceno.Text = _INVOICENO.ToString();
                getdetailsbyinvoiceno(ddlinvoiceno.Text.Trim().ToString());
            }

        }

    }
}
