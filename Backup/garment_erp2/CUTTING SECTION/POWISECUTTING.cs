using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.CUTTING_SECTION
{
    public partial class POWISECUTTING : Form
    {
        public POWISECUTTING()
        {
            InitializeComponent();
        }

        private void POWISECUTTING_Load(object sender, EventArgs e)
        {
            BIND_POCUTQTY();
        }

        private void BIND_POCUTQTY()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.Getsubcategorynamebyid22("GETPOWISEMARKERLIST");
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor1(dataGridView1);

            }
        }

        private void txtpono_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dataGridView1.DataSource = null;
            dt = bal.getallitemdetailsbyname_itemmaster("GETPOWISEMARKERLISTbypono", txtpono.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor1(dataGridView1);

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Int32 _ITEMID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["markerid"].Value.ToString());
            if (_ITEMID > 0)
            {
                NEWMARKERFORMAT c = new NEWMARKERFORMAT();
                c._mid = _ITEMID;
                this.Close();
                c.WindowState = FormWindowState.Maximized;
                c.Show();
            }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }
        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            //if (CHKDAILYREPORT.Checked == false)
            //{
            //    Int32 _ITEMID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["markerid"].Value.ToString());
            //    if (_ITEMID > 0)
            //    {
            //        NEWMARKERFORMAT c = new NEWMARKERFORMAT();
            //        c._mid = _ITEMID;
            //        this.Close();
            //        c.WindowState = FormWindowState.Maximized;
            //        c.Show();
            //    }
            //}
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            Int32 _lpono = 0;
            if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Final Cutting Report?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                DataTable dsmainprint = new DataTable();
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();
                dsmainprint = null;
                BAL_booking bal = new BAL_booking();
                dsmainprint = bal._getsummaryreport_cuttingdept("getsummaryreport_cuttingdept", (txtpono.Text.Trim()));

                if (dsmainprint.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report("Copy of Copy of finalcuttingreport", "", dsmainprint, "L");
                    r.Show();
                }
                this.Enabled = true;


            }
        }

        private void CHKDAILYREPORT_CheckedChanged(object sender, EventArgs e)
        {
            //if (CHKDAILYREPORT.Checked == true)
            //{
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dt = new DataTable();
            //    dt = bal.BINDDDL2_username("getdailycuttinglist");
            //    if (dt.Rows.Count > 0)
            //    {
            //        dataGridView1.DataSource = dt;
            //        Common.gridcolor2(dataGridView1);

            //    }

            //}
            //else { dataGridView1.DataSource = null; }
        }

        private void chkoperationwiselayqty_CheckedChanged(object sender, EventArgs e)
        {
            if (chkoperationwiselayqty.Checked == true)
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = null;
                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();

                dt = bal.getallitemdetailsbyname_itemmaster("GETPOWISEMARKERLISTbypono", txtpono.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor1(dataGridView1);
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    dataGridView1.Columns.Add(btn);
                    btn.HeaderText = "OperationAllocation";
                    btn.Text = "Click Me";
                    btn.Name = "btnupdatelayqty";
                    btn.Width = 120;
                    btn.UseColumnTextForButtonValue = true;

                }
            }
            else
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = null;
                dataGridView1.DataSource = null;
                dt = bal.getallitemdetailsbyname_itemmaster("GETPOWISEMARKERLISTbypono", txtpono.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    Common.gridcolor1(dataGridView1);

                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            if (chkoperationwiselayqty.Checked == true)
            {
                if (e.ColumnIndex == dataGridView1.Columns["btnupdatelayqty"].Index && e.RowIndex >= 0)
                {
                    //gvmerchbuyerenquirylist.DataSource = null;
                    Int32 _id = 0;
                    _id = Convert.ToInt32(dataGridView1["markerid", e.RowIndex].Value.ToString());

                    string _pono = string.Empty;
                    _pono = (dataGridView1["pono", e.RowIndex].Value.ToString());

                    CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE f = new garment_erp2.CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE();
                    f._PONO = (dataGridView1["pono", e.RowIndex].Value.ToString());
                    f._MID = Convert.ToInt32(dataGridView1["markerid", e.RowIndex].Value.ToString());
                    this.Close();
                    f.Show();

                }
            }
            else if (e.ColumnIndex == dataGridView1.Columns["btncuttngmarkerprint"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(dataGridView1["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (dataGridView1["pono", e.RowIndex].Value.ToString());

                bal = new BAL_booking();
                DataTable merge = new DataTable();
                DataTable dsmainprint = new DataTable();

                dsmainprint = bal.GETCUTTINGREPORT("GETCUTTINGREPORT", (_pono));

                if (dsmainprint.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report("Copy (2) of Copy of cuttinglaypapaperreport", "", dsmainprint, "L");
                    r.Show();
                }


            }
            else if (e.ColumnIndex == dataGridView1.Columns["btncuttngmarkerprint1"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(dataGridView1["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (dataGridView1["pono", e.RowIndex].Value.ToString());

                string _color = string.Empty;
                _color = (dataGridView1["color", e.RowIndex].Value.ToString());

                bal = new BAL_booking();
                DataTable dsmainprint = new DataTable();
                dsmainprint = bal.GETPACKINGLISTbyhitidandponoinseam("finalcutqtyprint_markerqty", Convert.ToInt32(_id), _pono.Trim(), _color.Trim());

                if (dsmainprint.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report("Copy of finalcuttingreport", "", dsmainprint, "L");
                    r.Show();
                }


            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (chkmergepo.Checked == false)
            {
                Int32 _lpono = 0;
                if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Final Cutting Report?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    DataTable dsmainprint = new DataTable();
                    this.Text = this.Text + "     [Searching Please Wait...]    ";
                    this.Enabled = false;
                    System.Data.DataTable dtreport = new System.Data.DataTable();
                    dsmainprint = null;
                    BAL_booking bal = new BAL_booking();
                    DataTable merge = new DataTable();

                    dsmainprint = bal.GETCUTTINGREPORT("GETCUTTINGREPORT", (txtpono.Text.Trim()));

                    if (dsmainprint.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report("Copy (2) of Copy of cuttinglaypapaperreport", "", dsmainprint, "L");
                        r.Show();
                    }
                    this.Enabled = true;

                }
            }
            else
            {
                Int32 _lpono = 0;
                if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Final Cutting Report?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    DataTable dsmainprint = new DataTable();
                    this.Text = this.Text + "     [Searching Please Wait...]    ";
                    this.Enabled = false;
                    System.Data.DataTable dtreport = new System.Data.DataTable();
                    dsmainprint = null;
                    BAL_booking bal = new BAL_booking();
                    DataTable merge = new DataTable();
                    foreach (DataGridViewRow dr in dataGridView1.Rows)
                    {
                        dsmainprint = bal.GETCUTTINGREPORT("GETCUTTINGREPORT", (dr.Cells["pono"].Value.ToString()));
                        merge.Merge(dsmainprint);
                    }

                    if (merge.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report("Copy (2) of Copy of cuttinglaypapaperreport", "", merge, "L");
                        r.Show();
                    }
                    this.Enabled = true;

                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dt = bal.GetcuttingReport_SummaryList_DATE_FROM_TO("GETPOWISEMARKERLISTbypono_fromandto", Convert.ToDateTime(dateTimePicker1.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dateTimePicker2.Text.Trim()).ToString("dd/MMM/yyyy"));
            if (dt.Rows.Count > 0)
            {

                dataGridView1.DataSource = dt;
                Common.gridcolor2(dataGridView1);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                dataGridView1.Columns.Add(btn);
                btn.HeaderText = "markercuttigprint";
                btn.Text = "CUTTING MARKER PRINT";
                btn.Name = "btncuttngmarkerprint";
                btn.Width = 220;
                btn.UseColumnTextForButtonValue = true;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                dataGridView1.Columns.Add(btn1);
                btn1.HeaderText = "cuttingprint";
                btn1.Text = "CUTTING REPORT PRINT";
                btn1.Name = "btncuttngmarkerprint1";
                btn1.Width = 220;
                btn1.UseColumnTextForButtonValue = true;

            }
        }
    }
}
