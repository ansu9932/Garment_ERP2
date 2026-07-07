using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;
using System.IO;

namespace garment_erp2.Trims
{
    public partial class RESERVE_TRIMS_FROM_STOCK : Form
    {
        public RESERVE_TRIMS_FROM_STOCK()
        {
            InitializeComponent();
        }

        private void RESERVE_TRIMS_FROM_STOCK_Load(object sender, EventArgs e)
        {
            control_disable();
            Clear_Search();
            bind_merch();
            bind_reservestock();


        }

        private void bind_itemname()
        {
            //erpdbDataContext context = new erpdbDataContext();
            //System.Data.DataTable dt = new System.Data.DataTable();
            //dt = null;
            //var getsupplier = (from x in context.trimsreservefromstockbymerches
            //                   where x.suppliername != null
            //                   select new
            //                   {
            //                       x.supplierid,
            //                       x.suppliername
            //                   }).ToList();

            //if (getsupplier.Count() > 0)
            //{
            //    AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
            //    for (int i = 0; i < getsupplier.Count(); i++)
            //    {

            //        loc1.Insert(i, getsupplier[i].suppliername.ToString());
            //        //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
            //    }

            //    txtSupplierName.AutoCompleteCustomSource = loc1;
            //}
            //else { txtSupplierName.AutoCompleteCustomSource.Clear(); }
        }

        private void bind_merch()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = null;
            gvreservestockdetails.DataSource = dt;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpodetails("bindallmerch");
            if (dt.Rows.Count > 0)
            {
                ddlmerch.DataSource = dt;
                ddlmerch.DisplayMember = "username";
                ddlmerch.ValueMember = "username";
                ddlmerch.SelectedIndex = 0;
            }


        }
        public void control_enable()
        {
            txtcolor.Enabled = true;
            txtissuedremark.Enabled = true;
            txtitemname.Enabled = true;
            txtitemreferencename.Enabled = true;
            TXTRESERVEID.Enabled = true;
            TXTRESERVEID.Enabled = true;
            txtshaderefefence.Enabled = true;
            txtsize.Enabled = true;
            dateTimePicker1.Enabled = true;
            dateTimePicker2.Enabled = true;

        }
        public void control_disable()
        {
            txtcolor.Enabled = false;
            txtissuedremark.Enabled = true;
            txtitemname.Enabled = false;
            txtitemreferencename.Enabled = false;
            TXTRESERVEID.Enabled = false;
            TXTRESERVEID.Enabled = false;
            txtshaderefefence.Enabled = false;
            txtsize.Enabled = false;
            dateTimePicker1.Enabled = false;
            dateTimePicker2.Enabled = false;

        }
        public void Clear_Search()
        {
            txtcolor.Text = "";
            txtissuedremark.Text = "";
            txtitemname.Text = "";
            txtitemreferencename.Text = "";
            TXTRESERVEID.Text = "";
            TXTRESERVEID.Text = "";
            txtshaderefefence.Text = "";
            txtsize.Text = "";
            chkitemname.Checked = false;
            chkitemreference.Checked = false;
            chkmerch.Checked = false;
            chkreserveid.Checked = false;
            chkshaderefernece.Checked = false;
            chksize.Checked = false;
            chkdate.Checked = false;
        }

        private void bind_reservestock()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = null;
            gvreservestockdetails.DataSource = dt;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpodetails("getreservestockbymerch");
            if (dt.Rows.Count > 0)
            {
                gvreservestockdetails.DataSource = dt;
                gvreservestockdetails.Columns["username"].Frozen = true;

                gvreservestockdetails.EnableHeadersVisualStyles = false;

                gvreservestockdetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                gvreservestockdetails.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvreservestockdetails.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvreservestockdetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvreservestockdetails.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;
                gvreservestockdetails.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;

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

        }

