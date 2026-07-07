using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;
using garment_erp2.App_Code.BAL;
using garment_erp2.App_Code.BO;

namespace garment_erp2.IMPORT_DEPT
{
    public partial class ToBeArrivalGoods : Form
    {
        public ToBeArrivalGoods()
        {
            InitializeComponent();
        }

        private void ToBeArrivalGoods_Load(object sender, EventArgs e)
        {
            Bind_Supplier();
            GetGoodsImportPlanning();
        }

        private void GetGoodsImportPlanning()
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable(); gvfabricorder.DataSource = dt;

            dt = bal.GetGoodsImportPlanning("GetGoodsImportPlanning");
            if (dt.Rows.Count > 0)
            {
                gvfabricorder.DataSource = dt;
                Common.gridcolor2(gvfabricorder);
                gvfabricorder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvfabricorder.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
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
                ddlAgentName.DataSource = dt;
                ddlAgentName.DisplayMember = "suppliername";
                ddlAgentName.ValueMember = "supplierid";
            }

        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void gvfabricorder_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void pnlview_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnGenerateJOBID_Click(object sender, EventArgs e)
        {
            //Generate JOBID 

            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            BO_ADD_IMPORTCLEAR obj = new BO_ADD_IMPORTCLEAR();
            obj.AgentID = Convert.ToInt32(ddlAgentName.SelectedValue.ToString());
            obj.ContainerNo = txtContainerNo.Text.Trim().ToUpper();
            obj.ETA = Convert.ToDateTime(dtpETAdate.Text.Trim());
            obj.ContainerType = ddlconntainertype.Text.Trim().ToUpper();
            obj.ContainerVolumn = txtcontainervolumns.Text.Trim().ToUpper();
            obj.Charges = Convert.ToDecimal(txtCharges.Text.Trim());
            obj.Shipmode = ddlshipmode.Text.ToUpper();

            try
            {
                bal.Insert_GoodsImportPlanningJobCreaton("Insert_GoodsImportPlanningJobCreaton", obj);

                Int32 _JobID = 0;
                DataTable dt = new DataTable();
                dt = bal.GetGoodsImportPlanning("GETJOBIDTOP");
                if (dt.Rows.Count > 0)
                {
                    _JobID = Convert.ToInt32(dt.Rows[0][0].ToString());

                    Int32 _ID = 0;
                    foreach (DataGridViewRow dr in gvfabricorder.Rows)
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            _ID = Convert.ToInt32(dr.Cells["ID"].Value.ToString());
                            bal.UpdateJOBIDbyzero("UpdateJOBIDbyzero", _JobID, _ID);

                            DataTable getjobiddetails = new DataTable();
                            getjobiddetails = bal.GetImportCleardetailsbyJobID("Getdetailsjobidbase", _JobID);

                            for (int i = 0; i < getjobiddetails.Rows.Count; i++)
                            {
                                if (getjobiddetails.Rows[i]["rowmaterialcategoryname"].ToString().ToUpper() == "TRIMS_ROW_MATERIAL")
                                {
                                    Int32 _LPONO = 0;
                                    _LPONO = Convert.ToInt32(getjobiddetails.Rows[i]["LPONO"].ToString());

                                    bal.UpdateJOBIDbyETADATE("UpdateJOBIDbyETADATE_trimsonly", _LPONO.ToString(), Convert.ToDateTime(dtpETAdate.Text.Trim()));

                                }
                                if (getjobiddetails.Rows[i]["rowmaterialcategoryname"].ToString().ToUpper() == "FABRIC_ROW_MATERIAL")
                                {
                                    Int32 _LPONO = 0;
                                    _LPONO = Convert.ToInt32(getjobiddetails.Rows[i]["LPONO"].ToString());

                                    bal.UpdateJOBIDbyETADATE("UpdateJOBIDbyETADATE_Fabric", _LPONO.ToString(), Convert.ToDateTime(dtpETAdate.Text.Trim()));
                                }
                            }
                        }
                    }
                    pnlview.Visible = false;
                    txtContainerNo.Text = "";
                    txtcontainervolumns.Text = "";
                    Bind_Supplier(); GetGoodsImportPlanning();


                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);

            }


        }

        private void gvfabricorder_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvfabricorder.IsCurrentCellDirty)
            {
                gvfabricorder.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnClosed_Click(object sender, EventArgs e)
        {
            pnlview.Visible = false;
            txtContainerNo.Text = "";
            txtcontainervolumns.Text = "";
            Bind_Supplier();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int i = 0;
            foreach (DataGridViewRow dr in gvfabricorder.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    i++;
                }
            }
            if (i > 0)
            {
                pnlview.Visible = true;
            }
            else
            {
                MessageBox.Show("Please Select Row_Meterial To Generate JOB ID..");
                pnlview.Visible = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            garment_erp2.IMPORT_DEPT.IMPORT_CLEARANCE_MENUE G = new IMPORT_CLEARANCE_MENUE();
            G.Show(); this.Close();
        }

        private void btnAddAgent_Click(object sender, EventArgs e)
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();

            bal.insert_Agent("insert_Agent", Common.UserID, txtagentname.Text.Trim().ToUpper());
            Bind_Supplier();
            chkAddnew.Checked = false;
            pnlagent.Visible = false;
            txtagentname.Text = "";
        }

        private void chkAddnew_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAddnew.Checked == true)
            {
                pnlagent.Visible = true; txtagentname.Focus();
            }
            else if (chkAddnew.Checked == false)
            {
                pnlagent.Visible = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvfabricorder.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    Int32 _ID = 0;
                    _ID = Convert.ToInt32(dr.Cells["ID"].Value.ToString());
                    BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();

                    bal.UpdateJOBIDbyzero("UpdateShppingToIndiabyID", 0, _ID);

                }
            }
            Bind_Supplier(); GetGoodsImportPlanning();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvfabricorder.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    Int32 _ID = 0;
                    _ID = Convert.ToInt32(dr.Cells["ID"].Value.ToString());
                    BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();

                    bal.UpdateJOBIDbyzero("UpdateShppingToIndiabyIDcourier", 0, _ID);

                }
            }
            Bind_Supplier(); GetGoodsImportPlanning();

        }
    }
}
