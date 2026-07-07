using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PackingDept
{
    public partial class DeleveryNoteBaseQty : Form
    {
        public DeleveryNoteBaseQty()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {
                if (dr.Cells[0].Value != null)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {
                        Int32 _poid = 0;
                        _poid = Convert.ToInt32(dr.Cells["poid"].Value.ToString());

                        BAL_booking bal = new BAL_booking();

                        bal.Updatedoraisedbywhomepoid("Updatedoraisedbywhomepoid", _poid);

                    }
                }
            }
            GetPobaseReadyGoodsQtyReadyToMakeDonumber();

        }

        private void btninvoicedonumber_Click(object sender, EventArgs e)
        {

            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            objacc.Towhom = txtdrivername.Text.Trim().ToUpper();
            if (rbtroad.Checked == true)
            {
                objacc.Waytype = "ROAD";
            }
            if (rbtcontainer.Checked == true)
            {
                objacc.Waytype = "CONTAINER";
            }
            objacc.Remark = txtremark1.Text.Trim().ToUpper();
            objacc.BRANDNAME = "FARAH";
            objacc.Fcyid = Convert.ToInt32(Common.fcyid);
            objacc.Regid = Common.UserID;
            objacc.Datetime = DateTime.Now;
            objacc.Invoicepattern = "0";
            objacc.Vehicleno = textBox1.Text.Trim();
            DataTable dt = new DataTable();
            try
            {
                dt = balacc.insertinvoicedonumber("insertinvoicedonumber", objacc);
                foreach (DataGridViewRow dr in dataGridView2.Rows)
                {
                    balacc.updateinvoicenodono("updateinvoicenodono", Convert.ToInt32(dr.Cells["poid"].Value.ToString()), Convert.ToInt32(dt.Rows[0][0].ToString()));

                }
                txtremark1.Text = "";
                txtdrivername.Text = "";
                MessageBox.Show("DO RAISED SUCCESSFULLY - TO BE REQUIRED FOR AN APPROVAL FOR EXPORT DEPARTMENT ");
                PNLDONUMBER.Visible = false;
                GetPobaseReadyGoodsQtyReadyToMakeDonumber();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void _txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GetPobaseReadyGoodsQtybypono(_txtpono.Text.Trim());
                GetPobaseReadyGoodsQtyReadyToMakeDonumber();
            }
        }

        private void GetPobaseReadyGoodsQtybypono(string _pono)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); dataGridView1.DataSource = dt;

            dt = bal.GetPobaseReadyGoodsQtybypono("GetPobaseReadyGoodsQtybypono", Convert.ToString(_pono));

            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor2(dataGridView1);
                dataGridView1.Columns["POID"].Width = 50;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }

        }

        private void GetPobaseReadyGoodsQtyReadyToMakeDonumber()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); dataGridView2.DataSource = dt;
            dataGridView3.Columns.Clear();
            dt = bal.GetPobaseReadyGoodsQtyReadyToMakeDonumber("GetPobaseReadyGoodsQtyReadyToMakeDonumber");


            DataTable dt1 = new DataTable(); dataGridView3.DataSource = dt1;

            dt = bal.GetPobaseReadyGoodsQtyReadyToMakeDonumber("GetPobaseReadyGoodsQtyReadyToMakeDonumber");
            dt1 = bal.GetPobaseReadyGoodsQtyReadyToMakeDonumber("ListOFDonumber_UnApproved");

            if (dt.Rows.Count > 0)
            {
                dataGridView2.DataSource = dt;
                Common.gridcolor2(dataGridView1);
                dataGridView2.Columns["POID"].Width = 50;
                dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                dataGridView3.DataSource = dt1;
                Common.gridcolor2(dataGridView3);
                dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView3.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

                dataGridView3.Columns.Add(btn11);
                btn11.HeaderText = "View";
                btn11.Text = "View";
                btn11.Name = "btnview";
                btn11.Width = 120;
                btn11.UseColumnTextForButtonValue = true;



                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                dataGridView3.Columns.Add(btn1);
                btn1.HeaderText = "Delevery Note";
                btn1.Text = "Do PRINT";
                btn1.Name = "btndoprint";
                btn1.Width = 120;
                btn1.UseColumnTextForButtonValue = true;

            }

        }

        private void DeleveryNoteBaseQty_Load(object sender, EventArgs e)
        {
            GetPobaseReadyGoodsQtyReadyToMakeDonumber();
            this.WindowState = FormWindowState.Maximized;
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView3.Columns["btndoprint"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(dataGridView3["DoNo", e.RowIndex].Value.ToString());

                bool _isapproved = false;
                _isapproved = Convert.ToBoolean(dataGridView3["IsApproved", e.RowIndex].Value.ToString());

                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                if (_isapproved == true)
                {
                    DataTable dtprint = new DataTable();
                    dtprint = balacc.getinvoicedonumberprintbydono("getinvoicedonumberprintbydono", Convert.ToInt32(_id));
                    if (dtprint.Rows.Count > 0)
                    {

                        rptViewer r = new rptViewer();
                        r.View_Report_PONO_ACCOUNT("invoicedeliveryreport - Copy", "", dtprint, "L");
                        r.Show();

                    }
                }
                else
                {
                    MessageBox.Show("WITHOUT APPROVAL YOU CAN NOT TAKE PRINT FOR DELEVERY NOTE PLEASE CHECK WITH  EXPORT DEPARTMENT ");
                }
            }

            else if (e.ColumnIndex == dataGridView3.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(dataGridView3["DoNo", e.RowIndex].Value.ToString());

                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dtprint = new DataTable();
                dtprint = balacc.getinvoicedonumberprintbydono("getinvoicedonumberprintbydono", Convert.ToInt32(_id));
                if (dtprint.Rows.Count > 0)
                {
                    pnlView.Visible = true;
                    dataGridView4.DataSource = dtprint;
                    Common.gridcolor2(dataGridView4);
                    dataGridView4.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView4.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    
                    _txtDriverName.Text = dtprint.Rows[0]["TOWHOM"].ToString();
                    _txtWayTo.Text = dtprint.Rows[0]["WAYTYPE"].ToString();
                    _txtVehicleno.Text = dtprint.Rows[0]["vehicleno"].ToString();
                    _txtRemark.Text = dtprint.Rows[0]["DoRemark"].ToString();
                    _txtdodate.Text = dtprint.Rows[0]["DODATE"].ToString();
                    _txtdono.Text = dtprint.Rows[0]["invoicedonumber"].ToString();
                    _txtcreateby.Text = dtprint.Rows[0]["USERNAME"].ToString();

                    _txtDriverName.ReadOnly = true;
                    _txtWayTo.ReadOnly = true;
                    _txtVehicleno.ReadOnly = true;
                    _txtRemark.ReadOnly = true;


                    dataGridView4.Columns["DoRemark"].Visible = false;
                    dataGridView4.Columns["vehicleno"].Visible = false;
                    dataGridView4.Columns["WAYTYPE"].Visible = false;
                    dataGridView4.Columns["TOWHOM"].Visible = false;
                    dataGridView4.Columns["invoicedonumber"].Visible = false;
                    dataGridView4.Columns["USERNAME"].Visible = false;
                    dataGridView4.Columns["DODATE"].Visible = false;
                    

                }
            }
        }

        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlView.Visible = false;
        }

        private void pnlView_Paint(object sender, PaintEventArgs e)
        {

        }

        private void _txtDriverName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