        private void btnissued_Click(object sender, EventArgs e)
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
                        Int32 _ID = Convert.ToInt32(dr.Cells["ReservebyUserID"].Value);
                        BAL_booking bal = new BAL_booking();
                        dt = bal.GetPOSheet("getreservestockbymerchBYID", Convert.ToInt32(_ID));
                        if (dt.Rows.Count > 0)
                        {

                            trimsreservedissuedfromstock issued = new trimsreservedissuedfromstock()
                            {
                                issueddate = DateTime.Now,
                                issuedqty = Convert.ToInt32(dt.Rows[0]["reserveqty"].ToString()),
                                regid = Convert.ToInt32(Common.UserID),
                                remark = txtissuedremark.Text.Trim().ToString(),
                                reservestockid = _ID,
                            };
                            context.trimsreservedissuedfromstocks.InsertOnSubmit(issued);
                            context.SubmitChanges();
                            if (issued.trimsissuedreserve > 0)
                            {
                                updatestatus(_ID);

                                App_Code.trimsissuedfrombomitemlist B = new garment_erp2.App_Code.trimsissuedfrombomitemlist()
                                {
                                    bomitemid = Convert.ToInt32(dt.Rows[0]["bomitemid"].ToString()),
                                    datetime = DateTime.Now,
                                    grvitemid = Convert.ToInt32(dt.Rows[0]["grvitemid"].ToString()),
                                    issuedqty = Convert.ToInt32(Convert.ToInt32(dt.Rows[0]["reserveqty"].ToString())),
                                    poissuedstatus = "CLOSED",
                                    pono = dt.Rows[0]["pono"].ToString(),
                                    unitinqty = dt.Rows[0]["uom"].ToString(),
                                    username = Common.Username1,
                                    remark = txtissuedremark.Text.Trim().ToUpper(),
                                };
                                context.trimsissuedfrombomitemlists.InsertOnSubmit(B);
                                context.SubmitChanges();

                            }
                        }
                    }
                }
            }
            MessageBox.Show("selected reservedqty issued", "ISSUED FROM RESERVED STOCK ");
            bind_reservestock();
        }
        public void updatestatus(Int32 _reserveqty)
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.GetPOSheet("updatestatusfroreserveqty", Convert.ToInt32(_reserveqty));
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("ISSUED QTY Update Successfully", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //txtsearchlpono.Text = ""; txtsearchlpono.Focus();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvreservestockdetails.Rows)
            {

                dr.Cells[0].Value = true;

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvreservestockdetails.Rows)
            {

                dr.Cells[0].Value = false;

            }
        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dateTimePicker2.Enabled = true;
                dateTimePicker1.Enabled = true; dateTimePicker1.Focus();
            }
            else if (chkdate.Checked == false)
            {
                dateTimePicker2.Enabled = false;
                dateTimePicker1.Enabled = false;

            }
        }

        private void chkitemname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemname.Checked == true)
            {
                txtitemname.Enabled = true;
                txtitemname.Focus();
            }
            else if (chkitemname.Checked == false)
            {
                txtitemname.Enabled = false; txtitemname.Text = "";
            }
        }

        private void chkitemreference_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemreference.Checked == true)
            {
                txtitemreferencename.Enabled = true;
                txtitemreferencename.Focus();
            }
            else if (chkitemreference.Checked == false)
            {
                txtitemreferencename.Enabled = false;
                txtitemreferencename.Text = "";
            }
        }

        private void chkshaderefernece_CheckedChanged(object sender, EventArgs e)
        {
            if (chkshaderefernece.Checked == true)
            {
                txtshaderefefence.Enabled = true; txtshaderefefence.Focus();
            }
            else if (chkshaderefernece.Checked == false)
            {
                txtshaderefefence.Enabled = false; txtshaderefefence.Text = "";
            }
        }

        private void chkreserveid_CheckedChanged(object sender, EventArgs e)
        {
            if (chkreserveid.Checked == true)
            {
                TXTRESERVEID.Enabled = true; TXTRESERVEID.Focus();
            }
            else if (chkreserveid.Checked == false)
            {
                TXTRESERVEID.Enabled = false;
                TXTRESERVEID.Text = "";
            }
        }

        private void chksize_CheckedChanged(object sender, EventArgs e)
        {
            if (chksize.Checked == true)
            {
                txtsize.Enabled = true; txtsize.Focus();
            }
            else if (chksize.Checked == false)
            {
                txtsize.Enabled = false; txtsize.Text = "";
            }
        }

        private void chkcolor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcolor.Checked == true)
            {
                txtcolor.Enabled = true; txtcolor.Focus();
            }
            else if (chkcolor.Checked == false)
            {
                txtcolor.Enabled = false; txtcolor.Text = "";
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
        public void gettotalqty(DataTable dt)
        {
            lbltotal.Text = "0";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                lbltotal.Text = Convert.ToString(Convert.ToInt32(lbltotal.Text) + Convert.ToDouble(dt.Rows[i]["reserveqty"].ToString()));
            }
            //RS_N2W1 rs = new RS_N2W1();
            //lbltotalqtyinword.Text = rs.changeNumericToWords((lbltoalqty.Text)).ToUpper();
        }
        private void btnsearchreservestock_Click(object sender, EventArgs e)
        {
            //search reserve from stock

            System.Data.DataTable dt = new System.Data.DataTable();
            dt = null;
            gvreservestockdetails.DataSource = dt;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpodetails("getreservestockbymerch");
            if (dt.Rows.Count > 0)
            {
                //gvreservestockdetails.DataSource = dt;
                if (chkdate.Checked == true)
                {
                    dt = bal.SerchTrimsDatewise("searhcdatewisereservestock", dateTimePicker1.Text, dateTimePicker2.Text);
                }
                if (txtitemname.Text != "")
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "itemname= '" + txtitemname.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (txtitemreferencename.Text != "")
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "itemreferencename= '" + txtitemreferencename.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (txtshaderefefence.Text != "")
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "shadereferencename= '" + txtshaderefefence.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (TXTRESERVEID.Text != "")
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "ReservebyUserid= '" + TXTRESERVEID.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (txtsize.Text != "")
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "size= '" + txtsize.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (txtcolor.Text != "")
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "color= '" + txtcolor.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }

                if (ddlmerch.Text != "")
                {
                    if (chkmerch.Checked == true)
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "username= '" + ddlmerch.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();
                    }
                }
                gvreservestockdetails.DataSource = dt;
                gvreservestockdetails.Columns["username"].Frozen = true;

                gvreservestockdetails.EnableHeadersVisualStyles = false;

                gvreservestockdetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                gvreservestockdetails.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvreservestockdetails.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvreservestockdetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvreservestockdetails.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;
                gvreservestockdetails.RowHeadersDefaultCellStyle.BackColor = Color.LightGray;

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

                gettotalqty(dt);
            }

        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            Clear_Search();
            bind_reservestock();
        }

        private void RESERVE_TRIMS_FROM_STOCK_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }
        }

        private void ddlmerch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void lbltotal_Click(object sender, EventArgs e)
        {

        }

        private void TXTRESERVEID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearchreservestock.PerformClick();
            }
        }

        private void btnreserveprint_Click(object sender, EventArgs e)
        {
            //getdateonoutlookexpress();
            //getexcell();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(gvreservestockdetails, sfd.FileName);
            }
            MessageBox.Show("Data Exported");
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvreservestockdetails.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvreservestockdetails.Rows.Count - 1; i++)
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


    }
}
