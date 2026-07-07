using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class bookinglist : Form
    {
        garment_erp2.App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
        DataTable dtmain = new DataTable();
        public bookinglist()
        {
            InitializeComponent();
        }

        private void bookinglist_Load(object sender, EventArgs e)
        {
            Control_disable();
            bind_brandname();
            bind_bookno();
            bind_stylename();
            bind_getdetails1();
        }

        private void Control_disable()
        {
            dtppdate.Enabled = false;
            dtppdate1.Enabled = false;
            ddlbooking.Enabled = false;
            ddlbrandname1.Enabled = false;
            txtstylename.Enabled = false;
        }

        private void bind_stylename()
        {
            DataTable dt = new DataTable();
            //txtstylename.Items.Clear();
            BAL_booking bal = new BAL_booking();
            dt = bal.GetPOSheet("getstylename", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                txtstylename.DataSource = dt;
                txtstylename.DisplayMember = "buyerstyleno";
                txtstylename.ValueMember = "buyerstyleno";
            }
        }

        private void bind_bookno()
        {
            DataTable dt = new DataTable();
            //ddlbooking.Items.Clear();
            BAL_booking bal = new BAL_booking();
            dt = bal.GetPOSheet("getbookingnumberfromorder", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                ddlbooking.DataSource = dt;
                ddlbooking.DisplayMember = "bookno";
                ddlbooking.ValueMember = "bookno";
            }
        }
        private void bind_booknobyid(Int32 _bookno)
        {
            DataTable dt = new DataTable();
            ddlbooking.Items.Clear();
            BAL_booking bal = new BAL_booking();
            dt = bal.GetPOSheet("getdetailsbybookno1", _bookno);
            gvbookinglist.DataSource = dt;

        }
        private void bind_booknobystylename(string stylename)
        {
            bind_bookno();
            DataTable dt = new DataTable();
            //ddlbooking.Items.Clear();
            BAL_booking bal = new BAL_booking();
            dt = bal.GetSizechartcolorwise("getbookingnumberfromorderbystyleno", stylename, Common.UserID);
            ddlbooking.DataSource = dt;
            ddlbooking.DisplayMember = "bookno";
            ddlbooking.ValueMember = "bookno";

            //bind_getdetails(Convert.ToInt32(ddlbooking.Text));
        }
        private void bind_bookno_styleno(string brandname)
        {
            DataTable dt = new DataTable();
            //ddlbooking.Items.Clear();
            BAL_booking bal = new BAL_booking();
            dt = bal.GetSizechartcolorwise("getbookingnumberfromorderbybrandname", brandname, Common.UserID);
            ddlbooking.DataSource = dt;
            ddlbooking.DisplayMember = "bookno";
            ddlbooking.ValueMember = "bookno";
            txtstylename.DataSource = dt;
            txtstylename.DisplayMember = "buyerstyleno";
            txtstylename.ValueMember = "buyerstyleno";
            //bind_getdetails(Convert.ToInt32(ddlbooking.Text));
        }
        public void bind_getdetails(Int32 _bookno)
        {
            gvbookinglist.DataSource = null;

            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.GetPOSheet("getdetailsbybookno1", _bookno);
            gvbookinglist.DataSource = dt;

        }
        public void bind_getdetails1()
        {
            gvbookinglist.DataSource = null;

            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.GetPOSheet("getdetailsbybookno11", Common.UserID);
            gvbookinglist.DataSource = dt;

            dtmain = dt;

            //gvbookinglist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            //gvbookinglist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            //gvbookinglist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            //gvbookinglist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            //gvbookinglist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            //gvbookinglist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            //gvbookinglist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            //this.gvbookinglist.GridColor = Color.Black;
            //this.gvbookinglist.BorderStyle = BorderStyle.FixedSingle;
            //this.gvbookinglist.CellBorderStyle =
            //    DataGridViewCellBorderStyle.Single;
            //this.gvbookinglist.RowHeadersBorderStyle =
            //    DataGridViewHeaderBorderStyle.Single;
            //this.gvbookinglist.ColumnHeadersBorderStyle =
            //    DataGridViewHeaderBorderStyle.Single;

            setdatagridview();
        }
        public void setdatagridview()
        {
            gvbookinglist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            gvbookinglist.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            gvbookinglist.AllowUserToOrderColumns = true;

            gvbookinglist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvbookinglist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvbookinglist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvbookinglist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvbookinglist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvbookinglist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvbookinglist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvbookinglist.GridColor = Color.Black;
            this.gvbookinglist.BorderStyle = BorderStyle.FixedSingle;
            this.gvbookinglist.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvbookinglist.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvbookinglist.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;


        }
        private void bind_brandname()
        {
            DataTable dt = new DataTable();
            ddlbrandname1.Items.Clear();
            BAL_booking bal = new BAL_booking();
            dt = bal.GetPOSheet("getbrandnamefromsorders", Common.UserID);

            if (dt.Rows.Count > 0)
            {
                ddlbrandname1.DataSource = dt;
                ddlbrandname1.DisplayMember = "Brandname";
                ddlbrandname1.ValueMember = "Brandname";
            }

        }

        private void txtstylename_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chkitemname.Checked == true)
            {
                if (txtstylename.Text != "" && txtstylename.Text != null && txtstylename.Text != "System.Data.DataRowView")
                {
                    bind_booknobystylename(txtstylename.Text.Trim().ToString());
                    btnsearch.PerformClick();
                }
            }

        }

        private void txtstylename_SelectedValueChanged(object sender, EventArgs e)
        {


        }

        private void ddlbrandname1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chkbrandname.Checked == true)
            {
                if (ddlbrandname1.Text != "" && ddlbrandname1.Text != null && ddlbrandname1.Text != "System.Data.DataRowView")
                {
                    bind_bookno_styleno(ddlbrandname1.Text.Trim().ToString());
                    btnsearch.PerformClick();
                }
            }
        }

        private void ddlbooking_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbooking.Text != "" && ddlbooking.Text != null && ddlbooking.Text != "System.Data.DataRowView")
            {

                bind_getdetails(Convert.ToInt32(ddlbooking.Text.Trim().ToString()));
                btnsearch.PerformClick();
            }
        }

        private void btndeactive_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to view all details this record?", "View Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    int i = 0;
                    foreach (DataGridViewRow dr in gvbookinglist.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                        }
                    }
                    if (i > 1)
                    {
                        if (DialogResult.OK == MessageBox.Show("Select only one record to view details", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                            foreach (DataGridViewRow dr in gvbookinglist.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    dr.Cells[0].Value = null;
                                }
                            }
                    }
                    else
                    {
                        foreach (DataGridViewRow dr in gvbookinglist.Rows)
                        {
                            if (dr.Cells[0].Value != null)
                            {
                                //dr.Cells[1].Value.ToString();

                                sample.bookingviewlist t = new bookingviewlist();
                                t.booking = Convert.ToInt32(dr.Cells[1].Value.ToString());
                                t.Show();
                                this.Close();
                                //TRIMS.forstcastbookingview T = new forstcastbookingview();
                                //T.PurchaseID = Convert.ToInt32(dr.Cells["lpono"].Value.ToString());
                                //T.suppliername = (dr.Cells["suppliername"].Value.ToString());
                                //T.remark = (dr.Cells["remark"].Value.ToString());
                                //T.Show();
                                //this.Close();

                            }
                        }
                    }

                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dtppdate.Enabled = true; dtppdate1.Enabled = false; dtppdate.Focus();      
            }
            else if (chkdate.Checked == false)
            {
                dtppdate.Enabled = false; dtppdate1.Enabled = false;
            }
        }

        private void chkitemname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemname.Checked == true)
            {
                txtstylename.Enabled = true; txtstylename.Focus();
            }
            else if (chkitemname.Checked == false)
            {
                txtstylename.Enabled = false; txtstylename.Text = "";
            }
        }

        private void chkbrandname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbrandname.Checked == true)
            {
                ddlbrandname1.Enabled = true; ddlbrandname1.Focus();
            }
            else if (chkbrandname.Checked == false)
            {
                ddlbrandname1.Enabled = false;
            }
        }

        private void chkbooking_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbooking.Checked == true)
            {

                ddlbooking.Enabled = true; ddlbooking.Focus();
            }
            else if (chkbooking.Checked == false)
            {
                ddlbooking.Enabled = false;
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            bind_bookno();
            bind_stylename();
            bind_getdetails1();
        }

        private void ddlbrandname1_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    //btnDelete_Click
            //    this.btnDelete.PerformClick();
            //}

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            gvbookinglist.DataSource = null;

            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.GetPOSheet("getdetailsbybookno11", Common.UserID);
            dtmain = dt;

            if (chkdate.Checked == true)
            {
                dt = bal.IU_fabricdetailsdatewise1("samplesearhcdatewisebuyerorders", Convert.ToDateTime(dtppdate.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dtppdate1.Text).ToString("dd/MMMM/yyyy"),Common.UserID);
            }
            if (chkbrandname.Checked == true)
            {
                DataView dv111 = new DataView();
                dv111 = dtmain.DefaultView;
                dv111.RowFilter = "brandname='" + ddlbrandname1.Text.Trim().ToUpper() + "'";
                dt = dv111.ToTable();
            }
            if (chkitemname.Checked == true)
            {
                DataView dv111 = new DataView();
                dv111 = dtmain.DefaultView;
                dv111.RowFilter = "buyerstyleno='" + txtstylename.Text.Trim().ToUpper() + "'";
                dt = dv111.ToTable();
            }
            if (chkbooking.Checked == true)
            {
                DataView dv111 = new DataView();
                dv111 = dtmain.DefaultView;
                dv111.RowFilter = "bookno='" + ddlbooking.Text.Trim().ToUpper() + "'";
                dt = dv111.ToTable();
            }

            dtmain = dt;
            gvbookinglist.DataSource = dt;

            dtmain = dt;
            gvbookinglist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvbookinglist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvbookinglist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvbookinglist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvbookinglist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvbookinglist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvbookinglist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvbookinglist.GridColor = Color.Black;
            this.gvbookinglist.BorderStyle = BorderStyle.FixedSingle;
            this.gvbookinglist.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvbookinglist.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvbookinglist.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }

        private void btnedit_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to edit this record?", "Edit Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    int i = 0;
                    foreach (DataGridViewRow dr in gvbookinglist.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                        }
                    }
                    if (i > 1)
                    {
                        if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                            foreach (DataGridViewRow dr in gvbookinglist.Rows)
                            {
                                if (dr.Cells[0].Value != null)
                                {
                                    dr.Cells[0].Value = null;
                                }
                            }
                    }
                    else
                    {
                        foreach (DataGridViewRow dr in gvbookinglist.Rows)
                        {
                            if (dr.Cells[0].Value != null)
                            {
                                //dr.Cells[1].Value.ToString();
                                sample.buyerorder b = new buyerorder();
                                b.mode = "EDIT";
                                b._bookno = Convert.ToInt32(dr.Cells["bookno"].Value.ToString());
                                b.Show();
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }
        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvbookinglist.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }
    }
}
