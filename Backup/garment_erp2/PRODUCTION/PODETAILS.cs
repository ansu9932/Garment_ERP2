using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace garment_erp2.PRODUCTION
{
    public partial class PODETAILS : Form
    {
        DataTable dtsummarylist = new DataTable();
        public PODETAILS()
        {
            InitializeComponent();
        }

        private void PODETAILS_Load(object sender, EventArgs e)
        {
            bind_merch();
            bind_brandname();
            //bind_podetails();
            bind_deleverywise(); bind_podetails_summary(); bind_year();
            Control_Disable();
        }
        public void Control_Disable()
        {
            ddlbrandname.Enabled = false;
            ddlyear.Enabled = false;
            cmbdeleverywise.Enabled = false;
            //txtitemname.Enabled = false;
            txtsearchetfno.Enabled = false;
            txtsearchetno.Enabled = false;
            comboBox1.Enabled = false;
            TXTBUYERORDERNO.Enabled = false;

        }
        private void bind_brandname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.getposummarylist_search("summarypochart_allbrandname");
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandname";


            }
        }
        private void bind_year()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.getposummarylist_search("summarypochart_allYEAR");
            //dt = bal.SUMMARYREPORT("getpodetails");
            if (dt.Rows.Count > 0)
            {
                ddlyear.DataSource = dt;
                ddlyear.DisplayMember = "year";
                ddlyear.ValueMember = "year";

                //summarypochart_allYEAR

            }
        }

        private void bind_deleverywise()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpodetails("getdeleverywisemonthandyear");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string date = Convert.ToString((dt.Rows[i][0].ToString()));
                    cmbdeleverywise.Items.Add(date);

                    //comboBox1.Items.Insert(0, "--select---");
                }
                cmbdeleverywise.SelectedIndex = 0;
            }
        }

        private void bind_merch()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpodetails("bindallmerch");
            if (dt.Rows.Count > 0)
            {
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "username";
                comboBox1.ValueMember = "regid";
                //comboBox1.Items.Insert(0, "--select---");
            }

        }

        private void bind_podetails_summary()
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = bal.getposummarylist_search("summarypochart_all");
            ////dt = bal.SUMMARYREPORT("getpodetails");
            //if (dt.Rows.Count > 0)
            //{
            //    //gvposummarychart.DataSource = dt;
            //    //Common.gridcolor1(gvposummarychart);

            //}

        }

        private void bind_podetails()
        {
            gvpodetails.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpodetails("getpodetails");
            //dt = bal.SUMMARYREPORT("getpodetails");
            if (dt.Rows.Count > 0)
            {
                gvpodetails.DataSource = dt;
                Common.gridcolor1(gvpodetails);

            }

        }

        private void btnadditemname_Click(object sender, EventArgs e)
        {
            bind_podetails();
            chkbrandname.Checked = false;
            chkbuyerorderno.Checked = false;
            chkusername.Checked = false;
            chketfno.Checked = false;
            chketno.Checked = false;
            chkdeleverywise.Checked = false;
        }

        private void gvpodetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //string PinInGrid = gvpodetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
            //MessageBox.Show(PinInGrid + "BOOKING NUMBER SELECTED");
            //nameTextbox.Text = PinInGrid;
        }

        private void txtitemname_LostFocus(object sender, EventArgs e)
        {
            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = bal.GetPOSheet("getpodetailsbypono", Convert.ToInt32(txtitemname.Text));
            //if (dt.Rows.Count > 0)
            //{
            //    gvpodetails.DataSource = dt;

            //    lbltotalpo.Text = dt.Rows.Count.ToString();

            //    gvpodetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            //    gvpodetails.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            //    gvpodetails.AllowUserToOrderColumns = true;


            //    gvpodetails.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            //    gvpodetails.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            //    gvpodetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            //    gvpodetails.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            //    gvpodetails.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            //    gvpodetails.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            //    gvpodetails.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            //    this.gvpodetails.GridColor = Color.Black;
            //    this.gvpodetails.BorderStyle = BorderStyle.FixedSingle;
            //    this.gvpodetails.CellBorderStyle =
            //        DataGridViewCellBorderStyle.Single;
            //    this.gvpodetails.RowHeadersBorderStyle =
            //        DataGridViewHeaderBorderStyle.Single;
            //    this.gvpodetails.ColumnHeadersBorderStyle =
            //        DataGridViewHeaderBorderStyle.Single;

            //}
            //else
            //{
            //    MessageBox.Show("DATA NOT FOUND!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

            //}

        }
        private void bind_brandname(string _merch)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();


            dt = bal.SUMMARYREPORT_waist("getbrandnamebymerch", _merch);
            if (dt.Rows.Count > 0)
            {

                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandname";
            }
            else
            {
                MessageBox.Show("DATA NOT FOUND!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text != "" && comboBox1.Text != null && comboBox1.Text != "System.Data.DataRowView" && comboBox1.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.GetPOSheet("getpodetailsbymerchandiser", Convert.ToInt32(comboBox1.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    bind_brandname((comboBox1.Text.ToString()));
                    gvpodetails.DataSource = dt;

                    Common.gridcolor1(gvpodetails);
                }
                else
                {
                    MessageBox.Show("DATA NOT FOUND!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void gvpodetails_CellContextMenuStripChanged(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_CloseUp(object sender, EventArgs e)
        {//
            //gvpodetails.DataSource = null;
            //string _date = "";
            //string _ages = string.Empty;
            //string _date1 = string.Empty;

            //_date = ((Convert.ToDateTime(dateTimePicker1.Text)).ToString("dd/MMM/yyy").ToString());
            //_ages = Common.CalculateAge((Convert.ToDateTime(dateTimePicker1.Text)));

            ////_date1 = (Common.Get_Date((((Convert.ToDateTime(dateTimePicker1.Text))))));
            ////spname =getpodetailsbydeleverywise

            //BAL_booking bal = new BAL_booking();
            //DataTable dt = new DataTable();
            //dt = bal.getpodetailsbydeleverywise("getpodetailsbydeleverywise", _date);
            //if (dt.Rows.Count > 0)
            //{
            //    gvpodetails.DataSource = dt;
            //    lbltotalpo.Text = dt.Rows.Count.ToString();
            //    gvpodetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            //    gvpodetails.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            //    gvpodetails.AllowUserToOrderColumns = true;


            //    gvpodetails.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            //    gvpodetails.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            //    gvpodetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            //    gvpodetails.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            //    gvpodetails.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            //    gvpodetails.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            //    gvpodetails.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            //    this.gvpodetails.GridColor = Color.Black;
            //    this.gvpodetails.BorderStyle = BorderStyle.FixedSingle;
            //    this.gvpodetails.CellBorderStyle =
            //        DataGridViewCellBorderStyle.Single;
            //    this.gvpodetails.RowHeadersBorderStyle =
            //        DataGridViewHeaderBorderStyle.Single;
            //    this.gvpodetails.ColumnHeadersBorderStyle =
            //        DataGridViewHeaderBorderStyle.Single;


            //}
            //else
            //{
            //    MessageBox.Show("THERE IS NOT DELEVERY UNDER SELECTED DATE", "MESSAGE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //}

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            //getdateonoutlookexpress();
            //getexcell();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(gvpodetails, sfd.FileName);
            }
            MessageBox.Show("Data Exported");
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvpodetails.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvpodetails.Rows.Count - 1; i++)
            {
                string stLine = "";
                for (int j = 0; j < data.Rows[i].Cells.Count; j++)
                    stLine = stLine.ToString() + Convert.ToString(data.Rows[i].Cells[j].Value) + "\t";
                stOutput += stLine + "\r\n";
            }
            Encoding utf16 = Encoding.GetEncoding(1254);
            byte[] output = utf16.GetBytes(stOutput);
            FileStream fs = new FileStream(file, FileMode.Create);
            BinaryWriter bw = new BinaryWriter(fs);
            bw.Write(output, 0, output.Length);
            bw.Flush();
            bw.Close();
            fs.Close();
        }
        private void cmbdeleverywise_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbdeleverywise.Text != "" && cmbdeleverywise.Text != null && cmbdeleverywise.Text != "--SELECT--" && cmbdeleverywise.Text != "System.Data.DataRowView")
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();

                string date = Convert.ToString((cmbdeleverywise.Text));
                //cmbdeleverywise.Items.Add(date);

                dt = bal.getpodetailsbydeleverywise1("getpodetailsbydatewise", date);
                if (dt.Rows.Count > 0)
                {
                    gvpodetails.DataSource = dt;
                    lbltotalpoqty.Text = "0";
                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        lbltotalpoqty.Text = Convert.ToString(Convert.ToInt32(lbltotalpoqty.Text) + Convert.ToInt32(dt.Rows[j]["qty"].ToString()));
                    }
                    Common.gridcolor1(gvpodetails);
                }
                else
                {
                    MessageBox.Show("DATA NOT FOUND!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void gvpodetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //            gvpodetails.Rows[e.RowIndex].Cells["pono"].Value.ToString().Trim()!="Index was out of range. Must be non-negative and less than the size of the collection.
            //Parameter name: index"){
            //            string value = gvpodetails.Rows[e.RowIndex].Cells["PONO"].Value.ToString();

            //            if (value != "")
            //            {
            //                ADMIN.NEWBOMFORMATE B = new garment_erp2.ADMIN.NEWBOMFORMATE();
            //                //ADMIN.BOMMONITORING B = new garment_erp2.ADMIN.BOMMONITORING();
            //                B._bookitemid = value.ToString();
            //                B.Show();
            //            }}
        }
        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void gvpodetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void txtitemname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.GetPOSheet("getpodetailsbypono", Convert.ToInt32(txtitemname.Text));
                if (dt.Rows.Count > 0)
                {
                    gvpodetails.DataSource = dt;

                    Common.gridcolor1(gvpodetails);

                }
                else
                {
                    MessageBox.Show("DATA NOT FOUND!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
        }

        private void txtsearchetno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.IU_bomlist2("getpodetailsbyETNO", (txtsearchetno.Text));
                if (dt.Rows.Count > 0)
                {
                    gvpodetails.DataSource = dt;

                    Common.gridcolor1(gvpodetails);
                }
                else
                {
                    MessageBox.Show("DATA NOT FOUND!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }


            }
        }

        private void txtsearchetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.IU_bomlist2("getpodetailsbyETFNO", (txtsearchetfno.Text));
                if (dt.Rows.Count > 0)
                {
                    gvpodetails.DataSource = dt;
                    Common.gridcolor1(gvpodetails);

                }
                else
                {
                    MessageBox.Show("DATA NOT FOUND!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }


            }

        }

        private void TXTBUYERORDERNO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.IU_bomlist2("getpodetailsbyBUYERORDERNO", (TXTBUYERORDERNO.Text));
                if (dt.Rows.Count > 0)
                {
                    gvpodetails.DataSource = dt;

                    Common.gridcolor1(gvpodetails);

                }
                else
                {
                    MessageBox.Show("DATA NOT FOUND!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }


            }


        }

        private void gvpodetails_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvpodetails.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvpodetails.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }

            lbltotalpoqty.Text = sumNumbers.ToString();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        { }

        private void btnPrevious_Click(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {

        }

        private void btnLast_Click(object sender, EventArgs e)
        {

        }

        private void txtitemname_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvpodetails_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvpodetails.Rows[e.RowIndex];


            if (tblrow.Cells["status"].Value.ToString().ToUpper() == "PENDING")
            {
                gvpodetails.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Red;

            }
            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "ISSUED")
            {
                gvpodetails.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;

            }

            else if (tblrow.Cells["status"].Value.ToString().ToUpper() == "CUT FINISH")
            {
                gvpodetails.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;
                gvpodetails.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.Green;
                gvpodetails.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Green;
                gvpodetails.Rows[e.RowIndex].Cells[0].Style.ForeColor = Color.White;
                gvpodetails.Rows[e.RowIndex].Cells[1].Style.ForeColor = Color.White;
                gvpodetails.Rows[e.RowIndex].Cells[2].Style.ForeColor = Color.White;
            }
        }
        public void GETCOLOR(object sender, EventArgs e)
        {
            TextBox a = (TextBox)sender;
            a.BackColor = Color.Bisque;
        }
        public void LEAVECOLOR(object sender, EventArgs e)
        {
            TextBox a = (TextBox)sender;
            a.BackColor = Color.White;
        }
        private void txtitemname_Enter(object sender, EventArgs e)
        {
            GETCOLOR(sender, e);
        }

        private void txtitemname_Leave(object sender, EventArgs e)
        {
            LEAVECOLOR(sender, e);

        }

        private void TXTBUYERORDERNO_TextChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.GetDispatchbyname("getdispatchsampletocustomerbyetfno", TXTBUYERORDERNO.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvpodetails.DataSource = dt;

                Common.gridcolor1(gvpodetails);

            }
        }

        private void txtsearchetno_TextChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.GetDispatchbyname("getpodetailsbyETNO", (txtsearchetno.Text));
            if (dt.Rows.Count > 0)
            {
                gvpodetails.DataSource = dt;

                Common.gridcolor1(gvpodetails);
            }
        }

        private void txtsearchetfno_TextChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.GetDispatchbyname("getpodetailsbyETFNO", (txtsearchetfno.Text));
            if (dt.Rows.Count > 0)
            {
                gvpodetails.DataSource = dt;
                Common.gridcolor1(gvpodetails);

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvpodetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvposummarychart_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            //search option 
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.GETPACKINGLIST("getpolist");
            //DataTable dtsum = new DataTable();
            //dtsum = bal.getposummarylist_search("summarypochart_all");

            if (dt.Rows.Count > 0)
            {
                if (chkusername.Checked == true)
                {
                    DataView dv12 = new DataView();
                    dv12 = dt.DefaultView;
                    dv12.RowFilter = "MERCHNAME= '" + comboBox1.Text.Trim().ToUpper() + "'";
                    dt = dv12.ToTable();
                }

                if (chkyear.Checked == true)
                {
                    DataView dv12 = new DataView();
                    dv12 = dt.DefaultView;
                    dv12.RowFilter = "year= '" + ddlyear.Text.Trim().ToUpper() + "'";
                    dt = dv12.ToTable();

                    //DataView dv12y = new DataView();
                    //dv12y = dtsum.DefaultView;
                    //dv12y.RowFilter = "year= '" + ddlyear.Text.Trim().ToUpper() + "'";
                    //dtsum = dv12y.ToTable();

                }
                if (chkbrandname.Checked == true)
                {
                    DataView dv12 = new DataView();
                    dv12 = dt.DefaultView;
                    dv12.RowFilter = "brandname= '" + ddlbrandname.Text.Trim().ToUpper() + "'";
                    dt = dv12.ToTable();

                    //DataView dv122 = new DataView();
                    //dv122 = dtsum.DefaultView;
                    //dv122.RowFilter = "brandname= '" + ddlbrandname.Text.Trim().ToUpper() + "'";
                    //dtsum = dv122.ToTable();

                }
                if (chketfno.Checked == true)
                {
                    DataView dv12 = new DataView();
                    dv12 = dt.DefaultView;
                    dv12.RowFilter = "etfno= '" + txtsearchetfno.Text.Trim().ToUpper() + "'";
                    dt = dv12.ToTable();

                    //DataView dv1211 = new DataView();
                    //dv1211 = dtsum.DefaultView;
                    //dv1211.RowFilter = "etfno= '" + txtsearchetfno.Text.Trim().ToUpper() + "'";
                    //dtsum = dv1211.ToTable();

                }
                if (chketno.Checked == true)
                {
                    DataView dv12 = new DataView();
                    dv12 = dt.DefaultView;
                    dv12.RowFilter = "etno= '" + txtsearchetno.Text.Trim().ToUpper() + "'";
                    dt = dv12.ToTable();

                    //DataView dv121 = new DataView();
                    //dv121 = dtsum.DefaultView;
                    //dv121.RowFilter = "etno= '" + txtsearchetno.Text.Trim().ToUpper() + "'";
                    //dtsum = dv121.ToTable();

                }
                if (chkbuyerorderno.Checked == true)
                {
                    DataView dv12 = new DataView();
                    dv12 = dt.DefaultView;
                    dv12.RowFilter = "buyerorderno= '" + TXTBUYERORDERNO.Text.Trim().ToUpper() + "'";
                    dt = dv12.ToTable();
                }
                if (chkdeleverywise.Checked == true)
                {
                    DataView dv12 = new DataView();
                    dv12 = dt.DefaultView;
                    dv12.RowFilter = "deleverywise= '" + cmbdeleverywise.Text.Trim().ToUpper() + "'";
                    dt = dv12.ToTable();
                }

                gvpodetails.DataSource = dt;
                Common.gridcolor1(gvpodetails);

                //gvposummarychart.DataSource = dtsum;
                //Common.gridcolor1(gvposummarychart);

            }
        }

        private void chkusername_CheckedChanged(object sender, EventArgs e)
        {
            if (chkusername.Checked == true)
            {
                comboBox1.Enabled = true;
                comboBox1.Focus();
            }
            else if (chkusername.Checked == false)
            {
                comboBox1.Enabled = false;
                comboBox1.Text = "";
            }
        }

        private void chketno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketno.Checked == true)
            {
                txtsearchetno.Enabled = true;
                txtsearchetno.Focus();
            }
            else if (chketno.Checked == false)
            {
                txtsearchetno.Enabled = false;
                txtsearchetno.Text = "";
            }
        }

        private void chketfno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketfno.Checked == true)
            {
                txtsearchetfno.Enabled = true;
                txtsearchetfno.Focus();
            }
            else if (chketfno.Checked == false)
            {
                txtsearchetfno.Enabled = false;
                txtsearchetfno.Text = "";
            }
        }

        private void chkdeleverywise_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdeleverywise.Checked == true)
            {
                cmbdeleverywise.Enabled = true;
                cmbdeleverywise.Focus();
            }
            else if (chkdeleverywise.Checked == false)
            {
                cmbdeleverywise.Enabled = false;
                cmbdeleverywise.Text = "";
            }
        }

        private void chkbuyerorderno_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbuyerorderno.Checked == true)
            {
                TXTBUYERORDERNO.Enabled = true;
                TXTBUYERORDERNO.Focus();
            }
            else if (chkbuyerorderno.Checked == false)
            {
                TXTBUYERORDERNO.Enabled = false;
                TXTBUYERORDERNO.Text = "";
            }
        }

        private void chkyear_CheckedChanged(object sender, EventArgs e)
        {
            if (chkyear.Checked == true)
            {
                ddlyear.Enabled = true;
                ddlyear.Focus();
            }
            else if (chkyear.Checked == false)
            {
                ddlyear.Enabled = false;
                ddlyear.Text = "";
            }
        }

        private void gvposummarychart_SelectionChanged(object sender, EventArgs e)
        {
            //decimal nextNumber = 0;
            //decimal sumNumbers = 0;

            //for (int i = 0; i < gvposummarychart.SelectedCells.Count; i++)
            //{
            //    try
            //    {
            //        nextNumber = Convert.ToDecimal(gvposummarychart.SelectedCells[i].Value.ToString());
            //        sumNumbers += nextNumber;
            //    }
            //    catch (Exception)
            //    {
            //        //throw;
            //    }
            //}

            //label1.Text = sumNumbers.ToString();

        }

        private void chkbrandname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbrandname.Checked == true)
            {
                ddlbrandname.Enabled = true;
                ddlbrandname.Focus();
            }
            else if (chkbrandname.Checked == false)
            {
                ddlbrandname.Enabled = false;
                ddlbrandname.Text = "";
            }
        }

        private void txtitemname_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.getallitemdetailsbyname_itemmaster("getpodetailsbypono_new", (txtitemname.Text));
                if (dt.Rows.Count > 0)
                {
                    gvpodetails.DataSource = dt;

                    Common.gridcolor1(gvpodetails);

                }
                else
                {
                    MessageBox.Show("DATA NOT FOUND!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtitemname.Focus();
                }
            }
        }

        private void txtsearchetno_TextChanged_1(object sender, EventArgs e)
        {

        }

    }
}
