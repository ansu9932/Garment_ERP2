using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace garment_erp2.fabric
{
    public partial class BULK_PROCESS : Form
    {
        Int32 _lpono_master = 0;
        public BULK_PROCESS()
        {
            InitializeComponent();
        }
        
        private void BULK_PROCESS_Load(object sender, EventArgs e)
        {
            GETBULKLISTBYOPEN_labdisponly();
            getfabriclistopen_bulkapproval();
        }

        private void getfabriclistopen_bulkapproval()
        {
            BAL_Add_Febric BALFAB = new BAL_Add_Febric();

            DataTable dt = new DataTable();
            dt = null;
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt2 = null;
            dt3 = null;
            GVBULKFBAPPROVAL.DataSource = null;
            //dt = bal.Getsubcategorynamebyid("fabricpurchaseorderbylpono", _lpono);
            dt = BALFAB.GETBULKLISTBYOPEN("GETBULKLISTBYOPEN_bulkfabric");


            if (dt != null && dt.Rows.Count > 0)
            {
                GVBULKFBAPPROVAL.DataSource = dt;
                GVBULKFBAPPROVAL.Columns["LPOITEMID"].Visible = false;
                Common.gridcolor1(gvlabdispsapproval);

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                GVBULKFBAPPROVAL.Columns.Add(btn1);
                btn1.HeaderText = "Histry";
                btn1.Text = "Click Me";
                btn1.Name = "btnhistry";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;
                

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                GVBULKFBAPPROVAL.Columns.Add(btn);
                btn.HeaderText = "Send To Merch";
                btn.Text = "Click Me";
                btn.Name = "btnview";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;


            }
        }

        private void GETBULKLISTBYOPEN_labdisponly()
        {
            BAL_Add_Febric BALFAB = new BAL_Add_Febric();

            DataTable dt = new DataTable();
            dt = null;
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt2 = null;
            dt3 = null;
            gvlabdispsapproval.DataSource = null; 
            
            //dt = bal.Getsubcategorynamebyid("fabricpurchaseorderbylpono", _lpono);
            dt = BALFAB.GETBULKLISTBYOPEN("GETBULKLISTBYOPEN_labdisponly");


            if (dt != null && dt.Rows.Count > 0)
            {
                gvlabdispsapproval.DataSource = dt;
                gvlabdispsapproval.Columns["LPOITEMID"].Visible = false;
                Common.gridcolor1(gvlabdispsapproval);

                
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvlabdispsapproval.Columns.Add(btn);
                btn.HeaderText = "Send To Merch";
                btn.Text = "Click Me";
                btn.Name = "btnview";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;


            }
        }
        public void alldata(Int32 _lpono)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            GVBULKFBAPPROVAL.DataSource = dt;

            dt = bal.getbookinglistbyid("getdetailsbulkprocebylponumber", _lpono);
            if (dt.Rows.Count > 0)
            {
                GVBULKFBAPPROVAL.DataSource = dt;
                Common.gridcolor1(GVBULKFBAPPROVAL);

            }

        }
        private void btnsearchlpono_Click(object sender, EventArgs e)
        {
            if (txtsearchlpono.Text != "")
            {
                bind_purchaseorder1(Convert.ToInt32(txtsearchlpono.Text));
                alldata(Convert.ToInt32(txtsearchlpono.Text));
            }
        }
        public void bind_purchaseorder1(Int32 _lpono)
        {


            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt2 = null;
            dt3 = null;
            gvlabdispsapproval.DataSource = null;
            //dt = bal.Getsubcategorynamebyid("fabricpurchaseorderbylpono", _lpono);
            dt = bal.getbookinglistbyid("fabricpurchaseorderbylpono_NEW", _lpono);

            if (dt.Rows.Count <= 0) { dt = bal.Getsubcategorynamebyid2("fabricpurchaseorderbylpono", _lpono); }


            if (dt != null && dt.Rows.Count > 0)
            {
                gvlabdispsapproval.DataSource = dt;
                gvlabdispsapproval.Columns["LPOITEMID"].Visible = false;
                Common.gridcolor1(gvlabdispsapproval);

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                GVBULKFBAPPROVAL.Columns.Add(btn1);
                btn1.HeaderText = "Histry";
                btn1.Text = "Click Me";
                btn1.Name = "btnhistry";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;
                


                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvlabdispsapproval.Columns.Add(btn);
                btn.HeaderText = "Send To Merch";
                btn.Text = "Click Me";
                btn.Name = "btnview";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;


            }
        }

        private void txtsearchlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_purchaseorder1(Convert.ToInt32(txtsearchlpono.Text));
            }
        }
        private bool Validation_BULKPROCESS()
        {
            bool flag = false;

            try
            {

                if (txtcomment.Text.ToString().Trim() == "" || txtcomment.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("BLANK COMMENT/REMARK NOT ALLOWED !", "BLANK COMMENT", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtcomment.Focus();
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
        private bool Validation_BULKPROCESS1()
        {
            bool flag = false;

            try
            {

                if (txtcomment11.Text.ToString().Trim() == "" || txtcomment11.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("BLANK COMMENT/REMARK NOT ALLOWED !", "BLANK COMMENT", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtcomment11.Focus();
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

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (Validation_BULKPROCESS().Equals(true))
            {
                foreach (DataGridViewRow rw in gvlabdispsapproval.Rows)
                {

                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        _lpono_master = Convert.ToInt32(rw.Cells["lpono"].Value);
                        //App_Code.fabricbulkprocess b = new garment_erp2.App_Code.fabricbulkprocess()
                        //{
                        //    comment = txtcomment.Text.Trim().ToUpper(),
                        //    datetime = DateTime.Now,
                        //    status = ddlstatus.Text.Trim().ToUpper(),
                        //    lpoitemid = Convert.ToInt32(rw.Cells["lpoitemid"].Value),
                        //    lpono = Convert.ToInt32(rw.Cells["lpono"].Value),
                        //    swatchtype = ddlswatchtype.Text.Trim().ToUpper(),
                        //    username = Common.Username1,
                        //};
                        //context.fabricbulkprocesses.InsertOnSubmit(b);
                        //context.SubmitChanges();


                        BAL_Add_Febric balfab = new BAL_Add_Febric();
                        BO_Add_Fabric objfab = new BO_Add_Fabric();
                        objfab.Lpoitemid = Convert.ToInt32(rw.Cells["lpoitemid"].Value);
                        objfab.Labdipsexpecteddate = Convert.ToDateTime(dtplabdipsexpecteddate.Text.Trim());
                        //objfab.Bulkshipmentsmpledate = Convert.ToDateTime(dtpbulkshipmentdate.Text.Trim());
                        objfab.Isactive = true;
                        objfab.Username = Common.Username1;
                        objfab.Remark = txtcomment.Text.Trim().ToUpper();

                        try
                        {
                            //balfab.insert_fabricbulkprocess("insert_fabricbulkprocess", objfab);


                        }
                        catch (Exception exp)
                        { MessageBox.Show(exp.Message); }
                    }

                }
                MessageBox.Show("DATA ENTERED SUCCESSFULLY");
                txtcomment.Text = ""; txtsearchlpono.Text = "";
                alldata(Convert.ToInt32(_lpono_master));
                Clear_Grid_Check();

            }



        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvlabdispsapproval.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }

        private void gvfabricprocess_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvlabdispsapproval.IsCurrentCellDirty)
            {
                gvlabdispsapproval.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void ddlswatchtype_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtcomment_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvfabricprocess_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvlabdispsapproval.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataTable dtreport = new DataTable();
                BAL_Add_Febric balfb = new BAL_Add_Febric();
                dtreport = balfb.getbulkprocessbylpoitemid("getbulkprocessbylpoitemid", Convert.ToInt32((gvlabdispsapproval["lpoitemid", e.RowIndex].Value.ToString())));
                if (dtreport.Rows.Count > 0)
                {
                    GVBULKFBAPPROVAL.DataSource = dtreport;
                    Common.gridcolor2(GVBULKFBAPPROVAL);
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void button2_Click_2(object sender, EventArgs e)
        {

        }

        private void btnlabdips_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (Validation_BULKPROCESS().Equals(true))
            {
                foreach (DataGridViewRow rw in gvlabdispsapproval.Rows)
                {

                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        _lpono_master = Convert.ToInt32(rw.Cells["lpono"].Value);
                        
                        BAL_Add_Febric balfab = new BAL_Add_Febric();
                        try
                        {
                            balfab.insert_fabricbulkprocess("Insert_ApprovalProcessHistry", 1, Convert.ToInt32(rw.Cells["lpoitemid"].Value), Convert.ToDateTime(dtplabdipsexpecteddate.Text.Trim()).ToString("dd/MMM/yyyy"), Common.Username1, txtcomment.Text.Trim().ToUpper());

                        }
                        catch (Exception exp)
                        { MessageBox.Show(exp.Message); }
                    }

                }
                MessageBox.Show("DATA ENTERED SUCCESSFULLY");
                txtcomment.Text = ""; txtsearchlpono.Text = "";
                GETBULKLISTBYOPEN_labdisponly();
            
                //alldata(Convert.ToInt32(_lpono_master));
                //Clear_Grid_Check();
            }


        }

        private void btnbulkfabric_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (Validation_BULKPROCESS1().Equals(true))
            {
                foreach (DataGridViewRow rw in GVBULKFBAPPROVAL.Rows)
                {

                    //if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        _lpono_master = Convert.ToInt32(rw.Cells["lpono"].Value);
                        //App_Code.fabricbulkprocess b = new garment_erp2.App_Code.fabricbulkprocess()
                        //{
                        //    comment = txtcomment.Text.Trim().ToUpper(),
                        //    datetime = DateTime.Now,
                        //    status = ddlstatus.Text.Trim().ToUpper(),
                        //    lpoitemid = Convert.ToInt32(rw.Cells["lpoitemid"].Value),
                        //    lpono = Convert.ToInt32(rw.Cells["lpono"].Value),
                        //    swatchtype = ddlswatchtype.Text.Trim().ToUpper(),
                        //    username = Common.Username1,
                        //};
                        //context.fabricbulkprocesses.InsertOnSubmit(b);
                        //context.SubmitChanges();


                        BAL_Add_Febric balfab = new BAL_Add_Febric();
                        try
                        {
                            balfab.insert_fabricbulkprocess("Insert_ApprovalProcessHistry", 2, Convert.ToInt32(rw.Cells["lpoitemid"].Value), Convert.ToDateTime(dtpbulkshipmentsmple.Text.Trim()).ToString("dd/MMM/yyyy"), Common.Username1, txtcomment11.Text.Trim().ToUpper());

                        }
                        catch (Exception exp)
                        { MessageBox.Show(exp.Message); }
                    }

                }
                MessageBox.Show("DATA ENTERED SUCCESSFULLY");
                txtcomment11.Text = ""; txtsearchlpono.Text = "";
                getfabriclistopen_bulkapproval();
                //alldata(Convert.ToInt32(_lpono_master));
                //Clear_Grid_Check();
            }


        }

        private void GVBULKFBAPPROVAL_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVBULKFBAPPROVAL.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                if (Validation_BULKPROCESS1().Equals(true))
                {
                    foreach (DataGridViewRow rw in GVBULKFBAPPROVAL.Rows)
                    {
                        BAL_Add_Febric balfab = new BAL_Add_Febric();
                        try
                        {
                            balfab.insert_fabricbulkprocess("Insert_ApprovalProcessHistry1", 2, Convert.ToInt32(rw.Cells["lpoitemid"].Value), Convert.ToDateTime(DateTime.Now).ToString("dd/MMM/yyyy"), Common.Username1, txtcomment11.Text.Trim().ToUpper());

                        }
                        catch (Exception exp)
                        { MessageBox.Show(exp.Message); }
                    }
                    MessageBox.Show("DATA UPDATED SUCCESSFULLY");
                    txtcomment11.Text = ""; txtsearchlpono.Text = "";
                    getfabriclistopen_bulkapproval();
                    //alldata(Convert.ToInt32(_lpono_master));
                    //Clear_Grid_Check();
                }


            }

            if (e.ColumnIndex == GVBULKFBAPPROVAL.Columns["btnhistry"].Index && e.RowIndex >= 0)
            {
                MessageBox.Show("COMMING SOON");

            }

        }

        private void gvlabdispsapproval_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvlabdispsapproval_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvlabdispsapproval.IsCurrentCellDirty)
            {
                gvlabdispsapproval.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

    }
}
