using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.fabric
{
    public partial class fabricreservedfromstockbymerch : Form
    {
        DataTable dtmain = new DataTable();
        public fabricreservedfromstockbymerch()
        {
            InitializeComponent();
        }

        private void fabricreservedfromstockbymerch_Load(object sender, EventArgs e)
        {
            Control_Disable();
            BIND_FABRIC_RESERVED();
            bind_merch();

        }
        private void bind_merch()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("findusernamefabricreservedfromstockbymerch");
            if (dt.Rows.Count > 0)
            {
                ddlmerch.DataSource = dt;
                ddlmerch.DisplayMember = "username";
                ddlmerch.ValueMember = "username";
                ddlmerch.SelectedIndex = 0;
            }


        }
        private void Control_Disable()
        {
            TXTCOLOR.Enabled = false;
            TXTETFNO.Enabled = false;
            TXTLPONO.Enabled = false;
            dateTimePicker1.Enabled = false;
            dateTimePicker2.Enabled = false;

        }

        private void BIND_FABRIC_RESERVED()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //updatestatusfroreserveqty_fabric
            dt = bal.Getpklist("fabricreservedfromstockbymerch");
            if (dt.Rows.Count > 0)
            {
                gvreservestockdetails.DataSource = dt;
                dtmain = dt;
            }
            else
            {
                dtmain = null;
                gvreservestockdetails.DataSource = dt;
                MessageBox.Show("NO RECORDS FOUND!");
            }

            gvreservestockdetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            gvreservestockdetails.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            gvreservestockdetails.AllowUserToOrderColumns = true;
            

            gvreservestockdetails.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvreservestockdetails.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvreservestockdetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvreservestockdetails.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvreservestockdetails.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvreservestockdetails.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvreservestockdetails.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvreservestockdetails.GridColor = Color.Black;
            this.gvreservestockdetails.BorderStyle = BorderStyle.FixedSingle;
            this.gvreservestockdetails.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvreservestockdetails.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvreservestockdetails.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dateTimePicker1.Enabled = true; dateTimePicker2.Enabled = true;
                dateTimePicker1.Focus();
            }
            else if (chkdate.Checked == false)
            {
                dateTimePicker1.Enabled = false; dateTimePicker2.Enabled = false;

            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                TXTLPONO.Enabled = true; TXTLPONO.Text = ""; TXTLPONO.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                TXTLPONO.Enabled = false; TXTLPONO.Text = "";
            }
        }

        private void chkitemname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemname.Checked == true)
            {

                TXTETFNO.Enabled = true; TXTETFNO.Text = ""; TXTETFNO.Focus();
            }
            else if (chkitemname.Checked == false)
            {
                TXTETFNO.Enabled = false; TXTETFNO.Text = "";
            }
        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcolor.Checked == true)
            {

                TXTCOLOR.Enabled = true; TXTCOLOR.Text = ""; TXTCOLOR.Focus();
            }
            else if (chkcolor.Checked == false)
            {
                TXTCOLOR.Enabled = false; TXTCOLOR.Text = "";
            }
        }

        private void chkmerch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmerch.Checked == true)
            {

                ddlmerch.Enabled = true; ddlmerch.Focus();
            }
            else if (chkmerch.Checked == false)
            {
                ddlmerch.Enabled = false;
            }
        }

        private void btnsearchreservestock_Click(object sender, EventArgs e)
        {
            //SEARCH FABRIC RESERVED FROM STOCK
            if (chkmerch.Checked == true)
            {
                DataView dv = new DataView();
                dv = dtmain.DefaultView;
                dv.RowFilter = "username= '" + ddlmerch.Text.Trim().ToUpper() + "'";
                dtmain = dv.ToTable();
            }

            gvreservestockdetails.DataSource = dtmain;
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            Control_Disable(); BIND_FABRIC_RESERVED();
        }

        private void gvreservestockdetails_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvreservestockdetails.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvreservestockdetails.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            lbltotal.Text = sumNumbers.ToString();

        }

        private void btnreserveprint_Click(object sender, EventArgs e)
        {
            //print option for reserveqty from stock 

            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    this.Text = this.Text + "     [Searching Please Wait...]";
                    this.Enabled = false;
                    System.Data.DataTable dtreport = new System.Data.DataTable();

                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    Int32 i = 0;
                    foreach (DataGridViewRow dr in gvreservestockdetails.Rows)
                    {

                        if (dr.Cells[0].Value != null)
                        {
                            i += 1;
                            Int32 _bomitemid = Convert.ToInt32(dr.Cells["ReserveID"].Value.ToString());
                            dt = bal.Getsubcategorynamebyid("fabricreservedfromstockbymerchbyreserveid", _bomitemid);
                            dtreport.Merge(dt);

                        }
                    }
                    if (i == 0)
                    {
                        dtreport = dtmain;
                    }
                    if (dtreport.Rows.Count > 0)
                    {

                        this.Text = "FABRIC RESERVED FROM STOCK ";
                        this.Enabled = true;

                        rptViewer r = new rptViewer();
                        r.View_Report("FABRICRESERVEDFROMSTOCK", "", dtreport, "L");
                        r.Show();
                    }
                    else
                    {
                        this.Text = "FABRIC RESERVED FROM STOCK ";
                        this.Enabled = true;

                        MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                }

            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //ISSUED FROM STOCK 

            erpdbDataContext context = new erpdbDataContext();
            //Int32 _id = Convert.ToInt32(e.CommandArgument.ToString());
            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO ISSUED QTY FROM STOCK?", "Alert?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                System.Data.DataTable dt = new System.Data.DataTable();
                dt = null;

                foreach (DataGridViewRow dr in gvreservestockdetails.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added RESEVVESTOCKID
                    {
                        Int32 _ID = Convert.ToInt32(dr.Cells["ReserveID"].Value);
                        BAL_booking bal = new BAL_booking();
                        dt = bal.IU_fabricdetails3("getfabricreservedfromstockdetailsbyreservedid", Convert.ToInt32(_ID));
                        if (dt.Rows.Count > 0)
                        {

                            App_Code.fabricreservedfromstocklist issued = new garment_erp2.App_Code.fabricreservedfromstocklist()
                            {
                                issueddate = DateTime.Now,
                                issuedqty = Convert.ToInt32(dt.Rows[0]["ReserveQty"].ToString()),
                                regid = Convert.ToInt32(Common.UserID),
                                remark = textBox1.Text.Trim().ToString(),
                                reservedid = _ID,

                            };
                            context.fabricreservedfromstocklists.InsertOnSubmit(issued);
                            context.SubmitChanges();
                            if (issued.fabricissuedid > 0)
                            {
                                updatestatus(_ID);
                            }
                            //if (issued.trimsissuedreserve > 0)
                            //{
                            //    updatestatus(_ID);
                            //}
                        }
                    }
                }
            }
            MessageBox.Show("selected reservedqty issued", "ISSUED FROM RESERVED STOCK ");
            //bind_reservestock();
            BIND_FABRIC_RESERVED();
        }
        public void updatestatus(Int32 _reserveqty)
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.IU_fabricdetails3("updatestatusfroreserveqty_fabric", Convert.ToInt32(_reserveqty));
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("ISSUED QTY Update Successfully", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //txtsearchlpono.Text = ""; txtsearchlpono.Focus();
            }

        }
    }
}
