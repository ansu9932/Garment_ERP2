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
    public partial class PendingApprovalDeleveryNote : Form
    {
        public PendingApprovalDeleveryNote()
        {
            InitializeComponent();
        }

        private void PendingApprovalDeleveryNote_Load(object sender, EventArgs e)
        {
            GetPobaseReadyGoodsQtyReadyToMakeDonumber();
            this.WindowState = FormWindowState.Maximized;
        }
        private void GetPobaseReadyGoodsQtyReadyToMakeDonumber()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); 
            dataGridView3.Columns.Clear();
            dt = bal.GetPobaseReadyGoodsQtyReadyToMakeDonumber("GetPobaseReadyGoodsQtyReadyToMakeDonumber");


            DataTable dt1 = new DataTable(); dataGridView3.DataSource = dt1;

            dt = bal.GetPobaseReadyGoodsQtyReadyToMakeDonumber("GetPobaseReadyGoodsQtyReadyToMakeDonumber");
            dt1 = bal.GetPobaseReadyGoodsQtyReadyToMakeDonumber("ListOFDonumber_UnApproved");

            if (dt.Rows.Count > 0)
            {
                

                dataGridView3.DataSource = dt1;
                Common.gridcolor2(dataGridView3);
                dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView3.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                dataGridView3.Columns["IsApproved"].Visible = false;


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

        private void button2_Click(object sender, EventArgs e)
        {
            pnlView.Visible = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pnlView_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.UpdateDeleveryNotebyDonumber("UpdateDeleveryNotebyDonumber",Convert.ToInt32(_txtdono.Text.Trim()),_txtApprovalComment.Text.Trim().ToUpper(),Common.Username1);
            pnlView.Visible = false;
            GetPobaseReadyGoodsQtyReadyToMakeDonumber();

        }
    }
}
