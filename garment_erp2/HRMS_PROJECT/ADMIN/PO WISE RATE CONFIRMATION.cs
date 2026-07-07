using garment_erp2.App_Code;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.ADMIN
{
    public partial class PO_WISE_RATE_CONFIRMATION : Form
    {
        public PO_WISE_RATE_CONFIRMATION()
        {
            InitializeComponent();
        }
        public void BIND_SELECTEDPOOPERATIONLIST(Int32 _PONO)
        {
            bal_add_employee balemp = new bal_add_employee();
            BO_ADD_pcsrate objrate = new BO_ADD_pcsrate();
            DataTable dtlist = new DataTable();
            gvoperationwiserate.Columns.Clear();
            gvoperationwiserate.DataSource = dtlist;
            dtlist = balemp.Getoperationlistbypono("Getoperationlistbypono", _PONO);
            if (dtlist.Rows.Count > 0)
            {
                gvoperationwiserate.DataSource = dtlist;
                Common.gridcolor2(gvoperationwiserate);
                gvoperationwiserate.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvoperationwiserate.Columns[0].Visible = false;

                if (chkravisedrate.Checked == true)
                {
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    gvoperationwiserate.Columns.Add(btn);
                    btn.HeaderText = "Edit Mode";
                    btn.Text = "Click Me";
                    btn.Name = "btnview";
                    btn.Width = 90;
                    btn.UseColumnTextForButtonValue = true;



                }
            }


        }
        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                lblttlrate.Text = "Total : " + "0";
                bal_add_employee balemp = new bal_add_employee();
                DataTable dt = new DataTable();
                dt = balemp.gettotalcutqtybypono("gettotalcutqtybypono", Convert.ToInt32(txtpono.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    txtcutqty.Text = dt.Rows[0][0].ToString();

                    DataTable dt1 = new DataTable();
                    dt1 = balemp.gettotalcutqtybypono("getetnoandbrandnamebypono", Convert.ToInt32(txtpono.Text.Trim()));
                    if (dt1.Rows.Count > 0)
                    {
                        TXTETNO.Text = dt1.Rows[0][0].ToString();
                        LBLBRANDNAME.Text = dt1.Rows[0][1].ToString();
                    }
                    BIND_SELECTEDPOOPERATIONLIST(Convert.ToInt32(txtpono.Text.Trim()));
                    DataTable dtratesum = new DataTable();
                    dtratesum = balemp.gettotalcutqtybypono("getttlratebypono", Convert.ToInt32(txtpono.Text.Trim()));
                    if (dtratesum.Rows.Count > 0)
                    {
                        lblttlrate.Text = "Total : " + dtratesum.Rows[0][0].ToString();
                    }
                }
            }
        }

        private void btnupdaterate_Click(object sender, EventArgs e)
        {
            bal_add_employee balemp = new bal_add_employee();

            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Are You  Sure To Confirme Rate. ? ", "PO NO : " + txtpono.Text + " Rate Confirmation ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {


                foreach (DataGridViewRow dr in gvoperationwiserate.Rows)
                {
                    Int32 _productionid = Convert.ToInt32(dr.Cells["id"].Value.ToString());
                    Int32 _CP = Convert.ToInt32(dr.Cells["capacity"].Value.ToString());
                    balemp.REQUIREDAUTHORIZATIONNYAPPROVED("REQUIREDAUTHORIZATIONNYAPPROVED", Common.username1, _productionid);
                    
                }
                balemp.UpdateRateAndTtlamtbyponoOnly("UpdateRateAndTtlamtbyponoOnly", txtpono.Text.Trim());

                lblttlrate.Text = "Total : " + "0";
                DataTable dt = new DataTable();
                dt = balemp.gettotalcutqtybypono("gettotalcutqtybypono", Convert.ToInt32(txtpono.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    txtcutqty.Text = dt.Rows[0][0].ToString();

                    DataTable dt1 = new DataTable();
                    dt1 = balemp.gettotalcutqtybypono("getetnoandbrandnamebypono", Convert.ToInt32(txtpono.Text.Trim()));
                    if (dt1.Rows.Count > 0)
                    {
                        TXTETNO.Text = dt1.Rows[0][0].ToString();
                        LBLBRANDNAME.Text = dt1.Rows[0][1].ToString();
                    }
                    BIND_SELECTEDPOOPERATIONLIST(Convert.ToInt32(txtpono.Text.Trim()));
                    DataTable dtratesum = new DataTable();
                    dtratesum = balemp.gettotalcutqtybypono("getttlratebypono", Convert.ToInt32(txtpono.Text.Trim()));
                    if (dtratesum.Rows.Count > 0)
                    {
                        lblttlrate.Text = "Total : " + dtratesum.Rows[0][0].ToString();
                    }
                }
            }
        }

        private void PO_WISE_RATE_CONFIRMATION_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            txtpono.Focus();
            this.WindowState = FormWindowState.Maximized;
        }

        private void gvoperationwiserate_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvoperationwiserate_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (chkravisedrate.Checked == true)
            {
                if (e.ColumnIndex == gvoperationwiserate.Columns["btnview"].Index && e.RowIndex >= 0)
                {
                    //gvmerchbuyerenquirylist.DataSource = null;
                    DataTable dtreport = new DataTable();
                    bal_add_employee balemp = new bal_add_employee();
                    gvoperationwisesalary1.DataSource = dtreport;
                    DataTable dt = new DataTable();
                    dt = balemp.GetRatepowiseandoperationwise("GetRatepowiseandoperationwise", Convert.ToInt32(txtpono.Text.Trim()), Convert.ToInt32((gvoperationwiserate["opno", e.RowIndex].Value.ToString())));

                    if (dt.Rows.Count > 0)
                    {
                        dtreport = balemp.GetRatepowiseandoperationwise("getdetailsbyponoandopno", Convert.ToInt32(txtpono.Text.Trim()), Convert.ToInt32((gvoperationwiserate["opno", e.RowIndex].Value.ToString())));

                        TXTOPNO_EDIT.Text = Convert.ToString((gvoperationwiserate["opno", e.RowIndex].Value.ToString()));
                        TXTRATE_EDIT.Text = "0"; TXTRATE_EDIT.Focus();
                        pnledit_transaction.Visible = true;
                        gvoperationwisesalary1.DataSource = dtreport;
                        Common.gridcolor2(gvoperationwisesalary1);
                    }
                }
            }


        }

        private void chkravisedrate_CheckedChanged(object sender, EventArgs e)
        {
            BIND_SELECTEDPOOPERATIONLIST(Convert.ToInt32(txtpono.Text.Trim()));
        }

        private void btnexit_edit_Click(object sender, EventArgs e)
        {
            pnledit_transaction.Visible = false;
            TXTRATE_EDIT.Text = "0";
            TXTOPNO_EDIT.Text = "0";
            checkBox1.Checked = false;
        }

        private void btntrasaction_edit_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do You Want To Revised  Rate....???", "UPDATE RATE RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                bal_add_employee balemp = new bal_add_employee();

                balemp.Updateoperationlistbypono1("Updateoperationlistbypono1", Convert.ToDecimal(TXTRATE_EDIT.Text.Trim()), Convert.ToInt32(TXTOPNO_EDIT.Text.Trim()), Convert.ToInt32(txtpono.Text.Trim()));

                if (checkBox1.Checked == true)
                {
                    foreach (DataGridViewRow dr in gvoperationwisesalary1.Rows)
                    {

                        BO_ADD_pcsrate objSalary = new BO_ADD_pcsrate();

                        objSalary.Opno = Convert.ToInt32(TXTOPNO_EDIT.Text.Trim());
                        objSalary.Totalamt = Convert.ToDecimal(TXTRATE_EDIT.Text.Trim()) * Convert.ToInt32(Convert.ToInt32(dr.Cells["qty"].Value.ToString()));
                        objSalary.Lastupdatedate = DateTime.Now;
                        objSalary.Rate = Convert.ToDecimal(TXTRATE_EDIT.Text.Trim());
                        objSalary.Transactionid = Convert.ToInt32(Convert.ToInt32(dr.Cells["id"].Value.ToString()));

                        try
                        {
                            balemp.updatetrasactiondetailsbyid("updatetrasactiondetailsbyid", objSalary);
                        }
                        catch (Exception exp) { MessageBox.Show(exp.Message); }

                        // balemp.REQUIREDAUTHORIZATIONNYAPPROVED("REQUIREDAUTHORIZATIONNYAPPROVED", Common.username1, _productionid);

                    }

                }
                MessageBox.Show("Data Update Successfully");
            }
            pnledit_transaction.Visible = false;
            TXTRATE_EDIT.Text = "0";
            TXTOPNO_EDIT.Text = "0";
            checkBox1.Checked = false;
            BIND_SELECTEDPOOPERATIONLIST(Convert.ToInt32(txtpono.Text.Trim()));
        }

        private void gvoperationwisesalary1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void chkmoreoperation_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmoreoperation.Checked == true)
            { pnlmoreoperation.Visible = true; getcommentmoreoperationreason(); }
            else if (chkmoreoperation.Checked == false)
            { pnlmoreoperation.Visible = false; txtcomment.Text = ""; }
        }

        public void getcommentmoreoperationreason()
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            List<string> ls = new List<string>();
            txtcomment.Text = "";
            var getcomment = (from x in context.productionpcsratesalaryhistrylists
                              where x.pono == Convert.ToInt32(txtpono.Text.Trim())
                              orderby x.id descending
                              select x).ToList();
            if (getcomment.Count() > 0)
            {
                for (int j = 0; j < getcomment.Count(); j++)
                {

                    _commentlist = "**************************************\n";
                    _commentlist += getcomment[j].commentlist;
                    _commentlist += "\n*************************************";
                    ls.Add(_commentlist);
                }
            }
            for (int j1 = 0; j1 < ls.Count(); j1++)
            {
                txtcomment.Text += ls[j1].ToString();
            }
        }

        private void btnmoreoperation_Click(object sender, EventArgs e)
        {
            bal_add_employee balemp = new bal_add_employee();
            if (gvoperationwiserate.SelectedRows.Count > 0)
            {
                if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Are You  Sure To Confirme Rate base on Selected Row. ? ", "PO NO : " + txtpono.Text + " Rate Confirmation ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    for (int k = 0; k < gvoperationwiserate.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvoperationwiserate.SelectedRows[k].Index;

                        Int32 _productionid = Convert.ToInt32(gvoperationwiserate.Rows[selectedIndex].Cells["id"].Value.ToString());
                        Int32 _CP = Convert.ToInt32(gvoperationwiserate.Rows[selectedIndex].Cells["capacity"].Value.ToString());

                        Int32 _Opno = Convert.ToInt32(gvoperationwiserate.Rows[selectedIndex].Cells["opno"].Value.ToString()); 
                        balemp.REQUIREDAUTHORIZATIONNYAPPROVED("REQUIREDAUTHORIZATIONNYAPPROVED", Common.username1, _productionid);
                        balemp.UpdateRateAndTtlamtbyponoAndOpnoOnly("UpdateRateAndTtlamtbyponoOnly", txtpono.Text.Trim(),_Opno);    
                    }
                }
            }
            else { MessageBox.Show("PLEASE SELECT  ROW .."); }
            lblttlrate.Text = "Total : " + "0";
            DataTable dt = new DataTable();
            dt = balemp.gettotalcutqtybypono("gettotalcutqtybypono", Convert.ToInt32(txtpono.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                txtcutqty.Text = dt.Rows[0][0].ToString();

                DataTable dt1 = new DataTable();
                dt1 = balemp.gettotalcutqtybypono("getetnoandbrandnamebypono", Convert.ToInt32(txtpono.Text.Trim()));
                if (dt1.Rows.Count > 0)
                {
                    TXTETNO.Text = dt1.Rows[0][0].ToString();
                    LBLBRANDNAME.Text = dt1.Rows[0][1].ToString();
                }
                BIND_SELECTEDPOOPERATIONLIST(Convert.ToInt32(txtpono.Text.Trim()));
                DataTable dtratesum = new DataTable();
                dtratesum = balemp.gettotalcutqtybypono("getttlratebypono", Convert.ToInt32(txtpono.Text.Trim()));
                if (dtratesum.Rows.Count > 0)
                {
                    lblttlrate.Text = "Total : " + dtratesum.Rows[0][0].ToString();
                }
            }
        }
        public void deleteselectedrow()
        {
            erpdbDataContext context = new erpdbDataContext();
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want DELETE SELECTED ROW'S . ?", "DELETE RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (gvoperationwiserate.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvoperationwiserate.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvoperationwiserate.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(gvoperationwiserate.Rows[selectedIndex].Cells[0].Value.ToString());
                        //string  sql = "DELETE FROM Table1 WHERE RowID = @RowID";
                        bal_add_employee balemp = new bal_add_employee();
                        DataTable dt = new DataTable();

                        balemp.DELETERATEOPERATIONBYID("DELETERATEOPERATIONBYID", rowID);

                    }
                    MessageBox.Show("selected row deleted from list");
                    //button11.PerformClick();
                }
            }
        }
        private void gvoperationwiserate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Modifiers == System.Windows.Forms.Keys.Control)
            {
                switch (e.KeyCode)
                {
                    case System.Windows.Forms.Keys.D:
                        deleteselectedrow();
                        getpodetails();
                        break;

                }
            }

        }

        private void getpodetails()
        {
            bal_add_employee balemp = new bal_add_employee();
            lblttlrate.Text = "Total : " + "0";
            DataTable dt = new DataTable();
            dt = balemp.gettotalcutqtybypono("gettotalcutqtybypono", Convert.ToInt32(txtpono.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                txtcutqty.Text = dt.Rows[0][0].ToString();

                DataTable dt1 = new DataTable();
                dt1 = balemp.gettotalcutqtybypono("getetnoandbrandnamebypono", Convert.ToInt32(txtpono.Text.Trim()));
                if (dt1.Rows.Count > 0)
                {
                    TXTETNO.Text = dt1.Rows[0][0].ToString();
                    LBLBRANDNAME.Text = dt1.Rows[0][1].ToString();
                }
                BIND_SELECTEDPOOPERATIONLIST(Convert.ToInt32(txtpono.Text.Trim()));
                DataTable dtratesum = new DataTable();
                dtratesum = balemp.gettotalcutqtybypono("getttlratebypono", Convert.ToInt32(txtpono.Text.Trim()));
                if (dtratesum.Rows.Count > 0)
                {
                    lblttlrate.Text = "Total : " + dtratesum.Rows[0][0].ToString();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //PNLSAMPLEaPPROVAL.Visible = false;
        }

        private void btnRdySmple_Click(object sender, EventArgs e)
        {
            //GVSampleApproval.Columns.Clear();
            //PNLSAMPLEaPPROVAL.Visible = true;
            //GVSampleApproval.DataSource = null;
            //bal_add_employee balemp = new bal_add_employee();
            //DataTable dt = new DataTable();
            //BO_ADD_pcsrate objSalary = new BO_ADD_pcsrate();
            //if (txtpono.Text != "")
            //{
            //    dt = balemp.GetSampleCapacityListbypono("GetSampleCapacityListbypono", Convert.ToInt32(txtpono.Text.Trim()));
            //    if (dt.Rows.Count > 0)
            //    {
            //        GVSampleApproval.DataSource = dt;
            //        Common.gridcolor2(GVSampleApproval);

            //        DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            //        GVSampleApproval.Columns.Add(btn);
            //        btn.HeaderText = "UPDATE";
            //        btn.Text = "UPDATE";
            //        btn.Name = "btnUPdateCp";
            //        btn.Width = 90;
            //        btn.UseColumnTextForButtonValue = true;

            //        PNLSAMPLEaPPROVAL.BringToFront();
            //    }
            //}
        }

        private void GVSampleApproval_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVSampleApproval_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == GVSampleApproval.Columns["btnUPdateCp"].Index && e.RowIndex >= 0)
            //{
            //    Int32 _ID = 0;
            //    _ID = Convert.ToInt32((GVSampleApproval["id", e.RowIndex].Value.ToString()));

            //    Int32 _Cp = 0;
            //    _Cp = Convert.ToInt32((GVSampleApproval["capacity", e.RowIndex].Value.ToString()));

            //    bal_add_employee balemp = new bal_add_employee();
            //    balemp.UPdateSampleApproval("UPdateSampleApproval", _ID, _Cp, Common.username);
            //    MessageBox.Show("Data updated Sucessfully..!");
            //    btnRdySmple.PerformClick();

            //}
        }

        private void btnSampleApproval_Click(object sender, EventArgs e)
        {

        }

        private void btnSampleapproval_Click_1(object sender, EventArgs e)
        {
            bal_add_employee balemp = new bal_add_employee();

            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Are You  Sure To Confirme Sample Approval Capacity. ? ", "PO NO : " + txtpono.Text + " Sample Capacity Confirmation ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {


                foreach (DataGridViewRow dr in gvoperationwiserate.Rows)
                {
                    Int32 _productionid = Convert.ToInt32(dr.Cells["id"].Value.ToString());
                    Int32 _CP = Convert.ToInt32(dr.Cells["capacity"].Value.ToString());
                    balemp.REQUIREDAUTHORIZATIONNYAPPROVED1("REQUIREDAUTHORIZATIONNYAPPROVED1", Common.username1, _productionid, _CP);
                    
                }

            }
        }


    }
}
