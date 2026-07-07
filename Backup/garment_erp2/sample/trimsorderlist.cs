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
    public partial class trimsorderlist : Form
    {
        public trimsorderlist()
        {
            InitializeComponent();
        }

        private void gvtrims_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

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
        private void trimsorderlist_Load(object sender, EventArgs e)
        {

            //bind_itemname();
            bind_supplier();
            bind_priceoption();
            BIND_PORTOFDISCHARGE();
            bind_trimspending();
        }
        private void bind_trimspending()
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = bal.IU_fabricdetails3("bindtrims_pending_all1", Common.UserID);
            gvtrims.DataSource = null;
            if (dt.Rows.Count > 0)
            {
                gvtrims.DataSource = dt;
                gvtrims.Columns["bomitemid"].Visible = false;


                gvtrims.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                gvtrims.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                gvtrims.AllowUserToOrderColumns = true;


                gvtrims.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvtrims.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvtrims.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvtrims.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvtrims.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                gvtrims.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                gvtrims.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                this.gvtrims.GridColor = Color.Black;
                this.gvtrims.BorderStyle = BorderStyle.FixedSingle;
                this.gvtrims.CellBorderStyle =
                    DataGridViewCellBorderStyle.Single;
                this.gvtrims.RowHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;
                this.gvtrims.ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;

            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            //GENERATE TRIMS LPO NUMBER



        }

        private void btnlpono_Click(object sender, EventArgs e)
        {
            sample.trimspurchasenogenerated t = new trimspurchasenogenerated();
            t.StartPosition = FormStartPosition.CenterScreen;
            t.Show();

        }

        private void txtSupplierName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSupplierName_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                gvtrims.DataSource = null;
                dt = bal.IU_fabricdetails3("purchaseorderbyid", Convert.ToInt32(txtSupplierName.Text));
                if (dt.Rows.Count > 0)
                {
                    gvtrims.DataSource = dt;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Int32 _Oqty = 0;

            foreach (DataGridViewRow rw in gvtrims.Rows)
            {
                //_Oqty = _Oqty + Convert.ToInt32(rw.Cells.Rows[j]["orderqty"].ToString());
                rw.Cells[0].Value = true;
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private bool Validation_PurchaseOrder_Trims()
        {
            bool flag = false;

            try
            {

                if (ddlsuppliername.Text.ToString().Trim() == "" || ddlsuppliername.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Suppliername!"); ddlsuppliername.Focus();
                }
                else if (ddlportofdischarge.Text.ToString().Trim() == "" || ddlportofdischarge.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Portofdischarge!"); ddlportofdischarge.Focus();
                }
                else if (ddlpriceoption.Text.ToString().Trim() == "" || ddlpriceoption.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PriceOption!"); ddlpriceoption.Focus();
                }
                else if (ddlshipby.Text.ToString().Trim() == "" || ddlshipby.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required ShipBy!"); ddlshipby.Focus();
                }
                else if (txtremark.Text.ToString().Trim() == "" || txtremark.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Blank Remark can not be entered.", "Blank Remark Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtremark.Focus();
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

        private void btnsearch_Click_1(object sender, EventArgs e)
        {
            //generate lpono 
            string _stockstatus = "";
            if (radioButton1.Checked == true) { _stockstatus = radioButton1.Text; }
            else if (radioButton2.Checked == true) { _stockstatus = radioButton2.Text; }
            else if (radioButton3.Checked == true) { _stockstatus = radioButton3.Text; }

            if (Validation_PurchaseOrder_Trims().Equals(true))
            {
                erpdbDataContext context = new erpdbDataContext();
                trimsorderdetail o = new trimsorderdetail()
                {

                    //bookno = _bookno,
                    //bookno = _bookno.ToString(),
                    //bookno = txtotherreference.Text.ToString(),
                    //trimscuttofdate = _cuttofdate,

                    bookno = (txtSupplierName.Text),
                    trimscuttofdate = Convert.ToDateTime(ddldeleverdate.Text).ToString("dd/MMM/yyyy"), // Convert.ToString(Convert.ToDateTime(getdate[0].garmentdeleverydate).AddDays(-30).ToString("dd/MMM/yyyy")),
                    pireferenceno = "NULL",

                    portofdischarge = ddlportofdischarge.Text,
                    shipmode = ddlshipby.Text,
                    supplierid = Convert.ToInt32(ddlsuppliername.SelectedValue.ToString()),
                    priceoption = ddlpriceoption.Text,
                    date = DateTime.Now.ToString("dd/MMM/yyyy"),
                    isactive = true,
                    stockstatus = _stockstatus.ToUpper(),
                    pidate = "",
                    pino = "",
                    //deleverydate
                    //itemimagepath = fpath,

                    status = "UNAPPROVED",
                    remark = txtremark.Text.ToUpper(),
                    regid = Common.UserID,

                };
                context.trimsorderdetails.InsertOnSubmit(o);
                context.SubmitChanges();
                if (o.lpono > 0)
                {
                    foreach (DataGridViewRow rw in gvtrims.Rows)
                    {
                        if (rw.Cells[0].Value != null)
                        {
                            Int32 _bomitemid = Convert.ToInt32(rw.Cells["bomitemid"].Value.ToString());
                            var updatelpo = (from x in context.createbomdetails
                                             where x.bomitemid == _bomitemid
                                             select x).ToList();
                            if (updatelpo.Count() > 0)
                            {

                                foreach (createbomdetail c in updatelpo)
                                {
                                    c.lpodate = DateTime.Now.ToString("dd/MMM/yyyy");
                                    c.lpono = o.lpono.ToString();
                                    c.status = "UNAPPROVED";
                                    context.SubmitChanges();
                                }

                            }
                        }
                    }
                }
                MessageBox.Show(o.lpono + "  LPO GENERATED");
                //TRIMSCLEAR();
                //bindall();
                clear();
                bind_trimspending();
            }
        }

        private void clear()
        {
            txtremark.Text = "";
            ddlportofdischarge.SelectedIndex = 0;
            ddlpriceoption.SelectedIndex = 0;
            ddlshipby.SelectedIndex = 0;
            ddlsuppliername.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            foreach (DataGridViewRow dr1 in gvtrims.Rows)
            {
                if (dr1.Cells[0].Value != null)
                {
                    Int32 _bomitemid = Convert.ToInt32(dr1.Cells["bomitemid"].Value.ToString());
                    var chkstatus = (from x in context.createbomdetails
                                     where x.bomitemid == _bomitemid
                                     select new
                                     {
                                         x.status
                                     }).ToList();

                    if (chkstatus.Count() > 0)
                    {


                        try
                        {
                            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO RESERVE QTY FROM STOCK ?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                            {
                                int i = 0;
                                foreach (DataGridViewRow dr in gvtrims.Rows)
                                {
                                    if (dr.Cells[0].Value != null)
                                    {
                                        i++;
                                    }
                                }
                                if (i > 0)
                                {
                                    int[] OrderIdList = new int[i];
                                    int j = 0;
                                    foreach (DataGridViewRow dr in gvtrims.Rows)
                                    {
                                        if (dr.Cells[0].Value != null)
                                        {
                                            OrderIdList[j] = Convert.ToInt32(dr.Cells["bomitemid"].Value.ToString());
                                            j++;
                                        }
                                    }
                                    if (j > 0)
                                    {
                                        sample.trimsreservefromstock p = new trimsreservefromstock();

                                        //p.mode = "Insert";
                                        p.OrderIdList = OrderIdList;
                                        p.Show();
                                        this.Close();
                                    }
                                    else
                                    {
                                        MessageBox.Show("No record selected!", "Error");

                                    }
                                }
                                //Clear_Grid_Check();
                            }
                        }
                        catch (Exception ex)
                        {
                            //Clear_Grid_Check();
                            MessageBox.Show(ex.Message, "Error");
                        }
                    }
                    else
                    {
                        MessageBox.Show("PLEASE CHECK STATUS!", "Error");
                        //Clear_Grid_Check();
                    }
                }
            }
        }

        private void gvtrims_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvtrims.DataSource = null;
            dt = bal.IU_fabricdetails_hit("bindtrims_pending_all1_bom", comboBox1.Text, Convert.ToInt32(Common.UserID));
            if (dt.Rows.Count > 0)
            {
                gvtrims.DataSource = dt;
            }
        }

        private void ddldate_CloseUp(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvtrims.DataSource = null;
            dt = bal.IU_fabricdetails_hit("bindtrims_pending_all1_bom_closed", Convert.ToDateTime(ddldate.Text).ToString("dd/MMM/yyyy"), Convert.ToInt32(Common.UserID));
            if (dt.Rows.Count > 0)
            {
                gvtrims.DataSource = dt;
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ddldate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void CHKUPDATE_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKUPDATE.Checked == true)
            {
                txtupdatelpono.Text = ""; txtupdatelpono.Focus();
                btnupdatelpono.Visible = true; txtupdatelpono.Visible = true;
            }
            else if (CHKUPDATE.Checked == false)
            {

                txtupdatelpono.Text = ""; txtupdatelpono.Focus();
                btnupdatelpono.Visible = false; txtupdatelpono.Visible = false;
            }

        }

        private void btnupdatelpono_Click(object sender, EventArgs e)
        {
            //update lpono
            erpdbDataContext context = new erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_fabricdetails3("purchaseorderbyid1", Convert.ToInt32(txtupdatelpono.Text));
            if (dt.Rows.Count <= 0)
            {
                MessageBox.Show("DEAR " + Common.Username1 + ", PURCHASE NO # " + txtupdatelpono.Text + " ALREADY APPROVED , You Can't Update Details, KINDLY CONTACT WITH MR. IRFAN ", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtupdatelpono.Focus();

            }
            else
            {

                foreach (DataGridViewRow rw in gvtrims.Rows)
                {
                    if (rw.Cells[0].Value != null)
                    {
                        Int32 _bomitemid = Convert.ToInt32(rw.Cells["bomitemid"].Value.ToString());
                        var updatelpo = (from x in context.createbomdetails
                                         where x.bomitemid == _bomitemid
                                         select x).ToList();
                        if (updatelpo.Count() > 0)
                        {

                            foreach (createbomdetail c in updatelpo)
                            {
                                c.lpodate = DateTime.Now.ToString("dd/MMM/yyyy");
                                c.lpono = txtupdatelpono.Text;
                                c.status = "UNAPPROVED";
                                context.SubmitChanges();
                            }

                        }
                    }
                }
                clear();
                bind_trimspending();

            }
        }
    }
}
