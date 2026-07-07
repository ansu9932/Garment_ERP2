using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.TicketBooking
{
    public partial class TicketBookingReport : Form
    {
        public TicketBookingReport()
        {
            InitializeComponent();
        }

        private void btnsaveticketvacation_Click(object sender, EventArgs e)
        {

        }

        private void btnSearchEmployee_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty; gvEmpList.Columns.Clear();
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;

            dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketBookingProcess", _From, _To);
            if (dt.Rows.Count > 0)
            {
                gvEmpList.DataSource = dt;
                Common.gridcolor2(gvEmpList);
                gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                radioButton1.Checked = false;
                radioButton2.Checked = false;
                radioButton3.Checked = false;
                rbtInvoice.Checked = false;
                rbtBookingStatus.Checked = false;
                rbtAgentwise.Checked = false;

            }

            if (rbtBookingStatus.Checked == true)
            {
                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable();
                _From = string.Empty;
                _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseBookingStatus", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }
            }
            if (radioButton1.Checked == true)
            {
                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable();
                _From = string.Empty;
                _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketbookingdetailsbyflightname", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

            }

            if (rbtAgentwise.Checked == true)
            {
                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable();
                _From = string.Empty;
                _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseAgent", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

            }
        }

        private void rbtBookingStatus_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtBookingStatus.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                string _From = string.Empty;
                string _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseBookingStatus", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }
            }
            if (radioButton1.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                string _From = string.Empty;
                string _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketbookingdetailsbyflightname", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

            }
            if (rbtAgentwise.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                string _From = string.Empty;
                string _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseAgent", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

            }



            if (rbtBookingStatus.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                string _From = string.Empty;
                string _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseBookingStatus", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }
            }
            if (radioButton1.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                string _From = string.Empty;
                string _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketbookingdetailsbyflightname", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

            }

            if (rbtAgentwise.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                string _From = string.Empty;
                string _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseAgent", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

            }

        }

        private void TicketBookingReport_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            HR_BAL_ADD_EMPLOYEE bal1 = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt1 = new DataTable();
            dt1 = bal1.getflightdetails("getAgentName");
            if (dt1.Rows.Count > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    loc1.Insert(i, dt1.Rows[i]["agentname"].ToString());
                    ddlagentname.AutoCompleteCustomSource = loc1;

                }
            }
            else { ddlagentname.AutoCompleteCustomSource.Clear(); }

        }

        private void gvEmpList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvEmpList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtBookingStatus.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                string _From = string.Empty;
                string _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseBookingStatus", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }
            }
            if (radioButton1.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                string _From = string.Empty;
                string _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketbookingdetailsbyflightname", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

            }

            if (rbtAgentwise.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                string _From = string.Empty;
                string _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseAgent", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

            }

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty; gvEmpList.Columns.Clear();
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;

            dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketBookingProcess", _From, _To);
            if (dt.Rows.Count > 0)
            {

                DataGridViewButtonColumn btnvaca = new DataGridViewButtonColumn();

                gvEmpList.Columns.Add(btnvaca);
                btnvaca.HeaderText = "ClickMe";
                btnvaca.Text = "Click Me";
                btnvaca.Name = "btnClick";
                btnvaca.Width = 90;
                btnvaca.UseColumnTextForButtonValue = true;

                gvEmpList.DataSource = dt;
                Common.gridcolor2(gvEmpList);
                gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty; gvEmpList.Columns.Clear();
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;

            dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketBookingProcess", _From, _To);
            if (dt.Rows.Count > 0)
            {
                DataGridViewButtonColumn btnvaca = new DataGridViewButtonColumn();

                gvEmpList.Columns.Add(btnvaca);
                btnvaca.HeaderText = "ClickMe";
                btnvaca.Text = "Click Me";
                btnvaca.Name = "btnClick";
                btnvaca.Width = 90;
                btnvaca.UseColumnTextForButtonValue = true;

                gvEmpList.DataSource = dt;
                Common.gridcolor2(gvEmpList);
                gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;



            }
        }

        private void gvEmpList_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (radioButton2.Checked == true)
            {
                Int32 _tckid = 0;
                _tckid = Convert.ToInt32(gvEmpList["tckid", e.RowIndex].Value.ToString());

                decimal _Amount = decimal.Zero;
                _Amount = Convert.ToDecimal(gvEmpList["ticketamount", e.RowIndex].Value.ToString());

                if (_tckid > 0)
                {
                    pnlAmend.Visible = true;
                    _txtNewAmount.Text = "0";
                    _txtTicketAmount.Text = _Amount.ToString();
                    lblTicketID.Text = _tckid.ToString();
                    pnlCancellation.Visible = false;

                }
            }
            if (radioButton3.Checked == true)
            {
                Int32 _tckid = 0;
                _tckid = Convert.ToInt32(gvEmpList["tckid", e.RowIndex].Value.ToString());

                decimal _Amount = decimal.Zero;
                _Amount = Convert.ToDecimal(gvEmpList["ticketamount", e.RowIndex].Value.ToString());

                if (_tckid > 0)
                {
                    pnlCancellation.Visible = true;
                    _txtNewAmt1.Text = _Amount.ToString();
                    lblTicketID1.Text = _tckid.ToString();
                    pnlAmend.Visible = false;


                }
            }

            if (rbtInvoice.Checked == true)
            {
                lblIndividual_TckId.Text = Convert.ToString(gvEmpList["tckid", e.RowIndex].Value.ToString());


                pnlCancellation.Visible = false;
                pnlAmend.Visible = false;
                pnlIndividual.Visible = true;

            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Update Existing Ticket Details..,
            gvEmpList.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            bal.UpdateTicketAmountByID("UpdateApplicantTicketAmountByID", Convert.ToInt32(lblTicketID.Text.Trim()), Convert.ToDecimal(_txtNewAmount.Text.Trim()));
            MessageBox.Show("Data Update Successfully...!");

            bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty; gvEmpList.Columns.Clear();
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;

            dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketBookingProcess", _From, _To);
            if (dt.Rows.Count > 0)
            {

                DataGridViewButtonColumn btnvaca = new DataGridViewButtonColumn();

                gvEmpList.Columns.Add(btnvaca);
                btnvaca.HeaderText = "ClickMe";
                btnvaca.Text = "Click Me";
                btnvaca.Name = "btnClick";
                btnvaca.Width = 90;
                btnvaca.UseColumnTextForButtonValue = true;

                gvEmpList.DataSource = dt;
                Common.gridcolor2(gvEmpList);
                gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


            }

            pnlAmend.Visible = false; pnlCancellation.Visible = false;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlAmend.Visible = false; pnlCancellation.Visible = false;

        }

        private void btnClosed_Click(object sender, EventArgs e)
        {
            pnlAmend.Visible = false; pnlCancellation.Visible = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //Update Cancellation Charges..,
            //Update Existing Ticket Details..,
            gvEmpList.Columns.Clear();
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            bal.UpdateApplicantTicketCancelledByID("UpdateApplicantTicketCancelledByID",
                Convert.ToInt32(lblTicketID1.Text.Trim()), Convert.ToDecimal(_txtRefundedAmt.Text.Trim())
                , _txtRefundedReferenceno.Text.Trim().ToUpper(),
                Convert.ToDecimal(_txtCancellationChgAmt.Text.Trim())
                , Convert.ToDateTime(dtpCancellationChgDate.Text.Trim()));

            MessageBox.Show("Data Update Successfully...!");

            bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty; gvEmpList.Columns.Clear();
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;

            dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketBookingProcess", _From, _To);
            if (dt.Rows.Count > 0)
            {
                DataGridViewButtonColumn btnvaca = new DataGridViewButtonColumn();

                gvEmpList.Columns.Add(btnvaca);
                btnvaca.HeaderText = "ClickMe";
                btnvaca.Text = "Click Me";
                btnvaca.Name = "btnClick";
                btnvaca.Width = 90;
                btnvaca.UseColumnTextForButtonValue = true;

                gvEmpList.DataSource = dt;
                Common.gridcolor2(gvEmpList);
                gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;



            }

            pnlAmend.Visible = false;
            pnlCancellation.Visible = false;
        }

        private void rbtAgentwise_CheckedChanged(object sender, EventArgs e)
        {

            if (rbtBookingStatus.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                string _From = string.Empty;
                string _To = string.Empty; dataGridView1.Columns.Clear();
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseBookingStatus", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }
            }
            if (radioButton1.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                string _From = string.Empty;
                string _To = string.Empty; dataGridView1.Columns.Clear();
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketbookingdetailsbyflightname", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

            }

            if (rbtAgentwise.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();
                string _From = string.Empty;
                string _To = string.Empty;
                dataGridView1.Columns.Clear();
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseAgent", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                    DataGridViewButtonColumn btnvaca = new DataGridViewButtonColumn();

                    dataGridView1.Columns.Add(btnvaca);
                    btnvaca.HeaderText = "ClickMe";
                    btnvaca.Text = "Click Me";
                    btnvaca.Name = "btnInvoicePrint";
                    btnvaca.Width = 90;
                    btnvaca.UseColumnTextForButtonValue = true;

                }

            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            pnlAmend.Visible = false;
            pnlCancellation.Visible = false;
            pnlOtherChgs.Visible = true;


            PNLSEPRATELY.Enabled = false;
            if (rtbTicket.Checked == true)
            {
                PNLSEPRATELY.Enabled = true;
                rbtCompanyProvided.Checked = false;
                rbtOwn.Checked = false;
                rbtBoth.Checked = false; rbtPersonal.Checked = true;
            }
            pnlsubvisaprocess.Enabled = false;
            if (rbtVisa.Checked == true)
            {
                pnlsubvisaprocess.Enabled = true;
                rbtCompanyProvided.Visible = true;

            }

            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty; gvOtherChg.Columns.Clear();
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
            gvOtherChg.DataSource = dt;

            dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketBookingProcess_OtherCharges", _From, _To);
            if (dt.Rows.Count > 0)
            {
                gvOtherChg.DataSource = dt;
                Common.gridcolor2(gvOtherChg);
                gvOtherChg.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvOtherChg.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


            }
        }

        private void btnClosed_OtherChg_Click(object sender, EventArgs e)
        {
            pnlAmend.Visible = false;
            pnlCancellation.Visible = false;
            pnlOtherChgs.Visible = false;

        }

        private bool Validation_OtherCharges()
        {
            bool flag = false;

            try
            {



                if (_txtRemark_OtherChg.Text.ToString().Trim() == "" || _txtRemark_OtherChg.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Other Charges!"); _txtRemark_OtherChg.Focus();
                }

                else if (_txtInvoiceno_OtherCharges.Text.ToString().Trim() == "" || _txtInvoiceno_OtherCharges.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Invoiceno..!"); _txtinvoiceno.Focus();
                }

                else if (_txtreferenceOtherChg.Text.ToString().Trim() == "" || _txtreferenceOtherChg.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Invoiceno..!"); _txtreferenceOtherChg.Focus();
                }
                else if (ddlagentname.Text.ToString().Trim() == "" || ddlagentname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Agentname..!"); ddlagentname.Focus();
                }

                else if (_txtAmount_OtherChg.Text.ToString().Trim() == "" || _txtAmount_OtherChg.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Amount..!"); _txtAmount_OtherChg.Focus();
                }
                else if (_tallyReceiptNo_Otherchg.Text.ToString().Trim() == "" || _tallyReceiptNo_Otherchg.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Debiteno/Receiptno..!"); _tallyReceiptNo_Otherchg.Focus();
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



        private void btnAddOtherChgs_Click(object sender, EventArgs e)
        {
            //Add : OtherCharges

            if (Validation_OtherCharges().Equals(true))
            {
                HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();

                try
                {
                    string _OtherChargestype = string.Empty;
                    string _OtherChargesSubType = string.Empty;
                    string _visatype = string.Empty;

                    if (rtbTicket.Checked == true)
                    {
                        _OtherChargestype = rtbTicket.Text.Trim().ToUpper();

                        if (rbtPersonal.Checked == true)
                        {
                            _OtherChargesSubType = rbtPersonal.Text.Trim().ToUpper();
                        }

                        if (rbtJFF.Checked == true)
                        {
                            _OtherChargesSubType = rbtJFF.Text.Trim().ToUpper();
                        }
                    }
                    if (rtbOKTB.Checked == true)
                    {
                        _OtherChargestype = rtbOKTB.Text.Trim().ToUpper();

                    }
                    if (rbtVisa.Checked == true)
                    {
                        _OtherChargestype = rbtVisa.Text.Trim().ToUpper();

                        if (rbtCompanyProvided.Checked == true)
                        {
                            _visatype = rbtCompanyProvided.Text.Trim().ToUpper();
                        }

                        if (rbtOwn.Checked == true)
                        {
                            _visatype = rbtOwn.Text.Trim().ToUpper();
                        }
                        if (rbtBoth.Checked == true)
                        {
                            _visatype = rbtBoth.Text.Trim().ToUpper();
                        }

                    }

                    bal.Insert_TicketVACATION_MenuallyOTHERCHARGES("Insert_TicketVACATION_MenuallyOTHERCHARGES"
                        , DateTime.Now, Common.UserID, _txtRemark_OtherChg.Text.Trim().ToUpper(),
                        Convert.ToDecimal(_txtAmount_OtherChg.Text), Convert.ToDateTime(dtpDateOfBooking_OtherChgs.Text.Trim().ToUpper())
                        , _txtInvoiceno_OtherCharges.Text.Trim().ToUpper()
                        , ddlagentname.Text.Trim().ToUpper(), _OtherChargestype.ToUpper(), _OtherChargesSubType.ToUpper(), _tallyReceiptNo_Otherchg.Text.Trim(), dtpTallyDate_OtherChgs.Text.Trim(),
                        Common.username, _txtreferenceOtherChg.Text.Trim(), _visatype.ToUpper());

                    pnlOtherChgs.Visible = false;
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void _txtInvoiceno_OtherCharges_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //Update Invoice No 


            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want Register Invoice No SELECTED ROW'S RECORD FROM Ticket List. ?", "Ticket RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (gvEmpList.SelectedRows.Count > 0)
                {
                    HR_BAL_ADD_EMPLOYEE bal1 = new HR_BAL_ADD_EMPLOYEE();

                    for (int k = 0; k < gvEmpList.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvEmpList.SelectedRows[k].Index;

                        int rowID = int.Parse(gvEmpList.Rows[selectedIndex].Cells["tckid"].Value.ToString());
                        string _TICKETSTATUS = (gvEmpList.Rows[selectedIndex].Cells["ticketstatus"].Value.ToString());
                        if (_TICKETSTATUS == "SELF " || _TICKETSTATUS == "LOAN ")
                        {
                            MessageBox.Show("ROW " + selectedIndex.ToString() + " NEED TO UPDATE SEPRATLY AS TALLY POSTING");
                        }
                        else
                        {
                            bal1.UPdateInvoiceNobytckid("UPdateInvoiceNobytckid", rowID, _txtinvoiceno.Text.Trim().ToUpper()
                                , "", "", Common.Username1);
                        }
                    }
                    MessageBox.Show("selected row Invoice Register..!");

                }
            }



            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty; gvEmpList.Columns.Clear();
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;

            dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketBookingProcess", _From, _To);
            if (dt.Rows.Count > 0)
            {
                gvEmpList.DataSource = dt;
                Common.gridcolor2(gvEmpList);
                gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                radioButton2.Checked = false;
                radioButton3.Checked = false;

            }

            if (rbtBookingStatus.Checked == true)
            {
                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable();
                _From = string.Empty;
                _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseBookingStatus", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }
            }
            if (radioButton1.Checked == true)
            {
                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable();
                _From = string.Empty;
                _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketbookingdetailsbyflightname", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

            }

            if (rbtAgentwise.Checked == true)
            {
                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable();
                _From = string.Empty;
                _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseAgent", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

            }




        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void _txtRemark_OtherChg_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbtOwn_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtVisa_CheckedChanged(object sender, EventArgs e)
        {

            PNLSEPRATELY.Enabled = false;
            if (rtbTicket.Checked == true)
            {
                PNLSEPRATELY.Enabled = true;
                rbtCompanyProvided.Checked = false;
                rbtOwn.Checked = false;
                rbtBoth.Checked = false; rbtPersonal.Checked = true;
            }
            pnlsubvisaprocess.Enabled = false;
            if (rbtVisa.Checked == true)
            {
                pnlsubvisaprocess.Enabled = true;
                rbtCompanyProvided.Visible = true;

            }
        }

        private void rtbTicket_CheckedChanged(object sender, EventArgs e)
        {
            PNLSEPRATELY.Enabled = false;
            if (rtbTicket.Checked == true)
            {
                PNLSEPRATELY.Enabled = true;
                rbtCompanyProvided.Checked = false;
                rbtOwn.Checked = false;
                rbtBoth.Checked = false; rbtPersonal.Checked = true;
            }
            pnlsubvisaprocess.Enabled = false;
            if (rbtVisa.Checked == true)
            {
                pnlsubvisaprocess.Enabled = true;
                rbtCompanyProvided.Visible = true;

            }
        }

        private void _tallyReceiptNo_Otherchg_TextChanged(object sender, EventArgs e)
        {

        }

        private void pnlOtherChgs_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ddlagentname_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty;
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");

            dt = bal.SearchDatewiseTicketBookingProcess("Print_TicketReport", _From, _To);
            rptViewer r = new rptViewer();
            r.View_Report_HR_SalaryReport("employeeticketdetails - Copy (3)", "rpt", dt, "L");
            //r.View_Report_HR("demoimage", "rpt", dt, "P");
            r.Show();
        }

        private void rbtInvoice_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click_1(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty;
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");

            dt = bal.SearchDatewiseTicketBookingProcess("Print_TicketReport", _From, _To);
            rptViewer r = new rptViewer();
            r.View_Report_HR_SalaryReport("employeeticketdetails - Copy (3)", "rpt", dt, "L");
            //r.View_Report_HR("demoimage", "rpt", dt, "P");
            r.Show();
        }

        private void gvEmpList_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            DataGridViewRow tblrow = gvEmpList.Rows[e.RowIndex];


            if (tblrow.Cells["ticketstatus"].Value.ToString().ToUpper() == "SELF ")
            {
                gvEmpList.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvEmpList.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvEmpList.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
            }
            if (tblrow.Cells["ticketstatus"].Value.ToString().ToUpper() == "LOAN ")
            {
                gvEmpList.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Yellow;
                gvEmpList.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Yellow;
                gvEmpList.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;

            }
            if (tblrow.Cells["invoiceno"].Value.ToString() != "0")
            {
                gvEmpList.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Pink;
                gvEmpList.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.Pink;
                gvEmpList.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.Pink;
                gvEmpList.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.Pink;

            }
        }

        private void rbtInvoice_CheckedChanged_1(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty; gvEmpList.Columns.Clear();
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;

            dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketBookingProcess", _From, _To);
            if (dt.Rows.Count > 0)
            {
                DataGridViewButtonColumn btnvaca = new DataGridViewButtonColumn();

                gvEmpList.Columns.Add(btnvaca);
                btnvaca.HeaderText = "ClickMe";
                btnvaca.Text = "Click Me";
                btnvaca.Name = "btnInvoice";
                btnvaca.Width = 90;
                btnvaca.UseColumnTextForButtonValue = true;

                gvEmpList.DataSource = dt;
                Common.gridcolor2(gvEmpList);
                gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;



            }
        }

        private void btnIndividual_Click(object sender, EventArgs e)
        {
            //Update Invoice No 


            HR_BAL_ADD_EMPLOYEE bal1 = new HR_BAL_ADD_EMPLOYEE();

            bal1.UPdateInvoiceNobytckid("UPdateInvoiceNobytckid", Convert.ToInt32(lblIndividual_TckId.Text.Trim()), _txtinvoiceno_Individual.Text.Trim().ToUpper()
                , _txttallydebitno_Individual.Text.Trim().ToUpper(), dtptallydate_Indivdual.Text.Trim().ToUpper(), Common.Username1);




            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable();
            string _From = string.Empty;
            string _To = string.Empty; gvEmpList.Columns.Clear();
            _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
            _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
            gvEmpList.DataSource = dt;

            dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketBookingProcess", _From, _To);
            if (dt.Rows.Count > 0)
            {
                gvEmpList.DataSource = dt;
                Common.gridcolor2(gvEmpList);
                gvEmpList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvEmpList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                radioButton2.Checked = false;
                radioButton3.Checked = false;

            }

            if (rbtBookingStatus.Checked == true)
            {
                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable();
                _From = string.Empty;
                _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseBookingStatus", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }
            }
            if (radioButton1.Checked == true)
            {
                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable();
                _From = string.Empty;
                _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchDatewiseTicketbookingdetailsbyflightname", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

            }

            if (rbtAgentwise.Checked == true)
            {
                bal = new HR_BAL_ADD_EMPLOYEE();
                dt = new DataTable();
                _From = string.Empty;
                _To = string.Empty;
                _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                dataGridView1.DataSource = dt;

                dt = bal.SearchDatewiseTicketBookingProcess("SearchdatewiseTicketBookingDetailsBaseAgent", _From, _To);
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor2(dataGridView1);
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

            }

            MessageBox.Show("Invoice Register Successfully.!");
            pnlIndividual.Visible = false;
        }

        private void btnClosed_Individual_Click(object sender, EventArgs e)
        {
            pnlIndividual.Visible = false;

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (rbtAgentwise.Checked == true)
            {



                string _invoiceno = string.Empty;
                _invoiceno = Convert.ToString(dataGridView1["INVOICENO", e.RowIndex].Value.ToString());

                string _agentname = string.Empty;
                _agentname = Convert.ToString(dataGridView1["Agent Name", e.RowIndex].Value.ToString());

                Int32 _pid = 0;
                if (dataGridView1["PaymentID", e.RowIndex].Value.ToString() != "")
                {
                    _pid = Convert.ToInt32(dataGridView1["PaymentID", e.RowIndex].Value.ToString());
                }
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable();

                if (rbtInvoicePrint.Checked == true)
                {
                    this.Enabled = false;
                    dt = bal.Print_TicketReport_INVOICENO("Print_TicketReport_INVOICENO", _invoiceno.Trim());
                    rptViewer r = new rptViewer();
                    r.View_Report_HR_SalaryReport("employeeticketdetails - Copy (3) - Copy", "rpt", dt, "L");
                    //r.View_Report_HR("demoimage", "rpt", dt, "P");
                    r.Show();
                }

                if (rbtAgentwisePrint.Checked == true)
                {
                    string _From = string.Empty;
                    string _To = string.Empty;
                    _From = Convert.ToDateTime(dtpFrom.Text.Trim()).ToString("dd MMM yyyy");
                    _To = Convert.ToDateTime(dtpTo.Text.Trim()).AddDays(1).ToString("dd MMM yyyy");
                    
                    

                    this.Enabled = false;
                    dt = bal.employeeticketdetails_Agentwise("employeeticketdetails_Agentwise", _agentname.Trim(),_From,_To);
                    rptViewer r = new rptViewer();
                    r.View_Report_HR_SalaryReport("employeeticketdetails_Agentwise", "rpt", dt, "L");
                    //r.View_Report_HR("demoimage", "rpt", dt, "P");
                    r.Show();
                }


                if (rbtPaymentVc.Checked == true)
                {
                    if (_pid > 0)
                    {
                        this.Enabled = false;
                        dt = bal.Print_BookedTicketPaymentVCbypid("Print_BookedTicketPaymentVCbypid", _pid);
                        rptViewer r = new rptViewer();
                        r.View_Report_HR_PaymentReport("Payment_TicketBooking", "rpt", dt, "L");
                        //r.View_Report_HR("demoimage", "rpt", dt, "P");
                        r.Show();
                    }
                }

                this.Enabled = true;
            }
        }

        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            if (rbtAgentwise.Checked == true)
            {
                DataGridViewRow tblrow = dataGridView1.Rows[e.RowIndex];


                if (tblrow.Cells["PAYMENT STATUS"].Value.ToString().ToUpper() == "PAID")
                {
                    dataGridView1.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.LightGreen;
                    dataGridView1.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.LightGreen;
                    dataGridView1.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.LightGreen;
                }
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnlIndividual_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
