using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.IMPORT_DEPT
{
    public partial class CREATE_IMPORTPLANNING : Form
    {
        public CREATE_IMPORTPLANNING()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //create row material planning
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to Create Planning Selected Record?", " IMPORT PLANNING Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    Int32 _lpoitemid = 0;
                    foreach (DataGridViewRow dr in gvrowmaterialplanning.Rows)
                    {
                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dr.Cells["lpoitemid"].Value.ToString());

                                var getdetails = (from x in context.fabricpurchaseitemorderlists
                                                  where x.lpoitemid == _lpoitemid
                                                  select x).ToList();
                                if (getdetails.Count() > 0)
                                {
                                    foreach (App_Code.fabricpurchaseitemorderlist fs in getdetails)
                                    {
                                        fs.isplanning = "TO BE PLANNING";
                                        fs.importid = 0;
                                        fs.datetime = DateTime.Now;
                                        fs.plannerregid = Common.UserID;
                                        context.SubmitChanges();
                                    }
                                }
                            }
                        }
                    }

                    MessageBox.Show("SELECTED ROW MATERIAL PLANNED DATA  SUCCESSFULLY", "PLANNING MODE RECORD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BIND_PLANNEDDATA();
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void BIND_PLANNEDDATA1()
        {
            DataTable dt = new DataTable();
            dt = null;
            dataGridView3.DataSource = dt;
            BAL_booking bal = new BAL_booking();
            dt = bal.GETPACKINGLIST("GETROWMATERIALLISTBYPLANNED1");
            if (dt.Rows.Count > 0)
            {
                dataGridView3.DataSource = dt;
                Common.gridcolor1(dataGridView3);
            }
        }
        private void BIND_PLANNEDDATA()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            gvrowmaterialplanned.DataSource = dt;
            dt = bal.GETPACKINGLIST("GETROWMATERIALLISTBYPLANNED");
            if (dt.Rows.Count > 0)
            {
                gvrowmaterialplanned.DataSource = dt;
                Common.gridcolor1(gvrowmaterialplanned);
            }
        }

        private void BTNLPONO_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            if (rbtfabric.Checked == true)
            {
                dt = bal.IU_bomlist1("onthewayfabriclist");
                if (dt.Rows.Count > 0)
                {
                    if (chkdate.Checked == true)
                    {
                        string from1 = Convert.ToDateTime(dateTimePicker1.Text).ToString("MM/dd/yyyy");
                        string to = Convert.ToDateTime(dateTimePicker2.Text).ToString("MM/dd/yyyy");

                        dt = bal.IU_bomlist_onthewayfabric("onthewayfabriclistbydate", from1, to);

                    }

                    if (CHKPORTOFDISCHARGE.Checked == true)
                    {
                        DataView dv = new DataView();
                        dv = dt.DefaultView;
                        dv.RowFilter = "PORTOFDISCHARGE= '" + ddlportofdischarge.Text.Trim().ToUpper() + "'";
                        dt = dv.ToTable();

                    }
                    if (CHKPORTOFLOADING.Checked == true)
                    {
                        DataView dv = new DataView();
                        dv = dt.DefaultView;
                        dv.RowFilter = "PORTOFLOADING= '" + ddlportofloading.Text.Trim().ToUpper() + "'";
                        dt = dv.ToTable();

                    }
                    if (checkBox2.Checked == true)
                    {
                        DataView dv = new DataView();
                        dv = dt.DefaultView;
                        dv.RowFilter = "priceoption= '" + ddlpriceoption1.Text.Trim().ToUpper() + "'";
                        dt = dv.ToTable();

                    }
                    gvrowmaterialplanning.DataSource = dt;
                    Common.gridcolor1(gvrowmaterialplanning);
                }
            }
            else
            {
                dt = bal.GetPACKINGLIST("gettrimslistmerchimportplan");
                if (dt.Rows.Count > 0)
                {
                    if (chkdate.Checked == true)
                    {
                        string from1 = Convert.ToDateTime(dateTimePicker1.Text).ToString("MM/dd/yyyy");
                        string to = Convert.ToDateTime(dateTimePicker2.Text).ToString("MM/dd/yyyy");

                        dt = bal.GETPACKINGLIST1("onthewaytrimslistbydate", from1, to);

                    }

                    if (CHKPORTOFDISCHARGE.Checked == true)
                    {
                        DataView dv = new DataView();
                        dv = dt.DefaultView;
                        dv.RowFilter = "PORTOFDISCHARGE= '" + ddlportofdischarge.Text.Trim().ToUpper() + "'";
                        dt = dv.ToTable();

                    }
                    if (CHKPORTOFLOADING.Checked == true)
                    {
                        DataView dv = new DataView();
                        dv = dt.DefaultView;
                        dv.RowFilter = "PORTOFLOADING= '" + ddlportofloading.Text.Trim().ToUpper() + "'";
                        dt = dv.ToTable();

                    }
                    if (checkBox2.Checked == true)
                    {
                        DataView dv = new DataView();
                        dv = dt.DefaultView;
                        dv.RowFilter = "priceoption= '" + ddlpriceoption1.Text.Trim().ToUpper() + "'";
                        dt = dv.ToTable();

                    }
                    gvrowmaterialplanning.DataSource = dt;
                    Common.gridcolor1(gvrowmaterialplanning);
                }

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvrowmaterialplanning.Rows)
            {
                dr.Cells[0].Value = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvrowmaterialplanning.Rows)
            {
                dr.Cells[0].Value = false;
            }
        }

        private void gvrowmaterialplanning_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvrowmaterialplanning.IsCurrentCellDirty)
            {
                gvrowmaterialplanning.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.createimportplanning cp = new garment_erp2.App_Code.createimportplanning()
            {
                billofloading = txtbillofloading.Text.Trim().ToUpper(),
                frtcompanyid = Convert.ToInt32(ddlcompanyname.SelectedValue.ToString()),
                datetime = DateTime.Now,
                containerno = txtcontainerno.Text.Trim().ToUpper(),
                currencyname = ddlcurrencyname.Text.Trim().ToUpper(),
                rate = Convert.ToDecimal(txtrate.Text),
                regid = Common.UserID,
                vslname = txtvslname.Text.Trim(),
                voyno = TXTVOYNO.Text.Trim(),
                planningintodate = Convert.ToDateTime(dptactualintodate.Text.Trim()),
                volumn = txtvolumns.Text.Trim().ToUpper(),
                shippingweigth = txtshippingweight.Text.Trim().ToUpper(),

            };
            context.createimportplannings.InsertOnSubmit(cp);
            context.SubmitChanges();
            if (cp.importid > 0)
            {
                DataTable dt = new DataTable();
                dt = null;
                BAL_booking bal = new BAL_booking();
                dt = bal.GETPACKINGLISTbyhitid("updateimportid", cp.importid);
                if (dt.Rows.Count > 0)
                {
                    dt = new DataTable();
                    dt = bal.GETPACKINGLISTbyhitid("updateimportid1", cp.importid);
                    BIND_PLANNEDDATA(); BIND_PLANNEDDATA1();
                    MessageBox.Show("PLANNED DATA SUCCESSFULLY UNDER " + cp.importid + " NUMBER ");

                }
            }
        }

        private void CREATE_IMPORTPLANNING_Load(object sender, EventArgs e)
        {
            Bind_Supplier();
            BIND_PORTOFLOADING();
            BIND_PORTOFDISCHARGE();
            BIND_PLANNEDDATA(); BIND_PLANNEDDATA1(); bind_currencyname();
        }
        private void bind_currencyname()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var query1 = (from x in context.currencydetails
                          select new
                          {
                              x.currencyid,
                              x.currencyname,
                          }).ToList();

            ddlcurrencyname.DataSource = query1;
            ddlcurrencyname.DisplayMember = "currencyname";
            ddlcurrencyname.ValueMember = "currencyid";
        }
        private void BIND_PORTOFDISCHARGE()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpklist("portofdischarge");

            ddlportofdischarge.DataSource = dt;
            ddlportofdischarge.DisplayMember = "portofdischarge";
            ddlportofdischarge.ValueMember = "portofdischarge";

        }

        private void BIND_PORTOFLOADING()
        {
            //bind_loadofport
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.GETPACKINGLIST("bind_loadofport");
            if (dt.Rows.Count > 0)
            {
                ddlportofloading.DataSource = dt;
                ddlportofloading.DisplayMember = "portofloading";
                ddlportofloading.ValueMember = "portofloading";

            }
        }

        private void Bind_Supplier()
        {

            BO_Add_Supplierdetail objsup = new BO_Add_Supplierdetail();
            BAL_Add_Supplierdetail balsup = new BAL_Add_Supplierdetail();
            DataTable dt = new DataTable();
            dt = balsup.selectall("selectall_IMPORT", objsup);

            if (dt.Rows.Count > 0)
            {
                ddlcompanyname.DataSource = dt;
                ddlcompanyname.DisplayMember = "suppliername";
                ddlcompanyname.ValueMember = "supplierid";
            }

        }

        private void dataGridView3_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvrowmaterialplanned_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void gvrowmaterialplanning_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void rbtfabric_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtfabric.Checked == true)
            {
                BIND_PORTOFLOADING();
                BIND_PORTOFDISCHARGE();
            }
            else if (rbttrims.Checked == true)
            {
                BIND_PORTOFLOADING_trims();
                BIND_PORTOFDISCHARGE_trims();
            }
        }

        private void BIND_PORTOFDISCHARGE_trims()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.GetPACKINGLIST("portofdischarge_trims");

            ddlportofdischarge.DataSource = dt;
            ddlportofdischarge.DisplayMember = "portofdischarge";
            ddlportofdischarge.ValueMember = "portofdischarge";


        }

        private void BIND_PORTOFLOADING_trims()
        {

        }

        private void Bind_Supplier_trims()
        {

        }

        private void rbttrims_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtfabric.Checked == true)
            {
                BIND_PORTOFLOADING();
                BIND_PORTOFDISCHARGE();
            }
            else if (rbttrims.Checked == true)
            {
                BIND_PORTOFLOADING_trims();
                BIND_PORTOFDISCHARGE_trims();
            }
        }

        private void dateTimePicker3_CloseUp(object sender, EventArgs e)
        {
            SEARCH_PLANNEDLIST();
        }

        private void SEARCH_PLANNEDLIST()
        {
            DataTable dt = new DataTable();
            dt = null;
            dataGridView3.DataSource = dt;
            BAL_booking bal = new BAL_booking();
            dt = bal.GETPACKINGLIST("GETROWMATERIALLISTBYPLANNED1BYPLANNEDDATEWISE", Convert.ToDateTime(dateTimePicker3.Text).ToString("dd/MMMM/yyyy"));
            if (dt.Rows.Count > 0)
            {
                dataGridView3.DataSource = dt;
                Common.gridcolor1(dataGridView3);
            }
        }
    }
}
