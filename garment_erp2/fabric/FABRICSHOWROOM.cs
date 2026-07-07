using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabric
{
    public partial class FABRICSHOWROOM : Form
    {
        DataTable dtmain = new DataTable();
        DataTable dtmain1 = new DataTable();

        public FABRICSHOWROOM()
        {
            InitializeComponent();
        }

        private void FABRICSHOWROOM_Load(object sender, EventArgs e)
        {
            tabPage3.Text = "HISTRY OF ETF DETAILS";
            Control_disable();
            bind_suppliername();
            //bind_etfno();
            bind_categoryname();
            bind_subcategoryname();
            bind_counterref();
            bind_composition();
            bind_fabricproductname();
            bind_finishingtyep(); bind_artno();
            //Bind_Grid();
        }

        private void bind_fabricproductname()
        {
            BO_Add_Fabric objfeb = new BO_Add_Fabric();
            BAL_Add_Febric balfeb = new BAL_Add_Febric();
            DataTable dt = new DataTable();
            dt = balfeb.selectall_febproduct("selectall_febproduct", objfeb);
            AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
            if (dt.Rows.Count > 0)
            {
                txtfabricproducttype.DataSource = dt;
                txtfabricproducttype.DisplayMember = "febproudctname";
                txtfabricproducttype.ValueMember = "febproudctname";

                //for (int i = 0; i < dt.Rows.Count; i++)
                //{
                //    loc1.Insert(i, dt.Rows[i]["febproudctname"].ToString());
                //    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                //}
                //txtfabricproducttype.AutoCompleteCustomSource = loc1;

            }
        }

        private void bind_counterref()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
            dt = bal.IU_fabricdetails1("allcounterref");
            if (dt.Rows.Count > 0)
            {

                txtcounterref.DataSource = dt;
                txtcounterref.DisplayMember = "counteretf";
                txtcounterref.ValueMember = "counteretf";

                //for (int i = 0; i < dt.Rows.Count; i++)
                //{
                //    loc1.Insert(i, dt.Rows[i]["counteretf"].ToString());
                //    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                //}
                //txtcounterref.AutoCompleteCustomSource = loc1;

            }
        }

        private void bind_etfno()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
            dt = bal.IU_fabricdetails1("alletfno");
            if (dt.Rows.Count > 0)
            {
                txtetfno.DataSource = dt;
                txtetfno.DisplayMember = "etfno";
                txtetfno.ValueMember = "etfno";
                //for (int i = 0; i < dt.Rows.Count; i++)
                //{
                //    loc1.Insert(i, dt.Rows[i]["etfno"].ToString());
                //    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                //}
                //txtetfno.AutoCompleteCustomSource = loc1;

            }
        }
        private void bind_suppliername()
        {
            BO_Add_Supplierdetail objsup = new BO_Add_Supplierdetail();
            BAL_Add_Supplierdetail balsup = new BAL_Add_Supplierdetail();
            DataTable dt = new DataTable();
            AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
            dt = balsup.selectall("selectall", objsup);
            if (dt.Rows.Count > 0)
            {
                txtSupplierName.DataSource = dt;
                txtSupplierName.DisplayMember = "suppliername";
                txtSupplierName.ValueMember = "suppliername";
                //for (int i = 0; i < dt.Rows.Count; i++)
                //{
                //    loc1.Insert(i, dt.Rows[i]["suppliername"].ToString());
                //    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                //}
                //txtSupplierName.AutoCompleteCustomSource = loc1;

            }
        }

        private void bind_composition()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("getcomposition");
            AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
            txtcomposition.DataSource = dt;
            txtcomposition.DisplayMember = "composition";
            txtcomposition.ValueMember = "composition";

        }

        private void bind_artno()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.getartno("getartno");

            ddlartno.DataSource = dt;
            ddlartno.DisplayMember = "artno";
            ddlartno.ValueMember = "artno";

        }

        private void bind_finishingtyep()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("getfinishtype");
            AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();

            txtfinishingtype.DataSource = dt;
            txtfinishingtype.DisplayMember = "finishtype";
            txtfinishingtype.ValueMember = "finishtype";

            ////for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    loc1.Insert(i, dt.Rows[i][0].ToString());
            //    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
            //}
            //txtfinishingtype.AutoCompleteCustomSource = loc1;

        }

        private void bind_subcategoryname()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("getsubcategoryname_showroom");
            AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();

            txtsubcategoryname.DataSource = dt;
            txtsubcategoryname.DisplayMember = "subcategoryname";
            txtsubcategoryname.ValueMember = "subcategoryname";

            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    loc1.Insert(i, dt.Rows[i]["subcategoryname"].ToString());
            //    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
            //}

            //txtsubcategoryname.AutoCompleteCustomSource = loc1;

        }

        private void bind_categoryname()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("getcategoryname_showroom");

            //AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    loc1.Insert(i, dt.Rows[i][0].ToString());
            //    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
            //}
            //txtcategoryname.AutoCompleteCustomSource = loc1;

            txtcategoryname.DataSource = dt;
            txtcategoryname.DisplayMember = "categoryname";
            txtcategoryname.ValueMember = "categoryname";

        }

        private void Bind_Grid()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            gvshowroom.DataSource = null;

            //if (rbtall.Checked == true)
            //{
            if (chketfno.Checked == true)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                dt = null;
                dt = balacc.checklist_pomislist111("getallshowroomBYETFNO", (txtetfno.Text.Trim()));
                dtmain = dt;
            }
            else if (chkdate.Checked == true)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                dt = null;
                dt = balacc.checklist_pomislist112("getallshowroomBYdatewise", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"));
                dtmain = dt;
            }
            else
            {
                dt = bal.Getpklist("getallshowroom");
                if (dt != null && dt.Rows.Count > 0)
                {
                    gvshowroom.DataSource = dt;
                    dtmain = dt;
                }
            }
            gvshowroom.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            gvshowroom.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            gvshowroom.AllowUserToOrderColumns = true;


            gvshowroom.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvshowroom.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvshowroom.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvshowroom.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvshowroom.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvshowroom.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvshowroom.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvshowroom.GridColor = Color.Black;
            this.gvshowroom.BorderStyle = BorderStyle.FixedSingle;
            this.gvshowroom.CellBorderStyle =
                 DataGridViewCellBorderStyle.Single;
            this.gvshowroom.RowHeadersBorderStyle =
                 DataGridViewHeaderBorderStyle.Single;
            this.gvshowroom.ColumnHeadersBorderStyle =
                 DataGridViewHeaderBorderStyle.Single;


        }

        private void Control_disable()
        {
            ddlartno.Enabled = false;
            txtcategoryname.Enabled = false;
            txtcomposition.Enabled = false;
            txtcounterref.Enabled = false;
            txtetfno.Enabled = false;
            txtfabricproducttype.Enabled = false;
            txtfinishingtype.Enabled = false;
            txtsubcategoryname.Enabled = false;
            txtSupplierName.Enabled = false;
        }

        private void chksuppliername_CheckedChanged(object sender, EventArgs e)
        {
            if (chksuppliername.Checked == true)
            {
                txtSupplierName.Text = ""; txtSupplierName.Enabled = true; txtSupplierName.Focus();
            }
            else if (chksuppliername.Checked == false)
            {
                txtSupplierName.Enabled = false; txtSupplierName.Text = "";
            }
        }

        private void chketfno_CheckedChanged(object sender, EventArgs e)
        {
            if (chketfno.Checked == true)
            {
                txtetfno.Text = ""; txtetfno.Enabled = true; txtetfno.Focus();
            }
            else if (chketfno.Checked == false)
            {
                txtetfno.Enabled = false; txtetfno.Text = "";
            }
        }

        private void chkcomposition_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcomposition.Checked == true)
            {
                txtcomposition.Text = ""; txtcomposition.Enabled = true; txtcomposition.Focus();
            }
            else if (chkcomposition.Checked == false)
            {
                txtcomposition.Enabled = false; txtcomposition.Text = "";
            }
        }

        private void chkcategoryname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcategoryname.Checked == true)
            {
                txtcategoryname.Text = ""; txtcategoryname.Enabled = true; txtcategoryname.Focus();
            }
            else if (chkcategoryname.Checked == false)
            {
                txtcategoryname.Enabled = false; txtcategoryname.Text = "";
            }
        }

        private void chksubcategoryname_CheckedChanged(object sender, EventArgs e)
        {
            if (chksubcategoryname.Checked == true)
            {
                txtsubcategoryname.Text = ""; txtsubcategoryname.Enabled = true; txtsubcategoryname.Focus();
            }
            else if (chksubcategoryname.Checked == false)
            {
                txtsubcategoryname.Enabled = false; txtsubcategoryname.Text = "";
            }
        }

        private void chkcounterref_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcounterref.Checked == true)
            {

                txtcounterref.Text = ""; txtcounterref.Enabled = true; txtcounterref.Focus();
            }
            else if (chkcounterref.Checked == false)
            {
                txtcounterref.Enabled = false; txtcounterref.Text = "";
            }
        }

        private void chkfinishingtype_CheckedChanged(object sender, EventArgs e)
        {
            if (chkfinishingtype.Checked == true)
            {
                txtfinishingtype.Text = ""; txtfinishingtype.Enabled = true; txtfinishingtype.Focus();
            }
            else if (chkfinishingtype.Checked == false)
            {
                txtfinishingtype.Enabled = false; txtfinishingtype.Text = "";
            }
        }

        private void chkfabricproducttype_CheckedChanged(object sender, EventArgs e)
        {
            if (chkfabricproducttype.Checked == true)
            {

                txtfabricproducttype.Text = ""; txtfabricproducttype.Enabled = true; txtfabricproducttype.Focus();
            }
            else if (chkfabricproducttype.Checked == false)
            {
                txtfabricproducttype.Enabled = false; txtfabricproducttype.Text = "";
            }
        }

        private void btnseach_Click(object sender, EventArgs e)
        {
            //search show room here...........
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;

            Bind_Grid();

            if (chkdate.Checked == true)
            {
                if (dptfrom.Text != "" && dptto.Text != "")
                {
                    DataView dv11 = new DataView();
                    dv11 = dtmain.DefaultView;
                    // dv11.RowFilter = "categoryname= '" + txtcategoryname.Text.Trim().ToUpper() + "'";
                    dtmain = dv11.ToTable();
                }
            }

            if (chkcategoryname.Checked == true)
            {
                if (txtcategoryname.Text != "")
                {
                    DataView dv11 = new DataView();
                    dv11 = dtmain.DefaultView;
                    dv11.RowFilter = "categoryname= '" + txtcategoryname.Text.Trim().ToUpper() + "'";
                    dtmain = dv11.ToTable();



                }
            }
            if (chkcomposition.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dtmain.DefaultView;
                dv11.RowFilter = "composition= '" + txtcomposition.Text.Trim().ToUpper() + "'";
                dtmain = dv11.ToTable();
            }
            if (chkcounterref.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dtmain.DefaultView;
                dv11.RowFilter = "counteretf= '" + txtcounterref.Text.Trim().ToUpper() + "'";
                dtmain = dv11.ToTable();
            }
            if (chkartno.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dtmain.DefaultView;
                dv11.RowFilter = "artno= '" + ddlartno.Text.Trim().ToUpper() + "'";
                dtmain = dv11.ToTable();
            }
            if (chketfno.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dtmain.DefaultView;
                dv11.RowFilter = "etfno= '" + txtetfno.Text.Trim().ToUpper() + "'";
                dtmain = dv11.ToTable();
            }
            if (chkfabricproducttype.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dtmain.DefaultView;
                dv11.RowFilter = "fabricproductname= '" + txtfabricproducttype.Text.Trim().ToUpper() + "'";
                dtmain = dv11.ToTable();
            }
            if (chkfinishingtype.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dtmain.DefaultView;
                dv11.RowFilter = "finishtype= '" + txtfinishingtype.Text.Trim().ToUpper() + "'";
                dtmain = dv11.ToTable();
            }
            if (chksubcategoryname.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dtmain.DefaultView;
                dv11.RowFilter = "subcategoryname= '" + txtsubcategoryname.Text.Trim().ToUpper() + "'";
                dtmain = dv11.ToTable();
            }
            if (chksuppliername.Checked == true)
            {
                DataView dv11 = new DataView();
                dv11 = dtmain.DefaultView;
                dv11.RowFilter = "suppliername= '" + txtSupplierName.Text.Trim().ToUpper() + "'";
                dtmain = dv11.ToTable();
            }

            this.Text = "FABRIC SHOWROOM DETAILS";
            this.Enabled = true;

            //MessageBox.Show("Match Data Not Found !", "information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            gvshowroom.DataSource = dtmain;
            SetShowroomColumnOrder();

            gvsamplelength.DataSource = null;
            gvhandger.DataSource = null;
            gvlabdipsandhandloom.DataSource = null;

            BAL_booking bal = new BAL_booking();

            if (chketfno.Checked == true)
            {
                dtmain1 = bal.GetShowroomSampleLengthByEtfNo(txtetfno.Text.Trim());
            }
            else if (chkdate.Checked == true)
            {
                dtmain1 = bal.IU_fabricdetails12("selectallsamplelengthdatewise", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"));
            }
            else
            {
                dtmain1 = bal.IU_fabricdetails1("selectallsamplelength");
            }

            if (chkartno.Checked == true)
            {
                DataView dv11 = dtmain1.DefaultView;
                dv11.RowFilter = "artno= '" + ddlartno.Text.Trim().ToUpper() + "'";
                dtmain1 = dv11.ToTable();
            }
            gvsamplelength.DataSource = dtmain1;

            DataTable dtlab;
            if (chketfno.Checked == true)
            {
                dtlab = bal.GetShowroomHandloomLabdipsByEtfNo(txtetfno.Text.Trim());
            }
            else if (chkdate.Checked == true)
            {
                dtlab = bal.Getpklist("gethandloomandlabdipsdatewise", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"));
            }
            else
            {
                dtlab = bal.Getpklist("gethandloomandlabdips");
            }
            gvlabdipsandhandloom.DataSource = dtlab;

            DataTable hanger;
            if (chketfno.Checked == true)
            {
                hanger = bal.GetShowroomHangerByEtfNo(txtetfno.Text.Trim());
            }
            else if (chkdate.Checked == true)
            {
                hanger = bal.Getpklist("gethangercarddetailsdatewise", Convert.ToDateTime(dptfrom.Text).ToString("dd/MMMM/yyyy"), Convert.ToDateTime(dptto.Text).ToString("dd/MMMM/yyyy"));
            }
            else
            {
                hanger = bal.Getpklist("gethangercarddetails");
            }
            gvhandger.DataSource = hanger;
            Common.gridcolor1(gvhandger);
            Common.gridcolor1(gvlabdipsandhandloom);
            Common.gridcolor1(gvsamplelength);
            Common.gridcolor1(gvshowroom);

        }

        private void SetShowroomColumnOrder()
        {
            string[] preferredColumns =
            {
                "suppliername", "swatchtype", "date", "etfno", "artno",
                "composition", "weight", "width", "emailid", "phonenumber", "address"
            };

            for (int preferredIndex = preferredColumns.Length - 1; preferredIndex >= 0; preferredIndex--)
            {
                foreach (DataGridViewColumn column in gvshowroom.Columns)
                {
                    if (string.Equals(column.Name, preferredColumns[preferredIndex], StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(column.DataPropertyName, preferredColumns[preferredIndex], StringComparison.OrdinalIgnoreCase))
                    {
                        column.DisplayIndex = 0;
                        break;
                    }
                }
            }
        }
        private void gvshowroom_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void btnclear_Click(object sender, EventArgs e)
        {
            Bind_Grid();
        }

        private void rbtall_CheckedChanged(object sender, EventArgs e)
        {
            gvsamplelength.DataSource = null;
        }

        private void txtetfno_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{

            //    //btnDelete_Click
            //    //histryofetfnobyetfno
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dt = new DataTable();
            //    dt = bal.IU_fabricdetails("histryofetfnobyetfno", txtetfno.Text);
            //    if (dt.Rows.Count > 0)
            //    {
            //        tabPage3.Text = "HISTRY OF ETF DETAILS";

            //        //gvhandger.DataSource = dt;
            //    }
            //    btnseach.PerformClick();
            //}
        }

        private void txtSupplierName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                btnseach.PerformClick();
            }
        }

        private void txtcomposition_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                btnseach.PerformClick();
            }
        }

        private void txtcategoryname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                btnseach.PerformClick();
            }
        }

        private void txtsubcategoryname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                btnseach.PerformClick();
            }
        }

        private void txtcounterref_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                btnseach.PerformClick();
            }
        }

        private void txtfinishingtype_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                btnseach.PerformClick();
            }
        }

        private void txtfabricproducttype_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //btnDelete_Click
                btnseach.PerformClick();
            }
        }

        private void pb_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            fabric.etfimage e1 = new etfimage();
            e1._ETFNO_IMAGE = Convert.ToInt32(txtetfno.Text);
            e1.Show();
        }

        private void chkartno_CheckedChanged(object sender, EventArgs e)
        {
            if (chkartno.Checked == true)
            {

                ddlartno.Text = ""; ddlartno.Enabled = true; ddlartno.Focus();
            }
            else if (chkartno.Checked == false)
            {
                ddlartno.Enabled = false; ddlartno.Text = "";
            }
        }

        private void txtetfno_KeyDown_1(object sender, KeyEventArgs e)
        {
            btnimageupdate.Visible = false;
            if (e.KeyCode == Keys.Enter)
            {

                btnseach.PerformClick();
                retriveimage_db();
            }
        }
        public void retriveimage_db()
        {
            //SqlConnection connect = new SqlConnection(@"Data Source=192.168.2.21\sqlexpress;Initial Catalog=te;Persist Security Info=True;User ID=euro;Password=euro");
            //connect.Open();
            //SqlCommand command = new SqlCommand("select etfpicture from supplieretfimagelist where etfno='" + txtetfno.Text.Trim() + "'", connect);
            ////for retrieving the image field in SQL SERVER EXPRESS
            ////Database you should first bring
            ////that image in DataList or DataTable
            ////then add the content to the byte[] array.
            ////That's ALL!
            //SqlDataAdapter dp = new SqlDataAdapter(command);
            //DataSet ds = new DataSet("MyImages");

            //byte[] MyData = new byte[0];

            //dp.Fill(ds, "MyImages");
            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    btnimageupdate.Visible = true;
            //    DataRow myRow;
            //    myRow = ds.Tables["MyImages"].Rows[0];

            //    MyData = (byte[])myRow["etfpicture"];

            //    MemoryStream stream = new MemoryStream(MyData);
            //    //With the code below, you are in fact converting the byte array of image
            //    //to the real image.
            //    PBUPDATE.Image = Image.FromStream(stream);
            //    connect.Close();
            //}
        }


        private void btnimageupdate_Click(object sender, EventArgs e)
        {
            pnlimageview.Visible = true;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            pnlimageview.Visible = false;
        }

        private void btnexporttoexcell_Click(object sender, EventArgs e)
        {
            var item = this.Cmbtype.GetItemText(this.Cmbtype.SelectedItem);
            if (item == "Export Main ETF")
            {
                {
                    SaveFileDialog sfd = new SaveFileDialog();

                    sfd.Filter = "Excel Documents (*.xls)|*.xls";

                    sfd.FileName = "export.xls"; // Default File Name

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {

                        ToCsV(gvshowroom, sfd.FileName);
                        MessageBox.Show("Data Exported");
                    }
                }
            }

            else if (item == "Export Sample Length")
                {
                    {
                        SaveFileDialog sfd = new SaveFileDialog();

                        sfd.Filter = "Excel Documents (*.xls)|*.xls";

                        sfd.FileName = "export.xls"; // Default File Name

                        if (sfd.ShowDialog() == DialogResult.OK)
                        {

                            ToCsV(gvsamplelength, sfd.FileName);
                            MessageBox.Show("Data Exported");
                        }
                    }
                }
            else if (item == "Export Hanger/Card List")
            {
                {
                    SaveFileDialog sfd = new SaveFileDialog();

                    sfd.Filter = "Excel Documents (*.xls)|*.xls";

                    sfd.FileName = "export.xls"; // Default File Name

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {

                        ToCsV(gvhandger, sfd.FileName);
                        MessageBox.Show("Data Exported");
                    }
                }
            }
            else if (item == "Export Labdips/Handloom")
            {
                {
                    SaveFileDialog sfd = new SaveFileDialog();

                    sfd.Filter = "Excel Documents (*.xls)|*.xls";

                    sfd.FileName = "export.xls"; // Default File Name

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {

                        ToCsV(gvlabdipsandhandloom, sfd.FileName);
                        MessageBox.Show("Data Exported");
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select any value");

            }
        }


        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvshowroom.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvshowroom.Rows.Count; i++)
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
   
        private void chkdebiteno_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdebiteno.Checked == false)
            {
                panel2.Visible = true;

            }
            else if (chkdebiteno.Checked == true)
            {
                panel2.Visible = false;
            }
        }
    }
}
